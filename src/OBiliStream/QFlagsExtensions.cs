using OBSharp.Interop.Qt;

namespace OBiliStream;

internal static class QFlagsExtensions
{
    private static QFlags? s_zero;

    extension(QFlags)
    {
        public static QFlags Zero => s_zero ??= QFlags.Create();
    }

    public static void Release()
    {
        s_zero?.Dispose();
        s_zero = null;
    }
}
