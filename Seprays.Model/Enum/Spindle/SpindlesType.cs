using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model
{
    /// <summary>
    /// 设备主轴切割类型
    /// </summary>
    public enum SpindlesType
    {
        /// <summary>
        /// 单主轴铣刀式
        /// </summary>
        Cutter,

        /// <summary>
        ///单主轴锯片式
        /// </summary>
        Saw,

        /// <summary>
        /// 双主轴铣刀式
        /// </summary>
        DoubleCutter,

        /// <summary>
        /// 双切割轴铣刀加锯片式
        /// </summary>
        Cutter_Saw,

        /// <summary>
        /// 双主轴锯片
        /// </summary>
        DoubleSaw,
    }
}
