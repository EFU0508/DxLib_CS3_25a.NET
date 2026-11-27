using GameLabo;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Policy;
using static CmnDxlib.Func;
using System.Threading;
using static DxLib.NET.DX;

namespace Stage002
{
    public class StageManager : BaseManager
    {
        public StageManager()
        {
            //{
            //    StClass.CMM.Login();
            //    Thread.Sleep(33);   // 目標フレーム時間（33ms ≒ 30FPS）
            //}

            StClass.CTRL = new StageController();
            StClass.VIEW = new StageView();
            StClass.EVNT = new StageEvents();
            StClass.WRLD = new World();

        }

        public override void Dispose()
        {
            base.Dispose();

            StClass.WRLD?.Dispose();
            StClass.WRLD = null;
            StClass.EVNT?.Dispose();
            StClass.EVNT = null;
            StClass.VIEW?.Dispose();
            StClass.VIEW = null;
            StClass.CTRL?.Dispose();
            StClass.CTRL = null;
        }

        public override void Run()
        {
            base.Run();

            StopSoundMem(StClass.DAT.mp3_Field[StClass.DAT.mp3_Field_Number]);
            PlaySoundMem(StClass.DAT.mp3_Ending, DX_PLAYTYPE_BACK);

            StClass.NPC.Init();

            // 目標フレーム時間（33ms ≒ 30FPS）
            const int targetFrameMs = 33;

            while (StClass.isRunning && StClass.isStayStage)
            {
                Stopwatch sw = Stopwatch.StartNew();

                double realSecondsToday = new DateTime(1900, 1, 1, 0, 0, 0).TimeOfDay.TotalSeconds;
                double virtualSecondsToday = (realSecondsToday * 72) % 86400;            // 仮想時間として変換

                UpdateBackgroundColor(TimeSpan.FromSeconds(virtualSecondsToday));

                StClass.CTRL.Update();
                StClass.EVNT.Update();

                StClass.VIEW.Draw();
                StClass.EVNT.Show();

                // 裏画面の内容を表画面に反映
                ScreenFlip();

                // 経過時間を取得
                sw.Stop();
                int elapsed = (int)sw.ElapsedMilliseconds;

                // 残り時間だけスリープ
                int sleepTime = targetFrameMs - elapsed;
                if (sleepTime > 0)
                {
                    Thread.Sleep(sleepTime);
                }

                if (CheckSoundMem(StClass.DAT.mp3_Ending) == FALSE)
                {
                    StClass.isStayStage = false;
                    StClass.NextStageID = 1;
                }
            }

            StClass.NPC.Term();
            StClass.Ending = true;
        }
    }
}
