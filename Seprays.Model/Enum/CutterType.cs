using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model
{
    /// <summary>
    /// 换刀类型
    /// </summary>
    public enum  CutterType
    {
        /// <summary>
        /// 铣刀
        /// </summary>
        Milling=0,
        /// <summary>
        /// 锯片
        /// </summary>
        Saw=1,
        /// <summary>
        /// 激光
        /// </summary>
        Laser,
        /// <summary>
        /// 铣刀锯片同时更换
        /// </summary>
        Cutter_Saw,
    }
}
