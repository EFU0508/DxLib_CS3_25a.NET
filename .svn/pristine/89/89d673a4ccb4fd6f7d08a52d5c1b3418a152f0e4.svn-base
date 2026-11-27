using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

using DxLib.NET;
using static DxLib.NET.DX;

namespace CmnDxlib
{
    public static class Func
    {
        public static byte[] ConvertVertex3DToByteArray(VERTEX3D[] vertices)
        {
            int structSize = Marshal.SizeOf(typeof(VERTEX3D));
            int byteArraySize = structSize * vertices.Length;
            byte[] result = new byte[byteArraySize];

            // 配列全体を固定
            GCHandle handle = GCHandle.Alloc(vertices, GCHandleType.Pinned);
            try
            {
                IntPtr ptr = handle.AddrOfPinnedObject();
                Marshal.Copy(ptr, result, 0, byteArraySize);
            }
            finally
            {
                handle.Free();
            }

            return result;
        }


        public static byte[] ConvertUShortArrayToByteArray(ushort[] indices)
        {
            int byteArraySize = indices.Length * sizeof(ushort);
            byte[] byteArray = new byte[byteArraySize];

            // ushort配列をbyte配列に変換
            Buffer.BlockCopy(indices, 0, byteArray, 0, byteArraySize);

            return byteArray;
        }

        public static byte[] ConvertUintArrayToByteArray(uint[] indices)
        {
            int byteArraySize = indices.Length * sizeof(uint);
            byte[] byteArray = new byte[byteArraySize];

            // uint配列をbyte配列に変換
            Buffer.BlockCopy(indices, 0, byteArray, 0, byteArraySize);

            return byteArray;
        }

        public static int DrawFormatString(int x, int y, uint Color, string FormatString, params object[] args)
        {
            return DrawString(x, y, string.Format(FormatString, args), Color);
        }

        public static int LoadImage_DXA(Assembly assm, string dllName, string modelNameDxa, string imageName)
        {
            string resName = Path.GetFileNameWithoutExtension(modelNameDxa);

            // dxaName = 02uxbjfd.45y.dxa → 02uxbjfd45y.dxa
            string dxaName = string.Format("{0}.dxa", Path.GetRandomFileName().Replace(".", string.Empty));

            // fullFileName = C:\\Users\\efu05\\AppData\\Local\\TetrisTwinCSharp\\02uxbjfd45y.dxa
            string fullFileName = FileFunc.ResourceToFile(assm, string.Format("{0}.Resources.{1}.dxa", dllName, resName), dxaName);

            // fileName = C:\\Users\\efu05\\AppData\\Local\\TetrisTwinCSharp\\02uxbjfd45y
            string fileName = Path.Combine(Path.GetDirectoryName(fullFileName), Path.GetFileNameWithoutExtension(fullFileName));

            // fullPathDxa = C:\\Users\\efu05\\AppData\\Local\\TetrisTwinCSharp\\02uxbjfd45y\\yagisan_FBX.mv1
            string fullPathDxa = Path.Combine(fileName, imageName);

            int Handle = LoadGraph(fullPathDxa);

            DXArchiveRelease(fullFileName);
            System.IO.File.Delete(fullFileName);

            return Handle;
        }

        // Assembly assmはリソースのあるプロジェクトで宣言
        // Resoucesファイルは埋め込みリソースにしてね
        // modelName : abcdefg.dxa  (dxaファイル用)
        public static int LoadModel_DXA(Assembly assm, string dllName, string modelNameDxa)
        {
            //Debug.WriteLine(modelNameDxa);
            string modelName = Path.GetFileNameWithoutExtension(modelNameDxa);

            //Assembly assm = Assembly.GetExecutingAssembly();

            // dxaName = 02uxbjfd.45y.dxa → 02uxbjfd45y.dxa
            string dxaName = string.Format("{0}.dxa", Path.GetRandomFileName().Replace(".", string.Empty));

            // fullFileName = C:\\Users\\efu05\\AppData\\Local\\TetrisTwinCSharp\\02uxbjfd45y.dxa
            string fullFileName = FileFunc.ResourceToFile(assm, string.Format("{0}.Resources.{1}.dxa", dllName, modelName), dxaName);

            // fileName = C:\\Users\\efu05\\AppData\\Local\\TetrisTwinCSharp\\02uxbjfd45y
            string fileName = Path.Combine(Path.GetDirectoryName(fullFileName), Path.GetFileNameWithoutExtension(fullFileName));

            // fullPathDxa = C:\\Users\\efu05\\AppData\\Local\\TetrisTwinCSharp\\02uxbjfd45y\\yagisan_FBX.mv1
            string fullPathDxa = Path.Combine(fileName, string.Format("{0}.mv1", modelName));

            int Handle = MV1LoadModel(fullPathDxa);

            DXArchiveRelease(fullFileName);
            System.IO.File.Delete(fullFileName);

            return Handle;
        }

