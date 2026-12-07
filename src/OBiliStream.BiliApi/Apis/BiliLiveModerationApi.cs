using OBiliStream.BiliApi.Models;

namespace OBiliStream.BiliApi.Apis;

/// <summary>
/// 直播间禁言与直播回放。
/// </summary>
/// <remarks>
/// 文档来源：<c>docs/live/silent_user_manage.md</c>、<c>docs/live/live_replay.md</c>。
/// </remarks>
public static class BiliLiveModerationApi
{
    extension(BiliApiClient client)
    {
        /// <summary>
        /// 禁言观众。
        /// </summary>
        /// <param name="roomId">直播间 id。</param>
        /// <param name="targetUid">要禁言的 uid。</param>
        /// <param name="hour">禁言时长：-1 为永久，0 为本场直播。</param>
        /// <param name="message">要禁言的弹幕内容。</param>
        /// <exception cref="BiliApiResultException">未登录时错误码为 -101。</exception>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<IReadOnlyDictionary<string, object?>> AddSilentUserAsync(
            long roomId,
            long targetUid,
            long hour = 0,
            string? message = null,
            CancellationToken cancellationToken = default)
            => client.PostFormAsync(
                $"{BiliApiHosts.Live}/xlive/web-ucenter/v1/banned/AddSilentUser",
                new (string, object?)[]
                {
                    ("room_id", roomId),
                    ("tuid", targetUid),
                    ("msg", message),
                    ("mobile_app", "web"),
                    ("hour", hour),
                    ("visit_id", string.Empty),
                }.ToFormWithCsrf(client.CSRF),
                BiliJsonSerializerContext.Default.IReadOnlyDictionaryStringObject,
                cancellationToken);

        /// <summary>
        /// 查询直播间禁言列表。
        /// </summary>
        /// <param name="roomId">直播间 id。</param>
        /// <param name="page">列表页码。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveSilentUserList> GetSilentUserListAsync(long roomId, long page = 1, CancellationToken cancellationToken = default)
            => client.PostFormAsync(
                $"{BiliApiHosts.Live}/xlive/web-ucenter/v1/banned/GetSilentUserList",
                new (string, object?)[]
                {
                    ("room_id", roomId),
                    ("ps", page),
                    ("visit_id", string.Empty),
                }.ToFormWithCsrf(client.CSRF),
                BiliJsonSerializerContext.Default.LiveSilentUserList,
                cancellationToken);

        /// <summary>
        /// 解除禁言。
        /// </summary>
        /// <param name="roomId">直播间 id。</param>
        /// <param name="id">禁言记录 id，由 <see cref="GetSilentUserListAsync"/> 获取。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<IReadOnlyDictionary<string, object?>> DeleteRoomBlockUserAsync(long roomId, long id, CancellationToken cancellationToken = default)
            => client.PostFormAsync(
                $"{BiliApiHosts.Live}/banned_service/v1/Silent/del_room_block_user",
                new (string, object?)[]
                {
                    ("roomid", roomId),
                    ("id", id),
                    ("visit_id", string.Empty),
                }.ToFormWithCsrf(client.CSRF),
                BiliJsonSerializerContext.Default.IReadOnlyDictionaryStringObject,
                cancellationToken);

        /// <summary>
        /// 获取当前账号的直播回放列表，仅返回最近 14 天。
        /// </summary>
        /// <param name="page">页码。</param>
        /// <param name="pageSize">每页数量，最大 30。</param>
        /// <exception cref="BiliApiResultException">未登录时错误码为 -101。</exception>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveReplayList> GetReplayListAsync(long page = 1, long pageSize = 30, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/app-blink/v1/anchorVideo/AnchorGetReplayList".WithQuery(
                    ("page", page),
                    ("page_size", pageSize)),
                BiliJsonSerializerContext.Default.LiveReplayList,
                cancellationToken);
    }
}
