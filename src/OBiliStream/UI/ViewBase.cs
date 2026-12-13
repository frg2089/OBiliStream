using System.Diagnostics.CodeAnalysis;

using OBSharp.Interop.Qt;

namespace OBiliStream.UI;

public abstract class ViewBase : IDisposable
{
    private bool _disposed;

    /// <summary>
    /// 视图根节点。调用 <see cref="Initialize"/> 之后才可用。
    /// </summary>
    public QWidget? Widget { get; protected set; }

    [MemberNotNull(nameof(Widget))]
    public abstract void Initialize(QWidget parent);

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
            return;

        if (disposing)
        {
            Widget?.Dispose();
            Widget = null;
        }

        _disposed = true;
    }

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}
