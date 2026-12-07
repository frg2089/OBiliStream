namespace OBiliStream.BiliApi.Models;

/// <summary>
/// 直播间开播状态。
/// </summary>
public enum LiveStatus
{
    /// <summary>未开播。</summary>
    NotLive = 0,

    /// <summary>直播中。</summary>
    Living = 1,

    /// <summary>轮播中。</summary>
    Rounding = 2,
}

/// <summary>
/// 大航海等级。
/// </summary>
public enum GuardLevel
{
    /// <summary>未上舰。</summary>
    None = 0,

    /// <summary>总督。</summary>
    Governor = 1,

    /// <summary>提督。</summary>
    Admiral = 2,

    /// <summary>舰长。</summary>
    Captain = 3,
}

/// <summary>
/// 直播画质代码（<c>qn</c>）。
/// </summary>
public enum LiveQuality
{
    /// <summary>流畅。</summary>
    Smooth = 80,

    /// <summary>高清。</summary>
    High = 150,

    /// <summary>超清。</summary>
    UltraHigh = 250,

    /// <summary>蓝光。</summary>
    BluRay = 400,

    /// <summary>原画。</summary>
    Original = 10000,

    /// <summary>2K。</summary>
    TwoK = 15000,

    /// <summary>4K。</summary>
    FourK = 20000,

    /// <summary>杜比。</summary>
    Dolby = 30000,
}

/// <summary>
/// 直播流协议。
/// </summary>
public enum LiveStreamProtocol
{
    /// <summary>HTTP-FLV / HTTP 分片。</summary>
    HttpStream = 0,

    /// <summary>HTTP-HLS。</summary>
    HttpHls = 1,
}

/// <summary>
/// 直播流格式。
/// </summary>
public enum LiveStreamFormat
{
    /// <summary>FLV。</summary>
    Flv = 0,

    /// <summary>TS。</summary>
    Ts = 1,

    /// <summary>FMP4。</summary>
    Fmp4 = 2,
}

/// <summary>
/// 直播流编码。
/// </summary>
public enum LiveStreamCodec
{
    /// <summary>AVC / H.264。</summary>
    Avc = 0,

    /// <summary>HEVC / H.265。</summary>
    Hevc = 1,
}

/// <summary>
/// 评论排序方式。
/// </summary>
public enum CommentSort
{
    /// <summary>按时间。</summary>
    Time = 0,

    /// <summary>按点赞数。</summary>
    Likes = 1,

    /// <summary>按回复数。</summary>
    Replies = 2,
}
