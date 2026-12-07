using System.Text.Json.Serialization;

namespace OBiliStream.BiliApi.Models;

/// <summary>
/// 直播流水（<c>xlive/revenue/v1/giftStream/getReceivedGiftStreamNextList</c>）。
/// </summary>
public sealed record class LiveGiftStream(
    [property: JsonPropertyName("list")] IReadOnlyList<LiveGiftStreamItem> List,
    [property: JsonPropertyName("has_more")] long HasMore,
    [property: JsonPropertyName("total_hamster")] long TotalHamster);

/// <summary>
/// 直播流水中的一条记录。
/// </summary>
public sealed record class LiveGiftStreamItem(
    [property: JsonPropertyName("uid")] long Uid,
    [property: JsonPropertyName("uname")] string UserName,
    [property: JsonPropertyName("time")] string Time,
    [property: JsonPropertyName("gift_id")] long GiftId,
    [property: JsonPropertyName("gift_name")] string GiftName,
    [property: JsonPropertyName("gift_img")] string GiftImage,
    [property: JsonPropertyName("gift_num")] long GiftCount,
    [property: JsonPropertyName("hamster")] long Hamster,
    [property: JsonPropertyName("gold")] long Gold,
    [property: JsonPropertyName("silver")] long Silver,
    [property: JsonPropertyName("ios_hamster")] long IosHamster,
    [property: JsonPropertyName("normal_hamster")] long NormalHamster,
    [property: JsonPropertyName("ios_gold")] long IosGold,
    [property: JsonPropertyName("normal_gold")] long NormalGold,
    [property: JsonPropertyName("is_hybrid")] bool IsHybrid,
    [property: JsonPropertyName("id")] long Id,
    [property: JsonPropertyName("is_open_platfrom")] long IsOpenPlatform,
    [property: JsonPropertyName("open_platfrom_rate")] double OpenPlatformRate,
    [property: JsonPropertyName("receive_title")] string ReceiveTitle,
    [property: JsonPropertyName("room_id")] long RoomId);

/// <summary>
/// 本月直播签到信息（<c>xlive/web-ucenter/v1/sign/WebGetSignInfo</c>）。
/// </summary>
public sealed record class LiveSignInfo(
    [property: JsonPropertyName("text")] string Text,
    [property: JsonPropertyName("specialText")] string SpecialText,
    [property: JsonPropertyName("status")] long Status,
    [property: JsonPropertyName("allDays")] long AllDays,
    [property: JsonPropertyName("curMonth")] long CurrentMonth,
    [property: JsonPropertyName("curYear")] long CurrentYear,
    [property: JsonPropertyName("curDay")] long CurrentDay,
    [property: JsonPropertyName("curData")] string CurrentDate,
    [property: JsonPropertyName("hadSignDays")] long SignedDays,
    [property: JsonPropertyName("newTask")] long NewTask,
    [property: JsonPropertyName("signDaysList")] IReadOnlyList<long> SignedDaysList,
    [property: JsonPropertyName("signBonusDaysList")] IReadOnlyList<long> SignBonusDaysList);

/// <summary>
/// 上月直播签到信息（<c>sign/getLastMonthSignDays</c>）。
/// </summary>
public sealed record class LiveLastMonthSignInfo(
    [property: JsonPropertyName("month")] long Month,
    [property: JsonPropertyName("days")] long Days,
    [property: JsonPropertyName("hadSignDays")] long SignedDays,
    [property: JsonPropertyName("signDaysList")] IReadOnlyList<long> SignedDaysList,
    [property: JsonPropertyName("signBonusDaysList")] IReadOnlyList<long> SignBonusDaysList);

/// <summary>
/// 自己持有的粉丝勋章（<c>xlive/app-ucenter/v1/user/GetMyMedals</c>）。
/// </summary>
public sealed record class LiveMyMedals(
    [property: JsonPropertyName("items")] IReadOnlyList<LiveMyMedalItem> Items,
    [property: JsonPropertyName("page_info")] LivePageInfo PageInfo,
    [property: JsonPropertyName("count")] long Count);

/// <summary>
/// 粉丝勋章。
/// </summary>
public sealed record class LiveMyMedalItem(
    [property: JsonPropertyName("can_deleted")] bool CanDelete,
    [property: JsonPropertyName("day_limit")] long DayLimit,
    [property: JsonPropertyName("guard_level")] GuardLevel GuardLevel,
    [property: JsonPropertyName("guard_medal_title")] string GuardMedalTitle,
    [property: JsonPropertyName("intimacy")] long Intimacy,
    [property: JsonPropertyName("is_lighted")] long IsLighted,
    [property: JsonPropertyName("level")] long Level,
    [property: JsonPropertyName("medal_name")] string MedalName,
    [property: JsonPropertyName("medal_color_border")] long ColorBorder,
    [property: JsonPropertyName("medal_color_start")] long ColorStart,
    [property: JsonPropertyName("medal_color_end")] long ColorEnd,
    [property: JsonPropertyName("medal_id")] long MedalId,
    [property: JsonPropertyName("next_intimacy")] long NextIntimacy,
    [property: JsonPropertyName("today_feed")] long TodayFeed,
    [property: JsonPropertyName("roomid")] long RoomId,
    [property: JsonPropertyName("status")] long Status,
    [property: JsonPropertyName("target_id")] long TargetId,
    [property: JsonPropertyName("target_name")] string TargetName,
    [property: JsonPropertyName("uname")] string UserName);

/// <summary>
/// 分页信息。
/// </summary>
public sealed record class LivePageInfo(
    [property: JsonPropertyName("cur_page")] long CurrentPage,
    [property: JsonPropertyName("total_page")] long TotalPage);

/// <summary>
/// 用户在直播间的信息（<c>xlive/app-ucenter/v2/card/user</c>）。
/// </summary>
public sealed record class LiveUserCard(
    [property: JsonPropertyName("uid")] long Uid,
    [property: JsonPropertyName("uname")] string UserName,
    [property: JsonPropertyName("face")] string Face,
    [property: JsonPropertyName("verify_type")] long VerifyType,
    [property: JsonPropertyName("desc")] string Description,
    [property: JsonPropertyName("uname_color")] long UserNameColor,
    [property: JsonPropertyName("room_id")] long RoomId,
    [property: JsonPropertyName("pendant")] string Pendant,
    [property: JsonPropertyName("pendant_from")] long PendantFrom,
    [property: JsonPropertyName("follow_num")] long FollowCount,
    [property: JsonPropertyName("attention_num")] long AttentionCount,
    [property: JsonPropertyName("main_vip")] long MainVip,
    [property: JsonPropertyName("is_block")] long IsBlock,
    [property: JsonPropertyName("is_admin")] long IsAdmin,
    [property: JsonPropertyName("is_black")] long IsBlack,
    [property: JsonPropertyName("wealth_info")] LiveWealthInfo? WealthInfo,
    [property: JsonPropertyName("fans_medal")] LiveGuardMedalInfo? FansMedal);

/// <summary>
/// 荣耀等级信息。
/// </summary>
public sealed record class LiveWealthInfo(
    [property: JsonPropertyName("level")] long Level,
    [property: JsonPropertyName("level_total_score")] long LevelTotalScore,
    [property: JsonPropertyName("cur_score")] long CurrentScore,
    [property: JsonPropertyName("upgrade_need_score")] long UpgradeNeedScore);
