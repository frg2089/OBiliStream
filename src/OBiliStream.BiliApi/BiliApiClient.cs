using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace OBiliStream.BiliApi;

/// <summary>
/// 哔哩哔哩 Web API 客户端。
/// </summary>
/// <remarks>
/// <see cref="HttpClient"/> 由构造函数注入，连接池、默认请求头与请求处理器由注册扩展配置。
/// 配置从 <see cref="IOptions{TOptions}"/> 读取。
/// </remarks>
public sealed partial class BiliApiClient(HttpClient client, BiliCookieHolder cookieHolder, IOptions<BiliApiClientOptions> options, ILogger<BiliApiClient> logger)
{
    private const string NavUrl = "https://api.bilibili.com/x/web-interface/nav";

    /// <summary>
    /// WBI 重排映射表。
    /// </summary>
    private static readonly int[] MixinKeyEncTable =
    [
        46, 47, 18, 2, 53, 8, 23, 32, 15, 50, 10, 31, 58, 3, 45, 35, 27, 43, 5, 49, 33, 9, 42, 19, 29, 28, 14, 39,
        12, 38, 41, 13, 37, 48, 7, 16, 24, 55, 40, 61, 26, 17, 0, 1, 60, 51, 30, 4, 22, 25, 54, 21, 56, 59, 6, 63,
        57, 62, 11, 36, 20, 34, 44, 52
    ];

    private readonly Lock _wbiKeysGate = new();
    private (string ImgKey, string SubKey)? _wbiKeys;
    private DateOnly _wbiKeysDate;

    public HttpClient Client => client;

    /// <summary>
    /// 与主处理器共用的 Cookie 容器。
    /// </summary>
    public CookieContainer CookieContainer => cookieHolder.Container;

    /// <summary>
    /// CSRF Token（Cookie <c>bili_jct</c>）。
    /// </summary>
    /// <exception cref="BiliApiException">Cookie 中不存在 <c>bili_jct</c>。</exception>
    public string CSRF => CookieContainer.RequireCookie("bili_jct");

    /// <summary>
    /// 设备标识（Cookie <c>buvid3</c>）。
    /// </summary>
    /// <exception cref="BiliApiException">Cookie 中不存在 <c>buvid3</c>。</exception>
    public string Buvid3 => CookieContainer.RequireCookie("buvid3");

    /// <summary>
    /// 发送请求并反序列化响应体的 <c>data</c> 字段。
    /// </summary>
    /// <param name="request">请求。</param>
    /// <param name="resultTypeInfo">结果类型的序列化元数据。</param>
    /// <param name="cancellationToken">取消标记。</param>
    /// <exception cref="BiliApiException">响应格式错误或数据无法解析。</exception>
    /// <exception cref="BiliApiResultException">接口返回非 0 错误码。</exception>
    public async Task<TResult> SendAsync<TResult>(
        HttpRequestMessage request,
        JsonTypeInfo<TResult> resultTypeInfo,
        CancellationToken cancellationToken = default)
    {
        var uri = request.RequestUri;
        var requestToSend = IsWbiSigningRequired(uri)
            ? await WithWbiSigningAsync(request, cancellationToken)
            : request;

        string requestId = Guid.CreateVersion7().ToString();
        LogRequest(requestId, request.Method.Method, uri);

        string cookiesBefore = DescribeCookies();

        JsonElement json;
        try
        {
            using var response = await client.SendAsync(requestToSend, cancellationToken);

            EnsureSuccessStatusCode(response);

            json = await ReadJsonAsync(response, cancellationToken);

            PersistCookiesIfChanged(cookiesBefore);

            LogResponseDetail(requestId, json);
        }
        finally
        {
            if (!ReferenceEquals(requestToSend, request))
                requestToSend.Dispose();
        }

        var result = json.Deserialize(BiliJsonSerializerContext.Default.BiliApiResultJsonElement)
            ?? throw new BiliApiException($"无法解析响应体：{json}");

        if (result.Code is not 0)
            throw new BiliApiResultException(result.Code, json, result.Message ?? result.Msg);

        if (result.Data.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null)
            throw new BiliApiException($"响应中不存在 data 字段：{json}");

        return result.Data.Deserialize(resultTypeInfo)
            ?? throw new BiliApiException($"data 字段无法反序列化为 {typeof(TResult)}：{result.Data}");
    }

