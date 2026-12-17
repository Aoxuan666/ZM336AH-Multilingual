using Seprays.Apparatus;
using Seprays.Model.Language;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model.Enum.Laser
{

    /// <summary>
    /// 激光测高传感器读取方式
    /// </summary>
    [Serializable]
    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum LaserType
    {
        /// <summary>
        /// 运动控制卡
        /// </summary>
        [Description("运动控制卡")]
        [DescriptionEn("Motion Card")]
        Motion_Card = 0,
        /// <summary>
        /// 中盛模拟量
        /// </summary>
        [Description("中盛模拟量")]
        [DescriptionEn("ZS Modbus")]
        ZS_Modbus = 1,
    }
}
