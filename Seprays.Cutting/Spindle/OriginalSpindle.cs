using Seprays.Core;
using Seprays.Core.Log;
using Seprays.Cutting.Interface;
using Seprays.Model;
using Seprays.Motion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Seprays.Cutting.Spindle
{
    public class OriginalSpindle : ISepraysSpindle
    {
        private  List<(string, string)> dl = new List<(string, string)>();
        private int SpindleStart;
        private int SpindleSpeed1;
        private int SpindleSpeed2;
        private int SpindleCooling;
        private int SpindleHome;
        private int SpindleAlarm;
        private int SpindleCheck;
        /// <summary>
        /// 主轴筒夹
        /// </summary>
        private int SpindleClamp;
        private bool _start = false;
        private int _runSpeed = 38;
        private int _idleSpeed = 10;
        private int _maxSpeed = 60000;
        private int _minSpeed = 0;
        /// <summary>
        /// 运动控制卡
        /// </summary>
        private IZMSeries _motion;

        /// <summary>
        /// 主轴控制器是否打开
        /// </summary>
        public bool IsOpen
        {
            get
            {
                if (_motion == null) return false;
                return _motion.Opened;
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
            get { return false; }
        }

        private double _speedRatio = 1;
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
/*            List<(string, string)> dl = new List<(string, string)>
            {
                ("CloseSpindle","Start")
            };
            DebugLog.AddLogger(dl, Level.Start);*/


            dl.Clear();
            dl.Add(("CloseSpindle", "Start"));
            DebugLog.AddLogger(dl, Level.Start);

            err = 0;
            if (!IsOpen)
            {
                err = (int)SystemErr.Spindle_Connect_Err;
                return false;
            }
            bool ret = true;
            err = 0;
/*            dl = new List<(string, string)>
            {
                ("SpindleCooling",SpindleCooling.ToString())
            };
            DebugLog.AddLogger(dl, Level.Info);*/

            dl.Clear();
            dl.Add(("SpindleCooling", SpindleCooling.ToString()));
            DebugLog.AddLogger(dl, Level.Info);

            ret = _motion.SetOutput(SpindleCooling, 0, ref err);
            if (!ret)
            {
                err = (int)SystemErr.Spindle_Close_Cool_Err;
                return false;
            }
/*            dl = new List<(string, string)>
            {
                ("SpindleStart",SpindleStart.ToString())
            };
            DebugLog.AddLogger(dl, Level.Info);*/

            dl.Clear();
            dl.Add(("SpindleStart", SpindleStart.ToString()));
            DebugLog.AddLogger(dl, Level.Info);

            ret = _motion.SetOutput(SpindleStart, 0, ref err);
            if (!ret)
            {
                err = (int)SystemErr.Spindle_Close_Receive_Err;
                return false;
            }
/*            dl = new List<(string, string)>
            {
                ("SpindleSpeed1",SpindleSpeed1.ToString())
            };
            DebugLog.AddLogger(dl, Level.Info);*/

            dl.Clear();
            dl.Add(("SpindleSpeed1", SpindleSpeed1.ToString()));
            DebugLog.AddLogger(dl, Level.Info);

            //设置速度
            ret = _motion.SetOutput(SpindleSpeed1, 0, ref err);
            if (!ret)
            {
                err = (int)SystemErr.Spindle_Close_Speed_Err;
                return false;
            }
/*            dl = new List<(string, string)>
            {
                ("SpindleSpeed2",SpindleSpeed2.ToString())
            };
            DebugLog.AddLogger(dl, Level.Info);*/

            dl.Clear();
            dl.Add(("SpindleSpeed2", SpindleSpeed2.ToString()));
            DebugLog.AddLogger(dl, Level.Info);

            ret = _motion.SetOutput(SpindleSpeed2, 0, ref err);
            if (!ret)
            {
                err = (int)SystemErr.Spindle_Close_Speed_Err;
                return false;
            }
            _start = false;

/*            dl = new List<(string, string)>
            {
                ("CloseSpindle","End")
            };
            DebugLog.AddLogger(dl, Level.End);*/

            dl.Clear();
            dl.Add(("CloseSpindle", "End"));
            DebugLog.AddLogger(dl, Level.End);
            dl.Clear();
            return ret;
        }

        /// <summary>
        /// 连接主轴
        /// </summary>
        /// <param name="parameter"></param>
        /// <returns></returns>
        public bool Connect(object parameter)
        {
            SpindleParameter spindle = (SpindleParameter)parameter;
            _motion = spindle.motion;
            SpindleStart = spindle.SpindleStart;
            SpindleSpeed1 = spindle.SpindleSpeed1;
            SpindleSpeed2 = spindle.SpindleSpeed2;
            SpindleCooling = spindle.SpindleCooling;
            SpindleHome = spindle.SpindleHome;
            SpindleCheck = spindle.SpindleCheck;
            SpindleAlarm = spindle.SpindleAlarm;
            SpindleClamp = spindle.SpindleClamp;
            return true;
        }

        public bool DisConnect()
        {
            int err = 0;
            return CloseSpindle(ref err);
        }

        public bool GetSpeed(ref int speed,ref int err)
        {
            err = 0;
            speed = 37;
            return true;
        }

        /// <summary>
        /// 怠速运行 true-怠速 false - 运行速度
        /// </summary>
        /// <param name="state"></param>
        /// <returns></returns>
        public bool SwitchIdle(bool state, ref int err)
        {
/*            List<(string, string)> dl = new List<(string, string)>
            {
                ("SwitchIdle","Start")
            };
            DebugLog.AddLogger(dl, Level.Start);*/

            dl.Clear();
            dl.Add(("SwitchIdle", "Start"));
            DebugLog.AddLogger(dl, Level.Start);

            err = 0;
            if (!IsOpen)
            {
                err = (int)SystemErr.Spindle_Connect_Err;
                return false;
            }
            bool ret = true;
            if (state)
            {
                //设置速度
/*                dl = new List<(string, string)>
            {
                ("SpindleSpeed1",SpindleSpeed1.ToString())
            };
                DebugLog.AddLogger(dl, Level.Info);*/

                dl.Clear();
                dl.Add(("SpindleSpeed1", SpindleSpeed1.ToString()));
                DebugLog.AddLogger(dl, Level.Info);

                ret = _motion.SetOutput(SpindleSpeed1, 1, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Spindle_SwitchIdle_Run_Err;
                    return false;
                }
/*                dl = new List<(string, string)>
            {
                ("SpindleSpeed2",SpindleSpeed2.ToString())
            };
                DebugLog.AddLogger(dl, Level.Info);*/

                dl.Clear();
                dl.Add(("SpindleSpeed2", SpindleSpeed2.ToString()));
                DebugLog.AddLogger(dl, Level.Info);

                ret = _motion.SetOutput(SpindleSpeed2, 0, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Spindle_SwitchIdle_Run_Err;
                    return false;
                }
            }
            else
            {
/*                dl = new List<(string, string)>
            {
                ("SpindleSpeed1",SpindleSpeed1.ToString())
            };
                DebugLog.AddLogger(dl, Level.Info);*/

                dl.Clear();
                dl.Add(("SpindleSpeed1", SpindleSpeed1.ToString()));
                DebugLog.AddLogger(dl, Level.Info);

                ret = _motion.SetOutput(SpindleSpeed1, 0, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Spindle_SwitchIdle_Idle_Err;
                    return false;
                }
/*                dl = new List<(string, string)>
            {
                ("SpindleSpeed2",SpindleSpeed2.ToString())
            };
                DebugLog.AddLogger(dl, Level.Info);*/

                dl.Clear();
                dl.Add(("SpindleSpeed2", SpindleSpeed2.ToString()));
                DebugLog.AddLogger(dl, Level.Info);

                ret = _motion.SetOutput(SpindleSpeed2, 1, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Spindle_SwitchIdle_Idle_Err;
                    return false;
                }
            }
/*            dl = new List<(string, string)>
            {
                ("SwitchIdle","End")
            };
            DebugLog.AddLogger(dl, Level.End);*/


            dl.Clear();
            dl.Add(("SwitchIdle", "End"));
            DebugLog.AddLogger(dl, Level.End);
            dl.Clear();
            return ret;
        }

        /// <summary>
        /// 打开主轴
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public bool OpenSpindle(ref int err)
        {
/*            List<(string, string)> dl = new List<(string, string)>
            {
                ("OriginalSpindle OpenSpindle","Start")
            };
            DebugLog.AddLogger(dl, Level.Start);*/

            dl.Clear();
            dl.Add(("OriginalSpindle OpenSpindle", "Start"));
            DebugLog.AddLogger(dl, Level.Start);

            if (!IsOpen)
            {
                err = (int)SystemErr.Spindle_Connect_Err;
                return false;
            }
            _start = false;
            bool ret = true;

            /*            dl = new List<(string, string)>
                        {
                            ("SpindleCooling",SpindleCooling.ToString())
                        };
                        DebugLog.AddLogger(dl, Level.Info);*/


            dl.Clear();
            dl.Add(("SpindleCooling", SpindleCooling.ToString()));
            DebugLog.AddLogger(dl, Level.Info);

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
/*            dl = new List<(string, string)>
            {
                ("SpindleStart",SpindleStart.ToString())
            };
            DebugLog.AddLogger(dl, Level.Info);*/

            dl.Clear();
            dl.Add(("SpindleStart", SpindleStart.ToString()));
            DebugLog.AddLogger(dl, Level.Info);

            ret = _motion.SetOutput(SpindleStart, 1, ref err);
            if (!ret)
            {
                err = (int)SystemErr.Spindle_Open_Receive_Err;
                return false;
            }
            //设置速度 要在这里打详细的Log
/*            dl = new List<(string, string)>
            {
                ("SpindleSpeed1",SpindleSpeed1.ToString())
            };
            DebugLog.AddLogger(dl, Level.Info);*/

            dl.Clear();
            dl.Add(("SpindleSpeed1", SpindleSpeed1.ToString()));
            DebugLog.AddLogger(dl, Level.Info);

            ret = _motion.SetOutput(SpindleSpeed1, 0, ref err);
            if (!ret)
            {
                err = (int)SystemErr.Spindle_Open_SetSpeed_Err;
                return false;
            }
            /*            dl = new List<(string, string)>
                        {
                            ("SpindleSpeed2",SpindleSpeed2.ToString())
                        };
                        DebugLog.AddLogger(dl, Level.Info);*/

            dl.Clear();
            dl.Add(("SpindleSpeed2", SpindleSpeed2.ToString()));
            DebugLog.AddLogger(dl, Level.Info);
            ret = _motion.SetOutput(SpindleSpeed2, 1, ref err);
            if (!ret)
            {
                err = (int)SystemErr.Spindle_Open_SetSpeed_Err;
                return false;
            }
            _start = true;
/*            dl = new List<(string, string)>
            {
                ("OriginalSpindle OpenSpindle","End")
            };
            DebugLog.AddLogger(dl, Level.End);*/

            dl.Clear();
            dl.Add(("OriginalSpindle OpenSpindle", "End"));
            DebugLog.AddLogger(dl, Level.End);
            dl.Clear();
            return ret;
        }

        public bool SetSpeed(int speed,ref int err)
        {
            err = 0;
            return true;
        }

        /// <summary>
        /// 主轴复位
        /// </summary>
        /// <returns></returns>
        public  bool ResetSpindle(ref int err)
        {
/*            List<(string, string)> dl = new List<(string, string)>
            {
                ("ResetSpindle","Start")
            };
            DebugLog.AddLogger(dl, Level.Start);*/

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
/*            dl = new List<(string, string)>
            {
                ("SpindleStart",SpindleStart.ToString()),
            };
            DebugLog.AddLogger(dl, Level.Info);*/

            dl.Clear();
            dl.Add(("SpindleStart", SpindleStart.ToString()));
            DebugLog.AddLogger(dl, Level.Info);

            ret = _motion.SetOutput(SpindleStart, 0, ref err);
            if (!ret)
            {
                err = (int)SystemErr.Spindle_Reset_Stop_Err;
                return false;
            }
/*            dl = new List<(string, string)>
            {
                ("SpindleHome",SpindleHome.ToString()),
            };
            DebugLog.AddLogger(dl, Level.Info);*/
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
/*            dl = new List<(string, string)>
            {
                ("SpindleAlarm",SpindleAlarm.ToString()),
            };
            DebugLog.AddLogger(dl, Level.Info);*/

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
/*            dl = new List<(string, string)>
            {
                ("ResetSpindle","End")
            };
            DebugLog.AddLogger(dl, Level.End);*/

            dl.Clear();
            dl.Add(("ResetSpindle", "End"));
            DebugLog.AddLogger(dl, Level.End);
            dl.Clear();
            return true;
        }

        /// <summary>
        /// 获取主轴是否报警
        /// </summary>
        /// <param name="alarm"></param>
        /// <returns></returns>
        public bool GetSpindleAlarm( ref bool alarm,ref int err)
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
            //    ("SpindleAlarm",SpindleAlarm.ToString()),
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

        /// <summary>
        /// 主轴是否转动
        /// </summary>
        /// <param name="run"></param>
        /// <returns></returns>
        public bool ChiefAxisIsRotate(ref bool run,ref int err)
        {
/*            List<(string, string)> dl = new List<(string, string)>
            {
                ("ChiefAxisIsRotate","Start")
            };
            DebugLog.AddLogger(dl, Level.Start);*/

            dl.Clear();
            dl.Add(("ChiefAxisIsRotate", "Start"));
            DebugLog.AddLogger(dl, Level.Start);

            run = false;
            err = 0;
            uint ioValue = 0;
/*            dl = new List<(string, string)>
            {
                ("SpindleCheck",SpindleCheck.ToString()),
            };
            DebugLog.AddLogger(dl, Level.Info);*/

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
                run = true;
            }
            else
            {
                run = false;
            }
/*            dl = new List<(string, string)>
            {
                ("ChiefAxisIsRotate","End")
            };
            DebugLog.AddLogger(dl, Level.End);*/

            dl.Clear();
            dl.Add(("ChiefAxisIsRotate", "End"));
            DebugLog.AddLogger(dl, Level.End);
            dl.Clear();

            return true;
        }

        /// <summary>
        /// 暂时没有样品-
        /// </summary>
        /// <param name="arrive"></param>
        /// <returns></returns>
        public bool CheckSpeed(ref bool arrive,ref int err)
        {
            err = 0;
            arrive = true;
            return true;
        }
    }
}
