using System.Text.Json;
using System.Text.Json.Serialization;

namespace OBiliStream.BiliApi.Models;

/// <summary>
/// 可发送弹幕的配置（<c>xlive/web-room/v1/dM/GetDMConfigByGroup</c>）。
/// </summary>
public sealed record class LiveDanmakuConfig(
    [property: JsonPropertyName("group")] IReadOnlyList<LiveDanmakuColorGroup> Groups,
    [property: JsonPropertyName("mode")] IReadOnlyList<LiveDanmakuMode> Modes);

/// <summary>
/// 弹幕颜色分组。
/// </summary>
public sealed record class LiveDanmakuColorGroup(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("sort")] long Sort,
    [property: JsonPropertyName("color")] IReadOnlyList<LiveDanmakuColor> Colors);

/// <summary>
/// 弹幕颜色。
/// </summary>
public sealed record class LiveDanmakuColor(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("color")] string Value,
    [property: JsonPropertyName("color_hex")] string HexValue,
    [property: JsonPropertyName("status")] long Status,
    [property: JsonPropertyName("weight")] long Weight,
    [property: JsonPropertyName("color_id")] long ColorId,
    [property: JsonPropertyName("origin")] long Origin);

/// <summary>
/// 弹幕显示模式。
/// </summary>
public sealed record class LiveDanmakuMode(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("mode")] long Mode,
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("status")] long Status);

/// <summary>
/// 直播间历史弹幕（<c>xlive/web-room/v1/dM/gethistory</c>）。
/// </summary>
public sealed record class LiveDanmakuHistory(
    [property: JsonPropertyName("admin")] IReadOnlyList<LiveDanmakuHistoryItem> Admin,
    [property: JsonPropertyName("room")] IReadOnlyList<LiveDanmakuHistoryItem> Room);

/// <summary>
/// 一条历史弹幕。
/// </summary>
public sealed record class LiveDanmakuHistoryItem(
    [property: JsonPropertyName("text")] string Text,
    [property: JsonPropertyName("dm_type")] long DanmakuType,
    [property: JsonPropertyName("uid")] long Uid,
    [property: JsonPropertyName("nickname")] string Nickname,
    [property: JsonPropertyName("uname_color")] string UserNameColor,
    [property: JsonPropertyName("timeline")] string Timeline,
    [property: JsonPropertyName("isadmin")] long IsAdmin,
    [property: JsonPropertyName("vip")] long Vip,
    [property: JsonPropertyName("svip")] long Svip,
    [property: JsonPropertyName("medal")] IReadOnlyList<JsonElement>? Medal,
    [property: JsonPropertyName("title")] IReadOnlyList<string>? Title,
    [property: JsonPropertyName("user_level")] IReadOnlyList<JsonElement>? UserLevel,
    [property: JsonPropertyName("rank")] long Rank,
    [property: JsonPropertyName("teamid")] long TeamId,
    [property: JsonPropertyName("rnd")] string Random,
    [property: JsonPropertyName("user_title")] string UserTitle,
    [property: JsonPropertyName("guard_level")] long GuardLevel,
    [property: JsonPropertyName("bubble")] long Bubble,
    [property: JsonPropertyName("bubble_color")] string BubbleColor,
    [property: JsonPropertyName("lpl")] long Lpl,
    [property: JsonPropertyName("check_info")] LiveDanmakuCheckInfo? CheckInfo,
    [property: JsonPropertyName("emoticon")] LiveDanmakuEmoticonInfo? Emoticon,
    [property: JsonPropertyName("emots")] JsonElement? Emots,
    [property: JsonPropertyName("id_str")] string IdStr,
    [property: JsonPropertyName("wealth_level")] long WealthLevel,
    [property: JsonPropertyName("reply")] LiveDanmakuReplyInfo? Reply,
    [property: JsonPropertyName("user")] LiveDanmakuUserInfo? User);

/// <summary>
/// 弹幕审核信息。
/// </summary>
public sealed record class LiveDanmakuCheckInfo(
    [property: JsonPropertyName("ts")] long Timestamp,
    [property: JsonPropertyName("ct")] string CheckToken);

/// <summary>
/// 弹幕附带的房间表情。
/// </summary>
public sealed record class LiveDanmakuEmoticonInfo(
    [property: JsonPropertyName("id")] long Id,
    [property: JsonPropertyName("emoticon_unique")] string Unique,
    [property: JsonPropertyName("text")] string Text,
    [property: JsonPropertyName("perm")] long Perm,
    [property: JsonPropertyName("url")] string Url,
    [property: JsonPropertyName("in_player_area")] long InPlayerArea,
    [property: JsonPropertyName("bulge_display")] long BulgeDisplay,
    [property: JsonPropertyName("is_dynamic")] long IsDynamic,
    [property: JsonPropertyName("height")] long Height,
    [property: JsonPropertyName("width")] long Width);

