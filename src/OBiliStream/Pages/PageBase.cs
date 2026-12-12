using System.Diagnostics.CodeAnalysis;

using OBSharp.Interop.Qt;

namespace OBiliStream.Pages;

public abstract class PageBase : IDisposable
{
    private bool _disposedValue;

    /// <summary>
    /// 页面根节点。调用 <see cref="Initialize"/> 之后才可用。
    /// </summary>
    public QWidget? Widget { get; protected set; }

    [MemberNotNull(nameof(Widget))]
    public abstract void Initialize(QWidget parent);

    protected virtual void Dispose(bool disposing)
    {
        if (_disposedValue)
            return;

        if (disposing)
        {
            Widget?.Dispose();
        }

        _disposedValue = true;
    }

    // // TODO: 仅当“Dispose(bool disposing)”拥有用于释放未托管资源的代码时才替代终结器
    // ~PageBase()
    // {
    //     // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
    //     Dispose(disposing: false);
    // }

    public void Dispose()
    {
        // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}
