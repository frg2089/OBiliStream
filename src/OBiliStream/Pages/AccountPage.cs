using System.Buffers.Text;
using System.Diagnostics;

using Microsoft.Extensions.Logging;

using Net.Codecrete.QrCodeGenerator;

using OBiliStream.BiliApi;
using OBiliStream.BiliApi.Apis;
using OBiliStream.BiliApi.Models;

using OBSharp.Interop.Qt;

namespace OBiliStream.Pages;

public sealed partial class AccountPage(BiliApiClient client, ILogger<AccountPage> logger) : PageBase
{
    private const int HorizontalMargin = 24;
    private const int ReservedHeight = 24 + 32;

    private QVBoxLayout? _layout;
    private QLabel? _label;
    private QLabel? _image;
    private bool _disposed;

    /// <summary>
    /// 扫码登录成功后触发，用于通知依赖登录状态的页面刷新。
    /// </summary>
    public event Action? LoggedIn;

    public override async void Initialize(QWidget parent)
    {
        if (Widget is not null)
            return;

        Widget = new(parent, QFlags.Zero, false);
        _layout = new(Widget, false);
        _label = new("正在检查登录状态…", Widget, QFlags.Zero, false)
        {
            WordWrap = true
        };
        _image = new(Widget, QFlags.Zero, false);

        _layout.As<QLayout>().AddWidget(_label.As<QWidget>());
        _layout.As<QLayout>().AddWidget(_image.As<QWidget>());

        await StartStatusMachineAsync();
    }

    private int GetImageSize()
    {
        Debug.Assert(Widget is not null);
        int availableWidth = Widget.Width - HorizontalMargin;
        int availableHeight = Widget.Height - ReservedHeight;
        return Math.Max(1, Math.Min(availableWidth, availableHeight));
    }

    private async Task StartStatusMachineAsync()
    {
        Debug.Assert(_label is not null);
        Debug.Assert(_image is not null);

        try
        {
            int size = GetImageSize();
            var user = await FetchSignInStatusAsync();
            if (user is { IsLogin: true })
            {
                _label.SetText($"已登录：{user.UserName}（UID {user.Mid}）");
                await ShowAvatarAsync(user.Face, size);
                return;
            }

            _label.SetText(user is null ? "无法获取登录状态" : "尚未登录");
            await LoginByQrCodeAsync(size);

            // 登录成功后重新读取用户信息，再通知其他页面。
            await StartStatusMachineAsync();
            LoggedIn?.Invoke();
        }
        catch (Exception ex)
        {
            LogFailed(ex);
            _label.SetText($"登录失败：{ex.Message}");
        }
    }

    private async Task LoginByQrCodeAsync(int size)
    {
        Debug.Assert(_label is not null);
        Debug.Assert(_image is not null);

        var result = await client.GenerateQRCodeAsync();
        var qr = QrCode.EncodeText(result.Url, QrCode.Ecc.Medium);
        int scale = Math.Max(1, size / Math.Max(1, qr.Size + 2));
        string base64 = Base64.EncodeToString(qr.ToPngBitmap(border: 2, scale: scale));
        _image.As<QWidget>().SetFixedSize(size, size);
        _image.SetText($"<img width=\"{size}\" height=\"{size}\" src=\"data:image/png;base64,{base64}\" />");
        _image.As<QWidget>().Show();
        _label.SetText("请使用哔哩哔哩手机 App 扫描二维码登录。");

        while (true)
        {
            await Task.Delay(TimeSpan.FromSeconds(1));
            var response = await client.PollQRCodeLoginAsync(result.QRCodeKey);
            switch (response.Code)
            {
                case 0:
                    return;
                case 86101:
                    continue;
                case 86090:
                    _label.SetText("已扫码，请在手机上确认登录…");
                    continue;
                default:
                    throw new InvalidOperationException(response.Message ?? "二维码登录失败或已过期。");
            }
        }
    }

    private async Task ShowAvatarAsync(string? face, int size)
    {
        Debug.Assert(_image is not null);
        if (string.IsNullOrWhiteSpace(face))
        {
            _image.SetText(string.Empty);
            return;
        }

        try
        {
            using var response = await client.Client.GetAsync(face);
            response.EnsureSuccessStatusCode();
            string mediaType = response.Content.Headers.ContentType?.MediaType ?? "image/png";
            if (mediaType.StartsWith("image/", StringComparison.OrdinalIgnoreCase) is not true)
                throw new InvalidOperationException("响应内容不是图片");

            string base64 = Base64.EncodeToString(await response.Content.ReadAsByteArrayAsync());
            _image.As<QWidget>().SetFixedSize(size, size);
            _image.SetText($"<img width=\"{size}\" height=\"{size}\" src=\"data:{mediaType};base64,{base64}\" />");
            _image.As<QWidget>().Show();
        }
        catch (Exception ex)
        {
            LogAvatarLoadFailed(ex);
            _image.SetText(string.Empty);
        }
    }

    private async Task<NavigationUserInfo?> FetchSignInStatusAsync()
    {
        try
        {
            return await client.GetNavigationUserInfoAsync();
        }
        catch (Exception ex)
        {
            LogLoginStatusCheckFailed(ex);
            return null;
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (_disposed || !disposing)
            return;

        _disposed = true;
        _image?.Dispose();
        _label?.Dispose();
        _layout?.Dispose();

        base.Dispose(disposing);
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "登录状态机执行失败")]
    private partial void LogFailed(Exception exception);

    [LoggerMessage(Level = LogLevel.Error, Message = "检查 B 站登录状态失败")]
    private partial void LogLoginStatusCheckFailed(Exception exception);

    [LoggerMessage(Level = LogLevel.Warning, Message = "加载 B 站用户头像失败")]
    private partial void LogAvatarLoadFailed(Exception exception);
}
