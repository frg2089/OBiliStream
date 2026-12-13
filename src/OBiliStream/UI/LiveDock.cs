using Microsoft.Extensions.Logging;

using OBSharp.Interop.OBS.Frontend;
using OBSharp.Interop.Qt;

namespace OBiliStream.UI;

public sealed partial class LiveDock(LiveView liveView, ILogger<LiveDock> logger) : IDisposable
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
        LogDockRegistered(DockId);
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
            LogDockRemoved(DockId);
        }

        GC.SuppressFinalize(this);
    }

    [LoggerMessage(Level = LogLevel.Debug, Message = "已注册直播控制 Dock（ID：{DockId}）")]
    private partial void LogDockRegistered(string dockId);

    [LoggerMessage(Level = LogLevel.Debug, Message = "已移除直播控制 Dock（ID：{DockId}）")]
    private partial void LogDockRemoved(string dockId);
}
