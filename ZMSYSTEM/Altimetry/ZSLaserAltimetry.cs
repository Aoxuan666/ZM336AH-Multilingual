using ApeFree.CodePlus.Algorithm.CRC;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ZMSYSTEM.Altimetry
{
    public class ZSLaserAltimetry
    {
        private static SerialPort _uart;
        private static int _writeTimeout = 1200;
        private static int _readTimeout = 3000;
        private static bool _isopen = false;
        /// <summary>
        /// 写锁
        /// </summary>
        private static object _writeObject = new object();
        /// <summary>
        /// 打开
        /// </summary>
        /// <returns></returns>
        public static bool Open(string portName)
        {
            if (_uart == null) _uart = new SerialPort(portName, 9600, Parity.None, 8, StopBits.One);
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

        public static bool GetLaserValue(int index,ref int value)
        {
            value = 0;
            try
            {
                lock (_writeObject)
                {
                    byte[] crcBuf = new byte[6];
                    byte[] TxBuf = new byte[8];
                    TxBuf[0] = 0x01;
                    TxBuf[1] = 0x04;
                    TxBuf[2] = 0x00;
                    TxBuf[3] = (byte)(index - 1);
                    TxBuf[4] = 0x00;
                    TxBuf[5] = 0x01;
                    var crc = new Crc(CrcModel.CRC16_MODBUS);
                    Array.Copy(TxBuf, crcBuf, 6);
                    byte[] cmd = crc.Calculate(crcBuf);
                    TxBuf[6] = cmd[1];
                    TxBuf[7] = cmd[0];
                    _uart.Write(TxBuf, 0, 8);
                    byte[] RxBuf = new byte[8];
                    Thread.Sleep(10);
                    for (byte b = 0; b < 60; b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u)))
                    {
                        Thread.Sleep(1);
                        if (_uart.BytesToRead >= 7)
                        {
                            _uart.Read(RxBuf, 0, 7);
                            int value1 = RxBuf[3] * 256 + RxBuf[4];
                            //解析数据
                            if (value1 > 10000)
                            {
                                int wan = value1 / 10000;//这个代表小数点位数
                                int qian = (value1 % 10000) / 1000;
                                int bai = (value1 % 1000) / 100;
                                int shi = (value1 % 100) / 10;
                                int ge = (value1 % 10);
                                //if (wan == 3) //临时写法
                                //{
                                    value = (qian * 1000 + bai * 100 + shi * 10 + ge) ;
                                //}
                                //else if(wan == 2)
                                //{
                                //    value = (qian * 1000 + bai * 100 + shi * 10 + ge) / 100;
                                //}
                                //else if (wan == 1)
                                //{
                                //    value = (qian * 1000 + bai * 100 + shi * 10 + ge) / 10;
                                //}
                            }
                            else if (value1 < 10000)
                            {
                                value = value1;//* 0.001f;
                            }

                            return true;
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
    }
}
