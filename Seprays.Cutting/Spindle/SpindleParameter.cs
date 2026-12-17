using Seprays.Motion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Cutting.Spindle
{
    public struct SpindleParameter
    {
        /// <summary>
        /// 运动控制卡
        /// </summary>
        public IZMSeries motion;
        /// <summary>
        /// 串口
        /// </summary>
        public string Com;
        /// <summary>
        /// ip地址
        /// </summary>
        public string IP;
        /// <summary>
        /// 轴号
        /// </summary>
        public int Axis;
        /// <summary>
        /// 主轴启动信号
        /// </summary>
        public int SpindleStart;
        /// <summary>
        /// 主轴速度1信号
        /// </summary>
        public int SpindleSpeed1;
        /// <summary>
        /// 主轴速度2信号
        /// </summary>
        public int SpindleSpeed2;
        /// <summary>
        /// 静电吹气
        /// </summary>
        public int SpindleCooling;
        /// <summary>
        /// 主轴复位信号
        /// </summary>
        public int SpindleHome;
        /// <summary>
        /// 主轴报警信号
        /// </summary>
        public int SpindleAlarm;
        /// <summary>
        /// 主轴是否转动检测
        /// </summary>
        public int SpindleCheck;
        /// <summary>
        /// 主轴转速到达信号
        /// </summary>
        public int SpindleSpeedCheck;

        /// <summary>
        /// 主轴筒夹
        /// </summary>
        public int SpindleClamp;
    }
}
