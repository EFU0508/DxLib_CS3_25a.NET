using CmnDxlib;
using GameLabo;
using ModelLib;
using System;
using System.Diagnostics;
using System.Linq;
using static DxLib.NET.DX;

namespace Stage002
{
    public class StageController : BaseController
    {
        public StageController()
        {

        }

        public override void Dispose()
        {
            base.Dispose();
        }

        public override void Update()
        {
            // 画面をクリア
            ClearDrawScreen();

            base.Update();

            {
                StClass.NPC.Logic();
            }
        }
    }
}
