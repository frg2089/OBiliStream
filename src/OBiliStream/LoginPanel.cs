using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using OBiliStream.BiliApi;
using OBiliStream.BiliApi.Apis;
using OBSharp.Interop.Qt;
using QRCoder;

namespace OBiliStream;

internal sealed partial class LoginPanel : IDisposable
{
    private readonly BiliApiClient _client;
    private readonly ILogger _logger;
    private readonly IOptions<BiliApiClientOptions> _options;
    private readonly QLabel _status;
    private readonly QLabel _qrImage;
    private readonly QPushButton _login;
    private readonly QVBoxLayout _layout;
    private string _qrcodeKey = string.Empty;
    private bool _disposed;

    public LoginPanel(
        BiliApiClient client,
        ILogger logger,
        IOptions<BiliApiClientOptions> options,
        QWidget parent)
    {
        _client = client;
        _logger = logger;
        _options = options;

        Widget = new(parent, QFlags.Zero, ownsHandle: false);
        _layout = new(Widget, ownsHandle: false);
        _status = new("正在检查登录状态…", Widget, QFlags.Zero, ownsHandle: false);
        _status.SetWordWrap(true);
        _qrImage = new(Widget, QFlags.Zero, ownsHandle: false);
        _qrImage.As<QWidget>().SetFixedSize(220, 220);
        _qrImage.As<QWidget>().Hide();
        _login = new("获取登录二维码", Widget, ownsHandle: false);
        _login.As<QAbstractButton>().Clicked += OnLoginClicked;

        _layout.As<QLayout>().AddWidget(_status.As<QWidget>());
        _layout.As<QLayout>().AddWidget(_qrImage.As<QWidget>());
        _layout.As<QLayout>().AddWidget(_login.As<QWidget>());

        _ = RefreshLoginStatusAsync();
    }

    public QWidget Widget { get; }

    public bool IsLoggedIn { get; private set; }

    public event Action? LoggedIn;

    private async void OnLoginClicked(object? sender, QAbstractButtonClickedEventArgs e)
    {
        _status.SetText("正在获取二维码登录链接…");
        try
        {
            var result = await _client.GenerateQRCodeAsync();
            _qrcodeKey = result.QRCodeKey;
            using QRCodeGenerator generator = new();
            using var qrData = generator.CreateQrCode(result.Url, QRCodeGenerator.ECCLevel.Q);
            PngByteQRCode qrCode = new(qrData);
            string imageData = Convert.ToBase64String(qrCode.GetGraphic(8));
            _qrImage.SetText($"<img width=\"220\" height=\"220\" src=\"data:image/png;base64,{imageData}\" />");
            _qrImage.As<QWidget>().Show();
            _status.SetText("请使用哔哩哔哩手机 App 扫描二维码登录。");
            _ = PollLoginAsync(_qrcodeKey);
        }
        catch (Exception ex)
        {
            LogQrCodeGenerationFailed(ex);
            _status.SetText($"获取登录链接失败：{ex.Message}");
        }
    }

    private async Task PollLoginAsync(string key)
    {
        try
        {
            while (true)
            {
                await Task.Delay(TimeSpan.FromSeconds(2));
                var result = await _client.PollQRCodeLoginAsync(key);

                if (result.Code is 86101)
                    continue;
                if (result.Code is 86090)
                {
                    _status.SetText("已扫码，请在手机上确认登录…");
                    continue;
                }
                if (result.Code is not 0)
                    throw new InvalidOperationException(result.Message ?? "二维码登录失败或已过期。");

                _client.CookieContainer.SaveToFile(_options.Value.CookieFile);
                await ShowLoggedInStatusAsync();
                return;
            }
        }
        catch (Exception ex)
        {
            LogQrCodeLoginFailed(ex);
            _status.SetText($"登录失败：{ex.Message}");
        }
    }

    private async Task RefreshLoginStatusAsync()
    {
        try
        {
            var user = await _client.GetNavigationUserInfoAsync();
            if (!user.IsLogin)
            {
                _status.SetText("尚未登录；获取登录二维码并完成登录。");
                return;
            }

            await ShowLoggedInStatusAsync(user.UserName, user.Mid);
        }
        catch (Exception ex)
        {
            LogLoginStatusCheckFailed(ex);
            _status.SetText("尚未登录；获取登录二维码并完成登录。");
        }
    }

    private async Task ShowLoggedInStatusAsync(string? userName = null, long? mid = null)
    {
        var user = userName is null || mid is null
            ? await _client.GetNavigationUserInfoAsync()
            : null;
        if (user is not null && !user.IsLogin)
        {
            _status.SetText("尚未登录；获取登录二维码并完成登录。");
            return;
        }

        string status = $"已登录：{userName ?? user!.UserName}（UID {mid ?? user!.Mid}）";
        try
        {
            var room = await _client.GetMyRoomInfoAsync();
            status += $"，直播间 {room.RoomId}，分区 {room.AreaId}";
        }
        catch (Exception ex)
        {
            LogRoomInfoLookupFailed(ex);
        }

        IsLoggedIn = true;
        _status.SetText(status);
        LoggedIn?.Invoke();
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        _login.As<QAbstractButton>().Clicked -= OnLoginClicked;
        _login.Dispose();
        _qrImage.Dispose();
        _status.Dispose();
        _layout.Dispose();
        Widget.Dispose();
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "获取 B 站登录二维码失败")]
    private partial void LogQrCodeGenerationFailed(Exception exception);

    [LoggerMessage(Level = LogLevel.Warning, Message = "B 站二维码登录失败")]
    private partial void LogQrCodeLoginFailed(Exception exception);

    [LoggerMessage(Level = LogLevel.Debug, Message = "检查 B 站登录状态失败")]
    private partial void LogLoginStatusCheckFailed(Exception exception);

    [LoggerMessage(Level = LogLevel.Debug, Message = "获取当前用户直播间信息失败")]
    private partial void LogRoomInfoLookupFailed(Exception exception);
}
