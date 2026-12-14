using System.Buffers.Text;

using Microsoft.Extensions.Logging;

using Net.Codecrete.QrCodeGenerator;

using OBSharp.Interop.Qt;

namespace OBiliStream.UI;

internal static partial class QrCodeHelper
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
        imageLabel.As<QWidget>().SetFixedHeight(size);
        imageLabel.Text = $"<div align=\"center\"><img width=\"{size}\" height=\"{size}\" src=\"data:image/png;base64,{base64}\" /></div>";
        imageLabel.As<QWidget>().Show();
    }

    public static async Task ShowAvatarAsync(
        QLabel imageLabel,
        HttpClient httpClient,
        string? faceUrl,
        int size,
        ILogger logger)
    {
        if (string.IsNullOrWhiteSpace(faceUrl))
        {
            imageLabel.Text = string.Empty;
            imageLabel.As<QWidget>().Hide();
            return;
        }

        try
        {
            using var response = await httpClient.GetAsync(faceUrl);
            response.EnsureSuccessStatusCode();
            string mediaType = response.Content.Headers.ContentType?.MediaType ?? "image/png";
            if (!mediaType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("响应内容不是图片");

            string base64 = Base64.EncodeToString(await response.Content.ReadAsByteArrayAsync());
            imageLabel.As<QWidget>().SetFixedHeight(size);
            imageLabel.Text = $"<div align=\"center\"><img width=\"{size}\" height=\"{size}\" src=\"data:{mediaType};base64,{base64}\" /></div>";
            imageLabel.As<QWidget>().Show();
        }
        catch (Exception ex)
        {
            LogAvatarLoadFailed(logger, ex);
            imageLabel.Text = string.Empty;
            imageLabel.As<QWidget>().Hide();
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "加载 B 站用户头像失败")]
    private static partial void LogAvatarLoadFailed(ILogger logger, Exception exception);
}
