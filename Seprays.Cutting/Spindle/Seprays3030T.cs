using ApeFree.CodePlus.Algorithm.CRC;
using Seprays.Cutting.Interface;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Seprays.Cutting.Spindle
{
    /// <summary>
    /// 临时命名 自研控制器
    /// </summary>
    public class Seprays3030T : ISepraysSpindle
    {

        private bool _isOpen;
        private bool _isStart;
        private SerialPort _uart;
        private string _portName = string.Empty;
        private int _type = 0;
        private int _runSpeed=38;
        private int _idleSpeed=15;
        private int _maxSpeed = 60000;
        private int _minSpeed = 0;
        /// <summary>
        /// 主轴控制器是否打开
        /// </summary>
        public bool IsOpen
        {
            get { return _isOpen; }
        }

        public bool IsStart
        {
            get { return _isStart; }
        }

        public int RunSpeed
        {
            get { return _runSpeed; }
            set { _runSpeed = value; }
        }

        public int IdleSpeed
        {
            get { return _idleSpeed; }
            set { _idleSpeed = value; }
        }
        /// <summary>
        /// 最高转速
        /// </summary>
        public int MaxSpeed
        {
            get { return _maxSpeed; }
        }

        /// <summary>
        /// 最低转速   
        /// </summary>
        public int MinSpeed
        {
            get { return _minSpeed; }
        }
        /// <summary>
        /// 连接控制器
        /// </summary>
        /// <param name="param">端口号</param>
        /// <returns></returns>
        public bool Connect(object portName)
        {
            try
            {
                //当前为串口控制

                if (string.IsNullOrWhiteSpace((string)portName)) return false;
                // com1,2,9600,8,1,3000,3000
                // 端口号,校验位,波特率,数据位,停止位,读超时,写超时
                _uart = new SerialPort();
                _uart.PortName = (string)portName;
                _uart.BaudRate = 9600;
                _uart.DataBits = 8;
                _uart.Parity = Parity.None;
                _uart.StopBits = StopBits.One;
                _uart.ReadTimeout = 1000;
                _uart.WriteTimeout = 1000;
                if (_uart.IsOpen)
                {
                    _uart.Close();
                }
                _uart.Open();

                _isOpen = _uart.IsOpen;
                if (_isOpen)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }
        public bool DisConnect()
        {
            if (_uart.IsOpen)
            {
                _uart.Close();
                _uart.Dispose();
            }
            return true;
        }

        /// <summary>
        ///  打开主轴
        /// </summary>
        /// <param name="receive"></param>
        /// <returns></returns>
        public bool OpenSpindle()
        {
            try
            {
                if (_uart == null || !_uart.IsOpen)
                {
                    throw new NotImplementedException();
                }
                int reset = 0;
                var crc = new Crc(CrcModel.CRC8);
                //先设置电机 
                //再打开主轴
                byte[] TxBuf = new byte[5];
                byte[] crcBuf = new byte[4];
                TxBuf[0] = 0xFF;
                TxBuf[1] = 0xFD;
                TxBuf[2] = 0x01;
                TxBuf[3] = 0x00;
                Array.Copy(TxBuf, crcBuf, 4);
                byte[] cmd = crc.Calculate(crcBuf);
                TxBuf[4] = cmd[0];
               // _uart.Write(TxBuf, 0, 5);
                TxBuf[0] = 0xFF;
                TxBuf[1] = 0xFF;
                TxBuf[2] = 0xFE;
                TxBuf[3] = 0xFF;
                TxBuf[4] = 0xCB;
                _uart.Write(TxBuf, 0, 5);
                Thread.Sleep(800);
                SetSpeed(RunSpeed);
               
            RE:
                //_uart.DiscardInBuffer();
                //Thread.Sleep(200);
         
                byte[] RxBuf = new byte[5];
                for (byte b = 0; b < 60; b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u)))
                {
                    Thread.Sleep(1);
                    if (_uart.BytesToRead >= 5)
                    {
                        _uart.Read(RxBuf, 0, 5);
                        Array.Copy(RxBuf, crcBuf, 4);
                        cmd = crc.Calculate(crcBuf);
                        if (cmd[0] == RxBuf[4])
                        {
                            //解析 是否打开成功
                            if (GetBit(RxBuf[3], 0) && GetBit(RxBuf[3], 1))
                            {
                                return true;
                            }
                            else
                            {
                                if (reset < 5)
                                {
                                    reset++;
                                    goto RE;
                                }
                                return false;
                            }
                        }
                        else
                        {
                            if(reset  <5)
                            {
                                reset++;
                                goto RE;
                            }
                            return false;
                        }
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
        ///  关闭主轴
        /// </summary>
        /// <returns></returns>
        public bool CloseSpindle()
        {
            try
            {
                if (_uart == null || !_uart.IsOpen)
                {
                    throw new NotImplementedException();
                }
                int reset = 0;
                var crc = new Crc(CrcModel.CRC8);
                SetSpeed(0);
                //关闭主轴
                byte[] TxBuf = new byte[5];
                TxBuf[0] = 0xFF;
                TxBuf[1] = 0xFE;
                TxBuf[2] = 0xFD;
                TxBuf[3] = 0xFE;
                TxBuf[4] = 0x98;
                _uart.Write(TxBuf, 0, 5);
            RE:
                _uart.DiscardInBuffer();
                Thread.Sleep(500);
                byte[] RxBuf = new byte[5];
                for (byte b = 0; b < 60; b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u)))
                {
                    Thread.Sleep(1);
                    if (_uart.BytesToRead >= 5)
                    {
                        _uart.Read(RxBuf, 0, 5);
                        byte[] crcBuf = new byte[4];
                        crcBuf[0] = RxBuf[0];
                        crcBuf[1] = RxBuf[1];
                        crcBuf[2] = RxBuf[2];
                        crcBuf[3] = RxBuf[3];
                        var  cmd = crc.Calculate(crcBuf);
                        if (cmd[0] == RxBuf[4])
                        {
                            //解析 是否打开成功
                            if (!GetBit(RxBuf[3], 1))
                            {
                                return true;
                            }
                            else
                            {
                                if (reset < 5)
                                {
                                    reset++;
                                    goto RE;
                                }
                                return false;
                            }
                        }
                        else
                        {
                            if (reset < 5)
                            {
                                reset++;
                                goto RE;
                            }
                            return false;
                        }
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
        /// 设置速度
        /// </summary>
        /// <param name="speed">速度 0-60</param>
        /// <returns></returns>
        public bool SetSpeed(int speed)
        {
            try
            {
                if (_uart == null || !_uart.IsOpen)
                {
                    throw new NotImplementedException();
                }
                if (speed < 0 || speed > 60)
                    return false;
                int reset = 0;
                var crc = new Crc(CrcModel.CRC8);
                //关闭主轴
                byte[] TxBuf = new byte[5];
                byte[] crcBuf = new byte[4];
                TxBuf[0] = 0xFF;
                TxBuf[1] = (byte)speed;
                TxBuf[2] = 0x00;
                TxBuf[3] = 0x00;
                Array.Copy(TxBuf, crcBuf, 4);
                byte[] cmd = crc.Calculate(crcBuf);
                TxBuf[4] = cmd[0];
                _uart.Write(TxBuf, 0, 5);
                //Thread.Sleep(6000);
            RE:
                _uart.DiscardInBuffer();
                Thread.Sleep(200);
          
                byte[] RxBuf = new byte[5];
                for (byte b = 0; b < 60; b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u)))
                {
                    Thread.Sleep(1);
                    if (_uart.BytesToRead >= 5)
                    {
                        _uart.Read(RxBuf, 0, 5);
                        Array.Copy(RxBuf, crcBuf, 4);
                        cmd = crc.Calculate(crcBuf);
                        if (cmd[0] == RxBuf[4])
                        {
                            //解析 是否打开成功
                            if ((RxBuf[1] - (byte)speed)<2)
                            {
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        }
                        else
                        {
                            if (reset < 3)
                            {
                                reset++;
                                goto RE;
                            }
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
        /// 获取当前主轴运行速度
        /// </summary>
        /// <returns></returns>
        public bool GetSpeed(ref int speed)
        {
            if (_uart == null || !_uart.IsOpen)
            {
                throw new NotImplementedException();
            }
            var crc = new Crc(CrcModel.CRC8);
            speed = 0;
            byte[] crcBuf = new byte[4];
            byte[] RxBuf = new byte[5];
            for (byte b = 0; b < 60; b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u)))
            {
                Thread.Sleep(1);
                if (_uart.BytesToRead >= 5)
                {
                    _uart.Read(RxBuf, 0, 5);
                    Array.Copy(RxBuf, crcBuf, 4);
                    byte[] cmd = crc.Calculate(crcBuf);
                    if (cmd[0] == RxBuf[4])
                    {
                        speed = (int)RxBuf[1];
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        //打开控制器
        //关闭控制器
        //主轴启动
        //主轴停止
        //主轴复位
        //获取主轴状态
        //设置主轴速度
        //获取当前速度
        //获取当前主轴状态   

        private bool GetBit(byte data, int index)
        {
            if (index < 0 || index > 7)
                throw new ArgumentOutOfRangeException();
            return (data & (1 << index)) != 0;
        }

        private string ToHexString(byte[] bytes)
        {
            string hexString = string.Empty;
            if (bytes != null)
            {
                StringBuilder strB = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    strB.Append(bytes[i].ToString("X2"));
                    if (i < bytes.Length - 1)
                        strB.Append(" ");
                }
                hexString = strB.ToString();
            }
            return hexString;

        }

      

        public bool SwitchIdle(bool state)
        {
            if (state)
            {
                SetSpeed(IdleSpeed);
                return true;
            }
            else
            {
                SetSpeed(RunSpeed);
                return true;
            }
        }

        public bool ResetSpindle()
        {
            return true;
        }

        /// <summary>
        /// 主轴是否报警
        /// </summary>
        /// <param name="alarm"></param>
        /// <returns></returns>
        public bool GetSpindleAlarm(ref bool alarm)
        {
            //待新指令完善
            //int err = 0;
            //alarm = false;
            //uint ioValue = 0;
            //bool ret = _motion.GetInput(SpindleAlarm, ref ioValue, ref err);
            //if (!ret) return false;
            //if (ioValue == 1)
            //{
            //    alarm = true;
            //}
            //else
            //{
            //    alarm = false;
            //}

            return true;
        }

        /// <summary>
        /// 检测主轴是否运转
        /// </summary>
        /// <param name="run"></param>
        /// <returns></returns>
        public bool ChiefAxisIsRotate(ref bool run)
        {
            int speed = -1;
            bool ret = GetSpeed(ref speed );
            if (!ret) return false;
            if(speed == 0)
            {
                run = false;
            }
            else
            {
                run = true;
            }
            return true;
        }

        /// <summary>
        /// 判断主轴转速是否到达-用于判定是否到达切割速度
        /// </summary>
        /// <param name="arrive"></param>
        /// <returns></returns>
        public bool CheckSpeed(ref bool arrive)
        {
            int speed = -1;
            bool ret = GetSpeed(ref speed);
            if (!ret) return false;
            if(speed == _runSpeed)
            if (speed == 0)
            {
                run = false;
            }
            else
            {
                run = true;
            }
            return true;
        }
    }
}
