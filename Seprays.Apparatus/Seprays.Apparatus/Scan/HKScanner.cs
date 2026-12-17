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

namespace Seprays.Apparatus.Scan
{
    public class HKScanner : IScanner
    {
        private bool _enable = true;
        public int _timeout = 1500;
        private bool _isopen = false;


        MvCodeReader.MV_CODEREADER_DEVICE_INFO_LIST m_stDeviceList = new MvCodeReader.MV_CODEREADER_DEVICE_INFO_LIST();
        private MvCodeReader m_cMyDevice = new MvCodeReader();
        bool m_bGrabbing = false;
        Thread m_hReceiveThread = null;

        // ch:用于从驱动获取图像的缓存 | en:Buffer for getting image from driver
        byte[] m_BufForDriver = new byte[1024 * 1024 * 20];

        // 显示
        Bitmap bmp = null;
        Graphics gra = null;
        Pen pen = new Pen(Color.Blue, 3);                   // 画笔颜色
        Point[] stPointList = new Point[4];                 // 条码位置的4个点坐标
        GraphicsPath WayShapePath = new GraphicsPath();     // 图形路径，内部变量 
        GraphicsPath OcrShapePath = new GraphicsPath();     // 图形路径，内部变量
        Matrix stRotateWay = new Matrix();
        Matrix stRotateM = new Matrix();
        Pen penOcr = new Pen(Color.Yellow, 3);
        Pen penWay = new Pen(Color.Red, 3);
        MvCodeReader.MV_CODEREADER_DEVICE_INFO stDevInfo;

        //C#中导入C++接口 设置地域接口
        IntPtr handle;

        [DllImport("MvCodeReaderCtrl.dll", EntryPoint = "MV_CODEREADER_SetAreaInfoConfig")]
        private static extern Int32 MV_CODEREADER_SetAreaInfoConfig(IntPtr handle, uint nAreaAddress, uint nAreaCode);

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
        /// 关闭扫码枪
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool Close(ref int err)
        {
            try
            {
                // ch:取流标志位清零 | en:Reset flow flag bit
                if (m_bGrabbing == true)
                {
                    m_bGrabbing = false;
                    // ch:停止采集 | en:Stop Grabbing
                    m_cMyDevice.MV_CODEREADER_StopGrabbing_NET();
                    m_hReceiveThread.Join();
                }

                // ch:关闭设备 | en:Close Device
                m_cMyDevice.MV_CODEREADER_CloseDevice_NET();
                m_cMyDevice.MV_CODEREADER_DestroyHandle_NET();
                _isopen = false;
                return true;
            }
            catch
            {
                _isopen = false;
                return false;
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
            _isopen = false;
            // ch:打开设备 | en:Open stDevInfo
            if (null == m_cMyDevice)
            {
                m_cMyDevice = new MvCodeReader();
                if (null == m_cMyDevice)
                {
                    return false;
                }
            }

            int nRet = m_cMyDevice.MV_CODEREADER_CreateHandle_NET(ref stDevInfo);
            if (MvCodeReader.MV_CODEREADER_OK != nRet)
            {
                return false;
            }

            //获取handle
            handle = m_cMyDevice.GetCameraHandle();

            //设置地域
            nRet = MV_CODEREADER_SetAreaInfoConfig(handle, 0xa80, 0x10000);
            if (MvCodeReader.MV_CODEREADER_OK != nRet)
            {
                // ShowErrorMsg("MV_CODEREADER_SetAreaInfoConfig fail!", nRet);
                return false;
            }

            nRet = m_cMyDevice.MV_CODEREADER_OpenDevice_NET();
            if (MvCodeReader.MV_CODEREADER_OK != nRet)
            {
                m_cMyDevice.MV_CODEREADER_DestroyHandle_NET();
                return false;
            }

            //// ch:设置采集模式
            nRet = m_cMyDevice.MV_CODEREADER_SetEnumValue_NET("TriggerMode", (uint)MvCodeReader.MV_CODEREADER_TRIGGER_MODE.MV_CODEREADER_TRIGGER_MODE_ON);
            if (MvCodeReader.MV_CODEREADER_OK != nRet)
            {
                return false;
            }
            nRet = m_cMyDevice.MV_CODEREADER_SetEnumValue_NET("TriggerSource", (uint)MvCodeReader.MV_CODEREADER_TRIGGER_SOURCE.MV_CODEREADER_TRIGGER_SOURCE_SOFTWARE);

            if (MvCodeReader.MV_CODEREADER_OK != nRet)
            {
                return false;
            }
            _isopen = true;
            return true;
        }

        public ScanParamModel ReadParamLib(int paramLibNo, ref int err)
        {
            return null;
        }

        public bool StartScanner(ref string bar, ref int err)
        {
            bar = string.Empty;
            // ch:开始采集 | en:Start Grabbing
            int nRet = m_cMyDevice.MV_CODEREADER_StartGrabbing_NET();
            if (MvCodeReader.MV_CODEREADER_OK != nRet)
            {
                return false;
            }
            //软触发一次
            nRet = m_cMyDevice.MV_CODEREADER_SetCommandValue_NET("TriggerSoftware");
            if (MvCodeReader.MV_CODEREADER_OK != nRet)
            {
                return false;
            }

            bar = ReceiveThreadProcess();
            if(string.IsNullOrEmpty(bar))
                return false;
            return true;
        }

        public string ReceiveThreadProcess()
        {

            int nRet = MvCodeReader.MV_CODEREADER_OK;

            IntPtr pData = IntPtr.Zero;
            MvCodeReader.MV_CODEREADER_IMAGE_OUT_INFO_EX2 stFrameInfoEx2 = new MvCodeReader.MV_CODEREADER_IMAGE_OUT_INFO_EX2();
            IntPtr pstFrameInfoEx2 = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(MvCodeReader.MV_CODEREADER_IMAGE_OUT_INFO_EX2)));
            Marshal.StructureToPtr(stFrameInfoEx2, pstFrameInfoEx2, false);

