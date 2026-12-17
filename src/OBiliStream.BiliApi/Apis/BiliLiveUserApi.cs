using OBiliStream.BiliApi.Models;

namespace OBiliStream.BiliApi.Apis;

/// <summary>
/// 直播间用户侧接口：签到、粉丝勋章、观看时长与用户名片。
/// </summary>
/// <remarks>
/// 文档来源：<c>docs/live/user.md</c>。
/// </remarks>
public static class BiliLiveUserApi
{
    extension(BiliApiClient client)
    {
        /// <summary>
        /// 获取本月直播签到信息。
        /// </summary>
        /// <exception cref="BiliApiResultException">未登录时错误码为 -101。</exception>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveSignInfo> GetSignInfoAsync(CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/web-ucenter/v1/sign/WebGetSignInfo",
                BiliJsonSerializerContext.Default.LiveSignInfo,
                cancellationToken);

        /// <summary>
        /// 获取上月直播签到信息。
        /// </summary>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveLastMonthSignInfo> GetLastMonthSignInfoAsync(CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/sign/getLastMonthSignDays",
                BiliJsonSerializerContext.Default.LiveLastMonthSignInfo,
                cancellationToken);

        /// <summary>
        /// 获取自己持有的粉丝勋章。
        /// </summary>
        /// <param name="page">返回结果页数。</param>
        /// <param name="pageSize">每页数量，最大 10。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveMyMedals> GetMyMedalsAsync(long page = 1, long pageSize = 10, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/app-ucenter/v1/user/GetMyMedals".WithQuery(
                    ("page", page),
                    ("page_size", pageSize)),
                BiliJsonSerializerContext.Default.LiveMyMedals,
                cancellationToken);

        /// <summary>
        /// 佩戴粉丝勋章。
        /// </summary>
        /// <param name="medalId">勋章 id。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<IReadOnlyDictionary<string, object?>> WearMedalAsync(long medalId, CancellationToken cancellationToken = default)
            => client.PostFormAsync(
                $"{BiliApiHosts.Live}/xlive/web-room/v1/fansMedal/wear",
                new (string, object?)[]
                {
                    ("medal_id", medalId),
                }.ToFormWithCsrf(client.CSRF),
                BiliJsonSerializerContext.Default.IReadOnlyDictionaryStringObject,
                cancellationToken);

        /// <summary>
        /// 查询用户在直播间的信息。
        /// </summary>
        /// <param name="uid">目标用户 uid。</param>
        /// <param name="anchorUid">主播 uid。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveUserCard> GetRoomUserCardAsync(long uid, long anchorUid, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/app-ucenter/v2/card/user".WithQuery(
                    ("uid", uid),
                    ("ruid", anchorUid)),
                BiliJsonSerializerContext.Default.LiveUserCard,
                cancellationToken);

        /// <summary>
        /// 查询自己在某直播间的观看时长与大航海陪伴天数。
        /// </summary>
        /// <param name="anchorUid">主播 uid。</param>
        /// <param name="platform">平台标识。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<IReadOnlyDictionary<string, object?>> GetGuardActiveAsync(long anchorUid, string platform = "android", CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/general-interface/v1/guard/GuardActive".WithQuery(
                    ("platform", platform),
                    ("ruid", anchorUid)),
                BiliJsonSerializerContext.Default.IReadOnlyDictionaryStringObject,
                cancellationToken);

        /// <summary>
        /// 获取直播 APP 电池任务进度。
        /// </summary>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveUserTaskProgress> GetUserTaskProgressAsync(CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/app-ucenter/v1/userTask/GetUserTaskProgress",
                BiliJsonSerializerContext.Default.LiveUserTaskProgress,
                cancellationToken);

        /// <summary>
        /// 领取直播 APP 电池任务奖励。
        /// </summary>
        /// <param name="targetId">可任意直播房间号。</param>
        /// <param name="rewardIndex">任务 id（"0"：每日任务；"1"~"3"：每周任务 id）。</param>
        /// <param name="accessKey">APP 登录 Token。</param>
        /// <param name="appkey">APPKey。</param>
        /// <param name="sign">APP 签名。</param>
        /// <param name="ts">时间戳，单位秒。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveUserTaskReceiveRewardsResult> ReceiveUserTaskRewardsAsync(
            long targetId,
            string rewardIndex,
            string accessKey,
            string appkey,
            string sign,
            long ts,
            CancellationToken cancellationToken = default)
            => client.PostFormAsync(
                $"{BiliApiHosts.Live}/xlive/app-ucenter/v1/userTask/UserTaskReceiveRewards".WithQuery(
                    ("access_key", accessKey),
                    ("appkey", appkey),
                    ("reward_index", rewardIndex),
                    ("sign", sign),
                    ("target_id", targetId),
                    ("ts", ts)),
                [],
                BiliJsonSerializerContext.Default.LiveUserTaskReceiveRewardsResult,
                cancellationToken);
    }
}
