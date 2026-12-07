using System.Text.Json.Serialization;

namespace OBiliStream.BiliApi.Models;

/// <summary>
/// 直播流信息（<c>xlive/web-room/v2/index/getRoomPlayInfo</c>）。
/// </summary>
public sealed record class LiveRoomPlayInfo(
    [property: JsonPropertyName("room_id")] long RoomId,
    [property: JsonPropertyName("short_id")] long ShortId,
    [property: JsonPropertyName("uid")] long Uid,
    [property: JsonPropertyName("is_hidden")] bool IsHidden,
    [property: JsonPropertyName("is_locked")] bool IsLocked,
    [property: JsonPropertyName("is_portrait")] bool IsPortrait,
    [property: JsonPropertyName("live_status")] LiveStatus LiveStatus,
    [property: JsonPropertyName("hidden_till")] long HiddenTill,
    [property: JsonPropertyName("lock_till")] long LockTill,
    [property: JsonPropertyName("encrypted")] bool Encrypted,
    [property: JsonPropertyName("pwd_verified")] bool PasswordVerified,
    [property: JsonPropertyName("live_time")] long LiveTime,
    [property: JsonPropertyName("room_shield")] long RoomShield,
    [property: JsonPropertyName("all_special_types")] IReadOnlyList<long>? AllSpecialTypes,
    [property: JsonPropertyName("playurl_info")] LivePlayurlInfoContainer? PlayurlInfo);

/// <summary>
/// 直播流信息容器。
/// </summary>
public sealed record class LivePlayurlInfoContainer(
    [property: JsonPropertyName("conf_json")] string ConfJson,
    [property: JsonPropertyName("playurl")] LivePlayurl Playurl);

/// <summary>
/// 直播流地址集合。
/// </summary>
public sealed record class LivePlayurl(
    [property: JsonPropertyName("cid")] long Cid,
    [property: JsonPropertyName("g_qn_desc")] IReadOnlyList<LiveQualityDescription> QualityDescriptions,
    [property: JsonPropertyName("stream")] IReadOnlyList<LiveStreamInfo> Streams,
    [property: JsonPropertyName("p2p_data")] LiveP2pData? P2pData,
    [property: JsonPropertyName("dolby_qn")] long? DolbyQuality);

/// <summary>
/// 画质描述。
/// </summary>
public sealed record class LiveQualityDescription(
    [property: JsonPropertyName("qn")] long Quality,
    [property: JsonPropertyName("desc")] string Description,
    [property: JsonPropertyName("hdr_desc")] string HdrDescription,
    [property: JsonPropertyName("attr_desc")] string? AttributeDescription,
    [property: JsonPropertyName("hdr_type")] long? HdrType);

/// <summary>
/// 单一协议下的直播流。
/// </summary>
public sealed record class LiveStreamInfo(
    [property: JsonPropertyName("protocol_name")] string ProtocolName,
    [property: JsonPropertyName("format")] IReadOnlyList<LiveStreamFormatInfo> Formats);

/// <summary>
/// 单一格式下的直播流。
/// </summary>
public sealed record class LiveStreamFormatInfo(
    [property: JsonPropertyName("format_name")] string FormatName,
    [property: JsonPropertyName("codec")] IReadOnlyList<LiveStreamCodecInfo> Codecs,
    [property: JsonPropertyName("master_url")] string? MasterUrl);

/// <summary>
/// 单一编码下的直播流。
/// </summary>
public sealed record class LiveStreamCodecInfo(
    [property: JsonPropertyName("codec_name")] string CodecName,
    [property: JsonPropertyName("current_qn")] long CurrentQuality,
    [property: JsonPropertyName("accept_qn")] IReadOnlyList<long> AcceptQualities,
    [property: JsonPropertyName("base_url")] string BaseUrl,
    [property: JsonPropertyName("url_info")] IReadOnlyList<LiveStreamUrlInfo> UrlInfos,
    [property: JsonPropertyName("hdr_qn")] long? HdrQuality,
    [property: JsonPropertyName("dolby_type")] long? DolbyType,
    [property: JsonPropertyName("attr_name")] string? AttributeName,
    [property: JsonPropertyName("drm")] bool? Drm,
    [property: JsonPropertyName("session")] string? Session,
    [property: JsonPropertyName("is_pushing")] bool? IsPushing,
    [property: JsonPropertyName("media_info")] LiveStreamMediaInfo? MediaInfo);

/// <summary>
/// 直播流 CDN 域名信息。
/// </summary>
public sealed record class LiveStreamUrlInfo(
    [property: JsonPropertyName("host")] string Host,
    [property: JsonPropertyName("extra")] string Extra,
    [property: JsonPropertyName("stream_ttl")] long StreamTtl);

/// <summary>
/// 直播流媒体参数。
/// </summary>
public sealed record class LiveStreamMediaInfo(
    [property: JsonPropertyName("height")] long Height,
    [property: JsonPropertyName("width")] long Width,
    [property: JsonPropertyName("realtime_avg_bw")] long RealtimeAverageBandwidth);

/// <summary>
/// 直播流 P2P 配置。
/// </summary>
public sealed record class LiveP2pData(
    [property: JsonPropertyName("p2p")] bool P2p,
    [property: JsonPropertyName("p2p_type")] long P2pType,
    [property: JsonPropertyName("m_p2p")] bool MobileP2p,
    [property: JsonPropertyName("m_servers")] IReadOnlyList<string>? MobileServers);
