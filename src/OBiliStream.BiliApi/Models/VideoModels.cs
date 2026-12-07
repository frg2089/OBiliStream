using System.Text.Json;
using System.Text.Json.Serialization;

namespace OBiliStream.BiliApi.Models;

/// <summary>
/// 视频详细信息（<c>x/web-interface/view</c> 的 <c>data</c> 字段）。
/// </summary>
public sealed record class VideoInfoData(
    [property: JsonPropertyName("bvid")] string Bvid,
    [property: JsonPropertyName("aid")] long Aid,
    [property: JsonPropertyName("videos")] long PageCount,
    [property: JsonPropertyName("tid")] long TypeId,
    [property: JsonPropertyName("tid_v2")] long? TypeIdV2,
    [property: JsonPropertyName("tname")] string TypeName,
    [property: JsonPropertyName("tname_v2")] string? TypeNameV2,
    [property: JsonPropertyName("copyright")] long Copyright,
    [property: JsonPropertyName("pic")] string Cover,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("pubdate")] long PublishTime,
    [property: JsonPropertyName("ctime")] long SubmitTime,
    [property: JsonPropertyName("desc")] string Description,
    [property: JsonPropertyName("desc_v2")] IReadOnlyList<VideoDescriptionNode>? DescriptionV2,
    [property: JsonPropertyName("state")] long State,
    [property: JsonPropertyName("duration")] long Duration,
    [property: JsonPropertyName("forward")] long? ForwardAid,
    [property: JsonPropertyName("mission_id")] long? MissionId,
    [property: JsonPropertyName("redirect_url")] string? RedirectUrl,
    [property: JsonPropertyName("rights")] VideoRights Rights,
    [property: JsonPropertyName("owner")] VideoOwner Owner,
    [property: JsonPropertyName("stat")] VideoStat Stat,
    [property: JsonPropertyName("argue_info")] VideoArgueInfo? ArgueInfo,
    [property: JsonPropertyName("dynamic")] string DynamicText,
    [property: JsonPropertyName("cid")] long Cid,
    [property: JsonPropertyName("dimension")] VideoDimension Dimension,
    [property: JsonPropertyName("teenage_mode")] long TeenageMode,
    [property: JsonPropertyName("is_chargeable_season")] bool IsChargeableSeason,
    [property: JsonPropertyName("is_story")] bool IsStory,
    [property: JsonPropertyName("is_upower_exclusive")] bool IsUpowerExclusive,
    [property: JsonPropertyName("is_upower_play")] bool IsUpowerPlay,
    [property: JsonPropertyName("is_upower_preview")] bool IsUpowerPreview,
    [property: JsonPropertyName("enable_vt")] long EnableVt,
    [property: JsonPropertyName("vt_display")] string VtDisplay,
    [property: JsonPropertyName("is_upower_exclusive_with_qa")] bool? IsUpowerExclusiveWithQa,
    [property: JsonPropertyName("is_hua_sheng")] bool? IsHuaSheng,
    [property: JsonPropertyName("no_cache")] bool? NoCache,
    [property: JsonPropertyName("pages")] IReadOnlyList<VideoPage> Pages,
    [property: JsonPropertyName("subtitle")] VideoSubtitleInfo? Subtitle,
    [property: JsonPropertyName("ugc_season")] VideoUgcSeason? UgcSeason,
    [property: JsonPropertyName("staff")] IReadOnlyList<VideoStaffMember>? Staff,
    [property: JsonPropertyName("is_season_display")] bool? IsSeasonDisplay,
    [property: JsonPropertyName("honor_reply")] VideoHonorReply? HonorReply,
    [property: JsonPropertyName("like_icon")] string? LikeIcon,
    [property: JsonPropertyName("need_jump_bv")] bool? NeedJumpBv,
    [property: JsonPropertyName("disable_show_up_info")] bool? DisableShowUpInfo,
    [property: JsonPropertyName("is_story_play")] long? IsStoryPlay,
    [property: JsonPropertyName("is_view_self")] bool? IsViewSelf);

