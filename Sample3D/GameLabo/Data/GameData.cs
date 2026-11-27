using ModelLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

using DxLib.NET;
using static DxLib.NET.DX;

namespace GameLabo
{
    public class GameData : IDisposable
    {
        public Model model;
        public Dictionary<int, ModelInfo> modelInfo;

        public VECTOR TestPosition;

        public int blockTextures;
        public int[] blockIcons;
        public ushort selectBlockID;
        public Physics physics;

        public int SunHandle;
        public int MoonHandle;
        public int FogHandle;

        public int[] mp3_Field;
        public int mp3_Field_Number;
        public int mp3_Ending;
        public int mp3_Build;
        public int mp3_Cob;
        public int mp3_Mortality;
        public int mp3_Scrape;

        public GameData()
        {
            mp3_Field = new int[4];
            TestPosition = VGet(0, 0, 0);
            model = new Model();
            modelInfo = new Dictionary<int, ModelInfo>();

            StClass.isRunning = true;
            StClass.loopTime = 0.0f;
            StClass.startCount = GetNowCount();
            StClass.lastTime = (GetNowCount() - StClass.startCount) / 1000.0f;

            selectBlockID = 0;
            physics = new Physics();

            StClass.ShaderDistortion = new Distortion();
        }

        public void Dispose()
        {
            StClass.ShaderDistortion?.Dispose();
            StClass.ShaderDistortion = null;

            physics?.Dispose();
            physics = null;

            foreach (int i in modelInfo.Keys.ToList())
            {
                modelInfo[i]?.Dispose();
                modelInfo[i] = null;
            }
            model?.Dispose();
            model = null;

            DeleteGraph(SunHandle);
            DeleteGraph(MoonHandle);
            StopSoundMem(StClass.DAT.mp3_Field[StClass.DAT.mp3_Field_Number]);
            StopSoundMem(StClass.DAT.mp3_Ending);
        }
    }
}
