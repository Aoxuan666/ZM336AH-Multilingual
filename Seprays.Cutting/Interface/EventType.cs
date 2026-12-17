using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Cutting.Interface
{
    public enum EventType
    {
       
        /// <summary>
        /// 换刀查找mark点
        /// </summary>
        FINDMARK =0,

        /// <summary>
        /// 切割完成
        /// </summary>
        COMPLETED = 11000,

        /// <summary>
        /// 刷新界面切割档案当前切割笔画
        /// </summary>
        REFRESH_POS= 11001,

        /// <summary>
        /// 刷新检视界面对应切割笔画
        /// </summary>
        PATHVIEW = 11002,

        /// <summary>
        /// 刷新检视界面对应切割MARK点
        /// </summary>
        PATHVIEW_MARK = 11003,

        /// <summary>
        /// 查找mark点
        /// </summary>
        VERIFYMARK = 11004,

        /// <summary>
        /// 自动换刀
        /// </summary>
        AUTO= 11005,

        /// <summary>
        /// 提示换刀
        /// </summary>
        TIPS=11006,

        /// <summary>
        /// 换刀失败
        /// </summary>
        CHANGEL_FAIL = 11007,

        /// <summary>
        /// 检查刀具
        /// </summary>
        CHECK_CUT= 11010,

        /// <summary>
        /// 手动换刀
        /// </summary>
        MANUAL= 11011,

        /// <summary>
        /// 直径检测成功
        /// </summary>
        DIAMETER_SUCCESS = 11012,

        /// <summary>
        /// 直径检测失败
        /// </summary>
          DIAMETER_FAIL=11013,

        /// <summary>
        /// 长度检测失败
        /// </summary>
        CUTLENGTH_FAIL =11014,
        /// <summary>
        /// 打开报警声
        /// </summary>
        OPEN_BUZZER=11015,
        /// <summary>
        /// 关闭报警声
        /// </summary>
        CLOSE_BUZZER =11016,

        /// <summary>
        /// 出料取料异常
        /// </summary>
        MATERIALTAKE_FAIL,
        /// <summary>
        /// 出料取料异常检查
        /// </summary>
        MATERIALTAKE_FAIL_CHECK,

        /// <summary>
        /// 左边直径检测失败
        /// </summary>
        L_DIAMETER_FAIL = 11017,

        /// <summary>
        /// 右边直径检测失败
        /// </summary>
        R_DIAMETER_FAIL = 11018,

        /// <summary>
        /// 左避让状态通知 开启
        /// </summary>
        L_AVOIDANCE_TRUE = 11019,
        /// <summary>
        /// 左避让状态通知 结束
        /// </summary>
        L_AVOIDANCE_FALSE = 11020,
        /// <summary>
        /// 右避让状态通知 开启
        /// </summary>
        R_AVOIDANCE_TRUE = 11021,
        /// <summary>
        /// 右避让状态通知 结束
        /// </summary>
        R_AVOIDANCE_FALSE = 11022,
        /// <summary>
        /// 查找mark点避让开始
        /// </summary>
        VERIFYMARK_START = 11023,

        /// <summary>
        /// 查找mark点避让结束
        /// </summary>
        VERIFYMARK_End = 11024,

        /// <summary>
        /// 条码上传处理
        /// </summary>
        BarCode_UpType = 11025,
        /// <summary>
        /// 查找mark点失败
        /// </summary>
        VERIFYMARK_FAIL = 11026,

        /// <summary>
        /// 切割检测
        /// </summary>
        VisionCut = 11027,
       
        /// <summary>
        /// 普通日志
        /// </summary>
        INFO_LOG = 11028,
        //20260525
        /// <summary>
        /// 寻边补偿
        /// </summary>
        EdgeOffset = 11029,

        /// <summary>
        /// 铣刀无法丢弃
        /// </summary>
        Cutter_CutterDiscard_Failed = 11030,

       

    }

    public enum CutFailType
    {
        /// <summary>
        /// mark点识别失败
        /// </summary>
        VERIFYMARK_FAIL,

        /// <summary>
        /// 切割检测失败
        /// </summary>
        VisionCut_FAIL,

    }
}
