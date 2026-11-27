using static CmnDxlib.Func;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

using DxLib.NET;
using static DxLib.NET.DX;

namespace ModelLib
{
    public class Model : IDisposable
    {
        // スキン・カラー
        public static COLOR_F[] skinColors = new COLOR_F[]
        {
            ToColorF("#FFDCC7"),
            ToColorF("#FFD5B4"), // 中間（基準）
            ToColorF("#E6B899"),
            ToColorF("#C59273"),
            ToColorF("#8E593A"),
            ToColorF("#5C3317"),
        };

        static COLOR_F ToColorF(string hex)
        {
            byte r = Convert.ToByte(hex.Substring(1, 2), 16);
            byte g = Convert.ToByte(hex.Substring(3, 2), 16);
            byte b = Convert.ToByte(hex.Substring(5, 2), 16);

            return new COLOR_F()
            {
                r = r / 255f,
                g = g / 255f,
                b = b / 255f,
                a = 1.0f,
            };
        }

        // アニメーション
        public const int C001_Idle = 0;
        public const int C002_Walk = 1;
        public const int C003_Run = 2;
        public const int C004_Jump = 3;
        public const int C005_Fishing_Idle = 4;
        public const int C006_Fishing_Casting = 5;
        public const int C007_Fishing_Hit = 6;
        public const int C008_Aim_Idle = 7;
        public const int C009_Aim_Recoil = 8;
        public const int C010_Walk_Forward = 9;
        public const int C011_Walk_Back = 10;
        public const int C012_Walk_Left = 11;
        public const int C013_Walk_Right = 12;
        public const int C014_TorchIdle = 13;
        public const int C015_Ouch = 14;
        public const int C016_TorchIdleRight = 15;
        public const int C017_Jumping = 16;
        public const int C018_Gangnam_Style = 17;
        public const int C019_Sit = 18;

        private const string strRightHand = "RightHand";
        private const string strLeftHand = "LeftHand";
        private const string strRightHandMiddle1 = "RightHandMiddle1";
        private const string strLeftHandMiddle1 = "LeftHandMiddle1";
        private const string strHeadTop_End_end = "HeadTop_End_end";

        // 釣り用
        public int FishingRodHandle;
        public int FishingRod_end;
        public int FishingHookHandle;
        public int HitHandle;

        // 魚
        public int IwashiHandle;
        public int TaiHandle;

        // 小物
        public int MarkerHandle;

        // アーチャー用
        public int Bow_WoodHandle;
        public int Arrow_WoodHandle;

        public enum Model_CharaType : int
        {
            Woman = 0,
            Yagisan = 1,
            Inu = 2,
            Neko = 3,
            Usagi = 4,
            Kuma = 5,
            Usochan = 6,
            Slime = 7,
            SlimeBes = 8,
            Iwashi = 9,
            Tai = 10,
            Marker = 11,
            Capybara = 12,
            Man = 13,
        }

        public struct BaseInfo
        {
            public int Handle;
            public VECTOR MminV;
            public VECTOR MmaxV;
            public int FrameNum;
            public int HeadTop_End_end;
            public int RightHand;
            public int LeftHand;
            public int RightHandMiddle1;
            public int LeftHandMiddle1;
        }

        public struct TopInfo
        {
            public int Handle;
        }

        public struct UpperInfo
        {
            public int Handle;
            public int FaceNo;
            public int BodyNo;
        }

        public struct LowerInfo
        {
            public int Handle;
            public int BodyNo;
        }

        public Dictionary<int, BaseInfo> BaseModel;
        public Dictionary<int, List<TopInfo>> TopModel;
        public Dictionary<int, List<UpperInfo>> UpperModel;
        public Dictionary<int, List<LowerInfo>> LowerModel;
        public Dictionary<int, List<int>> FaceList;

        public Model() 
        {
            BaseModel = new Dictionary<int, BaseInfo>();
            BaseModel.Clear();
            TopModel = new Dictionary<int, List<TopInfo>>();
            TopModel.Clear();
            UpperModel = new Dictionary<int, List<UpperInfo>>();
            UpperModel.Clear();
            LowerModel = new Dictionary<int, List<LowerInfo>>();
            LowerModel.Clear();
            FaceList = new Dictionary<int, List<int>>();
            FaceList.Clear();
        }

