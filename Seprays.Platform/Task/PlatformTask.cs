using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Seprays.Core;
using Seprays.Motion;
using System.Runtime.CompilerServices;
using Seprays.Model;

namespace Seprays.Platform
{
    public class PlatformTask : IPlatform
    {
        #region 属性
        private const string ThisFile = "PlatformTask";
        public string CroppingFilePath;
        public Platform _DevParameter;
        private bool _init = false;
        private int _PlatName;
        private bool PlatBtnFlagLast = false;
        private int ClickCount = 0;
        private DateTime BtnStartdt = DateTime.Now;
        private SystemParam _CurrSysPa;
        private IZMSeries masterMotion;
        private PlatState _CurrPlatSatus;
        private int MoErr = 0;
        private PlatPos _CurrPlatPos;

        private SystemIO _systemIO;
        /// <summary>
        /// 是否启动运行
        /// </summary>
        private bool _isStart = false;
        public event CroppingPlatEventHandler.RecvIntDataEventHandler RecvEvent;
        private bool _pause = false;
        private bool _emerg = false;
        private ManualResetEvent pauseEvent = new ManualResetEvent(false);
        protected string _moduleName = "CutTask";
        /// <summary>
        /// 任务状态
        /// </summary>
        protected TaskState _state = TaskState.IDEL;
        /// <summary>
        /// 停止
        /// </summary>
        protected bool _stop = false;
        protected bool _forceStop = false;
        private bool _isUse = false;

