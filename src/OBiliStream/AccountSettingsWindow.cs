using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using OBiliStream.BiliApi;

using OBSharp.Interop.OBS.Frontend;
using OBSharp.Interop.Qt;

namespace OBiliStream;

internal sealed class AccountSettingsWindow : IDisposable
{
    private readonly QDialog _dialog;
    private readonly LoginPanel _panel;
    private bool _disposed;

    public AccountSettingsWindow(BiliApiClient client, ILogger logger, IOptions<BiliApiClientOptions> options)
    {
        nint mainWindow = ObsFrontend.GetMainWindow();
        var parent = mainWindow is 0 ? QWidget.Null : new QWidget(mainWindow, ownsHandle: false);
        _dialog = new(parent, QFlags.Zero, ownsHandle: false);
        var widget = _dialog.As<QWidget>();
        widget.SetWindowTitle("哔哩哔哩账号设置");
        widget.Resize(480, 320);

        QVBoxLayout layout = new(widget, ownsHandle: false);
        _panel = new(client, logger, options, widget);
        layout.As<QLayout>().AddWidget(_panel.Widget);
    }

    public void Show()
    {
        var widget = _dialog.As<QWidget>();
        widget.Show();
        widget.Raise();
        widget.ActivateWindow();
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        _panel.Dispose();
        _dialog.Dispose();
    }
}
