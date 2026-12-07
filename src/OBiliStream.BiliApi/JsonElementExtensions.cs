using System.Text.Json;

namespace OBiliStream.BiliApi;

/// <summary>
/// <see cref="JsonElement"/> 访问扩展。
/// </summary>
public static class JsonElementExtensions
{
    extension(JsonElement element)
    {
        /// <summary>
        /// 读取对象属性。属性不存在或当前元素不是对象时返回 <see cref="JsonValueKind.Undefined"/>。
        /// </summary>
        /// <param name="propertyName">属性名。</param>
        public JsonElement this[string propertyName]
            => element.ValueKind is JsonValueKind.Object && element.TryGetProperty(propertyName, out var value)
                ? value
                : default;
    }
}
