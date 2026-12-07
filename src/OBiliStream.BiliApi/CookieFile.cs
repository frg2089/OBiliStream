using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OBiliStream.BiliApi;

/// <summary>
/// <see cref="CookieContainer"/> 的文件序列化。
/// </summary>
/// <remarks>
/// Cookie 以 JSON 数组持久化，可还原为等价的 <see cref="CookieContainer"/>。
/// </remarks>
public static class CookieFile
{
    extension(CookieContainer container)
    {
        /// <summary>
        /// 从文件反序列化 Cookie 并写入容器。
        /// </summary>
        /// <param name="path">Cookie 文件路径。文件不存在时不执行操作。</param>
        /// <exception cref="BiliApiException">Cookie 文件内容无法解析。</exception>
        public void LoadFromFile(string path)
        {
            ArgumentException.ThrowIfNullOrEmpty(path);
            if (!File.Exists(path))
                return;

            using FileStream stream = new(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            var records = JsonSerializer.Deserialize(stream, CookieJsonContext.Default.IReadOnlyListCookieRecord)
                ?? throw new BiliApiException($"Cookie 文件内容无法解析：{path}");

            foreach (var record in records)
                container.Add(record.ToCookie());
        }

        /// <summary>
        /// 将容器中的全部 Cookie 序列化到文件，目录不存在时自动创建。
        /// </summary>
        /// <param name="path">Cookie 文件路径。</param>
        public void SaveToFile(string path)
        {
            ArgumentException.ThrowIfNullOrEmpty(path);

            string? directory = Path.GetDirectoryName(Path.GetFullPath(path));
            if (directory is not null)
                Directory.CreateDirectory(directory);

            List<CookieRecord> records = [.. container.GetAllCookies().Cast<Cookie>().Select(CookieRecord.FromCookie)];
            using FileStream stream = new(path, FileMode.Create, FileAccess.Write, FileShare.None);
            JsonSerializer.Serialize(stream, records, CookieJsonContext.Default.IReadOnlyListCookieRecord);
        }
    }
}

/// <summary>
/// 可序列化的 Cookie 记录。
/// </summary>
/// <param name="Name">Cookie 名称。</param>
/// <param name="Value">Cookie 值。</param>
/// <param name="Domain">Cookie 域。</param>
/// <param name="Path">Cookie 路径。</param>
/// <param name="Expires">Cookie 过期时间，未设置时为 <see langword="null"/>。</param>
/// <param name="Secure">是否仅在安全连接下发送。</param>
/// <param name="HttpOnly">是否禁止脚本访问。</param>
public sealed record class CookieRecord(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("value")] string Value,
    [property: JsonPropertyName("domain")] string Domain,
    [property: JsonPropertyName("path")] string? Path,
    [property: JsonPropertyName("expires")] DateTimeOffset? Expires,
    [property: JsonPropertyName("secure")] bool Secure,
    [property: JsonPropertyName("httpOnly")] bool HttpOnly)
{
    internal static CookieRecord FromCookie(Cookie cookie)
        => new(
            cookie.Name,
            cookie.Value,
            cookie.Domain,
            cookie.Path,
            cookie.Expires == DateTime.MinValue ? null : new DateTimeOffset(cookie.Expires, TimeSpan.Zero),
            cookie.Secure,
            cookie.HttpOnly);

    internal Cookie ToCookie()
    {
        Cookie cookie = new(Name, Value, Path ?? "/", Domain)
        {
            Secure = Secure,
            HttpOnly = HttpOnly
        };
        if (Expires is { } expires)
            cookie.Expires = expires.UtcDateTime;

        return cookie;
    }
}

/// <summary>
/// Cookie 文件序列化上下文。
/// </summary>
[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(IReadOnlyList<CookieRecord>))]
public partial class CookieJsonContext : JsonSerializerContext;
