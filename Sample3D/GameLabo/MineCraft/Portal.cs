using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

using DxLib.NET;
using static DxLib.NET.DX;

namespace GameLabo
{
    public partial class Physics : IDisposable
    {
        // GrassWood
        // ガラスと木の場合、ネザーゲートにする
        // 3Dパターン（Z=奥行き, Y=高さ, X=幅）
        ushort[,,] grassWoodPattern = new ushort[,,]
        {
            { // z=0
                { Chunks.Block_Wood, Chunks.Block_Wood, Chunks.Block_Wood, Chunks.Block_Wood },
                { Chunks.Block_Wood, Chunks.Block_Grass, Chunks.Block_Grass, Chunks.Block_Wood },
                { Chunks.Block_Wood, Chunks.Block_Grass, Chunks.Block_Grass, Chunks.Block_Wood },
                { Chunks.Block_Wood, Chunks.Block_Grass, Chunks.Block_Grass, Chunks.Block_Wood },
                { Chunks.Block_Wood, Chunks.Block_Wood, Chunks.Block_Wood, Chunks.Block_Wood },
            }
        };

        // Nether
        // ネザーゲートの場合、ガラスと木にする
        // 3Dパターン（Z=奥行き, Y=高さ, X=幅）
        ushort[,,] netherPattern = new ushort[,,]
        {
            { // z=0
                { Chunks.Block_Wood, Chunks.Block_Wood, Chunks.Block_Wood, Chunks.Block_Wood },
                { Chunks.Block_Wood, Chunks.Block_Obs, Chunks.Block_Obs, Chunks.Block_Wood },
                { Chunks.Block_Wood, Chunks.Block_Obs, Chunks.Block_Obs, Chunks.Block_Wood },
                { Chunks.Block_Wood, Chunks.Block_Obs, Chunks.Block_Obs, Chunks.Block_Wood },
                { Chunks.Block_Wood, Chunks.Block_Wood, Chunks.Block_Wood, Chunks.Block_Wood },
            }
        };

        // Onsen
        // 温泉の場合、フラグを立てる
        // 3Dパターン（Z=奥行き, Y=高さ, X=幅）
        ushort[,,] onsenPattern = new ushort[,,]
        {
            { // z=0
                { Chunks.Block_RedBrick, Chunks.Block_RedBrick, Chunks.Block_RedBrick, Chunks.Block_RedBrick, Chunks.Block_RedBrick  },
            },
            {
                { Chunks.Block_RedBrick, Chunks.Block_Water, Chunks.Block_Water, Chunks.Block_Water, Chunks.Block_RedBrick  },
            },
            {
                { Chunks.Block_RedBrick, Chunks.Block_Water, Chunks.Block_Water, Chunks.Block_Water, Chunks.Block_RedBrick  },
            },
            {
                { Chunks.Block_RedBrick, Chunks.Block_Water, Chunks.Block_Water, Chunks.Block_Water, Chunks.Block_RedBrick  },
            },
            {
                { Chunks.Block_RedBrick, Chunks.Block_Water, Chunks.Block_Water, Chunks.Block_Water, Chunks.Block_RedBrick  },
            },
            {
                { Chunks.Block_RedBrick, Chunks.Block_RedBrick, Chunks.Block_RedBrick, Chunks.Block_RedBrick, Chunks.Block_RedBrick  },
            },
        };

        private struct PortalInfo
        {
            public (int x, int y, int z) Pos;
            public ushort BlockId;
        }
        private Queue<PortalInfo> ConversionBlock = new Queue<PortalInfo>();

        public bool MatchOnsen(VECTOR pos)
        {
            return MatchOnsen(((int)Math.Floor(pos.x), (int)Math.Floor(pos.y), (int)Math.Floor(pos.z)));
        }
        private bool MatchOnsen((int x, int y, int z) placedPos)
        {
            return MatchPattern(placedPos, onsenPattern);
        }

        public void CheckPortalBlockOn(VECTOR pos)
        {
            CheckPortalBlockOn(((int)Math.Floor(pos.x), (int)Math.Floor(pos.y), (int)Math.Floor(pos.z)));
        }
        public void CheckPortalBlockOn((int x, int y, int z) pos)
        {
            // ガラスと木の場合、ネザーゲートにする
            if (MatchGrassWood(pos))
            {
                return;
            }
        }

