using System.Text.Json.Serialization;

namespace OBiliStream.BiliApi.Models;

/// <summary>
/// 直播间禁言列表（<c>xlive/web-ucenter/v1/banned/GetSilentUserList</c>）。
/// </summary>
public sealed record class LiveSilentUserList(
    [property: JsonPropertyName("data")] IReadOnlyList<LiveSilentUser> Users,
    [property: JsonPropertyName("total")] long Total,
    [property: JsonPropertyName("total_page")] long TotalPage);

/// <summary>
/// 被禁言的观众。
/// </summary>
public sealed record class LiveSilentUser(
    [property: JsonPropertyName("tuid")] long TargetUid,
    [property: JsonPropertyName("tname")] string TargetName,
    [property: JsonPropertyName("uid")] long OperatorUid,
    [property: JsonPropertyName("name")] string OperatorName,
    [property: JsonPropertyName("ctime")] string CreateTime,
    [property: JsonPropertyName("id")] long Id,
    [property: JsonPropertyName("is_anchor")] long IsAnchor,
    [property: JsonPropertyName("face")] string Face,
    [property: JsonPropertyName("admin_level")] long AdminLevel);

/// <summary>
/// 直播回放列表（<c>xlive/app-blink/v1/anchorVideo/AnchorGetReplayList</c>）。
/// </summary>
public sealed record class LiveReplayList(
    [property: JsonPropertyName("replay_info")] IReadOnlyList<LiveReplayInfo>? ReplayInfo,
    [property: JsonPropertyName("pagination")] LiveReplayPagination Pagination,
    [property: JsonPropertyName("archive_flag")] bool? ArchiveFlag,
    [property: JsonPropertyName("can_edit")] long? CanEdit,
    [property: JsonPropertyName("can_upload")] bool? CanUpload,
    [property: JsonPropertyName("has_third_platform_live")] bool? HasThirdPlatformLive);

/// <summary>
/// 单个直播回放。
/// </summary>
public sealed record class LiveReplayInfo(
    [property: JsonPropertyName("replay_id")] long ReplayId,
    [property: JsonPropertyName("live_info")] LiveReplayLiveInfo LiveInfo,
    [property: JsonPropertyName("video_info")] LiveReplayVideoInfo VideoInfo,
    [property: JsonPropertyName("alarm_info")] LiveReplayAlarmInfo? AlarmInfo,
    [property: JsonPropertyName("room_id")] long RoomId,
    [property: JsonPropertyName("live_key")] string LiveKey,
    [property: JsonPropertyName("start_time")] long StartTime,
    [property: JsonPropertyName("end_time")] long EndTime);

/// <summary>
/// 回放对应的直播信息。
/// </summary>
public sealed record class LiveReplayLiveInfo(
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("cover")] string Cover,
    [property: JsonPropertyName("live_time")] long LiveTime,
    [property: JsonPropertyName("live_type")] long? LiveType,
    [property: JsonPropertyName("platform")] string Platform);

/// <summary>
/// 回放视频信息。
/// </summary>
public sealed record class LiveReplayVideoInfo(
    [property: JsonPropertyName("replay_status")] long ReplayStatus,
    [property: JsonPropertyName("estimated_time")] string EstimatedTime,
    [property: JsonPropertyName("duration")] long Duration,
    [property: JsonPropertyName("download_url")] string? DownloadUrl,
    [property: JsonPropertyName("alert_code")] long? AlertCode,
    [property: JsonPropertyName("alert_message")] string? AlertMessage);

/// <summary>
/// 回放合成警报。
/// </summary>
public sealed record class LiveReplayAlarmInfo(
    [property: JsonPropertyName("code")] long Code,
    [property: JsonPropertyName("message")] string Message,
    [property: JsonPropertyName("cur_time")] long CurrentTime,
    [property: JsonPropertyName("is_ban_publish")] bool? IsBanPublish);

/// <summary>
/// 回放分页信息。
/// </summary>
public sealed record class LiveReplayPagination(
    [property: JsonPropertyName("page")] long Page,
    [property: JsonPropertyName("page_size")] long PageSize,
    [property: JsonPropertyName("total")] long Total);