        // Assembly assmはリソースのあるプロジェクトで宣言
        // Resoucesファイルは埋め込みリソースにしてね
        // modelName : abcdefg.dxa  (dxaファイル用)
        public static int LoadModel_DXA(string dllNameExt, string ResFolder, string modelNameDxa, string mv1Name = "")
        {
            //Debug.WriteLine(modelNameDxa);
            string modelName = Path.GetFileNameWithoutExtension(modelNameDxa);
            if (mv1Name.Length > 0)
            {
                mv1Name = Path.GetFileNameWithoutExtension(mv1Name);
            }
            else
            {
                mv1Name = modelName;
            }
            string dllName = Path.GetFileNameWithoutExtension(dllNameExt);

            //Assembly assm = Assembly.GetExecutingAssembly();
            Assembly assm = Assembly.LoadFrom(dllNameExt);

            // dxaName = 02uxbjfd.45y.dxa → 02uxbjfd45y.dxa
            string dxaName = string.Format("{0}.dxa", Path.GetRandomFileName().Replace(".", string.Empty));

            // fullFileName = C:\\Users\\efu05\\AppData\\Local\\TetrisTwinCSharp\\02uxbjfd45y.dxa
            string fullFileName = FileFunc.ResourceToFile(assm, string.Format("{0}.{1}.{2}.dxa", dllName, ResFolder, modelName), dxaName);

            // fileName = C:\\Users\\efu05\\AppData\\Local\\TetrisTwinCSharp\\02uxbjfd45y
            string fileName = Path.Combine(Path.GetDirectoryName(fullFileName), Path.GetFileNameWithoutExtension(fullFileName));

            // fullPathDxa = C:\\Users\\efu05\\AppData\\Local\\TetrisTwinCSharp\\02uxbjfd45y\\yagisan_FBX.mv1
            string fullPathDxa = Path.Combine(fileName, string.Format("{0}.mv1", mv1Name));

            int Handle = MV1LoadModel(fullPathDxa);

            DXArchiveRelease(fullFileName);
            System.IO.File.Delete(fullFileName);

            return Handle;
        }

        // Assembly assmはリソースのあるプロジェクトで宣言
        // Resoucesファイルは埋め込みリソースにしてね
        // resName : abcdefg.bmp
        public static int LoadImage(Assembly assm, string dllName, string resName)
        {
            //Assembly assm = Assembly.GetExecutingAssembly();

            string extName = Path.GetExtension(resName);

            // rndName = 02uxbjfd.45y.png → 02uxbjfd45y.png
            string rndName = string.Format("{0}.{1}", Path.GetRandomFileName().Replace(".", string.Empty), extName);

            // fullFileName = C:\\Users\\efu05\\AppData\\Local\\TetrisTwinCSharp\\02uxbjfd45y.png
            string fullFileName = FileFunc.ResourceToFile(assm, string.Format("{0}.Resources.{1}", dllName, resName), rndName);

            int Handle = LoadGraph(fullFileName);

            DXArchiveRelease(fullFileName);
            System.IO.File.Delete(fullFileName);

            return Handle;
        }

        // Assembly assmはリソースのあるプロジェクトで宣言
        // Resoucesファイルは埋め込みリソースにしてね
        // resName : abcdefg.bmp
        public static int LoadImage(string dllNameExt, string ResFolder, string resName)
        {
            //Assembly assm = Assembly.GetExecutingAssembly();
            Assembly assm = Assembly.LoadFrom(dllNameExt);
            string dllName = Path.GetFileNameWithoutExtension(dllNameExt);

            string extName = Path.GetExtension(resName);

            // rndName = 02uxbjfd.45y.png → 02uxbjfd45y.png
            string rndName = string.Format("{0}.{1}", Path.GetRandomFileName().Replace(".", string.Empty), extName);

            // fullFileName = C:\\Users\\efu05\\AppData\\Local\\TetrisTwinCSharp\\02uxbjfd45y.png
            string fullFileName = FileFunc.ResourceToFile(assm, string.Format("{0}.{1}.{2}", dllName, ResFolder, resName), rndName);

            int Handle = LoadGraph(fullFileName);

            DXArchiveRelease(fullFileName);
            System.IO.File.Delete(fullFileName);

            return Handle;
        }

