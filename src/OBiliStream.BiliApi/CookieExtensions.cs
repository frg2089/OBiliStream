using System.Net;

namespace OBiliStream.BiliApi;

/// <summary>
/// Cookie 的读写扩展。
/// </summary>
public static class CookieExtensions
{
    extension(CookieContainer container)
    {
        /// <summary>
        /// 读取指定名称的 Cookie。
        /// </summary>
        /// <param name="name">Cookie 名称。</param>
        /// <param name="uri">用于匹配 Cookie 域的地址。</param>
        public string? TryGetCookie(string name, string uri = "https://live.bilibili.com/")
        {
            var cookie = container.GetCookies(new Uri(uri)).FirstOrDefault(i => string.Equals(i.Name, name, StringComparison.Ordinal));
            return cookie?.Value;
        }

        /// <summary>
        /// 读取指定名称的 Cookie，不存在时抛出异常。
        /// </summary>
        /// <param name="name">Cookie 名称。</param>
        /// <param name="uri">用于匹配 Cookie 域的地址。</param>
        /// <exception cref="BiliApiException">Cookie 不存在。</exception>
        public string RequireCookie(string name, string uri = "https://live.bilibili.com/")
            => container.TryGetCookie(name, uri) ?? throw new BiliApiException($"Cookie 中不存在 {name}，请先完成登录。");

        /// <summary>
        /// 写入 Cookie。
        /// </summary>
        /// <param name="name">Cookie 名称。</param>
        /// <param name="value">Cookie 值。</param>
        /// <param name="path">Cookie 路径。</param>
        /// <param name="domain">Cookie 域。</param>
        public void SetCookie(string name, string value, string path = "/", string domain = ".bilibili.com")
            => container.Add(new Cookie(name, value, path, domain));

        /// <summary>
        /// 读取全部 Cookie。
        /// </summary>
        public IReadOnlyList<Cookie> GetAllCookiesList()
            => [.. container.GetAllCookies().Cast<Cookie>()];
    }
}
