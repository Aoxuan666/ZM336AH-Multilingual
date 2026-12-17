using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Cutting
{
    /// <summary>
    ///切割点位
    /// </summary>
    public struct CutPos
    {
        /// <summary>
        /// 切割类别
        /// </summary>
        public PathType type;

        /// <summary>
        /// 模式
        /// </summary>
        public Pattern pattern;

        /// <summary>
        /// 起始点X
        /// </summary>
        public double startX;

        /// <summary>
        /// 起始点Y
        /// </summary>
        public double startY;

        /// <summary>
        /// 第二点X
        /// </summary>
        public double secondX;

        /// <summary>
        /// 第二点Y
        /// </summary>
        public double secondY;

        /// <summary>
        /// 终止点X
        /// </summary>
        public double endX;

        /// <summary>
        /// 终止点Y
        /// </summary>
        public double endY;

    }
}