    /// <summary>
    /// 发送 GET 请求。
    /// </summary>
    /// <param name="url">请求地址。</param>
    /// <param name="resultTypeInfo">结果类型的序列化元数据。</param>
    /// <param name="cancellationToken">取消标记。</param>
    public Task<TResult> GetAsync<TResult>(string url, JsonTypeInfo<TResult> resultTypeInfo, CancellationToken cancellationToken = default)
        => SendAsync(new(HttpMethod.Get, url), resultTypeInfo, cancellationToken);

    /// <summary>
    /// 发送正文为 <c>application/json</c> 的 POST 请求。
    /// </summary>
    /// <param name="url">请求地址。</param>
    /// <param name="body">请求正文。</param>
    /// <param name="requestTypeInfo">请求正文类型的序列化元数据。</param>
    /// <param name="resultTypeInfo">结果类型的序列化元数据。</param>
    /// <param name="cancellationToken">取消标记。</param>
    public Task<TResult> PostJsonAsync<TRequest, TResult>(
        string url,
        TRequest body,
        JsonTypeInfo<TRequest> requestTypeInfo,
        JsonTypeInfo<TResult> resultTypeInfo,
        CancellationToken cancellationToken = default)
        => SendAsync(
            new(HttpMethod.Post, url)
            {
                Content = JsonContent.Create(body, requestTypeInfo),
            },
            resultTypeInfo,
            cancellationToken);

    /// <summary>
    /// 发送正文为 <c>application/x-www-form-urlencoded</c> 的 POST 请求。
    /// </summary>
    /// <param name="url">请求地址。</param>
    /// <param name="formData">表单字段。</param>
    /// <param name="resultTypeInfo">结果类型的序列化元数据。</param>
    /// <param name="cancellationToken">取消标记。</param>
    public Task<TResult> PostFormAsync<TResult>(
        string url,
        IEnumerable<KeyValuePair<string, object?>> formData,
        JsonTypeInfo<TResult> resultTypeInfo,
        CancellationToken cancellationToken = default)
        => SendAsync(
            new(HttpMethod.Post, url)
            {
                Content = new FormUrlEncodedContent(formData.ToFormValues()),
            },
            resultTypeInfo,
            cancellationToken);

    /// <summary>
    /// Cookie 容器变化时将其序列化到 <see cref="BiliApiClientOptions.CookieFile"/>。
    /// </summary>
    /// <param name="cookiesBefore">请求发出前的 Cookie 描述。</param>
    /// <remarks>
    /// 主处理器会消费并移除响应中的 <c>Set-Cookie</c>，因此以容器快照比对判定变化。写入失败仅记录日志。
    /// </remarks>
    private void PersistCookiesIfChanged(string cookiesBefore)
    {
        if (options.Value.CookieFile is not { Length: > 0 } path)
            return;

        if (cookiesBefore == DescribeCookies())
            return;

        try
        {
            CookieContainer.SaveToFile(path);
            LogCookiesPersisted(path);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            LogCookiePersistFailed(path, exception);
        }
    }

    /// <summary>
    /// 生成用于比较 Cookie 容器是否变化的描述。
    /// </summary>
    private string DescribeCookies()
        => string.Join(
            '\n',
            CookieContainer.GetAllCookies()
                .Cast<Cookie>()
                .OrderBy(i => i.Domain, StringComparer.Ordinal)
                .ThenBy(i => i.Path, StringComparer.Ordinal)
                .ThenBy(i => i.Name, StringComparer.Ordinal)
                .Select(i => $"{i.Domain}|{i.Path}|{i.Name}|{i.Value}|{i.Expires:O}"));

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        string? mediaType = response.Content.Headers.ContentType?.MediaType;
        if (mediaType != "application/json")
            throw new BiliApiException($"响应数据不是 application/json 格式（实际为 {mediaType ?? "null"}）。", new FormatException(mediaType));

