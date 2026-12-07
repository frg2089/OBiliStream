using System.Text.Json.Serialization;

namespace OBiliStream.BiliApi.Models;

/// <summary>
/// 主播信息（<c>live_user/v1/Master/info</c>）。
/// </summary>
public sealed record class LiveAnchorInfo(
    [property: JsonPropertyName("info")] LiveAnchorBasicInfo Info,
    [property: JsonPropertyName("exp")] LiveAnchorExp Exp,
    [property: JsonPropertyName("follower_num")] long FollowerCount,
    [property: JsonPropertyName("room_id")] long RoomId,
    [property: JsonPropertyName("medal_name")] string MedalName,
    [property: JsonPropertyName("glory_count")] long GloryCount,
    [property: JsonPropertyName("pendant")] string Pendant,
    [property: JsonPropertyName("link_group_num")] long LinkGroupNum,
    [property: JsonPropertyName("room_news")] LiveRoomNews RoomNews);

/// <summary>
/// 主播基本信息。
/// </summary>
public sealed record class LiveAnchorBasicInfo(
    [property: JsonPropertyName("uid")] long Uid,
    [property: JsonPropertyName("uname")] string UserName,
    [property: JsonPropertyName("face")] string Face,
    [property: JsonPropertyName("official_verify")] LiveOfficialVerify OfficialVerify,
    [property: JsonPropertyName("gender")] LiveGender Gender);

/// <summary>
/// 直播间公告。
/// </summary>
public sealed record class LiveRoomNews(
    [property: JsonPropertyName("content")] string Content,
    [property: JsonPropertyName("ctime")] string CreateTime,
    [property: JsonPropertyName("ctime_text")] string CreateTimeText);

/// <summary>
/// 主播经验/等级。
/// </summary>
public sealed record class LiveAnchorExp(
    [property: JsonPropertyName("master_level")] LiveMasterLevel MasterLevel);

/// <summary>
/// 主播等级。
/// </summary>
public sealed record class LiveMasterLevel(
    [property: JsonPropertyName("level")] long Level,
    [property: JsonPropertyName("color")] long Color,
    [property: JsonPropertyName("current")] IReadOnlyList<long> Current,
    [property: JsonPropertyName("next")] IReadOnlyList<long> Next,
    [property: JsonPropertyName("anchor_score")] long? AnchorScore,
    [property: JsonPropertyName("upgrade_score")] long? UpgradeScore);

/// <summary>
/// 认证信息。
/// </summary>
public sealed record class LiveOfficialVerify(
    [property: JsonPropertyName("type")] long Type,
    [property: JsonPropertyName("desc")] string Desc,
    [property: JsonPropertyName("role")] long? Role);

/// <summary>
/// 性别：-1 保密，0 女，1 男。
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<LiveGender>))]
public enum LiveGender
{
    /// <summary>保密。</summary>
    Unknown = -1,

    /// <summary>女。</summary>
    Female = 0,

    /// <summary>男。</summary>
    Male = 1,
}

/// <summary>
/// 直播间主播信息（<c>live_user/v1/UserInfo/get_anchor_in_room</c> 的 <c>data</c> 字段）。
/// </summary>
public sealed record class LiveRoomAnchorInfo(
    [property: JsonPropertyName("info")] LiveRoomAnchorInfoDetail Info,
    [property: JsonPropertyName("level")] LiveUserLevelInfo? Level,
    [property: JsonPropertyName("san")] long San);

/// <summary>
/// 直播间主播详细信息。
/// </summary>
public sealed record class LiveRoomAnchorInfoDetail(
    [property: JsonPropertyName("uid")] long Uid,
    [property: JsonPropertyName("uname")] string UserName,
    [property: JsonPropertyName("face")] string Face,
    [property: JsonPropertyName("rank")] string Rank,
    [property: JsonPropertyName("platform_user_level")] long PlatformUserLevel,
    [property: JsonPropertyName("mobile_verify")] long MobileVerify,
    [property: JsonPropertyName("identification")] long Identification,
    [property: JsonPropertyName("official_verify")] LiveOfficialVerify OfficialVerify,
    [property: JsonPropertyName("vip_type")] long VipType,
    [property: JsonPropertyName("gender")] LiveGender Gender);

/// <summary>
/// 用户等级信息。
/// </summary>
public sealed record class LiveUserLevelInfo(
    [property: JsonPropertyName("uid")] long Uid,
    [property: JsonPropertyName("cost")] long Cost,
    [property: JsonPropertyName("rcost")] long RechargeCost,
    [property: JsonPropertyName("user_score")] string UserScore,
    [property: JsonPropertyName("vip")] long Vip,
    [property: JsonPropertyName("vip_time")] string VipTime,
    [property: JsonPropertyName("svip")] long Svip,
    [property: JsonPropertyName("svip_time")] string SvipTime,
    [property: JsonPropertyName("update_time")] string UpdateTime,
    [property: JsonPropertyName("master_level")] LiveMasterLevel MasterLevel,
    [property: JsonPropertyName("user_level")] long UserLevel,
    [property: JsonPropertyName("color")] long Color,
    [property: JsonPropertyName("anchor_score")] long AnchorScore);
