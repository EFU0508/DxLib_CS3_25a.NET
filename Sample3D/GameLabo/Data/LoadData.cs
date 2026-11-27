using ModelLib;
using System;
using System.Collections.Generic;
using static CmnDxlib.Func;
using static ModelLib.Model;

using DxLib.NET;
using static DxLib.NET.DX;

namespace GameLabo
{
    public class LoadData : IDisposable
    {
        public bool isLoadData;
        public bool isSubLoadData;
        private int Counter;
        private int SubCounter;
        private int SubCounterMax;
        private Action[] Methods;

        public LoadData()
        {
            isLoadData = false;
            Counter = 0;
            isSubLoadData = false;
            SubCounter = 0;
            SubCounterMax = 0;
            Methods = new Action[]
            {
                mp3_Field,
                mp3_Ending,
                mp3_Build,
                mp3_Cob,
                mp3_Mortality,
                mp3_Scrape,
                BlockChipData,
                RefMeshData,
                SunHandle,
                MoonHandle,
                FogHandle,
                slime_kit,
                slimebes_kit,
                capybara_kit,
                blockIcons,
                wooden_bow,
                arrow_stick,
                usochan,
            };
        }

        public void Dispose()
        {

        }

        public void Update()
        {
            Methods[Counter]();
            if (!isSubLoadData)
            {
                Counter++;
            }
            if (Counter >= Methods.Length)
            {
                isLoadData = true;
            }
        }

        public void Draw()
        {
            // 画面をクリア
            ClearDrawScreen();

            SetFontSize(16);
            int left = StClass.GAME_WIDTH / 2;
            int top = StClass.GAME_HEIGHT / 2;
            DrawString(left - 64, StClass.GAME_HEIGHT - 40, $"Now loading {(int)((float)Counter / (float)Methods.Length * 100.0f)}%", GetColor(255, 255, 255));

            if (isSubLoadData)
            {
                DrawString(left - 64, StClass.GAME_HEIGHT - 20, $"Now sub loading {(int)((float)SubCounter / (float)SubCounterMax * 100.0f)}%", GetColor(255, 255, 255));
            }
        }

        private void mp3_Field()
        {
            StClass.DAT.mp3_Field[0] = LoadSoundMem(".\\GameLabo\\Resources\\BGM\\Field1.mp3");
            StClass.DAT.mp3_Field[1] = LoadSoundMem(".\\GameLabo\\Resources\\BGM\\Field2.mp3");
            StClass.DAT.mp3_Field[2] = LoadSoundMem(".\\GameLabo\\Resources\\BGM\\Field3.mp3");
            StClass.DAT.mp3_Field[3] = LoadSoundMem(".\\GameLabo\\Resources\\BGM\\Field4.mp3");
            StClass.DAT.mp3_Field_Number = GetRand(StClass.DAT.mp3_Field.Length - 1);
            ChangeVolumeSoundMem(120, StClass.DAT.mp3_Field[StClass.DAT.mp3_Field_Number]); // 音量を 0～255 で設定（128 が標準
        }

        private void mp3_Ending()
        {
            StClass.DAT.mp3_Ending = LoadSoundMem(".\\GameLabo\\Resources\\BGM\\Ending.mp3");
            ChangeVolumeSoundMem(128, StClass.DAT.mp3_Ending); // 音量を 0～255 で設定（128 が標準
        }

        private void mp3_Build()
        {
            StClass.DAT.mp3_Build = LoadSoundMem(".\\GameLabo\\Resources\\BGM\\Build.mp3");
            ChangeVolumeSoundMem(128, StClass.DAT.mp3_Build); // 音量を 0～255 で設定（128 が標準
        }

        private void mp3_Cob()
        {
            StClass.DAT.mp3_Cob = LoadSoundMem(".\\GameLabo\\Resources\\BGM\\Cob.mp3");
            ChangeVolumeSoundMem(128, StClass.DAT.mp3_Cob); // 音量を 0～255 で設定（128 が標準
        }

        private void mp3_Mortality()
        {
            StClass.DAT.mp3_Mortality = LoadSoundMem(".\\GameLabo\\Resources\\BGM\\Mortality.mp3");
            ChangeVolumeSoundMem(128, StClass.DAT.mp3_Mortality); // 音量を 0～255 で設定（128 が標準
        }

        private void mp3_Scrape()
        {
            StClass.DAT.mp3_Scrape = LoadSoundMem(".\\GameLabo\\Resources\\BGM\\Scrape.mp3");
            ChangeVolumeSoundMem(128, StClass.DAT.mp3_Scrape); // 音量を 0～255 で設定（128 が標準
        }

        private void wooden_bow()
        {
            // 弓
            StClass.DAT.model.Bow_WoodHandle = MV1LoadModel(".\\GameLabo\\Resources\\HuntingKit\\Wooden_Bow.mv1");
            MV1SetScale(StClass.DAT.model.Bow_WoodHandle, VGet(0.01f, 0.01f, 0.01f));
            MV1SetPosition(StClass.DAT.model.Bow_WoodHandle, VGet(0f, 0f, 0f));
            MV1SetRotationXYZDegree(StClass.DAT.model.Bow_WoodHandle, VGet(0f, 0f, 0f));
        }

