using System.Text.Json.Serialization;

namespace OBiliStream.BiliApi.Models;

/// <summary>
/// 直播间基础信息（<c>room/v1/Room/get_info</c> 的 <c>data</c> 字段）。
/// </summary>
public sealed record class LiveRoomInfoData(
    [property: JsonPropertyName("uid")] long Uid,
    [property: JsonPropertyName("room_id")] long RoomId,
    [property: JsonPropertyName("short_id")] long ShortId,
    [property: JsonPropertyName("attention")] long Attention,
    [property: JsonPropertyName("online")] long Online,
    [property: JsonPropertyName("is_portrait")] bool IsPortrait,
    [property: JsonPropertyName("description")] string Description,
    [property: JsonPropertyName("live_status")] LiveStatus LiveStatus,
    [property: JsonPropertyName("area_id")] long AreaId,
    [property: JsonPropertyName("parent_area_id")] long ParentAreaId,
    [property: JsonPropertyName("parent_area_name")] string ParentAreaName,
    [property: JsonPropertyName("old_area_id")] long OldAreaId,
    [property: JsonPropertyName("background")] string Background,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("user_cover")] string UserCover,
    [property: JsonPropertyName("keyframe")] string Keyframe,
    [property: JsonPropertyName("is_strict_room")] bool IsStrictRoom,
    [property: JsonPropertyName("live_time")] string LiveTime,
    [property: JsonPropertyName("tags")] string Tags,
    [property: JsonPropertyName("is_anchor")] long IsAnchor,
    [property: JsonPropertyName("room_silent_type")] string RoomSilentType,
    [property: JsonPropertyName("room_silent_level")] long RoomSilentLevel,
    [property: JsonPropertyName("room_silent_second")] long RoomSilentSecond,
    [property: JsonPropertyName("area_name")] string AreaName,
    [property: JsonPropertyName("pendants")] string? Pendants,
    [property: JsonPropertyName("area_pendants")] string? AreaPendants,
    [property: JsonPropertyName("hot_words")] IReadOnlyList<string>? HotWords,
    [property: JsonPropertyName("hot_words_status")] long HotWordsStatus,
    [property: JsonPropertyName("verify")] string Verify,
    [property: JsonPropertyName("new_pendants")] NewPendants? NewPendants,
    [property: JsonPropertyName("up_session")] string? UpSession,
    [property: JsonPropertyName("pk_status")] long PkStatus,
    [property: JsonPropertyName("pk_id")] long PkId,
    [property: JsonPropertyName("battle_id")] long BattleId,
    [property: JsonPropertyName("allow_change_area_time")] long AllowChangeAreaTime,
    [property: JsonPropertyName("allow_upload_cover_time")] long AllowUploadCoverTime,
    [property: JsonPropertyName("studio_info")] LiveStudioInfo? StudioInfo);

/// <summary>
/// 直播间头像框 / 大V 信息。
/// </summary>
public sealed record class NewPendants(
    [property: JsonPropertyName("frame")] LivePendantFrame? Frame,
    [property: JsonPropertyName("badge")] LivePendantBadge? Badge,
    [property: JsonPropertyName("mobile_frame")] LivePendantFrame? MobileFrame,
    [property: JsonPropertyName("mobile_badge")] LivePendantBadge? MobileBadge);

/// <summary>
/// 直播间头像框。
/// </summary>
public sealed record class LivePendantFrame(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("value")] string Value,
    [property: JsonPropertyName("position")] long Position,
    [property: JsonPropertyName("desc")] string Desc,
    [property: JsonPropertyName("area")] long Area,
    [property: JsonPropertyName("area_old")] long AreaOld,
    [property: JsonPropertyName("bg_color")] string BackgroundColor,
    [property: JsonPropertyName("bg_pic")] string BackgroundPicture,
    [property: JsonPropertyName("use_old_area")] bool UseOldArea);

/// <summary>
/// 主播大 V 认证徽章。
/// </summary>
public sealed record class LivePendantBadge(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("position")] long Position,
    [property: JsonPropertyName("value")] string Value,
    [property: JsonPropertyName("desc")] string Desc);

/// <summary>
/// 直播间工作台信息。
/// </summary>
public sealed record class LiveStudioInfo(
    [property: JsonPropertyName("status")] long Status,
    [property: JsonPropertyName("master_list")] IReadOnlyList<long> MasterList);
