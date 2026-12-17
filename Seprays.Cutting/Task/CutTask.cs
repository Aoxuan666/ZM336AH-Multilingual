using Seprays.Model.Localization;
using Seprays.Core;
using Seprays.Core.Control;
using Seprays.Core.Log;
using Seprays.Core.Tools;
using Seprays.Cutting.Cutter;
using Seprays.Cutting.Interface;
using Seprays.Model;
using Seprays.Motion;
using Seprays.Platform;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Threading;

namespace Seprays.Cutting.Task
{
    public class CutTask : ICut
    {
        private const string ThisFile = "CutTask";

        #region 属性
        protected string _moduleName = "CutTask";
        /// <summary>
        /// 启动
        /// </summary>
        protected bool _start = false;
        /// <summary>
        /// 停止
        /// </summary>
        protected bool _stop = false;
        /// <summary>
        /// 暂停
        /// </summary>
        protected bool _pause = false;
        /// <summary>
        /// 急停
        /// </summary>
        protected bool _emerg = false;
        /// <summary>
        /// 暂停事件
        /// </summary>
        protected ManualResetEvent pauseEvent = new ManualResetEvent(false);
        /// <summary>
        /// 任务状态
        /// </summary>
        protected TaskState _state = TaskState.IDEL;
        /// <summary>
        /// 移载档案
        /// </summary>
        private LRParam _sysLRParam;
        /// <summary>
        /// 运动控制卡
        /// </summary>
        private IZMSeries _motion;
        /// <summary>
        /// 铣刀主轴
        /// </summary>
        private ISepraysSpindle _spindle;
        /// <summary>
        /// 锯片主轴
        /// </summary>
        private ISepraysSpindle _sawSpindle;
        /// <summary>
        /// IO表
        /// </summary>
        private SystemIO _systemIO;
        /// <summary>
        /// 系统档案
        /// </summary>
        private SystemParam _systemParam;

        /// <summary>
        /// 切割平台
        /// </summary>
        private IPlatform _platform;

        /// <summary>
        /// 切割任务状态
        /// </summary>
        private CutTaskState _cutState = CutTaskState.IDEL;

        /// <summary>
        /// 是否需要避让等待
        /// </summary>
        private bool _avoidanceWait = false;

        /// <summary>
        /// 切割过程中对应不同数据处理事件
        /// </summary>
        public event CroppingPlatEventHandler.RecvIntDataEventHandler RecvEvent;

        /// <summary>
        /// 避让通知
        /// </summary>
        private bool _isAvoidanceNotice = false;
        private EventReturnType _eventReturnFlag = EventReturnType.False;
        private float _xOffset = 0;
        private float _yOffset = 0;
        //20260525
        private float _xEdgeOffset = 0;
        private float _yEdgeOffset = 0;

        private List<(string, string)> dl = new List<(string, string)>();
        /// <summary>
        /// 是否使用铣刀
        /// </summary>
        private bool UseCutter = false;

        /// <summary>
        /// 是否使用锯片
        /// </summary>
        private bool UseSaw = false;

        //主轴启动
        private bool _spStart = false;
        //主轴低速
        private bool _spLow = false;

        /// <summary>
        /// 换刀刀具类型
        /// </summary>
        private CutterType _changeCutterType = CutterType.Milling;


        private AutoResetEvent avoidanceEvent = new AutoResetEvent(false);
        /// <summary>
        /// 模块名称
        /// </summary>
        public virtual string ModuleName
        {
            get
            {
                return _moduleName;
            }
            set
            {
                _moduleName = value;
            }
        }
        /// <summary>
        /// 方法执行状态
        /// </summary>
        public virtual TaskState State
        {
            get
            {
                return _state;
            }
        }
        /// <summary>
        /// 主轴怠速
        /// </summary>
        public bool SpLowSpeed
        {
            get
            {
                return _spLow;
            }
            set
            {
                _spLow = value;
            }
        }

        //20260525
        /// <summary>
        /// X坐标偏移值
        /// </summary>
        public float OffsetX
        {
            get { return _xOffset; }
            set { _xOffset = value; }
        }


        /// <summary>
        /// Y坐标偏移值
        /// </summary>
        public float OffsetY
        {
            get { return _yOffset; }
            set { _yOffset = value; }
        }
        //202605025
        /// <summary>
        /// X坐标寻边偏移值
        /// </summary>
        public float EdgeOffsetX
        {
            get { return _xEdgeOffset; }
            set { _xEdgeOffset = value; }
        }

        //202605025
        /// <summary>
        /// Y坐标寻边偏移值
        /// </summary>
        public float EdgeOffsetY
        {
            get { return _yEdgeOffset; }
            set { _yEdgeOffset = value; }
        }
        /// <summary>
        /// 事件返回标志
        /// </summary>
        public EventReturnType EventReturnFlag
        {
            get { return _eventReturnFlag; }
            set { _eventReturnFlag = value; }
        }

        private bool _init = false;
        /// <summary>
        /// 切割X轴
        /// </summary>
        private int _axisX = -1;

        /// <summary>
        /// 切割Z轴
        /// </summary>
        private int _axisZ = -1;

        /// <summary>
        /// 切割对应平台轴
        /// </summary>
        private int _axisY = -1;

        /// <summary>
        /// 锯片式R轴
        /// </summary>
        private int _axisR = -1;

        /// <summary>
        /// 铣刀加锯片式锯片Z轴 (预留)
        /// </summary>
        private int _axisZ2 = -1;

        /// <summary>
        /// 切割X轴
        /// </summary>
        public int AxisX
        {
            get { return _axisX; }
        }

        /// <summary>
        /// 切割Z轴
        /// </summary>
        public int AxisZ
        {
            get { return _axisZ; }
        }

        /// <summary>
        /// 平台Y轴
        /// </summary>
        public int AxisY
        {
            get { return _axisY; }
        }

        /// <summary>
        /// 切割R轴
        /// </summary>
        public int AxisR
        {
            get { return _axisR; }
        }

        /// <summary>
        /// 切割Z2轴
        /// </summary>
        public int AxisZ2
        {
            get { return _axisZ2; }
        }

        /// <summary>
        /// 系统档案
        /// </summary>
        public SystemParam SysParam
        {
            get
            {
                return _systemParam;
            }
            set
            {
                _systemParam = value;
            }
        }

        /// <summary>
        /// 产品档案
        /// </summary>
        public LRParam SysLRParam
        {
            get
            {
                return _sysLRParam;
            }
            set
            {
                _sysLRParam = value;
            }
        }


        /// <summary>
        /// 安全避让类型
        /// </summary>
        public bool AvoidanceWait
        {
            get
            {
                return _avoidanceWait;
            }
            set
            {
                _avoidanceWait = value;
            }
        }

        /// <summary>
        /// 避让通知
        /// </summary>
        public bool AvoidanceNotice
        {
            get
            {
                return _isAvoidanceNotice;
            }
        }


        /// <summary>
        /// 切割索引
        /// </summary>
        private int PathIndex;
        /// <summary>
        /// 
        /// </summary>
        private int MI = 0;

        private int spIndex;

        /// <summary>
        /// mark点查找状态
        /// </summary>
        private bool _markSearch = false;

        /// <summary>
        /// 计时器
        /// </summary>
        private TimeSpan ts1 = new TimeSpan(DateTime.Now.Ticks);
        private TimeSpan ts2 = new TimeSpan(DateTime.Now.Ticks);

        /// <summary>
        /// 停止标志
        /// </summary>
        private bool RunStopFlag = false;

        /// <summary>
        /// 切割退出标志
        /// </summary>
        private bool RunExitFlag = false;

        /// <summary>
        /// 启动时间
        /// </summary>
        private TimeSpan _startTime = new TimeSpan(DateTime.Now.Ticks);
        private long StartWorkHours;

        /// <summary>
        /// 生产产品数量
        /// </summary>
        public int ProductNum
        {
            get;
            set;
        }


        /// <summary>
        /// mark点查找状态
        /// </summary>
        public bool MarkSearch
        {
            get { return _markSearch; }
            set { _markSearch = value; }
        }


        /// <summary>
        /// 初始化状态
        /// </summary>
        public bool Init
        {
            get { return _init; }
            set { _init = value; }
        }

        /// <summary>
        ///切割任务状态
        /// </summary>
        public CutTaskState CutState
        {
            get { return _cutState; }
            set { _cutState = value; }
        }

        /// <summary>
        /// 主轴是否转动
        /// </summary>
        public bool ChiefAxisIsRotate
        {
            get; set;
        }
  
        /// <summary>
        /// 换刀刀具类型
        /// </summary>
        public CutterType CutterChange
        {
            get { return _changeCutterType; }

        }
        /// <summary>
        /// 切割对象索引
        /// </summary>
        public int CutIndex
        {
            get; set;
        }

        #endregion

        #region 启动、停止、暂停、急停
        public virtual bool ForceStop(ref int err)
        {
            _stop = true;
            RunStopFlag = true;
            _start = false;
            _avoidanceWait = false;
            _isAvoidanceNotice = false;
            if (_platform != null)
            {
                DualSpindleAvoidanceCoordinator.ForceRelease(_platform.PlatName);
            }
            DualSpindleAvoidanceCoordinator.NotifyAbort();
            MoveZToSafe(ref err);
            return true;
        }


        /// <summary>
        /// 暂停、恢复暂停
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool SwitchPause(bool value, ref int err)
        {
            if (value)
            {
                _pause = true;
                pauseEvent.Reset();
            }
            else
            {
                _pause = false;
                pauseEvent.Set();
            }

            return true;
        }



        /// <summary>
        /// 急停
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool SwitchEmergency(bool value, ref int err)
        {
            if (value)
            {
                _emerg = true;
                _avoidanceWait = false;
                _isAvoidanceNotice = false;
                _start = false;
                _cutState = CutTaskState.IDEL;
                DualSpindleAvoidanceCoordinator.ResetAll();
            }
            else
            {
                _stop = true;
                RunStopFlag = true;
                _start = false;
                _emerg = false;
                if (_platform != null)
                {
                    DualSpindleAvoidanceCoordinator.ForceRelease(_platform.PlatName);
                }
                DualSpindleAvoidanceCoordinator.NotifyAbort();
            }
            return true;
        }

        /// <summary>
        /// 启动
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool Start(ref int err)
        {
            dl.Clear();
            dl.Add(("CutTask", "Start Start"));
            DebugLog.AddLogger(dl, Level.Start);
            _start = true;
            _startTime = new TimeSpan(DateTime.Now.Ticks);
            StartWorkHours = _systemParam.WorkHours;
            RunStopFlag = false;
            _avoidanceWait = false;
            _isAvoidanceNotice = false;
            pauseEvent.Set();
            _cutState = CutTaskState.IDEL;
            dl.Clear();
            dl.Add(("CutTask", "Start End"));
            DebugLog.AddLogger(dl, Level.End);
            return true;
        }

        /// <summary>
        /// 停止
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool Stop(ref int err)
        {

            dl.Clear();
            dl.Add(("CutTask", "Stop Start"));
            DebugLog.AddLogger(dl, Level.Start);
            _start = false;
            _stop = true;
            RunStopFlag = true;
            _avoidanceWait = false;
            _isAvoidanceNotice = false;
            if (_platform != null)
            {
                DualSpindleAvoidanceCoordinator.ForceRelease(_platform.PlatName);
            }
            DualSpindleAvoidanceCoordinator.NotifyAbort();
            bool ret = true;
            ret = _platform.VacuumClose(ref err);
            if (!ret)
            {
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }


            dl.Clear();
            dl.Add(("CutTask", "Stop End"));
            DebugLog.AddLogger(dl, Level.End);
            return true;
        }

        #endregion

