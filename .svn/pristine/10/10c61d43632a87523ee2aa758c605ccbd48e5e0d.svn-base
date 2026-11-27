using GameLabo;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using static DxLib.NET.DX;
using static GameLabo.GameData;

namespace GameLabo
{
    public static class StClassLib
    {
        public static int GetBaseCount()
        {
            return GetNowCount() - StClass.startCount;
        }

        public static long DateTime_UtcNow_Ticks()
        {
            return DateTime.UtcNow.Ticks - StClass.start_UtcNow_Ticks;
        }
    }
}
