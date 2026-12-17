using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Palletize
{
    public enum PalletizeEventType
    {
        /// <summary>
        /// 移载日志
        /// </summary>
        PALLETIZE_LOG,
        /// <summary>
        /// 开启报警
        /// </summary>
        OPEN_BUZZER,
        /// <summary>
        /// 关闭报警
        /// </summary>
        CLOSE_BUZZER,
        /// <summary>
        /// 入料取料异常
        /// </summary>
        TASKIN_FAIL,
        /// <summary>
        /// 出料取料异常
        /// </summary>
        MATERIALTAKE_FAIL,
        /// <summary>
        /// 出料取料异常检查
        /// </summary>
        MATERIALTAKE_FAIL_CHECK,
        /// <summary>
        ///入料置料置板侦测触发
        /// </summary>
        MATERIAL_PLATEDETEC,
        /// <summary>
        /// 入料取料置板侦测触发
        /// </summary>
        FEED_PLATEDETEC,
        /// <summary>
        /// 入料置料真空异常
        /// </summary>
        MATERIAL_VACUUM_FAIL,
        /// <summary>
        /// 出料放料真空异常
        /// </summary>
        MATERIALTAKE_VACUUM_FAIL,
        /// <summary>
        /// 出料异常
        /// </summary>
        DISCHARGE_FAIL,
        /// <summary>
        /// 出料轨道卡板
        /// </summary>
       Discharge_Track_TimeOut_Failed,
        /// <summary>
        /// 底层回流轨道入料卡板
        /// </summary>
        Reflux_TrackIN_TimeOut_Failed,
        /// <summary>
        /// 底层回流轨道入料连板
        /// </summary>
        Reflux_TrackIN_Failed,
        /// <summary>
        /// 底层回流轨道出料卡板
        /// </summary>
        Reflux_TrackOut_Failed,
        /// <summary>
        /// 平台置料有料检测
        /// </summary>
        MATERIALTAKE_PLAT_CHECK,
        /// <summary>
        /// 平台置料检测
        /// </summary>
        MATERIALTAKE_CHECK,
        /// <summary>
        /// 平台置料检测(平台感应器检测)
        /// </summary>
        MATERIALTAKE_CHECK_BY_DETECTOR,
        /// <summary>
        /// 移载模块
        /// </summary>
        Palletize_Scan,
        /// <summary>
        /// 移栽切割检测
        /// </summary>
        Palletize_VisionChk,

        /// <summary>
        /// 移栽切割检测结果
        /// </summary>
        Palletize_VisionChkRst,

        /// <summary>
        /// 移栽NG料盒满了
        /// </summary>
        Palletize_NGBoxFull,

        /// <summary>
        /// 移栽出料取料和放料吸嘴编号不匹配
        /// </summary>
        Palletize_NoMatch,

    }
}
