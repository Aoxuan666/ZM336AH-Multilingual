using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model
{
    /// <summary>
    /// 设备状态
    /// </summary>
    public enum MachineState
    {
        /// <summary>
        /// 未复归
        /// </summary>
        [Description("未复归")]
        IDEL =0,

        /// <summary>
        /// 运行中
        /// </summary>
        [Description("运行中")]
        RUN =1,

        /// <summary>
        /// 待命中
        /// </summary>
        [Description("待命中")]
        STANDBY =2,

        /// <summary>
        /// 暂停
        /// </summary>
        [Description("设备暂停中")]
        PAUSE =3,

        /// <summary>
        ///急停
        /// </summary>
        [Description("急停")]
        EMERG =4,

        /// <summary>
        /// 操作中
        /// </summary>
        [Description("操作中")]
        OPERATE =5,

        /// <summary>
        /// 复归中
        /// </summary>
        [Description("复归中")]
        HOME =6,

        /// <summary>
        /// 设备异常
        /// </summary>
        [Description("设备异常")]
        ERROR = 7,

        /// <summary>
        /// 正在停止中
        /// </summary>
        [Description("正在停止中")]
        STOPPING =8,

        /// <summary>
        /// 停止完成
        /// </summary>
        [Description("停止完成")]
        STOPPED =9,

        /// <summary>
        /// 复归失败
        /// </summary>
        [Description("复归失败")]
        HOMEFAIL = 10,

        /// <summary>
        /// 运行启动中
        /// </summary>
        [Description("运行启动中")]
        STARTING = 11,
    }
}
