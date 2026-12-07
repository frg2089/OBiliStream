using System.Text.Json;
using System.Text.Json.Serialization;

namespace OBiliStream.BiliApi.Models;

/// <summary>
/// 大航海成员榜单（<c>xlive/app-room/v2/guardTab/topListNew</c>）。
/// </summary>
public sealed record class LiveGuardTopList(
    [property: JsonPropertyName("info")] LiveGuardTopInfo? Info,
    [property: JsonPropertyName("top3")] IReadOnlyList<LiveGuardMember>? Top3,
    [property: JsonPropertyName("list")] IReadOnlyList<LiveGuardMember>? List,
    [property: JsonPropertyName("my_follow_info")] JsonElement? MyFollowInfo,
    [property: JsonPropertyName("guard_warn")] JsonElement? GuardWarn,
    [property: JsonPropertyName("exist_benefit")] bool? ExistBenefit,
    [property: JsonPropertyName("remind_benefit")] string? RemindBenefit,
    [property: JsonPropertyName("ab")] JsonElement? Ab,
    [property: JsonPropertyName("remind_msg")] string? RemindMessage);

/// <summary>
/// 大航海榜单概况。
/// </summary>
public sealed record class LiveGuardTopInfo(
    [property: JsonPropertyName("num")] long Total,
    [property: JsonPropertyName("page")] long PageCount,
    [property: JsonPropertyName("now")] long CurrentPage,
    [property: JsonPropertyName("achievement_level")] long AchievementLevel,
    [property: JsonPropertyName("anchor_guard_achieve_level")] long AnchorGuardAchieveLevel,
    [property: JsonPropertyName("buy_guard_icon_src")] string BuyGuardIconSource);

/// <summary>
/// 大航海成员。
/// </summary>
public sealed record class LiveGuardMember(
    [property: JsonPropertyName("ruid")] long RoomId,
    [property: JsonPropertyName("rank")] long Rank,
    [property: JsonPropertyName("accompany")] long AccompanyDays,
    [property: JsonPropertyName("uinfo")] LiveGuardMemberUser? UserInfo,
    [property: JsonPropertyName("score")] long Score);

/// <summary>
/// 大航海成员的用户信息。
/// </summary>
public sealed record class LiveGuardMemberUser(
    [property: JsonPropertyName("uid")] long Uid,
    [property: JsonPropertyName("base")] LiveGuardMemberBase? Base,
    [property: JsonPropertyName("medal")] LiveGuardMedalInfo? Medal,
    [property: JsonPropertyName("guard")] LiveDanmakuGuardInfo? Guard);

/// <summary>
/// 大航海成员基础信息。
/// </summary>
public sealed record class LiveGuardMemberBase(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("face")] string Face,
    [property: JsonPropertyName("name_color")] long? NameColor,
    [property: JsonPropertyName("is_mystery")] bool? IsMystery,
    [property: JsonPropertyName("official_info")] LiveOfficialVerify? OfficialInfo,
    [property: JsonPropertyName("name_color_str")] string? NameColorText);

/// <summary>
/// 粉丝团成员榜单（<c>xlive/general-interface/v1/rank/getFansMembersRank</c>）。
/// </summary>
public sealed record class LiveFansMembersRank(
    [property: JsonPropertyName("item")] IReadOnlyList<LiveFansMember> Items,
    [property: JsonPropertyName("num")] long Total,
    [property: JsonPropertyName("medal_status")] long MedalStatus);

/// <summary>
/// 粉丝团成员。
/// </summary>
public sealed record class LiveFansMember(
    [property: JsonPropertyName("user_rank")] long UserRank,
    [property: JsonPropertyName("uid")] long Uid,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("face")] string Face,
    [property: JsonPropertyName("score")] long Score,
    [property: JsonPropertyName("medal_name")] string MedalName,
    [property: JsonPropertyName("level")] long Level,
    [property: JsonPropertyName("target_id")] long TargetId,
    [property: JsonPropertyName("special")] string Special,
    [property: JsonPropertyName("guard_level")] GuardLevel GuardLevel,
    [property: JsonPropertyName("medal_color_start")] long MedalColorStart,
    [property: JsonPropertyName("medal_color_end")] long MedalColorEnd,
    [property: JsonPropertyName("medal_color_border")] long MedalColorBorder,
    [property: JsonPropertyName("guard_icon")] string GuardIcon,
    [property: JsonPropertyName("honor_icon")] string HonorIcon,
    [property: JsonPropertyName("uinfo_medal")] LiveGuardMedalInfo? MedalDetail,
    [property: JsonPropertyName("is_pokeable")] bool? IsPokeable);

/// <summary>
/// 直播间贡献榜（<c>xlive/general-interface/v1/rank/getOnlineGoldRank</c>）。
/// </summary>
public sealed record class LiveOnlineGoldRank(
    [property: JsonPropertyName("onlineNum")] long OnlineCount,
    [property: JsonPropertyName("OnlineRankItem")] IReadOnlyList<LiveOnlineGoldRankItem> Items);

/// <summary>
/// 贡献榜条目。
/// </summary>
public sealed record class LiveOnlineGoldRankItem(
    [property: JsonPropertyName("userRank")] long UserRank,
    [property: JsonPropertyName("uid")] long Uid,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("face")] string Face,
    [property: JsonPropertyName("score")] long Score,
    [property: JsonPropertyName("medalInfo")] JsonElement? MedalInfo,
    [property: JsonPropertyName("guard_level")] GuardLevel GuardLevel,
    [property: JsonPropertyName("wealth_level")] long WealthLevel,
    [property: JsonPropertyName("is_mystery")] bool? IsMystery,
    [property: JsonPropertyName("uinfo")] LiveGuardMemberUser? UserInfo);
