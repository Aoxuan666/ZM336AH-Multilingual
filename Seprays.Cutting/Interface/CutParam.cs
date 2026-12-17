using Seprays.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Cutting
{
    /// <summary>
    /// 切割参数
    /// </summary>
    public struct CutParam
    {
        public bool enable;
        public Axis X;
        public Axis Y;
        public Axis Z;
        public TaskState state;
        public List<CutPos> cutPos;
    }
}
