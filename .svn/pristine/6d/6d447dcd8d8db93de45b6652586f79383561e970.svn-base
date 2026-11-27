using CmnDxlib;
using ModelLib;
using System;
using System.Diagnostics;

using DxLib.NET;
using static DxLib.NET.DX;

namespace GameLabo
{
    public partial class BaseController : IDisposable
    {
        public void HunterOperation()
        {
            ModelInfo m = StClass.DAT.modelInfo[StClass.UserID];

            if ((m.ButtonX == TRUE) && (!m.isJumping))
            {
                if (m.ArrowAlive == FALSE)
                {
                    m.HunterStatus = 1;
                    m.AnimeIndex = 7;
                }
            }
            else if (m.HunterStatus == 1)
            {
                if (m.ButtonX == TRUE)
                {
                    m.AnimeIndex = 7;
                }
                else
                {
                    StopSoundMem(StClass.DAT.mp3_Cob);
                    PlaySoundMem(StClass.DAT.mp3_Cob, DX.DX_PLAYTYPE_BACK);

                    m.ArrowAlive = TRUE;
                    m.HunterStatus = 0;
                    m.AnimeIndex = 0;
                }
            }

            if ((m.HunterStatus != 0) && (m.HunterStatus != 2))
            {
                m.Speed = 0;
            }

            // 弓
            {
                m.BowPosition = MV1GetFramePosition(m.Handle, StClass.DAT.model.BaseModel[m.ModelType].LeftHandMiddle1);
                if ((m.HunterStatus == 0) || (m.HunterStatus == 2))
                {
                    m.BowRotation = VGet(m.Rotation.x + 45f, m.Rotation.y, m.Rotation.z);
                }
                else
                {
                    m.BowRotation = m.Rotation;
                }
            }

            // 矢
            {
                if (((m.HunterStatus == 0) || (m.HunterStatus == 2)) && (m.ArrowAlive == FALSE))
                {
                    m.ArrowPosition = MV1GetFramePosition(m.Handle, StClass.DAT.model.BaseModel[m.ModelType].RightHandMiddle1);
                    m.ArrowRotation = m.Rotation;
                }
                else if (m.HunterStatus == 1)
                {
                    m.ArrowPosition = MV1GetFramePosition(m.Handle, StClass.DAT.model.BaseModel[m.ModelType].RightHandMiddle1);
                    m.ArrowRotation = VGet(m.Rotation.x, m.Rotation.y + 180f, m.Rotation.z);

                    float angleY = Calc.DegreeToRadian(m.Rotation.y + 180f);
                    VECTOR direction = VGet((float)Math.Sin(angleY), 0, (float)Math.Cos(angleY));
                    m.ArrowMidpoint = VAdd(VGet(m.Position.x, m.Position.y + (m.Height / 2f), m.Position.z), VScale(direction, 30.0f));
                }
                else if (m.ArrowAlive == TRUE)
                {
                    VECTOR? newArrowPosition = ArrowMove(m.ArrowPosition, m.ArrowMidpoint, 20f, StClass.loopTime);
                    if (newArrowPosition == null)
                    {
                        m.Mode = 4000;
                        m.ArrowAlive = FALSE;
                        m.PreyType = 0;
                        m.PreyScore = 0;
                    }
                    else
                    {
                        m.ArrowPosition = newArrowPosition.Value;
                    }
                }
            }

            StClass.DAT.model.PlayAnimeModel(ref m, StClass.loopTime);

            StClass.DAT.modelInfo[StClass.UserID] = m;
        }

        private VECTOR? ArrowMove(VECTOR a, VECTOR b, float speed, float deltaTime)
        {
            VECTOR direction = VSub(b, a);       // b - a の方向ベクトル
            float distance = VSize(direction);  // a と b の距離
            if (distance < (speed * deltaTime))
            {
                return null; // bに到達
            }
            VECTOR normalizedDirection = VNorm(direction); // 正規化された方向ベクトル
            return VAdd(a, VScale(normalizedDirection, speed * deltaTime));
        }
    }
}
