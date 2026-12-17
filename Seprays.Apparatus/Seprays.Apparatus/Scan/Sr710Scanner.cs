using Seprays.Apparatus.Enum;
using Seprays.Apparatus.Model;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Keyence.AutoID.SDK;
namespace Seprays.Apparatus.Scan
{

    public class Sr710Scanner : IScanner
    {

        private string IpAddress = "169.254.153.0";
        private int Port = 15000;
         private ReaderAccessor m_reader = new ReaderAccessor();
        private const byte PAGE_END_BIT = 0x0D;
        public int _timeout = 1500;
        private int _writeTimeout = 1200;
        private int _readTimeout = 3000;
        private bool _isopen = false;
        private bool _enable = true;
    
        /// <summary>
        /// 写锁
        /// </summary>
        private object _writeObject = new object();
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
        /// 写超时
        /// </summary>
        public int WriteTimeout
        {
            set
            {
                _writeTimeout = value;
            }
            get
            {
                return _writeTimeout;
            }
        }
        /// <summary>
        /// 读超时
        /// </summary>
        public int ReadTimeout
        {
            set
            {
                _readTimeout = value;
            }
            get
            {
                return _readTimeout;
            }
        }

        /// <summary>
        /// 更新参数
        /// </summary>
        /// <param name="parameter">格式:端口号,校验位,波特率,数据位,停止位,读超时,写超时</param>
        public void UpdateParameter(string parameter)
        {
            if (string.IsNullOrWhiteSpace(parameter)) return;
            string[] arr = parameter.Split(',');

            if (arr.Length > 0) IpAddress = arr[0];  //ip address;
            if (arr.Length > 1)
            {
                if (!int.TryParse(arr[1], out Port)) Port = 15000;
            }
            if (arr.Length > 2) _readTimeout = Convert.ToInt32(arr[5]);//_readTimeout;
            if (arr.Length > 3) _writeTimeout = Convert.ToInt32(arr[6]);//_writeTimeout;

            //if (null == _socket) _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            //_socket.ReceiveTimeout = _readTimeout;
            //_socket.SendTimeout = _writeTimeout;
        }

        /// <summary>
        /// 打开扫码枪
        /// </summary>
        /// <param name="parameter">格式:端口号,校验位,波特率,数据位,停止位,读超时,写超时</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool Open(string parameter, ref int err)
        {
            //待添加异常信息码
            try
            {
                UpdateParameter(parameter);
                m_reader.IpAddress = IpAddress;
                _isopen = m_reader.Connect();
               return _isopen;

            }
            catch (Exception ex)
            {
                _isopen = false;
                throw new Exception(ex.Message);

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
                m_reader.Disconnect();
                return true;
            }
            catch
            {

                return false;
            }
        }

        /// <summary>
        ///  打开激光
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool TurnOnLaser(ref int err)
        {

            try
            {
                lock (_writeObject)
                {
                    if (Enable)
                    {
                        string receivedData = m_reader.ExecCommand("AMON", _readTimeout);
                        Thread.Sleep(20);
                        receivedData = receivedData.Replace("\r", "");
                        if (receivedData == "OK,AMON")
                            return true;
                        else
                        {
                            return false;
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return false;
        }

        /// <summary>
        ///  关闭激光
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool TurnOffLaser(ref int err)
        {
            try
            {
                lock (_writeObject)
                {
                    if (Enable)
                    {
                        string receivedData = m_reader.ExecCommand("AMOFF", _readTimeout);
                        Thread.Sleep(20);
                        receivedData = receivedData.Replace("\r", "");
                        if (receivedData == "OK,AMOFF")
                            return true;
                        else
                        {
                            return false;
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return false;
        }

        /// <summary>
        /// 扫描二维码
        /// </summary>
        /// <param name="bar"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool StartScanner(ref string bar, ref int err)
        {
            bar = "";
            try
            {
                bar = m_reader.ExecCommand("LON", _readTimeout);
                if (bar == "") return false;

                else
                    return true;
            }
            catch
            {
                err = (int)m_reader.LastErrorInfo;
                return false;
            }
        }

        /// <summary>
        /// 停止扫码
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool StopScanner(ref int err)
        {
            m_reader.ExecCommand("LOFF");
           
            //string reult;
            //try
            //{
            //    reult = m_reader.ExecCommand("LOFF", _readTimeout);
            //    Thread.Sleep(20);
            //    reult = reult.Replace("\r", "");
            //    if (reult == " OK,LOFF")
            //        return true;
            //    else
            //    {
            //        return false;
            //    }
            //}
            //catch
            //{
            //    return false;
            //}

            return true;
        }

        public bool StartScanner(int paramLibNo, ref string bar, ref int err)
        {
            bar = m_reader.ExecCommand("LON", _readTimeout);
            return true;


        }

        /// <summary>
        /// 根据参数库号读取参数库信息
        /// </summary>
        /// <param name="paramLibNo"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public ScanParamModel ReadParamLib(int paramLibNo, ref int err)
        {
            ScanParamModel param = new ScanParamModel();
            int tmp = 0;
            string data = ReadParamLib(paramLibNo, Sr700ParamTypeEnum.ALTERNATE_MODE);
            if (!int.TryParse(data, out tmp)) tmp = 0;
            param.IsAlternateMode = tmp == 1;

            data = ReadParamLib(paramLibNo, Sr700ParamTypeEnum.EXPOSURE_TIME);
            if (!int.TryParse(data, out tmp)) tmp = 0;
            param.ExposureTime = tmp * 30;

            data = ReadParamLib(paramLibNo, Sr700ParamTypeEnum.SCAN_AREA);
            //  Console.WriteLine(data);
            param.ScanArea = new ScanAreaModel(data);

            data = ReadParamLib(paramLibNo, Sr700ParamTypeEnum.BARCODE_TYPE);
            if (!int.TryParse(data, out tmp)) tmp = 0;
            param.BarcodeType = (BarcodeTypeEnum)tmp;

            return param;
        }

        /// <summary>
        /// 读取参数库数据
        /// </summary>
        /// <param name="paramLibNo"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        private string ReadParamLib(int paramLibNo, Sr700ParamTypeEnum type)
        {

            string txt = $"RB,{paramLibNo.ToString("D2")}{((int)type).ToString("D3")}";

            string result = string.Empty;

            result = m_reader.ExecCommand(txt, _readTimeout);

            if (result.StartsWith("OK,RB,"))
                return result;
            else
                return string.Empty;


        }


        public string GetLastErr()
        {
            string strErr = "";
            ErrorCode err = m_reader.LastErrorInfo;
            strErr = err.ToString();
            return strErr;
        }


    }

   
           
}
