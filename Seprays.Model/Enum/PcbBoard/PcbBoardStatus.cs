using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model.Enum.PcbBoard
{
    /// <summary>
    /// PCB 板判定状态枚举
    /// </summary>
    public enum PcbBoardStatus
    {
        /// <summary>
        /// 无状态 / 初始状态
        /// </summary>
        [Description("无状态")]
        NONE = 0,

        /// <summary>
        /// OK 板（良品板）
        /// </summary>
        [Description("OK板")]
        OK_BOARD = 1,

        /// <summary>
        /// NG 板（检测/MES 判定不良）
        /// </summary>
        [Description("NG板")]
        NG_BOARD = 2,
        /// <summary>
        /// 叉板
        /// </summary>
        [Description("叉板")]
        X_OUT_BOARD = 3
    }
}
