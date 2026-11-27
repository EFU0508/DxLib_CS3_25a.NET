using CmnDxlib;
using GameLabo;
using System;
using System.Collections.Generic;

using DxLib.NET;
using static DxLib.NET.DX;

namespace GameLabo
{
    public static class StClass
    {
        public static bool isProjection;  // true:遠射影 false:正射影
        public static string Title;

        public static int WINDOW_WIDTH;
        public static int WINDOW_HEIGHT;
        public static int GAME_WIDTH;
        public static int GAME_HEIGHT;

        public static float CameraAngleHorizon;
        public static float CameraAngleVertical;
        public static VECTOR CameraDistance;
        public static int CameraDistanceNo;
        public static readonly VECTOR[] CameraDistances = new VECTOR[]
        {
            VGet(0, 0, -10f),
            VGet(0, 0, -20f),
            VGet(0, 0, -0.1f),
        };
        public static VECTOR OrthoViewArea;
        public static VECTOR CameraOrthoArea;
        public static float OrthoArea;

        public static bool WindowMode = false;
        public static bool WindowModeWait = false;

        public static readonly object USER_DATA_LOCK = new object();
        public static System.Text.Encoding UTF8 = System.Text.Encoding.UTF8;        // UTF-8

        public static TimeSpan virtualTime;

        public static bool isRunning = true;
        public static bool isFirstTime = true;

        public static int startCount;
        public static float loopTime = 0.0f;
        public static float lastTime = 0.0f;
        public static long start_UtcNow_Ticks;

        public static Input INP;
        public static GameData DAT;

        public static BaseController CTRL;
        public static BaseView VIEW;
        public static BaseEvents EVNT;
        public static World WRLD;

        public static int UserID;

        public static bool isStayStage = true;
        public static int SceneID = 0;
        public static int StageID = 0;
        public static int EventID = 0;
        public static int EventSubID = 0;
        public static int NextSceneID = 0;
        public static int NextStageID = 0;
        public static int NextEventID = 0;
        public static int NextEventSubID = 0;

        public static NpcManager NPC;

        public static Distortion ShaderDistortion;

        // 
        public static bool Ending = false;
    }
}
