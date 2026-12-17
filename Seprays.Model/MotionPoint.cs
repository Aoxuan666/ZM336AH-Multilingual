using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//点位类，后续需要点位的信息在这里定义
namespace Seprays.Model
{
    [Serializable]
    public class MotionPointXYZR
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public double R { get; set; }
    }
}
