using OBSharp.Interop.OBS;
using OBSharp.Interop.OBS.Frontend;

namespace OBiliStream;

internal static class ObsStreaming
{
    public static void Start(string server, string key)
    {
        ArgumentException.ThrowIfNullOrEmpty(server);
        ArgumentException.ThrowIfNullOrEmpty(key);

        if (ObsFrontend.StreamingActive)
            throw new InvalidOperationException("OBS 当前已经在推流。");

        using Data settings = Data.Create();
        settings.SetString("server", server);
        settings.SetString("key", key);

        var service = ObsFrontend.StreamingService;
        if (service.IsInvalid)
            throw new InvalidOperationException("OBS 当前没有可用的推流服务。");

        service.Update(settings);
        ObsFrontend.StreamingService = service;
        ObsFrontend.StreamingStart();
    }

    public static void Stop()
    {
        if (ObsFrontend.StreamingActive)
            ObsFrontend.StreamingStop();

    }
}
