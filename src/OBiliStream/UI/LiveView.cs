using System.Diagnostics;
using System.Text.Json;

using Microsoft.Extensions.Logging;

using OBiliStream.BiliApi;
using OBiliStream.BiliApi.Apis;
using OBiliStream.BiliApi.Models;

using OBSharp.Interop.Qt;

namespace OBiliStream.UI;

public sealed partial class LiveView(
    BiliApiClient client,
    IObsStreamingService streaming,
    FaceAuthDialog faceAuthDialog,
    RoomEditDialog roomEditDialog,
    ILogger<LiveView> logger) : ViewBase
{
    private const int AvatarSize = 48;

    private const string StartButtonStyle = """
        QPushButton {
            background-color: #FB7299;
            color: #FFFFFF;
            border: none;
            border-radius: 6px;
            padding: 8px 16px;
            font-size: 13px;
            font-weight: 600;
            min-height: 20px;
        }
        QPushButton:hover {
            background-color: #FC8BAB;
        }
        QPushButton:pressed {
            background-color: #E55A82;
        }
        QPushButton:disabled {
            background-color: #555555;
            color: #999999;
        }
        """;

    private const string StopButtonStyle = """
        QPushButton {
            background-color: #D93025;
            color: #FFFFFF;
            border: none;
            border-radius: 6px;
            padding: 8px 16px;
            font-size: 13px;
            font-weight: 600;
            min-height: 20px;
        }
        QPushButton:hover {
            background-color: #E5483D;
        }
        QPushButton:pressed {
            background-color: #B3261E;
        }
        QPushButton:disabled {
            background-color: #555555;
            color: #999999;
        }
        """;

    private QVBoxLayout? _layout;
    private QLabel? _avatarLabel;
    private QLabel? _userLabel;
    private QLabel? _titleLabel;
    private QLabel? _areaLabel;
    private QLabel? _label;
    private QPushButton? _button;
    private QPushButton? _editButton;

    private long _roomId;
    private long _parentAreaId;
    private long _areaId;
    private string _title = string.Empty;
    private bool _living;
    private bool _disposed;

    public override async void Initialize(QWidget parent)
    {
        if (Widget is not null)
            return;

        // 作为 Dock 的内容根节点，不挂到 OBS 主窗口，否则会被当成普通子窗口。
        Widget = new(QWidget.Null, QFlags.Zero, false);
        _layout = new(Widget, false);

        _avatarLabel = new(Widget, QFlags.Zero, false);
        _avatarLabel.As<QWidget>().StyleSheet = "border-radius: 6px;";
        _avatarLabel.As<QWidget>().Hide();

        _userLabel = new("未登录", Widget, QFlags.Zero, false)
        {
            WordWrap = true
        };
        _userLabel.As<QWidget>().StyleSheet = "font-size: 13px; font-weight: 600; padding: 2px 4px;";

        _titleLabel = new(Widget, QFlags.Zero, false)
        {
            WordWrap = true
        };
        _titleLabel.As<QWidget>().StyleSheet = "font-size: 13px; padding: 2px 4px;";
        _titleLabel.As<QWidget>().Hide();

        _areaLabel = new(Widget, QFlags.Zero, false)
        {
            WordWrap = true
        };
        _areaLabel.As<QWidget>().StyleSheet = "font-size: 12px; color: #AAAAAA; padding: 2px 4px;";
        _areaLabel.As<QWidget>().Hide();

        _label = new("正在检查直播间状态…", Widget, QFlags.Zero, false)
        {
            WordWrap = true
        };
        _label.As<QWidget>().StyleSheet = "font-size: 13px; font-weight: 600; padding: 6px 4px;";

        _button = new("开始直播", Widget, false);
        _button.As<QWidget>().StyleSheet = StartButtonStyle;
        _button.As<QWidget>().SetEnabled(false);
        _button.As<QAbstractButton>().Clicked += OnButtonClicked;

        _editButton = new("编辑标题 / 分区", Widget, false);
        _editButton.As<QWidget>().StyleSheet = """
            QPushButton {
                background-color: #3A3A3A;
                color: #FFFFFF;
                border: none;
                border-radius: 6px;
                padding: 6px 12px;
                font-size: 12px;
                min-height: 18px;
            }
            QPushButton:hover {
                background-color: #4A4A4A;
            }
            QPushButton:disabled {
                background-color: #2A2A2A;
                color: #777777;
            }
            """;
        _editButton.As<QWidget>().SetEnabled(false);
        _editButton.As<QAbstractButton>().Clicked += OnEditButtonClicked;
        roomEditDialog.RoomUpdated += OnRoomUpdated;

        _layout.As<QLayout>().AddWidget(_avatarLabel.As<QWidget>());
        _layout.As<QLayout>().AddWidget(_userLabel.As<QWidget>());
        _layout.As<QLayout>().AddWidget(_titleLabel.As<QWidget>());
        _layout.As<QLayout>().AddWidget(_areaLabel.As<QWidget>());
        _layout.As<QLayout>().AddWidget(_label.As<QWidget>());
        _layout.As<QLayout>().AddWidget(_button.As<QWidget>());
        _layout.As<QLayout>().AddWidget(_editButton.As<QWidget>());

        await RefreshStatusAsync();
    }

    /// <summary>
    /// 重新读取直播间状态。账号登录后由外部调用。
    /// </summary>
    public async Task RefreshStatusAsync()
    {
        Debug.Assert(_avatarLabel is not null);
        Debug.Assert(_userLabel is not null);
        Debug.Assert(_titleLabel is not null);
        Debug.Assert(_areaLabel is not null);
        Debug.Assert(_label is not null);
        Debug.Assert(_button is not null);
        Debug.Assert(_editButton is not null);

        var user = await FetchSignInStatusAsync();
        if (user is { IsLogin: true })
        {
            _userLabel.Text = user.UserName ?? "已登录";
            await QrCodeHelper.ShowAvatarAsync(_avatarLabel, client.Client, user.Face, AvatarSize, logger);
        }
        else
        {
            _userLabel.Text = "未登录";
            _avatarLabel.As<QWidget>().Hide();
        }

        var room = await FetchRoomInfoAsync();

        if (room is null)
        {
            LogRoomInfoUnavailable();
            _titleLabel.As<QWidget>().Hide();
            _areaLabel.As<QWidget>().Hide();
            _label.Text = "请先登录 B 站账号，并确保账号已开通直播间。";
            _label.As<QWidget>().Show();
            UpdateActionButton(living: false);
            _button.As<QWidget>().SetEnabled(false);
            _editButton.As<QWidget>().SetEnabled(false);
            return;
        }

        _roomId = room.RoomId;
        _parentAreaId = room.ParentAreaId;
        _areaId = room.AreaId;
        _title = room.Title;
        _living = room.LiveStatus is LiveStatus.Living;
        _titleLabel.Text = $"标题：{room.Title}";
        _titleLabel.As<QWidget>().Show();
        _areaLabel.Text = $"分区：{room.ParentAreaName} / {room.AreaName}";
        _areaLabel.As<QWidget>().Show();
        LogRoomStatusRefreshed(_roomId, _areaId, _living);
        UpdateActionButton(_living);
        _button.As<QWidget>().SetEnabled(true);
        _editButton.As<QWidget>().SetEnabled(true);
        _label.As<QWidget>().Hide();
    }

    private void OnEditButtonClicked(object? sender, QAbstractButtonClickedEventArgs e)
        => roomEditDialog.Show(_roomId, _title, _parentAreaId, _areaId);

    private void OnRoomUpdated() => _ = RefreshStatusAsync();

    private async void OnButtonClicked(object? sender, QAbstractButtonClickedEventArgs e)
    {
        Debug.Assert(_label is not null);
        Debug.Assert(_button is not null);

        _button.As<QWidget>().SetEnabled(false);
        bool biliLiveStarted = false;
        try
        {
            if (_living)
            {
                LogStoppingLive(_roomId);
                _label.Text = "正在关播…";
                _label.As<QWidget>().Show();
                streaming.Stop();
                await client.StopLiveAsync(_roomId);

                _living = false;
                _label.As<QWidget>().Hide();
                UpdateActionButton(_living);
                LogLiveStopped(_roomId);
            }
            else
            {
                if (_roomId <= 0 || _areaId <= 0)
                    throw new InvalidOperationException("请先登录 B 站账号，并确保账号已开通直播间。");

                LogStartingLive(_roomId, _areaId);
                _label.Text = "正在开播…";
                _label.As<QWidget>().Show();
                var result = await client.StartLiveAsync(_roomId, _areaId);
                biliLiveStarted = true;

                var rtmp = result.Rtmp
                    ?? result.Protocols?.FirstOrDefault(i => i.Protocol?.Contains("rtmp", StringComparison.OrdinalIgnoreCase) is true);
                if (rtmp is null || string.IsNullOrWhiteSpace(rtmp.Address) || string.IsNullOrWhiteSpace(rtmp.Code))
                    throw new InvalidOperationException("B 站未返回有效的推流地址或推流码。");

                streaming.Start(rtmp.Address, rtmp.Code);

                _living = true;
                _label.As<QWidget>().Hide();
                UpdateActionButton(_living);
                LogLiveStarted(_roomId);
            }
        }
        catch (BiliApiResultException ex) when (ex.Code is 60024 or 60043)
        {
            LogFaceAuthenticationRequired(ex.Code);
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
            _label.Text = $"操作失败：{ex.Message}";
            _label.As<QWidget>().Show();
            UpdateActionButton(_living);
        }
        finally
        {
            _button.As<QWidget>().SetEnabled(true);
        }
    }

    private void ShowFaceAuthentication(BiliApiResultException exception)
    {
        Debug.Assert(_label is not null);
        Debug.Assert(_button is not null);

        try
        {
            var result = exception.ResponseData.Deserialize(BiliJsonSerializerContext.Default.LiveStartLiveData);
            if (result?.Qr is not { Length: > 0 } url)
            {
                _label.Text = $"开播失败：{exception.Message}";
                return;
            }

            faceAuthDialog.Show(url);
            _label.Text = "目标分区需要人脸认证，请在弹出窗口中扫码完成认证后重试。";
            _label.As<QWidget>().Show();
            UpdateActionButton(living: false);
        }
        catch (Exception parseException)
        {
            LogFaceAuthenticationQrParseFailed(parseException);
            _label.Text = $"开播失败：{exception.Message}";
        }
    }

    private void UpdateActionButton(bool living)
    {
        Debug.Assert(_button is not null);
        _button.As<QAbstractButton>().Text = living ? "结束直播" : "开始直播";
        _button.As<QWidget>().StyleSheet = living ? StopButtonStyle : StartButtonStyle;
    }

    private async Task<NavigationUserInfo?> FetchSignInStatusAsync()
    {
        try
        {
            return await client.GetNavigationUserInfoAsync();
        }
        catch (Exception ex)
        {
            LogSignInStatusLookupFailed(ex);
            return null;
        }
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
        if (_disposed)
            return;

        if (disposing)
        {
            roomEditDialog.RoomUpdated -= OnRoomUpdated;

            if (_editButton is not null)
            {
                _editButton.As<QAbstractButton>().Clicked -= OnEditButtonClicked;
                _editButton.Dispose();
                _editButton = null;
            }

            if (_button is not null)
            {
                _button.As<QAbstractButton>().Clicked -= OnButtonClicked;
                _button.Dispose();
                _button = null;
            }

            _areaLabel?.Dispose();
            _areaLabel = null;
            _titleLabel?.Dispose();
            _titleLabel = null;
            _userLabel?.Dispose();
            _userLabel = null;
            _avatarLabel?.Dispose();
            _avatarLabel = null;
            _label?.Dispose();
            _label = null;
            _layout?.Dispose();
            _layout = null;
        }

        _disposed = true;
        base.Dispose(disposing);
    }

    [LoggerMessage(Level = LogLevel.Debug, Message = "获取 B 站登录用户信息失败")]
    private partial void LogSignInStatusLookupFailed(Exception exception);

    [LoggerMessage(Level = LogLevel.Debug, Message = "未获取到 B 站直播间信息")]
    private partial void LogRoomInfoUnavailable();

    [LoggerMessage(Level = LogLevel.Information, Message = "已刷新直播间状态（房间：{RoomId}，分区：{AreaId}，直播中：{Living}）")]
    private partial void LogRoomStatusRefreshed(long roomId, long areaId, bool living);

    [LoggerMessage(Level = LogLevel.Information, Message = "正在开启 B 站直播（房间：{RoomId}，分区：{AreaId}）")]
    private partial void LogStartingLive(long roomId, long areaId);

    [LoggerMessage(Level = LogLevel.Information, Message = "B 站直播已开启（房间：{RoomId}）")]
    private partial void LogLiveStarted(long roomId);

    [LoggerMessage(Level = LogLevel.Information, Message = "正在关闭 B 站直播（房间：{RoomId}）")]
    private partial void LogStoppingLive(long roomId);

    [LoggerMessage(Level = LogLevel.Information, Message = "B 站直播已关闭（房间：{RoomId}）")]
    private partial void LogLiveStopped(long roomId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "B 站开播需要人脸认证（错误码：{Code}）")]
    private partial void LogFaceAuthenticationRequired(long code);

    [LoggerMessage(Level = LogLevel.Warning, Message = "OBS 推流启动失败后回滚 B 站开播状态失败")]
    private partial void LogLiveStartRollbackFailed(Exception exception);

    [LoggerMessage(Level = LogLevel.Error, Message = "直播间操作失败")]
    private partial void LogFailed(Exception exception);

    [LoggerMessage(Level = LogLevel.Debug, Message = "获取 B 站直播间信息失败")]
    private partial void LogRoomInfoLookupFailed(Exception exception);

    [LoggerMessage(Level = LogLevel.Warning, Message = "解析 B 站人脸认证二维码失败")]
    private partial void LogFaceAuthenticationQrParseFailed(Exception exception);
}
