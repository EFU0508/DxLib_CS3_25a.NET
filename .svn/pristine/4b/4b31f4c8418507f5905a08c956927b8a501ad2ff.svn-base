using GameLabo;
using ModelLib;
using System;
using System.Collections.Generic;
using System.Linq;
using static CmnDxlib.Func;

using DxLib.NET;
using static DxLib.NET.DX;

namespace Stage000
{
    public class StageView : BaseView
    {
        public StageView()
        {
            StClass.ShaderDistortion.FadeIn();
        }

        public override void Dispose()
        {
            base.Dispose();
        }

        public override void Draw()
        {
            SetDrawScreen(DX_SCREEN_BACK);
            SetUseZBufferFlag(TRUE);
            SetWriteZBufferFlag(TRUE);
            SetCameraNearFar(0.1f, 1000.0f);    // 正射影では使わない
            SetZBufferBitDepth(24);             // 正射影では使わない

            UpdateBackgroundColor(StClass.virtualTime);
            ClearDrawScreen();

            if (StClass.ShaderDistortion.IsTargetDist)
            {
                StClass.ShaderDistortion.SetShaderMode();
                UpdateBackgroundColor(StClass.virtualTime);
                ClearDrawScreen();
            }

            base.Draw();

            base.CameraUpdate(VAdd(StClass.DAT.modelInfo[StClass.UserID].Position, VGet(0, 1.5f, 0)), StClass.CameraDistance, StClass.CameraAngleHorizon, StClass.CameraAngleVertical, StClass.CameraDistanceNo);

            // ライト方向の更新
            UpdateDirectionalLight(StClass.DAT.modelInfo[StClass.UserID].Position, StClass.DAT.SunHandle, StClass.virtualTime, -1, StClass.DAT.MoonHandle);

            StClass.WRLD.DrawAroundPlayer(StClass.DAT.modelInfo[StClass.UserID].Position);

            {
                // NPCの描画
                StClass.NPC.Draw();
            }

            if (StClass.DAT.modelInfo.ContainsKey(StClass.UserID) && (StClass.DAT.modelInfo[StClass.UserID] != null))
            {
                ModelInfo m = StClass.DAT.modelInfo[StClass.UserID];

                if (!(StClass.CameraDistanceNo == 2))
                {
                    StClass.DAT.model.Draw(m);
                }

                if (m.Mode == 0)
                {
                    VECTOR rightHandPos = MV1GetFramePosition(
                    m.Handle,
                    StClass.DAT.model.BaseModel[m.ModelType].LeftHand);
                    DrawHandBlock(rightHandPos);

                    // エイム
                    StClass.WRLD.DrawAim();

                    DrawHotbar();
                }
                else
                {
                    // 弓
                    {
                        MV1SetPosition(StClass.DAT.model.Bow_WoodHandle, m.BowPosition);
                        MV1SetRotationXYZDegree(StClass.DAT.model.Bow_WoodHandle, m.BowRotation);
                        MV1DrawModel(StClass.DAT.model.Bow_WoodHandle);
                    }
                    // 矢
                    {
                        if ((m.HunterStatus == 0) || (m.HunterStatus == 2))
                        {
                            MV1SetRotationXYZDegree(m.ArrowHandle, m.ArrowRotation);
                        }
                        else if (m.HunterStatus == 1)
                        {
                            MV1SetRotationXYZDegree(m.ArrowHandle, m.ArrowRotation);

                            const int size = 10;
                            uint color1 = GetColor(255, 255, 255);
                            uint color0 = GetColor(0, 0, 0);
                            VECTOR Center = ConvWorldPosToScreenPos(m.ArrowMidpoint);
                            int CenterX = (int)Center.x;
                            int CenterY = (int)Center.y;
                            // 縦線
                            DrawLine(CenterX + 1, CenterY - size + 1, CenterX + 1, CenterY + size + 1, color0);
                            // 横線
                            DrawLine(CenterX - size + 1, CenterY + 1, CenterX + size + 1, CenterY + 1, color0);
                            // 縦線
                            DrawLine(CenterX, CenterY - size, CenterX, CenterY + size, color1);
                            // 横線
                            DrawLine(CenterX - size, CenterY, CenterX + size, CenterY, color1);
                        }
                        MV1SetPosition(m.ArrowHandle, m.ArrowPosition);
                        MV1DrawModel(m.ArrowHandle);
                    }
                }
            }

            SetFontSize(32);

            string hourStr = StClass.virtualTime.Hours.ToString("D2");
            string miniStr = (StClass.virtualTime.Minutes / 10 * 10).ToString("D2");
            DrawString(StClass.GAME_WIDTH - 90, 0, $"{hourStr}:{miniStr}", GetColor(255, 255, 255));

            DrawFormatString(0, StClass.GAME_HEIGHT - 70, GetColor(255, 255, 255), "Queueing:{0}", StClass.WRLD.pendingChunks.Count);

            int x = (int)Math.Floor(StClass.DAT.modelInfo[StClass.UserID].Position.x);
            int y = (int)Math.Floor(StClass.DAT.modelInfo[StClass.UserID].Position.y);
            int z = (int)Math.Floor(StClass.DAT.modelInfo[StClass.UserID].Position.z);
            DrawFormatString(0, StClass.GAME_HEIGHT - 40, GetColor(255, 255, 255), "X:{0} Y:{1} Z:{2}", x, y, z);

            if (StClass.ShaderDistortion.IsTargetDist)
            {
                StClass.ShaderDistortion.SetShaderDraw(0.0f, StClass.GAME_WIDTH, 0.0f, StClass.GAME_HEIGHT, StClass.ShaderDistortion.DistPower);
            }
        }
    }
}