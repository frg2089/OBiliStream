using OBiliStream.BiliApi.Models;

namespace OBiliStream.BiliApi.Apis;

/// <summary>
/// 直播间管理。
/// </summary>
/// <remarks>
/// <para>
/// 文档来源：<c>docs/live/manage.md</c>。
/// </para>
/// <para>
/// 写操作需要登录 Cookie，并要求 Cookie <c>bili_jct</c> 与表单 <c>csrf</c> 一致。
/// </para>
/// </remarks>
public static class BiliLiveManageApi
{
    extension(BiliApiClient client)
    {
        /// <summary>
        /// 开通直播间。
        /// </summary>
        /// <param name="platform">平台标识。</param>
        /// <exception cref="BiliApiResultException">直播间已存在时错误码为 1531193016。</exception>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveCreateRoomData> CreateRoomAsync(string platform = "web", CancellationToken cancellationToken = default)
            => client.PostFormAsync(
                $"{BiliApiHosts.Live}/xlive/app-blink/v1/preLive/CreateRoom",
                new (string, object?)[]
                {
                    ("platform", platform),
                    ("visit_id", string.Empty),
                }.ToFormWithCsrf(client.CSRF),
                BiliJsonSerializerContext.Default.LiveCreateRoomData,
                cancellationToken);

        /// <summary>
        /// 更新直播间信息。
        /// </summary>
        /// <param name="roomId">直播间 id，须为当前账号的直播间。</param>
        /// <param name="title">直播间标题，最多 40 个字符。</param>
        /// <param name="areaId">直播分区 id（子分区 id）。</param>
        /// <param name="addTag">新增标签。</param>
        /// <param name="delTag">删除标签。指定 <paramref name="addTag"/> 时忽略。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveRoomUpdateData> UpdateRoomAsync(
            long roomId,
            string? title = null,
            long? areaId = null,
            string? addTag = null,
            string? delTag = null,
            CancellationToken cancellationToken = default)
            => client.PostFormAsync(
                $"{BiliApiHosts.Live}/room/v1/Room/update",
                new (string, object?)[]
                {
                    ("platform", "web"),
                    ("room_id", roomId),
                    ("title", title),
                    ("area_id", areaId),
                    ("add_tag", addTag),
                    ("del_tag", delTag),
                }.ToFormWithCsrf(client.CSRF),
                BiliJsonSerializerContext.Default.LiveRoomUpdateData,
                cancellationToken);

        /// <summary>
        /// 开始直播，成功后返回推流地址。
        /// </summary>
        /// <param name="roomId">直播间 id，须为当前账号的直播间。</param>
        /// <param name="areaId">直播分区 id（子分区 id）。</param>
        /// <param name="platform">直播平台：<c>pc</c>、<c>pc_link</c>（直播姬 PC）、<c>android_link</c>（直播姬 Android）。</param>
        /// <param name="version">直播姬版本号。</param>
        /// <param name="build">直播姬构建号。</param>
        /// <exception cref="BiliApiResultException">
        /// 例如 60009 分区不存在、60024 需要人脸认证、60034 系统维护仅支持直播姬开播、65530 登录失效。
        /// </exception>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveStartLiveData> StartLiveAsync(
            long roomId,
            long areaId,
            string platform = "pc_link",
            string? version = null,
            long? build = null,
            CancellationToken cancellationToken = default)
            => client.PostFormAsync(
                $"{BiliApiHosts.Live}/room/v1/Room/startLive",
                new (string, object?)[]
                {
                    ("room_id", roomId),
                    ("area_v2", areaId),
                    ("platform", platform),
                    ("version", version),
                    ("build", build),
                }.ToFormWithCsrf(client.CSRF),
                BiliJsonSerializerContext.Default.LiveStartLiveData,
                cancellationToken);

        /// <summary>
        /// 关闭直播。
        /// </summary>
        /// <param name="roomId">直播间 id，须为当前账号的直播间。</param>
        /// <param name="platform">直播平台：直播姬 PC 为 <c>pc_link</c>，Android 为 <c>android_link</c>。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveStopLiveData> StopLiveAsync(long roomId, string platform = "pc_link", CancellationToken cancellationToken = default)
            => client.PostFormAsync(
                $"{BiliApiHosts.Live}/room/v1/Room/stopLive",
                new (string, object?)[]
                {
                    ("platform", platform),
                    ("room_id", roomId),
                }.ToFormWithCsrf(client.CSRF),
                BiliJsonSerializerContext.Default.LiveStopLiveData,
                cancellationToken);

        /// <summary>
        /// 预更新直播间信息（封面、标题等）。
        /// </summary>
        /// <param name="title">直播间标题。</param>
        /// <param name="cover">封面链接，须位于 <c>hdslb.com</c> 域名下。</param>
        /// <param name="coverVertical">竖屏封面。</param>
        /// <param name="liveDirectionType">直播方向类型。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveRoomUpdateData> UpdatePreLiveInfoAsync(
            string? title = null,
            string? cover = null,
            string? coverVertical = null,
            long liveDirectionType = 1,
            CancellationToken cancellationToken = default)
            => client.PostFormAsync(
                $"{BiliApiHosts.Live}/xlive/app-blink/v1/preLive/UpdatePreLiveInfo",
                new (string, object?)[]
                {
                    ("platform", "web"),
                    ("mobi_app", "web"),
                    ("build", 1),
                    ("cover", cover),
                    ("title", title),
                    ("coverVertical", coverVertical),
                    ("liveDirectionType", liveDirectionType),
                    ("visit_id", string.Empty),
                }.ToFormWithCsrf(client.CSRF),
                BiliJsonSerializerContext.Default.LiveRoomUpdateData,
                cancellationToken);

        /// <summary>
        /// 更新直播间公告。
        /// </summary>
        /// <param name="roomId">直播间 id，须为当前账号的直播间。</param>
        /// <param name="uid">用户 id。</param>
        /// <param name="content">公告内容，最多 60 个字符，允许为空。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<IReadOnlyDictionary<string, object?>> UpdateRoomNewsAsync(
            long roomId,
            long uid,
            string content,
            CancellationToken cancellationToken = default)
            => client.PostFormAsync(
                $"{BiliApiHosts.Live}/xlive/app-blink/v1/index/updateRoomNews",
                new (string, object?)[]
                {
                    ("room_id", roomId),
                    ("uid", uid),
                    ("content", content),
                }.ToFormWithCsrf(client.CSRF),
                BiliJsonSerializerContext.Default.IReadOnlyDictionaryStringObject,
                cancellationToken);

        /// <summary>
        /// 获取 PC 直播姬最新版本信息。
        /// </summary>
        /// <param name="systemVersion">系统版本标识。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<HomePageLiveVersion> GetHomePageLiveVersionAsync(long systemVersion = 2, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/app-blink/v1/liveVersionInfo/getHomePageLiveVersion".WithQuery(("system_version", systemVersion)),
                BiliJsonSerializerContext.Default.HomePageLiveVersion,
                cancellationToken);
    }
}
