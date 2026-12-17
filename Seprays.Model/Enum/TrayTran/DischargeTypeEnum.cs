using Seprays.Apparatus;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model.Enum.TrayTran
{
    /// <summary>
    /// 出料形态
    /// </summary>
   [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum DischargeTypeEnum : int
    {
        /// <summary>
        /// 皮带输送一直运行
        /// </summary>
        [Description("皮带输送一直运行")]
        BELT_KEEP_RUN = 0,
        /// <summary>
        /// 皮带输送末端停止
        /// </summary>
        [Description("皮带输送末端停止")]
        BELT_END_STOP = 1,
        /// <summary>
        /// 皮带输送距离
        /// </summary>
        [Description("皮带输送距离")]
        BELT_DISTANCE = 2,
        /// <summary>
        /// 出料皮带对接外部皮带
        /// </summary>
        [Description("出料皮带对接外部皮带")]
        BELT_TO_BELT = 3,
        /// <summary>
        /// 对接外部治具
        /// </summary>
        [Description("对接外部治具")]
        EX_FIXTURE = 4,
        /// <summary>
        /// 对接外部治具*2
        /// </summary>
        [Description("对接外部治具*2")]
        EX_FIXTURE2 = 5,
        /// <summary>
        /// 内部治具对接下游设备
        /// </summary>
        [Description("内部治具对接下游设备")]
        IN_FIXTURE = 6,
        /// <summary>
        /// 内部治具对接下游设备*2
        /// </summary>
        [Description("内部治具对接下游设备*2")]
        IN_FIXTURE2 = 7,
        /// <summary>
        /// 对接外部治具*2 *搬运治具
        /// </summary>
        [Description("对接外部治具*2 *搬运治具")]
        EX_FIXTURE2_TRANSPORT = 8,
        /// <summary>
        /// 出料皮带对接外部信号
        /// </summary>
        [Description("出料皮带对接外部信号")]
        BELT_TO_Signal = 9,
        /// <summary>
        /// 出料轨道对接外部轨道
        /// </summary>
        [Description("出料轨道对接外部轨道")]
        TRACK_TO_TRACK = 10,
        /// <summary>
        /// 单气缸治具出料
        /// </summary>
        [Description("单气缸治具出料")]
        Single_Cylinder_Fixture =11,
        /// <summary>
        /// 出料中间感应器防呆手动NG手动拿料
        /// </summary>
        [Description("出料中间感应器NG手动拿料")]
        TRACK_NG_HANDPICKUP = 12,

        /// <summary>
        /// 皮带输送末端停止手动出料
        /// </summary>
        [Description("皮带输送末端停止手动出料")]
        BELT_END_STOP_HAND = 13,

    }
}
