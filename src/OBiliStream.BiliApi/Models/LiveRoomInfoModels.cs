using System.Text.Json.Serialization;

namespace OBiliStream.BiliApi.Models;

/// <summary>
/// 根据用户 mid 查询到的直播间状态（<c>room/v1/Room/getRoomInfoOld</c>）。
/// </summary>
public sealed record class LiveRoomInfoDataFromMid(
    [property: JsonPropertyName("roomStatus")] long RoomStatus,
    [property: JsonPropertyName("roundStatus")] long RoundStatus,
    [property: JsonPropertyName("live_status")] LiveStatus LiveStatus,
    [property: JsonPropertyName("url")] string Url,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("cover")] string Cover,
    [property: JsonPropertyName("online")] long Online,
    [property: JsonPropertyName("roomid")] long Roomid,
    [property: JsonPropertyName("broadcast_type")] long BroadcastType,
    [property: JsonPropertyName("online_hidden")] long OnlineHidden,
    [property: JsonPropertyName("link")] string? Link);

/// <summary>
/// 直播间初始化信息（<c>room/v1/Room/room_init</c>）。
/// </summary>
public sealed record class LiveRoomInitData(
    [property: JsonPropertyName("room_id")] long RoomId,
    [property: JsonPropertyName("short_id")] long ShortId,
    [property: JsonPropertyName("uid")] long Uid,
    [property: JsonPropertyName("need_p2p")] long NeedP2p,
    [property: JsonPropertyName("is_hidden")] bool IsHidden,
    [property: JsonPropertyName("is_locked")] bool IsLocked,
    [property: JsonPropertyName("is_portrait")] bool IsPortrait,
    [property: JsonPropertyName("live_status")] LiveStatus LiveStatus,
    [property: JsonPropertyName("hidden_till")] long HiddenTill,
    [property: JsonPropertyName("lock_till")] long LockTill,
    [property: JsonPropertyName("encrypted")] bool Encrypted,
    [property: JsonPropertyName("pwd_verified")] bool PasswordVerified,
    [property: JsonPropertyName("live_time")] long LiveTime,
    [property: JsonPropertyName("room_shield")] long RoomShield,
    [property: JsonPropertyName("is_sp")] long IsSp,
    [property: JsonPropertyName("special_type")] long SpecialType);

/// <summary>
/// 直播间基本信息（批量接口 <c>getRoomBaseInfo</c> 中的单个房间）。
/// </summary>
public sealed record class LiveRoomBaseInfo(
    [property: JsonPropertyName("room_id")] long RoomId,
    [property: JsonPropertyName("uid")] long Uid,
    [property: JsonPropertyName("area_id")] long AreaId,
    [property: JsonPropertyName("live_status")] LiveStatus LiveStatus,
    [property: JsonPropertyName("live_url")] string LiveUrl,
    [property: JsonPropertyName("parent_area_id")] long ParentAreaId,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("parent_area_name")] string ParentAreaName,
    [property: JsonPropertyName("area_name")] string AreaName,
    [property: JsonPropertyName("live_time")] string LiveTime,
    [property: JsonPropertyName("description")] string Description,
    [property: JsonPropertyName("tags")] string Tags,
    [property: JsonPropertyName("attention")] long Attention,
    [property: JsonPropertyName("online")] long Online,
    [property: JsonPropertyName("short_id")] long ShortId,
    [property: JsonPropertyName("uname")] string UserName,
    [property: JsonPropertyName("cover")] string Cover,
    [property: JsonPropertyName("background")] string Background,
    [property: JsonPropertyName("join_slide")] long JoinSlide,
    [property: JsonPropertyName("live_id")] long LiveId,
    [property: JsonPropertyName("live_id_str")] string LiveIdStr,
    [property: JsonPropertyName("lock_status")] long? LockStatus,
    [property: JsonPropertyName("hidden_status")] long? HiddenStatus,
    [property: JsonPropertyName("is_encrypted")] bool? IsEncrypted);

/// <summary>
/// 批量查询直播间基础信息（<c>xlive/web-room/v1/index/getRoomBaseInfo</c>）。
/// </summary>
public sealed record class LiveRoomBaseInfoList(
    [property: JsonPropertyName("by_uids")] IReadOnlyDictionary<string, LiveRoomBaseInfo>? ByUids,
    [property: JsonPropertyName("by_room_ids")] IReadOnlyDictionary<string, LiveRoomBaseInfo> ByRoomIds);

/// <summary>
/// 批量查询直播间状态（<c>room/v1/Room/get_status_info_by_uids</c>）。
/// </summary>
/// <remarks>
/// 返回对象的键是主播 mid。
/// </remarks>
public sealed record class LiveRoomStatusInfo(
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("room_id")] long RoomId,
    [property: JsonPropertyName("uid")] long Uid,
    [property: JsonPropertyName("online")] long Online,
    [property: JsonPropertyName("live_time")] long LiveTime,
    [property: JsonPropertyName("live_status")] LiveStatus LiveStatus,
    [property: JsonPropertyName("short_id")] long ShortId,
    [property: JsonPropertyName("area")] long Area,
    [property: JsonPropertyName("area_name")] string AreaName,
    [property: JsonPropertyName("area_v2_id")] long AreaV2Id,
    [property: JsonPropertyName("area_v2_name")] string AreaV2Name,
    [property: JsonPropertyName("area_v2_parent_id")] long AreaV2ParentId,
    [property: JsonPropertyName("area_v2_parent_name")] string AreaV2ParentName,
    [property: JsonPropertyName("uname")] string UserName,
    [property: JsonPropertyName("face")] string Face,
    [property: JsonPropertyName("tag_name")] string TagName,
    [property: JsonPropertyName("tags")] string Tags,
    [property: JsonPropertyName("cover_from_user")] string CoverFromUser,
    [property: JsonPropertyName("keyframe")] string Keyframe,
    [property: JsonPropertyName("lock_till")] string LockTill,
    [property: JsonPropertyName("hidden_till")] string HiddenTill,
    [property: JsonPropertyName("broadcast_type")] long BroadcastType);
