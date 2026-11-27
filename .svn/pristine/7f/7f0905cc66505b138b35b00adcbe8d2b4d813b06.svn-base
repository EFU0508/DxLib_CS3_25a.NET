using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

using DxLib.NET;
using static DxLib.NET.DX;

namespace GameLabo
{
    public class Distortion : IDisposable
    {
        const float DistPowerMax = 3f;
        public float DistPower = 0.0f;

        private float target = 0.0f;
        private bool targetDist = false;
        public bool IsTargetDist
        {
            get { return targetDist; }
            set { targetDist = value; }
        }

        private int DistVS;
        private int DistPS;
        private int DistCB;

        private struct sDistCB
        {
            public float time;
            public float resX;
            public float resY;
            public float areaMinX;
            public float areaMaxX;
            public float areaMinY;
            public float areaMaxY;
            public float distortPower;
        }

        private VERTEX3DSHADER[] fsq = new VERTEX3DSHADER[4];
        private ushort[] fsqIdx = new ushort[] { 0, 1, 2, 2, 1, 3 };
        private int sceneTex;

        public Distortion()
        {
            fsq[0].pos = new VECTOR(0, 0, 0);
            fsq[0].u = 0.0f;
            fsq[0].v = 1.0f;
            fsq[1].pos = new VECTOR(StClass.GAME_WIDTH, 0, 0);
            fsq[1].u = 1.0f;
            fsq[1].v = 1.0f;
            fsq[2].pos = new VECTOR(0, StClass.GAME_HEIGHT, 0);
            fsq[2].u = 0.0f;
            fsq[2].v = 0.0f;
            fsq[3].pos = new VECTOR(StClass.GAME_WIDTH, StClass.GAME_HEIGHT, 0);
            fsq[3].u = 1.0f;
            fsq[3].v = 0.0f;

            DistVS = LoadVertexShader(".\\GameLabo\\Resources\\Shader\\DistortionVS.vso");
            DistPS = LoadPixelShader(".\\GameLabo\\Resources\\Shader\\DistortionPS.pso");
            DistCB = CreateShaderConstantBuffer(Marshal.SizeOf<sDistCB>());

            sceneTex = MakeScreen(StClass.GAME_WIDTH, StClass.GAME_HEIGHT, TRUE);

            DistPower = 0.0f;
        }

        public void Dispose()
        {
            // Clean up distortion shader resources here
            DeleteGraph(sceneTex);
            DeleteShader(DistVS);
            DeleteShader(DistPS);
            DeleteShaderConstantBuffer(DistCB);
        }

        public void FadeIn()
        {
            target = -1.0f;
            targetDist = true;
        }

        public void FadeOut()
        {
            target = 1.0f;
            targetDist = true;
        }

        public bool Update(float deltaTime)
        {
            DistPower += deltaTime * target;

            if (DistPower < 0f)
            {
                DistPower = 0f;
                targetDist = false;
                return true;
            }
            else if (DistPower > DistPowerMax)
            {
                DistPower = DistPowerMax;
                targetDist = false;
                return true;
            }

            return false;
        }

        public void SetShaderMode()
        {
            SetDrawScreen(sceneTex);

            SetUseZBufferFlag(TRUE);
            SetWriteZBufferFlag(TRUE);
            SetCameraNearFar(0.1f, 1000.0f);    // 正射影では使わない
            SetZBufferBitDepth(24);             // 正射影では使わない
        }

        public void SetShaderDraw(float areaMinX, float areaMaxX, float areaMinY, float areaMaxY, float distortPower)
        {
            SetDrawScreen(DX_SCREEN_BACK);
            SetDrawBlendMode(DX_BLENDMODE_ALPHA, 255);

            sDistCB cb = new sDistCB();
            cb.time = StClass.lastTime;
            cb.resX = StClass.GAME_WIDTH;
            cb.resY = StClass.GAME_HEIGHT;
            cb.areaMinX = areaMinX;
            cb.areaMaxX = areaMaxX;
            cb.areaMinY = areaMinY;
            cb.areaMaxY = areaMaxY;
            cb.distortPower = distortPower;

            // 定数バッファへ転送
            IntPtr intPtr = GetBufferShaderConstantBuffer(DistCB);
            Marshal.StructureToPtr(cb, intPtr, false);
            UpdateShaderConstantBuffer(DistCB);
            SetShaderConstantBuffer(DistCB, DX_SHADERTYPE_PIXEL, 4);

            // シェーダーにセット
            SetUseVertexShader(DistVS);
            SetUsePixelShader(DistPS);

            // テクスチャとしてシーンをセット
            SetUseTextureToShader(0, sceneTex);

            // スクリーン全面描画
            DrawPolygonIndexed3DToShader(fsq, fsq.Length, fsqIdx, 2);

            // 後始末
            SetUseVertexShader(-1);
            SetUsePixelShader(-1);
            SetUseTextureToShader(0, -1);

            // 描画
            SetDrawBlendMode(DX_BLENDMODE_NOBLEND, 0);
        }
    }
}
