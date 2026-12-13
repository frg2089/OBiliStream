using OBSharp.Interop.OBS;
using OBSharp.Interop.OBS.Frontend;

namespace OBiliStream;

public interface IObsStreamingService
{
    void Start(string server, string key);
    void Stop();
}

public sealed class ObsStreamingService : IObsStreamingService
{
    public void Start(string server, string key)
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

    public void Stop()
    {
        if (!ObsFrontend.StreamingActive)
            return;

        ObsFrontend.StreamingStop();
    }
}
