using System;
using System.Collections.Generic;
using System.Linq;
using static DxLib.NET.DX;

namespace CmnDxlib
{
    public class Input
    {
        private bool mode;  // true:Analog1->Cursor Analog2->wasd syncro mode

        //キーの状態管理
        private struct KeyState
        {
            public int startTime;       //ボタン押下時の時間
            public bool isHeldFlag;     //ボタン押下時のフラグ
        };

        private const int KEY_NUM = 256; // キーの数
        private byte[] currentKeyStates; // 現在のキーボード状態
        private byte[] previousKeyStates; // 前フレームのキーボード状態
        private Dictionary<int, KeyState> keyStates;

        private int m_nowTime;      //現在時刻

        public int joypadState;
        public int JoypadXBuf1, JoypadYBuf1;
        public int JoypadXBuf2, JoypadYBuf2;

        public byte[] GetCurrentKeyStates()
        {
            return currentKeyStates;
        }

        public void SetCurrentKeyStates(int key, byte val)
        {
            currentKeyStates[key] = val;
        }

        public Input(bool InputMode = true)
        {
            currentKeyStates = Enumerable.Repeat((byte)0, KEY_NUM).ToArray();
            previousKeyStates = Enumerable.Repeat((byte)0, KEY_NUM).ToArray();
            keyStates = new Dictionary<int, KeyState>();
            mode = InputMode;
        }

        public void Dispose()
        {
            currentKeyStates = null;
            previousKeyStates = null;
            keyStates = null;
        }