/// <summary>
/// 新版简介中的一个片段。
/// </summary>
public sealed record class VideoDescriptionNode(
    [property: JsonPropertyName("raw_text")] string RawText,
    [property: JsonPropertyName("type")] long Type,
    [property: JsonPropertyName("biz_id")] long BizId);

/// <summary>
/// 视频属性标志。
/// </summary>
public sealed record class VideoRights(
    [property: JsonPropertyName("bp")] long Bp,
    [property: JsonPropertyName("elec")] long Elec,
    [property: JsonPropertyName("download")] long Download,
    [property: JsonPropertyName("movie")] long Movie,
    [property: JsonPropertyName("pay")] long Pay,
    [property: JsonPropertyName("hd5")] long Hd5,
    [property: JsonPropertyName("no_reprint")] long NoReprint,
    [property: JsonPropertyName("autoplay")] long Autoplay,
    [property: JsonPropertyName("ugc_pay")] long UgcPay,
    [property: JsonPropertyName("is_cooperation")] long IsCooperation,
    [property: JsonPropertyName("ugc_pay_preview")] long UgcPayPreview,
    [property: JsonPropertyName("no_background")] long NoBackground,
    [property: JsonPropertyName("clean_mode")] long CleanMode,
    [property: JsonPropertyName("is_stein_gate")] long IsSteinGate,
    [property: JsonPropertyName("is_360")] long Is360,
    [property: JsonPropertyName("no_share")] long NoShare,
    [property: JsonPropertyName("arc_pay")] long ArcPay,
    [property: JsonPropertyName("free_watch")] long FreeWatch);

/// <summary>
/// 视频 UP 主信息。
/// </summary>
public sealed record class VideoOwner(
    [property: JsonPropertyName("mid")] long Mid,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("face")] string Face);

/// <summary>
/// 视频状态数。
/// </summary>
public sealed record class VideoStat(
    [property: JsonPropertyName("aid")] long Aid,
    [property: JsonPropertyName("view")] long View,
    [property: JsonPropertyName("danmaku")] long Danmaku,
    [property: JsonPropertyName("reply")] long Reply,
    [property: JsonPropertyName("favorite")] long Favorite,
    [property: JsonPropertyName("coin")] long Coin,
    [property: JsonPropertyName("share")] long Share,
    [property: JsonPropertyName("now_rank")] long NowRank,
    [property: JsonPropertyName("his_rank")] long HistoryRank,
    [property: JsonPropertyName("like")] long Like,
    [property: JsonPropertyName("dislike")] long? Dislike,
    [property: JsonPropertyName("evaluation")] string? Evaluation,
    [property: JsonPropertyName("vt")] long? Vt);

/// <summary>
/// 争议/警告信息。
/// </summary>
public sealed record class VideoArgueInfo(
    [property: JsonPropertyName("argue_link")] string ArgueLink,
    [property: JsonPropertyName("argue_msg")] string ArgueMessage,
    [property: JsonPropertyName("argue_type")] long ArgueType);

/// <summary>
/// 视频分辨率。
/// </summary>
public sealed record class VideoDimension(
    [property: JsonPropertyName("width")] long Width,
    [property: JsonPropertyName("height")] long Height,
    [property: JsonPropertyName("rotate")] long Rotate);

/// <summary>
/// 视频分 P。
/// </summary>
public sealed record class VideoPage(
    [property: JsonPropertyName("cid")] long Cid,
    [property: JsonPropertyName("page")] long Page,
    [property: JsonPropertyName("from")] string From,
    [property: JsonPropertyName("part")] string Part,
    [property: JsonPropertyName("duration")] long Duration,
    [property: JsonPropertyName("vid")] string? Vid,
    [property: JsonPropertyName("weblink")] string? Weblink,
    [property: JsonPropertyName("dimension")] VideoDimension? Dimension,
    [property: JsonPropertyName("ctime")] long? CreateTime);

/// <summary>
/// CC 字幕信息。
/// </summary>
public sealed record class VideoSubtitleInfo(
    [property: JsonPropertyName("allow_submit")] bool AllowSubmit,
    [property: JsonPropertyName("list")] IReadOnlyList<VideoSubtitle> List);

