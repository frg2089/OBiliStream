using System.Text;

namespace OBiliStream.BiliApi;

/// <summary>
/// 请求构建扩展。
/// </summary>
public static class RequestExtensions
{
    extension(string url)
    {
        /// <summary>
        /// 追加查询参数，键与值均做百分号编码，<see langword="null"/> 值被跳过。
        /// </summary>
        /// <param name="parameters">查询参数。</param>
        public string WithQuery(params ReadOnlySpan<(string Key, object? Value)> parameters)
        {
            bool hasQuery = url.Contains('?', StringComparison.Ordinal);
            StringBuilder builder = new(url);

            foreach (var (key, value) in parameters)
            {
                if (value is null)
                    continue;

                builder.Append(hasQuery ? '&' : '?');
                hasQuery = true;
                builder.Append(Uri.EscapeDataString(key));
                builder.Append('=');
                builder.Append(Uri.EscapeDataString(value switch
                {
                    bool flag => flag ? "true" : "false",
                    IFormattable formattable => formattable.ToString(null, System.Globalization.CultureInfo.InvariantCulture),
                    _ => value.ToString() ?? string.Empty,
                }));
            }

            return builder.ToString();
        }

        /// <summary>
        /// 解析查询字符串。
        /// </summary>
        public Dictionary<string, string> ParseQueryString()
        {
            Dictionary<string, string> result = [];
            if (string.IsNullOrEmpty(url))
                return result;

            foreach (string part in url.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
            {
                int index = part.IndexOf('=');
                string key = index < 0 ? part : part[..index];
                string value = index < 0 ? string.Empty : part[(index + 1)..];
                result[Uri.UnescapeDataString(key)] = Uri.UnescapeDataString(value);
            }

            return result;
        }

        /// <summary>
        /// 将键值对拼接为查询字符串，键与值均做百分号编码。
        /// </summary>
        /// <param name="parameters">查询参数。</param>
        public static string ToQueryString(IEnumerable<KeyValuePair<string, string>> parameters)
        {
            StringBuilder builder = new();
            bool first = true;
            foreach (var parameter in parameters)
            {
                if (!first)
                    builder.Append('&');
                first = false;

                builder.Append(Uri.EscapeDataString(parameter.Key));
                builder.Append('=');
                builder.Append(Uri.EscapeDataString(parameter.Value));
            }
            return builder.ToString();
        }
    }

    extension(IEnumerable<KeyValuePair<string, object?>> formData)
    {
        /// <summary>
        /// 转换为 <see cref="FormUrlEncodedContent"/> 所需的键值对。
        /// </summary>
        public List<KeyValuePair<string, string>> ToFormValues()
            => [.. formData.Select(i => KeyValuePair.Create(i.Key, i.Value?.ToString() ?? string.Empty))];
    }

    extension(IEnumerable<(string Key, object? Value)> parameters)
    {
        /// <summary>
        /// 生成 <c>application/x-www-form-urlencoded</c> 表单字段，<see langword="null"/> 值被跳过。
        /// </summary>
        public List<KeyValuePair<string, object?>> ToForm()
        {
            List<KeyValuePair<string, object?>> form = [];
            foreach (var (key, value) in parameters)
            {
                if (value is not null)
                    form.Add(KeyValuePair.Create<string, object?>(key, value));
            }
            return form;
        }

        /// <summary>
        /// 生成表单字段，并追加 CSRF Token（<c>csrf</c> 与 <c>csrf_token</c>）。
        /// </summary>
        /// <param name="csrf">CSRF Token。</param>
        public List<KeyValuePair<string, object?>> ToFormWithCsrf(string csrf)
        {
            var form = parameters.ToForm();
            form.Add(KeyValuePair.Create<string, object?>("csrf", csrf));
            form.Add(KeyValuePair.Create<string, object?>("csrf_token", csrf));
            return form;
        }
    }

    extension(HttpRequestMessage request)
    {
        /// <summary>
        /// 克隆请求并替换请求地址，请求内容转移至克隆实例。
        /// </summary>
        /// <param name="uri">新的请求地址。</param>
        public HttpRequestMessage CloneWithUri(Uri uri)
        {
            HttpRequestMessage clone = new(request.Method, uri)
            {
                Content = request.Content,
                Version = request.Version,
            };
            foreach (var header in request.Headers)
                clone.Headers.TryAddWithoutValidation(header.Key, header.Value);

            request.Content = null;
            return clone;
        }
    }
}
