using Seprays.Apparatus.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Apparatus.Model
{
    [Serializable]
    public class MeaHeightPointModel : MotionPointModel
    {
        public int Index { get; set; }
        /// <summary>
        /// AD
        /// </summary>
        public float AD { get; set; }
        /// <summary>
        /// 测高点位类型
        /// </summary>
        public MeaHeightPointTypeEnum PointType { get; set; }
    }
}
