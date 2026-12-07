using System.Text.Json;

namespace OBiliStream.BiliApi;

/// <summary>
/// 接口返回了非 0 的业务错误码。
/// </summary>
/// <remarks>
/// 接口以 HTTP 200 与响应体 <c>code</c> 字段表达业务错误，<c>code</c> 为 0 表示成功。
/// </remarks>
public sealed class BiliApiResultException(int code, JsonElement response, string? message = null, Exception? innerException = null)
    : BiliApiException(
        string.IsNullOrWhiteSpace(message)
                ? $"接口返回了错误码 {code}。"
                : $"接口返回了错误码 {code}：{message}",
        innerException)
{


    /// <summary>
    /// 响应体中的 <c>code</c> 字段。
    /// </summary>
    public int Code { get; } = code;

    /// <summary>
    /// 响应体中的 <c>message</c> 字段（缺失时取 <c>msg</c>）。
    /// </summary>
    public string? ResponseMessage { get; } = message;

    /// <summary>
    /// 原始响应体。
    /// </summary>
    public JsonElement Response { get; } = response;

    /// <summary>
    /// 响应体中的 <c>data</c> 字段，不存在时为 <see cref="JsonValueKind.Undefined"/>。
    /// </summary>
    public JsonElement ResponseData => Response.ValueKind is JsonValueKind.Object && Response.TryGetProperty("data", out var data)
        ? data
        : default;

    /// <summary>
    /// 错误码是否表示账号未登录。
    /// </summary>
    public bool IsNotLoggedIn => Code is -101;

    /// <summary>
    /// 错误码是否表示 CSRF 校验失败。
    /// </summary>
    public bool IsCsrfFailed => Code is -111 or 3;

    /// <summary>
    /// 错误码是否表示风控校验失败。
    /// </summary>
    public bool IsRiskControl => Code is -352 or -403;
}
