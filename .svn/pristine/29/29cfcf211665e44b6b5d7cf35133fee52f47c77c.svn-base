using CmnDxlib;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using System.IO;
using System.Linq;
using System.Threading;
//using System.Windows.Forms;
using static CmnDxlib.Calc;

using DxLib.NET;
using static DxLib.NET.DX;

namespace GameLabo
{
    public class World : IDisposable
    {
        // 描画距離（チャンク数）
#if DEBUG
        public static readonly int atlasViewNumMax = 5;    // 3以上(奇数？)
#else
        public static readonly int atlasViewNumMax = 33;  // 最大値125かな
#endif
        public float atlasViewNum;

        public Chunks chunks;
        public string chunkFile;

        // ブロック設置用のデータ構造
        public struct BlockPlacement
        {
            public (int x, int y, int z) Position;
            public ushort BlockId;

            public BlockPlacement((int, int, int) pos, ushort id)
            {
                Position = pos;
                BlockId = id;
            }
        }
        // ブロック設置キュー
        private Queue<BlockPlacement> blockPlacementQueue = new Queue<BlockPlacement>();
        // ブロック設置要求を追加
        public void EnqueueBlockPlacement((int, int, int) pos, ushort blockId)
        {
            blockPlacementQueue.Enqueue(new BlockPlacement(pos, blockId));
        }

        // 毎フレーム一定数だけ処理
        public void ProcessBlockPlacements(int maxPerFrame = 10)
        {
            int count = 0;

            while (blockPlacementQueue.Count > 0 && count < maxPerFrame)
            {
                BlockPlacement bp = blockPlacementQueue.Dequeue();

                // 実際の設置処理 (チャンクに反映する関数)
                SetBlockInternal(bp.Position, bp.BlockId);

                count++;
            }
        }

        // 必要チャンクリスト
        public HashSet<(int, int, int)> neededChunks = new HashSet<(int, int, int)>();
        // チャンク生成待ちキュー
        public Queue<(int, int, int)> pendingChunks = new Queue<(int, int, int)>();

        public World()
        {
            chunks = new Chunks();

            chunkFile = FileFunc.GetAppDataLocalFolder();
            chunkFile = System.IO.Path.Combine(chunkFile, $"chunks_dat_{StClass.StageID}");
            if (!Directory.Exists(chunkFile))
            {
                Directory.CreateDirectory(chunkFile);
            }
            chunkFile = System.IO.Path.Combine(chunkFile, "r_{0}_{1}\\chunk_{2}_{3}.dat");
        }

        public void Dispose()
        {
            pendingChunks.Clear();
            neededChunks.Clear();

            chunks?.Dispose();
            chunks = null;
        }

        public ushort[,,] GetAtlas(int stageid, (int, int, int) pos)
        {
            int offsetX = pos.Item1;
            int offsetY = pos.Item2;
            int offsetZ = pos.Item3;
            string fileName = string.Format(chunkFile, FloorDiv(offsetX, 32), FloorDiv(offsetZ, 32), offsetX, offsetZ);

            ushort[,,] chunkData;
            if (File.Exists(fileName))
            {
                chunkData = FileFunc.LoadFastUshort(fileName);
            }
            else
            {
                // フォルダ部分を取得
                string dir = Path.GetDirectoryName(fileName);
                // フォルダが無ければ作成
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                ushort defaultBlockId = Chunks.Block_GoodSoil; // 土
                if (stageid == 1)
                {
                    defaultBlockId = Chunks.Block_BadSoil; // 泥？
                }

                chunkData = new ushort[Chunks.blockX, Chunks.blockY, Chunks.blockZ];
                for (int z = 0; z < Chunks.blockZ; z++)
                {
                    for (int y = 0; y < Chunks.blockY; y++)
                    {
                        for (int x = 0; x < Chunks.blockX; x++)
                        {
                            ushort u;
                            if (y < 128)
                            {
                                u = defaultBlockId;
                            }
                            else
                            {
                                u = Chunks.Block_Air;
                            }
                            chunkData[x, y, z] = u;
                        }
                    }
                }
            }

            return chunkData;
        }

        public void MakeAtlas((int, int, int) pos)
        {
            //if (StClass.OnOffLine)
            //{
            //    StClass.MCLI.GetChunkData(StClass.StageID, pos);

            //    DateTime start = DateTime.Now;
            //    while ((DateTime.Now - start).TotalSeconds < 10)
            //    {
            //        if (StClass.WRLD.chunks.dicChunks.ContainsKey(pos))
            //        {
            //            break;
            //        }
            //        Thread.Sleep(1); // CPU食いすぎ防止
            //    }
            //}
            //else
            {
                Chunks.Chunk chunk;

                if (StClass.WRLD.chunks.dicChunks.ContainsKey(pos))
                {
                    chunk = StClass.WRLD.chunks.dicChunks[pos];
                }
                else
                {
                    chunk = new Chunks.Chunk();
                }

                // オフラインモードではローカルから取得する
                chunk.blockIds = GetAtlas(StClass.StageID, pos);
                StClass.WRLD.chunks.dicChunks[pos] = chunk;
            }
        }

