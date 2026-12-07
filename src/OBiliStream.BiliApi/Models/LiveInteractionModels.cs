using System.Text.Json.Serialization;

namespace OBiliStream.BiliApi.Models;

/// <summary>
/// 直播间表情包（<c>xlive/web-ucenter/v2/emoticon/GetEmoticons</c>）。
/// </summary>
public sealed record class LiveEmoticonPackages(
    [property: JsonPropertyName("data")] IReadOnlyList<LiveEmoticonPackage> Packages,
    [property: JsonPropertyName("fans_brand")] long FansBrand,
    [property: JsonPropertyName("purchase_url")] string? PurchaseUrl);

/// <summary>
/// 单个表情包。
/// </summary>
public sealed record class LiveEmoticonPackage(
    [property: JsonPropertyName("current_cover")] string CurrentCover,
    [property: JsonPropertyName("emoticons")] IReadOnlyList<LiveEmoticon> Emoticons,
    [property: JsonPropertyName("pkg_descript")] string Description,
    [property: JsonPropertyName("pkg_id")] long PackageId,
    [property: JsonPropertyName("pkg_name")] string PackageName,
    [property: JsonPropertyName("pkg_perm")] long Permission,
    [property: JsonPropertyName("pkg_type")] long PackageType,
    [property: JsonPropertyName("unlock_identity")] long UnlockIdentity);

/// <summary>
/// 直播间表情。
/// </summary>
public sealed record class LiveEmoticon(
    [property: JsonPropertyName("bulge_display")] long BulgeDisplay,
    [property: JsonPropertyName("descript")] string Description,
    [property: JsonPropertyName("emoji")] string Emoji,
    [property: JsonPropertyName("emoticon_id")] long EmoticonId,
    [property: JsonPropertyName("emoticon_unique")] string EmoticonUnique,
    [property: JsonPropertyName("emoticon_value_type")] long ValueType,
    [property: JsonPropertyName("height")] long Height,
    [property: JsonPropertyName("identity")] long Identity,
    [property: JsonPropertyName("in_player_area")] long InPlayerArea,
    [property: JsonPropertyName("is_dynamic")] long IsDynamic,
    [property: JsonPropertyName("perm")] long Permission,
    [property: JsonPropertyName("unlock_need_gift")] long UnlockNeedGift,
    [property: JsonPropertyName("unlock_need_level")] long UnlockNeedLevel,
    [property: JsonPropertyName("unlock_show_color")] string UnlockShowColor,
    [property: JsonPropertyName("unlock_show_image")] string UnlockShowImage,
    [property: JsonPropertyName("unlock_show_text")] string UnlockShowText,
    [property: JsonPropertyName("url")] string Url,
    [property: JsonPropertyName("width")] long Width);

/// <summary>
/// 直播投票信息（<c>xlive/app-room/v1/dm/interaction/votePanel</c>）。
/// </summary>
public sealed record class LiveVotePanel(
    [property: JsonPropertyName("vote_info")] LiveVoteInfo? VoteInfo,
    [property: JsonPropertyName("templates")] IReadOnlyList<LiveVoteTemplate> Templates);

/// <summary>
/// 当前活动的投票信息。
/// </summary>
public sealed record class LiveVoteInfo(
    [property: JsonPropertyName("status")] LiveVoteStatus Status,
    [property: JsonPropertyName("question")] string Question,
    [property: JsonPropertyName("options")] IReadOnlyList<LiveVoteOption> Options,
    [property: JsonPropertyName("duration")] long Duration,
    [property: JsonPropertyName("result")] long Result,
    [property: JsonPropertyName("result_text")] string ResultText,
    [property: JsonPropertyName("etime_str")] string EndTimeText,
    [property: JsonPropertyName("left_duration")] long? LeftDuration,
    [property: JsonPropertyName("interaction_id")] long InteractionId,
    [property: JsonPropertyName("template_id")] long? TemplateId);

