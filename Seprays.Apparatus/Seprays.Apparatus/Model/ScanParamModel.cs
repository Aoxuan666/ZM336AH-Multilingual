using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Apparatus.Model
{
    /// <summary>
    /// 扫码参数的数据模型
    /// </summary>
    [Serializable]
    public class ScanParamModel
    {
        /// <summary>
        /// 参数库库号
        /// </summary>
        public int ParamLibNo { get; set; }
        /// <summary>
        /// 是否交替模式
        /// </summary>
        public bool IsAlternateMode { get; set; }
        /// <summary>
        /// 条码类型
        /// </summary>
        public BarcodeTypeEnum BarcodeType { get; set; }
        /// <summary>
        /// 曝光时间(us)
        /// </summary>
        public int ExposureTime {  get; set; }
        // <summary>
        /// 扫码区域
        /// </summary>
        public ScanAreaModel ScanArea { get; set; }
    }
}