        public ushort GetWorldBlockId(VECTOR pos)
        {
            return GetWorldBlockId(((int)Math.Floor(pos.x), (int)Math.Floor(pos.y), (int)Math.Floor(pos.z)));
        }

        public ushort GetWorldBlockId((int, int, int) pos)
        {
            int chunkX = FloorDiv(pos.Item1, Chunks.blockX);
            int chunkY = FloorDiv(pos.Item2, Chunks.blockY);
            int chunkZ = FloorDiv(pos.Item3, Chunks.blockZ);
            (int, int, int) chunkPos = (chunkX, chunkY, chunkZ);

            if (!StClass.WRLD.chunks.dicChunks.ContainsKey(chunkPos)) return ushort.MaxValue;

            Chunks.Chunk chunk = StClass.WRLD.chunks.dicChunks[chunkPos];
            int localX = Mod(pos.Item1, Chunks.blockX);
            int localY = Mod(pos.Item2, Chunks.blockY);
            int localZ = Mod(pos.Item3, Chunks.blockZ);
            return chunk.blockIds[localX, localY, localZ];
        }

        public void UpdateChunks(VECTOR playerPos)
        {
            int chunkX = FloorDiv((int)playerPos.x, Chunks.blockX);
            int chunkY = FloorDiv((int)playerPos.y, Chunks.blockY);
            int chunkZ = FloorDiv((int)playerPos.z, Chunks.blockZ);
            (int, int, int) center = (chunkX, chunkY, chunkZ);

            // 必要範囲を計算（毎フレーム）
            int half = (int)StClass.WRLD.atlasViewNum / 2;
            HashSet<(int, int, int)> newNeeded = new HashSet<(int, int, int)>();
            for (int dx = -half; dx <= half; dx++)
                for (int dz = -half; dz <= half; dz++)
                {
                    newNeeded.Add((center.Item1 + dx, center.Item2, center.Item3 + dz));
                }

            // 新しく必要になったチャンクをキューに追加
            foreach (var pos in newNeeded)
            {
                if (!StClass.WRLD.chunks.dicChunks.ContainsKey(pos) && !pendingChunks.Contains(pos))
                {
                    pendingChunks.Enqueue(pos);
                }
            }

            // もう不要になったチャンクを削除
            var toRemove = StClass.WRLD.chunks.dicChunks.Keys
                             .Where(p => !newNeeded.Contains(p))
                             .ToList();
            foreach (var pos in toRemove)
            {
                var chunk = StClass.WRLD.chunks.dicChunks[pos];
                if (chunk.vertexBufferHandle != 0)
                    DeleteVertexBuffer(chunk.vertexBufferHandle);
                StClass.WRLD.chunks.dicChunks.Remove(pos);
            }

            // 「今必要な集合」で更新
            neededChunks = newNeeded;

            // 1フレームに最大 N 個だけ生成
            int maxPerFrame = 1;
            for (int i = 0; i < maxPerFrame && pendingChunks.Count > 0; i++)
            {
                var pos = pendingChunks.Dequeue();

                // 直前に不要と判定されたものはスキップ
                if (!neededChunks.Contains(pos)) continue;

                MakeAtlas(pos);
                StClass.WRLD.chunks.CreateVertex(pos);
            }
        }
        public void DrawAroundPlayer(VECTOR playerPos)
        {
            int chunkX = FloorDiv((int)playerPos.x, Chunks.blockX);
            int chunkY = FloorDiv((int)playerPos.y, Chunks.blockY);
            int chunkZ = FloorDiv((int)playerPos.z, Chunks.blockZ);

            int half = (int)StClass.WRLD.atlasViewNum / 2;  // 中心からの半径

            for (int dx = -half; dx <= half; dx++)
            {
                for (int dz = -half; dz <= half; dz++)
                {
                    (int, int, int) pos = (chunkX + dx, chunkY, chunkZ + dz);
                    if (StClass.WRLD.chunks.dicChunks.ContainsKey(pos))
                    {
                        DrawPolygon3D_UseVertexBuffer(StClass.WRLD.chunks.dicChunks[pos].vertexBufferHandle,
                                                      StClass.DAT.blockTextures, TRUE);
                    }
                }
            }
        }

