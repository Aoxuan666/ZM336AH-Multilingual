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
    ///招贤工具参数配置类
    /// </summary>
    public sealed class EdgeFindParameters
    {
      


        /// <summary>
        /// 测量扫描线的数量
        /// </summary>
        public int NumMeasures = 30;

        /// <summary>
        /// 卡尺长度 (垂直于边缘方向的长度)
        /// </summary>
        public double MeasureHeight = 30;

        /// <summary>
        /// 卡尺宽度 (平行于边缘方向的宽度)
        /// </summary>
        public double MeasureWidth = 30;

        /// <summary>
        /// 高斯平滑系数 (用于边缘滤波)
        /// </summary>
        public double Sigma = 1.0;

        /// <summary>
        /// 边缘幅度阈值
        /// </summary>
        public int Threshold = 100;



        /// <summary>
        /// 边缘筛选模式 (first, last, all)
        /// </summary>
        public string MeasureSelect = "first";

        /// <summary>
        /// 边缘极性 (positive: 黑->白, negative: 白->黑, all: 任意)
        /// </summary>
        public string Transition = "positive";

        public int SearchDirection = -1;
        public EdgeFindParameters Clone()
        {
            if (this == null) return null;
            return (EdgeFindParameters)this.MemberwiseClone();
        }
    }


    [Serializable]
    public class EdgeSearchPar
    {
        public string PosId { get; set; } = string.Empty;

        /// <summary>
        ///  检测参数
        /// </summary>
        public EdgeFindParameters Caliper=new EdgeFindParameters();
        /// <summary>
        ///  图像坐标(切割点或者预切割点)
        /// </summary
        public PointF pixPoint = new PointF(0, 0);

        /// <summary>
        ///  截取图像的尺寸
        /// </summary

        public PointF roiWidthHeight = new PointF(128, 135);

        /// <summary>
        ///  标准距离 单位像素
        /// </summary
        public double stdDistance = -1;


        /// <summary>
        ///  搜索方向，-1未设定，自动搜索全部，然后确定方向 0:up 1:dn 2:left 3:right
        /// </summary
        public int searchIndex =-1;





        /// <summary>
        /// 结果图保存路径
        /// </summary>
        public string SavePath;
        public void ini()
        {
            Caliper.Sigma = 1;
             Caliper.Threshold = 20;
             Caliper.NumMeasures = 30;
             Caliper.MeasureHeight = 100;
             Caliper.MeasureWidth = 30;
            Caliper.MeasureSelect = "first";
            Caliper.Transition = "positive";
             Caliper.SearchDirection = -1;
             pixPoint.X = 0;  pixPoint.Y = 0;
             roiWidthHeight.X = (float)(128.0);
             roiWidthHeight.Y = (float)(135.0);
            pixPoint.X = 0; pixPoint.Y = 0;
            stdDistance = -1;
            searchIndex = -1;
        }

        public EdgeSearchPar Clone()
        {
            if (this == null) return null;
            return new EdgeSearchPar
            {
                pixPoint = this.pixPoint,
                roiWidthHeight=this.roiWidthHeight,
                stdDistance = this.stdDistance,
                PosId = this.PosId,
                SavePath=this.SavePath,
                searchIndex = this.searchIndex,
                Caliper = CloneObject.DeepCopy(this.Caliper)
             

            };
        }
    }


    public sealed class EdgeSearchResult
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
        /// 直线的拟合结果 ,像素值
        /// </summary>
        public PointF P1 = new PointF(0, 0);
        public PointF P2 = new PointF(0, 0);

        /// <summary>
        /// 测量距离 (像素单位)
        /// </summary>
        public double DistancePx = 0;

        /// <summary>
        /// 结果图是否保存成功
        /// </summary>
        public bool SaveOk = false;


    }
}