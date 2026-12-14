using System.Diagnostics;

using OBSharp.Interop.OBS.Frontend;
using OBSharp.Interop.Qt;

namespace OBiliStream.UI;

public sealed class FaceAuthDialog : IDisposable
{
    private const int QrCodeSize = 200;

    private QWidget? _parent;
    private QDialog? _dialog;
    private QVBoxLayout? _layout;
    private QLabel? _label;
    private QLabel? _image;
    private bool _disposed;

    public void Show(string url)
    {
        if (_dialog is null)
        {
            nint mainWindow = ObsFrontend.GetMainWindow();
            _parent = mainWindow is 0 ? null : new QWidget(mainWindow, ownsHandle: false);
            _dialog = new(_parent ?? QWidget.Null, QFlags.Zero, ownsHandle: false);

            var widget = _dialog.As<QWidget>();
            widget.WindowTitle = "哔哩哔哩人脸认证";
            widget.Resize(320, 320);

            _layout = new(widget, ownsHandle: false);
            _label = new("目标分区需要人脸认证，请使用哔哩哔哩 App 扫码完成认证后重试。", widget, QFlags.Zero, false)
            {
                WordWrap = true
            };
            _label.As<QWidget>().StyleSheet = "font-size: 13px; font-weight: 600; padding: 8px 4px;";

            _image = new(widget, QFlags.Zero, false);
            _image.As<QWidget>().StyleSheet = "border-radius: 8px; padding: 4px;";

            _layout.As<QLayout>().AddWidget(_label.As<QWidget>());
            _layout.As<QLayout>().AddWidget(_image.As<QWidget>());
        }

        Debug.Assert(_image is not null);
        QrCodeHelper.ShowQrCode(_image, url, QrCodeSize);

        var dialogWidget = _dialog.As<QWidget>();
        dialogWidget.Show();
        dialogWidget.Raise();
        dialogWidget.ActivateWindow();
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        _image?.Dispose();
        _image = null;
        _label?.Dispose();
        _label = null;
        _layout?.Dispose();
        _layout = null;
        _dialog?.Dispose();
        _dialog = null;
        _parent?.Dispose();
        _parent = null;

        GC.SuppressFinalize(this);
    }
}
