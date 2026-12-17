using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Cutting
{

    /// <summary>
    /// 切割模式
    /// </summary>
    public enum CutModel
    {
        /// <summary>
        /// 并行测试
        /// </summary>
        Parallel,

        /// <summary>
        /// 轮流测试
        /// </summary>
        Rotate,

        /// <summary>
        /// 二合一单平台
        /// </summary>
        SinglePlat
    }

}
