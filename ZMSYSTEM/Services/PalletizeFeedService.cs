using Seprays.Model.Localization;
using Seprays.Core;
using Seprays.Core.ThreadManage;
using Seprays.Cutting.Interface;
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
    public class PalletizeFeedService
    {
        private const string ThisFile = "PalletizeFeedService";
        //入料口位置
        //private static bool _inPosIn = false;
        private static string transferTask => Lang.T("移载任务");
        private static string transInputServer => Lang.T("移载入料服务开启");
        private static string transferInputGet => Lang.T("移载入料取料");
        private static string transferLeftSet => Lang.T("移载左平台置料");
        private static string transferRightSet => Lang.T("移载右平台置料");

        /// <summary>
        /// 启动服务
        /// </summary>
        /// <returns></returns>
        public static bool StartService()
        {
            //_inPosIn = false;
            global.PalletizeFeedTask.CreateTask(transferTask, PalletizeFeedThread);
            global.PalletizeFeedTask.StartTask();
            return true;
        }
        /// <summary>
        /// 入料任务
        /// </summary>
        /// <returns></returns>
        public static void PalletizeFeedThread()
        {
            Common.Common.WriteMessage(true, ThisFile, "PalletizeFeedThread", (int)SystemErr.Err_None, transInputServer);
            bool ret = true;
            int err = 0;

            try
            {
                global.PalletizeFeedTask.TokenSource.Token.Register(Thread.CurrentThread.Interrupt);
                while (global.RunFlag)
                {

                    if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Palletize)
                    {
                        //340系列双移载模式
                        ret = FeedManageByDoublePalletize(ref err);
                        if (!ret)
                        {

                        }
                    }
                    else if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                    {
                        //336系列单吸嘴架
                        ret = FeedManageBySingleSuction(ref err);
                        if (!ret)
                        {

                        }
                    }
                    else if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
                    {
                        //360系列双吸嘴架
                        ret = FeedManageByDoubleSuction(ref err);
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
                Common.Common.WriteMessage(false, ThisFile, "PalletizeFeedThread", (int)SystemErr.Err_SpindlesTask_FAIL, "-->Exception:" + ex.Message);
                //AbnormalExitThread(ex.Message);
            }


            return;
        }
        /// <summary>
        /// 双移载入料任务
        /// </summary>
        /// <returns></returns>
        public static bool FeedManageByDoublePalletize(ref int err)
        {
            err = 0;
            bool ret = true;
            bool turn = false;

            //入料取料任务
            //入料移载任务处于 取料完成、入料空闲 状态，入料轨道任务处于 入料完成
            if ((global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.IDEL ||
                global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE)
                && global.palletize.FeedTrackState == Seprays.Palletize.FeedState.PCB_FEED_COMPLETE)
            {
                ret = global.palletize.PcbaInTask(0, ref turn, ref err);
            }

            //入料置料任务
            //
            if (global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.PCB_TASK_IN_COMPLETE)
            {
                //第一平台置料 通知出料移栽避让
                if (!global.systemParameter.EnableLeftPlatform && (global.palletize.PlatformOne == Seprays.Palletize.PlatState.IDEL || global.palletize.PlatformOne == Seprays.Palletize.PlatState.PCB_TASK_PLAT_OUT_COMPLETE))
                {
                    //移载避让逻辑判定

                    ret = global.palletize.MaterialTask(global.LPlat.PlatName, turn, ref err);

                }
                //第二平台置料 通知出料移栽避让
                else if ((global.palletize.PlatformTwo == Seprays.Palletize.PlatState.IDEL || global.palletize.PlatformTwo == Seprays.Palletize.PlatState.PCB_TASK_PLAT_OUT_COMPLETE) &&
                    global.palletize.DischargeTaskState != Seprays.Palletize.PalletizeDischargeState.PCB_TASK_MATERIAL && !global.systemParameter.EnableRightPlatform)
                {
                    //移载避让逻辑判定 还是要同通知避让 待确认

                    ret = global.palletize.MaterialTask(global.RPlat.PlatName, turn, ref err);
                }

            }
            return ret;
        }

        /// <summary>
        ///336系列单吸嘴架逻辑
        /// </summary>
        /// <returns></returns>
        public static bool FeedManageBySingleSuction(ref int err)
        {
            err = 0;
            bool ret = true;
            bool turn = false;

            //入料取料任务
            /*
             * 入料轨道状态 入料完成
             * 入料移载状态 空闲、入料置料完成
             * 平台状态 空闲、出料取料完成
             * 出料移载状态 空闲、出料完成
             */
            if (
               global.palletize.State != Seprays.Core.TaskState.WORK &&
                //入料轨道状态
                global.palletize.FeedTrackState == Seprays.Palletize.FeedState.PCB_FEED_COMPLETE &&
                //入料移载状态
                (global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.IDEL ||
                global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE) &&
                //平台状态
                (
                    (!global.systemParameter.EnableLeftPlatform &&
                    (global.palletize.PlatformOne == Seprays.Palletize.PlatState.IDEL
                    || global.palletize.PlatformOne == Seprays.Palletize.PlatState.PCB_TASK_PLAT_OUT_COMPLETE
                    ))
                    ||
                    (!global.systemParameter.EnableRightPlatform &&
                    (global.palletize.PlatformTwo == Seprays.Palletize.PlatState.IDEL
                    || global.palletize.PlatformTwo == Seprays.Palletize.PlatState.PCB_TASK_PLAT_OUT_COMPLETE)
                    )
                )
                &&
                //出料移载状态
                (global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.IDEL
                || global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_OUT_COMPLETE)
                )
            {
                if (global.systemParameter.PlatAvoid && !global.systemParameter.ManualMode)
                {
                    if (!global.systemParameter.EnableLeftPlatform)
                    {
                        //Common.Common.WriteMessage(true, ThisFile, "FeedManageByDoubleSuction", 0, "移栽规避流程启动");
                        if (global.LCut.CutState == CutTaskState.BEFORERUN)
                        {
                            //添加动作规避 扫码，测高时不取料
                            //Common.Common.WriteMessage(true, ThisFile, "FeedManageByDoubleSuction", 0, "扫码测高状态取料规避");
                            return true;
                        }
                        if (global.LPlat.IsClose() && global.LPlat.IsUp())
                        {
                            //Common.Common.WriteMessage(true, ThisFile, "FeedManageByDoubleSuction", 0, "盖板关闭且上升状态取料规避");
                            return true;
                        }
                        if (global.LPlat.IsUp() && global.LCut.CutState != CutTaskState.COMPLETED && global.palletize.PlatformOne == Seprays.Palletize.PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE)
                        {
                            //Common.Common.WriteMessage(true, ThisFile, "FeedManageByDoubleSuction", 0, "非切割完成且盖板处于上升状态取料规避");
                            return true;
                        }
                    }
                }

                Common.Common.WriteMessage(true, ThisFile, "FeedManageBySingleSuction", 0, transferInputGet);
                ret = global.palletize.PcbaInTask(0, ref turn, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            //入料置料任务
            if (global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.PCB_TASK_IN_COMPLETE && !global.IsChangeing
               && !global.systemParameter.PassMode)
            {
                //第一平台置料 通知出料移栽避让
                if (!global.systemParameter.EnableLeftPlatform
                    && (global.palletize.PlatformOne == Seprays.Palletize.PlatState.IDEL ||
                    global.palletize.PlatformOne == Seprays.Palletize.PlatState.PCB_TASK_PLAT_OUT_COMPLETE)
                    && global.palletize.State != Seprays.Core.TaskState.WORK)
                {
                    Common.Common.WriteMessage(true, ThisFile, "FeedManageBySingleSuction", 0, transferLeftSet);
                    ret = global.palletize.MaterialTask(global.LPlat.PlatName, turn, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    if (!global.systemParameter.EnableRightPlatform)
                    {
                        if (global.palletize.PlatformTwo == Seprays.Palletize.PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE && !global.IsChangeing)
                        {
                            Common.Common.WriteMessage(true, ThisFile, "FeedManageBySingleSuction", 0, Lang.T("移动到右平台出料等待"));
                            global.palletize.MoveToRightPlatformOut(0, ref err, true);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        else if ((global.palletize.PlatformTwo == Seprays.Palletize.PlatState.IDEL ||
                            global.palletize.PlatformTwo == Seprays.Palletize.PlatState.PCB_TASK_PLAT_OUT_COMPLETE) && !global.IsChangeing)
                        {
                            Common.Common.WriteMessage(true, ThisFile, "FeedManageBySingleSuction", 0, Lang.T("移动到入料处等待"));
                            global.palletize.MoveToPcbaIn(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                    }
                }
                //第二平台置料 通知出料移栽避让
                else if (!global.systemParameter.EnableRightPlatform && (global.palletize.PlatformTwo == Seprays.Palletize.PlatState.IDEL || global.palletize.PlatformTwo == Seprays.Palletize.PlatState.PCB_TASK_PLAT_OUT_COMPLETE)
                    && global.palletize.State != Seprays.Core.TaskState.WORK && !global.IsChangeing)
                {
                    Common.Common.WriteMessage(true, ThisFile, "FeedManageBySingleSuction", 0, transferRightSet);
                    ret = global.palletize.MaterialTask(global.RPlat.PlatName, turn, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    if (!global.systemParameter.EnableLeftPlatform)
                    {
                        if (global.palletize.PlatformOne == Seprays.Palletize.PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE)
                        {
                            Common.Common.WriteMessage(true, ThisFile, "FeedManageBySingleSuction", 0, Lang.T("移动到左平台出料等待"));
                            global.palletize.MoveToLeftPlatformOut(0, ref err, true);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        else if (global.palletize.PlatformOne == Seprays.Palletize.PlatState.IDEL ||
                            global.palletize.PlatformOne == Seprays.Palletize.PlatState.PCB_TASK_PLAT_OUT_COMPLETE)
                        {
                            Common.Common.WriteMessage(true, ThisFile, "FeedManageBySingleSuction", 0, Lang.T("移动到入料处等待"));
                            global.palletize.MoveToPcbaIn(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                    }
                }
            }
            return ret;
        ERR:
            global.RunFlag = false;
            if (!global.IsEmerg && !global.isStoping)
            {
                string msg = Common.Common.GetErrDescription(err);
                Common.Common.WriteMessage(false, ThisFile, "FeedManageBySingleSuction", err, msg);
                //global.LCut.ChiefAxisStop(ref err);
                Common.Common.AbnormalExitThread(msg);
            }
            return false;
        }

        /// <summary>
        ///360系列双吸嘴架逻辑
        /// </summary>
        /// <returns></returns>
        public static bool FeedManageByDoubleSuction(ref int err)
        {
            err = 0;
            bool ret = true;
            bool turn = false;

            //入料取料任务
            /*
             * 入料轨道状态 入料完成
             * 入料移载状态 空闲、入料置料完成
             * 平台状态 空闲、出料取料完成
             * 出料移载状态 空闲、出料完成
             */

            if (
               global.palletize.State != Seprays.Core.TaskState.WORK
               && global.RunFlag &&
                //入料轨道状态
                global.palletize.FeedTrackState == Seprays.Palletize.FeedState.PCB_FEED_COMPLETE &&
                //入料移载状态
                (global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.IDEL ||
                global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE) &&
                //出料移载状态
                (global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.IDEL ||
                global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_OUT_COMPLETE)
                )
            {
                if (global.systemParameter.PlatAvoid && !global.systemParameter.ManualMode)
                {
                    if (!global.systemParameter.EnableLeftPlatform)
                    {
                        //Common.Common.WriteMessage(true, ThisFile, "FeedManageByDoubleSuction", 0, "移栽规避流程启动");
                        if (global.LCut.CutState == CutTaskState.BEFORERUN)
                        {
                            //添加动作规避 扫码，测高时不取料
                            //Common.Common.WriteMessage(true, ThisFile, "FeedManageByDoubleSuction", 0, "扫码测高状态取料规避");
                            return true;
                        }
                        if (global.LPlat.IsClose() && global.LPlat.IsUp())
                        {
                            //Common.Common.WriteMessage(true, ThisFile, "FeedManageByDoubleSuction", 0, "盖板关闭且上升状态取料规避");
                            return true;
                        }
                        if (global.LPlat.IsUp() && global.LCut.CutState != CutTaskState.COMPLETED && global.palletize.PlatformOne == Seprays.Palletize.PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE)
                        {
                            //Common.Common.WriteMessage(true, ThisFile, "FeedManageByDoubleSuction", 0, "非切割完成且盖板处于上升状态取料规避");
                            return true;
                        }
                    }
                }

                Common.Common.WriteMessage(true, ThisFile, "FeedManageByDoubleSuction", 0, transferInputGet);
                ret = global.palletize.PcbaInTask(0, ref turn, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            /* 入料置料任务
             * 入料移载 入料取料完成
             * 平台处于空闲 或者出料取料完成
             * 出料移载 空闲 出料取料完成 出料完成
             */
            if (global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.PCB_TASK_IN_COMPLETE
                && (global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.IDEL ||
                global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_OUT_COMPLETE ||
                global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_MATERIAL_COMPLETE)
                && !global.IsChangeing && global.RunFlag
                )
            {
                //第一平台置料 通知出料移栽避让
                if (!global.systemParameter.EnableLeftPlatform && global.RunFlag &&
                    (global.palletize.PlatformOne == Seprays.Palletize.PlatState.IDEL ||
                    global.palletize.PlatformOne == Seprays.Palletize.PlatState.PCB_TASK_PLAT_OUT_COMPLETE)
                    && global.palletize.State != Seprays.Core.TaskState.WORK && !global.IsChangeing)
                {
                    //_inPosIn = false;
                    Common.Common.WriteMessage(true, ThisFile, "FeedManageByDoubleSuction", 0, transferLeftSet);
                    ret = global.palletize.MaterialTask(global.LPlat.PlatName, turn, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                }
                //第二平台置料 通知出料移栽避让
                else if (global.RPlat != null && !global.systemParameter.EnableRightPlatform && global.RunFlag &&
                    (global.palletize.PlatformTwo == Seprays.Palletize.PlatState.IDEL ||
                    global.palletize.PlatformTwo == Seprays.Palletize.PlatState.PCB_TASK_PLAT_OUT_COMPLETE)
                    && global.palletize.State != Seprays.Core.TaskState.WORK && !global.IsChangeing)
                {
                    //_inPosIn = false;
                    Common.Common.WriteMessage(true, ThisFile, "FeedManageByDoubleSuction", 0, transferRightSet);
                    ret = global.palletize.MaterialTask(global.RPlat.PlatName, turn, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                }
            }
            return ret;
        ERR:
            global.RunFlag = false;
            if (!global.IsEmerg && !global.isStoping)
            {
                string msg = Common.Common.GetErrDescription(err);
                Common.Common.WriteMessage(false, ThisFile, "FeedManageByDoubleSuction", err, msg);
                //global.LCut.ChiefAxisStop(ref err);
                Common.Common.AbnormalExitThread(msg);
            }
            return false;
        }
    }
}