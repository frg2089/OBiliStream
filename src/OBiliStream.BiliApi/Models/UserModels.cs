using System.Text.Json;
using System.Text.Json.Serialization;

namespace OBiliStream.BiliApi.Models;

/// <summary>
/// 用户空间详细信息（<c>x/space/wbi/acc/info</c> 的 <c>data</c> 字段）。
/// </summary>
public sealed record class UserSpaceInfo(
    [property: JsonPropertyName("mid")] long Mid,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("sex")] string Sex,
    [property: JsonPropertyName("face")] string Face,
    [property: JsonPropertyName("sign")] string Sign,
    [property: JsonPropertyName("level")] long Level,
    [property: JsonPropertyName("silence")] long Silence,
    [property: JsonPropertyName("coins")] long Coins,
    [property: JsonPropertyName("official")] UserOfficialInfo? Official,
    [property: JsonPropertyName("vip")] UserVipInfo? Vip,
    [property: JsonPropertyName("pendant")] UserPendantInfo? Pendant,
    [property: JsonPropertyName("nameplate")] UserNameplateInfo? Nameplate,
    [property: JsonPropertyName("is_followed")] bool IsFollowed,
    [property: JsonPropertyName("live_room")] UserLiveRoomInfo? LiveRoom,
    [property: JsonPropertyName("birthday")] string? Birthday,
    [property: JsonPropertyName("school")] UserSchoolInfo? School,
    [property: JsonPropertyName("profession")] UserProfessionInfo? Profession,
    [property: JsonPropertyName("series")] UserSeriesInfo? Series,
    [property: JsonPropertyName("is_senior_member")] long? IsSeniorMember,
    [property: JsonPropertyName("elec")] UserElecInfo? Elec,
    [property: JsonPropertyName("contract")] UserContractInfo? Contract);

/// <summary>
/// 用户认证信息。
/// </summary>
public sealed record class UserOfficialInfo(
    [property: JsonPropertyName("role")] long Role,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("desc")] string Description,
    [property: JsonPropertyName("type")] long Type);

/// <summary>
/// 大会员信息。
/// </summary>
public sealed record class UserVipInfo(
    [property: JsonPropertyName("type")] long Type,
    [property: JsonPropertyName("status")] long Status,
    [property: JsonPropertyName("due_date")] long DueDate,
    [property: JsonPropertyName("theme_type")] long? ThemeType,
    [property: JsonPropertyName("label")] UserVipLabel? Label,
    [property: JsonPropertyName("avatar_subscript")] long? AvatarSubscript,
    [property: JsonPropertyName("nickname_color")] string? NicknameColor,
    [property: JsonPropertyName("role")] long? Role);

/// <summary>
/// 大会员标签。
/// </summary>
public sealed record class UserVipLabel(
    [property: JsonPropertyName("path")] string Path,
    [property: JsonPropertyName("text")] string Text,
    [property: JsonPropertyName("label_theme")] string Theme);

/// <summary>
/// 头像挂件。
/// </summary>
public sealed record class UserPendantInfo(
    [property: JsonPropertyName("pid")] long Pid,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("image")] string Image,
    [property: JsonPropertyName("expire")] long Expire,
    [property: JsonPropertyName("image_enhance")] string? ImageEnhance,
    [property: JsonPropertyName("image_enhance_frame")] string? ImageEnhanceFrame);

/// <summary>
/// 昵称牌。
/// </summary>
public sealed record class UserNameplateInfo(
    [property: JsonPropertyName("nid")] long Nid,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("image")] string Image,
    [property: JsonPropertyName("image_small")] string ImageSmall,
    [property: JsonPropertyName("level")] string Level,
    [property: JsonPropertyName("condition")] string Condition);

/// <summary>
/// 用户直播间信息。
/// </summary>
public sealed record class UserLiveRoomInfo(
    [property: JsonPropertyName("roomStatus")] long RoomStatus,
    [property: JsonPropertyName("liveStatus")] LiveStatus LiveStatus,
    [property: JsonPropertyName("url")] string Url,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("cover")] string Cover,
    [property: JsonPropertyName("roomid")] long RoomId,
    [property: JsonPropertyName("roundStatus")] long RoundStatus,
    [property: JsonPropertyName("broadcast_type")] long BroadcastType,
    [property: JsonPropertyName("watched_show")] LiveWatchedShow? WatchedShow);

