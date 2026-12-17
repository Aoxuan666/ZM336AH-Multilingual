using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model
{
    [Serializable]
    public struct CoordSystem
    {
        public AxisPos MX;      //水平
        public AxisPos MY;      //深度
        public AxisPos MZ;      //垂直
        public AxisPos MR;      //旋转
        public AxisPos MW;      //变距轴
        public AxisPos Y;       //平台Y轴 方便丢板边使用
        public AxisPos Y2;      //平台Y2轴 方便丢板边使用
        public string vacuumNum;//真空编号 
    }
}
