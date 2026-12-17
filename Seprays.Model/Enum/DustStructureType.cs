using Seprays.Apparatus;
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
    public enum DustStructureType
    {
        /// <summary>
        /// 单上吸
        /// </summary>
        [Description("单上吸")]
        UP,
        /// <summary>
        /// 上吸切换
        /// </summary>
        [Description("上吸切换")]
        SWITCH_UP,
        /// <summary>        
        /// 下吸尘
        /// </summary>
        [Description("下吸尘")]
        DOWN,
        /// <summary>        
        /// 下吸尘双控
        /// </summary>
        [Description("下吸尘双控")]
        DOWN_DUAL,
        /// <summary>        
        /// 下吸尘泄压
        /// </summary>
        [Description("下吸尘泄压")]
        DOWN_DUAL_RELIEF,
        /// <summary>
        /// 上下同吸
        /// </summary>
        [Description("上下同吸")]
        UP_DOWN,
    }
}
