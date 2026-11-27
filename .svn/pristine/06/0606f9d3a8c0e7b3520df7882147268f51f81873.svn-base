using CmnDxlib;
using GameLabo;
using ModelLib;
using System;
using System.Diagnostics;
using System.Linq;
using static DxLib.NET.DX;

namespace Stage000
{
    public class StageController : BaseController
    {
        public StageController() 
        {
            //StClass.ShaderDistortion.FadeIn();
        }

        public override void Dispose()
        {
            base.Dispose();
        }

        public override void Update()
        {
            base.Update();

            //{
            //    StClass.CMM.GetAllUserData();
            //    StClass.loopTime = Math.Min(StClass.loopTime, 1.0f);   // １秒以上かかった場合
            //}

            PlayerController();

            foreach (int i in StClass.DAT.modelInfo.Keys.ToList())
            {
                if (StClass.DAT.modelInfo.ContainsKey(i) && (StClass.DAT.modelInfo[i] != null))
                {
                    ModelInfo minfo = StClass.DAT.modelInfo[i];

                    StClass.DAT.model.PlayAnimeModel(ref minfo, StClass.loopTime, true);

                    StClass.DAT.model.SetRotationXYZDegree(minfo);
                    StClass.DAT.model.SetPosition(minfo);

                    StClass.DAT.modelInfo[i] = minfo;
                }
            }

            StClass.WRLD.ProcessBlockPlacements(1);
            StClass.WRLD.UpdateChunks(StClass.DAT.modelInfo[StClass.UserID].Position);

            // エイム
            if (StClass.DAT.modelInfo[StClass.UserID].Mode == 0)
            {
                StClass.WRLD.UpdateAim(StClass.DAT.modelInfo[StClass.UserID].Position, StClass.DAT.modelInfo[StClass.UserID].Height, 16.0f);
            }

            {
                StClass.NPC.Logic();
            }

            //if (StClass.ShaderDistortion.Update(StClass.loopTime / 10f))
            //{
            //    //if (StClass.StageID != StClass.NextStageID)
            //    //{
            //    //    StClass.isStayStage = false;
            //    //}
            //}
        }
    }
}
