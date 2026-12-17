using OBiliStream.BiliApi.Models;

namespace OBiliStream.BiliApi.Apis;

/// <summary>
/// 杂项接口：服务器时间戳等。
/// </summary>
/// <remarks>
/// 文档来源：<c>docs/misc/time_stamp.md</c>。
/// </remarks>
public static class BiliMiscApi
{
    extension(BiliApiClient client)
    {
        /// <summary>
        /// 获取服务器当前 UNIX 时间戳。
        /// </summary>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<ServerTimestampData> GetServerNowAsync(CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Api}/x/server/now",
                BiliJsonSerializerContext.Default.ServerTimestampData,
                cancellationToken);
    }
}
