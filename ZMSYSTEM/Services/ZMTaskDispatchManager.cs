using Seprays.Model.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Seprays.Core;
using Seprays.Platform;
using ZMSYSTEM.UI;
using ZMSYSTEM.Common;
using Seprays.Core.Tools;
using HalconDotNet;
using System.Windows;
using System.Drawing;
using System.Windows.Controls;
using Seprays.Vision;
using Seprays.Core.Control;
using ZMSYSTEM.Control;
using Seprays.Motion;
using Seprays.Cutting.Interface;
using ZMSYSTEM.Altimetry;
using ZMSYSTEM.Scan;
using Seprays.Model;
using Seprays.Core.ThreadManage;
using ZMSYSTEM.MES;
using Seprays.Core.Log;
using EdgeAlignInspect;
using Seprays.EdgeFound;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;

namespace ZMSYSTEM.Services
{
    public class ZMTaskDispatchManager
    {
        private const string ThisFile = "ZMTaskDispatchManager";
        private bool LBtnClick = false;
        private bool RBtnClick = false;
        private bool StopBtn = false;
        private static string mesCode1 = "";
        private static string mesCode2 = "";
        private bool _StartBtn = false;
        public static bool masterFlag = false;
        public static bool m_hadOpenDev;
        //private bool _stopRun = false;
        //private static bool ChangeKnife = false;

        /// <summary>
        /// 左切割失败消息
        /// </summary>
        private string leftFailMsg = string.Empty;
        /// <summary>
        /// 右切割失败消息
        /// </summary>
        private string rightFailMsg = string.Empty;

        private static string millDiaWarnLeft => Lang.T("警告：左档案与运行时铣刀直径不匹配，无法启动设备，请确认");
        private static string millDiaWarnRight => Lang.T("警告：右档案与运行时铣刀直径不匹配，无法启动设备，请确认");
        private static string leftCuttingAxisTask => Lang.T("左切割轴切割任务");
        private static string deviceRunningReset => Lang.T("设备已处于运行中，请复归...");
        private static string run2 => Lang.T("-->运行:-->");
        private static string mes61 => Lang.T("寻边补偿发生异常！");
        private static string mes56 => Lang.T("右切割检测异常失败，请手动拿出！");
        private static string mes60 => Lang.T("右寻边补偿发生异常，补偿值设为0！");
        private static string mes54 => Lang.T("右平台MARK点查找失败，请手动拿出！");
        private static string mes55 => Lang.T("左切割检测异常失败，请手动拿出！");
        private static string mes59 => Lang.T("左寻边补偿发生异常，补偿值设为0！");
        private static string mes53 => Lang.T("左平台MARK点查找失败，请手动拿出！");
        private static string rightPallet => Lang.T("右台板");
        private static string leftPallet => Lang.T("左台板");
        private static string runMarkSearchFail => Lang.T("->运行:-->MARK点查找失败,手动查找MARK");
        private static string runMarkSearchFail2 => Lang.T("-->运行:-->MARK点查找失败");
        private static string rErrCutteFailed => Lang.T("-->运行:-->右边测量直径失败");
        private static string lErrCutteFailed => Lang.T("-->运行:-->左边测量直径失败");
        private static string boardSeparationStart => Lang.T("-->运行:-->分板任务开始运行");
        private static string cuttingTaskAbort => Lang.T("-->运行:-->切割任务已中止,请修正切割笔记录数据");
        private static string heightNotSet => Lang.T("-->运行:-->作业高度未设定,已停止切割");
        private static string leftCutError => Lang.T("-->运行:-->左切割任务异常,已停止切割");
        private static string leftPlat => Lang.T("左切割平台:");
        private static string rightCuttingStart => Lang.T("-->右切割任务开始运行");
        private static string rightCutError => Lang.T("-->运行:-->右切割任务异常");
        private static string rightPlat => Lang.T("右切割平台:");
        private static string runHeightMeasureFail => Lang.T("-->运行:-->测高失败，异常原因：");
        private static string pleaseManuallyRemoveTheProduct => Lang.T("请手动拿出产品");
        private static string scanFailReason => Lang.T("扫码失败，异常原因：");

        private static readonly ZMTaskDispatchManager m_my = new ZMTaskDispatchManager();

        public ZMTaskDispatchManager()
        {
            m_hadOpenDev = false;
        }

        public static ZMTaskDispatchManager GetInstance()
        {
            return m_my;
        }

        public int StartService()
        {
            if (m_hadOpenDev)
            {
                return 0;
            }

            masterFlag = true;
            new Thread(() =>
            {
                masterController();
            }).Start();

            m_hadOpenDev = true;
            return 0;
        }

        private object _obj = new object();
        private static readonly object _singleSpindleLock = new object();
        public bool InitCompleted = false;

