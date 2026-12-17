using Seprays.Cutting.Interface;
using Seprays.Motion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Seprays.Cutting.Spindle
{
    public class ServoSpindle : ISepraysSpindle
    {
        private int Axis = -1;
        private int SpindleAlarm;
        private bool _start = false;
        private int _runSpeed = 50;
        private int _idleSpeed = 10;
        private int _maxSpeed = 100000;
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
        /// 关闭主轴
        /// </summary>
        /// <returns></returns>
        public bool CloseSpindle()
        {
            if (!IsOpen) return false;
            bool ret = true;
            int err = 0;
            ret = _motion.Stop(Axis, ref err,2);
            if (!ret) return false;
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
            Axis = spindle.Axis;
            SpindleAlarm = spindle.SpindleAlarm;
            return true;
        }

        public bool DisConnect()
        {
            return CloseSpindle();
        }

        /// <summary>
        /// 获取速度
        /// </summary>
        /// <param name="speed"></param>
        /// <returns></returns>
        public bool GetSpeed(ref int speed)
        {
            float value = 0;
            int err = 0;
            bool ret = _motion.GetSpeed(Axis,ref value,ref err);
            if (!ret) return false;
            speed = (int)(value/360.0);
            return true;
        }

        /// <summary>
        /// 怠速运行 true-怠速 false - 运行速度
        /// </summary>
        /// <param name="state"></param>
        /// <returns></returns>
        public bool SwitchIdle(bool state)
        {
            if (!IsOpen || !IsStart) return false;
            bool ret = true;
            int err = 0;
            if (state)
            {
                //设置速度
                ret = _motion.Stop(Axis, ref err, 2);
                if (!ret) return false;
            }
            else
            {
                ret = _motion.SetPosition(Axis, 0, ref err);
                if (!ret) return false;
                ret = _motion.SetRepDist(Axis, -20000000, ref err);
                if (!ret) return false;
                ret = _motion.SetRepOption(Axis, 1, ref err);
                if (!ret) return false;
                ret = _motion.Move(Axis, MotionDirection.Decrement, ref err);
                if (!ret) return false;
            }
            return ret;
        }

        /// <summary>
        /// 打开主轴
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public bool OpenSpindle()
        {
            if (!IsOpen) return false;

            bool ret = true;
            int err = 0;
            ret = _motion.SetPosition(Axis, 0, ref err);
            if (!ret) return false;
            ret = _motion.SetRepDist(Axis,-20000000,ref err);
            if (!ret) return false;
            ret = _motion.SetRepOption(Axis, 1, ref err);
            if (!ret) return false;
            ret = _motion.Move(Axis, MotionDirection.Decrement, ref err);
            if (!ret) return false;
            _start = true;
            return ret;
        }

        public bool SetSpeed(int speed)
        {
            return true;
        }

        /// <summary>
        /// 主轴复位
        /// </summary>
        /// <returns></returns>
        public bool ResetSpindle()
        {
            if (!IsOpen || !IsStart) return false;
            return true;
        }
        /// <summary>
        /// 主轴是否运行
        /// </summary>
        /// <param name="run"></param>
        /// <returns></returns>
        public bool ChiefAxisIsRotate(ref bool run)
        {
            int err = 0;
            bool ret = _motion.IsStop(Axis, ref run, ref err);
            if (!ret) return false;
            run = !run;
            return true;
        }

        public bool GetSpindleAlarm(ref bool alarm)
        {
            int err = 0;
            alarm = false;
            uint ioValue = 0;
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
    }
}
