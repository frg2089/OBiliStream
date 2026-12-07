namespace OBiliStream.BiliApi;

/// <summary>
/// 哔哩哔哩 API 调用过程中出现的异常。
/// </summary>
public class BiliApiException(string message, Exception? innerException = null) : Exception(message, innerException);
