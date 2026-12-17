using Seprays.Model.Localization;
using Seprays.Core;
using Seprays.Core.ThreadManage;
using Seprays.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace ZMSYSTEM.Services
{
    /// <summary>
    /// 出料任务
    /// </summary>
    public class PalletizeDischargeService
    {
        private const string ThisFile = "PalletizeDischargeService";
        private static bool turn = false;
        private static bool allow = false;
        private static bool allow1 = false;
        private static bool _left = false;
        private static bool _right = false;
        //出料等待
        private static bool _DischargeWait = false;

        private static string transferTask => Lang.T("移载任务");
        private static string transOutServer => Lang.T("移载出料服务开启");
        private static string leftTransferGet => Lang.T("移载左平台出料取料");
        private static string rightTransferGet => Lang.T("移载右平台出料取料");
        private static string leftTransferOutput => Lang.T("移载左平台出料口出料");
        private static string rightTransferOutput => Lang.T("移载右平台出料口出料");

        /// <summary>
        /// 启动服务
        /// </summary>
        /// <returns></returns>
        public static bool StartService()
        {
            turn = false;
            allow = false;
            allow1 = false;
            _DischargeWait = false;
            _left = false;
            _right = false;

            global.PalletizeDischargeTask.CreateTask(transferTask, PalletizeDischargeThread);
            global.PalletizeDischargeTask.StartTask();
            return true;
        }
        /// <summary>
        /// 出料轨道方法
        /// </summary>
        /// <returns></returns>
        public static void PalletizeDischargeThread()
        {
            Common.Common.WriteMessage(true, ThisFile, "PalletizeDischargeThread", (int)SystemErr.Err_None, transOutServer);
            bool ret = true;
            int err = 0;

            try
            {
                global.PalletizeDischargeTask.TokenSource.Token.Register(Thread.CurrentThread.Interrupt);
                while (global.RunFlag)
                {
                    //双移载模式
                    if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Palletize)
                    {
                        ret = DischargeByDoublePalletize(ref err);
                        if (!ret)
                        {

                        }
                    }
                    else if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                    {
                        //336系列单吸嘴架
                        ret = DischargeBySingleSuction(ref err);
                        if (!ret)
                        {

                        }
                        if (global.systemParameter.PassMode && global.RunFlag)
                        {
                            ret = global.palletize.MoveToPcbInPos(ref err);
                        }
                    }
                    else if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
                    {
                        //330系列双吸嘴架
                        ret = DischargeByDoubleSuction(ref err);
                        if (!ret)
                        {

                        }
                    }


                    Thread.Sleep(40);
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
                Common.Common.WriteMessage(false, ThisFile, "PalletizeDischargeThread", (int)SystemErr.Err_SpindlesTask_FAIL, "-->Exception:" + ex.Message);
                //AbnormalExitThread(ex.Message);
            }




            return;
        }

        /// <summary>
        /// 双移载出料任务
        /// </summary>
        /// <returns></returns>
        public static bool DischargeByDoublePalletize(ref int err)
        {
            err = 0;
            bool ret = true;
            turn = false;

            ret = global.palletize.DischargeSignal(ref allow, ref err);
            if (!ret)
            {

            }
            ret = global.palletize.DischargeBeltSignal(ref allow1, ref err);
            if (!ret)
            {

            }

            //出料取料任务
            //平台出料移载任务处于 出料空闲、出料完成 状态 入料移载处于非 入料置料状态 平台处于切割完成状态
            if (global.palletize.FeedTaskState != Seprays.Palletize.PalletizeFeedState.PCB_TASK_MATERIAL_PLACEMENT &&
                (global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.IDEL ||
                 global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_OUT_COMPLETE)
               )
            {
                if (global.LPlat.CurrPlatSatus == Seprays.Platform.PlatState.Complete &&
                    global.palletize.PlatformOne == Seprays.Palletize.PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE && allow && allow1)
                {
                    //通知避让 避免极少情况下入料移载停在 置料位置

                    ret = global.palletize.MaterialTakeTask(global.LPlat.PlatName, 0, ref turn, ref err);
                    if (!ret)
                    {

                    }
                    _left = true;
                }
                else if (global.RPlat != null && global.RPlat.CurrPlatSatus == Seprays.Platform.PlatState.Complete &&
                    global.palletize.PlatformTwo == Seprays.Palletize.PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE && allow && allow1)
                {
                    ret = global.palletize.MaterialTakeTask(global.RPlat.PlatName, 0, ref turn, ref err);
                    if (!ret)
                    {

                    }
                    _right = true;
                }
                //过板模式会存在产品卡在感应器感应之外
                if (global.systemParameter.PassMode)
                {

                }

            }
            ret = global.palletize.DischargeSignal(ref allow, ref err);
            if (!ret)
            {

            }
            //出料放料任务
            if (global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_MATERIAL_COMPLETE
                && (global.palletize.DischargeTrackState == Seprays.Palletize.DischargeState.PCB_OUT_COMPLETE ||
                global.palletize.DischargeTrackState == Seprays.Palletize.DischargeState.IDEL)
                && allow)
            {
                if (_left)
                {
                    //通知避让 避免极少情况下入料移载停在 置料位置
                    ret = global.palletize.PcbaOutTask(global.LPlat.PlatName, 0, turn, ref err);
                    if (!ret)
                    {

                    }
                    _left = false;
                    global.curOutputPlat = 0;
                }

                if (global.RPlat != null && _right)
                {
                    ret = global.palletize.PcbaOutTask(global.RPlat.PlatName, 0, turn, ref err);
                    if (!ret)
                    {

                    }
                    _right = false;
                    global.curOutputPlat = 1;
                }
                //出料通知
                ret = global.palletize.TransplantOut(ref err);
                if (!ret)
                {

                }
                MES.MesHelper.PCBOutCheck(global.curOutputPlat, ref err);
            }




            return ret;
        }

        /// <summary>
        /// 336系列出料任务 整取整放、整取多放、多取单放、多取多放、摆盘
        /// </summary>
        /// <returns></returns>
        public static bool DischargeBySingleSuction(ref int err)
        {
            err = 0;
            bool ret = true;
            turn = false;
            //出料允许信号
            ret = global.palletize.DischargeSignal(ref allow, ref err);
            if (!ret)
            {
                goto ERR;
            }

            if (global.systemParameter.PassMode)
            {
                if (global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.PCB_TASK_IN_COMPLETE &&
                    (global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.IDEL ||
                    global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_OUT_COMPLETE) && allow
                    )
                {
                    ret = global.palletize.PcbaOutTask(global.LPlat.PlatName, 0, turn, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    //出料通知
                    ret = global.palletize.TransplantOut(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    global.curOutputPlat = 0;
                    MES.MesHelper.PCBOutCheck(global.curOutputPlat, ref err);
                }
            }
            else
            {

                //出料取料任务
                /*
                 * 1.双平台切割完成状态 入料移载处于置料完成、出料移载处于空闲或出料完成状态
                 * 2.单平台切割完成
                 */
                //平台出料移载任务处于 出料空闲、出料完成 状态 入料移载处于非 入料置料状态 平台处于切割完成状态
                //双平台切割完成状态

                //提前取料
                if (
                    (global.palletize.PlatformOne == Seprays.Palletize.PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE &&
                     global.palletize.PlatformTwo == Seprays.Palletize.PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE &&
                     (global.LPlat.CurrPlatSatus == Seprays.Platform.PlatState.Complete ||
                      global.RPlat.CurrPlatSatus == Seprays.Platform.PlatState.Complete))
                    ||
                    (global.systemParameter.EnableLeftPlatform &&
                     global.palletize.PlatformTwo == Seprays.Palletize.PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE
                    && global.RPlat.CurrPlatSatus == Seprays.Platform.PlatState.Complete)
                    ||
                    (global.systemParameter.EnableRightPlatform &&
                    global.palletize.PlatformOne == Seprays.Palletize.PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE
                      && global.LPlat.CurrPlatSatus == Seprays.Platform.PlatState.Complete)
                    )
                {
                    if (
                      global.palletize.State != Seprays.Core.TaskState.WORK &&
                     //入料移载状态
                     global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE &&
                    //出料移载状态
                    (global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.IDEL ||
                     global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_OUT_COMPLETE)
                    && global.palletize.State != Seprays.Core.TaskState.WORK)
                    {
                        if (!global.systemParameter.EnableLeftPlatform && global.LPlat.CurrPlatSatus == Seprays.Platform.PlatState.Complete &&
                            global.palletize.PlatformOne == Seprays.Palletize.PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE)
                        {
                            Common.Common.WriteMessage(true, ThisFile, "DischargeBySingleSuction", 0, Lang.T("移载左平台出料取料"));
                            ret = global.palletize.MaterialTakeTask(global.LPlat.PlatName, 0, ref turn, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            _left = true;
                        }
                        else if (!global.systemParameter.EnableRightPlatform && global.RPlat.CurrPlatSatus == Seprays.Platform.PlatState.Complete &&
                                 global.palletize.PlatformTwo == Seprays.Palletize.PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE)
                        {
                            Common.Common.WriteMessage(true, ThisFile, "DischargeBySingleSuction", 0, Lang.T("移载右平台出料取料"));
                            ret = global.palletize.MaterialTakeTask(global.RPlat.PlatName, 0, ref turn, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            _right = true;
                        }
                        _DischargeWait = true;
                    }
                }

                //直接出料
                if (
                      (global.palletize.PlatformOne == Seprays.Palletize.PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE)
                     || (global.palletize.PlatformTwo == Seprays.Palletize.PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE))
                {
                    if (global.palletize.State != Seprays.Core.TaskState.WORK &&
                    //入料移载状态
                    (global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE ||
                     global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.IDEL)
                    &&
                   //出料移载状态
                   (global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.IDEL ||
                   global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_OUT_COMPLETE)
                   && allow
                   //出料轨道端状态
                   &&
                   (global.palletize.DischargeTrackState == Seprays.Palletize.DischargeState.IDEL ||
                    global.palletize.DischargeTrackState == Seprays.Palletize.DischargeState.DOWN_PCB_OUT_COMPLETE))
                    {
                        if (global.palletize.PlatformOne == Seprays.Palletize.PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE
                            && global.LPlat.CurrPlatSatus == Seprays.Platform.PlatState.Complete)
                        {
                            //时序避让
                            if (!global.systemParameter.EnableRightPlatform && global.palletize.PlatformTwo == Seprays.Palletize.PlatState.PCB_TASK_PLAT_OUT_COMPLETE
                                && global.palletize.FeedTrackState == Seprays.Palletize.FeedState.PCB_FEED_COMPLETE)
                            {
                                Common.Common.WriteMessage(true, ThisFile, "DischargeBySingleSuction", 0, Lang.T("左平台出料避让入料取料"));

                                return true;
                            }

                            Common.Common.WriteMessage(true, ThisFile, "DischargeBySingleSuction", 0, Lang.T("左平台出料"));
                            ret = global.palletize.PcbaOutTask(global.LPlat.PlatName, 0, turn, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            if (global.systemParameter.DischargeType != Seprays.Model.Enum.TrayTran.DischargeTypeEnum.Single_Cylinder_Fixture
                                && global.systemParameter.DischargeType != Seprays.Model.Enum.TrayTran.DischargeTypeEnum.IN_FIXTURE)
                            {
                                //出料通知
                                ret = global.palletize.TransplantOut(ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }

                            global.curOutputPlat = 0;
                            MES.MesHelper.PCBOutCheck(global.curOutputPlat, ref err);

                            Common.Common.WriteMessage(true, ThisFile, "DischargeBySingleSuction", 0, Lang.T("移动到入料口等待"));
                            global.palletize.MoveToPcbaIn(ref err);
                        }
                        else if (global.palletize.PlatformTwo == Seprays.Palletize.PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE
                            && global.RPlat.CurrPlatSatus == Seprays.Platform.PlatState.Complete)
                        {
                            //时序避让
                            if (!global.systemParameter.EnableLeftPlatform && global.palletize.PlatformOne == Seprays.Palletize.PlatState.PCB_TASK_PLAT_OUT_COMPLETE
                                && global.palletize.FeedTrackState == Seprays.Palletize.FeedState.PCB_FEED_COMPLETE)
                            {
                                Common.Common.WriteMessage(true, ThisFile, "DischargeBySingleSuction", 0, Lang.T("右平台出料避让入料取料"));

                                return true;
                            }
                            Common.Common.WriteMessage(true, ThisFile, "DischargeBySingleSuction", 0, Lang.T("右平台出料"));
                            ret = global.palletize.PcbaOutTask(global.RPlat.PlatName, 0, turn, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            if (global.systemParameter.DischargeType != Seprays.Model.Enum.TrayTran.DischargeTypeEnum.Single_Cylinder_Fixture
                               && global.systemParameter.DischargeType != Seprays.Model.Enum.TrayTran.DischargeTypeEnum.IN_FIXTURE)
                            {
                                //出料通知
                                ret = global.palletize.TransplantOut(ref err);
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }

                            global.curOutputPlat = 1;
                            MES.MesHelper.PCBOutCheck(global.curOutputPlat, ref err);
                            Common.Common.WriteMessage(true, ThisFile, "DischargeBySingleSuction", 0, Lang.T("移动到入料口等待"));
                            global.palletize.MoveToPcbaIn(ref err);
                        }

                    }
                }


                //当前为提前取料出料
                if (_DischargeWait && allow && global.palletize.State != Seprays.Core.TaskState.WORK
                    &&
                    (global.palletize.DischargeTrackState == Seprays.Palletize.DischargeState.IDEL ||
                     global.palletize.DischargeTrackState == Seprays.Palletize.DischargeState.DOWN_PCB_OUT_COMPLETE)
                    )
                {
                    _DischargeWait = false;
                    if (_left)
                    {
                        Common.Common.WriteMessage(true, ThisFile, "DischargeBySingleSuction", 0, Lang.T("左平台提前出料取料-出料"));
                        ret = global.palletize.PcbaOutTask(global.LPlat.PlatName, 0, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (global.systemParameter.DischargeType != Seprays.Model.Enum.TrayTran.DischargeTypeEnum.Single_Cylinder_Fixture
                          && global.systemParameter.DischargeType != Seprays.Model.Enum.TrayTran.DischargeTypeEnum.IN_FIXTURE)
                        {
                            //出料通知
                            ret = global.palletize.TransplantOut(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        global.curOutputPlat = 0;
                        MES.MesHelper.PCBOutCheck(global.curOutputPlat, ref err);
                        //移动到入口等待
                        Common.Common.WriteMessage(true, ThisFile, "DischargeBySingleSuction", 0, Lang.T("移动到入料口等待"));
                        global.palletize.MoveToPcbaIn(ref err);
                        _left = false;
                    }
                    else if (_right)
                    {
                        Common.Common.WriteMessage(true, ThisFile, "DischargeBySingleSuction", 0, Lang.T("右平台提前出料取料-出料"));
                        ret = global.palletize.PcbaOutTask(global.RPlat.PlatName, 0, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (global.systemParameter.DischargeType != Seprays.Model.Enum.TrayTran.DischargeTypeEnum.Single_Cylinder_Fixture
                           && global.systemParameter.DischargeType != Seprays.Model.Enum.TrayTran.DischargeTypeEnum.IN_FIXTURE)
                        {
                            //出料通知
                            ret = global.palletize.TransplantOut(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        global.curOutputPlat = 1;
                        MES.MesHelper.PCBOutCheck(global.curOutputPlat, ref err);
                        //移动到入口等待
                        Common.Common.WriteMessage(true, ThisFile, "DischargeBySingleSuction", 0, Lang.T("移动到入料口等待"));
                        global.palletize.MoveToPcbaIn(ref err);
                        _right = false;
                    }

                }
            }
            return ret;
        ERR:
            global.RunFlag = false;
            if (!global.IsEmerg && !global.isStoping)
            {
                string msg = Common.Common.GetErrDescription(err);
                Common.Common.WriteMessage(false, ThisFile, "DischargeBySingleSuction", err, msg);
                Common.Common.AbnormalExitThread(msg);
            }
            return false;
        }


        /// <summary>
        /// 360系列出料任务 整取整放
        /// </summary>
        /// <returns></returns>
        public static bool DischargeByDoubleSuction(ref int err)
        {
            err = 0;
            bool ret = true;
            turn = false;
            //出料端允许出料信号 
            ret = global.palletize.DischargeSignal(ref allow, ref err);
            if (!ret)
            {
                goto ERR;
            }
            /*出料取料任务
            * 入料移载处于入料置料完成 或者入料取料完成
            * 出料移载处于空闲状态 或出料完成
            * 平台处于切割完成且入料置料完成 另一个平台不处于空闲或出料取料完成状态
            * 入料轨道处于入料完成 且入料移栽不等于入料取料完成需要跳过
            */

            if (global.RunFlag && global.palletize.State != Seprays.Core.TaskState.WORK && !global.IsChangeing
                &&
                 //入料移载状态
                 (global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE ||
                  global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.PCB_TASK_IN_COMPLETE)
                 &&
                 //出料移载状态
                 (global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.IDEL ||
                  global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_OUT_COMPLETE)
                 )
            {
                //入料移载处于入料置料完成 入料轨道入料完成 要跳过 
                //或者入料移栽处于入料取料完成 平台处于空闲或者出料取料完成
                if (global.palletize.FeedTrackState == Seprays.Palletize.FeedState.PCB_FEED_COMPLETE &&
                      (global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.IDEL ||
                       global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE))
                {
                    Thread.Sleep(10);
                    Common.Common.WriteMessage(true, ThisFile, "DischargeByDoubleSuction", 0, Lang.T("左平台-入料完成防呆跳过"));
                    return true;
                }

                //左平台取料 平台处于切割完成且入料置料完成
                if (!global.systemParameter.EnableLeftPlatform
                    && global.LPlat.CurrPlatSatus == Seprays.Platform.PlatState.Complete
                     && global.LPlat.CurrPlatPos == Seprays.Platform.PlatPos.SafePos
                    && global.palletize.PlatformOne == Seprays.Palletize.PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE)
                {
                    //规避同步置料逻辑
                    if (global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.PCB_TASK_IN_COMPLETE
                        && (global.RPlat != null && !global.systemParameter.EnableRightPlatform) &&
                        (global.palletize.PlatformTwo == Seprays.Palletize.PlatState.IDEL ||
                         global.palletize.PlatformTwo == Seprays.Palletize.PlatState.PCB_TASK_PLAT_OUT_COMPLETE))
                    {
                        Thread.Sleep(10);
                        Common.Common.WriteMessage(true, ThisFile, "DischargeByDoubleSuction", 0, Lang.T("左平台-入料置料防呆跳过"));
                        return true;
                    }
                    //移载左平台出料取料
                    Common.Common.WriteMessage(true, ThisFile, "DischargeByDoubleSuction", 0, leftTransferGet);
                    ret = global.palletize.MaterialTakeTask(global.LPlat.PlatName, 0, ref turn, ref err);
                    if (!ret)
                    {
                        goto ERR;
                    }
                    if (turn)
                    {
                        _left = false;
                        _DischargeWait = false;
                        ret = global.palletize.PcbaOutTask(global.LPlat.PlatName, 0, turn, ref err);
                        if (!ret)
                        {
                            goto ERR;
                        }
                        //出料通知
                        ret = global.palletize.TransplantOut(ref err);
                        if (!ret)
                        {
                            goto ERR;
                        }

                        global.curOutputPlat = 0;
                        MES.MesHelper.PCBOutCheck(global.curOutputPlat, ref err);
                    }
                    else
                    {
                        _left = true;
                        _DischargeWait = true;
                    }
                }


            }


            //必须分开
            if (global.RunFlag && global.palletize.State != Seprays.Core.TaskState.WORK && !global.IsChangeing
                &&
                 //入料移载状态
                 (global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE ||
                  global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.PCB_TASK_IN_COMPLETE)
                 &&
                 //出料移载状态
                 (global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.IDEL ||
                  global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_OUT_COMPLETE)
                 )
            {
                //入料移载处于入料置料完成 入料轨道入料完成 要跳过 
                //或者入料移栽处于入料取料完成 平台处于空闲或者出料取料完成
                if (global.palletize.FeedTrackState == Seprays.Palletize.FeedState.PCB_FEED_COMPLETE &&
                      (global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.IDEL ||
                       global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE))
                {
                    Thread.Sleep(10);
                    Common.Common.WriteMessage(true, ThisFile, "DischargeByDoubleSuction", 0, Lang.T("右平台-入料完成防呆跳过"));
                    return true;
                }

                //右平台取料 平台处于切割完成且入料置料完成
                if (global.RPlat != null && !global.systemParameter.EnableRightPlatform
                && global.RPlat.CurrPlatSatus == Seprays.Platform.PlatState.Complete
                && global.RPlat.CurrPlatPos == Seprays.Platform.PlatPos.SafePos
                && global.palletize.PlatformTwo == Seprays.Palletize.PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE)
                {
                    if (global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.PCB_TASK_IN_COMPLETE
                        && !global.systemParameter.EnableLeftPlatform &&
                        (global.palletize.PlatformOne == Seprays.Palletize.PlatState.IDEL ||
                         global.palletize.PlatformOne == Seprays.Palletize.PlatState.PCB_TASK_PLAT_OUT_COMPLETE))
                    {
                        Thread.Sleep(10);
                        Common.Common.WriteMessage(true, ThisFile, "DischargeByDoubleSuction", 0, Lang.T("右平台-入料置料防呆跳过"));
                        return true;
                    }

                    Common.Common.WriteMessage(true, ThisFile, "DischargeByDoubleSuction", 0, rightTransferGet);
                    ret = global.palletize.MaterialTakeTask(global.RPlat.PlatName, 0, ref turn, ref err);
                    if (!ret)
                    {
                        goto ERR;
                    }
                    if (turn)
                    {
                        _right = false;
                        _DischargeWait = false;
                        ret = global.palletize.PcbaOutTask(global.RPlat.PlatName, 0, turn, ref err);
                        if (!ret)
                        {
                            goto ERR;
                        }
                        //出料通知
                        ret = global.palletize.TransplantOut(ref err);
                        if (!ret)
                        {
                            goto ERR;
                        }
                        global.curOutputPlat = 1;
                        MES.MesHelper.PCBOutCheck(global.curOutputPlat, ref err);
                    }
                    else
                    {
                        _right = true;
                        _DischargeWait = true;
                    }
                }

            }

            if (_DischargeWait && allow && global.RunFlag &&
                global.palletize.State != Seprays.Core.TaskState.WORK
                 &&
                 //出料轨道无料
                 (global.palletize.DischargeTrackState == Seprays.Palletize.DischargeState.IDEL ||
                     global.palletize.DischargeTrackState == Seprays.Palletize.DischargeState.DOWN_PCB_OUT_COMPLETE)
                 &&
                 //入料移载处于空闲或置料完成状态
                 (global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE ||
                 global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.IDEL)
                 &&
                 global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_MATERIAL_COMPLETE
                 )
            {

                if (_left)
                {
                    Common.Common.WriteMessage(true, ThisFile, "DischargeByDoubleSuction", 0, leftTransferOutput);
                    _left = false;
                    _DischargeWait = false;
                    ret = global.palletize.PcbaOutTask(global.LPlat.PlatName, 0, turn, ref err);
                    if (!ret)
                    {
                        goto ERR;
                    }
                    //出料通知
                    ret = global.palletize.TransplantOut(ref err);
                    if (!ret)
                    {
                        goto ERR;
                    }
                    global.curOutputPlat = 0;
                    MES.MesHelper.PCBOutCheck(global.curOutputPlat, ref err);
                }
                else if (_right)
                {
                    Common.Common.WriteMessage(true, ThisFile, "DischargeByDoubleSuction", 0, rightTransferOutput);
                    _right = false;
                    _DischargeWait = false;
                    ret = global.palletize.PcbaOutTask(global.RPlat.PlatName, 0, turn, ref err);
                    if (!ret)
                    {
                        goto ERR;
                    }
                    //出料通知
                    ret = global.palletize.TransplantOut(ref err);
                    if (!ret)
                    {
                        goto ERR;
                    }
                    global.curOutputPlat = 1;
                    MES.MesHelper.PCBOutCheck(global.curOutputPlat, ref err);
                }

            }
            return ret;
        ERR:
            global.RunFlag = false;
            if (!global.IsEmerg && !global.isStoping)
            {
                string msg = Common.Common.GetErrDescription(err);
                Common.Common.WriteMessage(false, ThisFile, "DischargeByDoubleSuction", err, msg);
                //global.LCut.ChiefAxisStop(ref err);
                Common.Common.AbnormalExitThread(msg);
            }
            return false;
        }
    }
}
