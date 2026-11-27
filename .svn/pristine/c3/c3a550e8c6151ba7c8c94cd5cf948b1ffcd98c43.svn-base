using ModelLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLabo
{
    public class NpcManager : IDisposable
    {
        public Dictionary<int, NpcStageBase> DicNPC;

        public ModelInfo[] NpcInfo
        {
            get
            {
                return DicNPC[StClass.StageID].NpcInfo;
            }
            set
            {
                DicNPC[StClass.StageID].NpcInfo = value;
            }
        }

        public NpcManager(/*bool bOnOffline*/)
        {
            //TickTime = 0;
            //OnOffline = bOnOffline;
            // この時点でnewする場合の書き方
            DicNPC = new Dictionary<int, NpcStageBase>
            {
                {0, new NpcStage000() },
                {1, new NpcStage001() },
                {2, new NpcStage002() },
            };
        }

        public void Dispose()
        {
            foreach (var kvp in DicNPC)
            {
                kvp.Value.Dispose();
            }
        }

        public void Init()
        {
            DicNPC[StClass.StageID].Init();
        }

        public void Term()
        {
            DicNPC[StClass.StageID].Term();
        }

        public void Logic()
        {
            {
                DicNPC[StClass.StageID].Logic();
            }
        }

        public void Draw()
        {
            DicNPC[StClass.StageID].Draw();
        }
    }
}