        public void CheckPortalBlockOff(VECTOR pos)
        {
            CheckPortalBlockOff(((int)Math.Floor(pos.x), (int)Math.Floor(pos.y), (int)Math.Floor(pos.z)));
        }
        public void CheckPortalBlockOff((int x, int y, int z) pos)
        {
            // ネザーゲートの場合、ガラスと木にする
            if (MatchNether(pos))
            {
                return;
            }
        }

        private bool MatchGrassWood((int x, int y, int z) placedPos)
        {
            if (MatchPattern(placedPos, grassWoodPattern))
            {
                while (ConversionBlock.Count > 0)
                {
                    PortalInfo info = ConversionBlock.Dequeue();
                    ushort newBlockId = info.BlockId;
                    if (info.BlockId == Chunks.Block_Grass)
                        newBlockId = Chunks.Block_Obs;
                    StClass.WRLD.EnqueueBlockPlacement(info.Pos, newBlockId);
                }
                return true;
            }
            return false;
        }

        private bool MatchNether((int x, int y, int z) placedPos)
        {
            if (MatchPattern(placedPos, netherPattern))
            {
                while (ConversionBlock.Count > 0)
                {
                    PortalInfo info = ConversionBlock.Dequeue();
                    ushort newBlockId = info.BlockId;
                    if (info.BlockId == Chunks.Block_Obs)
                        newBlockId = Chunks.Block_Grass;
                    StClass.WRLD.EnqueueBlockPlacement(info.Pos, newBlockId);
                }
                return true;
            }
            return false;
        }

        private bool MatchPattern((int x, int y, int z) placedPos, ushort[,,] portalPattern)
        {
            int depth = portalPattern.GetLength(0); // Z
            int height = portalPattern.GetLength(1); // Y
            int width = portalPattern.GetLength(2); // X

            // 回転を4方向試す
            for (int rot = 0; rot < 4; rot++)
            {
                // パターン内のすべてのセルを「基準セル」として試す
                for (int baseZ = 0; baseZ < depth; baseZ++)
                {
                    for (int baseY = 0; baseY < height; baseY++)
                    {
                        for (int baseX = 0; baseX < width; baseX++)
                        {
                            ConversionBlock.Clear();
                            if (TryMatchWithBase(placedPos, baseX, baseY, baseZ, rot, portalPattern))
                                return true;
                        }
                    }
                }
            }

            return false;
        }

        private bool TryMatchWithBase((int x, int y, int z) placedPos, int baseX, int baseY, int baseZ, int rotation, ushort[,,] portalPattern)
        {
            int depth = portalPattern.GetLength(0);
            int height = portalPattern.GetLength(1);
            int width = portalPattern.GetLength(2);

            // 回転後の基準セル座標を計算しておく（ここが重要）
            int rBaseX, rBaseZ;
            RotateXZ(baseX, baseZ, rotation, width, depth, out rBaseX, out rBaseZ);

            var matched = new List<PortalInfo>();

            for (int dz = 0; dz < depth; dz++)
            {
                for (int dy = 0; dy < height; dy++)
                {
                    for (int dx = 0; dx < width; dx++)
                    {
                        // 回転後のパターン座標
                        int rx, rz;
                        RotateXZ(dx, dz, rotation, width, depth, out rx, out rz);

                        // world座標（回転後の基準セルを引く）
                        int cx = placedPos.x + (rx - rBaseX);
                        int cy = placedPos.y + (dy - baseY);
                        int cz = placedPos.z + (rz - rBaseZ);

                        ushort need = portalPattern[dz, dy, dx];
                        // 必要なら "don't care" 値をスキップする処理をここに入れる
                        ushort block = StClass.WRLD.GetWorldBlockId((cx, cy, cz));

                        if (block != need)
                            return false; // ローカル matched は破棄されるので安全

                        matched.Add(new PortalInfo { Pos = (cx, cy, cz), BlockId = block });
                    }
                }
            }

            // 成功時のみ ConversionBlock に追加
            foreach (var p in matched) ConversionBlock.Enqueue(p);

            return true;
        }

        private void RotateXZ(int x, int z, int rotation, int width, int depth, out int rx, out int rz)
        {
            switch (rotation)
            {
                case 0: rx = x; rz = z; break;                             // 0°
                case 1: rx = z; rz = width - 1 - x; break;               // 90°
                case 2: rx = width - 1 - x; rz = depth - 1 - z; break;   // 180°
                case 3: rx = depth - 1 - z; rz = x; break;               // 270°
                default: rx = x; rz = z; break;
            }
        }
    }
}
