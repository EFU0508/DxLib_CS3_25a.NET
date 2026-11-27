using GameLabo;
using System;
using System.Collections.Generic;
using System.Linq;
using static CmnDxlib.Func;
using static CmnDxlib.Calc;
using static DxLib.NET.DX;

namespace Stage002
{
    public class StageView : BaseView
    {
        public StageView()
        {
            SetDrawBlendMode(DX_BLENDMODE_ALPHA, 255);
        }

        public override void Dispose()
        {
            base.Dispose();

            SetDrawBlendMode(DX_BLENDMODE_NOBLEND, 0);
        }

        public override void Draw()
        {
            base.Draw();

            base.CameraUpdate(VAdd(VGet(8, 4, 0), VGet(0, 1.5f, 0)), VGet(0, 0, -10), 0, 0, -1);

            // ライト方向の更新
            UpdateDirectionalLight(VGet(0, 0, 0), -1, new DateTime(1900, 1, 1, 19, 10, 0), -1, -1);

            {
                // NPCの描画
                StClass.NPC.Draw();
            }

            if (StClass.WRLD.chunks.dicChunks.ContainsKey((0, 0, 0)))
            {
                DrawPolygon3D_UseVertexBuffer(StClass.WRLD.chunks.dicChunks[(0, 0, 0)].vertexBufferHandle,
                                                StClass.DAT.blockTextures, TRUE);
            }
        }
    }
}
