using MvkDotNet.Common.Params;
using MvkDotNet.Recognition.DataCode;
using MvkDotNet.Recognition.DataCode.Params;
using MvkDotNet.ToolInterface;
using MvkDotNet.ToolInterface.Params;
using Seprays.Apparatus.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;

namespace ZMSYSTEM.Scan.CCD
{
    public class MVPDecodecs : IDecode
    {
        private string code = string.Empty;
        public string DecQRCode(Bitmap bitmap, QRModel model)
        {
            MvpImage srcImg = bitmap.ToMvpImage();
            MvpImage showImg = new MvpImage();
            if (srcImg.channel == 1)
            {
                showImg = srcImg.MvpGrayToBgr();
            }
            else if (srcImg.channel == 3)
            {
                showImg = srcImg.MvpCopyImage();
                srcImg = srcImg.MvpBgrToGray();
            }

            // 2. 创建二维码工具
            DataCodeToolEx dcTool = new DataCodeToolEx();

            MvpDcConfigParam dcConfig = new MvpDcConfigParam();
            ExecuteStatus((int)dcTool.mvpDcGetConfig(ref dcConfig), "mvpDcGetConfig");
            //  0任意极性 1黑底白码  2白底黑码
            dcConfig.signPolarity =(int) model.SignPolarity;
            // 二维码最大宽度；
            dcConfig.codeMaxWidth = model.CodeMaxWidth;                               
            dcConfig.quality = 2;
            // 解码类型 DM + QR + PDF417 + MQR + QR_M1
            dcConfig.codeType = (int)EMvpDataCodeType.MVP_DM | (int)EMvpDataCodeType.MVP_QR | (int)EMvpDataCodeType.MVP_PDF417 | (int)EMvpDataCodeType.MVP_MQR | (int)EMvpDataCodeType.MVP_QR_M1;
            // 解码个数 6
            dcConfig.decodeNum = model.DecodeNum;
            // 设置
            ExecuteStatus((int)dcTool.mvpDcSetConfig(ref dcConfig), "mvpDcSetConfig");
            MvpDcProcessParamEx dcProcessParam = new MvpDcProcessParamEx();
            MvpDcProcessResultEx result = new MvpDcProcessResultEx();
            dcProcessParam.image = srcImg;
            MvpMaskRoiEx maskroi = new MvpMaskRoiEx();
            MvpRoi roi = new MvpRoi();
            roi.num = 1;
            MvpRect2D32s rect = new MvpRect2D32s();
            rect.x = 282;
            rect.y = 210;
            rect.width = 200;
            rect.height = 200;
            roi.rect = new MvpRect2D32s[64];
            roi.rect[0] = rect;
            maskroi.roi = roi;
            //dcProcessParam.roi = maskroi;
            // dcProcessParam.roi = new MvpMaskRoiEx(); //不设置roi
            ExecuteStatus((int)dcTool.mvpDcProcess(ref dcProcessParam, ref result), "mvpDcProcess");

            // 5、将二维码绘制在图像上
            drawResult(ref showImg, ref result);

            // 6、销毁二维码工具
            dcTool.Dispose();

            // 7、销毁图像变量
            srcImg.Dispose();
            showImg.Dispose();
            return code;
        }

        /// <summary>
        /// bitmap 赋值
        /// </summary>
        /// <param name="bitmap"></param>
        /// <returns></returns>
        private  Bitmap DeepCopyBitmap(Bitmap bitmap)
        {
            try
            {

                Bitmap dstBitmap = null;
                using (MemoryStream ms = new MemoryStream())
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    bf.Serialize(ms, bitmap);
                    ms.Seek(0, SeekOrigin.Begin);
                    dstBitmap = (Bitmap)bf.Deserialize(ms);
                    ms.Close();
                }
                return dstBitmap;
            }
            catch
            {
                return null;
            }

        }

        private byte[] BitmapToByte(System.Drawing.Bitmap bitmap)
        {
            //System.IO.MemoryStream ms = new System.IO.MemoryStream();
            //bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
            //ms.Seek(0, System.IO.SeekOrigin.Begin);
            //byte[] bytes = new byte[ms.Length];
            //ms.Read(bytes, 0, bytes.Length);
            //ms.Dispose();
            //return bytes;

            using (Stream stream1 = new MemoryStream())
            {
                bitmap.Save(stream1, ImageFormat.Bmp);
                byte[] arr = new byte[stream1.Length];
                stream1.Position = 0;
                stream1.Read(arr, 0, (int)stream1.Length);
                stream1.Close();
                return arr;
            }

        }

        // 二维码结果展示
        private int drawResult(ref MvpImage showImg, ref MvpDcProcessResultEx result)
        {
            ToolInterfaceTool tifTool = new ToolInterfaceTool();

            // 1、二维码位置的颜色显示，可通过修改b、g、r分量进行修改。
            MvpColor Red = new MvpColor();
            MvpColor Green = new MvpColor();

            Red.r = 255;
            Red.g = 0;
            Red.b = 0;

            Green.r = 0;
            Green.g = 255;
            Green.b = 0;

            // 2、绘制二维码包围框 + 二维码内容。
            for (int i = 0; i < result.nDataCode; i++)
            {
                MvpPoint center = new MvpPoint();

                for (int n = 0; n < 4; ++n)
                {
                    MvpPoint pt1, pt2;
                    var info = result.pDataCode.ToArray()[i];
                    pt1 = info.pPointPos[n];
                    pt2 = info.pPointPos[(n + 1) % 4];
                    center.x += pt1.x;
                    center.y += pt1.y;
                    ExecuteStatus((int)tifTool.mvpDrawLine(ref showImg, ref pt1, ref pt2, Red, 2, 16, 0), "mvpDrawLine");
                }

                center.x /= 4;
                center.y /= 4;
                code = result.pDataCode.ToArray()[i].pData.ToString();

                tifTool.mvpDrawText(ref showImg, code, ref center, (int)MvpCHFontType.MVP_FONT_CH_MICROSOFT_YAHEI, 5, Green, 3, (int)MvpLineType.MVP_LINE_AA, 0);
            }

            // 3、二维码结果图像显示
            string str = "DataCode";

            //ExecuteStatus((int)tifTool.mvpCreateWindow(str, (int)MvpWindowType.MVP_WINDOW_NORMAL), "mvpCreateWindow");
            // ExecuteStatus((int)tifTool.mvpDispImage(str, ref showImg), "mvpDispImage");
            //tifTool.mvpWaitSeconds(0);

            // 4、销毁窗口
            ExecuteStatus((int)tifTool.mvpClearWindow(str), "mvpClearWindow");
            return 0;
        }

        /// <summary>
        /// 程序执行状态
        /// </summary>
        /// <param name="errorCode">错误码</param>
        /// <param name="interfaceName">接口名</param>
        private int ExecuteStatus(int errorCode, string interfaceName)
        {
            if (errorCode != 0)
            {
                MessageBox.Show(interfaceName + " Failed! errorCode = " + errorCode);
                return errorCode;
            }
            else
            {
                Console.WriteLine(interfaceName + " ---------------------------- successful.");
            }
            return 0;
        }

    }
}
