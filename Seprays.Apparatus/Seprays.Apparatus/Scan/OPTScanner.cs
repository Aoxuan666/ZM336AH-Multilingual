using MvCodeReaderSDKNet;
using Seprays.Apparatus.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using OPTScannerDefine;
using static OPTScannerDefine.IDViewerDefines;
using static OPTScannerSDK.ScannerSDK;
using static System.Net.Mime.MediaTypeNames;
namespace Seprays.Apparatus.Scan
{
    public class OPTScanner : IScanner
    {
        private bool _enable = true;
        public int _timeout = 1500;
        private bool _isopen = false;
        IntPtr device = IntPtr.Zero;
        IntPtr image = IntPtr.Zero;
        delegate void IDViewerCallBack(IntPtr device, IntPtr image, IntPtr decodeInfoHandel);
         static IDDecodeInfo decodeInfo;
        static IDViewerCallBack callbackDelegate;
        static  Bitmap bmp = null;
        static List<string> CodeStringArr = new List<string>();
        string strIP= null;
        static IDDeviceInfo info = new IDDeviceInfo();


        /// <summary>
        /// 是否允许使用扫码枪
        /// </summary>
        public bool Enable
        {
            get
            {
                return _enable;
            }
            set
            {
                _enable = value;
            }
        }
        /// <summary>
        /// 读取扫码超时时常
        /// </summary>
        public int Timeout
        {
            get
            {
                return _timeout;
            }
            set
            {
                _timeout = value;
            }
        }

        /// <summary>
        /// 串口是否开启
        /// </summary>
        public bool IsOpen
        {
            get
            {
                return _isopen;
            }
        }
        /// <summary>
        /// 打开设备
        /// </summary>
        /// <param name="parameter"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool Open(string parameter, ref int err)
        {
            IDImage_Init(ref image);

            _isopen = false;
            if (parameter != null) strIP = parameter;
            if (strIP == null && parameter == null)
            {
                err = -9999;
                return false;
            }
            try
            {

                long result = IDVIEWER_CreateDeviceByIP_(strIP, ref device);
                if (device != IntPtr.Zero && result == 0)
                {

                    long reta2 = IDDevice_Open(device);
                    if (reta2 != 0)
                    {
                        err = (int)result;
                        device = IntPtr.Zero;
                        return false;

                    }
                    Device_StartRunning(device);
                    bool TriggerBool1 = true;
                    IntPtr TriggerBoolPort1 = IDGeneralParam_Create_Bool(TriggerBool1);
                    IDDevice_SetParamValue(device, IDGeneralParamsName.ID_PARAM_TRIGGER_STATUS, TriggerBoolPort1);

                    long retb = IDDevice_Stop(device);



                }
                else
                {
                    err = (int)result;
                    _isopen = false;
                    return false;
                }


            }



            catch (Exception e)
            {
                _isopen = false;
                return false;

            }


            _isopen = true;
            return true;
        }
        /// <summary>
        /// 关闭扫码枪
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool Close(ref int err)
        {
            return StopScanner(ref err);
            //try
            //{
            //    long retd = IDDevice_Close(device);
            //    if (retd != 0) err = (int)retd;
            //    IDDevice_Release(device);
            //    _isopen = false;
            //    return true;
            //}
            //catch
            //{
            //    _isopen = false;
            //    return false;
            //}
        }
       
        public ScanParamModel ReadParamLib(int paramLibNo, ref int err)
        {
            return null;
        }

        public bool StartScanner(ref string bar, ref int err)
        {
            bar = string.Empty;
            CodeStringArr.Clear();
            Device_StartRunning(device);
            bool TriggerBool1 = true;
            IntPtr TriggerBoolPort1 = IDGeneralParam_Create_Bool(TriggerBool1);
            IDDevice_SetParamValue(device, IDGeneralParamsName.ID_PARAM_TRIGGER_STATUS, TriggerBoolPort1);

            long retb = IDDevice_Stop(device);
            long reth1 = IDDevice_CaptureImage(device, image);
            if (reth1 != 0)  
              {
                err = (int)reth1;
                return false;
            }

            if(CodeStringArr.Count <= 0) return false;

            bar = CodeStringArr[0];      //目前只取一个
            return true;
            //bar = string.Empty;
            //CodeStringArr.Clear();
            //if (device == IntPtr.Zero) return false;

            //Device_StartRunning(device);
            //if (CodeStringArr.Count <= 0)
            //    return false;
            //bar = CodeStringArr[0];      //目前只取一个
            // //bar = ReceiveThreadProcess();
            //if(string.IsNullOrEmpty(bar))
            //    return false;
            //return true;
        }

       
        public bool StartScanner(int paramLibNo, ref string bar, ref int err)
        {
                     

            return StartScanner(ref bar,ref err);
        }

