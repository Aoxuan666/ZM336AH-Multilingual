using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model.CutVision
{
    [Serializable]
    /// <summary>
    /// 边缘搜索方向枚举
    /// </summary>
    public enum EdgeSearchDirection
    {
        /// <summary>
        /// 向下搜索
        /// </summary>
        Down = 0,

        /// <summary>
        /// 向上搜索
        /// </summary>
        Up = 1,

        /// <summary>
        /// 向右搜索
        /// </summary>
        Right = 2,

        /// <summary>
        /// 向左搜索
        /// </summary>
        Left = 3
    }
}
