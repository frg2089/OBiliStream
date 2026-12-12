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

        using var settings = Data.Create();
        settings.SetString("server", server);
        settings.SetString("key", key);

        using Service service = new("rtmp_custom", "bililive", settings, Data.Null, true);

        service.Update(settings);
        ObsFrontend.StreamingService = service;
        ObsFrontend.SaveStreamingService();
        ObsFrontend.StreamingStart();
    }

    public static void Stop()
    {
        if (!ObsFrontend.StreamingActive)
            return;

        ObsFrontend.StreamingStop();
    }
}
