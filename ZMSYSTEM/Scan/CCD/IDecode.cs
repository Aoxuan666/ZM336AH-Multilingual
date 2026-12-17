using Seprays.Apparatus.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZMSYSTEM.Scan.CCD
{
    interface IDecode
    {
        /// <summary>
        /// 解析二维码
        /// </summary>
        /// <returns></returns>
        string DecQRCode(Bitmap  bitmap,QRModel model);
    }
}
