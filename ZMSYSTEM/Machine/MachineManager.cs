using Seprays.Model.Localization;
using Seprays.Core;
using Seprays.Core.Control;
using Seprays.Core.Tools;
using Seprays.Cutting.Interface;
using Seprays.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using ZMSYSTEM.Control;
using ZMSYSTEM.Services;
using ZMSYSTEM.UI;
using ZMSYSTEM.Scan;
namespace ZMSYSTEM.Machine
{
    public class MachineManager
    {
        /// <summary>
        /// 设备当前状态
        /// </summary>
        public MachineState currMachineState = MachineState.IDEL;
        /// <summary>
        /// 设备上一状态
        /// </summary>
        public MachineState preMachineState = MachineState.IDEL;
        /// <summary>
        /// 发生时间
        /// </summary>
        public DateTime m_sTime;
        /// <summary>
        /// 前一状态持续时间
        /// </summary>
        public double m_nDuration;
        /// <summary>   
        /// 异常代码
        /// </summary>
        public int m_nAlarmCode;
        /// <summary>
        /// 异常描述
        /// </summary>
        public string m_sAlarmDesc;

        private static string ThisFile = "MachineManager";
        private static readonly object _objState = new object();

        /// <summary>
        /// 设备状态、消息传递事件
        /// </summary>
        public EventHandler<string> MachineEventHandler;
        public delegate void MachineHandler(MachineSigType mType,int sType, string msg);

        public  event MachineHandler RecvEvent;
        /// <summary>
        /// 状态管控-用于判断当前服务是否已被打开
        /// </summary>
        private bool m_hadOpenDev;
        /// <summary>
        /// 属于多余逻辑属性-暂未被完全丢弃
        /// </summary>
        private bool g_Monopoly;

        /// <summary>
        /// 计时器用于监控设备状态变化及按钮、安全门等
        /// </summary>
        private System.Timers.Timer m_Timer = null;

        /// <summary>
        /// 左平台按钮按下时间-用于处理按钮被连续按下逻辑
        /// </summary>
        private DateTime leftPlatTime = DateTime.Now;

        /// <summary>
        /// 右平台按钮按下时间-用于处理按钮被连续按下逻辑
        /// </summary>
        private DateTime rightPlatTime = DateTime.Now;

        /// <summary>
        /// 暂停发生时间
        /// </summary>
        private DateTime pauseTime = DateTime.Now;
        /// <summary>
        /// 暂停信号类型管理
        /// </summary>
        private MachineSigType pauseSigType = MachineSigType.RESUME;

        /// <summary>
        /// 急停信号管理
        /// </summary>
        private MachineSigType emergSigType = MachineSigType.CLOSE_EMERG;

        public ZMTaskDispatchManager Zmtdm;

        /// <summary>
        /// 安全门是否打开- 用于辅助管控安全门状态
        /// </summary>
        private bool isOpen = false;
        /// <summary>
        /// 左安全光栅是否被触发-用于辅助处理安全光栅逻辑
        /// </summary>
        private bool isLeft = false;
        /// <summary>
        /// 右安全光栅是否被触发-用于辅助处理安全光栅逻辑
        /// </summary>
        private bool isRight = false;
        /// <summary>
        /// 平台轴是否在运动-用于辅助处理安全光栅逻辑
        /// </summary>
        private bool isMove = false;

        /// <summary>
        /// 在线安全光栅是否被触发-用于辅助处理安全光栅逻辑
        /// </summary>
        private bool OnLineGrating = false;

        private int _timerRunning = 0;
     private volatile bool _timerDisposed = false;

        public MachineManager()
        {
            m_hadOpenDev = false;
            g_Monopoly = false;
            Zmtdm = ZMTaskDispatchManager.GetInstance();
          
        }
        /// <summary>
        /// 开启服务
        /// </summary>
        /// <returns></returns>
        public int StartService()
        {
            int err = 0;
            if (m_hadOpenDev)
            {
                return 0;
            }

            m_hadOpenDev = true;
            _timerDisposed = false;
            m_Timer = new System.Timers.Timer();
            m_Timer.Elapsed += m_Timer_Elapsed;
            m_Timer.Interval = 100;
            m_Timer.AutoReset = false;
            m_Timer.Enabled = true;
            m_Timer.Start();
            //Zmtdm.StartService();

            //待废弃逻辑
            if(global.systemParameter.spindlesType == SpindlesType.Saw )
            {
                //启动真空泵排水
                if (global.systemIO.Output.VacuumPumpDrainage.enable)
                {
                    bool ret = global.motion.SetOutput(global.systemIO.Output.VacuumPumpDrainage.index, 1, ref err);
                    if (!ret) return -1;
                }
            }
            return 0;
        }
        private void StartTimer()
        {
            m_Timer.Enabled = true;
        }
        private void StopTimer()
        {
            m_Timer.Enabled = false;
        }

