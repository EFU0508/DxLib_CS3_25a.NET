using ModelLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

using DxLib.NET;
using static DxLib.NET.DX;
using static ModelLib.Model;

namespace GameLabo
{
    public class NpcStage002 : NpcStageBase
    {
        private List<VECTOR> fog;

        public NpcStage002() 
        {
            NpcInfo = new ModelInfo[2];

            fog = new List<VECTOR>();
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

        public override void Init()
        {
            base.Init();


            {
                ModelInfo npc = new ModelInfo();
                npc.Handle = -1;
                npc.Scale = VGet(0.01f, 0.01f, 0.01f);
                npc.Rotation = VGet(0, 0, 0);
                npc.Position = VGet(0, 0, 0);
                npc.ModelType = (int)Model_CharaType.Usochan;
                npc.DressUpTop = -1;
                npc.DressUpUpper = 0;
                npc.DressUpLower = -1;
                npc.UserName = "かわうそ";
                npc.DuplicateModel(StClass.DAT.model.BaseModel[npc.ModelType].Handle, npc.ModelType);
                StClass.DAT.model.SetScale(ref npc, npc.Scale, StClass.DAT.model.BaseModel[npc.ModelType]);
                StClass.DAT.model.SetRotationXYZDegree(npc);
                StClass.DAT.model.SetPosition(npc);
                npc.AnimeIndex = Model.C019_Sit;
                NpcInfo[0] = npc;
            }

            {
                ModelInfo npc = new ModelInfo();
                npc.Handle = -1;
                npc.Scale = VGet(0.04f, 0.04f, 0.04f);
                npc.Rotation = VGet(0, 20, 0);
                npc.Position = VGet(0, 0, 0);
                npc.ModelType = (int)Model_CharaType.Capybara;
                npc.DressUpTop = -1;
                npc.DressUpUpper = 0;
                npc.DressUpLower = -1;
                npc.UserName = "カピバラ";
                npc.DuplicateModel(StClass.DAT.model.BaseModel[npc.ModelType].Handle, npc.ModelType);
                StClass.DAT.model.SetScale(ref npc, npc.Scale, StClass.DAT.model.BaseModel[npc.ModelType]);
                StClass.DAT.model.SetRotationXYZDegree(npc);
                StClass.DAT.model.SetPosition(npc);
                npc.AnimeIndex = 2;
                NpcInfo[1] = npc;
            }

            // 
            Chunks.Chunk chunk = new Chunks.Chunk();
            chunk.blockIds = new ushort[Chunks.blockX, Chunks.blockY, Chunks.blockZ];
            for (int z = 0; z < Chunks.blockZ; z++)
            {
                for (int y = 0; y < Chunks.blockY; y++)
                {
                    for (int x = 0; x < Chunks.blockX; x++)
                    {
                        ushort u;
                        if (y == 0)
                        {
                            if (z > 3)
                            {
                                u = Chunks.Block_Air;
                            }
                            else if (x == 0)
                            {
                                u = Chunks.Block_RedBrick;
                            }
                            else if (x == 15)
                            {
                                u = Chunks.Block_RedBrick;
                            }
                            else if (z == 0)
                            {
                                u = Chunks.Block_RedBrick;
                            }
                            else if (z == 3)
                            {
                                u = Chunks.Block_RedBrick;
                            }
                            else
                            {
                                u = Chunks.Block_Water;
                            }
                        }
                        else
                        {
                            u = Chunks.Block_Air;
                        }
                        chunk.blockIds[x, y, z] = u;
                    }
                }
            }
            StClass.WRLD.chunks.dicChunks[(0, 0, 0)] = chunk;
            StClass.WRLD.chunks.CreateVertex((0, 0, 0));
        }

        public override void Term()
        {
            base.Term();

            for (int i = 0; i < NpcInfo.Length; i++)
            {
                NpcInfo[i]?.Dispose();
                NpcInfo[i] = null;
            }
        }

        public override void Logic()
        {
            base.Logic();

            // 霧
            if (DX.GetRand(100) < 10)
            {
                VECTOR v = VGet(GetRand(16), GetRand(2), 0);
                fog.Add(v);
            }

            for (int i = 0; i < fog.Count; i++)
            {
                VECTOR v = fog[i];
                v.z += StClass.loopTime;
                fog[i] = v;
                if (v.z > 1.5)
                {
                    fog.RemoveAt(i);
                    i--;
                }
            }

            for (int i = 0; i < NpcInfo.Length; i++)
            {
                if (NpcInfo[i] != null)
                {
                    ModelInfo m = NpcInfo[i];
                    StClass.DAT.model.PlayAnimeModel(ref m, StClass.loopTime, false);
                    NpcInfo[i] = m;
                }
            }
        }

        public override void Draw()
        {
            base.Draw();

            for (int i = 0; i < NpcInfo.Length; i++)
            {
                if (NpcInfo[i] != null)
                {
                    if (NpcInfo[i].ModelType == (int)Model_CharaType.Capybara)
                    {
                        StClass.DAT.model.DrawBase(NpcInfo[i], VGet(9, 0, 2));
                    }
                    else
                    {
                        StClass.DAT.model.Draw(NpcInfo[i], VGet(7, 0, 2));
                    }
                }
            }

            foreach (var v in fog)
            {
                VECTOR vec = VGet(0, v.y, v.x);

                DrawBillboard3D(VGet(v.x, v.y + 1.5f, 0),
                    0.5f, 0.5f,
                    v.z,
                    0.0f,
                    StClass.DAT.FogHandle, TRUE);
            }
        }
    }
}
