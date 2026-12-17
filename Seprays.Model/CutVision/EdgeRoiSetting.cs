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
    /// 单个 ROI 的完整设置 (包含区域、方向、卡尺及预处理参数)
    /// </summary>
    public sealed class EdgeRoiSetting
    {
        /// <summary>
        /// ROI 矩形区域
        /// </summary>
        public RectangleF Roi;

        /// <summary>
        /// 边缘搜索方向
        /// </summary>
        public EdgeSearchDirection SearchDirection = EdgeSearchDirection.Down;

        /// <summary>
        /// 对应的卡尺算法参数
        /// </summary>
        public CaliperParameters Caliper = new CaliperParameters();

        // ======= 独立的预处理参数 =======

        /// <summary>
        /// 预处理：灰度阈值下限
        /// </summary>
        public int ThresholdLow = 150;

        /// <summary>
        /// 预处理：灰度阈值上限
        /// </summary>
        public int ThresholdHigh = 255;

        /// <summary>
        /// 是否启用二值化后的形态学去噪
        /// </summary>
        public bool EnableBinaryDenoise = true;

        /// <summary>
        /// 去噪：最小连通域面积 (小于此面积的区域将被剔除)
        /// </summary>
        public double MinArea = 120;

        /// <summary>
        /// 去噪：开运算半径 (用于去除毛刺)
        /// </summary>
        public double OpenRadius = 1.5;

        /// <summary>
        /// 去噪：闭运算半径 (用于填补细小缝隙)
        /// </summary>
        public double CloseRadius = 0.0;

        /// <summary>
        /// 去噪：是否填充区域内部孔洞
        /// </summary>
        public bool FillHoles = true;

        /// <summary>
        /// 校验 ROI 是否有效 (宽和高是否大于最小限制)
        /// </summary>
        public bool IsValid
        {
            get
            {
                return Roi.Width >= 3 && Roi.Height >= 3;
            }
        }
    }
}
