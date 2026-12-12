using System.Text.Json.Serialization;

namespace OBiliStream.BiliApi.Models;

/// <summary>
/// 二维码登录轮询的响应数据。
/// </summary>
public sealed record class BiliQRCodeLoginStatusData(
    [property: JsonPropertyName("url")] string? Url,
    [property: JsonPropertyName("refresh_token")] string? RefreshToken,
    [property: JsonPropertyName("timestamp")] long? Timestamp,
    [property: JsonPropertyName("code")] int Code,
    [property: JsonPropertyName("message")] string? Message);
