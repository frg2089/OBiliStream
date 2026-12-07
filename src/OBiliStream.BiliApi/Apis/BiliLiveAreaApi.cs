using OBiliStream.BiliApi.Models;

namespace OBiliStream.BiliApi.Apis;

/// <summary>
/// 直播分区。
/// </summary>
/// <remarks>
/// 文档来源：<c>docs/live/live_area.md</c>。
/// </remarks>
public static class BiliLiveAreaApi
{
    extension(BiliApiClient client)
    {
        /// <summary>
        /// 获取全部直播间分区列表，共两级：父分区与子分区。
        /// </summary>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<IReadOnlyList<LiveAreaCategory>> GetAreasAsync(CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/room/v1/Area/getList",
                BiliJsonSerializerContext.Default.IReadOnlyListLiveAreaCategory,
                cancellationToken);
    }
}
