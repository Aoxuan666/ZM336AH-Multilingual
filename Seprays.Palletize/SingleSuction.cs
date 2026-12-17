using Seprays.Model.Localization;
using Seprays.Core;
using Seprays.Core.Control;
using Seprays.Model;
using Seprays.Motion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Seprays.Palletize
{
    /// <summary>
    /// 336系列单吸嘴架
    /// </summary>
    public class SingleSuction : PalletizeBase
    {
        /// <summary>
        /// 上下层消息传递机制
        /// </summary>
        protected override void OnRecvEvent(string sType, int flag)
        {
            base.OnRecvEvent(sType, flag);
        }

        #region 移载服务
        /// <summary>
        /// 入料置料任务
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public override bool MaterialTask(int index, bool turn, ref int err)
        {
            bool ret = true;
            err = 0;
            _state = TaskState.WORK;
            _feedState = PalletizeFeedState.PCB_TASK_MATERIAL_PLACEMENT;

            //1.开移载吸嘴气缸->2.下Z轴->3.开真空吸并检查真空信号->失败则重试到1,成功则到4->4.发送取板到位给PLC->5.缓收Z轴->6.通知PLC取板完成->7.收Z轴升气缸
            //置料前检测
            OnRecvEvent(index.ToString(), (int)PalletizeEventType.MATERIALTAKE_PLAT_CHECK);

            #region 置料到平台
            List<CoordSystem> coords = new List<CoordSystem>();
            if (index == _leftPlat.PlatName)//左平台取料
            {
                coords = _sysLRParam.LeftPlaInPos;
                _PlatOneState = PlatState.PCB_TASK_MATERIAL_PLACEMENT;
            }
            else if (index == _rightPlat.PlatName)
            {
                coords = _sysLRParam.RightPlaInPos;
                _PlatTwoState = PlatState.PCB_TASK_MATERIAL_PLACEMENT;
            }
            //临时开发逻辑
            if (_systemParam.DischargeType == Model.Enum.TrayTran.DischargeTypeEnum.EX_FIXTURE2_TRANSPORT)
            {
                uint io = 0;
                ret = motion.GetInput(_systemIO.Input.TransportPlat.index, ref io, ref err);
                if (io == 1)
                {
                    //判定中转平台是否有料
                    ret = MaterialByTransport(index, coords, turn, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    ret = MaterialByOut(index, coords, turn, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }
            else
            {
                ret = MaterialPlacement(index, coords, turn, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            PlatInCnt++;
            if (PlatInCnt == coords.Count)
            {
                PlatInCnt = 0;
                //置料后检测
                OnRecvEvent(index.ToString(), (int)PalletizeEventType.MATERIALTAKE_CHECK);
                OnRecvEvent(index.ToString(), (int)PalletizeEventType.MATERIALTAKE_CHECK_BY_DETECTOR);

                ret = ZAxisSafeFun(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                if (index == _rightPlat.PlatName)//左平台取料
                {
                    _feedState = PalletizeFeedState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE;
                }
                else if (index == _leftPlat.PlatName)
                {
                    _feedState = PalletizeFeedState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE;
                }

                //刷新状态 来料任务状态
                if (!_systemParam.PassMode)
                {
                    if (index == _leftPlat.PlatName)
                    {
                        if (_materialFail || MaterialState)
                        {
                            _PlatOneState = PlatState.IDEL;
                        }
                        else
                        {
                            _PlatOneState = PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE;
                            _leftPlat.TransferLoadComplete();
                        }
                    }
                    else if (index == _rightPlat.PlatName)
                    {
                        if (_materialFail || MaterialState)
                        {
                            _PlatTwoState = PlatState.IDEL;
                        }
                        else
                        {
                            _PlatTwoState = PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE;
                            _rightPlat.TransferLoadComplete();
                        }
                    }
                }
                else
                {
                    if (index == _leftPlat.PlatName)
                    {
                        if (_materialFail || MaterialState)
                        {
                            _PlatOneState = PlatState.IDEL;
                            _leftPlat.CurrPlatSatus = Seprays.Platform.PlatState.Idel;
                        }
                        else
                        {
                            _PlatOneState = PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE;
                            _leftPlat.CurrPlatSatus = Seprays.Platform.PlatState.Complete;
                        }
                    }
                    else if (index == _rightPlat.PlatName)
                    {
                        if (_materialFail || MaterialState)
                        {
                            _PlatTwoState = PlatState.IDEL;
                            _rightPlat.CurrPlatSatus = Seprays.Platform.PlatState.Idel;
                        }
                        else
                        {
                            _PlatTwoState = PlatState.PCB_TASK_MATERIAL_PLACEMENT_COMPLETE;
                            _rightPlat.CurrPlatSatus = Seprays.Platform.PlatState.Complete;
                        }
                    }
                }

            }
            #endregion 置料到平台
            _state = TaskState.STANDBY;
            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }

        /// <summary>
        /// 出料取料
        /// </summary>
        /// <param name="platIndex"></param>
        /// <param name="index"></param>
        /// <param name="turn"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public override bool MaterialTakeTask(int platIndex, int index, ref bool turn, ref int err)
        {
            bool ret = true;
            err = 0;
            turn = false;
            float upPos = 0;
            int repeatCnt = 0;
            _state = TaskState.WORK;
            _dischargeState = PalletizeDischargeState.PCB_TASK_MATERIAL;
            //出料取料
            CoordSystem coord = new CoordSystem();
            if (platIndex == _leftPlat.PlatName)
            {
                coord = _sysLRParam.LeftPlaOutPos[index];
                _PlatOneState = PlatState.PCB_TASK_PLAT_OUT;
            }
            else if (platIndex == _rightPlat.PlatName)
            {
                coord = _sysLRParam.RightPlaOutPos[index];
                _PlatTwoState = PlatState.PCB_TASK_PLAT_OUT;
            }
            //先把Z轴上升
            ret = motion.Move(coord.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //移动到平台取料点 
            //如果存在MY轴和MR轴 先在安全工作范围内旋转R轴  当前逻辑不满足所有设备 后面有新的需求后需要重载
            if (coord.MX.enable && coord.MR.enable && coord.MY.enable)
            {
                bool rotateR = false;
                ret = SafetyMoveLogic(coord, _systemParam.WorkPos_MX, _systemParam.WorkPos_MY,
                            _systemParam.SafeRevolve_MX, _systemParam.SafeRevolve_MY, ref rotateR, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                if (rotateR)
                {
                    //判定到达位置
                    float targetPos_MX = 0;
                    float targetPos_MY = 0;
                    if (platIndex == _leftPlat.PlatName)
                    {
                        targetPos_MX = _systemParam.WorkPos_MX > coord.MX.pos ? _systemParam.WorkPos_MX : coord.MX.pos;
                        targetPos_MY = _systemParam.SafeRevolve_MY < coord.MY.pos ? _systemParam.SafeRevolve_MY : coord.MY.pos;

                    }
                    else if (platIndex == _rightPlat.PlatName)
                    {
                        targetPos_MX = _systemParam.SafeRevolve_MX < coord.MX.pos ? _systemParam.SafeRevolve_MX : coord.MX.pos;
                        targetPos_MY = _systemParam.SafeRevolve_MY < coord.MY.pos ? _systemParam.SafeRevolve_MY : coord.MY.pos;
                    }
                    //旋转R轴
                    int[] axisList = { coord.MX.num, coord.MY.num, /*coord.MR.num, */coord.Y.num };
                    float[] posList = { targetPos_MX, targetPos_MY, /*coord.MR.pos ,*/ coord.Y.pos };

                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    ret = motion.Move(coord.MR.num, coord.MR.pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MR.num, coord.MR.pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }

            if (coord.MY.enable)
            {
                int[] axisList = { coord.MX.num, coord.MY.num, coord.Y.num };
                float[] posList = { coord.MX.pos, coord.MY.pos, coord.Y.pos };

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else if (coord.Y.enable)
            {
                int[] axisList = { coord.MX.num, coord.Y.num };
                float[] posList = { coord.MX.pos, coord.Y.pos };

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else
            {
                ret = motion.Move(coord.MX.num, coord.MX.pos, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = motion.WaitAxis(coord.MX.num, coord.MX.pos, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            //打开夹爪2026083
            ret = SwitchCJState(false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }


            //添加盖板防呆
            if (platIndex == _leftPlat.PlatName)
            {
                if (!_leftPlat.IsOpen())
                {
                    ret = _leftPlat.CoverUp(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = _leftPlat.CoverOpen(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }
            else if (platIndex == _rightPlat.PlatName)
            {
                if (!_rightPlat.IsOpen())
                {
                    ret = _rightPlat.CoverUp(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = _rightPlat.CoverOpen(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
            }
        REPEAT:
            //下降移载气缸
            ret = SwitchPalletizeOut(false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            ////下降到指定位置 减速慢行
            ////Z轴下降到减速位置 这里的位置需要确认
            //float decPos = coord.MZ.pos > _systemParam.PcbTakeDecPos_MZ ? coord.MZ.pos - _systemParam.PcbTakeDecPos_MZ : coord.MZ.pos;

            //ret = motion.Move(coord.MZ.num, decPos, true, ref err);
            //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //ret = motion.WaitAxis(coord.MZ.num, decPos, 0.1f, ref err);
            //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            ////LightingControlAndBuzzerAction?.Invoke(false, true, false, 0);
            //// Z轴减速运动到位
            //AxisParameter parameter = new AxisParameter();
            //parameter.speed = _systemParam.PcbDecSpeed_MZ;
            //ret = motion.Move(coord.MZ.num, parameter, coord.MZ.pos, true, ref err);
            //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //ret = motion.WaitAxis(coord.MZ.num, coord.MZ.pos, 0.1f, ref err);
            //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }


            //出料取料不需要慢速下降
            ret = motion.Move(coord.MZ.num, coord.MZ.pos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, coord.MZ.pos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            string[] VacuumList = GetVacuumList(coord.vacuumNum);//coord.vacuumNum.Split(',');

            List<int> Vacuum = new List<int>();
            //打开真空吸嘴
            for (int j = 0; j < VacuumList.Length; j++)
            {
                if (_systemParam.NotDropWaste && Convert.ToInt32(VacuumList[j]) == 0)
                {
                    continue;
                }
                Vacuum.Add(Convert.ToInt32(VacuumList[j]));
                //关闭真空破
                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err, true);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                //打开真空吸
                ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), true, ref err, true);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            outVaccum = Vacuum.ToArray();
            Thread.Sleep(_systemParam.VacuumOpenTime * 100);

            //缓速上升
            AxisParameter parameter = new AxisParameter();
            upPos = coord.MZ.pos > _systemParam.PcbTakeDecPos_MZ ? coord.MZ.pos - _systemParam.PcbTakeDecPos_MZ : 0;
            //缓速上升
            parameter = new AxisParameter();
            parameter.speed = _systemParam.PcbDecSpeed_MZ;
            ret = motion.Move(coord.MZ.num, parameter, upPos, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, upPos, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }


            //检测吸板是否成功
            uint ioValue = 0;

            //获取真空编号 
            for (int j = 0; j < VacuumList.Length; j++)
            {
                if (_systemParam.NotDropWaste && Convert.ToInt32(VacuumList[j]) == 0)
                {
                    continue;
                }
                ioValue = 0;
                ret = CheckVacuum(Convert.ToInt32(VacuumList[j]), ref ioValue, ref err, true);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                if (ioValue != 1)
                {
                    err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                    MyLog.ErrLog(" ERR:" + err + "真空: " + Convert.ToInt32(VacuumList[j]));
                    break;
                }
            }


            //吸板失败逻辑
            if (err == (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed)
            {
                if (_systemParam.iAxisCJ != -1)
                {
                    _systemParam.PcbTaskFailAgain = false;  //有夹爪轴强制禁止重新取料
                    repeatCnt = 2;
                    MyLog.TLog("SingleSuction", "MaterialByOut", err, "有夹爪轴强制禁止重新取料");
                }
                if (_systemParam.PcbTaskFailAgain && repeatCnt == 0)
                {
                    //下降移载气缸
                    ret = SwitchPalletizeOut(false, ref err);
                    if (!ret) goto ERR;

                    //下降到指定位置 减速慢行
                    //Z轴下降到减速位置 这里的位置需要确认
                    float decPos = coord.MZ.pos > _systemParam.PcbTakeDecPos_MZ ? coord.MZ.pos - _systemParam.PcbTakeDecPos_MZ : coord.MZ.pos;

                    ret = motion.Move(coord.MZ.num, decPos, true, ref err);
                    if (!ret) goto ERR;
                    ret = motion.WaitAxis(coord.MZ.num, decPos, 0.1f, ref err);
                    if (!ret) goto ERR;

                    //LightingControlAndBuzzerAction?.Invoke(false, true, false, 0);
                    // Z轴减速运动到位
                    parameter = new AxisParameter();
                    parameter.speed = _systemParam.PcbDecSpeed_MZ;
                    ret = motion.Move(coord.MZ.num, parameter, coord.MZ.pos, true, ref err);
                    if (!ret) goto ERR;
                    ret = motion.WaitAxis(coord.MZ.num, coord.MZ.pos, 0.1f, ref err);
                    if (!ret) goto ERR;

                    //关闭真空
                    for (int j = 0; j < VacuumList.Length; j++)
                    {
                        if (_systemParam.NotDropWaste && Convert.ToInt32(VacuumList[j]) == 0)
                        {
                            continue;
                        }
                        //关闭真空吸
                        ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), false, ref err, true);
                        if (!ret) goto ERR;
                        Thread.Sleep(_systemParam.VacuumOpenTime * 100);
                        //打开真空破
                        ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), true, ref err, true);
                        if (!ret) goto ERR;
                        Thread.Sleep(_systemParam.VacuumOpenTime * 100);
                        //关闭真空破
                        ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err, true);
                        if (!ret) goto ERR;
                    }
                    Thread.Sleep(_systemParam.VacuumOpenTime * 100);

                    upPos = coord.MZ.pos > _systemParam.PcbTakeDecPos_MZ ? coord.MZ.pos - _systemParam.PcbTakeDecPos_MZ : 0;
                    //缓速上升
                    parameter = new AxisParameter();
                    parameter.speed = _systemParam.PcbDecSpeed_MZ;
                    ret = motion.Move(coord.MZ.num, parameter, upPos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = motion.WaitAxis(coord.MZ.num, upPos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    OnRecvEvent(Lang.T("出料取料失败,是否再复吸一次？如果选择复吸，请确认板子状态，防止压坏板！"), (int)PalletizeEventType.MATERIALTAKE_FAIL);

                    repeatCnt = 1;
                    goto REPEAT;
                }
                else
                {
                    OnRecvEvent(Lang.T("打开报警"), (int)PalletizeEventType.OPEN_BUZZER);
                    if (repeatCnt <= 1)
                    {
                        //下降移载气缸
                        ret = SwitchPalletizeOut(false, ref err);
                        if (!ret) goto ERR;

                        //下降到指定位置 减速慢行
                        //Z轴下降到减速位置 这里的位置需要确认
                        float decPos = coord.MZ.pos > _systemParam.PcbTakeDecPos_MZ ? coord.MZ.pos - _systemParam.PcbTakeDecPos_MZ : coord.MZ.pos;

                        ret = motion.Move(coord.MZ.num, decPos, true, ref err);
                        if (!ret) goto ERR;
                        ret = motion.WaitAxis(coord.MZ.num, decPos, 0.1f, ref err);
                        if (!ret) goto ERR;

                        //LightingControlAndBuzzerAction?.Invoke(false, true, false, 0);
                        // Z轴减速运动到位
                        parameter = new AxisParameter();
                        parameter.speed = _systemParam.PcbDecSpeed_MZ;
                        ret = motion.Move(coord.MZ.num, parameter, coord.MZ.pos, true, ref err);
                        if (!ret) goto ERR;
                        ret = motion.WaitAxis(coord.MZ.num, coord.MZ.pos, 0.1f, ref err);
                        if (!ret) goto ERR;


                        OnRecvEvent(Lang.T("出料取料失败,是否再复吸一次？如果选择复吸，请确认板子状态，防止压坏板！"), (int)PalletizeEventType.MATERIALTAKE_FAIL);

                        //关闭真空
                        for (int j = 0; j < VacuumList.Length; j++)
                        {
                            if (_systemParam.NotDropWaste && Convert.ToInt32(VacuumList[j]) == 0)
                            {
                                continue;
                            }
                            //关闭真空吸
                            ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), false, ref err, true);
                            if (!ret) goto ERR;
                            Thread.Sleep(_systemParam.VacuumOpenTime * 100);
                            //关闭真空破
                            ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), true, ref err, true);
                            if (!ret) goto ERR;
                            Thread.Sleep(_systemParam.VacuumOpenTime * 100);
                            //关闭真空破
                            ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err, true);
                            if (!ret) goto ERR;

                        }
                        Thread.Sleep(_systemParam.VacuumOpenTime * 100);

                        upPos = coord.MZ.pos > _systemParam.PcbTakeDecPos_MZ ? coord.MZ.pos - _systemParam.PcbTakeDecPos_MZ : 0;
                        //缓速上升
                        parameter = new AxisParameter();
                        parameter.speed = _systemParam.PcbDecSpeed_MZ;
                        ret = motion.Move(coord.MZ.num, parameter, upPos, true, ref err);
                        if (!ret) goto ERR;
                        ret = motion.WaitAxis(coord.MZ.num, upPos, 0.1f, ref err);
                        if (!ret) goto ERR;

                        repeatCnt = 2;
                        goto REPEAT;
                    }
                    else if (repeatCnt == 2)
                    {
                        //下降移载气缸
                        ret = SwitchPalletizeOut(false, ref err);
                        if (!ret) goto ERR;

                        //下降到指定位置 减速慢行
                        //Z轴下降到减速位置 这里的位置需要确认
                        float decPos = coord.MZ.pos > _systemParam.PcbTakeDecPos_MZ ? coord.MZ.pos - _systemParam.PcbTakeDecPos_MZ : coord.MZ.pos;

                        ret = motion.Move(coord.MZ.num, decPos, true, ref err);
                        if (!ret) goto ERR;
                        ret = motion.WaitAxis(coord.MZ.num, decPos, 0.1f, ref err);
                        if (!ret) goto ERR;

                        // Z轴减速运动到位
                        parameter = new AxisParameter();
                        parameter.speed = _systemParam.PcbDecSpeed_MZ;
                        ret = motion.Move(coord.MZ.num, parameter, coord.MZ.pos, true, ref err);
                        if (!ret) goto ERR;
                        ret = motion.WaitAxis(coord.MZ.num, coord.MZ.pos, 0.1f, ref err);
                        if (!ret) goto ERR;

                        //关闭真空
                        for (int j = 0; j < VacuumList.Length; j++)
                        {
                            //关闭真空吸
                            ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), false, ref err, true);
                            if (!ret) goto ERR;
                            Thread.Sleep(_systemParam.VacuumOpenTime * 100);
                            //关闭真空破
                            ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), true, ref err, true);
                            if (!ret) goto ERR;
                            Thread.Sleep(_systemParam.VacuumOpenTime * 100);
                            //关闭真空破
                            ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err, true);
                            if (!ret) goto ERR;
                        }

                        Thread.Sleep(_systemParam.VacuumOpenTime * 100);

                        //上升Z轴
                        ret = motion.Move(coord.MZ.num, 0, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                        //上升移载出料气缸
                        ret = SwitchPalletizeOut(true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                        OnRecvEvent(Lang.T("打开报警"), (int)PalletizeEventType.OPEN_BUZZER);
                        string msg = Lang.T("左平台出料取料真空异常，请打开安全门手动出料，点YES后机台将停机");
                        if (platIndex == _rightPlat.PlatName)
                        {
                            msg = Lang.T("右平台出料取料真空异常，请打开安全门手动出料，点YES后机台将停机");
                        }
                        OnRecvEvent(msg, (int)PalletizeEventType.MATERIALTAKE_FAIL);

                        goto ERR;
                    }

                }
            }

            //LightingControlAndBuzzerAction?.Invoke(false, true, false, 0);
            //上升Z轴
            ret = motion.Move(coord.MZ.num, 0, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //上升移载出料气缸
            ret = SwitchPalletizeOut(true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //检测吸板是否成功
            ioValue = 0;
            //获取真空编号 
            for (int j = 0; j < VacuumList.Length; j++)
            {
                if (_systemParam.NotDropWaste && Convert.ToInt32(VacuumList[j]) == 0) continue;
                ioValue = 0;
                ret = CheckVacuum(Convert.ToInt32(VacuumList[j]), ref ioValue, ref err, true);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                if (ioValue != 1)
                {
                    err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                    break;
                }
            }

            if (err == (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed)
            {
                OnRecvEvent(Lang.T("打开报警"), (int)PalletizeEventType.OPEN_BUZZER);
                string msg = Lang.T("左平台出料取料真空异常，请打开安全门手动出料，点YES后机台将停机");
                if (platIndex == _rightPlat.PlatName)
                {
                    msg = Lang.T("右平台出料取料真空异常，请打开安全门手动出料，点YES后机台将停机");
                }
                OnRecvEvent(msg, (int)PalletizeEventType.MATERIALTAKE_FAIL);
                turn = true;
                err = 0;
                OnRecvEvent(Lang.T("关闭报警"), (int)PalletizeEventType.CLOSE_BUZZER);
            }

            //判断当前笔画是否是废料笔画
            if (!_systemParam.NotDropWaste && index + 1 == _sysLRParam.WasteNum && !_systemParam.OutFirst_IX)
            {
                ret = Drop(platIndex, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            if (_sysLRParam.UserCarrVisionChk)
            {
                ret = CarrVisionChk(platIndex, ref err);
            }
            string strMsg = "";
            bool rst = CheckVisionRst(ref strMsg);

            if (!rst && !_sysLRParam.CarrVisionNgGoNgBox)
                ret = MoveToPcbaOut(0, ref err, false);
            else
                ret = MoveToPcbaOut(0, ref err);



            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            if (platIndex == _leftPlat.PlatName)
            {
                if (index + 1 == _sysLRParam.LeftPlaOutPos.Count)
                {
                    _PlatOneState = PlatState.PCB_TASK_PLAT_OUT_COMPLETE;
                    _leftPlat.TakeCompleted();
                    OnRecvEvent("出料取料-左平台状态变更", (int)PalletizeEventType.PALLETIZE_LOG);
                }
            }
            else if (platIndex == _rightPlat.PlatName)
            {
                if (index + 1 == _sysLRParam.RightPlaOutPos.Count)
                {
                    _PlatTwoState = PlatState.PCB_TASK_PLAT_OUT_COMPLETE;
                    _rightPlat.TakeCompleted();
                    OnRecvEvent("出料取料-右平台状态变更", (int)PalletizeEventType.PALLETIZE_LOG);
                }
            }
            _state = TaskState.STANDBY;

            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }

        /// <summary>
        /// 出料任务
        /// </summary>
        /// <param name="index"></param>
        /// <param name="turn"></param>
        /// <param name="waste">指定丢废料笔数</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public override bool PcbaOutTask(int platIndex, int index, bool turn, ref int err)
        {
            bool ret = true;
            err = 0;
            platOutComplete = false;
            index = outIndex;
            _state = TaskState.WORK;
            _dischargeState = PalletizeDischargeState.PCB_TASK_OUT;
            _dischargeTrackState = DischargeState.DOWN_PCB_OUT_HAVEPROD;
            int cnt = 0;
            if(platIndex == _leftPlat.PlatName)
            {
                cnt = _sysLRParam.LeftPlaOutPos.Count;
            }
            else if (platIndex == _rightPlat.PlatName)
            {
                cnt = _sysLRParam.RightPlaOutPos.Count;
            }
            //摆满盘功能暂时不添加提前取料等待逻辑
            if (_systemParam.Plateful)
            {
                ret = PalletizeForPlateful(platIndex, turn, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else
            {
                if (_systemParam.PassMode)
                {
                    string[] VacuumList = GetVacuumList(_sysLRParam.PosIn.vacuumNum);

                    List<int> Vacuum = new List<int>();
                    //打开真空吸嘴
                    for (int j = 0; j < VacuumList.Length; j++)
                    {
                        Vacuum.Add(Convert.ToInt32(VacuumList[j]));
                    }
                    outVaccum = Vacuum.ToArray();

                    ret = PalletizePcb(platIndex, turn, outVaccum, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }
                else
                {
                    //添加兼容多取多放逻辑
                    for (int i = 0; i < cnt; i++)
                    {

                        if (RunStopFlag)
                        {
                            return true;
                        }
                        if (i == 0 && turn)
                        {
                            ;
                        }
                        else
                        {
                            turn = false;
                            MaterialTakeTask(platIndex, i, ref turn, ref err);
                        }
                        ret = PalletizePcb(platIndex, turn, outVaccum, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (!_systemParam.NotDropWaste && i + 1 == _sysLRParam.WasteNum && _systemParam.OutFirst_IX)
                        {
                            ret = Drop(platIndex, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        //判定出料条件
                    }
                }
             
            }
            _state = TaskState.STANDBY;
            _dischargeState = PalletizeDischargeState.PCB_TASK_OUT_COMPLETE;
            return true;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }

        /// <summary>
        /// 入料吸附
        /// </summary>
        /// <param name="isOpen"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public override bool FeedVacuumAdsorption(bool isOpen, ref int err)
        {
            //当前功能可能需要根据设备进行重载
            err = 0;
            bool ret = true;


            for (int i = 1; i <= _systemParam.VacuumGroupQty; i++)
            {
                //关闭真空破
                ret = SwitchVacuumBreak(Convert.ToInt32(i), false, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }

            if (isOpen)
            {
                for (int i = 1; i <= _systemParam.VacuumGroupQty; i++)
                {
                    //打开真空吸
                    ret = SwitchVacuumSuction(Convert.ToInt32(i), true, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            else
            {
                for (int i = 1; i <= _systemParam.VacuumGroupQty; i++)
                {
                    //关闭真空吸
                    ret = SwitchVacuumSuction(Convert.ToInt32(i), false, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }


                for (int i = 1; i <= _systemParam.VacuumGroupQty; i++)
                {
                    //打开真空破
                    ret = SwitchVacuumBreak(Convert.ToInt32(i), false, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                Thread.Sleep(_systemParam.PcbInVacuumCloseTime * 100);
                for (int i = 1; i <= _systemParam.VacuumGroupQty; i++)
                {
                    //关闭真空破
                    ret = SwitchVacuumBreak(Convert.ToInt32(i), false, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            return ret;
        }

        /// <summary>
        /// 基板吸附
        /// </summary>
        /// <param name="isOpen"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public override bool OutputMaterialVacuumAdsorption(bool isOpen, ref int err)
        {
            //当前功能可能需要根据设备进行重载
            err = 0;
            bool ret = true;


            for (int i = 1; i <= _systemParam.OutVacuumGroupQty; i++)
            {
                //关闭真空破
                ret = SwitchVacuumBreak(Convert.ToInt32(i), false, ref err, true);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }

            if (isOpen)
            {
                for (int i = 1; i <= _systemParam.OutVacuumGroupQty; i++)
                {
                    //打开真空吸
                    ret = SwitchVacuumSuction(Convert.ToInt32(i), true, ref err, true);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            else
            {
                for (int i = 1; i <= _systemParam.OutVacuumGroupQty; i++)
                {
                    //关闭真空吸
                    ret = SwitchVacuumSuction(Convert.ToInt32(i), false, ref err, true);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }


                for (int i = 1; i <= _systemParam.OutVacuumGroupQty; i++)
                {
                    //打开真空破
                    ret = SwitchVacuumBreak(Convert.ToInt32(i), false, ref err, true);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                Thread.Sleep(_systemParam.PcbOutVacuumCloseTime * 100);
                for (int i = 1; i <= _systemParam.OutVacuumGroupQty; i++)
                {
                    //关闭真空破
                    ret = SwitchVacuumBreak(Convert.ToInt32(i), false, ref err, true);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }

            return true;
        }
        #endregion
    }
}
