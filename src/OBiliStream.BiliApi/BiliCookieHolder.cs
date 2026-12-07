using System.Net;

namespace OBiliStream.BiliApi;

/// <summary>
/// 保存主处理器使用的 <see cref="CookieContainer"/>，供 <see cref="BiliApiClient"/> 读取。
/// </summary>
/// <remarks>
/// 注册扩展写入容器，客户端读取同一实例。该容器不作为服务注册到依赖注入容器。
/// </remarks>
public sealed class BiliCookieHolder
{
    private volatile CookieContainer? _container;

    /// <summary>
    /// 共享的 Cookie 容器。
    /// </summary>
    /// <exception cref="BiliApiException">容器尚未写入。</exception>
    public CookieContainer Container
    {
        get => _container ?? throw new BiliApiException("Cookie 容器尚未初始化。");
        internal set => _container = value;
    }
}
