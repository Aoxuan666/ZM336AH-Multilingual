using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model
{
    [Serializable]
    public struct AxisPos
    {
        public int num;         //轴号
        public float pos;      //位置
        public bool enable;   //使能 为了兼容多设备
    }
}
