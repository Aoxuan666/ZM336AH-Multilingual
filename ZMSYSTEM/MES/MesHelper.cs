using Newtonsoft.Json;
using OfficeOpenXml;
using Seprays.Core;
using Seprays.Core.Log;
using Seprays.MES.Interface;
using Seprays.MES.Model;
using Seprays.MES.Tools;
using Seprays.Model;
using Seprays.Model.Localization;
using Seprays.SoftCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZMSYSTEM.MES
{
    public class MesHelper
    {
        private static string ThisFile = "MesHelper";
        private static List<(string, string)> dl = new List<(string, string)>();

        /// <summary>
        /// 产品换型
        /// </summary>
        /// <returns></returns>
        public static bool LoadProdect()
        {
            MesLogger.Info("进入产品换型MES流程!");

            MesHelpFunc.UpdateCurrentMesData();

            MesBaseResultModel<string> result1 = global.mes.RemodelCheck1<string>(global.currentSeparatorMesData);
            //判断接口是否启用，没有启用直接返回true相当于不执行
            if (result1.InterfaceIsEnable == false)
            {
                MesLogger.Info("产品换型MES检查1未开启!");
                return true;
            }

            if (!result1.Result)
            {
                string msg = Lang.F("MES换型检查1检查失败! 原因:{0} 返回的数据为:{1}",
                    result1.Desc ?? string.Empty,
                    result1.Data == null ? Lang.T("无数据返回！") : string.Join(",", result1.Data));
                Common.Common.WriteMessage(false, ThisFile, "LoadProdect", (int)SystemErr.Err_MES_Failed, msg);
                return false;
            }

            MesBaseResultModel<string[]> result2 = global.mes.RemodelCheck2<string[]>();

            if (result2.InterfaceIsEnable == false)
            {
                MesLogger.Info("产品换型MES检查2未开启!");
                return true;
            }

            if (!result2.Result)
            {
                string msg = Lang.F("MES换型检查2检查失败! 原因:{0} 返回的数据为:{1}",
                    result2.Desc ?? string.Empty,
                    result2.Data == null ? Lang.T("无数据返回！") : string.Join(",", result2.Data));
                Common.Common.WriteMessage(false, ThisFile, "LoadProdect", (int)SystemErr.Err_MES_Failed, msg);
                return false;
            }

            return true;

        }
        /// <summary>
        /// 在线机入料检测
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool FeedCheck(int index, ref int err)
        {
            MesLogger.Info("进入在线机入料检测MES流程!");
            err = 0;
            //return true;
            try
            {
                err = 0;
                MesHelpFunc.UpdateCurrentMesData();
                global.currentSeparatorMesData.CurrentUsePlatformsType = (AllEnum.CurrentUsePlatformsTypeSeparatorEnum)index;
                //0 左平台 1 右
                MesBaseResultModel<MesBaseResultModel<string>> result3 = global.mes.InboundRequest<MesBaseResultModel<string>>(global.currentSeparatorMesData);
                if (result3.InterfaceIsEnable == false)
                {
                    MesLogger.Info("在线机入料检测MES未开启!");
                    return true;
                }
                if (result3.Result)
                {
                    Common.Common.WriteMessage(true, ThisFile, "FeedCheck", (int)SystemErr.Err_None, Lang.T("MES入料前检查通过"));
                    return true;
                }
                else
                {
                    err = (int)SystemErr.Err_MES_FeedCheck_Failed;
                    string msg = Lang.F("MES入料前检查失败! 原因:{0} 返回的数据为:{1}",
                        result3.Desc ?? string.Empty,
                        result3.Data == null ? Lang.T("无数据返回！") : string.Join(",", result3.Data));
                    Common.Common.WriteMessage(false, ThisFile, "FeedCheck", (int)SystemErr.Err_MES_FeedCheck_Failed, msg);
                    return false;
                }
            }
            catch (Exception ex)
            {
                err = (int)SystemErr.Err_MES_FeedCheck_Failed;
                string errMsg = Lang.F("MES入料前检查失败! 原因:{0}", ex.ToString());
                MesLogger.Info(errMsg);
                Common.Common.WriteMessage(false, ThisFile, "FeedCheck", (int)SystemErr.Err_MES_FeedCheck_Failed, errMsg);
                return false;
            }
        }
        /// <summary>
        /// 出料通知
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool PCBOutCheck(int index, ref int err)
        {
            MesLogger.Info("进入出料通知MES流程!");
            err = 0;
            //return true;            
            try
            {
                err = 0;
                MesHelpFunc.UpdateCurrentMesData();
                global.currentSeparatorMesData.CurrentUsePlatformsType = (AllEnum.CurrentUsePlatformsTypeSeparatorEnum)index;
                //0 左平台 1 右
                MesBaseResultModel<MesBaseResultModel<string>> result3 = global.mes.OutboundRequest<MesBaseResultModel<string>>(global.currentSeparatorMesData);
                if (result3.InterfaceIsEnable == false)
                {
                    MesLogger.Info("出料通知MES未开启!");
                    return true;
                }
                if (result3.Result)
                {
                    Common.Common.WriteMessage(true, ThisFile, "PCBOutCheck", (int)SystemErr.Err_None, Lang.T("MES出料前检查通过"));
                    return true;
                }
                else
                {
                    err = (int)SystemErr.Err_MES_PCBOutCheck_Failed;
                    string msg = Lang.F("MES出料前检查失败! 原因:{0} 返回的数据为:{1}",
                        result3.Desc ?? string.Empty,
                        result3.Data == null ? Lang.T("无数据返回！") : string.Join(",", result3.Data));
                    Common.Common.WriteMessage(false, ThisFile, "PCBOutCheck", (int)SystemErr.Err_MES_PCBOutCheck_Failed, msg);
                    return false;
                }
            }
            catch (Exception ex)
            {
                err = (int)SystemErr.Err_MES_PCBOutCheck_Failed;
                string errMsg = Lang.F("MES出料前检查失败! 原因:{0}", ex.ToString());
                MesLogger.Info(errMsg);
                Common.Common.WriteMessage(false, ThisFile, "PCBOutCheck", (int)SystemErr.Err_MES_Failed, errMsg);
                return false;
            }
        }
        /// <summary>
        /// 切割前检测
        /// </summary>
        /// <returns></returns>
        public static bool CutStartCheck(string code, int currentPlat, ref int err)
        {
            MesLogger.Info("进入切割开始检查MES流程!");
            /*            List<(string, string)> dl = new List<(string, string)>
                        {
                            ("CutStartCheck","Start")
                        };*/
            dl.Clear();
            dl.Add(("CutStartCheck", "Start"));
            DebugLog.AddLogger(dl, Level.Start);
            err = 0;
            try
            {

                MesHelpFunc.UpdateCurrentMesData();
                global.currentSeparatorMesData.CurrentUsePlatformsType = (AllEnum.CurrentUsePlatformsTypeSeparatorEnum)(currentPlat - 1);
                if(global.currentSeparatorMesData.CurrentUsePlatformsType == AllEnum.CurrentUsePlatformsTypeSeparatorEnum.RIGHT_FIXTURE)
                {
                    global.currentSeparatorMesData.SN_Right = code;
                }
                else
                {
                    global.currentSeparatorMesData.SN_Left = code;
                }
                // global.currentSeparatorMesData.SN_Current = code;
                string Isopen = Seprays.MES.Tools.Utils.getIniFile("BaseSetting_AllMes", "IsOpen");
                if (Seprays.MES.Tools.Utils.getIniFile("BaseSetting_AllMes", "IsOpen") != "1")
                    return true;
                // global.currentSeparatorMesData.SN_Left = global.currentSeparatorMesData.SN_Left.Replace("|", "");
                MesBaseResultModel<MesBaseResultModel<string>> result3 = global.mes.CheckBeforeCut<MesBaseResultModel<string>>(global.currentSeparatorMesData);
                //判断接口是否启用，没有启用直接返回true相当于不执行
                if (result3.InterfaceIsEnable == false)
                {
                    MesLogger.Info("切割开始检查MES未开启!");
                    return true;
                }
                if (result3.Result)
                {
                    //if(result3.Data.Result ==false  )
                    //{
                    //    string msg = $"MES切割前检查失败! 原因:{result3.Desc} 返回的数据为:{(result3.Data == null ? "无数据返回！" : String.Join(",", result3.Data))}";
                    //    Common.Common.WriteMessage(false, ThisFile, "CutStartCheck", (int)SystemErr.Err_MES_Failed, msg);
                    //    return false;
                    //}
                    //else
                    //{
                    Common.Common.WriteMessage(true, ThisFile, "CutStartCheck", (int)SystemErr.Err_None, Lang.T("MES切割前检查通过"));
                    return true;
                    //}
                }
                else
                {
                    err = (int)SystemErr.Err_MES_CutStartCheck_Failed;
                    string msg = Lang.F("MES切割前检查失败! 原因:{0} 返回的数据为:{1}",
                        result3.Desc ?? string.Empty,
                        result3.Data == null ? Lang.T("无数据返回！") : string.Join(",", result3.Data));
                    Common.Common.WriteMessage(false, ThisFile, "CutStartCheck", (int)SystemErr.Err_MES_CutStartCheck_Failed, msg);
                    return false;
                }
            }
            catch (Exception ex)
            {
                err = (int)SystemErr.Err_MES_CutStartCheck_Failed;
                MesLogger.Info($"MES切割前检查失败! 原因:{ex.ToString()}");
                Common.Common.WriteMessage(false, ThisFile, "CutStartCheck", (int)SystemErr.Err_MES_CutStartCheck_Failed, ex.Message);
                return false;
            }
            finally
            {
                /*             dl = new List<(string, string)>
                            {
                                ("CutStartCheck","End")
                            };
                                DebugLog.AddLogger(dl, Level.End);*/
                dl.Clear();
                dl.Add(("CutStartCheck", "End"));
                DebugLog.AddLogger(dl, Level.End);
                dl.Clear();
            }
        }

        /// <summary>
        /// 切割结束后
        /// </summary>
        /// <returns></returns>
        public static bool CutEndCheck(int index, string barcode, DateTime dateTime)
        {
            MesLogger.Info("进入切割结束后检查MES流程!");
            /*            List<(string, string)> dl = new List<(string, string)>
                        {
                            ("CutEndCheck","Start")
                        };
                        DebugLog.AddLogger(dl, Level.Start);*/
            dl.Clear();
            dl.Add(("CutEndCheck", "Start"));
            DebugLog.AddLogger(dl, Level.Start);
            try
            {
                MesHelpFunc.UpdateCurrentMesData();
                string mesOpen = Seprays.MES.Tools.Utils.getIniFile("BaseSetting_AllMes", "IsOpen");

                /*                dl = new List<(string, string)>
                                 {
                                  ("MES Is Open",mesOpen)
                                 };
                                DebugLog.AddLogger(dl, Level.Info);*/

                dl.Clear();
                dl.Add(("MES Is Open", mesOpen));
                DebugLog.AddLogger(dl, Level.Info);

                //if (mesOpen != "1")
                //    return true;
                global.currentSeparatorMesData.IP = Utils.GetUniqueIPv4Address();
                global.currentSeparatorMesData.TestResult = "PASS";
                global.currentSeparatorMesData.ZOver = 0;
                global.currentSeparatorMesData.EndTime = DateTime.Now;
                global.currentSeparatorMesData.DeviceNumber = global.systemParameter.MachineCode;
                if (index == 1)
                {
                    global.currentSeparatorMesData.FixtureSN_Left = "";
                    global.currentSeparatorMesData.CurrentUsePlatformsType = 0;
                    global.currentSeparatorMesData.TestDate = DateTime.Now;
                    global.currentSeparatorMesData.StartTime = dateTime;
                    global.currentSeparatorMesData.PCB_Left.CutStartTime = dateTime;
                    global.currentSeparatorMesData.PCB_Left.CutEndTime = DateTime.Now;
                    global.currentSeparatorMesData.CutterType_Left = (AllEnum.CutterType)global.LCut.CutterChange;
                    global.currentSeparatorMesData.Operation_Time =
                   (global.currentSeparatorMesData.EndTime - global.currentSeparatorMesData.StartTime).TotalSeconds.ToString(CultureInfo.InvariantCulture);
                    global.currentSeparatorMesData.CT = global.leftParameter.PieceTime;
                    global.currentSeparatorMesData.ProgramName_Left = global.systemParameter.LeftProjName;
                    global.currentSeparatorMesData.DeviceModel = global.systemParameter.LeftProjName;
                    global.currentSeparatorMesData.MillSegment = global.systemParameter.CurSegmentNuber;
                    global.currentSeparatorMesData.TotalMillSegments = global.systemParameter.SegmentNuber;
                    global.currentSeparatorMesData.MillDis = Convert.ToDouble(global.systemParameter.CutDistance / 1000);
                    global.currentSeparatorMesData.MillDiameter = global.systemParameter.CutterDiameter;
                    global.currentSeparatorMesData.ProductCount = (int)global.leftParameter.CumulativeProduction;
                    global.currentSeparatorMesData.BoardThinness = global.leftParameter.PcbThickness;
                    global.currentSeparatorMesData.RaiseHeight_Left = global.systemParameter.LeftUpCutter;
                    global.currentSeparatorMesData.WorkHeight = global.leftParameter.WorkingHeight;
                    global.currentSeparatorMesData.CutSpeed_Left = global.systemParameter.LeftCutSpeed;
                    if (global.systemParameter.spindlesType == SpindlesType.Cutter)
                    {
                        global.currentSeparatorMesData.SpindleSpeed_Current = global.LeftSpindle.RunSpeed;
                    }
                    else if (global.systemParameter.spindlesType == SpindlesType.Saw)
                    {
                        global.currentSeparatorMesData.SpindleSpeed_Current = global.LeftSawSpindle.RunSpeed;
                    }
                    else
                    {
                        global.currentSeparatorMesData.SpindleSpeed_Current = global.LeftSpindle.RunSpeed;
                    }
                    global.currentSeparatorMesData.SN_Left = barcode.Replace("|", "").Trim();
                }
                else if (index == 2)
                {
                    global.currentSeparatorMesData.StartTime = dateTime;
                    global.currentSeparatorMesData.PCB_Right.CutStartTime = dateTime;
                    global.currentSeparatorMesData.PCB_Right.CutEndTime = DateTime.Now;
                    global.currentSeparatorMesData.CurrentUsePlatformsType = (AllEnum.CurrentUsePlatformsTypeSeparatorEnum)1;
                    global.currentSeparatorMesData.FixtureSN_Right = "";
                    global.currentSeparatorMesData.TestDate = DateTime.Now;
                    global.currentSeparatorMesData.CutterType_Right = (AllEnum.CutterType)global.RCut.CutterChange;
                    global.currentSeparatorMesData.Operation_Time =
                   (global.currentSeparatorMesData.EndTime - global.currentSeparatorMesData.StartTime).TotalSeconds.ToString(CultureInfo.InvariantCulture);
                    //MesLogger.Info($"当前参数global.currentSeparatorMesData.Operation_Time的值为{global.currentSeparatorMesData.Operation_Time}");
                    global.currentSeparatorMesData.CT = global.rightParameter.PieceTime;
                    //MesLogger.Info($"当前参数global.currentSeparatorMesData.CT的值为{global.currentSeparatorMesData.CT}");
                    global.currentSeparatorMesData.ProgramName_Right = global.systemParameter.RightProjName;
                    //MesLogger.Info($"当前参数global.currentSeparatorMesData.ProgramName_Right的值为{global.currentSeparatorMesData.ProgramName_Right}");
                    global.currentSeparatorMesData.DeviceModel = global.systemParameter.RightProjName;
                    //MesLogger.Info($"当前参数global.currentSeparatorMesData.DeviceModel的值为{global.currentSeparatorMesData.DeviceModel}");
                    global.currentSeparatorMesData.MillSegment = global.systemParameter.CurSegmentNuber;
                    //MesLogger.Info($"当前参数global.currentSeparatorMesData.MillSegment的值为{global.currentSeparatorMesData.MillSegment}");
                    global.currentSeparatorMesData.TotalMillSegments = global.systemParameter.SegmentNuber;
                    //MesLogger.Info($"当前参数global.currentSeparatorMesData.TotalMillSegments的值为{global.currentSeparatorMesData.TotalMillSegments}");
                    global.currentSeparatorMesData.MillDis = Convert.ToDouble(global.systemParameter.CutDistance / 1000);
                    //MesLogger.Info($"当前参数global.currentSeparatorMesData.MillDis的值为{global.currentSeparatorMesData.MillDis}");
                    global.currentSeparatorMesData.MillDiameter = global.systemParameter.CutterDiameter;
                    //MesLogger.Info($"当前参数global.currentSeparatorMesData.MillDiameter的值为{global.currentSeparatorMesData.MillDiameter}");
                    global.currentSeparatorMesData.ProductCount = (int)global.rightParameter.CumulativeProduction;
                    //MesLogger.Info($"当前参数global.currentSeparatorMesData.ProductCount的值为{global.currentSeparatorMesData.ProductCount}");
                    global.currentSeparatorMesData.BoardThinness = global.rightParameter.PcbThickness;
                    //MesLogger.Info($"当前参数global.currentSeparatorMesData.BoardThinness的值为{global.currentSeparatorMesData.BoardThinness}");
                    global.currentSeparatorMesData.RaiseHeight_Right = global.systemParameter.RightUpCutter;
                    //MesLogger.Info($"当前参数global.currentSeparatorMesData.RaiseHeight_Right的值为{global.currentSeparatorMesData.RaiseHeight_Right}");
                    global.currentSeparatorMesData.WorkHeight = global.rightParameter.WorkingHeight;
                    //MesLogger.Info($"当前参数global.currentSeparatorMesData.WorkHeight的值为{global.currentSeparatorMesData.WorkHeight}");
                    global.currentSeparatorMesData.CutSpeed_Right = global.systemParameter.RightCutSpeed;
                    //MesLogger.Info($"当前参数global.currentSeparatorMesData.CutSpeed_Right的值为{global.currentSeparatorMesData.CutSpeed_Right}");
                    //global.currentSeparatorMesData.SpindleSpeed = global.RightSpindle.RunSpeed;
                    //MesLogger.Info($"当前参数global.currentSeparatorMesData.SpindleSpeed的值为{global.currentSeparatorMesData.SpindleSpeed}");

                    //MesLogger.Info($"当前参数global.systemParameter.spindlesType的值为{global.systemParameter.spindlesType}");
                    if (global.systemParameter.spindlesType == SpindlesType.Cutter)
                    {
                        global.currentSeparatorMesData.SpindleSpeed_Current = global.RightSpindle.RunSpeed;
                        //MesLogger.Info($"当前参数global.currentSeparatorMesData.SpindleSpeed的值为{global.currentSeparatorMesData.SpindleSpeed}");
                    }
                    else if (global.systemParameter.spindlesType == SpindlesType.Saw)
                    {
                        global.currentSeparatorMesData.SpindleSpeed_Current = global.RightSawSpindle.RunSpeed;
                        //MesLogger.Info($"当前参数global.currentSeparatorMesData.SpindleSpeed的值为{global.currentSeparatorMesData.SpindleSpeed}");
                    }
                    else
                    {
                        global.currentSeparatorMesData.SpindleSpeed_Current = global.RightSpindle.RunSpeed;
                        //MesLogger.Info($"当前参数global.currentSeparatorMesData.SpindleSpeed的值为{global.currentSeparatorMesData.SpindleSpeed}");
                    }

                    global.currentSeparatorMesData.SN_Right = barcode.Replace("|", "").Trim();
                    //global.currentSeparatorMesData.SN_Current = barcode.Replace("|", "").Trim();
                    //MesLogger.Info($"当前参数global.currentSeparatorMesData.SN_Right的值为{global.currentSeparatorMesData.SN_Right}");
                    //MesLogger.Info($"当前参数global.systemParameter.spindlesType的值为{global.systemParameter.spindlesType}");
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        global.currentSeparatorMesData.MillSegment = global.systemParameter.CurSegmentNuber2;
                        //MesLogger.Info($"当前参数global.currentSeparatorMesData.MillSegment的值为{global.currentSeparatorMesData.MillSegment}");
                        global.currentSeparatorMesData.TotalMillSegments = global.systemParameter.SegmentNuber2;
                        //MesLogger.Info($"当前参数global.currentSeparatorMesData.TotalMillSegments的值为{global.currentSeparatorMesData.TotalMillSegments}");
                        global.currentSeparatorMesData.MillDis = global.systemParameter.CutDistance2;
                        //MesLogger.Info($"当前参数global.currentSeparatorMesData.MillDis的值为{global.currentSeparatorMesData.MillDis}");
                    }
                }
                if (!MesHelpFunc.WriteCutDataToDailyCsv(global.currentSeparatorMesData, index))
                {
                    string msg = Lang.T("切割完成后向本地写入切割数据失败！");
                    Common.Common.WriteMessage(true, ThisFile, "CutEndCheck", (int)SystemErr.Err_MES_CutEndCheck_Failed, msg);
                    return false;
                }
                if (mesOpen != "1")
                    return true;
                MesBaseResultModel<MesBaseResultModel<string>> result4 = global.mes.UploadResultAfterCut<MesBaseResultModel<string>>(global.currentSeparatorMesData);
                if (result4.InterfaceIsEnable == false)
                {
                    MesLogger.Info("切割结束后检查MES未开启!");
                    return true;
                }
                if (result4.Result)
                {
                    string msg = Lang.T("MES切割后数据上传通过");
                    Common.Common.WriteMessage(true, ThisFile, "CutEndCheck", (int)SystemErr.Err_None, msg);
                    return true;
                }
                else
                {
                    //err = (int)SystemErr.Err_MES_CutEndCheck_Failed;
                    string msg = Lang.F("MES切割后数据上传失败! 原因:{0} 返回的数据为:{1}",
                        result4.Desc ?? string.Empty,
                        result4.Data == null ? Lang.T("无数据返回！") : string.Join(",", result4.Data));
                    Common.Common.WriteMessage(false, ThisFile, "CutEndCheck", (int)SystemErr.Err_MES_CutEndCheck_Failed, msg);
                    return false;
                }
            }
            catch (Exception ex)
            {
                /*                dl = new List<(string, string)>
                                {
                                    ("CutEndCheck Mes Upload Err ",ex.ToString())
                                };
                                DebugLog.AddLogger(dl, Level.Error);*/
                MesLogger.Info($"MES切割后数据上传失败! 原因:{ex.ToString()}");
                dl.Clear();
                dl.Add(("CutEndCheck Mes Upload Err", ex.ToString()));
                DebugLog.AddLogger(dl, Level.Error);

                Common.Common.WriteMessage(false, ThisFile, "CutEndCheck", (int)SystemErr.Err_MES_Failed, ex.ToString());
                return false;
            }
            finally
            {
                /*                dl = new List<(string, string)>
                            {
                                ("CutEndCheck","End")
                            };
                                DebugLog.AddLogger(dl, Level.End);*/
                dl.Clear();
                dl.Add(("CutEndCheck", "End"));
                DebugLog.AddLogger(dl, Level.End);
                dl.Clear();
            }

        }

        /// <summary>
        /// 上传机器状态到MES
        /// </summary>
        /// <returns></returns>
        public static bool UploadEquipmentState(int machineState = int.MaxValue, int workPlat = -1)
        {
            MesLogger.Info("进入上传机器状态到MES流程!");

            dl.Clear();
            dl.Add(("UploadEquipmentState", "Start"));
            DebugLog.AddLogger(dl, Level.Start);
            try
            {
                MesHelpFunc.UpdateCurrentMesData();
                string mesOpen = Seprays.MES.Tools.Utils.getIniFile("BaseSetting_AllMes", "IsOpen");

                dl.Clear();
                dl.Add(("MES Is Open", mesOpen));
                DebugLog.AddLogger(dl, Level.Info);

                if (mesOpen != "1")
                    return true;
                if(machineState > 0) global.currentSeparatorMesData.CurrentUsePlatformsType = (AllEnum.CurrentUsePlatformsTypeSeparatorEnum)Enum.Parse(typeof(AllEnum.CurrentUsePlatformsTypeSeparatorEnum), workPlat.ToString());
                if(machineState != int.MaxValue) global.currentSeparatorMesData.MachineStatus = machineState;

                MesBaseResultModel<MesBaseResultModel<string>> result5 = global.mes.UploadEquStatus<MesBaseResultModel<string>>(global.currentSeparatorMesData);
                if (result5.InterfaceIsEnable == false)
                {
                    MesLogger.Info("上传机器状态到MES未开启!");
                    return true;
                }
                if (result5.Result)
                {
                    string msg = Lang.T("上传机器状态到MES成功");
                    Common.Common.WriteMessage(true, ThisFile, "UploadEquipmentState", (int)SystemErr.Err_None, msg);
                    return true;
                }
                else
                {
                    //err = (int)SystemErr.Err_MES_CutEndCheck_Failed;
                    string msg = Lang.F("上传机器状态到MES失败! 原因:{0} 返回的数据为:{1}",
                        result5.Desc ?? string.Empty,
                        result5.Data == null ? Lang.T("无数据返回！") : string.Join(",", result5.Data));
                    Common.Common.WriteMessage(false, ThisFile, "UploadEquipmentState", (int)SystemErr.Err_MES_Failed, msg);
                    return false;
                }
            }
            catch (Exception ex)
            {
                /*                dl = new List<(string, string)>
                                {
                                    ("CutEndCheck Mes Upload Err ",ex.ToString())
                                };
                                DebugLog.AddLogger(dl, Level.Error);*/
                MesLogger.Info($"上传机器状态到MES失败! 原因:{ex.ToString()}");
                dl.Clear();
                dl.Add(("UploadEquipmentState Mes Upload Err", ex.ToString()));
                DebugLog.AddLogger(dl, Level.Error);

                Common.Common.WriteMessage(false, ThisFile, "UploadEquipmentState", (int)SystemErr.Err_MES_Failed, ex.ToString());
                return false;
            }
            finally
            {
                dl.Clear();
                dl.Add(("UploadEquipmentState", "End"));
                DebugLog.AddLogger(dl, Level.End);
                dl.Clear();
            }

        }

        
    }
}
