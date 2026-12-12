using System.Buffers.Text;
using System.Diagnostics;
using System.Text.Json;

using Microsoft.Extensions.Logging;

using Net.Codecrete.QrCodeGenerator;

using OBiliStream.BiliApi;
using OBiliStream.BiliApi.Apis;
using OBiliStream.BiliApi.Models;

using OBSharp.Interop.Qt;

namespace OBiliStream.Pages;

public sealed partial class LivePage(BiliApiClient client, ILogger<LivePage> logger) : PageBase
{
    private const int HorizontalMargin = 24;
    private const int ReservedHeight = 96;

    private QVBoxLayout? _layout;
    private QLabel? _label;
    private QLabel? _image;
    private QPushButton? _button;

    private long _roomId;
    private long _areaId;
    private bool _living;
    private bool _disposed;

    public override async void Initialize(QWidget parent)
    {
        if (Widget is not null)
            return;

        // 作为 Dock 的内容根节点，不挂到 OBS 主窗口，否则会被当成普通子窗口。
        Widget = new(QWidget.Null, QFlags.Zero, false);
        _layout = new(Widget, false);
        _label = new("正在检查直播间状态…", Widget, QFlags.Zero, false)
        {
            WordWrap = true
        };
        _image = new(Widget, QFlags.Zero, false);
        _image.As<QWidget>().Hide();
        _button = new("开始直播", Widget, false);
        _button.As<QWidget>().SetEnabled(false);
        _button.As<QAbstractButton>().Clicked += OnButtonClicked;

        _layout.As<QLayout>().AddWidget(_label.As<QWidget>());
        _layout.As<QLayout>().AddWidget(_image.As<QWidget>());
        _layout.As<QLayout>().AddWidget(_button.As<QWidget>());

        await RefreshStatusAsync();
    }

    /// <summary>
    /// 重新读取直播间状态。账号登录后由外部调用。
    /// </summary>
    public async Task RefreshStatusAsync()
    {
        Debug.Assert(_label is not null);
        Debug.Assert(_image is not null);
        Debug.Assert(_button is not null);

        var room = await FetchRoomInfoAsync();
        _image.As<QWidget>().Hide();

        if (room is null)
        {
            _label.SetText("尚未开播；请先登录 B 站账号，并确保账号已开通直播间。");
            _button.As<QWidget>().SetEnabled(false);
            return;
        }

        _roomId = room.RoomId;
        _areaId = room.AreaId;
        _living = room.LiveStatus is LiveStatus.Living;
        _button.As<QAbstractButton>().SetText(_living ? "结束直播" : "开始直播");
        _button.As<QWidget>().SetEnabled(true);
        _label.SetText(_living ? "直播中" : "尚未开播");
    }

    private async void OnButtonClicked(object? sender, QAbstractButtonClickedEventArgs e)
    {
        Debug.Assert(_label is not null);
        Debug.Assert(_image is not null);
        Debug.Assert(_button is not null);

        _button.As<QWidget>().SetEnabled(false);
        _image.As<QWidget>().Hide();
        bool biliLiveStarted = false;
        try
        {
            if (_living)
            {
                _label.SetText("正在关播…");
                ObsStreaming.Stop();
                await client.StopLiveAsync(_roomId);

                _living = false;
                _label.SetText("尚未开播");
                _button.As<QAbstractButton>().SetText("开始直播");
            }
            else
            {
                if (_roomId <= 0 || _areaId <= 0)
                    throw new InvalidOperationException("请先登录 B 站账号，并确保账号已开通直播间。");

                _label.SetText("正在开播…");
                var result = await client.StartLiveAsync(_roomId, _areaId);
                biliLiveStarted = true;

                var rtmp = result.Rtmp
                    ?? result.Protocols?.FirstOrDefault(i => i.Protocol?.Contains("rtmp", StringComparison.OrdinalIgnoreCase) is true);
                if (rtmp is null || string.IsNullOrWhiteSpace(rtmp.Address) || string.IsNullOrWhiteSpace(rtmp.Code))
                    throw new InvalidOperationException("B 站未返回有效的推流地址或推流码。");

                ObsStreaming.Start(rtmp.Address, rtmp.Code);

                _living = true;
                _label.SetText("直播中");
                _button.As<QAbstractButton>().SetText("结束直播");
            }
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
                    await client.StopLiveAsync(_roomId);
                }
                catch (Exception stopException)
                {
                    LogLiveStartRollbackFailed(stopException);
                }
            }

            LogFailed(ex);
            _label.SetText($"操作失败：{ex.Message}");
            _button.As<QAbstractButton>().SetText(_living ? "结束直播" : "开始直播");
        }
        finally
        {
            _button.As<QWidget>().SetEnabled(true);
        }
    }

    private void ShowFaceAuthentication(BiliApiResultException exception)
    {
        Debug.Assert(_label is not null);
        Debug.Assert(_image is not null);
        Debug.Assert(_button is not null);
        try
        {
            var result = exception.ResponseData.Deserialize(BiliJsonSerializerContext.Default.LiveStartLiveData);
            if (result?.Qr is not { Length: > 0 } url)
            {
                _label.SetText($"开播失败：{exception.Message}");
                return;
            }

            int size = GetImageSize();
            var qr = QrCode.EncodeText(url, QrCode.Ecc.Medium);
            int scale = Math.Max(1, size / Math.Max(1, qr.Size + 2));
            string base64 = Base64.EncodeToString(qr.ToPngBitmap(border: 2, scale: scale));
            _image.As<QWidget>().SetFixedSize(size, size);
            _image.SetText($"<img width=\"{size}\" height=\"{size}\" src=\"data:image/png;base64,{base64}\" />");
            _image.As<QWidget>().Show();
            _label.SetText("目标分区需要人脸认证，请使用哔哩哔哩 App 扫码完成认证后重试。");
            _button.As<QAbstractButton>().SetText("开始直播");
        }
        catch (Exception parseException)
        {
            LogFaceAuthenticationQrParseFailed(parseException);
            _label.SetText($"开播失败：{exception.Message}");
        }
    }

    private int GetImageSize()
    {
        Debug.Assert(Widget is not null);
        int availableWidth = Widget.Width - HorizontalMargin;
        int availableHeight = Widget.Height - ReservedHeight;
        return Math.Max(1, Math.Min(availableWidth, availableHeight));
    }

    private async Task<LiveRoomInfoData?> FetchRoomInfoAsync()
    {
        try
        {
            return await client.GetMyRoomInfoAsync();
        }
        catch (Exception ex)
        {
            LogRoomInfoLookupFailed(ex);
            return null;
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (_disposed || !disposing)
            return;

        _disposed = true;
        if (_button is not null)
        {
            _button.As<QAbstractButton>().Clicked -= OnButtonClicked;
            _button.Dispose();
        }
        _image?.Dispose();
        _label?.Dispose();
        _layout?.Dispose();

        base.Dispose(disposing);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "OBS 推流启动失败后回滚 B 站开播状态失败")]
    private partial void LogLiveStartRollbackFailed(Exception exception);

    [LoggerMessage(Level = LogLevel.Error, Message = "直播间操作失败")]
    private partial void LogFailed(Exception exception);

    [LoggerMessage(Level = LogLevel.Debug, Message = "获取 B 站直播间信息失败")]
    private partial void LogRoomInfoLookupFailed(Exception exception);

    [LoggerMessage(Level = LogLevel.Warning, Message = "解析 B 站人脸认证二维码失败")]
    private partial void LogFaceAuthenticationQrParseFailed(Exception exception);
}
