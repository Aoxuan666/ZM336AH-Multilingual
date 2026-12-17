using Seprays.Apparatus;
using Seprays.Model.Language;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model
{
    /// <summary>
    /// 吸尘方式
    /// </summary>
    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    [Serializable]
    public enum DustType
    {
        /// <summary>
        /// 上吸尘
        /// </summary>
        [Description("上吸尘")]
        UP,
        /// <summary>
        /// 下吸尘
        /// </summary>
        [Description("下吸尘")]
        DOWN,
        /// <summary>
        /// 上下同吸
        /// </summary>
        [Description("上下同吸")]
        UP_DOWN,
    }
}