/// <summary>
/// 学校信息。
/// </summary>
public sealed record class UserSchoolInfo(
    [property: JsonPropertyName("name")] string Name);

/// <summary>
/// 专业资质信息。
/// </summary>
public sealed record class UserProfessionInfo(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("department")] string Department,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("is_show")] long Show);

/// <summary>
/// 升级提示信息。
/// </summary>
public sealed record class UserSeriesInfo(
    [property: JsonPropertyName("user_upgrade_status")] long? UserUpgradeStatus,
    [property: JsonPropertyName("show_upgrade_window")] bool? ShowUpgradeWindow);

/// <summary>
/// 充电信息。
/// </summary>
public sealed record class UserElecInfo(
    [property: JsonPropertyName("show_info")] UserElecShowInfo? ShowInfo);

/// <summary>
/// 充电按钮信息。
/// </summary>
public sealed record class UserElecShowInfo(
    [property: JsonPropertyName("show")] bool? Show,
    [property: JsonPropertyName("state")] long? State,
    [property: JsonPropertyName("title")] string? Title,
    [property: JsonPropertyName("icon")] string? Icon,
    [property: JsonPropertyName("jump_url")] string? JumpUrl);

/// <summary>
/// 老粉计划显示状态。
/// </summary>
public sealed record class UserContractInfo(
    [property: JsonPropertyName("is_display")] bool IsDisplay,
    [property: JsonPropertyName("is_follow_display")] bool IsFollowDisplay);

/// <summary>
/// 导航栏用户信息（<c>x/web-interface/nav</c>）。
/// </summary>
public sealed record class NavigationUserInfo(
    [property: JsonPropertyName("isLogin")] bool IsLogin,
    [property: JsonPropertyName("email_verified")] long EmailVerified,
    [property: JsonPropertyName("face")] string Face,
    [property: JsonPropertyName("level_info")] NavigationLevelInfo? LevelInfo,
    [property: JsonPropertyName("mid")] long Mid,
    [property: JsonPropertyName("mobile_verified")] long MobileVerified,
    [property: JsonPropertyName("money")] double Money,
    [property: JsonPropertyName("moral")] long Moral,
    [property: JsonPropertyName("official")] UserOfficialInfo? Official,
    [property: JsonPropertyName("officialVerify")] UserOfficialVerifyInfo? OfficialVerify,
    [property: JsonPropertyName("pendant")] UserPendantInfo? Pendant,
    [property: JsonPropertyName("uname")] string UserName,
    [property: JsonPropertyName("vipDueDate")] long VipDueDate,
    [property: JsonPropertyName("vipStatus")] long VipStatus,
    [property: JsonPropertyName("vipType")] long VipType,
    [property: JsonPropertyName("vip_label")] UserVipLabel? VipLabel,
    [property: JsonPropertyName("wallet")] NavigationWalletInfo? Wallet,
    [property: JsonPropertyName("wbi_img")] WbiKeysInfo? WbiImage,
    [property: JsonPropertyName("is_senior_member")] long? IsSeniorMember,
    [property: JsonPropertyName("is_jury")] bool? IsJury);

/// <summary>
/// 用户等级信息。
/// </summary>
public sealed record class NavigationLevelInfo(
    [property: JsonPropertyName("current_level")] long CurrentLevel,
    [property: JsonPropertyName("current_min")] long CurrentMin,
    [property: JsonPropertyName("current_exp")] long CurrentExp,
    [property: JsonPropertyName("next_exp")] JsonElement NextExp);

/// <summary>
/// 认证信息（<c>nav</c> 中的 <c>officialVerify</c> 字段）。
/// </summary>
public sealed record class UserOfficialVerifyInfo(
    [property: JsonPropertyName("type")] long Type,
    [property: JsonPropertyName("desc")] string Desc);

