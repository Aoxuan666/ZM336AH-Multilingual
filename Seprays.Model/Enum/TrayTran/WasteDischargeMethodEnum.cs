using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Seprays.Apparatus;

namespace Seprays.Model.Enum.TrayTran
{
    /// <summary>
    /// 出废料方式
    /// </summary>
    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum WasteDischargeMethodEnum : int
    {
        /// <summary>
        /// 皮带
        /// </summary>
        [Description("皮带")]
        BELT = 0,
        /// <summary>
        /// 固定位置
        /// </summary>
        [Description("固定位置")]
        FIXED_POS = 1,
        /// <summary>
        /// 固定位置不动平台
        /// </summary>
        [Description("固定位置无平台")]
        FIXED_POS_NOT_PLAT = 2,
    }
}