        void m_Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (_timerDisposed || Interlocked.CompareExchange(ref _timerRunning, 1, 0) != 0)
                             return;
            try
            {
                StopTimer();
                if (m_hadOpenDev == true)
                {
                    if (g_Monopoly == false)
                    {
                        bool ret = true;
                        int err = 0;
                        bool value = false;
                        int sigType = 0;
                        bool value2 = false;
                        try
                        {
                            //设备报警信号  设备急停按钮、轴报警、气压检测、PLC端报警 等信号    
                            //设备急停按钮
                            ret = GetDeviceEmerg(ref value, ref sigType, ref err);
                            if (value)
                            {
                                if (!global.IsEmerg)
                                {
                                    SwitchMachineEmerg(MachineSigType.EMERG, sigType, true, ref err);
                                }
                            }

                            if (!global.IsEmerg)
                            {
                                //气压检测
                                ret = GetAirPressure(ref value, ref sigType, ref err);
                                if (value)
                                {
                                    SwitchMachineEmerg(MachineSigType.EMERG, sigType, true, ref err);
                                }

                                ret = GetAvoidance(ref value, ref sigType, ref err);
                                if (value)
                                {
                                    SwitchMachineEmerg(MachineSigType.EMERG, sigType, true, ref err);
                                }

                                //主轴报警信息 
                                ret = GetChiefAxisAlarm(ref value, ref sigType, ref err);
                                if (value)
                                {
                                    Common.Common.WriteMessage(true, "MachineManager", "主轴报警", (int)SystemErr.Err_None, Lang.T("-->操作:-->停止运行"));
                                    //  然后尝试恢复主轴
                                    SwitchMachineEmerg(MachineSigType.SPINDLE, sigType, true, ref err);
                                }

                                //板卡轴报警 考虑一下是否需要监控起来
                                ret = GetCardAxisAlarm(ref value, ref sigType, ref err);
                                if (value)
                                {
                                    SwitchMachineEmerg(MachineSigType.EMERG, sigType, true, ref err);
                                }

                                if (global.Management.EnablePLC)
                                {
                                    //PLC轴报警信息
                                    ret = GetPLCAxisAlarm(ref value, ref sigType, ref err);
                                    if (value)
                                    {
                                        SwitchMachineEmerg(MachineSigType.EMERG, sigType, true, ref err);
                                    }
                                }

                                //暂停信号
                                ret = GetDevicePause(ref value, ref sigType, ref err);
                                if (value)
                                {
                                    if (!global.IsPause)
                                    {
                                        bool Btn_PauseIsEnabled = false;
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            Btn_PauseIsEnabled = MainWindow.mainWindow.Btn_Pause.IsEnabled;
                                        }));
                                        if (Btn_PauseIsEnabled)
                                        {
                                            if (global.RCut != null)
                                            {
                                                if (global.LCut.CutState != CutTaskState.CHANGING &&
                                                     global.LCut.CutState != CutTaskState.CHANGSTART &&
                                                    global.RCut.CutState != CutTaskState.CHANGING &&
                                                   global.RCut.CutState != CutTaskState.CHANGSTART)
                                                {
                                                    ret = MachinePause(MachineSigType.PAUSE, sigType, ref err);
                                                }
                                            }
                                            else
                                            {
                                                if (global.LCut.CutState != CutTaskState.CHANGING &&
                                                    global.LCut.CutState != CutTaskState.CHANGSTART)
                                                {
                                                    ret = MachinePause(MachineSigType.PAUSE, sigType, ref err);
                                                }
                                            }
                                        }

                                    }
                                }


                                //安全门信号
                                ret = GetSafeDoorState(ref value, ref sigType, ref err);
                                if (value)
                                {
                                    global.SafeDoorOpend = true;
                                    if (currMachineState == MachineState.RUN || currMachineState == MachineState.STARTING
                                       || currMachineState == MachineState.STOPPING)
                                    {
                                        if (!global.IsPause && !global.IsEmerg && !global.systemParameter.DoorTestCloseSystem)
                                        {
                                            Common.Common.SwitchExtramanAlarm(true, ref err);
                                            ret = MachinePause(MachineSigType.SAFEDOOR_OPEN, sigType, ref err);
                                        }
                                    }
                                    else if (currMachineState == MachineState.HOME || currMachineState == MachineState.HOMEFAIL)
                                    {
                                        if (!global.systemParameter.DoorTestCloseSystem)
                                        {
                                            //停止所有的动作
                                            if (!global.IsPause)
                                            {
                                                isOpen = true;
                                                pauseSigType = MachineSigType.SAFEDOOR_OPEN;
                                                ret = MachinePause(MachineSigType.SAFEDOOR_OPEN, sigType, ref err);
                                            }

                                        }
                                    }
                                    else if (currMachineState == MachineState.OPERATE)
                                    {
                                        if (!global.systemParameter.DoorTestClose)
                                        {
                                            //停止所有的动作
                                            if (!global.IsPause)
                                            {
                                                pauseSigType = MachineSigType.SAFEDOOR_OPEN;
                                                ret = MachinePause(MachineSigType.SAFEDOOR_OPEN, sigType, ref err);
                                            }
                                            else
                                            {
                                                Common.Common.LightingControlAndBuzzer(true, false, false, 0);
                                            }
                                        }
                                    }
                                    else if (currMachineState == MachineState.STANDBY)
                                    {
                                        if (!global.systemParameter.DoorTestClose)
                                        {
                                            //停止所有的动作
                                            if (!global.IsPause)
                                            {
                                                Common.Common.LightingControlAndBuzzer(true, false, false, 0);
                                            }
                                            else
                                            {
                                                isOpen = true;
                                                pauseSigType = MachineSigType.SAFEDOOR_OPEN;
                                                ret = MachinePause(MachineSigType.SAFEDOOR_OPEN, sigType, ref err);
                                            }
                                        }
                                    }
                                    //else if(global.IsPause)
                                    //{
                                    //    string msg = global.Machine.GetErrDescription(sigType);
                                    //    MessageResult SafeDoor = Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Warn);
                                    //    // AsyncInvoke(MachineSigType.SAFEDOOR_OPEN, sigType, GetErrDescription(sigType));

                                    //    Common.Common.WriteMessage(false, "MachineManager", "Timer_Elapsed", sigType, msg);

                                    //}
                                }
                                else
                                {
                                    if (global.IsPause || isOpen)
                                    {
                                        if (pauseSigType == MachineSigType.SAFEDOOR_OPEN)
                                        {
                                            isOpen = false;
                                            pauseSigType = MachineSigType.SAFEDOOR_CLOSE;
                                            //安全门关闭不能直接恢复暂停
                                            AsyncInvoke(MachineSigType.SAFEDOOR_CLOSE, sigType, "SAFEDOOR_CLOSE");
                                        }
                                    }
                                }

                                //安全光栅信号
                                ret = GetSafeGratingState(ref value, ref value2, ref sigType, ref err);
                                if (value)
                                {
                                    float pos = 0;
                                    bool isMove = false;
                                    global.motion.GetMotionStatus(global.LCut.AxisY, ref isMove, ref pos, ref err);

                                    if (currMachineState == MachineState.RUN || currMachineState == MachineState.STARTING
                                       || currMachineState == MachineState.STOPPING)
                                    {
                                        if (!global.IsPause && !global.IsEmerg && !global.systemParameter.LightTestCloseSystem)
                                        {
                                            //获取 切割状态 平台是否运行 盖板是否运行
                                            if (isMove || global.LPlat.CoverPlateState)
                                            {
                                                isLeft = true;
                                                Common.Common.SwitchExtramanAlarm(true, ref err);
                                                ret = MachinePause(MachineSigType.GRATING_LEFT_OPEN, (int)SystemErr.Err_LeftGrating, ref err);
                                            }
                                        }
                                    }
                                    else if (currMachineState == MachineState.OPERATE || currMachineState == MachineState.HOME)
                                    {
                                        if (!global.systemParameter.LightTestClose)
                                        {
                                            if (isMove || global.LPlat.CoverPlateState)
                                            {
                                                //停止所有的动作
                                                if (!isLeft)
                                                {
                                                    isLeft = true;
                                                    Common.Common.SwitchExtramanAlarm(true, ref err);
                                                    ret = MachinePause(MachineSigType.GRATING_LEFT_OPEN, (int)SystemErr.Err_LeftGrating, ref err);
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    if (global.IsPause || isLeft)
                                    {
                                        if (pauseSigType == MachineSigType.GRATING_LEFT_OPEN)
                                        {
                                            isLeft = false;
                                            pauseSigType = MachineSigType.GRATING_LEFT_CLOSE;
                                        }
                                        else if (pauseSigType == MachineSigType.RESUME && isLeft)
                                        {
                                            isLeft = false;
                                        }
                                    }
                                }


                                if (value2)
                                {
                                    float pos = 0;
                                    if (global.IsDoublePlat && global.RCut != null)
                                    {
                                        global.motion.GetMotionStatus(global.RCut.AxisY, ref isMove, ref pos, ref err);
                                    }
                                    else
                                    {
                                        global.motion.GetMotionStatus(global.LCut.AxisY, ref isMove, ref pos, ref err);
                                    }

                                    bool rightCoverState = (global.IsDoublePlat && global.RPlat != null)
                                        ? global.RPlat.CoverPlateState
                                        : global.LPlat.CoverPlateState;

                                    if (currMachineState == MachineState.RUN || currMachineState == MachineState.STARTING
                                       || currMachineState == MachineState.STOPPING)
                                    {
                                        if (!global.IsPause && !global.IsEmerg && !global.systemParameter.LightTestCloseSystem)
                                        {
                                            //获取 切割状态 平台是否运行 盖板是否运行
                                            if (isMove || rightCoverState)
                                            {
                                                isRight = true;
                                                Common.Common.SwitchExtramanAlarm(true, ref err);
                                                ret = MachinePause(MachineSigType.GRATING_RIGHT_OPEN, (int)SystemErr.Err_RightGrating, ref err);
                                            }
                                        }
                                    }
                                    else if (currMachineState == MachineState.OPERATE || currMachineState == MachineState.HOME)
                                    {
                                        if (!global.systemParameter.LightTestClose)
                                        {
                                            if (isMove || rightCoverState)
                                            {
                                                //停止所有的动作
                                                if (!isRight)
                                                {
                                                    isRight = true;
                                                    ret = MachinePause(MachineSigType.GRATING_RIGHT_OPEN, (int)SystemErr.Err_RightGrating, ref err);
                                                }
                                            }

                                        }
                                    }
                                }
                                else
                                {
                                    if (global.IsPause || isRight)
                                    {
                                        if (pauseSigType == MachineSigType.GRATING_RIGHT_OPEN)
                                        {
                                            isRight = false;
                                            pauseSigType = MachineSigType.GRATING_RIGHT_CLOSE;
                                        }
                                        else if (pauseSigType == MachineSigType.RESUME && isRight)
                                        {
                                            isRight = false;
                                        }
                                    }
                                }


                                //安全光栅信号 当前客户要求添加
                                ret = GetOnLineSafeGratingState(ref value, ref value2, ref sigType, ref err);
                                if (value)
                                {
                                    float pos = 0;
                                    bool leftMove = false;
                                    bool rightMove = false;
                                    if (global.systemParameter.iAxisY1 != -1)
                                    {
                                        global.motion.GetMotionStatus(global.systemParameter.iAxisY1, ref leftMove, ref pos, ref err);
                                    }
                                    if (global.systemParameter.iAxisY2 != -1)
                                    {
                                        global.motion.GetMotionStatus(global.systemParameter.iAxisY2, ref rightMove, ref pos, ref err);
                                    }

                                    if (currMachineState == MachineState.RUN || currMachineState == MachineState.STARTING
                                       || currMachineState == MachineState.STOPPING)
                                    {
                                        if (!global.IsPause && !global.IsEmerg && !global.systemParameter.LightTestCloseSystem)
                                        {
                                            //获取 切割状态 平台是否运行 盖板是否运行
                                            if (leftMove || rightMove || global.LPlat.CoverPlateState || global.RPlat.CoverPlateState)
                                            {
                                                OnLineGrating = true;
                                                Common.Common.SwitchExtramanAlarm(true, ref err);
                                                ret = MachinePause(MachineSigType.GRATING_OnLine_OPEN, (int)SystemErr.Err_OnLineGrating, ref err);
                                            }
                                        }
                                    }
                                    else if (currMachineState == MachineState.OPERATE || currMachineState == MachineState.HOME)
                                    {
                                        if (!global.systemParameter.LightTestClose)
                                        {
                                            if (leftMove || rightMove || global.LPlat.CoverPlateState || global.RPlat.CoverPlateState)
                                            {
                                                //停止所有的动作
                                                if (!OnLineGrating)
                                                {
                                                    OnLineGrating = true;
                                                    Common.Common.SwitchExtramanAlarm(true, ref err);
                                                    ret = MachinePause(MachineSigType.GRATING_OnLine_OPEN, (int)SystemErr.Err_OnLineGrating, ref err);
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    if (global.IsPause || OnLineGrating)
                                    {
                                        if (pauseSigType == MachineSigType.GRATING_OnLine_OPEN)
                                        {
                                            OnLineGrating = false;
                                            pauseSigType = MachineSigType.GRATING_OnLine_CLOSE;
                                        }
                                        else if (pauseSigType == MachineSigType.RESUME && OnLineGrating)
                                        {
                                            OnLineGrating = false;
                                        }
                                    }
                                }

                                if (!global.IsPause && !global.SysArmStop)
                                {
                                    if (global.Management.EnablePLC)
                                    {
                                        //PLC系统类型报警
                                        ret = GetPLCSystemAlarm(ref value, ref sigType, ref err);
                                        if (value)
                                        {
                                            // 先暂停 然后尝试对应问题恢复操作
                                            ret = MachinePause(MachineSigType.PLC_PAUSE, sigType, ref err);
                                        }
                                    }
                                    //其他状态信号
                                    //临时处理 对接前期代码 平台实际接收端需要做逻辑管控
                                    GetPlatformState(ref value, ref value2, ref err);
                                    if (value)
                                    {
                                        bool ioValue = false;
                                        bool ioValue2 = false;
                                        ret = GetSafeGratingState(ref ioValue, ref ioValue2, ref sigType, ref err);
                                        if (ioValue)
                                        {
                                            ret = MachinePause(MachineSigType.GRATING_LEFT_OPEN, (int)SystemErr.Err_LeftGrating, ref err);
                                        }
                                        else if (global.systemParameter.SinglePlatMode && ioValue2)
                                        {
                                            ret = MachinePause(MachineSigType.GRATING_RIGHT_OPEN, (int)SystemErr.Err_RightGrating, ref err);
                                        }
                                        else
                                        {
                                            global.LPlat.PlatBtnEvent(true);
                                        }
                                    }
                                    else
                                    {
                                        global.LPlat.PlatBtnEvent(false);
                                    }

                                    if (value2)
                                    {
                                        bool ioValue = false;
                                        bool ioValue2 = false;
                                        ret = GetSafeGratingState(ref ioValue, ref ioValue2, ref sigType, ref err);
                                        if (global.systemParameter.SinglePlatMode)
                                        {
                                            if (ioValue2)
                                            {
                                                ret = MachinePause(MachineSigType.GRATING_RIGHT_OPEN, (int)SystemErr.Err_RightGrating, ref err);
                                            }
                                            else if (ioValue)
                                            {
                                                ret = MachinePause(MachineSigType.GRATING_LEFT_OPEN, (int)SystemErr.Err_LeftGrating, ref err);
                                            }
                                            else
                                            {
                                                global.LPlat.PlatBtnEvent(true);
                                            }
                                        }
                                        else
                                        {
                                            if (global.RPlat != null)
                                            {
                                                if (!ioValue2)
                                                {

                                                    global.RPlat.PlatBtnEvent(true);
                                                }
                                                else
                                                {
                                                    ret = MachinePause(MachineSigType.GRATING_RIGHT_OPEN, (int)SystemErr.Err_RightGrating, ref err);
                                                }
                                            }

                                        }
                                    }
                                    else
                                    {
                                        if (global.systemParameter.SinglePlatMode)
                                        {
                                            global.LPlat.PlatBtnEvent(false);
                                        }
                                        else
                                        {
                                            if (global.RPlat != null)
                                                global.RPlat.PlatBtnEvent(false);
                                        }

                                    }

                                    //PlatToolChange(ref value, ref value2, ref err);
                                    //if(value)
                                    //{
                                    //    if(global.systemIO.Output.ToolChange.enable)
                                    //    {
                                    //        uint ioValue = 0;

                                    //            global.motion.GetOutput(global.systemIO.Output.SpindleClamp.index, ref ioValue, ref err);
                                    //            if(ioValue == 1)
                                    //            {
                                    //                global.motion.SetOutput(global.systemIO.Output.SpindleClamp.index, 0, ref err);
                                    //            }
                                    //            else
                                    //            {
                                    //                global.motion.SetOutput(global.systemIO.Output.SpindleClamp.index, 1, ref err);
                                    //            }
                                    //            Thread.Sleep(500);
                                    //    }
                                    //}

                                    //if(value2)
                                    //{
                                    //    if (global.systemIO.Output.ToolChange2.enable)
                                    //    {
                                    //        uint ioValue = 0;

                                    //        global.motion.GetOutput(global.systemIO.Output.SpindleClamp2.index, ref ioValue, ref err);
                                    //        if (ioValue == 1)
                                    //        {
                                    //            global.motion.SetOutput(global.systemIO.Output.SpindleClamp2.index, 0, ref err);
                                    //        }
                                    //        else
                                    //        {
                                    //            global.motion.SetOutput(global.systemIO.Output.SpindleClamp2.index, 1, ref err);
                                    //        }
                                    //        Thread.Sleep(500);
                                    //    }
                                    //}

                                    //GetChiefAxisCheck(ref value, ref value2, ref err);
                                    //if (value)
                                    //{
                                    //    if (global.LCut != null)
                                    //        //待添加双主轴逻辑
                                    //        global.LCut.ChiefAxisIsRotate = true;
                                    //}
                                    //else
                                    //{
                                    //    if (global.LCut != null)
                                    //        //待添加双主轴逻辑
                                    //        global.LCut.ChiefAxisIsRotate = false;
                                    //}

                                    //if (value2)
                                    //{
                                    //    if (global.RCut != null)
                                    //        //待添加双主轴逻辑
                                    //        global.RCut.ChiefAxisIsRotate = true;
                                    //}
                                    //else
                                    //{
                                    //    if (global.RCut != null)
                                    //        //待添加双主轴逻辑
                                    //        global.RCut.ChiefAxisIsRotate = false;
                                    //}
                                }

                                //换刀按钮信号监控
                                PlatToolChange(ref value, ref value2, ref err);
                                if (value)
                                {
                                    if (global.systemIO.Output.ToolChange.enable)
                                    {
                                        uint ioValue = 0;

                                        global.motion.GetOutput(global.systemIO.Output.SpindleClamp.index, ref ioValue, ref err);
                                        if (ioValue == 1)
                                        {
                                            global.motion.SetOutput(global.systemIO.Output.SpindleClamp.index, 0, ref err);
                                        }
                                        else
                                        {
                                            global.motion.SetOutput(global.systemIO.Output.SpindleClamp.index, 1, ref err);
                                        }
                                        Thread.Sleep(500);
                                    }
                                }

                                if (value2)
                                {
                                    if (global.systemIO.Output.ToolChange2.enable)
                                    {
                                        uint ioValue = 0;

                                        global.motion.GetOutput(global.systemIO.Output.SpindleClamp2.index, ref ioValue, ref err);
                                        if (ioValue == 1)
                                        {
                                            global.motion.SetOutput(global.systemIO.Output.SpindleClamp2.index, 0, ref err);
                                        }
                                        else
                                        {
                                            global.motion.SetOutput(global.systemIO.Output.SpindleClamp2.index, 1, ref err);
                                        }
                                        Thread.Sleep(500);
                                    }
                                }

                                //平台启动按钮
                                ret = GetMachineStart(ref value, ref sigType, ref err);
                                if (value)
                                {
                                    bool Btn_StartIsIsEnabled = false;
                                    Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        Btn_StartIsIsEnabled = MainWindow.mainWindow.Btn_Start.IsEnabled;
                                    }));
                                    if (Btn_StartIsIsEnabled)
                                    {
                                        AsyncInvoke(MachineSigType.START, sigType, GetErrDescription(sigType));
                                    }

                                }

                                //平台停止按钮
                                ret = GetMachineStop(ref value, ref sigType, ref err);
                                if (value)
                                {
                                    bool Btn_StopIsEnabled = false;
                                    Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        Btn_StopIsEnabled = MainWindow.mainWindow.Btn_Stop.IsEnabled;
                                    }));
                                    if (Btn_StopIsEnabled)
                                    {
                                        Common.Common.WriteMessage(true, "MachineManager类", "平台停止按钮触发，发送停止消息", (int)SystemErr.Err_None, Lang.T("-->操作:-->停止运行"));
                                        AsyncInvoke(MachineSigType.STOP, sigType, GetErrDescription(sigType));
                                    }

                                }

                                if (global.Machine.currMachineState == MachineState.RUN)
                                {
                                    Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                                    if (global.systemParameter.AutoPrecipitron || global.systemParameter.ForcePrecipitron)
                                    {
                                        if (!global.dustStandby && !global.systemParameter.EnableLeftPlatform)
                                        {
                                            Common.Common.DustCollector(true, true, false);
                                        }
                                        if (global.RCut != null && !global.dustStandby)
                                        {
                                            if ((global.IsDoubleSpindles && !global.systemParameter.EnableRightPlatform)
                                                || (global.systemIO.Output.DustControl2.enable && global.systemParameter.DustModel == DustType.UP_DOWN))
                                            {
                                                Common.Common.DustCollector(false, true, false);
                                            }
                                        }
                                        else
                                        {
                                            if (!global.dustStandby && global.systemIO.Output.DustControl2.enable
                                                && global.systemParameter.DustModel == DustType.UP_DOWN)
                                            {
                                                Common.Common.DustCollector(false, true, false);
                                            }
                                        }
                                    }

                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MyLog.ErrLog(" ERR:" + ex);
                            //日志
                        }

                    }
                }
                StartTimer();
            }
            finally
            {
                Interlocked.Exchange(ref _timerRunning, 0);
             if (!_timerDisposed && m_hadOpenDev)
              {
                   StartTimer();
               }

            }
        }

