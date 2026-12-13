using Microsoft.Extensions.Logging;

using OBSharp.Interop.OBS.Frontend;
using OBSharp.Interop.Qt;

namespace OBiliStream.UI;

public sealed partial class SettingsWindow(AccountView accountView, ILogger<SettingsWindow> logger) : IDisposable
{
    private QAction? _settingsAction;
    private QWidget? _parent;
    private QDialog? _dialog;
    private QVBoxLayout? _layout;
    private bool _disposed;

    public void RegisterMenu()
    {
        if (_settingsAction is not null)
            return;

        _settingsAction = new(ObsFrontend.AddToolsMenuQaction("哔哩哔哩账号设置"), ownsHandle: false);
        _settingsAction.Triggered += OnSettingsTriggered;
        LogMenuRegistered();
    }

    public void Show()
    {
        if (_dialog is null)
        {
            LogCreatingSettingsWindow();
            nint mainWindow = ObsFrontend.GetMainWindow();
            _parent = mainWindow is 0 ? null : new QWidget(mainWindow, ownsHandle: false);
            _dialog = new(_parent ?? QWidget.Null, QFlags.Zero, ownsHandle: false);

            var widget = _dialog.As<QWidget>();
            widget.SetWindowTitle("哔哩哔哩账号设置");
            widget.Resize(480, 320);

            _layout = new(widget, ownsHandle: false);
            accountView.Initialize(widget);
            _layout.As<QLayout>().AddWidget(accountView.Widget!);
        }

        var dialogWidget = _dialog.As<QWidget>();
        dialogWidget.Show();
        dialogWidget.Raise();
        dialogWidget.ActivateWindow();
    }

    private void OnSettingsTriggered(object? sender, QActionTriggeredEventArgs e)
    {
        try
        {
            Show();
        }
        catch (Exception ex)
        {
            LogSettingsWindowFailed(ex);
        }
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        if (_settingsAction is not null)
        {
            _settingsAction.Triggered -= OnSettingsTriggered;
            _settingsAction.SetVisible(false);
            _settingsAction.Dispose();
            _settingsAction = null;
        }

        _dialog?.Dispose();
        _dialog = null;
        _layout?.Dispose();
        _layout = null;
        _parent?.Dispose();
        _parent = null;

        GC.SuppressFinalize(this);
    }

    [LoggerMessage(Level = LogLevel.Debug, Message = "已注册 B 站账号设置菜单项")]
    private partial void LogMenuRegistered();

    [LoggerMessage(Level = LogLevel.Debug, Message = "正在创建 B 站账号设置窗口")]
    private partial void LogCreatingSettingsWindow();

    [LoggerMessage(Level = LogLevel.Error, Message = "打开 B 站账号设置窗口失败")]
    private partial void LogSettingsWindowFailed(Exception exception);
}
