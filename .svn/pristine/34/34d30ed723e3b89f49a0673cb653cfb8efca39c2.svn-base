using GameLabo;
using System;
using System.Collections.Generic;
using static DxLib.NET.DX;

namespace Scenario
{
    public class Scene : IDisposable
    {
        private Dictionary<int, Func<BaseManager>> DicStage;

        public Scene() 
        {
            //使用する時にnewする書き方
            DicStage = new Dictionary<int, Func<BaseManager>>
            {
                {0, () => new Stage000.StageManager() },
                {1, () => new Stage001.StageManager() },
                {2, () => new Stage002.StageManager() },
            };
        }

        public void Dispose() 
        {
        
        }

        public void Run()
        {
            using (LoadData data = new LoadData())
            {
                while (StClass.isRunning)
                {
                    ProcessMessage();

                    data.Update();
                    data.Draw();

                    // 裏画面の内容を表画面に反映
                    ScreenFlip();

                    if (data.isLoadData)
                    {
                        break;
                    }
                }
            }

            if (!StClass.isRunning)
            {
                return;
            }

            StClass.SceneID = 0;
            StClass.StageID = 0;
            StClass.EventID = 0;
            StClass.EventSubID = 0;
            StClass.NextSceneID = 0;
            StClass.NextStageID = 0;
            StClass.NextEventID = 0;
            StClass.NextEventSubID = 0;

            while (StClass.isRunning)
            {
                StClass.isStayStage = true;

                StClass.SceneID = StClass.NextSceneID;
                StClass.StageID = StClass.NextStageID;
                StClass.EventID = StClass.NextEventID;
                StClass.EventSubID = StClass.NextEventSubID;

                using (BaseManager stageBase = DicStage[StClass.StageID]())
                {
                    stageBase.Run();
                }
            }
        }
    }
}
