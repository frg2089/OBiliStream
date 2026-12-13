using OBSharp.Interop.OBS.Frontend;
using OBSharp.Interop.Qt;

namespace OBiliStream.UI;

public sealed class LiveDock(LiveView liveView) : IDisposable
{
    private const string DockId = "OBiliStream.Live";

    private bool _registered;
    private bool _disposed;

    public void Register()
    {
        if (_registered)
            return;

        liveView.Initialize(QWidget.Null);
        ObsFrontend.AddDockById(DockId, "哔哩哔哩直播", liveView.Widget!.DangerousGetHandle());
        _registered = true;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        if (_registered)
        {
            ObsFrontend.RemoveDock(DockId);
            _registered = false;
        }

        GC.SuppressFinalize(this);
    }
}
