using ModelLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLabo
{
    public class NpcStageBase : IDisposable
    {
        public const float gravity = 9.8f; // 地球の重力加速度（m/s²）
        public ModelInfo[] NpcInfo { get; set; }

        public NpcStageBase() { }
        public virtual void Dispose() { }
        public virtual void Init() { }
        public virtual void Term() { }
        public virtual void Logic() { }
        public virtual void Draw() { }
    }
}
