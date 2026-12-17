using Seprays.Model.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Seprays.Core;
using Seprays.Core.ThreadManage;
using Seprays.Cutting.Interface;
using Seprays.Model;

namespace ZMSYSTEM.Services
{
    public class SpindleService
    {
        private const string ThisFile = "SpindleService";

        public static DateTime leftSpTime = DateTime.Now;
        public static DateTime rightSpTime = DateTime.Now;
        public static DateTime leftSpStandbyTime = DateTime.Now;
        public static DateTime rightSpStandbyTime = DateTime.Now;
        public static DateTime dustStandbyTime = DateTime.Now;
        public static bool leftSpStandby = false;
        public static bool rightSpStandby = false;
        private static string spindleStatusTask => Lang.T("主轴状态管理任务");
        private static string run1 => Lang.T("-->运行:");
        private static string spindleServiceStart => Lang.T("-->主轴状态管理服务开始运行");
        private static string spindleManagementException => Lang.T("-->主轴管理异常");

        private static string spinWaitTimeOut => Lang.T("主轴待速超时切割主轴怠速");
        private static string sawWaitTimeOut => Lang.T("锯片待速超时切割主轴怠速");
        private static string spinStopTimeOut => Lang.T("主轴待机超时停止主轴运转");
        private static string sawStopTimeOut => Lang.T("锯片待机超时停止主轴运转.");
        private static string spinWaitTimeOutSlow => Lang.T("主轴待速超时切割主轴怠速");
        private static string sawWaitTimeOutSlow => Lang.T("锯片待速超时切锯片怠速.");
        private static string spinWaitTimeOutStop => Lang.T("主轴待机超时停止主轴运转");
        private static string sawWaitTimeOutStop => Lang.T("锯片待机超时停止主轴运转.");
        private static string spinTimeOutLeft => Lang.T("主轴待速超时切割左主轴怠速..");
        private static string sawTimeOutLeft => Lang.T("锯片待速超时切割左锯片怠速");
        private static string spinTimeOutLeftRun => Lang.T("主轴待机超时停止左主轴运转.");
        private static string sawTimeOutLeftRun => Lang.T("锯片待机超时停止左锯片运转");
        private static string spinTimeOutRight => Lang.T("主轴待速超时切割右主轴怠速..");
        private static string sawTimeOutRight => Lang.T("锯片待速超时切割右锯片怠速");
        private static string spinTimeOutRightRun => Lang.T("主轴待机超时停止右主轴运转.");
        private static string sawTimeOutRightRun => Lang.T("锯片待机超时停止右锯片运转");
        private static string sawSpinTimeOutIdle => Lang.T("主轴、锯片待速超时切左锯片怠速");
        private static string sawSpinTimeOutStop => Lang.T("主轴、锯片待机超时停止运转");

        /// <summary>
        /// 启动服务
        /// </summary>
        /// <returns></returns>
        public static bool StartService()
        {
            leftSpTime = DateTime.Now;
            rightSpTime = DateTime.Now;
            leftSpStandbyTime = DateTime.Now;
            rightSpStandbyTime = DateTime.Now;
            leftSpStandby = false;
            rightSpStandby = false;
            dustStandbyTime = DateTime.Now;
            global.LCut.SpLowSpeed = false;
           if(global.RCut != null)
            global.RCut.SpLowSpeed = false;
            global.dustStandby = false;

            global.SpindlesTask.CreateTask(spindleStatusTask, SpindlesThread);
            global.SpindlesTask.StartTask();
            return true;
        }
        /// <summary>
        /// 用于解决暂停后主轴状态问题
        /// </summary>
        public static void InitState()
        {
            leftSpTime = DateTime.Now;
            rightSpTime = DateTime.Now;
            leftSpStandbyTime = DateTime.Now;
            rightSpStandbyTime = DateTime.Now;
            dustStandbyTime = DateTime.Now;
        }

