using Seprays.Apparatus;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model.Enum
{
    /// <summary>
    /// 设备流向
    /// </summary>
    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum FlowType
    {
        /// <summary>
        /// 左进右出
        /// </summary>
        [Description("左进右出")]
        Left_To_Right,
        /// <summary>
        /// 右进左出
        /// </summary>
        [Description("右进左出")]
        Right_To_Left,

    }
}
