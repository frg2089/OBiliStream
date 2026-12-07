namespace OBiliStream.BiliApi;

/// <summary>
/// <see cref="BiliApiClient"/> 使用的 Web API 根地址。
/// </summary>
public static class BiliApiHosts
{
    /// <summary>
    /// 主 API 主机。
    /// </summary>
    public const string Api = "https://api.bilibili.com";

    /// <summary>
    /// 直播 API 主机。
    /// </summary>
    public const string Live = "https://api.live.bilibili.com";

    /// <summary>
    /// 直播长连接（WebSocket）主机。
    /// </summary>
    public const string LiveWs = "wss://broadcastlv.chat.bilibili.com";

    /// <summary>
    /// 直播心跳上报主机。
    /// </summary>
    public const string LiveTrace = "https://live-trace.bilibili.com";

    /// <summary>
    /// 登录（通行证）主机。
    /// </summary>
    public const string Passport = "https://passport.bilibili.com";

    /// <summary>
    /// 账号与私信接口主机。
    /// </summary>
    public const string Vc = "https://api.vc.bilibili.com";

    /// <summary>
    /// 搜索接口主机。
    /// </summary>
    public const string Search = "https://s.search.bilibili.com";


}
