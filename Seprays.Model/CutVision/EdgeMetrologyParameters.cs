using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model.CutVision
{
    [Serializable]
    /// <summary>
    /// 全局参数 (包含标定参数)
    /// </summary>
    public sealed class EdgeMetrologyParameters
    {
        /// <summary>
        /// 像元尺寸 (um)
        /// </summary>
        public double PixelSizeUm = 3.45;

        /// <summary>
        /// 镜头放大倍率
        /// </summary>
        public double Magnification = 0.246;

        /// <summary>
        /// 将像素距离转换为毫米距离
        /// </summary>
        public double PxToMm(double px)
        {
            return px * PixelSizeUm / 1000.0 / Magnification;
        }
    }
}