        public void Dispose() 
        {
            // 読み込んだモデルの削除
            foreach (KeyValuePair<int, BaseInfo> m in BaseModel)
            {
                MV1DeleteModel(m.Value.Handle);
            }

            foreach (KeyValuePair<int, List<TopInfo>> m in TopModel)
            {
                foreach (TopInfo ks in m.Value)
                {
                    MV1DeleteModel(ks.Handle);
                }
            }

            foreach (KeyValuePair<int, List<UpperInfo>> m in UpperModel)
            {
                foreach (UpperInfo ks in m.Value)
                {
                    MV1DeleteModel(ks.Handle);
                }
            }

            foreach (KeyValuePair<int, List<LowerInfo>> m in LowerModel)
            {
                foreach (LowerInfo ks in m.Value)
                {
                    MV1DeleteModel(ks.Handle);
                }
            }

            foreach (KeyValuePair<int, List<int>> f in FaceList)
            {
                foreach (int i in f.Value)
                {
                    DeleteGraph(i);
                }
            }
        }

        public int GetFaceNo(int Handle)
        {
            //Debug.WriteLine($"GetFaceNo - Handle {Handle}");
            int FaceNo = -1;

            //int num = MV1GetMaterialNum(Handle);
            //Debug.WriteLine($"GetFaceNo - num {num}");
            //for (int i = 0; i < num; i++)
            //{
            //    string n = MV1GetMaterialName(Handle, i);
            //    Debug.WriteLine($"GetFaceNo - n {n}");
            //    if (n == "face")
            //    {
            //        FaceNo = i;
            //        break;
            //    }
            //}
            {
                int matNum = DX.MV1GetMaterialNum(Handle);

                for (int i = 0; i < matNum; i++)
                {
                    int texId = DX.MV1GetMaterialDifMapTexture(Handle, i);
                    //Debug.WriteLine("Material {0} ({1}) → Texture {2}",
                    //    i,
                    //    DX.MV1GetMaterialName(Handle, i),
                    //    texId
                    //);
                    string? n = MV1GetMaterialName(Handle, i);
                    if (n == "face")
                    {
                        FaceNo = texId;
                        break;
                    }
                }
            }

//#if DEBUG
//            {
//                int n = MV1GetMaterialNum(Handle);
//                Debug.WriteLine($"MV1GetMaterialNum - n {n}");
//                for (int i = 0; i < n; i++)
//                {
//                    string s = MV1GetMaterialName(Handle, i);
//                    Debug.WriteLine($"MV1GetMaterialNum - {i}:{s}");
//                }
//            }
//            {
//                int n = MV1GetTextureNum(Handle);
//                Debug.WriteLine($"MV1GetTextureNum - n {n}");
//                for (int i = 0; i < n; i++)
//                {
//                    string s = MV1GetTextureName(Handle, i);
//                    Debug.WriteLine($"MV1GetTextureName - {i}:{s}");
//                }
//            }
//            {
//                int n = DX.MV1GetMaterialNum(Handle);

//                for (int i = 0; i < n; i++)
//                {
//                    int texId = DX.MV1GetMaterialDifMapTexture(Handle, i);

//                    Debug.WriteLine("Material {0} ({1}) → Texture {2}",
//                        i,
//                        DX.MV1GetMaterialName(Handle, i),
//                        texId
//                    );
//                }
//            }
//#endif

            return FaceNo;
        }

        public int GetBodyNo(int Handle)
        {
            Debug.WriteLine($"GetBodyNo - Handle {Handle}");
            int BodyNo = -1;

            {
                int matNum = DX.MV1GetMaterialNum(Handle);

                for (int i = 0; i < matNum; i++)
                {
                    int texId = DX.MV1GetMaterialDifMapTexture(Handle, i);
                    string? n = MV1GetMaterialName(Handle, i);
                    if (n == "body")
                    {
                        BodyNo = i;
                        break;
                    }
                }
            }

            return BodyNo;
        }

