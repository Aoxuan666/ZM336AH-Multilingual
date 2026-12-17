using Seprays.Model.Localization;
using Seprays.Core;
using Seprays.Core.Control;
using Seprays.Core.IOManage;
using Seprays.Core.ProjectFile;
using Seprays.CropTask;
using Seprays.Motion;
using Seprays.Motion.DeltaMotion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Seprays.Palletize
{
    public  class PalletizeTask : IPalletize
    {
        private TaskState _state = TaskState.IDEL;
        private PalletizeState _palletizeState = PalletizeState.IDEL;
        private PlatState _leftPlat = PlatState.IDEL;
        private PlatState _rightPlat = PlatState.IDEL;
        //移载 任务状态
        public TaskState State { get { return _state; } }
        //移载 当前运行位置状态
        public PalletizeState palletizeState { get { return _palletizeState; } }

        //方便上层判断优先哪个平台开始出料
        public PlatState LeftPlat { get { return _leftPlat; } }
        public PlatState RightPlat { get { return _rightPlat; } }


        //移载数据档案
        public LRParam param { get { return _sysPa; } set { _sysPa = value; } }

        private InputIO _inputIO = new InputIO();

        private OutputIO _outputIO = new OutputIO();

        private SystemIO _systemIO;
        private SystemParam _systemParam;

        ////移载输入IO 
        //public InputIO Input { get { return _inputIO; } set { _inputIO = value; } }

        ////移载输出IO 
        //public OutputIO Output { get { return _outputIO; } set { _outputIO = value; } }

        private bool _pasue = false;
        private bool _emerg = false;
        private AutoResetEvent pauseEvent = new AutoResetEvent(false);

        //出料取料索引
        private int platOutIndex = 0;
        //出料摆盘索引
        private int outIndex = 0;
        //出料真空索引
        private int outVacuumIndex = 0;

        private bool HavePcb = false;




        private LRParam _sysPa;
        private IZMSeries motion;
        private IZMSeries plc;
        private bool init = false;
        public bool Isinit
        {
            get { return init; }
            set { init = value; }
        }
        private int PlatInCnt = 0;


        public virtual bool Init(LRParam param,SystemParam systemParam,SystemIO systemIo, IZMSeries series, IZMSeries PLC,ref int err)
        {
            err = 0;
            bool ret = true;
            _sysPa = param;
            _systemParam = systemParam;
            _systemIO = systemIo;
            init = true;
            motion = series;
            plc = PLC;
            //初始化移栽档案
            InitPalletizeLRParam();
            //初始化IO
            InitPalletizeIO();
            //使能移载轴
            ret = EnablePalletizeAxis(ref err);

            //废料真空
            if (_sysPa.WasteNum == null)
            {
                _sysPa.WasteNum = 1;
            }

            _sysPa.PcbDownDecPos = 3;
            _sysPa.PcbDownDecSpeed = 10;
            _sysPa.PcbUpDecPos = 3;
            _sysPa.PcbUpDecSpeed = 10;
            _sysPa.VacuumTime = 500;

            return ret;
        }

        /// <summary>
        /// 初始化移栽各点位基础数据
        /// </summary>
        private void InitPalletizeLRParam()
        {
            //第一次创建档案情况下
            if (_sysPa.LeftPlaInPos == null)
            {
                CoordSystem coord = new CoordSystem();
                AxisPos axis = new AxisPos();
                axis.num = _systemParam.iAxisMX;
                axis.pos = _systemParam.PcbInPos_MX;
                axis.enable = _systemParam.iAxisMX == -1 ? false : true; ;
                coord.MX = axis;
         
                axis.num = _systemParam.iAxisMY;
                axis.pos = _systemParam.PcbInPos_MY;
                axis.enable = _systemParam.iAxisMY == -1 ? false : true;
                coord.MY = axis;

                axis.num = _systemParam.iAxisMZ;
                axis.pos = _systemParam.PcbInPos_MZ;
                axis.enable = _systemParam.iAxisMZ == -1 ? false : true;
                coord.MZ = axis;

                axis.num = _systemParam.iAxisMR;
                axis.pos = _systemParam.PcbInPos_MR;
                axis.enable = _systemParam.iAxisMR == -1 ? false : true;
               coord.MR = axis;

                //入料
                _sysPa.PosIn = coord;

                //左废板边   废板边这里对应不同设备可能存在数据安全隐患 需要上层处理
                coord.MX.pos = _systemParam.WastePos_MX;
                coord.MY.pos = _systemParam.WastePos_MY;
                coord.MZ.pos = 0;
                coord.MR.pos = _systemParam.WastePos_MR;

                axis.num = _systemParam.iAxisY1;
                axis.pos = _systemParam.SafeLocationY1;
                axis.enable = _systemParam.iAxisY1 == -1 ? false : true;
                coord.Y = axis;


                _sysPa.LeftDropPos = coord;

                // 左平台置料
                coord.MX.pos = _systemParam.PcbPutPos_MX;
                coord.MY.pos = _systemParam.PcbPutPos_MY;
                coord.MZ.pos = _systemParam.PcbPutPos_MZ;
                coord.MR.pos = _systemParam.PcbPutPos_MR;
                _sysPa.LeftPlaInPos = new List<CoordSystem>();
                _sysPa.LeftPlaInPos.Add(coord);

                // 左平台取料
                coord.MX.pos = _systemParam.PcbTakePos_MX;
                coord.MY.pos = _systemParam.PcbTakePos_MY;
                coord.MZ.pos = _systemParam.PcbTakePos_MZ;
                coord.MR.pos = _systemParam.PcbTakePos_MR;
                _sysPa.LeftPlaOutPos = new List<CoordSystem>();
                _sysPa.LeftPlaOutPos.Add(coord);

                //右废板边   废板边这里对应不同设备可能存在数据安全隐患
                coord.MX.pos = _systemParam.WastePos_MX;
                coord.MY.pos = _systemParam.WastePos_MY;
                coord.MZ.pos = 0;
                coord.MR.pos = _systemParam.WastePos_MR;

                if(_systemParam.iAxisY2 != -1)
                {
                    axis.num = _systemParam.iAxisY2;
                    axis.pos = _systemParam.SafeLocationY2;
                    axis.enable = _systemParam.iAxisY2 == -1 ? false : true;
                    coord.Y = axis;
                }
                _sysPa.RightDropPos = coord;

                // 右平台置料  这中也存在风险 
                coord.MX.pos = _systemParam.PcbPutPos2_MX;
                coord.MY.pos = _systemParam.PcbPutPos2_MY;
                coord.MZ.pos = _systemParam.PcbPutPos_MZ;
                coord.MR.pos = _systemParam.PcbPutPos2_MR;
                _sysPa.RightPlaInPos = new List<CoordSystem>();
                _sysPa.RightPlaInPos.Add(coord);

                // 右平台取料  这中也存在风险
                coord.MX.pos = _systemParam.PcbTakePos2_MX;
                coord.MY.pos = _systemParam.PcbTakePos2_MY;
                coord.MZ.pos = _systemParam.PcbTakePos_MZ;
                coord.MR.pos = _systemParam.PcbTakePos2_MR;
                _sysPa.RightPlaOutPos = new List<CoordSystem>();
                _sysPa.RightPlaOutPos.Add(coord);

                //第一出料位
                coord.MX.pos = _systemParam.PcbOutPos_MX;
                coord.MY.pos = _systemParam.PcbOutPos_MY;
                coord.MZ.pos = 0;
               coord.MR.pos = _systemParam.PcbOutPos_MR;
                _sysPa.LeftOutPos = new List<CoordSystem>();
                _sysPa.LeftOutPos.Add(coord);

                //第二出料位
                coord.MX.pos = _systemParam.PcbOutPos_MX + _systemParam.PcbOutCompensate_MX;
                coord.MY.pos = _systemParam.PcbOutPos_MY + _systemParam.PcbOutCompensate_MY; 
                coord.MZ.pos = 0;
               coord.MR.pos = _systemParam.PcbOutPos_MR ;
                _sysPa.RightOutPos = new List<CoordSystem>();
                _sysPa.RightOutPos.Add(coord);

                //NG料位-暂时没有开发当前功能
                _sysPa.NGPos = new List<CoordSystem>();
                _sysPa.NGPos.Add(coord);

                //if (globalStatic.rightParameter != null)
                //{
                //    globalStatic.rightParameter.PosIn = _sysPa.PosIn;
                //    //这个数据存在风险 不能适配所有的设备类型 需要在移栽界面进行二次数据处理
                //    globalStatic.rightParameter.LeftDropPos= _sysPa.LeftDropPos;
                //    globalStatic.rightParameter.RightDropPos = _sysPa.RightDropPos;

                //    globalStatic.rightParameter.LeftPlaInPos = _sysPa.LeftPlaInPos;
                //    globalStatic.rightParameter.RightPlaInPos = _sysPa.RightPlaInPos;

                //    globalStatic.rightParameter.LeftPlaOutPos = _sysPa.LeftPlaOutPos;
                //    globalStatic.rightParameter.RightPlaOutPos = _sysPa.RightPlaOutPos;

                //    globalStatic.rightParameter.LeftOutPos = _sysPa.LeftOutPos;
                //    globalStatic.rightParameter.RightOutPos = _sysPa.RightOutPos;

                //    globalStatic.rightParameter.NGPos = _sysPa.NGPos;
                //}
            }
        }

        /// <summary>
        /// 初始化IO  
        /// </summary>
        private void InitPalletizeIO()
        {
            _outputIO = new OutputIO(); //看后期考虑是否可以不要当前移载中自定义的 输入、输出IO 
            _outputIO.PcbInUp = _systemIO.Output.PcbInUp ;

            _outputIO.PcbInDown = _systemIO.Output.PcbInDown; 
            _outputIO.PcbOutUp = _systemIO.Output.PcbOutUp;
            _outputIO.PcbOutDown = _systemIO.Output.PcbOutDown;

            _outputIO.TakeBoardOpen = _systemIO.Output.TakeBoardOpen;
            _outputIO.TakeBoardClose = _systemIO.Output.TakeBoardClose;
            _outputIO.TakePcbOpen1 = _systemIO.Output.TakePcbOpen1;
            _outputIO.TakePcbOpen2 = _systemIO.Output.TakePcbOpen2;
            _outputIO.TakePcbClose1 = _systemIO.Output.TakePcbClose1;
            _outputIO.TakePcbClose2 = _systemIO.Output.TakePcbClose2;

            //部分机型真空是区分开的
            _outputIO.PushPcbOpen1 = _systemIO.Output.TakePcbOpen3;
            _outputIO.PushPcbOpen2 = _systemIO.Output.TakePcbOpen4;
            _outputIO.PushPcbClose1 = _systemIO.Output.TakePcbClose3;
            _outputIO.PushPcbClose2 = _systemIO.Output.TakePcbClose4;

            _inputIO = new InputIO();
            _inputIO.PcbInUp = _systemIO.Input.PcbInUp;
            _inputIO.PcbInDown = _systemIO.Input.PcbInUp;
            _inputIO.PcbOutUp = _systemIO.Input.PcbOutUp;
            _inputIO.PcbOutDown = _systemIO.Input.PcbOutDown;

            _inputIO.TakeBoard = _systemIO.Input.TakeBoard;
            _inputIO.TakePcb1 = _systemIO.Input.TakePcb1;
            _inputIO.TakePcb2 = _systemIO.Input.TakePcb2;

            _inputIO.PushPcb1 = _systemIO.Input.TakePcb3;
            _inputIO.PushPcb2 = _systemIO.Input.TakePcb4;

            _inputIO.PushPcb1 = _systemIO.Input.Palletize1;
            _inputIO.PushPcb2 = _systemIO.Input.Palletize2;

        }


        /// <summary>
        /// 获取移栽升降气缸状态
        /// </summary>
        /// <param name="state"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool GetCylinderState(ref bool state, ref int err)
        {

            //state true 代表都在上升状态 false 代表 不都是在上升状态
            state = true;
            uint io1 = 0;
            uint io2 = 0;
            bool ret = true;
            if (_systemIO.Input.PcbOutUp.enable)
            {
                ret = motion.GetInput(_systemIO.Input.PcbOutUp.index, ref io1, ref err);
                if (!ret) return false;
            }
            else
            {
                io1 = 1;
            }
            if (_systemIO.Input.PcbInUp.enable)
            {
                ret = motion.GetInput(_systemIO.Input.PcbInUp.index, ref io2, ref err);
                if (!ret) return false;
            }
            else
            {
                io2 = 1;
            }
            if (io1 != io2)
            {
                state = false;
            }
            if (io1 == 0 && io2 == 0)
            {
                state = false;
            }
            return true;
        }


        private bool EnablePalletizeAxis(ref int err)
        {
            bool ret = true;
            if (_systemIO.Output.EnableMX.enable)
            {
                ret = motion.SetOutput(_systemIO.Output.EnableMX.index, 1, ref err);
                if (!ret) return false;
            }
            if (_systemIO.Output.EnableMY.enable)
            {
                ret = motion.SetOutput(_systemIO.Output.EnableMY.index, 1, ref err);
                if (!ret) return false;
            }
            if (_systemIO.Output.EnableMZ.enable)
            {
                ret = motion.SetOutput(_systemIO.Output.EnableMZ.index, 1, ref err);
                if (!ret) return false;
            }
            if (_systemIO.Output.EnableMR.enable)
            {
                ret = motion.SetOutput(_systemIO.Output.EnableMR.index, 1, ref err);
                if (!ret) return false;
            }
            //待添加 MW轴

            return ret;
        }
        private int GetOutVacuum(int VacuumNum, bool open)
        {
            int value = -1;
            if (VacuumNum == 0)
            {
                if (open)
                {
                    value = _outputIO.TakeBoardOpen.index;
                }
                else
                {
                    value = _outputIO.TakeBoardClose.index;
                }
            }
            else if (VacuumNum == 1)
            {
                if (open)
                {
                    value = _outputIO.TakePcbOpen1.index;
                }
                else
                {
                    value = _outputIO.TakePcbClose1.index;
                }
            }
            else if (VacuumNum == 2)
            {
                if (open)
                {
                    value = _outputIO.TakePcbOpen2.index;
                }
                else
                {
                    value = _outputIO.TakePcbClose2.index;
                }
            }
            else if (VacuumNum == 3)
            {
                if (open)
                {
                    value = _outputIO.PushPcbOpen1.index;
                }
                else
                {
                    value = _outputIO.PushPcbClose1.index;
                }
            }
            else if (VacuumNum == 4)
            {
                if (open)
                {
                    value = _outputIO.PushPcbOpen2.index;
                }
                else
                {
                    value = _outputIO.PushPcbClose2.index;
                }
            }
            return value;
        }
        //这个方法要重写 后续需要总结一下设备真空设置
        private IOConfig GetInVacuum(int VacuumNum)
        {
            IOConfig value= null ;
            if (VacuumNum == 0)
            {
                value = _inputIO.TakeBoard;
            }
            else if (VacuumNum == 1)
            {
                value = _inputIO.TakePcb1;
            }
            else if (VacuumNum == 2)
            {

                value = _inputIO.TakePcb2;

            }
            else if (VacuumNum == 3)
            {

                value = _inputIO.PushPcb1;

            }
            else if (VacuumNum == 4)
            {

                value = _inputIO.PushPcb2;

            }
            return value;
        }

        //切换真空吸开关
        private bool SwitchVacuumSuction(int VacuumNum, bool open, ref int err)
        {
            bool ret = true; 
            int index = GetOutVacuum(VacuumNum, true);
            if (index == -1)
            {
                err = (int)SystemErr.Err_Palletize_Vacuum_Index_Failed;
                return false;
            }
            if (open)
            {
                ret = motion.SetOutput(index, 1, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                }
            }
            else
            {
                ret = motion.SetOutput(index, 0, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                }
            }

            return ret;
        }

        //切换真空破开关
        private bool SwitchVacuumBreak(int VacuumNum, bool open, ref int err)
        {
            bool ret = true;
            int index = GetOutVacuum(VacuumNum, false);
            if (index == -1)
            {
                err = (int)SystemErr.Err_Palletize_Vacuum_Index_Failed;
                return false;
            }
            if (index == -1)
            {
                err = (int)SystemErr.Err_Palletize_Vacuum_Index_Failed;
                return false;
            }
            if (open)
            {
                ret = motion.SetOutput(index, 1, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed;
                }
            }
            else
            {
                ret = motion.SetOutput(index, 0, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_PushPcb_Vacuum_Failed;
                }
            }

            return ret;
        }

        //检测取放板是否OK
        private bool CheckVacuum(int VacuumNum, ref uint value, ref int err)
        {
            if (_systemParam.TestMode) return true;
            bool ret = true;
            IOConfig basicIO = GetInVacuum(VacuumNum);
            if (basicIO == null)
            {
                err = (int)SystemErr.Err_Palletize_Vacuum_Index_Failed;
                return false;
            }
            if (basicIO.enable)
            {
                ret = motion.GetInput(basicIO.index, ref value, ref err);
            }
            return ret;
        }


        //切换移载具入料取料气缸升降
        public bool SwitchPalletizeIn(bool up, ref int err)
        {
            //判断当前气缸是否存在  带实现该方法
            bool ret = true;
            if (!_outputIO.PcbInDown.enable && !_outputIO.PcbInUp.enable)
            {
                return true;
            }
            if(_outputIO.PcbInDown.enable != _outputIO.PcbInUp.enable)
            {
                MessageWindow.ShowDialog(Lang.T("移载入料取料气缸升降IO设置有误，请确认一下IO参数配置文件?"), MessageButton.Yes);
                return false;
            }
        START:
            if (up)
            {
  
                ret = motion.SetOutput(_outputIO.PcbInDown.index, 0, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_PCBIN_UP_Failed;
                    return false;
                }
                ret = motion.SetOutput(_outputIO.PcbInUp.index, 1, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_PCBIN_UP_Failed;
                    return false;
                }


                //检测气缸是否到位  48 49 50 51

                uint io = 0;
                for (int i = 0; i < 1000; i++)
                {
                    if (_pasue)
                    {
                        ret = motion.SetOutput(_outputIO.PcbInDown.index, 0, ref err);
                        ret = ret = motion.SetOutput(_outputIO.PcbInUp.index, 0, ref err);
                        //阻塞
                        pauseEvent.WaitOne();
                        goto START;
                    }
                    if (_emerg)
                    {
                        goto ERR;
                    }
                    ret = motion.GetInput(_inputIO.PcbInUp.index, ref io, ref err);
                    if (!ret)
                    {
                        ret = false;
                        break;
                    }
                    if (io == 1) break;
                    Thread.Sleep(4);
                }

                if (ret)
                {
                    if (io == 0)
                    {
                        ret = false;
                        err = (int)SystemErr.Err_Palletize_PCBIN_UP_Failed;
                    }
                }
            }
            else
            {
                ret = motion.SetOutput(_outputIO.PcbInUp.index, 0, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_PCBIN_DOWN_Failed;
                    return false;
                }
                ret = motion.SetOutput(_outputIO.PcbInDown.index, 1, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_PCBIN_DOWN_Failed;
                    return false;
                }

                //检测气缸是否到位

                uint io = 0;
                for (int i = 0; i < 1000; i++)
                {
                    if (_pasue)
                    {
                        ret = motion.SetOutput(_outputIO.PcbInDown.index, 0, ref err);
                        ret = ret = motion.SetOutput(_outputIO.PcbInUp.index, 0, ref err);
                        //阻塞
                        pauseEvent.WaitOne();
                        goto START;
                    }
                    if (_emerg)
                    {
                        goto ERR;
                    }
                    ret = motion.GetInput(_inputIO.PcbInDown.index, ref io, ref err);
                    if (!ret)
                    {
                        ret = false;
                        break;
                    }
                    if (io == 1) break;
                    Thread.Sleep(4);
                }

                if (ret)
                {
                    if (io == 0)
                    {
                        ret = false;
                        err = (int)SystemErr.Err_Palletize_PCBIN_DOWN_Failed;
                    }
                }
            }
            return true;
        ERR:
            ret = false;
            return ret;
            //return true;
        }

        //切换移载具出料气缸升降
        public virtual  bool SwitchPalletizeOut(bool up, ref int err)
        {
            //判断当前气缸是否存在  待实现该方法
            bool ret = true;
            if (!_outputIO.PcbOutDown.enable && !_outputIO.PcbOutUp.enable)
            {
                return true;
            }
            if (_outputIO.PcbOutDown.enable != _outputIO.PcbOutUp.enable)
            {
                MessageWindow.ShowDialog(Lang.T("移载出料取料气缸升降IO设置有误，请确认一下IO参数配置文件?"), MessageButton.Yes);
                return false;
            }
        START:
            if (up)
            {
                ret = motion.SetOutput(_outputIO.PcbOutDown.index, 0, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_PCBOUT_UP_Failed;
                    return false;
                }
                ret = motion.SetOutput(_outputIO.PcbOutUp.index, 1, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_PCBOUT_UP_Failed;
                    return false;
                }

                //检测气缸是否到位
                uint io = 0;
                for (int i = 0; i < 1000; i++)
                {
                    if (_pasue)
                    {
                        ret = motion.SetOutput(_outputIO.PcbOutDown.index, 0, ref err);
                        ret = ret = motion.SetOutput(_outputIO.PcbOutUp.index, 0, ref err);
                        //阻塞
                        pauseEvent.WaitOne();
                        goto START;
                    }
                    if (_emerg)
                    {
                        goto ERR;
                    }
                    ret = motion.GetInput(_inputIO.PcbOutUp.index, ref io, ref err);
                    if (!ret)
                    {
                        ret = false;
                        break;
                    }
                    if (io == 1) break;
                    Thread.Sleep(4);
                }

                if (ret)
                {
                    if (io == 0)
                    {
                        ret = false;
                        err = (int)SystemErr.Err_Palletize_PCBOUT_UP_Failed;
                    }
                }
            }
            else
            {
                ret = motion.SetOutput(_outputIO.PcbOutUp.index, 0, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_PCBOUT_DOWN_Failed;
                    return false;
                }
                ret = motion.SetOutput(_outputIO.PcbOutDown.index, 1, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_Palletize_PCBOUT_DOWN_Failed;
                    return false;
                }

                //检测气缸是否到位
                uint io = 0;
                for (int i = 0; i < 1000; i++)
                {
                    if (_pasue)
                    {
                        ret = motion.SetOutput(_outputIO.PcbOutDown.index, 0, ref err);
                        ret = ret = motion.SetOutput(_outputIO.PcbOutUp.index, 0, ref err);
                        //阻塞
                        pauseEvent.WaitOne();
                        goto START;
                    }
                    if (_emerg)
                    {
                        goto ERR;
                    }
                    ret = motion.GetInput(_inputIO.PcbOutDown.index, ref io, ref err);
                    if (!ret)
                    {
                        ret = false;
                        break;
                    }
                    if (io == 1) break;
                    Thread.Sleep(4);
                }

                if (ret)
                {
                    if (io == 0)
                    {
                        ret = false;
                        err = (int)SystemErr.Err_Palletize_PCBOUT_DOWN_Failed;
                    }
                }
            }
            return true;
        ERR:
            ret = false;
            return ret;
            //return true;
        }

        //移载Z轴回零
        public bool ZAxisHomeFun(ref int err)
        {
            if (!init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                return false;
            }
            bool ret = true;
            if (_sysPa.SafePos.MZ.num != -1)
            {
                //Z轴回零必须先升起吸嘴气缸
                ret = SwitchPalletizeIn(true, ref err);
                if (!ret) return false;
                ret = SwitchPalletizeOut(true, ref err);
                if (!ret) return false;
                ret = motion.Home(_sysPa.SafePos.MZ.num, ref err);
            }
            return ret;
        }
        public bool ZAxisHomeWait(ref int err)
        {
            if (!init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                return false;
            }
            bool ret = true;
            if (_sysPa.SafePos.MZ.num != -1)
            {
                ret = motion.WaitAxis(_sysPa.SafePos.MZ.num, ref err);
            }
            return ret;
        }


        public bool RAxisHomeFun(ref int err)
        {
            if (!init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                return false;
            }
            bool ret = true;
            if (_sysPa.SafePos.MR.num != -1)
            {
                ret = motion.Home(_sysPa.SafePos.MR.num, ref err);
                if (!ret) return false;
            }
            return ret;
        }

        public bool RAxisHomeWait(ref int err)
        {
            if (!init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                return false;
            }
            bool ret = true;
            if (_sysPa.SafePos.MR.num != -1)
            {
                ret = motion.WaitAxis(_sysPa.SafePos.MR.num, ref err);
            }
            return ret;
        }

        public bool XAxisHomeFun(ref int err)
        {
            if (!init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                return false;
            }
            bool ret = true;
            if (_sysPa.SafePos.MX.num != -1)
            {
                ret = motion.Home(_sysPa.SafePos.MX.num, ref err);
                if (!ret) return false;
            }
            return ret;
        }
        public bool XAxisHomeWait(ref int err)
        {
            if (!init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                return false;
            }
            bool ret = true;
            if (_sysPa.SafePos.MX.num != -1)
            {
                ret = motion.WaitAxis(_sysPa.SafePos.MX.num, ref err);
            }
            return ret;
        }


        public bool YAxisHomeFun(ref int err)
        {
            if (!init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                return false;
            }
            bool ret = true;
            if (_sysPa.SafePos.MY.num != -1)
            {
                ret = motion.Home(_sysPa.SafePos.MY.num, ref err);
                if (!ret) return false;
            }
            return ret;
        }
        public bool YAxisHomeWait(ref int err)
        {
            if (!init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                return false;
            }
            bool ret = true;
            if (_sysPa.SafePos.MY.num != -1)
            {
                ret = motion.WaitAxis(_sysPa.SafePos.MY.num, ref err);
            }
            return ret;
        }

        public bool PLCHomeFun(ref int err)
        {
            if (!init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                return false;
            }
            bool ret = true;
            //比较慢 所以先复位
            plc.SetOutput(528, 0, ref err); //plc 轴复位
            Thread.Sleep(50);
            plc.SetOutput(533, 1, ref err); //plc 轴复位
            Thread.Sleep(50);
            plc.SetOutput(529, 1, ref err); //plc 轴复位
            Thread.Sleep(50);
            ret = plc.SetOutput(532, 1, ref err); //plc 轴复位
            return ret;
        }

        public bool MoveFeedingTrack(bool value,ref int err)
        {
            if (!init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                return false;
            }
            bool ret = true;

            if (value)
            {
                plc.SetOutput(579, 1, ref err); //plc 轴复位
            }
            else
            {
                plc.SetOutput(579, 0, ref err); //plc 轴复位
            }
            return ret;
        }

        public bool MoveOutTrack(bool value, ref int err)
        {
            if (!init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                return false;
            }
            bool ret = true;

            if (value)
            {
                plc.SetOutput(580, 1, ref err); 
            }
            else
            {
                plc.SetOutput(580, 0, ref err); 
            }
            return ret;
        }

        public bool SetPcbWith(float inWith, float outWith, float clampPcb, ref int err)
        {
            //输板速度
            //定点慢行速度
            //减速时间
            //慢行时间
            //基板板宽
            //靠板距离
            //出板板宽
            //基板板宽
            bool ret = ((DeltaMontion)plc).SetPLCParam(0, "conveyWidthPosition", inWith, ref err);
            if (!ret) return false;
            ret = ((DeltaMontion)plc).SetPLCParam(0, "clampWidthPosition", inWith - clampPcb, ref err);
            if (!ret) return false;
            ret = ((DeltaMontion)plc).SetPLCParam(8, "conveyWidthPosition", outWith, ref err);
            if (!ret) return false;
            ret = ((DeltaMontion)plc).SetPLCParam(8, "clampWidthPosition", outWith - clampPcb, ref err);
            if (!ret) return false;
            return true;
        }
        public bool PLCHomeWait(ref int err)
        {
            if (!init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                return false;
            }
            bool ret = true;
            for (; ; )
            {
                //读取急停信号
                //读取报警信号
                //读取复位完成信号

                List<int> value = new List<int>();
                plc.GetInMulti(502, 502, out value, ref err);

                if (value != null && value.Count > 4)
                {
                    if (value[2] == 1)
                        break;
                    if (value[7] == 1)//急停
                        break;
                }
                else
                {
                    break;
                }
                Thread.Sleep(5);
            }
            return ret;
        }

        //获取PLC轴报警状态
        public bool GetAxisAlarm( ref bool alarm,ref int err)
        {
            bool ret = true;
            alarm = false;
            List<int> value = new List<int>();
            ret = plc.GetInMulti(560, 572, out value, ref err);
            if (!ret) return false;
            for(int i=0;i< value.Count;i++)
            {
                if(value[i]==1)
                {
                    alarm = true;
                    break;
                }
            }
            return true;
        }


        //关闭所有吸嘴真空
        public bool CloseVacuum(ref int err)
        {
            bool ret = true;
            ret = motion.SetOutput(_outputIO.PushPcbClose1.index, 0, ref err);
            if (!ret) goto ERR;
            ret = motion.SetOutput(_outputIO.PushPcbClose2.index, 0, ref err);
            if (!ret) goto ERR;
            ret = motion.SetOutput(_outputIO.PushPcbOpen1.index, 0, ref err);
            if (!ret) goto ERR;
            ret = motion.SetOutput(_outputIO.PushPcbOpen2.index, 0, ref err);
            if (!ret) goto ERR;
            ret = motion.SetOutput(_outputIO.TakePcbClose1.index, 0, ref err);
            if (!ret) goto ERR;
            ret = motion.SetOutput(_outputIO.TakePcbClose2.index, 0, ref err);
            if (!ret) goto ERR;
            ret = motion.SetOutput(_outputIO.TakePcbOpen1.index, 0, ref err);
            if (!ret) goto ERR;
            ret = motion.SetOutput(_outputIO.TakePcbOpen2.index, 0, ref err);
            if (!ret) goto ERR;
            ret = motion.SetOutput(_outputIO.TakeBoardClose.index, 0, ref err);
            if (!ret) goto ERR;
            ret = motion.SetOutput(_outputIO.TakeBoardOpen.index, 0, ref err);
            if (!ret) goto ERR;

            ERR:

            return ret;
        }

        //移动到丢废板边位 上层界面调用使用
        public bool MoveToLeftDrop(ref int err)
        {
            if (!init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                return false;
            }
            // 移动到废板边位
            _state = TaskState.WORK;
            //先把Z轴上升
            bool ret = motion.Move(_sysPa.LeftDropPos.MZ.num, 0, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(_sysPa.LeftDropPos.MZ.num, 0, 0.1f, ref err);
            if (!ret) goto ERR;
            int[] axisList = new int[2];
            float[] posList = new float[2];
            if (_sysPa.LeftDropPos.MY.enable)
            {
                axisList = new int[] { _sysPa.LeftDropPos.MX.num, _sysPa.LeftDropPos.MY.num };
                posList = new float[] { _sysPa.LeftDropPos.MX.pos, _sysPa.LeftDropPos.MY.pos };
                if (_sysPa.LeftDropPos.MR.enable)
                {
                    axisList = new int[] { _sysPa.LeftDropPos.MX.num, _sysPa.LeftDropPos.MY.num, _sysPa.LeftDropPos.MR.num };
                    posList = new float[] { _sysPa.LeftDropPos.MX.pos, _sysPa.LeftDropPos.MY.pos, _sysPa.LeftDropPos.MR.pos };
                }
                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) goto ERR;
            }
            else
            {
                //axisList = new int[] { _sysPa.LeftDropPos.MX.num, _sysPa.LeftDropPos.Y.num };
                //posList = new float[] { _sysPa.LeftDropPos.MX.pos, _sysPa.LeftDropPos.Y.pos };
                //if (_sysPa.LeftDropPos.MR.enable)
                //{
                //    axisList = new int[] { _sysPa.LeftDropPos.MX.num, _sysPa.LeftDropPos.Y.num, _sysPa.LeftDropPos.MR.num };
                //    posList = new float[] { _sysPa.LeftDropPos.MX.pos, _sysPa.LeftDropPos.Y.pos, _sysPa.LeftDropPos.MR.pos };
                //}
                axisList = new int[] { _sysPa.LeftDropPos.MX.num };
                posList = new float[] { _sysPa.LeftDropPos.MX.pos };
                if (_sysPa.LeftDropPos.MR.enable)
                {
                    axisList = new int[] { _sysPa.LeftDropPos.MX.num, _sysPa.LeftDropPos.MR.num };
                    posList = new float[] { _sysPa.LeftDropPos.MX.pos, _sysPa.LeftDropPos.MR.pos };
                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) goto ERR;
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) goto ERR;
                }
                else
                {
                    ret = motion.Move(_sysPa.LeftDropPos.MX.num, _sysPa.LeftDropPos.MX.pos, true, ref err);
                    if (!ret) goto ERR;
                    ret = motion.WaitAxis(_sysPa.LeftDropPos.MX.num, _sysPa.LeftDropPos.MX.pos, 0.1f, ref err);
                    if (!ret) goto ERR;
                }
            }



            _state = TaskState.STANDBY;
            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;

        }

        public bool MoveToRightDrop(ref int err)
        {
            if (!init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                return false;
            }
            // 移动到废板边位
            _state = TaskState.WORK;
            //先把Z轴上升
            bool ret = motion.Move(_sysPa.RightDropPos.MZ.num, 0, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(_sysPa.RightDropPos.MZ.num, 0, 0.1f, ref err);
            if (!ret) goto ERR;

            int[] axisList = new int[2];
            float[] posList = new float[2];
            if (_sysPa.RightDropPos.MY.enable)
            {
                axisList = new int[] { _sysPa.RightDropPos.MX.num, _sysPa.RightDropPos.MY.num };
                posList = new float[] { _sysPa.RightDropPos.MX.pos, _sysPa.RightDropPos.MY.pos };
                if (_sysPa.RightDropPos.MR.enable)
                {
                    axisList = new int[] { _sysPa.RightDropPos.MX.num, _sysPa.RightDropPos.MY.num, _sysPa.RightDropPos.MR.num };
                    posList = new float[] { _sysPa.RightDropPos.MX.pos, _sysPa.RightDropPos.MY.pos, _sysPa.RightDropPos.MR.pos };
                }
                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) goto ERR;
            }
            else
            {
                //axisList = new int[] { _sysPa.RightDropPos.MX.num, _sysPa.RightDropPos.Y.num };
                //posList = new float[] { _sysPa.RightDropPos.MX.pos, _sysPa.RightDropPos.Y.pos };
                //if (_sysPa.RightDropPos.MR.enable)
                //{
                //    axisList = new int[] { _sysPa.RightDropPos.MX.num, _sysPa.RightDropPos.Y.num, _sysPa.RightDropPos.MR.num };
                //    posList = new float[] { _sysPa.RightDropPos.MX.pos, _sysPa.RightDropPos.Y.pos, _sysPa.RightDropPos.MR.pos };
                //}
                axisList = new int[] { _sysPa.RightDropPos.MX.num };
                posList = new float[] { _sysPa.RightDropPos.MX.pos };
                if (_sysPa.RightDropPos.MR.enable)
                {
                    axisList = new int[] { _sysPa.RightDropPos.MX.num, _sysPa.RightDropPos.MR.num };
                    posList = new float[] { _sysPa.RightDropPos.MX.pos, _sysPa.RightDropPos.MR.pos };
                    ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                    if (!ret) goto ERR;
                    ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                    if (!ret) goto ERR;
                }
                else
                {
                    ret = motion.Move(_sysPa.RightDropPos.MX.num, _sysPa.RightDropPos.MX.pos, true, ref err);
                    if (!ret) goto ERR;
                    ret = motion.WaitAxis(_sysPa.RightDropPos.MX.num, _sysPa.RightDropPos.MX.pos, 0.1f, ref err);
                    if (!ret) goto ERR;
                }
            }

            _state = TaskState.STANDBY;
            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;

        }

        //入料取料 上层界面调用使用
        public bool MoveToPcbaIn(ref int err)
        {
            if (!init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                return false;
            }
            // 移动到废板边位
            _state = TaskState.WORK;
            //先把Z轴上升
            bool ret = motion.Move(_sysPa.PosIn.MZ.num, 0, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(_sysPa.PosIn.MZ.num, 0, 0.1f, ref err);
            if (!ret) goto ERR;

            //先旋转r轴 出来旋转会撞到安全门
            if (_sysPa.PosIn.MR.enable)
            {
                //判定是否大于安全位  待添加当前逻辑
                ret = motion.Move(_sysPa.PosIn.MR.num, _sysPa.PosIn.MR.pos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(_sysPa.PosIn.MR.num, _sysPa.PosIn.MR.pos, 0.1f, ref err);
                if (!ret) goto ERR;
            }
            if (_sysPa.PosIn.MY.enable)
            {
                int[] axisList = { _sysPa.PosIn.MX.num, _sysPa.PosIn.MY.num };
                float[] posList = { _sysPa.PosIn.MX.pos, _sysPa.PosIn.MY.pos };

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) goto ERR;
            }
            else
            {
                ret = motion.Move(_sysPa.PosIn.MX.num, _sysPa.PosIn.MX.pos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(_sysPa.PosIn.MX.num, _sysPa.PosIn.MX.pos, 0.1f, ref err);
                if (!ret) goto ERR;
            }
            _state = TaskState.STANDBY;
            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }

        //移动到出料处 上层界面调用
        public bool MoveToPcbaOut(int index, ref int err)
        {
            if (!init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                return false;
            }
            // 移动到废板边位
            _state = TaskState.WORK;
            CoordSystem coord = _sysPa.LeftOutPos[index];
            //先把Z轴上升
            bool ret = motion.Move(coord.MZ.num, 0, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
            if (!ret) goto ERR;

            if (coord.MY.enable)
            {
                int[] axisList = { coord.MX.num, coord.MY.num };
                float[] posList = { coord.MX.pos, coord.MY.pos };

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) goto ERR;
            }
            else
            {
                ret = motion.Move(coord.MX.num, coord.MX.pos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coord.MX.num, coord.MX.pos, 0.1f, ref err);
                if (!ret) goto ERR;
            }


            //旋转r轴
            if (coord.MR.enable)
            {
                //判定是否大于安全位  待添加当前逻辑
                ret = motion.Move(coord.MR.num,coord.MR.pos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coord.MR.num,coord.MR.pos, 0.1f, ref err);
                if (!ret) goto ERR;
            }

            _state = TaskState.STANDBY;
            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }

        //移动到左置料平台  这里可能需要修改
        public bool MoveToLeftPlatformIn(int index, ref int err)
        {
            if (!init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                return false;
            }
            // 移动到废板边位
            _state = TaskState.WORK;
            CoordSystem coord = _sysPa.LeftPlaInPos[index];
            //先把Z轴上升
            bool ret = motion.Move(coord.MZ.num, 0, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
            if (!ret) goto ERR;

            if (coord.MY.enable)
            {
                int[] axisList = { coord.MX.num, coord.MY.num };
                float[] posList = { coord.MX.pos, coord.MY.pos };

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) goto ERR;
            }
            else
            {
                ret = motion.Move(coord.MX.num, coord.MX.pos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coord.MX.num, coord.MX.pos, 0.1f, ref err);
                if (!ret) goto ERR;
            }



            //旋转r轴
            if (coord.MR.enable)
            {
                //判定是否大于安全位  待添加当前逻辑
                ret = motion.Move(coord.MR.num,coord.MR.pos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coord.MR.num,coord.MR.pos, 0.1f, ref err);
                if (!ret) goto ERR;
            }

            _state = TaskState.STANDBY;
            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }

        //移动到右置料平台
        public bool MoveToRightPlatformIn(int index, ref int err)
        {
            if (!init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                return false;
            }
            // 移动到废板边位
            _state = TaskState.WORK;
            CoordSystem coord = _sysPa.RightPlaInPos[index];
            //先把Z轴上升
            bool ret = motion.Move(coord.MZ.num, 0, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
            if (!ret) goto ERR;

            //int[] axisList = { coord.MX.num, coord.MY.num };
            //float[] posList = { coord.MX.pos, coord.MY.pos };

            //ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
            //if (!ret) goto ERR;
            //ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
            //if (!ret) goto ERR;

            if (coord.MY.enable)
            {
                int[] axisList = { coord.MX.num, coord.MY.num };
                float[] posList = { coord.MX.pos, coord.MY.pos };

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) goto ERR;
            }
            else
            {
                ret = motion.Move(coord.MX.num, coord.MX.pos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coord.MX.num, coord.MX.pos, 0.1f, ref err);
                if (!ret) goto ERR;
            }

            //旋转r轴
            if (coord.MR.enable)
            {
                //判定是否大于安全位  待添加当前逻辑
                ret = motion.Move(coord.MR.num,coord.MR.pos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coord.MR.num,coord.MR.pos, 0.1f, ref err);
                if (!ret) goto ERR;
            }

            _state = TaskState.STANDBY;
            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }


        //移动到左出料平台
        public bool MoveToLeftPlatformOut(int index, ref int err)
        {
            if (!init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                return false;
            }
            // 移动到废板边位
            _state = TaskState.WORK;
            CoordSystem coord = _sysPa.LeftPlaOutPos[index];
            //先把Z轴上升
            bool ret = motion.Move(coord.MZ.num, 0, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
            if (!ret) goto ERR;

            //int[] axisList = { coord.MX.num, coord.MY.num };
            //float[] posList = { coord.MX.pos, coord.MY.pos };

            //ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
            //if (!ret) goto ERR;
            //ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
            //if (!ret) goto ERR;

            if (coord.MY.enable)
            {
                int[] axisList = { coord.MX.num, coord.MY.num };
                float[] posList = { coord.MX.pos, coord.MY.pos };

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) goto ERR;
            }
            else
            {
                ret = motion.Move(coord.MX.num, coord.MX.pos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coord.MX.num, coord.MX.pos, 0.1f, ref err);
                if (!ret) goto ERR;
            }

            //旋转r轴
            if (coord.MR.enable)
            {
                //判定是否大于安全位  待添加当前逻辑
                ret = motion.Move(coord.MR.num,coord.MR.pos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coord.MR.num,coord.MR.pos, 0.1f, ref err);
                if (!ret) goto ERR;
            }

            _state = TaskState.STANDBY;
            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }

        //移动到右出料平台
        public bool MoveToRightPlatformOut(int index, ref int err)
        {
            if (!init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                return false;
            }
            // 移动到废板边位
            _state = TaskState.WORK;
            CoordSystem coord = _sysPa.RightPlaOutPos[index];
            //先把Z轴上升
            bool ret = motion.Move(coord.MZ.num, 0, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(coord.MZ.num, 0, 0.1f, ref err);
            if (!ret) goto ERR;

            int[] axisList = { coord.MX.num, coord.MY.num };
            float[] posList = { coord.MX.pos, coord.MY.pos };

            ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
            if (!ret) goto ERR;

            //旋转r轴
            if (coord.MR.enable)
            {
                //判定是否大于安全位  待添加当前逻辑
                ret = motion.Move(coord.MR.num,coord.MR.pos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coord.MR.num,coord.MR.pos, 0.1f, ref err);
                if (!ret) goto ERR;
            }

            _state = TaskState.STANDBY;
            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }

        //移动到等待位
        public bool MoveToStadby(ref int err)
        {
            if (!init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                return false;
            }
            // 移动到废板边位
            _state = TaskState.WORK;
            //先把Z轴上升
            bool ret = motion.Move(_sysPa.StandbyPos.MZ.num, 0, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(_sysPa.StandbyPos.MZ.num, 0, 0.1f, ref err);
            if (!ret) goto ERR;

            //先旋转r轴 出来旋转会撞到安全门
            if (_sysPa.StandbyPos.MR.enable)
            {
                //判定是否大于安全位  待添加当前逻辑
                ret = motion.Move(_sysPa.StandbyPos.MR.num, _sysPa.StandbyPos.MR.pos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(_sysPa.StandbyPos.MR.num, _sysPa.StandbyPos.MR.pos, 0.1f, ref err);
                if (!ret) goto ERR;
            }

            if (_sysPa.StandbyPos.MY.enable)
            {
                int[] axisList = { _sysPa.StandbyPos.MX.num, _sysPa.StandbyPos.MY.num };
                float[] posList = { _sysPa.StandbyPos.MX.pos, _sysPa.StandbyPos.MY.pos };

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) goto ERR;
            }
            else
            {
                ret = motion.Move(_sysPa.StandbyPos.MX.num, _sysPa.StandbyPos.MX.pos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(_sysPa.StandbyPos.MX.num, _sysPa.StandbyPos.MX.pos, 0.1f, ref err);
                if (!ret) goto ERR;
            }

            _state = TaskState.STANDBY;
            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }

        //入料取料任务
        public bool PcbaInTask(int index, ref int err)
        {
            int repeatCnt = 0;
            bool turn = false;
            if (!init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                return false;
            }
            _state = TaskState.WORK;
            _palletizeState = PalletizeState.PCB_TASK_IN;
            //先把Z轴上升
            bool ret = motion.Move(_sysPa.PosIn.MZ.num, 0, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(_sysPa.PosIn.MZ.num, 0, 0.1f, ref err);
            if (!ret) goto ERR;

            //先旋转r轴 出来旋转会撞到安全门
            if (_sysPa.PosIn.MR.enable)
            {
                //判定是否大于安全位  待添加当前逻辑

                ret = motion.Move(_sysPa.PosIn.MR.num, _sysPa.PosIn.MR.pos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(_sysPa.PosIn.MR.num, _sysPa.PosIn.MR.pos, 0.1f, ref err);
                if (!ret) goto ERR;
            }

            //移动到入料取料点
            if (_sysPa.PosIn.MY.enable)
            {
                int[] axisList = { _sysPa.PosIn.MX.num, _sysPa.PosIn.MY.num };
                float[] posList = { _sysPa.PosIn.MX.pos, _sysPa.PosIn.MY.pos };

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) goto ERR;
            }
            else
            {
                ret = motion.Move(_sysPa.PosIn.MX.num, _sysPa.PosIn.MX.pos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(_sysPa.PosIn.MX.num, _sysPa.PosIn.MX.pos, 0.1f, ref err);
                if (!ret) goto ERR;
            }

            //下降移载气缸

            ret = SwitchPalletizeIn(false, ref err);
            if (!ret) goto ERR;

            //Z轴下降到减速位置 这里的位置需要确认
            ret = motion.Move(_sysPa.PosIn.MZ.num, _sysPa.PosIn.MZ.pos - _sysPa.PcbDownDecPos, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(_sysPa.PosIn.MZ.num, _sysPa.PosIn.MZ.pos - _sysPa.PcbDownDecPos, 0.1f, ref err);
            if (!ret) goto ERR;

            REPEAT:
            // Z轴减速运动到位
            AxisParameter parameter = new AxisParameter();
            parameter.speed = _sysPa.PcbDownDecSpeed;
            ret = motion.Move(_sysPa.PosIn.MZ.num, parameter, _sysPa.PosIn.MZ.pos, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(_sysPa.PosIn.MZ.num, _sysPa.PosIn.MZ.pos, 0.1f, ref err);
            if (!ret) goto ERR;

            string[] VacuumList = _sysPa.PosIn.vacuumNum.Split(',');

            //打开真空吸嘴
            for (int i = 0; i < VacuumList.Length; i++)
            {
                //关闭真空破
                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[i]), false, ref err);
                if (!ret) goto ERR;
                //打开真空吸
                ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[i]), true, ref err);
                if (!ret) goto ERR;
            }

            Thread.Sleep(_sysPa.VacuumTime); //破真空时间

            //检测真空
            uint ioValue = 0;
            //获取真空编号 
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

            // 待添加失败逻辑  取板失败需要提示上层 是否手动取板或者再去取板一次
            if (err == (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed)
            {
                if (_sysPa.RepeatOnce && repeatCnt == 0)
                {
                    //缓速上升
                    parameter = new AxisParameter();
                    parameter.speed = _sysPa.PcbUpDecSpeed;
                    ret = motion.Move(_sysPa.PosIn.MZ.num, parameter, _sysPa.PosIn.MZ.pos - _sysPa.PcbUpDecPos, true, ref err);
                    if (!ret) goto ERR;
                    ret = motion.WaitAxis(_sysPa.PosIn.MZ.num, _sysPa.PosIn.MZ.pos - _sysPa.PcbUpDecPos, 0.1f, ref err);
                    if (!ret) goto ERR;

                    //关闭真空
                    for (int i = 0; i < VacuumList.Length; i++)
                    {
                        //关闭真空破
                        ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[i]), false, ref err);
                        if (!ret) goto ERR;
                        //关闭真空吸
                        ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[i]), false, ref err);
                        if (!ret) goto ERR;
                    }
                    repeatCnt = 1;
                    goto REPEAT;
                }
                else
                {
                    //待添加逻辑 打开三色灯报警

                    if (repeatCnt <= 1)
                    {
                        //添加消息提示机制
                        MessageResult r = MessageWindow.ShowDialog(Lang.T("入料取料失败,是否再复吸一次?"), MessageButton.Turn);
                        if (r.Type == ResultType.Yes)
                        {
                            //缓速上升
                            parameter = new AxisParameter();
                            parameter.speed = _sysPa.PcbUpDecSpeed;
                            ret = motion.Move(_sysPa.PosIn.MZ.num, parameter, _sysPa.PosIn.MZ.pos - _sysPa.PcbUpDecPos, true, ref err);
                            if (!ret) goto ERR;
                            ret = motion.WaitAxis(_sysPa.PosIn.MZ.num, _sysPa.PosIn.MZ.pos - _sysPa.PcbUpDecPos, 0.1f, ref err);
                            if (!ret) goto ERR;

                            //关闭真空
                            for (int i = 0; i < VacuumList.Length; i++)
                            {
                                //关闭真空破
                                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[i]), false, ref err);
                                if (!ret) goto ERR;
                                //关闭真空吸
                                ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[i]), false, ref err);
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

            //待添加吸嘴是否吸稳检测
            // 发送 取板到位给PLC 
            ret = plc.SetOutput(538, 1, ref err);
            if (!ret) goto ERR;

            uint iValue = 0;
            //
            for (int i = 0; i < 100; i++)
            {
                plc.GetOutput(506, ref iValue, ref err);
                if (iValue == 1) break;
                Thread.Sleep(30);
            }

            if (iValue != 1)
            {
                ret = plc.SetOutput(538, 0, ref err);
                //plc 失败
                err = (int)SystemErr.Err_Palletize_allowTake_Failed;
                return false;
            }

            //缓速上升
            parameter = new AxisParameter();
            parameter.speed = _sysPa.PcbUpDecSpeed;
            ret = motion.Move(_sysPa.PosIn.MZ.num, parameter, _sysPa.PosIn.MZ.pos - _sysPa.PcbUpDecPos, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(_sysPa.PosIn.MZ.num, _sysPa.PosIn.MZ.pos - _sysPa.PcbUpDecPos, 0.1f, ref err);
            if (!ret) goto ERR;


            //通知PLC 取板完成
            ret = plc.SetOutput(538, 0, ref err);
            ret = plc.SetOutput(539, 1, ref err);
            if (!ret) goto ERR;

            //上升Z轴
            ret = motion.Move(_sysPa.PosIn.MZ.num, 0, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(_sysPa.PosIn.MZ.num, 0, 0.1f, ref err);
            if (!ret) goto ERR;

            //上升移载气缸
            ret = SwitchPalletizeIn(true, ref err);
            if (!ret) goto ERR;

            List<CoordSystem> coord = new List<CoordSystem>();
            //移动到平台置料位
            if (index == 0)//左平台取料
            {
                coord = _sysPa.LeftPlaInPos;

            }
            else if (index == 1)
            {
                coord = _sysPa.RightPlaInPos;
            }

            //移动到平台置料位
            if (coord[PlatInCnt].MY.enable)
            {
                int[] axisList = { coord[PlatInCnt].MX.num, coord[PlatInCnt].MY.num };
                float[] posList = { coord[PlatInCnt].MX.pos, coord[PlatInCnt].MY.pos };

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) goto ERR;
            }
            else if (coord[PlatInCnt].Y.enable)
            {
                int[] axisList = { coord[PlatInCnt].MX.num, coord[PlatInCnt].Y.num };
                float[] posList = { coord[PlatInCnt].MX.pos, coord[PlatInCnt].Y.pos };

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) goto ERR;
            }
            else
            {
                ret = motion.Move(coord[PlatInCnt].MX.num, coord[PlatInCnt].MX.pos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coord[PlatInCnt].MX.num, coord[PlatInCnt].MX.pos, 0.1f, ref err);
                if (!ret) goto ERR;
            }

            //旋转r轴
            if (coord[PlatInCnt].MR.enable)
            {
                //判定是否大于安全位  待添加当前逻辑
                ret = motion.Move(coord[PlatInCnt].MR.num, coord[PlatInCnt].MR.pos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coord[PlatInCnt].MR.num, coord[PlatInCnt].MR.pos, 0.1f, ref err);
                if (!ret) goto ERR;
            }

            ret = SwitchPalletizeIn(false, ref err);
            if (!ret) goto ERR;

            //检测真空
            ioValue = 0;
            //获取真空编号 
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
                        //添加暂停命令

                        goto TURN;
                    }
                    else if (r.Type == ResultType.No)
                    {
                        goto ERR;
                    }
                }
            }
            //下降到指定位置 减速慢行
            //Z轴下降到减速位置 这里的位置需要确认
            ret = motion.Move(coord[PlatInCnt].MZ.num, coord[PlatInCnt].MZ.pos - _sysPa.PcbDownDecPos, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(coord[PlatInCnt].MZ.num, coord[PlatInCnt].MZ.pos - _sysPa.PcbDownDecPos, 0.1f, ref err);
            if (!ret) goto ERR;

            // Z轴减速运动到位
            parameter = new AxisParameter();
            parameter.speed = _sysPa.PcbDownDecSpeed;
            ret = motion.Move(coord[PlatInCnt].MZ.num, parameter, coord[PlatInCnt].MZ.pos, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(coord[PlatInCnt].MZ.num, coord[PlatInCnt].MZ.pos, 0.1f, ref err);
            if (!ret) goto ERR;

            TURN:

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

            //上升Z轴
            ret = motion.Move(coord[PlatInCnt].MZ.num, 0, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(coord[PlatInCnt].MZ.num, 0, 0.1f, ref err);
            if (!ret) goto ERR;

            //关闭真空破
            for (int i = 0; i < VacuumList.Length; i++)
            {
                //关闭真空破
                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[i]), false, ref err);
                if (!ret) goto ERR;

            }
            //上升移载气缸
            ret = SwitchPalletizeIn(true, ref err);
            if (!ret) goto ERR;

            PlatInCnt++;
            if (PlatInCnt == coord.Count)
            {
                PlatInCnt = 0;
                //刷新状态 来料任务状态
                _palletizeState = PalletizeState.PCB_TASK_IN_COMPLETE;
            }
            _state = TaskState.STANDBY;
            return ret;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }

        //出料任务  先不考虑出料逻辑  默认是接收到出料通知再进行当前出料操作
        public bool PcbaOutTask(int index, ref int err)
        {
            /* 1.待添加补满盘功能 设置吸嘴间距和料盘数据 要自动计算坐标摆盘
             * 2.待添加摆盘记忆功能 记忆当前平台摆盘状态 （摆了多少） ，记忆当前料盒状态 摆了多少。
             * 3.会遇到 平台摆盘取料未完成 料盒摆满 移载无料/有料 状态下逻辑运行
             * 移载无料 记忆当前平台摆盘数据 可以释放移载 去处理入料任务
             * 移载有料 移载将处于等待状态不动 等待下一轮出料通知 继续开始摆盘
             */
            if (!init)
            {
                err = (int)SystemErr.Err_Palletize_NOT_INIT;
                return false;
            }
            _state = TaskState.WORK;
            _palletizeState = PalletizeState.PCB_TASK_OUT;
            int repeatCnt = 0;
            bool turn = false;
            int platIndex = platOutIndex;

            //出料取料
            List<CoordSystem> coords = new List<CoordSystem>();
            if (index == 0)
            {
                coords = _sysPa.LeftPlaOutPos;//LeftPlaOutPos
                _leftPlat = PlatState.PCB_TASK_PLAT_OUT;
            }
            else if (index == 1)
            {
                coords = _sysPa.RightPlaOutPos;
                _rightPlat = PlatState.PCB_TASK_PLAT_OUT;
            }
            bool ret = true;
            for (int i = platIndex; i < coords.Count; i++)
            {
                if (HavePcb)
                { 
                    HavePcb = false;
                    goto PALLETIZE;
                }
                //先把Z轴上升
                ret = motion.Move(coords[i].MZ.num, 0, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coords[i].MZ.num, 0, 0.1f, ref err);
                if (!ret) goto ERR;

                //移动到平台取料点 
                if (coords[i].MY.enable)
                {
                    int[] axisList = { coords[i].MX.num, coords[i].MY.num };
                    float[] posList = { coords[i].MX.pos, coords[i].MY.pos };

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

                //旋转r轴
                if (coords[i].MR.enable)
                {
                    //判定是否大于安全位  待添加当前逻辑
                    ret = motion.Move(coords[i].MR.num, coords[i].MR.pos, true, ref err);
                    if (!ret) goto ERR;
                    ret = motion.WaitAxis(coords[i].MR.num, coords[i].MR.pos, 0.1f, ref err);
                    if (!ret) goto ERR;
                }
                //下降移载气缸
                ret = SwitchPalletizeOut(false, ref err);
                if (!ret) goto ERR;

                //下降到指定位置 减速慢行
                //Z轴下降到减速位置 这里的位置需要确认
                ret = motion.Move(coords[i].MZ.num, coords[i].MZ.pos - _sysPa.PcbDownDecPos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coords[i].MZ.num, coords[i].MZ.pos - _sysPa.PcbDownDecPos, 0.1f, ref err);
                if (!ret) goto ERR;

                REPEAT:
                // Z轴减速运动到位
                AxisParameter parameter = new AxisParameter();
                parameter.speed = _sysPa.PcbDownDecSpeed;
                ret = motion.Move(coords[i].MZ.num, parameter, coords[i].MZ.pos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coords[i].MZ.num, coords[i].MZ.pos, 0.1f, ref err);
                if (!ret) goto ERR;

                string[] VacuumList = coords[i].vacuumNum.Split(',');

                //打开真空吸嘴
                for (int j = 0; j < VacuumList.Length; j++)
                {
                    //关闭真空破
                    ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err);
                    if (!ret) goto ERR;
                    //打开真空吸
                    ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), true, ref err);
                    if (!ret) goto ERR;
                }

                Thread.Sleep(_sysPa.VacuumTime); //破真空时间

                //检测吸板是否成功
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
                if (err == (int)SystemErr.Err_Palletize_TakePcb_Vacuum_Failed)
                {
                    if (_sysPa.RepeatOnce && repeatCnt == 0)
                    {
                        //缓速上升
                        parameter = new AxisParameter();
                        parameter.speed = _sysPa.PcbUpDecSpeed;
                        ret = motion.Move(coords[i].MZ.num, parameter, coords[i].MZ.pos - _sysPa.PcbUpDecPos, true, ref err);
                        if (!ret) goto ERR;
                        ret = motion.WaitAxis(coords[i].MZ.num, coords[i].MZ.pos - _sysPa.PcbUpDecPos, 0.1f, ref err);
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
                        if (repeatCnt <= 1)
                        {
                            //添加消息提示机制
                            MessageResult r = MessageWindow.ShowDialog(Lang.T("出料取料失败,是否再复吸一次?"), MessageButton.Turn);
                            if (r.Type == ResultType.Yes)
                            {
                                //缓速上升
                                parameter = new AxisParameter();
                                parameter.speed = _sysPa.PcbUpDecSpeed;
                                ret = motion.Move(coords[i].MZ.num, parameter, coords[i].MZ.pos - _sysPa.PcbUpDecPos, true, ref err);
                                if (!ret) goto ERR;
                                ret = motion.WaitAxis(coords[i].MZ.num, coords[i].MZ.pos - _sysPa.PcbUpDecPos, 0.1f, ref err);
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
                //缓速上升
                parameter = new AxisParameter();
                parameter.speed = _sysPa.PcbUpDecSpeed;
                ret = motion.Move(coords[i].MZ.num, parameter, coords[i].MZ.pos - _sysPa.PcbUpDecPos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coords[i].MZ.num, coords[i].MZ.pos - _sysPa.PcbUpDecPos, 0.1f, ref err);
                if (!ret) goto ERR;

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
                //默认逻辑 先丢废板边再丢废料
                if (i + 1 == _sysPa.WasteNum) //丢板边逻辑
                {
                    if (_sysPa.OutFirst)
                    {
                        //摆满盘
                        if (_sysPa.Plateful)
                        {
                            ret = PalletizeForPlateful(index, turn, ref err);
                            if (!ret) goto ERR;
                            ret = Drop(index, ref err);
                            if (!ret) goto ERR;
                        }
                        else
                        {
                            //出料
                            ret = PalletizePcb(index, turn, ref err);
                            if (!ret) goto ERR;
                            ret = Drop(index, ref err);
                            if (!ret) goto ERR;
                        }
                    }
                    else
                    {
                        ret = Drop(index, ref err);
                        if (!ret) goto ERR;
                    }

                }
                //摆满盘
                if (_sysPa.Plateful)
                {
                    ret = PalletizeForPlateful(index, turn, ref err);
                    if (!ret) goto ERR;
                }
                else
                {
                    //出料
                    ret = PalletizePcb(index, turn, ref err);
                    if (!ret) goto ERR;
                }
                platOutIndex++;
                if (platOutIndex == coords.Count)
                {
                    platOutIndex = 0;
                    if (index == 0)
                    {
                        _leftPlat = PlatState.PCB_TASK_PLAT_OUT_COMPLETE;
                    }
                    else if (index == 1)
                    {
                       _rightPlat = PlatState.PCB_TASK_PLAT_OUT_COMPLETE;
                    }
                }
                turn = false;
                //代表摆盘完成了 
                if (_palletizeState == PalletizeState.PCB_TASK_OUT_COMPLETE || 
                    _palletizeState == PalletizeState.PCB_TASK_OUT_COMPLETEING )
                {
                    //上升移载出料气缸
                    ret = SwitchPalletizeOut(true, ref err);
                    if (!ret) goto ERR;
                    _state = TaskState.STANDBY;

                    if (HavePcb)
                    {
                        platOutIndex--;
                    }
                    return true;
                }
            }

            //上升移载出料气缸
            ret = SwitchPalletizeOut(true, ref err);
            if (!ret) goto ERR;

            //在这里处理逻辑出料逻辑  

            _state = TaskState.STANDBY;
            return true;
        ERR:
            _state = TaskState.STANDBY;
            return false;
        }


        //出料摆盘 当前逻辑只适用于360 整取整放一次 
        private bool PalletizePcb(int index, bool turn, ref int err)
        {
            //出料取料
            List<CoordSystem> coords = new List<CoordSystem>();
            if (index == 0)
            {
                coords = _sysPa.LeftOutPos;
            }
            else if (index == 1)
            {
                coords = _sysPa.RightOutPos;
            }
            bool ret = true;

            if (_sysPa.WasteNum > coords.Count)
            {
                // 上层档案制作错误  
                err = (int)SystemErr.Err_Palletize_WasteNum_Failed;
                return false;
            }
            //判定 
            for (int i = 0; i < coords.Count; i++)
            {
                //移动到平台出料点 
                if (coords[i].MY.enable)
                {
                    int[] axisList = { coords[i].MX.num, coords[i].MY.num };
                    float[] posList = { coords[i].MX.pos, coords[i].MY.pos };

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

                //旋转r轴
                if (coords[i].MR.enable)
                {
                    //判定是否大于安全位  待添加当前逻辑
                    ret = motion.Move(coords[i].MR.num, coords[i].MR.pos, true, ref err);
                    if (!ret) goto ERR;
                    ret = motion.WaitAxis(coords[i].MR.num, coords[i].MR.pos, 0.1f, ref err);
                    if (!ret) goto ERR;
                }

                //下降移载气缸
                ret = SwitchPalletizeOut(false, ref err);
                if (!ret) goto ERR;

                //下降到指定位置 减速慢行
                //Z轴下降到减速位置 这里的位置需要确认
                ret = motion.Move(coords[i].MZ.num, coords[i].MZ.pos - _sysPa.PcbDownDecPos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coords[i].MZ.num, coords[i].MZ.pos - _sysPa.PcbDownDecPos, 0.1f, ref err);
                if (!ret) goto ERR;

                // Z轴减速运动到位
                AxisParameter parameter = new AxisParameter();
                parameter.speed = _sysPa.PcbDownDecSpeed;
                ret = motion.Move(coords[i].MZ.num, parameter, coords[i].MZ.pos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coords[i].MZ.num, coords[i].MZ.pos, 0.1f, ref err);
                if (!ret) goto ERR;

                string[] VacuumList = coords[i].vacuumNum.Split(',');

                //打开真空吸嘴
                for (int j = 0; j < VacuumList.Length; j++)
                {
                    //打开真空破
                    ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), true, ref err);
                    if (!ret) goto ERR;
                    //关闭真空吸
                    ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), false, ref err);
                    if (!ret) goto ERR;
                }

                //关闭真空 放料 待实现 
                Thread.Sleep(_sysPa.VacuumTime); //破真空时间

                //缓速上升 
                parameter = new AxisParameter();
                parameter.speed = _sysPa.PcbUpDecSpeed;
                ret = motion.Move(coords[i].MZ.num, parameter, coords[i].MZ.pos - _sysPa.PcbOutPos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coords[i].MZ.num, coords[i].MZ.pos - _sysPa.PcbOutPos, 0.1f, ref err);
                if (!ret) goto ERR;

                //关闭真空破
                for (int j = 0; j < VacuumList.Length; j++)
                {
                    //关闭真空破
                    ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), false, ref err);
                    if (!ret) goto ERR;
                }

            }

            //上升Z轴
            ret = motion.Move(coords[0].MZ.num, 0, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(coords[0].MZ.num, 0, 0.1f, ref err);
            if (!ret) goto ERR;

            //上升移载气缸
            ret = SwitchPalletizeOut(true, ref err);
            if (!ret) goto ERR;

            return true;
        ERR:
            return false;
        }

        //丢板边动作
        private bool Drop(int index, ref int err)
        {
            CoordSystem dropPos = new CoordSystem();
            if (index == 0)
            {
                dropPos = _sysPa.LeftDropPos;
            }
            else if (index == 1)
            {
                dropPos = _sysPa.RightDropPos;
            }

            //上升Z轴 
            bool ret = motion.Move(dropPos.MZ.num, 0, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(dropPos.MZ.num, 0, 0.1f, ref err);
            if (!ret) goto ERR;

            //获取当前平台轴位置
            float pos = 0;
            ret = motion.GetPosition(dropPos.Y.num, ref pos, ref err);
            if (!ret) goto ERR;
            //先关上盖板
            if (index == 0)
            {
                ret = globalStatic.LPlat.CoverClose(ref err);
                if (!ret) goto ERR;
            }
            else
            {
                ret = globalStatic.RPlat.CoverClose(ref err);
                if (!ret) goto ERR;
            }


            //移动到平台出料点 
            if (dropPos.MY.enable)
            {
                int[] axisList = { dropPos.MX.num, dropPos.MY.num, dropPos.Y.num };
                float[] posList = { dropPos.MX.pos, dropPos.MY.pos, dropPos.Y.pos };

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) goto ERR;
            }
            else
            {
                //ret = motion.Move(dropPos.MX.num, dropPos.MX.pos, true, ref err);
                //if (!ret) goto ERR;
                //ret = motion.WaitAxis(dropPos.MX.num, dropPos.MX.pos, 0.1f, ref err);
                //if (!ret) goto ERR;

                int[] axisList = { dropPos.MX.num, dropPos.Y.num };
                float[] posList = { dropPos.MX.pos, dropPos.Y.pos };

                ret = motion.InterpolationMove(axisList.Length, axisList, posList, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(axisList, posList, 0.1f, ref err);
                if (!ret) goto ERR;

            }



            ////移动平台轴到工作位
            //ret = motion.Move(dropPos.Y.num, dropPos.Y.pos, true, ref err);
            //if (!ret) goto ERR;
            //ret = motion.WaitAxis(dropPos.Y.num, dropPos.Y.pos, 0.1f, ref err);
            //if (!ret) goto ERR;

            //破真空 丢板边  
            string[] VacuumList = dropPos.vacuumNum.Split(',');
            for (int j = 0; j < VacuumList.Length; j++)
            {
                //关闭真空吸
                ret = SwitchVacuumSuction(Convert.ToInt32(VacuumList[j]), false, ref err);
                if (!ret) goto ERR;
                //打开真空破
                ret = SwitchVacuumBreak(Convert.ToInt32(VacuumList[j]), true, ref err);
                if (!ret) goto ERR;
            }
            Thread.Sleep(_sysPa.VacuumTime); //破真空时间

            //移动平台回来
            ret = motion.Move(dropPos.Y.num, pos, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(dropPos.Y.num, pos, 0.1f, ref err);
            if (!ret) goto ERR;

            //打开盖板
            if (index == 0)
            {
                Console.Write("palletize");
                ret = globalStatic.LPlat.CoverOpen(ref err);
                if (!ret) goto ERR;
            }
            else
            {
                ret = globalStatic.RPlat.CoverOpen(ref err);
                if (!ret) goto ERR;
            }
            //如果是废料皮带轴 需要发一下信号给PLC  当前逻辑后续需要添加

            return true;
        ERR:
            return false;
        }

        //摆满盘逻辑 
        private bool PalletizeForPlateful(int index, bool turn, ref int err)
        {
            bool ret = true;
            int vacuumCnt = 0;
            int pcbOutIndex = outIndex;
            //出料取料
            List<CoordSystem> coords = new List<CoordSystem>();
            if (index == 0)
            {
                coords = _sysPa.LeftOutPos;
            }
            else if (index == 1)
            {
                coords = _sysPa.RightOutPos;
            }
            if (_sysPa.WasteNum > coords.Count)
            {
                // 上层档案制作错误  
                err = (int)SystemErr.Err_Palletize_WasteNum_Failed;
                return false;
            }
            if (outIndex + vacuumCnt > coords.Count)
            {
                //待确认逻辑 当前情况到底算异常还是正常
            }

            //摆满盘  吸嘴处于循环使用
            //非摆满盘功能
            for (int i = pcbOutIndex; i < pcbOutIndex + vacuumCnt; i++)
            {
                //移动到平台出料点 
                if (coords[i].MY.enable)
                {
                    int[] axisList = { coords[i].MX.num, coords[i].MY.num };
                    float[] posList = { coords[i].MX.pos, coords[i].MY.pos };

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

                //旋转r轴
                if (coords[i].MR.enable)
                {
                    //判定是否大于安全位  待添加当前逻辑
                    ret = motion.Move(coords[i].MR.num, coords[i].MR.pos, true, ref err);
                    if (!ret) goto ERR;
                    ret = motion.WaitAxis(coords[i].MR.num, coords[i].MR.pos, 0.1f, ref err);
                    if (!ret) goto ERR;
                }

                //下降移载气缸
                ret = SwitchPalletizeOut(false, ref err);
                if (!ret) goto ERR;

                //下降到指定位置 减速慢行
                //Z轴下降到减速位置 这里的位置需要确认
                ret = motion.Move(coords[i].MZ.num, coords[i].MZ.pos - _sysPa.PcbDownDecPos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coords[i].MZ.num, coords[i].MZ.pos - _sysPa.PcbDownDecPos, 0.1f, ref err);
                if (!ret) goto ERR;

                // Z轴减速运动到位
                AxisParameter parameter = new AxisParameter();
                parameter.speed = _sysPa.PcbDownDecSpeed;
                ret = motion.Move(coords[i].MZ.num, parameter, coords[i].MZ.pos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coords[i].MZ.num, coords[i].MZ.pos, 0.1f, ref err);
                if (!ret) goto ERR;

                //打开真空破
                ret = SwitchVacuumBreak(outVacuumIndex+1, true, ref err);
                if (!ret) goto ERR;
                //关闭真空吸
                ret = SwitchVacuumSuction(outVacuumIndex+1, false, ref err);
                if (!ret) goto ERR;

                //关闭真空 放料 待实现 
                Thread.Sleep(_sysPa.VacuumTime); //破真空时间

                //缓速上升 
                parameter = new AxisParameter();
                parameter.speed = _sysPa.PcbUpDecSpeed;
                ret = motion.Move(coords[i].MZ.num, parameter, coords[i].MZ.pos - _sysPa.PcbOutPos, true, ref err);
                if (!ret) goto ERR;
                ret = motion.WaitAxis(coords[i].MZ.num, coords[i].MZ.pos - _sysPa.PcbOutPos, 0.1f, ref err);
                if (!ret) goto ERR;

                //关闭真空破
                ret = SwitchVacuumBreak(outVacuumIndex+1, false, ref err);
                if (!ret) goto ERR;

                outVacuumIndex++;
                outIndex++;
                if (outVacuumIndex == vacuumCnt)
                {
                    outVacuumIndex = 0;
                }
                if (outIndex == coords.Count)
                {
                    _palletizeState = PalletizeState.PCB_TASK_OUT_COMPLETE;
                    if (outVacuumIndex!=0)
                    {
                        HavePcb = true;
                        _palletizeState = PalletizeState.PCB_TASK_OUT_COMPLETEING;
                    }
                    //当前代表已经摆满盘 如果出料完成代表全部结束
                    //如果没有则代表要等待新的进料任务
                    outIndex = 0;
                    break;
                }
            }

            //上升Z轴
            ret = motion.Move(coords[0].MZ.num, 0, true, ref err);
            if (!ret) goto ERR;
            ret = motion.WaitAxis(coords[0].MZ.num, 0, 0.1f, ref err);
            if (!ret) goto ERR;

            //上升移载气缸
            ret = SwitchPalletizeOut(true, ref err);
            if (!ret) goto ERR;

            return true;
        ERR:
            return false;
        }


        public bool Stop(ref int err)
        {
            _state = TaskState.IDEL;
            _palletizeState = PalletizeState.IDEL;
            _leftPlat = PlatState.IDEL;
            _rightPlat = PlatState.IDEL;
            _pasue = false;
            _emerg = false;
            platOutIndex = 0;
            outIndex = 0;
            outVacuumIndex = 0;
            HavePcb = false;

            return true;
        }

        public bool Cleaning(ref int err)
        {
            //通知PLC 停止
            plc.SetOutput(529, 1, ref err);
            return true;
        }
        public bool  CleaningCompleted(ref int err)
        {

            return true;
        }

        /// <summary>
        /// 暂停
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool MovePause( ref int err)
        {
            _pasue = true;

                //暂停  要发消息给PLC 
             bool ret= plc.SetOutput(531,1,ref err );

            return ret;
        }

        /// <summary>
        /// 恢复暂停
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool MoveResume(ref int err)
        {
            _pasue = false;
            pauseEvent.Set();
            return true;
        }

        /// <summary>
        /// 移栽推入通知
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool TransplantPush(bool value , ref int err)
        {
            if (value)
            {
                plc.SetOutput(534, 1, ref err);
                plc.SetOutput(536, 1, ref err);
            }
            else
            {
                plc.SetOutput(534, 0, ref err);
                plc.SetOutput(536, 0, ref err);
            }

            return true;
        }
        //出料通知
        public bool TransplantOut( ref int err)
        {
            bool ret = plc.SetOutput(535, 1, ref err);
            if (!ret) return false;
            ret = plc.SetOutput(537, 1, ref err);
            if (!ret) return false;
            return true;
        }

        //获取出板信号
        public bool DischargeAllowed(ref bool allowOut1, ref bool allowOut2, ref bool requestTake, ref bool allowTake, ref int err)
        {
            List<int> value = new List<int>();
            plc.GetInMulti(503, 506, out value, ref err);
            if (value != null && value.Count > 4)
            {
                if (value[0] == 1)
                {
                    allowOut1 = true;
                }
                else
                {
                    allowOut1 = false;
                }

                if (value[1] == 1)
                {
                    allowOut2 = true;
                }
                else
                {
                    allowOut2 = false;
                }


                if (value[2] == 1)
                {
                    requestTake = true;
                }
                else
                {
                    requestTake = false;
                }


                if (value[3] == 1)
                {
                    allowTake = true;
                }
                else
                {
                    allowTake = false;
                }

                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 急停
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public bool SwitchEmerg(bool value, ref int err)
        {
            _emerg = true;
            if (!_emerg)
            {
                //解除急停 要发消息给PLC 
            }
            else
            {
                //急停  要发消息给PLC 
            }
            return true;
        }

        public bool Start(ref int err)
        {
            _emerg = false;
            _pasue = false;
            //发送启动信号
            plc.SetOutput(528, 1, ref err);

            plc.SetOutput(538, 0, ref err);
            plc.SetOutput(539, 0, ref err);
            plc.SetOutput(534, 0, ref err);
            plc.SetOutput(535, 0, ref err);
            plc.SetOutput(536, 0, ref err);
            plc.SetOutput(537, 0, ref err);
            return true;
        }


        /// <summary>
        /// 用于适应不同设备中需要隐藏的IO点 当前功能慎用
        /// </summary>
        /// <param name="io"></param>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        private bool SwitchOutput(IOConfig io, bool value, ref int err)
        {
            bool ret = true;
            if (io.enable)
            {
                ret = motion.SetOutput(io.index, value == true ? (uint)1 : (uint)0, ref err);
            }
            return ret;
        }

        public bool GetPLCAlarm(ref int err)
        {
            throw new NotImplementedException();
        }

        public bool OutputMaterialVacuumAdsorption(bool isOpen, ref int err)
        {
            throw new NotImplementedException();
        }

        public bool WasteMaterialVacuumAdsorption(bool isOpen, ref int err)
        {
            throw new NotImplementedException();
        }

        public bool FeedVacuumAdsorption(bool isOpen, ref int err)
        {
            throw new NotImplementedException();
        }

        public bool SwitchTestMode(bool value, ref int err)
        {
            throw new NotImplementedException();
        }

        public bool RevolveMR(float dirPos, ref int err)
        {
            throw new NotImplementedException();
        }

        public bool MoveToPcbaOut(int index, ref int err, bool OKNGPos = true)
        {
            throw new NotImplementedException();
        }

        public bool OutputVacuumAdsorption(bool isOpen, int VacuumNum, bool ScrapsVacuum, ref int err)
        {
            throw new NotImplementedException();
        }

        public bool SetPcbWith(float speed, float MultiSpeed, float decTime, float SlowTime, float inWith, float outWith, float clampPcb, ref int err)
        {
            throw new NotImplementedException();
        }

        public bool FeedTrackWidth(float pos, ref int err)
        {
            throw new NotImplementedException();
        }

        public bool OutputTrackWidth(float pos, ref int err)
        {
            throw new NotImplementedException();
        }

        public bool Pause
        {
            get { return _pasue; }
        }



        public bool Emerg
        {
            get { return _emerg; }
        }
    }
}