        public static VECTOR RadianToDegreeXYZ(VECTOR radians)
        {
            // 各要素をラジアンから度に変換
            float degreesX = (float)(radians.x * (180.0 / Math.PI));
            float degreesY = (float)(radians.y * (180.0 / Math.PI));
            float degreesZ = (float)(radians.z * (180.0 / Math.PI));

            // 結果を新しい VECTOR として返す
            return VGet(degreesX, degreesY, degreesZ);
        }

        public static void MV1SetRotationXYZDegree(int MHandle, VECTOR ang)
        {
            // 角度
            float rY = Calc.DegreeToRadian(ang.y);
            float rX = Calc.DegreeToRadian(ang.x);
            float rZ = Calc.DegreeToRadian(ang.z);
            MV1SetRotationXYZ(MHandle, VGet(rX, rY, rZ));
        }

        public static VECTOR DegreeToRadianXYZ(VECTOR degrees)
        {
            // 各要素を度からラジアンに変換
            float radiansX = (float)(degrees.x * (Math.PI / 180.0));
            float radiansY = (float)(degrees.y * (Math.PI / 180.0));
            float radiansZ = (float)(degrees.z * (Math.PI / 180.0));

            // 結果を新しい VECTOR として返す
            return VGet(radiansX, radiansY, radiansZ);
        }

        public static VECTOR MV1GetRotationXYZDegree(int MHandle)
        {
            // ラジアンで回転を取得
            VECTOR rotationRadians = MV1GetRotationXYZ(MHandle);

            // ラジアンを度に変換
            float degX = Calc.RadianToDegree(rotationRadians.x);
            float degY = Calc.RadianToDegree(rotationRadians.y);
            float degZ = Calc.RadianToDegree(rotationRadians.z);

            // 度で回転を返す
            return VGet(degX, degY, degZ);
        }

        // モデル表示（あまり使用しない）
        public static void ViewModel(int MHandle, VECTOR pos, VECTOR scl, VECTOR ang)
        {
            // 角度
            float rY = Calc.DegreeToRadian(ang.y);
            float rX = Calc.DegreeToRadian(ang.x);
            float rZ = Calc.DegreeToRadian(ang.z);
            MV1SetRotationXYZ(MHandle, VGet(rX, rY, rZ));

            // 拡大
            MV1SetScale(MHandle, scl);

            // 座標
            MV1SetPosition(MHandle, VGet(pos.x, pos.y, pos.z));

            MV1DrawModel(MHandle);
        }

        public static int SetupDirectionalLight(VECTOR direction, float brightness)
        {
            // 平行光源の作成
            int lightHandle = CreateDirLightHandle(direction);

            UpdateDirectionalLight(lightHandle, direction, brightness);

            // ライトを有効にする
            SetLightEnableHandle(lightHandle, TRUE);

            return lightHandle;
        }

        public static void UpdateDirectionalLight(int lightHandle, VECTOR direction, float brightness)
        {
            // 平行光源の方向を設定
            SetLightDirectionHandle(lightHandle, direction);

            // ディフューズカラーの設定（白色光）
            SetLightDifColorHandle(lightHandle, GetColorF(brightness, brightness, brightness, 1f));

            // スペキュラカラーの設定（白色光）
            SetLightSpcColorHandle(lightHandle, GetColorF(brightness, brightness, brightness, 1f));

            // アンビエントカラーの設定（弱い白色光）
            SetLightAmbColorHandle(lightHandle, GetColorF(brightness, brightness, brightness, 1f));
        }