/// <summary>
/// 一条 CC 字幕。
/// </summary>
public sealed record class VideoSubtitle(
    [property: JsonPropertyName("id")] long Id,
    [property: JsonPropertyName("lan")] string Language,
    [property: JsonPropertyName("lan_doc")] string LanguageName,
    [property: JsonPropertyName("is_lock")] bool IsLock,
    [property: JsonPropertyName("author_mid")] long AuthorMid,
    [property: JsonPropertyName("subtitle_url")] string SubtitleUrl,
    [property: JsonPropertyName("author")] VideoSubtitleAuthor? Author);

/// <summary>
/// 字幕上传者。
/// </summary>
public sealed record class VideoSubtitleAuthor(
    [property: JsonPropertyName("mid")] long Mid,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("sex")] string Sex,
    [property: JsonPropertyName("face")] string Face,
    [property: JsonPropertyName("sign")] string Sign);

/// <summary>
/// 视频合集信息。
/// </summary>
public sealed record class VideoUgcSeason(
    [property: JsonPropertyName("id")] long Id,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("mid")] long Mid,
    [property: JsonPropertyName("intro")] string Intro,
    [property: JsonPropertyName("sections")] IReadOnlyList<VideoUgcSection> Sections,
    [property: JsonPropertyName("stat")] JsonElement? Stat,
    [property: JsonPropertyName("ep_count")] long EpisodeCount,
    [property: JsonPropertyName("season_type")] long? SeasonType,
    [property: JsonPropertyName("is_pay_season")] bool? IsPaySeason);

/// <summary>
/// 视频合集中的分部。
/// </summary>
public sealed record class VideoUgcSection(
    [property: JsonPropertyName("season_id")] long SeasonId,
    [property: JsonPropertyName("section_id")] long SectionId,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("type")] long? Type,
    [property: JsonPropertyName("episodes")] IReadOnlyList<VideoUgcEpisode> Episodes);

/// <summary>
/// 视频合集中的单集。
/// </summary>
public sealed record class VideoUgcEpisode(
    [property: JsonPropertyName("season_id")] long SeasonId,
    [property: JsonPropertyName("section_id")] long SectionId,
    [property: JsonPropertyName("id")] long Id,
    [property: JsonPropertyName("aid")] long Aid,
    [property: JsonPropertyName("cid")] long Cid,
    [property: JsonPropertyName("title")] string Title);

/// <summary>
/// 合作成员。
/// </summary>
public sealed record class VideoStaffMember(
    [property: JsonPropertyName("mid")] long Mid,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("face")] string Face,
    [property: JsonPropertyName("official_verify")] LiveOfficialVerify? OfficialVerify,
    [property: JsonPropertyName("vip")] JsonElement? Vip,
    [property: JsonPropertyName("attention")] long? Attention);

/// <summary>
/// 排行榜荣誉。
/// </summary>
public sealed record class VideoHonorReply(
    [property: JsonPropertyName("honor")] IReadOnlyList<VideoHonor> Honor);

/// <summary>
/// 单个荣誉。
/// </summary>
public sealed record class VideoHonor(
    [property: JsonPropertyName("aid")] long Aid,
    [property: JsonPropertyName("type")] long Type,
    [property: JsonPropertyName("desc")] string Description,
    [property: JsonPropertyName("weekly_recommend_num")] long? WeeklyRecommendCount);

/// <summary>
/// 稿件分 P 列表（<c>x/player/pagelist</c>）。
/// </summary>
public sealed record class VideoPageListItem(
    [property: JsonPropertyName("cid")] long Cid,
    [property: JsonPropertyName("page")] long Page,
    [property: JsonPropertyName("from")] string From,
    [property: JsonPropertyName("part")] string Part,
    [property: JsonPropertyName("duration")] long Duration,
    [property: JsonPropertyName("vid")] string? Vid,
    [property: JsonPropertyName("weblink")] string? Weblink,
    [property: JsonPropertyName("dimension")] VideoDimension? Dimension,
    [property: JsonPropertyName("ctime")] long? CreateTime);