        private void arrow_stick()
        {
            // 矢
            StClass.DAT.model.Arrow_WoodHandle = MV1LoadModel(".\\GameLabo\\Resources\\HuntingKit\\Arrow_stick.mv1");
        }

        private void usochan()
        {
            StClass.DAT.model.ModelBaseRead((int)Model_CharaType.Usochan, ".\\GameLabo\\Resources\\Usochan\\usochan_base.mv1");
            StClass.DAT.model.ModelKitRead((int)Model_CharaType.Usochan, ".\\GameLabo\\Resources\\Usochan\\usochan_kit.mv1");
            StClass.DAT.model.ModelUpperRead((int)Model_CharaType.Usochan, ".\\GameLabo\\Resources\\Usochan\\usochan_base_upper.mv1");

            ModelInfo m = new ModelInfo();
            m.Handle = -1;
            m.Scale = VGet(0.01f, 0.01f, 0.01f);
            m.Rotation = VGet(0, 180, 0);
            m.Position = VGet(0.5f, 128f, 0.5f);
            m.ModelType = (int)Model_CharaType.Usochan;
            m.DressUpTop = -1;
            m.DressUpUpper = 0;
            m.DressUpLower = -1;
            m.AnimeIndex = 0;
            m.UserName = "うそちゃん";
            //m.DuplicateModel(StClass.DAT.model.BaseModel[m.ModelType].Handle, m.ModelType);
            m.DuplicateModel(
                StClass.DAT.model.BaseModel[m.ModelType].Handle,
                m.ModelType,
                StClass.DAT.model.Arrow_WoodHandle,
                StClass.DAT.model.FishingHookHandle);
            StClass.DAT.model.SetScale(ref m, m.Scale, StClass.DAT.model.BaseModel[m.ModelType]);
            StClass.DAT.model.SetRotationXYZDegree(m);
            StClass.DAT.model.SetPosition(m);
            MV1SetScale(m.ArrowHandle, VGet(0.01f, 0.01f, 0.01f));
            MV1SetRotationXYZDegree(m.ArrowHandle, VGet(0f, 0f, 0f));
            MV1SetScale(m.HookHandle, VGet(0.001f, 0.001f, 0.001f));
            MV1SetRotationXYZDegree(m.HookHandle, VGet(0f, 0f, 0f));

            StClass.DAT.modelInfo[StClass.UserID] = m;
        }

        private void BlockChipData()
        {
            StClass.DAT.blockTextures = LoadGraph(".\\GameLabo\\Resources\\Various\\BlockChip.png");
        }

        private void RefMeshData()
        {
            // １セットを描画する位置を設定
            VECTOR TranslateVector = new VECTOR(0f, 0f, 0f);
            MATRIX TranslateMatrix = MGetTranslate(TranslateVector);
            SetTransformToWorld(TranslateMatrix);

            // マテリアル
            MATERIALPARAM blockMaterial;
            blockMaterial.Diffuse = GetColorF(255, 255, 255, 255);
            blockMaterial.Specular = GetColorF(255, 255, 255, 255);
            blockMaterial.Ambient = GetColorF(0.0f, 0.0f, 0.0f, 0.0f);
            blockMaterial.Emissive = GetColorF(0.5f, 0.5f, 0.5f, 0.5f);
            blockMaterial.Power = 0f;
            SetMaterialParam(blockMaterial);
        }

        private void SunHandle()
        {
            StClass.DAT.SunHandle = LoadGraph(".\\GameLabo\\Resources\\Various\\sun.png");
        }

        private void MoonHandle()
        {
            StClass.DAT.MoonHandle = LoadGraph(".\\GameLabo\\Resources\\Various\\moon.png");
        }

        private void FogHandle()
        {
            StClass.DAT.FogHandle = LoadGraph(".\\GameLabo\\Resources\\Various\\Fog.png");
        }

        private void slime_kit()
        {
            StClass.DAT.model.ModelBaseRead((int)Model_CharaType.Slime, ".\\GameLabo\\Resources\\Slime\\Slime_base.mv1");
        }

        private void slimebes_kit()
        {
            StClass.DAT.model.ModelBaseRead((int)Model_CharaType.SlimeBes, ".\\GameLabo\\Resources\\SlimeBes\\SlimeBes_base.mv1");
        }

        private void capybara_kit()
        {
            StClass.DAT.model.ModelBaseRead((int)Model_CharaType.Capybara, ".\\GameLabo\\Resources\\Capybara\\capybara.mv1");
        }

        private void blockIcons()
        {
            const int BLOCK_COUNT = 11;

            StClass.DAT.blockIcons = new int[BLOCK_COUNT];
            LoadDivGraph(
                    ".\\GameLabo\\Resources\\Various\\BlockChip.png",
                    BLOCK_COUNT,   // 分割数
                    1,             // 横分割数
                    BLOCK_COUNT,   // 縦分割数
                    16,    // 1枚の横サイズ
                    16,    // 1枚の縦サイズ
                    StClass.DAT.blockIcons
                );
        }
    }
}
