using System.Runtime.InteropServices;

namespace DxLib.NET;

internal static class NativeMethods
{
    private const string LibraryName = "DxLib.Native.Windows.dll";

    [DllImport(LibraryName, EntryPoint = "dxn_DxLib_Init", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0000();

    [DllImport(LibraryName, EntryPoint = "dxn_DxLib_End", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0001();

    [DllImport(LibraryName, EntryPoint = "dxn_DxLib_GlobalStructInitialize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0002();

    [DllImport(LibraryName, EntryPoint = "dxn_DxLib_IsInit", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0003();

    [DllImport(LibraryName, EntryPoint = "dxn_GetLastErrorCode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0004();

    [DllImport(LibraryName, EntryPoint = "dxn_GetLastErrorMessage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0005(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ProcessMessage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0006();

    [DllImport(LibraryName, EntryPoint = "dxn_SetAlwaysRunFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0007(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetNotDrawFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0008(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetNotSoundFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0009(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetNotInputFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0010(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_WaitTimer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0011(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_WaitKey", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0012();

    [DllImport(LibraryName, EntryPoint = "dxn_SleepThread", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0013(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetNowCount", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0014(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetNowHiPerformanceCount", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern long Native_0015(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetNowSysPerformanceCount", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern ulong Native_0016();

    [DllImport(LibraryName, EntryPoint = "dxn_GetSysPerformanceFrequency", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern ulong Native_0017();

    [DllImport(LibraryName, EntryPoint = "dxn_ConvSysPerformanceCountToSeconds", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern ulong Native_0018(ulong arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvSysPerformanceCountToMilliSeconds", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern ulong Native_0019(ulong arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvSysPerformanceCountToMicroSeconds", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern ulong Native_0020(ulong arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvSysPerformanceCountToNanoSeconds", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern ulong Native_0021(ulong arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvSecondsToSysPerformanceCount", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern ulong Native_0022(ulong arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvMilliSecondsToSysPerformanceCount", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern ulong Native_0023(ulong arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvMicroSecondsToSysPerformanceCount", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern ulong Native_0024(ulong arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvNanoSecondsToSysPerformanceCount", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern ulong Native_0025(ulong arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDateTime", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0026(out DATEDATA arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetRand", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0027(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SRand", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0028(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMersenneTwisterRand", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern uint Native_0029();

    [DllImport(LibraryName, EntryPoint = "dxn_CreateRandHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nuint Native_0030(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteRandHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0031(nuint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SRandHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0032(nuint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetRandHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0033(nuint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMersenneTwisterRandHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern uint Native_0034(nuint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetBatteryLifePercent", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0035();

    [DllImport(LibraryName, EntryPoint = "dxn_GetClipboardText", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0036(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetClipboardText", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0037([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetClipboardTextWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0038([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetPrivateProfileStringDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0039([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nint arg3, nuint arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_GetPrivateProfileStringDxWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0040([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, nuint arg5, nint arg6, nuint arg7, [MarshalAs(UnmanagedType.LPWStr)] string? arg8, nuint arg9, int arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_GetPrivateProfileIntDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0041([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_GetPrivateProfileIntDxWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0042([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, int arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5, nuint arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_GetPrivateProfileStringDxForMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0043([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nint arg3, nuint arg4, nint arg5, nuint arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_GetPrivateProfileStringDxForMemWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0044([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, nuint arg5, nint arg6, nuint arg7, nint arg8, nuint arg9, int arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_GetPrivateProfileIntDxForMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0045([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2, nint arg3, nuint arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_GetPrivateProfileIntDxForMemWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0046([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, int arg4, nint arg5, nuint arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_LogFileAdd", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0047([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_LogFileAddWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0048([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LogFileFmtAdd", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0049([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_LogFileTabAdd", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0050();

    [DllImport(LibraryName, EntryPoint = "dxn_LogFileTabSub", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0051();

    [DllImport(LibraryName, EntryPoint = "dxn_ErrorLogAdd", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0052([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ErrorLogFmtAdd", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0053([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ErrorLogTabAdd", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0054();

    [DllImport(LibraryName, EntryPoint = "dxn_ErrorLogTabSub", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0055();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseTimeStampFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0056(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_AppLogAdd", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0057([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetOutApplicationLogValidFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0058(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetOutApplicationSystemLogValidFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0059(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetApplicationLogFileName", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0060([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetApplicationLogFileNameWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0061([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetApplicationLogSaveDirectory", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0062([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetApplicationLogSaveDirectoryWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0063([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseDateNameLogFile", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0064(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetLogDrawOutFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0065(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetLogDrawFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0066();

    [DllImport(LibraryName, EntryPoint = "dxn_SetLogFontSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0067(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetLogFontHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0068(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetLogDrawArea", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0069(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_printfDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0070([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_putsDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0071([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_putsDxWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0072([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_clsDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0073();

    [DllImport(LibraryName, EntryPoint = "dxn_setPrintColorDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0074(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseASyncLoadFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0075(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseASyncLoadFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0076();

    [DllImport(LibraryName, EntryPoint = "dxn_CheckHandleASyncLoad", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0077(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetHandleASyncLoadResult", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0078(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetASyncLoadFinishDeleteFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0079(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetASyncLoadFinishCallback", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0080(int arg0, nint arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_WaitHandleASyncLoad", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0081(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_WaitHandleASyncLoadAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0082();

    [DllImport(LibraryName, EntryPoint = "dxn_GetASyncLoadNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0083();

    [DllImport(LibraryName, EntryPoint = "dxn_SetASyncLoadThreadNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0084(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDeleteHandleFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0085(int arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetHandleNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0086(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMaxHandleNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0087(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_DumpHandleInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0088(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMouseDispFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0089(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMouseDispIgnoreMenuFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0090(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMousePoint", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0091(out int arg0, out int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMousePoint", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0092(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMouseInput", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0093();

    [DllImport(LibraryName, EntryPoint = "dxn_GetMouseWheelRotVol", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0094(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMouseHWheelRotVol", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0095(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMouseWheelRotVolF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_0096(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMouseHWheelRotVolF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_0097(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMouseInputLog", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0098(out int arg0, out int arg1, out int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMouseInputLog2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0099(out int arg0, out int arg1, out int arg2, out int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTouchInputNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0100();

    [DllImport(LibraryName, EntryPoint = "dxn_GetTouchInput", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0101(int arg0, out int arg1, out int arg2, out int arg3, out int arg4, out float arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTouchInputLogNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0102();

    [DllImport(LibraryName, EntryPoint = "dxn_ClearTouchInputLog", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0103();

    [DllImport(LibraryName, EntryPoint = "dxn_GetTouchInputLogOne", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern TOUCHINPUTDATA Native_0104(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTouchInputLog", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0105([Out, MarshalAs(UnmanagedType.LPArray)] TOUCHINPUTDATA[] arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTouchInputDownLogNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0106();

    [DllImport(LibraryName, EntryPoint = "dxn_ClearTouchInputDownLog", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0107();

    [DllImport(LibraryName, EntryPoint = "dxn_GetTouchInputDownLogOne", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern TOUCHINPUTPOINT Native_0108(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTouchInputDownLog", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0109([Out, MarshalAs(UnmanagedType.LPArray)] TOUCHINPUTPOINT[] arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTouchInputUpLogNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0110();

    [DllImport(LibraryName, EntryPoint = "dxn_ClearTouchInputUpLog", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0111();

    [DllImport(LibraryName, EntryPoint = "dxn_GetTouchInputUpLogOne", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern TOUCHINPUTPOINT Native_0112(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTouchInputUpLog", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0113([Out, MarshalAs(UnmanagedType.LPArray)] TOUCHINPUTPOINT[] arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_DxAlloc", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0114(nuint arg0, nint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_DxAllocAligned", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0115(nuint arg0, nuint arg1, nint arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DxCalloc", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0116(nuint arg0, nint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_DxCallocAligned", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0117(nuint arg0, nuint arg1, nint arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DxRealloc", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0118(nint arg0, nuint arg1, nint arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DxReallocAligned", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0119(nint arg0, nuint arg1, nuint arg2, nint arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DxFree", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_0120(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_DxSetAllocSizeTrap", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nuint Native_0121(nuint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_DxSetAllocPrintFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0122(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_DxGetAllocSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nuint Native_0123();

    [DllImport(LibraryName, EntryPoint = "dxn_DxGetAllocNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0124();

    [DllImport(LibraryName, EntryPoint = "dxn_DxDumpAlloc", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_0125();

    [DllImport(LibraryName, EntryPoint = "dxn_DxDrawAlloc", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_0126(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DxErrorCheckAlloc", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0127();

    [DllImport(LibraryName, EntryPoint = "dxn_DxSetAllocSizeOutFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0128(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_DxSetAllocMemoryErrorCheckFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0129(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetCharBytes", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0130(int arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvertStringCharCodeFormat", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0131(int arg0, nint arg1, int arg2, nint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseCharCodeFormat", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0132(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseCharCodeFormat", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0133();

    [DllImport(LibraryName, EntryPoint = "dxn_Get_wchar_t_CharCodeFormat", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0134();

    [DllImport(LibraryName, EntryPoint = "dxn_strcpyDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_0135(nint arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_strcpy_sDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_0136(nint arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_strpcpyDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_0137(nint arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_strpcpy_sDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_0138(nint arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_strpcpy2Dx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_0139(nint arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_strpcpy2_sDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_0140(nint arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_strncpyDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_0141(nint arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_strncpy_sDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_0142(nint arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_strncpy2Dx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_0143(nint arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_strncpy2_sDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_0144(nint arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_strrncpyDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_0145(nint arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_strrncpy_sDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_0146(nint arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_strrncpy2Dx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_0147(nint arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_strrncpy2_sDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_0148(nint arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_strpncpyDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_0149(nint arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_strpncpy_sDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_0150(nint arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_strpncpy2Dx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_0151(nint arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_strpncpy2_sDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_0152(nint arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_strcatDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_0153(nint arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_strcat_sDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_0154(nint arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_strlenDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nuint Native_0155([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_strlen2Dx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nuint Native_0156([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_strcmpDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0157([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_stricmpDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0158([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_strncmpDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0159([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_strncmp2Dx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0160([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_strpncmpDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0161([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_strpncmp2Dx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0162([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_strgetchrDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern uint Native_0163([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_strgetchr2Dx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern uint Native_0164([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_strputchrDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0165(nint arg0, int arg1, uint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_strputchr2Dx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0166(nint arg0, int arg1, uint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_strposDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0167([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_strpos2Dx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0168([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_strstrDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0169([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_strstr2Dx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0170([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_strrstrDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0171([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_strrstr2Dx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0172([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_strchrDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0173([MarshalAs(UnmanagedType.LPWStr)] string? arg0, uint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_strchr2Dx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0174([MarshalAs(UnmanagedType.LPWStr)] string? arg0, uint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_strrchrDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0175([MarshalAs(UnmanagedType.LPWStr)] string? arg0, uint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_strrchr2Dx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0176([MarshalAs(UnmanagedType.LPWStr)] string? arg0, uint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_struprDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0177(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_vsprintfDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0178(nint arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_vsnprintfDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0179(nint arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_sprintfDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0180(nint arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_snprintfDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0181(nint arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_itoaDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0182(int arg0, nint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_itoa_sDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0183(int arg0, nint arg1, nuint arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_atoiDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0184([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_atofDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_0185([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_vsscanfDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0186([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_sscanfDx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0187([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ProcessNetMessage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0188(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetHostIPbyName", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0189([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nint arg1, int arg2, nint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetHostIPbyNameWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0190([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, nint arg2, int arg3, nint arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_GetHostIPbyName_IPv6", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0191([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nint arg1, int arg2, nint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetHostIPbyName_IPv6WithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0192([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, nint arg2, int arg3, nint arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_ConnectNetWork", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0193(IPDATA arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ConnectNetWork_IPv6", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0194(IPDATA_IPv6 arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ConnectNetWork_ASync", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0195(IPDATA arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ConnectNetWork_IPv6_ASync", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0196(IPDATA_IPv6 arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_PreparationListenNetWork", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0197(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_PreparationListenNetWork_IPv6", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0198(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_StopListenNetWork", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0199();

    [DllImport(LibraryName, EntryPoint = "dxn_CloseNetWork", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0200(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetNetWorkAcceptState", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0201(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetNetWorkDataLength", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0202(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetNetWorkSendDataLength", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0203(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetNewAcceptNetWork", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0204();

    [DllImport(LibraryName, EntryPoint = "dxn_GetLostNetWork", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0205();

    [DllImport(LibraryName, EntryPoint = "dxn_GetNetWorkIP", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0206(int arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetNetWorkIP_IPv6", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0207(int arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMyIPAddress", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0208(nint arg0, int arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMyIPAddress_IPv6", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0209(nint arg0, int arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetConnectTimeOutWait", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0210(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseDXNetWorkProtocol", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0211(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseDXNetWorkProtocol", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0212();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseDXProtocol", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0213(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseDXProtocol", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0214();

    [DllImport(LibraryName, EntryPoint = "dxn_SetNetWorkCloseAfterLostFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0215(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetNetWorkCloseAfterLostFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0216();

    [DllImport(LibraryName, EntryPoint = "dxn_NetWorkRecv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0217(int arg0, nint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_NetWorkRecvToPeek", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0218(int arg0, nint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_NetWorkRecvBufferClear", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0219(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_NetWorkSend", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0220(int arg0, nint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeUDPSocket", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0221(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeUDPSocket_IPv6", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0222(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteUDPSocket", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0223(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_NetWorkSendUDP", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0224(int arg0, IPDATA arg1, int arg2, nint arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_NetWorkSendUDP_IPv6", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0225(int arg0, IPDATA_IPv6 arg1, int arg2, nint arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_NetWorkRecvUDP", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0226(int arg0, nint arg1, nint arg2, nint arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_NetWorkRecvUDP_IPv6", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0227(int arg0, nint arg1, nint arg2, nint arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckNetWorkRecvUDP", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0228(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_StockInputChar", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0229(char arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ClearInputCharBuf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0230();

    [DllImport(LibraryName, EntryPoint = "dxn_GetInputChar", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern char Native_0231(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetInputCharWait", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern char Native_0232(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetOneChar", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0233(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetOneCharWait", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0234(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetCtrlCodeCmp", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0235(char arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawIMEInputString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0236(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawIMEInputExtendString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0237(int arg0, int arg1, double arg2, double arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseIMEFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0238(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseIMEFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0239();

    [DllImport(LibraryName, EntryPoint = "dxn_SetInputStringMaxLengthIMESync", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0240(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetIMEInputStringMaxLength", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0241(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetStringPoint", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0242([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetStringPointWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0243([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetStringPoint2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0244([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetStringPoint2WithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0245([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetStringLength", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0246([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawObtainsString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0247(int arg0, int arg1, int arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3, uint arg4, uint arg5, int arg6, uint arg7, uint arg8, uint arg9, int arg10, int arg11, nint arg12);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawObtainsNString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0248(int arg0, int arg1, int arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3, nuint arg4, uint arg5, uint arg6, int arg7, uint arg8, uint arg9, uint arg10, int arg11, int arg12, nint arg13);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawObtainsString_CharClip", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0249(int arg0, int arg1, int arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3, uint arg4, uint arg5, int arg6, uint arg7, uint arg8, uint arg9, int arg10, int arg11, nint arg12);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawObtainsNString_CharClip", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0250(int arg0, int arg1, int arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3, nuint arg4, uint arg5, uint arg6, int arg7, uint arg8, uint arg9, uint arg10, int arg11, int arg12, nint arg13);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawObtainsString_WordClip", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0251(int arg0, int arg1, int arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3, uint arg4, uint arg5, int arg6, uint arg7, uint arg8, uint arg9, int arg10, int arg11, nint arg12);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawObtainsNString_WordClip", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0252(int arg0, int arg1, int arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3, nuint arg4, uint arg5, uint arg6, int arg7, uint arg8, uint arg9, uint arg10, int arg11, int arg12, nint arg13);

    [DllImport(LibraryName, EntryPoint = "dxn_GetObtainsStringCharPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0253(int arg0, int arg1, int arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3, int arg4, nint arg5, nint arg6, int arg7, nint arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_GetObtainsStringCharPosition_CharClip", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0254(int arg0, int arg1, int arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3, int arg4, nint arg5, nint arg6, int arg7, nint arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_GetObtainsStringCharPosition_WordClip", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0255(int arg0, int arg1, int arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3, int arg4, nint arg5, nint arg6, int arg7, nint arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawObtainsBox", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0256(int arg0, int arg1, int arg2, int arg3, int arg4, uint arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_InputStringToCustom", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0257(int arg0, int arg1, nuint arg2, nint arg3, int arg4, int arg5, int arg6, int arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_KeyInputString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0258(int arg0, int arg1, nuint arg2, nint arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_KeyInputSingleCharString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0259(int arg0, int arg1, nuint arg2, nint arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_KeyInputNumber", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0260(int arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_GetIMEInputModeStr", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0261(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetIMEInputData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0262();

    [DllImport(LibraryName, EntryPoint = "dxn_SetIMEInputString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0263([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetIMEInputStringWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0264([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetKeyInputStringColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0265(ulong arg0, ulong arg1, ulong arg2, ulong arg3, ulong arg4, ulong arg5, ulong arg6, ulong arg7, ulong arg8, ulong arg9, ulong arg10, ulong arg11, ulong arg12, ulong arg13, ulong arg14, ulong arg15, ulong arg16);

    [DllImport(LibraryName, EntryPoint = "dxn_SetKeyInputStringColor2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0266(int arg0, uint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ResetKeyInputStringColor2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0267(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetKeyInputStringFont", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0268(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetKeyInputStringEndCharaMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0269(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawKeyInputModeString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0270(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_InitKeyInput", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0271();

    [DllImport(LibraryName, EntryPoint = "dxn_MakeKeyInput", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0272(nuint arg0, int arg1, int arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteKeyInput", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0273(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetActiveKeyInput", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0274(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetActiveKeyInput", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0275();

    [DllImport(LibraryName, EntryPoint = "dxn_CheckKeyInput", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0276(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ReStartKeyInput", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0277(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ProcessActKeyInput", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0278();

    [DllImport(LibraryName, EntryPoint = "dxn_DrawKeyInputString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0279(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawKeyInputExtendString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0280(int arg0, int arg1, double arg2, double arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_SetKeyInputDrawArea", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0281(int arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_SetKeyInputSelectArea", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0282(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetKeyInputSelectArea", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0283(out int arg0, out int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetKeyInputDrawStartPos", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0284(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetKeyInputDrawStartPos", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0285(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetKeyInputCursorBrinkTime", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0286(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetKeyInputCursorBrinkFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0287(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetKeyInputString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0288([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetKeyInputStringWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0289([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetKeyInputNumber", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0290(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetKeyInputNumberToFloat", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0291(float arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetKeyInputString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0292(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetKeyInputNumber", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0293(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetKeyInputNumberToFloat", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_0294(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetKeyInputCursorPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0295(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetKeyInputCursorPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0296(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_open", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0297([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_open_WithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0298([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_open_mem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0299(nint arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_size", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern long Native_0300([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_size_WithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern long Native_0301([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_size_handle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern long Native_0302(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_close", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0303(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_tell", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern long Native_0304(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_seek", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0305(int arg0, long arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_read", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0306(nint arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_idle_chk", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0307(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_eof", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0308(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_set_format", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0309(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_gets", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0310(nint arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_getc", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern char Native_0311(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_scanf", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0312(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_createInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nuint Native_0313([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_createInfo_WithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nuint Native_0314([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_getInfoNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0315(nuint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_getInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0316(int arg0, nint arg1, nuint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_deleteInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0317(nuint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_findFirst", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nuint Native_0318([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_findFirst_WithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nuint Native_0319([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_findNext", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0320(nuint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_findClose", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0321(nuint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_fullyLoad", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0322([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_fullyLoad_WithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0323([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_fullyLoad_delete", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0324(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_fullyLoad_getImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0325(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_FileRead_fullyLoad_getSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern long Native_0326(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetStreamFunctionDefault", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0327();

    [DllImport(LibraryName, EntryPoint = "dxn_ChangeStreamFunction", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0328(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ChangeStreamFunctionW", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0329(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvertFullPath", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0330([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvertFullPathWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0331([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, nint arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3, nuint arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckHitKey", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0332(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckHitKeyAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0333(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetHitKeyStateAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0334(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetHitKeyStateAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0334([Out, MarshalAs(UnmanagedType.LPArray)] byte[] arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetHitKeyStateAllEx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0335(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetHitKeyStateAllEx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0335([Out, MarshalAs(UnmanagedType.LPArray)] int[] arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetJoypadNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0336();

    [DllImport(LibraryName, EntryPoint = "dxn_GetJoypadButtonNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0337(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetJoypadInputState", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0338(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetJoypadAnalogInput", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0339(out int arg0, out int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetJoypadAnalogInputRight", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0340(out int arg0, out int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetJoypadDirectInputState", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0341(int arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckJoypadXInput", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0342(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetJoypadType", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0343(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetJoypadXInputState", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0344(int arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetJoypadInputToKeyInput", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0345(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_SetJoypadDeadZone", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0346(int arg0, double arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetJoypadDeadZone", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_0347(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetJoypadDefaultDeadZoneAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0348(double arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetJoypadDefaultDeadZoneAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_0349();

    [DllImport(LibraryName, EntryPoint = "dxn_StartJoypadVibration", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0350(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_StopJoypadVibration", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0351(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetJoypadPOVState", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0352(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ReSetupJoypad", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0353();

    [DllImport(LibraryName, EntryPoint = "dxn_ReSetupInputSystem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0354();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseJoypadVibrationFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0355(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0356(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeScreen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0357(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_DerivationGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0358(int arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DerivationGraphF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0359(float arg0, float arg1, float arg2, float arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0360(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteSharingGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0361(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetGraphNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0362();

    [DllImport(LibraryName, EntryPoint = "dxn_FillGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0363(int arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_FillRectGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0364(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_SetGraphLostFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0365(int arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_InitGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0366();

    [DllImport(LibraryName, EntryPoint = "dxn_ReloadFileGraphAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0367();

    [DllImport(LibraryName, EntryPoint = "dxn_MakeShadowMap", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0368(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteShadowMap", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0369(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetShadowMapLightDirection", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0370(int arg0, VECTOR arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ShadowMap_DrawSetup", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0371(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ShadowMap_DrawEnd", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0372();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseShadowMap", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0373(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetShadowMapDrawArea", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0374(int arg0, VECTOR arg1, VECTOR arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_ResetShadowMapDrawArea", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0375(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetShadowMapAdjustDepth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0376(int arg0, float arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetShadowMapViewProjectionMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0377(int arg0, out MATRIX arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_TestDrawShadowMap", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0378(int arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_BltBmpToGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0379(nint arg0, nint arg1, nint arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_BltBmpToDivGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0380(nint arg0, nint arg1, nint arg2, int arg3, int arg4, int arg5, int arg6, int arg7, nint arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_BltBmpOrGraphImageToGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0381(nint arg0, nint arg1, nint arg2, int arg3, nint arg4, nint arg5, int arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_BltBmpOrGraphImageToGraph2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0382(nint arg0, nint arg1, nint arg2, int arg3, nint arg4, nint arg5, nint arg6, int arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_BltBmpOrGraphImageToDivGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0383(nint arg0, nint arg1, nint arg2, int arg3, nint arg4, nint arg5, int arg6, int arg7, int arg8, int arg9, int arg10, nint arg11, int arg12);

    [DllImport(LibraryName, EntryPoint = "dxn_BltBmpOrGraphImageToDivGraphF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0384(nint arg0, nint arg1, nint arg2, int arg3, nint arg4, nint arg5, int arg6, int arg7, int arg8, float arg9, float arg10, nint arg11, int arg12);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadBmpToGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0385([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadBmpToGraphWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0386([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0387([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadGraphWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0388([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadReverseGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0389([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadReverseGraphWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0390([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadDivGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0391([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2, int arg3, int arg4, int arg5, [Out, MarshalAs(UnmanagedType.LPArray)] int[] arg6, int arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadDivGraphWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0392([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3, int arg4, int arg5, int arg6, [Out, MarshalAs(UnmanagedType.LPArray)] int[] arg7, int arg8, int arg9, int arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadDivGraphF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0393([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2, int arg3, float arg4, float arg5, [Out, MarshalAs(UnmanagedType.LPArray)] int[] arg6, int arg7, float arg8, float arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadDivGraphFWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0394([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3, int arg4, float arg5, float arg6, [Out, MarshalAs(UnmanagedType.LPArray)] int[] arg7, int arg8, float arg9, float arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadDivBmpToGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0395([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2, int arg3, int arg4, int arg5, [Out, MarshalAs(UnmanagedType.LPArray)] int[] arg6, int arg7, int arg8, int arg9, int arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadDivBmpToGraphWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0396([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3, int arg4, int arg5, int arg6, [Out, MarshalAs(UnmanagedType.LPArray)] int[] arg7, int arg8, int arg9, int arg10, int arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadDivBmpToGraphF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0397([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2, int arg3, float arg4, float arg5, [Out, MarshalAs(UnmanagedType.LPArray)] int[] arg6, int arg7, int arg8, float arg9, float arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadDivBmpToGraphFWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0398([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3, int arg4, float arg5, float arg6, [Out, MarshalAs(UnmanagedType.LPArray)] int[] arg7, int arg8, int arg9, float arg10, float arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadReverseDivGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0399([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2, int arg3, int arg4, int arg5, nint arg6, int arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadReverseDivGraphWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0400([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3, int arg4, int arg5, int arg6, nint arg7, int arg8, int arg9, int arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadReverseDivGraphF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0401([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2, int arg3, float arg4, float arg5, nint arg6, int arg7, float arg8, float arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadReverseDivGraphFWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0402([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3, int arg4, float arg5, float arg6, nint arg7, int arg8, float arg9, float arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadBlendGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0403([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadBlendGraphWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0404([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateGraphFromMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0405(nint arg0, int arg1, nint arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_ReCreateGraphFromMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0406(nint arg0, int arg1, int arg2, nint arg3, int arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDivGraphFromMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0407(nint arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, nint arg7, int arg8, int arg9, nint arg10, int arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDivGraphFFromMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0408(nint arg0, int arg1, int arg2, int arg3, int arg4, float arg5, float arg6, nint arg7, int arg8, int arg9, nint arg10, int arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_ReCreateDivGraphFromMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0409(nint arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, nint arg7, int arg8, int arg9, nint arg10, int arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_ReCreateDivGraphFFromMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0410(nint arg0, int arg1, int arg2, int arg3, int arg4, float arg5, float arg6, nint arg7, int arg8, int arg9, nint arg10, int arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateGraphFromBmp", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0411(nint arg0, nint arg1, nint arg2, nint arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_ReCreateGraphFromBmp", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0412(nint arg0, nint arg1, int arg2, nint arg3, nint arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDivGraphFromBmp", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0413(nint arg0, nint arg1, int arg2, int arg3, int arg4, int arg5, int arg6, nint arg7, int arg8, int arg9, nint arg10, nint arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDivGraphFFromBmp", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0414(nint arg0, nint arg1, int arg2, int arg3, int arg4, float arg5, float arg6, nint arg7, int arg8, int arg9, nint arg10, nint arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_ReCreateDivGraphFromBmp", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0415(nint arg0, nint arg1, int arg2, int arg3, int arg4, int arg5, int arg6, nint arg7, int arg8, int arg9, nint arg10, nint arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_ReCreateDivGraphFFromBmp", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0416(nint arg0, nint arg1, int arg2, int arg3, int arg4, float arg5, float arg6, nint arg7, int arg8, int arg9, nint arg10, nint arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDXGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0417(nint arg0, nint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateGraphFromGraphImage__1", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0418(nint arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_ReCreateGraphFromGraphImage__1", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0419(nint arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDivGraphFromGraphImage__1", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0420(nint arg0, int arg1, int arg2, int arg3, int arg4, int arg5, nint arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDivGraphFFromGraphImage__1", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0421(nint arg0, int arg1, int arg2, int arg3, float arg4, float arg5, nint arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_ReCreateDivGraphFromGraphImage__1", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0422(nint arg0, int arg1, int arg2, int arg3, int arg4, int arg5, nint arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_ReCreateDivGraphFFromGraphImage__1", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0423(nint arg0, int arg1, int arg2, int arg3, float arg4, float arg5, nint arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateGraphFromGraphImage__2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0424(nint arg0, nint arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_ReCreateGraphFromGraphImage__2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0425(nint arg0, nint arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDivGraphFromGraphImage__2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0426(nint arg0, nint arg1, int arg2, int arg3, int arg4, int arg5, int arg6, nint arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDivGraphFFromGraphImage__2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0427(nint arg0, nint arg1, int arg2, int arg3, int arg4, float arg5, float arg6, nint arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_ReCreateDivGraphFromGraphImage__2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0428(nint arg0, nint arg1, int arg2, int arg3, int arg4, int arg5, int arg6, nint arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_ReCreateDivGraphFFromGraphImage__2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0429(nint arg0, nint arg1, int arg2, int arg3, int arg4, float arg5, float arg6, nint arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateGraphFromGraphImage2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0430(nint arg0, nint arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_ReCreateGraphFromGraphImage2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0431(nint arg0, nint arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDivGraphFromGraphImage2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0432(nint arg0, nint arg1, int arg2, int arg3, int arg4, int arg5, int arg6, nint arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDivGraphFFromGraphImage2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0433(nint arg0, nint arg1, int arg2, int arg3, int arg4, float arg5, float arg6, nint arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_ReCreateDivGraphFromGraphImage2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0434(nint arg0, nint arg1, int arg2, int arg3, int arg4, int arg5, int arg6, nint arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_ReCreateDivGraphFFromGraphImage2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0435(nint arg0, nint arg1, int arg2, int arg3, int arg4, float arg5, float arg6, nint arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0436(int arg0, int arg1, int arg2, nint arg3, nint arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDivGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0437(int arg0, int arg1, int arg2, nint arg3, int arg4, int arg5, int arg6, int arg7, int arg8, nint arg9, nint arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDivGraphF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0438(int arg0, int arg1, int arg2, nint arg3, int arg4, int arg5, int arg6, float arg7, float arg8, nint arg9, nint arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_ReCreateGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0439(int arg0, int arg1, int arg2, nint arg3, int arg4, nint arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateBlendGraphFromSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0440(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateGraphFromSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0441(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateGraphFromRectSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0442(int arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_ReCreateGraphFromSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0443(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ReCreateGraphFromRectSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0444(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDivGraphFromSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0445(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, nint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDivGraphFFromSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0446(int arg0, int arg1, int arg2, int arg3, float arg4, float arg5, nint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_ReCreateDivGraphFromSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0447(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, nint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_ReCreateDivGraphFFromSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0448(int arg0, int arg1, int arg2, int arg3, float arg4, float arg5, nint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateGraphFromBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0449(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateGraphFromRectBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0450(nint arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_ReCreateGraphFromBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0451(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ReCreateGraphFromRectBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0452(nint arg0, int arg1, int arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDivGraphFromBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0453(nint arg0, int arg1, int arg2, int arg3, int arg4, int arg5, nint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDivGraphFFromBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0454(nint arg0, int arg1, int arg2, int arg3, float arg4, float arg5, nint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_ReCreateDivGraphFromBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0455(nint arg0, int arg1, int arg2, int arg3, int arg4, int arg5, nint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_ReCreateDivGraphFFromBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0456(nint arg0, int arg1, int arg2, int arg3, float arg4, float arg5, nint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_ReloadGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0457([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_ReloadGraphWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0458([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_ReloadDivGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0459([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2, int arg3, int arg4, int arg5, nint arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_ReloadDivGraphWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0460([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3, int arg4, int arg5, int arg6, nint arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_ReloadDivGraphF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0461([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2, int arg3, float arg4, float arg5, nint arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_ReloadDivGraphFWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0462([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3, int arg4, float arg5, float arg6, nint arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_ReloadReverseGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0463([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ReloadReverseGraphWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0464([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_ReloadReverseDivGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0465([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2, int arg3, int arg4, int arg5, nint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_ReloadReverseDivGraphWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0466([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3, int arg4, int arg5, int arg6, nint arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_ReloadReverseDivGraphF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0467([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2, int arg3, float arg4, float arg5, nint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_ReloadReverseDivGraphFWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0468([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3, int arg4, float arg5, float arg6, nint arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_SetGraphColorBitDepth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0469(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetGraphColorBitDepth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0470();

    [DllImport(LibraryName, EntryPoint = "dxn_SetCreateGraphColorBitDepth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0471(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetCreateGraphColorBitDepth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0472();

    [DllImport(LibraryName, EntryPoint = "dxn_SetCreateGraphChannelBitDepth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0473(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetCreateGraphChannelBitDepth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0474();

    [DllImport(LibraryName, EntryPoint = "dxn_SetCreateGraphInitGraphDelete", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0475(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetCreateGraphInitGraphDelete", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0476();

    [DllImport(LibraryName, EntryPoint = "dxn_SetCreateGraphHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0477(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetCreateGraphHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0478();

    [DllImport(LibraryName, EntryPoint = "dxn_SetCreateDivGraphHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0479(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetCreateDivGraphHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0480(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDrawValidGraphCreateFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0481(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawValidGraphCreateFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0482();

    [DllImport(LibraryName, EntryPoint = "dxn_SetDrawValidFlagOf3DGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0483(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetLeftUpColorIsTransColorFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0484(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUsePaletteGraphFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0485(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseBlendGraphCreateFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0486(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseBlendGraphCreateFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0487();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseAlphaTestGraphCreateFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0488(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseAlphaTestGraphCreateFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0489();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseAlphaTestFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0490(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseAlphaTestFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0491();

    [DllImport(LibraryName, EntryPoint = "dxn_SetCubeMapTextureCreateFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0492(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetCubeMapTextureCreateFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0493();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseNoBlendModeParam", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0494(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDrawValidAlphaChannelGraphCreateFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0495(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawValidAlphaChannelGraphCreateFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0496();

    [DllImport(LibraryName, EntryPoint = "dxn_SetDrawValidFloatTypeGraphCreateFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0497(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawValidFloatTypeGraphCreateFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0498();

    [DllImport(LibraryName, EntryPoint = "dxn_SetDrawValidGraphCreateZBufferFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0499(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawValidGraphCreateZBufferFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0500();

    [DllImport(LibraryName, EntryPoint = "dxn_SetCreateDrawValidGraphZBufferBitDepth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0501(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetCreateDrawValidGraphZBufferBitDepth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0502();

    [DllImport(LibraryName, EntryPoint = "dxn_SetCreateDrawValidGraphMipLevels", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0503(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetCreateDrawValidGraphMipLevels", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0504();

    [DllImport(LibraryName, EntryPoint = "dxn_SetCreateDrawValidGraphChannelNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0505(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetCreateDrawValidGraphChannelNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0506();

    [DllImport(LibraryName, EntryPoint = "dxn_SetCreateDrawValidGraphMultiSample", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0507(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetCreateDrawValidGraphMultiSample", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0508(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDrawValidMultiSample", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0509(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMultiSampleQuality", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0510(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseTransColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0511(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseTransColorGraphCreateFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0512(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseGraphAlphaChannel", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0513(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseGraphAlphaChannel", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0514();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseAlphaChannelGraphCreateFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0515(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseAlphaChannelGraphCreateFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0516();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseNotManageTextureFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0517(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseNotManageTextureFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0518();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUsePlatformTextureFormat", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0519(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUsePlatformTextureFormat", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0520();

    [DllImport(LibraryName, EntryPoint = "dxn_SetTransColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0521(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTransColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0522(nint arg0, nint arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseDivGraphFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0523(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseAlphaImageLoadFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0524(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseMaxTextureSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0525(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseGraphBaseDataBackup", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0526(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseGraphBaseDataBackup", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0527();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseSystemMemGraphCreateFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0528(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseSystemMemGraphCreateFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0529();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseLoadDivGraphSizeCheckFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0530(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseLoadDivGraphSizeCheckFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0531();

    [DllImport(LibraryName, EntryPoint = "dxn_GetFullColorImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0532(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GraphLock", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0533(int arg0, nint arg1, nint arg2, nint arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_GraphUnLock", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0534(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseGraphZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0535(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CopyGraphZBufferImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0536(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDeviceLostDeleteGraphFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0537(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetGraphSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0538(int arg0, nint arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetGraphSizeF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0539(int arg0, nint arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetGraphTextureSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0540(int arg0, nint arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetGraphUseBaseGraphArea", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0541(int arg0, nint arg1, nint arg2, nint arg3, nint arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_GetGraphMipmapCount", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0542(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetGraphFilePath", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0543(int arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckDrawValidGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0544(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTexColorData__1", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0545(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTexColorData__2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0546(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTexColorData__3", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0547(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTexColorData2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0548(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTexColorData3", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0549(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMaxGraphTextureSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0550(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetValidRestoreShredPoint", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0551();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCreateGraphColorData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0552(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetGraphPalette", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0553(int arg0, int arg1, nint arg2, nint arg3, nint arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_GetGraphOriginalPalette", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0554(int arg0, int arg1, nint arg2, nint arg3, nint arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_SetGraphPalette", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0555(int arg0, int arg1, uint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_ResetGraphPalette", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0556(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawLine", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0557(int arg0, int arg1, int arg2, int arg3, uint arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawLineAA", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0558(float arg0, float arg1, float arg2, float arg3, uint arg4, float arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawBox", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0559(int arg0, int arg1, int arg2, int arg3, uint arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawBoxAA", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0560(float arg0, float arg1, float arg2, float arg3, uint arg4, int arg5, float arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFillBox", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0561(int arg0, int arg1, int arg2, int arg3, uint arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawLineBox", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0562(int arg0, int arg1, int arg2, int arg3, uint arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawCircle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0563(int arg0, int arg1, int arg2, uint arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawCircleAA", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0564(float arg0, float arg1, float arg2, int arg3, uint arg4, int arg5, float arg6, double arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawOval", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0565(int arg0, int arg1, int arg2, int arg3, uint arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawOvalAA", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0566(float arg0, float arg1, float arg2, float arg3, int arg4, uint arg5, int arg6, float arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawOval_Rect", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0567(int arg0, int arg1, int arg2, int arg3, uint arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawTriangle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0568(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, uint arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawTriangleAA", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0569(float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, uint arg6, int arg7, float arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawQuadrangle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0570(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, uint arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawQuadrangleAA", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0571(float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6, float arg7, uint arg8, int arg9, float arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRoundRect", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0572(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, uint arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRoundRectAA", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0573(float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, int arg6, uint arg7, int arg8, float arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_BeginAADraw", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0574();

    [DllImport(LibraryName, EntryPoint = "dxn_EndAADraw", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0575();

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPixel", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0576(int arg0, int arg1, uint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_Paint", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0577(int arg0, int arg1, uint arg2, ulong arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPixelSet", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0578([In, MarshalAs(UnmanagedType.LPArray)] POINTDATA[] arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawLineSet", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0579([In, MarshalAs(UnmanagedType.LPArray)] LINEDATA[] arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawBoxSet", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0580([In, MarshalAs(UnmanagedType.LPArray)] RECTDATA[] arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPixel3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0581(VECTOR arg0, uint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPixel3DD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0582(VECTOR_D arg0, uint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawLine3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0583(VECTOR arg0, VECTOR arg1, uint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawLine3DD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0584(VECTOR_D arg0, VECTOR_D arg1, uint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawTriangle3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0585(VECTOR arg0, VECTOR arg1, VECTOR arg2, uint arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawTriangle3DD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0586(VECTOR_D arg0, VECTOR_D arg1, VECTOR_D arg2, uint arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawCube3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0587(VECTOR arg0, VECTOR arg1, uint arg2, uint arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawCube3DD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0588(VECTOR_D arg0, VECTOR_D arg1, uint arg2, uint arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawCubeSet3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0589([In, MarshalAs(UnmanagedType.LPArray)] CUBEDATA[] arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawSphere3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0590(VECTOR arg0, float arg1, int arg2, uint arg3, uint arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawSphere3DD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0591(VECTOR_D arg0, double arg1, int arg2, uint arg3, uint arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawCapsule3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0592(VECTOR arg0, VECTOR arg1, float arg2, int arg3, uint arg4, uint arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawCapsule3DD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0593(VECTOR_D arg0, VECTOR_D arg1, double arg2, int arg3, uint arg4, uint arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawCylinder3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0594(VECTOR arg0, VECTOR arg1, float arg2, int arg3, uint arg4, uint arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawCylinder3DD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0595(VECTOR_D arg0, VECTOR_D arg1, double arg2, int arg3, uint arg4, uint arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawTube3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0596(VECTOR arg0, VECTOR arg1, float arg2, float arg3, int arg4, uint arg5, uint arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawTube3DD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0597(VECTOR_D arg0, VECTOR_D arg1, double arg2, double arg3, int arg4, uint arg5, uint arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawCone3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0598(VECTOR arg0, VECTOR arg1, float arg2, int arg3, uint arg4, uint arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawCone3DD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0599(VECTOR_D arg0, VECTOR_D arg1, double arg2, int arg3, uint arg4, uint arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadGraphScreen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0600(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadGraphScreenWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0601(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0602(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0603(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0604(int arg0, int arg1, double arg2, double arg3, int arg4, int arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaGraph2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0605(int arg0, int arg1, int arg2, int arg3, double arg4, double arg5, int arg6, int arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaGraph3", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0606(int arg0, int arg1, int arg2, int arg3, double arg4, double arg5, double arg6, int arg7, int arg8, int arg9, int arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaGraphFast", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0607(int arg0, int arg1, float arg2, float arg3, int arg4, int arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaGraphFast2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0608(int arg0, int arg1, int arg2, int arg3, float arg4, float arg5, int arg6, int arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaGraphFast3", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0609(int arg0, int arg1, int arg2, int arg3, float arg4, float arg5, float arg6, int arg7, int arg8, int arg9, int arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawModiGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0610(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawTurnGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0611(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawReverseGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0612(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawGraphF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0613(float arg0, float arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendGraphF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0614(float arg0, float arg1, float arg2, float arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaGraphF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0615(float arg0, float arg1, double arg2, double arg3, int arg4, int arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaGraph2F", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0616(float arg0, float arg1, float arg2, float arg3, double arg4, double arg5, int arg6, int arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaGraph3F", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0617(float arg0, float arg1, float arg2, float arg3, double arg4, double arg5, double arg6, int arg7, int arg8, int arg9, int arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaGraphFastF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0618(float arg0, float arg1, float arg2, float arg3, int arg4, int arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaGraphFast2F", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0619(float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, int arg6, int arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaGraphFast3F", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0620(float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6, int arg7, int arg8, int arg9, int arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawModiGraphF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0621(float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6, float arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawTurnGraphF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0622(float arg0, float arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawReverseGraphF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0623(float arg0, float arg1, int arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawChipMap__1", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0624(int arg0, int arg1, int arg2, int arg3, nint arg4, int arg5, int arg6, nint arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawChipMap__2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0625(int arg0, int arg1, nint arg2, int arg3, nint arg4, int arg5, int arg6, int arg7, int arg8, int arg9, int arg10, int arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawChipMap2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0626(int arg0, int arg1, nint arg2, int arg3, nint arg4, int arg5, int arg6, int arg7, int arg8, int arg9, int arg10, int arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawTile", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0627(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, double arg6, double arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRectGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0628(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRectExtendGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0629(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRectRotaGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0630(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, double arg6, double arg7, int arg8, int arg9, int arg10, int arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRectRotaGraph2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0631(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, double arg8, double arg9, int arg10, int arg11, int arg12, int arg13);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRectRotaGraph3", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0632(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, double arg8, double arg9, double arg10, int arg11, int arg12, int arg13, int arg14);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRectRotaGraphFast", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0633(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, float arg6, float arg7, int arg8, int arg9, int arg10, int arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRectRotaGraphFast2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0634(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, float arg8, float arg9, int arg10, int arg11, int arg12, int arg13);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRectRotaGraphFast3", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0635(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, float arg8, float arg9, float arg10, int arg11, int arg12, int arg13, int arg14);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRectModiGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0636(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8, int arg9, int arg10, int arg11, int arg12, int arg13);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRectGraphF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0637(float arg0, float arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRectGraphF2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0638(float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, int arg6, int arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRectExtendGraphF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0639(float arg0, float arg1, float arg2, float arg3, int arg4, int arg5, int arg6, int arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRectExtendGraphF2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0640(float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6, float arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRectRotaGraphF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0641(float arg0, float arg1, int arg2, int arg3, int arg4, int arg5, double arg6, double arg7, int arg8, int arg9, int arg10, int arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRectRotaGraph2F", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0642(float arg0, float arg1, int arg2, int arg3, int arg4, int arg5, float arg6, float arg7, double arg8, double arg9, int arg10, int arg11, int arg12, int arg13);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRectRotaGraph3F", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0643(float arg0, float arg1, int arg2, int arg3, int arg4, int arg5, float arg6, float arg7, double arg8, double arg9, double arg10, int arg11, int arg12, int arg13, int arg14);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRectRotaGraphFastF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0644(float arg0, float arg1, int arg2, int arg3, int arg4, int arg5, float arg6, float arg7, int arg8, int arg9, int arg10, int arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRectRotaGraphFast2F", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0645(float arg0, float arg1, int arg2, int arg3, int arg4, int arg5, float arg6, float arg7, float arg8, float arg9, int arg10, int arg11, int arg12, int arg13);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRectRotaGraphFast3F", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0646(float arg0, float arg1, int arg2, int arg3, int arg4, int arg5, float arg6, float arg7, float arg8, float arg9, float arg10, int arg11, int arg12, int arg13, int arg14);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRectModiGraphF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0647(float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6, float arg7, int arg8, int arg9, int arg10, int arg11, int arg12, int arg13);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawBlendGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0648(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawBlendGraphF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0649(float arg0, float arg1, int arg2, int arg3, int arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawBlendGraphPos", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0650(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawCircleGauge", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0651(int arg0, int arg1, double arg2, int arg3, double arg4, double arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawCircleGaugeF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0652(float arg0, float arg1, double arg2, int arg3, double arg4, double arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawGraphToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0653(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawTurnGraphToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0654(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawReverseGraphToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0655(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendGraphToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0656(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaGraphToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0657(int arg0, int arg1, double arg2, double arg3, int arg4, int arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaGraph2ToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0658(int arg0, int arg1, int arg2, int arg3, double arg4, double arg5, int arg6, int arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaGraph3ToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0659(int arg0, int arg1, int arg2, int arg3, double arg4, double arg5, double arg6, int arg7, int arg8, int arg9, int arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaGraphFastToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0660(int arg0, int arg1, float arg2, float arg3, int arg4, int arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaGraphFast2ToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0661(int arg0, int arg1, int arg2, int arg3, float arg4, float arg5, int arg6, int arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaGraphFast3ToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0662(int arg0, int arg1, int arg2, int arg3, float arg4, float arg5, float arg6, int arg7, int arg8, int arg9, int arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawModiGraphToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0663(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawBoxToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0664(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawCircleToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0665(int arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawTriangleToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0666(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawQuadrangleToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0667(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRoundRectToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0668(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygon", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0669([In, MarshalAs(UnmanagedType.LPArray)] VERTEX[] arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygon2D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0670([In, MarshalAs(UnmanagedType.LPArray)] VERTEX2D[] arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygon3D__1", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0671([In, MarshalAs(UnmanagedType.LPArray)] VERTEX3D[] arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygonIndexed2D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0672([In, MarshalAs(UnmanagedType.LPArray)] VERTEX2D[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] ushort[] arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygon32bitIndexed2D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0673([In, MarshalAs(UnmanagedType.LPArray)] VERTEX2D[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] uint[] arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygonIndexed3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0674([In, MarshalAs(UnmanagedType.LPArray)] VERTEX3D[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] ushort[] arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygon32bitIndexed3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0675([In, MarshalAs(UnmanagedType.LPArray)] VERTEX3D[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] uint[] arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygonIndexed3DBase", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0676([In, MarshalAs(UnmanagedType.LPArray)] VERTEX_3D[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] ushort[] arg2, int arg3, int arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygon32bitIndexed3DBase", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0677([In, MarshalAs(UnmanagedType.LPArray)] VERTEX_3D[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] uint[] arg2, int arg3, int arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygon3DBase", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0678([In, MarshalAs(UnmanagedType.LPArray)] VERTEX_3D[] arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygon3D__2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0679([In, MarshalAs(UnmanagedType.LPArray)] VERTEX_3D[] arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygon3D2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0680([In, MarshalAs(UnmanagedType.LPArray)] VERTEX_3D[] arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygonBase", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0681([In, MarshalAs(UnmanagedType.LPArray)] VERTEX[] arg0, int arg1, int arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitive2D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0682([In, MarshalAs(UnmanagedType.LPArray)] VERTEX2D[] arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitive3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0683([In, MarshalAs(UnmanagedType.LPArray)] VERTEX3D[] arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitiveIndexed2D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0684([In, MarshalAs(UnmanagedType.LPArray)] VERTEX2D[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] ushort[] arg2, int arg3, int arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitive32bitIndexed2D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0685([In, MarshalAs(UnmanagedType.LPArray)] VERTEX2D[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] uint[] arg2, int arg3, int arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitiveIndexed3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0686([In, MarshalAs(UnmanagedType.LPArray)] VERTEX3D[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] ushort[] arg2, int arg3, int arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitive32bitIndexed3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0687([In, MarshalAs(UnmanagedType.LPArray)] VERTEX3D[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] uint[] arg2, int arg3, int arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygon3D_UseVertexBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0688(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitive3D_UseVertexBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0689(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitive3D_UseVertexBuffer2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0690(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygonIndexed3D_UseVertexBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0691(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitiveIndexed3D_UseVertexBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0692(int arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitiveIndexed3D_UseVertexBuffer2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0693(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawGraph3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0694(float arg0, float arg1, float arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendGraph3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0695(float arg0, float arg1, float arg2, double arg3, double arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaGraph3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0696(float arg0, float arg1, float arg2, double arg3, double arg4, int arg5, int arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRota2Graph3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0697(float arg0, float arg1, float arg2, float arg3, float arg4, double arg5, double arg6, double arg7, int arg8, int arg9, int arg10, int arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawModiBillboard3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0698(VECTOR arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6, float arg7, float arg8, int arg9, int arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawBillboard3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0699(VECTOR arg0, float arg1, float arg2, float arg3, float arg4, int arg5, int arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRectBillboard3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0700(VECTOR arg0, int arg1, int arg2, int arg3, int arg4, float arg5, float arg6, float arg7, float arg8, int arg9, int arg10, int arg11, int arg12);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDrawMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0701(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0702();

    [DllImport(LibraryName, EntryPoint = "dxn_SetDrawBlendMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0703(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawBlendMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0704(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDrawCustomBlendMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0705(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawCustomBlendMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0706(nint arg0, nint arg1, nint arg2, nint arg3, nint arg4, nint arg5, nint arg6, nint arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDrawAlphaTest", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0707(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawAlphaTest", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0708(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetBlendGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0709(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetBlendGraphParam", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0710(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetBlendGraphPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0711(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetBlendGraphPositionMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0712(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDrawBright", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0713(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawBright", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0714(nint arg0, nint arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDrawAddColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0715(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawAddColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0716(nint arg0, nint arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWriteAlphaChannelFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0717(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetWriteAlphaChannelFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0718();

    [DllImport(LibraryName, EntryPoint = "dxn_CheckSeparateAlphaBlendEnable", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0719();

    [DllImport(LibraryName, EntryPoint = "dxn_SetIgnoreDrawGraphColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0720(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetIgnoreDrawGraphColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0721();

    [DllImport(LibraryName, EntryPoint = "dxn_SetMaxAnisotropy", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0722(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMaxAnisotropy", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0723();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseLarge3DPositionSupport", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0724(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseZBufferFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0725(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWriteZBufferFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0726(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetZBufferCmpType", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0727(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetZBias", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0728(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseZBuffer3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0729(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWriteZBuffer3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0730(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetZBufferCmpType3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0731(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetZBias3D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0732(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDrawZ", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0733(float arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseReversedZ", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0734(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDrawArea", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0735(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawArea", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0736(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDrawAreaFull", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0737();

    [DllImport(LibraryName, EntryPoint = "dxn_SetDraw3DScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0738(float arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetRestoreShredPoint", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0739(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetRestoreGraphCallback", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0740(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_RunRestoreShred", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0741();

    [DllImport(LibraryName, EntryPoint = "dxn_SetGraphicsDeviceRestoreCallbackFunction", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0742(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetGraphicsDeviceLostCallbackFunction", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0743(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetTransformTo2D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0744(in MATRIX arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetTransformTo2DD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0745(in MATRIX_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ResetTransformTo2D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0746();

    [DllImport(LibraryName, EntryPoint = "dxn_SetTransformToWorld", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0747(in MATRIX arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetTransformToWorldD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0748(in MATRIX_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTransformToWorldMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0749(out MATRIX arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTransformToWorldMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0750(out MATRIX_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetTransformToView", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0751(in MATRIX arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetTransformToViewD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0752(in MATRIX_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTransformToViewMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0753(out MATRIX arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTransformToViewMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0754(out MATRIX_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetTransformToProjection", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0755(in MATRIX arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetTransformToProjectionD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0756(in MATRIX_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTransformToProjectionMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0757(out MATRIX arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTransformToProjectionMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0758(out MATRIX_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetTransformToViewport", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0759(in MATRIX arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetTransformToViewportD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0760(in MATRIX_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTransformToViewportMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0761(out MATRIX arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTransformToViewportMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0762(out MATRIX_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTransformToAPIViewportMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0763(out MATRIX arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTransformToAPIViewportMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0764(out MATRIX_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDefTransformMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0765();

    [DllImport(LibraryName, EntryPoint = "dxn_GetTransformPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0766(out VECTOR arg0, out float arg1, out float arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTransformPositionD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0767(out VECTOR_D arg0, out double arg1, out double arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetBillboardPixelSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_0768(VECTOR arg0, float arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetBillboardPixelSizeD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_0769(VECTOR_D arg0, double arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvWorldPosToViewPos", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_0770(VECTOR arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvWorldPosToViewPosD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Native_0771(VECTOR_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvWorldPosToScreenPos", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_0772(VECTOR arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvWorldPosToScreenPosD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Native_0773(VECTOR_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvWorldPosToScreenPosPlusW", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern FLOAT4 Native_0774(VECTOR arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvWorldPosToScreenPosPlusWD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern DOUBLE4 Native_0775(VECTOR_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvScreenPosToWorldPos", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_0776(VECTOR arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvScreenPosToWorldPosD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Native_0777(VECTOR_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvScreenPosToWorldPos_ZLinear", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_0778(VECTOR arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvScreenPosToWorldPos_ZLinearD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Native_0779(VECTOR_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseCullingFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0780(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseBackCulling", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0781(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseBackCulling", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0782();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseRightHandClippingProcess", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0783(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseRightHandClippingProcess", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0784();

    [DllImport(LibraryName, EntryPoint = "dxn_SetTextureAddressMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0785(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetTextureAddressModeUV", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0786(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetTextureAddressTransform", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0787(float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_SetTextureAddressTransformMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0788(MATRIX arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ResetTextureAddressTransform", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0789();

    [DllImport(LibraryName, EntryPoint = "dxn_SetFogEnable", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0790(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFogEnable", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0791();

    [DllImport(LibraryName, EntryPoint = "dxn_SetFogMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0792(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFogMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0793();

    [DllImport(LibraryName, EntryPoint = "dxn_SetFogColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0794(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFogColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0795(nint arg0, nint arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetFogStartEnd", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0796(float arg0, float arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFogStartEnd", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0797(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetFogDensity", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0798(float arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFogDensity", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_0799();

    [DllImport(LibraryName, EntryPoint = "dxn_SetVerticalFogEnable", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0800(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetVerticalFogEnable", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0801();

    [DllImport(LibraryName, EntryPoint = "dxn_SetVerticalFogMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0802(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetVerticalFogMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0803();

    [DllImport(LibraryName, EntryPoint = "dxn_SetVerticalFogColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0804(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetVerticalFogColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0805(nint arg0, nint arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetVerticalFogStartEnd", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0806(float arg0, float arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetVerticalFogStartEnd", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0807(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetVerticalFogDensity", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0808(float arg0, float arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetVerticalFogDensity", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0809(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetPixel", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern uint Native_0810(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetPixelDX", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern uint Native_0811(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetPixelF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_0812(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetBackgroundColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0813(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetBackgroundColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0814(nint arg0, nint arg1, nint arg2, nint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawScreenGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0815(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_BltDrawValidGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0816(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_ScreenFlip", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0817();

    [DllImport(LibraryName, EntryPoint = "dxn_ScreenCopy", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0818();

    [DllImport(LibraryName, EntryPoint = "dxn_WaitVSync", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0819(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ClearDrawScreen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0820(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ClearDrawScreenZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0821(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ClsDrawScreen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0822();

    [DllImport(LibraryName, EntryPoint = "dxn_SetDrawScreen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0823(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawScreen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0824();

    [DllImport(LibraryName, EntryPoint = "dxn_GetActiveGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0825();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseSetDrawScreenSettingReset", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0826(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseSetDrawScreenSettingReset", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0827();

    [DllImport(LibraryName, EntryPoint = "dxn_SetDrawZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0828(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetGraphMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0829(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUserScreenImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0830(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetFullScreenResolutionMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0831(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFullScreenResolutionMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0832(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseFullScreenResolutionMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0833();

    [DllImport(LibraryName, EntryPoint = "dxn_SetFullScreenScalingMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0834(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetEmulation320x240", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0835(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetZBufferSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0836(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetZBufferBitDepth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0837(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWaitVSyncFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0838(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetWaitVSyncFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0839();

    [DllImport(LibraryName, EntryPoint = "dxn_SetFullSceneAntiAliasingMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0840(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetGraphDisplayArea", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0841(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_SetChangeScreenModeGraphicsSystemResetFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0842(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetScreenState", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0843(nint arg0, nint arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawScreenSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0844(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetScreenBitDepth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0845();

    [DllImport(LibraryName, EntryPoint = "dxn_GetColorBitDepth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0846();

    [DllImport(LibraryName, EntryPoint = "dxn_GetChangeDisplayFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0847();

    [DllImport(LibraryName, EntryPoint = "dxn_GetVideoMemorySize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0848(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetVideoMemorySizeEx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0849(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetRefreshRate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0850();

    [DllImport(LibraryName, EntryPoint = "dxn_GetDisplayNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0851();

    [DllImport(LibraryName, EntryPoint = "dxn_GetDisplayInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0852(int arg0, nint arg1, nint arg2, nint arg3, nint arg4, nint arg5, nint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDisplayModeNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0853(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDisplayMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern DISPLAYMODEDATA Native_0854(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFullScreenUseDisplayMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern DISPLAYMODEDATA Native_0855();

    [DllImport(LibraryName, EntryPoint = "dxn_GetDisplayMaxResolution", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0856(nint arg0, nint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDispColorData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0857();

    [DllImport(LibraryName, EntryPoint = "dxn_GetMultiDrawScreenNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0858();

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawFloatCoordType", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0859();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseNormalDrawShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0860(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseSoftwareRenderModeFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0861(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetNotUse3DFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0862(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUse3DFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0863(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUse3DFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0864();

    [DllImport(LibraryName, EntryPoint = "dxn_SetScreenMemToVramFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0865(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetScreenMemToSystemMemFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0866();

    [DllImport(LibraryName, EntryPoint = "dxn_SetWindowDrawRect", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0867(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_RestoreGraphSystem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0868();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseHardwareVertexProcessing", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0869(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUsePixelLighting", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0870(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseOldDrawModiGraphCodeFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0871(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseVramFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0872(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseVramFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0873();

    [DllImport(LibraryName, EntryPoint = "dxn_SetBasicBlendFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0874(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseBasicGraphDraw3DDeviceMethodFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0875(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseDisplayIndex", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0876(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_RenderVertex", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0877();

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawCallCount", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0878();

    [DllImport(LibraryName, EntryPoint = "dxn_GetFPS", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_0879();

    [DllImport(LibraryName, EntryPoint = "dxn_SaveDrawScreen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0880(int arg0, int arg1, int arg2, int arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, int arg5, int arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveDrawScreenWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0881(int arg0, int arg1, int arg2, int arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, nuint arg5, int arg6, int arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveDrawScreenToBMP", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0882(int arg0, int arg1, int arg2, int arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveDrawScreenToBMPWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0883(int arg0, int arg1, int arg2, int arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, nuint arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveDrawScreenToDDS", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0884(int arg0, int arg1, int arg2, int arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveDrawScreenToDDSWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0885(int arg0, int arg1, int arg2, int arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, nuint arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveDrawScreenToJPEG", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0886(int arg0, int arg1, int arg2, int arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveDrawScreenToJPEGWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0887(int arg0, int arg1, int arg2, int arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, nuint arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveDrawScreenToPNG", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0888(int arg0, int arg1, int arg2, int arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveDrawScreenToPNGWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0889(int arg0, int arg1, int arg2, int arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, nuint arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveDrawValidGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0890(int arg0, int arg1, int arg2, int arg3, int arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5, int arg6, int arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveDrawValidGraphWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0891(int arg0, int arg1, int arg2, int arg3, int arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5, nuint arg6, int arg7, int arg8, int arg9, int arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveDrawValidGraphToBMP", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0892(int arg0, int arg1, int arg2, int arg3, int arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveDrawValidGraphToBMPWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0893(int arg0, int arg1, int arg2, int arg3, int arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5, nuint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveDrawValidGraphToDDS", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0894(int arg0, int arg1, int arg2, int arg3, int arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveDrawValidGraphToDDSWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0895(int arg0, int arg1, int arg2, int arg3, int arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5, nuint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveDrawValidGraphToJPEG", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0896(int arg0, int arg1, int arg2, int arg3, int arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveDrawValidGraphToJPEGWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0897(int arg0, int arg1, int arg2, int arg3, int arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5, nuint arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveDrawValidGraphToPNG", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0898(int arg0, int arg1, int arg2, int arg3, int arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveDrawValidGraphToPNGWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0899(int arg0, int arg1, int arg2, int arg3, int arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5, nuint arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateVertexBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0900(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteVertexBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0901(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_InitVertexBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0902();

    [DllImport(LibraryName, EntryPoint = "dxn_SetVertexBufferData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0903(int arg0, nint arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_SetVertexBufferData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0903(int arg0, [MarshalAs(UnmanagedType.LPArray)] byte[] arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetBufferVertexBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0904(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_UpdateVertexBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0905(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateIndexBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0906(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteIndexBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0907(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_InitIndexBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0908();

    [DllImport(LibraryName, EntryPoint = "dxn_SetIndexBufferData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0909(int arg0, nint arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_SetIndexBufferData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0909(int arg0, [MarshalAs(UnmanagedType.LPArray)] byte[] arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_SetIndexBufferData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0909(int arg0, [MarshalAs(UnmanagedType.LPArray)] ushort[] arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_SetIndexBufferData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0909(int arg0, [MarshalAs(UnmanagedType.LPArray)] uint[] arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetBufferIndexBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0910(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_UpdateIndexBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0911(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMaxPrimitiveCount", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0912();

    [DllImport(LibraryName, EntryPoint = "dxn_GetMaxVertexIndex", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0913();

    [DllImport(LibraryName, EntryPoint = "dxn_GetValidShaderVersion", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0914();

    [DllImport(LibraryName, EntryPoint = "dxn_LoadVertexShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0915([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadVertexShaderWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0916([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadGeometryShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0917([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadGeometryShaderWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0918([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadPixelShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0919([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadPixelShaderWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0920([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadVertexShaderFromMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0921(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadGeometryShaderFromMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0922(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadPixelShaderFromMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0923(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0924(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_InitShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0925();

    [DllImport(LibraryName, EntryPoint = "dxn_GetConstIndexToShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0926([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetConstIndexToShaderWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0927([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetConstCountToShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0928([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetConstCountToShaderWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0929([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetConstDefaultParamFToShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0930([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetConstDefaultParamFToShaderWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_0931([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetVSConstSF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0932(int arg0, float arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetVSConstF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0933(int arg0, FLOAT4 arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetVSConstFMtx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0934(int arg0, MATRIX arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetVSConstFMtxT", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0935(int arg0, MATRIX arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetVSConstSI", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0936(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetVSConstI", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0937(int arg0, INT4 arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetVSConstB", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0938(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetVSConstSFArray", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0939(int arg0, [In, MarshalAs(UnmanagedType.LPArray)] float[] arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetVSConstFArray", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0940(int arg0, [In, MarshalAs(UnmanagedType.LPArray)] FLOAT4[] arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetVSConstFMtxArray", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0941(int arg0, [In, MarshalAs(UnmanagedType.LPArray)] MATRIX[] arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetVSConstFMtxTArray", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0942(int arg0, [In, MarshalAs(UnmanagedType.LPArray)] MATRIX[] arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetVSConstSIArray", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0943(int arg0, [In, MarshalAs(UnmanagedType.LPArray)] int[] arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetVSConstIArray", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0944(int arg0, [In, MarshalAs(UnmanagedType.LPArray)] INT4[] arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetVSConstBArray", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0945(int arg0, [In, MarshalAs(UnmanagedType.LPArray)] int[] arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_ResetVSConstF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0946(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ResetVSConstI", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0947(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ResetVSConstB", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0948(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetPSConstSF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0949(int arg0, float arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetPSConstF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0950(int arg0, FLOAT4 arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetPSConstFMtx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0951(int arg0, MATRIX arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetPSConstFMtxT", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0952(int arg0, MATRIX arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetPSConstSI", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0953(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetPSConstI", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0954(int arg0, INT4 arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetPSConstB", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0955(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetPSConstSFArray", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0956(int arg0, [In, MarshalAs(UnmanagedType.LPArray)] float[] arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetPSConstFArray", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0957(int arg0, [In, MarshalAs(UnmanagedType.LPArray)] FLOAT4[] arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetPSConstFMtxArray", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0958(int arg0, [In, MarshalAs(UnmanagedType.LPArray)] MATRIX[] arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetPSConstFMtxTArray", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0959(int arg0, [In, MarshalAs(UnmanagedType.LPArray)] MATRIX[] arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetPSConstSIArray", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0960(int arg0, [In, MarshalAs(UnmanagedType.LPArray)] int[] arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetPSConstIArray", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0961(int arg0, [In, MarshalAs(UnmanagedType.LPArray)] INT4[] arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetPSConstBArray", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0962(int arg0, [In, MarshalAs(UnmanagedType.LPArray)] int[] arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_ResetPSConstF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0963(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ResetPSConstI", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0964(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ResetPSConstB", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0965(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetRenderTargetToShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0966(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseTextureToShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0967(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseVertexShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0968(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseGeometryShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0969(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUsePixelShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0970(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CalcPolygonBinormalAndTangentsToShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0971([In, Out, MarshalAs(UnmanagedType.LPArray)] VERTEX3DSHADER[] arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CalcPolygonIndexedBinormalAndTangentsToShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0972([In, Out, MarshalAs(UnmanagedType.LPArray)] VERTEX3DSHADER[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] ushort[] arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CalcPolygon32bitIndexedBinormalAndTangentsToShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0973([In, Out, MarshalAs(UnmanagedType.LPArray)] VERTEX3DSHADER[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] uint[] arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawBillboard3DToShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0974(VECTOR arg0, float arg1, float arg2, float arg3, float arg4, int arg5, int arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygon2DToShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0975([In, MarshalAs(UnmanagedType.LPArray)] VERTEX2DSHADER[] arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygon3DToShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0976([In, MarshalAs(UnmanagedType.LPArray)] VERTEX3DSHADER[] arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygonIndexed2DToShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0977([In, MarshalAs(UnmanagedType.LPArray)] VERTEX2DSHADER[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] ushort[] arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygon32bitIndexed2DToShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0978([In, MarshalAs(UnmanagedType.LPArray)] VERTEX2DSHADER[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] uint[] arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygonIndexed3DToShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0979([In, MarshalAs(UnmanagedType.LPArray)] VERTEX3DSHADER[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] ushort[] arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygon32bitIndexed3DToShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0980([In, MarshalAs(UnmanagedType.LPArray)] VERTEX3DSHADER[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] uint[] arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitive2DToShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0981([In, MarshalAs(UnmanagedType.LPArray)] VERTEX2DSHADER[] arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitive3DToShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0982([In, MarshalAs(UnmanagedType.LPArray)] VERTEX3DSHADER[] arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitiveIndexed2DToShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0983([In, MarshalAs(UnmanagedType.LPArray)] VERTEX2DSHADER[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] ushort[] arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitive32bitIndexed2DToShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0984([In, MarshalAs(UnmanagedType.LPArray)] VERTEX2DSHADER[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] uint[] arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitiveIndexed3DToShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0985([In, MarshalAs(UnmanagedType.LPArray)] VERTEX3DSHADER[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] ushort[] arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitive32bitIndexed3DToShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0986([In, MarshalAs(UnmanagedType.LPArray)] VERTEX3DSHADER[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] uint[] arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygon2DToShader2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0987([In, MarshalAs(UnmanagedType.LPArray)] VERTEX2D[] arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygon3DToShader2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0988([In, MarshalAs(UnmanagedType.LPArray)] VERTEX3D[] arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygonIndexed2DToShader2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0989([In, MarshalAs(UnmanagedType.LPArray)] VERTEX2D[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] ushort[] arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygon32bitIndexed2DToShader2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0990([In, MarshalAs(UnmanagedType.LPArray)] VERTEX2D[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] uint[] arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygonIndexed3DToShader2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0991([In, MarshalAs(UnmanagedType.LPArray)] VERTEX3D[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] ushort[] arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygon32bitIndexed3DToShader2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0992([In, MarshalAs(UnmanagedType.LPArray)] VERTEX3D[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] uint[] arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitive2DToShader2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0993([In, MarshalAs(UnmanagedType.LPArray)] VERTEX2D[] arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitive3DToShader2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0994([In, MarshalAs(UnmanagedType.LPArray)] VERTEX3D[] arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitiveIndexed2DToShader2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0995([In, MarshalAs(UnmanagedType.LPArray)] VERTEX2D[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] ushort[] arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitive32bitIndexed2DToShader2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0996([In, MarshalAs(UnmanagedType.LPArray)] VERTEX2D[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] uint[] arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitiveIndexed3DToShader2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0997([In, MarshalAs(UnmanagedType.LPArray)] VERTEX3D[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] ushort[] arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitive32bitIndexed3DToShader2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0998([In, MarshalAs(UnmanagedType.LPArray)] VERTEX3D[] arg0, int arg1, [In, MarshalAs(UnmanagedType.LPArray)] uint[] arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygon3DToShader_UseVertexBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_0999(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPolygonIndexed3DToShader_UseVertexBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1000(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitive3DToShader_UseVertexBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1001(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitive3DToShader_UseVertexBuffer2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1002(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitiveIndexed3DToShader_UseVertexBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1003(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPrimitiveIndexed3DToShader_UseVertexBuffer2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1004(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_InitShaderConstantBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1005();

    [DllImport(LibraryName, EntryPoint = "dxn_CreateShaderConstantBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1006(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteShaderConstantBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1007(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetBufferShaderConstantBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_1008(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_UpdateShaderConstantBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1009(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetShaderConstantBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1010(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetGraphFilterBltBlendMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1011(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetGraphBlendScalingFilterMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1012(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GraphFilter", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1013(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GraphFilterBlt", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1014(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GraphFilterRectBlt", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1015(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_GraphBlend", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1016(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GraphBlendBlt", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1017(int arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_GraphBlendRectBlt", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1018(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8, int arg9, int arg10, int arg11, int arg12);

    [DllImport(LibraryName, EntryPoint = "dxn_GraphBlendRectBlt2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1019(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8, int arg9, int arg10, int arg11, int arg12, int arg13, int arg14);

    [DllImport(LibraryName, EntryPoint = "dxn_PlayMovie", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1020([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_PlayMovieWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1021([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMovieImageSize_File", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1022([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nint arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMovieImageSize_File_WithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1023([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, nint arg2, nint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMovieImageSize_Mem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1024(nint arg0, int arg1, nint arg2, nint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_OpenMovieToGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1025([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_OpenMovieToGraphWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1026([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_PlayMovieToGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1027(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_PauseMovieToGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1028(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_AddMovieFrameToGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1029(int arg0, uint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SeekMovieToGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1030(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetPlaySpeedRateMovieToGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1031(int arg0, double arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMovieStateToGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1032(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMovieVolumeToGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1033(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMovieVolumeToGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1034(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ChangeMovieVolumeToGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1035(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMovieVolumeToGraph2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1036(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMovieBaseImageToGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_1037(int arg0, nint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMovieTotalFrameToGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1038(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_TellMovieToGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1039(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_TellMovieToGraphToFrame", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1040(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SeekMovieToGraphToFrame", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1041(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetOneFrameTimeMovieToGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern long Native_1042(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetLastUpdateTimeMovieToGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1043(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_UpdateMovieToGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1044(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMovieRightImageAlphaFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1045(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMovieColorA8R8G8B8Flag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1046(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMovieUseYUVFormatSurfaceFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1047(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetCameraNearFar", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1048(float arg0, float arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetCameraNearFarD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1049(double arg0, double arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetCameraPositionAndTarget_UpVecY", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1050(VECTOR arg0, VECTOR arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetCameraPositionAndTarget_UpVecYD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1051(VECTOR_D arg0, VECTOR_D arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetCameraPositionAndTargetAndUpVec", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1052(VECTOR arg0, VECTOR arg1, VECTOR arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetCameraPositionAndTargetAndUpVecD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1053(VECTOR_D arg0, VECTOR_D arg1, VECTOR_D arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetCameraPositionAndAngle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1054(VECTOR arg0, float arg1, float arg2, float arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_SetCameraPositionAndAngleD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1055(VECTOR_D arg0, double arg1, double arg2, double arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_SetCameraViewMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1056(MATRIX arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetCameraViewMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1057(MATRIX_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetCameraScreenCenter", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1058(float arg0, float arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetCameraScreenCenterD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1059(double arg0, double arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetupCamera_Perspective", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1060(float arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetupCamera_PerspectiveD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1061(double arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetupCamera_Ortho", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1062(float arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetupCamera_OrthoD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1063(double arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetupCamera_ProjectionMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1064(MATRIX arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetupCamera_ProjectionMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1065(MATRIX_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetCameraDotAspect", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1066(float arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetCameraDotAspectD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1067(double arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckCameraViewClip", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1068(VECTOR arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckCameraViewClipD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1069(VECTOR_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckCameraViewClip_Dir", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1070(VECTOR arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckCameraViewClip_DirD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1071(VECTOR_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckCameraViewClip_Box", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1072(VECTOR arg0, VECTOR arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckCameraViewClip_BoxD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1073(VECTOR_D arg0, VECTOR_D arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraNear", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1074();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraNearD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_1075();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraFar", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1076();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraFarD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_1077();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_1078();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraPositionD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Native_1079();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraTarget", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_1080();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraTargetD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Native_1081();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraUpVector", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_1082();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraUpVectorD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Native_1083();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraDownVector", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_1084();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraDownVectorD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Native_1085();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraRightVector", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_1086();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraRightVectorD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Native_1087();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraLeftVector", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_1088();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraLeftVectorD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Native_1089();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraFrontVector", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_1090();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraFrontVectorD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Native_1091();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraBackVector", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_1092();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraBackVectorD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Native_1093();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraAngleHRotate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1094();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraAngleHRotateD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_1095();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraAngleVRotate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1096();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraAngleVRotateD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_1097();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraAngleTRotate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1098();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraAngleTRotateD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_1099();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraViewMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_1100();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraViewMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_1101();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraBillboardMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_1102();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraBillboardMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_1103();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraScreenCenter", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1104(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraScreenCenterD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1105(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraFov", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1106();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraFovD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_1107();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1108();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraSizeD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_1109();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraProjectionMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_1110();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraProjectionMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_1111();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraDotAspect", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1112();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraDotAspectD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_1113();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraViewportMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_1114();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraViewportMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_1115();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraAPIViewportMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_1116();

    [DllImport(LibraryName, EntryPoint = "dxn_GetCameraAPIViewportMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_1117();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseLighting", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1118(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMaterialUseVertDifColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1119(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMaterialUseVertSpcColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1120(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMaterialParam", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1121(MATERIALPARAM arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseSpecular", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1122(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetGlobalAmbientLight", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1123(COLOR_F arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseLightAngleAttenuation", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1124(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseHalfLambertLighting", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1125(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ChangeLightTypeDir", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1126(VECTOR arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ChangeLightTypeSpot", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1127(VECTOR arg0, VECTOR arg1, float arg2, float arg3, float arg4, float arg5, float arg6, float arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_ChangeLightTypePoint", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1128(VECTOR arg0, float arg1, float arg2, float arg3, float arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_GetLightType", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1129();

    [DllImport(LibraryName, EntryPoint = "dxn_SetLightEnable", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1130(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetLightEnable", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1131();

    [DllImport(LibraryName, EntryPoint = "dxn_SetLightDifColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1132(COLOR_F arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetLightDifColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_1133();

    [DllImport(LibraryName, EntryPoint = "dxn_SetLightSpcColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1134(COLOR_F arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetLightSpcColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_1135();

    [DllImport(LibraryName, EntryPoint = "dxn_SetLightAmbColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1136(COLOR_F arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetLightAmbColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_1137();

    [DllImport(LibraryName, EntryPoint = "dxn_SetLightDirection", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1138(VECTOR arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetLightDirection", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_1139();

    [DllImport(LibraryName, EntryPoint = "dxn_SetLightPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1140(VECTOR arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetLightPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_1141();

    [DllImport(LibraryName, EntryPoint = "dxn_SetLightRangeAtten", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1142(float arg0, float arg1, float arg2, float arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetLightRangeAtten", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1143(nint arg0, nint arg1, nint arg2, nint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_SetLightAngle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1144(float arg0, float arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetLightAngle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1145(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetLightUseShadowMap", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1146(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDirLightHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1147(VECTOR arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateSpotLightHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1148(VECTOR arg0, VECTOR arg1, float arg2, float arg3, float arg4, float arg5, float arg6, float arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_CreatePointLightHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1149(VECTOR arg0, float arg1, float arg2, float arg3, float arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteLightHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1150(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteLightHandleAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1151();

    [DllImport(LibraryName, EntryPoint = "dxn_SetLightTypeHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1152(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetLightEnableHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1153(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetLightDifColorHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1154(int arg0, COLOR_F arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetLightSpcColorHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1155(int arg0, COLOR_F arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetLightAmbColorHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1156(int arg0, COLOR_F arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetLightDirectionHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1157(int arg0, VECTOR arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetLightPositionHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1158(int arg0, VECTOR arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetLightRangeAttenHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1159(int arg0, float arg1, float arg2, float arg3, float arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_SetLightAngleHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1160(int arg0, float arg1, float arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetLightUseShadowMapHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1161(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetLightTypeHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1162(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetLightEnableHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1163(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetLightDifColorHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_1164(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetLightSpcColorHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_1165(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetLightAmbColorHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_1166(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetLightDirectionHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_1167(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetLightPositionHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_1168(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetLightRangeAttenHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1169(int arg0, nint arg1, nint arg2, nint arg3, nint arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_GetLightAngleHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1170(int arg0, nint arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetEnableLightHandleNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1171();

    [DllImport(LibraryName, EntryPoint = "dxn_GetEnableLightHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1172(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetTexFormatIndex", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1173(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateMaskScreen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1174();

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteMaskScreen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1175();

    [DllImport(LibraryName, EntryPoint = "dxn_DrawMaskToDirectData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1176(int arg0, int arg1, int arg2, int arg3, nint arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFillMaskToDirectData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1177(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, nint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseMaskScreenFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1178(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseMaskScreenFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1179();

    [DllImport(LibraryName, EntryPoint = "dxn_FillMaskScreen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1180(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMaskScreenGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1181(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMaskScreenGraphUseChannel", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1182(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_InitMask", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1183();

    [DllImport(LibraryName, EntryPoint = "dxn_MakeMask", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1184(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMaskSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1185(nint arg0, nint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMaskBaseImageInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1186(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDataToMask", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1187(int arg0, int arg1, nint arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteMask", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1188(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GraphImageBltToMask", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1189(nint arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadMask", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1190([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadMaskWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1191([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadDivMask", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1192([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2, int arg3, int arg4, int arg5, nint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadDivMaskWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1193([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3, int arg4, int arg5, int arg6, nint arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateMaskFromMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1194(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDivMaskFromMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1195(nint arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, nint arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawMask", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1196(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFormatStringMask", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1197(int arg0, int arg1, int arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFormatStringMaskToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1198(int arg0, int arg1, int arg2, int arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawStringMask", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1199(int arg0, int arg1, int arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawNStringMask", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1200(int arg0, int arg1, int arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3, nuint arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawStringMaskToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1201(int arg0, int arg1, int arg2, int arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawNStringMaskToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1202(int arg0, int arg1, int arg2, int arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, nuint arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFillMask", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1203(int arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMaskReverseEffectFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1204(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMaskScreenData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1205(int arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMaskUseFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1206();

    [DllImport(LibraryName, EntryPoint = "dxn_EnumFontName", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1207(nint arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_EnumFontNameEx", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1208(nint arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_EnumFontNameEx2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1209(nint arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_EnumFontNameEx2WithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1210(nint arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckFontName", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1211([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckFontNameWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1212([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_InitFontToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1213();

    [DllImport(LibraryName, EntryPoint = "dxn_CreateFontToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1214([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateFontToHandleWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1215([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadFontDataToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1216([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadFontDataToHandleWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1217([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadFontDataFromMemToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1218(nint arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetFontSpaceToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1219(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetFontLineSpaceToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1220(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetFontCharCodeFormatToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1221(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteFontToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1222(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetFontLostFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1223(int arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_AddFontImageToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1224(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_AddFontImageToHandleWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1225(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2, int arg3, int arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_SubFontImageToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1226(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SubFontImageToHandleWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1227(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_AddSubstitutionFontToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1228(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_SubSubstitutionFontToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1229(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ChangeFont", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1230([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ChangeFontWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1231([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_ChangeFontFromHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1232(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ChangeFontType", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1233(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontName", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_1234();

    [DllImport(LibraryName, EntryPoint = "dxn_SetFontSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1235(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1236();

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontEdgeSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1237();

    [DllImport(LibraryName, EntryPoint = "dxn_SetFontThickness", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1238(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetFontSpace", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1239(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontSpace", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1240();

    [DllImport(LibraryName, EntryPoint = "dxn_SetFontLineSpace", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1241(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontLineSpace", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1242();

    [DllImport(LibraryName, EntryPoint = "dxn_SetFontCharCodeFormat", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1243(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDefaultFontState", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1244([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDefaultFontStateWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1245([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDefaultFontHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1246();

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontMaxCacheCharNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1247();

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontMaxWidth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1248();

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontAscent", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1249();

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawStringWidth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1250([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawNStringWidth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1251([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawFormatStringWidth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1252([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawExtendStringWidth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1253(double arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawExtendNStringWidth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1254(double arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawExtendFormatStringWidth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1255(double arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawStringSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1256(nint arg0, nint arg1, nint arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawNStringSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1257(nint arg0, nint arg1, nint arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3, nuint arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawFormatStringSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1258(nint arg0, nint arg1, nint arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawExtendStringSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1259(nint arg0, nint arg1, nint arg2, double arg3, double arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawExtendNStringSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1260(nint arg0, nint arg1, nint arg2, double arg3, double arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5, nuint arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawExtendFormatStringSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1261(nint arg0, nint arg1, nint arg2, double arg3, double arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawStringCharInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1262(nint arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawNStringCharInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1263(nint arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawFormatStringCharInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1264(nint arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawExtendStringCharInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1265(nint arg0, nuint arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawExtendNStringCharInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1266(nint arg0, nuint arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, nuint arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawExtendFormatStringCharInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1267(nint arg0, nuint arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawStringKerningPairInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1268([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawStringKerningPairInfoWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1269([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontNameToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_1270(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontMaxCacheCharNumToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1271(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontMaxWidthToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1272(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontAscentToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1273(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontSizeToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1274(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontEdgeSizeToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1275(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontSpaceToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1276(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontLineSpaceToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1277(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontCharInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1278(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nint arg2, nint arg3, nint arg4, nint arg5, nint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontCharInfoWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1279(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2, nint arg3, nint arg4, nint arg5, nint arg6, nint arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawStringWidthToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1280([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawNStringWidthToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1281([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawFormatStringWidthToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1282(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawExtendStringWidthToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1283(double arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawExtendNStringWidthToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1284(double arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawExtendFormatStringWidthToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1285(double arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawStringSizeToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1286(nint arg0, nint arg1, nint arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3, int arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawNStringSizeToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1287(nint arg0, nint arg1, nint arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3, nuint arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawFormatStringSizeToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1288(nint arg0, nint arg1, nint arg2, int arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawExtendStringSizeToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1289(nint arg0, nint arg1, nint arg2, double arg3, double arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5, int arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawExtendNStringSizeToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1290(nint arg0, nint arg1, nint arg2, double arg3, double arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5, nuint arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawExtendFormatStringSizeToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1291(nint arg0, nint arg1, nint arg2, double arg3, double arg4, int arg5, [MarshalAs(UnmanagedType.LPWStr)] string? arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawStringCharInfoToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1292(nint arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawNStringCharInfoToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1293(nint arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawFormatStringCharInfoToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1294(nint arg0, nuint arg1, int arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawExtendStringCharInfoToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1295(nint arg0, nuint arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, int arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawExtendNStringCharInfoToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1296(nint arg0, nuint arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, nuint arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawExtendFormatStringCharInfoToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1297(nint arg0, nuint arg1, double arg2, double arg3, int arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawStringKerningPairInfoToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1298([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawStringKerningPairInfoToHandleWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1299([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, nint arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontStateToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1300(nint arg0, nint arg1, nint arg2, int arg3, nint arg4, nint arg5, nint arg6, nint arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckFontCacheToTextureFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1301(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckFontChacheToTextureFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1302(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckFontHandleValid", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1303(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ClearFontCacheToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1304(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetFontCacheToTextureFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1305(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontCacheToTextureFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1306();

    [DllImport(LibraryName, EntryPoint = "dxn_SetFontChacheToTextureFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1307(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontChacheToTextureFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1308();

    [DllImport(LibraryName, EntryPoint = "dxn_SetFontCacheTextureColorBitDepth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1309(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontCacheTextureColorBitDepth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1310();

    [DllImport(LibraryName, EntryPoint = "dxn_SetFontCacheCharNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1311(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontCacheCharNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1312();

    [DllImport(LibraryName, EntryPoint = "dxn_SetFontCacheUsePremulAlphaFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1313(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontCacheUsePremulAlphaFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1314();

    [DllImport(LibraryName, EntryPoint = "dxn_SetFontUseAdjustSizeFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1315(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontUseAdjustSizeFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1316();

    [DllImport(LibraryName, EntryPoint = "dxn_SetFontOnlyDrawType", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1317(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontOnlyDrawType", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1318();

    [DllImport(LibraryName, EntryPoint = "dxn_SetFontIgnoreLFFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1319(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFontIgnoreLFFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1320();

    [DllImport(LibraryName, EntryPoint = "dxn_FontCacheStringDrawToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1321(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, uint arg3, uint arg4, nint arg5, nint arg6, int arg7, int arg8, nint arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_FontCacheStringDrawToHandleWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1322(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, uint arg4, uint arg5, nint arg6, nint arg7, int arg8, int arg9, nint arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_FontBaseImageBlt", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1323(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nint arg3, nint arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_FontBaseImageBltWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1324(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, nint arg4, nint arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_FontBaseImageBltToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1325(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nint arg3, nint arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_FontBaseImageBltToHandleWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1326(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, nint arg4, nint arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_MultiByteCharCheck", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1327(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1328(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, uint arg3, uint arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawNString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1329(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, uint arg4, uint arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawVString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1330(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, uint arg3, uint arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawNVString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1331(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, uint arg4, uint arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFormatString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1332(int arg0, int arg1, uint arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFormatVString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1333(int arg0, int arg1, uint arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFormatString2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1334(int arg0, int arg1, uint arg2, uint arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFormatVString2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1335(int arg0, int arg1, uint arg2, uint arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1336(int arg0, int arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, uint arg5, uint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendNString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1337(int arg0, int arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, nuint arg5, uint arg6, uint arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendVString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1338(int arg0, int arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, uint arg5, uint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendNVString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1339(int arg0, int arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, nuint arg5, uint arg6, uint arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendFormatString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1340(int arg0, int arg1, double arg2, double arg3, uint arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendFormatVString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1341(int arg0, int arg1, double arg2, double arg3, uint arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendFormatString2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1342(int arg0, int arg1, double arg2, double arg3, uint arg4, uint arg5, [MarshalAs(UnmanagedType.LPWStr)] string? arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendFormatVString2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1343(int arg0, int arg1, double arg2, double arg3, uint arg4, uint arg5, [MarshalAs(UnmanagedType.LPWStr)] string? arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1344(int arg0, int arg1, double arg2, double arg3, double arg4, double arg5, double arg6, uint arg7, uint arg8, int arg9, [MarshalAs(UnmanagedType.LPWStr)] string? arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaNString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1345(int arg0, int arg1, double arg2, double arg3, double arg4, double arg5, double arg6, uint arg7, uint arg8, int arg9, [MarshalAs(UnmanagedType.LPWStr)] string? arg10, nuint arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaFormatString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1346(int arg0, int arg1, double arg2, double arg3, double arg4, double arg5, double arg6, uint arg7, uint arg8, int arg9, [MarshalAs(UnmanagedType.LPWStr)] string? arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawModiString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1347(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, uint arg8, uint arg9, int arg10, [MarshalAs(UnmanagedType.LPWStr)] string? arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawModiNString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1348(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, uint arg8, uint arg9, int arg10, [MarshalAs(UnmanagedType.LPWStr)] string? arg11, nuint arg12);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawModiFormatString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1349(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, uint arg8, uint arg9, int arg10, [MarshalAs(UnmanagedType.LPWStr)] string? arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawStringF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1350(float arg0, float arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, uint arg3, uint arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawNStringF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1351(float arg0, float arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, uint arg4, uint arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawVStringF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1352(float arg0, float arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, uint arg3, uint arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawNVStringF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1353(float arg0, float arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, uint arg4, uint arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFormatStringF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1354(float arg0, float arg1, uint arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFormatVStringF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1355(float arg0, float arg1, uint arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFormatString2F", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1356(float arg0, float arg1, uint arg2, uint arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFormatVString2F", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1357(float arg0, float arg1, uint arg2, uint arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendStringF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1358(float arg0, float arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, uint arg5, uint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendNStringF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1359(float arg0, float arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, nuint arg5, uint arg6, uint arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendVStringF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1360(float arg0, float arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, uint arg5, uint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendNVStringF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1361(float arg0, float arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, nuint arg5, uint arg6, uint arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendFormatStringF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1362(float arg0, float arg1, double arg2, double arg3, uint arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendFormatVStringF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1363(float arg0, float arg1, double arg2, double arg3, uint arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendFormatString2F", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1364(float arg0, float arg1, double arg2, double arg3, uint arg4, uint arg5, [MarshalAs(UnmanagedType.LPWStr)] string? arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendFormatVString2F", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1365(float arg0, float arg1, double arg2, double arg3, uint arg4, uint arg5, [MarshalAs(UnmanagedType.LPWStr)] string? arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaStringF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1366(float arg0, float arg1, double arg2, double arg3, double arg4, double arg5, double arg6, uint arg7, uint arg8, int arg9, [MarshalAs(UnmanagedType.LPWStr)] string? arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaNStringF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1367(float arg0, float arg1, double arg2, double arg3, double arg4, double arg5, double arg6, uint arg7, uint arg8, int arg9, [MarshalAs(UnmanagedType.LPWStr)] string? arg10, nuint arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaFormatStringF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1368(float arg0, float arg1, double arg2, double arg3, double arg4, double arg5, double arg6, uint arg7, uint arg8, int arg9, [MarshalAs(UnmanagedType.LPWStr)] string? arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawModiStringF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1369(float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6, float arg7, uint arg8, uint arg9, int arg10, [MarshalAs(UnmanagedType.LPWStr)] string? arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawModiNStringF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1370(float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6, float arg7, uint arg8, uint arg9, int arg10, [MarshalAs(UnmanagedType.LPWStr)] string? arg11, nuint arg12);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawModiFormatStringF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1371(float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6, float arg7, uint arg8, uint arg9, int arg10, [MarshalAs(UnmanagedType.LPWStr)] string? arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawNumberToI", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1372(int arg0, int arg1, int arg2, int arg3, uint arg4, uint arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawNumberToF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1373(int arg0, int arg1, double arg2, int arg3, uint arg4, uint arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawNumberPlusToI", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1374(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, int arg3, int arg4, uint arg5, uint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawNumberPlusToF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1375(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, double arg3, int arg4, uint arg5, uint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawStringToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1376(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawNStringToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1377(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawVStringToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1378(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawNVStringToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1379(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFormatStringToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1380(int arg0, int arg1, int arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFormatVStringToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1381(int arg0, int arg1, int arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendStringToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1382(int arg0, int arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendNStringToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1383(int arg0, int arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, nuint arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendVStringToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1384(int arg0, int arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendNVStringToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1385(int arg0, int arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, nuint arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendFormatStringToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1386(int arg0, int arg1, double arg2, double arg3, int arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendFormatVStringToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1387(int arg0, int arg1, double arg2, double arg3, int arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaStringToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1388(int arg0, int arg1, double arg2, double arg3, double arg4, double arg5, double arg6, int arg7, int arg8, [MarshalAs(UnmanagedType.LPWStr)] string? arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaNStringToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1389(int arg0, int arg1, double arg2, double arg3, double arg4, double arg5, double arg6, int arg7, int arg8, [MarshalAs(UnmanagedType.LPWStr)] string? arg9, nuint arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaFormatStringToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1390(int arg0, int arg1, double arg2, double arg3, double arg4, double arg5, double arg6, int arg7, int arg8, [MarshalAs(UnmanagedType.LPWStr)] string? arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawModiStringToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1391(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8, int arg9, [MarshalAs(UnmanagedType.LPWStr)] string? arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawModiNStringToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1392(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8, int arg9, [MarshalAs(UnmanagedType.LPWStr)] string? arg10, nuint arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawModiFormatStringToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1393(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8, int arg9, [MarshalAs(UnmanagedType.LPWStr)] string? arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawStringToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1394(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, uint arg3, int arg4, uint arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawNStringToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1395(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, uint arg4, int arg5, uint arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawVStringToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1396(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, uint arg3, int arg4, uint arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawNVStringToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1397(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, uint arg4, int arg5, uint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFormatStringToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1398(int arg0, int arg1, uint arg2, int arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFormatVStringToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1399(int arg0, int arg1, uint arg2, int arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFormatString2ToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1400(int arg0, int arg1, uint arg2, uint arg3, int arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFormatVString2ToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1401(int arg0, int arg1, uint arg2, uint arg3, int arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendStringToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1402(int arg0, int arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, uint arg5, int arg6, uint arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendNStringToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1403(int arg0, int arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, nuint arg5, uint arg6, int arg7, uint arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendVStringToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1404(int arg0, int arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, uint arg5, int arg6, uint arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendNVStringToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1405(int arg0, int arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, nuint arg5, uint arg6, int arg7, uint arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendFormatStringToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1406(int arg0, int arg1, double arg2, double arg3, uint arg4, int arg5, [MarshalAs(UnmanagedType.LPWStr)] string? arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendFormatVStringToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1407(int arg0, int arg1, double arg2, double arg3, uint arg4, int arg5, [MarshalAs(UnmanagedType.LPWStr)] string? arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendFormatString2ToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1408(int arg0, int arg1, double arg2, double arg3, uint arg4, uint arg5, int arg6, [MarshalAs(UnmanagedType.LPWStr)] string? arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendFormatVString2ToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1409(int arg0, int arg1, double arg2, double arg3, uint arg4, uint arg5, int arg6, [MarshalAs(UnmanagedType.LPWStr)] string? arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaStringToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1410(int arg0, int arg1, double arg2, double arg3, double arg4, double arg5, double arg6, uint arg7, int arg8, uint arg9, int arg10, [MarshalAs(UnmanagedType.LPWStr)] string? arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaNStringToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1411(int arg0, int arg1, double arg2, double arg3, double arg4, double arg5, double arg6, uint arg7, int arg8, uint arg9, int arg10, [MarshalAs(UnmanagedType.LPWStr)] string? arg11, nuint arg12);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaFormatStringToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1412(int arg0, int arg1, double arg2, double arg3, double arg4, double arg5, double arg6, uint arg7, int arg8, uint arg9, int arg10, [MarshalAs(UnmanagedType.LPWStr)] string? arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawModiStringToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1413(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, uint arg8, int arg9, uint arg10, int arg11, [MarshalAs(UnmanagedType.LPWStr)] string? arg12);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawModiNStringToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1414(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, uint arg8, int arg9, uint arg10, int arg11, [MarshalAs(UnmanagedType.LPWStr)] string? arg12, nuint arg13);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawModiFormatStringToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1415(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, uint arg8, int arg9, uint arg10, int arg11, [MarshalAs(UnmanagedType.LPWStr)] string? arg12);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawStringFToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1416(float arg0, float arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, uint arg3, int arg4, uint arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawNStringFToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1417(float arg0, float arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, uint arg4, int arg5, uint arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawVStringFToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1418(float arg0, float arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, uint arg3, int arg4, uint arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawNVStringFToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1419(float arg0, float arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, uint arg4, int arg5, uint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFormatStringFToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1420(float arg0, float arg1, uint arg2, int arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFormatVStringFToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1421(float arg0, float arg1, uint arg2, int arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFormatString2FToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1422(float arg0, float arg1, uint arg2, uint arg3, int arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFormatVString2FToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1423(float arg0, float arg1, uint arg2, uint arg3, int arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendStringFToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1424(float arg0, float arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, uint arg5, int arg6, uint arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendNStringFToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1425(float arg0, float arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, nuint arg5, uint arg6, int arg7, uint arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendVStringFToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1426(float arg0, float arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, uint arg5, int arg6, uint arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendNVStringFToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1427(float arg0, float arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, nuint arg5, uint arg6, int arg7, uint arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendFormatStringFToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1428(float arg0, float arg1, double arg2, double arg3, uint arg4, int arg5, [MarshalAs(UnmanagedType.LPWStr)] string? arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendFormatVStringFToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1429(float arg0, float arg1, double arg2, double arg3, uint arg4, int arg5, [MarshalAs(UnmanagedType.LPWStr)] string? arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendFormatString2FToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1430(float arg0, float arg1, double arg2, double arg3, uint arg4, uint arg5, int arg6, [MarshalAs(UnmanagedType.LPWStr)] string? arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendFormatVString2FToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1431(float arg0, float arg1, double arg2, double arg3, uint arg4, uint arg5, int arg6, [MarshalAs(UnmanagedType.LPWStr)] string? arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaStringFToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1432(float arg0, float arg1, double arg2, double arg3, double arg4, double arg5, double arg6, uint arg7, int arg8, uint arg9, int arg10, [MarshalAs(UnmanagedType.LPWStr)] string? arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaNStringFToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1433(float arg0, float arg1, double arg2, double arg3, double arg4, double arg5, double arg6, uint arg7, int arg8, uint arg9, int arg10, [MarshalAs(UnmanagedType.LPWStr)] string? arg11, nuint arg12);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaFormatStringFToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1434(float arg0, float arg1, double arg2, double arg3, double arg4, double arg5, double arg6, uint arg7, int arg8, uint arg9, int arg10, [MarshalAs(UnmanagedType.LPWStr)] string? arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawModiStringFToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1435(float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6, float arg7, uint arg8, int arg9, uint arg10, int arg11, [MarshalAs(UnmanagedType.LPWStr)] string? arg12);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawModiNStringFToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1436(float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6, float arg7, uint arg8, int arg9, uint arg10, int arg11, [MarshalAs(UnmanagedType.LPWStr)] string? arg12, nuint arg13);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawModiFormatStringFToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1437(float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6, float arg7, uint arg8, int arg9, uint arg10, int arg11, [MarshalAs(UnmanagedType.LPWStr)] string? arg12);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawNumberToIToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1438(int arg0, int arg1, int arg2, int arg3, uint arg4, int arg5, uint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawNumberToFToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1439(int arg0, int arg1, double arg2, int arg3, uint arg4, int arg5, uint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawNumberPlusToIToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1440(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, int arg3, int arg4, uint arg5, int arg6, uint arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawNumberPlusToFToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1441(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, double arg3, int arg4, uint arg5, int arg6, uint arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawStringToHandleToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1442(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawNStringToHandleToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1443(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, int arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawVStringToHandleToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1444(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawNVStringToHandleToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1445(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFormatStringToHandleToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1446(int arg0, int arg1, int arg2, int arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawFormatVStringToHandleToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1447(int arg0, int arg1, int arg2, int arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendStringToHandleToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1448(int arg0, int arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, int arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendNStringToHandleToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1449(int arg0, int arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, nuint arg5, int arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendVStringToHandleToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1450(int arg0, int arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendNVStringToHandleToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1451(int arg0, int arg1, double arg2, double arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, nuint arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendFormatStringToHandleToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1452(int arg0, int arg1, double arg2, double arg3, int arg4, int arg5, [MarshalAs(UnmanagedType.LPWStr)] string? arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawExtendFormatVStringToHandleToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1453(int arg0, int arg1, double arg2, double arg3, int arg4, int arg5, [MarshalAs(UnmanagedType.LPWStr)] string? arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaStringToHandleToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1454(int arg0, int arg1, double arg2, double arg3, double arg4, double arg5, double arg6, int arg7, int arg8, int arg9, [MarshalAs(UnmanagedType.LPWStr)] string? arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaNStringToHandleToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1455(int arg0, int arg1, double arg2, double arg3, double arg4, double arg5, double arg6, int arg7, int arg8, int arg9, [MarshalAs(UnmanagedType.LPWStr)] string? arg10, nuint arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawRotaFormatStringToHandleToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1456(int arg0, int arg1, double arg2, double arg3, double arg4, double arg5, double arg6, int arg7, int arg8, int arg9, [MarshalAs(UnmanagedType.LPWStr)] string? arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawModiStringToHandleToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1457(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8, int arg9, int arg10, [MarshalAs(UnmanagedType.LPWStr)] string? arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawModiNStringToHandleToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1458(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8, int arg9, int arg10, [MarshalAs(UnmanagedType.LPWStr)] string? arg11, nuint arg12);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawModiFormatStringToHandleToZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1459(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8, int arg9, int arg10, [MarshalAs(UnmanagedType.LPWStr)] string? arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvertMatrixFtoD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1460(out MATRIX_D arg0, in MATRIX arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvertMatrixDtoF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1461(out MATRIX arg0, in MATRIX_D arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateIdentityMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1462(out MATRIX arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateIdentityMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1463(out MATRIX_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateLookAtMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1464(out MATRIX arg0, in VECTOR arg1, in VECTOR arg2, in VECTOR arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateLookAtMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1465(out MATRIX_D arg0, in VECTOR_D arg1, in VECTOR_D arg2, in VECTOR_D arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateLookAtMatrix2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1466(out MATRIX arg0, in VECTOR arg1, double arg2, double arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateLookAtMatrix2D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1467(out MATRIX_D arg0, in VECTOR_D arg1, double arg2, double arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateLookAtMatrixRH", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1468(out MATRIX arg0, in VECTOR arg1, in VECTOR arg2, in VECTOR arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateLookAtMatrixRHD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1469(out MATRIX_D arg0, in VECTOR_D arg1, in VECTOR_D arg2, in VECTOR_D arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateMultiplyMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1470(out MATRIX arg0, in MATRIX arg1, in MATRIX arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateMultiplyMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1471(out MATRIX_D arg0, in MATRIX_D arg1, in MATRIX_D arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CreatePerspectiveFovMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1472(out MATRIX arg0, float arg1, float arg2, float arg3, float arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_CreatePerspectiveFovMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1473(out MATRIX_D arg0, double arg1, double arg2, double arg3, double arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_CreatePerspectiveFovMatrixRH", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1474(out MATRIX arg0, float arg1, float arg2, float arg3, float arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_CreatePerspectiveFovMatrixRHD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1475(out MATRIX_D arg0, double arg1, double arg2, double arg3, double arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateOrthoMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1476(out MATRIX arg0, float arg1, float arg2, float arg3, float arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateOrthoMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1477(out MATRIX_D arg0, double arg1, double arg2, double arg3, double arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateOrthoMatrixRH", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1478(out MATRIX arg0, float arg1, float arg2, float arg3, float arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateOrthoMatrixRHD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1479(out MATRIX_D arg0, double arg1, double arg2, double arg3, double arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateScalingMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1480(out MATRIX arg0, float arg1, float arg2, float arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateScalingMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1481(out MATRIX_D arg0, double arg1, double arg2, double arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateRotationXMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1482(out MATRIX arg0, float arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateRotationXMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1483(out MATRIX_D arg0, double arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateRotationYMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1484(out MATRIX arg0, float arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateRotationYMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1485(out MATRIX_D arg0, double arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateRotationZMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1486(out MATRIX arg0, float arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateRotationZMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1487(out MATRIX_D arg0, double arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateTranslationMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1488(out MATRIX arg0, float arg1, float arg2, float arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateTranslationMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1489(out MATRIX_D arg0, double arg1, double arg2, double arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateTransposeMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1490(out MATRIX arg0, in MATRIX arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateTransposeMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1491(out MATRIX_D arg0, in MATRIX_D arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateInverseMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1492(out MATRIX arg0, in MATRIX arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateInverseMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1493(out MATRIX_D arg0, in MATRIX_D arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateViewportMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1494(out MATRIX arg0, float arg1, float arg2, float arg3, float arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateViewportMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1495(out MATRIX_D arg0, double arg1, double arg2, double arg3, double arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateRotationXYZMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1496(out MATRIX arg0, float arg1, float arg2, float arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateRotationXYZMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1497(out MATRIX_D arg0, double arg1, double arg2, double arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateRotationXZYMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1498(out MATRIX arg0, float arg1, float arg2, float arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateRotationXZYMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1499(out MATRIX_D arg0, double arg1, double arg2, double arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateRotationYXZMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1500(out MATRIX arg0, float arg1, float arg2, float arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateRotationYXZMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1501(out MATRIX_D arg0, double arg1, double arg2, double arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateRotationYZXMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1502(out MATRIX arg0, float arg1, float arg2, float arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateRotationYZXMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1503(out MATRIX_D arg0, double arg1, double arg2, double arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateRotationZXYMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1504(out MATRIX arg0, float arg1, float arg2, float arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateRotationZXYMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1505(out MATRIX_D arg0, double arg1, double arg2, double arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateRotationZYXMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1506(out MATRIX arg0, float arg1, float arg2, float arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateRotationZYXMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1507(out MATRIX_D arg0, double arg1, double arg2, double arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMatrixXYZRotation", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1508(ref MATRIX arg0, out float arg1, out float arg2, out float arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMatrixXYZRotationD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1509(ref MATRIX_D arg0, out double arg1, out double arg2, out double arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMatrixXZYRotation", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1510(ref MATRIX arg0, out float arg1, out float arg2, out float arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMatrixXZYRotationD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1511(ref MATRIX_D arg0, out double arg1, out double arg2, out double arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMatrixYXZRotation", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1512(ref MATRIX arg0, out float arg1, out float arg2, out float arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMatrixYXZRotationD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1513(ref MATRIX_D arg0, out double arg1, out double arg2, out double arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMatrixYZXRotation", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1514(ref MATRIX arg0, out float arg1, out float arg2, out float arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMatrixYZXRotationD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1515(ref MATRIX_D arg0, out double arg1, out double arg2, out double arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMatrixZXYRotation", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1516(ref MATRIX arg0, out float arg1, out float arg2, out float arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMatrixZXYRotationD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1517(ref MATRIX_D arg0, out double arg1, out double arg2, out double arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMatrixZYXRotation", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1518(ref MATRIX arg0, out float arg1, out float arg2, out float arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMatrixZYXRotationD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1519(ref MATRIX_D arg0, out double arg1, out double arg2, out double arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorConvertFtoD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1520(out VECTOR_D arg0, in VECTOR arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorConvertDtoF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1521(out VECTOR arg0, in VECTOR_D arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorNormalize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1522(out VECTOR arg0, in VECTOR arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorNormalizeD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1523(out VECTOR_D arg0, in VECTOR_D arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1524(out VECTOR arg0, in VECTOR arg1, float arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorScaleD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1525(out VECTOR_D arg0, in VECTOR_D arg1, double arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorMultiply", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1526(out VECTOR arg0, in VECTOR arg1, in VECTOR arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorMultiplyD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1527(out VECTOR_D arg0, in VECTOR_D arg1, in VECTOR_D arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorSub", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1528(out VECTOR arg0, in VECTOR arg1, in VECTOR arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorSubD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1529(out VECTOR_D arg0, in VECTOR_D arg1, in VECTOR_D arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorAdd", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1530(out VECTOR arg0, in VECTOR arg1, in VECTOR arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorAddD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1531(out VECTOR_D arg0, in VECTOR_D arg1, in VECTOR_D arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorOuterProduct", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1532(out VECTOR arg0, in VECTOR arg1, in VECTOR arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorOuterProductD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1533(out VECTOR_D arg0, in VECTOR_D arg1, in VECTOR_D arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorInnerProduct", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1534(in VECTOR arg0, in VECTOR arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorInnerProductD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_1535(in VECTOR_D arg0, in VECTOR_D arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorRotationX", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1536(out VECTOR arg0, in VECTOR arg1, double arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorRotationXD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1537(out VECTOR_D arg0, in VECTOR_D arg1, double arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorRotationY", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1538(out VECTOR arg0, in VECTOR arg1, double arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorRotationYD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1539(out VECTOR_D arg0, in VECTOR_D arg1, double arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorRotationZ", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1540(out VECTOR arg0, in VECTOR arg1, double arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorRotationZD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1541(out VECTOR_D arg0, in VECTOR_D arg1, double arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorTransform", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1542(out VECTOR arg0, in VECTOR arg1, in MATRIX arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorTransformD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1543(out VECTOR_D arg0, in VECTOR_D arg1, in MATRIX_D arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorTransformSR", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1544(out VECTOR arg0, in VECTOR arg1, in MATRIX arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorTransformSRD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1545(out VECTOR_D arg0, in VECTOR_D arg1, in MATRIX_D arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorTransform4", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1546(out VECTOR arg0, out float arg1, in VECTOR arg2, in float arg3, in MATRIX arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_VectorTransform4D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1547(out VECTOR_D arg0, out double arg1, in VECTOR_D arg2, in double arg3, in MATRIX_D arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_Segment_Segment_Analyse", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1548(in VECTOR arg0, in VECTOR arg1, in VECTOR arg2, in VECTOR arg3, out SEGMENT_SEGMENT_RESULT arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_Segment_Segment_AnalyseD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1549(in VECTOR_D arg0, in VECTOR_D arg1, in VECTOR_D arg2, in VECTOR_D arg3, out SEGMENT_SEGMENT_RESULT_D arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_Segment_Point_Analyse", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1550(in VECTOR arg0, in VECTOR arg1, in VECTOR arg2, out SEGMENT_POINT_RESULT arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_Segment_Point_AnalyseD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1551(in VECTOR_D arg0, in VECTOR_D arg1, in VECTOR_D arg2, out SEGMENT_POINT_RESULT_D arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_Segment_Triangle_Analyse", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1552(in VECTOR arg0, in VECTOR arg1, in VECTOR arg2, in VECTOR arg3, in VECTOR arg4, out SEGMENT_TRIANGLE_RESULT arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_Segment_Triangle_AnalyseD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1553(in VECTOR_D arg0, in VECTOR_D arg1, in VECTOR_D arg2, in VECTOR_D arg3, in VECTOR_D arg4, out SEGMENT_TRIANGLE_RESULT_D arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_Triangle_Point_Analyse", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1554(in VECTOR arg0, in VECTOR arg1, in VECTOR arg2, in VECTOR arg3, out TRIANGLE_POINT_RESULT arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_Triangle_Point_AnalyseD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1555(in VECTOR_D arg0, in VECTOR_D arg1, in VECTOR_D arg2, in VECTOR_D arg3, out TRIANGLE_POINT_RESULT_D arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_Plane_Point_Analyse", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1556(in VECTOR arg0, in VECTOR arg1, in VECTOR arg2, out PLANE_POINT_RESULT arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_Plane_Point_AnalyseD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1557(in VECTOR_D arg0, in VECTOR_D arg1, in VECTOR_D arg2, out PLANE_POINT_RESULT_D arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_TriangleBarycenter", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_1558(VECTOR arg0, VECTOR arg1, VECTOR arg2, VECTOR arg3, out float arg4, out float arg5, out float arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_TriangleBarycenterD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_1559(VECTOR_D arg0, VECTOR_D arg1, VECTOR_D arg2, VECTOR_D arg3, out double arg4, out double arg5, out double arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_Segment_Segment_MinLength", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1560(VECTOR arg0, VECTOR arg1, VECTOR arg2, VECTOR arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_Segment_Segment_MinLengthD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_1561(VECTOR_D arg0, VECTOR_D arg1, VECTOR_D arg2, VECTOR_D arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_Segment_Segment_MinLength_Square", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1562(VECTOR arg0, VECTOR arg1, VECTOR arg2, VECTOR arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_Segment_Segment_MinLength_SquareD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_1563(VECTOR_D arg0, VECTOR_D arg1, VECTOR_D arg2, VECTOR_D arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_Segment_Triangle_MinLength", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1564(VECTOR arg0, VECTOR arg1, VECTOR arg2, VECTOR arg3, VECTOR arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_Segment_Triangle_MinLengthD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_1565(VECTOR_D arg0, VECTOR_D arg1, VECTOR_D arg2, VECTOR_D arg3, VECTOR_D arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_Segment_Triangle_MinLength_Square", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1566(VECTOR arg0, VECTOR arg1, VECTOR arg2, VECTOR arg3, VECTOR arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_Segment_Triangle_MinLength_SquareD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_1567(VECTOR_D arg0, VECTOR_D arg1, VECTOR_D arg2, VECTOR_D arg3, VECTOR_D arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_Segment_Point_MinLength", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1568(VECTOR arg0, VECTOR arg1, VECTOR arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_Segment_Point_MinLengthD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_1569(VECTOR_D arg0, VECTOR_D arg1, VECTOR_D arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_Segment_Point_MinLength_Square", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1570(VECTOR arg0, VECTOR arg1, VECTOR arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_Segment_Point_MinLength_SquareD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_1571(VECTOR_D arg0, VECTOR_D arg1, VECTOR_D arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_Triangle_Point_MinLength", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1572(VECTOR arg0, VECTOR arg1, VECTOR arg2, VECTOR arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_Triangle_Point_MinLengthD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_1573(VECTOR_D arg0, VECTOR_D arg1, VECTOR_D arg2, VECTOR_D arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_Triangle_Point_MinLength_Square", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1574(VECTOR arg0, VECTOR arg1, VECTOR arg2, VECTOR arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_Triangle_Point_MinLength_SquareD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_1575(VECTOR_D arg0, VECTOR_D arg1, VECTOR_D arg2, VECTOR_D arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_Triangle_Triangle_MinLength", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1576(VECTOR arg0, VECTOR arg1, VECTOR arg2, VECTOR arg3, VECTOR arg4, VECTOR arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_Triangle_Triangle_MinLengthD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_1577(VECTOR_D arg0, VECTOR_D arg1, VECTOR_D arg2, VECTOR_D arg3, VECTOR_D arg4, VECTOR_D arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_Triangle_Triangle_MinLength_Square", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1578(VECTOR arg0, VECTOR arg1, VECTOR arg2, VECTOR arg3, VECTOR arg4, VECTOR arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_Triangle_Triangle_MinLength_SquareD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_1579(VECTOR_D arg0, VECTOR_D arg1, VECTOR_D arg2, VECTOR_D arg3, VECTOR_D arg4, VECTOR_D arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_Plane_Point_MinLength_Position", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_1580(VECTOR arg0, VECTOR arg1, VECTOR arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_Plane_Point_MinLength_PositionD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Native_1581(VECTOR_D arg0, VECTOR_D arg1, VECTOR_D arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_Plane_Point_MinLength", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1582(VECTOR arg0, VECTOR arg1, VECTOR arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_Plane_Point_MinLengthD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_1583(VECTOR_D arg0, VECTOR_D arg1, VECTOR_D arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_HitCheck_Line_Triangle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern HITRESULT_LINE Native_1584(VECTOR arg0, VECTOR arg1, VECTOR arg2, VECTOR arg3, VECTOR arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_HitCheck_Line_TriangleD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern HITRESULT_LINE_D Native_1585(VECTOR_D arg0, VECTOR_D arg1, VECTOR_D arg2, VECTOR_D arg3, VECTOR_D arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_HitCheck_Triangle_Triangle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1586(VECTOR arg0, VECTOR arg1, VECTOR arg2, VECTOR arg3, VECTOR arg4, VECTOR arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_HitCheck_Triangle_TriangleD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1587(VECTOR_D arg0, VECTOR_D arg1, VECTOR_D arg2, VECTOR_D arg3, VECTOR_D arg4, VECTOR_D arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_HitCheck_Triangle_Triangle_2D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1588(VECTOR arg0, VECTOR arg1, VECTOR arg2, VECTOR arg3, VECTOR arg4, VECTOR arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_HitCheck_Triangle_TriangleD_2D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1589(VECTOR_D arg0, VECTOR_D arg1, VECTOR_D arg2, VECTOR_D arg3, VECTOR_D arg4, VECTOR_D arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_HitCheck_Line_Cube", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern HITRESULT_LINE Native_1590(VECTOR arg0, VECTOR arg1, VECTOR arg2, VECTOR arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_HitCheck_Line_CubeD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern HITRESULT_LINE_D Native_1591(VECTOR_D arg0, VECTOR_D arg1, VECTOR_D arg2, VECTOR_D arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_HitCheck_Point_Cone", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1592(VECTOR arg0, VECTOR arg1, VECTOR arg2, float arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_HitCheck_Point_ConeD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1593(VECTOR_D arg0, VECTOR_D arg1, VECTOR_D arg2, double arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_HitCheck_Line_Sphere", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1594(VECTOR arg0, VECTOR arg1, VECTOR arg2, float arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_HitCheck_Line_SphereD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1595(VECTOR_D arg0, VECTOR_D arg1, VECTOR_D arg2, double arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_HitCheck_Sphere_Sphere", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1596(VECTOR arg0, float arg1, VECTOR arg2, float arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_HitCheck_Sphere_SphereD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1597(VECTOR_D arg0, double arg1, VECTOR_D arg2, double arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_HitCheck_Sphere_Capsule", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1598(VECTOR arg0, float arg1, VECTOR arg2, VECTOR arg3, float arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_HitCheck_Sphere_CapsuleD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1599(VECTOR_D arg0, double arg1, VECTOR_D arg2, VECTOR_D arg3, double arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_HitCheck_Sphere_Triangle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1600(VECTOR arg0, float arg1, VECTOR arg2, VECTOR arg3, VECTOR arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_HitCheck_Sphere_TriangleD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1601(VECTOR_D arg0, double arg1, VECTOR_D arg2, VECTOR_D arg3, VECTOR_D arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_HitCheck_Capsule_Capsule", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1602(VECTOR arg0, VECTOR arg1, float arg2, VECTOR arg3, VECTOR arg4, float arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_HitCheck_Capsule_CapsuleD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1603(VECTOR_D arg0, VECTOR_D arg1, double arg2, VECTOR_D arg3, VECTOR_D arg4, double arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_HitCheck_Capsule_Triangle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1604(VECTOR arg0, VECTOR arg1, float arg2, VECTOR arg3, VECTOR arg4, VECTOR arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_HitCheck_Capsule_TriangleD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1605(VECTOR_D arg0, VECTOR_D arg1, double arg2, VECTOR_D arg3, VECTOR_D arg4, VECTOR_D arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_RectClipping", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1606(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_RectAdjust", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1607(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetRectSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1608(nint arg0, nint arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MGetIdent", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_1609();

    [DllImport(LibraryName, EntryPoint = "dxn_MGetIdentD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_1610();

    [DllImport(LibraryName, EntryPoint = "dxn_MMult", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_1611(MATRIX arg0, MATRIX arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MMultD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_1612(MATRIX_D arg0, MATRIX_D arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_1613(MATRIX arg0, float arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MScaleD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_1614(MATRIX_D arg0, double arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MAdd", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_1615(MATRIX arg0, MATRIX arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MAddD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_1616(MATRIX_D arg0, MATRIX_D arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MGetScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_1617(VECTOR arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MGetScaleD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_1618(VECTOR_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MGetRotX", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_1619(float arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MGetRotXD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_1620(double arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MGetRotY", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_1621(float arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MGetRotYD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_1622(double arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MGetRotZ", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_1623(float arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MGetRotZD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_1624(double arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MGetRotAxis", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_1625(VECTOR arg0, float arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MGetRotAxisD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_1626(VECTOR_D arg0, double arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MGetRotVec2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_1627(VECTOR arg0, VECTOR arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MGetRotVec2D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_1628(VECTOR_D arg0, VECTOR_D arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MGetTranslate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_1629(VECTOR arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MGetTranslateD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_1630(VECTOR_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MGetAxis1", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_1631(VECTOR arg0, VECTOR arg1, VECTOR arg2, VECTOR arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_MGetAxis1D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_1632(VECTOR_D arg0, VECTOR_D arg1, VECTOR_D arg2, VECTOR_D arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_MGetAxis2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_1633(VECTOR arg0, VECTOR arg1, VECTOR arg2, VECTOR arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_MGetAxis2D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_1634(VECTOR_D arg0, VECTOR_D arg1, VECTOR_D arg2, VECTOR_D arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_MTranspose", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_1635(MATRIX arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MTransposeD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_1636(MATRIX_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MInverse", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_1637(MATRIX arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MInverseD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_1638(MATRIX_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MGetSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_1639(MATRIX arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MGetSizeD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Native_1640(MATRIX_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MGetRotElem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_1641(MATRIX arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MGetRotElemD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_1642(MATRIX_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_VNorm", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_1643(VECTOR arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_VNormD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Native_1644(VECTOR_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_VSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1645(VECTOR arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_VSizeD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_1646(VECTOR_D arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_VCos", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1647(VECTOR arg0, VECTOR arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_VCosD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_1648(VECTOR_D arg0, VECTOR_D arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_VRad", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1649(VECTOR arg0, VECTOR arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_VRadD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_1650(VECTOR_D arg0, VECTOR_D arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_QTRot", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern FLOAT4 Native_1651(VECTOR arg0, float arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_QTRotD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern DOUBLE4 Native_1652(VECTOR_D arg0, double arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_VRotQ", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_1653(VECTOR arg0, VECTOR arg1, float arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_VRotQD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Native_1654(VECTOR_D arg0, VECTOR_D arg1, double arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateGraphImageOrDIBGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1655([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nint arg1, int arg2, int arg3, int arg4, int arg5, nint arg6, nint arg7, nint arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateGraphImageOrDIBGraphWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1656([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, nint arg2, int arg3, int arg4, int arg5, int arg6, nint arg7, nint arg8, nint arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateGraphImageType2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1657(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateBmpInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1658(nint arg0, int arg1, int arg2, int arg3, nint arg4, nint arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_GetImageSize_File", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1659([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nint arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetImageSize_FileWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1660([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, nint arg2, nint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetImageSize_Mem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1661(nint arg0, int arg1, nint arg2, nint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetGraphImageFullColorCode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern uint Native_1662(nint arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateGraphImage_plus_Alpha", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1663([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nint arg1, int arg2, int arg3, nint arg4, int arg5, int arg6, nint arg7, nint arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateGraphImage_plus_AlphaWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1664([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, nint arg2, int arg3, int arg4, nint arg5, int arg6, int arg7, nint arg8, nint arg9, int arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_ReverseGraphImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1665(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_AddUserGraphLoadFunction4", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1666(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SubUserGraphLoadFunction4", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1667(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseFastLoadFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1668(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetGraphDataShavedMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1669(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetGraphDataShavedMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1670();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUsePremulAlphaConvertLoad", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1671(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUsePremulAlphaConvertLoad", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1672();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseConvertNormalFormatLoad", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1673(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseConvertNormalFormatLoad", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1674();

    [DllImport(LibraryName, EntryPoint = "dxn_CreateBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1675([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nint arg1, int arg2, int arg3, nint arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateBaseImageWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1676([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, nint arg2, int arg3, int arg4, nint arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateGraphImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1677([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nint arg1, int arg2, int arg3, nint arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateBaseImageToFile", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1678([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateBaseImageToFileWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1679([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, nint arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateBaseImageToMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1680(nint arg0, int arg1, nint arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateARGBF32ColorBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1681(int arg0, int arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateARGBF16ColorBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1682(int arg0, int arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateXRGB8ColorBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1683(int arg0, int arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateARGB8ColorBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1684(int arg0, int arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateRGBA8ColorBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1685(int arg0, int arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateABGR8ColorBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1686(int arg0, int arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateBGRA8ColorBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1687(int arg0, int arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateARGB4ColorBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1688(int arg0, int arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateA1R5G5B5ColorBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1689(int arg0, int arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateX1R5G5B5ColorBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1690(int arg0, int arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateR5G5B5A1ColorBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1691(int arg0, int arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateR5G6B5ColorBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1692(int arg0, int arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateRGB8ColorBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1693(int arg0, int arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CreatePAL8ColorBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1694(int arg0, int arg1, nint arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateColorDataBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1695(int arg0, int arg1, nint arg2, nint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetBaseImageGraphDataSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1696(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_DerivationBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1697(nint arg0, int arg1, int arg2, int arg3, int arg4, nint arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_ReleaseBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1698(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ReleaseGraphImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1699(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvertNormalFormatBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1700(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvertPremulAlphaBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1701(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvertInterpAlphaBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1702(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawScreenBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1703(int arg0, int arg1, int arg2, int arg3, nint arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawScreenBaseImageDestPos", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1704(int arg0, int arg1, int arg2, int arg3, nint arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_FillBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1705(nint arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_FillRectBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1706(nint arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_ClearRectBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1707(nint arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_GetPaletteBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1708(nint arg0, int arg1, nint arg2, nint arg3, nint arg4, nint arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_SetPaletteBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1709(nint arg0, int arg1, int arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_SetPixelPalCodeBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1710(nint arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetPixelPalCodeBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1711(nint arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetPixelBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1712(nint arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_SetPixelBaseImageF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1713(nint arg0, int arg1, int arg2, float arg3, float arg4, float arg5, float arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_GetPixelBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1714(nint arg0, int arg1, int arg2, nint arg3, nint arg4, nint arg5, nint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_GetPixelBaseImageF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1715(nint arg0, int arg1, int arg2, nint arg3, nint arg4, nint arg5, nint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawLineBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1716(nint arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawCircleBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1717(nint arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_BltBaseImage__1", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1718(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, nint arg6, nint arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_BltBaseImage__2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1719(int arg0, int arg1, nint arg2, nint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_BltBaseImage2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1720(int arg0, int arg1, nint arg2, nint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_BltBaseImageWithTransColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1721(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, nint arg6, nint arg7, int arg8, int arg9, int arg10, int arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_BltBaseImageWithAlphaBlend", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1722(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, nint arg6, nint arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_ReverseBaseImageH", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1723(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ReverseBaseImageV", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1724(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ReverseBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1725(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckPixelAlphaBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1726(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetBaseImageUseMaxPaletteNo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1727(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ReadJpegExif", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1728([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nint arg1, nuint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_ReadJpegExifWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1729([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, nint arg2, nuint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveBaseImageToBmp", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1730([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveBaseImageToBmpWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1731([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveBaseImageToDds", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1732([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveBaseImageToDdsWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1733([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveBaseImageToPng", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1734([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveBaseImageToPngWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1735([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, nint arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveBaseImageToJpeg", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1736([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nint arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveBaseImageToJpegWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1737([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, nint arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1738(int arg0, int arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GraphColorMatchBltVer2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1739(nint arg0, int arg1, nint arg2, nint arg3, int arg4, nint arg5, nint arg6, int arg7, nint arg8, POINT arg9, nint arg10, int arg11, int arg12, uint arg13, int arg14, int arg15, int arg16, int arg17, int arg18);

    [DllImport(LibraryName, EntryPoint = "dxn_GetColorF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_1740(float arg0, float arg1, float arg2, float arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetColorU8", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_U8 Native_1741(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern uint Native_1742(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetColor2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1743(uint arg0, nint arg1, nint arg2, nint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetColor3", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern uint Native_1744(nint arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_GetColor4", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern uint Native_1745(nint arg0, nint arg1, uint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetColor5", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1746(nint arg0, uint arg1, nint arg2, nint arg3, nint arg4, nint arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_CreatePaletteColorData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1747(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateARGBF32ColorData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1748(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateARGBF16ColorData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1749(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateXRGB8ColorData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1750(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateARGB8ColorData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1751(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateRGBA8ColorData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1752(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateABGR8ColorData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1753(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateBGRA8ColorData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1754(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateBGR8ColorData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1755(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateARGB4ColorData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1756(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateA1R5G5B5ColorData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1757(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateX1R5G5B5ColorData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1758(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateR5G5B5A1ColorData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1759(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateR5G6B5ColorData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1760(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateFullColorData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1761(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateGrayColorData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1762(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CreatePal8ColorData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1763(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateColorData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1764(nint arg0, int arg1, uint arg2, uint arg3, uint arg4, uint arg5, int arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_SetColorDataNoneMask", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_1765(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CmpColorData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1766(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_InitSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1767();

    [DllImport(LibraryName, EntryPoint = "dxn_LoadSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1768([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadSoftImageWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1769([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadARGB8ColorSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1770([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadARGB8ColorSoftImageWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1771([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadXRGB8ColorSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1772([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadXRGB8ColorSoftImageWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1773([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadSoftImageToMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1774(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadARGB8ColorSoftImageToMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1775(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadXRGB8ColorSoftImageToMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1776(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1777(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeARGBF32ColorSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1778(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeARGBF16ColorSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1779(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeXRGB8ColorSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1780(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeARGB8ColorSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1781(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeRGBA8ColorSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1782(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeABGR8ColorSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1783(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeBGRA8ColorSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1784(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeARGB4ColorSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1785(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeA1R5G5B5ColorSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1786(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeX1R5G5B5ColorSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1787(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeR5G5B5A1ColorSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1788(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeR5G6B5ColorSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1789(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeRGB8ColorSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1790(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MakePAL8ColorSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1791(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeColorDataSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1792(int arg0, int arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1793(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetSoftImageSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1794(int arg0, nint arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckPaletteSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1795(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckAlphaSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1796(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckPixelAlphaSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1797(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawScreenSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1798(int arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDrawScreenSoftImageDestPos", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1799(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_FillSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1800(int arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_ClearRectSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1801(int arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_GetPaletteSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1802(int arg0, int arg1, nint arg2, nint arg3, nint arg4, nint arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_SetPaletteSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1803(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPixelPalCodeSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1804(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetPixelPalCodeSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1805(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetImageAddressSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_1806(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetPitchSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1807(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPixelSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1808(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPixelSoftImageF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1809(int arg0, int arg1, int arg2, float arg3, float arg4, float arg5, float arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPixelSoftImage_Unsafe_XRGB8", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_1810(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawPixelSoftImage_Unsafe_ARGB8", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_1811(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_GetPixelSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1812(int arg0, int arg1, int arg2, nint arg3, nint arg4, nint arg5, nint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_GetPixelSoftImageF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1813(int arg0, int arg1, int arg2, nint arg3, nint arg4, nint arg5, nint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_GetPixelSoftImage_Unsafe_XRGB8", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_1814(int arg0, int arg1, int arg2, nint arg3, nint arg4, nint arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_GetPixelSoftImage_Unsafe_ARGB8", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern void Native_1815(int arg0, int arg1, int arg2, nint arg3, nint arg4, nint arg5, nint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawLineSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1816(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawCircleSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1817(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_BltSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1818(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_BltSoftImageWithTransColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1819(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8, int arg9, int arg10, int arg11);

    [DllImport(LibraryName, EntryPoint = "dxn_BltSoftImageWithAlphaBlend", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1820(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_ReverseSoftImageH", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1821(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ReverseSoftImageV", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1822(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ReverseSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1823(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvertPremulAlphaSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1824(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvertInterpAlphaSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1825(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_BltStringSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1826(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_BltStringSoftImageWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1827(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, int arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_BltStringSoftImageToHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1828(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, int arg3, int arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_BltStringSoftImageToHandleWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1829(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, int arg4, int arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DrawSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1830(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveSoftImageToBmp", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1831([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveSoftImageToBmpWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1832([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveSoftImageToDds", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1833([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveSoftImageToDdsWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1834([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveSoftImageToPng", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1835([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveSoftImageToPngWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1836([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveSoftImageToJpeg", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1837([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveSoftImageToJpegWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1838([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_InitSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1839();

    [DllImport(LibraryName, EntryPoint = "dxn_AddSoundData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1840(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_AddStreamSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1841(nint arg0, int arg1, int arg2, int arg3, nint arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_AddStreamSoundMemToMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1842(nint arg0, nuint arg1, int arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_AddStreamSoundMemToFile", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1843([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_AddStreamSoundMemToFileWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1844([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_SetupStreamSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1845(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_PlayStreamSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1846(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckStreamSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1847(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_StopStreamSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1848(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetStreamSoundCurrentPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1849(long arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetStreamSoundCurrentPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern long Native_1850(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetStreamSoundCurrentTime", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1851(long arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetStreamSoundCurrentTime", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern long Native_1852(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ProcessStreamSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1853(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ProcessStreamSoundMemAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1854();

    [DllImport(LibraryName, EntryPoint = "dxn_LoadSoundMem2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1855([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadSoundMem2WithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1856([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadBGM", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1857([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadBGMWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1858([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadSoundMemBase", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1859([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadSoundMemBaseWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1860([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1861([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadSoundMemWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1862([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadSoundMemToBufNumSitei", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1863([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadSoundMemToBufNumSiteiWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1864([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_DuplicateSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1865(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadSoundMemByMemImageBase", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1866(nint arg0, nuint arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadSoundMemByMemImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1867(nint arg0, nuint arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadSoundMemByMemImage2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1868(nint arg0, nuint arg1, nint arg2, nuint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadSoundMemByMemImageToBufNumSitei", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1869(nint arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadSoundMem2ByMemImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1870(nint arg0, nuint arg1, nint arg2, nuint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadSoundMemFromSoftSound", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1871(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1872(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_PlaySoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1873(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_StopSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1874(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1875(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetPanSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1876(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ChangePanSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1877(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetPanSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1878(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetVolumeSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1879(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ChangeVolumeSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1880(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetVolumeSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1881(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetVolumeSoundMem2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1882(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetChannelVolumeSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1883(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_ChangeChannelVolumeSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1884(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetChannelVolumeSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1885(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetChannelVolumeSoundMem2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1886(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetFrequencySoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1887(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFrequencySoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1888(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ResetFrequencySoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1889(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetNextPlayPanSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1890(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ChangeNextPlayPanSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1891(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetNextPlayVolumeSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1892(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_ChangeNextPlayVolumeSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1893(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetNextPlayChannelVolumeSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1894(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_ChangeNextPlayChannelVolumeSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1895(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetNextPlayFrequencySoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1896(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetCurrentPositionSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1897(long arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetCurrentPositionSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern long Native_1898(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetSoundCurrentPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1899(long arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetSoundCurrentPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern long Native_1900(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetSoundCurrentTime", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1901(long arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetSoundCurrentTime", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern long Native_1902(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetSoundTotalSample", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern long Native_1903(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetSoundTotalTime", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern long Native_1904(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetLoopPosSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1905(long arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetLoopTimePosSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1906(long arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetLoopSamplePosSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1907(long arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetLoopStartTimePosSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1908(long arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetLoopStartSamplePosSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1909(long arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetLoopAreaTimePosSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1910(long arg0, long arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetLoopAreaTimePosSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1911(nint arg0, nint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetLoopAreaSamplePosSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1912(long arg0, long arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetLoopAreaSamplePosSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1913(nint arg0, nint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetPlayFinishDeleteSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1914(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Set3DReverbParamSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1915(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Set3DPresetReverbParamSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1916(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Set3DReverbParamSoundMemAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1917(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Set3DPresetReverbParamSoundMemAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1918(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Get3DReverbParamSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1919(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Get3DPresetReverbParamSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1920(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Set3DPositionSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1921(VECTOR arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Set3DRadiusSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1922(float arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Set3DVelocitySoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1923(VECTOR arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetNextPlay3DPositionSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1924(VECTOR arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetNextPlay3DRadiusSoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1925(float arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetNextPlay3DVelocitySoundMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1926(VECTOR arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMP3TagInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1927([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nint arg1, nuint arg2, nint arg3, nuint arg4, nint arg5, nuint arg6, nint arg7, nuint arg8, nint arg9, nuint arg10, nint arg11, nuint arg12, nint arg13, nuint arg14, nint arg15);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMP3TagInfoWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1928([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, nint arg2, nuint arg3, nint arg4, nuint arg5, nint arg6, nuint arg7, nint arg8, nuint arg9, nint arg10, nuint arg11, nint arg12, nuint arg13, nint arg14, nuint arg15, nint arg16);

    [DllImport(LibraryName, EntryPoint = "dxn_GetOggCommentNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1929([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetOggCommentNumWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1930([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetOggComment", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1931([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, nint arg2, nuint arg3, nint arg4, nuint arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_GetOggCommentWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1932([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, nint arg3, nuint arg4, nint arg5, nuint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_SetCreateSoundDataType", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1933(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetCreateSoundDataType", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1934();

    [DllImport(LibraryName, EntryPoint = "dxn_SetCreateSoundPitchRate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1935(float arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetCreateSoundPitchRate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1936();

    [DllImport(LibraryName, EntryPoint = "dxn_SetCreateSoundTimeStretchRate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1937(float arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetCreateSoundTimeStretchRate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_1938();

    [DllImport(LibraryName, EntryPoint = "dxn_SetCreateSoundLoopAreaTimePos", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1939(long arg0, long arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetCreateSoundLoopAreaTimePos", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1940(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetCreateSoundLoopAreaSamplePos", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1941(long arg0, long arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetCreateSoundLoopAreaSamplePos", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1942(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetCreateSoundIgnoreLoopAreaInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1943(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetCreateSoundIgnoreLoopAreaInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1944();

    [DllImport(LibraryName, EntryPoint = "dxn_SetDisableReadSoundFunctionMask", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1945(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDisableReadSoundFunctionMask", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1946();

    [DllImport(LibraryName, EntryPoint = "dxn_SetEnableSoundCaptureFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1947(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseOldVolumeCalcFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1948(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetSoundCurrentTimeType", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1949(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetSoundCurrentTimeType", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1950();

    [DllImport(LibraryName, EntryPoint = "dxn_SetCreate3DSoundFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1951(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_Set3DSoundOneMetre", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1952(float arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_Set3DSoundListenerPosAndFrontPos_UpVecY", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1953(VECTOR arg0, VECTOR arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Set3DSoundListenerPosAndFrontPosAndUpVec", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1954(VECTOR arg0, VECTOR arg1, VECTOR arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_Set3DSoundListenerVelocity", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1955(VECTOR arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_Set3DSoundListenerConeAngle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1956(float arg0, float arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Set3DSoundListenerConeVolume", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1957(float arg0, float arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetBeepFrequency", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1958(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_PlayBeep", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1959();

    [DllImport(LibraryName, EntryPoint = "dxn_StopBeep", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1960();

    [DllImport(LibraryName, EntryPoint = "dxn_PlaySoundFile", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1961([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_PlaySoundFileWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1962([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_PlaySound", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1963([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_PlaySoundWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1964([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_PlaySoundDX", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1965([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_PlaySoundDXWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1966([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckSoundFile", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1967();

    [DllImport(LibraryName, EntryPoint = "dxn_CheckSound", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1968();

    [DllImport(LibraryName, EntryPoint = "dxn_StopSoundFile", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1969();

    [DllImport(LibraryName, EntryPoint = "dxn_StopSound", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1970();

    [DllImport(LibraryName, EntryPoint = "dxn_SetVolumeSoundFile", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1971(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetVolumeSound", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1972(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_InitSoftSound", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1973();

    [DllImport(LibraryName, EntryPoint = "dxn_LoadSoftSound", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1974([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadSoftSoundWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1975([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadSoftSoundFromMemImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1976(nint arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeSoftSound", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1977(int arg0, long arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeSoftSound2Ch16Bit44KHz", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1978(long arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeSoftSound2Ch16Bit22KHz", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1979(long arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeSoftSound2Ch8Bit44KHz", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1980(long arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeSoftSound2Ch8Bit22KHz", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1981(long arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeSoftSound1Ch16Bit44KHz", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1982(long arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeSoftSound1Ch16Bit22KHz", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1983(long arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeSoftSound1Ch8Bit44KHz", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1984(long arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeSoftSound1Ch8Bit22KHz", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1985(long arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeSoftSoundCustom", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1986(int arg0, int arg1, int arg2, long arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteSoftSound", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1987(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveSoftSound", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1988(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SaveSoftSoundWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1989(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetSoftSoundSampleNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern long Native_1990(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetSoftSoundFormat", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1991(int arg0, nint arg1, nint arg2, nint arg3, nint arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_ReadSoftSoundData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1992(int arg0, long arg1, nint arg2, nint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_ReadSoftSoundDataF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1993(int arg0, long arg1, nint arg2, nint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_WriteSoftSoundData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1994(int arg0, long arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_WriteSoftSoundDataF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1995(int arg0, long arg1, float arg2, float arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_WriteTimeStretchSoftSoundData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1996(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_WritePitchShiftSoftSoundData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1997(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetSoftSoundDataImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_1998(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFFTVibrationSoftSound", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_1999(int arg0, int arg1, long arg2, int arg3, nint arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_GetFFTVibrationSoftSoundBase", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2000(int arg0, int arg1, long arg2, int arg3, nint arg4, nint arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_InitSoftSoundPlayer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2001();

    [DllImport(LibraryName, EntryPoint = "dxn_MakeSoftSoundPlayer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2002(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MakeSoftSoundPlayer2Ch16Bit44KHz", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2003();

    [DllImport(LibraryName, EntryPoint = "dxn_MakeSoftSoundPlayer2Ch16Bit22KHz", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2004();

    [DllImport(LibraryName, EntryPoint = "dxn_MakeSoftSoundPlayer2Ch8Bit44KHz", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2005();

    [DllImport(LibraryName, EntryPoint = "dxn_MakeSoftSoundPlayer2Ch8Bit22KHz", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2006();

    [DllImport(LibraryName, EntryPoint = "dxn_MakeSoftSoundPlayer1Ch16Bit44KHz", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2007();

    [DllImport(LibraryName, EntryPoint = "dxn_MakeSoftSoundPlayer1Ch16Bit22KHz", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2008();

    [DllImport(LibraryName, EntryPoint = "dxn_MakeSoftSoundPlayer1Ch8Bit44KHz", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2009();

    [DllImport(LibraryName, EntryPoint = "dxn_MakeSoftSoundPlayer1Ch8Bit22KHz", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2010();

    [DllImport(LibraryName, EntryPoint = "dxn_MakeSoftSoundPlayerCustom", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2011(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteSoftSoundPlayer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2012(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_AddDataSoftSoundPlayer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2013(int arg0, int arg1, long arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_AddDirectDataSoftSoundPlayer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2014(int arg0, nint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_AddOneDataSoftSoundPlayer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2015(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetSoftSoundPlayerFormat", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2016(int arg0, nint arg1, nint arg2, nint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_StartSoftSoundPlayer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2017(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckStartSoftSoundPlayer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2018(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_StopSoftSoundPlayer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2019(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ResetSoftSoundPlayer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2020(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetStockDataLengthSoftSoundPlayer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2021(int arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckSoftSoundPlayerNoneData", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2022(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteMusicMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2023(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadMusicMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2024([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadMusicMemWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2025([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadMusicMemByMemImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2026(nint arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_PlayMusicMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2027(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_StopMusicMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2028(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckMusicMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2029(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetVolumeMusicMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2030(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMusicMemPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2031(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_InitMusicMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2032();

    [DllImport(LibraryName, EntryPoint = "dxn_ProcessMusicMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2033();

    [DllImport(LibraryName, EntryPoint = "dxn_PlayMusic", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2034([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_PlayMusicWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2035([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_PlayMusicByMemImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2036(nint arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetVolumeMusic", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2037(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_StopMusic", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2038();

    [DllImport(LibraryName, EntryPoint = "dxn_CheckMusic", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2039();

    [DllImport(LibraryName, EntryPoint = "dxn_GetMusicPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2040();

    [DllImport(LibraryName, EntryPoint = "dxn_SelectMidiMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2041(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseDXArchiveFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2042(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDXArchivePriority", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2043(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDXArchiveExtension", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2044([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDXArchiveExtensionWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2045([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDXArchiveKeyString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2046([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDXArchiveKeyStringWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2047([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DXArchivePreLoad", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2048([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DXArchivePreLoadWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2049([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_DXArchiveCheckIdle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2050([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_DXArchiveCheckIdleWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2051([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DXArchiveRelease", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2052([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_DXArchiveReleaseWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2053([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DXArchiveCheckFile", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2054([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DXArchiveCheckFileWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2055([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_DXArchiveSetMemImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2056(nint arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_DXArchiveSetMemImageWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2057(nint arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_DXArchiveReleaseMemImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2058(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_HashCRC32", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern uint Native_2059(nint arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1LoadModel", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2060([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1LoadModelWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2061([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1LoadModelFromMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2062(nint arg0, int arg1, nint arg2, nint arg3, nint arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1DuplicateModel", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2063(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1CreateCloneModel", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2064(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1CreateSimpleModel", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2065(nint arg0, int arg1, nint arg2, int arg3, nint arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1DeleteModel", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2066(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1InitModel", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2067();

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetLoadModelReMakeNormal", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2068(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetLoadModelReMakeNormalSmoothingAngle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2069(float arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetLoadModelIgnoreScaling", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2070(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetLoadModelPositionOptimize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2071(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetLoadModelNotEqNormalSide_AddZeroAreaPolygon", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2072(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetLoadModelUsePhysicsMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2073(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetLoadModelPhysicsWorldGravity", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2074(float arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetLoadModelPhysicsWorldGravity", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2075();

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetLoadCalcPhysicsWorldGravity", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2076(int arg0, VECTOR arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetLoadCalcPhysicsWorldGravity", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_2077(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetLoadModelPhysicsCalcPrecision", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2078(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetLoadModel_PMD_PMX_AnimationFPSMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2079(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1AddLoadModelDisablePhysicsNameWord", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2080([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1AddLoadModelDisablePhysicsNameWordWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2081([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1ResetLoadModelDisablePhysicsNameWord", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2082();

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetLoadModelDisablePhysicsNameWordMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2083(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetLoadModelAnimFilePath", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2084([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetLoadModelAnimFilePathWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2085([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetLoadModelUsePackDraw", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2086(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetLoadModelTriangleListUseMaxBoneNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2087(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetLoadModelTextureLoad", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2088(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetLoadModelIgnoreIK", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2089(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SaveModelToMV1File", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2090(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SaveModelToMV1FileWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2091(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2, int arg3, int arg4, int arg5, int arg6, int arg7, int arg8, int arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SaveModelToXFile", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2092(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SaveModelToXFileWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2093(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetNotSaveTopFrameName", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2094([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetNotSaveTopFrameNameWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2095([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1DrawModel", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2096(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1DrawFrame", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2097(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1DrawMesh", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2098(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1DrawTriangleList", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2099(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1DrawModelDebug", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2100(int arg0, uint arg1, int arg2, float arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetUseOrigShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2101(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetDrawMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2102(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetSemiTransDrawMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2103(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetLocalWorldMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_2104(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetLocalWorldMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_2105(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2106(int arg0, VECTOR arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetPositionD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2107(int arg0, VECTOR_D arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_2108(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetPositionD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Native_2109(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2110(int arg0, VECTOR arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_2111(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetRotationXYZ", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2112(int arg0, VECTOR arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetRotationXYZ", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_2113(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetRotationZYAxis", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2114(int arg0, VECTOR arg1, VECTOR arg2, float arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetRotationYUseDir", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2115(int arg0, VECTOR arg1, float arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetRotationMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2116(int arg0, MATRIX arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetRotationMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_2117(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2118(int arg0, MATRIX arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2119(int arg0, MATRIX_D arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_2120(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_2121(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetVisible", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2122(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetVisible", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2123(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMeshCategoryVisible", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2124(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMeshCategoryVisible", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2125(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetDifColorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2126(int arg0, COLOR_F arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetDifColorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_2127(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetSpcColorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2128(int arg0, COLOR_F arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetSpcColorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_2129(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetEmiColorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2130(int arg0, COLOR_F arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetEmiColorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_2131(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetAmbColorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2132(int arg0, COLOR_F arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAmbColorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_2133(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetSemiTransState", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2134(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetOpacityRate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2135(int arg0, float arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetOpacityRate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2136(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetUseDrawMulAlphaColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2137(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetUseDrawMulAlphaColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2138(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetUseZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2139(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetWriteZBuffer", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2140(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetZBufferCmpType", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2141(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetZBias", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2142(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetUseVertDifColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2143(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetUseVertSpcColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2144(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetSampleFilterMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2145(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaxAnisotropy", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2146(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetWireFrameDrawFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2147(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1RefreshVertColorFromMaterial", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2148(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetPhysicsWorldGravity", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2149(int arg0, VECTOR arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1PhysicsCalculation", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2150(int arg0, float arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1PhysicsResetState", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2151(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetPrioritizePhysicsOverAnimFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2152(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetUseShapeFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2153(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialNumberOrderFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2154(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1AttachAnim", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2155(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1DetachAnim", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2156(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetAttachAnimTime", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2157(int arg0, int arg1, float arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAttachAnimTime", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2158(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAttachAnimTotalTime", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2159(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetAttachAnimBlendRate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2160(int arg0, int arg1, float arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAttachAnimBlendRate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2161(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetAttachAnimBlendRateToFrame", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2162(int arg0, int arg1, int arg2, float arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAttachAnimBlendRateToFrame", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2163(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetAttachAnimTimeToFrame", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2164(int arg0, int arg1, int arg2, float arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAttachAnimTimeToFrame", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2165(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAttachAnim", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2166(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetAttachAnimUseShapeFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2167(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAttachAnimUseShapeFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2168(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAttachAnimFrameLocalPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_2169(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAttachAnimFrameLocalMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_2170(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2171(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimName", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2172(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetAnimName", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2173(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetAnimNameWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2174(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimIndex", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2175(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimIndexWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2176(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimTotalTime", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2177(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimTargetFrameNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2178(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimTargetFrameName", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2179(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimTargetFrame", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2180(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimTargetFrameKeySetNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2181(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimTargetFrameKeySet", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2182(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimKeySetNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2183(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimKeySetType", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2184(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimKeySetDataType", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2185(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimKeySetTimeType", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2186(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimKeySetDataNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2187(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimKeyDataTime", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2188(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimKeyDataIndexFromTime", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2189(int arg0, int arg1, float arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimKeyDataToQuaternion", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern FLOAT4 Native_2190(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimKeyDataToQuaternionFromTime", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern FLOAT4 Native_2191(int arg0, int arg1, float arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimKeyDataToVector", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_2192(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimKeyDataToVectorFromTime", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_2193(int arg0, int arg1, float arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimKeyDataToMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_2194(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimKeyDataToMatrixFromTime", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_2195(int arg0, int arg1, float arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimKeyDataToFlat", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2196(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimKeyDataToFlatFromTime", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2197(int arg0, int arg1, float arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimKeyDataToLinear", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2198(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetAnimKeyDataToLinearFromTime", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2199(int arg0, int arg1, float arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2200(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialName", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2201(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialTypeAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2202(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialType", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2203(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialType", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2204(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialTypeParamAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2205(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialTypeParam", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2206(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialDifColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2207(int arg0, int arg1, COLOR_F arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialDifColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_2208(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialSpcColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2209(int arg0, int arg1, COLOR_F arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialSpcColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_2210(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialEmiColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2211(int arg0, int arg1, COLOR_F arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialEmiColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_2212(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialAmbColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2213(int arg0, int arg1, COLOR_F arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialAmbColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_2214(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialSpcPower", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2215(int arg0, int arg1, float arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialSpcPower", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2216(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialDifMapTexture", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2217(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialDifMapTexture", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2218(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialSubDifMapTexture", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2219(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialSubDifMapTexture", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2220(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialSpcMapTexture", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2221(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialSpcMapTexture", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2222(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialNormalMapTexture", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2223(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialNormalMapTexture", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2224(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialEmissiveMapTexture", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2225(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialEmissiveMapTexture", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2226(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialShininessMapTexture", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2227(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialShininessMapTexture", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2228(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialReflectionFactorMapTexture", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2229(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialReflectionFactorMapTexture", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2230(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialDifGradTexture", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2231(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialDifGradTexture", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2232(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialSpcGradTexture", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2233(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialSpcGradTexture", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2234(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialSphereMapTexture", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2235(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialSphereMapTexture", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2236(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialDifGradBlendTypeAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2237(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialDifGradBlendType", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2238(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialDifGradBlendType", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2239(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialSpcGradBlendTypeAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2240(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialSpcGradBlendType", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2241(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialSpcGradBlendType", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2242(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialSphereMapBlendTypeAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2243(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialSphereMapBlendType", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2244(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialSphereMapBlendType", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2245(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialOutLineWidthAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2246(int arg0, float arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialOutLineWidth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2247(int arg0, int arg1, float arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialOutLineWidth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2248(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialOutLineDotWidthAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2249(int arg0, float arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialOutLineDotWidth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2250(int arg0, int arg1, float arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialOutLineDotWidth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2251(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialOutLineColorAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2252(int arg0, COLOR_F arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialOutLineColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2253(int arg0, int arg1, COLOR_F arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialOutLineColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_2254(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialDrawBlendModeAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2255(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialDrawBlendMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2256(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialDrawBlendMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2257(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialDrawBlendParamAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2258(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialDrawBlendParam", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2259(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialDrawBlendParam", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2260(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialDrawAlphaTestAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2261(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialDrawAlphaTest", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2262(int arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialDrawAlphaTestEnable", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2263(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialDrawAlphaTestMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2264(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialDrawAlphaTestParam", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2265(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialDrawAddColorAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2266(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMaterialDrawAddColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2267(int arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMaterialDrawAddColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2268(int arg0, int arg1, nint arg2, nint arg3, nint arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetTextureNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2269(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetTextureName", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2270(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetTextureColorFilePath", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2271(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetTextureColorFilePathWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2272(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetTextureColorFilePath", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2273(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetTextureAlphaFilePath", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2274(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetTextureAlphaFilePathWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2275(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetTextureAlphaFilePath", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2276(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetTextureGraphHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2277(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetTextureGraphHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2278(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetTextureAddressMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2279(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetTextureAddressModeU", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2280(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetTextureAddressModeV", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2281(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetTextureWidth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2282(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetTextureHeight", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2283(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetTextureSemiTransState", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2284(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetTextureBumpImageFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2285(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetTextureBumpImageFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2286(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetTextureBumpImageNextPixelLength", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2287(int arg0, int arg1, float arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetTextureBumpImageNextPixelLength", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2288(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetTextureSampleFilterMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2289(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetTextureSampleFilterMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2290(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1AddTexture", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2291(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3, nint arg4, nint arg5, int arg6, int arg7, int arg8, int arg9, float arg10, int arg11, int arg12);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1AddTextureWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2292(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2, [MarshalAs(UnmanagedType.LPWStr)] string? arg3, nuint arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5, nuint arg6, nint arg7, nint arg8, int arg9, int arg10, int arg11, int arg12, float arg13, int arg14, int arg15);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1AddTextureGraphHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2293(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2, int arg3, int arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1LoadTexture", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2294([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1LoadTextureWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2295([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2296(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SearchFrame", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2297(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SearchFrameWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2298(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SearchFrameChild", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2299(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SearchFrameChildWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2300(int arg0, int arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameName", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2301(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameName2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2302(int arg0, int arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameParent", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2303(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameChildNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2304(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameChild", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2305(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFramePosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_2306(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFramePositionD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Native_2307(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameBaseLocalMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_2308(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameBaseLocalMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_2309(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameLocalMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_2310(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameLocalMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_2311(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameLocalWorldMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_2312(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameLocalWorldMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX_D Native_2313(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetFrameUserLocalMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2314(int arg0, int arg1, MATRIX arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetFrameUserLocalMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2315(int arg0, int arg1, MATRIX_D arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1ResetFrameUserLocalMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2316(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetFrameUserLocalWorldMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2317(int arg0, int arg1, MATRIX arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetFrameUserLocalWorldMatrixD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2318(int arg0, int arg1, MATRIX_D arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1ResetFrameUserLocalWorldMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2319(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameMaxVertexLocalPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_2320(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameMaxVertexLocalPositionD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Native_2321(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameMinVertexLocalPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_2322(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameMinVertexLocalPositionD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Native_2323(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameAvgVertexLocalPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_2324(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameAvgVertexLocalPositionD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Native_2325(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameVertexNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2326(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameTriangleNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2327(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameMeshNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2328(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameMesh", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2329(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetFrameVisible", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2330(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameVisible", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2331(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetFrameDifColorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2332(int arg0, int arg1, COLOR_F arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetFrameSpcColorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2333(int arg0, int arg1, COLOR_F arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetFrameEmiColorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2334(int arg0, int arg1, COLOR_F arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetFrameAmbColorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2335(int arg0, int arg1, COLOR_F arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameDifColorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_2336(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameSpcColorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_2337(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameEmiColorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_2338(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameAmbColorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_2339(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameSemiTransState", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2340(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetFrameOpacityRate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2341(int arg0, int arg1, float arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameOpacityRate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2342(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetFrameBaseVisible", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2343(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetFrameBaseVisible", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2344(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetFrameTextureAddressTransform", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2345(int arg0, int arg1, float arg2, float arg3, float arg4, float arg5, float arg6, float arg7, float arg8);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetFrameTextureAddressTransformMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2346(int arg0, int arg1, MATRIX arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1ResetFrameTextureAddressTransform", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2347(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMeshNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2348(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMeshMaterial", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2349(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMeshVertexNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2350(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMeshTriangleNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2351(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMeshVisible", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2352(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMeshVisible", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2353(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMeshDifColorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2354(int arg0, int arg1, COLOR_F arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMeshSpcColorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2355(int arg0, int arg1, COLOR_F arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMeshEmiColorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2356(int arg0, int arg1, COLOR_F arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMeshAmbColorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2357(int arg0, int arg1, COLOR_F arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMeshDifColorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_2358(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMeshSpcColorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_2359(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMeshEmiColorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_2360(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMeshAmbColorScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern COLOR_F Native_2361(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMeshOpacityRate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2362(int arg0, int arg1, float arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMeshOpacityRate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2363(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMeshDrawBlendMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2364(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMeshDrawBlendParam", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2365(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMeshDrawBlendMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2366(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMeshDrawBlendParam", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2367(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMeshBaseVisible", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2368(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMeshBaseVisible", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2369(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMeshBackCulling", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2370(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMeshBackCulling", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2371(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMeshMaxPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_2372(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMeshMinPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Native_2373(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMeshTListNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2374(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMeshTList", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2375(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMeshSemiTransState", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2376(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMeshUseVertDifColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2377(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetMeshUseVertSpcColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2378(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMeshUseVertDifColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2379(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMeshUseVertSpcColor", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2380(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetMeshShapeFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2381(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetShapeNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2382(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SearchShape", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2383(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SearchShapeWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2384(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetShapeName", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2385(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetShapeTargetMeshNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2386(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetShapeTargetMesh", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2387(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetShapeRate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2388(int arg0, int arg1, float arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetShapeRate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2389(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetShapeApplyRate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2390(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetTriangleListNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2391(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetTriangleListVertexType", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2392(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetTriangleListPolygonNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2393(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetTriangleListVertexNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2394(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetTriangleListLocalWorldMatrixNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2395(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetTriangleListLocalWorldMatrix", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MATRIX Native_2396(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetTriangleListPolygonVertexPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2397(int arg0, int arg1, int arg2,
        [Out, MarshalAs(UnmanagedType.LPArray)] VECTOR[]? arg3,
        [Out, MarshalAs(UnmanagedType.LPArray)] float[]? arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetTriangleListUseMaterial", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2398(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetupCollInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2399(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1TerminateCollInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2400(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1RefreshCollInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2401(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1CollCheck_Line", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MV1_COLL_RESULT_POLY Native_2402(int arg0, int arg1, VECTOR arg2, VECTOR arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1CollCheck_LineDim", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MV1_COLL_RESULT_POLY_DIM Native_2403(int arg0, int arg1, VECTOR arg2, VECTOR arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1CollCheck_Sphere", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MV1_COLL_RESULT_POLY_DIM Native_2404(int arg0, int arg1, VECTOR arg2, float arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1CollCheck_Capsule", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MV1_COLL_RESULT_POLY_DIM Native_2405(int arg0, int arg1, VECTOR arg2, VECTOR arg3, float arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1CollCheck_Triangle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MV1_COLL_RESULT_POLY_DIM Native_2406(int arg0, int arg1, VECTOR arg2, VECTOR arg3, VECTOR arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1CollCheck_GetResultPoly", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MV1_COLL_RESULT_POLY Native_2407(MV1_COLL_RESULT_POLY_DIM arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1CollResultPolyDimTerminate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2408(MV1_COLL_RESULT_POLY_DIM arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1SetupReferenceMesh", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2409(int arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1TerminateReferenceMesh", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2410(int arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1RefreshReferenceMesh", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2411(int arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_MV1GetReferenceMesh", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern MV1_REF_POLYGONLIST Native_2412(int arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_SetCubism4CoreDLLPath", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2413([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_SetCubism4CoreDLLPathWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2414([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_SetCubism3CoreDLLPath", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2415([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_SetCubism3CoreDLLPathWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2416([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_RenderBegin", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2417();

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_RenderEnd", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2418();

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_LoadModel", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2419([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_LoadModelWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2420([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_DeleteModel", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2421(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_InitModel", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2422();

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_SetUserShader", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2423(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_DrawCallback", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2424(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_SetUseAutoScaling", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2425(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_SetUseAutoCentering", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2426(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_SetUseReverseYAxis", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2427(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_Update", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2428(int arg0, float arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_SetTranslate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2429(int arg0, float arg1, float arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_SetExtendRate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2430(int arg0, float arg1, float arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_SetRotate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2431(int arg0, float arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_Draw", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2432(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_StartMotion", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2433(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2, float arg3, float arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_StartMotionWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2434(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2, int arg3, float arg4, float arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetLastPlayMotionNo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2435(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_IsMotionFinished", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2436(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetMotionPlayTime", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2437(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_SetExpression", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2438(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_SetExpressionWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2439(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_HitTest", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2440(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, float arg2, float arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_HitTestWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2441(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2, float arg3, float arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetParameterCount", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2442(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetParameterId", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2443(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetParameterValue", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2444(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetParameterValueWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2445(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_SetParameterValue", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2446(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, float arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_SetParameterValueWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2447(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2, float arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetHitAreasCount", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2448(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetHitAreaName", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2449(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetPhysicsFileName", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2450(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetPoseFileName", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2451(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetExpressionCount", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2452(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetExpressionName", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2453(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetExpressionFileName", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2454(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetMotionGroupCount", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2455(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetMotionGroupName", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2456(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetMotionCount", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2457(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetMotionCountWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2458(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetMotionFileName", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2459(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetMotionFileNameWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2460(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetMotionSoundFileName", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2461(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetMotionSoundFileNameWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2462(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetMotionFadeInTimeValue", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2463(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetMotionFadeInTimeValueWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2464(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetMotionFadeOutTimeValue", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2465(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetMotionFadeOutTimeValueWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2466(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetUserDataFile", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2467(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetEyeBlinkParameterCount", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2468(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetEyeBlinkParameterId", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2469(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetLipSyncParameterCount", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2470(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetLipSyncParameterId", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2471(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetCanvasWidth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2472(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_Live2D_Model_GetCanvasHeight", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Native_2473(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetResourceInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2474([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nint arg2, nint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetResourceInfoWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2475([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, nint arg4, nint arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_GetResourceIDString", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2476(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetWindowCRect", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2477(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetWindowClientRect", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2478(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetWindowFrameRect", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2479(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetWindowActiveFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2480();

    [DllImport(LibraryName, EntryPoint = "dxn_GetWindowMinSizeFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2481();

    [DllImport(LibraryName, EntryPoint = "dxn_GetWindowMaxSizeFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2482();

    [DllImport(LibraryName, EntryPoint = "dxn_GetActiveFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2483();

    [DllImport(LibraryName, EntryPoint = "dxn_GetMainWindowHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2484();

    [DllImport(LibraryName, EntryPoint = "dxn_GetWindowModeFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2485();

    [DllImport(LibraryName, EntryPoint = "dxn_GetDefaultState", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2486(nint arg0, nint arg1, nint arg2, nint arg3, nint arg4, nint arg5, nint arg6, nint arg7, nint arg8, nint arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMonitorDpi", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2487(nint arg0, nint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetNoActiveState", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2488(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMouseDispFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2489();

    [DllImport(LibraryName, EntryPoint = "dxn_GetAlwaysRunFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2490();

    [DllImport(LibraryName, EntryPoint = "dxn_GetSystemInfo_", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2491(nint arg0, nint arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetPcInfo", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2492(nint arg0, nint arg1, nint arg2, nint arg3, nint arg4, nint arg5, nint arg6, nint arg7, nint arg8, nint arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_GetWindowOSVersion", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2493();

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseMMXFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2494();

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseSSEFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2495();

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseSSE2Flag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2496();

    [DllImport(LibraryName, EntryPoint = "dxn_GetWindowCloseFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2497();

    [DllImport(LibraryName, EntryPoint = "dxn_GetTaskInstance", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2498();

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseWindowRgnFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2499();

    [DllImport(LibraryName, EntryPoint = "dxn_GetWindowSizeChangeEnableFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2500(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetWindowSizeExtendRate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Native_2501(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetWindowSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2502(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetWindowEdgeWidth", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2503(nint arg0, nint arg1, nint arg2, nint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_GetWindowPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2504(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetWindowUserCloseFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2505(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckWindowMaximizeButtonInput", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2506(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetNotDrawFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2507();

    [DllImport(LibraryName, EntryPoint = "dxn_GetPaintMessageFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2508();

    [DllImport(LibraryName, EntryPoint = "dxn_GetValidHiPerformanceCounter", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2509();

    [DllImport(LibraryName, EntryPoint = "dxn_GetInputSystemChar", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern char Native_2510(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ChangeWindowMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2511(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseCharSet", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2512(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadPauseGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2513([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadPauseGraphWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2514([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadPauseGraphFromMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2515(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetActiveStateChangeCallBackFunction", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2516(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWindowText", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2517([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWindowTextDX", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2518([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWindowTextWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2519([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMainWindowText", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2520([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMainWindowTextWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2521([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMainWindowClassName", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2522([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMainWindowClassNameWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2523([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWindowIconID", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2524(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWindowIconHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2525(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseASyncChangeWindowModeFunction", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2526(int arg0, nint arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetShutdownCallbackFunction", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2527(nint arg0, nint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWindowStyleMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2528(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWindowZOrder", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2529(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWindowSizeChangeEnableFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2530(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWindowSizeExtendRate", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2531(double arg0, double arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWindowSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2532(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWindowMaxSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2533(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWindowMinSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2534(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWindowPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2535(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetSysCommandOffFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2536(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetSysCommandOffFlagWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2537(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWindowMaximizeButtonBehavior", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2538(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetHookWinProc", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2539(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseHookWinProcReturnValue", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2540(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDoubleStartValidFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2541(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckDoubleStart", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2542();

    [DllImport(LibraryName, EntryPoint = "dxn_AddMessageTakeOverWindow", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2543(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SubMessageTakeOverWindow", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2544(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWindowInitPosition", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2545(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetNotWinFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2546(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDialogBoxHandle", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2547(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWindowVisibleFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2548(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWindowMinimizeFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2549(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWindowUserCloseEnableFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2550(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseBorderlessWindowFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2551(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDxLibEndPostQuitMessageFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2552(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUserWindow", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2553(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUserChildWindow", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2554(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUserWindowMessageProcessDXLibFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2555(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseFPUPreserveFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2556(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetValidMousePointerWindowOutClientAreaMoveFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2557(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseBackBufferTransColorFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2558(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseUpdateLayerdWindowFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2559(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseMouseEventTransparentWindowFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2560(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetResourceModule", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2561(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseDxLibWM_PAINTProcess", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2562(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWindows10_WM_CHAR_CancelTime", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2563(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseWindows10_WM_CHAR_CancelTime", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2564(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDragFileValidFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2565(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_DragFileInfoClear", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2566();

    [DllImport(LibraryName, EntryPoint = "dxn_GetDragFilePath", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2567(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDragFileNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2568();

    [DllImport(LibraryName, EntryPoint = "dxn_CreateRgnFromGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2569(int arg0, int arg1, nint arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateRgnFromBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2570(nint arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWindowRgnGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2571([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWindowRgnGraphWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2572([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_UpdateTransColorWindowRgn", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2573();

    [DllImport(LibraryName, EntryPoint = "dxn_SetupToolBar", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2574([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetupToolBarWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2575([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_AddToolBarButton", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2576(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_AddToolBarSep", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2577();

    [DllImport(LibraryName, EntryPoint = "dxn_GetToolBarButtonState", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2578(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetToolBarButtonState", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2579(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteAllToolBarButton", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2580();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseMenuFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2581(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseKeyAccelFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2582(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_AddKeyAccel", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2583([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_AddKeyAccelWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2584([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3, int arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_AddKeyAccel_Name", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2585([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_AddKeyAccel_NameWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2586([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3, int arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_AddKeyAccel_ID", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2587(int arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_ClearKeyAccel", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2588();

    [DllImport(LibraryName, EntryPoint = "dxn_AddMenuItem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2589(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2, int arg3, [MarshalAs(UnmanagedType.LPWStr)] string? arg4, int arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_AddMenuItemWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2590(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2, int arg3, int arg4, [MarshalAs(UnmanagedType.LPWStr)] string? arg5, nuint arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteMenuItem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2591([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteMenuItemWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2592([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckMenuItemSelect", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2593([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckMenuItemSelectWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2594([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMenuItemEnable", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2595([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMenuItemEnableWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2596([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMenuItemMark", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2597([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMenuItemMarkWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2598([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckMenuItemSelectAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2599();

    [DllImport(LibraryName, EntryPoint = "dxn_AddMenuItem_Name", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2600([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_AddMenuItem_NameWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2601([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_AddMenuLine_Name", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2602([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_AddMenuLine_NameWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2603([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_InsertMenuItem_Name", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2604([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_InsertMenuItem_NameWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2605([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_InsertMenuLine_Name", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2606([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_InsertMenuLine_NameWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2607([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteMenuItem_Name", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2608([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteMenuItem_NameWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2609([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckMenuItemSelect_Name", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2610([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckMenuItemSelect_NameWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2611([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMenuItemEnable_Name", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2612([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMenuItemEnable_NameWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2613([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMenuItemMark_Name", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2614([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMenuItemMark_NameWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2615([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_AddMenuItem_ID", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2616(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_AddMenuItem_IDWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2617(int arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, nuint arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_AddMenuLine_ID", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2618(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_InsertMenuItem_ID", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2619(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_InsertMenuLine_ID", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2620(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteMenuItem_ID", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2621(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CheckMenuItemSelect_ID", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2622(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMenuItemEnable_ID", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2623(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMenuItemMark_ID", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2624(int arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_DeleteMenuItemAll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2625();

    [DllImport(LibraryName, EntryPoint = "dxn_ClearMenuItemSelect", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2626();

    [DllImport(LibraryName, EntryPoint = "dxn_GetMenuItemID", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2627([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMenuItemIDDX", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2628([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMenuItemIDWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2629([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetMenuItemName", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2630(int arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadMenuResource", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2631(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMenuItemSelectCallBackFunction", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2632(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetWindowMenu", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2633(int arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDisplayMenuFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2634(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDisplayMenuFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2635();

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseMenuFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2636();

    [DllImport(LibraryName, EntryPoint = "dxn_SetAutoMenuDisplayFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2637(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetWinSockLastError", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2638();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseTSFFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2639(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetKeyExclusiveCooperativeLevelFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2640(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetKeyboardNotDirectInputFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2641(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseDirectInputFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2642(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetDirectInputMouseMode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2643(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseXInputFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2644(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseXboxControllerDirectInputFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2645(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetJoypadGUID", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2646(int arg0, nint arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetJoypadName", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2647(int arg0, nint arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvertKeyCodeToVirtualKey", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2648(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvertVirtualKeyToKeyCode", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2649(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadGraphToResource__1", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2650(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadDivGraphToResource__1", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2651(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, nint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadDivGraphFToResource__1", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2652(int arg0, int arg1, int arg2, int arg3, float arg4, float arg5, nint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadGraphToResource__2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2653([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadGraphToResourceWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2654([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadDivGraphToResource__2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2655([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2, int arg3, int arg4, int arg5, int arg6, nint arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadDivGraphToResourceWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2656([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, int arg4, int arg5, int arg6, int arg7, int arg8, nint arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadDivGraphFToResource__2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2657([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2, int arg3, int arg4, float arg5, float arg6, nint arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadDivGraphFToResourceWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2658([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, int arg4, int arg5, int arg6, float arg7, float arg8, nint arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadGraphToResource2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2659([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadGraphToResourceWithStrLen2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2660([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadDivGraphToResource2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2661([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2, int arg3, int arg4, int arg5, int arg6, nint arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadDivGraphToResourceWithStrLen2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2662([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, int arg4, int arg5, int arg6, int arg7, int arg8, nint arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadDivGraphFToResource2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2663([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2, int arg3, int arg4, float arg5, float arg6, nint arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadDivGraphFToResourceWithStrLen2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2664([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, int arg4, int arg5, int arg6, float arg7, float arg8, nint arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateGraphFromID3D11Texture2D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2665(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetGraphIDirect3DTexture9", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2666(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetGraphID3D11Texture2D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2667(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetGraphID3D11RenderTargetView", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2668(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetGraphID3D11DepthStencilView", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2669(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_BltBackScreenToWindow", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2670(nint arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_BltRectBackScreenToWindow", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2671(nint arg0, RECT arg1, RECT arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetScreenFlipTargetWindow", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2672(nint arg0, double arg1, double arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDesktopScreenGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2673(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDesktopScreenGraphMemImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2674(int arg0, int arg1, int arg2, int arg3, nint arg4, nint arg5, nint arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_GetOtherWindowGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2675(nint arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_SetMultiThreadFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2676(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseDirectDrawDeviceIndex", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2677(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetAeroDisableFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2678(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseDirect3D9Ex", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2679(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseDirect3D11", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2680(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseDirect3D11MinFeatureLevel", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2681(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseDirect3D11WARPDriver", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2682(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseDirect3DVersion", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2683(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseDirect3DVersion", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2684();

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseDirect3D11FeatureLevel", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2685();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseDirect3D11AdapterIndex", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2686(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseDirect3D11AdapterLUID", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2687(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseDirect3D11AdapterLUID", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern LUID Native_2688();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseDirect3D11BGRASupport", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2689(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseDirect3D11BGRASupport", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2690();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseDirectDrawFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2691(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseGDIFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2692(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseGDIFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2693();

    [DllImport(LibraryName, EntryPoint = "dxn_SetDDrawUseGuid", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2694(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseDDrawObj", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2695();

    [DllImport(LibraryName, EntryPoint = "dxn_GetDirectDrawDeviceGUID", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2696(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDirectDrawDeviceDescription", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2697(int arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDirectDrawDeviceNum", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2698();

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseDirect3DDevice9", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2699();

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseDirect3D9BackBufferSurface", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2700();

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseDirect3D11Device", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2701();

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseDirect3D11DeviceContext", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2702();

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseDirect3D11BackBufferTexture2D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2703();

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseDirect3D11BackBufferRenderTargetView", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2704();

    [DllImport(LibraryName, EntryPoint = "dxn_GetUseDirect3D11DepthStencilTexture2D", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2705();

    [DllImport(LibraryName, EntryPoint = "dxn_SetDrawScreen_ID3D11RenderTargetView", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2706(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_RefreshDxLibDirect3DSetting", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2707();

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseDirect3D11SwapEffect", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2708(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseMediaFoundationFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2709(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_ColorKaiseki", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2710(nint arg0, nint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_BmpBltToMask", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2711(nint arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_AddFontFile", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2712([MarshalAs(UnmanagedType.LPWStr)] string? arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_AddFontFileWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2713([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_AddFontFileFromMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2714(nint arg0, int arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_RemoveFontFile", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2715(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateFontDataFile", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2716([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2, int arg3, int arg4, int arg5, int arg6, [MarshalAs(UnmanagedType.LPWStr)] string? arg7);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateFontDataFileWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2717([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, int arg4, int arg5, int arg6, int arg7, int arg8, [MarshalAs(UnmanagedType.LPWStr)] string? arg9, nuint arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDIBGraph", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2718([MarshalAs(UnmanagedType.LPWStr)] string? arg0, int arg1, nint arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDIBGraphWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2719([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, int arg2, nint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDIBGraphToMem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2720(nint arg0, nint arg1, int arg2, nint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDIBGraph_plus_Alpha", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2721([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nint arg1, nint arg2, int arg3, nint arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDIBGraph_plus_AlphaWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2722([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, nint arg2, nint arg3, int arg4, nint arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDIBGraphVer2", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2723([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nint arg1, int arg2, int arg3, int arg4, nint arg5);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDIBGraphVer2WithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2724([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, nint arg2, int arg3, int arg4, int arg5, nint arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDIBGraphVer2_plus_Alpha", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2725([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nint arg1, int arg2, nint arg3, int arg4, int arg5, nint arg6, nint arg7, int arg8, nint arg9);

    [DllImport(LibraryName, EntryPoint = "dxn_CreateDIBGraphVer2_plus_AlphaWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2726([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, nint arg2, int arg3, nint arg4, int arg5, int arg6, nint arg7, nint arg8, int arg9, nint arg10);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvBitmapToGraphImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2727(nint arg0, nint arg1, nint arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_ConvGraphImageToBitmap", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2728(nint arg0, nint arg1, nint arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_UpdateLayerdWindowForBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2729(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_UpdateLayerdWindowForBaseImageRect", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2730(nint arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_UpdateLayerdWindowForPremultipliedAlphaBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2731(nint arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_UpdateLayerdWindowForPremultipliedAlphaBaseImageRect", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2732(nint arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDesktopScreenBaseImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2733(int arg0, int arg1, int arg2, int arg3, nint arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_UpdateLayerdWindowForSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2734(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_UpdateLayerdWindowForSoftImageRect", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2735(int arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_UpdateLayerdWindowForPremultipliedAlphaSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2736(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_UpdateLayerdWindowForPremultipliedAlphaSoftImageRect", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2737(int arg0, int arg1, int arg2, int arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDesktopScreenSoftImage", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2738(int arg0, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadSoundMemByResource", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2739([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadSoundMemByResourceWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2740([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseSoftwareMixingSoundFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2741(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetEnableXAudioFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2742(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetEnableWASAPIFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2743(int arg0, int arg1, int arg2, int arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_SetEnableASIOFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2744(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_SetUseASIODriverIndex", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2745(int arg0);

    [DllImport(LibraryName, EntryPoint = "dxn_SetEnableMMEwaveOutFlag", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2746(int arg0, int arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_GetDSoundObj", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern nint Native_2747();

    [DllImport(LibraryName, EntryPoint = "dxn_LoadMusicMemByResource", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2748([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1);

    [DllImport(LibraryName, EntryPoint = "dxn_LoadMusicMemByResourceWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2749([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3);

    [DllImport(LibraryName, EntryPoint = "dxn_PlayMusicByResource", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2750([MarshalAs(UnmanagedType.LPWStr)] string? arg0, [MarshalAs(UnmanagedType.LPWStr)] string? arg1, int arg2);

    [DllImport(LibraryName, EntryPoint = "dxn_PlayMusicByResourceWithStrLen", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern int Native_2751([MarshalAs(UnmanagedType.LPWStr)] string? arg0, nuint arg1, [MarshalAs(UnmanagedType.LPWStr)] string? arg2, nuint arg3, int arg4);

    [DllImport(LibraryName, EntryPoint = "dxn_MGetTranslateElem", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Inline_0000(MATRIX arg0);
    [DllImport(LibraryName, EntryPoint = "dxn_MGetTranslateElemD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Inline_0001(MATRIX_D arg0);
    [DllImport(LibraryName, EntryPoint = "dxn_VConvFtoD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Inline_0002(VECTOR arg0);
    [DllImport(LibraryName, EntryPoint = "dxn_VConvDtoF", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Inline_0003(VECTOR_D arg0);
    [DllImport(LibraryName, EntryPoint = "dxn_VGet", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Inline_0004(float arg0, float arg1, float arg2);
    [DllImport(LibraryName, EntryPoint = "dxn_VGetD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Inline_0005(double arg0, double arg1, double arg2);
    [DllImport(LibraryName, EntryPoint = "dxn_F2Get", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern FLOAT2 Inline_0006(float arg0, float arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_F4Get", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern FLOAT4 Inline_0007(float arg0, float arg1, float arg2, float arg3);
    [DllImport(LibraryName, EntryPoint = "dxn_D4Get", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern DOUBLE4 Inline_0008(double arg0, double arg1, double arg2, double arg3);
    [DllImport(LibraryName, EntryPoint = "dxn_VAdd", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Inline_0009(VECTOR arg0, VECTOR arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_VAddD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Inline_0010(VECTOR_D arg0, VECTOR_D arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_VSub", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Inline_0011(VECTOR arg0, VECTOR arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_VSubD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Inline_0012(VECTOR_D arg0, VECTOR_D arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_F2Add", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern FLOAT2 Inline_0013(FLOAT2 arg0, FLOAT2 arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_F4Add", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern FLOAT4 Inline_0014(FLOAT4 arg0, FLOAT4 arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_D4Add", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern DOUBLE4 Inline_0015(DOUBLE4 arg0, DOUBLE4 arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_F2Sub", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern FLOAT2 Inline_0016(FLOAT2 arg0, FLOAT2 arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_F4Sub", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern FLOAT4 Inline_0017(FLOAT4 arg0, FLOAT4 arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_D4Sub", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern DOUBLE4 Inline_0018(DOUBLE4 arg0, DOUBLE4 arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_VDot", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Inline_0019(VECTOR arg0, VECTOR arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_VDotD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Inline_0020(VECTOR_D arg0, VECTOR_D arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_VCross", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Inline_0021(VECTOR arg0, VECTOR arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_VCrossD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Inline_0022(VECTOR_D arg0, VECTOR_D arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_VScale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Inline_0023(VECTOR arg0, float arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_VScaleD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Inline_0024(VECTOR_D arg0, double arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_F2Scale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern FLOAT2 Inline_0025(FLOAT2 arg0, float arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_F4Scale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern FLOAT4 Inline_0026(FLOAT4 arg0, float arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_D4Scale", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern DOUBLE4 Inline_0027(DOUBLE4 arg0, double arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_VSquareSize", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern float Inline_0028(VECTOR arg0);
    [DllImport(LibraryName, EntryPoint = "dxn_VSquareSizeD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern double Inline_0029(VECTOR_D arg0);
    [DllImport(LibraryName, EntryPoint = "dxn_VTransform", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Inline_0030(VECTOR arg0, MATRIX arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_VTransformD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Inline_0031(VECTOR_D arg0, MATRIX_D arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_VTransformSR", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR Inline_0032(VECTOR arg0, MATRIX arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_VTransformSRD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern VECTOR_D Inline_0033(VECTOR_D arg0, MATRIX_D arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_QTCross", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern FLOAT4 Inline_0034(FLOAT4 arg0, FLOAT4 arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_QTCrossD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern DOUBLE4 Inline_0035(DOUBLE4 arg0, DOUBLE4 arg1);
    [DllImport(LibraryName, EntryPoint = "dxn_QTConj", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern FLOAT4 Inline_0036(FLOAT4 arg0);
    [DllImport(LibraryName, EntryPoint = "dxn_QTConjD", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true, CharSet = CharSet.Unicode)]
    internal static extern DOUBLE4 Inline_0037(DOUBLE4 arg0);

}
