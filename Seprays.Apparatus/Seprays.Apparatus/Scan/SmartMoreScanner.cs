using Seprays.Apparatus.Enum;
using Seprays.Apparatus.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Seprays.Apparatus.Scan
{
    public class SmartMoreScanner : IScanner
    {
        private string IpAddress = "169.254.153.0";
        private int Port = 15000;
        private Socket _socket = null;

        private const byte PAGE_END_BIT = 0x0D;
        private string m_strReceived = null;
        public int _timeout = 1500;
        IntPtr m_hComm = IntPtr.Zero;
        
        private int _writeTimeout = 1200;
        private int _readTimeout = 1500;
        private bool _enable = true;
        private SerialPort _uart;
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
                return _socket?.Connected ?? false;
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
            // 169.254.153.0,15000,2000,2000
            // IP地址,端口,读超时,写超时
            string[] arr = parameter.Split(',');

            if (arr.Length > 0) IpAddress = arr[0];  //ip address;
            if (arr.Length > 1)
            {
                if (!int.TryParse(arr[1], out Port)) Port = 15000;
            }
            if (arr.Length > 2) _readTimeout = Convert.ToInt32(arr[5]);//_readTimeout;
            if (arr.Length > 3) _writeTimeout = Convert.ToInt32(arr[6]);//_writeTimeout;

            if (null == _socket) _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            _socket.ReceiveTimeout = _readTimeout;
            _socket.SendTimeout = _writeTimeout;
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
                if(parameter != null)
                    UpdateParameter(parameter);

                return Connect();
            }
            catch (Exception ex)
            {
                //_isopen = false;
                throw new Exception(ex.Message);
            }
        }

        private bool Connect()
        {
            try
            {
                if (!(_socket?.Connected ?? false))
                {
                    _socket?.Close();
                    _socket = null;
                }
            }
            catch { }
            try
            {
                if (null == _socket)
                {
                    _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    _socket.ReceiveTimeout = _readTimeout;
                    _socket.SendTimeout = _writeTimeout;
                }
            }
            catch { }
            try
            {
                _socket.Connect(new IPEndPoint(IPAddress.Parse(IpAddress), Port));
                WriteLoggerFile($"Scan Code Connect:{IpAddress}:{Port}");
            }
            catch { }
            return true;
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
                if (_socket.Connected)
                {
                    _socket.Close();
                    _socket = null;
                }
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
                        string cmd = "@OPAIM";
                        byte[] TxBuf = Encoding.UTF8.GetBytes(cmd);

                        Send(TxBuf);
                    }
                    else
                    {
                        return false;
                    }
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return true;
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
                        string cmd = "@CLAIM";
                        byte[] TxBuf = Encoding.UTF8.GetBytes(cmd);

                        Send(TxBuf);
                        //_socket.Send(TxBuf, 0, TxBuf.Length, SocketFlags.None);
                    }
                    else
                    {
                        return false;
                    }
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return true;
        }

        /// <summary>
        /// 扫描二维码
        /// </summary>
        /// <param name="bar"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool StartScanner(ref string bar, ref int err)
        {
            try
            {
                WriteLoggerFile($"StartScanner");
                bar = string.Empty;
                lock (_writeObject)
                {
                    if (Enable)
                    {
                        string cmd = "start";
                        byte[] TxBuf = Encoding.UTF8.GetBytes(cmd);

                        WriteLoggerFile($"StartScanner >> {TxBuf}");
                        Send(TxBuf);
                        WriteLoggerFile($"StartScanner >> {TxBuf}  > END");
                        //  _uart.Write(TxBuf, 0, TxBuf.Length);
                        // Thread.Sleep(10);

                        byte[] buffer = ReceiveBarData(_socket);
                        bar = Encoding.UTF8.GetString(buffer);
                    }
                    else
                    {
                        bar = string.Empty;
                        return false;
                    }
                }
                if (string.IsNullOrEmpty(bar))
                {
                    return false;
                }

                return true;
            }
            catch(Exception ex)
            {
                WriteLoggerFile(ex.Message);
                return false;
            }
        }

        /// <summary>
        /// 接收条码数据
        /// </summary>
        /// <returns></returns>
        private byte[] ReceiveBarData(Socket socket)
        {
            int pos = 0, datasLen;
            List<byte> datas = new List<byte>();
            DateTime startTime = DateTime.Now;
            int timeOut = 5 * 1000;

            int sepIndex = 0;// 分隔符索引
            // 扫码数据结构 <<length_code>>  <<12_0123456789AB>>
            while (true)
            {
                if ((DateTime.Now - startTime).TotalMilliseconds >= timeOut) break;

                datas.AddRange(Receive(socket));
                if (datas.Count == 0) { Thread.Sleep(50); continue; }

                while (datas.Count > 1 && (datas[0] != '<' || datas[1] != '<'))
                {
                    datas.RemoveAt(0);
                }
                if (datas[0] != '<' || datas[1] != '<') { Thread.Sleep(50); continue; }

                for (int i = 0; i < datas.Count; i++)
                {
                    if (datas[i] != '_') continue;
                    sepIndex = i;
                    break;
                }

                byte[] dataArr = datas.ToArray();
                byte[] tmp = new byte[sepIndex - 2];
                Array.Copy(dataArr, 2, tmp, 0, tmp.Length);
                datasLen = int.Parse(Encoding.UTF8.GetString(tmp));// 内容长度
                // 返回的数据是UTF-8编码的字符串
                string asciiCode = Encoding.UTF8.GetString(dataArr);

                if (datasLen != asciiCode.Length - sepIndex - 3) { Thread.Sleep(50); continue; }

                tmp = new byte[dataArr.Length - sepIndex - 3];
                Array.Copy(dataArr, sepIndex + 1, tmp, 0, tmp.Length);

                return tmp;
            }
            return null;
        }

        /// <summary>
        /// 停止扫码
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool StopScanner(ref int err)
        {
            try
            {
                lock (_writeObject)
                {
                    if (Enable)
                    {
                        byte[] TxBuf = Encoding.UTF8.GetBytes("stop");
                        Send(TxBuf);
                    }
                }

            }
            catch
            {
                return false;
            }

            return true;
        }

        public bool StartScanner(int paramLibNo, ref string bar, ref int err)
        {
            int retryCnt = 3;
            string txt = $"@SETM{paramLibNo.ToString("D2")}";
            Send(Encoding.UTF8.GetBytes(txt));

            for (int i = 0; i < retryCnt; i++) 
            {
                if (StartScanner(ref bar, ref err)) return true;
                Thread.Sleep(50);
            }
            return false;
        }

        /// <summary>
        /// 根据参数库号读取参数库信息
        /// </summary>
        /// <param name="paramLibNo"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public ScanParamModel ReadParamLib(int paramLibNo, ref int err)
        {
            // 思谋不支持读取参数库信息
            return null;

            //ScanParamModel param = new ScanParamModel();
            //int tmp = 0;
            //string data = ReadParamLib(paramLibNo, Sr700ParamTypeEnum.ALTERNATE_MODE);
            //if (!int.TryParse(data, out tmp)) tmp = 0;
            //param.IsAlternateMode = tmp == 1;

            //data = ReadParamLib(paramLibNo, Sr700ParamTypeEnum.EXPOSURE_TIME);
            //if (!int.TryParse(data, out tmp)) tmp = 0;
            //param.ExposureTime = tmp * 30;

            //data = ReadParamLib(paramLibNo, Sr700ParamTypeEnum.SCAN_AREA);
            ////  Console.WriteLine(data);
            //param.ScanArea = new ScanAreaModel(data);

            //data = ReadParamLib(paramLibNo, Sr700ParamTypeEnum.BARCODE_TYPE);
            //if (!int.TryParse(data, out tmp)) tmp = 0;
            //param.BarcodeType = (BarcodeTypeEnum)tmp;

            //return param;
        }


        /// <summary>
        /// 解析数据
        /// </summary>
        /// <param name="datas"></param>
        /// <returns></returns>
        private List<string> ParseData(byte[] datas)
        {
            List<string> result = new List<string>();
            if ((datas?.Length ?? 0) == 0) return result;
            int pos = 0;
            List<byte> subPage = new List<byte>();
            while (pos < datas.Length)
            {
                // 遇到结束位时,判断子包长度是否为空，不为空则解析并存到结果集中,并清空子包列表
                if (datas[pos] == PAGE_END_BIT)
                {
                    pos++;
                    if (subPage.Count == 0) continue;
                    result.Add(Encoding.ASCII.GetString(subPage.ToArray()));
                    subPage.Clear();
                    continue;
                }
                subPage.Add(datas[pos]);// 将字节放到子包列表中
                pos++;
            }
            return result;
        }


        private byte[] Receive(Socket socket)
        {
            int pos = 0, len = 0;
            byte[] datas = new byte[1024];
            while (true)
            {
                len = socket.Receive(datas, pos, datas.Length - pos, SocketFlags.None);
                pos += len;
                if (len != 0) break;
                Thread.Sleep(100);
            }
            byte[] result = new byte[pos];
            Array.Copy(datas, 0, result, 0, pos);

            WriteLoggerFile($"Receive << {Encoding.UTF8.GetString(result)}");
            return result;
        }

        private string ReceiveBar()
        {
            string bar = "";
            for (; ; )
            {
                DateTime tsStart = DateTime.Now;
                if (_uart.IsOpen)
                {
                    byte syncByte = 0x00;
                    try
                    {
                        syncByte = (byte)_uart.ReadByte();
                    }
                    catch (TimeoutException)
                    {
                        break;
                    }
                    catch
                    {

                    }

                    int pktlen = _uart.BytesToRead;
                    List<byte> pkt = new List<byte>();
                    int bytesToRead = pktlen;
                    while (bytesToRead > 0)
                    {
                        try
                        {
                            byte[] buffer = new byte[pktlen + 1];
                            buffer[0] = syncByte;
                            int cnt = _uart.Read(buffer, 1, bytesToRead);
                            byte[] tmp = new byte[cnt + 1];
                            Array.Copy(buffer, 0, tmp, 0, tmp.Length);
                            bar = Encoding.Default.GetString(tmp);
                            //判断包的完整性
                            if (tmp[tmp.Length - 1] != 0x0D)
                            {
                                List<byte> msg1 = new List<byte>();
                                for (; ; )
                                {
                                    byte byteData = (byte)_uart.ReadByte();
                                    msg1.Add(byteData);
                                    if (byteData == 0x0D) break;
                                }
                                string messg = bar + Encoding.Default.GetString(msg1.ToArray());
                                pkt.AddRange(Encoding.Default.GetBytes(messg));
                                bytesToRead -= cnt;
                            }
                            else
                            {
                                pkt.AddRange(tmp);
                                bytesToRead -= cnt;
                            }

                        }
                        catch (TimeoutException)
                        {
                            ;
                        }
                        catch
                        {
                            ;
                        }
                        // 超时后将包丢弃
                        if ((DateTime.Now - tsStart).TotalMilliseconds > _timeout)
                        {
                            pkt = null;
                            break;
                        }
                    }
                    if (pkt != null)
                    {
                        bar = Encoding.Default.GetString(pkt.ToArray());
                        break;
                    }
                    if ((DateTime.Now - tsStart).TotalMilliseconds > _timeout)
                    {
                        pkt = null;
                        break;
                    }

                }
                else
                {
                    break;
                }

            }
            return bar;
        }

        private void Send(byte[] datas)
        {
            if (!(_socket?.Connected ?? false)) Connect();
            int len = datas.Length, pos = 0;
            while (pos < len)
            {
                pos += _socket.Send(datas, pos, len - pos, SocketFlags.None);
            }
        }

        private void WriteLoggerFile(string txt)
        {
            //MessageBox.Show(txt);
            string path = "D:\\sanCode.log";
            File.AppendAllText(path, $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")} >> {txt}\r\n");
        }
        public string GetLastErr()
        {
            string strErr = "";
            return strErr;
        }

        ///// <summary>
        ///// 发送数据
        ///// </summary>
        ///// <returns></returns>
        //private bool Send(byte[] datas)
        //{
        //    try
        //    {
        //        if (!_uart.IsOpen)
        //        {
        //            if (!OpenSerialPort())
        //                return false;
        //        }
        //        lock (_writeObject)
        //        {
        //            try
        //            {
        //                int len = datas.Length;
        //                lock (_writeObject)
        //                {
        //                    _uart.DiscardInBuffer();
        //                    _uart.DiscardOutBuffer();
        //                    _uart.Write(datas, 0, len);
        //                }
        //                return true;
        //            }
        //            catch { return false; }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //}
    }
}