        var json = await response.Content.ReadFromJsonAsync(BiliJsonSerializerContext.Default.JsonElement, cancellationToken);
        return json.ValueKind is JsonValueKind.Undefined ? throw new BiliApiException("响应正文为空。") : json;
    }

    private static void EnsureSuccessStatusCode(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
            return;

        throw new BiliApiException(
            $"响应状态码为 {response.StatusCode}。",
            new HttpRequestException($"HTTP {response.StatusCode}", null, response.StatusCode));
    }

    #region WBI 签名

    /// <summary>
    /// 判断请求是否需要 WBI 签名。
    /// </summary>
    /// <param name="uri">请求地址。</param>
    /// <remarks>
    /// <c>api.bilibili.com</c> 下 <c>/x/</c> 前缀的接口启用 WBI 风控；凭证、设备标识与内部网关接口除外。
    /// </remarks>
    public static bool IsWbiSigningRequired(Uri? uri)
        => uri is not null
            && uri.Host is "api.bilibili.com"
            && uri.AbsolutePath is ['/', 'x', .. var rest]
            && !rest.StartsWith("passport-login", StringComparison.OrdinalIgnoreCase)
            && !rest.StartsWith("frontend", StringComparison.OrdinalIgnoreCase)
            && !rest.StartsWith("internal", StringComparison.OrdinalIgnoreCase);

    private async Task<HttpRequestMessage> WithWbiSigningAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var query = request.RequestUri?.Query.ParseQueryString() ?? [];
        var signed = await SignWithWbiAsync(query, cancellationToken);

        UriBuilder builder = new(request.RequestUri!)
        {
            Query = string.ToQueryString(signed)
        };
        return request.CloneWithUri(builder.Uri);
    }

    /// <summary>
    /// 按 WBI 规则对参数签名。
    /// </summary>
    /// <param name="parameters">原始请求参数。</param>
    /// <param name="cancellationToken">取消标记。</param>
    /// <returns>附加了 <c>wts</c> 与 <c>w_rid</c> 的参数。</returns>
    /// <exception cref="BiliApiException">无法获取实时口令。</exception>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Security", "CA5351:不要使用损坏的加密算法", Justification = "WBI 规范要求使用 MD5。")]
    public async Task<Dictionary<string, string>> SignWithWbiAsync(Dictionary<string, string> parameters, CancellationToken cancellationToken = default)
    {
        var (imgKey, subKey) = await GetWbiKeysAsync(cancellationToken);
        Dictionary<string, string> result = new(parameters, StringComparer.Ordinal)
        {
            ["wts"] = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture)
        };

        List<KeyValuePair<string, string>> ordered = [.. result
            .Select(i => KeyValuePair.Create(i.Key, new string([.. i.Value.Where(c => !"!'()*".Contains(c))])))
            .OrderBy(i => i.Key, StringComparer.Ordinal)];
        byte[] hash = MD5.HashData(Encoding.UTF8.GetBytes(string.ToQueryString(ordered) + GetMixinKey(imgKey, subKey)));
        result["w_rid"] = Convert.ToHexStringLower(hash);

        return result;
    }

    /// <summary>
    /// 由实时口令计算 <c>mixin_key</c>。
    /// </summary>
    private static string GetMixinKey(string imgKey, string subKey)
    {
        string raw = imgKey + subKey;
        StringBuilder builder = new(32);
        foreach (int index in MixinKeyEncTable.Take(32))
            builder.Append(raw[index]);
        return builder.ToString();
    }

    /// <summary>
    /// 获取 WBI 实时口令，口令每日更替，当日复用缓存。
    /// </summary>
    /// <param name="cancellationToken">取消标记。</param>
    /// <exception cref="BiliApiException">无法获取实时口令。</exception>
    public async Task<(string ImgKey, string SubKey)> GetWbiKeysAsync(CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        lock (_wbiKeysGate)
        {
            if (_wbiKeys is { } cached && _wbiKeysDate == today)
                return cached;
        }

        using var response = await client.SendAsync(new(HttpMethod.Get, NavUrl), cancellationToken);
        EnsureSuccessStatusCode(response);
        var json = await ReadJsonAsync(response, cancellationToken);

        var wbiImg = json["data"]["wbi_img"];
        if (wbiImg.ValueKind is not JsonValueKind.Object)
            throw new BiliApiException($"无法从 nav 接口获取 WBI 实时口令：{json}");

        var keys = (
            Path.GetFileNameWithoutExtension(wbiImg["img_url"].GetString() ?? string.Empty),
            Path.GetFileNameWithoutExtension(wbiImg["sub_url"].GetString() ?? string.Empty));

        lock (_wbiKeysGate)
        {
            _wbiKeys = keys;
            _wbiKeysDate = today;
        }

        return keys;
    }

    #endregion

    [LoggerMessage(LogLevel.Debug, "Cookie 已序列化到 {path}")]
    private partial void LogCookiesPersisted(string path);

    [LoggerMessage(LogLevel.Warning, "Cookie 写入 {path} 失败")]
    private partial void LogCookiePersistFailed(string path, Exception exception);

    [LoggerMessage(LogLevel.Information, "[{id}] 请求: {method} {url}")]
    private partial void LogRequest(string id, string method, Uri? url);

    [LoggerMessage(
        LogLevel.Debug,
        """
        [{id}] 响应主体

        {json}
        """)]
    private partial void LogResponseDetail(string id, JsonElement json);
}
