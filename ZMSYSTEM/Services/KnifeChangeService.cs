using Seprays.Model.Localization;
using Seprays.Core;
using Seprays.Core.Control;
using Seprays.Cutting.Interface;
using Seprays.Model;
using Seprays.Platform;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using ZMSYSTEM.Control;
using ZMSYSTEM.UI;

namespace ZMSYSTEM.Services
{
    /// <summary>
    /// 换刀服务
    /// </summary>
    public class KnifeChangeService
    {
        private const string ThisFile = "KnifeChangeService";
        private static string toolChangeTask => Lang.T("换刀任务");
        private static string run1 => Lang.T("-->运行:");
        private static string toolChangeStart => Lang.T("-->换刀任务开始运行");
        private static string toolChangeServer => run1 + toolChangeStart;
        private static string changeCutFinish => Lang.T("换刀完成");
        private static string bladeChangeFail => Lang.T("-->换刀任务失败");
        private static string manualToolChangeWarning => Lang.T("刀具已达到使用寿命，请手动进行换刀！请注意手动换刀时会关闭平台盖板,请注意安全和确认产品摆放OK！");
        private static string autoToolChanging => Lang.T("正在自动换刀中 . . .");
        private static string leftPlatformToolChangeWarning => Lang.T("将使用左平台进行换刀操作，请确认左平台无产品、或产品摆放OK。在点击 YES 后会关闭盖板推入平台！");
        private static string rightPlatformToolChangeWarning => Lang.T("将使用右平台进行换刀操作，请确认右平台无产品、或产品摆放OK。在点击 YES 后会关闭盖板推入平台！");
        private static string run2 => Lang.T("-->运行:-->");
        private static string toolInventoryEmpty => Lang.T("刀具库存为零，请先添加刀具库存！");
        private static string cutterAutoChangeFailed => Lang.T("自动换刀失败");
        private static string twoToOne => Lang.T("2合一模式不使用右平台换到.");

        /// <summary>
        /// 启动服务
        /// </summary>
        /// <returns></returns>
        public static bool StartService()
        {
            global.ChangeTask.CreateTask(toolChangeTask, ChangeToolThread);
            global.ChangeTask.StartTask();
            return true;
        }

