using Seprays.Model.Localization;
using HalconDotNet;
using Seprays.Core;
using Seprays.Cutting.Interface;
using Seprays.Model;
using Seprays.Motion;
using Seprays.Platform;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Seprays.Cutting.Cutter
{
    /// <summary>
    /// 刀具管理服务类
    /// </summary>
    public class CutterManageTool
    {
        /// <summary>
        /// 左切割档案
        /// </summary>
        private static LRParam _lParam;
        /// <summary>
        /// 右切割档案
        /// </summary>
        private static LRParam _rParam;
        /// <summary>
        /// 运动控制卡
        /// </summary>
        private static IZMSeries _motion;
        /// <summary>
        /// IO表
        /// </summary>
        private static SystemIO _systemIO;
        /// <summary>
        /// 系统档案
        /// </summary>
        private static  SystemParam _sysParam = new SystemParam();


        /// <summary>
        /// 左平台
        /// </summary>
        private static IPlatform _leftPlatform = null;

        /// <summary>
        /// 右平台
        /// </summary>
        private static IPlatform _rightPlatform  = null;

        private static bool _init = false;

        public static event CroppingPlatEventHandler.RecvIntDataEventHandler RecvEvent;
        public static bool EventReturnFlag = false;
        public static float xOffset = 0;
        public static float yOffset = 0;
        /// <summary>
        /// 主轴1是否转动
        /// </summary>
        public static bool Chief1AxisIsRotate
        {
            get; set;
        }


        /// <summary>
        /// 主轴2是否转动
        /// </summary>
        public static bool Chief2AxisIsRotate
        {
            get; set;
        }

        /// <summary>
        /// 初始化刀具管理
        /// </summary>
        /// <param name="leftParam"></param>
        /// <param name="rightParam"></param>
        /// <param name="sysParam"></param>
        /// <param name="systemIo"></param>
        /// <param name="series"></param>
        /// <param name="leftPlatform"></param>
        /// <param name="rightPlatform"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool InitCutTask(LRParam leftParam, LRParam rightParam, SystemParam sysParam, 
            SystemIO systemIo,IZMSeries series, IPlatform leftPlatform, IPlatform rightPlatform, ref int err)
        {
            err = 0;
            _leftPlatform = leftPlatform;
            _rightPlatform = rightPlatform;
            _lParam = leftParam;
            _rParam = rightParam;
            _motion = series;
            _systemIO = systemIo;

            _init = true;
            return true;
        }

        /// <summary>
        /// 手动换刀
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>   
        public static bool ManualChangeTool(int index , ref int err)
        {
            int spIndex =1;//主轴索引
            err = 0;
            DateTime sdt = DateTime.Now;
            int MoveXAxis = 0;
            int MoveYAxis = 0;
            int MoveZAxis = 0;
            //x轴丢刀位
            float dstX = 0;
            //y轴丢刀位
            float dstY = 0;
            //z轴丢刀位
            float dstZ = 0;
            //刀具有无检测位
            float brokenPos = 0;
            //手动换刀位置
            float changePos = 0;
            IPlatform platform = null;
            int dropCnt = 0;
            bool ret = true;

            if (index == 1)
            {
                dstX = _sysParam.LeftCutterDiscardPosX;
                dstY = _sysParam.CutterDiscardPosY1;
                dstZ = _sysParam.CutterDiscardHeightZ;
                brokenPos = _sysParam.BrokenNeedleTestHeightZ;
                changePos = _sysParam.ChangeLocationX;
                platform = _leftPlatform;
            }
            else if (index == 2)
            {
                dstX = _sysParam.RightCutterDiscardPosX;
                dstY = _sysParam.CutterDiscardPosY2;
                dstZ = _sysParam.CutterDiscardHeightZ2;
                brokenPos = _sysParam.BrokenNeedleTestHeightZ2;
                changePos = _sysParam.ChangeLocationX2;
                platform = _rightPlatform;
            }

            if (_sysParam.spindlesType == SpindlesType.Cutter)
            {
                MoveXAxis = _sysParam.iAxisX;
                MoveZAxis = _sysParam.iAxisZ;
                MoveYAxis = platform.DevParameter.AxisIndex;
            }
            else if (_sysParam.spindlesType == SpindlesType.DoubleCutter)
            {
                if (index == 1)
                {
                    MoveXAxis = _sysParam.iAxisX;
                    MoveZAxis = _sysParam.iAxisZ;
                    MoveYAxis = platform.DevParameter.AxisIndex;
                }
                else if (index == 2)
                {
                    spIndex = 2;
                    MoveXAxis = _sysParam.iAxisX2;
                    MoveZAxis = _sysParam.iAxisZ2;
                    MoveYAxis = platform.DevParameter.AxisIndex;
                }

            }
                //先上升Z轴
            ret = _motion.Move(MoveZAxis, 0, true, ref err);
            if (!ret) return false;
            ret = _motion.WaitAxis(MoveZAxis, 0,0.1f, ref err);
            if (!ret) return false;

            //关闭盖板
            if (_sysParam.CoverPlate)
            {
                ret = platform.CoverClose(ref err);
                if (!ret) return false;
                ret = platform.CoverDown(ref err);
                if (!ret) return false;
            }
            //停止主轴转动
           ret = ChiefAxisStop(spIndex,ref err);
            if (!ret) return false;
            //关闭主轴
           ret = SetChiefAxisSpeed(spIndex, 0,ref err);
            if (!ret) return false;
            //关闭静电吹气
           ret = SetChiefAxisCooling(spIndex,false ,ref err);
            if (!ret) return false;

            //检测主轴是否停止转动
            if (index == 1)
            {
                while (Chief1AxisIsRotate)
                {
                    if ((DateTime.Now - sdt).TotalMilliseconds > 8000)
                    {
                        err = (int)SystemErr.Err_Cutter_Rotate_Failed;
                        return false;
                    }
                    Thread.Sleep(100);
                }
            }
            else if (index == 2)
            {
                while (Chief2AxisIsRotate)
                {
                    if ((DateTime.Now - sdt).TotalMilliseconds > 8000)
                    {
                        err = (int)SystemErr.Err_Cutter_Rotate_Failed;
                        return false;
                    }
                    Thread.Sleep(100);
                }
            }

            //移动到丢刀位
            int[] axislist = { MoveXAxis, MoveYAxis };
            float[] poslist = { dstX, dstY };
            ret = _motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err); //X，Y轴移动到丢刀上位置
            if (!ret) return false;
            ret = _motion.WaitAxis(axislist, poslist, 0.01f, ref err);
            if (!ret) return false;

            DROP:

            //下降Z轴到丢刀位
            ret = _motion.Move(MoveZAxis, dstZ, true, ref err); ;//Z轴下移动到丢刀位置
            if (!ret) return false;
            ret = _motion.WaitAxis(MoveZAxis, dstZ, 0.01f, ref err);
            if (!ret) return false;
            //放松夹筒 
             ret = SetChiefAxisclamp(spIndex, true,ref err);
            if (!ret) return false;
            Thread.Sleep(500);
            ret = SetChiefAxisclamp(spIndex, false, ref err);
            if (!ret) return false;
            Thread.Sleep(500);
            ret = SetChiefAxisclamp(spIndex, true, ref err);
            if (!ret) return false;
            Thread.Sleep(500);
            //移动Z轴到刀具检测位
            ret = _motion.Move(MoveZAxis, brokenPos, true, ref err); ;
            if (!ret) return false;
            ret = _motion.WaitAxis(MoveZAxis, brokenPos, 0.01f, ref err);
            if (!ret) return false;
            //检测是否有刀 
            uint Portstate = 0;
            if (index ==1 )
            {
                ret = _motion.GetInput(_systemIO.Input.CutterCheck.index, ref Portstate, ref err);
                if (!ret) return false;
            }
            else  if( index ==2 )
            {
                //这里待完善 如果是双主轴 IO点位需要改变
                //ret = _motion.GetInput(_systemIO.Input.CutterCheck.index, ref Portstate, ref err);
                // if (!ret) return false;
            }

            if (Portstate == 1)
            {
                if (dropCnt < 2)
                {
                    dropCnt++;
                    goto DROP;
                }
                else
                {
                    //err = (int)SystemErr.Err_Cutter_CutterDiscard_Failed;
                    //return false;
                    RecvEvent("检测到铣刀无法丢弃，请人工确认。如果已经正常丢弃，点击确认将继续换刀；如果确定未正常丢弃，请按下急停检查硬件(可以点击下方 主轴筒夹 松开主轴筒夹)", (int)EventType.Cutter_CutterDiscard_Failed);
                    FormToolChange formToolChange = new FormToolChange(_motion, _systemIO);
                    formToolChange.ShowDialog();
                }

            }
            //上升Z轴
            ret = _motion.Move(MoveZAxis, 0, true, ref err);
            if (!ret) return false;
            ret = _motion.WaitAxis(MoveZAxis, 0, 0.01f, ref err);
            if (!ret) return false;
            //移动到手动换到位
            ret = _motion.Move(MoveXAxis, changePos, true, ref err);
            if (!ret) return false;
            ret = _motion.WaitAxis(MoveXAxis, changePos, 0.01f, ref err);
            if (!ret) return false;

            return true;

        }


        /// <summary>
        /// 自动换刀
        /// </summary>
        /// <param name="index">平台索引</param>
        /// <param name="complete">换刀是否完成</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool AutoChangeTool(int index,ref bool complete, ref int err)
        {
            bool ret = true;
            float curposX1 = 0;
            float curposX2 = 0;
            float pos = 0;
            DateTime sdt = DateTime.Now;
            float dst = 0;
            float dst1 = 0;
            float dst2 = 0;
            int MoveXAxis =100;
            int MoveYAxis =100;
            int MoveZAxis =100;
            int spIndex = 1;
            IPlatform platform = null;
            uint iostate = 0;
            float CompensationValue = 0;
            float dstX = 0;
            float dstY = 0;

            if (index == 1)
            {
                platform = _leftPlatform;
                MoveXAxis = _sysParam.iAxisX;
                MoveZAxis = _sysParam.iAxisZ;
                MoveYAxis = platform.DevParameter.AxisIndex;
                dstX = _sysParam.LeftCutterDiscardPosX;
                dstY = _sysParam.CutterDiscardPosY1;
            }
            else if (index == 2 )
            {
                platform = _rightPlatform;
                MoveXAxis = _sysParam.iAxisX;
                MoveZAxis = _sysParam.iAxisZ;
                MoveYAxis = platform.DevParameter.AxisIndex;
                if (_sysParam.spindlesType == SpindlesType.DoubleCutter)
                {
                    MoveXAxis = _sysParam.iAxisX2;
                    MoveZAxis = _sysParam.iAxisZ2;
                    spIndex = 2;
                }
                dstX = _sysParam.RightCutterDiscardPosX;
                dstY = _sysParam.CutterDiscardPosY2;
            }

            //先上升轴 
            ret = _motion.Move(MoveZAxis, 0, true, ref err);
            if (!ret) return false;
            ret = _motion.WaitAxis(MoveZAxis, 0, 0.1f, ref err);
            if (!ret) return false;

            ////停止主轴转动
            //ret = ChiefAxisStop(spIndex, ref err);
            //if (!ret) return false;
            ////关闭主轴
            //ret = SetChiefAxisSpeed(spIndex, 0, ref err);
            //if (!ret) return false;
            ////关闭静电吹气
            //ret = SetChiefAxisCooling(spIndex, false, ref err);
            //if (!ret) return false;

            //关闭平台盖板
            if (_sysParam.CoverPlate)
            {
                ret = platform.CoverClose(ref err);
                if (!ret) return false;
                ret = platform.CoverDown(ref err);
                if (!ret) return false;
            }
            //检测主轴是否停止转动
            if (spIndex == 1)
            {
                while (Chief1AxisIsRotate)
                {
                    if ((DateTime.Now - sdt).TotalMilliseconds > 8000)
                    {
                        err = (int)SystemErr.Err_Cutter_Rotate_Failed;
                        return false;
                    }
                    Thread.Sleep(100);
                }
            }
            else if (spIndex == 2)
            {
                while (Chief2AxisIsRotate)
                {
                    if ((DateTime.Now - sdt).TotalMilliseconds > 8000)
                    {
                        err = (int)SystemErr.Err_Cutter_Rotate_Failed;
                        return false;
                    }
                    Thread.Sleep(100);
                }
            }
        ReGrab:

            //先上升轴 
            ret = _motion.Move(MoveZAxis, 0, true, ref err);
            if (!ret) return false;
            ret = _motion.WaitAxis(MoveZAxis, 0, 0.1f, ref err);
            if (!ret) return false;

            //移动到丢刀位置 丢刀
            ret = DropChief(index,ref err);
            if (!ret) return false;

            //如果库存数量为0，退出换刀
            if (_sysParam.CutterNumber == 0)//步骤4：
            {
                err =(int)SystemErr.Err_Cutter_Inventory_Failed;
                return false;
            }
            int[] axislist = new int[2] ;
            float[] poslist = new float[2] ;


            int cn = 0;
            if(index ==1 )
            {
                cn = _sysParam.platCutterNum - _sysParam.LeftCutterNumber;
            }
            else if (index ==2 )
            {
                cn =10+ _sysParam.platCutterNum - _sysParam.RightCutterNumber;
            }

            if (_sysParam.BaseCutterPos[cn].X <= 0 &&
                    _sysParam.BaseCutterPos[cn].Y <= 0)
            {
                err =(int)SystemErr.Err_Cutter_Targetlocation_Failed;
                return false;
            }

            //开始换刀
            for (int i = cn; i < _sysParam.platCutterNum; i++)
            {
                //先上升Z轴
                ret = MoveToCameraFocalDistance(index, false, true, ref err);
                if (!ret) return false;
                //移动到刀具位
                axislist = new int[] { MoveXAxis, MoveYAxis };
                poslist = new float[] { _sysParam.BaseCutterPos[cn].X, _sysParam.BaseCutterPos[cn].Y };

                ret = _motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
                if (!ret) return false;
                ret = _motion.WaitAxis(axislist, poslist, 0.01f, ref err);
                if (!ret) return false;
                ret = MoveToCameraFocalDistance(index, true, true, ref err);
                if (!ret) return false;

                try
                {
                    _sysParam.CutterNumber--;
                    if (index == 1)
                    {
                        _sysParam.LeftCutterNumber--;
                    }
                    else if (index == 2)
                    {
                        _sysParam.RightCutterNumber--;
                    }
                    //查找Mark点
                    RecvEvent("FindMark", 0);
                    if (!EventReturnFlag)
                    {
                        RecvEvent("Err", (int)SystemErr.Err_Cutter_Search_Failed);
                        if (_sysParam.CutterNumber == 0)
                        {
                            err = (int)SystemErr.Err_Cutter_Targetlocation_Failed;
                            return false;
                        }
                    }
                    else
                    {
                        break;
                    }
                    cn++;
                }
                catch { }
            }

            //移动刀
            PointF curPointF = new PointF();
            axislist = new int[] { MoveXAxis, MoveYAxis };
            curPointF.X = _sysParam.BaseCutterPos[cn].X;
            curPointF.Y = _sysParam.BaseCutterPos[cn].Y;
            curPointF.X = curPointF.X + _sysParam.deviationXY.X + xOffset;
            curPointF.Y = curPointF.Y + _sysParam.deviationXY.Y + yOffset;
            poslist = new float[] { curPointF.X, curPointF.Y };
            ret = _motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
            if (!ret) return false;
            _motion.WaitAxis(axislist, poslist, 0.01f, ref err);
            if (!ret) return false;

            //松开套筒
            ret = SetChiefAxisclamp(spIndex, true,ref err);
            if (!ret) return false;

            //移动Z轴到取刀处  
           ret = MoveZToChangeToolTask(index , ref err);
            if (!ret) return false;
            Thread.Sleep(200);
            //夹紧套筒
            ret = SetChiefAxisclamp(index ,false,ref err);
            if (!ret) return false;
            Thread.Sleep(200);

            //移动Z轴到开始检测处
            ret = MoveZToBrokenKnifeStartPos(spIndex, ref err);
            if (!ret) return false;

            //不做断刀检测
            if (!_sysParam.BrokenCheck)
            {
                return true;
            }
            Thread.Sleep(200);

            //移动Z轴到结束检测处
            ret = MoveZToBrokenKnifeEndPos(spIndex, ref err);
            if (!ret) return false;

            iostate = 0;
            if (spIndex == 1)
            {
                ret = _motion.GetInput(_systemIO.Input.CutterCheck.index, ref iostate, ref err);
                if (!ret) return false;
            }
            else if (spIndex == 2)
            {
                //待添加双主轴对应参数IO 
                //ret = _motion.GetInput(_systemIO.Input.CutterCheck.index, ref iostate, ref err);
                //if (!ret) return false;
            }
            sdt = DateTime.Now;
            while (iostate == 1)//直到传感器没有信号
            {
                if ((DateTime.Now - sdt).TotalMilliseconds > 10000)//如果超时
                {
                    err =(int)SystemErr.Err_Cutter_Check_Failed;
                    return false;
                }
                Thread.Sleep(5);
                if (spIndex == 1)
                {
                    ret = _motion.GetInput(_systemIO.Input.CutterCheck.index, ref iostate, ref err);
                    if (!ret) return false;
                }
                else if (spIndex == 2)
                {
                    //待添加双主轴对应参数IO 
                    //ret = _motion.GetInput(_systemIO.Input.CutterCheck.index, ref iostate, ref err);
                    //if (!ret) return false;
                }
            }
            pos = 0;
            ret = _motion.GetPosition(MoveZAxis, ref pos, ref err);
            if (!ret) return false;
            ret = _motion.Stop(MoveZAxis,ref err,2);
            if (!ret) return false;
            //要确认Z轴真实停止下来
            ret = _motion.WaitAxis(MoveZAxis, ref err);
            if (!ret) return false;

            ret = CompareCutLength(spIndex, pos, ref dst1, ref dst2);
            if (!ret) 
            {
                //这里待处理
                string msg = Lang.T("换刀没有换好，请检查！\\r\\n测量值：") + dst1.ToString("f3") + Lang.T("\\r\\n设置值：") + dst2.ToString("f3");
                RecvEvent(msg, -1);

                goto ReGrab;
            }

            //铣刀直径检测
            if (!_sysParam.DiameterCheck)
            {
                return true;
            }
            //移动X,Y轴到直径检测处
            axislist = new int[] { MoveXAxis, MoveYAxis };
            if (index==1)
            {
                curPointF.X = _sysParam.LeftDiameterTestPosX;
                curPointF.Y = _sysParam.DiameterTestStartPosY1;
            }
            else
            {
                curPointF.X = _sysParam.RightDiameterTestPosX;
                curPointF.Y = _sysParam.DiameterTestStartPosY2;
            }
            poslist = new float[] { curPointF.X, curPointF.Y };
          ret =  _motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
            if (!ret) return false;

            ret = _motion.WaitAxis(axislist, poslist, 0.01f, ref err);
            if (!ret) return false;

            //Z轴下移到直径检测处
            ret = MoveZToDiamCheckPos(index,ref err);
            if (!ret) return false;

            if (index ==1)
            {
                dst = _sysParam.DiameterTestStartPosY1 + _sysParam.CutterDiameter * 2 + 3;
                CompensationValue = _sysParam.LeftCutterDiameterCompensation;
                dst1 = _sysParam.DiameterTestStartPosY1 - _sysParam.CutterDiameter * 2 - 7;

            }
            else if(index == 2)
            {
                dst = _sysParam.DiameterTestStartPosY2 + _sysParam.CutterDiameter * 2 + 3;
                CompensationValue = _sysParam.RightCutterDiameterCompensation;
                dst1 = _sysParam.DiameterTestStartPosY2 - _sysParam.CutterDiameter * 2 - 7;
            }
            ret = _motion.Move(MoveYAxis, dst, true, ref err);
            if (!ret) return false;
           ret =_motion.WaitAxis(MoveYAxis,dst,0.1f, ref err);
            if (!ret) return false;

            AxisParameter parameter = new AxisParameter();
            parameter.speed = 3f;
            ret = _motion.Move(MoveYAxis, parameter, dst1, true, ref err);
            if (!ret) return false;

            iostate = 0;
            int IoNum = 0;
            if (index == 1)
            {
                IoNum = _systemIO.Input.LeftCutterCheck.index;
            }
            else
            {
                IoNum = _systemIO.Input.RightCutterCheck.index;

            }
           ret =  _motion.GetInput(IoNum, ref iostate, ref err);
            if (!ret) return false;
            sdt = DateTime.Now;
            while (iostate == 0)
            {
                if ((DateTime.Now - sdt).TotalMilliseconds > 10000)
                {
                    err = (int)SystemErr.Err_Cutter_Check_Failed;
                    return false;
                }
                Thread.Sleep(5);
                ret = _motion.GetInput(IoNum, ref iostate, ref err);
                if (!ret) return false;
            }
            sdt = DateTime.Now;
            pos = 0;
            ret = _motion.GetPosition(MoveYAxis, ref pos, ref err);
            if (!ret) return false;
            //刚感应到的位置
            curposX1 = pos;

            while (iostate == 1)
            {
                if ((DateTime.Now - sdt).TotalMilliseconds > 10000)
                {
                    err = (int)SystemErr.Err_Cutter_Check_Failed;
                    return false;
                }
                Thread.Sleep(5);
                ret = _motion.GetInput(IoNum, ref iostate, ref err);
                if (!ret) return false;
            }
            pos = 0;
            ret = _motion.GetPosition(MoveYAxis, ref pos, ref err);
            if (!ret) return false;
            //感应结束的位置
            curposX2 = pos;

            ret = _motion.Stop(MoveYAxis,ref err,2);
            if (!ret) return false;
            ret = _motion.WaitAxis(MoveYAxis, ref err);
            if (!ret) return false;

            ret = MoveToCameraFocalDistance(index ,false, true, ref err);
            if (!ret) return false;

            float dstCompare = Math.Abs(curposX2 - curposX1);
            dstCompare = (float)Math.Abs(dstCompare + CompensationValue);
     
           
             ret = platform.MoveToSafebyTask(ref err);
            if (!ret) return false;

            if (Math.Abs(dstCompare - _sysParam.CutterDiameter) < 0.12)
            {
               string msg = Lang.T("换刀完成\\r\\n测量直径：")  + dstCompare.ToString("f3") + Lang.T("\\r\\n设置直径：") + _sysParam.CutterDiameter.ToString("f3"); 

                RecvEvent(msg, -1);
            }
            else
            {
                string msg = Lang.T("铣刀直径不对\\r\\n测量直径：") + dstCompare.ToString("f3") + Lang.T("\\r\\n设置直径：") + _sysParam.CutterDiameter.ToString("f3");
                RecvEvent(msg, -1);
                goto ReGrab;
            }

            return true;
        }

        /// <summary>
        /// 移动到丢刀高度
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool MoveZToDumpPos(int index, ref int err)
        {
            float pos = 0;
            err = 0;
            bool ret = true;
            int nAxis = _sysParam.iAxisZ;

            if (index == 1)
            {
                pos = _sysParam.CutterDiscardHeightZ;
            }
            else if (index == 2)
            {
                pos = _sysParam.CutterDiscardHeightZ2;
                if(_sysParam.spindlesType == SpindlesType.DoubleCutter)
                {
                    nAxis = _sysParam.iAxisZ2;
                }
            }
            ret = _motion.Move(nAxis,pos,true,ref err);
            if (!ret) return false;
            ret = _motion.WaitAxis(nAxis, pos, 0.1f, ref err);
            if (!ret) return false;

            return ret;
        }   

        /// <summary>
        /// 移动到相机位焦点
        /// </summary>
        /// <param name="index">平台索引</param>
        /// <param name="status"></param>
        /// <param name="ToolChangeFlag"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool MoveToCameraFocalDistance(int index, bool status, bool ToolChangeFlag, ref int err)
        {
            float pos = 0;
            err = 0;
            bool ret = true;
            int nAxis = _sysParam.iAxisZ;
            if (index == 1)
            {
                if (!status)
                {
                    pos = 0;
                }
                else
                {
                    pos = _lParam.CameraFocalDistance;
                    if (ToolChangeFlag)
                    {
                        pos = _sysParam.LeftCutterTestFocalDistance;
                    }
                }
            }
            else if (index == 2)
            {
                if (!status)
                {
                    pos = 0;
                }
                else
                {
                    pos = _rParam.CameraFocalDistance;
                    if (ToolChangeFlag)
                    {
                        pos = _sysParam.RightCutterTestFocalDistance;
                    }
                }
                if (_sysParam.spindlesType == SpindlesType.DoubleCutter)
                {
                    nAxis = _sysParam.iAxisZ2;
                }
            }

            ret = _motion.Move(nAxis, pos, true, ref err);
            if (!ret) return false;
            ret = _motion.WaitAxis(nAxis, pos, 0.1f, ref err);
            if (!ret) return false;

            return ret;
        }


        /// <summary>
        /// 提示换刀
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool TipChangeTool(ref int err)
        {
            return true;
        }

        /// <summary>
        /// 断刀检测
        /// </summary>
        /// <param name="index">主轴索引</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool BrokenKnifeCheck(int index, ref int err)
        {
            bool ret = true;
            ////停止主轴转动
            //ret = ChiefAxisStop(index, ref err);
            //if (!ret) return false;
            ////关闭主轴
            //ret = SetChiefAxisSpeed(index, 0, ref err);
            //if (!ret) return false;
            ////关闭静电吹气
            //ret = SetChiefAxisCooling(index, false, ref err);
            //if (!ret) return false;


            DateTime sdt = DateTime.Now;
            ////检测主轴是否停止转动
            //if (index == 1)
            //{
            //    while (Chief1AxisIsRotate)
            //    {
            //        if ((DateTime.Now - sdt).TotalMilliseconds > 8000)
            //        {
            //            err = (int)SystemErr.Err_Cutter_Rotate_Failed;
            //            return false;
            //        }
            //        Thread.Sleep(100);
            //    }
            //}
            //else if (index == 2)
            //{
            //    while (Chief2AxisIsRotate)
            //    {
            //        if ((DateTime.Now - sdt).TotalMilliseconds > 8000)
            //        {
            //            err = (int)SystemErr.Err_Cutter_Rotate_Failed;
            //            return false;
            //        }
            //        Thread.Sleep(100);
            //    }
            //}

            //移动Z轴到开始检测处
            ret = MoveZToBrokenKnifeStartPos(index, ref err);
            if (!ret) return false;

            //移动Z轴到结束检测处
            ret = MoveZToBrokenKnifeEndPos(index, ref err);
            if (!ret) return false;
            int nAxis = _sysParam.iAxisZ;
            int ioNum = _systemIO.Input.CutterCheck.index;
            uint iostate = 0;
            if (index == 2)
            {
                nAxis = _sysParam.iAxisZ2;
                //待添加双主轴对应参数IO 
                //ioNum = _systemIO.Input.CutterCheck.index;
                //ret = _motion.GetInput(_systemIO.Input.CutterCheck.index, ref iostate, ref err);
                //if (!ret) return false;
            }
            ret = _motion.GetInput(ioNum, ref iostate, ref err);
            if (!ret) return false;
            sdt = DateTime.Now;
            while (iostate == 1)//直到传感器没有信号
            {
                if ((DateTime.Now - sdt).TotalMilliseconds > 10000)//如果超时
                {
                    err = (int)SystemErr.Err_Cutter_Check_Failed;
                    return false;
                }
                Thread.Sleep(5);
                ret = _motion.GetInput(ioNum, ref iostate, ref err);
                if (!ret) return false;
            }

            float pos = 0;
            ret = _motion.GetPosition(nAxis, ref pos, ref err);
            if (!ret) return false;

            ret = _motion.Stop(nAxis, ref err, 2);
            if (!ret) return false;
            //要确认Z轴真实停止下来
            ret = _motion.WaitAxis(nAxis, ref err);
            if (!ret) return false;
            float dst1 = 0;
            float dst2 = 0;
            ret = CompareCutLength(index, pos, ref dst1, ref dst2);
            if (!ret)
            {
                err = (int)SystemErr.Err_Cutter_LenghtCheck_Failed;
                return false;
            }
            return true;
        }

        /// <summary>
        /// 直径检测
        /// </summary>
        /// <param name="index">平台索引</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool DiameterCheck(int index,ref int err)
        {

            return true;
        }


        /// <summary>
        ///  主轴启动
        /// </summary>
        /// <param name="index">主轴索引</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool ChiefAxisStart(int index, ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_CutTask_NOT_INIT;
                return false;
            }
            bool ret = true;
            if (_sysParam.spindlesType == SpindlesType.DoubleCutter)
            {
                if (index == 1)
                {
                    ret = _motion.SetOutput(_systemIO.Output.SpindleCooling.index, 1, ref err);
                    if (!ret) return false;
                    ret = _motion.SetOutput(_systemIO.Output.SpindleStart.index, 1, ref err);
                    if (!ret) return false;
                }
                else if (index == 2)
                {
                    //待添加双主轴IO参数
                    //_motion.SetOutput(_systemIO.Output.SpindleCooling.index, 1, ref err);
                    //_motion.SetOutput(_systemIO.Output.SpindleStart.index, 1, ref err);
                }
            }
            else if (_sysParam.spindlesType == SpindlesType.Cutter)
            {
                ret = _motion.SetOutput(_systemIO.Output.SpindleCooling.index, 1, ref err);
                if (!ret) return false;
                ret = _motion.SetOutput(_systemIO.Output.SpindleStart.index, 1, ref err);
                if (!ret) return false;
            }
            ret = SetChiefAxisSpeed(index,0, ref err);

            return ret;
        }

        /// <summary>
        /// 主轴停止转动
        /// </summary>
        /// <param name="index">主轴索引</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool ChiefAxisStop(int index,  ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_CutTask_NOT_INIT;
                return false;
            }
            bool ret = true;
            ret = _motion.SetOutput(_systemIO.Output.SpindleCooling.index, 0, ref err);
            if (!ret) return false;
            ret = _motion.SetOutput(_systemIO.Output.SpindleStart.index, 0, ref err);
            if (!ret) return false;
            ret = SetChiefAxisSpeed(index,0, ref err);
            return ret;
        }

        /// <summary>
        /// 设置主轴转速
        /// </summary>
        /// <param name="index">主轴索引</param>
        /// <param name="speed"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool SetChiefAxisSpeed(int index , int speed, ref int err)
        {
            if (!_init)
            {
                err = (int)SystemErr.Err_CutTask_NOT_INIT;
                return false;
            }
            bool ret = true;
            if (index == 1)
            {
                if (speed == 0)
                {
                    ret = _motion.SetOutput(_systemIO.Output.SpindleSpeed1.index, 0, ref err);
                    if (!ret) return false;
                }
                else if (speed == 1)
                {
                    if (!ret) return false;
                    ret = _motion.SetOutput(_systemIO.Output.SpindleSpeed1.index, 1, ref err);
                    Thread.Sleep(1000);
                    ret = _motion.SetOutput(_systemIO.Output.SpindleSpeed2.index, 1, ref err);
                    if (!ret) return false;

                }
            }
            else if(index == 2 )
            {
                //待添加对应IO
                //if (speed == 0)
                //{
                //    ret = _motion.SetOutput(_systemIO.Output.SpindleSpeed1.index, 0, ref err);
                //    if (!ret) return false;
                //}
                //else if (speed == 1)
                //{
                //    if (!ret) return false;
                //    ret = _motion.SetOutput(_systemIO.Output.SpindleSpeed1.index, 1, ref err);
                //    Thread.Sleep(1000);
                //    ret = _motion.SetOutput(_systemIO.Output.SpindleSpeed2.index, 1, ref err);
                //    if (!ret) return false;

                //}
            }
            return ret;
        }

        /// <summary>
        /// 主轴冷却
        /// </summary>     
        public static bool SetChiefAxisCooling(int index, bool status, ref int err)
        {
            bool ret = true;
            uint pValue = 0;
            if (status == true)
                pValue = 1;
            else
                pValue = 0;

            if (index == 1)
            {
               ret =  _motion.SetOutput(_systemIO.Output.SpindleCooling.index, pValue, ref err);
            }
            else if (index == 2)
            {
                //待添加第二主轴对应IO
                //ret = _motion.SetOutput(_systemIO.Output.SpindleCooling.index, pValue, ref err);
            }
            return ret;
        }

        /// <summary>
        /// 主轴筒夹张关
        /// </summary>     
        public static bool SetChiefAxisclamp(int index ,bool status,ref int err)
        {
            bool ret = true;
            uint pValue = 0;
            if (status == true)
                pValue = 1;
            else
                pValue = 0;
            if (index == 1)
            {
                ret = _motion.SetOutput(_systemIO.Output.SpindleClamp.index, pValue, ref err);
            }
            else if (index == 2)
            {
                //待添加第二主轴对应IO
                // ret = _motion.SetOutput(_systemIO.Output.SpindleClamp.index, pValue, ref err);
            }
            return ret;
        }

        /// <summary>
        /// 丢刀并检测是否丢刀成功
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool DropChief(int index, ref int err)
        {
            bool ret = true;
            float dstX = 0;
            float dstY = 0;
            float dstZ = 0;
            float brokenPos = 0;
            int MoveXAxis = 100;
            int MoveYAxis = 100;
            int MoveZAxis = 100;
            int spIndex = 1;
            int dropCnt = 0;
            if (index == 1)
            {
                MoveXAxis = _sysParam.iAxisX;
                MoveYAxis = _sysParam.iAxisY1;
                MoveZAxis = _sysParam.iAxisZ;
                dstX = _sysParam.LeftCutterDiscardPosX;
                dstY = _sysParam.CutterDiscardPosY1;
                dstZ = _sysParam.CutterDiscardHeightZ;
                brokenPos = _sysParam.BrokenNeedleTestHeightZ;
            }
            else if (index == 2)
            {
                MoveXAxis = _sysParam.iAxisX;
                MoveYAxis = _sysParam.iAxisY2;
                MoveZAxis = _sysParam.iAxisZ;
                dstY = _sysParam.CutterDiscardPosY2;
                dstZ = _sysParam.CutterDiscardHeightZ2;
                dstZ = _sysParam.CutterDiscardHeightZ2;
                brokenPos = _sysParam.BrokenNeedleTestHeightZ2;
                if (_sysParam.spindlesType == SpindlesType.DoubleCutter)
                {
                    MoveXAxis = _sysParam.iAxisX2;
                    MoveZAxis = _sysParam.iAxisZ2;
                    spIndex = 2;
                }

            }

            int[] axislist = { MoveXAxis, MoveYAxis };
            float[] poslist = { dstX, dstY };
            ret = _motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
            if (!ret) return false;
            ret = _motion.WaitAxis(axislist, poslist, 0.01f, ref err);
            if (!ret) return false;

            DROP:
            //下降Z轴到丢刀位
            ret = _motion.Move(MoveZAxis, dstZ, true, ref err); ;
            if (!ret) return false;
            ret = _motion.WaitAxis(MoveZAxis, dstZ, 0.01f, ref err);
            if (!ret) return false;
            //放松夹筒 
            ret = SetChiefAxisclamp(spIndex, true, ref err);
            if (!ret) return false;
            Thread.Sleep(500);
            ret = SetChiefAxisclamp(spIndex, false, ref err);
            if (!ret) return false;
            Thread.Sleep(500);
            ret = SetChiefAxisclamp(spIndex, true, ref err);
            if (!ret) return false;
            Thread.Sleep(500);

            //移动Z轴到刀具检测位
            ret = _motion.Move(MoveZAxis, brokenPos, true, ref err); ;
            if (!ret) return false;
            ret = _motion.WaitAxis(MoveZAxis, brokenPos, 0.01f, ref err);
            if (!ret) return false;
            //检测是否有刀 
            uint Portstate = 0;
            if (spIndex == 1)
            {
                ret = _motion.GetInput(_systemIO.Input.CutterCheck.index, ref Portstate, ref err);
                if (!ret) return false;
            }
            else if (spIndex == 2)
            {
                //这里待完善 如果是双主轴 IO点位需要改变
                //ret = _motion.GetInput(_systemIO.Input.CutterCheck.index, ref Portstate, ref err);
                // if (!ret) return false;
            }

            if (Portstate == 1)
            {
                if (dropCnt < 2)
                {
                    dropCnt++;
                    goto DROP;
                }
                else
                {
                    //err = (int)SystemErr.Err_Cutter_CutterDiscard_Failed;
                    //return false;
                    RecvEvent("检测到铣刀无法丢弃，请人工确认。如果已经正常丢弃，点击确认将继续换刀；如果确定未正常丢弃，请按下急停检查硬件(可以点击下方 主轴筒夹 松开主轴筒夹)", (int)EventType.Cutter_CutterDiscard_Failed);
                    FormToolChange formToolChange = new FormToolChange(_motion, _systemIO);
                    formToolChange.ShowDialog();
                }

            }

            return ret;
        }

        /// <summary>
        /// 移动Z轴到抓取铣刀位置任务
        /// </summary>
        /// <param name="index">主轴索引</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool MoveZToChangeToolTask(int index , ref int err)
        {
            float pos = 0;
            bool ret;
            err = 0;
            int nAxis = _sysParam.iAxisZ;
            if (index == 1)
            {
                pos = _sysParam.GraspingNeedlePosZ;
            }
            else
            {
                pos = _sysParam.GraspingNeedlePosZ2;
                nAxis = _sysParam.iAxisZ2;
            }
            ret = _motion.Move(nAxis, pos, true, ref err);
            if (!ret) return false;
            ret = _motion.WaitAxis(nAxis, pos, 0.1f, ref err);
            if (!ret) return false;

            if (index == 1)
                pos = _sysParam.GraspingNeedlePosZ + 20;
            else
                pos = _sysParam.GraspingNeedlePosZ2 + 20;

            AxisParameter parameter = new AxisParameter();
            parameter.speed = 8;
            ret = _motion.Move(nAxis, parameter, pos, true, ref err);
            if (!ret) return false;
            ret = _motion.WaitAxis(nAxis, pos, 0.1f, ref err);
            if (!ret) return false;

            return ret;
        }

        /// <summary>
        /// 铣刀长度检测开始位置
        /// </summary>
        /// <param name="index">主轴编号</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool MoveZToBrokenKnifeStartPos(int index, ref int err)
        {
            bool ret = true;
            int nAxis = _sysParam.iAxisZ;
            float pos = 0;
            if(index ==1)
            {
                pos= _sysParam.BrokenNeedleTestHeightZ;
            }
            else if(index ==2)
            {
                nAxis = _sysParam.iAxisZ2;
                pos = _sysParam.BrokenNeedleTestHeightZ2;
            }
            ret = _motion.Move(nAxis, pos, true, ref err);
            if (!ret) return false;
            ret = _motion.WaitAxis(nAxis, pos, 0.1f, ref err);
            if (!ret) return false;
            return ret;
        }

        /// <summary>
        /// 移动Z轴到铣刀长度检测结束位置
        /// </summary>
        /// <param name="index">主轴编号</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool MoveZToBrokenKnifeEndPos(int index, ref int err)
        {

            bool ret = true;
            int nAxis = _sysParam.iAxisZ;
            float pos = 0;
            if (index == 1)
            {
                pos = _sysParam.BrokenNeedleTestHeightZ - 20;
            }
            else if (index == 2)
            {
                nAxis = _sysParam.iAxisZ2;
                pos = _sysParam.BrokenNeedleTestHeightZ2-20;
            }
            AxisParameter parameter = new AxisParameter();
            parameter.speed = 5;      
            ret = _motion.Move(nAxis, parameter, pos, true, ref err);
            if (!ret) return false;

            return ret;

        }

        /// <summary>
        ///  比较Z轴长度
        /// </summary>
        /// <param name="len"></param>  
        public static bool CompareCutLength(int index, float len, ref float dst1, ref float dst2)
        {
            float pos = 0;
            float dst = 0;
            if (index == 1)
            {
                pos = _sysParam.BrokenNeedleTestHeightZ;
                dst = _sysParam.CutterTestHeightZ;
            }
            else if (index ==2 )
            {
                pos = _sysParam.BrokenNeedleTestHeightZ2;
                dst = _sysParam.CutterTestHeightZ2;
            }
            dst1 = Math.Abs(len - pos);
            dst2 = Math.Abs(dst - pos);
            if (Math.Abs(dst1 - dst2) < 2.0)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 移动Z轴到铣刀直径检测位置任务
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static  bool MoveZToDiamCheckPos(int index, ref int err)
        {
            float pos = 0;
            bool ret= false;
            err = 0;
            int nAxis = _sysParam.iAxisZ;
            if (index == 1)
            {
                pos = _sysParam.DiameterTestPosZ;
            }
            else if (index == 2)
            {
                pos = _sysParam.DiameterTestPosZ2;
                if (_sysParam.spindlesType == SpindlesType.DoubleCutter)
                {
                    nAxis = _sysParam.iAxisZ2;
                }
            }
            ret = _motion.Move(nAxis, pos, true, ref err);
            if (!ret) return false;
            ret = _motion.WaitAxis(nAxis, pos,0.1f,ref err);
            if (!ret) return false;
            return ret;
        }

    }
}
