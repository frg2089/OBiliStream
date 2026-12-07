using System.Text.Json.Serialization;

namespace OBiliStream.BiliApi.Models;

/// <summary>
/// 哔哩哔哩接口的统一响应外壳。
/// </summary>
/// <remarks>
/// 响应体通常为 <c>{ "code": 0, "message": "0", "ttl": 1, "data": {...} }</c>；部分接口以 <c>msg</c> 代替 <c>message</c>。
/// </remarks>
public sealed record class BiliApiResult<T>(
    [property: JsonPropertyName("code")] int Code,
    [property: JsonPropertyName("message")] string? Message,
    [property: JsonPropertyName("msg")] string? Msg,
    [property: JsonPropertyName("ttl")] int? Ttl,
    [property: JsonPropertyName("data")] T Data);
