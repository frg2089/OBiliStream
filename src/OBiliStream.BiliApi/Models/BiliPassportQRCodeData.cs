using System.Text.Json.Serialization;

namespace OBiliStream.BiliApi.Models;

/// <summary>
/// 获取二维码登录凭证的响应数据。
/// </summary>
public sealed record class BiliPassportQRCodeData(
    [property: JsonPropertyName("url")] string Url,
    [property: JsonPropertyName("qrcode_key")] string QRCodeKey);
