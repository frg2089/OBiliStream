using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

using OBiliStream.BiliApi.Models;

namespace OBiliStream.BiliApi;

/// <summary>
/// 源生成的 JSON 序列化上下文。
/// </summary>
/// <remarks>
/// 接口字段以下划线命名为主，且同一字段可能为数字或数字字符串，故开启忽略大小写与字符串数值读取。
/// </remarks>
[JsonSourceGenerationOptions(
    WriteIndented = false,
    PropertyNameCaseInsensitive = true,
    PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower,
    NumberHandling = JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.AllowNamedFloatingPointLiterals)]
[JsonSerializable(typeof(BiliApiResult<JsonElement>))]
[JsonSerializable(typeof(JsonElement))]
[JsonSerializable(typeof(CookieCollection))]
[JsonSerializable(typeof(string))]
[JsonSerializable(typeof(IReadOnlyDictionary<string, object?>))]
[JsonSerializable(typeof(IReadOnlyDictionary<string, JsonElement>))]
[JsonSerializable(typeof(Dictionary<string, JsonElement>))]
[JsonSerializable(typeof(IReadOnlyList<string>))]
[JsonSerializable(typeof(IReadOnlyList<LiveAreaCategory>))]
[JsonSerializable(typeof(IReadOnlyDictionary<string, LiveRoomStatusInfo>))]
[JsonSerializable(typeof(LiveRoomInfoData))]
[JsonSerializable(typeof(LiveRoomInfoDataFromMid))]
[JsonSerializable(typeof(LiveRoomInitData))]
[JsonSerializable(typeof(LiveRoomBaseInfoList))]
[JsonSerializable(typeof(LiveAnchorInfo))]
[JsonSerializable(typeof(LiveRoomAnchorInfo))]
[JsonSerializable(typeof(LiveRoomPlayInfo))]
[JsonSerializable(typeof(LiveStreamUrlData))]
[JsonSerializable(typeof(LiveRoomUpdateData))]
[JsonSerializable(typeof(LiveCreateRoomData))]
[JsonSerializable(typeof(LiveStartLiveData))]
[JsonSerializable(typeof(LiveStopLiveData))]
[JsonSerializable(typeof(HomePageLiveVersion))]
[JsonSerializable(typeof(LiveDanmakuConfig))]
[JsonSerializable(typeof(LiveDanmakuHistory))]
[JsonSerializable(typeof(LiveDanmakuConfigResult))]
[JsonSerializable(typeof(LiveSendDanmakuResult))]
[JsonSerializable(typeof(LiveRoomGiftList))]
[JsonSerializable(typeof(LiveBlindGiftInfo))]
[JsonSerializable(typeof(LiveGuardTopList))]
[JsonSerializable(typeof(LiveFansMembersRank))]
[JsonSerializable(typeof(LiveOnlineGoldRank))]
[JsonSerializable(typeof(IReadOnlyList<LiveGiftType>))]
[JsonSerializable(typeof(LiveEmoticonPackages))]
[JsonSerializable(typeof(LiveVotePanel))]
[JsonSerializable(typeof(LiveVoteHistory))]
[JsonSerializable(typeof(LiveCreateVoteResult))]
[JsonSerializable(typeof(LiveLotteryInfo))]
[JsonSerializable(typeof(LiveFollowingList))]
[JsonSerializable(typeof(LiveFollowWebList))]
[JsonSerializable(typeof(LiveRecommendList))]
[JsonSerializable(typeof(LiveHeartbeatResult))]
[JsonSerializable(typeof(LiveSessionData))]
[JsonSerializable(typeof(LiveOverviewData))]
[JsonSerializable(typeof(LiveGiftStream))]
[JsonSerializable(typeof(LiveSignInfo))]
[JsonSerializable(typeof(LiveLastMonthSignInfo))]
[JsonSerializable(typeof(LiveMyMedals))]
[JsonSerializable(typeof(LiveUserCard))]
[JsonSerializable(typeof(LiveSilentUserList))]
[JsonSerializable(typeof(LiveReplayList))]
[JsonSerializable(typeof(VideoInfoData))]
[JsonSerializable(typeof(IReadOnlyList<VideoInfoData>))]
[JsonSerializable(typeof(IReadOnlyList<VideoPageListItem>))]
[JsonSerializable(typeof(UserSpaceInfo))]
[JsonSerializable(typeof(UserCardData))]
[JsonSerializable(typeof(UserRelationStat))]
[JsonSerializable(typeof(NavigationUserInfo))]
[JsonSerializable(typeof(NavigationStat))]
[JsonSerializable(typeof(BiliPassportQRCodeData))]
[JsonSerializable(typeof(BiliQRCodeLoginStatusData))]
[JsonSerializable(typeof(LiveUserTaskProgress))]
[JsonSerializable(typeof(LiveUserTaskReceiveRewardsResult))]
[JsonSerializable(typeof(ServerTimestampData))]
public partial class BiliJsonSerializerContext : JsonSerializerContext;
