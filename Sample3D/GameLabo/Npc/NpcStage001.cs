using CmnDxlib;
using ModelLib;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

using DxLib.NET;
using static DxLib.NET.DX;

namespace GameLabo
{
    public class NpcStage001 : NpcStageBase
    {
        private static Random random = new Random();

        public static readonly float[,] NpcIds =
        {
            // centerX, centerY, centerZ, radius
            { 31, 128, 76, 100 },
            { -31, 128, 76, 100 },
            { -31, 128, 49, 100 },
            { 31, 128, 49, 100 },
            { 31, 128, -76, 100 },
            { -31, 128, -76, 100 },
            { -31, 128, -49, 100 },
            { 31, 128, -49, 100 },
        };

        int ATATTA = 0;

        public NpcStage001()
        {
            NpcInfo = new ModelInfo[NpcIds.GetLength(0)];
        }

        public override void Dispose()
        {
            base.Dispose();

            for (int i = 0; i < NpcInfo.Length; i++)
            {
                NpcInfo[i]?.Dispose();
                NpcInfo[i] = null;
            }
            NpcInfo = null;
        }

        public override void Logic()
        {
            base.Logic();

            int userid = StClass.UserID;
            //if (StClass.OnOffLine)
            //{
            //    userid = StClass.ManageID004;
            //}

            for (int i = 0; i < NpcInfo.Length; i++)
            {
                if (NpcInfo[i] == null)
                {
                    NpcInfo[i] = new ModelInfo();
                    NpcInfo[i].Handle = -1;
                    NpcInfo[i].Scale = VGet(0.015f, 0.015f, 0.015f);
                    NpcInfo[i].Rotation = VGet(0, 0, 0);
                    NpcInfo[i].ModelType = -1;
                    NpcInfo[i].DressUpTop = -1;
                    NpcInfo[i].DressUpUpper = 0;
                    NpcInfo[i].DressUpLower = -1;
                    NpcInfo[i].OldAnimeIndex = -1;
                    NpcInfo[i].HP = 0;
                    NpcInfo[i].UserName = "カピバラ";
                }

                ModelInfo npc = NpcInfo[i];

                //if ((StClass.OnOffLine) && (npc.Handle < 0) && (npc.ModelType >= 0))
                //{
                //    if (!StClass.DAT.model.BaseModel.ContainsKey(npc.ModelType))
                //    {
                //        continue;
                //    }
                //    NpcInfo[i].DuplicateModel(StClass.DAT.model.BaseModel[npc.ModelType].Handle, npc.ModelType);
                //    StClass.DAT.model.SetScale(ref NpcInfo[i], NpcInfo[i].Scale, StClass.DAT.model.BaseModel[npc.ModelType]);
                //}

                if (userid == StClass.UserID)
                {
                    if (npc.Handle < 0)
                    {
                        npc.ModelType = (int)Model.Model_CharaType.Capybara;
                        NpcInfo[i].DuplicateModel(StClass.DAT.model.BaseModel[npc.ModelType].Handle, npc.ModelType);
                        StClass.DAT.model.SetScale(ref NpcInfo[i], NpcInfo[i].Scale, StClass.DAT.model.BaseModel[npc.ModelType]);
                    }

                    npc.NewPosition = npc.Position;
                    npc.MoveTimer += StClass.loopTime;

                    if (npc.HP > 0)
                    {
                        if (npc.MoveTimer >= (1f + GetRand(15)))
                        {
                            npc.MoveTimer = 0f;
                            if (!npc.IsMoving)
                            {
                                // 新しい目標地点を設定
                                SetRandomTarget(ref npc, NpcIds[i, 3]);
                            }
                            npc.IsMoving = !npc.IsMoving;
                        }

                        npc.AnimeIndex = 0;
                        if (npc.IsMoving)
                        {
                            npc.AnimeIndex = 1;
                            float dx = npc.TargetPos.x - npc.NewPosition.x;
                            float dz = npc.TargetPos.z - npc.NewPosition.z;
                            float dist = (float)Math.Sqrt(dx * dx + dz * dz);

                            if (dist < 1.0f)
                            {
                                SetRandomTarget(ref npc, NpcIds[i, 3]);
                                //Debug.WriteLine($"Target X:{npc.TargetPos.x} Z:{npc.TargetPos.z}");
                            }
                            else
                            {
                                float moveDist = 2f * StClass.loopTime;
                                float ratio = moveDist / dist;
                                if (ratio > 1) ratio = 1;
                                npc.NewPosition.x += dx * ratio;
                                npc.NewPosition.z += dz * ratio;

                                float angleDeg = (float)(Math.Atan2(dx, dz) * 180.0 / Math.PI);
                                angleDeg += 180f;
                                angleDeg = (angleDeg + 360f) % 360f;
                                npc.Rotation.y = angleDeg;
                                //Debug.WriteLine($"Angle:{angleDeg} Target X:{npc.TargetPos.x} Z:{npc.TargetPos.z}");
                            }

                            // 現在の中心と距離を確認して範囲外に出ないように補正
                            VECTOR center = VGet(NpcIds[i, 0], NpcIds[i, 1], NpcIds[i, 2]);
                            float dxToCenter = npc.NewPosition.x - center.x;
                            float dzToCenter = npc.NewPosition.z - center.z;
                            float distSqToCenter = dxToCenter * dxToCenter + dzToCenter * dzToCenter;
                            float radius = NpcIds[i, 3];

                            if (distSqToCenter > radius * radius)
                            {
                                npc.IsMoving = false;
                            }
                            else
                            {
                                // 移動判定
                                VECTOR oldPos = npc.Position;
                                VECTOR newPos = oldPos;
                                bool isWall = true;
                                // --- 2. X軸移動 ---
                                newPos.x = npc.NewPosition.x;
                                if (StClass.DAT.physics.IsColliding(newPos, /*player.radius*/ 0.25f, /*player.height*/ 1.5f))
                                {
                                    newPos.x = oldPos.x;
                                }
                                else
                                {
                                    isWall = false;
                                }
                                // --- 4. Z軸移動 ---
                                newPos.z = npc.NewPosition.z;
                                if (StClass.DAT.physics.IsColliding(newPos, /*player.radius*/ 0.25f, /*player.height*/ 1.5f))
                                {
                                    newPos.z = oldPos.z;
                                }
                                else
                                {
                                    isWall = false;
                                }
                                if (isWall)
                                {
                                    npc.NewPosition.y += 1.75f;
                                    if (!StClass.DAT.physics.IsColliding(npc.NewPosition, /*player.radius*/ 0.25f, /*player.height*/ 1.5f))
                                    {
                                        newPos = npc.NewPosition;
                                    }
                                }
                                npc.Position = newPos;
                            }
                        }
                        VECTOR prevPos = npc.Position;
                        // --- 3. Y軸移動(落下) ---
                        prevPos.y -= gravity * StClass.loopTime; ;
                        if (!StClass.DAT.physics.IsColliding(prevPos, /*player.radius*/ 0.25f, /*player.height*/ 1.5f))
                        {
                            npc.Position.y = prevPos.y;
                        }
                        //VECTOR prevPos = npc.Position;
                        //// ---3.Y軸移動(落下)-- -
                        //prevPos.y -= gravity * StClass.loopTime;
                        //if (StClass.DAT.physics.GetGroundY(npc.Position, prevPos, 0.25f) == null)
                        //{
                        //    npc.Position.y = prevPos.y;
                        //}

                        // エンディング・フラグ
                        if (StClass.WRLD.GetWorldBlockId(npc.Position) == Chunks.Block_Water)
                        {
                            if ((!StClass.Ending) && (StClass.DAT.physics.MatchOnsen(npc.Position)))
                            {
                                StClass.isStayStage = false;
                                StClass.NextStageID = 2; // エンディングへ
                            }
                        }

                    }
                    else
                    {
                        if (npc.MoveTimer >= (10f + GetRand(15)))
                        {
                            // 最初にランダムな位置に出現させる
                            double angle = random.NextDouble() * 2 * Math.PI;
                            double r = Math.Sqrt(random.NextDouble()) * NpcIds[i, 3]; // 均等分布にするため√を取る
                            float x = (NpcIds[i, 0] + (float)(Math.Sin(angle) * r));
                            float z = (NpcIds[i, 2] + (float)(Math.Cos(angle) * r));
                            VECTOR newPos = VGet(x, NpcIds[i, 1], z);
                            npc.Position = newPos;
                            npc.HP = 1;
                        }
                    }

                    // 矢と当たり判定
                    {
                        foreach (KeyValuePair<int, ModelInfo> info in StClass.DAT.modelInfo.ToList())
                        {
                            ModelInfo m = StClass.DAT.modelInfo[info.Key];
                            if (m == null)
                            {
                                continue;
                            }
                            if (m.ArrowAlive == TRUE)
                            {
                                if (npc.HP > 0)
                                {
                                    MV1RefreshCollInfo(m.ArrowHandle);
                                    MV1_COLL_RESULT_POLY_DIM hit = MV1CollCheck_Sphere(m.ArrowHandle, -1, npc.Position, NpcInfo[i].CapsuleR * 2f);
                                    if (hit.HitNum > 0)
                                    {
                                        m.Mode = 4000;
                                        m.HunterStatus = 2;
                                        m.ArrowAlive = FALSE;
                                        //if (NpcInfo[i].ModelType == (int)Model.Model_CharaType.Slime)
                                        //{
                                        //    m.PreyType = (int)Model.Model_CharaType.Slime;
                                        //    m.PreyScore = 1;
                                        //}
                                        //else
                                        //{
                                        //    m.PreyType = (int)Model.Model_CharaType.SlimeBes;
                                        //    m.PreyScore = 5;
                                        //}
                                        //if (!StClass.OnOffLine)
                                        //{
                                        //StClass.MMM.Command_QuestDataSave(StClass.NetworkUserID, m.PreyType, 1);
                                        //FieldLib.QuestFinalJudgment();
                                        //}
                                        npc.HP = 0;
                                        npc.MoveTimer = 0;
                                        StClass.DAT.modelInfo[info.Key] = m;
                                        ATATTA++;
                                        if (info.Key == StClass.UserID)
                                        {
                                            StopSoundMem(StClass.DAT.mp3_Mortality);
                                            PlaySoundMem(StClass.DAT.mp3_Mortality, DX.DX_PLAYTYPE_BACK);
                                        }
                                        //Debug.WriteLine($"ATATTA{ATATTA} ModelType{npc.ModelType}");
                                        MV1DeleteModel(npc.Handle);
                                        npc.Handle = -1;
                                        npc.ModelType = -1;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }

                NpcInfo[i] = npc;
            }
        }

        private void SetRandomTarget(ref ModelInfo npc, float radius)
        {
            int lotResult = random.Next(0, StClass.DAT.modelInfo.Count - 1);
            int userid = StClass.DAT.modelInfo.ElementAt(lotResult).Key;

            if (/*(userid != StClass.ManageID003) && */(StClass.DAT.modelInfo[userid] != null) && (GetRand(100) < 20))
            {
                npc.TargetPos = StClass.DAT.modelInfo[userid].Position;
            }
            else
            {
                float degree = GetRand(360);
                float angle = Calc.DegreeToRadian(degree);
                double r = Math.Sqrt(random.NextDouble()) * radius;
                //Debug.WriteLine($"Degree:{degree} , r:{r}");
                float tx = -(float)(Math.Sin(angle) * r);
                float tz = -(float)(Math.Cos(angle) * r);
                float centerX = npc.Position.x + tx;
                float centerZ = npc.Position.z + tz;
                npc.TargetPos = VGet(centerX, npc.Position.y, centerZ);
            }
        }

        public override void Draw()
        {
            base.Draw();

            for (int i = 0; i < NpcInfo.Length; i++)
            {
                if ((NpcInfo[i] != null) && (NpcInfo[i].HP > 0))
                {
                    StClass.DAT.model.SetRotationXYZDegree(NpcInfo[i]);
                    StClass.DAT.model.PlayAnimeModel(ref NpcInfo[i], StClass.loopTime);
                    StClass.DAT.model.DrawBase(NpcInfo[i], VGet(0, 0, 0));
                }
            }
        }
    }
}
