using Seprays.Core;
using Seprays.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ZMSYSTEM.Services
{
    /// <summary>
    /// 老化服务
    /// </summary>
    public class AgingService
    {
        private const string ThisFile = "AgingService";

        private static DateTime _leftTime = DateTime.Now;
        private static DateTime _rightTime = DateTime.Now;
        private static bool _leftTest = false;
        private static bool _rightTest = false;
        private static DateTime _angingTime = DateTime.Now;

        public static bool StartService()
        {
            _leftTime = DateTime.Now;
            _angingTime = DateTime.Now;
            _rightTime = DateTime.Now;
            _leftTest = false;
            _rightTest = false;
            global.AgingTask.CreateTask("Aging Service", AgingThread);
            global.AgingTask.StartTask();
            return true;
        }

        /// <summary>
        /// 主轴管理
        /// </summary>
        public static void AgingThread()
        {
            int err = 0;
            Common.Common.WriteMessage(true, ThisFile, "AgingThread", (int)SystemErr.Err_None,"Aging Service Run");
            try
            {
                global.AgingTask.TokenSource.Token.Register(Thread.CurrentThread.Interrupt);
                while (global.RunFlag)
                {
                    //双主轴模式
                    if (global.systemParameter.ManualMode)
                    {
                        if (global.IsDoubleSpindles)
                        {
                            AgingByOffline();
                        }
                        else
                        {
                            AgingBySingleOffline();
                        }
                    }
                    else
                    {
                        if( (DateTime.Now - _angingTime).Milliseconds >5 && global.palletize.PalletizeState != Seprays.Palletize.PalletizeSignalState.PCB_TASK_CLEAN)
                        {
                            //切割初始化完成
                            if (global.palletize.FeedTrackState == Seprays.Palletize.FeedState.IDEL && global.LeftCutInit && global.RightCutInit)
                            {
                                global.palletize.FeedTrackTask(ref err);
                                _angingTime = DateTime.Now;
                            }
                        }
                    }
                    Thread.Sleep(500);
                }
                return;
            }
            catch (ThreadInterruptedException e)
            {
                //Thread.CurrentThread.Interrupt();
                MyLog.ErrLog(" ERR:" + e);
            }
            catch (Exception ex)
            {
                Common.Common.WriteMessage(false, ThisFile, "AgingThread", (int)SystemErr.Err_SpindlesTask_FAIL, "-->Exception:" + ex.Message);
            }

        }
        /// <summary>
        /// 离线模式老化
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public static void AgingByOffline()
        {
            if( global.LCut!=null && global.LCut.CutState  == Seprays.Cutting.Interface.CutTaskState.IDEL)
            {
                if((DateTime.Now-_leftTime).TotalSeconds>=2 && global.LPlat.CurrPlatPos == Seprays.Platform.PlatPos.SafePos && !_leftTest)
                {
                    _leftTest = true;
                    global.LPlat.PlatBtnEvent(true);
                }
            }

            if (global.RPlat !=null && global.RCut != null && global.RCut.CutState == Seprays.Cutting.Interface.CutTaskState.IDEL)
            {
                if ((DateTime.Now - _rightTime).TotalSeconds >= 10 && global.RPlat.CurrPlatPos == Seprays.Platform.PlatPos.SafePos && !_rightTest)
                {
                    _rightTest = true;
                    global.RPlat.PlatBtnEvent(true);
                }
            }

        }

        /// <summary>
        /// 离线模式老化
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public static void AgingBySingleOffline()
        {
            if (global.LCut != null && global.LCut.CutState == Seprays.Cutting.Interface.CutTaskState.IDEL)
            {
                if ((DateTime.Now - _leftTime).TotalSeconds >= 2 && global.LPlat.CurrPlatPos == Seprays.Platform.PlatPos.SafePos && !_leftTest)
                {
                    _leftTest = true;
                    global.LPlat.PlatBtnEvent(true);
                }
            }

            if (global.RPlat != null && global.RCut != null && global.RCut.CutState == Seprays.Cutting.Interface.CutTaskState.IDEL)
            {
                if ((DateTime.Now - _rightTime).TotalSeconds >= 2 && global.RPlat.CurrPlatPos == Seprays.Platform.PlatPos.SafePos && !_rightTest
                    && global.LCut.CutState == Seprays.Cutting.Interface.CutTaskState.RUN)
                {
                    _rightTest = true;
                    global.RPlat.PlatBtnEvent(true);
                }
            }

        }


        /// <summary>
        /// 更新老化状态
        /// </summary>
        /// <param name="index"></param>
        public static void UpdateAgingState (int index)
        {
            if(index ==1)
            {
                _leftTest = false;
                _leftTime = DateTime.Now;
            }
            else if ( index ==2)
            {
                _rightTest = false;
                _rightTime = DateTime.Now;
            }
        }
    }
}
