using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Cutting
{
    public struct CutPlatParam
    {
        /// <summary>
        /// 下刀速度
        /// </summary>
      public  double plungeCutSpeed;

        /// <summary>
        /// 提刀速度
        /// </summary>
        public double backCutSpeed;

        /// <summary>
        /// 提刀位置
        /// </summary>
        public double backPos;

        /// <summary>
        /// 切割机头数量
        /// </summary>
        public int handpieceCnt;

        /// <summary>
        /// 切割模式
        /// </summary>
        public CutModel model;

        /// <summary>
        /// 切割平台数
        /// </summary>
        public int platformCnt;

        /// <summary>
        /// 左平台切割参数
        /// </summary>
        public CutParam left;

        /// <summary>
        /// 右平台切割参数
        /// </summary>
        public CutParam right;
    }
}
