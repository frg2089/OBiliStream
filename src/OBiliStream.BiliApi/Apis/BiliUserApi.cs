using OBiliStream.BiliApi.Models;

namespace OBiliStream.BiliApi.Apis;

/// <summary>
/// 用户基本信息与登录态。
/// </summary>
/// <remarks>
/// 文档来源：<c>docs/user/info.md</c>、<c>docs/login/login_info.md</c>。
/// </remarks>
public static class BiliUserApi
{
    extension(BiliApiClient client)
    {
        /// <summary>
        /// 获取导航栏用户信息，该接口同时提供 WBI 实时口令。
        /// </summary>
        /// <remarks>
        /// 未登录时接口返回 -101，此处会抛出 <see cref="BiliApiResultException"/>。
        /// </remarks>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<NavigationUserInfo> GetNavigationUserInfoAsync(CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Api}/x/web-interface/nav",
                BiliJsonSerializerContext.Default.NavigationUserInfo,
                cancellationToken);

        /// <summary>
        /// 获取当前登录用户的状态数。
        /// </summary>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<NavigationStat> GetNavigationStatAsync(CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Api}/x/web-interface/nav/stat",
                BiliJsonSerializerContext.Default.NavigationStat,
                cancellationToken);

        /// <summary>
        /// 获取用户空间详细信息。该接口需要 WBI 签名。
        /// </summary>
        /// <param name="mid">目标用户 mid。</param>
        /// <exception cref="BiliApiResultException">-352 风控校验失败、-404 用户不存在。</exception>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<UserSpaceInfo> GetUserSpaceInfoAsync(long mid, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Api}/x/space/wbi/acc/info".WithQuery(("mid", mid)),
                BiliJsonSerializerContext.Default.UserSpaceInfo,
                cancellationToken);

        /// <summary>
        /// 获取用户名片信息。
        /// </summary>
        /// <param name="mid">目标用户 mid。</param>
        /// <param name="photo">是否返回主页头图。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<UserCardData> GetUserCardAsync(long mid, bool? photo = null, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Api}/x/web-interface/card".WithQuery(
                    ("mid", mid),
                    ("photo", photo)),
                BiliJsonSerializerContext.Default.UserCardData,
                cancellationToken);

        /// <summary>
        /// 获取用户关系状态数。
        /// </summary>
        /// <param name="mid">目标用户 mid。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<UserRelationStat> GetRelationStatAsync(long mid, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Api}/x/relation/stat".WithQuery(("vmid", mid)),
                BiliJsonSerializerContext.Default.UserRelationStat,
                cancellationToken);
    }
}