        /// <summary>
        /// 换刀任务  --待抽出封装 目前代码重复较多
        /// </summary>
        public static void ChangeToolThread()
        {
            Common.Common.WriteMessage(true, ThisFile, "ChangeToolThread", (int)SystemErr.Err_None, toolChangeServer);
            bool ret = true;
            int err = 0;
            string msg = "";
            bool updateRight = false;
            CutterType cutter = CutterType.Milling;
            global.Change = false;
            global.IsChangeing = false;
            try
            {
                global.ChangeTask.TokenSource.Token.Register(Thread.CurrentThread.Interrupt);
                while (global.RunFlag)
                {
                    if (global.Change)
                    {
                        global.IsChangeing = true;
                        global.Change = false;
                        updateRight = false;
                        if (global.LCut.CutState == CutTaskState.CHANGSTART)
                        {
                            cutter = global.LCut.CutterChange;
                            global.LCut.CutState = CutTaskState.CHANGING;
                            //在线机换刀
                            if (global.IsOnLine && !global.systemParameter.ManualMode)
                            {
                                if (global.LCut.CutterChange == CutterType.Saw)
                                {
                                    //锯片只能手动换刀
                                    ret = ManualChangeBySingle(true, CutterType.Saw, ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                }
                                if (global.LCut.CutterChange == CutterType.Milling)
                                {
                                    if (global.systemParameter.ToolChangeMode == 1)
                                    {
                                        if (global.IsDoubleSpindles)
                                        {
                                            ret = AutoChangeForDouble(true, ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        }
                                        else
                                        {
                                            ret = AutoChangeByOnLine(true, ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        }
                                    }
                                    else
                                    {
                                        //手动换刀
                                        ret = ManualChangeBySingle(true, CutterType.Milling, ref err);
                                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    }
                                }
                            }
                            else if (!global.IsOnLine || global.systemParameter.ManualMode)
                            {
                                //离线模式换刀
                                if (global.LCut.CutterChange == CutterType.Cutter_Saw || global.LCut.CutterChange == CutterType.Milling)
                                {
                                    //自动换刀
                                    if (global.systemParameter.ToolChangeMode == 1)
                                    {
                                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                        {
                                            ret = AutoChangeForDouble(true, ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        }
                                        else
                                        {
                                            ret = AutoChangeByOffLine(true, ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        }
                                    }
                                    else
                                    {
                                        //手动换刀
                                        ret = ManualChangeBySingle(true, CutterType.Milling, ref err);
                                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    }
                                    if (global.LCut.CutterChange == CutterType.Cutter_Saw)
                                    {
                                        //锯片只能手动换刀
                                        ret = ManualChangeBySingle(true, CutterType.Saw, ref err);
                                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    }
                                }
                                else if (global.LCut.CutterChange == CutterType.Saw)
                                {
                                    //锯片只能手动换刀
                                    ret = ManualChangeBySingle(true, CutterType.Saw, ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                }
                            }
                        }

                        //这里为双主轴逻辑预留 不能用 else if 也不能同步换刀 要做安全避让
                        if (global.RPlat != null && global.RCut.CutState == CutTaskState.CHANGSTART)
                        {
                            cutter = global.RCut.CutterChange;
                            global.RCut.CutState = CutTaskState.CHANGING;
                            if (global.IsDoubleSpindles)
                            {
                                updateRight = true;
                            }
                            //在线机换刀
                            if (global.IsOnLine && !global.systemParameter.ManualMode)
                            {
                                if (global.RCut.CutterChange == CutterType.Saw)
                                {
                                    //锯片只能手动换刀
                                    ret = ManualChangeBySingle(false, CutterType.Saw, ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                }
                                if (global.RCut.CutterChange == CutterType.Milling)
                                {
                                    if (global.systemParameter.ToolChangeMode == 1)
                                    {
                                        if (global.IsDoubleSpindles)
                                        {
                                            ret = AutoChangeForDouble(false, ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        }
                                        else
                                        {
                                            ret = AutoChangeByOnLine(false, ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        }
                                    }
                                    else
                                    {
                                        ret = ManualChangeBySingle(false, CutterType.Milling, ref err);
                                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    }
                                }
                            }
                            else if (!global.IsOnLine || global.systemParameter.ManualMode)
                            {
                                //离线模式换刀
                                if (global.RCut.CutterChange == CutterType.Cutter_Saw || global.RCut.CutterChange == CutterType.Milling)
                                {
                                    //自动换刀
                                    if (global.systemParameter.ToolChangeMode == 1)
                                    {
                                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                        {
                                            ret = AutoChangeForDouble(false, ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        }
                                        else
                                        {
                                            ret = AutoChangeByOffLine(false, ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        }
                                    }
                                    else
                                    {
                                        //手动换刀
                                        ret = ManualChangeBySingle(false, CutterType.Milling, ref err);
                                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    }
                                    if (global.RCut.CutterChange == CutterType.Cutter_Saw)
                                    {
                                        //锯片只能手动换刀
                                        ret = ManualChangeBySingle(false, CutterType.Saw, ref err);
                                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    }
                                }
                                else if (global.RCut.CutterChange == CutterType.Saw)
                                {
                                    //锯片只能手动换刀
                                    ret = ManualChangeBySingle(false, CutterType.Saw, ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                }
                            }
                        }


                        //换刀完成 更新数据
                        if (updateRight)
                        {
                            if (cutter == CutterType.Milling)
                            {
                                global.systemParameter.CurSegmentNuber2 = 1;
                                global.systemParameter.CutterLength2 = 0;
                                global.systemParameter.CutDistance2 = 0;
                            }
                            if (cutter == CutterType.Saw)
                            {
                                global.systemParameter.SawLength = 0;
                            }
                        }
                        else
                        {
                            if (cutter == CutterType.Milling)
                            {
                                global.systemParameter.CurSegmentNuber = 1;
                                global.systemParameter.CutterLength = 0;
                                global.systemParameter.CutDistance = 0;
                            }
                            if (cutter == CutterType.Saw)
                            {
                                global.systemParameter.SawLength = 0;
                            }

                        }
                        global.IsChangeing = false;
                        MainWindow.mainWindow.UpdateProductionData();
                        Common.Common.WriteMessage(true, ThisFile, "ChangeToolThread", 0, changeCutFinish);
                    }

                    Thread.Sleep(200);
                }
                return;
            ERR:
                global.RunFlag = false;
                global.IsChangeing = false;
                CloseChangeToolPop();
                if (!global.IsEmerg && !global.isStoping)
                {
                    if (string.IsNullOrEmpty(msg))
                    {
                        msg = Common.Common.GetErrDescription(err);
                    }
                    if (err != 0)
                        Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, run1 + bladeChangeFail + "," + msg);
                    Common.Common.AbnormalExitThread(msg);
                }
            }
            catch (ThreadInterruptedException e)
            {
                MyLog.ErrLog(" ERR:" + e);
                global.IsChangeing = false;
                //Thread.CurrentThread.Interrupt();
                // Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", (int)SystemErr.Err_ChangeTask_FAIL, "-->ThreadInterruptedException:" + e.Message);
            }
            catch (Exception ex)
            {
                global.IsChangeing = false;
                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", (int)SystemErr.Err_ChangeTask_FAIL, "-->Exception:-->" + ex.Message);
                Common.Common.AbnormalExitThread(ex.Message);
            }


        }


        /// <summary>
        /// 手动换刀任务 单主轴模式  -- 待确认逻辑
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool ManualChangeBySingle(bool left, CutterType cutterType, ref int err)
        {
            bool ret = true;
            Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
            MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(manualToolChangeWarning, MessageButton.Yes, MessageLevel.None);
            Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
            if (left)
            {
                ret = global.LPlat.CoverClose(ref err);
                if (!ret)
                {
                    return ret;
                }

                if (global.RPlat != null && !global.IsDoubleSpindles)
                {
                    ret = global.RPlat.CoverClose(ref err);
                    if (!ret)
                    {
                        return ret;
                    }
                }


                ret = global.LCut.ManualChangeTool(cutterType, ref err);
                if (ret)
                {
                    ret = global.LCut.ChiefAxisStop(cutterType, ref err);
                    if (!ret)
                    {
                        return ret;
                    }
                    Application.Current.Dispatcher.Invoke(new Action(() =>
                    {
                        int err1 = 0;
                        global.Machine.MachinePause(Machine.MachineSigType.PAUSE, (int)SystemErr.Err_Pause, ref err1);

                        ManualWindow manual = new ManualWindow(global.LCut, cutterType);
                        manual.ShowDialog();
                    }));

                    ret = global.LPlat.MoveToSafe(false, ref err);
                    if (!ret)
                    {
                        return ret;
                    }
                    if (global.RPlat != null && !global.IsDoubleSpindles)
                    {
                        ret = global.RPlat.CoverOpen(ref err);
                        if (!ret)
                        {
                            return ret;
                        }
                    }


                    //更新刀具数据
                    //global.LCut.CutState = CutTaskState.IDEL;
                    //global.LPlat.CurrPlatSatus = PlatState.Idel;

                    if (global.IsOnLine && !global.systemParameter.ManualMode)
                    {
                        global.LCut.CutState = CutTaskState.COMPLETED;
                        global.LPlat.CurrPlatSatus = PlatState.Complete;
                    }
                    else
                    {
                        global.LCut.CutState = CutTaskState.IDEL;
                        global.LPlat.CurrPlatSatus = PlatState.Idel;
                    }
                }
            }
            else
            {
                if (!global.IsDoubleSpindles)
                {
                    ret = global.LPlat.CoverClose(ref err);
                    if (!ret)
                    {
                        return ret;
                    }
                }
                if (global.RPlat != null)
                {
                    ret = global.RPlat.CoverClose(ref err);
                    if (!ret)
                    {
                        return ret;
                    }
                }

                ret = global.RCut.ManualChangeTool(cutterType, ref err);
                if (ret)
                {
                    //右平台移到安全位
                    //ret = global.RPlat.MoveToSafebyTask(ref err);
                    //if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                    ret = global.RPlat.MoveToSafe(false, ref err);
                    if (!ret)
                        return false;
                    if (!global.IsDoubleSpindles)
                    {
                        ret = global.LPlat.MoveToSafe(false, ref err);
                        if (!ret)
                        {
                            return ret;
                        }
                    }

                    ret = global.RCut.ChiefAxisStop(cutterType, ref err);
                    if (!ret)
                    {
                        return ret;
                    }
                    Application.Current.Dispatcher.Invoke(new Action(() =>
                    {
                        int err1 = 0;
                        global.Machine.MachinePause(Machine.MachineSigType.PAUSE, (int)SystemErr.Err_Pause, ref err1);
                        ManualWindow manual = new ManualWindow(global.RCut, cutterType);
                        manual.ShowDialog();
                    }));

                    if (global.LPlat.CurrPlatPos == PlatPos.SafePos && !global.IsDoubleSpindles)
                    {
                        //这里待修改逻辑
                        ret = global.LPlat.CoverUp(ref err);
                        if (!ret)
                            return false;
                        ret = global.LPlat.CoverOpen(ref err);
                        if (!ret)
                            return false;
                    }
                    //更新刀具数据
                    //global.RCut.CutState = CutTaskState.IDEL;
                    //global.RPlat.CurrPlatSatus = PlatState.Idel;

                    if (global.IsOnLine && !global.systemParameter.ManualMode)
                    {
                        global.RCut.CutState = CutTaskState.COMPLETED;
                        global.RPlat.CurrPlatSatus = PlatState.Complete;
                    }
                    else
                    {
                        global.RCut.CutState = CutTaskState.IDEL;
                        global.RPlat.CurrPlatSatus = PlatState.Idel;
                    }
                }
            }

            Common.Common.WriteMessage(true, ThisFile, "ChangeToolThread", 0, "-->Knife Change Completed");

            return ret;

        }

        /// <summary>
        /// 自动换刀-离线机单主轴
        /// </summary>
        /// <param name="left"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool AutoChangeByOffLine(bool left, ref int err)
        {
        //待添加铣刀库用完后 提示功能并继续换刀操作
        START:
            DateTime dateTime = DateTime.Now;
            bool ret = true;
            if (global.systemParameter.ToolChangeMode == 1)
            {
                //打开自动换刀提示框 
                AutoShowChangToolTips(1, autoToolChanging);
                if (global.systemParameter.CutterNumber == 0)
                {
                    ////msg = toolInventoryEmpty;
                    //err = (int)SystemErr.Err_Cutter_Inventory_Failed;
                    //goto ERR;
                    if (global.systemParameter.ExtramanpModel)
                    {
                        Common.Common.SwitchExtramanAlarm(true, ref err);
                    }
                    string msg = Common.Common.GetErrDescription((int)SystemErr.Err_Cutter_Inventory_Failed);
                    Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", (int)SystemErr.Err_Cutter_Inventory_Failed, msg);
                    global.Machine.MachinePause(Machine.MachineSigType.PAUSE, (int)SystemErr.Err_Pause, ref err);
                    Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                    MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.F("当前换刀位换刀失败，错误原因：{0}，点击YES将继续下一刀槽位换刀，点击NO将停止换刀并停机", msg), MessageButton.YesNo);
                    Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, r.Type.ToString());
                    if (r.Type == ResultType.Yes)
                    {
                        global.Machine.MachineResume(ref err);
                        if (global.IsEmerg)
                            return false;
                        global.systemParameter.CutterNumber = global.systemParameter.CutterTotalNum;
                        global.systemParameter.LeftCutterNumber = global.systemParameter.platCutterNum;
                        if (global.systemParameter.CutterTotalNum > global.systemParameter.platCutterNum)
                        {
                            global.systemParameter.RightCutterNumber = global.systemParameter.platCutterNum;
                        }
                        Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                        Common.Common.SwitchExtramanAlarm(false, ref err);
                    }
                    else
                    {
                        return false;
                    }
                }
                bool complete = false;
                if (global.systemParameter.LeftCutterNumber > 0)
                {
                    if (global.systemParameter.ExtramanpModel)
                    {
                        if (global.LPlat.CurrPlatPos != PlatPos.Workpos && !left)
                        {
                            dateTime = DateTime.Now;
                            //等待平台运行到工作位
                            for (; ; )
                            {
                                if ((DateTime.Now - dateTime).TotalMinutes > 5)
                                {
                                    //报警
                                }
                                if (global.LPlat.CurrPlatPos == PlatPos.Workpos)
                                    break;
                                Thread.Sleep(100);
                            }

                        }
                    }
                    else
                    {
                        if (global.LPlat.CurrPlatPos != PlatPos.Workpos)
                        {
                            //提示
                            Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                            Seprays.Core.Control.MessageWindow.ShowDialog(leftPlatformToolChangeWarning, MessageButton.Yes);
                            Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                            ret = global.LPlat.MoveToChangeTool(ref err);
                            if (!ret)
                            {
                                return ret;
                            }
                            global.LPlat.CurrPlatPos = PlatPos.SafePos;
                        }
                    }
                    //左平台换刀
                    ret = global.LCut.AutoChangeTool(CutterType.Milling, true, ref complete, ref err);
                    if (!ret)
                    {
                        if (err == (int)SystemErr.Err_Cutter_Inventory_Failed || err == (int)SystemErr.Err_KniftChange_FIND_MARK_FAIL)
                        {
                            int iErr = (err == (int)SystemErr.Err_Cutter_Inventory_Failed ? 0 : 1);
                            if (global.systemParameter.ExtramanpModel)
                            {
                                Common.Common.SwitchExtramanAlarm(true, ref err);
                            }
                            string msg = Common.Common.GetErrDescription(err);
                            Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, msg);
                            global.Machine.MachinePause(Machine.MachineSigType.PAUSE, (int)SystemErr.Err_Pause, ref err);
                            Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                            MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.F("左平台当前换刀位换刀失败，错误原因：{0}，点击YES将继续下一刀槽位换刀，点击NO将停止换刀并停机", msg), MessageButton.YesNo);
                            Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, r.Type.ToString());
                            if (r.Type == ResultType.Yes)
                            {
                                if (iErr == 0)
                                {
                                    global.systemParameter.CutterNumber = global.systemParameter.CutterTotalNum;
                                    global.systemParameter.LeftCutterNumber = global.systemParameter.platCutterNum;
                                    global.systemParameter.RightCutterNumber = 0;
                                }
                                global.Machine.MachineResume(ref err);
                                if (global.IsEmerg)
                                    return false;
                               
                                Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                                Common.Common.SwitchExtramanAlarm(false, ref err);
                                goto START;
                            }
                            else
                            {
                                return false;
                            }
                        }
                        goto ERR;
                    }

                    if (!complete)
                    {
                        //if (global.systemParameter.EnableRightPlatform)
                        //{
                        //    if (global.systemParameter.LeftCutterNumber == 0)
                        //    {
                        //        Common.Common.LightingControlAndBuzzer(false, false, true, 2, ref err);
                        //        Common.Common.SwitchExtramanAlarm(true, ref err);
                        //        string msg = Common.Common.GetErrDescription((int)SystemErr.Err_Cutter_Inventory_Failed);
                        //        Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", (int)SystemErr.Err_Cutter_Inventory_Failed, msg);
                        //        Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes);
                        //        global.systemParameter.CutterNumber = global.systemParameter.CutterTotalNum;
                        //        global.systemParameter.LeftCutterNumber = global.systemParameter.platCutterNum;
                        //        Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                        //        Common.Common.SwitchExtramanAlarm(false, ref err);
                        //        goto START;
                        //    }
                        //    else
                        //    {
                        //        err = (int)SystemErr.Err_Cutter_AutoChanage_Failed;
                        //        goto ERR;
                        //    }
                        //}
                        //else 
                        if (global.RPlat == null || global.systemParameter.SinglePlatMode)
                        {
                            //CloseChangeToolPop();
                            //err = (int)SystemErr.Err_Cutter_AutoChanage_Failed;
                            //goto ERR;
                            Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", (int)SystemErr.Err_Cutter_Inventory_Failed, twoToOne);
                            if (global.systemParameter.ExtramanpModel)
                            {
                                Common.Common.SwitchExtramanAlarm(true, ref err);
                            }
                            string msg = Common.Common.GetErrDescription((int)SystemErr.Err_Cutter_Inventory_Failed);
                            Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", (int)SystemErr.Err_Cutter_Inventory_Failed, msg);
                            global.Machine.MachinePause(Machine.MachineSigType.PAUSE, (int)SystemErr.Err_Pause, ref err);
                            Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                            MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.F("左平台当前换刀位换刀失败，错误原因：{0}，点击YES将继续下一刀槽位换刀，点击NO将停止换刀并停机", msg), MessageButton.YesNo);
                            Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, r.Type.ToString());
                            if (r.Type == ResultType.Yes)
                            {
                                global.Machine.MachineResume(ref err);
                                if (global.IsEmerg)
                                    return false;
                                global.systemParameter.CutterNumber = global.systemParameter.CutterTotalNum;
                                global.systemParameter.LeftCutterNumber = global.systemParameter.platCutterNum;
                                if (global.systemParameter.CutterTotalNum > global.systemParameter.platCutterNum)
                                {
                                    global.systemParameter.RightCutterNumber = global.systemParameter.platCutterNum;
                                }
                                Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                                Common.Common.SwitchExtramanAlarm(false, ref err);
                                goto START;
                            }
                            else
                            {
                                return false;
                            }
                        }
                        else if (global.systemParameter.CutterTotalNum == global.systemParameter.platCutterNum)
                        {
                            Common.Common.SwitchExtramanAlarm(true, ref err);
                            string msg = Common.Common.GetErrDescription((int)SystemErr.Err_Cutter_Inventory_Failed);
                            Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", (int)SystemErr.Err_Cutter_Inventory_Failed, msg);
                            global.Machine.MachinePause(Machine.MachineSigType.PAUSE, (int)SystemErr.Err_Pause, ref err);
                            Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                            MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.F("左平台当前换刀位换刀失败，错误原因：{0}，点击YES将继续下一刀槽位换刀，点击NO将停止换刀并停机", msg), MessageButton.YesNo);
                            Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, r.Type.ToString());
                            if (r.Type == ResultType.Yes)
                            {
                                global.Machine.MachineResume(ref err);
                                if (global.IsEmerg)
                                    return false;
                                global.systemParameter.CutterNumber = global.systemParameter.CutterTotalNum;
                                global.systemParameter.LeftCutterNumber = global.systemParameter.platCutterNum;
                                global.systemParameter.RightCutterNumber = 0;
                                Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                                Common.Common.SwitchExtramanAlarm(false, ref err);
                                goto START;
                            }
                            else
                            {
                                return false;
                            }
                        }

                        if (global.systemParameter.ExtramanpModel)
                        {
                            if (global.RPlat.CurrPlatPos != PlatPos.Workpos && left)
                            {
                                dateTime = DateTime.Now;
                                //等待平台运行到工作位
                                for (; ; )
                                {
                                    if ((DateTime.Now - dateTime).TotalMinutes > 5)
                                    {
                                        //报警
                                    }
                                    if (global.RPlat.CurrPlatPos == PlatPos.Workpos)
                                        break;
                                    Thread.Sleep(100);
                                }

                            }
                        }
                        else
                        {
                            //手动模式 确认平台状态
                            if (global.RPlat.CurrPlatPos != PlatPos.Workpos)
                            {
                                //提示
                                Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                                Seprays.Core.Control.MessageWindow.ShowDialog(rightPlatformToolChangeWarning, MessageButton.Yes);
                                Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                                ret = global.RPlat.MoveToChangeTool(ref err);
                                if (!ret)
                                {
                                    return ret;
                                }
                                global.RPlat.CurrPlatPos = PlatPos.SafePos;
                            }
                        }

                        ret = global.RCut.AutoChangeTool(CutterType.Milling, true, ref complete, ref err);
                        if (!ret)
                        {
                            if (err == (int)SystemErr.Err_Cutter_Inventory_Failed|| err == (int)SystemErr.Err_KniftChange_FIND_MARK_FAIL)
                            {
                                int iErr = (err == (int)SystemErr.Err_Cutter_Inventory_Failed ? 0 : 1);
                                if (global.systemParameter.ExtramanpModel)
                                {
                                    Common.Common.SwitchExtramanAlarm(true, ref err);
                                }
                                string msg = Common.Common.GetErrDescription(err);
                                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, msg);
                                global.Machine.MachinePause(Machine.MachineSigType.PAUSE, (int)SystemErr.Err_Pause, ref err);
                                Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                                MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.F("右平台当前换刀位换刀失败，错误原因：{0}，点击YES将继续下一刀槽位换刀，点击NO将停止换刀并停机", msg), MessageButton.YesNo);
                                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, r.Type.ToString());
                                if (r.Type == ResultType.Yes)
                                {
                                    if (iErr == 0)
                                    {
                                        global.systemParameter.CutterNumber = global.systemParameter.CutterTotalNum;
                                        global.systemParameter.LeftCutterNumber = global.systemParameter.platCutterNum;
                                        if (global.systemParameter.CutterTotalNum > global.systemParameter.platCutterNum)
                                        {
                                            global.systemParameter.RightCutterNumber = global.systemParameter.platCutterNum;
                                        }
                                    }
                                    global.Machine.MachineResume(ref err);
                                    if (global.IsEmerg)
                                        return false;
                                   
                                    Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                                    Common.Common.SwitchExtramanAlarm(false, ref err);
                                    goto START;
                                }
                                else
                                {
                                    return false;
                                }
                            }
                            else
                            {
                                goto ERR;
                            }
                        }
                        if (!complete)
                        {
                            if (err != 0)
                            {
                                string msg = Common.Common.GetErrDescription(err);
                                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, msg);
                            }
                            err = (int)SystemErr.Err_Cutter_AutoChanage_Failed;
                            goto ERR;
                        }
                        else
                        {
                            CloseChangeToolPop();
                            if (left)
                            {
                                ret = Common.Common.ExtramanMaterial(1, true, ref err);
                                if (!ret)
                                    goto ERR;
                                global.LCut.CutState = CutTaskState.IDEL;
                                global.LPlat.CurrPlatSatus = PlatState.Idel;
                            }
                            else
                            {
                                ret = Common.Common.ExtramanMaterial(2, true, ref err);
                                if (!ret)
                                    goto ERR;
                                global.RCut.CutState = CutTaskState.IDEL;
                                global.RPlat.CurrPlatSatus = PlatState.Idel;
                            }
                            Common.Common.WriteMessage(true, ThisFile, "ChangeToolThread", 0, " -->Knife Change Completed");
                        }
                    }
                    else
                    {
                        CloseChangeToolPop();
                        if (left)
                        {
                            ret = Common.Common.ExtramanMaterial(1, true, ref err);
                            if (!ret)
                                goto ERR;
                            global.LCut.CutState = CutTaskState.IDEL;
                            global.LPlat.CurrPlatSatus = PlatState.Idel;
                        }
                        else
                        {
                            ret = Common.Common.ExtramanMaterial(2, true, ref err);
                            if (!ret)
                                goto ERR;
                            global.RCut.CutState = CutTaskState.IDEL;
                            global.RPlat.CurrPlatSatus = PlatState.Idel;
                        }
                        Common.Common.WriteMessage(true, ThisFile, "ChangeToolThread", 0, " -->Knife Change Completed");
                    }
                }
                else
                {
                    if (global.systemParameter.EnableRightPlatform && global.systemParameter.LeftCutterNumber == 0)
                    {
                        if (global.systemParameter.ExtramanpModel)
                        {
                            Common.Common.SwitchExtramanAlarm(true, ref err);
                        }
                        string msg = Common.Common.GetErrDescription((int)SystemErr.Err_Cutter_Inventory_Failed);
                        Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", (int)SystemErr.Err_Cutter_Inventory_Failed, msg);
                        global.Machine.MachinePause(Machine.MachineSigType.PAUSE, (int)SystemErr.Err_Pause, ref err);
                        Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                        MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.F("右平台当前换刀位换刀失败，错误原因：{0}，点击YES将继续下一刀槽位换刀，点击NO将停止换刀并停机", msg), MessageButton.YesNo);
                        Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, r.Type.ToString());
                        if (r.Type == ResultType.Yes)
                        {
                            global.Machine.MachineResume(ref err);
                            if (global.IsEmerg)
                                return false;
                            global.systemParameter.CutterNumber = global.systemParameter.CutterTotalNum;
                            global.systemParameter.LeftCutterNumber = global.systemParameter.platCutterNum;
                            if (global.systemParameter.CutterTotalNum > global.systemParameter.platCutterNum)
                            {
                                global.systemParameter.RightCutterNumber = global.systemParameter.platCutterNum;
                            }
                            Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                            Common.Common.SwitchExtramanAlarm(false, ref err);
                            goto START;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        if (global.RPlat == null || global.systemParameter.SinglePlatMode)
                        {
                            if (global.systemParameter.SinglePlatMode)
                            {
                                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", (int)SystemErr.Err_Cutter_Inventory_Failed, twoToOne);
                            }
                            Common.Common.SwitchExtramanAlarm(true, ref err);
                            string msg = Common.Common.GetErrDescription((int)SystemErr.Err_Cutter_Inventory_Failed);
                            Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", (int)SystemErr.Err_Cutter_Inventory_Failed, msg);
                            global.Machine.MachinePause(Machine.MachineSigType.PAUSE, (int)SystemErr.Err_Pause, ref err);
                            Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                            MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.F("左平台当前换刀位换刀失败，错误原因：{0}，点击YES将继续下一刀槽位换刀，点击NO将停止换刀并停机", msg), MessageButton.YesNo);
                            Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, r.Type.ToString());
                            if (r.Type == ResultType.Yes)
                            {
                                global.Machine.MachineResume(ref err);
                                if (global.IsEmerg)
                                    return false;
                                global.systemParameter.CutterNumber = global.systemParameter.CutterTotalNum;
                                global.systemParameter.LeftCutterNumber = global.systemParameter.platCutterNum;
                                if (global.systemParameter.CutterTotalNum > global.systemParameter.platCutterNum)
                                {
                                    global.systemParameter.RightCutterNumber = global.systemParameter.platCutterNum;
                                }
                                Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                                Common.Common.SwitchExtramanAlarm(false, ref err);
                                goto START;
                            }
                            else
                            {
                                return false;
                            }
                        }
                        else if (global.systemParameter.CutterTotalNum == global.systemParameter.platCutterNum)
                        {
                            Common.Common.SwitchExtramanAlarm(true, ref err);
                            string msg = Common.Common.GetErrDescription((int)SystemErr.Err_Cutter_Inventory_Failed);
                            Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", (int)SystemErr.Err_Cutter_Inventory_Failed, msg);
                            global.Machine.MachinePause(Machine.MachineSigType.PAUSE, (int)SystemErr.Err_Pause, ref err);
                            Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                            MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.F("右平台当前换刀位换刀失败，错误原因：{0}，点击YES将继续下一刀槽位换刀，点击NO将停止换刀并停机", msg), MessageButton.YesNo);
                            Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, r.Type.ToString());
                            if (r.Type == ResultType.Yes)
                            {
                                global.Machine.MachineResume(ref err);
                                if (global.IsEmerg)
                                    return false;
                                global.systemParameter.CutterNumber = global.systemParameter.CutterTotalNum;
                                global.systemParameter.LeftCutterNumber = global.systemParameter.platCutterNum;
                                global.systemParameter.RightCutterNumber = 0;
                                Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                                Common.Common.SwitchExtramanAlarm(false, ref err);
                                goto START;
                            }
                            else
                            {
                                return false;
                            }
                        }
                        if (global.systemParameter.ExtramanpModel)
                        {
                            if (global.RPlat.CurrPlatPos != PlatPos.Workpos && left)
                            {
                                dateTime = DateTime.Now;
                                //等待平台运行到工作位
                                for (; ; )
                                {
                                    if ((DateTime.Now - dateTime).TotalMinutes > 5)
                                    {
                                        //报警
                                    }
                                    if (global.RPlat.CurrPlatPos == PlatPos.Workpos)
                                        break;
                                    Thread.Sleep(100);
                                }

                            }
                        }
                        //手动模式 确认平台状态
                        else
                        {
                            if (global.RPlat.CurrPlatPos != PlatPos.Workpos)
                            {
                                //提示
                                Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                                Seprays.Core.Control.MessageWindow.ShowDialog(rightPlatformToolChangeWarning, MessageButton.Yes);
                                Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                                global.RPlat.MoveToChangeTool(ref err);
                                global.RPlat.CurrPlatPos = PlatPos.SafePos;
                            }
                        }


                        ret = global.RCut.AutoChangeTool(CutterType.Milling, true, ref complete, ref err);
                        if (!ret)
                        {
                            if (err == (int)SystemErr.Err_Cutter_Inventory_Failed || err == (int)SystemErr.Err_KniftChange_FIND_MARK_FAIL)
                            {
                                int iErr = (err == (int)SystemErr.Err_Cutter_Inventory_Failed ? 0 : 1);
                                if (global.systemParameter.ExtramanpModel)
                                {
                                    Common.Common.SwitchExtramanAlarm(true, ref err);
                                }
                                string msg = Common.Common.GetErrDescription(err);
                                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, msg);
                                global.Machine.MachinePause(Machine.MachineSigType.PAUSE, (int)SystemErr.Err_Pause, ref err);
                                Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                                MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.F("右平台当前换刀位换刀失败，错误原因：{0}，点击YES将继续下一刀槽位换刀，点击NO将停止换刀并停机", msg), MessageButton.YesNo);
                                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, r.Type.ToString());
                                if (r.Type == ResultType.Yes)
                                {
                                    if (iErr == 0)
                                    {
                                        global.systemParameter.CutterNumber = global.systemParameter.CutterTotalNum;
                                        global.systemParameter.LeftCutterNumber = global.systemParameter.platCutterNum;
                                        global.systemParameter.RightCutterNumber = global.systemParameter.platCutterNum;
                                    }
                                    global.Machine.MachineResume(ref err);
                                    if (global.IsEmerg)
                                        return false;
                                   
                                    Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                                    Common.Common.SwitchExtramanAlarm(false, ref err);
                                    goto START;
                                }
                                else
                                {
                                    return false;
                                }
                            }
                            goto ERR;
                        }

                        if (!complete)
                        {
                            if (global.systemParameter.RightCutterNumber == 0 && !global.systemParameter.EnableLeftPlatform)
                            {
                                Common.Common.LightingControlAndBuzzer(false, false, true, 2, ref err);
                                Common.Common.SwitchExtramanAlarm(true, ref err);
                                string msg = Common.Common.GetErrDescription((int)SystemErr.Err_Cutter_Inventory_Failed);
                                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", (int)SystemErr.Err_Cutter_Inventory_Failed, msg);
                                MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.F("右平台当前换刀位换刀失败，错误原因：{0}，点击YES将继续下一刀槽位换刀，点击NO将停止换刀并停机", msg), MessageButton.YesNo);
                                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, r.Type.ToString());
                                if (r.Type == ResultType.Yes)
                                {
                                    global.systemParameter.CutterNumber = global.systemParameter.CutterTotalNum;
                                    global.systemParameter.LeftCutterNumber = global.systemParameter.platCutterNum;
                                    if (global.RPlat != null)
                                    {
                                        global.systemParameter.RightCutterNumber = global.systemParameter.platCutterNum;
                                    }
                                    Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                                    Common.Common.SwitchExtramanAlarm(false, ref err);
                                    goto START;
                                }
                                else
                                {
                                    return false;
                                }
                            }
                            else
                            {
                                if (err != 0)
                                {
                                    string msg = Common.Common.GetErrDescription(err);
                                    Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, msg);
                                }
                                err = (int)SystemErr.Err_Cutter_AutoChanage_Failed;
                                goto ERR;
                            }
                        }
                        else
                        {
                            CloseChangeToolPop();
                            if (left)
                            {
                                ret = Common.Common.ExtramanMaterial(1, true, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                global.LCut.CutState = CutTaskState.IDEL;
                                global.LPlat.CurrPlatSatus = PlatState.Idel;
                            }
                            else
                            {
                                ret = Common.Common.ExtramanMaterial(2, true, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                global.RCut.CutState = CutTaskState.IDEL;
                                global.RPlat.CurrPlatSatus = PlatState.Idel;
                            }
                            Common.Common.WriteMessage(true, ThisFile, "ChangeToolThread", 0, " -->Knife Change Completed");

                        }
                    }
                }


            }
            return true;
        ERR:

            CloseChangeToolPop();
            if (err != 0)
            {
                string msg = Common.Common.GetErrDescription(err);
                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, run1 + bladeChangeFail + "," + msg);

            }

            return false;
        }

        /// <summary>
        /// 自动换刀-双主轴
        /// </summary>
        /// <param name="left"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool AutoChangeForDouble(bool left, ref int err)
        {
            bool ret = true;
            if (global.systemParameter.ToolChangeMode == 1)
            {
                //打开自动换刀提示框 
                AutoShowChangToolTips(1, autoToolChanging);

                bool complete = false;
                if (left)
                {
                START1:
                    if (global.systemParameter.LeftCutterNumber > 0)
                    {
                        if (global.LPlat.CurrPlatPos != PlatPos.Workpos && (!global.IsOnLine || global.systemParameter.ManualMode))
                        {
                            //提示
                            Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                            Seprays.Core.Control.MessageWindow.ShowDialog(leftPlatformToolChangeWarning, MessageButton.Yes);
                            Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                            ret = global.LPlat.MoveToChangeTool(ref err);
                            if (!ret)
                            {
                                return ret;
                            }
                            global.LPlat.CurrPlatPos = PlatPos.SafePos;
                        }
                        //添加避让等待 等待右平台处于空闲状态
                        //等待左平台空闲
                        //while (global.RunFlag)
                        //{
                        //    if (global.RCut.CutState != CutTaskState.RUN)
                        //        break;
                        //    Thread.Sleep(100);
                        //}
                        //左平台换刀
                        ret = global.LCut.AutoChangeTool(CutterType.Milling, true, ref complete, ref err);
                        if (!ret)
                        {
                            if (err != (int)SystemErr.Err_Cutter_Inventory_Failed && err != (int)SystemErr.Err_KniftChange_FIND_MARK_FAIL)
                            {
                                goto ERR;
                            }
                        }

                        if (!complete)
                        {
                            if (err == (int)SystemErr.Err_Cutter_Inventory_Failed || err == (int)SystemErr.Err_KniftChange_FIND_MARK_FAIL)
                            {
                                int iErr = (err == (int)SystemErr.Err_Cutter_Inventory_Failed ? 0 : 1);
                                if (global.systemParameter.ExtramanpModel)
                                {
                                    Common.Common.SwitchExtramanAlarm(true, ref err);
                                }
                                string msg = Common.Common.GetErrDescription(err);
                                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, msg);
                                ret = global.LPlat.MoveToWorkNoState(ref err);
                                if (!ret)
                                {
                                    return ret;
                                }
                                global.Machine.MachinePause(Machine.MachineSigType.PAUSE, (int)SystemErr.Err_Pause, ref err);
                                Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                                MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.F("左平台当前换刀位换刀失败，错误原因：{0}，点击YES将继续下一刀槽位换刀，点击NO将停止换刀并停机", msg), MessageButton.YesNo);
                                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, r.Type.ToString());
                                if (r.Type == ResultType.Yes)
                                {
                                    if (iErr == 0)
                                    {
                                        global.systemParameter.CutterNumber = global.systemParameter.RightCutterNumber + global.systemParameter.platCutterNum;
                                        global.systemParameter.LeftCutterNumber = global.systemParameter.platCutterNum;
                                    }
                                    global.Machine.MachineResume(ref err);
                                    if (global.IsEmerg)
                                        return false;
                                    Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                                    Common.Common.SwitchExtramanAlarm(false, ref err);
                                    goto START1;
                                }
                                else
                                {
                                    return false;
                                }
                            }
                            else
                            {
                                string msg = Common.Common.GetErrDescription(err);
                                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, msg);
                                err = (int)SystemErr.Err_Cutter_AutoChanage_Failed;
                                goto ERR;
                            }

                        }
                        else
                        {
                            CloseChangeToolPop();
                            if (global.IsOnLine && !global.systemParameter.ManualMode)
                            {
                                ret = global.LPlat.MoveToSafe(!global.systemParameter.ManualMode, ref err);
                                if (!ret)
                                {
                                    MyLog.ErrLog(" ERR:" + err);
                                    goto ERR;
                                }
                                global.LCut.CutState = CutTaskState.COMPLETED;
                                global.LPlat.CurrPlatSatus = PlatState.Complete;
                            }
                            else
                            {
                                global.LCut.CutState = CutTaskState.IDEL;
                                global.LPlat.CurrPlatSatus = PlatState.Idel;
                            }

                            Common.Common.WriteMessage(true, ThisFile, "ChangeToolThread", 0, " -->Left SpindleKnife Change Completed");
                        }
                    }
                    else
                    {
                        if (global.systemParameter.ExtramanpModel)
                        {
                            Common.Common.SwitchExtramanAlarm(true, ref err);
                        }
                        string msg = Common.Common.GetErrDescription((int)SystemErr.Err_Cutter_Inventory_Failed);
                        Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", (int)SystemErr.Err_Cutter_Inventory_Failed, msg);
                        ret = global.LPlat.MoveToWorkNoState(ref err);
                        if (!ret)
                        {
                            return ret;
                        }
                        global.Machine.MachinePause(Machine.MachineSigType.PAUSE, (int)SystemErr.Err_Pause, ref err);
                        Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                        MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.F("左平台当前换刀位换刀失败，错误原因：{0}，点击YES将继续下一刀槽位换刀，点击NO将停止换刀并停机", msg), MessageButton.YesNo);
                        Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, r.Type.ToString());
                        if (r.Type == ResultType.Yes)
                        {
                            global.Machine.MachineResume(ref err);
                            if (global.IsEmerg)
                                return false;
                            global.systemParameter.CutterNumber = global.systemParameter.RightCutterNumber + global.systemParameter.platCutterNum;
                            global.systemParameter.LeftCutterNumber = global.systemParameter.platCutterNum;
                            Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                            Common.Common.SwitchExtramanAlarm(false, ref err);
                            goto START1;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
                else
                {
                START2:
                    if (global.systemParameter.RightCutterNumber > 0)
                    {

                        //手动模式 确认平台状态
                        if (global.RPlat.CurrPlatPos != PlatPos.Workpos && (!global.IsOnLine || global.systemParameter.ManualMode))
                        {
                            //提示
                            Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                            Seprays.Core.Control.MessageWindow.ShowDialog(rightPlatformToolChangeWarning, MessageButton.Yes);
                            Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                            ret = global.RPlat.MoveToChangeTool(ref err);
                            if (!ret)
                            {
                                return ret;
                            }
                            global.RPlat.CurrPlatPos = PlatPos.SafePos;
                        }
                        ret = global.RCut.AutoChangeTool(CutterType.Milling, true, ref complete, ref err);
                        if (!ret)
                        {
                            if (err != (int)SystemErr.Err_Cutter_Inventory_Failed && err != (int)SystemErr.Err_KniftChange_FIND_MARK_FAIL)
                            {
                                goto ERR;
                            }
                        }

                        if (!complete)
                        {
                            CloseChangeToolPop();
                            if (err == (int)SystemErr.Err_Cutter_Inventory_Failed || err == (int)SystemErr.Err_KniftChange_FIND_MARK_FAIL)
                            {
                                int iErr = (err == (int)SystemErr.Err_Cutter_Inventory_Failed ? 0 : 1);
                                if (global.systemParameter.ExtramanpModel)
                                {
                                    Common.Common.SwitchExtramanAlarm(true, ref err);
                                }
                                string msg = Common.Common.GetErrDescription(err);
                                ret = global.RPlat.MoveToWorkNoState(ref err);
                                if (!ret)
                                {
                                    return ret;
                                }
                                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, msg);
                                global.Machine.MachinePause(Machine.MachineSigType.PAUSE, (int)SystemErr.Err_Pause, ref err);
                                Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                                MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.F("右平台当前换刀位换刀失败，错误原因：{0}，点击YES将继续下一刀槽位换刀，点击NO将停止换刀并停机", msg), MessageButton.YesNo);
                                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, r.Type.ToString());
                                if (r.Type == ResultType.Yes)
                                {
                                    if (iErr == 0)
                                    {
                                        global.systemParameter.CutterNumber = global.systemParameter.LeftCutterNumber + global.systemParameter.platCutterNum;
                                        global.systemParameter.RightCutterNumber = global.systemParameter.platCutterNum;
                                    }
                                    global.Machine.MachineResume(ref err);
                                    if (global.IsEmerg)
                                        return false;
                                   
                                    Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                                    Common.Common.SwitchExtramanAlarm(false, ref err);
                                    goto START2;
                                }
                                else
                                {
                                    return false;
                                }
                            }
                            else
                            {
                                string msg = Common.Common.GetErrDescription(err);
                                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, msg);
                                err = (int)SystemErr.Err_Cutter_AutoChanage_Failed;
                                goto ERR;
                            }


                        }
                        else
                        {
                            CloseChangeToolPop();
                            if (global.IsOnLine && !global.systemParameter.ManualMode)
                            {
                                ret = global.RPlat.MoveToSafe(!global.systemParameter.ManualMode, ref err);
                                if (!ret)
                                {
                                    MyLog.ErrLog(" ERR:" + err);
                                    goto ERR;
                                }
                                global.RCut.CutState = CutTaskState.COMPLETED;
                                global.RPlat.CurrPlatSatus = PlatState.Complete;
                            }
                            else
                            {
                                global.RCut.CutState = CutTaskState.IDEL;
                                global.RPlat.CurrPlatSatus = PlatState.Idel;
                            }
                            Common.Common.WriteMessage(true, ThisFile, "ChangeToolThread", 0, " -->Right Spindle Knife Change Completed");

                        }
                    }
                    else
                    {
                        if (global.systemParameter.ExtramanpModel)
                        {
                            Common.Common.SwitchExtramanAlarm(true, ref err);
                        }
                        string msg = Common.Common.GetErrDescription((int)SystemErr.Err_Cutter_Inventory_Failed);
                        ret = global.RPlat.MoveToWorkNoState(ref err);
                        if (!ret)
                        {
                            return ret;
                        }
                        Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", (int)SystemErr.Err_Cutter_Inventory_Failed, msg);
                        global.Machine.MachinePause(Machine.MachineSigType.PAUSE, (int)SystemErr.Err_Pause, ref err);
                        Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                        MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.F("右平台当前换刀位换刀失败，错误原因：{0}，点击YES将继续下一刀槽位换刀，点击NO将停止换刀并停机", msg), MessageButton.YesNo);
                        Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, r.Type.ToString());
                        if (r.Type == ResultType.Yes)
                        {
                            global.Machine.MachineResume(ref err);
                            if (global.IsEmerg)
                                return false;
                            global.systemParameter.CutterNumber = global.systemParameter.LeftCutterNumber + global.systemParameter.platCutterNum;
                            global.systemParameter.RightCutterNumber = global.systemParameter.platCutterNum;
                            Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                            Common.Common.SwitchExtramanAlarm(false, ref err);
                            goto START2;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
            }
            return true;
        ERR:
            global.RunFlag = false;
            global.SysArmStop = true;
            CloseChangeToolPop();
            if (err != 0)
            {
                string msg = Common.Common.GetErrDescription(err);
                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, run1 + bladeChangeFail + "," + msg);
            }
            return false;
        }
        /// <summary>
        /// 自动换刀-在线模式单主轴
        /// </summary>
        /// <param name="left"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool AutoChangeByOnLine(bool left, ref int err)
        {
            bool ret = true;
        START:
            if (!global.RunFlag) return true;
            DateTime dateTime = DateTime.Now;
            ret = true;
            if (global.systemParameter.ToolChangeMode == 1)
            {
                //打开自动换刀提示框 
                AutoShowChangToolTips(1, autoToolChanging);
                if (global.systemParameter.CutterNumber <= 0)
                {
                    err = (int)SystemErr.Err_Cutter_Inventory_Failed;
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                bool complete = false;
                if (global.systemParameter.LeftCutterNumber > 0)
                {
                    if (!left)
                    {
                        //等待左平台空闲
                        while (global.RunFlag)
                        {
                            if ((global.LPlat.CurrPlatSatus == Seprays.Platform.PlatState.Idel
                                || global.LPlat.CurrPlatSatus == Seprays.Platform.PlatState.Material)
                                && global.palletize.State != TaskState.WORK)
                                break;
                            Thread.Sleep(100);

                        }
                        if (!global.RunFlag) return true;
                    }
                    //左平台换刀
                    ret = global.LCut.AutoChangeTool(CutterType.Milling, true, ref complete, ref err);
                    if (!ret)
                    {
                        if (err != (int)SystemErr.Err_Cutter_Inventory_Failed && err != (int)SystemErr.Err_KniftChange_FIND_MARK_FAIL)
                        {
                            goto ERR;
                        }
                    }

                    if (!complete)
                    {
                        if (global.systemParameter.CutterTotalNum == global.systemParameter.platCutterNum)
                        {
                            if (err == (int)SystemErr.Err_Cutter_Inventory_Failed || err == (int)SystemErr.Err_KniftChange_FIND_MARK_FAIL)
                            {
                                int iErr = (err == (int)SystemErr.Err_Cutter_Inventory_Failed ? 0 : 1);
                                if (global.systemParameter.ExtramanpModel)
                                {
                                    Common.Common.SwitchExtramanAlarm(true, ref err);
                                }
                                string msg = Common.Common.GetErrDescription(err);
                                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, msg);
                                global.Machine.MachinePause(Machine.MachineSigType.PAUSE, (int)SystemErr.Err_Pause, ref err);
                                Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                                MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.F("左平台当前换刀位换刀失败，错误原因：{0}，点击YES将继续下一刀槽位换刀，点击NO将停止换刀并停机", msg), MessageButton.YesNo);
                                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, r.Type.ToString());
                                if (r.Type == ResultType.Yes)
                                {
                                    if (iErr == 0)
                                    {
                                        global.systemParameter.CutterNumber = global.systemParameter.CutterTotalNum;
                                        global.systemParameter.LeftCutterNumber = global.systemParameter.platCutterNum;
                                        if (global.RPlat != null)
                                        {
                                            global.systemParameter.RightCutterNumber = global.systemParameter.platCutterNum;
                                        }
                                    }
                                    global.Machine.MachineResume(ref err);
                                    if (global.IsEmerg)
                                        return false;
                                   
                                    Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                                    Common.Common.SwitchExtramanAlarm(false, ref err);
                                    goto START;
                                }
                                else
                                {
                                    return false;
                                }
                            }
                            else
                            {
                                err = (int)SystemErr.Err_Cutter_AutoChanage_Failed;
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                        }
                        else
                        {
                            if (err == (int)SystemErr.Err_KniftChange_FIND_MARK_FAIL)
                            {
                                if (global.systemParameter.ExtramanpModel)
                                {
                                    Common.Common.SwitchExtramanAlarm(true, ref err);
                                }
                                string msg = Common.Common.GetErrDescription(err);
                                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, msg);
                                global.Machine.MachinePause(Machine.MachineSigType.PAUSE, (int)SystemErr.Err_Pause, ref err);
                                Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                                MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.F("左平台当前换刀位换刀失败，错误原因：{0}，点击YES将继续下一刀槽位换刀，点击NO将停止换刀并停机", msg), MessageButton.YesNo);
                                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, r.Type.ToString());
                                if (r.Type == ResultType.Yes)
                                {
                                    global.Machine.MachineResume(ref err);
                                    if (global.IsEmerg)
                                        return false;

                                    Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                                    Common.Common.SwitchExtramanAlarm(false, ref err);
                                    goto START;
                                }
                                else
                                {
                                    return false;
                                }
                            }
                            else
                            {
                                err = (int)SystemErr.Err_Cutter_AutoChanage_Failed;
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
                        }
                        if (global.RPlat == null || global.systemParameter.SinglePlatMode)
                        {
                            err = (int)SystemErr.Err_Cutter_AutoChanage_Failed;
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }

                        if (left)
                        {
                            //等待右平台空闲
                            while (global.RunFlag)
                            {
                                if ((global.RPlat.CurrPlatSatus == Seprays.Platform.PlatState.Idel
                                    || global.RPlat.CurrPlatSatus == Seprays.Platform.PlatState.Material)
                                    && global.palletize.State != TaskState.WORK)
                                    break;
                                Thread.Sleep(100);
                            }
                        }

                        ret = global.RCut.AutoChangeTool(CutterType.Milling, true, ref complete, ref err);
                        if (!ret)
                        {
                            if (err == (int)SystemErr.Err_Cutter_Inventory_Failed || err == (int)SystemErr.Err_KniftChange_FIND_MARK_FAIL)
                            {
                                if (global.systemParameter.ExtramanpModel)
                                {
                                    Common.Common.SwitchExtramanAlarm(true, ref err);
                                }
                                string msg = Common.Common.GetErrDescription(err);
                                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, msg);
                                if (left)
                                {
                                    global.LPlat.CoverClose(ref err);
                                }
                                global.Machine.MachinePause(Machine.MachineSigType.PAUSE, (int)SystemErr.Err_Pause, ref err);
                                Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                                MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.F("右平台当前换刀位换刀失败，错误原因：{0}，点击YES将继续下一刀槽位换刀，点击NO将停止换刀并停机", msg), MessageButton.YesNo);
                                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, r.Type.ToString());
                                if (r.Type == ResultType.Yes)
                                {
                                    global.Machine.MachineResume(ref err);
                                    if (global.IsEmerg)
                                        return false;
                                    if (left)
                                    {
                                        global.LPlat.CoverOpen(ref err);
                                    }
                                    global.systemParameter.CutterNumber = global.systemParameter.CutterTotalNum;
                                    global.systemParameter.LeftCutterNumber = global.systemParameter.platCutterNum;
                                    if (global.RPlat != null)
                                    {
                                        global.systemParameter.RightCutterNumber = global.systemParameter.platCutterNum;
                                    }
                                    Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                                    Common.Common.SwitchExtramanAlarm(false, ref err);
                                    goto START;
                                }
                                else
                                {
                                    return false;
                                }
                            }
                            else
                            {
                                goto ERR;
                            }

                        }
                        if (!complete)
                        {
                            err = (int)SystemErr.Err_Cutter_AutoChanage_Failed;
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        else
                        {
                            CloseChangeToolPop();

                            //状态待确认
                            if (left)
                            {
                                ret = global.LPlat.MoveToSafe(!global.systemParameter.ManualMode, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                global.LCut.CutState = CutTaskState.COMPLETED;
                                global.LPlat.CurrPlatSatus = PlatState.Complete;
                            }
                            else
                            {
                                ret = global.RPlat.MoveToSafe(!global.systemParameter.ManualMode, ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                global.RCut.CutState = CutTaskState.COMPLETED;
                                global.RPlat.CurrPlatSatus = PlatState.Complete;
                            }
                            Common.Common.WriteMessage(true, ThisFile, "ChangeToolThread", 0, " -->Knife Change Completed");
                        }
                    }
                    else
                    {
                        CloseChangeToolPop();

                        //状态待确认
                        if (left)
                        {
                            ret = global.LPlat.MoveToSafe(!global.systemParameter.ManualMode, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            global.LCut.CutState = CutTaskState.COMPLETED;
                            global.LPlat.CurrPlatSatus = PlatState.Complete;
                        }
                        else
                        {
                            ret = global.RPlat.MoveToSafe(!global.systemParameter.ManualMode, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            global.RCut.CutState = CutTaskState.COMPLETED;
                            global.RPlat.CurrPlatSatus = PlatState.Complete;
                        }
                        Common.Common.WriteMessage(true, ThisFile, "ChangeToolThread", 0, " -->Knife Change Completed");
                    }
                }
                else
                {
                    if (global.systemParameter.CutterTotalNum == global.systemParameter.platCutterNum)
                    {
                        if (err == (int)SystemErr.Err_Cutter_Inventory_Failed)
                        {
                            if (global.systemParameter.ExtramanpModel)
                            {
                                Common.Common.SwitchExtramanAlarm(true, ref err);
                            }
                            string msg = Common.Common.GetErrDescription((int)SystemErr.Err_Cutter_Inventory_Failed);
                            Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", (int)SystemErr.Err_Cutter_Inventory_Failed, msg);
                            global.Machine.MachinePause(Machine.MachineSigType.PAUSE, (int)SystemErr.Err_Pause, ref err);
                            Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                            MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.F("左平台当前换刀位换刀失败，错误原因：{0}，点击YES将继续下一刀槽位换刀，点击NO将停止换刀并停机", msg), MessageButton.YesNo);
                            Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, r.Type.ToString());
                            if (r.Type == ResultType.Yes)
                            {
                                global.Machine.MachineResume(ref err);
                                if (global.IsEmerg)
                                    return false;
                                global.systemParameter.CutterNumber = global.systemParameter.CutterTotalNum;
                                global.systemParameter.LeftCutterNumber = global.systemParameter.platCutterNum;
                                if (global.RPlat != null)
                                {
                                    global.systemParameter.RightCutterNumber = global.systemParameter.platCutterNum;
                                }
                                Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                                Common.Common.SwitchExtramanAlarm(false, ref err);
                                goto START;
                            }
                            else
                            {
                                return false;
                            }
                        }
                        else
                        {
                            err = (int)SystemErr.Err_Cutter_AutoChanage_Failed;
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                    }
                    if (global.RPlat == null || global.systemParameter.SinglePlatMode)
                    {
                        err = (int)SystemErr.Err_Cutter_AutoChanage_Failed;
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }
                    if (left)
                    {
                        //等待右平台状态
                        while (global.RunFlag)
                        {
                            if ((global.RPlat.CurrPlatSatus == Seprays.Platform.PlatState.Idel
                                || global.RPlat.CurrPlatSatus == Seprays.Platform.PlatState.Material)
                                && global.palletize.State != TaskState.WORK)
                                break;
                            Thread.Sleep(100);
                        }

                    }

                    ret = global.RCut.AutoChangeTool(CutterType.Milling, true, ref complete, ref err);
                    if (!ret)
                    {
                        if (err == (int)SystemErr.Err_Cutter_Inventory_Failed || err == (int)SystemErr.Err_KniftChange_FIND_MARK_FAIL)
                        {
                            int iErr = (err == (int)SystemErr.Err_Cutter_Inventory_Failed ? 0 : 1);
                            if (global.systemParameter.ExtramanpModel)
                            {
                                Common.Common.SwitchExtramanAlarm(true, ref err);
                            }
                            string msg = Common.Common.GetErrDescription(err);
                            Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, msg);
                            global.Machine.MachinePause(Machine.MachineSigType.PAUSE, (int)SystemErr.Err_Pause, ref err);
                            Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                            MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.F("右平台当前换刀位换刀失败，错误原因：{0}，点击YES将继续下一刀槽位换刀，点击NO将停止换刀并停机", msg), MessageButton.YesNo);
                            Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, r.Type.ToString());
                            if (r.Type == ResultType.Yes)
                            {
                                if (iErr==0)
                                {
                                    global.systemParameter.CutterNumber = global.systemParameter.CutterTotalNum;
                                    global.systemParameter.RightCutterNumber = global.systemParameter.platCutterNum;
                                    global.systemParameter.LeftCutterNumber = global.systemParameter.platCutterNum;
                                }
                                global.Machine.MachineResume(ref err);
                                if (global.IsEmerg)
                                    return false;

                                Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                                Common.Common.SwitchExtramanAlarm(false, ref err);
                                goto START;
                            }
                            else
                            {
                                return false;
                            }
                        }
                        else
                            goto ERR;
                    }

                    if (!complete)
                    {
                        if (global.systemParameter.RightCutterNumber == 0 && !global.systemParameter.EnableLeftPlatform)
                        {
                            Common.Common.SwitchExtramanAlarm(true, ref err);
                            string msg = Common.Common.GetErrDescription((int)SystemErr.Err_Cutter_Inventory_Failed);
                            Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", (int)SystemErr.Err_Cutter_Inventory_Failed, msg);
                            global.Machine.MachinePause(Machine.MachineSigType.PAUSE, (int)SystemErr.Err_Pause, ref err);
                            Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                            MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.F("右平台当前换刀位换刀失败，错误原因：{0}，点击YES将继续下一刀槽位换刀，点击NO将停止换刀并停机", msg), MessageButton.YesNo);
                            Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, r.Type.ToString());
                            if (r.Type == ResultType.Yes)
                            {
                                global.Machine.MachineResume(ref err);
                                if (global.IsEmerg)
                                    return false;
                                global.systemParameter.CutterNumber = global.systemParameter.CutterTotalNum;
                                global.systemParameter.LeftCutterNumber = global.systemParameter.platCutterNum;
                                if (global.RPlat != null)
                                {
                                    global.systemParameter.RightCutterNumber = global.systemParameter.platCutterNum;
                                }
                                Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                                Common.Common.SwitchExtramanAlarm(false, ref err);
                                goto START;
                            }
                            else
                            {
                                return false;
                            }
                        }
                        else
                        {
                            err = (int)SystemErr.Err_Cutter_AutoChanage_Failed;
                            goto ERR;
                        }
                    }
                    else
                    {
                        CloseChangeToolPop();
                        //状态待确认
                        if (left)
                        {
                            ret = global.LPlat.MoveToSafe(!global.systemParameter.ManualMode, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            global.LCut.CutState = CutTaskState.COMPLETED;
                            global.LPlat.CurrPlatSatus = PlatState.Complete;
                        }
                        else
                        {
                            ret = global.RPlat.MoveToSafe(!global.systemParameter.ManualMode, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            global.RCut.CutState = CutTaskState.COMPLETED;
                            global.RPlat.CurrPlatSatus = PlatState.Complete;
                        }
                        Common.Common.WriteMessage(true, ThisFile, "ChangeToolThread", 0, " -->Knife Change Completed");
                    }
                }
            }
            return true;
        ERR:
            CloseChangeToolPop();
            if (err != 0)
            {
                string msg = Common.Common.GetErrDescription(err);
                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", err, run1 + bladeChangeFail + "," + msg);
            }
            return false;
        }


        /// <summary>
        /// 自动换刀提示框
        /// </summary>
        /// <param name="PlatName"></param>
        /// <param name="msg"></param>
        private static void AutoShowChangToolTips(int PlatName, string msg)
        {
            if (global.systemParameter.ToolChangeMode == 1)
            {
                System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                {
                    MainWindow.mainWindow.AutomaticToolChangeInfoPopup.VerticalOffset = 160;
                    MainWindow.mainWindow.AutomaticToolChangeInfoPopup.HorizontalOffset = (MainWindow.mainWindow.Width - MainWindow.mainWindow.AutomaticToolChangeInfoPopupGrid.Width) / 2;
                    MainWindow.mainWindow.AutomaticToolChangeInfoPopup.IsOpen = true;
                }));
                Common.Common.WriteMessage(false, ThisFile, "AutoShowChangToolTips", (int)SystemErr.Err_Cutter_AutoChanage_Failed, run2 + msg);
            }

        }

        /// <summary>
        /// 关闭自动换刀提示
        /// </summary>
        private static void CloseChangeToolPop()
        {
            System.Windows.Application.Current.Dispatcher.InvokeAsync(new Action(() =>
            {
                if (MainWindow.mainWindow.AutomaticToolChangeInfoPopup.IsOpen)
                {
                    MainWindow.mainWindow.AutomaticToolChangeInfoPopup.IsOpen = false;

                    //MainWindow.mainWindow.SetMainWindowCutDistance(global.systemParameter.CutDistance / 1000,  global.systemParameter.Lifetime);
                    //MainWindow.mainWindow.SetMainWindowSegmentNuber(global.systemParameter.CurSegmentNuber, global.systemParameter.SegmentNuber);
                    //要增加双机头时右机头的刀具与寿命记录处理
                }
            }));
        }
    }
}
