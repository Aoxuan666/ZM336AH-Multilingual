using Seprays.Apparatus.Enum;
using Seprays.Apparatus.Model;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Seprays.Apparatus.Scan
{

    public class Sr700Scanner : IScanner
    {

        private const byte PAGE_END_BIT = 0x0D;
        private string m_strReceived = null;
        public int _timeout = 1500;
        IntPtr m_hComm = IntPtr.Zero;
        private string _portName = string.Empty;
        private int _baudRate = 115200;
        private Parity _parity = Parity.Even;
        private int _dataBits = 8;
        private StopBits _stopBits = StopBits.One;
        private int _writeTimeout = 1200;
        private int _readTimeout = 3000;
        private bool _isopen = false;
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
                return _isopen;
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
            // com1,2,9600,8,1,3000,3000
            // 端口号,校验位,波特率,数据位,停止位,读超时,写超时
            string[] arr = parameter.Split(',');
            
            if(arr.Length > 0) _portName = arr[0];  //_portName;
            if(arr.Length > 1) _parity = (Parity)Convert.ToInt32(arr[1]);  //_parity;
            if (arr.Length > 2) _dataBits = Convert.ToInt32(arr[2]);//_baudRate;
            if (arr.Length > 3) _dataBits = Convert.ToInt32(arr[3]);//_dataBits;
            if (arr.Length > 4) _stopBits = (StopBits)Convert.ToInt32(arr[4]);//_stopBits;
            if (arr.Length > 5) _readTimeout = Convert.ToInt32(arr[5]);//_readTimeout;
            if (arr.Length > 6) _writeTimeout = Convert.ToInt32(arr[6]);//_writeTimeout;

            if (_uart == null) _uart = new SerialPort(_portName, _baudRate, _parity, _dataBits, _stopBits);
        }

        /// <summary>
        /// 打开扫码枪
        /// </summary>
        /// <param name="parameter">格式:端口号,校验位,波特率,数据位,停止位,读超时,写超时</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool Open( string parameter,ref int err)
        {
            //待添加异常信息码
            try
            {
                UpdateParameter(parameter);

                return OpenSerialPort();
            }
            catch (Exception ex)
            {
                _isopen = false;
                throw new Exception(ex.Message);
            }
        }

        private bool OpenSerialPort()
        {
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
                throw new Exception(ex.Message);
            }
            return _isopen;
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
                if (_uart.IsOpen)
                {
                    _uart.Close();
                    _uart.Dispose();   
                }
                _isopen = false;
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
                        //41 4D 4F 4E 0D
                        byte[] TxBuf = new byte[5];
                        TxBuf[0] = 0x41;
                        TxBuf[1] = 0x4D;
                        TxBuf[2] = 0x4F;
                        TxBuf[3] = 0x4E;
                        TxBuf[4] = 0x0D;
                        _uart.Write(TxBuf, 0, 5);
                        byte[] RxBuf = new byte[8];
                        Thread.Sleep(10);
                        for (byte b = 0; b < 60; b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u)))
                        {
                            Thread.Sleep(1);
                            if (_uart.BytesToRead >= 8)
                            {
                                _uart.Read(RxBuf, 0, 8);
                                string dataMsg = Encoding.Default.GetString(RxBuf);
                                dataMsg = dataMsg.Replace("\r", "");
                                if (dataMsg == "OK,AMON")
                                    return true;
                                else
                                {
                                    return false;
                                }
                            }
                        }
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
                        //41 4D 4F 46 46 0D
                        byte[] TxBuf = new byte[6];
                        TxBuf[0] = 0x41;
                        TxBuf[1] = 0x4D;
                        TxBuf[2] = 0x4F;
                        TxBuf[3] = 0x46;
                        TxBuf[4] = 0x46;
                        TxBuf[5] = 0x0D;
                        _uart.Write(TxBuf, 0, 6);
                        byte[] RxBuf = new byte[9];
                        Thread.Sleep(10);
                        for (byte b = 0; b < 60; b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u)))
                        {
                            Thread.Sleep(1);
                            if (_uart.BytesToRead >= 9)
                            {
                                _uart.Read(RxBuf, 0, 9);
                                string dataMsg = Encoding.Default.GetString(RxBuf);
                                dataMsg = dataMsg.Replace("\r", "");
                                if (dataMsg == "OK,AMOFF")
                                    return true;
                                else
                                {
                                    return false;
                                }
                            }
                        }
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
            try
            {
                bar = string.Empty;
                lock (_writeObject)
                {
                    if (Enable)
                    {
                        //4C 4F 4E 0D
                        byte[] TxBuf = new byte[4];
                        TxBuf[0] = 0x4C;
                        TxBuf[1] = 0x4F;
                        TxBuf[2] = 0x4E;
                        TxBuf[3] = 0x0D;
                        _uart.Write(TxBuf, 0, 4);
                        Thread.Sleep(10);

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
                    }
                    else
                    {
                        bar = string.Empty;
                        return false;
                    }
                }
                if(string.IsNullOrEmpty(bar) )
                {

                    return false;
                }

                return true;
            }
            catch 
            {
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
            try
            {
                lock (_writeObject)
                {
                    if (Enable)
                    {
                        //4C 4F 46 46 0D
                        byte[] TxBuf = new byte[5];
                        TxBuf[0] = 0x4C;
                        TxBuf[1] = 0x4F;
                        TxBuf[2] = 0x46;
                        TxBuf[3] = 0x46;
                        TxBuf[4] = 0x0D;
                        _uart.Write(TxBuf, 0, 5);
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
            int retryCnt = 5;

            string txt = $"LON,{paramLibNo.ToString("D2")}";
            List<byte> sendData = new List<byte>();
            sendData.AddRange(Encoding.ASCII.GetBytes(txt));
            sendData.Add(PAGE_END_BIT);
            byte[] datas = sendData.ToArray();

            string result = string.Empty;
            for (int i = 0; i < retryCnt; i++)
            {
                if (Send(datas))
                {
                    bar = ReceiveBar();
                    if (string.IsNullOrEmpty(bar))
                    {
                        Thread.Sleep(200);
                        continue;
                    }

                    return true;
                }
                Thread.Sleep(100);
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
            int retryCnt = 3;
            string txt = $"RB,{paramLibNo.ToString("D2")}{((int)type).ToString("D3")}";
            List<byte> sendData = new List<byte>();
            sendData.AddRange(Encoding.ASCII.GetBytes(txt));
            sendData.Add(PAGE_END_BIT);
            byte[] datas = sendData.ToArray();

            for (int i = 0; i < retryCnt; i++)
            {
                if (Send(datas)) break;// 发送成功则跳出
            }

            datas = null;
            List<string> resultList;
            string result = string.Empty;
            for (int i = 0; i < retryCnt; i++)
            {
                datas = Receive();
                if ((datas?.Length ?? 0) == 0) continue;
                // 接收数据成功,进行解析数据
                result = string.Empty;
                resultList = ParseData(datas);
                // 从后向前找(找最新回复的),找到第一个读参数OK的
                for (int j = resultList.Count - 1; j >= 0; j--)
                {
                    if (resultList[j].StartsWith("OK,RB,"))// 找到第一个符合条件的
                    {
                        result = resultList[j];
                        break;
                    }
                }
                if (string.IsNullOrWhiteSpace(result)) continue;
                string[] arr = result.Split(',');
                return arr[2];
            }
            return string.Empty;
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
                if (datas[pos] == PAGE_END_BIT) {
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

        /// <summary>
        /// 接收数据
        /// </summary>
        /// <returns></returns>
        private byte[] Receive()
        {
            try
            {
                if (!_uart.IsOpen)
                {
                    if (!OpenSerialPort())
                        return null;
                }
                lock (_writeObject)
                {
                    int len, size, pos = 0;
                    byte[] datas = new byte[10 * 1024];

                    DateTime startTime = DateTime.Now;
                    do
                    {
                        len = _uart.BytesToRead;
                        if (len > 0)
                        {
                            size = _uart.Read(datas, pos, len);
                            pos += size;
                            startTime = DateTime.Now;
                        }
                        else {
                            Thread.Sleep(50);
                        }
                    } while ((DateTime.Now - startTime).TotalMilliseconds < 3000);

                    return datas.Take(pos).ToArray();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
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

        /// <summary>
        /// 发送数据
        /// </summary>
        /// <returns></returns>
        private bool Send(byte[] datas)
        {
            try
            {
                if (!_uart.IsOpen)
                {
                    if (!OpenSerialPort())
                        return false;
                }
                lock (_writeObject)
                {
                    try
                    {
                        int len = datas.Length;
                        lock (_writeObject)
                        {
                            _uart.DiscardInBuffer();
                            _uart.DiscardOutBuffer();
                            _uart.Write(datas, 0, len);
                        }
                        return true;
                    }
                    catch { return false; }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public string GetLastErr()
        {
            string strErr = "";
            return strErr;
        }
    }
}
