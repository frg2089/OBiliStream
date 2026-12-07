using OBiliStream.BiliApi.Models;

namespace OBiliStream.BiliApi.Apis;

/// <summary>
/// 关注主播的直播情况、直播推荐与直播心跳。
/// </summary>
/// <remarks>
/// 文档来源：<c>docs/live/follow_up_live.md</c>、<c>docs/live/recommend.md</c>、<c>docs/live/report.md</c>。
/// </remarks>
public static class BiliLiveFeedApi
{
    extension(BiliApiClient client)
    {
        /// <summary>
        /// 获取用户关注的所有主播的直播情况。
        /// </summary>
        /// <param name="page">页码，默认 1。</param>
        /// <param name="pageSize">每页数量，有效值 1 到 10，默认 10。</param>
        /// <param name="ignoreRecord">一般为 1。</param>
        /// <exception cref="BiliApiResultException">未登录时错误码为 -101。</exception>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveFollowingList> GetFollowingRoomsAsync(
            long page = 1,
            long pageSize = 10,
            long? ignoreRecord = 1,
            CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/web-ucenter/user/following".WithQuery(
                    ("page", page),
                    ("page_size", pageSize),
                    ("ignoreRecord", ignoreRecord),
                    ("hit_ab", true)),
                BiliJsonSerializerContext.Default.LiveFollowingList,
                cancellationToken);

        /// <summary>
        /// 获取关注列表中正在直播的主播（PC 端）。
        /// </summary>
        /// <param name="hitAb">为 <see langword="true"/> 时能获取全部正在开播的直播间。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveFollowWebList> GetFollowWebListAsync(bool hitAb = true, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/web-ucenter/v1/xfetter/GetWebList".WithQuery(("hit_ab", hitAb)),
                BiliJsonSerializerContext.Default.LiveFollowWebList,
                cancellationToken);

        /// <summary>
        /// 获取主页直播推荐。
        /// </summary>
        /// <param name="platform">平台类型，实测可为任意非空串，默认 <c>web</c>。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveRecommendList> GetRecommendListAsync(string platform = "web", CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/web-interface/v1/webMain/getMoreRecList".WithQuery(
                    ("platform", platform),
                    ("web_location", "333.1007")),
                BiliJsonSerializerContext.Default.LiveRecommendList,
                cancellationToken);

        /// <summary>
        /// 上报直播心跳（Web 端）。
        /// </summary>
        /// <param name="roomId">真实直播间号。</param>
        /// <param name="nextInterval">上一次响应返回的 <c>next_interval</c>，首次上报填 60。</param>
        /// <remarks>
        /// 心跳正文为 <c>{nextInterval}|{roomId}|1|0</c> 的 base64 编码。
        /// </remarks>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveHeartbeatResult> SendHeartbeatAsync(long roomId, long nextInterval = 60, CancellationToken cancellationToken = default)
        {
            string heartbeat = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{nextInterval}|{roomId}|1|0"));
            return client.GetAsync(
                $"{BiliApiHosts.LiveTrace}/xlive/rdata-interface/v1/heartbeat/webHeartBeat".WithQuery(
                    ("hb", heartbeat),
                    ("pf", "web")),
                BiliJsonSerializerContext.Default.LiveHeartbeatResult,
                cancellationToken);
        }
    }
}
