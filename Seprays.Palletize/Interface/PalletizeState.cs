using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Palletize
{

    /// <summary>
    /// 移载信号状态
    /// </summary>
    public enum PalletizeSignalState
    {
        /// <summary>
        /// 空闲
        /// </summary>
        [Description("空闲")]
        IDEL,
        /// <summary>
        /// 运行中
        /// </summary>
        [Description("运行中")]
        RUN,
        /// <summary>
        /// 开始清料
        /// </summary>
        [Description("开始清料")]
        PCB_TASK_CLEAN,
        /// <summary>
        /// 清料完成
        /// </summary>
        [Description("清料完成")]
        PCB_TASK_CLEAN_COMPLETED,

        /// <summary>
        /// 切割检测
        /// </summary>
        [Description("切割检测中")]
        PCB_TASK_VISION_CHECK,


    }
    /// <summary>
    /// 入料任务状态
    /// </summary>
    public enum FeedState
    {
        /// <summary>
        /// 空闲
        /// </summary>
        [Description("空闲")]
        IDEL,
        /// <summary>
        ///入料取料
        /// </summary>
        [Description("入料中")]
        PCB_FEEDING,
        /// <summary>
        /// 入料完成
        /// </summary>
        [Description("入料完成")]
        PCB_FEED_COMPLETE,
    }

    /// <summary>
    /// 出料轨道任务状态
    /// </summary>
    public enum DischargeState
    {
        /// <summary>
        /// 空闲
        /// </summary>
        [Description("空闲")]
        IDEL,

        /// <summary>
        /// 出料中
        /// </summary>
        [Description("出料中")]
        PCB_OUT,
        /// <summary>
        /// 出料完成
        /// </summary>
        [Description("出料完成")]
        PCB_OUT_COMPLETE,

        /// <summary>
        /// 下游出料中
        /// </summary>
        [Description("下游出料中")]
        DOWN_PCB_OUT,
        /// <summary>
        /// 下游出料完成
        /// </summary>
        [Description("下游出料完成")]
        DOWN_PCB_OUT_COMPLETE,
        /// <summary>
        /// 下游出料完成
        /// </summary>
        [Description("下游出料有料")]
        DOWN_PCB_OUT_HAVEPROD,
    }

    /// <summary>
    /// 移载入料任务状态
    /// </summary>
    public enum PalletizeFeedState
    {
        /// <summary>
        /// 空闲
        /// </summary>
        [Description("空闲")]
        IDEL,
        /// <summary>
        ///入料取料
        /// </summary>
        [Description("入料取料")]
        PCB_TASK_IN,
        /// <summary>
        /// 入料取料完成
        /// </summary>
        [Description("入料取料完成")]
        PCB_TASK_IN_COMPLETE,

        /// <summary>
        ///入料置料
        /// </summary>
        [Description("入料置料")]
        PCB_TASK_MATERIAL_PLACEMENT,
        /// <summary>
        /// 入料置料完成
        /// </summary>
        [Description("入料置料完成")]
        PCB_TASK_MATERIAL_PLACEMENT_COMPLETE,






        /// <summary>
        /// 未知状态
        /// </summary>
        [Description("未知状态")]
        UNKNOW,
    }

    /// <summary>
    /// 移载出料任务状态
    /// </summary>
    public enum PalletizeDischargeState
    {
        /// <summary>
        /// 空闲
        /// </summary>
        [Description("空闲")]
        IDEL,

        /// <summary>
        /// 出料取料
        /// </summary>
        [Description("出料取料")]
        PCB_TASK_MATERIAL,
        /// <summary>
        /// 出料取料完成
        /// </summary>
        [Description("出料取料完成")]
        PCB_TASK_MATERIAL_COMPLETE,
        /// <summary>
        /// 出料
        /// </summary>
        [Description("出料")]
        PCB_TASK_OUT,
        /// <summary>
        /// 出料完成
        /// </summary>
        [Description("出料完成")]
        PCB_TASK_OUT_COMPLETE,

        /// <summary>
        /// 移栽出料完成但还吸附有料
        /// </summary>
        [Description("移栽出料完成但还吸附有料")]
        PCB_TASK_OUT_COMPLETEING,

        /// <summary>
        /// 未知状态
        /// </summary>
        [Description("未知状态")]
        UNKNOW,
    }




    //切割平台取料任务
    public enum PlatState
    {
        /// <summary>
        /// 空闲
        /// </summary>
        [Description("空闲")]
        IDEL,
        /// <summary>
        ///入料置料
        /// </summary>
        [Description("入料置料")]
        PCB_TASK_MATERIAL_PLACEMENT,
        /// <summary>
        /// 入料置料完成
        /// </summary>
        [Description("入料置料完成")]
        PCB_TASK_MATERIAL_PLACEMENT_COMPLETE,
        /// <summary>
        ///出料取料
        /// </summary>
        [Description("出料取料")]
        PCB_TASK_PLAT_OUT,
        /// <summary>
        /// 出料取料完成
        /// </summary>
        [Description("出料取料完成")]
        PCB_TASK_PLAT_OUT_COMPLETE,
    }
    /// <summary>
    /// 中转治具状态
    /// </summary>
    public enum TransportState
    {
        /// <summary>
        /// 初始状态
        /// </summary>
        [Description("初始状态")]
        FIX_IDEL,
        /// <summary>
        /// 治具中转中
        /// </summary>
        [Description("治具中转中")]
        FIX_TRANSPORT,

        /// <summary>
        /// 治具中转完成
        /// </summary>
        [Description("治具中转完成")]
        FIX_TRANSPORT_COMPLETED,
    }


    /// <summary>
    /// 回流轨道任务状态
    /// </summary>
    public enum RefluxState
    {
        /// <summary>
        /// 空闲
        /// </summary>
        [Description("空闲")]
        IDEL,
        /// <summary>
        ///轨道入料
        /// </summary>
        [Description("轨道入料")]
        FIXTURE_FEEDING,
        /// <summary>
        /// 轨道入料完成
        /// </summary>
        [Description("轨道入料完成")]
        FIXTURE_FEED_COMPLETE,

        /// <summary>
        /// 轨道出料
        /// </summary>
        [Description("轨道出料")]
        FIXTURE_OUT,
    }

    /// <summary>
    /// 连续入料模式（KeepFeed）轨道双板内部子状态
    /// </summary>
    public enum KeepFeedStage
    {
        /// <summary>
        /// 轨道空载（0 块板）
        /// </summary>
        EMPTY = 0,
        /// <summary>
        /// 正在输送第 1 块板至工位 1（取料位）
        /// </summary>
        FEEDING_BOARD1 = 1,
        /// <summary>
        /// 第 1 块板已在工位 1 就绪（未靠板，阻挡气缸已打开，等待移载取料或上游送入第 2 块板）
        /// </summary>
        BOARD1_READY = 2,
        /// <summary>
        /// 工位 1 有第 1 块板，正在入第 2 块板至工位 2（阻挡位）；可随时被移载抢占中断
        /// </summary>
        FEEDING_BOARD2 = 3,
        /// <summary>
        /// 第 2 块板入料中途被移载取料中断，等待取料结束后继续输送至工位 1
        /// </summary>
        BOARD2_INTERRUPTED = 4,
        /// <summary>
        /// 轨道满载（2 块板：工位 1 + 工位 2 均到位，已关闭上游要料信号）
        /// </summary>
        TWO_BOARDS_FULL = 5,
        /// <summary>
        /// 第 1 块板已被取走，阻挡气缸已放行，正在将工位 2 缓存板前移至工位 1
        /// </summary>
        SHIFTING_BOARD2_TO_1 = 6,
        /// <summary>
        /// 入料或取料故障挂起态（停皮带、关要料、松靠板、放阻挡；须人工清板并经恢复校验后解除）
        /// </summary>
        FAULT = 7
    }

}
