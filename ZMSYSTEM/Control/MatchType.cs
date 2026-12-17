using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZMSYSTEM.Control
{
    public enum MatchType
    {
        /// <summary>
        /// 不做任何限制
        /// </summary>
        Non = 0,
        /// <summary>
        /// 非零正整数
        /// </summary>
        NonZeroInt ,
        /// <summary>
        /// 浮点数
        /// </summary>
        Float,
        /// <summary>
        /// 指定小数点长度的浮点数
        /// </summary>
        FloatLength,
    }
}
