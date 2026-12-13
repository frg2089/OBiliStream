using Microsoft.Extensions.Logging;

using OBSharp.Interop.OBS;
using OBSharp.Interop.OBS.Frontend;

namespace OBiliStream;

public interface IObsStreamingService
{
    void Start(string server, string key);
    void Stop();
}

public sealed partial class ObsStreamingService(ILogger<ObsStreamingService> logger) : IObsStreamingService
{
    public void Start(string server, string key)
    {
        ArgumentException.ThrowIfNullOrEmpty(server);
        ArgumentException.ThrowIfNullOrEmpty(key);

        if (ObsFrontend.StreamingActive)
            throw new InvalidOperationException("OBS 当前已经在推流。");

        LogStartingStreaming(server);
        using var settings = Data.Create();
        settings.SetString("server", server);
        settings.SetString("key", key);

        using Service service = new("rtmp_custom", "bililive", settings, Data.Null, true);

        service.Update(settings);
        ObsFrontend.StreamingService = service;
        ObsFrontend.SaveStreamingService();
        ObsFrontend.StreamingStart();
        LogStreamingStarted();
    }

    public void Stop()
    {
        if (!ObsFrontend.StreamingActive)
        {
            LogStreamingNotActive();
            return;
        }

        LogStoppingStreaming();
        ObsFrontend.StreamingStop();
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "正在配置 OBS 推流并开始推流（服务器：{Server}）")]
    private partial void LogStartingStreaming(string server);

    [LoggerMessage(Level = LogLevel.Information, Message = "已触发 OBS 开始推流")]
    private partial void LogStreamingStarted();

    [LoggerMessage(Level = LogLevel.Information, Message = "正在停止 OBS 推流")]
    private partial void LogStoppingStreaming();

    [LoggerMessage(Level = LogLevel.Debug, Message = "OBS 当前未在推流，跳过停止操作")]
    private partial void LogStreamingNotActive();
}
