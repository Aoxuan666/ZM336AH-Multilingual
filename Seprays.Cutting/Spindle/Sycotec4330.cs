using Seprays.Cutting.Interface;
using Seprays.Motion;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace Seprays.Cutting.Spindle
{
    public class Sycotec4330 : ISepraysSpindle
    {
        private  SerialPort _uart = null;
        private  bool _isOpen = false;
        private  Thread StateThread = null;
        private string portName = null;
        private  bool pause = false;
        private  bool stop = false;
        private bool query = false;
        private bool _start = false;
        private int _runSpeed = 37;
        private int _idleSpeed = 15;
        private int _maxSpeed = 100000;
        private int _minSpeed = 0;

        private int SpindleStart;
        /// <summary>
        /// 主轴报警信号
        /// </summary>
        private int SpindleAlarm;
        /// <summary>
        /// 主轴复位信号
        /// </summary>
        private int SpindleHome;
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
        /// 关闭主轴
        /// </summary>
        /// <returns></returns>
        public bool CloseSpindle(ref int err)
        {
            try
            {
                if (_uart == null || !_uart.IsOpen)
                {
                    throw new NotImplementedException();
                }
                stop = true;
                byte[] TxBuf = new byte[1];
                TxBuf[0] = 0x25;
                if (!CheckState())
                {
                    stop = false;
                    return false;
                }
                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();
                SendCmd(TxBuf);


                //int err = 0;
                //bool ret = _motion.SetOutput(SpindleStart, 0, ref err);
                //if (!ret) return false;

                //Thread.Sleep(300);
                //关闭主轴状态线程

                //待添加速度查询指令

                return true;
            }
            catch (Exception ex)
            {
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
                SpindleHome = spindle.SpindleHome;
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
        public bool GetSpeed(ref int speed)
        {
            speed = -1;
            try
            {
                if (_uart == null || !_uart.IsOpen)
                {
                    throw new NotImplementedException();
                }
                pause = true;
                //获取速度
                byte[] TxBuf = new byte[1];
                TxBuf[0] = 0x42;
                //AppendLog("设置速度 " + speed + " : " + ToHexString(TxBuf));
                if (!CheckState())
                {
                    pause = false;
                    return false;
                }
                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();

                SendCmd(TxBuf);
                Thread.Sleep(50);

                byte[] RxBuf = new byte[3];
                for (byte b = 0; b < 60; b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u)))
                {
                    Thread.Sleep(1);
                    if (_uart.BytesToRead >= 3)
                    {
                        _uart.Read(RxBuf, 0, 3);
                        pause = false;
                        //解析 指令是否成功
                        if (RxBuf[0] == 0xC2)
                        {
                            byte[] command2 = new byte[2] { RxBuf[2], RxBuf[1] };
                            speed = (int)Math.Ceiling( (command2[0] * 256 + command2[1]) / 100.00);
                            return true;
                        }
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
            pause = false;
            return false;
        }

        /// <summary>
        /// 启动主轴控制器
        /// </summary>
        /// <returns></returns>
        public bool OpenSpindle()
        {
            try
            {
                if (_uart == null || !_uart.IsOpen)
                {
                    throw new NotImplementedException();
                }

                SetSpeed(_idleSpeed);
                pause = true;
                //待添加设置速度指令
                byte[] TxBuf = new byte[1];
                TxBuf[0] = 0x24;
                if (!CheckState())
                {
                    pause = false;
                    return false;
                }
                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();
                SendCmd(TxBuf);
                Thread.Sleep(50);

                //int err = 0;
                //bool ret = _motion.SetOutput(SpindleStart, 1, ref err);
                //if (!ret) return false;
                SetSpeed(_runSpeed);

                //待添加速度查询指令

                stop = false;
                pause = false;
                return true;
            }
            catch (Exception ex)
            {
            }
            return false;
        }

        /// <summary>
        /// 复位主轴
        /// </summary>
        /// <returns></returns>
        public bool ResetSpindle()
        {
            CloseSpindle();
            pause = true;
            //93 77 07
            byte[] TxBuf = new byte[3];
            TxBuf[0] = 0x39;
            TxBuf[1] = 0x07;
            TxBuf[2] = 0x77;
            if (!CheckState())
            {
                pause = false;
                return false;
            }
            _uart.DiscardInBuffer();
            _uart.DiscardOutBuffer();
            SendCmd(TxBuf);
            Thread.Sleep(50);
            byte[] RxBuf = new byte[3];
            for (byte b = 0; b < 60; b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u)))
            {
                Thread.Sleep(1);
                if (_uart.BytesToRead >= 3)
                {
                    _uart.Read(RxBuf, 0, 3);
                    pause = false;
                    //解析 指令是否成功
                    if (RxBuf[0] == 0x93)
                    {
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

        /// <summary>
        /// 设置速度
        /// </summary>
        /// <param name="speed"></param>
        /// <returns></returns>
        public bool SetSpeed(int speed)
        {
            try
            {
                if (_uart == null || !_uart.IsOpen)
                {
                    throw new NotImplementedException();
                }
                if (speed < 0 || speed > 100)
                    return false;
                pause = true;
                speed = speed * 100;
                byte[] command = new byte[2];
                UInt16 result = (UInt16)(speed);
                command[0] = (byte)(result >> 8);//高位
                command[1] = (byte)(result & 0xff);//低位
                //设置速度
                byte[] TxBuf = new byte[3];
                TxBuf[0] = 0x01;
                TxBuf[1] = command[1];
                TxBuf[2] = command[0];
                //AppendLog("设置速度 " + speed + " : " + ToHexString(TxBuf));
                if (!CheckState())
                {
                    pause = false;
                    return false;
                }
                _uart.DiscardInBuffer();
                _uart.DiscardOutBuffer();
                SendCmd(TxBuf);

                byte[] RxBuf = new byte[3];
                for (byte b = 0; b < 60; b = (byte)unchecked((int)checked(unchecked((uint)b) + 1u)))
                {
                    Thread.Sleep(1);
                    if (_uart.BytesToRead >= 3)
                    {
                        _uart.Read(RxBuf, 0, 3);
                        pause = false;
                        //解析 指令是否成功
                        if (RxBuf[0] == 0xC1)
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
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            pause = false;
            return false;
        }

        /// <summary>
        /// 切换怠速
        /// </summary>
        /// <param name="state"></param>
        /// <returns></returns>
        public bool SwitchIdle(bool state)
        {
            //临时处理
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

        /// <summary>
        /// 主轴是否转动
        /// </summary>
        /// <param name="run"></param>
        /// <returns></returns>
        public bool ChiefAxisIsRotate(ref bool run)
        {
            run = true;
            int speed = -1;
            bool ret = GetSpeed(ref  speed);
            if (!ret) return false;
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

        private object _lock = new object();
        private void SendCmd( byte[] cmd)
        {
            lock (_lock)
            {
                _uart.Write(cmd, 0, cmd.Length);
                Thread.Sleep(20);
            }
        }

        /// <summary>
        /// 主轴是否报警
        /// </summary>
        /// <param name="alarm"></param>
        /// <returns></returns>
        public bool GetSpindleAlarm(ref bool alarm)
        {
            int err = 0;
            alarm = false;
            uint ioValue = 0;
            if (!stop && !pause)
            {
                if (_uart == null || !_uart.IsOpen)
                {
                    throw new NotImplementedException();
                }
                try
                {
                    query = true;
                    byte[] TxBuf = new byte[1];
                    TxBuf[0] = 0x60;
                    SendCmd(TxBuf);
                }
                catch
                {
                    //alarm = true;
                    //CloseSpindle();
                    //return false;
                }
                finally
                {
                    query = false;
                }
            }
            bool ret = _motion.GetInput(SpindleAlarm, ref ioValue, ref err);
            if (!ret) return false;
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
        /// 因为报警信号是上层一直调用的 所以需要确认是否被上层占用
        /// </summary>
        /// <returns></returns>
        private bool CheckState()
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

        public bool CheckSpeed(ref bool arrive)
        {
            throw new NotImplementedException();
        }
    }
}