        #region 模块方法
        /// <summary>
        /// 回零前检查
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool HomeCheck(ref int err)
        {
            bool ret = true;
            err = 0;
            _avoidanceWait = false;
            _isAvoidanceNotice = false;
            _cutState = CutTaskState.IDEL;
            if (!_start)
            {
                ret = ZAxisHomeFun(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = Z2AxisHomeFun(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            else
            {
                ret = _motion.Move(AxisZ, 0, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (AxisZ2 != -1)
                {
                    ret = _motion.Move(AxisZ2, 0, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            return ret;
        }
        /// <summary>
        /// 回零前检查等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool HomeCheckWait(ref int err)
        {
            bool ret = true;
            err = 0;
            if (!_start)
            {
                ret = ZAxisHomeWait(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = Z2AxisHomeWait(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            else
            {
                ret = _motion.WaitAxis(AxisZ, 0, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (AxisZ2 != -1)
                {
                    ret = _motion.WaitAxis(AxisZ2, 0, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            return ret;
        }

        public virtual bool ModuleHome(ref int err)
        {
            bool ret = true;
            err = 0;
            ret = XAxisHomeFun(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = YAxisHomeFun(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            return ret;
        }

        public virtual bool ModuleHomeWait(ref int err)
        {
            bool ret = true;
            err = 0;
            ret = XAxisHomeWait(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = YAxisHomeWait(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }


            return ret;
        }
        #endregion

        #region 回零操作

        /// <summary>
        /// 切割R轴回零
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        public bool RAxisHomeFun(ref int err)
        {
            dl.Clear();
            dl.Add(("CutTask", "RAxisHomeFun Start"));
            DebugLog.AddLogger(dl, Level.Start);
            err = 0;
            //先打开R轴气缸
            bool ret = true;
            if (AxisR != -1)
            {
                ret = _motion.Home(AxisR, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_CutTask_R_Failed;
                }
            }
            dl.Clear();
            dl.Add(("CutTask", "RAxisHomeFun End"));
            DebugLog.AddLogger(dl, Level.End);
            return ret;
        }

        /// <summary>
        /// 等待切割R轴回零完成
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool RAxisHomeWait(ref int err)
        {
            bool ret = true;
            err = 0;
            if (AxisR != -1)
            {
                ret = _motion.HomeWaitAxis(AxisR, ref err);
                if (!ret)
                {
                    MyLog.ErrLog(" ERR:" + err);
                    err = (int)SystemErr.Err_CutTask_R_Failed;
                    return false;
                }
                ret = AxisRRotate(true, ref err);
            }

            ////走到0度补偿位
            //ret = _motion.Move(AxisR, _systemParam.CompensateR, true, ref err);
            //if (!ret)
            //{
            //    err = (int)SystemErr.Err_CutTask_R_Failed;
            //    return false;
            //}


            //ret = _motion.WaitAxis(AxisR, _systemParam.CompensateR, 0.1f, ref err);
            //if (!ret)
            //{
            //    err = (int)SystemErr.Err_CutTask_R_Failed;
            //    return false;
            //}



            ////回零完成 夹紧R轴气缸
            //ret = _motion.SetOutput(_systemIO.Output.RCylinderRelease.index, 0, ref err);
            //if (!ret) return false;
            //ret = _motion.SetOutput(_systemIO.Output.RCylinderClamping.index, 1, ref err);
            //if (!ret) return false;
            return ret;
        }
        /// <summary>
        /// Z轴回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool ZAxisHomeFun(ref int err)
        {

            bool ret = true;
            if (AxisZ != -1)
            {
                ret = _motion.Home(AxisZ, ref err);
                if (!ret)
                {
                    MyLog.ErrLog(" ERR:" + err);
                    err = (int)SystemErr.Err_CutTask_Z_Failed;
                    return false;
                }

            }
            return ret;
        }
        /// <summary>
        /// Z轴回零等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool ZAxisHomeWait(ref int err)
        {

            bool ret = true;
            if (AxisZ != -1)
            {
                ret = _motion.HomeWaitAxis(AxisZ, ref err);
                if (!ret)
                {
                    MyLog.ErrLog(" ERR:" + err);
                    err = (int)SystemErr.Err_CutTask_Z_Failed;
                    return false;
                }

            }
            return ret;
        }
        /// <summary>
        /// Z轴回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool Z2AxisHomeFun(ref int err)
        {

            bool ret = true;
            if (AxisZ2 != -1)
            {
                ret = _motion.Home(AxisZ2, ref err);
                if (!ret)
                {
                    MyLog.ErrLog(" ERR:" + err);
                    err = (int)SystemErr.Err_CutTask_Z2_Failed;
                    return false;
                }

            }
            return ret;
        }
        /// <summary>
        /// Z轴回零等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool Z2AxisHomeWait(ref int err)
        {
            bool ret = true;
            if (AxisZ2 != -1)
            {
                ret = _motion.HomeWaitAxis(AxisZ2, ref err);
                if (!ret)
                {
                    MyLog.ErrLog(" ERR:" + err);
                    err = (int)SystemErr.Err_CutTask_Z2_Failed;
                    return false;
                }

            }
            return ret;
        }

        /// <summary>
        /// X轴回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool XAxisHomeFun(ref int err)
        {
            bool ret = true;
            if (AxisX != -1)
            {
                ret = _motion.Home(AxisX, ref err);
                if (!ret)
                {
                    MyLog.ErrLog(" ERR:" + err);
                    err = (int)SystemErr.Err_CutTask_X_Failed;
                    return false;
                }

            }
            return ret;
        }
        /// <summary>
        /// X轴回零等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool XAxisHomeWait(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            if (AxisX != -1)
            {
                ret = _motion.HomeWaitAxis(AxisX, ref err);
                if (!ret)
                {
                    MyLog.ErrLog(" ERR:" + err);
                    err = (int)SystemErr.Err_CutTask_X_Failed;
                    return false;
                }

            }
            return ret;
        }

        /// <summary>
        /// Y轴回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool YAxisHomeFun(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            if (AxisY != -1 && _axisY != _platform.DevParameter.AxisIndex)
            {
                ret = _motion.Home(AxisY, ref err);
                if (!ret)
                {
                    MyLog.ErrLog(" ERR:" + err);
                    err = (int)SystemErr.Err_CutTask_Y_Failed;
                    return false;
                }

            }
            return ret;
        }

        /// <summary>
        /// Y轴回零等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool YAxisHomeWait(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            if (AxisY != -1 && _axisY != _platform.DevParameter.AxisIndex)
            {
                ret = _motion.HomeWaitAxis(AxisY, ref err);
                if (!ret)
                {
                    MyLog.ErrLog(" ERR:" + err);
                    err = (int)SystemErr.Err_CutTask_Y_Failed;
                    return false;
                }

            }
            return ret;
        }
        #endregion

        #region 运行到待机位


        /// <summary>
        /// 模块回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool ModuleSafe(ref int err)
        {
            bool ret = true;
            err = 0;
            ret = MoveXToSafeby(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = MoveYToSafeby(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            return ret;
        }
        /// <summary>
        /// 模块回零等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool ModuleSafeWait(ref int err)
        {
            bool ret = true;
            err = 0;
            ret = WaitXToSafeby(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = WaitYToSafeby(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            if (!_start)
            {
                //R轴回零考虑写在 运行到待机位等待里面
                ret = RAxisHomeFun(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = RAxisHomeWait(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            return ret;
        }


        /// <summary>
        /// 移动切割X轴到待机位
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        public bool MoveXToSafeby(ref int err)
        {

            dl.Clear();
            dl.Add(("MoveXToSafeby", "Start"));
            DebugLog.AddLogger(dl, Level.Start);
            float pos = 0;
            err = 0;
            if (spIndex == 1)
            {
                pos = _systemParam.SafeLocationX;
            }
            else if (spIndex == 2)
            {
                pos = _systemParam.SafeLocationX2;
            }
            bool ret = _motion.Move(AxisX, pos, true, ref err);

            dl.Clear();
            dl.Add(("MoveXToSafeby", "End"));
            DebugLog.AddLogger(dl, Level.End);

            return ret;
        }

        /// <summary>
        /// 等待切割X轴移动到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool WaitXToSafeby(ref int err)
        {
            dl.Clear();
            dl.Add(("CutTask", "WaitXToSafeby Start"));
            DebugLog.AddLogger(dl, Level.Start);
            float pos = 0;
            bool ret;
            err = 0;
            if (spIndex == 1)
            {
                pos = _systemParam.SafeLocationX;
            }
            else if (spIndex == 2)
            {
                pos = _systemParam.SafeLocationX2;
            }
            ret = _motion.WaitAxis(AxisX, pos, 0.1f, ref err);

            dl.Clear();
            dl.Add(("CutTask", "WaitXToSafeby End"));
            DebugLog.AddLogger(dl, Level.End);
            return ret;
        }

        /// <summary>
        /// 移动切割X轴到待机位
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        public bool MoveYToSafeby(ref int err)
        {
            err = 0;
            return true;

            //dl.Clear();
            //dl.Add(("MoveYToSafeby", "Start"));
            //DebugLog.AddLogger(dl, Level.Start);
            //err = 0;


            //dl.Clear();
            //dl.Add(("MoveYToSafeby", "End"));
            //DebugLog.AddLogger(dl, Level.End);

            //return ret;
        }

        /// <summary>
        /// 等待切割X轴移动到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool WaitYToSafeby(ref int err)
        {
            err = 0;
            return true;
            //dl.Clear();
            //dl.Add(("CutTask", "WaitYToSafeby Start"));
            //DebugLog.AddLogger(dl, Level.Start);
            //float pos = 0;
            //bool ret;
            //err = 0;
            //if (spIndex == 1)
            //{
            //    pos = _systemParam.SafeLocationX;
            //}
            //else if (spIndex == 2)
            //{
            //    pos = _systemParam.SafeLocationX2;
            //}
            //ret = _motion.WaitAxis(AxisX, pos, 0.1f, ref err);

            //dl.Clear();
            //dl.Add(("CutTask", "WaitYToSafeby End"));
            //DebugLog.AddLogger(dl, Level.End);
            //return ret;
        }


        /// <summary>
        /// 移动Z轴到安全位（包含Z1、Z2轴）
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool MoveZToSafe(ref int err)
        {

            dl.Clear();
            dl.Add(("MoveZToSafe", "Start"));
            DebugLog.AddLogger(dl, Level.Start);
            float pos = _systemParam.SafeZ;
            if (spIndex == 2)
            {
                pos = _systemParam.SafeZ2;
            }
            bool ret;
            err = 0;
            ret = _motion.Move(AxisZ, pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            if (_systemParam.spindlesType == SpindlesType.Cutter_Saw)
            {
                ret = _motion.Move(AxisZ2, _systemParam.SafeZ2, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = _motion.WaitAxis(AxisZ2, _systemParam.SafeZ2, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            ret = _motion.WaitAxis(AxisZ, pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }


            dl.Clear();
            dl.Add(("MoveZToSafe", "End"));
            DebugLog.AddLogger(dl, Level.End);
            return ret;
        }

        /// <summary>
        /// 移动切割平台到安全待机位(包含切割所有轴)
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool MoveToSafePos(ref int err, bool onLine = false)
        {
            bool ret = true;
            err = 0;
            MyLog.TLog(ThisFile, "MoveToSafe", 0, "1");
            ret = MoveZToSafe(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = MoveXToSafeby(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = _platform.MoveToSafe(onLine, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = WaitXToSafeby(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            return ret;

        ERR:
            return false;
        }

        #endregion

        /// <summary>
        /// 初始化切割任务
        /// </summary>
        /// <param name="param"></param>
        /// <param name="systemParam"></param>
        /// <param name="systemIo"></param>
        /// <param name="series"></param>
        /// <param name="platform"></param>
        /// <param name="onLine">是否是在线机</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool InitCutTask(LRParam param, SystemParam systemParam, SystemIO systemIo,
             IZMSeries series, IPlatform platform, ISepraysSpindle spindle, ISepraysSpindle spindle2, bool onLine, ref int err)
        {
            err = 0;
            _sysLRParam = param;
            _systemParam = systemParam;
            _systemIO = systemIo;
            _platform = platform;
            _motion = series;
            _spindle = spindle;
            _sawSpindle = spindle2;
            EnablePalletizeAxis(ref err);
            _init = true;
            return true;
        }


        private bool GetCutModel(int model, out bool return1, out bool again)
        {

            dl.Clear();
            dl.Add(("CutTask", "GetCutModel Start"));
            DebugLog.AddLogger(dl, Level.Start);
            return1 = false;
            again = false;
            switch (model)
            {
                case (int)PatiernType.Back_Plunge_Return:
                case (int)PatiernType.Back_Return:
                case (int)PatiernType.Plunge_Return:
                case (int)PatiernType.Return:
                    return1 = true;
                    again = false;
                    break;
                case (int)PatiernType.Back_Plunge_Again:
                case (int)PatiernType.Back_Again:
                case (int)PatiernType.Plunge_Again:
                case (int)PatiernType.Again:
                    return1 = false;
                    again = true;
                    break;
                case (int)PatiernType.ALL:
                case (int)PatiernType.Back_Again_Return:
                case (int)PatiernType.Plunge_Again_Return:
                case (int)PatiernType.Again_Return:
                    return1 = true;
                    again = true;
                    break;

            }
            dl.Clear();
            dl.Add(("CutTask", "GetCutModel End"));
            DebugLog.AddLogger(dl, Level.End);
            return true;
        }

        /// <summary>
        /// 切割任务
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool Run(ref int err)
        {
            bool bEdgeOffset = false;
            bool rest = false;
            try
            {
                dl.Clear();
                dl.Add(("CutTask", "Run Start"));
                DebugLog.AddLogger(dl, Level.Start);
                //((ZMMontion)_motion).TraceFile(2, "");
                string msg = "";
                UseCutter = false;
                UseSaw = false;
                RunStopFlag = false;
                bool ret = true;
                bool isVision = false;
                int mode = 0;
                bool again = false; //重刀
                bool returnModel = false;//回刀
                PointF start = new PointF();
                PointF end = new PointF();
                int spindleReset = 0;
                RunExitFlag = false;
                err = 0;
                MI = 0;
                PathIndex = 0;
                //先更新平台和切割任务状态
                _platform.CurrPlatPos = PlatPos.Workpos;
                _platform.CurrPlatSatus = PlatState.Run;
                _cutState = CutTaskState.RUN;

                if (_systemParam.CurSegmentNuber == 0)
                {
                    _systemParam.CurSegmentNuber = 1;
                }

                if (_platform.PlatName == 1)
                {
                    isVision = _systemParam.LeftVisionParaPosition;
                }
                else if (_platform.PlatName == 2)
                {
                    isVision = _systemParam.RightVisionParaPosition;
                    if (_systemParam.spindlesType == SpindlesType.DoubleCutter)
                    {
                        spIndex = 2;
                    }
                }
                //检查档案数据
                if (_sysLRParam.dt.Rows.Count <= 0)
                {
                    err = (int)SystemErr.Err_CutTask_NO_PATH;
                    _cutState = CutTaskState.IDEL;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            SPINDLE:
                bool chiefStop = false;
                bool arrive = false;
                pauseEvent.WaitOne();
                dl.Clear();
                dl.Add(("CutTask", " pauseEvent.WaitOne()"));
                DebugLog.AddLogger(dl, Level.Info);
                if (_systemParam.spindlesType == SpindlesType.Cutter_Saw)
                {
                    if (IsValueInDataTable(_sysLRParam.dt, "CUTTER", "0"))
                    {
                        //检测当前档案切割类型
                        ret = _spindle.ChiefAxisIsRotate(ref chiefStop, ref err);
                        if (!ret)
                        {
                            if (spindleReset < 3)
                            {
                                goto SPINDLE;
                            }
                            MyLog.ErrLog(" ERR:" + err);
                            goto ERR;
                        }
                        if (chiefStop)
                        {
                            _spindle.ResetSpindle(ref err);
                            Thread.Sleep(2000);
                            ret = _spindle.OpenSpindle(ref err);
                            if (!ret)
                            {
                                if (spindleReset < 3)
                                {
                                    goto SPINDLE;
                                }
                                MyLog.ErrLog(" ERR:" + err);
                                goto ERR;
                            }
                        }
                        _spindle.SwitchIdle(false, ref err);
                        ret = _spindle.CheckSpeed(ref arrive, ref err);
                        if (!ret)
                        {
                            if (spindleReset < 3)
                            {
                                goto SPINDLE;
                            }
                            err = (int)SystemErr.Sig_Spindle1_Turn;
                            goto ERR;
                        }
                        if (!arrive)
                        {
                            if (spindleReset < 3)
                            {
                                goto SPINDLE;
                            }
                            err = (int)SystemErr.Sig_Spindle1_SpeedCheck;
                            MyLog.ErrLog(" ERR:" + err);
                            goto ERR;
                        }
                    }
                    else
                    {
                        if (!_systemParam.bSawSpinCloseMainAxis)
                            _spindle.CloseSpindle(ref err);
                    }
                    if (IsValueInDataTable(_sysLRParam.dt, "CUTTER", "1"))
                    {
                        ret = _sawSpindle.ChiefAxisIsRotate(ref chiefStop, ref err);
                        if (!ret)
                        {
                            if (spindleReset < 3)
                            {
                                goto SPINDLE;
                            }
                            MyLog.ErrLog(" ERR:" + err);
                            goto ERR;
                        }
                        if (chiefStop)
                        {
                            _sawSpindle.ResetSpindle(ref err);
                            Thread.Sleep(2000);
                            ret = _sawSpindle.OpenSpindle(ref err);
                            if (!ret)
                            {
                                if (spindleReset < 3)
                                {
                                    goto SPINDLE;
                                }
                                MyLog.ErrLog(" ERR:" + err);
                                goto ERR;
                            }
                        }
                        _sawSpindle.SwitchIdle(false, ref err);
                        ret = _sawSpindle.CheckSpeed(ref arrive, ref err);
                        if (!ret)
                        {
                            if (spindleReset < 3)
                            {
                                goto SPINDLE;
                            }
                            err = (int)SystemErr.Sig_Saw_Turn;
                            MyLog.ErrLog(" ERR:" + err);
                            goto ERR;
                        }
                        if (!arrive)
                        {
                            if (spindleReset < 3)
                            {
                                goto SPINDLE;
                            }
                            err = (int)SystemErr.Sig_Saw_SpeedCheck;
                            MyLog.ErrLog(" ERR:" + err);
                            goto ERR;
                        }
                    }
                    else
                    {
                        if (!_systemParam.bSawSpinCloseMainAxis)
                            _sawSpindle.CloseSpindle(ref err);
                    }
                }
                else if (_systemParam.spindlesType == SpindlesType.Saw)
                {
                    ret = _sawSpindle.ChiefAxisIsRotate(ref chiefStop, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    if (chiefStop)
                    {
                        _sawSpindle.ResetSpindle(ref err);
                        Thread.Sleep(2000);
                        ret = _sawSpindle.OpenSpindle(ref err);
                        if (!ret)
                        {
                            if (spindleReset < 3)
                            {
                                goto SPINDLE;
                            }
                            MyLog.ErrLog(" ERR:" + err);
                            goto ERR;
                        }
                    }
                    _sawSpindle.SwitchIdle(false, ref err);
                    ret = _sawSpindle.CheckSpeed(ref arrive, ref err);
                    if (!ret)
                    {
                        if (spindleReset < 3)
                        {
                            goto SPINDLE;
                        }
                        err = (int)SystemErr.Sig_Saw_Turn;
                        MyLog.ErrLog(" ERR:" + err);
                        goto ERR;
                    }
                    if (!arrive)
                    {
                        if (spindleReset < 3)
                        {
                            goto SPINDLE;
                        }
                        err = (int)SystemErr.Sig_Saw_SpeedCheck;
                        MyLog.ErrLog(" ERR:" + err);
                        goto ERR;
                    }
                }
                else
                {
                    ret = _spindle.ChiefAxisIsRotate(ref chiefStop, ref err);
                    if (!ret)
                    {
                        if (spindleReset < 3)
                        {
                            goto SPINDLE;
                        }
                        MyLog.ErrLog(" ERR:" + err);
                        goto ERR;
                    }
                    if (chiefStop)
                    {
                        _spindle.ResetSpindle(ref err);
                        Thread.Sleep(2000);
                        ret = _spindle.OpenSpindle(ref err);
                        if (!ret)
                        {
                            if (spindleReset < 3)
                            {
                                goto SPINDLE;
                            }
                            MyLog.ErrLog(" ERR:" + err);
                            goto ERR;
                        }
                    }
                    _spindle.SwitchIdle(false, ref err);
                    ret = _spindle.CheckSpeed(ref arrive, ref err);
                    if (!ret)
                    {
                        if (spindleReset < 3)
                        {
                            goto SPINDLE;
                        }
                        err = (int)SystemErr.Sig_Spindle1_Turn;
                        MyLog.ErrLog(" ERR:" + err);
                        goto ERR;
                    }
                    if (!arrive)
                    {
                        if (spindleReset < 3)
                        {
                            goto SPINDLE;
                        }
                        err = (int)SystemErr.Sig_Spindle1_SpeedCheck;
                        MyLog.ErrLog(" ERR:" + err);
                        goto ERR;
                    }
                }
                ts1 = new TimeSpan(DateTime.Now.Ticks);

                // 记录平台切割开始时间
                if (_platform.PlatName == 2)
                {
                    _systemParam.CuttingStartTime_Right = DateTime.Now;
                }
                else
                {
                    _systemParam.CuttingStartTime_Left = DateTime.Now;
                }

                if (_sysLRParam.CutAmountAppoint) //上层档案指定第一笔为mark
                {

                    //如果是多MARK点需要计算笔画对应组别mark点
                    if (_sysLRParam.MuchMark || _sysLRParam.Workpiece > 1)
                    {
                        int mIndex = -1;
                        int startIndex = Convert.ToInt32(_sysLRParam.CutAmountStart) - 1;
                        if (startIndex > 0)
                        {
                            for (int i = startIndex; i >= 0; i--)
                            {
                                string m = _sysLRParam.dt.Rows[i][1].ToString();
                                if (m == "M")
                                {
                                    for (int ii = 0; ii < _sysLRParam.dt.Rows.Count - 1; ii++)
                                    {
                                        string mm = _sysLRParam.dt.Rows[ii][1].ToString();
                                        if (mm == "M")
                                        {
                                            mIndex++;
                                            if (Convert.ToInt32(_sysLRParam.dt.Rows[ii][0].ToString()) - 1 == Convert.ToInt32(_sysLRParam.dt.Rows[i][0].ToString()) - 1)
                                            {
                                                MI = mIndex;
                                                break;
                                            }
                                        }
                                    }
                                    break;
                                }
                            }
                        }
                    }
                }

                if (isVision)
                {
                    bool isLoop = true;
                    while (isLoop)
                    {
                        if (RunStopFlag) return false;
                        err = 0;

                        ret = VerifyMarkFun(_axisX, _axisY, MI, ref err);
                        if (!ret)
                        {
                            if (err == 0)
                            {
                                if (_systemParam.ManualMode)
                                {
                                    isLoop = false;
                                    MoveToSafePos(ref err);
                                    err = (int)SystemErr.Err_CutTask_FIND_MARK_FAIL;
                                    MyLog.ErrLog(" ERR:" + err);
                                    goto ERR;
                                }
                                else
                                {
                                    if (_systemParam.MarkRetry)
                                    {
                                        MessageResult result = MessageWindow.ShowDialog(Lang.T("是否重新寻找Mark点"), MessageButton.YesNo, MessageLevel.Warn);
                                        if (result.Type == ResultType.No)
                                        {
                                            isLoop = false;
                                            RunExitFlag = true;
                                            MoveToSafePos(ref err);
                                            err = (int)SystemErr.Err_CutTask_FIND_MARK_FAIL;
                                            MyLog.ErrLog(" ERR:" + err);
                                            return false;
                                        }
                                        else
                                        {
                                            isLoop = true;
                                            RunExitFlag = false;
                                            MessageWindow.ShowDialog(Lang.T("请注意，平台将退出"), MessageButton.Yes, MessageLevel.None);
                                            ret = MoveToSafePos(ref err);
                                            //这里待添加下吸集尘结构处理 下集尘状态板子会被吸住

                                            MessageWindow.ShowDialog(Lang.T("点击确定，系统将再次查找Mark点"), MessageButton.Yes, MessageLevel.None);
                                            ret = MoveInWorkPos(ref err);
                                        }
                                    }
                                    else
                                    {
                                        isLoop = false;
                                        MoveToSafePos(ref err);
                                        err = (int)SystemErr.Err_CutTask_FIND_MARK_FAIL;
                                        MyLog.ErrLog(" ERR:" + err);
                                        goto ERR;
                                    }
                                }
                            }
                            else
                            {
                                msg = GetErrDescription(err);
                                MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
                                isLoop = false;
                                RunExitFlag = true;
                                return true;
                            }
                        }
                        else
                        {
                            isLoop = false;
                            break;
                        }
                    }

                }
                else
                {
                    _sysLRParam.CurMarkPoint1.X = _sysLRParam.BaseMarkPoint1[MI].X;
                    _sysLRParam.CurMarkPoint1.Y = _sysLRParam.BaseMarkPoint1[MI].Y;
                    _sysLRParam.CurMarkPoint2.X = _sysLRParam.BaseMarkPoint2[MI].X;
                    _sysLRParam.CurMarkPoint2.Y = _sysLRParam.BaseMarkPoint2[MI].Y;
                }
                //}

                for (int index = 0; index < _sysLRParam.dt.Rows.Count; index++)
                {
                    float dst = 0;
                    if (RunStopFlag)
                    {
                        goto STOP;
                    }

                    PathIndex = index;
                    if (PathIndex < _sysLRParam.CutAmountStart - 1 || PathIndex > _sysLRParam.CutAmountEnd - 1)
                    {
                        dl.Clear();
                        dl.Add(("PathIndex", PathIndex.ToString()));
                        dl.Add(("CutAmountStart", _sysLRParam.CutAmountStart.ToString()));
                        dl.Add(("CutAmountEnd", _sysLRParam.CutAmountEnd.ToString()));
                        DebugLog.AddLogger(dl, Level.Info);
                        continue;
                    }

                    if (_systemParam.spindlesType == SpindlesType.DoubleCutter)
                    {
                        int curRowType = Convert.ToInt32(_sysLRParam.dt.Rows[index][11].ToString());
                        if (curRowType == 7)
                        {
                            // 进入多 Mark 查点前先释放上一段切割干涉区占用，避免与 _verifyMarkObj 产生锁序冲突
                            if (DualSpindleAvoidanceCoordinator.IsZoneOwner(_platform.PlatName))
                            {
                                ret = DualSpindleAvoidanceCoordinator.ReleaseAllForPlatform(
                                    _platform.PlatName, _motion, _systemParam, true, false, () => RunStopFlag || _emerg, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                _isAvoidanceNotice = false;
                                UpdateAvoidanceState();
                            }
                        }
                        else
                        {
                            float pathMaxX;
                            if (TryCalculatePathMaxX(index, true, out pathMaxX))
                            {
                                float camMaxX;
                                if (TryCalculatePathMaxX(index, false, out camMaxX) && camMaxX > pathMaxX)
                                {
                                    pathMaxX = camMaxX;
                                }
                                bool isOwner;
                                ret = DualSpindleAvoidanceCoordinator.EnsureMoveXSafeForOwnedTask(
                                    _platform.PlatName, pathMaxX, _motion, _systemParam, () => RunStopFlag || _emerg, ref err, out isOwner);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                _isAvoidanceNotice = isOwner;
                                UpdateAvoidanceState();
                            }
                        }
                    }
                    msg = "";
                    err = 0;


                    if (_sysLRParam.CutAmountAppoint)
                    {

                        if (PathIndex + 1 > Convert.ToInt32(_sysLRParam.appointDt.Rows[_sysLRParam.appointDt.Rows.Count - 1][0].ToString()))
                        {
                            break;
                        }
                        bool is_Appoint = Convert.ToBoolean(_sysLRParam.appointDt.Rows[PathIndex + 1 - _sysLRParam.CutAmountStart][2]);
                        if (!is_Appoint) continue;
                        int Ttype = Convert.ToInt32(_sysLRParam.appointDt.Rows[PathIndex + 1 - _sysLRParam.CutAmountStart][3]);
                        if (Ttype == 7)
                        {
                            if (MI == Convert.ToInt32(_sysLRParam.appointDt.Rows[PathIndex + 1 - _sysLRParam.CutAmountStart][0]) - 1)
                            {
                                continue;
                            }

                            RecvEvent(_platform.PlatName.ToString() + "," + MI.ToString(), (int)EventType.BarCode_UpType);

                            if (isVision && is_Appoint)
                            {
                                MI = Convert.ToInt32(_sysLRParam.dt.Rows[PathIndex][2]) - 1;
                                bool isLoop = true;
                                while (isLoop)
                                {
                                    if (RunStopFlag) return false;
                                    err = 0;

                                    ret = VerifyMarkFun(_axisX, _axisY, MI, ref err);
                                    if (!ret)
                                    {
                                        if (err == 0)
                                        {
                                            if (_systemParam.ManualMode)
                                            {
                                                isLoop = false;
                                                MoveToSafePos(ref err);
                                                err = (int)SystemErr.Err_CutTask_FIND_MARK_FAIL;
                                                MyLog.ErrLog(" ERR:" + err);
                                                goto ERR;
                                            }
                                            else
                                            {
                                                if (_systemParam.MarkRetry)
                                                {
                                                    MessageResult result = MessageWindow.ShowDialog(Lang.T("是否重新寻找Mark点"), MessageButton.YesNo, MessageLevel.Warn);
                                                    if (result.Type == ResultType.No)
                                                    {
                                                        isLoop = false;
                                                        RunExitFlag = true;
                                                        MoveToSafePos(ref err);
                                                        err = (int)SystemErr.Err_CutTask_FIND_MARK_FAIL;
                                                        MyLog.ErrLog(" ERR:" + err);
                                                        return false;
                                                    }
                                                    else
                                                    {
                                                        isLoop = true;
                                                        RunExitFlag = false;
                                                        MessageWindow.ShowDialog(Lang.T("请注意，平台将退出"), MessageButton.Yes, MessageLevel.None);
                                                        ret = MoveToSafePos(ref err);
                                                        //这里待添加下吸集尘结构处理 下集尘状态板子会被吸住

                                                        MessageWindow.ShowDialog(Lang.T("点击确定，系统将再次查找Mark点"), MessageButton.Yes, MessageLevel.None);
                                                        ret = MoveInWorkPos(ref err);
                                                    }
                                                }
                                                else
                                                {
                                                    isLoop = false;
                                                    MoveToSafePos(ref err);
                                                    err = (int)SystemErr.Err_CutTask_FIND_MARK_FAIL;
                                                    MyLog.ErrLog(" ERR:" + err);
                                                    goto ERR;
                                                }
                                            }
                                        }
                                        else
                                        {
                                            msg = GetErrDescription(err);
                                            MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
                                            isLoop = false;
                                            RunExitFlag = true;
                                            return true;
                                        }
                                    }
                                    else
                                    {
                                        isLoop = false;
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                MI = Convert.ToInt32(_sysLRParam.dt.Rows[PathIndex][2]) - 1;
                                _sysLRParam.CurMarkPoint1.X = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][3]);
                                _sysLRParam.CurMarkPoint1.Y = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][4]);
                                _sysLRParam.CurMarkPoint2.X = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][7]);
                                _sysLRParam.CurMarkPoint2.Y = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][8]);
                            }
                        }
                        RecvEvent(PathIndex.ToString() + "," + _sysLRParam.dt.Rows[PathIndex][11].ToString(), 11002);
                        RecvEvent(_platform.PlatName.ToString() + "," + PathIndex.ToString() + "," + "3", 11001);
                        //20260525
                        if (Ttype == 1)
                        {
                            if (_sysLRParam.dt.Columns.Count <= 17) bEdgeOffset = false;
                            else if (_sysLRParam.dt.Rows[PathIndex][17] == null) bEdgeOffset = false;
                            else
                                rest = bool.TryParse(_sysLRParam.dt.Rows[PathIndex][17].ToString(), out bEdgeOffset);
                            if (!rest) bEdgeOffset = false;

                            if (bEdgeOffset)
                            {
                                ret = MoveToPhotoPos(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                                //先把原来的实际记录下来
                                _xEdgeOffset = 0; _yEdgeOffset = 0;
                                //去拍照位
                                ret = MoveToCameraFocalDistance(true, false, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = EdgeOffsetProcess(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //再次限制下切割位置防止补偿异常
                                if (_xEdgeOffset > _sysLRParam.edgeOffsetMax)
                                    _xEdgeOffset = 0;
                                if (_yEdgeOffset > _sysLRParam.edgeOffsetMax)
                                    _yEdgeOffset = 0;
                            }
                        }

                        try
                        {
                            if (Ttype != 7)
                            {
                                //切割模式
                                mode = Convert.ToInt32(_sysLRParam.dt.Rows[PathIndex][2].ToString(), 16);
                                //获取是否需要回刀或重刀
                                ret = GetCutModel(mode, out returnModel, out again);
                                CutterType cutterModel = (CutterType)Convert.ToInt32(_sysLRParam.dt.Rows[PathIndex][13].ToString());
                                dst = CurPathDst(_sysLRParam.dt, PathIndex);
                                if (is_Appoint)
                                {
                                    if (cutterModel == CutterType.Milling)
                                    {
                                        UseCutter = true;
                                        //从锯片切换到铣刀时先抬升Z轴
                                        if (UseSaw)
                                        {
                                            ret = MoveZToSafe(ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                            UseSaw = false;
                                        }
                                        ret = DustAbsorption(CutterType.Milling, ref err);
                                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        if (spIndex == 1)
                                        {
                                            _systemParam.CutterLength += dst;
                                            _systemParam.CutDistance += dst;
                                        }
                                        else if (spIndex == 2)
                                        {
                                            _systemParam.CutterLength2 += dst;
                                            _systemParam.CutDistance2 += dst;
                                        }
                                    }
                                    else if (cutterModel == CutterType.Saw)
                                    {
                                        UseSaw = true;
                                        //从铣刀切换到锯片时先抬升Z轴
                                        if (UseCutter)
                                        {
                                            ret = MoveZToSafe(ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                            UseCutter = false;
                                        }
                                        ret = DustAbsorption(CutterType.Saw, ref err);
                                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        if (spIndex == 1)
                                        {
                                            //暂未遇到锯片需要分段的需求 未添加锯片分段逻辑及参数
                                            _systemParam.SawLength += dst;
                                        }
                                        else if (spIndex == 2)
                                        {
                                            //暂无 双主轴锯片机
                                        }
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            dl.Clear();
                            dl.Add(("cutterModel", ex.ToString()));
                            dl.Add(("CutterType", _sysLRParam.dt.Rows[PathIndex][13].ToString()));
                            DebugLog.AddLogger(dl, Level.Start);
                            err = (int)SystemErr.Err_Run_CutModel_FAIL;
                            goto ERR;
                        }
                        //切线
                        if (Ttype == 1 && is_Appoint)
                        {
                            if (!returnModel)
                            {
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutLineMove(PathIndex, Ttype, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                                ret = CutRise(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            else
                            {
                                //回刀 待定是回全部 还是部分距离

                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutLineMove(PathIndex, Ttype, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //计算坐标
                                GetLinePoint(PathIndex, ref start, ref end);
                                PointF point = GetLinePointForReturn(start, end, _systemParam.ReturnDst);
                                ret = CutLineReturn(PathIndex, point, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutRise(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }

                            if (again)
                            {
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutLineMove(PathIndex, Ttype, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutRise(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }

                        }
                        //切L型
                        if (Ttype == 31 && is_Appoint)
                        {
                            if (!returnModel)
                            {
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                _motion.SetMerge(AxisX, 1, ref err);
                                ret = CutLineMove(PathIndex, Ttype, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //PathIndex++;
                                ret = CutLineMove(PathIndex + 1, 32, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                _motion.SetMerge(AxisX, 0, ref err);
                                ret = CutRise(PathIndex + 1, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            else
                            {
                                //回刀 待定是回全部 还是部分距离
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                _motion.SetMerge(AxisX, 1, ref err);
                                ret = CutLineMove(PathIndex, Ttype, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //PathIndex++;
                                ret = CutLineMove(PathIndex + 1, 32, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //计算坐标
                                GetLinePoint(PathIndex + 1, ref start, ref end);
                                PointF point = GetLinePointForReturn(start, end, _systemParam.ReturnDst);
                                ret = CutLineReturn(PathIndex + 1, point, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                _motion.SetMerge(AxisX, 0, ref err);
                                ret = CutRise(PathIndex + 1, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            }

                            if (again)
                            {
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                _motion.SetMerge(AxisX, 1, ref err);
                                ret = CutLineMove(PathIndex, Ttype, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //PathIndex++;
                                ret = CutLineMove(PathIndex + 1, 32, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                _motion.SetMerge(AxisX, 0, ref err);
                                ret = CutRise(PathIndex + 1, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            PathIndex++;
                        }

                        //切U型
                        if (Ttype == 61 && is_Appoint)
                        {
                            if (!returnModel)
                            {
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                _motion.SetMerge(AxisX, 1, ref err);
                                ret = CutLineMove(PathIndex, Ttype, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //PathIndex++;
                                ret = CutLineMove(PathIndex + 1, 62, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //PathIndex++;
                                ret = CutLineMove(PathIndex + 2, 63, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                _motion.SetMerge(AxisX, 0, ref err);
                                ret = CutRise(PathIndex + 2, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            else
                            {
                                //回刀 待定是回全部 还是部分距离
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                _motion.SetMerge(AxisX, 1, ref err);
                                ret = CutLineMove(PathIndex, Ttype, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //PathIndex++;
                                ret = CutLineMove(PathIndex + 1, 62, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //PathIndex++;
                                ret = CutLineMove(PathIndex + 2, 63, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //计算坐标
                                GetLinePoint(PathIndex + 2, ref start, ref end);
                                PointF point = GetLinePointForReturn(start, end, _systemParam.ReturnDst);
                                ret = CutLineReturn(PathIndex + 2, point, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                _motion.SetMerge(AxisX, 0, ref err);
                                ret = CutRise(PathIndex + 2, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }

                            if (again)
                            {
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                _motion.SetMerge(AxisX, 1, ref err);
                                ret = CutLineMove(PathIndex, Ttype, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //PathIndex++;
                                ret = CutLineMove(PathIndex + 1, 62, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //PathIndex++;
                                ret = CutLineMove(PathIndex + 2, 63, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                _motion.SetMerge(AxisX, 0, ref err);
                                ret = CutRise(PathIndex + 2, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            PathIndex++;
                            PathIndex++;
                        }

                        //切点
                        if (Ttype == 2 && is_Appoint)
                        {
                            ret = CutMoveTargetPosition(PathIndex, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = CutDescends(PathIndex, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = CutRise(PathIndex, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        //切弧
                        if (Ttype == 4 && is_Appoint)
                        {
                            if (!returnModel)
                            {
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutArcMove(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutRise(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            }
                            else
                            {
                                //回刀 待定是回全部 还是部分距离

                            }

                            if (again)
                            {
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutArcMove(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutRise(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                        }
                        //切圆
                        if (Ttype == 5 && is_Appoint)
                        {

                            if (!returnModel)
                            {
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                                ret = CutCircularMove(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutRise(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            else
                            {
                                //回刀 待定是回全部 还是部分距离

                            }

                            if (again)
                            {
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutCircularMove(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutRise(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                        }
                        //切割检测
                        if (Ttype == 100 && is_Appoint)
                        {
                            ret = MoveCutPosition(PathIndex, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = MoveToCameraFocalDistance(true, false, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            ret = VisionCutCheck(PathIndex, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = MoveToCameraFocalDistance(false, false, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        if (RunExitFlag)
                        {
                            break;
                        }
                        //要判断刀具寿命，是否需要换刀
                    }
                    else
                    {
                        int Ttype = Convert.ToInt32(_sysLRParam.dt.Rows[PathIndex][11]);
                        if (Ttype == 7)
                        {
                            MI = Convert.ToInt32(_sysLRParam.dt.Rows[PathIndex][2]) - 1;
                            if (_sysLRParam.MuchMark || _sysLRParam.Workpiece > 1)
                            {
                                if (PathIndex == 0) continue;
                            }
                            //RecvEvent(_platform.PlatName.ToString(), (int)EventType.BarCode_UpType);
                            RecvEvent(_platform.PlatName.ToString() + "," + MI.ToString(), (int)EventType.BarCode_UpType);
                            if (isVision)
                            {
                                bool isLoop = true;
                                while (isLoop)
                                {
                                    if (RunStopFlag) return false;
                                    err = 0;

                                    ret = VerifyMarkFun(_axisX, _axisY, MI, ref err);
                                    if (!ret)
                                    {
                                        if (err == 0)
                                        {
                                            MessageResult result = MessageWindow.ShowDialog(Lang.T("是否重新寻找Mark点"), MessageButton.YesNo, MessageLevel.Warn);
                                            if (result.Type == ResultType.No)
                                            {
                                                isLoop = false;
                                                RunExitFlag = true;
                                                break;
                                            }
                                            else
                                            {
                                                isLoop = true;
                                                RunExitFlag = false;
                                            }
                                        }
                                        else
                                        {

                                            MessageWindow.ShowDialog(GetErrDescription(err), MessageButton.YesNo, MessageLevel.Error);

                                            isLoop = false;
                                            RunExitFlag = true;
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        isLoop = false;
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                MI = Convert.ToInt32(_sysLRParam.dt.Rows[PathIndex][2]) - 1;
                                _sysLRParam.CurMarkPoint1.X = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][3]);
                                _sysLRParam.CurMarkPoint1.Y = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][4]);
                                _sysLRParam.CurMarkPoint2.X = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][7]);
                                _sysLRParam.CurMarkPoint2.Y = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][8]);
                            }

                        }
                        RecvEvent(PathIndex.ToString() + "," + _sysLRParam.dt.Rows[PathIndex][11].ToString(), 11002);

                        RecvEvent(_platform.PlatName.ToString() + "," + PathIndex.ToString() + "," + "3", 11001);
                        //20260525

                        if (Ttype == 1)
                        {
                            if (_sysLRParam.dt.Columns.Count <= 17) bEdgeOffset = false;
                            else if (_sysLRParam.dt.Rows[PathIndex][17] == null) bEdgeOffset = false;
                            else
                                rest = bool.TryParse(_sysLRParam.dt.Rows[PathIndex][17].ToString(), out bEdgeOffset);
                            if (!rest) bEdgeOffset = false;

                            if (bEdgeOffset)
                            {
                                ret = MoveToPhotoPos(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                                //先把原来的实际记录下来
                                _xEdgeOffset = 0; _yEdgeOffset = 0;
                                // XstartOrg = float.Parse(_sysLRParam.dt.Rows[PathIndex][3].ToString());
                                //YstartOrg = float.Parse(_sysLRParam.dt.Rows[PathIndex][4].ToString());
                                //XendOrg = float.Parse(_sysLRParam.dt.Rows[PathIndex][7].ToString());
                                //YendOrg = float.Parse(_sysLRParam.dt.Rows[PathIndex][8].ToString());
                                //去拍照位
                                ret = MoveToCameraFocalDistance(true, false, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = EdgeOffsetProcess(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //float Xstart = float.Parse(_sysLRParam.dt.Rows[PathIndex][3].ToString()) + _xEdgeOffset;
                                //float Ystart = float.Parse(_sysLRParam.dt.Rows[PathIndex][4].ToString()) + _yEdgeOffset;
                                //float Xend = float.Parse(_sysLRParam.dt.Rows[PathIndex][7].ToString()) + _xEdgeOffset;
                                //float Yend = float.Parse(_sysLRParam.dt.Rows[PathIndex][8].ToString()) + _yEdgeOffset;
                                //再次限制下切割位置防止补偿异常
                                if (_xEdgeOffset > _sysLRParam.edgeOffsetMax) _xEdgeOffset = 0; if (_yEdgeOffset > _sysLRParam.edgeOffsetMax) _yEdgeOffset = 0;
                            }
                        }
                        if (Ttype != 7)
                        {
                            CutterType cutterModel = (CutterType)Convert.ToInt32(_sysLRParam.dt.Rows[PathIndex][13].ToString());
                            dst = CurPathDst(_sysLRParam.dt, PathIndex);
                            if (cutterModel == CutterType.Milling)
                            {
                                UseCutter = true;
                                //从锯片切换到铣刀时先抬升Z轴
                                if (UseSaw)
                                {
                                    ret = MoveZToSafe(ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    UseSaw = false;
                                }
                                ret = DustAbsorption(CutterType.Milling, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                if (spIndex == 1)
                                {
                                    _systemParam.CutterLength += dst;
                                    _systemParam.CutDistance += dst;
                                }
                                else if (spIndex == 2)
                                {
                                    _systemParam.CutterLength2 += dst;
                                    _systemParam.CutDistance2 += dst;
                                }
                            }
                            else if (cutterModel == CutterType.Saw)
                            {
                                UseSaw = true;
                                //从铣刀切换到锯片时先抬升Z轴
                                if (UseCutter)
                                {
                                    ret = MoveZToSafe(ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    UseCutter = false;
                                }
                                ret = DustAbsorption(CutterType.Saw, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                if (spIndex == 1)
                                {
                                    //暂未遇到锯片需要分段的需求 未添加锯片分段逻辑及参数
                                    _systemParam.SawLength += dst;
                                }
                                else if (spIndex == 2)
                                {
                                    //暂无 双主轴锯片机
                                }
                            }
                        }
                        if (Ttype == 1)
                        {
                            if (!returnModel)
                            {
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutLineMove(PathIndex, Ttype, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutRise(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            else
                            {
                                //回刀 待定是回全部 还是部分距离
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutLineMove(PathIndex, Ttype, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //计算坐标
                                GetLinePoint(PathIndex, ref start, ref end);
                                PointF point = GetLinePointForReturn(start, end, _systemParam.ReturnDst);
                                ret = CutLineReturn(PathIndex, point, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutRise(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            }

                            if (again)
                            {
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutLineMove(PathIndex, Ttype, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutRise(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }

                        }

                        //切L型
                        if (Ttype == 31)
                        {
                            if (!returnModel)
                            {
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutLineMove(PathIndex, Ttype, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //PathIndex++;
                                ret = CutLineMove(PathIndex + 1, 32, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutRise(PathIndex + 1, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            else
                            {
                                //回刀 待定是回全部 还是部分距离
                                //回刀 待定是回全部 还是部分距离
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutLineMove(PathIndex, Ttype, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //PathIndex++;
                                ret = CutLineMove(PathIndex + 1, 32, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //计算坐标
                                GetLinePoint(PathIndex + 1, ref start, ref end);
                                PointF point = GetLinePointForReturn(start, end, _systemParam.ReturnDst);
                                ret = CutLineReturn(PathIndex + 1, point, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutRise(PathIndex + 1, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }

                            if (again)
                            {
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutLineMove(PathIndex, Ttype, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //PathIndex++;
                                ret = CutLineMove(PathIndex + 1, 32, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutRise(PathIndex + 1, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            PathIndex++;
                        }

                        //切U型
                        if (Ttype == 61)
                        {
                            if (!returnModel)
                            {
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutLineMove(PathIndex, Ttype, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //PathIndex++;
                                ret = CutLineMove(PathIndex + 1, 62, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //PathIndex++;
                                ret = CutLineMove(PathIndex + 2, 63, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutRise(PathIndex + 2, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            else
                            {
                                //回刀 待定是回全部 还是部分距离
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutLineMove(PathIndex, Ttype, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //PathIndex++;
                                ret = CutLineMove(PathIndex + 1, 62, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //PathIndex++;
                                ret = CutLineMove(PathIndex + 2, 63, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //计算坐标
                                GetLinePoint(PathIndex + 2, ref start, ref end);
                                PointF point = GetLinePointForReturn(start, end, _systemParam.ReturnDst);
                                ret = CutLineReturn(PathIndex + 2, point, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                                ret = CutRise(PathIndex + 2, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            }

                            if (again)
                            {
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutLineMove(PathIndex, Ttype, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //PathIndex++;
                                ret = CutLineMove(PathIndex + 1, 62, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //PathIndex++;
                                ret = CutLineMove(PathIndex + 2, 63, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutRise(PathIndex + 2, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            PathIndex++;
                            PathIndex++;
                        }


                        //切点
                        if (Ttype == 2)
                        {
                            ret = CutMoveTargetPosition(PathIndex, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = CutDescends(PathIndex, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = CutRise(PathIndex, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        //切弧
                        if (Ttype == 4)
                        {
                            if (!returnModel)
                            {
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutArcMove(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutRise(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            }
                            else
                            {
                                //回刀 待定是回全部 还是部分距离

                            }

                            if (again)
                            {
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutArcMove(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutRise(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                        }
                        //切圆
                        if (Ttype == 5)
                        {
                            if (!returnModel)
                            {
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                                ret = CutCircularMove(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutRise(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            else
                            {
                                //回刀 待定是回全部 还是部分距离

                            }

                            if (again)
                            {
                                ret = CutMoveTargetPosition(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutDescends(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutCircularMove(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = CutRise(PathIndex, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                        }

                        //切割检测
                        if (Ttype == 100)
                        {
                            ret = MoveCutPosition(PathIndex, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = MoveToCameraFocalDistance(true, false, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            ret = VisionCutCheck(PathIndex, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = MoveToCameraFocalDistance(false, false, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }

                        if (RunExitFlag)
                        {
                            break;
                        }
                    }
                    if (_systemParam.spindlesType == SpindlesType.DoubleCutter && DualSpindleAvoidanceCoordinator.IsZoneOwner(_platform.PlatName))
                    {
                        DualSpindleAvoidanceCoordinator.ReleaseIfOutOfZone(_platform.PlatName, _motion, _systemParam);
                        if (!DualSpindleAvoidanceCoordinator.IsZoneOwner(_platform.PlatName))
                        {
                            _isAvoidanceNotice = false;
                            UpdateAvoidanceState();
                        }
                    }
                    if (err != 0)
                    {
                        RecvEvent("ErrMsg", err);
                        break;
                    }
                }
                //检测刀
                ts2 = new TimeSpan(DateTime.Now.Ticks);
                // 记录平台切割结束时间
                if (_platform.PlatName == 2)
                {
                    _systemParam.CuttingEndTime_Right = DateTime.Now;
                }
                else
                {
                    _systemParam.CuttingEndTime_Left = DateTime.Now;
                }
                TimeSpan ts = ts2.Subtract(ts1).Duration();
                TimeSpan tsEnd = ts2.Subtract(_startTime).Duration();
                _systemParam.WorkHours = StartWorkHours;
                _systemParam.WorkHours += (long)tsEnd.TotalMinutes;
                _sysLRParam.PieceTime = (long)ts.TotalSeconds;
                _sysLRParam.CumulativeProduction++;
                ProductNum++;
                _sysLRParam.AverageWorkHours = (long)(tsEnd.TotalSeconds / ProductNum);
                _sysLRParam.BatchYield++;
                _systemParam.CumulativeProduction++;
                //先上升Z轴
                ret = MoveZToSafe(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
             
                ////R轴回到待机位
                //ret = AxisRRotate(true, ref err);
                //if (!ret) goto ERR;
                //更新切割数据 判断是否需要换刀
                UpdateCutterData();
                if (_cutState != CutTaskState.CHANGSTART)
                {
                    if (!RunStopFlag)
                    {
                        //断刀检测
                        if (_systemParam.BrokenCheck)
                        {
                            _cutState = CutTaskState.CHECKING;
                            ret = CheckCutterLength(ref err);
                            if (!ret)
                            {
                                msg = GetErrDescription(err);

                                RecvEvent(_platform.PlatName.ToString(), (int)EventType.CUTLENGTH_FAIL);
                                RecvEvent(msg, (int)EventType.CUTLENGTH_FAIL);
                                //开始换刀
                                _cutState = CutTaskState.CHANGSTART;

                                RecvEvent(Lang.T("断刀检测到需要换刀"), (int)EventType.AUTO);

                                if (_systemParam.spindlesType == SpindlesType.Saw)
                                {
                                    _changeCutterType = CutterType.Saw;
                                }
                                else if (_systemParam.spindlesType == SpindlesType.Cutter || _systemParam.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    _changeCutterType = CutterType.Milling;
                                }
                            }
                            else
                            {
                                ret = MoveXToSafeby(ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                if (SysParam.ManualMode)
                                {
                                    ret = _platform.MoveToSafe(!SysParam.ManualMode, ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                }
                                ret = WaitXToSafeby(ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                        }
                        else
                        {
                            ret = MoveXToSafeby(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            if (SysParam.ManualMode)
                            {
                                ret = _platform.MoveToSafe(!SysParam.ManualMode, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            ret = WaitXToSafeby(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                    }
                    else
                    {
                        goto STOP;
                    }
                }
                return true;
            STOP:
                //先上升Z轴
                ret = MoveZToSafe(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = ChiefAxisStop(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = _platform.MoveToSafe(false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (_systemParam.ManualMode)
                {
                    _platform.CurrPlatSatus = PlatState.Idel;
                }
                _cutState = CutTaskState.IDEL;
                dl.Clear();
                dl.Add(("CutTask", "Run End"));
                DebugLog.AddLogger(dl, Level.End);
                return true;

            ERR:
                dl.Clear();
                dl.Add(("CutTask", " Run Err End"));
                DebugLog.AddLogger(dl, Level.End);
                _platform.CurrPlatSatus = PlatState.Idel;
                _cutState = CutTaskState.IDEL;
                return false;
            }
            finally
            {
                if (_systemParam != null && _systemParam.spindlesType == SpindlesType.DoubleCutter && _platform != null)
                {
                    int releaseErr = 0;
                    bool canRetreat = !RunStopFlag && !_emerg;
                    DualSpindleAvoidanceCoordinator.ReleaseAllForPlatform(
                        _platform.PlatName, _motion, _systemParam, true, canRetreat, () => RunStopFlag || _emerg, ref releaseErr);
                    _isAvoidanceNotice = false;
                    _avoidanceWait = false;
                    UpdateAvoidanceState();
                }
                //((ZMMontion)_motion).TraceFile(0, "");
                //
            }
        }


        /// <summary>
        /// 更新数据并判断是否需要换刀
        /// </summary>
        private void UpdateCutterData()
        {

            dl.Clear();
            dl.Add(("CutTask", "UpdateCutterData Start"));
            DebugLog.AddLogger(dl, Level.Start);
            //这里的逻辑不完善 要重新完善 目前寿命管理逻辑写的比较混乱 需要重新梳理完善逻辑
            if (_systemParam.spindlesType == SpindlesType.DoubleCutter)
            {
                //双主轴模式
                if (_platform.PlatName == 1)
                {
                    //判断当前切割管控模式
                    if (_systemParam.CutterLifeDst)
                    {
                        if (_systemParam.SegmentNuber > 1)
                        {
                            if (_systemParam.CutterLength > _systemParam.Lifetime * 1000)
                            {
                                _systemParam.CurSegmentNuber++;
                                _systemParam.CutterLength = 0;
                            }
                            if (_systemParam.CurSegmentNuber > _systemParam.SegmentNuber)
                            {
                                //逻辑待完善 当前为临时逻辑 未剥离铣刀、锯片一体机的逻辑
                                _cutState = CutTaskState.CHANGSTART;
                                _changeCutterType = CutterType.Milling;

                                RecvEvent(Lang.T("双主轴左平台铣刀切割距离且段数到达需要换刀(铣刀为多段)"), (int)EventType.AUTO);
                            }

                        }
                        else
                        {
                            if (_systemParam.CutterLength > _systemParam.Lifetime * 1000)
                            {
                                _cutState = CutTaskState.CHANGSTART;
                                _changeCutterType = CutterType.Milling;

                                RecvEvent(Lang.T("双主轴左平台铣刀切割距离到达需要换刀(铣刀为单段)"), (int)EventType.AUTO);
                            }
                        }
                    }
                    else if (_systemParam.CutterLifeNumber)
                    {
                        //统计切割数量
                        _systemParam.CurrCutterNumber += 1;
                        _systemParam.CutNumber += 1;
                        if (_systemParam.SegmentNuber > 1)
                        {
                            if (_systemParam.CurrCutterNumber >= _systemParam.LifetimeNumber)
                            {
                                _systemParam.CurSegmentNuber++;
                                _systemParam.CurrCutterNumber = 0;
                            }
                            if (_systemParam.CurSegmentNuber > _systemParam.SegmentNuber)
                            {
                                //逻辑待完善 当前为临时逻辑 未剥离铣刀、锯片一体机的逻辑
                                _cutState = CutTaskState.CHANGSTART;
                                _changeCutterType = CutterType.Milling;

                                RecvEvent(Lang.T("双主轴左平台铣刀切割数量且段数到达需要换刀(铣刀为多段)"), (int)EventType.AUTO);
                            }
                        }
                        else
                        {
                            if (_systemParam.CurrCutterNumber >= _systemParam.LifetimeNumber)
                            {
                                _cutState = CutTaskState.CHANGSTART;
                                _changeCutterType = CutterType.Milling;
                                RecvEvent(Lang.T("双主轴左平台铣刀切割数量到达需要换刀(铣刀为单段)"), (int)EventType.AUTO);
                            }

                        }

                    }
                }
                else if (_platform.PlatName == 2)
                {
                    if (_systemParam.CutterLifeDst)
                    {
                        if (_systemParam.SegmentNuber2 > 1)
                        {
                            if (_systemParam.CutterLength2 > _systemParam.Lifetime2 * 1000)
                            {
                                _systemParam.CurSegmentNuber2++;

                                _systemParam.CutterLength2 = 0;
                            }
                            if (_systemParam.CurSegmentNuber2 > _systemParam.SegmentNuber2)
                            {
                                _cutState = CutTaskState.CHANGSTART;
                                _changeCutterType = CutterType.Milling;
                                RecvEvent(Lang.T("双主轴右平台铣刀切割距离且段数到达需要换刀(铣刀为多段)"), (int)EventType.AUTO);
                            }
                        }
                        else
                        {
                            if (_systemParam.CutterLength2 > _systemParam.Lifetime2 * 1000)
                            {
                                _cutState = CutTaskState.CHANGSTART;
                                _changeCutterType = CutterType.Milling;

                                RecvEvent(Lang.T("双主轴右平台铣刀切割距离到达需要换刀(铣刀为单段)"), (int)EventType.AUTO);
                            }
                        }
                    }
                    else if (_systemParam.CutterLifeNumber)
                    {
                        //统计切割数量
                        _systemParam.CurrCutterNumber2 += 1;
                        _systemParam.CutNumber2 += 1;
                        if (_systemParam.SegmentNuber2 > 1)
                        {
                            if (_systemParam.CurrCutterNumber2 >= _systemParam.LifetimeNumber2)
                            {
                                _systemParam.CurSegmentNuber2++;
                                _systemParam.CurrCutterNumber2 = 0;
                            }
                            if (_systemParam.CurSegmentNuber2 > _systemParam.SegmentNuber2)
                            {
                                //逻辑待完善 当前为临时逻辑 未剥离铣刀、锯片一体机的逻辑
                                _cutState = CutTaskState.CHANGSTART;
                                _changeCutterType = CutterType.Milling;
                                RecvEvent(Lang.T("双主轴右平台铣刀切割数量且段数到达需要换刀(铣刀为多段)"), (int)EventType.AUTO);
                            }

                        }
                        else
                        {
                            if (_systemParam.CurrCutterNumber2 >= _systemParam.LifetimeNumber2)
                            {
                                _cutState = CutTaskState.CHANGSTART;
                                _changeCutterType = CutterType.Milling;
                                RecvEvent(Lang.T("双主轴右平台铣刀切割数量到达需要换刀(铣刀为单段)"), (int)EventType.AUTO);
                            }
                        }

                    }
                }
            }
            else if (_systemParam.spindlesType == SpindlesType.Cutter)
            {
                if (_systemParam.CutterLifeDst)
                {
                    if (_systemParam.SegmentNuber > 1)
                    {
                        if (_systemParam.CutterLength > _systemParam.Lifetime * 1000)
                        {
                            _systemParam.CurSegmentNuber++;
                            _systemParam.CutterLength = 0;
                        }
                        if (_systemParam.CurSegmentNuber > _systemParam.SegmentNuber)
                        {
                            _cutState = CutTaskState.CHANGSTART;
                            _changeCutterType = CutterType.Milling;

                            RecvEvent(Lang.T("单主轴左平台铣刀切割距离且段数到达需要换刀(铣刀为多段)"), (int)EventType.AUTO);
                        }
                    }
                    else
                    {
                        if (_systemParam.CutterLength > _systemParam.Lifetime * 1000)
                        {
                            _cutState = CutTaskState.CHANGSTART;
                            _changeCutterType = CutterType.Milling;
                            RecvEvent(Lang.T("单主轴左平台铣刀切割距离到达需要换刀(铣刀为单段)"), (int)EventType.AUTO);
                        }

                    }
                }
                else if (_systemParam.CutterLifeNumber)
                {
                    //统计切割数量
                    _systemParam.CurrCutterNumber += 1;
                    _systemParam.CutNumber += 1;
                    if (_systemParam.SegmentNuber > 1)
                    {
                        if (_systemParam.CurrCutterNumber >= _systemParam.LifetimeNumber)
                        {
                            _systemParam.CurSegmentNuber++;
                            _systemParam.CurrCutterNumber = 0;
                        }
                        if (_systemParam.CurSegmentNuber > _systemParam.SegmentNuber)
                        {
                            _cutState = CutTaskState.CHANGSTART;
                            _changeCutterType = CutterType.Milling;

                            RecvEvent(Lang.T("单主轴左平台铣刀切割数量且段数到达需要换刀(铣刀为多段)"), (int)EventType.AUTO);
                        }
                    }
                    else
                    {
                        if (_systemParam.CurrCutterNumber >= _systemParam.LifetimeNumber)
                        {
                            _cutState = CutTaskState.CHANGSTART;
                            _changeCutterType = CutterType.Milling;

                            RecvEvent(Lang.T("单主轴左平台铣刀切割数量到达需要换刀(铣刀为单段)"), (int)EventType.AUTO);
                        }

                    }
                }
            }
            else if (_systemParam.spindlesType == SpindlesType.Saw)
            {
                if (_systemParam.CutterLifeDst)
                {
                    if (_systemParam.SawLength > _systemParam.SawLifetime * 1000)
                    {
                        _cutState = CutTaskState.CHANGSTART;
                        _changeCutterType = CutterType.Saw;
                        RecvEvent(Lang.T("单主轴锯片切割距离到达需要换刀"), (int)EventType.AUTO);
                    }
                }
                else if (_systemParam.CutterLifeNumber)
                {
                    _systemParam.SawCutNumber += 1;
                    if (_systemParam.SawCutNumber >= _systemParam.SawLifetimeNumber)
                    {
                        _cutState = CutTaskState.CHANGSTART;
                        _changeCutterType = CutterType.Saw;

                        RecvEvent(Lang.T("单主轴锯片切割数量到达需要换刀"), (int)EventType.AUTO);
                    }
                }

            }
            else if (_systemParam.spindlesType == SpindlesType.Cutter_Saw)
            {
                bool Milling = false;
                if (_systemParam.CutterLifeDst)
                {
                    if (_systemParam.SegmentNuber > 1)
                    {
                        if (_systemParam.CutterLength > _systemParam.Lifetime * 1000)
                        {
                            _systemParam.CurSegmentNuber++;
                            _systemParam.CutterLength = 0;
                        }
                        if (_systemParam.CurSegmentNuber > _systemParam.SegmentNuber)
                        {
                            _cutState = CutTaskState.CHANGSTART;
                            _changeCutterType = CutterType.Milling;
                            Milling = true;
                            RecvEvent(Lang.T("铣刀加锯片式铣刀切割距离且铣刀段数到达需要换刀(铣刀为多段)"), (int)EventType.AUTO);
                        }
                    }
                    else
                    {
                        if (_systemParam.CutterLength > _systemParam.Lifetime * 1000)
                        {
                            _cutState = CutTaskState.CHANGSTART;
                            _changeCutterType = CutterType.Milling;
                            Milling = true;
                            RecvEvent(Lang.T("铣刀加锯片式铣刀切割距离到达需要换刀(铣刀为单段)"), (int)EventType.AUTO);
                        }

                    }

                    if (_systemParam.SawLength > _systemParam.SawLifetime * 1000)
                    {
                        _cutState = CutTaskState.CHANGSTART;
                        RecvEvent(Lang.T("铣刀加锯片式锯片切割距离到达需要换刀"), (int)EventType.AUTO);
                        if (Milling)
                        {
                            //两种类型刀具都需要更换
                            _changeCutterType = CutterType.Cutter_Saw;
                        }
                        else
                        {
                            _changeCutterType = CutterType.Saw;
                        }
                    }
                }
                else if (_systemParam.CutterLifeNumber)
                {
                    if (UseSaw)
                    {
                        _systemParam.SawCutNumber += 1;
                    }
                    //统计切割数量
                    if (UseCutter)
                    {
                        _systemParam.CurrCutterNumber += 1;
                    }
                    _systemParam.CutNumber += 1;
                    if (_systemParam.SegmentNuber > 1)
                    {
                        if (_systemParam.CurrCutterNumber >= _systemParam.LifetimeNumber)
                        {
                            _systemParam.CurSegmentNuber++;
                            _systemParam.CurrCutterNumber = 0;
                        }
                        if (_systemParam.CurSegmentNuber > _systemParam.SegmentNuber)
                        {
                            _cutState = CutTaskState.CHANGSTART;
                            _changeCutterType = CutterType.Milling;
                            Milling = true;
                            RecvEvent(Lang.T("铣刀加锯片式铣刀切割数量且铣刀段数到达需要换刀(铣刀为多段)"), (int)EventType.AUTO);
                        }
                    }
                    else
                    {
                        if (_systemParam.CurrCutterNumber >= _systemParam.LifetimeNumber)
                        {
                            _cutState = CutTaskState.CHANGSTART;
                            _changeCutterType = CutterType.Milling;
                            Milling = true;
                            RecvEvent(Lang.T("铣刀加锯片式铣刀切割数量到达需要换刀(铣刀为单段)"), (int)EventType.AUTO);
                        }

                    }
                    if (_systemParam.SawCutNumber >= _systemParam.SawLifetimeNumber)
                    {
                        _cutState = CutTaskState.CHANGSTART;
                        RecvEvent(Lang.T("铣刀加锯片式锯片切割数量到达需要换刀"), (int)EventType.AUTO);
                        if (Milling)
                        {
                            //两种类型刀具都需要更换
                            _changeCutterType = CutterType.Cutter_Saw;
                        }
                        else
                        {
                            _changeCutterType = CutterType.Saw;
                        }
                    }
                }

            }
            dl.Clear();
            dl.Add(("CutTask", "UpdateCutterData End"));
            DebugLog.AddLogger(dl, Level.End);
        }
        /// <summary>
        /// 将切割运动的 poslist 坐标追加保存到 CSV 文件
        /// </summary>
        private void SavePosListToCsv(float[]markposlist,float[] orgposlist,float[] poslist)
        {
            if (!_systemParam.bSaveOrgData) return;
            long ProductNo = 0;
            if (_platform.PlatName == 1) ProductNo = _sysLRParam.CumulativeProduction;
            else ProductNo = _sysLRParam.CumulativeProduction;

           DateTime now = DateTime.Now;
            string fileName = string.Format(
                "{0:yyyyMMdd}_Plat{1}.csv",
                now,
                _platform.PlatName);

            string csvPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "CutData",
                fileName);

            Directory.CreateDirectory(Path.GetDirectoryName(csvPath));
         
            bool writeHeader = !File.Exists(csvPath);
            using (StreamWriter writer = new StreamWriter(csvPath, true, Encoding.UTF8))
            {
                if (writeHeader)
                {
                    writer.WriteLine("ProNo,Time,BaseMark1X,BaseMark1Y,BaseMark2X,BaseMark2Y,CurrMark1X,CurrMar1Y,CurrMark2X,CurrMark2Y,X0,Y0,X1,Y1,X2,Y2,X,Y");
                }

                for (int i = 0; i + 1 < poslist.Length; i += 2)
                {
                    writer.WriteLine(string.Format(
                        CultureInfo.InvariantCulture,
                        "{0},{1:yyyy-MM-dd HH:mm:ss.fff},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17}",
                        ProductNo,
                        now,
                        markposlist[i], markposlist[i+1], markposlist[i + 2], markposlist[i + 3], markposlist[i + 4], markposlist[i + 5], markposlist[i + 6], markposlist[i + 7],
                        orgposlist[i], orgposlist[i+1], orgposlist[i+2], orgposlist[i +3],orgposlist[i + 4], orgposlist[i + 5],
                        poslist[i],
                        poslist[i + 1]));
                }
            }
        }

        /// <summary>
        /// 线回刀切割
        /// </summary>
        /// <param name="index"></param>
        /// <param name="curPointF"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        private bool CutLineReturn(int index, PointF curPointF, ref int err)
        {
            dl.Clear();
            dl.Add(("CutLineReturn", "Start"));
            dl.Add(("curPointF.X", curPointF.X.ToString()));
            dl.Add(("curPointF.Y", curPointF.Y.ToString()));
            DebugLog.AddLogger(dl, Level.Start);
            err = 0;
            bool ret = true;
            if (RunStopFlag)
            {
                return true;
            }
            int[] axislist = { _axisX, _axisY };
            float[] poslist = { curPointF.X, curPointF.Y };
           // SavePosListToCsv(poslist);
            float sp = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][9].ToString());

            RecvEvent(_platform.PlatName.ToString() + "," + PathIndex.ToString() + "," + "7", 11001);
            AxisParameter parameter = new AxisParameter();
            parameter.speed = sp;
            ret = _motion.InterpolationMove(axislist.Length, axislist, poslist, parameter, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.WaitAxis(axislist, poslist, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }


            dl.Clear();
            dl.Add(("CutLineReturn", "End"));
            dl.Add(("index", PathIndex.ToString()));
            DebugLog.AddLogger(dl, Level.End);
            return ret;
        }

        private void GetLinePoint(int index, ref PointF start, ref PointF end)
        {

            dl.Clear();
            dl.Add(("CutTask", "GetLinePoint Start"));
            DebugLog.AddLogger(dl, Level.Start);
            PointF deviationXY = _systemParam.deviationXY;
            if (_systemParam.spindlesType == SpindlesType.DoubleCutter && _platform.PlatName == 2)
            {
                deviationXY = _systemParam.deviationXY2;
            }
            PointF curPointF = new PointF();
            PointF curPointF1 = new PointF();
            //得到第一相对坐标
            PointF pointF = new PointF();
            PointF pointF1 = new PointF();
            pointF.X = Convert.ToSingle(_sysLRParam.dt.Rows[index][3].ToString());
            pointF.Y = Convert.ToSingle(_sysLRParam.dt.Rows[index][4].ToString());
            pointF1.X = Convert.ToSingle(_sysLRParam.dt.Rows[index][7].ToString());
            pointF1.Y = Convert.ToSingle(_sysLRParam.dt.Rows[index][8].ToString());
            bool isVision = false;
            if (_platform.PlatName == 1)
            {
                isVision = _systemParam.LeftVisionParaPosition;
            }
            else if (_platform.PlatName == 2)
            {
                isVision = _systemParam.RightVisionParaPosition;
            }

            //计算得到第一绝对坐标
            if (!_systemParam.AlignWithoutCorrect && isVision)
            {
                curPointF = CalibratedCoordinate(pointF, _sysLRParam.BaseMarkPoint1[MI], _sysLRParam.BaseMarkPoint2[MI], _sysLRParam.CurMarkPoint1, _sysLRParam.CurMarkPoint2);

                curPointF.X = curPointF.X + deviationXY.X;
                curPointF.Y = curPointF.Y + deviationXY.Y;


                curPointF1 = CalibratedCoordinate(pointF1, _sysLRParam.BaseMarkPoint1[MI], _sysLRParam.BaseMarkPoint2[MI], _sysLRParam.CurMarkPoint1, _sysLRParam.CurMarkPoint2);
                curPointF1.X = curPointF1.X + deviationXY.X;
                curPointF1.Y = curPointF1.Y + deviationXY.Y;
            }
            else
            {
                curPointF.X = _sysLRParam.BaseMarkPoint1[MI].X + pointF.X;
                curPointF.Y = _sysLRParam.BaseMarkPoint1[MI].Y + pointF.Y;
                curPointF.X = curPointF.X + deviationXY.X;
                curPointF.Y = curPointF.Y + deviationXY.Y;

                curPointF1.X = _sysLRParam.BaseMarkPoint1[MI].X + pointF1.X;
                curPointF1.Y = _sysLRParam.BaseMarkPoint1[MI].Y + pointF1.Y;
                curPointF1.X = curPointF1.X + deviationXY.X;
                curPointF1.Y = curPointF1.Y + deviationXY.Y;
            }
            start = curPointF;
            end = curPointF1;

            dl.Clear();
            dl.Add(("CutTask", "GetLinePoint End"));
            DebugLog.AddLogger(dl, Level.End);
            return;
        }


        /// <summary>
        ///计算线的回刀坐标
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private PointF GetLinePointForReturn(PointF start, PointF end, float value)
        {
            dl.Clear();
            dl.Add(("CutTask", "GetLinePointForReturn Start"));
            DebugLog.AddLogger(dl, Level.Start);
            PointF curPointF = new PointF();

            float x2 = end.X, x1 = start.X, y2 = end.Y, y1 = start.Y;
            double length = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
            if (length <= value)
            {
                return start;
            }
            double dx = (x2 - x1) / length; double dy = (y2 - y1) / length;

            double targetX = x2 - dx * value;
            double targetY = y2 - dy * value;
            curPointF.X = (float)targetX;
            curPointF.Y = (float)targetY;
            dl.Clear();
            dl.Add(("CutTask", "GetLinePointForReturn End"));
            DebugLog.AddLogger(dl, Level.End);
            return curPointF;
        }


        /// <summary>
        /// 切换R轴夹紧气缸状态
        /// </summary>
        /// <param name="value">true-松开 false-夹紧 </param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool SwitchRCylinder(bool value, ref int err)
        {

            dl.Clear();
            dl.Add(("CutTask", "SwitchRCylinder Start"));
            DebugLog.AddLogger(dl, Level.Start);
            bool ret = true;
            err = 0;
            if (_systemParam.spindlesType == SpindlesType.Saw)
            {
                if (value)
                {
                    if (_systemIO.Output.RCylinderRelease.enable)
                    {
                        //松开R轴气缸
                        ret = _motion.SetOutput(_systemIO.Output.RCylinderRelease.index, 1, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    if (_systemIO.Output.RCylinderClamping.enable)
                    {
                        ret = _motion.SetOutput(_systemIO.Output.RCylinderClamping.index, 0, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                }
                else
                {
                    if (_systemIO.Output.RCylinderRelease.enable)
                    {
                        //夹紧R轴气缸
                        ret = _motion.SetOutput(_systemIO.Output.RCylinderRelease.index, 0, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    if (_systemIO.Output.RCylinderClamping.enable)
                    {
                        ret = _motion.SetOutput(_systemIO.Output.RCylinderClamping.index, 1, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                }
            }

            dl.Clear();
            dl.Add(("CutTask", "SwitchRCylinder End"));
            DebugLog.AddLogger(dl, Level.End);
            return ret;
        }

        /// <summary>
        /// 使切割相关轴
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        private bool EnablePalletizeAxis(ref int err)
        {
            dl.Clear();
            dl.Add(("CutTask", "EnablePalletizeAxis Start"));
            DebugLog.AddLogger(dl, Level.Start);
            bool ret = true;
            if (_systemParam.spindlesType == SpindlesType.Cutter)
            {
                if (_systemIO.Output.EnableX.enable)
                {
                    ret = _motion.SetOutput(_systemIO.Output.EnableX.index, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (_systemIO.Output.EnableZ.enable)
                {
                    ret = _motion.SetOutput(_systemIO.Output.EnableZ.index, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                spIndex = 1;
                _axisX = _systemParam.iAxisX;
                _axisZ = _systemParam.iAxisZ;
                _axisY = _platform.DevParameter.AxisIndex;

            }
            else if (_systemParam.spindlesType == SpindlesType.Saw)
            {
                if (_systemIO.Output.EnableX.enable)
                {
                    ret = _motion.SetOutput(_systemIO.Output.EnableX.index, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (_systemIO.Output.EnableZ.enable)
                {
                    ret = _motion.SetOutput(_systemIO.Output.EnableZ.index, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (_systemIO.Output.EnableR.enable)
                {
                    ret = _motion.SetOutput(_systemIO.Output.EnableR.index, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    //松开R轴气缸
                    if (_systemIO.Output.RCylinderRelease.enable)
                    {
                        ret = _motion.SetOutput(_systemIO.Output.RCylinderRelease.index, 1, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    if (_systemIO.Output.RCylinderClamping.enable)
                    {
                        ret = _motion.SetOutput(_systemIO.Output.RCylinderClamping.index, 0, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                }
                spIndex = 1;
                _axisX = _systemParam.iAxisX;
                _axisZ = _systemParam.iAxisZ;
                _axisY = _platform.DevParameter.AxisIndex;
                _axisR = _systemParam.iAxisR;
            }
            else if (_systemParam.spindlesType == SpindlesType.Cutter_Saw)
            {
                if (_systemIO.Output.EnableX.enable)
                {
                    ret = _motion.SetOutput(_systemIO.Output.EnableX.index, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (_systemIO.Output.EnableZ.enable)
                {
                    ret = _motion.SetOutput(_systemIO.Output.EnableZ.index, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (_systemIO.Output.EnableR.enable)
                {
                    ret = _motion.SetOutput(_systemIO.Output.EnableR.index, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (_systemIO.Output.EnableZ2.enable)
                {
                    ret = _motion.SetOutput(_systemIO.Output.EnableZ2.index, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                //锯片切割主轴使能
                if (_systemIO.Output.EnableSawSpindle.enable)
                {
                    ret = _motion.SetOutput(_systemIO.Output.EnableSawSpindle.index, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }

                spIndex = 1;
                _axisX = _systemParam.iAxisX;
                _axisZ = _systemParam.iAxisZ;
                _axisY = _platform.DevParameter.AxisIndex;
                _axisR = _systemParam.iAxisR;
                _axisZ2 = _systemParam.iAxisZ2;
            }
            else if (_systemParam.spindlesType == SpindlesType.DoubleCutter)
            {
                if (_platform.PlatName == 1)
                {
                    if (_systemIO.Output.EnableX.enable)
                    {
                        ret = _motion.SetOutput(_systemIO.Output.EnableX.index, 1, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    if (_systemIO.Output.EnableZ.enable)
                    {
                        ret = _motion.SetOutput(_systemIO.Output.EnableZ.index, 1, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    _axisX = _systemParam.iAxisX;
                    _axisZ = _systemParam.iAxisZ;
                    _axisY = _platform.DevParameter.AxisIndex;
                    spIndex = 1;
                }
                else if (_platform.PlatName == 2)
                {
                    if (_systemIO.Output.EnableX2.enable)
                    {
                        ret = _motion.SetOutput(_systemIO.Output.EnableX2.index, 1, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    if (_systemIO.Output.EnableZ2.enable)
                    {
                        ret = _motion.SetOutput(_systemIO.Output.EnableZ2.index, 1, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    _axisX = _systemParam.iAxisX2;
                    _axisZ = _systemParam.iAxisZ2;
                    _axisY = _platform.DevParameter.AxisIndex;
                    spIndex = 2;
                }
            }

            //待添加 锯片式 类型

            dl.Clear();
            dl.Add(("CutTask", "EnablePalletizeAxis End"));
            DebugLog.AddLogger(dl, Level.End);
            return ret;
        }


        /// <summary>
        /// 判断切圆方向
        /// </summary>
        /// <param name="px1"></param>
        /// <param name="px2"></param>
        /// <param name="px3"></param>
        /// <returns></returns>
        private int DirectionCircle(PointF px1, PointF px2, PointF px3)
        {
            dl.Clear();
            dl.Add(("CutTask", "DirectionCircle Start"));
            DebugLog.AddLogger(dl, Level.Start);
            PointF pointF1 = new PointF();
            PointF pointF2 = new PointF();
            PointF pointF3 = new PointF();
            try
            {
                //判断三点是顺时针还是逆时针方向
                //设 p1 = (x1, y1)， p2 = (x2, y2)， p3 = (x3, y3)
                //求向量
                //p12 = (x2 - x1, y2 - y1)
                //p23 = (x3 - x2, y3 - y2)
                //则当 p12 与 p23 的叉乘（向量积）
                //p12 x p23 = (x2 - x1) * (y3 - y1) - (y2 - y1) * (x3 - x1)
                //为正时，p1 - p2 - p3 路径的走向为逆时针，
                //为负时，p1 - p2 - p3 走向为顺时针，
                //为零时，p1 - p2 - p3 所走的方向不变，亦即三点在一直线上。
                pointF1 = px1;
                pointF2 = px2;
                pointF3 = px3;
                float s = ((pointF2.X - pointF1.X) * (pointF3.Y - pointF1.Y)) - ((pointF3.X - pointF1.X) * (pointF2.Y - pointF1.Y));
                if (s >= 0)
                {
                    return 0;
                }
                else
                {
                    return 1;
                }
            }
            catch { }

            dl.Clear();
            dl.Add(("CutTask", "DirectionCircle End"));
            DebugLog.AddLogger(dl, Level.End);
            return 0;
        }

        /// <summary>
        /// 切割检测
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        private bool VisionCutCheck(int index, ref int err)
        {
            dl.Clear();
            dl.Add(("VisionCutCheck", "Start"));
            dl.Add(("index", PathIndex.ToString()));
            DebugLog.AddLogger(dl, Level.Start);

            //bool ret = true;
            err = 0;
            if (RunStopFlag)
            {
                return true;
            }
            string id = string.Empty;

            RecvEvent(_platform.PlatName.ToString() + "," + PathIndex.ToString() + "," + _sysLRParam.dt.Rows[PathIndex][14].ToString(), (int)EventType.VisionCut);


            dl.Clear();
            dl.Add(("VisionCutCheck", "End"));
            dl.Add(("index", PathIndex.ToString()));
            DebugLog.AddLogger(dl, Level.End);
            return true;

        }

        //20250525
        /// <summary>
        /// 寻边补偿
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool EdgeOffsetProcess(int index, ref int err)
        {
            dl.Clear();
            dl.Add(("Search Edge For Offset ", "Start"));
            dl.Add(("index", PathIndex.ToString()));
            DebugLog.AddLogger(dl, Level.Start);


            err = 0;
            if (RunStopFlag)
            {
                return true;
            }
            string id = string.Empty;

            RecvEvent(_platform.PlatName.ToString() + "," + PathIndex.ToString(), (int)EventType.EdgeOffset);


            dl.Clear();
            dl.Add(("Search Edge For Offset", "End"));
            dl.Add(("index", PathIndex.ToString()));
            DebugLog.AddLogger(dl, Level.End);
            return true;

        }
        /// <summary>
        /// 切圆
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        private bool CutCircularMove(int index, ref int err)
        {
            dl.Clear();
            dl.Add(("CutCircularMove", "Start"));
            dl.Add(("index", PathIndex.ToString()));
            DebugLog.AddLogger(dl, Level.Start);
            PointF deviationXY = _systemParam.deviationXY;
            if (_systemParam.spindlesType == SpindlesType.DoubleCutter && _platform.PlatName == 2)
            {
                deviationXY = _systemParam.deviationXY2;
            }
            bool ret = true;
            err = 0;
            if (RunStopFlag)
            {
                return true;
            }
            PointF curPointF0 = new PointF();
            PointF curPointF1 = new PointF();
            PointF curPointF = new PointF();
            PointF startPointF = new PointF();
            int[] axislist = { _axisX, _axisY };
            float X, Y, R;
            PointF pointF0 = new PointF();
            pointF0.X = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][5].ToString());
            pointF0.Y = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][6].ToString());
            PointF pointF1 = new PointF();
            pointF1.X = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][7].ToString());
            pointF1.Y = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][8].ToString());
            PointF pointF = new PointF();
            pointF.X = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][3].ToString());
            pointF.Y = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][4].ToString());

            startPointF.X = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][3].ToString());
            startPointF.Y = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][4].ToString());
            CutTool.CalculateCicular(pointF, pointF0, pointF1, out X, out Y, out R);
            pointF0.X = X;
            pointF0.Y = Y;

            bool isVision = false;
            if (_platform.PlatName == 1)
            {
                isVision = _systemParam.LeftVisionParaPosition;
            }
            else if (_platform.PlatName == 2)
            {
                isVision = _systemParam.RightVisionParaPosition;
            }
            float[] orgposlist;
            if (!_systemParam.AlignWithoutCorrect && isVision)
            {
                curPointF0 = CutTool.CalibratedCoordinate(pointF0, _sysLRParam.BaseMarkPoint1[MI], _sysLRParam.BaseMarkPoint2[MI], _sysLRParam.CurMarkPoint1, _sysLRParam.CurMarkPoint2);
                curPointF1 = CutTool.CalibratedCoordinate(pointF1, _sysLRParam.BaseMarkPoint1[MI], _sysLRParam.BaseMarkPoint2[MI], _sysLRParam.CurMarkPoint1, _sysLRParam.CurMarkPoint2);
                curPointF = CutTool.CalibratedCoordinate(pointF, _sysLRParam.BaseMarkPoint1[MI], _sysLRParam.BaseMarkPoint2[MI], _sysLRParam.CurMarkPoint1, _sysLRParam.CurMarkPoint2);
                orgposlist = new float[] { curPointF0.X, curPointF0.Y, curPointF1.X, curPointF1.Y, curPointF.X, curPointF.Y };
                curPointF.X = curPointF.X + deviationXY.X;
                curPointF.Y = curPointF.Y + deviationXY.Y;
                curPointF0.X = curPointF0.X + deviationXY.X;
                curPointF0.Y = curPointF0.Y + deviationXY.Y;
            }
            else
            {
                curPointF0.X = pointF0.X + _sysLRParam.BaseMarkPoint1[MI].X;
                curPointF0.Y = pointF0.Y + _sysLRParam.BaseMarkPoint1[MI].Y;
                curPointF1.X = pointF1.X + _sysLRParam.BaseMarkPoint1[MI].X;
                curPointF1.Y = pointF1.Y + _sysLRParam.BaseMarkPoint1[MI].Y;
                curPointF.X = pointF.X + +_sysLRParam.BaseMarkPoint1[MI].X;
                curPointF.Y = pointF.Y + +_sysLRParam.BaseMarkPoint1[MI].Y;
                orgposlist = new float[] { curPointF0.X, curPointF0.Y, curPointF1.X, curPointF1.Y, curPointF.X, curPointF.Y };
                curPointF.X = curPointF.X + deviationXY.X;
                curPointF.Y = curPointF.Y + deviationXY.Y;
                curPointF0.X = curPointF0.X + deviationXY.X;
                curPointF0.Y = curPointF0.Y + deviationXY.Y;

            }
            float[] poslist = { curPointF.X, curPointF.Y };
        
            float[] markposlist = { _sysLRParam.BaseMarkPoint1[MI].X, _sysLRParam.BaseMarkPoint1[MI].Y, _sysLRParam.BaseMarkPoint2[MI].X, _sysLRParam.BaseMarkPoint2[MI].Y, _sysLRParam.CurMarkPoint1.X, _sysLRParam.CurMarkPoint1.Y, _sysLRParam.CurMarkPoint2.X, _sysLRParam.CurMarkPoint2.Y };
            SavePosListToCsv(markposlist,orgposlist, poslist);
            float[] midlist = { curPointF0.X, curPointF0.Y };
            float[] poslist1 = { 0, 0 };
            float[] midlist1 = { curPointF0.X - curPointF.X, curPointF0.Y - curPointF.Y };
            pointF0.X = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][5].ToString());
            pointF0.Y = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][6].ToString());
            int dir = CutTool.DirectionCircle(pointF, pointF0, pointF1);

            RecvEvent(_platform.PlatName.ToString() + "," + PathIndex.ToString() + "," + "7", 1101);
            AxisParameter parameter = new AxisParameter();
            parameter.speed = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][9].ToString());
            //绝对值切圆
            //ret = _motion.MoveMEclipse(axislist.Length, axislist, poslist[0], poslist[1], midlist[0], midlist[1], dir, R, R, parameter, true, ref err);
            //if (!ret) return false;
            //ret = _motion.WaitAxis(axislist, poslist, 0.1f, ref err);
            //if (!ret) return false;
            //测试运动库
            ret = _motion.MoveMEclipse(axislist.Length, axislist, 0, 0, midlist1[0], midlist1[1], dir, R, R, parameter, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            ret = _motion.WaitAxis(axislist, poslist, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            dl.Clear();
            dl.Add(("CutCircularMove", "End"));
            dl.Add(("index", PathIndex.ToString()));
            DebugLog.AddLogger(dl, Level.End);
            return true;

        }

        /// <summary>
        /// 切弧
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        private bool CutArcMove(int index, ref int err)
        {
            dl.Clear();
            dl.Add(("CutArcMove", "Start"));
            dl.Add(("index", PathIndex.ToString()));
            DebugLog.AddLogger(dl, Level.Start);
            PointF deviationXY = _systemParam.deviationXY;
            if (_systemParam.spindlesType == SpindlesType.DoubleCutter && _platform.PlatName == 2)
            {
                deviationXY = _systemParam.deviationXY2;
            }
            bool ret = true;
            err = 0;
            if (RunStopFlag)
            {
                return true;
            }
            PointF curPointF0 = new PointF();
            PointF curPointF = new PointF();

            int[] axislist = { _axisX, _axisY };
            PointF pointF0 = new PointF();
            pointF0.X = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][5].ToString());
            pointF0.Y = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][6].ToString());

            PointF pointF = new PointF();
            pointF.X = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][7].ToString());
            pointF.Y = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][8].ToString());

            bool isVision = false;
            if (_platform.PlatName == 1)
            {
                isVision = _systemParam.LeftVisionParaPosition;
            }
            else if (_platform.PlatName == 2)
            {
                isVision = _systemParam.RightVisionParaPosition;
            }
            float[] orgposlist;
            if (!_systemParam.AlignWithoutCorrect && isVision)
            {
                curPointF0 = CalibratedCoordinate(pointF0, _sysLRParam.BaseMarkPoint1[MI], _sysLRParam.BaseMarkPoint2[MI], _sysLRParam.CurMarkPoint1, _sysLRParam.CurMarkPoint2);
                curPointF = CalibratedCoordinate(pointF, _sysLRParam.BaseMarkPoint1[MI], _sysLRParam.BaseMarkPoint2[MI], _sysLRParam.CurMarkPoint1, _sysLRParam.CurMarkPoint2);
              orgposlist =new float[] { curPointF0.X, curPointF0.Y, curPointF.X, curPointF.Y, 0, 0 };
                curPointF.X = curPointF.X + deviationXY.X;
                curPointF.Y = curPointF.Y + deviationXY.Y;
                curPointF0.X = curPointF0.X + deviationXY.X;
                curPointF0.Y = curPointF0.Y + deviationXY.Y;
            }
            else
            {
                curPointF0.X = pointF0.X + _sysLRParam.BaseMarkPoint1[MI].X;
                curPointF0.Y = pointF0.Y + _sysLRParam.BaseMarkPoint1[MI].Y;
                curPointF.X = pointF.X + +_sysLRParam.BaseMarkPoint1[MI].X;
                curPointF.Y = pointF.Y + +_sysLRParam.BaseMarkPoint1[MI].Y;
                orgposlist = new float[] { curPointF0.X, curPointF0.Y, curPointF.X, curPointF.Y, 0, 0 };
                curPointF.X = curPointF.X + deviationXY.X;
                curPointF.Y = curPointF.Y + deviationXY.Y;
                curPointF0.X = curPointF0.X + deviationXY.X;
                curPointF0.Y = curPointF0.Y + deviationXY.Y;
            }
        
            float[] poslist = { curPointF0.X, curPointF0.Y, curPointF.X, curPointF.Y };
            float[] markposlist = { _sysLRParam.BaseMarkPoint1[MI].X, _sysLRParam.BaseMarkPoint1[MI].Y, _sysLRParam.BaseMarkPoint2[MI].X, _sysLRParam.BaseMarkPoint2[MI].Y, _sysLRParam.CurMarkPoint1.X, _sysLRParam.CurMarkPoint1.Y, _sysLRParam.CurMarkPoint2.X, _sysLRParam.CurMarkPoint2.Y };
            SavePosListToCsv(markposlist,orgposlist, poslist);

            float[] midlist = { curPointF.X, curPointF.Y };

            RecvEvent(_platform.PlatName.ToString() + "," + PathIndex.ToString() + "," + "7", 11001);
            AxisParameter parameter = new AxisParameter();
            parameter.speed = Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][9].ToString());
            ret = _motion.MoveCirc(axislist.Length, axislist, poslist, parameter, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.WaitAxis(axislist, midlist, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            dl.Clear();
            dl.Add(("CutArcMove", "End"));
            dl.Add(("index", PathIndex.ToString()));
            DebugLog.AddLogger(dl, Level.End);
            return true;
        }


        /// <summary>
        /// 切线
        /// </summary>
        /// <param name="typeid"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        private bool CutLineMove(int index, int typeid, ref int err)
        {
            dl.Clear();
            dl.Add(("CutLineMove", "Start"));
            dl.Add(("index", index.ToString()));
            dl.Add(("typeid", typeid.ToString()));
            DebugLog.AddLogger(dl, Level.Start);
            bool ret = true;
            PointF deviationXY = _systemParam.deviationXY;
            if (_systemParam.spindlesType == SpindlesType.DoubleCutter && _platform.PlatName == 2)
            {
                deviationXY = _systemParam.deviationXY2;
            }
            int angle = 0;
            float angleR = 0;
            PointF anglePointF = new PointF(0, 0);
            err = 0;
            if (RunStopFlag)
            {
                return true;
            }
            //先获取刀具模式
            CutterType cutterModel = (CutterType)Convert.ToInt32(_sysLRParam.dt.Rows[index][13].ToString());
            if (cutterModel == CutterType.Saw)
            {
                bool value = true;
                angle = Convert.ToInt32(_sysLRParam.dt.Rows[index][12].ToString());
                if (angle == 0)
                {
                    value = false;
                    deviationXY = _systemParam.deviationXYR;
                }
                else
                {
                    deviationXY = _systemParam.deviationXYN;
                }

                //计算切割角度  CCD 视野差 加切割角度差 
                PointF start = new PointF();
                start.X = Convert.ToSingle(_sysLRParam.dt.Rows[index][3].ToString()) + _xEdgeOffset;
                start.Y = Convert.ToSingle(_sysLRParam.dt.Rows[index][4].ToString()) + _yEdgeOffset;
                PointF end = new PointF();
                end.X = Convert.ToSingle(_sysLRParam.dt.Rows[index][7].ToString()) + _xEdgeOffset;
                end.Y = Convert.ToSingle(_sysLRParam.dt.Rows[index][8].ToString()) + _xEdgeOffset;

                CalculateCuttingPos(start, end, value, ref angleR, ref anglePointF);
            }

            PointF curPointF = new PointF();
            if (typeid == 1 || typeid == 31 || typeid == 32 || typeid == 61 || typeid == 62 || typeid == 63)
            {
                int[] axislist = { _axisX, _axisY };
                PointF pointF = new PointF();

                pointF.X = Convert.ToSingle(_sysLRParam.dt.Rows[index][7].ToString()) + _xEdgeOffset;
                pointF.Y = Convert.ToSingle(_sysLRParam.dt.Rows[index][8].ToString()) + _xEdgeOffset;


                bool isVision = false;
                if (_platform.PlatName == 1)
                {
                    isVision = _systemParam.LeftVisionParaPosition;
                }
                else if (_platform.PlatName == 2)
                {
                    isVision = _systemParam.RightVisionParaPosition;
                }
                float[] orgposlist ;
                if (!_systemParam.AlignWithoutCorrect && isVision)
                {
                    curPointF = CalibratedCoordinate(pointF, _sysLRParam.BaseMarkPoint1[MI], _sysLRParam.BaseMarkPoint2[MI], _sysLRParam.CurMarkPoint1, _sysLRParam.CurMarkPoint2);
                    orgposlist = new float[] { 0, 0, curPointF.X, curPointF.Y, 0, 0 };
                    curPointF.X = curPointF.X + deviationXY.X;
                    curPointF.Y = curPointF.Y + deviationXY.Y;
                }
                else
                {
                    curPointF.X = _sysLRParam.BaseMarkPoint1[MI].X + pointF.X;
                    curPointF.Y = _sysLRParam.BaseMarkPoint1[MI].Y + pointF.Y;
                    orgposlist = new float[] { 0, 0, curPointF.X, curPointF.Y, 0, 0 };
                    curPointF.X = curPointF.X + deviationXY.X;
                    curPointF.Y = curPointF.Y + deviationXY.Y;
                }
              
                float[] poslist = { curPointF.X + anglePointF.X, curPointF.Y + anglePointF.Y };
                float[] markposlist = { _sysLRParam.BaseMarkPoint1[MI].X, _sysLRParam.BaseMarkPoint1[MI].Y, _sysLRParam.BaseMarkPoint2[MI].X, _sysLRParam.BaseMarkPoint2[MI].Y, _sysLRParam.CurMarkPoint1.X, _sysLRParam.CurMarkPoint1.Y, _sysLRParam.CurMarkPoint2.X, _sysLRParam.CurMarkPoint2.Y };
                SavePosListToCsv(markposlist,orgposlist, poslist);
                float sp = Convert.ToSingle(_sysLRParam.dt.Rows[index][9].ToString());

                RecvEvent(_platform.PlatName.ToString() + "," + index.ToString() + "," + "7", 11001);
                AxisParameter parameter = new AxisParameter();
                parameter.speed = sp;
                parameter.lsSpeed = sp;
                //parameter.acc = sp * 10;
                //parameter.dec = sp * 10;
                ret = _motion.InterpolationMove(axislist.Length, axislist, poslist, parameter, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = _motion.WaitAxis(axislist, poslist, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                if (spIndex == 1)
                {
                    if (_systemParam.BacklashX1)
                    {
                        _motion.Backlash(AxisX, false, _systemParam.BacklashX1Unit, 0, 0, ref err);
                    }
                    if (_platform.PlatName == 1 && _systemParam.BacklashY1)
                    {
                        _motion.Backlash(AxisY, false, _systemParam.BacklashY1Unit, 0, 0, ref err);
                    }
                    if (_platform.PlatName == 2 && _systemParam.BacklashY2)
                    {
                        _motion.Backlash(AxisY, false, _systemParam.BacklashY2Unit, 0, 0, ref err);
                    }
                }
                else if (spIndex == 2)
                {
                    if (_systemParam.BacklashX2)
                    {
                        _motion.Backlash(AxisX, false, _systemParam.BacklashX2Unit, 0, 0, ref err);
                    }

                    if (_systemParam.BacklashY2)
                    {
                        _motion.Backlash(AxisY, false, _systemParam.BacklashY2Unit, 0, 0, ref err);
                    }
                }
                //非标代码逻辑 目前仅限ZM300SV使用 看后续铣刀锯片一体机是否需要当前逻辑
                if (typeid == 1 && _systemParam.Devices == DevicesType.ZM300SV && _systemParam.CuttingExtension)
                {
                    //判定切割方向 
                    int dir = 1;
                    if (angle == 0)
                    {
                        float start = Convert.ToSingle(_sysLRParam.dt.Rows[index][4].ToString());
                        float end = Convert.ToSingle(_sysLRParam.dt.Rows[index][8].ToString());
                        if (end < start)
                        {
                            dir = -1;
                        }
                        ret = _motion.Move(_axisY, parameter, curPointF.Y + anglePointF.Y + dir * _systemParam.ExtensionLength, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        ret = _motion.WaitAxis(_axisY, curPointF.Y + anglePointF.Y + dir * _systemParam.ExtensionLength, 0.1f, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    else
                    {
                        float start = Convert.ToSingle(_sysLRParam.dt.Rows[index][3].ToString());
                        float end = Convert.ToSingle(_sysLRParam.dt.Rows[index][7].ToString());
                        if (end < start)
                        {
                            dir = -1;
                        }
                        ret = _motion.Move(_axisX, parameter, curPointF.X + anglePointF.X + dir * _systemParam.ExtensionLength, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        ret = _motion.WaitAxis(_axisX, curPointF.X + anglePointF.X + dir * _systemParam.ExtensionLength, 0.1f, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                }
            }
            dl.Clear();
            dl.Add(("CutLineMove", "End"));
            DebugLog.AddLogger(dl, Level.End);
            return true;
        }


        /// <summary>
        /// 提刀
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        private bool CutRise(int index, ref int err)
        {

            dl.Clear();
            dl.Add(("CutRise", "Start"));
            dl.Add(("index", PathIndex.ToString()));
            DebugLog.AddLogger(dl, Level.Start);
            bool ret = true;
            bool bcc = false;
            float dst = 0;
            err = 0;
            int nAxis = _axisZ;
            if (RunStopFlag)
            {
                return true;
            }
            float workHeight = _sysLRParam.WorkingHeight;
            //先获取刀具模式
            CutterType cutterModel = (CutterType)Convert.ToInt32(_sysLRParam.dt.Rows[index][13].ToString());
            //锯片模式
            if (cutterModel == CutterType.Saw)
            {
                workHeight = _sysLRParam.WorkingHeight2;
                if (_systemParam.spindlesType == SpindlesType.Cutter_Saw)
                {
                    nAxis = _axisZ2;
                }
            }

            if (_sysLRParam.dt.Rows[PathIndex][2].ToString() != "02" &&//判断系统有没有设定“不”需要缓提刀
               _sysLRParam.dt.Rows[PathIndex][2].ToString() != "03")
                bcc = false;
            else
                bcc = true;

            if (!bcc)//“不”需要缓提刀
            {
                int csn = 1;
                if (_systemParam.CurSegmentNuber <= _systemParam.SegmentNuber)
                {
                    csn = _systemParam.CurSegmentNuber;
                }
                else
                {
                    csn = _systemParam.SegmentNuber;
                }

                //MainWindow.leftParameter.WorkingHeight的值为负数，所以下面代码中减法，实为加法  （DeepenDistance 加深间距）(PcbThickness PCB板厚度)（csn 当前使用刀的的段数） MainWindow.leftParameter.dt.Rows[PathIndex][10].ToString()提刀高度补尝
                // dst = workHeight - _systemParam.DeepenDistance - _sysLRParam.PcbThickness * csn - Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][10].ToString());
                dst = workHeight - Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][10].ToString());
                if (nAxis == _axisZ && dst <= _systemParam.RsLimit_Z)
                {
                    err = (int)SystemErr.Err_Cutte_CutRise_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                else if (nAxis == _axisZ2 && dst <= _systemParam.RsLimit_Z2)
                {
                    err = (int)SystemErr.Err_Cutte_CutRise_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                ret = _motion.Move(nAxis, dst, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = _motion.WaitAxis(nAxis, dst, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            else//需要缓提刀，以缓提刀的速度提高到WorkingHeight
            {
                float sp = 0;
                if (_platform.PlatName == 1)
                {
                    dst = workHeight;
                    sp = _systemParam.LeftBackCutSpeed;
                }
                else
                {
                    dst = workHeight;
                    sp = _systemParam.RightBackCutSpeed;
                }

                AxisParameter parameter = new AxisParameter();
                parameter.speed = sp;
                ret = _motion.Move(nAxis, parameter, dst, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = _motion.WaitAxis(nAxis, dst, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                int csn = 1;
                if (_systemParam.CurSegmentNuber <= _systemParam.SegmentNuber)
                {
                    csn = _systemParam.CurSegmentNuber;
                }
                else
                {
                    csn = _systemParam.SegmentNuber;
                }
                dst = workHeight - Convert.ToSingle(_sysLRParam.dt.Rows[PathIndex][10].ToString());

                //检查 dst 是否超过Z轴 负限位 超过 添加弹窗提示 检查作业高度
                if (nAxis == _axisZ && dst <= _systemParam.RsLimit_Z)
                {
                    err = (int)SystemErr.Err_Cutte_CutRise_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                else if (nAxis == _axisZ2 && dst <= _systemParam.RsLimit_Z2)
                {
                    err = (int)SystemErr.Err_Cutte_CutRise_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                ret = _motion.Move(nAxis, parameter, dst, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = _motion.WaitAxis(nAxis, dst, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }

            dl.Clear();
            dl.Add(("CutRise", "End"));
            dl.Add(("index", PathIndex.ToString()));
            DebugLog.AddLogger(dl, Level.End);
            return true;
        }

        /// <summary>
        /// 下刀
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        private bool CutDescends(int index, ref int err)
        {

            dl.Clear();
            dl.Add(("CutDescends", "Start"));
            dl.Add(("index", index.ToString()));
            DebugLog.AddLogger(dl, Level.Start);
            bool ret = true;
            err = 0;
            if (RunStopFlag)
            {
                return true;
            }
            int nAxis = _axisZ;
            float dst = 0;
            float workHeight = _sysLRParam.WorkingHeight;
            //先获取刀具模式
            CutterType cutterModel = (CutterType)Convert.ToInt32(_sysLRParam.dt.Rows[index][13].ToString());
            if (cutterModel == CutterType.Saw)
            {
                if (_systemParam.spindlesType == SpindlesType.Cutter_Saw)
                {
                    nAxis = _axisZ2;
                }
            }


            ret = _motion.GetPosition(nAxis, ref dst, ref err);//得切刀当前位置
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            //获取下刀模式
            bool pcc = false;
            if (_sysLRParam.dt.Rows[index][2].ToString() != "01" && _sysLRParam.dt.Rows[index][2].ToString() != "03")
                pcc = false;
            else
                pcc = true;

            //获取慢下刀速度
            AxisParameter parameter = new AxisParameter();
            if (_platform.PlatName == 1)
            {
                parameter.speed = _systemParam.LeftPlungeCutSpeed;
            }
            else
            {
                parameter.speed = _systemParam.RightPlungeCutSpeed;
            }

            if (spIndex == 1)
            {
                if (_systemParam.BacklashX1)
                {
                    _motion.Backlash(AxisX, true, _systemParam.BacklashX1Unit, _systemParam.Speed_X, _systemParam.Accel_X, ref err);
                }
                if (_platform.PlatName == 1 && _systemParam.BacklashY1)
                {
                    _motion.Backlash(AxisY, true, _systemParam.BacklashY1Unit, _systemParam.Speed_Y1, _systemParam.Accel_Y1, ref err);
                }
                if (_platform.PlatName == 2 && _systemParam.BacklashY2)
                {
                    _motion.Backlash(AxisY, true, _systemParam.BacklashY2Unit, _systemParam.Speed_Y2, _systemParam.Accel_Y2, ref err);
                }
            }
            else if (spIndex == 2)
            {
                if (_systemParam.BacklashX2)
                {
                    _motion.Backlash(AxisX, true, _systemParam.BacklashX2Unit, _systemParam.Speed_X2, _systemParam.Accel_X2, ref err);
                }

                if (_systemParam.BacklashY2)
                {
                    _motion.Backlash(AxisY, true, _systemParam.BacklashY2Unit, _systemParam.Speed_Y2, _systemParam.Accel_Y2, ref err);
                }
            }


            //锯片模式
            if (cutterModel == CutterType.Saw)
            {
                if (_systemParam.spindlesType == SpindlesType.Cutter_Saw)
                {
                    nAxis = _axisZ2;
                }
                workHeight = _sysLRParam.WorkingHeight2;
                if (pcc && dst < workHeight - _systemParam.SlowDownDistance)
                {
                    dst = workHeight - _systemParam.SlowDownDistance;
                    ret = _motion.Move(nAxis, dst, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    ret = _motion.WaitAxis(nAxis, dst, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                    dst = workHeight + _sysLRParam.PcbThickness + 0.1f;

                    ret = _motion.Move(nAxis, parameter, dst, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    ret = _motion.WaitAxis(nAxis, dst, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                else
                {
                    dst = workHeight + _sysLRParam.PcbThickness + 0.1f;
                    ret = _motion.Move(nAxis, dst, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    ret = _motion.WaitAxis(nAxis, dst, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            else if (cutterModel == CutterType.Milling)
            {
                int csn = 1;
                if (spIndex == 1)
                {
                    if (_systemParam.CurSegmentNuber <= _systemParam.SegmentNuber)
                    {
                        csn = _systemParam.CurSegmentNuber;
                    }
                    else
                    {
                        csn = _systemParam.SegmentNuber;
                    }
                }
                else
                {
                    if (_systemParam.CurSegmentNuber2 <= _systemParam.SegmentNuber2)
                    {
                        csn = _systemParam.CurSegmentNuber2;
                    }
                    else
                    {
                        csn = _systemParam.SegmentNuber2;
                    }

                }

                if (pcc && dst < workHeight - _systemParam.SlowDownDistance)
                {
                    dst = workHeight - _systemParam.SlowDownDistance;
                    ret = _motion.Move(nAxis, dst, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    ret = _motion.WaitAxis(nAxis, dst, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                    dst = workHeight + _systemParam.DeepenDistance * (csn - 1) + _sysLRParam.PcbThickness * csn + 0.5f;

                    ret = _motion.Move(nAxis, parameter, dst, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    ret = _motion.WaitAxis(nAxis, dst, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                else
                {
                    dst = workHeight + _systemParam.DeepenDistance * (csn - 1) + _sysLRParam.PcbThickness * csn + 0.5f;
                    ret = _motion.Move(nAxis, dst, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    ret = _motion.WaitAxis(nAxis, dst, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            dl.Clear();
            dl.Add(("CutDescends", "End"));
            DebugLog.AddLogger(dl, Level.End);
            return true;
        }

        /// <summary>
        /// 校准坐标
        /// </summary>
        /// <param name="pointF">坐标点</param>
        /// <param name="baseMarkPointF1">设定Mark点1</param>
        /// <param name="baseMarkPointF2">设定Mark点2</param>
        /// <param name="curMarkPointF1">当前Mark点1</param>
        /// <param name="curMarkPointF2">当前Mark点2</param>
        /// <returns></returns>
        private PointF CalibratedCoordinate(PointF pointF, PointF baseMarkPointF1, PointF baseMarkPointF2, PointF curMarkPointF1, PointF curMarkPointF2)
        {

            dl.Clear();
            dl.Add(("CutTask", "CalibratedCoordinate Start"));
            DebugLog.AddLogger(dl, Level.Start);
            PointF newPointF = new PointF();
            PointF orgPointF = new PointF();//
            PointF pointF1 = new PointF();//
            PointF pointF2 = new PointF();//
            try
            {
                orgPointF = baseMarkPointF1;
                pointF2.X = curMarkPointF2.X - (curMarkPointF1.X - baseMarkPointF1.X);// 根据第一个mark点的偏差计划第二个点的mark点设定位置
                pointF2.Y = curMarkPointF2.Y - (curMarkPointF1.Y - baseMarkPointF1.Y);// 根据第一个mark点的偏差计划第二个点的mark点设定位置
                pointF1 = baseMarkPointF2;
                //float s = (pointF1.X - orgPointF.X) * (pointF2.Y - orgPointF.Y) - (pointF2.X - orgPointF.X) * (pointF1.Y - orgPointF.Y);
                float s = (orgPointF.X - pointF1.X) * (pointF2.Y - pointF1.Y) - (pointF2.X - pointF1.X) * (orgPointF.Y - pointF1.Y);
                float x1 = (pointF1.X - orgPointF.X);
                float y1 = (pointF1.Y - orgPointF.Y);
                float x2 = (pointF2.X - orgPointF.X);
                float y2 = (pointF2.Y - orgPointF.Y);
                float mo = (float)(Math.Sqrt(x1 * x1 + y1 * y1) * Math.Sqrt(x2 * x2 + y2 * y2));
                float ji = Math.Abs(x1 * x2 + y1 * y2);
                float ath = 1;
                if (ji / mo > 1)
                    ath = 1;
                else if (ji / mo < -1)
                    ath = -1;
                else
                    ath = ji / mo;
                float th = 0;
                if (s != 0)
                    th = (float)(Math.Acos(ath)) * s / Math.Abs(s);
                newPointF.X = curMarkPointF1.X + (float)(pointF.X * Math.Cos(th) + pointF.Y * Math.Sin(th));
                newPointF.Y = curMarkPointF1.Y + (float)(pointF.Y * Math.Cos(th) - pointF.X * Math.Sin(th));
            }
            catch { }

            dl.Clear();
            dl.Add(("CutTask", "CalibratedCoordinate End"));
            DebugLog.AddLogger(dl, Level.End);
            return newPointF;
        }

        /// <summary>
        /// 移动到切割起始点
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        private bool CutMoveTargetPosition(int index, ref int err)
        {
            //锯片模式 这里要添加 计算R轴旋转角度计算功能 及得出旋转后的R轴XY 坐标并作xy 轴校正
            //双主轴模式 这里要添加安全避让逻辑

            dl.Clear();
            dl.Add(("CutMoveTargetPosition", "Start"));
            dl.Add(("index", index.ToString()));
            DebugLog.AddLogger(dl, Level.Start);
            bool ret = true;
            err = 0;
            int angle = 0;
            PointF anglePointF = new PointF(0, 0);
            PointF deviationXY = _systemParam.deviationXY;
            if (_systemParam.spindlesType == SpindlesType.DoubleCutter)
            {
                if (_platform.PlatName == 2)
                {
                    deviationXY = _systemParam.deviationXY2;
                }
            }
            float angleR = 0;
            if (RunStopFlag)
            {
                return true;
            }

            PointF curPointF = new PointF();
            int[] axislist = { _axisX, _axisY };
            ////得到第一相对坐标
            PointF pointF = new PointF();
            pointF.X = Convert.ToSingle(_sysLRParam.dt.Rows[index][3].ToString());
            pointF.Y = Convert.ToSingle(_sysLRParam.dt.Rows[index][4].ToString());
            bool isVision = false;
            if (_platform.PlatName == 1)
            {
                isVision = _systemParam.LeftVisionParaPosition;
            }
            else if (_platform.PlatName == 2)
            {
                isVision = _systemParam.RightVisionParaPosition;
            }

            dl.Clear();
            dl.Add(("CutterType", _sysLRParam.dt.Rows[index][13].ToString()));
            DebugLog.AddLogger(dl, Level.Info);
            //先获取刀具模式
            CutterType cutterModel = (CutterType)Convert.ToInt32(_sysLRParam.dt.Rows[index][13].ToString());
            //锯片模式
            if (cutterModel == CutterType.Saw)
            {
                //ret = MoveZToSafe(ref err);
                //if (!ret) return false;
                angle = Convert.ToInt32(_sysLRParam.dt.Rows[index][12].ToString());
                bool value = false;
                if (angle == 90)
                {
                    value = true;
                    deviationXY = _systemParam.deviationXYN;
                }
                else
                {
                    deviationXY = _systemParam.deviationXYR;
                }
                //旋转到标准角度
                ret = AxisRRotate(value, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                //计算切割角度  CCD 视野差 加切割角度差 
                PointF start = new PointF();
                start.X = Convert.ToSingle(_sysLRParam.dt.Rows[index][3].ToString());
                start.Y = Convert.ToSingle(_sysLRParam.dt.Rows[index][4].ToString());
                PointF end = new PointF();
                end.X = Convert.ToSingle(_sysLRParam.dt.Rows[index][7].ToString());
                end.Y = Convert.ToSingle(_sysLRParam.dt.Rows[index][8].ToString());

                CalculateCuttingPos(start, end, value, ref angleR, ref anglePointF);

                ret = AxisRRotate(angleR, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                //夹紧气缸
                ret = SwitchCylinder(false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }

            dl.Clear();
            dl.Add(("deviationXY.X", deviationXY.X.ToString()));
            dl.Add(("deviationXY.Y", deviationXY.Y.ToString()));
            DebugLog.AddLogger(dl, Level.Info);
            float[] orgposlist;
            //计算得到第一绝对坐标
            if (!_systemParam.AlignWithoutCorrect && isVision)
            {
                curPointF = CalibratedCoordinate(pointF, _sysLRParam.BaseMarkPoint1[MI], _sysLRParam.BaseMarkPoint2[MI], _sysLRParam.CurMarkPoint1, _sysLRParam.CurMarkPoint2);
                orgposlist = new float[]{ curPointF.X,curPointF.Y, 0, 0, 0, 0 };
                curPointF.X = curPointF.X + deviationXY.X;
                curPointF.Y = curPointF.Y + deviationXY.Y;
            }
            else
            {
                curPointF.X = _sysLRParam.BaseMarkPoint1[MI].X + pointF.X;
                curPointF.Y = _sysLRParam.BaseMarkPoint1[MI].Y + pointF.Y;
                orgposlist = new float[] { curPointF.X, curPointF.Y, 0, 0, 0, 0 };
                curPointF.X = curPointF.X + deviationXY.X;
                curPointF.Y = curPointF.Y + deviationXY.Y;
            }
          
            float[] poslist = { curPointF.X + anglePointF.X, curPointF.Y + anglePointF.Y };
            float[] markposlist = { _sysLRParam.BaseMarkPoint1[MI].X, _sysLRParam.BaseMarkPoint1[MI].Y, _sysLRParam.BaseMarkPoint2[MI].X, _sysLRParam.BaseMarkPoint2[MI].Y, _sysLRParam.CurMarkPoint1.X, _sysLRParam.CurMarkPoint1.Y, _sysLRParam.CurMarkPoint2.X, _sysLRParam.CurMarkPoint2.Y };
            SavePosListToCsv(markposlist,orgposlist, poslist);
            if (_systemParam.spindlesType == SpindlesType.DoubleCutter)
            {
                float maxTargetX = poslist[0];
                float pathMaxX;
                if (TryCalculatePathMaxX(index, true, out pathMaxX) && pathMaxX > maxTargetX)
                {
                    maxTargetX = pathMaxX;
                }
                bool isOwner;
                ret = DualSpindleAvoidanceCoordinator.EnsureMoveXSafeForOwnedTask(
                    _platform.PlatName, maxTargetX, _motion, _systemParam, () => RunStopFlag || _emerg, ref err, out isOwner);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                _isAvoidanceNotice = isOwner;
                UpdateAvoidanceState();
            }
            ret = _motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.WaitAxis(axislist, poslist, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }



            dl.Clear();
            dl.Add(("CutMoveTargetPosition", "End"));
            DebugLog.AddLogger(dl, Level.End);
            return true;
        }

        /// <summary>
        /// 移动到切割检测点
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        private bool MoveCutPosition(int index, ref int err)
        {
            //锯片模式 这里要添加 计算R轴旋转角度计算功能 及得出旋转后的R轴XY 坐标并作xy 轴校正
            //双主轴模式 这里要添加安全避让逻辑

            dl.Clear();
            dl.Add(("MoveCutPosition", "Start"));
            dl.Add(("index", index.ToString()));
            DebugLog.AddLogger(dl, Level.Start);

            bool ret = true;
            err = 0;

            // 双主轴模式避让在计算出实际目标坐标 poslist 后于运动前执行

            if (RunStopFlag)
            {
                return true;
            }

            PointF curPointF = new PointF();
            int[] axislist = { _axisX, _axisY };
            ////得到第一相对坐标
            PointF pointF = new PointF();
            pointF.X = Convert.ToSingle(_sysLRParam.dt.Rows[index][3].ToString());
            pointF.Y = Convert.ToSingle(_sysLRParam.dt.Rows[index][4].ToString());
            bool isVision = false;
            if (_platform.PlatName == 1)
            {
                isVision = _systemParam.LeftVisionParaPosition;
            }
            else if (_platform.PlatName == 2)
            {
                isVision = _systemParam.RightVisionParaPosition;
            }

            dl.Clear();
            dl.Add(("CutterType", _sysLRParam.dt.Rows[index][13].ToString()));
            DebugLog.AddLogger(dl, Level.Info);



            //计算得到第一绝对坐标
            if (!_systemParam.AlignWithoutCorrect && isVision)
            {
                curPointF = CalibratedCoordinate(pointF, _sysLRParam.BaseMarkPoint1[MI], _sysLRParam.BaseMarkPoint2[MI], _sysLRParam.CurMarkPoint1, _sysLRParam.CurMarkPoint2);

            }
            else
            {
                curPointF.X = _sysLRParam.BaseMarkPoint1[MI].X + pointF.X;
                curPointF.Y = _sysLRParam.BaseMarkPoint1[MI].Y + pointF.Y;

            }

           // float[] orgposlist = { (float)Convert.ToSingle(_sysLRParam.dt.Rows[index][3]), (float)Convert.ToSingle(_sysLRParam.dt.Rows[index][4]), (float)Convert.ToSingle(_sysLRParam.dt.Rows[index][7]), (float)Convert.ToSingle(_sysLRParam.dt.Rows[index][8]), 0, 0 };

            float[] poslist = { curPointF.X, curPointF.Y };
           // SavePosListToCsv(poslist);
            if (_systemParam.spindlesType == SpindlesType.DoubleCutter)
            {
                bool isOwner;
                ret = DualSpindleAvoidanceCoordinator.EnsureMoveXSafeForOwnedTask(
                    _platform.PlatName, poslist[0], _motion, _systemParam, () => RunStopFlag || _emerg, ref err, out isOwner);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                _isAvoidanceNotice = isOwner;
                UpdateAvoidanceState();
            }
            ret = _motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.WaitAxis(axislist, poslist, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }



            dl.Clear();
            dl.Add(("MoveCutPosition", "End"));
            DebugLog.AddLogger(dl, Level.End);
            return true;
        }
        private static readonly object _verifyMarkObj = new object();
        /// <summary>
        /// 查找mark点
        /// </summary>
        /// <param name="Xaxis"></param>
        /// <param name="Yaxis"></param>
        /// <param name="mi"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool VerifyMarkFun(int Xaxis, int Yaxis, int mi, ref int err)
        {
            dl.Clear();
            dl.Add(("CutTask", "VerifyMarkFun Start"));
            DebugLog.AddLogger(dl, Level.Start);

            bool acquiredZone = false;
            bool markSucceeded = false;

            // 先计算本次查找 Mark 点涉及的最大 X 坐标，在获取 _verifyMarkObj 之前完成干涉区申请（避免 AB-BA 死锁）
            if (_systemParam.spindlesType == SpindlesType.DoubleCutter)
            {
                float maxMarkX = Math.Max(_sysLRParam.BaseMarkPoint1[mi].X, _sysLRParam.BaseMarkPoint2[mi].X);
                if (_sysLRParam.FoolProofParaPosition && _sysLRParam.FoolProofPoint.X > maxMarkX)
                {
                    maxMarkX = _sysLRParam.FoolProofPoint.X;
                }

                if (!DualSpindleAvoidanceCoordinator.EnsureMoveXSafe(
                    _platform.PlatName, maxMarkX, _motion, _systemParam, () => RunStopFlag || _emerg, ref err, out acquiredZone))
                {
                    MyLog.ErrLog("VerifyMarkFun DualSpindleAvoidance ERR:" + err);
                    return false;
                }

                _isAvoidanceNotice = acquiredZone || DualSpindleAvoidanceCoordinator.IsZoneOwner(_platform.PlatName);
                UpdateAvoidanceState();
            }

            try
            {
                lock (_verifyMarkObj)
                {
                    RecvEvent(_platform.PlatName.ToString(), (int)EventType.VERIFYMARK_START);
                    bool ret = true;

                    int[] axislist = { Xaxis, Yaxis };
                    float[] poslist = new float[] { _sysLRParam.BaseMarkPoint1[mi].X, _sysLRParam.BaseMarkPoint1[mi].Y };
                    err = 0;
                    ret = _motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = _motion.WaitAxis(axislist, poslist, 0.1f, ref err);
                    if (!ret)
                        goto ERR;

                    ret = MoveToCameraFocalDistance(true, false, ref err);
                    RecvEvent((MI * 2).ToString() + "," + "7", (int)EventType.PATHVIEW_MARK);
                    MarkSearch = false;
                    RecvEvent(_platform.PlatName.ToString() + "," + "1" + "," + mi.ToString(), (int)EventType.VERIFYMARK);
                    if (!MarkSearch)
                    {
                        if (_systemParam.spindlesType == SpindlesType.DoubleCutter)
                        {
                            MoveZToSafe(ref err);
                            MoveXToSafeby(ref err);
                            WaitXToSafeby(ref err);
                        }
                        goto ERR;
                    }

                    poslist = new float[] { _sysLRParam.BaseMarkPoint2[mi].X, _sysLRParam.BaseMarkPoint2[mi].Y };

                    ret = _motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
                    if (!ret)
                        goto ERR;
                    ret = _motion.WaitAxis(axislist, poslist, 0.1f, ref err);
                    if (!ret)
                        goto ERR;

                    RecvEvent((MI * 2 + 1).ToString() + "," + "7", (int)EventType.PATHVIEW_MARK);

                    MarkSearch = false;
                    RecvEvent(_platform.PlatName.ToString() + "," + "2" + "," + mi.ToString(), (int)EventType.VERIFYMARK);
                    if (!MarkSearch)
                    {
                        if (_systemParam.spindlesType == SpindlesType.DoubleCutter)
                        {
                            MoveZToSafe(ref err);
                            MoveXToSafeby(ref err);
                            WaitXToSafeby(ref err);
                        }
                        goto ERR;
                    }
                    if (_sysLRParam.FoolProofParaPosition)
                    {
                        poslist = new float[] { _sysLRParam.FoolProofPoint.X, _sysLRParam.FoolProofPoint.Y };

                        ret = _motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
                        if (!ret)
                            goto ERR;
                        ret = _motion.WaitAxis(axislist, poslist, 0.1f, ref err);
                        if (!ret)
                            goto ERR;
                        //暂定3 是防呆mark点标识
                        RecvEvent((-1).ToString() + "," + "7", (int)EventType.PATHVIEW_MARK);

                        MarkSearch = false;
                        //暂定3 是防呆mark点标识
                        RecvEvent(_platform.PlatName.ToString() + "," + "3" + "," + "1", (int)EventType.VERIFYMARK);
                        if (!MarkSearch)
                        {
                            if (_systemParam.spindlesType == SpindlesType.DoubleCutter)
                            {
                                MoveZToSafe(ref err);
                                MoveXToSafeby(ref err);
                                WaitXToSafeby(ref err);
                            }
                            goto ERR;
                        }
                    }

                    markSucceeded = true;
                    RecvEvent(_platform.PlatName.ToString(), (int)EventType.VERIFYMARK_End);

                    dl.Clear();
                    dl.Add(("CutTask", "VerifyMarkFun End"));
                    DebugLog.AddLogger(dl, Level.End);
                    return true;

                ERR:
                    RecvEvent(_platform.PlatName.ToString(), (int)EventType.VERIFYMARK_FAIL);
                    dl.Clear();
                    dl.Add(("CutTask", "VerifyMarkFun Err End"));
                    DebugLog.AddLogger(dl, Level.End);
                    RecvEvent(_platform.PlatName.ToString(), (int)EventType.VERIFYMARK_End);
                    return false;
                }
            }
            finally
            {
                if (_systemParam.spindlesType == SpindlesType.DoubleCutter)
                {
                    if (acquiredZone)
                    {
                        int releaseErr = 0;
                        DualSpindleAvoidanceCoordinator.ReleaseZone(
                            _platform.PlatName, _motion, _systemParam, true, !markSucceeded, () => RunStopFlag || _emerg, ref releaseErr);
                    }
                    _isAvoidanceNotice = DualSpindleAvoidanceCoordinator.IsZoneOwner(_platform.PlatName);
                    UpdateAvoidanceState();
                }
            }
        }

        /// <summary>
        /// 计算切割路径
        /// </summary>
        /// <param name="dataTable"></param>
        /// <param name="Index"></param>
        /// <returns></returns>
        private float CurPathDst(DataTable dataTable, int Index)
        {
            dl.Clear();
            dl.Add(("CutTask", "CurPathDst Start"));
            DebugLog.AddLogger(dl, Level.Start);
            float dst = 0;
            try
            {
                switch (Convert.ToInt32(dataTable.Rows[Index][11].ToString()))
                {
                    case 1:
                    case 31:
                    case 32:
                    case 61:
                    case 62:
                    case 63:
                        float x1 = Convert.ToSingle(dataTable.Rows[Index][3].ToString());
                        float y1 = Convert.ToSingle(dataTable.Rows[Index][4].ToString());
                        float x2 = Convert.ToSingle(dataTable.Rows[Index][7].ToString());
                        float y2 = Convert.ToSingle(dataTable.Rows[Index][8].ToString());
                        dst = (float)Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1));
                        break;
                    case 2:
                        dst = _systemParam.CutterDiameter;
                        break;
                    case 4://狐
                        //PointF pt1 = new PointF();
                        //PointF pt2 = new PointF();
                        //PointF pt3 = new PointF();
                        //pt1.X = Convert.ToSingle(dataTable.Rows[Index][3].ToString());
                        //pt1.Y = Convert.ToSingle(dataTable.Rows[Index][4].ToString());
                        //pt2.X = Convert.ToSingle(dataTable.Rows[Index][5].ToString());
                        //pt2.Y = Convert.ToSingle(dataTable.Rows[Index][6].ToString());
                        //pt3.X = Convert.ToSingle(dataTable.Rows[Index][7].ToString());
                        //pt3.Y = Convert.ToSingle(dataTable.Rows[Index][8].ToString());
                        //float cx, cy, r;
                        //CalculateCicular(pt1, pt2, pt3, out cx, out cy, out r);
                        //float angle = ThreePointToAngle(pt1.X, pt1.Y, cx, cy, pt3.X, pt3.Y);
                        //dst = r * angle;

                        PointF pt1 = new PointF();
                        PointF pt2 = new PointF();
                        PointF pt3 = new PointF();
                        pt1.X = Convert.ToSingle(dataTable.Rows[Index][3].ToString());
                        pt1.Y = Convert.ToSingle(dataTable.Rows[Index][4].ToString());
                        pt2.X = Convert.ToSingle(dataTable.Rows[Index][5].ToString());
                        pt2.Y = Convert.ToSingle(dataTable.Rows[Index][6].ToString());
                        pt3.X = Convert.ToSingle(dataTable.Rows[Index][7].ToString());
                        pt3.Y = Convert.ToSingle(dataTable.Rows[Index][8].ToString());

                        float cx, cy, r;
                        CalculateCicular(pt1, pt2, pt3, out cx, out cy, out r);
                        float angle = ThreePointToAngle(pt1.X, pt1.Y, cx, cy, pt3.X, pt3.Y);
                        dst = r * angle;

                        break;
                    case 5://圆
                        PointF pt51 = new PointF();
                        PointF pt52 = new PointF();
                        PointF pt53 = new PointF();
                        pt51.X = Convert.ToSingle(dataTable.Rows[Index][3].ToString());
                        pt51.Y = Convert.ToSingle(dataTable.Rows[Index][4].ToString());
                        pt52.X = Convert.ToSingle(dataTable.Rows[Index][5].ToString());
                        pt52.Y = Convert.ToSingle(dataTable.Rows[Index][6].ToString());
                        pt53.X = Convert.ToSingle(dataTable.Rows[Index][7].ToString());
                        pt53.Y = Convert.ToSingle(dataTable.Rows[Index][8].ToString());
                        float cx5, cy5, r5;
                        CalculateCicular(pt51, pt52, pt53, out cx5, out cy5, out r5);
                        dst = (float)(2 * Math.PI * r5);
                        break;
                }
            }
            catch { }

            dl.Clear();
            dl.Add(("CutTask", "CurPathDst End"));
            DebugLog.AddLogger(dl, Level.End);
            return dst;
        }

        /// <summary>
        /// 三点定位
        /// </summary>
        /// <param name="x1"></param>
        /// <param name="y1"></param>
        /// <param name="x2"></param>
        /// <param name="y2"></param>
        /// <param name="x3"></param>
        /// <param name="y3"></param>
        /// <returns></returns>
        private float ThreePointToAngle1(float x1, float y1, float x2, float y2, float x3, float y3)
        {

            dl.Clear();
            dl.Add(("CutTask", "ThreePointToAngle Start"));
            DebugLog.AddLogger(dl, Level.Start);
            float angle = 0;
            try
            {
                double x = Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1));
                double y = Math.Sqrt((x3 - x2) * (x3 - x2) + (y3 - y2) * (y3 - y2));
                double z = Math.Sqrt((x1 - x3) * (x1 - x3) + (y1 - y3) * (y1 - y3));

                double cosX = (y * y + z * z - x * x) / (2 * y * z);
                double cosY = (x * x + z * z - y * y) / (2 * x * z);
                double cosZ = (x * x + y * y - z * z) / (2 * x * y);

                //System.out.println("第一个坐标对应的夹角为:" + Math.toDegrees(Math.acos(cosY)) + "°");
                //System.out.println("第二个坐标对应的夹角为:" + Math.toDegrees(Math.acos(cosZ)) + "°");
                //System.out.println("第三个坐标对应的夹角为:" + Math.toDegrees(Math.acos(cosX)) + "°")

                angle = (float)Math.Acos(cosZ);
            }
            catch { }


            dl.Clear();
            dl.Add(("CutTask", "ThreePointToAngle End"));
            DebugLog.AddLogger(dl, Level.End);
            return angle;
        }
        private void CalculateCicular1(PointF px1, PointF px2, PointF px3, out float X, out float Y, out float R)
        {

            dl.Clear();
            dl.Add(("CutTask", "CalculateCicular Start"));
            DebugLog.AddLogger(dl, Level.Start);
            float x1, y1, x2, y2, x3, y3;
            float a, b, c, g, e, f;
            x1 = px1.X;
            y1 = px1.Y;
            x2 = px2.X;
            y2 = px2.Y;
            x3 = px3.X;
            y3 = px3.Y;
            e = 2 * (x2 - x1);
            f = 2 * (y2 - y1);
            g = x2 * x2 - x1 * x1 + y2 * y2 - y1 * y1;
            a = 2 * (x3 - x2);
            b = 2 * (y3 - y2);
            c = x3 * x3 - x2 * x2 + y3 * y3 - y2 * y2;
            X = (g * b - c * f) / (e * b - a * f);
            Y = (a * g - c * e) / (a * f - b * e);
            R = (float)Math.Sqrt((X - x1) * (X - x1) + (Y - y1) * (Y - y1));

            dl.Clear();
            dl.Add(("CutTask", "CalculateCicular End"));
            DebugLog.AddLogger(dl, Level.End);
        }

        /// <summary>
        /// 计算三点构成的外接圆（圆心 X/Y，半径 R）
        /// 退化情况（共线/重合）时返回 NaN，调用方据此判断
        /// </summary>
        private void CalculateCicular(PointF px1, PointF px2, PointF px3,
                                      out float X, out float Y, out float R)
        {
            dl.Clear();
            dl.Add(("CutTask", "CalculateCicular Start"));
            DebugLog.AddLogger(dl, Level.Start);

            // 默认返回 NaN 表示失败
            X = Y = R = float.NaN;

            float x1 = px1.X, y1 = px1.Y;
            float x2 = px2.X, y2 = px2.Y;
            float x3 = px3.X, y3 = px3.Y;

            float e = 2 * (x2 - x1);
            float f = 2 * (y2 - y1);
            float g = x2 * x2 - x1 * x1 + y2 * y2 - y1 * y1;
            float a = 2 * (x3 - x2);
            float b = 2 * (y3 - y2);
            float c = x3 * x3 - x2 * x2 + y3 * y3 - y2 * y2;

            // 分母 = 叉积，为 0 表示三点共线/重合
            float denom = e * b - a * f;

            if (Math.Abs(denom) < 1e-6f)
            {
                dl.Clear();
                dl.Add(("CutTask", "CalculateCicular: collinear or coincident points, return NaN"));
                DebugLog.AddLogger(dl, Level.End);
                return;   // X/Y/R 保持 NaN
            }

            X = (g * b - c * f) / denom;
            Y = (a * g - c * e) / (a * f - b * e);
            R = (float)Math.Sqrt((X - x1) * (X - x1) + (Y - y1) * (Y - y1));

            dl.Clear();
            dl.Add(("CutTask", "CalculateCicular End"));
            DebugLog.AddLogger(dl, Level.End);
        }

        /// <summary>
        /// 计算三点构成的夹角（余弦定理）
        /// 退化情况返回 0
        /// </summary>
        private float ThreePointToAngle(float x1, float y1, float x2, float y2, float x3, float y3)
        {
            dl.Clear();
            dl.Add(("CutTask", "ThreePointToAngle Start"));
            DebugLog.AddLogger(dl, Level.Start);

            float angle = 0;

            // 三边长度
            double x = Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1)); // pt1-pt2
            double y = Math.Sqrt((x3 - x2) * (x3 - x2) + (y3 - y2) * (y3 - y2)); // pt2-pt3
            double z = Math.Sqrt((x1 - x3) * (x1 - x3) + (y1 - y3) * (y1 - y3)); // pt1-pt3

            // 任意一边为 0（点重合）→ 无法构成三角形
            if (x < 1e-9 || y < 1e-9 || z < 1e-9)
            {
                dl.Clear();
                dl.Add(("CutTask", "ThreePointToAngle: degenerate triangle, return 0"));
                DebugLog.AddLogger(dl, Level.End);
                return 0;
            }

            double cosZ = (x * x + y * y - z * z) / (2 * x * y);

            // 浮点误差导致 |cos| > 1 时 Acos 返回 NaN，需要钳位
            if (cosZ > 1) cosZ = 1;
            if (cosZ < -1) cosZ = -1;

            angle = (float)Math.Acos(cosZ);

            dl.Clear();
            dl.Add(("CutTask", "ThreePointToAngle End"));
            DebugLog.AddLogger(dl, Level.End);
            return angle;
        }

        /// <summary>
        /// 计算两点距离
        /// </summary>
        private float Dist(PointF a, PointF b)
        {
            float dx = b.X - a.X;
            float dy = b.Y - a.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        /// <summary>
        /// 计算三点路径长度
        /// 正常圆弧 → r * angle
        /// 共线/重合 → 退化成直线
        /// </summary>
        private float CalcPathLength(PointF pt1, PointF pt2, PointF pt3)
        {
            dl.Clear();
            dl.Add(("CutTask", "CalcPathLength Start"));
            DebugLog.AddLogger(dl, Level.Start);

            float result = 0f;

            float d12 = Dist(pt1, pt2);
            float d23 = Dist(pt2, pt3);
            float d13 = Dist(pt1, pt3);

            // 1. 首尾重合
            if (d13 < 1e-6f)
            {
                if (d12 < 1e-6f)
                {
                    // 三点全重合
                    result = 0f;
                }
                else
                {
                    // pt1 == pt3，路径 pt1→pt2→pt1
                    result = 2f * d12;
                }
                dl.Clear();
                dl.Add(("CutTask", "CalcPathLength: coincident, result=" + result));
                DebugLog.AddLogger(dl, Level.End);
                return result;
            }

            // 2. 尝试算圆
            float cx, cy, r;
            CalculateCicular(pt1, pt2, pt3, out cx, out cy, out r);

            if (!float.IsNaN(r) && !float.IsInfinity(r) && r > 0f)
            {
                // 正常圆弧
                float angle = ThreePointToAngle(pt1.X, pt1.Y, cx, cy, pt3.X, pt3.Y);
                if (!float.IsNaN(angle) && !float.IsInfinity(angle))
                {
                    result = r * angle;
                    dl.Clear();
                    dl.Add(("CutTask", "CalcPathLength: arc, r=" + r + ", angle=" + angle + ", result=" + result));
                    DebugLog.AddLogger(dl, Level.End);
                    return result;
                }
            }

            // 3. 退化：共线 → 直线距离（首尾距离）
            result = d13;

            dl.Clear();
            dl.Add(("CutTask", "CalcPathLength: collinear, result=" + result));
            DebugLog.AddLogger(dl, Level.End);
            return result;
        }

        public string GetErrDescription(int err)
        {

            dl.Clear();
            dl.Add(("CutTask", "GetErrDescription Start"));
            DebugLog.AddLogger(dl, Level.Start);
            Enum e = EnumTool.GetEnumByValue(typeof(SystemErr), err.ToString());
            //判定一下异常是否是运动控制异常
            if (Enum.IsDefined(typeof(MontionErr), err))
            {
                return _motion.GetErrDescription(err);
            }
            dl.Clear();
            dl.Add(("CutTask", "GetErrDescription End"));

            DebugLog.AddLogger(dl, Level.End);
            return EnumTool.GetEnumDescription(e);
        }

        /// <summary>
        /// 移动到相机位焦点
        /// </summary>
        /// <param name="status"></param>
        /// <param name="ToolChangeFlag"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool MoveToCameraFocalDistance(bool status, bool ToolChangeFlag, ref int err)
        {

            dl.Clear();
            dl.Add(("CutTask", "MoveToCameraFocalDistance Start"));
            DebugLog.AddLogger(dl, Level.Start);
            float pos = 0;
            err = 0;
            bool ret = true;
            int nAxis = _axisZ;
            if (_platform.PlatName == 1)
            {
                if (!status)
                {
                    pos = _systemParam.SafeZ;
                }
                else
                {
                    pos = _sysLRParam.CameraFocalDistance;
                    if (ToolChangeFlag)
                    {
                        pos = _systemParam.LeftCutterTestFocalDistance;
                    }
                }
            }
            else if (_platform.PlatName == 2)
            {
                if (!status)
                {
                    if (spIndex == 1)
                    {
                        pos = _systemParam.SafeZ;
                    }
                    else if (spIndex == 2)
                    {
                        pos = _systemParam.SafeZ2;
                    }
                }
                else
                {
                    pos = _sysLRParam.CameraFocalDistance;
                    if (ToolChangeFlag)
                    {
                        pos = _systemParam.RightCutterTestFocalDistance;
                    }
                }
            }
            bool runstate = false;
            ret = _motion.IsStop(nAxis, ref runstate, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            if (runstate)
            {
                ret = _motion.Move(nAxis, pos, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = _motion.WaitAxis(nAxis, pos, 0.1f, ref err);
                if (!ret)
                {
                    ret = _motion.Move(nAxis, pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    ret = _motion.WaitAxis(nAxis, pos, 0.1f, ref err);
                    if (!ret)
                    {
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                }
            }

            dl.Clear();
            dl.Add(("CutTask", "MoveToCameraFocalDistance End"));
            DebugLog.AddLogger(dl, Level.End);
            return ret;
        }

        /// <summary>
        /// 铣刀套筒开关
        /// </summary>
        /// <param name="status"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool SetChiefAxisclamp(bool status, ref int err)
        {
            dl.Clear();
            dl.Add(("CutTask", "SetChiefAxisclamp Start"));
            DebugLog.AddLogger(dl, Level.Start);
            bool ret = true;
            uint pValue = 0;
            if (status == true)
                pValue = 1;
            else
                pValue = 0;
            if (spIndex == 1)
            {
                ret = _motion.SetOutput(_systemIO.Output.SpindleClamp.index, pValue, ref err);
            }
            else if (spIndex == 2)
            {
                //待添加第二主轴对应IO
                ret = _motion.SetOutput(_systemIO.Output.SpindleClamp2.index, pValue, ref err);
            }
            Thread.Sleep(1000);
            dl.Clear();
            dl.Add(("CutTask", "SetChiefAxisclamp End"));
            DebugLog.AddLogger(dl, Level.End);
            return ret;
        }

        //20260525
        /// <summary>
        /// 去拍照位置
        /// </summary>
        /// <returns></returns>
        public bool MoveToPhotoPos(int index, ref int err)
        {
            //锯片模式 这里要添加 计算R轴旋转角度计算功能 及得出旋转后的R轴XY 坐标并作xy 轴校正
            //双主轴模式 这里要添加安全避让逻辑

            dl.Clear();
            dl.Add(("MoveCutPhoto", "Start"));
            dl.Add(("index", index.ToString()));
            DebugLog.AddLogger(dl, Level.Start);

            bool ret = true;
            err = 0;

            if (RunStopFlag)
            {
                return true;
            }
            ret = MoveZToSafe(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            PointF curPointF = new PointF();
            int[] axislist = { _axisX, _axisY };
            ////得到第一相对坐标
            PointF pointF = new PointF();
            pointF.X = Convert.ToSingle(_sysLRParam.dt.Rows[index][3].ToString());
            pointF.Y = Convert.ToSingle(_sysLRParam.dt.Rows[index][4].ToString());
            bool isVision = false;
            if (_platform.PlatName == 1)
            {
                isVision = _systemParam.LeftVisionParaPosition;
            }
            else if (_platform.PlatName == 2)
            {
                isVision = _systemParam.RightVisionParaPosition;
            }
            //计算得到第一绝对坐标
            if (!_systemParam.AlignWithoutCorrect && isVision)
            {
                curPointF = CalibratedCoordinate(pointF, _sysLRParam.BaseMarkPoint1[MI], _sysLRParam.BaseMarkPoint2[MI], _sysLRParam.CurMarkPoint1, _sysLRParam.CurMarkPoint2);

            }
            else
            {
                curPointF.X = _sysLRParam.BaseMarkPoint1[MI].X + pointF.X;
                curPointF.Y = _sysLRParam.BaseMarkPoint1[MI].Y + pointF.Y;

            }




            dl.Clear();
            dl.Add(("CutterType", _sysLRParam.dt.Rows[index][13].ToString()));
            DebugLog.AddLogger(dl, Level.Info);

            float[] poslist = new float[] { curPointF.X, curPointF.Y };
            if (_systemParam.spindlesType == SpindlesType.DoubleCutter)
            {
                bool isOwner;
                ret = DualSpindleAvoidanceCoordinator.EnsureMoveXSafeForOwnedTask(
                    _platform.PlatName, poslist[0], _motion, _systemParam, () => RunStopFlag || _emerg, ref err, out isOwner);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                _isAvoidanceNotice = isOwner;
                UpdateAvoidanceState();
            }
            // float[] poslist = { pointF.X, pointF.Y };
            ret = _motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.WaitAxis(axislist, poslist, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }



            dl.Clear();
            dl.Add(("MoveCutPhotoPos", "End"));
            DebugLog.AddLogger(dl, Level.End);
            return true;



        }


        /// <summary>
        ///  主轴启动
        /// </summary>
        /// <param name="index">主轴索引</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool ChiefAxisStart(ref int err)
        {

            dl.Clear();
            dl.Add(("CutTask", "ChiefAxisStart Start"));
            DebugLog.AddLogger(dl, Level.Start);
            if (!_init)
            {
                err = (int)SystemErr.Err_CutTask_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            if (_systemParam.spindlesType == SpindlesType.Cutter || _systemParam.spindlesType == SpindlesType.DoubleCutter)
            {
                SwitchChiefAxisSpeed(CutterType.Milling, false, ref err);
                Thread.Sleep(100);
                ret = _spindle.OpenSpindle(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                bool arrive = false;
                ret = _spindle.CheckSpeed(ref arrive, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Sig_Spindle1_Turn;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                if (!arrive)
                {
                    err = (int)SystemErr.Sig_Spindle1_SpeedCheck;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            else if (_systemParam.spindlesType == SpindlesType.Saw)
            {
                SwitchChiefAxisSpeed(CutterType.Saw, false, ref err);
                Thread.Sleep(100);
                ret = _sawSpindle.OpenSpindle(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                bool arrive = false;
                ret = _sawSpindle.CheckSpeed(ref arrive, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Sig_Saw_Turn;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                if (!arrive)
                {
                    err = (int)SystemErr.Sig_Saw_SpeedCheck;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            else if (_systemParam.spindlesType == SpindlesType.Cutter_Saw)
            {

                SwitchChiefAxisSpeed(CutterType.Milling, false, ref err);
                SwitchChiefAxisSpeed(CutterType.Saw, false, ref err);
                Thread.Sleep(100);
                //添加档案
                ret = _sawSpindle.OpenSpindle(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = _spindle.OpenSpindle(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                bool arrive = false;
                ret = _sawSpindle.CheckSpeed(ref arrive, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Sig_Saw_Turn;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                if (!arrive)
                {
                    err = (int)SystemErr.Sig_Saw_SpeedCheck;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                arrive = false;
                ret = _spindle.CheckSpeed(ref arrive, ref err);
                if (!ret)
                {
                    ret = _spindle.CheckSpeed(ref arrive, ref err);
                    if (!ret)
                    {
                        err = (int)SystemErr.Sig_Spindle1_Turn;
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                }
                if (!arrive)
                {
                    err = (int)SystemErr.Sig_Spindle1_SpeedCheck;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }

            }
            else
            {

            }
            _spStart = true;
            //ret = SetChiefAxisSpeed(0, ref err);

            dl.Clear();
            dl.Add(("CutTask", "ChiefAxisStart End"));
            DebugLog.AddLogger(dl, Level.End);
            return ret;
        }
        /// <summary>
        ///  主轴启动
        /// </summary>
        /// <param name="index">主轴索引</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool ChiefAxisStart(CutterType cutter, ref int err)
        {

            dl.Clear();
            dl.Add(("CutTask", "ChiefAxisStart Start"));
            DebugLog.AddLogger(dl, Level.Start);
            if (!_init)
            {
                err = (int)SystemErr.Err_CutTask_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            //if (spIndex == 1)
            //{
            //    ret = _motion.SetOutput(_systemIO.Output.SpindleCooling.index, 1, ref err);
            //   if (!ret){ MyLog.ErrLog(" ERR:" + err);return false;}
            //    ret = _motion.SetOutput(_systemIO.Output.SpindleStart.index, 1, ref err);
            //   if (!ret){ MyLog.ErrLog(" ERR:" + err);return false;}

            //}
            //else if (spIndex == 2)
            //{
            //    //待添加双主轴IO参数
            //    //_motion.SetOutput(_systemIO.Output.SpindleCooling.index, 1, ref err);
            //    //_motion.SetOutput(_systemIO.Output.SpindleStart.index, 1, ref err);
            //}
            if (cutter == CutterType.Milling)
            {
                ret = _spindle.OpenSpindle(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            else if (cutter == CutterType.Saw)
            {
                ret = _sawSpindle.OpenSpindle(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            else
            {

            }
            _spStart = true;
            //ret = SetChiefAxisSpeed(0, ref err);

            dl.Clear();
            dl.Add(("CutTask", "ChiefAxisStart End"));
            DebugLog.AddLogger(dl, Level.End);
            return ret;
        }

        /// <summary>
        /// 停止所有主轴运行
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool ChiefAxisStop(ref int err)
        {

            dl.Clear();
            dl.Add(("CutTask", "ChiefAxisStop1 Start"));
            DebugLog.AddLogger(dl, Level.Start);
            if (_systemParam.spindlesType == SpindlesType.Cutter || _systemParam.spindlesType == SpindlesType.DoubleCutter)
            {
                return ChiefAxisStop(CutterType.Milling, ref err);
            }
            else if (_systemParam.spindlesType == SpindlesType.Saw)
            {
                return ChiefAxisStop(CutterType.Saw, ref err);
            }
            else if (_systemParam.spindlesType == SpindlesType.Cutter_Saw)
            {
                bool ret = true;
                ret = ChiefAxisStop(CutterType.Milling, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = ChiefAxisStop(CutterType.Saw, ref err);
                return ret;
            }

            dl.Clear();
            dl.Add(("CutTask", "ChiefAxisStop1 End"));
            DebugLog.AddLogger(dl, Level.End);
            return true;
        }

        /// <summary>
        /// 停止主轴
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool ChiefAxisStop(CutterType cutter, ref int err)
        {

            dl.Clear();
            dl.Add(("CutTask", "ChiefAxisStop2 Start"));
            DebugLog.AddLogger(dl, Level.Start);
            if (!_init)
            {
                err = (int)SystemErr.Err_CutTask_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;

            //ret = _motion.SetOutput(_systemIO.Output.SpindleCooling.index, 0, ref err);
            //if (!ret) return false;
            //ret = _motion.SetOutput(_systemIO.Output.SpindleStart.index, 0, ref err);
            //if (!ret) return false;
            //ret = SetChiefAxisSpeed(0, ref err);
            if (cutter == CutterType.Milling)
            {
                ret = _spindle.CloseSpindle(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            else if (cutter == CutterType.Saw)
            {
                ret = _sawSpindle.CloseSpindle(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            else
            {

            }
            _spStart = false;

            dl.Clear();
            dl.Add(("CutTask", "ChiefAxisStop2 End"));
            DebugLog.AddLogger(dl, Level.End);
            return ret;
        }

        /// <summary>
        /// 设置主轴转速
        /// </summary>
        /// <param name="index">主轴索引</param>
        /// <param name="speed"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool SwitchChiefAxisSpeed(CutterType cutter, bool state, ref int err)
        {

            dl.Clear();
            dl.Add(("CutTask", "SwitchChiefAxisSpeed Start"));
            DebugLog.AddLogger(dl, Level.Start);
            if (!_init)
            {
                err = (int)SystemErr.Err_CutTask_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;

            if (cutter == CutterType.Milling)
            {
                ret = _spindle.SwitchIdle(state, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            else if (cutter == CutterType.Saw)
            {
                ret = _sawSpindle.SwitchIdle(state, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            else
            {

            }

            dl.Clear();
            dl.Add(("CutTask", "SwitchChiefAxisSpeed End"));
            DebugLog.AddLogger(dl, Level.End);
            return ret;
        }

        ///// <summary>
        ///// 主轴静电吹气
        ///// </summary>
        ///// <param name="status"></param>
        ///// <param name="err"></param>
        ///// <returns></returns>
        //public bool SetChiefAxisCooling(bool status, ref int err)
        //{
        //    bool ret = true;
        //    uint pValue = 0;
        //    if (status == true)
        //        pValue = 1;
        //    else
        //        pValue = 0;

        //    if (spIndex == 1)
        //    {
        //        ret = _motion.SetOutput(_systemIO.Output.SpindleCooling.index, pValue, ref err);
        //    }
        //    else if (spIndex == 2)
        //    {
        //        //待添加第二主轴对应IO
        //        ret = _motion.SetOutput(_systemIO.Output.SpindleCooling2.index, pValue, ref err);
        //    }
        //    return ret;
        //}




        /// <summary>
        /// 移动到工作位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool MoveInWorkPos(ref int err)
        {
            MyLog.TLog(ThisFile, "MoveInWorkPos", 0, "1");
            err = 0;
            bool ret = MoveZToSafe(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            ret = MoveXToSafeby(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            ret = _platform.MoveToWork(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            ret = WaitXToSafeby(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            return true;
        ERR:

            return false;
        }

        /// <summary>
        /// 手动换刀
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>   
        public bool ManualChangeTool(CutterType cutterType, ref int err,bool isOperation = false)
        {
            // 使用类成员变量 spIndex（由 EnablePalletizeAxis 按左右主轴初始化），避免局部变量遮蔽导致主轴 2 使用主轴 1 坐标
            err = 0;
            int nAxis = _axisZ;
            ISepraysSpindle spindle = _spindle;
            if (cutterType == CutterType.Saw)
            {
                spindle = _sawSpindle;
            }
            //x轴丢刀位
            float dstX = 0;
            //y轴丢刀位
            float dstY = 0;
            //z轴丢刀位
            float dstZ = 0;
            //刀具有无检测位
            float brokenPos = 0;
            //手动换刀位置
            float changePos = 0;
            int dropCnt = 0;
            float safeZ = 0;
            bool ret = true;
            bool chiefStop = false;

            if (spIndex == 1)
            {
                if (_platform.PlatName == 1)
                {
                    dstX = _systemParam.LeftCutterDiscardPosX;
                }
                else if (_platform.PlatName == 2)
                {
                    //如果系统参数刀具库存数量=单平台刀具数量，则说明只有左平台有丢刀位
                    if (_systemParam.CutterTotalNum == _systemParam.platCutterNum)
                    {
                        dstX = _systemParam.LeftCutterDiscardPosX;
                    }
                    else
                    {
                        dstX = _systemParam.RightCutterDiscardPosX;
                        //如果是双主轴
                        if (_systemParam.spindlesType == SpindlesType.DoubleCutter)
                        {
                            dstX = _systemParam.RightCutterDiscardPosX2;
                        }
                    }

                }
                dstY = _systemParam.CutterDiscardPosY1;
                dstZ = _systemParam.CutterDiscardHeightZ;
                brokenPos = _systemParam.BrokenNeedleTestHeightZ;
                changePos = _systemParam.ChangeLocationX;
                safeZ = _systemParam.SafeZ;
            }
            else if (spIndex == 2)
            {
                dstX = _systemParam.RightCutterDiscardPosX2;
                dstY = _systemParam.CutterDiscardPosY2;
                dstZ = _systemParam.CutterDiscardHeightZ2;
                brokenPos = _systemParam.BrokenNeedleTestHeightZ2;
                changePos = _systemParam.ChangeLocationX2;
                safeZ = _systemParam.SafeZ2;
            }
            if (cutterType == CutterType.Saw && _systemParam.spindlesType == SpindlesType.Cutter_Saw)
            {
                spindle = _sawSpindle;
                nAxis = _axisZ2;
                safeZ = _systemParam.SafeZ2;
            }

            try
            {
                if (_systemParam.spindlesType == SpindlesType.DoubleCutter)
                {
                    if (!isOperation)
                    {
                        _isAvoidanceNotice = true;
                        UpdateAvoidanceState();
                        bool yield = false;
                        CheckAvoidanceState(ref yield);
                        if (!yield)
                        {
                            MyLog.ErrLog(" ERR:" + err);
                            return false;
                        }
                    }
                    else
                    {
                        if (_platform.PlatName == 1)
                        {
                            //先上升Z轴
                            ret = _motion.Move(_systemParam.iAxisZ2, 0, true, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            ret = _motion.WaitAxis(_systemParam.iAxisZ2, 0, 0.1f, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                            ret = _motion.Move(_systemParam.iAxisX2, _systemParam.SafeLocationX2, true, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            ret = _motion.WaitAxis(_systemParam.iAxisX2, _systemParam.SafeLocationX2, 0.1f, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }
                        else if (_platform.PlatName == 2)
                        {
                            //先上升Z轴
                            ret = _motion.Move(_systemParam.iAxisZ, 0, true, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            ret = _motion.WaitAxis(_systemParam.iAxisZ, 0, 0.1f, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                            ret = _motion.Move(_systemParam.iAxisX, _systemParam.SafeLocationX, true, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            ret = _motion.WaitAxis(_systemParam.iAxisX, _systemParam.SafeLocationX, 0.1f, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }
                    }
                }

            //先上升Z轴
            ret = _motion.Move(nAxis, safeZ, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.WaitAxis(nAxis, safeZ, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            //关闭盖板
            if (_systemParam.CoverPlate)
            {
                ret = _platform.CoverClose(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = _platform.CoverDown(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            //停止主轴转动
            ret = ChiefAxisStop(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            //关闭静电吹气
            //ret = SetChiefAxisCooling(false, ref err);
            //if (!ret) return false;

            //检测主轴是否停止转动
            DateTime sdt = DateTime.Now;
            for (; ; )
            {
                if ((DateTime.Now - sdt).TotalMilliseconds > 8000)
                {
                    err = (int)SystemErr.Err_Cutter_Rotate_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }

                ret = spindle.ChiefAxisIsRotate(ref chiefStop, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Cutter_Rotate_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                if (chiefStop) break;
                Thread.Sleep(100);

            }

            if (!_systemParam.DropKnife && cutterType == CutterType.Milling)
            {
                //移动到丢刀位
                int[] axislist = { AxisX, AxisY };
                //如果系统参数刀具库存数量=单平台刀具数量，则说明只有左平台有丢刀位
                if (_systemParam.CutterTotalNum == _systemParam.platCutterNum)
                {
                    axislist =new int[]{ AxisX, _systemParam.iAxisY1 };
                }
                float[] poslist = { dstX, dstY };
                ret = _motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err); //X，Y轴移动到丢刀上位置
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = _motion.WaitAxis(axislist, poslist, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            DROP:

                //下降Z轴到丢刀位
                ret = _motion.Move(AxisZ, dstZ, true, ref err); ;//Z轴下移动到丢刀位置
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = _motion.WaitAxis(AxisZ, dstZ, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                //放松夹筒 
                ret = SetChiefAxisclamp(true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                Thread.Sleep(500);
                ret = SetChiefAxisclamp(false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                Thread.Sleep(500);
                ret = SetChiefAxisclamp(true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                Thread.Sleep(500);
                //移动Z轴到刀具检测位
                ret = _motion.Move(AxisZ, brokenPos, true, ref err); ;
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = _motion.WaitAxis(AxisZ, brokenPos, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                //检测是否有刀 
                uint Portstate = 0;
                if (spIndex == 1)
                {
                    ret = _motion.GetInput(_systemIO.Input.CutterCheck.index, ref Portstate, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                else if (spIndex == 2)
                {
                    ret = _motion.GetInput(_systemIO.Input.CutterCheck2.index, ref Portstate, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }

                if (Portstate == 1)
                {
                    if (dropCnt < 2)
                    {
                        dropCnt++;
                        goto DROP;
                    }
                    else
                    {
                           
                        RecvEvent("检测到铣刀无法丢弃，请人工确认。如果已经正常丢弃，点击确认将继续换刀；如果确定未正常丢弃，请按下急停检查硬件(可以点击下方 主轴筒夹 松开主轴筒夹)", (int)EventType.Cutter_CutterDiscard_Failed);
                        RecvEvent("检测到铣刀无法丢弃，请人工确认。如果已经正常丢弃，点击确认将继续换刀；如果确定未正常丢弃，请按下急停检查硬件(可以点击下方 主轴筒夹 松开主轴筒夹)", (int)EventType.OPEN_BUZZER);
                        FormToolChange formToolChange = new FormToolChange(_motion, _systemIO, spIndex);
                        formToolChange.ShowDialog();
                        RecvEvent("检测到铣刀无法丢弃，请人工确认。如果已经正常丢弃，点击确认将继续换刀；如果确定未正常丢弃，请按下急停检查硬件(可以点击下方 主轴筒夹 松开主轴筒夹)", (int)EventType.CLOSE_BUZZER);

                           
                        }

                }
                //上升Z轴
                ret = _motion.Move(AxisZ, safeZ, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = _motion.WaitAxis(AxisZ, safeZ, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            //移动到手动换到位
            ret = _motion.Move(AxisX, changePos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.WaitAxis(AxisX, changePos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            if (cutterType == CutterType.Saw)
            {
                ret = AxisRRotate(false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }

            return true;
            }
            finally
            {
                if (_systemParam.spindlesType == SpindlesType.DoubleCutter)
                {
                    int releaseErr = 0;
                    DualSpindleAvoidanceCoordinator.ReleaseAllForPlatform(
                        _platform.PlatName, _motion, _systemParam, true, false, () => RunStopFlag || _emerg, ref releaseErr);
                    _isAvoidanceNotice = false;
                    UpdateAvoidanceState();
                }
            }

        }

        /// <summary>
        /// 自动换刀
        /// </summary>
        /// <param name="dropChief">是否需要丢刀</param>
        /// <param name="complete">换刀是否完成</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool AutoChangeTool(CutterType cutterType, bool dropChief, ref bool complete, ref int err,bool isOperation)
        {
            try
            {
                bool ret = true;
                PointF deviationXY = _systemParam.deviationXY;
                if (spIndex == 2)
                {
                    deviationXY = _systemParam.deviationXY2;
                }
                if (_systemParam.spindlesType == SpindlesType.DoubleCutter)
                {
                    if (!isOperation)
                    {
                        //避让等待
                        if (_avoidanceWait)
                        {
                            ret = AvoidanceWork(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }
                        _isAvoidanceNotice = true;
                        UpdateAvoidanceState();
                        bool yield = false;
                        CheckAvoidanceState(ref yield);
                        if (!yield)
                        {
                            MyLog.ErrLog(" ERR:" + err);
                            return false;
                        }
                    }
                    else
                    {
                        if (_platform.PlatName == 1)
                        {
                            //先上升Z轴
                            ret = _motion.Move(_systemParam.iAxisZ2, 0, true, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            ret = _motion.WaitAxis(_systemParam.iAxisZ2, 0, 0.1f, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                            ret = _motion.Move(_systemParam.iAxisX2, _systemParam.SafeLocationX2, true, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            ret = _motion.WaitAxis(_systemParam.iAxisX2, _systemParam.SafeLocationX2, 0.1f, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }
                        else if (_platform.PlatName == 2)
                        {
                            //先上升Z轴
                            ret = _motion.Move(_systemParam.iAxisZ, 0, true, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            ret = _motion.WaitAxis(_systemParam.iAxisZ, 0, 0.1f, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                            ret = _motion.Move(_systemParam.iAxisX, _systemParam.SafeLocationX, true, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            ret = _motion.WaitAxis(_systemParam.iAxisX, _systemParam.SafeLocationX, 0.1f, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }
                    }

                   
                }

                //float curposX1 = 0;
                //float curposX2 = 0;
                //float pos = 0;

                //float dst = 0;
                //float dst1 = 0;
                //float dst2 = 0;
                complete = false;
                //uint iostate = 0;
                //float CompensationValue = 0;
                ISepraysSpindle spindle = _spindle;
                if (cutterType == CutterType.Saw)
                {
                    spindle = _sawSpindle;
                }
                bool chiefStop = false;
                //先上升轴 
                //ret = _motion.Move(AxisZ, 0, true, ref err);
                //if (!ret) return false;
                //ret = _motion.WaitAxis(AxisZ, 0, 0.1f, ref err);
                //if (!ret) return false;

                ret = MoveZToSafe(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                //停止主轴转动
                if (dropChief)
                {
                    //停止主轴转动
                    ret = ChiefAxisStop(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    //ret = SetChiefAxisSpeed(0, ref err);
                    //if (!ret) return false;
                    //关闭静电吹气
                    //ret = SetChiefAxisCooling(false, ref err);
                    //if (!ret) return false;
                }
                //关闭平台盖板
                if (_systemParam.CoverPlate)
                {
                    ret = _platform.CoverClose(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    ret = _platform.CoverDown(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                DateTime sdt = DateTime.Now;
                //检测主轴是否停止转动  这里要修改
                if (dropChief)
                {
                    for (; ; )
                    {
                        if ((DateTime.Now - sdt).TotalMilliseconds > 8000)
                        {
                            err = (int)SystemErr.Err_Cutter_Rotate_Failed;
                            MyLog.ErrLog(" ERR:" + err);
                            return false;
                        }

                        ret = spindle.ChiefAxisIsRotate(ref chiefStop, ref err);
                        if (!ret)
                        {
                            err = (int)SystemErr.Err_Cutter_Rotate_Failed;
                            MyLog.ErrLog(" ERR:" + err);
                            return false;
                        }
                        if (chiefStop) break;
                        Thread.Sleep(100);

                    }
                }

            ReGrab:

                //先上升轴 
                ret = _motion.Move(AxisZ, 0, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = _motion.WaitAxis(AxisZ, 0, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                //移动到丢刀位置 丢刀
                if (dropChief)
                {
                    ret = DropChief(_platform.PlatName, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                dropChief = true;
                //如果库存数量为0，退出换刀
                if (_systemParam.CutterNumber == 0)//步骤4：
                {
                    err = (int)SystemErr.Err_Cutter_Inventory_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                int[] axislist = new int[2];
                float[] poslist = new float[2];

                //if (_systemParam.LeftCutterNumber>3)
                //{
                //    _systemParam.LeftCutterNumber = 3;
                //}

                //if (_systemParam.RightCutterNumber > 3)
                //{
                //    _systemParam.RightCutterNumber = 3;
                //}

                int cn = 0;
                int platCnt = _systemParam.platCutterNum;
                if (_platform.PlatName == 1)
                {
                    cn = _systemParam.platCutterNum - _systemParam.LeftCutterNumber;
                }
                else if (_platform.PlatName == 2)
                {
                    platCnt = 10 + _systemParam.platCutterNum;
                    cn = 10 + _systemParam.platCutterNum - _systemParam.RightCutterNumber;
                }
                if (cn >= platCnt)
                {
                    complete = false;
                    if (_platform.CurrPlatPos == PlatPos.Workpos && _start)
                    {
                        ret = _platform.MoveToWork(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    else
                    {
                        ret = _platform.MoveToSafe(!SysParam.ManualMode, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    err = (int)SystemErr.Err_Cutter_Inventory_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                if (_systemParam.BaseCutterPos[cn].X <= 0 && _systemParam.BaseCutterPos[cn].Y <= 0)
                {
                    if (_systemParam.spindlesType == SpindlesType.DoubleCutter)
                    {
                        MoveXToSafeby(ref err);
                        WaitXToSafeby(ref err);
                    }
                    err = (int)SystemErr.Err_Cutter_Targetlocation_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }


                //开始换刀
                for (int i = cn; i < platCnt; i++)
                {
                    //先上升Z轴
                    ret = MoveToCameraFocalDistance(false, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    //移动到刀具位
                    axislist = new int[] { AxisX, AxisY };
                    poslist = new float[] { _systemParam.BaseCutterPos[cn].X, _systemParam.BaseCutterPos[cn].Y };

                    ret = _motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    ret = _motion.WaitAxis(axislist, poslist, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    ret = MoveToCameraFocalDistance(true, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }


                    //查找Mark点
                    RecvEvent("FindMark", (int)EventType.FINDMARK);

                    _systemParam.CutterNumber--;
                    if (_platform.PlatName == 1)
                    {
                        _systemParam.LeftCutterNumber--;
                    }
                    else if (_platform.PlatName == 2)
                    {
                        _systemParam.RightCutterNumber--;
                    }

                    if (EventReturnFlag == EventReturnType.False)
                    {
                        //这里有问题，双主轴时逻辑会异常
                        if (_systemParam.spindlesType == SpindlesType.DoubleCutter)
                        {
                            if (_platform.PlatName == 1)
                            {
                                if (_systemParam.LeftCutterNumber > 0)
                                {
                                    err = (int)SystemErr.Err_KniftChange_FIND_MARK_FAIL;
                                    MyLog.ErrLog(" ERR:" + err);
                                    return false;
                                }

                            }
                            else if (_platform.PlatName == 2)
                            {
                                if (_systemParam.RightCutterNumber > 0)
                                {
                                    err = (int)SystemErr.Err_KniftChange_FIND_MARK_FAIL;
                                    MyLog.ErrLog(" ERR:" + err);
                                    return false;
                                }
                            }
                        }
                        else
                        {
                            if (_systemParam.CutterNumber == 0)
                            {
                                err = (int)SystemErr.Err_Cutter_Inventory_Failed;
                                MyLog.ErrLog(" ERR:" + err);
                                return false;
                            }
                            else
                            {
                                err = (int)SystemErr.Err_KniftChange_FIND_MARK_FAIL;
                                MyLog.ErrLog(" ERR:" + err);
                                return false;
                            }
                        }
                    }
                    else if (EventReturnFlag == EventReturnType.End)
                    {
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                    else if (EventReturnFlag == EventReturnType.True)

                    {
                        break;
                    }
                    cn++;

                }
                if (cn >= platCnt)
                {
                    complete = false;
                    if (_platform.CurrPlatPos == PlatPos.Workpos && _start)
                    {
                        ret = _platform.MoveToWork(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    else
                    {
                        ret = _platform.MoveToSafe(!SysParam.ManualMode, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    if (_systemParam.spindlesType == SpindlesType.DoubleCutter)
                    {
                        MoveXToSafeby(ref err);
                        WaitXToSafeby(ref err);
                    }
                    err = (int)SystemErr.Err_Cutter_Inventory_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                //移动刀
                PointF curPointF = new PointF();
                axislist = new int[] { AxisX, AxisY };
                curPointF.X = _systemParam.BaseCutterPos[cn].X;
                curPointF.Y = _systemParam.BaseCutterPos[cn].Y;
                curPointF.X = curPointF.X + deviationXY.X + OffsetX;
                curPointF.Y = curPointF.Y + deviationXY.Y + OffsetY;
                poslist = new float[] { curPointF.X, curPointF.Y };
                ret = _motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = _motion.WaitAxis(axislist, poslist, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                //松开套筒
                ret = SetChiefAxisclamp(true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                //移动Z轴到取刀处  
                ret = MoveZToChangeToolTask(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                Thread.Sleep(300);
                //夹紧套筒
                ret = SetChiefAxisclamp(false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                Thread.Sleep(1000);

                //移动Z轴到开始检测处 
                ret = MoveZToBrokenKnifeStartPos(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                //不做断刀检测
                if (!_systemParam.BrokenCheck)
                {
                    if (_start && !RunStopFlag)
                    {
                        RecvEvent(Lang.T("自动换刀主轴启动:") + spIndex.ToString(), (int)EventType.INFO_LOG);
                        ret = ChiefAxisStart(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        //ret = SetChiefAxisCooling(true, ref err);
                        //if (!ret) return false;
                    }
                    if (_platform.CurrPlatPos == PlatPos.Workpos && _start)
                    {
                        ret = MoveInWorkPos(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    else
                    {
                        //if (_platform.CurrPlatPos == PlatPos.SafePos)
                        //{
                        ret = MoveToSafePos(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        //}
                    }


                    complete = true;
                    return true;
                }
                Thread.Sleep(200);
                ret = CheckCutterLength(ref err);
                if (!ret)
                {
                    string msg = GetErrDescription(err);
                    RecvEvent(msg, (int)EventType.OPEN_BUZZER);
                    MessageResult r = MessageWindow.ShowDialog(Lang.F("换刀后断刀检测NG，{0}点击YES将继续到下一刀槽位换刀，点击NO将停止换刀并停机", msg), MessageButton.YesNo, MessageLevel.Error);
                    RecvEvent(msg, (int)EventType.CLOSE_BUZZER);
                    if (r.Type == ResultType.Yes)
                    {
                        goto ReGrab;
                    }
                    else
                    {
                        return false;
                    }
                }

                //铣刀直径检测
                if (!_systemParam.DiameterCheck)
                {
                    if (_start == true)
                    {
                        ret = ChiefAxisStart(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        //ret = SetChiefAxisCooling(true, ref err);
                        //if (!ret) return false;
                    }
                    if (_platform.CurrPlatPos == PlatPos.Workpos && _start)
                    {
                        ret = MoveInWorkPos(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    else
                    {
                        //if(_platform.CurrPlatPos == PlatPos.SafePos)
                        //{
                        ret = MoveToSafePos(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        //}
                    }


                    complete = true;
                    return true;
                }
                err = 0;
                if (_platform.PlatName == 1)
                {
                    ret = DiaMeasure(true, ref err);
                    if (!ret)
                    {
                        string msg = GetErrDescription(err);
                        RecvEvent(msg, (int)EventType.OPEN_BUZZER);
                        MessageResult r = MessageWindow.ShowDialog(Lang.F("换刀后直径检测NG，{0}点击YES将继续到下一刀槽位换刀，点击NO将停止换刀并停机", msg), MessageButton.YesNo, MessageLevel.Error);
                        RecvEvent(msg, (int)EventType.CLOSE_BUZZER);
                        if (r.Type == ResultType.Yes)
                        {
                            goto ReGrab;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
                else
                {
                    ret = DiaMeasure(false, ref err);
                    if (!ret)
                    {
                        string msg = GetErrDescription(err);
                        RecvEvent(msg, (int)EventType.OPEN_BUZZER);
                        MessageResult r = MessageWindow.ShowDialog(Lang.F("换刀后直径检测NG，{0}点击YES将继续到下一刀槽位换刀，点击NO将停止换刀并停机", msg), MessageButton.YesNo, MessageLevel.Error);
                        RecvEvent(msg, (int)EventType.CLOSE_BUZZER);
                        if (r.Type == ResultType.Yes)
                        {
                            goto ReGrab;
                        }
                        else
                        {
                            return false;
                        }
                    }

                }


                if (_start == true)
                {
                    ret = ChiefAxisStart(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    //ret = SetChiefAxisCooling(true, ref err);
                    //if (!ret) return false;
                }
                if (_platform.CurrPlatPos == PlatPos.Workpos && _start)
                {
                    ret = MoveInWorkPos(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                else
                {
                    //if (_platform.CurrPlatPos == PlatPos.SafePos)
                    //{
                    ret = MoveToSafePos(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    //}
                }


                complete = true;
                return true;

            }
            catch
            {
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            finally
            {
                if (_systemParam.spindlesType == SpindlesType.DoubleCutter)
                {
                    int releaseErr = 0;
                    DualSpindleAvoidanceCoordinator.ReleaseAllForPlatform(
                        _platform.PlatName, _motion, _systemParam, true, false, () => RunStopFlag || _emerg, ref releaseErr);
                    _isAvoidanceNotice = false;
                    UpdateAvoidanceState();
                }
            }

        }


        /// <summary>
        /// 直径测量
        /// </summary>
        /// <param name="IsLeft"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool DiaMeasure(bool IsLeft, ref int err)
        {
            float CompensationValue = 0;
            float[] poslist = new float[2];
            int[] axislist = new int[] { AxisX, AxisY };
            PointF curPointF = new PointF();
            bool ret = false;
            float dst = 0;

            //铣刀直径检测
            if (!_systemParam.DiameterCheck)
            {
                return true;
            }

            //关闭平台盖板
            if (_systemParam.CoverPlate)
            {
                ret = _platform.CoverClose(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = _platform.CoverDown(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            //移动X,Y轴到直径检测处

            if (IsLeft)
            {
                curPointF.X = _systemParam.LeftDiameterTestPosX;
                curPointF.Y = _systemParam.DiameterTestStartPosY1;
                CompensationValue = _systemParam.LeftCutterDiameterCompensation;
                dst = _systemParam.DiameterTestEndPosY1;
            }
            else
            {
                curPointF.X = _systemParam.RightDiameterTestPosX;
                curPointF.Y = _systemParam.DiameterTestStartPosY2;
                CompensationValue = _systemParam.RightCutterDiameterCompensation;
                dst = _systemParam.DiameterTestEndPosY2;
            }
            poslist = new float[] { curPointF.X, curPointF.Y };
            ret = _motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            ret = _motion.WaitAxis(axislist, poslist, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            //Z轴下移到直径检测处
            ret = MoveZToDiamCheckPos(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            AxisParameter parameter = new AxisParameter();
            parameter.speed = 3f;
            ret = _motion.Move(AxisY, parameter, dst, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            uint iostate = 0;
            int IoNum = 0;
            if (_platform.PlatName == 1)
            {
                IoNum = _systemIO.Input.LeftCutterCheck.index;
            }
            else
            {
                IoNum = _systemIO.Input.RightCutterCheck.index;

            }
            ret = _motion.GetInput(IoNum, ref iostate, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            DateTime sdt = DateTime.Now;
            sdt = DateTime.Now;
            while (iostate == 1)
            {
                if ((DateTime.Now - sdt).TotalMilliseconds > 10000)
                {
                    err = (int)SystemErr.Err_Cutter_Check_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                Thread.Sleep(5);
                ret = _motion.GetInput(IoNum, ref iostate, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (RunStopFlag) return false;
            }
            sdt = DateTime.Now;
            float pos = 0;
            ret = _motion.GetPosition(AxisY, ref pos, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            //刚感应到的位置
            float curposX1 = pos;

            while (iostate == 0)
            {
                if ((DateTime.Now - sdt).TotalMilliseconds > 10000)
                {
                    err = (int)SystemErr.Err_Cutter_Check_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                Thread.Sleep(5);
                ret = _motion.GetInput(IoNum, ref iostate, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (RunStopFlag) return false;
            }
            pos = 0;
            ret = _motion.GetPosition(AxisY, ref pos, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            //感应结束的位置


            float curposX2 = pos;

            ret = _motion.Stop(AxisY, ref err, 2);
            if (!ret)
            {
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            ret = _motion.WaitAxis(AxisY, ref err);
            if (!ret)
            {
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }

            ret = MoveToCameraFocalDistance(false, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            float dstCompare = Math.Abs(curposX2 - curposX1);
            dstCompare = (float)Math.Abs(dstCompare + CompensationValue);

            if (Math.Abs(dstCompare - _systemParam.CutterDiameter) < 0.12)
            {
                string msg = Lang.T("换刀完成\r\n测量直径：") + dstCompare.ToString("f3") + Lang.T("\r\n设置直径：") + _systemParam.CutterDiameter.ToString("f3");

                RecvEvent(msg, (int)EventType.DIAMETER_SUCCESS);
                return true;
            }
            else
            {
                if (IsLeft)
                {
                    err = (int)SystemErr.L_Err_Cutte_Failed;
                    string msg = Lang.T("铣刀直径不对\r\n测量直径：") + dstCompare.ToString("f3") + Lang.T("\r\n设置直径：") + _systemParam.CutterDiameter.ToString("f3");

                    RecvEvent(msg, (int)EventType.L_DIAMETER_FAIL);
                }
                else
                {
                    err = (int)SystemErr.R_Err_Cutte_Failed;
                    string msg = Lang.T("铣刀直径不对\r\n测量直径：") + dstCompare.ToString("f3") + Lang.T("\r\n设置直径：") + _systemParam.CutterDiameter.ToString("f3");
                    RecvEvent(msg, (int)EventType.R_DIAMETER_FAIL);
                }
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
        }

        /// <summary>
        /// 丢刀并检测是否丢刀成功
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool DropChief(int index, ref int err)
        {
            bool ret = true;
            float dstX = 0;
            float dstY = 0;
            float dstZ = 0;
            float brokenPos = 0;
            int MoveXAxis = 100;
            int MoveYAxis = 100;
            int MoveZAxis = 100;
            int dropCnt = 0;
            if (index == 1)
            {
                MoveXAxis = _systemParam.iAxisX;
                MoveYAxis = _systemParam.iAxisY1;
                MoveZAxis = _systemParam.iAxisZ;
                dstX = _systemParam.LeftCutterDiscardPosX;
                dstY = _systemParam.CutterDiscardPosY1;
                dstZ = _systemParam.CutterDiscardHeightZ;
                brokenPos = _systemParam.BrokenNeedleTestHeightZ;
            }
            else if (index == 2)
            {
                if (spIndex == 1)
                {
                    MoveXAxis = _systemParam.iAxisX;
                    MoveZAxis = _systemParam.iAxisZ;
                    dstX = _systemParam.RightCutterDiscardPosX;
                    dstZ = _systemParam.CutterDiscardHeightZ;
                    brokenPos = _systemParam.BrokenNeedleTestHeightZ;
                }
                else if (spIndex == 2)
                {
                    MoveXAxis = _systemParam.iAxisX2;
                    MoveZAxis = _systemParam.iAxisZ2;
                    dstZ = _systemParam.CutterDiscardHeightZ2;
                    dstX = _systemParam.RightCutterDiscardPosX2;
                    brokenPos = _systemParam.BrokenNeedleTestHeightZ2;
                }
                MoveYAxis = _systemParam.iAxisY2;
                dstY = _systemParam.CutterDiscardPosY2;

            }

            int[] axislist = { MoveXAxis, MoveYAxis };
            float[] poslist = { dstX, dstY };
            ret = _motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.WaitAxis(axislist, poslist, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

        DROP:
            if (_systemParam.SpindleModel == SpindleModel.AC_4041_01)
            {
                //移动到Z轴丢刀起始位
                //下降Z轴到丢刀位
                ret = _motion.Move(MoveZAxis, _systemParam.Loss.StartPos, true, ref err); ;
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = _motion.WaitAxis(MoveZAxis, _systemParam.Loss.StartPos, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                //放松夹筒 
                ret = SetChiefAxisclamp(true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                Thread.Sleep(500);
                //建立运动参数
                AxisParameter parameter = new AxisParameter();
                parameter.lsSpeed = _systemParam.Loss.StartSpeed;
                parameter.speed = _systemParam.Loss.RunSpeed;
                parameter.acc = _systemParam.Loss.Acc;
                parameter.dec = _systemParam.Loss.Dec;

                for (int i=0; i< _systemParam.Loss.Trips; i++ )
                {
                    ret = _motion.Move(MoveZAxis,parameter, _systemParam.Loss.EndPos, true, ref err); ;
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    ret = _motion.WaitAxis(MoveZAxis, _systemParam.Loss.EndPos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    Thread.Sleep(200);
                    ret = _motion.Move(MoveZAxis, parameter, _systemParam.Loss.StartPos, true, ref err); ;
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    ret = _motion.WaitAxis(MoveZAxis, _systemParam.Loss.StartPos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }

            }
            else
            {
                //下降Z轴到丢刀位
                ret = _motion.Move(MoveZAxis, dstZ, true, ref err); ;
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = _motion.WaitAxis(MoveZAxis, dstZ, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                //放松夹筒 
                ret = SetChiefAxisclamp(true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                Thread.Sleep(500);
                ret = SetChiefAxisclamp(false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                Thread.Sleep(500);
                ret = SetChiefAxisclamp(true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                Thread.Sleep(500);
            }

            //移动Z轴到刀具检测位
            ret = _motion.Move(MoveZAxis, brokenPos, true, ref err); ;
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.WaitAxis(MoveZAxis, brokenPos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            Thread.Sleep(100);
            //检测是否有刀 
            uint Portstate = 0;
            if (spIndex == 1)
            {
                ret = _motion.GetInput(_systemIO.Input.CutterCheck.index, ref Portstate, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            else if (spIndex == 2)
            {
                //这里待完善 如果是双主轴 IO点位需要改变
                ret = _motion.GetInput(_systemIO.Input.CutterCheck2.index, ref Portstate, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }

            if (Portstate == 1)
            {
                if (dropCnt < 2)
                {
                    dropCnt++;
                    goto DROP;
                }
                else
                {
                    RecvEvent("检测到铣刀无法丢弃，请人工确认。如果已经正常丢弃，点击确认将继续换刀；如果确定未正常丢弃，请按下急停检查硬件(可以点击下方 主轴筒夹 松开主轴筒夹)", (int)EventType.Cutter_CutterDiscard_Failed);
                    RecvEvent("检测到铣刀无法丢弃，请人工确认。如果已经正常丢弃，点击确认将继续换刀；如果确定未正常丢弃，请按下急停检查硬件(可以点击下方 主轴筒夹 松开主轴筒夹)", (int)EventType.OPEN_BUZZER);
                    FormToolChange formToolChange = new FormToolChange(_motion, _systemIO, spIndex);
                    formToolChange.ShowDialog();
                    RecvEvent("检测到铣刀无法丢弃，请人工确认。如果已经正常丢弃，点击确认将继续换刀；如果确定未正常丢弃，请按下急停检查硬件(可以点击下方 主轴筒夹 松开主轴筒夹)", (int)EventType.CLOSE_BUZZER);
                }
            }
            return ret;
        }

        /// <summary>
        /// 移动Z轴到抓取铣刀位置任务
        /// </summary>
        /// <param name="index">主轴索引</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool MoveZToChangeToolTask(ref int err)
        {
            float pos = 0;
            bool ret;
            err = 0;
            if (spIndex == 1)
            {
                pos = _systemParam.GraspingNeedlePosZ;
            }
            else
            {
                pos = _systemParam.GraspingNeedlePosZ2;
            }
            AxisParameter ap = new AxisParameter();
            ap.speed = 10;
            ret = _motion.Move(AxisZ, ap, pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.WaitAxis(AxisZ, pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            //if (spIndex == 1)
            //    pos = _systemParam.GraspingNeedlePosZ + 3;
            //else
            //    pos = _systemParam.GraspingNeedlePosZ2 + 3;

            //AxisParameter parameter = new AxisParameter();
            //parameter.speed = 8;
            //ret = _motion.Move(AxisZ, parameter, pos, true, ref err);
            //if (!ret) return false;
            //ret = _motion.WaitAxis(AxisZ, pos, 0.1f, ref err);
            //if (!ret) return false;

            return ret;
        }

        /// <summary>
        /// 铣刀长度检测开始位置
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool MoveZToBrokenKnifeStartPos(ref int err)
        {
            bool ret = true;
            int nAxis = _systemParam.iAxisZ;
            float pos = 0;
            if (spIndex == 1)
            {
                pos = _systemParam.BrokenNeedleTestHeightZ;
            }
            else if (spIndex == 2)
            {
                pos = _systemParam.BrokenNeedleTestHeightZ2;
                nAxis = _systemParam.iAxisZ2;
            }
            float pos1 = 0;
            //添加日志 铣刀检查开始位置
            RecvEvent(Lang.F("-->铣刀长度检测开始位置:主轴{0} ,Z轴编号{1},位置{2}", spIndex, nAxis, pos), (int)EventType.INFO_LOG);
            ret = _motion.GetPosition(nAxis, ref pos1, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            AxisParameter ap = new AxisParameter();
            ap.speed = 10;
            ret = _motion.Move(nAxis, ap, pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.WaitAxis(nAxis, pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            return ret;
        }

        /// <summary>
        /// 计算结合标准铣刀直径与当前切割铣刀直径对应刃长差值后的实际断刀检测终点位置。
        /// Z 轴向上为减(-)、向下为增(+)：
        ///   actualEndPos = baseEndPos - (curBladeLen - stdBladeLen)
        /// 当标准直径或当前直径未在环境设定中配置刃长（&lt;= 0）时，不做补偿直接返回基准终点位置。
        /// </summary>
        private float GetCompensatedBrokenKnifeEndPos(
            out float baseEndPos,
            out float stdDia,
            out float curDia,
            out float stdBladeLen,
            out float curBladeLen,
            out float bladeOffset)
        {
            baseEndPos = (spIndex == 2) ? _systemParam.CutterTestHeightZ2 : _systemParam.CutterTestHeightZ;
            stdDia = _systemParam.GetNormalizedStandardCutterDiameter(spIndex);
            curDia = _systemParam.CutterDiameter;
            stdBladeLen = _systemParam.GetCutterBladeLength(stdDia);
            curBladeLen = _systemParam.GetCutterBladeLength(curDia);

            if (stdBladeLen > 0f && curBladeLen > 0f && Math.Abs(curDia - stdDia) >= 0.01f)
            {
                bladeOffset = curBladeLen - stdBladeLen;
            }
            else
            {
                bladeOffset = 0f;
            }
            return baseEndPos - bladeOffset;
        }

        /// <summary>
        /// 移动Z轴到铣刀长度检测结束位置（基于标准铣刀直径标定位 + 当前铣刀刃长差值补偿）
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool MoveZToBrokenKnifeEndPos(ref int err)
        {
            bool ret = true;
            int nAxis = (spIndex == 2) ? _systemParam.iAxisZ2 : _systemParam.iAxisZ;
            float baseEndPos, stdDia, curDia, stdBladeLen, curBladeLen, bladeOffset;
            float pos = GetCompensatedBrokenKnifeEndPos(out baseEndPos, out stdDia, out curDia, out stdBladeLen, out curBladeLen, out bladeOffset);

            RecvEvent(
                Lang.F("-->铣刀长度检测结束位置:主轴{0} ,Z轴编号{1},位置{2}", spIndex, nAxis, pos.ToString("F3"))
                + $" (基准={baseEndPos:F3}, 标准Ø{stdDia:F1}/刃长{stdBladeLen:F3}, 当前Ø{curDia:F1}/刃长{curBladeLen:F3}, 差值补偿={-bladeOffset:+0.000;-0.000;0.000})",
                (int)EventType.INFO_LOG);
            AxisParameter parameter = new AxisParameter();
            parameter.speed = 5;
            ret = _motion.Move(nAxis, parameter, pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.WaitAxis(nAxis, pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            return ret;
        }

        /// <summary>
        ///  比较Z轴长度
        /// </summary>
        /// <param name="len"></param>  
        private bool CompareCutLength(float len, ref float dst1, ref float dst2)
        {
            float pos = (spIndex == 2) ? _systemParam.BrokenNeedleTestHeightZ2 : _systemParam.BrokenNeedleTestHeightZ;
            float baseEndPos, stdDia, curDia, stdBladeLen, curBladeLen, bladeOffset;
            float dst = GetCompensatedBrokenKnifeEndPos(out baseEndPos, out stdDia, out curDia, out stdBladeLen, out curBladeLen, out bladeOffset);
            dst1 = Math.Abs(len - pos);
            dst2 = Math.Abs(dst - pos);
            if (Math.Abs(dst1 - dst2) < 2.0)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 移动Z轴到铣刀直径检测位置任务
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool MoveZToDiamCheckPos(ref int err)
        {
            float pos = 0;
            bool ret = false;
            err = 0;
            int nAxis = _systemParam.iAxisZ;
            if (spIndex == 1)
            {
                pos = _systemParam.DiameterTestPosZ;
            }
            else if (spIndex == 2)
            {
                pos = _systemParam.DiameterTestPosZ2;
                nAxis = _systemParam.iAxisZ2;
            }

            ret = _motion.Move(nAxis, pos - 10, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.WaitAxis(nAxis, pos - 10, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            AxisParameter ap = new AxisParameter();
            ap.speed = 10;
            ret = _motion.Move(nAxis, ap, pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.WaitAxis(nAxis, pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            return ret;
        }

        ///// <summary>
        ///// 检测刀长
        ///// </summary>
        ///// <param name="err"></param>
        ///// <returns></returns>
        //public bool CheckCutterLength(ref int err)
        //{
        //    bool ret = true;
        //    if (_systemParam.spindlesType == SpindlesType.Saw)
        //    {
        //        return true;
        //    }
        //    bool broken = false;
        //    RecvEvent(string.Format(@"-->Spindle {0} Check Cutter Length Start ", spIndex), (int)EventType.CHECK_CUT);
        //    //移动Z轴到开始检测处
        //    ret = MoveZToBrokenKnifeStartPos(ref err);
        //    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
        //    Thread.Sleep(500);
        //    //检测是否断刀
        //    ret = CutterCheck(ref broken, ref err);
        //    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
        //    if (broken)
        //    {
        //        err = (int)SystemErr.Err_Cutter_Check_Failed;
        //        MyLog.ErrLog(" ERR:" + err);
        //        return false;
        //    }
        //    //移动Z轴到结束检测处
        //    ret = MoveZToBrokenKnifeEndPos(ref err);
        //    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
        //    Thread.Sleep(500);
        //    //检测是否断刀
        //    ret = CutterCheck(ref broken, ref err);
        //    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
        //    if (broken)
        //    {
        //        err = (int)SystemErr.Err_Cutter_Check_Failed;
        //        MyLog.ErrLog(" ERR:" + err);
        //        return false;
        //    }
        //    //向上相对走2mm 判定是否滑刀

        //    ret = SlidingKnife(ref err);
        //    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
        //    Thread.Sleep(500);
        //    broken = true;
        //    ret = CutterCheck(ref broken, ref err);
        //    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
        //    if (!broken)
        //    {
        //        //如果是误判怎么办 多感应一次
        //        Thread.Sleep(500);
        //        broken = true;
        //        ret = CutterCheck(ref broken, ref err);
        //        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
        //        if (!broken)
        //        {
        //            err = (int)SystemErr.Err_Cutter_LenghtCheck_Failed;
        //            MyLog.ErrLog(" ERR:" + err);
        //            return false;
        //        }
        //    }
        //    RecvEvent(string.Format(@"-->Spindle {0} Check Cutter Length End ", spIndex), (int)EventType.CHECK_CUT);
        //    return ret;
        //}

        public bool CheckCutterLength(ref int err)
        {
            bool ret = true;
            if (_systemParam.spindlesType == SpindlesType.Saw)
            {
                return true;
            }
            if (spIndex != 1 && spIndex != 2)
            {
                err = (int)SystemErr.Err_Cutter_Check_Failed;
                MyLog.ErrLog($"CheckCutterLength invalid spIndex={spIndex}");
                return false;
            }

            int nAxis = (spIndex == 2) ? _systemParam.iAxisZ2 : _systemParam.iAxisZ;
            bool broken = false;
            uint ioState = 0;
            float actualZ = 0;

            RecvEvent(string.Format(@"-->Spindle {0} Check Cutter Length Start ", spIndex), (int)EventType.CHECK_CUT);

            // 1. 移动Z轴到开始检测处（若当前已在目标位±0.1mm内则无需重复长距离移动）
            ret = _motion.GetPosition(nAxis, ref actualZ, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            float startTarget = (spIndex == 2) ? _systemParam.BrokenNeedleTestHeightZ2 : _systemParam.BrokenNeedleTestHeightZ;
            if (Math.Abs(actualZ - startTarget) > 0.1f)
            {
                ret = MoveZToBrokenKnifeStartPos(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            Thread.Sleep(500);
            ret = CutterCheckStable(ref broken, ref ioState, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            _motion.GetPosition(nAxis, ref actualZ, ref err);
            RecvEvent($"-->[断刀检测-起点] 主轴{spIndex}, Z轴{nAxis}, 目标={startTarget:F3}, 实测={actualZ:F3}, IO={ioState}, broken={broken}", (int)EventType.INFO_LOG);
            if (broken)
            {
                err = (int)SystemErr.Err_Cutter_Check_Failed;
                MyLog.ErrLog($"CheckCutterLength Start NG: sp={spIndex}, z={actualZ:F3}, io={ioState}, err={err}");
                return false;
            }

            // 2. 移动Z轴到结束检测处（起点位置不变，终点位置结合当前铣刀直径对应刃长差值补偿）
            float baseEndPos, stdDia, curDia, stdBladeLen, curBladeLen, bladeOffset;
            float endTarget = GetCompensatedBrokenKnifeEndPos(out baseEndPos, out stdDia, out curDia, out stdBladeLen, out curBladeLen, out bladeOffset);
            ret = MoveZToBrokenKnifeEndPos(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            Thread.Sleep(500);
            ret = CutterCheckStable(ref broken, ref ioState, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            _motion.GetPosition(nAxis, ref actualZ, ref err);
            RecvEvent($"-->[断刀检测-终点] 主轴{spIndex}, Z轴{nAxis}, 基准={baseEndPos:F3}, 标准Ø{stdDia:F1}({stdBladeLen:F3})/当前Ø{curDia:F1}({curBladeLen:F3}), 目标={endTarget:F3}, 实测={actualZ:F3}, IO={ioState}, broken={broken}", (int)EventType.INFO_LOG);
            if (broken)
            {
                err = (int)SystemErr.Err_Cutter_Check_Failed;
                MyLog.ErrLog($"CheckCutterLength End NG: sp={spIndex}, target={endTarget:F3}, z={actualZ:F3}, io={ioState}, err={err}");
                return false;
            }

            // 3. 向上相对走2mm 判定是否滑刀（要求脱光，即 ioState == 0 / broken == true）
            ret = SlidingKnife(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            Thread.Sleep(500);
            ret = CutterCheckStable(ref broken, ref ioState, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            _motion.GetPosition(nAxis, ref actualZ, ref err);
            float slipTarget = endTarget - 2f;
            RecvEvent($"-->[滑刀检测-首测] 主轴{spIndex}, Z轴{nAxis}, 目标={slipTarget:F3}, 实测={actualZ:F3}, IO={ioState}, broken={broken}", (int)EventType.INFO_LOG);
            if (!broken)
            {
                // 二次稳定确认，排除传感器瞬间抖动/残留粉尘干扰
                Thread.Sleep(500);
                ret = CutterCheckStable(ref broken, ref ioState, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                _motion.GetPosition(nAxis, ref actualZ, ref err);
                RecvEvent($"-->[滑刀检测-复测] 主轴{spIndex}, Z轴{nAxis}, 目标={slipTarget:F3}, 实测={actualZ:F3}, IO={ioState}, broken={broken}", (int)EventType.INFO_LOG);
                if (!broken)
                {
                    err = (int)SystemErr.Err_Cutter_LenghtCheck_Failed;
                    MyLog.ErrLog($"CheckCutterLength Slip NG: sp={spIndex}, target={slipTarget:F3}, actualZ={actualZ:F3}, io={ioState}, err={err}");
                    return false;
                }
            }

            RecvEvent(string.Format(@"-->Spindle {0} Check Cutter Length End ", spIndex), (int)EventType.CHECK_CUT);
            return ret;
        }

        /// <summary>
        /// 断刀/滑刀传感器防抖采样（连续采样 3 次，间隔 30ms，多数表决）
        /// </summary>
        private bool CutterCheckStable(ref bool broken, ref uint lastIoState, ref int err)
        {
            int ioIndex = (spIndex == 2) ? _systemIO.Input.CutterCheck2.index : _systemIO.Input.CutterCheck.index;
            if (ioIndex < 0)
            {
                err = (int)SystemErr.Err_Cutter_Check_Failed;
                MyLog.ErrLog($"CutterCheckStable invalid IO index={ioIndex}, spIndex={spIndex}");
                return false;
            }

            int highCount = 0;
            const int samples = 3;
            for (int i = 0; i < samples; i++)
            {
                uint v = 0;
                if (!_motion.GetInput(ioIndex, ref v, ref err))
                {
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                lastIoState = v;
                if (v == 1) highCount++;
                if (i < samples - 1) Thread.Sleep(30);
            }

            // IO==1 表示传感器感应到刀具（未断刀 -> broken=false）；IO==0 表示未感应到刀具（broken=true）
            broken = (highCount <= samples / 2);
            return true;
        }
        /// <summary>
        /// 判定是否滑刀
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        private bool SlidingKnife(ref int err)
        {
            bool ret = true;
            int nAxis = (spIndex == 2) ? _systemParam.iAxisZ2 : _systemParam.iAxisZ;
            float baseEndPos, stdDia, curDia, stdBladeLen, curBladeLen, bladeOffset;
            float endPos = GetCompensatedBrokenKnifeEndPos(out baseEndPos, out stdDia, out curDia, out stdBladeLen, out curBladeLen, out bladeOffset);
            // 基于补偿后的实际检测终点向上走 2mm 判定是否滑刀
            float pos = endPos - 2f;
            RecvEvent(Lang.F("-->铣刀长度滑刀检测位置:主轴{0} ,Z轴编号{1},位置{2}", spIndex, nAxis, pos.ToString("F3")), (int)EventType.INFO_LOG);
            AxisParameter parameter = new AxisParameter();
            parameter.speed = 5;
            ret = _motion.Move(nAxis, parameter, pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.WaitAxis(nAxis, pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            return ret;
        }

        /// <summary>
        /// 断刀检测
        /// </summary>
        /// <param name="broken"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        private bool CutterCheck(ref bool broken, ref int err)
        {
            bool ret = true;
            broken = false;
            uint iostate = 0;
            if (spIndex == 1)
            {
                ret = _motion.GetInput(_systemIO.Input.CutterCheck.index, ref iostate, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (iostate == 1)
                {
                    broken = false;
                }
                else
                {
                    broken = true;
                }

            }
            else if (spIndex == 2)
            {
                iostate = 0;
                //待添加双主轴对应参数IO 
                ret = _motion.GetInput(_systemIO.Input.CutterCheck2.index, ref iostate, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (iostate == 1)
                {
                    broken = false;
                }
                else
                {
                    broken = true;
                }
            }

            return ret;
        }

        /// <summary>
        /// R轴旋转 只能在0°和 90°两者旋转
        /// </summary>
        /// <param name="value">false-0° true-90° </param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool AxisRRotate(bool value, ref int err)
        {
            dl.Clear();
            dl.Add(("AxisRRotate", "Start"));
            DebugLog.AddLogger(dl, Level.Start);
            if (_systemParam.iAxisR == -1)
            {
                dl.Clear();
                dl.Add(("AxisRRotate", "End"));
                DebugLog.AddLogger(dl, Level.End);
                return true;
            }
            int nAxis = _axisZ;
            if (_systemParam.spindlesType == SpindlesType.Cutter_Saw)
            {
                nAxis = _axisZ2;
            }
            bool ret = true;
            float posX = 0;
            float posR = 0;
            float posZ = 0;

            //先判定是否需要旋转
            float pos = 0;
            //要添加0°补偿值
            if (value)
            {
                pos = 90 + _systemParam.CompensateR;
            }
            else
            {
                pos = 0 + _systemParam.CompensateR;
            }
            ret = _motion.GetPosition(nAxis, ref posZ, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.GetPosition(AxisX, ref posX, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }


            ret = _motion.GetPosition(AxisR, ref posR, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            if (Math.Abs(posR - pos) > 5f)
            {
                if (posZ > 0)
                {
                    //获取当前Z轴
                    ret = MoveZToSafe(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                //判定当前旋转位置是否符合标准
                ret = CheckRRotate(ref err);
                if (!ret)
                {
                    if (err == (int)SystemErr.Err_RotatE_NOT_Safe)
                    {

                        //待添加双主轴判定逻辑 
                        if (posX > _systemParam.RotateSafeXMax)
                        {
                            //在右边
                            ret = _motion.Move(AxisX, _systemParam.RotateSafeXMax, true, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            ret = _motion.WaitAxis(AxisX, _systemParam.RotateSafeXMax, 0.1f, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }
                        else if (posX < _systemParam.RotateSafeXMin)
                        {
                            ret = _motion.Move(AxisX, _systemParam.RotateSafeXMin, true, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            ret = _motion.WaitAxis(AxisX, _systemParam.RotateSafeXMin, 0.1f, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }
                    }
                    else
                    {
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                }
            }
            //ret = MoveZToSafe(ref err);
            //if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            //打开夹紧气缸
            ret = SwitchCylinder(true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.Move(AxisR, pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            ret = _motion.WaitAxis(AxisR, pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            //必须先将X轴在安全Z高度移回初始位置，再下降Z轴至原高度，避免带刀横拖
            ret = _motion.Move(AxisX, posX, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.WaitAxis(AxisX, posX, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            ret = _motion.Move(nAxis, posZ, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.WaitAxis(nAxis, posZ, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            dl.Clear();
            dl.Add(("AxisRRotate", "End"));
            DebugLog.AddLogger(dl, Level.End);
            return ret;
        }

        /// <summary>
        /// R轴旋转 只能在0°和 90°两者旋转
        /// </summary>
        /// <param name="value">false-0° true-90° </param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool AxisRRotateForUI(bool value, ref int err)
         {
            dl.Clear();
            dl.Add(("AxisRRotate", "Start"));
            DebugLog.AddLogger(dl, Level.Start);
            if (_systemParam.iAxisR == -1)
            {
                dl.Clear();
                dl.Add(("AxisRRotate", "End"));
                DebugLog.AddLogger(dl, Level.End);
                return true;
            }
            int nAxis = _axisZ;
            bool ret = true;
            float posX = 0;
            float posR = 0;
            float posZ = 0;

            //先判定是否需要旋转
            float pos = 0;
            //要添加0°补偿值
            if (value)
            {
                pos = 90 + _systemParam.CompensateR;
            }
            else
            {
                pos = 0 + _systemParam.CompensateR;
            }
            ret = _motion.GetPosition(nAxis, ref posZ, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.GetPosition(AxisX, ref posX, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }


            ret = _motion.GetPosition(AxisR, ref posR, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            if (Math.Abs(posR - pos) > 5f)
            {
                if (posZ > 0)
                {
                    //获取当前Z轴
                    ret = MoveZToSafe(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                //判定当前旋转位置是否符合标准
                ret = CheckRRotate(ref err);
                if (!ret)
                {
                    if (err == (int)SystemErr.Err_RotatE_NOT_Safe)
                    {

                        //待添加双主轴判定逻辑 
                        if (posX > _systemParam.RotateSafeXMax)
                        {
                            //在右边
                            ret = _motion.Move(AxisX, _systemParam.RotateSafeXMax, true, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            ret = _motion.WaitAxis(AxisX, _systemParam.RotateSafeXMax, 0.1f, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }
                        else if (posX < _systemParam.RotateSafeXMin)
                        {
                            ret = _motion.Move(AxisX, _systemParam.RotateSafeXMin, true, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            ret = _motion.WaitAxis(AxisX, _systemParam.RotateSafeXMin, 0.1f, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }
                    }
                    else
                    {
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                }
            }
            //ret = MoveToCameraFocalDistance(true, false, ref err);
            //if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            //打开夹紧气缸
            ret = SwitchCylinder(true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.Move(AxisR, pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            ret = _motion.WaitAxis(AxisR, pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            //必须先将X轴在安全Z高度移回初始位置，再下降Z轴至原高度，避免带刀横拖
            ret = _motion.Move(AxisX, posX, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.WaitAxis(AxisX, posX, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            ret = _motion.Move(nAxis, posZ, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.WaitAxis(nAxis, posZ, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            dl.Clear();
            dl.Add(("AxisRRotate", "End"));
            DebugLog.AddLogger(dl, Level.End);
            return ret;
        }
        /// <summary>
        /// R轴旋转指定角度
        /// </summary>
        /// <param name="angle">旋转角度</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool AxisRRotate(float angle, ref int err)
        {
            bool ret = true;
            float posZ = 0;
            float posX = 0;
            float posR = 0;
            //bool allow = false;
            int nAxis = _axisZ;
            if (_systemParam.spindlesType == SpindlesType.Cutter_Saw)
            {
                nAxis = _axisZ2;
            }
            ret = _motion.GetPosition(nAxis, ref posZ, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.GetPosition(AxisX, ref posX, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }


            ret = _motion.GetPosition(AxisR, ref posR, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            if (Math.Abs(angle) > 5f)
            {
                if (posZ > 0)
                {
                    //获取当前Z轴
                    ret = MoveZToSafe(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                //判定当前旋转位置是否符合标准
                ret = CheckRRotate(ref err);
                if (!ret)
                {
                    if (err == (int)SystemErr.Err_RotatE_NOT_Safe)
                    {
                        //allow = true;
                        ret = MoveZToSafe(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        //待添加双主轴判定逻辑 
                        if (posX > _systemParam.RotateSafeXMax)
                        {
                            //在右边
                            ret = _motion.Move(AxisX, _systemParam.RotateSafeXMax, true, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            ret = _motion.WaitAxis(AxisX, _systemParam.RotateSafeXMax, 0.1f, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }
                        else if (posX < _systemParam.RotateSafeXMin)
                        {
                            ret = _motion.Move(AxisX, _systemParam.RotateSafeXMin, true, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            ret = _motion.WaitAxis(AxisX, _systemParam.RotateSafeXMin, 0.1f, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }
                    }
                    else
                    {
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                }
            }

            //ret = MoveZToSafe(ref err);
            //if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            //打开夹紧气缸
            ret = SwitchCylinder(true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.Move(AxisR, posR + angle, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            ret = _motion.WaitAxis(AxisR, posR + angle, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            //必须先将X轴在安全Z高度移回初始位置，再下降Z轴至原高度，避免带刀横拖
            ret = _motion.Move(AxisX, posX, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.WaitAxis(AxisX, posX, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            ret = _motion.Move(nAxis, posZ, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = _motion.WaitAxis(nAxis, posZ, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            //if (allow)
            //{
            //    //X轴回到初始位置
            //    ret = _motion.Move(AxisX, posX, true, ref err);
            //   if (!ret){ MyLog.ErrLog(" ERR:" + err);return false;}
            //    ret = _motion.WaitAxis(AxisX, posX, 0.1f, ref err);
            //   if (!ret){ MyLog.ErrLog(" ERR:" + err);return false;}
            //}

            return ret;
        }

        /// <summary>
        /// 检查R轴是否在安全旋转位置
        /// </summary>
        /// <param name="posZ"></param>
        /// <param name="posX"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool CheckRRotate(ref int err)
        {
            bool ret = true;
            float posX = 0;
            bool allow = false;


            ret = _motion.GetPosition(AxisX, ref posX, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            if (spIndex == 1)
            {
                if (posX >= _systemParam.RotateSafeXMin && posX <= _systemParam.RotateSafeXMax)
                {
                    allow = true;
                }
            }
            else
            {
                //待添加双主轴逻辑
                //if (posZ <= _systemParam.RotateSafeZ && posX >= _systemParam.RotateSafeXMin && posX <= _systemParam.RotateSafeXMax)
                //{
                //    allow = true;
                //}
            }

            if (!allow)
            {
                err = (int)SystemErr.Err_RotatE_NOT_Safe;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            return ret;
        }

        /// <summary>
        /// 切换R轴夹紧气缸状态
        /// </summary>
        /// <param name="value">true 打开夹紧气缸 false 夹紧夹紧气缸 </param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool SwitchCylinder(bool value, ref int err)
        {
            bool ret = true;
            if (value)
            {
                if (_systemIO.Output.RCylinderRelease.enable)
                {
                    ret = _motion.SetOutput(_systemIO.Output.RCylinderRelease.index, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (_systemIO.Output.RCylinderClamping.enable)
                {
                    ret = _motion.SetOutput(_systemIO.Output.RCylinderClamping.index, 0, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            else
            {
                if (_systemIO.Output.RCylinderRelease.enable)
                {
                    ret = _motion.SetOutput(_systemIO.Output.RCylinderRelease.index, 0, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (_systemIO.Output.RCylinderClamping.enable)
                {
                    ret = _motion.SetOutput(_systemIO.Output.RCylinderClamping.index, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            return ret;
        }

        /// <summary>
        /// 根据圆心查找旋转坐标
        /// </summary>
        /// <param name="center">圆心坐标</param>
        /// <param name="ARotate">旋转角度</param>
        /// <param name="before">当前坐标</param>
        /// <returns>旋转后的坐标</returns>
        public PointF RotateAngle(PointF center, double ARotate, PointF before)
        {
            try
            {
                PointF After = new PointF();
                double Rad = 0;
                Rad = ARotate * Math.Acos(-1) / 180;
                After.X = (float)((before.X - center.X) * Math.Cos(Rad) - (before.Y - center.Y) * Math.Sin(Rad) + center.X);
                After.Y = (float)((before.Y - center.Y) * Math.Cos(Rad) + (before.X - center.X) * Math.Sin(Rad) + center.Y);

                return After;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        /// 两点加半径求圆心坐标
        /// </summary> 
        /// <param name="x1">坐标x1</param>
        /// <param name="y1">坐标y1</param>
        /// <param name="x2">坐标x2</param>
        /// <param name="y2">坐标y2</param>
        /// <param name="R">半径</param>
        /// <param name="x">圆心坐标X</param>
        /// <param name="y">圆心坐标Y</param>
        private void CircleCenter(double x1, double y1, double x2, double y2, double R, ref double x, ref double y)
        {
            double c1 = (x2 * x2 - x1 * x1 + y2 * y2 - y1 * y1) / (2 * (x2 - x1));
            double c2 = (y2 - y1) / (x2 - x1);  //斜率
            double A = (c2 * c2 + 1);
            double B = (2 * x1 * c2 - 2 * c1 * c2 - 2 * y1);
            double C = x1 * x1 - 2 * x1 * c1 + c1 * c1 + y1 * y1 - R * R;
            y = (-B + Math.Sqrt(B * B - 4 * A * C)) / (2 * A);
            x = c1 - c2 * y;
        }

        /// <summary>
        /// 计算两点之间的角度
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <returns></returns>
        private float CalculateAngle(PointF start, PointF end)
        {
            double angle = Math.Atan2((start.Y - end.Y), (start.X - end.X));
            double theta = angle * (180 / Math.PI);
            return (float)theta;
        }

        /// <summary>
        /// 计算切割角度及坐标
        /// </summary>
        /// <param name="start">切割起始坐标</param>
        /// <param name="end">切割终止坐标</param>
        /// <param name="typeR">当前切割角度</param>
        /// <param name="angle">旋转角度</param>
        /// <param name="xyPonit">旋转后的坐标差</param>

        private void CalculateCuttingPos(PointF start, PointF end, bool typeR, ref float angle, ref PointF xyPonit)
        {
            //计算切割角度
            float cutAngle = 0;//CalculateAngle(start, end);

            //圆心坐标
            PointF center = new PointF();

            if (typeR)  //90°模式时
            {
                //角度计算方式要修改
                if (cutAngle < 0) cutAngle = cutAngle * -1;
                //换算切割角度
                angle = _systemParam.CompensateCCD_R; //cutAngle +(_systemParam.CompensateCCD_R *-1);
                center.X = start.X;
                center.Y = start.Y + _systemParam.SawDistance;
            }
            else //0° 模式时
            {
                //换算切割角度
                angle = _systemParam.CompensateCCD_R;// _systemParam.CompensateCCD_R + cutAngle-90;
                center.X = start.X - _systemParam.SawDistance;
                center.Y = start.Y;
            }

            //计算旋转后的坐标

            xyPonit = RotateAngle(center, angle, start);


            if (typeR)
            {
                //xyPonit.X = xyPonit.X - start.X  ;
                //xyPonit.Y = xyPonit.Y - start.Y ;
                if (angle < 0)
                {
                    xyPonit.X = start.X - xyPonit.X;
                    xyPonit.Y = start.Y - xyPonit.Y;// + 0.25F;
                }
                else
                {
                    xyPonit.X = start.X - xyPonit.X;
                    xyPonit.Y = xyPonit.Y - start.Y;//+0.25F;// - 0.25F;
                }


            }
            else
            {
                if (angle < 0)
                {
                    xyPonit.X = start.X - xyPonit.X;//- 0.25F;
                    xyPonit.Y = start.Y - xyPonit.Y;
                }
                else
                {
                    xyPonit.X = xyPonit.X - start.X;//- 0.25F;
                    xyPonit.Y = xyPonit.Y - start.Y;
                }
            }
        }

        /// <summary>
        /// 吸尘打开  -暂时只对接铣刀锯片一体机逻辑
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        private bool DustAbsorption(CutterType cutterType, ref int err)
        {
            bool ret = true;
            uint ioValue = 0;

            if (cutterType == CutterType.Milling)
            {
                if (_systemIO.Output.UpVacuum1.enable)
                {
                    ret = _motion.SetOutput(_systemIO.Output.UpVacuum1.index, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (_systemIO.Output.UpVacuum2.enable)
                {
                    ret = _motion.SetOutput(_systemIO.Output.UpVacuum2.index, 0, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (_systemIO.Input.Up_DustCollectorOpen != null && _systemIO.Input.Up_DustCollectorOpen.enable)
                {
                    Thread.Sleep(100);
                    for (int i = 0; i < 20; i++)
                    {
                        if (RunStopFlag)
                        {
                            return true;
                        }
                        if (_systemIO.Input.Up_DustCollectorOpen.enable)
                        {
                            ret = _motion.GetInput(_systemIO.Input.Up_DustCollectorOpen.index, ref ioValue, ref err);
                        }
                        if (ioValue == 1)
                        {
                            break;
                        }
                        else
                        {
                            //报错
                            if (i >= 19)
                            {
                                err = (int)SystemErr.Err_Up_DustCollectorOpen_Left_Alarm;
                                MyLog.ErrLog(" ERR:" + err);
                                return false;
                            }
                        }
                        Thread.Sleep(100);
                    }
                }
            }
            else if (cutterType == CutterType.Saw)
            {
                if (_systemIO.Output.UpVacuum1.enable)
                {
                    ret = _motion.SetOutput(_systemIO.Output.UpVacuum1.index, 0, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (_systemIO.Output.UpVacuum2.enable)
                {
                    ret = _motion.SetOutput(_systemIO.Output.UpVacuum2.index, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (_systemIO.Input.Up_DustCollectorClose != null && _systemIO.Input.Up_DustCollectorClose.enable)
                {
                    Thread.Sleep(100);
                    for (int i = 0; i < 20; i++)
                    {
                        if (RunStopFlag)
                        {
                            return true;
                        }
                        if (_systemIO.Input.Up_DustCollectorClose.enable)
                        {
                            ret = _motion.GetInput(_systemIO.Input.Up_DustCollectorClose.index, ref ioValue, ref err);
                        }
                        if (ioValue == 1)
                        {
                            break;
                        }
                        else
                        {
                            //报错
                            if (i >= 19)
                            {
                                err = (int)SystemErr.Err_Up_DustCollectorOpen_Right_Alarm;
                                MyLog.ErrLog(" ERR:" + err);
                                return false;
                            }
                        }
                        Thread.Sleep(100);
                    }
                }
            }

            return ret;
        }

        /// <summary>
        /// 判断指定数据是否存在
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="columnName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private bool IsValueInDataTable(DataTable dt, string columnName, string value)
        {
            if (dt == null)
            {
                MyLog.ErrLog(" ERR:" + "IsValueInDataTable");
                return false;
            }

            DataRow[] rows = dt.Select($"{columnName} = '{value}'");
            return rows.Length > 0;
        }

        /// <summary>
        /// 将相对路径点换算为绝对 X 坐标（含可选的主轴偏差）
        /// </summary>
        private float CalcAbsolutePathX(PointF relPoint, bool isVision, bool includeSpindleDeviation, PointF deviationXY)
        {
            float absX;
            if (!_systemParam.AlignWithoutCorrect && isVision)
            {
                PointF curPointF = CalibratedCoordinate(relPoint, _sysLRParam.BaseMarkPoint1[MI], _sysLRParam.BaseMarkPoint2[MI], _sysLRParam.CurMarkPoint1, _sysLRParam.CurMarkPoint2);
                absX = curPointF.X;
            }
            else
            {
                absX = _sysLRParam.BaseMarkPoint1[MI].X + relPoint.X;
            }
            if (includeSpindleDeviation)
            {
                absX += deviationXY.X;
            }
            return absX;
        }

        /// <summary>
        /// 计算单条路径行（含 L 型 31+32、U 型 61+62+63 的全部子段以及圆/圆弧极值点）所涉及的最大绝对 X 坐标
        /// </summary>
        private bool TryCalculatePathMaxX(int index, bool includeSpindleDeviation, out float maxX)
        {
            maxX = float.MinValue;
            if (_sysLRParam == null || _sysLRParam.dt == null || index < 0 || index >= _sysLRParam.dt.Rows.Count)
            {
                return false;
            }

            bool isVision = false;
            PointF deviationXY = _systemParam.deviationXY;
            if (_platform.PlatName == 1)
            {
                isVision = _systemParam.LeftVisionParaPosition;
            }
            else if (_platform.PlatName == 2)
            {
                isVision = _systemParam.RightVisionParaPosition;
                deviationXY = _systemParam.deviationXY2;
            }

            try
            {
                int rowType = Convert.ToInt32(_sysLRParam.dt.Rows[index][11].ToString());
                if (rowType == 7)
                {
                    return false;
                }

                // L 型(31) 会连续执行 index + 1(32)，U 型(61) 会连续执行 index + 1(62) 与 index + 2(63)
                int segCount = 1;
                if (rowType == 31 && index + 1 < _sysLRParam.dt.Rows.Count)
                {
                    segCount = 2;
                }
                else if (rowType == 61)
                {
                    if (index + 2 < _sysLRParam.dt.Rows.Count) segCount = 3;
                    else if (index + 1 < _sysLRParam.dt.Rows.Count) segCount = 2;
                }

                for (int offset = 0; offset < segCount; offset++)
                {
                    int rowIdx = index + offset;
                    int segType = Convert.ToInt32(_sysLRParam.dt.Rows[rowIdx][11].ToString());
                    float edgeX = (segType == 1 && includeSpindleDeviation) ? _xEdgeOffset : 0f;
                    float edgeY = (segType == 1 && includeSpindleDeviation) ? _yEdgeOffset : 0f;

                    switch (segType)
                    {
                        case 1:
                        case 31:
                        case 32:
                        case 61:
                        case 62:
                        case 63:
                            {
                                PointF pStart = new PointF(
                                    Convert.ToSingle(_sysLRParam.dt.Rows[rowIdx][3].ToString()) + edgeX,
                                    Convert.ToSingle(_sysLRParam.dt.Rows[rowIdx][4].ToString()) + edgeY);
                                PointF pEnd = new PointF(
                                    Convert.ToSingle(_sysLRParam.dt.Rows[rowIdx][7].ToString()) + edgeX,
                                    Convert.ToSingle(_sysLRParam.dt.Rows[rowIdx][8].ToString()) + edgeY);
                                float x1 = CalcAbsolutePathX(pStart, isVision, includeSpindleDeviation, deviationXY);
                                float x2 = CalcAbsolutePathX(pEnd, isVision, includeSpindleDeviation, deviationXY);
                                if (x1 > maxX) maxX = x1;
                                if (x2 > maxX) maxX = x2;
                            }
                            break;
                        case 2:
                            {
                                PointF p = new PointF(
                                    Convert.ToSingle(_sysLRParam.dt.Rows[rowIdx][3].ToString()),
                                    Convert.ToSingle(_sysLRParam.dt.Rows[rowIdx][4].ToString()));
                                float x = CalcAbsolutePathX(p, isVision, includeSpindleDeviation, deviationXY);
                                if (x > maxX) maxX = x;
                            }
                            break;
                        case 4:
                        case 5:
                            {
                                PointF pt51 = new PointF(
                                    Convert.ToSingle(_sysLRParam.dt.Rows[rowIdx][3].ToString()),
                                    Convert.ToSingle(_sysLRParam.dt.Rows[rowIdx][4].ToString()));
                                PointF pt52 = new PointF(
                                    Convert.ToSingle(_sysLRParam.dt.Rows[rowIdx][5].ToString()),
                                    Convert.ToSingle(_sysLRParam.dt.Rows[rowIdx][6].ToString()));
                                PointF pt53 = new PointF(
                                    Convert.ToSingle(_sysLRParam.dt.Rows[rowIdx][7].ToString()),
                                    Convert.ToSingle(_sysLRParam.dt.Rows[rowIdx][8].ToString()));
                                float cx5, cy5, r5;
                                CalculateCicular(pt51, pt52, pt53, out cx5, out cy5, out r5);

                                PointF[] pts = new PointF[]
                                {
                                    pt51, pt52, pt53,
                                    new PointF(cx5 + r5, cy5),
                                    new PointF(cx5 - r5, cy5),
                                    new PointF(cx5, cy5 + r5),
                                    new PointF(cx5, cy5 - r5)
                                };
                                for (int k = 0; k < pts.Length; k++)
                                {
                                    float x = CalcAbsolutePathX(pts[k], isVision, includeSpindleDeviation, deviationXY);
                                    if (x > maxX) maxX = x;
                                }
                            }
                            break;
                        default:
                            {
                                float rx, ry;
                                if (float.TryParse(_sysLRParam.dt.Rows[rowIdx][3].ToString(), out rx)
                                    && float.TryParse(_sysLRParam.dt.Rows[rowIdx][4].ToString(), out ry))
                                {
                                    float x = CalcAbsolutePathX(new PointF(rx, ry), isVision, includeSpindleDeviation, deviationXY);
                                    if (x > maxX) maxX = x;
                                }
                                if (float.TryParse(_sysLRParam.dt.Rows[rowIdx][7].ToString(), out rx)
                                    && float.TryParse(_sysLRParam.dt.Rows[rowIdx][8].ToString(), out ry))
                                {
                                    float x = CalcAbsolutePathX(new PointF(rx, ry), isVision, includeSpindleDeviation, deviationXY);
                                    if (x > maxX) maxX = x;
                                }
                            }
                            break;
                    }
                }
            }
            catch
            {
                return false;
            }

            return maxX > float.MinValue;
        }

        /// <summary>
        /// 避让计算
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        private bool AvoidanceCal(int index)
        {
            _isAvoidanceNotice = false;
            float maxX;
            if (TryCalculatePathMaxX(index, true, out maxX)
                && DualSpindleAvoidanceCoordinator.IsInInterferenceZone(_platform.PlatName, maxX, _systemParam))
            {
                _isAvoidanceNotice = true;
                return true;
            }
            return false;
        }

        /// <summary>
        /// 更新避让消息
        /// </summary>
        private void UpdateAvoidanceState()
        {
            if (_systemParam.spindlesType == SpindlesType.DoubleCutter)
            {
                if (_isAvoidanceNotice)
                {
                    if (_platform.PlatName == 1)
                    {
                        RecvEvent(_platform.PlatName.ToString(), (int)EventType.L_AVOIDANCE_TRUE);
                    }
                    else
                    {
                        RecvEvent(_platform.PlatName.ToString(), (int)EventType.R_AVOIDANCE_TRUE);
                    }
                }
                else
                {
                    if (_platform.PlatName == 1)
                    {
                        RecvEvent(_platform.PlatName.ToString(), (int)EventType.L_AVOIDANCE_FALSE);
                    }
                    else
                    {
                        RecvEvent(_platform.PlatName.ToString(), (int)EventType.R_AVOIDANCE_FALSE);
                    }
                }
            }
        }

        private bool AvoidanceWork(ref int err)
        {

            dl.Clear();
            dl.Add(("AvoidanceWork", "Start"));
            DebugLog.AddLogger(dl, Level.Start);
            bool ret = true;
            if (_systemParam.spindlesType == SpindlesType.DoubleCutter)
            {
                float pos = 0;
                if (_avoidanceWait)
                {
                    ret = _motion.GetPosition(_axisX, ref pos, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    //判断当前X轴是否在安全避让位之内，退避前必须先抬升Z轴至安全高度
                    if (spIndex == 1) //左边
                    {
                        if (pos >= _systemParam.SafeAvoidanceX)
                        {
                            ret = MoveZToSafe(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            ret = MoveXToSafeby(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            ret = WaitXToSafeby(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }
                    }
                    else //右边
                    {
                        if (pos >= _systemParam.SafeAvoidanceX2)
                        {
                            ret = MoveZToSafe(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            ret = MoveXToSafeby(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            ret = WaitXToSafeby(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }
                    }
                    //添加等待事件 阻塞运行
                    //avoidanceEvent.WaitOne();
                    for (; ; )
                    {
                        if (RunStopFlag || _emerg)
                        {
                            break;
                        }
                        if (!_avoidanceWait)
                        {
                            break;
                        }
                        if (spIndex == 1)
                        {
                            Console.WriteLine("ZUO");
                        }
                        else
                        {
                            Console.WriteLine("YUO");
                        }
                        Thread.Sleep(20);
                    }
                }
                //avoidanceEvent.WaitOne();
            }

            dl.Clear();
            dl.Add(("AvoidanceWork", "End"));
            DebugLog.AddLogger(dl, Level.End);
            return ret;
        }

        /// <summary>
        /// / 检查对方避让状态
        /// </summary>
        /// <param name="yield"></param>
        /// <returns></returns>
        private bool CheckAvoidanceState(ref bool yield)
        {
            yield = false;
            if (_systemParam.spindlesType == SpindlesType.DoubleCutter)
            {
                int err = 0;
                bool isOwner;
                bool ret = DualSpindleAvoidanceCoordinator.EnsureMoveXSafeForOwnedTask(
                    _platform.PlatName, float.MaxValue, _motion, _systemParam, () => RunStopFlag || _emerg, ref err, out isOwner, true);
                if (!ret)
                {
                    MyLog.ErrLog("CheckAvoidanceState ERR:" + err);
                    return false;
                }
                yield = true;
                return true;
            }
            yield = true;
            return true;
        }

        public bool TaskStart(ref int err)
        {
            throw new NotImplementedException();
        }

        public bool TaskCompleted(ref int err)
        {
            throw new NotImplementedException();
        }
    }

}
