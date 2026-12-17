using libzkfpcsharp;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Apparatus.ZKFinger
{
    public class Finger
    {
        public static  IntPtr mDevHandle = IntPtr.Zero;
        public static IntPtr mDBHandle = IntPtr.Zero;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <returns></returns>
        public static bool Init()
        {
            try
            {
                bool ret = false;
                if (zkfp2.Init() == zkfperrdef.ZKFP_ERR_OK)
                    ret = true;
                return ret;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public static int GetDeviceCount()
        {
            try
            {
                return zkfp2.GetDeviceCount();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
        private IntPtr DBInit()
        {
            try
            {
                return zkfp2.DBInit();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private IntPtr OpenDevice(int index)
        {
            try
            {
                return zkfp2.OpenDevice(index);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
        /// <summary>
        /// 关闭指纹模块
        /// </summary>
        /// <param name="ptr"></param>
        public static void CloseDevice()
        {
            try
            {
                if (mDevHandle != IntPtr.Zero)
                {
                    zkfp2.CloseDevice(mDevHandle);
                    mDevHandle = IntPtr.Zero;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        /// <summary>
        /// 加载指纹模块
        /// </summary>
        /// <param name="dev"></param>
        /// <param name="db"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static bool InitFinger( out string msg)
        {
            try
            {
                int ret = zkfp2.Init();
                if (ret == zkfperrdef.ZKFP_ERR_OK)
                {
                    int nCount = zkfp2.GetDeviceCount();
                    if (nCount > 0)
                    {
                        mDevHandle = zkfp2.OpenDevice(0);
                        mDBHandle = zkfp2.DBInit();
                        if (mDevHandle == IntPtr.Zero)
                        {
                            msg = "-->打开指纹仪失败";
                            return false;
                        }
                        if (mDBHandle == IntPtr.Zero)
                        {
                            zkfp2.CloseDevice(mDevHandle);
                            mDevHandle = IntPtr.Zero;
                            msg = "-->初始化指纹仪DB失败";
                            return false;
                        }
                        msg = "-->指纹仪加载成功";
                        return true;
                    }
                    else
                    {
                        zkfp2.Terminate();
                        msg = "-->没有指纹仪可链接";
                        return false;
                    }
                }
                else
                {
                    msg = "-->指纹仪初始化失败";
                    return false;
                }

            }
            catch (Exception ex)
            {
                msg = ex.Message;
                return false;
            }
        }
        /// <summary>
        /// 获取指纹数据
        /// </summary>
        /// <param name="ptr"></param>
        /// <returns></returns>
        public static byte[] GetFPData(IntPtr mDevHandle1, IntPtr mDBHandle1,ref int mfpWidth,ref int mfpHeight)
        {
            mDevHandle = mDevHandle1;
            mDBHandle = mDBHandle1;
            Debug.Assert(mDevHandle != IntPtr.Zero);
            try
            {
                mfpWidth = 0; 
                mfpHeight = 0;
                byte[] paramValue = new byte[4];
                int size = 4;
                zkfp2.GetParameters(mDevHandle, 1, paramValue, ref size);
                zkfp2.ByteArray2Int(paramValue, ref mfpWidth);

                size = 4;
                zkfp2.GetParameters(mDevHandle, 2, paramValue, ref size);
                zkfp2.ByteArray2Int(paramValue, ref mfpHeight);

                return new byte[mfpWidth * mfpHeight];
            }
            catch
            {
                return new byte[0];
            }
        }
        /// <summary>
        /// 采集指纹
        /// </summary>
        /// <param name="devHandle"></param>
        /// <param name="imgBuffer"></param>
        /// <param name="template"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        public static bool AcquireFingerprint( byte[] imgBuffer, byte[] template, ref int size)
        {
            Debug.Assert(mDevHandle != IntPtr.Zero);
            try
            {
              int ret=  zkfp2.AcquireFingerprint(mDevHandle, imgBuffer, template, ref size);
                if (ret == zkfp.ZKFP_ERR_OK)
                    return true;
                return false;
            }
            catch (Exception ex)          
            {
                throw new Exception(ex.Message);
            }
        }
        public static bool DBMerge(byte[] temp1, byte[] temp2, byte[] temp3, byte[] regTemp, ref int regTempLen)
        {
            Debug.Assert(mDBHandle != IntPtr.Zero);
            try
            {
                int ret = 0;
                ret = zkfp2.DBMerge(mDBHandle, temp1, temp2, temp3, regTemp, ref regTempLen);
                if (zkfp.ZKFP_ERR_OK == ret)
                    return true;
                return false;
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// 指纹匹配
        /// </summary>
        /// <param name="temp1"></param>
        /// <param name="temp2"></param>
        /// <returns></returns>
        public static bool  DBMatch( byte[] temp1, byte[] temp2)
        {
            Debug.Assert(mDBHandle!=IntPtr.Zero );
            try
            {
                int ret = zkfp2.DBMatch(mDBHandle, temp1, temp2);
                if (ret > 0)
                    return true;
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    

    }
}
