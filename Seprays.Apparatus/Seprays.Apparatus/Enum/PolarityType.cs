using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Apparatus.Enum
{
    [Serializable]
    /// <summary>
    /// 极性类型
    /// </summary>
    public enum PolarityType
    {
        /// <summary>
        /// 任意极性
        /// </summary>
        AnyPolarity = 0,
        /// <summary>
        /// 黑底白码
        /// </summary>
        WhiteCode = 1,
        /// <summary>
        /// 白底黑码
        /// </summary>
        BlackCode = 2,
    }
}