/// <summary>
/// B 币钱包信息。
/// </summary>
public sealed record class NavigationWalletInfo(
    [property: JsonPropertyName("mid")] long Mid,
    [property: JsonPropertyName("bcoin_balance")] double BCoinBalance,
    [property: JsonPropertyName("coupon_balance")] double CouponBalance,
    [property: JsonPropertyName("coupon_due_time")] long CouponDueTime);

/// <summary>
/// WBI 实时口令。
/// </summary>
public sealed record class WbiKeysInfo(
    [property: JsonPropertyName("img_url")] string ImgUrl,
    [property: JsonPropertyName("sub_url")] string SubUrl);

/// <summary>
/// 登录用户状态数（<c>x/web-interface/nav/stat</c>）。
/// </summary>
public sealed record class NavigationStat(
    [property: JsonPropertyName("following")] long Following,
    [property: JsonPropertyName("follower")] long Follower,
    [property: JsonPropertyName("dynamic_count")] long DynamicCount);

/// <summary>
/// 用户名片（<c>x/web-interface/card</c>）。
/// </summary>
public sealed record class UserCardData(
    [property: JsonPropertyName("card")] UserCard Card,
    [property: JsonPropertyName("following")] bool Following,
    [property: JsonPropertyName("archive_count")] long ArchiveCount,
    [property: JsonPropertyName("article_count")] long ArticleCount,
    [property: JsonPropertyName("follower")] long FollowerCount,
    [property: JsonPropertyName("like_num")] long LikeCount);

/// <summary>
/// 用户名片信息。
/// </summary>
public sealed record class UserCard(
    [property: JsonPropertyName("mid")] string Mid,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("approve")] bool? Approve,
    [property: JsonPropertyName("sex")] string Sex,
    [property: JsonPropertyName("rank")] string Rank,
    [property: JsonPropertyName("face")] string Face,
    [property: JsonPropertyName("DisplayRank")] string? DisplayRank,
    [property: JsonPropertyName("spacesta")] long Spacesta,
    [property: JsonPropertyName("birthday")] string? Birthday,
    [property: JsonPropertyName("place")] string? Place,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("article")] long? Article,
    [property: JsonPropertyName("fans")] long Fans,
    [property: JsonPropertyName("friend")] long Friend,
    [property: JsonPropertyName("attention")] long Attention,
    [property: JsonPropertyName("sign")] string Sign,
    [property: JsonPropertyName("level_info")] NavigationLevelInfo? LevelInfo,
    [property: JsonPropertyName("pendant")] UserPendantInfo? Pendant,
    [property: JsonPropertyName("nameplate")] UserNameplateInfo? Nameplate,
    [property: JsonPropertyName("Official")] UserOfficialInfo? Official,
    [property: JsonPropertyName("official_verify")] UserOfficialVerifyInfo? OfficialVerify,
    [property: JsonPropertyName("vip")] UserCardVipInfo? Vip,
    [property: JsonPropertyName("space")] UserCardSpaceInfo? Space);

/// <summary>
/// 名片中的大会员信息。
/// </summary>
public sealed record class UserCardVipInfo(
    [property: JsonPropertyName("vipType")] long VipType,
    [property: JsonPropertyName("dueRemark")] string? DueRemark,
    [property: JsonPropertyName("accessStatus")] long? AccessStatus,
    [property: JsonPropertyName("vipStatus")] long VipStatus,
    [property: JsonPropertyName("vipStatusWarn")] string? VipStatusWarn,
    [property: JsonPropertyName("theme_type")] long? ThemeType);

/// <summary>
/// 名片中的主页头图。
/// </summary>
public sealed record class UserCardSpaceInfo(
    [property: JsonPropertyName("s_img")] string SmallImage,
    [property: JsonPropertyName("l_img")] string LargeImage);

/// <summary>
/// 用户关系状态数（<c>x/relation/stat</c>）。
/// </summary>
public sealed record class UserRelationStat(
    [property: JsonPropertyName("mid")] long Mid,
    [property: JsonPropertyName("following")] long Following,
    [property: JsonPropertyName("whisper")] long Whisper,
    [property: JsonPropertyName("black")] long Black,
    [property: JsonPropertyName("follower")] long Follower);
