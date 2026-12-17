using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

 namespace Tools
{


    [Serializable]
    /// <summary>
    /// 卡尺工具参数配置类
    /// </summary>
    public sealed class CaliperParametersA
    {
        /// <summary>
        /// 测量扫描线的数量
        /// </summary>
        public int NumMeasures = 30;

        /// <summary>
        /// 卡尺长度 (垂直于边缘方向的长度)
        /// </summary>
        public double MeasureLength = 30;

        /// <summary>
        /// 卡尺宽度 (平行于边缘方向的宽度)
        /// </summary>
        public double MeasureWidth = 5;

        /// <summary>
        /// 高斯平滑系数 (用于边缘滤波)
        /// </summary>
        public double Sigma = 1.0;

        /// <summary>
        /// 边缘幅度阈值
        /// </summary>
        public double Threshold = 20.0;

        /// <summary>
        /// 插值方式 (如: bicubic, bilinear)
        /// </summary>
        public string MeasureInterpolation = "bicubic";

        /// <summary>
        /// 边缘筛选模式 (first, last, all)
        /// </summary>
        public string MeasureSelect = "first";

        /// <summary>
        /// 边缘极性 (positive: 黑->白, negative: 白->黑, all: 任意)
        /// </summary>
        public string Transition = "negative";
    }
    public enum EdgeSearchDirectionA
    {
        /// <summary>
        /// 向下搜索
        /// </summary>
        Down = 0,

        /// <summary>
        /// 向上搜索
        /// </summary>
        Up = 1,

        /// <summary>
        /// 向右搜索
        /// </summary>
        Right = 2,

        /// <summary>
        /// 向左搜索
        /// </summary>
        Left = 3
    }


}
