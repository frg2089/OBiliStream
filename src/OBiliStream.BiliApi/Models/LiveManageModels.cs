using System.Text.Json.Serialization;

namespace OBiliStream.BiliApi.Models;

/// <summary>
/// 直播间信息变动结果（<c>room/v1/Room/update</c> 与 <c>xlive/app-blink/v1/preLive/UpdatePreLiveInfo</c>）。
/// </summary>
public sealed record class LiveRoomUpdateData(
    [property: JsonPropertyName("sub_session_key")] string? SubSessionKey,
    [property: JsonPropertyName("audit_info")] LiveAuditInfo? AuditInfo);

/// <summary>
/// 标题审核信息。
/// </summary>
public sealed record class LiveAuditInfo(
    [property: JsonPropertyName("audit_title_reason")] string? AuditTitleReason,
    [property: JsonPropertyName("audit_title_status")] long? AuditTitleStatus,
    [property: JsonPropertyName("audit_title")] string? AuditTitle,
    [property: JsonPropertyName("update_title")] string? UpdateTitle);

/// <summary>
/// 开通直播间结果（<c>xlive/app-blink/v1/preLive/CreateRoom</c>）。
/// </summary>
public sealed record class LiveCreateRoomData(
    [property: JsonPropertyName("roomID")] string? RoomId);

/// <summary>
/// 开播结果（<c>room/v1/Room/startLive</c>）。
/// </summary>
public sealed record class LiveStartLiveData(
    [property: JsonPropertyName("change")] long Change,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("room_type")] long RoomType,
    [property: JsonPropertyName("rtmp")] LiveRtmpInfo? Rtmp,
    [property: JsonPropertyName("protocols")] IReadOnlyList<LiveRtmpInfo>? Protocols,
    [property: JsonPropertyName("try_time")] string? TryTime,
    [property: JsonPropertyName("live_key")] string? LiveKey,
    [property: JsonPropertyName("sub_session_key")] string? SubSessionKey,
    [property: JsonPropertyName("notice")] LiveStartLiveNotice? Notice,
    [property: JsonPropertyName("qr")] string? Qr,
    [property: JsonPropertyName("need_face_auth")] bool? NeedFaceAuth,
    [property: JsonPropertyName("service_source")] string? ServiceSource,
    [property: JsonPropertyName("rtmp_backup")] string? RtmpBackup,
    [property: JsonPropertyName("up_stream_extra")] LiveUpStreamExtra? UpStreamExtra);

/// <summary>
/// RTMP 推流地址信息。
/// </summary>
public sealed record class LiveRtmpInfo(
    [property: JsonPropertyName("protocol")] string? Protocol,
    [property: JsonPropertyName("addr")] string Address,
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("new_link")] string? NewLink,
    [property: JsonPropertyName("provider")] string? Provider,
    [property: JsonPropertyName("type")] long? Type);

/// <summary>
/// 开播提示信息。
/// </summary>
public sealed record class LiveStartLiveNotice(
    [property: JsonPropertyName("type")] long Type,
    [property: JsonPropertyName("status")] long Status,
    [property: JsonPropertyName("title")] string? Title,
    [property: JsonPropertyName("msg")] string? Message,
    [property: JsonPropertyName("button_text")] string? ButtonText,
    [property: JsonPropertyName("button_url")] string? ButtonUrl);

/// <summary>
/// 主播推流额外信息。
/// </summary>
public sealed record class LiveUpStreamExtra(
    [property: JsonPropertyName("isp")] string? InternetServiceProvider);

/// <summary>
/// 关播结果（<c>room/v1/Room/stopLive</c>）。
/// </summary>
public sealed record class LiveStopLiveData(
    [property: JsonPropertyName("change")] long Change,
    [property: JsonPropertyName("status")] string Status);

/// <summary>
/// PC 直播姬版本信息（<c>xlive/app-blink/v1/liveVersionInfo/getHomePageLiveVersion</c>）。
/// </summary>
public sealed record class HomePageLiveVersion(
    [property: JsonPropertyName("curr_version")] string CurrentVersion,
    [property: JsonPropertyName("build")] long Build,
    [property: JsonPropertyName("instruction")] string Instruction,
    [property: JsonPropertyName("file_size")] string FileSize,
    [property: JsonPropertyName("file_md5")] string FileMd5,
    [property: JsonPropertyName("content")] string Content,
    [property: JsonPropertyName("download_url")] string DownloadUrl,
    [property: JsonPropertyName("hdiffpatch_switch")] long? HdiffpatchSwitch);
