using System.Buffers.Text;

using Net.Codecrete.QrCodeGenerator;

using OBSharp.Interop.Qt;

namespace OBiliStream.UI;

internal static class QrCodeHelper
{
    public static int GetSquareSize(QWidget widget, int horizontalMargin, int reservedHeight)
    {
        int availableWidth = widget.Width - horizontalMargin;
        int availableHeight = widget.Height - reservedHeight;
        return Math.Max(1, Math.Min(availableWidth, availableHeight));
    }

    public static void ShowQrCode(QLabel imageLabel, string url, int size)
    {
        var qr = QrCode.EncodeText(url, QrCode.Ecc.Medium);
        int scale = Math.Max(1, size / Math.Max(1, qr.Size + 2));
        string base64 = Base64.EncodeToString(qr.ToPngBitmap(border: 2, scale: scale));
        imageLabel.As<QWidget>().SetFixedSize(size, size);
        imageLabel.SetText($"<img width=\"{size}\" height=\"{size}\" src=\"data:image/png;base64,{base64}\" />");
        imageLabel.As<QWidget>().Show();
    }
}
