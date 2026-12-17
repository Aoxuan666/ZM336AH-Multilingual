using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model.CutVision
{
    [Serializable]
    /// <summary>
    /// 最终的总检测结果
    /// </summary>
    public sealed class EdgeMetrologyResult
    {
        /// <summary>
        /// 整体检测流程是否成功
        /// </summary>
        public bool Success;

        /// <summary>
        /// 运行状态消息或错误提示
        /// </summary>
        public string Message = "";

        /// <summary>
        /// 第一条直线的拟合结果
        /// </summary>
        public EdgeLineFit Line1 = new EdgeLineFit();

        /// <summary>
        /// 第二条直线的拟合结果
        /// </summary>
        public EdgeLineFit Line2 = new EdgeLineFit();

        /// <summary>
        /// 两条直线的角度差 (度)
        /// </summary>
        public double AngleDiffDeg;

        /// <summary>
        /// 测量距离 (像素单位)
        /// </summary>
        public double DistancePx;

        /// <summary>
        /// 测量距离 (毫米单位)
        /// </summary>
        public double DistanceMm;

        /// <summary>
        /// 距离测量线的起点 (用于绘图)
        /// </summary>
        public PointF DistanceFrom;

        /// <summary>
        /// 距离测量线的终点 (用于绘图)
        /// </summary>
        public PointF DistanceTo;

        /// <summary>
        /// 结果图是否保存成功
        /// </summary>
        public bool SaveOk;

        /// <summary>
        /// 结果图保存路径
        /// </summary>
        public string SavePath;
    }
}
