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
    /// mark点类型
    /// </summary>
    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum MarkSearchType
    {
        /// <summary>
        /// 寻边
        /// </summary>
        [Description("寻边")]
        FinfBoard,
        /// <summary>
        /// 模板匹配
        /// </summary>
        [Description("模板匹配")]
        Template,
        /// <summary>
        /// 模板匹配+找圆
        /// </summary>
        [Description("模板匹配+找圆")]
        Template_Circle,

             /// <summary>
             /// 模板匹配+带掩膜
             /// </summary>
        [Description("模板匹配+掩膜")]
        Template_Mask

    }
}