        public bool StopScanner(ref int err)
        {
            bool TriggerBool1 = true;
            IntPtr TriggerBoolPort1 = IDGeneralParam_Create_Bool(TriggerBool1);
            if(device!=null)
            IDDevice_SetParamValue(device, IDGeneralParamsName.ID_PARAM_TRIGGER_STATUS, TriggerBoolPort1);

            long retb = IDDevice_Stop(device);
            long retb1 = IDDevice_IsDebugging(device);
            return true;
        }

        public bool TurnOffLaser(ref int err)
        {

            IDDevice_SetLasersightEnable(device, false);
            return true;
        }

        public bool TurnOnLaser(ref int err)
        {

            IDDevice_SetLasersightEnable(device, true);
            return true;
        }

        /// <summary>
        /// 查找设备
        /// </summary>
        /// <param name="parameter"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void UpdateParameter(string parameter)
        {
          
            if (string.IsNullOrEmpty(parameter)) return;
         
            System.GC.Collect();
            strIP = parameter;
            long result = IDVIEWER_Init_();
            if (result != 0 )
            {
                if (result == 146000010)
                {
                    DiscoveryIDViewer(); //如果已经初始化了 
                    return;
                }
                else
                {
                    DiscoveryIDViewer(); //如果已经初始化了 
                    return;
                }
            }
            DiscoveryIDViewer();

        }
        static void DiscoveryIDViewer()
        {

            IntPtr deviceList = IDVIEWER_DiscoveryDevices_();
            long length = IDVIEWER_GetDevicesLength_(deviceList);
        //    Console.WriteLine("获取到读码器个数为：" + length);
            for (uint i = 0; i < length; i++)
            {
                IDVIEWER_SelectIDDeviceInfo_(deviceList, ref info, i);
            }
        }
        ///////////////自定义函数

