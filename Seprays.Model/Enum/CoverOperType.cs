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
    /// 盖板操作类型
    /// </summary>
    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum CoverOperType : int
    {
        /// <summary>
        /// 无操作
        /// </summary>
        NONE = 0,
        /// <summary>
        /// 盖板关闭
        /// </summary>
        CLOSE_COVER = 1,
        ///// <summary>
        ///// 盖板打开
        ///// </summary>
        //OPEN_COVER = 1,
    }
}
