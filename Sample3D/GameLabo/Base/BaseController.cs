using GameLabo;
using System;
//using System.Windows.Forms;
using static DxLib.NET.DX;

namespace GameLabo
{
    public partial class BaseController : IDisposable
    {
        public const float run_speed = 9f;
        public const float gravity = 9.8f; // 地球の重力加速度（m/s²）
        public const float jumpPower = 5.0f; // ジャンプ初速度（適宜調整）

        private int FPS;
        private int FrameCount;
        private long BaseTime;

        public BaseController()
        {
            // FPSカウントの準備
            BaseTime = GetNowHiPerformanceCount();
            FPS = 0;
            FrameCount = 0;
        }

        public virtual void Dispose()
        {

        }

        public virtual void Update()
        {
            if (ProcessMessage() != 0)
            {
                StClass.isRunning = false;
            }

            float nowtime = StClassLib.GetBaseCount() / 1000.0f;
            StClass.loopTime = nowtime - StClass.lastTime;
            StClass.lastTime = nowtime;

            DateTime now = DateTime.Now;
            // 現在時刻の秒数を取得（1日を通しての経過秒）
            double realSecondsToday = now.TimeOfDay.TotalSeconds;
            // スケーリング：リアル1秒 → 仮想720秒（12分）
            double virtualSecondsToday = (realSecondsToday * 720) % 86400; // 86400 = 24h in seconds
            //// マインクラフトと同じ：リアル1秒 → 仮想72秒
            //double virtualSecondsToday = (realSecondsToday * 72) % 86400;            // 仮想時間として変換
            StClass.virtualTime = TimeSpan.FromSeconds(virtualSecondsToday);

            StClass.INP.Update();

            if (CheckHitKey(KEY_INPUT_ESCAPE) == TRUE)
            {
                //DialogResult dr = MessageBox.Show("ゲームを終了しますか？", "Pakulia", MessageBoxButtons.OKCancel);
                //if (dr == DialogResult.OK)
                //{
                StClass.isRunning = false;
                //}
            }

            // 画面最大化
            if (CheckHitKey(KEY_INPUT_F1) == TRUE)
            {
                if (!StClass.WindowModeWait)
                {
                    if (StClass.WindowMode)
                    {
                        ChangeWindowMode(TRUE);
                        SetMouseDispFlag(TRUE);                  /*マウス表示*/
                    }
                    else
                    {
                        ChangeWindowMode(FALSE);
                        SetMouseDispFlag(FALSE);                  /*マウス表示*/
                    }
                    StClass.WindowMode = !StClass.WindowMode;
                    StClass.WindowModeWait = true;
                }
            }
            else
            {
                StClass.WindowModeWait = false;
            }

            // １秒経過していたら、１秒間の内にカウントしたフレーム数をＦＰＳとしてセットする
            SetMainWindowText(string.Format("{0} {1}FPS", StClass.Title, FPS));
            FrameCount++;
            long time = GetNowHiPerformanceCount();
            if (time - BaseTime > 1000000)
            {
                FPS = FrameCount;
                FrameCount = 0;
                BaseTime = time;
            }
        }
    }
}
