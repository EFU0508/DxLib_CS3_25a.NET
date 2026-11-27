using System.Runtime.InteropServices;

namespace DxLib.NET;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 2)]
public partial struct WAVEFORMATEX
{
    public ushort wFormatTag;
    public ushort nChannels;
    public uint nSamplesPerSec;
    public uint nAvgBytesPerSec;
    public ushort nBlockAlign;
    public ushort wBitsPerSample;
    public ushort cbSize;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 2)]
public partial struct WAVEFORMAT
{
    public ushort wFormatTag;
    public ushort nChannels;
    public uint nSamplesPerSec;
    public uint nAvgBytesPerSec;
    public ushort nBlockAlign;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct IMEINPUTCLAUSEDATA
{
    public int Position;
    public int Length;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct IMEINPUTDATA
{
    public nint InputString;
    public int CursorPosition;
    public nint ClauseData;
    public int ClauseNum;
    public int SelectClause;
    public int CandidateNum;
    public nint CandidateList;
    public int SelectCandidate;
    public int ConvertFlag;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct DRAWCHARINFO
{
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 14)] public string Char;
    public ushort Bytes;
    public float DrawX;
    public float DrawY;
    public float SizeX;
    public float SizeY;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct DISPLAYMODEDATA
{
    public int Width;
    public int Height;
    public int ColorBitDepth;
    public int RefreshRate;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct DATEDATA
{
    public int Year;
    public int Mon;
    public int Day;
    public int Hour;
    public int Min;
    public int Sec;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct FILEINFO
{
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string Name;
    public int DirFlag;
    public long Size;
    public DATEDATA CreationTime;
    public DATEDATA LastWriteTime;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct FILEINFOW
{
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string Name;
    public int DirFlag;
    public long Size;
    public DATEDATA CreationTime;
    public DATEDATA LastWriteTime;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct MATRIX
{
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)] public float[] m;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct MATRIX_D
{
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)] public double[] m;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct VECTOR
{
    public float x;
    public float y;
    public float z;

    public VECTOR(float v1, float v2, float v3) : this()
    {
        x = v1;
        y = v2;
        z = v3;
    }
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct VECTOR_D
{
    public double x;
    public double y;
    public double z;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct FLOAT2
{
    public float u;
    public float v;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct COLOR_F
{
    public float r;
    public float g;
    public float b;
    public float a;

    public COLOR_F(float red, float green, float blue, float alpha) : this()
    {
        r = red;
        g = green;
        b = blue;
        a = alpha;
    }
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct COLOR_U8
{
    public byte b;
    public byte g;
    public byte r;
    public byte a;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct FLOAT4
{
    public float x;
    public float y;
    public float z;
    public float w;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct DOUBLE4
{
    public double x;
    public double y;
    public double z;
    public double w;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct INT4
{
    public int x;
    public int y;
    public int z;
    public int w;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct VERTEX2D
{
    public VECTOR pos;
    public float rhw;
    public COLOR_U8 dif;
    public float u;
    public float v;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct VERTEX2DSHADER
{
    public VECTOR pos;
    public float rhw;
    public COLOR_U8 dif;
    public COLOR_U8 spc;
    public float u;
    public float v;
    public float su;
    public float sv;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct VERTEX
{
    public float x;
    public float y;
    public float u;
    public float v;
    public byte b;
    public byte g;
    public byte r;
    public byte a;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct VERTEX_3D
{
    public VECTOR pos;
    public byte b;
    public byte g;
    public byte r;
    public byte a;
    public float u;
    public float v;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct VERTEX3D
{
    public VECTOR pos;
    public VECTOR norm;
    public COLOR_U8 dif;
    public COLOR_U8 spc;
    public float u;
    public float v;
    public float su;
    public float sv;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct VERTEX3DSHADER
{
    public VECTOR pos;
    public FLOAT4 spos;
    public VECTOR norm;
    public VECTOR tan;
    public VECTOR binorm;
    public COLOR_U8 dif;
    public COLOR_U8 spc;
    public float u;
    public float v;
    public float su;
    public float sv;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct LIGHTPARAM
{
    public int LightType;
    public COLOR_F Diffuse;
    public COLOR_F Specular;
    public COLOR_F Ambient;
    public VECTOR Position;
    public VECTOR Direction;
    public float Range;
    public float Falloff;
    public float Attenuation0;
    public float Attenuation1;
    public float Attenuation2;
    public float Theta;
    public float Phi;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct MATERIALPARAM
{
    public COLOR_F Diffuse;
    public COLOR_F Ambient;
    public COLOR_F Specular;
    public COLOR_F Emissive;
    public float Power;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct HITRESULT_LINE
{
    public int HitFlag;
    public VECTOR Position;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct HITRESULT_LINE_D
{
    public int HitFlag;
    public VECTOR_D Position;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct SEGMENT_SEGMENT_RESULT
{
    public float SegA_SegB_MinDist_Square;
    public float SegA_MinDist_Pos1_Pos2_t;
    public float SegB_MinDist_Pos1_Pos2_t;
    public VECTOR SegA_MinDist_Pos;
    public VECTOR SegB_MinDist_Pos;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct SEGMENT_SEGMENT_RESULT_D
{
    public double SegA_SegB_MinDist_Square;
    public double SegA_MinDist_Pos1_Pos2_t;
    public double SegB_MinDist_Pos1_Pos2_t;
    public VECTOR_D SegA_MinDist_Pos;
    public VECTOR_D SegB_MinDist_Pos;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct SEGMENT_POINT_RESULT
{
    public float Seg_Point_MinDist_Square;
    public float Seg_MinDist_Pos1_Pos2_t;
    public VECTOR Seg_MinDist_Pos;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct SEGMENT_POINT_RESULT_D
{
    public double Seg_Point_MinDist_Square;
    public double Seg_MinDist_Pos1_Pos2_t;
    public VECTOR_D Seg_MinDist_Pos;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct SEGMENT_TRIANGLE_RESULT
{
    public float Seg_Tri_MinDist_Square;
    public float Seg_MinDist_Pos1_Pos2_t;
    public VECTOR Seg_MinDist_Pos;
    public float Tri_MinDist_Pos1_w;
    public float Tri_MinDist_Pos2_w;
    public float Tri_MinDist_Pos3_w;
    public VECTOR Tri_MinDist_Pos;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct SEGMENT_TRIANGLE_RESULT_D
{
    public double Seg_Tri_MinDist_Square;
    public double Seg_MinDist_Pos1_Pos2_t;
    public VECTOR_D Seg_MinDist_Pos;
    public double Tri_MinDist_Pos1_w;
    public double Tri_MinDist_Pos2_w;
    public double Tri_MinDist_Pos3_w;
    public VECTOR_D Tri_MinDist_Pos;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct TRIANGLE_POINT_RESULT
{
    public float Tri_Pnt_MinDist_Square;
    public float Tri_MinDist_Pos1_w;
    public float Tri_MinDist_Pos2_w;
    public float Tri_MinDist_Pos3_w;
    public VECTOR Tri_MinDist_Pos;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct TRIANGLE_POINT_RESULT_D
{
    public double Tri_Pnt_MinDist_Square;
    public double Tri_MinDist_Pos1_w;
    public double Tri_MinDist_Pos2_w;
    public double Tri_MinDist_Pos3_w;
    public VECTOR_D Tri_MinDist_Pos;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct PLANE_POINT_RESULT
{
    public int Pnt_Plane_Normal_Side;
    public float Plane_Pnt_MinDist_Square;
    public VECTOR Plane_MinDist_Pos;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct PLANE_POINT_RESULT_D
{
    public int Pnt_Plane_Normal_Side;
    public double Plane_Pnt_MinDist_Square;
    public VECTOR_D Plane_MinDist_Pos;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct MV1_COLL_RESULT_POLY
{
    public int HitFlag;
    public VECTOR HitPosition;
    public int FrameIndex;
    public int MeshIndex;
    public int PolygonIndex;
    public int MaterialIndex;
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public VECTOR[] Position;
    public VECTOR Normal;
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public float[] PositionWeight;
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public int[] PosMaxWeightFrameIndex;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct MV1_COLL_RESULT_POLY_DIM
{
    public int HitNum;
    public nint Dim;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct MV1_REF_VERTEX
{
    public VECTOR Position;
    public VECTOR Normal;
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public FLOAT2[] TexCoord;
    public COLOR_U8 DiffuseColor;
    public COLOR_U8 SpecularColor;
    public int MaxWeightFrameIndex;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct MV1_REF_POLYGON
{
    public ushort FrameIndex;
    public ushort MeshIndex;
    public ushort MaterialIndex;
    public ushort VIndexTarget;
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)] public int[] VIndex;
    public VECTOR MinPosition;
    public VECTOR MaxPosition;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct MV1_REF_POLYGONLIST
{
    public int PolygonNum;
    public int VertexNum;
    public VECTOR MinPosition;
    public VECTOR MaxPosition;
    public nint Polygons;
    public nint Vertexs;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct SOUND3D_REVERB_PARAM
{
    public float WetDryMix;
    public uint ReflectionsDelay;
    public byte ReverbDelay;
    public byte RearDelay;
    public byte PositionLeft;
    public byte PositionRight;
    public byte PositionMatrixLeft;
    public byte PositionMatrixRight;
    public byte EarlyDiffusion;
    public byte LateDiffusion;
    public byte LowEQGain;
    public byte LowEQCutoff;
    public byte HighEQGain;
    public byte HighEQCutoff;
    public float RoomFilterFreq;
    public float RoomFilterMain;
    public float RoomFilterHF;
    public float ReflectionsGain;
    public float ReverbGain;
    public float DecayTime;
    public float Density;
    public float RoomSize;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct STREAMDATASHREDTYPE2
{
    public nint Open;
    public nint Close;
    public nint Tell;
    public nint Seek;
    public nint Read;
    public nint Eof;
    public nint IdleCheck;
    public nint ChDir;
    public nint GetDir;
    public nint GetDirS;
    public nint FindFirst;
    public nint FindNext;
    public nint FindClose;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct STREAMDATASHREDTYPE2W
{
    public nint Open;
    public nint Close;
    public nint Tell;
    public nint Seek;
    public nint Read;
    public nint Eof;
    public nint IdleCheck;
    public nint IsDXA;
    public nint ChDir;
    public nint GetDir;
    public nint GetDirS;
    public nint FindFirst;
    public nint FindNext;
    public nint FindClose;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct STREAMDATASHRED
{
    public nint Tell;
    public nint Seek;
    public nint Read;
    public nint Eof;
    public nint IdleCheck;
    public nint Close;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct STREAMDATA
{
    public STREAMDATASHRED ReadShred;
    public nuint DataPoint;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct COLORPALETTEDATA
{
    public byte Blue;
    public byte Green;
    public byte Red;
    public byte Alpha;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct COLORDATA
{
    public byte Format;
    public byte ChannelNum;
    public byte ChannelBitDepth;
    public byte FloatTypeFlag;
    public byte PixelByte;
    public byte ColorBitDepth;
    public byte NoneLoc;
    public byte NoneWidth;
    public byte RedWidth;
    public byte GreenWidth;
    public byte BlueWidth;
    public byte AlphaWidth;
    public byte RedLoc;
    public byte GreenLoc;
    public byte BlueLoc;
    public byte AlphaLoc;
    public uint RedMask;
    public uint GreenMask;
    public uint BlueMask;
    public uint AlphaMask;
    public uint NoneMask;
    public int MaxPaletteNo;
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)] public COLORPALETTEDATA[] Palette;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct BASEIMAGE
{
    public COLORDATA ColorData;
    public int Width;
    public int Height;
    public int Pitch;
    public nint GraphData;
    public int MipMapCount;
    public int GraphDataCount;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct RECTDATA
{
    public int x1;
    public int y1;
    public int x2;
    public int y2;
    public uint color;
    public int pal;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct LINEDATA
{
    public int x1;
    public int y1;
    public int x2;
    public int y2;
    public uint color;
    public int pal;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct POINTDATA
{
    public int x;
    public int y;
    public uint color;
    public int pal;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct CUBEDATA
{
    public VECTOR Pos1;
    public VECTOR Pos2;
    public COLOR_U8 DifColor;
    public COLOR_U8 SpcColor;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct IMAGEFORMATDESC
{
    public byte TextureFlag;
    public byte CubeMapTextureFlag;
    public byte AlphaChFlag;
    public byte DrawValidFlag;
    public byte SystemMemFlag;
    public byte UseManagedTextureFlag;
    public byte UseLinearMapTextureFlag;
    public byte PlatformTextureFormat;
    public byte BaseFormat;
    public byte MipMapCount;
    public byte AlphaTestFlag;
    public byte FloatTypeFlag;
    public byte ColorBitDepth;
    public byte ChannelNum;
    public byte ChannelBitDepth;
    public byte BlendGraphFlag;
    public byte UsePaletteFlag;
    public byte MSSamples;
    public byte MSQuality;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct DINPUT_JOYSTATE
{
    public int X;
    public int Y;
    public int Z;
    public int Rx;
    public int Ry;
    public int Rz;
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)] public int[] Slider;
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)] public uint[] POV;
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)] public byte[] Buttons;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct XINPUT_STATE
{
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)] public byte[] Buttons;
    public byte LeftTrigger;
    public byte RightTrigger;
    public short ThumbLX;
    public short ThumbLY;
    public short ThumbRX;
    public short ThumbRY;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct TOUCHINPUTPOINT
{
    public uint Device;
    public uint ID;
    public int PositionX;
    public int PositionY;
    public float Pressure;
    public float Orientation;
    public float Tilt;
    public int ToolType;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct TOUCHINPUTDATA
{
    public long Time;
    public uint Source;
    public int PointNum;
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)] public TOUCHINPUTPOINT[] Point;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public partial struct IPDATA
{
    public byte d1;
    public byte d2;
    public byte d3;
    public byte d4;
}

[StructLayout(LayoutKind.Explicit, Size = 20)]
public partial struct IPDATA_IPv6
{
    [FieldOffset(0)] public byte Byte0;
    [FieldOffset(1)] public byte Byte1;
    [FieldOffset(2)] public byte Byte2;
    [FieldOffset(3)] public byte Byte3;
    [FieldOffset(4)] public byte Byte4;
    [FieldOffset(5)] public byte Byte5;
    [FieldOffset(6)] public byte Byte6;
    [FieldOffset(7)] public byte Byte7;
    [FieldOffset(8)] public byte Byte8;
    [FieldOffset(9)] public byte Byte9;
    [FieldOffset(10)] public byte Byte10;
    [FieldOffset(11)] public byte Byte11;
    [FieldOffset(12)] public byte Byte12;
    [FieldOffset(13)] public byte Byte13;
    [FieldOffset(14)] public byte Byte14;
    [FieldOffset(15)] public byte Byte15;
    [FieldOffset(16)] public uint ScopeID;
}

[StructLayout(LayoutKind.Sequential)]
public partial struct POINT { public int x, y; }

[StructLayout(LayoutKind.Sequential)]
public partial struct RECT { public int left, top, right, bottom; }

[StructLayout(LayoutKind.Sequential)]
public partial struct LUID { public uint LowPart; public int HighPart; }

[StructLayout(LayoutKind.Sequential)]
public partial struct GUID
{
    public uint Data1;
    public ushort Data2, Data3;
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)] public byte[] Data4;
}