        static void Device_StartRunning(IntPtr device)
        {
            callbackDelegate = new IDViewerCallBack(CallBack);
            IntPtr functionPointer = Marshal.GetFunctionPointerForDelegate(callbackDelegate);
            IDCallback_ResultNotify_(device, functionPointer);
            IDDevice_StartRunning(device);
            GC.KeepAlive(callbackDelegate);
        }
        static void Device_StartDebugging(IntPtr device)
        {
            callbackDelegate = new IDViewerCallBack(CallBack);
            IntPtr functionPointer = Marshal.GetFunctionPointerForDelegate(callbackDelegate);
            IDCallback_ResultNotify_(device, functionPointer);
            long ret100 = IDDevice_StartDebugging(device);

            GC.KeepAlive(callbackDelegate);
        }
        public static void CallBack(IntPtr device, IntPtr image, IntPtr decodeInfoHandel)
        {


            IDDecodeInfo info = new IDDecodeInfo();
            IDCallback_GetIDDecodeInfo_A(decodeInfoHandel, ref info);       //ROI解码信息数组的长度 获取到ROI的解码数量
            bool temp1 = info.isLastTime;

            //获取图像数据
            IntPtr imageType = IntPtr.Zero;
            int Width = (int)IDImage_Width(image);
            int Height = (int)IDImage_Height(image);

            int Step = (int)IDImage_Step(image);
            int BitDepth = (int)IDImage_BitDepth(image, ref imageType);
            int Channels = (int)IDImage_Channels(image);
            IntPtr dataPtr = IDImage_ImageData(image);
            int datasize = Width * Height;
            byte[] data = new byte[datasize];

            uint roi;                        //当前算法roi数
            uint dmSuccessNumber;            //当前ROI的解码总数
            for (roi = 0; roi < info.IDDecodeROIInfoLength; roi++)
            {
                IDDecodeROIInfo IDpecodeROIInfo = IDCallback_GetIDDecodeROIInfo(decodeInfoHandel, 0);
                if (IDpecodeROIInfo.decodeReusltLength > 0)
                {
                    IDDecodeResult IDpecodeResult = IDCallback_GetIDDecodeResult(decodeInfoHandel, roi, 0);



                    if (IDpecodeResult.dmResultsLength != 0)
                    {
                        for (dmSuccessNumber = 0; dmSuccessNumber < IDpecodeResult.dmResultsLength; dmSuccessNumber++)
                        {
                            IDDMCodeResult DMBarCodeResultData = new IDDMCodeResult();
                            IDQualityDM15415 iDQualityDM15415 = new IDQualityDM15415();



                            IDCallback_GetIDDMCodeResult(decodeInfoHandel, roi, dmSuccessNumber, ref DMBarCodeResultData);
                            IDCallback_GetIDDMCodeResult_QualityDM15415(decodeInfoHandel, roi, dmSuccessNumber, ref iDQualityDM15415);
                            CodeStringArr.Add(new string(DMBarCodeResultData.codeString));

                        }
                    }
                    if (IDpecodeResult.qrResultsLength != 0)
                    {
                        for (uint qrSuccessNumber = 0; qrSuccessNumber < IDpecodeResult.qrResultsLength; qrSuccessNumber++)
                        {
                            IDQRCodeResult QRBarCodeResultData = new IDQRCodeResult();
                            IDQualityQR15415 iDQualityQR15415 = new IDQualityQR15415();


                            IDCallback_GetID_QR_CODE_Result(decodeInfoHandel, roi, qrSuccessNumber, ref QRBarCodeResultData);
                            IDCallback_GetID_QR_CODE_Result_IDQualityQR15415(decodeInfoHandel, roi, qrSuccessNumber, ref iDQualityQR15415);
                            CodeStringArr.Add(new string(QRBarCodeResultData.codeString));

                        }
                    }
                    if (IDpecodeResult.pdf417ResultsLength != 0)
                    {
                        for (uint pdf417SuccessNumber = 0; pdf417SuccessNumber < IDpecodeResult.pdf417ResultsLength; pdf417SuccessNumber++)
                        {
                            IDPDF417CodeResult PDF417BarCodeResultData = new IDPDF417CodeResult();



                            IDCallback_GetIDPDF417CodeResult(decodeInfoHandel, roi, pdf417SuccessNumber, ref PDF417BarCodeResultData);
                            CodeStringArr.Add(new string(PDF417BarCodeResultData.codeString));

                        }
                    }

                    if (IDpecodeResult.barcodeResultsLength != 0)
                    {
                        for (uint barcodeSuccessNumber = 0; barcodeSuccessNumber < IDpecodeResult.barcodeResultsLength; barcodeSuccessNumber++)
                        {
                            IDBarCodeResult IDBarCodeResultData = new IDBarCodeResult();
                            IDQuality15416 iDQuality15416 = new IDQuality15416();



                            IDCallback_GetIDBarCodeResult(decodeInfoHandel, roi, barcodeSuccessNumber, ref IDBarCodeResultData);
                            IDCallback_GetIDBarCodeResult_IDQuality15416(decodeInfoHandel, roi, barcodeSuccessNumber, ref iDQuality15416);
                            CodeStringArr.Add(new string(IDBarCodeResultData.codeString));

                        }
                    }
                }
            }


            // 手动绘制图片并另存
            //Bitmap originalBitmap = CreateBitmapFromData(dataPtr, Width, Height, Step, PixelFormat.Format8bppIndexed, pointarr, CodeStringArr);
            // bmp = (Bitmap)originalBitmap.Clone();
            //Device_SaveImage(originalBitmap);

            //long rett = IDImage_SaveImage(image, filepath, 5);

            //if (temp1)
            //{

            //    CodeStringArr.Clear();

            //}
        }