        /// <summary>是否已完成首次状态初始化，用于保证第一段被建立</summary>
        private bool _stateInitialized = false;
        /// <summary>
        /// 设置设备状态
        /// </summary>
        /// <param name="state"></param>
        public void SetMachineState(MachineState state)
        {
            try
            {
                // 首次调用即使状态相同也要建立第一段
                if (_stateInitialized && currMachineState == state) return;
                DateTime now = DateTime.Now;
                // 切换前,把旧状态从上次累加点到现在的时间,累加到周期采集器
                if (_stateInitialized)
                {
                    Seprays.MES.Model.MachineStateControl.StateDurationCollector.Instance.Accrue(MES.MesHelpFunc.StateTransition(currMachineState), now);
                }

                _stateInitialized = true;
                preMachineState = currMachineState;
                currMachineState = state;

                m_sTime = DateTime.Now;

                // 单段记录器关闭上一段、开启新段，并返回被关闭的那段
                m_nAlarmCode = (int)state;
                m_sAlarmDesc = EnumTool.GetEnumDescription(state);

                Seprays.MES.Model.MachineStateControl.MachineStateModel closedSegment =
           Seprays.MES.Model.MachineStateControl.MachineStateRecorder.Instance.Switch(MES.MesHelpFunc.StateTransition(state), m_nAlarmCode, m_sAlarmDesc);

                if (closedSegment != null)
                {
                    m_nDuration = closedSegment.Duration.TotalSeconds; 
                }
                m_sTime = now;

                Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                {
                    MainWindow.mainWindow.Label_Status.Content = GetMaChineStateDescription(m_nAlarmCode);
                    MainWindow.mainWindow.MainControlEnable();
                    Common.Common.WriteMessage(true, ThisFile, "SetMachineState", (int)SystemErr.Err_None, Lang.T("-->设备状态变更:") + " -->" + MainWindow.mainWindow.Label_Status.Content);
                }));
            }
            catch
            {

            }
        }

        /// <summary>
        /// 设备暂停
        /// </summary>
        /// <param name="type">暂停类型 主要展示是什么触发了暂停</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool MachinePause(MachineSigType mType, int pauseType,ref int err)
        {
            if (currMachineState != MachineState.STANDBY  )
            {
               bool ret = true;
                global.IsPause = true;
                if (!global.IsStart)
                {
                    ret = global.motion.StopAll(ref err, 2);
                }
                else
                {
                    Common.Common.SwitchSafeDoorLock(false, ref err);
                }
                //轴卡暂停
                global.motion.MovePauseAll(0, ref err);
                Thread.Sleep(100);
                Common.Common.WriteMessage(true, ThisFile, "MachinePause", (int)SystemErr.Err_None, Lang.T("暂停方法停止主轴运转"));
                global.LCut.ChiefAxisStop(ref err);
                if(global.IsDoubleSpindles)
                {
                   ret = global.RCut.ChiefAxisStop(ref err);
                }
                ret = global.LCut.SwitchPause(true, ref err);
                if (global.RCut != null)
                {
                    ret = global.RCut.SwitchPause(true, ref err);
                }
                if (global.IsOnLine)
                {
                    //移载模块
                    ret = global.palletize.SwitchPause(true, ref err);
                }
                //平台模块 
                 ret =  global.LPlat.SwitchPause(true, ref err);
                if (global.RPlat != null)
                {
                   ret = global.RPlat.SwitchPause(true, ref err);
                }
                SetMachineState(MachineState.PAUSE);
                pauseSigType = mType;
                pauseTime = DateTime.Now;
                //主界面展示及日志显示
                AsyncInvoke(mType, pauseType, GetErrDescription(pauseType));
            }
                return true;
        }

        /// <summary>
        /// 系统恢复暂停
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool MachineResume( ref int err)
        {
            err = 0;
            global.IsPause = false;
            bool ret = true;
            SpindleService.InitState();
            Thread.Sleep(100);
            if(global.RCut == null)
            {
                if (!global.systemParameter.PassMode && global.IsStart && !global.ForcedStop
                && global.LCut.CutState != CutTaskState.CHANGING && global.LCut.CutState != CutTaskState.CHANGSTART && !global.IsEmerg )
                {
                    if (!global.IsNotResetChief)
                    {
                        if (global.systemParameter.AluminumSpindle)
                        {
                            if ((DateTime.Now - pauseTime).TotalSeconds < 4)
                            {
                                Thread.Sleep(3000);
                            }
                        }
                        if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                        {
                            if(global.LCut.CutState == CutTaskState.RUN)
                            {
                                //检查档案类型
                                if (Common.Common. IsValueInDataTable(global.leftParameter.dt, "CUTTER", "0")&& 
                                    Common.Common.IsValueInDataTable(global.leftParameter.dt, "CUTTER", "1"))
                                {
                                    global.LCut.ChiefAxisStart(ref err);
                                }
                                else if (Common.Common.IsValueInDataTable(global.leftParameter.dt, "CUTTER", "0") && 
                                    !Common.Common.IsValueInDataTable(global.leftParameter.dt, "CUTTER", "1"))
                                {
                                    global.LCut.ChiefAxisStart(CutterType.Milling, ref err);
                                }
                                else if (Common.Common.IsValueInDataTable(global.leftParameter.dt, "CUTTER", "1") &&
                                         !Common.Common.IsValueInDataTable(global.leftParameter.dt, "CUTTER", "0"))
                                {
                                    global.LCut.ChiefAxisStart(CutterType.Saw, ref err);
                                }
                            }
                            else
                            {
                                global.LCut.ChiefAxisStart(CutterType.Milling, ref err);
                            }
                        }
                        else
                        {
                            global.LCut.ChiefAxisStart( ref err);
                        }
                        Thread.Sleep(global.systemParameter.SpindleStartTimeOut * 1000);
                        Common.Common.WriteMessage(true, ThisFile, "INFO_LOG", (int)SystemErr.Err_None, Lang.T("运行中恢复暂停,恢复主轴启动"));
                    }
                }
            }
            else
            {
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter|| global.systemParameter.spindlesType == SpindlesType.DoubleSaw)
                {
                    if (!global.systemParameter.PassMode && global.IsStart && !global.ForcedStop && !global.IsEmerg && !global.IsNotResetChief)
                    {
                        if (global.systemParameter.AluminumSpindle)
                        {
                            if ((DateTime.Now - pauseTime).TotalSeconds < 4)
                            {
                                Thread.Sleep(3000);
                            }
                        }
                        bool startedSpindle = false;
                        if (global.LCut.CutState == CutTaskState.RUN)
                        {
                            //检查档案类型
                            if (Common.Common.IsValueInDataTable(global.leftParameter.dt, "CUTTER", "0") &&
                                Common.Common.IsValueInDataTable(global.leftParameter.dt, "CUTTER", "1"))
                            {
                                global.LCut.ChiefAxisStart(ref err);
                                startedSpindle = true;
                            }
                            else if (Common.Common.IsValueInDataTable(global.leftParameter.dt, "CUTTER", "0") &&
                                !Common.Common.IsValueInDataTable(global.leftParameter.dt, "CUTTER", "1"))
                            {
                                global.LCut.ChiefAxisStart(CutterType.Milling, ref err);
                                startedSpindle = true;
                            }
                            else if (Common.Common.IsValueInDataTable(global.leftParameter.dt, "CUTTER", "1") &&
                                     !Common.Common.IsValueInDataTable(global.leftParameter.dt, "CUTTER", "0"))
                            {
                                global.LCut.ChiefAxisStart(CutterType.Saw, ref err);
                                startedSpindle = true;
                            }
                        }
                        if (global.RCut != null && global.RCut.CutState == CutTaskState.RUN)
                        {
                            //检查档案类型
                            if (Common.Common.IsValueInDataTable(global.rightParameter.dt, "CUTTER", "0") &&
                                Common.Common.IsValueInDataTable(global.rightParameter.dt, "CUTTER", "1"))
                            {
                                global.RCut.ChiefAxisStart(ref err);
                                startedSpindle = true;
                            }
                            else if (Common.Common.IsValueInDataTable(global.rightParameter.dt, "CUTTER", "0") &&
                                !Common.Common.IsValueInDataTable(global.rightParameter.dt, "CUTTER", "1"))
                            {
                                global.RCut.ChiefAxisStart(CutterType.Milling, ref err);
                                startedSpindle = true;
                            }
                            else if (Common.Common.IsValueInDataTable(global.rightParameter.dt, "CUTTER", "1") &&
                                     !Common.Common.IsValueInDataTable(global.rightParameter.dt, "CUTTER", "0"))
                            {
                                global.RCut.ChiefAxisStart(CutterType.Saw, ref err);
                                startedSpindle = true;
                            }
                        }
                        if (startedSpindle)
                        {
                            Thread.Sleep(global.systemParameter.SpindleStartTimeOut * 1000);
                            Common.Common.WriteMessage(true, ThisFile, "INFO_LOG", (int)SystemErr.Err_None, Lang.T("运行中恢复暂停,恢复主轴启动"));
                        }
                    }
                }
                else if(!global.systemParameter.PassMode && global.IsStart && !global.ForcedStop
                && global.LCut.CutState != CutTaskState.CHANGING && global.LCut.CutState != CutTaskState.CHANGSTART &&
                global.RCut.CutState != CutTaskState.CHANGING && global.RCut.CutState != CutTaskState.CHANGSTART && !global.IsEmerg
                )
                {
                    if (!global.IsNotResetChief)
                    {
                        if(global.systemParameter.AluminumSpindle)
                        {
                            if ((DateTime.Now - pauseTime).TotalSeconds < 4)
                            {
                                Thread.Sleep(3000);
                            }
                        }
                        if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                        {
                            if (global.LCut.CutState == CutTaskState.RUN)
                            {
                                //检查档案类型
                                if (Common.Common.IsValueInDataTable(global.leftParameter.dt, "CUTTER", "0") &&
                                    Common.Common.IsValueInDataTable(global.leftParameter.dt, "CUTTER", "1"))
                                {
                                    global.LCut.ChiefAxisStart(ref err);
                                }
                                else if (Common.Common.IsValueInDataTable(global.leftParameter.dt, "CUTTER", "0") &&
                                    !Common.Common.IsValueInDataTable(global.leftParameter.dt, "CUTTER", "1"))
                                {
                                    global.LCut.ChiefAxisStart(CutterType.Milling, ref err);
                                }
                                else if (Common.Common.IsValueInDataTable(global.leftParameter.dt, "CUTTER", "1") &&
                                         !Common.Common.IsValueInDataTable(global.leftParameter.dt, "CUTTER", "0"))
                                {
                                    global.LCut.ChiefAxisStart(CutterType.Saw, ref err);
                                }
                            }
                            else if (global.RCut.CutState == CutTaskState.RUN)
                            {
                                //检查档案类型
                                if (Common.Common.IsValueInDataTable(global.rightParameter.dt, "CUTTER", "0") &&
                                    Common.Common.IsValueInDataTable(global.rightParameter.dt, "CUTTER", "1"))
                                {
                                    global.LCut.ChiefAxisStart(ref err);
                                }
                                else if (Common.Common.IsValueInDataTable(global.rightParameter.dt, "CUTTER", "0") &&
                                    !Common.Common.IsValueInDataTable(global.rightParameter.dt, "CUTTER", "1"))
                                {
                                    global.LCut.ChiefAxisStart(CutterType.Milling, ref err);
                                }
                                else if (Common.Common.IsValueInDataTable(global.rightParameter.dt, "CUTTER", "1") &&
                                         !Common.Common.IsValueInDataTable(global.rightParameter.dt, "CUTTER", "0"))
                                {
                                    global.LCut.ChiefAxisStart(CutterType.Saw, ref err);
                                }
                            }
                            else
                            {
                                global.LCut.ChiefAxisStart(ref err);
                            }
                        }
                        else
                        {
                            //检查主轴是否已经
                            global.LCut.ChiefAxisStart(ref err);
                            if (global.IsDoubleSpindles)
                            {
                                global.RCut.ChiefAxisStart(ref err);
                            }
                        }
                        Thread.Sleep(global.systemParameter.SpindleStartTimeOut *1000);
                        Common.Common.WriteMessage(true, ThisFile, "INFO_LOG", (int)SystemErr.Err_None, Lang.T("运行中恢复暂停,恢复主轴启动"));
                    }
                }
            }

            bool wasDustStandby = global.dustStandby;
            if (global.LCut.CutState == CutTaskState.RUN || global.LCut.CutState == CutTaskState.BEFORERUN)
            {
                if (global.systemParameter.AutoPrecipitron && wasDustStandby)
                {
                    global.dustStandby = false;
                    Common.Common.DustCollector(true, true, false);
                }
            }

            if (global.IsDoubleSpindles || (global.systemIO.Output.DustControl2.enable && global.systemParameter.DustModel == DustType.UP_DOWN))
            {
                if (global.RCut != null && (global.RCut.CutState == CutTaskState.RUN || global.RCut.CutState == CutTaskState.BEFORERUN))
                {
                    if (global.systemParameter.AutoPrecipitron && wasDustStandby)
                    {
                        global.dustStandby = false;
                        Common.Common.DustCollector(false, true, false);
                    }
                }
            }

            //轴卡恢复暂停
            ret = global.motion.MoveResumeAll(ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            ret = global.LCut.SwitchPause(false, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            if (global.RCut != null)
            {
                ret = global.RCut.SwitchPause(false, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            if (global.IsStart)
            {
                Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
            }
            else
            {
                Common.Common.LightingControlAndBuzzer(true, false, false, 0, ref err);
            }
            if (global.IsOnLine)
            {
                //移载模块
                ret = global.palletize.SwitchPause(false, ref err);
            }
            //平台模块 
            global.LPlat.SwitchPause(false, ref err);
            if (global.RPlat != null)
            {
                global.RPlat.SwitchPause(false, ref err);
            }
            Common.Common.SwitchExtramanAlarm(false, ref err);
            //切割模块
            //刀具模块
            //更新设备状态
            if (!global.IsEmerg && preMachineState!= MachineState.PAUSE)
            {
                SetMachineState(preMachineState);
            }
  
            pauseSigType = MachineSigType.RESUME;
            global.CameraCanvasClick = false;
            //AsyncInvoke(mType, pauseType, GetErrDescription(pauseType));
            return true;

        ERR:
            //待添加暂停失败逻辑
            global.IsPause = true;
            SetMachineState(MachineState.ERROR);
            return false;
        }

        /// <summary>
        /// 获取设备启动按钮
        /// </summary>
        /// <param name="start"></param>
        /// <param name="type"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool GetMachineStart(ref bool start, ref int type, ref int err)
        {
            uint ioValue = 0;
            start = false;
            bool ret = true;
            if (global.Exception) return true;
            if (currMachineState == MachineState.STANDBY || (currMachineState == MachineState.PAUSE && global.IsStart))
            {
                ret = global.motion.GetInput(global.systemIO.Input.Start.index, ref ioValue, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    type = (int)SystemErr.Sig_Start;
                    start = true;
                }
            }
            else
            {
                return true;
            }
            return ret;
        }

        /// <summary>
        /// 获取设备停止按钮
        /// </summary>
        /// <param name="start"></param>
        /// <param name="type"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool GetMachineStop(ref bool stop, ref int type, ref int err)
        {
            uint ioValue = 0;
            stop = false;
            if (!global.IsStart)
            {
                return true;
            }
            if (global.isStoping)
            {
                return true;
            }
            if (global.Exception) return true;
            bool ret = global.motion.GetInput(global.systemIO.Input.Stop.index, ref ioValue, ref err);
             if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
            if (ioValue == 1)
            {
                type = (int)SystemErr.Sig_Stop;
                stop = true;
            }
            return ret;
        }

        /// <summary>
        /// 设备急停开关
        /// </summary>
        /// <param name="mType"></param>
        /// <param name="emergType"></param>
        /// <param name="emerg"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool SwitchMachineEmerg(MachineSigType mType , int emergType, bool emerg, ref int err)
        {
            try
            {
                if (emerg)
                {
                    global.IsEmerg = true;
                    global.motion.Emerg(ref err, 3);
                    if (global.IsOnLine)
                    {
                        if (global.IsStart)
                        {
                            global.palletize.SwitchEmergency(true, ref err);
                            global.palletize.ForceStop(ref err);
                        }
                    }
                    Common.Common.SwitchExtramanAlarm(true, ref err);
                    if (global.LeftSpindle != null)
                    {
                        global.LeftSpindle.CloseSpindle(ref err);
                    }
                    if (global.RightSpindle != null)
                    {
                        global.RightSpindle.CloseSpindle(ref err);
                    }
                    if (global.LeftSawSpindle != null)
                    {
                        global.LeftSawSpindle.CloseSpindle(ref err);
                    }
                    if (global.RightSawSpindle != null)
                    {
                        global.RightSawSpindle.CloseSpindle(ref err);
                    }
                    //平台模块 
                    if (global.IsStart)
                    {
                        global.LPlat.SwitchEmergency(true, ref err);
                        global.LPlat.ForceStop(ref err);
                    }
                    if (global.RPlat != null && global.IsStart)
                    {

                        global.RPlat.SwitchEmergency(true, ref err);
                        global.RPlat.ForceStop(ref err);
                    }
                    if (global.IsStart)
                    {
                        global.LCut.SwitchEmergency(true, ref err);
                        global.LCut.ForceStop(ref err);
                    }
                    if (global.RPlat != null && global.IsStart)
                    {
                        if (global.RCut != null)
                        {
                            global.RCut.SwitchEmergency(true, ref err);
                            global.RCut.ForceStop(ref err);
                        }
                    }
                    if(global.IsOnLine && !global.systemParameter.ManualMode)
                    {
                        global.palletize.SwitchEmergency(true, ref err);
                        global.palletize.ForceStop(ref err);
                    }
                    Common.Common.DustCollector(true, false, false);
                    if (global.IsDoubleSpindles)
                    {
                        Common.Common.DustCollector(false, false, false);
                    }
                    SetMachineState(MachineState.EMERG);
                    emergSigType = mType;
                    //Common.Common.LightingControlAndBuzzer(false, false, true, 2, ref err);
                    //主界面展示及日志显示
                    AsyncInvoke(mType, emergType, GetErrDescription(emergType));
                    global.RunFlag = false;
                    global.isStoping = false;
                    global.CameraCanvasClick = false;
                }
                else
                {
                    if (global.IsOnLine)
                    {
                        global.palletize.SwitchEmergency(false, ref err);
                    }
                    //平台模块 
                    global.LPlat.SwitchEmergency(false, ref err);
                    if (global.RPlat != null)
                    {
                        global.RPlat.SwitchEmergency(false, ref err);
                    }
                    global.LCut.SwitchEmergency(false, ref err);
                    if (global.RCut != null )
                    {
                        global.RCut.SwitchEmergency(false, ref err);
                    }

                    //切割模块
                    //刀具模块
                    //更新设备状态
                    SetMachineState(MachineState.IDEL);
                    emergSigType = MachineSigType.CLOSE_EMERG;
                    //解除报警声
                    //Common.Common.LightingControlAndBuzzer(false,false,true,0,ref err);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 获取设备暂停按钮状态
        /// </summary>
        /// <param name="pause">暂停状态</param>
        /// <param name="err">错误码</param>
        /// <returns></returns>
        private bool GetDevicePause(ref bool pause,ref int type , ref int err)
        {
            uint ioValue = 0;
            pause = false;
            //if (currMachineState == MachineState.RUN || currMachineState == MachineState.STARTING || currMachineState == MachineState.STOPPING )
            if (global.IsStart)
            {
                bool ret = global.motion.GetInput(global.systemIO.Input.Pause.index, ref ioValue, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    type = (int)SystemErr.Err_Pause;
                    pause = true;
                    return true;
                }
            }

            //软件界面暂停

            return true;
        }
 ////20250625
        ///// <summary>
        ///// 获取左治具夹紧气缸降到位
        ///// </summary>
        ///// <param name="open"></param>
        ///// <param name="type"></param>
        ///// <param name="err"></param> 
        ///// <returns></returns>
        //public bool GetLeftFixCylDn(ref bool dn, ref int type, ref int err)
        //{
        //    uint ioValue = 0;
        //    dn = false;
        //    bool ret = true;
        //    if (global.systemIO.Input.LeftFixCylPos.enable)
        //    {
        //        ret = global.motion.GetInput(global.systemIO.Input.LeftFixCylPos.index, ref ioValue, ref err);
        //         if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
        //        if (ioValue == 0)
        //        {
        //            type = (int)SystemErr.Err_FixLeftCylDNCheck_Alarm;
        //            dn = true;
        //            return true;
        //        }
        //    }
        //    return true;
        //}
        /// <summary>
        /// 获取安全门状态
        /// </summary>
        /// <param name="open"></param>
        /// <param name="type"></param>
        /// <param name="err"></param> 
        /// <returns></returns>
        public bool GetSafeDoorState(ref bool open, ref int type, ref int err)
        {
            uint ioValue = 0;
            open = false;
            bool ret = true;
            if (currMachineState != MachineState.IDEL && currMachineState != MachineState.STANDBY)
            {
                if (global.systemIO.Input.SafeDoor1.enable)
                {
                    ret = global.motion.GetInput(global.systemIO.Input.SafeDoor1.index, ref ioValue, ref err);
                     if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                    if (ioValue == 0)
                    {
                        type = (int)SystemErr.Err_SafeDoor1;
                        open = true;
                        return true;
                    }
                }
                if (global.systemIO.Input.SafeDoor2.enable)
                {
                    ret = global.motion.GetInput(global.systemIO.Input.SafeDoor2.index, ref ioValue, ref err);
                     if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                    if (ioValue == 0)
                    {
                        type = (int)SystemErr.Err_SafeDoor2;
                        open = true;
                        return true;
                    }
                }
                if (global.systemIO.Input.SafeDoor3.enable)
                {
                    ret = global.motion.GetInput(global.systemIO.Input.SafeDoor3.index, ref ioValue, ref err);
                     if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                    if (ioValue == 0)
                    {
                        type = (int)SystemErr.Err_SafeDoor3;
                        open = true;
                        return true;
                    }
                }
                if (global.systemIO.Input.SafeDoor4.enable)
                {
                    ret = global.motion.GetInput(global.systemIO.Input.SafeDoor4.index, ref ioValue, ref err);
                     if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                    if (ioValue == 0)
                    {
                        type = (int)SystemErr.Err_SafeDoor4;
                        open = true;
                        return true;
                    }
                }
                if (global.systemIO.Input.SafeDoor5.enable)
                {
                    ret = global.motion.GetInput(global.systemIO.Input.SafeDoor5.index, ref ioValue, ref err);
                     if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                    if (ioValue == 0)
                    {
                        type = (int)SystemErr.Err_SafeDoor5;
                        open = true;
                        return true;
                    }
                }

                if (global.systemIO.Input.SafeDoor6.enable)
                {
                    ret = global.motion.GetInput(global.systemIO.Input.SafeDoor6.index, ref ioValue, ref err);
                     if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                    if (ioValue == 0)
                    {
                        type = (int)SystemErr.Err_SafeDoor6;
                        open = true;
                        return true;
                    }
                }
                if (global.systemIO.Input.SafeDoor7.enable)
                {
                    ret = global.motion.GetInput(global.systemIO.Input.SafeDoor7.index, ref ioValue, ref err);
                     if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                    if (ioValue == 0)
                    {
                        type = (int)SystemErr.Err_SafeDoor7;
                        open = true;
                        return true;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// 获取安全光栅状态
        /// </summary>
        /// <param name="open"></param>
        /// <param name="type"></param>
        /// <param name="err"></param> 
        /// <returns></returns>
        public bool GetSafeGratingState(ref bool left, ref bool right, ref int type, ref int err)
        {
            uint ioValue = 0;
            left = false;
            right = false;
            bool ret = true;
            if (currMachineState != MachineState.IDEL && currMachineState != MachineState.STANDBY)
            {

                if (global.systemIO.Input.LeftGrating.enable)
                {
                    ret = global.motion.GetInput(global.systemIO.Input.LeftGrating.index, ref ioValue, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                    if (ioValue == 0)
                    {
                        type = (int)SystemErr.Err_LeftGrating;
                        left = true;
                    }

                }

                if (global.systemIO.Input.RightGrating.enable)
                {
                    ret = global.motion.GetInput(global.systemIO.Input.RightGrating.index, ref ioValue, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                    if (ioValue == 0)
                    {
                        type = (int)SystemErr.Err_RightGrating;
                        right = true;
                        return true;
                    }

                }
            }
            return true;
        }


        /// <summary>
        /// 获取在线安全光栅状态
        /// </summary>
        /// <param name="open"></param>
        /// <param name="type"></param>
        /// <param name="err"></param> 
        /// <returns></returns>
        public bool GetOnLineSafeGratingState(ref bool left, ref bool right, ref int type, ref int err)
        {
            uint ioValue = 0;
            left = false;
            right = false;
            bool ret = true;
            if (currMachineState != MachineState.IDEL && currMachineState != MachineState.STANDBY)
            {

                if (global.systemIO.Input.OnLineGrating.enable && global.systemParameter.ManualMode)
                {
                    ret = global.motion.GetInput(global.systemIO.Input.OnLineGrating.index, ref ioValue, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                    if (ioValue == 0)
                    {
                        type = (int)SystemErr.Err_OnLineGrating;
                        left = true;
                    }

                }

            }
            return true;
        }
        /// <summary>
        /// 获取设备急停按钮状态
        /// </summary>
        /// <param name="emerg">急停状态</param>
        /// <param name="err">错误码</param>
        /// <returns></returns>
        public bool GetDeviceEmerg(ref bool emerg, ref int sigType, ref int err)
        {
            uint ioValue = 0;
            emerg = false;
            bool ret = true;
            if (global.systemIO.Input.Emerg1.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.Emerg1.index, ref ioValue, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    sigType = (int)SystemErr.Err_Ermg_Front;
                    emerg = true;
                    return true;
                }
            }
            if (global.systemIO.Input.Emerg2.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.Emerg2.index, ref ioValue, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    sigType = (int)SystemErr.Err_Ermg_Back;
                    emerg = true;
                    return true;
                }
            }
            if (global.systemIO.Input.Emerg3.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.Emerg3.index, ref ioValue, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    sigType = (int)SystemErr.Err_Ermg_Front2;
                    emerg = true;
                    return true;
                }
            }
            if (global.systemIO.Input.Emerg4.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.Emerg4.index, ref ioValue, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    sigType = (int)SystemErr.Err_Ermg_Back2;
                    emerg = true;
                    return true;
                }
            }

            return true;

        }

        /// <summary>
        /// 获取避让状态
        /// </summary>
        /// <param name="emerg">急停状态</param>
        /// <param name="err">错误码</param>
        /// <returns></returns>
        public bool GetAvoidance(ref bool emerg, ref int sigType, ref int err)
        {
            uint ioValue = 0;
            emerg = false;
            bool ret = true;
            if (global.systemIO.Input.Avoidance.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.Avoidance.index, ref ioValue, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    sigType = (int)SystemErr.Err_Avoidance_Fail;
                    emerg = true;
                    return true;
                }
            }
            if (global.systemIO.Input.Avoidance2.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.Avoidance2.index, ref ioValue, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    sigType = (int)SystemErr.Err_Avoidance2_Fail;
                    emerg = true;
                    return true;
                }
            }

            return true;

        }

        /// <summary>
        /// 主轴报警
        /// </summary>
        /// <param name="alarm"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool GetChiefAxisAlarm(ref bool alarm, ref int sigType, ref int err)
        {
            //uint ioValue = 0;
            alarm = false;
            //临时处理 获取主轴状态
            try
            {
                sigType = 0;
                bool ret = true;
                if (global.systemParameter.spindlesType == SpindlesType.Cutter
                    || global.systemParameter.spindlesType == SpindlesType.DoubleCutter
                    || global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                {
                    ret = global.LeftSpindle.GetSpindleAlarm(ref alarm, ref err);
                     if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                    if (alarm)
                    {
                        sigType = (int)SystemErr.Err_Spindle_Alarm;
                        return true;
                    }

                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        ret = global.RightSpindle.GetSpindleAlarm(ref alarm, ref err);
                         if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                        if (alarm)
                        {
                            sigType = (int)SystemErr.Err_Spindle_Alarm2;
                            return true;
                        }
                    }
                }

                if (global.systemParameter.spindlesType == SpindlesType.Saw ||
                    global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                {
                    ret = global.LeftSawSpindle.GetSpindleAlarm(ref alarm, ref err);
                     if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                    if (alarm)
                    {
                        sigType = (int)SystemErr.Err_Saw_Alarm;
                        return true;
                    }
                }

                return true;
            }
            catch
            {
                alarm = true;
                return false;
            }
        }

        /// <summary>
        /// 主轴检测
        /// </summary>
        /// <param name="alarm"></param>
        /// <param name="sigType"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        private bool GetChiefAxisCheck(ref bool turn1, ref bool turn2, ref int err)
        {
            turn1 = false;
            turn2 = false;
            bool ret = global.LeftSpindle.ChiefAxisIsRotate(ref turn1,ref err);
             if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
            //这里需要添加双主轴检测逻辑

            return true;
        }
        /// <summary>
        /// 主气压报警检测
        /// </summary>
        /// <param name="alarm"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        private bool GetAirPressure(ref bool alarm,ref int sigTipe, ref int err)
        {
            uint ioValue = 0;
            alarm = false;
            if (global.systemIO.Input.AirPressure.enable)
            {
                bool ret = true;
                ret = global.motion.GetInput(global.systemIO.Input.AirPressure.index, ref ioValue, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 0)
                {
                    sigTipe = (int)SystemErr.Err_AirPressure_Alarm;
                    alarm = true;
                    return true;
                }
            }
            if (global.systemIO.Input.DustCollectorCheck.enable)
            {
                bool ret = true;
                ret = global.motion.GetInput(global.systemIO.Input.DustCollectorCheck.index, ref ioValue, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 0)
                {
                    sigTipe = (int)SystemErr.Err_DustCollectorCheck_Alarm;
                    alarm = true;
                    return true;
                }
            }
            
            return true;
        }



        /// <summary>
        /// 控制卡伺服报警
        /// </summary>
        /// <param name="alarm"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        private bool GetCardAxisAlarm(ref bool alarm,ref int  sigType,ref int err)
        {
            uint ioValue = 0;
            alarm = false;
            bool ret = true;
            //切割X
            if (global.systemIO.Input.AlmX.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.AlmX.index, ref ioValue, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    sigType = (int)SystemErr.Err_iAxisX_Alarm;
                    alarm = true;
                    return true;
                }
            }
            //平台Y1
            if (global.systemIO.Input.AlmY1.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.AlmY1.index, ref ioValue, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    sigType = (int)SystemErr.Err_iAxisY_Alarm;
                    alarm = true;
                    return true;
                }
            }

            //平台Y2
            if (global.systemIO.Input.AlmY2.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.AlmY2.index, ref ioValue, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    sigType = (int)SystemErr.Err_iAxisY2_Alarm;
                    alarm = true;
                    return true;
                }
            }

            //切割Z
            if (global.systemIO.Input.AlmZ.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.AlmZ.index, ref ioValue, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    sigType = (int)SystemErr.Err_iAxisZ_Alarm;
                    alarm = true;
                    return true;
                }
            }

            //切割X2
            if (global.systemIO.Input.AlmX2.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.AlmX2.index, ref ioValue, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    sigType = (int)SystemErr.Err_iAxisX2_Alarm;
                    alarm = true;
                    return true;
                }
            }

            //切割Z2
            if (global.systemIO.Input.AlmZ2.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.AlmZ2.index, ref ioValue, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    sigType = (int)SystemErr.Err_iAxisZ2_Alarm;
                    alarm = true;
                    return true;
                }
            }

            //移载X
            if (global.systemIO.Input.AlmMX.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.AlmMX.index, ref ioValue, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    sigType = (int)SystemErr.Err_iAxisMX_Alarm;
                    alarm = true;
                    return true;
                }
            }

            //移载Y
            if (global.systemIO.Input.AlmMY.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.AlmMY.index, ref ioValue, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    sigType = (int)SystemErr.Err_iAxisMY_Alarm;
                    alarm = true;
                    return true;
                }
            }

            //移载Z
            if (global.systemIO.Input.AlmMZ.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.AlmMZ.index, ref ioValue, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    sigType = (int)SystemErr.Err_iAxisMZ_Alarm;
                    alarm = true;
                    return true;
                }
            }

            //移载R
            if (global.systemIO.Input.AlmMR.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.AlmMR.index, ref ioValue, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    sigType = (int)SystemErr.Err_iAxisMR_Alarm;
                    alarm = true;
                    return true;
                }
            }


            //移载CJ
            if (global.systemIO.Input.AlmCJ.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.AlmCJ.index, ref ioValue, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    sigType = (int)SystemErr.Err_iAxisCJ_Alarm;
                    alarm = true;
                    return true;
                }
            }

            if (global.systemIO.Input.AlmIX.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.AlmIX.index, ref ioValue, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    sigType = (int)SystemErr.Err_iAxisIX_Alarm;
                    alarm = true;
                    return true;
                }
            }
            if (global.systemIO.Input.AlmIY.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.AlmIY.index, ref ioValue, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    sigType = (int)SystemErr.Err_iAxisIY_Alarm;
                    alarm = true;
                    return true;
                }
            }
            if (global.systemIO.Input.AlmOX.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.AlmOX.index, ref ioValue, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    sigType = (int)SystemErr.Err_iAxisOX_Alarm;
                    alarm = true;
                    return true;
                }
            }
            if (global.systemIO.Input.AlmOY.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.AlmOY.index, ref ioValue, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    sigType = (int)SystemErr.Err_iAxisOY_Alarm;
                    alarm = true;
                    return true;
                }
            }
            if (global.systemIO.Input.AlmWX.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.AlmWX.index, ref ioValue, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    sigType = (int)SystemErr.Err_iAxisWX_Alarm;
                    alarm = true;
                    return true;
                }
            }

            //移载R
            if (global.systemIO.Input.AlmR.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.AlmR.index, ref ioValue, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    sigType = (int)SystemErr.Err_iAxisR_Alarm;
                    alarm = true;
                    return true;
                }
            }
            return true;
        }

        /// <summary>
        /// PLC轴报警信息 
        /// </summary>
        /// <param name="alarm"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool GetPLCAxisAlarm(ref bool alarm,ref int sigType, ref int err)
        {
            alarm = false;
            if (global.IsEmerg || global.IsPause || !global.IsOnLine)
                return true;
            //bool ret = true;

            //List<int> value = new List<int>();
            //ret = global.plc.GetInMulti(global.systemIO.Input.PCB_IN_FsLimit_Alarm.index, global.systemIO.Input.NG_X_RsLimit_Alarm.index, out value, ref err);
            //if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            //if (value != null)
            //{
            //    if (value[0] == 1)
            //    {
            //        sigType = (int)SystemErr.Err_PCB_IN_FsLimit_Alarm;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[1] == 1)
            //    {

            //        sigType = (int)SystemErr.Err_PCB_IN_RsLimit_Alarm;
            //        alarm = true;
            //        return true;
            //    }

            //    if (value[2] == 1)
            //    {
            //        sigType = (int)SystemErr.Err_PCB_IN_Alarm;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[5] == 1)
            //    {
            //        sigType = (int)SystemErr.Err_PCB_Out_FsLimit_Alarm;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[6] == 1)
            //    {
            //        sigType = (int)SystemErr.Err_PCB_Out_RsLimit_Alarm;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[7] == 1)
            //    {
            //        sigType = (int)SystemErr.Err_PCB_Out_Alarm;
            //        alarm = true;
            //        return true;
            //    }

            //    if (value[10] == 1)
            //    {
            //        sigType = (int)SystemErr.Err_NG_Pulling_X_Alarm;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[11] == 1)
            //    {
            //        sigType = (int)SystemErr.Err_NG_X_FsLimit_Alarm;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[12] == 1)
            //    {
            //        sigType = (int)SystemErr.Err_NG_X_RsLimit_Alarm;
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
        private bool GetPLCSystemAlarm(ref bool alarm, ref int sigType, ref int err)
        {
            alarm = false;
            //if (global.IsEmerg || global.IsPause || !global.IsOnLine)
            //    return true;
            //bool ret = true;
            ////气缸类型报警
            //List<int> value = new List<int>();
            //ret = global.plc.GetInMulti(global.systemIO.Input.PCB_IN_cylinder_Down_Fail.index, global.systemIO.Input.PCB_Out_cylinder_Close_Fail.index, out value, ref err);
            //if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            //if (value != null)
            //{
            //    if (value[0] == 1)
            //    {
            //        sigType = (int)SystemErr.Err_PCB_IN_cylinder_Down_Fail;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[1] == 1)
            //    {

            //        sigType = (int)SystemErr.Err_PCB_IN_cylinder_Up_Fail;
            //        alarm = true;
            //        return true;
            //    }

            //    if (value[2] == 1)
            //    {
            //        sigType = (int)SystemErr.Err_PCB_IN_cylinder_Open_Fail;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[3] == 1)
            //    {
            //        sigType = (int)SystemErr.Err_PCB_IN_cylinder_Close_Fail;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[4] == 1)
            //    {
            //        sigType = (int)SystemErr.Err_PCB_IN_cylinder_Shrink_Fail;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[5] == 1)
            //    {
            //        sigType = (int)SystemErr.Err_PCB_IN_cylinder_Extend_Fail;
            //        alarm = true;
            //        return true;
            //    }

            //    if (value[6] == 1)
            //    {
            //        sigType = (int)SystemErr.Err_PCB_Out_cylinder_Down_Fail;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[7] == 1)
            //    {
            //        sigType = (int)SystemErr.Err_PCB_Out_cylinder_Up_Fail;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[8] == 1)
            //    {
            //        sigType = (int)SystemErr.Err_PCB_Out_cylinder_Open_Fail;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[9] == 1)
            //    {
            //        sigType = (int)SystemErr.Err_PCB_Out_cylinder_Close_Fail;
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
            //ret = global.plc.GetInMulti(global.systemIO.Input.Init_TimeOut.index, global.systemIO.Input.PLC_PC_TimeOut.index, out value, ref err);
            //if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            //if (value != null)
            //{
            //    if (value[0] == 1)
            //    {
            //        sigType = (int)SystemErr.Err_PLC_Init_TimeOut_Fail;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[1] == 1)
            //    {

            //        sigType = (int)SystemErr.Err_PLC_PCB_IN_Sensor_Fail;
            //        alarm = true;
            //        return true;
            //    }

            //    if (value[2] == 1)
            //    {
            //        sigType = (int)SystemErr.Err_PLC_PCB_IN_Card_Fail;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[6] == 1)
            //    {
            //        sigType = (int)SystemErr.Err_PLC_PCB_Out_Sensor_Fail;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[7] == 1)
            //    {
            //        sigType = (int)SystemErr.Err_PLC_PCB_Out_Card_Fail;
            //        alarm = true;
            //        return true;
            //    }
            //    if (value[11] == 1)
            //    {
            //        sigType = (int)SystemErr.Err_PLC_PC_TimeOut;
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

        /// 获取平台按钮信号
        /// </summary>
        /// <param name="pressDown"></param>
        /// <param name="sigType"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        private bool GetPlatformState(ref bool pressDown1, ref bool pressDown2, ref int err)
        {
            uint ioValue = 0;
            pressDown1 = false;
            pressDown2 = false;
            bool run = false;

            if(global.RCut == null)
            {
                if ((global.LCut.CutState == CutTaskState.CHANGING ||
                    global.LCut.CutState == CutTaskState.CHANGSTART)&& global.IsStart )
                {
                    //换刀状态不允许按台板按钮
                    return true;
                }
            }
            else
            {
                if ((global.LCut.CutState == CutTaskState.CHANGING ||
                    global.LCut.CutState == CutTaskState.CHANGSTART ||
                    global.RCut.CutState == CutTaskState.CHANGING ||
                    global.RCut.CutState == CutTaskState.CHANGSTART) && global.IsStart
                    )
                {
                    //换刀状态不允许按台板按钮
                    return true;
                }
            }

            if (currMachineState == MachineState.OPERATE)
            {
                GetDeviceAxisState(ref run);
                if (run)
                {
                    return true;
                }
            }
            bool ret = global.motion.GetInput(global.systemIO.Input.LeftPlatBtn.index, ref ioValue, ref err);
             if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
            if (ioValue == 1)
            {
                if ((DateTime.Now - leftPlatTime).TotalSeconds > 1)
                {
                    leftPlatTime = DateTime.Now;
                    pressDown1 = true;
                }
            }
            if (global.systemIO.Input.RightPlatBtn.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.RightPlatBtn.index, ref ioValue, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                if (ioValue == 1)
                {
                    if ((DateTime.Now - rightPlatTime).TotalSeconds > 1)
                    {
                        rightPlatTime = DateTime.Now;
                        pressDown2 = true;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// 换刀功能按钮监控
        /// </summary>
        /// <param name="sigType"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool PlatToolChange(ref bool value1 , ref bool value2, ref int err)
        {
            bool ret = true;
            uint ioValue = 0;
            value1 = false;
            value2 = false;
            //运行中
            if(global.IsStart )
            {
                if(!global.IsChangeing)
                return true;
                if(global.IsChangeing && global.systemParameter.ToolChangeMode == 1)
                    return true; 
            }
            else
            {
                if(global.currentPage != CurrentPage.CutterFixturePage)
                    return true;
            }
            //操作中          
			if (global.systemIO.Input.ToolChange.enable)
            {
                global.motion.GetOutput(global.systemIO.Output.ToolChange.index,ref ioValue, ref err);
                if (ioValue == 1)
                {
                    ioValue = 0;
                    ret = global.motion.GetInput(global.systemIO.Input.ToolChange.index, ref ioValue, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (ioValue == 1)
                    {
                        value1 = true;
                        return true;
                    }
                }
            }

            if (global.systemIO.Input.ToolChange2.enable)
            {
                global.motion.GetOutput(global.systemIO.Output.ToolChange2.index, ref ioValue, ref err);
                if (ioValue == 1)
                {
                    ioValue = 0;
                    ret = global.motion.GetInput(global.systemIO.Input.ToolChange2.index, ref ioValue, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    if (ioValue == 1)
                    {
                        value2 = true;
                        return true;
                    }
                }
            }
            return ret;
        }

        /// <summary>
        /// 平台信号处理 现在处于临时对接以前逻辑 后续要完善
        /// </summary>
        /// <param name="sigType"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool PlatformManage(int sigType , ref int err)
        {
            if(currMachineState == MachineState.RUN || currMachineState == MachineState.STOPPING 
               || currMachineState == MachineState.STARTING && global.systemParameter.ManualMode)
            {
                //运行状态下
                //判断平台状态
            }

            //操作中
            if(currMachineState == MachineState.OPERATE)
            {
                //判断平台状态
            }

            return true;
        }

        /// <summary>
        /// 启动设备运行
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool Start(ref int err)
        {
            err = 0;
            /* 硬件模块初始化 
         1.扫码枪   可能有两个
         2.激光测高 可能有两个

         */
            //这里要勾选功能才可以初始化扫码
            if ((global.systemParameter.SubstrateScan || global.systemParameter.TrackScan || global.systemParameter.TransferScan)&& global.leftParameter.EnableScan)
            {
                if (!global.scanner.IsOpen)
                {
                    if (!ScanBorder.InitScan(global.LPlat.PlatName, ref err)) return false;
                }
            }
            if (global.IsDoubleSpindles && (global.systemParameter.SubstrateScan || global.systemParameter.TrackScan || global.systemParameter.TransferScan) && global.rightParameter.EnableScan)
            {
                if (!global.scanner2.IsOpen)
                {
                    //双主轴才可以初始化第二个扫码枪
                    if (!ScanBorder.InitScan(global.RPlat.PlatName, ref err)) return false;
                }
            }
            if (global.IsDoublePlat)
            {
                if (global.systemParameter.EnableLeftPlatform && global.systemParameter.EnableRightPlatform)
                {
                   MyLog.ErrLog(" ERR: 不能同时屏蔽2个平台" ); return false; 
                    
                }
                      if (global.systemParameter.EnableLeftPlatform)
                            {
                                if (!DisablePlateOper(1, ref err)) return false;
                            }
                      if (global.systemParameter.EnableRightPlatform)
                        {
                            if (!DisablePlateOper(2, ref err)) return false;
                        }

            }
            else
            {
                if (global.systemParameter.EnableLeftPlatform)
                {
                    MyLog.ErrLog(" ERR: 单平台不能屏蔽左平台");
                    return false;
                }
            }
           



            //当前启动方法和下面的移动到待机位置方法顺序不能乱
            if (!global.systemParameter.EnableLeftPlatform) global.LCut.Start(ref err);
           if (global.RCut != null && !global.systemParameter.EnableRightPlatform)
            {
                global.RCut.Start(ref err);
            }
            if (!global.systemParameter.EnableLeftPlatform) global.LPlat.Start(ref err);

            if (global.RPlat != null && !global.systemParameter.EnableRightPlatform)
            {
                global.RPlat.Start(ref err);
            }

            global.palletize.Start(ref err);

            //先移动到待机位
            bool ret = MoveToStandby(ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            global.IsStart = true;
            Zmtdm.masterController();
            //在这里开放停止暂停按钮
            global.IsBtnStart = false;
            return true;
        }

        /// <summary>
        /// 屏蔽平台操作
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool DisablePlateOper(int plat,ref int err)
        {
            bool ret = true;
            if(plat==1) //屏蔽左平台
            {
                if (global.systemParameter.CoverPlate)
                {
                    if (global.LPlat != null)
                    { 
                    ret = global.LPlat.CoverClose(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    ret = global.LPlat.CoverDown(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        ret = global.motion.Move(global.systemParameter.iAxisY1, global.systemParameter.OnLineSafePosY1, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err);return false; }
                        ret = global.motion.WaitAxis(global.systemParameter.iAxisY1, global.systemParameter.OnLineSafePosY1, 0.1f, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err);return false; }
                    }
                }

            }
            else if(plat==2)
            {
                if (global.RPlat != null)
                {
                    ret = global.RPlat.CoverClose(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    ret = global.RPlat.CoverDown(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    ret = global.motion.Move(global.systemParameter.iAxisY2, global.systemParameter.OnLineSafePosY2, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    ret = global.motion.WaitAxis(global.systemParameter.iAxisY2, global.systemParameter.OnLineSafePosY2, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }


                }

            }
            return ret;

        }
        /// <summary>
        /// 停止设备运行
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool Stop(ref int err)
        {
            Common.Common.Stop();
            return true;
        }

        /// <summary>
        /// 退出服务
        /// </summary>
        /// <returns></returns>
        public bool ExitService()
        {
            int err = 0;
            _timerDisposed = true;
            m_hadOpenDev = false;
            StopTimer();
            if (m_Timer != null)
              {
                m_Timer.Elapsed -= m_Timer_Elapsed;
                m_Timer.Dispose();
                m_Timer = null;
               }
            Zmtdm.ExitService();
            if (global.systemParameter.spindlesType == SpindlesType.Saw)
            {
                //启动真空泵排水
                if (global.systemIO.Output.VacuumPumpDrainage.enable)
                {
                    bool ret = global.motion.SetOutput(global.systemIO.Output.VacuumPumpDrainage.index, 0, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            return true;
        }

        /// <summary>
        /// 获取信号描述
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public string GetErrDescription(int err)
        {
            return Lang.Error(err);
        }
        private string GetMaChineStateDescription(int index)
        {
            if (Enum.IsDefined(typeof(MachineState), index))
                return Lang.Enum((MachineState)index);
            return index.ToString();
        }
        private void AsyncInvoke(EventHandler<string> handler, object sender, string e)
        {
            Thread thread = new Thread((object parameter) =>
            {
                object[] array = (object[])parameter;
                object s = array[0];
                string ee = (string)array[1];
                handler?.Invoke(s, ee);
            });
            thread.IsBackground = true;
            thread.Name = "EventHandler Async Invoker";
            thread.Start(new object[] { sender, e });
        }

        private void AsyncInvoke(MachineSigType mType,int sType,string msg)
        {
            var handler = RecvEvent;
            if (handler != null)
            {
                //new Thread(() =>
                //{
                    System.Threading.Tasks.Task.Run(() =>
                    {

                        try
                        {
                            handler(mType, sType, msg);
                        }
                        catch (Exception ex)
                        {
                            MyLog.ErrLog(" ERR:" + ex);
                        }
                    });
                
                }
            
          
        }

        /// <summary>
        /// 设备启动时运行到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        private bool MoveToStandby(ref int err)
        {
            bool ret = true;
            string msg = Lang.T("启动失败");
            #region 启动前检查
            if (!global.systemParameter.EnableLeftPlatform)
            {
                ret = global.LCut.HomeCheck(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            if (global.IsDoubleSpindles)
            {
                if (!global.systemParameter.EnableRightPlatform)
                {
                    ret = global.RCut.HomeCheck(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }
            if (global.IsOnLine && !global.systemParameter.ManualMode)
            {
                ret = global.palletize.HomeCheck(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            if (!global.systemParameter.EnableLeftPlatform)
            {
                ret = global.LCut.HomeCheckWait(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            if (global.IsDoubleSpindles)
            {
                if (!global.systemParameter.EnableRightPlatform)
                {
                    ret = global.RCut.HomeCheckWait(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }
            if (global.IsOnLine && !global.systemParameter.ManualMode)
            {
                ret = global.palletize.HomeCheckWait(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            if (!global.systemParameter.EnableLeftPlatform)
            {
                ret = global.LPlat.HomeCheck(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            if (global.RPlat != null && !global.systemParameter.SinglePlatMode && !global.systemParameter.EnableRightPlatform)
            {
               
                ret = global.RPlat.HomeCheck(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            if (!global.systemParameter.EnableLeftPlatform)
            {
                ret = global.LPlat.HomeCheckWait(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            if (global.RPlat != null && !global.systemParameter.SinglePlatMode && !global.systemParameter.EnableRightPlatform)
            {
                ret = global.RPlat.HomeCheckWait(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            #endregion
            #region 待机位操作

            if (!global.systemParameter.EnableLeftPlatform)
            {
                ret = global.LCut.ModuleSafe(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            if (global.IsDoubleSpindles)
            {
                ret = global.RCut.ModuleSafe(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            if (global.IsOnLine && !global.systemParameter.ManualMode)
            {
                ret = global.palletize.ModuleSafe(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            if (!global.systemParameter.EnableLeftPlatform)
            {
                ret = global.LPlat.ModuleSafe(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            if (global.RPlat != null && !global.systemParameter.SinglePlatMode && !global.systemParameter.EnableRightPlatform)
            {
                ret = global.RPlat.ModuleSafe(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            if (!global.systemParameter.EnableLeftPlatform)
            {
                ret = global.LCut.ModuleSafeWait(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            if (global.IsDoubleSpindles)
            {
                if (!global.systemParameter.EnableRightPlatform)
                {
                    ret = global.RCut.ModuleSafeWait(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }
            if (global.IsOnLine && !global.systemParameter.ManualMode && !global.systemParameter.EnableRightPlatform)
            {
                ret = global.palletize.ModuleSafeWait(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }


            if (!global.systemParameter.EnableLeftPlatform)
            {
                ret = global.LPlat.ModuleSafeWait(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            if (global.RPlat != null && !global.systemParameter.SinglePlatMode && !global.systemParameter.EnableRightPlatform)
            {
                ret = global.RPlat.ModuleSafeWait(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }


            #endregion

            #region 移载检查
            //if(global.IsOnLine && !global.systemParameter.ManualMode )
            //{
            //   ret =  global.palletize.PlatCheckByStart(global.LPlat.PlatName,ref err);
            //    if(!ret)
            //    {
            //        //加蜂鸣 亮红灯
            //        Seprays.Core.Control.MessageWindow.ShowDialog("平台检测有料无法正常出料，请先打开安全门处理后再继续启动！", MessageButton.Yes, MessageLevel.Warn);
            //        //关蜂鸣 亮黄灯
            //        return false;
            //    }
            //    if(global.RPlat !=null )
            //    {
            //        ret = global.palletize.PlatCheckByStart(global.RPlat.PlatName, ref err);
            //        if (!ret)
            //        {
            //            //加蜂鸣 亮红灯
            //            Seprays.Core.Control.MessageWindow.ShowDialog("平台检测有料无法正常出料，请先打开安全门处理后再继续启动！", MessageButton.Yes, MessageLevel.Warn);
            //            //关蜂鸣 亮黄灯
            //            return false;
            //        }
            //    }
            //}


            #endregion

            return ret;
        ERR:
            msg += Common.Common.GetErrDescription(err) + "\r\n" + Lang.T("请复位后重新运行软件");
            Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Warn);
            return false;
        }

        /// <summary>
        /// 获取设备轴是否在运动
        /// </summary>
        /// <param name="run"></param>
        private void GetDeviceAxisState(ref bool run)
        {
            run = false;
            bool runState = false;
            int err = 0;
            if (global.systemParameter.iAxisX != -1)
            {
                global.motion.IsStop(global.systemParameter.iAxisX, ref runState, ref err);
                if (!runState)
                {
                    run = true;
                    return;
                }
            }
            if (global.systemParameter.iAxisX2 != -1)
            {
                global.motion.IsStop(global.systemParameter.iAxisX2, ref runState, ref err);
                if (!runState)
                {
                    run = true;
                    return;
                }
            }
            if (global.systemParameter.iAxisY1 != -1)
            {
                global.motion.IsStop(global.systemParameter.iAxisY1, ref runState, ref err);
                if (!runState)
                {
                    run = true;
                    return;
                }
            }
            if (global.systemParameter.iAxisY2 != -1)
            {
                global.motion.IsStop(global.systemParameter.iAxisY2, ref runState, ref err);
                if (!runState)
                {
                    run = true;
                    return;
                }
            }
            if (global.systemParameter.iAxisZ != -1)
            {
                global.motion.IsStop(global.systemParameter.iAxisZ, ref runState, ref err);
                if (!runState)
                {
                    run = true;
                    return;
                }
            }
            if (global.systemParameter.iAxisZ2 != -1)
            {
                global.motion.IsStop(global.systemParameter.iAxisZ2, ref runState, ref err);
                if (!runState)
                {
                    run = true;
                    return;
                }
            }
            if (global.systemParameter.iAxisMZ != -1)
            {
                global.motion.IsStop(global.systemParameter.iAxisMZ, ref runState, ref err);
                if (!runState)
                {
                    run = true;
                    return;
                }
            }
            return;
        }

        /// <summary>
        /// 检查运行过程中是否存在提示窗口
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool WindowAlive()
        {
           bool value = false;
            if (global.IsStart)
            {
                foreach (Window item in Application.Current.Windows)
                {
                    if (item is Seprays.Core.Control.MessageWindow)
                    {
                        value = true;
                        break;
                    }

                    if (item is ManualWindow)
                    {
                        value = true;
                        break;
                    }

                }
            }

            return value;
        }

    }

    /// <summary>
    /// 设备安全类信号
    /// </summary>
    public enum MachineSigType
    {
        /// <summary>
        /// 暂停信号
        /// </summary>
        PAUSE,

        /// <summary>
        /// 恢复暂停信号
        /// </summary>
        RESUME,

        /// <summary>
        /// 急停信号
        /// </summary>
        EMERG,

        /// <summary>
        /// 解除急停
        /// </summary>
        CLOSE_EMERG,

        /// <summary>
        /// 左平台按钮信号
        /// </summary>
        LEFTPLAT,

        /// <summary>
        /// 右平台按钮信号
        /// </summary>
        RIGHTPLAT,

        /// <summary>
        /// 主轴报警
        /// </summary>
        SPINDLE,

        /// <summary>
        /// 安全门打开
        /// </summary>
        SAFEDOOR_OPEN,

        /// <summary>
        /// 安全门关闭
        /// </summary>
        SAFEDOOR_CLOSE,

        /// <summary>
        /// 安全光栅被触发
        /// </summary>
        GRATING_OnLine_OPEN,

        /// <summary>
        /// 安全光栅恢复
        /// </summary>
        GRATING_OnLine_CLOSE,

        /// <summary>
        /// 安全光栅被触发
        /// </summary>
        GRATING_LEFT_OPEN,

        /// <summary>
        /// 安全光栅恢复
        /// </summary>
        GRATING_LEFT_CLOSE,

        /// <summary>
        /// 安全光栅被触发
        /// </summary>
        GRATING_RIGHT_OPEN,

        /// <summary>
        /// 安全光栅恢复
        /// </summary>
        GRATING_RIGHT_CLOSE,

        /// <summary>
        /// PLC暂停类型报警
        /// </summary>
        PLC_PAUSE,

        /// <summary>
        /// 启动
        /// </summary>
        START,

        /// <summary>
        /// 停止
        /// </summary>
        STOP,
    }

}
