using Seprays.Apparatus.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Apparatus.Model
{
    /// <summary>
    /// 扫码点位
    /// </summary>
    [Serializable]
    public class ScanPointModel : MotionPointModel
    {
        public int Index { get; set; }
        /// <summary>
        /// 扫码枪扫码库
        /// </summary>
        public int ParamLibNo { get; set; }
        /// <summary>
        /// 扫码点位类型
        /// </summary>
        public ScanPointTypeEnum PointType { get; set; }

        /// <summary>
        /// CCD扫码参数
        /// </summary>
        public QRModel Model { get; set; }
    }
}
