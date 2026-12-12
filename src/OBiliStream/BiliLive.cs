using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

using OBiliStream.BiliApi;
using OBiliStream.BiliApi.Apis;

using OBSharp.Interop.OBS;

namespace OBiliStream;

internal static unsafe class BiliLive
{
    private static readonly nint NamePointer = Marshal.StringToCoTaskMemUTF8("哔哩哔哩直播 - 直接获取推流码");
    private static readonly nint ProtocolPointer = Marshal.StringToCoTaskMemUTF8("RTMP");
    private static readonly nint OutputTypePointer = Marshal.StringToCoTaskMemUTF8("rtmp_output");
    private static readonly nint VideoCodecsPointer = CreateStringList("h264");
    private static readonly nint AudioCodecsPointer = CreateStringList("aac");
    private static readonly nint ResolutionsPointer = CreateResolutions();

    public static void Register(BiliApiClient client)
    {
        var clientHandle = GCHandle.Alloc(client);
        ServiceInfo info = new()
        {
            id = Marshal.StringToCoTaskMemUTF8("bili_live_client"),
            get_name = &GetName,
            create = &Create,
            destroy = &Destroy,
            activate = &Activate,
            deactivate = &Deactivate,
            update = &Update,
            get_defaults = &GetDefaults,
            get_properties = &GetProperties,
            initialize = &Initialize,
            get_url = &GetUrl,
            get_key = &GetKey,
            get_protocol = &GetProtocol,
            get_output_type = &GetOutputType,
            get_supported_resolutions = &GetSupportedResolutions,
            get_max_fps = &GetMaxFps,
            get_max_bitrate = &GetMaxBitrate,
            get_supported_video_codecs = &GetSupportedVideoCodecs,
            get_supported_audio_codecs = &GetSupportedAudioCodecs,
            get_connect_info = &GetConnectInfo,
            can_try_to_connect = &CanTryToConnect,
            type_data = GCHandle.ToIntPtr(clientHandle),
            free_type_data = &FreeTypeData,
        };

        Obs.RegisterService(info);
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static byte* GetName(nint _) => (byte*)NamePointer;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static byte* GetProtocol(nint _) => (byte*)ProtocolPointer;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static byte* GetOutputType(nint _) => (byte*)OutputTypePointer;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void GetSupportedResolutions(nint _, ServiceResolution** resolutions, ulong* count)
    {
        if (resolutions is null || count is null)
            return;

        *resolutions = (ServiceResolution*)ResolutionsPointer;
        *count = 3;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void GetMaxFps(nint _, int* fps)
    {
        if (fps is null)
            return;

        *fps = 60;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void GetMaxBitrate(nint _, int* videoBitrate, int* audioBitrate)
    {
        if (videoBitrate is not null)
            *videoBitrate = 10000;
        if (audioBitrate is not null)
            *audioBitrate = 320;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static byte** GetSupportedVideoCodecs(nint _) => (byte**)VideoCodecsPointer;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static byte** GetSupportedAudioCodecs(nint _) => (byte**)AudioCodecsPointer;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static byte* GetConnectInfo(nint _, uint __) => null;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static bool CanTryToConnect(nint _) => false;

    private static nint CreateStringList(params string[] values)
    {
        nint result = Marshal.AllocHGlobal((values.Length + 1) * nint.Size);
        for (int index = 0; index < values.Length; index++)
            Marshal.WriteIntPtr(result, index * nint.Size, Marshal.StringToCoTaskMemUTF8(values[index]));
        Marshal.WriteIntPtr(result, values.Length * nint.Size, 0);
        return result;
    }

    private static nint CreateResolutions()
    {
        Span<int> span = [1920, 1080, 1280, 720, 854, 480];
        MemoryMarshal.Cast<int, ServiceResolution>(span);
        nint result = Marshal.AllocHGlobal(3 * sizeof(int) * 2);

        fixed (void* ptr = span)
            Buffer.MemoryCopy(ptr, (void*)result, span.Length * sizeof(int), span.Length * sizeof(int));

        return result;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void FreeTypeData(nint typeData)
    {
        if (typeData is 0)
            return;

        GCHandle.FromIntPtr(typeData).Free();
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static nint Create(nint settings, nint service)
    {
        Service serviceHandle = new(service, false);
        var clientHandle = GCHandle.FromIntPtr(serviceHandle.GetTypeData());
        Context context = new((BiliApiClient)clientHandle.Target!, serviceHandle);
        UpdateContext(context, new(settings, false));
        return (nint)GCHandle.Alloc(context);
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void Destroy(nint data)
    {
        if (data is 0)
            return;

        var handle = GCHandle.FromIntPtr(data);
        if (handle.Target is Context context)
        {
            Stop(context);
            context.Dispose();
        }
        handle.Free();
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void Activate(nint data, nint _) { }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void Deactivate(nint data)
    {
        if (data is 0)
            return;

        Stop(GetContext(data));
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void Update(nint data, nint settings)
    {
        if (data is 0)
            return;

        UpdateContext(GetContext(data), new(settings, false));
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void GetDefaults(nint settings)
    {
        Data data = new(settings, false);
        data.SetDefaultInt("room_id", 0);
        data.SetDefaultInt("area_id", 0);
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static nint GetProperties(nint _)
    {
        var properties = Properties.Create();
        properties.AddInt("room_id", "直播间号", 0, int.MaxValue, 1);
        properties.AddInt("area_id", "直播分区 ID", 0, int.MaxValue, 1);
        return properties.DangerousGetHandle();
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static bool Initialize(nint data, nint _)
    {
        if (data is 0)
            return false;

        var context = GetContext(data);
        if (context.RoomId <= 0 || context.AreaId <= 0)
            return false;

        try
        {
            var result = context.Client.StartLiveAsync(context.RoomId, context.AreaId)
                .Result;
            var rtmp = result.Rtmp ?? result.Protocols?.FirstOrDefault(i => i.Protocol?.Contains("rtmp", StringComparison.OrdinalIgnoreCase) is true);
            if (rtmp is null)
                return false;

            context.Url = rtmp.Address;
            context.Key = rtmp.Code;
            context.IsLive = true;
            return true;
        }
        catch
        {
            Stop(context);
            return false;
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static byte* GetUrl(nint data)
    {
        if (data is 0)
            return null;

        return (byte*)GetContext(data).UrlPointer;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static byte* GetKey(nint data)
    {
        if (data is 0)
            return null;

        return (byte*)GetContext(data).KeyPointer;
    }

    private static Context GetContext(nint data) => (Context)GCHandle.FromIntPtr(data).Target!;

    private static void UpdateContext(Context context, Data data)
    {
        context.RoomId = data.GetInt("room_id");
        context.AreaId = data.GetInt("area_id");
    }

    private static void Stop(Context context)
    {
        if (!context.IsLive)
            return;

        try
        {
            context.Client.StopLiveAsync(context.RoomId).Wait();
        }
        catch
        {
            // OBS invokes service callbacks across a native boundary; never allow exceptions to escape it.
        }
        finally
        {
            context.IsLive = false;
            context.Url = null;
            context.Key = null;
        }
    }

    private sealed class Context(BiliApiClient client, Service service) : IDisposable
    {
        public Service Service { get; } = service;
        public BiliApiClient Client { get; } = client;
        public long RoomId { get; set; }
        public long AreaId { get; set; }
        public bool IsLive { get; set; }
        public nint UrlPointer { get; private set; }
        public nint KeyPointer { get; private set; }

        public string? Url
        {
            set
            {
                if (UrlPointer is not 0)
                    Marshal.ZeroFreeCoTaskMemUTF8(UrlPointer);
                UrlPointer = value is null ? 0 : Marshal.StringToCoTaskMemUTF8(value);
            }
        }

        public string? Key
        {
            set
            {
                if (KeyPointer is not 0)
                    Marshal.ZeroFreeCoTaskMemUTF8(KeyPointer);
                KeyPointer = value is null ? 0 : Marshal.StringToCoTaskMemUTF8(value);
            }
        }

        public void Dispose()
        {
            Url = null;
            Key = null;
            Service.Dispose();
        }
    }
}
