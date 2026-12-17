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
    /// 出料轨道服务
    /// </summary>
    public class DischargeService
    {
        private const string ThisFile = "DischargeService";
        private static bool ret = false;

        private static string transferTask => Lang.T("移载任务");
        private static string outServer => Lang.T("出料轨道服务开启");
        //private static System.Timers.Timer‌ IdleTime = new System.Timers.Timer();
        private static bool isIdle = false;
        /// <summary>
        /// 启动服务
        /// </summary>
        /// <returns></returns>
        public static bool StartService()
        {
            //IdleTime.Interval = 300000;
            //IdleTime.Elapsed += new System.Timers.ElapsedEventHandler(IdleTime_Elapsed);
            //IdleTime.AutoReset = false;
            isIdle = false;
            global.DischargeTask.CreateTask(transferTask, DischargeThread);
            global.DischargeTask.StartTask();
            return true;
        }
        //public static void IdleTime_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        //{
        //    int err = 0;
        //    global.motion.Stop(global.systemParameter.iAxisOX, ref err, 2);
        //    isIdle = true;

        //}
        /// <summary>
        /// 出料轨道方法
        /// </summary>
        /// <returns></returns>
        public static void DischargeThread()
        {

            Common.Common.WriteMessage(true, ThisFile, "DischargeThread", (int)SystemErr.Err_None, outServer);
            ret = true;
            int err = 0;
            try
            {
                global.DischargeTask.TokenSource.Token.Register(Thread.CurrentThread.Interrupt);
                while (global.RunFlag)
                {
                    if (global.systemParameter.DischargeType == Seprays.Model.Enum.TrayTran.DischargeTypeEnum.BELT_DISTANCE)
                    {
                        BeltDistance(ref err);
                    }
                    else if (global.systemParameter.DischargeType == Seprays.Model.Enum.TrayTran.DischargeTypeEnum.BELT_END_STOP)
                    {
                        BeltEndStop(ref  err);
                    }
                    else if (global.systemParameter.DischargeType == Seprays.Model.Enum.TrayTran.DischargeTypeEnum.BELT_END_STOP_HAND)
                    {
                        BeltEndStopByHand(ref err);
                    }
                    else if (global.systemParameter.DischargeType == Seprays.Model.Enum.TrayTran.DischargeTypeEnum.BELT_TO_BELT)
                    {
                        BeltExternalSignal(ref err);
                    }
                    else if (global.systemParameter.DischargeType == Seprays.Model.Enum.TrayTran.DischargeTypeEnum.BELT_KEEP_RUN)
                    {
                        BeltKeepRun(ref err);
                    }
                    else if (global.systemParameter.DischargeType == Seprays.Model.Enum.TrayTran.DischargeTypeEnum.Single_Cylinder_Fixture)
                    {
                        SingleCylinderDischarge(ref err);
                    }
                    else if(global.systemParameter.DischargeType == Seprays.Model.Enum.TrayTran.DischargeTypeEnum.TRACK_NG_HANDPICKUP)
                    {
                       BeltMidSignalEndStop(ref err);
  
                    }
                    else if(global.systemParameter.DischargeType == Seprays.Model.Enum.TrayTran.DischargeTypeEnum.EX_FIXTURE)
                    {
                        ExternalFixtures(ref err);
                    }
                    else if (global.systemParameter.DischargeType == Seprays.Model.Enum.TrayTran.DischargeTypeEnum.IN_FIXTURE)
                    {
                        DischargeInPlatform(ref err);
                    }

                    //清料  入料轨道、
                    if (
                         //入料轨道
                         (global.palletize.FeedTrackState == Seprays.Palletize.FeedState.IDEL ||
                         global.palletize.FeedTrackState == Seprays.Palletize.FeedState.PCB_FEED_COMPLETE)
                         &&
                             //左平台 
                             (global.palletize.PlatformOne == Seprays.Palletize.PlatState.IDEL
                            || global.palletize.PlatformOne == Seprays.Palletize.PlatState.PCB_TASK_PLAT_OUT_COMPLETE)
                            &&
                            //右平台
                            (global.palletize.PlatformTwo == Seprays.Palletize.PlatState.PCB_TASK_PLAT_OUT_COMPLETE
                            || global.palletize.PlatformTwo == Seprays.Palletize.PlatState.IDEL)
                            &&
                            //出料轨道
                            (
                            global.palletize.DischargeTrackState == Seprays.Palletize.DischargeState.IDEL ||
                             global.palletize.DischargeTrackState == Seprays.Palletize.DischargeState.DOWN_PCB_OUT_COMPLETE)
                             &&
                             //入料取料任务
                             (global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.IDEL ||
                             global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE)
                             &&
                            //出料任务
                            (global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.IDEL ||
                             global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_OUT_COMPLETE)
                            && global.palletize.PalletizeState == Seprays.Palletize.PalletizeSignalState.PCB_TASK_CLEAN
                        )
                    {
                        ret = global.palletize.CleaningCompleted(ref err);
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
                MyLog.ErrLog(" ERR:" + ex);
                Common.Common.WriteMessage(false, ThisFile, "DischargeThread", (int)SystemErr.Err_SpindlesTask_FAIL, "-->Exception:" + ex.Message);
                //AbnormalExitThread(ex.Message);
            }


            return;
        }

        /// <summary>
        /// 出料模式-内部治具对接外部设备
        /// </summary>
        public static bool DischargeInPlatform(ref int err)
        {
            err = 0;
            bool allow = false;
            bool ret = true;
            //获取下游出料允许信号
            ret = global.palletize.DischargeBeltSignal(ref allow, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            
            //获取下游设备取料完成信号
            if (allow && global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_OUT_COMPLETE &&
                (global.palletize.DischargeTrackState == Seprays.Palletize.DischargeState.IDEL || 
                global.palletize.DischargeTrackState == Seprays.Palletize.DischargeState.DOWN_PCB_OUT_COMPLETE ||
                global.palletize.DischargeTrackState == Seprays.Palletize.DischargeState.DOWN_PCB_OUT_HAVEPROD))
                
            {
                Common.Common.WriteMessage(true, ThisFile, "DischargeInPlatform", (int)SystemErr.Err_None, Lang.T("内部治具对接外部设备-开始出料"));
                ret = global.palletize.DischargePlatOutTask(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                //出料完成通知
                global.palletize.TransplantOut(ref err);
            }

            allow = false;
            //获取下游设备取板完成信号
            ret = global.palletize.MaterialCompletedSignal(ref allow, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //获取下游设备取料完成信号
            if (allow && global.palletize.DischargeTrackState ==  Seprays.Palletize.DischargeState.PCB_OUT_COMPLETE)
            {
                Common.Common.WriteMessage(true, ThisFile, "DischargeInPlatform", (int)SystemErr.Err_None, Lang.T("内部治具对接外部设备-出料完成返回待机位"));
                ret = global.palletize.TransplantPush(true,ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = global.palletize.DischargePlatReturn(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            return true;
        ERR:
            global.RunFlag = false;
            if (!global.IsEmerg && !global.isStoping)
            {
                string msg = Common.Common.GetErrDescription(err);
                Common.Common.WriteMessage(false, ThisFile, "ExternalFixtures", err, msg);
                Common.Common.AbnormalExitThread(msg);
            }
            return false;
        }

        /// <summary>
        /// 出料模式-对接外部治具
        /// </summary>
        public static bool ExternalFixtures(ref int err)
        {
            err = 0;
            bool allow = false;
            bool ret = true;
            //获取下游出料允许信号
            ret = global.palletize.DischargeBeltSignal(ref allow, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            if (allow)
            {
                //关闭推入通知
                ret = global.palletize.TransplantPush(false,ref err );
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else
            {
                //打开推入通知
                ret = global.palletize.TransplantPush(true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
         return true ;
        ERR:
            global.RunFlag = false;
            if (!global.IsEmerg && !global.isStoping)
            {
                string msg = Common.Common.GetErrDescription(err);
                Common.Common.WriteMessage(false, ThisFile, "ExternalFixtures", err, msg);
                Common.Common.AbnormalExitThread(msg);
            }
            return false;
        }
        /// <summary>
        /// 皮带走固定距离
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public static  bool BeltDistance(ref int err)
        {
            err = 0;
            bool allow = false;
            bool ret = true;
            bool stop = false;
            bool inHavePro = false;
            try
            {
                //获取末端信号
                ret = global.palletize.DischargeBeltMidSignal(ref allow, ref err);
                if (!ret)
                {

                }
                inHavePro = global.palletize.OutTrackInCheck(ref err);


                global.motion.IsStop(global.systemParameter.iAxisOX, ref stop, ref err);

                if (allow)
                {
                    //出料皮带处于空闲状态
                    if (global.RunFlag && (global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_OUT_COMPLETE
                        /*|| global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.IDEL*/))
                    {
                        isIdle = false;
                        if (global.palletize.DischargeTrackState != Seprays.Palletize.DischargeState.PCB_OUT)
                        {
                           
                            ret = global.palletize.DischargeTrackTask( ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                    }
                    else if (global.RunFlag && global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_OUT)
                    {
                        isIdle = false;
                     
                        if (!stop)
                        {
                            global.motion.Stop(global.systemParameter.iAxisOX, ref err, 2);
                        }
                    }
                    else if (global.RunFlag && global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.IDEL && global.palletize.DischargeTrackState != Seprays.Palletize.DischargeState.PCB_OUT && global.palletize.FeedTaskState == Seprays.Palletize.PalletizeFeedState.IDEL)

                    {
                        if (stop && !isIdle)
                            ret = global.motion.Move(global.systemParameter.iAxisOX, global.systemParameter.TransportLength_OX * 5, false, ref err);

                        isIdle = true;
                      


                    }
                    else if (global.RunFlag && inHavePro && global.palletize.DischargeTrackState != Seprays.Palletize.DischargeState.PCB_OUT  && global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.IDEL)
                    {
                        if (stop)
                            ret = global.motion.Move(global.systemParameter.iAxisOX, global.systemParameter.TransportLength_OX, false, ref err);

                    }
                    else if (global.Machine.currMachineState == MachineState.STANDBY)
                    {
                        isIdle = false;
                        Common.Common.WriteMessage(false, ThisFile, "机台状态", 0, Lang.T("机台空闲状态") /*+ isIdle.ToString() + IdleTime.Enabled.ToString()*/);
                        global.motion.Stop(global.systemParameter.iAxisOX, ref err, 2);

                    }
                }
                else
                {

                  
                    isIdle = false;
                    if (!stop)
                    {
                        global.motion.Stop(global.systemParameter.iAxisOX, ref err, 2);
                    }
                }

                return ret;
            }
            catch
            {
                goto ERR;

            }
        ERR:
            //IdleTime.Stop();
            isIdle = false;
            global.RunFlag = false;
            if (!global.IsEmerg && !global.isStoping)
            {
                string msg = Common.Common.GetErrDescription(err);
                Common.Common.WriteMessage(false, ThisFile, "BeltDistance", err, msg);
                //global.LCut.ChiefAxisStop(ref err);
                Common.Common.AbnormalExitThread(msg);
            }
            return false;
        }



        /// <summary>
        /// 出料模式-皮带中间有防呆感应器，出料感应器位
        /// </summary>
        public static bool BeltMidSignalEndStop(ref int err)
        {
            err = 0;
            bool allow = false;
            bool ret = true;
            bool stop = false;
            bool inHavePro = false;
            //int i = 0;
            try
            {
                //获取末端信号
                ret = global.palletize.DischargeBeltMidSignal(ref allow, ref err);
                if (!ret)
                {

                }
                inHavePro= global.palletize.OutTrackInCheck( ref err);


                global.motion.IsStop(global.systemParameter.iAxisOX, ref stop, ref err);

                if (allow)
                {
                    //出料皮带处于空闲状态
                    if (global.RunFlag && (global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_OUT_COMPLETE
                        /*|| global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.IDEL*/))
                    {
                        isIdle = false;
                        //IdleTime.Stop();
                        //移载出料任务不在出料中状态
                        if (global.palletize.DischargeTrackState != Seprays.Palletize.DischargeState.PCB_OUT)
                        {
                            //会报警
                            ret = global.palletize.BeltMiddleSignal(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                    }
                    else if (global.RunFlag && global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_OUT)
                    {
                        isIdle = false;
                        //IdleTime.Stop();
                        if (!stop)
                        {
                            global.motion.Stop(global.systemParameter.iAxisOX, ref err, 2);
                        }
                    }
                    else if(global.RunFlag && global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.IDEL && global.palletize.DischargeTrackState != Seprays.Palletize.DischargeState.PCB_OUT)

                    {
                        if(stop &&!isIdle)
                        ret = global. motion.Move(global.systemParameter.iAxisOX, global.systemParameter.TransportLength_OX*5, false, ref err);

                       isIdle = true;
                        //if (!IdleTime.Enabled && !isIdle)
                        //    {
                        //    Common.Common.WriteMessage(false, ThisFile, "机台状态", 0, Lang.T("机台空闲状态") + isIdle.ToString() + IdleTime.Enabled.ToString());
                        //    //Common.Common.WriteMessage(false, ThisFile, "机台状态", 0, "IDLE状态");
                        //    IdleTime.Start();
                        //        Thread.Sleep(50);
                        //        ret = global.motion.Move(global.systemParameter.iAxisOX, 20000, false, ref err);
                             
                        //       // global.motion.Stop(global.systemParameter.iAxisOX, ref err, 2);
                               


                        //    }

                            //global.motion.Stop(global.systemParameter.iAxisOX, ref err,2);
                           
                        
                    }
                    else if(global.RunFlag && inHavePro && global.palletize.DischargeTrackState != Seprays.Palletize.DischargeState.PCB_OUT)
                    {
                        if (stop)
                            ret = global.motion.Move(global.systemParameter.iAxisOX, global.systemParameter.TransportLength_OX , false, ref err);

                    }
                    else if(global.Machine.currMachineState == MachineState.STANDBY)
                    {
                        isIdle = false;
                        Common.Common.WriteMessage(false, ThisFile, "机台状态", 0, Lang.T("机台空闲状态") /*+ isIdle.ToString() + IdleTime.Enabled.ToString()*/);
                        global.motion.Stop(global.systemParameter.iAxisOX, ref err, 2);

                    }
                }
                else
                {

                    //IdleTime.Stop();
                    isIdle = false;
                    if (!stop)
                    {
                        global.motion.Stop(global.systemParameter.iAxisOX, ref err, 2);
                    }
                }

                return ret;
            }
            catch
            {
                goto ERR;

            }
            ERR:
            //IdleTime.Stop();
            isIdle = false;
            global.RunFlag = false;
            if (!global.IsEmerg && !global.isStoping)
            {
                string msg = Common.Common.GetErrDescription(err);
                Common.Common.WriteMessage(false, ThisFile, "BeltMidSignalEndStop", err, msg);
                //global.LCut.ChiefAxisStop(ref err);
                Common.Common.AbnormalExitThread(msg);
            }
            return false;
        }

        /// <summary>
        /// 出料模式-皮带对接外部信号
        /// </summary>
        public static void BeltExternalSignal(ref int err)
        {
            err = 0;
            bool allow = false;
            bool ret = true;
            bool stop = false;
            //获取下游出料允许信号
            ret = global.palletize.DischargeBeltSignal(ref allow, ref err);
            if (!ret)
            {

            }
            global.motion.IsStop(global.systemParameter.iAxisOX, ref stop, ref err);
            if (allow)
            {
                //放料完成、皮带出料任务未开启
                if (global.RunFlag && global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_OUT_COMPLETE) //移载任务状态
                {
                    //出料任务
                    global.palletize.BeltExternalSignal(ref err);
                }
                else if (global.RunFlag && global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_OUT)
                {
                    if (!stop)
                    {
                        global.motion.Stop(global.systemParameter.iAxisOX, ref err, 2);
                    }
                }
                else
                {
                    if (stop && global.palletize.DischargeTaskState != Seprays.Palletize.PalletizeDischargeState.PCB_TASK_OUT)
                    {
                        global.motion.Move(global.systemParameter.iAxisOX, 2000000, false, ref err);
                    }
                }
            }
            else
            {
                if (!stop)
                {
                    global.motion.Stop(global.systemParameter.iAxisOX, ref err, 2);
                }
            }
        }


        /// <summary>
        /// 出料模式-运行到末端停止
        /// </summary>
        public static bool BeltEndStop(ref int err)
        {
            err = 0;
            bool allow = false;
            bool ret = true;
            //获取下游出料允许信号
            ret = global.palletize.DischargeBeltSignal(ref allow, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            if (global.RunFlag && global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_OUT_COMPLETE
                           && 
                           (global.palletize.DischargeTrackState == Seprays.Palletize.DischargeState.IDEL ||
                           global.palletize.DischargeTrackState == Seprays.Palletize.DischargeState.DOWN_PCB_OUT_COMPLETE ||
                global.palletize.DischargeTrackState == Seprays.Palletize.DischargeState.DOWN_PCB_OUT_HAVEPROD))
                
            {
                //皮带输送任务 内部皮带动作对接移载 遇到出口感应器触发会停止皮带输送
                ret = global.palletize.DischargeTrackTask(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            if(global.RunFlag && allow  && global.palletize.DischargeTrackState == Seprays.Palletize.DischargeState.PCB_OUT_COMPLETE)
            {
                //皮带输送任务 内部皮带动作对接移载 遇到出口感应器触发会停止皮带输送
                ret = global.palletize.DischargeTrackOutTask(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            return ret;
        ERR:
            global.RunFlag = false;
            if (!global.IsEmerg && !global.isStoping)
            {
                string msg = Common.Common.GetErrDescription(err);
                Common.Common.WriteMessage(false, ThisFile, "BeltEndStop", err, msg);
                //global.LCut.ChiefAxisStop(ref err);
                Common.Common.AbnormalExitThread(msg);
            }
            return false;
        }


        /// <summary>
        /// 出料模式-运行到末端停止
        /// </summary>
        public static bool BeltEndStopByHand(ref int err)
        {
            err = 0;
            bool allow = false;
            bool ret = true;
            ////获取皮带出料允许信号
            //ret = global.palletize.DischargeSignal(ref allow, ref err);
            //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            if (global.RunFlag && global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_OUT_COMPLETE
                           &&
                           (global.palletize.DischargeTrackState == Seprays.Palletize.DischargeState.IDEL ||
                           global.palletize.DischargeTrackState == Seprays.Palletize.DischargeState.DOWN_PCB_OUT_COMPLETE ||
                global.palletize.DischargeTrackState == Seprays.Palletize.DischargeState.DOWN_PCB_OUT_HAVEPROD))
                
            {
                //皮带输送任务 内部皮带动作对接移载 遇到出口感应器触发会停止皮带输送
                ret = global.palletize.DischargeTrackTask(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            ret = global.palletize.DischargeSignal(ref allow, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            if (global.RunFlag && allow && global.palletize.DischargeTrackState == Seprays.Palletize.DischargeState.PCB_OUT_COMPLETE)
            {
                //皮带输送任务 走完剩余距离 检测有料报警
                Thread.Sleep(2000);
                ret = global.palletize.DischargeTrackOutByHand(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }

            return ret;
        ERR:
            global.RunFlag = false;
            if (!global.IsEmerg && !global.isStoping)
            {
                string msg = Common.Common.GetErrDescription(err);
                Common.Common.WriteMessage(false, ThisFile, "BeltEndStop", err, msg);
                //global.LCut.ChiefAxisStop(ref err);
                Common.Common.AbnormalExitThread(msg);
            }
            return false;
        }

        /// <summary>
        /// 出料模式-皮带一直运行
        /// </summary>
        public static void BeltKeepRun(ref int err)
        {
            err = 0;
            bool stop = false;

            global.motion.IsStop(global.systemParameter.iAxisOX, ref stop, ref err);
            //放料完成、皮带出料任务未开启
            if (global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_OUT_COMPLETE) //移载任务状态
            {
                //出料任务
                global.palletize.BeltKeepRun(ref err);
            }
            else if (global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_OUT)
            {
                if (!stop)
                {
                    global.motion.Stop(global.systemParameter.iAxisOX, ref err, 2);
                }
            }
            else
            {
                if (stop && global.palletize.DischargeTaskState != Seprays.Palletize.PalletizeDischargeState.PCB_TASK_OUT)
                {
                    global.motion.Move(global.systemParameter.iAxisOX, global.systemParameter.TransportLength_OX, false, ref err);
                }
            }
        }

        /// <summary>
        /// 单气缸出料
        /// </summary>
        public static void SingleCylinderDischarge(ref int err)
        {
            err = 0;
            bool allow = false;
            //获取出料允许信号
            global.palletize.DischargeBeltSignal(ref allow,ref err);

            //放料完成、皮带出料任务未开启
            if (allow && global.palletize.DischargeTaskState == Seprays.Palletize.PalletizeDischargeState.PCB_TASK_OUT_COMPLETE ) //移载任务状态
            {
                //出料任务
                ret = global.palletize.SingleCylinderDischarge(ref err);
                if(!ret )
                {

                }
                //出料完成通知
                global.palletize.TransplantOut(ref err);
            }
            global.palletize.MaterialCompletedSignal(ref allow, ref err);
            //取料完成 缩回气缸 出料完成
            if (allow && global.palletize.DischargeTrackState == Seprays.Palletize.DischargeState.PCB_OUT_COMPLETE) 
            {
                //出料任务
                ret = global.palletize.SingleCylinderRetract(ref err);
                if (!ret)
                {

                }
            }

        }
    }
}
