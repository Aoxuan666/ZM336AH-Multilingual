using Seprays.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Seprays.Motion;

namespace Seprays.Platform
{
    public struct Platform
    {
        /// <summary>
        /// 轴索引
        /// </summary>
        public int AxisIndex;

        /// <summary>
        /// 是否有盖板
        /// </summary>
        public bool Cover;//是否有盖板
        /// <summary>
        /// 待机位坐标
        /// </summary>
        //public float StandbyPos;// 待机位

        /// <summary>
        /// 工作位坐标
        /// </summary>
        //public float WorkPos;//工作位

        /// <summary>
        /// 工作位坐标
        /// </summary>
        //public float DiamCheckPos;//工作位

        /// <summary>
        /// 换刀位
        /// </summary>
        //public float ChangeToolPos;//换刀位

        /// <summary>
        /// 盖板气缸输出信号
        /// </summary>
        public PlateIo ioSet;//盖板IO 信号

        /// <summary>
        /// 盖板气缸输入信号
        /// </summary>
        public PlateIo ioIn;
        /// <summary>
        /// 平台状态
        /// </summary>
        public TaskState State;

        /// <summary>
        /// 安全光栅或安全门信号
        /// </summary>
        //public int safeIo;

        /// <summary>
        /// 开台启动IO 
        /// </summary>
        public bool Start;

        /// <summary>
        /// 手动启动IO 
        /// </summary>
        public int StarIO;

        /// <summary>
        /// 铣刀直径检测信号
        /// </summary>
        public int DiameterIO;

        /// <summary>
        /// 轴参数
        /// </summary>
        public AxisParameter Axispara;

    }
    public struct PlateIo
    {
        /// <summary>
        /// 盖板气缸上升信号IO
        /// </summary>
        public int INup1;
        public int INup2;

        /// <summary>
        /// 盖板气缸下降信号IO
        /// </summary>
        public int INdown1;
        public int INdown2;
        /// <summary>
        /// 盖板打开信号IO 
        /// </summary>
        public int INopen1;
        public int INopen2;
        /// <summary>
        /// 盖板关闭信号IO 
        /// </summary>
        public int INclose1;
        public int INclose2;

        /// <summary>
        /// 盖板气缸上升指令IO
        /// </summary>
        public int up;

        /// <summary>
        /// 盖板气缸下降指令IO
        /// </summary>
        public int down;

        /// <summary>
        /// 盖板打开指令IO 
        /// </summary>
        public int open;

        /// <summary>
        /// 盖板关闭指令IO 
        /// </summary>
        public int close;

        /// <summary>
        /// 集尘器转向控制 
        /// </summary>
        public int DustCollectBogie;

        /// <summary>
        /// 盖板气缸是否上升IO
        /// </summary>
        public bool Isup1;
        public bool Isup2;
        /// <summary>
        /// 盖板气缸是否下降IO
        /// </summary>
        public bool Isdown1;
        public bool Isdown2;
        /// <summary>
        /// 盖板是否打开IO 
        /// </summary>
        public bool Isopen1;
        public bool Isopen2;
        /// <summary>
        /// 盖板是否关闭IO 
        /// </summary>
        public bool Isclose1;
        public bool Isclose2;

        public int INFixCylDn1; //治具气缸关（下降）
        public int INFixCylDn2;//治具气缸关（下降）
        /// <summary>
        /// 治具气缸上升指令 
        /// </summary>
        public int fixUp;
        /// <summary>
        /// 下降指令  
        /// </summary>
        public int fixDown;
        /// <summary>
        /// 治具气缸是否下降
        /// </summary>
        public bool IsFixDn1;
        public bool IsFixDn2;

        /// <summary>
        /// 治具气缸是否上升IO
        /// </summary>
        public bool IsFixup1;
        public bool IsFixup2;

    }
}