        // 从原始数据创建Bitmap的方法
        static Bitmap CreateBitmapFromData(IntPtr dataPtr, int width, int height, int step, PixelFormat pixelFormat, List<PointF> pointarr, List<string> CodeStringArr)
        {
            Bitmap bitmap = new Bitmap(width, height, pixelFormat);

            // 锁定Bitmap的像素数据
            Rectangle rect = new Rectangle(0, 0, width, height);
            BitmapData bmpData = bitmap.LockBits(rect, ImageLockMode.ReadWrite, bitmap.PixelFormat);

            // 获取Bitmap的像素数据指针
            IntPtr ptr = bmpData.Scan0;

            // 计算需要复制的字节数
            int bytes = Math.Abs(bmpData.Stride) * height;

            // 创建一个临时字节数组
            byte[] rgbValues = new byte[bytes];

            // 将原始图像数据复制到临时数组
            Marshal.Copy(dataPtr, rgbValues, 0, bytes);

            // 将临时数组复制到Bitmap
            Marshal.Copy(rgbValues, 0, ptr, bytes);

            // 解锁Bitmap
            bitmap.UnlockBits(bmpData);

            // 如果是索引格式，需要设置调色板（对于灰度图）
            if (pixelFormat == PixelFormat.Format8bppIndexed)
            {
                ColorPalette palette = bitmap.Palette;
                for (int i = 0; i < 256; i++)
                {
                    palette.Entries[i] = Color.FromArgb(i, i, i);
                }
                bitmap.Palette = palette;
            }

            // 创建一个非索引格式的新Bitmap用于绘制（转换为24位RGB）
            Bitmap drawBitmap = new Bitmap(bitmap.Width, bitmap.Height, PixelFormat.Format24bppRgb);


            // 先保存矩形框的原始坐标，避免翻转影响
            List<PointF> originalPointArr = new List<PointF>(pointarr);

            // 使用Graphics将原始图像绘制到新的非索引格式Bitmap上
            using (Graphics g = Graphics.FromImage(drawBitmap))
            {
                // 绘制原始图像
                g.DrawImage(bitmap, 0, 0);
            }

            drawBitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);

            using (Graphics g = Graphics.FromImage(drawBitmap))
            {
                Font font = new Font("Arial", 60);
                int rectangleCount = 0;

                for (int i = 0; i <= pointarr.Count - 4; i += 4)
                {
                    // 获取四个点的坐标
                    PointF leftBottom = new PointF(pointarr[i].X, pointarr[i].Y);
                    PointF leftTop = new PointF(pointarr[i + 1].X, pointarr[i + 1].Y);
                    PointF rightTop = new PointF(pointarr[i + 2].X, pointarr[i + 2].Y);
                    PointF rightBottom = new PointF(pointarr[i + 3].X, pointarr[i + 3].Y);

                    /******翻转180°******/
                    float ImageWidth = bitmap.Width;
                    float ImageHeight = bitmap.Height;

                    leftBottom = new PointF(ImageWidth - leftBottom.X, ImageHeight - leftBottom.Y);
                    leftTop = new PointF(ImageWidth - leftTop.X, ImageHeight - leftTop.Y);
                    rightTop = new PointF(ImageWidth - rightTop.X, ImageHeight - rightTop.Y);
                    rightBottom = new PointF(ImageWidth - rightBottom.X, ImageHeight - rightBottom.Y);

                    using (Pen greenPen = new Pen(Color.Green, 10))
                    {
                        g.DrawLine(greenPen, leftTop, leftBottom);
                        g.DrawLine(greenPen, leftBottom, rightBottom);
                        g.DrawLine(greenPen, rightBottom, rightTop);
                        g.DrawLine(greenPen, rightTop, leftTop);
                    }

                    string rectangleText = CodeStringArr[rectangleCount];
                    PointF textPosition = new PointF(leftBottom.X, leftBottom.Y + 10);

                    using (Brush brush = new SolidBrush(Color.Black))
                    {
                        g.DrawString(rectangleText, font, brush, textPosition);
                    }

                    /******不做翻转******/
                    /*using (Pen greenPen = new Pen(Color.Green, 10))
                    {
                        g.DrawLine(greenPen, leftTop, leftBottom);    
                        g.DrawLine(greenPen, leftBottom, rightBottom); 
                        g.DrawLine(greenPen, rightBottom, rightTop);   
                        g.DrawLine(greenPen, rightTop, leftTop);       
                    }

                    string rectangleNumber = rectangleCount.ToString();
                    PointF textPosition = new PointF(leftBottom.X, leftBottom.Y + 10);
                    using (Brush brush = new SolidBrush(Color.Black))
                    {
                        g.DrawString(rectangleNumber, font, brush, textPosition);
                    }*/

                    rectangleCount++;
                }
            }

            // 释放原始图像资源
            bitmap.Dispose();

            return drawBitmap;
        }
        public string GetLastErr()
        {
            string strErr = "";
            return strErr;
        }
    }
}
