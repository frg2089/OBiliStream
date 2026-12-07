using OBiliStream.BiliApi.Models;

namespace OBiliStream.BiliApi.Apis;

/// <summary>
/// 视频基本信息。
/// </summary>
/// <remarks>
/// 文档来源：<c>docs/video/info.md</c>。
/// </remarks>
public static class BiliVideoApi
{
    extension(BiliApiClient client)
    {
        /// <summary>
        /// 获取视频详细信息，<paramref name="aid"/> 与 <paramref name="bvid"/> 任选一个。
        /// </summary>
        /// <param name="aid">稿件 avid。</param>
        /// <param name="bvid">稿件 bvid。</param>
        /// <exception cref="BiliApiResultException">
        /// -400 请求错误、-403 权限不足、-404 视频不存在、62002 稿件不可见、62004 审核中、62012 仅 UP 主可见。
        /// </exception>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<VideoInfoData> GetVideoInfoAsync(long? aid = null, string? bvid = null, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Api}/x/web-interface/view".WithQuery(
                    ("aid", aid),
                    ("bvid", bvid)),
                BiliJsonSerializerContext.Default.VideoInfoData,
                cancellationToken);

        /// <summary>
        /// 获取视频分 P 列表。
        /// </summary>
        /// <param name="aid">稿件 avid。</param>
        /// <param name="bvid">稿件 bvid。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<IReadOnlyList<VideoPageListItem>> GetVideoPagesAsync(long? aid = null, string? bvid = null, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Api}/x/player/pagelist".WithQuery(
                    ("aid", aid),
                    ("bvid", bvid)),
                BiliJsonSerializerContext.Default.IReadOnlyListVideoPageListItem,
                cancellationToken);

        /// <summary>
        /// 获取单视频推荐列表，最多 40 条。
        /// </summary>
        /// <param name="aid">稿件 avid。</param>
        /// <param name="bvid">稿件 bvid。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<IReadOnlyList<VideoInfoData>> GetRelatedVideosAsync(long? aid = null, string? bvid = null, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Api}/x/web-interface/archive/related".WithQuery(
                    ("aid", aid),
                    ("bvid", bvid)),
                BiliJsonSerializerContext.Default.IReadOnlyListVideoInfoData,
                cancellationToken);

        /// <summary>
        /// 获取视频简介。
        /// </summary>
        /// <param name="aid">稿件 avid。</param>
        /// <param name="bvid">稿件 bvid。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<string> GetVideoDescriptionAsync(long? aid = null, string? bvid = null, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Api}/x/web-interface/archive/desc".WithQuery(
                    ("aid", aid),
                    ("bvid", bvid)),
                BiliJsonSerializerContext.Default.String,
                cancellationToken);
    }
}
