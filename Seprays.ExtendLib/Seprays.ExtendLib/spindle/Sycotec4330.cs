using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Seprays.Monitor.spindle
{
    public class Sycotec4330 : ISpindleMonitor
    {

        private bool _isopen = false;
        private const byte PAGE_END_BIT = 0x0D;
        private string m_strReceived = null;
        public int _timeout = 1500;
        IntPtr m_hComm = IntPtr.Zero;
        private string _portName = string.Empty;
        private int _baudRate = 115200;
        private Parity _parity = Parity.None;
        private int _dataBits = 8;
        private StopBits _stopBits = StopBits.One;
        private int _writeTimeout = 1200;
        private int _readTimeout = 3000;
        private string _strErrMsg = "";
        private SerialPort _uart;
        private object _lock = new object();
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
        /// 读取超时时常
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
        /// 串口名称
        /// </summary>
        public string PortName
        {
            set
            {
                _portName = value;
            }
            get
            {
                return _portName;
            }


        }
        /// <summary>
        /// 波特率
        /// </summary>
        public int BaudRate
        {
            set
            {
                _baudRate = value;
            }
            get
            {
                return _baudRate;
            }

        }
        /// <summary>
        /// 奇偶校验位
        /// </summary>
        public Parity Parity
        {
            set
            {
                _parity = value;
            }
            get
            {
                return _parity;
            }

        }
        public string strErrMsg
        {
            get
            {
                return _strErrMsg;
            }
        }
        /// <summary>
        /// 停止位
        /// </summary>
        public StopBits StopBits
        {
            set
            {
                _stopBits = value;
            }
            get
            {
                return _stopBits;
            }
        }
        /// <summary>
        /// 数据位
        /// </summary>
        public int DataBits
        {
            set
            {
                _dataBits = value;
            }
            get
            {
                return _dataBits;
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
        public bool InitParameter(string parameter)
        {
            _strErrMsg = "";
            if (string.IsNullOrWhiteSpace(parameter))
            {
                _strErrMsg = "参数为空或者是空格";
                return false;
            }
            // com1,2,9600,8,1,3000,3000
            // 端口号,校验位,波特率,数据位,停止位,读超时,写超时
            string[] arr = parameter.Split(',');
            try
            {

                if (arr.Length > 0) _portName = arr[0];  //_portName;
                if (arr.Length > 1) _parity = (Parity)Convert.ToInt32(arr[1]);  //_parity;
                if (arr.Length > 2) _dataBits = Convert.ToInt32(arr[2]);//_baudRate;
                if (arr.Length > 3) _dataBits = Convert.ToInt32(arr[3]);//_dataBits;
                if (arr.Length > 4) _stopBits = (StopBits)Convert.ToInt32(arr[4]);//_stopBits;
                if (arr.Length > 5) _readTimeout = Convert.ToInt32(arr[5]);//_readTimeout;
                if (arr.Length > 6) _writeTimeout = Convert.ToInt32(arr[6]);//_writeTimeout;

                if (_uart == null) _uart = new SerialPort(_portName, _baudRate, _parity, _dataBits, _stopBits);
            }
            catch(Exception e)
            {
                _strErrMsg = e.ToString();

            }
            return true;
        }
        private bool OpenSerialPort()
        {
            _strErrMsg = "";
            if (_uart == null) _uart = new SerialPort(_portName, _baudRate, _parity, _dataBits, _stopBits);
            if (_uart.IsOpen)
            {
                try
                {
                    _uart.Close();
                }
                catch { _uart = null; }
            }
            try
            {
                _uart.ReadTimeout = _readTimeout;
                _uart.WriteTimeout = _writeTimeout;
                _uart.Open();
                _isopen = _uart.IsOpen;
            }
            catch (Exception ex)
            {
                _isopen = false;
                _strErrMsg = ex.ToString(); 
            }
            return _isopen;
        }
        public bool Open(string parameter)
        {
            _strErrMsg ="";

            try
            {
                if(parameter!=null) InitParameter(parameter);
               return OpenSerialPort();
            }
            catch (Exception e)
            {
                _isopen = false;
                _strErrMsg = e.ToString();
                return _isopen;
            }
          
        }
        public bool Close()
        {
            _strErrMsg = "";
            try
            {
                if (_uart.IsOpen)
                {
                    _uart.Close();
                    _uart.Dispose();
                }
                _isopen = false;
                return true;
            }
            catch(Exception e)
            {
                _strErrMsg = e.ToString();
                return false;
            }
        }


        public bool QuerySpeed(ref int speed)
        {
            _strErrMsg = "";
            speed = -1;
            try
            {
                if (_uart == null || !_uart.IsOpen)
                {
                    _strErrMsg = "端口没初始或者没有打开";
                    return false;
                }
          
                //获取速度
                byte[] TxBuf = new byte[1];
                TxBuf[0] = 0x42;
                //AppendLog("设置速度 " + speed + " : " + ToHexString(TxBuf));
              
                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();

                SendCmd(TxBuf);
                Thread.Sleep(20);

                byte[] RxBuf = new byte[3];
                for (byte b = 0; b < 60; b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u)))
                {
                    Thread.Sleep(1);
                    if (_uart.BytesToRead >= 3)
                    {
                        _uart.Read(RxBuf, 0, 3);
                  
                        //解析 指令是否成功
                        if (RxBuf[0] == 0xC2)
                        {
                            byte[] command2 = new byte[2] { RxBuf[2], RxBuf[1] };
                            speed = (int)Math.Ceiling((command2[0] * 256 + command2[1]) * 10.00);
                            return true;
                        }
                        else
                        {
                            _strErrMsg = "返回格式错误";

                            return false;
                        }

                    }
                }

            }
            catch (Exception ex)
            {
                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();
                _strErrMsg = ex.ToString();
            }
         
            return false;
        }

        public bool QueryCurrentW(ref int currW)
        {
            _strErrMsg = "";
            currW = -1;
            try
            {
                if (_uart == null || !_uart.IsOpen)
                {
                    _strErrMsg = "端口没初始或者没有打开";
                    return false;
                }

                //获取速度
                byte[] TxBuf = new byte[1];
                TxBuf[0] = 0x70;
                //AppendLog("设置速度 " + speed + " : " + ToHexString(TxBuf));

                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();

                SendCmd(TxBuf);
                Thread.Sleep(20);

                byte[] RxBuf = new byte[3];
                for (byte b = 0; b < 60; b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u)))
                {
                    Thread.Sleep(1);
                    if (_uart.BytesToRead >= 3)
                    {
                        _uart.Read(RxBuf, 0, 3);

                        //解析 指令是否成功
                        if (RxBuf[0] == 0x07)
                        {
                            byte[] command2 = new byte[2] { RxBuf[2], RxBuf[1] };
                            currW = (int)Math.Ceiling((command2[0] * 256 + command2[1]) * 10.00);
                            return true;
                        }
                        else
                        {
                            _strErrMsg = "返回格式错误";
                            return false;
                        }

                    }
                }

            }
            catch (Exception ex)
            {
                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();
                _strErrMsg = ex.ToString();
            }
          
            return false;
        }

        public bool QueryCurrentV(ref float currV)
        {
            _strErrMsg = "";
            currV = -1;
            try
            {
                if (_uart == null || !_uart.IsOpen)
                {
                    _strErrMsg = "端口没初始或者没有打开";
                    return false;
                }

                //获取速度
                byte[] TxBuf = new byte[1];
                TxBuf[0] = 0x72;
                //AppendLog("设置速度 " + speed + " : " + ToHexString(TxBuf));

                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();

                SendCmd(TxBuf);
                Thread.Sleep(20);

                byte[] RxBuf = new byte[3];
                for (byte b = 0; b < 60; b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u)))
                {
                    Thread.Sleep(1);
                    if (_uart.BytesToRead >= 3)
                    {
                        _uart.Read(RxBuf, 0, 3);

                        //解析 指令是否成功
                        if (RxBuf[0] == 0x27)
                        {
                            byte[] command2 = new byte[2] { RxBuf[2], RxBuf[1] };
                            currV = (float)Math.Round((command2[0] * 256 + command2[1]) * 0.1,2);
                            return true;
                        }
                        else
                        {
                            _strErrMsg = "返回格式错误";
                            return false;
                        }

                    }
                }

            }
            catch (Exception ex)
            {
                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();
                _strErrMsg = ex.ToString();
            }

            return false;
        }

        public bool QueryCurrentI(ref float currI)
        {
            _strErrMsg = "";
            currI = -1;
            try
            {
                if (_uart == null || !_uart.IsOpen)
                {
                    _strErrMsg = "端口没初始或者没有打开";
                    return false;
                }

                //获取电流
                byte[] TxBuf = new byte[1];
                TxBuf[0] = 0x74;
              

                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();

                SendCmd(TxBuf);
                Thread.Sleep(20);

                byte[] RxBuf = new byte[3];
                for (byte b = 0; b < 60; b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u)))
                {
                    Thread.Sleep(1);
                    if (_uart.BytesToRead >= 3)
                    {
                        _uart.Read(RxBuf, 0, 3);

                        //解析 指令是否成功
                        if (RxBuf[0] == 0x47)
                        {
                            byte[] command2 = new byte[2] { RxBuf[2], RxBuf[1] };
                            currI = (float)Math.Round((command2[0] * 256 + command2[1]) * 0.1,2);
                            return true;
                        }
                        else
                        {
                            _strErrMsg = "返回格式错误";
                            return false;
                        }

                    }
                }

            }
            catch (Exception ex)
            {
                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();
                _strErrMsg = ex.ToString();
            }

            return false;
        }

        public bool QueryCurrentT(ref int currT)
        {
            _strErrMsg = "";
            currT = -1;
            try
            {
                if (_uart == null || !_uart.IsOpen)
                {
                    _strErrMsg = "端口没初始或者没有打开";
                    return false;
                }

                //获取速度
                byte[] TxBuf = new byte[1];
                TxBuf[0] = 0x75;
                //AppendLog("设置速度 " + speed + " : " + ToHexString(TxBuf));

                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();

                SendCmd(TxBuf);
                Thread.Sleep(20);

                byte[] RxBuf = new byte[3];
                for (byte b = 0; b < 60; b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u)))
                {
                    Thread.Sleep(1);
                    if (_uart.BytesToRead >= 3)
                    {
                        _uart.Read(RxBuf, 0, 3);

                        //解析 指令是否成功
                        if (RxBuf[0] == 0x57)
                        {
                            byte[] command2 = new byte[2] { RxBuf[2], RxBuf[1] };
                            currT = (int)Math.Ceiling((command2[0] * 256 + command2[1])*1.0);
                            return true;
                        }
                        else
                        {
                            _strErrMsg = "返回格式错误";
                            return false;
                        }

                    }
                }

            }
            catch (Exception ex)
            {
                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();
                _strErrMsg = ex.ToString();
            }

            return false;
        }

        private void SendCmd(byte[] cmd)
        {
            lock (_lock)
            {
                _uart.Write(cmd, 0, cmd.Length);
                Thread.Sleep(50);
            }
        }
    }
}
