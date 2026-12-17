using System.Text.Json.Serialization;

namespace OBiliStream.BiliApi.Models;

/// <summary>
/// 服务器当前 UNIX 时间戳数据。
/// </summary>
public sealed class ServerTimestampData
{
    [JsonPropertyName("now")]
    public long Now { get; init; }
}
