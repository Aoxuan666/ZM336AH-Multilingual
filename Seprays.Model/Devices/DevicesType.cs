using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model
{
    /// <summary>
    /// 设备类型
    /// </summary>
    public enum DevicesType
    {
        /// <summary>
        /// 离线-单主轴-双平台-铣刀
        /// </summary>
        ZM300N = 0,
        /// <summary>
        /// 离线-双平台-铣刀锯片一体机
        /// </summary>
        ZM300H = 1,
        /// <summary>
        /// 离线-单主轴-双平台-锯片
        /// </summary>
        ZM300SV = 2,
        /// <summary>
        /// 在线-单主轴-单平台-铣刀
        /// </summary>
        ZM360AT = 3,
        /// <summary>
        /// 在线-单主轴-双平台-铣刀
        /// </summary>
        ZM336AT = 4,
        /// <summary>
        /// 在线-双主轴-双平台-铣刀
        /// </summary>
        ZM336AD = 5,
        /// <summary>
        /// 离线-双主轴-双平台-铣刀
        /// </summary>
        ZM300ND = 6,
        /// <summary>
        /// 分板摆盘一体机
        /// </summary>
        ZM400APT = 7,
        /// <summary>
        /// 在线-单主轴-双平台-锯片
        /// </summary>
        ZM336ASV = 8,
        /// <summary>
        /// 在线-单主轴-双平台-双移载-铣刀锯片一体机
        /// </summary>
        ZM340AH = 9,
        /// <summary>
        /// 336系列在线铣锯一体机
        /// </summary>
        ZM336AH=10,
        /// <summary>
        /// 单台板大平台
        /// </summary>
        ZM310L = 11,
        /// <summary>
        /// 330系列在线-单主轴-双平台-铣刀-双夹爪
        /// </summary>
        ZM330AT = 12,
        /// <summary>
        /// 330系列在线-单主轴-双平台-铣刀-双夹爪
        /// </summary>
        ZM330AD = 13,
    }
}
