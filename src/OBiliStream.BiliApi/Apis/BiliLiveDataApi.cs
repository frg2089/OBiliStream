using OBiliStream.BiliApi.Models;

namespace OBiliStream.BiliApi.Apis;

/// <summary>
/// 直播数据与流水。
/// </summary>
/// <remarks>
/// 文档来源：<c>docs/live/live_data.md</c>、<c>docs/live/live_bill.md</c>。
/// </remarks>
public static class BiliLiveDataApi
{
    extension(BiliApiClient client)
    {
        /// <summary>
        /// 获取某场直播的直播数据，最好在直播结束时立即调用。
        /// </summary>
        /// <param name="liveKey">开播接口返回的 <c>live_key</c>。</param>
        /// <exception cref="BiliApiResultException">未登录时错误码为 -101。</exception>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveSessionData> GetSessionDataAsync(string liveKey, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/app-blink/v1/live/StopLiveData".WithQuery(("live_key", liveKey)),
                BiliJsonSerializerContext.Default.LiveSessionData,
                cancellationToken);

        /// <summary>
        /// 获取直播表现（雷达图数据）。
        /// </summary>
        /// <exception cref="BiliApiResultException">未登录时错误码为 -101。</exception>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveOverviewData> GetOverviewAsync(CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/app-blink/v1/date/Overview",
                BiliJsonSerializerContext.Default.LiveOverviewData,
                cancellationToken);

        /// <summary>
        /// 获取所有礼物列表。
        /// </summary>
        /// <exception cref="BiliApiResultException">接口已下线时错误码为 -404。</exception>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<IReadOnlyList<LiveGiftType>> GetGiftTypesAsync(CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/gift/v1/master/getGiftTypes",
                BiliJsonSerializerContext.Default.IReadOnlyListLiveGiftType,
                cancellationToken);

        /// <summary>
        /// 获取某一天的直播流水。
        /// </summary>
        /// <param name="beginTime">流水的日期，格式为 <c>yyyy-MM-dd</c>。</param>
        /// <param name="limit">一页条目数。</param>
        /// <param name="coinType">礼物类型：0 所有、1 电池礼物、2 银瓜子礼物。</param>
        /// <param name="lastId">上一页页末的礼物列表 id，翻页时传入。</param>
        /// <param name="giftId">筛选的礼物 id。</param>
        /// <exception cref="BiliApiResultException">未登录时错误码为 -101。</exception>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveGiftStream> GetReceivedGiftStreamAsync(
            DateOnly beginTime,
            long limit = 20,
            long coinType = 0,
            long? lastId = null,
            long? giftId = null,
            CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/revenue/v1/giftStream/getReceivedGiftStreamNextList".WithQuery(
                    ("limit", limit),
                    ("coin_type", coinType),
                    ("begin_time", beginTime.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)),
                    ("last_id", lastId),
                    ("gift_id", giftId)),
                BiliJsonSerializerContext.Default.LiveGiftStream,
                cancellationToken);
    }
}
