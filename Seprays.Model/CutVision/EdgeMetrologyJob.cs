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
    /// 测量任务作业对象 
    /// </summary>
    public sealed class EdgeMetrologyJob
    {
        /// <summary>
        /// 模型ID
        /// </summary>
        public string JobId { get; set; } = string.Empty;

        public PointF VisionPoint { get; set; }
        /// <summary>
        /// 全局参数 (主要是标定)
        /// </summary>
        public EdgeMetrologyParameters Global = new EdgeMetrologyParameters();

        /// <summary>
        /// 第一个检测区域的设置
        /// </summary>
        public EdgeRoiSetting Roi1 = new EdgeRoiSetting();

        /// <summary>
        /// 第二个检测区域的设置
        /// </summary>
        public EdgeRoiSetting Roi2 = new EdgeRoiSetting();
    }
     public static class JobCloneExt
    {
        public static EdgeMetrologyJob DeepClone(this EdgeMetrologyJob s)
        {
            if (s == null) return null;

            return new EdgeMetrologyJob
            {
                VisionPoint = s.VisionPoint,
                JobId = s.JobId,
                Global = new EdgeMetrologyParameters
                {
                    PixelSizeUm = s.Global.PixelSizeUm,
                    Magnification = s.Global.Magnification
                },
                Roi1 = CloneRoi(s.Roi1),
                Roi2 = CloneRoi(s.Roi2)
            };
        }

        private static EdgeRoiSetting CloneRoi(EdgeRoiSetting r)
        {
            if (r == null) return new EdgeRoiSetting();

            return new EdgeRoiSetting
            {
                //MaxHoleArea = r.MaxHoleArea,
                Roi = r.Roi,
                SearchDirection = r.SearchDirection,

                ThresholdLow = r.ThresholdLow,
                ThresholdHigh = r.ThresholdHigh,
                EnableBinaryDenoise = r.EnableBinaryDenoise,
                MinArea = r.MinArea,
                OpenRadius = r.OpenRadius,
                CloseRadius = r.CloseRadius,
                FillHoles = r.FillHoles,

                Caliper = new CaliperParameters
                {
                    NumMeasures = r.Caliper.NumMeasures,
                    MeasureLength = r.Caliper.MeasureLength,
                    MeasureWidth = r.Caliper.MeasureWidth,
                    Sigma = r.Caliper.Sigma,
                    Threshold = r.Caliper.Threshold,
                    MeasureInterpolation = r.Caliper.MeasureInterpolation,
                    MeasureSelect = r.Caliper.MeasureSelect,
                    Transition = r.Caliper.Transition
                }
            };
        }
    }
}
