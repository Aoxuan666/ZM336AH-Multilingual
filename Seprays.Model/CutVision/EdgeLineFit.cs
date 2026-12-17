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
    /// 单条直线的拟合结果
    /// </summary>
    public sealed class EdgeLineFit
    {
        /// <summary>
        /// 拟合是否成功
        /// </summary>
        public bool Success;

        /// <summary>
        /// 拟合直线的起点坐标
        /// </summary>
        public PointF P1;

        /// <summary>
        /// 拟合直线的终点坐标
        /// </summary>
        public PointF P2;

        /// <summary>
        /// 直线角度 (弧度)
        /// </summary>
        public double AngleRad;

        /// <summary>
        /// 实际测量到的边缘点集合
        /// </summary>
        public readonly List<PointF> MeasurePoints = new List<PointF>();
    }
}
