using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Apparatus
{
    /// <summary>
    /// 条码类型
    /// </summary>
    public enum BarcodeTypeEnum : int 
    {
        /// <summary>
        /// QR
        /// </summary>
        [Description("QR")]
        QR = 1,
        /// <summary>
        /// DM
        /// </summary>
        [Description("DM")]
        DM = 2,
        /// <summary>
        /// PDF417(microPDF 417)
        /// </summary>
        [Description("PDF417(microPDF 417)")]
        PDF417 = 3,
        /// <summary>
        /// GS1 DataBar(RSS)
        /// </summary>
        [Description("GS1 DataBar(RSS)")]
        GS1_DATABAR = 5,
        /// <summary>
        /// CODE39(Trioptic CODE 39)
        /// </summary>
        [Description("CODE39(Trioptic CODE 39)")]
        CODE39 = 6,
        /// <summary>
        /// ITF
        /// </summary>
        [Description("ITF")]
        ITF = 7,
        /// <summary>
        /// 2of5
        /// </summary>
        [Description("2of5")]
        I2OF5 = 8,
        /// <summary>
        /// NW-7(Codebar)
        /// </summary>
        [Description("NW-7(Codebar)")]
        NW_7 = 9,
        /// <summary>
        /// JAN/EAN/UPC
        /// </summary>
        [Description("JAN/EAN/UPC")]
        JAN_EAN_UPC = 10,
        /// <summary>
        /// CODE128
        /// </summary>
        [Description("CODE128")]
        CODE128 = 11,
        /// <summary>
        /// COOP2of5
        /// </summary>
        [Description("COOP2of5")]
        COOP2OF5 = 12,
        /// <summary>
        /// CODE93
        /// </summary>
        [Description("CODE93")]
        CODE93 = 13,
        /// <summary>
        /// CC-A/B(GS1 DataBar)
        /// </summary>
        [Description("CC-A/B(GS1 DataBar)")]
        CC_A_B_GS1_DATABAR = 14,
        /// <summary>
        /// CC-A/B(EAN/UPC)
        /// </summary>
        [Description("CC-A/B(EAN/UPC)")]
        CC_A_B_EAN_UPC = 15,
        /// <summary>
        /// CC-A/B/C(GS1-128)
        /// </summary>
        [Description("CC-A/B/C(GS1-128)")]
        CC_A_B_C_GS1_128 = 16,
        /// <summary>
        /// Phamacode
        /// </summary>
        [Description("Phamacode")]
        PHAMACODE = 18,
    }
}