        private void DrawSelectedBlock()
        {
            (int, int, int) blockPos;
            if (StClass.DAT.selectBlockID == 0)
            {
                blockPos = aimTarget.Value;
            }
            else
            {
                blockPos = aimPrev.Value;
            }

            int bx = blockPos.Item1;
            int by = blockPos.Item2;
            int bz = blockPos.Item3;

            VECTOR[] v = new VECTOR[8];
            v[0] = VGet(bx, by, bz);
            v[1] = VGet(bx + 1, by, bz);
            v[2] = VGet(bx, by + 1, bz);
            v[3] = VGet(bx + 1, by + 1, bz);
            v[4] = VGet(bx, by, bz + 1);
            v[5] = VGet(bx + 1, by, bz + 1);
            v[6] = VGet(bx, by + 1, bz + 1);
            v[7] = VGet(bx + 1, by + 1, bz + 1);

            uint col = GetColor(255, 255, 255); // 白いライン

            // 下の面
            DrawLine3D(v[0], v[1], col);
            DrawLine3D(v[1], v[5], col);
            DrawLine3D(v[5], v[4], col);
            DrawLine3D(v[4], v[0], col);

            // 上の面
            DrawLine3D(v[2], v[3], col);
            DrawLine3D(v[3], v[7], col);
            DrawLine3D(v[7], v[6], col);
            DrawLine3D(v[6], v[2], col);

            // 側面の縦
            DrawLine3D(v[0], v[2], col);
            DrawLine3D(v[1], v[3], col);
            DrawLine3D(v[5], v[7], col);
            DrawLine3D(v[4], v[6], col);
        }

        private (int, int, int)? aimTarget;
        private (int, int, int)? aimPrev;
        private VECTOR screenPos;

        private void GetTargetBlock(VECTOR playerPos, VECTOR dir, float maxDistance = 5.0f)
        {
            VECTOR pos = playerPos;
            int prevBx = (int)Math.Floor(pos.x);
            int prevBy = (int)Math.Floor(pos.y);
            int prevBz = (int)Math.Floor(pos.z);

            for (float t = 0; t < maxDistance; t += 0.1f)
            {
                pos.x += dir.x * 0.1f;
                pos.y += dir.y * 0.1f;
                pos.z += dir.z * 0.1f;

                int bx = (int)Math.Floor(pos.x);
                int by = (int)Math.Floor(pos.y);
                int bz = (int)Math.Floor(pos.z);

                ushort blockId = GetWorldBlockId((bx, by, bz));
                if (blockId != ushort.MaxValue) // 空気以外にヒット
                {
                    // 法線ベクトルを決定（どの面から入ったか）
                    int dx = bx - prevBx;
                    int dy = by - prevBy;
                    int dz = bz - prevBz;

                    aimTarget = (bx, by, bz);
                    aimPrev = (prevBx, prevBy, prevBz);
                    return;
                }

                prevBx = bx;
                prevBy = by;
                prevBz = bz;
            }

            screenPos = ConvWorldPosToScreenPos(pos);

            aimTarget = null;
            aimPrev = null;
            return;
        }

        private void CrosshairView()
        {
            int centerX = (int)screenPos.x;
            int centerY = (int)screenPos.y;

            int size = 10;
            uint col = GetColor(255, 255, 255);
            DrawLine(centerX - size, centerY, centerX + size, centerY, col);
            DrawLine(centerX, centerY - size, centerX, centerY + size, col);
        }

        public void UpdateAim(VECTOR position, float height, float distance)
        {
            VECTOR rayStart = StClass.DAT.modelInfo[StClass.UserID].Position;
            rayStart.y += StClass.DAT.modelInfo[StClass.UserID].Height;  // 身長に合わせて調整
            VECTOR dir = GetCameraFrontVector();
            GetTargetBlock(rayStart, dir, distance);
        }

        public void DrawAim()
        {
            if (aimTarget.HasValue)
            {
                StClass.WRLD.DrawSelectedBlock();
            }
            else
            {
                CrosshairView();
            }
        }