        public void Update()
        {
            //現在時刻を取得する
            m_nowTime = GetNowCount();

            //前のフレーム情報を保存
            Array.Copy(currentKeyStates, previousKeyStates, currentKeyStates.Length);

            //現在のキーボード状態取得
            GetHitKeyStateAll(currentKeyStates);

            joypadState = GetJoypadInputState(DX_INPUT_PAD1);
            GetJoypadAnalogInput(out JoypadXBuf1, out JoypadYBuf1, DX_INPUT_PAD1);
            GetJoypadAnalogInputRight(out JoypadXBuf2, out JoypadYBuf2, DX_INPUT_PAD1);

            if (mode) 
            {
                currentKeyStates[KEY_INPUT_UP] |= (byte)(joypadState & PAD_INPUT_UP);
                currentKeyStates[KEY_INPUT_DOWN] |= (byte)(joypadState & PAD_INPUT_DOWN);
                currentKeyStates[KEY_INPUT_LEFT] |= (byte)(joypadState & PAD_INPUT_LEFT);
                currentKeyStates[KEY_INPUT_RIGHT] |= (byte)(joypadState & PAD_INPUT_RIGHT);
                if (Math.Abs(JoypadXBuf2) > Math.Abs(JoypadYBuf2))
                {
                    if (JoypadXBuf2 > 0)
                    {
                        currentKeyStates[KEY_INPUT_D] = 1;
                    }
                    if (JoypadXBuf2 < 0)
                    {
                        currentKeyStates[KEY_INPUT_A] = 1;
                    }
                }
                else if (Math.Abs(JoypadXBuf2) < Math.Abs(JoypadYBuf2))
                {
                    if (JoypadYBuf2 > 0)
                    {
                        currentKeyStates[KEY_INPUT_S] = 1;
                    }
                    if (JoypadYBuf2 < 0)
                    {
                        currentKeyStates[KEY_INPUT_W] = 1;
                    }
                }
            }
            else
            {
                if (JoypadXBuf1 == 0)
                {
                    currentKeyStates[KEY_INPUT_LEFT] |= (byte)(joypadState & PAD_INPUT_LEFT);
                    currentKeyStates[KEY_INPUT_RIGHT] |= (byte)(joypadState & PAD_INPUT_RIGHT);
                }
                if (JoypadYBuf1 == 0)
                {
                    currentKeyStates[KEY_INPUT_UP] |= (byte)(joypadState & PAD_INPUT_UP);
                    currentKeyStates[KEY_INPUT_DOWN] |= (byte)(joypadState & PAD_INPUT_DOWN);
                }
            }

            if (joypadState != 0)
            {
                // PAD_INPUT_C HORI(Aボタン) XBOX(Xボタン)
                currentKeyStates[KEY_INPUT_X] = (byte)((joypadState & PAD_INPUT_C) != 0 ? 1 : 0);
                // PAD_INPUT_B HORI(Bボタン) XBOX(Bボタン)
                currentKeyStates[KEY_INPUT_Z] = (byte)((joypadState & PAD_INPUT_B) != 0 ? 1 : 0);
                // PAD_INPUT_X HORI(Xボタン) XBOX(Yボタン)
                currentKeyStates[KEY_INPUT_V] = (byte)((joypadState & PAD_INPUT_X) != 0 ? 1 : 0);
                // PAD_INPUT_A HORI(Yボタン) XBOX(Aボタン)
                currentKeyStates[KEY_INPUT_C] = (byte)((joypadState & PAD_INPUT_A) != 0 ? 1 : 0);
                // PAD_INPUT_START HORI(-ボタン) XBOX(Ltoggle)
                currentKeyStates[KEY_INPUT_SPACE] = (byte)((joypadState & PAD_INPUT_G) != 0 ? 1 : 0);
                // PAD_INPUT_M HORI(+ボタン) XBOX(Rtoggle)
                currentKeyStates[KEY_INPUT_RETURN] = (byte)((joypadState & PAD_INPUT_H) != 0 ? 1 : 0);
                // PAD_INPUT_Y HORI(Lボタン) XBOX(Lボタン)
                currentKeyStates[KEY_INPUT_Q] = (byte)((joypadState & PAD_INPUT_Y) != 0 ? 1 : 0);
                // PAD_INPUT_Z HORI(Rボタン) XBOX(Rボタン)
                currentKeyStates[KEY_INPUT_P] = (byte)((joypadState & PAD_INPUT_Z) != 0 ? 1 : 0);
                // PAD_INPUT_L HORI(ZLボタン) XBOX(三ボタン)
                currentKeyStates[KEY_INPUT_1] = (byte)((joypadState & PAD_INPUT_L) != 0 ? 1 : 0);
                // PAD_INPUT_R HORI(ZRボタン) XBOX(呂ボタン)
                currentKeyStates[KEY_INPUT_0] = (byte)((joypadState & PAD_INPUT_R) != 0 ? 1 : 0);
            }
        }

        public bool IsKeyPressed(int key)
        {
            // 前フレームでは押されておらず、今フレームで押されたか
            return currentKeyStates[key] != 0 && previousKeyStates[key] == 0;
        }

        public bool IsKeyReleased(int key)
        {
            // 前フレームでは押されており、今フレームで離されたか
            return currentKeyStates[key] == 0 && previousKeyStates[key] != 0;
        }

        public bool IsKeyHeld(int key)
        {
            // 連続して押されているか
            return currentKeyStates[key] != 0;
        }

        //キーを押し続けた場合
        public bool IsKeyHeldWithDelay(int key)
        {
            if (!keyStates.ContainsKey(key))
            {
                KeyState k = new KeyState
                {
                    isHeldFlag = false,
                    startTime = 0
                };
                keyStates.Add(key, k);
            }

            KeyState state = keyStates[key];

            try
            {
                if (currentKeyStates[key] != 0)
                {
                    // キーが新しく押された場合、開始時間を保持する
                    if (!state.isHeldFlag)
                    {
                        state.startTime = m_nowTime;
                        state.isHeldFlag = true;
                        return true;
                    }
                    else if (m_nowTime - state.startTime >= 500)
                    {
                        //400ms経過したらtrue
                        return true;
                    }
                }
                else
                {
                    // キーが離された場合、フラグをリセット
                    state.isHeldFlag = false;
                }
            }
            finally
            {
                keyStates[key] = state;
            }
            return false;
        }
    }
}