        /// <summary>
        /// 盖板是否处于运行状态
        /// </summary>
        public bool CoverPlateState
        {
            get 
            {
                if (!_CurrSysPa.CoverPlate) return false;
                return _isUse; 
            }
            set
            {
                _isUse = value;
            }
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
        /// 平台轴参数
        /// </summary>     
        public Platform DevParameter
        {
            get
            {
                return _DevParameter;
            }
            set
            {
                _DevParameter = value;
            }
        }

        /// <summary>
        /// 平台状态
        /// </summary>     
        public PlatState CurrPlatSatus
        {
            get
            {
                return _CurrPlatSatus;
            }
            set
            {
                _CurrPlatSatus = value;
            }
        }

        /// <summary>
        /// 平台位置
        /// </summary>     
        public PlatPos CurrPlatPos
        {
            get
            {
                return _CurrPlatPos;
            }
            set
            {
                _CurrPlatPos = value;
            }
        }

        /// <summary>
        /// 平台名称
        /// </summary>     
        public int PlatName
        {
            get
            {
                return _PlatName;
            }
            set
            {
                _PlatName = value;
            }
        }

        /// <summary>
        /// 全局参数
        /// </summary>     
        public SystemParam CurrSysPa
        {
            get
            {
                return _CurrSysPa;
            }
            set
            {
                _CurrSysPa = value;
            }
        }

       


        /// <summary>
        /// 是否初始化完成
        /// </summary>     
        public bool init
        {
            get { return _init; }
            set { _init = value; }

        }

        #endregion

        /// <summary>
        /// 切割模形文档路径
        /// </summary>     
        public void SetDocPath(string filepath)
        {
            CroppingFilePath = filepath;
        }


        /// <summary>
        /// 平台初始化
        /// </summary>     
        public void Init(Platform devprar, SystemParam sp, SystemIO io, IZMSeries zm)
        {
            _DevParameter = devprar;
            if (PlatName == 1)
            {
                _DevParameter.ioIn.INopen1 = io.Input.CoverOpen.index;
                _DevParameter.ioIn.INopen2 = io.Input.CoverOpen.index;
                _DevParameter.ioIn.INdown1 = io.Input.CoverDown.index;
                _DevParameter.ioIn.INdown2 = io.Input.CoverDown.index;
                _DevParameter.ioIn.INclose1 = io.Input.CoverClose.index;
                _DevParameter.ioIn.INclose2 = io.Input.CoverClose.index;
                _DevParameter.ioIn.INup1 = io.Input.CoverUp.index;
                _DevParameter.ioIn.INup2 = io.Input.CoverUp.index;
                if(io.Input.FixCylDnPos1!=null)
                _DevParameter.ioIn.INFixCylDn1 = io.Input.FixCylDnPos1.index;
                if (io.Input.FixCylDnPos2 != null)
                    _DevParameter.ioIn.INFixCylDn2 = io.Input.FixCylDnPos2.index;

            }
            else
            {
                _DevParameter.ioIn.INopen1 = io.Input.CoverOpen2.index;
                _DevParameter.ioIn.INopen2 = io.Input.CoverOpen2.index;
                _DevParameter.ioIn.INdown1 = io.Input.CoverDown2.index;
                _DevParameter.ioIn.INdown2 = io.Input.CoverDown2.index;
                _DevParameter.ioIn.INclose1 = io.Input.CoverClose2.index;
                _DevParameter.ioIn.INclose2 = io.Input.CoverClose2.index;
                _DevParameter.ioIn.INup1 = io.Input.CoverUp2.index;
                _DevParameter.ioIn.INup2 = io.Input.CoverUp2.index;
                if (io.Input.FixCylDnPos2 != null)
                    _DevParameter.ioIn.INFixCylDn2 = io.Input.FixCylDnPos2.index;
                if (io.Input.FixCylDnPos1 != null)
                    _DevParameter.ioIn.INFixCylDn1 = io.Input.FixCylDnPos1.index;
            }

            CurrSysPa = sp;
            masterMotion = zm;
            _systemIO = io;
            SetEnable(true);
            InitializationGeneralAxisParameter(1, ref MoErr);
            //CurrCut = cutter;
            init = true;
        }



        #region 启动、停止、暂停、急停
        /// <summary>
        /// 启动
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool Start(ref int err)
        {
            _isStart = true;
            _forceStop = false;
            _emerg = false;
            _stop = false;
            _pause = false;
            pauseEvent.Set();
            //这里要改
            //if (_CurrSysPa.DustModel == DustType.DOWN_DOUBLE)
            //{
            //    if (_systemIO.Output.PressureClose.enable)
            //    {
            //        masterMotion.SetOutput(_systemIO.Output.PressureClose.index, 0, ref err);
            //    }
            //    if (PlatName == 1)
            //    {

            //        if (_systemIO.Output.DustClosed.enable)
            //        {
            //            masterMotion.SetOutput(_systemIO.Output.DustClosed.index, 0, ref err);
            //        }
            //    }
            //    else
            //    {
            //        if (_systemIO.Output.DustClosed2.enable)
            //        {
            //            masterMotion.SetOutput(_systemIO.Output.DustClosed2.index, 0, ref err);
            //        }

            //    }
            //}
            return true;
        }
        /// <summary>
        /// 停止
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool Stop(ref int err)
        {
            _isStart = false;
            _stop = true;
            //这里要改
            //if (_CurrSysPa.DustModel == DustType.DOWN_DOUBLE)
            //{
            //    if (_systemIO.Output.PressureClose.enable)
            //    {
            //        masterMotion.SetOutput(_systemIO.Output.PressureClose.index, 0, ref err);
            //    }
            //    if (PlatName == 1)
            //    {

            //        if (_systemIO.Output.DustClosed.enable)
            //        {
            //            masterMotion.SetOutput(_systemIO.Output.DustClosed.index, 0, ref err);
            //        }
            //    }
            //    else
            //    {
            //        if (_systemIO.Output.DustClosed2.enable)
            //        {
            //            masterMotion.SetOutput(_systemIO.Output.DustClosed2.index, 0, ref err);
            //        }

            //    }
            //}
            return true;
        }
        public virtual bool ForceStop(ref int err)
        {
            _forceStop = true;
            _stop = true;
            _isStart = false;
            _pause = false;
            pauseEvent.Set();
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
                _pause = false;
                pauseEvent.Set();
            }
            else
            {
                _stop = true;
                _isStart = false;
                _emerg = false;
            }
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
            if (!_isStart)
            {
                if (_CurrSysPa.EnableFixUpDnCylinder)
                    ret= CoverDownTask(ref err);
                else
                ret = CoverUpTask(ref err); //这个之前的方式，统一改成DOWN?
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (_CurrSysPa.EnableFixUpDnCylinder)
                    ret = WaitCoverDownTask(ref err);
                else
                    ret = WaitCoverUpTask(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = CoverCloseTask(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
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
            if (!_isStart)
            {
                ret = WaitCoverCloseTask(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = CoverDownTask(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            return ret;
        }

        /// <summary>
        /// 模块回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool ModuleHome(ref int err)
        {
            bool ret = true;
            err = 0;
            if (!_isStart)
            {          
                ret = WaitCoverDownTask(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
            ret = YAxisHomeFun(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            return ret;
        }

        public virtual bool ModuleHomeWait(ref int err)
        {
            bool ret = true;
            err = 0;
            ret = YAxisHomeWait(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }


            return ret;
        }
        #endregion

        #region 运动到待机位

        /// <summary>
        /// 模块回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool ModuleSafe(ref int err)
        {
            bool ret = true;
            err = 0;
            ret = MoveYToSafeby(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            if (_CurrSysPa.CoverPlate)
            {
                ret = CoverUpTask(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }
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
            ret = WaitYToSafeby(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            if (_CurrSysPa.EnableFixUpDnCylinder)
            {
                ret = FixCylUp(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            }
            else if (_CurrSysPa.CoverPlate)
            {
                ret = WaitCoverUpTask(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = CoverOpenTask(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = WaitCoverOpenTask(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }

            CurrPlatPos = PlatPos.SafePos;
            CurrPlatSatus = PlatState.Idel;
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
            bool ret = true;
            float pos = 0;
            err = 0;
            if (PlatName == 1)
            {
                pos = CurrSysPa.SafeLocationY1;
            }
            else
            {
                pos = CurrSysPa.SafeLocationY2;
            }

            ret = masterMotion.Move(_DevParameter.AxisIndex, pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            return ret;
        }

        /// <summary>
        /// 等待切割X轴移动到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool WaitYToSafeby(ref int err)
        {
            bool ret = true;
            float pos = 0;
            err = 0;
            if (PlatName == 1)
            {
                pos = CurrSysPa.SafeLocationY1;
            }
            else
            {
                pos = CurrSysPa.SafeLocationY2;
            }

            ret = masterMotion.WaitAxis(_DevParameter.AxisIndex, pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            return ret;
        }
        #endregion
        /// <summary>
        /// 平台轴使能
        /// </summary>     
        public void SetEnable(bool status)
        {
            uint pValue = 0;

            if (status == true)
                pValue = 1;
            else
                pValue = 0;
            MoErr = 0;
            masterMotion.SetOutput(_DevParameter.Axispara.Enable, pValue, ref MoErr);
        }

        /// <summary>
        /// 平台移动到安全位任务
        /// </summary>     
        public bool MoveToSafebyTask(ref int err)
        {
            MyLog.TLog(ThisFile, "MoveToSafeby", 0, "平台移动到安全位任务");
            _DevParameter.State = TaskState.WORK;
            float pos = 0;
            err = 0;
            bool ret;
            if (PlatName == 1)
            {
                if(!CurrSysPa.ManualMode)
                {
                    pos = _isStart ? CurrSysPa.OnLineSafePosY1 : CurrSysPa.SafeLocationY1;
                }
                else
                {
                    pos =  CurrSysPa.SafeLocationY1;
                }
            
            }
            else
            {
                if (!CurrSysPa.ManualMode)
                {
                    pos = _isStart ? CurrSysPa.OnLineSafePosY2 : CurrSysPa.SafeLocationY2;
                }
                else
                {
                    pos = CurrSysPa.SafeLocationY2;
                }
            }

            ret = masterMotion.Move(_DevParameter.AxisIndex, pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = masterMotion.WaitAxis(_DevParameter.AxisIndex, pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            Thread.Sleep(20);
            ret = FixCylUp(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            _CurrPlatPos = PlatPos.SafePos;
            _DevParameter.State = TaskState.STANDBY;
            MyLog.TLog(ThisFile, "MoveToSafeby", 0, "平台移动到安全位任务成功");
            return ret;
        ERR:
            MyLog.TLog(ThisFile, "MoveToSafeby", 0, "平台移动到安全位任务失败");
            _CurrPlatPos = PlatPos.Unknow;
            _DevParameter.State = TaskState.STANDBY;
            return ret;
        }

        /// <summary>
        /// 平台移动到安全位
        /// </summary>     
        public bool MoveToSafe(bool onLine, ref int err)
        {
            if (PlatName == 1)
                MyLog.TLog(ThisFile, "MoveToSafe", 0, "左平台移动到安全位");
            else
                MyLog.TLog(ThisFile, "MoveToSafe", 0, "右平台移动到安全位");
            _DevParameter.State = TaskState.WORK;
            float pos = 0;
            err = 0;
            bool ret;
            if (PlatName == 1)
            {
                if (onLine)
                {
                    pos = CurrSysPa.OnLineSafePosY1;
                }
                else
                {
                    pos = CurrSysPa.SafeLocationY1;
                }

            }
            else
            {
                if (onLine)
                {
                    pos =  CurrSysPa.OnLineSafePosY2;
                }
                else
                {
                    pos = CurrSysPa.SafeLocationY2;
                }
            }

            if (_CurrSysPa.EnableFixUpDnCylinder)
            {
                ret = FixCylDn(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            ret = masterMotion.Move(_DevParameter.AxisIndex, pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = masterMotion.WaitAxis(_DevParameter.AxisIndex, pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //关闭真空
            ret = VacuumClose(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            if (_CurrSysPa.EnableFixUpDnCylinder)
            {
                float pos1 = 0;
                ret = masterMotion.GetPosition(_DevParameter.AxisIndex, ref pos1, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (Math.Abs(pos - pos1) <= 0.1f)
                {
                    ret = FixCylUp(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    MyLog.ErrLog(" ERR:" + "平台移动到安全位失败"); 
                    goto ERR;
                }
                //return ret;
            }
            else
            {
                if (_CurrSysPa.CoverPlate)
                {
                    float pos1 = 0;
                    ret = masterMotion.GetPosition(_DevParameter.AxisIndex, ref pos1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    if (Math.Abs(pos - pos1) <= 0.1f)
                    {
                        if(_CurrSysPa.PlatAvoid && !CurrSysPa.ManualMode)
                        {
                            if(PlatName !=1)
                            {
                                ret = CoverUp(ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                                ret = CoverOpen(ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                        }
                        else
                        {
                            ret = CoverUp(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            ret = CoverOpen(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }

                    }
                    else
                    {
                       MyLog.ErrLog(" ERR:" + "平台移动到安全位失败"); 
                        goto ERR;
                    }
                }
            }


            _CurrPlatPos = PlatPos.SafePos;
            _DevParameter.State = TaskState.STANDBY;
            Thread.Sleep(20);
            ret = FixCylUp(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            MyLog.TLog(ThisFile, "MoveToSafe", 0, "平台移动到安全位成功");
            return ret;
        ERR:
            MyLog.TLog(ThisFile, "MoveToSafe", 0, "平台移动到安全位失败");
            _CurrPlatPos = PlatPos.Unknow;
            _DevParameter.State = TaskState.STANDBY;
            return ret;
        }

        /// <summary>
        /// 平台移动到换刀位任务
        /// </summary>     
        public bool MoveToChangeToolTask(ref int err)
        {
            MyLog.TLog(ThisFile, "MoveToChangeToolTask", 0, "平台移动到换刀位任务");
            DateTime sdt = DateTime.Now;
            float pos = 0;
            bool ret;
            err = 0;
            if (PlatName == 1)
            {
                pos = CurrSysPa.CutterDiscardPosY1;
            }
            else
            {
                pos = CurrSysPa.CutterDiscardPosY2;
            }
            _CurrPlatPos = PlatPos.ChangeToolPos;

            ret = masterMotion.Move(_DevParameter.AxisIndex, pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            ret = masterMotion.WaitAxis(_DevParameter.AxisIndex, pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            MyLog.TLog(ThisFile, "MoveToChangeTool", 0, "平台移动到换刀位任务成功");
            return ret;
        ERR:
            MyLog.TLog(ThisFile, "MoveToChangeTool", 0, "平台移动到换刀位任务失败");
            _CurrPlatPos = PlatPos.Unknow;
            return ret;
        }

        /// <summary>
        /// 平台移动到换刀位 
        /// </summary>     
        public bool MoveToChangeTool(ref int err)
        {
            MyLog.TLog(ThisFile, "MoveToChangeTool", 0, "平台移动到换刀位");
            _DevParameter.State = TaskState.WORK;
            float pos = 0;
            bool ret;
            err = 0;
            if (PlatName == 1)
            {
                pos = CurrSysPa.CutterDiscardPosY1;
            }
            else
            {
                pos = CurrSysPa.CutterDiscardPosY2;
            }

            if (_CurrSysPa.CoverPlate)
            {
                //ret = CoverUp(ref err);
                //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                ret = CoverClose(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                ret = CoverDown(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            ret = masterMotion.Move(_DevParameter.AxisIndex, pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = masterMotion.WaitAxis(_DevParameter.AxisIndex, pos,0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            MyLog.TLog(ThisFile, "MoveToChangeTool", 0, "平台移动到换刀位成功");
            _CurrPlatPos = PlatPos.ChangeToolPos;
            _DevParameter.State = TaskState.STANDBY;
            return ret;
        ERR:
            MyLog.TLog(ThisFile, "MoveToChangeTool", 0, "平台移动到换刀位失败");
            _CurrPlatPos = PlatPos.Unknow;
            _DevParameter.State = TaskState.STANDBY;
            return ret;
        }

        /// <summary>
        /// 平台移动到工作位任务,不处理盖板
        /// </summary> 
        public bool MoveToWorkTask(ref int err)
        {
            if (PlatName == 1)
                MyLog.TLog(ThisFile, "MoveToWorkTask", 0, "左平台移动到工作位任务,不处理盖板");
            else
                MyLog.TLog(ThisFile, "MoveToWorkTask", 0, "右平台移动到工作位任务,不处理盖板");
            float pos = 0;
            bool ret;
            err = 0;
            if (!FixCylDn(ref err))
            {
                ret = false;
                return ret;

            }
            if (PlatName == 1)
            {
                pos = CurrSysPa.LeftCuttingPosition;
            }
            else
            {
                pos = CurrSysPa.RightCuttingPosition;
            }
            _CurrPlatPos = PlatPos.Workpos;
            //20260625 再次确认下气缸下降信号
            //uint io = 0; ret = false;
            //if (_PlatName == 1 && (_systemIO.Input.FixCylDnPos1.enable == true))
            //{
            //    ret = masterMotion.GetInput(_DevParameter.ioIn.INFixCylDn1, ref io, ref err);
            //    if (!ret || io == 0)
            //    {
            //        MyLog.ErrLog(" ERR:" + err);
            //        goto ERR; 
            //    }
            //}
            //else if (_PlatName == 2 && (_systemIO.Input.FixCylDnPos2.enable == true))
            //{
            //    ret = masterMotion.GetInput(_DevParameter.ioIn.INFixCylDn2, ref io, ref err);
            //    if (!ret || io == 0)
            //    {
            //        MyLog.ErrLog(" ERR:" + err);
            //        goto ERR;
            //    }
            //}


            ret = masterMotion.Move(_DevParameter.AxisIndex, pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = masterMotion.WaitAxis(_DevParameter.AxisIndex, pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            MyLog.TLog(ThisFile, "MoveToWorkTask", 0, "平台移动到工作位任务,不处理盖板成功");
            _CurrPlatPos = PlatPos.Workpos;
            _DevParameter.State = TaskState.STANDBY;
            return ret;
        ERR:
            MyLog.TLog(ThisFile, "MoveToWorkTask", 0, "平台移动到工作位任务,不处理盖板失败");
            _CurrPlatPos = PlatPos.Unknow;
            _DevParameter.State = TaskState.STANDBY;
            return ret;
        }

        /// <summary>
        /// 平台移动到工作位
        /// </summary> 
        public bool MoveToWork(ref int err)
        {
            if (_PlatName == 1)
                MyLog.TLog(ThisFile, "MoveToWork", 0, "左平台移动到工作位");
            else
                MyLog.TLog(ThisFile, "MoveToWork", 0, "右平台移动到工作位");

            _DevParameter.State = TaskState.WORK;
            float pos = 0;
            bool ret;
            err = 0;
            if (!FixCylDn(ref err))
            {
                ret = false;
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            }
            if (PlatName == 1)
            {
                pos = CurrSysPa.LeftCuttingPosition;
            }
            else
            {
                pos = CurrSysPa.RightCuttingPosition;
            }
            //打开平台真空吸
            //if (_CurrSysPa.spindlesType == SpindlesType.Saw)
            //{
            //    if (PlatName == 1)
            //    {
            //        masterMotion.SetOutput(_systemIO.Output.LeftVacuumClose.index, 0, ref err);
            //        masterMotion.SetOutput(_systemIO.Output.LeftVacuumOpen.index, 1, ref err);
            //    }
            //    else if (PlatName == 2)
            //    {
            //        masterMotion.SetOutput(_systemIO.Output.RightVacuumClose.index, 0, ref err);
            //        masterMotion.SetOutput(_systemIO.Output.RightVacuumOpen.index, 1, ref err);
            //    }
            //    if (_CurrSysPa.CoverPlate)
            //    {
            //        ret = CoverUp(ref err);
            //        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //        ret = CoverOpen(ref err);
            //        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //    }


            //}
            //else
            //{
            //关闭真空
            ret = VacuumOpen(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            if (_CurrSysPa.CoverPlate)
                {
                    //ret = CoverUp(ref err);
                    //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    ret = CoverClose(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    ret = CoverDown(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            //}

            //DustCollectBogieSwitch(true);
            // 再次确认下气缸下降信号
            //uint io = 0; ret = false;
            //if (_PlatName == 1 && (_systemIO.Input.FixCylDnPos1.enable == true))
            //{
            //    ret = masterMotion.GetInput(_DevParameter.ioIn.INFixCylDn1, ref io, ref err);
            //    if (!ret || io == 0)
            //    {
            //        MyLog.ErrLog(" ERR:" + err);
            //        goto ERR;
            //    }
            //}
            //else if (_PlatName == 2 && (_systemIO.Input.FixCylDnPos2.enable == true))
            //{
            //    ret = masterMotion.GetInput(_DevParameter.ioIn.INFixCylDn2, ref io, ref err);
            //    if (!ret || io == 0)
            //    {
            //        MyLog.ErrLog(" ERR:" + err);
            //        goto ERR;
            //    }
            //}


            ret = masterMotion.Move(_DevParameter.AxisIndex, pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = masterMotion.WaitAxis(_DevParameter.AxisIndex, pos,0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            MyLog.TLog(ThisFile, "MoveToWork", 0, "平台移动到工作位成功");
            _CurrPlatPos = PlatPos.Workpos;
            _DevParameter.State = TaskState.STANDBY;
            //CurrPlatSatus = Seprays.Platform.PlatState.Run;
            return ret;
        ERR:
            MyLog.TLog(ThisFile, "MoveToWork", 0, "平台移动到工作位失败");
            _CurrPlatPos = PlatPos.Unknow;
            _DevParameter.State = TaskState.STANDBY;
            return ret;
        }

        /// <summary>
        /// 平台移动到工作位,不包含工作状态
        /// </summary> 
        public bool MoveToWorkNoState(ref int err)
        {
            MyLog.TLog(ThisFile, "MoveToWorkNoState", 0, "平台移动到工作位,不包含工作状态");
            _DevParameter.State = TaskState.WORK;
            float pos = 0;
            bool ret;
            err = 0;
            if (PlatName == 1)
            {
                pos = CurrSysPa.LeftCuttingPosition;
            }
            else
            {
                pos = CurrSysPa.RightCuttingPosition;
            }

            ret = VacuumOpen(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //上下定位气缸逻辑
            if (_CurrSysPa.EnableFixUpDnCylinder)
            {
                ret = FixCylDn(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else
            {
                if (_CurrSysPa.CoverPlate)
                {
                    ret = CoverClose(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    ret = CoverDown(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }

            ret = masterMotion.Move(_DevParameter.AxisIndex, pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = masterMotion.WaitAxis(_DevParameter.AxisIndex, pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            MyLog.TLog(ThisFile, "MoveToWorkNoState", 0, "平台移动到工作位,不包含工作状态成功");
            _DevParameter.State = TaskState.STANDBY;
            return ret;
        ERR:
            MyLog.TLog(ThisFile, "MoveToWorkNoState", 0, "平台移动到工作位,不包含工作状态失败");
            _DevParameter.State = TaskState.STANDBY;
            return ret;
        }

        /// <summary>
        /// 平台移动到直径检测位任务
        /// </summary> 
        public bool MoveToDiamTask(ref int err)
        {
            MyLog.TLog(ThisFile, "MoveToDiamTask", 0, "平台移动到直径检测位任务");
            float pos = 0;
            bool ret;
            err = 0;
            if (PlatName == 1)
            {
                pos = CurrSysPa.DiameterTestStartPosY1;
            }
            else
            {
                pos = CurrSysPa.DiameterTestStartPosY2;
            }
            _CurrPlatPos = PlatPos.ChangeToolPos;

            ret = masterMotion.Move(_DevParameter.AxisIndex, pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            ret = masterMotion.WaitAxis(_DevParameter.AxisIndex, pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            MyLog.TLog(ThisFile, "MoveToDiamTask", 0, "平台移动到直径检测位任务成功");
            return ret;
        ERR:
            MyLog.TLog(ThisFile, "MoveToDiamTask", 0, "平台移动到直径检测位任务失败");
            return ret;
        }
        /// <summary>
        /// 平台移动到直径检测位
        /// </summary> 
        public bool MoveToDiam(ref int err)
        {
            MyLog.TLog(ThisFile, "MoveToDiam", 0, "平台移动到直径检测位");
            _DevParameter.State = TaskState.WORK;
            float pos = 0;
            bool ret;
            err = 0;
            if (PlatName == 1)
            {
                pos = CurrSysPa.DiameterTestStartPosY1;
            }
            else
            {
                pos = CurrSysPa.DiameterTestStartPosY2;
            }

            if (_CurrSysPa.CoverPlate)
            {
                ret = CoverClose(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                ret = CoverDown(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            ret = masterMotion.Move(_DevParameter.AxisIndex, pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = masterMotion.WaitAxis(_DevParameter.AxisIndex, pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            MyLog.TLog(ThisFile, "MoveToDiam", 0, "平台移动到直径检测位成功");
            _CurrPlatPos = PlatPos.ChangeToolPos;
            _DevParameter.State = TaskState.STANDBY;
            return ret;
        ERR:
            MyLog.TLog(ThisFile, "MoveToDiam", 0, "平台移动到直径检测位失败");
            _CurrPlatPos = PlatPos.Unknow;
            _DevParameter.State = TaskState.STANDBY;
            return ret;
        }

        /// <summary>
        /// 打开真空
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool VacuumOpen(ref int err)
        {
            if (_CurrSysPa.TestMode) return true;
            bool ret = true;
            if (PlatName == 1)
            {
                if (_systemIO.Output.LeftVacuumClose.enable)
                {
                    ret = masterMotion.SetOutput(_systemIO.Output.LeftVacuumClose.index, 0, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (_systemIO.Output.LeftVacuumOpen.enable)
                {
                    masterMotion.SetOutput(_systemIO.Output.LeftVacuumOpen.index, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            else if (PlatName == 2)
            {
                if (_systemIO.Output.RightVacuumClose.enable)
                {
                    ret = masterMotion.SetOutput(_systemIO.Output.RightVacuumClose.index, 0, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (_systemIO.Output.RightVacuumOpen.enable)
                {
                    ret = masterMotion.SetOutput(_systemIO.Output.RightVacuumOpen.index, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            return true;
        }

        /// <summary>
        /// 关闭真空
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool VacuumClose(ref int err)
        {
            if (_CurrSysPa.TestMode) return true;
            bool ret = true;
            if (PlatName == 1)
            {
                if (_systemIO.Output.LeftVacuumClose.enable)
                {
                   ret =  masterMotion.SetOutput(_systemIO.Output.LeftVacuumClose.index, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (_systemIO.Output.LeftVacuumClose.enable)
                {
                    masterMotion.SetOutput(_systemIO.Output.LeftVacuumOpen.index, 0, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                Thread.Sleep(_CurrSysPa.PlatVacuumCloseTime * 100);
                if (_systemIO.Output.LeftVacuumClose.enable)
                {
                    masterMotion.SetOutput(_systemIO.Output.LeftVacuumClose.index, 0, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (_systemIO.Output.LeftVacuumClose.enable)
                {
                    masterMotion.SetOutput(_systemIO.Output.LeftVacuumOpen.index, 0, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            else if (PlatName == 2)
            {
                if (_systemIO.Output.RightVacuumClose.enable)
                {
                    masterMotion.SetOutput(_systemIO.Output.RightVacuumClose.index, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (_systemIO.Output.RightVacuumOpen.enable)
                {
                    masterMotion.SetOutput(_systemIO.Output.RightVacuumOpen.index, 0, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                Thread.Sleep(_CurrSysPa.PlatVacuumCloseTime * 100);
                if (_systemIO.Output.RightVacuumClose.enable)
                {
                    masterMotion.SetOutput(_systemIO.Output.RightVacuumClose.index, 0, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (_systemIO.Output.RightVacuumOpen.enable)
                {
                    masterMotion.SetOutput(_systemIO.Output.RightVacuumOpen.index, 0, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            return true;
        }

        /// <summary>
        /// 盖板上升
        /// </summary>
        /// <returns></returns>
        public bool CoverUp(ref int err)
        {
            uint io = 0;
            err = 0;
             bool ret = false;
            int nAxis = _CurrSysPa.iAxisY1;
            float pos = 0;

            if (_CurrSysPa.EnableFixUpDnCylinder)
            {

                ret = FixCylUp(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                return ret;

            }
            if (!_CurrSysPa.CoverPlate) return true;
            if (_PlatName == 1)
            {
                if (_systemIO.Input.CoverUp.enable == false)
                    return true;
                //nAxis = _CurrSysPa.iAxisY1;
                //ret = masterMotion.GetPosition(nAxis, ref pos, ref err);
                //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                //if (pos > _CurrSysPa.LeftCoverSafePos)
                //{
                //    err = (int)SystemErr.Err_Platform_CoverUp_Failed;
                //    MyLog.ErrLog(" ERR:" + err);
                //    goto ERR;
                //}
            }
            else if(_PlatName == 2)
            {
                if (_systemIO.Input.CoverUp2.enable == false)
                    return true;
                //nAxis = _CurrSysPa.iAxisY2;
                //ret = masterMotion.GetPosition(nAxis, ref pos, ref err);
                //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                //if (pos > _CurrSysPa.RightCoverSafePos)
                //{
                //    err = (int)SystemErr.Err_Platform_CoverUp_Failed;
                //    MyLog.ErrLog(" ERR:" + err);
                //    goto ERR;
                //}
            }
            MyLog.TLog(ThisFile, "CoverUp", 0, "盖板上升");
           CoverPlateState = true;
           
            //先判断当前IO状态
             ret = masterMotion.GetInput(_DevParameter.ioIn.INup1, ref io, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            if (io == 1)
            {
                //是想要的状态直接处理相应逻辑
                CoverPlateState = false;
                _DevParameter.ioSet.Isup1 = true;
                MyLog.TLog(ThisFile, "CoverUp", 0, "盖板上升成功");
                return ret;
            }
            ////盖板下降 要判定当前盖板是否处于关闭状态
            //ret = masterMotion.GetInput(_DevParameter.ioIn.INclose1, ref io, ref err);
            //if (!ret)
            //{
            //    goto ERR;
            //}
            //if (io == 0)
            //{
            //    CoverPlateState = false;
            //    _DevParameter.ioSet.Isup1 = true;
            //    _DevParameter.ioSet.Isclose1 = false;
            //    err = (int)SystemErr.Err_Platform_CoverClose_Failed;
            //    return ret;
            //}
        START:
            //打开相应的输出逻辑
            ret = masterMotion.SetOutput(_DevParameter.ioSet.down, 0, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = masterMotion.SetOutput(_DevParameter.ioSet.up, 1, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //检测气缸是否到位 因为涉及到暂停逻辑 所以需要根据次数循环加 Thread.Sleep(6) 来控制气缸超时
            io = 0;
            for (int i = 0; i < 500; i++)
            {
                //判断是否有暂停信号
                if (_pause)
                {
                    //暂停全部置0 会停下来 需确认当前硬件气缸结构支持当前功能
                    ret = masterMotion.SetOutput(_DevParameter.ioSet.down, 0, ref err);
                    ret = masterMotion.SetOutput(_DevParameter.ioSet.up, 0, ref err);
                    //阻塞
                    pauseEvent.WaitOne();
                    goto START;
                }
                if (_emerg)
                {
                    //急停直接退出
                    ret = masterMotion.SetOutput(_DevParameter.ioSet.down, 0, ref err);
                    ret = masterMotion.SetOutput(_DevParameter.ioSet.up, 0, ref err);
                    goto ERR;
                }
                ret = masterMotion.GetInput(_DevParameter.ioIn.INup1, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (io == 1) break;

                Thread.Sleep(10);
            }
            if (ret)
            {
                if (io == 0)
                {
                    ret = false;
                    err = (int)SystemErr.Err_Platform_CoverUp_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    goto ERR;
                }
            }
            MyLog.TLog(ThisFile, "CoverUp", 0, "盖板上升成功");
            _DevParameter.ioSet.Isup1 = true;
            CoverPlateState = false;
            return ret;
        ERR:
            MyLog.TLog(ThisFile, "CoverUp", 0, "盖板上升失败");
            CoverPlateState = false;
            ret = false;
            return ret;
        }

        /// <summary>
        /// 盖板下降
        /// </summary>
        /// <returns></returns>
        public bool CoverDown(ref int err)
        {
            uint io = 0;
            err = 0;
            bool ret = true;

            if (_CurrSysPa.EnableFixUpDnCylinder)
            {
                ret = FixCylDn(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                return ret;
            }
            else
            {
                if (!_CurrSysPa.CoverPlate) return true;

                if (_PlatName == 1)
                {
                    if (_systemIO.Input.CoverDown.enable == false)
                        return true;
                }
                else if (_PlatName == 2)
                {
                    if (_systemIO.Input.CoverDown2.enable == false)
                        return true;
                }
                MyLog.TLog(ThisFile, "CoverDown", 0, "盖板下降");
                CoverPlateState = true;

                ret = masterMotion.GetInput(_DevParameter.ioIn.INdown1, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (io == 1)
                {
                    CoverPlateState = false;
                    _DevParameter.ioSet.Isdown1 = true;
                    MyLog.TLog(ThisFile, "CoverDown", 0, "盖板下降成功");
                    return ret;
                }
                //盖板下降 要判定当前盖板是否处于关闭状态
                ret = masterMotion.GetInput(_DevParameter.ioIn.INclose1, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (io == 0)
                {
                    CoverPlateState = false;
                    _DevParameter.ioSet.Isup1 = true;
                    _DevParameter.ioSet.Isclose1 = false;
                    err = (int)SystemErr.Err_Platform_CoverClose_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    goto ERR;
                }

                START:
                io = 0;
                if (_CurrSysPa.spindlesType != SpindlesType.Saw)
                {
                    //判定盖板是否处于打开状态 如果是打开状态则不允许下降
                    ret = masterMotion.GetInput(_DevParameter.ioIn.INopen1, ref io, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    else
                    {
                        if (io == 1)
                        {
                            MyLog.ErrLog(" ERR:" + "盖板打开IO=1");
                            goto ERR;
                        }
                    }
                }
                ret = masterMotion.SetOutput(_DevParameter.ioSet.up, 0, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = masterMotion.SetOutput(_DevParameter.ioSet.down, 1, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                //检测气缸是否到位
                io = 0;
                for (int i = 0; i < 500; i++)
                {
                    if (_pause)
                    {
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.up, 0, ref err);

                        ret = masterMotion.SetOutput(_DevParameter.ioSet.down, 0, ref err);

                        //阻塞
                        pauseEvent.WaitOne();
                        goto START;
                    }
                    if (_emerg)
                    {
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.up, 0, ref err);

                        ret = masterMotion.SetOutput(_DevParameter.ioSet.down, 0, ref err);

                        goto ERR;
                    }

                    ret = masterMotion.GetInput(_DevParameter.ioIn.INdown1, ref io, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    if (io == 1) break;
                    Thread.Sleep(10);
                }

                if (ret)
                {
                    if (io == 0)
                    {
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.up, 1, ref err);
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.down, 0, ref err);
                        err = (int)SystemErr.Err_Platform_CoverDown_Failed;
                         MyLog.ErrLog(" ERR:" + err);
                        goto ERR;
                    }
                }
                MyLog.TLog(ThisFile, "CoverDown", 0, "盖板下降成功");
                _DevParameter.ioSet.Isdown1 = true;
                CoverPlateState = false;
                return ret;
            }

        ERR:
            MyLog.TLog(ThisFile, "CoverDown", 0, "盖板下降失败");
            CoverPlateState = false;
            ret = false;
            return ret;
        }

        /// <summary>
        /// 治具气缸上
        /// </summary>
        /// <returns></returns>
        public bool FixCylUp(ref int err)
        {
          
            if (!_CurrSysPa.EnableFixUpDnCylinder) return true;
            if (_PlatName == 1)
            {
                if (_systemIO.Input.FixCylDnPos1.enable == false)
                    return true;

            }
            else if (_PlatName == 2)
            {
                if (_systemIO.Input.FixCylDnPos2.enable == false)
                    return true;
            }
            MyLog.TLog(ThisFile, "fixCylUp", 0, "执行治具气缸上任务");
            uint io = 0;
            float pos = 0;

            err = 0; bool ret = false;
            masterMotion.GetPosition(_DevParameter.AxisIndex,ref pos ,ref err);
            //必须在安全位才能升起来
            if (_PlatName ==1)
            {
                if (pos >_CurrSysPa.LeftCoverSafePos)
                {
                    err = (int)SystemErr.Err_FixLeftCylDNCheck_Alarm;
                     MyLog.ErrLog(" ERR:" + err); 
                    goto ERR;
                }
            }
            else if (_PlatName == 2)
            {
                if (pos > _CurrSysPa.RightCoverSafePos)
                {
                    err = (int)SystemErr.Err_FixRightCylDNCheck_Alarm;
                    MyLog.ErrLog(" ERR:" + err);
                    goto ERR;
                }
            }
            
            START:
      
            ret = masterMotion.SetOutput(_DevParameter.ioSet.fixUp, 1, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //ret = masterMotion.SetOutput(_DevParameter.ioSet.close, 1, ref err);
            //if (!ret)
            //{
            //    goto ERR;
            //}

            //检测气缸是否到位

            io = 1; //上下气缸是一个感应器，这里就是判断为0
            for (int i = 0; i < 1000; i++)
            {
                if (_pause)
                {
                    ret = masterMotion.SetOutput(_DevParameter.ioSet.fixUp, 0, ref err);
                    //ret = masterMotion.SetOutput(_DevParameter.ioSet.close, 0, ref err);

                    //阻塞
                    pauseEvent.WaitOne();
                    goto START;
                }
                if (_emerg)
                {
                    ret = masterMotion.SetOutput(_DevParameter.ioSet.fixUp, 0, ref err);


                    goto ERR;
                }
                if(_PlatName == 1)
                ret = masterMotion.GetInput(_DevParameter.ioIn.INFixCylDn1, ref io, ref err);
                else
                    ret = masterMotion.GetInput(_DevParameter.ioIn.INFixCylDn2, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (io == 0) break;
                Thread.Sleep(4);
            }

            if (ret)
            {
                if (io == 1)
                {
                    ret = false;
                    if (_PlatName == 1)
                        err = (int)SystemErr.Err_FixLeftCylDNCheck_Alarm;
                    else if (_PlatName == 2)
                        err = (int)SystemErr.Err_FixRightCylDNCheck_Alarm;
                   MyLog.ErrLog(" ERR:" + err); 
                    goto ERR;
                }
            }
            _DevParameter.ioSet.IsFixup1 = true;
            if (_PlatName == 1)
            {
                MyLog.TLog(ThisFile, "fixCylUp", 0, "执行左治具气缸上任务成功");
                return ret;
            }
            else
            {
                MyLog.TLog(ThisFile, "fixCylUp", 0, "执行右治具气缸上任务成功");
                return ret;

            }
        ERR:
            if (_PlatName == 1)
            {
                MyLog.TLog(ThisFile, "fixCylUp", 0, "执行左治具气缸上任务失败");
            }
          else
            {
                MyLog.TLog(ThisFile, "fixCylUp", 0, "执行右治具气缸上任务失败");
            }
                ret = false;
                _DevParameter.ioSet.IsFixup1 = false;
                return ret;
            
        
        }

        /// <summary>
        /// 治具气缸下
        /// </summary>
        /// <returns></returns>
        public bool FixCylDn(ref int err)
        {
        
            if (!_CurrSysPa.EnableFixUpDnCylinder) return true;
            if (_PlatName == 1)
            {
                if (_systemIO.Input.FixCylDnPos1.enable == false)
                    return true;
            }
            else if (_PlatName == 2)
            {
                if (_systemIO.Input.FixCylDnPos2.enable == false)
                    return true;
            }
            bool ret = false;
            MyLog.TLog(ThisFile, "fixCylDn", 0, "执行治具气缸下任务");
            ret = masterMotion.SetOutput(_DevParameter.ioSet.fixDown, 0, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            uint io = 0;

            CoverPlateState = true;
            err = 0;
            //判断是否已经处于关闭状态
            if (_PlatName == 1)
                ret = masterMotion.GetInput(_DevParameter.ioIn.INFixCylDn1, ref io, ref err);
            else if (_PlatName == 2)
                ret = masterMotion.GetInput(_DevParameter.ioIn.INFixCylDn2, ref io, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            if (io == 1)
            {
                if (_PlatName == 1)
                    MyLog.TLog(ThisFile, "fixCylUp", 0, "执行左治具气缸下任务成功");
                else
                    MyLog.TLog(ThisFile, "fixCylUp", 0, "执行右治具气缸下任务成功");
                _DevParameter.ioSet.IsFixDn1 = true;
                return ret;
            }


        START:
            ret = masterMotion.SetOutput(_DevParameter.ioSet.fixDown, 0, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //检测气缸是否到位
            io = 0;
            for (int i = 0; i < 1000; i++)
            {
                if (_pause)
                {
                    ret = masterMotion.SetOutput(_DevParameter.ioSet.fixDown, 0, ref err);
                    //阻塞
                    pauseEvent.WaitOne();
                    goto START;
                }
                if (_emerg)
                {
                    ret = masterMotion.SetOutput(_DevParameter.ioSet.fixDown, 0, ref err);
                    goto ERR;
                }
                if (_PlatName == 1)
                    ret = masterMotion.GetInput(_DevParameter.ioIn.INFixCylDn1, ref io, ref err);
                else if (_PlatName == 2)
                    ret = masterMotion.GetInput(_DevParameter.ioIn.INFixCylDn2, ref io, ref err);

                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (io == 1) break;
                Thread.Sleep(4);
            }

            if (ret)
            {
                if (io == 0)
                {
                    ret = false;
                    if (_PlatName == 1)
                    {
                        err = (int)SystemErr.Err_FixLeftCylDNCheck_Alarm;
                    }
                    else if (_PlatName == 2)
                    {
                        err = (int)SystemErr.Err_FixRightCylDNCheck_Alarm;
                    }
                    MyLog.ErrLog(" ERR:" + err); 
                    goto ERR;

                }
            }
            _DevParameter.ioSet.IsFixDn1 = true;
            if (_PlatName == 1)
                MyLog.TLog(ThisFile, "fixCylDn", 0, "执行左治具气缸下任务成功");
            else
                MyLog.TLog(ThisFile, "fixCylDn", 0, "执行右治具气缸下任务成功");
            return ret;
        ERR:
            if (_PlatName == 1)
                MyLog.TLog(ThisFile, "fixCylDn", 0, "执行左治具气缸下任务失败");
           else
                MyLog.TLog(ThisFile, "fixCylDn", 0, "执行右治具气缸下任务失败");
            _DevParameter.ioSet.IsFixDn1 = false;
            ret = false;
            return ret;
        }

        /// <summary>
        /// 盖板关闭
        /// </summary>
        /// <returns></returns>
        public bool CoverClose(ref int err)
        {
           
            bool ret = true;
            if (_CurrSysPa.EnableFixUpDnCylinder)
            {
                return true;
            }
            else
            {
                if (!_CurrSysPa.CoverPlate) return true;
                if (_PlatName == 1)
                {
                    if (_systemIO.Input.CoverClose.enable == false)
                        return true;
                }
                else if (_PlatName == 2)
                {
                    if (_systemIO.Input.CoverClose2.enable == false)
                        return true;
                }
                MyLog.TLog(ThisFile, "CoverClose", 0, "盖板关闭");
                uint io = 0;
                CoverPlateState = true;
                err = 0;
                //判断是否已经处于关闭状态
                ret = masterMotion.GetInput(_DevParameter.ioIn.INclose1, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                if (io == 1)
                {
                    CoverPlateState = false;
                    _DevParameter.ioSet.Isclose1 = true;
                    MyLog.TLog(ThisFile, "CoverClose", 0, "盖板关闭成功");
                    return ret;
                }
                //盖板打开 要判定当前盖板是否处于上升状态
                ret = masterMotion.GetInput(_DevParameter.ioIn.INup1, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (io == 0)
                {
                    CoverPlateState = false;
                    _DevParameter.ioSet.Isup1 = false;
                    _DevParameter.ioSet.Isopen1 = false;
                    err = (int)SystemErr.Err_Platform_CoverUp_Failed;
                    MyLog.ErrLog(" ERR:" + err); 
                    goto ERR;
                }

            START:
                ret = masterMotion.SetOutput(_DevParameter.ioSet.open, 0, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                ret = masterMotion.SetOutput(_DevParameter.ioSet.close, 1, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                //检测气缸是否到位

                io = 0;
                for (int i = 0; i < 1000; i++)
                {
                    if (_pause)
                    {
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.open, 0, ref err);
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.close, 0, ref err);

                        //阻塞
                        pauseEvent.WaitOne();
                        goto START;
                    }
                    if (_emerg)
                    {
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.open, 0, ref err);
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.close, 0, ref err);

                        goto ERR;
                    }
                    ret = masterMotion.GetInput(_DevParameter.ioIn.INclose1, ref io, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    if (io == 1) break;
                    Thread.Sleep(10);
                }

                if (ret)
                {
                    if (io == 0)
                    {
                        ret = false;
                        err = (int)SystemErr.Err_Platform_CoverClose_Failed;
                        MyLog.ErrLog(" ERR:" + err);
                        goto ERR;
                    }
                }
                _DevParameter.ioSet.Isclose1 = true;
                CoverPlateState = false;
                MyLog.TLog(ThisFile, "CoverClose", 0, "盖板关闭成功");
                return ret;
            }
        ERR:
            MyLog.TLog(ThisFile, "CoverClose", 0, "盖板关闭失败");
            CoverPlateState = false;
            ret = false;
            return ret;
        }

        /// <summary>
        /// 盖板打开
        /// </summary>
        /// <returns></returns>
        public bool CoverOpen(ref int err)
        {

           
            bool ret = false;
            int nAxis = _CurrSysPa.iAxisY1;
            float pos = 0;
          


                if (_CurrSysPa.EnableFixUpDnCylinder)
            {
                return true;
            }
            else
            {
                if (!_CurrSysPa.CoverPlate) return true;
                if (_PlatName == 1)
                {
                    if (_systemIO.Input.CoverOpen.enable == false)
                        return true;
                     nAxis = _CurrSysPa.iAxisY1;
                    masterMotion.GetPosition(nAxis, ref pos, ref err);

                        if ( pos > _CurrSysPa.LeftCoverSafePos)
                        {
                            err = (int)SystemErr.Err_Platform_CoverOpen_Failed;
                            MyLog.ErrLog(" ERR:" + err);
                            goto ERR;

                        }

                    }


                 else if (_PlatName == 2)
                {
                    if (_systemIO.Input.CoverOpen2.enable == false)
                        return true;
                    nAxis = _CurrSysPa.iAxisY2;
                    masterMotion.GetPosition(nAxis, ref pos, ref err);

                    if (pos > _CurrSysPa.RightCoverSafePos)
                    {
                        err = (int)SystemErr.Err_Platform_CoverOpen_Failed;
                        MyLog.ErrLog(" ERR:" + err);
                        goto ERR;

                    }


                }
                MyLog.TLog(ThisFile, "CoverOpen", 0, "盖板打开");
                CoverPlateState = true;
                uint io = 0;
                err = 0;
                ret = masterMotion.GetInput(_DevParameter.ioIn.INopen1, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (io == 1)
                {
                    CoverPlateState = false;
                    _DevParameter.ioSet.Isopen1 = true;
                    MyLog.TLog(ThisFile, "CoverOpen", 0, "盖板打开成功");
                    return ret;
                }

                //盖板打开 要判定当前盖板是否处于上升状态
                ret = masterMotion.GetInput(_DevParameter.ioIn.INup1, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (io == 0)
                {
                    CoverPlateState = false;
                    _DevParameter.ioSet.Isup1 = false;
                    _DevParameter.ioSet.Isopen1 = false;
                    err = (int)SystemErr.Err_Platform_CoverUp_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    goto ERR;
                }

                io = 0;
                ret = masterMotion.GetInput(_DevParameter.ioIn.INdown1, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                else
                {
                    if (io == 1)
                    {
                        _DevParameter.ioSet.Isdown1 = true;
                        MyLog.ErrLog(" ERR:" + err);
                        goto ERR;
                    }
                }
            START:

                ret = masterMotion.SetOutput(_DevParameter.ioSet.close, 0, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                ret = masterMotion.SetOutput(_DevParameter.ioSet.open, 1, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                //检测气缸是否到位
                io = 0;
                for (int i = 0; i < 1000; i++)
                {
                    if (_pause)
                    {
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.close, 0, ref err);
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.open, 0, ref err);

                        //阻塞
                        pauseEvent.WaitOne();
                        goto START;
                    }
                    if (_emerg)
                    {
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.close, 0, ref err);
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.open, 0, ref err);

                        goto ERR;
                    }
                    ret = masterMotion.GetInput(_DevParameter.ioIn.INopen1, ref io, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    if (io == 1) break;
                    Thread.Sleep(10);
                }

                if (ret)
                {
                    if (io == 0)
                    {
                        ret = false;
                        err = (int)SystemErr.Err_Platform_CoverOpen_Failed;
                        MyLog.ErrLog(" ERR:" + err);
                        goto ERR;
                    }
                }
                MyLog.TLog(ThisFile, "CoverOpen", 0, "盖板打开任务成功");
                _DevParameter.ioSet.Isopen1 = true;
                CoverPlateState = false;

                return ret;
            }
        ERR:
            MyLog.TLog(ThisFile, "CoverOpen", 0, "盖板打开任务失败");
            CoverPlateState = false;
            ret = false;
            return ret;
        }

        /// <summary>
        /// 平台盖板是否打开
        /// </summary> 
        public bool IsOpen()
        {
            if (_CurrSysPa.EnableFixUpDnCylinder)
            {
                return true;
            }
            else
            {
                if (_PlatName == 1)
                {
                    if (_systemIO.Input.CoverOpen.enable == false)
                        return true;
                }
                else if (_PlatName == 2)
                {
                    if (_systemIO.Input.CoverOpen2.enable == false)
                        return true;
                }
                uint io = 0;
                int err = 0;
                bool ret = masterMotion.GetInput(_DevParameter.ioIn.INopen1, ref io, ref err);
                if (!ret)
                {
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                if (io == 1) return true;
                else return false;
            }
        }

        /// <summary>
        /// 平台盖板是否关闭
        /// </summary> 
        public bool IsClose()
        {
            if (_CurrSysPa.EnableFixUpDnCylinder)
            {
                return true;
            }
            else
            {
                if (_PlatName == 1)
                {
                    if (_systemIO.Input.CoverClose.enable == false)
                        return true;
                }
                else if (_PlatName == 2)
                {
                    if (_systemIO.Input.CoverClose2.enable == false)
                        return true;
                }
                int err = 0;
                uint io = 0;
                bool ret = masterMotion.GetInput(_DevParameter.ioIn.INclose1, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (io == 1) return true;
                else
                {
                    return false;
                }
            }
        }

        /// <summary>
        /// 平台盖板是否上升
        /// </summary> 
        public bool IsUp()
        {
            int err = 0;
            uint io = 0;
            bool ret = false;
            if (_CurrSysPa.EnableFixUpDnCylinder)
            {
                Thread.Sleep(100);
                ret = IsFixCylDown();
                return !ret;
            }
            else
            {
                if (_PlatName == 1)
                {
                    if (_systemIO.Input.CoverUp.enable == false)
                        return true;
                }
                else if (_PlatName == 2)
                {
                    if (_systemIO.Input.CoverUp2.enable == false)
                        return true;
                }

                ret = masterMotion.GetInput(_DevParameter.ioIn.INup1, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (io == 1) return true;
                else return false;
            }
        }

        /// <summary>
        /// 平台治具气缸是否降下
        /// </summary> 
        public bool IsFixCylDown()
        {
             if (_CurrSysPa.EnableFixUpDnCylinder)
            {
                if (_PlatName == 1)
                {
                    if (_systemIO.Input.FixCylDnPos1.enable == false)
                        return true;
                }
                else if (_PlatName == 2)
                {
                    if (_systemIO.Input.FixCylDnPos2.enable == false)
                        return true;
                }
                int err = 0;
                uint io = 0;
                bool ret = false;
                if (_PlatName == 1)
                    ret = masterMotion.GetInput(_DevParameter.ioIn.INFixCylDn1, ref io, ref err);
                else if (_PlatName == 2)
                    ret = masterMotion.GetInput(_DevParameter.ioIn.INFixCylDn2, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (io == 1) return true;
                else return false;
            }
            else
                return true;
        }
        /// <summary>
        /// 平台盖板是否下降
        /// </summary> 
        public bool IsDown()
        {
            if (_CurrSysPa.EnableFixUpDnCylinder)
            {
                return IsFixCylDown();
            }
            else
            {
                if (_PlatName == 1)
                {
                    if (_systemIO.Input.CoverDown.enable == false)
                        return true;
                }
                else if (_PlatName == 2)
                {
                    if (_systemIO.Input.CoverDown2.enable == false)
                        return true;
                }
                int err = 0;
                uint io = 0;
                bool ret = masterMotion.GetInput(_DevParameter.ioIn.INdown1, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (io == 1) return true;
                else return false;
            }
        }

        /// <summary>
        /// 清除平台按钮按压事件状态
        /// </summary>
        /// <returns></returns>
        public bool ClearPlatClickState()
        {
            ClickCount = 0;
            return true;
        }

        /// <summary>
        /// 平台进料按钮事件
        /// </summary> 
        public void PlatBtnEvent(bool PlatBtnFlag)
        {
            if (PlatBtnFlag == true && PlatBtnFlagLast == false)
            {
                ClickCount++;
                //if (ClickCount == 1)
                //{ 
                if ((_CurrPlatPos == PlatPos.SafePos || _CurrPlatPos == PlatPos.Unknow ))
                {
                    if (RecvEvent != null)
                    {
                        MyLog.TLog(ThisFile, "PlatBtnEvent", 0, "PlatClick");
                        new Thread(() =>
                        {
                            RecvEvent("PlatClick", PlatName);
                        }).Start();

                    }
                }
                else if (_CurrPlatPos == PlatPos.Workpos)
                {

                    //}
                    //else
                    //{   
                    //ClickCount = 0;
                    if (RecvEvent != null)
                    {
                        MyLog.TLog(ThisFile, "PlatBtnEvent", 0, "PlatDoubleClick");
                        new Thread(() =>
                        {
                            RecvEvent("PlatDoubleClick", PlatName);
                        }).Start();

                    }
                    //}
                }
            }
            PlatBtnFlagLast = PlatBtnFlag;
        }

        /// <summary>
        /// 平台轴参数设置
        /// </summary> 
        public bool InitializationGeneralAxisParameter(int InitType, ref int err)
        {
            //InitType = 1; 通用
            //InitType = 2; 复归
            int axisIndex = _DevParameter.Axispara.index;
            AxisParameter ap = _DevParameter.Axispara;
            err = 0;
            if (masterMotion.Opened)
            {
                if (InitType == 1)
                {
                    try
                    {
                        //masterMotion.SetAxisType(axisIndex, 1, ref err);
                        //masterMotion.SetAxisUnits(axisIndex, ap.units, ref err);
                        //masterMotion.SetLspeed(axisIndex, ap.lsSpeed, ref err);
                        //masterMotion.SetSpeed(axisIndex, ap.speed, ref err);
                        //masterMotion.SetAcc(axisIndex, ap.acc, ref err);
                        //masterMotion.SetDec(axisIndex, ap.dec, ref err);
                        //masterMotion.SetSramp(axisIndex, ap.sramp, ref err);
                        //masterMotion.SetFsLimit(axisIndex, ap.fsLimit, ref err);
                        //masterMotion.SetRsLimit(axisIndex, ap.rsLimit, ref err);
                        //masterMotion.SetDatumIn(axisIndex, ap.datumIn, ref err); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                        //masterMotion.SetFwdIn(axisIndex, ap.fwdIn, ref err);
                        //masterMotion.SetRevIn(axisIndex, ap.revIn, ref err);
                    }
                    catch
                    {
                        return false;
                    }
                }
                else if (InitType == 2)
                {
                    try
                    {
                        //masterMotion.SetAxisType(axisIndex, 1, ref err);
                        //masterMotion.SetAxisUnits(axisIndex, ap.home.units, ref err);
                        //masterMotion.SetLspeed(axisIndex, ap.home.lsSpeed, ref err);
                        //masterMotion.SetSpeed(axisIndex, ap.home.speed, ref err);
                        //masterMotion.SetAcc(axisIndex, ap.home.acc, ref err);
                        //masterMotion.SetDec(axisIndex, ap.home.dec, ref err);
                        //masterMotion.SetDatumIn(axisIndex, ap.datumIn, ref err); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                        //masterMotion.SetFwdIn(axisIndex, ap.fwdIn, ref err);
                        //masterMotion.SetRevIn(axisIndex, ap.revIn, ref err);
                    }
                    catch
                    {
                        return false;
                    }

                }
            }
            else
            {
                err = (int)MontionErr.Err_Motion_Not_Connected;
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            return true;
        }

        /// <summary>
        /// 平台轴复位
        /// </summary> 
        public bool HomeRun()
        {
            MyLog.TLog(ThisFile, "HomeRun", 0, "平台轴复位");
            DateTime sdt = DateTime.Now;
            AxisStatus axisS = new AxisStatus();
            if (CurrPlatSatus == PlatState.HomeRun || CurrPlatSatus == PlatState.Run)
            {
                MyLog.ErrLog(" ERR:" + CurrPlatSatus.ToString());
                return false;
            }
            CurrPlatSatus = Seprays.Platform.PlatState.HomeRun;
            if (InitializationGeneralAxisParameter(2, ref MoErr) == true)
            {
                masterMotion.Home(_DevParameter.AxisIndex, ref MoErr, _DevParameter.Axispara.home.homeMode);
                while (axisS.AtOrigin != true)
                {
                    if ((DateTime.Now - sdt).TotalMilliseconds > 15000)
                    {
                        MoErr = (int)MontionErr.Err_Motion_SetAxisHome_Failed;
                        CurrPlatSatus = PlatState.UnKnow;
                        MyLog.ErrLog(" ERR:" + MoErr);
                        return false;
                    }
                    masterMotion.GetStatus(_DevParameter.AxisIndex, ref axisS, ref MoErr);
                    Thread.Sleep(100);
                }
            }
            CurrPlatSatus = Seprays.Platform.PlatState.Idel;
            return true;
        }

        /// <summary>
        /// Y轴回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool YAxisHomeFun(ref int err)
        {
            MoErr = 0;
            if (!masterMotion.Home(DevParameter.AxisIndex, ref MoErr, DevParameter.Axispara.home.homeMode))
            {
                MyLog.ErrLog(" ERR:" + MoErr);
                return false;
            }

            return true;
        }

        public bool YAxisHomeWait(ref int err)
        {
            //DateTime sdt = DateTime.Now;
            //AxisStatus axisS = new AxisStatus();
            //err = 0;
            //masterMotion.GetStatus(DevParameter.AxisIndex, ref axisS, ref err);

            //while (axisS.AtOrigin != true)
            //{
            //    if ((DateTime.Now - sdt).TotalMilliseconds > 15000)
            //    {
            //        MoErr = (int)MontionErr.Err_Motion_SetAxisHome_Failed;
            //        CurrPlatSatus = PlatState.UnKnow;
            //        return false;
            //    }
            //    masterMotion.GetStatus(DevParameter.AxisIndex, ref axisS, ref err);
            //    Thread.Sleep(100);
            //}
            //return true;


            bool ret = true;
            ret = masterMotion.HomeWaitAxis(DevParameter.AxisIndex, ref err);
            if (!ret)
            {
                if (PlatName == 1)
                {
                    err = (int)SystemErr.Err_PlatTask_Y1_Failed;
                }
                else
                {
                    err = (int)SystemErr.Err_PlatTask_Y2_Failed;
                }
                MyLog.ErrLog(" ERR:" + err);
                return false;
            }
            return ret;
        }

        /// <summary>
        /// 移载取料完成
        /// </summary>   
        public void TakeCompleted()
        {
            MyLog.TLog(ThisFile, "TakeCompleted", 0, "移载取料完成");
            if (CurrPlatSatus == PlatState.Complete)
                CurrPlatSatus = PlatState.Idel;
        }

        /// <summary>
        /// 移载新放完料，平台启动进入工作位
        /// </summary>   
        public void TransferLoadComplete()
        {
            MyLog.TLog(ThisFile, "TransferLoadComplete", 0, "移载新放完料，平台启动进入工作位");
            if (CurrPlatSatus == PlatState.Idel && !CurrSysPa.ManualMode)
            {
                _CurrPlatSatus = PlatState.Material;
                if (RecvEvent != null)
                {
                    new Thread(() =>
                    {
                        RecvEvent("OnLineRunPlatClick", PlatName);
                    }).Start();
                }

            }
        }


        /// <summary>
        /// 集尘转向开关      
        /// </summary>   
        public bool DustCollectBogieSwitch(bool state, ref int err)
        {
            //原始下吸结构
            if (_CurrSysPa.DustStructure == DustStructureType.DOWN)
            {
                uint pvalue;
                if (_CurrSysPa.spindlesType != SpindlesType.DoubleCutter && _CurrSysPa.spindlesType != SpindlesType.DoubleSaw)
                {
                    if (PlatName == 1)
                    {
                        if (state)
                        {
                            pvalue = 0;
                        }
                        else
                        {
                            pvalue = 1;
                        }
                        masterMotion.SetOutput(_DevParameter.ioSet.DustCollectBogie, pvalue, ref MoErr);
                    }
                    else
                    {
                        if (state)
                        {
                            pvalue = 1;
                        }
                        else
                        {
                            pvalue = 0;
                        }
                        masterMotion.SetOutput(_DevParameter.ioSet.DustCollectBogie, pvalue, ref MoErr);
                    }
                }
                else if (_CurrSysPa.spindlesType == SpindlesType.DoubleCutter || _CurrSysPa.spindlesType == SpindlesType.DoubleSaw)
                {

                    if (PlatName == 1)
                    {
                        if (state)
                        {
                            pvalue = 1;
                        }
                        else
                        {
                            pvalue = 0;
                        }
                        if (_systemIO.Output.DustClosed2.enable)
                        {
                            masterMotion.SetOutput(_systemIO.Output.DustClosed2.index, pvalue, ref MoErr);
                        }
                    }
                    else
                    {
                        if (state)
                        {
                            pvalue = 1;
                        }
                        else
                        {
                            pvalue = 0;
                        }
                        if (_systemIO.Output.DustClosed.enable)
                        {
                            masterMotion.SetOutput(_systemIO.Output.DustClosed.index, pvalue, ref MoErr);
                        }
                    }
                }
                return true;
            }
            //下吸 泄压结构
            else if (_CurrSysPa.DustStructure == DustStructureType.DOWN_DUAL_RELIEF)
            {
                uint pvalue;
                uint iovalue1 = 1;
                if (state)
                {
                    pvalue = 1;
                }
                else
                {
                    pvalue = 0;
                }
                bool ret = true;
                if (PlatName == 1)
                {
                    if (!state)
                    {
                        if (_systemIO.Input.DustCollectorOpen2.enable)
                        {
                            ret = masterMotion.GetInput(_systemIO.Input.DustCollectorOpen2.index, ref iovalue1, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }

                        if (_systemIO.Output.PressureClose.enable && iovalue1 == 1)
                        {
                            ret = masterMotion.SetOutput(_systemIO.Output.PressureClose.index, 0, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }

                        if (_systemIO.Output.PressureClose.enable && iovalue1 == 0)
                        {
                            if (_systemIO.Input.DustCollectorOpen.enable)
                            {
                                ret = masterMotion.GetInput(_systemIO.Input.DustCollectorOpen.index, ref iovalue1, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            }
                            if (iovalue1 == 1)
                            {
                                ret = masterMotion.SetOutput(_systemIO.Output.PressureClose.index, 0, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            }
                        }
                    }
                    if (_systemIO.Output.DustClosed.enable)
                    {
                        ret = masterMotion.SetOutput(_systemIO.Output.DustClosed.index, pvalue, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                }
                else
                {
                    if (!state)
                    {
                        if (_systemIO.Input.DustCollectorOpen.enable)
                        {
                            ret = masterMotion.GetInput(_systemIO.Input.DustCollectorOpen.index, ref iovalue1, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }

                        if (_systemIO.Output.PressureClose.enable && iovalue1 == 1)
                        {
                            ret = masterMotion.SetOutput(_systemIO.Output.PressureClose.index, 0, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }

                        if (_systemIO.Output.PressureClose.enable && iovalue1 == 0)
                        {
                            if (_systemIO.Input.DustCollectorOpen2.enable)
                            {
                                ret = masterMotion.GetInput(_systemIO.Input.DustCollectorOpen2.index, ref iovalue1, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            }
                            if (iovalue1 == 1)
                            {
                                
                                    ret = masterMotion.SetOutput(_systemIO.Output.PressureClose.index, 0, ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                              
                            }
                        }
                    }
                    if (_systemIO.Output.DustClosed2.enable)
                    {
                        ret = masterMotion.SetOutput(_systemIO.Output.DustClosed2.index, pvalue, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }

                }

                if (state)
                {
                    if (_systemIO.Output.PressureClose.enable)
                    {
                        ret = masterMotion.SetOutput(_systemIO.Output.PressureClose.index, 1, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    }
                }

                if (state)
                {
                    //集尘状态到位监控
                    for (int i = 0; i < 20; i++)
                    {
                        if (_systemIO.Input.PressureCloseInspection.enable)
                        {
                            ret = masterMotion.GetInput(_systemIO.Input.PressureCloseInspection.index, ref iovalue1, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }
                        Thread.Sleep(100);
                        if (iovalue1 == 1)
                        {
                            break;
                        }
                        else
                        {
                            //报错
                            if (i >= 19)
                            {
                                err = (int)SystemErr.Err_Pressure_Close_Inspection;
                                MyLog.ErrLog(" ERR:" + err);
                                return false;
                            }

                        }
                        if (_forceStop || _emerg)
                        {
                            return false;
                        }
                    }
                }
                else
                {
                    //集尘状态到位监控
                    for (int i = 0; i < 20; i++)
                    {
                        if (_systemIO.Input.PressureOpenInspection.enable)
                        {
                            ret = masterMotion.GetInput(_systemIO.Input.PressureOpenInspection.index, ref iovalue1, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }
                        Thread.Sleep(100);
                        if (iovalue1 == 1)
                        {
                            break;
                        }
                        else
                        {
                            //报错
                            if (i >= 19)
                            {
                                err = (int)SystemErr.Err_Pressure_Open_Inspection;
                                MyLog.ErrLog(" ERR:" + err);
                                return false;
                            }

                        }
                        if (_forceStop || _emerg)
                        {
                            return false;
                        }
                    }
                }
                return ret;
            }
            //下吸 双控
            else if (_CurrSysPa.DustStructure == DustStructureType.DOWN_DUAL)
            {
                uint iovalue1 = 1;

                bool ret = true;
                if (PlatName == 1)
                {
                    if (state)
                    {
                        //左平台进去 打开下集尘
                        if (_systemIO.Output.DustClosed.enable)
                        {
                            ret = masterMotion.SetOutput(_systemIO.Output.DustClosed.index, 0, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }
                        if (_systemIO.Output.DustClosed2.enable)
                        {
                            ret = masterMotion.SetOutput(_systemIO.Output.DustClosed2.index, 1, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }
                        Thread.Sleep(200);

                        //集尘状态到位监控
                        for (int i = 0; i < 20; i++)
                        {
                            if (_systemIO.Input.DustCollectorOpen.enable)
                            {
                                ret = masterMotion.GetInput(_systemIO.Input.DustCollectorOpen.index, ref iovalue1, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            }
                            Thread.Sleep(100);
                            if (iovalue1 == 1)
                            {
                                break;
                            }
                            else
                            {
                                //报错
                                if (i >= 19)
                                {
                                    err = (int)SystemErr.Err_DustCollectorOpen_Left_Alarm;
                                    MyLog.ErrLog(" ERR:" + err);
                                    return false;
                                }

                            }
                            if (_forceStop || _emerg)
                            {
                                return false;
                            }
                        }


                    }
                    else
                    {
                        if(_CurrSysPa.EnableRightPlatform)
                        {
                            if (_systemIO.Output.DustClosed.enable)
                            {
                                ret = masterMotion.SetOutput(_systemIO.Output.DustClosed.index, 1, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            }
                            Thread.Sleep(200);
                            if (_systemIO.Output.DustClosed2.enable)
                            {
                                ret = masterMotion.SetOutput(_systemIO.Output.DustClosed2.index, 1, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            }
                        }
                        else
                        {

                            if (_systemIO.Output.DustClosed.enable)
                            {
                                ret = masterMotion.SetOutput(_systemIO.Output.DustClosed.index, 1, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            }
                            Thread.Sleep(200);
                            if (_systemIO.Output.DustClosed2.enable)
                            {
                                ret = masterMotion.SetOutput(_systemIO.Output.DustClosed2.index, 0, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            }

                            // Thread.Sleep(1000);
                            //集尘状态到位监控
                            for (int i = 0; i < 20; i++)
                            {
                                if (_systemIO.Input.DustCollectorOpen.enable)
                                {
                                    ret = masterMotion.GetInput(_systemIO.Input.DustCollectorOpen.index, ref iovalue1, ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                }
                                Thread.Sleep(100);
                                if (iovalue1 == 1)
                                {
                                    break;
                                }
                                else
                                {
                                    //报错
                                    if (i >= 19)
                                    {
                                        err = (int)SystemErr.Err_DustCollectorOpen_Left_Alarm;
                                        MyLog.ErrLog(" ERR:" + err);
                                        return false;
                                    }
                                }
                                if (_forceStop|| _emerg)
                                {
                                    return false;
                                }

                            }


                            Thread.Sleep(100);

                            if (_systemIO.Output.DustClosed.enable)
                            {
                                ret = masterMotion.SetOutput(_systemIO.Output.DustClosed.index, 0, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            }
                        }


                    }
                }
                else
                {
                    if (state)
                    {
                        //右平台进去 打开下集尘
                        if (_systemIO.Output.DustClosed.enable)
                        {
                            ret = masterMotion.SetOutput(_systemIO.Output.DustClosed.index, 1, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }
                        Thread.Sleep(200);
                        if (_systemIO.Output.DustClosed2.enable)
                        {
                            ret = masterMotion.SetOutput(_systemIO.Output.DustClosed2.index, 1, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }
                    }
                    else
                    {
                        if(_CurrSysPa.EnableLeftPlatform)
                        {
                            if (_systemIO.Output.DustClosed.enable)
                            {
                                ret = masterMotion.SetOutput(_systemIO.Output.DustClosed.index, 0, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            }
                            Thread.Sleep(200);
                            if (_systemIO.Output.DustClosed2.enable)
                            {
                                ret = masterMotion.SetOutput(_systemIO.Output.DustClosed2.index, 1, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            }
                        }
                        else
                        {
                            if (_systemIO.Output.DustClosed2.enable)
                            {
                                ret = masterMotion.SetOutput(_systemIO.Output.DustClosed2.index, 0, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            }
                            Thread.Sleep(200);
                            if (_systemIO.Output.DustClosed.enable)
                            {
                                ret = masterMotion.SetOutput(_systemIO.Output.DustClosed.index, 0, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            }
                            Thread.Sleep(200);

                            for (int i = 0; i < 20; i++)
                            {
                                if (_systemIO.Input.DustCollectorOpen.enable)
                                {
                                    ret = masterMotion.GetInput(_systemIO.Input.DustCollectorOpen.index, ref iovalue1, ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                }
                                Thread.Sleep(100);
                                if (iovalue1 == 1)
                                {
                                    break;
                                }
                                else
                                {
                                    //报错
                                    if (i >= 19)
                                    {
                                        err = (int)SystemErr.Err_DustCollectorOpen_Right_Alarm;
                                        MyLog.ErrLog(" ERR:" + err);
                                        return false;
                                    }

                                }
                                if (_forceStop || _emerg)
                                {
                                    return false;
                                }

                            }

                            //集尘状态到位监控
                            for (int i = 0; i < 20; i++)
                            {
                                if (_systemIO.Input.DustCollectorOpen.enable)
                                {
                                    ret = masterMotion.GetInput(_systemIO.Input.DustCollectorOpen.index, ref iovalue1, ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                }
                                Thread.Sleep(100);
                                if (iovalue1 == 1)
                                {
                                    //err =;
                                    break;
                                }
                                else
                                {
                                    //报错
                                    if (i >= 19)
                                    {
                                        err = (int)SystemErr.Err_DustCollectorOpen_Right_Alarm;
                                        MyLog.ErrLog(" ERR:" + err);
                                        return false;
                                    }

                                }
                                if (_forceStop || _emerg)
                                {
                                    return false;
                                }

                            }
                            Thread.Sleep(200);

                            if (_systemIO.Output.DustClosed.enable)
                            {
                                ret = masterMotion.SetOutput(_systemIO.Output.DustClosed.index, 0, ref err);
                                if(!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            }
                        }

                    }

                }

                return ret;
            }
            else if (_CurrSysPa.DustStructure == DustStructureType.UP_DOWN)
            {
                bool ret = true;
                uint io = 0;
                uint io1 = 0;
                if (_CurrSysPa.DustModel == DustType.DOWN )
                {
                    if(state)
                    {
                        if (PlatName == 1)
                        {
                            //考虑要不要加上吸到位检测
                            //关闭上吸
                            masterMotion.SetOutput(_systemIO.Output.LeftPlatUpOpen.index, 0, ref MoErr);
                            //打开下吸
                            masterMotion.SetOutput(_systemIO.Output.LeftPlatDownOpen.index, 1, ref MoErr);
                            //检测气缸是否到位
                            io = 0;
                            io1 = 0;
                            for (int i = 0; i < 500; i++)
                            {
                                if (_emerg)
                                {
                                    return false;
                                }
                                ret = masterMotion.GetInput(_systemIO.Input.LeftDownCylinderOpen.index, ref io, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                ret = masterMotion.GetInput(_systemIO.Input.LeftUpCylinderClose.index, ref io1, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                if (io == 1 && io1 == 1) break;
                                Thread.Sleep(6);
                            }
                            if (ret)
                            {
                                if (io == 0)
                                {
                                    ret = false;
                                    err = (int)SystemErr.Err_Left_Platform_Cylinder_Open_Failed;
                                    MyLog.ErrLog(" ERR:" + err);
                                }

                                if (io1 == 0)
                                {
                                    ret = false;
                                    err = (int)SystemErr.Err_Left_UP_Cylinder_Close_Failed;
                                    MyLog.ErrLog(" ERR:" + err);
                                }
                            }
                            return ret;
                        }
                        else
                        {
                            //考虑要不要加上吸到位检测
                            //关闭上吸
                            masterMotion.SetOutput(_systemIO.Output.RightPlatUpOpen.index, 0, ref MoErr);
                            //打开下吸
                            masterMotion.SetOutput(_systemIO.Output.RightPlatDownOpen.index, 1, ref MoErr);
                            //检测气缸是否到位
                            io = 0;
                            io1 = 0;
                            for (int i = 0; i < 500; i++)
                            {
                                if (_emerg)
                                {
                                    return false;
                                }
                                ret = masterMotion.GetInput(_systemIO.Input.RightDownCylinderOpen.index, ref io, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                ret = masterMotion.GetInput(_systemIO.Input.RightUpCylinderClose.index, ref io1, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                if (io == 1 && io1 == 1) break;
                                Thread.Sleep(6);
                            }
                            if (ret)
                            {
                                if (io == 0)
                                {
                                    ret = false;
                                    err = (int)SystemErr.Err_Right_Platform_Cylinder_Open_Failed;
                                    MyLog.ErrLog(" ERR:" + err);
                                }

                                if (io1 == 0)
                                {
                                    ret = false;
                                    err = (int)SystemErr.Err_Right_UP_Cylinder_Close_Failed;
                                    MyLog.ErrLog(" ERR:" + err);
                                }
                            }
                            return ret;
                        }
                    }
                    else
                    {
                        if (PlatName == 1)
                        {
                            //打开上吸
                            masterMotion.SetOutput(_systemIO.Output.LeftPlatUpOpen.index, 1, ref MoErr);
                            //关闭下吸
                            masterMotion.SetOutput(_systemIO.Output.LeftPlatDownOpen.index, 0, ref MoErr);
                            io = 0;
                            io1 = 0;
                            for (int i = 0; i < 500; i++)
                            {
                                if (_emerg)
                                {
                                    return false;
                                }
                                ret = masterMotion.GetInput(_systemIO.Input.LeftDownCylinderClose.index, ref io, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                ret = masterMotion.GetInput(_systemIO.Input.LeftUpCylinderOpen.index, ref io1, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                if (io == 1 && io1 == 1) break;
                                Thread.Sleep(6);
                            }
                            if (ret)
                            {
                                if (io == 0)
                                {
                                    ret = false;
                                    err = (int)SystemErr.Err_Left_Platform_Cylinder_Close_Failed;
                                    MyLog.ErrLog(" ERR:" + err);
                                }

                                if (io1 == 0)
                                {
                                    ret = false;
                                    err = (int)SystemErr.Err_Left_UP_Cylinder_Open_Failed;
                                    MyLog.ErrLog(" ERR:" + err);
                                }
                            }
                            return ret;
                        }
                        else
                        {
                            //打开上吸
                            masterMotion.SetOutput(_systemIO.Output.RightPlatUpOpen.index, 1, ref MoErr);
                            //关闭下吸
                            masterMotion.SetOutput(_systemIO.Output.RightPlatDownOpen.index, 0, ref MoErr);
                            io = 0;
                            io1 = 0;
                            for (int i = 0; i < 500; i++)
                            {
                                if (_emerg)
                                {
                                    return false;
                                }
                                ret = masterMotion.GetInput(_systemIO.Input.RightDownCylinderClose.index, ref io, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                ret = masterMotion.GetInput(_systemIO.Input.RightUpCylinderOpen.index, ref io1, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                if (io == 1 && io1 == 1) break;
                                Thread.Sleep(10);
                            }
                            if (ret)
                            {
                                if (io == 0)
                                {
                                    ret = false;
                                    err = (int)SystemErr.Err_Right_Platform_Cylinder_Close_Failed;
                                    MyLog.ErrLog(" ERR:" + err);
                                }

                                if (io1 == 0)
                                {
                                    ret = false;
                                    err = (int)SystemErr.Err_Right_UP_Cylinder_Open_Failed;
                                    MyLog.ErrLog(" ERR:" + err);
                                }
                            }
                            return ret;
                        }
                    }
                }
                else if (_CurrSysPa.DustModel == DustType.UP_DOWN)
                {
                    if (state)
                    {

                        if (PlatName == 1)
                        {
                            //打开下吸
                            masterMotion.SetOutput(_systemIO.Output.LeftPlatDownOpen.index, 1, ref MoErr);
                            //打开上吸
                            masterMotion.SetOutput(_systemIO.Output.LeftPlatUpOpen.index, 1, ref MoErr);

                            io = 0;
                            io1 = 0;
                            for (int i = 0; i < 500; i++)
                            {
                                if (_emerg)
                                {
                                    return false;
                                }
                                ret = masterMotion.GetInput(_systemIO.Input.LeftDownCylinderOpen.index, ref io, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                ret = masterMotion.GetInput(_systemIO.Input.LeftUpCylinderOpen.index, ref io1, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                if (io == 1 && io1 == 1) break;
                                Thread.Sleep(6);
                            }
                            if (ret)
                            {
                                if (io == 0)
                                {
                                    ret = false;
                                    err = (int)SystemErr.Err_Left_Platform_Cylinder_Open_Failed;
                                    MyLog.ErrLog(" ERR:" + err);
                                }

                                if (io1 == 0)
                                {
                                    ret = false;
                                    err = (int)SystemErr.Err_Left_UP_Cylinder_Open_Failed;
                                    MyLog.ErrLog(" ERR:" + err);
                                }
                            }
                            return ret;

                        }
                        else if (PlatName == 2)
                        {
                            //打开下吸
                            masterMotion.SetOutput(_systemIO.Output.RightPlatDownOpen.index, 1, ref MoErr);
                            //打开上吸
                            masterMotion.SetOutput(_systemIO.Output.RightPlatUpOpen.index, 1, ref MoErr);

                            io = 0;
                            io1 = 0;
                            for (int i = 0; i < 500; i++)
                            {
                                if (_emerg)
                                {
                                    return false;
                                }
                                ret = masterMotion.GetInput(_systemIO.Input.RightDownCylinderOpen.index, ref io, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                ret = masterMotion.GetInput(_systemIO.Input.RightUpCylinderOpen.index, ref io1, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                if (io == 1 && io1 == 1) break;
                                Thread.Sleep(6);
                            }
                            if (ret)
                            {
                                if (io == 0)
                                {
                                    ret = false;
                                    err = (int)SystemErr.Err_Right_Platform_Cylinder_Open_Failed;
                                    MyLog.ErrLog(" ERR:" + err);
                                }

                                if (io1 == 0)
                                {
                                    ret = false;
                                    err = (int)SystemErr.Err_Right_UP_Cylinder_Open_Failed;
                                    MyLog.ErrLog(" ERR:" + err);
                                }
                            }
                            return ret;

                        }



                    }
                    else
                    {
                        if (PlatName == 1)
                        {
                            //打开上吸
                            masterMotion.SetOutput(_systemIO.Output.LeftPlatUpOpen.index, 1, ref MoErr);
                            //关闭下吸
                            masterMotion.SetOutput(_systemIO.Output.LeftPlatDownOpen.index, 0, ref MoErr);
                            io = 0;
                            io1 = 0;
                            for (int i = 0; i < 500; i++)
                            {
                                if (_emerg)
                                {
                                    return false;
                                }
                                ret = masterMotion.GetInput(_systemIO.Input.LeftDownCylinderClose.index, ref io, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                ret = masterMotion.GetInput(_systemIO.Input.LeftUpCylinderOpen.index, ref io1, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                if (io == 1 && io1 == 1) break;
                                Thread.Sleep(6);
                            }
                            if (ret)
                            {
                                if (io == 0)
                                {
                                    ret = false;
                                    err = (int)SystemErr.Err_Left_Platform_Cylinder_Close_Failed;
                                    MyLog.ErrLog(" ERR:" + err);
                                }

                                if (io1 == 0)
                                {
                                    ret = false;
                                    err = (int)SystemErr.Err_Left_UP_Cylinder_Open_Failed;
                                    MyLog.ErrLog(" ERR:" + err);
                                }
                            }
                            return ret;
                        }
                        else
                        {
                            //打开上吸
                            masterMotion.SetOutput(_systemIO.Output.RightPlatUpOpen.index, 1, ref MoErr);
                            //关闭下吸
                            masterMotion.SetOutput(_systemIO.Output.RightPlatDownOpen.index, 0, ref MoErr);
                            io = 0;
                            io1 = 0;
                            for (int i = 0; i < 500; i++)
                            {
                                if (_emerg)
                                {
                                    return false;
                                }
                                ret = masterMotion.GetInput(_systemIO.Input.RightDownCylinderClose.index, ref io, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                ret = masterMotion.GetInput(_systemIO.Input.RightUpCylinderOpen.index, ref io1, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                if (io == 1 && io1 == 1) break;
                                Thread.Sleep(6);
                            }
                            if (ret)
                            {
                                if (io == 0)
                                {
                                    ret = false;
                                    err = (int)SystemErr.Err_Right_Platform_Cylinder_Close_Failed;
                                    MyLog.ErrLog(" ERR:" + err);
                                }

                                if (io1 == 0)
                                {
                                    ret = false;
                                    err = (int)SystemErr.Err_Right_UP_Cylinder_Open_Failed;
                                    MyLog.ErrLog(" ERR:" + err);
                                }
                            }
                            return ret;
                        }
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// 盖板上升任务 不等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool CoverUpTask(ref int err)
        {
            uint io = 0;
            err = 0;
            bool ret = false;
            int nAxis = _CurrSysPa.iAxisY1;
            float pos = 0;
            if (_CurrSysPa.EnableFixUpDnCylinder)
            {
                ret = FixCylUp(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                return ret;
            }
            else
            {
                if (!_CurrSysPa.CoverPlate) return true;
                if (_PlatName == 1)
                {
                    if (_systemIO.Input.CoverUp.enable == false)
                        return true;
                    //nAxis = _CurrSysPa.iAxisY1;
                    //ret = masterMotion.GetPosition(nAxis, ref pos, ref err);
                    //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    //if (pos > _CurrSysPa.LeftCoverSafePos)
                    //{
                    //    err = (int)SystemErr.Err_Platform_CoverUp_Failed;
                    //    MyLog.ErrLog(" ERR:" + err);
                    //    goto ERR;
                    //}
                }
                else if (_PlatName == 2)
                {
                    if (_systemIO.Input.CoverUp2.enable == false)
                        return true;
                    //nAxis = _CurrSysPa.iAxisY2;
                    //ret = masterMotion.GetPosition(nAxis, ref pos, ref err);
                    //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    //if (pos > _CurrSysPa.RightCoverSafePos)
                    //{
                    //    err = (int)SystemErr.Err_Platform_CoverUp_Failed;
                    //    MyLog.ErrLog(" ERR:" + err);
                    //    goto ERR;
                    //}
                }
                MyLog.TLog(ThisFile, "CoverUpTask", 0, "盖板上升任务 不等待执行");
                CoverPlateState = true;

                ret = masterMotion.GetInput(_DevParameter.ioIn.INup1, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (io == 1)
                {
                    CoverPlateState = false;
                    _DevParameter.ioSet.Isup1 = true;
                    MyLog.TLog(ThisFile, "CoverUpTask", 0, "盖板上升任务 不等待执行成功");
                    return ret;
                }

                ret = masterMotion.SetOutput(_DevParameter.ioSet.down, 0, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = masterMotion.SetOutput(_DevParameter.ioSet.up, 1, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                MyLog.TLog(ThisFile, "CoverUpTask", 0, "盖板上升任务 不等待执行成功");
                return ret;
            }

        ERR:
            MyLog.TLog(ThisFile, "CoverUpTask", 0, "盖板上升任务 不等待,执行失败");
            CoverPlateState = false;
            ret = false;
            return ret;
        }

        /// <summary>
        /// 等待盖板上升到位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool WaitCoverUpTask(ref int err)
        {
            
            CoverPlateState = true;
            bool ret = true;
            bool reset = false;
            if (_CurrSysPa.EnableFixUpDnCylinder)
            {
                ret = FixCylUp(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                return ret;

            }
            else
            {
                if (!_CurrSysPa.CoverPlate) return true;

                if (_PlatName == 1)
                {
                    if (_systemIO.Input.CoverUp.enable == false)
                        return true;
                }
                else if (_PlatName == 2)
                {
                    if (_systemIO.Input.CoverUp2.enable == false)
                        return true;
                }

                MyLog.TLog(ThisFile, "WaitCoverUpTask", 0, "等待盖板上升到位");
            START:
                if (reset)
                {
                    ret = masterMotion.SetOutput(_DevParameter.ioSet.down, 0, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = masterMotion.SetOutput(_DevParameter.ioSet.up, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                //检测气缸是否到位
                uint io = 0;
                for (int i = 0; i < 500; i++)
                {
                    //判断是否有暂停信号
                    if (_pause)
                    {
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.down, 0, ref err);
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.up, 0, ref err);

                        //阻塞
                        pauseEvent.WaitOne();
                        reset = true;
                        goto START;
                    }
                    if (_emerg)
                    {
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.down, 0, ref err);
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.up, 0, ref err);

                        goto ERR;
                    }
                    ret = masterMotion.GetInput(_DevParameter.ioIn.INup1, ref io, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    if (io == 1) break;

                    Thread.Sleep(10);
                }
                if (ret)
                {
                    if (io == 0)
                    {
                        ret = false;
                        err = (int)SystemErr.Err_Platform_CoverUp_Failed;
                        MyLog.ErrLog(" ERR:" + err);
                        goto ERR;
                    }
                }
                MyLog.TLog(ThisFile, "WaitCoverUpTask", 0, "等待盖板上升到位成功");
                _DevParameter.ioSet.Isup1 = true;
                CoverPlateState = false;
                return ret;
            }
        ERR:
            MyLog.TLog(ThisFile, "WaitCoverUpTask", 0, "等待盖板上升到位失败");
            _DevParameter.ioSet.Isup1 = false;
            CoverPlateState = false;
            ret = false;
            return ret;
        }

        /// <summary>
        /// 盖板下降不等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool CoverDownTask(ref int err)
        {
            uint io = 0;
            err = 0;
            bool ret = true;
            if (_CurrSysPa.EnableFixUpDnCylinder)
            {
                ret = FixCylDn(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                return ret;
            }
            else
            {
                if (!_CurrSysPa.CoverPlate) return true;
                if (_PlatName == 1)
                {
                    if (_systemIO.Input.CoverDown.enable == false)
                        return true;
                }
                else if (_PlatName == 2)
                {
                    if (_systemIO.Input.CoverDown2.enable == false)
                        return true;
                }
                MyLog.TLog(ThisFile, "CoverDownTask", 0, "盖板下降不等待");
                CoverPlateState = true;

                ret = masterMotion.GetInput(_DevParameter.ioIn.INdown1, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (io == 1)
                {
                    CoverPlateState = false;
                    _DevParameter.ioSet.Isdown1 = true;
                    MyLog.TLog(ThisFile, "CoverDownTask", 0, "盖板下降不等待执行成功");
                    return ret;
                }

                //盖板下降 要判定当前盖板是否处于关闭
                ret = masterMotion.GetInput(_DevParameter.ioIn.INclose1, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (io == 0)
                {
                    CoverPlateState = false;
                    _DevParameter.ioSet.Isdown1 = false;
                    _DevParameter.ioSet.Isclose1 = false;
                    err = (int)SystemErr.Err_Platform_CoverClose_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    goto ERR;
                }

                io = 0;
                if (_CurrSysPa.spindlesType != SpindlesType.Saw)
                {
                    //判定盖板是否处于打开状态 如果是打开状态则不允许下降
                    ret = masterMotion.GetInput(_DevParameter.ioIn.INopen1, ref io, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    else
                    {
                        if (io == 1)
                        {
                            MyLog.ErrLog(" ERR:" + "盖板打开IO=1");
                            goto ERR;
                        }
                    }
                }
                ret = masterMotion.SetOutput(_DevParameter.ioSet.up, 0, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = masterMotion.SetOutput(_DevParameter.ioSet.down, 1, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                MyLog.TLog(ThisFile, "CoverDownTask", 0, "盖板下降不等待执行成功");
               
                return ret;
            }

        ERR:
            MyLog.TLog(ThisFile, "CoverDownTask", 0, "盖板下降不等待执行失败");
            CoverPlateState = false;
            ret = false;
            return ret;
        }

        /// <summary>
        /// 等待盖板下降到位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool WaitCoverDownTask(ref int err)
        {
            bool ret = true;
            bool reset = false;
            uint io = 0;
            if (_CurrSysPa.EnableFixUpDnCylinder)
            {
                ret = FixCylDn(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                return ret;
              
            }
            else
            {
                if (!_CurrSysPa.CoverPlate) return true;
                if (_PlatName == 1)
                {
                    if (_systemIO.Input.CoverDown.enable == false)
                        return true;
                }
                else if (_PlatName == 2)
                {
                    if (_systemIO.Input.CoverDown2.enable == false)
                        return true;
                }
                MyLog.TLog(ThisFile, "WaitCoverDownTask", 0, "等待盖板下降到位");
                CoverPlateState = true;

            START:
                if (reset)
                {
                    ret = masterMotion.SetOutput(_DevParameter.ioSet.up, 0, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = masterMotion.SetOutput(_DevParameter.ioSet.down, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }

                //检测气缸是否到位
                for (int i = 0; i < 500; i++)
                {
                    if (_pause)
                    {
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.up, 0, ref err);

                        ret = masterMotion.SetOutput(_DevParameter.ioSet.down, 0, ref err);

                        //阻塞
                        pauseEvent.WaitOne();
                        reset = true;
                        goto START;
                    }
                    if (_emerg)
                    {
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.up, 0, ref err);

                        ret = masterMotion.SetOutput(_DevParameter.ioSet.down, 0, ref err);
                        goto ERR;
                    }

                    ret = masterMotion.GetInput(_DevParameter.ioIn.INdown1, ref io, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    if (io == 1) break;
                    Thread.Sleep(10);
                }

                if (ret)
                {
                    if (io == 0)
                    {
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.up, 1, ref err);
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.down, 0, ref err);
                        err = (int)SystemErr.Err_Platform_CoverDown_Failed;
                        MyLog.ErrLog(" ERR:" + err);
                        goto ERR;
                    }
                }
                _DevParameter.ioSet.Isdown1 = true;
                CoverPlateState = false;
                
                MyLog.TLog(ThisFile, "WaitCoverDownTask", 0, "等待盖板下降到位执行成功");

                return ret;
            }

        ERR:
            MyLog.TLog(ThisFile, "WaitCoverDownTask", 0, "等待盖板下降到位执行失败");
            CoverPlateState = false;
            _DevParameter.ioSet.Isdown1 = false;
            ret = false;
            return ret;
        }

        /// <summary>
        /// 盖板关闭不等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool CoverCloseTask(ref int err)
        {
            bool ret = true;
            if (_CurrSysPa.EnableFixUpDnCylinder)
            {
                return true;
            }
            else
            {
                if (!_CurrSysPa.CoverPlate) return true;
                if (_PlatName == 1)
                {
                    if (_systemIO.Input.CoverClose.enable == false)
                        return true;
                }
                else if (_PlatName == 2)
                {
                    if (_systemIO.Input.CoverClose2.enable == false)
                        return true;
                }
                uint io = 0;
                MyLog.TLog(ThisFile, "CoverCloseTask", 0, "盖板关闭不等待");
                CoverPlateState = true;
                err = 0;
                //判断是否已经处于关闭状态

                ret = masterMotion.GetInput(_DevParameter.ioIn.INclose1, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                if (io == 1)
                {
                    CoverPlateState = false;
                    _DevParameter.ioSet.Isclose1 = true;
                    MyLog.TLog(ThisFile, "CoverCloseTask", 0, "盖板关闭不等待成功");
                    return ret;
                }
                //盖板关闭 要判定当前盖板是否处于上升状态
                ret = masterMotion.GetInput(_DevParameter.ioIn.INup1, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (io == 0)
                {
                    CoverPlateState = false;
                    _DevParameter.ioSet.Isup1 = false;
                    _DevParameter.ioSet.Isopen1 = false;
                    err = (int)SystemErr.Err_Platform_CoverUp_Failed;
                    MyLog.ErrLog(" ERR:" + err);
                    goto ERR;
                }

                ret = masterMotion.SetOutput(_DevParameter.ioSet.open, 0, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                ret = masterMotion.SetOutput(_DevParameter.ioSet.close, 1, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                _DevParameter.ioSet.Isclose1 = true;
                MyLog.TLog(ThisFile, "CoverCloseTask", 0, "盖板关闭不等待成功");
               
                return ret;
            }
   
        ERR:
            MyLog.TLog(ThisFile, "CoverCloseTask", 0, "盖板关闭不等待失败");
            CoverPlateState = false;
            _DevParameter.ioSet.Isclose1 = false;
            ret = false;
            return ret;
        }

        /// <summary>
        /// 等待盖板关闭到位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool WaitCoverCloseTask(ref int err)
        {
            bool ret = true;
            if (_CurrSysPa.EnableFixUpDnCylinder)
            {
                return true;
            }
            else
            {
                if (!_CurrSysPa.CoverPlate) 
                {
                    return true;
                }

                if (_PlatName == 1)
                {
                    if (_systemIO.Input.CoverClose.enable == false)
                    {
                        return true;
                    }
                }
                else if (_PlatName == 2)
                {
                    if (_systemIO.Input.CoverClose2.enable == false)
                    {
                        return true;
                    }
                }
                uint io = 0;
                CoverPlateState = true;
                err = 0;
                //判断是否已经处于关闭状态
                MyLog.TLog(ThisFile, "WaitCoverCloseTask", 0, "等待盖板关闭到位");
                bool reset = false;

            START:
                if (reset)
                {
                    ret = masterMotion.SetOutput(_DevParameter.ioSet.open, 0, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    ret = masterMotion.SetOutput(_DevParameter.ioSet.close, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }

                //检测气缸是否到位
                io = 0;
                for (int i = 0; i < 1000; i++)
                {
                    if (_pause)
                    {
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.open, 0, ref err);
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.close, 0, ref err);

                        //阻塞
                        pauseEvent.WaitOne();
                        reset = true;
                        goto START;
                    }
                    if (_emerg)
                    {
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.open, 0, ref err);
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.close, 0, ref err);

                        goto ERR;
                    }
                    ret = masterMotion.GetInput(_DevParameter.ioIn.INclose1, ref io, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    if (io == 1) break;
                    Thread.Sleep(10);

                    //try
                    //{
                    //    Thread.Sleep(4);
                    //}
                    //catch (ThreadInterruptedException e)
                    //{

                    //}
                }

                if (ret)
                {
                    if (io == 0)
                    {
                        ret = false;
                        err = (int)SystemErr.Err_Platform_CoverClose_Failed;
                        MyLog.ErrLog(" ERR:" + err); 
                        goto ERR;
                    }
                }
                CoverPlateState = false;
                _DevParameter.ioSet.Isclose1 = true;
               
               MyLog.TLog(ThisFile, "WaitCoverCloseTask", 0, "等待盖板关闭到位成功");
                
                return ret;
            }
        ERR:
            MyLog.TLog(ThisFile, "WaitCoverCloseTask", 0, "等待盖板关闭到位失败");
            CoverPlateState = false;
            _DevParameter.ioSet.Isclose1 = false;
            ret = false;
            return ret;
        }

        /// <summary>
        /// 等待盖板打开不等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
       public bool CoverOpenTask(ref int err)
       {
            bool ret = false;
            int nAxis = _CurrSysPa.iAxisY1;
            float pos = 0;


            if (_CurrSysPa.EnableFixUpDnCylinder)
            {
                return true;
            }
            else
            {
                if (!_CurrSysPa.CoverPlate)
                {
                    return true;
                }
                    

                if (_PlatName == 1)
                {
                    if (_systemIO.Input.CoverOpen.enable == false)
                    {
                        return true;
                    }
                    nAxis = _CurrSysPa.iAxisY1;
                    ret = masterMotion.GetPosition(nAxis, ref pos, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    if (pos > _CurrSysPa.LeftCoverSafePos)
                    {
                        err = (int)SystemErr.Err_Platform_CoverOpen_Failed;
                        MyLog.ErrLog(" ERR:" + err);
                        goto ERR;
                    }
                }
                else if (_PlatName == 2)
                {
                    if (_systemIO.Input.CoverOpen2.enable == false)
                    {
                        return true;
                    }
                    nAxis = _CurrSysPa.iAxisY2;
                    ret = masterMotion.GetPosition(nAxis, ref pos, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    if (pos > _CurrSysPa.RightCoverSafePos)
                    {
                        err = (int)SystemErr.Err_Platform_CoverOpen_Failed;
                        MyLog.ErrLog(" ERR:" + err);
                        goto ERR;
                    }
                }

                MyLog.TLog(ThisFile, "CoverOpenTask", 0, "等待盖板打开不等待");
                CoverPlateState = true;
                uint io = 0;
                err = 0;

                ret = masterMotion.GetInput(_DevParameter.ioIn.INopen1, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (io == 1)
                {
                    CoverPlateState = false;
                    _DevParameter.ioSet.Isopen1 = true;
                    MyLog.TLog(ThisFile, "CoverOpenTask", 0, "等待盖板打开不等待成功");
                    return ret;
                }
                //盖板打开 要判定当前盖板是否处于上升状态
                ret = masterMotion.GetInput(_DevParameter.ioIn.INup1, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (io == 0)
                {
                    CoverPlateState = false;
                    _DevParameter.ioSet.Isup1 = false;
                    _DevParameter.ioSet.Isopen1 = false;
                    err = (int)SystemErr.Err_Platform_CoverUp_Failed;
                     MyLog.ErrLog(" ERR:" + err);
                    goto ERR;
                }
                io = 0;
                ret = masterMotion.GetInput(_DevParameter.ioIn.INdown1, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                else
                {
                    if (io == 1)
                    {
                        _DevParameter.ioSet.Isdown1 = true;
                        MyLog.ErrLog(" ERR:" + "盖板下降IO=1"); 
                        goto ERR;
                    }
                }

                ret = masterMotion.SetOutput(_DevParameter.ioSet.close, 0, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                ret = masterMotion.SetOutput(_DevParameter.ioSet.open, 1, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                MyLog.TLog(ThisFile, "CoverOpenTask", 0, "等待盖板打开不等待成功");
                _DevParameter.ioSet.Isopen1 = true;
                return ret;
            }
        ERR:
            MyLog.TLog(ThisFile, "CoverOpenTask", 0, "等待盖板打开不等待失败");
            CoverPlateState = false;
            _DevParameter.ioSet.Isopen1 = false;
            ret = false;
            return ret;
        }

        /// <summary>
        /// 等待盖板打开到位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool WaitCoverOpenTask(ref int err)
        {
           
            bool ret = false;
            if (_CurrSysPa.EnableFixUpDnCylinder)
            {
                return true;
            }
            else
            {
                if (!_CurrSysPa.CoverPlate) return true;

                if (_PlatName == 1)
                {
                    if (_systemIO.Input.CoverOpen.enable == false) 
                    {
                        return true;
                    }
                        
                }
                else if (_PlatName == 2)
                {
                    if (_systemIO.Input.CoverOpen2.enable == false)
                    {
                        return true;
                    }
                }

                MyLog.TLog(ThisFile, "WaitCoverOpenTask", 0, "等待盖板打开到位");
                CoverPlateState = true;
       
                uint io = 0;
                err = 0;
                bool reset = false;
            START:
                if (reset)
                {
                    ret = masterMotion.SetOutput(_DevParameter.ioSet.close, 0, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    ret = masterMotion.SetOutput(_DevParameter.ioSet.open, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }

                //检测气缸是否到位
                io = 0;
                for (int i = 0; i < 1000; i++)
                {
                    if (_pause)
                    {
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.close, 0, ref err);
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.open, 0, ref err);

                        //阻塞
                        pauseEvent.WaitOne();
                        reset = true;
                        goto START;
                    }
                    if (_emerg)
                    {
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.close, 0, ref err);
                        ret = masterMotion.SetOutput(_DevParameter.ioSet.open, 0, ref err);

                        goto ERR;
                    }
                    ret = masterMotion.GetInput(_DevParameter.ioIn.INopen1, ref io, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    if (io == 1) break;
                    Thread.Sleep(10);
                }

                if (ret)
                {
                    if (io == 0)
                    {
                        ret = false;
                        err = (int)SystemErr.Err_Platform_CoverOpen_Failed;
                        MyLog.ErrLog(" ERR:" + err);
                        goto ERR;
                    }
                }
                _DevParameter.ioSet.Isopen1 = true;
                CoverPlateState = false;
                MyLog.TLog(ThisFile, "WaitCoverOpenTask", 0, "等待盖板打开到位成功");
                return ret;
            }
        ERR:
            MyLog.TLog(ThisFile, "WaitCoverOpenTask", 0, "等待盖板打开到位失败");
            CoverPlateState = false;
            _DevParameter.ioSet.Isopen1 = false;
            ret = false;
            return ret;
        }

        /// <summary>
        /// 移动到入料位置任务（不包含盖板逻辑）
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool MoveToPcbInPosTask(ref int err)
        {
            MyLog.TLog(ThisFile, "MoveToPcbInPosTask", 0, "移动到入料位置任务（不包含盖板逻辑）");
            _DevParameter.State = TaskState.WORK;
            float pos = 0;
            err = 0;
            bool ret;
            if (PlatName == 1)
            {
                pos = CurrSysPa.MaterialPlacePosY1;
            }
            else
            {
                pos = CurrSysPa.MaterialPlacePosY2;
            }

            ret = masterMotion.Move(_DevParameter.AxisIndex, pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = masterMotion.WaitAxis(_DevParameter.AxisIndex, pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            _CurrPlatPos = PlatPos.MaterialPos;
            _DevParameter.State = TaskState.STANDBY;
            MyLog.TLog(ThisFile, "MoveToPcbInPosTask", 0, "移动到入料位置任务（不包含盖板逻辑）执行成功");
            return ret;
            ERR:
            MyLog.TLog(ThisFile, "MoveToPcbInPosTask", 0, "移动到入料位置任务（不包含盖板逻辑）执行失败");
            _CurrPlatPos = PlatPos.Unknow;
            _DevParameter.State = TaskState.STANDBY;
            return ret;
        }
        /// <summary>
        /// 等待移动到入料位置任务（不包含盖板逻辑）
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool WaitMoveToPcbInPosTask(ref int err)
        {
            //err = 0;
            //float pos = 0;
            //if (_PlatName == 1)
            //{
            //    pos = _CurrSysPa.MaterialPlacePosY1;
            //}
            //else
            //{
            //    pos = _CurrSysPa.MaterialPlacePosY2;
            //}
            //bool ret  = masterMotion.WaitAxis(_DevParameter.AxisIndex, pos, 0.1f, ref err);
            //if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            //return ret;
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
