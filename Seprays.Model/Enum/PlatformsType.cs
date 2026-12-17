using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model.Enum
{
    /// <summary>
    /// 当前使用平台种类枚举 — 分板机
    /// </summary>
    public enum PlatformsType
    {
        /// <summary>
        /// 无
        /// </summary>
        [Description("无")]
        NONE = 0,
        /// <summary>
        /// 左平台
        /// </summary>
        [Description("左平台")]
        PLATFORM_LEFT = 1,
        /// <summary>
        /// 右平台
        /// </summary>
        [Description("右治具平台")]
        PLATFORM_RIGHT = 2,
    }
}
