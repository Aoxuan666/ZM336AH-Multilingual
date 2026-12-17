using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model.Project
{
    /// <summary>
    /// 线段基类
    /// </summary>
    [Serializable]
    public class LocusBase
    {
        public LocusBase()
        {

        }
        public LocusBase(LType locuseType, int speed, int raised, PointF startPoint, PointF midpoint1, PointF midpoint2, PointF endPoint, Color color, int width, int Group)
        {
            LocuseType = locuseType;
            Speed = speed;
            Raised = raised;
            StartPoint = startPoint;
            Midpoint1 = midpoint1;
            Midpoint2 = midpoint2;
            EndPoint = endPoint;
            Color = color;
            Width = width;
            this.GroupID = Group;
        }

        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// 加工模式
        /// </summary>
        public PatiernType PatiernType { get; set; }



        /// <summary>
        /// 组号
        /// </summary>
        public int GroupID { get; set; } = 1;

        /// <summary>
        /// 组内序号
        /// </summary>
        public int Group_Index
        {
            get;
            set;
        }

        /// <summary>
        /// 线段类型
        /// </summary>
        public LType LocuseType { get; set; }
        /// <summary>
        /// 速度
        /// </summary>
        public int Speed { get; set; } = 20;
        /// <summary>
        /// 上提高度
        /// </summary>
        public int Raised { get; set; } = 20;

        /// <summary>
        /// 起始点
        /// </summary>
        public PointF StartPoint { get; set; } = new Point();
        /// <summary>
        ///  中间点1
        /// </summary>
        public PointF Midpoint1 { get; set; } = new Point();
        /// <summary>
        ///  中间点2
        /// </summary>
        public PointF Midpoint2 { get; set; } = new Point();
        /// <summary>
        /// 结束点
        /// </summary>
        public PointF EndPoint { get; set; } = new Point();


        /// <summary>
        /// 起始点
        /// </summary>
        public PointF MMStartPoint { get; set; } = new Point();
        /// <summary>
        ///  中间点1
        /// </summary>
        public PointF MMMidpoint1 { get; set; } = new Point();
        /// <summary>
        ///  中间点2
        /// </summary>
        public PointF MMMidpoint2 { get; set; } = new Point();
        /// <summary>
        /// 结束点
        /// </summary>
        public PointF MMEndPoint { get; set; } = new Point();

        /// <summary>
        /// 颜色
        /// </summary>
        public Color Color { get; set; }
        /// <summary>
        /// 线宽
        /// </summary>
        public int Width { get; set; }
    }

    public enum LType
    {
        线,
        点,
        圆弧,
        圆,
        L线,
        U1,
        U2,
        U3
    }
}