        // アニメーションなし
        // ボーン有り
        // ワイヤーフレーム有り
        // マテリアル有り
        public void ModelBaseRead(int ModelNo, string FileName)
        {
            Debug.WriteLine(string.Format("FileName    {0}", FileName));
            // モデルの判定用
            int handle = MV1LoadModel(FileName);
            MV1SetScale(handle, VGet(1f, 1f, 1f));
            MV1SetPosition(handle, VGet(0f, 0f, 0f));
            MV1SetRotationXYZDegree(handle, VGet(0f, 0f, 0f));
            BaseInfo k = new BaseInfo();
            k.Handle = handle;
            MV1GetModelMinMaxPosition(handle, out k.MminV, out k.MmaxV);
            k.FrameNum = MV1GetFrameNum(handle);

            for (int i = 0; i < k.FrameNum; i++)
            {
                string? s = MV1GetFrameName(handle, i);
                if (s is null)
                {
                    continue;
                }

                //Debug.WriteLine(string.Format("FrameName    {0}", s));
                int j = s.IndexOf(':');
                if (j >= 0)
                {
                    s = s.Substring(j + 1);
                }
                if (s == strHeadTop_End_end)
                {

                    k.HeadTop_End_end = i;
                }
                if (s == strRightHand)
                {

                    k.RightHand = i;
                }
                if (s == strLeftHand)
                {

                    k.LeftHand = i;
                }
                if (s == strRightHandMiddle1)
                {

                    k.RightHandMiddle1 = i;
                }
                if (s == strLeftHandMiddle1)
                {

                    k.LeftHandMiddle1 = i;
                }
                // 子フレームの数を描画
                //Debug.WriteLine(string.Format("Child Num    {0}", MV1GetFrameChildNum(handle, i)));
                // フレームのワールド座標の描画
                VECTOR Position = MV1GetFramePosition(handle, i);
                //Debug.WriteLine(string.Format("Position     x:{0} y:{1} z:{2}", Position.x, Position.y, Position.z));
            }
            //Debug.WriteLine(string.Format("Result Name  {0}", MV1GetFrameName(handle, k.HeadTop_End_end)));
            //Debug.WriteLine("=====================");

            BaseModel[ModelNo] = k;
        }

        // アニメーション有り
        // ボーン有り
        // ワイヤーフレーム有り
        // マテリアル無し
        public void ModelKitRead(int ModelNo, string FileName)
        {
            Debug.WriteLine($"ModelKitRead - ModelNo {ModelNo} FileName {FileName}");
            BaseInfo k = BaseModel[ModelNo];
            k.Handle = MV1LoadModel(FileName);
            BaseModel[ModelNo] = k;
            List<TopInfo> TopModelList = new List<TopInfo>();
            TopModel[ModelNo] = TopModelList;
            List<UpperInfo> UpperModelList = new List<UpperInfo>();
            UpperModel[ModelNo] = UpperModelList;
            List<LowerInfo> LowerModelList = new List<LowerInfo>();
            LowerModel[ModelNo] = LowerModelList;
            FaceList[ModelNo] = new List<int>();

        }

        // 頭（髪）
        public void ModelTopRead(int ModelNo, string FileName)
        {
            //Debug.WriteLine($"ModelTopRead - ModelNo {ModelNo} FileName {FileName}");
            List<TopInfo> TopModelList = TopModel[ModelNo];
            TopInfo ks = new TopInfo();
            ks.Handle = MV1LoadModel(FileName);
            TopModelList.Add(ks);
            TopModel[ModelNo] = TopModelList;
        }

        // 上半身
        public void ModelUpperRead(int ModelNo, string FileName)
        {
            //Debug.WriteLine($"ModelUpperRead - ModelNo {ModelNo} FileName {FileName}");
            List<UpperInfo> UpperModelList = UpperModel[ModelNo];
            UpperInfo ks = new UpperInfo();
            ks.Handle = MV1LoadModel(FileName);
            ks.FaceNo = GetFaceNo(ks.Handle);
            ks.BodyNo = GetBodyNo(ks.Handle);
            UpperModelList.Add(ks);
            UpperModel[ModelNo] = UpperModelList;
        }

        // 下半身
        public void ModelLowerRead(int ModelNo, string FileName)
        {
            //Debug.WriteLine($"ModelLowerRead - ModelNo {ModelNo} FileName {FileName}");
            List<LowerInfo> LowerModelList = LowerModel[ModelNo];
            LowerInfo ks = new LowerInfo();
            ks.Handle = MV1LoadModel(FileName);
            ks.BodyNo = GetBodyNo(ks.Handle);
            LowerModelList.Add(ks);
            LowerModel[ModelNo] = LowerModelList;
        }

        // 表情
        public void ModelFaceRead(int ModelNo, string FileName)
        {
            //Debug.WriteLine($"ModelFaceRead - ModelNo {ModelNo} FileName {FileName}");
            FaceList[ModelNo].Add(LoadGraph(FileName));
        }

