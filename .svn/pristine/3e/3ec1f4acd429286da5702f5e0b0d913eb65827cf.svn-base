using CmnDxlib;
using GameLabo;
using System;
using System.IO;
//using System.Windows.Forms;
using static DxLib.NET.DX;
using static System.Net.Mime.MediaTypeNames;

namespace Scenario
{
    public class GameStart : IDisposable
    {
        public GameStart()
        {
            StClass.isProjection = true;

            //StClass.WINDOW_WIDTH = Screen.PrimaryScreen.Bounds.Width;
            //StClass.WINDOW_HEIGHT = Screen.PrimaryScreen.Bounds.Height;
            StClass.WINDOW_WIDTH = 1280;
            StClass.WINDOW_HEIGHT = 720;
            // ゲーム画面
            {
                // プライマリースクリーンより一回り小さいウィンドウ
                int WidthRatio = StClass.WINDOW_WIDTH / 10;
                int HeightRatio = StClass.WINDOW_HEIGHT / 10;
                StClass.WINDOW_WIDTH = WidthRatio * 9;
                StClass.WINDOW_HEIGHT = HeightRatio * 9;
                // 16K（QUHD）8640ｐ　画素数132,710,400
                // 8K（UHDTV）4320p 画素数33,177,600
                // 4K（UHDTV）2160p 画素数8,294,400
                // 2K（FHD）1080p 画素数2,073,600
                // FWXGA（HD）　画素数1,049,088
                // 1K（HD）720p 画素数921,600
                //StClass.GAME_WIDTH = 1920;
                //StClass.GAME_HEIGHT = 1080;
                StClass.GAME_WIDTH = 1200;
                StClass.GAME_HEIGHT = 720;
            }
            // アプリケーション名
            //StClass.Title = Path.GetFileNameWithoutExtension(Application.ExecutablePath);
            StClass.Title = "Mine Pacraft";

#if DEBUG
            SetOutApplicationLogValidFlag(TRUE);               /*log*/
#else
            SetOutApplicationLogValidFlag(FALSE);               /*log*/
#endif
            SetUseDirect3DVersion(DX_DIRECT3D_11);              /*directX ver*/

            //SetWindowTextW(StClass.Title);              /*タイトル*/
            //SetWindowIconHandle(Properties.Resources.usochan_icon.Handle);
            SetWindowStyleMode(7);
            SetGraphMode(StClass.GAME_WIDTH, StClass.GAME_HEIGHT, 32);
            SetWindowSize(StClass.WINDOW_WIDTH, StClass.WINDOW_HEIGHT);
            ChangeWindowMode(TRUE);                     /*窓表示*/

            int ret = DxLib_Init();
            if (ret < 0)
            {
                //MessageBox.Show("DxLib_Init Error");
                //Application.Exit();
                Environment.Exit(0);
            }

            //SetLightEnable(FALSE);	// 標準ライトを無効にする
            SetUseLighting(TRUE);
            SetUseDirectInputFlag(TRUE);                        /*DirectInput使用*/
            SetDirectInputMouseMode(FALSE);                     /*DirectInputマウス使用*/
            SetWindowSizeChangeEnableFlag(TRUE, TRUE);         /*ウインドウサイズを手動変更、ウインドウサイズに合わせて拡大*/
            SetUsePixelLighting(TRUE);                          /*ピクセルライティングの使用*/
            SetFullSceneAntiAliasingMode(4, 2);                 /*アンチエイリアス*/
            SetEnableXAudioFlag(TRUE);                          /*XAudioを用いるか*/
            Set3DSoundOneMetre(1.0f);                           /*3Dオーディオの基準距離指定*/
            SetWaitVSyncFlag(FALSE);                             /*垂直同期*/
            SetAlwaysRunFlag(TRUE);                             /* 非アクティブでも動作*/
            SetUseDXArchiveFlag(TRUE);                          /* dxaファイルをフォルダとする */
            SetWindowUserCloseEnableFlag(TRUE);                /* ×で勝手Windowを閉じないようにする*/

            SetDrawScreen(DX_SCREEN_BACK);                      /* これは初期化の後！描画先を裏画面にセット */
            if (StClass.isProjection)
            {
                // モデルをZバッファ有効で描画
                SetUseZBufferFlag(TRUE);
                SetWriteZBufferFlag(TRUE);
                SetCameraNearFar(0.1f, 1000.0f);    // 正射影では使わない
                SetZBufferBitDepth(24);             // 正射影では使わない
            }

            // フルスクリーンウインドウの切り替えでリソースが消えるのを防ぐ。
            SetChangeScreenModeGraphicsSystemResetFlag(FALSE);

            if (StClass.isProjection)
            {
                // 遠射影
                StClass.CameraAngleHorizon = 0.0f;
                StClass.CameraAngleVertical = 0.0f;
                StClass.CameraDistanceNo = 0;
                StClass.CameraDistance = StClass.CameraDistances[StClass.CameraDistanceNo];
            }
            else
            {
                // 正射影
                StClass.OrthoViewArea = VGet(0, 100, 0);
                StClass.CameraOrthoArea = VGet(0, 0, StClass.GAME_HEIGHT);
                SetupCamera_Ortho(StClass.GAME_HEIGHT);
            }

            ChangeFont("SYSTEM");

            //if (StClass.OnOffLine && StClass.isServer)
            //{
            //    StClass.CMS = new CommSVR();
            //    StClass.MSVR = new MicraServer();
            //}
            StClass.INP = new Input(false);
            StClass.DAT = new GameData();
            //StClass.CMM = new CommDef(StClass.OnOffLine);
            //if (StClass.OnOffLine)
            //{
            //    StClass.MCLI = new MicraClient();
            //}
            StClass.NPC = new NpcManager(/*StClass.OnOffLine*/);
        }

        public void Dispose()
        {
            StClass.isRunning = false;

            StClass.NPC?.Dispose();
            StClass.NPC = null;
            //StClass.MCLI?.Dispose();
            //StClass.MCLI = null;
            //StClass.CMM?.Dispose();
            //StClass.CMM = null;
            StClass.DAT?.Dispose();
            StClass.DAT = null;
            StClass.INP?.Dispose();
            StClass.INP = null;
            //StClass.MSVR?.Dispose();
            //StClass.MSVR = null;
            //StClass.CMS?.Dispose();
            //StClass.CMS = null;
        }

        public void Run()
        {
            //if (StClass.OnOffLine)
            //{
            //    if (StClass.isServer)
            //    {
            //        if (!StClass.CMS.StartServer(StClass.GamePort, 30))
            //        {
            //            MessageBox.Show("Server起動エラー");
            //            return;
            //        }
            //        if (!StClass.MSVR.StartServer(StClass.ManagePort, 30))
            //        {
            //            MessageBox.Show("MicraServer起動エラー");
            //            return;
            //        }
            //    }

            //    if (!StClass.CMM.Connect())
            //    {
            //        MessageBox.Show("Client起動エラー");
            //        return;
            //    }

            //    if (!StClass.MCLI.Connect())
            //    {
            //        MessageBox.Show("MicraClient起動エラー");
            //        return;
            //    }
            //}

            using (Scene scene = new Scene())
            {
                scene.Run();
            }
        }
    }
}