        /// <summary>
        /// 主轴管理
        /// </summary>
        public static void SpindlesThread()
        {
            Common.Common.WriteMessage(true, ThisFile, "SpindlesThread", (int)SystemErr.Err_None, run1 + spindleServiceStart);
            bool ret = true;
            int err = 0;
            try
            {
                global.SpindlesTask.TokenSource.Token.Register(Thread.CurrentThread.Interrupt);
                while (global.RunFlag)
                {
                    //双主轴模式
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter ||
                        global.systemParameter.spindlesType == SpindlesType.DoubleSaw)
                    {
                        ret = SpindleService.SpindleManageByDouble(ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }
                    else if (global.systemParameter.spindlesType == SpindlesType.Cutter ||
                            global.systemParameter.spindlesType == SpindlesType.Saw)
                    {
                        ret = SpindleService.SpindleManageBySingle(ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }
                    else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                    {
                        ret = SpindleService.SpindleManageBySaw_Mill(ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }
                    DustManagement();
                    Thread.Sleep(500);
                }
                return;

            ERR:
                global.RunFlag = false;
                if (!global.IsEmerg && !global.isStoping)
                {
                    string msg = Common.Common.GetErrDescription(err);
                    if (string.IsNullOrEmpty(msg))
                    {
                        msg = "Spindle idle switching failed";
                    }
                    Common.Common.WriteMessage(false, ThisFile, "SpindlesThread", err, run1 + spindleManagementException + msg);
                    //AbnormalExitThread(msg);
                }
            }
            catch (ThreadInterruptedException e)
            {
                MyLog.ErrLog(" ERR:" + e);
                //Thread.CurrentThread.Interrupt();
                // Common.Common.WriteMessage(false, ThisFile, "SpindlesThread", (int)SystemErr.Err_SpindlesTask_FAIL, "-->ThreadInterruptedException:" + e.Message);
            }
            catch (Exception ex)
            {
                Common.Common.WriteMessage(false, ThisFile, "SpindlesThread", (int)SystemErr.Err_SpindlesTask_FAIL, "-->Exception:" + ex.Message);
                //AbnormalExitThread(ex.Message);
            }

        }

        /// <summary>
        /// 单主轴管理
        /// </summary>
        /// <returns></returns>
        public static bool SpindleManageBySingle(ref int err)
        {
            err = 0;
            bool ret = true;
            if (!global.IsPause)
            {
                if (global.RCut != null)
                {
                    if ((global.LCut.CutState == CutTaskState.IDEL || global.LCut.CutState == CutTaskState.COMPLETED) &&
                       (global.RCut.CutState == CutTaskState.IDEL || global.RCut.CutState == CutTaskState.COMPLETED))
                    {

                        //开始计时 进入主轴怠速状态
                        if ((DateTime.Now - leftSpTime).TotalSeconds > global.systemParameter.SpLowTime && !global.LCut.SpLowSpeed)
                        {
                            if (global.LPlat.CurrPlatPos == Seprays.Platform.PlatPos.SafePos &&
                                global.RPlat.CurrPlatPos == Seprays.Platform.PlatPos.SafePos)
                            {
                                //降速
                                global.LCut.SpLowSpeed = true;
                                global.RCut.SpLowSpeed = true;
                                leftSpTime = DateTime.Now;
                                rightSpTime = DateTime.Now;
                                if (global.systemParameter.spindlesType == SpindlesType.Cutter)
                                {
                                    Common.Common.WriteMessage(true, ThisFile, "SpindleManageBySingle", (int)SystemErr.Err_None, spinWaitTimeOut);
                                    ret = global.LCut.SwitchChiefAxisSpeed(CutterType.Milling, true, ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                }
                                else if (global.systemParameter.spindlesType == SpindlesType.Saw)
                                {
                                    Common.Common.WriteMessage(true, ThisFile, "SpindleManageBySingle", (int)SystemErr.Err_None, sawWaitTimeOut);
                                    ret = global.LCut.SwitchChiefAxisSpeed(CutterType.Saw, true, ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                }
                            }
                        }
                        else if ((DateTime.Now - leftSpStandbyTime).TotalMinutes > global.systemParameter.SpindleStandbyTime && !leftSpStandby)
                        {
                            if (global.LPlat.CurrPlatPos == Seprays.Platform.PlatPos.SafePos ||
                                global.RPlat.CurrPlatPos == Seprays.Platform.PlatPos.SafePos)
                            {
                                leftSpStandby = true;
                                rightSpStandby = true;
                                leftSpStandbyTime = DateTime.Now;
                                rightSpStandbyTime = DateTime.Now;
                                if (global.systemParameter.spindlesType == SpindlesType.Cutter)
                                {
                                    Common.Common.WriteMessage(true, ThisFile, "SpindleManageBySingle", (int)SystemErr.Err_None, spinStopTimeOut);
                                    ret = global.LCut.ChiefAxisStop(CutterType.Milling, ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                }
                                else if (global.systemParameter.spindlesType == SpindlesType.Saw)
                                {
                                    Common.Common.WriteMessage(true, ThisFile, "SpindleManageBySingle", (int)SystemErr.Err_None, sawStopTimeOut);
                                    ret = global.LCut.ChiefAxisStop(CutterType.Saw, ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                }
                            }
                        }
                    }
                    else
                    {
                        leftSpTime = DateTime.Now;
                        global.LCut.SpLowSpeed = false;
                        global.RCut.SpLowSpeed = false;
                        leftSpStandby = false;
                        rightSpStandby = false;
                        leftSpStandbyTime = DateTime.Now;
                        rightSpStandbyTime = DateTime.Now;
                    }
                }
                else
                {
                    if (global.LCut.CutState == CutTaskState.IDEL)
                    {
                        //开始计时 进入主轴怠速状态
                        if ((DateTime.Now - leftSpTime).TotalSeconds > global.systemParameter.SpLowTime && !global.LCut.SpLowSpeed)
                        {
                            if (global.LPlat.CurrPlatPos == Seprays.Platform.PlatPos.SafePos )
                            {
                                global.LCut.SpLowSpeed = true;
                                leftSpTime = DateTime.Now;
                                rightSpTime = DateTime.Now;
                                if (global.systemParameter.spindlesType == SpindlesType.Cutter)
                                {
                                    Common.Common.WriteMessage(true, ThisFile, "SpindleManageBySingle", (int)SystemErr.Err_None, spinWaitTimeOutSlow);
                                    ret = global.LCut.SwitchChiefAxisSpeed(CutterType.Milling, true, ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                }
                                else if (global.systemParameter.spindlesType == SpindlesType.Saw)
                                {
                                    Common.Common.WriteMessage(true, ThisFile, "SpindleManageBySingle", (int)SystemErr.Err_None, sawWaitTimeOutSlow);
                                    ret = global.LCut.SwitchChiefAxisSpeed(CutterType.Saw, true, ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                }
                            }
                        }
                        else if ((DateTime.Now - leftSpStandbyTime).TotalMinutes > global.systemParameter.SpindleStandbyTime && !leftSpStandby)
                        {
                            if (global.LPlat.CurrPlatPos == Seprays.Platform.PlatPos.SafePos)
                            {
                                leftSpStandby = true;
                                rightSpStandby = true;
                                leftSpStandbyTime = DateTime.Now;
                                rightSpStandbyTime = DateTime.Now;
                                if (global.systemParameter.spindlesType == SpindlesType.Cutter)
                                {
                                    Common.Common.WriteMessage(true, ThisFile, "SpindleManageBySingle", (int)SystemErr.Err_None, spinWaitTimeOutStop);
                                    ret = global.LCut.ChiefAxisStop(CutterType.Milling, ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                }
                                else if (global.systemParameter.spindlesType == SpindlesType.Saw)
                                {
                                    Common.Common.WriteMessage(true, ThisFile, "SpindleManageBySingle", (int)SystemErr.Err_None, sawWaitTimeOutStop);
                                    ret = global.LCut.ChiefAxisStop(CutterType.Saw, ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                }
                            }
                        }
                    }
                    else
                    {
                        leftSpTime = DateTime.Now;
                        global.LCut.SpLowSpeed = false;
                        if (global.RCut != null)
                            global.RCut.SpLowSpeed = false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// 双主轴
        /// </summary>
        /// <returns></returns>
        public static bool SpindleManageByDouble( ref int err)
        {
            err = 0;
            bool ret = true;
            //if (global.IsPause)
            //{
            //    //开始计时 进入主轴怠速状态
            //    if ((DateTime.Now - leftSpTime).TotalSeconds > global.systemParameter.SpLowTime ||
            //        (DateTime.Now - rightSpTime).TotalSeconds > global.systemParameter.SpLowTime)
            //    {
            //        //降速
            //        global.LCut.SpLowSpeed = true;
            //        global.RCut.SpLowSpeed = true;
            //        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            //        {
            //            ret = global.LCut.SwitchChiefAxisSpeed(CutterType.Milling, true, ref err);
            //            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            //            ret = global.RCut.SwitchChiefAxisSpeed(CutterType.Milling, true, ref err);
            //            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            //        }
            //        else if (global.systemParameter.spindlesType == SpindlesType.DoubleSaw)
            //        {
            //            ret = global.LCut.SwitchChiefAxisSpeed(CutterType.Saw, true, ref err);
            //            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            //            ret = global.RCut.SwitchChiefAxisSpeed(CutterType.Saw, true, ref err);
            //            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            //        }
            //    }
            //}
            //else
            if (!global.IsPause)
            {
                if (global.LCut.CutState == CutTaskState.IDEL || global.LCut.CutState == CutTaskState.COMPLETED)
                {
                    if ((DateTime.Now - leftSpTime).TotalSeconds > global.systemParameter.SpLowTime)
                    {
                        if (global.LPlat.CurrPlatPos == Seprays.Platform.PlatPos.SafePos && !global.LCut.SpLowSpeed)
                        {
                            //降速
                            global.LCut.SpLowSpeed = true;
                            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                            {
                                Common.Common.WriteMessage(true, ThisFile, "SpindleManageByDouble", (int)SystemErr.Err_None, spinTimeOutLeft);
                                ret = global.LCut.SwitchChiefAxisSpeed(CutterType.Milling, true, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            }
                            else if (global.systemParameter.spindlesType == SpindlesType.DoubleSaw)
                            {
                                Common.Common.WriteMessage(true, ThisFile, "SpindleManageByDouble", (int)SystemErr.Err_None, sawTimeOutLeft);
                                ret = global.LCut.SwitchChiefAxisSpeed(CutterType.Saw, true, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            }
                        }
                    }
                    else if ((DateTime.Now - leftSpStandbyTime).TotalMinutes > global.systemParameter.SpindleStandbyTime && !leftSpStandby && global.systemParameter.SpindleStandbyTime > 0)
                    {
                        if (global.LPlat.CurrPlatPos == Seprays.Platform.PlatPos.SafePos)
                        {
                            leftSpStandby = true;
                            leftSpStandbyTime = DateTime.Now;
                            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                            {
                                Common.Common.WriteMessage(true, ThisFile, "SpindleManageByDouble", (int)SystemErr.Err_None, spinTimeOutLeftRun);
                                ret = global.LCut.ChiefAxisStop(CutterType.Milling, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            }
                            else if (global.systemParameter.spindlesType == SpindlesType.DoubleSaw)
                            {
                                Common.Common.WriteMessage(true, ThisFile, "SpindleManageByDouble", (int)SystemErr.Err_None, sawTimeOutLeftRun);
                                ret = global.LCut.ChiefAxisStop(CutterType.Saw, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            }
                        }
                    }
                }
                else
                {
                    leftSpTime = DateTime.Now;
                    leftSpStandbyTime = DateTime.Now;
                    leftSpStandby = false;
                    global.LCut.SpLowSpeed = false;
                }

                if (global.RCut.CutState == CutTaskState.IDEL || global.RCut.CutState == CutTaskState.COMPLETED)
                {

                    if ((DateTime.Now - rightSpTime).TotalSeconds > global.systemParameter.SpLowTime)
                    {
                        if (global.RPlat.CurrPlatPos == Seprays.Platform.PlatPos.SafePos && !global.RCut.SpLowSpeed)
                        {
                            //降速
                            global.RCut.SpLowSpeed = true;
                            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                            {
                                Common.Common.WriteMessage(true, ThisFile, "SpindleManageByDouble", (int)SystemErr.Err_None, spinTimeOutRight);
                                ret = global.RCut.SwitchChiefAxisSpeed(CutterType.Milling, true, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            }
                            else if (global.systemParameter.spindlesType == SpindlesType.DoubleSaw)
                            {
                                Common.Common.WriteMessage(true, ThisFile, "SpindleManageByDouble", (int)SystemErr.Err_None, sawTimeOutRight);
                                ret = global.RCut.SwitchChiefAxisSpeed(CutterType.Saw, true, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            }
                        }
                    }
                    else if ((DateTime.Now - rightSpStandbyTime).TotalMinutes > global.systemParameter.SpindleStandbyTime && !rightSpStandby && global.systemParameter.SpindleStandbyTime > 0)
                    {
                        if (global.RPlat.CurrPlatPos == Seprays.Platform.PlatPos.SafePos)
                        {
                            rightSpStandby = true;
                            rightSpStandbyTime = DateTime.Now;
                            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                            {
                                Common.Common.WriteMessage(true, ThisFile, "SpindleManageByDouble", (int)SystemErr.Err_None, spinTimeOutRightRun);
                                ret = global.RCut.ChiefAxisStop(CutterType.Milling, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            }
                            else if (global.systemParameter.spindlesType == SpindlesType.DoubleSaw)
                            {
                                Common.Common.WriteMessage(true, ThisFile, "SpindleManageByDouble", (int)SystemErr.Err_None, sawTimeOutRightRun);
                                ret = global.RCut.ChiefAxisStop(CutterType.Saw, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            }
                        }
                    }
                }
                else
                {
                    rightSpTime = DateTime.Now;
                    global.RCut.SpLowSpeed = false;
                    rightSpStandby = false;
                    rightSpStandbyTime = DateTime.Now;
                }
            }

            return true;
        }

        /// <summary>
        /// 铣刀锯片一体机 -- 当前两种主轴暂未完全分离管理
        /// </summary>
        /// <returns></returns>
        public static bool SpindleManageBySaw_Mill(ref int err)
        {
            err = 0;
            bool ret = true;
            if (!global.IsPause)
            {
                if (global.RCut != null)
                {
                    if ((global.LCut.CutState == CutTaskState.IDEL || global.LCut.CutState == CutTaskState.COMPLETED) &&
                        (global.RCut.CutState == CutTaskState.IDEL || global.RCut.CutState == CutTaskState.COMPLETED))
                    {
                        //开始计时 进入主轴怠速状态
                        if ((DateTime.Now - leftSpTime).TotalSeconds > global.systemParameter.SpLowTime && global.systemParameter.SpindleStandbyTime > 0 && (!global.LCut.SpLowSpeed || !global.RCut.SpLowSpeed))
                        {
                            if (global.LPlat.CurrPlatPos == Seprays.Platform.PlatPos.SafePos &&
                                global.RPlat.CurrPlatPos == Seprays.Platform.PlatPos.SafePos)
                            {
                                //降速
                                global.LCut.SpLowSpeed = true;
                                if (global.RCut != null)
                                {
                                    global.RCut.SpLowSpeed = true;
                                }
                                Common.Common.WriteMessage(true, ThisFile, "SpindleManageBySaw_Mill", (int)SystemErr.Err_None, sawSpinTimeOutIdle);
                                ret = global.LCut.SwitchChiefAxisSpeed(CutterType.Milling, true, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                ret = global.LCut.SwitchChiefAxisSpeed(CutterType.Saw, true, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            }
                        }
                        else if (((DateTime.Now - leftSpStandbyTime).TotalMinutes > global.systemParameter.SpindleStandbyTime || (DateTime.Now - rightSpStandbyTime).TotalMinutes > global.systemParameter.SpindleStandbyTime)
                          && (!leftSpStandby || !rightSpStandby) && global.systemParameter.SpindleStandbyTime > 0)
                        {
                            if (global.LPlat.CurrPlatPos == Seprays.Platform.PlatPos.SafePos &&
                                global.RPlat.CurrPlatPos == Seprays.Platform.PlatPos.SafePos)
                            {
                                leftSpStandby = true;
                                rightSpStandby = true;
                                leftSpStandbyTime = DateTime.Now;
                                rightSpStandbyTime = DateTime.Now;
                                Common.Common.WriteMessage(true, ThisFile, "SpindleManageBySaw_Mill", (int)SystemErr.Err_None, sawSpinTimeOutStop);
                                if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                                {
                                    ret = global.LCut.ChiefAxisStop(CutterType.Milling, ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                    ret = global.LCut.ChiefAxisStop(CutterType.Saw, ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                }
                            }
                        }
                    }
                    else
                    {
                        leftSpTime = DateTime.Now;
                        rightSpTime = DateTime.Now;
                        global.LCut.SpLowSpeed = false;
                        global.RCut.SpLowSpeed = false;
                        leftSpStandby = false;
                        rightSpStandby = false;
                        leftSpStandbyTime = DateTime.Now;
                        rightSpStandbyTime = DateTime.Now;
                    }
                }
                else
                {
                    if (global.LCut.CutState == CutTaskState.IDEL || global.LCut.CutState == CutTaskState.COMPLETED)
                    {
                        //开始计时 进入主轴怠速状态
                        if ((DateTime.Now - leftSpTime).TotalSeconds > global.systemParameter.SpLowTime && !global.LCut.SpLowSpeed)
                        {
                            if (global.LPlat.CurrPlatPos == Seprays.Platform.PlatPos.SafePos )
                            {
                                global.LCut.SpLowSpeed = true;
                                if (global.RCut != null)
                                {
                                    global.RCut.SpLowSpeed = true;
                                }
                                Common.Common.WriteMessage(true, ThisFile, "SpindleManageBySaw_Mill", (int)SystemErr.Err_None, sawSpinTimeOutIdle);
                                ret = global.LCut.SwitchChiefAxisSpeed(CutterType.Milling, true, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                ret = global.LCut.SwitchChiefAxisSpeed(CutterType.Saw, true, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            }
                        }
                        else if ((DateTime.Now - leftSpStandbyTime).TotalMinutes > global.systemParameter.SpindleStandbyTime
                    && !leftSpStandby && global.systemParameter.SpindleStandbyTime > 0)
                        {
                            if (global.LPlat.CurrPlatPos == Seprays.Platform.PlatPos.SafePos)
                            {
                                leftSpStandby = true;
                                rightSpStandby = true;
                                leftSpStandbyTime = DateTime.Now;
                                rightSpStandbyTime = DateTime.Now;
                                Common.Common.WriteMessage(true, ThisFile, "SpindleManageBySaw_Mill", (int)SystemErr.Err_None, sawSpinTimeOutStop);
                                if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                                {
                                    ret = global.LCut.ChiefAxisStop(CutterType.Milling, ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                    ret = global.LCut.ChiefAxisStop(CutterType.Saw, ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                                }
                            }
                        }
                    }
                    else
                    {
                        leftSpTime = DateTime.Now;
                        global.LCut.SpLowSpeed = false;
                        leftSpStandby = false;
                        rightSpStandby = false;
                        leftSpStandbyTime = DateTime.Now;
                        rightSpStandbyTime = DateTime.Now;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// 集尘机待机时长管理
        /// </summary>
        /// <returns></returns>
        public static void DustManagement()
        {
            if (global.IsPause)
            {
                //开始计时 进入主轴怠速状态
                if ((DateTime.Now - dustStandbyTime).TotalMinutes > global.systemParameter.DustStandbyDelay && !global.dustStandby && global.systemParameter.AutoPrecipitron)
                {
                    //降速
                    global.dustStandby = true;
                    dustStandbyTime = DateTime.Now;
                    Common.Common.DustCollector(true, false, false);
                    Common.Common.WriteMessage(true, ThisFile, "DustManagement", (int)SystemErr.Err_None, Lang.T("自动左集尘机怠速"));
                    if (global.IsDoubleSpindles || (global.systemIO.Output.DustControl2.enable && global.systemParameter.DustModel == DustType.UP_DOWN))
                    {
                        Common.Common.DustCollector(false, false, false);
                        Common.Common.WriteMessage(true, ThisFile, "DustManagement", (int)SystemErr.Err_None, Lang.T("自动左集尘机怠速"));
                    }
                   
                }
            }
            else
            {
                if (global.RCut != null)
                {
                    if ((global.LCut.CutState == CutTaskState.IDEL && global.RCut.CutState == CutTaskState.IDEL)
                      ||(global.LCut.CutState == CutTaskState.IDEL && global.RCut.CutState == CutTaskState.COMPLETED)
                      || (global.LCut.CutState == CutTaskState.COMPLETED && global.RCut.CutState == CutTaskState.IDEL)
                      || (global.LCut.CutState == CutTaskState.COMPLETED && global.RCut.CutState == CutTaskState.COMPLETED))
                    {
                        
                        //开始计时 进入集尘怠速状态
                        if ((DateTime.Now - dustStandbyTime).TotalMinutes > global.systemParameter.DustStandbyDelay && !global.dustStandby && global.systemParameter.AutoPrecipitron)
                        {
                            global.dustStandby = true;
                            dustStandbyTime = DateTime.Now;
                            Common.Common.DustCollector(true, false, false);
                            Common.Common.WriteMessage(true, ThisFile, "DustManagement", (int)SystemErr.Err_None, Lang.T("自动左集尘机怠速"));
                            if (global.IsDoubleSpindles || (global.systemIO.Output.DustControl2.enable && global.systemParameter.DustModel == DustType.UP_DOWN))
                            {
                                Common.Common.DustCollector(false, false, false);
                                Common.Common.WriteMessage(true, ThisFile, "DustManagement", (int)SystemErr.Err_None, Lang.T("自动左集尘机怠速"));
                            }
                        }
                    }
                    else
                    {
                        dustStandbyTime = DateTime.Now;
                    }

                }
                else
                {
                    if ((global.LCut.CutState == CutTaskState.IDEL)|| (global.LCut.CutState == CutTaskState.COMPLETED))
                    {
                        //开始计时 进入主轴怠速状态
                        if ((DateTime.Now - dustStandbyTime).TotalMinutes > global.systemParameter.DustStandbyDelay && !global.dustStandby && global.systemParameter.AutoPrecipitron)
                        {
                            global.dustStandby = true;
                            dustStandbyTime = DateTime.Now;
                            Common.Common.DustCollector(true, false, false);
                            if (global.systemIO.Output.DustControl2.enable && global.systemParameter.DustModel == DustType.UP_DOWN)
                            {
                                Common.Common.DustCollector(false, false, false);
                                Common.Common.WriteMessage(true, ThisFile, "DustManagement", (int)SystemErr.Err_None, Lang.T("自动左集尘机怠速"));
                            }
                        }
                    }
                    else
                    {
                        dustStandbyTime = DateTime.Now;
                    }

                }
            }

        }
    }
}
