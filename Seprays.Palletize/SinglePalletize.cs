using Seprays.Model.Localization;
using Seprays.Core;
using Seprays.Core.Control;
using Seprays.Core.Log;
using Seprays.Model;
using Seprays.Model.Enum;
using Seprays.Motion;
using Seprays.Platform;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Seprays.Palletize
{
    /// <summary>
    /// 单吸嘴架摆盘
    /// </summary>
    public class SinglePalletize : PalletizeBase
    {
        private List<(string, string)> dl = new List<(string, string)>();
        protected override void OnLightingControlAndBuzzerAction(bool y, bool g, bool r, int b)
        {
            base.OnLightingControlAndBuzzerAction(y, g, r, b);
        }

        /// <summary>
        /// 置料动作
        /// </summary>
        /// <param name="index"></param>
        /// <param name="coords"></param>
        /// <param name="turn"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        protected override bool MaterialPlacement(int index, List<CoordSystem> coords, bool turn, ref int err)
        {
            /*            var dl = new List<(string, string)>
                        {
                            ("MaterialPlacement","Start"),
                            ("index",index.ToString()),
                            ("coords",coords.ToString()),
                        };
                        DebugLog.AddLogger(dl, Level.Start);*/

            int PositionPlateDetectionCnt = 3;// 置板侦侧失败次数
            string index_coords = $"index:{index.ToString()},coords:{coords.ToString()}";
            dl.Clear();
            dl.Add(("MaterialPlacement Start index,coords", index_coords));
            DebugLog.AddLogger(dl, Level.Start);

            bool ret = true;

            CoordSystem coord = _sysLRParam.PosIn;
            string[] VacuumList = GetVacuumList(coord.vacuumNum);//coord.vacuumNum.Split(',');
            VacuumList = JudgeWasteVacuum(VacuumList);
            // 只适用于单个废料真空的情况
            if (_systemParam.NotDropWaste)
            {
                //List<string> tmp = VacuumList.ToList();
                //tmp.Remove("0");
                //VacuumList = tmp.ToArray();
            }
            // 先会平台Y轴,并抬起盖板
            IPlatform plat = index == 0 ? _leftPlat : _rightPlat;

            ret = motion.Move(coords[PlatInCnt].Y.num, coords[PlatInCnt].Y.pos, true, ref err);
            if (!ret) goto ERR;
            /*            dl = new List<(string, string)>
                        {
                            ("coords[PlatInCnt].Y.pos",coords[PlatInCnt].Y.pos.ToString()),
                        };
                        DebugLog.AddLogger(dl, Level.Info);*/

            dl.Clear();
            dl.Add(("coords[PlatInCnt].Y.pos", coords[PlatInCnt].Y.pos.ToString()));
            DebugLog.AddLogger(dl, Level.Info);


            //这里的轴逻辑会比较复杂一些 
            // MX MY MZ MR
            //MX MZ Y
            //其他待定  需要考虑一下 有没有 MX MX Y MR 
            //后面机型如果轴变化太多兼容逻辑不方便就直接重载 不再追加逻辑了 
            if (coords[PlatInCnt].MX.enable && coords[PlatInCnt].MR.enable && coords[PlatInCnt].MY.enable)
            {
                bool rotateR = false;
                ret = SafetyMoveLogic(coords[PlatInCnt], _systemParam.WorkPos_MX, _systemParam.WorkPos_MY,
                            _systemParam.SafeRevolve_MX, _systemParam.SafeRevolve_MY, ref rotateR, ref err);
                if (!ret) goto ERR;

                if (rotateR)
                {
                    float targetPos_MX = 0;
                    float targetPos_MY = 0;
                    //判定到达位置
                    if (index == 0)
                    {
                        targetPos_MX = _systemParam.WorkPos_MX > coords[PlatInCnt].MX.pos ? _systemParam.WorkPos_MX : coords[PlatInCnt].MX.pos;
                        targetPos_MY = _systemParam.SafeRevolve_MY < coords[PlatInCnt].MY.pos ? _systemParam.SafeRevolve_MY : coords[PlatInCnt].MY.pos;
                    }
                    else
                    {
                        targetPos_MX = _systemParam.SafeRevolve_MX < coords[PlatInCnt].MX.pos ? _systemParam.SafeRevolve_MX : coords[PlatInCnt].MX.pos;
                        targetPos_MY = _systemParam.SafeRevolve_MY < coords[PlatInCnt].MY.pos ? _systemParam.SafeRevolve_MY : coords[PlatInCnt].MY.pos;
                    }
                    //旋转R轴
                    int[] axisList = { coords[PlatInCnt].MX.num, coords[PlatInCnt].MY.num, coords[PlatInCnt].MR.num };
                    float[] posList = { targetPos_MX, targetPos_MY, coords[PlatInCnt].MR.pos };

                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) goto ERR;
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) goto ERR;
                }
                else
                {
                    ret = motion.Move(coords[PlatInCnt].MR.num, coords[PlatInCnt].MR.pos, true, ref err);
                    if (!ret) goto ERR;
                    ret = motion.WaitAxis(coords[PlatInCnt].MR.num, coords[PlatInCnt].MR.pos, 0.1f, ref err);
                    if (!ret) goto ERR;
                }
            }
            // 等待平台Y轴到位
            ret = motion.WaitAxis(coords[PlatInCnt].Y.num, coords[PlatInCnt].Y.pos, 0.1f, ref err);
            if (!ret) goto ERR;
            ret = plat.CoverUpTask(ref err);
            if (!ret) goto ERR;
            // 等待盖板上升到位
            ret = plat.WaitCoverUpTask(ref err);
            if (!ret) goto ERR;
            // 盖板打开
            ret = plat.CoverOpenTask(ref err);
            if (!ret) goto ERR;

            if (coords[PlatInCnt].MY.enable)
            {
                try
                {
                    int[] axisList = { coords[PlatInCnt].MX.num, coords[PlatInCnt].MY.num };
                    float[] posList = { coords[PlatInCnt].MX.pos, coords[PlatInCnt].MY.pos };

                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret)
                    {
                        goto ERR;
                    }
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret)
                    {
                        goto ERR;
                    }
                }
                catch (Exception ex)
                {
                    ;
                }
            }
            else if (coords[PlatInCnt].Y.enable)
            {
                try
                {
                    int[] axisList = { coords[PlatInCnt].MX.num, coords[PlatInCnt].Y.num };
                    float[] posList = { coords[PlatInCnt].MX.pos, coords[PlatInCnt].Y.pos };

                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) goto ERR;
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) goto ERR;
                }
                catch (Exception ex)
                {
                    ;
                }
            }
            else
            {
                ret = motion.Move(coords[PlatInCnt].MX.num, coords[PlatInCnt].MX.pos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coords[PlatInCnt].MX.num, coords[PlatInCnt].MX.pos, 0.1f, ref err);
                if (!ret) goto ERR;
            }

            //检测真空 查看是否在移动过程中掉板
            uint ioValue = 0;
            for (int i = 0; i < VacuumList.Length; i++)
            {
                ioValue = 0;
                ret = CheckVacuum(Convert.ToInt32(VacuumList[i]), ref ioValue, ref err);
                if (!ret) goto ERR;
                if (ioValue != 1)
                {
                    err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                    break;
                }
            }
            if (err == (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed)
            {
                OnLightingControlAndBuzzerAction(false, false, true, 2);
                if (turn)
                {
                    MessageResult r = MessageWindow.ShowDialog(Lang.T("请确认是否手动放板完毕?"), MessageButton.Yes);
                    if (r.Type == ResultType.Yes)
                    {
                        err = 0;
                        turn = false;
                    }
                }
                else
                {
                    MessageResult r = MessageWindow.ShowDialog(Lang.T("检测到真空吸板异常，请确认是否需要手动放板?"), MessageButton.YesNo);
                    if (r.Type == ResultType.Yes)
                    {
                        err = 0;
                        turn = false;
                        //待添加暂停命令
                        goto TURN;
                    }
                    else if (r.Type == ResultType.No)
                    {
                        goto ERR;
                    }
                }
            }

            // 等待盖板打开
            ret = plat.WaitCoverOpenTask(ref err);
            if (!ret) goto ERR;

            DOWN_PUT:// 下降放料
            StartInspectPosPlateDet();// 开启置板侦测

            OnLightingControlAndBuzzerAction(false, true, false, 0);
            //下降移载气缸
            ret = SwitchPalletizeIn(false, ref err);
            if (!ret) goto ERR;

            //下降到指定位置 减速慢行
            float decPos = coords[PlatInCnt].MZ.pos > _systemParam.PcbPutDecPos_MZ ? coords[PlatInCnt].MZ.pos - _systemParam.PcbPutDecPos_MZ : coords[PlatInCnt].MZ.pos;
            ret = motion.Move(coords[PlatInCnt].MZ.num, decPos, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(coords[PlatInCnt].MZ.num, decPos, 0.1f, ref err);
            if (!ret) goto ERR;

            // Z轴减速运动到位
            AxisParameter parameter = new AxisParameter();
            parameter.speed = _systemParam.PcbDecSpeed_MZ;
            ret = motion.Move(coords[PlatInCnt].MZ.num, parameter, coords[PlatInCnt].MZ.pos, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(coords[PlatInCnt].MZ.num, coords[PlatInCnt].MZ.pos, 0.1f, ref err);
            if (!ret) goto ERR;

            StopInspectPosPlateDet();// 停止置板侦测
            // 置板侦侧,运动过程中是否触发置板侦测
            if (_isTriggerPositionPlateDetectionAlm)
            {
                PositionPlateDetectionCnt--;
                // 升Z轴
                ret = motion.Move(coord.MZ.num, 0, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
                if (!ret) goto ERR;
                // 三色灯
                OnLightingControlAndBuzzerAction(false, false, true, 2);
                if (PositionPlateDetectionCnt < 0) goto ERR;// 超出次数退出
                // 弹窗确认
                //添加消息提示机制
                MessageResult r = MessageWindow.ShowDialog(Lang.T("放料时,置板侦测信号触发,请处理后点YES重试"), MessageButton.YesNo);
                if (r.Type == ResultType.Yes)
                {
                    goto DOWN_PUT;
                }
                else
                {
                    goto ERR;
                }
            }

            //开真空 放料
            for (int i = 0; i < VacuumList.Length; i++)
            {
                //关闭真空吸
                ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[i]), false, ref err);
                if (!ret) goto ERR;
                //打开真空破
                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[i]), true, ref err);
                if (!ret) goto ERR;

            }
            Thread.Sleep(_systemParam.PcbInVacuumCloseTime * 100);

            //上升Z轴
            ret = motion.Move(coords[PlatInCnt].MZ.num, 0, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(coords[PlatInCnt].MZ.num, 0, 0.1f, ref err);
            if (!ret) goto ERR;

            TURN:
            OnLightingControlAndBuzzerAction(false, true, false, 0);
            //关闭真空破
            for (int i = 0; i < VacuumList.Length; i++)
            {
                //关闭真空吸
                ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[i]), false, ref err);
                if (!ret) goto ERR;
                //关闭真空破
                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[i]), false, ref err);
                if (!ret) goto ERR;
            }
            //上升移载气缸
            ret = SwitchPalletizeIn(true, ref err);
            if (!ret) goto ERR;

            return true;
        ERR:
            _inMaterial = false;
            return false;
        }




        /// <summary>
        /// 出料任务
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public override bool PcbaOutTask(int index, ref int err)
        {
            Console.WriteLine("PcbaOutTask");
            /* 1.待添加补满盘功能 设置吸嘴间距和料盘数据 要自动计算坐标摆盘
             * 2.待添加摆盘记忆功能 记忆当前平台摆盘状态 （摆了多少） ，记忆当前料盒状态 摆了多少。
             * 3.会遇到 平台摆盘取料未完成 料盒摆满 移载无料/有料 状态下逻辑运行
             * 移载无料 记忆当前平台摆盘数据 可以释放移载 去处理入料任务
             * 移载有料 移载将处于等待状态不动 等待下一轮出料通知 继续开始摆盘
             */


            if (!_init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                return false;
            }
            /*            var dl = new List<(string, string)>
                        {
                            ("PcbaOutTask","Start")
                        };
                        DebugLog.AddLogger(dl, Level.Start);*/

            dl.Clear();
            dl.Add(("PcbaOutTask Start ", "Start"));
            DebugLog.AddLogger(dl, Level.Start);

            _state = TaskState.WORK;
            _palletizeState = PalletizeState.PCB_TASK_OUT;

            int repeatCnt = 0;
            bool turn = false;
            int platIndex = platOutIndex;
            float upPos = 0;
            //出料取料
            List<CoordSystem> coords = new List<CoordSystem>();
            if (index == 0)
            {
                coords = _sysLRParam.LeftPlaOutPos;//LeftPlaOutPos
                _PlatOneState = PlatState.PCB_TASK_PLAT_OUT;
                Console.WriteLine("Left Plat State -> PCB_TASK_PLAT_OUT");
            }
            else if (index == 1)
            {
                coords = _sysLRParam.RightPlaOutPos;
                _rightPlatState = PlatState.PCB_TASK_PLAT_OUT;
                Console.WriteLine("Right Plat State -> PCB_TASK_PLAT_OUT");
            }
            bool ret = true;


            // 循环取料
            for (int i = platIndex; i < coords.Count; i++)
            {
                if (HavePcb)
                {
                    HavePcb = false;
                    goto PALLETIZE;
                }
                /*                dl = new List<(string, string)>
                                {
                                 ( platIndex.ToString(),platIndex.ToString())
                                };
                                DebugLog.AddLogger(dl, Level.Info);*/

                dl.Clear();
                dl.Add((platIndex.ToString(), platIndex.ToString()));
                DebugLog.AddLogger(dl, Level.Info);

                //先把Z轴上升
                ret = motion.Move(coords[i].MZ.num, 0, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coords[i].MZ.num, 0, 0.1f, ref err);
                if (!ret) goto ERR;

                //移动到平台取料点 
                //如果存在MY轴和MR轴 先在安全工作范围内旋转R轴  当前逻辑不满足所有设备 后面有新的需求后需要重载
                if (coords[i].MX.enable && coords[i].MR.enable && coords[i].MY.enable)
                {
                    bool rotateR = false;
                    ret = SafetyMoveLogic(coords[i], _systemParam.WorkPos_MX, _systemParam.WorkPos_MY,
                                _systemParam.SafeRevolve_MX, _systemParam.SafeRevolve_MY, ref rotateR, ref err);
                    if (!ret) goto ERR;

                    if (rotateR)
                    {
                        //判定到达位置
                        float targetPos_MX = 0;
                        float targetPos_MY = 0;
                        if (index == 0)
                        {
                            targetPos_MX = _systemParam.WorkPos_MX > coords[i].MX.pos ? _systemParam.WorkPos_MX : coords[i].MX.pos;
                            targetPos_MY = _systemParam.SafeRevolve_MY < coords[i].MY.pos ? _systemParam.SafeRevolve_MY : coords[i].MY.pos;

                        }
                        else
                        {
                            targetPos_MX = _systemParam.SafeRevolve_MX < coords[i].MX.pos ? _systemParam.SafeRevolve_MX : coords[i].MX.pos;
                            targetPos_MY = _systemParam.SafeRevolve_MY < coords[i].MY.pos ? _systemParam.SafeRevolve_MY : coords[i].MY.pos;
                        }
                        //旋转R轴
                        int[] axisList = { coords[i].MX.num, coords[i].MY.num, coords[i].MR.num };
                        float[] posList = { targetPos_MX, targetPos_MY, coords[i].MR.pos };

                        ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                        if (!ret) goto ERR;

                        ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                        if (!ret) goto ERR;
                    }
                    else
                    {
                        ret = motion.Move(coords[i].MR.num, coords[i].MR.pos, true, ref err);
                        if (!ret) goto ERR;
                        ret = motion.WaitAxis(coords[i].MR.num, coords[i].MR.pos, 0.1f, ref err);
                        if (!ret) goto ERR;
                    }
                }

                if (coords[i].MY.enable)
                {
                    /*                    dl = new List<(string, string)>
                                        {
                                         ("coords[i].Y.num",i.ToString() + "-" + coords[i].Y.num.ToString())
                                        };
                                        DebugLog.AddLogger(dl, Level.Info);*/

                    dl.Clear();
                    dl.Add(("coords[i].Y.num", i.ToString() + "-" + coords[i].Y.num.ToString()));
                    DebugLog.AddLogger(dl, Level.Info);

                    int[] axisList = { coords[i].MX.num, coords[i].MY.num, coords[i].Y.num };
                    float[] posList = { coords[i].MX.pos, coords[i].MY.pos, coords[i].Y.pos };
                    //int[] axisList = { coords[i].MX.num, coords[i].MY.num};
                    //float[] posList = { coords[i].MX.pos, coords[i].MY.pos};
                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) goto ERR;

                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) goto ERR;
                }
                else if (coords[i].Y.enable)
                {
                    int[] axisList = { coords[i].MX.num, coords[i].Y.num };
                    float[] posList = { coords[i].MX.pos, coords[i].Y.pos };

                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) goto ERR;
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) goto ERR;
                }
                else
                {
                    ret = motion.Move(coords[i].MX.num, coords[i].MX.pos, true, ref err);
                    if (!ret) goto ERR;
                    ret = motion.WaitAxis(coords[i].MX.num, coords[i].MX.pos, 0.1f, ref err);
                    if (!ret) goto ERR;
                }

            REPEAT:

                //下降移载气缸
                ret = SwitchPalletizeOut(false, ref err);
                if (!ret) goto ERR;

                //下降到指定位置 减速慢行
                //Z轴下降到减速位置 这里的位置需要确认
                float decPos = coords[i].MZ.pos > _systemParam.PcbTakeDecPos_MZ ? coords[i].MZ.pos - _systemParam.PcbTakeDecPos_MZ : coords[i].MZ.pos;

                ret = motion.Move(coords[i].MZ.num, decPos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coords[i].MZ.num, decPos, 0.1f, ref err);
                if (!ret) goto ERR;

                OnLightingControlAndBuzzerAction(false, true, false, 0);
                // Z轴减速运动到位
                AxisParameter parameter = new AxisParameter();
                parameter.speed = _systemParam.PcbDecSpeed_MZ;
                ret = motion.Move(coords[i].MZ.num, parameter, coords[i].MZ.pos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coords[i].MZ.num, coords[i].MZ.pos, 0.1f, ref err);
                if (!ret) goto ERR;

                string[] VacuumList = GetVacuumList(coords[i].vacuumNum);//coords[i].vacuumNum.Split(',');
                if (_systemParam.NotDropWaste)
                {
                    List<string> tmp = VacuumList.ToList();
                    tmp.Remove("0");
                    VacuumList = tmp.ToArray();
                    tmp.Clear();
                }
                List<int> Vacuum = new List<int>();
                //打开真空吸嘴
                for (int j = 0; j < VacuumList.Length; j++)
                {
                    Vacuum.Add(Convert.ToInt32(VacuumList[j]));
                    //关闭真空破
                    ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err);
                    if (!ret) goto ERR;
                    //打开真空吸
                    ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), true, ref err);
                    if (!ret) goto ERR;
                }
                outVaccum = Vacuum.ToArray();
                Vacuum.Clear();
                Thread.Sleep(_systemParam.VacuumOpenTime * 100);

                //缓速上升
                upPos = coords[i].MZ.pos > _systemParam.PcbTakeDecPos_MZ ? coords[i].MZ.pos - _systemParam.PcbTakeDecPos_MZ : 0;
                //缓速上升
                parameter = new AxisParameter();
                parameter.speed = _systemParam.PcbDecSpeed_MZ;
                ret = motion.Move(coords[i].MZ.num, parameter, upPos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coords[i].MZ.num, upPos, 0.1f, ref err);
                if (!ret) goto ERR;

                //检测吸板是否成功，缓上之后检查真空
                uint ioValue = 0;

                //获取真空编号 
                for (int j = 0; j < VacuumList.Length; j++)
                {
                    ioValue = 0;
                    ret = CheckVacuum(Convert.ToInt32(VacuumList[j]), ref ioValue, ref err);
                    if (!ret) goto ERR;

                    if (ioValue != 1)
                    {
                        err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                        break;
                    }
                }

                //for (int j = (_systemParam.NotDropWaste ? 1 : 0); j < VacuumList.Length; j++)
                //{
                //    ioValue = 0;
                //    ret = CheckVacuum(Convert.ToInt32(VacuumList[j]), ref ioValue, ref err);
                //    if (!ret) goto ERR;

                //    if (ioValue != 1)
                //    {
                //        err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                //        break;
                //    }
                //}

                //吸板失败逻辑
                if (err == (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed)
                {
                    if (_systemParam.PcbTaskFailAgain && repeatCnt == 0)
                    {
                        upPos = coords[i].MZ.pos > _systemParam.PcbTakeDecPos_MZ ? coords[i].MZ.pos - _systemParam.PcbTakeDecPos_MZ : 0;
                        //缓速上升
                        parameter = new AxisParameter();
                        parameter.speed = _systemParam.PcbDecSpeed_MZ;
                        ret = motion.Move(coords[i].MZ.num, parameter, upPos, true, ref err);
                        if (!ret) goto ERR;
                        ret = motion.WaitAxis(coords[i].MZ.num, upPos, 0.1f, ref err);
                        if (!ret) goto ERR;

                        //关闭真空
                        for (int j = 0; j < VacuumList.Length; j++)
                        {
                            //关闭真空破
                            ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err);
                            if (!ret) goto ERR;
                            //关闭真空吸
                            ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), false, ref err);
                            if (!ret) goto ERR;
                        }
                        repeatCnt = 1;
                        goto REPEAT;
                    }
                    else
                    {
                        OnLightingControlAndBuzzerAction(false, false, true, 2);
                        if (repeatCnt <= 1)
                        {
                            //添加消息提示机制
                            MessageResult r = MessageWindow.ShowDialog(Lang.T("出料取料失败,是否再复吸一次?"), MessageButton.Turn);
                            if (r.Type == ResultType.Yes)
                            {
                                //缓速上升
                                upPos = coords[i].MZ.pos > _systemParam.PcbTakeDecPos_MZ ? coords[i].MZ.pos - _systemParam.PcbTakeDecPos_MZ : 0;
                                //缓速上升
                                parameter = new AxisParameter();
                                parameter.speed = _systemParam.PcbDecSpeed_MZ;
                                ret = motion.Move(coords[i].MZ.num, parameter, upPos, true, ref err);
                                if (!ret) goto ERR;
                                ret = motion.WaitAxis(coords[i].MZ.num, upPos, 0.1f, ref err);
                                if (!ret) goto ERR;

                                //上升气缸
                                ret = SwitchPalletizeOut(true, ref err);
                                if (!ret) goto ERR;

                                //关闭真空
                                for (int j = 0; j < VacuumList.Length; j++)
                                {
                                    //关闭真空破
                                    ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err);
                                    if (!ret) goto ERR;
                                    //关闭真空吸
                                    ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), false, ref err);
                                    if (!ret) goto ERR;
                                }
                                repeatCnt = 2;
                                goto REPEAT;
                            }
                            else if (r.Type == ResultType.No)
                            {
                                //选择了No 代表退出当前测试
                                err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                                goto ERR;
                            }
                            else if (r.Type == ResultType.Turn)
                            {
                                //选择了Turn  跳过当前操作继续执行
                                err = 0;
                                turn = true;
                            }
                            //关闭三色灯报警
                        }
                        else if (repeatCnt == 2)
                        {
                            MessageResult r = MessageWindow.ShowDialog(Lang.T("复吸失败,是否跳过当前动作继续运行?"), MessageButton.YesNo);
                            if (r.Type == ResultType.Yes)
                            {
                                err = 0;
                                turn = true;
                            }
                            else if (r.Type == ResultType.No)
                            {
                                //选择了No 代表退出当前测试
                                err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                                goto ERR;
                            }
                        }

                    }
                }
                OnLightingControlAndBuzzerAction(false, true, false, 0);

                //上升Z轴
                ret = motion.Move(coords[i].MZ.num, 0, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coords[i].MZ.num, 0, 0.1f, ref err);
                if (!ret) goto ERR;

                //上升移载出料气缸
                ret = SwitchPalletizeOut(true, ref err);
                if (!ret) goto ERR;


                //梳理当前位置逻辑
                /* 1.优先出好板   先摆盘再丢废板边
                 * 2.优先丢废板边 先丢废板边再摆盘
                 * 3.摆满盘功能  整取单放  逻辑最复杂 需要同时记忆料盘和治具的数据
                 * 4.普通放料  可以整取整放 可以整取单放  需要验证吸嘴编号
                 */

                PALLETIZE:

                //先置料
                if (_inMaterial)
                {
                    List<CoordSystem> materialCoords = new List<CoordSystem>();
                    if (index == 0)//左平台取料
                    {
                        materialCoords = _sysLRParam.LeftPlaInPos;
                    }
                    else if (index == 1)
                    {
                        materialCoords = _sysLRParam.RightPlaInPos;
                    }
                    //先置料
                    ret = MaterialPlacement(index, materialCoords, false, ref err);
                    if (!ret) goto ERR;

                }
                //默认逻辑 先丢废板边再丢废料
                // (启用废料笔数 && 当前是丢废料笔数) ||
                // (不启用废料笔数 && (
                //   (!出料优先 && 当前第一个吸嘴) || (出料优先 && 当前是最后一个吸嘴))))
                //if ( i + 1 == _sysLRParam.WasteNum)
                if ((_systemParam.EnabledWasteNum && i + 1 == _sysLRParam.WasteNum) ||
                    (!_systemParam.EnabledWasteNum && (
                        (!_systemParam.OutFirst_IX && i == 0) ||
                        (_systemParam.OutFirst_IX && i == coords.Count - 1))))
                {
                    //丢板边逻辑
                    //ret = motion.GetPosition(_leftPlat.DevParameter.AxisIndex, ref _leftPlatPos, ref err);
                    //if (!ret) goto ERR;
                    //if (_rightPlat != null)
                    //{
                    //    ret = motion.GetPosition(_rightPlat.DevParameter.AxisIndex, ref _rightPlatPos, ref err);
                    //    if (!ret) goto ERR;
                    //}
                    //if (_systemParam.DischargePriority == Model.Enum.TrayTran.DischargePriorityEnum.DISCHARGE_FIRST)
                    if (_systemParam.OutFirst_IX)
                    {
                        //摆满盘
                        if (_systemParam.Plateful)
                        {
                            ret = PalletizeForPlateful(index, turn, ref err);
                            if (!ret) goto ERR;
                            if (!_systemParam.NotDropWaste)
                            {
                                ret = Drop(index, ref err);
                                if (!ret) goto ERR;

                            }
                        }
                        else
                        {
                            //出料
                            //待添加双平台丢废料逻辑 先避让平台 同时出料
                            if (!_systemParam.NotDropWaste)
                            {
                                //_leftPlat 
                                //if(_leftPlat.CurrPlatSatus == Platform.PlatState.Complete || )
                                if (index == 0)
                                {
                                    if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                                    {
                                        #region 先关盖板
                                        ret = _leftPlat.CoverCloseTask(ref err);
                                        if (!ret) goto ERR;
                                        //判断右平台状态 右平台在待机位时也直接运行
                                        if (_rightPlat != null && (_rightPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                                            _rightPlat.CurrPlatSatus == Platform.PlatState.Idel))
                                        {
                                            ret = _rightPlat.CoverClose(ref err);
                                            if (!ret) goto ERR;
                                        }
                                        ret = _leftPlat.WaitCoverCloseTask(ref err);
                                        if (!ret) goto ERR;

                                        #endregion 先关盖板

                                        ret = _leftPlat.CoverDownTask(ref err);
                                        if (!ret) goto ERR;
                                    }

                                    //判断右平台状态 右平台在待机位时也直接运行
                                    if (_rightPlat != null && (_rightPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                                        _rightPlat.CurrPlatSatus == Platform.PlatState.Idel))
                                    {
                                        if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                                        {
                                            ret = _rightPlat.CoverDownTask(ref err);
                                            if (!ret) goto ERR;
                                        }

                                        ret = motion.Move(_rightPlat.DevParameter.AxisIndex, _systemParam.OnLineSafePosY2, true, ref err);
                                        if (!ret) goto ERR;
                                    }
                                    if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                                    {
                                        if (_rightPlat != null && (_rightPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                                        _rightPlat.CurrPlatSatus == Platform.PlatState.Idel))
                                        {
                                            ret = _rightPlat.WaitCoverDownTask(ref err);
                                            if (!ret) goto ERR;
                                        }
                                        ret = _rightPlat.WaitCoverDownTask(ref err);
                                        if (!ret) goto ERR;
                                    }
                                    ret = motion.Move(_leftPlat.DevParameter.AxisIndex, _systemParam.OnLineSafePosY1, true, ref err);
                                    if (!ret) goto ERR;
                                }
                                else
                                {
                                    if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                                    {
                                        #region 先关盖板
                                        ret = _rightPlat.CoverCloseTask(ref err);
                                        if (!ret) goto ERR;
                                        if (_leftPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                                            _leftPlat.CurrPlatSatus == Platform.PlatState.Idel)
                                        {
                                            ret = _leftPlat.CoverClose(ref err);
                                            if (!ret) goto ERR;
                                        }
                                        ret = _rightPlat.WaitCoverCloseTask(ref err);
                                        if (!ret) goto ERR;
                                        #endregion 先关盖板

                                        ret = _rightPlat.CoverDownTask(ref err);
                                        if (!ret) goto ERR;
                                    }
                                    //判断左平台状态 左平台在待机位时也直接运行
                                    if (_leftPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                                        _leftPlat.CurrPlatSatus == Platform.PlatState.Idel)
                                    {
                                        if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                                        {
                                            ret = _leftPlat.CoverDownTask(ref err);
                                            if (!ret) goto ERR;
                                        }
                                        ret = motion.Move(_leftPlat.DevParameter.AxisIndex, _systemParam.OnLineSafePosY1, true, ref err);
                                        if (!ret) goto ERR;
                                    }
                                    if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                                    {
                                        if (_leftPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                                       _leftPlat.CurrPlatSatus == Platform.PlatState.Idel)
                                        {
                                            ret = _leftPlat.WaitCoverDownTask(ref err);
                                            if (!ret) goto ERR;
                                        }
                                        ret = _rightPlat.WaitCoverDownTask(ref err);
                                        if (!ret) goto ERR;
                                    }
                                    ret = motion.Move(_rightPlat.DevParameter.AxisIndex, _systemParam.OnLineSafePosY2, true, ref err);
                                    if (!ret) goto ERR;
                                }

                            }
                            ret = PalletizePcb(index, turn, outVaccum, ref err);
                            if (!ret) goto ERR;
                            if (!_systemParam.NotDropWaste)
                            {
                                ret = Drop(index, ref err);
                                if (!ret) goto ERR;
                            }
                        }
                    }
                    else
                    {
                        if (!_systemParam.NotDropWaste)
                        {
                            ret = Drop(index, ref err);
                            if (!ret) goto ERR;
                        }

                        //摆满盘 
                        if (_systemParam.Plateful)
                        {
                            ret = PalletizeForPlateful(index, turn, ref err);
                            if (!ret) goto ERR;
                        }
                        else
                        {
                            //出料
                            ret = PalletizePcb(index, turn, outVaccum, ref err);
                            if (!ret) goto ERR;
                        }
                    }

                }
                else
                {
                    //摆满盘 
                    if (_systemParam.Plateful)
                    {
                        ret = PalletizeForPlateful(index, turn, ref err);
                        if (!ret) goto ERR;
                    }
                    else
                    {
                        //if (!_systemParam.NotDropWaste && !_systemParam.OutFirst_IX)
                        //{
                        //    ret = Drop(index, ref err);
                        //    if (!ret) goto ERR;
                        //}
                        //出料
                        ret = PalletizePcb(index, turn, outVaccum, ref err);
                        if (!ret) goto ERR;
                        //if (!_systemParam.NotDropWaste && _systemParam.OutFirst_IX)
                        //{
                        //    ret = Drop(index, ref err);
                        //    if (!ret) goto ERR;
                        //}
                    }
                }

                if (waste)
                {
                    if (!_inMaterial)
                    {

                        if (index == 0)
                        {
                            ret = motion.WaitAxis(_leftPlat.DevParameter.AxisIndex, ref err);
                            if (!ret) goto ERR;
                            if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                            {
                                ret = _leftPlat.CoverUp(ref err);
                                if (!ret) goto ERR;
                                ret = _leftPlat.CoverOpen(ref err);
                                if (!ret) goto ERR;
                            }
                            //判断右平台状态 右平台在待机位时也直接运行
                            if (_rightPlat != null && (_rightPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                                _rightPlat.CurrPlatSatus == Platform.PlatState.Idel))
                            {
                                ret = motion.WaitAxis(_rightPlat.DevParameter.AxisIndex, ref err);
                                if (!ret) goto ERR;
                                if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                                {
                                    ret = _rightPlat.CoverUp(ref err);
                                    if (!ret) goto ERR;
                                    ret = _rightPlat.CoverOpen(ref err);
                                    if (!ret) goto ERR;
                                }
                            }
                        }
                        else
                        {
                            ret = motion.WaitAxis(_rightPlat.DevParameter.AxisIndex, ref err);
                            if (!ret) goto ERR;
                            if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                            {
                                ret = _rightPlat.CoverUp(ref err);
                                if (!ret) goto ERR;
                                ret = _rightPlat.CoverOpen(ref err);
                                if (!ret) goto ERR;
                            }
                            //判断左平台状态 左平台在待机位时也直接运行
                            if (_leftPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                                _leftPlat.CurrPlatSatus == Platform.PlatState.Idel)
                            {
                                ret = motion.WaitAxis(_leftPlat.DevParameter.AxisIndex, ref err);
                                if (!ret) goto ERR;
                                if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                                {
                                    ret = _leftPlat.CoverUp(ref err);
                                    if (!ret) goto ERR;
                                    ret = _leftPlat.CoverOpen(ref err);
                                    if (!ret) goto ERR;
                                }
                            }
                        }


                    }
                }

                platOutIndex++;
                if (platOutIndex == coords.Count)
                {
                    platOutIndex = 0;
                    if (index == 0)
                    {
                        _PlatOneState = PlatState.PCB_TASK_PLAT_OUT_COMPLETE;
                        Console.WriteLine("Left Plat State -> PCB_TASK_PLAT_OUT_COMPLETE");
                    }
                    else if (index == 1)
                    {
                        _rightPlatState = PlatState.PCB_TASK_PLAT_OUT_COMPLETE;
                        Console.WriteLine("Right Plat State -> PCB_TASK_PLAT_OUT_COMPLETE");
                    }
                }
                turn = false;
                //代表摆盘完成了 
                if (_palletizeState == PalletizeState.PCB_TASK_OUT_COMPLETE ||
                    _palletizeState == PalletizeState.PCB_TASK_OUT_COMPLETEING)
                {
                    //上升移载出料气缸
                    ret = SwitchPalletizeOut(true, ref err);
                    if (!ret) goto ERR;
                    _state = TaskState.STANDBY;
                    if (_inMaterial)
                    {
                        TransplantOut(ref err);
                        SetFixIdel();
                        _palletizeState = PalletizeState.PCB_TASK_IN_COMPLETE;
                        _inMaterial = false;
                    }
                    if (HavePcb)
                    {
                        platOutIndex--;
                    }
                    return true;
                }
            }
            if (_inMaterial)
            {
                TransplantOut(ref err);
                SetFixIdel();
                _palletizeState = PalletizeState.PCB_TASK_IN_COMPLETE;
                _inMaterial = false;
            }

            _state = TaskState.STANDBY;
            return true;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }



        /// <summary>
        /// 丢板边动作
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        protected override bool Drop(int index, ref int err)
        {
            CoordSystem dropPos = new CoordSystem();
            if (index == 0)
            {
                dropPos = _sysLRParam.LeftDropPos;
            }
            else if (index == 1)
            {
                dropPos = _sysLRParam.RightDropPos;
            }
            waste = true;
            //上升Z轴 
            bool ret = motion.Move(dropPos.MZ.num, 0, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(dropPos.MZ.num, 0, 0.1f, ref err);
            if (!ret) goto ERR;


            if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
            {
                if (index == 0)
                {
                    //关上盖板
                    ret = _leftPlat.CoverClose(ref err);
                    if (!ret) goto ERR;
                }
                else
                {
                    //关上盖板
                    ret = _rightPlat.CoverClose(ref err);
                    if (!ret) goto ERR;
                }
            }

            //移动到丢废料位
            //如果存在MY轴和MR轴 先在安全工作范围内旋转R轴 
            if (dropPos.MX.enable && dropPos.MR.enable && dropPos.MY.enable)
            {
                bool rotateR = false;
                ret = SafetyMoveLogic(dropPos, _systemParam.WorkPos_MX, _systemParam.WorkPos_MY,
                            _systemParam.SafeRevolve_MX, _systemParam.SafeRevolve_MY, ref rotateR, ref err);
                if (!ret) goto ERR;
                if (rotateR)
                {
                    //判定到达位置
                    float targetPos_MX = _systemParam.WorkPos_MX > dropPos.MX.pos ? _systemParam.WorkPos_MX : dropPos.MX.pos;
                    float targetPos_MY = _systemParam.WorkPos_MY > dropPos.MY.pos ? _systemParam.WorkPos_MY : dropPos.MY.pos;

                    //旋转R轴
                    int[] axisList = { dropPos.MX.num, dropPos.MY.num, dropPos.MR.num };
                    float[] posList = { targetPos_MX, targetPos_MY, dropPos.MR.pos };

                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) goto ERR;
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) goto ERR;
                }
                else
                {
                    ret = motion.Move(dropPos.MR.num, dropPos.MR.pos, true, ref err);
                    if (!ret) goto ERR;
                    ret = motion.WaitAxis(dropPos.MR.num, dropPos.MR.pos, 0.1f, ref err);
                    if (!ret) goto ERR;
                }
            }

            //这里逻辑要改 要等待另外一个平台状态变化
            if (dropPos.MY.enable)
            {
                if (index == 0)
                {
                    if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                    {
                        ret = _leftPlat.CoverCloseTask(ref err);
                        if (!ret) goto ERR;
                        //判断右平台状态 右平台在待机位时也直接运行
                        if (_rightPlat != null && (_rightPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                            _rightPlat.CurrPlatSatus == Platform.PlatState.Idel) && _rightPlat.CurrPlatPos == PlatPos.SafePos)
                        {
                            ret = _rightPlat.CoverClose(ref err);
                            if (!ret) goto ERR;
                        }
                        ret = _leftPlat.WaitCoverCloseTask(ref err);
                        if (!ret) goto ERR;

                        // 放下盖板
                        ret = _leftPlat.CoverDownTask(ref err);
                        if (!ret) goto ERR;
                    }
                    int[] axisList = { dropPos.MX.num, dropPos.MY.num, _leftPlat.DevParameter.AxisIndex };
                    float[] posList = { dropPos.MX.pos, dropPos.MY.pos, _systemParam.OnLineSafePosY1 };

                    //判断右平台状态 右平台在待机位时也直接运行
                    if (_rightPlat != null && (_rightPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                        _rightPlat.CurrPlatSatus == Platform.PlatState.Idel) && _rightPlat.CurrPlatPos == PlatPos.SafePos)
                    {
                        if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                        {
                            ret = _rightPlat.CoverDownTask(ref err);
                            if (!ret) goto ERR;
                        }
                        axisList = new int[] { dropPos.MX.num, dropPos.MY.num, _leftPlat.DevParameter.AxisIndex, _rightPlat.DevParameter.AxisIndex };
                        posList = new float[] { dropPos.MX.pos, dropPos.MY.pos, _systemParam.OnLineSafePosY1, _systemParam.OnLineSafePosY2 };
                    }
                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) goto ERR;
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) goto ERR;

                    if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                    {
                        ret = _leftPlat.WaitCoverDownTask(ref err);
                        if (!ret) goto ERR;
                        //判断右平台状态 右平台在待机位时也直接运行
                        if (_rightPlat != null && (_rightPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                            _rightPlat.CurrPlatSatus == Platform.PlatState.Idel) && _rightPlat.CurrPlatPos == PlatPos.SafePos)
                        {
                            ret = _rightPlat.WaitCoverDownTask(ref err);
                            if (!ret) goto ERR;
                        }
                    }
                }
                else
                {
                    if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                    {
                        ret = _rightPlat.CoverCloseTask(ref err);
                        if (!ret) goto ERR;

                        if (_leftPlat.CurrPlatSatus == Platform.PlatState.Complete || _leftPlat.CurrPlatSatus == Platform.PlatState.Idel)
                        {
                            ret = _leftPlat.CoverClose(ref err);
                            if (!ret) goto ERR;
                        }
                        ret = _rightPlat.WaitCoverCloseTask(ref err);
                        if (!ret) goto ERR;

                        ret = _rightPlat.CoverDownTask(ref err);
                        if (!ret) goto ERR;
                    }
                    int[] axisList = { dropPos.MX.num, dropPos.MY.num, _rightPlat.DevParameter.AxisIndex };
                    float[] posList = { dropPos.MX.pos, dropPos.MY.pos, _systemParam.OnLineSafePosY2 };

                    //判断左平台状态 左平台在待机位时也直接运行
                    if (_leftPlat.CurrPlatSatus == Platform.PlatState.Complete || _leftPlat.CurrPlatSatus == Platform.PlatState.Idel)
                    {
                        if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                        {
                            ret = _leftPlat.CoverDownTask(ref err);
                            if (!ret) goto ERR;
                        }
                        axisList = new int[] { dropPos.MX.num, dropPos.MY.num, _leftPlat.DevParameter.AxisIndex, _rightPlat.DevParameter.AxisIndex };
                        posList = new float[] { dropPos.MX.pos, dropPos.MY.pos, _systemParam.OnLineSafePosY1, _systemParam.OnLineSafePosY2 };
                    }
                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) goto ERR;
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) goto ERR;

                    if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                    {
                        ret = _rightPlat.WaitCoverDownTask(ref err);
                        if (!ret) goto ERR;
                        if (_leftPlat.CurrPlatSatus == Platform.PlatState.Complete || _leftPlat.CurrPlatSatus == Platform.PlatState.Idel)
                        {
                            ret = _leftPlat.WaitCoverDownTask(ref err);
                            if (!ret) goto ERR;
                        }
                    }
                }
            }
            else
            {
                if (index == 0)
                {
                    if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                    {
                        ret = _leftPlat.CoverCloseTask(ref err);
                        if (!ret) goto ERR;
                        if (_rightPlat != null && (_rightPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                            _rightPlat.CurrPlatSatus == Platform.PlatState.Idel))
                        {
                            ret = _rightPlat.CoverClose(ref err);
                            if (!ret) goto ERR;
                        }
                        ret = _leftPlat.WaitCoverCloseTask(ref err);
                        if (!ret) goto ERR;

                        ret = _leftPlat.CoverDownTask(ref err);
                        if (!ret) goto ERR;
                    }
                    int[] axisList = { dropPos.MX.num, _leftPlat.DevParameter.AxisIndex };
                    float[] posList = { dropPos.MX.pos, _systemParam.OnLineSafePosY1 };

                    //判断右平台状态 右平台在待机位时也直接运行
                    if (_rightPlat != null && (_rightPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                        _rightPlat.CurrPlatSatus == Platform.PlatState.Idel))
                    {
                        if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                        {
                            ret = _rightPlat.CoverDownTask(ref err);
                            if (!ret) goto ERR;
                        }
                        axisList = new int[] { dropPos.MX.num, _leftPlat.DevParameter.AxisIndex, _rightPlat.DevParameter.AxisIndex };
                        posList = new float[] { dropPos.MX.pos, _systemParam.OnLineSafePosY1, _systemParam.OnLineSafePosY2 };
                    }

                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) goto ERR;
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) goto ERR;

                    if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                    {
                        ret = _leftPlat.WaitCoverDownTask(ref err);
                        if (!ret) goto ERR;
                        if (_rightPlat != null && (_rightPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                            _rightPlat.CurrPlatSatus == Platform.PlatState.Idel))
                        {
                            ret = _rightPlat.WaitCoverDownTask(ref err);
                            if (!ret) goto ERR;
                        }
                    }
                }
                else
                {
                    if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                    {
                        ret = _rightPlat.CoverCloseTask(ref err);
                        if (!ret) goto ERR;
                        if (_leftPlat.CurrPlatSatus == Platform.PlatState.Complete || _leftPlat.CurrPlatSatus == Platform.PlatState.Idel)
                        {
                            ret = _leftPlat.CoverClose(ref err);
                            if (!ret) goto ERR;
                        }
                        ret = _rightPlat.WaitCoverCloseTask(ref err);
                        if (!ret) goto ERR;

                        ret = _rightPlat.CoverDownTask(ref err);
                        if (!ret) goto ERR;
                    }
                    int[] axisList = { dropPos.MX.num, _rightPlat.DevParameter.AxisIndex };
                    float[] posList = { dropPos.MX.pos, _systemParam.OnLineSafePosY2 };

                    //判断左平台状态 左平台在待机位时也直接运行
                    if (_leftPlat.CurrPlatSatus == Platform.PlatState.Complete || _leftPlat.CurrPlatSatus == Platform.PlatState.Idel)
                    {
                        if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                        {
                            ret = _leftPlat.CoverDownTask(ref err);
                            if (!ret) goto ERR;
                        }
                        axisList = new int[] { dropPos.MX.num, _leftPlat.DevParameter.AxisIndex, _rightPlat.DevParameter.AxisIndex };
                        posList = new float[] { dropPos.MX.pos, _systemParam.OnLineSafePosY1, _systemParam.OnLineSafePosY2 };
                    }

                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) goto ERR;
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) goto ERR;

                    if (_systemParam.CoverOper == CoverOperType.CLOSE_COVER)
                    {
                        if (_leftPlat.CurrPlatSatus == Platform.PlatState.Complete || _leftPlat.CurrPlatSatus == Platform.PlatState.Idel)
                        {
                            ret = _leftPlat.WaitCoverDownTask(ref err);
                            if (!ret) goto ERR;
                        }
                        ret = _rightPlat.WaitCoverDownTask(ref err);
                        if (!ret) goto ERR;
                    }
                }

            }


            //检查废料真空

            uint ioValue = 0;
            ret = CheckVacuum(0, ref ioValue, ref err);
            if (!ret) goto ERR;

            if (ioValue != 1)
            {
                err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
            }

            if (err == (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed)
            {
                OnLightingControlAndBuzzerAction(false, false, true, 2);

                //添加消息提示机制
                MessageResult r = MessageWindow.ShowDialog(Lang.T("废料真空异常,请确认！"), MessageButton.Turn);
                if (r.Type == ResultType.No)
                {
                    //选择了No 代表退出当前测试
                    err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                    goto ERR;
                }
                else
                {
                    //选择了Turn  跳过当前操作继续执行
                    err = 0;
                    OnLightingControlAndBuzzerAction(false, true, false, 0);
                }
            }

            //破真空 丢板边  
            string[] VacuumList = GetVacuumList(dropPos.vacuumNum);//dropPos.vacuumNum.Split(',');
            for (int j = 0; j < VacuumList.Length; j++)
            {
                //关闭真空吸
                ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), false, ref err);
                if (!ret) goto ERR;
                //打开真空破
                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), true, ref err);
                if (!ret) goto ERR;
            }
            Thread.Sleep(_systemParam.PcbOutVacuumCloseTime * 100); //破真空时间

            for (int j = 0; j < VacuumList.Length; j++)
            {
                //关闭真空破
                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err);
                if (!ret) goto ERR;
            }

            if (!_inMaterial)
            {
                //移动平台回来 这里不做等待 在后续动作中判定等待
                if (index == 0)
                {

                    ret = motion.Move(_leftPlat.DevParameter.AxisIndex, _systemParam.OnLineSafePosY1, true, ref err);
                    if (!ret) goto ERR;
                    //判断右平台状态 右平台在待机位时也直接运行
                    if (_rightPlat != null && (_rightPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                        _rightPlat.CurrPlatSatus == Platform.PlatState.Idel))
                    {
                        ret = motion.Move(_rightPlat.DevParameter.AxisIndex, _systemParam.OnLineSafePosY2, true, ref err);
                        if (!ret) goto ERR;
                    }
                }
                else
                {
                    //当前逻辑待确认完善
                    if (PType == PalletizeType.Double_Suction)
                    {
                        ret = motion.Move(_rightPlat.DevParameter.AxisIndex, _rightPlatPos, true, ref err);
                        if (!ret) goto ERR;
                    }
                    else if (PType == PalletizeType.Single_Suction)
                    {
                        ret = motion.Move(_rightPlat.DevParameter.AxisIndex, _systemParam.OnLineSafePosY2, true, ref err);
                        if (!ret) goto ERR;
                    }
                    //判断左平台状态 左平台在待机位时也直接运行
                    if (_leftPlat.CurrPlatSatus == Platform.PlatState.Complete ||
                        _leftPlat.CurrPlatSatus == Platform.PlatState.Idel)
                    {
                        float pos = PType == PalletizeType.Single_Suction ? _systemParam.OnLineSafePosY1 : _leftPlatPos;
                        ret = motion.Move(_leftPlat.DevParameter.AxisIndex, pos, true, ref err);
                        if (!ret) goto ERR;
                    }
                }

            }

            //如果是废料皮带轴 需要发一下信号给PLC 
            plc.SetOutput(_systemIO.Output.PutWasteBoard.index, 1, ref err);
            if (_inMaterial)
            {
                //更新平台状态
                if (index == 0)//左平台取料
                {
                    _leftPlat.TakeCompleted();
                    Thread.Sleep(500);
                    _leftPlat.TransferLoadComplete();
                }
                else if (index == 1)
                {
                    _leftPlat.TakeCompleted();
                    Thread.Sleep(500);
                    _rightPlat.TransferLoadComplete();
                }
            }
            // 如果是先出料,就将轴运动到入料口
            if (_systemParam.OutFirst_IX) {
                if (!MoveToPcbInPos(ref err)) return false;
            }

            return true;
        ERR:
            waste = false;
            return false;
        }
    }
}