/// <summary>
/// 投票选项。
/// </summary>
public sealed record class LiveVoteOption(
    [property: JsonPropertyName("idx")] long Index,
    [property: JsonPropertyName("desc")] string Description,
    [property: JsonPropertyName("percent")] double Percent);

/// <summary>
/// 投票模板。
/// </summary>
public sealed record class LiveVoteTemplate(
    [property: JsonPropertyName("template_id")] long TemplateId,
    [property: JsonPropertyName("question")] string Question,
    [property: JsonPropertyName("option_a")] string OptionA,
    [property: JsonPropertyName("option_b")] string OptionB);

/// <summary>
/// 投票状态。
/// </summary>
public enum LiveVoteStatus
{
    /// <summary>无投票。</summary>
    None = 0,

    /// <summary>等待审核。</summary>
    WaitingAudit = 1,

    /// <summary>审核失败。</summary>
    AuditFailed = 2,

    /// <summary>投票进行中。</summary>
    During = 4,

    /// <summary>投票结束。</summary>
    Ended = 5,

    /// <summary>投票被中止。</summary>
    Stopped = 6,
}

/// <summary>
/// 创建投票的结果。
/// </summary>
public sealed record class LiveCreateVoteResult(
    [property: JsonPropertyName("interaction_id")] long InteractionId);

/// <summary>
/// 投票历史（<c>xlive/app-room/v1/dm/interaction/voteHistory</c>）。
/// </summary>
public sealed record class LiveVoteHistory(
    [property: JsonPropertyName("history")] IReadOnlyList<LiveVoteInfo> History);

/// <summary>
/// 直播间人气红包（<c>xlive/lottery-interface/v1/lottery/getLotteryInfoWeb</c>）。
/// </summary>
public sealed record class LiveLotteryInfo(
    [property: JsonPropertyName("popularity_red_pocket")] IReadOnlyList<LivePopularityRedPocket>? PopularityRedPockets,
    [property: JsonPropertyName("pk")] System.Text.Json.JsonElement? Pk,
    [property: JsonPropertyName("guard")] System.Text.Json.JsonElement? Guard,
    [property: JsonPropertyName("gift")] System.Text.Json.JsonElement? Gift,
    [property: JsonPropertyName("red_pocket")] System.Text.Json.JsonElement? RedPocket,
    [property: JsonPropertyName("anchor")] System.Text.Json.JsonElement? Anchor);

/// <summary>
/// 单个红包。
/// </summary>
public sealed record class LivePopularityRedPocket(
    [property: JsonPropertyName("lot_id")] long LotteryId,
    [property: JsonPropertyName("sender_uid")] long SenderUid,
    [property: JsonPropertyName("sender_name")] string SenderName,
    [property: JsonPropertyName("sender_face")] string SenderFace,
    [property: JsonPropertyName("join_requirement")] long JoinRequirement,
    [property: JsonPropertyName("danmu")] string Danmaku,
    [property: JsonPropertyName("awards")] IReadOnlyList<LiveRedPocketAward> Awards,
    [property: JsonPropertyName("start_time")] long StartTime,
    [property: JsonPropertyName("end_time")] long EndTime,
    [property: JsonPropertyName("last_time")] long LastTime,
    [property: JsonPropertyName("lot_status")] long LotteryStatus,
    [property: JsonPropertyName("h5_url")] string H5Url,
    [property: JsonPropertyName("user_status")] long UserStatus,
    [property: JsonPropertyName("lot_config_id")] long LotteryConfigId,
    [property: JsonPropertyName("total_price")] long TotalPrice);

/// <summary>
/// 红包奖励。
/// </summary>
public sealed record class LiveRedPocketAward(
    [property: JsonPropertyName("gift_id")] long GiftId,
    [property: JsonPropertyName("num")] long Count,
    [property: JsonPropertyName("gift_name")] string GiftName,
    [property: JsonPropertyName("gift_pic")] string GiftPicture);
