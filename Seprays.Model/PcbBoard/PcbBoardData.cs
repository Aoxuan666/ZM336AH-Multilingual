using Seprays.Model.Enum;
using Seprays.Model.Enum.PcbBoard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model.PcbBoard
{
    /// <summary>
    /// 分板机整板数据模型
    /// </summary>
    public class PcbBoardData
    {
        /// <summary>
        /// 本块PCB板 ID (自增，每次重新开始作业重置序号，从1开始)
        /// </summary>
        public int PcbID { get; set; } = 0;

        /// <summary>
        /// 加工本块PCB板的平台
        /// </summary>
        public PlatformsType PlatformsType { get; set; } = PlatformsType.NONE;

        /// <summary>
        /// 本块PCB板 是否是整板(true表示整板，false表示子板)
        /// </summary>
        public bool IsWholePanel { get; set; } = true;

        /// <summary>
        /// 本块PCB板 条码
        /// </summary>
        public string PcbBarcode { get; set; } = "None";

        /// <summary>
        /// 本块PCB板 索引(从0开始)
        /// </summary>
        public int PcbIndex { get; set; } = -1;

        /// <summary>
        /// 本块PCB板 MES序号(从1开始)
        /// </summary>
        public int PcbSerialNumber_Mes { get; set; } = -1;

        /// <summary>
        /// 本块PCB板 MES缺陷状态
        /// </summary>
        public PcbBoardStatus PcbDefectStatus_Mes { get; set; } = PcbBoardStatus.NONE;

        /// <summary>
        /// 本块PCB板 检测缺陷状态
        /// </summary>
        public PcbBoardStatus PcbSerialNumber_Inspection { get; set; } = PcbBoardStatus.NONE;

        /// <summary>
        /// 本块PCB板 子板信息集合
        /// </summary>
        public List<PcbBoardData> SubPanels { get; set; } = null;


        /// <summary>
        /// 当前产品状态_分板机
        /// </summary>
        public SeparatorProductState CurrentState = SeparatorProductState.NONE;

        #region 产品状态时间

        #region 入料

        /// <summary>
        /// 入料开始时间
        /// </summary>
        public DateTime BeginLoadingTime = new DateTime();

        /// <summary>
        /// 入料结束时间
        /// </summary>
        public DateTime EndLoadingTime = new DateTime();

        #endregion

        #region 待取料

        /// <summary>
        /// 待取料开始时间
        /// </summary>
        public DateTime BeginWaitingPickTime = new DateTime();

        /// <summary>
        /// 待取料结束时间
        /// </summary>
        public DateTime EndWaitingPickTime = new DateTime();

        #endregion

        #region 取料

        /// <summary>
        /// 取料开始时间
        /// </summary>
        public DateTime BeginPickingTime = new DateTime();

        /// <summary>
        /// 取料结束时间
        /// </summary>
        public DateTime EndPickingTime = new DateTime();

        #endregion

        #region 入料待置料

        /// <summary>
        /// 入料待置料开始时间
        /// </summary>
        public DateTime BeginLoadingWaitPlaceTime = new DateTime();

        /// <summary>
        /// 入料待置料结束时间
        /// </summary>
        public DateTime EndLoadingWaitPlaceTime = new DateTime();

        #endregion

        #region 入料置料

        /// <summary>
        /// 入料置料开始时间
        /// </summary>
        public DateTime BeginLoadingPlacedTime = new DateTime();

        /// <summary>
        /// 入料置料结束时间
        /// </summary>
        public DateTime EndLoadingPlacedTime = new DateTime();

        #endregion

        #region 待切割

        /// <summary>
        /// 待切割开始时间
        /// </summary>
        public DateTime BeginWaitingCutTime = new DateTime();

        /// <summary>
        /// 待切割结束时间
        /// </summary>
        public DateTime EndWaitingCutTime = new DateTime();

        #endregion

        #region 测高

        /// <summary>
        /// 测高开始时间
        /// </summary>
        public DateTime BeginHeightMeasuringTime = new DateTime();

        /// <summary>
        /// 测高结束时间
        /// </summary>
        public DateTime EndHeightMeasuringTime = new DateTime();

        #endregion

        #region 扫码

        /// <summary>
        /// 扫码开始时间
        /// </summary>
        public DateTime BeginScanningBarcodeTime = new DateTime();

        /// <summary>
        /// 扫码结束时间
        /// </summary>
        public DateTime EndScanningBarcodeTime = new DateTime();

        #endregion

        #region 切割

        /// <summary>
        /// 切割开始时间
        /// </summary>
        public DateTime BeginCuttingTime = new DateTime();

        /// <summary>
        /// 切割结束时间
        /// </summary>
        public DateTime EndCuttingTime = new DateTime();

        #endregion

        #region 待出料（切割后）

        /// <summary>
        /// 切割后待出料开始时间
        /// </summary>
        public DateTime BeginWaitingUnloadAfterCutTime = new DateTime();

        /// <summary>
        /// 切割后待出料结束时间
        /// </summary>
        public DateTime EndWaitingUnloadAfterCutTime = new DateTime();

        #endregion

        #region 出料待置料

        /// <summary>
        /// 出料待置料开始时间
        /// </summary>
        public DateTime BeginUnloadWaitPlaceTime = new DateTime();

        /// <summary>
        /// 出料待置料结束时间
        /// </summary>
        public DateTime EndUnloadWaitPlaceTime = new DateTime();

        #endregion

        #region 出料置料

        /// <summary>
        /// 出料置料开始时间
        /// </summary>
        public DateTime BeginUnloadPlacedTime = new DateTime();

        /// <summary>
        /// 出料置料结束时间
        /// </summary>
        public DateTime EndUnloadPlacedTime = new DateTime();

        #endregion

        #region 待出料（置料后）

        /// <summary>
        /// 置料后待出料开始时间
        /// </summary>
        public DateTime BeginWaitingUnloadAfterPlaceTime = new DateTime();

        /// <summary>
        /// 置料后待出料结束时间
        /// </summary>
        public DateTime EndWaitingUnloadAfterPlaceTime = new DateTime();

        #endregion

        #region 出料

        /// <summary>
        /// 出料开始时间
        /// </summary>
        public DateTime BeginUnloadedTime = new DateTime();

        /// <summary>
        /// 出料结束时间
        /// </summary>
        public DateTime EndUnloadedTime = new DateTime();

        #endregion

        #endregion
    }
}
