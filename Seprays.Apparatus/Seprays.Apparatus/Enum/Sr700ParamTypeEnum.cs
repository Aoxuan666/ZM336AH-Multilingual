using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Apparatus.Enum
{
    /// <summary>
    /// SR-700系统的参数库类型
    /// </summary>
    public enum Sr700ParamTypeEnum :int
    {
        /// <summary>
        /// 条码类型
        /// </summary>
        BARCODE_TYPE = 300,
        /// <summary>
        /// 交替模式
        /// </summary>
        ALTERNATE_MODE = 600,
        /// <summary>
        /// 曝光时间
        /// </summary>
        EXPOSURE_TIME = 100,
        /// <summary>
        /// 扫码区域/解码区域
        /// </summary>
        SCAN_AREA = 604,
    }
}
