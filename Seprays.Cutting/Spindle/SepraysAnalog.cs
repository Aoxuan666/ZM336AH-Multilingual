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
    public class SepraysAnalog : ISepraysSpindle
    {
        private SerialPort _uart = null;
        private bool _isOpen = false;
        private string portName = null;
        //private bool stop = false;
        private bool _start = false;
        private int _runSpeed = 37000;
        private int _idleSpeed = 15000;
        private int _maxSpeed = 60000;
        private int _minSpeed = 3000;
        private double _speedRatio = 1;
        /// <summary>
        /// 主轴启动
        /// </summary>
        private int SpindleStart;
        /// <summary>
        /// 静电吹气
        /// </summary>
        private int SpindleCooling;
        /// <summary>
        /// 主轴复位
        /// </summary>
        private int SpindleHome;
        /// <summary>
        /// 主轴报警
        /// </summary>
        private int SpindleAlarm;
        /// <summary>
        /// 主轴检测
        /// </summary>
        private int SpindleCheck;
        /// <summary>
        /// 主轴筒夹
        /// </summary>
        private int SpindleClamp;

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
            set { _speedRatio = value; }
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
                if (!IsOpen)
                {
                    err = (int)SystemErr.Spindle_Connect_Err;
                    return false;
                }
                bool ret = true;
                try
                {
                    if (_uart != null && _uart.IsOpen)
                    {
                        SetSpeed(0, ref err);
                    }
                }
                catch (Exception speedEx)
                {
                    MyLog.ErrLog(" CloseSpindle SetSpeed(0) ERR:" + speedEx);
                }

                ret = _motion.SetOutput(SpindleStart, 0, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Spindle_Close_Receive_Err;
                    return false;
                }
                Thread.Sleep(500);
                ret = _motion.SetOutput(SpindleCooling, 0, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Spindle_Close_Cool_Err;
                    return false;
                }
                _start = false;
                return ret;
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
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
                _motion = spindle.motion;
                portName = spindle.Com;
                SpindleStart = spindle.SpindleStart;
                SpindleCooling = spindle.SpindleCooling;
                SpindleHome = spindle.SpindleHome;
                SpindleCheck = spindle.SpindleCheck;
                SpindleAlarm = spindle.SpindleAlarm;
                SpindleClamp = spindle.SpindleClamp;

                _uart = new SerialPort();
                _uart.PortName = portName;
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
            int err = 0;
            try
            {
                if (_motion != null && _isOpen)
                {
                    CloseSpindle(ref err);
                }
            }
            finally
            {
                if (_uart != null)
                {
                    if (_uart.IsOpen)
                    {
                        _uart.Close();
                    }
                    _uart.Dispose();
                    _uart = null;
                }
                _isOpen = false;
            }
            return true;
        }

        /// <summary>
        /// 获取速度
        /// </summary>
        /// <param name="speed"></param>
        /// <returns></returns>
        public bool GetSpeed(ref int speed,ref int err)
        {
            err = 0;
            //bool run = false;
            //bool ret = CheckSpeed(ref run,ref err);
            //if (!ret)
            //{
            //    err = (int)SystemErr.Spindle_GetSpeed_Receive_Err;
            //    speed = -1;
            //    return false;
            //}
            //if (!run)
            //{
            //    //虚拟值 无意义
            //    speed = _runSpeed;
            //}
            //else
            //{
            //    speed = 0;
            //}
            bool stop = false;
            bool ret = ChiefAxisIsRotate(ref stop, ref err);
            if (!ret)
            {
                err = (int)SystemErr.Spindle_GetSpeed_Receive_Err;
                speed = -1;
                return false;
            }
            if (stop)
            {
                speed = 0;
                return true;
            }
            bool arrive = false;
            ret = CheckSpeed(ref arrive, ref err);
            if (!ret)
            {
                err = (int)SystemErr.Spindle_GetSpeed_Receive_Err;
                speed = -1;
                return false;
            }
            if (arrive)
            {
                //虚拟值 无意义
                speed = _runSpeed;
            }
            else
            {
                speed = 0;
            }
            return true;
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
                if (!IsOpen)
                {
                    err = (int)SystemErr.Spindle_Connect_Err;
                    return false;
                }
                _start = false;
                bool ret = true;
                if (SpindleClamp != -1)
                {
                    ret = _motion.SetOutput(SpindleClamp, 0, ref err);
                }
                ret = _motion.SetOutput(SpindleCooling, 1, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Spindle_Open_Cool_Err;
                    return false;
                }
                ret = _motion.SetOutput(SpindleStart, 1, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Spindle_Open_Receive_Err;
                    return false;
                }
                //设置速度
                ret = SetSpeed(_runSpeed,ref err);
                if(!ret)
                {
                    err = (int)SystemErr.Spindle_Open_SetSpeed_Err;
                    return false;
                }
                _start = true;
                return true;
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
            }
            return false;
        }

        /// <summary>
        /// 主轴复位
        /// </summary>
        /// <returns></returns>
        public bool ResetSpindle(ref int err)
        {
            err = 0;
            if (!IsOpen)
            {
                err = (int)SystemErr.Spindle_Connect_Err;
                return false;
            }
            bool ret = true;
            try
            {
                ret = _motion.SetOutput(SpindleStart, 0, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Spindle_Reset_Stop_Err;
                    return false;
                }
                ret = _motion.SetOutput(SpindleHome, 1, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Spindle_Reset_Receive_Err;
                    return false;
                }
                try
                {
                    ret = SetSpeed(0, ref err);
                }
                catch (Exception speedEx)
                {
                    MyLog.ErrLog(" ResetSpindle SetSpeed(0) ERR:" + speedEx);
                    ret = false;
                }
                if (!ret)
                {
                    err = (int)SystemErr.Spindle_Reset_Stop_Err;
                    return false;
                }
                Thread.Sleep(1000);
            }
            finally
            {
                int resetErr = 0;
                _motion.SetOutput(SpindleHome, 0, ref resetErr);
            }
            uint ioValue = 0;
            ret = _motion.GetInput(SpindleAlarm, ref ioValue, ref err);
            if (!ret)
            {
                err = (int)SystemErr.Spindle_Reset_GetAlarm_Err;
                return false;
            }
            if (ioValue == 1)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 设置速度
        /// </summary>
        /// <param name="speed"></param>
        /// <returns></returns>
        public bool SetSpeed(int speed,ref int err)
        {
            err = 0;
            byte[] command = new byte[2];
            byte[] TxBuf = new byte[8];
            byte[] crcBuf = new byte[6];
            byte[] RxBuf = new byte[8];
            try
            {
                if (_uart == null || !_uart.IsOpen)
                {
                    throw new NotImplementedException();
                }
                if (speed < 0 || speed > 60000)
                {
                    err = (int)SystemErr.Spindle_SetSpeed_Err;
                    return false;
                }
                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();
               double spCmd = speed /6;//速度/6000*1000;
                UInt16 result = (UInt16)(spCmd);
                command[0] = (byte)(result >> 8);//高位
                command[1] = (byte)(result & 0xff);//低位
                //设置速度
                TxBuf[0] = 0x01;
                TxBuf[1] = 0x06;
                TxBuf[2] = 0x00;
                TxBuf[3] = 0x0A;
                TxBuf[4] = command[0];
                TxBuf[5] = command[1];
                var crc = new Crc(CrcModel.CRC16_MODBUS);
             
                Array.Copy(TxBuf, crcBuf, 6);
                byte[] cmd = crc.Calculate(crcBuf);
                TxBuf[6] = cmd[1];
                TxBuf[7] = cmd[0];
                _uart.Write(TxBuf, 0, TxBuf.Length);
                Thread.Sleep(50);
                cmd = null;
              
                for (byte b = 0; b < 60; b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u)))
                {
                    Thread.Sleep(1);
                    if (_uart.BytesToRead >= 8)
                    {
                        _uart.Read(RxBuf, 0, 8);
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
                throw new Exception(ex.Message);
            }
            finally
            {
                command = null;
                TxBuf = null;
                crcBuf = null;
                RxBuf = null;
            }
            return false;
        }
        /// <summary>
        /// 切换怠速
        /// </summary>
        /// <param name="state"></param>
        /// <returns></returns>
        public bool SwitchIdle(bool state,ref int err)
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
        public bool ChiefAxisIsRotate(ref bool stop,ref int err)
        {
            stop = false;
            err = 0;
            uint ioValue = 0;
            bool ret = _motion.GetInput(SpindleCheck, ref ioValue, ref err);
            if (!ret)
            {
                err = (int)SystemErr.Spindle_Rotate_Err;
                return false;
            }
            if (ioValue == 1)
            {
                stop = false;
            }
            else
            {
                stop = true;
            }
            return true;
        }
        /// <summary>
        /// 获取主轴是否报警
        /// </summary>
        /// <param name="alarm"></param>
        /// <returns></returns>
        public bool GetSpindleAlarm(ref bool alarm,ref int err)
        {
            err = 0;
            alarm = false;
            uint ioValue = 0;
            bool ret = _motion.GetInput(SpindleAlarm, ref ioValue, ref err);
            if (!ret)
            {
                err = (int)SystemErr.Spindle_Alarm_Err;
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
        /// 主轴是否到达转速--当前控制器只有一组IO 用来共用
        /// </summary>
        /// <param name="arrive"></param>
        /// <returns></returns>
        public bool CheckSpeed(ref bool arrive,ref int err)
        {
            Thread.Sleep(100);
            arrive = false;
            err = 0;
            uint ioValue = 0;
            bool ret = _motion.GetInput(SpindleCheck, ref ioValue, ref err);
            if (!ret)
            {
                err = (int)SystemErr.Spindle_CheckSpeed_Receive_Err;
                return false;
            }
            if (ioValue == 1)
            {
                arrive = true;
                return true;
            }
            DateTime date = DateTime.Now;
            for (; ; )
            {
                if ((DateTime.Now - date).TotalMilliseconds > 15000)
                {
                    err = (int)SystemErr.Spindle_CheckSpeed_TimeOut_Err;
                    return false;
                }

                ret = _motion.GetInput(SpindleCheck, ref ioValue, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Spindle_CheckSpeed_Receive_Err;
                    return false;
                }
                if (ioValue == 1)
                {
                    arrive = true;
                    break;
                }
                Thread.Sleep(100);

            }
            Thread.Sleep(100);
            if (arrive)
            {
                return true;
            }
            else
            {
                return false;
            }


        }
    }
}
