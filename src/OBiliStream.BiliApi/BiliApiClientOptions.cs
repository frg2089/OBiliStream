using System.ComponentModel.DataAnnotations;

namespace OBiliStream.BiliApi;

/// <summary>
/// <see cref="BiliApiClient"/> 的配置。
/// </summary>
/// <remarks>
/// 配置项均由 <c>BiliApiClient</c> 配置节绑定，代码内不提供默认值。
/// </remarks>
public sealed class BiliApiClientOptions
{
    /// <summary>
    /// 配置节名称。
    /// </summary>
    public const string SectionName = "BiliApiClient";

    /// <summary>
    /// Cookie 持久化文件路径。
    /// </summary>
    /// <remarks>
    /// 启动时从该文件反序列化 Cookie；响应包含 <c>Set-Cookie</c> 时写回该文件。
    /// </remarks>
    [Required]
    public required string CookieFile { get; set; }
}
