using System.Buffers.Text;
using System.Diagnostics;

using Microsoft.Extensions.Logging;

using OBiliStream.BiliApi;
using OBiliStream.BiliApi.Apis;
using OBiliStream.BiliApi.Models;

using OBSharp.Interop.Qt;

namespace OBiliStream.UI;

public sealed partial class AccountView(BiliApiClient client, ILogger<AccountView> logger) : ViewBase
{
    private const int AvatarSize = 96;
    private const int QrCodeSize = 200;

    private QVBoxLayout? _layout;
    private QLabel? _label;
    private QLabel? _image;
    private bool _disposed;

    /// <summary>
    /// 扫码登录成功后触发，用于通知依赖登录状态的视图刷新。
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
        _label.As<QWidget>().SetStyleSheet("font-size: 14px; font-weight: 600; padding: 8px 4px;");

        _image = new(Widget, QFlags.Zero, false);
        _image.As<QWidget>().SetStyleSheet("border-radius: 8px; padding: 4px;");
        _image.As<QWidget>().Hide();

        _layout.As<QLayout>().AddWidget(_label.As<QWidget>());
        _layout.As<QLayout>().AddWidget(_image.As<QWidget>());

        await StartStatusMachineAsync();
    }

    private async Task StartStatusMachineAsync()
    {
        Debug.Assert(Widget is not null);
        Debug.Assert(_label is not null);
        Debug.Assert(_image is not null);

        try
        {
            var user = await FetchSignInStatusAsync();
            if (user is { IsLogin: true })
            {
                LogUserSignedIn(user.UserName, user.Mid);
                _label.SetText($"已登录：{user.UserName}（UID {user.Mid}）");
                await ShowAvatarAsync(user.Face, AvatarSize);
                return;
            }

            LogUserNotSignedIn();
            _label.SetText(user is null ? "无法获取登录状态" : "尚未登录");
            await LoginByQrCodeAsync(QrCodeSize);

            // 登录成功后重新读取用户信息，再通知其他视图。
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
        LogQrCodeGenerated();
        QrCodeHelper.ShowQrCode(_image, result.Url, size);
        _label.SetText("请使用哔哩哔哩手机 App 扫描二维码登录。");

        while (true)
        {
            await Task.Delay(TimeSpan.FromSeconds(1));
            var response = await client.PollQRCodeLoginAsync(result.QRCodeKey);
            switch (response.Code)
            {
                case 0:
                    LogQrLoginSucceeded();
                    return;
                case 86101:
                    continue;
                case 86090:
                    LogQrCodeScanned();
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
        if (_disposed)
            return;

        if (disposing)
        {
            _image?.Dispose();
            _image = null;
            _label?.Dispose();
            _label = null;
            _layout?.Dispose();
            _layout = null;
        }

        _disposed = true;
        base.Dispose(disposing);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "已检测到 B 站登录用户：{UserName}（UID {Mid}）")]
    private partial void LogUserSignedIn(string? userName, long mid);

    [LoggerMessage(Level = LogLevel.Information, Message = "当前未登录 B 站账号，准备发起扫码登录")]
    private partial void LogUserNotSignedIn();

    [LoggerMessage(Level = LogLevel.Debug, Message = "已生成 B 站登录二维码")]
    private partial void LogQrCodeGenerated();

    [LoggerMessage(Level = LogLevel.Debug, Message = "登录二维码已扫描，等待手机确认")]
    private partial void LogQrCodeScanned();

    [LoggerMessage(Level = LogLevel.Information, Message = "B 站扫码登录成功")]
    private partial void LogQrLoginSucceeded();

    [LoggerMessage(Level = LogLevel.Error, Message = "登录状态机执行失败")]
    private partial void LogFailed(Exception exception);

    [LoggerMessage(Level = LogLevel.Error, Message = "检查 B 站登录状态失败")]
    private partial void LogLoginStatusCheckFailed(Exception exception);

    [LoggerMessage(Level = LogLevel.Warning, Message = "加载 B 站用户头像失败")]
    private partial void LogAvatarLoadFailed(Exception exception);
}
