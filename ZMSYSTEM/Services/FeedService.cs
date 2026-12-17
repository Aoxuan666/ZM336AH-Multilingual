using Seprays.Model.Localization;
using Seprays.Core;
using Seprays.Core.Control;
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
    /// 移载入料轨道任务
    /// </summary>
    public class FeedService
    {
        private const string ThisFile = "FeedService";
        //老化模式时间
        public static DateTime _agingTime = DateTime.Now;
        public static DateTime _currTime = DateTime.Now;

        private static string transferTask => Lang.T("移载任务");
        private static string inputServer => Lang.T("入料轨道服务开启");
        private static string mes32 => Lang.T("切割模块初始化超时，将退出启动服务！");

        /// <summary>
        /// 启动服务
        /// </summary>
        /// <returns></returns>
        public static bool StartService()
        {
            _agingTime = DateTime.Now;
            _currTime = DateTime.Now;

            //入料轨道
            global.FeedTask.CreateTask(transferTask, FeedThread);
            global.FeedTask.StartTask();
            return true;
        }

        /// <summary>
        /// 入料轨道方法
        /// </summary>
        /// <returns></returns>
        public static void FeedThread()
        {
            Common.Common.WriteMessage(true, ThisFile, "FeedThread", (int)SystemErr.Err_None, inputServer);
            bool ret = true;
            int err = 0;
            try
            {
                global.FeedTask.TokenSource.Token.Register(Thread.CurrentThread.Interrupt);
                DateTime time = DateTime.Now;
                //等待切割初始化完成    后续要修改一下
                if(!global.systemParameter.PassMode)
                {
                    for(; ; )
                    {
                        if (!global.RunFlag) return;
                        if(global.LeftCutInit && global.RightCutInit)
                        {
                            break;
                        }
                        if((DateTime.Now - time).TotalMinutes >5 )
                        {
                            Seprays.Core.Control.MessageWindow.ShowDialog(mes32, MessageButton.Yes, MessageLevel.Error);
                            global.RunFlag = false;
                            return;
                        }

                        Thread.Sleep(500);
                    }
                }

                //启动时输出上游入料允许
                global.palletize.FeedAllowance(true,ref err);
                while (global.RunFlag)
                {
                    //双移载模式
                    //这里要加信号处理
                    if(global.systemParameter.KeepFeed)
                    {
                        ret = FeedManageByKeep(ref err);
                        if (!ret)
                        {

                        }
                    }
                    else
                    {
                        ret = FeedManage(ref err);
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
                Common.Common.WriteMessage(false, ThisFile, "FeedThread", (int)SystemErr.Err_SpindlesTask_FAIL, "-->Exception:" + ex.Message);
                //AbnormalExitThread(ex.Message);
            }


            return ;
        }

        /// <summary>
        /// 入料服务
        /// </summary>
        /// <returns></returns>
        public static bool FeedManage(ref int err)
        {
            err = 0;
            bool ret = true;
            bool feed = false;
            if (global.IsPause)
            {
                Thread.Sleep(40);
            }
            else
            {

                ret = global.palletize.FeedSignal(ref feed, ref err);
                if (!ret)
                {
                    MyLog.ErrLog(" ERR:" + err);
                }
                if (feed)
                {
                    if (global.palletize.FeedTrackState == Seprays.Palletize.FeedState.IDEL)
                    {
                        ret = global.palletize.FeedTrackTask(ref err);
                        if (!ret)
                        {
                            //打开入料轨道 防止卡板无法取出
                            string msg = Common.Common.GetErrDescription(err);
                            Common.Common.WriteMessage(false, ThisFile, "FeedTrackTask", err, msg);
                            global.palletize.FeedLeanAgainst(false, ref err);
                            //打开报警
                            Common.Common.LightingControlAndBuzzer(false, false, true, 2, ref err);

                            Common.Common.ExceptionShow("请打开安全门手动拿出入料轨道处产品");
                            Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                            global.FeedAllow = true;
                            ////重新打开上游要料信号
                            //global.palletize.FeedAllowance(true, ref err);
                        }
                    }
                    else
                    {
                        string msg = "入料轨道入口感应到异常信号,请确认是否卡料.如卡料请打开安全门手动拿出!";
                        Common.Common.WriteMessage(false, ThisFile, "FeedTrackTask", err, msg);
                        Common.Common.ExceptionShow(msg);
                        Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                    }
                }


            }
            return true;
        }

        /// <summary>
        /// 入料服务-连续入料模式
        /// </summary>
        /// <returns></returns>
        public static bool FeedManageByKeep(ref int err)
        {
            err = 0;
            bool ret = true;
            bool feed = false;
            if (global.IsPause)
            {
                Thread.Sleep(40);
            }
            else
            {
                //获取入料轨道入料信号
                ret = global.palletize.FeedSignalByKeep(ref feed, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                if (feed)
                {
                    if (global.palletize.FeedTrackState == Seprays.Palletize.FeedState.IDEL)
                    {
                        ret = global.palletize.FeedTrackTaskByKeep(ref err);
                        if (!ret)
                        {
                            //打开入料轨道 防止卡板无法取出
                            string msg = Common.Common.GetErrDescription(err);
                            Common.Common.WriteMessage(false, ThisFile, "FeedTrackTask", err, msg);
                            global.palletize.FeedLeanAgainst(false, ref err);
                            //打开报警
                            Common.Common.LightingControlAndBuzzer(false, false, true, 2, ref err);

                            Common.Common.ExceptionShow(Lang.T("请打开安全门手动拿出入料轨道处产品"));
                            Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                            global.FeedAllow = true;
                            ////重新打开上游要料信号
                            //global.palletize.FeedAllowance(true, ref err);
                        }
                    }
                    else
                    {
                        string msg = Lang.T("入料轨道入口感应到异常信号,请确认是否卡料.如卡料请打开安全门手动拿出!");
                        Common.Common.WriteMessage(false, ThisFile, "FeedTrackTask", err, msg);
                        Common.Common.ExceptionShow(msg);
                        Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                    }
                }


            }
            return true;
        }

    }
}
