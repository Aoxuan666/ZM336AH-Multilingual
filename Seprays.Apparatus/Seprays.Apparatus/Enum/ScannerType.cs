using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Apparatus
{
    /// <summary>
    /// 扫码枪类型
    /// </summary>
    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum ScannerType
    {
        /// <summary>
        /// 基恩士SR700
        /// </summary>
        Sr700,
        /// <summary>
        /// 思谋扫码枪
        /// </summary>
        SmartMore,
        /// <summary>
        /// USB
        /// </summary>
        USB,
        /// <summary>
        /// CCD
        /// </summary>
        CCD,
        /// <summary>
        /// 海康ID2016M
        /// </summary>
        HK_ID2016M,
        /// <summary>
        /// 奥普特IDIDB1
        /// </summary>
        OPT_IDB1,
         /// <summary>
         /// 基恩士SR710 网口通讯
          /// </summary>
        Sr710,
    }
}
