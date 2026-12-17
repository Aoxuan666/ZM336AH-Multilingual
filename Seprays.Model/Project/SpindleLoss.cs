using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model.Project
{
    /// <summary>
    /// 用于4041主轴丢刀
    /// </summary>
    [Serializable]
    public class SpindleLoss
    {
        /// <summary>
        /// 启动速度
        /// </summary>
        public int StartSpeed;
        /// <summary>
        /// 运行速度
        /// </summary>
        public int RunSpeed;
        /// <summary>
        /// 加速度
        /// </summary>
        public int Acc;
        /// <summary>
        /// 减速度
        /// </summary>
        public int Dec;
        /// <summary>
        /// 起点位置
        /// </summary>
        public int StartPos;
        /// <summary>
        /// 终点位置
        /// </summary>
        public int EndPos;
        /// <summary>
        /// 往返次数
        /// </summary>
        public int Trips;

    }
}
