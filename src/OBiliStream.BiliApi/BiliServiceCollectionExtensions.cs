using System.Net;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace OBiliStream.BiliApi;

/// <summary>
/// <see cref="BiliApiClient"/> 的依赖注入注册扩展。
/// </summary>
/// <remarks>
/// 配置、主处理器与 Cookie 容器均在此扩展内创建；<see cref="CookieContainer"/> 不注册为可注入服务。
/// </remarks>
public static class BiliServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// 注册 <see cref="BiliApiClient"/>。
        /// </summary>
        /// <returns>传入的 <see cref="IServiceCollection"/>。</returns>
        /// <remarks>
        /// 配置绑定自 <see cref="BiliApiClientOptions.SectionName"/> 配置节，可由 <c>services.Configure&lt;BiliApiClientOptions&gt;</c> 覆盖。
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="services"/> 为 <see langword="null"/>。</exception>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Extensions.Configuration.Binder.SourceGeneration", "SYSLIB1100:没有为类型生成绑定逻辑", Justification = "配置绑定为运行时行为，无需源生成。")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Extensions.Configuration.Binder.SourceGeneration", "SYSLIB1101:没有为类型中的属性生成绑定逻辑", Justification = "配置绑定为运行时行为，无需源生成。")]
        public IServiceCollection AddBiliApiClient()
        {
            ArgumentNullException.ThrowIfNull(services);

            services.AddOptions<BiliApiClientOptions>()
                .BindConfiguration(BiliApiClientOptions.SectionName)
                .ValidateOnStart();

            services.TryAddSingleton<BiliCookieHolder>();

            services
                .AddHttpClient<BiliApiClient>()
                .ConfigureHttpClient((serviceProvider, httpClient) =>
                {
                    var configuration = serviceProvider.GetRequiredService<IConfiguration>();
                    configuration.Bind($"{BiliApiClientOptions.SectionName}:Client", httpClient);
                })
                .ConfigurePrimaryHttpMessageHandler(serviceProvider =>
                {
                    var configuration = serviceProvider.GetRequiredService<IConfiguration>();
                    HttpClientHandler handler = new();
                    configuration.Bind($"{BiliApiClientOptions.SectionName}:Handler", handler);

                    var options = serviceProvider.GetRequiredService<IOptions<BiliApiClientOptions>>().Value;

                    CookieContainer container = new();
                    if (options.CookieFile is { Length: > 0 } path)
                        container.LoadFromFile(path);

                    serviceProvider.GetRequiredService<BiliCookieHolder>().Container = container;
                    handler.UseCookies = true;
                    handler.CookieContainer = container;

                    return handler;
                });

            return services;
        }
    }
}