        // すべてのアンビエントカラーを変更
        public void SetAllModelMaterialAmbColor(COLOR_F c)
        {
            foreach (KeyValuePair<int, BaseInfo> m in BaseModel)
            {
                int materialNum = MV1GetMaterialNum(m.Value.Handle);
                for (int i = 0; i < materialNum; i++)
                {
                    MV1SetMaterialAmbColor(m.Value.Handle, i, c);
                }
            }

            foreach (KeyValuePair<int, List<TopInfo>> m in TopModel)
            {
                foreach (TopInfo ks in m.Value)
                {
                    // すべてのマテリアルのディフューズ色を変更
                    int materialNum = MV1GetMaterialNum(ks.Handle);
                    for (int i = 0; i < materialNum; i++)
                    {
                        MV1SetMaterialAmbColor(ks.Handle, i, new COLOR_F(0.5f, 0.5f, 0.5f, 0.5f));
                    }
                }
            }

            foreach (KeyValuePair<int, List<UpperInfo>> m in UpperModel)
            {
                foreach (UpperInfo ks in m.Value)
                {
                    // すべてのマテリアルのディフューズ色を変更
                    int materialNum = MV1GetMaterialNum(ks.Handle);
                    for (int i = 0; i < materialNum; i++)
                    {
                        MV1SetMaterialAmbColor(ks.Handle, i, new COLOR_F(0.5f, 0.5f, 0.5f, 0.5f));
                    }
                }
            }

            foreach (KeyValuePair<int, List<LowerInfo>> m in LowerModel)
            {
                foreach (LowerInfo ks in m.Value)
                {
                    // すべてのマテリアルのディフューズ色を変更
                    int materialNum = MV1GetMaterialNum(ks.Handle);
                    for (int i = 0; i < materialNum; i++)
                    {
                        MV1SetMaterialAmbColor(ks.Handle, i, new COLOR_F(0.5f, 0.5f, 0.5f, 0.5f));
                    }
                }
            }
        }

        //public void SetScale(ref ModelInfo info)
        //{
        //    SetScale(ref info, info.Scale);
        //}

        public void SetScale(ref ModelInfo info, VECTOR scale, BaseInfo bInfo)
        {
            MV1SetScale(info.Handle, scale);

            BaseInfo baseInfo = BaseModel[info.ModelType];
            info.Height = (baseInfo.MmaxV.y - baseInfo.MminV.y) / 2f;   // モデルの判定高さ
            info.Width = (baseInfo.MmaxV.x - baseInfo.MminV.x);         // モデルの判定胸囲
            // カプセル用
            info.CapsuleR = (baseInfo.MmaxV.x - baseInfo.MminV.x) / 2f;
            info.CapsuleH = ((baseInfo.MmaxV.y - baseInfo.MminV.y) / 2f) - info.CapsuleR;
            info.CapsuleC = VSub(VGet(0f, 0f, 0f), VDiv(VAdd(baseInfo.MminV, baseInfo.MmaxV), VGet(2f, 2f, 2f)));

            // サイズ調整
            info.MminV = VMul(baseInfo.MminV, scale);
            info.MmaxV = VMul(baseInfo.MmaxV, scale);
            info.Height = info.Height * scale.y;
            info.Width = info.Width * scale.x;
            //info.CapsuleR = info.CapsuleR * scale.x;
            info.CapsuleR = ((bInfo.MmaxV.x - bInfo.MminV.x) / 2f) * scale.x;
            info.CapsuleH = info.CapsuleH * scale.y;
            info.CapsuleC = VMul(info.CapsuleC, scale);

            BaseModel[info.ModelType] = baseInfo;
        }

        public void SetRotationXYZDegree(ModelInfo info)
        {
            MV1SetRotationXYZDegree(info.Handle, info.Rotation);
        }

        public void SetRotationXYZDegree(ModelInfo info, VECTOR rotation)
        {
            MV1SetRotationXYZDegree(info.Handle, rotation);
        }

        public void SetPosition(ModelInfo info)
        {
            MV1SetPosition(info.Handle, info.Position);
        }

        public void SetPosition(ModelInfo info, VECTOR position)
        {
            MV1SetPosition(info.Handle, position);
        }

        public void Draw(ModelInfo info, VECTOR adjust)
        {
            SetPosition(info, VAdd(info.Position, adjust));
            Draw(info);
        }