            nRet = m_cMyDevice.MV_CODEREADER_GetOneFrameTimeoutEx2_NET(ref pData, pstFrameInfoEx2, 1000);
            if (nRet == MvCodeReader.MV_CODEREADER_OK)
            {
                stFrameInfoEx2 = (MvCodeReader.MV_CODEREADER_IMAGE_OUT_INFO_EX2)Marshal.PtrToStructure(pstFrameInfoEx2, typeof(MvCodeReader.MV_CODEREADER_IMAGE_OUT_INFO_EX2));
            }

            if (nRet == MvCodeReader.MV_CODEREADER_OK)
            {
                if (0 >= stFrameInfoEx2.nFrameLen)
                {
                    return string.Empty;
                }

                // 绘制图像
                Marshal.Copy(pData, m_BufForDriver, 0, (int)stFrameInfoEx2.nFrameLen);
                if (stFrameInfoEx2.enPixelType == MvCodeReader.MvCodeReaderGvspPixelType.PixelType_CodeReader_Gvsp_Mono8)
                {
                    IntPtr pImage = Marshal.UnsafeAddrOfPinnedArrayElement(m_BufForDriver, 0);
                    bmp = new Bitmap(stFrameInfoEx2.nWidth, stFrameInfoEx2.nHeight, stFrameInfoEx2.nWidth, PixelFormat.Format8bppIndexed, pImage);
                    ColorPalette cp = bmp.Palette;
                    for (int i = 0; i < 256; i++)
                    {
                        cp.Entries[i] = Color.FromArgb(i, i, i);
                    }
                    bmp.Palette = cp;

                }
                else if (stFrameInfoEx2.enPixelType == MvCodeReader.MvCodeReaderGvspPixelType.PixelType_CodeReader_Gvsp_Jpeg)
                {
                    GC.Collect();
                    MemoryStream ms = new MemoryStream();
                    ms.Write(m_BufForDriver, 0, (int)stFrameInfoEx2.nFrameLen);
                }

                MvCodeReader.MV_CODEREADER_RESULT_BCR_EX2 stBcrResultEx2 = (MvCodeReader.MV_CODEREADER_RESULT_BCR_EX2)Marshal.PtrToStructure(stFrameInfoEx2.UnparsedBcrList.pstCodeListEx2, typeof(MvCodeReader.MV_CODEREADER_RESULT_BCR_EX2));

                for (int i = 0; i < stBcrResultEx2.nCodeNum; ++i)
                {
                    //for (int j = 0; j < 4; ++j)
                    //{
                    //    stPointList[j].X = (int)(stBcrResultEx2.stBcrInfoEx2[i].pt[j].x * (float)(pictureBox1.Size.Width) / stFrameInfoEx2.nWidth);
                    //    stPointList[j].Y = (int)(stBcrResultEx2.stBcrInfoEx2[i].pt[j].y * (float)(pictureBox1.Size.Height) / stFrameInfoEx2.nHeight);
                    //}
                    //gra.DrawPolygon(pen, stPointList);

                    string strCode = System.Text.Encoding.Default.GetString(stBcrResultEx2.stBcrInfoEx2[i].chCode);
                    return strCode;
                }
            }
            if (pstFrameInfoEx2 != IntPtr.Zero)
                Marshal.FreeHGlobal(pstFrameInfoEx2); // 必释放非托管内存
            return string.Empty;

        }
        public bool StartScanner(int paramLibNo, ref string bar, ref int err)
        {
            //暂时不做开发
            //参数组使能
            //int nRet = m_cMyDevice.MV_CODEREADER_SetEnumValue_NET("PollingEnable", 2);
            //if (MvCodeReader.MV_CODEREADER_OK != nRet)
            //{
            //    return false;
            //}
            //参数组
            //int nRet = m_cMyDevice.MV_CODEREADER_SetEnumValue_NET("PollingParam", (uint)paramLibNo);
            //if (MvCodeReader.MV_CODEREADER_OK != nRet)
            //{
            //    return false;
            //}
            bar = string.Empty;
            // ch:开始采集 | en:Start Grabbing
            int nRet = m_cMyDevice.MV_CODEREADER_StartGrabbing_NET();
            if (MvCodeReader.MV_CODEREADER_OK != nRet)
            {
                return false;
            }
            //软触发一次
            nRet = m_cMyDevice.MV_CODEREADER_SetCommandValue_NET("TriggerSoftware");
            if (MvCodeReader.MV_CODEREADER_OK != nRet)
            {
                return false;
            }
            Thread.Sleep(100);
            bar = ReceiveThreadProcess();
            if (string.IsNullOrEmpty(bar))
                return false;

             nRet = m_cMyDevice.MV_CODEREADER_StopGrabbing_NET();
            if (nRet != MvCodeReader.MV_CODEREADER_OK)
            {
                return false;
            }
            return true;
        }

