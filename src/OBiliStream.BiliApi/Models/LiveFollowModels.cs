using System.Text.Json;
using System.Text.Json.Serialization;

namespace OBiliStream.BiliApi.Models;

/// <summary>
/// 直播关注列表中的房间（<c>xlive/web-ucenter/user/following</c>）。
/// </summary>
public sealed record class LiveFollowingRoom(
    [property: JsonPropertyName("roomid")] long RoomId,
    [property: JsonPropertyName("uid")] long Uid,
    [property: JsonPropertyName("uname")] string UserName,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("face")] string Face,
    [property: JsonPropertyName("live_status")] LiveStatus LiveStatus,
    [property: JsonPropertyName("record_num")] long RecordCount,
    [property: JsonPropertyName("recent_record_id")] string RecentRecordId,
    [property: JsonPropertyName("is_attention")] long IsAttention,
    [property: JsonPropertyName("clipnum")] long ClipCount,
    [property: JsonPropertyName("fans_num")] long FansCount,
    [property: JsonPropertyName("record_live_time")] long RecordLiveTime,
    [property: JsonPropertyName("area_name_v2")] string AreaNameV2,
    [property: JsonPropertyName("room_news")] string RoomNews,
    [property: JsonPropertyName("switch")] bool Switch,
    [property: JsonPropertyName("watch_icon")] string WatchIcon,
    [property: JsonPropertyName("text_small")] string TextSmall,
    [property: JsonPropertyName("room_cover")] string RoomCover,
    [property: JsonPropertyName("parent_area_id")] long ParentAreaId,
    [property: JsonPropertyName("area_id")] long AreaId,
    [property: JsonPropertyName("area_name")] string? AreaName,
    [property: JsonPropertyName("area_value")] string? AreaValue,
    [property: JsonPropertyName("tags")] string? Tags,
    [property: JsonPropertyName("recent_record_id_v2")] string? RecentRecordIdV2,
    [property: JsonPropertyName("record_num_v2")] long? RecordCountV2);

/// <summary>
/// 用户关注的所有主播的直播情况（<c>xlive/web-ucenter/user/following</c>）。
/// </summary>
public sealed record class LiveFollowingList(
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("pageSize")] long PageSize,
    [property: JsonPropertyName("totalPage")] long TotalPage,
    [property: JsonPropertyName("list")] IReadOnlyList<LiveFollowingRoom> List,
    [property: JsonPropertyName("count")] long Count,
    [property: JsonPropertyName("never_lived_count")] long NeverLivedCount,
    [property: JsonPropertyName("live_count")] long LiveCount,
    [property: JsonPropertyName("never_lived_faces")] IReadOnlyList<JsonElement>? NeverLivedFaces);

/// <summary>
/// 关注列表中正在直播的主播（<c>xlive/web-ucenter/v1/xfetter/GetWebList</c>）。
/// </summary>
public sealed record class LiveFollowWebList(
    [property: JsonPropertyName("rooms")] IReadOnlyList<LiveFollowWebRoom> Rooms,
    [property: JsonPropertyName("list")] IReadOnlyList<LiveFollowWebRoom> List,
    [property: JsonPropertyName("count")] long Count,
    [property: JsonPropertyName("not_living_num")] long NotLivingCount);

/// <summary>
/// 关注列表中正在直播的房间。
/// </summary>
public sealed record class LiveFollowWebRoom(
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("room_id")] long RoomId,
    [property: JsonPropertyName("uid")] long Uid,
    [property: JsonPropertyName("online")] long Online,
    [property: JsonPropertyName("live_time")] long LiveDuration,
    [property: JsonPropertyName("live_status")] LiveStatus LiveStatus,
    [property: JsonPropertyName("short_id")] long ShortId,
    [property: JsonPropertyName("area")] long Area,
    [property: JsonPropertyName("area_name")] string AreaName,
    [property: JsonPropertyName("area_v2_id")] long AreaV2Id,
    [property: JsonPropertyName("area_v2_name")] string AreaV2Name,
    [property: JsonPropertyName("area_v2_parent_name")] string AreaV2ParentName,
    [property: JsonPropertyName("area_v2_parent_id")] long AreaV2ParentId,
    [property: JsonPropertyName("uname")] string UserName,
    [property: JsonPropertyName("face")] string Face,
    [property: JsonPropertyName("tag_name")] string TagName,
    [property: JsonPropertyName("tags")] string Tags,
    [property: JsonPropertyName("cover_from_user")] string Cover,
    [property: JsonPropertyName("keyframe")] string Keyframe,
    [property: JsonPropertyName("lock_till")] string LockTill,
    [property: JsonPropertyName("hidden_till")] string HiddenTill,
    [property: JsonPropertyName("broadcast_type")] long BroadcastType,
    [property: JsonPropertyName("is_encrypt")] bool IsEncrypted,
    [property: JsonPropertyName("link")] string Link,
    [property: JsonPropertyName("nickname")] string Nickname,
    [property: JsonPropertyName("roomname")] string RoomName,
    [property: JsonPropertyName("roomid")] long RoomIdLegacy,
    [property: JsonPropertyName("liveTime")] long LiveTime);
