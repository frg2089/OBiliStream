using OBiliStream.BiliApi.Models;

namespace OBiliStream.BiliApi.Apis;

/// <summary>
/// 直播间礼物、大航海、粉丝团与贡献榜。
/// </summary>
/// <remarks>
/// 文档来源：<c>docs/live/gift.md</c>、<c>docs/live/guard.md</c>、<c>docs/live/user.md</c>。
/// </remarks>
public static class BiliLiveGiftApi
{
    extension(BiliApiClient client)
    {
        /// <summary>
        /// 获取直播间内可投喂的礼物面板。
        /// </summary>
        /// <param name="roomId">直播间号。</param>
        /// <param name="parentAreaId">父分区 id，不填写可能获取不到部分活动礼物。</param>
        /// <param name="areaId">子分区 id，不填写可能获取不到部分活动礼物。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveRoomGiftList> GetRoomGiftListAsync(
            long roomId,
            long? parentAreaId = null,
            long? areaId = null,
            CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/web-room/v1/giftPanel/roomGiftList".WithQuery(
                    ("platform", "pc"),
                    ("room_id", roomId),
                    ("area_parent_id", parentAreaId),
                    ("area_id", areaId)),
                BiliJsonSerializerContext.Default.LiveRoomGiftList,
                cancellationToken);

        /// <summary>
        /// 获取盲盒概率。
        /// </summary>
        /// <param name="giftId">盲盒对应的礼物 id，例如心动盲盒为 32251。</param>
        /// <exception cref="BiliApiResultException">需要登录 Cookie，未登录时错误码为 -101。</exception>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveBlindGiftInfo> GetBlindGiftInfoAsync(long giftId, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/general-interface/v1/blindFirstWin/getInfo".WithQuery(("gift_id", giftId)),
                BiliJsonSerializerContext.Default.LiveBlindGiftInfo,
                cancellationToken);

        /// <summary>
        /// 查询大航海成员，第 1 页的 <c>list</c> 从第 4 名开始，前三名位于 <c>top3</c>。
        /// </summary>
        /// <param name="roomId">直播间号。</param>
        /// <param name="anchorUid">主播 uid。</param>
        /// <param name="page">页数，从 1 开始。</param>
        /// <param name="pageSize">页大小，默认 20，最大 30。</param>
        /// <param name="sortType">排序方式：3、4、5 分别为按周、月、总航海亲密度排序。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveGuardTopList> GetGuardTopListAsync(
            long roomId,
            long anchorUid,
            long page = 1,
            long? pageSize = null,
            long? sortType = null,
            CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/app-room/v2/guardTab/topListNew".WithQuery(
                    ("roomid", roomId),
                    ("ruid", anchorUid),
                    ("page", page),
                    ("page_size", pageSize),
                    ("typ", sortType)),
                BiliJsonSerializerContext.Default.LiveGuardTopList,
                cancellationToken);

        /// <summary>
        /// 查询粉丝团成员。
        /// </summary>
        /// <param name="anchorUid">主播 uid。</param>
        /// <param name="page">页数，从 1 开始。</param>
        /// <param name="pageSize">每页返回的数量，最大 30。</param>
        /// <param name="rankType">排序方式：1 为粉丝牌仍亮着的成员，2 为所有没上过舰的成员。</param>
        /// <param name="timestamp">13 位时间戳。<paramref name="rankType"/> 为 2 时必填，取值不小于 1000。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveFansMembersRank> GetFansMembersRankAsync(
            long anchorUid,
            long page = 1,
            long pageSize = 10,
            long? rankType = null,
            long? timestamp = null,
            CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/general-interface/v1/rank/getFansMembersRank".WithQuery(
                    ("ruid", anchorUid),
                    ("page", page),
                    ("page_size", pageSize),
                    ("rank_type", rankType),
                    ("ts", timestamp)),
                BiliJsonSerializerContext.Default.LiveFansMembersRank,
                cancellationToken);

        /// <summary>
        /// 查询直播间贡献榜。
        /// </summary>
        /// <param name="roomId">房间号。</param>
        /// <param name="anchorUid">主播 uid。</param>
        /// <param name="page">页数，从 1 开始。</param>
        /// <param name="pageSize">页大小，最大 50。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveOnlineGoldRank> GetOnlineGoldRankAsync(
            long roomId,
            long anchorUid,
            long page = 1,
            long pageSize = 10,
            CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/general-interface/v1/rank/getOnlineGoldRank".WithQuery(
                    ("roomId", roomId),
                    ("ruid", anchorUid),
                    ("page", page),
                    ("pageSize", pageSize)),
                BiliJsonSerializerContext.Default.LiveOnlineGoldRank,
                cancellationToken);
    }
}