        private void Plat_RecvEvent(string sType, int flag)
        {
            bool ret = true;
            int err = 0;
            bool bInter = false;
            if (global.IsDoubleSpindles)
            {
                bInter = global.LeftCutInit || global.RightCutInit;
            }
            else
            {
                bInter = global.LeftCutInit && global.RightCutInit;

            }
            if (bInter)
            {
                if (global.IsChangeing)
                {
                    for (; ; )
                    {
                        if (global.IsEmerg) return;
                        if (!global.IsChangeing)
                        {
                            break;
                        }
                        if (global.IsEmerg) return;
                        if (!global.RunFlag) return;
                        Thread.Sleep(100);
                    }

                }
                if (!global.systemParameter.ManualMode)
                {
                    if (global.Machine.currMachineState != MachineState.STARTING)
                    {
                        if (flag == 1)
                        {
                            switch (sType)
                            {
                                case "OnLineRunPlatClick":
                                    if (global.LPlat.CurrPlatPos == PlatPos.SafePos)
                                    {
                                        if (global.systemParameter.AltimetryCheck && global.leftParameter.EnableAltimetry && global.systemParameter.LaserLocationZ)
                                        {
                                            ret = global.LPlat.CoverClose(ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                            ret = global.LPlat.MoveToWorkTask(ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        }
                                        else
                                        {
                                            ret = global.LPlat.MoveToWork(ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        }
                                        global.LCut.CutState = CutTaskState.IDEL;
                                        LBtnClick = true;
                                    }
                                    else
                                    {
                                        string warn = string.Format("左平台收到 OnLineRunPlatClick 但当前位置非安全位，已跳过启动！CurrPlatPos={0}, CurrPlatSatus={1}",
                                        global.LPlat.CurrPlatPos, global.LPlat.CurrPlatSatus);
                                        MyLog.ErrLog(" " + warn);
                                        Common.Common.WriteMessage(false, ThisFile, "Plat_RecvEvent", 0, warn);
                                    }
                                    break;

                            }
                        }
                        else if (flag == 2)
                        {
                            switch (sType)
                            {
                                case "OnLineRunPlatClick":
                                    if (global.RPlat.CurrPlatPos == PlatPos.SafePos)
                                    {
                                        if (global.systemParameter.AltimetryCheck && global.rightParameter.EnableAltimetry && global.systemParameter.LaserLocationZ)
                                        {
                                            ret = global.RPlat.CoverClose(ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                            ret = global.RPlat.MoveToWorkTask(ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        }
                                        else
                                        {
                                            ret = global.RPlat.MoveToWork(ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        }
                                        global.RCut.CutState = CutTaskState.IDEL;
                                        RBtnClick = true;
                                    }
                                    else
                                    {
                                        string warn = string.Format("右平台收到 OnLineRunPlatClick 但当前位置非安全位，已跳过启动！CurrPlatPos={0}, CurrPlatSatus={1}",
                                        global.RPlat.CurrPlatPos, global.RPlat.CurrPlatSatus);
                                        MyLog.ErrLog(" " + warn);
                                        Common.Common.WriteMessage(false, ThisFile, "Plat_RecvEvent", 0, warn);
                                    }
                                    break;
                            }
                        }
                        else
                        {
                            Common.Common.ShowMessageBox(flag);
                        }
                    }
                }
                else
                {
                    if (global.Machine.currMachineState == MachineState.STOPPING)
                    {
                        return;
                    }
                    if (/*global.Machine.currMachineState == MachineState.STARTING ||*/
                        global.Machine.currMachineState == MachineState.RUN)
                    {
                        if (flag == 1)
                        {

                            if (global.LPlat.CurrPlatSatus != PlatState.Idel)
                            {
                                global.LPlat.ClearPlatClickState();
                                return;
                            }
                            if (global.LCut.CutState != CutTaskState.IDEL)
                            {
                                global.LPlat.ClearPlatClickState();
                                return;
                            }
                            if (global.systemParameter.EnableLeftPlatform)
                            {
                                global.LPlat.ClearPlatClickState();
                                return;
                            }
                            if (InitCompleted) return;
                            if (!global.LeftCutInit) return;
                            switch (sType)
                            {
                                case "PlatClick":
                                case "PlatDoubleClick":
                                    if (global.LPlat.CurrPlatPos == PlatPos.SafePos)
                                    {
                                        if (global.systemParameter.spindlesType != SpindlesType.Saw && global.systemParameter.spindlesType != SpindlesType.DoubleSaw)
                                        {
                                            if (Math.Abs(global.systemParameter.CutterDiameter - global.leftParameter.CutterDiameter) > 1e-5)
                                            {
                                                MessageResult result2 = Seprays.Core.Control.MessageWindow.ShowDialog(millDiaWarnLeft, MessageButton.Yes, MessageLevel.None);
                                                Common.Common.WriteMessage(false, ThisFile, "Plat_RecvEvent", (int)SystemErr.Err_None, millDiaWarnLeft);
                                                return;
                                            }
                                        }


                                        if (global.systemParameter.ScanCodeType == Seprays.Apparatus.ScannerType.USB && global.leftParameter.EnableScan
                                           && global.systemParameter.SubstrateScan)
                                        {
                                            string barcode = "";
                                            System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                                            {
                                                barcode = MainWindow.mainWindow.ScanCode;
                                            }));
                                            if (string.IsNullOrWhiteSpace(barcode))
                                            {
                                                MessageBox.Show(Lang.T("左条码为空，请先扫码"));
                                                return;
                                            }
                                        }

                                        InitCompleted = true;
                                        Common.Common.SwitchExtramanAlarm(false, ref err);
                                        Common.Common.ExtramanMaterial(1, false, ref err);
                                        if (global.systemParameter.AltimetryCheck && global.leftParameter.EnableAltimetry && global.systemParameter.LaserLocationZ)
                                        {
                                            ret = global.LPlat.CoverClose(ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                            ret = global.LPlat.MoveToWorkTask(ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        }
                                        else
                                        {
                                            ret = global.LPlat.MoveToWork(ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        }
                                        Common.Common.SwitchExtramanAlarm(false, ref err);
                                        LBtnClick = true;
                                        InitCompleted = false;
                                    }
                                    else if (global.LPlat.CurrPlatPos == PlatPos.Workpos &&
                                        global.LCut.CutState == CutTaskState.IDEL)
                                    {
                                        LBtnClick = false;
                                        ret = global.LPlat.MoveToSafe(false, ref err);
                                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    }
                                    break;
                            }
                        }
                        else if (flag == 2)
                        {
                            if (global.RPlat.CurrPlatSatus != PlatState.Idel)
                            {
                                global.RPlat.ClearPlatClickState();
                                return;
                            }
                            if (global.RCut.CutState != CutTaskState.IDEL)
                            {
                                global.RPlat.ClearPlatClickState();
                                return;
                            }
                            if (global.systemParameter.EnableRightPlatform)
                            {
                                global.RPlat.ClearPlatClickState();
                                return;
                            }
                            if (InitCompleted) return;
                            if (!global.RightCutInit) return;
                            switch (sType)
                            {
                                case "PlatClick":
                                case "PlatDoubleClick":
                                    if (global.RPlat.CurrPlatPos == PlatPos.SafePos)
                                    {
                                        if (global.systemParameter.spindlesType != SpindlesType.Saw && global.systemParameter.spindlesType != SpindlesType.DoubleSaw)
                                        {
                                            if (Math.Abs(global.systemParameter.CutterDiameter - global.rightParameter.CutterDiameter) > 1e-5)
                                            {
                                                MessageResult result2 = Seprays.Core.Control.MessageWindow.ShowDialog(millDiaWarnRight, MessageButton.Yes, MessageLevel.None);
                                                Common.Common.WriteMessage(false, ThisFile, "Plat_RecvEvent", (int)SystemErr.Err_None, millDiaWarnRight);
                                                return;
                                            }
                                        }

                                        if (global.systemParameter.ScanCodeType == Seprays.Apparatus.ScannerType.USB && global.rightParameter.EnableScan
                                           && global.systemParameter.SubstrateScan)
                                        {
                                            string barcode = "";
                                            System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                                            {
                                                barcode = MainWindow.mainWindow.ScanCode;
                                            }));
                                            if (string.IsNullOrWhiteSpace(barcode))
                                            {
                                                MessageBox.Show(Lang.T("右条码为空，请先扫码"));
                                                return;
                                            }
                                        }

                                        InitCompleted = true;
                                        Common.Common.ExtramanMaterial(2, false, ref err);
                                        Common.Common.SwitchExtramanAlarm(false, ref err);
                                        if (global.systemParameter.AltimetryCheck && global.rightParameter.EnableAltimetry && global.systemParameter.LaserLocationZ)
                                        {
                                            ret = global.RPlat.CoverClose(ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                            ret = global.RPlat.MoveToWorkTask(ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        }
                                        else
                                        {
                                            ret = global.RPlat.MoveToWork(ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        }
                                        Common.Common.ExtramanMaterial(2, false, ref err);
                                        RBtnClick = true;
                                        InitCompleted = false;
                                    }
                                    else if (global.RPlat.CurrPlatPos == PlatPos.Workpos &&
                                        global.RCut.CutState == CutTaskState.IDEL)
                                    {
                                        RBtnClick = false;
                                        ret = global.RPlat.MoveToSafe(false, ref err);
                                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    }

                                    break;
                            }
                        }
                    }
                }
            }

            return;

        ERR:
            global.RunFlag = false;
            InitCompleted = false;
            if (!global.IsEmerg && !global.isStoping)
            {
                string msg = "";
                if (flag == 1)
                {
                    msg = leftCutError;
                }
                else if (flag == 2)
                {
                    msg = rightCutError;
                }
                msg += Common.Common.GetErrDescription(err);
                Common.Common.WriteMessage(false, ThisFile, "Plat_RecvEvent", err, msg);
                //关闭主轴 这些代码待完善
                //global.LCut.ChiefAxisStop(ref err);
                //if (global.RCut != null)
                //{
                //    global.RCut.ChiefAxisStop(ref err);
                //}
                //ret = Common.Common.ExtramanFeed(1, false, ref err);
                Common.Common.AbnormalExitThread(msg);
            }
        }


        /// <summary>
        /// 运行服务 这里要重改
        /// </summary>
        public void masterController()
        {
            //while (masterFlag)
            //{
            if (global.Machine.currMachineState != MachineState.RUN)
            {
                //if (StartBtn == true)
                //{
                global.isStoping = false;
                //_stopRun = false;
                int err = 0;
                if (!global.RunFlag)
                {
                    global.Machine.SetMachineState(MachineState.RUN);
                    global.RunFlag = true;
                    global.LeftFindMark = false;
                    global.RightFindMark = false;

                    if (!global.systemParameter.PassMode && !global.systemParameter.EnableLeftPlatform)
                    {
                        //if (global.systemParameter.EnableRightPlatform)
                        //{
                        //    if (global.systemIO.Output.DustClosed2.enable)
                        //    {
                        //        global.motion.SetOutput(global.systemIO.Output.DustClosed2.index, 0, ref err);
                        //    }
                        //}
                        //左切割任务
                        global.leftCroptask.CreateTask(leftCuttingAxisTask, LeftRunThread);
                        global.leftCroptask.StartTask();
                        global.LCut.RecvEvent -= LCut_RecvEvent;
                        global.LCut.RecvEvent += LCut_RecvEvent;
                    }
                    global.LPlat.RecvEvent -= Plat_RecvEvent;
                    global.LPlat.RecvEvent += Plat_RecvEvent;
                    global.LPlat.Start(ref err);
                    if (global.RPlat != null && !global.systemParameter.EnableRightPlatform)
                    {
                        //if (global.systemParameter.EnableLeftPlatform)
                        //{
                        //    if (global.systemIO.Output.DustClosed2.enable)
                        //    {
                        //        global.motion.SetOutput(global.systemIO.Output.DustClosed2.index, 0, ref err);
                        //    }
                        //}
                        if (!global.systemParameter.SinglePlatMode && !global.systemParameter.PassMode)
                        {
                            global.rightCroptask.CreateTask(leftCuttingAxisTask, RightRunThread);
                            global.rightCroptask.StartTask();
                            global.RCut.RecvEvent -= RCut_RecvEvent;
                            global.RCut.RecvEvent += RCut_RecvEvent;
                        }

                        global.RPlat.RecvEvent -= Plat_RecvEvent;
                        global.RPlat.RecvEvent += Plat_RecvEvent;
                        global.RPlat.Start(ref err);

                    }
                    if (!global.systemParameter.PassMode)
                    {
                        //换刀任务
                        KnifeChangeService.StartService();
                    }
                    // 主轴监控逻辑待做兼容性开发
                    if (global.systemParameter.spindlesType != SpindlesType.Saw && !global.systemParameter.PassMode)
                    {
                        //主轴管理
                        SpindleService.StartService();
                    }
                    if (global.IsOnLine && !global.systemParameter.ManualMode)
                    {
                        //Console.WriteLine("TRANSFER TASK");
                        global.palletize.RecvEvent -= Palletize_RecvEvent;
                        global.palletize.RecvEvent += Palletize_RecvEvent;
                        //入料轨道

                        FeedService.StartService();

                        //出料轨道

                        DischargeService.StartService();
                        //入料任务
                        PalletizeFeedService.StartService();

                        //出料任务
                        PalletizeDischargeService.StartService();
                        if (global.systemParameter.DownReflux)
                        {
                            RefluxService.StartService();
                        }
                    }

                    //老化模式
                    if (global.systemParameter.TestMode)
                    {
                        AgingService.StartService();
                    }
                }
                else
                {
                    //Common.Common.ShowMessageBox(deviceRunningReset);
                    Seprays.Core.Control.MessageWindow.ShowDialog(deviceRunningReset, MessageButton.Yes, MessageLevel.Error);
                }
            }

        }
        private static readonly object _markLock = new object();
        //20260525
        private bool EdgeOffsetProcess(int platNo, int PathIndex, ref int err)
        {
            try
            {
                // global.cameraOne.ExposureTime = global.leftParameter.LightFunction8; //后续可能需要改变亮度
                Thread.Sleep(global.systemParameter.MarkDelay);
                EdgeSearchPar par = new EdgeSearchPar();
                par.ini();
                int repet = 0;
                float offsetDist = 0;
                if (platNo == 1)
                {
                    if (global.leftParameter.SearchForOffsetStart.ContainsKey(PathIndex.ToString())) par = global.leftParameter.SearchForOffsetStart[PathIndex.ToString()];
                    else par = new EdgeSearchPar();
                    global.LCut.EdgeOffsetY = 0; global.LCut.EdgeOffsetX = 0;
                }

                if (platNo == 2)
                {
                    if (global.rightParameter.SearchForOffsetStart.ContainsKey(PathIndex.ToString())) par = global.rightParameter.SearchForOffsetStart[PathIndex.ToString()];
                    else par = new EdgeSearchPar();
                    global.RCut.EdgeOffsetY = 0; global.RCut.EdgeOffsetX = 0;
                }



                par.pixPoint = MainWindow.cameraPage.GetCurrMousePos();
            START:

                Bitmap bitmap = null;
                if (global.CurrPlat.PlatName == 1) MainWindow.cameraPage.GetHobjectImage(global.LPlat.PlatName, ref bitmap);
                else if (global.CurrPlat.PlatName == 2) MainWindow.cameraPage.GetHobjectImage(global.RPlat.PlatName, ref bitmap);
                if (bitmap == null)
                {
                    Thread.Sleep(10);
                    if (repet < 5)
                    {
                        repet++;
                        goto START;
                    }
                }
                EdgeSearchResult result = new EdgeSearchResult();
                double offsetPix = MainWindow.cameraPage.ProcessEdgeOffset(bitmap, ref par, false, false, ref result.P1, ref result.P2);
                float offsetMm = 0;//记录偏移值
                float orgDistMm = 0;
                orgDistMm = (float)par.stdDistance;//当时做的时候的值保存了下来了
                if (offsetPix != 99999)//没有发生错误
                {
                    result.Success = true;

                    // 0:up 1:dn 2:left 3:right
                    switch (par.searchIndex)
                    {
                        case 0:

                            offsetMm = (float)offsetPix * global.systemParameter.ResolutionY;
                            if (platNo == 1)
                            {
                                global.LCut.EdgeOffsetY = offsetMm - (float)par.stdDistance;
                                offsetDist = global.LCut.EdgeOffsetY;

                            }
                            else
                            {

                                global.RCut.EdgeOffsetY = offsetMm - (float)par.stdDistance;
                                offsetDist = global.RCut.EdgeOffsetY;
                            }

                            break;
                        case 1:
                            offsetMm = (float)offsetPix * global.systemParameter.ResolutionY;
                            if (platNo == 1)
                            {
                                global.LCut.EdgeOffsetY = (float)par.stdDistance - offsetMm;
                                offsetDist = global.LCut.EdgeOffsetY;
                            }
                            else
                            {
                                global.RCut.EdgeOffsetY = (float)par.stdDistance - offsetMm;
                                offsetDist = global.RCut.EdgeOffsetY;
                            }

                            break;
                        case 2:
                            offsetMm = (float)offsetPix * global.systemParameter.ResolutionX;
                            if (platNo == 1)
                            {
                                global.LCut.EdgeOffsetX = offsetMm - (float)par.stdDistance;
                                offsetDist = global.LCut.EdgeOffsetX;
                            }
                            else
                            {
                                global.RCut.EdgeOffsetX = offsetMm - (float)par.stdDistance;
                                offsetDist = global.RCut.EdgeOffsetX;
                            }
                            break;
                        case 3:
                            offsetMm = (float)offsetPix * global.systemParameter.ResolutionX;
                            if (platNo == 1)
                            {
                                global.LCut.EdgeOffsetX = (float)par.stdDistance - offsetMm;
                                offsetDist = global.LCut.EdgeOffsetX;
                            }
                            else
                            {
                                global.RCut.EdgeOffsetX = (float)par.stdDistance - offsetMm;
                                offsetDist = global.RCut.EdgeOffsetX;
                            }
                            break;



                    }
                    //太小了就不补了20260525
                    if (Math.Abs(global.LCut.EdgeOffsetY) <= 0.01) global.LCut.EdgeOffsetY = 0;
                    if (Math.Abs(global.LCut.EdgeOffsetX) <= 0.01) global.LCut.EdgeOffsetX = 0;
                    if (Math.Abs(global.RCut.EdgeOffsetY) <= 0.01) global.RCut.EdgeOffsetY = 0;
                    if (Math.Abs(global.RCut.EdgeOffsetX) <= 0.01) global.RCut.EdgeOffsetX = 0;
                }
                else
                {
                    result.Success = false;
                    if (platNo == 1) //发生错误了， 不补了保证生产继续
                    {
                        global.LCut.EdgeOffsetY = 0; global.LCut.EdgeOffsetX = 0;
                    }
                    else
                    {
                        global.RCut.EdgeOffsetY = 0; global.RCut.EdgeOffsetX = 0;
                    }
                    offsetDist = 0;
                    result.Success = false;
                    result.ErrMessage = mes61;
                    return false;
                }
                string extMsg = $"OrigDist: {orgDistMm:F3}\r\n" + $"currDist: {offsetMm:F3}\r\n" + $"offsetDist: {offsetDist:F3}\r\n";
                string msg = Common.Common.BuildEdgeOffsetDebugMessage(result, extMsg);
                Common.Common.WriteMessage(result.Success, ThisFile, "EdgeOffset", (int)SystemErr.Err_None, msg);
                bitmap.Dispose();
                par = null;
                return true;
            }
            catch (Exception ex)
            {

                if (platNo == 1)
                {
                    global.LCut.EdgeOffsetY = 0; global.LCut.EdgeOffsetX = 0;
                }
                else
                {
                    global.RCut.EdgeOffsetY = 0; global.RCut.EdgeOffsetX = 0;
                }
                //  global.LeftCutFail = true; 是否要报平台错误？
                Common.Common.WriteMessage(false, ThisFile, "EdgeOffset", (int)SystemErr.Err_None, ex.ToString());
                return false;


            }
        }

        /// <summary>
        /// 移载任务事件
        /// </summary>
        /// <param name="sType"></param>
        /// <param name="flag"></param>
        public void Palletize_RecvEvent(string sType, int flag)
        {
            int err = 0;
            switch (flag)
            {
                case (int)Seprays.Palletize.PalletizeEventType.PALLETIZE_LOG:
                    //Common.Common.LightingControlAndBuzzer(false, false, true, 2, ref err);
                    Common.Common.WriteMessage(false, "Palletize", "", 0, sType);
                    break;
                case (int)Seprays.Palletize.PalletizeEventType.OPEN_BUZZER:
                    Common.Common.LightingControlAndBuzzer(false, false, true, 2, ref err);
                    break;
                case (int)Seprays.Palletize.PalletizeEventType.CLOSE_BUZZER:
                    App.Current.Dispatcher.Invoke(new Action(() =>
                    {
                        if (!global.Machine.WindowAlive() && !MainWindow.mainWindow.ManualCalMarkPopup.IsOpen)
                        {
                            Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                        }
                    }));
                    break;
                case (int)Seprays.Palletize.PalletizeEventType.TASKIN_FAIL:
                case (int)Seprays.Palletize.PalletizeEventType.FEED_PLATEDETEC:
                    global.FeedAllow = true;
                    if (global.systemIO.Axis.iAxisCJ.Enable)
                    {
                        Common.Common.ExceptionShow(sType, 1);
                    }
                    else
                    {
                        Common.Common.ExceptionShow(sType);
                    }
                    break;
                case (int)Seprays.Palletize.PalletizeEventType.MATERIALTAKE_FAIL:
                case (int)Seprays.Palletize.PalletizeEventType.MATERIAL_PLATEDETEC:
                case (int)Seprays.Palletize.PalletizeEventType.MATERIAL_VACUUM_FAIL:
                case (int)Seprays.Palletize.PalletizeEventType.MATERIALTAKE_VACUUM_FAIL:
                case (int)Seprays.Palletize.PalletizeEventType.DISCHARGE_FAIL:
                case (int)Seprays.Palletize.PalletizeEventType.Discharge_Track_TimeOut_Failed:
                case (int)Seprays.Palletize.PalletizeEventType.Reflux_TrackIN_TimeOut_Failed:
                case (int)Seprays.Palletize.PalletizeEventType.Reflux_TrackIN_Failed:
                case (int)Seprays.Palletize.PalletizeEventType.Reflux_TrackOut_Failed:
                    if (global.systemIO.Axis.iAxisCJ.Enable)
                    {
                        Common.Common.ExceptionShow(sType, 1);
                    }
                    else
                    {
                        Common.Common.ExceptionShow(sType);
                    }
                    break;
                case (int)Seprays.Palletize.PalletizeEventType.Palletize_Scan:
                    if ((global.systemParameter.TrackScan || global.systemParameter.TransferScan) &&
                         global.leftParameter.EnableTrackScan && global.rightParameter.EnableTrackScan)
                    {
                        if (!ScanBorder.ScanTask(global.LPlat.PlatName, ref err))
                        {
                            if (global.systemParameter.TestMode) global.palletize.ScanResult = true;
                            else
                            {
                                global.palletize.ScanResult = false;
                                Common.Common.ExceptionShow("扫码失败: " + Common.Common.GetErrDescription(err));
                            }
                        }
                    }
                    break;
                case (int)Seprays.Palletize.PalletizeEventType.MATERIALTAKE_CHECK:
                    string msg = "";
                    bool ret = false;

                    global.palletize.MaterialState = false;
                    if (global.systemParameter.AltimetryCheck && global.systemParameter.LaserLocationMZ)
                    {
                        global.LeftAltimetryRetry = false;
                        int rpt = 0;
                        if (sType == global.LPlat.PlatName.ToString() && global.leftParameter.EnableAltimetry)
                        {
                        Altimetry:
                            ret = LaserAltimetry.AltimetryTask(Convert.ToInt32(sType), ref err, ref msg);
                            if (!ret)
                            {
                                Common.Common.WriteMessage(false, ThisFile, "Palletize_RecvEvent", err, leftPallet + runHeightMeasureFail + Common.Common.GetErrDescription(err) + "," + pleaseManuallyRemoveTheProduct);
                                if (msg == "")
                                {
                                    msg = leftPallet + ":" + runHeightMeasureFail + Common.Common.GetErrDescription(err) + "," + pleaseManuallyRemoveTheProduct;
                                }
                                else
                                {
                                    msg = leftPallet + ":" + msg;
                                }

                                if (global.systemParameter.AltimetryRetry && rpt < 1)
                                {
                                    rpt++;
                                    msg += "，点击YES复测，点击NO人工取走";
                                    Common.Common.ExceptionShow(msg, 4);
                                    if (global.LeftAltimetryRetry)
                                    {
                                        global.LeftAltimetryRetry = false;
                                        goto Altimetry;
                                    }
                                }
                                else
                                {
                                    msg += ",请人工取走";
                                    Common.Common.ExceptionShow(msg);
                                }
                                global.palletize.MaterialState = true;
                                //    if (!LaserAltimetry.AltimetryTask(Convert.ToInt32(sType), ref err, ref msg))
                                //{
                                //    global.palletize.MaterialState = true;
                                //    msg = $"左平台:置料异常，请打开安全门取出！错误原因:{Common.Common.GetErrDescription(err)},错误码{err}";
                                //    Common.Common.ExceptionShow(msg);
                                //}
                            }
                        }
                        else if (sType == global.RPlat.PlatName.ToString() && global.rightParameter.EnableAltimetry)
                        {
                        Altimetry:
                            ret = LaserAltimetry.AltimetryTask(Convert.ToInt32(sType), ref err, ref msg);
                            if (!ret)
                            {
                                Common.Common.WriteMessage(false, ThisFile, "Palletize_RecvEvent", err, rightPallet + runHeightMeasureFail + Common.Common.GetErrDescription(err) + "," + pleaseManuallyRemoveTheProduct);
                                if (msg == "")
                                {
                                    msg = rightPallet + ":" + runHeightMeasureFail + Common.Common.GetErrDescription(err) + "," + pleaseManuallyRemoveTheProduct;
                                }
                                else
                                {
                                    msg = rightPallet + ":" + msg;
                                }

                                if (global.systemParameter.AltimetryRetry && rpt < 1)
                                {
                                    rpt++;
                                    msg += "，点击YES复测，点击NO人工取走";
                                    Common.Common.ExceptionShow(msg, 4);
                                    if (global.RightAltimetryRetry)
                                    {
                                        global.RightAltimetryRetry = false;
                                        goto Altimetry;
                                    }
                                }
                                else
                                {
                                    msg += ",请人工取走";
                                    Common.Common.ExceptionShow(msg);
                                }
                                global.palletize.MaterialState = true;
                            }

                            //if (!LaserAltimetry.AltimetryTask(Convert.ToInt32(sType), ref err, ref msg))
                            //{
                            //    global.palletize.MaterialState = true;
                            //    msg = $"右平台:置料异常，请打开安全门取出！错误原因:{Common.Common.GetErrDescription(err)},错误码{err}";
                            //    Common.Common.ExceptionShow(msg);
                            //}
                        }
                    }

                    break;
                case (int)Seprays.Palletize.PalletizeEventType.Palletize_VisionChk:
                    if (global.leftParameter.UserCarrVisionChk)
                    {
                        string[] str = sType.Split(',');
                        int index = int.Parse(str[0]);
                        int patno = int.Parse(str[1]);
                        if (!CarrVisionChk.VisionCheckTask(patno, index, ref err))
                        {
                            Common.Common.ExceptionShow("移栽切割检测失败: " + Common.Common.GetErrDescription(err));
                        }
                        Common.Common.EnvironmentLights(Common.Common.CARR_NAME, false);
                    }

                    break;

                case (int)Seprays.Palletize.PalletizeEventType.Palletize_VisionChkRst:
                    if (!global.systemParameter.TestMode)
                        Common.Common.ExceptionShow(sType, 2);

                    break;
                case (int)Seprays.Palletize.PalletizeEventType.Palletize_NGBoxFull:
                    if (!global.systemParameter.TestMode)
                        Common.Common.ExceptionShow(sType, 3);
                    break;



                case (int)Seprays.Palletize.PalletizeEventType.MATERIALTAKE_PLAT_CHECK:

                    if (sType == global.LPlat.PlatName.ToString())
                    {
                        //Common.Common.WriteMessage(true, ThisFile, "CalResolution", (int)SystemErr.Err_None, System.Windows.Application.Current.Resources["CALCULATE_RESOLUTION_AD"] as string + value);
                    }


                    string msg1 = "";
                    global.palletize.MaterialState = false;
                    if (global.systemParameter.AltimetryCheck && global.systemParameter.LaserLocationMZ)
                    {
                        if (sType == global.LPlat.PlatName.ToString() && global.leftParameter.EnableAltimetry)
                        {
                            if (!LaserAltimetry.AltimetryPlatTask(Convert.ToInt32(sType), ref err, ref msg1))
                            {
                                global.palletize.MaterialState = true;
                                msg1 = $"左平台:置料前检测平台产品有无异常，请打开安全门取出！错误原因:{Common.Common.GetErrDescription(err)},错误码{err}";
                                Common.Common.ExceptionShow(msg1);
                            }
                        }
                        else if (sType == global.RPlat.PlatName.ToString() && global.rightParameter.EnableAltimetry)
                        {
                            if (!LaserAltimetry.AltimetryPlatTask(Convert.ToInt32(sType), ref err, ref msg1))
                            {
                                global.palletize.MaterialState = true;
                                msg1 = $"右平台:置料前检测平台产品有无异常，请打开安全门取出！错误原因:{Common.Common.GetErrDescription(err)},错误码{err}";
                                Common.Common.ExceptionShow(msg1);
                            }
                        }
                    }
                    break;

                case (int)Seprays.Palletize.PalletizeEventType.Palletize_NoMatch:
                    MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("移载出料档案制作有误，出料取料和放料吸嘴编号不匹配，请检查移载档案！"), MessageButton.Yes);
                    Common.Common.WriteMessage(false, ThisFile, "Palletize_NoMatch", (int)SystemErr.Err_None, sType + r.Type.ToString());
                    break;

                case (int)Seprays.Palletize.PalletizeEventType.MATERIALTAKE_CHECK_BY_DETECTOR:
                    uint ioValue1 = 0;
                    uint ioValue2 = 0;

                    global.palletize.MaterialState = false;
                    if (sType == global.LPlat.PlatName.ToString() &&
                        global.systemIO.Input.LeftplatBottomLeftDetector.enable && global.systemIO.Input.LeftplatTopRightDetector.enable)
                    {
                        global.LeftMaterialDetector = true;
                    Detector:
                        string msgErr = "";
                        ret = global.motion.GetInput(global.systemIO.Input.LeftplatBottomLeftDetector.index, ref ioValue1, ref err);
                        if (!ret)
                        {
                            Common.Common.WriteMessage(false, ThisFile, "Palletize_RecvEvent", err, Lang.F("左台板治具平台左下位放平感应器异常{0},请手动拿出产品", Common.Common.GetErrDescription(err)));
                            if (msgErr == "")
                            {
                                msgErr = "左台板:" + "治具平台左下位放平感应器异常" + Common.Common.GetErrDescription(err) + ",请手动拿出产品";
                            }
                            else
                            {
                                msgErr = "左台板:" + msgErr;
                            }
                            Common.Common.ExceptionShow(msgErr);
                            global.palletize.MaterialState = true;
                        }
                        else
                        {
                            ret = global.motion.GetInput(global.systemIO.Input.LeftplatTopRightDetector.index, ref ioValue2, ref err);
                            if (!ret)
                            {
                                Common.Common.WriteMessage(false, ThisFile, "Palletize_RecvEvent", err, Lang.F("左台板治具平台右上位放平感应器异常{0},请手动拿出产品", Common.Common.GetErrDescription(err)));
                                if (msgErr == "")
                                {
                                    msgErr = "左台板:" + "治具平台右上位放平感应器异常" + Common.Common.GetErrDescription(err) + "," + ",请手动拿出产品";
                                }
                                else
                                {
                                    msgErr = "左台板:" + msgErr;
                                }
                                Common.Common.ExceptionShow(msgErr);
                                global.palletize.MaterialState = true;
                            }
                            else
                            {
                                if (ioValue1 == 0 || ioValue2 == 0)
                                {
                                    Common.Common.WriteMessage(false, ThisFile, "Palletize_RecvEvent", err, Lang.F("左台板治具平台感应器检测到治具未放到位{0},请手动拿出产品", Common.Common.GetErrDescription(err)));
                                    if (msgErr == "")
                                    {
                                        msgErr = "左台板:" + "治具平台感应器检测到治具未放到位" + Common.Common.GetErrDescription(err) + ",请手动拿出产品";
                                    }
                                    else
                                    {
                                        msgErr = "左台板:" + msgErr;
                                    }

                                    if (global.LeftMaterialDetector)
                                    {
                                        global.LeftMaterialDetector = false;
                                        msgErr += "，点击YES复测，点击NO人工取走";
                                        Common.Common.ExceptionShow(msgErr, 6);
                                        if (global.LeftMaterialDetector)
                                        {
                                            global.LeftMaterialDetector = false;
                                            goto Detector;
                                        }
                                        else
                                        {
                                            global.palletize.MaterialState = true;
                                        }
                                    }
                                    else
                                    {
                                        msgErr += ",请人工取走";
                                        Common.Common.ExceptionShow(msgErr);
                                        global.palletize.MaterialState = true;
                                    }
                                }
                            }
                        }
                    }
                    else if (sType == global.RPlat.PlatName.ToString() &&
                       global.systemIO.Input.RightplatBottomLeftDetector.enable && global.systemIO.Input.RightplatTopRightDetector.enable)
                    {
                        global.RightMaterialDetector = true;
                    Detector:
                        string msgErr = "";
                        ret = global.motion.GetInput(global.systemIO.Input.RightplatBottomLeftDetector.index, ref ioValue1, ref err);
                        if (!ret)
                        {
                            Common.Common.WriteMessage(false, ThisFile, "Palletize_RecvEvent", err, Lang.F("右台板治具平台左下位放平感应器异常{0},请手动拿出产品", Common.Common.GetErrDescription(err)));
                            if (msgErr == "")
                            {
                                msgErr = "右台板:" + "治具平台左下位放平感应器异常" + Common.Common.GetErrDescription(err) + ",请手动拿出产品";
                            }
                            else
                            {
                                msgErr = "右台板:" + msgErr;
                            }
                            Common.Common.ExceptionShow(msgErr);
                            global.palletize.MaterialState = true;
                        }
                        else
                        {
                            ret = global.motion.GetInput(global.systemIO.Input.RightplatTopRightDetector.index, ref ioValue2, ref err);
                            if (!ret)
                            {
                                Common.Common.WriteMessage(false, ThisFile, "Palletize_RecvEvent", err, Lang.F("右台板治具平台右上位放平感应器异常{0},请手动拿出产品", Common.Common.GetErrDescription(err)));
                                if (msgErr == "")
                                {
                                    msgErr = "右台板:" + "治具平台右上位放平感应器异常" + Common.Common.GetErrDescription(err) + ",请手动拿出产品";
                                }
                                else
                                {
                                    msgErr = "右台板:" + msgErr;
                                }
                                Common.Common.ExceptionShow(msgErr);
                                global.palletize.MaterialState = true;
                            }
                            else
                            {
                                if (ioValue1 == 0 || ioValue2 == 0)
                                {
                                    Common.Common.WriteMessage(false, ThisFile, "Palletize_RecvEvent", err, Lang.F("右台板治具平台感应器检测到治具未放到位{0},请手动拿出产品", Common.Common.GetErrDescription(err)));
                                    if (msgErr == "")
                                    {
                                        msgErr = "右台板:" + "治具平台感应器检测到治具未放到位" + Common.Common.GetErrDescription(err) + ",请手动拿出产品";
                                    }
                                    else
                                    {
                                        msgErr = "右台板:" + msgErr;
                                    }

                                    if (global.RightMaterialDetector)
                                    {
                                        global.RightMaterialDetector = false;
                                        msgErr += "，点击YES复测，点击NO人工取走";
                                        Common.Common.ExceptionShow(msgErr, 6);
                                        if (global.RightMaterialDetector)
                                        {
                                            global.RightMaterialDetector = false;
                                            goto Detector;
                                        }
                                        else
                                        {
                                            global.palletize.MaterialState = true;
                                        }
                                    }
                                    else
                                    {
                                        msgErr += ",请人工取走";
                                        Common.Common.ExceptionShow(msgErr);
                                        global.palletize.MaterialState = true;
                                    }

                                }
                            }
                        }
                    }

                    break;
            }
        }

        /// <summary>
        /// 右切割任务
        /// </summary>
        /// <param name="sType"></param>
        /// <param name="flag"></param>
        public void RCut_RecvEvent(string sType, int flag)
        {
            int err = 0;
            if (sType == "FindMark")
            {
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    global.cameraTwo.ExposureTime = global.rightParameter.LightTargetSet;
                    MainWindow.cameraPage.CameraChange(2);
                }
                else
                {
                    global.cameraOne.ExposureTime = global.rightParameter.LightTargetSet;
                }
                //切换到2号相机 

                global.RCut.EventReturnFlag = Mark.MarkTool.FindCutterMark(2, ref err);
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    global.cameraTwo.ExposureTime = global.rightParameter.LightFunction4;
                }
                else
                {
                    global.cameraOne.ExposureTime = global.rightParameter.LightFunction4;
                }
                //Common.Common.SaveSystemData();
            }
            else if (sType == "Err")
            {
                Common.Common.WriteMessage(false, ThisFile, "RCut_RecvEvent", (int)SystemErr.Err_CutTask_FAIL, run2 + Common.Common.GetErrDescription(flag));
            }
            switch (flag)
            {
                case (int)EventType.INFO_LOG:
                    Common.Common.WriteMessage(true, ThisFile, "INFO_LOG", (int)SystemErr.Err_None, sType);
                    break;
                case (int)EventType.CHECK_CUT:
                    Common.Common.WriteMessage(true, ThisFile, "CHECK_CUT", (int)SystemErr.Err_None, sType);
                    break;
                case (int)EventType.REFRESH_POS:
                    string[] arr = sType.Split(',');
                    if (arr.Length != 3)
                    {
                        return;
                    }
                    MainWindow.mainWindow.UpdateProductionData();
                    MainWindow.mainWindow.RefreshDataGridPos(Convert.ToInt32(arr[0]), Convert.ToInt32(arr[1]), Convert.ToInt32(arr[2]));
                    break;
                case (int)EventType.PATHVIEW:
                    if (MainWindow.pathViewWindow != null && global.PlatformIndexP == 2)//&& PlatformIndexM == PlatformIndexP)
                    {
                        string[] array = sType.Split(',');
                        if (array.Length != 2)
                        {
                            return;
                        }
                        App.Current.Dispatcher.Invoke(new Action(() =>
                        {
                            MainWindow.pathViewWindow.CurPath(Convert.ToInt32(array[0]), Convert.ToInt32(array[1]));
                        }));
                    }
                    break;
                case (int)EventType.PATHVIEW_MARK:
                    if (MainWindow.pathViewWindow != null && global.PlatformIndexP == 2)
                    {
                        string[] array1 = sType.Split(',');
                        if (array1.Length != 2)
                        {
                            return;
                        }
                        App.Current.Dispatcher.Invoke(new Action(() =>
                        {
                            MainWindow.pathViewWindow.CurPath(Convert.ToInt32(array1[0]), Convert.ToInt32(array1[1]));
                        }));

                    }
                    break;
                case (int)EventType.VERIFYMARK_START:
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        //20260629
                        MainWindow.cameraPage.CameraChange(2);
                        for (; ; )
                        {
                            if (!global.LeftFindMark)
                            {
                                break;
                            }
                            Thread.Sleep(500);
                        }
                    }
                    global.RightFindMark = true;
                    break;
                case (int)EventType.VisionCut:
                    try
                    {
                        if (global.IsDoubleSpindles)
                        {
                            global.cameraTwo.ExposureTime = global.rightParameter.LightFunction4;
                        }
                        else
                        {
                            global.cameraOne.ExposureTime = global.rightParameter.LightFunction4;
                        }
                        Thread.Sleep(global.systemParameter.MarkDelay);
                        string[] arr1 = sType.Split(',');
                        int repet = 0;
                        EdgeInspectJob job = new EdgeInspectJob();
                        global.rightParameter.NewVisionCut.TryGetValue(arr1[2], out job);
                        EdgeInspectionToleranceOptions options = new EdgeInspectionToleranceOptions();
                        if (global.IsDoubleSpindles)
                        {
                            options.PixelResolutionX = global.systemParameter.ResolutionX2;
                            options.PixelResolutionY = global.systemParameter.ResolutionY2;
                        }
                        else
                        {
                            options.PixelResolutionX = global.systemParameter.ResolutionX;
                            options.PixelResolutionY = global.systemParameter.ResolutionY;
                        }
                        options.BurrToleranceMm = global.systemParameter.CutUpperLimit;
                        options.DentToleranceMm = global.systemParameter.CutLowerLimit;
                        options.OverEdgeToleranceMm = global.systemParameter.CutUpperLimit;
                        options.CopperLeakToleranceMm = global.systemParameter.CutLowerLimit;
                    START:
                        Bitmap bitmap = null;
                        MainWindow.cameraPage.GetHobjectImage(global.RPlat.PlatName, ref bitmap);
                        if (bitmap == null)
                        {
                            Thread.Sleep(10);
                            if (repet < 5)
                            {
                                repet++;
                                goto START;
                            }
                        }
                        //EdgeInspectResult result = global.VisionCut.RunInspection((Bitmap)bitmap.Clone(), job, options,true);
                        //string msg = Common.Common.BuildInspectDebugMessage(result);
                        //if (!result.Success)
                        //{
                        //    global.RightCutFail = true;
                        //    rightFailMsg = mes56;
                        //}
                        //Common.Common.WriteMessage(result.Success, ThisFile, "VisionCutCheck", (int)SystemErr.Err_None, msg);

                        //bitmap.Dispose();
                        //job = null;
                        //options = null;

                        EdgeInspectResult result = null;
                        try
                        {
                            global.RightCutFail = true;
                            rightFailMsg = mes56;
                            using (Bitmap inspectBmp = (Bitmap)bitmap.Clone())
                            {

                                result = global.VisionCut.RunInspection(inspectBmp, job, options, true);
                            }
                            string msg = Common.Common.BuildInspectDebugMessage(result);
                            if (!result.Success)
                            {
                                global.RightCutFail = true;
                                rightFailMsg = mes56;
                            }
                            Common.Common.WriteMessage(result.Success, ThisFile, "VisionCutCheck", (int)SystemErr.Err_None, msg);
                        }
                        finally
                        {
                            result?.ResultImage?.Dispose();
                            bitmap?.Dispose();
                        }


                    }
                    catch (Exception ex)
                    {
                        global.RightCutFail = true;
                        rightFailMsg = mes56;
                        Common.Common.WriteMessage(false, ThisFile, "VisionCutCheck", (int)SystemErr.Err_None, ex.ToString());
                    }
                    break;

                //20260525
                case (int)EventType.EdgeOffset:
                    try
                    {
                        // global.cameraOne.ExposureTime = global.leftParameter.LightFunction8; //后续可能需要改变亮度
                        string[] arr1 = sType.Split(',');

                        // EdgeSearchPar par = new EdgeSearchPar();
                        int ID = 1;
                        int pathNo = 0;
                        pathNo = int.Parse(arr1[1]);
                        int.TryParse(global.rightParameter.dt.Rows[pathNo][0].ToString(), out ID);
                        //if (global.rightParameter.SearchForOffsetStart.ContainsKey(ID.ToString())) par = global.rightParameter.SearchForOffsetStart[ID.ToString()];
                        //           global.rightParameter.SearchForOffsetStart.TryGetValue(arr1[1], out par);
                        EdgeOffsetProcess(2, ID, ref err);


                    }
                    catch (Exception ex)
                    {
                        leftFailMsg = mes60;
                        global.LeftCutFail = true;
                        Common.Common.WriteMessage(false, ThisFile, "EdgeOffset", (int)SystemErr.Err_None, ex.ToString());
                    }
                    break;
                case (int)EventType.VERIFYMARK_End:
                    //Common.Common.SwitchExtramanAlarm(true,ref err);
                    global.RightFindMark = false;
                    break;
                case (int)EventType.VERIFYMARK_FAIL:
                    Common.Common.SwitchExtramanAlarm(true, ref err);
                    global.RightFindMark = false;
                    global.RightCutFail = true;
                    rightFailMsg = leftFailMsg = mes54; ;
                    Common.Common.WriteMessage(false, ThisFile, "VERIFYMARK_FAIL", (int)SystemErr.Err_None, rightFailMsg);
                    break;
                case (int)EventType.CUTLENGTH_FAIL:
                    global.currentSeparatorMesData.CutLengthCheck_Current = false;
                    if (sType == "2")
                    {
                        Common.Common.SwitchExtramanAlarm(true, ref err);
                    }
                    else
                    {
                        Common.Common.WriteMessage(false, ThisFile, "CUTLENGTH_FAIL", (int)SystemErr.Err_None, rightPallet + sType);
                        Seprays.Core.Control.MessageWindow.ShowDialog(rightPallet + sType, MessageButton.Yes, MessageLevel.Error);
                    }
                    break;
                case (int)EventType.Cutter_CutterDiscard_Failed:
                    Common.Common.WriteMessage(false, ThisFile, "Cutter_CutterDiscard_Failed", (int)SystemErr.Err_None, sType);
                    break;
                case (int)EventType.VERIFYMARK:
                    string[] array2 = sType.Split(',');
                    if (array2.Length != 3)
                    {
                        global.RCut.MarkSearch = false;
                        return;
                    }
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        global.cameraTwo.ExposureTime = global.rightParameter.LightFunction3;
                    }
                    else
                    {
                        global.cameraOne.ExposureTime = global.rightParameter.LightFunction3;
                    }
                    string PlatMsg = null;
                    global.RCut.MarkSearch = Mark.MarkTool.MarkPointSearch(Convert.ToInt32(array2[0]), Convert.ToInt32(array2[1]), Convert.ToInt32(array2[2]), ref PlatMsg);
                    if (!global.RCut.MarkSearch)
                    {
                        if (global.systemParameter.ManualCalMark)
                        {
                            System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.cameraPage.canvas.IsEnabled = true;
                                MainWindow.mainWindow.ManualCalMarkPopup.VerticalOffset = 360;
                                MainWindow.mainWindow.ManualCalMarkPopup.HorizontalOffset = MainWindow.cameraPage.canvas.Width + 50;
                                MainWindow.mainWindow.ManualCalMarkPopup.IsOpen = true;
                            }));
                            //Thread.Sleep(50);
                            global.ManualCalMarkEvent.WaitOne();
                            if (global.ManualOK)
                            {
                                float curposX = 0, curposY = 0;
                                global.motion.GetPosition(global.RCut.AxisX, ref curposX, ref err);
                                global.motion.GetPosition(global.RCut.AxisY, ref curposY, ref err);
                                switch (Convert.ToInt32(array2[1]))
                                {
                                    case 1:
                                        global.rightParameter.CurMarkPoint1.X = curposX;
                                        global.rightParameter.CurMarkPoint1.Y = curposY;
                                        global.RCut.MarkSearch = true;
                                        break;
                                    case 2:
                                        global.rightParameter.CurMarkPoint2.X = curposX;
                                        global.rightParameter.CurMarkPoint2.Y = curposY;
                                        global.RCut.MarkSearch = true;
                                        if (!global.rightParameter.FoolProofParaPosition)
                                        {
                                            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                            {
                                                global.cameraTwo.ExposureTime = global.rightParameter.LightFunction4;
                                            }
                                            else
                                            {
                                                global.cameraOne.ExposureTime = global.rightParameter.LightFunction4;
                                            }
                                        }
                                        break;
                                    case 3:
                                        global.RCut.MarkSearch = true;
                                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                        {
                                            global.cameraTwo.ExposureTime = global.rightParameter.LightFunction4;
                                        }
                                        else
                                        {
                                            global.cameraOne.ExposureTime = global.rightParameter.LightFunction4;
                                        }
                                        break;
                                }
                            }
                            System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.cameraPage.canvas.IsEnabled = false;
                            }));
                            Common.Common.WriteMessage(false, ThisFile, "RCut_RecvEvent", (int)SystemErr.Err_CutTask_FIND_MARK_FAIL, runMarkSearchFail);

                        }
                        else
                        {
                            Common.Common.WriteMessage(false, ThisFile, "RCut_RecvEvent", (int)SystemErr.Err_CutTask_FIND_MARK_FAIL, runMarkSearchFail2);
                        }
                    }
                    else
                    {
                        global.RCut.SysLRParam.CurMarkPoint1.X = global.rightParameter.CurMarkPoint1.X;
                        global.RCut.SysLRParam.CurMarkPoint1.Y = global.rightParameter.CurMarkPoint1.Y;
                        global.RCut.SysLRParam.CurMarkPoint2.X = global.rightParameter.CurMarkPoint2.X;
                        global.RCut.SysLRParam.CurMarkPoint2.Y = global.rightParameter.CurMarkPoint2.Y;
                    }
                    break;
                case (int)EventType.OPEN_BUZZER:
                    Common.Common.LightingControlAndBuzzer(false, false, true, 2, ref err);
                    break;
                case (int)EventType.CLOSE_BUZZER:
                    App.Current.Dispatcher.Invoke(new Action(() =>
                    {
                        if (!global.Machine.WindowAlive() && !MainWindow.mainWindow.ManualCalMarkPopup.IsOpen)
                        {
                            Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                        }
                    }));
                    break;
                case (int)EventType.R_DIAMETER_FAIL:
                    Common.Common.WriteMessage(false, ThisFile, "RCut_RecvEvent", (int)SystemErr.R_Err_Cutte_Failed, rErrCutteFailed);
                    Common.Common.WriteMessage(false, ThisFile, "RCut_RecvEvent", (int)SystemErr.L_Err_Cutte_Failed, sType);
                    break;
                case (int)EventType.R_AVOIDANCE_TRUE:
                    if (!global.RCut.AvoidanceWait)
                        global.LCut.AvoidanceWait = true;
                    break;
                case (int)EventType.R_AVOIDANCE_FALSE:
                    global.LCut.AvoidanceWait = false;
                    break;
                case (int)EventType.BarCode_UpType:
                    if (global.rightParameter.barCodeUp == BarCodeUpType.Itemized)
                    {
                        string[] array4 = sType.Split(',');// array4[1] 当前条码组数 从 1 开始 
                        Console.WriteLine($"sType={sType}，长度={array4.Length}");
                        //mes 上传
                        if (array4.Length < 2)
                        {
                            break;
                        }

                        int index = Convert.ToInt32((array4[1])) - 1;
                        if (index >= 0 && index < global.RightBarcode.Count)
                        {
                            //取数组条码上传
                            bool ret = false;
                            string barcode = global.RightBarcode[index];
                            ret = MesHelper.CutEndCheck(2, barcode, global.RightCutTime);//时间待确认

                            if (!ret)
                            {
                                err = (int)SystemErr.Err_MES_CutEndCheck_Failed;
                                break;
                            }
                            global.RightCutTime = DateTime.Now;
                        }
                    }
                    break;
                case (int)EventType.AUTO:
                    Common.Common.WriteMessage(false, ThisFile, "RCut_AutoChange", 0, sType);
                    MainWindow.mainWindow.UpdateProductionData();
                    //如果是双主轴 添加避让等待
                    if (global.IsDoubleSpindles)
                    {
                        while (global.RunFlag)
                        {
                            if (!global.IsChangeing) break;
                            //if (global.IsChangeing || global.LCut.CutState == CutTaskState.CHANGING ||
                            //    global.LCut.CutState == CutTaskState.CHANGSTART)
                            //{
                            //    Thread.Sleep(100);
                            //}
                            Thread.Sleep(100);
                        }
                    }
                    break;

            }

        }

        /// <summary>
        /// 左切割事件处理
        /// </summary>
        /// <param name="sType"></param>
        /// <param name="flag"></param>
        public void LCut_RecvEvent(string sType, int flag)
        {
            int err = 0;
            if (sType == "FindMark")
            {
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    MainWindow.cameraPage.CameraChange(1);
                }
                global.cameraOne.ExposureTime = global.leftParameter.LightTargetSet;
                global.LCut.EventReturnFlag = Mark.MarkTool.FindCutterMark(1, ref err);
                global.cameraOne.ExposureTime = global.leftParameter.LightFunction4;
                //Common.Common.SaveSystemData();
            }
            else if (sType == "Err")
            {
                Common.Common.WriteMessage(false, ThisFile, "LCut_RecvEvent", (int)SystemErr.Err_CutTask_FAIL, run2 + Common.Common.GetErrDescription(flag));
            }
            switch (flag)
            {
                case (int)EventType.INFO_LOG:
                    Common.Common.WriteMessage(true, ThisFile, "INFO_LOG", (int)SystemErr.Err_None, sType);
                    break;
                case (int)EventType.CHECK_CUT:
                    Common.Common.WriteMessage(true, ThisFile, "CHECK_CUT", (int)SystemErr.Err_None, sType);
                    break;
                case (int)EventType.REFRESH_POS:
                    string[] arr = sType.Split(',');
                    if (arr.Length != 3)
                    {
                        return;
                    }
                    MainWindow.mainWindow.UpdateProductionData();
                    MainWindow.mainWindow.RefreshDataGridPos(Convert.ToInt32(arr[0]), Convert.ToInt32(arr[1]), Convert.ToInt32(arr[2]));
                    break;
                case (int)EventType.PATHVIEW:
                    if (MainWindow.pathViewWindow != null && global.PlatformIndexP == 1)//&& PlatformIndexM == PlatformIndexP)
                    {
                        string[] array = sType.Split(',');
                        if (array.Length != 2)
                        {
                            return;
                        }
                        App.Current.Dispatcher.Invoke(new Action(() =>
                        {
                            MainWindow.pathViewWindow.CurPath(Convert.ToInt32(array[0]), Convert.ToInt32(array[1]));
                        }));
                    }
                    break;
                case (int)EventType.PATHVIEW_MARK:
                    if (MainWindow.pathViewWindow != null && global.PlatformIndexP == 1)
                    {
                        string[] array1 = sType.Split(',');
                        if (array1.Length != 2)
                        {
                            return;
                        }
                        App.Current.Dispatcher.Invoke(new Action(() =>
                        {
                            MainWindow.pathViewWindow.CurPath(Convert.ToInt32(array1[0]), Convert.ToInt32(array1[1]));
                        }));

                    }
                    break;
                case (int)EventType.VERIFYMARK_START:
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        MainWindow.cameraPage.CameraChange(1);
                        for (; ; )
                        {
                            if (!global.RightFindMark)
                            {
                                break;
                            }
                            Thread.Sleep(500);
                        }
                    }
                    global.LeftFindMark = true;
                    break;
                case (int)EventType.VisionCut:
                    try
                    {
                        global.cameraOne.ExposureTime = global.leftParameter.LightFunction4;
                        Thread.Sleep(global.systemParameter.MarkDelay);
                        string[] arr1 = sType.Split(',');
                        int repet = 0;
                        EdgeInspectJob job = new EdgeInspectJob();
                        global.leftParameter.NewVisionCut.TryGetValue(arr1[2], out job);
                        EdgeInspectionToleranceOptions options = new EdgeInspectionToleranceOptions();
                        options.PixelResolutionX = global.systemParameter.ResolutionX;
                        options.PixelResolutionY = global.systemParameter.ResolutionY;
                        options.BurrToleranceMm = global.systemParameter.CutUpperLimit;
                        options.DentToleranceMm = global.systemParameter.CutLowerLimit;
                        options.OverEdgeToleranceMm = global.systemParameter.CutUpperLimit;
                        options.CopperLeakToleranceMm = global.systemParameter.CutLowerLimit;
                    START:

                        Bitmap bitmap = null;
                        MainWindow.cameraPage.GetHobjectImage(global.LPlat.PlatName, ref bitmap);
                        if (bitmap == null)
                        {
                            Thread.Sleep(10);
                            if (repet < 5)
                            {
                                repet++;
                                goto START;
                            }
                        }
                        //EdgeInspectResult result = global.VisionCut.RunInspection(new Bitmap(bitmap), job, options, true);
                        //string msg = Common.Common.BuildInspectDebugMessage(result);
                        //if (!result.Success)
                        //{
                        //    global.LeftCutFail = true;
                        //    leftFailMsg = mes55;
                        //}
                        //Common.Common.WriteMessage(result.Success, ThisFile, "VisionCutCheck", (int)SystemErr.Err_None, msg);
                        //bitmap.Dispose();
                        //job = null;
                        //options = null;
                        EdgeInspectResult result = null;
                        try
                        {
                            global.RightCutFail = true;
                            rightFailMsg = mes56;
                            using (Bitmap inspectBmp = (Bitmap)bitmap.Clone())
                            {

                                result = global.VisionCut.RunInspection(inspectBmp, job, options, true);
                            }
                            string msg = Common.Common.BuildInspectDebugMessage(result);
                            if (!result.Success)
                            {
                                global.LeftCutFail = true;
                                leftFailMsg = mes56;
                            }
                            Common.Common.WriteMessage(result.Success, ThisFile, "VisionCutCheck", (int)SystemErr.Err_None, msg);
                        }
                        finally
                        {
                            result?.ResultImage?.Dispose();
                            bitmap?.Dispose();
                        }



                    }
                    catch (Exception ex)
                    {
                        leftFailMsg = mes55;
                        global.LeftCutFail = true;
                        Common.Common.WriteMessage(false, ThisFile, "VisionCutCheck", (int)SystemErr.Err_None, ex.ToString());
                    }

                    break;

                //20260525
                case (int)EventType.EdgeOffset:
                    try
                    {
                        // global.cameraOne.ExposureTime = global.leftParameter.LightFunction8; //后续可能需要改变亮度
                        string[] arr1 = sType.Split(',');

                        EdgeSearchPar par = new EdgeSearchPar();

                        global.leftParameter.SearchForOffsetStart.TryGetValue(arr1[2], out par);
                        EdgeOffsetProcess(1, int.Parse(par.PosId), ref err);
                    }
                    catch (Exception ex)
                    {
                        leftFailMsg = mes59;
                        global.LeftCutFail = true;
                        Common.Common.WriteMessage(false, ThisFile, "EdgeOffset", (int)SystemErr.Err_None, ex.ToString());
                    }
                    break;

                case (int)EventType.VERIFYMARK_End:
                    //Common.Common.SwitchExtramanAlarm(true, ref err);
                    global.LeftFindMark = false;
                    break;
                case (int)EventType.VERIFYMARK_FAIL:
                    Common.Common.SwitchExtramanAlarm(true, ref err);
                    global.LeftFindMark = false;
                    global.LeftCutFail = true;
                    leftFailMsg = mes53;
                    Common.Common.WriteMessage(false, ThisFile, "VERIFYMARK_FAIL", (int)SystemErr.Err_None, leftFailMsg);
                    break;
                case (int)EventType.CUTLENGTH_FAIL:
                    global.currentSeparatorMesData.CutLengthCheck_Current = false;
                    if (sType == "1")
                    {
                        Common.Common.SwitchExtramanAlarm(true, ref err);
                    }
                    else
                    {
                        Common.Common.WriteMessage(false, ThisFile, "CUTLENGTH_FAIL", (int)SystemErr.Err_None, leftPallet + sType);
                        Seprays.Core.Control.MessageWindow.ShowDialog(leftPallet + sType, MessageButton.Yes, MessageLevel.Error);
                    }

                    break;
                case (int)EventType.Cutter_CutterDiscard_Failed:
                    Common.Common.WriteMessage(false, ThisFile, "Cutter_CutterDiscard_Failed", (int)SystemErr.Err_None, sType);
                    break;
                case (int)EventType.VERIFYMARK:
                    string[] array2 = sType.Split(',');
                    if (array2.Length != 3)
                    {
                        global.LCut.MarkSearch = false;
                        return;
                    }
                    global.cameraOne.ExposureTime = global.leftParameter.LightFunction3;
                    string PlatMsg = null;
                    global.LCut.MarkSearch = Mark.MarkTool.MarkPointSearch(Convert.ToInt32(array2[0]), Convert.ToInt32(array2[1]), Convert.ToInt32(array2[2]), ref PlatMsg);
                    //global.cameraOne.ExposureTime = global.leftParameter.LightFunction4;

                    if (!global.LCut.MarkSearch)
                    {
                        if (global.systemParameter.ManualCalMark)
                        {
                            System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.cameraPage.canvas.IsEnabled = true;
                                MainWindow.mainWindow.ManualCalMarkPopup.VerticalOffset = 360;
                                MainWindow.mainWindow.ManualCalMarkPopup.HorizontalOffset = MainWindow.cameraPage.canvas.Width + 50;
                                MainWindow.mainWindow.ManualCalMarkPopup.IsOpen = true;
                            }));
                            //Thread.Sleep(50);
                            global.ManualCalMarkEvent.WaitOne();
                            if (global.ManualOK)
                            {
                                float curposX = 0, curposY = 0;
                                global.motion.GetPosition(global.LCut.AxisX, ref curposX, ref err);
                                global.motion.GetPosition(global.LCut.AxisY, ref curposY, ref err);
                                switch (Convert.ToInt32(array2[1]))
                                {
                                    case 1:
                                        global.leftParameter.CurMarkPoint1.X = curposX;
                                        global.leftParameter.CurMarkPoint1.Y = curposY;
                                        global.LCut.MarkSearch = true;
                                        break;
                                    case 2:
                                        global.leftParameter.CurMarkPoint2.X = curposX;
                                        global.leftParameter.CurMarkPoint2.Y = curposY;
                                        global.LCut.MarkSearch = true;
                                        if (!global.leftParameter.FoolProofParaPosition)
                                        {
                                            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                            {
                                                global.cameraTwo.ExposureTime = global.leftParameter.LightFunction4;
                                            }
                                            else
                                            {
                                                global.cameraOne.ExposureTime = global.leftParameter.LightFunction4;
                                            }
                                        }
                                        break;
                                    case 3:
                                        global.LCut.MarkSearch = true;
                                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                        {
                                            global.cameraTwo.ExposureTime = global.leftParameter.LightFunction4;
                                        }
                                        else
                                        {
                                            global.cameraOne.ExposureTime = global.leftParameter.LightFunction4;
                                        }
                                        break;
                                }
                            }
                            System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.cameraPage.canvas.IsEnabled = false;
                            }));
                            Common.Common.WriteMessage(false, ThisFile, "LCut_RecvEvent", (int)SystemErr.Err_CutTask_FIND_MARK_FAIL, runMarkSearchFail);

                        }
                        else
                        {
                            Common.Common.WriteMessage(false, ThisFile, "LCut_RecvEvent", (int)SystemErr.Err_CutTask_FIND_MARK_FAIL, runMarkSearchFail2);
                        }
                    }
                    else
                    {
                        global.LCut.SysLRParam.CurMarkPoint1.X = global.leftParameter.CurMarkPoint1.X;
                        global.LCut.SysLRParam.CurMarkPoint1.Y = global.leftParameter.CurMarkPoint1.Y;
                        global.LCut.SysLRParam.CurMarkPoint2.X = global.leftParameter.CurMarkPoint2.X;
                        global.LCut.SysLRParam.CurMarkPoint2.Y = global.leftParameter.CurMarkPoint2.Y;
                    }
                    break;
                case (int)EventType.OPEN_BUZZER:
                    Common.Common.LightingControlAndBuzzer(false, false, true, 2, ref err);
                    break;
                case (int)EventType.CLOSE_BUZZER:
                    App.Current.Dispatcher.Invoke(new Action(() =>
                    {
                        if (!global.Machine.WindowAlive() && !MainWindow.mainWindow.ManualCalMarkPopup.IsOpen)
                        {
                            Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                        }
                    }));
                    break;
                case (int)EventType.L_DIAMETER_FAIL:
                    Common.Common.WriteMessage(false, ThisFile, "LCut_RecvEvent", (int)SystemErr.L_Err_Cutte_Failed, lErrCutteFailed);
                    Common.Common.WriteMessage(false, ThisFile, "LCut_RecvEvent", (int)SystemErr.L_Err_Cutte_Failed, sType);
                    break;

                case (int)EventType.L_AVOIDANCE_TRUE:
                    if (!global.LCut.AvoidanceWait)
                        global.RCut.AvoidanceWait = true;
                    break;
                case (int)EventType.L_AVOIDANCE_FALSE:
                    global.RCut.AvoidanceWait = false;
                    break;

                case (int)EventType.BarCode_UpType:
                    if (global.leftParameter.barCodeUp == BarCodeUpType.Itemized)
                    {
                        string[] array4 = sType.Split(',');// array4[1] 当前条码组数 从 1 开始 
                        Console.WriteLine($"sType={sType}，长度={array4.Length}");
                        //mes 上传
                        //判断数组
                        if (array4.Length < 2)
                        {
                            break;
                        }
                        int index = Convert.ToInt32((array4[1])) - 1;
                        if (index >= 0 && index < global.LeftBarcode.Count)
                        {
                            //取数组条码上传
                            bool ret = false;
                            string barcode = global.LeftBarcode[index];
                            ret = MesHelper.CutEndCheck(1, barcode, global.LeftCutTime);

                            if (!ret)
                            {
                                err = (int)SystemErr.Err_MES_CutEndCheck_Failed;
                                break;
                            }
                            global.LeftCutTime = DateTime.Now;
                        }

                    }
                    break;
                case (int)EventType.AUTO:
                    Common.Common.WriteMessage(false, ThisFile, "LCut_AutoChange", 0, sType);
                    MainWindow.mainWindow.UpdateProductionData();
                    //如果是双主轴 添加避让等待
                    if (global.IsDoubleSpindles)
                    {
                        while (global.RunFlag)
                        {
                            if (!global.IsChangeing) break;
                            //if (global.IsChangeing || global.LCut.CutState == CutTaskState.CHANGING ||
                            //    global.LCut.CutState == CutTaskState.CHANGSTART)
                            //{
                            //    Thread.Sleep(100);
                            //}
                            Thread.Sleep(100);
                        }
                    }
                    break;
            }
        }

        /// <summary>
        /// 左切割任务
        /// </summary>
        public void LeftRunThread()
        {
            Common.Common.WriteMessage(true, ThisFile, "LeftRunThread", (int)SystemErr.Err_None, boardSeparationStart);
            bool ret = true;
            int err = 0;
            global.RunFlag = true;
            LBtnClick = false;
            RBtnClick = false;
            StartBtn = false;
            StopBtn = false;
            global.LeftCutInit = false;
            try
            {
                global.leftCroptask.TokenSource.Token.Register(Thread.CurrentThread.Interrupt);
                global.Machine.SetMachineState(MachineState.RUN);
                global.LPlat.CurrPlatSatus = PlatState.Idel;
                global.LCut.CutState = CutTaskState.IDEL;
                if (!Common.Common.CheckPathDataOnlyPrompt(global.LPlat.PlatName))
                {
                    Common.Common.WriteMessage(false, ThisFile, "LeftRunThread", (int)SystemErr.Err_LEFT_PATH_FAIL, cuttingTaskAbort);
                    err = (int)SystemErr.Err_LEFT_PATH_FAIL;
                    MyLog.ErrLog(" ERR:" + err);
                    goto ERR;
                }
                //检查工作高度

                if (!Common.Common.CheckWorkHeight(global.LPlat.PlatName))
                {
                    Common.Common.WriteMessage(false, ThisFile, "LeftRunThread", (int)SystemErr.Err_LEFT_WORKHEIGHT_FAIL, heightNotSet);
                    err = (int)SystemErr.Err_LEFT_WORKHEIGHT_FAIL;
                    MyLog.ErrLog(" ERR:" + err);
                    goto ERR;
                }

                //初始化Z轴扫码
                //if (global.systemParameter.SubstrateScan && global.leftParameter.EnableScan)
                //{
                //    if (global.systemParameter.KeyenceScan)
                //    {
                //        ret = ScanBorder.InitScan(global.LPlat.PlatName, ref err);
                //        if (!ret)
                //        {
                //            Common.Common.WriteMessage(false, ThisFile, "LeftRunThread", (int)SystemErr.ERR_Scan_Init_FAIL, System.Windows.Application.Current.Resources["SCAN_MODULE_INIT_FAIL"] as string);
                //            goto ERR;
                //        }
                //    }
                //}

                ret = global.LCut.Start(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (global.systemParameter.BrokenCheck)
                {
                    //开始断刀检测
                    ret = global.LCut.CheckCutterLength(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                if (global.LeftDiaMeasure)
                {
                    ret = global.LCut.DiaMeasure(true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    global.LeftDiaMeasure = false;
                }

                ret = global.LCut.MoveToCameraFocalDistance(false, false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (global.systemParameter.AutoPrecipitron)
                {
                    Common.Common.DustCollector(true, true, true);
                    //if (global.systemParameter.ExtramanpModel)
                    //{
                    ret = global.LPlat.DustCollectBogieSwitch(false, ref err);
                    if (!ret)
                    {
                        goto ERR;
                    }
                }

                ret = global.LCut.ChiefAxisStart(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                Common.Common.ExtramanMaterial(1, true, ref err);
                global.LeftCutInit = true;
                if (global.RPlat == null || global.systemParameter.EnableRightPlatform || global.systemParameter.SinglePlatMode)
                {
                    global.RightCutInit = true;
                }
                while (global.RunFlag)
                {

                    if (LBtnClick) //左平台按钮按下
                    {
                        //开始切割条件 平台在工作位且平台处于空闲状态，且切割任务处于待命中
                        if (global.LPlat != null &&
                           (global.LPlat.CurrPlatSatus == PlatState.Idel || global.LPlat.CurrPlatSatus == PlatState.Material)
                            && global.LPlat.CurrPlatPos == PlatPos.Workpos &&
                            global.LCut.CutState == CutTaskState.IDEL && !global.IsChangeing)
                        {
                            //判断是不是双平台
                            if (global.RPlat != null)
                            {
                                //判断是否是双主轴
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    LBtnClick = false;
                                    goto START;
                                }

                                if (global.systemParameter.spindlesType != SpindlesType.DoubleCutter &&
                                   (global.RCut.CutState == CutTaskState.IDEL || global.RCut.CutState == CutTaskState.COMPLETED))
                                {
                                    LBtnClick = false;
                                    goto START;
                                }
                                else
                                {
                                    Thread.Sleep(20);
                                    continue;
                                }
                            }

                            // 330 结构避让
                            if (global.systemParameter.PlatAvoid && !global.systemParameter.ManualMode)
                            {
                                if (global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.PCB_TASK_IN)
                                {
                                    for (; ; )
                                    {
                                        if (global.palletize.FeedTaskState != Seprays.Palletize.PalletizeFeedState.PCB_TASK_IN)
                                            break;
                                        if (global.IsEmerg)
                                            return;
                                        Thread.Sleep(100);
                                    }
                                }

                            }

                        START:
                            global.LCut.CutState = CutTaskState.BEFORERUN;
                            float pos = -1;
                            global.motion.GetPosition(global.LCut.AxisZ, ref pos, ref err);
                            Common.Common.WriteMessage(true, ThisFile, "RightRunThread", err, Lang.F("左平台启动切割时Z轴的坐标:{0}", pos.ToString()));
                            if (global.systemParameter.AutoPrecipitron && global.dustStandby)
                            {
                                global.dustStandby = false;
                                Common.Common.DustCollector(true, true, false);
                            }
                            SpindleService.InitState();
                            global.LeftCutFail = false;
                            leftFailMsg = string.Empty;
                            global.LeftCutTime = DateTime.Now;
                            Console.WriteLine("left start 1  " + DateTime.Now.ToString("o"));
                            //改变状态
                            LBtnClick = false;
                            global.PlatformIndexP = 1;
                            global.CurrCut = global.LCut;
                            global.CurrPlat = global.LPlat;
                            //下放档案
                            global.LCut.SysLRParam = global.leftParameter;
                            global.LCut.SysParam = global.systemParameter;
                            if (MainWindow.pathViewWindow != null && global.PlatformIndexP == 1)
                            {
                                App.Current.Dispatcher.Invoke(new Action(() =>
                                {
                                    MainWindow.pathViewWindow.AllPath();
                                }));

                            }
                            //测高验证
                            if (global.systemParameter.AltimetryCheck && global.leftParameter.EnableAltimetry && global.systemParameter.LaserLocationZ)
                            {
                                string msg = "";
                                global.LeftAltimetryRetry = false;
                                int rpt = 0;
                            Altimetry:
                                ret = LaserAltimetry.AltimetryTask(global.LPlat.PlatName, ref err, ref msg);
                                if (!ret)
                                {
                                    Common.Common.WriteMessage(false, ThisFile, "LeftRunThread", err, leftPallet + runHeightMeasureFail + Common.Common.GetErrDescription(err) + "," + pleaseManuallyRemoveTheProduct);
                                    if (msg == "")
                                    {
                                        msg = leftPallet + ":" + runHeightMeasureFail + Common.Common.GetErrDescription(err) + "," + pleaseManuallyRemoveTheProduct;
                                    }
                                    else
                                    {
                                        msg = leftPallet + ":" + msg;
                                    }
                                    ret = global.LCut.MoveToSafePos(ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    //临时处理逻辑 星火印度工厂防呆逻辑
                                    if (global.systemParameter.PlatAvoid && !global.systemParameter.ManualMode)
                                    {
                                        ret = global.LPlat.CoverUp(ref err);
                                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        ret = global.LPlat.CoverOpen(ref err);
                                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    }

                                    if (global.systemParameter.AltimetryRetry && rpt < 1)
                                    {
                                        rpt++;
                                        msg += "，点击YES复测，点击NO人工取走";
                                        Common.Common.ExceptionShow(msg, 4);
                                        if (global.LeftAltimetryRetry)
                                        {
                                            global.LeftAltimetryRetry = false;
                                            ret = global.LPlat.CoverClose(ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                            if (global.systemParameter.AutoPrecipitron && global.dustStandby)
                                            {
                                                global.dustStandby = false;
                                                Common.Common.DustCollector(true, true, false);
                                            }
                                            goto Altimetry;
                                        }
                                    }
                                    else
                                    {
                                        msg += ",请人工取走";
                                        Common.Common.ExceptionShow(msg);
                                    }
                                    global.palletize.ResetPlatformState(global.LPlat.PlatName);
                                    global.LPlat.CurrPlatSatus = PlatState.Idel;
                                    global.LCut.CutState = CutTaskState.IDEL;
                                    continue;
                                }
                                ret = global.LPlat.CoverDown(ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }

                            //扫码验证
                            if (global.leftParameter.EnableScan && global.systemParameter.SubstrateScan)
                            {
                                string msg = "";
                                if (!string.IsNullOrEmpty(MainWindow.mainWindow.ScanCode))
                                {
                                    global.LeftBarcode.Add(MainWindow.mainWindow.ScanCode);
                                }
                                ret = ScanBorder.ScanTask(global.LPlat.PlatName, ref err);
                                if (!ret)
                                {
                                    msg = leftPallet + scanFailReason + Common.Common.GetErrDescription(err) + "," + pleaseManuallyRemoveTheProduct;
                                    Common.Common.WriteMessage(false, ThisFile, "LeftRunThread", err, leftPallet + run2 + msg);
                                    ret = global.LCut.MoveToSafePos(ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    Common.Common.ExceptionShow(msg);
                                    global.palletize.ResetPlatformState(global.LPlat.PlatName);
                                    global.LPlat.CurrPlatSatus = PlatState.Idel;
                                    global.LCut.CutState = CutTaskState.IDEL;
                                    continue;
                                }
                                System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                                {
                                    MainWindow.mainWindow.Tb_MesScanCode.Clear();
                                    MainWindow.mainWindow.Tb_MesScanCode.Focus();
                                    MainWindow.mainWindow.ScanCode = "";
                                }));
                            }
                            if (global.systemParameter.AutoPrecipitron)
                            {
                                ret = global.LPlat.DustCollectBogieSwitch(true, ref err);
                                //if (!ret)
                                //{
                                //    goto ERR;
                                //}
                                if (global.systemParameter.ExtramanpModel)
                                {
                                    if (global.RPlat != null && !global.systemParameter.SinglePlatMode)
                                    {
                                        if (global.RPlat.CurrPlatPos == PlatPos.SafePos && !InitCompleted)
                                        {
                                            //可能会卡时序
                                            Common.Common.ExtramanMaterial(2, true, ref err);
                                        }
                                    }
                                }
                            }
                            Console.WriteLine("left start 2  " + DateTime.Now.ToString("o"));
                            int repeat = 0;
                        Mark:
                            ret = global.LCut.Run(ref err);
                            if (!ret)
                            {
                                if (err != (int)SystemErr.Err_CutTask_FIND_MARK_FAIL)
                                {
                                    MyLog.ErrLog(" ERR:" + err);
                                    goto ERR;
                                }
                                else
                                {
                                    string msg = "";
                                    if (global.systemParameter.MarkRetryManual && repeat < 1)
                                    {
                                        ret = global.LCut.MoveToSafePos(ref err);
                                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        repeat++;
                                        msg = leftPallet + ":" + runMarkSearchFail2 + "，点击YES复测，点击NO人工取走";
                                        Common.Common.ExceptionShow(msg, 5);
                                        if (global.LeftMarkRetryManual)
                                        {
                                            global.LeftCutFail = false;
                                            global.LeftMarkRetryManual = false;
                                            ret = global.LPlat.MoveToWork(ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                            if (global.systemParameter.AutoPrecipitron && global.dustStandby)
                                            {
                                                global.dustStandby = false;
                                                Common.Common.DustCollector(true, true, false);
                                            }
                                            goto Mark;
                                        }
                                    }
                                }
                            }

                            Console.WriteLine("left start 3  " + DateTime.Now.ToString("o"));
                            if (global.systemParameter.AutoPrecipitron)
                            {
                                if (!global.systemParameter.ExtramanpModel)
                                {
                                    ret = global.LPlat.DustCollectBogieSwitch(false, ref err);
                                    //if (!ret)
                                    //{
                                    //    goto ERR;
                                    //}
                                }
                            }
                            if (global.leftParameter.barCodeUp == BarCodeUpType.Itemized && !global.systemParameter.TrackScan)
                            {
                                if (global.LeftBarcode.Count > 0)
                                {
                                    string barcodes = string.Join(",", global.LeftBarcode);

                                    ret = MesHelper.CutEndCheck(1, barcodes, global.LeftCutTime);
                                    if (!ret)
                                    {
                                        global.LeftBarcode.Clear();
                                        err = (int)SystemErr.Err_MES_CutEndCheck_Failed;
                                        MyLog.ErrLog(" ERR:" + err);
                                        goto ERR;
                                    }
                                }
                                else
                                {
                                    ret = MesHelper.CutEndCheck(1, "", global.LeftCutTime);
                                }
                            }
                            else if (!global.systemParameter.TrackScan)
                            {
                                ret = MesHelper.CutEndCheck(1, string.Join(",", global.LeftBarcode), global.LeftCutTime);
                            }

                            global.LeftBarcode.Clear();
                            if (!ret)
                            {
                                err = (int)SystemErr.Err_MES_CutEndCheck_Failed;
                                //goto ERR;
                                string msg = Lang.T("左台板") + Common.Common.GetErrDescription(err) + "，请手动拿出";
                                ret = global.LCut.MoveToSafePos(ref err);
                                if (!ret) goto ERR;
                                Common.Common.ExceptionShow(msg);
                                global.palletize.ResetPlatformState(global.LPlat.PlatName);
                                global.LPlat.CurrPlatSatus = PlatState.Idel;
                                global.LCut.CutState = CutTaskState.IDEL;
                                continue;
                            }
                            if (global.LCut.CutState == CutTaskState.CHANGSTART)
                            {
                                global.Change = true;
                            }
                            else
                            {
                                if (global.IsOnLine && !global.systemParameter.ManualMode)
                                {
                                    //在线模式
                                    if (global.LeftCutFail)
                                    {
                                        ret = global.LPlat.MoveToSafe(!global.systemParameter.ManualMode, ref err);
                                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        Common.Common.ExceptionShow(leftFailMsg);
                                        //变更
                                        global.palletize.ResetPlatformState(global.LPlat.PlatName);
                                        global.LPlat.CurrPlatSatus = PlatState.Idel;
                                        global.LCut.CutState = CutTaskState.IDEL;
                                    }
                                    else
                                    {
                                        global.LCut.CutState = CutTaskState.COMPLETED;
                                        ret = global.LPlat.MoveToSafe(!global.systemParameter.ManualMode, ref err);
                                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        global.LPlat.CurrPlatSatus = PlatState.Complete;

                                    }
                                }
                                else
                                {
                                    if (global.LeftCutFail)
                                    {
                                        ret = Common.Common.SwitchExtramanAlarm(true, ref err);
                                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        Common.Common.ExceptionShow(leftFailMsg);
                                        if (global.systemParameter.ExtramanpModel)
                                        {
                                            MyLog.ErrLog(" ERR:" + "机械手模式，左切割异常");
                                            goto ERR;
                                        }
                                    }
                                    else
                                    {
                                        if (global.systemParameter.ExtramanpModel)
                                        {
                                            if (global.RPlat != null && !global.systemParameter.SinglePlatMode)
                                            {
                                                if (global.RPlat.CurrPlatPos == PlatPos.Workpos)
                                                {
                                                    ret = global.LPlat.DustCollectBogieSwitch(false, ref err);
                                                    //if (!ret)
                                                    //{
                                                    //    goto ERR;
                                                    //}
                                                    ret = Common.Common.ExtramanMaterial(1, true, ref err);
                                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                                }
                                            }
                                        }
                                    }
                                    global.LPlat.CurrPlatSatus = PlatState.Idel;
                                    global.LCut.CutState = CutTaskState.IDEL;
                                }
                            }
                            App.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.mainWindow.Tb_MesScanCode.Clear();
                            }));
                            if (global.systemParameter.TestMode && global.systemParameter.ManualMode)
                            {
                                AgingService.UpdateAgingState(1);
                            }
                            Console.WriteLine("left start 4  " + DateTime.Now.ToString("o"));
                        }
                    }


                    Thread.Sleep(40);
                }
                return;
            ERR:
                global.RunFlag = false;
                if (!global.IsEmerg && !global.isStoping)
                {
                    string msg = Common.Common.GetErrDescription(err);
                    Common.Common.WriteMessage(false, ThisFile, "LeftRunThread", err, msg);
                    Common.Common.WriteMessage(false, ThisFile, "LeftRunThread", err, leftCutError);
                    Common.Common.AbnormalExitThread(leftPlat + msg);
                }

            }
            catch (ThreadInterruptedException e)
            {
                MyLog.ErrLog(" ERR:" + e);
                //Common.Common.WriteMessage(false, ThisFile, "LeftRunThread", (int)SystemErr.Err_CutTask_FAIL, "-->ThreadInterruptedException:-->" + e.Message);
                //Thread.CurrentThread.Interrupt();
            }
            catch (Exception ex)
            {
                Common.Common.WriteMessage(false, ThisFile, "LeftRunThread", (int)SystemErr.Err_CutTask_FAIL, "-->Exception:-->" + ex.Message);
                Common.Common.AbnormalExitThread(leftPlat + ex.ToString());
            }

        }

        /// <summary>
        /// 右切割任务
        /// </summary>
        public void RightRunThread()
        {
            Common.Common.WriteMessage(true, ThisFile, "RightRunThread", (int)SystemErr.Err_None, Lang.T("-->右切割任务开始运行"));
            bool ret = true;
            int err = 0;
            global.RightCutInit = false;
            try
            {
                global.rightCroptask.TokenSource.Token.Register(Thread.CurrentThread.Interrupt);


                global.RPlat.CurrPlatSatus = PlatState.Idel;
                global.RCut.CutState = CutTaskState.IDEL;

                if (!Common.Common.CheckPathDataOnlyPrompt(global.RPlat.PlatName))
                {
                    Common.Common.WriteMessage(false, ThisFile, "RightRunThread", (int)SystemErr.Err_RIGHT_PATH_FAIL, cuttingTaskAbort);
                    err = (int)SystemErr.Err_RIGHT_PATH_FAIL;
                    MyLog.ErrLog(" ERR:" + err);
                    goto ERR;
                }
                if (!Common.Common.CheckWorkHeight(global.RPlat.PlatName))
                {
                    Common.Common.WriteMessage(false, ThisFile, "RightRunThread", (int)SystemErr.Err_RIGHT_WORKHEIGHT_FAIL, heightNotSet);
                    err = (int)SystemErr.Err_RIGHT_WORKHEIGHT_FAIL;
                    MyLog.ErrLog(" ERR:" + err);
                    goto ERR;
                }

                //初始化Z轴扫码
                //if (global.systemParameter.SubstrateScan && global.rightParameter.EnableScan)
                //{
                //    if (global.systemParameter.KeyenceScan)
                //    {
                //        ret = ScanBorder.InitScan(global.RPlat.PlatName, ref err);
                //        if (!ret)
                //        {
                //            Common.Common.WriteMessage(false, ThisFile, "RightRunThread", (int)SystemErr.ERR_Scan_Init_FAIL, System.Windows.Application.Current.Resources["SCAN_MODULE_INIT_FAIL"] as string);
                //            goto ERR;
                //        }
                //    }
                //}

                ret = global.RCut.Start(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter || global.systemParameter.EnableLeftPlatform)
                {
                    if (global.systemParameter.BrokenCheck)
                    {
                        //开始断刀检测
                        ret = global.RCut.CheckCutterLength(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }
                    if (global.RightDiaMeasure)
                    {
                        ret = global.RCut.DiaMeasure(false, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        global.RightDiaMeasure = false;
                    }
                    ret = global.RCut.MoveToCameraFocalDistance(false, false, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    if (global.systemParameter.AutoPrecipitron)
                    {
                        Common.Common.DustCollector(false, true, true);
                        ret = global.RPlat.DustCollectBogieSwitch(false, ref err);
                        //if (!ret)
                        //{
                        //    goto ERR;
                        //}
                    }
                    //打开主轴
                    ret = global.RCut.ChiefAxisStart(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }

                if (global.systemParameter.AutoPrecipitron && global.systemIO.Output.DustControl2.enable && global.systemParameter.DustModel == DustType.UP_DOWN)
                {
                    Common.Common.DustCollector(false, true, true);
                }

                //Common.Common.ExtramanMaterial(2, true, ref err);
                global.RightCutInit = true;
                if (global.systemParameter.EnableLeftPlatform)
                {
                    global.LeftCutInit = true;
                }
                while (global.RunFlag)
                {
                    if (RBtnClick) //左平台按钮按下
                    {
                        //开始切割条件 平台在工作位且平台处于空闲状态，且切割任务处于待命中
                        if (global.RPlat != null &&
                            (global.RPlat.CurrPlatSatus == PlatState.Idel || global.RPlat.CurrPlatSatus == PlatState.Material)
                            && global.RPlat.CurrPlatPos == PlatPos.Workpos &&
                            global.RCut.CutState == CutTaskState.IDEL && !global.IsChangeing)
                        {
                            //判断是否是双主轴
                            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                            {
                                RBtnClick = false;
                                goto START;
                            }
                            else
                            {
                                if (global.RCut.CutState == CutTaskState.IDEL && (global.LCut.CutState == CutTaskState.IDEL || global.LCut.CutState == CutTaskState.COMPLETED))
                                {

                                    RBtnClick = false;
                                    goto START;
                                }
                                else
                                {
                                    Thread.Sleep(20);
                                    continue;
                                }
                            }

                        START:
                            global.RCut.CutState = CutTaskState.BEFORERUN;
                            if (global.systemParameter.AutoPrecipitron && global.dustStandby)
                            {
                                global.dustStandby = false;
                                Common.Common.DustCollector(false, true, false);
                            }
                            SpindleService.InitState();
                            global.RightCutFail = false;
                            rightFailMsg = String.Empty;
                            global.RightCutTime = DateTime.Now;
                            Console.WriteLine("right start 1  " + DateTime.Now.ToString("o"));
                            //改变状态
                            global.PlatformIndexP = 2;
                            global.CurrCut = global.RCut;
                            global.CurrPlat = global.RPlat;
                            //下放最新档案数据
                            global.RCut.SysLRParam = global.rightParameter;
                            global.RCut.SysParam = global.systemParameter;
                            if (MainWindow.pathViewWindow != null && global.PlatformIndexP == 2)
                            {
                                App.Current.Dispatcher.Invoke(new Action(() =>
                                {
                                    MainWindow.pathViewWindow.AllPath();
                                }));

                            }
                            //测高验证
                            if (global.systemParameter.AltimetryCheck && global.rightParameter.EnableAltimetry && global.systemParameter.LaserLocationZ)
                            {
                                string msg = "";
                                int rpt = 0;
                            Altimetry:
                                ret = LaserAltimetry.AltimetryTask(global.RPlat.PlatName, ref err, ref msg);
                                if (!ret)
                                {
                                    Common.Common.WriteMessage(false, ThisFile, "RightRunThread", err, rightPallet + runHeightMeasureFail + Common.Common.GetErrDescription(err) + "," + pleaseManuallyRemoveTheProduct);
                                    if (msg == "")
                                    {
                                        msg = rightPallet + ":" + Lang.T("-->运行:-->测高失败，异常原因：") + Common.Common.GetErrDescription(err);
                                    }
                                    else
                                    {
                                        msg = rightPallet + ":" + msg;
                                    }
                                    ret = global.RCut.MoveToSafePos(ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    if (global.systemParameter.AltimetryRetry && rpt < 1)
                                    {
                                        rpt++;
                                        msg += ",点击YES复测，点击NO人工取走";
                                        Common.Common.ExceptionShow(msg, 4);
                                        if (global.RightAltimetryRetry)
                                        {
                                            global.RightAltimetryRetry = false;
                                            ret = global.RPlat.CoverClose(ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                            if (global.systemParameter.AutoPrecipitron && global.dustStandby)
                                            {
                                                global.dustStandby = false;
                                                Common.Common.DustCollector(false, true, false);
                                            }
                                            goto Altimetry;
                                        }
                                    }
                                    else
                                    {
                                        msg += ",请人工取走";
                                        Common.Common.ExceptionShow(msg);
                                    }
                                    global.palletize.ResetPlatformState(global.RPlat.PlatName);
                                    global.RPlat.CurrPlatSatus = PlatState.Idel;
                                    global.RCut.CutState = CutTaskState.IDEL;
                                    continue;
                                }
                                ret = global.RPlat.CoverDown(ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }


                            //扫码
                            if (global.systemParameter.SubstrateScan && global.rightParameter.EnableScan)
                            {
                                string msg = "";
                                if (!string.IsNullOrEmpty(MainWindow.mainWindow.ScanCode))
                                {
                                    global.RightBarcode.Add(MainWindow.mainWindow.ScanCode);
                                }
                                ret = ScanBorder.ScanTask(global.RPlat.PlatName, ref err);
                                if (!ret)
                                {
                                    msg = rightPallet + scanFailReason + Common.Common.GetErrDescription(err) + "," + pleaseManuallyRemoveTheProduct;
                                    Common.Common.WriteMessage(false, ThisFile, "RightRunThread", err, rightPallet + run2 + msg);
                                    //Common.Common.LightingControlAndBuzzer(false, false, true, 2, ref err);
                                    //Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
                                    //Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                                    ret = global.RCut.MoveToSafePos(ref err);
                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    Common.Common.ExceptionShow(msg);
                                    global.palletize.ResetPlatformState(global.RPlat.PlatName);
                                    global.RPlat.CurrPlatSatus = PlatState.Idel;
                                    global.RCut.CutState = CutTaskState.IDEL;
                                    continue;
                                }
                                System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                                {
                                    MainWindow.mainWindow.Tb_MesScanCode.Clear();
                                    MainWindow.mainWindow.Tb_MesScanCode.Focus();
                                    MainWindow.mainWindow.ScanCode = "";

                                }));
                            }

                            //待完善双主轴切割时界面相机展示逻辑
                            if (global.systemParameter.AutoPrecipitron)
                            {
                                Common.Common.DustCollector(false, true, true);
                                ret = global.RPlat.DustCollectBogieSwitch(true, ref err);
                                //if (!ret)
                                //{
                                //    goto ERR;
                                //}

                                if (global.systemParameter.ExtramanpModel)
                                {
                                    if (!global.systemParameter.SinglePlatMode)
                                    {
                                        if (global.LPlat.CurrPlatPos == PlatPos.SafePos && !InitCompleted)
                                        {
                                            //可能会卡时序
                                            Common.Common.ExtramanMaterial(1, true, ref err);
                                        }
                                    }
                                }
                            }
                            Console.WriteLine("right start 2  " + DateTime.Now.ToString("o"));
                            //ret = global.RCut.Run(ref err);
                            //if (!ret)
                            //{
                            //    if (err != (int)SystemErr.Err_CutTask_FIND_MARK_FAIL)
                            //    {
                            //        MyLog.ErrLog(" ERR:" + err);
                            //        goto ERR; 
                            //    }
                            //}
                            int repeat = 0;
                        Mark:
                            ret = global.RCut.Run(ref err);
                            if (!ret)
                            {
                                if (err != (int)SystemErr.Err_CutTask_FIND_MARK_FAIL)
                                {
                                    MyLog.ErrLog(" ERR:" + err);
                                    goto ERR;
                                }
                                else
                                {
                                    string msg = "";
                                    if (global.systemParameter.MarkRetryManual && repeat < 1)
                                    {
                                        ret = global.RCut.MoveToSafePos(ref err);
                                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        repeat++;
                                        msg = rightPallet + ":" + runMarkSearchFail2 + "，点击YES复测，点击NO人工取走";
                                        Common.Common.ExceptionShow(msg, 5);
                                        if (global.RightMarkRetryManual)
                                        {
                                            global.RightCutFail = false;
                                            global.RightMarkRetryManual = false;
                                            ret = global.RPlat.MoveToWork(ref err);
                                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                            if (global.systemParameter.AutoPrecipitron && global.dustStandby)
                                            {
                                                global.dustStandby = false;
                                                Common.Common.DustCollector(false, true, false);
                                            }
                                            goto Mark;
                                        }
                                    }
                                }
                            }
                            Console.WriteLine("right start 3  " + DateTime.Now.ToString("o"));
                            if (global.systemParameter.AutoPrecipitron)
                            {
                                if (!global.systemParameter.ExtramanpModel)
                                {
                                    ret = global.RPlat.DustCollectBogieSwitch(false, ref err);
                                    //if (!ret)
                                    //{
                                    //    goto ERR;
                                    //}
                                }

                            }
                            if (global.rightParameter.barCodeUp == BarCodeUpType.Itemized)
                            {
                                if (global.RightBarcode.Count > 0)
                                {
                                    string barcodes = string.Join(",", global.RightBarcode);

                                    ret = MesHelper.CutEndCheck(2, barcodes, global.RightCutTime);
                                    if (!ret)
                                    {
                                        global.RightBarcode.Clear();
                                        err = (int)SystemErr.Err_MES_CutEndCheck_Failed;
                                        MyLog.ErrLog(" ERR:" + err);
                                        goto ERR;
                                    }
                                }
                                else
                                {
                                    ret = MesHelper.CutEndCheck(2, "", global.RightCutTime);
                                }

                            }
                            else
                            {
                                //统一上传
                                ret = MesHelper.CutEndCheck(2, string.Join(",", global.RightBarcode), global.RightCutTime);
                            }

                            global.RightBarcode.Clear();
                            //ret = MesHelper.CutEndCheck(2, mesCode2, date);
                            if (!ret)
                            {
                                err = (int)SystemErr.Err_MES_CutEndCheck_Failed;
                                string msg = Lang.T("右台板") + Common.Common.GetErrDescription(err) + "，请手动拿出";
                                ret = global.RCut.MoveToSafePos(ref err);
                                if (!ret) goto ERR;
                                Common.Common.ExceptionShow(msg);
                                global.palletize.ResetPlatformState(global.RPlat.PlatName);
                                global.RPlat.CurrPlatSatus = PlatState.Idel;
                                global.RCut.CutState = CutTaskState.IDEL;
                                continue;
                                //goto ERR;
                            }
                            if (global.RCut.CutState == CutTaskState.CHANGSTART)
                            {
                                //换刀
                                global.Change = true;
                            }
                            else
                            {
                                if (global.IsOnLine && !global.systemParameter.ManualMode)
                                {
                                    if (global.RightCutFail)
                                    {
                                        ret = global.RPlat.MoveToSafe(!global.systemParameter.ManualMode, ref err);
                                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        Common.Common.ExceptionShow(rightFailMsg);
                                        //变更
                                        global.palletize.ResetPlatformState(global.RPlat.PlatName);
                                        global.RPlat.CurrPlatSatus = PlatState.Idel;
                                        global.RCut.CutState = CutTaskState.IDEL;
                                    }
                                    else
                                    {
                                        global.RCut.CutState = CutTaskState.COMPLETED;
                                        ret = global.RPlat.MoveToSafe(!global.systemParameter.ManualMode, ref err);
                                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        global.RPlat.CurrPlatSatus = PlatState.Complete;
                                    }
                                }
                                else
                                {
                                    if (global.RightCutFail)
                                    {
                                        ret = Common.Common.SwitchExtramanAlarm(true, ref err);
                                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                        Common.Common.ExceptionShow(rightFailMsg);
                                        if (global.systemParameter.ExtramanpModel)
                                        {
                                            MyLog.ErrLog(" ERR:" + err);
                                            goto ERR;
                                        }
                                    }
                                    else
                                    {
                                        if (global.systemParameter.ExtramanpModel)
                                        {
                                            if (!global.systemParameter.SinglePlatMode)
                                            {
                                                if (global.LPlat.CurrPlatPos == PlatPos.Workpos)
                                                {
                                                    ret = global.RPlat.DustCollectBogieSwitch(false, ref err);
                                                    //if (!ret)
                                                    //{
                                                    //    goto ERR;
                                                    //}
                                                    ret = Common.Common.ExtramanMaterial(2, true, ref err);
                                                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                                }
                                            }
                                        }
                                    }

                                    global.RPlat.CurrPlatSatus = PlatState.Idel;
                                    global.RCut.CutState = CutTaskState.IDEL;
                                }
                            }
                            App.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.mainWindow.Tb_MesScanCode.Clear();
                            }));
                            if (global.systemParameter.TestMode && global.systemParameter.ManualMode)
                            {
                                AgingService.UpdateAgingState(2);
                            }
                            Console.WriteLine("right start 4  " + DateTime.Now.ToString("o"));
                        }
                    }

                    Thread.Sleep(40);
                }
                return;
            ERR:
                global.RunFlag = false;
                if (!global.IsEmerg && !global.isStoping)
                {

                    string msg = Common.Common.GetErrDescription(err);
                    Common.Common.WriteMessage(false, ThisFile, "RightRunThread", err, msg);
                    Common.Common.WriteMessage(false, ThisFile, "RightRunThread", err, rightCutError);
                    Common.Common.AbnormalExitThread(rightPlat + msg);
                }

            }
            catch (ThreadInterruptedException e)
            {
                MyLog.ErrLog(" ERR:" + e);
                //Thread.CurrentThread.Interrupt();
                // Common.Common.WriteMessage(false, ThisFile, "RightRunThread", (int)SystemErr.Err_CutTask_FAIL, "-->ThreadInterruptedException:" + e.Message);
            }
            catch (Exception ex)
            {
                Common.Common.WriteMessage(false, ThisFile, "RightRunThread", (int)SystemErr.Err_CutTask_FAIL, "-->Exception:" + ex.Message);
                Common.Common.AbnormalExitThread(rightPlat + ex.Message);
            }

        }

        /// <summary>
        /// 急停模式处理
        /// </summary>
        public void EmergStop()
        {
            //Seprays.Cutting.DualSpindleAvoidanceCoordinator.ResetAll();
            //if (global.IsStart)
            //{
            //    if (StopRunTask.IsCreate)
            //    {
            //        StopRunTask.StopTask();
            //    }
            //    global.RunFlag = false;
            //}
        }

        public int ExitService()
        {
            masterFlag = false;
            global.RunFlag = false;
            //Seprays.Cutting.DualSpindleAvoidanceCoordinator.ResetAll();
            return 0;
        }

        public bool StartBtn
        {
            get
            {
                return _StartBtn;
            }
            set
            {
                _StartBtn = value;
            }
        }

        public bool IsRunFlag
        {
            get
            {
                return global.RunFlag;
            }

        }

    }
}
