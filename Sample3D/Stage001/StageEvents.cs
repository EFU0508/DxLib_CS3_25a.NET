using GameLabo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static DxLib.NET.DX;


namespace Stage001
{
    public class StageEvents : BaseEvents
    {
        public static readonly int EVENT_000 = 0;     // None
        public static readonly int EVENT_001 = 1;     // ネザーゲート

        public static readonly int[,] EventIds =
        {
            { Chunks.Block_Obs, EVENT_001 },
        };

        public StageEvents()
        {
            for (int i = 0; i < EventIds.GetLength(0); i++)
            {
                EVENTS_IDS[(ushort)EventIds[i, 0]] = EventIds[i, 1];
            }
        }

        public override void Dispose()
        {
            base.Dispose();

        }

        public override void Update()
        {
            base.Update();

            (int, int, int) pos = (
                (int)Math.Floor(StClass.DAT.modelInfo[StClass.UserID].Position.x),
                (int)Math.Floor(StClass.DAT.modelInfo[StClass.UserID].Position.y),
                (int)Math.Floor(StClass.DAT.modelInfo[StClass.UserID].Position.z)
                );

            ushort blockId = StClass.WRLD.GetWorldBlockId(pos);

            if (EVENTS_IDS.ContainsKey(blockId))
            {
                StClass.NextStageID = 0;
                StClass.ShaderDistortion.FadeOut();
            }
            StClass.ShaderDistortion.Update(StClass.loopTime);
            if ((StClass.NextStageID != StClass.StageID) && !StClass.ShaderDistortion.IsTargetDist)
            {
                StClass.isStayStage = false;
            }
        }

        public override void Show()
        {
            base.Show();

        }
    }
}
