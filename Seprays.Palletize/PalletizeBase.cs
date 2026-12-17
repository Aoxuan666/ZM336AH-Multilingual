
using Seprays.Model.Localization;
using Seprays.Core;
using Seprays.Core.Control;
using Seprays.Core.Log;
using Seprays.Model;
using Seprays.Model.Enum;
using Seprays.Motion;
using Seprays.Motion.DeltaMotion;
using Seprays.Platform;
using System;
using System.Collections.Generic; 
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.AccessControl;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace Seprays.Palletize
{
    public class PalletizeBase : IPalletize
    {
        private const string ThisFile = "PalletizeBase";
        #region 属性

        protected string _moduleName = "PalletizeTask";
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
        /// 强制停止
        /// </summary>
        protected bool _focStop = false;

        /// <summary>
        /// 要料状态
        /// </summary>
        protected bool _allow = false;

        /// <summary>
        /// 双移载避让中
        /// </summary>
        private bool _avoidance = false;
        /// <summary>
        /// 入料置料失败
        /// </summary>
        public bool _materialFail = false;

        /// <summary>
        /// 扫码结果
        /// </summary>
        public bool ScanResult { get; set; }
        /// <summary>
        /// 终止标志
        /// </summary>
        public bool RunStopFlag { get; set; }
        /// <summary>
        /// 暂停事件
        /// </summary>
        protected ManualResetEvent pauseEvent = new ManualResetEvent(false);
        /// <summary>
        /// 任务状态
        /// </summary>
        protected TaskState _state = TaskState.IDEL;

        /// <summary>
        /// 中转台状态
        /// </summary>
        protected TransportState _fixState = TransportState.FIX_IDEL;
        /// <summary>
        /// 入料轨道任务状态
        /// </summary>
        protected FeedState _feedTrackState = FeedState.IDEL;

        /// <summary>
        /// 连续入料轨道状态
        /// </summary>
        protected volatile KeepFeedStage _keepFeedStage = KeepFeedStage.EMPTY;
        /// <summary>
        /// 出料轨道任务状态
        /// </summary>
        protected DischargeState _dischargeTrackState = DischargeState.IDEL;

        /// <summary>
        /// 回流轨道任务状态
        /// </summary>
        protected RefluxState _refluxState = RefluxState.IDEL;


        /// <summary>
        /// 入料任务状态
        /// </summary>
        protected PalletizeFeedState _feedState = PalletizeFeedState.IDEL;
        /// <summary>
        /// 出料任务状态
        /// </summary>
        protected PalletizeDischargeState _dischargeState = PalletizeDischargeState.IDEL;

        /// <summary>
        /// 移载信号状态
        /// </summary>
        protected PalletizeSignalState _palletizeState = PalletizeSignalState.IDEL;
        /// <summary>
        /// 平台1状态
        /// </summary>
        protected PlatState _PlatOneState = PlatState.IDEL;
        /// <summary>
        /// 平台2状态
        /// </summary>
        protected PlatState _PlatTwoState = PlatState.IDEL;
        /// <summary>
        /// 移栽模块类型
        /// </summary>
        protected PalletizeType PType = PalletizeType.None;

        protected bool _init = false;
        /// <summary>
        /// 移载入料未完成
        /// </summary>
        protected bool _inMaterial = false;
        /// <summary>
        /// 使能PLC
        /// </summary>
        //protected bool _EnablePLC = false;
        protected float _leftPlatPos = 0;
        protected float _rightPlatPos = 0;
        /// <summary>
        /// 移载MX
        /// </summary>
        protected int _axisMX = -1;
        /// <summary>
        /// 移载MY
        /// </summary>
        protected int _axisMY = -1;
        /// <summary>
        /// 移载MZ
        /// </summary>
        protected int _axisMZ = -1;

        /// <summary>
        /// 移载MX2
        /// </summary>
        protected int _axisMX2 = -1;
        /// <summary>
        /// 移载MZ2
        /// </summary>
        protected int _axisMZ2 = -1;

        /// <summary>
        /// 移载MR
        /// </summary>
        protected int _axisMR = -1;

        /// <summary>
        /// 移载CJ
        /// </summary>
        protected int _axisCJ = -1;

        /// <summary>
        /// 进料调宽轴IW
        /// </summary>
        protected int _axisIY = -1;
        /// <summary>
        /// 进料皮带轴IB
        /// </summary>
        protected int _axisIX = -1;

        /// <summary>
        /// 出料调宽轴OW
        /// </summary>
        protected int _axisOY = -1;
        /// <summary>
        /// 出料平台轴OP
        /// </summary>
        protected int _axisOP = -1;
        /// <summary>
        /// 出料皮带轴OB
        /// </summary>
        protected int _axisOX = -1;

        /// <summary>
        /// 废料皮带轴WA
        /// </summary>
        protected int _axisWX = -1;

        /// <summary>
        /// 已入第二块板
        /// </summary>
        protected bool _feedBoard2;

        /// <summary>
        /// 停止第二块板入料流程
        /// </summary>
        protected bool _StopFeedBoard2;
        /// <summary>
        /// 移载档案
        /// </summary>
        public LRParam _sysLRParam;
        /// <summary>
        /// 运动控制卡
        /// </summary>
        public IZMSeries motion;
        /// <summary>
        /// IO表
        /// </summary>
        public SystemIO _systemIO;
        /// <summary>
        /// 系统档案
        /// </summary>
        public SystemParam _systemParam;

        /// <summary>
        /// 左平台
        /// </summary>
        protected IPlatform _leftPlat;

        /// <summary>
        /// 右平台
        /// </summary>
        protected IPlatform _rightPlat;

        /// <summary>
        /// PLC
        /// </summary>
        public IZMSeries plc;

        //入料取料状态记录
        protected int PlatInCnt = 0;
        //出料取料索引
        protected int platOutIndex = 0;
        //出料摆盘索引
        protected int outIndex = 0;
        //移载吸嘴有料
        protected bool HavePcb = false;
        //废料出料状态
        protected bool waste = false;
        //移栽切割检测NG数
        public int CarrVisionChkNg = 0;
        //出料状态-出料取料未完成但是出料完成 多取单出 或者 多取多出一一对应模式
        protected bool platOutComplete = false;
        /// <summary>
        /// 皮带剩余距离
        /// </summary>
        protected float beltPos = 0;
        protected int[] outVaccum = null;

        /// <summary>
        /// 上下层消息传递机制
        /// </summary>
        public event CroppingPlatEventHandler.RecvIntDataEventHandler RecvEvent;
        /// <summary>
        /// 移栽过程中对应不同数据处理事件-供子类使用
        /// </summary>
        protected virtual void OnRecvEvent(string sType, int flag)
        {
            RecvEvent?.Invoke(sType, flag);
        }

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
        /// 移载点位档案
        /// </summary>
        public virtual LRParam SysLRParam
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
        /// 系统档案
        /// </summary>
        public virtual SystemParam SysParam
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
        /// IO表
        /// </summary>
        public SystemIO SysIO
        {
            set
            {
                _systemIO = value;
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
        /// 摆盘状态
        /// </summary>
        public virtual PalletizeSignalState PalletizeState
        {
            get
            {
                return _palletizeState;
            }
        }
        /// <summary>
        /// 中转治具状态
        /// </summary>
        public virtual TransportState FixState
        {
            get { return _fixState; }
        }


        /// <summary>
        /// 移载入料状态
        /// </summary>
        public PalletizeFeedState FeedTaskState
        {
            get { return _feedState; }
        }

        /// <summary>
        /// 移载出料状态
        /// </summary>
        public PalletizeDischargeState DischargeTaskState
        {
            get { return _dischargeState; }
        }

        /// <summary>
        /// 入料轨道状态
        /// </summary>
        public FeedState FeedTrackState
        {
            get { return _feedTrackState; }
        }
        /// <summary>
        /// 连续入料入料轨道状态
        /// </summary>
        public KeepFeedStage KeepFeedState => _keepFeedStage;
        /// <summary>
        /// 移载出料轨道状态
        /// </summary>
        public DischargeState DischargeTrackState
        {
            get { return _dischargeTrackState; }
        }
        /// <summary>
        /// 回流轨道任务状态
        /// </summary>
        public RefluxState RefluxTrackState
        {
            get { return _refluxState; }
        }


        /// <summary>
        /// 入料吸附有料 --临时逻辑
        /// </summary>
        public virtual bool Material { get { return _inMaterial; } }
        /// <summary>
        /// 移载X轴
        /// </summary>
        public int AxisX
        {
            get { return _axisMX; }
        }
        /// <summary>
        /// 移载Z轴
        /// </summary>
        public int AxisZ
        {
            get { return _axisMZ; }
        }

        /// <summary>
        /// 移载Y轴
        /// </summary>
        public int AxisY
        {
            get { return _axisMY; }
        }
        /// <summary>
        /// 移载R轴
        /// </summary>
        public int AxisR
        {
            get { return _axisMR; }
        }
        /// <summary>
        /// 移载CJ轴
        /// </summary>
        public int AxisCJ
        {
            get { return _axisCJ; }
        }
        /// <summary>
        /// 移载X2轴
        /// </summary>
        public int AxisX2
        {
            get { return _axisMX2; }
        }

        /// <summary>
        /// 移载Z2轴
        /// </summary>
        public int AxisZ2
        {
            get { return _axisMZ2; }
        }

        /// <summary>
        /// 移载IX轴
        /// </summary>
        public int AxisIX
        {
            get { return _axisIX; }
        }

        /// <summary>
        /// 移载IY轴
        /// </summary>
        public int AxisIY
        {
            get { return _axisIY; }
        }
        /// <summary>
        /// 移载OX轴
        /// </summary>
        public int AxisOX
        {
            get { return _axisOX; }
        }
        /// <summary>
        /// 移载OY轴
        /// </summary>
        public int AxisOY
        {
            get { return _axisOY; }
        }

        /// <summary>
        /// 移载OP轴
        /// </summary>
        public int AxisOP
        {
            get { return _axisOP; }
        }

        /// <summary>
        /// 移载WX轴
        /// </summary>
        public int AxisWX
        {
            get { return _axisWX; }
        }

        /// <summary>
        /// 平台1状态
        /// </summary>
        public PlatState PlatformOne
        {
            get
            {
                return _PlatOneState;
            }
        }

        /// <summary>
        /// 平台2状态
        /// </summary>
        public PlatState PlatformTwo
        {
            get
            {
                return _PlatTwoState;
            }
        }

        /// <summary>
        /// 置料检测状态
        /// </summary>
        public bool MaterialState { get; set; }

        #endregion

        protected bool _Buzzer = false;

        private List<(string, string)> dl = new List<(string, string)>();

        /// <summary>
        /// 是否执行停止任务
        /// </summary>
        public virtual bool IsStop { get { return _stop; } }

        /// <summary>
        /// 初始化移载配置
        /// </summary>
        /// <param name="param">移载点位档案</param>
        /// <param name="systemParam">系统档案</param>
        /// <param name="systemIo">系统IO</param>
        /// <param name="series">运动控制卡控制</param>
        /// <param name="PLC">PLC控制</param>
        /// <param name="err">异常代码</param>
        /// <returns></returns>
        public virtual bool Init(LRParam param, SystemParam systemParam, SystemIO systemIo,
                                 IZMSeries series, IZMSeries PLC, IPlatform leftPlat, IPlatform rightPlat, PalletizeType type, ref int err)
        {
            err = 0;
            bool ret = true;
            _sysLRParam = param;
            _systemParam = systemParam;
            _systemIO = systemIo;
            _init = true;
            motion = series;
            plc = PLC;
            _leftPlat = leftPlat;
            _rightPlat = rightPlat;
            PType = type;
            //if(plc != null )     
            //{
            //    _EnablePLC = true;
            //}
            //初始化移栽档案
            InitPalletizeLRParam();

            //使能移载轴
            ret = EnablePalletizeAxis(ref err);

            return ret;
        }

        #region 启动、停止、强制停止、暂停、急停
        /// <summary>
        /// 启动
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool Start(ref int err)
        {

            _emerg = false;
            _pause = false;
            _stop = false;
            _start = true;
            _focStop = false;
            _inMaterial = false;
            _state = TaskState.IDEL;
            _dischargeState = PalletizeDischargeState.IDEL;
            _feedState = PalletizeFeedState.IDEL;
            _dischargeTrackState = DischargeState.IDEL;
            _feedTrackState = FeedState.IDEL;
            _fixState = TransportState.FIX_IDEL;
            _palletizeState = PalletizeSignalState.RUN;
            _PlatOneState = PlatState.IDEL;
            _PlatTwoState = PlatState.IDEL;
            _refluxState = RefluxState.IDEL;
            PlatInCnt = 0;
            platOutIndex = 0;
            outIndex = 0;
            HavePcb = false;
            RunStopFlag = false;
            StopInspectPosPlateDet();
            return true;
        }

        /// <summary>
        /// 停止
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool Stop(ref int err)
        {
            _stop = true;
            _palletizeState = PalletizeSignalState.PCB_TASK_CLEAN;
            //bool value = false;
            //开始清料
            bool ret = Cleaning(ref err);

            if (_pause || _emerg) //如果是暂停状态 开启强制退出逻辑
            {
                ret = ForceStop(ref err);
            }
            return ret;
        }

        /// <summary>
        /// 暂停、恢复暂停
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool SwitchPause(bool value, ref int err)
        {
            bool ret = true;
            //判断当前要料信号状态
            uint io = 0;
            if (value)
            {
                ret = motion.GetOutput(_systemIO.Output.FeedAllowance.index, ref io, ref err);
                if (io == 1)
                {
                    _allow = true;
                }
                else
                {
                    _allow = false;
                }
                _pause = true;

                //关闭上游信号
                FeedAllowance(false, ref err);
                pauseEvent.Reset();
            }
            else
            {
                _pause = false;
                if (_start && _allow)
                {
                    //打开上游信号
                    FeedAllowance(true, ref err);
                }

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
            _emerg = value;
            _start = false;

            //FeedAllowance(false, ref err);
            //StopInspectPosPlateDet();
            if (value)
            {
                StopInspectPosPlateDet();
                _pause = false;
                pauseEvent.Set(); // 防止暂停时急停导致工作线程永久卡死
            }

            FeedAllowance(false, ref err);
            return true;
        }
        /// <summary>
        /// 强制停止
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool ForceStop(ref int err)
        {
            bool ret = true;
            _start = false;
            _focStop = true;
            _stop = true;
            RunStopFlag = true;
            StopInspectPosPlateDet(); // 提前停止，防止下面 IO 失败提前 return 跳过 L764
            _pause = false;
            pauseEvent.Set();
            //开启真空检测
            bool exist = false;
            uint ioValue = 0;
            ret = SwitchPalletizeIn(true, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = SwitchPalletizeOut(true, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            //获取真空编号 
            for (int i = 0; i < 5; i++) //临时写 默认是5组真空
            {
                ioValue = 0;
                if (i > _systemParam.VacuumGroupQty) continue;
                ret = CheckVacuum(i, ref ioValue, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (ioValue != 0) //代表有料
                {
                    exist = true;
                    break;
                }
            }

            for (int i = 0; i < 5; i++) //临时写 默认是5组真空
            {
                ioValue = 0;
                if (i > _systemParam.OutVacuumGroupQty) continue;
                ret = CheckVacuum(i, ref ioValue, ref err, true);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (ioValue != 0) //代表有料
                {
                    exist = true;
                    break;
                }
            }



            if (exist)
            {
                //if (!_systemParam.TestMode && !_emerg)
                //{
                //    motion.Move(_systemParam.iAxisMZ, 0, true, ref err);
                //    motion.WaitAxis(_systemParam.iAxisMZ, 0, 0.1f, ref err);
                //    MessageWindow.ShowDialog("移载吸附有料，请先手工清料。", MessageButton.Yes);
                //    MyLog.TLog(ThisFile, "ForceStop", err, "移载吸附有料，请先手工清料。 " );
                //    goto START;
                //}
            }
            if (!exist || _systemParam.TestMode)
            {
                //关闭所有的真空
                ret = CloseVacuum(ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            //关闭上游信号
            FeedAllowance(false, ref err);
            _stop = false;
            _start = false;
            _focStop = false;
            _palletizeState = PalletizeSignalState.PCB_TASK_CLEAN_COMPLETED;
            return true;
        }
        /// <summary>
        /// 通知PLC开始清料
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool Cleaning(ref int err)
        {
            bool ret = true;

            //关闭入料允许
            ret = FeedAllowance(false, ref err);
            return ret;
        }

        /// <summary>
        /// 清料完成
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool CleaningCompleted(ref int err)
        {
            _stop = false;
            _palletizeState = PalletizeSignalState.PCB_TASK_CLEAN_COMPLETED;

            return true;
        }
        #endregion


        #region 回零操作
        /// <summary>
        /// 回零前真空检测
        /// </summary>
        /// <returns></returns>
        protected virtual bool VacuumHomeCheck(ref int err)
        {
            bool ret = true;
            uint io = 0;
            err = 0;
            if (_systemIO.Input.TakeBoard.enable)
            {
                ret = motion.GetInput(_systemIO.Input.TakeBoard.index, ref io, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (io == 1)
                {
                    err = (int)SystemErr.Err_Palletize_VacuumFeeding_Failed;// 入料取板真空吸附有料，请先手动取板。
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            if (_systemIO.Input.TakePcb1.enable)
            {
                ret = motion.GetInput(_systemIO.Input.TakePcb1.index, ref io, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (io == 1)
                {
                    err = (int)SystemErr.Err_Palletize_VacuumFeeding_Failed;// 入料取板真空吸附有料，请先手动取板。
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            if (_systemIO.Input.TakePcb2.enable)
            {
                ret = motion.GetInput(_systemIO.Input.TakePcb2.index, ref io, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (io == 1)
                {
                    err = (int)SystemErr.Err_Palletize_VacuumFeeding_Failed;// 入料取板真空吸附有料，请先手动取板。
                    return false;
                }
            }
            if (_systemIO.Input.TakePcb3.enable)
            {
                ret = motion.GetInput(_systemIO.Input.TakePcb3.index, ref io, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (io == 1)
                {
                    err = (int)SystemErr.Err_Palletize_VacuumFeeding_Failed;// 入料取板真空吸附有料，请先手动取板。
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            if (_systemIO.Input.TakePcb4.enable)
            {
                ret = motion.GetInput(_systemIO.Input.TakePcb4.index, ref io, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (io == 1)
                {
                    err = (int)SystemErr.Err_Palletize_VacuumFeeding_Failed;// 入料取板真空吸附有料，请先手动取板。
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }

            if (_systemIO.Input.PushPcb1.enable)
            {
                ret = motion.GetInput(_systemIO.Input.PushPcb1.index, ref io, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (io == 1)
                {
                    err = (int)SystemErr.Err_Palletize_VacuumPush_Failed;// 出料取板真空吸附有料，请先手动取板。
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            if (_systemIO.Input.PushPcb2.enable)
            {
                ret = motion.GetInput(_systemIO.Input.PushPcb2.index, ref io, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (io == 1)
                {
                    err = (int)SystemErr.Err_Palletize_VacuumPush_Failed;// 出料取板真空吸附有料，请先手动取板。
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            if (_systemIO.Input.PushPcb3.enable)
            {
                ret = motion.GetInput(_systemIO.Input.PushPcb3.index, ref io, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (io == 1)
                {
                    err = (int)SystemErr.Err_Palletize_VacuumPush_Failed;// 出料取板真空吸附有料，请先手动取板。
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            if (_systemIO.Input.PushPcb4.enable)
            {
                ret = motion.GetInput(_systemIO.Input.PushPcb4.index, ref io, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (io == 1)
                {
                    err = (int)SystemErr.Err_Palletize_VacuumPush_Failed;// 出料取板真空吸附有料，请先手动取板。
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }

            return ret;
        }
        /// <summary>
        /// 进出料回零信号检测
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool InOutTrackCheck(bool inTrack, ref int err)
        {
            bool ret = true;
            uint io = 0;
            err = 0;

            if (inTrack)
            {
                if (_systemIO.Input.FeedingTrackInIo.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.FeedingTrackInIo.index, ref io, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (io == 1)
                    {
                        err = (int)SystemErr.Err_Palletize_InTrack_Failed;// 出料取板真空吸附有料，请先手动取板。
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                }
                if (_systemIO.Input.FeedingTrackInIo2.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.FeedingTrackInIo2.index, ref io, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (io == 1)
                    {
                        err = (int)SystemErr.Err_Palletize_InTrack_Failed;// 出料取板真空吸附有料，请先手动取板。
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                }
                //1#
                if (_systemIO.Input.FeedingTrackOutIo.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.FeedingTrackOutIo.index, ref io, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (io == 1)
                    {
                        err = (int)SystemErr.Err_Palletize_InTrack_Failed;// 出料取板真空吸附有料，请先手动取板。
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                }
                //2#
                if (_systemIO.Input.FeedingTrackOutIo2.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.FeedingTrackOutIo2.index, ref io, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (io == 1)
                    {
                        err = (int)SystemErr.Err_Palletize_InTrack_Failed;// 出料取板真空吸附有料，请先手动取板。
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                }
                //3#
                if (_systemIO.Input.FeedingTrackOutIo3.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.FeedingTrackOutIo3.index, ref io, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (io == 1)
                    {
                        err = (int)SystemErr.Err_Palletize_InTrack_Failed;// 出料取板真空吸附有料，请先手动取板。
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                }


                if (_systemIO.Input.FeedingTrackOutIoDoubleIn.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.FeedingTrackOutIoDoubleIn.index, ref io, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (io == 1)
                    {
                        err = (int)SystemErr.Err_Palletize_InTrack_Failed;// 出料取板真空吸附有料，请先手动取板。
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                }
            }
            else
            {
                //出料
                if (_systemIO.Input.OutTrackInIo2.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.OutTrackInIo2.index, ref io, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (io == 1)
                    {
                        err = (int)SystemErr.Err_Palletize_OutTrack_Failed;// 出料取板真空吸附有料，请先手动取板。
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                }

                if (_systemIO.Input.OutTrackInIo.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.OutTrackInIo.index, ref io, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (io == 1)
                    {
                        err = (int)SystemErr.Err_Palletize_OutTrack_Failed;// 出料取板真空吸附有料，请先手动取板。
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                }


                if (_systemIO.Input.OutTrackOutIo.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.OutTrackOutIo.index, ref io, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (io == 1)
                    {
                        err = (int)SystemErr.Err_Palletize_OutTrack_Failed;// 出料取板真空吸附有料，请先手动取板。
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                }


                if (_systemIO.Input.OutTrackOutIo2.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.OutTrackOutIo2.index, ref io, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (io == 1)
                    {
                        err = (int)SystemErr.Err_Palletize_OutTrack_Failed;// 出料取板真空吸附有料，请先手动取板。
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                }


                //出料轨道中间检测反射光电1
                if (_systemIO.Input.Track_Central_Dete1.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.Track_Central_Dete1.index, ref io, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (io == 1)
                    {
                        err = (int)SystemErr.Err_Palletize_OutTrack_Failed;// 出料取板真空吸附有料，请先手动取板。
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                }
                //出料轨道中间检测反射光电2
                if (_systemIO.Input.Track_Central_Dete2.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.Track_Central_Dete2.index, ref io, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (io == 1)
                    {
                        err = (int)SystemErr.Err_Palletize_OutTrack_Failed;// 出料取板真空吸附有料，请先手动取板。
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                }

                //出料轨道中间检测反射光电3
                if (_systemIO.Input.Track_Central_Dete3.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.Track_Central_Dete3.index, ref io, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (io == 1)
                    {
                        err = (int)SystemErr.Err_Palletize_OutTrack_Failed;// 出料取板真空吸附有料，请先手动取板。
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                }


            }


            return ret;
        }

        /// <summary>
        /// 入料轨道回零前检测
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        private bool InTrackCheck(ref int err)
        {
            bool ret = true;
            //入料轨道顶板气缸要下降
            if (_systemIO.Output.PCB_IN_cylinder.enable)
            {
                ret = motion.SetOutput(_systemIO.Output.PCB_IN_cylinder.index, 0, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            //入料轨道阻挡气缸要上升
            ret = SetFeedBlockingCylinderState(true,ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = motion.SetPosition(AxisIX, 0, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = motion.Move(AxisIX, _systemParam.TransportLength_IX, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            return ret;
        }
        /// <summary>
        /// 入料轨道回零前检测等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        private bool InTrackCheckWait(ref int err)
        {
            bool ret = true;

            ret = motion.WaitAxis(AxisIX, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = motion.SetPosition(AxisIX, 0, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            return ret;
        }

        /// <summary>
        /// 出料料轨道回零前检测
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        private bool OutTrackCheck(ref int err)
        {
            bool ret = true;

            if (AxisOX != -1)
            {
                ret = motion.SetPosition(AxisOX, 0, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = motion.Move(AxisOX, _systemParam.TransportLength_OX, false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                uint io = 0;
                bool isStop = false;
                //检测信号 
                for (; ; )
                {
                    if (RunStopFlag)
                    {
                        return true;
                    }
                    if (_systemIO.Input.OutTrackOutIo.enable)
                    {
                        ret = motion.GetInput(_systemIO.Input.OutTrackOutIo.index, ref io, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        if (io == 1)
                        {
                            motion.Stop(AxisOX, ref err, 2);
                            return true;
                        }
                    }

                    if (_systemIO.Input.OutTrackOutIo2.enable)
                    {
                        ret = motion.GetInput(_systemIO.Input.OutTrackOutIo2.index, ref io, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        if (io == 1)
                        {
                            motion.Stop(AxisOX, ref err, 2);
                            return true;
                        }
                    }



                    if (_systemIO.Input.Track_Central_Dete1.enable)
                    {
                        ret = motion.GetInput(_systemIO.Input.Track_Central_Dete1.index, ref io, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        if (io == 1)
                        {
                            motion.Stop(AxisOX, ref err, 2);
                            return true;
                        }
                    }

                    if (_systemIO.Input.Track_Central_Dete2.enable)
                    {
                        ret = motion.GetInput(_systemIO.Input.Track_Central_Dete2.index, ref io, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        if (io == 1)
                        {
                            motion.Stop(AxisOX, ref err, 2);
                            return true;
                        }
                    }
                    if (_systemIO.Input.Track_Central_Dete3.enable)
                    {
                        ret = motion.GetInput(_systemIO.Input.Track_Central_Dete3.index, ref io, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        if (io == 1)
                        {
                            motion.Stop(AxisOX, ref err, 2);
                            return true;
                        }
                    }
                    motion.IsStop(AxisOX, ref isStop, ref err);
                    if (isStop) return true;
                    Thread.Sleep(20);
                }
            }
            return ret;
        }

        /// <summary>
        /// 出料料轨道入口感应器信号是否有，true 有
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool OutTrackInCheck(ref int err)
        {
            uint io = 0;bool ret = false;
            if (_systemIO.Input.OutTrackOutIo.enable)
            {
                ret = motion.GetInput(_systemIO.Input.OutTrackInIo.index, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (io == 1)
                {
                 
                    return true;
                }
            }

            if (_systemIO.Input.OutTrackOutIo2.enable)
            {
                ret = motion.GetInput(_systemIO.Input.OutTrackInIo2.index, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (io == 1)
                {
                  
                    return true;
                }
            }


            if (_systemIO.Input.Track_Central_Dete1.enable)
            {
                ret = motion.GetInput(_systemIO.Input.Track_Central_Dete1.index, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (io == 1)
                {

                    return true;
                }
            }
            if (_systemIO.Input.Track_Central_Dete2.enable)
            {
                ret = motion.GetInput(_systemIO.Input.Track_Central_Dete2.index, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (io == 1)
                {

                    return true;
                }
            }
            if (_systemIO.Input.Track_Central_Dete3.enable)
            {
                ret = motion.GetInput(_systemIO.Input.Track_Central_Dete3.index, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (io == 1)
                {

                    return true;
                }
            }



            return false;


        }
        
        /// <summary>
        /// 复位时复位上下游信号
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool ResetSignal(ref int err)
        {
            bool ret = true;
            //关闭上游要料信号
            if (_systemIO.Output.FeedAllowance.enable)
            {
                ret = motion.SetOutput(_systemIO.Output.FeedAllowance.index, 0, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            //关闭出料通知1
            if (_systemIO.Output.PushOut1.enable)
            {
                ret = motion.SetOutput(_systemIO.Output.PushOut1.index, 0, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            //关闭推入通知1
            if (_systemIO.Output.PushIn1.enable)
            {
                ret = motion.SetOutput(_systemIO.Output.PushIn1.index, 0, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            //关闭出料通知1
            if (_systemIO.Output.PushOut2.enable)
            {
                ret = motion.SetOutput(_systemIO.Output.PushOut2.index, 0, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            //关闭推入通知1
            if (_systemIO.Output.PushIn2.enable)
            {
                ret = motion.SetOutput(_systemIO.Output.PushIn2.index, 0, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }

            //关闭回流轨道入料通知
            if (_systemIO.Output.RefluxAllowance.enable)
            {
                ret = motion.SetOutput(_systemIO.Output.RefluxAllowance.index, 0, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            return ret;
        }
        /// <summary>
        ///移载相关回零检查
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool HomeCheck(ref int err)
        {
            bool ret = true;
            err = 0;
            if (!_start)
            {
                //复位信号
                ret =ResetSignal( ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = ZAxisHomeFun(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = Z2AxisHomeFun(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = ZAxisHomeWait(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = Z2AxisHomeWait(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            else
            {
                ret = motion.Move(AxisZ, 0, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (AxisZ2 != -1)
                {
                    ret = motion.Move(AxisZ2, 0, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    ret = motion.WaitAxis(AxisZ2, 0, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                ret = motion.WaitAxis(AxisZ, 0, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            }
            if (!CheckNgTray(ref err))
            {
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            ret = SwitchPalletizeIn(true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = SwitchPalletizeOut(true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = InTrackCheck(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = OutTrackCheck(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = SwitchCylinderDischarge(false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            return ret;
        }
        /// <summary>
        /// 回零前检查等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool HomeCheckWait(ref int err)
        {
            bool ret = true;
            ret = InTrackCheckWait(ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            ret = VacuumHomeCheck(ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = InOutTrackCheck(true, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = InOutTrackCheck(false, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = CloseVacuum(ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            return ret;
        }
        /// <summary>
        /// 模块回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool ModuleHome(ref int err)
        {
            bool ret = true;
            ret = IYAxisHomeFun(ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = OYAxisHomeFun(ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = XAxisHomeFun(ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = X2AxisHomeFun(ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = YAxisHomeFun(ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = IXAxisHomeFun(ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = OXAxisHomeFun(ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = WXAxisHomeFun(ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = OPAxisHomeFun(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            //ret = RAxisHomeFun(ref err);
            //if (!ret) return false;
            return ret;
        }
        /// <summary>
        /// 模块回零等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool ModuleHomeWait(ref int err)
        {
            bool ret = true;
            ret = IYAxisHomeWait(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = OYAxisHomeWait(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = XAxisHomeWait(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = X2AxisHomeWait(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = YAxisHomeWait(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = IXAxisHomeWait(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = OXAxisHomeWait(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = WXAxisHomeWait(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = OPAxisHomeWait(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            //ret = RAxisHomeFun(ref err);
            //if (!ret) return false;
            //ret = RAxisHomeWait(ref err);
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
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            if (AxisZ != -1)
            {
                ret = motion.Home(AxisZ, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_MZ_Failed;
                    MyLog.ErrLog(" ERR:" + err);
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
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            if (AxisZ != -1)
            {
                ret = motion.HomeWaitAxis(AxisZ, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_MZ_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// R轴回零  上层调用回零逻辑时一定要先回零MX和MY轴
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool RAxisHomeFun(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            if (AxisR != -1)
            {
                ret = motion.Home(AxisR, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_R_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// R轴回零等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool RAxisHomeWait(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            if (AxisR != -1)
            {
                ret = motion.HomeWaitAxis(AxisR, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_R_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }

        /// <summary>
        /// CJ轴回零  上层调用回零逻辑时一定要先回零MX和MY轴
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool CJAxisHomeFun(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            if (AxisCJ != -1)
            {
                ret = motion.Home(AxisCJ, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_CJ_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// CJ轴回零等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool CJAxisHomeWait(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            if (AxisCJ != -1)
            {
                ret = motion.HomeWaitAxis(AxisCJ, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_CJ_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// 移载X轴回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool XAxisHomeFun(ref int err)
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
                ret = motion.Home(AxisX, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_MX_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// 移载X轴回零等待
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
                ret = motion.HomeWaitAxis(AxisX, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_MX_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }

        /// <summary>
        /// 移载Y轴回零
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
            if (AxisY != -1)
            {
                ret = motion.Home(AxisY, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_MY_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }

        /// <summary>
        /// 移载Y轴回零等待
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
            if (AxisY != -1)
            {
                ret = motion.HomeWaitAxis(AxisY, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_MY_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// 入料拉带轴回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool IXAxisHomeFun(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            if (AxisIX != -1)
            {
                ret = motion.SetPosition(AxisIX, 0, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_IX_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                if (_systemParam.iAxisIX2 != -1)
                {
                    ret = motion.SetPosition(_systemParam.iAxisIX2, 0, ref err);
                    if (!ret)
                    {
                        err = (int)SystemErr.Err_Palletize_IX_Failed;
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                }
            }
            return ret;
        }
        /// <summary>
        /// 入料拉带轴回零等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool IXAxisHomeWait(ref int err)
        {
            return true;
        }
        /// <summary>
        /// 入料调宽轴回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool IYAxisHomeFun(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            if (AxisIY != -1)
            {
                ret = motion.Home(AxisIY, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_IY_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;

                }
            }
            return ret;
        }
        /// <summary>
        ///入料调宽轴回零等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool IYAxisHomeWait(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            if (AxisIY != -1)
            {
                ret = motion.HomeWaitAxis(AxisIY, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_IY_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// 移载Z2轴回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool Z2AxisHomeFun(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            if (AxisZ2 != -1)
            {
                ret = motion.Home(AxisZ2, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_MZ2_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// 移载Z2轴回零等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool Z2AxisHomeWait(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            if (AxisZ2 != -1)
            {
                ret = motion.HomeWaitAxis(AxisZ2, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_MZ2_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// 移载X2轴回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool X2AxisHomeFun(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            if (AxisX2 != -1)
            {
                ret = motion.Home(AxisX2, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_MX2_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// 移载X2轴回零等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool X2AxisHomeWait(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            if (AxisX2 != -1)
            {
                ret = motion.HomeWaitAxis(AxisX2, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_MX2_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// 出料皮带回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool OXAxisHomeFun(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            if (AxisOX != -1)
            {
                ret = motion.SetPosition(AxisOX, 0, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_OX_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// 出料皮带轴回零等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool OXAxisHomeWait(ref int err)
        {
            return true;
        }
        /// <summary>
        /// 出料调宽轴回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool OYAxisHomeFun(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            if (AxisOY != -1)
            {
                ret = motion.Home(AxisOY, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_OY_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// 出料调宽轴回零等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool OYAxisHomeWait(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            if (AxisOY != -1)
            {
                ret = motion.HomeWaitAxis(AxisOY, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_OY_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }

        /// <summary>
        /// 出料平台轴回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool OPAxisHomeFun(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            if (AxisOP != -1)
            {
                ret = motion.Home(AxisOP, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_OY_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// 出料平台轴回零等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool OPAxisHomeWait(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            if (AxisOP != -1)
            {
                ret = motion.HomeWaitAxis(AxisOP, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_OY_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// 废料皮带轴回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool WXAxisHomeFun(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            if (AxisWX != -1)
            {
                ret = motion.SetPosition(AxisWX, 0, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_WX_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }

        /// <summary>
        /// 废料皮带轴回零等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool WXAxisHomeWait(ref int err)
        {
            return true;
        }

        /// <summary>
        /// 移栽R轴安全回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool RAxisSafeHome(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool isResetX = false, isResetY = false;
            float posX = 0f, posY = 0f;
            // 获取X轴位置
            if (!motion.GetPosition(_systemParam.iAxisMX, ref posX, ref err))
            {
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            // 当前X轴位置小于负限位,运动到负限位 + 5
            if (posX < _systemParam.WorkPos_MX)
            {
                if (!motion.Move(_systemParam.iAxisMX, _systemParam.WorkPos_MX + 5, true, ref err))
                {
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                if (!motion.WaitAxis(_systemParam.iAxisMX, _systemParam.WorkPos_MX + 5, 0.1f, ref err))
                {
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                isResetX = true;
            }
            // 当前X轴位置小于旋转正限位,运动到旋转正限位 - 5
            if (posX > _systemParam.SafeRevolve_MX)
            {
                if (!motion.Move(_systemParam.iAxisMX, _systemParam.SafeRevolve_MX - 5, true, ref err))
                {
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                if (!motion.WaitAxis(_systemParam.iAxisMX, _systemParam.SafeRevolve_MX - 5, 0.1f, ref err))
                {
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                isResetX = true;
            }
            // 获取Y轴位置，获取Z轴位置
            if (!motion.GetPosition(_systemParam.iAxisMY, ref posY, ref err))
            {
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            // 当前Y轴位置小于负限位,运动到负限位 + 5
            if (posY < _systemParam.WorkPos_MY)
            {
                if (!motion.Move(_systemParam.iAxisMY, _systemParam.WorkPos_MY + 5, true, ref err))
                {
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                if (!motion.WaitAxis(_systemParam.iAxisMY, _systemParam.WorkPos_MY + 5,0.1f, ref err))
                {
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                isResetY = true;
            }
            // 当前Y轴位置小于旋转正限位,运动到旋转正限位 - 5
            if (posY > _systemParam.SafeRevolve_MY)
            {
                if (!motion.Move(_systemParam.iAxisMY, _systemParam.SafeRevolve_MY - 5, true, ref err))
                {
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                if (!motion.WaitAxis(_systemParam.iAxisMY, _systemParam.SafeRevolve_MY - 5,0.1f, ref err))
                {
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                isResetY = true;
            }
            if (!motion.Home(_systemParam.iAxisMR, ref err))
            {
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            if (!motion.HomeWaitAxis(_systemParam.iAxisMR, ref err))
            {
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            // 将X、Y运动回原来的位置
            if (isResetX)
            {
                if (!motion.Move(_systemParam.iAxisMX, posX, true, ref err))
                {
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            if (isResetY)
            {
                if (!motion.Move(_systemParam.iAxisMY, posY, true, ref err))
                {
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            if (isResetX)
            {
                if (!motion.WaitAxis(_systemParam.iAxisMX, ref err))
                {
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            if (isResetY)
            {
                if (!motion.WaitAxis(_systemParam.iAxisMY, ref err))
                {
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return true;
        }




        /// <summary>
        /// 移载PLC轴回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool PLCHomeFun(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            //if (_EnablePLC)
            //{
            //START:
            //    err = 0;
            //    bool ret = true;
            //    //检测是否有板
            //    List<int> value = new List<int>();
            //    plc.GetInMulti(_systemIO.Input.FeedingTrackInIo.index, _systemIO.Input.FeedingTrackOutIo.index, out value, ref err);
            //    if (value[0] == 1)
            //    {
            //        //打开轨道 
            //        LeanAgainst(_systemParam.iAxisIY, false, ref err);
            //        RecvEvent?.Invoke("打开报警", (int)PalletizeEventType.OPEN_BUZZER);
            //        MessageWindow.ShowDialog("入料轨道入口检测有板，请先取板！", MessageButton.Yes);

            //       RecvEvent?.Invoke( "关闭报警",(int)PalletizeEventType.CLOSE_BUZZER);
            //        goto START;
            //    }

            //    if (value[1] == 1)
            //    {
            //        LeanAgainst(_systemParam.iAxisIY, false, ref err);
            //        RecvEvent?.Invoke("打开报警", (int)PalletizeEventType.OPEN_BUZZER);
            //        MessageWindow.ShowDialog("入料轨道出口检测有板，请先取板！", MessageButton.Yes);
            //        RecvEvent?.Invoke( "关闭报警",(int)PalletizeEventType.CLOSE_BUZZER);
            //        goto START;
            //    }

            //    if (value[2] == 1)
            //    {
            //        LeanAgainst(_systemParam.iAxisOY, false, ref err);
            //        RecvEvent?.Invoke("打开报警", (int)PalletizeEventType.OPEN_BUZZER);
            //        MessageWindow.ShowDialog("出料轨道入口检测有板，请先取板！", MessageButton.Yes);
            //        RecvEvent?.Invoke( "关闭报警",(int)PalletizeEventType.CLOSE_BUZZER);
            //        goto START;
            //    }

            //    if (value[3] == 1)
            //    {
            //        LeanAgainst(_systemParam.iAxisOY, false, ref err);
            //        RecvEvent?.Invoke("打开报警", (int)PalletizeEventType.OPEN_BUZZER);
            //        MessageWindow.ShowDialog("出料轨道出口检测有板，请先取板！", MessageButton.Yes);
            //        RecvEvent?.Invoke( "关闭报警",(int)PalletizeEventType.CLOSE_BUZZER);
            //        goto START;
            //    }

            //    plc.SetOutput(_systemIO.Output.ClearAlarm_PLC.index, 1, ref err); //plc 报警清除
            //    Thread.Sleep(50);
            //    ret = plc.SetOutput(_systemIO.Output.Reset_PLC.index, 1, ref err); //plc 轴复位
            //    return ret;
            //}
            return true;
        }

        /// <summary>
        /// 移载PLC轴回零等待   --待添加超时处理
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool PLCHomeWait(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            //if (_EnablePLC)
            //{
            //    bool ret = true;
            //    for (; ; )
            //    {
            //        //读取急停信号
            //        //读取报警信号
            //        //读取复位完成信号

            //        List<int> value = new List<int>();
            //        plc.GetInMulti(_systemIO.Input.HomeComplete_PLC.index, _systemIO.Input.HomeComplete_PLC.index, out value, ref err);

            //        if (value != null && value.Count > 4)
            //        {
            //            if (value[2] == 1)
            //                break;
            //            if (value[7] == 1)//急停
            //                break;
            //        }
            //        else
            //        {
            //            break;
            //        }
            //        if (_emerg)
            //        {
            //            ret = false;
            //            break;
            //        }
            //        if (_pause)
            //        {
            //            ret = false;
            //            break;
            //        }
            //        Thread.Sleep(5);
            //    }
            //    return ret;
            //}
            return true;
        }
        #endregion
        #region 待机位操作

        /// <summary>
        /// 模块回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool ModuleSafe(ref int err)
        {
            bool ret = true;
            err = 0;
            ret = IYAxisSafeFun(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = OYAxisSafeFun(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = XAxisSafeFun(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = X2AxisSafeFun(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = YAxisSafeFun(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = IXAxisSafeFun(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = OXAxisSafeFun(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = WXAxisSafeFun(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = OPAxisSafeFun(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            //ret = RAxisSafeFun(ref err);
            //if (!ret) return false;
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
            ret = IYAxisSafeWait(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = OYAxisSafeWait(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = XAxisSafeWait(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = X2AxisSafeWait(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = YAxisSafeWait(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = IXAxisSafeWait(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = OXAxisSafeWait(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = WXAxisSafeWait(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = OPAxisSafeWait(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            ret = RAxisHomeFun(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = RAxisHomeWait(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = CJAxisHomeFun(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = CJAxisHomeWait(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            return ret;
        }


        /// <summary>
        /// R轴运动到待机位  
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool RAxisSafeFun(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            err = 0;
            if (AxisR != -1)
            {
                ret = motion.Move(AxisR, _systemParam.PcbInPos_MR, true, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_RSafe_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// R轴运动到待机位等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool RAxisSafeWait(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            err = 0;
            if (AxisR != -1)
            {
                ret = motion.WaitAxis(AxisR, _systemParam.PcbInPos_MR, 0.1f, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_RSafe_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }

        /// <summary>
        /// CJ轴运动到待机位  
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool CJAxisSafeFun(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            err = 0;
            if (AxisCJ != -1)
            {
                ret = motion.Move(AxisCJ, _systemParam.PcbInPos_CJ, true, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_CJSafe_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// CJ轴运动到待机位等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool CJAxisSafeWait(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            err = 0;
            if (AxisCJ != -1)
            {
                ret = motion.WaitAxis(AxisCJ, _systemParam.PcbInPos_CJ, 0.1f, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_CJSafe_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }

        /// <summary>
        /// 移载X轴运动到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool XAxisSafeFun(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            err = 0;
            if (AxisX != -1)
            {
                ret = motion.Move(_systemParam.iAxisMZ, 0, true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = motion.WaitAxis(_systemParam.iAxisMZ, 0, 0.1f, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = motion.Move(AxisX, _systemParam.WorkPos_MX, true, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_MXSafe_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// 移载X轴运动到待机位等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool XAxisSafeWait(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            err = 0;
            if (AxisX != -1)
            {
                ret = motion.WaitAxis(AxisX, _systemParam.WorkPos_MX, 0.1f, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_MXSafe_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }

        /// <summary>
        /// 移载Y轴运动到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool YAxisSafeFun(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            err = 0;
            if (AxisY != -1)
            {

                ret = motion.Move(AxisY, _systemParam.WorkPos_MY, true, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_MYSafe_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }

        /// <summary>
        /// 移载Y轴运动到待机位等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool YAxisSafeWait(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            err = 0;
            if (AxisY != -1)
            {
                ret = motion.WaitAxis(AxisY, _systemParam.WorkPos_MY, 0.1f, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_MYSafe_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// 入料拉带轴运动到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool IXAxisSafeFun(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            err = 0;
            if (AxisIX != -1)
            {
                ret = motion.SetPosition(AxisIX, 0, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_IXSafe_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                if (_systemParam.iAxisIX2 != -1)
                {
                    ret = motion.SetPosition(_systemParam.iAxisIX2, 0, ref err);
                    if (!ret)
                    {
                        err = (int)SystemErr.Err_Palletize_IXSafe_Failed;
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                }
            }
            return ret;
        }
        /// <summary>
        /// 入料拉带轴运动到待机位等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool IXAxisSafeWait(ref int err)
        {
            err = 0;
            return true;
        }
        /// <summary>
        /// 入料调宽轴运动到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool IYAxisSafeFun(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            err = 0;
            if (AxisIY != -1)
            {
                //计算坐标  板宽减最大偏移量
                float pos = _sysLRParam.PCBWidth - _systemParam.HomeOffset_IY;
                ret = motion.Move(AxisIY, pos, true, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_IYSafe_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;

                }
            }
            return ret;
        }
        /// <summary>
        ///入料调宽轴运动到待机位等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool IYAxisSafeWait(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            err = 0;
            if (AxisIY != -1)
            {
                float pos = _sysLRParam.PCBWidth - _systemParam.HomeOffset_IY;
                ret = motion.WaitAxis(AxisIY, pos, 0.1f, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_IYSafe_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }

        /// <summary>
        /// 移载X2轴运动到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool X2AxisSafeFun(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            err = 0;
            if (AxisX2 != -1)
            {
                ret = motion.Move(_systemParam.iAxisMZ2, 0, true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = motion.WaitAxis(_systemParam.iAxisMZ2, 0, 0.1f, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                ret = motion.Move(AxisX2, _systemParam.PcbOutPos_MX2, true, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_MX2Safe_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// 移载X2轴运动到待机位等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool X2AxisSafeWait(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            err = 0;
            if (AxisX2 != -1)
            {
                ret = motion.WaitAxis(AxisX2, _systemParam.PcbOutPos_MX2, 0.1f, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_MX2Safe_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// 出料皮带运动到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool OXAxisSafeFun(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            err = 0;
            if (AxisOX != -1)
            {
                ret = motion.SetPosition(AxisOX, 0, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_OXSafe_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// 出料皮带轴运动到待机位等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool OXAxisSafeWait(ref int err)
        {
            err = 0;
            return true;
        }
        /// <summary>
        /// 出料调宽轴运动到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool OYAxisSafeFun(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            err = 0;
            if (AxisOY != -1)
            {
                float pos = _sysLRParam.OutPCBWidth - _systemParam.HomeOffset_OY;
                ret = motion.Move(AxisOY, pos, true, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_OYSafe_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// 出料调宽轴运动到待机位等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool OYAxisSafeWait(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            err = 0;
            if (AxisOY != -1)
            {
                float pos = _sysLRParam.OutPCBWidth - _systemParam.HomeOffset_OY;
                ret = motion.WaitAxis(AxisOY, pos, 0.1f, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_OYSafe_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// 出料平台轴运动到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool OPAxisSafeFun(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            err = 0;
            if (AxisOP != -1)
            {
                ret = motion.Move(AxisOP, _systemParam.OPPutPos, true, ref err);
                if (!ret)
                {
                    MyLog.ErrLog(" ERR:" + err);
                    err = (int)SystemErr.Err_Palletize_OPSafe_Failed;
                    return false;
                }
            }
            return ret;
        }
        /// <summary>
        /// 出料平台轴运动到待机位等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool OPAxisSafeWait(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            err = 0;
            if (AxisOP != -1)
            {
                ret = motion.WaitAxis(AxisOP, _systemParam.OPPutPos, 0.1f, ref err);
                if (!ret)
                {
                    MyLog.ErrLog(" ERR:" + err);
                    err = (int)SystemErr.Err_Palletize_OPSafe_Failed;
                    return false;
                }
            }
            return ret;
        }

        /// <summary>
        /// 废料皮带轴运动到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool WXAxisSafeFun(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            err = 0;
            if (AxisWX != -1)
            {
                ret = motion.SetPosition(AxisWX, 0, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_WXSafe_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            return ret;
        }

        /// <summary>
        /// 废料皮带轴运动到待机位等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool WXAxisSafeWait(ref int err)
        {
            err = 0;
            return true;
        }

        #endregion

        #region 启动前平台有料检查
        /// <summary>
        /// 平台启动有料检查
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool PlatCheckByStart(int platIndex, ref int err)
        {
            bool ret = true;
            float upPos = 0;
            err = 0;
            //出料取料
            CoordSystem coord = new CoordSystem();
            if (platIndex == _leftPlat.PlatName)
            {
                coord = _sysLRParam.LeftPlaOutPos[0];
            }
            else if (platIndex == _rightPlat.PlatName)
            {
                coord = _sysLRParam.RightPlaOutPos[0];
            }
            //先把Z轴上升
            ret = motion.Move(coord.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //移动到平台取料点 
            //如果存在MY轴和MR轴 先在安全工作范围内旋转R轴  当前逻辑不满足所有设备 后面有新的需求后需要重载
            if (coord.MX.enable && coord.MR.enable && coord.MY.enable)
            {
                bool rotateR = false;
                ret = SafetyMoveLogic(coord, _systemParam.WorkPos_MX, _systemParam.WorkPos_MY,
                            _systemParam.SafeRevolve_MX, _systemParam.SafeRevolve_MY, ref rotateR, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                if (rotateR)
                {
                    //判定到达位置
                    float targetPos_MX = 0;
                    float targetPos_MY = 0;
                    if (platIndex == _leftPlat.PlatName)
                    {
                        targetPos_MX = _systemParam.WorkPos_MX > coord.MX.pos ? _systemParam.WorkPos_MX : coord.MX.pos;
                        targetPos_MY = _systemParam.SafeRevolve_MY < coord.MY.pos ? _systemParam.SafeRevolve_MY : coord.MY.pos;

                    }
                    else if (platIndex == _rightPlat.PlatName)
                    {
                        targetPos_MX = _systemParam.SafeRevolve_MX < coord.MX.pos ? _systemParam.SafeRevolve_MX : coord.MX.pos;
                        targetPos_MY = _systemParam.SafeRevolve_MY < coord.MY.pos ? _systemParam.SafeRevolve_MY : coord.MY.pos;
                    }
                    //旋转R轴
                    int[] axisList = { coord.MX.num, coord.MY.num/*, coord.MR.num*/ };
                    float[] posList = { targetPos_MX, targetPos_MY/*, coord.MR.pos*/ };

                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }

            if (coord.MY.enable)
            {
                int[] axisList = { coord.MX.num, coord.MY.num };
                float[] posList = { coord.MX.pos, coord.MY.pos };

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else if (coord.Y.enable)
            {
                int[] axisList = { coord.MX.num, coord.Y.num };
                float[] posList = { coord.MX.pos, coord.Y.pos };

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else
            {
                ret = motion.Move(coord.MX.num, coord.MX.pos, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(coord.MX.num, coord.MX.pos, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            //下降移载气缸
            ret = SwitchPalletizeOut(false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //下降到指定位置 减速慢行
            //Z轴下降到减速位置 这里的位置需要确认
            float decPos = coord.MZ.pos > _systemParam.PcbTakeDecPos_MZ ? coord.MZ.pos - _systemParam.PcbTakeDecPos_MZ : coord.MZ.pos;

            ret = motion.Move(coord.MZ.num, decPos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, decPos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //LightingControlAndBuzzerAction?.Invoke(false, true, false, 0);
            // Z轴减速运动到位
            AxisParameter parameter = new AxisParameter();
            parameter.speed = _systemParam.PcbDecSpeed_MZ;
            ret = motion.Move(coord.MZ.num, parameter, coord.MZ.pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, coord.MZ.pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            string[] VacuumList = GetVacuumList(coord.vacuumNum);//coord.vacuumNum.Split(',');

            List<int> Vacuum = new List<int>();
            //打开真空吸嘴
            for (int j = 0; j < VacuumList.Length; j++)
            {
                if (_systemParam.NotDropWaste && Convert.ToInt32(VacuumList[j]) == 0)
                {
                    continue;
                }
                //打开真空破
                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), true, ref err, true);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                //关闭真空吸
                ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), false, ref err, true);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                Vacuum.Add(Convert.ToInt32(VacuumList[j]));
                //关闭真空破
                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err, true);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                //打开真空吸
                ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), true, ref err, true);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            outVaccum = Vacuum.ToArray();
            Thread.Sleep(_systemParam.VacuumOpenTime * 100);

            //缓速上升
            upPos = coord.MZ.pos > _systemParam.PcbTakeDecPos_MZ ? coord.MZ.pos - _systemParam.PcbTakeDecPos_MZ : 0;
            //缓速上升
            parameter = new AxisParameter();
            parameter.speed = _systemParam.PcbDecSpeed_MZ;
            ret = motion.Move(coord.MZ.num, parameter, upPos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, upPos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //上升Z轴
            ret = motion.Move(coord.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //上升移载出料气缸
            ret = SwitchPalletizeOut(true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //移动到出料处
            List<CoordSystem> coords = new List<CoordSystem>();
            if (platIndex == _leftPlat.PlatName)
            {
                coords = _sysLRParam.LeftOutPos;
            }
            else if (platIndex == _rightPlat.PlatName)
            {
                coords = _sysLRParam.RightOutPos;
            }
            //移动到出料处
            //ret = motion.Move(coords[0].MX.num, coords[0].MX.pos, true, ref err);
            //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //ret = motion.WaitAxis(coords[0].MX.num, coords[0].MX.pos, 0.1f, ref err);
            //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = MoveToPcbaOut(0, ref err);


            //下降移载气缸
            ret = SwitchPalletizeOut(false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            decPos = coords[0].MZ.pos > _systemParam.PcbDownDecPos_MZ ? coords[0].MZ.pos - _systemParam.PcbDownDecPos_MZ : coords[0].MZ.pos;

            //下降到指定位置 减速慢行
            //Z轴下降到减速位置 这里的位置需要确认    
            ret = motion.Move(coords[0].MZ.num, decPos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coords[0].MZ.num, decPos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            // Z轴减速运动到位
            parameter = new AxisParameter();
            parameter.speed = _systemParam.PcbDecSpeed_MZ;
            ret = motion.Move(coords[0].MZ.num, parameter, coords[0].MZ.pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coords[0].MZ.num, coords[0].MZ.pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //打开真空吸嘴
            for (int j = 0; j < VacuumList.Length; j++)
            {
                if (_systemParam.NotDropWaste && Convert.ToInt32(VacuumList[j]) == 0)
                {
                    continue;
                }
                //打开真空破
                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), true, ref err, true);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                //关闭真空吸
                ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), false, ref err, true);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            //真空破时间
            Thread.Sleep(_systemParam.PcbOutVacuumCloseTime * 100);

            upPos = coords[0].MZ.pos > _systemParam.PcbOutLiftingHeight_MZ ? coords[0].MZ.pos - _systemParam.PcbOutLiftingHeight_MZ : 0;
            //缓速上升 
            parameter = new AxisParameter();
            parameter.speed = _systemParam.PcbDecSpeed_MZ;
            ret = motion.Move(coords[0].MZ.num, parameter, upPos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coords[0].MZ.num, upPos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            for (int j = 0; j < VacuumList.Length; j++)
            {
                if (_systemParam.NotDropWaste && Convert.ToInt32(VacuumList[j]) == 0)
                {
                    continue;
                }
                if (Convert.ToInt32(VacuumList[j]) != 0) //临时处理逻辑 不处理废料真空
                {
                    //关闭真空破
                    ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err, true);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }

            //上升Z轴
            ret = motion.Move(coords[0].MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coords[0].MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //上升移载气缸
            ret = SwitchPalletizeOut(true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            ret = motion.Move(coords[0].MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coords[0].MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }


            ret = motion.Move(AxisOX, 2000, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(AxisOX, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            uint io = 0;
            //检查出料传感器是否有信号
            if (_systemIO.Input.OutTrackOutIo.enable) motion.GetInput(_systemIO.Input.OutTrackOutIo.index, ref io, ref err);

            if (io == 1)
            {
                err = (int)SystemErr.Err_Palletize_OutTrack_Failed;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            if (_systemIO.Input.OutTrackOutIo2.enable) motion.GetInput(_systemIO.Input.OutTrackOutIo2.index, ref io, ref err);

            if (io == 1)
            {
                err = (int)SystemErr.Err_Palletize_OutTrack_Failed;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }




            //检查出料传感器是否有信号 1#中间
            if (_systemIO.Input.Track_Central_Dete1.enable)
            {
                motion.GetInput(_systemIO.Input.Track_Central_Dete1.index, ref io, ref err);
                if (io == 1)
                {
                    err = (int)SystemErr.Err_Palletize_OutTrack_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            //检查出料传感器是否有信号 2#中间
            if (_systemIO.Input.Track_Central_Dete2.enable)
            {
                motion.GetInput(_systemIO.Input.Track_Central_Dete2.index, ref io, ref err);
                if (io == 1)
                {
                    err = (int)SystemErr.Err_Palletize_OutTrack_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            //检查出料传感器是否有信号 3#中间
            if (_systemIO.Input.Track_Central_Dete3.enable)
            {
                motion.GetInput(_systemIO.Input.Track_Central_Dete3.index, ref io, ref err);
                if (io == 1)
                {
                    err = (int)SystemErr.Err_Palletize_OutTrack_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }



            return ret;
        ERR:
            return false;
        }



        #endregion

        #region 上下游信号对接
        /// <summary>
        /// 入料允许
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool FeedAllowance(bool value, ref int err)
        {
            bool ret = true;
            if (value)
            {
                if (_systemIO.Output.FeedAllowance.enable && !_stop)
                {
                    ret = motion.SetOutput(_systemIO.Output.FeedAllowance.index, 1, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            else
            {
                if (_systemIO.Output.FeedAllowance.enable)
                {
                    ret = motion.SetOutput(_systemIO.Output.FeedAllowance.index, 0, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            return ret;
        }


        /// <summary>
        /// 移载推入通知-下游进治具
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool TransplantPush(bool value, ref int err)
        {
            bool ret = true;
            if (value)
            {
                if (_systemIO.Output.PushOut1.enable)
                {
                    ret = motion.SetOutput(_systemIO.Output.PushOut1.index, 0, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (_systemIO.Output.PushIn1.enable)
                {
                    ret = motion.SetOutput(_systemIO.Output.PushIn1.index, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            else
            {
                if (_systemIO.Output.PushIn1.enable)
                {
                    ret = motion.SetOutput(_systemIO.Output.PushIn1.index, 0, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            return ret;
        }

        /// <summary>
        /// 移载出料通知
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool TransplantOut(ref int err)
        {
            //待添加逻辑 判定是否是最后一次出料 如果是最后一次出料要添加清料完成信号推送
            bool ret = true;
            if (_systemIO.Output.PushOut1.enable)
            {
                ret = motion.SetOutput(_systemIO.Output.PushOut1.index, 1, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                RecvEvent?.Invoke("移栽出料通知发送完成", (int)PalletizeEventType.PALLETIZE_LOG);
            }

            _fixState = TransportState.FIX_IDEL;
            return true;
        }

        /// <summary>
        /// 移载入料信号监控
        /// </summary>
        /// <param name="feed"></param>
        /// <param name="requestTake"></param>   
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool FeedSignal(ref bool feed, ref int err)
        {
            bool ret = true;
            uint io = 0;
            uint io1 = 0;
            uint io2 = 0;
            feed = false;
            //bool outNoPCB = false; //入料出口是否有PCB没有取走
            if (_systemParam.FeedByMauch) //多板入料模式
            {
                if (_feedState == PalletizeFeedState.PCB_TASK_IN)
                {
                    feed = false;
                    return true;
                }
                if (_systemIO.Input.FeedingTrackInIo.enable)
                {
                    //入料入口1
                    ret = motion.GetInput(_systemIO.Input.FeedingTrackInIo.index, ref io, ref err);
                    //入料出口1
                    ret = motion.GetInput(_systemIO.Input.FeedingTrackInIo2.index, ref io1, ref err);
                    //入料出口2
                    ret = motion.GetInput(_systemIO.Input.FeedingTrackOutIoDoubleIn.index, ref io2, ref err);

                    //入料入口1有信号 出口2无信号 代表入第一块板
                    if (io == 1 && io2 == 0)
                    {
                        feed = true;
                    }
                    else if (io == 1 && io2 == 1 && io1 == 0) //入料入口1有信号 出口2有信号 出口1无信号 代表入第二块板
                    {
                        feed = true;
                    }
                    else if (io == 1 && io2 == 1 && io1 == 1) //入料入口1有信号 出口2有信号 出口1有信号 要停止要料
                    {
                        FeedAllowance(false, ref err);
                        feed = false;
                    }
                    else
                    {
                        feed = false;
                    }
                }
            }
            else
            {
                if (_systemIO.Input.FeedingTrackInIo.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.FeedingTrackInIo.index, ref io, ref err);
                    if (!ret)
                    {
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                    if (io == 1)
                    {
                        FeedAllowance(false, ref err);
                        feed = true;
                    }
                }
            }
            return ret;
        }

        /// <summary>
        /// 连续入料模式信号监控
        /// </summary>
        /// <param name="feed"></param>
        /// <param name="requestTake"></param>   
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool FeedSignalByKeep(ref bool feed, ref int err)
        {
            bool ret = true;
            uint io = 0;
            feed = false;

            if (_systemIO.Input.FeedingTrackInIo.enable)
            {
                ret = motion.GetInput(_systemIO.Input.FeedingTrackInIo.index, ref io, ref err);
                if (!ret)
                {
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                if (io == 1)
                {
                    FeedAllowance(false, ref err);
                    feed = true;
                    //判定状态 如果第一产品已进入要变更进料逻辑
                    ret = motion.GetInput(_systemIO.Input.FeedingTrackOutIo.index, ref io, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (io == 1)
                    {
                        //标记第二块板开始入料
                        _feedBoard2 = true;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// 移载出料信号监控
        /// </summary>
        /// <param name="feed"></param>
        /// <param name="requestTake"></param>   
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool DischargeSignal(ref bool allow, ref int err)
        {
            bool ret = true;
            uint io = 0;
            allow = false;

            if (_systemParam.TestMode)
            {
                allow = true;
            }
            else if (_systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.EX_FIXTURE ||
                    _systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.EX_FIXTURE2 ||
                    _systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.EX_FIXTURE2_TRANSPORT ||
                    _systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.Single_Cylinder_Fixture ||
                     _systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.IN_FIXTURE
                    )
            {
                if (_systemIO.Input.PushAllow.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.PushAllow.index, ref io, ref err);
                    if (io == 1)
                    {
                        allow = true;
                    }
                }
            }
            //皮带对接外部皮带
            else if (_systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.BELT_TO_BELT
                || _systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.BELT_END_STOP
                || _systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.BELT_DISTANCE
                   || _systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.BELT_END_STOP_HAND
                )
            {
                allow = true;

                if (_systemIO.Input.OutTrackInIo.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.OutTrackInIo.index, ref io, ref err);
                    if (io == 1)
                    {
                        allow = false;
                        return true;
                    }
                }

                if (_systemIO.Input.OutTrackInIo2.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.OutTrackInIo2.index, ref io, ref err);
                    if (io == 1)
                    {
                        allow = false;
                        return true;
                    }
                }



                if (_systemIO.Input.OutTrackOutIo.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.OutTrackOutIo.index, ref io, ref err);
                    if (io == 1)
                    {
                        allow = false;
                        return true;
                    }
                }

                if (_systemIO.Input.OutTrackOutIo2.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.OutTrackOutIo2.index, ref io, ref err);
                    if (io == 1)
                    {
                        allow = false;
                        return true;
                    }
                }


                if (_systemIO.Input.Track_Central_Dete1.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.Track_Central_Dete1.index, ref io, ref err);
                    if (io == 1)
                    {
                        allow = false;
                        return true;
                    }
                }
                if (_systemIO.Input.Track_Central_Dete2.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.Track_Central_Dete2.index, ref io, ref err);
                    if (io == 1)
                    {
                        allow = false;
                        return true;
                    }
                }
                if (_systemIO.Input.Track_Central_Dete3.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.Track_Central_Dete3.index, ref io, ref err);
                    if (io == 1)
                    {
                        allow = false;
                        return true;
                    }
                }

            }

            //中间有防呆感应器，NG手动那走
            else if (_systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.TRACK_NG_HANDPICKUP)
            {
                allow = true;
                if (_systemIO.Input.OutTrackInIo.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.OutTrackInIo.index, ref io, ref err);
                    if (io == 1)
                    {
                        allow = false;
                        return true;
                    }
                }
                if (_systemIO.Input.OutTrackInIo2.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.OutTrackInIo2.index, ref io, ref err);
                    if (io == 1)
                    {
                        allow = false;
                        return true;
                    }
                }


                if (_systemIO.Input.OutTrackOutIo.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.OutTrackOutIo.index, ref io, ref err);
                    if (io == 1)
                    {
                        allow = false;
                        return true;
                    }
                }

                if (_systemIO.Input.OutTrackOutIo2.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.OutTrackOutIo2.index, ref io, ref err);
                    if (io == 1)
                    {
                        allow = false;
                        return true;
                    }
                }

                if (_systemIO.Input.Track_Central_Dete1.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.Track_Central_Dete1.index, ref io, ref err);
                    if (io == 1)
                    {
                        allow = false;
                        return true;
                    }
                }
                if (_systemIO.Input.Track_Central_Dete2.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.Track_Central_Dete2.index, ref io, ref err);
                    if (io == 1)
                    {
                        allow = false;
                        return true;
                    }
                }
                if (_systemIO.Input.Track_Central_Dete3.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.Track_Central_Dete3.index, ref io, ref err);
                    if (io == 1)
                    {
                        allow = false;
                        return true;
                    }
                }

            }
            else if (_systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.BELT_KEEP_RUN)
            {
                allow = true;
            }

            return ret;
        }


        /// <summary>
        /// 移载出料信号监控
        /// </summary>
        /// <param name="feed"></param>
        /// <param name="requestTake"></param>   
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool DischargeBeltSignal(ref bool allow, ref int err)
        {
            bool ret = true;
            uint io = 0;
            allow = false;

            if (_systemParam.TestMode)
            {
                allow = true;
            }
            else
            {

                if (_systemIO.Input.PushAllow.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.PushAllow.index, ref io, ref err);
                    if (io == 1)
                    {
                        allow = true;
                    }
                }
            }

            return ret;
        }


        /// <summary>
        /// 拉带带中间感应器移载出料信号监控
        /// </summary>
        /// <param name="feed"></param>
        /// <param name="requestTake"></param>   
        /// <param name="err"></param>
        /// <returns></returns>

        public virtual bool DischargeBeltMidSignal(ref bool allow, ref int err)
        {

            bool ret = true;

            allow = false;
            uint io = 0; uint io1 = 0;
            if (_systemParam.TestMode)
            {
                allow = true;
            }
            else
            {
                allow = true;
                if (_systemIO.Input.OutTrackOutIo.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.OutTrackOutIo.index, ref io, ref err);
                }
                if (_systemIO.Input.OutTrackOutIo2.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.OutTrackOutIo2.index, ref io1, ref err);
                }
                if (io == 1 || io1 == 1)
                {
                    allow = false;
                    motion.Stop(AxisOX, ref err, 2);
                }
            }

            return ret;

        }












        /// <summary>
        /// 后端取料完成信号
        /// </summary>
        /// <param name="allow"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool MaterialCompletedSignal(ref bool allow, ref int err)
        {
            bool ret = true;
            uint io = 0;
            allow = false;

            if (_systemParam.TestMode)
            {
                allow = true;
            }
            else
            {

                if (_systemIO.Input.TakeOut.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.TakeOut.index, ref io, ref err);
                    if (io == 1)
                    {
                        allow = true;
                    }
                }
            }

            return ret;
        }



        /// <summary>
        /// 获取移载出料信号
        /// </summary>
        /// <param name="allowOut1"></param>
        /// <param name="allowOut2"></param>
        /// <param name="requestTake"></param>
        /// <param name="allowTake"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool DischargeAllowed(ref bool allowOut1, ref bool allowOut2, ref bool requestTake, ref bool allowTake, ref int err)
        {
            //List<int> value = new List<int>();
            ////主要获取 移栽出料允许1、移栽出料允许2、请求取板、允许取板 信号
            //plc.GetInMulti(_systemIO.Input.allowOut1.index, _systemIO.Input.allowTake.index, out value, ref err);
            //if (value != null && value.Count > 4)
            //{
            //    if (value[0] == 1)
            //    {
            //        allowOut1 = true;
            //    }
            //    else
            //    {
            //        allowOut1 = false;
            //    }

            //    if (value[1] == 1)
            //    {
            //        allowOut2 = true;
            //    }
            //    else
            //    {
            //        allowOut2 = false;
            //    }


            //    if (value[2] == 1)
            //    {
            //        requestTake = true;
            //    }
            //    else
            //    {
            //        requestTake = false;
            //    }


            //    if (value[3] == 1)
            //    {
            //        allowTake = true;
            //    }
            //    else
            //    {
            //        allowTake = false;
            //    }
            //    //判断出料形态 如果是对接外部治具类型出料形态 必须先有出料允许才可以入料取料
            //    if (_systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.EX_FIXTURE2_TRANSPORT)
            //    {
            //        //临时写法 后续添加同等类型出料形态判断
            //        uint io = 0;
            //        if (_systemIO.Input.TransportPlat.enable)
            //        {
            //            motion.GetInput(_systemIO.Input.TransportPlat.index, ref io, ref err);
            //        }
            //        if (io == 0)
            //        {
            //            if (!allowOut1 && !allowOut2 && requestTake)
            //            {
            //                requestTake = false;
            //            }
            //        }

            //        if (requestTake)
            //        {
            //            //WriteCsv("allowOut1", allowOut1);
            //            //WriteCsv("allowOut2", allowOut2);
            //        }

            //    }
            return true;
            //}
            //else
            //{
            //    return false;
            //}
        }
        #endregion

        #region 进出料轨道任务
        /// <summary>
        /// 入料整料靠板
        /// </summary>
        /// <param name="offset"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool FeedLeanAgainst(bool value, ref int err)
        {
            bool ret = true;
            AxisParameter parameter = new AxisParameter();
            parameter.speed = 50;
            if (value)
            {
                ret = motion.Move(AxisIY, parameter, _sysLRParam.PCBWidth - _systemParam.HomeOffset_IY - _sysLRParam.LeanAgainstDst, true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = motion.WaitAxis(AxisIY, _sysLRParam.PCBWidth - _systemParam.HomeOffset_IY - _sysLRParam.LeanAgainstDst, 0.1f, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            else
            {
                ret = motion.Move(AxisIY, parameter, _sysLRParam.PCBWidth - _systemParam.HomeOffset_IY, true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = motion.WaitAxis(AxisIY, _sysLRParam.PCBWidth - _systemParam.HomeOffset_IY, 0.1f, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            return ret;
        }
        /// <summary>
        /// 出料整料靠板
        /// </summary>
        /// <param name="offset"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool DischargeLeanAgainst(bool value, ref int err)
        {
            bool ret = true;
            AxisParameter parameter = new AxisParameter();
            parameter.speed = 50;
            if (value)
            {
                if (AxisOY != -1)
                {
                    ret = motion.Move(AxisOY, parameter, _sysLRParam.OutPCBWidth - _systemParam.HomeOffset_OY - _sysLRParam.LeanAgainstDst, true, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    ret = motion.WaitAxis(AxisOY, _sysLRParam.OutPCBWidth - _systemParam.HomeOffset_OY - _sysLRParam.LeanAgainstDst, 0.1f, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            else
            {
                if (AxisOY != -1)
                {
                    ret = motion.Move(AxisOY, parameter, _sysLRParam.OutPCBWidth - _systemParam.HomeOffset_OY, true, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    ret = motion.WaitAxis(AxisOY, _sysLRParam.OutPCBWidth - _systemParam.HomeOffset_OY, 0.1f, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            return ret;
        }
        /// <summary>
        /// 入料轨道任务，持续入料模式
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>

        public virtual bool FeedTrackTaskByKeep(ref int err)
        {
            //持续入料逻辑 取料任务开启后关闭要料信号 ，取料任务结束后
            //逻辑 皮带一直运转 检测到有两个产品关闭要料信号
            bool ret = true;

            err = 0;
            int i = 0;
            uint io = 0;
            //关闭上游要料信号
            ret = FeedAllowance(false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //如果轨道中已经进入了第二块板
            if(_feedBoard2 )
            {
                ret = motion.GetInput(_systemIO.Input.FeedingTrackOutIo.index, ref io, ref err);
                if (!ret)
                {
                    MyLog.ErrLog(" ERR:" + err + "入料轨道出口感应1  IO :" + _systemIO.Input.FeedingTrackOutIo.index);
                    goto ERR;
                }
                //第一块板不在 直接进行第一入料流程
                if (io == 0)
                {
                    _feedBoard2 = false;
                }
            }

            if (!_feedBoard2)
            {
                //第一块板入料 正常入料流程
                _feedTrackState = FeedState.PCB_FEEDING;
                if (_systemParam.TimeOut_IX == 0)
                {
                    MyLog.ErrLog("入料轨道超时时间未设置");
                    err = (int)SystemErr.Err_Palletize_FeedTimeOut_NotSet;
                    return false;
                }
                //先讲阻挡气缸降下
                ret = SetFeedBlockingCylinderState(true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                Thread.Sleep(200);

                ret = motion.SetPosition(AxisIX, 0, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                AxisParameter parameter = new AxisParameter();
                parameter.speed = _sysLRParam.PcbSpeed;
                ret = motion.Move(AxisIX, parameter, _systemParam.TransportLength_IX, false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                for (; ; )
                {
                    if (RunStopFlag)
                    {
                        return true;
                    }
                    if (_focStop)
                    {
                        return true;
                    }
                    //入料轨道超时时间
                    if (i * 10 >= _systemParam.TimeOut_IX * 1000)
                    {
                        ret = motion.Stop(AxisIX, ref err, 2);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (_systemParam.TestMode && _start)
                        {
                            RecvEvent("入料扫码", (int)PalletizeEventType.Palletize_Scan);
                            _feedTrackState = FeedState.PCB_FEED_COMPLETE;
                            return true;
                        }
                        else
                        {
                            RecvEvent?.Invoke(Lang.T("入料轨道超时"), (int)PalletizeEventType.PALLETIZE_LOG);
                            err = (int)SystemErr.Err_Palletize_FeedTimeOut_Failed;
                            _feedTrackState = FeedState.IDEL;
                            MyLog.ErrLog(" ERR:" + err);
                            goto ERR;
                        }
                    }
                    if (_pause)
                    {
                        //阻塞
                        pauseEvent.WaitOne();
                        Thread.Sleep((int)_sysLRParam.SlowTime);
                    }
                    if (_emerg)
                    {
                        goto ERR;
                    }

                    ret = motion.GetInput(_systemIO.Input.FeedingTrackOutIo.index, ref io, ref err);
                    if (!ret)
                    {
                        MyLog.ErrLog(" ERR:" + err + "入料轨道出口感应1  IO :" + _systemIO.Input.FeedingTrackOutIo.index);
                        goto ERR;
                    }
                    if (io == 1)
                    {
                        break;
                    }
                    i++;
                    Thread.Sleep(10);
                }
                parameter = new AxisParameter();
                parameter.speed = _sysLRParam.SlowSpeed;

                ret = motion.Move(AxisIX, parameter, _systemParam.TransportLength_IX, false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                i = 0;
                for (; ; )
                {
                    if (RunStopFlag)
                    {
                        return true;
                    }
                    if (_focStop)
                    {
                        return true;
                    }
                    //入料轨道超时时间
                    if (i * 10 >= (int)_sysLRParam.SlowTime)
                    {
                        break;
                    }
                    if (_pause)
                    {
                        //阻塞
                        pauseEvent.WaitOne();
                        i = 0;
                    }
                    if (_emerg)
                    {
                        goto ERR;
                    }
                    i++;
                    Thread.Sleep(10);
                }
                ret = motion.Stop(AxisIX, ref err, 2);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.SetPosition(AxisIX, 0, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                if (_systemIO.Input.FeedingTrackInIo2.index != -1 && _systemIO.Input.FeedingTrackInIo2.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.FeedingTrackInIo2.index, ref io, ref err);
                    if (!ret)
                    {
                        MyLog.ErrLog(" ERR:" + err + "入料轨道入口感应2  IO :" + _systemIO.Input.FeedingTrackInIo2.index);
                        goto ERR;
                    }
                    if (io == 1)
                    {
                        if (_start && !_systemParam.PassMode)
                        {
                            RecvEvent?.Invoke(Lang.T("入料轨道进料卡板，请手动拿出！"), (int)PalletizeEventType.PALLETIZE_LOG);
                            err = (int)SystemErr.Err_Palletize_FeedTrack_Failed;
                            _feedTrackState = FeedState.IDEL;
                            MyLog.ErrLog(" ERR:" + err);
                            goto ERR;
                        }
                    }
                }
                if (_systemIO.Input.FeedingTrackOutIo2.index != -1 && _systemIO.Input.FeedingTrackOutIo2.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.FeedingTrackOutIo2.index, ref io, ref err);
                    if (!ret)
                    {
                        MyLog.ErrLog(" ERR:" + err + "入料轨道出口感应2  IO :" + _systemIO.Input.FeedingTrackOutIo2.index);
                        goto ERR;
                    }
                    if (io == 1)
                    {
                        if (_start && !_systemParam.PassMode)
                        {
                            RecvEvent?.Invoke(Lang.T("入料轨道进料卡板，请手动拿出！"), (int)PalletizeEventType.PALLETIZE_LOG);
                            err = (int)SystemErr.Err_Palletize_FeedTrack_Failed;
                            _feedTrackState = FeedState.IDEL;
                            MyLog.ErrLog(" ERR:" + err);
                            goto ERR;
                        }
                    }
                }


                if (_systemIO.Input.FeedingTrackInIo.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.FeedingTrackInIo.index, ref io, ref err);
                    if (!ret)
                    {
                        MyLog.ErrLog(" ERR:" + err + "入料轨道入口感应  IO :" + _systemIO.Input.FeedingTrackInIo.index);
                        goto ERR;
                    }
                    if (io == 1)
                    {
                        if (_start && !_systemParam.PassMode)
                        {
                            RecvEvent?.Invoke(Lang.T("入料轨道进料卡板，请手动拿出！"), (int)PalletizeEventType.PALLETIZE_LOG);
                            err = (int)SystemErr.Err_Palletize_FeedTrack_Failed;
                            _feedTrackState = FeedState.IDEL;
                            MyLog.ErrLog(" ERR:" + err);
                            goto ERR;
                        }
                    }
                }

                if (_start)
                {
                    ret = SetFeedBlockingCylinderState(true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    Thread.Sleep(200);
                    //打开要料信号
                    ret = FeedAllowance(true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                ScanResult = true;
                RecvEvent?.Invoke("入料扫码", (int)PalletizeEventType.Palletize_Scan);
                if (!ScanResult && !_systemParam.TestMode)
                {
                    _feedTrackState = FeedState.IDEL;
                }
                else
                {
                    _feedTrackState = FeedState.PCB_FEED_COMPLETE;
                }
                _feedBoard2 = false;
            }
            else
            {
                //第二块板入料
                //这里要判定第一块板是否还在 第一块板子还在就是正常第二块板入料流程 第一个板子不在进入第一个板入料流程
                ret = motion.SetPosition(AxisIX, 0, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = SetFeedBlockingCylinderState(true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                Thread.Sleep(200);
                AxisParameter parameter = new AxisParameter();
                parameter.speed = _sysLRParam.SlowSpeed;
                ret = motion.Move(AxisIX, parameter, _systemParam.TransportLength_IX, false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                for (; ; )
                {
                    if(_StopFeedBoard2)
                    {
                        _feedBoard2 = true;
                        return true;
                    }
                    if (RunStopFlag)
                    {
                        return true;
                    }
                    if (_focStop)
                    {
                        return true;
                    }
                    if (_pause)
                    {
                        //阻塞
                        pauseEvent.WaitOne();
                        Thread.Sleep((int)_sysLRParam.SlowTime);
                    }
                    if (_emerg)
                    {
                        goto ERR;
                    }

                    ret = motion.GetInput(_systemIO.Input.FeedingTrackOutIo2.index, ref io, ref err);
                    if (!ret)
                    {
                        MyLog.ErrLog(" ERR:" + err + "入料轨道出口感应2  IO :" + _systemIO.Input.FeedingTrackOutIo2.index);
                        goto ERR;
                    }
                    if (io == 1)
                    {
                        break;
                    }
                    i++;
                    Thread.Sleep(10);
                }
                ret = motion.Stop(AxisIX, ref err, 2);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.SetPosition(AxisIX, 0, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                if (_systemIO.Input.FeedingTrackInIo.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.FeedingTrackInIo.index, ref io, ref err);
                    if (!ret)
                    {
                        MyLog.ErrLog(" ERR:" + err + "入料轨道入口感应  IO :" + _systemIO.Input.FeedingTrackInIo.index);
                        goto ERR;
                    }
                    if (io == 1)
                    {
                        if (_start && !_systemParam.PassMode)
                        {
                            RecvEvent?.Invoke(Lang.T("入料轨道进料卡板，请手动拿出！"), (int)PalletizeEventType.PALLETIZE_LOG);
                            err = (int)SystemErr.Err_Palletize_FeedTrack_Failed;
                            _feedTrackState = FeedState.IDEL;
                            MyLog.ErrLog(" ERR:" + err);
                            goto ERR;
                        }
                    }
                }

                _feedBoard2 = true;
            }
            return true;
        ERR:
            _feedTrackState = FeedState.IDEL;
            _feedBoard2 = false;
            return false;
        }
        /// <summary>
        /// 入料轨道任务
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool FeedTrackTask(ref int err)
        {
            bool ret = true;
            err = 0;
            int i = 0;
            uint io = 0;
            uint io1 = 0;
            _feedTrackState = FeedState.PCB_FEEDING;
            if (_systemParam.TimeOut_IX ==0)
            {
                MyLog.ErrLog("入料轨道超时时间未设置");
                err = (int)SystemErr.Err_Palletize_FeedTimeOut_NotSet;
                return false;
            }
            ret = motion.SetPosition(AxisIX, 0, ref err);
            if (_systemParam.FeedByMauch)
            {
                //获取入料点位置
                ret = motion.GetInput(_systemIO.Input.FeedingTrackOutIoDoubleIn.index, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (io == 1)
                {
                    if (_start && !_systemParam.PassMode)
                    {
                        ret = SetFeedCylinderState(false, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                }
                else
                {
                    SetFeedCylinderState(true, ref err);
                    //关闭要板信号
                    FeedAllowance(false, ref err);
                }
                AxisParameter parameter = new AxisParameter();
                parameter.speed = _sysLRParam.PcbSpeed;
                ret = motion.Move(AxisIX, parameter, _systemParam.TransportLength_IX, false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                for (; ; )
                {
                    if (RunStopFlag)
                    {
                        return true;
                    }
                    if (_focStop)
                    {
                        return true;
                    }
                    //入料轨道超时时间
                    if (i * 10 >= _systemParam.TimeOut_IX * 1000)
                    {
                        ret = motion.Stop(AxisIX, ref err, 2);
                        if (_systemParam.TestMode && _start)
                        {
                            _feedTrackState = FeedState.PCB_FEED_COMPLETE;
                            return true;
                        }
                        else
                        {
                            RecvEvent?.Invoke(Lang.T("入料轨道超时"), (int)PalletizeEventType.PALLETIZE_LOG);
                            err = (int)SystemErr.Err_Palletize_FeedTimeOut_Failed;
                            _feedTrackState = FeedState.IDEL;
                            MyLog.ErrLog(" ERR:" + err);
                            goto ERR;
                        }
                    }
                    if (_pause)
                    {
                        //阻塞
                        pauseEvent.WaitOne();
                    }
                    if (_emerg)
                    {
                        goto ERR;
                    }
                    if (io == 0)
                    {
                        motion.GetInput(_systemIO.Input.FeedingTrackOutIoDoubleIn.index, ref io1, ref err);
                        if (io1 == 1)
                        {
                            break;
                        }
                    }
                    else
                    {
                        motion.GetInput(_systemIO.Input.FeedingTrackInIo2.index, ref io1, ref err);
                        if (io1 == 1)
                        {
                            break;
                        }
                    }
                    i++;
                    Thread.Sleep(10);
                }

                parameter = new AxisParameter();
                parameter.speed = _sysLRParam.SlowSpeed;

                ret = motion.Move(AxisIX, parameter, _systemParam.TransportLength_IX, false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                i = 0;
                for (; ; )
                {
                    if (RunStopFlag)
                    {
                        return true;
                    }
                    if (_focStop)
                    {
                        return true;
                    }
                    //入料轨道超时时间
                    if (i * 10 >= (int)_sysLRParam.SlowTime)
                    {
                        break;
                    }
                    if (_pause)
                    {
                        //阻塞
                        pauseEvent.WaitOne();
                        i = 0;
                    }
                    if (_emerg)
                    {
                        goto ERR;
                    }
                    i++;
                    Thread.Sleep(10);
                }
                if (_pause)
                {
                    //阻塞
                    pauseEvent.WaitOne();
                    ret = motion.Move(AxisIX, parameter, _systemParam.TransportLength_IX, false, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    Thread.Sleep((int)_sysLRParam.SlowTime);
                }
                ret = motion.Stop(AxisIX, ref err, 2);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.SetPosition(AxisIX, 0, ref err);
                if (_start && io == 1)
                {
                    ret = FeedLeanAgainst(true, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                    FeedAllowance(false, ref err);
                    _feedTrackState = FeedState.PCB_FEED_COMPLETE;
                    return true;
                }
                ret = motion.GetInput(_systemIO.Input.FeedingTrackOutIoDoubleIn.index, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (io == 1)
                {
                    if (_start && !_systemParam.PassMode)
                    {
                        //在这里要判定是否连扳入料 不能直接下压
                        ret = motion.GetInput(_systemIO.Input.FeedingTrackInIo2.index, ref io1, ref err);
                        if (io1 == 1)
                        {
                            RecvEvent?.Invoke(Lang.T("入料轨道进料卡板，请手动拿出！"), (int)PalletizeEventType.PALLETIZE_LOG);
                            err = (int)SystemErr.Err_Palletize_FeedTrack_Failed;
                            _feedTrackState = FeedState.IDEL;
                            MyLog.ErrLog(" ERR:" + err);
                            goto ERR;
                        }

                        SetFeedCylinderState(false, ref err);
                        //打开要板信号IO1
                        FeedAllowance(true, ref err);
                    }
                }
                if (_systemParam.TestMode)
                {
                    _feedTrackState = FeedState.PCB_FEED_COMPLETE;
                }
            }
            else
            {
                //SetFeedCylinderState(true, ref err);

                AxisParameter parameter = new AxisParameter();
                parameter.speed = _sysLRParam.PcbSpeed;
                ret = motion.Move(AxisIX, parameter, _systemParam.TransportLength_IX, false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                for (; ; )
                {
                    if (RunStopFlag)
                    {
                        return true;
                    }
                    if (_focStop)
                    {
                        return true;
                    }
                    //入料轨道超时时间
                    if (i * 10 >= _systemParam.TimeOut_IX * 1000)
                    {
                        ret = motion.Stop(AxisIX, ref err, 2);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        if (_systemParam.TestMode && _start)
                        {
                            RecvEvent("入料扫码", (int)PalletizeEventType.Palletize_Scan);
                            _feedTrackState = FeedState.PCB_FEED_COMPLETE;
                            return true;
                        }
                        else
                        {
                            RecvEvent?.Invoke(Lang.T("入料轨道超时"), (int)PalletizeEventType.PALLETIZE_LOG);
                            err = (int)SystemErr.Err_Palletize_FeedTimeOut_Failed;
                            _feedTrackState = FeedState.IDEL;
                            MyLog.ErrLog(" ERR:" + err);
                            goto ERR;
                        }
                    }
                    if (_pause)
                    {
                        //阻塞
                        pauseEvent.WaitOne();
                        Thread.Sleep((int)_sysLRParam.SlowTime);
                    }
                    if (_emerg)
                    {
                        goto ERR;
                    }
                 
                    ret = motion.GetInput(_systemIO.Input.FeedingTrackOutIo.index, ref io, ref err);
                    if (!ret)
                    {
                        MyLog.ErrLog(" ERR:" + err + "入料轨道出口感应1  IO :" + _systemIO.Input.FeedingTrackOutIo.index);
                        return false;
                    }
                    if (io == 1)
                    {
                        break;
                    }

                    if (_systemIO.Input.FeedingTrackOutIo2.index != -1)
                    {
                        ret = motion.GetInput(_systemIO.Input.FeedingTrackOutIo2.index, ref io, ref err);
                        if (!ret)
                        {
                            MyLog.ErrLog(" ERR:" + err + "入料轨道出口感应2  IO :" + _systemIO.Input.FeedingTrackOutIo2.index);
                            return false;
                        }
                        if (io == 1)
                        {
                            break;
                        }
                    }
                    if (_systemIO.Input.FeedingTrackOutIo3.index != -1)
                    {
                        ret = motion.GetInput(_systemIO.Input.FeedingTrackOutIo3.index, ref io, ref err);
                        if (!ret)
                        {
                            MyLog.ErrLog(" ERR:" + err + "入料轨道出口感应3  IO :" + _systemIO.Input.FeedingTrackOutIo3.index);
                            return false;
                        }
                        if (io == 1)
                        {
                            break;
                        }
                    }




                    i++;
                    Thread.Sleep(10);
                }
                parameter = new AxisParameter();
                parameter.speed = _sysLRParam.SlowSpeed;

                ret = motion.Move(AxisIX, parameter, _systemParam.TransportLength_IX, false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                i = 0;
                for (; ; )
                {
                    if (RunStopFlag)
                    {
                        return true;
                    }
                    if (_focStop)
                    {
                        return true;
                    }
                    //入料轨道超时时间
                    if (i * 10 >= (int)_sysLRParam.SlowTime)
                    {
                        break;
                    }
                    if (_pause)
                    {
                        //阻塞
                        pauseEvent.WaitOne();
                        i = 0;
                    }
                    if (_emerg)
                    {
                        goto ERR;
                    }
                    i++;
                    Thread.Sleep(10);
                }
                ret = motion.Stop(AxisIX, ref err, 2);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.SetPosition(AxisIX, 0, ref err);

                if (_systemIO.Input.FeedingTrackInIo2.index != -1)
                {
                    ret = motion.GetInput(_systemIO.Input.FeedingTrackInIo2.index, ref io, ref err);
                    if (!ret)
                    {
                        MyLog.ErrLog(" ERR:" + err + "入料轨道入口感应2  IO :" + _systemIO.Input.FeedingTrackInIo2.index);
                        return false;
                    }
                    if (io == 1)
                    {
                        if (_start && !_systemParam.PassMode)
                        {
                            RecvEvent?.Invoke(Lang.T("入料轨道进料卡板，请手动拿出！"), (int)PalletizeEventType.PALLETIZE_LOG);
                            err = (int)SystemErr.Err_Palletize_FeedTrack_Failed;
                            _feedTrackState = FeedState.IDEL;
                            MyLog.ErrLog(" ERR:" + err);
                            goto ERR;
                        }
                    }
                }

                if (_systemIO.Input.FeedingTrackInIo.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.FeedingTrackInIo.index, ref io, ref err);
                    if (!ret)
                    {
                        MyLog.ErrLog(" ERR:" + err + "入料轨道入口感应  IO :" + _systemIO.Input.FeedingTrackInIo.index);
                        return false;
                    }
                    if (io == 1)
                    {
                        if (_start && !_systemParam.PassMode)
                        {
                            RecvEvent?.Invoke(Lang.T("入料轨道进料卡板，请手动拿出！"), (int)PalletizeEventType.PALLETIZE_LOG);
                            err = (int)SystemErr.Err_Palletize_FeedTrack_Failed;
                            _feedTrackState = FeedState.IDEL;
                            MyLog.ErrLog(" ERR:" + err);
                            goto ERR;
                        }
                    }
                }

                if (_start)
                {
                    ret = FeedLeanAgainst(true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = SetFeedCylinderState(true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    Thread.Sleep(200);
                }
                ScanResult = true;
                RecvEvent?.Invoke("入料扫码", (int)PalletizeEventType.Palletize_Scan);
                if (!ScanResult && !_systemParam.TestMode)
                {
                    _feedTrackState = FeedState.IDEL;
                }
                else
                {
                    _feedTrackState = FeedState.PCB_FEED_COMPLETE;
                }
            }

            return ret;
        ERR:
            _feedTrackState = FeedState.IDEL;
            return false;
        }


        /// <summary>
        /// 皮带、轨道运行到末端停止
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool BeltEndStop(ref int err)
        {
            bool ret = true;
            int i = 0;
            uint io = 0;
           
            bool run = false;
            _dischargeTrackState = DischargeState.PCB_OUT;
            _dischargeState = PalletizeDischargeState.IDEL;
            ret = motion.SetPosition(AxisOX, 0, ref err);
            i = 0;
            io = 0;
            run = false;
            AxisParameter parameter = new AxisParameter();
            parameter.speed = _sysLRParam.PcbSpeed;
            ret = motion.Move(AxisOX, parameter, 20000, false, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            for (; ; )
            {
                if (RunStopFlag)
                {
                    return true;
                }
                if (_focStop)
                {
                    return true;
                }
                //入料轨道超时时间
                if (i * 10 >= _systemParam.TimeOut_OX * 1000)
                {
                    ret = motion.Stop(AxisOX, ref err, 2);
                    if (_systemParam.TestMode && _start)
                    {
                        ret = motion.SetPosition(AxisOX, 0, ref err);
                        _dischargeTrackState = DischargeState.DOWN_PCB_OUT_COMPLETE;
                        return true;
                    }
                    else
                    {
                        RecvEvent?.Invoke("出料超时,请检查是否轨道卡板", (int)PalletizeEventType.Discharge_Track_TimeOut_Failed);
                        //err = (int)SystemErr.Err_Palletize_DischargeTimeOut_Failed;
                        ret = motion.SetPosition(AxisOX, 0, ref err);
                        _dischargeTrackState = DischargeState.PCB_OUT_COMPLETE;
                        return true;
                    }

                }
                if (_pause)
                {
                    //阻塞
                    pauseEvent.WaitOne();
                }
                if (_emerg)
                {
                    return false;
                }

                if (_systemIO.Input.OutTrackOutIo.enable)  motion.GetInput(_systemIO.Input.OutTrackOutIo.index, ref io, ref err);
                if (io == 1)
                {
                    ret = motion.Stop(AxisOX, ref err, 2);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    break;
                }
                if (_systemIO.Input.OutTrackOutIo2.enable)  motion.GetInput(_systemIO.Input.OutTrackOutIo2.index, ref io, ref err);
                if (io == 1)
                {
                    ret = motion.Stop(AxisOX, ref err, 2);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    break;
                }
                motion.IsStop(AxisOX, ref run, ref err);
                if (run)
                {
                    motion.GetInput(_systemIO.Input.OutTrackOutIo.index, ref io, ref err);
                  
                    if (io == 1)
                    {
                        RecvEvent?.Invoke("出料轨道末端检测有料，请处理!", (int)PalletizeEventType.Discharge_Track_TimeOut_Failed);
                        ret = motion.SetPosition(AxisOX, 0, ref err);
                        _dischargeTrackState = DischargeState.PCB_OUT_COMPLETE;
                        return true;
                    }
                    break;
                }

                i++;
                Thread.Sleep(10);
            }
            ret = motion.SetPosition(AxisOX, 0, ref err);
            _dischargeTrackState = DischargeState.PCB_OUT_COMPLETE;
            return true;
        }

        /// <summary>
        /// 皮带、轨道运行到末端停止手动出料
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool BeltEndStopByHand(ref int err)
        {
            bool ret = true;
            int i = 0;
            uint io = 0;
            float pos = 0;
            bool run = false;
            _dischargeTrackState = DischargeState.PCB_OUT;
            _dischargeState = PalletizeDischargeState.IDEL;
            ret = motion.SetPosition(AxisOX, 0, ref err);
            i = 0;
            io = 0;
            run = false;
            ret = motion.Move(AxisOX,_systemParam.TransportLength_OX, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            for (; ; )
            {
                if (RunStopFlag)
                {
                    return true;
                }
                if (_focStop)
                {
                    return true;
                }
                //入料轨道超时时间
                if (i * 10 >= _systemParam.TimeOut_OX * 1000)
                {
                    ret = motion.Stop(AxisOX, ref err, 2);
                    if (_systemParam.TestMode && _start)
                    {
                        ret = motion.SetPosition(AxisOX, 0, ref err);
                        _dischargeTrackState = DischargeState.DOWN_PCB_OUT_COMPLETE;
                        return true;
                    }
                    else
                    {
                        RecvEvent?.Invoke("出料超时,请检查是否轨道卡板", (int)PalletizeEventType.Discharge_Track_TimeOut_Failed);
                        ret = motion.SetPosition(AxisOX, 0, ref err);
                        _dischargeTrackState = DischargeState.DOWN_PCB_OUT_COMPLETE;
                        return true;
                    }

                }
                if (_pause)
                {
                    //阻塞
                    pauseEvent.WaitOne();
                }
                if (_emerg)
                {
                    return false;
                }

                if (_systemIO.Input.OutTrackOutIo.enable) motion.GetInput(_systemIO.Input.OutTrackOutIo.index, ref io, ref err);
                if (io == 1)
                {
                    ret = motion.Stop(AxisOX, ref err, 2);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    break;
                }
                if (_systemIO.Input.OutTrackOutIo2.enable) motion.GetInput(_systemIO.Input.OutTrackOutIo2.index, ref io, ref err);
                if (io == 1)
                {
                    ret = motion.Stop(AxisOX, ref err, 2);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    break;
                }
                motion.IsStop(AxisOX, ref run, ref err);
                if (run)
                {
                    motion.GetInput(_systemIO.Input.OutTrackOutIo.index, ref io, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (io == 1)
                    {
                        RecvEvent?.Invoke("出料轨道末端检测有料，请处理!", (int)PalletizeEventType.Discharge_Track_TimeOut_Failed);
                        ret = motion.SetPosition(AxisOX, 0, ref err);
                        _dischargeTrackState = DischargeState.DOWN_PCB_OUT_COMPLETE;
                        return true;
                    }
                    break;
                }

                i++;
                Thread.Sleep(10);
            }
            ret = motion.SetPosition(AxisOX, 0, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            _dischargeTrackState = DischargeState.PCB_OUT_COMPLETE;
            return true;
        }

        /// <summary>
        /// 出料轨道/皮带任务-内部皮带动作对接移载
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool DischargeTrackTask(ref int err)
        {
            bool ret = true;
            err = 0;
            if (_systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.BELT_DISTANCE)
            {
                ret = BeltDistance(_systemParam.TransportInterval_OX, ref err);
            }
            else if (_systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.BELT_END_STOP)
            {
                ret = BeltEndStop(ref err);
            }
            else if (_systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.TRACK_NG_HANDPICKUP)
            {
                ret = BeltEndStop(ref err);

            }
            else if (_systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.BELT_END_STOP_HAND)
            {
                ret = BeltEndStopByHand(ref err);

            }

            return ret;
        }

        /// <summary>
        /// 皮带走固定距离
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool BeltDistance(float value, ref int err)
        {
            bool ret = true;
            int i = 0;
            uint io = 0;
            uint io2 = 0;
            bool run = false;
            float pos = 0;
            _dischargeTrackState = DischargeState.PCB_OUT;
            _dischargeState = PalletizeDischargeState.IDEL;
            float distance = value;
            ret = motion.SetPosition(AxisOX, 0, ref err);
        START:
            i = 0;
            io = 0;
        ;   io2 = 0;
            pos = 0;
            run = false;
            AxisParameter parameter = new AxisParameter();
            parameter.speed = _sysLRParam.PcbSpeed;
            ret = motion.Move(AxisOX, parameter, distance, false, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            for (; ; )
            {
                if (RunStopFlag)
                {
                    return true;
                }
                //入料轨道超时时间
                if (i * 10 >= _systemParam.TimeOut_OX * 1000)
                {
                    ret = motion.Stop(AxisOX, ref err, 2);
                    if (_systemParam.TestMode && _start)
                    {
                        return true;
                    }
                    else
                    {
                        RecvEvent?.Invoke(Lang.T("入料轨道超时"), (int)PalletizeEventType.PALLETIZE_LOG);
                        err = (int)SystemErr.Err_Palletize_DischargeTimeOut_Failed;
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }

                }
                if (_pause)
                {
                    //阻塞
                    pauseEvent.WaitOne();
                }
                if (_emerg)
                {
                    return false;
                }
                if (_systemIO.Input.OutTrackOutIo.enable) motion.GetInput(_systemIO.Input.OutTrackOutIo.index, ref io, ref err);
                if (_systemIO.Input.OutTrackOutIo2.enable) motion.GetInput(_systemIO.Input.OutTrackOutIo2.index, ref io2, ref err);
                if (io == 1 ||io2==1)
                {
                    Thread.Sleep(100);
                    if (_systemIO.Input.OutTrackOutIo.enable) motion.GetInput(_systemIO.Input.OutTrackOutIo.index, ref io, ref err);
                    if (_systemIO.Input.OutTrackOutIo2.enable) motion.GetInput(_systemIO.Input.OutTrackOutIo2.index, ref io2, ref err);
                    if (io == 1 ||io2==1)
                    {
                        ret = motion.Stop(AxisOX, ref err, 2);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        ret = motion.GetPosition(AxisOX, ref pos, ref err);
                        if (Math.Abs(pos - distance) < 1 || pos > distance)
                        {
                            beltPos = 0;
                        }
                        else
                        {
                            beltPos = distance - pos;
                            for (; ; )
                            {
                                if (RunStopFlag)
                                {
                                    return true;
                                }
                                if (_emerg)
                                {
                                    return false;
                                }
                                if (_systemIO.Input.OutTrackOutIo.enable) motion.GetInput(_systemIO.Input.OutTrackOutIo.index, ref io, ref err);
                                if (_systemIO.Input.OutTrackOutIo2.enable) motion.GetInput(_systemIO.Input.OutTrackOutIo2.index, ref io2, ref err);

                                if (io == 0 && io2 == 0)
                                {
                                    Thread.Sleep(20);
                                    goto START;
                                }
                                Thread.Sleep(10);
                            }
                        }
                        break;
                    }
                }
                motion.IsStop(AxisOX, ref run, ref err);
                if (run)
                {
                    ret = motion.GetPosition(AxisOX, ref pos, ref err);
                    if (Math.Abs(pos - distance) < 1 || pos > distance)
                    {
                        beltPos = 0;
                    }
                    else
                    {
                        beltPos = distance - pos;
                        for (; ; )
                        {
                            if (RunStopFlag)
                            {
                                return true;
                            }

                            if (_systemIO.Input.OutTrackOutIo.enable) motion.GetInput(_systemIO.Input.OutTrackOutIo.index, ref io, ref err);
                            if (_systemIO.Input.OutTrackOutIo2.enable) motion.GetInput(_systemIO.Input.OutTrackOutIo2.index, ref io2, ref err);



                            if (io == 0 && io2==0 )
                            {
                                goto START;
                            }
                            Thread.Sleep(10);
                        }
                    }
                    break;
                }

                i++;
                Thread.Sleep(10);
            }
            ret = motion.SetPosition(AxisOX, 0, ref err);
            _dischargeTrackState = DischargeState.DOWN_PCB_OUT_COMPLETE;
            return true;
        }
        /// <summary>
        /// 出料皮带一直运行
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool BeltKeepRun(ref int err)
        {
            bool ret = true;
            err = 0;
            _dischargeTrackState = DischargeState.PCB_OUT;
            _dischargeState = PalletizeDischargeState.IDEL;
            ret = motion.Stop(AxisOX, ref err, 2);
            ret = motion.SetPosition(AxisOX, 0, ref err);

            ret = motion.Move(AxisOX, _systemParam.TransportLength_OX, false, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            Thread.Sleep(200);
            _dischargeTrackState = DischargeState.DOWN_PCB_OUT_COMPLETE;
            return ret;
        }

        /// <summary>
        /// 单气缸出料
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool SingleCylinderDischarge(ref int err)
        {
            bool ret = true;
            err = 0;
            int i = 0;
            uint io = 0;
            _dischargeTrackState = DischargeState.PCB_OUT;
            _dischargeState = PalletizeDischargeState.IDEL;
            if (_systemIO.Output.Cylinder_Discharge_Open.enable)
            {
                ret = motion.SetOutput(_systemIO.Output.Cylinder_Discharge_Open.index, 1, ref err);
                ret = motion.SetOutput(_systemIO.Output.Cylinder_Discharge_Close.index, 0, ref err);
            }
            //等待气缸到位
            for (; ; )
            {
                if (RunStopFlag)
                {
                    return true;
                }
                //出料超时时间
                if (i * 10 >= 10 * 1000)
                {
                    RecvEvent?.Invoke("出料超时,请检查出料气缸出料出口感应器", (int)PalletizeEventType.Discharge_Track_TimeOut_Failed);
                    _dischargeTrackState = DischargeState.PCB_OUT_COMPLETE;
                    MyLog.ErrLog(" ERR:" + "出料超时");
                    return false;
                }
                if (_pause)
                {
                    //阻塞
                    pauseEvent.WaitOne();
                }
                if (_emerg)
                {
                    return false;
                }
                motion.GetInput(_systemIO.Input.Cylinder_Discharge_Open.index, ref io, ref err);
                if (io == 1)
                {
                    break;
                }

                i++;
                Thread.Sleep(10);

            }

            _dischargeTrackState = DischargeState.PCB_OUT_COMPLETE;
            return ret;
        }

        /// <summary>
        /// 单气缸出料缩回
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool SingleCylinderRetract(ref int err)
        {
            bool ret = true;
            err = 0;
            int i = 0;
            uint io = 0;
            if (_systemIO.Output.Cylinder_Discharge_Close.enable)
            {
                ret = motion.SetOutput(_systemIO.Output.Cylinder_Discharge_Close.index, 1, ref err);
                ret = motion.SetOutput(_systemIO.Output.Cylinder_Discharge_Open.index, 0, ref err);
            }
            //等待气缸到位
            for (; ; )
            {
                if (RunStopFlag)
                {
                    return true;
                }
                //出料超时时间
                if (i * 10 >= 10 * 1000)
                {
                    RecvEvent?.Invoke("出料超时,请检查出料气缸出料入口感应器", (int)PalletizeEventType.Discharge_Track_TimeOut_Failed);
                    _dischargeTrackState = DischargeState.IDEL;
                    MyLog.ErrLog(" ERR:" + "出料超时");
                    return false;
                }
                if (_pause)
                {
                    //阻塞
                    pauseEvent.WaitOne();
                }
                if (_emerg)
                {
                    return false;
                }
                motion.GetInput(_systemIO.Input.Cylinder_Discharge_Close.index, ref io, ref err);
                if (io == 1)
                {
                    break;
                }

                i++;
                Thread.Sleep(10);

            }

            _dischargeTrackState = DischargeState.DOWN_PCB_OUT_COMPLETE;
            return ret;
        }



        /// <summary>        
        /// 出料皮带对接外部信号
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool BeltExternalSignal(ref int err)
        {
            bool ret = true;
            err = 0;
            int i = 0;
            uint io = 0;
           
            _dischargeTrackState = DischargeState.PCB_OUT;
            _dischargeState = PalletizeDischargeState.IDEL;
            ret = motion.Stop(AxisOX, ref err, 2);
            ret = motion.SetPosition(AxisOX, 0, ref err);

            ret = motion.Move(AxisOX, 20000, false, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            if (_systemParam.TestMode && _start)
            {
                ret = motion.WaitAxis(AxisOX, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = motion.SetPosition(AxisOX, 0, ref err);
                _dischargeTrackState = DischargeState.PCB_OUT_COMPLETE;
                return true;
            }
            for (; ; )
            {
                if (RunStopFlag)
                {
                    return true;
                }
                //出料超时时间
                if (i * 10 >= _systemParam.TimeOut_OX * 1000)
                {
                    ret = motion.Stop(AxisOX, ref err, 2);
                    if (_systemParam.TestMode && _start)
                    {
                        ret = motion.SetPosition(AxisOX, 0, ref err);
                        _dischargeTrackState = DischargeState.PCB_OUT_COMPLETE;
                        return true;
                    }
                    else
                    {
                        RecvEvent?.Invoke(Lang.T("入料轨道超时"), (int)PalletizeEventType.PALLETIZE_LOG);
                        err = (int)SystemErr.Err_Palletize_DischargeTimeOut_Failed;
                        MyLog.ErrLog(" ERR:" + err);
                        RecvEvent?.Invoke("出料超时,请检查是否轨道卡板", (int)PalletizeEventType.Discharge_Track_TimeOut_Failed);
                        _dischargeTrackState = DischargeState.DOWN_PCB_OUT_COMPLETE;
                        return true;
                    }

                }
                ret = motion.GetInput(_systemIO.Input.PushAllow.index, ref io, ref err);
                if (io == 0)
                {
                    ret = motion.Stop(AxisOX, ref err, 2);
                    break;
                }
                Thread.Sleep(20);
            }
            //获取出料出口信号
            motion.GetInput(_systemIO.Input.OutTrackOutIo.index, ref io, ref err);
        ;

            if (io == 1 )
            {
                RecvEvent?.Invoke(Lang.T("检测到出料口感应有信号，请打开安全门取出卡板!"), (int)PalletizeEventType.DISCHARGE_FAIL);
            }
            ret = motion.SetPosition(AxisOX, 0, ref err);
            _dischargeTrackState = DischargeState.PCB_OUT_COMPLETE;
            return ret;
        }
        /// <summary>
        /// 出料皮带中间防呆感应器-防呆用
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool BeltMiddleWaitSignal(ref int err)
        {
            bool ret = true;
            err = 0;

            bool stop = false;
            uint io1 = 0;
            uint io2 = 0;

            ret = motion.Stop(AxisOX, ref err, 2);
            ret = motion.SetPosition(AxisOX, 0, ref err);

            ret = motion.Move(AxisOX, _systemParam.TransportLength_OX, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }


            for (; ; )
            {
                if (RunStopFlag)
                {
                    return true;
                }

                if (_focStop)
                {
                    return true;
                }
                if (_pause)
                {
                    //阻塞
                    pauseEvent.WaitOne();
                }
                if (_emerg)
                {
                    return false;
                }
                if (_systemIO.Input.OutTrackOutIo.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.OutTrackOutIo.index, ref io1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (_systemIO.Input.OutTrackOutIo2.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.OutTrackOutIo2.index, ref io2, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (io1 == 1 || io2 == 1)
                {
                    ret = motion.Stop(AxisOX, ref err, 2);
                    break;
                }

                motion.IsStop(AxisOX, ref stop, ref err);
                if (stop)
                {
                    break;
                }
                Thread.Sleep(10);
            }
            ret = motion.SetPosition(AxisOX, 0, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            return ret;
        }

        /// <summary>
        /// 出料皮带中间防呆感应器
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool BeltMiddleSignal(ref int err)
        {
            bool ret = true;
            err = 0;

            bool stop = false;
            uint io1 = 0;
            uint io2 = 0;
     
            _dischargeTrackState = DischargeState.PCB_OUT;
            _dischargeState = PalletizeDischargeState.IDEL;
            ret = motion.Stop(AxisOX, ref err, 2);
            ret = motion.SetPosition(AxisOX, 0, ref err);
            if (_systemParam.TestMode && _start)
            {
                ret = motion.Move(AxisOX, 200, false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            else
            {
                ret = motion.Move(AxisOX, _systemParam.TransportLength_OX, false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            if (_systemParam.TestMode && _start)
            {
                ret = motion.WaitAxis(AxisOX, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = motion.SetPosition(AxisOX, 0, ref err);
                _dischargeTrackState = DischargeState.DOWN_PCB_OUT_COMPLETE;
                return true;
            }
            for (; ; )
            {
                if (RunStopFlag)
                {
                    return true;
                }

                if (_focStop)
                {
                    return true;
                }
                if (_pause)
                {
                    //阻塞
                    pauseEvent.WaitOne();
                }
                if (_emerg)
                {
                    return false;
                }
                ////出料超时时间
                //if (i * 10 >= _systemParam.TimeOut_OX * 1000)
                //{
                //    ret = motion.Stop(AxisOX, ref err, 2);
                //    if (_systemParam.TestMode && _start)
                //    {
                //        ret = motion.SetPosition(AxisOX, 0, ref err);
                //        _dischargeTrackState = DischargeState.DOWN_PCB_OUT_COMPLETE;
                //        return true;
                //    }
                //    else
                //    {
                //        RecvEvent?.Invoke(System.Windows.Application.Current.Resources["Pall_mes1"] as string, (int)PalletizeEventType.PALLETIZE_LOG);
                //        err = (int)SystemErr.Err_Palletize_DischargeTimeOut_Failed;
                //        MyLog.ErrLog(" ERR:" + err);
                //        RecvEvent?.Invoke("出料超时,请检查是否轨道卡板", (int)PalletizeEventType.Discharge_Track_TimeOut_Failed);
                //        _dischargeTrackState = DischargeState.DOWN_PCB_OUT_COMPLETE;
                //        return true;
                //    }

                //}

                if (_systemIO.Input.OutTrackOutIo.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.OutTrackOutIo.index, ref io1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (_systemIO.Input.OutTrackOutIo2.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.OutTrackOutIo2.index, ref io2, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (io1 == 1 || io2 == 1)
                {
                    ret = motion.Stop(AxisOX, ref err, 2);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    break;
                }

                motion.IsStop(AxisOX, ref stop, ref err);
                if (stop)
                {
                    break;
                }
                Thread.Sleep(10);
            }
            ret = motion.SetPosition(AxisOX, 0, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            _dischargeTrackState = DischargeState.DOWN_PCB_OUT_COMPLETE;
            return ret;
        }

        /// <summary>
        /// 出料轨道/皮带任务-对接外部下游出料允许信号
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool DischargeTrackOutTask(ref int err)
        {
            bool ret = true;
            err = 0;
            _dischargeTrackState = DischargeState.DOWN_PCB_OUT;
            ret = motion.SetPosition(AxisOX, 0, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            AxisParameter parameter = new AxisParameter();
            parameter.speed = _sysLRParam.PcbSpeed;
            ret = motion.Move(AxisOX, parameter, _systemParam.TransportLength_OX, false, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = motion.WaitAxis(AxisOX, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            uint io = 0;

            //获取出料出口信号
            if (_systemIO.Input.OutTrackOutIo.enable) motion.GetInput(_systemIO.Input.OutTrackOutIo.index, ref io, ref err);
            if (_systemIO.Input.OutTrackOutIo2.enable) motion.GetInput(_systemIO.Input.OutTrackOutIo2.index, ref io, ref err);


            if (io == 1 )
            {
                RecvEvent?.Invoke(Lang.T("检测到出料口感应有信号，请打开安全门取出卡板!"), (int)PalletizeEventType.DISCHARGE_FAIL);
            }
            ret = motion.SetPosition(AxisOX, 0, ref err);
            _dischargeTrackState = DischargeState.DOWN_PCB_OUT_COMPLETE;
            return ret;
        }

        /// <summary>
        /// 出料轨道/皮带任务-手动出料
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool DischargeTrackOutByHand(ref int err)
        {
            bool ret = true;
            err = 0;
            int i = 0;
            uint io = 0;
            bool run = false;
            _dischargeTrackState = DischargeState.DOWN_PCB_OUT;

            //AxisParameter parameter = new AxisParameter();
            //parameter.speed = _sysLRParam.PcbSpeed;
            ret = motion.Move(AxisOX, _systemParam.TransportLength_OX, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            for (; ; )
            {
                if (RunStopFlag)
                {
                    return true;
                }
                if (_focStop)
                {
                    return true;
                }
                //入料轨道超时时间
                if (i * 10 >= _systemParam.TimeOut_OX * 1000)
                {
                    ret = motion.Stop(AxisOX, ref err, 2);
                    if (_systemParam.TestMode && _start)
                    {
                        ret = motion.SetPosition(AxisOX, 0, ref err);
                        _dischargeTrackState = DischargeState.DOWN_PCB_OUT_COMPLETE;
                        return true;
                    }
                    else
                    {
                        ret = motion.SetPosition(AxisOX, 0, ref err);
                        _dischargeTrackState = DischargeState.DOWN_PCB_OUT_COMPLETE;
                        return true;
                    }

                }
                if (_pause)
                {
                    //阻塞
                    pauseEvent.WaitOne();
                }
                if (_emerg)
                {
                    return false;
                }

                if (_systemIO.Input.OutTrackOutIo.enable) motion.GetInput(_systemIO.Input.OutTrackOutIo.index, ref io, ref err);
                if (io == 1)
                {
                    ret = motion.Stop(AxisOX, ref err, 2);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    RecvEvent?.Invoke("出料轨道末端检测有料，请处理!", (int)PalletizeEventType.Discharge_Track_TimeOut_Failed);
                    ret = motion.SetPosition(AxisOX, 0, ref err);
                    _dischargeTrackState = DischargeState.DOWN_PCB_OUT_COMPLETE;
                    return true;
                }
                io = 0;
                if (_systemIO.Input.OutTrackOutIo2.enable) motion.GetInput(_systemIO.Input.OutTrackOutIo2.index, ref io, ref err);
                if (io == 1)
                {
                    ret = motion.Stop(AxisOX, ref err, 2);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    RecvEvent?.Invoke("出料轨道末端检测有料，请处理!", (int)PalletizeEventType.Discharge_Track_TimeOut_Failed);
                    ret = motion.SetPosition(AxisOX, 0, ref err);
                    _dischargeTrackState = DischargeState.DOWN_PCB_OUT_COMPLETE;
                    return true;
                }
                motion.IsStop(AxisOX, ref run, ref err);
                if (run)
                {
                    motion.GetInput(_systemIO.Input.OutTrackOutIo.index, ref io, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (io == 1)
                    {
                        RecvEvent?.Invoke("出料轨道末端检测有料，请处理!", (int)PalletizeEventType.Discharge_Track_TimeOut_Failed);
                        ret = motion.SetPosition(AxisOX, 0, ref err);
                        _dischargeTrackState = DischargeState.DOWN_PCB_OUT_COMPLETE;
                        return true;
                    }
                    break;
                }

                i++;
                Thread.Sleep(10);
            }
            ret = motion.SetPosition(AxisOX, 0, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            _dischargeTrackState = DischargeState.DOWN_PCB_OUT_COMPLETE;
            return true;
        }
        /// <summary>
        /// 设置入料轨道阻挡气缸状态
        /// </summary>
        /// <param name="state"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool SetFeedBlockingCylinderState(bool state, ref int err)
        {
            uint io1 = 1;
            bool ret = true;
            if (state) io1 = 0;
            if (_systemIO.Output.PCB_IN_cylinder_Open_Out.enable)
            {
                ret = motion.SetOutput(_systemIO.Output.PCB_IN_cylinder_Open_Out.index, io1, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            return true;
        }

        /// <summary>
        /// 获取入料阻挡气缸状态
        /// </summary>
        /// <param name="state"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool GetFeedBlockingCylinderState(ref bool up, ref bool down, ref int err)
        {

            //双气缸
            down = false;
            up = false;
            uint io1 = 0;
            bool ret = true;
            if (_systemIO.Input.PCB_IN_Blocking_Cylinder_Up.enable)
            {
                ret = motion.GetInput(_systemIO.Input.PCB_IN_Blocking_Cylinder_Up.index, ref io1, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            if (io1 == 0)
            {
                up = false;
            }
            else
            {
                up = true;
            }

            io1 = 0;

            if (_systemIO.Input.PCB_IN_Blocking_Cylinder_Down.enable)
            {
                ret = motion.GetInput(_systemIO.Input.PCB_IN_Blocking_Cylinder_Down.index, ref io1, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            if (io1 == 0)
            {
                down = false;
            }
            else
            {
                down = true;
            }

            return true;
        }
        /// <summary>
        /// 设置入料升降气缸状态
        /// </summary>
        /// <param name="state"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool SetFeedCylinderState( bool state, ref int err)
        {
            uint io1 = 0;
            bool ret = true;
            if (state) io1 = 1;
            if (_systemIO.Output.PCB_IN_cylinder.enable)
            {
                ret = motion.SetOutput(_systemIO.Output.PCB_IN_cylinder.index,  io1, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            return true;
        }

        /// <summary>
        /// 获取入料升降气缸状态
        /// </summary>
        /// <param name="state"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool GetFeedCylinderState(ref bool up, ref bool down, ref int err)
        {

            //双气缸
            down = false;
            up = false;
            uint io1 = 0;
            bool ret = true;
            if (_systemIO.Input.PCB_IN_Cylinder_Up.enable)
            {
                ret = motion.GetInput(_systemIO.Input.PCB_IN_Cylinder_Up.index, ref io1, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            if(io1 ==0)
            {
                up = false;
            }
            else
            {
                up = true;
            }

            io1 = 0;

            if (_systemIO.Input.PCB_IN_Cylinder_Down.enable)
            {
                ret = motion.GetInput(_systemIO.Input.PCB_IN_Cylinder_Down.index, ref io1, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            if (io1 == 0)
            {
                down = false;
            }
            else
            {
                down = true;
            }

            return true;
        }

        /// <summary>
        /// 内部治具对接下游设备出料
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool DischargePlatOutTask(ref int err)
        {
            bool ret = true;
            err = 0;
            _dischargeState = PalletizeDischargeState.IDEL;
            _dischargeTrackState = DischargeState.PCB_OUT;

            ret = motion.Move(AxisOP, _systemParam.OPOutPos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = motion.WaitAxis(AxisOP, _systemParam.OPOutPos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            _dischargeTrackState = DischargeState.PCB_OUT_COMPLETE;
            return ret;
        }

        /// <summary>
        /// 内部治具对接下游设备平台回到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool DischargePlatReturn(ref int err)
        {
            bool ret = true;
            err = 0;
            _dischargeTrackState = DischargeState.DOWN_PCB_OUT;

            ret = motion.Move(AxisOP, _systemParam.OPPutPos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = motion.WaitAxis(AxisOP, _systemParam.OPPutPos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            _dischargeTrackState = DischargeState.DOWN_PCB_OUT_COMPLETE;
            return ret;
        }

        #endregion

        #region 入料移载任务

        /// <summary>
        /// 入料取料任务
        /// </summary>
        /// <param name="index"></param>
        /// <param name="turn"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool PcbaInTask(int index, ref bool turn, ref int err)
        {
            bool ret;
            //int repeatCnt = 0;
            turn = false;
            //float upPos = 0;
            int positionPlateDetectionCnt = 3;// 置板侦测次数
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            _state = TaskState.WORK;
            _feedState = PalletizeFeedState.PCB_TASK_IN;
            //连续入料模式
            if(_systemParam.KeepFeed )
            {
                _StopFeedBoard2 = true;
                //靠板
                ret = FeedLeanAgainst(true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            CoordSystem coord = _sysLRParam.PosIn;
            string[] VacuumList = GetVacuumList(coord.vacuumNum);
            //入料真空模式
            VacuumList = JudgeWasteVacuum(VacuumList);
            //coord.vacuumNum ="";
            //for (int i=0;i< VacuumList.Count();i++)
            //{
            //    if(i< VacuumList.Count()-1)
            //    coord.vacuumNum += VacuumList[i] + ",";
            //    else
            //        coord.vacuumNum += VacuumList[i] ;
            //}
            //关闭真空
            for (int i = 0; i < VacuumList.Length; i++)
            {
                //关闭真空破
                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[i]), false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                //关闭真空吸
                ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[i]), false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            ret = MoveToPcbInPos(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            //20260831 打开夹爪 
            ret = SwitchCJState(false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //REPEAT:

            #region 1.开移载吸嘴气缸->2.下Z轴->3.开真空吸并检查真空信号->失败则重试到1,成功则到4->4.发送取板到位给PLC->5.缓收Z轴->6.通知PLC取板完成->7.收Z轴升气缸
            StartInspectPosPlateDet();// 开启置板侦测
            err = 0;
            //下降移载气缸
            ret = SwitchPalletizeIn(false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            Console.WriteLine("Switch Palletize In");

            //Z轴下降到减速位置 这里的位置需要确认
            float decPos = coord.MZ.pos > _systemParam.PcbUpDecPos_MZ ? coord.MZ.pos - _systemParam.PcbUpDecPos_MZ : coord.MZ.pos;

            ret = motion.Move(coord.MZ.num, decPos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, decPos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            Console.WriteLine("Move MZ");

            // Z轴减速运动到位
            AxisParameter parameter = new AxisParameter();
            parameter.speed = _systemParam.PcbDecSpeed_MZ;
            ret = motion.Move(coord.MZ.num, parameter, coord.MZ.pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, coord.MZ.pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            Console.WriteLine("Move MZ 2");

            StopInspectPosPlateDet();// 停止置板侦测

            // 置板侦侧,在运动过程中有触发置板侦测
            if (_isTriggerPositionPlateDetectionAlm)
            {
                positionPlateDetectionCnt--;
                // 升Z轴
                ret = motion.Move(coord.MZ.num, 0, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                RecvEvent?.Invoke(Lang.T("打开报警"), (int)PalletizeEventType.OPEN_BUZZER);
                if (positionPlateDetectionCnt < 0) goto ERR;
                ret = FeedLeanAgainst(false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                // 弹窗确认
                //添加消息提示机制
                //MessageResult r = MessageWindow.ShowDialog("入料取料时,置板侦测信号触发,请处理后点YES重试", MessageButton.YesNo);
                RecvEvent?.Invoke(Lang.T("入料取料时,置板侦测信号触发,请打开安全门手动取出!"), (int)PalletizeEventType.FEED_PLATEDETEC);
                ret = SetFeedCylinderState(false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                _feedTrackState = FeedState.IDEL;
                _feedState = PalletizeFeedState.IDEL;
           
                _state = TaskState.STANDBY;
                return ret;

            }

            //判断类型  --当前类型默认 废料真空吸板 
            if (_systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.EX_FIXTURE2_TRANSPORT)
            {
                //关闭真空破
                ret = SwitchVacuumBreak(0, false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                //打开真空吸
                ret = SwitchVacuumSuction(0, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else
            {
                //打开真空吸嘴
                for (int i = 0; i < VacuumList.Length; i++)
                {
                    //关闭真空破
                    ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[i]), false, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    //打开真空吸
                    ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[i]), true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }
            Console.WriteLine("Open Vacuum");

            Thread.Sleep(_systemParam.VacuumOpenTime * 100); //真空吸附时间

            err = 0;

            ret = FeedLeanAgainst(false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //20260831
            ret = SwitchCJState(true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //真空吸附检测
            uint ioValue = 0;

            if (_systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.EX_FIXTURE2_TRANSPORT)
            {
                ioValue = 0;
                ret = CheckVacuum(0, ref ioValue, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (ioValue != 1)
                {
                    err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                }
            }
            else
            {
                //获取真空编号 
                for (int i = 0; i < VacuumList.Length; i++)
                {
                    ioValue = 0;
                    ret = CheckVacuum(Convert.ToInt32(VacuumList[i]), ref ioValue, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    if (ioValue != 1)
                    {
                        err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                        MyLog.ErrLog(" ERR:" + err);
                        break;
                    }
                }
            }
            if (err == (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed)
            {
                //关闭真空
                for (int i = 0; i < VacuumList.Length; i++)
                {
                    //关闭真空吸
                    ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[i]), false, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    Thread.Sleep(_systemParam.VacuumOpenTime * 100); //真空吸附时间
                    //打开真空破
                    ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[i]), true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    Thread.Sleep(_systemParam.VacuumOpenTime * 100); //真空吸附时间
                    //关闭真空破
                    ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[i]), false, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    
                }

                Thread.Sleep(_systemParam.VacuumOpenTime * 100); //真空吸附时间

                //上升
                ret = motion.Move(coord.MZ.num, 0, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                //上升气缸
                ret = SwitchPalletizeIn(true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                RecvEvent?.Invoke(Lang.T("入料取板失败，真空检测异常，请先打开安全门拿走当前入料轨道产品，然后检查真空！"), (int)PalletizeEventType.TASKIN_FAIL);
                ret = SetFeedCylinderState(false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                _feedTrackState = FeedState.IDEL;
                _feedState = PalletizeFeedState.IDEL;

                _state = TaskState.STANDBY;
                return ret;
            }

            //真空吸附检测，缓上升后真空吸附检测
            //上升
            ret = motion.Move(coord.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //上升气缸
            ret = SwitchPalletizeIn(true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            if (_systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.EX_FIXTURE2_TRANSPORT)
            {
                ioValue = 0;
                ret = CheckVacuum(0, ref ioValue, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (ioValue != 1)
                {
                    err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                }
            }
            else
            {
                //获取真空编号 
                for (int i = 0; i < VacuumList.Length; i++)
                {
                    ioValue = 0;
                    ret = CheckVacuum(Convert.ToInt32(VacuumList[i]), ref ioValue, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    if (ioValue != 1)
                    {
                        err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                        MyLog.ErrLog(" ERR:" + err);
                        break;
                    }
                }
            }
            //吸附真空检测失败逻辑
            if (err == (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed)
            {
                RecvEvent?.Invoke(Lang.T("入料取板失败，真空检测异常，请先打开安全门拿走当前入料轨道产品，然后检查真空！"), (int)PalletizeEventType.TASKIN_FAIL);
                ret = SetFeedCylinderState(false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                _feedTrackState = FeedState.IDEL;
                _feedState = PalletizeFeedState.IDEL;

                _state = TaskState.STANDBY;
                return ret;
            }

            Console.WriteLine("Check Vacuum");

            ret = SetFeedCylinderState(false, ref err);
            //Thread.Sleep(200);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //上升Z轴
            ret = motion.Move(coord.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            if (_systemParam.KeepFeed)
            {
                _StopFeedBoard2 = false;
                if (!_feedBoard2)
                {
                    //通知上游入料允许
                    ret = FeedAllowance(true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }
            else
            {
                //通知上游入料允许
                ret = FeedAllowance(true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            //上升移载气缸
            ret = SwitchPalletizeIn(true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            #endregion
            _feedTrackState = FeedState.IDEL;
            _feedState = PalletizeFeedState.PCB_TASK_IN_COMPLETE;

            _state = TaskState.STANDBY;
            return ret;
        ERR:
            SetFeedCylinderState(false, ref err);
            StopInspectPosPlateDet();
            _state = TaskState.STANDBY;
            return false;
        }

        /// <summary>
        /// 入料置料任务
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool MaterialTask(int index, bool turn, ref int err)
        {
            bool ret = true;
            err = 0;
            _state = TaskState.WORK;
            _feedState = PalletizeFeedState.PCB_TASK_MATERIAL_PLACEMENT;

            //1.开移载吸嘴气缸->2.下Z轴->3.开真空吸并检查真空信号->失败则重试到1,成功则到4->4.发送取板到位给PLC->5.缓收Z轴->6.通知PLC取板完成->7.收Z轴升气缸
            //置料前检测
            RecvEvent(index.ToString(), (int)PalletizeEventType.MATERIALTAKE_PLAT_CHECK);
            #region 置料到平台
            List<CoordSystem> coords = new List<CoordSystem>();
            if (index == _leftPlat.PlatName)//左平台取料
            {
                coords = _sysLRParam.LeftPlaInPos;
                _PlatOneState = PlatState.PCB_TASK_MATERIAL_PLACEMENT;
            }
            else if (index == _rightPlat.PlatName)
            {
                coords = _sysLRParam.RightPlaInPos;
                _PlatTwoState = PlatState.PCB_TASK_MATERIAL_PLACEMENT;
            }
            //临时开发逻辑
            if (_systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.EX_FIXTURE2_TRANSPORT)
            {
                uint io = 0;
                ret = motion.GetInput(_systemIO.Input.TransportPlat.index, ref io, ref err);
                if (io == 1)
                {
                    //判定中转平台是否有料
                    ret = MaterialByTransport(index, coords, turn, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    ret = MaterialByOut(index, coords, turn, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }
            else
            {
                ret = MaterialPlacement(index, coords, turn, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            PlatInCnt++;
            if (PlatInCnt == coords.Count)
            {
                PlatInCnt = 0;
                //置料后检测
                RecvEvent(index.ToString(), (int)PalletizeEventType.MATERIALTAKE_CHECK);
                RecvEvent(index.ToString(), (int)PalletizeEventType.MATERIALTAKE_CHECK_BY_DETECTOR);
                if (index == _rightPlat.PlatName)//左平台取料
                {
                    if (PType == PalletizeType.Double_Palletize)
                    {
                        //退回到待机位
                        ret = XAxisSafeFun(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        //当前写法会加快节拍 但有安全隐患
                        Thread.Sleep(30);
                        _feedState = PalletizeFeedState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE;
                        ret = XAxisSafeWait(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }
                    else
                    {
                        _feedState = PalletizeFeedState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE;
                    }
                }
                else if (index == _leftPlat.PlatName)
                {
                    _feedState = PalletizeFeedState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE;

                    if (PType == PalletizeType.Double_Palletize)
                    {
                        ret = XAxisSafeFun(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        ret = XAxisSafeWait(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }
                }

                //刷新状态 来料任务状态


                if (!_systemParam.PassMode)
                {
                    if (index == _leftPlat.PlatName)
                    {
                        if (_materialFail || MaterialState)
                        {
                            _PlatOneState = PlatState.IDEL;
                        }
                        else
                        {
                            if (_dischargeState == PalletizeDischargeState.PCB_TASK_MATERIAL_COMPLETE)
                            {
                                _inMaterial = true;
                                _PlatOneState = PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE;
                                if (_systemParam.NotDropWaste)
                                {
                                    _leftPlat.TransferLoadComplete();
                                }
                            }
                            else
                            {
                                _PlatOneState = PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE;
                                _leftPlat.TransferLoadComplete();
                            }
   
                        }
                    }
                    else if (index == _rightPlat.PlatName)
                    {
                        if (_materialFail || MaterialState)
                        {
                            _PlatTwoState = PlatState.IDEL;
                        }
                        else
                        {
                            if (_dischargeState == PalletizeDischargeState.PCB_TASK_MATERIAL_COMPLETE)
                            {
                                _inMaterial = true;
                                _PlatTwoState = PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE;
                                if (_systemParam.NotDropWaste)
                                {
                                    _rightPlat.TransferLoadComplete();
                                }
                            }
                            else
                            {
                                _PlatTwoState = PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE;
                                _rightPlat.TransferLoadComplete();
                            }
                        }
                    }
                }
                else
                {
                    if (index == _leftPlat.PlatName)
                    {
                        if (_materialFail || MaterialState)
                        {
                            _PlatOneState = PlatState.IDEL;
                            _leftPlat.CurrPlatSatus = Seprays.Platform.PlatState.Idel;
                        }
                        else
                        {
                            _PlatOneState = PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE;
                            _leftPlat.CurrPlatSatus = Seprays.Platform.PlatState.Complete;
                        }
                    }
                    else if (index == _rightPlat.PlatName)
                    {
                        if (_materialFail || MaterialState)
                        {
                            _PlatTwoState = PlatState.IDEL;
                            _rightPlat.CurrPlatSatus = Seprays.Platform.PlatState.Idel;
                        }
                        else
                        {
                            _PlatTwoState = PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE;
                            _rightPlat.CurrPlatSatus = Seprays.Platform.PlatState.Complete;
                        }
                    }
                }

            }
            #endregion 置料到平台
            _state = TaskState.STANDBY;
            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }
        /// <summary>
        /// 运动到PCB入料位
        /// </summary>
        /// <returns></returns>
        public virtual bool MoveToPcbInPos(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            CoordSystem coord = _sysLRParam.PosIn;
            // 判断当前坐标是否在入料位,是则返回true
            if (!JudgeAxisPosIsInPlace(coord, out bool isInPlace, ref err)) goto ERR;
            if (isInPlace) return true;

            //先把Z轴上升
            bool ret = motion.Move(coord.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //如果存在MY轴和MR轴 先在安全工作范围内旋转R轴 
            if (coord.MX.enable && coord.MR.enable && coord.MY.enable)
            {
                bool rotateR = false;
                ret = SafetyMoveLogic(coord, _systemParam.WorkPos_MX, _systemParam.WorkPos_MY,
                            _systemParam.SafeRevolve_MX, _systemParam.SafeRevolve_MY, ref rotateR, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                if (rotateR)
                {
                    //判定到达位置
                    float targetPos_MX = _systemParam.WorkPos_MX > coord.MX.pos ? _systemParam.WorkPos_MX : coord.MX.pos;
                    float targetPos_MY = _systemParam.WorkPos_MY > coord.MY.pos ? _systemParam.WorkPos_MY : coord.MY.pos;

                    //旋转R轴
                    int[] axisList = { coord.MX.num, coord.MY.num };
                    float[] posList = { targetPos_MX, targetPos_MY };

                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }

            //移动到 取料位
            if (coord.MY.enable)
            {
                int[] axisList = { coord.MX.num, coord.MY.num };
                float[] posList = { coord.MX.pos, coord.MY.pos };

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else
            {
                ret = motion.Move(coord.MX.num, coord.MX.pos, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(coord.MX.num, coord.MX.pos, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            return true;

        ERR:
            _state = TaskState.STANDBY;
            return false;
        }

        /// <summary>
        /// 置料动作
        /// </summary>
        /// <param name="index"></param>
        /// <param name="coords"></param>
        /// <param name="turn"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        protected virtual bool MaterialPlacement(int index, List<CoordSystem> coords, bool turn, ref int err)
        {
            Console.WriteLine("置料动作");
            bool ret = true;
            _materialFail = false;
            int PositionPlateDetectionCnt = 3;// 置板侦侧失败次数
            CoordSystem coord = _sysLRParam.PosIn;
         
            string[] VacuumList = GetVacuumList(coord.vacuumNum);//coord.vacuumNum.Split(',');
            VacuumList = JudgeWasteVacuum(VacuumList);


            // 只适用于单个废料真空的情况
            //if (_systemParam.NotDropWaste)
            //{
            //    List<string> tmp = VacuumList.ToList();
            //    tmp.Remove("0");
            //    VacuumList = tmp.ToArray();
            //}
            //这里的轴逻辑会比较复杂一些 
            // MX MY MZ MR
            //MX MZ Y
            //其他待定  需要考虑一下 有没有 MX MX Y MR 
            //后面机型如果轴变化太多兼容逻辑不方便就直接重载 不再追加逻辑了 
            if (coords[PlatInCnt].MX.enable && coords[PlatInCnt].MR.enable && coords[PlatInCnt].MY.enable)
            {
                bool rotateR = false;
                ret = SafetyMoveLogic(coords[PlatInCnt], _systemParam.WorkPos_MX, _systemParam.WorkPos_MY,
                            _systemParam.SafeRevolve_MX, _systemParam.SafeRevolve_MY, ref rotateR, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                if (rotateR)
                {
                    float targetPos_MX = 0;
                    float targetPos_MY = 0;
                    //判定到达位置
                    if (index == 0)
                    {
                        targetPos_MX = _systemParam.WorkPos_MX > coords[PlatInCnt].MX.pos ? _systemParam.WorkPos_MX : coords[PlatInCnt].MX.pos;
                        targetPos_MY = _systemParam.SafeRevolve_MY < coords[PlatInCnt].MY.pos ? _systemParam.SafeRevolve_MY : coords[PlatInCnt].MY.pos;
                    }
                    else
                    {
                        targetPos_MX = _systemParam.SafeRevolve_MX < coords[PlatInCnt].MX.pos ? _systemParam.SafeRevolve_MX : coords[PlatInCnt].MX.pos;
                        targetPos_MY = _systemParam.SafeRevolve_MY < coords[PlatInCnt].MY.pos ? _systemParam.SafeRevolve_MY : coords[PlatInCnt].MY.pos;
                    }
                    //旋转R轴
                    int[] axisList = { coords[PlatInCnt].MX.num, coords[PlatInCnt].MY.num, /*coords[PlatInCnt].MR.num,*/ coords[PlatInCnt].Y.num };
                    float[] posList = { targetPos_MX, targetPos_MY,/* coords[PlatInCnt].MR.pos,*/ coords[PlatInCnt].Y.pos };

                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    ret = motion.Move(coords[PlatInCnt].MR.num, coords[PlatInCnt].MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }


                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coords[PlatInCnt].MR.num, coords[PlatInCnt].MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }


                }
                else
                {
                    ret = motion.Move(coords[PlatInCnt].MR.num, coords[PlatInCnt].MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coords[PlatInCnt].MR.num, coords[PlatInCnt].MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }

            if (coords[PlatInCnt].MY.enable)
            {
                int[] axisList = { coords[PlatInCnt].MX.num, coords[PlatInCnt].MY.num, coords[PlatInCnt].Y.num };
                float[] posList = { coords[PlatInCnt].MX.pos, coords[PlatInCnt].MY.pos, coords[PlatInCnt].Y.pos };

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else if (coords[PlatInCnt].Y.enable)
            {
                int[] axisList = { coords[PlatInCnt].MX.num, coords[PlatInCnt].Y.num };
                float[] posList = { coords[PlatInCnt].MX.pos, coords[PlatInCnt].Y.pos };

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else
            {
                ret = motion.Move(coords[PlatInCnt].MX.num, coords[PlatInCnt].MX.pos, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(coords[PlatInCnt].MX.num, coords[PlatInCnt].MX.pos, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            //添加盖板防呆
            if(index == _leftPlat.PlatName)
            {
                if (!_leftPlat.IsOpen())
                {
                    ret = _leftPlat.CoverUp(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = _leftPlat.CoverOpen(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }
            else if (index == _rightPlat.PlatName)
            {
                if (!_rightPlat.IsOpen())
                {
                    ret = _rightPlat.CoverUp(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = _rightPlat.CoverOpen(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }

            //检测真空 查看是否在移动过程中掉板
            uint ioValue = 0;
            for (int i = 0; i < VacuumList.Length; i++)
            {
                ioValue = 0;
                ret = CheckVacuum(Convert.ToInt32(VacuumList[i]), ref ioValue, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (ioValue != 1)
                {
                    err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                    break;
                }
            }
            if (err == (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed)
            {
                RecvEvent?.Invoke(Lang.T("打开报警"), (int)PalletizeEventType.OPEN_BUZZER);
                if (turn)
                {
                    MessageResult r = MessageWindow.ShowDialog(Lang.T("请确认是否手动放板完毕?"), MessageButton.Yes);
                    RecvEvent?.Invoke(Lang.T("请确认是否手动放板完毕?") + r.Type.ToString(), (int)PalletizeEventType.PALLETIZE_LOG);
                    if (r.Type == ResultType.Yes)
                    {
                        RecvEvent?.Invoke(Lang.T("关闭报警"), (int)PalletizeEventType.CLOSE_BUZZER);
                        err = 0;
                        turn = false;
                        goto TURN;
                    }
                }
                else
                {
                    //MessageResult r = MessageWindow.ShowDialog("检测到真空吸板异常，请确认是否需要手动放板?", MessageButton.Yes);
                    string msg = Lang.T("左台板置料异常：检测到真空吸板异常，请打开安全门取出当前产品!");
                    if(index == _rightPlat.PlatName)
                    {
                        msg = Lang.T("右台板置料异常：检测到真空吸板异常，请打开安全门取出当前产品!");
                    }
                    RecvEvent?.Invoke(msg, (int)PalletizeEventType.MATERIAL_VACUUM_FAIL);
                    _materialFail = true;
                    //关闭真空破
                    for (int i = 0; i < VacuumList.Length; i++)
                    {
                        //关闭真空吸
                        ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[i]), false, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        //关闭真空破
                        ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[i]), false, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    }
                    return ret;
                }
            }

        //DOWN_PUT:// 下降放料
            StartInspectPosPlateDet();// 开启置板侦测
            //下降移载气缸
            ret = SwitchPalletizeIn(false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //下降到指定位置 减速慢行
            float decPos = coords[PlatInCnt].MZ.pos > _systemParam.PcbPutDecPos_MZ ? coords[PlatInCnt].MZ.pos - _systemParam.PcbPutDecPos_MZ : coords[PlatInCnt].MZ.pos;
            ret = motion.Move(coords[PlatInCnt].MZ.num, decPos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coords[PlatInCnt].MZ.num, decPos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            // Z轴减速运动到位
            AxisParameter parameter = new AxisParameter();
            parameter.speed = _systemParam.PcbDecSpeed_MZ;
            ret = motion.Move(coords[PlatInCnt].MZ.num, parameter, coords[PlatInCnt].MZ.pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coords[PlatInCnt].MZ.num, coords[PlatInCnt].MZ.pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            StopInspectPosPlateDet();// 停止置板侦测
            // 置板侦侧,运动过程中是否触发置板侦测
            if (_isTriggerPositionPlateDetectionAlm)
            {
                PositionPlateDetectionCnt--;
                // 升Z轴
                ret = motion.Move(coord.MZ.num, 0, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                // 三色灯
                RecvEvent?.Invoke(Lang.T("打开报警"), (int)PalletizeEventType.OPEN_BUZZER);
                if (PositionPlateDetectionCnt < 0) goto ERR;
                // 超出次数退出
                // 弹窗确认
                //添加消息提示机制
                //MessageResult r = MessageWindow.ShowDialog("放料时,置板侦测信号触发,请处理后点YES重试", MessageButton.YesNo);
                string msg = Lang.T("置板侦测信号触发, 请打开安全门取出当前产品！");
                if (index == _leftPlat.PlatName)
                {
                    msg = Lang.T("左台板置料异常：检测到真空吸板异常，请打开安全门取出当前产品!"); ;
                }
                else if (index == _rightPlat.PlatName)
                {
                    msg = Lang.T("右台板置料异常：检测到真空吸板异常，请打开安全门取出当前产品!");
                }
                RecvEvent?.Invoke(msg, (int)PalletizeEventType.MATERIAL_PLATEDETEC);
                _materialFail = true;
                //关闭真空破
                for (int i = 0; i < VacuumList.Length; i++)
                {
                    //关闭真空吸
                    ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[i]), false, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    //关闭真空破
                    ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[i]), false, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                }
                return ret;
                //if (r.Type == ResultType.Yes)
                //{
                //    goto DOWN_PUT;
                //}
                //else
                //{
                //    goto ERR;
                //}
            }
       
            //松开夹爪
            ret = SwitchCJState(false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //开真空 放料
            for (int i = 0; i < VacuumList.Length; i++)
            {
                //关闭真空吸
                ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[i]), false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                //打开真空破
                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[i]), true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            }
            Thread.Sleep(_systemParam.PcbInVacuumCloseTime * 100);

            //上升Z轴
            ret = motion.Move(coords[PlatInCnt].MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coords[PlatInCnt].MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            TURN:
            //关闭真空破
            for (int i = 0; i < VacuumList.Length; i++)
            {
                //关闭真空吸
                ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[i]), false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                //关闭真空破
                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[i]), false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            }
            //上升移载气缸
            ret = SwitchPalletizeIn(true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            return true;
        ERR:
            StopInspectPosPlateDet();
            _inMaterial = false;
            return false;
        }

        /// <summary>
        /// 中转置料动作 -从出料位吸取治具置料 
        /// </summary>
        /// <param name="index"></param>
        /// <param name="havePcb">true.带料  false.不带料</param>
        /// <param name="err"></param>
        /// <returns></returns>
        protected bool MaterialByOut(int index, List<CoordSystem> coords, bool turn, ref int err)
        {
            /*            var dl = new List<(string, string)>
                        {
                            ("MaterialByTransport","Start"),
                            ("index",index.ToString()),
                        };
                        DebugLog.AddLogger(dl, Level.Start);*/

            dl.Clear();
            dl.Add(("MaterialByOut Start index", index.ToString()));
            DebugLog.AddLogger(dl, Level.Start);

            _fixState = TransportState.FIX_TRANSPORT_COMPLETED;
            AxisParameter parameter = new AxisParameter();
            float decPos = 0;
            string[] VacuumList = null;
            uint ioValue = 0;
            float upPos = 0;
            int repeatCnt = 0;
            bool ret = true;
            //获取出料点坐标
            //出料取料
            CoordSystem outCoords = new CoordSystem();
            if (index == 0)
            {
                outCoords = _sysLRParam.LeftOutPos[0];
            }
            else if (index == 1)
            {
                outCoords = _sysLRParam.RightOutPos[0];
            }

            VacuumList = GetVacuumList(coords[0].vacuumNum);
            repeatCnt = 0;
            //如果存在MY轴和MR轴 先在安全工作范围内旋转R轴  当前逻辑不满足所有设备 后面有新的需求后需要重载
            if (outCoords.MX.enable && outCoords.MR.enable && outCoords.MY.enable)
            {
                bool rotateR = false;
                ret = SafetyMoveLogic(outCoords, _systemParam.WorkPos_MX, _systemParam.WorkPos_MY,
                            _systemParam.SafeRevolve_MX, _systemParam.SafeRevolve_MY, ref rotateR, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                if (rotateR)
                {
                    //判定到达位置
                    float targetPos_MX = 0;
                    float targetPos_MY = 0;
                    if (index == 0)
                    {
                        targetPos_MX = _systemParam.WorkPos_MX > outCoords.MX.pos ? _systemParam.WorkPos_MX : outCoords.MX.pos;
                        targetPos_MY = _systemParam.SafeRevolve_MY < outCoords.MY.pos ? _systemParam.SafeRevolve_MY : outCoords.MY.pos;

                    }
                    else
                    {
                        targetPos_MX = _systemParam.SafeRevolve_MX < outCoords.MX.pos ? _systemParam.SafeRevolve_MX : outCoords.MX.pos;
                        targetPos_MY = _systemParam.SafeRevolve_MY < outCoords.MY.pos ? _systemParam.SafeRevolve_MY : outCoords.MY.pos;
                    }
                    //旋转R轴
                    int[] axisList = { outCoords.MX.num, outCoords.MY.num/*, outCoords.MR.num */};
                    float[] posList = { targetPos_MX, targetPos_MY/*, outCoords.MR.pos*/ };

                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    ret = motion.Move(outCoords.MR.num, outCoords.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }


                    ret = motion.WaitAxis(outCoords.MR.num, outCoords.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                }
                else
                {
                    ret = motion.Move(outCoords.MR.num, outCoords.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(outCoords.MR.num, outCoords.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }

            if (outCoords.MY.enable)
            {
                //int[] axisList = { coords[i].MX.num, coords[i].MY.num, coords[i].Y.num };
                //float[] posList = { coords[i].MX.pos, coords[i].MY.pos, coords[i].Y.pos };
                int[] axisList = { outCoords.MX.num, outCoords.MY.num };
                float[] posList = { outCoords.MX.pos, outCoords.MY.pos };
                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else
            {
                ret = motion.Move(outCoords.MX.num, outCoords.MX.pos, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(outCoords.MX.num, outCoords.MX.pos, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

        //等待到位信号

        REPEAT:

            decPos = outCoords.MZ.pos > _systemParam.PcbDownDecPos_MZ ? outCoords.MZ.pos - _systemParam.PcbDownDecPos_MZ : outCoords.MZ.pos;

            //下降到指定位置 减速慢行
            //Z轴下降到减速位置 这里的位置需要确认    
            ret = motion.Move(outCoords.MZ.num, decPos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(outCoords.MZ.num, decPos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            // Z轴减速运动到位
            parameter = new AxisParameter();
            parameter.speed = _systemParam.PcbDecSpeed_MZ;
            ret = motion.Move(outCoords.MZ.num, parameter, outCoords.MZ.pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(outCoords.MZ.num, outCoords.MZ.pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //开真空
            for (int j = 0; j < VacuumList.Length; j++)
            {
                //关闭真空破
                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                //打开真空吸
                ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            //真空吸时间
            Thread.Sleep(_systemParam.VacuumOpenTime * 100); //真空吸附时间

            upPos = outCoords.MZ.pos > _systemParam.PcbOutLiftingHeight_MZ ? outCoords.MZ.pos - _systemParam.PcbOutLiftingHeight_MZ : 0;
            //缓速上升 
            parameter = new AxisParameter();
            parameter.speed = _systemParam.PcbDecSpeed_MZ;
            ret = motion.Move(outCoords.MZ.num, parameter, upPos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(outCoords.MZ.num, upPos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //真空吸附检测
            ioValue = 0;
            //获取真空编号 
            for (int j = (_systemParam.NotDropWaste ? 1 : 0); j < VacuumList.Length; j++)
            {
                ioValue = 0;
                ret = CheckVacuum(Convert.ToInt32(VacuumList[j]), ref ioValue, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (ioValue != 1)
                {
                    err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                    break;
                }
            }

            //吸附真空检测失败逻辑
            if (err == (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed)
            {
                if (_systemParam.iAxisCJ != -1)
                {
                    _systemParam.PcbTaskFailAgain = false;  //有夹爪轴强制禁止重新取料
                    repeatCnt = 2;
                    MyLog.TLog(ThisFile, "MaterialByOut", err, "有夹爪轴强制禁止重新取料");
                }
                if (_systemParam.PcbTaskFailAgain && repeatCnt == 0)
                {
                    //缓速上升
                    upPos = outCoords.MZ.pos > _systemParam.PcbUpDecPos_MZ ? outCoords.MZ.pos - _systemParam.PcbUpDecPos_MZ : 0;
                    parameter = new AxisParameter();
                    parameter.speed = _systemParam.PcbDecSpeed_MZ;//PcbUpDecPos_MZ
                    ret = motion.Move(outCoords.MZ.num, parameter, upPos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(outCoords.MZ.num, upPos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    //关闭真空
                    for (int j = 0; j < VacuumList.Length; j++)
                    {
                        //关闭真空破
                        ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        //关闭真空吸
                        ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), false, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }
                    repeatCnt = 1;
                    goto REPEAT;
                }
                else
                {
                    //待添加逻辑 打开三色灯报警
                  RecvEvent?.Invoke(Lang.T("打开报警"), (int)PalletizeEventType.OPEN_BUZZER);
                    if (repeatCnt <= 1)
                    {
                        //添加消息提示机制
                        MessageResult r = MessageWindow.ShowDialog(Lang.T("吸取中转台失败,是否再复吸一次?如果选择复吸，请确认板子状态，防止压坏板！"), MessageButton.Turn);
                        RecvEvent?.Invoke(Lang.T("吸取中转台失败,是否再复吸一次?如果选择复吸，请确认板子状态，防止压坏板！") + r.Type.ToString(), (int)PalletizeEventType.PALLETIZE_LOG);
                        if (r.Type == ResultType.Yes)
                        {
                            RecvEvent?.Invoke(Lang.T("关闭报警"), (int)PalletizeEventType.CLOSE_BUZZER);
                            //缓速上升
                            upPos = outCoords.MZ.pos > _systemParam.PcbUpDecPos_MZ ? outCoords.MZ.pos - _systemParam.PcbUpDecPos_MZ : 0;
                            parameter = new AxisParameter();
                            parameter.speed = _systemParam.PcbDecSpeed_MZ;
                            ret = motion.Move(outCoords.MZ.num, parameter, upPos, true, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = motion.WaitAxis(outCoords.MZ.num, upPos, 0.1f, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            //上升气缸
                            ret = SwitchPalletizeIn(true, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            //关闭真空
                            for (int j = 0; j < VacuumList.Length; j++)
                            {
                                //关闭真空破
                                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //关闭真空吸
                                ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), false, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            repeatCnt = 2;
                            goto REPEAT;
                        }
                        else if (r.Type == ResultType.No)
                        {
                            //选择了No 代表退出当前测试
                            err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                            MyLog.ErrLog(" ERR:" + err); 
                            goto ERR;
                        }
                        else if (r.Type == ResultType.Turn)
                        {
                            //选择了Turn  跳过当前操作继续执行
                            err = 0;
                            RecvEvent?.Invoke(Lang.T("关闭报警"), (int)PalletizeEventType.CLOSE_BUZZER);
                        }
                        //关闭三色灯报警
                    }
                    else if (repeatCnt == 2)
                    {
                        MessageResult r = MessageWindow.ShowDialog(Lang.T("复吸失败,是否跳过当前动作继续运行?"), MessageButton.YesNo);
                        RecvEvent?.Invoke(Lang.T("复吸失败,是否跳过当前动作继续运行?") + r.Type.ToString(), (int)PalletizeEventType.PALLETIZE_LOG);
                        if (r.Type == ResultType.Yes)
                        {
                            err = 0;
                        }
                        else if (r.Type == ResultType.No)
                        {
                            //选择了No 代表退出当前测试
                            err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                            MyLog.ErrLog(" ERR:" + err); 
                            goto ERR;
                        }
                    }

                }
                RecvEvent?.Invoke(Lang.T("关闭报警"), (int)PalletizeEventType.CLOSE_BUZZER);
            }
            //上升Z轴
            ret = motion.Move(outCoords.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(outCoords.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            ////底下的动作不变 可以调用
            MaterialPlacement(index, coords, turn, ref err);

            return true;
        ERR:
            _inMaterial = false;
            return false;
        }

        /// <summary>
        /// 中转置料动作 -从入料位吸取PCB到中转台并吸取置料（有平台处于none 状态，代表平台无治具）
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        protected bool MaterialByTransport(int index, List<CoordSystem> coords, bool turn, ref int err)
        {
            /*            var dl = new List<(string, string)>
                        {
                            ("MaterialByTransport","Start"),
                            ("index",index.ToString()),
                        };
                        DebugLog.AddLogger(dl, Level.Start);*/

            dl.Clear();
            dl.Add(("MaterialByTransport Start index", index.ToString()));
            DebugLog.AddLogger(dl, Level.Start);

            AxisParameter parameter = new AxisParameter();
            float decPos = 0;
            string[] VacuumList = null;
            uint ioValue = 0;
            float upPos = 0;
            int repeatCnt = 0;
            bool ret = true;
            //获取出料点坐标
            //出料取料
            CoordSystem tranCood = _sysLRParam.TransportPos;

            //移动到中转台位置
            MoveToTransport(true, ref err);

            VacuumList = GetVacuumList(coords[0].vacuumNum);
            repeatCnt = 0;
            //缓速上升
            upPos = tranCood.MZ.pos > _systemParam.PcbUpDecPos_MZ ? tranCood.MZ.pos - _systemParam.PcbUpDecPos_MZ : 0;
        REPEAT:
            //下降Z轴
            //下降到指定位置 减速慢行 
            decPos = tranCood.MZ.pos > _systemParam.PcbDownDecPos_MZ ? tranCood.MZ.pos - _systemParam.PcbDownDecPos_MZ : tranCood.MZ.pos;
            ret = motion.Move(tranCood.MZ.num, decPos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(tranCood.MZ.num, decPos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            // Z轴减速运动到位
            parameter = new AxisParameter();
            parameter.speed = _systemParam.PcbDecSpeed_MZ;
            ret = motion.Move(tranCood.MZ.num, parameter, tranCood.MZ.pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(tranCood.MZ.num, tranCood.MZ.pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //开真空
            for (int j = 0; j < VacuumList.Length; j++)
            {
                //关闭真空破
                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                //打开真空吸
                ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            //真空吸时间
            Thread.Sleep(_systemParam.VacuumOpenTime * 100);

            //缓速上升 
            parameter = new AxisParameter();
            parameter.speed = _systemParam.PcbDecSpeed_MZ;
            ret = motion.Move(tranCood.MZ.num, parameter, upPos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(tranCood.MZ.num, upPos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //真空吸附检测
            ioValue = 0;
            //获取真空编号 
            for (int j = (_systemParam.NotDropWaste ? 1 : 0); j < VacuumList.Length; j++)
            {
                ioValue = 0;
                ret = CheckVacuum(Convert.ToInt32(VacuumList[j]), ref ioValue, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (ioValue != 1)
                {
                    err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                    MyLog.ErrLog(" ERR:" + err); 
                    break;
                }
            }

            //吸附真空检测失败逻辑
            if (err == (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed)
            {
                if (_systemParam.iAxisCJ != -1)
                {
                    _systemParam.PcbTaskFailAgain = false;  //有夹爪轴强制禁止重新取料
                    repeatCnt = 2;
                    MyLog.TLog(ThisFile, "MaterialByOut", err, "有夹爪轴强制禁止重新取料");
                }
                if (_systemParam.PcbTaskFailAgain && repeatCnt == 0)
                {
                    //关闭真空
                    for (int j = 0; j < VacuumList.Length; j++)
                    {
                        //关闭真空破
                        ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        //关闭真空吸
                        ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), false, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }

                    parameter = new AxisParameter();
                    parameter.speed = _systemParam.PcbDecSpeed_MZ;//PcbUpDecPos_MZ
                    ret = motion.Move(tranCood.MZ.num, parameter, upPos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(tranCood.MZ.num, upPos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    repeatCnt = 1;
                    goto REPEAT;
                }
                else
                {
                    //待添加逻辑 打开三色灯报警
                  RecvEvent?.Invoke(Lang.T("打开报警"), (int)PalletizeEventType.OPEN_BUZZER);
                    if (repeatCnt <= 1)
                    {
                        //添加消息提示机制
                        MessageResult r = MessageWindow.ShowDialog(Lang.T("吸取中转台失败,是否再复吸一次?如果选择复吸，请确认板子状态，防止压坏板！"), MessageButton.Yes);
                        RecvEvent?.Invoke(Lang.T("吸取中转台失败,是否再复吸一次?如果选择复吸，请确认板子状态，防止压坏板！") + r.Type.ToString(), (int)PalletizeEventType.PALLETIZE_LOG);
                        if (r.Type == ResultType.Yes)
                        {
                            //关闭真空
                            for (int j = 0; j < VacuumList.Length; j++)
                            {
                                //关闭真空破
                                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //关闭真空吸
                                ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), false, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            parameter = new AxisParameter();
                            parameter.speed = _systemParam.PcbDecSpeed_MZ;
                            ret = motion.Move(tranCood.MZ.num, parameter, upPos, true, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = motion.WaitAxis(tranCood.MZ.num, upPos, 0.1f, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            //上升气缸
                            ret = SwitchPalletizeIn(true, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }


                            repeatCnt = 2;
                            goto REPEAT;
                        }
                        else if (r.Type == ResultType.No)
                        {
                            //选择了No 代表退出当前测试
                            err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                             MyLog.ErrLog(" ERR:" + err);
                            goto ERR;
                        }
                        else if (r.Type == ResultType.Turn)
                        {
                            //选择了Turn  跳过当前操作继续执行
                            err = 0;
                            RecvEvent?.Invoke(Lang.T("关闭报警"), (int)PalletizeEventType.CLOSE_BUZZER);
                        }
                        //关闭三色灯报警
                    }
                    else if (repeatCnt == 2)
                    {
                        MessageResult r = MessageWindow.ShowDialog(Lang.T("复吸失败,是否跳过当前动作继续运行?"), MessageButton.Yes);
                        RecvEvent?.Invoke(Lang.T("复吸失败,是否跳过当前动作继续运行?") + r.Type.ToString(), (int)PalletizeEventType.PALLETIZE_LOG);
                        if (r.Type == ResultType.Yes)
                        {
                            err = 0;
                        }
                        else if (r.Type == ResultType.No)
                        {
                            //选择了No 代表退出当前测试
                            err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                             MyLog.ErrLog(" ERR:" + err); 
                            goto ERR;
                        }
                    }

                }
                RecvEvent?.Invoke(Lang.T("关闭报警"), (int)PalletizeEventType.CLOSE_BUZZER);
            }

            //上升Z轴
            ret = motion.Move(tranCood.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(tranCood.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            ////底下的动作不变 可以调用
            MaterialPlacement(index, coords, turn, ref err);

            return true;
        ERR:
            _inMaterial = false;
            return false;
        }
        #endregion

        #region 移载出料任务

        /// <summary>
        /// 出料取料
        /// </summary>
        /// <param name="platIndex"></param>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool  MaterialTakeTask (int platIndex,int index,ref bool turn,ref int err)
        {
            bool ret = true;
            err = 0;
            turn = false;
            _state = TaskState.WORK;
            _dischargeState =  PalletizeDischargeState.PCB_TASK_MATERIAL;
            float upPos = 0;
            int repeatCnt = 0;
            //出料取料
            CoordSystem coord = new CoordSystem();
            if (platIndex == _leftPlat.PlatName)
            {
                coord = _sysLRParam.LeftPlaOutPos[index];//LeftPlaOutPos
                _PlatOneState = PlatState.PCB_TASK_PLAT_OUT;
                Console.WriteLine("Left Plat State -> PCB_TASK_PLAT_OUT");
            }
            else if (platIndex == _rightPlat.PlatName)
            {
                coord = _sysLRParam.RightPlaOutPos[index];
                _PlatTwoState = PlatState.PCB_TASK_PLAT_OUT;
                Console.WriteLine("Right Plat State -> PCB_TASK_PLAT_OUT");
            }
            //先把Z轴上升
            ret = motion.Move(coord.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //移动到平台取料点 
            //如果存在MY轴和MR轴 先在安全工作范围内旋转R轴  当前逻辑不满足所有设备 后面有新的需求后需要重载
            if (coord.MX.enable && coord.MR.enable && coord.MY.enable)
            {
                bool rotateR = false;
                ret = SafetyMoveLogic(coord, _systemParam.WorkPos_MX, _systemParam.WorkPos_MY,
                            _systemParam.SafeRevolve_MX, _systemParam.SafeRevolve_MY, ref rotateR, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                if (rotateR)
                {
                    //判定到达位置
                    float targetPos_MX = 0;
                    float targetPos_MY = 0;
                    if (platIndex == _leftPlat.PlatName)
                    {
                        targetPos_MX = _systemParam.WorkPos_MX > coord.MX.pos ? _systemParam.WorkPos_MX : coord.MX.pos;
                        targetPos_MY = _systemParam.SafeRevolve_MY < coord.MY.pos ? _systemParam.SafeRevolve_MY : coord.MY.pos;

                    }
                    else if (platIndex == _rightPlat.PlatName)
                    {
                        targetPos_MX = _systemParam.SafeRevolve_MX < coord.MX.pos ? _systemParam.SafeRevolve_MX : coord.MX.pos;
                        targetPos_MY = _systemParam.SafeRevolve_MY < coord.MY.pos ? _systemParam.SafeRevolve_MY : coord.MY.pos;
                    }
                    //旋转R轴
                    int[] axisList = { coord.MX.num, coord.MY.num/*, coord.MR.num */};
                    float[] posList = { targetPos_MX, targetPos_MY/*, coord.MR.pos */};

                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }

            if (coord.MY.enable)
            {
                int[] axisList = { coord.MX.num, coord.MY.num };
                float[] posList = { coord.MX.pos, coord.MY.pos };

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else if (coord.Y.enable)
            {
                int[] axisList = { coord.MX.num, coord.Y.num };
                float[] posList = { coord.MX.pos, coord.Y.pos };

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else
            {
                ret = motion.Move(coord.MX.num, coord.MX.pos, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(coord.MX.num, coord.MX.pos, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            //添加盖板防呆
            if (platIndex == _leftPlat.PlatName)
            {
                if (!_leftPlat.IsOpen())
                {
                    ret = _leftPlat.CoverUp(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = _leftPlat.CoverOpen(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }
            else if (platIndex == _rightPlat.PlatName)
            {
                if (!_rightPlat.IsOpen())
                {
                    ret = _rightPlat.CoverUp(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = _rightPlat.CoverOpen(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }

        REPEAT:
            //下降移载气缸
            ret = SwitchPalletizeOut(false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //下降到指定位置 减速慢行
            //Z轴下降到减速位置 这里的位置需要确认
            //float decPos = coord.MZ.pos > _systemParam.PcbTakeDecPos_MZ ? coord.MZ.pos - _systemParam.PcbTakeDecPos_MZ : coord.MZ.pos;

            //ret = motion.Move(coord.MZ.num, decPos, true, ref err);
            //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //ret = motion.WaitAxis(coord.MZ.num, decPos, 0.1f, ref err);
            //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            ////LightingControlAndBuzzerAction?.Invoke(false, true, false, 0);
            //// Z轴减速运动到位
            //AxisParameter parameter = new AxisParameter();
            //parameter.speed = _systemParam.PcbDecSpeed_MZ;
            //ret = motion.Move(coord.MZ.num, parameter, coord.MZ.pos, true, ref err);
            //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //ret = motion.WaitAxis(coord.MZ.num, coord.MZ.pos, 0.1f, ref err);
            //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //出料取料不需要慢速下降
            ret = motion.Move(coord.MZ.num, coord.MZ.pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, coord.MZ.pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            string[] VacuumList = GetVacuumList(coord.vacuumNum);//coord.vacuumNum.Split(',');

            List<int> Vacuum = new List<int>();
            //打开真空吸嘴
            for (int j = 0; j < VacuumList.Length; j++)
            {
                if (_systemParam.NotDropWaste && Convert.ToInt32(VacuumList[j]) == 0)
                {
                    continue;
                }
                Vacuum.Add(Convert.ToInt32(VacuumList[j]));
                //关闭真空破
                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err, true);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                //打开真空吸
                ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), true, ref err, true);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            outVaccum = Vacuum.ToArray();
            Thread.Sleep(_systemParam.VacuumOpenTime * 100);

            //缓速上升
            AxisParameter parameter = new AxisParameter();
            upPos = coord.MZ.pos > _systemParam.PcbTakeDecPos_MZ ? coord.MZ.pos - _systemParam.PcbTakeDecPos_MZ : 0;
            //缓速上升
            parameter = new AxisParameter();
            parameter.speed = _systemParam.PcbDecSpeed_MZ;
            ret = motion.Move(coord.MZ.num, parameter, upPos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, upPos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }


            //检测吸板是否成功
            uint ioValue = 0;

            //获取真空编号 
            for (int j = 0; j < VacuumList.Length; j++)
            {
                if (_systemParam.NotDropWaste && Convert.ToInt32(VacuumList[j]) == 0)
                {
                    continue;
                }
                ioValue = 0;
                ret = CheckVacuum(Convert.ToInt32(VacuumList[j]), ref ioValue, ref err, true);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                if (ioValue != 1)
                {
                    err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                    MyLog.ErrLog(" ERR:" + err + "真空: " + Convert.ToInt32(VacuumList[j]));
                    break;
                }
            }


            //吸板失败逻辑
            if (err == (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed)
            {
                if (_systemParam.iAxisCJ != -1)
                {
                    _systemParam.PcbTaskFailAgain = false;  //有夹爪轴强制禁止重新取料
                    repeatCnt = 2;
                    MyLog.TLog(ThisFile, "MaterialByOut", err, "有夹爪轴强制禁止重新取料");
                }
                if (_systemParam.PcbTaskFailAgain && repeatCnt == 0)
                {
                    //下降移载气缸
                    ret = SwitchPalletizeOut(false, ref err);
                    if (!ret) goto ERR;

                    //下降到指定位置 减速慢行
                    //Z轴下降到减速位置 这里的位置需要确认
                    float decPos = coord.MZ.pos > _systemParam.PcbTakeDecPos_MZ ? coord.MZ.pos - _systemParam.PcbTakeDecPos_MZ : coord.MZ.pos;

                    ret = motion.Move(coord.MZ.num, decPos, true, ref err);
                    if (!ret) goto ERR;
                    ret = motion.WaitAxis(coord.MZ.num, decPos, 0.1f, ref err);
                    if (!ret) goto ERR;

                    //LightingControlAndBuzzerAction?.Invoke(false, true, false, 0);
                    // Z轴减速运动到位
                    parameter = new AxisParameter();
                    parameter.speed = _systemParam.PcbDecSpeed_MZ;
                    ret = motion.Move(coord.MZ.num, parameter, coord.MZ.pos, true, ref err);
                    if (!ret) goto ERR;
                    ret = motion.WaitAxis(coord.MZ.num, coord.MZ.pos, 0.1f, ref err);
                    if (!ret) goto ERR;

                    //关闭真空
                    for (int j = 0; j < VacuumList.Length; j++)
                    {
                        if (_systemParam.NotDropWaste && Convert.ToInt32(VacuumList[j]) == 0)
                        {
                            continue;
                        }
                        //关闭真空吸
                        ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), false, ref err, true);
                        if (!ret) goto ERR;
                        Thread.Sleep(_systemParam.VacuumOpenTime * 100);
                        //打开真空破
                        ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), true, ref err, true);
                        if (!ret) goto ERR;
                        Thread.Sleep(_systemParam.VacuumOpenTime * 100);
                        //关闭真空破
                        ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err, true);
                        if (!ret) goto ERR;
                    }
                    Thread.Sleep(_systemParam.VacuumOpenTime * 100);


                    //上升移载出料气缸
                    ret = SwitchPalletizeOut(true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    //upPos = coord.MZ.pos > _systemParam.PcbTakeDecPos_MZ ? coord.MZ.pos - _systemParam.PcbTakeDecPos_MZ : 0;
                    //缓速上升
                    //parameter = new AxisParameter();
                    //parameter.speed = _systemParam.PcbDecSpeed_MZ;
                    ret = motion.Move(coord.MZ.num, 0, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    RecvEvent?.Invoke(Lang.T("出料取料失败,是否再复吸一次？如果选择复吸，请确认板子状态，防止压坏板！"), (int)PalletizeEventType.MATERIALTAKE_FAIL);

                    repeatCnt = 1;
                    goto REPEAT;
                }
                else
                {
                    RecvEvent?.Invoke(Lang.T("打开报警"), (int)PalletizeEventType.OPEN_BUZZER);
                    if (repeatCnt <= 1)
                    {
                        //下降移载气缸
                        ret = SwitchPalletizeOut(false, ref err);
                        if (!ret) goto ERR;

                        //下降到指定位置 减速慢行
                        //Z轴下降到减速位置 这里的位置需要确认
                        float decPos = coord.MZ.pos > _systemParam.PcbTakeDecPos_MZ ? coord.MZ.pos - _systemParam.PcbTakeDecPos_MZ : coord.MZ.pos;

                        ret = motion.Move(coord.MZ.num, decPos, true, ref err);
                        if (!ret) goto ERR;
                        ret = motion.WaitAxis(coord.MZ.num, decPos, 0.1f, ref err);
                        if (!ret) goto ERR;

                        //LightingControlAndBuzzerAction?.Invoke(false, true, false, 0);
                        // Z轴减速运动到位
                        parameter = new AxisParameter();
                        parameter.speed = _systemParam.PcbDecSpeed_MZ;
                        ret = motion.Move(coord.MZ.num, parameter, coord.MZ.pos, true, ref err);
                        if (!ret) goto ERR;
                        ret = motion.WaitAxis(coord.MZ.num, coord.MZ.pos, 0.1f, ref err);
                        if (!ret) goto ERR;

                        //关闭真空
                        for (int j = 0; j < VacuumList.Length; j++)
                        {
                            if (_systemParam.NotDropWaste && Convert.ToInt32(VacuumList[j]) == 0)
                            {
                                continue;
                            }
                            //关闭真空吸
                            ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), false, ref err, true);
                            if (!ret) goto ERR;
                            Thread.Sleep(_systemParam.VacuumOpenTime * 100);
                            //关闭真空破
                            ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), true, ref err, true);
                            if (!ret) goto ERR;
                            Thread.Sleep(_systemParam.VacuumOpenTime * 100);
                            //关闭真空破
                            ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err, true);
                            if (!ret) goto ERR;

                        }
                        Thread.Sleep(_systemParam.VacuumOpenTime * 100);

                        //upPos = coord.MZ.pos > _systemParam.PcbTakeDecPos_MZ ? coord.MZ.pos - _systemParam.PcbTakeDecPos_MZ : 0;
                        //缓速上升
                        //parameter = new AxisParameter();
                        //parameter.speed = _systemParam.PcbDecSpeed_MZ;
                        //ret = motion.Move(coord.MZ.num, parameter, upPos, true, ref err);
                        //if (!ret) goto ERR;
                        //ret = motion.WaitAxis(coord.MZ.num, upPos, 0.1f, ref err);
                        //if (!ret) goto ERR;

                        //上升移载出料气缸
                        ret = SwitchPalletizeOut(true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                        ret = motion.Move(coord.MZ.num, 0, true, ref err);
                        if (!ret) goto ERR;
                        ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
                        if (!ret) goto ERR;


                        RecvEvent?.Invoke(Lang.T("出料取料失败,是否再复吸一次？如果选择复吸，请确认板子状态，防止压坏板！"), (int)PalletizeEventType.MATERIALTAKE_FAIL);

                        repeatCnt = 2;
                        goto REPEAT;
                    }
                    else if (repeatCnt == 2)
                    {
                        //下降移载气缸
                        ret = SwitchPalletizeOut(false, ref err);
                        if (!ret) goto ERR;

                        //下降到指定位置 减速慢行
                        //Z轴下降到减速位置 这里的位置需要确认
                        float decPos = coord.MZ.pos > _systemParam.PcbTakeDecPos_MZ ? coord.MZ.pos - _systemParam.PcbTakeDecPos_MZ : coord.MZ.pos;

                        ret = motion.Move(coord.MZ.num, decPos, true, ref err);
                        if (!ret) goto ERR;
                        ret = motion.WaitAxis(coord.MZ.num, decPos, 0.1f, ref err);
                        if (!ret) goto ERR;

                        // Z轴减速运动到位
                        parameter = new AxisParameter();
                        parameter.speed = _systemParam.PcbDecSpeed_MZ;
                        ret = motion.Move(coord.MZ.num, parameter, coord.MZ.pos, true, ref err);
                        if (!ret) goto ERR;
                        ret = motion.WaitAxis(coord.MZ.num, coord.MZ.pos, 0.1f, ref err);
                        if (!ret) goto ERR;

                        //关闭真空
                        for (int j = 0; j < VacuumList.Length; j++)
                        {
                            //关闭真空吸
                            ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), false, ref err, true);
                            if (!ret) goto ERR;
                            Thread.Sleep(_systemParam.VacuumOpenTime * 100);
                            //关闭真空破
                            ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), true, ref err, true);
                            if (!ret) goto ERR;
                            Thread.Sleep(_systemParam.VacuumOpenTime * 100);
                            //关闭真空破
                            ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err, true);
                            if (!ret) goto ERR;
                        }

                        Thread.Sleep(_systemParam.VacuumOpenTime * 100);

                        //上升Z轴
                        ret = motion.Move(coord.MZ.num, 0, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                        //上升移载出料气缸
                        ret = SwitchPalletizeOut(true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                        RecvEvent?.Invoke(Lang.T("打开报警"), (int)PalletizeEventType.OPEN_BUZZER);
                        string msg = Lang.T("左平台出料取料真空异常，请打开安全门手动出料");
                        if (platIndex == _rightPlat.PlatName)
                        {
                            msg = Lang.T("右平台出料取料真空异常，请打开安全门手动出料");
                        }
                        RecvEvent?.Invoke(msg, (int)PalletizeEventType.MATERIALTAKE_FAIL);

                        turn = true;
                        err = 0;
                    }

                }
            }
            //LightingControlAndBuzzerAction?.Invoke(false, true, false, 0);
            //上升Z轴
            ret = motion.Move(coord.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //上升移载出料气缸
            ret = SwitchPalletizeOut(true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //这里要添加真空检测 防止上升后调料 影响后续置板动作造成叠板

            //检测吸板是否成功
             ioValue = 0;
            //获取真空编号 
            for (int j = 0; j < VacuumList.Length; j++)
            {
                if (_systemParam.NotDropWaste && Convert.ToInt32(VacuumList[j]) == 0)
                {
                    continue;
                }
                ioValue = 0;
                ret = CheckVacuum(Convert.ToInt32(VacuumList[j]), ref ioValue, ref err, true);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                if (ioValue != 1)
                {
                    err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                    MyLog.ErrLog(" ERR:" + err + "真空: " + Convert.ToInt32(VacuumList[j]));
                    break;
                }
            }

            if (err == (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed)
            {
                RecvEvent?.Invoke(Lang.T("打开报警"), (int)PalletizeEventType.OPEN_BUZZER);
                string msg = Lang.T("左平台出料取料真空异常，请打开安全门手动出料");
                if(platIndex == _rightPlat.PlatName)
                {
                    msg = Lang.T("右平台出料取料真空异常，请打开安全门手动出料");
                }
                RecvEvent?.Invoke(msg, (int)PalletizeEventType.MATERIALTAKE_FAIL);
                //MessageResult r = MessageWindow.ShowDialog("出料真空检测异常，请检查是否掉料。如掉料请手工出料！", MessageButton.Yes);
                //RecvEvent?.Invoke("出料真空检测异常，请检查是否掉料。如掉料请手工出料！    " + r.Type.ToString(), (int)PalletizeEventType.PALLETIZE_LOG);
                //RecvEvent?.Invoke("出料取料失败", (int)PalletizeEventType.MATERIALTAKE_FAIL_CHECK);
                turn = true;
                err = 0;
                RecvEvent?.Invoke(Lang.T("关闭报警"), (int)PalletizeEventType.CLOSE_BUZZER);
            }
            if (_feedState != PalletizeFeedState.PCB_TASK_IN_COMPLETE && _systemParam.OutFirst_IX)
            {
                //移动到出料处
                List<CoordSystem> coords = new List<CoordSystem>();
                if (platIndex == _leftPlat.PlatName)
                {
                    coords = _sysLRParam.LeftOutPos;
                }
                else if (platIndex == _rightPlat.PlatName)
                {
                    coords = _sysLRParam.RightOutPos;
                }
                //在这里要判定出料位置是否有料，有料要等待
                ret = motion.Move(coords[0].MX.num, coords[0].MX.pos, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(coords[0].MX.num, coords[0].MX.pos, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            if (platIndex == _leftPlat.PlatName)
            {
                if (index + 1 == _sysLRParam.LeftPlaOutPos.Count)
                {
                    _PlatOneState = PlatState.PCB_TASK_PLAT_OUT_COMPLETE;
                    _leftPlat.TakeCompleted();
                    RecvEvent?.Invoke("出料取料-左平台状态变更", (int)PalletizeEventType.PALLETIZE_LOG);
                }
            }
            else if (platIndex == _rightPlat.PlatName)
            {
                if (index +1 == _sysLRParam.RightPlaOutPos.Count)
                {
                    _PlatTwoState = PlatState.PCB_TASK_PLAT_OUT_COMPLETE;
                    _rightPlat.TakeCompleted();
                    RecvEvent?.Invoke("出料取料-右平台状态变更", (int)PalletizeEventType.PALLETIZE_LOG);
                }
            }
            _state = TaskState.STANDBY;
            _dischargeState = PalletizeDischargeState.PCB_TASK_MATERIAL_COMPLETE;
            return ret;
        ERR:

            return false;
        }


        /// <summary>
        /// 出料任务
        /// </summary>
        /// <param name="index"></param>
        /// <param name="turn"></param>
        /// <param name="waste">指定丢废料笔数</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool PcbaOutTask(int platIndex,int index , bool turn, ref int err)
        {
            Console.WriteLine("PcbaOutTask");
            bool ret = true;
            err = 0;
            _state = TaskState.WORK;
            _dischargeState = PalletizeDischargeState.PCB_TASK_OUT;
            _dischargeTrackState = DischargeState.DOWN_PCB_OUT_HAVEPROD;
            //出料优先
            if (_systemParam.OutFirst_IX)
            {
                //摆满盘
                if (_systemParam.Plateful)
                {
                    ret = PalletizeForPlateful(platIndex, turn, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    ret = PalletizePcb(platIndex, turn, outVaccum, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }

                if (!_systemParam.NotDropWaste)
                {
                    ret = Drop(platIndex, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }
            else
            {
                if (!_systemParam.NotDropWaste)
                {
                    ret = Drop(platIndex, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                //摆满盘
                if (_systemParam.Plateful)
                {
                    ret = PalletizeForPlateful(platIndex, turn, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    ret = PalletizePcb(platIndex, turn, outVaccum, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }
            _state = TaskState.STANDBY;
            _dischargeState = PalletizeDischargeState.PCB_TASK_OUT_COMPLETE;
            return true;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }


        /// <summary>
        /// 丢板边动作
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        protected virtual bool Drop(int platIndex, ref int err)
        {
            CoordSystem dropPos = new CoordSystem();
            if (platIndex == _leftPlat.PlatName)
            {
                dropPos = _sysLRParam.LeftDropPos;
            }
            else if (platIndex == _rightPlat.PlatName)
            {
                dropPos = _sysLRParam.RightDropPos;
            }
            waste = true;
            //上升Z轴 
            bool ret = motion.Move(dropPos.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(dropPos.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }


            if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
            {
                if (platIndex == _leftPlat.PlatName)
                {
                    //关上盖板
                    ret = _leftPlat.CoverClose(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else if (platIndex == _rightPlat.PlatName)
                {
                    //关上盖板
                    ret = _rightPlat.CoverClose(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }

            //移动到丢废料位
            //如果存在MY轴和MR轴 先在安全工作范围内旋转R轴 
            if (dropPos.MX.enable && dropPos.MR.enable && dropPos.MY.enable)
            {
                bool rotateR = false;
                ret = SafetyMoveLogic(dropPos, _systemParam.WorkPos_MX, _systemParam.WorkPos_MY,
                            _systemParam.SafeRevolve_MX, _systemParam.SafeRevolve_MY, ref rotateR, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (rotateR)
                {
                    //判定到达位置
                    float targetPos_MX = _systemParam.WorkPos_MX > dropPos.MX.pos ? _systemParam.WorkPos_MX : dropPos.MX.pos;
                    float targetPos_MY = _systemParam.WorkPos_MY > dropPos.MY.pos ? _systemParam.WorkPos_MY : dropPos.MY.pos;

                    //旋转R轴
                    int[] axisList = { dropPos.MX.num, dropPos.MY.num/*, dropPos.MR.num */};
                    float[] posList = { targetPos_MX, targetPos_MY/*, dropPos.MR.pos*/ };

                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    ret = motion.Move(dropPos.MR.num, dropPos.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    ret = motion.WaitAxis(dropPos.MR.num, dropPos.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }


                }
                else
                {
                    ret = motion.Move(dropPos.MR.num, dropPos.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(dropPos.MR.num, dropPos.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }
            if (_systemParam.WasteDischargeMethod == Model.Enum.TrayTran.WasteDischargeMethodEnum.FIXED_POS_NOT_PLAT)
            {
                if (dropPos.MY.enable)
                {
                    int[] axisList = { dropPos.MX.num, dropPos.MY.num };
                    float[] posList = { dropPos.MX.pos, dropPos.MY.pos };

                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    int[] axisList = { dropPos.MX.num, dropPos.MY.num };
                    float[] posList = { dropPos.MX.pos, dropPos.MY.pos };

                    ret = motion.Move(dropPos.MX.num, dropPos.MX.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(dropPos.MX.num, dropPos.MX.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }

            }
            else
            {
                if (dropPos.MY.enable)
                {
                    if (platIndex == _leftPlat.PlatName)
                    {
                        if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                        {
                            ret = _leftPlat.CoverCloseTask(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            //判断右平台状态 右平台在待机位时也直接运行
                            if (_rightPlat != null && (_rightPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                                _rightPlat.CurrPlatSatus == Platform.PlatState.Idel) && _rightPlat.CurrPlatPos == PlatPos.SafePos)
                            {
                                ret = _rightPlat.CoverClose(ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            ret = _leftPlat.WaitCoverCloseTask(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            // 放下盖板
                            ret = _leftPlat.CoverDownTask(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        int[] axisList = { dropPos.MX.num, dropPos.MY.num, _leftPlat.DevParameter.AxisIndex };
                        float[] posList = { dropPos.MX.pos, dropPos.MY.pos, _systemParam.OnLineSafePosY1 };

                        //判断右平台状态 右平台在待机位时也直接运行
                        if (_rightPlat != null && (_rightPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                            _rightPlat.CurrPlatSatus == Platform.PlatState.Idel) && _rightPlat.CurrPlatPos == PlatPos.SafePos)
                        {
                            if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                            {
                                ret = _rightPlat.CoverDownTask(ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            axisList = new int[] { dropPos.MX.num, dropPos.MY.num, _leftPlat.DevParameter.AxisIndex, _rightPlat.DevParameter.AxisIndex };
                            posList = new float[] { dropPos.MX.pos, dropPos.MY.pos, _systemParam.OnLineSafePosY1, _systemParam.OnLineSafePosY2 };
                        }
                        ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                        if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                        {
                            ret = _leftPlat.WaitCoverDownTask(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ////判断右平台状态 右平台在待机位时也直接运行
                            if (_rightPlat != null && (_rightPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                                _rightPlat.CurrPlatSatus == Platform.PlatState.Idel) && _rightPlat.CurrPlatPos == PlatPos.SafePos)
                            {
                                ret = _rightPlat.WaitCoverDownTask(ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                        }
                    }
                    else if (platIndex == _rightPlat.PlatName)
                    {
                        if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                        {
                            ret = _rightPlat.CoverCloseTask(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            if (_leftPlat.CurrPlatSatus == Platform.PlatState.Complete || _leftPlat.CurrPlatSatus == Platform.PlatState.Idel)
                            {
                                ret = _leftPlat.CoverClose(ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            ret = _rightPlat.WaitCoverCloseTask(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            ret = _rightPlat.CoverDownTask(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        int[] axisList = { dropPos.MX.num, dropPos.MY.num, _rightPlat.DevParameter.AxisIndex };
                        float[] posList = { dropPos.MX.pos, dropPos.MY.pos, _systemParam.OnLineSafePosY2 };

                        ////判断左平台状态 左平台在待机位时也直接运行
                        if (_leftPlat.CurrPlatSatus == Platform.PlatState.Complete || _leftPlat.CurrPlatSatus == Platform.PlatState.Idel)
                        {
                            if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                            {
                                ret = _leftPlat.CoverDownTask(ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            axisList = new int[] { dropPos.MX.num, dropPos.MY.num, _leftPlat.DevParameter.AxisIndex, _rightPlat.DevParameter.AxisIndex };
                            posList = new float[] { dropPos.MX.pos, dropPos.MY.pos, _systemParam.OnLineSafePosY1, _systemParam.OnLineSafePosY2 };
                        }
                        ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                        if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                        {
                            ret = _rightPlat.WaitCoverDownTask(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            if (_leftPlat.CurrPlatSatus == Platform.PlatState.Complete || _leftPlat.CurrPlatSatus == Platform.PlatState.Idel)
                            {
                                ret = _leftPlat.WaitCoverDownTask(ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                        }
                    }
                }
                else
                {
                    if (platIndex == _leftPlat.PlatName)
                    {

                        if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                        {
                            ret = _leftPlat.CoverCloseTask(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            if (_rightPlat != null && (_rightPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                                _rightPlat.CurrPlatSatus == Platform.PlatState.Idel))
                            {
                                ret = _rightPlat.CoverClose(ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            ret = _leftPlat.WaitCoverCloseTask(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            ret = _leftPlat.CoverDownTask(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        int[] axisList = { dropPos.MX.num, _leftPlat.DevParameter.AxisIndex };
                        float[] posList = { dropPos.MX.pos, _systemParam.OnLineSafePosY1 };

                        ////判断右平台状态 右平台在待机位时也直接运行
                        if (_rightPlat != null && (_rightPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                            _rightPlat.CurrPlatSatus == Platform.PlatState.Idel))
                        {
                            if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                            {
                                ret = _rightPlat.CoverDownTask(ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            axisList = new int[] { dropPos.MX.num, _leftPlat.DevParameter.AxisIndex, _rightPlat.DevParameter.AxisIndex };
                            posList = new float[] { dropPos.MX.pos, _systemParam.OnLineSafePosY1, _systemParam.OnLineSafePosY2 };
                        }

                        ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                        if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                        {
                            ret = _leftPlat.WaitCoverDownTask(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            if (_rightPlat != null && (_rightPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                                _rightPlat.CurrPlatSatus == Platform.PlatState.Idel))
                            {
                                ret = _rightPlat.WaitCoverDownTask(ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                        }

                    }
                    else if (platIndex == _rightPlat.PlatName)
                    {

                        if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                        {
                            ret = _rightPlat.CoverCloseTask(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            if (_leftPlat.CurrPlatSatus == Platform.PlatState.Complete || _leftPlat.CurrPlatSatus == Platform.PlatState.Idel)
                            {
                                ret = _leftPlat.CoverClose(ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            ret = _rightPlat.WaitCoverCloseTask(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            ret = _rightPlat.CoverDownTask(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        int[] axisList = { dropPos.MX.num, _rightPlat.DevParameter.AxisIndex };
                        float[] posList = { dropPos.MX.pos, _systemParam.OnLineSafePosY2 };

                        ////判断左平台状态 左平台在待机位时也直接运行
                        if (_leftPlat.CurrPlatSatus == Platform.PlatState.Complete || _leftPlat.CurrPlatSatus == Platform.PlatState.Idel)
                        {
                            if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                            {
                                ret = _leftPlat.CoverDownTask(ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            axisList = new int[] { dropPos.MX.num, _leftPlat.DevParameter.AxisIndex, _rightPlat.DevParameter.AxisIndex };
                            posList = new float[] { dropPos.MX.pos, _systemParam.OnLineSafePosY1, _systemParam.OnLineSafePosY2 };
                        }

                        ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                        if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                        {
                            if (_leftPlat.CurrPlatSatus == Platform.PlatState.Complete || _leftPlat.CurrPlatSatus == Platform.PlatState.Idel)
                            {
                                ret = _leftPlat.WaitCoverDownTask(ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            ret = _rightPlat.WaitCoverDownTask(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }

                    }

                }
            }




            //检查废料真空

            uint ioValue = 0;
            ret = CheckVacuum(0, ref ioValue, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            if (ioValue != 1)
            {
                err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                MyLog.ErrLog(" ERR:" + err);
            }

            if (err == (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed)
            {
                RecvEvent?.Invoke(Lang.T("打开报警"), (int)PalletizeEventType.OPEN_BUZZER);

                //添加消息提示机制
                MessageResult r = MessageWindow.ShowDialog(Lang.T("废料真空异常,请确认"), MessageButton.Turn);
                RecvEvent?.Invoke(Lang.T("废料真空异常,请确认") + r.Type.ToString(), (int)PalletizeEventType.PALLETIZE_LOG);
                if (r.Type == ResultType.No)
                {
                    //选择了No 代表退出当前测试
                    err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    goto ERR;
                }
                else
                {
                    //选择了Turn  跳过当前操作继续执行
                    err = 0;
                    RecvEvent?.Invoke(Lang.T("关闭报警"), (int)PalletizeEventType.CLOSE_BUZZER);
                }
            }

            //破真空 丢板边  
            string[] VacuumList = GetVacuumList(dropPos.vacuumNum);//dropPos.vacuumNum.Split(',');
            for (int j = 0; j < VacuumList.Length; j++)
            {
                //关闭真空吸
                ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                //打开真空破
                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            Thread.Sleep(_systemParam.PcbOutVacuumCloseTime * 100); //破真空时间

            for (int j = 0; j < VacuumList.Length; j++)
            {
                //关闭真空破
                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            if (!_inMaterial && _systemParam.WasteDischargeMethod != Model.Enum.TrayTran.WasteDischargeMethodEnum.FIXED_POS_NOT_PLAT)
            {
                //移动平台回来 这里不做等待 在后续动作中判定等待
                if (platIndex == _leftPlat.PlatName)
                {

                    if (PType == PalletizeType.Double_Suction)
                    {
                        ret = motion.Move(_leftPlat.DevParameter.AxisIndex, _leftPlatPos, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }
                    else if (PType == PalletizeType.Single_Suction)
                    {
                        ret = motion.Move(_leftPlat.DevParameter.AxisIndex, _systemParam.OnLineSafePosY1, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }
                    if (_leftPlat.CurrPlatPos == PlatPos.SafePos && (_leftPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                    _leftPlat.CurrPlatSatus == Platform.PlatState.Idel))
                    {
                        ret = motion.Move(_leftPlat.DevParameter.AxisIndex, _systemParam.OnLineSafePosY1, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }
                    //判断右平台状态 右平台在待机位时也直接运行
                    if (_rightPlat != null && (_rightPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                        _rightPlat.CurrPlatSatus == Platform.PlatState.Idel))
                    {
                        ret = motion.Move(_rightPlat.DevParameter.AxisIndex, _systemParam.OnLineSafePosY2, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }
                }
                else if (platIndex == _rightPlat.PlatName)
                {
                    //当前逻辑待确认完善
                    if (PType == PalletizeType.Double_Suction)
                    {
                        ret = motion.Move(_rightPlat.DevParameter.AxisIndex, _rightPlatPos, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }
                    else if (PType == PalletizeType.Single_Suction)
                    {
                        ret = motion.Move(_rightPlat.DevParameter.AxisIndex, _systemParam.OnLineSafePosY2, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }
                    //判断左平台状态 左平台在待机位时也直接运行
                    if (_leftPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                        _leftPlat.CurrPlatSatus == Platform.PlatState.Idel)
                    {
                        float pos = PType == PalletizeType.Single_Suction ? _systemParam.OnLineSafePosY1 : _leftPlatPos;
                        ret = motion.Move(_leftPlat.DevParameter.AxisIndex, pos, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }
                }

            }
            if (AxisWX != -1)
            {
                //废料皮带运动
                motion.SetPosition(AxisWX, 0, ref err);
                motion.Move(AxisWX, 300, false, ref err);
            }


            if (_inMaterial)
            {
                _inMaterial = false;
                //更新平台状态
                if (platIndex == _leftPlat.PlatName)//左平台取料
                {
                    RecvEvent?.Invoke("丢废料-左平台状态变更", (int)PalletizeEventType.PALLETIZE_LOG);
                    _leftPlat.TakeCompleted();
                    Thread.Sleep(500);
                    _leftPlat.TransferLoadComplete();
                }
                else if (platIndex == _rightPlat.PlatName)
                {
                    RecvEvent?.Invoke("丢废料-右平台状态变更", (int)PalletizeEventType.PALLETIZE_LOG);
                    _rightPlat.TakeCompleted();
                    Thread.Sleep(500);
                    _rightPlat.TransferLoadComplete();
                }
            }
            //// 如果是先出料,就将轴运动到入料口
            //if (_systemParam.OutFirst_IX)
            //{
            //    if (!MoveToPcbInPos(ref err)) return false;
            //}

            return true;
        ERR:
            waste = false;
            return false;
        }
        #endregion

        #region 检查进出料移载防撞逻辑
        /// <summary>
        /// 避让逻辑 暂时无用  避让在上层处理了
        /// </summary>
        /// <param name="feed">true-入料防撞 false-出料防撞</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool AvoidanceCheck(bool feed,ref int err )
        {
            bool ret = true;
            if(feed)
            {
                _avoidance = true;
                //检查出料
            }
            else
            {

            }

            return ret;
        }

        #endregion

        /// <summary>
        /// 清除报警
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool ClearAlarm(ref int err)
        {
            //if (_EnablePLC)
            //{
            //    bool ret = plc.SetOutput(_systemIO.Output.ClearAlarm_PLC.index, 1, ref err);
            //    return ret;
            //}
            return true;
        }
        /// <summary>
        ///设置进出料轴及调宽轴相关参数 
        /// 这个方法需要后续根据更多的设备应用场景考虑怎么添加参数做到自适应
        /// </summary>
        /// <param name="speed">输板速度</param>
        /// <param name="MultiSpeed">定点慢行速度</param>
        /// <param name="decTime">减速时间</param>
        /// <param name="SlowTime">慢行时间</param>
        /// <param name="inWith">基板板宽</param>
        /// <param name="outWith">出板板宽</param>
        /// <param name="clampPcb">靠板距离</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool SetPcbWith( float speed ,float MultiSpeed,float decTime,float SlowTime, float inWith, float outWith, float clampPcb, ref int err)
        {
            //bool ret = ((DeltaMontion)plc).SetPLCParam(_systemParam.iAxisIY, "conveyWidthPosition", inWith, ref err);
            //if (!ret) return false;
            //ret = ((DeltaMontion)plc).SetPLCParam(_systemParam.iAxisIY, "clampWidthPosition", inWith - clampPcb, ref err);
            //if (!ret) return false;
            //if (_systemParam.iAxisOY != -1)
            //{
            //    ret = ((DeltaMontion)plc).SetPLCParam(_systemParam.iAxisOY, "conveyWidthPosition", outWith, ref err);
            //   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            //    ret = ((DeltaMontion)plc).SetPLCParam(_systemParam.iAxisOY, "clampWidthPosition", outWith - clampPcb, ref err);
            //   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            //}

            ////输板速度
            //ret = ((DeltaMontion)plc).SetPLCParamByInt(_systemParam.iAxisIX, "autoSpeed", (uint)speed, ref err);
            //if (!ret) return false;
            //ret = ((DeltaMontion)plc).SetPLCParamByInt(_systemParam.iAxisOX, "autoSpeed", (uint)speed, ref err);
            //if (!ret) return false;

            ////慢行速度
            //ret = ((DeltaMontion)plc).SetPLCParamByInt(_systemParam.iAxisIX, "MultiSpeed", (uint)MultiSpeed, ref err);
            //if (!ret) return false;
            //ret = ((DeltaMontion)plc).SetPLCParamByInt(_systemParam.iAxisOX, "MultiSpeed", (uint)MultiSpeed, ref err);
            //if (!ret) return false;

            ////减速时间
            //ret = ((DeltaMontion)plc).SetPLCParamByInt(_systemParam.iAxisIX, "dec", (uint)decTime, ref err);
            //if (!ret) return false;
            //ret = ((DeltaMontion)plc).SetPLCParamByInt(_systemParam.iAxisOX, "dec", (uint)decTime, ref err);
            //if (!ret) return false;


            ////慢行时间
            //ret = ((DeltaMontion)plc).SetPLCParamByInt(_systemParam.iAxisIX, "SlowTime", (uint)SlowTime, ref err);
            //if (!ret) return false;
            //ret = ((DeltaMontion)plc).SetPLCParamByInt(_systemParam.iAxisOX, "SlowTime", (uint)SlowTime, ref err);
            //if (!ret) return false;

            return true;
        }

        /// <summary>
        /// 设置PLC轴原点回零值
        /// </summary>
        /// <param name="axisIndex"></param>
        /// <param name="offset"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool SetPLCHomeOffset(int axisIndex,float offset, ref int err)
        {
            err = 0;
            bool ret = ((DeltaMontion)plc).SetPLCParam(axisIndex, "homeOffset", offset, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            return true;
        }

        /// <summary>
        /// 入料宽度
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool FeedTrackWidth(float pos, ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            _state = TaskState.WORK;
            bool ret = true;
            err = 0;
            //if (_EnablePLC)
            //{
            //   ret  = plc.Move(_systemParam.iAxisIY, pos, true, ref err);
            //    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //    ret = plc.WaitAxis(_systemParam.iAxisIY, ref err);
            //    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //}
            //else
            //{
                ret = motion.Move(AxisIY, pos - _systemParam.HomeOffset_IY, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(_systemParam.iAxisIY, pos - _systemParam.HomeOffset_IY,0.1f,ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //}

            _state = TaskState.STANDBY;
            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }

        /// <summary>
        /// 出料宽度调整
        /// </summary>
        /// <param name="pos"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool OutputTrackWidth(float pos, ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }

            _state = TaskState.WORK;
            bool ret = true;
            if (AxisOY != -1)
            {
                //ret = motion.Move(_systemParam.iAxisOY, pos, true, ref err);
                //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                //ret = motion.WaitAxis(_systemParam.iAxisOY, ref err);
                //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.Move(AxisOY, pos - _systemParam.HomeOffset_OY, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(AxisOY, pos - _systemParam.HomeOffset_OY, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            _state = TaskState.STANDBY;
            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }
        /// <summary>
        /// 入料传送
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool MoveFeedingTrack(bool value, ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;

            if (value)
            {
                ret = FeedTrackTask(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            return ret;
        }

        /// <summary>
        /// 出料传送
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool MoveOutTrack(bool value, ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            if (value)
            {
                ret = DischargeTrackTask(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            return ret;
        }
        /// <summary>
        /// 出料气缸切换
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        private  bool SwitchCylinderDischarge(bool value, ref int err)
        {
            //待添加检测信号
            err = 0;
            if (value)
            {
                if (_systemIO.Output.Cylinder_Discharge_Open.enable)
                {
                    motion.SetOutput(_systemIO.Output.Cylinder_Discharge_Open.index, 1, ref err);
                    motion.SetOutput(_systemIO.Output.Cylinder_Discharge_Close.index, 0, ref err);
                }
            }
            else
            {
                if (_systemIO.Output.Cylinder_Discharge_Open.enable)
                {
                    motion.SetOutput(_systemIO.Output.Cylinder_Discharge_Open.index, 0, ref err);
                    motion.SetOutput(_systemIO.Output.Cylinder_Discharge_Close.index, 1, ref err);
                }
            }
            return true;
        }

        /// <summary>
        /// 移栽入料气缸
        /// </summary>
        /// <param name="up"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool SwitchPalletizeIn(bool up, ref int err)
        {
            //判断当前气缸是否存在  带实现该方法
            bool ret = true;
            if (!_systemIO.Output.PcbInDown.enable && !_systemIO.Output.PcbInUp.enable)
            {
                return true;
            }
            if (_systemIO.Output.PcbInDown.enable != _systemIO.Output.PcbInUp.enable)
            {
                MessageWindow.ShowDialog(Lang.T("移载出料取料气缸升降IO设置有误，请确认一下IO参数配置文件！"), MessageButton.Yes);
                MyLog.TLog(ThisFile, "SwitchPalletizeIn", err, Lang.T("移载出料取料气缸升降IO设置有误，请确认一下IO参数配置文件！"));
                return false;
            }
        START:
            if (up)
            {

                ret = motion.SetOutput(_systemIO.Output.PcbInDown.index, 0, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_PCBIN_UP_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                ret = motion.SetOutput(_systemIO.Output.PcbInUp.index, 1, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_PCBIN_UP_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }

                //检测气缸是否到位 
                uint io = 0;
                for (int i = 0; i < 1000; i++)
                {
                    if (RunStopFlag)
                    {
                        return true;
                    }
                    if (_pause && !_focStop)
                    {
                        ret = motion.SetOutput(_systemIO.Output.PcbInDown.index, 0, ref err);
                        ret = ret = motion.SetOutput(_systemIO.Output.PcbInUp.index, 0, ref err);
                        //阻塞
                        pauseEvent.WaitOne();
                        if (!_start) return true;
                        goto START;
                    }
                    if (_emerg)
                    {
                        goto ERR;
                    }
                    ret = motion.GetInput(_systemIO.Input.PcbInUp.index, ref io, ref err);
                    if (!ret)
                    {
                        ret = false;
                        break;
                    }
                    if (io == 1) break;
                    Thread.Sleep(4);
                }

                if (ret)
                {
                    if (io == 0)
                    {
                        ret = false;
                        err = (int)SystemErr.Err_Palletize_PCBIN_UP_Failed;
                    }
                }
            }
            else
            {
                if (_focStop) return true;
                ret = motion.SetOutput(_systemIO.Output.PcbInUp.index, 0, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_PCBIN_DOWN_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                ret = motion.SetOutput(_systemIO.Output.PcbInDown.index, 1, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_PCBIN_DOWN_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }

                //检测气缸是否到位

                uint io = 0;
                for (int i = 0; i < 1000; i++)
                {
                    if (RunStopFlag)
                    {
                        return true;
                    }
                    if (_pause && !_focStop)
                    {
                        ret = motion.SetOutput(_systemIO.Output.PcbInDown.index, 0, ref err);
                        ret = ret = motion.SetOutput(_systemIO.Output.PcbInUp.index, 0, ref err);
                        //阻塞
                        pauseEvent.WaitOne();
                        if (!_start) return true;
                        goto START;
                    }
                    if (_emerg)
                    {
                        goto ERR;
                    }
                    ret = motion.GetInput(_systemIO.Input.PcbInDown.index, ref io, ref err);
                    if (!ret)
                    {
                        ret = false;
                        break;
                    }
                    if (io == 1) break;
                    Thread.Sleep(4);
                }

                if (ret)
                {
                    if (io == 0)
                    {
                        ret = false;
                        err = (int)SystemErr.Err_Palletize_PCBIN_DOWN_Failed;
                    }
                }
            }
            return true;
        ERR:
            ret = false;
            return ret;
        }
        /// <summary>
        /// 移栽出料气缸
        /// </summary>
        /// <param name="up"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool SwitchPalletizeOut(bool up, ref int err)
        {

            //判断当前气缸是否存在  待实现该方法
            bool ret = true;
            if (!_systemIO.Output.PcbOutDown.enable && !_systemIO.Output.PcbOutUp.enable)
            {
                return true;
            }
            if (_systemIO.Output.PcbOutDown.enable != _systemIO.Output.PcbOutUp.enable)
            {
                MessageWindow.ShowDialog(Lang.T("移载出料取料气缸升降IO设置有误，请确认一下IO参数配置文件！"), MessageButton.Yes);
                MyLog.TLog(ThisFile, "SwitchPalletizeOut", err, Lang.T("移载出料取料气缸升降IO设置有误，请确认一下IO参数配置文件！"));
                return false;
            }
        START:
            if (up)
            {
                ret = motion.SetOutput(_systemIO.Output.PcbOutDown.index, 0, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_PCBOUT_UP_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                ret = motion.SetOutput(_systemIO.Output.PcbOutUp.index, 1, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_PCBOUT_UP_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }

                //检测气缸是否到位
                uint io = 0;
                for (int i = 0; i < 1000; i++)
                {
                    if (RunStopFlag)
                    {
                        return true;
                    }
                    if (_pause && !_focStop)
                    {
                        ret = motion.SetOutput(_systemIO.Output.PcbOutDown.index, 0, ref err);
                        ret = ret = motion.SetOutput(_systemIO.Output.PcbOutUp.index, 0, ref err);
                        //阻塞
                        pauseEvent.WaitOne();
                        if (!_start) return true;
                        goto START;
                    }
                    if (_emerg)
                    {
                        goto ERR;
                    }
                    ret = motion.GetInput(_systemIO.Input.PcbOutUp.index, ref io, ref err);
                    if (!ret)
                    {
                        ret = false;
                        break;
                    }
                    if (io == 1) break;
                    Thread.Sleep(4);
                }

                if (ret)
                {
                    if (io == 0)
                    {
                        ret = false;
                        err = (int)SystemErr.Err_Palletize_PCBOUT_UP_Failed;
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                }
            }
            else
            {
                if (_focStop) return true;
                ret = motion.SetOutput(_systemIO.Output.PcbOutUp.index, 0, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_PCBOUT_DOWN_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                ret = motion.SetOutput(_systemIO.Output.PcbOutDown.index, 1, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_PCBOUT_DOWN_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }

                //检测气缸是否到位
                uint io = 0;
                for (int i = 0; i < 1000; i++)
                {
                    if (RunStopFlag)
                    {
                        return true;
                    }
                    if (_pause && !_focStop)
                    {
                        ret = motion.SetOutput(_systemIO.Output.PcbOutDown.index, 0, ref err);
                        ret = ret = motion.SetOutput(_systemIO.Output.PcbOutUp.index, 0, ref err);
                        //阻塞
                        pauseEvent.WaitOne();
                        if (!_start) return true;
                        goto START;
                    }
                    if (_emerg)
                    {
                        goto ERR;
                    }
                    ret = motion.GetInput(_systemIO.Input.PcbOutDown.index, ref io, ref err);
                    if (!ret)
                    {
                        ret = false;
                        break;
                    }
                    if (io == 1) break;
                    Thread.Sleep(4);
                }

                if (ret)
                {
                    if (io == 0)
                    {
                        ret = false;
                        err = (int)SystemErr.Err_Palletize_PCBOUT_DOWN_Failed;
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                }
            }
            return true;
        ERR:
            ret = false;
            return ret;
        }

        /// <summary>
        /// 获取移栽升降气缸状态
        /// </summary>
        /// <param name="state"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool GetCylinderState(ref bool state, ref int err)
        {

            //state true 代表都在上升状态 false 代表 不都是在上升状态
            state = true;
            uint io1 = 0;
            uint io2 = 0;
            bool ret = true;
            if (_systemIO.Input.PcbOutUp.enable)
            {
                ret = motion.GetInput(_systemIO.Input.PcbOutUp.index, ref io1, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            else
            {
                io1 = 1;
            }
            if (_systemIO.Input.PcbInUp.enable)
            {
                ret = motion.GetInput(_systemIO.Input.PcbInUp.index, ref io2, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            else
            {
                io2 = 1;
            }
            if (io1 != io2)
            {
                state = false;
            }
            if (io1 == 0 && io2 == 0)
            {
                state = false;
            }
            return true;
        }

        protected string[] GetVacuumList(string vacuumNum) 
        { 
            string defVal = Lang.T("预设值");
            if (!defVal.Equals(vacuumNum) && !string.IsNullOrEmpty(vacuumNum)) return vacuumNum.Split(',');
            string[] list = new string[_sysLRParam.OutVacuumNum];
            for (int i = 1; i <= _sysLRParam.OutVacuumNum; i++) 
            {
                list[i - 1] = i.ToString();
            }
            return list;
        }

        ///// <summary>
        ///// 入料取料任务
        ///// </summary>
        ///// <param name="index"></param>
        ///// <param name="err"></param>
        ///// <returns></returns>
        //public virtual bool PcbaInTask1(int index, ref int err)
        //{
        //    int repeatCnt = 0;
        //    bool turn = false;
        //    float upPos = 0;
        //    if (!_init)
        //    {
        //        err = (int)SystemErr.Err_Palletize_NOT_INIT;
        //        return false;
        //    }
        //    _state = TaskState.WORK;

        //    CoordSystem coord = _sysLRParam.PosIn;
        //    string[] VacuumList = GetVacuumList(coord.vacuumNum); //coord.vacuumNum.Split(',');
        //    //如果还是置料中状态 代表有料还没放
        //    _palletizeState = PalletizeState.PCB_TASK_IN;
        //    if (_inMaterial)
        //        goto MATERIAL;
        //    //先把Z轴上升
        //    bool ret = motion.Move(coord.MZ.num, 0, true, ref err);
        //    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //    ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
        //    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

        //    //如果存在MY轴和MR轴 先在安全工作范围内旋转R轴 
        //    if (coord.MX.enable && coord.MR.enable && coord.MY.enable)
        //    {
        //        bool rotateR = false;
        //        ret = SafetyMoveLogic(coord, _systemParam.WorkPos_MX, _systemParam.WorkPos_MY,
        //                    _systemParam.SafeRevolve_MX, _systemParam.SafeRevolve_MY,ref rotateR, ref err);
        //        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

        //        if (rotateR)
        //        {
        //            //判定到达位置
        //            float targetPos_MX = _systemParam.WorkPos_MX > coord.MX.pos ? _systemParam.WorkPos_MX : coord.MX.pos;
        //            float targetPos_MY = _systemParam.WorkPos_MY > coord.MY.pos ? _systemParam.WorkPos_MY : coord.MY.pos;

        //            //旋转R轴
        //            int[] axisList = { coord.MX.num, coord.MY.num, coord.MR.num };
        //            float[] posList = { targetPos_MX, targetPos_MY, coord.MR.pos };

        //            ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
        //            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //            ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
        //            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //        }
        //        else
        //        {
        //            ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
        //            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //            ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
        //            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //        }
        //    }

        //    //移动到 取料位
        //    if (coord.MY.enable)
        //    {
        //        int[] axisList = { coord.MX.num, coord.MY.num };
        //        float[] posList = { coord.MX.pos, coord.MY.pos };

        //        ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
        //        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //        ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
        //        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //    }
        //    else
        //    {
        //        ret = motion.Move(coord.MX.num, coord.MX.pos, true, ref err);
        //        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //        ret = motion.WaitAxis(coord.MX.num, coord.MX.pos, 0.1f, ref err);
        //        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //    }

        //    REPEAT:
        //    #region 1.开移载吸嘴气缸->2.下Z轴->3.开真空吸并检查真空信号->失败则重试到1,成功则到4->4.发送取板到位给PLC->5.缓收Z轴->6.通知PLC取板完成->7.收Z轴升气缸
        //    err = 0;
        //    //下降移载气缸
        //    ret = SwitchPalletizeIn(false, ref err);
        //    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //    Console.WriteLine("Switch Palletize In");

        //    //Z轴下降到减速位置 这里的位置需要确认
        //    float decPos = coord.MZ.pos > _systemParam.PcbUpDecPos_MZ ? coord.MZ.pos - _systemParam.PcbUpDecPos_MZ : coord.MZ.pos;

        //    ret = motion.Move(coord.MZ.num, decPos, true, ref err);
        //    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //    ret = motion.WaitAxis(coord.MZ.num, decPos, 0.1f, ref err);
        //    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

        //    Console.WriteLine("Move MZ");

        //   RecvEvent?.Invoke( "关闭报警",(int)PalletizeEventType.CLOSE_BUZZER);
        //    // Z轴减速运动到位
        //    AxisParameter parameter = new AxisParameter();
        //    parameter.speed = _systemParam.PcbDecSpeed_MZ;
        //    ret = motion.Move(coord.MZ.num, parameter, coord.MZ.pos, true, ref err);
        //    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //    ret = motion.WaitAxis(coord.MZ.num, coord.MZ.pos, 0.1f, ref err);
        //    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //    Console.WriteLine("Move MZ 2");

        //    //判断类型  --当前类型默认 废料真空吸板 
        //    if (_systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.EX_FIXTURE2_TRANSPORT)
        //    {
        //        //关闭真空破
        //        ret = SwitchVacuumBreak(0, false, ref err);
        //        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //        //打开真空吸
        //        ret = SwitchVacuumSuction(0, true, ref err);
        //        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //    }
        //    else
        //    {
        //        //打开真空吸嘴
        //        for (int i = 0; i < VacuumList.Length; i++)
        //        {
        //            //关闭真空破
        //            ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[i]), false, ref err);
        //            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //            //打开真空吸
        //            ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[i]), true, ref err);
        //            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //        }
        //    }
        //    Console.WriteLine("Open Vacuum");

        //    Thread.Sleep(_systemParam.VacuumOpenTime * 100); //真空吸附时间
        //    err = 0;                                               // 发送取板到位给PLC 
        //    ret = SendTakeInToPLC(ref err);
        //    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

        //    //缓速上升
        //    upPos = coord.MZ.pos > _systemParam.PcbUpDecPos_MZ ? coord.MZ.pos - _systemParam.PcbUpDecPos_MZ : 0;
        //    parameter = new AxisParameter();
        //    parameter.speed = _systemParam.PcbDecSpeed_MZ;
        //    ret = motion.Move(coord.MZ.num, parameter, upPos, true, ref err);
        //    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //    ret = motion.WaitAxis(coord.MZ.num, upPos, 0.1f, ref err);
        //    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //    Console.WriteLine("Up Z");

        //    //真空吸附检测，缓上升后真空吸附检测
        //    uint ioValue = 0;

        //    if (_systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.EX_FIXTURE2_TRANSPORT)
        //    {
        //        ioValue = 0;
        //        ret = CheckVacuum(0, ref ioValue, ref err);
        //        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //        if (ioValue != 1)
        //        {
        //            err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
        //        }
        //    }
        //    else
        //    {
        //        //获取真空编号 
        //        for (int i = (_systemParam.NotDropWaste ? 1 : 0); i < VacuumList.Length; i++)
        //        {
        //            ioValue = 0;
        //            ret = CheckVacuum(Convert.ToInt32(VacuumList[i]), ref ioValue, ref err);
        //            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //            if (ioValue != 1)
        //            {
        //                err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
        //                break;
        //            }
        //        }
        //    }
        //    //吸附真空检测失败逻辑
        //    if (err == (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed)
        //    {
        //        if (_systemParam.PcbTaskFailAgain && repeatCnt == 0)
        //        {
        //            //缓速上升
        //            upPos = coord.MZ.pos > _systemParam.PcbUpDecPos_MZ ? coord.MZ.pos - _systemParam.PcbUpDecPos_MZ : 0;
        //            parameter = new AxisParameter();
        //            parameter.speed = _systemParam.PcbDecSpeed_MZ;//PcbUpDecPos_MZ
        //            ret = motion.Move(coord.MZ.num, parameter, upPos, true, ref err);
        //            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //            ret = motion.WaitAxis(coord.MZ.num, upPos, 0.1f, ref err);
        //            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

        //            //关闭真空
        //            for (int i = 0; i < VacuumList.Length; i++)
        //            {
        //                //关闭真空破
        //                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[i]), false, ref err);
        //                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //                //关闭真空吸
        //                ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[i]), false, ref err);
        //                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //            }
        //            repeatCnt = 1;
        //            goto REPEAT;
        //        }
        //        else
        //        {
        //            //待添加逻辑 打开三色灯报警
        //                  RecvEvent?.Invoke("打开报警", (int)PalletizeEventType.OPEN_BUZZER);
        //            if (repeatCnt <= 1)
        //            {
        //                //添加消息提示机制
        //                MessageResult r = MessageWindow.ShowDialog("入料取料失败,是否再复吸一次?", MessageButton.Turn);
        //                if (r.Type == ResultType.Yes)
        //                {
        //                    err = 0;
        //                    //缓速上升
        //                    upPos = coord.MZ.pos > _systemParam.PcbUpDecPos_MZ ? coord.MZ.pos - _systemParam.PcbUpDecPos_MZ : 0;
        //                    parameter = new AxisParameter();
        //                    parameter.speed = _systemParam.PcbDecSpeed_MZ;
        //                    ret = motion.Move(coord.MZ.num, parameter, upPos, true, ref err);
        //                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //                    ret = motion.WaitAxis(coord.MZ.num, upPos, 0.1f, ref err);
        //                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

        //                    //上升气缸
        //                    ret = SwitchPalletizeIn(true, ref err);
        //                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

        //                    //关闭真空
        //                    for (int i = 0; i < VacuumList.Length; i++)
        //                    {
        //                        //关闭真空破
        //                        ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[i]), false, ref err);
        //                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //                        //关闭真空吸
        //                        ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[i]), false, ref err);
        //                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //                    }
        //                    repeatCnt = 2;
        //                    goto REPEAT;
        //                }
        //                else if (r.Type == ResultType.No)
        //                {
        //                    //选择了No 代表退出当前测试
        //                    err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
        //                    goto ERR;
        //                }
        //                else if (r.Type == ResultType.Turn)
        //                {
        //                    //选择了Turn  跳过当前操作继续执行
        //                    err = 0;
        //                    turn = true;
        //                }
        //                //关闭三色灯报警
        //            }
        //            else if (repeatCnt == 2)
        //            {
        //                MessageResult r = MessageWindow.ShowDialog("复吸失败,是否跳过当前动作继续运行?", MessageButton.YesNo);
        //                if (r.Type == ResultType.Yes)
        //                {
        //                    err = 0;
        //                    turn = true;
        //                }
        //                else if (r.Type == ResultType.No)
        //                {
        //                    //选择了No 代表退出当前测试
        //                    err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
        //                    goto ERR;
        //                }
        //            }

        //        }
        //    }

        //    Console.WriteLine("Check Vacuum");
        //   RecvEvent?.Invoke( "关闭报警",(int)PalletizeEventType.CLOSE_BUZZER);


        //    //上升Z轴
        //    ret = motion.Move(coord.MZ.num, 0, true, ref err);
        //    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //    ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
        //    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

        //    //通知PLC 取板完成
        //    ret = plc.SetOutput(_systemIO.Output.TakeIn.index, 0, ref err);
        //    ret = plc.SetOutput(_systemIO.Output.TakeOut.index, 1, ref err);
        //    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

        //    //上升移载气缸
        //    ret = SwitchPalletizeIn(true, ref err);
        //    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }


        //    //如果是双升降气缸
        //    if (_systemParam.TransferDualCylinder)
        //    {
        //        //判断当前平台状态
        //        if (index == 0)//左平台取料
        //        {
        //            if (_leftPlat.CurrPlatSatus != Platform.PlatState.Idel) //平台不处于空闲中不可以置料
        //            {
        //                _inMaterial = true;
        //                _state = TaskState.STANDBY;
        //                return true;
        //            }
        //        }
        //        else
        //        {
        //            if (_rightPlat.CurrPlatSatus != Platform.PlatState.Idel) //平台不处于空闲中不可以置料
        //            {
        //                _inMaterial = true;
        //                _state = TaskState.STANDBY;
        //                return true;
        //            }
        //        }
        //    }
        //#endregion 1.开移载吸嘴气缸->2.下Z轴->3.开真空吸并检查真空信号->失败则重试到1,成功则到4->4.发送取板到位给PLC->5.缓收Z轴->6.通知PLC取板完成->7.收Z轴升气缸
        //MATERIAL:
        //    #region 置料到平台
        //    List<CoordSystem> coords = new List<CoordSystem>();
        //    if (index == 0)//左平台取料
        //    {
        //        coords = _sysLRParam.LeftPlaInPos;
        //    }
        //    else if (index == 1)
        //    {
        //        coords = _sysLRParam.RightPlaInPos;
        //    }
        //    //临时开发逻辑
        //    if (_systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.EX_FIXTURE2_TRANSPORT)
        //    {
        //        uint io = 0;
        //        ret = motion.GetInput(_systemIO.Input.TransportPlat.index, ref io, ref err);
        //        if (io == 1)
        //        {
        //            //判定中转平台是否有料
        //            ret = MaterialByTransport(index, coords, turn, ref err);
        //            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //        }
        //        else
        //        {
        //            ret = MaterialByOut(index, coords, turn, ref err);
        //            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //        }
        //    }
        //    else
        //    {
        //        ret = MaterialPlacement(index, coords, turn, ref err);
        //        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
        //    }
        //    PlatInCnt++;
        //    if (PlatInCnt == coords.Count)
        //    {
        //        PlatInCnt = 0;
        //        //刷新状态 来料任务状态
        //        _palletizeState = PalletizeState.PCB_TASK_IN_COMPLETE;
        //    }
        //    #endregion 置料到平台
        //    _state = TaskState.STANDBY;
        //    return ret;
        //ERR:
        //    _state = TaskState.STANDBY;
        //    return false;
        //}

        /// <summary>
        /// 判断轴是否到位
        /// </summary>
        /// <param name="coord"></param>
        /// <param name="isInPlace"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool JudgeAxisPosIsInPlace(CoordSystem coord, out bool isInPlace, ref int err)
        {
            bool ret = false;
            float pos = 0;
            isInPlace = true;
            if (coord.MR.enable) 
            {
                ret = motion.GetPosition(coord.MR.num, ref pos, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (Math.Abs(pos - coord.MR.pos) > 0.1f)
                {
                    isInPlace = false;
                    return true;
                }
            }
            if (coord.MY.enable)
            {
                ret = motion.GetPosition(coord.MY.num, ref pos, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (Math.Abs(pos - coord.MY.pos) > 0.1f)
                {
                    isInPlace = false;
                    return true;
                }
            }
            if (coord.MX.enable)
            {
                ret = motion.GetPosition(coord.MX.num, ref pos, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (Math.Abs(pos - coord.MX.pos) > 0.1f)
                {
                    isInPlace = false;
                    return true;
                }
            }
            return true;
        }



        /// <summary>
        /// 是否触发置板侦测
        /// </summary>
        /// <returns></returns>
        public virtual bool IsTriggerPositionPlateDetection(ref int err) 
        {
            if (!_systemIO.Input.Palletize1.enable && !_systemIO.Input.Palletize2.enable) return false;// 不启用即没触发
            uint ioVal = 0;
            if (_systemIO.Input.Palletize1.enable) 
            {
                motion.GetInput(_systemIO.Input.Palletize1.index, ref ioVal, ref err);
               // WriteTmpLogger($"_systemIO.Input.Palletize1.index[{_systemIO.Input.Palletize1.index}] : {ioVal}");
                if (ioVal == 1) return true;
            }
            if (_systemIO.Input.Palletize2.enable)
            {
                motion.GetInput(_systemIO.Input.Palletize2.index, ref ioVal, ref err);
               // WriteTmpLogger($"_systemIO.Input.Palletize2.index[{_systemIO.Input.Palletize2.index}] : {ioVal}");
                if (ioVal == 1) return true;
            }
            return false;
        }


        /// <summary>
        /// 判断入料使用废料真空
        /// </summary>
        /// <param name="vacuumList"></param>
        /// <returns></returns>
        protected string[] JudgeWasteVacuum(string[] vacuumList)
        {
            if (!_systemParam.InMatNotUsedWasteVac) return vacuumList;
            List<string> list = vacuumList.ToList();
            list.Remove("0");
            return list.ToArray();
        }



        /// <summary>
        /// 中转置料动作 -从出料位吸取治具到中转台 （一边平台在切割，一边平台要出料）
        /// </summary>
        /// <param name="index"></param>
        /// <param name="havePcb">true.带料  false.不带料</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool MoveTransportByOut(int index, ref int err)
        {
            /*            var dl = new List<(string, string)>
                        {
                            ("MaterialByTransport","Start"),
                            ("index",index.ToString()),
                        };
                        DebugLog.AddLogger(dl, Level.Start);*/
            _state = TaskState.WORK;
            _fixState = TransportState.FIX_TRANSPORT;
            dl.Clear();
            dl.Add(("MoveTransportByOut Start index", index.ToString()));
            DebugLog.AddLogger(dl, Level.Start);

            AxisParameter parameter = new AxisParameter();
            float decPos = 0;
            string[] VacuumList = null;
            uint ioValue = 0;
            float upPos = 0;
            int repeatCnt = 0;
            bool ret = true;
            //获取出料点坐标
            //出料取料
            CoordSystem outCoords = new CoordSystem();
            CoordSystem tranCood = _sysLRParam.TransportPos;
            if (index == 0)
            {
                outCoords = _sysLRParam.LeftOutPos[0];
            }
            else if (index == 1)
            {
                outCoords = _sysLRParam.RightOutPos[0];
            }

            CoordSystem coord = _sysLRParam.PosIn;
            VacuumList = GetVacuumList(coord.vacuumNum);
  
              repeatCnt = 0;
            //先把Z轴上升
            ret = motion.Move(outCoords.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(outCoords.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //如果存在MY轴和MR轴 先在安全工作范围内旋转R轴  当前逻辑不满足所有设备 后面有新的需求后需要重载
            if (outCoords.MX.enable && outCoords.MR.enable && outCoords.MY.enable)
            {
                bool rotateR = false;
                ret = SafetyMoveLogic(outCoords, _systemParam.WorkPos_MX, _systemParam.WorkPos_MY,
                            _systemParam.SafeRevolve_MX, _systemParam.SafeRevolve_MY, ref rotateR, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                if (rotateR)
                {
                    //判定到达位置
                    float targetPos_MX = 0;
                    float targetPos_MY = 0;
                    if (index == 0)
                    {
                        targetPos_MX = _systemParam.WorkPos_MX > outCoords.MX.pos ? _systemParam.WorkPos_MX : outCoords.MX.pos;
                        targetPos_MY = _systemParam.SafeRevolve_MY < outCoords.MY.pos ? _systemParam.SafeRevolve_MY : outCoords.MY.pos;

                    }
                    else
                    {
                        targetPos_MX = _systemParam.SafeRevolve_MX < outCoords.MX.pos ? _systemParam.SafeRevolve_MX : outCoords.MX.pos;
                        targetPos_MY = _systemParam.SafeRevolve_MY < outCoords.MY.pos ? _systemParam.SafeRevolve_MY : outCoords.MY.pos;
                    }
                    //旋转R轴
                    int[] axisList = { outCoords.MX.num, outCoords.MY.num/*, outCoords.MR.num*/ };
                    float[] posList = { targetPos_MX, targetPos_MY, /*outCoords.MR.pos*/ };
                    //旋转R轴
                    ret = motion.Move(outCoords.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(outCoords.MR.num, coord.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    ret = motion.Move(outCoords.MR.num, outCoords.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(outCoords.MR.num, outCoords.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }

            if (outCoords.MY.enable)
            {
                //int[] axisList = { coords[i].MX.num, coords[i].MY.num, coords[i].Y.num };
                //float[] posList = { coords[i].MX.pos, coords[i].MY.pos, coords[i].Y.pos };
                int[] axisList = { outCoords.MX.num, outCoords.MY.num };
                float[] posList = { outCoords.MX.pos, outCoords.MY.pos };
                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else
            {
                ret = motion.Move(outCoords.MX.num, outCoords.MX.pos, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(outCoords.MX.num, outCoords.MX.pos, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

        //等待到位信号

        REPEAT:


            decPos = outCoords.MZ.pos > _systemParam.PcbDownDecPos_MZ ? outCoords.MZ.pos - _systemParam.PcbDownDecPos_MZ : outCoords.MZ.pos;

            //下降到指定位置 减速慢行
            //Z轴下降到减速位置 这里的位置需要确认    
            ret = motion.Move(outCoords.MZ.num, decPos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(outCoords.MZ.num, decPos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            // Z轴减速运动到位
            parameter = new AxisParameter();
            parameter.speed = _systemParam.PcbDecSpeed_MZ;
            ret = motion.Move(outCoords.MZ.num, parameter, outCoords.MZ.pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(outCoords.MZ.num, outCoords.MZ.pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //开真空
            for (int j = 0; j < VacuumList.Length; j++)
            {
                if (Convert.ToInt32(VacuumList[j]) == 0) continue;
                //关闭真空破
                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                //打开真空吸
                ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            //真空吸时间
            Thread.Sleep(_systemParam.VacuumOpenTime * 100); //真空吸附时间

            upPos = outCoords.MZ.pos > _systemParam.PcbOutLiftingHeight_MZ ? outCoords.MZ.pos - _systemParam.PcbOutLiftingHeight_MZ : 0;
            //缓速上升 
            parameter = new AxisParameter();
            parameter.speed = _systemParam.PcbDecSpeed_MZ;
            ret = motion.Move(outCoords.MZ.num, parameter, upPos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(outCoords.MZ.num, upPos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //真空吸附检测
            ioValue = 0;
            //获取真空编号 
            for (int j = (_systemParam.NotDropWaste ? 1 : 0); j < VacuumList.Length; j++)
            {
                if (Convert.ToInt32(VacuumList[j]) == 0) continue;
                ioValue = 0;
                ret = CheckVacuum(Convert.ToInt32(VacuumList[j]), ref ioValue, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (ioValue != 1)
                {
                    err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                    break;
                }
            }

            //吸附真空检测失败逻辑
            if (err == (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed)
            {
                if (_systemParam.iAxisCJ != -1)
                {
                    _systemParam.PcbTaskFailAgain = false;  //有夹爪轴强制禁止重新取料
                    repeatCnt = 2;
                    MyLog.TLog(ThisFile, "MaterialByOut", err, "有夹爪轴强制禁止重新取料");
                }
                if (_systemParam.PcbTaskFailAgain && repeatCnt == 0)
                {
                    //缓速上升
                    upPos = outCoords.MZ.pos > _systemParam.PcbUpDecPos_MZ ? outCoords.MZ.pos - _systemParam.PcbUpDecPos_MZ : 0;
                    parameter = new AxisParameter();
                    parameter.speed = _systemParam.PcbDecSpeed_MZ;//PcbUpDecPos_MZ
                    ret = motion.Move(outCoords.MZ.num, parameter, upPos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(outCoords.MZ.num, upPos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    //关闭真空
                    for (int j = 0; j < VacuumList.Length; j++)
                    {
                        //关闭真空破
                        ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        //关闭真空吸
                        ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), false, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }
                    repeatCnt = 1;
                    goto REPEAT;
                }
                else
                {
                    //待添加逻辑 打开三色灯报警
                  RecvEvent?.Invoke(Lang.T("打开报警"), (int)PalletizeEventType.OPEN_BUZZER);
                    if (repeatCnt <= 1)
                    {
                        //添加消息提示机制
                        MessageResult r = MessageWindow.ShowDialog(Lang.T("吸取中转台失败,是否再复吸一次?如果选择复吸，请确认板子状态，防止压坏板！"), MessageButton.Yes);
                        RecvEvent?.Invoke(Lang.T("吸取中转台失败,是否再复吸一次?如果选择复吸，请确认板子状态，防止压坏板！") + r.Type.ToString(), (int)PalletizeEventType.PALLETIZE_LOG);
                       
                        if (r.Type == ResultType.Yes)
                        {
                            //缓速上升
                            upPos = outCoords.MZ.pos > _systemParam.PcbUpDecPos_MZ ? outCoords.MZ.pos - _systemParam.PcbUpDecPos_MZ : 0;
                            parameter = new AxisParameter();
                            parameter.speed = _systemParam.PcbDecSpeed_MZ;
                            ret = motion.Move(outCoords.MZ.num, parameter, upPos, true, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = motion.WaitAxis(outCoords.MZ.num, upPos, 0.1f, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            //上升气缸
                            ret = SwitchPalletizeIn(true, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            //关闭真空
                            for (int j = 0; j < VacuumList.Length; j++)
                            {
                                //关闭真空破
                                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                //关闭真空吸
                                ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), false, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                            repeatCnt = 2;
                            goto REPEAT;
                        }
                        else if (r.Type == ResultType.No)
                        {
                            //选择了No 代表退出当前测试
                            err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                             MyLog.ErrLog(" ERR:" + err); 
                            goto ERR;
                        }
                        else if (r.Type == ResultType.Turn)
                        {
                            //选择了Turn  跳过当前操作继续执行
                            err = 0;
                        }
                        //关闭三色灯报警
                    }
                    else if (repeatCnt == 2)
                    {
                        MessageResult r = MessageWindow.ShowDialog(Lang.T("复吸失败,是否跳过当前动作继续运行?"), MessageButton.Yes);
                        MyLog.TLog(ThisFile, "MoveTransportByOut", err, Lang.T("复吸失败,是否跳过当前动作继续运行?") + r.Type.ToString());
                        if (r.Type == ResultType.Yes)
                        {
                            err = 0;
                        }
                        else if (r.Type == ResultType.No)
                        {
                            //选择了No 代表退出当前测试
                            err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                             MyLog.ErrLog(" ERR:" + err); 
                            goto ERR;
                        }
                    }

                }
            }

            //上升Z轴
            ret = motion.Move(outCoords.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(outCoords.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }


            //移动到中转台位置
            MoveToTransport(true, ref err);
            //下降Z轴
            //下降到指定位置 减速慢行 
            decPos = tranCood.MZ.pos > _systemParam.PcbDownDecPos_MZ ? tranCood.MZ.pos - _systemParam.PcbDownDecPos_MZ : tranCood.MZ.pos;
            ret = motion.Move(tranCood.MZ.num, decPos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(tranCood.MZ.num, decPos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            // Z轴减速运动到位
            parameter = new AxisParameter();
            parameter.speed = _systemParam.PcbDecSpeed_MZ;
            ret = motion.Move(tranCood.MZ.num, parameter, tranCood.MZ.pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(tranCood.MZ.num, tranCood.MZ.pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //破真空
            for (int j = 0; j < VacuumList.Length; j++)
            {
                if (Convert.ToInt32(VacuumList[j]) == 0) continue;
                //关闭真空破
                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                //打开真空吸
                ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            //真空吸时间
            Thread.Sleep(_systemParam.PcbInVacuumCloseTime * 100); //真空吸附时间

            //上升Z轴
            ret = motion.Move(outCoords.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(outCoords.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            ////底下的动作不变 可以调用
            //MaterialPlacement(index, coords, turn, ref err);
            _state = TaskState.IDEL;
            _fixState = TransportState.FIX_TRANSPORT_COMPLETED;
            return true;
        ERR:
            _state = TaskState.IDEL;
            _inMaterial = false;
            return false;
        }





        /// <summary>
        /// 发生取板到位给PLC
        /// </summary>
        /// <returns></returns>
        protected bool SendTakeInToPLC(ref int err)
        {
            //bool isRerun = false;// 是否重新运行
            //uint iValue = 0;
            //bool ret = false;
            //do
            //{
            //    if (RunStopFlag)
            //    {
            //        return true;
            //    }
            //    isRerun = false;
            //    ret = plc.SetOutput(_systemIO.Output.TakeIn.index, 1, ref err);
            //    // 检测PLC反馈靠板打开信号
            //    for (int i = 0; i < 100; i++)
            //    {
            //        if (_pause)
            //        {
            //            pauseEvent.WaitOne();// 阻塞
            //            isRerun = true;// 重新运行
            //            break;
            //        }
            //        if (_emerg)
            //        {
            //            return false;// 
            //        }
            //        if (RunStopFlag)
            //        {
            //            return true;
            //        }
            //        ret = plc.GetInput(_systemIO.Input.allowTake.index, ref iValue, ref err);
            //        if (iValue == 1) break;
            //        Thread.Sleep(30);
            //    }
            //    if (isRerun) continue;
            //    if (iValue != 1)
            //    {
            //        ret = plc.SetOutput(_systemIO.Output.TakeIn.index, 0, ref err);
            //        err = (int)SystemErr.Err_Palletize_allowTake_Failed;
            //        return false;
            //    }
            //    break;
            //} while (true);
            return true;
        }





        /// <summary>
        /// 入料取料 移载界面调用使用
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool MoveToPcbaIn(ref int err)
        {
            Console.WriteLine("MoveToPcbaIn");
            err = 0;
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }

            _state = TaskState.WORK;
            CoordSystem coord = _sysLRParam.PosIn;
            //先把Z轴上升
            bool ret = motion.Move(coord.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //如果存在MY轴和MR轴 先在安全工作范围内旋转R轴 
            if (coord.MX.enable && coord.MR.enable && coord.MY.enable)
            {
                bool rotateR = false;
                ret = SafetyMoveLogic(coord, _systemParam.WorkPos_MX, _systemParam.WorkPos_MY,
                            _systemParam.SafeRevolve_MX, _systemParam.SafeRevolve_MY,ref rotateR, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                if (rotateR)
                {
                    //判定到达位置
                    float targetPos_MX = _systemParam.WorkPos_MX > coord.MX.pos ? _systemParam.WorkPos_MX : coord.MX.pos;
                    float targetPos_MY = _systemParam.WorkPos_MY > coord.MY.pos ? _systemParam.WorkPos_MY : coord.MY.pos;

                    //旋转R轴
                    int[] axisList = { coord.MX.num, coord.MY.num/*, coord.MR.num */};
                    float[] posList = { targetPos_MX, targetPos_MY/*, coord.MR.pos */};
                    //旋转R轴
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }

            //移动到 取料位
            if (coord.MY.enable)
            {
                int[] axisList = { coord.MX.num, coord.MY.num };
                float[] posList = { coord.MX.pos, coord.MY.pos };

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else
            {
                ret = motion.Move(coord.MX.num, coord.MX.pos, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(coord.MX.num, coord.MX.pos, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            _state = TaskState.STANDBY;
            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }

        /// <summary>
        /// 移动到中转台位置
        /// </summary>
        /// <param name="task">true 任务 false 界面</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool MoveToTransport(bool task, ref int err)
        {
            Console.WriteLine("MoveToPcbaIn");
            err = 0;
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            if (!task)
            {
                _state = TaskState.WORK;
            }
            CoordSystem coord = _sysLRParam.TransportPos;
            //先把Z轴上升
            bool ret = motion.Move(coord.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //如果存在MY轴和MR轴 先在安全工作范围内旋转R轴 
            if (coord.MX.enable && coord.MR.enable && coord.MY.enable)
            {
                bool rotateR = false;
                ret = SafetyMoveLogic(coord, _systemParam.WorkPos_MX, _systemParam.WorkPos_MY,
                            _systemParam.SafeRevolve_MX, _systemParam.SafeRevolve_MY, ref rotateR, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                if (rotateR)
                {
                    //判定到达位置
                    float targetPos_MX = _systemParam.WorkPos_MX > coord.MX.pos ? _systemParam.WorkPos_MX : coord.MX.pos;
                    float targetPos_MY = _systemParam.WorkPos_MY > coord.MY.pos ? _systemParam.WorkPos_MY : coord.MY.pos;

                    //旋转R轴
                    int[] axisList = { coord.MX.num, coord.MY.num/*, coord.MR.num */};
                    float[] posList = { targetPos_MX, targetPos_MY/*, coord.MR.pos*/ };
                    //旋转R轴
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }

            //移动到 取料位
            if (coord.MY.enable)
            {
                int[] axisList = { coord.MX.num, coord.MY.num };
                float[] posList = { coord.MX.pos, coord.MY.pos };

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else
            {
                ret = motion.Move(coord.MX.num, coord.MX.pos, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(coord.MX.num, coord.MX.pos, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            if (!task)
            {
                _state = TaskState.STANDBY;
            }
            return ret;
        ERR:
            if (!task)
            {
                _state = TaskState.STANDBY;
            }
            return false;
        }
        /// <summary>
        /// 检测切割检测结果，true 没有错误，false 有错误，错误信息在string 参数里
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool CheckVisionRst(ref string strRst)
        {
            if (_sysLRParam.CarrVisionChkPosList.Count <= 0) return true;

            bool rst = true;
            string str = "切割检测异常点：";
            if(_sysLRParam.CarrVisionChkPosList[0].PlatNo<=1) str = "左平台切割检测异常点：";
            else
             str = "右平台切割检测异常点：";

            for (int i = 0; i < _sysLRParam.CarrVisionChkPosList.Count; i++)
            {
                if (!_sysLRParam.CarrVisionChkPosList[i].bResult) rst = false;

                str += (i+1).ToString() + ",";

            }
            strRst = str;
             return rst;
        }
        /// <summary>
        /// 移动到出料处
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool MoveToPcbaOut(int index, ref int err, bool OKNGPos = true)
        {
            Console.WriteLine("MoveToPcbaOut");
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }

            //_state = TaskState.WORK;
            CoordSystem coord;
            if (OKNGPos)
            {
                coord = _sysLRParam.LeftOutPos[index];
            }
            else
            {
                coord = _sysLRParam.NGPos[index];
            }
            err = 0;

            //先把Z轴上升
            bool ret = motion.Move(coord.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            if (_systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.IN_FIXTURE && !_start)
            {
                ret = OPAxisSafeFun(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            //如果存在MY轴和MR轴 先在安全工作范围内旋转R轴 
            if (coord.MX.enable && coord.MR.enable && coord.MY.enable)
            {
                bool rotateR = false;
                ret = SafetyMoveLogic(coord, _systemParam.WorkPos_MX, _systemParam.WorkPos_MY,
                            _systemParam.SafeRevolve_MX, _systemParam.SafeRevolve_MY, ref rotateR, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                if (rotateR)
                {
                    //判定到达位置
                    float targetPos_MX = _systemParam.SafeRevolve_MX < coord.MX.pos ? _systemParam.SafeRevolve_MX : coord.MX.pos;
                    float targetPos_MY = _systemParam.SafeRevolve_MY < coord.MY.pos ? _systemParam.SafeRevolve_MY : coord.MY.pos;

                    //旋转R轴
                    int[] axisList = { coord.MX.num, coord.MY.num/*, coord.MR.num*/ };
                    float[] posList = { targetPos_MX, targetPos_MY/*, coord.MR.pos*/ };
                    //旋转R轴
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }

            if (coord.MY.enable)
            {
                int[] axisList = { coord.MX.num, coord.MY.num };
                float[] posList = { coord.MX.pos, coord.MY.pos };

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else
            {
                ret = motion.Move(coord.MX.num, coord.MX.pos, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(coord.MX.num, coord.MX.pos, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            if (_systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.IN_FIXTURE && !_start)
            {
                ret = OPAxisSafeWait(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            //_state = TaskState.STANDBY;
            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }
        public virtual bool MoveToCarrCameraFocalDistance(bool status, ref int err)
        {


            float pos = 0;
            err = 0;
            bool ret = true;
            int nAxis = AxisZ;

            if (!status)
            {

                pos = 0;
            }
            else
            {
                pos = _sysLRParam.MobileCameraFocalDistance;

            }
            bool runstate = false;
            ret = motion.IsStop(nAxis, ref runstate, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            if (runstate)
            {
                ret = motion.Move(nAxis, pos, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = motion.WaitAxis(nAxis, pos, 0.1f, ref err);
                if (!ret)
                {
                    ret = motion.Move(nAxis, pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    ret = motion.WaitAxis(nAxis, pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            return ret;
        }

        public virtual bool CarrVisionChk( int platIndex,ref int err)
        {
            for(int i=0;i<_sysLRParam.CarrVisionChkPosList.Count;i++)
            {
                _sysLRParam.CarrVisionChkPosList[i].bResult = true;
                if (i==0)   //第一次
                {

                    if (!MoveToPcbVisionChk(platIndex, true, 0, ref err))
                    {
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }

                } 
                else
                {
                    if (!MoveToPcbVisionChk(platIndex,false, i, ref err))
                    {
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }

                }

            }
            return  true;

        }
        public  bool MoveToPcbVisionChk(int platIndex, bool bIsFirst, int index, ref int err) //如果是第一次，需要移动Z轴
        {
            bool ret = false;
         
            MotionPointXYZR pt = new MotionPointXYZR();
            if (bIsFirst)
            {
                pt.X = _sysLRParam.CarrVisionChkPosList[0].X; pt.Y = _sysLRParam.CarrVisionChkPosList[0].Y; pt.Z = _sysLRParam.CarrVisionChkPosList[0].Z; pt.R = _sysLRParam.CarrVisionChkPosList[0].R;
            }
            else
            {
                pt.X = _sysLRParam.CarrVisionChkPosList[index].X; pt.Y = _sysLRParam.CarrVisionChkPosList[index].Y; pt.Z = _sysLRParam.CarrVisionChkPosList[index].Z; pt.R = _sysLRParam.CarrVisionChkPosList[index].R;
            }
            int[] axis = { AxisX, AxisY };
            float[] posList = { (float)pt.X, (float)pt.Y };

            ret = motion.InterpolationMove(axis.Length, axis, posList, true, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            //R 轴同步也旋转，如果R轴需要旋转的话
            ret = motion.Move(AxisR, (float)pt.R, true, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            ret = motion.WaitAxis(axis, posList, 0.1f, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = motion.WaitAxis(AxisR, (float)pt.R, 0.1f, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            // Z轴去焦距位置 
            if (bIsFirst)
            {
                ret = MoveToCarrCameraFocalDistance(true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            ret = motion.WaitAxis(AxisZ, (float)_sysLRParam.MobileCameraFocalDistance, 0.1f, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }


            RecvEvent?.Invoke(index.ToString()+","+ platIndex.ToString(), (int)PalletizeEventType.Palletize_VisionChk);

            Thread.Sleep(100);
            return true;
        }
        public virtual bool RevolveMR(float dirPos, ref int err)
        {
            //第一步 上升Z轴
            _state = TaskState.WORK;
            bool ret;
            // 移栽R轴，调试过程中旋转Z轴会抬升，建议修改为小角度(0.05)旋转不抬升
            if (Math.Abs(dirPos) > 0.5)
            {
                //先把Z轴上升
                ret = motion.Move(_systemParam.iAxisMZ, 0, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(_systemParam.iAxisMZ, 0, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            float posMY = 0;
            float posMX = 0;
            bool isResetX = false, isResetY = false;
            if (Math.Abs(dirPos) > 0.5)
            {
                ret = motion.GetPosition(_systemParam.iAxisMY, ref posMY, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.GetPosition(_systemParam.iAxisMX, ref posMX, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                // 获取X轴位置
                if (!motion.GetPosition(_systemParam.iAxisMX, ref posMX, ref err))
                {
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                // 当前X轴位置小于负限位,运动到负限位 + 5
                if (posMX < _systemParam.WorkPos_MX)
                {
                    if (!motion.Move(_systemParam.iAxisMX, _systemParam.WorkPos_MX + 5, true, ref err))
                    {
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                    if (!motion.WaitAxis(_systemParam.iAxisMX, _systemParam.WorkPos_MX + 5,0.1f, ref err))
                    {
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                    isResetX = true;
                }
                // 当前X轴位置小于旋转正限位,运动到旋转正限位 - 5
                if (posMX > _systemParam.SafeRevolve_MX)
                {
                    if (!motion.Move(_systemParam.iAxisMX, _systemParam.SafeRevolve_MX - 5, true, ref err))
                    {
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                    if (!motion.WaitAxis(_systemParam.iAxisMX, _systemParam.SafeRevolve_MX - 5,0.1f, ref err))
                    {
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                    isResetX = true;
                }
                // 获取Y轴位置，获取Z轴位置
                if (!motion.GetPosition(_systemParam.iAxisMY, ref posMY, ref err))
                {
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                // 当前Y轴位置小于负限位,运动到负限位 + 5
                if (posMY < _systemParam.WorkPos_MY)
                {
                    if (!motion.Move(_systemParam.iAxisMY, _systemParam.WorkPos_MY + 5, true, ref err))
                    {
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                    if (!motion.WaitAxis(_systemParam.iAxisMY, _systemParam.WorkPos_MY + 5,0.1f, ref err))
                    {
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                    isResetY = true;
                }
                // 当前Y轴位置小于旋转正限位,运动到旋转正限位 - 5
                if (posMY > _systemParam.SafeRevolve_MY)
                {
                    if (!motion.Move(_systemParam.iAxisMY, _systemParam.SafeRevolve_MY - 5, true, ref err))
                    {
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                    if (!motion.WaitAxis(_systemParam.iAxisMY, _systemParam.SafeRevolve_MY - 5,0.1f, ref err))
                    {
                        MyLog.ErrLog(" ERR:" + err);
                        return false;
                    }
                    isResetY = true;
                }
            }

            //判定当前 MX MY 在不在安全位置
            // 应 修改文档 要求不对R轴安全位置进行限制
            //if (posMY < _systemParam.SafeRevolve_MY && posMY >= _systemParam.WorkPos_MY &&
            //    posMX < _systemParam.SafeRevolve_MX && posMX >= _systemParam.WorkPos_MX)
            //{
            //在  直接旋转
            ret = motion.Move(_systemParam.iAxisMR, dirPos, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(_systemParam.iAxisMR, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //}

            // 将X、Y运动回原来的位置
            if (isResetX)
            {
                if (!motion.Move(_systemParam.iAxisMX, posMX, true, ref err))
                {
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            if (isResetY)
            {
                if (!motion.Move(_systemParam.iAxisMY, posMY, true, ref err))
                {
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            if (isResetX)
            {
                if (!motion.WaitAxis(_systemParam.iAxisMX, ref err))
                {
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            if (isResetY)
            {
                if (!motion.WaitAxis(_systemParam.iAxisMY, ref err))
                {
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }

            _state = TaskState.STANDBY;
            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;

            //不在 就提示

        }

        /// <summary>
        /// 移动到左置料平台
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool MoveToLeftPlatformIn(int index, ref int err, bool bIsAutoRun = true)
        {
            Console.WriteLine("MoveToLeftPlatformIn");
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            _state = TaskState.WORK;

            CoordSystem coord = _sysLRParam.LeftPlaInPos[index];

            //先把Z轴上升
            bool ret = motion.Move(coord.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

 

            //关闭盖板
            //ret = CoverClose(0, ref err);
            //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //如果存在MY轴和MR轴 先在安全工作范围内旋转R轴 
            if (coord.MX.enable && coord.MR.enable && coord.MY.enable)
            {
                bool rotateR = false;
                ret = SafetyMoveLogic(coord, _systemParam.WorkPos_MX, _systemParam.WorkPos_MY,
                            _systemParam.SafeRevolve_MX, _systemParam.SafeRevolve_MY,ref rotateR, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (rotateR)
                {
                    //判定到达位置
                    float targetPos_MX = _systemParam.WorkPos_MX > coord.MX.pos ? _systemParam.WorkPos_MX : coord.MX.pos;
                    float targetPos_MY = _systemParam.SafeRevolve_MY < coord.MY.pos ? _systemParam.SafeRevolve_MY : coord.MY.pos;
                   
                    int[] axisList = { coord.MX.num, coord.MY.num/*, coord.MR.num*/ };
                    float[] posList = { targetPos_MX, targetPos_MY/*, coord.MR.pos*/ };
                    if (coord.Y.enable)
                    {
                        if (_systemParam.CoverPlate)
                        {
                            if (coord.Y.pos > _systemParam.LeftCoverSafePos)
                            {
                                err = (int)SystemErr.Err_Palletize_SafeY_Failed;
                                MyLog.ErrLog(" ERR:" + err);
                                return false;
                            }
                        }
                        axisList = new int[] { coord.MX.num, coord.MY.num, /*coord.MR.num,*/ coord.Y.num };
                        posList = new float[] { targetPos_MX, targetPos_MY, /*coord.MR.pos,*/ coord.Y.pos };
                    }
                    //旋转R轴
                 
                    //if (!bIsAutoRun)
                    //{
                    //    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    //    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    //}

                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    //if (bIsAutoRun)
                    //{
                       ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    //    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    //}

                }
                else
                {
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }

            if (coord.MY.enable)
            {
                int[] axisList = { coord.MX.num, coord.MY.num };
                float[] posList = { coord.MX.pos, coord.MY.pos };
                if (coord.Y.enable)
                {
                    if (_systemParam.CoverPlate)
                    {
                        if (coord.Y.pos > _systemParam.LeftCoverSafePos)
                        {
                            err = (int)SystemErr.Err_Palletize_SafeY_Failed;
                            MyLog.ErrLog(" ERR:" + err);
                            return false;
                        }
                    }
                    axisList = new int[] { coord.MX.num, coord.MY.num, coord.Y.num };
                    posList = new float[] { coord.MX.pos, coord.MY.pos, coord.Y.pos };
                }
                else
                {
                    axisList = new int[] { coord.MX.num, coord.MY.num };
                    posList = new float[] { coord.MX.pos, coord.MY.pos };
                }

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else
            {
                //先默认是没有移栽Y轴 默认必须动 Y轴平台
                if (coord.Y.enable)
                {
                    if (_systemParam.CoverPlate)
                    {
                        if (coord.Y.pos > _systemParam.LeftCoverSafePos)
                        {
                            err = (int)SystemErr.Err_Palletize_SafeY_Failed;
                            MyLog.ErrLog(" ERR:" + err);
                            return false;
                        }
                    }
                    int[] axisList = { coord.MX.num, coord.Y.num };
                    float[] posList = { coord.MX.pos, coord.Y.pos };

                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    ret = motion.Move(coord.MX.num, coord.MX.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MX.num, coord.MX.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }

            }
            //打开盖板
            ret = _leftPlat.CoverUp(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret =_leftPlat.CoverOpen(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            _state = TaskState.STANDBY;
            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }

        /// <summary>
        /// 移动到右置料平台
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool MoveToRightPlatformIn(int index, ref int err)
        {
            Console.WriteLine("MoveToRightPlatformIn");
            err = 0;
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            _state = TaskState.WORK;
            CoordSystem coord = _sysLRParam.RightPlaInPos[index];
            //先把Z轴上升
            bool ret = motion.Move(coord.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //如果存在MY轴和MR轴 先在安全工作范围内旋转R轴 
            if (coord.MX.enable && coord.MR.enable && coord.MY.enable)
            {
                bool rotateR = false;
                ret = SafetyMoveLogic(coord, _systemParam.WorkPos_MX, _systemParam.WorkPos_MY,
                            _systemParam.SafeRevolve_MX, _systemParam.SafeRevolve_MY,ref rotateR, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                if (rotateR)
                {
                    //判定到达位置
                    float targetPos_MX = _systemParam.SafeRevolve_MX < coord.MX.pos ? _systemParam.SafeRevolve_MX : coord.MX.pos;
                    float targetPos_MY = _systemParam.SafeRevolve_MY < coord.MY.pos ? _systemParam.SafeRevolve_MY : coord.MY.pos;

                    int[] axisList = { coord.MX.num, coord.MY.num/*, coord.MR.num*/ };
                    float[] posList = { targetPos_MX, targetPos_MY/*, coord.MR.pos*/ };
                    if (coord.Y.enable)
                    {
                        if (_systemParam.CoverPlate)
                        {
                            if (coord.Y.pos > _systemParam.RightCoverSafePos)
                            {
                                err = (int)SystemErr.Err_Palletize_SafeY_Failed;
                                MyLog.ErrLog(" ERR:" + err);
                                return false;
                            }
                        }
                        axisList = new int[] { coord.MX.num, coord.MY.num, /*coord.MR.num,*/ coord.Y.num };
                        posList = new float[] { targetPos_MX, targetPos_MY, /*coord.MR.pos,*/ coord.Y.pos };
                    }
                    //旋转R轴
               
                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }

            if (coord.MY.enable)
            {
                int[] axisList = { coord.MX.num, coord.MY.num };
                float[] posList = { coord.MX.pos, coord.MY.pos };
                if (coord.Y.enable)
                {
                    if (_systemParam.CoverPlate)
                    {
                        if (coord.Y.pos > _systemParam.LeftCoverSafePos)
                        {
                            err = (int)SystemErr.Err_Palletize_SafeY_Failed;
                            MyLog.ErrLog(" ERR:" + err);
                            return false;
                        }
                    }
                    axisList = new int[] { coord.MX.num, coord.MY.num, coord.Y.num };
                    posList = new float[] { coord.MX.pos, coord.MY.pos, coord.Y.pos };
                }
                else
                {
                    axisList = new int[] { coord.MX.num, coord.MY.num };
                    posList = new float[] { coord.MX.pos, coord.MY.pos };
                }

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else
            {
                //先默认是没有移栽Y轴 默认必须动 Y轴平台
                if (coord.Y.enable)
                {
                    if (_systemParam.CoverPlate)
                    {
                        if (coord.Y.pos > _systemParam.RightCoverSafePos)
                        {
                            err = (int)SystemErr.Err_Palletize_SafeY_Failed;
                            MyLog.ErrLog(" ERR:" + err);
                            return false;
                        }
                    }
                    int[] axisList = { coord.MX.num, coord.Y.num };
                    float[] posList = { coord.MX.pos, coord.Y.pos };

                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    ret = motion.Move(coord.MX.num, coord.MX.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MX.num, coord.MX.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }

            }
            //打开盖板
            ret = _rightPlat.CoverUp(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret =_rightPlat.CoverOpen( ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            _state = TaskState.STANDBY;
            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }

        /// <summary>
        /// 移动左平台取料
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool MoveToLeftPlatformOut(int index, ref int err,bool notY=false)
        {
            Console.WriteLine("MoveToLeftPlatformOut");
            err = 0;
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            _state = TaskState.WORK;
            CoordSystem coord = _sysLRParam.LeftPlaOutPos[index];
            //先把Z轴上升
            bool ret = motion.Move(coord.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //如果存在MY轴和MR轴 先在安全工作范围内旋转R轴 
            if (coord.MX.enable && coord.MR.enable && coord.MY.enable)
            {
                bool rotateR = false;
                ret = SafetyMoveLogic(coord, _systemParam.WorkPos_MX, _systemParam.WorkPos_MY,
                            _systemParam.SafeRevolve_MX, _systemParam.SafeRevolve_MY,ref rotateR, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                if (rotateR)
                {
                    //判定到达位置
                    float targetPos_MX = _systemParam.WorkPos_MX > coord.MX.pos ? _systemParam.WorkPos_MX : coord.MX.pos;
                    float targetPos_MY = _systemParam.SafeRevolve_MY < coord.MY.pos ? _systemParam.SafeRevolve_MY : coord.MY.pos;

                   
                    int[] axisList = { coord.MX.num, coord.MY.num/*, coord.MR.num*/ };
                    float[] posList = { targetPos_MX, targetPos_MY/*, coord.MR.pos*/ };
                    if (coord.Y.enable && !notY)
                    {
                        if (_systemParam.CoverPlate)
                        {
                            if (coord.Y.pos > _systemParam.LeftCoverSafePos)
                            {
                                err = (int)SystemErr.Err_Palletize_SafeY_Failed;
                                MyLog.ErrLog(" ERR:" + err);
                                return false;
                            }
                        }
                        axisList = new int[] { coord.MX.num, coord.MY.num, /*coord.MR.num,*/ coord.Y.num };
                        posList = new float[] { targetPos_MX, targetPos_MY, /*coord.MR.pos,*/ coord.Y.pos };
                    }
                
                 
                        ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    //if (notY)
                    //{
                    //    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    //    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    //}

                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    //if (!notY)
                    //{
                        ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    //}


                }
                else
                {
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }

            //判定 Y轴是否在安全位置   

            if (coord.MY.enable)
            {
                int[] axisList = { coord.MX.num, coord.MY.num };
                float[] posList = { coord.MX.pos, coord.MY.pos };
                if (coord.Y.enable && !notY)
                {
                    if (_systemParam.CoverPlate)
                    {
                        if (coord.Y.pos > _systemParam.LeftCoverSafePos)
                        {
                            err = (int)SystemErr.Err_Palletize_SafeY_Failed;
                            MyLog.ErrLog(" ERR:" + err);
                            return false;
                        }
                    }
                    axisList = new int[] { coord.MX.num, coord.MY.num, coord.Y.num };
                    posList = new float[] { coord.MX.pos, coord.MY.pos, coord.Y.pos };
                }
                else
                {
                    axisList = new int[] { coord.MX.num, coord.MY.num };
                    posList = new float[] { coord.MX.pos, coord.MY.pos };
                }

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else
            {
                //先默认是没有移栽Y轴 默认必须动 Y轴平台
                if (coord.Y.enable && !notY)
                {
                    if (_systemParam.CoverPlate)
                    {
                        if (coord.Y.pos > _systemParam.LeftCoverSafePos)
                        {
                            err = (int)SystemErr.Err_Palletize_SafeY_Failed;
                            MyLog.ErrLog(" ERR:" + err);
                            return false;
                        }
                    }
                    int[] axisList = { coord.MX.num, coord.Y.num };
                    float[] posList = { coord.MX.pos, coord.Y.pos };

                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    ret = motion.Move(coord.MX.num, coord.MX.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MX.num, coord.MX.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }

            }
            if (!_start)
            {
                //打开盖板
                ret = _leftPlat.CoverUp(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = _leftPlat.CoverOpen(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            _state = TaskState.STANDBY;
            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }

        /// <summary>
        /// 移动右平台取料
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool MoveToRightPlatformOut(int index, ref int err, bool notY = false)
        {
            Console.WriteLine("MoveToRightPlatformOut");
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            _state = TaskState.WORK;
            CoordSystem coord = _sysLRParam.RightPlaOutPos[index];
            //先把Z轴上升
            bool ret = motion.Move(coord.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //如果存在MY轴和MR轴 先在安全工作范围内旋转R轴 
            if (coord.MX.enable && coord.MR.enable && coord.MY.enable)
            {
                bool rotateR = false;
                ret = SafetyMoveLogic(coord, _systemParam.WorkPos_MX, _systemParam.WorkPos_MY,
                            _systemParam.SafeRevolve_MX, _systemParam.SafeRevolve_MY,ref rotateR, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                if (rotateR)
                {
                    //判定到达位置
                    float targetPos_MX = _systemParam.SafeRevolve_MX < coord.MX.pos ? _systemParam.SafeRevolve_MX : coord.MX.pos;
                    float targetPos_MY = _systemParam.SafeRevolve_MY < coord.MY.pos ? _systemParam.SafeRevolve_MY : coord.MY.pos;

                    //旋转R轴
                    int[] axisList = { coord.MX.num, coord.MY.num/*, coord.MR.num*/ };
                    float[] posList = { targetPos_MX, targetPos_MY/*, coord.MR.pos*/ };

                    if (coord.Y.enable && !notY)
                    {
                        if (_systemParam.CoverPlate)
                        {
                            if (coord.Y.pos > _systemParam.RightCoverSafePos)
                            {
                                err = (int)SystemErr.Err_Palletize_SafeY_Failed;
                                MyLog.ErrLog(" ERR:" + err);
                                return false;
                            }
                        }
                        axisList = new int[] { coord.MX.num, coord.MY.num, /*coord.MR.num,*/ coord.Y.num };
                        posList = new float[] { targetPos_MX, targetPos_MY, /*coord.MR.pos,*/ coord.Y.pos };
                    }
                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    //旋转R轴
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                     if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }

            if (coord.MY.enable)
            {
                int[] axisList = { coord.MX.num, coord.MY.num };
                float[] posList = { coord.MX.pos, coord.MY.pos };
                if (coord.Y.enable && !notY)
                {
                    if (_systemParam.CoverPlate)
                    {
                        if (coord.Y.pos > _systemParam.RightCoverSafePos)
                        {
                            err = (int)SystemErr.Err_Palletize_SafeY_Failed;
                            MyLog.ErrLog(" ERR:" + err);
                            return false;
                        }
                    }
                    axisList = new int[] { coord.MX.num, coord.MY.num, coord.Y.num };
                    posList = new float[] { coord.MX.pos, coord.MY.pos, coord.Y.pos };
                }
                else
                {
                    axisList = new int[] { coord.MX.num, coord.MY.num };
                    posList = new float[] { coord.MX.pos, coord.MY.pos };
                }
              
                //if(!notY)
                //{
                //    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                //    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                //}
                  ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                //if (notY)
                //{
                //    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                //    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                //}
            }
            else
            {
                //先默认是没有移栽Y轴 默认必须动 Y轴平台
                if (coord.Y.enable && !notY)
                {
                    if (_systemParam.CoverPlate)
                    {
                        if (coord.Y.pos > _systemParam.RightCoverSafePos)
                        {
                            err = (int)SystemErr.Err_Palletize_SafeY_Failed;
                            MyLog.ErrLog(" ERR:" + err);
                            return false;
                        }
                    }
                    int[] axisList = { coord.MX.num, coord.Y.num };
                    float[] posList = { coord.MX.pos, coord.Y.pos };

                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    ret = motion.Move(coord.MX.num, coord.MX.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MX.num, coord.MX.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }

            }
            if (!_start)
            {
                //打开盖板
                ret = _rightPlat.CoverUp(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = _rightPlat.CoverOpen(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            _state = TaskState.STANDBY;
            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }

        /// <summary>
        /// 移动到左丢废料处
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool MoveToLeftDrop(ref int err)
        {
            Console.WriteLine("MoveToLeftDrop");
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            _state = TaskState.WORK;

            CoordSystem coord = _sysLRParam.LeftDropPos;
            //先把Z轴上升
            bool ret = motion.Move(coord.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //关上盖板 
            if (_rightPlat == null)
            {
                ret = _leftPlat.CoverClose(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else
            {
                ret = _leftPlat.CoverCloseTask(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = _rightPlat.CoverCloseTask(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                ret = _leftPlat.WaitCoverCloseTask(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = _rightPlat.WaitCoverCloseTask(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            }



            //如果存在MY轴和MR轴 先在安全工作范围内旋转R轴 
            if (coord.MX.enable && coord.MR.enable && coord.MY.enable)
            {
                bool rotateR = false;
                ret = SafetyMoveLogic(coord, _systemParam.WorkPos_MX, _systemParam.WorkPos_MY,
                            _systemParam.SafeRevolve_MX, _systemParam.SafeRevolve_MY,ref rotateR, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                if (rotateR)
                {
                    //判定到达位置
                    float targetPos_MX = _systemParam.WorkPos_MX > coord.MX.pos ? _systemParam.WorkPos_MX : coord.MX.pos;
                    float targetPos_MY = _systemParam.WorkPos_MY > coord.MY.pos ? _systemParam.WorkPos_MY : coord.MY.pos;

                    //旋转R轴
                    int[] axisList = { coord.MX.num, coord.MY.num/*, coord.MR.num*/ };
                    float[] posList = { targetPos_MX, targetPos_MY/*, coord.MR.pos*/ };

                    //旋转R轴
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }

            if (_systemParam.WasteDischargeMethod == Model.Enum.TrayTran.WasteDischargeMethodEnum.FIXED_POS_NOT_PLAT)
            {
                if (coord.MY.enable)
                {
                    int[] axisList = { coord.MX.num, coord.MY.num};
                    float[] posList = { coord.MX.pos, coord.MY.pos };
                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    ret = motion.Move(coord.MX.num, coord.MX.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MX.num, coord.MX.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }
            else
            {
                if (coord.MY.enable)
                {
                    int[] axisList = { coord.MX.num, coord.MY.num, coord.Y.num };
                    float[] posList = { coord.MX.pos, coord.MY.pos, coord.Y.pos };
                    if (_rightPlat != null)
                    {
                        axisList = new int[] { coord.MX.num, coord.MY.num, _systemParam.iAxisY1, _systemParam.iAxisY2 };
                        posList = new float[] { coord.MX.pos, coord.MY.pos, _systemParam.OnLineSafePosY1, _systemParam.OnLineSafePosY2 };
                    }
                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err + " coord.Y.num,coord.Y2.num " + coord.Y.num.ToString()+"-" +coord.Y2.num); goto ERR; }
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {

                    int[] axisList = { coord.MX.num, coord.Y.num };
                    float[] posList = { coord.MX.pos, coord.Y.pos };
                    if (_rightPlat != null)
                    {
                        axisList = new int[] { coord.MX.num, coord.Y.num, coord.Y2.num };
                        posList = new float[] { coord.MX.pos, _systemParam.OnLineSafePosY1, _systemParam.OnLineSafePosY2 };
                    }
                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                }
            }
            _state = TaskState.STANDBY;
            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }

        /// <summary>
        /// 移动到右丢废料处
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool MoveToRightDrop(ref int err)
        {
            Console.WriteLine("MoveToRightDrop");
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }

            _state = TaskState.WORK;

            CoordSystem coord = _sysLRParam.RightDropPos;
            //先把Z轴上升
            bool ret = motion.Move(coord.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //关上盖板 
            if (_rightPlat == null)
            {
                ret = _leftPlat.CoverClose(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else
            {
                ret = _leftPlat.CoverCloseTask(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = _rightPlat.CoverCloseTask(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                ret = _leftPlat.WaitCoverCloseTask(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = _rightPlat.WaitCoverCloseTask(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            }

            //如果存在MY轴和MR轴 先在安全工作范围内旋转R轴 
            if (coord.MX.enable && coord.MR.enable && coord.MY.enable)
            {
                bool rotateR = false;
                ret = SafetyMoveLogic(coord, _systemParam.WorkPos_MX, _systemParam.WorkPos_MY,
                            _systemParam.SafeRevolve_MX, _systemParam.SafeRevolve_MY,ref rotateR, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (rotateR)
                {
                    //判定到达位置
                    float targetPos_MX = _systemParam.WorkPos_MX > coord.MX.pos ? _systemParam.WorkPos_MX : coord.MX.pos;
                    float targetPos_MY = _systemParam.WorkPos_MY > coord.MY.pos ? _systemParam.WorkPos_MY : coord.MY.pos;

                    //旋转R轴
                    int[] axisList = { coord.MX.num, coord.MY.num/*, coord.MR.num */};
                    float[] posList = { targetPos_MX, targetPos_MY/*, coord.MR.pos*/ };

                    //旋转R轴
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }
            if (_systemParam.WasteDischargeMethod == Model.Enum.TrayTran.WasteDischargeMethodEnum.FIXED_POS_NOT_PLAT)
            {
                if (coord.MY.enable)
                {
                    int[] axisList = { coord.MX.num, coord.MY.num};
                    float[] posList = { coord.MX.pos, coord.MY.pos };
                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {

                    ret = motion.Move(coord.MX.num, coord.MX.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MX.num, coord.MX.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                }
            }
            else
            {
                if (coord.MY.enable)
                {
                    int[] axisList = { coord.MX.num, coord.MY.num, coord.Y.num };
                    float[] posList = { coord.MX.pos, coord.MY.pos, coord.Y.pos };
                    if (_rightPlat != null)
                    {
                        axisList = new int[] { coord.MX.num, coord.MY.num, coord.Y.num, coord.Y2.num };
                        posList = new float[] { coord.MX.pos, coord.MY.pos, _systemParam.OnLineSafePosY1, _systemParam.OnLineSafePosY2 };
                    }
                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {

                    int[] axisList = { coord.MX.num, coord.Y.num };
                    float[] posList = { coord.MX.pos, coord.Y.pos };
                    if (_rightPlat != null)
                    {
                        axisList = new int[] { coord.MX.num, coord.Y.num, coord.Y2.num };
                        posList = new float[] { coord.MX.pos, _systemParam.OnLineSafePosY1, _systemParam.OnLineSafePosY2 };
                    }
                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                }
            }



            _state = TaskState.STANDBY;
            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }
        //移动到放料待机位
        public virtual bool MoveToStadby(ref int err)
        {
            Console.WriteLine("MoveToStadby");
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }

            _state = TaskState.WORK;
            //先把Z轴上升
            bool ret = motion.Move(_sysLRParam.StandbyPos.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(_sysLRParam.StandbyPos.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //先旋转r轴 出来旋转会撞到安全门
            if (_sysLRParam.StandbyPos.MR.enable)
            {
                //判定是否大于安全位  待添加当前逻辑
                ret = motion.Move(_sysLRParam.StandbyPos.MR.num, _sysLRParam.StandbyPos.MR.pos, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(_sysLRParam.StandbyPos.MR.num, _sysLRParam.StandbyPos.MR.pos, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            if (_sysLRParam.StandbyPos.MY.enable)
            {
                int[] axisList = { _sysLRParam.StandbyPos.MX.num, _sysLRParam.StandbyPos.MY.num };
                float[] posList = { _sysLRParam.StandbyPos.MX.pos, _sysLRParam.StandbyPos.MY.pos };

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else
            {
                ret = motion.Move(_sysLRParam.StandbyPos.MX.num, _sysLRParam.StandbyPos.MX.pos, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(_sysLRParam.StandbyPos.MX.num, _sysLRParam.StandbyPos.MX.pos, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            _state = TaskState.STANDBY;
            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }

        /// <summary>
        /// 关闭移载所有真空
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool CloseVacuum(ref int err)
        {
            bool ret = true;
            //关闭真空破
            ret = SwitchOutPutIO(_systemIO.Output.TakeBoardClose,false,ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = SwitchOutPutIO(_systemIO.Output.TakePcbClose1, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = SwitchOutPutIO(_systemIO.Output.TakePcbClose2, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = SwitchOutPutIO(_systemIO.Output.TakePcbClose3, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = SwitchOutPutIO(_systemIO.Output.TakePcbClose4, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = SwitchOutPutIO(_systemIO.Output.TakePcbClose5, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = SwitchOutPutIO(_systemIO.Output.TakePcbClose6, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = SwitchOutPutIO(_systemIO.Output.TakePcbClose7, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            ret = SwitchOutPutIO(_systemIO.Output.PushPcbClose1, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = SwitchOutPutIO(_systemIO.Output.PushPcbClose2, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }                   
            ret = SwitchOutPutIO(_systemIO.Output.PushPcbClose3, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }                   
            ret = SwitchOutPutIO(_systemIO.Output.PushPcbClose4, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //关闭真空吸
            ret = SwitchOutPutIO(_systemIO.Output.TakeBoardOpen, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = SwitchOutPutIO(_systemIO.Output.TakePcbOpen1, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = SwitchOutPutIO(_systemIO.Output.TakePcbOpen2, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }                   
            ret = SwitchOutPutIO(_systemIO.Output.TakePcbOpen3, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }                   
            ret = SwitchOutPutIO(_systemIO.Output.TakePcbOpen4, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = SwitchOutPutIO(_systemIO.Output.TakePcbOpen5, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = SwitchOutPutIO(_systemIO.Output.TakePcbOpen6, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = SwitchOutPutIO(_systemIO.Output.TakePcbOpen7, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            ret = SwitchOutPutIO(_systemIO.Output.PushPcbOpen1, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }                          
            ret = SwitchOutPutIO(_systemIO.Output.PushPcbOpen2, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }                          
            ret = SwitchOutPutIO(_systemIO.Output.PushPcbOpen3, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }                          
            ret = SwitchOutPutIO(_systemIO.Output.PushPcbOpen4, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            ERR:

            return ret;
        }

        /// <summary>
        /// 入料真空
        /// </summary>
        /// <param name="isOpen"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool FeedVacuumAdsorption(bool isOpen, ref int err)
        {
            //当前功能可能需要根据设备进行重载
            err = 0;
            bool ret = true;

            if (isOpen)
            {
                //关闭真空破
                ret = SwitchOutPutIO(_systemIO.Output.TakePcbClose1, false, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = SwitchOutPutIO(_systemIO.Output.TakePcbClose2, false, ref err);
                //打开真空吸
                ret = SwitchOutPutIO(_systemIO.Output.TakePcbOpen1, true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = SwitchOutPutIO(_systemIO.Output.TakePcbOpen2, true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            else
            {
                //关闭真空吸
                ret = SwitchOutPutIO(_systemIO.Output.TakePcbOpen1, false, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = SwitchOutPutIO(_systemIO.Output.TakePcbOpen2, false, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                //关闭真空破
                ret = SwitchOutPutIO(_systemIO.Output.TakePcbClose1, true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = SwitchOutPutIO(_systemIO.Output.TakePcbClose2, true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                Thread.Sleep(_systemParam.PcbInVacuumCloseTime * 100);

                ret = SwitchOutPutIO(_systemIO.Output.TakePcbClose1, false, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = SwitchOutPutIO(_systemIO.Output.TakePcbClose2, false, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            }

            return true;
        }

        /// <summary>
        /// 真空吸附
        /// </summary>
        /// <param name="isOpen">打开或关闭</param>
        /// <param name="VacuumNum">组数</param>
        /// <param name="ScrapsVacuum">是否包含废料真空，包含则算进组数</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool OutputVacuumAdsorption(bool isOpen,int VacuumNum, bool ScrapsVacuum, bool IsFeed, ref int err)
        {
            err = 0;
            bool ret = true;
            // 真空吸列表
            List<int> vacuumOpenList = new List<int>();
            // 真空破列表
            List<int> vacuumCloseList = new List<int>();

            // 添加使用真空信号点
            if (ScrapsVacuum) 
            {
                vacuumOpenList.Add(_systemIO.Output.TakeBoardOpen.index);
                vacuumCloseList.Add(_systemIO.Output.TakeBoardClose.index);
            }
            switch (VacuumNum)
            {
                case 1:
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen1.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose1.index);
                    break;
                case 2:
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen1.index);
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen2.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose1.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose2.index);
                    break;
                case 3:
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen1.index);
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen2.index);
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen3.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose1.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose2.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose3.index);
                    break;
                case 4:
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen1.index);
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen2.index);
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen3.index);
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen4.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose1.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose2.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose3.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose4.index);
                    break;
                case 5:
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen1.index);
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen2.index);
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen3.index);
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen4.index);
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen5.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose1.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose2.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose3.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose4.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose5.index);
                    break;
                case 6:
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen1.index);
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen2.index);
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen3.index);
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen4.index);
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen5.index);
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen6.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose1.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose2.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose3.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose4.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose5.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose6.index);
                    break;
                case 7:
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen1.index);
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen2.index);
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen3.index);
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen4.index);
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen5.index);
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen6.index);
                    vacuumOpenList.Add(_systemIO.Output.TakePcbOpen7.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose1.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose2.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose3.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose4.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose5.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose6.index);
                    vacuumCloseList.Add(_systemIO.Output.TakePcbClose7.index);
                    break;
            }

            if (isOpen)
            {
                // 1.关真空破
                foreach (int ionum in vacuumCloseList)
                {
                    ret = motion.SetOutput(ionum, 0, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                // 2.打开真空吸
                foreach (int ionum in vacuumOpenList)
                {
                    ret = motion.SetOutput(ionum, 1, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            else 
            {
                // 1.关真空吸
                foreach (int ionum in vacuumOpenList)
                {
                    ret = motion.SetOutput(ionum, 0, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                // 2.打开真空破
                foreach (int ionum in vacuumCloseList)
                {
                    ret = motion.SetOutput(ionum, 1, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                // 3.延时
                Thread.Sleep(IsFeed ? _systemParam.PcbInVacuumCloseTime * 100 : _systemParam.PcbOutVacuumCloseTime * 100);

                // 4.关闭真空破
                foreach (int ionum in vacuumCloseList)
                {
                    ret = motion.SetOutput(ionum, 0, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }

            }

            return true;
        }

        /// <summary>
        /// 基板吸附
        /// </summary>
        /// <param name="isOpen"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool OutputMaterialVacuumAdsorption(bool isOpen, ref int err)
        {
            //当前功能可能需要根据设备进行重载
            err = 0;
            bool ret = true;

            if (isOpen)
            {
                //关闭真空破
                ret = SwitchOutPutIO(_systemIO.Output.TakePcbClose3, false, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = SwitchOutPutIO(_systemIO.Output.TakePcbClose4, false, ref err);
                //打开真空吸
                ret = SwitchOutPutIO(_systemIO.Output.TakePcbOpen3, true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = SwitchOutPutIO(_systemIO.Output.TakePcbOpen4, true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            else
            {
                //关闭真空吸
                ret = SwitchOutPutIO(_systemIO.Output.TakePcbOpen3, false, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = SwitchOutPutIO(_systemIO.Output.TakePcbOpen4, false, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                //关闭真空破
                ret = SwitchOutPutIO(_systemIO.Output.TakePcbClose3, true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = SwitchOutPutIO(_systemIO.Output.TakePcbClose4, true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                Thread.Sleep(_systemParam.PcbOutVacuumCloseTime * 100);

                ret = SwitchOutPutIO(_systemIO.Output.TakePcbClose3, false, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = SwitchOutPutIO(_systemIO.Output.TakePcbClose4, false, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            }

            return true;
        }

        /// <summary>
        /// 废料吸附
        /// </summary>
        /// <param name="isOpen"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool WasteMaterialVacuumAdsorption(bool isOpen, ref int err)
        {
            //当前功能可能需要根据设备进行重载
            err = 0;
            bool ret = true;

            //先关闭废料真空破
            ret = motion.SetOutput(_systemIO.Output.TakeBoardClose.index, 0, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            if (isOpen)
            {
                //打开真空吸
                ret = motion.SetOutput(_systemIO.Output.TakeBoardOpen.index, 1, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            else
            {
                //关闭真空吸
                ret = motion.SetOutput(_systemIO.Output.TakeBoardOpen.index, 0, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                //打开真空破
                ret = motion.SetOutput(_systemIO.Output.TakeBoardClose.index, 1, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                Thread.Sleep(_systemParam.PcbOutVacuumCloseTime * 100);

                ret = motion.SetOutput(_systemIO.Output.TakeBoardClose.index, 0, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            }

            return true;
        }

        /// <summary>
        /// 初始化移栽各点位基础数据
        /// </summary>
        protected void InitPalletizeLRParam()
        {
            //第一次创建档案情况下
            if (_sysLRParam.LeftPlaInPos == null || _sysLRParam.LeftPlaInPos.Count == 0)
            {
                CoordSystem coord = new CoordSystem();
                AxisPos axis = new AxisPos();
                axis.num = _systemParam.iAxisMX;
                axis.pos = _systemParam.PcbInPos_MX;
                axis.enable = _systemParam.iAxisMX == -1 ? false : true; ;
                coord.MX = axis;

                axis.num = _systemParam.iAxisMY;
                axis.pos = _systemParam.PcbInPos_MY;
                axis.enable = _systemParam.iAxisMY == -1 ? false : true;
                coord.MY = axis;

                axis.num = _systemParam.iAxisMZ;
                axis.pos = _systemParam.PcbInPos_MZ;
                axis.enable = _systemParam.iAxisMZ == -1 ? false : true;
                coord.MZ = axis;

                axis.num = _systemParam.iAxisMR;
                axis.pos = _systemParam.PcbInPos_MR;
                axis.enable = _systemParam.iAxisMR == -1 ? false : true;
                coord.MR = axis;

                //入料
                _sysLRParam.PosIn = coord;

                //左废板边   废板边这里对应不同设备可能存在数据安全隐患 需要上层处理
                coord.MX.pos = _systemParam.WastePos_MX;
                coord.MY.pos = _systemParam.WastePos_MY;
                coord.MZ.pos = 0;
                coord.MR.pos = _systemParam.WastePos_MR;

                axis.num = _systemParam.iAxisY1;
                axis.pos = _systemParam.OnLineSafePosY1;
                axis.enable = _systemParam.iAxisY1 == -1 ? false : true;
                coord.Y = axis;


                _sysLRParam.LeftDropPos = coord;

                // 左平台置料
                coord.MX.pos = _systemParam.PcbPutPos_MX;
                coord.MY.pos = _systemParam.PcbPutPos_MY;
                coord.MZ.pos = _systemParam.PcbPutPos_MZ;
                coord.MR.pos = _systemParam.PcbPutPos_MR;
                _sysLRParam.LeftPlaInPos = new List<CoordSystem>();
                _sysLRParam.LeftPlaInPos.Add(coord);

                // 左平台取料
                coord.MX.pos = _systemParam.PcbTakePos_MX;
                coord.MY.pos = _systemParam.PcbTakePos_MY;
                coord.MZ.pos = _systemParam.PcbTakePos_MZ;
                coord.MR.pos = _systemParam.PcbTakePos_MR;
                _sysLRParam.LeftPlaOutPos = new List<CoordSystem>();
                _sysLRParam.LeftPlaOutPos.Add(coord);

                //右废板边   废板边这里对应不同设备可能存在数据安全隐患
                coord.MX.pos = _systemParam.WastePos_MX;
                coord.MY.pos = _systemParam.WastePos_MY;
                coord.MZ.pos = 0;
                coord.MR.pos = _systemParam.WastePos_MR;

                if (_systemParam.iAxisY2 != -1)
                {
                    axis.num = _systemParam.iAxisY2;
                    axis.pos = _systemParam.OnLineSafePosY2;
                    axis.enable = _systemParam.iAxisY2 == -1 ? false : true;
                    coord.Y = axis;
                }
                _sysLRParam.RightDropPos = coord;

                // 右平台置料  这中也存在风险 
                coord.MX.pos = _systemParam.PcbPutPos2_MX;
                coord.MY.pos = _systemParam.PcbPutPos2_MY;
                coord.MZ.pos = _systemParam.PcbPutPos_MZ;
                coord.MR.pos = _systemParam.PcbPutPos2_MR;
                _sysLRParam.RightPlaInPos = new List<CoordSystem>();
                _sysLRParam.RightPlaInPos.Add(coord);

                // 右平台取料  这中也存在风险
                coord.MX.pos = _systemParam.PcbTakePos2_MX;
                coord.MY.pos = _systemParam.PcbTakePos2_MY;
                coord.MZ.pos = _systemParam.PcbTakePos_MZ;
                coord.MR.pos = _systemParam.PcbTakePos2_MR;
                _sysLRParam.RightPlaOutPos = new List<CoordSystem>();
                _sysLRParam.RightPlaOutPos.Add(coord);

                //第一出料位
                coord.MX.pos = _systemParam.PcbOutPos_MX;
                coord.MY.pos = _systemParam.PcbOutPos_MY;
                coord.MZ.pos = 0;
                coord.MR.pos = _systemParam.PcbOutPos_MR;
                _sysLRParam.LeftOutPos = new List<CoordSystem>();
                _sysLRParam.LeftOutPos.Add(coord);

                //第二出料位
                coord.MX.pos = _systemParam.PcbOutPos_MX + _systemParam.PcbOutCompensate_MX;
                coord.MY.pos = _systemParam.PcbOutPos_MY + _systemParam.PcbOutCompensate_MY;
                coord.MZ.pos = 0;
                coord.MR.pos = _systemParam.PcbOutPos_MR;
                _sysLRParam.RightOutPos = new List<CoordSystem>();
                _sysLRParam.RightOutPos.Add(coord);

                //NG料位-暂时没有开发当前功能
                _sysLRParam.NGPos = new List<CoordSystem>();
                _sysLRParam.NGPos.Add(coord);

                //if (globalStatic.rightParameter != null)
                //{
                //    globalStatic.rightParameter.PosIn = _sysLRParam.PosIn;
                //    //这个数据存在风险 不能适配所有的设备类型 需要在移栽界面进行二次数据处理
                //    globalStatic.rightParameter.LeftDropPos= _sysLRParam.LeftDropPos;
                //    globalStatic.rightParameter.RightDropPos = _sysLRParam.RightDropPos;

                //    globalStatic.rightParameter.LeftPlaInPos = _sysLRParam.LeftPlaInPos;
                //    globalStatic.rightParameter.RightPlaInPos = _sysLRParam.RightPlaInPos;

                //    globalStatic.rightParameter.LeftPlaOutPos = _sysLRParam.LeftPlaOutPos;
                //    globalStatic.rightParameter.RightPlaOutPos = _sysLRParam.RightPlaOutPos;

                //    globalStatic.rightParameter.LeftOutPos = _sysLRParam.LeftOutPos;
                //    globalStatic.rightParameter.RightOutPos = _sysLRParam.RightOutPos;

                //    globalStatic.rightParameter.NGPos = _sysLRParam.NGPos;
                //}
            }

            //入料
            _sysLRParam.PosIn.MX.num = _systemParam.iAxisMX;
            _sysLRParam.PosIn.MY.num = _systemParam.iAxisMY;
            _sysLRParam.PosIn.MZ.num = _systemParam.iAxisMZ;
            _sysLRParam.PosIn.MR.num = _systemParam.iAxisMR;
            //左废料
            _sysLRParam.LeftDropPos.MX.num = _systemParam.iAxisMX;
            _sysLRParam.LeftDropPos.MY.num = _systemParam.iAxisMY;
            _sysLRParam.LeftDropPos.MZ.num = _systemParam.iAxisMZ;
            _sysLRParam.LeftDropPos.MR.num = _systemParam.iAxisMR;
            _sysLRParam.LeftDropPos.Y.num = _systemParam.iAxisY1;
            _sysLRParam.LeftDropPos.Y2.num = _systemParam.iAxisY2;
            //右废料
            _sysLRParam.RightDropPos.MX.num = _systemParam.iAxisMX;
            _sysLRParam.RightDropPos.MY.num = _systemParam.iAxisMY;
            _sysLRParam.RightDropPos.MZ.num = _systemParam.iAxisMZ;
            _sysLRParam.RightDropPos.MR.num = _systemParam.iAxisMR;
            _sysLRParam.RightDropPos.Y.num = _systemParam.iAxisY1;
            _sysLRParam.RightDropPos.Y2.num = _systemParam.iAxisY2;
            ////左置料
            //for (int i = 0; i < _sysLRParam.LeftPlaInPos.Count; i++)
            //{
            //    _sysLRParam.LeftPlaInPos[i].MX.num = _systemParam.iAxisMX;
            //}
        }


        /// <summary>
        /// 使能移载轴
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        protected bool EnablePalletizeAxis(ref int err)
        {
            bool ret = true;
            _axisMX = _systemParam.iAxisMX;
            _axisMX2 = _systemParam.iAxisMX2;
            _axisMY = _systemParam.iAxisMY;
            _axisMZ = _systemParam.iAxisMZ;
            _axisMZ2 = _systemParam.iAxisMZ2;
            _axisIX = _systemParam.iAxisIX;
            _axisIY = _systemParam.iAxisIY;
            _axisOX = _systemParam.iAxisOX;
            _axisOY = _systemParam.iAxisOY;
            _axisWX = _systemParam.iAxisWX;
            _axisMR = _systemParam.iAxisMR;
            _axisCJ = _systemParam.iAxisCJ;
            _axisOP = _systemParam.iAxisOP;
            if (_systemParam.iAxisIX !=-1 && _systemParam.iAxisIX2 !=-1 )
            {
                motion.AddAxis(_systemParam.iAxisIX2, _systemParam.iAxisIX,ref err);
            }

            if (_systemIO.Output.EnableMX.enable)
            {
                ret = motion.SetOutput(_systemIO.Output.EnableMX.index, 1, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            if (_systemIO.Output.EnableMY.enable)
            {
                ret = motion.SetOutput(_systemIO.Output.EnableMY.index, 1, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            if (_systemIO.Output.EnableMZ.enable)
            {
                ret = motion.SetOutput(_systemIO.Output.EnableMZ.index, 1, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            if (_systemIO.Output.EnableMR.enable)
            {
                ret = motion.SetOutput(_systemIO.Output.EnableMR.index, 1, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            if (_systemIO.Output.EnableCJ.enable)
            {
                ret = motion.SetOutput(_systemIO.Output.EnableCJ.index, 1, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            if (_systemIO.Output.EnableOP.enable)
            {
                ret = motion.SetOutput(_systemIO.Output.EnableOP.index, 1, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            //待添加 MW轴

            return ret;
        }

        /// <summary>
        /// R轴旋转安全运行逻辑
        /// </summary>
        /// <param name="coord"></param>
        /// <param name="WorkPos_MX"></param>
        /// <param name="WorkPos_MY"></param>
        /// <param name="SafeRevolve_MX"></param>
        /// <param name="SafeRevolve_MY"></param>
        /// <param name="safeRotate"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool SafetyMoveLogic(CoordSystem coord, float WorkPos_MX, float WorkPos_MY, float SafeRevolve_MX, float SafeRevolve_MY,ref bool rotateR, ref int err)
        {
            err = 0;
            bool ret = true;
            rotateR = false;
            //先判断当前位置点 是否在安全范围内
            float posMY = 0;
            float posMX = 0;
            float posMR = 0;
            ret = motion.GetPosition(coord.MY.num, ref posMY, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.GetPosition(coord.MX.num, ref posMX, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.GetPosition(coord.MR.num, ref posMR, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //先判定R轴是否需要旋转
            if (Math.Abs( posMR - coord.MR.pos)>=5 )
            {
                rotateR = true;
                int[] axisList = { coord.MX.num, coord.MY.num };
                float[] posList = { WorkPos_MX, WorkPos_MY };

                if (posMY > SafeRevolve_MY)
                {
                    //判定X轴位置
                    if (posMX > SafeRevolve_MX)
                    {
                        //先走到安全位置
                        posList = new float[] { SafeRevolve_MX, SafeRevolve_MY };

                        ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    }
                    else if (posMX < WorkPos_MX)
                    {
                        posList = new float[] { WorkPos_MX, SafeRevolve_MY };

                        ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    }
                }
                else if (posMY < WorkPos_MY)
                {
                    //判定X轴位置
                    if (posMX > SafeRevolve_MX)
                    {
                        //先走到安全位置
                        posList = new float[] { SafeRevolve_MX, WorkPos_MY };

                        ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    }
                    else if (posMX < WorkPos_MX)
                    {
                        posList = new float[] { WorkPos_MX, WorkPos_MY };

                        ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }
                }
                else if (posMY >= WorkPos_MY && posMY <= SafeRevolve_MY)
                {
                    //判定X轴位置
                    if (posMX > SafeRevolve_MX)
                    {
                        //先走到安全位置
                        posList = new float[] { SafeRevolve_MX, posMY };

                        ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    }
                    else if (posMX < WorkPos_MX)
                    {
                        posList = new float[] { WorkPos_MX, posMY };

                        ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }
                }

            }
            return true;
        ERR:
            return false;
        }
       

        /// <summary>
        /// 真空检测
        /// </summary>
        /// <param name="VacuumNum"></param>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool CheckVacuum(int VacuumNum, ref uint value, ref int err,bool outVacuum =false)
        {
            err = 0;
            if (_systemParam.TestMode && _start)
            {
                value = 1;
                return true;
            }
            bool ret = true;
            if(outVacuum && PType == PalletizeType.Double_Palletize)
            {
                if (VacuumNum > _systemParam.OutVacuumGroupQty)
                {
                    value = 1;
                    return true;
                }
            }
            else
            {
                if (VacuumNum > _systemParam.VacuumGroupQty)
                {
                    value = 1;
                    return true;
                }
            }

            IOConfig basicIO = GetInVacuum(VacuumNum, outVacuum);
            if (basicIO == null)
            {
                err = (int)SystemErr.Err_Palletize_Vacuum_Index_Failed;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            if (basicIO.enable)
            {
                ret = motion.GetInput(basicIO.index, ref value, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            return ret;
        }

        /// <summary>
        /// 真空输入检测IO编号
        /// </summary>
        /// <param name="VacuumNum"></param>
        /// <returns></returns>
        protected IOConfig GetInVacuum(int VacuumNum,bool outVacuum=false)
        {
            IOConfig value = null;
            if(outVacuum && PType == PalletizeType.Double_Palletize)
            {
                if (VacuumNum == 0)
                {
                    value = _systemIO.Input.TakeBoard;
                }
                else if (VacuumNum == 1)
                {
                    value = _systemIO.Input.PushPcb1;
                }
                else if (VacuumNum == 2)
                {
                    value = _systemIO.Input.PushPcb2;
                }
                else if (VacuumNum == 3)
                {
                    value = _systemIO.Input.PushPcb3;
                }
                else if (VacuumNum == 4)
                {

                    value = _systemIO.Input.PushPcb4;

                }
            }
            else
            {
                if (VacuumNum == 0)
                {
                    value = _systemIO.Input.TakeBoard;
                }
                else if (VacuumNum == 1)
                {
                    value = _systemIO.Input.TakePcb1;
                }
                else if (VacuumNum == 2)
                {

                    value = _systemIO.Input.TakePcb2;

                }
                else if (VacuumNum == 3)
                {

                    value = _systemIO.Input.TakePcb3;

                }
                else if (VacuumNum == 4)
                {

                    value = _systemIO.Input.TakePcb4;

                }
                else if (VacuumNum == 5)
                {

                    value = _systemIO.Input.TakePcb5;

                }
                else if (VacuumNum == 6)
                {

                    value = _systemIO.Input.TakePcb6;

                }
                else if (VacuumNum == 7)
                {

                    value = _systemIO.Input.TakePcb7;

                }
            }

            return value;
        }

        /// <summary>
        /// 获取相应输出真空编号
        /// </summary>
        /// <param name="VacuumNum"></param>
        /// <param name="open"></param>
        /// <returns></returns>
        protected int GetOutVacuum(int VacuumNum, bool open, bool outVacuum = false)
        {
            int value = -1;
            if(outVacuum && PType == PalletizeType.Double_Palletize)
            {
                if (VacuumNum == 0)
                {
                    if (open)
                    {
                        value = _systemIO.Output.TakeBoardOpen.index;
                    }
                    else
                    {
                        value = _systemIO.Output.TakeBoardClose.index;
                    }
                }
                else if (VacuumNum == 1)
                {
                    if (open)
                    {
                        value = _systemIO.Output.PushPcbOpen1.index;
                    }
                    else
                    {
                        value = _systemIO.Output.PushPcbClose1.index;
                    }
                }
                else if (VacuumNum == 2)
                {
                    if (open)
                    {
                        value = _systemIO.Output.PushPcbOpen2.index;
                    }
                    else
                    {
                        value = _systemIO.Output.PushPcbClose2.index;
                    }
                }
                else if (VacuumNum == 3)
                {
                    if (open)
                    {
                        value = _systemIO.Output.PushPcbOpen3.index;
                    }
                    else
                    {
                        value = _systemIO.Output.PushPcbClose3.index;
                    }
                }
                else if (VacuumNum == 4)
                {
                    if (open)
                    {
                        value = _systemIO.Output.PushPcbOpen4.index;
                    }
                    else
                    {
                        value = _systemIO.Output.PushPcbClose4.index;
                    }
                }
            }
            else
            {
                if (VacuumNum == 0)
                {
                    if (open)
                    {
                        value = _systemIO.Output.TakeBoardOpen.index;
                    }
                    else
                    {
                        value = _systemIO.Output.TakeBoardClose.index;
                    }
                }
                else if (VacuumNum == 1)
                {
                    if (open)
                    {
                        value = _systemIO.Output.TakePcbOpen1.index;
                    }
                    else
                    {
                        value = _systemIO.Output.TakePcbClose1.index;
                    }
                }
                else if (VacuumNum == 2)
                {
                    if (open)
                    {
                        value = _systemIO.Output.TakePcbOpen2.index;
                    }
                    else
                    {
                        value = _systemIO.Output.TakePcbClose2.index;
                    }
                }
                else if (VacuumNum == 3)
                {
                    if (open)
                    {
                        value = _systemIO.Output.TakePcbOpen3.index;
                    }
                    else
                    {
                        value = _systemIO.Output.TakePcbClose3.index;
                    }
                }
                else if (VacuumNum == 4)
                {
                    if (open)
                    {
                        value = _systemIO.Output.TakePcbOpen4.index;
                    }
                    else
                    {
                        value = _systemIO.Output.TakePcbClose4.index;
                    }
                }
                else if (VacuumNum == 5)
                {
                    if (open)
                    {
                        value = _systemIO.Output.TakePcbOpen5.index;
                    }
                    else
                    {
                        value = _systemIO.Output.TakePcbClose5.index;
                    }
                }
                else if (VacuumNum == 6)
                {
                    if (open)
                    {
                        value = _systemIO.Output.TakePcbOpen6.index;
                    }
                    else
                    {
                        value = _systemIO.Output.TakePcbClose6.index;
                    }
                }
                else if (VacuumNum == 7)
                {
                    if (open)
                    {
                        value = _systemIO.Output.TakePcbOpen7.index;
                    }
                    else
                    {
                        value = _systemIO.Output.TakePcbClose7.index;
                    }
                }
            }

            return value;
        }

        /// <summary>
        /// 切换真空吸开关
        /// </summary>
        /// <param name="VacuumNum"></param>
        /// <param name="open"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool SwitchVacuumSuction( int VacuumNum, bool open, ref int err , bool outVacuum =false)
        {
            bool ret = true;
            if (outVacuum)
            {
                if (PType == PalletizeType.Double_Palletize)
                {
                    if (VacuumNum > _systemParam.OutVacuumGroupQty) return true;
                }
            }
            else
            {
                if (VacuumNum > _systemParam.VacuumGroupQty) return true;
            }
            int index = GetOutVacuum(VacuumNum, true, outVacuum);
            if (index == -1)
            {
                err = (int)SystemErr.Err_Palletize_Vacuum_Index_Failed;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            if (open)
            {
                //if (_systemParam.NotDropWaste && VacuumNum == 0)
                //    return true;
                ret = motion.SetOutput(index, 1, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            else
            {
                //if (_systemParam.NotDropWaste && VacuumNum == 0)
                //    return true;
                ret = motion.SetOutput(index, 0, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }

            return ret;
        }

        /// <summary>
        /// 切换真空破开关
        /// </summary>
        /// <param name="VacuumNum"></param>
        /// <param name="open"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool SwitchVacuumBreak( int VacuumNum, bool open, ref int err, bool outVacuum = false)
        {
            bool ret = true;
            if (outVacuum)
            {
                if (PType == PalletizeType.Double_Palletize)
                {
                    if (VacuumNum > _systemParam.OutVacuumGroupQty) return true;
                }
            }
            else
            {
                if (VacuumNum > _systemParam.VacuumGroupQty) return true;
            }
            int index = GetOutVacuum(VacuumNum, false, outVacuum);
            if (index == -1)
            {
                err = (int)SystemErr.Err_Palletize_Vacuum_Index_Failed;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            if (index == -1)
            {
                err = (int)SystemErr.Err_Palletize_Vacuum_Index_Failed;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            if (open)
            {
                ret = motion.SetOutput(index, 1, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }
            else
            {
                ret = motion.SetOutput(index, 0, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_PushPcb_Vacuum_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
            }

            return ret;
        }


       
        /// <summary>
        /// 基础摆盘功能 整取整放、整取单放
        /// </summary>
        /// <param name="index"></param>
        /// <param name="turn"></param>
        /// <param name="Vacuum">取料真空数组</param>
        /// <param name="err"></param>
        /// <returns></returns>
        protected bool PalletizePcb(int platIndex, bool turn,int[] Vacuum, ref int err)
        {
            int pcbOutIndex = outIndex;
            //出料取料
            List<CoordSystem> coords = new List<CoordSystem>();
            if (platIndex == _leftPlat.PlatName)
            {
                coords = _sysLRParam.LeftOutPos;
            }
            else if (platIndex == _rightPlat.PlatName)
            {
                coords = _sysLRParam.RightOutPos;
            }
            bool ret = true;

            //判定 默认数据是按照顺序制作 暂时不添加防呆
            for (int i = pcbOutIndex; i < coords.Count; i++)
            {
                //判断出料取料和出料放料真空数据是否一致 如果不一致则报警提示
                string[] VacuumList = GetVacuumList(coords[i].vacuumNum);//coords[i].vacuumNum.Split(',');

                //移动到出料
                if (coords[i].MX.enable && coords[i].MR.enable && coords[i].MY.enable)
                {
                    bool rotateR = false;
                    ret = SafetyMoveLogic(coords[i], _systemParam.WorkPos_MX, _systemParam.WorkPos_MY,
                                _systemParam.SafeRevolve_MX, _systemParam.SafeRevolve_MY, ref rotateR, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    if (rotateR)
                    {
                        //判定到达位置
                        float targetPos_MX = _systemParam.SafeRevolve_MX < coords[i].MX.pos ? _systemParam.SafeRevolve_MX : coords[i].MX.pos;
                        float targetPos_MY = _systemParam.SafeRevolve_MY < coords[i].MY.pos ? _systemParam.SafeRevolve_MY : coords[i].MY.pos;

                        //旋转R轴
                        int[] axisList = { coords[i].MX.num, coords[i].MY.num/*, coords[i].MR.num */};
                        float[] posList = { targetPos_MX, targetPos_MY/*, coords[i].MR.pos*/ };

                        ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                         if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                      

                        ret = motion.Move(coords[i].MR.num, coords[i].MR.pos, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                        ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                        ret = motion.WaitAxis(coords[i].MR.num, coords[i].MR.pos, 0.1f, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    }
                    else
                    {
                        ret = motion.Move(coords[i].MR.num, coords[i].MR.pos, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        ret = motion.WaitAxis(coords[i].MR.num, coords[i].MR.pos, 0.1f, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }
                }


                if (coords[i].MY.enable)
                {
                    int[] axisList = { coords[i].MX.num, coords[i].MY.num };
                    float[] posList = { coords[i].MX.pos, coords[i].MY.pos };

                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    ret = motion.Move(coords[i].MX.num, coords[i].MX.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coords[i].MX.num, coords[i].MX.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }

                //下降移载气缸
                ret = SwitchPalletizeOut(false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                uint ioValue = 0;
                //获取真空编号 
                for (int j = 0; j < VacuumList.Length; j++)
                {
                    if (_systemParam.NotDropWaste && Convert.ToInt32(VacuumList[j]) == 0)
                    {
                        continue;
                    }
                    if (!_systemParam.OutFirst_IX)
                    {
                        if (Convert.ToInt32(VacuumList[j]) == 0) continue;
                    }
                    ioValue = 0;
                    ret = CheckVacuum(Convert.ToInt32(VacuumList[j]), ref ioValue, ref err, true);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    if (ioValue != 1)
                    {
                        err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                        break;
                    }
                }
                //加真空失败提示

                //吸板失败逻辑
                if (err == (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed)
                {
                    if (!turn)
                    {
                        RecvEvent?.Invoke(Lang.T("打开报警"), (int)PalletizeEventType.OPEN_BUZZER);

                        //添加消息提示机制
                        //MessageResult r = MessageWindow.ShowDialog("出料取料失败,请确认是否手动出料?", MessageButton.Yes);
                        RecvEvent?.Invoke(Lang.T("出料真空异常,请打开安全门检查是否掉料,\\n请在台板上或机台内取出掉落基板与废料再执行确认!"), (int)PalletizeEventType.MATERIALTAKE_VACUUM_FAIL);
                    }
                }
                float decPos = coords[i].MZ.pos > _systemParam.PcbDownDecPos_MZ ? coords[i].MZ.pos - _systemParam.PcbDownDecPos_MZ : coords[i].MZ.pos;

                //下降到指定位置 减速慢行
                //Z轴下降到减速位置 这里的位置需要确认    
                ret = motion.Move(coords[i].MZ.num, decPos, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(coords[i].MZ.num, decPos, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                // Z轴减速运动到位
                AxisParameter parameter = new AxisParameter();
                parameter.speed = _systemParam.PcbDecSpeed_MZ;
                ret = motion.Move(coords[i].MZ.num, parameter, coords[i].MZ.pos, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(coords[i].MZ.num, coords[i].MZ.pos, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                //打开夹爪 2026083
                ret = SwitchCJState(false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                //打开真空吸嘴
                for (int j = 0; j < VacuumList.Length; j++)
                {
                    if (_systemParam.NotDropWaste && Convert.ToInt32(VacuumList[j]) == 0)
                    {
                        continue;
                    }
                    //这里要添加真空检测
                    int id = Array.IndexOf(Vacuum, Convert.ToInt32(VacuumList[j]));
                    if (id == -1) //不存在 报警出异常
                    {
                        //待添加逻辑 停止运行 发出报警信号
                        //待添加当前异常类型的错误编码
                        //MessageResult r = MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["Pall_mes22"] as string, MessageButton.Yes);
                        //MyLog.TLog(ThisFile, "PalletizePcb", err, System.Windows.Application.Current.Resources["Pall_mes22"] as string + r.Type.ToString());
                        RecvEvent?.Invoke(Lang.T("移载出料档案制作有误，出料取料和放料吸嘴编号不匹配，请检查移载档案！"), (int)PalletizeEventType.Palletize_NoMatch);
                        return false;
                    }
                    else
                    {
                        if (Convert.ToInt32(VacuumList[j]) != 0)
                        {
                            //打开真空破
                            ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), true, ref err, true);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            //关闭真空吸
                            ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), false, ref err, true);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            //Vacuum = Vacuum.Where(val => val != Convert.ToInt32(VacuumList[j]).ToArray();
                            Vacuum = Vacuum.Except(new int[] { Convert.ToInt32(VacuumList[j]) }).ToArray();
                        }
                        else
                        {
                            Vacuum = Vacuum.Except(new int[] { Convert.ToInt32(VacuumList[j]) }).ToArray();
                        }
                    }
                }

                if (_systemParam.PassMode)
                {
                    ret = SwitchVacuumBreak(0, true, ref err, true);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    //关闭真空吸
                    ret = SwitchVacuumSuction(0, false, ref err, true);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }

                //真空破时间
                Thread.Sleep(_systemParam.PcbOutVacuumCloseTime * 100);
                if (_systemParam.OutFirst_IX && !_systemParam.NotDropWaste)
                {
                    float upPos = coords[i].MZ.pos > _systemParam.PcbOutLiftingHeight_MZ ? coords[i].MZ.pos - _systemParam.PcbOutLiftingHeight_MZ : 0;
                    //缓速上升
                    parameter = new AxisParameter();
                    parameter.speed = _systemParam.PcbDecSpeed_MZ;
                    ret = motion.Move(coords[i].MZ.num, parameter, upPos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coords[i].MZ.num, upPos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    //不是出料优先或者不丢废板边上升不需要慢速
                    //parameter = new AxisParameter();
                    //parameter.speed = _systemParam.Speed_MZ;
                    ret = motion.Move(coords[i].MZ.num, 0, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coords[i].MZ.num, 0, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }

                //关闭真空破
                for (int j = 0; j < VacuumList.Length; j++)
                {
                    if (_systemParam.NotDropWaste && Convert.ToInt32(VacuumList[j]) == 0)
                    {
                        continue;
                    }
                    //关闭真空破
                    ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err, true);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                ioValue = 0;
                if (!_systemParam.TestMode)
                {
                    //检查真空破是否成功
                    for (int j = 0; j < VacuumList.Length; j++)
                    {
                        if (Convert.ToInt32(VacuumList[j]) == 0)
                        {
                            continue;
                        }
                        ret = CheckVacuum(Convert.ToInt32(VacuumList[j]), ref ioValue, ref err, true);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                        if (ioValue == 1)
                        {
                            err = (int)SystemErr.Err_Palletize_PushPcb_Vacuum_Failed;
                            break;
                        }

                    }
                }
                if (err == (int)SystemErr.Err_Palletize_PushPcb_Vacuum_Failed)
                {
                    //上升Z轴
                    ret = motion.Move(coords[0].MZ.num, 0, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coords[0].MZ.num, 0, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    RecvEvent?.Invoke("移载真空破异常,请检查产品是否正常出料", (int)PalletizeEventType.MATERIALTAKE_VACUUM_FAIL);
                }



                if (_systemParam.PassMode)
                {
                    //关闭真空破
                    ret = SwitchVacuumBreak(0, false, ref err, true);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                outIndex++;
                if (outIndex == coords.Count)
                {
                    //_palletizeState = PalletizeState.PCB_TASK_OUT_COMPLETE;
                    //Vacuum = Vacuum.Except(new int[] { 0 }).ToArray();
                    //if (Vacuum.Length != 0)
                    //{
                    //    //这个需要判定一下逻辑 确定一下当前情况是允许还是属于异常状况
                    //    outVaccum = Vacuum;
                    //    HavePcb = true;
                    //    _palletizeState = PalletizeState.PCB_TASK_OUT_COMPLETEING;
                    //}
                    ////当前代表已经摆满盘 如果出料完成代表全部结束
                    ////如果没有则代表要等待新的进料任务
                    outIndex = 0;
                    break;
                }
                 Vacuum = Vacuum.Except(new int[] { 0 }).ToArray();
                //判定退出循环条件 
                if (Vacuum.Length == 0)
                {
                    //outIndex = 0;
                    break;
                }


            }

            //上升Z轴
            ret = motion.Move(coords[0].MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coords[0].MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //上升移载气缸
            ret = SwitchPalletizeOut(true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            uint ioValue1 = 0;
            //检查废料真空
            if (_systemParam.OutFirst_IX && !_systemParam.NotDropWaste)
            {
               
                ret = CheckVacuum(0, ref ioValue1, ref err, true);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                if (ioValue1 != 1)
                {
                    err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                     MyLog.ErrLog(" ERR:" + err); 
                }
            }
            if (err == (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed)
            {
                RecvEvent?.Invoke(Lang.T("打开报警"), (int)PalletizeEventType.OPEN_BUZZER);

                //添加消息提示机制
                MessageResult r = MessageWindow.ShowDialog(Lang.T("废料真空异常,请确认"), MessageButton.Turn);
                RecvEvent?.Invoke(Lang.T("废料真空异常,请确认") + r.Type.ToString(), (int)PalletizeEventType.PALLETIZE_LOG);

                if (r.Type == ResultType.No)
                {
                    //选择了No 代表退出当前测试
                    err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                     MyLog.ErrLog(" ERR:" + err);
                    goto ERR;
                }
                else
                {
                    //选择了Turn  跳过当前操作继续执行
                    err = 0;
                   RecvEvent?.Invoke(Lang.T("关闭报警"), (int)PalletizeEventType.CLOSE_BUZZER);
                }
            }
            if (_systemParam.PassMode)
            {
                _feedState = PalletizeFeedState.IDEL;
            }
            if (_sysLRParam.UserCarrVisionChk)
            {
                //检测切割检测结果
                string strResult = "";
                bool rst = CheckVisionRst(ref strResult);

                if (_sysLRParam.UserCarrVisionChk && !_sysLRParam.CarrVisionNgGoNgBox)
                {
                    if (!rst)
                        RecvEvent?.Invoke(strResult, (int)PalletizeEventType.Palletize_VisionChkRst);

                }

                if (_sysLRParam.UserCarrVisionChk && _sysLRParam.CarrVisionNgGoNgBox)
                {
                    if (!rst) CarrVisionChkNg++;
                    if (CarrVisionChkNg >= _sysLRParam.CarrNgBoxCapa)   //NG料盒满了
                    {
                        RecvEvent?.Invoke(Lang.T("NG盒已满，请清空后继续"), (int)PalletizeEventType.Palletize_NGBoxFull);
                        CarrVisionChkNg = 0;
                    }

                }

            }
            return true;
        ERR:
            return false;
        }

        /// <summary>
        /// 摆满盘逻辑  --暂时未实现 需要上层界面做好再重新梳理逻辑
        /// </summary>
        /// <param name="index"></param>
        /// <param name="turn"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        protected bool PalletizeForPlateful(int index, bool turn, ref int err)
        {
            //    bool ret = true;
            //    int vacuumCnt = 0;
            //    int pcbOutIndex = outIndex;
            //    //出料取料
            //    List<CoordSystem> coords = new List<CoordSystem>();
            //    if (index == 0)
            //    {
            //        coords = _sysPa.LeftOutPos;
            //    }
            //    else if (index == 1)
            //    {
            //        coords = _sysPa.RightOutPos;
            //    }
            //    if (_sysPa.WasteNum > coords.Count)
            //    {
            //        // 上层档案制作错误  
            //        err = (int)SystemErr.Err_Palletize_WasteNum_Failed;
            //        return false;
            //    }
            //    if (outIndex + vacuumCnt > coords.Count)
            //    {
            //        //待确认逻辑 当前情况到底算异常还是正常
            //    }

            //    //摆满盘  吸嘴处于循环使用
            //    //非摆满盘功能
            //    for (int i = pcbOutIndex; i < pcbOutIndex + vacuumCnt; i++) 
            //    {
            //        //移动到平台出料点 
            //        if (coords[i].MY.enable)
            //        {
            //            int[] axisList = { coords[i].MX.num, coords[i].MY.num };
            //            float[] posList = { coords[i].MX.pos, coords[i].MY.pos };

            //            ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
            //            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //            ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
            //            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //        }
            //        else
            //        {
            //            ret = motion.Move(coords[i].MX.num, coords[i].MX.pos, true, ref err);
            //            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //            ret = motion.WaitAxis(coords[i].MX.num, coords[i].MX.pos, 0.1f, ref err);
            //            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //        }

            //        //旋转r轴
            //        if (coords[i].MR.enable)
            //        {
            //            //判定是否大于安全位  待添加当前逻辑
            //            ret = motion.Move(coords[i].MR.num, coords[i].MR.pos, true, ref err);
            //            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //            ret = motion.WaitAxis(coords[i].MR.num, coords[i].MR.pos, 0.1f, ref err);
            //            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //        }

            //        //下降移载气缸
            //        ret = SwitchPalletizeOut(false, ref err);
            //        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //        //下降到指定位置 减速慢行
            //        //Z轴下降到减速位置 这里的位置需要确认
            //        ret = motion.Move(coords[i].MZ.num, coords[i].MZ.pos - _sysPa.PcbDownDecPos, true, ref err);
            //        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //        ret = motion.WaitAxis(coords[i].MZ.num, coords[i].MZ.pos - _sysPa.PcbDownDecPos, 0.1f, ref err);
            //        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //        // Z轴减速运动到位
            //        AxisParameter parameter = new AxisParameter();
            //        parameter.speed = _sysPa.PcbDownDecSpeed;
            //        ret = motion.Move(coords[i].MZ.num, parameter, coords[i].MZ.pos, true, ref err);
            //        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //        ret = motion.WaitAxis(coords[i].MZ.num, coords[i].MZ.pos, 0.1f, ref err);
            //        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //        //打开真空破
            //        ret = SwitchVacuumBreak(outVacuumIndex + 1, true, ref err);
            //        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //        //关闭真空吸
            //        ret = SwitchVacuumSuction(outVacuumIndex + 1, false, ref err);
            //        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //        //关闭真空 放料 待实现 
            //        Thread.Sleep(_sysPa.VacuumTime); //破真空时间

            //        //缓速上升 
            //        parameter = new AxisParameter();
            //        parameter.speed = _sysPa.PcbUpDecSpeed;
            //        ret = motion.Move(coords[i].MZ.num, parameter, coords[i].MZ.pos - _sysPa.PcbOutPos, true, ref err);
            //        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //        ret = motion.WaitAxis(coords[i].MZ.num, coords[i].MZ.pos - _sysPa.PcbOutPos, 0.1f, ref err);
            //        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //        //关闭真空破
            //        ret = SwitchVacuumBreak(outVacuumIndex + 1, false, ref err);
            //        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //        outVacuumIndex++;
            //        outIndex++;
            //        if (outVacuumIndex == vacuumCnt)
            //        {
            //            outVacuumIndex = 0;
            //        }
            //        if (outIndex == coords.Count)
            //        {
            //            _palletizeState = PalletizeState.PCB_TASK_OUT_COMPLETE;
            //            if (outVacuumIndex != 0)
            //            {
            //                HavePcb = true;
            //                _palletizeState = PalletizeState.PCB_TASK_OUT_COMPLETEING;
            //            }
            //            //当前代表已经摆满盘 如果出料完成代表全部结束
            //            //如果没有则代表要等待新的进料任务
            //            outIndex = 0;
            //            break;
            //        }
            //    }

            //    //上升Z轴
            //    ret = motion.Move(coords[0].MZ.num, 0, true, ref err);
            //    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //    ret = motion.WaitAxis(coords[0].MZ.num, 0, 0.1f, ref err);
            //    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //    //上升移载气缸
            //    ret = SwitchPalletizeOut(true, ref err);
            //    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            return true;
            //ERR:
            //    return false;
        }

      


        /// <summary>
        /// 老化模式
        /// </summary>
        /// <param name="value">true / false</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool SwitchTestMode(bool value, ref int err)
        {
            bool ret = true;

            //if (_EnablePLC)
            //{
            //    if (value)
            //    {
            //        ret = plc.SetOutput(_systemIO.Output.TestModel_PLC.index, 1, ref err);
            //        return ret;
            //    }
            //    else
            //    {
            //        ret = plc.SetOutput(_systemIO.Output.TestModel_PLC.index, 0, ref err);
            //        return ret;
            //    }
            //}
            return ret;
        }

        /// <summary>
        /// 获取PLC轴对应报警信息
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool GetPLCAlarm(ref int err)
        {
            bool ret = true;
            ////轴相关报警信息
            //List<int> value = new List<int>();
            //plc.GetInMulti(700, 712, out value, ref err);
            //if (value != null)
            //{
            //    if (value[0] == 1)
            //    {
            //        ret = false;
            //        err = (int)SystemErr.Err_PCB_IN_FsLimit_Alarm;
            //        return ret;
            //    }
            //    if (value[1] == 1)
            //    {
            //        ret = false;
            //        err = (int)SystemErr.Err_PCB_IN_RsLimit_Alarm;
            //        return ret;
            //    }

            //    if (value[2] == 1)
            //    {
            //        ret = false;
            //        err = (int)SystemErr.Err_PCB_IN_Alarm;
            //        return ret;
            //    }
            //    if (value[5] == 1)
            //    {
            //        ret = false;
            //        err = (int)SystemErr.Err_PCB_Out_FsLimit_Alarm;
            //        return ret;
            //    }
            //    if (value[6] == 1)
            //    {
            //        ret = false;
            //        err = (int)SystemErr.Err_PCB_Out_RsLimit_Alarm;
            //        return ret;
            //    }
            //    if (value[7] == 1)
            //    {
            //        ret = false;
            //        err = (int)SystemErr.Err_PCB_Out_Alarm;
            //        return ret;
            //    }

            //    if (value[10] == 1)
            //    {
            //        ret = false;
            //        err = (int)SystemErr.Err_NG_Pulling_X_Alarm;
            //        return ret;
            //    }
            //    if (value[11] == 1)
            //    {
            //        ret = false;
            //        err = (int)SystemErr.Err_NG_X_FsLimit_Alarm;
            //        return ret;
            //    }
            //    if (value[12] == 1)
            //    {
            //        ret = false;
            //        err = (int)SystemErr.Err_NG_X_RsLimit_Alarm;
            //        return ret;
            //    }
            //}
            //else
            //{
            //    return false;
            //}
            ////气缸相关报警信息
            //value = new List<int>();
            //plc.GetInMulti(764, 773, out value, ref err);
            //if (value != null)
            //{
            //    if (value[0] == 1)
            //    {
            //        ret = false;
            //        err = (int)SystemErr.Err_PCB_IN_cylinder_Down_Fail;
            //        return ret;
            //    }
            //    if (value[1] == 1)
            //    {
            //        ret = false;
            //        err = (int)SystemErr.Err_PCB_IN_cylinder_Up_Fail;
            //        return ret;
            //    }

            //    if (value[2] == 1)
            //    {
            //        ret = false;
            //        err = (int)SystemErr.Err_PCB_IN_cylinder_Open_Fail;
            //        return ret;
            //    }
            //    if (value[3] == 1)
            //    {
            //        ret = false;
            //        err = (int)SystemErr.Err_PCB_IN_cylinder_Close_Fail;
            //        return ret;
            //    }
            //    if (value[4] == 1)
            //    {
            //        ret = false;
            //        err = (int)SystemErr.Err_PCB_IN_cylinder_Shrink_Fail;
            //        return ret;
            //    }
            //    if (value[5] == 1)
            //    {
            //        ret = false;
            //        err = (int)SystemErr.Err_PCB_IN_cylinder_Extend_Fail;
            //        return ret;
            //    }

            //    if (value[6] == 1)
            //    {
            //        ret = false;
            //        err = (int)SystemErr.Err_PCB_Out_cylinder_Down_Fail;
            //        return ret;
            //    }
            //    if (value[7] == 1)
            //    {
            //        ret = false;
            //        err = (int)SystemErr.Err_PCB_Out_cylinder_Up_Fail;
            //        return ret;
            //    }
            //    if (value[8] == 1)
            //    {
            //        ret = false;
            //        err = (int)SystemErr.Err_PCB_Out_cylinder_Open_Fail;
            //        return ret;
            //    }
            //    if (value[9] == 1)
            //    {
            //        ret = false;
            //        err = (int)SystemErr.Err_PCB_Out_cylinder_Close_Fail;
            //        return ret;
            //    }
            //}
            //else
            //{
            //    return false;
            //}
            //系统相关报警信息       

            return ret;
        }

        /// <summary>
        /// PLC轴报警信息 
        /// </summary>
        /// <param name="alarm"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool GetPLCAxisAlarm(ref bool alarm, ref int err)
        {
            alarm = false;
            //bool ret = true;

            //List<int> value = new List<int>();
            //ret = plc.GetInMulti(_systemIO.Input.PCB_IN_FsLimit_Alarm.index,_systemIO.Input.NG_X_RsLimit_Alarm.index, out value, ref err);
            //if (!ret) return false;
            //if (value != null)
            //{
            //    if (value[0] == 1)
            //    {
            //        err = (int)SystemErr.Err_PCB_IN_FsLimit_Alarm;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[1] == 1)
            //    {

            //        err = (int)SystemErr.Err_PCB_IN_RsLimit_Alarm;
            //        alarm = true;
            //        return true;
            //    }

            //    if (value[2] == 1)
            //    {
            //        err = (int)SystemErr.Err_PCB_IN_Alarm;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[5] == 1)
            //    {
            //        err = (int)SystemErr.Err_PCB_Out_FsLimit_Alarm;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[6] == 1)
            //    {
            //        err = (int)SystemErr.Err_PCB_Out_RsLimit_Alarm;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[7] == 1)
            //    {
            //        err = (int)SystemErr.Err_PCB_Out_Alarm;
            //        alarm = true;
            //        return true;
            //    }

            //    if (value[10] == 1)
            //    {
            //        err = (int)SystemErr.Err_NG_Pulling_X_Alarm;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[11] == 1)
            //    {
            //        err = (int)SystemErr.Err_NG_X_FsLimit_Alarm;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[12] == 1)
            //    {
            //        err = (int)SystemErr.Err_NG_X_RsLimit_Alarm;
            //        alarm = true;
            //        return true;
            //    }
            //}
            //else
            //{
            //    return false;
            //}
            return true;
        }

        /// <summary>
        /// PLC系统报警
        /// </summary>
        /// <param name="alarm"></param>
        /// <param name="err"></param>
        /// <returns></returns>  
        public bool GetPLCSystemAlarm(ref bool alarm, ref int err)
        {
            alarm = false;
            //bool ret = true;
            ////气缸类型报警
            //List<int> value = new List<int>();
            //ret = plc.GetInMulti(_systemIO.Input.PCB_IN_cylinder_Down_Fail.index, _systemIO.Input.PCB_Out_cylinder_Close_Fail.index, out value, ref err);
            //if (!ret) return false;

            //if (value != null)
            //{
            //    if (value[0] == 1)
            //    {
            //        err = (int)SystemErr.Err_PCB_IN_cylinder_Down_Fail;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[1] == 1)
            //    {

            //        err = (int)SystemErr.Err_PCB_IN_cylinder_Up_Fail;
            //        alarm = true;
            //        return true;
            //    }

            //    if (value[2] == 1)
            //    {
            //        err = (int)SystemErr.Err_PCB_IN_cylinder_Open_Fail;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[3] == 1)
            //    {
            //        err = (int)SystemErr.Err_PCB_IN_cylinder_Close_Fail;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[4] == 1)
            //    {
            //        err = (int)SystemErr.Err_PCB_IN_cylinder_Shrink_Fail;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[5] == 1)
            //    {
            //        err = (int)SystemErr.Err_PCB_IN_cylinder_Extend_Fail;
            //        alarm = true;
            //        return true;
            //    }

            //    if (value[6] == 1)
            //    {
            //        err = (int)SystemErr.Err_PCB_Out_cylinder_Down_Fail;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[7] == 1)
            //    {
            //        err = (int)SystemErr.Err_PCB_Out_cylinder_Up_Fail;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[8] == 1)
            //    {
            //        err = (int)SystemErr.Err_PCB_Out_cylinder_Open_Fail;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[9] == 1)
            //    {
            //        err = (int)SystemErr.Err_PCB_Out_cylinder_Close_Fail;
            //        alarm = true;
            //        return true;
            //    }
            //}
            //else
            //{
            //    return false;
            //}

            ////其他类型报警
            //value = new List<int>();
            //ret = plc.GetInMulti(_systemIO.Input.Init_TimeOut.index, _systemIO.Input.PLC_PC_TimeOut.index, out value, ref err);
            //if (!ret) return false;
            //if (value != null)
            //{
            //    if (value[0] == 1)
            //    {
            //        err = (int)SystemErr.Err_PLC_Init_TimeOut_Fail;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[1] == 1)
            //    {

            //        err = (int)SystemErr.Err_PLC_PCB_IN_Sensor_Fail;
            //        alarm = true;
            //        return true;
            //    }

            //    if (value[2] == 1)
            //    {
            //        err = (int)SystemErr.Err_PLC_PCB_IN_Card_Fail;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[6] == 1)
            //    {
            //        err = (int)SystemErr.Err_PLC_PCB_Out_Sensor_Fail;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[7] == 1)
            //    {
            //        err = (int)SystemErr.Err_PLC_PCB_Out_Card_Fail;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[11] == 1)
            //    {
            //        err = (int)SystemErr.Err_PLC_PC_TimeOut;
            //        alarm = true;
            //        return true;
            //    }
            //}
            //else
            //{
            //    return false;
            //}

            return true;
        }


        /// <summary>
        /// 入料整料靠板
        /// </summary>
        /// <param name="offset"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool LeanAgainst(int axisIndex,bool value,  ref int err)
        {
            bool ret = true;
            if (!value) //松开
            {
                ret = ((DeltaMontion)plc).SetPlcStatus(axisIndex, "conveyWidthTrigger", true, ref err);
            }
            else //夹紧
            {
                ret = ((DeltaMontion)plc).SetPlcStatus(axisIndex, "clampWidthTrigger", true, ref err);
            }
            return ret;
        }

        /// <summary>
        /// 检查真空是否带料
        /// </summary>
        /// <param name="isWithMaterial">是否带料</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool CheckVacuumIsWithMaterial(ref bool isWithMaterial, ref int err, bool outVacuum = false) 
        {
            uint val = 0;
            bool ret = false;
            isWithMaterial = false;
            for (int i = 0; i < 7; i++) 
            {
                if (outVacuum)
                {
                    if (i > _systemParam.OutVacuumGroupQty)
                    {
                        return true;
                    }
                }
                else
                {
                    if (i > _systemParam.VacuumGroupQty)
                    {
                        return true;
                    }
                }
                ret = CheckVacuum(i, ref val, ref err, outVacuum);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (val == 1  )
                {
                    isWithMaterial = true;
                    return true;
                }
            }
            return true;
        }


        /// <summary>
        /// 复位治具状态
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public  bool ResetPlatformState(int index)
        {
            if(index == _leftPlat.PlatName )
            {
                _PlatOneState = PlatState.IDEL;
            }
            else if(index == _rightPlat.PlatName)
            {
                _PlatTwoState = PlatState.IDEL;
            }
            //_feedState = PalletizeFeedState.IDEL;
            return true;
        }
        #region 检测置板侦测

        /// <summary>
        /// 是否触发置板侦测报警
        /// </summary>
        protected bool _isTriggerPositionPlateDetectionAlm = false;
        /// <summary>
        /// 置板侦测定时器
        /// </summary>
        private Timer PositionPlateDetecTimer;
        private readonly object _posPlateTimerLock = new object();

        /// <summary>
        /// 开始检测置板侦测
        /// </summary>
        protected void StartInspectPosPlateDet()
        {

            //_isTriggerPositionPlateDetectionAlm = false;// 开始前先清状态
            //if (PositionPlateDetecTimer != null)
            //{
            //    PositionPlateDetecTimer?.Dispose();
            //}
            //PositionPlateDetecTimer = new Timer(PosPlateDetFunc, null, 100, 5);
            lock (_posPlateTimerLock)
            {
                // 先释放旧定时器，防止重复 Start 造成旧 Timer 泄漏永久空转
                PositionPlateDetecTimer?.Dispose();
                PositionPlateDetecTimer = null;
                _isTriggerPositionPlateDetectionAlm = false; // 开始前先清状态
                
                // 若未启用任何置板侦测 IO，则无需启动定时器
                if (!_systemIO.Input.Palletize1.enable && !_systemIO.Input.Palletize2.enable)
                {
                    return;
                }
                // 单次触发（period = Timeout.Infinite），彻底避免重入与 0ms 空转
                PositionPlateDetecTimer = new Timer(PosPlateDetFunc, null, 20, Timeout.Infinite);
            }
        }

        /// <summary>
        /// 置板侦测处理函数
        /// </summary>
        /// <param name="state"></param>
        private void PosPlateDetFunc(object state)
        {
            //try
            //{
            //    int err = 0;
            //    PositionPlateDetecTimer?.Change(Timeout.Infinite, Timeout.Infinite);

            //    // 当前报警则结束计时器
            //    if (_isTriggerPositionPlateDetectionAlm) return;
            //    if (IsTriggerPositionPlateDetection(ref err)) 
            //    {
            //        _isTriggerPositionPlateDetectionAlm = true;
            //     //   WriteTmpLogger($"_isTriggerPositionPlateDetectionAlm : {_isTriggerPositionPlateDetectionAlm}");
            //    }

            //    PositionPlateDetecTimer?.Change(100, Timeout.Infinite);// 间隔100ms后再开始
            //}
            //catch { }

            try
            {
                int err = 0;
                // 当前报警则结束计时器
                if (_isTriggerPositionPlateDetectionAlm) return;
                if (IsTriggerPositionPlateDetection(ref err))
                {
                    _isTriggerPositionPlateDetectionAlm = true;
                    return;
                }
                lock (_posPlateTimerLock)
                {
                    // 间隔 50ms 
                    PositionPlateDetecTimer?.Change(50, Timeout.Infinite);
                }
            }
            catch { }
        }

        /// <summary>
        /// 停止检测置板侦测
        /// </summary>
        protected void StopInspectPosPlateDet()
        {
            //PositionPlateDetecTimer?.Dispose();
            //PositionPlateDetecTimer = null; 
            lock (_posPlateTimerLock)
            {
                PositionPlateDetecTimer?.Dispose();
                PositionPlateDetecTimer = null;
            }
        }

        /// <summary>
        /// 写临时日志
        /// </summary>
        /// <param name="msg"></param>
        public static void WriteTmpLogger(string msg)
        {
            try
            {
                DirectoryInfo direInfo = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory + $"\\Logs\\{DateTime.Now.ToString("yyyy-MM-dd")}\\");
                if (!direInfo.Exists) direInfo.Create();
                string path = $"{direInfo.FullName}\\tmp.log";
                FileInfo fo = new FileInfo(path);

                string txt = $"{DateTime.Now.ToString("HH:mm:ss.fff")} >> {msg}\r\n";

                if (fo.Exists)
                {
                    File.AppendAllText(path, txt);
                }
                else
                {
                    File.WriteAllText(path, txt);
                }
            }
            catch { }
        }

        public bool TaskStart(ref int err)
        {
            throw new NotImplementedException();
        }

        public bool TaskCompleted(ref int err)
        {
            throw new NotImplementedException();
        }



        #endregion 检测置板侦测

        private void WriteCsv(string result, bool value)
        {
            string path = "D:\\CSV\\";//保存路径
            string fileName = path + DateTime.Now.ToString("yyyy-MM-dd-HH") + ".csv";//文件名
            string Datedate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");//年月日小时分钟秒
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            if (!File.Exists(fileName))
            {
                StreamWriter sw = new StreamWriter(fileName, true, Encoding.UTF8);
                string str1 = "Time" + "," + "Attribute" + "," + "Value" + "\t\n";
                sw.Write(str1);
                sw.Close();
            }
            StreamWriter swl = new StreamWriter(fileName, true, Encoding.UTF8);
            string str = Datedate + "," + result + value + "\t\n";
            swl.Write(str);
            swl.Close();
        }
      
        /// <summary>
        /// 输出真空操作
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        private bool  SwitchOutPutIO(IOConfig io, bool value ,ref int err )
        {
            bool ret = true;
            if(value)
            {
                if(io.enable )
                {
                    if(io.index == -1)
                    {

                    }
                    else
                    {
                        ret = motion.SetOutput(io.index, 1, ref err);
                    }

                }
                
            }
            else
            {
                if (io.enable)
                {
                    if (io.index == -1)
                    {

                    }
                    else
                    {
                        ret = motion.SetOutput(io.index, 0, ref err);
                    }

                }
            }
            return ret;
        }

        #region 回流轨道
        /// <summary>
        /// 回流轨道入料允许信号，分板机给上游信号入料允许
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool RefluxAllowance(bool value, ref int err)
        {
            //考虑要不要在这里加入 进料、出料口感应判断逻辑
            bool ret = true;
            if (value)
            {
                if (_systemIO.Output.RefluxAllowance.enable && !_stop)
                {
                    //判断出料口是否有产品 供启动时开启要板信号
                    bool value1 = false;
                    ret = RefluxOutSignal(ref value1, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (!value1)
                    {
                        ret = motion.SetOutput(_systemIO.Output.RefluxAllowance.index, 1, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    else
                    {
                        ret = motion.SetOutput(_systemIO.Output.RefluxAllowance.index, 0, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                }
            }
            else
            {
                if (_systemIO.Output.RefluxAllowance.enable)
                {
                    ret = motion.SetOutput(_systemIO.Output.RefluxAllowance.index, 0, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            return ret;
        }
        
        /// <summary>
        /// 出料允许信号
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool RefluxDischargeSignal(ref bool value, ref int err)
        {
            bool ret = true;
            uint io = 0;
            value = false;
            if (_systemIO.Input.RefluxPushAllow.enable)
            {
                ret = motion.GetInput(_systemIO.Input.RefluxPushAllow.index, ref io, ref err);
                if (io == 1)
                {
                    value = true;
                }
            }
            return ret;
        }

        /// <summary>
        /// 入料口感应器信号
        /// </summary>
        /// <param name="feed"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool RefluxFeedSignal(ref bool feed, ref int err)
        {
            bool ret = true;
            uint io = 0;
            feed = false;
            //右进左出 默认回流方式
            if(_systemParam.RefluxFlowType == FlowType.Right_To_Left)
            {
                if (_systemIO.Input.RefluxIN.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.RefluxIN.index, ref io, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (io == 1)
                    {
                        feed = true;
                        RefluxAllowance(false, ref err);
                    }
                }
            }
            else if (_systemParam.RefluxFlowType == FlowType.Left_To_Right)
            {
                //左进右出
                if (_systemIO.Input.RefluxOut.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.RefluxOut.index, ref io, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (io == 1)
                    {
                        feed = true;
                        RefluxAllowance(false, ref err);
                    }
                }
            }

            return ret;
        }

        /// <summary>
        /// 回流轨道出料口感应器信号
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool RefluxOutSignal(ref bool value, ref int err)
        {
            bool ret = true;
            uint io = 0;
            value = false;
            //右进左出 默认回流方式
            if (_systemParam.RefluxFlowType == FlowType.Right_To_Left)
            {
                if (_systemIO.Input.RefluxOut.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.RefluxOut.index, ref io, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (io == 1)
                    {
                        value = true;
                    }
                }
            }
            else if (_systemParam.RefluxFlowType == FlowType.Left_To_Right)
            {
                //左进右出
                if (_systemIO.Input.RefluxIN.enable)
                {
                    ret = motion.GetInput(_systemIO.Input.RefluxIN.index, ref io, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (io == 1)
                    {
                        value = true;
                    }
                }
            }

            return ret;
        }

        /// <summary>
        /// 回流轨道入料任务     
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool RefluxInTask(ref int err)
        {
            MyLog.TLog(ThisFile, "RefluxInTask",0, "1");
            err = 0;
            bool ret = true;
            bool value = false;
            _refluxState = RefluxState.FIXTURE_FEEDING;
            RefluxAllowance(false, ref err);
            motion.Stop(_systemParam.iAxisRF, ref err, 2);
            motion.SetPosition(_systemParam.iAxisRF, 0, ref err);

            ret = motion.Move(_systemParam.iAxisRF, _systemParam.RFTransportLengt, false, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            while (true)
            {
                if (RunStopFlag)
                {
                    return true;
                }
                if (_emerg)
                {
                    return false;
                }
                if (_pause)
                {
                    Thread.Sleep(100);
                    continue;
                }
                //出料轨道口信号检查
                ret = RefluxOutSignal(ref value, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (value)
                {
                    break;
                }
                motion.IsStop(_systemParam.iAxisRF ,ref value,ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (value)
                {
                    value = false;
                    ret = RefluxOutSignal(ref value, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (!value)
                    {
                        err = (int)SystemErr.Err_Reflux_Feed_Fail;
                        RecvEvent?.Invoke("回流轨道入料卡板,请检查!", (int)PalletizeEventType.Reflux_TrackIN_TimeOut_Failed);
                        motion.Stop(_systemParam.iAxisRF, ref err, 2);
                        _refluxState = RefluxState.FIXTURE_FEED_COMPLETE;
                        return true;
                    }
                }
                Thread.Sleep(100);
            }

            //检查入料轨道口信号
            ret = RefluxFeedSignal(ref value, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            if (value)
            {
                err = (int)SystemErr.Err_Reflux_Feed_Fail;
                RecvEvent?.Invoke("回流轨道入料连板,请检查!", (int)PalletizeEventType.Reflux_TrackIN_TimeOut_Failed);
                motion.Stop(_systemParam.iAxisRF, ref err, 2);
                _refluxState = RefluxState.FIXTURE_FEED_COMPLETE;
                return true;
            }
            motion.Stop(_systemParam.iAxisRF, ref err, 2);
            _refluxState = RefluxState.FIXTURE_FEED_COMPLETE;
            return ret;
        }

        /// <summary>
        /// 回流轨道出料任务
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool RefluxOutTask(ref int err)
        {
            MyLog.TLog(ThisFile, "RefluxOutTask", 0, "1");
            err = 0;
            bool ret = true;
            bool value = false;
            _refluxState = RefluxState.FIXTURE_OUT;

            motion.Stop(_systemParam.iAxisRF, ref err, 2);
            motion.SetPosition(_systemParam.iAxisRF, 0, ref err);
            ret = SwitchBlockCylinder(false,ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = motion.Move(_systemParam.iAxisRF, _systemParam.RFTransportInterval, false, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            while (true)
            {
                if (RunStopFlag)
                {
                    return true;
                }
                if (_emerg)
                {
                    return false;
                }
                if (_pause)
                {
                    Thread.Sleep(100);
                    continue;
                }
                motion.IsStop(_systemParam.iAxisRF, ref value, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (value)
                {
                    value = false;
                    ret = RefluxOutSignal(ref value, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (value)
                    {
                        err = (int)SystemErr.Err_Reflux_Out_Fail;
                        RecvEvent?.Invoke("回流轨道出料卡板,请检查!", (int)PalletizeEventType.Reflux_TrackOut_Failed);
                        motion.Stop(_systemParam.iAxisRF, ref err, 2);
                        ret = SwitchBlockCylinder(true, ref err);
                        if (!ret) return false;
                        _refluxState = RefluxState.IDEL;
                        return true;
                    }
                    else
                    {
                        break;
                    }
                }
                Thread.Sleep(100);
            }
            ret = SwitchBlockCylinder(true, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            _refluxState = RefluxState.IDEL;
            return ret;
        }

        /// <summary>
        /// 回流轨道阻挡气缸
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool SwitchBlockCylinder(bool value,ref int err )
        {
            MyLog.TLog(ThisFile, "SwitchBlockCylinder", 0, "1");
            err = 0;
            bool ret = true;
            if (_systemParam.RefluxFlowType == FlowType.Right_To_Left)
            {
                if(value)
                {
                    if (_systemIO.Output.Reflux_Out_Cylinder_Open.enable)
                    {
                        ret = motion.SetOutput(_systemIO.Output.Reflux_Out_Cylinder_Open.index, 1, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    if (_systemIO.Output.Reflux_Out_Cylinder_Close.enable)
                    {
                        ret = motion.SetOutput(_systemIO.Output.Reflux_Out_Cylinder_Close.index, 0, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    //检测气缸是否到位
                    uint io = 0;
                    for (int i = 0; i < 1000; i++)
                    {
                        if (_pause)
                        {
                            //阻塞
                            pauseEvent.WaitOne();
                        }
                        if (_emerg)
                        {
                            return false;
                        }
                        if (RunStopFlag)
                        {
                            return true;
                        }
                        ret = motion.GetInput(_systemIO.Input.Reflux_Out_Cylinder_Open.index, ref io, ref err);
                        if (!ret)
                        {
                            ret = false;
                            break;
                        }
                        if (io == 1) break;
                        Thread.Sleep(4);
                    }

                    if (ret)
                    {
                        if (io == 0)
                        {
                            ret = false;
                            err = (int)SystemErr.Err_Reflux_Out_Cylinder_Open_Fail;
                        }
                    }

                }
                else
                {
                    if (_systemIO.Output.Reflux_Out_Cylinder_Open.enable)
                    {
                        ret = motion.SetOutput(_systemIO.Output.Reflux_Out_Cylinder_Open.index, 0, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    if (_systemIO.Output.Reflux_Out_Cylinder_Close.enable)
                    {
                        ret = motion.SetOutput(_systemIO.Output.Reflux_Out_Cylinder_Close.index, 1, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    //检测气缸是否到位
                    uint io = 0;
                    for (int i = 0; i < 1000; i++)
                    {
                        if (_pause)
                        {
                            //阻塞
                            pauseEvent.WaitOne();
                        }
                        if (_emerg)
                        {
                            return false;
                        }
                        if (RunStopFlag)
                        {
                            return true;
                        }
                        ret = motion.GetInput(_systemIO.Input.Reflux_Out_Cylinder_Close.index, ref io, ref err);
                        if (!ret)
                        {
                            ret = false;
                            break;
                        }
                        if (io == 1) break;
                        Thread.Sleep(4);
                    }

                    if (ret)
                    {
                        if (io == 0)
                        {
                            ret = false;
                            err = (int)SystemErr.Err_Reflux_Out_Cylinder_Close_Fail;
;
                        }
                    }
                }

            }
            else if (_systemParam.RefluxFlowType == FlowType.Left_To_Right)
            {
                //左进右出
                if (value)
                {
                    if (_systemIO.Output.Reflux_IN_Cylinder_Open.enable)
                    {
                        ret = motion.SetOutput(_systemIO.Output.Reflux_IN_Cylinder_Open.index, 1, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    if (_systemIO.Output.Reflux_IN_Cylinder_Close.enable)
                    {
                        ret = motion.SetOutput(_systemIO.Output.Reflux_IN_Cylinder_Close.index, 0, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    //检测气缸是否到位
                    uint io = 0;
                    for (int i = 0; i < 1000; i++)
                    {
                        if (_pause)
                        {
                            //阻塞
                            pauseEvent.WaitOne();
                        }
                        if (_emerg)
                        {
                            return false;
                        }
                        if (RunStopFlag)
                        {
                            return true;
                        }
                        ret = motion.GetInput(_systemIO.Input.Reflux_IN_Cylinder_Open.index, ref io, ref err);
                        if (!ret)
                        {
                            ret = false;
                            break;
                        }
                        if (io == 1) break;
                        Thread.Sleep(4);
                    }

                    if (ret)
                    {
                        if (io == 0)
                        {
                            ret = false;
                            err = (int)SystemErr.Err_Reflux_Out_Cylinder_Open_Fail;
                        }
                    }

                }
                else
                {
                    if (_systemIO.Output.Reflux_IN_Cylinder_Open.enable)
                    {
                        ret = motion.SetOutput(_systemIO.Output.Reflux_IN_Cylinder_Open.index, 0, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    if (_systemIO.Output.Reflux_IN_Cylinder_Close.enable)
                    {
                        ret = motion.SetOutput(_systemIO.Output.Reflux_IN_Cylinder_Close.index, 1, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    //检测气缸是否到位
                    uint io = 0;
                    for (int i = 0; i < 1000; i++)
                    {
                        if (_pause)
                        {
                            //阻塞
                            pauseEvent.WaitOne();
                        }
                        if (_emerg)
                        {
                            return false;
                        }
                        if (RunStopFlag)
                        {
                            return true;
                        }
                        ret = motion.GetInput(_systemIO.Input.Reflux_IN_Cylinder_Close.index, ref io, ref err);
                        if (!ret)
                        {
                            ret = false;
                            break;
                        }
                        if (io == 1) break;
                        Thread.Sleep(4);
                    }

                    if (ret)
                    {
                        if (io == 0)
                        {
                            ret = false;
                            err = (int)SystemErr.Err_Reflux_Out_Cylinder_Close_Fail;
                        }
                    }
                }
            }
            MyLog.TLog(ThisFile, "SwitchBlockCylinder", 0, "0");
            return ret;
        }


        /// <summary>
        /// 回流轨道阻挡气缸
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool SwitchInCylinder(bool value, ref int err)
        {
            MyLog.TLog(ThisFile, "SwitchInCylinder", 0, "1");
            err = 0;
            bool ret = true;
            if (_systemParam.RefluxFlowType == FlowType.Right_To_Left)
            {
                if (value)
                {
                    if (_systemIO.Output.Reflux_IN_Cylinder_Open.enable)
                    {
                        ret = motion.SetOutput(_systemIO.Output.Reflux_IN_Cylinder_Open.index, 1, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    if (_systemIO.Output.Reflux_IN_Cylinder_Close.enable)
                    {
                        ret = motion.SetOutput(_systemIO.Output.Reflux_IN_Cylinder_Close.index, 0, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    //检测气缸是否到位
                    uint io = 0;
                    for (int i = 0; i < 1000; i++)
                    {
                        if (_pause)
                        {
                            //阻塞
                            pauseEvent.WaitOne();
                        }
                        if (_emerg)
                        {
                            return false;
                        }
                        if (RunStopFlag)
                        {
                            return true;
                        }
                        ret = motion.GetInput(_systemIO.Input.Reflux_IN_Cylinder_Open.index, ref io, ref err);
                        if (!ret)
                        {
                            ret = false;
                            break;
                        }
                        if (io == 1) break;
                        Thread.Sleep(4);
                    }

                    if (ret)
                    {
                        if (io == 0)
                        {
                            ret = false;
                            err = (int)SystemErr.Err_Reflux_IN_Cylinder_Open_Fail;
                        }
                    }

                }
                else
                {
                    if (_systemIO.Output.Reflux_IN_Cylinder_Open.enable)
                    {
                        ret = motion.SetOutput(_systemIO.Output.Reflux_IN_Cylinder_Open.index, 0, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    if (_systemIO.Output.Reflux_IN_Cylinder_Close.enable)
                    {
                        ret = motion.SetOutput(_systemIO.Output.Reflux_IN_Cylinder_Close.index, 1, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    //检测气缸是否到位
                    uint io = 0;
                    for (int i = 0; i < 1000; i++)
                    {
                        if (_pause)
                        {
                            //阻塞
                            pauseEvent.WaitOne();
                        }
                        if (_emerg)
                        {
                            return false;
                        }
                        if (RunStopFlag)
                        {
                            return true;
                        }
                        ret = motion.GetInput(_systemIO.Input.Reflux_IN_Cylinder_Close.index, ref io, ref err);
                        if (!ret)
                        {
                            ret = false;
                            break;
                        }
                        if (io == 1) break;
                        Thread.Sleep(4);
                    }

                    if (ret)
                    {
                        if (io == 0)
                        {
                            ret = false;
                            err = (int)SystemErr.Err_Reflux_IN_Cylinder_Close_Fail;
                            ;
                        }
                    }
                }

            }
            else if (_systemParam.RefluxFlowType == FlowType.Left_To_Right)
            {
                //左进右出
                if (value)
                {
                    if (_systemIO.Output.Reflux_IN_Cylinder_Open.enable)
                    {
                        ret = motion.SetOutput(_systemIO.Output.Reflux_IN_Cylinder_Open.index, 1, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    if (_systemIO.Output.Reflux_IN_Cylinder_Close.enable)
                    {
                        ret = motion.SetOutput(_systemIO.Output.Reflux_IN_Cylinder_Close.index, 0, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    //检测气缸是否到位
                    uint io = 0;
                    for (int i = 0; i < 1000; i++)
                    {
                        if (_pause)
                        {
                            //阻塞
                            pauseEvent.WaitOne();
                        }
                        if (_emerg)
                        {
                            return false;
                        }
                        if (RunStopFlag)
                        {
                            return true;
                        }
                        ret = motion.GetInput(_systemIO.Input.Reflux_IN_Cylinder_Open.index, ref io, ref err);
                        if (!ret)
                        {
                            ret = false;
                            break;
                        }
                        if (io == 1) break;
                        Thread.Sleep(4);
                    }

                    if (ret)
                    {
                        if (io == 0)
                        {
                            ret = false;
                            err = (int)SystemErr.Err_Reflux_Out_Cylinder_Open_Fail;
                        }
                    }

                }
                else
                {
                    if (_systemIO.Output.Reflux_IN_Cylinder_Open.enable)
                    {
                        ret = motion.SetOutput(_systemIO.Output.Reflux_IN_Cylinder_Open.index, 0, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    if (_systemIO.Output.Reflux_IN_Cylinder_Close.enable)
                    {
                        ret = motion.SetOutput(_systemIO.Output.Reflux_IN_Cylinder_Close.index, 1, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                    //检测气缸是否到位
                    uint io = 0;
                    for (int i = 0; i < 1000; i++)
                    {
                        if (_pause)
                        {
                            //阻塞
                            pauseEvent.WaitOne();
                        }
                        if (_emerg)
                        {
                            return false;
                        }
                        if (RunStopFlag)
                        {
                            return true;
                        }
                        ret = motion.GetInput(_systemIO.Input.Reflux_IN_Cylinder_Close.index, ref io, ref err);
                        if (!ret)
                        {
                            ret = false;
                            break;
                        }
                        if (io == 1) break;
                        Thread.Sleep(4);
                    }

                    if (ret)
                    {
                        if (io == 0)
                        {
                            ret = false;
                            err = (int)SystemErr.Err_Reflux_Out_Cylinder_Close_Fail;
                        }
                    }
                }
            }
            MyLog.TLog(ThisFile, "SwitchInCylinder", 0, "0");
            return ret;
        }

        /// <summary>
        /// 回流轨道进出料气缸切换
        /// </summary>
        /// <param name="Cylinder"></param>
        /// <param name="state"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool SwitchRefluxCylinder(bool Cylinder, bool state, ref int err)
        {
            return true;
        }
        #endregion
        /// <summary>
        /// 切换夹爪状态
        /// </summary>
        /// <param name="value">true 夹紧 </param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool SwitchCJState(bool value, ref int err)
        {
            err = 0;
            if (_systemParam.iAxisCJ == -1) return true;
            if (value)
            {
                //夹紧
                return CJLoosenPos(SysLRParam.clampPosTranCJ, ref err);
            }
            else
            {
                //松开
                return CJLoosenPos(SysLRParam.loosenPosTranCJ, ref err);
            }
        }

        

        /// <summary>
        /// 夹爪夹紧位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool CJClampPos(float pos, ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            err = 0;
         
            ret = motion.Move(AxisCJ, pos , true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(AxisCJ, pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //}
            return ret;
            ERR:
           
            return false;
        }

        /// <summary>
        /// 夹爪张开位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool CJLoosenPos(float pos, ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
      
            bool ret = true;
            err = 0;

            ret = motion.Move(AxisCJ, pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(AxisCJ, pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //}


            return ret;
            ERR:
          
            return false;
        }

        /// <summary>
        /// NG料盒检测
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool CheckNgTray(ref int err)
        {
            uint io = 0;
            if (_systemIO.Input.NGTrayCheck.enable)
            {
                bool ret = motion.GetInput(_systemIO.Input.NGTrayCheck.index, ref io, ref err);
                if (io == 0 || !ret)
                {
                    MessageWindow.ShowDialog("NG 料盒没有，请放置" as string, MessageButton.Yes);
                    MyLog.TLog(ThisFile, "CheckNgTray", err, "NG 料盒没有，请放置" as string);
                    return false;
                }
            }
            return true;

        }

        /// <summary>
        /// 移载Z轴运动到待机位（包含等待）
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool ZAxisSafeFun(ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            bool ret = true;
            err = 0;
            if (AxisZ != -1)
            {
                ret = motion.Move(_systemParam.iAxisMZ, 0, true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = motion.WaitAxis(_systemParam.iAxisMZ, 0, 0.1f, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            return ret;
        }

    }
}