/// <summary>
/// 弹幕回复信息。
/// </summary>
public sealed record class LiveDanmakuReplyInfo(
    [property: JsonPropertyName("show_reply")] bool ShowReply,
    [property: JsonPropertyName("reply_mid")] long ReplyMid,
    [property: JsonPropertyName("reply_uname")] string ReplyUserName,
    [property: JsonPropertyName("reply_uname_color")] string ReplyUserNameColor,
    [property: JsonPropertyName("reply_is_mystery")] bool ReplyIsMystery);

/// <summary>
/// 弹幕发送者信息。
/// </summary>
public sealed record class LiveDanmakuUserInfo(
    [property: JsonPropertyName("uid")] long Uid,
    [property: JsonPropertyName("base")] LiveDanmakuUserBaseInfo Base,
    [property: JsonPropertyName("medal")] LiveGuardMedalInfo? Medal,
    [property: JsonPropertyName("wealth")] JsonElement? Wealth,
    [property: JsonPropertyName("title")] LiveDanmakuUserTitleInfo? Title,
    [property: JsonPropertyName("guard")] LiveDanmakuGuardInfo? Guard,
    [property: JsonPropertyName("uhead_frame")] JsonElement? HeadFrame,
    [property: JsonPropertyName("guard_leader")] LiveDanmakuGuardLeader? GuardLeader);

/// <summary>
/// 弹幕发送者的基础信息。
/// </summary>
public sealed record class LiveDanmakuUserBaseInfo(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("face")] string Face,
    [property: JsonPropertyName("name_color")] long NameColor,
    [property: JsonPropertyName("is_mystery")] bool IsMystery,
    [property: JsonPropertyName("origin_info")] JsonElement? OriginInfo,
    [property: JsonPropertyName("official_info")] LiveOfficialVerify? OfficialInfo,
    [property: JsonPropertyName("name_color_str")] string NameColorText);

/// <summary>
/// 粉丝牌信息。
/// </summary>
public sealed record class LiveGuardMedalInfo(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("level")] long Level,
    [property: JsonPropertyName("color_start")] long ColorStart,
    [property: JsonPropertyName("color_end")] long ColorEnd,
    [property: JsonPropertyName("color_border")] long ColorBorder,
    [property: JsonPropertyName("color")] long Color,
    [property: JsonPropertyName("id")] long Id,
    [property: JsonPropertyName("typ")] long Type,
    [property: JsonPropertyName("is_light")] long IsLight,
    [property: JsonPropertyName("ruid")] long RoomId,
    [property: JsonPropertyName("guard_level")] GuardLevel GuardLevel,
    [property: JsonPropertyName("score")] long Score,
    [property: JsonPropertyName("guard_icon")] string GuardIcon,
    [property: JsonPropertyName("honor_icon")] string HonorIcon,
    [property: JsonPropertyName("v2_medal_color_start")] string? V2ColorStart,
    [property: JsonPropertyName("v2_medal_color_end")] string? V2ColorEnd,
    [property: JsonPropertyName("v2_medal_color_border")] string? V2ColorBorder,
    [property: JsonPropertyName("v2_medal_color_text")] string? V2ColorText,
    [property: JsonPropertyName("v2_medal_color_level")] string? V2ColorLevel,
    [property: JsonPropertyName("user_receive_count")] long UserReceiveCount);

/// <summary>
/// 用户头衔。
/// </summary>
public sealed record class LiveDanmakuUserTitleInfo(
    [property: JsonPropertyName("old_title_css_id")] string OldTitleCssId,
    [property: JsonPropertyName("title_css_id")] string TitleCssId);

/// <summary>
/// 大航海信息。
/// </summary>
public sealed record class LiveDanmakuGuardInfo(
    [property: JsonPropertyName("level")] GuardLevel Level,
    [property: JsonPropertyName("expired_str")] string ExpiredText);

/// <summary>
/// 大航海领头人信息。
/// </summary>
public sealed record class LiveDanmakuGuardLeader(
    [property: JsonPropertyName("is_guard_leader")] bool IsGuardLeader);

/// <summary>
/// 设置弹幕样式的结果（<c>xlive/web-room/v1/dM/AjaxSetConfig</c>）。
/// </summary>
public sealed record class LiveDanmakuConfigResult(
    [property: JsonPropertyName("status")] long Status,
    [property: JsonPropertyName("msg")] string Message,
    [property: JsonPropertyName("roomid")] long RoomId);

/// <summary>
/// 发送弹幕的结果（<c>msg/send</c>）。
/// </summary>
public sealed record class LiveSendDanmakuResult(
    [property: JsonPropertyName("mode_info")] LiveDanmakuModeInfo? ModeInfo,
    [property: JsonPropertyName("dm_v2")] JsonElement? DanmakuV2);

/// <summary>
/// 发送弹幕的模式信息。
/// </summary>
public sealed record class LiveDanmakuModeInfo(
    [property: JsonPropertyName("mode")] long Mode,
    [property: JsonPropertyName("show_player_type")] long ShowPlayerType,
    [property: JsonPropertyName("extra")] string Extra,
    [property: JsonPropertyName("user")] LiveDanmakuUserInfo? User);
