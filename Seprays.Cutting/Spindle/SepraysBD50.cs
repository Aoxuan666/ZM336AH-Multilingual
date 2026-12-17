using ApeFree.CodePlus.Algorithm.CRC;
using Seprays.Core;
using Seprays.Cutting.Interface;
using Seprays.Model;
using Seprays.Motion;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Seprays.Cutting.Spindle
{
    public class SepraysBD50 : ISepraysSpindle
    {
        private SerialPort _uart = null;
        private bool _isOpen = false;
        private string portName = null;
        private bool stop = false;
        public bool query = false;
        private bool _start = false;
        private int _runSpeed = 37;
        private int _idleSpeed = 1500;
        private int _maxSpeed = 16000;
        private int _minSpeed = 0;
        private double _speedRatio = 1;

        /// <summary>
        /// 静电吹气
        /// </summary>
        private int SpindleCooling;
        /// <summary>
        /// 主轴报警
        /// </summary>
        private int SpindleAlarm;
        /// <summary>
        /// 运动控制卡
        /// </summary>
        private IZMSeries _motion = null;

        /// <summary>
        /// 主轴控制器是否打开
        /// </summary>
        public bool IsOpen
        {
            get
            {
                return _isOpen;
            }
        }


        public bool IsStart
        {
            get
            {
                return _start;
            }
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
        /// 速度是否可调
        /// </summary>
        public bool Adjustable
        {
            get { return true; }
        }

        /// <summary>
        /// 转速比
        /// </summary>
        public double SpeedRatio
        {
            get { return _speedRatio; }
            set {
                
                _speedRatio = value; 
                if(_speedRatio<=0)
                {
                    _speedRatio = 1;
                }
            }
        }

        /// <summary>
        /// 关闭主轴
        /// </summary>
        /// <returns></returns>
        public bool CloseSpindle(ref int err)
        {
            err = 0;
            try
            {
                if (_uart == null || !_uart.IsOpen)
                {
                    throw new NotImplementedException();
                }
                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();
                stop = true;
                //01 06 00 33 00 00 79 C5
                byte[] TxBuf = new byte[8];
                TxBuf[0] = 0x01;
                TxBuf[1] = 0x06;
                TxBuf[2] = 0x00;
                TxBuf[3] = 0x33;
                TxBuf[4] = 0x00;
                TxBuf[5] = 0x00;
                TxBuf[6] = 0x79;
                TxBuf[7] = 0xC5;
                //if (!CheckState())
                //{
                //    stop = false;
                //    return false;
                //}
                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();
                SendCmd(TxBuf);
                Thread.Sleep(150);
                byte[] RxBuf = new byte[8];
                for (byte b = 0; b < 60; b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u)))
                {
                    Thread.Sleep(1);
                    if (_uart.BytesToRead >= 8)
                    {
                        _uart.Read(RxBuf, 0, 8);
                        //解析 指令是否成功
                        if (RxBuf[6] == TxBuf[6] && RxBuf[7] == TxBuf[7])
                        {
                            stop = false;
                            return true;
                        }
                        else
                        {
                            stop = false;
                            return false;
                        }

                    }
                }

                err = (int)SystemErr.Spindle_Close_Receive_Err;
                return false;
                //未接收到数据 
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
            }
            finally
            {
                stop = false;

               int coolErr = 0;
                bool ret = _motion.SetOutput(SpindleCooling, 0, ref coolErr);
                if (!ret)
                {
                    if (err != 0) err = (int)SystemErr.Spindle_Close_Cool_Err;
                }
            }

            return false;
        }

        /// <summary>
        /// 连接控制器
        /// </summary>
        /// <param name="parameter"></param>
        /// <returns></returns>
        public bool Connect(object parameter)
        {
            try
            {
                SpindleParameter spindle = (SpindleParameter)parameter;
                portName = spindle.Com;
                _motion = spindle.motion;
                SpindleCooling = spindle.SpindleCooling;
                SpindleAlarm = spindle.SpindleAlarm;
                _uart = new SerialPort();
                _uart.PortName = portName;
                _uart.BaudRate = 115200;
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
                if (_motion == null) return false;
                _isOpen = _uart.IsOpen;
                if (_isOpen && _motion.Opened)
                {
                    return true;
                }
                else
                {
                    _isOpen = false;
                    return false;
                }
            }
            catch
            {
                stop = true;
                _isOpen = false;
                return false;
            }
        }

        /// <summary>
        /// 断开主轴控制器
        /// </summary>
        /// <returns></returns>
        public bool DisConnect()
        {
            if (_uart != null)
            {
                if (_uart.IsOpen)
                {
                    _uart.Close();
                    _uart.Dispose();
                }
            }
            //关闭线程
            stop = true;
            _isOpen = false;
            return true;
        }

        /// <summary>
        /// 获取速度
        /// </summary>
        /// <param name="speed"></param>
        /// <returns></returns>
        public bool GetSpeed(ref int speed,ref  int err)
        {
            err = 0;
            speed = -1;
            try
            {
                if (_uart == null || !_uart.IsOpen)
                {
                    throw new NotImplementedException();
                }
                int reset = 0;

                START:
                reset++;
                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();
                stop = true;
                var crc = new Crc(CrcModel.CRC16_MODBUS);
                //01 03 40 00 00 01 91 CA
                byte[] TxBuf = new byte[8];
                TxBuf[0] = 0x01;
                TxBuf[1] = 0x03;
                TxBuf[2] = 0x40;
                TxBuf[3] = 0x00;
                TxBuf[4] = 0x00;
                TxBuf[5] = 0x01;
                TxBuf[6] = 0x91;
                TxBuf[7] = 0xCA;
                //if (!CheckState())
                //{
                //    stop = false;
                //    return false;
                //}
                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();
                SendCmd(TxBuf);
                Thread.Sleep(150);
                byte[] RxBuf = new byte[7];
                byte[] crcBuf = new byte[5];
                for (byte b = 0; b < 60; b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u)))
                {
                    Thread.Sleep(1);
                    if (_uart.BytesToRead >= 7)
                    {
                        _uart.Read(RxBuf, 0, 7);
                        Array.Copy(RxBuf, crcBuf, 5);
                        byte[] cmd = crc.Calculate(crcBuf);
                        stop = false;
                        //解析 指令是否成功
                        if (RxBuf[5] == cmd[1] && RxBuf[6] == cmd[0])
                        {
                            speed = RxBuf[3] * 256 + RxBuf[4];
                            speed =(int)(speed * SpeedRatio);
                            return true;
                        }
                        else
                        {
                            if (reset < 3) goto START;
                            err = (int)SystemErr.Spindle_GetSpeed_Receive_Err2;
                            return false;
                        }

                    }
                }
                if (reset < 3) goto START;
                err = (int)SystemErr.Spindle_GetSpeed_Receive_Err;
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
                //throw new Exception(ex.Message);
            }
            stop = false;
            return false;
        }

        /// <summary>
        /// 启动主轴控制器
        /// </summary>
        /// <returns></returns>
        public bool OpenSpindle(ref int err)
        {
            err = 0;
            try
            {
                if (_uart == null || !_uart.IsOpen)
                {
                    throw new NotImplementedException();
                }
                stop = true;
                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();
                bool ret = _motion.SetOutput(SpindleCooling, 1, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Spindle_Open_Cool_Err;
                    stop = false;
                    return false;
                }
                //先设置速度
                ret =  SetSpeed(_runSpeed,ref err);
                if(!ret)
                {
                    stop = false;
                    return false;
                }
                stop = true;
                //打开主轴 01 06 00 33 00 01 B8 05 正转 01 06 00 33 00 14 79 CA 反转
                byte[] TxBuf = new byte[8];
                TxBuf[0] = 0x01;
                TxBuf[1] = 0x06;
                TxBuf[2] = 0x00;
                TxBuf[3] = 0x33;
                TxBuf[4] = 0x00;
                TxBuf[5] = 0x01;
                TxBuf[6] = 0xB8;
                TxBuf[7] = 0x05;
                //if (!CheckState())
                //{
                //    stop = false;
                //    return false;
                //}
                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();
                SendCmd(TxBuf);
                Thread.Sleep(150);
                byte[] RxBuf = new byte[8];
                for (byte b = 0; b < 60; b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u)))
                {
                    Thread.Sleep(1);
                    if (_uart.BytesToRead >= 8)
                    {
                        _uart.Read(RxBuf, 0, 8);
                        stop = false;
                        //解析 指令是否成功
                        if (RxBuf[6] == TxBuf[6] && RxBuf[7] == TxBuf[7])
                        {
                            return true;
                        }
                        else
                        {
                            err = (int)SystemErr.Spindle_Open_Receive_Err1;
                            return false;
                        }

                    }
                }
                err = (int)SystemErr.Spindle_Open_Receive_Err;
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
            }
            stop = false;
            return false;
        }

        /// <summary>
        /// 复位主轴  -- 待添加查询主轴状态指令
        /// </summary>
        /// <returns></returns>
        public bool ResetSpindle(ref int err)
        {
            err = 0;
            try
            {
                if (_uart == null || !_uart.IsOpen)
                {
                    throw new NotImplementedException();
                }
                stop = true;
                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();

                //清除报警 01 10 01 31 00 01 02 00 08 B3 77 
                byte[] TxBuf = new byte[11];
                TxBuf[0] = 0x01;
                TxBuf[1] = 0x10;
                TxBuf[2] = 0x01;
                TxBuf[3] = 0x31;
                TxBuf[4] = 0x00;
                TxBuf[5] = 0x01;
                TxBuf[6] = 0x02;
                TxBuf[7] = 0x00;
                TxBuf[8] = 0x08;
                TxBuf[9] = 0xB3;
                TxBuf[10] = 0x77;
                //if (!CheckState())
                //{
                //    stop = false;
                //    return false;
                //}
                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();
                SendCmd(TxBuf);
                Thread.Sleep(150);
                byte[] RxBuf = new byte[8];
                var crc = new Crc(CrcModel.CRC16_MODBUS);
                byte[] crcBuf = new byte[6];
                for (byte b = 0; b < 60; b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u)))
                {
                    Thread.Sleep(1);
                    if (_uart.BytesToRead >= 8)
                    {
                        _uart.Read(RxBuf, 0, 8);
                        Array.Copy(RxBuf, crcBuf, 6);
                        byte[] cmd = crc.Calculate(crcBuf);
                        stop = false;
                        //解析 指令是否成功
                        if (RxBuf[6] == cmd[1] && RxBuf[7] == cmd[0])
                        {
                            return true;
                        }
                        else
                        {
                            err = (int)SystemErr.Spindle_Reset_Receive_Err1;
                            return false;
                        }

                    }
                }
                err = (int)SystemErr.Spindle_Reset_Receive_Err;
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
            }
            stop = false;
            return false;
        }

        /// <summary>
        /// 设置速度
        /// </summary>
        /// <param name="speed"></param>
        /// <returns></returns>
        public bool SetSpeed(int speed ,ref int err)
        {
            err = 0;
            try
            {
                if (_uart == null || !_uart.IsOpen)
                {
                    throw new NotImplementedException();
                }
                if (speed < 0 || speed > 16000)
                {
                    err = (int)SystemErr.Spindle_SetSpeed_Err;
                    return false;
                }

                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();
                stop = true;

                byte[] cmd = new byte[2];
                UInt16 result = (UInt16)(speed/_speedRatio);
                cmd[0] = (byte)(result >> 8);//高位
                cmd[1] = (byte)(result & 0xff);//低位
                var crc = new Crc(CrcModel.CRC16_MODBUS);
                byte[] crcBuf = new byte[6];
                //01 06 00 6A 03 E8 A9 68
                byte[] TxBuf = new byte[8];
                TxBuf[0] = 0x01;
                TxBuf[1] = 0x06;
                TxBuf[2] = 0x00;
                TxBuf[3] = 0x6A;
                TxBuf[4] = cmd[0];
                TxBuf[5] = cmd[1];
                Array.Copy(TxBuf, crcBuf, 6);
                byte[] crcCmd = crc.Calculate(crcBuf);
                TxBuf[6] = crcCmd[1];
                TxBuf[7] = crcCmd[0];
                //if (!CheckState())
                //{
                //    stop = false;
                //    return false;
                //}
                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();
                SendCmd(TxBuf);
                Thread.Sleep(150);
                byte[] RxBuf = new byte[8];
                for (byte b = 0; b < 60; b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u)))
                {
                    Thread.Sleep(1);
                    if (_uart.BytesToRead >= 8)
                    {
                        _uart.Read(RxBuf, 0, 8);
                        stop = false;
                        //解析 指令是否成功
                        if (RxBuf[6] == TxBuf[6] && RxBuf[7] == TxBuf[7])
                        {
                            return true;
                        }
                        else
                        {
                            err = (int)SystemErr.Spindle_SetSpeed_Receive_Err1;
                            return false;
                        }

                    }
                }
                err = (int)SystemErr.Spindle_SetSpeed_Receive_Err;
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
            }
            stop = false;
            return false;
        }

        /// <summary>
        /// 切换怠速
        /// </summary>
        /// <param name="state"></param>
        /// <returns></returns>
        public bool SwitchIdle(bool state ,ref int err)
        {
            err = 0;
            if (state)
            {
                SetSpeed(IdleSpeed,ref err);
               return true;
            }
            else
            {
                SetSpeed(RunSpeed,ref err);
                return true;
            }
        }

        /// <summary>
        /// 主轴是否停止转动
        /// </summary>
        /// <param name="run"></param>
        /// <returns></returns>
        public bool ChiefAxisIsRotate(ref bool chieStop,ref int err)
        {
            err = 0;
            chieStop = true;
            int speed = -1;
            bool ret = GetSpeed(ref speed,ref err);
            if (!ret)
            {
                err = (int)SystemErr.Saw_Rotate_Err;
                return false;
            }
            if (speed == 0)
            {
                chieStop = true;
            }
            else
            {
                chieStop = false;
            }
            return true;
        }

        private object _lock = new object();
        private void SendCmd(byte[] cmd)
        {
            lock (_lock)
            {
                _uart.Write(cmd, 0, cmd.Length);
                Thread.Sleep(20);
            }
        }

        /// <summary>
        /// 主轴是否报警--待添加指令
        /// </summary>
        /// <param name="alarm"></param>
        /// <returns></returns>
        public bool GetSpindleAlarm(ref bool alarm ,ref int err)
        {

            err = 0;
            alarm = false;
            uint ioValue = 0;

            bool ret = _motion.GetInput(SpindleAlarm, ref ioValue, ref err);
            if (!ret)
            {
                err = (int)SystemErr.Saw_Alarm_Err;
                return false;
            }
            if (ioValue == 1)
            {
                alarm = true;
            }
            else
            {
                alarm = false;
            }
            return true;

        }

        /// <summary>
        /// 查询速度是否到达
        /// </summary>
        /// <param name="arrive"></param>
        /// <returns></returns>
        public bool CheckSpeed(ref bool arrive,ref int err)
        {
            err = 0;
            //查询指令速度
            //查询实际速度
            //判定两者是否相等
            try
            {
                if (_uart == null || !_uart.IsOpen)
                {
                    throw new NotImplementedException();
                }
                int reset = 0;

                stop = true;
                bool ret = true;

                START:
                reset++;
                arrive = false;
                double speed = 0;

                var crc = new Crc(CrcModel.CRC16_MODBUS);
                byte[] crcBuf = new byte[5];
                //01 03 00 6A 00 01 A4 16
                byte[] TxBuf = new byte[8];
                TxBuf[0] = 0x01;
                TxBuf[1] = 0x03;
                TxBuf[2] = 0x00;
                TxBuf[3] = 0x6A;
                TxBuf[4] = 0x00;
                TxBuf[5] = 0x01;
                TxBuf[6] = 0xA4;
                TxBuf[7] = 0x16;
                //if (!CheckState())
                //{
                //    stop = false;
                //    return false;
                //}
                //_uart.DiscardInBuffer();
                //_uart.DiscardOutBuffer();
                SendCmd(TxBuf);
                Thread.Sleep(150);
                byte[] RxBuf = new byte[7];
                for (byte b = 0; b < 60; b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u)))
                {
                    Thread.Sleep(1);
                    if (_uart.BytesToRead >= 7)
                    {
                        _uart.Read(RxBuf, 0, 7);
                        Array.Copy(RxBuf, crcBuf, 5);
                        byte[] cmd = crc.Calculate(crcBuf);
                        //解析 指令是否成功
                        if (RxBuf[5] == cmd[1] && RxBuf[6] == cmd[0])
                        {
                            speed = RxBuf[3] * 256 + RxBuf[4];
                            speed = (speed * _speedRatio);
                            int speed1 = 0;
                            DateTime date = DateTime.Now;
                            for (; ; )
                            {
                                if ((DateTime.Now - date).TotalMilliseconds > 15000)
                                {
                                    if (reset < 3) goto START;
                                    err = (int)SystemErr.Spindle_CheckSpeed_TimeOut_Err;
                                    return false;
                                }
                                ret = GetSpeed(ref speed1,ref err);
                                if (!ret)
                                {
                                    if (reset < 3) goto START;
                                    err = (int)SystemErr.Spindle_CheckSpeed_GetSpeed_Err;
                                    return false;
                                }
                                if (Math.Abs( speed - speed1)<300)
                                {
                                    arrive = true;
                                    break;
                                }
                                Thread.Sleep(300);

                            }
                            if (arrive)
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
                            if (reset < 3) goto START;
                            err = (int)SystemErr.Spindle_CheckSpeed_Receive_Err1;
                            stop = false;
                            return false;
                        }

                    }
                }
                if (reset < 3) goto START;
                err = (int)SystemErr.Spindle_CheckSpeed_Receive_Err;
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
            }
            stop = false;
            return false;
        }

        /// <summary>
        /// 因为报警信号是上层一直调用的 所以需要确认是否被上层占用
        /// </summary>
        /// <returns></returns>
        private bool CheckState ()
        {
            DateTime sdt = DateTime.Now;
            for (; ; )
            {
                if ((DateTime.Now - sdt).TotalMilliseconds > 2000)
                {
                    return false;
                }
                if (!query) break;
                Thread.Sleep(100);
            }
            return true;
        }
    }
}
