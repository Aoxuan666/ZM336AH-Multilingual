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
    /// 条码上传类型
    /// </summary>
    [Serializable]
    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum BarCodeUpType
    {
        /// <summary>
        /// 逐条上传
        /// </summary>
        [Description("逐条上传")]
        Itemized,
        /// <summary>
        /// 切割完成后统一上传
        /// </summary>
        [Description("统一上传")]
        Unified,
    }
}