        public void SetBlockInternal((int, int, int) pos, ushort blockId)
        {
            int chunkX = FloorDiv(pos.Item1, Chunks.blockX);
            int chunkY = FloorDiv(pos.Item2, Chunks.blockY);
            int chunkZ = FloorDiv(pos.Item3, Chunks.blockZ);
            (int, int, int) chunkPos = (chunkX, chunkY, chunkZ);

            if (!StClass.WRLD.chunks.dicChunks.ContainsKey(chunkPos))
                return;

            Chunks.Chunk chunk = StClass.WRLD.chunks.dicChunks[chunkPos];

            int localX = Mod(pos.Item1, Chunks.blockX);
            int localY = Mod(pos.Item2, Chunks.blockY);
            int localZ = Mod(pos.Item3, Chunks.blockZ);

            chunk.blockIds[localX, localY, localZ] = blockId;
            StClass.WRLD.chunks.dicChunks[chunkPos] = chunk;

            // 再描画対象リスト
            List<(int, int, int)> needUpdate = new List<(int, int, int)>();
            needUpdate.Add(chunkPos);

            // 端っこの場合は隣チャンクも追加
            if (localX == 0) needUpdate.Add((chunkX - 1, chunkY, chunkZ));
            if (localX == Chunks.blockX - 1) needUpdate.Add((chunkX + 1, chunkY, chunkZ));
            if (localY == 0) needUpdate.Add((chunkX, chunkY - 1, chunkZ));
            if (localY == Chunks.blockY - 1) needUpdate.Add((chunkX, chunkY + 1, chunkZ));
            if (localZ == 0) needUpdate.Add((chunkX, chunkY, chunkZ - 1));
            if (localZ == Chunks.blockZ - 1) needUpdate.Add((chunkX, chunkY, chunkZ + 1));

            foreach (var cpos in needUpdate)
            {
                if (StClass.WRLD.chunks.dicChunks.ContainsKey(cpos))
                {
                    StClass.WRLD.chunks.CreateVertex(cpos);
                }
            }

            // 保存
            //if ((!StClass.OnOffLine) || (StClass.OnOffLine && StClass.isServer))
            {
                string fileName = string.Format(chunkFile, FloorDiv(chunkX, 32), FloorDiv(chunkZ, 32), chunkX, chunkZ);
                string dir = Path.GetDirectoryName(fileName);
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                FileFunc.SaveFastUshort(fileName, chunk.blockIds);
            }
        }

        public (int, int, int)? RemoveBlock()
        {
            if (!aimTarget.HasValue)
            {
                return null;
            }

            //if (StClass.OnOffLine)
            //{
            //    StClass.MCLI.SendPlaceBlock(StClass.StageID, aimTarget.Value, Chunks.Block_Air);
            //}
            //else
            {
                StClass.DAT.physics.CheckPortalBlockOff(aimTarget.Value);
                EnqueueBlockPlacement(aimTarget.Value, Chunks.Block_Air); // 空気ブロック
            }
            return aimTarget.Value;
        }

        public (int, int, int)? PlaceBlock(ushort blockId, VECTOR pos)
        {
            if (!aimPrev.HasValue)
            {
                return null;
            }

            int bx = (int)Math.Floor(pos.x);
            int by = (int)Math.Floor(pos.y);
            int bz = (int)Math.Floor(pos.z);
            if (aimPrev.Value == (bx, by, bz))
            {
                return null; // 同じ位置には置けない
            }
            if (aimPrev.Value == (bx, by + 1, bz))
            {
                return null; // 同じ位置には置けない
            }

            if (GetWorldBlockId(aimPrev.Value) == Chunks.Block_Air)
            {
                //if (StClass.OnOffLine)
                //{
                //    StClass.MCLI.SendPlaceBlock(StClass.StageID, aimPrev.Value, blockId);
                //}
                //else
                {
                    // ブロックをセット
                    SetBlockInternal(aimPrev.Value, blockId);
                    StClass.DAT.physics.CheckPortalBlockOn(aimPrev.Value);
                }
            }

            return aimPrev.Value;
        }

        public void InitWorld()
        {
            // インデックスバッファの作成
            StClass.WRLD.chunks.CreateIndex();

            (int, int, int) pos = (
                (int)(StClass.DAT.modelInfo[StClass.UserID].Position.x / Chunks.blockX),
                0,
                (int)(StClass.DAT.modelInfo[StClass.UserID].Position.z / Chunks.blockZ)
                );

            StClass.WRLD.atlasViewNum = 3;
            int atlasViewNum = (int)StClass.WRLD.atlasViewNum;
            for (int z = 0; z < atlasViewNum; z++)
            {
                int zz = z + pos.Item3;
                for (int x = 0; x < StClass.WRLD.atlasViewNum; x++)
                {
                    int xx = x + pos.Item1;
                    StClass.WRLD.MakeAtlas((xx - (atlasViewNum / 2), 0, zz - (atlasViewNum / 2)));
                }
            }
            for (int z = 0; z < StClass.WRLD.atlasViewNum; z++)
            {
                int zz = z + pos.Item3;
                for (int x = 0; x < StClass.WRLD.atlasViewNum; x++)
                {
                    int xx = x + pos.Item1;
                    StClass.WRLD.chunks.CreateVertex((xx - (atlasViewNum / 2), 0, zz - (atlasViewNum / 2)));
                }
            }
        }
    }
}
