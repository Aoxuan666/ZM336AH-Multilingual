using Seprays.Model.Localization;
using Seprays.Apparatus.Enum;
using Seprays.Apparatus.Model;
using Seprays.Core;
using Seprays.Cutting;
using Seprays.Model;
using Seprays.Model.Enum.Laser;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ZMSYSTEM.Altimetry
{
    /// <summary>
    /// 激光测高类
    /// </summary>
    public class LaserAltimetry 
    {
        private const string ThisFile = "LaserAltimetry";

        /// <summary>
        /// 初始化激光传感器
        /// </summary>
        /// <returns></returns>
        public static bool InitLaser()
        {
            switch (global.systemParameter.LaserType)
            {
                case LaserType.Motion_Card:
                    return global.motion.Handle != (IntPtr)0;
                case LaserType.ZS_Modbus:
                    ZSLaserAltimetry.Open(global.systemParameter.LaserCom);
                    return true;
            }
            return true;
        }

        /// <summary>
        /// 镭射测高
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool PCBLaserMea(int platIndex, ref int value, ref int err)
        {
            bool ret = true;
            value = 0;
            switch (global.systemParameter.LaserType)
            {
                case LaserType.Motion_Card:
                    ret= PCBLaserMeaByMotion(platIndex, ref value, ref err);
                    break;
                case LaserType.ZS_Modbus:
                    ret = PCBLaserMeaByZSCom(platIndex, ref value,ref err);
                    break;
            }
            return ret;
        }
        /// <summary>
        /// 镭射测高
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool PCBLaserMeaByZSCom(int platIndex, ref int value, ref int err)
        {
            bool ret = true;
            value = 0;
            err = 0;
            int cnt = 0;
            START:
            value = 0;
            if (global.IsDoubleSpindles)
            {
                if (global.systemParameter.LaserLocationZ)
                {
                    ret = ZSLaserAltimetry.GetLaserValue(platIndex, ref value);
                }
                else
                {
                    ret = ZSLaserAltimetry.GetLaserValue(1, ref value);
                }
            }
            else
            {
                ret = ZSLaserAltimetry.GetLaserValue(1, ref value);
            }
            if (!ret)
            {
                //if (cnt < 3)
                if (cnt < 3 && global.RunFlag && !global.IsEmerg)
                {
                    cnt++;
                    Thread.Sleep(20);
                    goto START;
                }
                ret = false;
                err = (int)SystemErr.ERR_Laser_Receive_Fail;
                MyLog.ErrLog(" ERR:" + err);
            }
            return ret;
        }
        /// <summary>
        /// 镭射测高
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool PCBLaserMeaByMotion(int platIndex, ref int value, ref int err)
        {
            bool ret = true;
            value = 0;
            List<float> list = new List<float>();
            float ad = 0f;
            int FilterNumber = 1000;
            for (int i = 0; i < FilterNumber; i++)
            {
                if (global.IsDoubleSpindles)
                {
                    if (global.systemParameter.LaserLocationZ)
                    {
                        ret = global.motion.GetMotionAD(platIndex - 1, ref ad, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); break; }
                    }
                    else
                    {
                        ret = global.motion.GetMotionAD(0, ref ad, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); break; }
                    }
                }
                else
                {
                    ret = global.motion.GetMotionAD(0, ref ad, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); break; }
                }
                list.Add(ad);
            }

            list.Sort((x, y) => x.CompareTo(y));//升序

            float sum = 0F;
            int N = 20;//N必须为偶数
                       //去掉N/2个最大值和最小值
            for (int i = N / 2; i < FilterNumber - N / 2; i++)
            {
                sum += list[i];
            }
            value = (int)Math.Floor((sum / (FilterNumber - N)));

            return ret;
        }

        private const int SampleCount = 1000;
        private const int TrimPoint = 20;
        //public static bool PCBLaserMeaByMotion(int platIndex,ref int value, ref int err)
        //{
        //    bool ret = true;
        //    value = 0;
        //    List<float> sampleList = new List<float>(SampleCount);
        //    float ad = 0f;

        //    for (int i = 0; i < SampleCount; i++)
        //    {
        //        ret = global.motion.GetMotionAD(0, ref ad, ref err);
        //        if (!ret)
        //        {
        //            sampleList.Clear();
        //            break;
        //        }

        //        if (global.IsDoubleSpindles)
        //        {
        //            if (global.systemParameter.LaserLocationZ)
        //            {
        //                ret = global.motion.GetMotionAD(platIndex - 1, ref ad, ref err);
        //                if (!ret) break;
        //            }
        //            else
        //            {
        //                ret = global.motion.GetMotionAD(0, ref ad, ref err);
        //                if (!ret) break;
        //            }
        //        }
        //        else
        //        {
        //            ret = global.motion.GetMotionAD(0, ref ad, ref err);
        //            if (!ret) break;
        //        }

        //        sampleList.Add(ad);
        //    }

        //    // 安全校验：采集数据必须完整
        //    if (sampleList.Count != SampleCount)
        //    {
        //        ret = false;
        //        return ret;
        //    }
        //    // 参数保护：防止剔除点数大于采样总量
        //    if (TrimPoint * 2 >= SampleCount)
        //    {
        //        ret = false;
        //        err = -999;
        //        return ret;
        //    }

        //    sampleList.Sort((x, y) => x.CompareTo(y));
        //    float sum = 0f;
        //    int validCount = SampleCount - TrimPoint * 2;

        //    // 跳过前TrimPoint最小值、后TrimPoint最大值
        //    for (int i = TrimPoint; i < SampleCount - TrimPoint; i++)
        //    {
        //        sum += sampleList[i];
        //    }
        //    float avg = sum / validCount;
        //    value = (int)Math.Round(avg);

        //    return ret;
        //}

        /// <summary>
        /// 获取当前测高点信息
        /// </summary>
        /// <returns></returns>
        public static MeaHeightPointModel GetCurrMeaHeightPointInfo(int platName, bool laser)
        {
            int err = 0;
            int value = 0;
            float posX = 0, posY = 0, posZ = 0, posR=0;
            if(global.systemParameter.LaserLocationMZ)
            {
                int axisY = global.systemParameter.iAxisY1;

                if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                {
                    if (!Common.Common.GetAxisCurrentPos(global.systemParameter.iAxisMX, ref posX)) return null;
                    if (!Common.Common.GetAxisCurrentPos(global.systemParameter.iAxisMY, ref posY)) return null;
                    if (!Common.Common.GetAxisCurrentPos(global.systemParameter.iAxisMZ, ref posZ)) return null;
                    if (!Common.Common.GetAxisCurrentPos(global.systemParameter.iAxisMR, ref posR)) return null;
                    Thread.Sleep(500);
                    if (!PCBLaserMea(platName, ref value, ref err)) return null;

                    return new MeaHeightPointModel
                    {
                        AD = value,
                        X = posX,
                        Y = posY,
                        Z = posZ,
                        R = posR,
                        PointType = MeaHeightPointTypeEnum.LASER,
                    };
                }
                else if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
                {
                    if (platName == global.LPlat.PlatName)
                    {
                        axisY = global.systemParameter.iAxisY1;
                    }
                    else if (platName == global.RPlat.PlatName)
                    {
                        axisY = global.systemParameter.iAxisY2;
                    }
                    if (!Common.Common.GetAxisCurrentPos(global.systemParameter.iAxisMX, ref posX)) return null;
                    if (!Common.Common.GetAxisCurrentPos(axisY, ref posY)) return null;
                    if (!Common.Common.GetAxisCurrentPos(global.systemParameter.iAxisMZ, ref posZ)) return null;

                    Thread.Sleep(500);
                    if (!PCBLaserMea(platName, ref value, ref err)) return null;

                    return new MeaHeightPointModel
                    {
                        AD = value,
                        X = posX,
                        Y = posY,
                        Z = posZ,
                        PointType = MeaHeightPointTypeEnum.LASER,
                    };

                }
            }
            else if (global.systemParameter.LaserLocationZ)
            {
                ICut CurrCut = null;
                if (platName == 1)
                {
                    CurrCut = global.LCut;
                }
                else if (platName == 2)
                {
                    CurrCut = global.RCut;
                }
                if (!Common.Common.GetAxisCurrentPos(CurrCut.AxisX, ref posX)) return null;
                if (!Common.Common.GetAxisCurrentPos(CurrCut.AxisY, ref posY)) return null;
                if (!Common.Common.GetAxisCurrentPos(CurrCut.AxisZ, ref posZ)) return null;

                posX -= (platName == 1 ? global.leftParameter.BaseMarkPoint1[0].X : global.rightParameter.BaseMarkPoint1[0].X);
                posY -= (platName == 1 ? global.leftParameter.BaseMarkPoint1[0].Y : global.rightParameter.BaseMarkPoint1[0].Y);

                if (laser)
                {
                    if (global.IsDoubleSpindles && global.RPlat.PlatName == platName)
                    {
                        posX += global.systemParameter.MeaHtCCDOffsetX2;
                        posY += global.systemParameter.MeaHtCCDOffsetY2;
                    }
                    else
                    {
                        posX += global.systemParameter.MeaHtCCDOffsetX;
                        posY += global.systemParameter.MeaHtCCDOffsetY;
                    }

                }
                Thread.Sleep(500);
                if (!PCBLaserMea(platName, ref value, ref err)) return null;

                return new MeaHeightPointModel
                {
                    AD = value,
                    X = posX,
                    Y = posY,
                    Z = posZ,
                    PointType = MeaHeightPointTypeEnum.CCD,
                };
            }

            return null;
        }

        /// <summary>
        /// 移动到指定测高点
        /// </summary>
        /// <param name="platName"></param>
        /// <param name="point"></param>
        /// <param name="laser">是否是激光坐标</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool MoveToTarget(int platName , MeaHeightPointModel point,bool laser, ref int err)
        {
            err = 0;
            bool ret = true;
            PointF currPoint = new PointF();
            if (global.systemParameter.LaserLocationMZ)
            {
                int axisY = global.systemParameter.iAxisY1;

                if (platName == global.LPlat.PlatName)
                {
                    axisY = global.systemParameter.iAxisY1;
                }
                else if (platName == global.RPlat.PlatName)
                {
                    axisY = global.systemParameter.iAxisY2;
                }
                //先上升Z轴
                ret = global.motion.Move(global.systemParameter.iAxisMZ, 0, true, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                ret = global.motion.WaitAxis(global.systemParameter.iAxisMZ, 0, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }

                if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
                {
                    int[] axis = { global.systemParameter.iAxisMX, axisY };
                    float[] posList = { (float)point.X, (float)point.Y };

                    ret = global.motion.InterpolationMove(axis.Length, axis, posList, true, ref err);
                     if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }

                    ret = global.motion.WaitAxis(axis, posList, 0.1f, ref err);
                     if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                }
                else if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                {
                   
                    int[] axis = { global.systemParameter.iAxisMX, global.systemParameter.iAxisMY };
                    float[] posList = { (float)point.X, (float)point.Y};

                    ret = global.motion.InterpolationMove(axis.Length, axis, posList, true, ref err);
                     if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }

                    // 下Z轴
                    ret = global.motion.Move(global.systemParameter.iAxisMR, (float)point.R, true, ref err);
                     if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }

                    ret = global.motion.WaitAxis(global.systemParameter.iAxisMR, (float)point.R, 0.1f, ref err);
                     if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }

                    ret = global.motion.WaitAxis(axis, posList, 0.1f, ref err);
                     if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                }
                // 下Z轴
                ret = global.motion.Move(global.systemParameter.iAxisMZ, (float)point.Z, true, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }

                ret = global.motion.WaitAxis(global.systemParameter.iAxisMZ, (float)point.Z, 0.1f, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
            }
            else if (global.systemParameter.LaserLocationZ)
            {
                ICut CurrCut = null;
                if (platName == 1)
                {
                    currPoint = global.leftParameter.BaseMarkPoint1[0];
                    CurrCut = global.LCut;
                }
                else if (platName == 2)
                {
                    currPoint = global.rightParameter.BaseMarkPoint1[0];
                    CurrCut = global.RCut;
                }

                //先上升Z轴
                ret = CurrCut.MoveToCameraFocalDistance(false, false, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }

                int[] axis = { CurrCut.AxisX, CurrCut.AxisY };
                float[] posList = { (float)point.X + currPoint.X, (float)point.Y + currPoint.Y };
                if (laser)
                {
                    if (global.IsDoubleSpindles && platName == global.RPlat.PlatName)
                    {
                        posList = new float[] { (float)point.X + currPoint.X - global.systemParameter.MeaHtCCDOffsetX2,
                                (float)point.Y + currPoint.Y - global.systemParameter.MeaHtCCDOffsetY2 };
                    }
                    else
                    {
                        posList = new float[] { (float)point.X + currPoint.X - global.systemParameter.MeaHtCCDOffsetX,
                                (float)point.Y + currPoint.Y - global.systemParameter.MeaHtCCDOffsetY };
                    }
                }

                bool acquiredZone = false;
                Func<bool> shouldAbort = () => global.IsEmerg || global.ForcedStop;

                bool b = global.ForcedStop;
                if (DualSpindleAvoidanceCoordinator.IsDoubleSpindle(global.systemParameter))
                {
                    // ★ 被对方占用时，先把本侧抬 Z、退 X 到安全位，再等待
                    ret = DualSpindleAvoidanceCoordinator.EnsureMoveXSafe(
                        platName, posList[0], global.motion, global.systemParameter, shouldAbort,
                        ref err, out acquiredZone, false, true);
                    if (!ret) { MyLog.ErrLog("Altimetry MoveToTarget Avoidance ERR:" + err); return ret; }
                }

                try
                {
                    ret = global.motion.InterpolationMove(axis.Length, axis, posList, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }

                    ret = global.motion.WaitAxis(axis, posList, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }

                    // 下Z轴
                    ret = global.motion.Move(CurrCut.AxisZ, (float)point.Z, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }

                    ret = global.motion.WaitAxis(CurrCut.AxisZ, (float)point.Z, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                }
                finally
                {
                    if (acquiredZone)
                    {
                        int releaseErr = 0;
                        DualSpindleAvoidanceCoordinator.ReleaseZone(
                            platName, global.motion, global.systemParameter, true, !ret, shouldAbort, ref releaseErr);
                    }
                }
            }
            return ret;
        }

        /// <summary>
        /// 计算解析度
        /// </summary>
        /// <param name="timeOut"></param>
        /// <returns></returns>
        public static bool CalResolution(int platName, double zPos,int timeOut )
        {
            int value = 0, value1 = 0;float value2 = 0f;
            int err = 0;
            bool ret = true;
            if (global.systemParameter.LaserLocationZ)
            {
                ICut CurrCut = null;
                if (platName == 1)
                {
                    CurrCut = global.LCut;
                }
                else if (platName == 2)
                {
                    CurrCut = global.RCut;
                }
                //先移动Z轴到0位
                ret = global.motion.Move(CurrCut.AxisZ,(float)zPos, true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = global.motion.WaitAxis(CurrCut.AxisZ, (float)zPos, 0.1f, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                Thread.Sleep(timeOut);
                ret = PCBLaserMea(platName, ref value, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                Common.Common.WriteMessage(true, ThisFile, "CalResolution", (int)SystemErr.Err_None, Lang.T("-->计算解析度->AD:") + value);
                ret = global.motion.Move(CurrCut.AxisZ, (float)zPos + 10, true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = global.motion.WaitAxis(CurrCut.AxisZ, (float)zPos+ 10, 0.1f, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                Thread.Sleep(timeOut);
                ret = PCBLaserMea(platName, ref value1, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                Common.Common.WriteMessage(true, ThisFile, "CalResolution", (int)SystemErr.Err_None, Lang.T("-->计算解析度->AD:") + value1);
                //ret = CurrCut.MoveToCameraFocalDistance(true, false, ref err);
                //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                //这里要确认一下 Z轴具体下降到哪个高度
                ret = global.motion.Move(CurrCut.AxisZ, (float)zPos, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = global.motion.WaitAxis(CurrCut.AxisZ, (float)zPos, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                value2 = 10f / (value1 - value);
                Common.Common.WriteMessage(true, ThisFile, "CalResolution", (int)SystemErr.Err_None, Lang.T("-->解析度:") + value2 + " mm/AD");
                global.systemParameter.Resolution = value2;
                Common.Common.SaveSystemData();
            }
            else if (global.systemParameter.LaserLocationMZ)
            {
                //先移动Z轴到0位
                ret = global.motion.Move(global.systemParameter.iAxisMZ, (float)zPos, true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = global.motion.WaitAxis(global.systemParameter.iAxisMZ, (float)zPos, 0.1f, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                Thread.Sleep(timeOut);
                ret = PCBLaserMea(platName, ref value, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                Common.Common.WriteMessage(true, ThisFile, "CalResolution", (int)SystemErr.Err_None, Lang.T("-->计算解析度->AD:") + value);
                ret = global.motion.Move(global.systemParameter.iAxisMZ, (float)zPos+ 10, true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = global.motion.WaitAxis(global.systemParameter.iAxisMZ, (float)zPos + 10, 0.1f, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                Thread.Sleep(timeOut);
                ret = PCBLaserMea(platName, ref value1, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                Common.Common.WriteMessage(true, ThisFile, "CalResolution", (int)SystemErr.Err_None, Lang.T("-->计算解析度->AD:") + value1);
                //这里要确认一下 Z轴具体下降到哪个高度
                ret = global.motion.Move(global.systemParameter.iAxisMZ, (float)zPos, true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = global.motion.WaitAxis(global.systemParameter.iAxisMZ, (float)zPos, 0.1f, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                value2 = 10f / (value1 - value);
                Common.Common.WriteMessage(true, ThisFile, "CalResolution", (int)SystemErr.Err_None, Lang.T("-->解析度:") + value2 + " mm/AD");
                global.systemParameter.Resolution = value2;
                Common.Common.SaveSystemData();
            }
            return ret;

        ERR:
            Common.Common.WriteMessage(false, ThisFile, "CalResolution", (int)SystemErr.ERR_ALTIMETRY_CalResolution_FAIL, Lang.T("-->计算解析度:") + Common.Common.GetErrDescription(err));
            return false;
        }

        /// <summary>
        /// 计算激光测高解析度(增强版：带软限位保护、除零保护、双主轴支持与详细结果返回)
        /// </summary>
        public static bool CalResolutionEx(
            int platName,
            double zPos,
            int timeOut,
            out float resolution,
            out int ad1,
            out int ad2,
            out string errMsg)
        {
            resolution = 0f;
            ad1 = 0;
            ad2 = 0;
            errMsg = string.Empty;
            int err = 0;

            if (global.motion == null || global.motion.Handle == (IntPtr)0)
            {
                errMsg = Lang.T("未连接控制器！请重新连接。");
                return false;
            }

            if (!global.systemParameter.LaserLocationZ && !global.systemParameter.LaserLocationMZ)
            {
                errMsg = Lang.T("请先在硬体设定中配置镭射安装位置(Z轴或移载)！");
                return false;
            }

            int stabMs = timeOut > 0 ? timeOut : (global.systemParameter.LaserStabTime > 0 ? global.systemParameter.LaserStabTime : 300);
            int measureAxis;
            float fsLimit;
            float rsLimit;

            if (global.systemParameter.LaserLocationZ)
            {
                ICut currCut = platName == 2 ? global.RCut : global.LCut;
                if (currCut == null)
                {
                    errMsg = Lang.T("当前平台切割轴未初始化！");
                    return false;
                }
                measureAxis = currCut.AxisZ;
                if (global.IsDoubleSpindles && platName == 2)
                {
                    fsLimit = global.systemParameter.FsLimit_Z2;
                    rsLimit = global.systemParameter.RsLimit_Z2;
                }
                else
                {
                    fsLimit = global.systemParameter.FsLimit_Z;
                    rsLimit = global.systemParameter.RsLimit_Z;
                }
            }
            else
            {
                measureAxis = global.systemParameter.iAxisMZ;
                fsLimit = global.systemParameter.FsLimit_MZ;
                rsLimit = global.systemParameter.RsLimit_MZ;
            }

            float stepZ = 10f;
            float baseZ = (float)zPos;
            float targetZ2 = baseZ + stepZ;

            // 软限位保护：若向下移动+10mm超正限位，则改用向上移动-10mm（保持解析度符号完全一致）
            bool hasValidLimit = fsLimit > rsLimit;
            if (hasValidLimit && targetZ2 > fsLimit)
            {
                if (baseZ - 10f >= rsLimit)
                {
                    stepZ = -10f;
                    targetZ2 = baseZ + stepZ;
                }
                else
                {
                    errMsg = Lang.T("Z轴测高解析度校准行程超出软限位，请调整Z轴位置后重试！");
                    return false;
                }
            }

            bool movedToSecondPoint = false;
            try
            {
                if (!global.motion.Move(measureAxis, baseZ, true, ref err) ||
                    !global.motion.WaitAxis(measureAxis, baseZ, 0.1f, ref err))
                {
                    errMsg = Common.Common.GetErrDescription(err);
                    goto ERR;
                }

                Thread.Sleep(stabMs);
                if (!PCBLaserMea(platName, ref ad1, ref err))
                {
                    errMsg = Common.Common.GetErrDescription(err);
                    goto ERR;
                }
                Common.Common.WriteMessage(true, ThisFile, "CalResolutionEx", (int)SystemErr.Err_None,
                    $"{Lang.T("-->计算解析度->点1 Z:")}{baseZ:F3}mm, AD:{ad1}");

                if (!global.motion.Move(measureAxis, targetZ2, true, ref err) ||
                    !global.motion.WaitAxis(measureAxis, targetZ2, 0.1f, ref err))
                {
                    errMsg = Common.Common.GetErrDescription(err);
                    goto ERR;
                }
                movedToSecondPoint = true;

                Thread.Sleep(stabMs);
                if (!PCBLaserMea(platName, ref ad2, ref err))
                {
                    errMsg = Common.Common.GetErrDescription(err);
                    goto ERR;
                }
                Common.Common.WriteMessage(true, ThisFile, "CalResolutionEx", (int)SystemErr.Err_None,
                    $"{Lang.T("-->计算解析度->点2 Z:")}{targetZ2:F3}mm, AD:{ad2}");

                // 返回基准Z位
                if (!global.motion.Move(measureAxis, baseZ, true, ref err) ||
                    !global.motion.WaitAxis(measureAxis, baseZ, 0.1f, ref err))
                {
                    errMsg = Common.Common.GetErrDescription(err);
                    goto ERR;
                }
                movedToSecondPoint = false;

                int deltaAd = ad2 - ad1;
                if (deltaAd == 0)
                {
                    errMsg = Lang.T("激光读数无变化，计算测高解析度失败，请检查激光传感器量程与连接！");
                    Common.Common.WriteMessage(false, ThisFile, "CalResolutionEx", (int)SystemErr.ERR_ALTIMETRY_CalResolution_FAIL, errMsg);
                    return false;
                }

                resolution = stepZ / deltaAd;
                if (float.IsNaN(resolution) || float.IsInfinity(resolution) || Math.Abs(resolution) < 1e-9f)
                {
                    errMsg = Lang.T("测高解析度计算结果无效，请重新测量！");
                    Common.Common.WriteMessage(false, ThisFile, "CalResolutionEx", (int)SystemErr.ERR_ALTIMETRY_CalResolution_FAIL, errMsg);
                    return false;
                }

                global.systemParameter.SetLaserResolution(platName, resolution);
                Common.Common.SaveSystemData();
                Common.Common.WriteMessage(true, ThisFile, "CalResolutionEx", (int)SystemErr.Err_None,
                    $"{Lang.T("-->解析度:")}{resolution:F6} mm/AD");
                return true;
            }
            finally
            {
                if (movedToSecondPoint && global.motion != null && global.motion.Handle != (IntPtr)0)
                {
                    int backErr = 0;
                    global.motion.Move(measureAxis, baseZ, true, ref backErr);
                    global.motion.WaitAxis(measureAxis, baseZ, 0.1f, ref backErr);
                }
            }

        ERR:
            Common.Common.WriteMessage(false, ThisFile, "CalResolutionEx", (int)SystemErr.ERR_ALTIMETRY_CalResolution_FAIL,
                Lang.T("-->计算解析度:") + errMsg);
            return false;
        }

        /// <summary>
        /// 在当前CCD对位点（或当前激光位置）执行一次激光测高，返回激光AD值与测量轴Z坐标
        /// </summary>
        public static bool MeasureLaserAtCurrentCcdPoint(
            int platName,
            bool applyCcdOffset,
            float? targetMeasureZ,
            out int laserAD,
            out float actualMeasureZ,
            out string errMsg)
        {
            laserAD = 0;
            actualMeasureZ = 0f;
            errMsg = string.Empty;
            int err = 0;

            if (global.motion == null || global.motion.Handle == (IntPtr)0)
            {
                errMsg = Lang.T("未连接控制器！请重新连接。");
                return false;
            }

            if (!global.systemParameter.LaserLocationZ && !global.systemParameter.LaserLocationMZ)
            {
                errMsg = Lang.T("请先在硬体设定中配置镭射安装位置(Z轴或移载)！");
                return false;
            }

            int stabMs = global.systemParameter.LaserStabTime > 0 ? global.systemParameter.LaserStabTime : 300;

            if (global.systemParameter.LaserLocationZ)
            {
                ICut currCut = platName == 2 ? global.RCut : global.LCut;
                if (currCut == null)
                {
                    errMsg = Lang.T("当前平台切割轴未初始化！");
                    return false;
                }

                float startX = 0f, startY = 0f, startZ = 0f;
                if (!Common.Common.GetAxisCurrentPos(currCut.AxisX, ref startX) ||
                    !Common.Common.GetAxisCurrentPos(currCut.AxisY, ref startY) ||
                    !Common.Common.GetAxisCurrentPos(currCut.AxisZ, ref startZ))
                {
                    errMsg = Lang.T("获取当前轴位置失败！");
                    return false;
                }

                float offsetX = 0f, offsetY = 0f;
                if (applyCcdOffset)
                {
                    if (global.IsDoubleSpindles && platName == 2)
                    {
                        offsetX = global.systemParameter.MeaHtCCDOffsetX2;
                        offsetY = global.systemParameter.MeaHtCCDOffsetY2;
                    }
                    else
                    {
                        offsetX = global.systemParameter.MeaHtCCDOffsetX;
                        offsetY = global.systemParameter.MeaHtCCDOffsetY;
                    }
                }

                float targetX = startX - offsetX;
                float targetY = startY - offsetY;
                float desiredMeasureZ = targetMeasureZ.HasValue ? targetMeasureZ.Value : startZ;
                bool needMoveXY = applyCcdOffset && (Math.Abs(offsetX) > 1e-4f || Math.Abs(offsetY) > 1e-4f);
                bool movedXY = false;
                bool acquiredZone = false;
                bool success = false;
                Func<bool> shouldAbort = () => global.IsEmerg || global.ForcedStop;

                try
                {
                    if (needMoveXY)
                    {
                        if (!currCut.MoveZToSafe(ref err))
                        {
                            errMsg = Common.Common.GetErrDescription(err);
                            return false;
                        }

                        if (DualSpindleAvoidanceCoordinator.IsDoubleSpindle(global.systemParameter))
                        {
                            if (!DualSpindleAvoidanceCoordinator.EnsureMoveXSafe(
                                platName, targetX, global.motion, global.systemParameter, shouldAbort,
                                ref err, out acquiredZone, false, true))
                            {
                                errMsg = Common.Common.GetErrDescription(err);
                                return false;
                            }
                        }

                        int[] axis = { currCut.AxisX, currCut.AxisY };
                        float[] posList = { targetX, targetY };
                        if (!global.motion.InterpolationMove(axis.Length, axis, posList, true, ref err) ||
                            !global.motion.WaitAxis(axis, posList, 0.1f, ref err))
                        {
                            errMsg = Common.Common.GetErrDescription(err);
                            return false;
                        }
                        movedXY = true;
                    }

                    // 移动Z轴到测量高度
                    float curZ = 0f;
                    Common.Common.GetAxisCurrentPos(currCut.AxisZ, ref curZ);
                    if (Math.Abs(curZ - desiredMeasureZ) > 0.01f)
                    {
                        if (!global.motion.Move(currCut.AxisZ, desiredMeasureZ, true, ref err) ||
                            !global.motion.WaitAxis(currCut.AxisZ, desiredMeasureZ, 0.1f, ref err))
                        {
                            errMsg = Common.Common.GetErrDescription(err);
                            return false;
                        }
                    }

                    Thread.Sleep(stabMs);
                    if (!PCBLaserMea(platName, ref laserAD, ref err))
                    {
                        errMsg = Common.Common.GetErrDescription(err);
                        return false;
                    }

                    if (!Common.Common.GetAxisCurrentPos(currCut.AxisZ, ref actualMeasureZ))
                    {
                        actualMeasureZ = desiredMeasureZ;
                    }

                    success = true;
                    return true;
                }
                finally
                {
                    int backErr = 0;
                    if (movedXY)
                    {
                        currCut.MoveZToSafe(ref backErr);
                        int[] backAxis = { currCut.AxisX, currCut.AxisY };
                        float[] backPos = { startX, startY };
                        global.motion.InterpolationMove(backAxis.Length, backAxis, backPos, true, ref backErr);
                        global.motion.WaitAxis(backAxis, backPos, 0.1f, ref backErr);
                        global.motion.Move(currCut.AxisZ, startZ, true, ref backErr);
                        global.motion.WaitAxis(currCut.AxisZ, startZ, 0.1f, ref backErr);
                    }
                    else if (targetMeasureZ.HasValue && Math.Abs(startZ - desiredMeasureZ) > 0.01f)
                    {
                        global.motion.Move(currCut.AxisZ, startZ, true, ref backErr);
                        global.motion.WaitAxis(currCut.AxisZ, startZ, 0.1f, ref backErr);
                    }

                    if (acquiredZone)
                    {
                        int releaseErr = 0;
                        DualSpindleAvoidanceCoordinator.ReleaseZone(
                            platName, global.motion, global.systemParameter, true, !success, shouldAbort, ref releaseErr);
                    }
                }
            }
            else
            {
                // 镭射安装在移载MZ轴上
                int axisMZ = global.systemParameter.iAxisMZ;
                float startMZ = 0f;
                if (!Common.Common.GetAxisCurrentPos(axisMZ, ref startMZ))
                {
                    errMsg = Lang.T("获取当前轴位置失败！");
                    return false;
                }

                if (targetMeasureZ.HasValue && Math.Abs(startMZ - targetMeasureZ.Value) > 0.01f)
                {
                    if (!global.motion.Move(axisMZ, targetMeasureZ.Value, true, ref err) ||
                        !global.motion.WaitAxis(axisMZ, targetMeasureZ.Value, 0.1f, ref err))
                    {
                        errMsg = Common.Common.GetErrDescription(err);
                        return false;
                    }
                }

                Thread.Sleep(stabMs);
                if (!PCBLaserMea(platName, ref laserAD, ref err))
                {
                    errMsg = Common.Common.GetErrDescription(err);
                    return false;
                }

                if (!Common.Common.GetAxisCurrentPos(axisMZ, ref actualMeasureZ))
                {
                    actualMeasureZ = targetMeasureZ.HasValue ? targetMeasureZ.Value : startMZ;
                }

                return true;
            }
        }

        /// <summary>
        /// 获取指定点位AD值
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public static float GetMeaHeight(int platName, int index,int HeightSelect)
        {
            if (HeightSelect == 0)
            {
                if (platName == 1)
                {
                    if (global.leftParameter.MeaHeightPointList == null)
                        return 0;
                    else
                        return global.leftParameter.MeaHeightPointList[index].AD;
                }
                else if (platName == 2)
                {
                    if (global.rightParameter.MeaHeightPointList == null)
                        return 0;
                    else
                        return global.rightParameter.MeaHeightPointList[index].AD;
                }
            }
            else if(HeightSelect == 1)
            {
                if (platName == 1)
                {
                    if (global.leftParameter.PlatHeightPointList == null)
                        return 0;
                    else
                        return global.leftParameter.PlatHeightPointList[index].AD;
                }
                else if (platName == 2)
                {
                    if (global.rightParameter.PlatHeightPointList == null)
                        return 0;
                    else
                        return global.rightParameter.PlatHeightPointList[index].AD;
                }
            }
            else
            {
                if (platName == 1)
                {
                    if (global.leftParameter.ExistHeightPointList == null)
                        return 0;
                    else
                        return global.leftParameter.ExistHeightPointList[index].AD;
                }
                else if (platName == 2)
                {
                    if (global.rightParameter.ExistHeightPointList == null)
                        return 0;
                    else
                        return global.rightParameter.ExistHeightPointList[index].AD;
                }
            }
            return 0;
        }


        /// <summary>
        /// 测高任务
        /// </summary>
        /// <param name="platName">平台名称</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool AltimetryTask(int platName,ref int err, ref string msg)
        {
            msg = "";
            bool ret = true;
            int value = 0;
            List<MeaHeightPointModel> pointList = null;
            float diff = 0;
            if (platName == 1) //左平台
            {
                if (global.leftParameter.UserPlateAlt)
                {
                    pointList = global.leftParameter.PlatHeightPointList;
                    diff = global.systemParameter. PlatLaserMeaHeightDevVal;
                }
                else
                {
                    pointList = global.leftParameter.MeaHeightPointList;
                    diff = global.systemParameter.PcbLaserMeaHeightDevVal;
                }
                if (pointList.Count == 0)
                {
                    err = (int)SystemErr.ERR_Left_ALTIMETRY_FAIL;
                    return false;
                }
            }
            else if(platName == 2 )
            {
                if (global.rightParameter.UserPlateAlt)
                {
                    pointList = global.rightParameter.PlatHeightPointList;
                    diff = global.systemParameter.PlatLaserMeaHeightDevVal;
                }
                else
                {
                    pointList = global.rightParameter.MeaHeightPointList;
                    diff = global.systemParameter.PcbLaserMeaHeightDevVal;
                }
                if (pointList.Count == 0)
                {
                    err = (int)SystemErr.ERR_Right_ALTIMETRY_FAIL;
                    return false;
                }
            }

            bool useDualSpindleAvoid = global.systemParameter.LaserLocationZ
                && DualSpindleAvoidanceCoordinator.IsDoubleSpindle(global.systemParameter);
            Func<bool> shouldAbort = () => !global.RunFlag || global.IsEmerg || global.ForcedStop;
            bool taskSuccess = false;
            try
            {
                for (int i = 0; i < pointList.Count; i++)
                {
                    if (useDualSpindleAvoid)
                    {
                        float targetX = GetLaserTargetX(platName, pointList[i], true);
                        bool isOwner;
                        // ★ 被对方占用时先退安全位
                        ret = DualSpindleAvoidanceCoordinator.EnsureMoveXSafeForOwnedTask(
                            platName, targetX, global.motion, global.systemParameter, shouldAbort,
                            ref err, out isOwner, false, true);
                        if (!ret) { MyLog.ErrLog("AltimetryTask Avoidance ERR:" + err); return ret; }
                    }
                    ret = MoveToTarget(platName, pointList[i], true, ref err);
                    if (!ret)
                        return ret;
                    Thread.Sleep(500);
                    ret = PCBLaserMea(platName,ref value, ref err);
                     if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                    if (Math.Abs(value - pointList[i].AD)* global.systemParameter.Resolution > diff)
                    {
                        err = (int)SystemErr.ERR_ALTIMETRY_FAIL;
                        msg = Lang.T("-->运行:-->测高失败！ 标准值：") + pointList[i].AD * global.systemParameter.Resolution + Lang.T("测量值：") + value * global.systemParameter.Resolution +
                           Lang.T("允许误差值：") + diff + Lang.T("当前误差：") + Math.Abs(value - pointList[i].AD) * global.systemParameter.Resolution;
                        Common.Common.WriteMessage(false, ThisFile, "AltimetryTask", 0, msg);
                        return false;
                    }
                    else
                    {
                        Common.Common.WriteMessage(true, ThisFile, "AltimetryTask", 0, Lang.T("-->运行:-->测高:标准值：")+ pointList[i].AD  * global.systemParameter.Resolution + Lang.T("测量值：") + value * global.systemParameter.Resolution);
                    }
                }
                taskSuccess = ret;
                return ret;
            }
            finally
            {
                if (useDualSpindleAvoid)
                {
                    int releaseErr = 0;
                    DualSpindleAvoidanceCoordinator.ReleaseAllForPlatform(
                        platName, global.motion, global.systemParameter, true, !taskSuccess, shouldAbort, ref releaseErr);
                }
            }
        }

        /// <summary>
        /// 平台测高检测有无产品
        /// </summary>
        /// <param name="platName">平台名称</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool AltimetryPlatTask(int platName, ref int err, ref string msg)
        {
            msg = "";
            bool ret = true;
            int value = 0;
            err = 0;
            List<MeaHeightPointModel> pointList = null;
            float diff = 0;
            if (platName == global.LPlat.PlatName) //左平台
            {
                if (!global.leftParameter.EnableAltimetry || !global.leftParameter.UserExistAlt)
                {
                    return true;
                }


                //if (global.leftParameter.UserPlateAlt)
                //{
                //    pointList = global.leftParameter.PlatHeightPointList;
                //}
                //else
                //{
                //    pointList = global.leftParameter.MeaHeightPointList;
                //}

                pointList = global.leftParameter.ExistHeightPointList;

                diff = global.systemParameter.PlatLasertDevVal;
                if (pointList.Count == 0)
                {
                    err = (int)SystemErr.ERR_Left_ALTIMETRY_FAIL;
                    return false;
                }
            }
            else if (platName == global.RPlat.PlatName)
            {
                if (!global.rightParameter.EnableAltimetry || !global.rightParameter.UserExistAlt)
                {
                    return true;
                }


                //if (global.rightParameter.UserPlateAlt)
                //{
                //    pointList = global.rightParameter.PlatHeightPointList;
                //}
                //else
                //{
                //    pointList = global.rightParameter.MeaHeightPointList;
                //}

                pointList = global.rightParameter.ExistHeightPointList;
                diff = global.systemParameter.PlatLasertDevVal;

                if (pointList.Count == 0)
                {
                    err = (int)SystemErr.ERR_Right_ALTIMETRY_FAIL;
                    return false;
                }
            }


            //for (int i = 0; i < pointList.Count; i++)
            //{
            //    ret = MoveToTarget(platName, pointList[i], true, ref err);
            //    if (!ret)
            //        return ret;
            //    Thread.Sleep(500);
            //    ret = PCBLaserMea(platName, ref value, ref err);
            //     if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
            //    if (Math.Abs(value - pointList[i].AD) * global.systemParameter.Resolution > diff)
            //    {
            //        err = (int)SystemErr.ERR_ALTIMETRY_FAIL;
            //        msg = System.Windows.Application.Current.Resources["RUN_MEASURE_FAIL"] as string + pointList[i].AD * global.systemParameter.Resolution + System.Windows.Application.Current.Resources["MEASURED_VALUE"] as string + value * global.systemParameter.Resolution +
            //           System.Windows.Application.Current.Resources["ALLOWABLE_ERROR"] as string + diff + System.Windows.Application.Current.Resources["CURRENT_ERROR"] as string + Math.Abs(value - pointList[i].AD) * global.systemParameter.Resolution;
            //        Common.Common.WriteMessage(false, ThisFile, "AltimetryTask", 0, msg);
            //        return false;
            //    }
            //    else
            //    {
            //        Common.Common.WriteMessage(true, ThisFile, "AltimetryTask", 0, System.Windows.Application.Current.Resources["RUN_MEASURE_STD"] as string + pointList[i].AD * global.systemParameter.Resolution + System.Windows.Application.Current.Resources["MEASURED_VALUE"] as string + value * global.systemParameter.Resolution);
            //    }
            //}

            try
            {
                for (int i = 0; i < pointList.Count; i++)
                {
                    ret = MoveToTarget(platName, pointList[i], true, ref err);
                    if (!ret)
                        return ret;
                    Thread.Sleep(global.systemParameter.LaserStabTime);
                    ret = PCBLaserMea(platName, ref value, ref err);
                    if (!ret) 
                        return ret;

                    if (value <= pointList[i].AD && Math.Abs(value - pointList[i].AD) * global.systemParameter.Resolution < diff)
                    {
                        err = (int)SystemErr.ERR_ALTIMETRY_FAIL;
                        msg = Lang.T("-->运行:-->测高失败！ 标准值：") + pointList[0].AD * global.systemParameter.Resolution + Lang.T("测量值：") + value * global.systemParameter.Resolution +
                           Lang.T("允许误差值：") + diff + Lang.T("当前误差：") + Math.Abs(value - pointList[0].AD) * global.systemParameter.Resolution;
                        Common.Common.WriteMessage(false, ThisFile, "AltimetryPlatTask", 0, msg);
                        return false;
                    }
                    else
                    {
                        Common.Common.WriteMessage(true, ThisFile, "AltimetryPlatTask", 0, Lang.T("-->运行:-->测高:标准值：") + pointList[0].AD * global.systemParameter.Resolution + Lang.T("测量值：") + value * global.systemParameter.Resolution);
                    }
                }

                return ret;
            }
            finally
            {
            }
        }

        private static float GetLaserTargetX(int platName, MeaHeightPointModel point, bool laser)
        {
            PointF baseMark = platName == 2 ? global.rightParameter.BaseMarkPoint1[0] : global.leftParameter.BaseMarkPoint1[0];
            float targetX = (float)point.X + baseMark.X;
            if (laser)
            {
                if (global.IsDoubleSpindles && global.RPlat != null && platName == global.RPlat.PlatName)
                {
                    targetX -= global.systemParameter.MeaHtCCDOffsetX2;
                }
                else
                {
                    targetX -= global.systemParameter.MeaHtCCDOffsetX;
                }
            }
            return targetX;
        }

        /// <summary>
        /// 计算中位数
        /// </summary>
        /// <param name="arr">数组</param>
        /// <returns></returns>
        private static float Median(float[] arr)
        {
            //为了不修改arr值，对数组的计算和修改在tempArr数组中进行
            float[] tempArr = new float[arr.Length];
            arr.CopyTo(tempArr, 0);

            //对数组进行排序
            float temp;
            for (int i = 0; i < tempArr.Length; i++)
            {
                for (int j = i; j < tempArr.Length; j++)
                {
                    if (tempArr[i] > tempArr[j])
                    {
                        temp = tempArr[i];
                        tempArr[i] = tempArr[j];
                        tempArr[j] = temp;
                    }
                }
            }

            //针对数组元素的奇偶分类讨论
            if (tempArr.Length % 2 != 0)
            {
                return tempArr[arr.Length / 2 + 1];
            }
            else
            {
                return (tempArr[tempArr.Length / 2] +
                    tempArr[tempArr.Length / 2 + 1]) / 2.0f;
            }
        }
        private static float CalculateStdDev(List<float> values)
        {
            float ret = 0;
            if (values.Count() > 0)
            {
                //  计算平均数   
                double avg = values.Average();
                //  计算各数值与平均数的差值的平方，然后求和 
                double sum = values.Sum(d => Math.Pow(d - avg, 2));
                //  除以数量，然后开方
                ret =(float) Math.Sqrt(sum / values.Count());
            }
            return ret;
        }
        /// <summary>
        /// 根据标准差计算均值
        /// </summary>
        private static float CalculateAverage(List<float> values)
        {
            List<float> list = new List<float>();
            float dev = CalculateStdDev(values);
            float av = values.Average();
            float maxLimit = av + 3 * dev;
            float minLimit = av - 3 * dev;
            for (int i = 0; i < values.Count(); i++)
            {
                if (values[i] <= maxLimit && values[i] >= minLimit)
                {
                    list.Add(values[i]);
                }
            }
            return list.Average();
        }
    }
}
