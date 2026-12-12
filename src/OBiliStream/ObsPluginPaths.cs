using System.Text;

using OBSharp.Interop.OBS;

namespace OBiliStream;

internal static class ObsPluginPaths
{
    private const string ConfigPath = "obs-studio/plugin_config/obilistream";

    public static string ConfigDirectory
    {
        get
        {
            Span<byte> buffer = stackalloc byte[1024];
            Obs.OsGetConfigPath(buffer, ConfigPath);

            int length = buffer.IndexOf((byte)0);
            if (length < 0)
                length = buffer.Length;

            return Encoding.UTF8.GetString(buffer[..length]);
        }
    }

    public static string GetPath(string path)
        => Path.IsPathFullyQualified(path)
            ? path
            : Path.GetFullPath(Path.Combine(ConfigDirectory, path));
}
