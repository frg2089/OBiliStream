using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Json;

using OBiliStream.BiliApi;
using OBiliStream.BiliApi.Apis;
using OBSharp.Interop.Qt;
using QRCoder;

namespace OBiliStream;

public sealed partial class LiveDockPanel : IDisposable
{
    private readonly BiliApiClient _client;
    private readonly ILogger _logger;
    private readonly QLabel _status;
    private readonly QLabel _qrImage;
    private readonly QPushButton _start;
    private readonly QPushButton _stop;
    private readonly LoginPanel _loginPanel;
    private readonly QVBoxLayout _layout;
    private bool _disposed;
    private long _roomId;
    private long _areaId;

    private const int HorizontalMargin = 24;
    private const int ReservedHeight = 96;

    public LiveDockPanel(BiliApiClient client, ILogger logger, IOptions<BiliApiClientOptions> options)
    {
        _client = client;
        _logger = logger;
        Widget = new(QWidget.Null, QFlags.Zero, ownsHandle: false);

        _layout = new(Widget, ownsHandle: false);
        _layout.As<QLayout>().SetContentsMargins(12, 12, 12, 12);

        _loginPanel = new(client, logger, options, Widget);
        _loginPanel.LoggedIn += OnLoggedIn;
        _status = new("尚未开播", Widget, QFlags.Zero, ownsHandle: false);
        _status.SetWordWrap(true);
        _qrImage = new(Widget, QFlags.Zero, ownsHandle: false);
        _qrImage.As<QWidget>().SetFixedSize(1, 1);
        _qrImage.As<QWidget>().Hide();
        _start = new("开始直播", Widget, ownsHandle: false);
        _stop = new("结束直播", Widget, ownsHandle: false);
        _start.As<QAbstractButton>().Clicked += OnStartClicked;
        _stop.As<QAbstractButton>().Clicked += OnStopClicked;
        _stop.As<QWidget>().Hide();

        _layout.As<QLayout>().AddWidget(_status.As<QWidget>());
        _layout.As<QLayout>().AddWidget(_qrImage.As<QWidget>());
        _layout.As<QLayout>().AddWidget(_start.As<QWidget>());
        _layout.As<QLayout>().AddWidget(_stop.As<QWidget>());
        if (_loginPanel.IsLoggedIn)
        {
            _loginPanel.Widget.Hide();
            ShowLiveControls();
        }
        else
        {
            HideLiveControls();
        }
        _ = RefreshRoomInfoAsync();
    }

    public QWidget Widget { get; }

    private void ShowLiveControls()
    {
        _status.As<QWidget>().Show();
        _start.As<QWidget>().Show();
    }

    private void HideLiveControls()
    {
        _status.As<QWidget>().Hide();
        _qrImage.As<QWidget>().Hide();
        _start.As<QWidget>().Hide();
        _stop.As<QWidget>().Hide();
    }

    private async void OnStartClicked(object? sender, QAbstractButtonClickedEventArgs e)
    {
        _start.As<QWidget>().SetEnabled(false);
        _qrImage.As<QWidget>().Hide();
        _status.SetText("正在开播…");
        bool biliLiveStarted = false;
        try
        {
            await RefreshRoomInfoAsync();
            if (_roomId <= 0 || _areaId <= 0)
                throw new InvalidOperationException("请先登录 B 站账号，并确保账号已开通直播间。");

            var result = await _client.StartLiveAsync(_roomId, _areaId);
            biliLiveStarted = true;
            var rtmp = result.Rtmp
                ?? result.Protocols?.FirstOrDefault(i => i.Protocol?.Contains("rtmp", StringComparison.OrdinalIgnoreCase) is true);
            if (rtmp is null || string.IsNullOrWhiteSpace(rtmp.Address) || string.IsNullOrWhiteSpace(rtmp.Code))
                throw new InvalidOperationException("B 站未返回有效的推流地址或推流码。");

            ObsStreaming.Start(rtmp.Address, rtmp.Code);
            _status.SetText("直播中");
            _start.As<QWidget>().Hide();
            _stop.As<QWidget>().Show();
        }
        catch (BiliApiResultException ex) when (ex.Code is 60024 or 60043)
        {
            ShowFaceAuthentication(ex);
        }
        catch (Exception ex)
        {
            if (biliLiveStarted)
            {
                try
                {
                    await _client.StopLiveAsync(_roomId);
                }
                catch (Exception stopException)
                {
                    LogLiveStartRollbackFailed(stopException);
                }
            }

            LogLiveStartFailed(ex);
            _status.SetText($"开播失败：{ex.Message}");
        }
        finally
        {
            _start.As<QWidget>().SetEnabled(true);
        }
    }

