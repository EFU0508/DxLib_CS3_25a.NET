using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DxLib.NET;
using static DxLib.NET.DX;

namespace ModelLib
{
    public class ModelInfo : IDisposable
    {
        public int Mode;
        // 0:通常
        // 1000:マインクラフト
        // 2000:釣り
        // 4000:狩猟

        public int Handle;
        public VECTOR Position;
        public VECTOR NewPosition;
        public VECTOR PrePosition;
        public VECTOR Scale;
        public VECTOR Rotation;
        public int ButtonA;
        public int ButtonB;
        public int ButtonX;
        public int ButtonY;

        public VECTOR TargetPos;
        public float MoveTimer; // 経過時間
        public bool IsMoving; // 動作中 or 停止中

        public VECTOR MminV;
        public VECTOR MmaxV;
        public float Height;
        public float Width;
        public VECTOR CapsuleC;   // MyPositionとのズレ
        public float CapsuleR;    // 横半径（xで求める）
        public float CapsuleH;    // 高さの半分(MyCapsuleRを上下引いた値)

        public float Time;
        public float Speed;

        // ジャンプ＆落下
        public bool isJumping;
        public float verticalVelocity;

        public int AnimeIndex;
        public int OldAnimeIndex;
        public int AttachIndex;
        public float AnimeTime;
        public float TotalTime;
        public float PlayTime;
        public bool Repeat;

        public int FaceIndex;

        public int ModelType;
        public int DressUpTop;
        public int DressUpUpper;
        public int DressUpLower;

        public bool IsGround;

        public int HP;

        public string UserName;

        // 釣り用
        public int FishingStatus;
        public VECTOR LurePos; // 現在の位置
        public bool isFishingStatus;   // 連打防止
        public float FishingRotY;
        public float FishingTime;
        public VECTOR rodTip;
        public VECTOR FishingRodPos;
        public VECTOR FishingRodRot;
        public VECTOR FishingMidpoint;
        public int FishType;    // 0:いわし、1:タイ
        public int HookHandle;

        // アーチャー用
        public int HunterStatus;        // 0:構えてない、1:構えてる
        public VECTOR BowPosition;
        public VECTOR BowRotation;
        public int ArrowHandle;
        public int ArrowAlive;          // FALSE:動いてない、TRUE:動いてる
        public VECTOR ArrowPosition;
        public VECTOR ArrowRotation;
        public VECTOR ArrowMidpoint;

        public int PreyType;
        public int PreyScore;

        public ModelInfo()
        {
            Mode = 0;

            Speed = 0;
            isJumping = true;

            MoveTimer = 0f; // 経過時間
            IsMoving = false; // 動作中 or 停止中

            Time = 0f;

            AttachIndex = -1;
            AnimeTime = 0f;
            TotalTime = 0f;
            PlayTime = 0f;
            Repeat = false;

            Handle = -1;
            ArrowHandle = -1;

            Position = VGet(0f, 0f, 0f);
            NewPosition = VGet(0f, 0f, 0f);
            PrePosition = VGet(0f, 0f, 0f);
            Scale = VGet(1f, 1f, 1f);
            Rotation = VGet(0f, 0f, 0f);
            AnimeIndex = 0;
            OldAnimeIndex = -1;
            FaceIndex = -1;
            ModelType = -1;
            DressUpTop = 0;
            DressUpUpper = 0;
            DressUpLower = 0;

            ButtonA = FALSE;
            ButtonB = FALSE;
            ButtonX = FALSE;
            ButtonY = FALSE;

            IsGround = false;

            HP = 1;

            UserName = string.Empty;

            FishingStatus = 0;
            HunterStatus = 0;
            ArrowAlive = FALSE;

            PreyType = 0;
            PreyScore = 0;
        }

        public void Dispose()
        {
            MV1DeleteModel(Handle);
            MV1DeleteModel(ArrowHandle);
            MV1DeleteModel(HookHandle);
        }

        public void DuplicateModel(int _Handle, int CharaType, int _ArrowHandle = -1, int _HookHandle = -1)
        {
            Handle = MV1DuplicateModel(_Handle);
            MV1SetupCollInfo(Handle);
            ModelType = CharaType;

            // 矢
            if (_ArrowHandle >= 0)
            {
                ArrowHandle = MV1DuplicateModel(_ArrowHandle);
                MV1SetupCollInfo(ArrowHandle);
            }

            // 浮き
            if (_HookHandle >= 0)
            {
                HookHandle = MV1DuplicateModel(_HookHandle);
                MV1SetupCollInfo(HookHandle);
            }
        }
    }
}
