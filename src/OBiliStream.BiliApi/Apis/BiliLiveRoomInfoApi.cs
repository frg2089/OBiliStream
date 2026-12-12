using OBiliStream.BiliApi.Models;

namespace OBiliStream.BiliApi.Apis;

/// <summary>
/// 直播间信息查询。
/// </summary>
/// <remarks>
/// 文档来源：<c>docs/live/info.md</c>。
/// </remarks>
public static class BiliLiveRoomInfoApi
{
    extension(BiliApiClient client)
    {
        /// <summary>
        /// 获取直播间信息。
        /// </summary>
        /// <param name="roomId">直播间号，短号亦可。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveRoomInfoData> GetInfoAsync(long roomId, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/room/v1/Room/get_info".WithQuery(("room_id", roomId)),
                BiliJsonSerializerContext.Default.LiveRoomInfoData,
                cancellationToken);

        /// <summary>
        /// 获取用户对应的直播间信息。
        /// </summary>
        /// <param name="mid">目标用户 mid。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveRoomInfoDataFromMid> GetInfoByMidAsync(long mid, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/room/v1/Room/getRoomInfoOld".WithQuery(("mid", mid)),
                BiliJsonSerializerContext.Default.LiveRoomInfoDataFromMid,
                cancellationToken);

        /// <summary>
        /// 获取当前登录用户自己的直播间信息。
        /// </summary>
        /// <exception cref="BiliApiResultException">未登录，或当前用户没有直播间。</exception>
        public async Task<LiveRoomInfoData> GetMyRoomInfoAsync(CancellationToken cancellationToken = default)
        {
            var user = await client.GetNavigationUserInfoAsync(cancellationToken);
            if (!user.IsLogin)
                throw new BiliApiException("请先登录 B 站账号。");

            var room = await client.GetInfoByMidAsync(user.Mid, cancellationToken);
            if (room.Roomid <= 0)
                throw new BiliApiException("当前 B 站账号没有直播间。");

            return await client.GetInfoAsync(room.Roomid, cancellationToken);
        }

        /// <summary>
        /// 获取房间页初始化信息。
        /// </summary>
        /// <param name="roomId">直播间号，短号亦可。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveRoomInitData> GetInitInfoAsync(long roomId, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/room/v1/Room/room_init".WithQuery(("id", roomId)),
                BiliJsonSerializerContext.Default.LiveRoomInitData,
                cancellationToken);

        /// <summary>
        /// 获取直播间基本信息，支持批量查询。
        /// </summary>
        /// <param name="roomIds">直播间短 ID。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveRoomBaseInfoList> GetBaseInfoAsync(IReadOnlyCollection<long> roomIds, CancellationToken cancellationToken = default)
        {
            string url = $"{BiliApiHosts.Live}/xlive/web-room/v1/index/getRoomBaseInfo?req_biz=web_room_componet";
            foreach (long roomId in roomIds)
                url = url.WithQuery(("room_ids", roomId));

            return client.GetAsync(url, BiliJsonSerializerContext.Default.LiveRoomBaseInfoList, cancellationToken);
        }

        /// <summary>
        /// 批量查询直播间状态，键为主播 mid。
        /// </summary>
        /// <param name="uids">主播 mid。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<IReadOnlyDictionary<string, LiveRoomStatusInfo>> GetStatusInfoAsync(IReadOnlyCollection<long> uids, CancellationToken cancellationToken = default)
        {
            string url = $"{BiliApiHosts.Live}/room/v1/Room/get_status_info_by_uids";
            foreach (long uid in uids)
                url = url.WithQuery(("uids[]", uid));

            return client.GetAsync(url, BiliJsonSerializerContext.Default.IReadOnlyDictionaryStringLiveRoomStatusInfo, cancellationToken);
        }

        /// <summary>
        /// 获取主播信息。
        /// </summary>
        /// <param name="uid">目标用户 mid。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveAnchorInfo> GetAnchorInfoAsync(long uid, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/live_user/v1/Master/info".WithQuery(("uid", uid)),
                BiliJsonSerializerContext.Default.LiveAnchorInfo,
                cancellationToken);

        /// <summary>
        /// 获取直播间内的主播信息。
        /// </summary>
        /// <param name="roomId">直播间号，短号亦可。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveRoomAnchorInfo> GetRoomAnchorInfoAsync(long roomId, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/live_user/v1/UserInfo/get_anchor_in_room".WithQuery(("roomid", roomId)),
                BiliJsonSerializerContext.Default.LiveRoomAnchorInfo,
                cancellationToken);

        /// <summary>
        /// 获取直播流信息。
        /// </summary>
        /// <param name="roomId">直播间号。</param>
        /// <param name="protocols">直播协议，<see langword="null"/> 时为 HTTP 与 HLS。</param>
        /// <param name="formats">直播格式，<see langword="null"/> 时为 FLV、TS 与 FMP4。</param>
        /// <param name="codecs">编码格式，<see langword="null"/> 时为 AVC 与 HEVC。</param>
        /// <param name="quality">期望画质。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveRoomPlayInfo> GetPlayInfoAsync(
            long roomId,
            IReadOnlyCollection<LiveStreamProtocol>? protocols = null,
            IReadOnlyCollection<LiveStreamFormat>? formats = null,
            IReadOnlyCollection<LiveStreamCodec>? codecs = null,
            LiveQuality quality = LiveQuality.Original,
            CancellationToken cancellationToken = default)
        {
            protocols ??= [LiveStreamProtocol.HttpStream, LiveStreamProtocol.HttpHls];
            formats ??= [LiveStreamFormat.Flv, LiveStreamFormat.Ts, LiveStreamFormat.Fmp4];
            codecs ??= [LiveStreamCodec.Avc, LiveStreamCodec.Hevc];

            string url = $"{BiliApiHosts.Live}/xlive/web-room/v2/index/getRoomPlayInfo".WithQuery(
                ("room_id", roomId),
                ("protocol", string.Join(',', protocols.Select(i => (int)i))),
                ("format", string.Join(',', formats.Select(i => (int)i))),
                ("codec", string.Join(',', codecs.Select(i => (int)i))),
                ("qn", (int)quality),
                ("platform", "web"),
                ("ptype", 8),
                ("dolby", 5),
                ("panorama", 1));

            return client.GetAsync(url, BiliJsonSerializerContext.Default.LiveRoomPlayInfo, cancellationToken);
        }

        /// <summary>
        /// 获取直播流信息，支持仅音频模式。
        /// </summary>
        /// <param name="roomId">直播间号。</param>
        /// <param name="onlyAudio">是否仅获取音频流。</param>
        /// <param name="quality">期望画质。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveRoomPlayInfo> GetAudioStreamInfoAsync(
            long roomId,
            bool onlyAudio = true,
            LiveQuality quality = LiveQuality.Original,
            CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/xlive/web-room/v2/index/getRoomPlayInfo".WithQuery(
                    ("room_id", roomId),
                    ("protocol", "0,1"),
                    ("format", "0,1,2"),
                    ("codec", "0,1"),
                    ("qn", (int)quality),
                    ("platform", "web"),
                    ("ptype", 8),
                    ("only_audio", onlyAudio ? 1 : 0)),
                BiliJsonSerializerContext.Default.LiveRoomPlayInfo,
                cancellationToken);

        /// <summary>
        /// 按真实直播间号获取直播流地址（旧版）。
        /// </summary>
        /// <param name="roomId">直播间真实 id（非短号）。</param>
        /// <param name="platform"><c>h5</c> 为 HLS，<c>web</c> 为 HTTP-FLV。</param>
        /// <param name="quality">画质。</param>
        /// <param name="cancellationToken">取消标记。</param>
        public Task<LiveStreamUrlData> GetPlayUrlAsync(
            long roomId,
            string platform = "web",
            int? quality = null,
            CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Live}/room/v1/Room/playUrl".WithQuery(
                    ("cid", roomId),
                    ("platform", platform),
                    ("qn", quality)),
                BiliJsonSerializerContext.Default.LiveStreamUrlData,
                cancellationToken);
    }
}
