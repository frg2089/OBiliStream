using System.Text.Json.Serialization;

namespace OBiliStream.BiliApi.Models;

/// <summary>
/// 旧版直播流地址（<c>room/v1/Room/playUrl</c>）。
/// </summary>
public sealed record class LiveStreamUrlData(
    [property: JsonPropertyName("current_quality")] long CurrentQuality,
    [property: JsonPropertyName("accept_quality")] IReadOnlyList<string> AcceptQualities,
    [property: JsonPropertyName("current_qn")] long CurrentQn,
    [property: JsonPropertyName("quality_description")] IReadOnlyList<LiveStreamQualityDescription> QualityDescriptions,
    [property: JsonPropertyName("durl")] IReadOnlyList<LiveStreamUrlItem> Urls);

/// <summary>
/// 旧版直播流的画质描述。
/// </summary>
public sealed record class LiveStreamQualityDescription(
    [property: JsonPropertyName("qn")] long Quality,
    [property: JsonPropertyName("desc")] string Description);

/// <summary>
/// 旧版直播流的单条地址。
/// </summary>
public sealed record class LiveStreamUrlItem(
    [property: JsonPropertyName("url")] string Url,
    [property: JsonPropertyName("length")] long Length,
    [property: JsonPropertyName("order")] long Order,
    [property: JsonPropertyName("stream_type")] long StreamType,
    [property: JsonPropertyName("p2p_type")] long P2pType);
