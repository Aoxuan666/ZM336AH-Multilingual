using ApeFree.CodePlus.Algorithm.CRC;
using Seprays.Core;
using Seprays.Core.Log;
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
    public class SycotecAnalog4330 : ISepraysSpindle
    {
        private SerialPort _uart = null;
        private bool _isOpen = false;
        private string portName = null;
        private bool _start = false;
        private int _runSpeed = 37;
        private int _idleSpeed = 15000;
        private int _maxSpeed = 100000;
        private int _minSpeed = 0;
        private double _speedRatio = 1;
        List<(string, string)> dl = new List<(string, string)>();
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
        /// 主轴转速检测
        /// </summary>
        private int SpindleSpeedCheck;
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
            dl.Clear();
            dl.Add(("CloseSpindle", "Start"));
            DebugLog.AddLogger(dl, Level.Start);
            err = 0;
            try
            {
                if (!IsOpen)
                {
                    err = (int)SystemErr.Spindle_Connect_Err;
                    return false;
                }
                bool ret = true;
                //SetSpeed(0);

                dl.Clear();
                dl.Add(("SpindleStart", SpindleStart.ToString()));
                DebugLog.AddLogger(dl, Level.Info);
                ret = _motion.SetOutput(SpindleStart, 0, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Spindle_Close_Receive_Err;
                    return false;
                }
                Thread.Sleep(500);
                dl.Clear();
                dl.Add(("SpindleCooling", SpindleCooling.ToString()));
                DebugLog.AddLogger(dl, Level.Info);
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
            dl.Clear();
            dl.Add(("CloseSpindle", "End"));
            DebugLog.AddLogger(dl, Level.End);
            dl.Clear();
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
                SpindleSpeedCheck = spindle.SpindleSpeedCheck;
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
            if (_uart != null)
            {
                if (_uart.IsOpen)
                {
                    _uart.Close();
                    _uart.Dispose();
                }
            }
            int err = 0;
            CloseSpindle(ref err);
            _isOpen = false;
            return true;
        }

        /// <summary>
        /// 获取速度
        /// </summary>
        /// <param name="speed"></param>
        /// <returns></returns>
        public bool GetSpeed(ref int speed,ref int err)
        {
            dl.Clear();
            dl.Add(("GetSpeed", "Start"));
            DebugLog.AddLogger(dl, Level.Start);
            err = 0;
            bool stop = false;
            bool ret = ChiefAxisIsRotate(ref stop,ref err);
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
            ret = CheckSpeed(ref arrive,ref err);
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

            dl.Clear();
            dl.Add(("GetSpeed", "End"));
            DebugLog.AddLogger(dl, Level.End);
            return true;
        }
       

        /// <summary>
        /// 启动主轴控制器
        /// </summary>
        /// <returns></returns>
        public bool OpenSpindle(ref int err)
        {

            dl.Clear();
            dl.Add(("OpenSpindle", "Start"));
            DebugLog.AddLogger(dl, Level.Start);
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
                if(SpindleClamp != -1)
                {
                    ret = _motion.SetOutput(SpindleClamp, 0, ref err);
                }
                //设置速度
                ret = SetSpeed(_runSpeed,ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Spindle_Open_SetSpeed_Err;
                    return false;
                }
                dl.Clear();
                dl.Add(("SpindleCooling", SpindleCooling.ToString()));
                DebugLog.AddLogger(dl, Level.Info);

                ret = _motion.SetOutput(SpindleCooling, 1, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Spindle_Open_Cool_Err;
                    return false;
                }

                dl.Clear();
                dl.Add(("SpindleStart", SpindleStart.ToString()));
                DebugLog.AddLogger(dl, Level.Info);
                ret = _motion.SetOutput(SpindleStart, 1, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Spindle_Open_Receive_Err;
                    return false;
                }

                _start = true;
                return true;
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
            }

            dl.Clear();
            dl.Add(("OpenSpindle", "End"));
            DebugLog.AddLogger(dl, Level.End);
            return false;
        }

        /// <summary>
        /// 主轴复位
        /// </summary>
        /// <returns></returns>
        public bool ResetSpindle(ref int err)
        {
            dl.Clear();
            dl.Add(("ResetSpindle", "Start"));
            DebugLog.AddLogger(dl, Level.Start);
            err = 0;
            if (!IsOpen)
            {
                err = (int)SystemErr.Spindle_Connect_Err;
                return false;
            }
            bool ret = true;
            dl.Clear();
            dl.Add(("SpindleStart", SpindleStart.ToString()));
            DebugLog.AddLogger(dl, Level.Info);
            ret = _motion.SetOutput(SpindleStart, 0, ref err);
            if (!ret)
            {
                err = (int)SystemErr.Spindle_Reset_Stop_Err;
                return false;
            }

            dl.Clear();
            dl.Add(("SpindleHome", SpindleHome.ToString()));
            DebugLog.AddLogger(dl, Level.Info);
            ret = _motion.SetOutput(SpindleHome, 1, ref err);
            if (!ret)
            {
                err = (int)SystemErr.Spindle_Reset_Receive_Err;
                return false;
            }
            Thread.Sleep(1000);
            ret = _motion.SetOutput(SpindleHome, 0, ref err);
            if (!ret)
            {
                err = (int)SystemErr.Spindle_Reset_Receive_Err;
                return false;
            }
            uint ioValue = 0;

            dl.Clear();
            dl.Add(("SpindleAlarm", SpindleAlarm.ToString()));
            DebugLog.AddLogger(dl, Level.Info);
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
            dl.Clear();
            dl.Add(("ResetSpindle", "End"));
            DebugLog.AddLogger(dl, Level.End);
            return true;
        }

        /// <summary>
        /// 设置速度
        /// </summary>
        /// <param name="speed"></param>
        /// <returns></returns>
        public bool SetSpeed(int speed,ref int err)
        {
            dl.Clear();
            dl.Add(("SetSpeed", "Start"));
            DebugLog.AddLogger(dl, Level.Start);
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
                if (speed < 0 || speed > 100000)
                {
                    err = (int)SystemErr.Spindle_SetSpeed_Err;
                    return false;
                }
                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();
                double spCmd = speed / 10;//速度/10000*1000;
             
                UInt16 result = (UInt16)(spCmd / _speedRatio);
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
                Thread.Sleep(100);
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

            dl.Clear();
            dl.Add(("SetSpeed", "Start"));
            DebugLog.AddLogger(dl, Level.Start);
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
        /// 主轴是否停止 -true 代表停止 flase 代表运行
        /// </summary>
        /// <param name="stop"></param>
        /// <returns></returns>
        public bool ChiefAxisIsRotate(ref bool stop,ref int err)
        {
            dl.Clear();
            dl.Add(("ChiefAxisIsRotate", "Start"));
            DebugLog.AddLogger(dl, Level.Start);
            stop = false;
            err = 0;
            uint ioValue = 0;
            dl.Clear();
            dl.Add(("SpindleCheck", SpindleCheck.ToString()));
            DebugLog.AddLogger(dl, Level.Info);
            bool ret = _motion.GetInput(SpindleCheck, ref ioValue, ref err);
            if (!ret)
            {
                err = (int)SystemErr.Spindle_Rotate_Err;
                return false;
            }
            if (ioValue == 1)
            {
                stop = true;
            }
            else
            {
                stop = false;
            }
            dl.Clear();
            dl.Add(("ChiefAxisIsRotate", "End"));
            DebugLog.AddLogger(dl, Level.End);
            return true;
        }

        /// <summary>
        /// 检测主轴转速是否到达指定 -- 有安全隐患
        /// </summary>
        /// <param name="arrive"></param>
        /// <returns></returns>
        public bool CheckSpeed(ref bool arrive,ref int err)
        {

            dl.Clear();
            dl.Add(("ChiefAxisIsRotate", "Start"));
            DebugLog.AddLogger(dl, Level.Start);
            arrive = false;
            err = 0;
            uint ioValue = 0;

            dl.Clear();
            dl.Add(("SpindleSpeedCheck", SpindleSpeedCheck.ToString()));
            DebugLog.AddLogger(dl, Level.Info);
            bool ret = _motion.GetInput(SpindleSpeedCheck, ref ioValue, ref err);
            if (!ret)
            {
                err = (int)SystemErr.Spindle_CheckSpeed_Receive_Err;
                return ret;
            }
            if (ioValue == 1)
            {
                arrive = true;
                return true;
            }
            DateTime date = DateTime.Now;
            for (; ; )
            {
                if ((DateTime.Now - date).TotalMilliseconds > 5000)
                {
                    err = (int)SystemErr.Spindle_CheckSpeed_TimeOut_Err;
                    return false;
                }

                ret = _motion.GetInput(SpindleSpeedCheck, ref ioValue, ref err);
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

            dl.Clear();
            dl.Add(("ChiefAxisIsRotate", "End"));
            DebugLog.AddLogger(dl, Level.End);
            if (arrive)
            {
                return true;
            }
            else
            {
                return false;
            }


        }

        /// <summary>
        /// 主轴是否报警
        /// </summary>
        /// <param name="alarm"></param>
        /// <returns></returns>
        public bool GetSpindleAlarm(ref bool alarm,ref int err)
        {
            //List<(string, string)> dl = new List<(string, string)>
            //{
            //    ("GetSpindleAlarm","Start")
            //};
            //DebugLog.AddLogger(dl, Level.Start);
            err = 0;
            alarm = false;
            uint ioValue = 0;
            //dl = new List<(string, string)>
            //{
            //    ("SpindleAlarm",SpindleAlarm.ToString())
            //};
            //DebugLog.AddLogger(dl, Level.Info);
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
            //dl = new List<(string, string)>
            //{
            //    ("GetSpindleAlarm","End")
            //};
            //DebugLog.AddLogger(dl, Level.End);
            return true;
        }
    }
}
