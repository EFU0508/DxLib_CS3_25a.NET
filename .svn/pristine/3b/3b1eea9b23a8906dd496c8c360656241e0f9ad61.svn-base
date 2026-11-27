using GameLabo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static DxLib.NET.DX;

namespace Stage002
{
    public class StageEvents : BaseEvents
    {
        public static readonly int EVENT_000 = 0;     // None

        public static readonly int[,] EventIds =
        {
        };

        int evt_y = 0;
        int evt_c = 0;

        private readonly string[] EVENT_STR = {
            "C# + DXライブラリ",
            "ぷろぐらまー　Efu0508",
            "でざいなー　ニート",
            "素材　がんばった",
            "こんぐらいちょれーじゃん♪",
            };

        public StageEvents()
        {
            for (int i = 0; i < EventIds.GetLength(0); i++)
            {
                EVENTS_IDS[(ushort)EventIds[i, 0]] = EventIds[i, 1];
            }

            evt_c = 0;
            evt_y = StClass.GAME_HEIGHT / 2;
        }

        public override void Dispose()
        {
            base.Dispose();

        }

        public override void Update()
        {
            base.Update();

            if (evt_y < 0)
            {
                evt_c++;
                if (evt_c >= EVENT_STR.Length) evt_c = 0;
                evt_y = StClass.GAME_HEIGHT / 2;
            }
            else
            {
                evt_y--;
            }
        }

        public override void Show()
        {
            base.Show();

            SetFontSize(48);
            DrawString(350, evt_y, EVENT_STR[evt_c], GetColor(255, 255, 255));
        }
    }
}
