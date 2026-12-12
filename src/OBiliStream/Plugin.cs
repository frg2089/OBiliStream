using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using OBiliStream.BiliApi;

using OBSharp;
using OBSharp.Interop.OBS.Frontend;
using OBSharp.Interop.Qt;

namespace OBiliStream;

public sealed partial class OBiliStreamPlugin(
    BiliApiClient client,
    LiveDockPanel liveDockPanel,
    ILogger<OBiliStreamPlugin> logger,
    IOptions<BiliApiClientOptions> options)
    : IOBSharpPlugin, IDisposable
{
    private QAction? _settingsAction;
    private AccountSettingsWindow? _settingsWindow;
    private bool _unloaded;

    public string Name => "哔哩哔哩直播推流";
    public string? Description => "使用哔哩哔哩直播服务将 OBS 推流到 B 站。";

    public static void Initialize(IHostApplicationBuilder builder)
    {
        builder.Services.AddSingleton<LiveDockPanel>(); // 停靠面板
        builder.Services.AddBiliApiClient();
        builder.Services.PostConfigure<BiliApiClientOptions>(options =>
        {
            if (options.CookieFile is { Length: > 0 } path)
                options.CookieFile = ObsPluginPaths.GetPath(path);
        });
    }

    public bool Load()
    {
        _settingsAction = new(ObsFrontend.AddToolsMenuQaction("哔哩哔哩账号设置"), ownsHandle: false);
        _settingsAction.Triggered += OnSettingsTriggered;

        ObsFrontend.AddDockById("OBiliStream.Live", "哔哩哔哩直播", liveDockPanel.Widget.DangerousGetHandle());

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
        if (_settingsAction is not null)
        {
            _settingsAction.Triggered -= OnSettingsTriggered;
            _settingsAction.SetVisible(false);
            _settingsAction.Dispose();
            _settingsAction = null;
        }

        ObsFrontend.RemoveDock("OBiliStream.Live");
        _settingsWindow?.Dispose();
        _settingsWindow = null;
        QFlagsExtensions.Release();
    }

    public void Dispose() => Unload();

    private void OnSettingsTriggered(object? sender, QActionTriggeredEventArgs e)
    {
        try
        {
            _settingsWindow ??= new AccountSettingsWindow(client, logger, options);
            _settingsWindow.Show();
        }
        catch (Exception ex)
        {
            LogSettingsWindowFailed(ex);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "打开 B 站账号设置窗口失败")]
    private partial void LogSettingsWindowFailed(Exception exception);
}
