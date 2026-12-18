using Seprays.Model.Localization;
using QrCodeReader;
using Seprays.Apparatus.Enum;
using Seprays.Apparatus.Model;
using Seprays.Core;
using Seprays.Cutting;
using Seprays.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using ZMSYSTEM.Scan.CCD;
using ZMSYSTEM.UI;

namespace ZMSYSTEM.Scan
{
    /// <summary>
    /// 扫码类
    /// </summary>
    public class ScanBorder
    {
        private QRModel QR = new QRModel();
        //private Bitmap pic = null;
        private const string ThisFile = "LaserAltimetry";
        /// <summary>
        /// 初始化扫码模块
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        /// 
        private static readonly object _staticLock = new object();

        public static bool InitScan(int platName, ref int err)
        {
            lock (_staticLock)
            {
                bool ret = true;
                if (global.systemParameter.ScanCodeType == Seprays.Apparatus.ScannerType.USB)
                    return true;
                if (global.systemParameter.ScanCodeType == Seprays.Apparatus.ScannerType.CCD)
                    return true;

                if (platName == 1)
                {
                    if (global.systemParameter.Scan_Con_Com)
                    {
                        if (string.IsNullOrWhiteSpace(global.systemParameter.ScanCom))
                        {
                            err = (int)SystemErr.ERR_Scan_NOT_SETTING;
                            return false;
                        }
                        global.scanner.UpdateParameter(global.systemParameter.ScanCom);
                    }
                    else if (global.systemParameter.Scan_Con_IP)
                    {
                        if (!global.scanner.IsOpen)
                        {
                            if (string.IsNullOrWhiteSpace(global.systemParameter.ScanIP))
                            {
                                err = (int)SystemErr.ERR_Scan_NOT_SETTING;
                                return false;
                            }
                            global.scanner.UpdateParameter(global.systemParameter.ScanIP);
                        }
                    }

                    if (!global.scanner.IsOpen)
                    {
                        ret = global.scanner.Open(null, ref err);
                         if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                    }

                    if (null == global.leftParameter.ScanPointList || global.leftParameter.ScanPointList.Count == 0)
                    {
                        err = (int)SystemErr.ERR_LEFT_Scan_FAIL;
                        return false;
                    }
                }
                else if (platName == 2)
                {
                    if (global.systemParameter.Scan_Con_Com)
                    {
                        if (global.IsDoubleSpindles && global.scanner2.Enable)
                        {
                            if (string.IsNullOrWhiteSpace(global.systemParameter.ScanCom2))
                            {
                                err = (int)SystemErr.ERR_Scan_NOT_SETTING;
                                return false;
                            }
                            global.scanner2.UpdateParameter(global.systemParameter.ScanCom2);
                        }
                    }
                    else if (global.systemParameter.Scan_Con_IP)
                    {
                        if (global.IsDoubleSpindles && (!global.scanner2.IsOpen) && global.scanner2.Enable)
                        {
                            if (string.IsNullOrWhiteSpace(global.systemParameter.ScanIP2))
                            {
                                err = (int)SystemErr.ERR_Scan_NOT_SETTING;
                                return false;
                            }
                            global.scanner2.UpdateParameter(global.systemParameter.ScanIP2);
                        }
                    }
                    if (global.IsDoubleSpindles && (!global.scanner2.IsOpen) && global.scanner2.Enable)
                    {
                        ret = global.scanner2.Open(null, ref err);
                         if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
                    }
                    if (null == global.rightParameter.ScanPointList || global.rightParameter.ScanPointList.Count == 0)
                    {
                        err = (int)SystemErr.ERR_RIGHT_Scan_FAIL;
                        return false;
                    }
                }

                return ret;
            }
        }

