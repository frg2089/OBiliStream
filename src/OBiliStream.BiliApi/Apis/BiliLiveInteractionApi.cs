using OBiliStream.BiliApi.Models;

namespace OBiliStream.BiliApi.Apis;

/// <summary>
/// 直播间表情、投票与红包。
/// </summary>
/// <remarks>
/// 文档来源：<c>docs/live/emoticons.md</c>、<c>docs/live/live_vote.md</c>、<c>docs/live/redpocket.md</c>。
/// </remarks>
public static class BiliLiveInteractionApi
{
    extension(BiliApiClient client)
    {
        /// <summary>
        /// 获取直播间的表情包。
        /// </summary>
        /// <param name="roomId">直播间长号，不支持短号。</param>
        /// <param name="platform">平台，已 <c>pc</c>、<c>android</c>、<c>ios</c>。</param>
        /// <exception cref="BiliApiResultException">需要登录 Cookie，未登录时错误码为 -101。</exception>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveEmoticonPackages> GetEmoticonsAsync(long roomId, string platform = "pc", CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/web-ucenter/v2/emoticon/GetEmoticons".WithQuery(
                    ("room_id", roomId),
                    ("platform", platform)),
                BiliJsonSerializerContext.Default.LiveEmoticonPackages,
                cancellationToken);

        /// <summary>
        /// 查询投票信息。
        /// </summary>
        /// <param name="roomId">直播间 id，必须是登录信息对应的直播间。</param>
        /// <exception cref="BiliApiResultException">未登录时错误码为 -101；不是自己的直播间时 <c>data</c> 为 <see langword="null"/>。</exception>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveVotePanel> GetVotePanelAsync(long roomId, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/app-room/v1/dm/interaction/votePanel".WithQuery(("room_id", roomId)),
                BiliJsonSerializerContext.Default.LiveVotePanel,
                cancellationToken);

        /// <summary>
        /// 查询投票历史。
        /// </summary>
        /// <param name="roomId">直播间 id，必须是登录信息对应的直播间。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveVoteHistory> GetVoteHistoryAsync(long roomId, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/app-room/v1/dm/interaction/voteHistory".WithQuery(("room_id", roomId)),
                BiliJsonSerializerContext.Default.LiveVoteHistory,
                cancellationToken);

        /// <summary>
        /// 创建直播投票。
        /// </summary>
        /// <param name="roomId">直播间 id，必须是登录信息对应的直播间。</param>
        /// <param name="duration">持续时间，单位为分钟，取值范围 0 到 10。</param>
        /// <param name="question">投票问题。</param>
        /// <param name="optionA">选项 A。</param>
        /// <param name="optionB">选项 B。</param>
        /// <param name="templateId">投票模板 id。</param>
        /// <param name="liveKey">直播场次 key。</param>
        /// <exception cref="BiliApiResultException">-404 不是自己的直播间、-111 CSRF 校验失败、-101 未登录。</exception>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveCreateVoteResult> CreateVoteAsync(
            long roomId,
            long duration,
            string question,
            string optionA,
            string optionB,
            long? templateId = null,
            string? liveKey = null,
            CancellationToken cancellationToken = default)
            => client.PostFormAsync(
                $"{BiliApiHosts.Live}/xlive/app-room/v1/dm/interaction/createVote",
                new (string, object?)[]
                {
                    ("room_id", roomId),
                    ("duration", duration),
                    ("question", question),
                    ("option_a", optionA),
                    ("option_b", optionB),
                    ("template_id", templateId),
                    ("live_key", liveKey),
                    ("visit_id", string.Empty),
                }.ToFormWithCsrf(client.CSRF),
                BiliJsonSerializerContext.Default.LiveCreateVoteResult,
                cancellationToken);

        /// <summary>
        /// 终止直播投票。
        /// </summary>
        /// <param name="roomId">直播间 id，必须是登录信息对应的直播间。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveCreateVoteResult> TerminateVoteAsync(long roomId, CancellationToken cancellationToken = default)
            => client.PostFormAsync(
                $"{BiliApiHosts.Live}/xlive/app-room/v1/dm/interaction/terminateVote",
                new (string, object?)[]
                {
                    ("room_id", roomId),
                    ("visit_id", string.Empty),
                }.ToFormWithCsrf(client.CSRF),
                BiliJsonSerializerContext.Default.LiveCreateVoteResult,
                cancellationToken);

        /// <summary>
        /// 获取指定直播间的人气红包信息。
        /// </summary>
        /// <param name="roomId">直播间 id。</param>
        /// <remarks>
        /// 未登录时 <c>user_status</c> 恒为 2（未参与）；无红包时 <c>popularity_red_pocket</c> 为 <see langword="null"/>。
        /// </remarks>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveLotteryInfo> GetLotteryInfoAsync(long roomId, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/lottery-interface/v1/lottery/getLotteryInfoWeb".WithQuery(("roomid", roomId)),
                BiliJsonSerializerContext.Default.LiveLotteryInfo,
                cancellationToken);
    }
}
