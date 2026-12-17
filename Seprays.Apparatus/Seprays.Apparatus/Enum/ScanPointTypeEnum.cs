using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Apparatus.Enum
{
    /// <summary>
    /// 扫码点位类型
    /// </summary>
    public enum ScanPointTypeEnum : byte
    {
        /// <summary>
        /// 扫码枪激光点,扫码实际点位
        /// </summary>
        LASER = 0,
        /// <summary>
        /// 相机点
        /// </summary>
        CCD = 1,
    }
}
