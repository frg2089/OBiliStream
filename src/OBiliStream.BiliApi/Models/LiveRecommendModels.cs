using System.Text.Json;
using System.Text.Json.Serialization;

namespace OBiliStream.BiliApi.Models;
/// <summary>
/// 直播推荐房间（<c>xlive/web-interface/v1/webMain/getMoreRecList</c>）。
/// </summary>
public sealed record class LiveRecommendList(
    [property: JsonPropertyName("recommend_room_list")] IReadOnlyList<LiveRecommendRoom> Rooms,
    [property: JsonPropertyName("top_room_id")] long? TopRoomId);
/// <summary>
/// 推荐的直播间。
/// </summary>
public sealed record class LiveRecommendRoom(
    [property: JsonPropertyName("head_box")] JsonElement? HeadBox,
    [property: JsonPropertyName("area_v2_id")] long AreaId,
    [property: JsonPropertyName("area_v2_parent_id")] long ParentAreaId,
    [property: JsonPropertyName("area_v2_name")] string AreaName,
    [property: JsonPropertyName("area_v2_parent_name")] string ParentAreaName,
    [property: JsonPropertyName("broadcast_type")] long BroadcastType,
    [property: JsonPropertyName("cover")] string Cover,
    [property: JsonPropertyName("link")] string Link,
    [property: JsonPropertyName("online")] long Online,
    [property: JsonPropertyName("roomid")] long RoomId,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("uname")] string UserName,
    [property: JsonPropertyName("face")] string Face,
    [property: JsonPropertyName("verify")] LiveOfficialVerify? Verify,
    [property: JsonPropertyName("uid")] long Uid,
    [property: JsonPropertyName("keyframe")] string Keyframe,
    [property: JsonPropertyName("is_auto_play")] long? IsAutoPlay,
    [property: JsonPropertyName("head_box_type")] long? HeadBoxType,
    [property: JsonPropertyName("flag")] long? Flag,
    [property: JsonPropertyName("session_id")] string? SessionId,
    [property: JsonPropertyName("show_callback")] string? ShowCallback,
    [property: JsonPropertyName("click_callback")] string? ClickCallback,
    [property: JsonPropertyName("special_id")] long? SpecialId,
    [property: JsonPropertyName("watched_show")] LiveWatchedShow? WatchedShow,
    [property: JsonPropertyName("is_ai")] bool? IsAi,
    [property: JsonPropertyName("live_key")] string? LiveKey);
/// <summary>
/// “x 人看过”提示。
/// </summary>
public sealed record class LiveWatchedShow(
    [property: JsonPropertyName("switch")] bool Switch,
    [property: JsonPropertyName("num")] long Count,
    [property: JsonPropertyName("text_small")] string SmallText,
    [property: JsonPropertyName("text_large")] string LargeText,
    [property: JsonPropertyName("icon")] string Icon,
    [property: JsonPropertyName("icon_location")] System.Text.Json.JsonElement? IconLocation,
    [property: JsonPropertyName("icon_web")] string IconWeb);
/// <summary>
/// 直播心跳结果（<c>live-trace.bilibili.com/xlive/rdata-interface/v1/heartbeat/webHeartBeat</c>）。
/// </summary>
public sealed record class LiveHeartbeatResult(
    [property: JsonPropertyName("next_interval")] long NextInterval);
/// <summary>
/// 直播场次数据（<c>xlive/app-blink/v1/live/StopLiveData</c>）。
/// </summary>
public sealed record class LiveSessionData(
    [property: JsonPropertyName("LiveTime")] long LiveTime,
    [property: JsonPropertyName("AddFans")] long AddedFans,
    [property: JsonPropertyName("HamsterRmb")] long HamsterRmb,
    [property: JsonPropertyName("NewFansClub")] long NewFansClub,
    [property: JsonPropertyName("DanmuNum")] long DanmakuCount,
    [property: JsonPropertyName("MaxOnline")] long MaxOnline,
    [property: JsonPropertyName("WatchedCount")] long WatchedCount);
/// <summary>
/// 直播表现（<c>xlive/app-blink/v1/date/Overview</c>）。
/// </summary>
public sealed record class LiveOverviewData(
    [property: JsonPropertyName("graph")] IReadOnlyList<LiveOverviewCategory> Graph,
    [property: JsonPropertyName("propose")] JsonElement? Propose);
/// <summary>
/// 直播表现的单项数据。
/// </summary>
public sealed record class LiveOverviewCategory(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("index")] string Index,
    [property: JsonPropertyName("me")] double Me,
    [property: JsonPropertyName("max")] double Max,
    [property: JsonPropertyName("aver")] double Average);
