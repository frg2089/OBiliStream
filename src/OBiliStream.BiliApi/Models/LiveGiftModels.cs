using System.Text.Json;
using System.Text.Json.Serialization;

namespace OBiliStream.BiliApi.Models;

/// <summary>
/// 直播间内的礼物面板（<c>xlive/web-room/v1/giftPanel/roomGiftList</c>）。
/// </summary>
public sealed record class LiveRoomGiftList(
    [property: JsonPropertyName("gift_config")] LiveGiftConfig GiftConfig,
    [property: JsonPropertyName("room_config")] JsonElement? RoomConfig,
    [property: JsonPropertyName("global_config")] JsonElement? GlobalConfig);

/// <summary>
/// 礼物配置。
/// </summary>
public sealed record class LiveGiftConfig(
    [property: JsonPropertyName("base_config")] LiveGiftBaseConfig BaseConfig,
    [property: JsonPropertyName("web_panel_gift")] JsonElement? WebPanelGift);

/// <summary>
/// 基础礼物配置。
/// </summary>
public sealed record class LiveGiftBaseConfig(
    [property: JsonPropertyName("list")] IReadOnlyList<LiveGiftItem> List);

/// <summary>
/// 单个礼物。
/// </summary>
public sealed record class LiveGiftItem(
    [property: JsonPropertyName("id")] long Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("price")] long Price,
    [property: JsonPropertyName("type")] long Type,
    [property: JsonPropertyName("coin_type")] string CoinType,
    [property: JsonPropertyName("effect")] long Effect,
    [property: JsonPropertyName("stay_time")] long StayTime,
    [property: JsonPropertyName("animation_frame_num")] long AnimationFrameCount,
    [property: JsonPropertyName("desc")] string Description,
    [property: JsonPropertyName("rule")] string? Rule,
    [property: JsonPropertyName("rights")] string? Rights,
    [property: JsonPropertyName("img_basic")] string ImageBasic,
    [property: JsonPropertyName("img_dynamic")] string? ImageDynamic,
    [property: JsonPropertyName("gif")] string Gif,
    [property: JsonPropertyName("webp")] string? Webp,
    [property: JsonPropertyName("frame_animation")] string? FrameAnimation,
    [property: JsonPropertyName("max_send_limit")] long? MaxSendLimit,
    [property: JsonPropertyName("gift_type")] long GiftType,
    [property: JsonPropertyName("count_map")] IReadOnlyList<LiveGiftCountMap>? CountMap);

/// <summary>
/// 礼物连击计数展示配置。
/// </summary>
public sealed record class LiveGiftCountMap(
    [property: JsonPropertyName("num")] long Count,
    [property: JsonPropertyName("text")] string Text,
    [property: JsonPropertyName("desc")] string Description,
    [property: JsonPropertyName("web_svga")] string WebSvga,
    [property: JsonPropertyName("vertical_svga")] string VerticalSvga,
    [property: JsonPropertyName("horizontal_svga")] string HorizontalSvga,
    [property: JsonPropertyName("special_color")] string SpecialColor,
    [property: JsonPropertyName("effect_id")] long EffectId);

/// <summary>
/// 盲盒概率信息（<c>xlive/general-interface/v1/blindFirstWin/getInfo</c>）。
/// </summary>
public sealed record class LiveBlindGiftInfo(
    [property: JsonPropertyName("note_text")] string NoteText,
    [property: JsonPropertyName("blind_price")] long BlindPrice,
    [property: JsonPropertyName("blind_gift_name")] string BlindGiftName,
    [property: JsonPropertyName("gifts")] IReadOnlyList<LiveBlindGiftItem> Gifts);

/// <summary>
/// 盲盒可产出的礼物。
/// </summary>
public sealed record class LiveBlindGiftItem(
    [property: JsonPropertyName("gift_id")] long GiftId,
    [property: JsonPropertyName("price")] long Price,
    [property: JsonPropertyName("gift_name")] string GiftName,
    [property: JsonPropertyName("gift_img")] string GiftImage,
    [property: JsonPropertyName("chance")] string Chance);

/// <summary>
/// 所有礼物列表（<c>gift/v1/master/getGiftTypes</c>）。
/// </summary>
public sealed record class LiveGiftType(
    [property: JsonPropertyName("gift_id")] long GiftId,
    [property: JsonPropertyName("gift_name")] string GiftName,
    [property: JsonPropertyName("price")] long? Price);