    private async void OnStopClicked(object? sender, QAbstractButtonClickedEventArgs e)
    {
        _stop.As<QWidget>().SetEnabled(false);
        _status.SetText("正在关播…");
        try
        {
            ObsStreaming.Stop();
            await _client.StopLiveAsync(_roomId);
            _status.SetText("尚未开播");
            _stop.As<QWidget>().Hide();
            _start.As<QWidget>().Show();
        }
        catch (Exception ex)
        {
            LogLiveStopFailed(ex);
            _status.SetText($"关播失败：{ex.Message}");
        }
        finally
        {
            _stop.As<QWidget>().SetEnabled(true);
        }
    }

    private async Task RefreshRoomInfoAsync()
    {
        try
        {
            var room = await _client.GetMyRoomInfoAsync();
            _roomId = room.RoomId;
            _areaId = room.AreaId;
        }
        catch (Exception ex)
        {
            _roomId = 0;
            _areaId = 0;
            LogRoomInfoLookupFailed(ex);
        }
    }

    private void ShowFaceAuthentication(BiliApiResultException exception)
    {
        try
        {
            var result = exception.ResponseData.Deserialize(BiliJsonSerializerContext.Default.LiveStartLiveData);
            if (result?.Qr is { Length: > 0 } qr)
            {
                int qrSize = GetQrSize();
                using QRCodeGenerator generator = new();
                using var qrData = generator.CreateQrCode(qr, QRCodeGenerator.ECCLevel.Q);
                PngByteQRCode qrCode = new(qrData);
                string imageData = Convert.ToBase64String(qrCode.GetGraphic(Math.Max(1, qrSize / 25)));
                _qrImage.As<QWidget>().SetFixedSize(qrSize, qrSize);
                _qrImage.SetText($"<img width=\"{qrSize}\" height=\"{qrSize}\" src=\"data:image/png;base64,{imageData}\" />");
                _stop.As<QWidget>().Hide();
                _qrImage.As<QWidget>().Show();
                _start.As<QWidget>().Show();
                _status.SetText("目标分区需要人脸认证，请使用哔哩哔哩 App 扫码完成认证后重试。");
                return;
            }
        }
        catch (Exception parseException)
        {
            LogFaceAuthenticationQrParseFailed(parseException);
        }

        _status.SetText($"开播失败：{exception.Message}");
    }

    private int GetQrSize()
    {
        int availableWidth = Widget.Width - HorizontalMargin;
        int availableHeight = Widget.Height - ReservedHeight;
        return Math.Max(1, Math.Min(availableWidth, availableHeight));
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        _loginPanel.LoggedIn -= OnLoggedIn;
        _loginPanel.Dispose();
        _start.As<QAbstractButton>().Clicked -= OnStartClicked;
        _stop.As<QAbstractButton>().Clicked -= OnStopClicked;
        _start.Dispose();
        _stop.Dispose();
        _qrImage.Dispose();
        _status.Dispose();
        _layout.Dispose();
        Widget.Dispose();
    }

    private void OnLoggedIn()
    {
        _loginPanel.Widget.Hide();
        ShowLiveControls();
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "OBS 推流启动失败后回滚 B 站开播状态失败")]
    private partial void LogLiveStartRollbackFailed(Exception exception);

    [LoggerMessage(Level = LogLevel.Error, Message = "B 站开播失败")]
    private partial void LogLiveStartFailed(Exception exception);

    [LoggerMessage(Level = LogLevel.Error, Message = "B 站关播失败")]
    private partial void LogLiveStopFailed(Exception exception);

    [LoggerMessage(Level = LogLevel.Debug, Message = "获取 B 站直播间信息失败")]
    private partial void LogRoomInfoLookupFailed(Exception exception);

    [LoggerMessage(Level = LogLevel.Warning, Message = "解析 B 站人脸认证二维码失败")]
    private partial void LogFaceAuthenticationQrParseFailed(Exception exception);
}
