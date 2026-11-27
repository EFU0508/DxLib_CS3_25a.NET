using System;

using DxLib.NET;
using static DxLib.NET.DX;

namespace GameLabo
{
    public partial class BaseView : IDisposable
    {
        const int HOTBAR_SIZE = 11;

        public void DrawHandBlock(VECTOR handPos)
        {
            if (StClass.DAT.selectBlockID <= 0) return;

            DrawBillboard3D(VAdd(handPos, VGet(0, 0.4f, 0)), 0.5f, 0.5f, 0.5f, 0.0f, StClass.DAT.blockIcons[StClass.DAT.selectBlockID], TRUE);
        }

        public void DrawHotbar()
        {
            int screenW = StClass.GAME_WIDTH;
            int screenH = StClass.GAME_HEIGHT;

            int iconSize = 40;
            int margin = 12;

            int totalWidth = HOTBAR_SIZE * (iconSize + margin) - margin;
            int startX = (screenW - totalWidth) / 2;
            int y = screenH - iconSize - 20;

            for (int i = 0; i < HOTBAR_SIZE; i++)
            {
                int x = startX + i * (iconSize + margin);


                // 選択中の枠
                if (StClass.DAT.selectBlockID == i)
                {
                    DrawBox(
                        x - 8, y - 8,
                        x + iconSize + 8, y + iconSize + 8,
                        GetColor(255, 255, 0),
                        TRUE
                    );
                }

                // 背景
                DrawBox(
                    x - 2, y - 2,
                    x + iconSize + 2, y + iconSize + 2,
                    GetColor(50, 50, 50),
                    TRUE
                );

                if (i == 0)
                {
                    SetFontSize(8);
                    DrawString(x + 4, y + 10, "削除", GetColor(255, 255, 255));
                }
                else
                {
                    // アイコン
                    DrawExtendGraph(
                        x, y,
                        x + iconSize, y + iconSize,
                        StClass.DAT.blockIcons[i],
                        TRUE
                    );
                }
            }
        }
    }
}
