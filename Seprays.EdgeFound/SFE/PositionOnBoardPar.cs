using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tools;
namespace Seprays.EdgeFound
{
    [Serializable]
    /// <summary>
    /// 板边定位参数
    /// </summary>
    public sealed class PositionOnBoardPar
    {
        /// <summary>
        /// 第一个检测区域的设置
        /// </summary>
        public EdgeRoiSettingA LineARoi = new EdgeRoiSettingA();

        /// <summary>
        /// 第二个检测区域的设置
        /// </summary>
        public EdgeRoiSettingA LineBRoi = new EdgeRoiSettingA();
        public PositionOnBoardPar Clone( )
        {
            if (this == null) return null;
            return new PositionOnBoardPar
            {
                LineARoi = CloneObject.DeepCopy(this.LineARoi),
                LineBRoi = CloneObject.DeepCopy(this.LineBRoi)
            };
        }

        public PositionOnBoardPar()
        {
            LineARoi.ThresholdLow = 20; LineBRoi.ThresholdLow = 20;
            LineARoi.ThresholdHigh = 255; LineBRoi.ThresholdHigh = 255;
           ; LineARoi.SearchDirection = EdgeSearchDirectionA.Up; LineBRoi.SearchDirection = EdgeSearchDirectionA.Up;


        }
    }

    /// <summary>
    /// 最终的总检测结果
    /// </summary>
    public sealed class PositionOnBoardResult
    {
        /// <summary>
        /// 整体检测流程是否成功
        /// </summary>
        public bool Success;

        /// <summary>
        /// 运行状态消息或错误提示
        /// </summary>
        public string ErrMessage = "";

        /// <summary>
        /// 第一条直线的拟合结果
        /// </summary>
        public EdgeLineFitA LineA = new EdgeLineFitA();

        /// <summary>
        /// 第二条直线的拟合结果
        /// </summary>
        public EdgeLineFitA LineB = new EdgeLineFitA();

        /// <summary>
        /// 两条直线的交点
        /// </summary>
        public PointF LineCross;

        /// <summary>
        /// 测量距离 (像素单位)
        /// </summary>
        public double DistancePx;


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
