namespace OBiliStream.BiliApi.Models;

/// <summary>
/// 用于 <c>multipart/form-data</c> 上传的文件内容。
/// </summary>
public sealed class FileContent
{
    public required string FileName { get; init; }

    public required Func<Stream> ContentFactory { get; init; }

    public string? MediaType { get; init; }

    /// <summary>
    /// 创建以字节数组为内容的上传项。
    /// </summary>
    public static FileContent FromBytes(string fileName, byte[] data, string? mediaType = null)
        => new()
        {
            FileName = fileName,
            ContentFactory = () => new MemoryStream(data),
            MediaType = mediaType,
        };

    /// <summary>
    /// 创建以本地文件为内容的上传项。
    /// </summary>
    public static FileContent FromFile(string path)
        => new()
        {
            FileName = Path.GetFileName(path),
            ContentFactory = () => File.OpenRead(path),
        };

    /// <summary>
    /// 创建以流为内容的上传项。
    /// </summary>
    public static FileContent FromStream(string fileName, Stream stream, string? mediaType = null)
        => new()
        {
            FileName = fileName,
            ContentFactory = () => stream,
            MediaType = mediaType,
        };

    public HttpContent GetContent()
        => new StreamContent(ContentFactory());
}
