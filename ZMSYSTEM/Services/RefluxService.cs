using Seprays.Model.Localization;
using Seprays.Core;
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
    ///下层轨道回流任务
    /// </summary>
    public class RefluxService
    {
        private const string ThisFile = "RefluxService";
        private static string transferTask => Lang.T("移载任务");
        private static string lowLevelServer => Lang.T("下层轨道回流服务开启");

        /// <summary>
        /// 启动服务
        /// </summary>
        /// <returns></returns>
        public static bool StartService()
        {
            //入料轨道
            global.RefluxTask.CreateTask(transferTask, RefluxThread);
            global.RefluxTask.StartTask();
            return true;
        }
        /// <summary>
        /// 下层轨道回流方法
        /// </summary>
        /// <returns></returns>
        public static void RefluxThread()
        {

            Common.Common.WriteMessage(true, ThisFile, "RefluxThread", (int)SystemErr.Err_None, lowLevelServer);
            bool ret = true;
            int err = 0;
            bool feed = false;
            bool outSig = false;
            bool allow = false;
            try
            {
                global.RefluxTask.TokenSource.Token.Register(Thread.CurrentThread.Interrupt);
                DateTime time = DateTime.Now;
                //启动时输出上游入料允许 要加判定
                global.palletize.RefluxOutSignal(ref outSig, ref err);
                if (!outSig)
                {
                    global.palletize.RefluxAllowance(true, ref err);
                }
                global.palletize.SwitchBlockCylinder(true, ref err);
                while (global.RunFlag)
                {
                    //读取入料信号
                    ret = global.palletize.RefluxFeedSignal(ref feed, ref err);
                    if (!ret)
                    {

                    }
                    if (feed && global.palletize.RefluxTrackState == Seprays.Palletize.RefluxState.IDEL)
                    {
                        ret = global.palletize.RefluxInTask(ref err);
                        if (!ret)
                        {

                        }
                    }
                    //else
                    //{
                    //    global.palletize.RefluxAllowance(true, ref err);
                    //}

                    ret = global.palletize.RefluxDischargeSignal(ref allow, ref err);
                    if (!ret)
                    {

                    }
                    ret = global.palletize.RefluxOutSignal(ref outSig, ref err);
                    if (!ret)
                    {

                    }
                    if (allow && outSig && (global.palletize.RefluxTrackState == Seprays.Palletize.RefluxState.FIXTURE_FEED_COMPLETE
                        || global.palletize.RefluxTrackState == Seprays.Palletize.RefluxState.IDEL))
                    {
                        ret = global.palletize.RefluxOutTask(ref err);
                        if (!ret)
                        {

                        }
                        global.palletize.RefluxAllowance(true, ref err);
                    }

                    //ret = global.palletize.RefluxOutSignal(ref outSig, ref err);
                    //if (!ret)
                    //{

                    //}
                    //ret = global.palletize.RefluxFeedSignal(ref feed, ref err);
                    //if (!ret)
                    //{

                    //}

                    //if (!outSig && !feed)
                    //{
                    //    global.palletize.SwitchBlockCylinder(true, ref err);
                    //    //global.palletize.SwitchInCylinder(true, ref err);
                    //    global.motion.Stop(global.systemParameter.iAxisRF, ref err, 2);
                    //    global.motion.SetPosition(global.systemParameter.iAxisRF, 0, ref err);
                    //    ret = global.motion.Move(global.systemParameter.iAxisRF, global.systemParameter.RFTransportLengt, false, ref err);
                    //    if (!ret)
                    //    {

                    //    }
                    //    ret = global.motion.WaitAxis(global.systemParameter.iAxisRF, ref err);
                    //    if (!ret)
                    //    {

                    //    }
                    //    ret = global.palletize.RefluxOutSignal(ref outSig, ref err);
                    //    if (!ret)
                    //    {

                    //    }
                    //    //global.palletize.SwitchInCylinder(false, ref err);
                    //    if (outSig)
                    //    {
                    //        global.palletize.RefluxAllowance(false, ref err);
                    //    }
                    //    else
                    //    {
                    //        //global.palletize.RefluxAllowance(true, ref err);
                    //    }
                    //}

                    Thread.Sleep(40);
                }

            }
            catch (ThreadInterruptedException e)
            {
                MyLog.ErrLog(" ERR:" + e);
            }
            catch (Exception ex)
            {
                Common.Common.WriteMessage(false, ThisFile, "FeedThread", (int)SystemErr.Err_SpindlesTask_FAIL, "-->Exception:" + ex.Message);
            }


            return;
        }
    }
}