        public void QRInfo()
        {
            QR.DecodeNum = 1;
            QR.CodeMaxWidth = 500;
            QR.SignPolarity = PolarityType.AnyPolarity;
            //QRmodeSet.Init(QR);
        }
        /// <summary>
        /// 获取指定行的扫码点
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public static bool GetCurrSelectedScanPoint(int platName, int index, bool laser, ref ScanPointModel scanPoint, ref int err)
        {
            err = 0;
            scanPoint = new ScanPointModel();
            if (platName == 1)
            {
                scanPoint.X = global.leftParameter.ScanPointList[index].X;
                scanPoint.Y = global.leftParameter.ScanPointList[index].Y;
                scanPoint.Z = global.leftParameter.ScanPointList[index].Z;
                scanPoint.ParamLibNo = global.leftParameter.ScanPointList[index].ParamLibNo;
                scanPoint.PointType = global.leftParameter.ScanPointList[index].PointType;
            }
            else if (platName == 2)
            {
                scanPoint.X = global.rightParameter.ScanPointList[index].X;
                scanPoint.Y = global.rightParameter.ScanPointList[index].Y;
                scanPoint.Z = global.rightParameter.ScanPointList[index].Z;
                scanPoint.ParamLibNo = global.rightParameter.ScanPointList[index].ParamLibNo;
                scanPoint.PointType = global.rightParameter.ScanPointList[index].PointType;
            }
            if (scanPoint == null)
            {
                //ShowTip("扫码点为NULL!");
                err = (int)SystemErr.ERR_Scan_PointNull_FAIL;
                return false;
            }
            scanPoint.X += platName == 1 ? global.leftParameter.BaseMarkPoint1[0].X : global.rightParameter.BaseMarkPoint1[0].X;
            scanPoint.Y += platName == 1 ? global.leftParameter.BaseMarkPoint1[0].Y : global.rightParameter.BaseMarkPoint1[0].Y;
            if (laser)
            {
                scanPoint.X -= global.systemParameter.ScanCCDOffsetX;
                scanPoint.Y -= global.systemParameter.ScanCCDOffsetY;
                scanPoint.PointType = ScanPointTypeEnum.LASER;
            }

            return true;
        }

        /// <summary>
        /// 获取当前扫码点信息
        /// </summary>
        /// <returns></returns>
        public static ScanPointModel GetCurrScanPointInfo(int platName, bool Laser, int LibNo)
        {
            float posX = 0, posY = 0, posZ = 0;
            ICut CurrCut = null;
            QRModel qR = new QRModel();
            qR.CodeMaxWidth = 700;
            qR.DecodeNum = 1;
            qR.SignPolarity = PolarityType.AnyPolarity;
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

            if (Laser)
            {
                posX += global.systemParameter.ScanCCDOffsetX;
                posY += global.systemParameter.ScanCCDOffsetY;
            }

            return new ScanPointModel
            {
                X = posX,
                Y = posY,
                Z = posZ,
                ParamLibNo = LibNo,
                PointType = ScanPointTypeEnum.CCD,
                Model = qR,
            };
        }

