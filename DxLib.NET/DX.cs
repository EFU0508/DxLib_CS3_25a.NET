using System.Runtime.InteropServices;

namespace DxLib.NET;

/// <summary>
/// DxLib 3.25a functions exposed through the Windows x64 native bridge.
/// </summary>
public static partial class DX
{
    public static int DxLib_Init()
    {
        return NativeMethods.Native_0000();
    }

    public static int DxLib_End()
    {
        return NativeMethods.Native_0001();
    }

    public static int DxLib_GlobalStructInitialize()
    {
        return NativeMethods.Native_0002();
    }

    public static int DxLib_IsInit()
    {
        return NativeMethods.Native_0003();
    }

    public static int GetLastErrorCode()
    {
        return NativeMethods.Native_0004();
    }

    public static int GetLastErrorMessage(nint stringBuffer, int stringBufferBytes)
    {
        return NativeMethods.Native_0005(stringBuffer, stringBufferBytes);
    }

    public static int ProcessMessage()
    {
        return NativeMethods.Native_0006();
    }

    public static int SetAlwaysRunFlag(int flag)
    {
        return NativeMethods.Native_0007(flag);
    }

    public static int SetNotDrawFlag(int flag)
    {
        return NativeMethods.Native_0008(flag);
    }

    public static int SetNotSoundFlag(int flag)
    {
        return NativeMethods.Native_0009(flag);
    }

    public static int SetNotInputFlag(int flag)
    {
        return NativeMethods.Native_0010(flag);
    }

    public static int WaitTimer(int waitTime)
    {
        return NativeMethods.Native_0011(waitTime);
    }

    public static int WaitKey()
    {
        return NativeMethods.Native_0012();
    }

    public static int SleepThread(int waitTime)
    {
        return NativeMethods.Native_0013(waitTime);
    }

    public static int GetNowCount(int useRDTSCFlag = FALSE)
    {
        return NativeMethods.Native_0014(useRDTSCFlag);
    }

    public static long GetNowHiPerformanceCount(int useRDTSCFlag = FALSE)
    {
        return NativeMethods.Native_0015(useRDTSCFlag);
    }

    public static ulong GetNowSysPerformanceCount()
    {
        return NativeMethods.Native_0016();
    }

    public static ulong GetSysPerformanceFrequency()
    {
        return NativeMethods.Native_0017();
    }

    public static ulong ConvSysPerformanceCountToSeconds(ulong count)
    {
        return NativeMethods.Native_0018(count);
    }

    public static ulong ConvSysPerformanceCountToMilliSeconds(ulong count)
    {
        return NativeMethods.Native_0019(count);
    }

    public static ulong ConvSysPerformanceCountToMicroSeconds(ulong count)
    {
        return NativeMethods.Native_0020(count);
    }

    public static ulong ConvSysPerformanceCountToNanoSeconds(ulong count)
    {
        return NativeMethods.Native_0021(count);
    }

    public static ulong ConvSecondsToSysPerformanceCount(ulong seconds)
    {
        return NativeMethods.Native_0022(seconds);
    }

    public static ulong ConvMilliSecondsToSysPerformanceCount(ulong milliSeconds)
    {
        return NativeMethods.Native_0023(milliSeconds);
    }

    public static ulong ConvMicroSecondsToSysPerformanceCount(ulong microSeconds)
    {
        return NativeMethods.Native_0024(microSeconds);
    }

    public static ulong ConvNanoSecondsToSysPerformanceCount(ulong nanoSeconds)
    {
        return NativeMethods.Native_0025(nanoSeconds);
    }

    public static int GetDateTime(out DATEDATA dateBuf)
    {
        return NativeMethods.Native_0026(out dateBuf);
    }

    public static int GetRand(int randMax)
    {
        return NativeMethods.Native_0027(randMax);
    }

    public static int SRand(int seed)
    {
        return NativeMethods.Native_0028(seed);
    }

    public static uint GetMersenneTwisterRand()
    {
        return NativeMethods.Native_0029();
    }

    public static nuint CreateRandHandle(int seed = -1)
    {
        return NativeMethods.Native_0030(seed);
    }

    public static int DeleteRandHandle(nuint randHandle)
    {
        return NativeMethods.Native_0031(randHandle);
    }

    public static int SRandHandle(nuint randHandle, int seed)
    {
        return NativeMethods.Native_0032(randHandle, seed);
    }

    public static int GetRandHandle(nuint randHandle, int randMax)
    {
        return NativeMethods.Native_0033(randHandle, randMax);
    }

    public static uint GetMersenneTwisterRandHandle(nuint randHandle)
    {
        return NativeMethods.Native_0034(randHandle);
    }

    public static int GetBatteryLifePercent()
    {
        return NativeMethods.Native_0035();
    }

    public static int GetClipboardText(nint destBuffer, int destBufferBytes = -1)
    {
        return NativeMethods.Native_0036(destBuffer, destBufferBytes);
    }

    public static int SetClipboardText([MarshalAs(UnmanagedType.LPWStr)] string? text)
    {
        return NativeMethods.Native_0037(text);
    }

    public static int SetClipboardTextWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? text, nuint textLength)
    {
        return NativeMethods.Native_0038(text, textLength);
    }

    public static int GetPrivateProfileStringDx([MarshalAs(UnmanagedType.LPWStr)] string? appName, [MarshalAs(UnmanagedType.LPWStr)] string? keyName, [MarshalAs(UnmanagedType.LPWStr)] string? defaultValue, nint returnedStringBuffer, nuint returnedStringBufferBytes, [MarshalAs(UnmanagedType.LPWStr)] string? iniFilePath, int iniFileCharCodeFormat = -1)
    {
        return NativeMethods.Native_0039(appName, keyName, defaultValue, returnedStringBuffer, returnedStringBufferBytes, iniFilePath, iniFileCharCodeFormat);
    }

    public static int GetPrivateProfileStringDxWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? appName, nuint appNameLength, [MarshalAs(UnmanagedType.LPWStr)] string? keyName, nuint keyNameLength, [MarshalAs(UnmanagedType.LPWStr)] string? defaultValue, nuint defaultLength, nint returnedStringBuffer, nuint returnedStringBufferBytes, [MarshalAs(UnmanagedType.LPWStr)] string? iniFilePath, nuint iniFilePathLength, int iniFileCharCodeFormat = -1)
    {
        return NativeMethods.Native_0040(appName, appNameLength, keyName, keyNameLength, defaultValue, defaultLength, returnedStringBuffer, returnedStringBufferBytes, iniFilePath, iniFilePathLength, iniFileCharCodeFormat);
    }

    public static int GetPrivateProfileIntDx([MarshalAs(UnmanagedType.LPWStr)] string? appName, [MarshalAs(UnmanagedType.LPWStr)] string? keyName, int defaultValue, [MarshalAs(UnmanagedType.LPWStr)] string? iniFilePath, int iniFileCharCodeFormat = -1)
    {
        return NativeMethods.Native_0041(appName, keyName, defaultValue, iniFilePath, iniFileCharCodeFormat);
    }

    public static int GetPrivateProfileIntDxWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? appName, nuint appNameLength, [MarshalAs(UnmanagedType.LPWStr)] string? keyName, nuint keyNameLength, int defaultValue, [MarshalAs(UnmanagedType.LPWStr)] string? iniFilePath, nuint iniFilePathLength, int iniFileCharCodeFormat = -1)
    {
        return NativeMethods.Native_0042(appName, appNameLength, keyName, keyNameLength, defaultValue, iniFilePath, iniFilePathLength, iniFileCharCodeFormat);
    }

    public static int GetPrivateProfileStringDxForMem([MarshalAs(UnmanagedType.LPWStr)] string? appName, [MarshalAs(UnmanagedType.LPWStr)] string? keyName, [MarshalAs(UnmanagedType.LPWStr)] string? defaultValue, nint returnedStringBuffer, nuint returnedStringBufferBytes, nint iniFileImage, nuint iniFileImageBytes, int iniFileCharCodeFormat = -1)
    {
        return NativeMethods.Native_0043(appName, keyName, defaultValue, returnedStringBuffer, returnedStringBufferBytes, iniFileImage, iniFileImageBytes, iniFileCharCodeFormat);
    }

    public static int GetPrivateProfileStringDxForMemWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? appName, nuint appNameLength, [MarshalAs(UnmanagedType.LPWStr)] string? keyName, nuint keyNameLength, [MarshalAs(UnmanagedType.LPWStr)] string? defaultValue, nuint defaultLength, nint returnedStringBuffer, nuint returnedStringBufferBytes, nint iniFileImage, nuint iniFileImageBytes, int iniFileCharCodeFormat = -1)
    {
        return NativeMethods.Native_0044(appName, appNameLength, keyName, keyNameLength, defaultValue, defaultLength, returnedStringBuffer, returnedStringBufferBytes, iniFileImage, iniFileImageBytes, iniFileCharCodeFormat);
    }

    public static int GetPrivateProfileIntDxForMem([MarshalAs(UnmanagedType.LPWStr)] string? appName, [MarshalAs(UnmanagedType.LPWStr)] string? keyName, int defaultValue, nint iniFileImage, nuint iniFileImageBytes, int iniFileCharCodeFormat = -1)
    {
        return NativeMethods.Native_0045(appName, keyName, defaultValue, iniFileImage, iniFileImageBytes, iniFileCharCodeFormat);
    }

    public static int GetPrivateProfileIntDxForMemWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? appName, nuint appNameLength, [MarshalAs(UnmanagedType.LPWStr)] string? keyName, nuint keyNameLength, int defaultValue, nint iniFileImage, nuint iniFileImageBytes, int iniFileCharCodeFormat = -1)
    {
        return NativeMethods.Native_0046(appName, appNameLength, keyName, keyNameLength, defaultValue, iniFileImage, iniFileImageBytes, iniFileCharCodeFormat);
    }

    public static int LogFileAdd([MarshalAs(UnmanagedType.LPWStr)] string? stringValue)
    {
        return NativeMethods.Native_0047(stringValue);
    }

    public static int LogFileAddWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength)
    {
        return NativeMethods.Native_0048(stringValue, stringLength);
    }

    public static int LogFileFmtAdd([MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_0049(formatString);
    }

    public static int LogFileTabAdd()
    {
        return NativeMethods.Native_0050();
    }

    public static int LogFileTabSub()
    {
        return NativeMethods.Native_0051();
    }

    public static int ErrorLogAdd([MarshalAs(UnmanagedType.LPWStr)] string? stringValue)
    {
        return NativeMethods.Native_0052(stringValue);
    }

    public static int ErrorLogFmtAdd([MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_0053(formatString);
    }

    public static int ErrorLogTabAdd()
    {
        return NativeMethods.Native_0054();
    }

    public static int ErrorLogTabSub()
    {
        return NativeMethods.Native_0055();
    }

    public static int SetUseTimeStampFlag(int useFlag)
    {
        return NativeMethods.Native_0056(useFlag);
    }

    public static int AppLogAdd([MarshalAs(UnmanagedType.LPWStr)] string? stringValue)
    {
        return NativeMethods.Native_0057(stringValue);
    }

    public static int SetOutApplicationLogValidFlag(int flag)
    {
        return NativeMethods.Native_0058(flag);
    }

    public static int SetOutApplicationSystemLogValidFlag(int flag)
    {
        return NativeMethods.Native_0059(flag);
    }

    public static int SetApplicationLogFileName([MarshalAs(UnmanagedType.LPWStr)] string? fileName)
    {
        return NativeMethods.Native_0060(fileName);
    }

    public static int SetApplicationLogFileNameWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength)
    {
        return NativeMethods.Native_0061(fileName, fileNameLength);
    }

    public static int SetApplicationLogSaveDirectory([MarshalAs(UnmanagedType.LPWStr)] string? directoryPath)
    {
        return NativeMethods.Native_0062(directoryPath);
    }

    public static int SetApplicationLogSaveDirectoryWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? directoryPath, nuint directoryPathLength)
    {
        return NativeMethods.Native_0063(directoryPath, directoryPathLength);
    }

    public static int SetUseDateNameLogFile(int flag)
    {
        return NativeMethods.Native_0064(flag);
    }

    public static int SetLogDrawOutFlag(int drawFlag)
    {
        return NativeMethods.Native_0065(drawFlag);
    }

    public static int GetLogDrawFlag()
    {
        return NativeMethods.Native_0066();
    }

    public static int SetLogFontSize(int size)
    {
        return NativeMethods.Native_0067(size);
    }

    public static int SetLogFontHandle(int fontHandle)
    {
        return NativeMethods.Native_0068(fontHandle);
    }

    public static int SetLogDrawArea(int x1, int y1, int x2, int y2)
    {
        return NativeMethods.Native_0069(x1, y1, x2, y2);
    }

    public static int printfDx([MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_0070(formatString);
    }

    public static int putsDx([MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int newLine = TRUE)
    {
        return NativeMethods.Native_0071(stringValue, newLine);
    }

    public static int putsDxWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, int newLine = TRUE)
    {
        return NativeMethods.Native_0072(stringValue, stringLength, newLine);
    }

    public static int clsDx()
    {
        return NativeMethods.Native_0073();
    }

    public static int setPrintColorDx(int color, int edgeColor = 0)
    {
        return NativeMethods.Native_0074(color, edgeColor);
    }

    public static int SetUseASyncLoadFlag(int flag)
    {
        return NativeMethods.Native_0075(flag);
    }

    public static int GetUseASyncLoadFlag()
    {
        return NativeMethods.Native_0076();
    }

    public static int CheckHandleASyncLoad(int handle)
    {
        return NativeMethods.Native_0077(handle);
    }

    public static int GetHandleASyncLoadResult(int handle)
    {
        return NativeMethods.Native_0078(handle);
    }

    public static int SetASyncLoadFinishDeleteFlag(int handle)
    {
        return NativeMethods.Native_0079(handle);
    }

    public static int SetASyncLoadFinishCallback(int handle, nint callback, nint data)
    {
        return NativeMethods.Native_0080(handle, callback, data);
    }

    public static int WaitHandleASyncLoad(int handle)
    {
        return NativeMethods.Native_0081(handle);
    }

    public static int WaitHandleASyncLoadAll()
    {
        return NativeMethods.Native_0082();
    }

    public static int GetASyncLoadNum()
    {
        return NativeMethods.Native_0083();
    }

    public static int SetASyncLoadThreadNum(int threadNum)
    {
        return NativeMethods.Native_0084(threadNum);
    }

    public static int SetDeleteHandleFlag(int handle, nint deleteFlag)
    {
        return NativeMethods.Native_0085(handle, deleteFlag);
    }

    public static int GetHandleNum(int handleType)
    {
        return NativeMethods.Native_0086(handleType);
    }

    public static int GetMaxHandleNum(int handleType)
    {
        return NativeMethods.Native_0087(handleType);
    }

    public static int DumpHandleInfo(int handleType)
    {
        return NativeMethods.Native_0088(handleType);
    }

    public static int SetMouseDispFlag(int dispFlag)
    {
        return NativeMethods.Native_0089(dispFlag);
    }

    public static int SetMouseDispIgnoreMenuFlag(int ignoreMenuFlag)
    {
        return NativeMethods.Native_0090(ignoreMenuFlag);
    }

    public static int GetMousePoint(out int x, out int y)
    {
        return NativeMethods.Native_0091(out x, out y);
    }

    public static int SetMousePoint(int pointX, int pointY)
    {
        return NativeMethods.Native_0092(pointX, pointY);
    }

    public static int GetMouseInput()
    {
        return NativeMethods.Native_0093();
    }

    public static int GetMouseWheelRotVol(int counterReset = TRUE)
    {
        return NativeMethods.Native_0094(counterReset);
    }

    public static int GetMouseHWheelRotVol(int counterReset = TRUE)
    {
        return NativeMethods.Native_0095(counterReset);
    }

    public static float GetMouseWheelRotVolF(int counterReset = TRUE)
    {
        return NativeMethods.Native_0096(counterReset);
    }

    public static float GetMouseHWheelRotVolF(int counterReset = TRUE)
    {
        return NativeMethods.Native_0097(counterReset);
    }

    public static int GetMouseInputLog(out int button, out int clickX, out int clickY, int logDelete = TRUE)
    {
        return NativeMethods.Native_0098(out button, out clickX, out clickY, logDelete);
    }

    public static int GetMouseInputLog2(out int button, out int clickX, out int clickY, out int logType, int logDelete = TRUE)
    {
        return NativeMethods.Native_0099(out button, out clickX, out clickY, out logType, logDelete);
    }

    public static int GetTouchInputNum()
    {
        return NativeMethods.Native_0100();
    }

    public static int GetTouchInput(int inputNo, out int positionX, out int positionY, out int iD, out int device, out float pressure)
    {
        return NativeMethods.Native_0101(inputNo, out positionX, out positionY, out iD, out device, out pressure);
    }

    public static int GetTouchInputLogNum()
    {
        return NativeMethods.Native_0102();
    }

    public static int ClearTouchInputLog()
    {
        return NativeMethods.Native_0103();
    }

    public static TOUCHINPUTDATA GetTouchInputLogOne(int peekFlag = FALSE)
    {
        return NativeMethods.Native_0104(peekFlag);
    }

    public static int GetTouchInputLog(TOUCHINPUTDATA[] touchData, int getNum, int peekFlag = FALSE)
    {
        return NativeMethods.Native_0105(touchData, getNum, peekFlag);
    }

    public static int GetTouchInputDownLogNum()
    {
        return NativeMethods.Native_0106();
    }

    public static int ClearTouchInputDownLog()
    {
        return NativeMethods.Native_0107();
    }

    public static TOUCHINPUTPOINT GetTouchInputDownLogOne(int peekFlag = FALSE)
    {
        return NativeMethods.Native_0108(peekFlag);
    }

    public static int GetTouchInputDownLog(TOUCHINPUTPOINT[] pointData, int getNum, int peekFlag = FALSE)
    {
        return NativeMethods.Native_0109(pointData, getNum, peekFlag);
    }

    public static int GetTouchInputUpLogNum()
    {
        return NativeMethods.Native_0110();
    }

    public static int ClearTouchInputUpLog()
    {
        return NativeMethods.Native_0111();
    }

    public static TOUCHINPUTPOINT GetTouchInputUpLogOne(int peekFlag = FALSE)
    {
        return NativeMethods.Native_0112(peekFlag);
    }

    public static int GetTouchInputUpLog(TOUCHINPUTPOINT[] pointData, int getNum, int peekFlag = FALSE)
    {
        return NativeMethods.Native_0113(pointData, getNum, peekFlag);
    }

    public static nint DxAlloc(nuint allocSize, nint file = 0, int line = -1)
    {
        return NativeMethods.Native_0114(allocSize, file, line);
    }

    public static nint DxAllocAligned(nuint allocSize, nuint alignment, nint file = 0, int line = -1)
    {
        return NativeMethods.Native_0115(allocSize, alignment, file, line);
    }

    public static nint DxCalloc(nuint allocSize, nint file = 0, int line = -1)
    {
        return NativeMethods.Native_0116(allocSize, file, line);
    }

    public static nint DxCallocAligned(nuint allocSize, nuint alignment, nint file = 0, int line = -1)
    {
        return NativeMethods.Native_0117(allocSize, alignment, file, line);
    }

    public static nint DxRealloc(nint memory, nuint allocSize, nint file = 0, int line = -1)
    {
        return NativeMethods.Native_0118(memory, allocSize, file, line);
    }

    public static nint DxReallocAligned(nint memory, nuint allocSize, nuint alignment, nint file = 0, int line = -1)
    {
        return NativeMethods.Native_0119(memory, allocSize, alignment, file, line);
    }

    public static void DxFree(nint memory)
    {
        NativeMethods.Native_0120(memory);
    }

    public static nuint DxSetAllocSizeTrap(nuint size)
    {
        return NativeMethods.Native_0121(size);
    }

    public static int DxSetAllocPrintFlag(int flag)
    {
        return NativeMethods.Native_0122(flag);
    }

    public static nuint DxGetAllocSize()
    {
        return NativeMethods.Native_0123();
    }

    public static int DxGetAllocNum()
    {
        return NativeMethods.Native_0124();
    }

    public static void DxDumpAlloc()
    {
        NativeMethods.Native_0125();
    }

    public static void DxDrawAlloc(int x, int y, int width, int height)
    {
        NativeMethods.Native_0126(x, y, width, height);
    }

    public static int DxErrorCheckAlloc()
    {
        return NativeMethods.Native_0127();
    }

    public static int DxSetAllocSizeOutFlag(int flag)
    {
        return NativeMethods.Native_0128(flag);
    }

    public static int DxSetAllocMemoryErrorCheckFlag(int flag)
    {
        return NativeMethods.Native_0129(flag);
    }

    public static int GetCharBytes(int charCodeFormat, nint stringValue)
    {
        return NativeMethods.Native_0130(charCodeFormat, stringValue);
    }

    public static int ConvertStringCharCodeFormat(int srcCharCodeFormat, nint srcString, int destCharCodeFormat, nint destStringBuffer)
    {
        return NativeMethods.Native_0131(srcCharCodeFormat, srcString, destCharCodeFormat, destStringBuffer);
    }

    public static int SetUseCharCodeFormat(int charCodeFormat)
    {
        return NativeMethods.Native_0132(charCodeFormat);
    }

    public static int GetUseCharCodeFormat()
    {
        return NativeMethods.Native_0133();
    }

    public static int Get_wchar_t_CharCodeFormat()
    {
        return NativeMethods.Native_0134();
    }

    public static void strcpyDx(nint dest, [MarshalAs(UnmanagedType.LPWStr)] string? src)
    {
        NativeMethods.Native_0135(dest, src);
    }

    public static void strcpy_sDx(nint dest, nuint destBytes, [MarshalAs(UnmanagedType.LPWStr)] string? src)
    {
        NativeMethods.Native_0136(dest, destBytes, src);
    }

    public static void strpcpyDx(nint dest, [MarshalAs(UnmanagedType.LPWStr)] string? src, int pos)
    {
        NativeMethods.Native_0137(dest, src, pos);
    }

    public static void strpcpy_sDx(nint dest, nuint destBytes, [MarshalAs(UnmanagedType.LPWStr)] string? src, int pos)
    {
        NativeMethods.Native_0138(dest, destBytes, src, pos);
    }

    public static void strpcpy2Dx(nint dest, [MarshalAs(UnmanagedType.LPWStr)] string? src, int pos)
    {
        NativeMethods.Native_0139(dest, src, pos);
    }

    public static void strpcpy2_sDx(nint dest, nuint destBytes, [MarshalAs(UnmanagedType.LPWStr)] string? src, int pos)
    {
        NativeMethods.Native_0140(dest, destBytes, src, pos);
    }

    public static void strncpyDx(nint dest, [MarshalAs(UnmanagedType.LPWStr)] string? src, int num)
    {
        NativeMethods.Native_0141(dest, src, num);
    }

    public static void strncpy_sDx(nint dest, nuint destBytes, [MarshalAs(UnmanagedType.LPWStr)] string? src, int num)
    {
        NativeMethods.Native_0142(dest, destBytes, src, num);
    }

    public static void strncpy2Dx(nint dest, [MarshalAs(UnmanagedType.LPWStr)] string? src, int num)
    {
        NativeMethods.Native_0143(dest, src, num);
    }

    public static void strncpy2_sDx(nint dest, nuint destBytes, [MarshalAs(UnmanagedType.LPWStr)] string? src, int num)
    {
        NativeMethods.Native_0144(dest, destBytes, src, num);
    }

    public static void strrncpyDx(nint dest, [MarshalAs(UnmanagedType.LPWStr)] string? src, int num)
    {
        NativeMethods.Native_0145(dest, src, num);
    }

    public static void strrncpy_sDx(nint dest, nuint destBytes, [MarshalAs(UnmanagedType.LPWStr)] string? src, int num)
    {
        NativeMethods.Native_0146(dest, destBytes, src, num);
    }

    public static void strrncpy2Dx(nint dest, [MarshalAs(UnmanagedType.LPWStr)] string? src, int num)
    {
        NativeMethods.Native_0147(dest, src, num);
    }

    public static void strrncpy2_sDx(nint dest, nuint destBytes, [MarshalAs(UnmanagedType.LPWStr)] string? src, int num)
    {
        NativeMethods.Native_0148(dest, destBytes, src, num);
    }

    public static void strpncpyDx(nint dest, [MarshalAs(UnmanagedType.LPWStr)] string? src, int pos, int num)
    {
        NativeMethods.Native_0149(dest, src, pos, num);
    }

    public static void strpncpy_sDx(nint dest, nuint destBytes, [MarshalAs(UnmanagedType.LPWStr)] string? src, int pos, int num)
    {
        NativeMethods.Native_0150(dest, destBytes, src, pos, num);
    }

    public static void strpncpy2Dx(nint dest, [MarshalAs(UnmanagedType.LPWStr)] string? src, int pos, int num)
    {
        NativeMethods.Native_0151(dest, src, pos, num);
    }

    public static void strpncpy2_sDx(nint dest, nuint destBytes, [MarshalAs(UnmanagedType.LPWStr)] string? src, int pos, int num)
    {
        NativeMethods.Native_0152(dest, destBytes, src, pos, num);
    }

    public static void strcatDx(nint dest, [MarshalAs(UnmanagedType.LPWStr)] string? src)
    {
        NativeMethods.Native_0153(dest, src);
    }

    public static void strcat_sDx(nint dest, nuint destBytes, [MarshalAs(UnmanagedType.LPWStr)] string? src)
    {
        NativeMethods.Native_0154(dest, destBytes, src);
    }

    public static nuint strlenDx([MarshalAs(UnmanagedType.LPWStr)] string? str)
    {
        return NativeMethods.Native_0155(str);
    }

    public static nuint strlen2Dx([MarshalAs(UnmanagedType.LPWStr)] string? str)
    {
        return NativeMethods.Native_0156(str);
    }

    public static int strcmpDx([MarshalAs(UnmanagedType.LPWStr)] string? str1, [MarshalAs(UnmanagedType.LPWStr)] string? str2)
    {
        return NativeMethods.Native_0157(str1, str2);
    }

    public static int stricmpDx([MarshalAs(UnmanagedType.LPWStr)] string? str1, [MarshalAs(UnmanagedType.LPWStr)] string? str2)
    {
        return NativeMethods.Native_0158(str1, str2);
    }

    public static int strncmpDx([MarshalAs(UnmanagedType.LPWStr)] string? str1, [MarshalAs(UnmanagedType.LPWStr)] string? str2, int num)
    {
        return NativeMethods.Native_0159(str1, str2, num);
    }

    public static int strncmp2Dx([MarshalAs(UnmanagedType.LPWStr)] string? str1, [MarshalAs(UnmanagedType.LPWStr)] string? str2, int num)
    {
        return NativeMethods.Native_0160(str1, str2, num);
    }

    public static int strpncmpDx([MarshalAs(UnmanagedType.LPWStr)] string? str1, [MarshalAs(UnmanagedType.LPWStr)] string? str2, int pos, int num)
    {
        return NativeMethods.Native_0161(str1, str2, pos, num);
    }

    public static int strpncmp2Dx([MarshalAs(UnmanagedType.LPWStr)] string? str1, [MarshalAs(UnmanagedType.LPWStr)] string? str2, int pos, int num)
    {
        return NativeMethods.Native_0162(str1, str2, pos, num);
    }

    public static uint strgetchrDx([MarshalAs(UnmanagedType.LPWStr)] string? str, int pos, nint charNums = 0)
    {
        return NativeMethods.Native_0163(str, pos, charNums);
    }

    public static uint strgetchr2Dx([MarshalAs(UnmanagedType.LPWStr)] string? str, int pos, nint charNums = 0)
    {
        return NativeMethods.Native_0164(str, pos, charNums);
    }

    public static int strputchrDx(nint str, int pos, uint charCode)
    {
        return NativeMethods.Native_0165(str, pos, charCode);
    }

    public static int strputchr2Dx(nint str, int pos, uint charCode)
    {
        return NativeMethods.Native_0166(str, pos, charCode);
    }

    public static nint strposDx([MarshalAs(UnmanagedType.LPWStr)] string? str, int pos)
    {
        return NativeMethods.Native_0167(str, pos);
    }

    public static nint strpos2Dx([MarshalAs(UnmanagedType.LPWStr)] string? str, int pos)
    {
        return NativeMethods.Native_0168(str, pos);
    }

    public static nint strstrDx([MarshalAs(UnmanagedType.LPWStr)] string? str1, [MarshalAs(UnmanagedType.LPWStr)] string? str2)
    {
        return NativeMethods.Native_0169(str1, str2);
    }

    public static int strstr2Dx([MarshalAs(UnmanagedType.LPWStr)] string? str1, [MarshalAs(UnmanagedType.LPWStr)] string? str2)
    {
        return NativeMethods.Native_0170(str1, str2);
    }

    public static nint strrstrDx([MarshalAs(UnmanagedType.LPWStr)] string? str1, [MarshalAs(UnmanagedType.LPWStr)] string? str2)
    {
        return NativeMethods.Native_0171(str1, str2);
    }

    public static int strrstr2Dx([MarshalAs(UnmanagedType.LPWStr)] string? str1, [MarshalAs(UnmanagedType.LPWStr)] string? str2)
    {
        return NativeMethods.Native_0172(str1, str2);
    }

    public static nint strchrDx([MarshalAs(UnmanagedType.LPWStr)] string? str, uint charCode)
    {
        return NativeMethods.Native_0173(str, charCode);
    }

    public static int strchr2Dx([MarshalAs(UnmanagedType.LPWStr)] string? str, uint charCode)
    {
        return NativeMethods.Native_0174(str, charCode);
    }

    public static nint strrchrDx([MarshalAs(UnmanagedType.LPWStr)] string? str, uint charCode)
    {
        return NativeMethods.Native_0175(str, charCode);
    }

    public static int strrchr2Dx([MarshalAs(UnmanagedType.LPWStr)] string? str, uint charCode)
    {
        return NativeMethods.Native_0176(str, charCode);
    }

    public static nint struprDx(nint str)
    {
        return NativeMethods.Native_0177(str);
    }

    public static int vsprintfDx(nint buffer, [MarshalAs(UnmanagedType.LPWStr)] string? formatString, nint arg)
    {
        return NativeMethods.Native_0178(buffer, formatString, arg);
    }

    public static int vsnprintfDx(nint buffer, nuint bufferSize, [MarshalAs(UnmanagedType.LPWStr)] string? formatString, nint arg)
    {
        return NativeMethods.Native_0179(buffer, bufferSize, formatString, arg);
    }

    public static int sprintfDx(nint buffer, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_0180(buffer, formatString);
    }

    public static int snprintfDx(nint buffer, nuint bufferSize, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_0181(buffer, bufferSize, formatString);
    }

    public static nint itoaDx(int value, nint buffer, int radix)
    {
        return NativeMethods.Native_0182(value, buffer, radix);
    }

    public static nint itoa_sDx(int value, nint buffer, nuint bufferBytes, int radix)
    {
        return NativeMethods.Native_0183(value, buffer, bufferBytes, radix);
    }

    public static int atoiDx([MarshalAs(UnmanagedType.LPWStr)] string? str)
    {
        return NativeMethods.Native_0184(str);
    }

    public static double atofDx([MarshalAs(UnmanagedType.LPWStr)] string? str)
    {
        return NativeMethods.Native_0185(str);
    }

    public static int vsscanfDx([MarshalAs(UnmanagedType.LPWStr)] string? stringValue, [MarshalAs(UnmanagedType.LPWStr)] string? formatString, nint arg)
    {
        return NativeMethods.Native_0186(stringValue, formatString, arg);
    }

    public static int sscanfDx([MarshalAs(UnmanagedType.LPWStr)] string? stringValue, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_0187(stringValue, formatString);
    }

    public static int ProcessNetMessage(int runReleaseProcess = FALSE)
    {
        return NativeMethods.Native_0188(runReleaseProcess);
    }

    public static int GetHostIPbyName([MarshalAs(UnmanagedType.LPWStr)] string? hostName, nint iPDataBuf, int iPDataBufLength = 1, nint iPDataGetNum = 0)
    {
        return NativeMethods.Native_0189(hostName, iPDataBuf, iPDataBufLength, iPDataGetNum);
    }

    public static int GetHostIPbyNameWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? hostName, nuint hostNameLength, nint iPDataBuf, int iPDataBufLength = 1, nint iPDataGetNum = 0)
    {
        return NativeMethods.Native_0190(hostName, hostNameLength, iPDataBuf, iPDataBufLength, iPDataGetNum);
    }

    public static int GetHostIPbyName_IPv6([MarshalAs(UnmanagedType.LPWStr)] string? hostName, nint iPDataBuf, int iPDataBufLength = 1, nint iPDataGetNum = 0)
    {
        return NativeMethods.Native_0191(hostName, iPDataBuf, iPDataBufLength, iPDataGetNum);
    }

    public static int GetHostIPbyName_IPv6WithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? hostName, nuint hostNameLength, nint iPDataBuf, int iPDataBufLength = 1, nint iPDataGetNum = 0)
    {
        return NativeMethods.Native_0192(hostName, hostNameLength, iPDataBuf, iPDataBufLength, iPDataGetNum);
    }

    public static int ConnectNetWork(IPDATA iPData, int port = -1)
    {
        return NativeMethods.Native_0193(iPData, port);
    }

    public static int ConnectNetWork_IPv6(IPDATA_IPv6 iPData, int port = -1)
    {
        return NativeMethods.Native_0194(iPData, port);
    }

    public static int ConnectNetWork_ASync(IPDATA iPData, int port = -1)
    {
        return NativeMethods.Native_0195(iPData, port);
    }

    public static int ConnectNetWork_IPv6_ASync(IPDATA_IPv6 iPData, int port = -1)
    {
        return NativeMethods.Native_0196(iPData, port);
    }

    public static int PreparationListenNetWork(int port = -1)
    {
        return NativeMethods.Native_0197(port);
    }

    public static int PreparationListenNetWork_IPv6(int port = -1)
    {
        return NativeMethods.Native_0198(port);
    }

    public static int StopListenNetWork()
    {
        return NativeMethods.Native_0199();
    }

    public static int CloseNetWork(int netHandle)
    {
        return NativeMethods.Native_0200(netHandle);
    }

    public static int GetNetWorkAcceptState(int netHandle)
    {
        return NativeMethods.Native_0201(netHandle);
    }

    public static int GetNetWorkDataLength(int netHandle)
    {
        return NativeMethods.Native_0202(netHandle);
    }

    public static int GetNetWorkSendDataLength(int netHandle)
    {
        return NativeMethods.Native_0203(netHandle);
    }

    public static int GetNewAcceptNetWork()
    {
        return NativeMethods.Native_0204();
    }

    public static int GetLostNetWork()
    {
        return NativeMethods.Native_0205();
    }

    public static int GetNetWorkIP(int netHandle, nint ipBuf)
    {
        return NativeMethods.Native_0206(netHandle, ipBuf);
    }

    public static int GetNetWorkIP_IPv6(int netHandle, nint ipBuf)
    {
        return NativeMethods.Native_0207(netHandle, ipBuf);
    }

    public static int GetMyIPAddress(nint ipBuf, int ipBufLength = 1, nint ipNum = 0)
    {
        return NativeMethods.Native_0208(ipBuf, ipBufLength, ipNum);
    }

    public static int GetMyIPAddress_IPv6(nint ipBuf, int ipBufLength = 1, nint ipNum = 0)
    {
        return NativeMethods.Native_0209(ipBuf, ipBufLength, ipNum);
    }

    public static int SetConnectTimeOutWait(int time)
    {
        return NativeMethods.Native_0210(time);
    }

    public static int SetUseDXNetWorkProtocol(int flag)
    {
        return NativeMethods.Native_0211(flag);
    }

    public static int GetUseDXNetWorkProtocol()
    {
        return NativeMethods.Native_0212();
    }

    public static int SetUseDXProtocol(int flag)
    {
        return NativeMethods.Native_0213(flag);
    }

    public static int GetUseDXProtocol()
    {
        return NativeMethods.Native_0214();
    }

    public static int SetNetWorkCloseAfterLostFlag(int flag)
    {
        return NativeMethods.Native_0215(flag);
    }

    public static int GetNetWorkCloseAfterLostFlag()
    {
        return NativeMethods.Native_0216();
    }

    public static int NetWorkRecv(int netHandle, nint buffer, int length)
    {
        return NativeMethods.Native_0217(netHandle, buffer, length);
    }

    public static int NetWorkRecvToPeek(int netHandle, nint buffer, int length)
    {
        return NativeMethods.Native_0218(netHandle, buffer, length);
    }

    public static int NetWorkRecvBufferClear(int netHandle)
    {
        return NativeMethods.Native_0219(netHandle);
    }

    public static int NetWorkSend(int netHandle, nint buffer, int length)
    {
        return NativeMethods.Native_0220(netHandle, buffer, length);
    }

    public static int MakeUDPSocket(int recvPort = -1)
    {
        return NativeMethods.Native_0221(recvPort);
    }

    public static int MakeUDPSocket_IPv6(int recvPort = -1)
    {
        return NativeMethods.Native_0222(recvPort);
    }

    public static int DeleteUDPSocket(int netUDPHandle)
    {
        return NativeMethods.Native_0223(netUDPHandle);
    }

    public static int NetWorkSendUDP(int netUDPHandle, IPDATA sendIP, int sendPort, nint buffer, int length)
    {
        return NativeMethods.Native_0224(netUDPHandle, sendIP, sendPort, buffer, length);
    }

    public static int NetWorkSendUDP_IPv6(int netUDPHandle, IPDATA_IPv6 sendIP, int sendPort, nint buffer, int length)
    {
        return NativeMethods.Native_0225(netUDPHandle, sendIP, sendPort, buffer, length);
    }

    public static int NetWorkRecvUDP(int netUDPHandle, nint recvIP, nint recvPort, nint buffer, int length, int peek)
    {
        return NativeMethods.Native_0226(netUDPHandle, recvIP, recvPort, buffer, length, peek);
    }

    public static int NetWorkRecvUDP_IPv6(int netUDPHandle, nint recvIP, nint recvPort, nint buffer, int length, int peek)
    {
        return NativeMethods.Native_0227(netUDPHandle, recvIP, recvPort, buffer, length, peek);
    }

    public static int CheckNetWorkRecvUDP(int netUDPHandle)
    {
        return NativeMethods.Native_0228(netUDPHandle);
    }

    public static int StockInputChar(char charCode)
    {
        return NativeMethods.Native_0229(charCode);
    }

    public static int ClearInputCharBuf()
    {
        return NativeMethods.Native_0230();
    }

    public static char GetInputChar(int deleteFlag)
    {
        return NativeMethods.Native_0231(deleteFlag);
    }

    public static char GetInputCharWait(int deleteFlag)
    {
        return NativeMethods.Native_0232(deleteFlag);
    }

    public static int GetOneChar(nint charBuffer, int deleteFlag)
    {
        return NativeMethods.Native_0233(charBuffer, deleteFlag);
    }

    public static int GetOneCharWait(nint charBuffer, int deleteFlag)
    {
        return NativeMethods.Native_0234(charBuffer, deleteFlag);
    }

    public static int GetCtrlCodeCmp(char charValue)
    {
        return NativeMethods.Native_0235(charValue);
    }

    public static int DrawIMEInputString(int x, int y, int selectStringNum, int drawCandidateList = TRUE)
    {
        return NativeMethods.Native_0236(x, y, selectStringNum, drawCandidateList);
    }

    public static int DrawIMEInputExtendString(int x, int y, double exRateX, double exRateY, int selectStringNum, int drawCandidateList = TRUE)
    {
        return NativeMethods.Native_0237(x, y, exRateX, exRateY, selectStringNum, drawCandidateList);
    }

    public static int SetUseIMEFlag(int useFlag)
    {
        return NativeMethods.Native_0238(useFlag);
    }

    public static int GetUseIMEFlag()
    {
        return NativeMethods.Native_0239();
    }

    public static int SetInputStringMaxLengthIMESync(int flag)
    {
        return NativeMethods.Native_0240(flag);
    }

    public static int SetIMEInputStringMaxLength(int length)
    {
        return NativeMethods.Native_0241(length);
    }

    public static int GetStringPoint([MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int point)
    {
        return NativeMethods.Native_0242(stringValue, point);
    }

    public static int GetStringPointWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, int point)
    {
        return NativeMethods.Native_0243(stringValue, stringLength, point);
    }

    public static int GetStringPoint2([MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int point)
    {
        return NativeMethods.Native_0244(stringValue, point);
    }

    public static int GetStringPoint2WithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, int point)
    {
        return NativeMethods.Native_0245(stringValue, stringLength, point);
    }

    public static int GetStringLength([MarshalAs(UnmanagedType.LPWStr)] string? stringValue)
    {
        return NativeMethods.Native_0246(stringValue);
    }

    public static int DrawObtainsString(int x, int y, int addY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, uint strColor, uint strEdgeColor = 0u, int fontHandle = -1, uint selectBackColor = 0xffffffffu, uint selectStrColor = 0u, uint selectStrEdgeColor = 0xffffffffu, int selectStart = -1, int selectEnd = -1, nint lineCount = 0)
    {
        return NativeMethods.Native_0247(x, y, addY, stringValue, strColor, strEdgeColor, fontHandle, selectBackColor, selectStrColor, selectStrEdgeColor, selectStart, selectEnd, lineCount);
    }

    public static int DrawObtainsNString(int x, int y, int addY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, uint strColor, uint strEdgeColor = 0u, int fontHandle = -1, uint selectBackColor = 0xffffffffu, uint selectStrColor = 0u, uint selectStrEdgeColor = 0xffffffffu, int selectStart = -1, int selectEnd = -1, nint lineCount = 0)
    {
        return NativeMethods.Native_0248(x, y, addY, stringValue, stringLength, strColor, strEdgeColor, fontHandle, selectBackColor, selectStrColor, selectStrEdgeColor, selectStart, selectEnd, lineCount);
    }

    public static int DrawObtainsString_CharClip(int x, int y, int addY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, uint strColor, uint strEdgeColor = 0u, int fontHandle = -1, uint selectBackColor = 0xffffffffu, uint selectStrColor = 0u, uint selectStrEdgeColor = 0xffffffffu, int selectStart = -1, int selectEnd = -1, nint lineCount = 0)
    {
        return NativeMethods.Native_0249(x, y, addY, stringValue, strColor, strEdgeColor, fontHandle, selectBackColor, selectStrColor, selectStrEdgeColor, selectStart, selectEnd, lineCount);
    }

    public static int DrawObtainsNString_CharClip(int x, int y, int addY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, uint strColor, uint strEdgeColor = 0u, int fontHandle = -1, uint selectBackColor = 0xffffffffu, uint selectStrColor = 0u, uint selectStrEdgeColor = 0xffffffffu, int selectStart = -1, int selectEnd = -1, nint lineCount = 0)
    {
        return NativeMethods.Native_0250(x, y, addY, stringValue, stringLength, strColor, strEdgeColor, fontHandle, selectBackColor, selectStrColor, selectStrEdgeColor, selectStart, selectEnd, lineCount);
    }

    public static int DrawObtainsString_WordClip(int x, int y, int addY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, uint strColor, uint strEdgeColor = 0u, int fontHandle = -1, uint selectBackColor = 0xffffffffu, uint selectStrColor = 0u, uint selectStrEdgeColor = 0xffffffffu, int selectStart = -1, int selectEnd = -1, nint lineCount = 0)
    {
        return NativeMethods.Native_0251(x, y, addY, stringValue, strColor, strEdgeColor, fontHandle, selectBackColor, selectStrColor, selectStrEdgeColor, selectStart, selectEnd, lineCount);
    }

    public static int DrawObtainsNString_WordClip(int x, int y, int addY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, uint strColor, uint strEdgeColor = 0u, int fontHandle = -1, uint selectBackColor = 0xffffffffu, uint selectStrColor = 0u, uint selectStrEdgeColor = 0xffffffffu, int selectStart = -1, int selectEnd = -1, nint lineCount = 0)
    {
        return NativeMethods.Native_0252(x, y, addY, stringValue, stringLength, strColor, strEdgeColor, fontHandle, selectBackColor, selectStrColor, selectStrEdgeColor, selectStart, selectEnd, lineCount);
    }

    public static int GetObtainsStringCharPosition(int x, int y, int addY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int strLen, nint posX, nint posY, int fontHandle = -1, nint lineCount = 0)
    {
        return NativeMethods.Native_0253(x, y, addY, stringValue, strLen, posX, posY, fontHandle, lineCount);
    }

    public static int GetObtainsStringCharPosition_CharClip(int x, int y, int addY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int strLen, nint posX, nint posY, int fontHandle = -1, nint lineCount = 0)
    {
        return NativeMethods.Native_0254(x, y, addY, stringValue, strLen, posX, posY, fontHandle, lineCount);
    }

    public static int GetObtainsStringCharPosition_WordClip(int x, int y, int addY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int strLen, nint posX, nint posY, int fontHandle = -1, nint lineCount = 0)
    {
        return NativeMethods.Native_0255(x, y, addY, stringValue, strLen, posX, posY, fontHandle, lineCount);
    }

    public static int DrawObtainsBox(int x1, int y1, int x2, int y2, int addY, uint color, int fillFlag)
    {
        return NativeMethods.Native_0256(x1, y1, x2, y2, addY, color, fillFlag);
    }

    public static int InputStringToCustom(int x, int y, nuint bufLength, nint strBuffer, int cancelValidFlag, int singleCharOnlyFlag, int numCharOnlyFlag, int doubleCharOnlyFlag = FALSE, int enableNewLineFlag = FALSE, int displayCandidateList = TRUE)
    {
        return NativeMethods.Native_0257(x, y, bufLength, strBuffer, cancelValidFlag, singleCharOnlyFlag, numCharOnlyFlag, doubleCharOnlyFlag, enableNewLineFlag, displayCandidateList);
    }

    public static int KeyInputString(int x, int y, nuint charMaxLength, nint strBuffer, int cancelValidFlag)
    {
        return NativeMethods.Native_0258(x, y, charMaxLength, strBuffer, cancelValidFlag);
    }

    public static int KeyInputSingleCharString(int x, int y, nuint charMaxLength, nint strBuffer, int cancelValidFlag)
    {
        return NativeMethods.Native_0259(x, y, charMaxLength, strBuffer, cancelValidFlag);
    }

    public static int KeyInputNumber(int x, int y, int maxNum, int minNum, int cancelValidFlag)
    {
        return NativeMethods.Native_0260(x, y, maxNum, minNum, cancelValidFlag);
    }

    public static int GetIMEInputModeStr(nint getBuffer)
    {
        return NativeMethods.Native_0261(getBuffer);
    }

    public static nint GetIMEInputData()
    {
        return NativeMethods.Native_0262();
    }

    public static int SetIMEInputString([MarshalAs(UnmanagedType.LPWStr)] string? stringValue)
    {
        return NativeMethods.Native_0263(stringValue);
    }

    public static int SetIMEInputStringWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength)
    {
        return NativeMethods.Native_0264(stringValue, stringLength);
    }

    public static int SetKeyInputStringColor(ulong nmlStr, ulong nmlCur, ulong iMEStrBack, ulong iMECur, ulong iMELine, ulong iMESelectStr, ulong iMEModeStr, ulong nmlStrE = 0, ulong iMESelectStrE = 0, ulong iMEModeStrE = 0, ulong iMESelectWinE = 0xffffffffffffffffUL, ulong iMESelectWinF = 0xffffffffffffffffUL, ulong selectStrBackColor = 0xffffffffffffffffUL, ulong selectStrColor = 0xffffffffffffffffUL, ulong selectStrEdgeColor = 0xffffffffffffffffUL, ulong iMEStr = 0xffffffffffffffffUL, ulong iMEStrE = 0xffffffffffffffffUL)
    {
        return NativeMethods.Native_0265(nmlStr, nmlCur, iMEStrBack, iMECur, iMELine, iMESelectStr, iMEModeStr, nmlStrE, iMESelectStrE, iMEModeStrE, iMESelectWinE, iMESelectWinF, selectStrBackColor, selectStrColor, selectStrEdgeColor, iMEStr, iMEStrE);
    }

    public static int SetKeyInputStringColor2(int targetColor, uint color)
    {
        return NativeMethods.Native_0266(targetColor, color);
    }

    public static int ResetKeyInputStringColor2(int targetColor)
    {
        return NativeMethods.Native_0267(targetColor);
    }

    public static int SetKeyInputStringFont(int fontHandle)
    {
        return NativeMethods.Native_0268(fontHandle);
    }

    public static int SetKeyInputStringEndCharaMode(int endCharaMode)
    {
        return NativeMethods.Native_0269(endCharaMode);
    }

    public static int DrawKeyInputModeString(int x, int y)
    {
        return NativeMethods.Native_0270(x, y);
    }

    public static int InitKeyInput()
    {
        return NativeMethods.Native_0271();
    }

    public static int MakeKeyInput(nuint maxStrLength, int cancelValidFlag, int singleCharOnlyFlag, int numCharOnlyFlag, int doubleCharOnlyFlag = FALSE, int enableNewLineFlag = FALSE)
    {
        return NativeMethods.Native_0272(maxStrLength, cancelValidFlag, singleCharOnlyFlag, numCharOnlyFlag, doubleCharOnlyFlag, enableNewLineFlag);
    }

    public static int DeleteKeyInput(int inputHandle)
    {
        return NativeMethods.Native_0273(inputHandle);
    }

    public static int SetActiveKeyInput(int inputHandle)
    {
        return NativeMethods.Native_0274(inputHandle);
    }

    public static int GetActiveKeyInput()
    {
        return NativeMethods.Native_0275();
    }

    public static int CheckKeyInput(int inputHandle)
    {
        return NativeMethods.Native_0276(inputHandle);
    }

    public static int ReStartKeyInput(int inputHandle)
    {
        return NativeMethods.Native_0277(inputHandle);
    }

    public static int ProcessActKeyInput()
    {
        return NativeMethods.Native_0278();
    }

    public static int DrawKeyInputString(int x, int y, int inputHandle, int drawCandidateList = TRUE)
    {
        return NativeMethods.Native_0279(x, y, inputHandle, drawCandidateList);
    }

    public static int DrawKeyInputExtendString(int x, int y, double exRateX, double exRateY, int inputHandle, int drawCandidateList = TRUE)
    {
        return NativeMethods.Native_0280(x, y, exRateX, exRateY, inputHandle, drawCandidateList);
    }

    public static int SetKeyInputDrawArea(int x1, int y1, int x2, int y2, int inputHandle)
    {
        return NativeMethods.Native_0281(x1, y1, x2, y2, inputHandle);
    }

    public static int SetKeyInputSelectArea(int selectStart, int selectEnd, int inputHandle)
    {
        return NativeMethods.Native_0282(selectStart, selectEnd, inputHandle);
    }

    public static int GetKeyInputSelectArea(out int selectStart, out int selectEnd, int inputHandle)
    {
        return NativeMethods.Native_0283(out selectStart, out selectEnd, inputHandle);
    }

    public static int SetKeyInputDrawStartPos(int drawStartPos, int inputHandle)
    {
        return NativeMethods.Native_0284(drawStartPos, inputHandle);
    }

    public static int GetKeyInputDrawStartPos(int inputHandle)
    {
        return NativeMethods.Native_0285(inputHandle);
    }

    public static int SetKeyInputCursorBrinkTime(int time)
    {
        return NativeMethods.Native_0286(time);
    }

    public static int SetKeyInputCursorBrinkFlag(int flag)
    {
        return NativeMethods.Native_0287(flag);
    }

    public static int SetKeyInputString([MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int inputHandle)
    {
        return NativeMethods.Native_0288(stringValue, inputHandle);
    }

    public static int SetKeyInputStringWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, int inputHandle)
    {
        return NativeMethods.Native_0289(stringValue, stringLength, inputHandle);
    }

    public static int SetKeyInputNumber(int number, int inputHandle)
    {
        return NativeMethods.Native_0290(number, inputHandle);
    }

    public static int SetKeyInputNumberToFloat(float number, int inputHandle)
    {
        return NativeMethods.Native_0291(number, inputHandle);
    }

    public static int GetKeyInputString(nint strBuffer, int inputHandle)
    {
        return NativeMethods.Native_0292(strBuffer, inputHandle);
    }

    public static int GetKeyInputNumber(int inputHandle)
    {
        return NativeMethods.Native_0293(inputHandle);
    }

    public static float GetKeyInputNumberToFloat(int inputHandle)
    {
        return NativeMethods.Native_0294(inputHandle);
    }

    public static int SetKeyInputCursorPosition(int position, int inputHandle)
    {
        return NativeMethods.Native_0295(position, inputHandle);
    }

    public static int GetKeyInputCursorPosition(int inputHandle)
    {
        return NativeMethods.Native_0296(inputHandle);
    }

    public static int FileRead_open([MarshalAs(UnmanagedType.LPWStr)] string? filePath, int aSync = FALSE)
    {
        return NativeMethods.Native_0297(filePath, aSync);
    }

    public static int FileRead_open_WithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? filePath, nuint filePathLength, int aSync = FALSE)
    {
        return NativeMethods.Native_0298(filePath, filePathLength, aSync);
    }

    public static int FileRead_open_mem(nint fileImage, nuint fileImageSize)
    {
        return NativeMethods.Native_0299(fileImage, fileImageSize);
    }

    public static long FileRead_size([MarshalAs(UnmanagedType.LPWStr)] string? filePath)
    {
        return NativeMethods.Native_0300(filePath);
    }

    public static long FileRead_size_WithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? filePath, nuint filePathLength)
    {
        return NativeMethods.Native_0301(filePath, filePathLength);
    }

    public static long FileRead_size_handle(int fileHandle)
    {
        return NativeMethods.Native_0302(fileHandle);
    }

    public static int FileRead_close(int fileHandle)
    {
        return NativeMethods.Native_0303(fileHandle);
    }

    public static long FileRead_tell(int fileHandle)
    {
        return NativeMethods.Native_0304(fileHandle);
    }

    public static int FileRead_seek(int fileHandle, long offset, int origin)
    {
        return NativeMethods.Native_0305(fileHandle, offset, origin);
    }

    public static int FileRead_read(nint buffer, int readSize, int fileHandle)
    {
        return NativeMethods.Native_0306(buffer, readSize, fileHandle);
    }

    public static int FileRead_idle_chk(int fileHandle)
    {
        return NativeMethods.Native_0307(fileHandle);
    }

    public static int FileRead_eof(int fileHandle)
    {
        return NativeMethods.Native_0308(fileHandle);
    }

    public static int FileRead_set_format(int fileHandle, int charCodeFormat)
    {
        return NativeMethods.Native_0309(fileHandle, charCodeFormat);
    }

    public static int FileRead_gets(nint buffer, int bufferSize, int fileHandle)
    {
        return NativeMethods.Native_0310(buffer, bufferSize, fileHandle);
    }

    public static char FileRead_getc(int fileHandle)
    {
        return NativeMethods.Native_0311(fileHandle);
    }

    public static int FileRead_scanf(int fileHandle, [MarshalAs(UnmanagedType.LPWStr)] string? format)
    {
        return NativeMethods.Native_0312(fileHandle, format);
    }

    public static nuint FileRead_createInfo([MarshalAs(UnmanagedType.LPWStr)] string? objectPath)
    {
        return NativeMethods.Native_0313(objectPath);
    }

    public static nuint FileRead_createInfo_WithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? objectPath, nuint objectPathLength)
    {
        return NativeMethods.Native_0314(objectPath, objectPathLength);
    }

    public static int FileRead_getInfoNum(nuint fileInfoHandle)
    {
        return NativeMethods.Native_0315(fileInfoHandle);
    }

    public static int FileRead_getInfo(int index, nint buffer, nuint fileInfoHandle)
    {
        return NativeMethods.Native_0316(index, buffer, fileInfoHandle);
    }

    public static int FileRead_deleteInfo(nuint fileInfoHandle)
    {
        return NativeMethods.Native_0317(fileInfoHandle);
    }

    public static nuint FileRead_findFirst([MarshalAs(UnmanagedType.LPWStr)] string? filePath, nint buffer)
    {
        return NativeMethods.Native_0318(filePath, buffer);
    }

    public static nuint FileRead_findFirst_WithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? filePath, nuint filePathLength, nint buffer)
    {
        return NativeMethods.Native_0319(filePath, filePathLength, buffer);
    }

    public static int FileRead_findNext(nuint findHandle, nint buffer)
    {
        return NativeMethods.Native_0320(findHandle, buffer);
    }

    public static int FileRead_findClose(nuint findHandle)
    {
        return NativeMethods.Native_0321(findHandle);
    }

    public static int FileRead_fullyLoad([MarshalAs(UnmanagedType.LPWStr)] string? filePath)
    {
        return NativeMethods.Native_0322(filePath);
    }

    public static int FileRead_fullyLoad_WithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? filePath, nuint filePathLength)
    {
        return NativeMethods.Native_0323(filePath, filePathLength);
    }

    public static int FileRead_fullyLoad_delete(int fLoadHandle)
    {
        return NativeMethods.Native_0324(fLoadHandle);
    }

    public static nint FileRead_fullyLoad_getImage(int fLoadHandle)
    {
        return NativeMethods.Native_0325(fLoadHandle);
    }

    public static long FileRead_fullyLoad_getSize(int fLoadHandle)
    {
        return NativeMethods.Native_0326(fLoadHandle);
    }

    public static int GetStreamFunctionDefault()
    {
        return NativeMethods.Native_0327();
    }

    public static int ChangeStreamFunction(nint streamThread)
    {
        return NativeMethods.Native_0328(streamThread);
    }

    public static int ChangeStreamFunctionW(nint streamThreadW)
    {
        return NativeMethods.Native_0329(streamThreadW);
    }

    public static int ConvertFullPath([MarshalAs(UnmanagedType.LPWStr)] string? src, nint dest, [MarshalAs(UnmanagedType.LPWStr)] string? currentDir = null)
    {
        return NativeMethods.Native_0330(src, dest, currentDir);
    }

    public static int ConvertFullPathWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? src, nuint srcLength, nint dest, [MarshalAs(UnmanagedType.LPWStr)] string? currentDir = null, nuint currentDirLength = 0u)
    {
        return NativeMethods.Native_0331(src, srcLength, dest, currentDir, currentDirLength);
    }

    public static int CheckHitKey(int keyCode)
    {
        return NativeMethods.Native_0332(keyCode);
    }

    public static int CheckHitKeyAll(int checkType = DX_CHECKINPUT_ALL)
    {
        return NativeMethods.Native_0333(checkType);
    }

    public static int GetHitKeyStateAll(nint keyStateArray)
    {
        return NativeMethods.Native_0334(keyStateArray);
    }

    public static int GetHitKeyStateAll(byte[] keyStateArray)
    {
        return NativeMethods.Native_0334(keyStateArray);
    }

    public static int GetHitKeyStateAllEx(nint keyStateArray)
    {
        return NativeMethods.Native_0335(keyStateArray);
    }

    public static int GetHitKeyStateAllEx(int[] keyStateArray)
    {
        return NativeMethods.Native_0335(keyStateArray);
    }

    public static int GetJoypadNum()
    {
        return NativeMethods.Native_0336();
    }

    public static int GetJoypadButtonNum(int inputType)
    {
        return NativeMethods.Native_0337(inputType);
    }

    public static int GetJoypadInputState(int inputType)
    {
        return NativeMethods.Native_0338(inputType);
    }

    public static int GetJoypadAnalogInput(out int xBuf, out int yBuf, int inputType)
    {
        return NativeMethods.Native_0339(out xBuf, out yBuf, inputType);
    }

    public static int GetJoypadAnalogInputRight(out int xBuf, out int yBuf, int inputType)
    {
        return NativeMethods.Native_0340(out xBuf, out yBuf, inputType);
    }

    public static int GetJoypadDirectInputState(int inputType, nint dInputState)
    {
        return NativeMethods.Native_0341(inputType, dInputState);
    }

    public static int CheckJoypadXInput(int inputType)
    {
        return NativeMethods.Native_0342(inputType);
    }

    public static int GetJoypadType(int inputType)
    {
        return NativeMethods.Native_0343(inputType);
    }

    public static int GetJoypadXInputState(int inputType, nint xInputState)
    {
        return NativeMethods.Native_0344(inputType, xInputState);
    }

    public static int SetJoypadInputToKeyInput(int inputType, int padInput, int keyInput1, int keyInput2 = -1, int keyInput3 = -1, int keyInput4 = -1)
    {
        return NativeMethods.Native_0345(inputType, padInput, keyInput1, keyInput2, keyInput3, keyInput4);
    }

    public static int SetJoypadDeadZone(int inputType, double zone)
    {
        return NativeMethods.Native_0346(inputType, zone);
    }

    public static double GetJoypadDeadZone(int inputType)
    {
        return NativeMethods.Native_0347(inputType);
    }

    public static int SetJoypadDefaultDeadZoneAll(double zone)
    {
        return NativeMethods.Native_0348(zone);
    }

    public static double GetJoypadDefaultDeadZoneAll()
    {
        return NativeMethods.Native_0349();
    }

    public static int StartJoypadVibration(int inputType, int power, int time, int effectIndex = -1)
    {
        return NativeMethods.Native_0350(inputType, power, time, effectIndex);
    }

    public static int StopJoypadVibration(int inputType, int effectIndex = -1)
    {
        return NativeMethods.Native_0351(inputType, effectIndex);
    }

    public static int GetJoypadPOVState(int inputType, int pOVNumber)
    {
        return NativeMethods.Native_0352(inputType, pOVNumber);
    }

    public static int ReSetupJoypad()
    {
        return NativeMethods.Native_0353();
    }

    public static int ReSetupInputSystem()
    {
        return NativeMethods.Native_0354();
    }

    public static int SetUseJoypadVibrationFlag(int flag)
    {
        return NativeMethods.Native_0355(flag);
    }

    public static int MakeGraph(int sizeX, int sizeY, int notUse3DFlag = FALSE)
    {
        return NativeMethods.Native_0356(sizeX, sizeY, notUse3DFlag);
    }

    public static int MakeScreen(int sizeX, int sizeY, int useAlphaChannel = FALSE)
    {
        return NativeMethods.Native_0357(sizeX, sizeY, useAlphaChannel);
    }

    public static int DerivationGraph(int srcX, int srcY, int width, int height, int srcGraphHandle)
    {
        return NativeMethods.Native_0358(srcX, srcY, width, height, srcGraphHandle);
    }

    public static int DerivationGraphF(float srcX, float srcY, float width, float height, int srcGraphHandle)
    {
        return NativeMethods.Native_0359(srcX, srcY, width, height, srcGraphHandle);
    }

    public static int DeleteGraph(int grHandle)
    {
        return NativeMethods.Native_0360(grHandle);
    }

    public static int DeleteSharingGraph(int grHandle)
    {
        return NativeMethods.Native_0361(grHandle);
    }

    public static int GetGraphNum()
    {
        return NativeMethods.Native_0362();
    }

    public static int FillGraph(int grHandle, int red, int green, int blue, int alpha = 255)
    {
        return NativeMethods.Native_0363(grHandle, red, green, blue, alpha);
    }

    public static int FillRectGraph(int grHandle, int x, int y, int width, int height, int red, int green, int blue, int alpha = 255)
    {
        return NativeMethods.Native_0364(grHandle, x, y, width, height, red, green, blue, alpha);
    }

    public static int SetGraphLostFlag(int grHandle, nint lostFlag)
    {
        return NativeMethods.Native_0365(grHandle, lostFlag);
    }

    public static int InitGraph()
    {
        return NativeMethods.Native_0366();
    }

    public static int ReloadFileGraphAll()
    {
        return NativeMethods.Native_0367();
    }

    public static int MakeShadowMap(int sizeX, int sizeY)
    {
        return NativeMethods.Native_0368(sizeX, sizeY);
    }

    public static int DeleteShadowMap(int smHandle)
    {
        return NativeMethods.Native_0369(smHandle);
    }

    public static int SetShadowMapLightDirection(int smHandle, VECTOR direction)
    {
        return NativeMethods.Native_0370(smHandle, direction);
    }

    public static int ShadowMap_DrawSetup(int smHandle)
    {
        return NativeMethods.Native_0371(smHandle);
    }

    public static int ShadowMap_DrawEnd()
    {
        return NativeMethods.Native_0372();
    }

    public static int SetUseShadowMap(int smSlotIndex, int smHandle)
    {
        return NativeMethods.Native_0373(smSlotIndex, smHandle);
    }

    public static int SetShadowMapDrawArea(int smHandle, VECTOR minPosition, VECTOR maxPosition)
    {
        return NativeMethods.Native_0374(smHandle, minPosition, maxPosition);
    }

    public static int ResetShadowMapDrawArea(int smHandle)
    {
        return NativeMethods.Native_0375(smHandle);
    }

    public static int SetShadowMapAdjustDepth(int smHandle, float depth)
    {
        return NativeMethods.Native_0376(smHandle, depth);
    }

    public static int GetShadowMapViewProjectionMatrix(int smHandle, out MATRIX matrixBuffer)
    {
        return NativeMethods.Native_0377(smHandle, out matrixBuffer);
    }

    public static int TestDrawShadowMap(int smHandle, int x1, int y1, int x2, int y2)
    {
        return NativeMethods.Native_0378(smHandle, x1, y1, x2, y2);
    }

    public static int BltBmpToGraph(nint bmpColorData, nint rgbBmp, nint alphaBmp, int copyPointX, int copyPointY, int grHandle)
    {
        return NativeMethods.Native_0379(bmpColorData, rgbBmp, alphaBmp, copyPointX, copyPointY, grHandle);
    }

    public static int BltBmpToDivGraph(nint bmpColorData, nint rgbBmp, nint alphaBmp, int allNum, int xNum, int yNum, int width, int height, nint grHandle, int reverseFlag)
    {
        return NativeMethods.Native_0380(bmpColorData, rgbBmp, alphaBmp, allNum, xNum, yNum, width, height, grHandle, reverseFlag);
    }

    public static int BltBmpOrGraphImageToGraph(nint bmpColorData, nint rgbBmp, nint alphaBmp, int bmpFlag, nint rgbBaseImage, nint alphaBaseImage, int copyPointX, int copyPointY, int grHandle)
    {
        return NativeMethods.Native_0381(bmpColorData, rgbBmp, alphaBmp, bmpFlag, rgbBaseImage, alphaBaseImage, copyPointX, copyPointY, grHandle);
    }

    public static int BltBmpOrGraphImageToGraph2(nint bmpColorData, nint rgbBmp, nint alphaBmp, int bmpFlag, nint rgbBaseImage, nint alphaBaseImage, nint srcRect, int destX, int destY, int grHandle)
    {
        return NativeMethods.Native_0382(bmpColorData, rgbBmp, alphaBmp, bmpFlag, rgbBaseImage, alphaBaseImage, srcRect, destX, destY, grHandle);
    }

    public static int BltBmpOrGraphImageToDivGraph(nint bmpColorData, nint rgbBmp, nint alphaBmp, int bmpFlag, nint rgbBaseImage, nint alphaBaseImage, int allNum, int xNum, int yNum, int width, int height, nint grHandle, int reverseFlag)
    {
        return NativeMethods.Native_0383(bmpColorData, rgbBmp, alphaBmp, bmpFlag, rgbBaseImage, alphaBaseImage, allNum, xNum, yNum, width, height, grHandle, reverseFlag);
    }

    public static int BltBmpOrGraphImageToDivGraphF(nint bmpColorData, nint rgbBmp, nint alphaBmp, int bmpFlag, nint rgbBaseImage, nint alphaBaseImage, int allNum, int xNum, int yNum, float width, float height, nint grHandle, int reverseFlag)
    {
        return NativeMethods.Native_0384(bmpColorData, rgbBmp, alphaBmp, bmpFlag, rgbBaseImage, alphaBaseImage, allNum, xNum, yNum, width, height, grHandle, reverseFlag);
    }

    public static int LoadBmpToGraph([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int textureFlag, int reverseFlag, int surfaceMode = DX_MOVIESURFACE_NORMAL)
    {
        return NativeMethods.Native_0385(fileName, textureFlag, reverseFlag, surfaceMode);
    }

    public static int LoadBmpToGraphWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int textureFlag, int reverseFlag, int surfaceMode = DX_MOVIESURFACE_NORMAL)
    {
        return NativeMethods.Native_0386(fileName, fileNameLength, textureFlag, reverseFlag, surfaceMode);
    }

    public static int LoadGraph([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int notUse3DFlag = FALSE)
    {
        return NativeMethods.Native_0387(fileName, notUse3DFlag);
    }

    public static int LoadGraphWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int notUse3DFlag = FALSE)
    {
        return NativeMethods.Native_0388(fileName, fileNameLength, notUse3DFlag);
    }

    public static int LoadReverseGraph([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int notUse3DFlag = FALSE)
    {
        return NativeMethods.Native_0389(fileName, notUse3DFlag);
    }

    public static int LoadReverseGraphWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int notUse3DFlag = FALSE)
    {
        return NativeMethods.Native_0390(fileName, fileNameLength, notUse3DFlag);
    }

    public static int LoadDivGraph([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int allNum, int xNum, int yNum, int xSize, int ySize, int[] handleArray, int notUse3DFlag = FALSE, int xStride = 0, int yStride = 0)
    {
        return NativeMethods.Native_0391(fileName, allNum, xNum, yNum, xSize, ySize, handleArray, notUse3DFlag, xStride, yStride);
    }

    public static int LoadDivGraphWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int allNum, int xNum, int yNum, int xSize, int ySize, int[] handleArray, int notUse3DFlag = FALSE, int xStride = 0, int yStride = 0)
    {
        return NativeMethods.Native_0392(fileName, fileNameLength, allNum, xNum, yNum, xSize, ySize, handleArray, notUse3DFlag, xStride, yStride);
    }

    public static int LoadDivGraphF([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int allNum, int xNum, int yNum, float xSize, float ySize, int[] handleArray, int notUse3DFlag = FALSE, float xStride = 0, float yStride = 0)
    {
        return NativeMethods.Native_0393(fileName, allNum, xNum, yNum, xSize, ySize, handleArray, notUse3DFlag, xStride, yStride);
    }

    public static int LoadDivGraphFWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int allNum, int xNum, int yNum, float xSize, float ySize, int[] handleArray, int notUse3DFlag = FALSE, float xStride = 0, float yStride = 0)
    {
        return NativeMethods.Native_0394(fileName, fileNameLength, allNum, xNum, yNum, xSize, ySize, handleArray, notUse3DFlag, xStride, yStride);
    }

    public static int LoadDivBmpToGraph([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int allNum, int xNum, int yNum, int sizeX, int sizeY, int[] handleArray, int textureFlag, int reverseFlag, int xStride = 0, int yStride = 0)
    {
        return NativeMethods.Native_0395(fileName, allNum, xNum, yNum, sizeX, sizeY, handleArray, textureFlag, reverseFlag, xStride, yStride);
    }

    public static int LoadDivBmpToGraphWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int allNum, int xNum, int yNum, int sizeX, int sizeY, int[] handleArray, int textureFlag, int reverseFlag, int xStride = 0, int yStride = 0)
    {
        return NativeMethods.Native_0396(fileName, fileNameLength, allNum, xNum, yNum, sizeX, sizeY, handleArray, textureFlag, reverseFlag, xStride, yStride);
    }

    public static int LoadDivBmpToGraphF([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int allNum, int xNum, int yNum, float sizeX, float sizeY, int[] handleArray, int textureFlag, int reverseFlag, float xStride = 0, float yStride = 0)
    {
        return NativeMethods.Native_0397(fileName, allNum, xNum, yNum, sizeX, sizeY, handleArray, textureFlag, reverseFlag, xStride, yStride);
    }

    public static int LoadDivBmpToGraphFWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int allNum, int xNum, int yNum, float sizeX, float sizeY, int[] handleArray, int textureFlag, int reverseFlag, float xStride = 0, float yStride = 0)
    {
        return NativeMethods.Native_0398(fileName, fileNameLength, allNum, xNum, yNum, sizeX, sizeY, handleArray, textureFlag, reverseFlag, xStride, yStride);
    }

    public static int LoadReverseDivGraph([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int allNum, int xNum, int yNum, int xSize, int ySize, nint handleArray, int notUse3DFlag = FALSE, int xStride = 0, int yStride = 0)
    {
        return NativeMethods.Native_0399(fileName, allNum, xNum, yNum, xSize, ySize, handleArray, notUse3DFlag, xStride, yStride);
    }

    public static int LoadReverseDivGraphWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int allNum, int xNum, int yNum, int xSize, int ySize, nint handleArray, int notUse3DFlag = FALSE, int xStride = 0, int yStride = 0)
    {
        return NativeMethods.Native_0400(fileName, fileNameLength, allNum, xNum, yNum, xSize, ySize, handleArray, notUse3DFlag, xStride, yStride);
    }

    public static int LoadReverseDivGraphF([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int allNum, int xNum, int yNum, float xSize, float ySize, nint handleArray, int notUse3DFlag = FALSE, float xStride = 0, float yStride = 0)
    {
        return NativeMethods.Native_0401(fileName, allNum, xNum, yNum, xSize, ySize, handleArray, notUse3DFlag, xStride, yStride);
    }

    public static int LoadReverseDivGraphFWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int allNum, int xNum, int yNum, float xSize, float ySize, nint handleArray, int notUse3DFlag = FALSE, float xStride = 0, float yStride = 0)
    {
        return NativeMethods.Native_0402(fileName, fileNameLength, allNum, xNum, yNum, xSize, ySize, handleArray, notUse3DFlag, xStride, yStride);
    }

    public static int LoadBlendGraph([MarshalAs(UnmanagedType.LPWStr)] string? fileName)
    {
        return NativeMethods.Native_0403(fileName);
    }

    public static int LoadBlendGraphWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength)
    {
        return NativeMethods.Native_0404(fileName, fileNameLength);
    }

    public static int CreateGraphFromMem(nint rGBFileImage, int rGBFileImageSize, nint alphaFileImage = 0, int alphaFileImageSize = 0, int textureFlag = TRUE, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_0405(rGBFileImage, rGBFileImageSize, alphaFileImage, alphaFileImageSize, textureFlag, reverseFlag);
    }

    public static int ReCreateGraphFromMem(nint rGBFileImage, int rGBFileImageSize, int grHandle, nint alphaFileImage = 0, int alphaFileImageSize = 0, int textureFlag = TRUE, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_0406(rGBFileImage, rGBFileImageSize, grHandle, alphaFileImage, alphaFileImageSize, textureFlag, reverseFlag);
    }

    public static int CreateDivGraphFromMem(nint rGBFileImage, int rGBFileImageSize, int allNum, int xNum, int yNum, int sizeX, int sizeY, nint handleArray, int textureFlag = TRUE, int reverseFlag = FALSE, nint alphaFileImage = 0, int alphaFileImageSize = 0)
    {
        return NativeMethods.Native_0407(rGBFileImage, rGBFileImageSize, allNum, xNum, yNum, sizeX, sizeY, handleArray, textureFlag, reverseFlag, alphaFileImage, alphaFileImageSize);
    }

    public static int CreateDivGraphFFromMem(nint rGBFileImage, int rGBFileImageSize, int allNum, int xNum, int yNum, float sizeX, float sizeY, nint handleArray, int textureFlag = TRUE, int reverseFlag = FALSE, nint alphaFileImage = 0, int alphaFileImageSize = 0)
    {
        return NativeMethods.Native_0408(rGBFileImage, rGBFileImageSize, allNum, xNum, yNum, sizeX, sizeY, handleArray, textureFlag, reverseFlag, alphaFileImage, alphaFileImageSize);
    }

    public static int ReCreateDivGraphFromMem(nint rGBFileImage, int rGBFileImageSize, int allNum, int xNum, int yNum, int sizeX, int sizeY, nint handleArray, int textureFlag = TRUE, int reverseFlag = FALSE, nint alphaFileImage = 0, int alphaFileImageSize = 0)
    {
        return NativeMethods.Native_0409(rGBFileImage, rGBFileImageSize, allNum, xNum, yNum, sizeX, sizeY, handleArray, textureFlag, reverseFlag, alphaFileImage, alphaFileImageSize);
    }

    public static int ReCreateDivGraphFFromMem(nint rGBFileImage, int rGBFileImageSize, int allNum, int xNum, int yNum, float sizeX, float sizeY, nint handleArray, int textureFlag = TRUE, int reverseFlag = FALSE, nint alphaFileImage = 0, int alphaFileImageSize = 0)
    {
        return NativeMethods.Native_0410(rGBFileImage, rGBFileImageSize, allNum, xNum, yNum, sizeX, sizeY, handleArray, textureFlag, reverseFlag, alphaFileImage, alphaFileImageSize);
    }

    public static int CreateGraphFromBmp(nint rGBBmpInfo, nint rGBBmpImage, nint alphaBmpInfo = 0, nint alphaBmpImage = 0, int textureFlag = TRUE, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_0411(rGBBmpInfo, rGBBmpImage, alphaBmpInfo, alphaBmpImage, textureFlag, reverseFlag);
    }

    public static int ReCreateGraphFromBmp(nint rGBBmpInfo, nint rGBBmpImage, int grHandle, nint alphaBmpInfo = 0, nint alphaBmpImage = 0, int textureFlag = TRUE, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_0412(rGBBmpInfo, rGBBmpImage, grHandle, alphaBmpInfo, alphaBmpImage, textureFlag, reverseFlag);
    }

    public static int CreateDivGraphFromBmp(nint rGBBmpInfo, nint rGBBmpImage, int allNum, int xNum, int yNum, int sizeX, int sizeY, nint handleArray, int textureFlag = TRUE, int reverseFlag = FALSE, nint alphaBmpInfo = 0, nint alphaBmpImage = 0)
    {
        return NativeMethods.Native_0413(rGBBmpInfo, rGBBmpImage, allNum, xNum, yNum, sizeX, sizeY, handleArray, textureFlag, reverseFlag, alphaBmpInfo, alphaBmpImage);
    }

    public static int CreateDivGraphFFromBmp(nint rGBBmpInfo, nint rGBBmpImage, int allNum, int xNum, int yNum, float sizeX, float sizeY, nint handleArray, int textureFlag = TRUE, int reverseFlag = FALSE, nint alphaBmpInfo = 0, nint alphaBmpImage = 0)
    {
        return NativeMethods.Native_0414(rGBBmpInfo, rGBBmpImage, allNum, xNum, yNum, sizeX, sizeY, handleArray, textureFlag, reverseFlag, alphaBmpInfo, alphaBmpImage);
    }

    public static int ReCreateDivGraphFromBmp(nint rGBBmpInfo, nint rGBBmpImage, int allNum, int xNum, int yNum, int sizeX, int sizeY, nint handleArray, int textureFlag = TRUE, int reverseFlag = FALSE, nint alphaBmpInfo = 0, nint alphaBmpImage = 0)
    {
        return NativeMethods.Native_0415(rGBBmpInfo, rGBBmpImage, allNum, xNum, yNum, sizeX, sizeY, handleArray, textureFlag, reverseFlag, alphaBmpInfo, alphaBmpImage);
    }

    public static int ReCreateDivGraphFFromBmp(nint rGBBmpInfo, nint rGBBmpImage, int allNum, int xNum, int yNum, float sizeX, float sizeY, nint handleArray, int textureFlag = TRUE, int reverseFlag = FALSE, nint alphaBmpInfo = 0, nint alphaBmpImage = 0)
    {
        return NativeMethods.Native_0416(rGBBmpInfo, rGBBmpImage, allNum, xNum, yNum, sizeX, sizeY, handleArray, textureFlag, reverseFlag, alphaBmpInfo, alphaBmpImage);
    }

    public static int CreateDXGraph(nint rgbBaseImage, nint alphaBaseImage, int textureFlag)
    {
        return NativeMethods.Native_0417(rgbBaseImage, alphaBaseImage, textureFlag);
    }

    public static int CreateGraphFromGraphImage(nint rgbBaseImage, int textureFlag = TRUE, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_0418(rgbBaseImage, textureFlag, reverseFlag);
    }

    public static int ReCreateGraphFromGraphImage(nint rgbBaseImage, int grHandle, int textureFlag = TRUE, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_0419(rgbBaseImage, grHandle, textureFlag, reverseFlag);
    }

    public static int CreateDivGraphFromGraphImage(nint rgbBaseImage, int allNum, int xNum, int yNum, int sizeX, int sizeY, nint handleArray, int textureFlag = TRUE, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_0420(rgbBaseImage, allNum, xNum, yNum, sizeX, sizeY, handleArray, textureFlag, reverseFlag);
    }

    public static int CreateDivGraphFFromGraphImage(nint rgbBaseImage, int allNum, int xNum, int yNum, float sizeX, float sizeY, nint handleArray, int textureFlag = TRUE, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_0421(rgbBaseImage, allNum, xNum, yNum, sizeX, sizeY, handleArray, textureFlag, reverseFlag);
    }

    public static int ReCreateDivGraphFromGraphImage(nint rgbBaseImage, int allNum, int xNum, int yNum, int sizeX, int sizeY, nint handleArray, int textureFlag = TRUE, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_0422(rgbBaseImage, allNum, xNum, yNum, sizeX, sizeY, handleArray, textureFlag, reverseFlag);
    }

    public static int ReCreateDivGraphFFromGraphImage(nint rgbBaseImage, int allNum, int xNum, int yNum, float sizeX, float sizeY, nint handleArray, int textureFlag = TRUE, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_0423(rgbBaseImage, allNum, xNum, yNum, sizeX, sizeY, handleArray, textureFlag, reverseFlag);
    }

    public static int CreateGraphFromGraphImage(nint rgbBaseImage, nint alphaBaseImage, int textureFlag, int reverseFlag)
    {
        return NativeMethods.Native_0424(rgbBaseImage, alphaBaseImage, textureFlag, reverseFlag);
    }

    public static int ReCreateGraphFromGraphImage(nint rgbBaseImage, nint alphaBaseImage, int grHandle, int textureFlag, int reverseFlag)
    {
        return NativeMethods.Native_0425(rgbBaseImage, alphaBaseImage, grHandle, textureFlag, reverseFlag);
    }

    public static int CreateDivGraphFromGraphImage(nint rgbBaseImage, nint alphaBaseImage, int allNum, int xNum, int yNum, int sizeX, int sizeY, nint handleArray, int textureFlag, int reverseFlag)
    {
        return NativeMethods.Native_0426(rgbBaseImage, alphaBaseImage, allNum, xNum, yNum, sizeX, sizeY, handleArray, textureFlag, reverseFlag);
    }

    public static int CreateDivGraphFFromGraphImage(nint rgbBaseImage, nint alphaBaseImage, int allNum, int xNum, int yNum, float sizeX, float sizeY, nint handleArray, int textureFlag, int reverseFlag)
    {
        return NativeMethods.Native_0427(rgbBaseImage, alphaBaseImage, allNum, xNum, yNum, sizeX, sizeY, handleArray, textureFlag, reverseFlag);
    }

    public static int ReCreateDivGraphFromGraphImage(nint rgbBaseImage, nint alphaBaseImage, int allNum, int xNum, int yNum, int sizeX, int sizeY, nint handleArray, int textureFlag, int reverseFlag)
    {
        return NativeMethods.Native_0428(rgbBaseImage, alphaBaseImage, allNum, xNum, yNum, sizeX, sizeY, handleArray, textureFlag, reverseFlag);
    }

    public static int ReCreateDivGraphFFromGraphImage(nint rgbBaseImage, nint alphaBaseImage, int allNum, int xNum, int yNum, float sizeX, float sizeY, nint handleArray, int textureFlag, int reverseFlag)
    {
        return NativeMethods.Native_0429(rgbBaseImage, alphaBaseImage, allNum, xNum, yNum, sizeX, sizeY, handleArray, textureFlag, reverseFlag);
    }

    public static int CreateGraphFromGraphImage2(nint rgbBaseImage, nint alphaBaseImage, int textureFlag = TRUE, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_0430(rgbBaseImage, alphaBaseImage, textureFlag, reverseFlag);
    }

    public static int ReCreateGraphFromGraphImage2(nint rgbBaseImage, nint alphaBaseImage, int grHandle, int textureFlag = TRUE, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_0431(rgbBaseImage, alphaBaseImage, grHandle, textureFlag, reverseFlag);
    }

    public static int CreateDivGraphFromGraphImage2(nint rgbBaseImage, nint alphaBaseImage, int allNum, int xNum, int yNum, int sizeX, int sizeY, nint handleArray, int textureFlag = TRUE, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_0432(rgbBaseImage, alphaBaseImage, allNum, xNum, yNum, sizeX, sizeY, handleArray, textureFlag, reverseFlag);
    }

    public static int CreateDivGraphFFromGraphImage2(nint rgbBaseImage, nint alphaBaseImage, int allNum, int xNum, int yNum, float sizeX, float sizeY, nint handleArray, int textureFlag = TRUE, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_0433(rgbBaseImage, alphaBaseImage, allNum, xNum, yNum, sizeX, sizeY, handleArray, textureFlag, reverseFlag);
    }

    public static int ReCreateDivGraphFromGraphImage2(nint rgbBaseImage, nint alphaBaseImage, int allNum, int xNum, int yNum, int sizeX, int sizeY, nint handleArray, int textureFlag = TRUE, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_0434(rgbBaseImage, alphaBaseImage, allNum, xNum, yNum, sizeX, sizeY, handleArray, textureFlag, reverseFlag);
    }

    public static int ReCreateDivGraphFFromGraphImage2(nint rgbBaseImage, nint alphaBaseImage, int allNum, int xNum, int yNum, float sizeX, float sizeY, nint handleArray, int textureFlag = TRUE, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_0435(rgbBaseImage, alphaBaseImage, allNum, xNum, yNum, sizeX, sizeY, handleArray, textureFlag, reverseFlag);
    }

    public static int CreateGraph(int width, int height, int pitch, nint rGBImage, nint alphaImage = 0, int grHandle = -1)
    {
        return NativeMethods.Native_0436(width, height, pitch, rGBImage, alphaImage, grHandle);
    }

    public static int CreateDivGraph(int width, int height, int pitch, nint rGBImage, int allNum, int xNum, int yNum, int sizeX, int sizeY, nint handleArray, nint alphaImage = 0)
    {
        return NativeMethods.Native_0437(width, height, pitch, rGBImage, allNum, xNum, yNum, sizeX, sizeY, handleArray, alphaImage);
    }

    public static int CreateDivGraphF(int width, int height, int pitch, nint rGBImage, int allNum, int xNum, int yNum, float sizeX, float sizeY, nint handleArray, nint alphaImage = 0)
    {
        return NativeMethods.Native_0438(width, height, pitch, rGBImage, allNum, xNum, yNum, sizeX, sizeY, handleArray, alphaImage);
    }

    public static int ReCreateGraph(int width, int height, int pitch, nint rGBImage, int grHandle, nint alphaImage = 0)
    {
        return NativeMethods.Native_0439(width, height, pitch, rGBImage, grHandle, alphaImage);
    }

    public static int CreateBlendGraphFromSoftImage(int sIHandle)
    {
        return NativeMethods.Native_0440(sIHandle);
    }

    public static int CreateGraphFromSoftImage(int sIHandle)
    {
        return NativeMethods.Native_0441(sIHandle);
    }

    public static int CreateGraphFromRectSoftImage(int sIHandle, int x, int y, int sizeX, int sizeY)
    {
        return NativeMethods.Native_0442(sIHandle, x, y, sizeX, sizeY);
    }

    public static int ReCreateGraphFromSoftImage(int sIHandle, int grHandle)
    {
        return NativeMethods.Native_0443(sIHandle, grHandle);
    }

    public static int ReCreateGraphFromRectSoftImage(int sIHandle, int x, int y, int sizeX, int sizeY, int grHandle)
    {
        return NativeMethods.Native_0444(sIHandle, x, y, sizeX, sizeY, grHandle);
    }

    public static int CreateDivGraphFromSoftImage(int sIHandle, int allNum, int xNum, int yNum, int sizeX, int sizeY, nint handleArray)
    {
        return NativeMethods.Native_0445(sIHandle, allNum, xNum, yNum, sizeX, sizeY, handleArray);
    }

    public static int CreateDivGraphFFromSoftImage(int sIHandle, int allNum, int xNum, int yNum, float sizeX, float sizeY, nint handleArray)
    {
        return NativeMethods.Native_0446(sIHandle, allNum, xNum, yNum, sizeX, sizeY, handleArray);
    }

    public static int ReCreateDivGraphFromSoftImage(int sIHandle, int allNum, int xNum, int yNum, int sizeX, int sizeY, nint handleArray)
    {
        return NativeMethods.Native_0447(sIHandle, allNum, xNum, yNum, sizeX, sizeY, handleArray);
    }

    public static int ReCreateDivGraphFFromSoftImage(int sIHandle, int allNum, int xNum, int yNum, float sizeX, float sizeY, nint handleArray)
    {
        return NativeMethods.Native_0448(sIHandle, allNum, xNum, yNum, sizeX, sizeY, handleArray);
    }

    public static int CreateGraphFromBaseImage(nint baseImage)
    {
        return NativeMethods.Native_0449(baseImage);
    }

    public static int CreateGraphFromRectBaseImage(nint baseImage, int x, int y, int sizeX, int sizeY)
    {
        return NativeMethods.Native_0450(baseImage, x, y, sizeX, sizeY);
    }

    public static int ReCreateGraphFromBaseImage(nint baseImage, int grHandle)
    {
        return NativeMethods.Native_0451(baseImage, grHandle);
    }

    public static int ReCreateGraphFromRectBaseImage(nint baseImage, int x, int y, int sizeX, int sizeY, int grHandle)
    {
        return NativeMethods.Native_0452(baseImage, x, y, sizeX, sizeY, grHandle);
    }

    public static int CreateDivGraphFromBaseImage(nint baseImage, int allNum, int xNum, int yNum, int sizeX, int sizeY, nint handleArray)
    {
        return NativeMethods.Native_0453(baseImage, allNum, xNum, yNum, sizeX, sizeY, handleArray);
    }

    public static int CreateDivGraphFFromBaseImage(nint baseImage, int allNum, int xNum, int yNum, float sizeX, float sizeY, nint handleArray)
    {
        return NativeMethods.Native_0454(baseImage, allNum, xNum, yNum, sizeX, sizeY, handleArray);
    }

    public static int ReCreateDivGraphFromBaseImage(nint baseImage, int allNum, int xNum, int yNum, int sizeX, int sizeY, nint handleArray)
    {
        return NativeMethods.Native_0455(baseImage, allNum, xNum, yNum, sizeX, sizeY, handleArray);
    }

    public static int ReCreateDivGraphFFromBaseImage(nint baseImage, int allNum, int xNum, int yNum, float sizeX, float sizeY, nint handleArray)
    {
        return NativeMethods.Native_0456(baseImage, allNum, xNum, yNum, sizeX, sizeY, handleArray);
    }

    public static int ReloadGraph([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int grHandle, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_0457(fileName, grHandle, reverseFlag);
    }

    public static int ReloadGraphWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int grHandle, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_0458(fileName, fileNameLength, grHandle, reverseFlag);
    }

    public static int ReloadDivGraph([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int allNum, int xNum, int yNum, int xSize, int ySize, nint handleArray, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_0459(fileName, allNum, xNum, yNum, xSize, ySize, handleArray, reverseFlag);
    }

    public static int ReloadDivGraphWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int allNum, int xNum, int yNum, int xSize, int ySize, nint handleArray, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_0460(fileName, fileNameLength, allNum, xNum, yNum, xSize, ySize, handleArray, reverseFlag);
    }

    public static int ReloadDivGraphF([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int allNum, int xNum, int yNum, float xSize, float ySize, nint handleArray, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_0461(fileName, allNum, xNum, yNum, xSize, ySize, handleArray, reverseFlag);
    }

    public static int ReloadDivGraphFWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int allNum, int xNum, int yNum, float xSize, float ySize, nint handleArray, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_0462(fileName, fileNameLength, allNum, xNum, yNum, xSize, ySize, handleArray, reverseFlag);
    }

    public static int ReloadReverseGraph([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int grHandle)
    {
        return NativeMethods.Native_0463(fileName, grHandle);
    }

    public static int ReloadReverseGraphWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int grHandle)
    {
        return NativeMethods.Native_0464(fileName, fileNameLength, grHandle);
    }

    public static int ReloadReverseDivGraph([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int allNum, int xNum, int yNum, int xSize, int ySize, nint handleArray)
    {
        return NativeMethods.Native_0465(fileName, allNum, xNum, yNum, xSize, ySize, handleArray);
    }

    public static int ReloadReverseDivGraphWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int allNum, int xNum, int yNum, int xSize, int ySize, nint handleArray)
    {
        return NativeMethods.Native_0466(fileName, fileNameLength, allNum, xNum, yNum, xSize, ySize, handleArray);
    }

    public static int ReloadReverseDivGraphF([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int allNum, int xNum, int yNum, float xSize, float ySize, nint handleArray)
    {
        return NativeMethods.Native_0467(fileName, allNum, xNum, yNum, xSize, ySize, handleArray);
    }

    public static int ReloadReverseDivGraphFWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int allNum, int xNum, int yNum, float xSize, float ySize, nint handleArray)
    {
        return NativeMethods.Native_0468(fileName, fileNameLength, allNum, xNum, yNum, xSize, ySize, handleArray);
    }

    public static int SetGraphColorBitDepth(int colorBitDepth)
    {
        return NativeMethods.Native_0469(colorBitDepth);
    }

    public static int GetGraphColorBitDepth()
    {
        return NativeMethods.Native_0470();
    }

    public static int SetCreateGraphColorBitDepth(int bitDepth)
    {
        return NativeMethods.Native_0471(bitDepth);
    }

    public static int GetCreateGraphColorBitDepth()
    {
        return NativeMethods.Native_0472();
    }

    public static int SetCreateGraphChannelBitDepth(int bitDepth)
    {
        return NativeMethods.Native_0473(bitDepth);
    }

    public static int GetCreateGraphChannelBitDepth()
    {
        return NativeMethods.Native_0474();
    }

    public static int SetCreateGraphInitGraphDelete(int flag)
    {
        return NativeMethods.Native_0475(flag);
    }

    public static int GetCreateGraphInitGraphDelete()
    {
        return NativeMethods.Native_0476();
    }

    public static int SetCreateGraphHandle(int grHandle)
    {
        return NativeMethods.Native_0477(grHandle);
    }

    public static int GetCreateGraphHandle()
    {
        return NativeMethods.Native_0478();
    }

    public static int SetCreateDivGraphHandle(nint handleArray, int handleNum)
    {
        return NativeMethods.Native_0479(handleArray, handleNum);
    }

    public static int GetCreateDivGraphHandle(nint handleArray)
    {
        return NativeMethods.Native_0480(handleArray);
    }

    public static int SetDrawValidGraphCreateFlag(int flag)
    {
        return NativeMethods.Native_0481(flag);
    }

    public static int GetDrawValidGraphCreateFlag()
    {
        return NativeMethods.Native_0482();
    }

    public static int SetDrawValidFlagOf3DGraph(int flag)
    {
        return NativeMethods.Native_0483(flag);
    }

    public static int SetLeftUpColorIsTransColorFlag(int flag)
    {
        return NativeMethods.Native_0484(flag);
    }

    public static int SetUsePaletteGraphFlag(int flag)
    {
        return NativeMethods.Native_0485(flag);
    }

    public static int SetUseBlendGraphCreateFlag(int flag)
    {
        return NativeMethods.Native_0486(flag);
    }

    public static int GetUseBlendGraphCreateFlag()
    {
        return NativeMethods.Native_0487();
    }

    public static int SetUseAlphaTestGraphCreateFlag(int flag)
    {
        return NativeMethods.Native_0488(flag);
    }

    public static int GetUseAlphaTestGraphCreateFlag()
    {
        return NativeMethods.Native_0489();
    }

    public static int SetUseAlphaTestFlag(int flag)
    {
        return NativeMethods.Native_0490(flag);
    }

    public static int GetUseAlphaTestFlag()
    {
        return NativeMethods.Native_0491();
    }

    public static int SetCubeMapTextureCreateFlag(int flag)
    {
        return NativeMethods.Native_0492(flag);
    }

    public static int GetCubeMapTextureCreateFlag()
    {
        return NativeMethods.Native_0493();
    }

    public static int SetUseNoBlendModeParam(int flag)
    {
        return NativeMethods.Native_0494(flag);
    }

    public static int SetDrawValidAlphaChannelGraphCreateFlag(int flag)
    {
        return NativeMethods.Native_0495(flag);
    }

    public static int GetDrawValidAlphaChannelGraphCreateFlag()
    {
        return NativeMethods.Native_0496();
    }

    public static int SetDrawValidFloatTypeGraphCreateFlag(int flag)
    {
        return NativeMethods.Native_0497(flag);
    }

    public static int GetDrawValidFloatTypeGraphCreateFlag()
    {
        return NativeMethods.Native_0498();
    }

    public static int SetDrawValidGraphCreateZBufferFlag(int flag)
    {
        return NativeMethods.Native_0499(flag);
    }

    public static int GetDrawValidGraphCreateZBufferFlag()
    {
        return NativeMethods.Native_0500();
    }

    public static int SetCreateDrawValidGraphZBufferBitDepth(int bitDepth)
    {
        return NativeMethods.Native_0501(bitDepth);
    }

    public static int GetCreateDrawValidGraphZBufferBitDepth()
    {
        return NativeMethods.Native_0502();
    }

    public static int SetCreateDrawValidGraphMipLevels(int mipLevels)
    {
        return NativeMethods.Native_0503(mipLevels);
    }

    public static int GetCreateDrawValidGraphMipLevels()
    {
        return NativeMethods.Native_0504();
    }

    public static int SetCreateDrawValidGraphChannelNum(int channelNum)
    {
        return NativeMethods.Native_0505(channelNum);
    }

    public static int GetCreateDrawValidGraphChannelNum()
    {
        return NativeMethods.Native_0506();
    }

    public static int SetCreateDrawValidGraphMultiSample(int samples, int quality)
    {
        return NativeMethods.Native_0507(samples, quality);
    }

    public static int GetCreateDrawValidGraphMultiSample(nint samples, nint quality)
    {
        return NativeMethods.Native_0508(samples, quality);
    }

    public static int SetDrawValidMultiSample(int samples, int quality)
    {
        return NativeMethods.Native_0509(samples, quality);
    }

    public static int GetMultiSampleQuality(int samples)
    {
        return NativeMethods.Native_0510(samples);
    }

    public static int SetUseTransColor(int flag)
    {
        return NativeMethods.Native_0511(flag);
    }

    public static int SetUseTransColorGraphCreateFlag(int flag)
    {
        return NativeMethods.Native_0512(flag);
    }

    public static int SetUseGraphAlphaChannel(int flag)
    {
        return NativeMethods.Native_0513(flag);
    }

    public static int GetUseGraphAlphaChannel()
    {
        return NativeMethods.Native_0514();
    }

    public static int SetUseAlphaChannelGraphCreateFlag(int flag)
    {
        return NativeMethods.Native_0515(flag);
    }

    public static int GetUseAlphaChannelGraphCreateFlag()
    {
        return NativeMethods.Native_0516();
    }

    public static int SetUseNotManageTextureFlag(int flag)
    {
        return NativeMethods.Native_0517(flag);
    }

    public static int GetUseNotManageTextureFlag()
    {
        return NativeMethods.Native_0518();
    }

    public static int SetUsePlatformTextureFormat(int platformTextureFormat)
    {
        return NativeMethods.Native_0519(platformTextureFormat);
    }

    public static int GetUsePlatformTextureFormat()
    {
        return NativeMethods.Native_0520();
    }

    public static int SetTransColor(int red, int green, int blue)
    {
        return NativeMethods.Native_0521(red, green, blue);
    }

    public static int GetTransColor(nint red, nint green, nint blue)
    {
        return NativeMethods.Native_0522(red, green, blue);
    }

    public static int SetUseDivGraphFlag(int flag)
    {
        return NativeMethods.Native_0523(flag);
    }

    public static int SetUseAlphaImageLoadFlag(int flag)
    {
        return NativeMethods.Native_0524(flag);
    }

    public static int SetUseMaxTextureSize(int size)
    {
        return NativeMethods.Native_0525(size);
    }

    public static int SetUseGraphBaseDataBackup(int flag)
    {
        return NativeMethods.Native_0526(flag);
    }

    public static int GetUseGraphBaseDataBackup()
    {
        return NativeMethods.Native_0527();
    }

    public static int SetUseSystemMemGraphCreateFlag(int flag)
    {
        return NativeMethods.Native_0528(flag);
    }

    public static int GetUseSystemMemGraphCreateFlag()
    {
        return NativeMethods.Native_0529();
    }

    public static int SetUseLoadDivGraphSizeCheckFlag(int flag)
    {
        return NativeMethods.Native_0530(flag);
    }

    public static int GetUseLoadDivGraphSizeCheckFlag()
    {
        return NativeMethods.Native_0531();
    }

    public static nint GetFullColorImage(int grHandle)
    {
        return NativeMethods.Native_0532(grHandle);
    }

    public static int GraphLock(int grHandle, nint pitchBuf, nint dataPointBuf, nint colorDataPP = 0, int writeOnly = FALSE)
    {
        return NativeMethods.Native_0533(grHandle, pitchBuf, dataPointBuf, colorDataPP, writeOnly);
    }

    public static int GraphUnLock(int grHandle)
    {
        return NativeMethods.Native_0534(grHandle);
    }

    public static int SetUseGraphZBuffer(int grHandle, int useFlag, int bitDepth = -1)
    {
        return NativeMethods.Native_0535(grHandle, useFlag, bitDepth);
    }

    public static int CopyGraphZBufferImage(int destGrHandle, int srcGrHandle)
    {
        return NativeMethods.Native_0536(destGrHandle, srcGrHandle);
    }

    public static int SetDeviceLostDeleteGraphFlag(int grHandle, int deleteFlag)
    {
        return NativeMethods.Native_0537(grHandle, deleteFlag);
    }

    public static int GetGraphSize(int grHandle, nint sizeXBuf, nint sizeYBuf)
    {
        return NativeMethods.Native_0538(grHandle, sizeXBuf, sizeYBuf);
    }

    public static int GetGraphSizeF(int grHandle, nint sizeXBuf, nint sizeYBuf)
    {
        return NativeMethods.Native_0539(grHandle, sizeXBuf, sizeYBuf);
    }

    public static int GetGraphTextureSize(int grHandle, nint sizeXBuf, nint sizeYBuf)
    {
        return NativeMethods.Native_0540(grHandle, sizeXBuf, sizeYBuf);
    }

    public static int GetGraphUseBaseGraphArea(int grHandle, nint useX, nint useY, nint useSizeX, nint useSizeY)
    {
        return NativeMethods.Native_0541(grHandle, useX, useY, useSizeX, useSizeY);
    }

    public static int GetGraphMipmapCount(int grHandle)
    {
        return NativeMethods.Native_0542(grHandle);
    }

    public static int GetGraphFilePath(int grHandle, nint filePathBuffer)
    {
        return NativeMethods.Native_0543(grHandle, filePathBuffer);
    }

    public static int CheckDrawValidGraph(int grHandle)
    {
        return NativeMethods.Native_0544(grHandle);
    }

    public static nint GetTexColorData(int alphaCh, int alphaTest, int colorBitDepth, int drawValid = FALSE)
    {
        return NativeMethods.Native_0545(alphaCh, alphaTest, colorBitDepth, drawValid);
    }

    public static nint GetTexColorData(nint format)
    {
        return NativeMethods.Native_0546(format);
    }

    public static nint GetTexColorData(int formatIndex)
    {
        return NativeMethods.Native_0547(formatIndex);
    }

    public static nint GetTexColorData2(nint format)
    {
        return NativeMethods.Native_0548(format);
    }

    public static nint GetTexColorData3(int formatIndex)
    {
        return NativeMethods.Native_0549(formatIndex);
    }

    public static int GetMaxGraphTextureSize(nint sizeX, nint sizeY)
    {
        return NativeMethods.Native_0550(sizeX, sizeY);
    }

    public static int GetValidRestoreShredPoint()
    {
        return NativeMethods.Native_0551();
    }

    public static int GetCreateGraphColorData(nint colorData, nint format)
    {
        return NativeMethods.Native_0552(colorData, format);
    }

    public static int GetGraphPalette(int grHandle, int colorIndex, nint red, nint green, nint blue)
    {
        return NativeMethods.Native_0553(grHandle, colorIndex, red, green, blue);
    }

    public static int GetGraphOriginalPalette(int grHandle, int colorIndex, nint red, nint green, nint blue)
    {
        return NativeMethods.Native_0554(grHandle, colorIndex, red, green, blue);
    }

    public static int SetGraphPalette(int grHandle, int colorIndex, uint color)
    {
        return NativeMethods.Native_0555(grHandle, colorIndex, color);
    }

    public static int ResetGraphPalette(int grHandle)
    {
        return NativeMethods.Native_0556(grHandle);
    }

    public static int DrawLine(int x1, int y1, int x2, int y2, uint color, int thickness = 1)
    {
        return NativeMethods.Native_0557(x1, y1, x2, y2, color, thickness);
    }

    public static int DrawLineAA(float x1, float y1, float x2, float y2, uint color, float thickness = 1.0f)
    {
        return NativeMethods.Native_0558(x1, y1, x2, y2, color, thickness);
    }

    public static int DrawBox(int x1, int y1, int x2, int y2, uint color, int fillFlag, int lineThickness = 1)
    {
        return NativeMethods.Native_0559(x1, y1, x2, y2, color, fillFlag, lineThickness);
    }

    public static int DrawBoxAA(float x1, float y1, float x2, float y2, uint color, int fillFlag, float lineThickness = 1.0f)
    {
        return NativeMethods.Native_0560(x1, y1, x2, y2, color, fillFlag, lineThickness);
    }

    public static int DrawFillBox(int x1, int y1, int x2, int y2, uint color)
    {
        return NativeMethods.Native_0561(x1, y1, x2, y2, color);
    }

    public static int DrawLineBox(int x1, int y1, int x2, int y2, uint color, int lineThickness = 1)
    {
        return NativeMethods.Native_0562(x1, y1, x2, y2, color, lineThickness);
    }

    public static int DrawCircle(int x, int y, int r, uint color, int fillFlag = TRUE, int lineThickness = 1)
    {
        return NativeMethods.Native_0563(x, y, r, color, fillFlag, lineThickness);
    }

    public static int DrawCircleAA(float x, float y, float r, int posnum, uint color, int fillFlag = TRUE, float lineThickness = 1.0f, double angle = 0.0)
    {
        return NativeMethods.Native_0564(x, y, r, posnum, color, fillFlag, lineThickness, angle);
    }

    public static int DrawOval(int x, int y, int rx, int ry, uint color, int fillFlag, int lineThickness = 1)
    {
        return NativeMethods.Native_0565(x, y, rx, ry, color, fillFlag, lineThickness);
    }

    public static int DrawOvalAA(float x, float y, float rx, float ry, int posnum, uint color, int fillFlag, float lineThickness = 1.0f)
    {
        return NativeMethods.Native_0566(x, y, rx, ry, posnum, color, fillFlag, lineThickness);
    }

    public static int DrawOval_Rect(int x1, int y1, int x2, int y2, uint color, int fillFlag)
    {
        return NativeMethods.Native_0567(x1, y1, x2, y2, color, fillFlag);
    }

    public static int DrawTriangle(int x1, int y1, int x2, int y2, int x3, int y3, uint color, int fillFlag)
    {
        return NativeMethods.Native_0568(x1, y1, x2, y2, x3, y3, color, fillFlag);
    }

    public static int DrawTriangleAA(float x1, float y1, float x2, float y2, float x3, float y3, uint color, int fillFlag, float lineThickness = 1.0f)
    {
        return NativeMethods.Native_0569(x1, y1, x2, y2, x3, y3, color, fillFlag, lineThickness);
    }

    public static int DrawQuadrangle(int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4, uint color, int fillFlag)
    {
        return NativeMethods.Native_0570(x1, y1, x2, y2, x3, y3, x4, y4, color, fillFlag);
    }

    public static int DrawQuadrangleAA(float x1, float y1, float x2, float y2, float x3, float y3, float x4, float y4, uint color, int fillFlag, float lineThickness = 1.0f)
    {
        return NativeMethods.Native_0571(x1, y1, x2, y2, x3, y3, x4, y4, color, fillFlag, lineThickness);
    }

    public static int DrawRoundRect(int x1, int y1, int x2, int y2, int rx, int ry, uint color, int fillFlag)
    {
        return NativeMethods.Native_0572(x1, y1, x2, y2, rx, ry, color, fillFlag);
    }

    public static int DrawRoundRectAA(float x1, float y1, float x2, float y2, float rx, float ry, int posnum, uint color, int fillFlag, float lineThickness = 1.0f)
    {
        return NativeMethods.Native_0573(x1, y1, x2, y2, rx, ry, posnum, color, fillFlag, lineThickness);
    }

    public static int BeginAADraw()
    {
        return NativeMethods.Native_0574();
    }

    public static int EndAADraw()
    {
        return NativeMethods.Native_0575();
    }

    public static int DrawPixel(int x, int y, uint color)
    {
        return NativeMethods.Native_0576(x, y, color);
    }

    public static int Paint(int x, int y, uint fillColor, ulong boundaryColor = 0xffffffffffffffffUL)
    {
        return NativeMethods.Native_0577(x, y, fillColor, boundaryColor);
    }

    public static int DrawPixelSet(POINTDATA[] pointDataArray, int num)
    {
        return NativeMethods.Native_0578(pointDataArray, num);
    }

    public static int DrawLineSet(LINEDATA[] lineDataArray, int num)
    {
        return NativeMethods.Native_0579(lineDataArray, num);
    }

    public static int DrawBoxSet(RECTDATA[] rectDataArray, int num)
    {
        return NativeMethods.Native_0580(rectDataArray, num);
    }

    public static int DrawPixel3D(VECTOR pos, uint color)
    {
        return NativeMethods.Native_0581(pos, color);
    }

    public static int DrawPixel3DD(VECTOR_D pos, uint color)
    {
        return NativeMethods.Native_0582(pos, color);
    }

    public static int DrawLine3D(VECTOR pos1, VECTOR pos2, uint color)
    {
        return NativeMethods.Native_0583(pos1, pos2, color);
    }

    public static int DrawLine3DD(VECTOR_D pos1, VECTOR_D pos2, uint color)
    {
        return NativeMethods.Native_0584(pos1, pos2, color);
    }

    public static int DrawTriangle3D(VECTOR pos1, VECTOR pos2, VECTOR pos3, uint color, int fillFlag)
    {
        return NativeMethods.Native_0585(pos1, pos2, pos3, color, fillFlag);
    }

    public static int DrawTriangle3DD(VECTOR_D pos1, VECTOR_D pos2, VECTOR_D pos3, uint color, int fillFlag)
    {
        return NativeMethods.Native_0586(pos1, pos2, pos3, color, fillFlag);
    }

    public static int DrawCube3D(VECTOR pos1, VECTOR pos2, uint difColor, uint spcColor, int fillFlag)
    {
        return NativeMethods.Native_0587(pos1, pos2, difColor, spcColor, fillFlag);
    }

    public static int DrawCube3DD(VECTOR_D pos1, VECTOR_D pos2, uint difColor, uint spcColor, int fillFlag)
    {
        return NativeMethods.Native_0588(pos1, pos2, difColor, spcColor, fillFlag);
    }

    public static int DrawCubeSet3D(CUBEDATA[] cubeDataArray, int num, int fillFlag)
    {
        return NativeMethods.Native_0589(cubeDataArray, num, fillFlag);
    }

    public static int DrawSphere3D(VECTOR centerPos, float r, int divNum, uint difColor, uint spcColor, int fillFlag)
    {
        return NativeMethods.Native_0590(centerPos, r, divNum, difColor, spcColor, fillFlag);
    }

    public static int DrawSphere3DD(VECTOR_D centerPos, double r, int divNum, uint difColor, uint spcColor, int fillFlag)
    {
        return NativeMethods.Native_0591(centerPos, r, divNum, difColor, spcColor, fillFlag);
    }

    public static int DrawCapsule3D(VECTOR pos1, VECTOR pos2, float r, int divNum, uint difColor, uint spcColor, int fillFlag)
    {
        return NativeMethods.Native_0592(pos1, pos2, r, divNum, difColor, spcColor, fillFlag);
    }

    public static int DrawCapsule3DD(VECTOR_D pos1, VECTOR_D pos2, double r, int divNum, uint difColor, uint spcColor, int fillFlag)
    {
        return NativeMethods.Native_0593(pos1, pos2, r, divNum, difColor, spcColor, fillFlag);
    }

    public static int DrawCylinder3D(VECTOR pos1, VECTOR pos2, float r, int divNum, uint difColor, uint spcColor, int fillFlag)
    {
        return NativeMethods.Native_0594(pos1, pos2, r, divNum, difColor, spcColor, fillFlag);
    }

    public static int DrawCylinder3DD(VECTOR_D pos1, VECTOR_D pos2, double r, int divNum, uint difColor, uint spcColor, int fillFlag)
    {
        return NativeMethods.Native_0595(pos1, pos2, r, divNum, difColor, spcColor, fillFlag);
    }

    public static int DrawTube3D(VECTOR pos1, VECTOR pos2, float r1, float r2, int divNum, uint difColor, uint spcColor, int fillFlag)
    {
        return NativeMethods.Native_0596(pos1, pos2, r1, r2, divNum, difColor, spcColor, fillFlag);
    }

    public static int DrawTube3DD(VECTOR_D pos1, VECTOR_D pos2, double r1, double r2, int divNum, uint difColor, uint spcColor, int fillFlag)
    {
        return NativeMethods.Native_0597(pos1, pos2, r1, r2, divNum, difColor, spcColor, fillFlag);
    }

    public static int DrawCone3D(VECTOR topPos, VECTOR bottomPos, float r, int divNum, uint difColor, uint spcColor, int fillFlag)
    {
        return NativeMethods.Native_0598(topPos, bottomPos, r, divNum, difColor, spcColor, fillFlag);
    }

    public static int DrawCone3DD(VECTOR_D topPos, VECTOR_D bottomPos, double r, int divNum, uint difColor, uint spcColor, int fillFlag)
    {
        return NativeMethods.Native_0599(topPos, bottomPos, r, divNum, difColor, spcColor, fillFlag);
    }

    public static int LoadGraphScreen(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? graphName, int transFlag)
    {
        return NativeMethods.Native_0600(x, y, graphName, transFlag);
    }

    public static int LoadGraphScreenWithStrLen(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? graphName, nuint graphNameLength, int transFlag)
    {
        return NativeMethods.Native_0601(x, y, graphName, graphNameLength, transFlag);
    }

    public static int DrawGraph(int x, int y, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0602(x, y, grHandle, transFlag);
    }

    public static int DrawExtendGraph(int x1, int y1, int x2, int y2, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0603(x1, y1, x2, y2, grHandle, transFlag);
    }

    public static int DrawRotaGraph(int x, int y, double exRate, double angle, int grHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0604(x, y, exRate, angle, grHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRotaGraph2(int x, int y, int cx, int cy, double extRate, double angle, int grHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0605(x, y, cx, cy, extRate, angle, grHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRotaGraph3(int x, int y, int cx, int cy, double extRateX, double extRateY, double angle, int grHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0606(x, y, cx, cy, extRateX, extRateY, angle, grHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRotaGraphFast(int x, int y, float exRate, float angle, int grHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0607(x, y, exRate, angle, grHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRotaGraphFast2(int x, int y, int cx, int cy, float extRate, float angle, int grHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0608(x, y, cx, cy, extRate, angle, grHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRotaGraphFast3(int x, int y, int cx, int cy, float extRateX, float extRateY, float angle, int grHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0609(x, y, cx, cy, extRateX, extRateY, angle, grHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawModiGraph(int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0610(x1, y1, x2, y2, x3, y3, x4, y4, grHandle, transFlag);
    }

    public static int DrawTurnGraph(int x, int y, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0611(x, y, grHandle, transFlag);
    }

    public static int DrawReverseGraph(int x, int y, int grHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0612(x, y, grHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawGraphF(float xf, float yf, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0613(xf, yf, grHandle, transFlag);
    }

    public static int DrawExtendGraphF(float x1f, float y1f, float x2f, float y2f, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0614(x1f, y1f, x2f, y2f, grHandle, transFlag);
    }

    public static int DrawRotaGraphF(float xf, float yf, double exRate, double angle, int grHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0615(xf, yf, exRate, angle, grHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRotaGraph2F(float xf, float yf, float cxf, float cyf, double extRate, double angle, int grHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0616(xf, yf, cxf, cyf, extRate, angle, grHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRotaGraph3F(float xf, float yf, float cxf, float cyf, double extRateX, double extRateY, double angle, int grHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0617(xf, yf, cxf, cyf, extRateX, extRateY, angle, grHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRotaGraphFastF(float xf, float yf, float exRate, float angle, int grHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0618(xf, yf, exRate, angle, grHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRotaGraphFast2F(float xf, float yf, float cxf, float cyf, float extRate, float angle, int grHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0619(xf, yf, cxf, cyf, extRate, angle, grHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRotaGraphFast3F(float xf, float yf, float cxf, float cyf, float extRateX, float extRateY, float angle, int grHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0620(xf, yf, cxf, cyf, extRateX, extRateY, angle, grHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawModiGraphF(float x1, float y1, float x2, float y2, float x3, float y3, float x4, float y4, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0621(x1, y1, x2, y2, x3, y3, x4, y4, grHandle, transFlag);
    }

    public static int DrawTurnGraphF(float xf, float yf, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0622(xf, yf, grHandle, transFlag);
    }

    public static int DrawReverseGraphF(float xf, float yf, int grHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0623(xf, yf, grHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawChipMap(int sx, int sy, int xNum, int yNum, nint mapData, int chipTypeNum, int mapDataPitch, nint chipGrHandle, int transFlag)
    {
        return NativeMethods.Native_0624(sx, sy, xNum, yNum, mapData, chipTypeNum, mapDataPitch, chipGrHandle, transFlag);
    }

    public static int DrawChipMap(int mapWidth, int mapHeight, nint mapData, int chipTypeNum, nint chipGrHandle, int transFlag, int mapDrawPointX, int mapDrawPointY, int mapDrawWidth, int mapDrawHeight, int screenX, int screenY)
    {
        return NativeMethods.Native_0625(mapWidth, mapHeight, mapData, chipTypeNum, chipGrHandle, transFlag, mapDrawPointX, mapDrawPointY, mapDrawWidth, mapDrawHeight, screenX, screenY);
    }

    public static int DrawChipMap2(int mapWidth, int mapHeight, nint mapData, int chipTypeNum, nint chipGrHandle, int transFlag, int mapDrawPointX, int mapDrawPointY, int mapDrawWidth, int mapDrawHeight, int screenX, int screenY)
    {
        return NativeMethods.Native_0626(mapWidth, mapHeight, mapData, chipTypeNum, chipGrHandle, transFlag, mapDrawPointX, mapDrawPointY, mapDrawWidth, mapDrawHeight, screenX, screenY);
    }

    public static int DrawTile(int x1, int y1, int x2, int y2, int tx, int ty, double extRate, double angle, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0627(x1, y1, x2, y2, tx, ty, extRate, angle, grHandle, transFlag);
    }

    public static int DrawRectGraph(int destX, int destY, int srcX, int srcY, int width, int height, int graphHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0628(destX, destY, srcX, srcY, width, height, graphHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRectExtendGraph(int destX1, int destY1, int destX2, int destY2, int srcX, int srcY, int srcWidth, int srcHeight, int graphHandle, int transFlag)
    {
        return NativeMethods.Native_0629(destX1, destY1, destX2, destY2, srcX, srcY, srcWidth, srcHeight, graphHandle, transFlag);
    }

    public static int DrawRectRotaGraph(int x, int y, int srcX, int srcY, int width, int height, double extRate, double angle, int graphHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0630(x, y, srcX, srcY, width, height, extRate, angle, graphHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRectRotaGraph2(int x, int y, int srcX, int srcY, int width, int height, int cx, int cy, double extRate, double angle, int graphHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0631(x, y, srcX, srcY, width, height, cx, cy, extRate, angle, graphHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRectRotaGraph3(int x, int y, int srcX, int srcY, int width, int height, int cx, int cy, double extRateX, double extRateY, double angle, int graphHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0632(x, y, srcX, srcY, width, height, cx, cy, extRateX, extRateY, angle, graphHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRectRotaGraphFast(int x, int y, int srcX, int srcY, int width, int height, float extRate, float angle, int graphHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0633(x, y, srcX, srcY, width, height, extRate, angle, graphHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRectRotaGraphFast2(int x, int y, int srcX, int srcY, int width, int height, int cx, int cy, float extRate, float angle, int graphHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0634(x, y, srcX, srcY, width, height, cx, cy, extRate, angle, graphHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRectRotaGraphFast3(int x, int y, int srcX, int srcY, int width, int height, int cx, int cy, float extRateX, float extRateY, float angle, int graphHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0635(x, y, srcX, srcY, width, height, cx, cy, extRateX, extRateY, angle, graphHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRectModiGraph(int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4, int srcX, int srcY, int width, int height, int graphHandle, int transFlag)
    {
        return NativeMethods.Native_0636(x1, y1, x2, y2, x3, y3, x4, y4, srcX, srcY, width, height, graphHandle, transFlag);
    }

    public static int DrawRectGraphF(float destX, float destY, int srcX, int srcY, int width, int height, int graphHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0637(destX, destY, srcX, srcY, width, height, graphHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRectGraphF2(float destX, float destY, float srcX, float srcY, float width, float height, int graphHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0638(destX, destY, srcX, srcY, width, height, graphHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRectExtendGraphF(float destX1, float destY1, float destX2, float destY2, int srcX, int srcY, int srcWidth, int srcHeight, int graphHandle, int transFlag)
    {
        return NativeMethods.Native_0639(destX1, destY1, destX2, destY2, srcX, srcY, srcWidth, srcHeight, graphHandle, transFlag);
    }

    public static int DrawRectExtendGraphF2(float destX1, float destY1, float destX2, float destY2, float srcX, float srcY, float srcWidth, float srcHeight, int graphHandle, int transFlag)
    {
        return NativeMethods.Native_0640(destX1, destY1, destX2, destY2, srcX, srcY, srcWidth, srcHeight, graphHandle, transFlag);
    }

    public static int DrawRectRotaGraphF(float x, float y, int srcX, int srcY, int width, int height, double extRate, double angle, int graphHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0641(x, y, srcX, srcY, width, height, extRate, angle, graphHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRectRotaGraph2F(float x, float y, int srcX, int srcY, int width, int height, float cxf, float cyf, double extRate, double angle, int graphHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0642(x, y, srcX, srcY, width, height, cxf, cyf, extRate, angle, graphHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRectRotaGraph3F(float x, float y, int srcX, int srcY, int width, int height, float cxf, float cyf, double extRateX, double extRateY, double angle, int graphHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0643(x, y, srcX, srcY, width, height, cxf, cyf, extRateX, extRateY, angle, graphHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRectRotaGraphFastF(float x, float y, int srcX, int srcY, int width, int height, float extRate, float angle, int graphHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0644(x, y, srcX, srcY, width, height, extRate, angle, graphHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRectRotaGraphFast2F(float x, float y, int srcX, int srcY, int width, int height, float cxf, float cyf, float extRate, float angle, int graphHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0645(x, y, srcX, srcY, width, height, cxf, cyf, extRate, angle, graphHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRectRotaGraphFast3F(float x, float y, int srcX, int srcY, int width, int height, float cxf, float cyf, float extRateX, float extRateY, float angle, int graphHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0646(x, y, srcX, srcY, width, height, cxf, cyf, extRateX, extRateY, angle, graphHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRectModiGraphF(float x1, float y1, float x2, float y2, float x3, float y3, float x4, float y4, int srcX, int srcY, int width, int height, int graphHandle, int transFlag)
    {
        return NativeMethods.Native_0647(x1, y1, x2, y2, x3, y3, x4, y4, srcX, srcY, width, height, graphHandle, transFlag);
    }

    public static int DrawBlendGraph(int x, int y, int grHandle, int transFlag, int blendGraph, int borderParam, int borderRange)
    {
        return NativeMethods.Native_0648(x, y, grHandle, transFlag, blendGraph, borderParam, borderRange);
    }

    public static int DrawBlendGraphF(float x, float y, int grHandle, int transFlag, int blendGraph, int borderParam, int borderRange)
    {
        return NativeMethods.Native_0649(x, y, grHandle, transFlag, blendGraph, borderParam, borderRange);
    }

    public static int DrawBlendGraphPos(int x, int y, int grHandle, int transFlag, int bx, int by, int blendGraph, int borderParam, int borderRange)
    {
        return NativeMethods.Native_0650(x, y, grHandle, transFlag, bx, by, blendGraph, borderParam, borderRange);
    }

    public static int DrawCircleGauge(int centerX, int centerY, double percent, int grHandle, double startPercent = 0.0, double scale = 1.0, int reverseX = FALSE, int reverseY = FALSE)
    {
        return NativeMethods.Native_0651(centerX, centerY, percent, grHandle, startPercent, scale, reverseX, reverseY);
    }

    public static int DrawCircleGaugeF(float centerX, float centerY, double percent, int grHandle, double startPercent = 0.0, double scale = 1.0, int reverseX = FALSE, int reverseY = FALSE)
    {
        return NativeMethods.Native_0652(centerX, centerY, percent, grHandle, startPercent, scale, reverseX, reverseY);
    }

    public static int DrawGraphToZBuffer(int x, int y, int grHandle, int writeZMode)
    {
        return NativeMethods.Native_0653(x, y, grHandle, writeZMode);
    }

    public static int DrawTurnGraphToZBuffer(int x, int y, int grHandle, int writeZMode)
    {
        return NativeMethods.Native_0654(x, y, grHandle, writeZMode);
    }

    public static int DrawReverseGraphToZBuffer(int x, int y, int grHandle, int writeZMode, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0655(x, y, grHandle, writeZMode, reverseXFlag, reverseYFlag);
    }

    public static int DrawExtendGraphToZBuffer(int x1, int y1, int x2, int y2, int grHandle, int writeZMode)
    {
        return NativeMethods.Native_0656(x1, y1, x2, y2, grHandle, writeZMode);
    }

    public static int DrawRotaGraphToZBuffer(int x, int y, double exRate, double angle, int grHandle, int writeZMode, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0657(x, y, exRate, angle, grHandle, writeZMode, reverseXFlag, reverseYFlag);
    }

    public static int DrawRotaGraph2ToZBuffer(int x, int y, int cx, int cy, double extRate, double angle, int grHandle, int writeZMode, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0658(x, y, cx, cy, extRate, angle, grHandle, writeZMode, reverseXFlag, reverseYFlag);
    }

    public static int DrawRotaGraph3ToZBuffer(int x, int y, int cx, int cy, double extRateX, double extRateY, double angle, int grHandle, int writeZMode, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0659(x, y, cx, cy, extRateX, extRateY, angle, grHandle, writeZMode, reverseXFlag, reverseYFlag);
    }

    public static int DrawRotaGraphFastToZBuffer(int x, int y, float exRate, float angle, int grHandle, int writeZMode, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0660(x, y, exRate, angle, grHandle, writeZMode, reverseXFlag, reverseYFlag);
    }

    public static int DrawRotaGraphFast2ToZBuffer(int x, int y, int cx, int cy, float extRate, float angle, int grHandle, int writeZMode, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0661(x, y, cx, cy, extRate, angle, grHandle, writeZMode, reverseXFlag, reverseYFlag);
    }

    public static int DrawRotaGraphFast3ToZBuffer(int x, int y, int cx, int cy, float extRateX, float extRateY, float angle, int grHandle, int writeZMode, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0662(x, y, cx, cy, extRateX, extRateY, angle, grHandle, writeZMode, reverseXFlag, reverseYFlag);
    }

    public static int DrawModiGraphToZBuffer(int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4, int grHandle, int writeZMode)
    {
        return NativeMethods.Native_0663(x1, y1, x2, y2, x3, y3, x4, y4, grHandle, writeZMode);
    }

    public static int DrawBoxToZBuffer(int x1, int y1, int x2, int y2, int fillFlag, int writeZMode)
    {
        return NativeMethods.Native_0664(x1, y1, x2, y2, fillFlag, writeZMode);
    }

    public static int DrawCircleToZBuffer(int x, int y, int r, int fillFlag, int writeZMode)
    {
        return NativeMethods.Native_0665(x, y, r, fillFlag, writeZMode);
    }

    public static int DrawTriangleToZBuffer(int x1, int y1, int x2, int y2, int x3, int y3, int fillFlag, int writeZMode)
    {
        return NativeMethods.Native_0666(x1, y1, x2, y2, x3, y3, fillFlag, writeZMode);
    }

    public static int DrawQuadrangleToZBuffer(int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4, int fillFlag, int writeZMode)
    {
        return NativeMethods.Native_0667(x1, y1, x2, y2, x3, y3, x4, y4, fillFlag, writeZMode);
    }

    public static int DrawRoundRectToZBuffer(int x1, int y1, int x2, int y2, int rx, int ry, int fillFlag, int writeZMode)
    {
        return NativeMethods.Native_0668(x1, y1, x2, y2, rx, ry, fillFlag, writeZMode);
    }

    public static int DrawPolygon(VERTEX[] vertexArray, int polygonNum, int grHandle, int transFlag, int uVScaling = FALSE)
    {
        return NativeMethods.Native_0669(vertexArray, polygonNum, grHandle, transFlag, uVScaling);
    }

    public static int DrawPolygon2D(VERTEX2D[] vertexArray, int polygonNum, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0670(vertexArray, polygonNum, grHandle, transFlag);
    }

    public static int DrawPolygon3D(VERTEX3D[] vertexArray, int polygonNum, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0671(vertexArray, polygonNum, grHandle, transFlag);
    }

    public static int DrawPolygonIndexed2D(VERTEX2D[] vertexArray, int vertexNum, ushort[] indexArray, int polygonNum, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0672(vertexArray, vertexNum, indexArray, polygonNum, grHandle, transFlag);
    }

    public static int DrawPolygon32bitIndexed2D(VERTEX2D[] vertexArray, int vertexNum, uint[] indexArray, int polygonNum, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0673(vertexArray, vertexNum, indexArray, polygonNum, grHandle, transFlag);
    }

    public static int DrawPolygonIndexed3D(VERTEX3D[] vertexArray, int vertexNum, ushort[] indexArray, int polygonNum, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0674(vertexArray, vertexNum, indexArray, polygonNum, grHandle, transFlag);
    }

    public static int DrawPolygon32bitIndexed3D(VERTEX3D[] vertexArray, int vertexNum, uint[] indexArray, int polygonNum, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0675(vertexArray, vertexNum, indexArray, polygonNum, grHandle, transFlag);
    }

    public static int DrawPolygonIndexed3DBase(VERTEX_3D[] vertexArray, int vertexNum, ushort[] indexArray, int indexNum, int primitiveType, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0676(vertexArray, vertexNum, indexArray, indexNum, primitiveType, grHandle, transFlag);
    }

    public static int DrawPolygon32bitIndexed3DBase(VERTEX_3D[] vertexArray, int vertexNum, uint[] indexArray, int indexNum, int primitiveType, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0677(vertexArray, vertexNum, indexArray, indexNum, primitiveType, grHandle, transFlag);
    }

    public static int DrawPolygon3DBase(VERTEX_3D[] vertexArray, int vertexNum, int primitiveType, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0678(vertexArray, vertexNum, primitiveType, grHandle, transFlag);
    }

    public static int DrawPolygon3D__2(VERTEX_3D[] vertexArray, int polygonNum, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0679(vertexArray, polygonNum, grHandle, transFlag);
    }

    public static int DrawPolygon3D2(VERTEX_3D[] vertexArray, int polygonNum, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0680(vertexArray, polygonNum, grHandle, transFlag);
    }

    public static int DrawPolygonBase(VERTEX[] vertexArray, int vertexNum, int primitiveType, int grHandle, int transFlag, int uVScaling = FALSE)
    {
        return NativeMethods.Native_0681(vertexArray, vertexNum, primitiveType, grHandle, transFlag, uVScaling);
    }

    public static int DrawPrimitive2D(VERTEX2D[] vertexArray, int vertexNum, int primitiveType, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0682(vertexArray, vertexNum, primitiveType, grHandle, transFlag);
    }

    public static int DrawPrimitive3D(VERTEX3D[] vertexArray, int vertexNum, int primitiveType, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0683(vertexArray, vertexNum, primitiveType, grHandle, transFlag);
    }

    public static int DrawPrimitiveIndexed2D(VERTEX2D[] vertexArray, int vertexNum, ushort[] indexArray, int indexNum, int primitiveType, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0684(vertexArray, vertexNum, indexArray, indexNum, primitiveType, grHandle, transFlag);
    }

    public static int DrawPrimitive32bitIndexed2D(VERTEX2D[] vertexArray, int vertexNum, uint[] indexArray, int indexNum, int primitiveType, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0685(vertexArray, vertexNum, indexArray, indexNum, primitiveType, grHandle, transFlag);
    }

    public static int DrawPrimitiveIndexed3D(VERTEX3D[] vertexArray, int vertexNum, ushort[] indexArray, int indexNum, int primitiveType, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0686(vertexArray, vertexNum, indexArray, indexNum, primitiveType, grHandle, transFlag);
    }

    public static int DrawPrimitive32bitIndexed3D(VERTEX3D[] vertexArray, int vertexNum, uint[] indexArray, int indexNum, int primitiveType, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0687(vertexArray, vertexNum, indexArray, indexNum, primitiveType, grHandle, transFlag);
    }

    public static int DrawPolygon3D_UseVertexBuffer(int vertexBufHandle, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0688(vertexBufHandle, grHandle, transFlag);
    }

    public static int DrawPrimitive3D_UseVertexBuffer(int vertexBufHandle, int primitiveType, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0689(vertexBufHandle, primitiveType, grHandle, transFlag);
    }

    public static int DrawPrimitive3D_UseVertexBuffer2(int vertexBufHandle, int primitiveType, int startVertex, int useVertexNum, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0690(vertexBufHandle, primitiveType, startVertex, useVertexNum, grHandle, transFlag);
    }

    public static int DrawPolygonIndexed3D_UseVertexBuffer(int vertexBufHandle, int indexBufHandle, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0691(vertexBufHandle, indexBufHandle, grHandle, transFlag);
    }

    public static int DrawPrimitiveIndexed3D_UseVertexBuffer(int vertexBufHandle, int indexBufHandle, int primitiveType, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0692(vertexBufHandle, indexBufHandle, primitiveType, grHandle, transFlag);
    }

    public static int DrawPrimitiveIndexed3D_UseVertexBuffer2(int vertexBufHandle, int indexBufHandle, int primitiveType, int baseVertex, int startVertex, int useVertexNum, int startIndex, int useIndexNum, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0693(vertexBufHandle, indexBufHandle, primitiveType, baseVertex, startVertex, useVertexNum, startIndex, useIndexNum, grHandle, transFlag);
    }

    public static int DrawGraph3D(float x, float y, float z, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0694(x, y, z, grHandle, transFlag);
    }

    public static int DrawExtendGraph3D(float x, float y, float z, double exRateX, double exRateY, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0695(x, y, z, exRateX, exRateY, grHandle, transFlag);
    }

    public static int DrawRotaGraph3D(float x, float y, float z, double exRate, double angle, int grHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0696(x, y, z, exRate, angle, grHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRota2Graph3D(float x, float y, float z, float cx, float cy, double extRateX, double extRateY, double angle, int grHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0697(x, y, z, cx, cy, extRateX, extRateY, angle, grHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawModiBillboard3D(VECTOR pos, float x1, float y1, float x2, float y2, float x3, float y3, float x4, float y4, int grHandle, int transFlag)
    {
        return NativeMethods.Native_0698(pos, x1, y1, x2, y2, x3, y3, x4, y4, grHandle, transFlag);
    }

    public static int DrawBillboard3D(VECTOR pos, float cx, float cy, float size, float angle, int grHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0699(pos, cx, cy, size, angle, grHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawRectBillboard3D(VECTOR pos, int srcX, int srcY, int srcWidth, int srcHeight, float cx, float cy, float size, float angle, int grHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0700(pos, srcX, srcY, srcWidth, srcHeight, cx, cy, size, angle, grHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int SetDrawMode(int drawMode)
    {
        return NativeMethods.Native_0701(drawMode);
    }

    public static int GetDrawMode()
    {
        return NativeMethods.Native_0702();
    }

    public static int SetDrawBlendMode(int blendMode, int blendParam)
    {
        return NativeMethods.Native_0703(blendMode, blendParam);
    }

    public static int GetDrawBlendMode(nint blendMode, nint blendParam)
    {
        return NativeMethods.Native_0704(blendMode, blendParam);
    }

    public static int SetDrawCustomBlendMode(int blendEnable, int srcBlendRGB, int destBlendRGB, int blendOpRGB, int srcBlendA, int destBlendA, int blendOpA, int blendParam)
    {
        return NativeMethods.Native_0705(blendEnable, srcBlendRGB, destBlendRGB, blendOpRGB, srcBlendA, destBlendA, blendOpA, blendParam);
    }

    public static int GetDrawCustomBlendMode(nint blendEnable, nint srcBlendRGB, nint destBlendRGB, nint blendOpRGB, nint srcBlendA, nint destBlendA, nint blendOpA, nint blendParam)
    {
        return NativeMethods.Native_0706(blendEnable, srcBlendRGB, destBlendRGB, blendOpRGB, srcBlendA, destBlendA, blendOpA, blendParam);
    }

    public static int SetDrawAlphaTest(int testMode, int testParam)
    {
        return NativeMethods.Native_0707(testMode, testParam);
    }

    public static int GetDrawAlphaTest(nint testMode, nint testParam)
    {
        return NativeMethods.Native_0708(testMode, testParam);
    }

    public static int SetBlendGraph(int blendGraph, int borderParam, int borderRange)
    {
        return NativeMethods.Native_0709(blendGraph, borderParam, borderRange);
    }

    public static int SetBlendGraphParam(int blendGraph, int blendType)
    {
        return NativeMethods.Native_0710(blendGraph, blendType);
    }

    public static int SetBlendGraphPosition(int x, int y)
    {
        return NativeMethods.Native_0711(x, y);
    }

    public static int SetBlendGraphPositionMode(int blendGraphPositionMode)
    {
        return NativeMethods.Native_0712(blendGraphPositionMode);
    }

    public static int SetDrawBright(int redBright, int greenBright, int blueBright)
    {
        return NativeMethods.Native_0713(redBright, greenBright, blueBright);
    }

    public static int GetDrawBright(nint red, nint green, nint blue)
    {
        return NativeMethods.Native_0714(red, green, blue);
    }

    public static int SetDrawAddColor(int red, int green, int blue)
    {
        return NativeMethods.Native_0715(red, green, blue);
    }

    public static int GetDrawAddColor(nint red, nint green, nint blue)
    {
        return NativeMethods.Native_0716(red, green, blue);
    }

    public static int SetWriteAlphaChannelFlag(int flag)
    {
        return NativeMethods.Native_0717(flag);
    }

    public static int GetWriteAlphaChannelFlag()
    {
        return NativeMethods.Native_0718();
    }

    public static int CheckSeparateAlphaBlendEnable()
    {
        return NativeMethods.Native_0719();
    }

    public static int SetIgnoreDrawGraphColor(int enableFlag)
    {
        return NativeMethods.Native_0720(enableFlag);
    }

    public static int GetIgnoreDrawGraphColor()
    {
        return NativeMethods.Native_0721();
    }

    public static int SetMaxAnisotropy(int maxAnisotropy)
    {
        return NativeMethods.Native_0722(maxAnisotropy);
    }

    public static int GetMaxAnisotropy()
    {
        return NativeMethods.Native_0723();
    }

    public static int SetUseLarge3DPositionSupport(int useFlag)
    {
        return NativeMethods.Native_0724(useFlag);
    }

    public static int SetUseZBufferFlag(int flag)
    {
        return NativeMethods.Native_0725(flag);
    }

    public static int SetWriteZBufferFlag(int flag)
    {
        return NativeMethods.Native_0726(flag);
    }

    public static int SetZBufferCmpType(int cmpType)
    {
        return NativeMethods.Native_0727(cmpType);
    }

    public static int SetZBias(int bias)
    {
        return NativeMethods.Native_0728(bias);
    }

    public static int SetUseZBuffer3D(int flag)
    {
        return NativeMethods.Native_0729(flag);
    }

    public static int SetWriteZBuffer3D(int flag)
    {
        return NativeMethods.Native_0730(flag);
    }

    public static int SetZBufferCmpType3D(int cmpType)
    {
        return NativeMethods.Native_0731(cmpType);
    }

    public static int SetZBias3D(int bias)
    {
        return NativeMethods.Native_0732(bias);
    }

    public static int SetDrawZ(float z)
    {
        return NativeMethods.Native_0733(z);
    }

    public static int SetUseReversedZ(int flag)
    {
        return NativeMethods.Native_0734(flag);
    }

    public static int SetDrawArea(int x1, int y1, int x2, int y2)
    {
        return NativeMethods.Native_0735(x1, y1, x2, y2);
    }

    public static int GetDrawArea(nint rect)
    {
        return NativeMethods.Native_0736(rect);
    }

    public static int SetDrawAreaFull()
    {
        return NativeMethods.Native_0737();
    }

    public static int SetDraw3DScale(float scale)
    {
        return NativeMethods.Native_0738(scale);
    }

    public static int SetRestoreShredPoint(nint shredPoint)
    {
        return NativeMethods.Native_0739(shredPoint);
    }

    public static int SetRestoreGraphCallback(nint callback)
    {
        return NativeMethods.Native_0740(callback);
    }

    public static int RunRestoreShred()
    {
        return NativeMethods.Native_0741();
    }

    public static int SetGraphicsDeviceRestoreCallbackFunction(nint callback, nint callbackData)
    {
        return NativeMethods.Native_0742(callback, callbackData);
    }

    public static int SetGraphicsDeviceLostCallbackFunction(nint callback, nint callbackData)
    {
        return NativeMethods.Native_0743(callback, callbackData);
    }

    public static int SetTransformTo2D(MATRIX matrix)
    {
        return NativeMethods.Native_0744(in matrix);
    }

    public static int SetTransformTo2DD(MATRIX_D matrix)
    {
        return NativeMethods.Native_0745(in matrix);
    }

    public static int ResetTransformTo2D()
    {
        return NativeMethods.Native_0746();
    }

    public static int SetTransformToWorld(MATRIX matrix)
    {
        return NativeMethods.Native_0747(in matrix);
    }

    public static int SetTransformToWorldD(MATRIX_D matrix)
    {
        return NativeMethods.Native_0748(in matrix);
    }

    public static int GetTransformToWorldMatrix(out MATRIX matBuf)
    {
        return NativeMethods.Native_0749(out matBuf);
    }

    public static int GetTransformToWorldMatrixD(out MATRIX_D matBuf)
    {
        return NativeMethods.Native_0750(out matBuf);
    }

    public static int SetTransformToView(MATRIX matrix)
    {
        return NativeMethods.Native_0751(in matrix);
    }

    public static int SetTransformToViewD(MATRIX_D matrix)
    {
        return NativeMethods.Native_0752(in matrix);
    }

    public static int GetTransformToViewMatrix(out MATRIX matBuf)
    {
        return NativeMethods.Native_0753(out matBuf);
    }

    public static int GetTransformToViewMatrixD(out MATRIX_D matBuf)
    {
        return NativeMethods.Native_0754(out matBuf);
    }

    public static int SetTransformToProjection(MATRIX matrix)
    {
        return NativeMethods.Native_0755(in matrix);
    }

    public static int SetTransformToProjectionD(MATRIX_D matrix)
    {
        return NativeMethods.Native_0756(in matrix);
    }

    public static int GetTransformToProjectionMatrix(out MATRIX matBuf)
    {
        return NativeMethods.Native_0757(out matBuf);
    }

    public static int GetTransformToProjectionMatrixD(out MATRIX_D matBuf)
    {
        return NativeMethods.Native_0758(out matBuf);
    }

    public static int SetTransformToViewport(MATRIX matrix)
    {
        return NativeMethods.Native_0759(in matrix);
    }

    public static int SetTransformToViewportD(MATRIX_D matrix)
    {
        return NativeMethods.Native_0760(in matrix);
    }

    public static int GetTransformToViewportMatrix(out MATRIX matBuf)
    {
        return NativeMethods.Native_0761(out matBuf);
    }

    public static int GetTransformToViewportMatrixD(out MATRIX_D matBuf)
    {
        return NativeMethods.Native_0762(out matBuf);
    }

    public static int GetTransformToAPIViewportMatrix(out MATRIX matBuf)
    {
        return NativeMethods.Native_0763(out matBuf);
    }

    public static int GetTransformToAPIViewportMatrixD(out MATRIX_D matBuf)
    {
        return NativeMethods.Native_0764(out matBuf);
    }

    public static int SetDefTransformMatrix()
    {
        return NativeMethods.Native_0765();
    }

    public static int GetTransformPosition(out VECTOR localPos, out float x, out float y)
    {
        return NativeMethods.Native_0766(out localPos, out x, out y);
    }

    public static int GetTransformPositionD(out VECTOR_D localPos, out double x, out double y)
    {
        return NativeMethods.Native_0767(out localPos, out x, out y);
    }

    public static float GetBillboardPixelSize(VECTOR worldPos, float worldSize)
    {
        return NativeMethods.Native_0768(worldPos, worldSize);
    }

    public static double GetBillboardPixelSizeD(VECTOR_D worldPos, double worldSize)
    {
        return NativeMethods.Native_0769(worldPos, worldSize);
    }

    public static VECTOR ConvWorldPosToViewPos(VECTOR worldPos)
    {
        return NativeMethods.Native_0770(worldPos);
    }

    public static VECTOR_D ConvWorldPosToViewPosD(VECTOR_D worldPos)
    {
        return NativeMethods.Native_0771(worldPos);
    }

    public static VECTOR ConvWorldPosToScreenPos(VECTOR worldPos)
    {
        return NativeMethods.Native_0772(worldPos);
    }

    public static VECTOR_D ConvWorldPosToScreenPosD(VECTOR_D worldPos)
    {
        return NativeMethods.Native_0773(worldPos);
    }

    public static FLOAT4 ConvWorldPosToScreenPosPlusW(VECTOR worldPos)
    {
        return NativeMethods.Native_0774(worldPos);
    }

    public static DOUBLE4 ConvWorldPosToScreenPosPlusWD(VECTOR_D worldPos)
    {
        return NativeMethods.Native_0775(worldPos);
    }

    public static VECTOR ConvScreenPosToWorldPos(VECTOR screenPos)
    {
        return NativeMethods.Native_0776(screenPos);
    }

    public static VECTOR_D ConvScreenPosToWorldPosD(VECTOR_D screenPos)
    {
        return NativeMethods.Native_0777(screenPos);
    }

    public static VECTOR ConvScreenPosToWorldPos_ZLinear(VECTOR screenPos)
    {
        return NativeMethods.Native_0778(screenPos);
    }

    public static VECTOR_D ConvScreenPosToWorldPos_ZLinearD(VECTOR_D screenPos)
    {
        return NativeMethods.Native_0779(screenPos);
    }

    public static int SetUseCullingFlag(int flag)
    {
        return NativeMethods.Native_0780(flag);
    }

    public static int SetUseBackCulling(int flag)
    {
        return NativeMethods.Native_0781(flag);
    }

    public static int GetUseBackCulling()
    {
        return NativeMethods.Native_0782();
    }

    public static int SetUseRightHandClippingProcess(int flag)
    {
        return NativeMethods.Native_0783(flag);
    }

    public static int GetUseRightHandClippingProcess()
    {
        return NativeMethods.Native_0784();
    }

    public static int SetTextureAddressMode(int mode, int stage = -1)
    {
        return NativeMethods.Native_0785(mode, stage);
    }

    public static int SetTextureAddressModeUV(int modeU, int modeV, int stage = -1)
    {
        return NativeMethods.Native_0786(modeU, modeV, stage);
    }

    public static int SetTextureAddressTransform(float transU, float transV, float scaleU, float scaleV, float rotCenterU, float rotCenterV, float rotate)
    {
        return NativeMethods.Native_0787(transU, transV, scaleU, scaleV, rotCenterU, rotCenterV, rotate);
    }

    public static int SetTextureAddressTransformMatrix(MATRIX matrix)
    {
        return NativeMethods.Native_0788(matrix);
    }

    public static int ResetTextureAddressTransform()
    {
        return NativeMethods.Native_0789();
    }

    public static int SetFogEnable(int flag)
    {
        return NativeMethods.Native_0790(flag);
    }

    public static int GetFogEnable()
    {
        return NativeMethods.Native_0791();
    }

    public static int SetFogMode(int mode)
    {
        return NativeMethods.Native_0792(mode);
    }

    public static int GetFogMode()
    {
        return NativeMethods.Native_0793();
    }

    public static int SetFogColor(int r, int g, int b)
    {
        return NativeMethods.Native_0794(r, g, b);
    }

    public static int GetFogColor(nint r, nint g, nint b)
    {
        return NativeMethods.Native_0795(r, g, b);
    }

    public static int SetFogStartEnd(float start, float end)
    {
        return NativeMethods.Native_0796(start, end);
    }

    public static int GetFogStartEnd(nint start, nint end)
    {
        return NativeMethods.Native_0797(start, end);
    }

    public static int SetFogDensity(float density)
    {
        return NativeMethods.Native_0798(density);
    }

    public static float GetFogDensity()
    {
        return NativeMethods.Native_0799();
    }

    public static int SetVerticalFogEnable(int flag)
    {
        return NativeMethods.Native_0800(flag);
    }

    public static int GetVerticalFogEnable()
    {
        return NativeMethods.Native_0801();
    }

    public static int SetVerticalFogMode(int mode)
    {
        return NativeMethods.Native_0802(mode);
    }

    public static int GetVerticalFogMode()
    {
        return NativeMethods.Native_0803();
    }

    public static int SetVerticalFogColor(int r, int g, int b)
    {
        return NativeMethods.Native_0804(r, g, b);
    }

    public static int GetVerticalFogColor(nint r, nint g, nint b)
    {
        return NativeMethods.Native_0805(r, g, b);
    }

    public static int SetVerticalFogStartEnd(float start, float end)
    {
        return NativeMethods.Native_0806(start, end);
    }

    public static int GetVerticalFogStartEnd(nint start, nint end)
    {
        return NativeMethods.Native_0807(start, end);
    }

    public static int SetVerticalFogDensity(float start, float density)
    {
        return NativeMethods.Native_0808(start, density);
    }

    public static int GetVerticalFogDensity(nint start, nint density)
    {
        return NativeMethods.Native_0809(start, density);
    }

    public static uint GetPixel(int x, int y)
    {
        return NativeMethods.Native_0810(x, y);
    }

    public static uint GetPixelDX(int x, int y)
    {
        return NativeMethods.Native_0811(x, y);
    }

    public static COLOR_F GetPixelF(int x, int y)
    {
        return NativeMethods.Native_0812(x, y);
    }

    public static int SetBackgroundColor(int red, int green, int blue, int alpha = 0)
    {
        return NativeMethods.Native_0813(red, green, blue, alpha);
    }

    public static int GetBackgroundColor(nint red, nint green, nint blue, nint alpha = 0)
    {
        return NativeMethods.Native_0814(red, green, blue, alpha);
    }

    public static int GetDrawScreenGraph(int x1, int y1, int x2, int y2, int grHandle, int useClientFlag = TRUE)
    {
        return NativeMethods.Native_0815(x1, y1, x2, y2, grHandle, useClientFlag);
    }

    public static int BltDrawValidGraph(int targetDrawValidGrHandle, int x1, int y1, int x2, int y2, int destX, int destY, int destGrHandle)
    {
        return NativeMethods.Native_0816(targetDrawValidGrHandle, x1, y1, x2, y2, destX, destY, destGrHandle);
    }

    public static int ScreenFlip()
    {
        return NativeMethods.Native_0817();
    }

    public static int ScreenCopy()
    {
        return NativeMethods.Native_0818();
    }

    public static int WaitVSync(int syncNum)
    {
        return NativeMethods.Native_0819(syncNum);
    }

    public static int ClearDrawScreen(nint clearRect = 0)
    {
        return NativeMethods.Native_0820(clearRect);
    }

    public static int ClearDrawScreenZBuffer(nint clearRect = 0)
    {
        return NativeMethods.Native_0821(clearRect);
    }

    public static int ClsDrawScreen()
    {
        return NativeMethods.Native_0822();
    }

    public static int SetDrawScreen(int drawScreen)
    {
        return NativeMethods.Native_0823(drawScreen);
    }

    public static int GetDrawScreen()
    {
        return NativeMethods.Native_0824();
    }

    public static int GetActiveGraph()
    {
        return NativeMethods.Native_0825();
    }

    public static int SetUseSetDrawScreenSettingReset(int useFlag)
    {
        return NativeMethods.Native_0826(useFlag);
    }

    public static int GetUseSetDrawScreenSettingReset()
    {
        return NativeMethods.Native_0827();
    }

    public static int SetDrawZBuffer(int drawScreen)
    {
        return NativeMethods.Native_0828(drawScreen);
    }

    public static int SetGraphMode(int screenSizeX, int screenSizeY, int colorBitDepth, int refreshRate = 60)
    {
        return NativeMethods.Native_0829(screenSizeX, screenSizeY, colorBitDepth, refreshRate);
    }

    public static int SetUserScreenImage(nint image, int pixelFormat)
    {
        return NativeMethods.Native_0830(image, pixelFormat);
    }

    public static int SetFullScreenResolutionMode(int resolutionMode)
    {
        return NativeMethods.Native_0831(resolutionMode);
    }

    public static int GetFullScreenResolutionMode(nint resolutionMode, nint useResolutionMode)
    {
        return NativeMethods.Native_0832(resolutionMode, useResolutionMode);
    }

    public static int GetUseFullScreenResolutionMode()
    {
        return NativeMethods.Native_0833();
    }

    public static int SetFullScreenScalingMode(int scalingMode, int fitScaling = FALSE)
    {
        return NativeMethods.Native_0834(scalingMode, fitScaling);
    }

    public static int SetEmulation320x240(int flag)
    {
        return NativeMethods.Native_0835(flag);
    }

    public static int SetZBufferSize(int zBufferSizeX, int zBufferSizeY)
    {
        return NativeMethods.Native_0836(zBufferSizeX, zBufferSizeY);
    }

    public static int SetZBufferBitDepth(int bitDepth)
    {
        return NativeMethods.Native_0837(bitDepth);
    }

    public static int SetWaitVSyncFlag(int flag)
    {
        return NativeMethods.Native_0838(flag);
    }

    public static int GetWaitVSyncFlag()
    {
        return NativeMethods.Native_0839();
    }

    public static int SetFullSceneAntiAliasingMode(int samples, int quality)
    {
        return NativeMethods.Native_0840(samples, quality);
    }

    public static int SetGraphDisplayArea(int x1, int y1, int x2, int y2)
    {
        return NativeMethods.Native_0841(x1, y1, x2, y2);
    }

    public static int SetChangeScreenModeGraphicsSystemResetFlag(int flag)
    {
        return NativeMethods.Native_0842(flag);
    }

    public static int GetScreenState(nint sizeX, nint sizeY, nint colorBitDepth)
    {
        return NativeMethods.Native_0843(sizeX, sizeY, colorBitDepth);
    }

    public static int GetDrawScreenSize(nint xBuf, nint yBuf)
    {
        return NativeMethods.Native_0844(xBuf, yBuf);
    }

    public static int GetScreenBitDepth()
    {
        return NativeMethods.Native_0845();
    }

    public static int GetColorBitDepth()
    {
        return NativeMethods.Native_0846();
    }

    public static int GetChangeDisplayFlag()
    {
        return NativeMethods.Native_0847();
    }

    public static int GetVideoMemorySize(nint allSize, nint freeSize)
    {
        return NativeMethods.Native_0848(allSize, freeSize);
    }

    public static int GetVideoMemorySizeEx(nint totalSize, nint useSize)
    {
        return NativeMethods.Native_0849(totalSize, useSize);
    }

    public static int GetRefreshRate()
    {
        return NativeMethods.Native_0850();
    }

    public static int GetDisplayNum()
    {
        return NativeMethods.Native_0851();
    }

    public static int GetDisplayInfo(int displayIndex, nint desktopRectX, nint desktopRectY, nint desktopSizeX, nint desktopSizeY, nint isPrimary, nint desktopRefreshRate = 0)
    {
        return NativeMethods.Native_0852(displayIndex, desktopRectX, desktopRectY, desktopSizeX, desktopSizeY, isPrimary, desktopRefreshRate);
    }

    public static int GetDisplayModeNum(int displayIndex = 0)
    {
        return NativeMethods.Native_0853(displayIndex);
    }

    public static DISPLAYMODEDATA GetDisplayMode(int modeIndex, int displayIndex = 0)
    {
        return NativeMethods.Native_0854(modeIndex, displayIndex);
    }

    public static DISPLAYMODEDATA GetFullScreenUseDisplayMode()
    {
        return NativeMethods.Native_0855();
    }

    public static int GetDisplayMaxResolution(nint sizeX, nint sizeY, int displayIndex = 0)
    {
        return NativeMethods.Native_0856(sizeX, sizeY, displayIndex);
    }

    public static nint GetDispColorData()
    {
        return NativeMethods.Native_0857();
    }

    public static int GetMultiDrawScreenNum()
    {
        return NativeMethods.Native_0858();
    }

    public static int GetDrawFloatCoordType()
    {
        return NativeMethods.Native_0859();
    }

    public static int SetUseNormalDrawShader(int flag)
    {
        return NativeMethods.Native_0860(flag);
    }

    public static int SetUseSoftwareRenderModeFlag(int flag)
    {
        return NativeMethods.Native_0861(flag);
    }

    public static int SetNotUse3DFlag(int flag)
    {
        return NativeMethods.Native_0862(flag);
    }

    public static int SetUse3DFlag(int flag)
    {
        return NativeMethods.Native_0863(flag);
    }

    public static int GetUse3DFlag()
    {
        return NativeMethods.Native_0864();
    }

    public static int SetScreenMemToVramFlag(int flag)
    {
        return NativeMethods.Native_0865(flag);
    }

    public static int GetScreenMemToSystemMemFlag()
    {
        return NativeMethods.Native_0866();
    }

    public static int SetWindowDrawRect(nint drawRect)
    {
        return NativeMethods.Native_0867(drawRect);
    }

    public static int RestoreGraphSystem()
    {
        return NativeMethods.Native_0868();
    }

    public static int SetUseHardwareVertexProcessing(int flag)
    {
        return NativeMethods.Native_0869(flag);
    }

    public static int SetUsePixelLighting(int flag)
    {
        return NativeMethods.Native_0870(flag);
    }

    public static int SetUseOldDrawModiGraphCodeFlag(int flag)
    {
        return NativeMethods.Native_0871(flag);
    }

    public static int SetUseVramFlag(int flag)
    {
        return NativeMethods.Native_0872(flag);
    }

    public static int GetUseVramFlag()
    {
        return NativeMethods.Native_0873();
    }

    public static int SetBasicBlendFlag(int flag)
    {
        return NativeMethods.Native_0874(flag);
    }

    public static int SetUseBasicGraphDraw3DDeviceMethodFlag(int flag)
    {
        return NativeMethods.Native_0875(flag);
    }

    public static int SetUseDisplayIndex(int index)
    {
        return NativeMethods.Native_0876(index);
    }

    public static int RenderVertex()
    {
        return NativeMethods.Native_0877();
    }

    public static int GetDrawCallCount()
    {
        return NativeMethods.Native_0878();
    }

    public static float GetFPS()
    {
        return NativeMethods.Native_0879();
    }

    public static int SaveDrawScreen(int x1, int y1, int x2, int y2, [MarshalAs(UnmanagedType.LPWStr)] string? fileName, int saveType = DX_IMAGESAVETYPE_BMP, int jpeg_Quality = 80, int jpeg_Sample2x1 = TRUE, int png_CompressionLevel = -1)
    {
        return NativeMethods.Native_0880(x1, y1, x2, y2, fileName, saveType, jpeg_Quality, jpeg_Sample2x1, png_CompressionLevel);
    }

    public static int SaveDrawScreenWithStrLen(int x1, int y1, int x2, int y2, [MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int saveType = DX_IMAGESAVETYPE_BMP, int jpeg_Quality = 80, int jpeg_Sample2x1 = TRUE, int png_CompressionLevel = -1)
    {
        return NativeMethods.Native_0881(x1, y1, x2, y2, fileName, fileNameLength, saveType, jpeg_Quality, jpeg_Sample2x1, png_CompressionLevel);
    }

    public static int SaveDrawScreenToBMP(int x1, int y1, int x2, int y2, [MarshalAs(UnmanagedType.LPWStr)] string? fileName)
    {
        return NativeMethods.Native_0882(x1, y1, x2, y2, fileName);
    }

    public static int SaveDrawScreenToBMPWithStrLen(int x1, int y1, int x2, int y2, [MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength)
    {
        return NativeMethods.Native_0883(x1, y1, x2, y2, fileName, fileNameLength);
    }

    public static int SaveDrawScreenToDDS(int x1, int y1, int x2, int y2, [MarshalAs(UnmanagedType.LPWStr)] string? fileName)
    {
        return NativeMethods.Native_0884(x1, y1, x2, y2, fileName);
    }

    public static int SaveDrawScreenToDDSWithStrLen(int x1, int y1, int x2, int y2, [MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength)
    {
        return NativeMethods.Native_0885(x1, y1, x2, y2, fileName, fileNameLength);
    }

    public static int SaveDrawScreenToJPEG(int x1, int y1, int x2, int y2, [MarshalAs(UnmanagedType.LPWStr)] string? fileName, int quality = 80, int sample2x1 = TRUE)
    {
        return NativeMethods.Native_0886(x1, y1, x2, y2, fileName, quality, sample2x1);
    }

    public static int SaveDrawScreenToJPEGWithStrLen(int x1, int y1, int x2, int y2, [MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int quality = 80, int sample2x1 = TRUE)
    {
        return NativeMethods.Native_0887(x1, y1, x2, y2, fileName, fileNameLength, quality, sample2x1);
    }

    public static int SaveDrawScreenToPNG(int x1, int y1, int x2, int y2, [MarshalAs(UnmanagedType.LPWStr)] string? fileName, int compressionLevel = -1)
    {
        return NativeMethods.Native_0888(x1, y1, x2, y2, fileName, compressionLevel);
    }

    public static int SaveDrawScreenToPNGWithStrLen(int x1, int y1, int x2, int y2, [MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int compressionLevel = -1)
    {
        return NativeMethods.Native_0889(x1, y1, x2, y2, fileName, fileNameLength, compressionLevel);
    }

    public static int SaveDrawValidGraph(int grHandle, int x1, int y1, int x2, int y2, [MarshalAs(UnmanagedType.LPWStr)] string? fileName, int saveType = DX_IMAGESAVETYPE_BMP, int jpeg_Quality = 80, int jpeg_Sample2x1 = TRUE, int png_CompressionLevel = -1)
    {
        return NativeMethods.Native_0890(grHandle, x1, y1, x2, y2, fileName, saveType, jpeg_Quality, jpeg_Sample2x1, png_CompressionLevel);
    }

    public static int SaveDrawValidGraphWithStrLen(int grHandle, int x1, int y1, int x2, int y2, [MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int saveType = DX_IMAGESAVETYPE_BMP, int jpeg_Quality = 80, int jpeg_Sample2x1 = TRUE, int png_CompressionLevel = -1)
    {
        return NativeMethods.Native_0891(grHandle, x1, y1, x2, y2, fileName, fileNameLength, saveType, jpeg_Quality, jpeg_Sample2x1, png_CompressionLevel);
    }

    public static int SaveDrawValidGraphToBMP(int grHandle, int x1, int y1, int x2, int y2, [MarshalAs(UnmanagedType.LPWStr)] string? fileName)
    {
        return NativeMethods.Native_0892(grHandle, x1, y1, x2, y2, fileName);
    }

    public static int SaveDrawValidGraphToBMPWithStrLen(int grHandle, int x1, int y1, int x2, int y2, [MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength)
    {
        return NativeMethods.Native_0893(grHandle, x1, y1, x2, y2, fileName, fileNameLength);
    }

    public static int SaveDrawValidGraphToDDS(int grHandle, int x1, int y1, int x2, int y2, [MarshalAs(UnmanagedType.LPWStr)] string? fileName)
    {
        return NativeMethods.Native_0894(grHandle, x1, y1, x2, y2, fileName);
    }

    public static int SaveDrawValidGraphToDDSWithStrLen(int grHandle, int x1, int y1, int x2, int y2, [MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength)
    {
        return NativeMethods.Native_0895(grHandle, x1, y1, x2, y2, fileName, fileNameLength);
    }

    public static int SaveDrawValidGraphToJPEG(int grHandle, int x1, int y1, int x2, int y2, [MarshalAs(UnmanagedType.LPWStr)] string? fileName, int quality = 80, int sample2x1 = TRUE)
    {
        return NativeMethods.Native_0896(grHandle, x1, y1, x2, y2, fileName, quality, sample2x1);
    }

    public static int SaveDrawValidGraphToJPEGWithStrLen(int grHandle, int x1, int y1, int x2, int y2, [MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int quality = 80, int sample2x1 = TRUE)
    {
        return NativeMethods.Native_0897(grHandle, x1, y1, x2, y2, fileName, fileNameLength, quality, sample2x1);
    }

    public static int SaveDrawValidGraphToPNG(int grHandle, int x1, int y1, int x2, int y2, [MarshalAs(UnmanagedType.LPWStr)] string? fileName, int compressionLevel = -1)
    {
        return NativeMethods.Native_0898(grHandle, x1, y1, x2, y2, fileName, compressionLevel);
    }

    public static int SaveDrawValidGraphToPNGWithStrLen(int grHandle, int x1, int y1, int x2, int y2, [MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int compressionLevel = -1)
    {
        return NativeMethods.Native_0899(grHandle, x1, y1, x2, y2, fileName, fileNameLength, compressionLevel);
    }

    public static int CreateVertexBuffer(int vertexNum, int vertexType)
    {
        return NativeMethods.Native_0900(vertexNum, vertexType);
    }

    public static int DeleteVertexBuffer(int vertexBufHandle)
    {
        return NativeMethods.Native_0901(vertexBufHandle);
    }

    public static int InitVertexBuffer()
    {
        return NativeMethods.Native_0902();
    }

    public static int SetVertexBufferData(int setIndex, nint vertexArray, int vertexNum, int vertexBufHandle)
    {
        return NativeMethods.Native_0903(setIndex, vertexArray, vertexNum, vertexBufHandle);
    }

    public static int SetVertexBufferData(int setIndex, byte[] vertexArray, int vertexNum, int vertexBufHandle)
    {
        return NativeMethods.Native_0903(setIndex, vertexArray, vertexNum, vertexBufHandle);
    }

    public static nint GetBufferVertexBuffer(int vertexBufHandle)
    {
        return NativeMethods.Native_0904(vertexBufHandle);
    }

    public static int UpdateVertexBuffer(int vertexBufHandle, int updateStartIndex, int updateVertexNum)
    {
        return NativeMethods.Native_0905(vertexBufHandle, updateStartIndex, updateVertexNum);
    }

    public static int CreateIndexBuffer(int indexNum, int indexType)
    {
        return NativeMethods.Native_0906(indexNum, indexType);
    }

    public static int DeleteIndexBuffer(int indexBufHandle)
    {
        return NativeMethods.Native_0907(indexBufHandle);
    }

    public static int InitIndexBuffer()
    {
        return NativeMethods.Native_0908();
    }

    public static int SetIndexBufferData(int setIndex, nint indexArray, int indexNum, int indexBufHandle)
    {
        return NativeMethods.Native_0909(setIndex, indexArray, indexNum, indexBufHandle);
    }

    public static int SetIndexBufferData(int setIndex, byte[] indexArray, int indexNum, int indexBufHandle)
    {
        return NativeMethods.Native_0909(setIndex, indexArray, indexNum, indexBufHandle);
    }

    public static int SetIndexBufferData(int setIndex, ushort[] indexArray, int indexNum, int indexBufHandle)
    {
        return NativeMethods.Native_0909(setIndex, indexArray, indexNum, indexBufHandle);
    }

    public static int SetIndexBufferData(int setIndex, uint[] indexArray, int indexNum, int indexBufHandle)
    {
        return NativeMethods.Native_0909(setIndex, indexArray, indexNum, indexBufHandle);
    }

    public static nint GetBufferIndexBuffer(int indexBufHandle)
    {
        return NativeMethods.Native_0910(indexBufHandle);
    }

    public static int UpdateIndexBuffer(int indexBufHandle, int updateStartIndex, int updateIndexNum)
    {
        return NativeMethods.Native_0911(indexBufHandle, updateStartIndex, updateIndexNum);
    }

    public static int GetMaxPrimitiveCount()
    {
        return NativeMethods.Native_0912();
    }

    public static int GetMaxVertexIndex()
    {
        return NativeMethods.Native_0913();
    }

    public static int GetValidShaderVersion()
    {
        return NativeMethods.Native_0914();
    }

    public static int LoadVertexShader([MarshalAs(UnmanagedType.LPWStr)] string? fileName)
    {
        return NativeMethods.Native_0915(fileName);
    }

    public static int LoadVertexShaderWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength)
    {
        return NativeMethods.Native_0916(fileName, fileNameLength);
    }

    public static int LoadGeometryShader([MarshalAs(UnmanagedType.LPWStr)] string? fileName)
    {
        return NativeMethods.Native_0917(fileName);
    }

    public static int LoadGeometryShaderWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength)
    {
        return NativeMethods.Native_0918(fileName, fileNameLength);
    }

    public static int LoadPixelShader([MarshalAs(UnmanagedType.LPWStr)] string? fileName)
    {
        return NativeMethods.Native_0919(fileName);
    }

    public static int LoadPixelShaderWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength)
    {
        return NativeMethods.Native_0920(fileName, fileNameLength);
    }

    public static int LoadVertexShaderFromMem(nint imageAddress, int imageSize)
    {
        return NativeMethods.Native_0921(imageAddress, imageSize);
    }

    public static int LoadGeometryShaderFromMem(nint imageAddress, int imageSize)
    {
        return NativeMethods.Native_0922(imageAddress, imageSize);
    }

    public static int LoadPixelShaderFromMem(nint imageAddress, int imageSize)
    {
        return NativeMethods.Native_0923(imageAddress, imageSize);
    }

    public static int DeleteShader(int shaderHandle)
    {
        return NativeMethods.Native_0924(shaderHandle);
    }

    public static int InitShader()
    {
        return NativeMethods.Native_0925();
    }

    public static int GetConstIndexToShader([MarshalAs(UnmanagedType.LPWStr)] string? constantName, int shaderHandle)
    {
        return NativeMethods.Native_0926(constantName, shaderHandle);
    }

    public static int GetConstIndexToShaderWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? constantName, nuint constantNameLength, int shaderHandle)
    {
        return NativeMethods.Native_0927(constantName, constantNameLength, shaderHandle);
    }

    public static int GetConstCountToShader([MarshalAs(UnmanagedType.LPWStr)] string? constantName, int shaderHandle)
    {
        return NativeMethods.Native_0928(constantName, shaderHandle);
    }

    public static int GetConstCountToShaderWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? constantName, nuint constantNameLength, int shaderHandle)
    {
        return NativeMethods.Native_0929(constantName, constantNameLength, shaderHandle);
    }

    public static nint GetConstDefaultParamFToShader([MarshalAs(UnmanagedType.LPWStr)] string? constantName, int shaderHandle)
    {
        return NativeMethods.Native_0930(constantName, shaderHandle);
    }

    public static nint GetConstDefaultParamFToShaderWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? constantName, nuint constantNameLength, int shaderHandle)
    {
        return NativeMethods.Native_0931(constantName, constantNameLength, shaderHandle);
    }

    public static int SetVSConstSF(int constantIndex, float param)
    {
        return NativeMethods.Native_0932(constantIndex, param);
    }

    public static int SetVSConstF(int constantIndex, FLOAT4 param)
    {
        return NativeMethods.Native_0933(constantIndex, param);
    }

    public static int SetVSConstFMtx(int constantIndex, MATRIX param)
    {
        return NativeMethods.Native_0934(constantIndex, param);
    }

    public static int SetVSConstFMtxT(int constantIndex, MATRIX param)
    {
        return NativeMethods.Native_0935(constantIndex, param);
    }

    public static int SetVSConstSI(int constantIndex, int param)
    {
        return NativeMethods.Native_0936(constantIndex, param);
    }

    public static int SetVSConstI(int constantIndex, INT4 param)
    {
        return NativeMethods.Native_0937(constantIndex, param);
    }

    public static int SetVSConstB(int constantIndex, int param)
    {
        return NativeMethods.Native_0938(constantIndex, param);
    }

    public static int SetVSConstSFArray(int constantIndex, float[] paramArray, int paramNum)
    {
        return NativeMethods.Native_0939(constantIndex, paramArray, paramNum);
    }

    public static int SetVSConstFArray(int constantIndex, FLOAT4[] paramArray, int paramNum)
    {
        return NativeMethods.Native_0940(constantIndex, paramArray, paramNum);
    }

    public static int SetVSConstFMtxArray(int constantIndex, MATRIX[] paramArray, int paramNum)
    {
        return NativeMethods.Native_0941(constantIndex, paramArray, paramNum);
    }

    public static int SetVSConstFMtxTArray(int constantIndex, MATRIX[] paramArray, int paramNum)
    {
        return NativeMethods.Native_0942(constantIndex, paramArray, paramNum);
    }

    public static int SetVSConstSIArray(int constantIndex, int[] paramArray, int paramNum)
    {
        return NativeMethods.Native_0943(constantIndex, paramArray, paramNum);
    }

    public static int SetVSConstIArray(int constantIndex, INT4[] paramArray, int paramNum)
    {
        return NativeMethods.Native_0944(constantIndex, paramArray, paramNum);
    }

    public static int SetVSConstBArray(int constantIndex, int[] paramArray, int paramNum)
    {
        return NativeMethods.Native_0945(constantIndex, paramArray, paramNum);
    }

    public static int ResetVSConstF(int constantIndex, int paramNum)
    {
        return NativeMethods.Native_0946(constantIndex, paramNum);
    }

    public static int ResetVSConstI(int constantIndex, int paramNum)
    {
        return NativeMethods.Native_0947(constantIndex, paramNum);
    }

    public static int ResetVSConstB(int constantIndex, int paramNum)
    {
        return NativeMethods.Native_0948(constantIndex, paramNum);
    }

    public static int SetPSConstSF(int constantIndex, float param)
    {
        return NativeMethods.Native_0949(constantIndex, param);
    }

    public static int SetPSConstF(int constantIndex, FLOAT4 param)
    {
        return NativeMethods.Native_0950(constantIndex, param);
    }

    public static int SetPSConstFMtx(int constantIndex, MATRIX param)
    {
        return NativeMethods.Native_0951(constantIndex, param);
    }

    public static int SetPSConstFMtxT(int constantIndex, MATRIX param)
    {
        return NativeMethods.Native_0952(constantIndex, param);
    }

    public static int SetPSConstSI(int constantIndex, int param)
    {
        return NativeMethods.Native_0953(constantIndex, param);
    }

    public static int SetPSConstI(int constantIndex, INT4 param)
    {
        return NativeMethods.Native_0954(constantIndex, param);
    }

    public static int SetPSConstB(int constantIndex, int param)
    {
        return NativeMethods.Native_0955(constantIndex, param);
    }

    public static int SetPSConstSFArray(int constantIndex, float[] paramArray, int paramNum)
    {
        return NativeMethods.Native_0956(constantIndex, paramArray, paramNum);
    }

    public static int SetPSConstFArray(int constantIndex, FLOAT4[] paramArray, int paramNum)
    {
        return NativeMethods.Native_0957(constantIndex, paramArray, paramNum);
    }

    public static int SetPSConstFMtxArray(int constantIndex, MATRIX[] paramArray, int paramNum)
    {
        return NativeMethods.Native_0958(constantIndex, paramArray, paramNum);
    }

    public static int SetPSConstFMtxTArray(int constantIndex, MATRIX[] paramArray, int paramNum)
    {
        return NativeMethods.Native_0959(constantIndex, paramArray, paramNum);
    }

    public static int SetPSConstSIArray(int constantIndex, int[] paramArray, int paramNum)
    {
        return NativeMethods.Native_0960(constantIndex, paramArray, paramNum);
    }

    public static int SetPSConstIArray(int constantIndex, INT4[] paramArray, int paramNum)
    {
        return NativeMethods.Native_0961(constantIndex, paramArray, paramNum);
    }

    public static int SetPSConstBArray(int constantIndex, int[] paramArray, int paramNum)
    {
        return NativeMethods.Native_0962(constantIndex, paramArray, paramNum);
    }

    public static int ResetPSConstF(int constantIndex, int paramNum)
    {
        return NativeMethods.Native_0963(constantIndex, paramNum);
    }

    public static int ResetPSConstI(int constantIndex, int paramNum)
    {
        return NativeMethods.Native_0964(constantIndex, paramNum);
    }

    public static int ResetPSConstB(int constantIndex, int paramNum)
    {
        return NativeMethods.Native_0965(constantIndex, paramNum);
    }

    public static int SetRenderTargetToShader(int targetIndex, int drawScreen, int surfaceIndex = 0, int mipLevel = 0)
    {
        return NativeMethods.Native_0966(targetIndex, drawScreen, surfaceIndex, mipLevel);
    }

    public static int SetUseTextureToShader(int stageIndex, int graphHandle)
    {
        return NativeMethods.Native_0967(stageIndex, graphHandle);
    }

    public static int SetUseVertexShader(int shaderHandle)
    {
        return NativeMethods.Native_0968(shaderHandle);
    }

    public static int SetUseGeometryShader(int shaderHandle)
    {
        return NativeMethods.Native_0969(shaderHandle);
    }

    public static int SetUsePixelShader(int shaderHandle)
    {
        return NativeMethods.Native_0970(shaderHandle);
    }

    public static int CalcPolygonBinormalAndTangentsToShader(VERTEX3DSHADER[] vertexArray, int polygonNum)
    {
        return NativeMethods.Native_0971(vertexArray, polygonNum);
    }

    public static int CalcPolygonIndexedBinormalAndTangentsToShader(VERTEX3DSHADER[] vertexArray, int vertexNum, ushort[] indexArray, int polygonNum)
    {
        return NativeMethods.Native_0972(vertexArray, vertexNum, indexArray, polygonNum);
    }

    public static int CalcPolygon32bitIndexedBinormalAndTangentsToShader(VERTEX3DSHADER[] vertexArray, int vertexNum, uint[] indexArray, int polygonNum)
    {
        return NativeMethods.Native_0973(vertexArray, vertexNum, indexArray, polygonNum);
    }

    public static int DrawBillboard3DToShader(VECTOR pos, float cx, float cy, float size, float angle, int grHandle, int transFlag, int reverseXFlag = FALSE, int reverseYFlag = FALSE)
    {
        return NativeMethods.Native_0974(pos, cx, cy, size, angle, grHandle, transFlag, reverseXFlag, reverseYFlag);
    }

    public static int DrawPolygon2DToShader(VERTEX2DSHADER[] vertexArray, int polygonNum)
    {
        return NativeMethods.Native_0975(vertexArray, polygonNum);
    }

    public static int DrawPolygon3DToShader(VERTEX3DSHADER[] vertexArray, int polygonNum)
    {
        return NativeMethods.Native_0976(vertexArray, polygonNum);
    }

    public static int DrawPolygonIndexed2DToShader(VERTEX2DSHADER[] vertexArray, int vertexNum, ushort[] indexArray, int polygonNum)
    {
        return NativeMethods.Native_0977(vertexArray, vertexNum, indexArray, polygonNum);
    }

    public static int DrawPolygon32bitIndexed2DToShader(VERTEX2DSHADER[] vertexArray, int vertexNum, uint[] indexArray, int polygonNum)
    {
        return NativeMethods.Native_0978(vertexArray, vertexNum, indexArray, polygonNum);
    }

    public static int DrawPolygonIndexed3DToShader(VERTEX3DSHADER[] vertexArray, int vertexNum, ushort[] indexArray, int polygonNum)
    {
        return NativeMethods.Native_0979(vertexArray, vertexNum, indexArray, polygonNum);
    }

    public static int DrawPolygon32bitIndexed3DToShader(VERTEX3DSHADER[] vertexArray, int vertexNum, uint[] indexArray, int polygonNum)
    {
        return NativeMethods.Native_0980(vertexArray, vertexNum, indexArray, polygonNum);
    }

    public static int DrawPrimitive2DToShader(VERTEX2DSHADER[] vertexArray, int vertexNum, int primitiveType)
    {
        return NativeMethods.Native_0981(vertexArray, vertexNum, primitiveType);
    }

    public static int DrawPrimitive3DToShader(VERTEX3DSHADER[] vertexArray, int vertexNum, int primitiveType)
    {
        return NativeMethods.Native_0982(vertexArray, vertexNum, primitiveType);
    }

    public static int DrawPrimitiveIndexed2DToShader(VERTEX2DSHADER[] vertexArray, int vertexNum, ushort[] indexArray, int indexNum, int primitiveType)
    {
        return NativeMethods.Native_0983(vertexArray, vertexNum, indexArray, indexNum, primitiveType);
    }

    public static int DrawPrimitive32bitIndexed2DToShader(VERTEX2DSHADER[] vertexArray, int vertexNum, uint[] indexArray, int indexNum, int primitiveType)
    {
        return NativeMethods.Native_0984(vertexArray, vertexNum, indexArray, indexNum, primitiveType);
    }

    public static int DrawPrimitiveIndexed3DToShader(VERTEX3DSHADER[] vertexArray, int vertexNum, ushort[] indexArray, int indexNum, int primitiveType)
    {
        return NativeMethods.Native_0985(vertexArray, vertexNum, indexArray, indexNum, primitiveType);
    }

    public static int DrawPrimitive32bitIndexed3DToShader(VERTEX3DSHADER[] vertexArray, int vertexNum, uint[] indexArray, int indexNum, int primitiveType)
    {
        return NativeMethods.Native_0986(vertexArray, vertexNum, indexArray, indexNum, primitiveType);
    }

    public static int DrawPolygon2DToShader2(VERTEX2D[] vertexArray, int polygonNum)
    {
        return NativeMethods.Native_0987(vertexArray, polygonNum);
    }

    public static int DrawPolygon3DToShader2(VERTEX3D[] vertexArray, int polygonNum)
    {
        return NativeMethods.Native_0988(vertexArray, polygonNum);
    }

    public static int DrawPolygonIndexed2DToShader2(VERTEX2D[] vertexArray, int vertexNum, ushort[] indexArray, int polygonNum)
    {
        return NativeMethods.Native_0989(vertexArray, vertexNum, indexArray, polygonNum);
    }

    public static int DrawPolygon32bitIndexed2DToShader2(VERTEX2D[] vertexArray, int vertexNum, uint[] indexArray, int polygonNum)
    {
        return NativeMethods.Native_0990(vertexArray, vertexNum, indexArray, polygonNum);
    }

    public static int DrawPolygonIndexed3DToShader2(VERTEX3D[] vertexArray, int vertexNum, ushort[] indexArray, int polygonNum)
    {
        return NativeMethods.Native_0991(vertexArray, vertexNum, indexArray, polygonNum);
    }

    public static int DrawPolygon32bitIndexed3DToShader2(VERTEX3D[] vertexArray, int vertexNum, uint[] indexArray, int polygonNum)
    {
        return NativeMethods.Native_0992(vertexArray, vertexNum, indexArray, polygonNum);
    }

    public static int DrawPrimitive2DToShader2(VERTEX2D[] vertexArray, int vertexNum, int primitiveType)
    {
        return NativeMethods.Native_0993(vertexArray, vertexNum, primitiveType);
    }

    public static int DrawPrimitive3DToShader2(VERTEX3D[] vertexArray, int vertexNum, int primitiveType)
    {
        return NativeMethods.Native_0994(vertexArray, vertexNum, primitiveType);
    }

    public static int DrawPrimitiveIndexed2DToShader2(VERTEX2D[] vertexArray, int vertexNum, ushort[] indexArray, int indexNum, int primitiveType)
    {
        return NativeMethods.Native_0995(vertexArray, vertexNum, indexArray, indexNum, primitiveType);
    }

    public static int DrawPrimitive32bitIndexed2DToShader2(VERTEX2D[] vertexArray, int vertexNum, uint[] indexArray, int indexNum, int primitiveType)
    {
        return NativeMethods.Native_0996(vertexArray, vertexNum, indexArray, indexNum, primitiveType);
    }

    public static int DrawPrimitiveIndexed3DToShader2(VERTEX3D[] vertexArray, int vertexNum, ushort[] indexArray, int indexNum, int primitiveType)
    {
        return NativeMethods.Native_0997(vertexArray, vertexNum, indexArray, indexNum, primitiveType);
    }

    public static int DrawPrimitive32bitIndexed3DToShader2(VERTEX3D[] vertexArray, int vertexNum, uint[] indexArray, int indexNum, int primitiveType)
    {
        return NativeMethods.Native_0998(vertexArray, vertexNum, indexArray, indexNum, primitiveType);
    }

    public static int DrawPolygon3DToShader_UseVertexBuffer(int vertexBufHandle)
    {
        return NativeMethods.Native_0999(vertexBufHandle);
    }

    public static int DrawPolygonIndexed3DToShader_UseVertexBuffer(int vertexBufHandle, int indexBufHandle)
    {
        return NativeMethods.Native_1000(vertexBufHandle, indexBufHandle);
    }

    public static int DrawPrimitive3DToShader_UseVertexBuffer(int vertexBufHandle, int primitiveType)
    {
        return NativeMethods.Native_1001(vertexBufHandle, primitiveType);
    }

    public static int DrawPrimitive3DToShader_UseVertexBuffer2(int vertexBufHandle, int primitiveType, int startVertex, int useVertexNum)
    {
        return NativeMethods.Native_1002(vertexBufHandle, primitiveType, startVertex, useVertexNum);
    }

    public static int DrawPrimitiveIndexed3DToShader_UseVertexBuffer(int vertexBufHandle, int indexBufHandle, int primitiveType)
    {
        return NativeMethods.Native_1003(vertexBufHandle, indexBufHandle, primitiveType);
    }

    public static int DrawPrimitiveIndexed3DToShader_UseVertexBuffer2(int vertexBufHandle, int indexBufHandle, int primitiveType, int baseVertex, int startVertex, int useVertexNum, int startIndex, int useIndexNum)
    {
        return NativeMethods.Native_1004(vertexBufHandle, indexBufHandle, primitiveType, baseVertex, startVertex, useVertexNum, startIndex, useIndexNum);
    }

    public static int InitShaderConstantBuffer()
    {
        return NativeMethods.Native_1005();
    }

    public static int CreateShaderConstantBuffer(int bufferSize)
    {
        return NativeMethods.Native_1006(bufferSize);
    }

    public static int DeleteShaderConstantBuffer(int sConstBufHandle)
    {
        return NativeMethods.Native_1007(sConstBufHandle);
    }

    public static nint GetBufferShaderConstantBuffer(int sConstBufHandle)
    {
        return NativeMethods.Native_1008(sConstBufHandle);
    }

    public static int UpdateShaderConstantBuffer(int sConstBufHandle)
    {
        return NativeMethods.Native_1009(sConstBufHandle);
    }

    public static int SetShaderConstantBuffer(int sConstBufHandle, int targetShader, int slot)
    {
        return NativeMethods.Native_1010(sConstBufHandle, targetShader, slot);
    }

    public static int SetGraphFilterBltBlendMode(int blendMode)
    {
        return NativeMethods.Native_1011(blendMode);
    }

    public static int SetGraphBlendScalingFilterMode(int isBilinearFilter)
    {
        return NativeMethods.Native_1012(isBilinearFilter);
    }

    public static int GraphFilter(int grHandle, int filterType)
    {
        return NativeMethods.Native_1013(grHandle, filterType);
    }

    public static int GraphFilterBlt(int srcGrHandle, int destGrHandle, int filterType)
    {
        return NativeMethods.Native_1014(srcGrHandle, destGrHandle, filterType);
    }

    public static int GraphFilterRectBlt(int srcGrHandle, int destGrHandle, int srcX1, int srcY1, int srcX2, int srcY2, int destX, int destY, int filterType)
    {
        return NativeMethods.Native_1015(srcGrHandle, destGrHandle, srcX1, srcY1, srcX2, srcY2, destX, destY, filterType);
    }

    public static int GraphBlend(int grHandle, int blendGrHandle, int blendRatio, int blendType)
    {
        return NativeMethods.Native_1016(grHandle, blendGrHandle, blendRatio, blendType);
    }

    public static int GraphBlendBlt(int srcGrHandle, int blendGrHandle, int destGrHandle, int blendRatio, int blendType)
    {
        return NativeMethods.Native_1017(srcGrHandle, blendGrHandle, destGrHandle, blendRatio, blendType);
    }

    public static int GraphBlendRectBlt(int srcGrHandle, int blendGrHandle, int destGrHandle, int srcX1, int srcY1, int srcX2, int srcY2, int blendX, int blendY, int destX, int destY, int blendRatio, int blendType)
    {
        return NativeMethods.Native_1018(srcGrHandle, blendGrHandle, destGrHandle, srcX1, srcY1, srcX2, srcY2, blendX, blendY, destX, destY, blendRatio, blendType);
    }

    public static int GraphBlendRectBlt2(int srcGrHandle, int blendGrHandle, int destGrHandle, int srcX1, int srcY1, int srcX2, int srcY2, int blendX1, int blendY1, int blendX2, int blendY2, int destX, int destY, int blendRatio, int blendType)
    {
        return NativeMethods.Native_1019(srcGrHandle, blendGrHandle, destGrHandle, srcX1, srcY1, srcX2, srcY2, blendX1, blendY1, blendX2, blendY2, destX, destY, blendRatio, blendType);
    }

    public static int PlayMovie([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int exRate, int playType)
    {
        return NativeMethods.Native_1020(fileName, exRate, playType);
    }

    public static int PlayMovieWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int exRate, int playType)
    {
        return NativeMethods.Native_1021(fileName, fileNameLength, exRate, playType);
    }

    public static int GetMovieImageSize_File([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nint sizeX, nint sizeY)
    {
        return NativeMethods.Native_1022(fileName, sizeX, sizeY);
    }

    public static int GetMovieImageSize_File_WithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, nint sizeX, nint sizeY)
    {
        return NativeMethods.Native_1023(fileName, fileNameLength, sizeX, sizeY);
    }

    public static int GetMovieImageSize_Mem(nint fileImage, int fileImageSize, nint sizeX, nint sizeY)
    {
        return NativeMethods.Native_1024(fileImage, fileImageSize, sizeX, sizeY);
    }

    public static int OpenMovieToGraph([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int fullColor = TRUE)
    {
        return NativeMethods.Native_1025(fileName, fullColor);
    }

    public static int OpenMovieToGraphWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int fullColor = TRUE)
    {
        return NativeMethods.Native_1026(fileName, fileNameLength, fullColor);
    }

    public static int PlayMovieToGraph(int graphHandle, int playType = DX_PLAYTYPE_BACK, int sysPlay = 0)
    {
        return NativeMethods.Native_1027(graphHandle, playType, sysPlay);
    }

    public static int PauseMovieToGraph(int graphHandle, int sysPause = 0)
    {
        return NativeMethods.Native_1028(graphHandle, sysPause);
    }

    public static int AddMovieFrameToGraph(int graphHandle, uint frameNum)
    {
        return NativeMethods.Native_1029(graphHandle, frameNum);
    }

    public static int SeekMovieToGraph(int graphHandle, int time)
    {
        return NativeMethods.Native_1030(graphHandle, time);
    }

    public static int SetPlaySpeedRateMovieToGraph(int graphHandle, double speedRate)
    {
        return NativeMethods.Native_1031(graphHandle, speedRate);
    }

    public static int GetMovieStateToGraph(int graphHandle)
    {
        return NativeMethods.Native_1032(graphHandle);
    }

    public static int SetMovieVolumeToGraph(int volume, int graphHandle)
    {
        return NativeMethods.Native_1033(volume, graphHandle);
    }

    public static int GetMovieVolumeToGraph(int graphHandle)
    {
        return NativeMethods.Native_1034(graphHandle);
    }

    public static int ChangeMovieVolumeToGraph(int volume, int graphHandle)
    {
        return NativeMethods.Native_1035(volume, graphHandle);
    }

    public static int GetMovieVolumeToGraph2(int graphHandle)
    {
        return NativeMethods.Native_1036(graphHandle);
    }

    public static nint GetMovieBaseImageToGraph(int graphHandle, nint imageUpdateFlag = 0, int imageUpdateFlagSetOnly = FALSE)
    {
        return NativeMethods.Native_1037(graphHandle, imageUpdateFlag, imageUpdateFlagSetOnly);
    }

    public static int GetMovieTotalFrameToGraph(int graphHandle)
    {
        return NativeMethods.Native_1038(graphHandle);
    }

    public static int TellMovieToGraph(int graphHandle)
    {
        return NativeMethods.Native_1039(graphHandle);
    }

    public static int TellMovieToGraphToFrame(int graphHandle)
    {
        return NativeMethods.Native_1040(graphHandle);
    }

    public static int SeekMovieToGraphToFrame(int graphHandle, int frame)
    {
        return NativeMethods.Native_1041(graphHandle, frame);
    }

    public static long GetOneFrameTimeMovieToGraph(int graphHandle)
    {
        return NativeMethods.Native_1042(graphHandle);
    }

    public static int GetLastUpdateTimeMovieToGraph(int graphHandle)
    {
        return NativeMethods.Native_1043(graphHandle);
    }

    public static int UpdateMovieToGraph(int graphHandle)
    {
        return NativeMethods.Native_1044(graphHandle);
    }

    public static int SetMovieRightImageAlphaFlag(int flag)
    {
        return NativeMethods.Native_1045(flag);
    }

    public static int SetMovieColorA8R8G8B8Flag(int flag)
    {
        return NativeMethods.Native_1046(flag);
    }

    public static int SetMovieUseYUVFormatSurfaceFlag(int flag)
    {
        return NativeMethods.Native_1047(flag);
    }

    public static int SetCameraNearFar(float near, float far)
    {
        return NativeMethods.Native_1048(near, far);
    }

    public static int SetCameraNearFarD(double near, double far)
    {
        return NativeMethods.Native_1049(near, far);
    }

    public static int SetCameraPositionAndTarget_UpVecY(VECTOR position, VECTOR target)
    {
        return NativeMethods.Native_1050(position, target);
    }

    public static int SetCameraPositionAndTarget_UpVecYD(VECTOR_D position, VECTOR_D target)
    {
        return NativeMethods.Native_1051(position, target);
    }

    public static int SetCameraPositionAndTargetAndUpVec(VECTOR position, VECTOR targetPosition, VECTOR upVector)
    {
        return NativeMethods.Native_1052(position, targetPosition, upVector);
    }

    public static int SetCameraPositionAndTargetAndUpVecD(VECTOR_D position, VECTOR_D targetPosition, VECTOR_D upVector)
    {
        return NativeMethods.Native_1053(position, targetPosition, upVector);
    }

    public static int SetCameraPositionAndAngle(VECTOR position, float vRotate, float hRotate, float tRotate)
    {
        return NativeMethods.Native_1054(position, vRotate, hRotate, tRotate);
    }

    public static int SetCameraPositionAndAngleD(VECTOR_D position, double vRotate, double hRotate, double tRotate)
    {
        return NativeMethods.Native_1055(position, vRotate, hRotate, tRotate);
    }

    public static int SetCameraViewMatrix(MATRIX viewMatrix)
    {
        return NativeMethods.Native_1056(viewMatrix);
    }

    public static int SetCameraViewMatrixD(MATRIX_D viewMatrix)
    {
        return NativeMethods.Native_1057(viewMatrix);
    }

    public static int SetCameraScreenCenter(float x, float y)
    {
        return NativeMethods.Native_1058(x, y);
    }

    public static int SetCameraScreenCenterD(double x, double y)
    {
        return NativeMethods.Native_1059(x, y);
    }

    public static int SetupCamera_Perspective(float fov)
    {
        return NativeMethods.Native_1060(fov);
    }

    public static int SetupCamera_PerspectiveD(double fov)
    {
        return NativeMethods.Native_1061(fov);
    }

    public static int SetupCamera_Ortho(float size)
    {
        return NativeMethods.Native_1062(size);
    }

    public static int SetupCamera_OrthoD(double size)
    {
        return NativeMethods.Native_1063(size);
    }

    public static int SetupCamera_ProjectionMatrix(MATRIX projectionMatrix)
    {
        return NativeMethods.Native_1064(projectionMatrix);
    }

    public static int SetupCamera_ProjectionMatrixD(MATRIX_D projectionMatrix)
    {
        return NativeMethods.Native_1065(projectionMatrix);
    }

    public static int SetCameraDotAspect(float dotAspect)
    {
        return NativeMethods.Native_1066(dotAspect);
    }

    public static int SetCameraDotAspectD(double dotAspect)
    {
        return NativeMethods.Native_1067(dotAspect);
    }

    public static int CheckCameraViewClip(VECTOR checkPos)
    {
        return NativeMethods.Native_1068(checkPos);
    }

    public static int CheckCameraViewClipD(VECTOR_D checkPos)
    {
        return NativeMethods.Native_1069(checkPos);
    }

    public static int CheckCameraViewClip_Dir(VECTOR checkPos)
    {
        return NativeMethods.Native_1070(checkPos);
    }

    public static int CheckCameraViewClip_DirD(VECTOR_D checkPos)
    {
        return NativeMethods.Native_1071(checkPos);
    }

    public static int CheckCameraViewClip_Box(VECTOR boxPos1, VECTOR boxPos2)
    {
        return NativeMethods.Native_1072(boxPos1, boxPos2);
    }

    public static int CheckCameraViewClip_BoxD(VECTOR_D boxPos1, VECTOR_D boxPos2)
    {
        return NativeMethods.Native_1073(boxPos1, boxPos2);
    }

    public static float GetCameraNear()
    {
        return NativeMethods.Native_1074();
    }

    public static double GetCameraNearD()
    {
        return NativeMethods.Native_1075();
    }

    public static float GetCameraFar()
    {
        return NativeMethods.Native_1076();
    }

    public static double GetCameraFarD()
    {
        return NativeMethods.Native_1077();
    }

    public static VECTOR GetCameraPosition()
    {
        return NativeMethods.Native_1078();
    }

    public static VECTOR_D GetCameraPositionD()
    {
        return NativeMethods.Native_1079();
    }

    public static VECTOR GetCameraTarget()
    {
        return NativeMethods.Native_1080();
    }

    public static VECTOR_D GetCameraTargetD()
    {
        return NativeMethods.Native_1081();
    }

    public static VECTOR GetCameraUpVector()
    {
        return NativeMethods.Native_1082();
    }

    public static VECTOR_D GetCameraUpVectorD()
    {
        return NativeMethods.Native_1083();
    }

    public static VECTOR GetCameraDownVector()
    {
        return NativeMethods.Native_1084();
    }

    public static VECTOR_D GetCameraDownVectorD()
    {
        return NativeMethods.Native_1085();
    }

    public static VECTOR GetCameraRightVector()
    {
        return NativeMethods.Native_1086();
    }

    public static VECTOR_D GetCameraRightVectorD()
    {
        return NativeMethods.Native_1087();
    }

    public static VECTOR GetCameraLeftVector()
    {
        return NativeMethods.Native_1088();
    }

    public static VECTOR_D GetCameraLeftVectorD()
    {
        return NativeMethods.Native_1089();
    }

    public static VECTOR GetCameraFrontVector()
    {
        return NativeMethods.Native_1090();
    }

    public static VECTOR_D GetCameraFrontVectorD()
    {
        return NativeMethods.Native_1091();
    }

    public static VECTOR GetCameraBackVector()
    {
        return NativeMethods.Native_1092();
    }

    public static VECTOR_D GetCameraBackVectorD()
    {
        return NativeMethods.Native_1093();
    }

    public static float GetCameraAngleHRotate()
    {
        return NativeMethods.Native_1094();
    }

    public static double GetCameraAngleHRotateD()
    {
        return NativeMethods.Native_1095();
    }

    public static float GetCameraAngleVRotate()
    {
        return NativeMethods.Native_1096();
    }

    public static double GetCameraAngleVRotateD()
    {
        return NativeMethods.Native_1097();
    }

    public static float GetCameraAngleTRotate()
    {
        return NativeMethods.Native_1098();
    }

    public static double GetCameraAngleTRotateD()
    {
        return NativeMethods.Native_1099();
    }

    public static MATRIX GetCameraViewMatrix()
    {
        return NativeMethods.Native_1100();
    }

    public static MATRIX_D GetCameraViewMatrixD()
    {
        return NativeMethods.Native_1101();
    }

    public static MATRIX GetCameraBillboardMatrix()
    {
        return NativeMethods.Native_1102();
    }

    public static MATRIX_D GetCameraBillboardMatrixD()
    {
        return NativeMethods.Native_1103();
    }

    public static int GetCameraScreenCenter(nint x, nint y)
    {
        return NativeMethods.Native_1104(x, y);
    }

    public static int GetCameraScreenCenterD(nint x, nint y)
    {
        return NativeMethods.Native_1105(x, y);
    }

    public static float GetCameraFov()
    {
        return NativeMethods.Native_1106();
    }

    public static double GetCameraFovD()
    {
        return NativeMethods.Native_1107();
    }

    public static float GetCameraSize()
    {
        return NativeMethods.Native_1108();
    }

    public static double GetCameraSizeD()
    {
        return NativeMethods.Native_1109();
    }

    public static MATRIX GetCameraProjectionMatrix()
    {
        return NativeMethods.Native_1110();
    }

    public static MATRIX_D GetCameraProjectionMatrixD()
    {
        return NativeMethods.Native_1111();
    }

    public static float GetCameraDotAspect()
    {
        return NativeMethods.Native_1112();
    }

    public static double GetCameraDotAspectD()
    {
        return NativeMethods.Native_1113();
    }

    public static MATRIX GetCameraViewportMatrix()
    {
        return NativeMethods.Native_1114();
    }

    public static MATRIX_D GetCameraViewportMatrixD()
    {
        return NativeMethods.Native_1115();
    }

    public static MATRIX GetCameraAPIViewportMatrix()
    {
        return NativeMethods.Native_1116();
    }

    public static MATRIX_D GetCameraAPIViewportMatrixD()
    {
        return NativeMethods.Native_1117();
    }

    public static int SetUseLighting(int flag)
    {
        return NativeMethods.Native_1118(flag);
    }

    public static int SetMaterialUseVertDifColor(int useFlag)
    {
        return NativeMethods.Native_1119(useFlag);
    }

    public static int SetMaterialUseVertSpcColor(int useFlag)
    {
        return NativeMethods.Native_1120(useFlag);
    }

    public static int SetMaterialParam(MATERIALPARAM material)
    {
        return NativeMethods.Native_1121(material);
    }

    public static int SetUseSpecular(int useFlag)
    {
        return NativeMethods.Native_1122(useFlag);
    }

    public static int SetGlobalAmbientLight(COLOR_F color)
    {
        return NativeMethods.Native_1123(color);
    }

    public static int SetUseLightAngleAttenuation(int useFlag)
    {
        return NativeMethods.Native_1124(useFlag);
    }

    public static int SetUseHalfLambertLighting(int useFlag)
    {
        return NativeMethods.Native_1125(useFlag);
    }

    public static int ChangeLightTypeDir(VECTOR direction)
    {
        return NativeMethods.Native_1126(direction);
    }

    public static int ChangeLightTypeSpot(VECTOR position, VECTOR direction, float outAngle, float inAngle, float range, float atten0, float atten1, float atten2)
    {
        return NativeMethods.Native_1127(position, direction, outAngle, inAngle, range, atten0, atten1, atten2);
    }

    public static int ChangeLightTypePoint(VECTOR position, float range, float atten0, float atten1, float atten2)
    {
        return NativeMethods.Native_1128(position, range, atten0, atten1, atten2);
    }

    public static int GetLightType()
    {
        return NativeMethods.Native_1129();
    }

    public static int SetLightEnable(int enableFlag)
    {
        return NativeMethods.Native_1130(enableFlag);
    }

    public static int GetLightEnable()
    {
        return NativeMethods.Native_1131();
    }

    public static int SetLightDifColor(COLOR_F color)
    {
        return NativeMethods.Native_1132(color);
    }

    public static COLOR_F GetLightDifColor()
    {
        return NativeMethods.Native_1133();
    }

    public static int SetLightSpcColor(COLOR_F color)
    {
        return NativeMethods.Native_1134(color);
    }

    public static COLOR_F GetLightSpcColor()
    {
        return NativeMethods.Native_1135();
    }

    public static int SetLightAmbColor(COLOR_F color)
    {
        return NativeMethods.Native_1136(color);
    }

    public static COLOR_F GetLightAmbColor()
    {
        return NativeMethods.Native_1137();
    }

    public static int SetLightDirection(VECTOR direction)
    {
        return NativeMethods.Native_1138(direction);
    }

    public static VECTOR GetLightDirection()
    {
        return NativeMethods.Native_1139();
    }

    public static int SetLightPosition(VECTOR position)
    {
        return NativeMethods.Native_1140(position);
    }

    public static VECTOR GetLightPosition()
    {
        return NativeMethods.Native_1141();
    }

    public static int SetLightRangeAtten(float range, float atten0, float atten1, float atten2)
    {
        return NativeMethods.Native_1142(range, atten0, atten1, atten2);
    }

    public static int GetLightRangeAtten(nint range, nint atten0, nint atten1, nint atten2)
    {
        return NativeMethods.Native_1143(range, atten0, atten1, atten2);
    }

    public static int SetLightAngle(float outAngle, float inAngle)
    {
        return NativeMethods.Native_1144(outAngle, inAngle);
    }

    public static int GetLightAngle(nint outAngle, nint inAngle)
    {
        return NativeMethods.Native_1145(outAngle, inAngle);
    }

    public static int SetLightUseShadowMap(int smSlotIndex, int useFlag)
    {
        return NativeMethods.Native_1146(smSlotIndex, useFlag);
    }

    public static int CreateDirLightHandle(VECTOR direction)
    {
        return NativeMethods.Native_1147(direction);
    }

    public static int CreateSpotLightHandle(VECTOR position, VECTOR direction, float outAngle, float inAngle, float range, float atten0, float atten1, float atten2)
    {
        return NativeMethods.Native_1148(position, direction, outAngle, inAngle, range, atten0, atten1, atten2);
    }

    public static int CreatePointLightHandle(VECTOR position, float range, float atten0, float atten1, float atten2)
    {
        return NativeMethods.Native_1149(position, range, atten0, atten1, atten2);
    }

    public static int DeleteLightHandle(int lHandle)
    {
        return NativeMethods.Native_1150(lHandle);
    }

    public static int DeleteLightHandleAll()
    {
        return NativeMethods.Native_1151();
    }

    public static int SetLightTypeHandle(int lHandle, int lightType)
    {
        return NativeMethods.Native_1152(lHandle, lightType);
    }

    public static int SetLightEnableHandle(int lHandle, int enableFlag)
    {
        return NativeMethods.Native_1153(lHandle, enableFlag);
    }

    public static int SetLightDifColorHandle(int lHandle, COLOR_F color)
    {
        return NativeMethods.Native_1154(lHandle, color);
    }

    public static int SetLightSpcColorHandle(int lHandle, COLOR_F color)
    {
        return NativeMethods.Native_1155(lHandle, color);
    }

    public static int SetLightAmbColorHandle(int lHandle, COLOR_F color)
    {
        return NativeMethods.Native_1156(lHandle, color);
    }

    public static int SetLightDirectionHandle(int lHandle, VECTOR direction)
    {
        return NativeMethods.Native_1157(lHandle, direction);
    }

    public static int SetLightPositionHandle(int lHandle, VECTOR position)
    {
        return NativeMethods.Native_1158(lHandle, position);
    }

    public static int SetLightRangeAttenHandle(int lHandle, float range, float atten0, float atten1, float atten2)
    {
        return NativeMethods.Native_1159(lHandle, range, atten0, atten1, atten2);
    }

    public static int SetLightAngleHandle(int lHandle, float outAngle, float inAngle)
    {
        return NativeMethods.Native_1160(lHandle, outAngle, inAngle);
    }

    public static int SetLightUseShadowMapHandle(int lHandle, int smSlotIndex, int useFlag)
    {
        return NativeMethods.Native_1161(lHandle, smSlotIndex, useFlag);
    }

    public static int GetLightTypeHandle(int lHandle)
    {
        return NativeMethods.Native_1162(lHandle);
    }

    public static int GetLightEnableHandle(int lHandle)
    {
        return NativeMethods.Native_1163(lHandle);
    }

    public static COLOR_F GetLightDifColorHandle(int lHandle)
    {
        return NativeMethods.Native_1164(lHandle);
    }

    public static COLOR_F GetLightSpcColorHandle(int lHandle)
    {
        return NativeMethods.Native_1165(lHandle);
    }

    public static COLOR_F GetLightAmbColorHandle(int lHandle)
    {
        return NativeMethods.Native_1166(lHandle);
    }

    public static VECTOR GetLightDirectionHandle(int lHandle)
    {
        return NativeMethods.Native_1167(lHandle);
    }

    public static VECTOR GetLightPositionHandle(int lHandle)
    {
        return NativeMethods.Native_1168(lHandle);
    }

    public static int GetLightRangeAttenHandle(int lHandle, nint range, nint atten0, nint atten1, nint atten2)
    {
        return NativeMethods.Native_1169(lHandle, range, atten0, atten1, atten2);
    }

    public static int GetLightAngleHandle(int lHandle, nint outAngle, nint inAngle)
    {
        return NativeMethods.Native_1170(lHandle, outAngle, inAngle);
    }

    public static int GetEnableLightHandleNum()
    {
        return NativeMethods.Native_1171();
    }

    public static int GetEnableLightHandle(int index)
    {
        return NativeMethods.Native_1172(index);
    }

    public static int GetTexFormatIndex(nint format)
    {
        return NativeMethods.Native_1173(format);
    }

    public static int CreateMaskScreen()
    {
        return NativeMethods.Native_1174();
    }

    public static int DeleteMaskScreen()
    {
        return NativeMethods.Native_1175();
    }

    public static int DrawMaskToDirectData(int x, int y, int width, int height, nint maskData, int transMode)
    {
        return NativeMethods.Native_1176(x, y, width, height, maskData, transMode);
    }

    public static int DrawFillMaskToDirectData(int x1, int y1, int x2, int y2, int width, int height, nint maskData)
    {
        return NativeMethods.Native_1177(x1, y1, x2, y2, width, height, maskData);
    }

    public static int SetUseMaskScreenFlag(int validFlag)
    {
        return NativeMethods.Native_1178(validFlag);
    }

    public static int GetUseMaskScreenFlag()
    {
        return NativeMethods.Native_1179();
    }

    public static int FillMaskScreen(int flag)
    {
        return NativeMethods.Native_1180(flag);
    }

    public static int SetMaskScreenGraph(int graphHandle)
    {
        return NativeMethods.Native_1181(graphHandle);
    }

    public static int SetMaskScreenGraphUseChannel(int useChannel)
    {
        return NativeMethods.Native_1182(useChannel);
    }

    public static int InitMask()
    {
        return NativeMethods.Native_1183();
    }

    public static int MakeMask(int width, int height)
    {
        return NativeMethods.Native_1184(width, height);
    }

    public static int GetMaskSize(nint widthBuf, nint heightBuf, int maskHandle)
    {
        return NativeMethods.Native_1185(widthBuf, heightBuf, maskHandle);
    }

    public static int GetMaskBaseImageInfo(nint baseImage, int maskHandle)
    {
        return NativeMethods.Native_1186(baseImage, maskHandle);
    }

    public static int SetDataToMask(int width, int height, nint maskData, int maskHandle)
    {
        return NativeMethods.Native_1187(width, height, maskData, maskHandle);
    }

    public static int DeleteMask(int maskHandle)
    {
        return NativeMethods.Native_1188(maskHandle);
    }

    public static int GraphImageBltToMask(nint baseImage, int imageX, int imageY, int maskHandle)
    {
        return NativeMethods.Native_1189(baseImage, imageX, imageY, maskHandle);
    }

    public static int LoadMask([MarshalAs(UnmanagedType.LPWStr)] string? fileName)
    {
        return NativeMethods.Native_1190(fileName);
    }

    public static int LoadMaskWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength)
    {
        return NativeMethods.Native_1191(fileName, fileNameLength);
    }

    public static int LoadDivMask([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int allNum, int xNum, int yNum, int xSize, int ySize, nint handleArray)
    {
        return NativeMethods.Native_1192(fileName, allNum, xNum, yNum, xSize, ySize, handleArray);
    }

    public static int LoadDivMaskWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int allNum, int xNum, int yNum, int xSize, int ySize, nint handleArray)
    {
        return NativeMethods.Native_1193(fileName, fileNameLength, allNum, xNum, yNum, xSize, ySize, handleArray);
    }

    public static int CreateMaskFromMem(nint fileImage, int fileImageSize)
    {
        return NativeMethods.Native_1194(fileImage, fileImageSize);
    }

    public static int CreateDivMaskFromMem(nint fileImage, int fileImageSize, int allNum, int xNum, int yNum, int xSize, int ySize, nint handleArray)
    {
        return NativeMethods.Native_1195(fileImage, fileImageSize, allNum, xNum, yNum, xSize, ySize, handleArray);
    }

    public static int DrawMask(int x, int y, int maskHandle, int transMode)
    {
        return NativeMethods.Native_1196(x, y, maskHandle, transMode);
    }

    public static int DrawFormatStringMask(int x, int y, int flag, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1197(x, y, flag, formatString);
    }

    public static int DrawFormatStringMaskToHandle(int x, int y, int flag, int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1198(x, y, flag, fontHandle, formatString);
    }

    public static int DrawStringMask(int x, int y, int flag, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue)
    {
        return NativeMethods.Native_1199(x, y, flag, stringValue);
    }

    public static int DrawNStringMask(int x, int y, int flag, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength)
    {
        return NativeMethods.Native_1200(x, y, flag, stringValue, stringLength);
    }

    public static int DrawStringMaskToHandle(int x, int y, int flag, int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue)
    {
        return NativeMethods.Native_1201(x, y, flag, fontHandle, stringValue);
    }

    public static int DrawNStringMaskToHandle(int x, int y, int flag, int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength)
    {
        return NativeMethods.Native_1202(x, y, flag, fontHandle, stringValue, stringLength);
    }

    public static int DrawFillMask(int x1, int y1, int x2, int y2, int maskHandle)
    {
        return NativeMethods.Native_1203(x1, y1, x2, y2, maskHandle);
    }

    public static int SetMaskReverseEffectFlag(int reverseFlag)
    {
        return NativeMethods.Native_1204(reverseFlag);
    }

    public static int GetMaskScreenData(int x1, int y1, int x2, int y2, int maskHandle)
    {
        return NativeMethods.Native_1205(x1, y1, x2, y2, maskHandle);
    }

    public static int GetMaskUseFlag()
    {
        return NativeMethods.Native_1206();
    }

    public static int EnumFontName(nint nameBuffer, int nameBufferNum, int japanOnlyFlag = TRUE)
    {
        return NativeMethods.Native_1207(nameBuffer, nameBufferNum, japanOnlyFlag);
    }

    public static int EnumFontNameEx(nint nameBuffer, int nameBufferNum, int charSet = -1)
    {
        return NativeMethods.Native_1208(nameBuffer, nameBufferNum, charSet);
    }

    public static int EnumFontNameEx2(nint nameBuffer, int nameBufferNum, [MarshalAs(UnmanagedType.LPWStr)] string? enumFontName, int charSet = -1)
    {
        return NativeMethods.Native_1209(nameBuffer, nameBufferNum, enumFontName, charSet);
    }

    public static int EnumFontNameEx2WithStrLen(nint nameBuffer, int nameBufferNum, [MarshalAs(UnmanagedType.LPWStr)] string? enumFontName, nuint enumFontNameLength, int charSet = -1)
    {
        return NativeMethods.Native_1210(nameBuffer, nameBufferNum, enumFontName, enumFontNameLength, charSet);
    }

    public static int CheckFontName([MarshalAs(UnmanagedType.LPWStr)] string? fontName, int charSet = -1)
    {
        return NativeMethods.Native_1211(fontName, charSet);
    }

    public static int CheckFontNameWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fontName, nuint fontNameLength, int charSet = -1)
    {
        return NativeMethods.Native_1212(fontName, fontNameLength, charSet);
    }

    public static int InitFontToHandle()
    {
        return NativeMethods.Native_1213();
    }

    public static int CreateFontToHandle([MarshalAs(UnmanagedType.LPWStr)] string? fontName, int size, int thick, int fontType = -1, int charSet = -1, int edgeSize = -1, int italic = FALSE, int handle = -1)
    {
        return NativeMethods.Native_1214(fontName, size, thick, fontType, charSet, edgeSize, italic, handle);
    }

    public static int CreateFontToHandleWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fontName, nuint fontNameLength, int size, int thick, int fontType = -1, int charSet = -1, int edgeSize = -1, int italic = FALSE, int handle = -1)
    {
        return NativeMethods.Native_1215(fontName, fontNameLength, size, thick, fontType, charSet, edgeSize, italic, handle);
    }

    public static int LoadFontDataToHandle([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int edgeSize = 0)
    {
        return NativeMethods.Native_1216(fileName, edgeSize);
    }

    public static int LoadFontDataToHandleWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int edgeSize = 0)
    {
        return NativeMethods.Native_1217(fileName, fileNameLength, edgeSize);
    }

    public static int LoadFontDataFromMemToHandle(nint fontDataImage, int fontDataImageSize, int edgeSize = 0)
    {
        return NativeMethods.Native_1218(fontDataImage, fontDataImageSize, edgeSize);
    }

    public static int SetFontSpaceToHandle(int pixel, int fontHandle)
    {
        return NativeMethods.Native_1219(pixel, fontHandle);
    }

    public static int SetFontLineSpaceToHandle(int pixel, int fontHandle)
    {
        return NativeMethods.Native_1220(pixel, fontHandle);
    }

    public static int SetFontCharCodeFormatToHandle(int charCodeFormat, int fontHandle)
    {
        return NativeMethods.Native_1221(charCodeFormat, fontHandle);
    }

    public static int DeleteFontToHandle(int fontHandle)
    {
        return NativeMethods.Native_1222(fontHandle);
    }

    public static int SetFontLostFlag(int fontHandle, nint lostFlag)
    {
        return NativeMethods.Native_1223(fontHandle, lostFlag);
    }

    public static int AddFontImageToHandle(int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? charValue, int grHandle, int drawX, int drawY, int addX)
    {
        return NativeMethods.Native_1224(fontHandle, charValue, grHandle, drawX, drawY, addX);
    }

    public static int AddFontImageToHandleWithStrLen(int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? charValue, nuint charLength, int grHandle, int drawX, int drawY, int addX)
    {
        return NativeMethods.Native_1225(fontHandle, charValue, charLength, grHandle, drawX, drawY, addX);
    }

    public static int SubFontImageToHandle(int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? charValue)
    {
        return NativeMethods.Native_1226(fontHandle, charValue);
    }

    public static int SubFontImageToHandleWithStrLen(int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? charValue, nuint charLength)
    {
        return NativeMethods.Native_1227(fontHandle, charValue, charLength);
    }

    public static int AddSubstitutionFontToHandle(int fontHandle, int substitutionFontHandle, int drawX, int drawY)
    {
        return NativeMethods.Native_1228(fontHandle, substitutionFontHandle, drawX, drawY);
    }

    public static int SubSubstitutionFontToHandle(int fontHandle, int substitutionFontHandle)
    {
        return NativeMethods.Native_1229(fontHandle, substitutionFontHandle);
    }

    public static int ChangeFont([MarshalAs(UnmanagedType.LPWStr)] string? fontName, int charSet = -1)
    {
        return NativeMethods.Native_1230(fontName, charSet);
    }

    public static int ChangeFontWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fontName, nuint fontNameLength, int charSet = -1)
    {
        return NativeMethods.Native_1231(fontName, fontNameLength, charSet);
    }

    public static int ChangeFontFromHandle(int fontHandle)
    {
        return NativeMethods.Native_1232(fontHandle);
    }

    public static int ChangeFontType(int fontType)
    {
        return NativeMethods.Native_1233(fontType);
    }

    public static string? GetFontName()
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_1234());
    }

    public static int SetFontSize(int fontSize)
    {
        return NativeMethods.Native_1235(fontSize);
    }

    public static int GetFontSize()
    {
        return NativeMethods.Native_1236();
    }

    public static int GetFontEdgeSize()
    {
        return NativeMethods.Native_1237();
    }

    public static int SetFontThickness(int thickPal)
    {
        return NativeMethods.Native_1238(thickPal);
    }

    public static int SetFontSpace(int pixel)
    {
        return NativeMethods.Native_1239(pixel);
    }

    public static int GetFontSpace()
    {
        return NativeMethods.Native_1240();
    }

    public static int SetFontLineSpace(int pixel)
    {
        return NativeMethods.Native_1241(pixel);
    }

    public static int GetFontLineSpace()
    {
        return NativeMethods.Native_1242();
    }

    public static int SetFontCharCodeFormat(int charCodeFormat)
    {
        return NativeMethods.Native_1243(charCodeFormat);
    }

    public static int SetDefaultFontState([MarshalAs(UnmanagedType.LPWStr)] string? fontName, int size, int thick, int fontType = -1, int charSet = -1, int edgeSize = -1, int italic = FALSE)
    {
        return NativeMethods.Native_1244(fontName, size, thick, fontType, charSet, edgeSize, italic);
    }

    public static int SetDefaultFontStateWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fontName, nuint fontNameLength, int size, int thick, int fontType = -1, int charSet = -1, int edgeSize = -1, int italic = FALSE)
    {
        return NativeMethods.Native_1245(fontName, fontNameLength, size, thick, fontType, charSet, edgeSize, italic);
    }

    public static int GetDefaultFontHandle()
    {
        return NativeMethods.Native_1246();
    }

    public static int GetFontMaxCacheCharNum()
    {
        return NativeMethods.Native_1247();
    }

    public static int GetFontMaxWidth()
    {
        return NativeMethods.Native_1248();
    }

    public static int GetFontAscent()
    {
        return NativeMethods.Native_1249();
    }

    public static int GetDrawStringWidth([MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int strLen, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1250(stringValue, strLen, verticalFlag);
    }

    public static int GetDrawNStringWidth([MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1251(stringValue, stringLength, verticalFlag);
    }

    public static int GetDrawFormatStringWidth([MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1252(formatString);
    }

    public static int GetDrawExtendStringWidth(double exRateX, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int strLen, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1253(exRateX, stringValue, strLen, verticalFlag);
    }

    public static int GetDrawExtendNStringWidth(double exRateX, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1254(exRateX, stringValue, stringLength, verticalFlag);
    }

    public static int GetDrawExtendFormatStringWidth(double exRateX, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1255(exRateX, formatString);
    }

    public static int GetDrawStringSize(nint sizeX, nint sizeY, nint lineCount, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int strLen, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1256(sizeX, sizeY, lineCount, stringValue, strLen, verticalFlag);
    }

    public static int GetDrawNStringSize(nint sizeX, nint sizeY, nint lineCount, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1257(sizeX, sizeY, lineCount, stringValue, stringLength, verticalFlag);
    }

    public static int GetDrawFormatStringSize(nint sizeX, nint sizeY, nint lineCount, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1258(sizeX, sizeY, lineCount, formatString);
    }

    public static int GetDrawExtendStringSize(nint sizeX, nint sizeY, nint lineCount, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int strLen, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1259(sizeX, sizeY, lineCount, exRateX, exRateY, stringValue, strLen, verticalFlag);
    }

    public static int GetDrawExtendNStringSize(nint sizeX, nint sizeY, nint lineCount, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1260(sizeX, sizeY, lineCount, exRateX, exRateY, stringValue, stringLength, verticalFlag);
    }

    public static int GetDrawExtendFormatStringSize(nint sizeX, nint sizeY, nint lineCount, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1261(sizeX, sizeY, lineCount, exRateX, exRateY, formatString);
    }

    public static int GetDrawStringCharInfo(nint infoBuffer, nuint infoBufferSize, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int strLen, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1262(infoBuffer, infoBufferSize, stringValue, strLen, verticalFlag);
    }

    public static int GetDrawNStringCharInfo(nint infoBuffer, nuint infoBufferSize, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1263(infoBuffer, infoBufferSize, stringValue, stringLength, verticalFlag);
    }

    public static int GetDrawFormatStringCharInfo(nint infoBuffer, nuint infoBufferSize, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1264(infoBuffer, infoBufferSize, formatString);
    }

    public static int GetDrawExtendStringCharInfo(nint infoBuffer, nuint infoBufferSize, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int strLen, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1265(infoBuffer, infoBufferSize, exRateX, exRateY, stringValue, strLen, verticalFlag);
    }

    public static int GetDrawExtendNStringCharInfo(nint infoBuffer, nuint infoBufferSize, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1266(infoBuffer, infoBufferSize, exRateX, exRateY, stringValue, stringLength, verticalFlag);
    }

    public static int GetDrawExtendFormatStringCharInfo(nint infoBuffer, nuint infoBufferSize, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1267(infoBuffer, infoBufferSize, exRateX, exRateY, formatString);
    }

    public static int GetDrawStringKerningPairInfo([MarshalAs(UnmanagedType.LPWStr)] string? pairChar, nint kernAmount)
    {
        return NativeMethods.Native_1268(pairChar, kernAmount);
    }

    public static int GetDrawStringKerningPairInfoWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? pairChar, nuint pairCharLength, nint kernAmount)
    {
        return NativeMethods.Native_1269(pairChar, pairCharLength, kernAmount);
    }

    public static string? GetFontNameToHandle(int fontHandle)
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_1270(fontHandle));
    }

    public static int GetFontMaxCacheCharNumToHandle(int fontHandle)
    {
        return NativeMethods.Native_1271(fontHandle);
    }

    public static int GetFontMaxWidthToHandle(int fontHandle)
    {
        return NativeMethods.Native_1272(fontHandle);
    }

    public static int GetFontAscentToHandle(int fontHandle)
    {
        return NativeMethods.Native_1273(fontHandle);
    }

    public static int GetFontSizeToHandle(int fontHandle)
    {
        return NativeMethods.Native_1274(fontHandle);
    }

    public static int GetFontEdgeSizeToHandle(int fontHandle)
    {
        return NativeMethods.Native_1275(fontHandle);
    }

    public static int GetFontSpaceToHandle(int fontHandle)
    {
        return NativeMethods.Native_1276(fontHandle);
    }

    public static int GetFontLineSpaceToHandle(int fontHandle)
    {
        return NativeMethods.Native_1277(fontHandle);
    }

    public static int GetFontCharInfo(int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? charValue, nint drawX, nint drawY, nint nextCharX, nint sizeX, nint sizeY)
    {
        return NativeMethods.Native_1278(fontHandle, charValue, drawX, drawY, nextCharX, sizeX, sizeY);
    }

    public static int GetFontCharInfoWithStrLen(int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? charValue, nuint charLength, nint drawX, nint drawY, nint nextCharX, nint sizeX, nint sizeY)
    {
        return NativeMethods.Native_1279(fontHandle, charValue, charLength, drawX, drawY, nextCharX, sizeX, sizeY);
    }

    public static int GetDrawStringWidthToHandle([MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int strLen, int fontHandle, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1280(stringValue, strLen, fontHandle, verticalFlag);
    }

    public static int GetDrawNStringWidthToHandle([MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, int fontHandle, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1281(stringValue, stringLength, fontHandle, verticalFlag);
    }

    public static int GetDrawFormatStringWidthToHandle(int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1282(fontHandle, formatString);
    }

    public static int GetDrawExtendStringWidthToHandle(double exRateX, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int strLen, int fontHandle, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1283(exRateX, stringValue, strLen, fontHandle, verticalFlag);
    }

    public static int GetDrawExtendNStringWidthToHandle(double exRateX, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, int fontHandle, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1284(exRateX, stringValue, stringLength, fontHandle, verticalFlag);
    }

    public static int GetDrawExtendFormatStringWidthToHandle(double exRateX, int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1285(exRateX, fontHandle, formatString);
    }

    public static int GetDrawStringSizeToHandle(nint sizeX, nint sizeY, nint lineCount, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int strLen, int fontHandle, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1286(sizeX, sizeY, lineCount, stringValue, strLen, fontHandle, verticalFlag);
    }

    public static int GetDrawNStringSizeToHandle(nint sizeX, nint sizeY, nint lineCount, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, int fontHandle, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1287(sizeX, sizeY, lineCount, stringValue, stringLength, fontHandle, verticalFlag);
    }

    public static int GetDrawFormatStringSizeToHandle(nint sizeX, nint sizeY, nint lineCount, int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1288(sizeX, sizeY, lineCount, fontHandle, formatString);
    }

    public static int GetDrawExtendStringSizeToHandle(nint sizeX, nint sizeY, nint lineCount, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int strLen, int fontHandle, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1289(sizeX, sizeY, lineCount, exRateX, exRateY, stringValue, strLen, fontHandle, verticalFlag);
    }

    public static int GetDrawExtendNStringSizeToHandle(nint sizeX, nint sizeY, nint lineCount, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, int fontHandle, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1290(sizeX, sizeY, lineCount, exRateX, exRateY, stringValue, stringLength, fontHandle, verticalFlag);
    }

    public static int GetDrawExtendFormatStringSizeToHandle(nint sizeX, nint sizeY, nint lineCount, double exRateX, double exRateY, int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1291(sizeX, sizeY, lineCount, exRateX, exRateY, fontHandle, formatString);
    }

    public static int GetDrawStringCharInfoToHandle(nint infoBuffer, nuint infoBufferSize, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int strLen, int fontHandle, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1292(infoBuffer, infoBufferSize, stringValue, strLen, fontHandle, verticalFlag);
    }

    public static int GetDrawNStringCharInfoToHandle(nint infoBuffer, nuint infoBufferSize, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, int fontHandle, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1293(infoBuffer, infoBufferSize, stringValue, stringLength, fontHandle, verticalFlag);
    }

    public static int GetDrawFormatStringCharInfoToHandle(nint infoBuffer, nuint infoBufferSize, int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1294(infoBuffer, infoBufferSize, fontHandle, formatString);
    }

    public static int GetDrawExtendStringCharInfoToHandle(nint infoBuffer, nuint infoBufferSize, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int strLen, int fontHandle, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1295(infoBuffer, infoBufferSize, exRateX, exRateY, stringValue, strLen, fontHandle, verticalFlag);
    }

    public static int GetDrawExtendNStringCharInfoToHandle(nint infoBuffer, nuint infoBufferSize, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, int fontHandle, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1296(infoBuffer, infoBufferSize, exRateX, exRateY, stringValue, stringLength, fontHandle, verticalFlag);
    }

    public static int GetDrawExtendFormatStringCharInfoToHandle(nint infoBuffer, nuint infoBufferSize, double exRateX, double exRateY, int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1297(infoBuffer, infoBufferSize, exRateX, exRateY, fontHandle, formatString);
    }

    public static int GetDrawStringKerningPairInfoToHandle([MarshalAs(UnmanagedType.LPWStr)] string? pairChar, nint kernAmount, int fontHandle)
    {
        return NativeMethods.Native_1298(pairChar, kernAmount, fontHandle);
    }

    public static int GetDrawStringKerningPairInfoToHandleWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? pairChar, nuint pairCharLength, nint kernAmount, int fontHandle)
    {
        return NativeMethods.Native_1299(pairChar, pairCharLength, kernAmount, fontHandle);
    }

    public static int GetFontStateToHandle(nint fontName, nint size, nint thick, int fontHandle, nint fontType = 0, nint charSet = 0, nint edgeSize = 0, nint italic = 0)
    {
        return NativeMethods.Native_1300(fontName, size, thick, fontHandle, fontType, charSet, edgeSize, italic);
    }

    public static int CheckFontCacheToTextureFlag(int fontHandle)
    {
        return NativeMethods.Native_1301(fontHandle);
    }

    public static int CheckFontChacheToTextureFlag(int fontHandle)
    {
        return NativeMethods.Native_1302(fontHandle);
    }

    public static int CheckFontHandleValid(int fontHandle)
    {
        return NativeMethods.Native_1303(fontHandle);
    }

    public static int ClearFontCacheToHandle(int fontHandle)
    {
        return NativeMethods.Native_1304(fontHandle);
    }

    public static int SetFontCacheToTextureFlag(int flag)
    {
        return NativeMethods.Native_1305(flag);
    }

    public static int GetFontCacheToTextureFlag()
    {
        return NativeMethods.Native_1306();
    }

    public static int SetFontChacheToTextureFlag(int flag)
    {
        return NativeMethods.Native_1307(flag);
    }

    public static int GetFontChacheToTextureFlag()
    {
        return NativeMethods.Native_1308();
    }

    public static int SetFontCacheTextureColorBitDepth(int colorBitDepth)
    {
        return NativeMethods.Native_1309(colorBitDepth);
    }

    public static int GetFontCacheTextureColorBitDepth()
    {
        return NativeMethods.Native_1310();
    }

    public static int SetFontCacheCharNum(int charNum)
    {
        return NativeMethods.Native_1311(charNum);
    }

    public static int GetFontCacheCharNum()
    {
        return NativeMethods.Native_1312();
    }

    public static int SetFontCacheUsePremulAlphaFlag(int flag)
    {
        return NativeMethods.Native_1313(flag);
    }

    public static int GetFontCacheUsePremulAlphaFlag()
    {
        return NativeMethods.Native_1314();
    }

    public static int SetFontUseAdjustSizeFlag(int flag)
    {
        return NativeMethods.Native_1315(flag);
    }

    public static int GetFontUseAdjustSizeFlag()
    {
        return NativeMethods.Native_1316();
    }

    public static int SetFontOnlyDrawType(int onlyType)
    {
        return NativeMethods.Native_1317(onlyType);
    }

    public static int GetFontOnlyDrawType()
    {
        return NativeMethods.Native_1318();
    }

    public static int SetFontIgnoreLFFlag(int flag)
    {
        return NativeMethods.Native_1319(flag);
    }

    public static int GetFontIgnoreLFFlag()
    {
        return NativeMethods.Native_1320();
    }

    public static int FontCacheStringDrawToHandle(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? strData, uint color, uint edgeColor, nint destImage, nint clipRect, int fontHandle, int verticalFlag = FALSE, nint drawSizeP = 0)
    {
        return NativeMethods.Native_1321(x, y, strData, color, edgeColor, destImage, clipRect, fontHandle, verticalFlag, drawSizeP);
    }

    public static int FontCacheStringDrawToHandleWithStrLen(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? strData, nuint strDataLength, uint color, uint edgeColor, nint destImage, nint clipRect, int fontHandle, int verticalFlag = FALSE, nint drawSizeP = 0)
    {
        return NativeMethods.Native_1322(x, y, strData, strDataLength, color, edgeColor, destImage, clipRect, fontHandle, verticalFlag, drawSizeP);
    }

    public static int FontBaseImageBlt(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? strData, nint destImage, nint destEdgeImage, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1323(x, y, strData, destImage, destEdgeImage, verticalFlag);
    }

    public static int FontBaseImageBltWithStrLen(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? strData, nuint strDataLength, nint destImage, nint destEdgeImage, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1324(x, y, strData, strDataLength, destImage, destEdgeImage, verticalFlag);
    }

    public static int FontBaseImageBltToHandle(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? strData, nint destImage, nint destEdgeImage, int fontHandle, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1325(x, y, strData, destImage, destEdgeImage, fontHandle, verticalFlag);
    }

    public static int FontBaseImageBltToHandleWithStrLen(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? strData, nuint strDataLength, nint destImage, nint destEdgeImage, int fontHandle, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1326(x, y, strData, strDataLength, destImage, destEdgeImage, fontHandle, verticalFlag);
    }

    public static int MultiByteCharCheck(nint buf, int charSet)
    {
        return NativeMethods.Native_1327(buf, charSet);
    }

    public static int DrawString(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, uint color, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1328(x, y, stringValue, color, edgeColor);
    }

    public static int DrawNString(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, uint color, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1329(x, y, stringValue, stringLength, color, edgeColor);
    }

    public static int DrawVString(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, uint color, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1330(x, y, stringValue, color, edgeColor);
    }

    public static int DrawNVString(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, uint color, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1331(x, y, stringValue, stringLength, color, edgeColor);
    }

    public static int DrawFormatString(int x, int y, uint color, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1332(x, y, color, formatString);
    }

    public static int DrawFormatVString(int x, int y, uint color, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1333(x, y, color, formatString);
    }

    public static int DrawFormatString2(int x, int y, uint color, uint edgeColor, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1334(x, y, color, edgeColor, formatString);
    }

    public static int DrawFormatVString2(int x, int y, uint color, uint edgeColor, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1335(x, y, color, edgeColor, formatString);
    }

    public static int DrawExtendString(int x, int y, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, uint color, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1336(x, y, exRateX, exRateY, stringValue, color, edgeColor);
    }

    public static int DrawExtendNString(int x, int y, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, uint color, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1337(x, y, exRateX, exRateY, stringValue, stringLength, color, edgeColor);
    }

    public static int DrawExtendVString(int x, int y, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, uint color, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1338(x, y, exRateX, exRateY, stringValue, color, edgeColor);
    }

    public static int DrawExtendNVString(int x, int y, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, uint color, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1339(x, y, exRateX, exRateY, stringValue, stringLength, color, edgeColor);
    }

    public static int DrawExtendFormatString(int x, int y, double exRateX, double exRateY, uint color, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1340(x, y, exRateX, exRateY, color, formatString);
    }

    public static int DrawExtendFormatVString(int x, int y, double exRateX, double exRateY, uint color, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1341(x, y, exRateX, exRateY, color, formatString);
    }

    public static int DrawExtendFormatString2(int x, int y, double exRateX, double exRateY, uint color, uint edgeColor, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1342(x, y, exRateX, exRateY, color, edgeColor, formatString);
    }

    public static int DrawExtendFormatVString2(int x, int y, double exRateX, double exRateY, uint color, uint edgeColor, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1343(x, y, exRateX, exRateY, color, edgeColor, formatString);
    }

    public static int DrawRotaString(int x, int y, double exRateX, double exRateY, double rotCenterX, double rotCenterY, double rotAngle, uint color, uint edgeColor = 0u, int verticalFlag = FALSE, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue = null)
    {
        return NativeMethods.Native_1344(x, y, exRateX, exRateY, rotCenterX, rotCenterY, rotAngle, color, edgeColor, verticalFlag, stringValue);
    }

    public static int DrawRotaNString(int x, int y, double exRateX, double exRateY, double rotCenterX, double rotCenterY, double rotAngle, uint color, uint edgeColor = 0u, int verticalFlag = FALSE, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue = null, nuint stringLength = 0u)
    {
        return NativeMethods.Native_1345(x, y, exRateX, exRateY, rotCenterX, rotCenterY, rotAngle, color, edgeColor, verticalFlag, stringValue, stringLength);
    }

    public static int DrawRotaFormatString(int x, int y, double exRateX, double exRateY, double rotCenterX, double rotCenterY, double rotAngle, uint color, uint edgeColor = 0u, int verticalFlag = FALSE, [MarshalAs(UnmanagedType.LPWStr)] string? formatString = null)
    {
        return NativeMethods.Native_1346(x, y, exRateX, exRateY, rotCenterX, rotCenterY, rotAngle, color, edgeColor, verticalFlag, formatString);
    }

    public static int DrawModiString(int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4, uint color, uint edgeColor = 0u, int verticalFlag = FALSE, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue = null)
    {
        return NativeMethods.Native_1347(x1, y1, x2, y2, x3, y3, x4, y4, color, edgeColor, verticalFlag, stringValue);
    }

    public static int DrawModiNString(int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4, uint color, uint edgeColor = 0u, int verticalFlag = FALSE, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue = null, nuint stringLength = 0u)
    {
        return NativeMethods.Native_1348(x1, y1, x2, y2, x3, y3, x4, y4, color, edgeColor, verticalFlag, stringValue, stringLength);
    }

    public static int DrawModiFormatString(int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4, uint color, uint edgeColor = 0u, int verticalFlag = FALSE, [MarshalAs(UnmanagedType.LPWStr)] string? formatString = null)
    {
        return NativeMethods.Native_1349(x1, y1, x2, y2, x3, y3, x4, y4, color, edgeColor, verticalFlag, formatString);
    }

    public static int DrawStringF(float x, float y, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, uint color, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1350(x, y, stringValue, color, edgeColor);
    }

    public static int DrawNStringF(float x, float y, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, uint color, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1351(x, y, stringValue, stringLength, color, edgeColor);
    }

    public static int DrawVStringF(float x, float y, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, uint color, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1352(x, y, stringValue, color, edgeColor);
    }

    public static int DrawNVStringF(float x, float y, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, uint color, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1353(x, y, stringValue, stringLength, color, edgeColor);
    }

    public static int DrawFormatStringF(float x, float y, uint color, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1354(x, y, color, formatString);
    }

    public static int DrawFormatVStringF(float x, float y, uint color, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1355(x, y, color, formatString);
    }

    public static int DrawFormatString2F(float x, float y, uint color, uint edgeColor, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1356(x, y, color, edgeColor, formatString);
    }

    public static int DrawFormatVString2F(float x, float y, uint color, uint edgeColor, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1357(x, y, color, edgeColor, formatString);
    }

    public static int DrawExtendStringF(float x, float y, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, uint color, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1358(x, y, exRateX, exRateY, stringValue, color, edgeColor);
    }

    public static int DrawExtendNStringF(float x, float y, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, uint color, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1359(x, y, exRateX, exRateY, stringValue, stringLength, color, edgeColor);
    }

    public static int DrawExtendVStringF(float x, float y, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, uint color, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1360(x, y, exRateX, exRateY, stringValue, color, edgeColor);
    }

    public static int DrawExtendNVStringF(float x, float y, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, uint color, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1361(x, y, exRateX, exRateY, stringValue, stringLength, color, edgeColor);
    }

    public static int DrawExtendFormatStringF(float x, float y, double exRateX, double exRateY, uint color, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1362(x, y, exRateX, exRateY, color, formatString);
    }

    public static int DrawExtendFormatVStringF(float x, float y, double exRateX, double exRateY, uint color, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1363(x, y, exRateX, exRateY, color, formatString);
    }

    public static int DrawExtendFormatString2F(float x, float y, double exRateX, double exRateY, uint color, uint edgeColor, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1364(x, y, exRateX, exRateY, color, edgeColor, formatString);
    }

    public static int DrawExtendFormatVString2F(float x, float y, double exRateX, double exRateY, uint color, uint edgeColor, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1365(x, y, exRateX, exRateY, color, edgeColor, formatString);
    }

    public static int DrawRotaStringF(float x, float y, double exRateX, double exRateY, double rotCenterX, double rotCenterY, double rotAngle, uint color, uint edgeColor = 0u, int verticalFlag = FALSE, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue = null)
    {
        return NativeMethods.Native_1366(x, y, exRateX, exRateY, rotCenterX, rotCenterY, rotAngle, color, edgeColor, verticalFlag, stringValue);
    }

    public static int DrawRotaNStringF(float x, float y, double exRateX, double exRateY, double rotCenterX, double rotCenterY, double rotAngle, uint color, uint edgeColor = 0u, int verticalFlag = FALSE, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue = null, nuint stringLength = 0u)
    {
        return NativeMethods.Native_1367(x, y, exRateX, exRateY, rotCenterX, rotCenterY, rotAngle, color, edgeColor, verticalFlag, stringValue, stringLength);
    }

    public static int DrawRotaFormatStringF(float x, float y, double exRateX, double exRateY, double rotCenterX, double rotCenterY, double rotAngle, uint color, uint edgeColor = 0u, int verticalFlag = FALSE, [MarshalAs(UnmanagedType.LPWStr)] string? formatString = null)
    {
        return NativeMethods.Native_1368(x, y, exRateX, exRateY, rotCenterX, rotCenterY, rotAngle, color, edgeColor, verticalFlag, formatString);
    }

    public static int DrawModiStringF(float x1, float y1, float x2, float y2, float x3, float y3, float x4, float y4, uint color, uint edgeColor = 0u, int verticalFlag = FALSE, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue = null)
    {
        return NativeMethods.Native_1369(x1, y1, x2, y2, x3, y3, x4, y4, color, edgeColor, verticalFlag, stringValue);
    }

    public static int DrawModiNStringF(float x1, float y1, float x2, float y2, float x3, float y3, float x4, float y4, uint color, uint edgeColor = 0u, int verticalFlag = FALSE, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue = null, nuint stringLength = 0u)
    {
        return NativeMethods.Native_1370(x1, y1, x2, y2, x3, y3, x4, y4, color, edgeColor, verticalFlag, stringValue, stringLength);
    }

    public static int DrawModiFormatStringF(float x1, float y1, float x2, float y2, float x3, float y3, float x4, float y4, uint color, uint edgeColor = 0u, int verticalFlag = FALSE, [MarshalAs(UnmanagedType.LPWStr)] string? formatString = null)
    {
        return NativeMethods.Native_1371(x1, y1, x2, y2, x3, y3, x4, y4, color, edgeColor, verticalFlag, formatString);
    }

    public static int DrawNumberToI(int x, int y, int num, int risesNum, uint color, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1372(x, y, num, risesNum, color, edgeColor);
    }

    public static int DrawNumberToF(int x, int y, double num, int length, uint color, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1373(x, y, num, length, color, edgeColor);
    }

    public static int DrawNumberPlusToI(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? noteString, int num, int risesNum, uint color, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1374(x, y, noteString, num, risesNum, color, edgeColor);
    }

    public static int DrawNumberPlusToF(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? noteString, double num, int length, uint color, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1375(x, y, noteString, num, length, color, edgeColor);
    }

    public static int DrawStringToZBuffer(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int writeZMode)
    {
        return NativeMethods.Native_1376(x, y, stringValue, writeZMode);
    }

    public static int DrawNStringToZBuffer(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, int writeZMode)
    {
        return NativeMethods.Native_1377(x, y, stringValue, stringLength, writeZMode);
    }

    public static int DrawVStringToZBuffer(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int writeZMode)
    {
        return NativeMethods.Native_1378(x, y, stringValue, writeZMode);
    }

    public static int DrawNVStringToZBuffer(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, int writeZMode)
    {
        return NativeMethods.Native_1379(x, y, stringValue, stringLength, writeZMode);
    }

    public static int DrawFormatStringToZBuffer(int x, int y, int writeZMode, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1380(x, y, writeZMode, formatString);
    }

    public static int DrawFormatVStringToZBuffer(int x, int y, int writeZMode, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1381(x, y, writeZMode, formatString);
    }

    public static int DrawExtendStringToZBuffer(int x, int y, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int writeZMode)
    {
        return NativeMethods.Native_1382(x, y, exRateX, exRateY, stringValue, writeZMode);
    }

    public static int DrawExtendNStringToZBuffer(int x, int y, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, int writeZMode)
    {
        return NativeMethods.Native_1383(x, y, exRateX, exRateY, stringValue, stringLength, writeZMode);
    }

    public static int DrawExtendVStringToZBuffer(int x, int y, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int writeZMode)
    {
        return NativeMethods.Native_1384(x, y, exRateX, exRateY, stringValue, writeZMode);
    }

    public static int DrawExtendNVStringToZBuffer(int x, int y, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, int writeZMode)
    {
        return NativeMethods.Native_1385(x, y, exRateX, exRateY, stringValue, stringLength, writeZMode);
    }

    public static int DrawExtendFormatStringToZBuffer(int x, int y, double exRateX, double exRateY, int writeZMode, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1386(x, y, exRateX, exRateY, writeZMode, formatString);
    }

    public static int DrawExtendFormatVStringToZBuffer(int x, int y, double exRateX, double exRateY, int writeZMode, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1387(x, y, exRateX, exRateY, writeZMode, formatString);
    }

    public static int DrawRotaStringToZBuffer(int x, int y, double exRateX, double exRateY, double rotCenterX, double rotCenterY, double rotAngle, int writeZMode, int verticalFlag, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue)
    {
        return NativeMethods.Native_1388(x, y, exRateX, exRateY, rotCenterX, rotCenterY, rotAngle, writeZMode, verticalFlag, stringValue);
    }

    public static int DrawRotaNStringToZBuffer(int x, int y, double exRateX, double exRateY, double rotCenterX, double rotCenterY, double rotAngle, int writeZMode, int verticalFlag, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength)
    {
        return NativeMethods.Native_1389(x, y, exRateX, exRateY, rotCenterX, rotCenterY, rotAngle, writeZMode, verticalFlag, stringValue, stringLength);
    }

    public static int DrawRotaFormatStringToZBuffer(int x, int y, double exRateX, double exRateY, double rotCenterX, double rotCenterY, double rotAngle, int writeZMode, int verticalFlag, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1390(x, y, exRateX, exRateY, rotCenterX, rotCenterY, rotAngle, writeZMode, verticalFlag, formatString);
    }

    public static int DrawModiStringToZBuffer(int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4, int writeZMode, int verticalFlag, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue)
    {
        return NativeMethods.Native_1391(x1, y1, x2, y2, x3, y3, x4, y4, writeZMode, verticalFlag, stringValue);
    }

    public static int DrawModiNStringToZBuffer(int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4, int writeZMode, int verticalFlag, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength)
    {
        return NativeMethods.Native_1392(x1, y1, x2, y2, x3, y3, x4, y4, writeZMode, verticalFlag, stringValue, stringLength);
    }

    public static int DrawModiFormatStringToZBuffer(int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4, int writeZMode, int verticalFlag, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1393(x1, y1, x2, y2, x3, y3, x4, y4, writeZMode, verticalFlag, formatString);
    }

    public static int DrawStringToHandle(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, uint color, int fontHandle, uint edgeColor = 0u, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1394(x, y, stringValue, color, fontHandle, edgeColor, verticalFlag);
    }

    public static int DrawNStringToHandle(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, uint color, int fontHandle, uint edgeColor = 0u, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1395(x, y, stringValue, stringLength, color, fontHandle, edgeColor, verticalFlag);
    }

    public static int DrawVStringToHandle(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, uint color, int fontHandle, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1396(x, y, stringValue, color, fontHandle, edgeColor);
    }

    public static int DrawNVStringToHandle(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, uint color, int fontHandle, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1397(x, y, stringValue, stringLength, color, fontHandle, edgeColor);
    }

    public static int DrawFormatStringToHandle(int x, int y, uint color, int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1398(x, y, color, fontHandle, formatString);
    }

    public static int DrawFormatVStringToHandle(int x, int y, uint color, int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1399(x, y, color, fontHandle, formatString);
    }

    public static int DrawFormatString2ToHandle(int x, int y, uint color, uint edgeColor, int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1400(x, y, color, edgeColor, fontHandle, formatString);
    }

    public static int DrawFormatVString2ToHandle(int x, int y, uint color, uint edgeColor, int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1401(x, y, color, edgeColor, fontHandle, formatString);
    }

    public static int DrawExtendStringToHandle(int x, int y, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, uint color, int fontHandle, uint edgeColor = 0u, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1402(x, y, exRateX, exRateY, stringValue, color, fontHandle, edgeColor, verticalFlag);
    }

    public static int DrawExtendNStringToHandle(int x, int y, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, uint color, int fontHandle, uint edgeColor = 0u, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1403(x, y, exRateX, exRateY, stringValue, stringLength, color, fontHandle, edgeColor, verticalFlag);
    }

    public static int DrawExtendVStringToHandle(int x, int y, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, uint color, int fontHandle, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1404(x, y, exRateX, exRateY, stringValue, color, fontHandle, edgeColor);
    }

    public static int DrawExtendNVStringToHandle(int x, int y, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, uint color, int fontHandle, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1405(x, y, exRateX, exRateY, stringValue, stringLength, color, fontHandle, edgeColor);
    }

    public static int DrawExtendFormatStringToHandle(int x, int y, double exRateX, double exRateY, uint color, int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1406(x, y, exRateX, exRateY, color, fontHandle, formatString);
    }

    public static int DrawExtendFormatVStringToHandle(int x, int y, double exRateX, double exRateY, uint color, int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1407(x, y, exRateX, exRateY, color, fontHandle, formatString);
    }

    public static int DrawExtendFormatString2ToHandle(int x, int y, double exRateX, double exRateY, uint color, uint edgeColor, int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1408(x, y, exRateX, exRateY, color, edgeColor, fontHandle, formatString);
    }

    public static int DrawExtendFormatVString2ToHandle(int x, int y, double exRateX, double exRateY, uint color, uint edgeColor, int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1409(x, y, exRateX, exRateY, color, edgeColor, fontHandle, formatString);
    }

    public static int DrawRotaStringToHandle(int x, int y, double exRateX, double exRateY, double rotCenterX, double rotCenterY, double rotAngle, uint color, int fontHandle, uint edgeColor, int verticalFlag, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue)
    {
        return NativeMethods.Native_1410(x, y, exRateX, exRateY, rotCenterX, rotCenterY, rotAngle, color, fontHandle, edgeColor, verticalFlag, stringValue);
    }

    public static int DrawRotaNStringToHandle(int x, int y, double exRateX, double exRateY, double rotCenterX, double rotCenterY, double rotAngle, uint color, int fontHandle, uint edgeColor, int verticalFlag, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength)
    {
        return NativeMethods.Native_1411(x, y, exRateX, exRateY, rotCenterX, rotCenterY, rotAngle, color, fontHandle, edgeColor, verticalFlag, stringValue, stringLength);
    }

    public static int DrawRotaFormatStringToHandle(int x, int y, double exRateX, double exRateY, double rotCenterX, double rotCenterY, double rotAngle, uint color, int fontHandle, uint edgeColor, int verticalFlag, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1412(x, y, exRateX, exRateY, rotCenterX, rotCenterY, rotAngle, color, fontHandle, edgeColor, verticalFlag, formatString);
    }

    public static int DrawModiStringToHandle(int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4, uint color, int fontHandle, uint edgeColor, int verticalFlag, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue)
    {
        return NativeMethods.Native_1413(x1, y1, x2, y2, x3, y3, x4, y4, color, fontHandle, edgeColor, verticalFlag, stringValue);
    }

    public static int DrawModiNStringToHandle(int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4, uint color, int fontHandle, uint edgeColor, int verticalFlag, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength)
    {
        return NativeMethods.Native_1414(x1, y1, x2, y2, x3, y3, x4, y4, color, fontHandle, edgeColor, verticalFlag, stringValue, stringLength);
    }

    public static int DrawModiFormatStringToHandle(int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4, uint color, int fontHandle, uint edgeColor, int verticalFlag, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1415(x1, y1, x2, y2, x3, y3, x4, y4, color, fontHandle, edgeColor, verticalFlag, formatString);
    }

    public static int DrawStringFToHandle(float x, float y, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, uint color, int fontHandle, uint edgeColor = 0u, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1416(x, y, stringValue, color, fontHandle, edgeColor, verticalFlag);
    }

    public static int DrawNStringFToHandle(float x, float y, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, uint color, int fontHandle, uint edgeColor = 0u, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1417(x, y, stringValue, stringLength, color, fontHandle, edgeColor, verticalFlag);
    }

    public static int DrawVStringFToHandle(float x, float y, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, uint color, int fontHandle, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1418(x, y, stringValue, color, fontHandle, edgeColor);
    }

    public static int DrawNVStringFToHandle(float x, float y, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, uint color, int fontHandle, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1419(x, y, stringValue, stringLength, color, fontHandle, edgeColor);
    }

    public static int DrawFormatStringFToHandle(float x, float y, uint color, int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1420(x, y, color, fontHandle, formatString);
    }

    public static int DrawFormatVStringFToHandle(float x, float y, uint color, int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1421(x, y, color, fontHandle, formatString);
    }

    public static int DrawFormatString2FToHandle(float x, float y, uint color, uint edgeColor, int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1422(x, y, color, edgeColor, fontHandle, formatString);
    }

    public static int DrawFormatVString2FToHandle(float x, float y, uint color, uint edgeColor, int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1423(x, y, color, edgeColor, fontHandle, formatString);
    }

    public static int DrawExtendStringFToHandle(float x, float y, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, uint color, int fontHandle, uint edgeColor = 0u, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1424(x, y, exRateX, exRateY, stringValue, color, fontHandle, edgeColor, verticalFlag);
    }

    public static int DrawExtendNStringFToHandle(float x, float y, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, uint color, int fontHandle, uint edgeColor = 0u, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1425(x, y, exRateX, exRateY, stringValue, stringLength, color, fontHandle, edgeColor, verticalFlag);
    }

    public static int DrawExtendVStringFToHandle(float x, float y, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, uint color, int fontHandle, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1426(x, y, exRateX, exRateY, stringValue, color, fontHandle, edgeColor);
    }

    public static int DrawExtendNVStringFToHandle(float x, float y, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, uint color, int fontHandle, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1427(x, y, exRateX, exRateY, stringValue, stringLength, color, fontHandle, edgeColor);
    }

    public static int DrawExtendFormatStringFToHandle(float x, float y, double exRateX, double exRateY, uint color, int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1428(x, y, exRateX, exRateY, color, fontHandle, formatString);
    }

    public static int DrawExtendFormatVStringFToHandle(float x, float y, double exRateX, double exRateY, uint color, int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1429(x, y, exRateX, exRateY, color, fontHandle, formatString);
    }

    public static int DrawExtendFormatString2FToHandle(float x, float y, double exRateX, double exRateY, uint color, uint edgeColor, int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1430(x, y, exRateX, exRateY, color, edgeColor, fontHandle, formatString);
    }

    public static int DrawExtendFormatVString2FToHandle(float x, float y, double exRateX, double exRateY, uint color, uint edgeColor, int fontHandle, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1431(x, y, exRateX, exRateY, color, edgeColor, fontHandle, formatString);
    }

    public static int DrawRotaStringFToHandle(float x, float y, double exRateX, double exRateY, double rotCenterX, double rotCenterY, double rotAngle, uint color, int fontHandle, uint edgeColor = 0u, int verticalFlag = FALSE, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue = null)
    {
        return NativeMethods.Native_1432(x, y, exRateX, exRateY, rotCenterX, rotCenterY, rotAngle, color, fontHandle, edgeColor, verticalFlag, stringValue);
    }

    public static int DrawRotaNStringFToHandle(float x, float y, double exRateX, double exRateY, double rotCenterX, double rotCenterY, double rotAngle, uint color, int fontHandle, uint edgeColor = 0u, int verticalFlag = FALSE, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue = null, nuint stringLength = 0u)
    {
        return NativeMethods.Native_1433(x, y, exRateX, exRateY, rotCenterX, rotCenterY, rotAngle, color, fontHandle, edgeColor, verticalFlag, stringValue, stringLength);
    }

    public static int DrawRotaFormatStringFToHandle(float x, float y, double exRateX, double exRateY, double rotCenterX, double rotCenterY, double rotAngle, uint color, int fontHandle, uint edgeColor = 0u, int verticalFlag = FALSE, [MarshalAs(UnmanagedType.LPWStr)] string? formatString = null)
    {
        return NativeMethods.Native_1434(x, y, exRateX, exRateY, rotCenterX, rotCenterY, rotAngle, color, fontHandle, edgeColor, verticalFlag, formatString);
    }

    public static int DrawModiStringFToHandle(float x1, float y1, float x2, float y2, float x3, float y3, float x4, float y4, uint color, int fontHandle, uint edgeColor, int verticalFlag, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue)
    {
        return NativeMethods.Native_1435(x1, y1, x2, y2, x3, y3, x4, y4, color, fontHandle, edgeColor, verticalFlag, stringValue);
    }

    public static int DrawModiNStringFToHandle(float x1, float y1, float x2, float y2, float x3, float y3, float x4, float y4, uint color, int fontHandle, uint edgeColor, int verticalFlag, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength)
    {
        return NativeMethods.Native_1436(x1, y1, x2, y2, x3, y3, x4, y4, color, fontHandle, edgeColor, verticalFlag, stringValue, stringLength);
    }

    public static int DrawModiFormatStringFToHandle(float x1, float y1, float x2, float y2, float x3, float y3, float x4, float y4, uint color, int fontHandle, uint edgeColor, int verticalFlag, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1437(x1, y1, x2, y2, x3, y3, x4, y4, color, fontHandle, edgeColor, verticalFlag, formatString);
    }

    public static int DrawNumberToIToHandle(int x, int y, int num, int risesNum, uint color, int fontHandle, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1438(x, y, num, risesNum, color, fontHandle, edgeColor);
    }

    public static int DrawNumberToFToHandle(int x, int y, double num, int length, uint color, int fontHandle, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1439(x, y, num, length, color, fontHandle, edgeColor);
    }

    public static int DrawNumberPlusToIToHandle(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? noteString, int num, int risesNum, uint color, int fontHandle, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1440(x, y, noteString, num, risesNum, color, fontHandle, edgeColor);
    }

    public static int DrawNumberPlusToFToHandle(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? noteString, double num, int length, uint color, int fontHandle, uint edgeColor = 0u)
    {
        return NativeMethods.Native_1441(x, y, noteString, num, length, color, fontHandle, edgeColor);
    }

    public static int DrawStringToHandleToZBuffer(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int fontHandle, int writeZMode, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1442(x, y, stringValue, fontHandle, writeZMode, verticalFlag);
    }

    public static int DrawNStringToHandleToZBuffer(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, int fontHandle, int writeZMode, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1443(x, y, stringValue, stringLength, fontHandle, writeZMode, verticalFlag);
    }

    public static int DrawVStringToHandleToZBuffer(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int fontHandle, int writeZMode)
    {
        return NativeMethods.Native_1444(x, y, stringValue, fontHandle, writeZMode);
    }

    public static int DrawNVStringToHandleToZBuffer(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, int fontHandle, int writeZMode)
    {
        return NativeMethods.Native_1445(x, y, stringValue, stringLength, fontHandle, writeZMode);
    }

    public static int DrawFormatStringToHandleToZBuffer(int x, int y, int fontHandle, int writeZMode, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1446(x, y, fontHandle, writeZMode, formatString);
    }

    public static int DrawFormatVStringToHandleToZBuffer(int x, int y, int fontHandle, int writeZMode, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1447(x, y, fontHandle, writeZMode, formatString);
    }

    public static int DrawExtendStringToHandleToZBuffer(int x, int y, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int fontHandle, int writeZMode, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1448(x, y, exRateX, exRateY, stringValue, fontHandle, writeZMode, verticalFlag);
    }

    public static int DrawExtendNStringToHandleToZBuffer(int x, int y, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, int fontHandle, int writeZMode, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1449(x, y, exRateX, exRateY, stringValue, stringLength, fontHandle, writeZMode, verticalFlag);
    }

    public static int DrawExtendVStringToHandleToZBuffer(int x, int y, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, int fontHandle, int writeZMode)
    {
        return NativeMethods.Native_1450(x, y, exRateX, exRateY, stringValue, fontHandle, writeZMode);
    }

    public static int DrawExtendNVStringToHandleToZBuffer(int x, int y, double exRateX, double exRateY, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength, int fontHandle, int writeZMode)
    {
        return NativeMethods.Native_1451(x, y, exRateX, exRateY, stringValue, stringLength, fontHandle, writeZMode);
    }

    public static int DrawExtendFormatStringToHandleToZBuffer(int x, int y, double exRateX, double exRateY, int fontHandle, int writeZMode, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1452(x, y, exRateX, exRateY, fontHandle, writeZMode, formatString);
    }

    public static int DrawExtendFormatVStringToHandleToZBuffer(int x, int y, double exRateX, double exRateY, int fontHandle, int writeZMode, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1453(x, y, exRateX, exRateY, fontHandle, writeZMode, formatString);
    }

    public static int DrawRotaStringToHandleToZBuffer(int x, int y, double exRateX, double exRateY, double rotCenterX, double rotCenterY, double rotAngle, int fontHandle, int writeZMode, int verticalFlag, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue)
    {
        return NativeMethods.Native_1454(x, y, exRateX, exRateY, rotCenterX, rotCenterY, rotAngle, fontHandle, writeZMode, verticalFlag, stringValue);
    }

    public static int DrawRotaNStringToHandleToZBuffer(int x, int y, double exRateX, double exRateY, double rotCenterX, double rotCenterY, double rotAngle, int fontHandle, int writeZMode, int verticalFlag, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength)
    {
        return NativeMethods.Native_1455(x, y, exRateX, exRateY, rotCenterX, rotCenterY, rotAngle, fontHandle, writeZMode, verticalFlag, stringValue, stringLength);
    }

    public static int DrawRotaFormatStringToHandleToZBuffer(int x, int y, double exRateX, double exRateY, double rotCenterX, double rotCenterY, double rotAngle, int fontHandle, int writeZMode, int verticalFlag, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1456(x, y, exRateX, exRateY, rotCenterX, rotCenterY, rotAngle, fontHandle, writeZMode, verticalFlag, formatString);
    }

    public static int DrawModiStringToHandleToZBuffer(int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4, int fontHandle, int writeZMode, int verticalFlag, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue)
    {
        return NativeMethods.Native_1457(x1, y1, x2, y2, x3, y3, x4, y4, fontHandle, writeZMode, verticalFlag, stringValue);
    }

    public static int DrawModiNStringToHandleToZBuffer(int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4, int fontHandle, int writeZMode, int verticalFlag, [MarshalAs(UnmanagedType.LPWStr)] string? stringValue, nuint stringLength)
    {
        return NativeMethods.Native_1458(x1, y1, x2, y2, x3, y3, x4, y4, fontHandle, writeZMode, verticalFlag, stringValue, stringLength);
    }

    public static int DrawModiFormatStringToHandleToZBuffer(int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4, int fontHandle, int writeZMode, int verticalFlag, [MarshalAs(UnmanagedType.LPWStr)] string? formatString)
    {
        return NativeMethods.Native_1459(x1, y1, x2, y2, x3, y3, x4, y4, fontHandle, writeZMode, verticalFlag, formatString);
    }

    public static int ConvertMatrixFtoD(out MATRIX_D outValue, MATRIX inValue)
    {
        return NativeMethods.Native_1460(out outValue, in inValue);
    }

    public static int ConvertMatrixDtoF(out MATRIX outValue, MATRIX_D inValue)
    {
        return NativeMethods.Native_1461(out outValue, in inValue);
    }

    public static int CreateIdentityMatrix(out MATRIX outValue)
    {
        return NativeMethods.Native_1462(out outValue);
    }

    public static int CreateIdentityMatrixD(out MATRIX_D outValue)
    {
        return NativeMethods.Native_1463(out outValue);
    }

    public static int CreateLookAtMatrix(out MATRIX outValue, VECTOR eye, VECTOR at, VECTOR up)
    {
        return NativeMethods.Native_1464(out outValue, in eye, in at, in up);
    }

    public static int CreateLookAtMatrixD(out MATRIX_D outValue, VECTOR_D eye, VECTOR_D at, VECTOR_D up)
    {
        return NativeMethods.Native_1465(out outValue, in eye, in at, in up);
    }

    public static int CreateLookAtMatrix2(out MATRIX outValue, VECTOR eye, double xZAngle, double oira)
    {
        return NativeMethods.Native_1466(out outValue, in eye, xZAngle, oira);
    }

    public static int CreateLookAtMatrix2D(out MATRIX_D outValue, VECTOR_D eye, double xZAngle, double oira)
    {
        return NativeMethods.Native_1467(out outValue, in eye, xZAngle, oira);
    }

    public static int CreateLookAtMatrixRH(out MATRIX outValue, VECTOR eye, VECTOR at, VECTOR up)
    {
        return NativeMethods.Native_1468(out outValue, in eye, in at, in up);
    }

    public static int CreateLookAtMatrixRHD(out MATRIX_D outValue, VECTOR_D eye, VECTOR_D at, VECTOR_D up)
    {
        return NativeMethods.Native_1469(out outValue, in eye, in at, in up);
    }

    public static int CreateMultiplyMatrix(out MATRIX outValue, MATRIX in1, MATRIX in2)
    {
        return NativeMethods.Native_1470(out outValue, in in1, in in2);
    }

    public static int CreateMultiplyMatrixD(out MATRIX_D outValue, MATRIX_D in1, MATRIX_D in2)
    {
        return NativeMethods.Native_1471(out outValue, in in1, in in2);
    }

    public static int CreatePerspectiveFovMatrix(out MATRIX outValue, float fov, float zn, float zf, float aspect = -1.0f)
    {
        return NativeMethods.Native_1472(out outValue, fov, zn, zf, aspect);
    }

    public static int CreatePerspectiveFovMatrixD(out MATRIX_D outValue, double fov, double zn, double zf, double aspect = -1.0f)
    {
        return NativeMethods.Native_1473(out outValue, fov, zn, zf, aspect);
    }

    public static int CreatePerspectiveFovMatrixRH(out MATRIX outValue, float fov, float zn, float zf, float aspect = -1.0f)
    {
        return NativeMethods.Native_1474(out outValue, fov, zn, zf, aspect);
    }

    public static int CreatePerspectiveFovMatrixRHD(out MATRIX_D outValue, double fov, double zn, double zf, double aspect = -1.0f)
    {
        return NativeMethods.Native_1475(out outValue, fov, zn, zf, aspect);
    }

    public static int CreateOrthoMatrix(out MATRIX outValue, float size, float zn, float zf, float aspect = -1.0f)
    {
        return NativeMethods.Native_1476(out outValue, size, zn, zf, aspect);
    }

    public static int CreateOrthoMatrixD(out MATRIX_D outValue, double size, double zn, double zf, double aspect = -1.0f)
    {
        return NativeMethods.Native_1477(out outValue, size, zn, zf, aspect);
    }

    public static int CreateOrthoMatrixRH(out MATRIX outValue, float size, float zn, float zf, float aspect = -1.0f)
    {
        return NativeMethods.Native_1478(out outValue, size, zn, zf, aspect);
    }

    public static int CreateOrthoMatrixRHD(out MATRIX_D outValue, double size, double zn, double zf, double aspect = -1.0f)
    {
        return NativeMethods.Native_1479(out outValue, size, zn, zf, aspect);
    }

    public static int CreateScalingMatrix(out MATRIX outValue, float sx, float sy, float sz)
    {
        return NativeMethods.Native_1480(out outValue, sx, sy, sz);
    }

    public static int CreateScalingMatrixD(out MATRIX_D outValue, double sx, double sy, double sz)
    {
        return NativeMethods.Native_1481(out outValue, sx, sy, sz);
    }

    public static int CreateRotationXMatrix(out MATRIX outValue, float angle)
    {
        return NativeMethods.Native_1482(out outValue, angle);
    }

    public static int CreateRotationXMatrixD(out MATRIX_D outValue, double angle)
    {
        return NativeMethods.Native_1483(out outValue, angle);
    }

    public static int CreateRotationYMatrix(out MATRIX outValue, float angle)
    {
        return NativeMethods.Native_1484(out outValue, angle);
    }

    public static int CreateRotationYMatrixD(out MATRIX_D outValue, double angle)
    {
        return NativeMethods.Native_1485(out outValue, angle);
    }

    public static int CreateRotationZMatrix(out MATRIX outValue, float angle)
    {
        return NativeMethods.Native_1486(out outValue, angle);
    }

    public static int CreateRotationZMatrixD(out MATRIX_D outValue, double angle)
    {
        return NativeMethods.Native_1487(out outValue, angle);
    }

    public static int CreateTranslationMatrix(out MATRIX outValue, float x, float y, float z)
    {
        return NativeMethods.Native_1488(out outValue, x, y, z);
    }

    public static int CreateTranslationMatrixD(out MATRIX_D outValue, double x, double y, double z)
    {
        return NativeMethods.Native_1489(out outValue, x, y, z);
    }

    public static int CreateTransposeMatrix(out MATRIX outValue, MATRIX inValue)
    {
        return NativeMethods.Native_1490(out outValue, in inValue);
    }

    public static int CreateTransposeMatrixD(out MATRIX_D outValue, MATRIX_D inValue)
    {
        return NativeMethods.Native_1491(out outValue, in inValue);
    }

    public static int CreateInverseMatrix(out MATRIX outValue, MATRIX inValue)
    {
        return NativeMethods.Native_1492(out outValue, in inValue);
    }

    public static int CreateInverseMatrixD(out MATRIX_D outValue, MATRIX_D inValue)
    {
        return NativeMethods.Native_1493(out outValue, in inValue);
    }

    public static int CreateViewportMatrix(out MATRIX outValue, float centerX, float centerY, float width, float height)
    {
        return NativeMethods.Native_1494(out outValue, centerX, centerY, width, height);
    }

    public static int CreateViewportMatrixD(out MATRIX_D outValue, double centerX, double centerY, double width, double height)
    {
        return NativeMethods.Native_1495(out outValue, centerX, centerY, width, height);
    }

    public static int CreateRotationXYZMatrix(out MATRIX outValue, float xRot, float yRot, float zRot)
    {
        return NativeMethods.Native_1496(out outValue, xRot, yRot, zRot);
    }

    public static int CreateRotationXYZMatrixD(out MATRIX_D outValue, double xRot, double yRot, double zRot)
    {
        return NativeMethods.Native_1497(out outValue, xRot, yRot, zRot);
    }

    public static int CreateRotationXZYMatrix(out MATRIX outValue, float xRot, float yRot, float zRot)
    {
        return NativeMethods.Native_1498(out outValue, xRot, yRot, zRot);
    }

    public static int CreateRotationXZYMatrixD(out MATRIX_D outValue, double xRot, double yRot, double zRot)
    {
        return NativeMethods.Native_1499(out outValue, xRot, yRot, zRot);
    }

    public static int CreateRotationYXZMatrix(out MATRIX outValue, float xRot, float yRot, float zRot)
    {
        return NativeMethods.Native_1500(out outValue, xRot, yRot, zRot);
    }

    public static int CreateRotationYXZMatrixD(out MATRIX_D outValue, double xRot, double yRot, double zRot)
    {
        return NativeMethods.Native_1501(out outValue, xRot, yRot, zRot);
    }

    public static int CreateRotationYZXMatrix(out MATRIX outValue, float xRot, float yRot, float zRot)
    {
        return NativeMethods.Native_1502(out outValue, xRot, yRot, zRot);
    }

    public static int CreateRotationYZXMatrixD(out MATRIX_D outValue, double xRot, double yRot, double zRot)
    {
        return NativeMethods.Native_1503(out outValue, xRot, yRot, zRot);
    }

    public static int CreateRotationZXYMatrix(out MATRIX outValue, float xRot, float yRot, float zRot)
    {
        return NativeMethods.Native_1504(out outValue, xRot, yRot, zRot);
    }

    public static int CreateRotationZXYMatrixD(out MATRIX_D outValue, double xRot, double yRot, double zRot)
    {
        return NativeMethods.Native_1505(out outValue, xRot, yRot, zRot);
    }

    public static int CreateRotationZYXMatrix(out MATRIX outValue, float xRot, float yRot, float zRot)
    {
        return NativeMethods.Native_1506(out outValue, xRot, yRot, zRot);
    }

    public static int CreateRotationZYXMatrixD(out MATRIX_D outValue, double xRot, double yRot, double zRot)
    {
        return NativeMethods.Native_1507(out outValue, xRot, yRot, zRot);
    }

    public static int GetMatrixXYZRotation(MATRIX inValue, out float outXRot, out float outYRot, out float outZRot)
    {
        return NativeMethods.Native_1508(ref inValue, out outXRot, out outYRot, out outZRot);
    }

    public static int GetMatrixXYZRotationD(MATRIX_D inValue, out double outXRot, out double outYRot, out double outZRot)
    {
        return NativeMethods.Native_1509(ref inValue, out outXRot, out outYRot, out outZRot);
    }

    public static int GetMatrixXZYRotation(MATRIX inValue, out float outXRot, out float outYRot, out float outZRot)
    {
        return NativeMethods.Native_1510(ref inValue, out outXRot, out outYRot, out outZRot);
    }

    public static int GetMatrixXZYRotationD(MATRIX_D inValue, out double outXRot, out double outYRot, out double outZRot)
    {
        return NativeMethods.Native_1511(ref inValue, out outXRot, out outYRot, out outZRot);
    }

    public static int GetMatrixYXZRotation(MATRIX inValue, out float outXRot, out float outYRot, out float outZRot)
    {
        return NativeMethods.Native_1512(ref inValue, out outXRot, out outYRot, out outZRot);
    }

    public static int GetMatrixYXZRotationD(MATRIX_D inValue, out double outXRot, out double outYRot, out double outZRot)
    {
        return NativeMethods.Native_1513(ref inValue, out outXRot, out outYRot, out outZRot);
    }

    public static int GetMatrixYZXRotation(MATRIX inValue, out float outXRot, out float outYRot, out float outZRot)
    {
        return NativeMethods.Native_1514(ref inValue, out outXRot, out outYRot, out outZRot);
    }

    public static int GetMatrixYZXRotationD(MATRIX_D inValue, out double outXRot, out double outYRot, out double outZRot)
    {
        return NativeMethods.Native_1515(ref inValue, out outXRot, out outYRot, out outZRot);
    }

    public static int GetMatrixZXYRotation(MATRIX inValue, out float outXRot, out float outYRot, out float outZRot)
    {
        return NativeMethods.Native_1516(ref inValue, out outXRot, out outYRot, out outZRot);
    }

    public static int GetMatrixZXYRotationD(MATRIX_D inValue, out double outXRot, out double outYRot, out double outZRot)
    {
        return NativeMethods.Native_1517(ref inValue, out outXRot, out outYRot, out outZRot);
    }

    public static int GetMatrixZYXRotation(MATRIX inValue, out float outXRot, out float outYRot, out float outZRot)
    {
        return NativeMethods.Native_1518(ref inValue, out outXRot, out outYRot, out outZRot);
    }

    public static int GetMatrixZYXRotationD(MATRIX_D inValue, out double outXRot, out double outYRot, out double outZRot)
    {
        return NativeMethods.Native_1519(ref inValue, out outXRot, out outYRot, out outZRot);
    }

    public static int VectorConvertFtoD(out VECTOR_D outValue, VECTOR inValue)
    {
        return NativeMethods.Native_1520(out outValue, in inValue);
    }

    public static int VectorConvertDtoF(out VECTOR outValue, VECTOR_D inValue)
    {
        return NativeMethods.Native_1521(out outValue, in inValue);
    }

    public static int VectorNormalize(out VECTOR outValue, VECTOR inValue)
    {
        return NativeMethods.Native_1522(out outValue, in inValue);
    }

    public static int VectorNormalizeD(out VECTOR_D outValue, VECTOR_D inValue)
    {
        return NativeMethods.Native_1523(out outValue, in inValue);
    }

    public static int VectorScale(out VECTOR outValue, VECTOR inValue, float scale)
    {
        return NativeMethods.Native_1524(out outValue, in inValue, scale);
    }

    public static int VectorScaleD(out VECTOR_D outValue, VECTOR_D inValue, double scale)
    {
        return NativeMethods.Native_1525(out outValue, in inValue, scale);
    }

    public static int VectorMultiply(out VECTOR outValue, VECTOR in1, VECTOR in2)
    {
        return NativeMethods.Native_1526(out outValue, in in1, in in2);
    }

    public static int VectorMultiplyD(out VECTOR_D outValue, VECTOR_D in1, VECTOR_D in2)
    {
        return NativeMethods.Native_1527(out outValue, in in1, in in2);
    }

    public static int VectorSub(out VECTOR outValue, VECTOR in1, VECTOR in2)
    {
        return NativeMethods.Native_1528(out outValue, in in1, in in2);
    }

    public static int VectorSubD(out VECTOR_D outValue, VECTOR_D in1, VECTOR_D in2)
    {
        return NativeMethods.Native_1529(out outValue, in in1, in in2);
    }

    public static int VectorAdd(out VECTOR outValue, VECTOR in1, VECTOR in2)
    {
        return NativeMethods.Native_1530(out outValue, in in1, in in2);
    }

    public static int VectorAddD(out VECTOR_D outValue, VECTOR_D in1, VECTOR_D in2)
    {
        return NativeMethods.Native_1531(out outValue, in in1, in in2);
    }

    public static int VectorOuterProduct(out VECTOR outValue, VECTOR in1, VECTOR in2)
    {
        return NativeMethods.Native_1532(out outValue, in in1, in in2);
    }

    public static int VectorOuterProductD(out VECTOR_D outValue, VECTOR_D in1, VECTOR_D in2)
    {
        return NativeMethods.Native_1533(out outValue, in in1, in in2);
    }

    public static float VectorInnerProduct(VECTOR in1, VECTOR in2)
    {
        return NativeMethods.Native_1534(in in1, in in2);
    }

    public static double VectorInnerProductD(VECTOR_D in1, VECTOR_D in2)
    {
        return NativeMethods.Native_1535(in in1, in in2);
    }

    public static int VectorRotationX(out VECTOR outValue, VECTOR inValue, double angle)
    {
        return NativeMethods.Native_1536(out outValue, in inValue, angle);
    }

    public static int VectorRotationXD(out VECTOR_D outValue, VECTOR_D inValue, double angle)
    {
        return NativeMethods.Native_1537(out outValue, in inValue, angle);
    }

    public static int VectorRotationY(out VECTOR outValue, VECTOR inValue, double angle)
    {
        return NativeMethods.Native_1538(out outValue, in inValue, angle);
    }

    public static int VectorRotationYD(out VECTOR_D outValue, VECTOR_D inValue, double angle)
    {
        return NativeMethods.Native_1539(out outValue, in inValue, angle);
    }

    public static int VectorRotationZ(out VECTOR outValue, VECTOR inValue, double angle)
    {
        return NativeMethods.Native_1540(out outValue, in inValue, angle);
    }

    public static int VectorRotationZD(out VECTOR_D outValue, VECTOR_D inValue, double angle)
    {
        return NativeMethods.Native_1541(out outValue, in inValue, angle);
    }

    public static int VectorTransform(out VECTOR outValue, VECTOR inVec, MATRIX inMatrix)
    {
        return NativeMethods.Native_1542(out outValue, in inVec, in inMatrix);
    }

    public static int VectorTransformD(out VECTOR_D outValue, VECTOR_D inVec, MATRIX_D inMatrix)
    {
        return NativeMethods.Native_1543(out outValue, in inVec, in inMatrix);
    }

    public static int VectorTransformSR(out VECTOR outValue, VECTOR inVec, MATRIX inMatrix)
    {
        return NativeMethods.Native_1544(out outValue, in inVec, in inMatrix);
    }

    public static int VectorTransformSRD(out VECTOR_D outValue, VECTOR_D inVec, MATRIX_D inMatrix)
    {
        return NativeMethods.Native_1545(out outValue, in inVec, in inMatrix);
    }

    public static int VectorTransform4(out VECTOR outValue, out float v4Out, VECTOR inVec, float v4In, MATRIX inMatrix)
    {
        return NativeMethods.Native_1546(out outValue, out v4Out, in inVec, in v4In, in inMatrix);
    }

    public static int VectorTransform4D(out VECTOR_D outValue, out double v4Out, VECTOR_D inVec, double v4In, MATRIX_D inMatrix)
    {
        return NativeMethods.Native_1547(out outValue, out v4Out, in inVec, in v4In, in inMatrix);
    }

    public static int Segment_Segment_Analyse(VECTOR segmentAPos1, VECTOR segmentAPos2, VECTOR segmentBPos1, VECTOR segmentBPos2, out SEGMENT_SEGMENT_RESULT result)
    {
        return NativeMethods.Native_1548(in segmentAPos1, in segmentAPos2, in segmentBPos1, in segmentBPos2, out result);
    }

    public static int Segment_Segment_AnalyseD(VECTOR_D segmentAPos1, VECTOR_D segmentAPos2, VECTOR_D segmentBPos1, VECTOR_D segmentBPos2, out SEGMENT_SEGMENT_RESULT_D result)
    {
        return NativeMethods.Native_1549(in segmentAPos1, in segmentAPos2, in segmentBPos1, in segmentBPos2, out result);
    }

    public static int Segment_Point_Analyse(VECTOR segmentPos1, VECTOR segmentPos2, VECTOR pointPos, out SEGMENT_POINT_RESULT result)
    {
        return NativeMethods.Native_1550(in segmentPos1, in segmentPos2, in pointPos, out result);
    }

    public static int Segment_Point_AnalyseD(VECTOR_D segmentPos1, VECTOR_D segmentPos2, VECTOR_D pointPos, out SEGMENT_POINT_RESULT_D result)
    {
        return NativeMethods.Native_1551(in segmentPos1, in segmentPos2, in pointPos, out result);
    }

    public static int Segment_Triangle_Analyse(VECTOR segmentPos1, VECTOR segmentPos2, VECTOR trianglePos1, VECTOR trianglePos2, VECTOR trianglePos3, out SEGMENT_TRIANGLE_RESULT result)
    {
        return NativeMethods.Native_1552(in segmentPos1, in segmentPos2, in trianglePos1, in trianglePos2, in trianglePos3, out result);
    }

    public static int Segment_Triangle_AnalyseD(VECTOR_D segmentPos1, VECTOR_D segmentPos2, VECTOR_D trianglePos1, VECTOR_D trianglePos2, VECTOR_D trianglePos3, out SEGMENT_TRIANGLE_RESULT_D result)
    {
        return NativeMethods.Native_1553(in segmentPos1, in segmentPos2, in trianglePos1, in trianglePos2, in trianglePos3, out result);
    }

    public static int Triangle_Point_Analyse(VECTOR trianglePos1, VECTOR trianglePos2, VECTOR trianglePos3, VECTOR pointPos, out TRIANGLE_POINT_RESULT result)
    {
        return NativeMethods.Native_1554(in trianglePos1, in trianglePos2, in trianglePos3, in pointPos, out result);
    }

    public static int Triangle_Point_AnalyseD(VECTOR_D trianglePos1, VECTOR_D trianglePos2, VECTOR_D trianglePos3, VECTOR_D pointPos, out TRIANGLE_POINT_RESULT_D result)
    {
        return NativeMethods.Native_1555(in trianglePos1, in trianglePos2, in trianglePos3, in pointPos, out result);
    }

    public static int Plane_Point_Analyse(VECTOR planePos, VECTOR planeNormal, VECTOR pointPos, out PLANE_POINT_RESULT result)
    {
        return NativeMethods.Native_1556(in planePos, in planeNormal, in pointPos, out result);
    }

    public static int Plane_Point_AnalyseD(VECTOR_D planePos, VECTOR_D planeNormal, VECTOR_D pointPos, out PLANE_POINT_RESULT_D result)
    {
        return NativeMethods.Native_1557(in planePos, in planeNormal, in pointPos, out result);
    }

    public static void TriangleBarycenter(VECTOR trianglePos1, VECTOR trianglePos2, VECTOR trianglePos3, VECTOR position, out float trianglePos1Weight, out float trianglePos2Weight, out float trianglePos3Weight)
    {
        NativeMethods.Native_1558(trianglePos1, trianglePos2, trianglePos3, position, out trianglePos1Weight, out trianglePos2Weight, out trianglePos3Weight);
    }

    public static void TriangleBarycenterD(VECTOR_D trianglePos1, VECTOR_D trianglePos2, VECTOR_D trianglePos3, VECTOR_D position, out double trianglePos1Weight, out double trianglePos2Weight, out double trianglePos3Weight)
    {
        NativeMethods.Native_1559(trianglePos1, trianglePos2, trianglePos3, position, out trianglePos1Weight, out trianglePos2Weight, out trianglePos3Weight);
    }

    public static float Segment_Segment_MinLength(VECTOR segmentAPos1, VECTOR segmentAPos2, VECTOR segmentBPos1, VECTOR segmentBPos2)
    {
        return NativeMethods.Native_1560(segmentAPos1, segmentAPos2, segmentBPos1, segmentBPos2);
    }

    public static double Segment_Segment_MinLengthD(VECTOR_D segmentAPos1, VECTOR_D segmentAPos2, VECTOR_D segmentBPos1, VECTOR_D segmentBPos2)
    {
        return NativeMethods.Native_1561(segmentAPos1, segmentAPos2, segmentBPos1, segmentBPos2);
    }

    public static float Segment_Segment_MinLength_Square(VECTOR segmentAPos1, VECTOR segmentAPos2, VECTOR segmentBPos1, VECTOR segmentBPos2)
    {
        return NativeMethods.Native_1562(segmentAPos1, segmentAPos2, segmentBPos1, segmentBPos2);
    }

    public static double Segment_Segment_MinLength_SquareD(VECTOR_D segmentAPos1, VECTOR_D segmentAPos2, VECTOR_D segmentBPos1, VECTOR_D segmentBPos2)
    {
        return NativeMethods.Native_1563(segmentAPos1, segmentAPos2, segmentBPos1, segmentBPos2);
    }

    public static float Segment_Triangle_MinLength(VECTOR segmentPos1, VECTOR segmentPos2, VECTOR trianglePos1, VECTOR trianglePos2, VECTOR trianglePos3)
    {
        return NativeMethods.Native_1564(segmentPos1, segmentPos2, trianglePos1, trianglePos2, trianglePos3);
    }

    public static double Segment_Triangle_MinLengthD(VECTOR_D segmentPos1, VECTOR_D segmentPos2, VECTOR_D trianglePos1, VECTOR_D trianglePos2, VECTOR_D trianglePos3)
    {
        return NativeMethods.Native_1565(segmentPos1, segmentPos2, trianglePos1, trianglePos2, trianglePos3);
    }

    public static float Segment_Triangle_MinLength_Square(VECTOR segmentPos1, VECTOR segmentPos2, VECTOR trianglePos1, VECTOR trianglePos2, VECTOR trianglePos3)
    {
        return NativeMethods.Native_1566(segmentPos1, segmentPos2, trianglePos1, trianglePos2, trianglePos3);
    }

    public static double Segment_Triangle_MinLength_SquareD(VECTOR_D segmentPos1, VECTOR_D segmentPos2, VECTOR_D trianglePos1, VECTOR_D trianglePos2, VECTOR_D trianglePos3)
    {
        return NativeMethods.Native_1567(segmentPos1, segmentPos2, trianglePos1, trianglePos2, trianglePos3);
    }

    public static float Segment_Point_MinLength(VECTOR segmentPos1, VECTOR segmentPos2, VECTOR pointPos)
    {
        return NativeMethods.Native_1568(segmentPos1, segmentPos2, pointPos);
    }

    public static double Segment_Point_MinLengthD(VECTOR_D segmentPos1, VECTOR_D segmentPos2, VECTOR_D pointPos)
    {
        return NativeMethods.Native_1569(segmentPos1, segmentPos2, pointPos);
    }

    public static float Segment_Point_MinLength_Square(VECTOR segmentPos1, VECTOR segmentPos2, VECTOR pointPos)
    {
        return NativeMethods.Native_1570(segmentPos1, segmentPos2, pointPos);
    }

    public static double Segment_Point_MinLength_SquareD(VECTOR_D segmentPos1, VECTOR_D segmentPos2, VECTOR_D pointPos)
    {
        return NativeMethods.Native_1571(segmentPos1, segmentPos2, pointPos);
    }

    public static float Triangle_Point_MinLength(VECTOR trianglePos1, VECTOR trianglePos2, VECTOR trianglePos3, VECTOR pointPos)
    {
        return NativeMethods.Native_1572(trianglePos1, trianglePos2, trianglePos3, pointPos);
    }

    public static double Triangle_Point_MinLengthD(VECTOR_D trianglePos1, VECTOR_D trianglePos2, VECTOR_D trianglePos3, VECTOR_D pointPos)
    {
        return NativeMethods.Native_1573(trianglePos1, trianglePos2, trianglePos3, pointPos);
    }

    public static float Triangle_Point_MinLength_Square(VECTOR trianglePos1, VECTOR trianglePos2, VECTOR trianglePos3, VECTOR pointPos)
    {
        return NativeMethods.Native_1574(trianglePos1, trianglePos2, trianglePos3, pointPos);
    }

    public static double Triangle_Point_MinLength_SquareD(VECTOR_D trianglePos1, VECTOR_D trianglePos2, VECTOR_D trianglePos3, VECTOR_D pointPos)
    {
        return NativeMethods.Native_1575(trianglePos1, trianglePos2, trianglePos3, pointPos);
    }

    public static float Triangle_Triangle_MinLength(VECTOR triangle1Pos1, VECTOR triangle1Pos2, VECTOR triangle1Pos3, VECTOR triangle2Pos1, VECTOR triangle2Pos2, VECTOR triangle2Pos3)
    {
        return NativeMethods.Native_1576(triangle1Pos1, triangle1Pos2, triangle1Pos3, triangle2Pos1, triangle2Pos2, triangle2Pos3);
    }

    public static double Triangle_Triangle_MinLengthD(VECTOR_D triangle1Pos1, VECTOR_D triangle1Pos2, VECTOR_D triangle1Pos3, VECTOR_D triangle2Pos1, VECTOR_D triangle2Pos2, VECTOR_D triangle2Pos3)
    {
        return NativeMethods.Native_1577(triangle1Pos1, triangle1Pos2, triangle1Pos3, triangle2Pos1, triangle2Pos2, triangle2Pos3);
    }

    public static float Triangle_Triangle_MinLength_Square(VECTOR triangle1Pos1, VECTOR triangle1Pos2, VECTOR triangle1Pos3, VECTOR triangle2Pos1, VECTOR triangle2Pos2, VECTOR triangle2Pos3)
    {
        return NativeMethods.Native_1578(triangle1Pos1, triangle1Pos2, triangle1Pos3, triangle2Pos1, triangle2Pos2, triangle2Pos3);
    }

    public static double Triangle_Triangle_MinLength_SquareD(VECTOR_D triangle1Pos1, VECTOR_D triangle1Pos2, VECTOR_D triangle1Pos3, VECTOR_D triangle2Pos1, VECTOR_D triangle2Pos2, VECTOR_D triangle2Pos3)
    {
        return NativeMethods.Native_1579(triangle1Pos1, triangle1Pos2, triangle1Pos3, triangle2Pos1, triangle2Pos2, triangle2Pos3);
    }

    public static VECTOR Plane_Point_MinLength_Position(VECTOR planePos, VECTOR planeNormal, VECTOR pointPos)
    {
        return NativeMethods.Native_1580(planePos, planeNormal, pointPos);
    }

    public static VECTOR_D Plane_Point_MinLength_PositionD(VECTOR_D planePos, VECTOR_D planeNormal, VECTOR_D pointPos)
    {
        return NativeMethods.Native_1581(planePos, planeNormal, pointPos);
    }

    public static float Plane_Point_MinLength(VECTOR planePos, VECTOR planeNormal, VECTOR pointPos)
    {
        return NativeMethods.Native_1582(planePos, planeNormal, pointPos);
    }

    public static double Plane_Point_MinLengthD(VECTOR_D planePos, VECTOR_D planeNormal, VECTOR_D pointPos)
    {
        return NativeMethods.Native_1583(planePos, planeNormal, pointPos);
    }

    public static HITRESULT_LINE HitCheck_Line_Triangle(VECTOR linePos1, VECTOR linePos2, VECTOR trianglePos1, VECTOR trianglePos2, VECTOR trianglePos3)
    {
        return NativeMethods.Native_1584(linePos1, linePos2, trianglePos1, trianglePos2, trianglePos3);
    }

    public static HITRESULT_LINE_D HitCheck_Line_TriangleD(VECTOR_D linePos1, VECTOR_D linePos2, VECTOR_D trianglePos1, VECTOR_D trianglePos2, VECTOR_D trianglePos3)
    {
        return NativeMethods.Native_1585(linePos1, linePos2, trianglePos1, trianglePos2, trianglePos3);
    }

    public static int HitCheck_Triangle_Triangle(VECTOR triangle1Pos1, VECTOR triangle1Pos2, VECTOR triangle1Pos3, VECTOR triangle2Pos1, VECTOR triangle2Pos2, VECTOR triangle2Pos3)
    {
        return NativeMethods.Native_1586(triangle1Pos1, triangle1Pos2, triangle1Pos3, triangle2Pos1, triangle2Pos2, triangle2Pos3);
    }

    public static int HitCheck_Triangle_TriangleD(VECTOR_D triangle1Pos1, VECTOR_D triangle1Pos2, VECTOR_D triangle1Pos3, VECTOR_D triangle2Pos1, VECTOR_D triangle2Pos2, VECTOR_D triangle2Pos3)
    {
        return NativeMethods.Native_1587(triangle1Pos1, triangle1Pos2, triangle1Pos3, triangle2Pos1, triangle2Pos2, triangle2Pos3);
    }

    public static int HitCheck_Triangle_Triangle_2D(VECTOR triangle1Pos1, VECTOR triangle1Pos2, VECTOR triangle1Pos3, VECTOR triangle2Pos1, VECTOR triangle2Pos2, VECTOR triangle2Pos3)
    {
        return NativeMethods.Native_1588(triangle1Pos1, triangle1Pos2, triangle1Pos3, triangle2Pos1, triangle2Pos2, triangle2Pos3);
    }

    public static int HitCheck_Triangle_TriangleD_2D(VECTOR_D triangle1Pos1, VECTOR_D triangle1Pos2, VECTOR_D triangle1Pos3, VECTOR_D triangle2Pos1, VECTOR_D triangle2Pos2, VECTOR_D triangle2Pos3)
    {
        return NativeMethods.Native_1589(triangle1Pos1, triangle1Pos2, triangle1Pos3, triangle2Pos1, triangle2Pos2, triangle2Pos3);
    }

    public static HITRESULT_LINE HitCheck_Line_Cube(VECTOR linePos1, VECTOR linePos2, VECTOR cubePos1, VECTOR cubePos2)
    {
        return NativeMethods.Native_1590(linePos1, linePos2, cubePos1, cubePos2);
    }

    public static HITRESULT_LINE_D HitCheck_Line_CubeD(VECTOR_D linePos1, VECTOR_D linePos2, VECTOR_D cubePos1, VECTOR_D cubePos2)
    {
        return NativeMethods.Native_1591(linePos1, linePos2, cubePos1, cubePos2);
    }

    public static int HitCheck_Point_Cone(VECTOR pointPos, VECTOR coneTopPos, VECTOR coneBottomPos, float coneR)
    {
        return NativeMethods.Native_1592(pointPos, coneTopPos, coneBottomPos, coneR);
    }

    public static int HitCheck_Point_ConeD(VECTOR_D pointPos, VECTOR_D coneTopPos, VECTOR_D coneBottomPos, double coneR)
    {
        return NativeMethods.Native_1593(pointPos, coneTopPos, coneBottomPos, coneR);
    }

    public static int HitCheck_Line_Sphere(VECTOR linePos1, VECTOR linePos2, VECTOR sphereCenterPos, float sphereR)
    {
        return NativeMethods.Native_1594(linePos1, linePos2, sphereCenterPos, sphereR);
    }

    public static int HitCheck_Line_SphereD(VECTOR_D linePos1, VECTOR_D linePos2, VECTOR_D sphereCenterPos, double sphereR)
    {
        return NativeMethods.Native_1595(linePos1, linePos2, sphereCenterPos, sphereR);
    }

    public static int HitCheck_Sphere_Sphere(VECTOR sphere1CenterPos, float sphere1R, VECTOR sphere2CenterPos, float sphere2R)
    {
        return NativeMethods.Native_1596(sphere1CenterPos, sphere1R, sphere2CenterPos, sphere2R);
    }

    public static int HitCheck_Sphere_SphereD(VECTOR_D sphere1CenterPos, double sphere1R, VECTOR_D sphere2CenterPos, double sphere2R)
    {
        return NativeMethods.Native_1597(sphere1CenterPos, sphere1R, sphere2CenterPos, sphere2R);
    }

    public static int HitCheck_Sphere_Capsule(VECTOR sphereCenterPos, float sphereR, VECTOR capPos1, VECTOR capPos2, float capR)
    {
        return NativeMethods.Native_1598(sphereCenterPos, sphereR, capPos1, capPos2, capR);
    }

    public static int HitCheck_Sphere_CapsuleD(VECTOR_D sphereCenterPos, double sphereR, VECTOR_D capPos1, VECTOR_D capPos2, double capR)
    {
        return NativeMethods.Native_1599(sphereCenterPos, sphereR, capPos1, capPos2, capR);
    }

    public static int HitCheck_Sphere_Triangle(VECTOR sphereCenterPos, float sphereR, VECTOR trianglePos1, VECTOR trianglePos2, VECTOR trianglePos3)
    {
        return NativeMethods.Native_1600(sphereCenterPos, sphereR, trianglePos1, trianglePos2, trianglePos3);
    }

    public static int HitCheck_Sphere_TriangleD(VECTOR_D sphereCenterPos, double sphereR, VECTOR_D trianglePos1, VECTOR_D trianglePos2, VECTOR_D trianglePos3)
    {
        return NativeMethods.Native_1601(sphereCenterPos, sphereR, trianglePos1, trianglePos2, trianglePos3);
    }

    public static int HitCheck_Capsule_Capsule(VECTOR cap1Pos1, VECTOR cap1Pos2, float cap1R, VECTOR cap2Pos1, VECTOR cap2Pos2, float cap2R)
    {
        return NativeMethods.Native_1602(cap1Pos1, cap1Pos2, cap1R, cap2Pos1, cap2Pos2, cap2R);
    }

    public static int HitCheck_Capsule_CapsuleD(VECTOR_D cap1Pos1, VECTOR_D cap1Pos2, double cap1R, VECTOR_D cap2Pos1, VECTOR_D cap2Pos2, double cap2R)
    {
        return NativeMethods.Native_1603(cap1Pos1, cap1Pos2, cap1R, cap2Pos1, cap2Pos2, cap2R);
    }

    public static int HitCheck_Capsule_Triangle(VECTOR capPos1, VECTOR capPos2, float capR, VECTOR trianglePos1, VECTOR trianglePos2, VECTOR trianglePos3)
    {
        return NativeMethods.Native_1604(capPos1, capPos2, capR, trianglePos1, trianglePos2, trianglePos3);
    }

    public static int HitCheck_Capsule_TriangleD(VECTOR_D capPos1, VECTOR_D capPos2, double capR, VECTOR_D trianglePos1, VECTOR_D trianglePos2, VECTOR_D trianglePos3)
    {
        return NativeMethods.Native_1605(capPos1, capPos2, capR, trianglePos1, trianglePos2, trianglePos3);
    }

    public static int RectClipping(nint rect, nint clippuRect)
    {
        return NativeMethods.Native_1606(rect, clippuRect);
    }

    public static int RectAdjust(nint rect)
    {
        return NativeMethods.Native_1607(rect);
    }

    public static int GetRectSize(nint rect, nint width, nint height)
    {
        return NativeMethods.Native_1608(rect, width, height);
    }

    public static MATRIX MGetIdent()
    {
        return NativeMethods.Native_1609();
    }

    public static MATRIX_D MGetIdentD()
    {
        return NativeMethods.Native_1610();
    }

    public static MATRIX MMult(MATRIX in1, MATRIX in2)
    {
        return NativeMethods.Native_1611(in1, in2);
    }

    public static MATRIX_D MMultD(MATRIX_D in1, MATRIX_D in2)
    {
        return NativeMethods.Native_1612(in1, in2);
    }

    public static MATRIX MScale(MATRIX inM, float scale)
    {
        return NativeMethods.Native_1613(inM, scale);
    }

    public static MATRIX_D MScaleD(MATRIX_D inM, double scale)
    {
        return NativeMethods.Native_1614(inM, scale);
    }

    public static MATRIX MAdd(MATRIX in1, MATRIX in2)
    {
        return NativeMethods.Native_1615(in1, in2);
    }

    public static MATRIX_D MAddD(MATRIX_D in1, MATRIX_D in2)
    {
        return NativeMethods.Native_1616(in1, in2);
    }

    public static MATRIX MGetScale(VECTOR scale)
    {
        return NativeMethods.Native_1617(scale);
    }

    public static MATRIX_D MGetScaleD(VECTOR_D scale)
    {
        return NativeMethods.Native_1618(scale);
    }

    public static MATRIX MGetRotX(float xAxisRotate)
    {
        return NativeMethods.Native_1619(xAxisRotate);
    }

    public static MATRIX_D MGetRotXD(double xAxisRotate)
    {
        return NativeMethods.Native_1620(xAxisRotate);
    }

    public static MATRIX MGetRotY(float yAxisRotate)
    {
        return NativeMethods.Native_1621(yAxisRotate);
    }

    public static MATRIX_D MGetRotYD(double yAxisRotate)
    {
        return NativeMethods.Native_1622(yAxisRotate);
    }

    public static MATRIX MGetRotZ(float zAxisRotate)
    {
        return NativeMethods.Native_1623(zAxisRotate);
    }

    public static MATRIX_D MGetRotZD(double zAxisRotate)
    {
        return NativeMethods.Native_1624(zAxisRotate);
    }

    public static MATRIX MGetRotAxis(VECTOR rotateAxis, float rotate)
    {
        return NativeMethods.Native_1625(rotateAxis, rotate);
    }

    public static MATRIX_D MGetRotAxisD(VECTOR_D rotateAxis, double rotate)
    {
        return NativeMethods.Native_1626(rotateAxis, rotate);
    }

    public static MATRIX MGetRotVec2(VECTOR in1, VECTOR in2)
    {
        return NativeMethods.Native_1627(in1, in2);
    }

    public static MATRIX_D MGetRotVec2D(VECTOR_D in1, VECTOR_D in2)
    {
        return NativeMethods.Native_1628(in1, in2);
    }

    public static MATRIX MGetTranslate(VECTOR trans)
    {
        return NativeMethods.Native_1629(trans);
    }

    public static MATRIX_D MGetTranslateD(VECTOR_D trans)
    {
        return NativeMethods.Native_1630(trans);
    }

    public static MATRIX MGetAxis1(VECTOR xAxis, VECTOR yAxis, VECTOR zAxis, VECTOR pos)
    {
        return NativeMethods.Native_1631(xAxis, yAxis, zAxis, pos);
    }

    public static MATRIX_D MGetAxis1D(VECTOR_D xAxis, VECTOR_D yAxis, VECTOR_D zAxis, VECTOR_D pos)
    {
        return NativeMethods.Native_1632(xAxis, yAxis, zAxis, pos);
    }

    public static MATRIX MGetAxis2(VECTOR xAxis, VECTOR yAxis, VECTOR zAxis, VECTOR pos)
    {
        return NativeMethods.Native_1633(xAxis, yAxis, zAxis, pos);
    }

    public static MATRIX_D MGetAxis2D(VECTOR_D xAxis, VECTOR_D yAxis, VECTOR_D zAxis, VECTOR_D pos)
    {
        return NativeMethods.Native_1634(xAxis, yAxis, zAxis, pos);
    }

    public static MATRIX MTranspose(MATRIX inM)
    {
        return NativeMethods.Native_1635(inM);
    }

    public static MATRIX_D MTransposeD(MATRIX_D inM)
    {
        return NativeMethods.Native_1636(inM);
    }

    public static MATRIX MInverse(MATRIX inM)
    {
        return NativeMethods.Native_1637(inM);
    }

    public static MATRIX_D MInverseD(MATRIX_D inM)
    {
        return NativeMethods.Native_1638(inM);
    }

    public static VECTOR MGetSize(MATRIX inM)
    {
        return NativeMethods.Native_1639(inM);
    }

    public static VECTOR_D MGetSizeD(MATRIX_D inM)
    {
        return NativeMethods.Native_1640(inM);
    }

    public static MATRIX MGetRotElem(MATRIX inM)
    {
        return NativeMethods.Native_1641(inM);
    }

    public static MATRIX_D MGetRotElemD(MATRIX_D inM)
    {
        return NativeMethods.Native_1642(inM);
    }

    public static VECTOR VNorm(VECTOR inValue)
    {
        return NativeMethods.Native_1643(inValue);
    }

    public static VECTOR_D VNormD(VECTOR_D inValue)
    {
        return NativeMethods.Native_1644(inValue);
    }

    public static float VSize(VECTOR inValue)
    {
        return NativeMethods.Native_1645(inValue);
    }

    public static double VSizeD(VECTOR_D inValue)
    {
        return NativeMethods.Native_1646(inValue);
    }

    public static float VCos(VECTOR in1, VECTOR in2)
    {
        return NativeMethods.Native_1647(in1, in2);
    }

    public static double VCosD(VECTOR_D in1, VECTOR_D in2)
    {
        return NativeMethods.Native_1648(in1, in2);
    }

    public static float VRad(VECTOR in1, VECTOR in2)
    {
        return NativeMethods.Native_1649(in1, in2);
    }

    public static double VRadD(VECTOR_D in1, VECTOR_D in2)
    {
        return NativeMethods.Native_1650(in1, in2);
    }

    public static FLOAT4 QTRot(VECTOR axis, float angle)
    {
        return NativeMethods.Native_1651(axis, angle);
    }

    public static DOUBLE4 QTRotD(VECTOR_D axis, double angle)
    {
        return NativeMethods.Native_1652(axis, angle);
    }

    public static VECTOR VRotQ(VECTOR p, VECTOR axis, float angle)
    {
        return NativeMethods.Native_1653(p, axis, angle);
    }

    public static VECTOR_D VRotQD(VECTOR_D p, VECTOR_D axis, double angle)
    {
        return NativeMethods.Native_1654(p, axis, angle);
    }

    public static int CreateGraphImageOrDIBGraph([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nint dataImage, int dataImageSize, int dataImageType, int bmpFlag, int reverseFlag, nint baseImage, nint bmpInfo, nint graphData)
    {
        return NativeMethods.Native_1655(fileName, dataImage, dataImageSize, dataImageType, bmpFlag, reverseFlag, baseImage, bmpInfo, graphData);
    }

    public static int CreateGraphImageOrDIBGraphWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, nint dataImage, int dataImageSize, int dataImageType, int bmpFlag, int reverseFlag, nint baseImage, nint bmpInfo, nint graphData)
    {
        return NativeMethods.Native_1656(fileName, fileNameLength, dataImage, dataImageSize, dataImageType, bmpFlag, reverseFlag, baseImage, bmpInfo, graphData);
    }

    public static int CreateGraphImageType2(nint src, nint dest)
    {
        return NativeMethods.Native_1657(src, dest);
    }

    public static int CreateBmpInfo(nint bmpInfo, int width, int height, int pitch, nint srcGrData, nint destGrData)
    {
        return NativeMethods.Native_1658(bmpInfo, width, height, pitch, srcGrData, destGrData);
    }

    public static int GetImageSize_File([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nint sizeX, nint sizeY)
    {
        return NativeMethods.Native_1659(fileName, sizeX, sizeY);
    }

    public static int GetImageSize_FileWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, nint sizeX, nint sizeY)
    {
        return NativeMethods.Native_1660(fileName, fileNameLength, sizeX, sizeY);
    }

    public static int GetImageSize_Mem(nint fileImage, int fileImageSize, nint sizeX, nint sizeY)
    {
        return NativeMethods.Native_1661(fileImage, fileImageSize, sizeX, sizeY);
    }

    public static uint GetGraphImageFullColorCode(nint graphImage, int x, int y)
    {
        return NativeMethods.Native_1662(graphImage, x, y);
    }

    public static int CreateGraphImage_plus_Alpha([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nint rgbImage, int rgbImageSize, int rgbImageType, nint alphaImage, int alphaImageSize, int alphaImageType, nint rgbGraphImage, nint alphaGraphImage, int reverseFlag)
    {
        return NativeMethods.Native_1663(fileName, rgbImage, rgbImageSize, rgbImageType, alphaImage, alphaImageSize, alphaImageType, rgbGraphImage, alphaGraphImage, reverseFlag);
    }

    public static int CreateGraphImage_plus_AlphaWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, nint rgbImage, int rgbImageSize, int rgbImageType, nint alphaImage, int alphaImageSize, int alphaImageType, nint rgbGraphImage, nint alphaGraphImage, int reverseFlag)
    {
        return NativeMethods.Native_1664(fileName, fileNameLength, rgbImage, rgbImageSize, rgbImageType, alphaImage, alphaImageSize, alphaImageType, rgbGraphImage, alphaGraphImage, reverseFlag);
    }

    public static int ReverseGraphImage(nint graphImage)
    {
        return NativeMethods.Native_1665(graphImage);
    }

    public static int AddUserGraphLoadFunction4(nint userLoadFunc)
    {
        return NativeMethods.Native_1666(userLoadFunc);
    }

    public static int SubUserGraphLoadFunction4(nint userLoadFunc)
    {
        return NativeMethods.Native_1667(userLoadFunc);
    }

    public static int SetUseFastLoadFlag(int flag)
    {
        return NativeMethods.Native_1668(flag);
    }

    public static int SetGraphDataShavedMode(int shavedMode)
    {
        return NativeMethods.Native_1669(shavedMode);
    }

    public static int GetGraphDataShavedMode()
    {
        return NativeMethods.Native_1670();
    }

    public static int SetUsePremulAlphaConvertLoad(int useFlag)
    {
        return NativeMethods.Native_1671(useFlag);
    }

    public static int GetUsePremulAlphaConvertLoad()
    {
        return NativeMethods.Native_1672();
    }

    public static int SetUseConvertNormalFormatLoad(int useFlag)
    {
        return NativeMethods.Native_1673(useFlag);
    }

    public static int GetUseConvertNormalFormatLoad()
    {
        return NativeMethods.Native_1674();
    }

    public static int CreateBaseImage([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nint fileImage, int fileImageSize, int dataType, nint baseImage, int reverseFlag)
    {
        return NativeMethods.Native_1675(fileName, fileImage, fileImageSize, dataType, baseImage, reverseFlag);
    }

    public static int CreateBaseImageWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, nint fileImage, int fileImageSize, int dataType, nint baseImage, int reverseFlag)
    {
        return NativeMethods.Native_1676(fileName, fileNameLength, fileImage, fileImageSize, dataType, baseImage, reverseFlag);
    }

    public static int CreateGraphImage([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nint dataImage, int dataImageSize, int dataImageType, nint graphImage, int reverseFlag)
    {
        return NativeMethods.Native_1677(fileName, dataImage, dataImageSize, dataImageType, graphImage, reverseFlag);
    }

    public static int CreateBaseImageToFile([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nint baseImage, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_1678(fileName, baseImage, reverseFlag);
    }

    public static int CreateBaseImageToFileWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, nint baseImage, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_1679(fileName, fileNameLength, baseImage, reverseFlag);
    }

    public static int CreateBaseImageToMem(nint fileImage, int fileImageSize, nint baseImage, int reverseFlag = FALSE)
    {
        return NativeMethods.Native_1680(fileImage, fileImageSize, baseImage, reverseFlag);
    }

    public static int CreateARGBF32ColorBaseImage(int sizeX, int sizeY, nint baseImage)
    {
        return NativeMethods.Native_1681(sizeX, sizeY, baseImage);
    }

    public static int CreateARGBF16ColorBaseImage(int sizeX, int sizeY, nint baseImage)
    {
        return NativeMethods.Native_1682(sizeX, sizeY, baseImage);
    }

    public static int CreateXRGB8ColorBaseImage(int sizeX, int sizeY, nint baseImage)
    {
        return NativeMethods.Native_1683(sizeX, sizeY, baseImage);
    }

    public static int CreateARGB8ColorBaseImage(int sizeX, int sizeY, nint baseImage)
    {
        return NativeMethods.Native_1684(sizeX, sizeY, baseImage);
    }

    public static int CreateRGBA8ColorBaseImage(int sizeX, int sizeY, nint baseImage)
    {
        return NativeMethods.Native_1685(sizeX, sizeY, baseImage);
    }

    public static int CreateABGR8ColorBaseImage(int sizeX, int sizeY, nint baseImage)
    {
        return NativeMethods.Native_1686(sizeX, sizeY, baseImage);
    }

    public static int CreateBGRA8ColorBaseImage(int sizeX, int sizeY, nint baseImage)
    {
        return NativeMethods.Native_1687(sizeX, sizeY, baseImage);
    }

    public static int CreateARGB4ColorBaseImage(int sizeX, int sizeY, nint baseImage)
    {
        return NativeMethods.Native_1688(sizeX, sizeY, baseImage);
    }

    public static int CreateA1R5G5B5ColorBaseImage(int sizeX, int sizeY, nint baseImage)
    {
        return NativeMethods.Native_1689(sizeX, sizeY, baseImage);
    }

    public static int CreateX1R5G5B5ColorBaseImage(int sizeX, int sizeY, nint baseImage)
    {
        return NativeMethods.Native_1690(sizeX, sizeY, baseImage);
    }

    public static int CreateR5G5B5A1ColorBaseImage(int sizeX, int sizeY, nint baseImage)
    {
        return NativeMethods.Native_1691(sizeX, sizeY, baseImage);
    }

    public static int CreateR5G6B5ColorBaseImage(int sizeX, int sizeY, nint baseImage)
    {
        return NativeMethods.Native_1692(sizeX, sizeY, baseImage);
    }

    public static int CreateRGB8ColorBaseImage(int sizeX, int sizeY, nint baseImage)
    {
        return NativeMethods.Native_1693(sizeX, sizeY, baseImage);
    }

    public static int CreatePAL8ColorBaseImage(int sizeX, int sizeY, nint baseImage, int useAlpha = FALSE)
    {
        return NativeMethods.Native_1694(sizeX, sizeY, baseImage, useAlpha);
    }

    public static int CreateColorDataBaseImage(int sizeX, int sizeY, nint colorData, nint baseImage)
    {
        return NativeMethods.Native_1695(sizeX, sizeY, colorData, baseImage);
    }

    public static int GetBaseImageGraphDataSize(nint baseImage)
    {
        return NativeMethods.Native_1696(baseImage);
    }

    public static int DerivationBaseImage(nint baseImage, int x1, int y1, int x2, int y2, nint newBaseImage)
    {
        return NativeMethods.Native_1697(baseImage, x1, y1, x2, y2, newBaseImage);
    }

    public static int ReleaseBaseImage(nint baseImage)
    {
        return NativeMethods.Native_1698(baseImage);
    }

    public static int ReleaseGraphImage(nint graphImage)
    {
        return NativeMethods.Native_1699(graphImage);
    }

    public static int ConvertNormalFormatBaseImage(nint baseImage, int releaseOrigGraphData = TRUE)
    {
        return NativeMethods.Native_1700(baseImage, releaseOrigGraphData);
    }

    public static int ConvertPremulAlphaBaseImage(nint baseImage)
    {
        return NativeMethods.Native_1701(baseImage);
    }

    public static int ConvertInterpAlphaBaseImage(nint baseImage)
    {
        return NativeMethods.Native_1702(baseImage);
    }

    public static int GetDrawScreenBaseImage(int x1, int y1, int x2, int y2, nint baseImage)
    {
        return NativeMethods.Native_1703(x1, y1, x2, y2, baseImage);
    }

    public static int GetDrawScreenBaseImageDestPos(int x1, int y1, int x2, int y2, nint baseImage, int destX, int destY)
    {
        return NativeMethods.Native_1704(x1, y1, x2, y2, baseImage, destX, destY);
    }

    public static int FillBaseImage(nint baseImage, int r, int g, int b, int a)
    {
        return NativeMethods.Native_1705(baseImage, r, g, b, a);
    }

    public static int FillRectBaseImage(nint baseImage, int x, int y, int w, int h, int r, int g, int b, int a)
    {
        return NativeMethods.Native_1706(baseImage, x, y, w, h, r, g, b, a);
    }

    public static int ClearRectBaseImage(nint baseImage, int x, int y, int w, int h)
    {
        return NativeMethods.Native_1707(baseImage, x, y, w, h);
    }

    public static int GetPaletteBaseImage(nint baseImage, int paletteNo, nint r, nint g, nint b, nint a)
    {
        return NativeMethods.Native_1708(baseImage, paletteNo, r, g, b, a);
    }

    public static int SetPaletteBaseImage(nint baseImage, int paletteNo, int r, int g, int b, int a)
    {
        return NativeMethods.Native_1709(baseImage, paletteNo, r, g, b, a);
    }

    public static int SetPixelPalCodeBaseImage(nint baseImage, int x, int y, int palNo)
    {
        return NativeMethods.Native_1710(baseImage, x, y, palNo);
    }

    public static int GetPixelPalCodeBaseImage(nint baseImage, int x, int y)
    {
        return NativeMethods.Native_1711(baseImage, x, y);
    }

    public static int SetPixelBaseImage(nint baseImage, int x, int y, int r, int g, int b, int a)
    {
        return NativeMethods.Native_1712(baseImage, x, y, r, g, b, a);
    }

    public static int SetPixelBaseImageF(nint baseImage, int x, int y, float r, float g, float b, float a)
    {
        return NativeMethods.Native_1713(baseImage, x, y, r, g, b, a);
    }

    public static int GetPixelBaseImage(nint baseImage, int x, int y, nint r, nint g, nint b, nint a)
    {
        return NativeMethods.Native_1714(baseImage, x, y, r, g, b, a);
    }

    public static int GetPixelBaseImageF(nint baseImage, int x, int y, nint r, nint g, nint b, nint a)
    {
        return NativeMethods.Native_1715(baseImage, x, y, r, g, b, a);
    }

    public static int DrawLineBaseImage(nint baseImage, int x1, int y1, int x2, int y2, int r, int g, int b, int a)
    {
        return NativeMethods.Native_1716(baseImage, x1, y1, x2, y2, r, g, b, a);
    }

    public static int DrawCircleBaseImage(nint baseImage, int x, int y, int radius, int r, int g, int b, int a, int fillFlag = TRUE)
    {
        return NativeMethods.Native_1717(baseImage, x, y, radius, r, g, b, a, fillFlag);
    }

    public static int BltBaseImage(int srcX, int srcY, int srcSizeX, int srcSizeY, int destX, int destY, nint srcBaseImage, nint destBaseImage)
    {
        return NativeMethods.Native_1718(srcX, srcY, srcSizeX, srcSizeY, destX, destY, srcBaseImage, destBaseImage);
    }

    public static int BltBaseImage(int destX, int destY, nint srcBaseImage, nint destBaseImage)
    {
        return NativeMethods.Native_1719(destX, destY, srcBaseImage, destBaseImage);
    }

    public static int BltBaseImage2(int destX, int destY, nint srcBaseImage, nint destBaseImage)
    {
        return NativeMethods.Native_1720(destX, destY, srcBaseImage, destBaseImage);
    }

    public static int BltBaseImageWithTransColor(int srcX, int srcY, int srcSizeX, int srcSizeY, int destX, int destY, nint srcBaseImage, nint destBaseImage, int tr, int tg, int tb, int ta)
    {
        return NativeMethods.Native_1721(srcX, srcY, srcSizeX, srcSizeY, destX, destY, srcBaseImage, destBaseImage, tr, tg, tb, ta);
    }

    public static int BltBaseImageWithAlphaBlend(int srcX, int srcY, int srcSizeX, int srcSizeY, int destX, int destY, nint srcBaseImage, nint destBaseImage, int opacity = 255)
    {
        return NativeMethods.Native_1722(srcX, srcY, srcSizeX, srcSizeY, destX, destY, srcBaseImage, destBaseImage, opacity);
    }

    public static int ReverseBaseImageH(nint baseImage)
    {
        return NativeMethods.Native_1723(baseImage);
    }

    public static int ReverseBaseImageV(nint baseImage)
    {
        return NativeMethods.Native_1724(baseImage);
    }

    public static int ReverseBaseImage(nint baseImage)
    {
        return NativeMethods.Native_1725(baseImage);
    }

    public static int CheckPixelAlphaBaseImage(nint baseImage)
    {
        return NativeMethods.Native_1726(baseImage);
    }

    public static int GetBaseImageUseMaxPaletteNo(nint baseImage)
    {
        return NativeMethods.Native_1727(baseImage);
    }

    public static int ReadJpegExif([MarshalAs(UnmanagedType.LPWStr)] string? jpegFilePath, nint exifBuffer_Array, nuint exifBufferSize)
    {
        return NativeMethods.Native_1728(jpegFilePath, exifBuffer_Array, exifBufferSize);
    }

    public static int ReadJpegExifWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? jpegFilePath, nuint jpegFilePathLength, nint exifBuffer_Array, nuint exifBufferSize)
    {
        return NativeMethods.Native_1729(jpegFilePath, jpegFilePathLength, exifBuffer_Array, exifBufferSize);
    }

    public static int SaveBaseImageToBmp([MarshalAs(UnmanagedType.LPWStr)] string? filePath, nint baseImage)
    {
        return NativeMethods.Native_1730(filePath, baseImage);
    }

    public static int SaveBaseImageToBmpWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? filePath, nuint filePathLength, nint baseImage)
    {
        return NativeMethods.Native_1731(filePath, filePathLength, baseImage);
    }

    public static int SaveBaseImageToDds([MarshalAs(UnmanagedType.LPWStr)] string? filePath, nint baseImage)
    {
        return NativeMethods.Native_1732(filePath, baseImage);
    }

    public static int SaveBaseImageToDdsWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? filePath, nuint filePathLength, nint baseImage)
    {
        return NativeMethods.Native_1733(filePath, filePathLength, baseImage);
    }

    public static int SaveBaseImageToPng([MarshalAs(UnmanagedType.LPWStr)] string? filePath, nint baseImage, int compressionLevel)
    {
        return NativeMethods.Native_1734(filePath, baseImage, compressionLevel);
    }

    public static int SaveBaseImageToPngWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? filePath, nuint filePathLength, nint baseImage, int compressionLevel)
    {
        return NativeMethods.Native_1735(filePath, filePathLength, baseImage, compressionLevel);
    }

    public static int SaveBaseImageToJpeg([MarshalAs(UnmanagedType.LPWStr)] string? filePath, nint baseImage, int quality, int sample2x1)
    {
        return NativeMethods.Native_1736(filePath, baseImage, quality, sample2x1);
    }

    public static int SaveBaseImageToJpegWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? filePath, nuint filePathLength, nint baseImage, int quality, int sample2x1)
    {
        return NativeMethods.Native_1737(filePath, filePathLength, baseImage, quality, sample2x1);
    }

    public static int DrawBaseImage(int x, int y, nint baseImage)
    {
        return NativeMethods.Native_1738(x, y, baseImage);
    }

    public static int GraphColorMatchBltVer2(nint destGraphData, int destPitch, nint destColorData, nint srcGraphData, int srcPitch, nint srcColorData, nint alphaMask, int alphaPitch, nint alphaColorData, POINT destPoint, nint srcRect, int reverseFlag, int transColorAlphaTestFlag, uint transColor, int imageShavedMode, int alphaOnlyFlag = FALSE, int redIsAlphaFlag = FALSE, int transColorNoMoveFlag = FALSE, int pal8ColorMatch = FALSE)
    {
        return NativeMethods.Native_1739(destGraphData, destPitch, destColorData, srcGraphData, srcPitch, srcColorData, alphaMask, alphaPitch, alphaColorData, destPoint, srcRect, reverseFlag, transColorAlphaTestFlag, transColor, imageShavedMode, alphaOnlyFlag, redIsAlphaFlag, transColorNoMoveFlag, pal8ColorMatch);
    }

    public static COLOR_F GetColorF(float red, float green, float blue, float alpha)
    {
        return NativeMethods.Native_1740(red, green, blue, alpha);
    }

    public static COLOR_U8 GetColorU8(int red, int green, int blue, int alpha)
    {
        return NativeMethods.Native_1741(red, green, blue, alpha);
    }

    public static uint GetColor(int red, int green, int blue)
    {
        return NativeMethods.Native_1742(red, green, blue);
    }

    public static int GetColor2(uint color, nint red, nint green, nint blue)
    {
        return NativeMethods.Native_1743(color, red, green, blue);
    }

    public static uint GetColor3(nint colorData, int red, int green, int blue, int alpha = 255)
    {
        return NativeMethods.Native_1744(colorData, red, green, blue, alpha);
    }

    public static uint GetColor4(nint destColorData, nint srcColorData, uint srcColor)
    {
        return NativeMethods.Native_1745(destColorData, srcColorData, srcColor);
    }

    public static int GetColor5(nint colorData, uint color, nint red, nint green, nint blue, nint alpha = 0)
    {
        return NativeMethods.Native_1746(colorData, color, red, green, blue, alpha);
    }

    public static int CreatePaletteColorData(nint colorDataBuf)
    {
        return NativeMethods.Native_1747(colorDataBuf);
    }

    public static int CreateARGBF32ColorData(nint colorDataBuf)
    {
        return NativeMethods.Native_1748(colorDataBuf);
    }

    public static int CreateARGBF16ColorData(nint colorDataBuf)
    {
        return NativeMethods.Native_1749(colorDataBuf);
    }

    public static int CreateXRGB8ColorData(nint colorDataBuf)
    {
        return NativeMethods.Native_1750(colorDataBuf);
    }

    public static int CreateARGB8ColorData(nint colorDataBuf)
    {
        return NativeMethods.Native_1751(colorDataBuf);
    }

    public static int CreateRGBA8ColorData(nint colorDataBuf)
    {
        return NativeMethods.Native_1752(colorDataBuf);
    }

    public static int CreateABGR8ColorData(nint colorDataBuf)
    {
        return NativeMethods.Native_1753(colorDataBuf);
    }

    public static int CreateBGRA8ColorData(nint colorDataBuf)
    {
        return NativeMethods.Native_1754(colorDataBuf);
    }

    public static int CreateBGR8ColorData(nint colorDataBuf)
    {
        return NativeMethods.Native_1755(colorDataBuf);
    }

    public static int CreateARGB4ColorData(nint colorDataBuf)
    {
        return NativeMethods.Native_1756(colorDataBuf);
    }

    public static int CreateA1R5G5B5ColorData(nint colorDataBuf)
    {
        return NativeMethods.Native_1757(colorDataBuf);
    }

    public static int CreateX1R5G5B5ColorData(nint colorDataBuf)
    {
        return NativeMethods.Native_1758(colorDataBuf);
    }

    public static int CreateR5G5B5A1ColorData(nint colorDataBuf)
    {
        return NativeMethods.Native_1759(colorDataBuf);
    }

    public static int CreateR5G6B5ColorData(nint colorDataBuf)
    {
        return NativeMethods.Native_1760(colorDataBuf);
    }

    public static int CreateFullColorData(nint colorDataBuf)
    {
        return NativeMethods.Native_1761(colorDataBuf);
    }

    public static int CreateGrayColorData(nint colorDataBuf)
    {
        return NativeMethods.Native_1762(colorDataBuf);
    }

    public static int CreatePal8ColorData(nint colorDataBuf, int useAlpha = FALSE)
    {
        return NativeMethods.Native_1763(colorDataBuf, useAlpha);
    }

    public static int CreateColorData(nint colorDataBuf, int colorBitDepth, uint redMask, uint greenMask, uint blueMask, uint alphaMask, int channelNum = 0, int channelBitDepth = 0, int floatTypeFlag = FALSE)
    {
        return NativeMethods.Native_1764(colorDataBuf, colorBitDepth, redMask, greenMask, blueMask, alphaMask, channelNum, channelBitDepth, floatTypeFlag);
    }

    public static void SetColorDataNoneMask(nint colorData)
    {
        NativeMethods.Native_1765(colorData);
    }

    public static int CmpColorData(nint colorData1, nint colorData2)
    {
        return NativeMethods.Native_1766(colorData1, colorData2);
    }

    public static int InitSoftImage()
    {
        return NativeMethods.Native_1767();
    }

    public static int LoadSoftImage([MarshalAs(UnmanagedType.LPWStr)] string? fileName)
    {
        return NativeMethods.Native_1768(fileName);
    }

    public static int LoadSoftImageWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength)
    {
        return NativeMethods.Native_1769(fileName, fileNameLength);
    }

    public static int LoadARGB8ColorSoftImage([MarshalAs(UnmanagedType.LPWStr)] string? fileName)
    {
        return NativeMethods.Native_1770(fileName);
    }

    public static int LoadARGB8ColorSoftImageWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength)
    {
        return NativeMethods.Native_1771(fileName, fileNameLength);
    }

    public static int LoadXRGB8ColorSoftImage([MarshalAs(UnmanagedType.LPWStr)] string? fileName)
    {
        return NativeMethods.Native_1772(fileName);
    }

    public static int LoadXRGB8ColorSoftImageWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength)
    {
        return NativeMethods.Native_1773(fileName, fileNameLength);
    }

    public static int LoadSoftImageToMem(nint fileImage, int fileImageSize)
    {
        return NativeMethods.Native_1774(fileImage, fileImageSize);
    }

    public static int LoadARGB8ColorSoftImageToMem(nint fileImage, int fileImageSize)
    {
        return NativeMethods.Native_1775(fileImage, fileImageSize);
    }

    public static int LoadXRGB8ColorSoftImageToMem(nint fileImage, int fileImageSize)
    {
        return NativeMethods.Native_1776(fileImage, fileImageSize);
    }

    public static int MakeSoftImage(int sizeX, int sizeY)
    {
        return NativeMethods.Native_1777(sizeX, sizeY);
    }

    public static int MakeARGBF32ColorSoftImage(int sizeX, int sizeY)
    {
        return NativeMethods.Native_1778(sizeX, sizeY);
    }

    public static int MakeARGBF16ColorSoftImage(int sizeX, int sizeY)
    {
        return NativeMethods.Native_1779(sizeX, sizeY);
    }

    public static int MakeXRGB8ColorSoftImage(int sizeX, int sizeY)
    {
        return NativeMethods.Native_1780(sizeX, sizeY);
    }

    public static int MakeARGB8ColorSoftImage(int sizeX, int sizeY)
    {
        return NativeMethods.Native_1781(sizeX, sizeY);
    }

    public static int MakeRGBA8ColorSoftImage(int sizeX, int sizeY)
    {
        return NativeMethods.Native_1782(sizeX, sizeY);
    }

    public static int MakeABGR8ColorSoftImage(int sizeX, int sizeY)
    {
        return NativeMethods.Native_1783(sizeX, sizeY);
    }

    public static int MakeBGRA8ColorSoftImage(int sizeX, int sizeY)
    {
        return NativeMethods.Native_1784(sizeX, sizeY);
    }

    public static int MakeARGB4ColorSoftImage(int sizeX, int sizeY)
    {
        return NativeMethods.Native_1785(sizeX, sizeY);
    }

    public static int MakeA1R5G5B5ColorSoftImage(int sizeX, int sizeY)
    {
        return NativeMethods.Native_1786(sizeX, sizeY);
    }

    public static int MakeX1R5G5B5ColorSoftImage(int sizeX, int sizeY)
    {
        return NativeMethods.Native_1787(sizeX, sizeY);
    }

    public static int MakeR5G5B5A1ColorSoftImage(int sizeX, int sizeY)
    {
        return NativeMethods.Native_1788(sizeX, sizeY);
    }

    public static int MakeR5G6B5ColorSoftImage(int sizeX, int sizeY)
    {
        return NativeMethods.Native_1789(sizeX, sizeY);
    }

    public static int MakeRGB8ColorSoftImage(int sizeX, int sizeY)
    {
        return NativeMethods.Native_1790(sizeX, sizeY);
    }

    public static int MakePAL8ColorSoftImage(int sizeX, int sizeY, int useAlpha = FALSE)
    {
        return NativeMethods.Native_1791(sizeX, sizeY, useAlpha);
    }

    public static int MakeColorDataSoftImage(int sizeX, int sizeY, nint colorData)
    {
        return NativeMethods.Native_1792(sizeX, sizeY, colorData);
    }

    public static int DeleteSoftImage(int sIHandle)
    {
        return NativeMethods.Native_1793(sIHandle);
    }

    public static int GetSoftImageSize(int sIHandle, nint width, nint height)
    {
        return NativeMethods.Native_1794(sIHandle, width, height);
    }

    public static int CheckPaletteSoftImage(int sIHandle)
    {
        return NativeMethods.Native_1795(sIHandle);
    }

    public static int CheckAlphaSoftImage(int sIHandle)
    {
        return NativeMethods.Native_1796(sIHandle);
    }

    public static int CheckPixelAlphaSoftImage(int sIHandle)
    {
        return NativeMethods.Native_1797(sIHandle);
    }

    public static int GetDrawScreenSoftImage(int x1, int y1, int x2, int y2, int sIHandle)
    {
        return NativeMethods.Native_1798(x1, y1, x2, y2, sIHandle);
    }

    public static int GetDrawScreenSoftImageDestPos(int x1, int y1, int x2, int y2, int sIHandle, int destX, int destY)
    {
        return NativeMethods.Native_1799(x1, y1, x2, y2, sIHandle, destX, destY);
    }

    public static int FillSoftImage(int sIHandle, int r, int g, int b, int a)
    {
        return NativeMethods.Native_1800(sIHandle, r, g, b, a);
    }

    public static int ClearRectSoftImage(int sIHandle, int x, int y, int w, int h)
    {
        return NativeMethods.Native_1801(sIHandle, x, y, w, h);
    }

    public static int GetPaletteSoftImage(int sIHandle, int paletteNo, nint r, nint g, nint b, nint a)
    {
        return NativeMethods.Native_1802(sIHandle, paletteNo, r, g, b, a);
    }

    public static int SetPaletteSoftImage(int sIHandle, int paletteNo, int r, int g, int b, int a)
    {
        return NativeMethods.Native_1803(sIHandle, paletteNo, r, g, b, a);
    }

    public static int DrawPixelPalCodeSoftImage(int sIHandle, int x, int y, int palNo)
    {
        return NativeMethods.Native_1804(sIHandle, x, y, palNo);
    }

    public static int GetPixelPalCodeSoftImage(int sIHandle, int x, int y)
    {
        return NativeMethods.Native_1805(sIHandle, x, y);
    }

    public static nint GetImageAddressSoftImage(int sIHandle)
    {
        return NativeMethods.Native_1806(sIHandle);
    }

    public static int GetPitchSoftImage(int sIHandle)
    {
        return NativeMethods.Native_1807(sIHandle);
    }

    public static int DrawPixelSoftImage(int sIHandle, int x, int y, int r, int g, int b, int a)
    {
        return NativeMethods.Native_1808(sIHandle, x, y, r, g, b, a);
    }

    public static int DrawPixelSoftImageF(int sIHandle, int x, int y, float r, float g, float b, float a)
    {
        return NativeMethods.Native_1809(sIHandle, x, y, r, g, b, a);
    }

    public static void DrawPixelSoftImage_Unsafe_XRGB8(int sIHandle, int x, int y, int r, int g, int b)
    {
        NativeMethods.Native_1810(sIHandle, x, y, r, g, b);
    }

    public static void DrawPixelSoftImage_Unsafe_ARGB8(int sIHandle, int x, int y, int r, int g, int b, int a)
    {
        NativeMethods.Native_1811(sIHandle, x, y, r, g, b, a);
    }

    public static int GetPixelSoftImage(int sIHandle, int x, int y, nint r, nint g, nint b, nint a)
    {
        return NativeMethods.Native_1812(sIHandle, x, y, r, g, b, a);
    }

    public static int GetPixelSoftImageF(int sIHandle, int x, int y, nint r, nint g, nint b, nint a)
    {
        return NativeMethods.Native_1813(sIHandle, x, y, r, g, b, a);
    }

    public static void GetPixelSoftImage_Unsafe_XRGB8(int sIHandle, int x, int y, nint r, nint g, nint b)
    {
        NativeMethods.Native_1814(sIHandle, x, y, r, g, b);
    }

    public static void GetPixelSoftImage_Unsafe_ARGB8(int sIHandle, int x, int y, nint r, nint g, nint b, nint a)
    {
        NativeMethods.Native_1815(sIHandle, x, y, r, g, b, a);
    }

    public static int DrawLineSoftImage(int sIHandle, int x1, int y1, int x2, int y2, int r, int g, int b, int a)
    {
        return NativeMethods.Native_1816(sIHandle, x1, y1, x2, y2, r, g, b, a);
    }

    public static int DrawCircleSoftImage(int sIHandle, int x, int y, int radius, int r, int g, int b, int a, int fillFlag = TRUE)
    {
        return NativeMethods.Native_1817(sIHandle, x, y, radius, r, g, b, a, fillFlag);
    }

    public static int BltSoftImage(int srcX, int srcY, int srcSizeX, int srcSizeY, int srcSIHandle, int destX, int destY, int destSIHandle)
    {
        return NativeMethods.Native_1818(srcX, srcY, srcSizeX, srcSizeY, srcSIHandle, destX, destY, destSIHandle);
    }

    public static int BltSoftImageWithTransColor(int srcX, int srcY, int srcSizeX, int srcSizeY, int srcSIHandle, int destX, int destY, int destSIHandle, int tr, int tg, int tb, int ta)
    {
        return NativeMethods.Native_1819(srcX, srcY, srcSizeX, srcSizeY, srcSIHandle, destX, destY, destSIHandle, tr, tg, tb, ta);
    }

    public static int BltSoftImageWithAlphaBlend(int srcX, int srcY, int srcSizeX, int srcSizeY, int srcSIHandle, int destX, int destY, int destSIHandle, int opacity = 255)
    {
        return NativeMethods.Native_1820(srcX, srcY, srcSizeX, srcSizeY, srcSIHandle, destX, destY, destSIHandle, opacity);
    }

    public static int ReverseSoftImageH(int sIHandle)
    {
        return NativeMethods.Native_1821(sIHandle);
    }

    public static int ReverseSoftImageV(int sIHandle)
    {
        return NativeMethods.Native_1822(sIHandle);
    }

    public static int ReverseSoftImage(int sIHandle)
    {
        return NativeMethods.Native_1823(sIHandle);
    }

    public static int ConvertPremulAlphaSoftImage(int sIHandle)
    {
        return NativeMethods.Native_1824(sIHandle);
    }

    public static int ConvertInterpAlphaSoftImage(int sIHandle)
    {
        return NativeMethods.Native_1825(sIHandle);
    }

    public static int BltStringSoftImage(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? strData, int destSIHandle, int destEdgeSIHandle = -1, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1826(x, y, strData, destSIHandle, destEdgeSIHandle, verticalFlag);
    }

    public static int BltStringSoftImageWithStrLen(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? strData, nuint strDataLength, int destSIHandle, int destEdgeSIHandle = -1, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1827(x, y, strData, strDataLength, destSIHandle, destEdgeSIHandle, verticalFlag);
    }

    public static int BltStringSoftImageToHandle(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? strData, int destSIHandle, int destEdgeSIHandle, int fontHandle, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1828(x, y, strData, destSIHandle, destEdgeSIHandle, fontHandle, verticalFlag);
    }

    public static int BltStringSoftImageToHandleWithStrLen(int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string? strData, nuint strDataLength, int destSIHandle, int destEdgeSIHandle, int fontHandle, int verticalFlag = FALSE)
    {
        return NativeMethods.Native_1829(x, y, strData, strDataLength, destSIHandle, destEdgeSIHandle, fontHandle, verticalFlag);
    }

    public static int DrawSoftImage(int x, int y, int sIHandle)
    {
        return NativeMethods.Native_1830(x, y, sIHandle);
    }

    public static int SaveSoftImageToBmp([MarshalAs(UnmanagedType.LPWStr)] string? filePath, int sIHandle)
    {
        return NativeMethods.Native_1831(filePath, sIHandle);
    }

    public static int SaveSoftImageToBmpWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? filePath, nuint filePathLength, int sIHandle)
    {
        return NativeMethods.Native_1832(filePath, filePathLength, sIHandle);
    }

    public static int SaveSoftImageToDds([MarshalAs(UnmanagedType.LPWStr)] string? filePath, int sIHandle)
    {
        return NativeMethods.Native_1833(filePath, sIHandle);
    }

    public static int SaveSoftImageToDdsWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? filePath, nuint filePathLength, int sIHandle)
    {
        return NativeMethods.Native_1834(filePath, filePathLength, sIHandle);
    }

    public static int SaveSoftImageToPng([MarshalAs(UnmanagedType.LPWStr)] string? filePath, int sIHandle, int compressionLevel)
    {
        return NativeMethods.Native_1835(filePath, sIHandle, compressionLevel);
    }

    public static int SaveSoftImageToPngWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? filePath, nuint filePathLength, int sIHandle, int compressionLevel)
    {
        return NativeMethods.Native_1836(filePath, filePathLength, sIHandle, compressionLevel);
    }

    public static int SaveSoftImageToJpeg([MarshalAs(UnmanagedType.LPWStr)] string? filePath, int sIHandle, int quality, int sample2x1)
    {
        return NativeMethods.Native_1837(filePath, sIHandle, quality, sample2x1);
    }

    public static int SaveSoftImageToJpegWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? filePath, nuint filePathLength, int sIHandle, int quality, int sample2x1)
    {
        return NativeMethods.Native_1838(filePath, filePathLength, sIHandle, quality, sample2x1);
    }

    public static int InitSoundMem()
    {
        return NativeMethods.Native_1839();
    }

    public static int AddSoundData(int handle = -1)
    {
        return NativeMethods.Native_1840(handle);
    }

    public static int AddStreamSoundMem(nint stream, int loopNum, int soundHandle, int streamDataType, nint canStreamCloseFlag, int unionHandle = -1)
    {
        return NativeMethods.Native_1841(stream, loopNum, soundHandle, streamDataType, canStreamCloseFlag, unionHandle);
    }

    public static int AddStreamSoundMemToMem(nint fileImage, nuint fileImageSize, int loopNum, int soundHandle, int streamDataType, int unionHandle = -1)
    {
        return NativeMethods.Native_1842(fileImage, fileImageSize, loopNum, soundHandle, streamDataType, unionHandle);
    }

    public static int AddStreamSoundMemToFile([MarshalAs(UnmanagedType.LPWStr)] string? waveFile, int loopNum, int soundHandle, int streamDataType, int unionHandle = -1)
    {
        return NativeMethods.Native_1843(waveFile, loopNum, soundHandle, streamDataType, unionHandle);
    }

    public static int AddStreamSoundMemToFileWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? waveFile, nuint waveFilePathLength, int loopNum, int soundHandle, int streamDataType, int unionHandle = -1)
    {
        return NativeMethods.Native_1844(waveFile, waveFilePathLength, loopNum, soundHandle, streamDataType, unionHandle);
    }

    public static int SetupStreamSoundMem(int soundHandle)
    {
        return NativeMethods.Native_1845(soundHandle);
    }

    public static int PlayStreamSoundMem(int soundHandle, int playType = DX_PLAYTYPE_LOOP, int topPositionFlag = TRUE)
    {
        return NativeMethods.Native_1846(soundHandle, playType, topPositionFlag);
    }

    public static int CheckStreamSoundMem(int soundHandle)
    {
        return NativeMethods.Native_1847(soundHandle);
    }

    public static int StopStreamSoundMem(int soundHandle, int isNextLoopEnd = FALSE)
    {
        return NativeMethods.Native_1848(soundHandle, isNextLoopEnd);
    }

    public static int SetStreamSoundCurrentPosition(long byteValue, int soundHandle)
    {
        return NativeMethods.Native_1849(byteValue, soundHandle);
    }

    public static long GetStreamSoundCurrentPosition(int soundHandle)
    {
        return NativeMethods.Native_1850(soundHandle);
    }

    public static int SetStreamSoundCurrentTime(long time, int soundHandle)
    {
        return NativeMethods.Native_1851(time, soundHandle);
    }

    public static long GetStreamSoundCurrentTime(int soundHandle)
    {
        return NativeMethods.Native_1852(soundHandle);
    }

    public static int ProcessStreamSoundMem(int soundHandle)
    {
        return NativeMethods.Native_1853(soundHandle);
    }

    public static int ProcessStreamSoundMemAll()
    {
        return NativeMethods.Native_1854();
    }

    public static int LoadSoundMem2([MarshalAs(UnmanagedType.LPWStr)] string? fileName1, [MarshalAs(UnmanagedType.LPWStr)] string? fileName2)
    {
        return NativeMethods.Native_1855(fileName1, fileName2);
    }

    public static int LoadSoundMem2WithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName1, nuint fileName1Length, [MarshalAs(UnmanagedType.LPWStr)] string? fileName2, nuint fileName2Length)
    {
        return NativeMethods.Native_1856(fileName1, fileName1Length, fileName2, fileName2Length);
    }

    public static int LoadBGM([MarshalAs(UnmanagedType.LPWStr)] string? fileName)
    {
        return NativeMethods.Native_1857(fileName);
    }

    public static int LoadBGMWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength)
    {
        return NativeMethods.Native_1858(fileName, fileNameLength);
    }

    public static int LoadSoundMemBase([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int bufferNum, int unionHandle = -1)
    {
        return NativeMethods.Native_1859(fileName, bufferNum, unionHandle);
    }

    public static int LoadSoundMemBaseWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int bufferNum, int unionHandle = -1)
    {
        return NativeMethods.Native_1860(fileName, fileNameLength, bufferNum, unionHandle);
    }

    public static int LoadSoundMem([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int bufferNum = 3, int unionHandle = -1)
    {
        return NativeMethods.Native_1861(fileName, bufferNum, unionHandle);
    }

    public static int LoadSoundMemWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int bufferNum = 3, int unionHandle = -1)
    {
        return NativeMethods.Native_1862(fileName, fileNameLength, bufferNum, unionHandle);
    }

    public static int LoadSoundMemToBufNumSitei([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int bufferNum)
    {
        return NativeMethods.Native_1863(fileName, bufferNum);
    }

    public static int LoadSoundMemToBufNumSiteiWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int bufferNum)
    {
        return NativeMethods.Native_1864(fileName, fileNameLength, bufferNum);
    }

    public static int DuplicateSoundMem(int srcSoundHandle, int bufferNum = 3)
    {
        return NativeMethods.Native_1865(srcSoundHandle, bufferNum);
    }

    public static int LoadSoundMemByMemImageBase(nint fileImage, nuint fileImageSize, int bufferNum, int unionHandle = -1)
    {
        return NativeMethods.Native_1866(fileImage, fileImageSize, bufferNum, unionHandle);
    }

    public static int LoadSoundMemByMemImage(nint fileImage, nuint fileImageSize, int bufferNum = 3, int unionHandle = -1)
    {
        return NativeMethods.Native_1867(fileImage, fileImageSize, bufferNum, unionHandle);
    }

    public static int LoadSoundMemByMemImage2(nint waveImage, nuint waveImageSize, nint waveFormat, nuint waveHeaderSize)
    {
        return NativeMethods.Native_1868(waveImage, waveImageSize, waveFormat, waveHeaderSize);
    }

    public static int LoadSoundMemByMemImageToBufNumSitei(nint fileImage, nuint fileImageSize, int bufferNum)
    {
        return NativeMethods.Native_1869(fileImage, fileImageSize, bufferNum);
    }

    public static int LoadSoundMem2ByMemImage(nint fileImage1, nuint fileImageSize1, nint fileImage2, nuint fileImageSize2)
    {
        return NativeMethods.Native_1870(fileImage1, fileImageSize1, fileImage2, fileImageSize2);
    }

    public static int LoadSoundMemFromSoftSound(int softSoundHandle, int bufferNum = 3)
    {
        return NativeMethods.Native_1871(softSoundHandle, bufferNum);
    }

    public static int DeleteSoundMem(int soundHandle)
    {
        return NativeMethods.Native_1872(soundHandle);
    }

    public static int PlaySoundMem(int soundHandle, int playType, int topPositionFlag = TRUE)
    {
        return NativeMethods.Native_1873(soundHandle, playType, topPositionFlag);
    }

    public static int StopSoundMem(int soundHandle, int isNextLoopEnd = FALSE)
    {
        return NativeMethods.Native_1874(soundHandle, isNextLoopEnd);
    }

    public static int CheckSoundMem(int soundHandle)
    {
        return NativeMethods.Native_1875(soundHandle);
    }

    public static int SetPanSoundMem(int panPal, int soundHandle)
    {
        return NativeMethods.Native_1876(panPal, soundHandle);
    }

    public static int ChangePanSoundMem(int panPal, int soundHandle)
    {
        return NativeMethods.Native_1877(panPal, soundHandle);
    }

    public static int GetPanSoundMem(int soundHandle)
    {
        return NativeMethods.Native_1878(soundHandle);
    }

    public static int SetVolumeSoundMem(int volumePal, int soundHandle)
    {
        return NativeMethods.Native_1879(volumePal, soundHandle);
    }

    public static int ChangeVolumeSoundMem(int volumePal, int soundHandle)
    {
        return NativeMethods.Native_1880(volumePal, soundHandle);
    }

    public static int GetVolumeSoundMem(int soundHandle)
    {
        return NativeMethods.Native_1881(soundHandle);
    }

    public static int GetVolumeSoundMem2(int soundHandle)
    {
        return NativeMethods.Native_1882(soundHandle);
    }

    public static int SetChannelVolumeSoundMem(int channel, int volumePal, int soundHandle)
    {
        return NativeMethods.Native_1883(channel, volumePal, soundHandle);
    }

    public static int ChangeChannelVolumeSoundMem(int channel, int volumePal, int soundHandle)
    {
        return NativeMethods.Native_1884(channel, volumePal, soundHandle);
    }

    public static int GetChannelVolumeSoundMem(int channel, int soundHandle)
    {
        return NativeMethods.Native_1885(channel, soundHandle);
    }

    public static int GetChannelVolumeSoundMem2(int channel, int soundHandle)
    {
        return NativeMethods.Native_1886(channel, soundHandle);
    }

    public static int SetFrequencySoundMem(int frequencyPal, int soundHandle)
    {
        return NativeMethods.Native_1887(frequencyPal, soundHandle);
    }

    public static int GetFrequencySoundMem(int soundHandle)
    {
        return NativeMethods.Native_1888(soundHandle);
    }

    public static int ResetFrequencySoundMem(int soundHandle)
    {
        return NativeMethods.Native_1889(soundHandle);
    }

    public static int SetNextPlayPanSoundMem(int panPal, int soundHandle)
    {
        return NativeMethods.Native_1890(panPal, soundHandle);
    }

    public static int ChangeNextPlayPanSoundMem(int panPal, int soundHandle)
    {
        return NativeMethods.Native_1891(panPal, soundHandle);
    }

    public static int SetNextPlayVolumeSoundMem(int volumePal, int soundHandle)
    {
        return NativeMethods.Native_1892(volumePal, soundHandle);
    }

    public static int ChangeNextPlayVolumeSoundMem(int volumePal, int soundHandle)
    {
        return NativeMethods.Native_1893(volumePal, soundHandle);
    }

    public static int SetNextPlayChannelVolumeSoundMem(int channel, int volumePal, int soundHandle)
    {
        return NativeMethods.Native_1894(channel, volumePal, soundHandle);
    }

    public static int ChangeNextPlayChannelVolumeSoundMem(int channel, int volumePal, int soundHandle)
    {
        return NativeMethods.Native_1895(channel, volumePal, soundHandle);
    }

    public static int SetNextPlayFrequencySoundMem(int frequencyPal, int soundHandle)
    {
        return NativeMethods.Native_1896(frequencyPal, soundHandle);
    }

    public static int SetCurrentPositionSoundMem(long samplePosition, int soundHandle)
    {
        return NativeMethods.Native_1897(samplePosition, soundHandle);
    }

    public static long GetCurrentPositionSoundMem(int soundHandle)
    {
        return NativeMethods.Native_1898(soundHandle);
    }

    public static int SetSoundCurrentPosition(long byteValue, int soundHandle)
    {
        return NativeMethods.Native_1899(byteValue, soundHandle);
    }

    public static long GetSoundCurrentPosition(int soundHandle)
    {
        return NativeMethods.Native_1900(soundHandle);
    }

    public static int SetSoundCurrentTime(long time, int soundHandle)
    {
        return NativeMethods.Native_1901(time, soundHandle);
    }

    public static long GetSoundCurrentTime(int soundHandle)
    {
        return NativeMethods.Native_1902(soundHandle);
    }

    public static long GetSoundTotalSample(int soundHandle)
    {
        return NativeMethods.Native_1903(soundHandle);
    }

    public static long GetSoundTotalTime(int soundHandle)
    {
        return NativeMethods.Native_1904(soundHandle);
    }

    public static int SetLoopPosSoundMem(long loopTime, int soundHandle)
    {
        return NativeMethods.Native_1905(loopTime, soundHandle);
    }

    public static int SetLoopTimePosSoundMem(long loopTime, int soundHandle)
    {
        return NativeMethods.Native_1906(loopTime, soundHandle);
    }

    public static int SetLoopSamplePosSoundMem(long loopSamplePosition, int soundHandle)
    {
        return NativeMethods.Native_1907(loopSamplePosition, soundHandle);
    }

    public static int SetLoopStartTimePosSoundMem(long loopStartTime, int soundHandle)
    {
        return NativeMethods.Native_1908(loopStartTime, soundHandle);
    }

    public static int SetLoopStartSamplePosSoundMem(long loopStartSamplePosition, int soundHandle)
    {
        return NativeMethods.Native_1909(loopStartSamplePosition, soundHandle);
    }

    public static int SetLoopAreaTimePosSoundMem(long loopStartTime, long loopEndTime, int soundHandle)
    {
        return NativeMethods.Native_1910(loopStartTime, loopEndTime, soundHandle);
    }

    public static int GetLoopAreaTimePosSoundMem(nint loopStartTime, nint loopEndTime, int soundHandle)
    {
        return NativeMethods.Native_1911(loopStartTime, loopEndTime, soundHandle);
    }

    public static int SetLoopAreaSamplePosSoundMem(long loopStartSamplePosition, long loopEndSamplePosition, int soundHandle)
    {
        return NativeMethods.Native_1912(loopStartSamplePosition, loopEndSamplePosition, soundHandle);
    }

    public static int GetLoopAreaSamplePosSoundMem(nint loopStartSamplePosition, nint loopEndSamplePosition, int soundHandle)
    {
        return NativeMethods.Native_1913(loopStartSamplePosition, loopEndSamplePosition, soundHandle);
    }

    public static int SetPlayFinishDeleteSoundMem(int deleteFlag, int soundHandle)
    {
        return NativeMethods.Native_1914(deleteFlag, soundHandle);
    }

    public static int Set3DReverbParamSoundMem(nint param, int soundHandle)
    {
        return NativeMethods.Native_1915(param, soundHandle);
    }

    public static int Set3DPresetReverbParamSoundMem(int presetNo, int soundHandle)
    {
        return NativeMethods.Native_1916(presetNo, soundHandle);
    }

    public static int Set3DReverbParamSoundMemAll(nint param, int playSoundOnly = FALSE)
    {
        return NativeMethods.Native_1917(param, playSoundOnly);
    }

    public static int Set3DPresetReverbParamSoundMemAll(int presetNo, int playSoundOnly = FALSE)
    {
        return NativeMethods.Native_1918(presetNo, playSoundOnly);
    }

    public static int Get3DReverbParamSoundMem(nint paramBuffer, int soundHandle)
    {
        return NativeMethods.Native_1919(paramBuffer, soundHandle);
    }

    public static int Get3DPresetReverbParamSoundMem(nint paramBuffer, int presetNo)
    {
        return NativeMethods.Native_1920(paramBuffer, presetNo);
    }

    public static int Set3DPositionSoundMem(VECTOR position, int soundHandle)
    {
        return NativeMethods.Native_1921(position, soundHandle);
    }

    public static int Set3DRadiusSoundMem(float radius, int soundHandle)
    {
        return NativeMethods.Native_1922(radius, soundHandle);
    }

    public static int Set3DVelocitySoundMem(VECTOR velocity, int soundHandle)
    {
        return NativeMethods.Native_1923(velocity, soundHandle);
    }

    public static int SetNextPlay3DPositionSoundMem(VECTOR position, int soundHandle)
    {
        return NativeMethods.Native_1924(position, soundHandle);
    }

    public static int SetNextPlay3DRadiusSoundMem(float radius, int soundHandle)
    {
        return NativeMethods.Native_1925(radius, soundHandle);
    }

    public static int SetNextPlay3DVelocitySoundMem(VECTOR velocity, int soundHandle)
    {
        return NativeMethods.Native_1926(velocity, soundHandle);
    }

    public static int GetMP3TagInfo([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nint titleBuffer, nuint titleBufferBytes, nint artistBuffer, nuint artistBufferBytes, nint albumBuffer, nuint albumBufferBytes, nint yearBuffer, nuint yearBufferBytes, nint commentBuffer, nuint commentBufferBytes, nint trackBuffer, nuint trackBufferBytes, nint genreBuffer, nuint genreBufferBytes, nint pictureGrHandle)
    {
        return NativeMethods.Native_1927(fileName, titleBuffer, titleBufferBytes, artistBuffer, artistBufferBytes, albumBuffer, albumBufferBytes, yearBuffer, yearBufferBytes, commentBuffer, commentBufferBytes, trackBuffer, trackBufferBytes, genreBuffer, genreBufferBytes, pictureGrHandle);
    }

    public static int GetMP3TagInfoWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, nint titleBuffer, nuint titleBufferBytes, nint artistBuffer, nuint artistBufferBytes, nint albumBuffer, nuint albumBufferBytes, nint yearBuffer, nuint yearBufferBytes, nint commentBuffer, nuint commentBufferBytes, nint trackBuffer, nuint trackBufferBytes, nint genreBuffer, nuint genreBufferBytes, nint pictureGrHandle)
    {
        return NativeMethods.Native_1928(fileName, fileNameLength, titleBuffer, titleBufferBytes, artistBuffer, artistBufferBytes, albumBuffer, albumBufferBytes, yearBuffer, yearBufferBytes, commentBuffer, commentBufferBytes, trackBuffer, trackBufferBytes, genreBuffer, genreBufferBytes, pictureGrHandle);
    }

    public static int GetOggCommentNum([MarshalAs(UnmanagedType.LPWStr)] string? fileName)
    {
        return NativeMethods.Native_1929(fileName);
    }

    public static int GetOggCommentNumWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength)
    {
        return NativeMethods.Native_1930(fileName, fileNameLength);
    }

    public static int GetOggComment([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int commentIndex, nint commentNameBuffer, nuint commentNameBufferBytes, nint commentBuffer, nuint commentBufferBytes)
    {
        return NativeMethods.Native_1931(fileName, commentIndex, commentNameBuffer, commentNameBufferBytes, commentBuffer, commentBufferBytes);
    }

    public static int GetOggCommentWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int commentIndex, nint commentNameBuffer, nuint commentNameBufferBytes, nint commentBuffer, nuint commentBufferBytes)
    {
        return NativeMethods.Native_1932(fileName, fileNameLength, commentIndex, commentNameBuffer, commentNameBufferBytes, commentBuffer, commentBufferBytes);
    }

    public static int SetCreateSoundDataType(int soundDataType)
    {
        return NativeMethods.Native_1933(soundDataType);
    }

    public static int GetCreateSoundDataType()
    {
        return NativeMethods.Native_1934();
    }

    public static int SetCreateSoundPitchRate(float cents)
    {
        return NativeMethods.Native_1935(cents);
    }

    public static float GetCreateSoundPitchRate()
    {
        return NativeMethods.Native_1936();
    }

    public static int SetCreateSoundTimeStretchRate(float rate)
    {
        return NativeMethods.Native_1937(rate);
    }

    public static float GetCreateSoundTimeStretchRate()
    {
        return NativeMethods.Native_1938();
    }

    public static int SetCreateSoundLoopAreaTimePos(long loopStartTime, long loopEndTime)
    {
        return NativeMethods.Native_1939(loopStartTime, loopEndTime);
    }

    public static int GetCreateSoundLoopAreaTimePos(nint loopStartTime, nint loopEndTime)
    {
        return NativeMethods.Native_1940(loopStartTime, loopEndTime);
    }

    public static int SetCreateSoundLoopAreaSamplePos(long loopStartSamplePosition, long loopEndSamplePosition)
    {
        return NativeMethods.Native_1941(loopStartSamplePosition, loopEndSamplePosition);
    }

    public static int GetCreateSoundLoopAreaSamplePos(nint loopStartSamplePosition, nint loopEndSamplePosition)
    {
        return NativeMethods.Native_1942(loopStartSamplePosition, loopEndSamplePosition);
    }

    public static int SetCreateSoundIgnoreLoopAreaInfo(int ignoreFlag)
    {
        return NativeMethods.Native_1943(ignoreFlag);
    }

    public static int GetCreateSoundIgnoreLoopAreaInfo()
    {
        return NativeMethods.Native_1944();
    }

    public static int SetDisableReadSoundFunctionMask(int mask)
    {
        return NativeMethods.Native_1945(mask);
    }

    public static int GetDisableReadSoundFunctionMask()
    {
        return NativeMethods.Native_1946();
    }

    public static int SetEnableSoundCaptureFlag(int flag)
    {
        return NativeMethods.Native_1947(flag);
    }

    public static int SetUseOldVolumeCalcFlag(int flag)
    {
        return NativeMethods.Native_1948(flag);
    }

    public static int SetSoundCurrentTimeType(int type)
    {
        return NativeMethods.Native_1949(type);
    }

    public static int GetSoundCurrentTimeType()
    {
        return NativeMethods.Native_1950();
    }

    public static int SetCreate3DSoundFlag(int flag)
    {
        return NativeMethods.Native_1951(flag);
    }

    public static int Set3DSoundOneMetre(float distance)
    {
        return NativeMethods.Native_1952(distance);
    }

    public static int Set3DSoundListenerPosAndFrontPos_UpVecY(VECTOR position, VECTOR frontPosition)
    {
        return NativeMethods.Native_1953(position, frontPosition);
    }

    public static int Set3DSoundListenerPosAndFrontPosAndUpVec(VECTOR position, VECTOR frontPosition, VECTOR upVector)
    {
        return NativeMethods.Native_1954(position, frontPosition, upVector);
    }

    public static int Set3DSoundListenerVelocity(VECTOR velocity)
    {
        return NativeMethods.Native_1955(velocity);
    }

    public static int Set3DSoundListenerConeAngle(float innerAngle, float outerAngle)
    {
        return NativeMethods.Native_1956(innerAngle, outerAngle);
    }

    public static int Set3DSoundListenerConeVolume(float innerAngleVolume, float outerAngleVolume)
    {
        return NativeMethods.Native_1957(innerAngleVolume, outerAngleVolume);
    }

    public static int SetBeepFrequency(int freq)
    {
        return NativeMethods.Native_1958(freq);
    }

    public static int PlayBeep()
    {
        return NativeMethods.Native_1959();
    }

    public static int StopBeep()
    {
        return NativeMethods.Native_1960();
    }

    public static int PlaySoundFile([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int playType)
    {
        return NativeMethods.Native_1961(fileName, playType);
    }

    public static int PlaySoundFileWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int playType)
    {
        return NativeMethods.Native_1962(fileName, fileNameLength, playType);
    }

    public static int PlaySound([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int playType)
    {
        return NativeMethods.Native_1963(fileName, playType);
    }

    public static int PlaySoundWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int playType)
    {
        return NativeMethods.Native_1964(fileName, fileNameLength, playType);
    }

    public static int PlaySoundDX([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int playType)
    {
        return NativeMethods.Native_1965(fileName, playType);
    }

    public static int PlaySoundDXWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int playType)
    {
        return NativeMethods.Native_1966(fileName, fileNameLength, playType);
    }

    public static int CheckSoundFile()
    {
        return NativeMethods.Native_1967();
    }

    public static int CheckSound()
    {
        return NativeMethods.Native_1968();
    }

    public static int StopSoundFile()
    {
        return NativeMethods.Native_1969();
    }

    public static int StopSound()
    {
        return NativeMethods.Native_1970();
    }

    public static int SetVolumeSoundFile(int volumePal)
    {
        return NativeMethods.Native_1971(volumePal);
    }

    public static int SetVolumeSound(int volumePal)
    {
        return NativeMethods.Native_1972(volumePal);
    }

    public static int InitSoftSound()
    {
        return NativeMethods.Native_1973();
    }

    public static int LoadSoftSound([MarshalAs(UnmanagedType.LPWStr)] string? fileName)
    {
        return NativeMethods.Native_1974(fileName);
    }

    public static int LoadSoftSoundWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength)
    {
        return NativeMethods.Native_1975(fileName, fileNameLength);
    }

    public static int LoadSoftSoundFromMemImage(nint fileImage, nuint fileImageSize)
    {
        return NativeMethods.Native_1976(fileImage, fileImageSize);
    }

    public static int MakeSoftSound(int useFormat_SoftSoundHandle, long sampleNum)
    {
        return NativeMethods.Native_1977(useFormat_SoftSoundHandle, sampleNum);
    }

    public static int MakeSoftSound2Ch16Bit44KHz(long sampleNum)
    {
        return NativeMethods.Native_1978(sampleNum);
    }

    public static int MakeSoftSound2Ch16Bit22KHz(long sampleNum)
    {
        return NativeMethods.Native_1979(sampleNum);
    }

    public static int MakeSoftSound2Ch8Bit44KHz(long sampleNum)
    {
        return NativeMethods.Native_1980(sampleNum);
    }

    public static int MakeSoftSound2Ch8Bit22KHz(long sampleNum)
    {
        return NativeMethods.Native_1981(sampleNum);
    }

    public static int MakeSoftSound1Ch16Bit44KHz(long sampleNum)
    {
        return NativeMethods.Native_1982(sampleNum);
    }

    public static int MakeSoftSound1Ch16Bit22KHz(long sampleNum)
    {
        return NativeMethods.Native_1983(sampleNum);
    }

    public static int MakeSoftSound1Ch8Bit44KHz(long sampleNum)
    {
        return NativeMethods.Native_1984(sampleNum);
    }

    public static int MakeSoftSound1Ch8Bit22KHz(long sampleNum)
    {
        return NativeMethods.Native_1985(sampleNum);
    }

    public static int MakeSoftSoundCustom(int channelNum, int bitsPerSample, int samplesPerSec, long sampleNum, int isFloatType = 0)
    {
        return NativeMethods.Native_1986(channelNum, bitsPerSample, samplesPerSec, sampleNum, isFloatType);
    }

    public static int DeleteSoftSound(int softSoundHandle)
    {
        return NativeMethods.Native_1987(softSoundHandle);
    }

    public static int SaveSoftSound(int softSoundHandle, [MarshalAs(UnmanagedType.LPWStr)] string? fileName)
    {
        return NativeMethods.Native_1988(softSoundHandle, fileName);
    }

    public static int SaveSoftSoundWithStrLen(int softSoundHandle, [MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength)
    {
        return NativeMethods.Native_1989(softSoundHandle, fileName, fileNameLength);
    }

    public static long GetSoftSoundSampleNum(int softSoundHandle)
    {
        return NativeMethods.Native_1990(softSoundHandle);
    }

    public static int GetSoftSoundFormat(int softSoundHandle, nint channels, nint bitsPerSample, nint samplesPerSec, nint isFloatType = 0)
    {
        return NativeMethods.Native_1991(softSoundHandle, channels, bitsPerSample, samplesPerSec, isFloatType);
    }

    public static int ReadSoftSoundData(int softSoundHandle, long samplePosition, nint channel1, nint channel2)
    {
        return NativeMethods.Native_1992(softSoundHandle, samplePosition, channel1, channel2);
    }

    public static int ReadSoftSoundDataF(int softSoundHandle, long samplePosition, nint channel1, nint channel2)
    {
        return NativeMethods.Native_1993(softSoundHandle, samplePosition, channel1, channel2);
    }

    public static int WriteSoftSoundData(int softSoundHandle, long samplePosition, int channel1, int channel2)
    {
        return NativeMethods.Native_1994(softSoundHandle, samplePosition, channel1, channel2);
    }

    public static int WriteSoftSoundDataF(int softSoundHandle, long samplePosition, float channel1, float channel2)
    {
        return NativeMethods.Native_1995(softSoundHandle, samplePosition, channel1, channel2);
    }

    public static int WriteTimeStretchSoftSoundData(int srcSoftSoundHandle, int destSoftSoundHandle)
    {
        return NativeMethods.Native_1996(srcSoftSoundHandle, destSoftSoundHandle);
    }

    public static int WritePitchShiftSoftSoundData(int srcSoftSoundHandle, int destSoftSoundHandle)
    {
        return NativeMethods.Native_1997(srcSoftSoundHandle, destSoftSoundHandle);
    }

    public static nint GetSoftSoundDataImage(int softSoundHandle)
    {
        return NativeMethods.Native_1998(softSoundHandle);
    }

    public static int GetFFTVibrationSoftSound(int softSoundHandle, int channel, long samplePosition, int sampleNum, nint buffer_Array, int bufferLength)
    {
        return NativeMethods.Native_1999(softSoundHandle, channel, samplePosition, sampleNum, buffer_Array, bufferLength);
    }

    public static int GetFFTVibrationSoftSoundBase(int softSoundHandle, int channel, long samplePosition, int sampleNum, nint realBuffer_Array, nint imagBuffer_Array, int bufferLength)
    {
        return NativeMethods.Native_2000(softSoundHandle, channel, samplePosition, sampleNum, realBuffer_Array, imagBuffer_Array, bufferLength);
    }

    public static int InitSoftSoundPlayer()
    {
        return NativeMethods.Native_2001();
    }

    public static int MakeSoftSoundPlayer(int useFormat_SoftSoundHandle)
    {
        return NativeMethods.Native_2002(useFormat_SoftSoundHandle);
    }

    public static int MakeSoftSoundPlayer2Ch16Bit44KHz()
    {
        return NativeMethods.Native_2003();
    }

    public static int MakeSoftSoundPlayer2Ch16Bit22KHz()
    {
        return NativeMethods.Native_2004();
    }

    public static int MakeSoftSoundPlayer2Ch8Bit44KHz()
    {
        return NativeMethods.Native_2005();
    }

    public static int MakeSoftSoundPlayer2Ch8Bit22KHz()
    {
        return NativeMethods.Native_2006();
    }

    public static int MakeSoftSoundPlayer1Ch16Bit44KHz()
    {
        return NativeMethods.Native_2007();
    }

    public static int MakeSoftSoundPlayer1Ch16Bit22KHz()
    {
        return NativeMethods.Native_2008();
    }

    public static int MakeSoftSoundPlayer1Ch8Bit44KHz()
    {
        return NativeMethods.Native_2009();
    }

    public static int MakeSoftSoundPlayer1Ch8Bit22KHz()
    {
        return NativeMethods.Native_2010();
    }

    public static int MakeSoftSoundPlayerCustom(int channelNum, int bitsPerSample, int samplesPerSec)
    {
        return NativeMethods.Native_2011(channelNum, bitsPerSample, samplesPerSec);
    }

    public static int DeleteSoftSoundPlayer(int sSoundPlayerHandle)
    {
        return NativeMethods.Native_2012(sSoundPlayerHandle);
    }

    public static int AddDataSoftSoundPlayer(int sSoundPlayerHandle, int softSoundHandle, long addSamplePosition, int addSampleNum)
    {
        return NativeMethods.Native_2013(sSoundPlayerHandle, softSoundHandle, addSamplePosition, addSampleNum);
    }

    public static int AddDirectDataSoftSoundPlayer(int sSoundPlayerHandle, nint soundData, int addSampleNum)
    {
        return NativeMethods.Native_2014(sSoundPlayerHandle, soundData, addSampleNum);
    }

    public static int AddOneDataSoftSoundPlayer(int sSoundPlayerHandle, int channel1, int channel2)
    {
        return NativeMethods.Native_2015(sSoundPlayerHandle, channel1, channel2);
    }

    public static int GetSoftSoundPlayerFormat(int sSoundPlayerHandle, nint channels, nint bitsPerSample, nint samplesPerSec)
    {
        return NativeMethods.Native_2016(sSoundPlayerHandle, channels, bitsPerSample, samplesPerSec);
    }

    public static int StartSoftSoundPlayer(int sSoundPlayerHandle)
    {
        return NativeMethods.Native_2017(sSoundPlayerHandle);
    }

    public static int CheckStartSoftSoundPlayer(int sSoundPlayerHandle)
    {
        return NativeMethods.Native_2018(sSoundPlayerHandle);
    }

    public static int StopSoftSoundPlayer(int sSoundPlayerHandle)
    {
        return NativeMethods.Native_2019(sSoundPlayerHandle);
    }

    public static int ResetSoftSoundPlayer(int sSoundPlayerHandle)
    {
        return NativeMethods.Native_2020(sSoundPlayerHandle);
    }

    public static int GetStockDataLengthSoftSoundPlayer(int sSoundPlayerHandle, nint soundBufferStockSamples = 0)
    {
        return NativeMethods.Native_2021(sSoundPlayerHandle, soundBufferStockSamples);
    }

    public static int CheckSoftSoundPlayerNoneData(int sSoundPlayerHandle)
    {
        return NativeMethods.Native_2022(sSoundPlayerHandle);
    }

    public static int DeleteMusicMem(int musicHandle)
    {
        return NativeMethods.Native_2023(musicHandle);
    }

    public static int LoadMusicMem([MarshalAs(UnmanagedType.LPWStr)] string? fileName)
    {
        return NativeMethods.Native_2024(fileName);
    }

    public static int LoadMusicMemWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength)
    {
        return NativeMethods.Native_2025(fileName, fileNameLength);
    }

    public static int LoadMusicMemByMemImage(nint fileImage, nuint fileImageSize)
    {
        return NativeMethods.Native_2026(fileImage, fileImageSize);
    }

    public static int PlayMusicMem(int musicHandle, int playType)
    {
        return NativeMethods.Native_2027(musicHandle, playType);
    }

    public static int StopMusicMem(int musicHandle)
    {
        return NativeMethods.Native_2028(musicHandle);
    }

    public static int CheckMusicMem(int musicHandle)
    {
        return NativeMethods.Native_2029(musicHandle);
    }

    public static int SetVolumeMusicMem(int volume, int musicHandle)
    {
        return NativeMethods.Native_2030(volume, musicHandle);
    }

    public static int GetMusicMemPosition(int musicHandle)
    {
        return NativeMethods.Native_2031(musicHandle);
    }

    public static int InitMusicMem()
    {
        return NativeMethods.Native_2032();
    }

    public static int ProcessMusicMem()
    {
        return NativeMethods.Native_2033();
    }

    public static int PlayMusic([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int playType)
    {
        return NativeMethods.Native_2034(fileName, playType);
    }

    public static int PlayMusicWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int playType)
    {
        return NativeMethods.Native_2035(fileName, fileNameLength, playType);
    }

    public static int PlayMusicByMemImage(nint fileImage, nuint fileImageSize, int playType)
    {
        return NativeMethods.Native_2036(fileImage, fileImageSize, playType);
    }

    public static int SetVolumeMusic(int volume)
    {
        return NativeMethods.Native_2037(volume);
    }

    public static int StopMusic()
    {
        return NativeMethods.Native_2038();
    }

    public static int CheckMusic()
    {
        return NativeMethods.Native_2039();
    }

    public static int GetMusicPosition()
    {
        return NativeMethods.Native_2040();
    }

    public static int SelectMidiMode(int mode)
    {
        return NativeMethods.Native_2041(mode);
    }

    public static int SetUseDXArchiveFlag(int flag)
    {
        return NativeMethods.Native_2042(flag);
    }

    public static int SetDXArchivePriority(int priority = 0)
    {
        return NativeMethods.Native_2043(priority);
    }

    public static int SetDXArchiveExtension([MarshalAs(UnmanagedType.LPWStr)] string? extension = null)
    {
        return NativeMethods.Native_2044(extension);
    }

    public static int SetDXArchiveExtensionWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? extension = null, nuint extensionLength = 0u)
    {
        return NativeMethods.Native_2045(extension, extensionLength);
    }

    public static int SetDXArchiveKeyString([MarshalAs(UnmanagedType.LPWStr)] string? keyString = null)
    {
        return NativeMethods.Native_2046(keyString);
    }

    public static int SetDXArchiveKeyStringWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? keyString = null, nuint keyStringLength = 0u)
    {
        return NativeMethods.Native_2047(keyString, keyStringLength);
    }

    public static int DXArchivePreLoad([MarshalAs(UnmanagedType.LPWStr)] string? filePath, int aSync = FALSE)
    {
        return NativeMethods.Native_2048(filePath, aSync);
    }

    public static int DXArchivePreLoadWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? filePath, nuint filePathLength, int aSync = FALSE)
    {
        return NativeMethods.Native_2049(filePath, filePathLength, aSync);
    }

    public static int DXArchiveCheckIdle([MarshalAs(UnmanagedType.LPWStr)] string? filePath)
    {
        return NativeMethods.Native_2050(filePath);
    }

    public static int DXArchiveCheckIdleWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? filePath, nuint filePathLength)
    {
        return NativeMethods.Native_2051(filePath, filePathLength);
    }

    public static int DXArchiveRelease([MarshalAs(UnmanagedType.LPWStr)] string? filePath)
    {
        return NativeMethods.Native_2052(filePath);
    }

    public static int DXArchiveReleaseWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? filePath, nuint filePathLength)
    {
        return NativeMethods.Native_2053(filePath, filePathLength);
    }

    public static int DXArchiveCheckFile([MarshalAs(UnmanagedType.LPWStr)] string? filePath, [MarshalAs(UnmanagedType.LPWStr)] string? targetFilePath)
    {
        return NativeMethods.Native_2054(filePath, targetFilePath);
    }

    public static int DXArchiveCheckFileWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? filePath, nuint filePathLength, [MarshalAs(UnmanagedType.LPWStr)] string? targetFilePath, nuint targetFilePathLength)
    {
        return NativeMethods.Native_2055(filePath, filePathLength, targetFilePath, targetFilePathLength);
    }

    public static int DXArchiveSetMemImage(nint archiveImage, int archiveImageSize, [MarshalAs(UnmanagedType.LPWStr)] string? emulateFilePath, int archiveImageCopyFlag = FALSE, int archiveImageReadOnly = TRUE)
    {
        return NativeMethods.Native_2056(archiveImage, archiveImageSize, emulateFilePath, archiveImageCopyFlag, archiveImageReadOnly);
    }

    public static int DXArchiveSetMemImageWithStrLen(nint archiveImage, int archiveImageSize, [MarshalAs(UnmanagedType.LPWStr)] string? emulateFilePath, nuint emulateFilePathLength, int archiveImageCopyFlag = FALSE, int archiveImageReadOnly = TRUE)
    {
        return NativeMethods.Native_2057(archiveImage, archiveImageSize, emulateFilePath, emulateFilePathLength, archiveImageCopyFlag, archiveImageReadOnly);
    }

    public static int DXArchiveReleaseMemImage(nint archiveImage)
    {
        return NativeMethods.Native_2058(archiveImage);
    }

    public static uint HashCRC32(nint srcData, nuint srcDataSize)
    {
        return NativeMethods.Native_2059(srcData, srcDataSize);
    }

    public static int MV1LoadModel([MarshalAs(UnmanagedType.LPWStr)] string? fileName)
    {
        return NativeMethods.Native_2060(fileName);
    }

    public static int MV1LoadModelWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength)
    {
        return NativeMethods.Native_2061(fileName, fileNameLength);
    }

    public static int MV1LoadModelFromMem(nint fileImage, int fileSize, nint fileReadFunc, nint fileReleaseFunc, nint fileReadFuncData = 0)
    {
        return NativeMethods.Native_2062(fileImage, fileSize, fileReadFunc, fileReleaseFunc, fileReadFuncData);
    }

    public static int MV1DuplicateModel(int srcMHandle)
    {
        return NativeMethods.Native_2063(srcMHandle);
    }

    public static int MV1CreateCloneModel(int srcMHandle)
    {
        return NativeMethods.Native_2064(srcMHandle);
    }

    public static int MV1CreateSimpleModel(nint vertex, int vertexNum, nint index, int indexNum, nint material, int grHandle)
    {
        return NativeMethods.Native_2065(vertex, vertexNum, index, indexNum, material, grHandle);
    }

    public static int MV1DeleteModel(int mHandle)
    {
        return NativeMethods.Native_2066(mHandle);
    }

    public static int MV1InitModel()
    {
        return NativeMethods.Native_2067();
    }

    public static int MV1SetLoadModelReMakeNormal(int flag)
    {
        return NativeMethods.Native_2068(flag);
    }

    public static int MV1SetLoadModelReMakeNormalSmoothingAngle(float smoothingAngle = 1.562069f)
    {
        return NativeMethods.Native_2069(smoothingAngle);
    }

    public static int MV1SetLoadModelIgnoreScaling(int flag)
    {
        return NativeMethods.Native_2070(flag);
    }

    public static int MV1SetLoadModelPositionOptimize(int flag)
    {
        return NativeMethods.Native_2071(flag);
    }

    public static int MV1SetLoadModelNotEqNormalSide_AddZeroAreaPolygon(int flag)
    {
        return NativeMethods.Native_2072(flag);
    }

    public static int MV1SetLoadModelUsePhysicsMode(int physicsMode)
    {
        return NativeMethods.Native_2073(physicsMode);
    }

    public static int MV1SetLoadModelPhysicsWorldGravity(float gravity)
    {
        return NativeMethods.Native_2074(gravity);
    }

    public static float MV1GetLoadModelPhysicsWorldGravity()
    {
        return NativeMethods.Native_2075();
    }

    public static int MV1SetLoadCalcPhysicsWorldGravity(int gravityNo, VECTOR gravity)
    {
        return NativeMethods.Native_2076(gravityNo, gravity);
    }

    public static VECTOR MV1GetLoadCalcPhysicsWorldGravity(int gravityNo)
    {
        return NativeMethods.Native_2077(gravityNo);
    }

    public static int MV1SetLoadModelPhysicsCalcPrecision(int precision)
    {
        return NativeMethods.Native_2078(precision);
    }

    public static int MV1SetLoadModel_PMD_PMX_AnimationFPSMode(int fPSMode)
    {
        return NativeMethods.Native_2079(fPSMode);
    }

    public static int MV1AddLoadModelDisablePhysicsNameWord([MarshalAs(UnmanagedType.LPWStr)] string? nameWord)
    {
        return NativeMethods.Native_2080(nameWord);
    }

    public static int MV1AddLoadModelDisablePhysicsNameWordWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? nameWord, nuint nameWordLength)
    {
        return NativeMethods.Native_2081(nameWord, nameWordLength);
    }

    public static int MV1ResetLoadModelDisablePhysicsNameWord()
    {
        return NativeMethods.Native_2082();
    }

    public static int MV1SetLoadModelDisablePhysicsNameWordMode(int disableNameWordMode)
    {
        return NativeMethods.Native_2083(disableNameWordMode);
    }

    public static int MV1SetLoadModelAnimFilePath([MarshalAs(UnmanagedType.LPWStr)] string? fileName)
    {
        return NativeMethods.Native_2084(fileName);
    }

    public static int MV1SetLoadModelAnimFilePathWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength)
    {
        return NativeMethods.Native_2085(fileName, fileNameLength);
    }

    public static int MV1SetLoadModelUsePackDraw(int flag)
    {
        return NativeMethods.Native_2086(flag);
    }

    public static int MV1SetLoadModelTriangleListUseMaxBoneNum(int useMaxBoneNum)
    {
        return NativeMethods.Native_2087(useMaxBoneNum);
    }

    public static int MV1SetLoadModelTextureLoad(int flag)
    {
        return NativeMethods.Native_2088(flag);
    }

    public static int MV1SetLoadModelIgnoreIK(int ignoreFlag)
    {
        return NativeMethods.Native_2089(ignoreFlag);
    }

    public static int MV1SaveModelToMV1File(int mHandle, [MarshalAs(UnmanagedType.LPWStr)] string? fileName, int saveType = MV1_SAVETYPE_NORMAL, int animMHandle = -1, int animNameCheck = TRUE, int normal8BitFlag = 1, int position16BitFlag = 1, int weight8BitFlag = 0, int anim16BitFlag = 1)
    {
        return NativeMethods.Native_2090(mHandle, fileName, saveType, animMHandle, animNameCheck, normal8BitFlag, position16BitFlag, weight8BitFlag, anim16BitFlag);
    }

    public static int MV1SaveModelToMV1FileWithStrLen(int mHandle, [MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int saveType = MV1_SAVETYPE_NORMAL, int animMHandle = -1, int animNameCheck = TRUE, int normal8BitFlag = 1, int position16BitFlag = 1, int weight8BitFlag = 0, int anim16BitFlag = 1)
    {
        return NativeMethods.Native_2091(mHandle, fileName, fileNameLength, saveType, animMHandle, animNameCheck, normal8BitFlag, position16BitFlag, weight8BitFlag, anim16BitFlag);
    }

    public static int MV1SaveModelToXFile(int mHandle, [MarshalAs(UnmanagedType.LPWStr)] string? fileName, int saveType = MV1_SAVETYPE_NORMAL, int animMHandle = -1, int animNameCheck = TRUE)
    {
        return NativeMethods.Native_2092(mHandle, fileName, saveType, animMHandle, animNameCheck);
    }

    public static int MV1SaveModelToXFileWithStrLen(int mHandle, [MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int saveType = MV1_SAVETYPE_NORMAL, int animMHandle = -1, int animNameCheck = TRUE)
    {
        return NativeMethods.Native_2093(mHandle, fileName, fileNameLength, saveType, animMHandle, animNameCheck);
    }

    public static int MV1SetNotSaveTopFrameName([MarshalAs(UnmanagedType.LPWStr)] string? frameName)
    {
        return NativeMethods.Native_2094(frameName);
    }

    public static int MV1SetNotSaveTopFrameNameWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? frameName, nuint frameNameLength)
    {
        return NativeMethods.Native_2095(frameName, frameNameLength);
    }

    public static int MV1DrawModel(int mHandle)
    {
        return NativeMethods.Native_2096(mHandle);
    }

    public static int MV1DrawFrame(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2097(mHandle, frameIndex);
    }

    public static int MV1DrawMesh(int mHandle, int meshIndex)
    {
        return NativeMethods.Native_2098(mHandle, meshIndex);
    }

    public static int MV1DrawTriangleList(int mHandle, int triangleListIndex)
    {
        return NativeMethods.Native_2099(mHandle, triangleListIndex);
    }

    public static int MV1DrawModelDebug(int mHandle, uint color, int isNormalLine, float normalLineLength, int isPolyLine, int isCollisionBox)
    {
        return NativeMethods.Native_2100(mHandle, color, isNormalLine, normalLineLength, isPolyLine, isCollisionBox);
    }

    public static int MV1SetUseOrigShader(int useFlag)
    {
        return NativeMethods.Native_2101(useFlag);
    }

    public static int MV1SetDrawMode(int drawMode)
    {
        return NativeMethods.Native_2102(drawMode);
    }

    public static int MV1SetSemiTransDrawMode(int drawMode)
    {
        return NativeMethods.Native_2103(drawMode);
    }

    public static MATRIX MV1GetLocalWorldMatrix(int mHandle)
    {
        return NativeMethods.Native_2104(mHandle);
    }

    public static MATRIX_D MV1GetLocalWorldMatrixD(int mHandle)
    {
        return NativeMethods.Native_2105(mHandle);
    }

    public static int MV1SetPosition(int mHandle, VECTOR position)
    {
        return NativeMethods.Native_2106(mHandle, position);
    }

    public static int MV1SetPositionD(int mHandle, VECTOR_D position)
    {
        return NativeMethods.Native_2107(mHandle, position);
    }

    public static VECTOR MV1GetPosition(int mHandle)
    {
        return NativeMethods.Native_2108(mHandle);
    }

    public static VECTOR_D MV1GetPositionD(int mHandle)
    {
        return NativeMethods.Native_2109(mHandle);
    }

    public static int MV1SetScale(int mHandle, VECTOR scale)
    {
        return NativeMethods.Native_2110(mHandle, scale);
    }

    public static VECTOR MV1GetScale(int mHandle)
    {
        return NativeMethods.Native_2111(mHandle);
    }

    public static int MV1SetRotationXYZ(int mHandle, VECTOR rotate)
    {
        return NativeMethods.Native_2112(mHandle, rotate);
    }

    public static VECTOR MV1GetRotationXYZ(int mHandle)
    {
        return NativeMethods.Native_2113(mHandle);
    }

    public static int MV1SetRotationZYAxis(int mHandle, VECTOR zAxisDirection, VECTOR yAxisDirection, float zAxisTwistRotate)
    {
        return NativeMethods.Native_2114(mHandle, zAxisDirection, yAxisDirection, zAxisTwistRotate);
    }

    public static int MV1SetRotationYUseDir(int mHandle, VECTOR direction, float offsetYAngle)
    {
        return NativeMethods.Native_2115(mHandle, direction, offsetYAngle);
    }

    public static int MV1SetRotationMatrix(int mHandle, MATRIX matrix)
    {
        return NativeMethods.Native_2116(mHandle, matrix);
    }

    public static MATRIX MV1GetRotationMatrix(int mHandle)
    {
        return NativeMethods.Native_2117(mHandle);
    }

    public static int MV1SetMatrix(int mHandle, MATRIX matrix)
    {
        return NativeMethods.Native_2118(mHandle, matrix);
    }

    public static int MV1SetMatrixD(int mHandle, MATRIX_D matrix)
    {
        return NativeMethods.Native_2119(mHandle, matrix);
    }

    public static MATRIX MV1GetMatrix(int mHandle)
    {
        return NativeMethods.Native_2120(mHandle);
    }

    public static MATRIX_D MV1GetMatrixD(int mHandle)
    {
        return NativeMethods.Native_2121(mHandle);
    }

    public static int MV1SetVisible(int mHandle, int visibleFlag)
    {
        return NativeMethods.Native_2122(mHandle, visibleFlag);
    }

    public static int MV1GetVisible(int mHandle)
    {
        return NativeMethods.Native_2123(mHandle);
    }

    public static int MV1SetMeshCategoryVisible(int mHandle, int meshCategory, int visibleFlag)
    {
        return NativeMethods.Native_2124(mHandle, meshCategory, visibleFlag);
    }

    public static int MV1GetMeshCategoryVisible(int mHandle, int meshCategory)
    {
        return NativeMethods.Native_2125(mHandle, meshCategory);
    }

    public static int MV1SetDifColorScale(int mHandle, COLOR_F scale)
    {
        return NativeMethods.Native_2126(mHandle, scale);
    }

    public static COLOR_F MV1GetDifColorScale(int mHandle)
    {
        return NativeMethods.Native_2127(mHandle);
    }

    public static int MV1SetSpcColorScale(int mHandle, COLOR_F scale)
    {
        return NativeMethods.Native_2128(mHandle, scale);
    }

    public static COLOR_F MV1GetSpcColorScale(int mHandle)
    {
        return NativeMethods.Native_2129(mHandle);
    }

    public static int MV1SetEmiColorScale(int mHandle, COLOR_F scale)
    {
        return NativeMethods.Native_2130(mHandle, scale);
    }

    public static COLOR_F MV1GetEmiColorScale(int mHandle)
    {
        return NativeMethods.Native_2131(mHandle);
    }

    public static int MV1SetAmbColorScale(int mHandle, COLOR_F scale)
    {
        return NativeMethods.Native_2132(mHandle, scale);
    }

    public static COLOR_F MV1GetAmbColorScale(int mHandle)
    {
        return NativeMethods.Native_2133(mHandle);
    }

    public static int MV1GetSemiTransState(int mHandle)
    {
        return NativeMethods.Native_2134(mHandle);
    }

    public static int MV1SetOpacityRate(int mHandle, float rate)
    {
        return NativeMethods.Native_2135(mHandle, rate);
    }

    public static float MV1GetOpacityRate(int mHandle)
    {
        return NativeMethods.Native_2136(mHandle);
    }

    public static int MV1SetUseDrawMulAlphaColor(int mHandle, int flag)
    {
        return NativeMethods.Native_2137(mHandle, flag);
    }

    public static int MV1GetUseDrawMulAlphaColor(int mHandle)
    {
        return NativeMethods.Native_2138(mHandle);
    }

    public static int MV1SetUseZBuffer(int mHandle, int flag)
    {
        return NativeMethods.Native_2139(mHandle, flag);
    }

    public static int MV1SetWriteZBuffer(int mHandle, int flag)
    {
        return NativeMethods.Native_2140(mHandle, flag);
    }

    public static int MV1SetZBufferCmpType(int mHandle, int cmpType)
    {
        return NativeMethods.Native_2141(mHandle, cmpType);
    }

    public static int MV1SetZBias(int mHandle, int bias)
    {
        return NativeMethods.Native_2142(mHandle, bias);
    }

    public static int MV1SetUseVertDifColor(int mHandle, int useFlag)
    {
        return NativeMethods.Native_2143(mHandle, useFlag);
    }

    public static int MV1SetUseVertSpcColor(int mHandle, int useFlag)
    {
        return NativeMethods.Native_2144(mHandle, useFlag);
    }

    public static int MV1SetSampleFilterMode(int mHandle, int filterMode)
    {
        return NativeMethods.Native_2145(mHandle, filterMode);
    }

    public static int MV1SetMaxAnisotropy(int mHandle, int maxAnisotropy)
    {
        return NativeMethods.Native_2146(mHandle, maxAnisotropy);
    }

    public static int MV1SetWireFrameDrawFlag(int mHandle, int flag)
    {
        return NativeMethods.Native_2147(mHandle, flag);
    }

    public static int MV1RefreshVertColorFromMaterial(int mHandle)
    {
        return NativeMethods.Native_2148(mHandle);
    }

    public static int MV1SetPhysicsWorldGravity(int mHandle, VECTOR gravity)
    {
        return NativeMethods.Native_2149(mHandle, gravity);
    }

    public static int MV1PhysicsCalculation(int mHandle, float millisecondTime)
    {
        return NativeMethods.Native_2150(mHandle, millisecondTime);
    }

    public static int MV1PhysicsResetState(int mHandle)
    {
        return NativeMethods.Native_2151(mHandle);
    }

    public static int MV1SetPrioritizePhysicsOverAnimFlag(int mHandle, int flag)
    {
        return NativeMethods.Native_2152(mHandle, flag);
    }

    public static int MV1SetUseShapeFlag(int mHandle, int useFlag)
    {
        return NativeMethods.Native_2153(mHandle, useFlag);
    }

    public static int MV1GetMaterialNumberOrderFlag(int mHandle)
    {
        return NativeMethods.Native_2154(mHandle);
    }

    public static int MV1AttachAnim(int mHandle, int animIndex, int animSrcMHandle = -1, int nameCheck = TRUE)
    {
        return NativeMethods.Native_2155(mHandle, animIndex, animSrcMHandle, nameCheck);
    }

    public static int MV1DetachAnim(int mHandle, int attachIndex)
    {
        return NativeMethods.Native_2156(mHandle, attachIndex);
    }

    public static int MV1SetAttachAnimTime(int mHandle, int attachIndex, float time)
    {
        return NativeMethods.Native_2157(mHandle, attachIndex, time);
    }

    public static float MV1GetAttachAnimTime(int mHandle, int attachIndex)
    {
        return NativeMethods.Native_2158(mHandle, attachIndex);
    }

    public static float MV1GetAttachAnimTotalTime(int mHandle, int attachIndex)
    {
        return NativeMethods.Native_2159(mHandle, attachIndex);
    }

    public static int MV1SetAttachAnimBlendRate(int mHandle, int attachIndex, float rate = 1.0f)
    {
        return NativeMethods.Native_2160(mHandle, attachIndex, rate);
    }

    public static float MV1GetAttachAnimBlendRate(int mHandle, int attachIndex)
    {
        return NativeMethods.Native_2161(mHandle, attachIndex);
    }

    public static int MV1SetAttachAnimBlendRateToFrame(int mHandle, int attachIndex, int frameIndex, float rate, int setChild = TRUE)
    {
        return NativeMethods.Native_2162(mHandle, attachIndex, frameIndex, rate, setChild);
    }

    public static float MV1GetAttachAnimBlendRateToFrame(int mHandle, int attachIndex, int frameIndex)
    {
        return NativeMethods.Native_2163(mHandle, attachIndex, frameIndex);
    }

    public static int MV1SetAttachAnimTimeToFrame(int mHandle, int attachIndex, int frameIndex, float time, int setChild = TRUE)
    {
        return NativeMethods.Native_2164(mHandle, attachIndex, frameIndex, time, setChild);
    }

    public static float MV1GetAttachAnimTimeToFrame(int mHandle, int attachIndex, int frameIndex)
    {
        return NativeMethods.Native_2165(mHandle, attachIndex, frameIndex);
    }

    public static int MV1GetAttachAnim(int mHandle, int attachIndex)
    {
        return NativeMethods.Native_2166(mHandle, attachIndex);
    }

    public static int MV1SetAttachAnimUseShapeFlag(int mHandle, int attachIndex, int useFlag)
    {
        return NativeMethods.Native_2167(mHandle, attachIndex, useFlag);
    }

    public static int MV1GetAttachAnimUseShapeFlag(int mHandle, int attachIndex)
    {
        return NativeMethods.Native_2168(mHandle, attachIndex);
    }

    public static VECTOR MV1GetAttachAnimFrameLocalPosition(int mHandle, int attachIndex, int frameIndex)
    {
        return NativeMethods.Native_2169(mHandle, attachIndex, frameIndex);
    }

    public static MATRIX MV1GetAttachAnimFrameLocalMatrix(int mHandle, int attachIndex, int frameIndex)
    {
        return NativeMethods.Native_2170(mHandle, attachIndex, frameIndex);
    }

    public static int MV1GetAnimNum(int mHandle)
    {
        return NativeMethods.Native_2171(mHandle);
    }

    public static string? MV1GetAnimName(int mHandle, int animIndex)
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_2172(mHandle, animIndex));
    }

    public static int MV1SetAnimName(int mHandle, int animIndex, [MarshalAs(UnmanagedType.LPWStr)] string? animName)
    {
        return NativeMethods.Native_2173(mHandle, animIndex, animName);
    }

    public static int MV1SetAnimNameWithStrLen(int mHandle, int animIndex, [MarshalAs(UnmanagedType.LPWStr)] string? animName, nuint animNameLength)
    {
        return NativeMethods.Native_2174(mHandle, animIndex, animName, animNameLength);
    }

    public static int MV1GetAnimIndex(int mHandle, [MarshalAs(UnmanagedType.LPWStr)] string? animName)
    {
        return NativeMethods.Native_2175(mHandle, animName);
    }

    public static int MV1GetAnimIndexWithStrLen(int mHandle, [MarshalAs(UnmanagedType.LPWStr)] string? animName, nuint animNameLength)
    {
        return NativeMethods.Native_2176(mHandle, animName, animNameLength);
    }

    public static float MV1GetAnimTotalTime(int mHandle, int animIndex)
    {
        return NativeMethods.Native_2177(mHandle, animIndex);
    }

    public static int MV1GetAnimTargetFrameNum(int mHandle, int animIndex)
    {
        return NativeMethods.Native_2178(mHandle, animIndex);
    }

    public static string? MV1GetAnimTargetFrameName(int mHandle, int animIndex, int animFrameIndex)
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_2179(mHandle, animIndex, animFrameIndex));
    }

    public static int MV1GetAnimTargetFrame(int mHandle, int animIndex, int animFrameIndex)
    {
        return NativeMethods.Native_2180(mHandle, animIndex, animFrameIndex);
    }

    public static int MV1GetAnimTargetFrameKeySetNum(int mHandle, int animIndex, int animFrameIndex)
    {
        return NativeMethods.Native_2181(mHandle, animIndex, animFrameIndex);
    }

    public static int MV1GetAnimTargetFrameKeySet(int mHandle, int animIndex, int animFrameIndex, int index)
    {
        return NativeMethods.Native_2182(mHandle, animIndex, animFrameIndex, index);
    }

    public static int MV1GetAnimKeySetNum(int mHandle)
    {
        return NativeMethods.Native_2183(mHandle);
    }

    public static int MV1GetAnimKeySetType(int mHandle, int animKeySetIndex)
    {
        return NativeMethods.Native_2184(mHandle, animKeySetIndex);
    }

    public static int MV1GetAnimKeySetDataType(int mHandle, int animKeySetIndex)
    {
        return NativeMethods.Native_2185(mHandle, animKeySetIndex);
    }

    public static int MV1GetAnimKeySetTimeType(int mHandle, int animKeySetIndex)
    {
        return NativeMethods.Native_2186(mHandle, animKeySetIndex);
    }

    public static int MV1GetAnimKeySetDataNum(int mHandle, int animKeySetIndex)
    {
        return NativeMethods.Native_2187(mHandle, animKeySetIndex);
    }

    public static float MV1GetAnimKeyDataTime(int mHandle, int animKeySetIndex, int index)
    {
        return NativeMethods.Native_2188(mHandle, animKeySetIndex, index);
    }

    public static int MV1GetAnimKeyDataIndexFromTime(int mHandle, int animKeySetIndex, float time)
    {
        return NativeMethods.Native_2189(mHandle, animKeySetIndex, time);
    }

    public static FLOAT4 MV1GetAnimKeyDataToQuaternion(int mHandle, int animKeySetIndex, int index)
    {
        return NativeMethods.Native_2190(mHandle, animKeySetIndex, index);
    }

    public static FLOAT4 MV1GetAnimKeyDataToQuaternionFromTime(int mHandle, int animKeySetIndex, float time)
    {
        return NativeMethods.Native_2191(mHandle, animKeySetIndex, time);
    }

    public static VECTOR MV1GetAnimKeyDataToVector(int mHandle, int animKeySetIndex, int index)
    {
        return NativeMethods.Native_2192(mHandle, animKeySetIndex, index);
    }

    public static VECTOR MV1GetAnimKeyDataToVectorFromTime(int mHandle, int animKeySetIndex, float time)
    {
        return NativeMethods.Native_2193(mHandle, animKeySetIndex, time);
    }

    public static MATRIX MV1GetAnimKeyDataToMatrix(int mHandle, int animKeySetIndex, int index)
    {
        return NativeMethods.Native_2194(mHandle, animKeySetIndex, index);
    }

    public static MATRIX MV1GetAnimKeyDataToMatrixFromTime(int mHandle, int animKeySetIndex, float time)
    {
        return NativeMethods.Native_2195(mHandle, animKeySetIndex, time);
    }

    public static float MV1GetAnimKeyDataToFlat(int mHandle, int animKeySetIndex, int index)
    {
        return NativeMethods.Native_2196(mHandle, animKeySetIndex, index);
    }

    public static float MV1GetAnimKeyDataToFlatFromTime(int mHandle, int animKeySetIndex, float time)
    {
        return NativeMethods.Native_2197(mHandle, animKeySetIndex, time);
    }

    public static float MV1GetAnimKeyDataToLinear(int mHandle, int animKeySetIndex, int index)
    {
        return NativeMethods.Native_2198(mHandle, animKeySetIndex, index);
    }

    public static float MV1GetAnimKeyDataToLinearFromTime(int mHandle, int animKeySetIndex, float time)
    {
        return NativeMethods.Native_2199(mHandle, animKeySetIndex, time);
    }

    public static int MV1GetMaterialNum(int mHandle)
    {
        return NativeMethods.Native_2200(mHandle);
    }

    public static string? MV1GetMaterialName(int mHandle, int materialIndex)
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_2201(mHandle, materialIndex));
    }

    public static int MV1SetMaterialTypeAll(int mHandle, int type)
    {
        return NativeMethods.Native_2202(mHandle, type);
    }

    public static int MV1SetMaterialType(int mHandle, int materialIndex, int type)
    {
        return NativeMethods.Native_2203(mHandle, materialIndex, type);
    }

    public static int MV1GetMaterialType(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2204(mHandle, materialIndex);
    }

    public static int MV1SetMaterialTypeParamAll(int mHandle)
    {
        return NativeMethods.Native_2205(mHandle);
    }

    public static int MV1SetMaterialTypeParam(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2206(mHandle, materialIndex);
    }

    public static int MV1SetMaterialDifColor(int mHandle, int materialIndex, COLOR_F color)
    {
        return NativeMethods.Native_2207(mHandle, materialIndex, color);
    }

    public static COLOR_F MV1GetMaterialDifColor(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2208(mHandle, materialIndex);
    }

    public static int MV1SetMaterialSpcColor(int mHandle, int materialIndex, COLOR_F color)
    {
        return NativeMethods.Native_2209(mHandle, materialIndex, color);
    }

    public static COLOR_F MV1GetMaterialSpcColor(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2210(mHandle, materialIndex);
    }

    public static int MV1SetMaterialEmiColor(int mHandle, int materialIndex, COLOR_F color)
    {
        return NativeMethods.Native_2211(mHandle, materialIndex, color);
    }

    public static COLOR_F MV1GetMaterialEmiColor(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2212(mHandle, materialIndex);
    }

    public static int MV1SetMaterialAmbColor(int mHandle, int materialIndex, COLOR_F color)
    {
        return NativeMethods.Native_2213(mHandle, materialIndex, color);
    }

    public static COLOR_F MV1GetMaterialAmbColor(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2214(mHandle, materialIndex);
    }

    public static int MV1SetMaterialSpcPower(int mHandle, int materialIndex, float power)
    {
        return NativeMethods.Native_2215(mHandle, materialIndex, power);
    }

    public static float MV1GetMaterialSpcPower(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2216(mHandle, materialIndex);
    }

    public static int MV1SetMaterialDifMapTexture(int mHandle, int materialIndex, int texIndex)
    {
        return NativeMethods.Native_2217(mHandle, materialIndex, texIndex);
    }

    public static int MV1GetMaterialDifMapTexture(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2218(mHandle, materialIndex);
    }

    public static int MV1SetMaterialSubDifMapTexture(int mHandle, int materialIndex, int texIndex)
    {
        return NativeMethods.Native_2219(mHandle, materialIndex, texIndex);
    }

    public static int MV1GetMaterialSubDifMapTexture(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2220(mHandle, materialIndex);
    }

    public static int MV1SetMaterialSpcMapTexture(int mHandle, int materialIndex, int texIndex)
    {
        return NativeMethods.Native_2221(mHandle, materialIndex, texIndex);
    }

    public static int MV1GetMaterialSpcMapTexture(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2222(mHandle, materialIndex);
    }

    public static int MV1SetMaterialNormalMapTexture(int mHandle, int materialIndex, int texIndex)
    {
        return NativeMethods.Native_2223(mHandle, materialIndex, texIndex);
    }

    public static int MV1GetMaterialNormalMapTexture(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2224(mHandle, materialIndex);
    }

    public static int MV1SetMaterialEmissiveMapTexture(int mHandle, int materialIndex, int texIndex)
    {
        return NativeMethods.Native_2225(mHandle, materialIndex, texIndex);
    }

    public static int MV1GetMaterialEmissiveMapTexture(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2226(mHandle, materialIndex);
    }

    public static int MV1SetMaterialShininessMapTexture(int mHandle, int materialIndex, int texIndex)
    {
        return NativeMethods.Native_2227(mHandle, materialIndex, texIndex);
    }

    public static int MV1GetMaterialShininessMapTexture(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2228(mHandle, materialIndex);
    }

    public static int MV1SetMaterialReflectionFactorMapTexture(int mHandle, int materialIndex, int texIndex)
    {
        return NativeMethods.Native_2229(mHandle, materialIndex, texIndex);
    }

    public static int MV1GetMaterialReflectionFactorMapTexture(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2230(mHandle, materialIndex);
    }

    public static int MV1SetMaterialDifGradTexture(int mHandle, int materialIndex, int texIndex)
    {
        return NativeMethods.Native_2231(mHandle, materialIndex, texIndex);
    }

    public static int MV1GetMaterialDifGradTexture(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2232(mHandle, materialIndex);
    }

    public static int MV1SetMaterialSpcGradTexture(int mHandle, int materialIndex, int texIndex)
    {
        return NativeMethods.Native_2233(mHandle, materialIndex, texIndex);
    }

    public static int MV1GetMaterialSpcGradTexture(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2234(mHandle, materialIndex);
    }

    public static int MV1SetMaterialSphereMapTexture(int mHandle, int materialIndex, int texIndex)
    {
        return NativeMethods.Native_2235(mHandle, materialIndex, texIndex);
    }

    public static int MV1GetMaterialSphereMapTexture(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2236(mHandle, materialIndex);
    }

    public static int MV1SetMaterialDifGradBlendTypeAll(int mHandle, int blendType)
    {
        return NativeMethods.Native_2237(mHandle, blendType);
    }

    public static int MV1SetMaterialDifGradBlendType(int mHandle, int materialIndex, int blendType)
    {
        return NativeMethods.Native_2238(mHandle, materialIndex, blendType);
    }

    public static int MV1GetMaterialDifGradBlendType(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2239(mHandle, materialIndex);
    }

    public static int MV1SetMaterialSpcGradBlendTypeAll(int mHandle, int blendType)
    {
        return NativeMethods.Native_2240(mHandle, blendType);
    }

    public static int MV1SetMaterialSpcGradBlendType(int mHandle, int materialIndex, int blendType)
    {
        return NativeMethods.Native_2241(mHandle, materialIndex, blendType);
    }

    public static int MV1GetMaterialSpcGradBlendType(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2242(mHandle, materialIndex);
    }

    public static int MV1SetMaterialSphereMapBlendTypeAll(int mHandle, int blendType)
    {
        return NativeMethods.Native_2243(mHandle, blendType);
    }

    public static int MV1SetMaterialSphereMapBlendType(int mHandle, int materialIndex, int blendType)
    {
        return NativeMethods.Native_2244(mHandle, materialIndex, blendType);
    }

    public static int MV1GetMaterialSphereMapBlendType(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2245(mHandle, materialIndex);
    }

    public static int MV1SetMaterialOutLineWidthAll(int mHandle, float width)
    {
        return NativeMethods.Native_2246(mHandle, width);
    }

    public static int MV1SetMaterialOutLineWidth(int mHandle, int materialIndex, float width)
    {
        return NativeMethods.Native_2247(mHandle, materialIndex, width);
    }

    public static float MV1GetMaterialOutLineWidth(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2248(mHandle, materialIndex);
    }

    public static int MV1SetMaterialOutLineDotWidthAll(int mHandle, float width)
    {
        return NativeMethods.Native_2249(mHandle, width);
    }

    public static int MV1SetMaterialOutLineDotWidth(int mHandle, int materialIndex, float width)
    {
        return NativeMethods.Native_2250(mHandle, materialIndex, width);
    }

    public static float MV1GetMaterialOutLineDotWidth(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2251(mHandle, materialIndex);
    }

    public static int MV1SetMaterialOutLineColorAll(int mHandle, COLOR_F color)
    {
        return NativeMethods.Native_2252(mHandle, color);
    }

    public static int MV1SetMaterialOutLineColor(int mHandle, int materialIndex, COLOR_F color)
    {
        return NativeMethods.Native_2253(mHandle, materialIndex, color);
    }

    public static COLOR_F MV1GetMaterialOutLineColor(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2254(mHandle, materialIndex);
    }

    public static int MV1SetMaterialDrawBlendModeAll(int mHandle, int blendMode)
    {
        return NativeMethods.Native_2255(mHandle, blendMode);
    }

    public static int MV1SetMaterialDrawBlendMode(int mHandle, int materialIndex, int blendMode)
    {
        return NativeMethods.Native_2256(mHandle, materialIndex, blendMode);
    }

    public static int MV1GetMaterialDrawBlendMode(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2257(mHandle, materialIndex);
    }

    public static int MV1SetMaterialDrawBlendParamAll(int mHandle, int blendParam)
    {
        return NativeMethods.Native_2258(mHandle, blendParam);
    }

    public static int MV1SetMaterialDrawBlendParam(int mHandle, int materialIndex, int blendParam)
    {
        return NativeMethods.Native_2259(mHandle, materialIndex, blendParam);
    }

    public static int MV1GetMaterialDrawBlendParam(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2260(mHandle, materialIndex);
    }

    public static int MV1SetMaterialDrawAlphaTestAll(int mHandle, int enable, int mode, int param)
    {
        return NativeMethods.Native_2261(mHandle, enable, mode, param);
    }

    public static int MV1SetMaterialDrawAlphaTest(int mHandle, int materialIndex, int enable, int mode, int param)
    {
        return NativeMethods.Native_2262(mHandle, materialIndex, enable, mode, param);
    }

    public static int MV1GetMaterialDrawAlphaTestEnable(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2263(mHandle, materialIndex);
    }

    public static int MV1GetMaterialDrawAlphaTestMode(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2264(mHandle, materialIndex);
    }

    public static int MV1GetMaterialDrawAlphaTestParam(int mHandle, int materialIndex)
    {
        return NativeMethods.Native_2265(mHandle, materialIndex);
    }

    public static int MV1SetMaterialDrawAddColorAll(int mHandle, int red, int green, int blue)
    {
        return NativeMethods.Native_2266(mHandle, red, green, blue);
    }

    public static int MV1SetMaterialDrawAddColor(int mHandle, int materialIndex, int red, int green, int blue)
    {
        return NativeMethods.Native_2267(mHandle, materialIndex, red, green, blue);
    }

    public static int MV1GetMaterialDrawAddColor(int mHandle, int materialIndex, nint red, nint green, nint blue)
    {
        return NativeMethods.Native_2268(mHandle, materialIndex, red, green, blue);
    }

    public static int MV1GetTextureNum(int mHandle)
    {
        return NativeMethods.Native_2269(mHandle);
    }

    public static string? MV1GetTextureName(int mHandle, int texIndex)
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_2270(mHandle, texIndex));
    }

    public static int MV1SetTextureColorFilePath(int mHandle, int texIndex, [MarshalAs(UnmanagedType.LPWStr)] string? filePath)
    {
        return NativeMethods.Native_2271(mHandle, texIndex, filePath);
    }

    public static int MV1SetTextureColorFilePathWithStrLen(int mHandle, int texIndex, [MarshalAs(UnmanagedType.LPWStr)] string? filePath, nuint filePathLength)
    {
        return NativeMethods.Native_2272(mHandle, texIndex, filePath, filePathLength);
    }

    public static string? MV1GetTextureColorFilePath(int mHandle, int texIndex)
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_2273(mHandle, texIndex));
    }

    public static int MV1SetTextureAlphaFilePath(int mHandle, int texIndex, [MarshalAs(UnmanagedType.LPWStr)] string? filePath)
    {
        return NativeMethods.Native_2274(mHandle, texIndex, filePath);
    }

    public static int MV1SetTextureAlphaFilePathWithStrLen(int mHandle, int texIndex, [MarshalAs(UnmanagedType.LPWStr)] string? filePath, nuint filePathLength)
    {
        return NativeMethods.Native_2275(mHandle, texIndex, filePath, filePathLength);
    }

    public static string? MV1GetTextureAlphaFilePath(int mHandle, int texIndex)
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_2276(mHandle, texIndex));
    }

    public static int MV1SetTextureGraphHandle(int mHandle, int texIndex, int grHandle, int semiTransFlag)
    {
        return NativeMethods.Native_2277(mHandle, texIndex, grHandle, semiTransFlag);
    }

    public static int MV1GetTextureGraphHandle(int mHandle, int texIndex)
    {
        return NativeMethods.Native_2278(mHandle, texIndex);
    }

    public static int MV1SetTextureAddressMode(int mHandle, int texIndex, int addrUMode, int addrVMode)
    {
        return NativeMethods.Native_2279(mHandle, texIndex, addrUMode, addrVMode);
    }

    public static int MV1GetTextureAddressModeU(int mHandle, int texIndex)
    {
        return NativeMethods.Native_2280(mHandle, texIndex);
    }

    public static int MV1GetTextureAddressModeV(int mHandle, int texIndex)
    {
        return NativeMethods.Native_2281(mHandle, texIndex);
    }

    public static int MV1GetTextureWidth(int mHandle, int texIndex)
    {
        return NativeMethods.Native_2282(mHandle, texIndex);
    }

    public static int MV1GetTextureHeight(int mHandle, int texIndex)
    {
        return NativeMethods.Native_2283(mHandle, texIndex);
    }

    public static int MV1GetTextureSemiTransState(int mHandle, int texIndex)
    {
        return NativeMethods.Native_2284(mHandle, texIndex);
    }

    public static int MV1SetTextureBumpImageFlag(int mHandle, int texIndex, int flag)
    {
        return NativeMethods.Native_2285(mHandle, texIndex, flag);
    }

    public static int MV1GetTextureBumpImageFlag(int mHandle, int texIndex)
    {
        return NativeMethods.Native_2286(mHandle, texIndex);
    }

    public static int MV1SetTextureBumpImageNextPixelLength(int mHandle, int texIndex, float length)
    {
        return NativeMethods.Native_2287(mHandle, texIndex, length);
    }

    public static float MV1GetTextureBumpImageNextPixelLength(int mHandle, int texIndex)
    {
        return NativeMethods.Native_2288(mHandle, texIndex);
    }

    public static int MV1SetTextureSampleFilterMode(int mHandle, int texIndex, int filterMode)
    {
        return NativeMethods.Native_2289(mHandle, texIndex, filterMode);
    }

    public static int MV1GetTextureSampleFilterMode(int mHandle, int texIndex)
    {
        return NativeMethods.Native_2290(mHandle, texIndex);
    }

    public static int MV1AddTexture(int mHandle, [MarshalAs(UnmanagedType.LPWStr)] string? name, [MarshalAs(UnmanagedType.LPWStr)] string? colorFilePath, [MarshalAs(UnmanagedType.LPWStr)] string? alphaFilePath = null, nint colorFileImage = 0, nint alphaFileImage = 0, int addressModeU = DX_TEXADDRESS_WRAP, int addressModeV = DX_TEXADDRESS_WRAP, int filterMode = DX_DRAWMODE_ANISOTROPIC, int bumpImageFlag = FALSE, float bumpImageNextPixelLength = 0.1f, int reverseFlag = FALSE, int bmp32AllZeroAlphaToXRGB8Flag = FALSE)
    {
        return NativeMethods.Native_2291(mHandle, name, colorFilePath, alphaFilePath, colorFileImage, alphaFileImage, addressModeU, addressModeV, filterMode, bumpImageFlag, bumpImageNextPixelLength, reverseFlag, bmp32AllZeroAlphaToXRGB8Flag);
    }

    public static int MV1AddTextureWithStrLen(int mHandle, [MarshalAs(UnmanagedType.LPWStr)] string? name, nuint nameLength, [MarshalAs(UnmanagedType.LPWStr)] string? colorFilePath, nuint colorFilePathLength, [MarshalAs(UnmanagedType.LPWStr)] string? alphaFilePath = null, nuint alphaFilePathLength = 0u, nint colorFileImage = 0, nint alphaFileImage = 0, int addressModeU = DX_TEXADDRESS_WRAP, int addressModeV = DX_TEXADDRESS_WRAP, int filterMode = DX_DRAWMODE_ANISOTROPIC, int bumpImageFlag = FALSE, float bumpImageNextPixelLength = 0.1f, int reverseFlag = FALSE, int bmp32AllZeroAlphaToXRGB8Flag = FALSE)
    {
        return NativeMethods.Native_2292(mHandle, name, nameLength, colorFilePath, colorFilePathLength, alphaFilePath, alphaFilePathLength, colorFileImage, alphaFileImage, addressModeU, addressModeV, filterMode, bumpImageFlag, bumpImageNextPixelLength, reverseFlag, bmp32AllZeroAlphaToXRGB8Flag);
    }

    public static int MV1AddTextureGraphHandle(int mHandle, [MarshalAs(UnmanagedType.LPWStr)] string? name, int grHandle, int semiTransFlag, int addressModeU = DX_TEXADDRESS_WRAP, int addressModeV = DX_TEXADDRESS_WRAP, int filterMode = DX_DRAWMODE_ANISOTROPIC)
    {
        return NativeMethods.Native_2293(mHandle, name, grHandle, semiTransFlag, addressModeU, addressModeV, filterMode);
    }

    public static int MV1LoadTexture([MarshalAs(UnmanagedType.LPWStr)] string? filePath)
    {
        return NativeMethods.Native_2294(filePath);
    }

    public static int MV1LoadTextureWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? filePath, nuint filePathLength)
    {
        return NativeMethods.Native_2295(filePath, filePathLength);
    }

    public static int MV1GetFrameNum(int mHandle)
    {
        return NativeMethods.Native_2296(mHandle);
    }

    public static int MV1SearchFrame(int mHandle, [MarshalAs(UnmanagedType.LPWStr)] string? frameName)
    {
        return NativeMethods.Native_2297(mHandle, frameName);
    }

    public static int MV1SearchFrameWithStrLen(int mHandle, [MarshalAs(UnmanagedType.LPWStr)] string? frameName, nuint frameNameLength)
    {
        return NativeMethods.Native_2298(mHandle, frameName, frameNameLength);
    }

    public static int MV1SearchFrameChild(int mHandle, int frameIndex = -1, [MarshalAs(UnmanagedType.LPWStr)] string? childName = null)
    {
        return NativeMethods.Native_2299(mHandle, frameIndex, childName);
    }

    public static int MV1SearchFrameChildWithStrLen(int mHandle, int frameIndex = -1, [MarshalAs(UnmanagedType.LPWStr)] string? childName = null, nuint childNameLength = 0u)
    {
        return NativeMethods.Native_2300(mHandle, frameIndex, childName, childNameLength);
    }

    public static string? MV1GetFrameName(int mHandle, int frameIndex)
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_2301(mHandle, frameIndex));
    }

    public static int MV1GetFrameName2(int mHandle, int frameIndex, nint strBuffer)
    {
        return NativeMethods.Native_2302(mHandle, frameIndex, strBuffer);
    }

    public static int MV1GetFrameParent(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2303(mHandle, frameIndex);
    }

    public static int MV1GetFrameChildNum(int mHandle, int frameIndex = -1)
    {
        return NativeMethods.Native_2304(mHandle, frameIndex);
    }

    public static int MV1GetFrameChild(int mHandle, int frameIndex = -1, int childIndex = 0)
    {
        return NativeMethods.Native_2305(mHandle, frameIndex, childIndex);
    }

    public static VECTOR MV1GetFramePosition(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2306(mHandle, frameIndex);
    }

    public static VECTOR_D MV1GetFramePositionD(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2307(mHandle, frameIndex);
    }

    public static MATRIX MV1GetFrameBaseLocalMatrix(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2308(mHandle, frameIndex);
    }

    public static MATRIX_D MV1GetFrameBaseLocalMatrixD(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2309(mHandle, frameIndex);
    }

    public static MATRIX MV1GetFrameLocalMatrix(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2310(mHandle, frameIndex);
    }

    public static MATRIX_D MV1GetFrameLocalMatrixD(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2311(mHandle, frameIndex);
    }

    public static MATRIX MV1GetFrameLocalWorldMatrix(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2312(mHandle, frameIndex);
    }

    public static MATRIX_D MV1GetFrameLocalWorldMatrixD(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2313(mHandle, frameIndex);
    }

    public static int MV1SetFrameUserLocalMatrix(int mHandle, int frameIndex, MATRIX matrix)
    {
        return NativeMethods.Native_2314(mHandle, frameIndex, matrix);
    }

    public static int MV1SetFrameUserLocalMatrixD(int mHandle, int frameIndex, MATRIX_D matrix)
    {
        return NativeMethods.Native_2315(mHandle, frameIndex, matrix);
    }

    public static int MV1ResetFrameUserLocalMatrix(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2316(mHandle, frameIndex);
    }

    public static int MV1SetFrameUserLocalWorldMatrix(int mHandle, int frameIndex, MATRIX matrix)
    {
        return NativeMethods.Native_2317(mHandle, frameIndex, matrix);
    }

    public static int MV1SetFrameUserLocalWorldMatrixD(int mHandle, int frameIndex, MATRIX_D matrix)
    {
        return NativeMethods.Native_2318(mHandle, frameIndex, matrix);
    }

    public static int MV1ResetFrameUserLocalWorldMatrix(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2319(mHandle, frameIndex);
    }

    public static VECTOR MV1GetFrameMaxVertexLocalPosition(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2320(mHandle, frameIndex);
    }

    public static VECTOR_D MV1GetFrameMaxVertexLocalPositionD(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2321(mHandle, frameIndex);
    }

    public static VECTOR MV1GetFrameMinVertexLocalPosition(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2322(mHandle, frameIndex);
    }

    public static VECTOR_D MV1GetFrameMinVertexLocalPositionD(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2323(mHandle, frameIndex);
    }

    public static VECTOR MV1GetFrameAvgVertexLocalPosition(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2324(mHandle, frameIndex);
    }

    public static VECTOR_D MV1GetFrameAvgVertexLocalPositionD(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2325(mHandle, frameIndex);
    }

    public static int MV1GetFrameVertexNum(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2326(mHandle, frameIndex);
    }

    public static int MV1GetFrameTriangleNum(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2327(mHandle, frameIndex);
    }

    public static int MV1GetFrameMeshNum(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2328(mHandle, frameIndex);
    }

    public static int MV1GetFrameMesh(int mHandle, int frameIndex, int index)
    {
        return NativeMethods.Native_2329(mHandle, frameIndex, index);
    }

    public static int MV1SetFrameVisible(int mHandle, int frameIndex, int visibleFlag)
    {
        return NativeMethods.Native_2330(mHandle, frameIndex, visibleFlag);
    }

    public static int MV1GetFrameVisible(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2331(mHandle, frameIndex);
    }

    public static int MV1SetFrameDifColorScale(int mHandle, int frameIndex, COLOR_F scale)
    {
        return NativeMethods.Native_2332(mHandle, frameIndex, scale);
    }

    public static int MV1SetFrameSpcColorScale(int mHandle, int frameIndex, COLOR_F scale)
    {
        return NativeMethods.Native_2333(mHandle, frameIndex, scale);
    }

    public static int MV1SetFrameEmiColorScale(int mHandle, int frameIndex, COLOR_F scale)
    {
        return NativeMethods.Native_2334(mHandle, frameIndex, scale);
    }

    public static int MV1SetFrameAmbColorScale(int mHandle, int frameIndex, COLOR_F scale)
    {
        return NativeMethods.Native_2335(mHandle, frameIndex, scale);
    }

    public static COLOR_F MV1GetFrameDifColorScale(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2336(mHandle, frameIndex);
    }

    public static COLOR_F MV1GetFrameSpcColorScale(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2337(mHandle, frameIndex);
    }

    public static COLOR_F MV1GetFrameEmiColorScale(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2338(mHandle, frameIndex);
    }

    public static COLOR_F MV1GetFrameAmbColorScale(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2339(mHandle, frameIndex);
    }

    public static int MV1GetFrameSemiTransState(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2340(mHandle, frameIndex);
    }

    public static int MV1SetFrameOpacityRate(int mHandle, int frameIndex, float rate)
    {
        return NativeMethods.Native_2341(mHandle, frameIndex, rate);
    }

    public static float MV1GetFrameOpacityRate(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2342(mHandle, frameIndex);
    }

    public static int MV1SetFrameBaseVisible(int mHandle, int frameIndex, int visibleFlag)
    {
        return NativeMethods.Native_2343(mHandle, frameIndex, visibleFlag);
    }

    public static int MV1GetFrameBaseVisible(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2344(mHandle, frameIndex);
    }

    public static int MV1SetFrameTextureAddressTransform(int mHandle, int frameIndex, float transU, float transV, float scaleU, float scaleV, float rotCenterU, float rotCenterV, float rotate)
    {
        return NativeMethods.Native_2345(mHandle, frameIndex, transU, transV, scaleU, scaleV, rotCenterU, rotCenterV, rotate);
    }

    public static int MV1SetFrameTextureAddressTransformMatrix(int mHandle, int frameIndex, MATRIX matrix)
    {
        return NativeMethods.Native_2346(mHandle, frameIndex, matrix);
    }

    public static int MV1ResetFrameTextureAddressTransform(int mHandle, int frameIndex)
    {
        return NativeMethods.Native_2347(mHandle, frameIndex);
    }

    public static int MV1GetMeshNum(int mHandle)
    {
        return NativeMethods.Native_2348(mHandle);
    }

    public static int MV1GetMeshMaterial(int mHandle, int meshIndex)
    {
        return NativeMethods.Native_2349(mHandle, meshIndex);
    }

    public static int MV1GetMeshVertexNum(int mHandle, int meshIndex)
    {
        return NativeMethods.Native_2350(mHandle, meshIndex);
    }

    public static int MV1GetMeshTriangleNum(int mHandle, int meshIndex)
    {
        return NativeMethods.Native_2351(mHandle, meshIndex);
    }

    public static int MV1SetMeshVisible(int mHandle, int meshIndex, int visibleFlag)
    {
        return NativeMethods.Native_2352(mHandle, meshIndex, visibleFlag);
    }

    public static int MV1GetMeshVisible(int mHandle, int meshIndex)
    {
        return NativeMethods.Native_2353(mHandle, meshIndex);
    }

    public static int MV1SetMeshDifColorScale(int mHandle, int meshIndex, COLOR_F scale)
    {
        return NativeMethods.Native_2354(mHandle, meshIndex, scale);
    }

    public static int MV1SetMeshSpcColorScale(int mHandle, int meshIndex, COLOR_F scale)
    {
        return NativeMethods.Native_2355(mHandle, meshIndex, scale);
    }

    public static int MV1SetMeshEmiColorScale(int mHandle, int meshIndex, COLOR_F scale)
    {
        return NativeMethods.Native_2356(mHandle, meshIndex, scale);
    }

    public static int MV1SetMeshAmbColorScale(int mHandle, int meshIndex, COLOR_F scale)
    {
        return NativeMethods.Native_2357(mHandle, meshIndex, scale);
    }

    public static COLOR_F MV1GetMeshDifColorScale(int mHandle, int meshIndex)
    {
        return NativeMethods.Native_2358(mHandle, meshIndex);
    }

    public static COLOR_F MV1GetMeshSpcColorScale(int mHandle, int meshIndex)
    {
        return NativeMethods.Native_2359(mHandle, meshIndex);
    }

    public static COLOR_F MV1GetMeshEmiColorScale(int mHandle, int meshIndex)
    {
        return NativeMethods.Native_2360(mHandle, meshIndex);
    }

    public static COLOR_F MV1GetMeshAmbColorScale(int mHandle, int meshIndex)
    {
        return NativeMethods.Native_2361(mHandle, meshIndex);
    }

    public static int MV1SetMeshOpacityRate(int mHandle, int meshIndex, float rate)
    {
        return NativeMethods.Native_2362(mHandle, meshIndex, rate);
    }

    public static float MV1GetMeshOpacityRate(int mHandle, int meshIndex)
    {
        return NativeMethods.Native_2363(mHandle, meshIndex);
    }

    public static int MV1SetMeshDrawBlendMode(int mHandle, int meshIndex, int blendMode)
    {
        return NativeMethods.Native_2364(mHandle, meshIndex, blendMode);
    }

    public static int MV1SetMeshDrawBlendParam(int mHandle, int meshIndex, int blendParam)
    {
        return NativeMethods.Native_2365(mHandle, meshIndex, blendParam);
    }

    public static int MV1GetMeshDrawBlendMode(int mHandle, int meshIndex)
    {
        return NativeMethods.Native_2366(mHandle, meshIndex);
    }

    public static int MV1GetMeshDrawBlendParam(int mHandle, int meshIndex)
    {
        return NativeMethods.Native_2367(mHandle, meshIndex);
    }

    public static int MV1SetMeshBaseVisible(int mHandle, int meshIndex, int visibleFlag)
    {
        return NativeMethods.Native_2368(mHandle, meshIndex, visibleFlag);
    }

    public static int MV1GetMeshBaseVisible(int mHandle, int meshIndex)
    {
        return NativeMethods.Native_2369(mHandle, meshIndex);
    }

    public static int MV1SetMeshBackCulling(int mHandle, int meshIndex, int cullingFlag)
    {
        return NativeMethods.Native_2370(mHandle, meshIndex, cullingFlag);
    }

    public static int MV1GetMeshBackCulling(int mHandle, int meshIndex)
    {
        return NativeMethods.Native_2371(mHandle, meshIndex);
    }

    public static VECTOR MV1GetMeshMaxPosition(int mHandle, int meshIndex)
    {
        return NativeMethods.Native_2372(mHandle, meshIndex);
    }

    public static VECTOR MV1GetMeshMinPosition(int mHandle, int meshIndex)
    {
        return NativeMethods.Native_2373(mHandle, meshIndex);
    }

    public static int MV1GetMeshTListNum(int mHandle, int meshIndex)
    {
        return NativeMethods.Native_2374(mHandle, meshIndex);
    }

    public static int MV1GetMeshTList(int mHandle, int meshIndex, int index)
    {
        return NativeMethods.Native_2375(mHandle, meshIndex, index);
    }

    public static int MV1GetMeshSemiTransState(int mHandle, int meshIndex)
    {
        return NativeMethods.Native_2376(mHandle, meshIndex);
    }

    public static int MV1SetMeshUseVertDifColor(int mHandle, int meshIndex, int useFlag)
    {
        return NativeMethods.Native_2377(mHandle, meshIndex, useFlag);
    }

    public static int MV1SetMeshUseVertSpcColor(int mHandle, int meshIndex, int useFlag)
    {
        return NativeMethods.Native_2378(mHandle, meshIndex, useFlag);
    }

    public static int MV1GetMeshUseVertDifColor(int mHandle, int meshIndex)
    {
        return NativeMethods.Native_2379(mHandle, meshIndex);
    }

    public static int MV1GetMeshUseVertSpcColor(int mHandle, int meshIndex)
    {
        return NativeMethods.Native_2380(mHandle, meshIndex);
    }

    public static int MV1GetMeshShapeFlag(int mHandle, int meshIndex)
    {
        return NativeMethods.Native_2381(mHandle, meshIndex);
    }

    public static int MV1GetShapeNum(int mHandle)
    {
        return NativeMethods.Native_2382(mHandle);
    }

    public static int MV1SearchShape(int mHandle, [MarshalAs(UnmanagedType.LPWStr)] string? shapeName)
    {
        return NativeMethods.Native_2383(mHandle, shapeName);
    }

    public static int MV1SearchShapeWithStrLen(int mHandle, [MarshalAs(UnmanagedType.LPWStr)] string? shapeName, nuint shapeNameLength)
    {
        return NativeMethods.Native_2384(mHandle, shapeName, shapeNameLength);
    }

    public static string? MV1GetShapeName(int mHandle, int shapeIndex)
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_2385(mHandle, shapeIndex));
    }

    public static int MV1GetShapeTargetMeshNum(int mHandle, int shapeIndex)
    {
        return NativeMethods.Native_2386(mHandle, shapeIndex);
    }

    public static int MV1GetShapeTargetMesh(int mHandle, int shapeIndex, int index)
    {
        return NativeMethods.Native_2387(mHandle, shapeIndex, index);
    }

    public static int MV1SetShapeRate(int mHandle, int shapeIndex, float rate, int type = DX_MV1_SHAPERATE_ADD)
    {
        return NativeMethods.Native_2388(mHandle, shapeIndex, rate, type);
    }

    public static float MV1GetShapeRate(int mHandle, int shapeIndex)
    {
        return NativeMethods.Native_2389(mHandle, shapeIndex);
    }

    public static float MV1GetShapeApplyRate(int mHandle, int shapeIndex)
    {
        return NativeMethods.Native_2390(mHandle, shapeIndex);
    }

    public static int MV1GetTriangleListNum(int mHandle)
    {
        return NativeMethods.Native_2391(mHandle);
    }

    public static int MV1GetTriangleListVertexType(int mHandle, int tListIndex)
    {
        return NativeMethods.Native_2392(mHandle, tListIndex);
    }

    public static int MV1GetTriangleListPolygonNum(int mHandle, int tListIndex)
    {
        return NativeMethods.Native_2393(mHandle, tListIndex);
    }

    public static int MV1GetTriangleListVertexNum(int mHandle, int tListIndex)
    {
        return NativeMethods.Native_2394(mHandle, tListIndex);
    }

    public static int MV1GetTriangleListLocalWorldMatrixNum(int mHandle, int tListIndex)
    {
        return NativeMethods.Native_2395(mHandle, tListIndex);
    }

    public static MATRIX MV1GetTriangleListLocalWorldMatrix(int mHandle, int tListIndex, int lWMatrixIndex)
    {
        return NativeMethods.Native_2396(mHandle, tListIndex, lWMatrixIndex);
    }

    public static int MV1GetTriangleListPolygonVertexPosition(int mHandle, int tListIndex, int polygonIndex, VECTOR[]? vertexPositionArray = null, float[]? matrixWeightArray = null)
    {
        return NativeMethods.Native_2397(mHandle, tListIndex, polygonIndex, vertexPositionArray, matrixWeightArray);
    }

    public static int MV1GetTriangleListUseMaterial(int mHandle, int tListIndex)
    {
        return NativeMethods.Native_2398(mHandle, tListIndex);
    }

    public static int MV1SetupCollInfo(int mHandle, int frameIndex = -1, int xDivNum = 32, int yDivNum = 8, int zDivNum = 32, int meshIndex = -1)
    {
        return NativeMethods.Native_2399(mHandle, frameIndex, xDivNum, yDivNum, zDivNum, meshIndex);
    }

    public static int MV1TerminateCollInfo(int mHandle, int frameIndex = -1, int meshIndex = -1)
    {
        return NativeMethods.Native_2400(mHandle, frameIndex, meshIndex);
    }

    public static int MV1RefreshCollInfo(int mHandle, int frameIndex = -1, int meshIndex = -1)
    {
        return NativeMethods.Native_2401(mHandle, frameIndex, meshIndex);
    }

    public static MV1_COLL_RESULT_POLY MV1CollCheck_Line(int mHandle, int frameIndex, VECTOR posStart, VECTOR posEnd, int meshIndex = -1)
    {
        return NativeMethods.Native_2402(mHandle, frameIndex, posStart, posEnd, meshIndex);
    }

    public static MV1_COLL_RESULT_POLY_DIM MV1CollCheck_LineDim(int mHandle, int frameIndex, VECTOR posStart, VECTOR posEnd, int meshIndex = -1)
    {
        return NativeMethods.Native_2403(mHandle, frameIndex, posStart, posEnd, meshIndex);
    }

    public static MV1_COLL_RESULT_POLY_DIM MV1CollCheck_Sphere(int mHandle, int frameIndex, VECTOR centerPos, float r, int meshIndex = -1)
    {
        return NativeMethods.Native_2404(mHandle, frameIndex, centerPos, r, meshIndex);
    }

    public static MV1_COLL_RESULT_POLY_DIM MV1CollCheck_Capsule(int mHandle, int frameIndex, VECTOR pos1, VECTOR pos2, float r, int meshIndex = -1)
    {
        return NativeMethods.Native_2405(mHandle, frameIndex, pos1, pos2, r, meshIndex);
    }

    public static MV1_COLL_RESULT_POLY_DIM MV1CollCheck_Triangle(int mHandle, int frameIndex, VECTOR pos1, VECTOR pos2, VECTOR pos3, int meshIndex = -1)
    {
        return NativeMethods.Native_2406(mHandle, frameIndex, pos1, pos2, pos3, meshIndex);
    }

    public static MV1_COLL_RESULT_POLY MV1CollCheck_GetResultPoly(MV1_COLL_RESULT_POLY_DIM resultPolyDim, int polyNo)
    {
        return NativeMethods.Native_2407(resultPolyDim, polyNo);
    }

    public static int MV1CollResultPolyDimTerminate(MV1_COLL_RESULT_POLY_DIM resultPolyDim)
    {
        return NativeMethods.Native_2408(resultPolyDim);
    }

    public static int MV1SetupReferenceMesh(int mHandle, int frameIndex, int isTransform, int isPositionOnly = FALSE, int meshIndex = -1)
    {
        return NativeMethods.Native_2409(mHandle, frameIndex, isTransform, isPositionOnly, meshIndex);
    }

    public static int MV1TerminateReferenceMesh(int mHandle, int frameIndex, int isTransform, int isPositionOnly = FALSE, int meshIndex = -1)
    {
        return NativeMethods.Native_2410(mHandle, frameIndex, isTransform, isPositionOnly, meshIndex);
    }

    public static int MV1RefreshReferenceMesh(int mHandle, int frameIndex, int isTransform, int isPositionOnly = FALSE, int meshIndex = -1)
    {
        return NativeMethods.Native_2411(mHandle, frameIndex, isTransform, isPositionOnly, meshIndex);
    }

    public static MV1_REF_POLYGONLIST MV1GetReferenceMesh(int mHandle, int frameIndex, int isTransform, int isPositionOnly = FALSE, int meshIndex = -1)
    {
        return NativeMethods.Native_2412(mHandle, frameIndex, isTransform, isPositionOnly, meshIndex);
    }

    public static int Live2D_SetCubism4CoreDLLPath([MarshalAs(UnmanagedType.LPWStr)] string? coreDLLFilePath)
    {
        return NativeMethods.Native_2413(coreDLLFilePath);
    }

    public static int Live2D_SetCubism4CoreDLLPathWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? coreDLLFilePath, nuint coreDLLFilePathLength)
    {
        return NativeMethods.Native_2414(coreDLLFilePath, coreDLLFilePathLength);
    }

    public static int Live2D_SetCubism3CoreDLLPath([MarshalAs(UnmanagedType.LPWStr)] string? coreDLLFilePath)
    {
        return NativeMethods.Native_2415(coreDLLFilePath);
    }

    public static int Live2D_SetCubism3CoreDLLPathWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? coreDLLFilePath, nuint coreDLLFilePathLength)
    {
        return NativeMethods.Native_2416(coreDLLFilePath, coreDLLFilePathLength);
    }

    public static int Live2D_RenderBegin()
    {
        return NativeMethods.Native_2417();
    }

    public static int Live2D_RenderEnd()
    {
        return NativeMethods.Native_2418();
    }

    public static int Live2D_LoadModel([MarshalAs(UnmanagedType.LPWStr)] string? filePath)
    {
        return NativeMethods.Native_2419(filePath);
    }

    public static int Live2D_LoadModelWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? filePath, nuint filePathLength)
    {
        return NativeMethods.Native_2420(filePath, filePathLength);
    }

    public static int Live2D_DeleteModel(int live2DModelHandle)
    {
        return NativeMethods.Native_2421(live2DModelHandle);
    }

    public static int Live2D_InitModel()
    {
        return NativeMethods.Native_2422();
    }

    public static int Live2D_SetUserShader(int targetShader, int shaderHandle = -1)
    {
        return NativeMethods.Native_2423(targetShader, shaderHandle);
    }

    public static int Live2D_DrawCallback(nint callback, nint userData)
    {
        return NativeMethods.Native_2424(callback, userData);
    }

    public static int Live2D_SetUseAutoScaling(int useFlag)
    {
        return NativeMethods.Native_2425(useFlag);
    }

    public static int Live2D_SetUseAutoCentering(int useFlag)
    {
        return NativeMethods.Native_2426(useFlag);
    }

    public static int Live2D_SetUseReverseYAxis(int useFlag)
    {
        return NativeMethods.Native_2427(useFlag);
    }

    public static int Live2D_Model_Update(int live2DModelHandle, float deltaTimeSeconds)
    {
        return NativeMethods.Native_2428(live2DModelHandle, deltaTimeSeconds);
    }

    public static int Live2D_Model_SetTranslate(int live2DModelHandle, float x, float y)
    {
        return NativeMethods.Native_2429(live2DModelHandle, x, y);
    }

    public static int Live2D_Model_SetExtendRate(int live2DModelHandle, float exRateX, float exRateY)
    {
        return NativeMethods.Native_2430(live2DModelHandle, exRateX, exRateY);
    }

    public static int Live2D_Model_SetRotate(int live2DModelHandle, float rotAngle)
    {
        return NativeMethods.Native_2431(live2DModelHandle, rotAngle);
    }

    public static int Live2D_Model_Draw(int live2DModelHandle)
    {
        return NativeMethods.Native_2432(live2DModelHandle);
    }

    public static int Live2D_Model_StartMotion(int live2DModelHandle, [MarshalAs(UnmanagedType.LPWStr)] string? group, int no, float fadeInSeconds = -1.0f, float fadeOutSeconds = -1.0f, int isLoopFadeIn = TRUE, int isLoop = FALSE)
    {
        return NativeMethods.Native_2433(live2DModelHandle, group, no, fadeInSeconds, fadeOutSeconds, isLoopFadeIn, isLoop);
    }

    public static int Live2D_Model_StartMotionWithStrLen(int live2DModelHandle, [MarshalAs(UnmanagedType.LPWStr)] string? group, nuint groupLength, int no, float fadeInSeconds = -1.0f, float fadeOutSeconds = -1.0f, int isLoopFadeIn = TRUE, int isLoop = FALSE)
    {
        return NativeMethods.Native_2434(live2DModelHandle, group, groupLength, no, fadeInSeconds, fadeOutSeconds, isLoopFadeIn, isLoop);
    }

    public static int Live2D_Model_GetLastPlayMotionNo(int live2DModelHandle)
    {
        return NativeMethods.Native_2435(live2DModelHandle);
    }

    public static int Live2D_Model_IsMotionFinished(int live2DModelHandle)
    {
        return NativeMethods.Native_2436(live2DModelHandle);
    }

    public static float Live2D_Model_GetMotionPlayTime(int live2DModelHandle)
    {
        return NativeMethods.Native_2437(live2DModelHandle);
    }

    public static int Live2D_Model_SetExpression(int live2DModelHandle, [MarshalAs(UnmanagedType.LPWStr)] string? expressionID)
    {
        return NativeMethods.Native_2438(live2DModelHandle, expressionID);
    }

    public static int Live2D_Model_SetExpressionWithStrLen(int live2DModelHandle, [MarshalAs(UnmanagedType.LPWStr)] string? expressionID, nuint expressionIDLength)
    {
        return NativeMethods.Native_2439(live2DModelHandle, expressionID, expressionIDLength);
    }

    public static int Live2D_Model_HitTest(int live2DModelHandle, [MarshalAs(UnmanagedType.LPWStr)] string? hitAreaName, float x, float y)
    {
        return NativeMethods.Native_2440(live2DModelHandle, hitAreaName, x, y);
    }

    public static int Live2D_Model_HitTestWithStrLen(int live2DModelHandle, [MarshalAs(UnmanagedType.LPWStr)] string? hitAreaName, nuint hitAreaNameLength, float x, float y)
    {
        return NativeMethods.Native_2441(live2DModelHandle, hitAreaName, hitAreaNameLength, x, y);
    }

    public static int Live2D_Model_GetParameterCount(int live2DModelHandle)
    {
        return NativeMethods.Native_2442(live2DModelHandle);
    }

    public static string? Live2D_Model_GetParameterId(int live2DModelHandle, int index)
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_2443(live2DModelHandle, index));
    }

    public static float Live2D_Model_GetParameterValue(int live2DModelHandle, [MarshalAs(UnmanagedType.LPWStr)] string? parameterId)
    {
        return NativeMethods.Native_2444(live2DModelHandle, parameterId);
    }

    public static float Live2D_Model_GetParameterValueWithStrLen(int live2DModelHandle, [MarshalAs(UnmanagedType.LPWStr)] string? parameterId, nuint parameterIdLength)
    {
        return NativeMethods.Native_2445(live2DModelHandle, parameterId, parameterIdLength);
    }

    public static int Live2D_Model_SetParameterValue(int live2DModelHandle, [MarshalAs(UnmanagedType.LPWStr)] string? parameterId, float value)
    {
        return NativeMethods.Native_2446(live2DModelHandle, parameterId, value);
    }

    public static int Live2D_Model_SetParameterValueWithStrLen(int live2DModelHandle, [MarshalAs(UnmanagedType.LPWStr)] string? parameterId, nuint parameterIdLength, float value)
    {
        return NativeMethods.Native_2447(live2DModelHandle, parameterId, parameterIdLength, value);
    }

    public static int Live2D_Model_GetHitAreasCount(int live2DModelHandle)
    {
        return NativeMethods.Native_2448(live2DModelHandle);
    }

    public static string? Live2D_Model_GetHitAreaName(int live2DModelHandle, int index)
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_2449(live2DModelHandle, index));
    }

    public static string? Live2D_Model_GetPhysicsFileName(int live2DModelHandle)
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_2450(live2DModelHandle));
    }

    public static string? Live2D_Model_GetPoseFileName(int live2DModelHandle)
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_2451(live2DModelHandle));
    }

    public static int Live2D_Model_GetExpressionCount(int live2DModelHandle)
    {
        return NativeMethods.Native_2452(live2DModelHandle);
    }

    public static string? Live2D_Model_GetExpressionName(int live2DModelHandle, int index)
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_2453(live2DModelHandle, index));
    }

    public static string? Live2D_Model_GetExpressionFileName(int live2DModelHandle, int index)
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_2454(live2DModelHandle, index));
    }

    public static int Live2D_Model_GetMotionGroupCount(int live2DModelHandle)
    {
        return NativeMethods.Native_2455(live2DModelHandle);
    }

    public static string? Live2D_Model_GetMotionGroupName(int live2DModelHandle, int index)
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_2456(live2DModelHandle, index));
    }

    public static int Live2D_Model_GetMotionCount(int live2DModelHandle, [MarshalAs(UnmanagedType.LPWStr)] string? groupName)
    {
        return NativeMethods.Native_2457(live2DModelHandle, groupName);
    }

    public static int Live2D_Model_GetMotionCountWithStrLen(int live2DModelHandle, [MarshalAs(UnmanagedType.LPWStr)] string? groupName, nuint groupNameLength)
    {
        return NativeMethods.Native_2458(live2DModelHandle, groupName, groupNameLength);
    }

    public static string? Live2D_Model_GetMotionFileName(int live2DModelHandle, [MarshalAs(UnmanagedType.LPWStr)] string? groupName, int index)
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_2459(live2DModelHandle, groupName, index));
    }

    public static string? Live2D_Model_GetMotionFileNameWithStrLen(int live2DModelHandle, [MarshalAs(UnmanagedType.LPWStr)] string? groupName, nuint groupNameLength, int index)
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_2460(live2DModelHandle, groupName, groupNameLength, index));
    }

    public static string? Live2D_Model_GetMotionSoundFileName(int live2DModelHandle, [MarshalAs(UnmanagedType.LPWStr)] string? groupName, int index)
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_2461(live2DModelHandle, groupName, index));
    }

    public static string? Live2D_Model_GetMotionSoundFileNameWithStrLen(int live2DModelHandle, [MarshalAs(UnmanagedType.LPWStr)] string? groupName, nuint groupNameLength, int index)
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_2462(live2DModelHandle, groupName, groupNameLength, index));
    }

    public static float Live2D_Model_GetMotionFadeInTimeValue(int live2DModelHandle, [MarshalAs(UnmanagedType.LPWStr)] string? groupName, int index)
    {
        return NativeMethods.Native_2463(live2DModelHandle, groupName, index);
    }

    public static float Live2D_Model_GetMotionFadeInTimeValueWithStrLen(int live2DModelHandle, [MarshalAs(UnmanagedType.LPWStr)] string? groupName, nuint groupNameLength, int index)
    {
        return NativeMethods.Native_2464(live2DModelHandle, groupName, groupNameLength, index);
    }

    public static float Live2D_Model_GetMotionFadeOutTimeValue(int live2DModelHandle, [MarshalAs(UnmanagedType.LPWStr)] string? groupName, int index)
    {
        return NativeMethods.Native_2465(live2DModelHandle, groupName, index);
    }

    public static float Live2D_Model_GetMotionFadeOutTimeValueWithStrLen(int live2DModelHandle, [MarshalAs(UnmanagedType.LPWStr)] string? groupName, nuint groupNameLength, int index)
    {
        return NativeMethods.Native_2466(live2DModelHandle, groupName, groupNameLength, index);
    }

    public static string? Live2D_Model_GetUserDataFile(int live2DModelHandle)
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_2467(live2DModelHandle));
    }

    public static int Live2D_Model_GetEyeBlinkParameterCount(int live2DModelHandle)
    {
        return NativeMethods.Native_2468(live2DModelHandle);
    }

    public static string? Live2D_Model_GetEyeBlinkParameterId(int live2DModelHandle, int index)
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_2469(live2DModelHandle, index));
    }

    public static int Live2D_Model_GetLipSyncParameterCount(int live2DModelHandle)
    {
        return NativeMethods.Native_2470(live2DModelHandle);
    }

    public static string? Live2D_Model_GetLipSyncParameterId(int live2DModelHandle, int index)
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_2471(live2DModelHandle, index));
    }

    public static float Live2D_Model_GetCanvasWidth(int live2DModelHandle)
    {
        return NativeMethods.Native_2472(live2DModelHandle);
    }

    public static float Live2D_Model_GetCanvasHeight(int live2DModelHandle)
    {
        return NativeMethods.Native_2473(live2DModelHandle);
    }

    public static int GetResourceInfo([MarshalAs(UnmanagedType.LPWStr)] string? resourceName, [MarshalAs(UnmanagedType.LPWStr)] string? resourceType, nint dataPointerP, nint dataSizeP)
    {
        return NativeMethods.Native_2474(resourceName, resourceType, dataPointerP, dataSizeP);
    }

    public static int GetResourceInfoWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? resourceName, nuint resourceNameLength, [MarshalAs(UnmanagedType.LPWStr)] string? resourceType, nuint resourceTypeLength, nint dataPointerP, nint dataSizeP)
    {
        return NativeMethods.Native_2475(resourceName, resourceNameLength, resourceType, resourceTypeLength, dataPointerP, dataSizeP);
    }

    public static string? GetResourceIDString(int resourceID)
    {
        return Marshal.PtrToStringUni(NativeMethods.Native_2476(resourceID));
    }

    public static int GetWindowCRect(nint rectBuf)
    {
        return NativeMethods.Native_2477(rectBuf);
    }

    public static int GetWindowClientRect(nint rectBuf)
    {
        return NativeMethods.Native_2478(rectBuf);
    }

    public static int GetWindowFrameRect(nint rectBuf)
    {
        return NativeMethods.Native_2479(rectBuf);
    }

    public static int GetWindowActiveFlag()
    {
        return NativeMethods.Native_2480();
    }

    public static int GetWindowMinSizeFlag()
    {
        return NativeMethods.Native_2481();
    }

    public static int GetWindowMaxSizeFlag()
    {
        return NativeMethods.Native_2482();
    }

    public static int GetActiveFlag()
    {
        return NativeMethods.Native_2483();
    }

    public static nint GetMainWindowHandle()
    {
        return NativeMethods.Native_2484();
    }

    public static int GetWindowModeFlag()
    {
        return NativeMethods.Native_2485();
    }

    public static int GetDefaultState(nint sizeX, nint sizeY, nint colorBitDepth, nint refreshRate, nint leftTopX, nint leftTopY, nint pixelSizeX, nint pixelSizeY, nint xDpi, nint yDpi)
    {
        return NativeMethods.Native_2486(sizeX, sizeY, colorBitDepth, refreshRate, leftTopX, leftTopY, pixelSizeX, pixelSizeY, xDpi, yDpi);
    }

    public static int GetMonitorDpi(nint xDpi, nint yDpi, int monitorIndex)
    {
        return NativeMethods.Native_2487(xDpi, yDpi, monitorIndex);
    }

    public static int GetNoActiveState(int resetFlag)
    {
        return NativeMethods.Native_2488(resetFlag);
    }

    public static int GetMouseDispFlag()
    {
        return NativeMethods.Native_2489();
    }

    public static int GetAlwaysRunFlag()
    {
        return NativeMethods.Native_2490();
    }

    public static int GetSystemInfo_(nint dxLibVer, nint directXVer, nint windowsVer)
    {
        return NativeMethods.Native_2491(dxLibVer, directXVer, windowsVer);
    }

    public static int GetPcInfo(nint oSString, nint directXString, nint cPUString, nint cPUSpeed, nint freeMemorySize, nint totalMemorySize, nint videoDriverFileName, nint videoDriverString, nint freeVideoMemorySize, nint totalVideoMemorySize)
    {
        return NativeMethods.Native_2492(oSString, directXString, cPUString, cPUSpeed, freeMemorySize, totalMemorySize, videoDriverFileName, videoDriverString, freeVideoMemorySize, totalVideoMemorySize);
    }

    public static int GetWindowOSVersion()
    {
        return NativeMethods.Native_2493();
    }

    public static int GetUseMMXFlag()
    {
        return NativeMethods.Native_2494();
    }

    public static int GetUseSSEFlag()
    {
        return NativeMethods.Native_2495();
    }

    public static int GetUseSSE2Flag()
    {
        return NativeMethods.Native_2496();
    }

    public static int GetWindowCloseFlag()
    {
        return NativeMethods.Native_2497();
    }

    public static nint GetTaskInstance()
    {
        return NativeMethods.Native_2498();
    }

    public static int GetUseWindowRgnFlag()
    {
        return NativeMethods.Native_2499();
    }

    public static int GetWindowSizeChangeEnableFlag(nint fitScreen)
    {
        return NativeMethods.Native_2500(fitScreen);
    }

    public static double GetWindowSizeExtendRate(nint exRateX, nint exRateY)
    {
        return NativeMethods.Native_2501(exRateX, exRateY);
    }

    public static int GetWindowSize(nint width, nint height)
    {
        return NativeMethods.Native_2502(width, height);
    }

    public static int GetWindowEdgeWidth(nint leftWidth, nint rightWidth, nint topWidth, nint bottomWidth)
    {
        return NativeMethods.Native_2503(leftWidth, rightWidth, topWidth, bottomWidth);
    }

    public static int GetWindowPosition(nint x, nint y)
    {
        return NativeMethods.Native_2504(x, y);
    }

    public static int GetWindowUserCloseFlag(int stateResetFlag)
    {
        return NativeMethods.Native_2505(stateResetFlag);
    }

    public static int CheckWindowMaximizeButtonInput(int stateResetFlag)
    {
        return NativeMethods.Native_2506(stateResetFlag);
    }

    public static int GetNotDrawFlag()
    {
        return NativeMethods.Native_2507();
    }

    public static int GetPaintMessageFlag()
    {
        return NativeMethods.Native_2508();
    }

    public static int GetValidHiPerformanceCounter()
    {
        return NativeMethods.Native_2509();
    }

    public static char GetInputSystemChar(int deleteFlag)
    {
        return NativeMethods.Native_2510(deleteFlag);
    }

    public static int ChangeWindowMode(int flag)
    {
        return NativeMethods.Native_2511(flag);
    }

    public static int SetUseCharSet(int charSet)
    {
        return NativeMethods.Native_2512(charSet);
    }

    public static int LoadPauseGraph([MarshalAs(UnmanagedType.LPWStr)] string? fileName)
    {
        return NativeMethods.Native_2513(fileName);
    }

    public static int LoadPauseGraphWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength)
    {
        return NativeMethods.Native_2514(fileName, fileNameLength);
    }

    public static int LoadPauseGraphFromMem(nint memImage, int memImageSize)
    {
        return NativeMethods.Native_2515(memImage, memImageSize);
    }

    public static int SetActiveStateChangeCallBackFunction(nint callBackFunction, nint userData)
    {
        return NativeMethods.Native_2516(callBackFunction, userData);
    }

    public static int SetWindowText([MarshalAs(UnmanagedType.LPWStr)] string? windowText)
    {
        return NativeMethods.Native_2517(windowText);
    }

    public static int SetWindowTextDX([MarshalAs(UnmanagedType.LPWStr)] string? windowText)
    {
        return NativeMethods.Native_2518(windowText);
    }

    public static int SetWindowTextWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? windowText, nuint windowTextLength)
    {
        return NativeMethods.Native_2519(windowText, windowTextLength);
    }

    public static int SetMainWindowText([MarshalAs(UnmanagedType.LPWStr)] string? windowText)
    {
        return NativeMethods.Native_2520(windowText);
    }

    public static int SetMainWindowTextWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? windowText, nuint windowTextLength)
    {
        return NativeMethods.Native_2521(windowText, windowTextLength);
    }

    public static int SetMainWindowClassName([MarshalAs(UnmanagedType.LPWStr)] string? className)
    {
        return NativeMethods.Native_2522(className);
    }

    public static int SetMainWindowClassNameWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? className, nuint classNameLength)
    {
        return NativeMethods.Native_2523(className, classNameLength);
    }

    public static int SetWindowIconID(int iD)
    {
        return NativeMethods.Native_2524(iD);
    }

    public static int SetWindowIconHandle(nint icon)
    {
        return NativeMethods.Native_2525(icon);
    }

    public static int SetUseASyncChangeWindowModeFunction(int flag, nint callBackFunction, nint data)
    {
        return NativeMethods.Native_2526(flag, callBackFunction, data);
    }

    public static int SetShutdownCallbackFunction(nint callbackFunction, nint data, [MarshalAs(UnmanagedType.LPWStr)] string? message)
    {
        return NativeMethods.Native_2527(callbackFunction, data, message);
    }

    public static int SetWindowStyleMode(int mode)
    {
        return NativeMethods.Native_2528(mode);
    }

    public static int SetWindowZOrder(int zType, int windowActivateFlag)
    {
        return NativeMethods.Native_2529(zType, windowActivateFlag);
    }

    public static int SetWindowSizeChangeEnableFlag(int flag, int fitScreen)
    {
        return NativeMethods.Native_2530(flag, fitScreen);
    }

    public static int SetWindowSizeExtendRate(double exRateX, double exRateY)
    {
        return NativeMethods.Native_2531(exRateX, exRateY);
    }

    public static int SetWindowSize(int width, int height)
    {
        return NativeMethods.Native_2532(width, height);
    }

    public static int SetWindowMaxSize(int maxWidth, int maxHeight)
    {
        return NativeMethods.Native_2533(maxWidth, maxHeight);
    }

    public static int SetWindowMinSize(int minWidth, int minHeight)
    {
        return NativeMethods.Native_2534(minWidth, minHeight);
    }

    public static int SetWindowPosition(int x, int y)
    {
        return NativeMethods.Native_2535(x, y);
    }

    public static int SetSysCommandOffFlag(int flag, [MarshalAs(UnmanagedType.LPWStr)] string? hookDllPath)
    {
        return NativeMethods.Native_2536(flag, hookDllPath);
    }

    public static int SetSysCommandOffFlagWithStrLen(int flag, [MarshalAs(UnmanagedType.LPWStr)] string? hookDllPath, nuint hookDllPathLength)
    {
        return NativeMethods.Native_2537(flag, hookDllPath, hookDllPathLength);
    }

    public static int SetWindowMaximizeButtonBehavior(int behaviorType)
    {
        return NativeMethods.Native_2538(behaviorType);
    }

    public static int SetHookWinProc(nint winProc)
    {
        return NativeMethods.Native_2539(winProc);
    }

    public static int SetUseHookWinProcReturnValue(int useFlag)
    {
        return NativeMethods.Native_2540(useFlag);
    }

    public static int SetDoubleStartValidFlag(int flag)
    {
        return NativeMethods.Native_2541(flag);
    }

    public static int CheckDoubleStart()
    {
        return NativeMethods.Native_2542();
    }

    public static int AddMessageTakeOverWindow(nint window)
    {
        return NativeMethods.Native_2543(window);
    }

    public static int SubMessageTakeOverWindow(nint window)
    {
        return NativeMethods.Native_2544(window);
    }

    public static int SetWindowInitPosition(int x, int y)
    {
        return NativeMethods.Native_2545(x, y);
    }

    public static int SetNotWinFlag(int flag)
    {
        return NativeMethods.Native_2546(flag);
    }

    public static int SetDialogBoxHandle(nint windowHandle)
    {
        return NativeMethods.Native_2547(windowHandle);
    }

    public static int SetWindowVisibleFlag(int flag)
    {
        return NativeMethods.Native_2548(flag);
    }

    public static int SetWindowMinimizeFlag(int flag)
    {
        return NativeMethods.Native_2549(flag);
    }

    public static int SetWindowUserCloseEnableFlag(int flag)
    {
        return NativeMethods.Native_2550(flag);
    }

    public static int SetUseBorderlessWindowFlag(int flag)
    {
        return NativeMethods.Native_2551(flag);
    }

    public static int SetDxLibEndPostQuitMessageFlag(int flag)
    {
        return NativeMethods.Native_2552(flag);
    }

    public static int SetUserWindow(nint windowHandle)
    {
        return NativeMethods.Native_2553(windowHandle);
    }

    public static int SetUserChildWindow(nint windowHandle)
    {
        return NativeMethods.Native_2554(windowHandle);
    }

    public static int SetUserWindowMessageProcessDXLibFlag(int flag)
    {
        return NativeMethods.Native_2555(flag);
    }

    public static int SetUseFPUPreserveFlag(int flag)
    {
        return NativeMethods.Native_2556(flag);
    }

    public static int SetValidMousePointerWindowOutClientAreaMoveFlag(int flag)
    {
        return NativeMethods.Native_2557(flag);
    }

    public static int SetUseBackBufferTransColorFlag(int flag)
    {
        return NativeMethods.Native_2558(flag);
    }

    public static int SetUseUpdateLayerdWindowFlag(int flag)
    {
        return NativeMethods.Native_2559(flag);
    }

    public static int SetUseMouseEventTransparentWindowFlag(int flag)
    {
        return NativeMethods.Native_2560(flag);
    }

    public static int SetResourceModule(nint resourceModule)
    {
        return NativeMethods.Native_2561(resourceModule);
    }

    public static int SetUseDxLibWM_PAINTProcess(int flag)
    {
        return NativeMethods.Native_2562(flag);
    }

    public static int SetWindows10_WM_CHAR_CancelTime(int milliSecond)
    {
        return NativeMethods.Native_2563(milliSecond);
    }

    public static int SetUseWindows10_WM_CHAR_CancelTime(int flag)
    {
        return NativeMethods.Native_2564(flag);
    }

    public static int SetDragFileValidFlag(int flag)
    {
        return NativeMethods.Native_2565(flag);
    }

    public static int DragFileInfoClear()
    {
        return NativeMethods.Native_2566();
    }

    public static int GetDragFilePath(nint filePathBuffer, int filePathBufferBytes)
    {
        return NativeMethods.Native_2567(filePathBuffer, filePathBufferBytes);
    }

    public static int GetDragFileNum()
    {
        return NativeMethods.Native_2568();
    }

    public static nint CreateRgnFromGraph(int width, int height, nint maskData, int pitch, int byteValue)
    {
        return NativeMethods.Native_2569(width, height, maskData, pitch, byteValue);
    }

    public static nint CreateRgnFromBaseImage(nint baseImage, int transColorR, int transColorG, int transColorB)
    {
        return NativeMethods.Native_2570(baseImage, transColorR, transColorG, transColorB);
    }

    public static int SetWindowRgnGraph([MarshalAs(UnmanagedType.LPWStr)] string? fileName)
    {
        return NativeMethods.Native_2571(fileName);
    }

    public static int SetWindowRgnGraphWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength)
    {
        return NativeMethods.Native_2572(fileName, fileNameLength);
    }

    public static int UpdateTransColorWindowRgn()
    {
        return NativeMethods.Native_2573();
    }

    public static int SetupToolBar([MarshalAs(UnmanagedType.LPWStr)] string? bitmapName, int divNum, int resourceID)
    {
        return NativeMethods.Native_2574(bitmapName, divNum, resourceID);
    }

    public static int SetupToolBarWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? bitmapName, nuint bitmapNameLength, int divNum, int resourceID)
    {
        return NativeMethods.Native_2575(bitmapName, bitmapNameLength, divNum, resourceID);
    }

    public static int AddToolBarButton(int type, int state, int imageIndex, int iD)
    {
        return NativeMethods.Native_2576(type, state, imageIndex, iD);
    }

    public static int AddToolBarSep()
    {
        return NativeMethods.Native_2577();
    }

    public static int GetToolBarButtonState(int iD)
    {
        return NativeMethods.Native_2578(iD);
    }

    public static int SetToolBarButtonState(int iD, int state)
    {
        return NativeMethods.Native_2579(iD, state);
    }

    public static int DeleteAllToolBarButton()
    {
        return NativeMethods.Native_2580();
    }

    public static int SetUseMenuFlag(int flag)
    {
        return NativeMethods.Native_2581(flag);
    }

    public static int SetUseKeyAccelFlag(int flag)
    {
        return NativeMethods.Native_2582(flag);
    }

    public static int AddKeyAccel([MarshalAs(UnmanagedType.LPWStr)] string? itemName, int itemID, int keyCode, int ctrlFlag, int altFlag, int shiftFlag)
    {
        return NativeMethods.Native_2583(itemName, itemID, keyCode, ctrlFlag, altFlag, shiftFlag);
    }

    public static int AddKeyAccelWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? itemName, nuint itemNameLength, int itemID, int keyCode, int ctrlFlag, int altFlag, int shiftFlag)
    {
        return NativeMethods.Native_2584(itemName, itemNameLength, itemID, keyCode, ctrlFlag, altFlag, shiftFlag);
    }

    public static int AddKeyAccel_Name([MarshalAs(UnmanagedType.LPWStr)] string? itemName, int keyCode, int ctrlFlag, int altFlag, int shiftFlag)
    {
        return NativeMethods.Native_2585(itemName, keyCode, ctrlFlag, altFlag, shiftFlag);
    }

    public static int AddKeyAccel_NameWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? itemName, nuint itemNameLength, int keyCode, int ctrlFlag, int altFlag, int shiftFlag)
    {
        return NativeMethods.Native_2586(itemName, itemNameLength, keyCode, ctrlFlag, altFlag, shiftFlag);
    }

    public static int AddKeyAccel_ID(int itemID, int keyCode, int ctrlFlag, int altFlag, int shiftFlag)
    {
        return NativeMethods.Native_2587(itemID, keyCode, ctrlFlag, altFlag, shiftFlag);
    }

    public static int ClearKeyAccel()
    {
        return NativeMethods.Native_2588();
    }

    public static int AddMenuItem(int addType, [MarshalAs(UnmanagedType.LPWStr)] string? itemName, int itemID, int separatorFlag, [MarshalAs(UnmanagedType.LPWStr)] string? newItemName, int newItemID)
    {
        return NativeMethods.Native_2589(addType, itemName, itemID, separatorFlag, newItemName, newItemID);
    }

    public static int AddMenuItemWithStrLen(int addType, [MarshalAs(UnmanagedType.LPWStr)] string? itemName, nuint itemNameLength, int itemID, int separatorFlag, [MarshalAs(UnmanagedType.LPWStr)] string? newItemName, nuint newItemNameLength, int newItemID)
    {
        return NativeMethods.Native_2590(addType, itemName, itemNameLength, itemID, separatorFlag, newItemName, newItemNameLength, newItemID);
    }

    public static int DeleteMenuItem([MarshalAs(UnmanagedType.LPWStr)] string? itemName, int itemID)
    {
        return NativeMethods.Native_2591(itemName, itemID);
    }

    public static int DeleteMenuItemWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? itemName, nuint itemNameLength, int itemID)
    {
        return NativeMethods.Native_2592(itemName, itemNameLength, itemID);
    }

    public static int CheckMenuItemSelect([MarshalAs(UnmanagedType.LPWStr)] string? itemName, int itemID)
    {
        return NativeMethods.Native_2593(itemName, itemID);
    }

    public static int CheckMenuItemSelectWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? itemName, nuint itemNameLength, int itemID)
    {
        return NativeMethods.Native_2594(itemName, itemNameLength, itemID);
    }

    public static int SetMenuItemEnable([MarshalAs(UnmanagedType.LPWStr)] string? itemName, int itemID, int enableFlag)
    {
        return NativeMethods.Native_2595(itemName, itemID, enableFlag);
    }

    public static int SetMenuItemEnableWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? itemName, nuint itemNameLength, int itemID, int enableFlag)
    {
        return NativeMethods.Native_2596(itemName, itemNameLength, itemID, enableFlag);
    }

    public static int SetMenuItemMark([MarshalAs(UnmanagedType.LPWStr)] string? itemName, int itemID, int mark)
    {
        return NativeMethods.Native_2597(itemName, itemID, mark);
    }

    public static int SetMenuItemMarkWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? itemName, nuint itemNameLength, int itemID, int mark)
    {
        return NativeMethods.Native_2598(itemName, itemNameLength, itemID, mark);
    }

    public static int CheckMenuItemSelectAll()
    {
        return NativeMethods.Native_2599();
    }

    public static int AddMenuItem_Name([MarshalAs(UnmanagedType.LPWStr)] string? parentItemName, [MarshalAs(UnmanagedType.LPWStr)] string? newItemName)
    {
        return NativeMethods.Native_2600(parentItemName, newItemName);
    }

    public static int AddMenuItem_NameWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? parentItemName, nuint parentItemNameLength, [MarshalAs(UnmanagedType.LPWStr)] string? newItemName, nuint newItemNameLength)
    {
        return NativeMethods.Native_2601(parentItemName, parentItemNameLength, newItemName, newItemNameLength);
    }

    public static int AddMenuLine_Name([MarshalAs(UnmanagedType.LPWStr)] string? parentItemName)
    {
        return NativeMethods.Native_2602(parentItemName);
    }

    public static int AddMenuLine_NameWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? parentItemName, nuint parentItemNameLength)
    {
        return NativeMethods.Native_2603(parentItemName, parentItemNameLength);
    }

    public static int InsertMenuItem_Name([MarshalAs(UnmanagedType.LPWStr)] string? itemName, [MarshalAs(UnmanagedType.LPWStr)] string? newItemName)
    {
        return NativeMethods.Native_2604(itemName, newItemName);
    }

    public static int InsertMenuItem_NameWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? itemName, nuint itemNameLength, [MarshalAs(UnmanagedType.LPWStr)] string? newItemName, nuint newItemNameLength)
    {
        return NativeMethods.Native_2605(itemName, itemNameLength, newItemName, newItemNameLength);
    }

    public static int InsertMenuLine_Name([MarshalAs(UnmanagedType.LPWStr)] string? itemName)
    {
        return NativeMethods.Native_2606(itemName);
    }

    public static int InsertMenuLine_NameWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? itemName, nuint itemNameLength)
    {
        return NativeMethods.Native_2607(itemName, itemNameLength);
    }

    public static int DeleteMenuItem_Name([MarshalAs(UnmanagedType.LPWStr)] string? itemName)
    {
        return NativeMethods.Native_2608(itemName);
    }

    public static int DeleteMenuItem_NameWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? itemName, nuint itemNameLength)
    {
        return NativeMethods.Native_2609(itemName, itemNameLength);
    }

    public static int CheckMenuItemSelect_Name([MarshalAs(UnmanagedType.LPWStr)] string? itemName)
    {
        return NativeMethods.Native_2610(itemName);
    }

    public static int CheckMenuItemSelect_NameWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? itemName, nuint itemNameLength)
    {
        return NativeMethods.Native_2611(itemName, itemNameLength);
    }

    public static int SetMenuItemEnable_Name([MarshalAs(UnmanagedType.LPWStr)] string? itemName, int enableFlag)
    {
        return NativeMethods.Native_2612(itemName, enableFlag);
    }

    public static int SetMenuItemEnable_NameWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? itemName, nuint itemNameLength, int enableFlag)
    {
        return NativeMethods.Native_2613(itemName, itemNameLength, enableFlag);
    }

    public static int SetMenuItemMark_Name([MarshalAs(UnmanagedType.LPWStr)] string? itemName, int mark)
    {
        return NativeMethods.Native_2614(itemName, mark);
    }

    public static int SetMenuItemMark_NameWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? itemName, nuint itemNameLength, int mark)
    {
        return NativeMethods.Native_2615(itemName, itemNameLength, mark);
    }

    public static int AddMenuItem_ID(int parentItemID, [MarshalAs(UnmanagedType.LPWStr)] string? newItemName, int newItemID)
    {
        return NativeMethods.Native_2616(parentItemID, newItemName, newItemID);
    }

    public static int AddMenuItem_IDWithStrLen(int parentItemID, [MarshalAs(UnmanagedType.LPWStr)] string? newItemName, nuint newItemNameLength, int newItemID)
    {
        return NativeMethods.Native_2617(parentItemID, newItemName, newItemNameLength, newItemID);
    }

    public static int AddMenuLine_ID(int parentItemID)
    {
        return NativeMethods.Native_2618(parentItemID);
    }

    public static int InsertMenuItem_ID(int itemID, int newItemID)
    {
        return NativeMethods.Native_2619(itemID, newItemID);
    }

    public static int InsertMenuLine_ID(int itemID, int newItemID)
    {
        return NativeMethods.Native_2620(itemID, newItemID);
    }

    public static int DeleteMenuItem_ID(int itemID)
    {
        return NativeMethods.Native_2621(itemID);
    }

    public static int CheckMenuItemSelect_ID(int itemID)
    {
        return NativeMethods.Native_2622(itemID);
    }

    public static int SetMenuItemEnable_ID(int itemID, int enableFlag)
    {
        return NativeMethods.Native_2623(itemID, enableFlag);
    }

    public static int SetMenuItemMark_ID(int itemID, int mark)
    {
        return NativeMethods.Native_2624(itemID, mark);
    }

    public static int DeleteMenuItemAll()
    {
        return NativeMethods.Native_2625();
    }

    public static int ClearMenuItemSelect()
    {
        return NativeMethods.Native_2626();
    }

    public static int GetMenuItemID([MarshalAs(UnmanagedType.LPWStr)] string? itemName)
    {
        return NativeMethods.Native_2627(itemName);
    }

    public static int GetMenuItemIDDX([MarshalAs(UnmanagedType.LPWStr)] string? itemName)
    {
        return NativeMethods.Native_2628(itemName);
    }

    public static int GetMenuItemIDWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? itemName, nuint itemNameLength)
    {
        return NativeMethods.Native_2629(itemName, itemNameLength);
    }

    public static int GetMenuItemName(int itemID, nint nameBuffer)
    {
        return NativeMethods.Native_2630(itemID, nameBuffer);
    }

    public static int LoadMenuResource(int menuResourceID)
    {
        return NativeMethods.Native_2631(menuResourceID);
    }

    public static int SetMenuItemSelectCallBackFunction(nint callBackFunction)
    {
        return NativeMethods.Native_2632(callBackFunction);
    }

    public static int SetWindowMenu(int menuID, nint menuProc)
    {
        return NativeMethods.Native_2633(menuID, menuProc);
    }

    public static int SetDisplayMenuFlag(int flag)
    {
        return NativeMethods.Native_2634(flag);
    }

    public static int GetDisplayMenuFlag()
    {
        return NativeMethods.Native_2635();
    }

    public static int GetUseMenuFlag()
    {
        return NativeMethods.Native_2636();
    }

    public static int SetAutoMenuDisplayFlag(int flag)
    {
        return NativeMethods.Native_2637(flag);
    }

    public static int GetWinSockLastError()
    {
        return NativeMethods.Native_2638();
    }

    public static int SetUseTSFFlag(int useFlag)
    {
        return NativeMethods.Native_2639(useFlag);
    }

    public static int SetKeyExclusiveCooperativeLevelFlag(int flag)
    {
        return NativeMethods.Native_2640(flag);
    }

    public static int SetKeyboardNotDirectInputFlag(int flag)
    {
        return NativeMethods.Native_2641(flag);
    }

    public static int SetUseDirectInputFlag(int useFlag)
    {
        return NativeMethods.Native_2642(useFlag);
    }

    public static int SetDirectInputMouseMode(int mode)
    {
        return NativeMethods.Native_2643(mode);
    }

    public static int SetUseXInputFlag(int flag)
    {
        return NativeMethods.Native_2644(flag);
    }

    public static int SetUseXboxControllerDirectInputFlag(int flag)
    {
        return NativeMethods.Native_2645(flag);
    }

    public static int GetJoypadGUID(int padIndex, nint guidInstanceBuffer, nint guidProductBuffer)
    {
        return NativeMethods.Native_2646(padIndex, guidInstanceBuffer, guidProductBuffer);
    }

    public static int GetJoypadName(int inputType, nint instanceNameBuffer, nint productNameBuffer)
    {
        return NativeMethods.Native_2647(inputType, instanceNameBuffer, productNameBuffer);
    }

    public static int ConvertKeyCodeToVirtualKey(int keyCode)
    {
        return NativeMethods.Native_2648(keyCode);
    }

    public static int ConvertVirtualKeyToKeyCode(int virtualKey)
    {
        return NativeMethods.Native_2649(virtualKey);
    }

    public static int LoadGraphToResource(int resourceID)
    {
        return NativeMethods.Native_2650(resourceID);
    }

    public static int LoadDivGraphToResource(int resourceID, int allNum, int xNum, int yNum, int xSize, int ySize, nint handleArray)
    {
        return NativeMethods.Native_2651(resourceID, allNum, xNum, yNum, xSize, ySize, handleArray);
    }

    public static int LoadDivGraphFToResource(int resourceID, int allNum, int xNum, int yNum, float xSize, float ySize, nint handleArray)
    {
        return NativeMethods.Native_2652(resourceID, allNum, xNum, yNum, xSize, ySize, handleArray);
    }

    public static int LoadGraphToResource([MarshalAs(UnmanagedType.LPWStr)] string? resourceName, [MarshalAs(UnmanagedType.LPWStr)] string? resourceType)
    {
        return NativeMethods.Native_2653(resourceName, resourceType);
    }

    public static int LoadGraphToResourceWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? resourceName, nuint resourceNameLength, [MarshalAs(UnmanagedType.LPWStr)] string? resourceType, nuint resourceTypeLength)
    {
        return NativeMethods.Native_2654(resourceName, resourceNameLength, resourceType, resourceTypeLength);
    }

    public static int LoadDivGraphToResource([MarshalAs(UnmanagedType.LPWStr)] string? resourceName, [MarshalAs(UnmanagedType.LPWStr)] string? resourceType, int allNum, int xNum, int yNum, int xSize, int ySize, nint handleArray)
    {
        return NativeMethods.Native_2655(resourceName, resourceType, allNum, xNum, yNum, xSize, ySize, handleArray);
    }

    public static int LoadDivGraphToResourceWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? resourceName, nuint resourceNameLength, [MarshalAs(UnmanagedType.LPWStr)] string? resourceType, nuint resourceTypeLength, int allNum, int xNum, int yNum, int xSize, int ySize, nint handleArray)
    {
        return NativeMethods.Native_2656(resourceName, resourceNameLength, resourceType, resourceTypeLength, allNum, xNum, yNum, xSize, ySize, handleArray);
    }

    public static int LoadDivGraphFToResource([MarshalAs(UnmanagedType.LPWStr)] string? resourceName, [MarshalAs(UnmanagedType.LPWStr)] string? resourceType, int allNum, int xNum, int yNum, float xSize, float ySize, nint handleArray)
    {
        return NativeMethods.Native_2657(resourceName, resourceType, allNum, xNum, yNum, xSize, ySize, handleArray);
    }

    public static int LoadDivGraphFToResourceWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? resourceName, nuint resourceNameLength, [MarshalAs(UnmanagedType.LPWStr)] string? resourceType, nuint resourceTypeLength, int allNum, int xNum, int yNum, float xSize, float ySize, nint handleArray)
    {
        return NativeMethods.Native_2658(resourceName, resourceNameLength, resourceType, resourceTypeLength, allNum, xNum, yNum, xSize, ySize, handleArray);
    }

    public static int LoadGraphToResource2([MarshalAs(UnmanagedType.LPWStr)] string? resourceName, [MarshalAs(UnmanagedType.LPWStr)] string? resourceType)
    {
        return NativeMethods.Native_2659(resourceName, resourceType);
    }

    public static int LoadGraphToResourceWithStrLen2([MarshalAs(UnmanagedType.LPWStr)] string? resourceName, nuint resourceNameLength, [MarshalAs(UnmanagedType.LPWStr)] string? resourceType, nuint resourceTypeLength)
    {
        return NativeMethods.Native_2660(resourceName, resourceNameLength, resourceType, resourceTypeLength);
    }

    public static int LoadDivGraphToResource2([MarshalAs(UnmanagedType.LPWStr)] string? resourceName, [MarshalAs(UnmanagedType.LPWStr)] string? resourceType, int allNum, int xNum, int yNum, int xSize, int ySize, nint handleArray)
    {
        return NativeMethods.Native_2661(resourceName, resourceType, allNum, xNum, yNum, xSize, ySize, handleArray);
    }

    public static int LoadDivGraphToResourceWithStrLen2([MarshalAs(UnmanagedType.LPWStr)] string? resourceName, nuint resourceNameLength, [MarshalAs(UnmanagedType.LPWStr)] string? resourceType, nuint resourceTypeLength, int allNum, int xNum, int yNum, int xSize, int ySize, nint handleArray)
    {
        return NativeMethods.Native_2662(resourceName, resourceNameLength, resourceType, resourceTypeLength, allNum, xNum, yNum, xSize, ySize, handleArray);
    }

    public static int LoadDivGraphFToResource2([MarshalAs(UnmanagedType.LPWStr)] string? resourceName, [MarshalAs(UnmanagedType.LPWStr)] string? resourceType, int allNum, int xNum, int yNum, float xSize, float ySize, nint handleArray)
    {
        return NativeMethods.Native_2663(resourceName, resourceType, allNum, xNum, yNum, xSize, ySize, handleArray);
    }

    public static int LoadDivGraphFToResourceWithStrLen2([MarshalAs(UnmanagedType.LPWStr)] string? resourceName, nuint resourceNameLength, [MarshalAs(UnmanagedType.LPWStr)] string? resourceType, nuint resourceTypeLength, int allNum, int xNum, int yNum, float xSize, float ySize, nint handleArray)
    {
        return NativeMethods.Native_2664(resourceName, resourceNameLength, resourceType, resourceTypeLength, allNum, xNum, yNum, xSize, ySize, handleArray);
    }

    public static int CreateGraphFromID3D11Texture2D(nint pID3D11Texture2D)
    {
        return NativeMethods.Native_2665(pID3D11Texture2D);
    }

    public static nint GetGraphIDirect3DTexture9(int grHandle)
    {
        return NativeMethods.Native_2666(grHandle);
    }

    public static nint GetGraphID3D11Texture2D(int grHandle)
    {
        return NativeMethods.Native_2667(grHandle);
    }

    public static nint GetGraphID3D11RenderTargetView(int grHandle)
    {
        return NativeMethods.Native_2668(grHandle);
    }

    public static nint GetGraphID3D11DepthStencilView(int grHandle)
    {
        return NativeMethods.Native_2669(grHandle);
    }

    public static int BltBackScreenToWindow(nint window, int clientX, int clientY)
    {
        return NativeMethods.Native_2670(window, clientX, clientY);
    }

    public static int BltRectBackScreenToWindow(nint window, RECT backScreenRect, RECT windowClientRect)
    {
        return NativeMethods.Native_2671(window, backScreenRect, windowClientRect);
    }

    public static int SetScreenFlipTargetWindow(nint targetWindow, double scaleX, double scaleY)
    {
        return NativeMethods.Native_2672(targetWindow, scaleX, scaleY);
    }

    public static int GetDesktopScreenGraph(int x1, int y1, int x2, int y2, int grHandle, int destX, int destY)
    {
        return NativeMethods.Native_2673(x1, y1, x2, y2, grHandle, destX, destY);
    }

    public static nint GetDesktopScreenGraphMemImage(int x1, int y1, int x2, int y2, nint width, nint height, nint stride, int colorBitDepth)
    {
        return NativeMethods.Native_2674(x1, y1, x2, y2, width, height, stride, colorBitDepth);
    }

    public static int GetOtherWindowGraph(nint window, int x1, int y1, int x2, int y2, int grHandle, int destX, int destY)
    {
        return NativeMethods.Native_2675(window, x1, y1, x2, y2, grHandle, destX, destY);
    }

    public static int SetMultiThreadFlag(int flag)
    {
        return NativeMethods.Native_2676(flag);
    }

    public static int SetUseDirectDrawDeviceIndex(int index)
    {
        return NativeMethods.Native_2677(index);
    }

    public static int SetAeroDisableFlag(int flag)
    {
        return NativeMethods.Native_2678(flag);
    }

    public static int SetUseDirect3D9Ex(int flag)
    {
        return NativeMethods.Native_2679(flag);
    }

    public static int SetUseDirect3D11(int flag)
    {
        return NativeMethods.Native_2680(flag);
    }

    public static int SetUseDirect3D11MinFeatureLevel(int level)
    {
        return NativeMethods.Native_2681(level);
    }

    public static int SetUseDirect3D11WARPDriver(int flag)
    {
        return NativeMethods.Native_2682(flag);
    }

    public static int SetUseDirect3DVersion(int version)
    {
        return NativeMethods.Native_2683(version);
    }

    public static int GetUseDirect3DVersion()
    {
        return NativeMethods.Native_2684();
    }

    public static int GetUseDirect3D11FeatureLevel()
    {
        return NativeMethods.Native_2685();
    }

    public static int SetUseDirect3D11AdapterIndex(int index)
    {
        return NativeMethods.Native_2686(index);
    }

    public static int SetUseDirect3D11AdapterLUID(nint useLUID)
    {
        return NativeMethods.Native_2687(useLUID);
    }

    public static LUID GetUseDirect3D11AdapterLUID()
    {
        return NativeMethods.Native_2688();
    }

    public static int SetUseDirect3D11BGRASupport(int flag)
    {
        return NativeMethods.Native_2689(flag);
    }

    public static int GetUseDirect3D11BGRASupport()
    {
        return NativeMethods.Native_2690();
    }

    public static int SetUseDirectDrawFlag(int flag)
    {
        return NativeMethods.Native_2691(flag);
    }

    public static int SetUseGDIFlag(int flag)
    {
        return NativeMethods.Native_2692(flag);
    }

    public static int GetUseGDIFlag()
    {
        return NativeMethods.Native_2693();
    }

    public static int SetDDrawUseGuid(nint guid)
    {
        return NativeMethods.Native_2694(guid);
    }

    public static nint GetUseDDrawObj()
    {
        return NativeMethods.Native_2695();
    }

    public static nint GetDirectDrawDeviceGUID(int number)
    {
        return NativeMethods.Native_2696(number);
    }

    public static int GetDirectDrawDeviceDescription(int number, nint stringBuffer)
    {
        return NativeMethods.Native_2697(number, stringBuffer);
    }

    public static int GetDirectDrawDeviceNum()
    {
        return NativeMethods.Native_2698();
    }

    public static nint GetUseDirect3DDevice9()
    {
        return NativeMethods.Native_2699();
    }

    public static nint GetUseDirect3D9BackBufferSurface()
    {
        return NativeMethods.Native_2700();
    }

    public static nint GetUseDirect3D11Device()
    {
        return NativeMethods.Native_2701();
    }

    public static nint GetUseDirect3D11DeviceContext()
    {
        return NativeMethods.Native_2702();
    }

    public static nint GetUseDirect3D11BackBufferTexture2D()
    {
        return NativeMethods.Native_2703();
    }

    public static nint GetUseDirect3D11BackBufferRenderTargetView()
    {
        return NativeMethods.Native_2704();
    }

    public static nint GetUseDirect3D11DepthStencilTexture2D()
    {
        return NativeMethods.Native_2705();
    }

    public static int SetDrawScreen_ID3D11RenderTargetView(nint pID3D11RenderTargetView, nint pID3D11DepthStencilView)
    {
        return NativeMethods.Native_2706(pID3D11RenderTargetView, pID3D11DepthStencilView);
    }

    public static int RefreshDxLibDirect3DSetting()
    {
        return NativeMethods.Native_2707();
    }

    public static int SetUseDirect3D11SwapEffect(int swapEffect)
    {
        return NativeMethods.Native_2708(swapEffect);
    }

    public static int SetUseMediaFoundationFlag(int flag)
    {
        return NativeMethods.Native_2709(flag);
    }

    public static int ColorKaiseki(nint pixelData, nint colorData)
    {
        return NativeMethods.Native_2710(pixelData, colorData);
    }

    public static int BmpBltToMask(nint bmp, int bmpPointX, int bmpPointY, int maskHandle)
    {
        return NativeMethods.Native_2711(bmp, bmpPointX, bmpPointY, maskHandle);
    }

    public static nint AddFontFile([MarshalAs(UnmanagedType.LPWStr)] string? fontFilePath)
    {
        return NativeMethods.Native_2712(fontFilePath);
    }

    public static nint AddFontFileWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fontFilePath, nuint fontFilePathLength)
    {
        return NativeMethods.Native_2713(fontFilePath, fontFilePathLength);
    }

    public static nint AddFontFileFromMem(nint fontFileImage, int fontFileImageSize)
    {
        return NativeMethods.Native_2714(fontFileImage, fontFileImageSize);
    }

    public static int RemoveFontFile(nint fontHandle)
    {
        return NativeMethods.Native_2715(fontHandle);
    }

    public static int CreateFontDataFile([MarshalAs(UnmanagedType.LPWStr)] string? saveFilePath, [MarshalAs(UnmanagedType.LPWStr)] string? fontName, int size, int bitDepth, int thick, int italic, int charSet, [MarshalAs(UnmanagedType.LPWStr)] string? saveCharaList)
    {
        return NativeMethods.Native_2716(saveFilePath, fontName, size, bitDepth, thick, italic, charSet, saveCharaList);
    }

    public static int CreateFontDataFileWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? saveFilePath, nuint saveFilePathLength, [MarshalAs(UnmanagedType.LPWStr)] string? fontName, nuint fontNameLength, int size, int bitDepth, int thick, int italic, int charSet, [MarshalAs(UnmanagedType.LPWStr)] string? saveCharaList, nuint saveCharaListLength)
    {
        return NativeMethods.Native_2717(saveFilePath, saveFilePathLength, fontName, fontNameLength, size, bitDepth, thick, italic, charSet, saveCharaList, saveCharaListLength);
    }

    public static nint CreateDIBGraph([MarshalAs(UnmanagedType.LPWStr)] string? fileName, int reverseFlag, nint srcColor)
    {
        return NativeMethods.Native_2718(fileName, reverseFlag, srcColor);
    }

    public static nint CreateDIBGraphWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, int reverseFlag, nint srcColor)
    {
        return NativeMethods.Native_2719(fileName, fileNameLength, reverseFlag, srcColor);
    }

    public static nint CreateDIBGraphToMem(nint bmpInfo, nint graphData, int reverseFlag, nint srcColor)
    {
        return NativeMethods.Native_2720(bmpInfo, graphData, reverseFlag, srcColor);
    }

    public static int CreateDIBGraph_plus_Alpha([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nint rGBBmp, nint alphaBmp, int reverseFlag, nint srcColor)
    {
        return NativeMethods.Native_2721(fileName, rGBBmp, alphaBmp, reverseFlag, srcColor);
    }

    public static int CreateDIBGraph_plus_AlphaWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, nint rGBBmp, nint alphaBmp, int reverseFlag, nint srcColor)
    {
        return NativeMethods.Native_2722(fileName, fileNameLength, rGBBmp, alphaBmp, reverseFlag, srcColor);
    }

    public static nint CreateDIBGraphVer2([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nint memImage, int memImageSize, int imageType, int reverseFlag, nint srcColor)
    {
        return NativeMethods.Native_2723(fileName, memImage, memImageSize, imageType, reverseFlag, srcColor);
    }

    public static nint CreateDIBGraphVer2WithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, nint memImage, int memImageSize, int imageType, int reverseFlag, nint srcColor)
    {
        return NativeMethods.Native_2724(fileName, fileNameLength, memImage, memImageSize, imageType, reverseFlag, srcColor);
    }

    public static int CreateDIBGraphVer2_plus_Alpha([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nint memImage, int memImageSize, nint alphaImage, int alphaImageSize, int imageType, nint rGBBmp, nint alphaBmp, int reverseFlag, nint srcColor)
    {
        return NativeMethods.Native_2725(fileName, memImage, memImageSize, alphaImage, alphaImageSize, imageType, rGBBmp, alphaBmp, reverseFlag, srcColor);
    }

    public static int CreateDIBGraphVer2_plus_AlphaWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? fileName, nuint fileNameLength, nint memImage, int memImageSize, nint alphaImage, int alphaImageSize, int imageType, nint rGBBmp, nint alphaBmp, int reverseFlag, nint srcColor)
    {
        return NativeMethods.Native_2726(fileName, fileNameLength, memImage, memImageSize, alphaImage, alphaImageSize, imageType, rGBBmp, alphaBmp, reverseFlag, srcColor);
    }

    public static int ConvBitmapToGraphImage(nint bmpInfo, nint graphData, nint graphImage, int copyFlag)
    {
        return NativeMethods.Native_2727(bmpInfo, graphData, graphImage, copyFlag);
    }

    public static int ConvGraphImageToBitmap(nint graphImage, nint bmpInfo, nint graphData, int copyFlag, int fullColorConv)
    {
        return NativeMethods.Native_2728(graphImage, bmpInfo, graphData, copyFlag, fullColorConv);
    }

    public static int UpdateLayerdWindowForBaseImage(nint baseImage)
    {
        return NativeMethods.Native_2729(baseImage);
    }

    public static int UpdateLayerdWindowForBaseImageRect(nint baseImage, int x1, int y1, int x2, int y2)
    {
        return NativeMethods.Native_2730(baseImage, x1, y1, x2, y2);
    }

    public static int UpdateLayerdWindowForPremultipliedAlphaBaseImage(nint baseImage)
    {
        return NativeMethods.Native_2731(baseImage);
    }

    public static int UpdateLayerdWindowForPremultipliedAlphaBaseImageRect(nint baseImage, int x1, int y1, int x2, int y2)
    {
        return NativeMethods.Native_2732(baseImage, x1, y1, x2, y2);
    }

    public static int GetDesktopScreenBaseImage(int x1, int y1, int x2, int y2, nint baseImage, int destX, int destY)
    {
        return NativeMethods.Native_2733(x1, y1, x2, y2, baseImage, destX, destY);
    }

    public static int UpdateLayerdWindowForSoftImage(int sIHandle)
    {
        return NativeMethods.Native_2734(sIHandle);
    }

    public static int UpdateLayerdWindowForSoftImageRect(int sIHandle, int x1, int y1, int x2, int y2)
    {
        return NativeMethods.Native_2735(sIHandle, x1, y1, x2, y2);
    }

    public static int UpdateLayerdWindowForPremultipliedAlphaSoftImage(int sIHandle)
    {
        return NativeMethods.Native_2736(sIHandle);
    }

    public static int UpdateLayerdWindowForPremultipliedAlphaSoftImageRect(int sIHandle, int x1, int y1, int x2, int y2)
    {
        return NativeMethods.Native_2737(sIHandle, x1, y1, x2, y2);
    }

    public static int GetDesktopScreenSoftImage(int x1, int y1, int x2, int y2, int sIHandle, int destX, int destY)
    {
        return NativeMethods.Native_2738(x1, y1, x2, y2, sIHandle, destX, destY);
    }

    public static int LoadSoundMemByResource([MarshalAs(UnmanagedType.LPWStr)] string? resourceName, [MarshalAs(UnmanagedType.LPWStr)] string? resourceType, int bufferNum)
    {
        return NativeMethods.Native_2739(resourceName, resourceType, bufferNum);
    }

    public static int LoadSoundMemByResourceWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? resourceName, nuint resourceNameLength, [MarshalAs(UnmanagedType.LPWStr)] string? resourceType, nuint resourceTypeLength, int bufferNum)
    {
        return NativeMethods.Native_2740(resourceName, resourceNameLength, resourceType, resourceTypeLength, bufferNum);
    }

    public static int SetUseSoftwareMixingSoundFlag(int flag)
    {
        return NativeMethods.Native_2741(flag);
    }

    public static int SetEnableXAudioFlag(int flag)
    {
        return NativeMethods.Native_2742(flag);
    }

    public static int SetEnableWASAPIFlag(int flag, int isExclusive, int devicePeriod, int samplePerSec)
    {
        return NativeMethods.Native_2743(flag, isExclusive, devicePeriod, samplePerSec);
    }

    public static int SetEnableASIOFlag(int flag, int bufferSize, int samplePerSec)
    {
        return NativeMethods.Native_2744(flag, bufferSize, samplePerSec);
    }

    public static int SetUseASIODriverIndex(int index)
    {
        return NativeMethods.Native_2745(index);
    }

    public static int SetEnableMMEwaveOutFlag(int flag, int bufferSamples, int samplePerSec)
    {
        return NativeMethods.Native_2746(flag, bufferSamples, samplePerSec);
    }

    public static nint GetDSoundObj()
    {
        return NativeMethods.Native_2747();
    }

    public static int LoadMusicMemByResource([MarshalAs(UnmanagedType.LPWStr)] string? resourceName, [MarshalAs(UnmanagedType.LPWStr)] string? resourceType)
    {
        return NativeMethods.Native_2748(resourceName, resourceType);
    }

    public static int LoadMusicMemByResourceWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? resourceName, nuint resourceNameLength, [MarshalAs(UnmanagedType.LPWStr)] string? resourceType, nuint resourceTypeLength)
    {
        return NativeMethods.Native_2749(resourceName, resourceNameLength, resourceType, resourceTypeLength);
    }

    public static int PlayMusicByResource([MarshalAs(UnmanagedType.LPWStr)] string? resourceName, [MarshalAs(UnmanagedType.LPWStr)] string? resourceType, int playType)
    {
        return NativeMethods.Native_2750(resourceName, resourceType, playType);
    }

    public static int PlayMusicByResourceWithStrLen([MarshalAs(UnmanagedType.LPWStr)] string? resourceName, nuint resourceNameLength, [MarshalAs(UnmanagedType.LPWStr)] string? resourceType, nuint resourceTypeLength, int playType)
    {
        return NativeMethods.Native_2751(resourceName, resourceNameLength, resourceType, resourceTypeLength, playType);
    }

    public static int SetGraphMode(int width, int height, int colorBitDepth)
    {
        return NativeMethods.Native_0829(width, height, colorBitDepth, 60);
    }

    public static int ClearDrawScreen()
    {
        return NativeMethods.Native_0820(0);
    }

    public static int DrawBox(int x1, int y1, int x2, int y2, uint color, int fillFlag)
    {
        return NativeMethods.Native_0559(x1, y1, x2, y2, color, fillFlag, 1);
    }

    public static VECTOR MGetTranslateElem(MATRIX inM) => NativeMethods.Inline_0000(inM);
    public static VECTOR_D MGetTranslateElemD(MATRIX_D inM) => NativeMethods.Inline_0001(inM);
    public static VECTOR_D VConvFtoD(VECTOR inValue) => NativeMethods.Inline_0002(inValue);
    public static VECTOR VConvDtoF(VECTOR_D inValue) => NativeMethods.Inline_0003(inValue);
    public static VECTOR VGet(float x, float y, float z) => NativeMethods.Inline_0004(x, y, z);
    public static VECTOR_D VGetD(double x, double y, double z) => NativeMethods.Inline_0005(x, y, z);
    public static FLOAT2 F2Get(float u, float v) => NativeMethods.Inline_0006(u, v);
    public static FLOAT4 F4Get(float x, float y, float z, float w) => NativeMethods.Inline_0007(x, y, z, w);
    public static DOUBLE4 D4Get(double x, double y, double z, double w) => NativeMethods.Inline_0008(x, y, z, w);
    public static VECTOR VAdd(VECTOR in1, VECTOR in2) => NativeMethods.Inline_0009(in1, in2);
    public static VECTOR_D VAddD(VECTOR_D in1, VECTOR_D in2) => NativeMethods.Inline_0010(in1, in2);
    public static VECTOR VSub(VECTOR in1, VECTOR in2) => NativeMethods.Inline_0011(in1, in2);
    public static VECTOR_D VSubD(VECTOR_D in1, VECTOR_D in2) => NativeMethods.Inline_0012(in1, in2);
    public static FLOAT2 F2Add(FLOAT2 in1, FLOAT2 in2) => NativeMethods.Inline_0013(in1, in2);
    public static FLOAT4 F4Add(FLOAT4 in1, FLOAT4 in2) => NativeMethods.Inline_0014(in1, in2);
    public static DOUBLE4 D4Add(DOUBLE4 in1, DOUBLE4 in2) => NativeMethods.Inline_0015(in1, in2);
    public static FLOAT2 F2Sub(FLOAT2 in1, FLOAT2 in2) => NativeMethods.Inline_0016(in1, in2);
    public static FLOAT4 F4Sub(FLOAT4 in1, FLOAT4 in2) => NativeMethods.Inline_0017(in1, in2);
    public static DOUBLE4 D4Sub(DOUBLE4 in1, DOUBLE4 in2) => NativeMethods.Inline_0018(in1, in2);
    public static float VDot(VECTOR in1, VECTOR in2) => NativeMethods.Inline_0019(in1, in2);
    public static double VDotD(VECTOR_D in1, VECTOR_D in2) => NativeMethods.Inline_0020(in1, in2);
    public static VECTOR VCross(VECTOR in1, VECTOR in2) => NativeMethods.Inline_0021(in1, in2);
    public static VECTOR_D VCrossD(VECTOR_D in1, VECTOR_D in2) => NativeMethods.Inline_0022(in1, in2);
    public static VECTOR VScale(VECTOR inValue, float scale) => NativeMethods.Inline_0023(inValue, scale);
    public static VECTOR_D VScaleD(VECTOR_D inValue, double scale) => NativeMethods.Inline_0024(inValue, scale);
    public static FLOAT2 F2Scale(FLOAT2 inValue, float scale) => NativeMethods.Inline_0025(inValue, scale);
    public static FLOAT4 F4Scale(FLOAT4 inValue, float scale) => NativeMethods.Inline_0026(inValue, scale);
    public static DOUBLE4 D4Scale(DOUBLE4 inValue, double scale) => NativeMethods.Inline_0027(inValue, scale);
    public static float VSquareSize(VECTOR inValue) => NativeMethods.Inline_0028(inValue);
    public static double VSquareSizeD(VECTOR_D inValue) => NativeMethods.Inline_0029(inValue);
    public static VECTOR VTransform(VECTOR inVector, MATRIX inMatrix) => NativeMethods.Inline_0030(inVector, inMatrix);
    public static VECTOR_D VTransformD(VECTOR_D inVector, MATRIX_D inMatrix) => NativeMethods.Inline_0031(inVector, inMatrix);
    public static VECTOR VTransformSR(VECTOR inVector, MATRIX inMatrix) => NativeMethods.Inline_0032(inVector, inMatrix);
    public static VECTOR_D VTransformSRD(VECTOR_D inVector, MATRIX_D inMatrix) => NativeMethods.Inline_0033(inVector, inMatrix);
    public static FLOAT4 QTCross(FLOAT4 a, FLOAT4 b) => NativeMethods.Inline_0034(a, b);
    public static DOUBLE4 QTCrossD(DOUBLE4 a, DOUBLE4 b) => NativeMethods.Inline_0035(a, b);
    public static FLOAT4 QTConj(FLOAT4 a) => NativeMethods.Inline_0036(a);
    public static DOUBLE4 QTConjD(DOUBLE4 a) => NativeMethods.Inline_0037(a);

}
