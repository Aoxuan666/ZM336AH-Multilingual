using Seprays.Apparatus.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Apparatus.Model
{
    [Serializable]
    public class QRModel
    {
        /// <summary>
        /// 极性类型
        /// </summary>
        public PolarityType SignPolarity;
        /// <summary>
        /// 二维码最大宽度
        /// </summary>
        public int CodeMaxWidth;
        /// <summary>
        /// 最大解码数量
        /// </summary>
        public int DecodeNum;

    }
}