        public void Draw(ModelInfo info)
        {
            if ((info.Handle < 0) || (info.ModelType < 0))
            {
                return;
            }
            MV1DrawModel(info.Handle);

            for (int i = 0; i < BaseModel[info.ModelType].FrameNum; i++)
            {
                MATRIX m = MV1GetFrameLocalWorldMatrix(info.Handle, i);
                // 上半身
                MV1SetFrameUserLocalWorldMatrix(UpperModel[info.ModelType][info.DressUpUpper].Handle, i, m);
                if (info.DressUpLower >= 0)
                {
                    MV1SetFrameUserLocalWorldMatrix(LowerModel[info.ModelType][info.DressUpLower].Handle, i, m);
                }
            }

            // 表情
            if (info.FaceIndex >= 0)
            {
                MV1SetTextureGraphHandle(
                    UpperModel[info.ModelType][info.DressUpUpper].Handle,
                    UpperModel[info.ModelType][info.DressUpUpper].FaceNo,
                    FaceList[info.ModelType][info.FaceIndex], FALSE);
            }
            // 上半身
            MV1DrawModel(UpperModel[info.ModelType][info.DressUpUpper].Handle);

            // 下半身
            if (info.DressUpLower >= 0)
            {
                MV1DrawModel(LowerModel[info.ModelType][info.DressUpLower].Handle);
            }

            // 髪
            if (info.DressUpTop >= 0)
            {
                MV1SetScale(TopModel[info.ModelType][info.DressUpTop].Handle, info.Scale);
                VECTOR vEnd = MV1GetFramePosition(info.Handle, BaseModel[info.ModelType].HeadTop_End_end);
                MV1SetPosition(TopModel[info.ModelType][info.DressUpTop].Handle, vEnd);
                MATRIX mat = MV1GetFrameLocalWorldMatrix(info.Handle, BaseModel[info.ModelType].HeadTop_End_end);
                VECTOR rot;
                GetMatrixXYZRotation(mat, out rot.x, out rot.y, out rot.z);
                MV1SetRotationXYZ(TopModel[info.ModelType][info.DressUpTop].Handle, rot);
                MV1DrawModel(TopModel[info.ModelType][info.DressUpTop].Handle);
            }
        }

        public void DrawBase(ModelInfo info, VECTOR adjust)
        {
            SetPosition(info, VAdd(info.Position, adjust));
            DrawBase(info);
        }

        public void DrawBase(ModelInfo info)
        {
            if ((info.Handle < 0) || (info.ModelType < 0))
            {
                return;
            }
            MV1DrawModel(info.Handle);
        }

        public bool SkinColorChange(ref ModelInfo info, int colorIndex)
        {
            UpperInfo upperInfo = UpperModel[info.ModelType][info.DressUpUpper];
            MV1SetMaterialDifColor(upperInfo.Handle, upperInfo.BodyNo, skinColors[colorIndex]);
            MV1SetMaterialAmbColor(upperInfo.Handle, upperInfo.BodyNo, skinColors[colorIndex]);
            MV1SetMaterialSpcColor(upperInfo.Handle, upperInfo.BodyNo, new COLOR_F() { r = 0.3f, g = 0.3f, b = 0.3f, a = 0.3f });
            if (info.DressUpLower >= 0)
            {
                LowerInfo lowerInfo = LowerModel[info.ModelType][info.DressUpLower];
                MV1SetMaterialDifColor(lowerInfo.Handle, lowerInfo.BodyNo, skinColors[colorIndex]);
                MV1SetMaterialAmbColor(lowerInfo.Handle, lowerInfo.BodyNo, skinColors[colorIndex]);
                MV1SetMaterialSpcColor(lowerInfo.Handle, lowerInfo.BodyNo, new COLOR_F() { r = 0.3f, g = 0.3f, b = 0.3f, a = 0.3f });
            }

            return true;
        }

        // Repeat
        // PlayTime
        // は、初回のみ
        // 戻り値は
        // ture : 実行中
        // false : 停止中
        public bool PlayAnimeModel(ref ModelInfo m, float loopTime, bool Repeat = true, float PlayTime = 0.0f)
        {
            bool move = true;

            if (m.OldAnimeIndex != m.AnimeIndex)
            {
                m.OldAnimeIndex = m.AnimeIndex;
                MV1DetachAnim(m.Handle, m.AttachIndex);
                // ３Ｄモデルの1番目のアニメーションをアタッチする
                m.AttachIndex = MV1AttachAnim(m.Handle, m.AnimeIndex);
                // アタッチしたアニメーションの総再生時間を取得する
                m.TotalTime = MV1GetAttachAnimTotalTime(m.Handle, m.AttachIndex);

                // 開始位置
                m.PlayTime = PlayTime;
                m.Repeat = Repeat;
            }
            else
            {
                // 再生時間を進める
                //m.PlayTime += loopTime * 40f;   // なぜ４０倍？？？
                m.PlayTime += loopTime * 30f;   // なぜ３０倍？？？
            }

            // 再生時間がアニメーションの総再生時間に達したら再生時間を０に戻す
            if (m.PlayTime >= m.TotalTime)
            {
                if (m.Repeat)
                {
                    m.PlayTime = 0.0f;
                }
                else
                {
                    m.PlayTime = m.TotalTime;
                    move = false;
                }

            }

            // 再生時間をセットする
            MV1SetAttachAnimTime(m.Handle, m.AttachIndex, m.PlayTime);

            if (m.PlayTime == 0.0f)
            {
                MV1PhysicsResetState(m.Handle);
            }

            return move;
        }
    }
}
