using CmnDxlib;
using ModelLib;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DxLib.NET;
using static DxLib.NET.DX;

namespace GameLabo
{
    public partial class BaseController : IDisposable
    {
        public void PlayerController()
        {
            // プレイヤー処理
            StClass.WRLD.atlasViewNum += StClass.loopTime;
            if (StClass.WRLD.atlasViewNum > World.atlasViewNumMax) StClass.WRLD.atlasViewNum = World.atlasViewNumMax;

            if (StClass.INP.IsKeyPressed(KEY_INPUT_O))
            {
                StClass.CameraDistanceNo = (StClass.CameraDistanceNo + 1) % StClass.CameraDistances.Length;
                StClass.CameraDistance = StClass.CameraDistances[StClass.CameraDistanceNo];
            }

            ModelInfo m = StClass.DAT.modelInfo[StClass.UserID];

            // カメラ
            if ((StClass.INP.JoypadXBuf2 != 0f) || (StClass.INP.JoypadYBuf2 != 0f))
            {
                StClass.CameraAngleHorizon += ((90.0f / 1000f) * (float)StClass.INP.JoypadXBuf2) * StClass.loopTime;
                StClass.CameraAngleVertical -= ((90.0f / 1000f) * (float)StClass.INP.JoypadYBuf2) * StClass.loopTime;
                if (StClass.CameraAngleVertical > 89f) StClass.CameraAngleVertical = 89f;
                if (StClass.CameraAngleVertical < -89f) StClass.CameraAngleVertical = -89f;
            }
            else
            {
                if (StClass.INP.IsKeyHeld(KEY_INPUT_A))
                {
                    StClass.CameraAngleHorizon -= (90.0f * StClass.loopTime);
                    StClass.CameraAngleHorizon = (StClass.CameraAngleHorizon + 360f) % 360.0f;
                }
                else if (StClass.INP.IsKeyHeld(KEY_INPUT_D))
                {
                    StClass.CameraAngleHorizon += (90.0f * StClass.loopTime);
                    StClass.CameraAngleHorizon = (StClass.CameraAngleHorizon + 360f) % 360.0f;
                }
                if (StClass.INP.IsKeyHeld(KEY_INPUT_W))
                {
                    StClass.CameraAngleVertical += (90.0f * StClass.loopTime);
                    if (StClass.CameraAngleVertical > 89f) StClass.CameraAngleVertical = 89f;
                }
                else if (StClass.INP.IsKeyHeld(KEY_INPUT_S))
                {
                    StClass.CameraAngleVertical -= (90.0f * StClass.loopTime);
                    if (StClass.CameraAngleVertical < -89f) StClass.CameraAngleVertical = -89f;
                }
            }

            {
                m.Speed = 0;
                if (StClass.DAT.selectBlockID <= 0)
                {
                    m.AnimeIndex = Model.C001_Idle;
                }
                else
                {
                    m.AnimeIndex = Model.C014_TorchIdle;
                }
                if ((StClass.INP.JoypadXBuf1 != 0f) || (StClass.INP.JoypadYBuf1 != 0f))
                {
                    float pad = (float)(Math.Abs(StClass.INP.JoypadXBuf1) | Math.Abs(StClass.INP.JoypadYBuf1));
                    if (StClass.INP.IsKeyHeld(KEY_INPUT_0))
                    {
                        m.Speed = pad / 1000f * run_speed;
                    }
                    else
                    {
                        m.Speed = pad / 1000f * (run_speed / 2f);
                    }

                    float angle = (float)Math.Atan2(-StClass.INP.JoypadXBuf1, StClass.INP.JoypadYBuf1); // Y軸とX軸の値から角度を計算
                    angle = angle * 180.0f / DX_PI_F; // ラジアンを度に変換
                    m.Rotation.y = (angle + StClass.CameraAngleHorizon) % 360f;
                }
                else
                {
                    if (StClass.INP.IsKeyHeld(KEY_INPUT_UP) && StClass.INP.IsKeyHeld(KEY_INPUT_LEFT))
                    {
                        m.Speed = run_speed / 2f;
                        m.Rotation.y = (135f + StClass.CameraAngleHorizon) % 360f;
                    }
                    else if (StClass.INP.IsKeyHeld(KEY_INPUT_UP) && StClass.INP.IsKeyHeld(KEY_INPUT_RIGHT))
                    {
                        m.Speed = run_speed / 2f;
                        m.Rotation.y = (225f + StClass.CameraAngleHorizon) % 360f;
                    }
                    else if (StClass.INP.IsKeyHeld(KEY_INPUT_DOWN) && StClass.INP.IsKeyHeld(KEY_INPUT_LEFT))
                    {
                        m.Speed = run_speed / 2f;
                        m.Rotation.y = (45f + StClass.CameraAngleHorizon) % 360f;
                    }
                    else if (StClass.INP.IsKeyHeld(KEY_INPUT_DOWN) && StClass.INP.IsKeyHeld(KEY_INPUT_RIGHT))
                    {
                        m.Speed = run_speed / 2f;
                        m.Rotation.y = (315f + StClass.CameraAngleHorizon) % 360f;
                    }
                    else if (StClass.INP.IsKeyHeld(KEY_INPUT_UP))
                    {
                        m.Speed = run_speed / 2f;
                        m.Rotation.y = (180f + StClass.CameraAngleHorizon) % 360f;
                    }
                    else if (StClass.INP.IsKeyHeld(KEY_INPUT_DOWN))
                    {
                        m.Speed = run_speed / 2f;
                        m.Rotation.y = (0f + StClass.CameraAngleHorizon) % 360f;
                    }
                    else if (StClass.INP.IsKeyHeld(KEY_INPUT_LEFT))
                    {
                        m.Speed = run_speed / 2f;
                        m.Rotation.y = (90f + StClass.CameraAngleHorizon) % 360f;
                    }
                    else if (StClass.INP.IsKeyHeld(KEY_INPUT_RIGHT))
                    {
                        m.Speed = run_speed / 2f;
                        m.Rotation.y = (270f + StClass.CameraAngleHorizon) % 360f;
                    }
                    if (StClass.INP.IsKeyHeld(KEY_INPUT_LSHIFT) && (m.Speed > 0f))
                    {
                        m.Speed = run_speed;
                    }
                }

                if ((m.HunterStatus) == 1 || (StClass.ShaderDistortion.IsTargetDist))
                {
                    m.Speed = 0;
                }

                m.ButtonA = FALSE;
                if (StClass.INP.IsKeyHeld(KEY_INPUT_Z)) m.ButtonA = TRUE;
                m.ButtonB = FALSE;
                if (StClass.INP.IsKeyHeld(KEY_INPUT_C)) m.ButtonB = TRUE;
                m.ButtonX = FALSE;
                if (StClass.INP.IsKeyHeld(KEY_INPUT_X) || StClass.INP.IsKeyHeld(KEY_INPUT_P)) m.ButtonX = TRUE;
                m.ButtonY = FALSE;
                if (StClass.INP.IsKeyHeld(KEY_INPUT_Y)) m.ButtonY = TRUE;
            }

            if (StClass.INP.IsKeyPressed(KEY_INPUT_U))
            {
                m.Position.x = 0.5f;
                m.Position.y = 128f;
                m.Position.z = 0.5f;

                StClass.WRLD.neededChunks.Clear();
                StClass.WRLD.pendingChunks.Clear();

                StClass.WRLD.atlasViewNum = 3;
                for (int z = 0; z < StClass.WRLD.atlasViewNum; z++)
                {
                    for (int x = 0; x < StClass.WRLD.atlasViewNum; x++)
                    {
                        StClass.WRLD.MakeAtlas((x - ((int)StClass.WRLD.atlasViewNum / 2), 0, z - ((int)StClass.WRLD.atlasViewNum / 2)));
                    }
                }
                for (int z = 0; z < StClass.WRLD.atlasViewNum; z++)
                {
                    for (int x = 0; x < StClass.WRLD.atlasViewNum; x++)
                    {
                        StClass.WRLD.chunks.CreateVertex((x - ((int)StClass.WRLD.atlasViewNum / 2), 0, z - ((int)StClass.WRLD.atlasViewNum / 2)));
                    }
                }
            }

            VECTOR velocity = VGet(0f, 0f, 0f);
            if (m.Speed > 0)
            {
                if (m.Speed < run_speed)
                {
                    m.AnimeIndex = Model.C002_Walk;
                }
                else
                {
                    m.AnimeIndex = Model.C003_Run;
                }

                float r = Calc.DegreeToRadian(m.Rotation.y);
                velocity.x = -((float)Math.Sin(r) * m.Speed * StClass.loopTime);
                velocity.z = -((float)Math.Cos(r) * m.Speed * StClass.loopTime);
            }
            // ジャンプ入力
            if (StClass.INP.IsKeyPressed(KEY_INPUT_Z) && m.IsGround && (m.HunterStatus != 1))
            {
                //m.verticalVelocity = 0.75f; // ジャンプ力
                m.verticalVelocity = 0.95f; // ジャンプ力
                m.isJumping = true;
            }
            else
            {
                // --- 1. 重力適用 ---
                m.verticalVelocity -= gravity * StClass.loopTime;
            }

            VECTOR oldPos = m.Position;
            VECTOR newPos = oldPos;

            // --- 2. X軸移動 ---
            newPos.x += velocity.x;
            if (StClass.DAT.physics.IsColliding(newPos, /*player.radius*/ 0.25f, /*player.height*/ 1.5f))
            {
                newPos.x = oldPos.x;
                velocity.x = 0;
            }

            // --- 4. Z軸移動 ---
            newPos.z += velocity.z;
            if (StClass.DAT.physics.IsColliding(newPos, /*player.radius*/ 0.25f, /*player.height*/ 1.5f))
            {
                newPos.z = oldPos.z;
                velocity.z = 0;
            }

            // --- 3. Y軸移動 ---
            newPos.y += m.verticalVelocity;
            float? groundY = StClass.DAT.physics.GetGroundY(oldPos, newPos, 0.25f);
            if (groundY.HasValue)
            {
                newPos.y = groundY.Value;
                m.verticalVelocity = 0;
                m.IsGround = true;
                m.isJumping = false;
            }
            else
            {
                m.IsGround = false;
            }

            // 底抜け防止
            if (newPos.y < 0f)
            {
                newPos.y = 0f;
                m.verticalVelocity = 0f;
                m.IsGround = true;
            }
            else if (newPos.y > 255f)
            {
                newPos.y = 255f;
                m.verticalVelocity = 0f;
            }

            // --- 5. 位置確定 ---
            m.Position = newPos;

            // 切り替え
            if (StClass.INP.IsKeyPressed(KEY_INPUT_SPACE) || StClass.INP.IsKeyPressed(KEY_INPUT_RETURN))
            {
                if (m.Mode == 0)
                {
                    m.Mode = 4000;
                }
                else
                {
                    m.Mode = 0;
                }
            }

            StClass.DAT.modelInfo[StClass.UserID] = m;

            switch (StClass.DAT.modelInfo[StClass.UserID].Mode)
            {
                case 0:
                    FieldOperation();
                    break;
                case 4000:
                    HunterOperation();
                    break;
            }
        }
    }
}
