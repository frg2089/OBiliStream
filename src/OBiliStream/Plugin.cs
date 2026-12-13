using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using OBiliStream.BiliApi;
using OBiliStream.UI;

using OBSharp;

namespace OBiliStream;

public sealed partial class OBiliStreamPlugin(
    LiveDock liveDock,
    SettingsWindow settingsWindow,
    AccountView accountView,
    LiveView liveView,
    ILogger<OBiliStreamPlugin> logger)
    : IOBSharpPlugin, IDisposable
{
    private bool _unloaded;

    public string Name => "哔哩哔哩直播推流";
    public string? Description => "使用哔哩哔哩直播服务将 OBS 推流到 B 站。";

    public static void Initialize(IHostApplicationBuilder builder)
    {
        builder.Services.AddSingleton<IObsStreamingService, ObsStreamingService>();
        builder.Services.AddSingleton<AccountView>();
        builder.Services.AddSingleton<LiveView>();
        builder.Services.AddSingleton<SettingsWindow>();
        builder.Services.AddSingleton<LiveDock>();
        builder.Services.AddBiliApiClient();
        builder.Services.PostConfigure<BiliApiClientOptions>(options =>
        {
            if (options.CookieFile is { Length: > 0 } path)
                options.CookieFile = ObsPluginPaths.GetPath(path);
        });
    }

    public bool Load()
    {
        _unloaded = false;
        accountView.LoggedIn += OnLoggedIn;
        settingsWindow.RegisterMenu();
        liveDock.Register();
        return true;
    }

    public void PostLoad()
    {
    }

    public void Unload()
    {
        if (_unloaded)
            return;

        _unloaded = true;
        accountView.LoggedIn -= OnLoggedIn;
        liveDock.Dispose();
        settingsWindow.Dispose();
    }

    public void Dispose()
    {
        Unload();
        GC.SuppressFinalize(this);
    }

    private void OnLoggedIn() => _ = RefreshLiveStatusAsync();

    private async Task RefreshLiveStatusAsync()
    {
        try
        {
            await liveView.RefreshStatusAsync();
        }
        catch (Exception ex)
        {
            LogLiveStatusRefreshFailed(ex);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "登录后刷新直播间状态失败")]
    private partial void LogLiveStatusRefreshFailed(Exception exception);
}