        public bool StopScanner(ref int err)
        {
            int nRet = m_cMyDevice.MV_CODEREADER_StopGrabbing_NET();
            if (nRet != MvCodeReader.MV_CODEREADER_OK)
            {
                return false;
            }
            return true;
        }

        public bool TurnOffLaser(ref int err)
        {
            int nRet = m_cMyDevice.MV_CODEREADER_SetEnumValue_NET("AmingLightEnable", 0);
            if (nRet != MvCodeReader.MV_CODEREADER_OK)
            {
                return false;
            }
            return true;
        }

        public bool TurnOnLaser(ref int err)
        {
            int nRet = m_cMyDevice.MV_CODEREADER_SetEnumValue_NET("AmingLightEnable", 2);
            if (nRet != MvCodeReader.MV_CODEREADER_OK)
            {
                return false;
            }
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
            m_stDeviceList.nDeviceNum = 0;
            int nRet = MvCodeReader.MV_CODEREADER_EnumDevices_NET(ref m_stDeviceList, MvCodeReader.MV_CODEREADER_GIGE_DEVICE);
            if (0 != nRet)
            {
                return;
            }

            if (0 == m_stDeviceList.nDeviceNum)
            {
                return;
            }
            // ch:在窗体列表中显示设备名 | en:Display stDevInfo name in the form list
            for (int i = 0; i < m_stDeviceList.nDeviceNum; i++)
            {
               stDevInfo = (MvCodeReader.MV_CODEREADER_DEVICE_INFO)Marshal.PtrToStructure(m_stDeviceList.pDeviceInfo[i], typeof(MvCodeReader.MV_CODEREADER_DEVICE_INFO));
                if (stDevInfo.nTLayerType == MvCodeReader.MV_CODEREADER_GIGE_DEVICE)
                {
                    IntPtr buffer = Marshal.UnsafeAddrOfPinnedArrayElement(stDevInfo.SpecialInfo.stGigEInfo, 0);
                    MvCodeReader.MV_CODEREADER_GIGE_DEVICE_INFO stGigEDeviceInfo = (MvCodeReader.MV_CODEREADER_GIGE_DEVICE_INFO)Marshal.PtrToStructure(buffer, typeof(MvCodeReader.MV_CODEREADER_GIGE_DEVICE_INFO));

                        uint nIp1 = ((stGigEDeviceInfo.nCurrentIp & 0xff000000) >> 24);
                        uint nIp2 = ((stGigEDeviceInfo.nCurrentIp & 0x00ff0000) >> 16);
                        uint nIp3 = ((stGigEDeviceInfo.nCurrentIp & 0x0000ff00) >> 8);
                        uint nIp4 = (stGigEDeviceInfo.nCurrentIp & 0x000000ff);
                   if( nIp1 + "." + nIp2 + "." + nIp3 + "." + nIp4 == parameter)
                    {
                        break;
                    }
                    
                }
            }

        }

        public string GetLastErr()
        {
            string strErr = "";
            return strErr;
        }
    }
}