        private static float Clamp(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        private static Color LerpColor(Color from, Color to, float t)
        {
            t = Clamp(t, 0f, 1f);
            int r = (int)(from.R + (to.R - from.R) * t);
            int g = (int)(from.G + (to.G - from.G) * t);
            int b = (int)(from.B + (to.B - from.B) * t);
            return Color.FromArgb(r, g, b);
        }

        public static void UpdateBackgroundColor(TimeSpan vt)
        {
            Color nightColor = Color.FromArgb(10, 10, 30);         // 夜：ほぼ黒
            Color morningColor = Color.FromArgb(135, 206, 250);      // 朝：水色（LightSkyBlue）
            Color noonColor = Color.FromArgb(100, 180, 255);      // 昼：青空色（白より控えめ）
            Color eveningColor = Color.FromArgb(255, 160, 100);      // 夕方：オレンジ薄め

            double hour = vt.TotalHours % 24.0;

            Color bgColor;

            if (hour >= 5 && hour < 7)
            {
                // 夜 → 朝
                float t = (float)((hour - 5) / 2.0);
                bgColor = LerpColor(nightColor, morningColor, t);
            }
            else if (hour >= 7 && hour < 12)
            {
                // 朝 → 昼
                float t = (float)((hour - 7) / 5.0);
                bgColor = LerpColor(morningColor, noonColor, t);
            }
            else if (hour >= 12 && hour < 15)
            {
                // 昼（維持）
                bgColor = noonColor;
            }
            else if (hour >= 15 && hour < 17)
            {
                // 昼 → 夕方
                float t = (float)((hour - 15) / 2.0);
                bgColor = LerpColor(noonColor, eveningColor, t);
            }
            else if (hour >= 17 && hour < 18.5)
            {
                // 夕方 → 夜
                float t = (float)((hour - 17) / 1.5);
                bgColor = LerpColor(eveningColor, nightColor, t);
            }
            else
            {
                // 夜（18:30〜翌朝5:00）
                bgColor = nightColor;
            }

            SetBackgroundColor(bgColor.R, bgColor.G, bgColor.B);
        }
        public static void UpdateDirectionalLight(VECTOR MyPos, int SunHandle, TimeSpan now, int ShadowMapHandle = -1, int MoonHandle = -1)
        {
            DateTime dt = new DateTime(1900, 1, 1).Add(now);
            UpdateDirectionalLight(MyPos, SunHandle, dt, ShadowMapHandle, MoonHandle);
        }

        public static void UpdateDirectionalLight(VECTOR MyPos, int SunHandle, DateTime now, int ShadowMapHandle = -1, int MoonHandle = -1)
        {
            // 日中を固定にする場合の例
            // UpdateDirectionalLight(VGet(0, 0, 0), -1, new DateTime(1900, 1, 1, 19, 10, 0), -1, -1);

            // 現在の時刻を取得
            //DateTime now = DateTime.Now;
            float hour = now.Hour;
            float minute = now.Minute;
            float second = now.Second;
            float millisecond = now.Millisecond;

            // 24hで360度 (2πラジアン) 回転する角度を計算
            float msm = hour * 3600000f + minute * 60000f + second * 1000f + millisecond;
            //float deg = (msm / 86400000f) * 360f;
            float deg = msm / 86400000f;
            //float radians = deg * (float)(Math.PI / 180f);
            float radians = deg * (float)Math.PI * 2f - (float)Math.PI / 2f;
            //Debug.WriteLine($"現在時刻: {now.Hour}:{now.Minute}:{now.Second}.{now.Millisecond}={radians}");

            // 太陽の座標を計算 (XZ平面で回転)
            float x = 900f * (float)Math.Cos(radians);
            float y = 900f * (float)Math.Sin(radians);
            float z = 0f;
            VECTOR sunPosition = VGet(x, y, z);
            if (SunHandle > 0)
            {
                DrawBillboard3D(sunPosition, 0.5f, 0.5f, 100f, 0.0f, SunHandle, TRUE);
            }
            if (MoonHandle > 0)
            {
                // 差分ベクトルを計算
                VECTOR diff = VSub(MyPos, sunPosition);
                // 反対側の座標を計算
                VECTOR oppositePos = VAdd(MyPos, diff);
                DrawBillboard3D(oppositePos, 0.5f, 0.5f, 100f, 0.0f, MoonHandle, TRUE);
            }

            VECTOR lightDirection = new VECTOR();

            lightDirection.x = -sunPosition.x;
            lightDirection.y = -sunPosition.y;
            lightDirection.z = -sunPosition.z;
            // 正規化
            float len = (float)Math.Sqrt(lightDirection.x * lightDirection.x +
                                   lightDirection.y * lightDirection.y +
                                   lightDirection.z * lightDirection.z);
            lightDirection.x /= len;
            lightDirection.y /= len;
            lightDirection.z /= len;

            // シャドウマップが想定するライトの方向もセット
            if (ShadowMapHandle > 0)
            {
                SetShadowMapLightDirection(ShadowMapHandle, lightDirection);
            }

            // 通常のライトの方向を設定
            SetLightDirection(lightDirection);
        }

        // 指定の範囲からランダムで決定した値を取得する( 浮動小数点値 )
        //     戻り値 : ランダムで決定した値
        public static float GetRandomFloat(
            // 最大値
            float MaxF,

            // 最小値
            float MinF
        )
        {
            return GetRand(10000) * (MaxF - MinF) / 10000.0f + MinF;
        }

        public static VECTOR VRand(float Vsize)
        {
            float u1 = 2 * DX_PI_F * GetRand(1000) / 1000;
            float u2 = 2 * DX_PI_F * GetRand(1000) / 1000;
            VECTOR R = VGet((float)(Math.Cos(u2) * Math.Cos(u1)), (float)(Math.Cos(u2) * Math.Sin(u1)), (float)(Math.Sin(u2)));
            return VScale(R, Vsize);
        }

        public static VECTOR VDiv(VECTOR in1, VECTOR in2)
        {
            VECTOR result = new VECTOR();
            result.x = in1.x / in2.x;
            result.y = in1.y / in2.y;
            result.z = in1.z / in2.z;

            return result;
        }

        public static VECTOR VMul(VECTOR in1, VECTOR in2)
        {
            VECTOR result = new VECTOR();
            result.x = in1.x * in2.x;
            result.y = in1.y * in2.y;
            result.z = in1.z * in2.z;

            return result;
        }

        public static int MV1GetModelMinMaxPosition(int Handle, out VECTOR minV, out VECTOR maxV)
        {
            MV1RefreshReferenceMesh(Handle, 0, TRUE, TRUE);
            MV1_REF_POLYGONLIST RefMesh = MV1GetReferenceMesh(Handle, 0, TRUE, TRUE);

            minV = RefMesh.MinPosition;
            maxV = RefMesh.MaxPosition;

            return TRUE;
        }

        public struct Sphere
        {
            public VECTOR Center;
            public float Radius;

            public Sphere(float x, float y, float z, float radius)
            {
                Center = new VECTOR { x = x, y = y, z = z };
                Radius = radius;
            }
        }

        // 球と球の衝突判定
        public static bool CheckSphereCollision(Sphere a, Sphere b)
        {
            float dx = a.Center.x - b.Center.x;
            float dy = a.Center.y - b.Center.y;
            float dz = a.Center.z - b.Center.z;

            float distanceSq = dx * dx + dy * dy + dz * dz;
            float radiusSum = a.Radius + b.Radius;

            return distanceSq <= radiusSum * radiusSum;
        }

        // カプセルと球の衝突判定
        public static bool CapsuleSphereHit(VECTOR capA, VECTOR capB, float capRadius, VECTOR sphereCenter, float sphereRadius)
        {
            VECTOR closest = ClosestPointOnSegment(capA, capB, sphereCenter);
            float distSq = DistanceSq(closest, sphereCenter);
            float totalRadius = capRadius + sphereRadius;
            return distSq <= totalRadius * totalRadius;
        }

        // 線分上の最近接点
        public static VECTOR ClosestPointOnSegment(VECTOR a, VECTOR b, VECTOR p)
        {
            VECTOR ab = Subtract(b, a);
            VECTOR ap = Subtract(p, a);
            float abLenSq = Dot(ab, ab);
            if (abLenSq == 0.0f) return a;

            float t = Dot(ap, ab) / abLenSq;
            //t = Math.Clamp(t, 0f, 1f);
            t = Clamp(t, 0f, 1f);

            return Add(a, Multiply(ab, t));
        }

        // ベクトル演算群
        public static VECTOR Subtract(VECTOR a, VECTOR b) => VGet(a.x - b.x, a.y - b.y, a.z - b.z);
        public static VECTOR Add(VECTOR a, VECTOR b) => VGet(a.x + b.x, a.y + b.y, a.z + b.z);
        public static VECTOR Multiply(VECTOR v, float s) => VGet(v.x * s, v.y * s, v.z * s);
        public static float Dot(VECTOR a, VECTOR b) => a.x * b.x + a.y * b.y + a.z * b.z;
        public static float DistanceSq(VECTOR a, VECTOR b)
        {
            float dx = a.x - b.x;
            float dy = a.y - b.y;
            float dz = a.z - b.z;
            return dx * dx + dy * dy + dz * dz;
        }

        // 角R付き矩形描画関数
        public static void DrawRoundedRect(int x1, int y1, int x2, int y2, int radius, uint color)
        {
            int w = x2 - x1;
            int h = y2 - y1;

            // 中央部分
            DrawBox(x1 + radius, y1, x2 - radius, y2, color, TRUE);
            DrawBox(x1, y1 + radius, x2, y2 - radius, color, TRUE);

            // 角を丸める
            DrawCircle(x1 + radius, y1 + radius, radius, color, TRUE); // 左上
            DrawCircle(x2 - radius - 1, y1 + radius, radius, color, TRUE); // 右上
            DrawCircle(x1 + radius, y2 - radius - 1, radius, color, TRUE); // 左下
            DrawCircle(x2 - radius - 1, y2 - radius - 1, radius, color, TRUE); // 右下
        }
    }
}