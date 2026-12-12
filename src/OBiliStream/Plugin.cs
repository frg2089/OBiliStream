using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using OBiliStream.BiliApi;
using OBiliStream.Pages;

using OBSharp;
using OBSharp.Interop.OBS.Frontend;
using OBSharp.Interop.Qt;

namespace OBiliStream;

public sealed partial class OBiliStreamPlugin(
    LivePage livePage,
    AccountPage accountPage,
    ILogger<OBiliStreamPlugin> logger)
    : IOBSharpPlugin, IDisposable
{
    private const string DockId = "OBiliStream.Live";

    private QAction? _settingsAction;
    private QWidget? _settingsParent;
    private QDialog? _settingsDialog;
    private QVBoxLayout? _settingsLayout;
    private bool _unloaded;

    public string Name => "哔哩哔哩直播推流";
    public string? Description => "使用哔哩哔哩直播服务将 OBS 推流到 B 站。";

    public static void Initialize(IHostApplicationBuilder builder)
    {
        builder.Services.AddSingleton<LivePage>();
        builder.Services.AddSingleton<AccountPage>();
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
        accountPage.LoggedIn += OnLoggedIn;

        _settingsAction = new(ObsFrontend.AddToolsMenuQaction("哔哩哔哩账号设置"), ownsHandle: false);
        _settingsAction.Triggered += OnSettingsTriggered;

        livePage.Initialize(QWidget.Null);
        ObsFrontend.AddDockById(DockId, "哔哩哔哩直播", livePage.Widget!.DangerousGetHandle());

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

        accountPage.LoggedIn -= OnLoggedIn;
        ObsFrontend.RemoveDock(DockId);

        _settingsDialog?.Dispose();
        _settingsDialog = null;
        _settingsLayout?.Dispose();
        _settingsLayout = null;
        _settingsParent?.Dispose();
        _settingsParent = null;
    }

    public void Dispose() => Unload();

    private void OnLoggedIn() => _ = RefreshLiveStatusAsync();

    private async Task RefreshLiveStatusAsync()
    {
        try
        {
            await livePage.RefreshStatusAsync();
        }
        catch (Exception ex)
        {
            LogLiveStatusRefreshFailed(ex);
        }
    }

    private void OnSettingsTriggered(object? sender, QActionTriggeredEventArgs e)
    {
        try
        {
            if (_settingsDialog is null)
            {
                nint mainWindow = ObsFrontend.GetMainWindow();
                _settingsParent = mainWindow is 0 ? null : new QWidget(mainWindow, ownsHandle: false);
                _settingsDialog = new(_settingsParent ?? QWidget.Null, QFlags.Zero, ownsHandle: false);

                var widget = _settingsDialog.As<QWidget>();
                widget.SetWindowTitle("哔哩哔哩账号设置");
                widget.Resize(480, 320);

                _settingsLayout = new(widget, ownsHandle: false);
                accountPage.Initialize(widget);
                _settingsLayout.As<QLayout>().AddWidget(accountPage.Widget!);
            }

            var dialog = _settingsDialog.As<QWidget>();
            dialog.Show();
            dialog.Raise();
            dialog.ActivateWindow();
        }
        catch (Exception ex)
        {
            LogSettingsWindowFailed(ex);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "打开 B 站账号设置窗口失败")]
    private partial void LogSettingsWindowFailed(Exception exception);

    [LoggerMessage(Level = LogLevel.Error, Message = "登录后刷新直播间状态失败")]
    private partial void LogLiveStatusRefreshFailed(Exception exception);
}
