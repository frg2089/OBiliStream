using OBiliStream.BiliApi.Models;

namespace OBiliStream.BiliApi.Apis;

/// <summary>
/// 直播间弹幕。
/// </summary>
/// <remarks>
/// 文档来源：<c>docs/live/danmaku.md</c>。
/// </remarks>
public static class BiliLiveDanmakuApi
{
    extension(BiliApiClient client)
    {
        /// <summary>
        /// 获取当前用户在该直播间可发送的弹幕配置。
        /// </summary>
        /// <param name="roomId">直播间 id。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveDanmakuConfig> GetDanmakuConfigAsync(long roomId, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/web-room/v1/dM/GetDMConfigByGroup".WithQuery(("room_id", roomId)),
                BiliJsonSerializerContext.Default.LiveDanmakuConfig,
                cancellationToken);

        /// <summary>
        /// 获取直播间最近的历史弹幕，管理员与普通用户各最多 10 条。
        /// </summary>
        /// <param name="roomId">直播间短 id。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveDanmakuHistory> GetHistoryAsync(long roomId, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/web-room/v1/dM/gethistory".WithQuery(("roomid", roomId)),
                BiliJsonSerializerContext.Default.LiveDanmakuHistory,
                cancellationToken);

        /// <summary>
        /// 设置本人在该直播间的弹幕样式。
        /// </summary>
        /// <param name="roomId">直播间 id。</param>
        /// <param name="color">颜色值，如 <c>0xffffff</c>；与 <paramref name="mode"/> 同时存在时只处理颜色。</param>
        /// <param name="mode">弹幕模式；与 <paramref name="color"/> 同时存在时被忽略。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveDanmakuConfigResult> SetDanmakuConfigAsync(
            long roomId,
            string? color = null,
            long? mode = null,
            CancellationToken cancellationToken = default)
            => client.PostFormAsync(
                $"{BiliApiHosts.Live}/xlive/web-room/v1/dM/AjaxSetConfig",
                new (string, object?)[]
                {
                    ("room_id", roomId),
                    ("color", color),
                    ("mode", mode),
                }.ToFormWithCsrf(client.CSRF),
                BiliJsonSerializerContext.Default.LiveDanmakuConfigResult,
                cancellationToken);

        /// <summary>
        /// 发送直播弹幕。
        /// </summary>
        /// <param name="roomId">直播间 id。</param>
        /// <param name="message">弹幕内容。</param>
        /// <param name="fontSize">字体大小，默认 25。</param>
        /// <param name="color">十进制颜色值，默认白色。</param>
        /// <param name="mode">展示模式，默认 1（滚动）。</param>
        /// <param name="replyMid">要“@”的用户 mid。</param>
        /// <param name="replyDanmakuId">要回复的弹幕 id。</param>
        /// <exception cref="BiliApiResultException">
        /// 例如 1003212 超出限制长度、10031 发送频率过快、-111 CSRF 校验失败、-101 未登录。
        /// </exception>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveSendDanmakuResult> SendDanmakuAsync(
            long roomId,
            string message,
            int fontSize = 25,
            int color = 16777215,
            int mode = 1,
            long? replyMid = null,
            string? replyDanmakuId = null,
            CancellationToken cancellationToken = default)
            => client.PostFormAsync(
                $"{BiliApiHosts.Live}/msg/send",
                new (string, object?)[]
                {
                    ("roomid", roomId),
                    ("msg", message),
                    ("rnd", DateTimeOffset.UtcNow.ToUnixTimeSeconds()),
                    ("fontsize", fontSize),
                    ("color", color),
                    ("mode", mode),
                    ("bubble", 0),
                    ("room_type", 0),
                    ("jumpfrom", 0),
                    ("reply_mid", replyMid),
                    ("reply_attr", 0),
                    ("reply_uname", string.Empty),
                    ("replay_dmid", replyDanmakuId),
                }.ToFormWithCsrf(client.CSRF),
                BiliJsonSerializerContext.Default.LiveSendDanmakuResult,
                cancellationToken);
    }
}