        /// <summary>
        /// 移动到目标扫码位
        /// </summary>
        /// <param name="platName"></param>
        /// <param name="index"></param>
        /// <param name="laser">是否是扫码枪</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool MoveToTarget(int platName, int index, bool laser, ref int err)
        {
            err = 0;
            bool ret = true;
            bool acquiredZone = false;
            ScanPointModel scanPoint = new ScanPointModel();
            ICut CurrCut = null;
            if (platName == 1)
            {
                CurrCut = global.LCut;
            }
            else if (platName == 2)
            {
                CurrCut = global.RCut;
            }
            ret = GetCurrSelectedScanPoint(platName, index, laser, ref scanPoint, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            //先上升Z轴
            ret = CurrCut.MoveToCameraFocalDistance(false, false, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            int[] axis = { CurrCut.AxisX, CurrCut.AxisY };
            float[] posList = { (float)scanPoint.X, (float)scanPoint.Y };

            Func<bool> shouldAbort = () => global.IsEmerg || global.ForcedStop;
            if (DualSpindleAvoidanceCoordinator.IsDoubleSpindle(global.systemParameter))
            {
                // ★ 被对方占用时，先把本侧抬 Z、退 X 到安全位，再等待
                ret = DualSpindleAvoidanceCoordinator.EnsureMoveXSafe(
                    platName, posList[0], global.motion, global.systemParameter, shouldAbort,
                    ref err, out acquiredZone, false, true);
                if (!ret) { MyLog.ErrLog("Scan MoveToTarget Avoidance ERR:" + err); return false; }
            }

            try
            {
                ret = global.motion.InterpolationMove(axis.Length, axis, posList, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                ret = global.motion.WaitAxis(axis, posList, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                // 下Z轴
                ret = global.motion.Move(CurrCut.AxisZ, (float)scanPoint.Z, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                ret = global.motion.WaitAxis(CurrCut.AxisZ, (float)scanPoint.Z, 0.1f, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

                return ret;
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

        /// <summary>
        /// 扫码任务
        /// </summary>
        /// <param name="platName"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool ScanTask(int platName, ref int err)
        {
            //当前方法只支持扫码枪扫码 待添加CCD视觉扫码
            bool ret = true;
            string isopen = Seprays.MES.Tools.Utils.getIniFile("BaseSetting_AllMes", "IsOpen");
            if (global.systemParameter.ScanCodeType == Seprays.Apparatus.ScannerType.USB)
            {
                if (Seprays.MES.Tools.Utils.getIniFile("BaseSetting_AllMes", "IsOpen") == "0")
                    return true;
                //检查条码
                if (string.IsNullOrEmpty(MainWindow.mainWindow.ScanCode))
                {
                    err = (int)SystemErr.ERR_Scan_Unrecognized;
                    return false;
                }
                if (platName == 2)
                {
                    global.currentSeparatorMesData.SN_Right = MainWindow.mainWindow.ScanCode;
                }
                else
                {
                    global.currentSeparatorMesData.SN_Left = MainWindow.mainWindow.ScanCode;
                }
                ret = MES.MesHelper.CutStartCheck(MainWindow.mainWindow.ScanCode, platName, ref err);
                if (!ret)
                {
                    err = (int)SystemErr.Err_MES_SCAN_Failed;
                    return false;
                }
                return true;
            }
            else if (global.systemParameter.ScanCodeType == Seprays.Apparatus.ScannerType.CCD)
            {
                List<ScanPointModel> ScanPointList = null;
                if (platName == 1)
                {
                    if (null == global.leftParameter.ScanPointList)
                    {
                        err = (int)SystemErr.ERR_LEFT_Scan_FAIL;
                        return false;
                    }
                    ScanPointList = global.leftParameter.ScanPointList;
                }
                else if (platName == 2)
                {
                    if (null == global.rightParameter.ScanPointList)
                    {
                        err = (int)SystemErr.ERR_RIGHT_Scan_FAIL;
                        return false;
                    }
                    ScanPointList = global.rightParameter.ScanPointList;
                }
                Common.Common.EnvironmentLights(platName, true);
                string barCode = string.Empty;
                bool scanSuccess = false;
                Func<bool> shouldAbort = () => !global.RunFlag || global.IsEmerg || global.ForcedStop;
                try
                {
                    for (int i = 0; i < ScanPointList.Count; i++)
                    {
                        if (DualSpindleAvoidanceCoordinator.IsDoubleSpindle(global.systemParameter))
                        {
                            ScanPointModel pt = null;
                            if (!GetCurrSelectedScanPoint(platName, i, global.systemParameter.KeyenceScan, ref pt, ref err))
                            {
                                MyLog.ErrLog(" ERR:" + err);
                                return false;
                            }
                            bool isOwner;
                            // ★ 被对方占用时先退安全位
                            ret = DualSpindleAvoidanceCoordinator.EnsureMoveXSafeForOwnedTask(
                                platName, (float)pt.X, global.motion, global.systemParameter, shouldAbort,
                                ref err, out isOwner, false, true);
                            if (!ret) { MyLog.ErrLog("ScanTask CCD Avoidance ERR:" + err); return false; }
                        }

                        ret = MoveToTarget(platName, i, global.systemParameter.KeyenceScan, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        //Thread.Sleep(global.systemParameter.TimeOutScan);
                        barCode = string.Empty;
                        ret = ScannerRead(platName, ScanPointList[i].ParamLibNo, ref barCode);
                        if (!ret)
                        {
                            global.scanner.StopScanner(ref err);
                            if (global.IsDoubleSpindles)
                            {
                                global.scanner2.StopScanner(ref err);
                            }
                            err = (int)SystemErr.ERR_Scan_Unrecognized;
                            Common.Common.EnvironmentLights(platName, true);
                            return false;

                        }
                        else
                        {
                            if(platName == 2)
                            {
                                global.currentSeparatorMesData.SN_Right = barCode;
                            }
                            else
                            {
                                global.currentSeparatorMesData.SN_Left = barCode;
                            }
                            //待添加成功MES逻辑 
                            ret = MES.MesHelper.CutStartCheck(barCode, platName, ref err);
                            if (!ret)
                            {
                                err = (int)SystemErr.Err_MES_SCAN_Failed;
                                return false;
                            }

                        }
                    }
                    scanSuccess = ret;
                    Common.Common.EnvironmentLights(platName, true);
                    return ret;
                }
                finally
                {
                    if (DualSpindleAvoidanceCoordinator.IsDoubleSpindle(global.systemParameter))
                    {
                        int releaseErr = 0;
                        DualSpindleAvoidanceCoordinator.ReleaseAllForPlatform(
                            platName, global.motion, global.systemParameter, true, !scanSuccess, shouldAbort, ref releaseErr);
                    }
                }
            }
            else
            {
                string barCode = string.Empty;
                if (global.systemParameter.TrackScan)
                {
                    ret = ScannerRead(platName, 0, ref barCode);
                    if (!ret)
                    {
                        global.scanner.StopScanner(ref err);
                        err = (int)SystemErr.ERR_Scan_Unrecognized;
                        return false;
                    }
                    else
                    {
                        if (platName == 2)
                        {
                            global.currentSeparatorMesData.SN_Right = barCode;
                        }
                        else
                        {
                            global.currentSeparatorMesData.SN_Left = barCode;
                        }
                        //待添加成功MES逻辑 
                        ret = MES.MesHelper.CutStartCheck(barCode, platName, ref err);
                        if (!ret)
                        {
                            err = (int)SystemErr.Err_MES_SCAN_Failed;
                            return false;
                        }
                    }
                    return ret;
                }
                else
                {
                    List<ScanPointModel> ScanPointList = null;
                    if (platName == 1)
                    {
                        if (null == global.leftParameter.ScanPointList)
                        {
                            err = (int)SystemErr.ERR_LEFT_Scan_FAIL;
                            return false;
                        }
                        ScanPointList = global.leftParameter.ScanPointList;
                    }
                    else if (platName == 2)
                    {
                        if (null == global.rightParameter.ScanPointList)
                        {
                            err = (int)SystemErr.ERR_RIGHT_Scan_FAIL;
                            return false;
                        }
                        ScanPointList = global.rightParameter.ScanPointList;
                    }
                    Common.Common.EnvironmentLights(platName, false);
                    bool scanSuccess = false;
                    Func<bool> shouldAbort = () => !global.RunFlag || global.IsEmerg || global.ForcedStop;
                    try
                    {
                        for (int i = 0; i < ScanPointList.Count; i++)
                        {
                            if (DualSpindleAvoidanceCoordinator.IsDoubleSpindle(global.systemParameter))
                            {
                                ScanPointModel pt = null;
                                if (!GetCurrSelectedScanPoint(platName, i, global.systemParameter.KeyenceScan, ref pt, ref err))
                                {
                                    MyLog.ErrLog(" ERR:" + err);
                                    return false;
                                }
                                bool isOwner;
                                // ★ 被对方占用时先退安全位
                                ret = DualSpindleAvoidanceCoordinator.EnsureMoveXSafeForOwnedTask(
                                    platName, (float)pt.X, global.motion, global.systemParameter, shouldAbort,
                                    ref err, out isOwner, false, true);
                                if (!ret) { MyLog.ErrLog("ScanTask Avoidance ERR:" + err); return false; }
                            }

                            ret = MoveToTarget(platName, i, global.systemParameter.KeyenceScan, ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                            Thread.Sleep(global.systemParameter.TimeOutScan);
                            barCode = string.Empty;
                            ret = ScannerRead(platName, ScanPointList[i].ParamLibNo, ref barCode);
                            if (!ret)
                            {
                                if (platName == 1)
                                {
                                    global.scanner.StopScanner(ref err);
                                }
                                else
                                {
                                    if (global.IsDoubleSpindles)
                                    {
                                        global.scanner2.StopScanner(ref err);
                                    }
                                    else
                                    {
                                        global.scanner.StopScanner(ref err);
                                    }
                                }
                                err = (int)SystemErr.ERR_Scan_Unrecognized;
                                Common.Common.EnvironmentLights(platName, true);
                                return false;

                            }
                            else
                            {
                                if (platName == 2)
                                {
                                    global.RightBarcode.Add(barCode);
                                    global.currentSeparatorMesData.SN_Right = barCode;
                                }
                                else
                                {
                                    global.LeftBarcode.Add(barCode);
                                    global.currentSeparatorMesData.SN_Left = barCode;
                                }
                                //待添加成功MES逻辑 
                                ret = MES.MesHelper.CutStartCheck(barCode, platName, ref err);
                                if (!ret)
                                {
                                    err = (int)SystemErr.Err_MES_SCAN_Failed;
                                    return false;
                                }

                            }
                        }
                        scanSuccess = ret;
                        Common.Common.EnvironmentLights(platName, true);
                        return ret;
                    }
                    finally
                    {
                        if (DualSpindleAvoidanceCoordinator.IsDoubleSpindle(global.systemParameter))
                        {
                            int releaseErr = 0;
                            DualSpindleAvoidanceCoordinator.ReleaseAllForPlatform(
                                platName, global.motion, global.systemParameter, true, !scanSuccess, shouldAbort, ref releaseErr);
                        }
                    }
                }
            }
        }



        /// <summary>
        ///  读取扫码
        /// </summary>
        /// <param name="paramLibNo"></param>
        /// <returns></returns>
        public static bool ScannerRead(int platIndex, int paramLibNo, ref string barcode)
        {
            int err = 0;
            bool ret = true;
            barcode = string.Empty;
            try
            {
                if (platIndex == 1 )
                {
                    global.currentSeparatorMesData.ScannerStartTime_Left = DateTime.Now;

                }
                else if (platIndex == 2)
                {
                    global.currentSeparatorMesData.ScannerStartTime_Right = DateTime.Now;
                  
                }

                #region 大华CCD扫码
                //if (global.systemParameter.ScanCodeType == Seprays.Apparatus.ScannerType.CCD)
                //{
                //    string code = string.Empty;
                //    MVPDecodecs dec = new MVPDecodecs();
                //    Bitmap ho_Image = null;
                //    MainWindow.cameraPage.GetHobjectImage(platIndex, ref ho_Image);
                //    List<ScanPointModel> currentScanPoints = null;
                //    if (platIndex == 1)
                //    {
                //        currentScanPoints = global.leftParameter?.ScanPointList;
                //    }
                //    else if (platIndex == 2)
                //    {
                //        currentScanPoints = global.rightParameter?.ScanPointList;
                //    }
                //    if (currentScanPoints != null && currentScanPoints.Count > 0)
                //    {
                //        ScanPointModel targetScanPoint = currentScanPoints.FirstOrDefault(sp => sp.ParamLibNo == paramLibNo);
                //        QRModel qrModel = targetScanPoint?.Model;

                //        if (qrModel != null)
                //        {
                //            code = dec.DecQRCode(ho_Image, qrModel);
                //            if (string.IsNullOrEmpty(code))
                //            {
                //                Common.Common.WriteMessage(true, ThisFile, "ScannerRead", (int)SystemErr.ERR_SCANNER, code);
                //                ret = false;
                //            }
                //            else
                //            {
                //                if (platIndex == 1 && !global.systemParameter.TrackScan)
                //                {
                //                    global.LeftBarcode.Add(code);
                //                }
                //                else if (platIndex == 2 && !global.systemParameter.TrackScan)
                //                {
                //                    global.RightBarcode.Add(code);
                //                }
                //                else if (global.systemParameter.TrackScan)
                //                {
                //                    global.TrackBarcode.Add(code);

                //                }
                //                barcode = code;
                //                Common.Common.WriteMessage(true, ThisFile, "ScannerRead", (int)SystemErr.Err_None, code);
                //                ret = true;
                //            }
                //        }
                //        else
                //        {
                //            Common.Common.WriteMessage(false, ThisFile, "ScannerRead", (int)SystemErr.ERR_SCANNER, System.Windows.Application.Current.Resources["SCANERR"] as string);
                //            ret = false;
                //        }
                //    }
                //    else
                //    {
                //        Common.Common.WriteMessage(false, ThisFile, "ScannerRead", (int)SystemErr.ERR_SCANNER, $"Plat: {platIndex} No scan point configuration");
                //        ret = false;
                //    }
                //}
                #endregion
                if (global.systemParameter.ScanCodeType == Seprays.Apparatus.ScannerType.CCD)
                {
                    string code = string.Empty;
                    MVPDecodecs dec = new MVPDecodecs();
                    Bitmap ho_Image = null;
                    MainWindow.cameraPage.GetHobjectImage(platIndex, ref ho_Image);
                    try
                        {
                            List<ScanPointModel> currentScanPoints = null;
                            QrCodeResult result = null;
                            if (platIndex == 1)
                            {
                                currentScanPoints = global.leftParameter?.ScanPointList;
                            }
                            else if (platIndex == 2)
                            {
                                currentScanPoints = global.rightParameter?.ScanPointList;
                            }
                            if (currentScanPoints != null && currentScanPoints.Count > 0)
                            {
                                if (platIndex == 1)
                                {
                                    if (global.leftParameter.QrCodeJob != null)
                                    {
                                        result = global.VisionCodeReader.RunInspection(ho_Image, global.leftParameter.QrCodeJob, false);
                                    }
                                    else
                                    {
                                        Common.Common.WriteMessage(false, ThisFile, "ScannerRead", (int)SystemErr.ERR_SCANNER, Lang.T("当前扫描点无有效 QRModel 数据."));
                                        return false;
                                    }
                                }
                                else
                                {
                                    if (global.rightParameter.QrCodeJob != null)
                                    {
                                        result = global.VisionCodeReader.RunInspection(ho_Image, global.rightParameter.QrCodeJob, false);
                                    }
                                    else
                                    {
                                        Common.Common.WriteMessage(false, ThisFile, "ScannerRead", (int)SystemErr.ERR_SCANNER, Lang.T("当前扫描点无有效 QRModel 数据."));
                                        return false;
                                    }
                                }

                                if (result.Success)
                                {
                                    string rawBarcode = result.Text.Trim();
                                    code = string.IsNullOrEmpty(rawBarcode) ? rawBarcode : (rawBarcode.IndexOf('\0') >= 0 ? rawBarcode.Substring(0, rawBarcode.IndexOf('\0')) : rawBarcode);

                                    if (string.IsNullOrEmpty(code))
                                    {
                                        Common.Common.WriteMessage(true, ThisFile, "ScannerRead", (int)SystemErr.ERR_SCANNER, code);
                                        ret = false;
                                    }
                                    else
                                    {
                                        if (platIndex == 1 && !global.systemParameter.TrackScan)
                                        {
                                            global.LeftBarcode.Add(code);
                                        }
                                        else if (platIndex == 2 && !global.systemParameter.TrackScan)
                                        {
                                            global.RightBarcode.Add(code);
                                        }
                                        else if (global.systemParameter.TrackScan)
                                        {
                                            global.TrackBarcode.Add(code);

                                        }
                                        barcode = code;
                                        Common.Common.WriteMessage(true, ThisFile, "ScannerRead", (int)SystemErr.Err_None, code);
                                        ret = true;
                                    }
                                }
                                else
                                {
                                    Common.Common.WriteMessage(false, ThisFile, "ScannerRead", (int)SystemErr.ERR_SCANNER, Lang.T("当前扫描点无有效 QRModel 数据."));
                                    ret = false;
                                }
                            }
                            else
                            {
                                Common.Common.WriteMessage(false, ThisFile, "ScannerRead", (int)SystemErr.ERR_SCANNER, $"Plat: {platIndex} No scan point configuration");
                                ret = false;
                            }
                        }
                    finally
                       {
                            ho_Image?.Dispose();
                        }

                   }
                else
                {
                    if (global.systemParameter.TrackScan)
                    {
                        if (!global.scanner.IsOpen) global.scanner.Open(null, ref err);
                        // global.currentSeparatorMesData.ScannerStartTime = DateTime.Now; //未适配未知平台扫码
                        //手持扫码枪
                        ret = global.scanner.StartScanner(paramLibNo, ref barcode, ref err);
                        if (ret)
                        {
                            string rawBarcode = barcode.Trim();
                            barcode = string.IsNullOrEmpty(rawBarcode) ? rawBarcode : (rawBarcode.IndexOf('\0') >= 0 ? rawBarcode.Substring(0, rawBarcode.IndexOf('\0')) : rawBarcode);

                            Common.Common.WriteMessage(true, ThisFile, "ScannerRead", (int)SystemErr.Err_None, $"{Lang.T("条码:")}{barcode}");
                            return true;
                        }
                        else
                        {
                            Common.Common.WriteMessage(false, ThisFile, "ScannerRead", (int)SystemErr.ERR_SCANNER, Lang.T("-->条码读取失败!"));
                            return false;
                        }
                    }
                    else
                    {
                        if (platIndex == 1)
                        {
                            if (!global.scanner.IsOpen) global.scanner.Open(null, ref err);
                            //手持扫码枪
                            ret = global.scanner.StartScanner(paramLibNo, ref barcode, ref err);
                        }
                        else
                        {
                            if (global.IsDoubleSpindles)
                            {
                                if (!global.scanner2.IsOpen) global.scanner2.Open(null, ref err);
                                //手持扫码枪2
                                ret = global.scanner2.StartScanner(paramLibNo, ref barcode, ref err);
                            }
                            else
                            {
                                if (!global.scanner.IsOpen) global.scanner.Open(null, ref err);
                                //手持扫码枪
                                ret = global.scanner.StartScanner(paramLibNo, ref barcode, ref err);
                            }
                        }
                        if (ret)
                        {
                            string rawBarcode = barcode.Trim();
                            barcode = string.IsNullOrEmpty(rawBarcode) ? rawBarcode : (rawBarcode.IndexOf('\0') >= 0 ? rawBarcode.Substring(0, rawBarcode.IndexOf('\0')) : rawBarcode);

                            Common.Common.WriteMessage(true, ThisFile, "ScannerRead", (int)SystemErr.Err_None, $"{Lang.T("条码:")}{barcode}");
                            return true;
                        }
                        else
                        {
                            Common.Common.WriteMessage(false, ThisFile, "ScannerRead", (int)SystemErr.ERR_SCANNER, Lang.T("-->条码读取失败!"));
                            return false;
                        }
                    }
                }

                if (platIndex == 1)
                {
                    global.currentSeparatorMesData.ScannerEndTime_Left = DateTime.Now;
                }
                else if (platIndex == 2)
                {
                    global.currentSeparatorMesData.ScannerEndTime_Right = DateTime.Now;
                }
            }
            catch (Exception ex)
            {
                ret = false;
                Common.Common.WriteMessage(false, ThisFile, "ScannerRead", (int)SystemErr.ERR_SCANNER, $"{Lang.T("-->条码读取失败!")}{ex}");
            }
            return ret;
        }

        public static bool ScannerRead(int platIndex, ScanPointModel scanPoint, ref string barcode)
        {
            int err = 0;
            bool ret = true;
            Bitmap ho_Image = null;
            barcode = string.Empty;
            try
            {
                if (global.systemParameter.ScanCodeType == Seprays.Apparatus.ScannerType.CCD)
                {
                    string code = string.Empty;
                    MVPDecodecs dec = new MVPDecodecs();
                    if (!global.cameraOne.GrabOneImage(out ho_Image))
                    {
                        barcode = "获取图像失败";
                        return false;
                    }
                    QRModel qrModel = scanPoint?.Model;
                    if (qrModel != null)
                    {
                        code = dec.DecQRCode(ho_Image, qrModel);
                    }
                    else
                    {
                        code = Lang.T("当前扫描点无二维码数据");
                    }
                    //barcode = code;
                    ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("二维码解析结果：") + code);
                }
                else
                {
                    if (!global.scanner.IsOpen) global.scanner.Open(null, ref err);
                    ret = global.scanner.StartScanner(scanPoint.ParamLibNo, ref barcode, ref err);
                    if (ret)
                    {
                        Common.Common.WriteMessage(true, ThisFile, "ScannerRead", (int)SystemErr.Err_None, $"{Lang.T("条码:")}{barcode}");

                        return true;
                    }
                    else
                    {
                        Common.Common.WriteMessage(false, ThisFile, "ScannerRead", (int)SystemErr.ERR_SCANNER, Lang.T("-->条码读取失败!"));

                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                barcode = $"Read failed：{ex.Message}";
                ret = false;
            }
            finally
            {
                ho_Image?.Dispose();
            }
            return ret;
        }
    }
}
