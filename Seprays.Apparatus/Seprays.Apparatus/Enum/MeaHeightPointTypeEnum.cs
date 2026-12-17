using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Apparatus.Enum
{
    public enum MeaHeightPointTypeEnum : byte
    {
        /// <summary>
        /// 激光点,测高实际点位
        /// </summary>
        LASER = 0,
        /// <summary>
        /// 相机点
        /// </summary>
        CCD = 1,
    }
}
