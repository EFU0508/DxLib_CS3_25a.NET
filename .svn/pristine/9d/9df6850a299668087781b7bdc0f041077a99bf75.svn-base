using CmnDxlib;
using ModelLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DxLib.NET.DX;

namespace GameLabo
{
    public partial class BaseController : IDisposable
    {
        public void FieldOperation()
        {
            ModelInfo m = StClass.DAT.modelInfo[StClass.UserID];

            // ブロック選択
            if (StClass.INP.IsKeyPressed(KEY_INPUT_Q))
            {
                StClass.DAT.selectBlockID++;
                if (StClass.DAT.selectBlockID > 10) StClass.DAT.selectBlockID = 0;
            }

            // ブロック設置・削除
            if ((m.ButtonX == TRUE) && (CheckSoundMem(StClass.DAT.mp3_Scrape) == FALSE) && (CheckSoundMem(StClass.DAT.mp3_Build) == FALSE))
            {
                if (StClass.DAT.selectBlockID == 0)
                {
                    (int, int, int)? pos = StClass.WRLD.RemoveBlock();
                    if (pos.HasValue)
                    {
                        StopSoundMem(StClass.DAT.mp3_Scrape);
                        PlaySoundMem(StClass.DAT.mp3_Scrape, DX_PLAYTYPE_BACK);
                    }
                }
                else
                {
                    (int, int, int)? pos = StClass.WRLD.PlaceBlock(StClass.DAT.selectBlockID, m.Position);
                    if (pos.HasValue)
                    {
                        StopSoundMem(StClass.DAT.mp3_Build);
                        PlaySoundMem(StClass.DAT.mp3_Build, DX_PLAYTYPE_BACK);
                    }
                }
            }

            StClass.DAT.modelInfo[StClass.UserID] = m;
        }
    }
}
