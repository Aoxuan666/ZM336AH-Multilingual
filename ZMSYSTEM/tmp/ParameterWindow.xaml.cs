using Seprays.Model.Localization;
using Seprays.Apparatus;
using Seprays.Apparatus.Scan;
using Seprays.Core;
using Seprays.Core.Control;
using Seprays.MES;
using Seprays.MES.Interface;
using Seprays.MES.Model;
using Seprays.Model;
using Seprays.Model.Enum;
using Seprays.Model.Enum.Laser;
using Seprays.Model.Enum.TrayTran;
using Seprays.Motion;
using Seprays.Store;
using SoftwareActivation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using ZMSYSTEM.Altimetry;
using ZMSYSTEM.Common;
using ZMSYSTEM.Language;
using ZMSYSTEM.UI.Pages;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;

namespace ZMSYSTEM.UI
{
    /// <summary>
    /// ParameterWindow.xaml 的交互逻辑
    /// </summary>
    public partial class ParameterWindow : Window
    {
        private const string ThisFile = "ParameterWindow";
        public static ParameterWindow parameterWindow = null;
        private SetLoginWindow setLoginWindow = null;
        private int nAxis = 0;
        private int dir = 1;
        private int home_mode = 14;
        private DispatcherTimer dpTimer; //在UI线程中，当UI线程暂停时，dpTimer也会中断。
        private DispatcherTimer dpTimerIO; //在UI线程中，当UI线程暂停时，dpTimer也会中断。
        private bool LoadFinish = false;
        private TextBox MotionTextBox;
        private int MoErr = 0;

        private List<IOConfig> inputIO = new List<IOConfig>();
        private List<IOConfig> outputIO = new List<IOConfig>();
        private List<IOConfig> plcInputIO = new List<IOConfig>();
        private List<IOConfig> plcOutputIO = new List<IOConfig>();

        private bool isInitTabEnvironmental = false;
        private bool isInitTabWork = false;
        private bool isInitSoftware = false;
        private bool isInitTabPermission = false;
        private bool isInitMesSetting = false;
        private bool isInittabMaintenance = false;
        private bool isInitTabSystem = false;
        private bool isInitTabMachine = false;
        private bool isInitTabExtend = false;

        string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config", "language.ini");
        private bool _isLoadingLanguage = false;

        public ParameterWindow()
        {
            InitializeComponent();
            parameterWindow = this;

        }

        private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            switch (e.ClickCount)
            {
                // Background="White"  事件所在的容器，不加这个属性，不能拖拽
                case 1://单击
                    {
                        this.DragMove();
                        break;
                    }
                case 2://双击
                    {
                        break;
                    }
            }
        }

        #region 保存各tab界面
        /// <summary>
        /// 保存设备参数
        /// </summary>
        private void SaveTabMachine()
        {
            if (isInitTabMachine)
            {
                //System.Windows.Application.Current.Resources["BacklashX1"] as string



                global.systemParameter.DustModel = Common.Common.GetAndWriteParamChangeLog(Cb_DustModel, "DustModel", global.systemParameter.DustModel);
                global.systemParameter.DustStructure = Common.Common.GetAndWriteParamChangeLog(Cb_DustStructure, "DustStructure", global.systemParameter.DustStructure);
                //铣刀主轴
                global.systemParameter.SpindleController = (SpindleController)Enum.Parse(typeof(SpindleController), Cb_SpindleControllerModel.SelectedItem.ToString(), false);
                global.systemParameter.SpindleModel = (SpindleModel)Enum.Parse(typeof(SpindleModel), Cb_SpindleModel.SelectedItem.ToString(), false);
                global.systemParameter.Spindle_Con_Com = Common.Common.GetAndWriteParamChangeLog(Cb_SpindleCom, "Spindle_Connect", global.systemParameter.Spindle_Con_Com);
                global.systemParameter.Spindle_Con_IP = Common.Common.GetAndWriteParamChangeLog(Cb_SpindleIP, "SpindleIP_Connect", global.systemParameter.Spindle_Con_IP);
                global.systemParameter.Spindle_Con_Card = Common.Common.GetAndWriteParamChangeLog(Cb_SpindleMontion, "SpindleCard_Connect", global.systemParameter.Spindle_Con_Card);
                global.systemParameter.SpindleIP = Common.Common.GetAndWriteParamChangeLog(Tb_SpindleIP, "Spindle IP", global.systemParameter.SpindleIP);
                global.systemParameter.SpindleCom = Common.Common.GetAndWriteParamChangeLog(Co_SpindleCom, "Spindle Com", global.systemParameter.SpindleCom);
                global.systemParameter.DoubleSpindle = Common.Common.GetAndWriteParamChangeLog(Cb_DoubleSpindle, "Double Spindle", global.systemParameter.DoubleSpindle);
                global.systemParameter.SpindleIP2 = Common.Common.GetAndWriteParamChangeLog(Tb_SpindleIP2, "Spindle IP2", global.systemParameter.SpindleIP2);
                global.systemParameter.SpindleCom2 = Common.Common.GetAndWriteParamChangeLog(Co_SpindleCom2, "Spindle Com2", global.systemParameter.SpindleCom2);


                //锯片主轴
                global.systemParameter.SawController = (SpindleController)Enum.Parse(typeof(SpindleController), Cb_SawControllerModel.SelectedItem.ToString(), false);
                global.systemParameter.SawModel = (SpindleModel)Enum.Parse(typeof(SpindleModel), Cb_SawModel.SelectedItem.ToString(), false);
                global.systemParameter.Saw_Con_Com = Common.Common.GetAndWriteParamChangeLog(Cb_SawCom, "Saw_Connect", global.systemParameter.Saw_Con_Com);
                global.systemParameter.Saw_Con_IP = Common.Common.GetAndWriteParamChangeLog(Cb_SawIP, "SawIP_Connect", global.systemParameter.Saw_Con_IP);
                global.systemParameter.Saw_Con_Card = Common.Common.GetAndWriteParamChangeLog(Cb_SawMontion, "SawCard_Connect", global.systemParameter.Saw_Con_Card);
                global.systemParameter.SawIP = Common.Common.GetAndWriteParamChangeLog(Tb_SawIP, "Saw IP", global.systemParameter.SawIP);
                global.systemParameter.SawCom = Common.Common.GetAndWriteParamChangeLog(Co_SawCom, "Saw Com", global.systemParameter.SawCom);
                global.systemParameter.DoubleSaw = Common.Common.GetAndWriteParamChangeLog(Cb_DoubleSaw, "Double Saw", global.systemParameter.DoubleSaw);
                global.systemParameter.SawIP2 = Common.Common.GetAndWriteParamChangeLog(Tb_SawIP2, "Saw IP2", global.systemParameter.SawIP2);
                global.systemParameter.SawCom2 = Common.Common.GetAndWriteParamChangeLog(Co_SawCom2, "Saw Com2", global.systemParameter.SawCom2);
                global.systemParameter.SawSpeedRatio = Common.Common.GetAndWriteParamChangeLog(Tb_SawSpeedRatio, "Saw Speed Ratio", global.systemParameter.SawSpeedRatio);
                global.systemParameter.SpeedRatio = Common.Common.GetAndWriteParamChangeLog(Tb_SpeedRatio, "Speed Ratio", global.systemParameter.SpeedRatio);
                global.systemParameter.bSaveOrgData= Common.Common.GetAndWriteParamChangeLog(cb_SaveOrgData, "Save OrgData", global.systemParameter.bSaveOrgData);
                if (global.systemParameter.Loss == null )
                {
                    global.systemParameter.Loss = new Seprays.Model.Project.SpindleLoss();
                }
                //4041丢刀参数
                global.systemParameter.Loss.StartSpeed = Common.Common.GetAndWriteParamChangeLog(Tb_StartSpeed, "Start Speed", global.systemParameter.Loss.StartSpeed);
                global.systemParameter.Loss.RunSpeed = Common.Common.GetAndWriteParamChangeLog(Tb_RunSpeed, "Run Speed", global.systemParameter.Loss.RunSpeed);
                global.systemParameter.Loss.Acc = Common.Common.GetAndWriteParamChangeLog(Tb_ACC, "ACC", global.systemParameter.Loss.Acc);
                global.systemParameter.Loss.Dec = Common.Common.GetAndWriteParamChangeLog(Tb_DEC, "DEC", global.systemParameter.Loss.Dec);
                global.systemParameter.Loss.StartPos = Common.Common.GetAndWriteParamChangeLog(Tb_StartPos, "Start Pos", global.systemParameter.Loss.StartPos);
                global.systemParameter.Loss.EndPos = Common.Common.GetAndWriteParamChangeLog(Tb_EndPos, "End Pos", global.systemParameter.Loss.EndPos);
                global.systemParameter.Loss.Trips = Common.Common.GetAndWriteParamChangeLog(Tb_Trips, "Trips", global.systemParameter.Loss.Trips);




                if (global.systemParameter.InitialWindown)
                {
                    global.systemParameter.CompanyName = Common.Common.GetAndWriteParamChangeLog(Tb_Company, "CompanyName", global.systemParameter.CompanyName);
                }
                if (global.systemParameter.InitialWindownSet)
                {
                    global.systemParameter.ModelName = Common.Common.GetAndWriteParamChangeLog(Tb_MachineModel, "ModelName", global.systemParameter.ModelName);
                }
            }

        }

        /// <summary>
        /// 保存系统参数界面
        /// </summary>
        private void SaveTabSystem()
        {
            if (isInitTabSystem)
            {
                global.systemParameter.BacklashX1 = Common.Common.GetAndWriteParamChangeLog(Cb_BacklashX, Lang.T("反向间隙X"), global.systemParameter.BacklashX1);
                global.systemParameter.BacklashX2 = Common.Common.GetAndWriteParamChangeLog(Cb_BacklashX2, Lang.T("反向间隙X2"), global.systemParameter.BacklashX2);
                global.systemParameter.BacklashY1 = Common.Common.GetAndWriteParamChangeLog(Cb_BacklashY1, Lang.T("反向间隙Y1"), global.systemParameter.BacklashY1);
                global.systemParameter.BacklashY2 = Common.Common.GetAndWriteParamChangeLog(Cb_BacklashY2, Lang.T("反向间隙Y2"), global.systemParameter.BacklashY2);
                global.systemParameter.CuttingExtension = Common.Common.GetAndWriteParamChangeLog(Cb_CuttingExtension, Lang.T("切割延伸"), global.systemParameter.CuttingExtension);

                global.systemParameter.BacklashX1Unit = Common.Common.GetAndWriteParamChangeLog(Tb_BacklashXUnit, Lang.T("反向间隙X"), global.systemParameter.BacklashX1Unit);
                global.systemParameter.BacklashX2Unit = Common.Common.GetAndWriteParamChangeLog(Tb_BacklashX2Unit, Lang.T("反向间隙X2"), global.systemParameter.BacklashX2Unit);
                global.systemParameter.BacklashY1Unit = Common.Common.GetAndWriteParamChangeLog(Tb_BacklashY1Unit, Lang.T("反向间隙Y1"), global.systemParameter.BacklashY1Unit);
                global.systemParameter.BacklashY2Unit = Common.Common.GetAndWriteParamChangeLog(Tb_BacklashY2Unit, Lang.T("反向间隙Y2"), global.systemParameter.BacklashY2Unit);
                global.systemParameter.ExtensionLength = Common.Common.GetAndWriteParamChangeLog(Tb_CuttingExtension, Lang.T("切割延伸"), global.systemParameter.ExtensionLength);

                global.systemParameter.LightTestCloseSystem = Common.Common.GetAndWriteParamChangeLog(Cb_LightTestCloseSystem, Lang.T("安全光栅检知关闭系统权限"), global.systemParameter.LightTestCloseSystem);
                global.systemParameter.DoorTestCloseSystem = Common.Common.GetAndWriteParamChangeLog(Cb_DoorTestCloseSystem, Lang.T("安全门检知关闭系统权限"), global.systemParameter.DoorTestCloseSystem);
                global.systemParameter.EnableVisible = Common.Common.GetAndWriteParamChangeLog(Cb_EnableVisible, Lang.T("隐藏安全光栅及安全门"), global.systemParameter.EnableVisible);
                global.systemParameter.EnableLaserWorkHeight = Common.Common.GetAndWriteParamChangeLog(Cb_EnableLaserWorkHeight, Lang.T("启用作业高度激光自动测高"), global.systemParameter.EnableLaserWorkHeight);


                global.systemParameter.CuttingDirection = Common.Common.GetAndWriteParamChangeLog(Cb_CuttingDirection, Lang.T("切割方向限制(注:仅支持锯片机)"), global.systemParameter.CuttingDirection);
                global.systemParameter.LeftToRight = Common.Common.GetAndWriteParamChangeLog(Cb_LeftToRight, Lang.T("从左到右"), global.systemParameter.LeftToRight);
                global.systemParameter.RightToLeft = Common.Common.GetAndWriteParamChangeLog(Cb_RightToLeft, Lang.T("从右到左"), global.systemParameter.RightToLeft);
                global.systemParameter.BottomToTop = Common.Common.GetAndWriteParamChangeLog(Cb_BottomToTop, Lang.T("从下到上"), global.systemParameter.BottomToTop);
                global.systemParameter.TopToBottom = Common.Common.GetAndWriteParamChangeLog(Cb_TopToBottom, Lang.T("从上到下"), global.systemParameter.TopToBottom);
                global.systemParameter.DueDate = Common.Common.GetAndWriteParamChangeLog(Tb_DueDate, Lang.T("授权到期提醒"), global.systemParameter.DueDate);
                global.systemParameter.CameraViewWidth = Common.Common.GetAndWriteParamChangeLog(Tb_CameraViewWidth, "Camera View Width", global.systemParameter.CameraViewWidth);
                global.systemParameter.CameraViewHeight = Common.Common.GetAndWriteParamChangeLog(Tb_CameraViewHeight, "Camera View Height", global.systemParameter.CameraViewHeight);
                global.systemParameter.CameraReverseX = Common.Common.GetAndWriteParamChangeLog(Cb_Camera_ReverseX, "Camera_ReverseX", global.systemParameter.CameraReverseX);
                global.systemParameter.CameraReverseY = Common.Common.GetAndWriteParamChangeLog(Cb_Camera_ReverseY, "Camera_ReverseY", global.systemParameter.CameraReverseY);
            }
        }
        /// <summary>
        /// 保存环境设定
        /// </summary>
        private void SaveTabEnvironmental()
        {
            if (isInitTabEnvironmental)
            {
                global.leftParameter.WorkingHeight = Common.Common.GetAndWriteParamChangeLog(Tb_LeftWorkHeight, "", global.leftParameter.WorkingHeight);
                global.rightParameter.WorkingHeight = Common.Common.GetAndWriteParamChangeLog(Tb_RightWorkHeight, "", global.rightParameter.WorkingHeight);
                global.leftParameter.WorkingHeight2 = Common.Common.GetAndWriteParamChangeLog(Tb_LeftWorkHeight2, "", global.leftParameter.WorkingHeight2);
                global.rightParameter.WorkingHeight2 = Common.Common.GetAndWriteParamChangeLog(Tb_RightWorkHeight2, "", global.rightParameter.WorkingHeight2);
                if (global.systemParameter.spindlesType != SpindlesType.Saw)
                {
                    global.systemParameter.BaseCutterPos[0].X = Common.Common.GetAndWriteParamChangeLog(Tb_LeftCutterGroove1X, Lang.T("第一刀槽X位置[Left]"), global.systemParameter.BaseCutterPos[0].X);
                    global.systemParameter.BaseCutterPos[0].Y = Common.Common.GetAndWriteParamChangeLog(Tb_LeftCutterGroove1Y, Lang.T("第一刀槽Y位置[Left]"), global.systemParameter.BaseCutterPos[0].Y);
                    global.systemParameter.BaseCutterPos[10].X = Common.Common.GetAndWriteParamChangeLog(Tb_RightCutterGroove1X, Lang.T("第一刀槽X位置[Right]"), global.systemParameter.BaseCutterPos[10].X);
                    global.systemParameter.BaseCutterPos[10].Y = Common.Common.GetAndWriteParamChangeLog(Tb_RightCutterGroove1Y, Lang.T("第一刀槽Y位置[Right]"), global.systemParameter.BaseCutterPos[10].Y);
                    global.systemParameter.BaseCutterPos[1].X = Common.Common.GetAndWriteParamChangeLog(Tb_LeftCutterGroove2X, Lang.T("第二刀槽X位置[Left]"), global.systemParameter.BaseCutterPos[1].X);
                    global.systemParameter.BaseCutterPos[1].Y = Common.Common.GetAndWriteParamChangeLog(Tb_LeftCutterGroove2Y, Lang.T("第二刀槽Y位置[Left]"), global.systemParameter.BaseCutterPos[1].Y);
                    global.systemParameter.BaseCutterPos[11].X = Common.Common.GetAndWriteParamChangeLog(Tb_RightCutterGroove2X, Lang.T("第二刀槽X位置[Right]"), global.systemParameter.BaseCutterPos[11].X);
                    global.systemParameter.BaseCutterPos[11].Y = Common.Common.GetAndWriteParamChangeLog(Tb_RightCutterGroove2Y, Lang.T("第二刀槽Y位置[Right]"), global.systemParameter.BaseCutterPos[11].Y);
                    global.systemParameter.BaseCutterPos[2].X = Common.Common.GetAndWriteParamChangeLog(Tb_LeftCutterGroove3X, Lang.T("第三刀槽X位置[Left]"), global.systemParameter.BaseCutterPos[2].X);
                    global.systemParameter.BaseCutterPos[2].Y = Common.Common.GetAndWriteParamChangeLog(Tb_LeftCutterGroove3Y, Lang.T("第三刀槽Y位置[Left]"), global.systemParameter.BaseCutterPos[2].Y);
                    global.systemParameter.BaseCutterPos[12].X = Common.Common.GetAndWriteParamChangeLog(Tb_RightCutterGroove3X, Lang.T("第三刀槽X位置[Right]"), global.systemParameter.BaseCutterPos[12].X);
                    global.systemParameter.BaseCutterPos[12].Y = Common.Common.GetAndWriteParamChangeLog(Tb_RightCutterGroove3Y, Lang.T("第三刀槽Y位置[Right]"), global.systemParameter.BaseCutterPos[12].Y);
                    global.systemParameter.BaseCutterPos[3].X = Common.Common.GetAndWriteParamChangeLog(Tb_LeftCutterGroove4X, Lang.T("第四刀槽X位置[Left]"), global.systemParameter.BaseCutterPos[3].X);
                    global.systemParameter.BaseCutterPos[3].Y = Common.Common.GetAndWriteParamChangeLog(Tb_LeftCutterGroove4Y, Lang.T("第四刀槽Y位置[Left]"), global.systemParameter.BaseCutterPos[3].Y);
                    global.systemParameter.BaseCutterPos[13].X = Common.Common.GetAndWriteParamChangeLog(Tb_RightCutterGroove4X, Lang.T("第四刀槽X位置[Right]"), global.systemParameter.BaseCutterPos[13].X);
                    global.systemParameter.BaseCutterPos[13].Y = Common.Common.GetAndWriteParamChangeLog(Tb_RightCutterGroove4Y, Lang.T("第四刀槽Y位置[Right]"), global.systemParameter.BaseCutterPos[13].Y);
                    global.systemParameter.BaseCutterPos[4].X = Common.Common.GetAndWriteParamChangeLog(Tb_LeftCutterGroove5X, Lang.T("第五刀槽X位置[Left]"), global.systemParameter.BaseCutterPos[4].X);
                    global.systemParameter.BaseCutterPos[4].Y = Common.Common.GetAndWriteParamChangeLog(Tb_LeftCutterGroove5Y, Lang.T("第五刀槽Y位置[Left]"), global.systemParameter.BaseCutterPos[4].Y);
                    global.systemParameter.BaseCutterPos[14].X = Common.Common.GetAndWriteParamChangeLog(Tb_RightCutterGroove5X, Lang.T("第五刀槽X位置[Right]"), global.systemParameter.BaseCutterPos[14].X);
                    global.systemParameter.BaseCutterPos[14].Y = Common.Common.GetAndWriteParamChangeLog(Tb_RightCutterGroove5Y, Lang.T("第五刀槽Y位置[Right]"), global.systemParameter.BaseCutterPos[14].Y);
                    global.systemParameter.BaseCutterPos[5].X = Common.Common.GetAndWriteParamChangeLog(Tb_LeftCutterGroove6X, Lang.T("第六刀槽X位置[Left]"), global.systemParameter.BaseCutterPos[5].X);
                    global.systemParameter.BaseCutterPos[5].Y = Common.Common.GetAndWriteParamChangeLog(Tb_LeftCutterGroove6Y, Lang.T("第六刀槽Y位置[Left]"), global.systemParameter.BaseCutterPos[5].Y);
                    global.systemParameter.BaseCutterPos[15].X = Common.Common.GetAndWriteParamChangeLog(Tb_RightCutterGroove6X, Lang.T("第六刀槽X位置[Right]"), global.systemParameter.BaseCutterPos[15].X);
                    global.systemParameter.BaseCutterPos[15].Y = Common.Common.GetAndWriteParamChangeLog(Tb_RightCutterGroove6Y, Lang.T("第六刀槽Y位置[Right]"), global.systemParameter.BaseCutterPos[15].Y);

                    global.systemParameter.CutterBladeLength_0_5 = Common.Common.GetAndWriteParamChangeLog(Tb_BladeLength_0_5, Lang.T("铣刀刃长(0.5mm)"), global.systemParameter.CutterBladeLength_0_5);
                    global.systemParameter.CutterBladeLength_0_8 = Common.Common.GetAndWriteParamChangeLog(Tb_BladeLength_0_8, Lang.T("铣刀刃长(0.8mm)"), global.systemParameter.CutterBladeLength_0_8);
                    global.systemParameter.CutterBladeLength_1_0 = Common.Common.GetAndWriteParamChangeLog(Tb_BladeLength_1_0, Lang.T("铣刀刃长(1.0mm)"), global.systemParameter.CutterBladeLength_1_0);
                    global.systemParameter.CutterBladeLength_1_2 = Common.Common.GetAndWriteParamChangeLog(Tb_BladeLength_1_2, Lang.T("铣刀刃长(1.2mm)"), global.systemParameter.CutterBladeLength_1_2);
                    global.systemParameter.CutterBladeLength_1_5 = Common.Common.GetAndWriteParamChangeLog(Tb_BladeLength_1_5, Lang.T("铣刀刃长(1.5mm)"), global.systemParameter.CutterBladeLength_1_5);
                    global.systemParameter.CutterBladeLength_1_6 = Common.Common.GetAndWriteParamChangeLog(Tb_BladeLength_1_6, Lang.T("铣刀刃长(1.6mm)"), global.systemParameter.CutterBladeLength_1_6);
                    global.systemParameter.CutterBladeLength_1_8 = Common.Common.GetAndWriteParamChangeLog(Tb_BladeLength_1_8, Lang.T("铣刀刃长(1.8mm)"), global.systemParameter.CutterBladeLength_1_8);
                    global.systemParameter.CutterBladeLength_2_0 = Common.Common.GetAndWriteParamChangeLog(Tb_BladeLength_2_0, Lang.T("铣刀刃长(2.0mm)"), global.systemParameter.CutterBladeLength_2_0);
                    global.systemParameter.CutterBladeLength_2_5 = Common.Common.GetAndWriteParamChangeLog(Tb_BladeLength_2_5, Lang.T("铣刀刃长(2.5mm)"), global.systemParameter.CutterBladeLength_2_5);

                }
            }
        }

        /// <summary>
        /// 保存工作设定
        /// </summary>
        private void SaveTabWork()
        {
            if (isInitTabWork)
            {
                global.systemParameter.CutterTotalNum = Common.Common.GetAndWriteParamChangeLog(Tb_CutterTotalNum, Lang.T("刀具库存数量"), global.systemParameter.CutterTotalNum);
                global.systemParameter.platCutterNum = Common.Common.GetAndWriteParamChangeLog(Tb_platCutterNum, Lang.T("单平台刀具数量"), global.systemParameter.platCutterNum);
                global.systemParameter.SpLowTime = Common.Common.GetAndWriteParamChangeLog(Tb_SpLowTime, Lang.T("主轴怠速时间(s)"), global.systemParameter.SpLowTime);
                global.systemParameter.TestMode = Common.Common.GetAndWriteParamChangeLog(Cb_TestMode, Lang.T("测试模式"), global.systemParameter.TestMode);
                MainWindow.mainWindow.ShowTestModeInfo(global.systemParameter.TestMode);


                global.systemParameter.LeftPlungeCutSpeed = Common.Common.GetAndWriteParamChangeLog(Tb_LeftPlungeCutSpeed, Lang.T("左慢下刀速度"), global.systemParameter.LeftPlungeCutSpeed);
                global.systemParameter.RightPlungeCutSpeed = Common.Common.GetAndWriteParamChangeLog(Tb_RightPlungeCutSpeed, Lang.T("右慢下刀速度"), global.systemParameter.RightPlungeCutSpeed);
                global.systemParameter.LeftBackCutSpeed = Common.Common.GetAndWriteParamChangeLog(Tb_LeftBackCutSpeed, Lang.T("左缓收刀速度"), global.systemParameter.LeftBackCutSpeed);
                global.systemParameter.RightBackCutSpeed = Common.Common.GetAndWriteParamChangeLog(Tb_RightBackCutSpeed, Lang.T("右缓收刀速度"), global.systemParameter.RightBackCutSpeed);

                int i_switchValue = (Rb_ForceToolChange.IsChecked ?? false) ? 1 : 2;
                if (global.systemParameter.ToolChangeIndicate != i_switchValue)
                {
                    Common.Common.WriteMessage(true, ThisFile, "Btn_Ok_Click", (int)SystemErr.Err_None, Lang.T("-->是否强制自动换刀:") + global.systemParameter.ToolChangeIndicate.ToString() + i_switchValue.ToString());
                    global.systemParameter.ToolChangeIndicate = i_switchValue;
                }

                i_switchValue = (Rb_AutoToolChange.IsChecked ?? false) ? 1 : 2;
                if (global.systemParameter.ToolChangeMode != i_switchValue)
                {
                    Common.Common.WriteMessage(true, ThisFile, "Btn_Ok_Click", (int)SystemErr.Err_None, Lang.T("-->是否自动换刀:") + global.systemParameter.ToolChangeMode.ToString() + "->" + i_switchValue.ToString());
                    global.systemParameter.ToolChangeMode = i_switchValue;
                }
                global.systemParameter.DeepenDistance = Common.Common.GetAndWriteParamChangeLog(Tb_DeepenDistance, Lang.T("加深间距"), global.systemParameter.DeepenDistance);
                global.systemParameter.DoorTestClose = Common.Common.GetAndWriteParamChangeLog(Cb_DoorTestClose, Lang.T("安全门检知关闭"), global.systemParameter.DoorTestClose);
                global.systemParameter.LightTestClose = Common.Common.GetAndWriteParamChangeLog(Cb_LightTestClose, Lang.T("安全光栅检知关闭"), global.systemParameter.LightTestClose);
                global.systemParameter.SinglePlatMode = Common.Common.GetAndWriteParamChangeLog(Cb_SinglePlatMode, Lang.T("二合一平台模式"), global.systemParameter.SinglePlatMode);
                global.systemParameter.ManualMode = Common.Common.GetAndWriteParamChangeLog(Cb_ManualMode, Lang.T("手动模式"), global.systemParameter.ManualMode);
                MainWindow.mainWindow.Label_OffLine.Content = global.systemParameter.ManualMode ? Lang.T("离线") : Lang.T("在线");
                global.systemParameter.BrokenCheck = Common.Common.GetAndWriteParamChangeLog(Cb_BrokenCheck, Lang.T("断刀检测"), global.systemParameter.BrokenCheck);
                global.systemParameter.DiameterCheck = Common.Common.GetAndWriteParamChangeLog(Cb_DiameterCheck, Lang.T("直径检测"), global.systemParameter.DiameterCheck);
                global.systemParameter.DropKnife = Common.Common.GetAndWriteParamChangeLog(Cb_DropKnife, Lang.T("屏蔽丢刀"), global.systemParameter.DropKnife);
                global.systemParameter.ReturnDst = Common.Common.GetAndWriteParamChangeLog(Tb_ReturnDst, Lang.T("回刀距离"), global.systemParameter.ReturnDst);
                global.systemParameter.SlowDownDistance = Common.Common.GetAndWriteParamChangeLog(Tb_SlowDownDistance, Lang.T("慢下刀距离"), global.systemParameter.SlowDownDistance);
                global.systemParameter.CoverPlate = Common.Common.GetAndWriteParamChangeLog(Cb_CoverPlate, Lang.T("压板功能"), global.systemParameter.CoverPlate);
                global.systemParameter.EnableLeftPlatform = Common.Common.GetAndWriteParamChangeLog(Cb_EnableLeftPlatform, Lang.T("屏蔽左平台"), global.systemParameter.EnableLeftPlatform);
                global.systemParameter.EnableRightPlatform = Common.Common.GetAndWriteParamChangeLog(Cb_EnableRightPlatform, Lang.T("屏蔽右平台"), global.systemParameter.EnableRightPlatform);
                global.systemParameter.SpindleStandbyTime = Common.Common.GetAndWriteParamChangeLog(Tb_SpindleStandbyTime, Lang.T("主轴待机停转时间(m)"), global.systemParameter.SpindleStandbyTime);
                global.systemParameter.SpindleMaintenanceTime = Common.Common.GetAndWriteParamChangeLog(Tb_SpindleMaintenanceTime, Lang.T("主轴保养时间(H)"), global.systemParameter.SpindleMaintenanceTime);

                global.systemParameter.DustStandbyDelay = Common.Common.GetAndWriteParamChangeLog(Tb_DustStandbyDelay, Lang.T("集尘机待机时间(m)"), global.systemParameter.DustStandbyDelay);
                global.systemParameter.DustStartDelay = Common.Common.GetAndWriteParamChangeLog(Tb_DustStartDelay, Lang.T("集尘机延迟启动时间(m)"), global.systemParameter.DustStartDelay);
                global.systemParameter.DustStopDelay = Common.Common.GetAndWriteParamChangeLog(Tb_DustStopDelay, Lang.T("集尘机延迟停止时间(m)"), global.systemParameter.DustStopDelay);


            }
        }

        /// <summary>
        /// 保存软体设定
        /// </summary>
        private void SaveTabSoftware()
        {
            if (isInitSoftware)
            {
                global.systemParameter.ResolutionX = Common.Common.GetAndWriteParamChangeLog(Tb_ResolutionX, Lang.T("相机X分辨率"), global.systemParameter.ResolutionX);
                global.systemParameter.ResolutionY = Common.Common.GetAndWriteParamChangeLog(Tb_ResolutionY, Lang.T("相机Y分辨率"), global.systemParameter.ResolutionY);
                global.systemParameter.ResolutionX2 = Common.Common.GetAndWriteParamChangeLog(Tb_ResolutionX2, Lang.T("相机2X分辨率"), global.systemParameter.ResolutionX2);
                global.systemParameter.ResolutionY2 = Common.Common.GetAndWriteParamChangeLog(Tb_ResolutionY2, Lang.T("相机2Y分辨率"), global.systemParameter.ResolutionY2);
                global.systemParameter.deviationXY.X = Common.Common.GetAndWriteParamChangeLog(Tb_DeviationX, Lang.T("相机偏离值X"), global.systemParameter.deviationXY.X);
                global.systemParameter.deviationXY.Y = Common.Common.GetAndWriteParamChangeLog(Tb_DeviationY, Lang.T("相机偏离值Y"), global.systemParameter.deviationXY.Y);
                global.systemParameter.deviationXY2.X = Common.Common.GetAndWriteParamChangeLog(Tb_DeviationX2, Lang.T("相机偏离值X"), global.systemParameter.deviationXY2.X);
                global.systemParameter.deviationXY2.Y = Common.Common.GetAndWriteParamChangeLog(Tb_DeviationY2, Lang.T("相机偏离值Y"), global.systemParameter.deviationXY2.Y);

                global.systemParameter.deviationXYR.X = Common.Common.GetAndWriteParamChangeLog(Tb_DeviationXR, Lang.T("相机偏离值XR"), global.systemParameter.deviationXYR.X);
                global.systemParameter.deviationXYR.Y = Common.Common.GetAndWriteParamChangeLog(Tb_DeviationYR, Lang.T("相机偏离值YR"), global.systemParameter.deviationXYR.Y);
                global.systemParameter.deviationXYN.X = Common.Common.GetAndWriteParamChangeLog(Tb_DeviationXN, Lang.T("相机偏离值XN"), global.systemParameter.deviationXYN.X);
                global.systemParameter.deviationXYN.Y = Common.Common.GetAndWriteParamChangeLog(Tb_DeviationYN, Lang.T("相机偏离值YN"), global.systemParameter.deviationXYN.Y);

                global.systemParameter.MarkDeviationUpperLimit = Common.Common.GetAndWriteParamChangeLog(Tb_MarkDeviationUpperLimit, Lang.T("Mark点偏差值上限"), global.systemParameter.MarkDeviationUpperLimit);
                global.systemParameter.BaskMarkStyle1 = Common.Common.GetAndWriteParamChangeLog(Cb_BasicMarkStyle, Lang.T("Mark点样式是否启用"), global.systemParameter.BaskMarkStyle1);
                global.systemParameter.LeftCutterDiameterCompensation = Common.Common.GetAndWriteParamChangeLog(Tb_LeftCutterDiameterCompensation, Lang.T("左刀径测量补偿值"), global.systemParameter.LeftCutterDiameterCompensation);
                global.systemParameter.RightCutterDiameterCompensation = Common.Common.GetAndWriteParamChangeLog(Tb_RightCutterDiameterCompensation, Lang.T("右刀径测量补偿值"), global.systemParameter.RightCutterDiameterCompensation);
                global.systemParameter.DefaultFocusPosition = Common.Common.GetAndWriteParamChangeLog(Tb_LeftDefaultFocusPosition, Lang.T("左平台相机默认焦点位置"), global.systemParameter.DefaultFocusPosition);
                global.systemParameter.RightDefaultFocusPosition = Common.Common.GetAndWriteParamChangeLog(Tb_RightDefaultFocusPosition, Lang.T("右平台相机默认焦点位置"), global.systemParameter.RightDefaultFocusPosition);
                global.systemParameter.MarkDelay = Common.Common.GetAndWriteParamChangeLog(Tb_MarkDelay, "Mark Delay", global.systemParameter.MarkDelay);
                global.systemParameter.FeedTrackWidthCompensate = Common.Common.GetAndWriteParamChangeLog(Tb_FeedTrackWidthCompensate, Lang.T("入料轨道宽度补偿值"), global.systemParameter.FeedTrackWidthCompensate);
                global.systemParameter.OutputTrackWidthCompensate = Common.Common.GetAndWriteParamChangeLog(Tb_OutputTrackWidthCompensate, Lang.T("出料轨道宽度补偿值"), global.systemParameter.OutputTrackWidthCompensate);
                global.systemParameter.CutterPosOffsetCheck = Common.Common.GetAndWriteParamChangeLog(Cb_CutterPosOffsetCheck, Lang.T("铣刀位置检测偏差值是否启用"), global.systemParameter.CutterPosOffsetCheck);
                global.systemParameter.AlignWithoutCorrect = Common.Common.GetAndWriteParamChangeLog(Cb_AlignWithoutCorrect, Lang.T("Mark点对位不修正"), global.systemParameter.AlignWithoutCorrect);
                global.systemParameter.FoolProof = Common.Common.GetAndWriteParamChangeLog(Cb_FoolProof, Lang.T("防呆MARK设定"), global.systemParameter.FoolProof);
                
                global.systemParameter.DebugLog = Common.Common.GetAndWriteParamChangeLog(Cb_DebugLog, "Debug Log", global.systemParameter.DebugLog);
                global.systemParameter.ScanOpenFile = Common.Common.GetAndWriteParamChangeLog(Scan_Open, "扫码开档", global.systemParameter.ScanOpenFile);
                global.systemParameter.CutterPosOffset = Common.Common.GetAndWriteParamChangeLog(Tb_CutterPosOffset, Lang.T("铣刀位置检测偏差值"), global.systemParameter.CutterPosOffset);

                global.systemParameter.ExtramanpModel = Common.Common.GetAndWriteParamChangeLog(Cb_EnableExtramanp, "Extramanp Model", global.systemParameter.ExtramanpModel);
                //20260625
                global.systemParameter.EnableFixUpDnCylinder = Common.Common.GetAndWriteParamChangeLog(Cb_EnableFixUpDnCylinder, "Enable FixUpDnCyl", global.systemParameter.EnableFixUpDnCylinder);

                global.systemParameter.AltimetryRetry = Common.Common.GetAndWriteParamChangeLog(Cb_AltimetryRetry, "Enable AltimetryRetry", global.systemParameter.AltimetryRetry);
                global.systemParameter.PlatAvoid = Common.Common.GetAndWriteParamChangeLog(Cb_PlatAvoid, "Enable PlatAvoid", global.systemParameter.PlatAvoid);
                
                global.systemParameter.EnableRingLightLeft = Common.Common.GetAndWriteParamChangeLog(Cb_EnableRingLightLeft, "EnableRingLightLeft", global.systemParameter.EnableRingLightLeft);
                global.systemParameter.EnableCoaxialLightLeft = Common.Common.GetAndWriteParamChangeLog(Cb_EnableCoaxialLightLeft, "EnableCoaxialLightLeft", global.systemParameter.EnableCoaxialLightLeft);
                global.systemParameter.EnableRingLightRight = Common.Common.GetAndWriteParamChangeLog(Cb_EnableRingLightRight, "EnableRingLightRight", global.systemParameter.EnableRingLightRight);
                global.systemParameter.EnableCoaxialLightRight = Common.Common.GetAndWriteParamChangeLog(Cb_EnableCoaxialLightRight, "EnableCoaxialLightRight", global.systemParameter.EnableCoaxialLightRight);

                global.systemParameter.ScanCCDOffsetX = Common.Common.GetAndWriteParamChangeLog(Tb_ScanCCDOffsetX, Lang.T("坐标CCD中心点与条码X轴偏差值"), global.systemParameter.ScanCCDOffsetX);
                global.systemParameter.ScanCCDOffsetY = Common.Common.GetAndWriteParamChangeLog(Tb_ScanCCDOffsetY, Lang.T("坐标CCD中心点与条码Y轴偏差值"), global.systemParameter.ScanCCDOffsetY);


                global.systemParameter.AltimetryCheck = Common.Common.GetAndWriteParamChangeLog(Cb_PCBBoardLaserAltimetryOffsetCheck, Lang.T("镭射测高"), global.systemParameter.AltimetryCheck);
                global.systemParameter.PcbLaserMeaHeightDevVal = Common.Common.GetAndWriteParamChangeLog(Tb_PCBBoardLaserAltimetryOffset, Lang.T("板镭射测高偏差值"), global.systemParameter.PcbLaserMeaHeightDevVal);
                global.systemParameter.PlatLaserMeaHeightDevVal = Common.Common.GetAndWriteParamChangeLog(Tb_PlatenLaserAltimetryOffset, Lang.T("压板镭射测高偏差值"), global.systemParameter.PlatLaserMeaHeightDevVal);
                global.systemParameter.PlatLasertDevVal = Common.Common.GetAndWriteParamChangeLog(Tb_ProductExistLasertAltimetryOffset, Lang.T("产品有无测高偏差值"), global.systemParameter.PlatLasertDevVal);

                global.systemParameter.MeaHtCCDOffsetX = Common.Common.GetAndWriteParamChangeLog(Tb_CCDDeviationX, Lang.T("中心点镭射偏差值X"), global.systemParameter.MeaHtCCDOffsetX);
                global.systemParameter.MeaHtCCDOffsetY = Common.Common.GetAndWriteParamChangeLog(Tb_CCDDeviationY, Lang.T("中心点镭射偏差值Y"), global.systemParameter.MeaHtCCDOffsetY);
                global.systemParameter.MeaHtCCDOffsetX2 = Common.Common.GetAndWriteParamChangeLog(Tb_CCDDeviationX2, Lang.T("中心点镭射偏差值X"), global.systemParameter.MeaHtCCDOffsetX2);
                global.systemParameter.MeaHtCCDOffsetY2 = Common.Common.GetAndWriteParamChangeLog(Tb_CCDDeviationY2, Lang.T("中心点镭射偏差值Y"), global.systemParameter.MeaHtCCDOffsetY2);

                global.systemParameter.LaserLocationMZ = Common.Common.GetAndWriteParamChangeLog(RB_M, Lang.T("镭射安装位置"), global.systemParameter.LaserLocationMZ);
                global.systemParameter.LaserLocationZ = Common.Common.GetAndWriteParamChangeLog(RB_Z, Lang.T("镭射安装位置"), global.systemParameter.LaserLocationZ);
                global.systemParameter.LaserType = Common.Common.GetAndWriteParamChangeLog(Cb_LaserType, Lang.T("激光读取方式"), global.systemParameter.LaserType);

                global.systemParameter.SawDistance = Common.Common.GetAndWriteParamChangeLog(Tb_SawDistance, Lang.T("锯片到R轴旋转中心距离"), global.systemParameter.SawDistance);
                global.systemParameter.LRConsistency = Common.Common.GetAndWriteParamChangeLog(Cb_LRConsistency, Lang.T("档案一致性管控"), global.systemParameter.LRConsistency);
                global.systemParameter.PlatOffsetX = Common.Common.GetAndWriteParamChangeLog(Tb_PlatOffsetX, Lang.T("左右平台差异补偿值X"), global.systemParameter.PlatOffsetX);
                global.systemParameter.PlatOffsetY = Common.Common.GetAndWriteParamChangeLog(Tb_PlatOffsetY, Lang.T("左右平台差异补偿值Y"), global.systemParameter.PlatOffsetY);
                global.systemParameter.ManualCalMark = Common.Common.GetAndWriteParamChangeLog(Cb_ManualCalMark, Lang.T("手动校正mark"), global.systemParameter.ManualCalMark);
                global.systemParameter.IgnoreMark = Common.Common.GetAndWriteParamChangeLog(Cb_IgnoreMark, Lang.T("取消MARK点校正"), global.systemParameter.IgnoreMark);
                global.systemParameter.bSawSpinCloseMainAxis = Common.Common.GetAndWriteParamChangeLog(Cb_IgnoreMainAxis, Lang.T("取消关闭主轴"), global.systemParameter.bSawSpinCloseMainAxis);
                global.systemParameter.EnableIonWind = Common.Common.GetAndWriteParamChangeLog(Cb_EnableIonWind, Lang.T("是否启用离子风"), global.systemParameter.EnableIonWind);
                global.systemParameter.EnableVacuumPump = Common.Common.GetAndWriteParamChangeLog(Cb_EnableVacuumPump, Lang.T("是否启用真空泵"), global.systemParameter.EnableVacuumPump);
                global.systemParameter.EnablePermission = Common.Common.GetAndWriteParamChangeLog(Cb_Permission, Lang.T("启用权限监控"), global.systemParameter.EnablePermission);
                global.systemParameter.PermissionTimeOut = Common.Common.GetAndWriteParamChangeLog(Tb_PermissionTimeOut, Lang.T("权限超时"), global.systemParameter.PermissionTimeOut);
                global.systemParameter.SpindleStartTimeOut = Common.Common.GetAndWriteParamChangeLog(Tb_SpindleStartTimeOut, Lang.T("主轴启动等待"), global.systemParameter.SpindleStartTimeOut);
                global.systemParameter.AluminumSpindle = Common.Common.GetAndWriteParamChangeLog(Cb_AluminumSpindle, Lang.T("铝基板主轴"), global.systemParameter.AluminumSpindle);
                global.systemParameter.MarkRetry = Common.Common.GetAndWriteParamChangeLog(Cb_MarkRetry, Lang.T("MARK点失败重试"), global.systemParameter.MarkRetry);
                global.systemParameter.DustRetry = Common.Common.GetAndWriteParamChangeLog(Cb_DustClean, Lang.T("集尘定时清理"), global.systemParameter.DustRetry); 
                global.systemParameter.WaseRetry = Common.Common.GetAndWriteParamChangeLog(Cb_WaseClean, Lang.T("废料定时清理"), global.systemParameter.WaseRetry); 
                global.systemParameter.MarkRetryManual = Common.Common.GetAndWriteParamChangeLog(Cb_MarkRetryManual, Lang.T("Mark失败人工调整后复测"), global.systemParameter.MarkRetryManual);

                global.systemParameter.CutCheck = Common.Common.GetAndWriteParamChangeLog(Cb_CutCheck, "切割检测", global.systemParameter.CutCheck);
                global.systemParameter.CutUpperLimit = Common.Common.GetAndWriteParamChangeLog(Tb_CutUpper, "切割正向误差", global.systemParameter.CutUpperLimit);
                global.systemParameter.CutLowerLimit = Common.Common.GetAndWriteParamChangeLog(Tb_CutDown, "切割负向误差", global.systemParameter.CutLowerLimit);
                global.systemParameter.CutAngleLimit = Common.Common.GetAndWriteParamChangeLog(Tb_CutAngle, "切割角度误差", global.systemParameter.CutAngleLimit);

                //扫码
                global.systemParameter.ScanCodeType = (ScannerType)Enum.Parse(typeof(ScannerType), Cb_ScanCodeType.SelectedItem.ToString(), false);
                global.systemParameter.SubstrateScan = Common.Common.GetAndWriteParamChangeLog(Cb_Substrate, Lang.T("基板履历读码"), global.systemParameter.SubstrateScan);
                global.systemParameter.TrackScan = Common.Common.GetAndWriteParamChangeLog(Cb_Track, Lang.T("轨道履历读码"), global.systemParameter.TrackScan);
                global.systemParameter.TransferScan = Common.Common.GetAndWriteParamChangeLog(Cb_Transfer, Lang.T("移载条码机"), global.systemParameter.TransferScan);
                global.systemParameter.TransferTrayScan = Common.Common.GetAndWriteParamChangeLog(Cb_TransferTray, Lang.T("移载条码机(扫Tray)"), global.systemParameter.TransferTrayScan);
                global.systemParameter.TimeOutScan = Common.Common.GetAndWriteParamChangeLog(Tb_ScanTimeOut, Lang.T("读码超时"), global.systemParameter.TimeOutScan);
                global.systemParameter.ScanCom = Common.Common.GetAndWriteParamChangeLog(Cb_ScanCom, Lang.T("扫码枪COM口编号"), global.systemParameter.ScanCom);
                global.systemParameter.ScanCom2 = Common.Common.GetAndWriteParamChangeLog(Cb_ScanCom2, Lang.T("扫码枪COM口编号"), global.systemParameter.ScanCom2);
                global.systemParameter.LaserCom = Common.Common.GetAndWriteParamChangeLog(Cb_Laser1Com, Lang.T("激光传感器1"), global.systemParameter.ScanCom);
                global.systemParameter.LaserCom2 = Common.Common.GetAndWriteParamChangeLog(Cb_Laser2Com, Lang.T("激光传感器2"), global.systemParameter.ScanCom2);

                global.systemParameter.KeyenceScan = Common.Common.GetAndWriteParamChangeLog(Cb_Scan, "Scan Gun", global.systemParameter.KeyenceScan);
                global.systemParameter.CCDScan = Common.Common.GetAndWriteParamChangeLog(Cb_CCD, "CCD", global.systemParameter.CCDScan);
                global.systemParameter.Scan_Con_Com = Common.Common.GetAndWriteParamChangeLog(Cb_Com, "Com_Connect", global.systemParameter.Scan_Con_Com);
                global.systemParameter.Scan_Con_IP = Common.Common.GetAndWriteParamChangeLog(Cb_IP, "IP_Connect", global.systemParameter.Scan_Con_IP);
                global.systemParameter.Laser_Con_Com = Common.Common.GetAndWriteParamChangeLog(Cb_LaserCom, "LaserCom_Connect", global.systemParameter.Laser_Con_Com);
                global.systemParameter.Laser_Con_IP = Common.Common.GetAndWriteParamChangeLog(Cb_laserIP, "LaserIP_Connect", global.systemParameter.Laser_Con_IP);

                global.systemParameter.ScanIP = Common.Common.GetAndWriteParamChangeLog(Tb_IP, "Scan IP", global.systemParameter.ScanIP);
                global.systemParameter.ScanIP2 = Common.Common.GetAndWriteParamChangeLog(Tb_IP2, "Scan IP", global.systemParameter.ScanIP2);
                // global.scanner = ScannerFactory.CreateInstance(global.systemParameter.ScanCodeType);
                if (global.systemParameter.Scan_Con_IP)
                {
                    if (!global.scanner.IsOpen)
                    {
                        global.scanner.UpdateParameter(global.systemParameter.ScanIP);
                    }
                    if ((bool)Cb_DoubleSpindle.IsChecked)
                    {
                        if (!global.scanner2.IsOpen)
                        {
                            global.scanner2.UpdateParameter(global.systemParameter.ScanIP2);
                        }
                    }
                }
                else if (global.systemParameter.Scan_Con_Com)
                {
                    global.scanner.UpdateParameter(global.systemParameter.ScanCom);
                    if ((bool)Cb_DoubleSpindle.IsChecked)
                    {
                        global.scanner2.UpdateParameter(global.systemParameter.ScanCom2);
                    }
                }

                if (global.systemParameter.AltimetryCheck)
                {
                    if (!LaserAltimetry.InitLaser())
                        Common.Common.WriteMessage(false, ThisFile, "Load", (int)SystemErr.Err_Scanner_Init_Error, Lang.T("激光传感器初始化失败"));
                }
                global.systemParameter.mesDataCollectionInterval = Common.Common.GetAndWriteParamChangeLog(Tb_MesDataCollectionInterval, "Mes Data Collection Interval", global.systemParameter.mesDataCollectionInterval);

            }
        }

        /// <summary>
        /// 保存权限设定
        /// </summary>
        private void SaveTabPermission()
        {
            if (isInitTabPermission)
            {
                global.systemParameter.StartUsingFingerMode = Common.Common.GetAndWriteParamChangeLog(Cb_StartUsingFingerMode, Lang.T("指纹识别模式"), global.systemParameter.StartUsingFingerMode);
            }
        }

        /// <summary>
        /// 保存MES设定
        /// </summary>
        private void SaveMesSetting()
        {
            if (isInitMesSetting)
            {
                IMes mes = MesFactory.CreateInstance(MesProjectType.CONTI_CHANGCHUN_TCPSOCKET);
            }
        }


        /// <summary>
        /// 保存切割X1轴
        /// </summary>
        private void SaveTabX1()
        {
            if (isInittabMaintenance)
            {
                global.systemParameter.Units_X = Common.Common.GetAndWriteParamChangeLog(Tbx_Units_X, Lang.T("X轴脉冲当量"), global.systemParameter.Units_X);
                global.systemParameter.Lspeed_X = Common.Common.GetAndWriteParamChangeLog(Tbx_Lspeed_X, Lang.T("X轴起始速度"), global.systemParameter.Lspeed_X);
                global.systemParameter.Speed_X = Common.Common.GetAndWriteParamChangeLog(Tbx_Speed_X, Lang.T("X轴运行速度"), global.systemParameter.Speed_X);
                global.systemParameter.ManualSpeed_X = Common.Common.GetAndWriteParamChangeLog(Tbx_ManualSpeed_X, Lang.T("X轴手动速度"), global.systemParameter.ManualSpeed_X);
                global.systemParameter.Accel_X = Common.Common.GetAndWriteParamChangeLog(Tbx_Accel_X, Lang.T("X轴加速度"), global.systemParameter.Accel_X);
                global.systemParameter.Decel_X = Common.Common.GetAndWriteParamChangeLog(Tbx_Decel_X, Lang.T("X轴减速度"), global.systemParameter.Decel_X);
                global.systemParameter.Sramp_X = Common.Common.GetAndWriteParamChangeLog(Tbx_Sramp_X, Lang.T("X轴S曲线速度"), global.systemParameter.Sramp_X);
                global.systemParameter.Step_X = Common.Common.GetAndWriteParamChangeLog(Tbx_Step_X, Lang.T("X轴寸动距离"), global.systemParameter.Step_X);

                global.systemParameter.UnitsH_X = Common.Common.GetAndWriteParamChangeLog(Tbx_UnitsH_X, Lang.T("X轴复归脉冲当量"), global.systemParameter.UnitsH_X);
                global.systemParameter.LspeedH_X = Common.Common.GetAndWriteParamChangeLog(Tbx_LspeedH_X, Lang.T("X轴复归起始速度"), global.systemParameter.LspeedH_X);
                global.systemParameter.SpeedH_X = Common.Common.GetAndWriteParamChangeLog(Tbx_SpeedH_X, Lang.T("X轴复归运行速度"), global.systemParameter.SpeedH_X);
                global.systemParameter.AccelH_X = Common.Common.GetAndWriteParamChangeLog(Tbx_AccelH_X, Lang.T("X轴复归加速度"), global.systemParameter.AccelH_X);
                global.systemParameter.DecelH_X = Common.Common.GetAndWriteParamChangeLog(Tbx_DecelH_X, Lang.T("X轴复归减速度"), global.systemParameter.DecelH_X);
                global.systemParameter.CreepH_X = Common.Common.GetAndWriteParamChangeLog(Tbx_CreepH_X, Lang.T("X轴复归爬行速度"), global.systemParameter.CreepH_X);
                global.systemParameter.FsLimit_X = Common.Common.GetAndWriteParamChangeLog(Tbx_FsLimit_X, Lang.T("X轴的正相软限位"), global.systemParameter.FsLimit_X);
                global.systemParameter.RsLimit_X = Common.Common.GetAndWriteParamChangeLog(Tbx_RsLimit_X, Lang.T("X轴的负相软限位"), global.systemParameter.RsLimit_X);

                global.systemParameter.ChangeLocationX = Common.Common.GetAndWriteParamChangeLog(Tbx_ChangeLocationX, Lang.T("X1轴换刀位置"), global.systemParameter.ChangeLocationX);
                global.systemParameter.SafeLocationX = Common.Common.GetAndWriteParamChangeLog(Tbx_SafeLocationX, Lang.T("X轴安全位"), global.systemParameter.SafeLocationX);
                global.systemParameter.LeftCutterDiscardPosX = Common.Common.GetAndWriteParamChangeLog(Tbx_LeftCutterDiscardPosX, Lang.T("左铣刀丢弃X位置"), global.systemParameter.LeftCutterDiscardPosX);
                global.systemParameter.RightCutterDiscardPosX = Common.Common.GetAndWriteParamChangeLog(Tbx_RightCutterDiscardPosX, Lang.T("右铣刀丢弃X位置"), global.systemParameter.RightCutterDiscardPosX);
                global.systemParameter.RightDiameterTestPosX = Common.Common.GetAndWriteParamChangeLog(Tbx_RightDiameterTestPosX, Lang.T("右铣刀直径检测X1位置"), global.systemParameter.RightDiameterTestPosX);
                global.systemParameter.LeftDiameterTestPosX = Common.Common.GetAndWriteParamChangeLog(Tbx_LeftDiameterTestPosX, Lang.T("左铣刀直径检测X1位置"), global.systemParameter.LeftDiameterTestPosX);
                global.systemParameter.SafeAvoidanceX = Common.Common.GetAndWriteParamChangeLog(Tbx_SafeAvoidanceX1, Lang.T("避让位:"), global.systemParameter.SafeAvoidanceX);
            }
        }

        /// <summary>
        /// 保存切割X2轴
        /// </summary>
        private void SaveTabX2()
        {
            if (isInittabMaintenance && global.systemIO.Axis.iAxisX2.Enable)
            {
                global.systemParameter.Units_X2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Units_X2, Lang.T("X2轴脉冲当量"), global.systemParameter.Units_X2);
                global.systemParameter.Lspeed_X2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Lspeed_X2, Lang.T("X2轴起始速度"), global.systemParameter.Lspeed_X2);
                global.systemParameter.Speed_X2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Speed_X2, Lang.T("X2轴运行速度"), global.systemParameter.Speed_X2);
                global.systemParameter.ManualSpeed_X2 = Common.Common.GetAndWriteParamChangeLog(Tbx_ManualSpeed_X2, Lang.T("X2轴手动速度"), global.systemParameter.ManualSpeed_X2);
                global.systemParameter.Accel_X2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Accel_X2, Lang.T("X2轴加速度"), global.systemParameter.Accel_X2);
                global.systemParameter.Decel_X2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Decel_X2, Lang.T("X2轴减速度"), global.systemParameter.Decel_X2);
                global.systemParameter.Sramp_X2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Sramp_X2, Lang.T("X2轴S曲线速度"), global.systemParameter.Sramp_X2);
                global.systemParameter.Step_X2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Step_X2, Lang.T("X2轴寸动距离"), global.systemParameter.Step_X2);

                global.systemParameter.UnitsH_X2 = Common.Common.GetAndWriteParamChangeLog(Tbx_UnitsH_X2, Lang.T("X2轴复归脉冲当量"), global.systemParameter.UnitsH_X2);
                global.systemParameter.LspeedH_X2 = Common.Common.GetAndWriteParamChangeLog(Tbx_LspeedH_X2, Lang.T("X2轴复归起始速度"), global.systemParameter.LspeedH_X2);
                global.systemParameter.SpeedH_X2 = Common.Common.GetAndWriteParamChangeLog(Tbx_SpeedH_X2, Lang.T("X2轴复归运行速度"), global.systemParameter.SpeedH_X2);
                global.systemParameter.AccelH_X2 = Common.Common.GetAndWriteParamChangeLog(Tbx_AccelH_X2, Lang.T("X2轴复归加速度"), global.systemParameter.AccelH_X2);
                global.systemParameter.DecelH_X2 = Common.Common.GetAndWriteParamChangeLog(Tbx_DecelH_X2, Lang.T("X2轴复归减速度"), global.systemParameter.DecelH_X2);
                global.systemParameter.CreepH_X2 = Common.Common.GetAndWriteParamChangeLog(Tbx_CreepH_X2, Lang.T("X2轴复归爬行速度"), global.systemParameter.CreepH_X2);
                global.systemParameter.FsLimit_X2 = Common.Common.GetAndWriteParamChangeLog(Tbx_FsLimit_X2, Lang.T("X2轴的正相软限位"), global.systemParameter.FsLimit_X2);
                global.systemParameter.RsLimit_X2 = Common.Common.GetAndWriteParamChangeLog(Tbx_RsLimit_X2, Lang.T("X2轴的负相软限位"), global.systemParameter.RsLimit_X2);

                global.systemParameter.SafeLocationX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_SafeLocationX2, Lang.T("X2轴安全位"), global.systemParameter.SafeLocationX2);
                global.systemParameter.LeftDiameterTestPosX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_LeftDiameterTestPosX2, Lang.T("左铣刀直径检测X2位置"), global.systemParameter.LeftDiameterTestPosX2);
                global.systemParameter.RightDiameterTestPosX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_RightDiameterTestPosX2, Lang.T("右铣刀直径检测X2位置"), global.systemParameter.RightDiameterTestPosX2);

                global.systemParameter.LeftCutterDiscardPosX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_LeftCutterDiscardPosX2, Lang.T("左平台铣刀丢弃位置："), global.systemParameter.LeftCutterDiscardPosX2);
                global.systemParameter.RightCutterDiscardPosX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_RightCutterDiscardPosX2, Lang.T("右平台铣刀丢弃位置："), global.systemParameter.RightCutterDiscardPosX2);
                global.systemParameter.SafeAvoidanceX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_SafeAvoidanceX2, Lang.T("避让位:"), global.systemParameter.SafeAvoidanceX2);

                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    global.systemParameter.ChangeLocationX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_ChangeLocationX2, Lang.T("X2轴换刀位置"), global.systemParameter.ChangeLocationX2);
                }
                else
                {
                    global.systemParameter.ChangeLocationX2 = global.systemParameter.ChangeLocationX;
                }
            }

        }

        /// <summary>
        /// 保存Y1轴
        /// </summary>
        private bool SaveTabY1()
        {
            if (isInittabMaintenance)
            {
                global.systemParameter.Units_Y1 = Common.Common.GetAndWriteParamChangeLog(Tbx_Units_Y1, Lang.T("Y1轴脉冲当量"), global.systemParameter.Units_Y1);
                global.systemParameter.Lspeed_Y1 = Common.Common.GetAndWriteParamChangeLog(Tbx_Lspeed_Y1, Lang.T("Y1轴起始速度"), global.systemParameter.Lspeed_Y1);
                global.systemParameter.Speed_Y1 = Common.Common.GetAndWriteParamChangeLog(Tbx_Speed_Y1, Lang.T("Y1轴运行速度"), global.systemParameter.Speed_Y1);
                global.systemParameter.ManualSpeed_Y1 = Common.Common.GetAndWriteParamChangeLog(Tbx_ManualSpeed_Y1, Lang.T("Y1轴手动速度"), global.systemParameter.ManualSpeed_Y1);
                global.systemParameter.Accel_Y1 = Common.Common.GetAndWriteParamChangeLog(Tbx_Accel_Y1, Lang.T("Y1轴加速度"), global.systemParameter.Accel_Y1);
                global.systemParameter.Decel_Y1 = Common.Common.GetAndWriteParamChangeLog(Tbx_Decel_Y1, Lang.T("Y1轴减速度"), global.systemParameter.Decel_Y1);
                global.systemParameter.Sramp_Y1 = Common.Common.GetAndWriteParamChangeLog(Tbx_Sramp_Y1, Lang.T("Y1轴S曲线速度"), global.systemParameter.Sramp_Y1);
                global.systemParameter.Step_Y1 = Common.Common.GetAndWriteParamChangeLog(Tbx_Step_Y1, Lang.T("Y1轴寸动距离"), global.systemParameter.Step_Y1);
                global.systemParameter.UnitsH_Y1 = Common.Common.GetAndWriteParamChangeLog(Tbx_UnitsH_Y1, Lang.T("Y1轴复归脉冲当量"), global.systemParameter.UnitsH_Y1);
                global.systemParameter.LspeedH_Y1 = Common.Common.GetAndWriteParamChangeLog(Tbx_LspeedH_Y1, Lang.T("Y1轴复归起始速度"), global.systemParameter.LspeedH_Y1);
                global.systemParameter.SpeedH_Y1 = Common.Common.GetAndWriteParamChangeLog(Tbx_SpeedH_Y1, Lang.T("Y1轴复归运行速度"), global.systemParameter.SpeedH_Y1);
                global.systemParameter.AccelH_Y1 = Common.Common.GetAndWriteParamChangeLog(Tbx_AccelH_Y1, Lang.T("Y1轴复归加速度"), global.systemParameter.AccelH_Y1);
                global.systemParameter.DecelH_Y1 = Common.Common.GetAndWriteParamChangeLog(Tbx_DecelH_Y1, Lang.T("Y1轴复归减速度"), global.systemParameter.DecelH_Y1);
                global.systemParameter.CreepH_Y1 = Common.Common.GetAndWriteParamChangeLog(Tbx_CreepH_Y1, Lang.T("Y1轴复归爬行速度"), global.systemParameter.CreepH_Y1);
                global.systemParameter.FsLimit_Y1 = Common.Common.GetAndWriteParamChangeLog(Tbx_FsLimit_Y1, Lang.T("Y1轴的正相软限位"), global.systemParameter.FsLimit_Y1);
                global.systemParameter.RsLimit_Y1 = Common.Common.GetAndWriteParamChangeLog(Tbx_RsLimit_Y1, Lang.T("Y1轴的负相软限位"), global.systemParameter.RsLimit_Y1);

                global.systemParameter.SafeLocationY1 = Common.Common.GetAndWriteParamChangeLog(Tbx_SafeLocationY1, Lang.T("Y1轴安全位"), global.systemParameter.SafeLocationY1);
                global.systemParameter.CutterDiscardPosY1 = Common.Common.GetAndWriteParamChangeLog(Tbx_CutterDiscardPosY1, Lang.T("左铣刀丢弃Y1位置"), global.systemParameter.CutterDiscardPosY1);
                global.systemParameter.DiameterTestStartPosY1 = Common.Common.GetAndWriteParamChangeLog(Tbx_DiameterTestStartPosY1, Lang.T("左铣刀直径检测Y1起始位置"), global.systemParameter.DiameterTestStartPosY1);
                global.systemParameter.DiameterTestEndPosY1 = Common.Common.GetAndWriteParamChangeLog(Tbx_DiameterTestEndPosY1, Lang.T("左铣刀直径检测Y1终止位置"), global.systemParameter.DiameterTestEndPosY1);

                global.systemParameter.LeftCoverSafePos = Common.Common.GetAndWriteParamChangeLog(Tbx_LeftCoverSafePos, Lang.T("Y1轴盖板打开安全位置"), global.systemParameter.LeftCoverSafePos);
                global.systemParameter.LeftCuttingPosition = Common.Common.GetAndWriteParamChangeLog(Tbx_LeftCuttingPosition, Lang.T("左平台切割位置"), global.systemParameter.LeftCuttingPosition);

                global.systemParameter.MaterialPlacePosY1 = Common.Common.GetAndWriteParamChangeLog(Tbx_MaterialPlacePosY1, Lang.T("置料位置:"), global.systemParameter.MaterialPlacePosY1);
                global.systemParameter.PickUpPosY1 = Common.Common.GetAndWriteParamChangeLog(Tbx_PickUpPosY1, Lang.T("取料位置:"), global.systemParameter.PickUpPosY1);
                if (CmbWasteCloseCover2.SelectedIndex == (int)CoverOperType.NONE)
                {
                    float switchValue = 0f, switchValue2 = 0f;
                    if (float.TryParse(Tbx_OnLineSafePosY1.Text, out switchValue) && float.TryParse(Tbx_LeftCoverSafePos.Text, out switchValue2))
                    {
                        if (switchValue> switchValue2)
                        {
                            MessageBox.Show(Lang.T("进出料设置-丢废板边盖板操作为无操作时，Y1轴在线运行安全位不能大于盖板打开安全位置"));
                            return false;
                        }
                        else
                        {
                            global.systemParameter.OnLineSafePosY1 = Common.Common.GetAndWriteParamChangeLog(Tbx_OnLineSafePosY1, Lang.T("在线运行安全位:"), global.systemParameter.OnLineSafePosY1);
                        }
                    }
                    else
                    {
                        MessageBox.Show(Lang.T("Y1轴在线运行安全位和盖板打开安全位置设置异常，请检查"));
                        return false;
                    }
                }
                else
                {
                    global.systemParameter.OnLineSafePosY1 = Common.Common.GetAndWriteParamChangeLog(Tbx_OnLineSafePosY1, Lang.T("在线运行安全位:"), global.systemParameter.OnLineSafePosY1);
                }
            }
            return true;
        }

        /// <summary>
        /// 保存Y2轴
        /// </summary>
        private bool SaveTabY2()
        {
            if (isInittabMaintenance && global.systemIO.Axis.iAxisY2.Enable)
            {
                global.systemParameter.Units_Y2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Units_Y2, Lang.T("Y2轴脉冲当量"), global.systemParameter.Units_Y2);
                global.systemParameter.Lspeed_Y2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Lspeed_Y2, Lang.T("Y2轴起始速度"), global.systemParameter.Lspeed_Y2);
                global.systemParameter.Speed_Y2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Speed_Y2, Lang.T("Y2轴运行速度"), global.systemParameter.Speed_Y2);
                global.systemParameter.ManualSpeed_Y2 = Common.Common.GetAndWriteParamChangeLog(Tbx_ManualSpeed_Y2, Lang.T("Y2轴手动速度"), global.systemParameter.ManualSpeed_Y2);
                global.systemParameter.Accel_Y2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Accel_Y2, Lang.T("Y2轴加速度"), global.systemParameter.Accel_Y2);
                global.systemParameter.Decel_Y2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Decel_Y2, Lang.T("Y2轴减速度"), global.systemParameter.Decel_Y2);
                global.systemParameter.Sramp_Y2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Sramp_Y2, Lang.T("Y2轴S曲线速度"), global.systemParameter.Sramp_Y2);

                global.systemParameter.Step_Y2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Step_Y2, Lang.T("Y2轴寸动距离"), global.systemParameter.Step_Y2);
                global.systemParameter.UnitsH_Y2 = Common.Common.GetAndWriteParamChangeLog(Tbx_UnitsH_Y2, Lang.T("Y2轴复归脉冲当量"), global.systemParameter.UnitsH_Y2);
                global.systemParameter.LspeedH_Y2 = Common.Common.GetAndWriteParamChangeLog(Tbx_LspeedH_Y2, Lang.T("Y2轴复归起始速度"), global.systemParameter.LspeedH_Y2);
                global.systemParameter.SpeedH_Y2 = Common.Common.GetAndWriteParamChangeLog(Tbx_SpeedH_Y2, Lang.T("Y2轴复归运行速度"), global.systemParameter.SpeedH_Y2);
                global.systemParameter.AccelH_Y2 = Common.Common.GetAndWriteParamChangeLog(Tbx_AccelH_Y2, Lang.T("Y2轴复归加速度"), global.systemParameter.AccelH_Y2);
                global.systemParameter.DecelH_Y2 = Common.Common.GetAndWriteParamChangeLog(Tbx_DecelH_Y2, Lang.T("Y2轴复归减速度"), global.systemParameter.DecelH_Y2);
                global.systemParameter.CreepH_Y2 = Common.Common.GetAndWriteParamChangeLog(Tbx_CreepH_Y2, Lang.T("Y2轴复归爬行速度"), global.systemParameter.CreepH_Y2);
                global.systemParameter.FsLimit_Y2 = Common.Common.GetAndWriteParamChangeLog(Tbx_FsLimit_Y2, Lang.T("Y2轴的正相软限位"), global.systemParameter.FsLimit_Y2);
                global.systemParameter.RsLimit_Y2 = Common.Common.GetAndWriteParamChangeLog(Tbx_RsLimit_Y2, Lang.T("Y2轴的负相软限位"), global.systemParameter.RsLimit_Y2);

                global.systemParameter.SafeLocationY2 = Common.Common.GetAndWriteParamChangeLog(Tbx_SafeLocationY2, Lang.T("Y2轴安全位"), global.systemParameter.SafeLocationY2);
                global.systemParameter.RightCuttingPosition = Common.Common.GetAndWriteParamChangeLog(Tbx_RightCuttingPosition, Lang.T("右平台切割位置"), global.systemParameter.RightCuttingPosition);
                global.systemParameter.DiameterTestStartPosY2 = Common.Common.GetAndWriteParamChangeLog(Tbx_DiameterTestStartPosY2, Lang.T("右铣刀直径检测Y2起始位置"), global.systemParameter.DiameterTestStartPosY2);
                global.systemParameter.DiameterTestEndPosY2 = Common.Common.GetAndWriteParamChangeLog(Tbx_DiameterTestEndPosY2, Lang.T("右铣刀直径检测Y2终止位置"), global.systemParameter.DiameterTestEndPosY2);

                global.systemParameter.CutterDiscardPosY2 = Common.Common.GetAndWriteParamChangeLog(Tbx_CutterDiscardPosY2, Lang.T("右铣刀丢弃Y2位置"), global.systemParameter.CutterDiscardPosY2);
                global.systemParameter.RightCoverSafePos = Common.Common.GetAndWriteParamChangeLog(Tbx_RightCoverSafePos, "Y2_COVER_OPEN_SAFE_POS", global.systemParameter.RightCoverSafePos);

                global.systemParameter.MaterialPlacePosY2 = Common.Common.GetAndWriteParamChangeLog(Tbx_MaterialPlacePosY2, "MaterialPlacePos", global.systemParameter.MaterialPlacePosY2);
                global.systemParameter.PickUpPosY2 = Common.Common.GetAndWriteParamChangeLog(Tbx_PickUpPosY2, "PickUpPos", global.systemParameter.PickUpPosY2);
                if (CmbWasteCloseCover2.SelectedIndex == (int)CoverOperType.NONE)
                {
                    float switchValue = 0f, switchValue2 = 0f;
                    if (float.TryParse(Tbx_OnLineSafePosY2.Text, out switchValue) && float.TryParse(Tbx_RightCoverSafePos.Text, out switchValue2))
                    {
                        if (switchValue > switchValue2)
                        {
                            MessageBox.Show(Lang.T("进出料设置-丢废板边盖板操作为无操作时，Y2轴在线运行安全位不能大于盖板打开安全位置"));
                            return false;
                        }
                        else
                        {
                            global.systemParameter.OnLineSafePosY2 = Common.Common.GetAndWriteParamChangeLog(Tbx_OnLineSafePosY2, Lang.T("在线运行安全位:"), global.systemParameter.OnLineSafePosY2);
                        }
                    }
                    else
                    {
                        MessageBox.Show(Lang.T("Y2轴在线运行安全位和盖板打开安全位置设置异常，请检查"));
                        return false;
                    }
                }
                else
                {
                    global.systemParameter.OnLineSafePosY2 = Common.Common.GetAndWriteParamChangeLog(Tbx_OnLineSafePosY2, Lang.T("在线运行安全位:"), global.systemParameter.OnLineSafePosY2);
                }
            }
            return true;
        }



        /// <summary>
        /// 保存Z轴
        /// </summary>
        private void SaveTabZ()
        {
            if (isInittabMaintenance)
            {
                global.systemParameter.Units_Z = Common.Common.GetAndWriteParamChangeLog(Tbx_Units_Z, Lang.T("Z轴脉冲当量"), global.systemParameter.Units_Z);
                global.systemParameter.Lspeed_Z = Common.Common.GetAndWriteParamChangeLog(Tbx_Lspeed_Z, Lang.T("Z轴起始速度"), global.systemParameter.Lspeed_Z);
                global.systemParameter.Speed_Z = Common.Common.GetAndWriteParamChangeLog(Tbx_Speed_Z, Lang.T("Z轴运行速度"), global.systemParameter.Speed_Z);
                global.systemParameter.ManualSpeed_Z = Common.Common.GetAndWriteParamChangeLog(Tbx_ManualSpeed_Z, Lang.T("Z轴手动速度"), global.systemParameter.ManualSpeed_Z);
                global.systemParameter.Accel_Z = Common.Common.GetAndWriteParamChangeLog(Tbx_Accel_Z, Lang.T("Z轴加速度"), global.systemParameter.Accel_Z);
                global.systemParameter.Decel_Z = Common.Common.GetAndWriteParamChangeLog(Tbx_Decel_Z, Lang.T("Z轴减速度"), global.systemParameter.Decel_Z);
                global.systemParameter.Sramp_Z = Common.Common.GetAndWriteParamChangeLog(Tbx_Sramp_Z, Lang.T("Z轴S曲线速度"), global.systemParameter.Sramp_Z);
                global.systemParameter.Step_Z = Common.Common.GetAndWriteParamChangeLog(Tbx_Step_Z, Lang.T("Z轴寸动距离"), global.systemParameter.Step_Z);

                global.systemParameter.UnitsH_Z = Common.Common.GetAndWriteParamChangeLog(Tbx_UnitsH_Z, Lang.T("Z轴复归脉冲当量"), global.systemParameter.UnitsH_Z);
                global.systemParameter.LspeedH_Z = Common.Common.GetAndWriteParamChangeLog(Tbx_LspeedH_Z, Lang.T("Z轴复归起始速度"), global.systemParameter.LspeedH_Z);
                global.systemParameter.SpeedH_Z = Common.Common.GetAndWriteParamChangeLog(Tbx_SpeedH_Z, Lang.T("Z轴复归运行速度"), global.systemParameter.SpeedH_Z);
                global.systemParameter.AccelH_Z = Common.Common.GetAndWriteParamChangeLog(Tbx_AccelH_Z, Lang.T("Z轴复归加速度"), global.systemParameter.AccelH_Z);
                global.systemParameter.DecelH_Z = Common.Common.GetAndWriteParamChangeLog(Tbx_DecelH_Z, Lang.T("Z轴复归减速度"), global.systemParameter.DecelH_Z);
                global.systemParameter.CreepH_Z = Common.Common.GetAndWriteParamChangeLog(Tbx_CreepH_Z, Lang.T("Z轴复归爬行速度"), global.systemParameter.CreepH_Z);
                global.systemParameter.FsLimit_Z = Common.Common.GetAndWriteParamChangeLog(Tbx_FsLimit_Z, Lang.T("Z轴的正相软限位"), global.systemParameter.FsLimit_Z);
                global.systemParameter.RsLimit_Z = Common.Common.GetAndWriteParamChangeLog(Tbx_RsLimit_Z, Lang.T("Z轴的负相软限位"), global.systemParameter.RsLimit_Z);

                global.systemParameter.DiameterTestPosZ = Common.Common.GetAndWriteParamChangeLog(Tbx_DiameterTestPosZ, Lang.T("铣刀直径检测Z轴位置"), global.systemParameter.DiameterTestPosZ);
                global.systemParameter.GraspingNeedlePosZ = Common.Common.GetAndWriteParamChangeLog(Tbx_GraspingNeedlePosZ, Lang.T("自动换刀抓取Z轴位置"), global.systemParameter.GraspingNeedlePosZ);
                global.systemParameter.CutterDiscardHeightZ = Common.Common.GetAndWriteParamChangeLog(Tbx_CutterDiscardHeightZ, Lang.T("铣刀丢弃Z轴高度"), global.systemParameter.CutterDiscardHeightZ);
                global.systemParameter.BrokenNeedleTestHeightZ = Common.Common.GetAndWriteParamChangeLog(Tbx_BrokenNeedleTestHeightZ, Lang.T("断针检查点Z轴高度"), global.systemParameter.BrokenNeedleTestHeightZ);
                global.systemParameter.CutterTestHeightZ = Common.Common.GetAndWriteParamChangeLog(Tbx_CutterTestHeightZ, Lang.T("检测铣刀点Z轴高度"), global.systemParameter.CutterTestHeightZ);
                global.systemParameter.SafeZ = Common.Common.GetAndWriteParamChangeLog(Tbx_SafeZ, Lang.T("Z轴安全位"), global.systemParameter.SafeZ);
                global.systemParameter.StandardCutterDiameterZ = GetStandardCutterDiameterFromCombo(Cb_StandardCutterDiameterZ, Lang.T("Z轴标准铣刀直径"), global.systemParameter.GetNormalizedStandardCutterDiameter(1));
            }
        }

        /// <summary>
        /// 保存Z2轴
        /// </summary>
        private void SaveTabZ2()
        {
            if (isInittabMaintenance && global.systemIO.Axis.iAxisZ2.Enable)
            {
                global.systemParameter.Units_Z2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Units_Z2, Lang.T("Z2轴脉冲当量"), global.systemParameter.Units_Z2);
                global.systemParameter.Lspeed_Z2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Lspeed_Z2, Lang.T("Z2轴起始速度"), global.systemParameter.Lspeed_Z2);
                global.systemParameter.Speed_Z2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Speed_Z2, Lang.T("Z2轴运行速度"), global.systemParameter.Speed_Z2);
                global.systemParameter.ManualSpeed_Z2 = Common.Common.GetAndWriteParamChangeLog(Tbx_ManualSpeed_Z2, Lang.T("Z2轴手动速度"), global.systemParameter.ManualSpeed_Z2);
                global.systemParameter.Accel_Z2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Accel_Z2, Lang.T("Z2轴加速度"), global.systemParameter.Accel_Z2);
                global.systemParameter.Decel_Z2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Decel_Z2, Lang.T("Z2轴减速度"), global.systemParameter.Decel_Z2);
                global.systemParameter.Sramp_Z2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Sramp_Z2, Lang.T("Z2轴S曲线速度"), global.systemParameter.Sramp_Z2);
                global.systemParameter.Step_Z2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Step_Z2, Lang.T("Z2轴寸动距离"), global.systemParameter.Step_Z2);

                global.systemParameter.UnitsH_Z2 = Common.Common.GetAndWriteParamChangeLog(Tbx_UnitsH_Z2, Lang.T("Z2轴复归脉冲当量"), global.systemParameter.UnitsH_Z2);
                global.systemParameter.LspeedH_Z2 = Common.Common.GetAndWriteParamChangeLog(Tbx_LspeedH_Z2, Lang.T("Z2轴复归起始速度"), global.systemParameter.LspeedH_Z2);
                global.systemParameter.SpeedH_Z2 = Common.Common.GetAndWriteParamChangeLog(Tbx_SpeedH_Z2, Lang.T("Z2轴复归运行速度"), global.systemParameter.SpeedH_Z2);
                global.systemParameter.AccelH_Z2 = Common.Common.GetAndWriteParamChangeLog(Tbx_AccelH_Z2, Lang.T("Z2轴复归加速度"), global.systemParameter.AccelH_Z2);
                global.systemParameter.DecelH_Z2 = Common.Common.GetAndWriteParamChangeLog(Tbx_DecelH_Z2, Lang.T("Z2轴复归减速度"), global.systemParameter.DecelH_Z2);
                global.systemParameter.CreepH_Z2 = Common.Common.GetAndWriteParamChangeLog(Tbx_CreepH_Z2, Lang.T("Z2轴复归爬行速度"), global.systemParameter.CreepH_Z2);
                global.systemParameter.FsLimit_Z2 = Common.Common.GetAndWriteParamChangeLog(Tbx_FsLimit_Z2, Lang.T("Z2轴的正相软限位"), global.systemParameter.FsLimit_Z2);
                global.systemParameter.RsLimit_Z2 = Common.Common.GetAndWriteParamChangeLog(Tbx_RsLimit_Z2, Lang.T("Z2轴的负相软限位"), global.systemParameter.RsLimit_Z2);

                global.systemParameter.SafeZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_SafeZ2, Lang.T("Z2轴安全位"), global.systemParameter.SafeZ2);

                global.systemParameter.GraspingNeedlePosZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_GraspingNeedlePosZ2, Lang.T("自动换刀抓针位置："), global.systemParameter.GraspingNeedlePosZ2);
                global.systemParameter.DiameterTestPosZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_DiameterTestPosZ2, Lang.T("铣刀直径检测位置："), global.systemParameter.DiameterTestPosZ2);
                global.systemParameter.CutterDiscardHeightZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_CutterDiscardHeightZ2, Lang.T("铣刀直径检测位置："), global.systemParameter.CutterDiscardHeightZ2);
                global.systemParameter.BrokenNeedleTestHeightZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_BrokenNeedleTestHeightZ2, Lang.T("铣刀断针检查点高度："), global.systemParameter.BrokenNeedleTestHeightZ2);
                global.systemParameter.CutterTestHeightZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_CutterTestHeightZ2, Lang.T("检测铣刀点高度："), global.systemParameter.CutterTestHeightZ2);
                global.systemParameter.StandardCutterDiameterZ2 = GetStandardCutterDiameterFromCombo(Cb_StandardCutterDiameterZ2, Lang.T("Z2轴标准铣刀直径"), global.systemParameter.GetNormalizedStandardCutterDiameter(2));



            }
        }

        /// <summary>
        /// 保存R轴
        /// </summary>
        private void SaveTabR()
        {
            if (isInittabMaintenance && global.systemIO.Axis.iAxisR.Enable)
            {
                global.systemParameter.Units_R = Common.Common.GetAndWriteParamChangeLog(Tbx_Units_R, Lang.T("R轴脉冲当量"), global.systemParameter.Units_R);
                global.systemParameter.Lspeed_R = Common.Common.GetAndWriteParamChangeLog(Tbx_Lspeed_R, Lang.T("R轴起始速度"), global.systemParameter.Lspeed_R);
                global.systemParameter.Speed_R = Common.Common.GetAndWriteParamChangeLog(Tbx_Speed_R, Lang.T("R轴运行速度"), global.systemParameter.Speed_R);
                global.systemParameter.ManualSpeed_R = Common.Common.GetAndWriteParamChangeLog(Tbx_ManualSpeed_R, Lang.T("R轴手动速度"), global.systemParameter.ManualSpeed_R);

                global.systemParameter.Accel_R = Common.Common.GetAndWriteParamChangeLog(Tbx_Accel_R, Lang.T("R轴加速度"), global.systemParameter.Accel_R);
                global.systemParameter.Decel_R = Common.Common.GetAndWriteParamChangeLog(Tbx_Decel_R, Lang.T("R轴减速度"), global.systemParameter.Decel_R);
                global.systemParameter.Sramp_R = Common.Common.GetAndWriteParamChangeLog(Tbx_Sramp_R, Lang.T("R轴S曲线速度"), global.systemParameter.Sramp_R);

                global.systemParameter.Step_R = Common.Common.GetAndWriteParamChangeLog(Tbx_Step_R, Lang.T("R轴寸动距离"), global.systemParameter.Step_R);
                global.systemParameter.UnitsH_R = Common.Common.GetAndWriteParamChangeLog(Tbx_UnitsH_R, Lang.T("R轴复归脉冲当量"), global.systemParameter.UnitsH_R);
                global.systemParameter.LspeedH_R = Common.Common.GetAndWriteParamChangeLog(Tbx_LspeedH_R, Lang.T("R轴复归起始速度"), global.systemParameter.LspeedH_R);
                global.systemParameter.SpeedH_R = Common.Common.GetAndWriteParamChangeLog(Tbx_SpeedH_R, Lang.T("R轴复归运行速度"), global.systemParameter.SpeedH_R);
                global.systemParameter.AccelH_R = Common.Common.GetAndWriteParamChangeLog(Tbx_AccelH_R, Lang.T("R轴复归加速度"), global.systemParameter.AccelH_R);
                global.systemParameter.DecelH_R = Common.Common.GetAndWriteParamChangeLog(Tbx_DecelH_R, Lang.T("R轴复归减速度"), global.systemParameter.DecelH_R);
                global.systemParameter.CreepH_R = Common.Common.GetAndWriteParamChangeLog(Tbx_CreepH_R, Lang.T("R轴复归爬行速度"), global.systemParameter.CreepH_R);
                global.systemParameter.FsLimit_R = Common.Common.GetAndWriteParamChangeLog(Tbx_FsLimit_R, Lang.T("R轴的正相软限位"), global.systemParameter.FsLimit_R);
                global.systemParameter.RsLimit_R = Common.Common.GetAndWriteParamChangeLog(Tbx_RsLimit_R, Lang.T("R轴的负相软限位"), global.systemParameter.RsLimit_R);

                global.systemParameter.SafeR = Common.Common.GetAndWriteParamChangeLog(Tbx_SafeR, Lang.T("R轴安全位"), global.systemParameter.SafeR);
                global.systemParameter.RotateSafeZ = Common.Common.GetAndWriteParamChangeLog(Tbx_RotateSafeZ, Lang.T("R轴旋转时Z轴安全位"), global.systemParameter.RotateSafeZ);
                global.systemParameter.RotateSafeXMin = Common.Common.GetAndWriteParamChangeLog(Tbx_RotateSafeXMin, Lang.T("R轴旋转时X轴最小安全位"), global.systemParameter.RotateSafeXMin);
                global.systemParameter.RotateSafeXMax = Common.Common.GetAndWriteParamChangeLog(Tbx_RotateSafeXMax, Lang.T("R轴旋转时X轴最大安全位"), global.systemParameter.RotateSafeXMax);
                global.systemParameter.CompensateR = Common.Common.GetAndWriteParamChangeLog(Tbx_CompensateR, Lang.T("R轴0度补偿值"), global.systemParameter.CompensateR);
                global.systemParameter.CompensateCCD_R = Common.Common.GetAndWriteParamChangeLog(Tbx_CompensateCCD, Lang.T("CCD与锯片补偿角度"), global.systemParameter.CompensateCCD_R);
            }
        }

        /// <summary>
        /// 保存MX轴
        /// </summary>
        private void SaveTabMX()
        {
            if (isInittabMaintenance && global.systemIO.Axis.iAxisMX.Enable)
            {
                global.systemParameter.Units_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_Units_MX, Lang.T("MX轴脉冲当量"), global.systemParameter.Units_MX);
                global.systemParameter.Lspeed_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_Lspeed_MX, Lang.T("MX轴起始速度"), global.systemParameter.Lspeed_MX);
                global.systemParameter.Speed_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_Speed_MX, Lang.T("MX轴运行速度"), global.systemParameter.Speed_MX);
                global.systemParameter.ManualSpeed_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_ManualSpeed_MX, Lang.T("MX轴手动速度"), global.systemParameter.ManualSpeed_MX);
                global.systemParameter.Accel_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_Accel_MX, Lang.T("MX轴加速度"), global.systemParameter.Accel_MX);
                global.systemParameter.Decel_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_Decel_MX, Lang.T("MX轴减速度"), global.systemParameter.Decel_MX);
                global.systemParameter.Sramp_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_Sramp_MX, Lang.T("MX轴S曲线速度"), global.systemParameter.Sramp_MX);
                global.systemParameter.Step_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_Step_MX, Lang.T("MX轴寸动距离"), global.systemParameter.Step_MX);
                global.systemParameter.UnitsH_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_UnitsH_MX, Lang.T("MX轴复归脉冲当量"), global.systemParameter.UnitsH_MX);
                global.systemParameter.LspeedH_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_LspeedH_MX, Lang.T("MX轴复归起始速度"), global.systemParameter.LspeedH_MX);
                global.systemParameter.SpeedH_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_SpeedH_MX, Lang.T("MX轴复归运行速度"), global.systemParameter.SpeedH_MX);
                global.systemParameter.AccelH_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_AccelH_MX, Lang.T("MX轴复归加速度"), global.systemParameter.AccelH_MX);
                global.systemParameter.DecelH_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_DecelH_MX, Lang.T("MX轴复归减速度"), global.systemParameter.DecelH_MX);
                global.systemParameter.CreepH_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_CreepH_MX, Lang.T("MX轴复归爬行速度"), global.systemParameter.CreepH_MX);
                global.systemParameter.FsLimit_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_FsLimit_MX, Lang.T("MX轴的正相软限位"), global.systemParameter.FsLimit_MX);
                global.systemParameter.RsLimit_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_RsLimit_MX, Lang.T("MX轴的负相软限位"), global.systemParameter.RsLimit_MX);

                global.systemParameter.WorkPos_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_WorkPos_MX, Lang.T("移栽X轴工作点位置"), global.systemParameter.WorkPos_MX);
                global.systemParameter.PcbInPos_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbInPos_MX, Lang.T("移栽X轴入料区位置"), global.systemParameter.PcbInPos_MX);
                global.systemParameter.PcbPutPos_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbPutPos_MX, Lang.T("移栽X轴第一台板置料位置"), global.systemParameter.PcbPutPos_MX);
                global.systemParameter.PcbTakePos_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbTakePos_MX, Lang.T("移栽X轴第一台板取料位置"), global.systemParameter.PcbTakePos_MX);
                global.systemParameter.PcbPutPos2_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbPutPos2_MX, Lang.T("移栽X轴第二台板置料位置"), global.systemParameter.PcbPutPos2_MX);
                global.systemParameter.PcbTakePos2_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbTakePos2_MX, Lang.T("移栽X轴第二台板取料位置"), global.systemParameter.PcbTakePos2_MX);
                global.systemParameter.WastePos_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_WastePos_MX, Lang.T("移栽X轴废料区位置"), global.systemParameter.WastePos_MX);
                global.systemParameter.PcbOutPos_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbOutPos_MX, Lang.T("移栽X轴出料区位置"), global.systemParameter.PcbOutPos_MX);
                global.systemParameter.PcbOutCompensate_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbOutCompensate_MX, Lang.T("移栽X轴第二出料补偿位置"), global.systemParameter.PcbOutCompensate_MX);
                global.systemParameter.SafeRevolve_MX = Common.Common.GetAndWriteParamChangeLog(Tbx_SafeRevolve_MX, Lang.T("移栽X轴自由旋转极限"), global.systemParameter.SafeRevolve_MX);
            }
        }
        /// <summary>
        /// 保存MX2轴
        /// </summary>
        private void SaveTabMX2()
        {
            if (isInittabMaintenance && global.systemIO.Axis.iAxisMX.Enable)
            {
                global.systemParameter.Units_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Units_MX2, Lang.T("MX轴脉冲当量"), global.systemParameter.Units_MX2);
                global.systemParameter.Lspeed_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Lspeed_MX2, Lang.T("MX轴起始速度"), global.systemParameter.Lspeed_MX2);
                global.systemParameter.Speed_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Speed_MX2, Lang.T("MX轴运行速度"), global.systemParameter.Speed_MX2);
                global.systemParameter.ManualSpeed_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_ManualSpeed_MX2, Lang.T("MX轴手动速度"), global.systemParameter.ManualSpeed_MX2);
                global.systemParameter.Accel_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Accel_MX2, Lang.T("MX轴加速度"), global.systemParameter.Accel_MX2);
                global.systemParameter.Decel_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Decel_MX2, Lang.T("MX轴减速度"), global.systemParameter.Decel_MX2);
                global.systemParameter.Sramp_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Sramp_MX2, Lang.T("MX轴S曲线速度"), global.systemParameter.Sramp_MX2);
                global.systemParameter.Step_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Step_MX2, Lang.T("MX轴寸动距离"), global.systemParameter.Step_MX2);
                global.systemParameter.UnitsH_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_UnitsH_MX2, Lang.T("MX轴复归脉冲当量"), global.systemParameter.UnitsH_MX2);
                global.systemParameter.LspeedH_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_LspeedH_MX2, Lang.T("MX轴复归起始速度"), global.systemParameter.LspeedH_MX2);
                global.systemParameter.SpeedH_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_SpeedH_MX2, Lang.T("MX轴复归运行速度"), global.systemParameter.SpeedH_MX2);
                global.systemParameter.AccelH_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_AccelH_MX2, Lang.T("MX轴复归加速度"), global.systemParameter.AccelH_MX2);
                global.systemParameter.DecelH_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_DecelH_MX2, Lang.T("MX轴复归减速度"), global.systemParameter.DecelH_MX2);
                global.systemParameter.CreepH_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_CreepH_MX2, Lang.T("MX轴复归爬行速度"), global.systemParameter.CreepH_MX2);
                global.systemParameter.FsLimit_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_FsLimit_MX2, Lang.T("MX轴的正相软限位"), global.systemParameter.FsLimit_MX2);
                global.systemParameter.RsLimit_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_RsLimit_MX2, Lang.T("MX轴的负相软限位"), global.systemParameter.RsLimit_MX2);

                global.systemParameter.WorkPos_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_WorkPos_MX2, Lang.T("移栽X轴工作点位置"), global.systemParameter.WorkPos_MX2);
                global.systemParameter.PcbInPos_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbInPos_MX2, Lang.T("移栽X轴入料区位置"), global.systemParameter.PcbInPos_MX2);
                global.systemParameter.PcbPutPos_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbPutPos_MX2, Lang.T("移栽X轴第一台板置料位置"), global.systemParameter.PcbPutPos_MX2);
                global.systemParameter.PcbTakePos_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbTakePos_MX2, Lang.T("移栽X轴第一台板取料位置"), global.systemParameter.PcbTakePos_MX2);
                global.systemParameter.PcbPutPos2_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbPutPos2_MX2, Lang.T("移栽X轴第二台板置料位置"), global.systemParameter.PcbPutPos2_MX2);
                global.systemParameter.PcbTakePos2_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbTakePos2_MX2, Lang.T("移栽X轴第二台板取料位置"), global.systemParameter.PcbTakePos2_MX2);
                global.systemParameter.WastePos_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_WastePos_MX2, Lang.T("移栽X轴废料区位置"), global.systemParameter.WastePos_MX2);
                global.systemParameter.PcbOutPos_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbOutPos_MX2, Lang.T("移栽X轴出料区位置"), global.systemParameter.PcbOutPos_MX2);
                global.systemParameter.PcbOutCompensate_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbOutCompensate_MX2, Lang.T("移栽X轴第二出料补偿位置"), global.systemParameter.PcbOutCompensate_MX2);
                global.systemParameter.SafeRevolve_MX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_SafeRevolve_MX2, Lang.T("移栽X轴自由旋转极限"), global.systemParameter.SafeRevolve_MX2);
            }
        }
        /// <summary>
        /// 保存MY轴
        /// </summary>
        private void SaveTabMY()
        {
            if (isInittabMaintenance && global.systemIO.Axis.iAxisMY.Enable)
            {
                global.systemParameter.Units_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_Units_MY, Lang.T("MY轴脉冲当量"), global.systemParameter.Units_MY);
                global.systemParameter.Lspeed_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_Lspeed_MY, Lang.T("MY轴起始速度"), global.systemParameter.Lspeed_MY);
                global.systemParameter.Speed_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_Speed_MY, Lang.T("MY轴运行速度"), global.systemParameter.Speed_MY);
                global.systemParameter.ManualSpeed_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_ManualSpeed_MY, Lang.T("MY轴手动速度"), global.systemParameter.ManualSpeed_MY);
                global.systemParameter.Accel_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_Accel_MY, Lang.T("MY轴加速度"), global.systemParameter.Accel_MY);
                global.systemParameter.Decel_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_Decel_MY, Lang.T("MY轴减速度"), global.systemParameter.Decel_MY);
                global.systemParameter.Sramp_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_Sramp_MY, Lang.T("MY轴S曲线速度"), global.systemParameter.Sramp_MY);
                global.systemParameter.Step_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_Step_MY, Lang.T("MY轴寸动距离"), global.systemParameter.Step_MY);
                global.systemParameter.UnitsH_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_UnitsH_MY, Lang.T("MY轴复归脉冲当量"), global.systemParameter.UnitsH_MY);
                global.systemParameter.LspeedH_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_LspeedH_MY, Lang.T("MY轴复归起始速度"), global.systemParameter.LspeedH_MY);
                global.systemParameter.SpeedH_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_SpeedH_MY, Lang.T("MY轴复归运行速度"), global.systemParameter.SpeedH_MY);
                global.systemParameter.AccelH_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_AccelH_MY, Lang.T("MY轴复归加速度"), global.systemParameter.AccelH_MY);
                global.systemParameter.DecelH_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_DecelH_MY, Lang.T("MY轴复归减速度"), global.systemParameter.DecelH_MY);
                global.systemParameter.CreepH_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_CreepH_MY, Lang.T("MY轴复归爬行速度"), global.systemParameter.CreepH_MY);
                global.systemParameter.FsLimit_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_FsLimit_MY, Lang.T("MY轴的正相软限位"), global.systemParameter.FsLimit_MY);
                global.systemParameter.RsLimit_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_RsLimit_MY, Lang.T("MY轴的负相软限位"), global.systemParameter.RsLimit_MY);

                global.systemParameter.WorkPos_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_WorkPos_MY, Lang.T("移栽Y轴工作点位置"), global.systemParameter.WorkPos_MY);
                global.systemParameter.PcbInPos_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbInPos_MY, Lang.T("移栽Y轴入料区位置"), global.systemParameter.PcbInPos_MY);
                global.systemParameter.PcbPutPos_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbPutPos_MY, Lang.T("移栽Y轴第一台板置料位置"), global.systemParameter.PcbPutPos_MY);
                global.systemParameter.PcbTakePos_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbTakePos_MY, Lang.T("移栽Y轴第一台板置料位置"), global.systemParameter.PcbTakePos_MY);
                global.systemParameter.PcbPutPos2_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbPutPos2_MY, Lang.T("移栽Y轴第二台板置料位置"), global.systemParameter.PcbPutPos2_MY);
                global.systemParameter.PcbTakePos2_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbTakePos2_MY, Lang.T("移栽Y轴第二台板取料位置"), global.systemParameter.PcbTakePos2_MY);
                global.systemParameter.WastePos_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_WastePos_MY, Lang.T("移栽Y轴废料区位置"), global.systemParameter.WastePos_MY);
                global.systemParameter.PcbOutPos_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbOutPos_MY, Lang.T("移栽Y轴出料区位置"), global.systemParameter.PcbOutPos_MY);
                global.systemParameter.PcbOutCompensate_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbOutCompensate_MY, Lang.T("移栽Y轴第二出料补偿位置"), global.systemParameter.PcbOutCompensate_MY);
                global.systemParameter.SafeRevolve_MY = Common.Common.GetAndWriteParamChangeLog(Tbx_SafeRevolve_MY, Lang.T("移栽Y轴自由旋转极限"), global.systemParameter.SafeRevolve_MY);
            }
        }

        /// <summary>
        /// 保存MZ轴
        /// </summary>
        private void SaveTabMZ()
        {
            if (isInittabMaintenance && global.systemIO.Axis.iAxisMZ.Enable)
            {
                global.systemParameter.Units_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_Units_MZ, Lang.T("MZ轴脉冲当量"), global.systemParameter.Units_MZ);
                global.systemParameter.Lspeed_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_Lspeed_MZ, Lang.T("MZ轴起始速度"), global.systemParameter.Lspeed_MZ);
                global.systemParameter.Speed_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_Speed_MZ, Lang.T("MZ轴运行速度"), global.systemParameter.Speed_MZ);
                global.systemParameter.ManualSpeed_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_ManualSpeed_MZ, Lang.T("MZ轴手动速度"), global.systemParameter.ManualSpeed_MZ);
                global.systemParameter.Accel_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_Accel_MZ, Lang.T("MZ轴加速度"), global.systemParameter.Accel_MZ);
                global.systemParameter.Decel_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_Decel_MZ, Lang.T("MZ轴减速度"), global.systemParameter.Decel_MZ);
                global.systemParameter.Sramp_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_Sramp_MZ, Lang.T("MZ轴S曲线速度"), global.systemParameter.Sramp_MZ);
                global.systemParameter.Step_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_Step_MZ, Lang.T("MZ轴寸动距离"), global.systemParameter.Step_MZ);
                global.systemParameter.UnitsH_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_UnitsH_MZ, Lang.T("MZ轴复归脉冲当量"), global.systemParameter.UnitsH_MZ);
                global.systemParameter.LspeedH_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_LspeedH_MZ, Lang.T("MZ轴复归起始速度"), global.systemParameter.LspeedH_MZ);
                global.systemParameter.SpeedH_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_SpeedH_MZ, Lang.T("MZ轴复归运行速度"), global.systemParameter.SpeedH_MZ);
                global.systemParameter.AccelH_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_AccelH_MZ, Lang.T("MZ轴复归加速度"), global.systemParameter.AccelH_MZ);
                global.systemParameter.DecelH_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_DecelH_MZ, Lang.T("MZ轴复归减速度"), global.systemParameter.DecelH_MZ);
                global.systemParameter.CreepH_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_CreepH_MZ, Lang.T("MZ轴复归爬行速度"), global.systemParameter.CreepH_MZ);
                global.systemParameter.FsLimit_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_FsLimit_MZ, Lang.T("MZ轴的正相软限位"), global.systemParameter.FsLimit_MZ);
                global.systemParameter.RsLimit_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_RsLimit_MZ, Lang.T("MZ轴的负相软限位"), global.systemParameter.RsLimit_MZ);

                global.systemParameter.WorkPos_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_WorkPos_MZ, Lang.T("移栽Z轴工作点位置"), global.systemParameter.WorkPos_MZ);
                global.systemParameter.PcbInPos_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbInPos_MZ, Lang.T("移栽Z轴入料区位置"), global.systemParameter.PcbInPos_MZ);
                global.systemParameter.PcbPutPos_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbPutPos_MZ, Lang.T("移栽Z轴第一台板置料位置"), global.systemParameter.PcbPutPos_MZ);
                global.systemParameter.PcbTakePos_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbTakePos_MZ, Lang.T("移栽Z轴第一台板取料位置"), global.systemParameter.PcbTakePos_MZ);
                global.systemParameter.PcbOutLiftingHeight_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbOutLiftingHeight_MZ, Lang.T("移栽Z轴摆盘抬升高度"), global.systemParameter.PcbOutLiftingHeight_MZ);
                global.systemParameter.PcbDownDecPos_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbDownDecPos_MZ, Lang.T("移栽Z轴出料下放慢速距离"), global.systemParameter.PcbDownDecPos_MZ);
                global.systemParameter.PcbUpDecPos_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbUpDecPos_MZ, Lang.T("移栽Z轴入料取料慢速距离"), global.systemParameter.PcbUpDecPos_MZ);
                global.systemParameter.PcbPutDecPos_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbPutDecPos_MZ, Lang.T("移栽Z轴台板置料慢速距离"), global.systemParameter.PcbPutDecPos_MZ);
                global.systemParameter.PcbTakeDecPos_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbTakeDecPos_MZ, Lang.T("移栽Z轴台板取料慢速距离"), global.systemParameter.PcbTakeDecPos_MZ);
                global.systemParameter.PcbDecSpeed_MZ = Common.Common.GetAndWriteParamChangeLog(Tbx_SlowSpeed_MZ, Lang.T("移栽Z轴慢速度"), global.systemParameter.PcbDecSpeed_MZ);

            }
        }
        /// <summary>
        /// 保存MZ2轴
        /// </summary>
        private void SaveTabMZ2()
        {
            if (isInittabMaintenance && global.systemIO.Axis.iAxisMZ.Enable)
            {
                global.systemParameter.Units_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Units_MZ2, Lang.T("MZ轴脉冲当量"), global.systemParameter.Units_MZ2);
                global.systemParameter.Lspeed_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Lspeed_MZ2, Lang.T("MZ轴起始速度"), global.systemParameter.Lspeed_MZ2);
                global.systemParameter.Speed_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Speed_MZ2, Lang.T("MZ轴运行速度"), global.systemParameter.Speed_MZ2);
                global.systemParameter.ManualSpeed_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_ManualSpeed_MZ2, Lang.T("MZ轴手动速度"), global.systemParameter.ManualSpeed_MZ2);
                global.systemParameter.Accel_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Accel_MZ2, Lang.T("MZ轴加速度"), global.systemParameter.Accel_MZ2);
                global.systemParameter.Decel_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Decel_MZ2, Lang.T("MZ轴减速度"), global.systemParameter.Decel_MZ2);
                global.systemParameter.Sramp_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Sramp_MZ2, Lang.T("MZ轴S曲线速度"), global.systemParameter.Sramp_MZ2);
                global.systemParameter.Step_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Step_MZ2, Lang.T("MZ轴寸动距离"), global.systemParameter.Step_MZ2);
                global.systemParameter.UnitsH_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_UnitsH_MZ2, Lang.T("MZ轴复归脉冲当量"), global.systemParameter.UnitsH_MZ2);
                global.systemParameter.LspeedH_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_LspeedH_MZ2, Lang.T("MZ轴复归起始速度"), global.systemParameter.LspeedH_MZ2);
                global.systemParameter.SpeedH_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_SpeedH_MZ2, Lang.T("MZ轴复归运行速度"), global.systemParameter.SpeedH_MZ2);
                global.systemParameter.AccelH_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_AccelH_MZ2, Lang.T("MZ轴复归加速度"), global.systemParameter.AccelH_MZ2);
                global.systemParameter.DecelH_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_DecelH_MZ2, Lang.T("MZ轴复归减速度"), global.systemParameter.DecelH_MZ2);
                global.systemParameter.CreepH_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_CreepH_MZ2, Lang.T("MZ轴复归爬行速度"), global.systemParameter.CreepH_MZ2);
                global.systemParameter.FsLimit_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_FsLimit_MZ2, Lang.T("MZ轴的正相软限位"), global.systemParameter.FsLimit_MZ2);
                global.systemParameter.RsLimit_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_RsLimit_MZ2, Lang.T("MZ轴的负相软限位"), global.systemParameter.RsLimit_MZ2);

                //global.systemParameter.WorkPos_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_WorkPos_MZ2, System.Windows.Application.Current.Resources["TRANSFER_Z_WORK_POS"] as string, global.systemParameter.WorkPos_MZ2);
                //global.systemParameter.PcbInPos_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbInPos_MZ2, System.Windows.Application.Current.Resources["TRANSFER_Z_FEEDING_POS"] as string, global.systemParameter.PcbInPos_MZ2);
                //global.systemParameter.PcbPutPos_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbPutPos_MZ2, System.Windows.Application.Current.Resources["TRANSFER_Z_PALLET1_LOAD_POS"] as string, global.systemParameter.PcbPutPos_MZ2);
                //global.systemParameter.PcbTakePos_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbTakePos_MZ2, System.Windows.Application.Current.Resources["TRANSFER_Z_PALLET1_UNLOAD_POS"] as string, global.systemParameter.PcbTakePos_MZ2);
                //global.systemParameter.PcbOutLiftingHeight_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbOutLiftingHeight_MZ2, System.Windows.Application.Current.Resources["TRANSFER_Z_TRAY_LIFT_HEIGHT"] as string, global.systemParameter.PcbOutLiftingHeight_MZ2);
                //global.systemParameter.PcbDownDecPos_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbDownDecPos_MZ2, System.Windows.Application.Current.Resources["TRANSFER_Z_DISCHARGE_SLOW_DOWN"] as string, global.systemParameter.PcbDownDecPos_MZ2);
                //global.systemParameter.PcbUpDecPos_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbUpDecPos_MZ2, System.Windows.Application.Current.Resources["TRANSFER_Z_FEEDING_PICKUP_SLOW_DOWN"] as string, global.systemParameter.PcbUpDecPos_MZ2);
                //global.systemParameter.PcbPutDecPos_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbPutDecPos_MZ2, System.Windows.Application.Current.Resources["TRANSFER_Z_PALLET_LOADING_SLOW_DOWN"] as string, global.systemParameter.PcbPutDecPos_MZ2);
                //global.systemParameter.PcbTakeDecPos_MZ2 = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbTakeDecPos_MZ2, System.Windows.Application.Current.Resources["TRANSFER_Z_PALLET_UNLOADING_SLOW_DOWN"] as string, global.systemParameter.PcbTakeDecPos_MZ2);

            }
        }

        /// <summary>
        /// 保存MR轴
        /// </summary>
        private void SaveTabMR()
        {
            if (isInittabMaintenance && global.systemIO.Axis.iAxisMR.Enable)
            {
                global.systemParameter.Units_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_Units_MR, Lang.T("MR轴脉冲当量"), global.systemParameter.Units_MR);
                global.systemParameter.Lspeed_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_Lspeed_MR, Lang.T("MR轴起始速度"), global.systemParameter.Lspeed_MR);
                global.systemParameter.Speed_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_Speed_MR, Lang.T("MR轴运行速度"), global.systemParameter.Speed_MR);
                global.systemParameter.ManualSpeed_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_ManualSpeed_MR, Lang.T("MR轴手动速度"), global.systemParameter.ManualSpeed_MR);
                global.systemParameter.Accel_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_Accel_MR, Lang.T("MR轴加速度"), global.systemParameter.Accel_MR);
                global.systemParameter.Decel_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_Decel_MR, Lang.T("MR轴减速度"), global.systemParameter.Decel_MR);
                global.systemParameter.Sramp_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_Sramp_MR, Lang.T("MR轴S曲线速度"), global.systemParameter.Sramp_MR);
                global.systemParameter.Step_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_Step_MR, Lang.T("MR轴寸动距离"), global.systemParameter.Step_MR);
                global.systemParameter.UnitsH_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_UnitsH_MR, Lang.T("MR轴复归脉冲当量"), global.systemParameter.UnitsH_MR);
                global.systemParameter.LspeedH_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_LspeedH_MR, Lang.T("MR轴复归起始速度"), global.systemParameter.LspeedH_MR);
                global.systemParameter.SpeedH_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_SpeedH_MR, Lang.T("MR轴复归运行速度"), global.systemParameter.SpeedH_MR);
                global.systemParameter.AccelH_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_AccelH_MR, Lang.T("MR轴复归加速度"), global.systemParameter.AccelH_MR);
                global.systemParameter.DecelH_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_DecelH_MR, Lang.T("MR轴复归减速度"), global.systemParameter.DecelH_MR);
                global.systemParameter.CreepH_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_CreepH_MR, Lang.T("MR轴复归爬行速度"), global.systemParameter.CreepH_MR);
                global.systemParameter.FsLimit_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_FsLimit_MR, Lang.T("MR轴的正相软限位"), global.systemParameter.FsLimit_MR);
                global.systemParameter.RsLimit_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_RsLimit_MR, Lang.T("MR轴的负相软限位"), global.systemParameter.RsLimit_MR);

                global.systemParameter.WorkPos_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_WorkPos_MR, Lang.T("移栽R轴工作点位置"), global.systemParameter.WorkPos_MR);
                global.systemParameter.PcbInPos_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbInPos_MR, Lang.T("移栽R轴入料区位置"), global.systemParameter.PcbInPos_MR);
                global.systemParameter.PcbPutPos_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbPutPos_MR, Lang.T("移栽R轴第一台板置料位置"), global.systemParameter.PcbPutPos_MR);
                global.systemParameter.PcbTakePos_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbTakePos_MR, Lang.T("移栽R轴第一台板取料位置"), global.systemParameter.PcbTakePos_MR);
                global.systemParameter.PcbPutPos2_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbPutPos2_MR, Lang.T("移栽R轴第二台板置料位置"), global.systemParameter.PcbPutPos2_MR);
                global.systemParameter.PcbTakePos2_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbTakePos2_MR, Lang.T("移栽R轴第二台板取料位置"), global.systemParameter.PcbTakePos2_MR);
                global.systemParameter.WastePos_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_WastePos_MR, Lang.T("移栽R轴废料区位置"), global.systemParameter.WastePos_MR);
                global.systemParameter.PcbOutPos_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbOutPos_MR, Lang.T("移栽R轴出料区位置"), global.systemParameter.PcbOutPos_MR);
                global.systemParameter.SafeLimitPos_MR = Common.Common.GetAndWriteParamChangeLog(Tbx_SafeLimitPos_MR, Lang.T("移栽R轴安全距离极限位置"), global.systemParameter.SafeLimitPos_MR);

            }
        }
        /// <summary>
        /// 保存CJ轴
        /// </summary>
        private void SaveTabCJ()
        {
            if (isInittabMaintenance && global.systemIO.Axis.iAxisCJ.Enable)
            {
                global.systemParameter.Units_CJ = Common.Common.GetAndWriteParamChangeLog(Tbx_Units_CJ, Lang.T("夹爪轴脉冲当量"), global.systemParameter.Units_CJ);
                global.systemParameter.Lspeed_WCJ = Common.Common.GetAndWriteParamChangeLog(Tbx_Lspeed_CJ, Lang.T("夹爪轴起始速度"), global.systemParameter.Lspeed_WCJ);
                global.systemParameter.Speed_CJ = Common.Common.GetAndWriteParamChangeLog(Tbx_Speed_CJ, Lang.T("夹爪轴运行速度"), global.systemParameter.Speed_CJ);
                global.systemParameter.ManualSpeed_CJ = Common.Common.GetAndWriteParamChangeLog(Tbx_ManualSpeed_CJ, Lang.T("夹爪轴手动速度"), global.systemParameter.ManualSpeed_CJ);
                global.systemParameter.Accel_CJ = Common.Common.GetAndWriteParamChangeLog(Tbx_Accel_CJ, Lang.T("夹爪轴加速度"), global.systemParameter.Accel_CJ);
                global.systemParameter.Decel_CJ = Common.Common.GetAndWriteParamChangeLog(Tbx_Decel_CJ, Lang.T("夹爪轴减速度"), global.systemParameter.Decel_CJ);
                global.systemParameter.Sramp_CJ = Common.Common.GetAndWriteParamChangeLog(Tbx_Sramp_CJ, Lang.T("夹爪轴S曲线速度"), global.systemParameter.Sramp_CJ);
                global.systemParameter.Step_CJ = Common.Common.GetAndWriteParamChangeLog(Tbx_Step_CJ, Lang.T("夹爪轴寸动距离"), global.systemParameter.Step_CJ);
                global.systemParameter.UnitsH_CJ = Common.Common.GetAndWriteParamChangeLog(Tbx_UnitsH_CJ, Lang.T("夹爪轴复归脉冲当量"), global.systemParameter.UnitsH_CJ);
                global.systemParameter.LspeedH_CJ = Common.Common.GetAndWriteParamChangeLog(Tbx_LspeedH_CJ, Lang.T("夹爪轴复归起始速度"), global.systemParameter.LspeedH_CJ);
                global.systemParameter.SpeedH_CJ = Common.Common.GetAndWriteParamChangeLog(Tbx_SpeedH_CJ, Lang.T("夹爪轴复归运行速度"), global.systemParameter.SpeedH_CJ);
                global.systemParameter.AccelH_CJ = Common.Common.GetAndWriteParamChangeLog(Tbx_AccelH_CJ, Lang.T("夹爪轴复归加速度"), global.systemParameter.AccelH_CJ);
                global.systemParameter.DecelH_CJ = Common.Common.GetAndWriteParamChangeLog(Tbx_DecelH_CJ, Lang.T("夹爪轴复归减速度"), global.systemParameter.DecelH_CJ);
                global.systemParameter.CreepH_CJ = Common.Common.GetAndWriteParamChangeLog(Tbx_CreepH_CJ, Lang.T("夹爪轴复归爬行速度"), global.systemParameter.CreepH_CJ);
                global.systemParameter.FsLimit_CJ = Common.Common.GetAndWriteParamChangeLog(Tbx_FsLimit_CJ, Lang.T("夹爪轴的正相软限位"), global.systemParameter.FsLimit_CJ);
                global.systemParameter.RsLimit_CJ = Common.Common.GetAndWriteParamChangeLog(Tbx_RsLimit_CJ, Lang.T("夹爪轴的负相软限位"), global.systemParameter.RsLimit_CJ);

                global.systemParameter.WorkPos_CJ = Common.Common.GetAndWriteParamChangeLog(Tbx_WorkPos_CJ, Lang.T("移栽夹爪轴工作点位置"), global.systemParameter.WorkPos_CJ);
                global.systemParameter.PcbInPos_CJ = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbInPos_CJ, Lang.T("移栽夹爪轴入料区位置"), global.systemParameter.PcbInPos_CJ);
                global.systemParameter.PcbPutPos_CJ = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbPutPos_CJ, Lang.T("移栽夹爪轴第一台板置料位置"), global.systemParameter.PcbPutPos_CJ);
                global.systemParameter.PcbTakePos_CJ = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbTakePos_CJ, Lang.T("移栽夹爪轴第一台板取料位置"), global.systemParameter.PcbTakePos_CJ);
                global.systemParameter.PcbPutPos2_CJ = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbPutPos2_CJ, Lang.T("移栽夹爪轴第二台板置料位置"), global.systemParameter.PcbPutPos2_CJ);
                global.systemParameter.PcbTakePos2_CJ = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbTakePos2_CJ, Lang.T("移栽夹爪轴第二台板取料位置"), global.systemParameter.PcbTakePos2_CJ);
                global.systemParameter.WastePos_CJ = Common.Common.GetAndWriteParamChangeLog(Tbx_WastePos_CJ, Lang.T("移栽夹爪轴废料区位置"), global.systemParameter.WastePos_CJ);
                global.systemParameter.PcbOutPos_CJ = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbOutPos_CJ, Lang.T("移栽夹爪轴出料区位置"), global.systemParameter.PcbOutPos_CJ);
                global.systemParameter.SafeLimitPos_CJ = Common.Common.GetAndWriteParamChangeLog(Tbx_SafeLimitPos_CJ, Lang.T("移栽夹爪轴安全距离极限位置"), global.systemParameter.SafeLimitPos_CJ);

            }
        }
        /// <summary>
        /// 保存IY轴
        /// </summary>
        private void SaveTabIY()
        {
            if (isInittabMaintenance && global.systemIO.Axis.iAxisIY.Enable)
            {
                global.systemParameter.Units_IY = Common.Common.GetAndWriteParamChangeLog(Tbx_Units_IY, Lang.T("IY轴脉冲当量"), global.systemParameter.Units_IY);
                global.systemParameter.Lspeed_IY = Common.Common.GetAndWriteParamChangeLog(Tbx_Lspeed_IY, Lang.T("IY轴起始速度"), global.systemParameter.Lspeed_IY);
                global.systemParameter.Speed_IY = Common.Common.GetAndWriteParamChangeLog(Tbx_Speed_IY, Lang.T("IY轴运行速度"), global.systemParameter.Speed_IY);
                global.systemParameter.ManualSpeed_IY = Common.Common.GetAndWriteParamChangeLog(Tbx_ManualSpeed_IY, Lang.T("IY轴手动速度"), global.systemParameter.ManualSpeed_IY);
                global.systemParameter.Accel_IY = Common.Common.GetAndWriteParamChangeLog(Tbx_Accel_IY, Lang.T("IY轴加速度"), global.systemParameter.Accel_IY);
                global.systemParameter.Decel_IY = Common.Common.GetAndWriteParamChangeLog(Tbx_Decel_IY, Lang.T("IY轴减速度"), global.systemParameter.Decel_IY);
                global.systemParameter.Sramp_IY = Common.Common.GetAndWriteParamChangeLog(Tbx_Sramp_IY, Lang.T("IY轴S曲线速度"), global.systemParameter.Sramp_IY);
                global.systemParameter.Step_IY = Common.Common.GetAndWriteParamChangeLog(Tbx_Step_IY, Lang.T("IY轴寸动距离"), global.systemParameter.Step_IY);
                global.systemParameter.UnitsH_IY = Common.Common.GetAndWriteParamChangeLog(Tbx_UnitsH_IY, Lang.T("IY轴复归脉冲当量"), global.systemParameter.UnitsH_IY);
                global.systemParameter.LspeedH_IY = Common.Common.GetAndWriteParamChangeLog(Tbx_LspeedH_IY, Lang.T("IY轴复归起始速度"), global.systemParameter.LspeedH_IY);
                global.systemParameter.SpeedH_IY = Common.Common.GetAndWriteParamChangeLog(Tbx_SpeedH_IY, Lang.T("IY轴复归运行速度"), global.systemParameter.SpeedH_IY);
                global.systemParameter.AccelH_IY = Common.Common.GetAndWriteParamChangeLog(Tbx_AccelH_IY, Lang.T("IY轴复归加速度"), global.systemParameter.AccelH_IY);
                global.systemParameter.DecelH_IY = Common.Common.GetAndWriteParamChangeLog(Tbx_DecelH_IY, Lang.T("IY轴复归减速度"), global.systemParameter.DecelH_IY);
                global.systemParameter.CreepH_IY = Common.Common.GetAndWriteParamChangeLog(Tbx_CreepH_IY, Lang.T("IY轴复归爬行速度"), global.systemParameter.CreepH_IY);
                global.systemParameter.FsLimit_IY = Common.Common.GetAndWriteParamChangeLog(Tbx_FsLimit_IY, Lang.T("IY轴的正相软限位"), global.systemParameter.FsLimit_IY);
                global.systemParameter.RsLimit_IY = Common.Common.GetAndWriteParamChangeLog(Tbx_RsLimit_IY, Lang.T("IY轴的负相软限位"), global.systemParameter.RsLimit_IY);

                global.systemParameter.WorkPos_IY = Common.Common.GetAndWriteParamChangeLog(Tbx_WorkPos_IY, Lang.T("入料调宽工作点位置"), global.systemParameter.WorkPos_IY);
                global.systemParameter.PcbClampPos_IY = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbClampPos_IY, Lang.T("入料调宽宽度调整位置"), global.systemParameter.PcbClampPos_IY);
                global.systemParameter.PCBWidth = Common.Common.GetAndWriteParamChangeLog(Tbx_PCBWidth, Lang.T("基板板宽"), global.systemParameter.PCBWidth);
                global.systemParameter.HomeOffset_IY = Common.Common.GetAndWriteParamChangeLog(Tbx_HomeOffset_IY, Lang.T("入料调宽归位最大实际宽度"), global.systemParameter.HomeOffset_IY);

            }
        }

        /// <summary>
        /// 保存IX轴
        /// </summary>
        private void SaveTabIX()
        {
            if (isInittabMaintenance && global.systemIO.Axis.iAxisIX.Enable)
            {
                global.systemParameter.Units_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_Units_IX, Lang.T("IX轴脉冲当量"), global.systemParameter.Units_IX);
                global.systemParameter.Lspeed_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_Lspeed_IX, Lang.T("IX轴起始速度"), global.systemParameter.Lspeed_IX);
                global.systemParameter.Speed_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_Speed_IX, Lang.T("IX轴运行速度"), global.systemParameter.Speed_IX);
                global.systemParameter.ManualSpeed_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_ManualSpeed_IX, Lang.T("IX轴手动速度"), global.systemParameter.ManualSpeed_IX);
                global.systemParameter.Accel_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_Accel_IX, Lang.T("IX轴加速度"), global.systemParameter.Accel_IX);
                global.systemParameter.Decel_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_Decel_IX, Lang.T("IX轴减速度"), global.systemParameter.Decel_IX);
                global.systemParameter.Sramp_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_Sramp_IX, Lang.T("IX轴S曲线速度"), global.systemParameter.Sramp_IX);
                global.systemParameter.Step_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_Step_IX, Lang.T("IX轴寸动距离"), global.systemParameter.Step_IX);
                global.systemParameter.UnitsH_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_UnitsH_IX, Lang.T("IX轴复归脉冲当量"), global.systemParameter.UnitsH_IX);
                global.systemParameter.LspeedH_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_LspeedH_IX, Lang.T("IX轴复归起始速度"), global.systemParameter.LspeedH_IX);
                global.systemParameter.SpeedH_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_SpeedH_IX, Lang.T("IX轴复归运行速度"), global.systemParameter.SpeedH_IX);
                global.systemParameter.AccelH_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_AccelH_IX, Lang.T("IX轴复归加速度"), global.systemParameter.AccelH_IX);
                global.systemParameter.DecelH_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_DecelH_IX, Lang.T("IX轴复归减速度"), global.systemParameter.DecelH_IX);
                global.systemParameter.CreepH_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_CreepH_IX, Lang.T("IX轴复归爬行速度"), global.systemParameter.CreepH_IX);
                global.systemParameter.FsLimit_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_FsLimit_IX, Lang.T("IX轴的正相软限位"), global.systemParameter.FsLimit_IX);
                global.systemParameter.RsLimit_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_RsLimit_IX, Lang.T("IX轴的负相软限位"), global.systemParameter.RsLimit_IX);

                global.systemParameter.TransportLength_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_TransportLength_IX, Lang.T("入料拉带输出长度"), global.systemParameter.TransportLength_IX);
                global.systemParameter.TransportInterval_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_TransportInterval_IX, Lang.T("入料拉带输出间隔"), global.systemParameter.TransportInterval_IX);
                global.systemParameter.WorkPos_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_WorkPos_IX, Lang.T("入料拉带第一工作点"), global.systemParameter.WorkPos_IX);
                global.systemParameter.WorkPos2_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_WorkPos2_IX, Lang.T("入料拉带第二工作点"), global.systemParameter.WorkPos2_IX);
                global.systemParameter.WorkPos3_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_WorkPos3_IX, Lang.T("入料拉带第三工作点"), global.systemParameter.WorkPos3_IX);
                global.systemParameter.TransportSpeed_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_TransportSpeed_IX, Lang.T("入料拉带输送退载具速度"), global.systemParameter.TransportSpeed_IX);
                global.systemParameter.DoubleSubstrate_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_DoubleSubstrate_IX, Lang.T("入料拉带入料载具双基板"), global.systemParameter.DoubleSubstrate_IX);
                global.systemParameter.BackEnable_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_BackEnable_IX, Lang.T("入料拉带输送退载具功能"), global.systemParameter.BackEnable_IX);
                global.systemParameter.TimeOut_IX = Common.Common.GetAndWriteParamChangeLog(Tbx_TimeOut_IX, Lang.T("入料超时(s)"), global.systemParameter.TimeOut_IX);
                int err = 0;
                if ((Seprays.Motion.Interface.MotionType)((int)global.Management.motionType) == Seprays.Motion.Interface.MotionType.ZM)
                {
                    global.motion.SetRepDist(global.systemParameter.iAxisIX, 20000, ref err);
                }
                if (global.systemParameter.iAxisIX2 != -1 && global.systemIO.Axis.iAxisIX2.Enable)
                {
                    global.systemParameter.Units_IX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Units_IX, Lang.T("IX轴脉冲当量"), global.systemParameter.Units_IX);
                    global.systemParameter.Lspeed_IX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Lspeed_IX, Lang.T("IX轴起始速度"), global.systemParameter.Lspeed_IX);
                    global.systemParameter.Speed_IX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Speed_IX, Lang.T("IX轴运行速度"), global.systemParameter.Speed_IX);
                    global.systemParameter.ManualSpeed_IX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_ManualSpeed_IX, Lang.T("IX轴手动速度"), global.systemParameter.ManualSpeed_IX);
                    global.systemParameter.Accel_IX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Accel_IX, Lang.T("IX轴加速度"), global.systemParameter.Accel_IX);
                    global.systemParameter.Decel_IX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Decel_IX, Lang.T("IX轴减速度"), global.systemParameter.Decel_IX);
                    global.systemParameter.Sramp_IX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Sramp_IX, Lang.T("IX轴S曲线速度"), global.systemParameter.Sramp_IX);
                    global.systemParameter.Step_IX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_Step_IX, Lang.T("IX轴寸动距离"), global.systemParameter.Step_IX);
                    global.systemParameter.UnitsH_IX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_UnitsH_IX, Lang.T("IX轴复归脉冲当量"), global.systemParameter.UnitsH_IX);
                    global.systemParameter.LspeedH_IX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_LspeedH_IX, Lang.T("IX轴复归起始速度"), global.systemParameter.LspeedH_IX);
                    global.systemParameter.SpeedH_IX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_SpeedH_IX, Lang.T("IX轴复归运行速度"), global.systemParameter.SpeedH_IX);
                    global.systemParameter.AccelH_IX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_AccelH_IX, Lang.T("IX轴复归加速度"), global.systemParameter.AccelH_IX);
                    global.systemParameter.DecelH_IX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_DecelH_IX, Lang.T("IX轴复归减速度"), global.systemParameter.DecelH_IX);
                    global.systemParameter.CreepH_IX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_CreepH_IX, Lang.T("IX轴复归爬行速度"), global.systemParameter.CreepH_IX);
                    global.systemParameter.FsLimit_IX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_FsLimit_IX, Lang.T("IX轴的正相软限位"), global.systemParameter.FsLimit_IX);
                    global.systemParameter.RsLimit_IX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_RsLimit_IX, Lang.T("IX轴的负相软限位"), global.systemParameter.RsLimit_IX);

                    //global.systemParameter.WorkPos_IX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_WorkPos_IX, System.Windows.Application.Current.Resources["FEEDING_BELT_WORK_POS1"] as string, global.systemParameter.WorkPos_IX);
                    //global.systemParameter.WorkPos2_IX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_WorkPos2_IX, System.Windows.Application.Current.Resources["FEEDING_BELT_WORK_POS2"] as string, global.systemParameter.WorkPos2_IX);
                    //global.systemParameter.WorkPos3_IX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_WorkPos3_IX, System.Windows.Application.Current.Resources["FEEDING_BELT_WORK_POS3"] as string, global.systemParameter.WorkPos3_IX);
                    //global.systemParameter.TransportSpeed_IX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_TransportSpeed_IX, System.Windows.Application.Current.Resources["FEEDING_BELT_CARRIER_UNLOADING_SPEED"] as string, global.systemParameter.TransportSpeed_IX);
                    //global.systemParameter.DoubleSubstrate_IX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_DoubleSubstrate_IX, System.Windows.Application.Current.Resources["FEEDING_BELT_DUAL_SUBSTRATE_CARRIER"] as string, global.systemParameter.DoubleSubstrate_IX);
                    //global.systemParameter.BackEnable_IX2 = Common.Common.GetAndWriteParamChangeLog(Tbx_BackEnable_IX, System.Windows.Application.Current.Resources["FEEDING_BELT_CARRIER_UNLOADING_FUNC"] as string, global.systemParameter.BackEnable_IX);
                    global.motion.AddAxis(global.systemParameter.iAxisIX2, global.systemParameter.iAxisIX, ref MoErr);
                }
            }
        }

        /// <summary>
        /// 保存OY轴
        /// </summary>
        private void SaveTabOY()
        {
            if (isInittabMaintenance && global.systemIO.Axis.iAxisOY.Enable)
            {
                global.systemParameter.Units_OY = Common.Common.GetAndWriteParamChangeLog(Tbx_Units_OY, Lang.T("OY轴脉冲当量"), global.systemParameter.Units_OY);
                global.systemParameter.Lspeed_OY = Common.Common.GetAndWriteParamChangeLog(Tbx_Lspeed_OY, Lang.T("OY轴起始速度"), global.systemParameter.Lspeed_OY);
                global.systemParameter.Speed_OY = Common.Common.GetAndWriteParamChangeLog(Tbx_Speed_OY, Lang.T("OY轴运行速度"), global.systemParameter.Speed_OY);
                global.systemParameter.ManualSpeed_OY = Common.Common.GetAndWriteParamChangeLog(Tbx_ManualSpeed_OY, Lang.T("OY轴手动速度"), global.systemParameter.ManualSpeed_OY);
                global.systemParameter.Accel_OY = Common.Common.GetAndWriteParamChangeLog(Tbx_Accel_OY, Lang.T("OY轴加速度"), global.systemParameter.Accel_OY);
                global.systemParameter.Decel_OY = Common.Common.GetAndWriteParamChangeLog(Tbx_Decel_OY, Lang.T("OY轴减速度"), global.systemParameter.Decel_OY);
                global.systemParameter.Sramp_OY = Common.Common.GetAndWriteParamChangeLog(Tbx_Sramp_OY, Lang.T("OY轴S曲线速度"), global.systemParameter.Sramp_OY);
                global.systemParameter.Step_OY = Common.Common.GetAndWriteParamChangeLog(Tbx_Step_OY, Lang.T("OY轴寸动距离"), global.systemParameter.Step_OY);
                global.systemParameter.UnitsH_OY = Common.Common.GetAndWriteParamChangeLog(Tbx_UnitsH_OY, Lang.T("OY轴复归脉冲当量"), global.systemParameter.UnitsH_OY);
                global.systemParameter.LspeedH_OY = Common.Common.GetAndWriteParamChangeLog(Tbx_LspeedH_OY, Lang.T("OY轴复归起始速度"), global.systemParameter.LspeedH_OY);
                global.systemParameter.SpeedH_OY = Common.Common.GetAndWriteParamChangeLog(Tbx_SpeedH_OY, Lang.T("OY轴复归运行速度"), global.systemParameter.SpeedH_OY);
                global.systemParameter.AccelH_OY = Common.Common.GetAndWriteParamChangeLog(Tbx_AccelH_OY, Lang.T("OY轴复归加速度"), global.systemParameter.AccelH_OY);
                global.systemParameter.DecelH_OY = Common.Common.GetAndWriteParamChangeLog(Tbx_DecelH_OY, Lang.T("OY轴复归减速度"), global.systemParameter.DecelH_OY);
                global.systemParameter.CreepH_OY = Common.Common.GetAndWriteParamChangeLog(Tbx_CreepH_OY, Lang.T("OY轴复归爬行速度"), global.systemParameter.CreepH_OY);
                global.systemParameter.FsLimit_OY = Common.Common.GetAndWriteParamChangeLog(Tbx_FsLimit_OY, Lang.T("OY轴的正相软限位"), global.systemParameter.FsLimit_OY);
                global.systemParameter.RsLimit_OY = Common.Common.GetAndWriteParamChangeLog(Tbx_RsLimit_OY, Lang.T("OY轴的负相软限位"), global.systemParameter.RsLimit_OY);

                global.systemParameter.WorkPos_OY = Common.Common.GetAndWriteParamChangeLog(Tbx_WorkPos_OY, Lang.T("出料调宽工作点位置"), global.systemParameter.WorkPos_OY);
                global.systemParameter.PcbClampPos_OY = Common.Common.GetAndWriteParamChangeLog(Tbx_PcbClampPos_OY, Lang.T("出料调宽宽度调整位置"), global.systemParameter.PcbClampPos_OY);
                global.systemParameter.HomeOffset_OY = Common.Common.GetAndWriteParamChangeLog(Tbx_HomeOffset_OY, Lang.T("出料调宽归位最大实际宽度"), global.systemParameter.HomeOffset_OY);
                global.systemParameter.OutPCBWidth = Common.Common.GetAndWriteParamChangeLog(Tbx_OutPCBWidth, Lang.T("出板板宽"), global.systemParameter.OutPCBWidth);
            }
        }

        /// <summary>
        /// 保存OX轴
        /// </summary>
        private void SaveTabOX()
        {
            if (isInittabMaintenance && global.systemIO.Axis.iAxisOX.Enable)
            {
                global.systemParameter.Units_OX = Common.Common.GetAndWriteParamChangeLog(Tbx_Units_OX, Lang.T("OX轴脉冲当量"), global.systemParameter.Units_OX);
                global.systemParameter.Lspeed_OX = Common.Common.GetAndWriteParamChangeLog(Tbx_Lspeed_OX, Lang.T("OX轴起始速度"), global.systemParameter.Lspeed_OX);
                global.systemParameter.Speed_OX = Common.Common.GetAndWriteParamChangeLog(Tbx_Speed_OX, Lang.T("OX轴运行速度"), global.systemParameter.Speed_OX);
                global.systemParameter.ManualSpeed_OX = Common.Common.GetAndWriteParamChangeLog(Tbx_ManualSpeed_OX, Lang.T("OX轴手动速度"), global.systemParameter.ManualSpeed_OX);
                global.systemParameter.Accel_OX = Common.Common.GetAndWriteParamChangeLog(Tbx_Accel_OX, Lang.T("OX轴加速度"), global.systemParameter.Accel_OX);
                global.systemParameter.Decel_OX = Common.Common.GetAndWriteParamChangeLog(Tbx_Decel_OX, Lang.T("OX轴减速度"), global.systemParameter.Decel_OX);
                global.systemParameter.Sramp_OX = Common.Common.GetAndWriteParamChangeLog(Tbx_Sramp_OX, Lang.T("OX轴S曲线速度"), global.systemParameter.Sramp_OX);
                global.systemParameter.Step_OX = Common.Common.GetAndWriteParamChangeLog(Tbx_Step_OX, Lang.T("OX轴寸动距离"), global.systemParameter.Step_OX);
                global.systemParameter.UnitsH_OX = Common.Common.GetAndWriteParamChangeLog(Tbx_UnitsH_OX, Lang.T("OX轴复归脉冲当量"), global.systemParameter.UnitsH_OX);
                global.systemParameter.LspeedH_OX = Common.Common.GetAndWriteParamChangeLog(Tbx_LspeedH_OX, Lang.T("OX轴复归起始速度"), global.systemParameter.LspeedH_OX);
                global.systemParameter.SpeedH_OX = Common.Common.GetAndWriteParamChangeLog(Tbx_SpeedH_OX, Lang.T("OX轴复归运行速度"), global.systemParameter.SpeedH_OX);
                global.systemParameter.AccelH_OX = Common.Common.GetAndWriteParamChangeLog(Tbx_AccelH_OX, Lang.T("OX轴复归加速度"), global.systemParameter.AccelH_OX);
                global.systemParameter.DecelH_OX = Common.Common.GetAndWriteParamChangeLog(Tbx_DecelH_OX, Lang.T("OX轴复归减速度"), global.systemParameter.DecelH_OX);
                global.systemParameter.CreepH_OX = Common.Common.GetAndWriteParamChangeLog(Tbx_CreepH_OX, Lang.T("OX轴复归爬行速度"), global.systemParameter.CreepH_OX);
                global.systemParameter.FsLimit_OX = Common.Common.GetAndWriteParamChangeLog(Tbx_FsLimit_OX, Lang.T("OX轴的正相软限位"), global.systemParameter.FsLimit_OX);
                global.systemParameter.RsLimit_OX = Common.Common.GetAndWriteParamChangeLog(Tbx_RsLimit_OX, Lang.T("OX轴的负相软限位"), global.systemParameter.RsLimit_OX);
                global.systemParameter.TransportLength_OX = Common.Common.GetAndWriteParamChangeLog(Tbx_TransportLength_OX, Lang.T("出料拉带输出长度"), global.systemParameter.TransportLength_OX);
                global.systemParameter.TransportInterval_OX = Common.Common.GetAndWriteParamChangeLog(Tbx_TransportInterval_OX, Lang.T("出料拉带输出间隔"), global.systemParameter.TransportInterval_OX);
                global.systemParameter.TransportSpeed_OX = Common.Common.GetAndWriteParamChangeLog(Tbx_TransportSpeed_OX, Lang.T("出料拉带输送退载具速度"), global.systemParameter.TransportSpeed_OX);
                global.systemParameter.TimeOut_OX = Common.Common.GetAndWriteParamChangeLog(Tbx_TimeOut_OX, Lang.T("出料超时(s)"), global.systemParameter.TimeOut_OX);
                int err = 0;
                global.motion.SetRepDist(global.systemParameter.iAxisOX, 200000, ref err);
            }
        }


        /// <summary>
        /// 保存NG轴
        /// </summary>
        private void SaveTabNG()
        {
            if (isInittabMaintenance && global.systemIO.Axis.iAxisNG.Enable)
            {
                global.systemParameter.Units_NG = Common.Common.GetAndWriteParamChangeLog(Tbx_Units_NG, Lang.T("NG轴脉冲当量"), global.systemParameter.Units_NG);
                global.systemParameter.Lspeed_NG = Common.Common.GetAndWriteParamChangeLog(Tbx_Lspeed_NG, Lang.T("NG轴起始速度"), global.systemParameter.Lspeed_NG);
                global.systemParameter.Speed_NG = Common.Common.GetAndWriteParamChangeLog(Tbx_Speed_NG, Lang.T("NG轴运行速度"), global.systemParameter.Speed_NG);
                global.systemParameter.ManualSpeed_NG = Common.Common.GetAndWriteParamChangeLog(Tbx_ManualSpeed_NG, Lang.T("NG轴手动速度"), global.systemParameter.ManualSpeed_NG);
                global.systemParameter.Accel_NG = Common.Common.GetAndWriteParamChangeLog(Tbx_Accel_NG, Lang.T("NG轴加速度"), global.systemParameter.Accel_NG);
                global.systemParameter.Decel_NG = Common.Common.GetAndWriteParamChangeLog(Tbx_Decel_NG, Lang.T("NG轴减速度"), global.systemParameter.Decel_NG);
                global.systemParameter.Sramp_NG = Common.Common.GetAndWriteParamChangeLog(Tbx_Sramp_NG, Lang.T("NG轴S曲线速度"), global.systemParameter.Sramp_NG);
                global.systemParameter.Step_NG = Common.Common.GetAndWriteParamChangeLog(Tbx_Step_NG, Lang.T("NG轴寸动距离"), global.systemParameter.Step_NG);
                global.systemParameter.UnitsH_NG = Common.Common.GetAndWriteParamChangeLog(Tbx_UnitsH_NG, Lang.T("NG轴复归脉冲当量"), global.systemParameter.UnitsH_NG);
                global.systemParameter.LspeedH_NG = Common.Common.GetAndWriteParamChangeLog(Tbx_LspeedH_NG, Lang.T("NG轴复归起始速度"), global.systemParameter.LspeedH_NG);
                global.systemParameter.SpeedH_NG = Common.Common.GetAndWriteParamChangeLog(Tbx_SpeedH_NG, Lang.T("NG轴复归运行速度"), global.systemParameter.SpeedH_NG);
                global.systemParameter.AccelH_NG = Common.Common.GetAndWriteParamChangeLog(Tbx_AccelH_NG, Lang.T("NG轴复归加速度"), global.systemParameter.AccelH_NG);
                global.systemParameter.DecelH_NG = Common.Common.GetAndWriteParamChangeLog(Tbx_DecelH_NG, Lang.T("NG轴复归减速度"), global.systemParameter.DecelH_NG);
                global.systemParameter.CreepH_NG = Common.Common.GetAndWriteParamChangeLog(Tbx_CreepH_NG, Lang.T("NG轴复归爬行速度"), global.systemParameter.CreepH_NG);
                global.systemParameter.FsLimit_NG = Common.Common.GetAndWriteParamChangeLog(Tbx_FsLimit_NG, Lang.T("NG轴的正相软限位"), global.systemParameter.FsLimit_NG);
                global.systemParameter.RsLimit_NG = Common.Common.GetAndWriteParamChangeLog(Tbx_RsLimit_NG, Lang.T("NG轴的负相软限位"), global.systemParameter.RsLimit_NG);
            }
        }

        /// <summary>
        /// 保存WX轴
        /// </summary>
        private void SaveTabWX()
        {
            if (isInittabMaintenance && global.systemIO.Axis.iAxisWX.Enable)
            {
                global.systemParameter.Units_WX = Common.Common.GetAndWriteParamChangeLog(Tbx_Units_WX, Lang.T("WX轴脉冲当量"), global.systemParameter.Units_WX);
                global.systemParameter.Lspeed_WX = Common.Common.GetAndWriteParamChangeLog(Tbx_Lspeed_WX, Lang.T("WX轴起始速度"), global.systemParameter.Lspeed_WX);
                global.systemParameter.Speed_WX = Common.Common.GetAndWriteParamChangeLog(Tbx_Speed_WX, Lang.T("WX轴运行速度"), global.systemParameter.Speed_WX);
                global.systemParameter.ManualSpeed_WX = Common.Common.GetAndWriteParamChangeLog(Tbx_ManualSpeed_WX, Lang.T("WX轴手动速度"), global.systemParameter.ManualSpeed_WX);
                global.systemParameter.Accel_WX = Common.Common.GetAndWriteParamChangeLog(Tbx_Accel_WX, Lang.T("WX轴加速度"), global.systemParameter.Accel_WX);
                global.systemParameter.Decel_WX = Common.Common.GetAndWriteParamChangeLog(Tbx_Decel_WX, Lang.T("WX轴减速度"), global.systemParameter.Decel_WX);
                global.systemParameter.Sramp_WX = Common.Common.GetAndWriteParamChangeLog(Tbx_Sramp_WX, Lang.T("WX轴S曲线速度"), global.systemParameter.Sramp_WX);
                global.systemParameter.Step_WX = Common.Common.GetAndWriteParamChangeLog(Tbx_Step_WX, Lang.T("WX轴寸动距离"), global.systemParameter.Step_WX);
                global.systemParameter.UnitsH_WX = Common.Common.GetAndWriteParamChangeLog(Tbx_UnitsH_WX, Lang.T("WX轴复归脉冲当量"), global.systemParameter.UnitsH_WX);
                global.systemParameter.LspeedH_WX = Common.Common.GetAndWriteParamChangeLog(Tbx_LspeedH_WX, Lang.T("WX轴复归起始速度"), global.systemParameter.LspeedH_WX);
                global.systemParameter.SpeedH_WX = Common.Common.GetAndWriteParamChangeLog(Tbx_SpeedH_WX, Lang.T("WX轴复归运行速度"), global.systemParameter.SpeedH_WX);
                global.systemParameter.AccelH_WX = Common.Common.GetAndWriteParamChangeLog(Tbx_AccelH_WX, Lang.T("WX轴复归加速度"), global.systemParameter.AccelH_WX);
                global.systemParameter.DecelH_WX = Common.Common.GetAndWriteParamChangeLog(Tbx_DecelH_WX, Lang.T("WX轴复归减速度"), global.systemParameter.DecelH_WX);
                global.systemParameter.CreepH_WX = Common.Common.GetAndWriteParamChangeLog(Tbx_CreepH_WX, Lang.T("NWX轴复归爬行速度"), global.systemParameter.CreepH_WX);
                global.systemParameter.FsLimit_WX = Common.Common.GetAndWriteParamChangeLog(Tbx_FsLimit_WX, Lang.T("WX轴的正相软限位"), global.systemParameter.FsLimit_WX);
                global.systemParameter.RsLimit_WX = Common.Common.GetAndWriteParamChangeLog(Tbx_RsLimit_WX, Lang.T("WX轴的负相软限位"), global.systemParameter.RsLimit_WX);

                global.systemParameter.WXTransportLengt = Common.Common.GetAndWriteParamChangeLog(Tbx_TransportLength_WX, "WX TransportLengt", global.systemParameter.WXTransportLengt);
                global.systemParameter.WXTransportInterval = Common.Common.GetAndWriteParamChangeLog(Tbx_TransportInterval_WX, "WX TransportInterval", global.systemParameter.WXTransportInterval);
            }
        }

        /// <summary>
        /// 保存RF轴
        /// </summary>
        private void SaveTabRF()
        {
            if (isInittabMaintenance && global.systemIO.Axis.iAxisRF.Enable)
            {
                int err = 0;
                global.systemParameter.Units_RF = Common.Common.GetAndWriteParamChangeLog(Tbx_Units_RF, Lang.T("RF轴脉冲当量"), global.systemParameter.Units_RF);
                global.systemParameter.Lspeed_RF = Common.Common.GetAndWriteParamChangeLog(Tbx_Lspeed_RF, Lang.T("RF轴起始速度"), global.systemParameter.Lspeed_RF);
                global.systemParameter.Speed_RF = Common.Common.GetAndWriteParamChangeLog(Tbx_Speed_RF, Lang.T("RF轴运行速度"), global.systemParameter.Speed_RF);
                global.systemParameter.ManualSpeed_RF = Common.Common.GetAndWriteParamChangeLog(Tbx_ManualSpeed_RF, Lang.T("RF轴手动速度"), global.systemParameter.ManualSpeed_RF);
                global.systemParameter.Accel_RF = Common.Common.GetAndWriteParamChangeLog(Tbx_Accel_RF, Lang.T("RF轴加速度"), global.systemParameter.Accel_RF);
                global.systemParameter.Decel_RF = Common.Common.GetAndWriteParamChangeLog(Tbx_Decel_RF, Lang.T("RF轴减速度"), global.systemParameter.Decel_RF);
                global.systemParameter.Sramp_RF = Common.Common.GetAndWriteParamChangeLog(Tbx_Sramp_RF, Lang.T("RF轴S曲线速度"), global.systemParameter.Sramp_RF);
                global.systemParameter.Step_RF = Common.Common.GetAndWriteParamChangeLog(Tbx_Step_RF, Lang.T("RF轴寸动距离"), global.systemParameter.Step_RF);
                global.systemParameter.UnitsH_RF = Common.Common.GetAndWriteParamChangeLog(Tbx_UnitsH_RF, Lang.T("RF轴复归脉冲当量"), global.systemParameter.UnitsH_RF);
                global.systemParameter.LspeedH_RF = Common.Common.GetAndWriteParamChangeLog(Tbx_LspeedH_RF, Lang.T("RF轴复归起始速度"), global.systemParameter.LspeedH_RF);
                global.systemParameter.SpeedH_RF = Common.Common.GetAndWriteParamChangeLog(Tbx_SpeedH_RF, Lang.T("RF轴复归运行速度"), global.systemParameter.SpeedH_RF);
                global.systemParameter.AccelH_RF = Common.Common.GetAndWriteParamChangeLog(Tbx_AccelH_RF, Lang.T("RF轴复归加速度"), global.systemParameter.AccelH_RF);
                global.systemParameter.DecelH_RF = Common.Common.GetAndWriteParamChangeLog(Tbx_DecelH_RF, Lang.T("RF轴复归减速度"), global.systemParameter.DecelH_RF);
                global.systemParameter.CreepH_RF = Common.Common.GetAndWriteParamChangeLog(Tbx_CreepH_RF, Lang.T("RF轴复归爬行速度"), global.systemParameter.CreepH_RF);
                global.systemParameter.FsLimit_RF = Common.Common.GetAndWriteParamChangeLog(Tbx_FsLimit_RF, Lang.T("RF轴的正相软限位"), global.systemParameter.FsLimit_RF);
                global.systemParameter.RsLimit_RF = Common.Common.GetAndWriteParamChangeLog(Tbx_RsLimit_RF, Lang.T("RF轴的负相软限位"), global.systemParameter.RsLimit_RF);

                global.systemParameter.RFTransportLengt = Common.Common.GetAndWriteParamChangeLog(Tbx_TransportLength_RF, "RF TransportLengt", global.systemParameter.RFTransportLengt);
                global.systemParameter.RFTransportInterval = Common.Common.GetAndWriteParamChangeLog(Tbx_TransportInterval_RF, "RF TransportInterval", global.systemParameter.RFTransportInterval);
                global.motion.SetRepDist(global.systemParameter.iAxisRF, 20000, ref err);
            }
        }


        /// <summary>
        /// 保存OP轴
        /// </summary>
        private void SaveTabOP()
        {
            if (isInittabMaintenance && global.systemIO.Axis.iAxisOP.Enable)
            {
                global.systemParameter.Units_OP = Common.Common.GetAndWriteParamChangeLog(Tbx_Units_OP, Lang.T("RF轴脉冲当量"), global.systemParameter.Units_OP);
                global.systemParameter.Lspeed_OP = Common.Common.GetAndWriteParamChangeLog(Tbx_Lspeed_OP, Lang.T("RF轴起始速度"), global.systemParameter.Lspeed_OP);
                global.systemParameter.Speed_OP = Common.Common.GetAndWriteParamChangeLog(Tbx_Speed_OP, Lang.T("RF轴运行速度"), global.systemParameter.Speed_OP);
                global.systemParameter.ManualSpeed_OP = Common.Common.GetAndWriteParamChangeLog(Tbx_ManualSpeed_OP, Lang.T("RF轴手动速度"), global.systemParameter.ManualSpeed_OP);
                global.systemParameter.Accel_OP = Common.Common.GetAndWriteParamChangeLog(Tbx_Accel_OP, Lang.T("RF轴加速度"), global.systemParameter.Accel_OP);
                global.systemParameter.Decel_OP = Common.Common.GetAndWriteParamChangeLog(Tbx_Decel_OP, Lang.T("RF轴减速度"), global.systemParameter.Decel_OP);
                global.systemParameter.Sramp_OP = Common.Common.GetAndWriteParamChangeLog(Tbx_Sramp_OP, Lang.T("RF轴S曲线速度"), global.systemParameter.Sramp_OP);
                global.systemParameter.Step_OP = Common.Common.GetAndWriteParamChangeLog(Tbx_Step_OP, Lang.T("RF轴寸动距离"), global.systemParameter.Step_OP);
                global.systemParameter.UnitsH_OP = Common.Common.GetAndWriteParamChangeLog(Tbx_UnitsH_OP, Lang.T("RF轴复归脉冲当量"), global.systemParameter.UnitsH_OP);
                global.systemParameter.LspeedH_OP = Common.Common.GetAndWriteParamChangeLog(Tbx_LspeedH_OP, Lang.T("RF轴复归起始速度"), global.systemParameter.LspeedH_OP);
                global.systemParameter.SpeedH_OP = Common.Common.GetAndWriteParamChangeLog(Tbx_SpeedH_OP, Lang.T("RF轴复归运行速度"), global.systemParameter.SpeedH_OP);
                global.systemParameter.AccelH_OP = Common.Common.GetAndWriteParamChangeLog(Tbx_AccelH_OP, Lang.T("RF轴复归加速度"), global.systemParameter.AccelH_OP);
                global.systemParameter.DecelH_OP = Common.Common.GetAndWriteParamChangeLog(Tbx_DecelH_OP, Lang.T("RF轴复归减速度"), global.systemParameter.DecelH_OP);
                global.systemParameter.CreepH_OP = Common.Common.GetAndWriteParamChangeLog(Tbx_CreepH_OP, Lang.T("RF轴复归爬行速度"), global.systemParameter.CreepH_OP);
                global.systemParameter.FsLimit_OP = Common.Common.GetAndWriteParamChangeLog(Tbx_FsLimit_OP, Lang.T("RF轴的正相软限位"), global.systemParameter.FsLimit_OP);
                global.systemParameter.RsLimit_OP = Common.Common.GetAndWriteParamChangeLog(Tbx_RsLimit_OP, Lang.T("RF轴的负相软限位"), global.systemParameter.RsLimit_OP);

                global.systemParameter.OPPutPos = Common.Common.GetAndWriteParamChangeLog(Tbx_PutPos_OP, "OP TransportLengt", global.systemParameter.OPPutPos);
                global.systemParameter.OPOutPos = Common.Common.GetAndWriteParamChangeLog(Tbx_OutPos_OP, "OP TransportInterval", global.systemParameter.OPOutPos);
            }
        }
        /// <summary>
        /// 保存其他设定1
        /// </summary>
        private void SaveTabOther()
        {
            if (isInittabMaintenance)
            {
                global.systemParameter.PcbOutNG = Common.Common.GetAndWriteParamChangeLog(Cb_PcbOutNG, Lang.T("出料NG料盘功能X/Y(10)"), global.systemParameter.PcbOutNG);
                global.systemParameter.SafeDoorReleaseTime = Common.Common.GetAndWriteParamChangeLog(Tb_SafeDoorReleaseTime, Lang.T("安全门栓锁解除时间(min)"), global.systemParameter.SafeDoorReleaseTime);
                global.systemParameter.DustNegativeDelay = Common.Common.GetAndWriteParamChangeLog(Tb_DustNegativeDelay, Lang.T("集尘过负压延迟时间报警(sec)"), global.systemParameter.DustNegativeDelay);
                global.systemParameter.PcbOutCheckClose = Common.Common.GetAndWriteParamChangeLog(Cb_PcbOutCheckClose, Lang.T("出料移栽检测关闭(X21)"), global.systemParameter.PcbOutCheckClose);
                global.systemParameter.WasteCylinderNotDown = Common.Common.GetAndWriteParamChangeLog(Cb_WasteCylinderNotDown, Lang.T("废料_气缸不下降"), global.systemParameter.WasteCylinderNotDown);
                global.systemParameter.GratingSetting = Common.Common.GetAndWriteParamChangeLog(Cb_GratingSetting, Lang.T("光栅设定"), global.systemParameter.GratingSetting);
                global.systemParameter.PcbTaskFailAgain = Common.Common.GetAndWriteParamChangeLog(Cb_PcbTaskFailAgain, Lang.T("取料失败再取一次"), global.systemParameter.PcbTaskFailAgain);

                global.systemParameter.DustStopDelay = Common.Common.GetAndWriteParamChangeLog(Tb_DustStopDelay, Lang.T("集尘机延迟停止时间(m)"), global.systemParameter.DustStopDelay);
                global.systemParameter.VacuumOpenTime = Common.Common.GetAndWriteParamChangeLog(Tb_VacuumOpenTime, Lang.T("真空吸附时间(100ms)"), global.systemParameter.VacuumOpenTime);
                global.systemParameter.PcbInVacuumCloseTime = Common.Common.GetAndWriteParamChangeLog(Tb_PcbInVacuumCloseTime, Lang.T("入料吸附真空破时间(100ms)"), global.systemParameter.PcbInVacuumCloseTime);
                global.systemParameter.PcbOutVacuumCloseTime = Common.Common.GetAndWriteParamChangeLog(Tb_PcbOutVacuumCloseTime, Lang.T("出料吸附真空破时间(100ms)"), global.systemParameter.PcbOutVacuumCloseTime);
                global.systemParameter.TransferDualCylinder = Common.Common.GetAndWriteParamChangeLog(Cb_TransferDualCylinder, Lang.T("移载进出料气缸分离"), global.systemParameter.TransferDualCylinder);
                global.systemParameter.PlatVacuumCloseTime = Common.Common.GetAndWriteParamChangeLog(Tb_PlatVacuumCloseTime, Lang.T("平台吸附真空破时间(100ms)"), global.systemParameter.PlatVacuumCloseTime);
                global.systemParameter.VacuumGroupQty = Common.Common.GetAndWriteParamChangeLog(Tb_VacuumGroupQty, Lang.T("真空组数"), global.systemParameter.VacuumGroupQty);
                global.systemParameter.OutVacuumGroupQty = Common.Common.GetAndWriteParamChangeLog(Tb_OutVacuumGroupQty, Lang.T("真空组数"), global.systemParameter.OutVacuumGroupQty);
                global.systemParameter.FeedCylinder = Common.Common.GetAndWriteParamChangeLog(Cb_FeedCylinder, Lang.T("入料顶板气缸"), global.systemParameter.FeedCylinder);



            }
        }

        /// <summary>
        /// 保存其他设定2
        /// </summary>
        private void SaveTabOther2()
        {
            if (isInittabMaintenance)
            {
                // global.systemParameter.DischargePriority = Common.Common.GetAndWriteParamChangeLog(CmbDischargeSetting, System.Windows.Application.Current.Resources["DISCHARGE_PRIORITY"] as string, global.systemParameter.DischargePriority.ToString());

                // 进出料设置
                global.systemParameter.OutFirst_IX = Common.Common.GetAndWriteParamChangeLog(Cb_OutFirst_IX, Lang.T("进出料设置出料优先"), global.systemParameter.OutFirst_IX);
                global.systemParameter.NotDropWaste = Common.Common.GetAndWriteParamChangeLog(Cb_NotDropWaste, Lang.T("进出料设置无板边"), global.systemParameter.NotDropWaste);
                global.systemParameter.BeltKeepRun = Common.Common.GetAndWriteParamChangeLog(Cb_BeltKeepRun, Lang.T("进出料设置皮带一直运行"), global.systemParameter.BeltKeepRun);
                global.systemParameter.BeltConveyorStop = Common.Common.GetAndWriteParamChangeLog(Cb_BeltConveyorStop, Lang.T("进出料设置皮带输送末端停止"), global.systemParameter.BeltConveyorStop);
                global.systemParameter.BeltConveyorStep = Common.Common.GetAndWriteParamChangeLog(Cb_BeltConveyorStep, Lang.T("进出料设置皮带输送距离"), global.systemParameter.BeltConveyorStep);
                global.systemParameter.BeltToBelt = Common.Common.GetAndWriteParamChangeLog(Cb_BeltToBelt, Lang.T("进出料设置出料皮带对接外部皮带"), global.systemParameter.BeltToBelt);
                global.systemParameter.ExternalFixtures = Common.Common.GetAndWriteParamChangeLog(Cb_ExternalFixtures, Lang.T("进出料设置对接外部治具"), global.systemParameter.ExternalFixtures);
                global.systemParameter.ExternalFixtures2 = Common.Common.GetAndWriteParamChangeLog(Cb_ExternalFixtures2, Lang.T("进出料设置对接外部治具*2"), global.systemParameter.ExternalFixtures2);
                global.systemParameter.InternalFixture = Common.Common.GetAndWriteParamChangeLog(Cb_InternalFixture, Lang.T("进出料设置内部治具对接下游设备"), global.systemParameter.InternalFixture);
                global.systemParameter.InternalFixture2 = Common.Common.GetAndWriteParamChangeLog(Cb_InternalFixture2, Lang.T("进出料设置内部治具对接下游设备*2"), global.systemParameter.InternalFixture2);
                global.systemParameter.Discharge_Pulling_Enable = Common.Common.GetAndWriteParamChangeLog(Cb_Discharge_Pulling_Enable, Lang.T("选择出料拉带"), global.systemParameter.Discharge_Pulling_Enable);
                global.systemParameter.Discharge_Track_Enable = Common.Common.GetAndWriteParamChangeLog(Cb_Discharge_Track_Enable, Lang.T("选择出料轨道"), global.systemParameter.Discharge_Track_Enable);
                global.systemParameter.NG_Pull_Enable = Common.Common.GetAndWriteParamChangeLog(Cb_NG_Pull_Enable, Lang.T("选择NG拉带"), global.systemParameter.NG_Pull_Enable);
                global.systemParameter.NG_X_Enable = Common.Common.GetAndWriteParamChangeLog(Cb_NG_X_Enable, Lang.T("选择NG_X轴"), global.systemParameter.NG_X_Enable);
                global.systemParameter.Waste_Pull_Enable = Common.Common.GetAndWriteParamChangeLog(Cb_Waste_Pull_Enable, Lang.T("选择废料拉带"), global.systemParameter.Waste_Pull_Enable);
                global.systemParameter.CoverOper = Common.Common.GetAndWriteParamChangeLog<CoverOperType>(CmbWasteCloseCover, Lang.T("丢废板边盖板操作"), global.systemParameter.CoverOper);
                global.systemParameter.InMatNotUsedWasteVac = Common.Common.GetAndWriteParamChangeLog(Cb_InMatNotUsedWasteVac, "入料不启用废料真空", global.systemParameter.InMatNotUsedWasteVac);
                //global.systemParameter.PcbDecSpeed_MZ = Common.Common.GetAndWriteParamChangeLog(Tb_PcbDecSpeed_MZ, System.Windows.Application.Current.Resources["MZ_DEC_SPEED"] as string, global.systemParameter.PcbDecSpeed_MZ);
                global.systemParameter.FeedByMauch = Common.Common.GetAndWriteParamChangeLog(Cb_FeedByMauch, "多板入料模式", global.systemParameter.FeedByMauch);
                global.systemParameter.PassMode = Common.Common.GetAndWriteParamChangeLog(Cb_PassMode, "过板模式", global.systemParameter.PassMode);
                global.systemParameter.DischargeByMauch = Common.Common.GetAndWriteParamChangeLog(Cb_DischargeByMauch, "多板出料模式", global.systemParameter.DischargeByMauch);
                global.systemParameter.DownReflux = Common.Common.GetAndWriteParamChangeLog(Cb_DownReflux, Lang.T("底部回流"), global.systemParameter.DownReflux);
                global.systemParameter.KeepFeed = Common.Common.GetAndWriteParamChangeLog(Cb_KeepFeed, Lang.T("连续入料"), global.systemParameter.KeepFeed);

            }
        }

        /// <summary>
        /// 保存其他设定1
        /// </summary>
        private void SaveTabOtherNew()
        {
            if (isInittabMaintenance)
            {
                global.systemParameter.CoverOper = Common.Common.GetAndWriteParamChangeLog<CoverOperType>(CmbWasteCloseCover2, Lang.T("丢废板边盖板操作"), global.systemParameter.CoverOper);
                global.systemParameter.DischargePriority = Common.Common.GetAndWriteParamChangeLog<DischargePriorityEnum>(CmbDischargeSetting, Lang.T("出料优先级"), global.systemParameter.DischargePriority);
                global.systemParameter.FEWithTab = Common.Common.GetAndWriteParamChangeLog<FEWithTabEnum>(CmbFERail, Lang.T("进出料板边"), global.systemParameter.FEWithTab);

                global.systemParameter.DischargeModule = Common.Common.GetAndWriteParamChangeLog<DischargeModuleEnum>(CmbDischargeModule, Lang.T("出料模组"), global.systemParameter.DischargeModule);
                global.systemParameter.NgModule = Common.Common.GetAndWriteParamChangeLog<NgModuleEnum>(CmbNgModule, Lang.T("NG模组"), global.systemParameter.NgModule);
                //global.systemParameter.WasteDischargeMethod = Common.Common.GetAndWriteParamChangeLog<WasteDischargeMethodEnum>(CmbWasteDischargeMethod, System.Windows.Application.Current.Resources["WASTE_DISCHARGE_METHOD"] as string, global.systemParameter.WasteDischargeMethod);
                global.systemParameter.DeviceFlowType = (FlowType)Enum.Parse(typeof(FlowType), DeviceFlowDirection.SelectedItem.ToString(), false);
                global.systemParameter.RefluxFlowType = (FlowType)Enum.Parse(typeof(FlowType), RefluxTrackFlowDirection.SelectedItem.ToString(), false);
                global.systemParameter.DischargeType = (DischargeTypeEnum)Enum.Parse(typeof(DischargeTypeEnum), CmbDischargeType.SelectedItem.ToString(), false);
                global.systemParameter.WasteDischargeMethod = (WasteDischargeMethodEnum)Enum.Parse(typeof(WasteDischargeMethodEnum), CmbWasteDischargeMethod.SelectedItem.ToString(), false);
            }
        }

        /// <summary>
        /// 保存扩展模块设定
        /// </summary>
        private void SaveTabExtend()
        {
            if (isInitTabExtend)
            {
                global.systemParameter.bUseWind = Common.Common.GetAndWriteParamChangeLog(Cb_EnableWindTest, Lang.T("是否使用上集尘风速监控"), global.systemParameter.bUseWind);
                global.systemParameter.bUseWind2 = Common.Common.GetAndWriteParamChangeLog(Cb_EnableWindTest2, Lang.T("是否使用下集尘风速监控"), global.systemParameter.bUseWind2);
                global.systemParameter.bUseChiefTest= Common.Common.GetAndWriteParamChangeLog(Cb_EnableChiefAxisTest, Lang.T("是否使用主轴1监控"), global.systemParameter.bUseChiefTest);
                global.systemParameter.bUseChiefTest2 = Common.Common.GetAndWriteParamChangeLog(Cb_EnableChiefAxisTest2, Lang.T("是否使用主轴2监控"), global.systemParameter.bUseChiefTest2);
                global.systemParameter.WindCom = Common.Common.GetAndWriteParamChangeLog(Cb_WindCom, Lang.T("COM口:"), global.systemParameter.WindCom);
                global.systemParameter.WindCom2 = Common.Common.GetAndWriteParamChangeLog(Cb_WindCom, Lang.T("COM口:"), global.systemParameter.WindCom2);
                global.systemParameter.ChiefTestCom = Common.Common.GetAndWriteParamChangeLog(Cb_MainAixCom, Lang.T("主轴监控串口"), global.systemParameter.ChiefTestCom);
                global.systemParameter.ChiefTestCom2 = Common.Common.GetAndWriteParamChangeLog(Cb_MainAixCom2, Lang.T("主轴监控串口2"), global.systemParameter.ChiefTestCom2);

                global.systemParameter.WindSpecUp = Common.Common.GetAndWriteParamChangeLog(Tb_SPEC_UL, Lang.T("上集尘风速上限"), global.systemParameter.WindSpecUp);
                global.systemParameter.WindSpecDn = Common.Common.GetAndWriteParamChangeLog(Tb_SPEC_DL, Lang.T("上集尘风速下限"), global.systemParameter.WindSpecDn);
                global.systemParameter.WindSpecUp2 = Common.Common.GetAndWriteParamChangeLog(Tb_SPEC_UL2, Lang.T("下集尘风速上限"), global.systemParameter.WindSpecUp2);
                global.systemParameter.WindSpecDn2 = Common.Common.GetAndWriteParamChangeLog(Tb_SPEC_DL2, Lang.T("下集尘风速下限"), global.systemParameter.WindSpecDn2);


            }
        }



        #endregion
        private bool CheckParValueDefault(ref string ErrDesc)
        {
            

            bool rst = true;
            if (global.systemParameter.EnableRightPlatform && global.systemParameter.EnableLeftPlatform && global.IsDoublePlat) { global.systemParameter.EnableRightPlatform=false; global.systemParameter.EnableLeftPlatform = false; rst = false; ErrDesc =  Lang.T("双平台不能同时屏蔽") + Lang.T("\r\n 默认值已启用."); }
            if (global.systemParameter.EnableLeftPlatform  && !global.IsDoublePlat) { global.systemParameter.EnableLeftPlatform = false; rst = false; ErrDesc = Lang.T("单平台不能屏蔽") + Lang.T("\r\n 默认值已启用."); }

            if (global.systemParameter.TransportLength_IX <= 0) { global.systemParameter.TransportLength_IX = 300; rst = false; ErrDesc = Lang.T("入料拉带")+"\r\n"+Lang.T("输出长度") + Lang.T("\r\n 默认值已启用."); }


            if (global.systemParameter.TransportInterval_IX <= 0) { global.systemParameter.TransportInterval_IX = 300; rst = false; ErrDesc = Lang.T("入料拉带") + "\r\n" + Lang.T("输出间隔") + Lang.T("\r\n 默认值已启用."); }
            

            if (global.systemParameter.TransportLength_OX <= 0) { global.systemParameter.TransportLength_OX = 300; rst = false; ErrDesc = Lang.T("出料拉带") + "\r\n" + Lang.T("输出长度") + Lang.T("\r\n 默认值已启用."); }

            if (global.systemParameter.TransportInterval_OX <= 0) { global.systemParameter.TransportInterval_OX = 300; rst = false; ErrDesc = Lang.T("出料拉带") + "\r\n" + Lang.T("输出间隔") + Lang.T("\r\n 默认值已启用."); }

            
            if (global.systemParameter.WXTransportLengt <= 0) { global.systemParameter.WXTransportLengt = 300; rst = false; ErrDesc = Lang.T("废料拉带") + "\r\n" + Lang.T("输出长度") + Lang.T("\r\n 默认值已启用."); }

            if (global.systemParameter.WXTransportInterval <= 0) { global.systemParameter.WXTransportInterval = 300; rst = false; ErrDesc = Lang.T("废料拉带") + "\r\n" + Lang.T("输出间隔") + Lang.T("\r\n 默认值已启用."); }
                  


            if (global.systemParameter.RFTransportLengt <= 0) { global.systemParameter.RFTransportLengt = 300; rst = false; ErrDesc = Lang.T("回流轨道") + "\r\n" + Lang.T("输出长度") + Lang.T("\r\n 默认值已启用."); }

            if (global.systemParameter.RFTransportInterval <= 0) { global.systemParameter.RFTransportInterval = 300; rst = false; ErrDesc = Lang.T("回流轨道") + "\r\n" + Lang.T("输出间隔") + Lang.T("\r\n 默认值已启用."); }

            if (global.systemParameter.TimeOut_IX <= 0) { global.systemParameter.TimeOut_IX = 10; rst = false; ErrDesc = Lang.T("入料超时(s)") + Lang.T("\r\n 默认值已启用."); }
            if (global.systemParameter.TimeOut_OX <= 0) { global.systemParameter.TimeOut_OX = 10; rst = false; ErrDesc = Lang.T("出料超时(s)") + Lang.T("\r\n 默认值已启用."); }


                    return rst;
        }
        /// <summary>
        /// 保存按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Ok_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (setLoginWindow != null)
                {
                    setLoginWindow.Close();
                }
                bool ret = CheckZAxisRaised();
                if (!ret) return;

                if (Convert.ToDouble(Tb_LeftWorkHeight.Text) < global.systemParameter.LeftUpCutter)
                {
                    Tb_LeftWorkHeight.Text = global.systemParameter.LeftUpCutter.ToString("f3");
                }

                if (Convert.ToDouble(Tb_RightWorkHeight.Text) < global.systemParameter.RightUpCutter)
                {
                    Tb_RightWorkHeight.Text = global.systemParameter.RightUpCutter.ToString("f3");
                }

                if (Convert.ToDouble(Tb_LeftWorkHeight2.Text) < global.systemParameter.LeftUpCutter)
                {
                    Tb_LeftWorkHeight2.Text = global.systemParameter.LeftUpCutter.ToString("f3");
                }

                if (Convert.ToDouble(Tb_RightWorkHeight2.Text) < global.systemParameter.RightUpCutter)
                {
                    Tb_RightWorkHeight2.Text = global.systemParameter.RightUpCutter.ToString("f3");
                }

                //保存各Tab页相应参数        
                SaveTabEnvironmental();
                SaveTabIX();
                SaveTabIY();
                SaveTabMR();
                SaveTabCJ();
                SaveTabMX();
                SaveTabMX2();
                SaveTabMY();
                SaveTabMZ();
                SaveTabMZ2();
                SaveTabOther();
                SaveTabOther2();
                SaveTabOX();
                SaveTabOY();
                SaveTabNG();
                SaveTabWX();
                SaveTabPermission();
                SaveMesSetting();
                SaveTabR();
                SaveTabSoftware();
                SaveTabWork();
                SaveTabX1();
                SaveTabX2();
                ret = SaveTabY1();
                if (!ret) return;
                ret = SaveTabY2();
                if (!ret) return;
                SaveTabZ();
                SaveTabZ2();
                SaveTabRF();
                SaveTabOP();
                SaveTabSystem();
                SaveTabMachine();
                SaveTabOtherNew();
                SaveTabExtend();
                //初始化设备对应默认参数
                Common.Common.InitDevicesParam();

                // 更新机器上传状态到MES间隔时间
                global.uploadMachineStatusInterval = int.TryParse(Seprays.MES.Tools.Utils.getIniFile("BaseSetting_AllMes", "MachineStatusUploadInterval"), out int mesDataTemp1) ? mesDataTemp1 : 0;

                if (global.systemParameter.SinglePlatMode)
                {
                    if (global.RPlat != null)
                    {
                        global.motion.AddAxis(global.RPlat.DevParameter.AxisIndex, global.LPlat.DevParameter.AxisIndex, ref MoErr);
                        MainWindow.mainWindow.SetRightPropertyVisable(false);//设置右侧切割路径文档及按钮是否可见
                    }
                }
                else
                {
                    if (global.RPlat != null)
                    {
                        global.motion.AddAxis(global.RPlat.DevParameter.AxisIndex, -1, ref MoErr);
                        //switch (SystemCofigXml.ModelType)
                        //{
                        //    case "ZM360AT":
                        //        break;
                        //    default:
                        MainWindow.mainWindow.SetRightPropertyVisable(true);//设置右侧切割路径文档及按钮是否可见
                        //        break;
                        //}
                    }

                }
                Common.Common.SaveSystemData();
                SystemParam systemParameter0 = BinaryFormatterClass.Deserialize() as SystemParam;



                if (!Directory.Exists(global.systemParameter.LeftProjPath))
                {
                    Directory.CreateDirectory(global.systemParameter.LeftProjPath);
                }
                Common.Common.SaveProductData(true);



                if (!Directory.Exists(global.systemParameter.RightProjPath))
                {
                    Directory.CreateDirectory(global.systemParameter.RightProjPath);
                }
                Common.Common.SaveProductData(false);

                //下放轴参数到控制卡
                List<AxisParameter> axisParameters = new List<AxisParameter>();
                if (global.systemParameter.iAxisX != -1)
                {
                    AxisParameter ax1 = Common.Common.InitializationController(global.systemParameter.iAxisX);
                    axisParameters.Add(ax1);
                }
                if (global.systemParameter.iAxisX2 != -1)
                {
                    AxisParameter ax2 = Common.Common.InitializationController(global.systemParameter.iAxisX2);
                    axisParameters.Add(ax2);
                }
                if (global.systemParameter.iAxisY1 != -1)
                {
                    AxisParameter ax3 = Common.Common.InitializationController(global.systemParameter.iAxisY1);
                    axisParameters.Add(ax3);
                }
                if (global.systemParameter.iAxisY2 != -1)
                {
                    AxisParameter ax4 = Common.Common.InitializationController(global.systemParameter.iAxisY2);
                    axisParameters.Add(ax4);
                }
                if (global.systemParameter.iAxisMX != -1)
                {
                    AxisParameter ax5 = Common.Common.InitializationController(global.systemParameter.iAxisMX);
                    axisParameters.Add(ax5);
                }
                if (global.systemParameter.iAxisMY != -1)
                {
                    AxisParameter ax6 = Common.Common.InitializationController(global.systemParameter.iAxisMY);
                    axisParameters.Add(ax6);
                }
                if (global.systemParameter.iAxisZ != -1)
                {
                    AxisParameter ax7 = Common.Common.InitializationController(global.systemParameter.iAxisZ);
                    axisParameters.Add(ax7);
                }
                if (global.systemParameter.iAxisZ2 != -1)
                {
                    AxisParameter ax8 = Common.Common.InitializationController(global.systemParameter.iAxisZ2);
                    axisParameters.Add(ax8);
                }
                if (global.systemParameter.iAxisMZ != -1)
                {
                    AxisParameter ax9 = Common.Common.InitializationController(global.systemParameter.iAxisMZ);
                    axisParameters.Add(ax9);
                }
                if (global.systemParameter.iAxisMR != -1)
                {
                    AxisParameter ax10 = Common.Common.InitializationController(global.systemParameter.iAxisMR);
                    axisParameters.Add(ax10);
                }
                if (global.systemParameter.iAxisR != -1)
                {
                    AxisParameter ax11 = Common.Common.InitializationController(global.systemParameter.iAxisR);
                    axisParameters.Add(ax11);
                }
                if (global.systemParameter.iAxisS != -1)
                {
                    AxisParameter ax12 = Common.Common.InitializationController(global.systemParameter.iAxisS);
                    axisParameters.Add(ax12);
                }
                if (global.systemParameter.iAxisMX2 != -1)
                {
                    AxisParameter ax19 = Common.Common.InitializationController(global.systemParameter.iAxisMX2);
                    axisParameters.Add(ax19);
                }
                if (global.systemParameter.iAxisMZ2 != -1)
                {
                    AxisParameter ax20 = Common.Common.InitializationController(global.systemParameter.iAxisMZ2);
                    axisParameters.Add(ax20);
                }

                if (global.systemParameter.iAxisIX != -1)
                {
                    AxisParameter ax13 = Common.Common.InitializationController(global.systemParameter.iAxisIX);
                    axisParameters.Add(ax13);
                }
                if (global.systemParameter.iAxisIX2 != -1)
                {
                    AxisParameter ax14 = Common.Common.InitializationController(global.systemParameter.iAxisIX2);
                    axisParameters.Add(ax14);
                }
                if (global.systemParameter.iAxisIY != -1)
                {
                    AxisParameter ax15 = Common.Common.InitializationController(global.systemParameter.iAxisIY);
                    axisParameters.Add(ax15);
                }

                if (global.systemParameter.iAxisOX != -1)
                {
                    AxisParameter ax16 = Common.Common.InitializationController(global.systemParameter.iAxisOX);
                    axisParameters.Add(ax16);
                }
                if (global.systemParameter.iAxisOY != -1)
                {
                    AxisParameter ax17 = Common.Common.InitializationController(global.systemParameter.iAxisOY);
                    axisParameters.Add(ax17);
                }
                if (global.systemParameter.iAxisWX != -1)
                {
                    AxisParameter ax18 = Common.Common.InitializationController(global.systemParameter.iAxisWX);
                    axisParameters.Add(ax18);
                }
                if (global.systemParameter.iAxisRF != -1)
                {
                    AxisParameter ax19 = Common.Common.InitializationController(global.systemParameter.iAxisRF);
                    axisParameters.Add(ax19);
                }
                if (global.systemParameter.iAxisCJ != -1)
                {
                    AxisParameter ax20 = Common.Common.InitializationController(global.systemParameter.iAxisCJ);
                    axisParameters.Add(ax20);
                }
                if (global.systemParameter.iAxisOP != -1)
                {
                    AxisParameter ax21 = Common.Common.InitializationController(global.systemParameter.iAxisOP);
                    axisParameters.Add(ax21);
                }
                int err = 0;
                global.motion.InitAxis(axisParameters, ref err);

                //下放移载参数
                err = 0;
                global.palletize.Init(global.leftParameter, global.systemParameter, global.systemIO, global.motion,
                                       global.plc, global.LPlat, global.RPlat, global.PType, ref err);


                SystemIO.Save(global.systemIO);
                if (!IsUMaintenance)
                {
                    if (global.Machine.currMachineState == MachineState.OPERATE)
                    {
                        if (MainWindow.RESET)
                        {
                            global.Machine.SetMachineState(MachineState.STANDBY);
                        }
                        else
                        {
                            global.Machine.SetMachineState(MachineState.IDEL);
                        }



                    }
                }
                else
                {
                    MainWindow.RESET = false;
                    global.Machine.SetMachineState(MachineState.IDEL);
                }

                MainWindow.mainWindow.InitMainUI();
                MainWindow.mainWindow.MainControlEnable();
                string errMsg = "";
                if (!CheckParValueDefault(ref errMsg))
                {
                   
                    MessageBox.Show(Lang.T("参数设置异常！\r\n请检查参数。")+ errMsg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

            

                this.Close();
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
                MessageBox.Show(Lang.T("参数设置异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }

            dpTimer.Stop();
            dpTimerIO.Stop();
            MainWindow.mainWindow.dpTimer.Start();
            MainWindow.mainWindow.sidePanel.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// 取消
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Cancel_Click(object sender, RoutedEventArgs e)
        {
            //
            if (setLoginWindow != null)
            {
                setLoginWindow.Close();
            }
            bool ret = CheckZAxisRaised();
            if (!ret) return;

            if (!IsUMaintenance)
            {
                //App.Current.Dispatcher.Invoke((Action)delegate ()
                //{
                //    bool[] Enable = new bool[15] { true, false, false, false, false, false, false, true, true, false, false, false, false, false, false };
                //    MainWindow.mainWindow.MainControlEnable(Enable);
                //});
                if (global.Machine.currMachineState == MachineState.OPERATE)
                {
                    if (MainWindow.RESET)
                    {
                        global.Machine.SetMachineState(MachineState.STANDBY);
                    }
                    else
                    {
                        global.Machine.SetMachineState(MachineState.IDEL);
                    }
                }
            }
            else
            {
                //App.Current.Dispatcher.Invoke((Action)delegate ()
                //{
                //    bool[] Enable = new bool[15] { true, false, false, false, false, false, false, true, true, false, false, false, false, false, false };
                //    MainWindow.mainWindow.MainControlEnable(Enable);
                MainWindow.RESET = false;
                global.Machine.SetMachineState(MachineState.IDEL);
                //});
            }
            MainWindow.mainWindow.MainControlEnable();
            this.Close();
            parameterWindow = null;
            try
            {
                BinaryFormatterClass.filename = System.Windows.Forms.Application.StartupPath + "\\SysParam.dat";
                global.systemParameter = BinaryFormatterClass.Deserialize() as SystemParam;


                Cb_SinglePlatMode.IsChecked = global.systemParameter.SinglePlatMode;
                if (global.systemParameter.SinglePlatMode)
                {
                    MainWindow.mainWindow.SetRightPropertyVisable(false);//设置右侧切割路径文档及按钮是否可见
                }
                else
                {
                    if (global.RPlat != null)
                    {
                        MainWindow.mainWindow.SetRightPropertyVisable(true);//设置右侧切割路径文档及按钮是否可见
                    }
                }
            }
            catch { }

            dpTimer.Stop();
            dpTimerIO.Stop();
            MainWindow.mainWindow.dpTimer.Start();
            MainWindow.mainWindow.sidePanel.Visibility = Visibility.Visible;
        }

        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            //var textBox = sender as TextBox;
            ////这是对中文值的判断
            //if (textBox == null) return;
            //Regex numbeRegex = new Regex("^[.][0-9]+$|^[0-9]*[.]{0,1}[0-9]*$");
            //e.Handled = !numbeRegex.IsMatch(textBox.Text.Insert(textBox.SelectionStart, e.Text));
            //textBox.Text = textBox.Text.Trim();

            var textBox = sender as TextBox;
            //这是对中文值的判断
            if (textBox == null) return;
            string Rx = @"^\+?(:?(:?\d+\.\d+)|(:?\d+))|(-?\d+)(\.\d+)?$";
            if (Regex.IsMatch(e.Text, Rx))
            {
                textBox.Text = textBox.Text.Trim();
            }
        }

        private void Dptimer_Tick(object sender, EventArgs e)
        {
            try
            {
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    int err = 0;
                    AxisStatus status = new AxisStatus();
                    uint ioValue = 0;
                    nAxis = Convert.ToInt32(Cb_iAxisZ.Text);
                    if (nAxis != -1 && TabZ1.IsSelected)
                    {

                        global.motion.GetStatus(nAxis, ref status, ref err);
                        if (global.systemIO.Input.CutterCheck.enable && global.systemIO.Input.CutterCheck.index != -1)
                        {
                            global.motion.GetInput(global.systemIO.Input.CutterCheck.index, ref ioValue, ref err);
                            if (ioValue == 1)
                            {
                                Z1_Check_Btn.Style = FindResource("ButtonStyle8") as Style;
                            }
                            else
                            {
                                Z1_Check_Btn.Style = FindResource("ButtonStyle7") as Style;
                            }
                        }
                        Tb_RunState_Z.Text = Convert.ToString(status.Moving == MotionStatus.Motionless ? Lang.T("停止中") : Lang.T("运行中"));
                        Tb_Curpos_Z.Text = status.Position.ToString("f3");
                        Tb_Cursp_Z.Text = status.Velocity.ToString("f3");
                        if (err != 0 && err != 30000)
                        {
                            dpTimer.Stop();
                            Common.Common.ShowMessageBox(err);
                        }
                    }

                    nAxis = Convert.ToInt32(Cb_iAxisZ2.Text);
                    if (nAxis != -1 && TabZ2.IsSelected)
                    {
                        global.motion.GetStatus(nAxis, ref status, ref err);
                        if (global.systemIO.Input.CutterCheck2.enable && global.systemIO.Input.CutterCheck2.index != -1)
                        {
                            global.motion.GetInput(global.systemIO.Input.CutterCheck2.index, ref ioValue, ref err);
                            if (ioValue == 1)
                            {
                                Z2_Check_Btn.Style = FindResource("ButtonStyle8") as Style;
                            }
                            else
                            {
                                Z2_Check_Btn.Style = FindResource("ButtonStyle7") as Style;
                            }
                        }
                        Tb_RunState_Z2.Text = Convert.ToString(status.Moving == MotionStatus.Motionless ? Lang.T("停止中") : Lang.T("运行中"));
                        Tb_Curpos_Z2.Text = status.Position.ToString("f3");
                        Tb_Cursp_Z2.Text = status.Velocity.ToString("f3");
                        if (err != 0 && err != 30000)
                        {
                            dpTimer.Stop();
                            Common.Common.ShowMessageBox(err);
                        }
                    }

                    nAxis = Convert.ToInt32(Cb_iAxisX.Text);
                    if (nAxis != -1 && TabX1.IsSelected)
                    {
                        global.motion.GetStatus(nAxis, ref status, ref err);

                        Tb_RunState_X.Text = Convert.ToString(status.Moving == MotionStatus.Motionless ? Lang.T("停止中") : Lang.T("运行中"));
                        Tb_Curpos_X.Text = status.Position.ToString("f3");
                        Tb_Cursp_X.Text = status.Velocity.ToString("f3");
                        if (err != 0 && err != 30000)
                        {
                            dpTimer.Stop();
                            Common.Common.ShowMessageBox(err);
                        }
                    }

                    nAxis = Convert.ToInt32(Cb_iAxisX2.Text);
                    if (nAxis != -1 && TabX2.IsSelected)
                    {
                        global.motion.GetStatus(nAxis, ref status, ref err);

                        Tb_RunState_X2.Text = Convert.ToString(status.Moving == MotionStatus.Motionless ? Lang.T("停止中") : Lang.T("运行中"));
                        Tb_Curpos_X2.Text = status.Position.ToString("f3");
                        Tb_Cursp_X2.Text = status.Velocity.ToString("f3");
                        if (err != 0 && err != 30000)
                        {
                            dpTimer.Stop();
                            Common.Common.ShowMessageBox(err);
                        }
                    }

                    nAxis = Convert.ToInt32(Cb_iAxisY1.Text);
                    if (nAxis != -1 && TabY1.IsSelected)
                    {
                        global.motion.GetStatus(nAxis, ref status, ref err);
                        if (global.systemIO.Input.LeftCutterCheck.enable && global.systemIO.Input.LeftCutterCheck.index != -1)
                        {
                            global.motion.GetInput(global.systemIO.Input.LeftCutterCheck.index, ref ioValue, ref err);
                            if (ioValue == 1)
                            {
                                Y1_Check_Btn.Style = FindResource("ButtonStyle8") as Style;
                            }
                            else
                            {
                                Y1_Check_Btn.Style = FindResource("ButtonStyle7") as Style;
                            }
                        }
                        Tb_RunState_Y1.Text = Convert.ToString(status.Moving == MotionStatus.Motionless ? Lang.T("停止中") : Lang.T("运行中"));
                        Tb_Curpos_Y1.Text = status.Position.ToString("f3");
                        Tb_Cursp_Y1.Text = status.Velocity.ToString("f3");
                        if (err != 0 && err != 30000)
                        {
                            dpTimer.Stop();
                            Common.Common.ShowMessageBox(err);
                        }
                    }

                    nAxis = Convert.ToInt32(Cb_iAxisY2.Text);
                    if (nAxis != -1 && TabY2.IsSelected)
                    {
                        global.motion.GetStatus(nAxis, ref status, ref err);
                        if (global.systemIO.Input.RightCutterCheck.enable && global.systemIO.Input.RightCutterCheck.index != -1)
                        {
                            global.motion.GetInput(global.systemIO.Input.RightCutterCheck.index, ref ioValue, ref err);
                            if (ioValue == 1)
                            {
                                Y2_Check_Btn.Style = FindResource("ButtonStyle8") as Style;
                            }
                            else
                            {
                                Y2_Check_Btn.Style = FindResource("ButtonStyle7") as Style;
                            }
                        }
                        Tb_RunState_Y2.Text = Convert.ToString(status.Moving == MotionStatus.Motionless ? Lang.T("停止中") : Lang.T("运行中"));
                        Tb_Curpos_Y2.Text = status.Position.ToString("f3");
                        Tb_Cursp_Y2.Text = status.Velocity.ToString("f3");
                        if (err != 0 && err != 30000)
                        {
                            dpTimer.Stop();
                            Common.Common.ShowMessageBox(err);
                        }
                    }

                    nAxis = Convert.ToInt32(Cb_iAxisR.Text);
                    if (nAxis != -1 && TabR.IsSelected)
                    {
                        global.motion.GetStatus(nAxis, ref status, ref err);

                        Tb_RunState_R.Text = Convert.ToString(status.Moving == MotionStatus.Motionless ? Lang.T("停止中") : Lang.T("运行中"));
                        Tb_Curpos_R.Text = status.Position.ToString("f3");
                        Tb_Cursp_R.Text = status.Velocity.ToString("f3");
                        if (err != 0 && err != 30000)
                        {
                            dpTimer.Stop();
                            Common.Common.ShowMessageBox(err);
                        }
                    }

                    nAxis = Convert.ToInt32(Cb_iAxisMX.Text);
                    if (nAxis != -1 && TabMX.IsSelected)
                    {
                        global.motion.GetStatus(nAxis, ref status, ref err);

                        Tb_RunState_MX.Text = Convert.ToString(status.Moving == MotionStatus.Motionless ? Lang.T("停止中") : Lang.T("运行中"));
                        Tb_Curpos_MX.Text = status.Position.ToString("f3");
                        Tb_Cursp_MX.Text = status.Velocity.ToString("f3");
                        if (err != 0 && err != 30000)
                        {
                            dpTimer.Stop();
                            Common.Common.ShowMessageBox(err);
                        }
                    }
                    nAxis = Convert.ToInt32(Cb_iAxisMX2.Text);
                    if (nAxis != -1 && TabMX2.IsSelected)
                    {
                        global.motion.GetStatus(nAxis, ref status, ref err);

                        Tb_RunState_MX2.Text = Convert.ToString(status.Moving == MotionStatus.Motionless ? Lang.T("停止中") : Lang.T("运行中"));
                        Tb_Curpos_MX2.Text = status.Position.ToString("f3");
                        Tb_Cursp_MX2.Text = status.Velocity.ToString("f3");
                        if (err != 0 && err != 30000)
                        {
                            dpTimer.Stop();
                            Common.Common.ShowMessageBox(err);
                        }
                    }
                    nAxis = Convert.ToInt32(Cb_iAxisMZ.Text);
                    if (nAxis != -1 && TabMZ.IsSelected)
                    {
                        global.motion.GetStatus(nAxis, ref status, ref err);

                        Tb_RunState_MZ.Text = Convert.ToString(status.Moving == MotionStatus.Motionless ? Lang.T("停止中") : Lang.T("运行中"));
                        Tb_Curpos_MZ.Text = status.Position.ToString("f3");
                        Tb_Cursp_MZ.Text = status.Velocity.ToString("f3");
                        if (err != 0 && err != 30000)
                        {
                            dpTimer.Stop();
                            Common.Common.ShowMessageBox(err);
                        }
                    }
                    nAxis = Convert.ToInt32(Cb_iAxisMZ2.Text);
                    if (nAxis != -1 && TabMZ2.IsSelected)
                    {
                        global.motion.GetStatus(nAxis, ref status, ref err);

                        Tb_RunState_MZ2.Text = Convert.ToString(status.Moving == MotionStatus.Motionless ? Lang.T("停止中") : Lang.T("运行中"));
                        Tb_Curpos_MZ2.Text = status.Position.ToString("f3");
                        Tb_Cursp_MZ2.Text = status.Velocity.ToString("f3");
                        if (err != 0 && err != 30000)
                        {
                            dpTimer.Stop();
                            Common.Common.ShowMessageBox(err);
                        }
                    }
                    nAxis = Convert.ToInt32(Cb_iAxisMY.Text);
                    if (nAxis != -1 && TabMY.IsSelected)
                    {
                        global.motion.GetStatus(nAxis, ref status, ref err);

                        Tb_RunState_MY.Text = Convert.ToString(status.Moving == MotionStatus.Motionless ? Lang.T("停止中") : Lang.T("运行中"));
                        Tb_Curpos_MY.Text = status.Position.ToString("f3");
                        Tb_Cursp_MY.Text = status.Velocity.ToString("f3");
                        if (err != 0 && err != 30000)
                        {
                            dpTimer.Stop();
                            Common.Common.ShowMessageBox(err);
                        }
                    }
                    nAxis = Convert.ToInt32(Cb_iAxisMR.Text);
                    if (nAxis != -1 && TabMR.IsSelected)
                    {
                        global.motion.GetStatus(nAxis, ref status, ref err);

                        Tb_RunState_MR.Text = Convert.ToString(status.Moving == MotionStatus.Motionless ? Lang.T("停止中") : Lang.T("运行中"));
                        Tb_Curpos_MR.Text = status.Position.ToString("f3");
                        Tb_Cursp_MR.Text = status.Velocity.ToString("f3");
                        if (err != 0 && err != 30000)
                        {
                            dpTimer.Stop();
                            Common.Common.ShowMessageBox(err);
                        }
                    }

                    nAxis = Convert.ToInt32(Cb_iAxisCJ.Text);
                    if (nAxis != -1 && TabCJ.IsSelected)
                    {
                        global.motion.GetStatus(nAxis, ref status, ref err);

                        Tb_RunState_CJ.Text = Convert.ToString(status.Moving == MotionStatus.Motionless ? Lang.T("停止中") : Lang.T("运行中"));
                        Tb_Curpos_CJ.Text = status.Position.ToString("f3");
                        Tb_Cursp_CJ.Text = status.Velocity.ToString("f3");
                        if (err != 0 && err != 30000)
                        {
                            dpTimer.Stop();
                            Common.Common.ShowMessageBox(err);
                        }
                    }

                    nAxis = Convert.ToInt32(Cb_iAxisIY.Text);
                    if (nAxis != -1 && TabIY.IsSelected)
                    {

                        global.motion.GetStatus(nAxis, ref status, ref err);

                        Tb_RunState_IY.Text = Convert.ToString(status.Moving == MotionStatus.Motionless ? Lang.T("停止中") : Lang.T("运行中"));
                        Tb_Curpos_IY.Text = status.Position.ToString("f3");
                        Tb_Cursp_IY.Text = status.Velocity.ToString("f3");
                        if (err != 0 && err != 30000)
                        {
                            dpTimer.Stop();
                            Common.Common.ShowMessageBox(err);
                        }
                    }

                    nAxis = Convert.ToInt32(Cb_iAxisOP.Text);
                    if (nAxis != -1 && TabOP.IsSelected)
                    {

                        global.motion.GetStatus(nAxis, ref status, ref err);

                        Tb_RunState_OP.Text = Convert.ToString(status.Moving == MotionStatus.Motionless ? Lang.T("停止中") : Lang.T("运行中"));
                        Tb_Curpos_OP.Text = status.Position.ToString("f3");
                        Tb_Cursp_OP.Text = status.Velocity.ToString("f3");
                        if (err != 0 && err != 30000)
                        {
                            dpTimer.Stop();
                            Common.Common.ShowMessageBox(err);
                        }
                    }

                    nAxis = Convert.ToInt32(Cb_iAxisOY.Text);
                    if (nAxis != -1 && TabOY.IsSelected)
                    {
                        global.motion.GetStatus(nAxis, ref status, ref err);
                        Tb_RunState_OY.Text = Convert.ToString(status.Moving == MotionStatus.Motionless ? Lang.T("停止中") : Lang.T("运行中"));
                        Tb_Curpos_OY.Text = status.Position.ToString("f3");
                        Tb_Cursp_OY.Text = status.Velocity.ToString("f3");
                        if (err != 0 && err != 30000)
                        {
                            dpTimer.Stop();
                            Common.Common.ShowMessageBox(err);
                        }
                    }
                    nAxis = Convert.ToInt32(Cb_iAxisIX.Text);
                    if (nAxis != -1 && TabIX.IsSelected)
                    {

                        global.motion.GetStatus(nAxis, ref status, ref err);
                        Tb_RunState_IX.Text = Convert.ToString(status.Moving == MotionStatus.Motionless ? Lang.T("停止中") : Lang.T("运行中"));
                        Tb_Curpos_IX.Text = status.Position.ToString("f3");
                        Tb_Cursp_IX.Text = status.Velocity.ToString("f3");
                        if (err != 0 && err != 30000)
                        {
                            dpTimer.Stop();
                            Common.Common.ShowMessageBox(err);
                        }
                    }
                    nAxis = Convert.ToInt32(Cb_iAxisOX.Text);
                    if (nAxis != -1 && TabOX.IsSelected)
                    {

                        global.motion.GetStatus(nAxis, ref status, ref err);
                        Tb_RunState_OX.Text = Convert.ToString(status.Moving == MotionStatus.Motionless ? Lang.T("停止中") : Lang.T("运行中"));
                        Tb_Curpos_OX.Text = status.Position.ToString("f3");
                        Tb_Cursp_OX.Text = status.Velocity.ToString("f3");
                        if (err != 0 && err != 30000)
                        {
                            dpTimer.Stop();
                            Common.Common.ShowMessageBox(err);
                        }
                    }

                    nAxis = Convert.ToInt32(Cb_iAxisWX.Text);
                    if (nAxis != -1 && TabWX.IsSelected)
                    {

                        global.motion.GetStatus(nAxis, ref status, ref err);
                        Tb_RunState_WX.Text = Convert.ToString(status.Moving == MotionStatus.Motionless ? Lang.T("停止中") : Lang.T("运行中"));
                        Tb_Curpos_WX.Text = status.Position.ToString("f3");
                        Tb_Cursp_WX.Text = status.Velocity.ToString("f3");
                        if (err != 0 && err != 30000)
                        {
                            dpTimer.Stop();
                            Common.Common.ShowMessageBox(err);
                        }
                    }
                    nAxis = Convert.ToInt32(Cb_iAxisRF.Text);
                    if (nAxis != -1 && TabRF.IsSelected)
                    {

                        global.motion.GetStatus(nAxis, ref status, ref err);
                        Tb_RunState_RF.Text = Convert.ToString(status.Moving == MotionStatus.Motionless ? Lang.T("停止中") : Lang.T("运行中"));
                        Tb_Curpos_RF.Text = status.Position.ToString("f3");
                        Tb_Cursp_RF.Text = status.Velocity.ToString("f3");
                        if (err != 0 && err != 30000)
                        {
                            dpTimer.Stop();
                            Common.Common.ShowMessageBox(err);
                        }
                    }
                    nAxis = Convert.ToInt32(Cb_iAxisNG.Text);
                    if (nAxis != -1 && TabNG.IsSelected)
                    {

                        global.motion.GetStatus(nAxis, ref status, ref err);
                        Tb_RunState_NG.Text = Convert.ToString(status.Moving == MotionStatus.Motionless ? Lang.T("停止中") : Lang.T("运行中"));
                        Tb_Curpos_NG.Text = status.Position.ToString("f3");
                        Tb_Cursp_NG.Text = status.Velocity.ToString("f3");
                        if (err != 0 && err != 30000)
                        {
                            dpTimer.Stop();
                            Common.Common.ShowMessageBox(err);
                        }
                    }
                }));
            }
            catch { }
        }

        #region 轴运动

        private void Bt_MoveStraight_X_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = false;
                // 在寸动距离大于1时先抬升Z轴
                if (float.TryParse(Tbx_Step_X.Text, out float tempFloat) && tempFloat >= 1)
                {
                    ret = CheckZAxisRaised();
                    if (!ret) return;
                }

                nAxis = Convert.ToInt32(Cb_iAxisX.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {

                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_X.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_X.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_X.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_X.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_X.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_X.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_X.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_X.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("X轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("X轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_MoveBurden_X_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = false;
                // 在寸动距离大于1时先抬升Z轴
                if (float.TryParse(Tbx_Step_X.Text, out float tempFloat) && tempFloat >= 1)
                {
                    ret = CheckZAxisRaised();
                    if (!ret) return;
                }

                nAxis = Convert.ToInt32(Cb_iAxisX.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_X.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_X.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_X.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_X.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_X.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_X.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_X.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_X.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("X轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("X轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_X_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;

                nAxis = Convert.ToInt32(Cb_iAxisX.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_X.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_X.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_X.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_X.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_X.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_X.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_X.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("X轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("X轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_X_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisX.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_VMoveBurden_X_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;

                nAxis = Convert.ToInt32(Cb_iAxisX.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_X.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_X.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_X.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_X.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_X.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_X.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_X.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("X轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("X轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveBurden_X_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisX.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_MoveStraight_X2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = false;
                // 在寸动距离大于1时先抬升Z轴
                if (float.TryParse(Tbx_Step_X2.Text, out float tempFloat) && tempFloat >= 1)
                {
                    ret = CheckZAxisRaised();
                    if (!ret) return;
                }

                nAxis = Convert.ToInt32(Cb_iAxisX2.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {

                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_X2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_X2.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_X2.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_X2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_X2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_X2.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_X2.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_X2.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("X2轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("X2轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_MoveBurden_X2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = false;
                // 在寸动距离大于1时先抬升Z轴
                if (float.TryParse(Tbx_Step_X2.Text, out float tempFloat) && tempFloat >= 1)
                {
                    ret = CheckZAxisRaised();
                    if (!ret) return;
                }

                nAxis = Convert.ToInt32(Cb_iAxisX2.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_X2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_X2.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_X2.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_X2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_X2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_X2.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_X2.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_X2.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("X2轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("X2轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_X2_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;

                nAxis = Convert.ToInt32(Cb_iAxisX2.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_X2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_X2.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_X2.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_X2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_X2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_X2.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_X2.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("X2轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("X2轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_X2_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisX2.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_VMoveBurden_X2_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;

                nAxis = Convert.ToInt32(Cb_iAxisX2.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_X2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_X2.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_X2.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_X2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_X2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_X2.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_X2.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("X2轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("X2轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveBurden_X2_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisX2.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_MoveStraight_Y1_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = false;
                // 在寸动距离大于1时先抬升Z轴
                if (float.TryParse(Tbx_Step_Y1.Text, out float tempFloat) && tempFloat >= 1)
                {
                    ret = CheckZAxisRaised();
                    if (!ret) return;
                }

                nAxis = Convert.ToInt32(Cb_iAxisY1.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_Y1.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_Y1.Text);
                    // parameter.speed = Convert.ToSingle(Tbx_Speed_Y1.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_Y1.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_Y1.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_Y1.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_Y1.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_Y1.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("Y1轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Y1轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_MoveBurden_Y1_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = false;
                // 在寸动距离大于1时先抬升Z轴
                if (float.TryParse(Tbx_Step_Y1.Text, out float tempFloat) && tempFloat >= 1)
                {
                    ret = CheckZAxisRaised();
                    if (!ret) return;
                }

                nAxis = Convert.ToInt32(Cb_iAxisY1.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_Y1.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_Y1.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_Y1.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_Y1.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_Y1.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_Y1.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_Y1.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_Y1.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("Y1轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Y1轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_Y1_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {

                bool ret = CheckZAxisRaised();
                if (!ret) return;
                nAxis = Convert.ToInt32(Cb_iAxisY1.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_Y1.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_Y1.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_Y1.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_Y1.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_Y1.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_Y1.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_Y1.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("Y1轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Y1轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_Y1_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisY1.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_VMoveBurden_Y1_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;
                nAxis = Convert.ToInt32(Cb_iAxisY1.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_Y1.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_Y1.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_Y1.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_Y1.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_Y1.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_Y1.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_Y1.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("Y1轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Y1轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveBurden_Y1_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisY1.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_MoveStraight_Y2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = false;
                // 在寸动距离大于1时先抬升Z轴
                if (float.TryParse(Tbx_Step_Y2.Text, out float tempFloat) && tempFloat >= 1)
                {
                    ret = CheckZAxisRaised();
                    if (!ret) return;
                }

                nAxis = Convert.ToInt32(Cb_iAxisY2.Text);
                if (global.systemParameter.SinglePlatMode)
                    nAxis = Convert.ToInt32(Cb_iAxisY1.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_Y2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_Y2.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_Y2.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_Y2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_Y2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_Y2.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_Y2.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_Y2.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("移载Y轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Y2轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_MoveBurden_Y2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = false;
                // 在寸动距离大于1时先抬升Z轴
                if (float.TryParse(Tbx_Step_Y2.Text, out float tempFloat) && tempFloat >= 1)
                {
                    ret = CheckZAxisRaised();
                    if (!ret) return;
                }

                nAxis = Convert.ToInt32(Cb_iAxisY2.Text);
                if (global.systemParameter.SinglePlatMode)
                    nAxis = Convert.ToInt32(Cb_iAxisY1.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_Y2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_Y2.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_Y2.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_Y2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_Y2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_Y2.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_Y2.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_Y2.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("Y2轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Y2轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_Y2_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;

                nAxis = Convert.ToInt32(Cb_iAxisY2.Text);
                if (global.systemParameter.SinglePlatMode)
                    nAxis = Convert.ToInt32(Cb_iAxisY1.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_Y2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_Y2.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_Y2.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_Y2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_Y2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_Y2.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_Y2.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("Y2轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Y2轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_Y2_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisY2.Text);
            if (global.systemParameter.SinglePlatMode)
                nAxis = Convert.ToInt32(Cb_iAxisY1.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_VMoveBurden_Y2_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;

                nAxis = Convert.ToInt32(Cb_iAxisY2.Text);
                if (global.systemParameter.SinglePlatMode)
                    nAxis = Convert.ToInt32(Cb_iAxisY1.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_Y2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_Y2.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_Y2.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_Y2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_Y2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_Y2.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_Y2.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("Y2轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Y2轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveBurden_Y2_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisY2.Text);
            if (global.systemParameter.SinglePlatMode)
                nAxis = Convert.ToInt32(Cb_iAxisY1.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_MoveStraight_Z_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisZ.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_Z.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_Z.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_Z.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_Z.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_Z.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_Z.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_Z.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_Z.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("Z轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_MoveBurden_Z_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int err = 0;
                nAxis = Convert.ToInt32(Cb_iAxisZ.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_Z.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_Z.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_Z.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_Z.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_Z.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_Z.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_Z.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_Z.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("Z轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_Z_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                int err = 0;
                nAxis = Convert.ToInt32(Cb_iAxisZ.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_Z.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_Z.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_Z.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_Z.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_Z.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_Z.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_Z.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("Z轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                else
                {
                    MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_Z_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisZ.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_VMoveBurden_Z_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisZ.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_Z.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_Z.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_Z.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_Z.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_Z.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_Z.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_Z.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("Z轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveBurden_Z_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisZ.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_MoveStraight_Z2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisZ2.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_Z2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_Z2.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_Z2.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_Z2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_Z2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_Z2.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_Z2.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_Z2.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("Z2轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z2轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_MoveBurden_Z2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int err = 0;
                nAxis = Convert.ToInt32(Cb_iAxisZ2.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_Z2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_Z2.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_Z2.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_Z2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_Z2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_Z2.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_Z2.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_Z2.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("Z2轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z2轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_Z2_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                int err = 0;
                nAxis = Convert.ToInt32(Cb_iAxisZ2.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_Z2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_Z2.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_Z2.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_Z2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_Z2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_Z2.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_Z2.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("Z2轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z2轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_Z2_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisZ2.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_VMoveBurden_Z2_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisZ2.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_Z2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_Z2.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_Z2.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_Z2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_Z2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_Z2.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_Z2.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("Z2轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z2轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveBurden_Z2_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisZ2.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_MoveStraight_MX_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;
                nAxis = Convert.ToInt32(Cb_iAxisMX.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_MX.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MX.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_MX.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MX.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_MX.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_MX.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_MX.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_MX.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("MX轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_MoveBurden_MX_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;
                nAxis = Convert.ToInt32(Cb_iAxisMX.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_MX.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MX.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_MX.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MX.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_MX.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_MX.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_MX.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_MX.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("MX轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_MX_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;
                nAxis = Convert.ToInt32(Cb_iAxisMX.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_MX.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MX.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_MX.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MX.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_MX.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_MX.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_MX.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("移载X轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_MX_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisMX.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_VMoveBurden_MX_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;
                nAxis = Convert.ToInt32(Cb_iAxisMX.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_MX.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MX.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_MX.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MX.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_MX.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_MX.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_MX.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("移载X轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void Bt_VMoveBurden_MX_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisMX.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_MoveStraight_MY_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;
                nAxis = Convert.ToInt32(Cb_iAxisMY.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_MY.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MY.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_MY.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MY.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_MY.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_MY.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_MY.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_MY.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("移载Y轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_MoveBurden_MY_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;
                nAxis = Convert.ToInt32(Cb_iAxisMY.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_MY.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MY.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_MY.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MY.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_MY.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_MY.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_MY.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_MY.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("移载Y轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_MY_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;
                nAxis = Convert.ToInt32(Cb_iAxisMY.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_MY.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MY.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_MY.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MY.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_MY.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_MY.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_MY.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("移载Y轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                else
                {
                    MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_MY_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisMY.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_VMoveBurden_MY_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;
                nAxis = Convert.ToInt32(Cb_iAxisMY.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_MY.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MY.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_MY.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MY.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_MY.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_MY.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_MY.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("移载Y轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                else
                {
                    MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveBurden_MY_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisMY.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_MoveStraight_MZ_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisMZ.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_MZ.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MZ.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_MZ.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MZ.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_MZ.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_MZ.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_MZ.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_MZ.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("MZ轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_MoveBurden_MZ_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisMZ.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_MZ.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MZ.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_MZ.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MZ.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_MZ.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_MZ.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_MZ.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_MZ.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("MZ轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_MZ_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisMZ.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_MZ.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MZ.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_MZ.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MZ.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_MZ.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_MZ.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_MZ.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("MZ轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                else
                {
                    MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_MZ_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisMZ.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_VMoveBurden_MZ_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisMZ.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_MZ.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MZ.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_MZ.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MZ.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_MZ.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_MZ.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_MZ.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("MZ轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveBurden_MZ_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisMZ.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_MoveStraight_MR_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisMR.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_MR.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MR.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_MR.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MR.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_MR.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_MR.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_MR.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_MR.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("移载R轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_MoveBurden_MR_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisMR.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_MR.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MR.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_MR.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MR.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_MR.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_MR.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_MR.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_MR.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("移载Y轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_MR_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisMR.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_MR.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MR.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_MR.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MR.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_MR.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_MR.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_MR.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("移载R轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_MR_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisMR.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_VMoveBurden_MR_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisMR.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_MR.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MR.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_MR.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MR.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_MR.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_MR.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_MR.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("移载R轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveBurden_MR_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisMR.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_MoveStraight_CJ_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisCJ.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_CJ.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_CJ.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_CJ.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_CJ.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_CJ.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_CJ.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_CJ.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_CJ.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("移载夹爪轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_MoveBurden_CJ_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisCJ.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_CJ.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_CJ.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_CJ.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_CJ.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_CJ.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_CJ.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_CJ.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_CJ.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("移载夹爪轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_CJ_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisCJ.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_CJ.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_CJ.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_CJ.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_CJ.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_CJ.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_CJ.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_CJ.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("移载夹爪轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_CJ_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisCJ.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_VMoveBurden_CJ_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisCJ.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_CJ.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_CJ.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_CJ.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_CJ.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_CJ.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_CJ.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_CJ.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("移载夹爪轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveBurden_CJ_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisCJ.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        #region 入料调宽轴
        private void Bt_MoveStraight_IY_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisIY.Text);
                dir = 1;
                //if (global.motion.Handle != (IntPtr)0)
                //{
                int err = 0;
                AxisParameter parameter = new AxisParameter();
                parameter.units = Convert.ToSingle(Tbx_Units_IY.Text);
                parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_IY.Text);
                //parameter.speed = Convert.ToSingle(Tbx_Speed_IY.Text);
                parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_IY.Text);
                parameter.acc = Convert.ToSingle(Tbx_Accel_IY.Text);
                parameter.dec = Convert.ToSingle(Tbx_Decel_IY.Text);
                parameter.sramp = Convert.ToSingle(Tbx_Sramp_IY.Text);
                if (parameter.speed <= 0) parameter.speed = 1;


                global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_IY.Text), false, ref err);

            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_MoveBurden_IY_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisIY.Text);
                dir = -1;
                //if (global.motion.Handle != (IntPtr)0)
                //{
                int err = 0;
                AxisParameter parameter = new AxisParameter();
                parameter.units = Convert.ToSingle(Tbx_Units_IY.Text);
                parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_IY.Text);
                //parameter.speed = Convert.ToSingle(Tbx_Speed_IY.Text);
                parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_IY.Text);
                parameter.acc = Convert.ToSingle(Tbx_Accel_IY.Text);
                parameter.dec = Convert.ToSingle(Tbx_Decel_IY.Text);
                parameter.sramp = Convert.ToSingle(Tbx_Sramp_IY.Text);
                if (parameter.speed <= 0) parameter.speed = 1;

                global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_IY.Text), false, ref err);

            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_IY_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisIY.Text);
                dir = 1;
                //if (global.motion.Handle != (IntPtr)0)
                //{
                int err = 0;
                AxisParameter parameter = new AxisParameter();
                parameter.units = Convert.ToSingle(Tbx_Units_IY.Text);
                parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_IY.Text);
                //parameter.speed = Convert.ToSingle(Tbx_Speed_IY.Text);
                parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_IY.Text);
                parameter.acc = Convert.ToSingle(Tbx_Accel_IY.Text);
                parameter.dec = Convert.ToSingle(Tbx_Decel_IY.Text);
                parameter.sramp = Convert.ToSingle(Tbx_Sramp_IY.Text);
                if (parameter.speed <= 0) parameter.speed = 1;

                global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);

            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_IY_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisIY.Text);
            //if (global.motion.Handle != (IntPtr)0)
            //{
            int err = 0;

            global.motion.Stop(nAxis, ref err, 2);

        }

        private void Bt_VMoveBurden_IY_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisIY.Text);
                dir = -1;
                //if (global.motion.Handle != (IntPtr)0)
                //{
                int err = 0;
                AxisParameter parameter = new AxisParameter();
                parameter.units = Convert.ToSingle(Tbx_Units_IY.Text);
                parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_IY.Text);
                //parameter.speed = Convert.ToSingle(Tbx_Speed_IY.Text);
                parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_IY.Text);
                parameter.acc = Convert.ToSingle(Tbx_Accel_IY.Text);
                parameter.dec = Convert.ToSingle(Tbx_Decel_IY.Text);
                parameter.sramp = Convert.ToSingle(Tbx_Sramp_IY.Text);
                if (parameter.speed <= 0) parameter.speed = 1;

                global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);

            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveBurden_IY_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisIY.Text);
            //if (global.motion.Handle != (IntPtr)0)
            //{
            int err = 0;

            global.motion.Stop(nAxis, ref err, 2);

        }
        #endregion
        private void Bt_MoveStraight_IX_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisIX.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_IX.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_IX.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_IX.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_IX.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_IX.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_IX.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_IX.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;
                    bool ret = true;

                    ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_IX.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("IX轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("IX轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_MoveBurden_IX_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisIX.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_IX.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_IX.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_IX.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_IX.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_IX.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_IX.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_IX.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;
                    bool ret = true;

                    ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_IX.Text), false, ref err);

                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("IX轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_IX_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisIX.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_IX.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_IX.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_IX.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_IX.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_IX.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_IX.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_IX.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;
                    bool ret = true;

                    ret = global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);

                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("IX轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_IX_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisIX.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;

                global.motion.Stop(nAxis, ref err, 2);


            }
        }

        private void Bt_VMoveBurden_IX_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisIX.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_IX.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_IX.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_IX.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_IX.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_IX.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_IX.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_IX.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;
                    bool ret = true;

                    ret = global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);

                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("IX轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveBurden_IX_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisIX.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;

                global.motion.Stop(nAxis, ref err, 2);


            }
        }

        #region 出料调宽
        private void Bt_MoveStraight_OY_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisOY.Text);
                dir = 1;
                //if (global.motion.Handle != (IntPtr)0)
                //{
                int err = 0;
                AxisParameter parameter = new AxisParameter();
                parameter.units = Convert.ToSingle(Tbx_Units_OY.Text);
                parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_OY.Text);
                //parameter.speed = Convert.ToSingle(Tbx_Speed_OY.Text);
                parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_OY.Text);
                parameter.acc = Convert.ToSingle(Tbx_Accel_OY.Text);
                parameter.dec = Convert.ToSingle(Tbx_Decel_OY.Text);
                parameter.sramp = Convert.ToSingle(Tbx_Sramp_OY.Text);
                if (parameter.speed <= 0) parameter.speed = 1;

                global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_OY.Text), false, ref err);

            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_MoveBurden_OY_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisOY.Text);
                dir = -1;
                //if (global.motion.Handle != (IntPtr)0)
                //{
                int err = 0;
                AxisParameter parameter = new AxisParameter();
                parameter.units = Convert.ToSingle(Tbx_Units_OY.Text);
                parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_OY.Text);
                //parameter.speed = Convert.ToSingle(Tbx_Speed_OY.Text);
                parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_OY.Text);
                parameter.acc = Convert.ToSingle(Tbx_Accel_OY.Text);
                parameter.dec = Convert.ToSingle(Tbx_Decel_OY.Text);
                parameter.sramp = Convert.ToSingle(Tbx_Sramp_OY.Text);
                if (parameter.speed <= 0) parameter.speed = 1;

                global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_OY.Text), false, ref err);

            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_OY_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisOY.Text);
                dir = 1;
                //if (global.motion.Handle != (IntPtr)0)
                //{
                int err = 0;
                AxisParameter parameter = new AxisParameter();
                parameter.units = Convert.ToSingle(Tbx_Units_OY.Text);
                parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_OY.Text);
                //parameter.speed = Convert.ToSingle(Tbx_Speed_OY.Text);
                parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_OY.Text);
                parameter.acc = Convert.ToSingle(Tbx_Accel_OY.Text);
                parameter.dec = Convert.ToSingle(Tbx_Decel_OY.Text);
                parameter.sramp = Convert.ToSingle(Tbx_Sramp_OY.Text);
                if (parameter.speed <= 0) parameter.speed = 1;

                global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);

            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_OY_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisOY.Text);
            //if (global.motion.Handle != (IntPtr)0)
            //{
            int err = 0;

            global.motion.Stop(nAxis, ref err, 2);

        }

        private void Bt_VMoveBurden_OY_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisOY.Text);
                dir = -1;
                //if (global.motion.Handle != (IntPtr)0)
                //{

                int err = 0;
                AxisParameter parameter = new AxisParameter();
                parameter.units = Convert.ToSingle(Tbx_Units_OY.Text);
                parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_OY.Text);
                //parameter.speed = Convert.ToSingle(Tbx_Speed_OY.Text);
                parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_OY.Text);
                parameter.acc = Convert.ToSingle(Tbx_Accel_OY.Text);
                parameter.dec = Convert.ToSingle(Tbx_Decel_OY.Text);
                parameter.sramp = Convert.ToSingle(Tbx_Sramp_OY.Text);
                if (parameter.speed <= 0) parameter.speed = 1;

                global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveBurden_OY_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisOY.Text);
            //if (global.motion.Handle != (IntPtr)0)
            //{
            int err = 0;

            global.motion.Stop(nAxis, ref err, 2);

        }
        #endregion

        #region 出料拉带
        private void Bt_MoveStraight_OX_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisOX.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_OX.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_OX.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_OX.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_OX.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_OX.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_OX.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_OX.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_OX.Text), false, ref err);

                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_MoveBurden_OX_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisOX.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_OX.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_OX.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_OX.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_OX.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_OX.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_OX.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_OX.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;


                    global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_OX.Text), false, ref err);

                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_OX_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisOX.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_OX.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_OX.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_OX.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_OX.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_OX.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_OX.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_OX.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);

                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_OX_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisOX.Text);

            int err = 0;

            global.motion.Stop(nAxis, ref err, 2);


        }

        private void Bt_VMoveBurden_OX_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisOX.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_OX.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_OX.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_OX.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_OX.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_OX.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_OX.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_OX.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);

                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveBurden_OX_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisOX.Text);

            int err = 0;

            global.motion.Stop(nAxis, ref err, 2);

        }
        #endregion

        private void Bt_Home_X_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;

                nAxis = Convert.ToInt32(Cb_iAxisX.Text);
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    HomeParameter parameter = new HomeParameter();
                    parameter.units = Convert.ToSingle(Tbx_UnitsH_X.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_LspeedH_X.Text);
                    parameter.speed = Convert.ToSingle(Tbx_SpeedH_X.Text);
                    parameter.acc = Convert.ToSingle(Tbx_AccelH_X.Text);
                    parameter.dec = Convert.ToSingle(Tbx_DecelH_X.Text);
                    parameter.creep = Convert.ToSingle(Tbx_CreepH_X.Text);
                    parameter.homeMode = global.systemIO.Axis.iAxisX.HomeModel;// home_mode;

                    //global.motion.SetDatumIn(nAxis, global.systemIO.Input.DatumInX.index, ref err);
                    //global.motion.SetFwdIn(nAxis, global.systemIO.Input.FwdInX.index, ref err);
                    //global.motion.SetRevIn(nAxis, global.systemIO.Input.RevInX.index, ref err);

                    ret = global.motion.Home(nAxis, parameter, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("X轴回零异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    if ((Seprays.Motion.Interface.MotionType)((int)global.Management.motionType) == Seprays.Motion.Interface.MotionType.GG)
                    {
                        global.motion.HomeWaitAxis(nAxis, ref err);
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("X轴回零异常！\r\n请检查回零参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_Home_X2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;

                nAxis = Convert.ToInt32(Cb_iAxisX2.Text);
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    HomeParameter parameter = new HomeParameter();
                    parameter.units = Convert.ToSingle(Tbx_UnitsH_X2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_LspeedH_X2.Text);
                    parameter.speed = Convert.ToSingle(Tbx_SpeedH_X2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_AccelH_X2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_DecelH_X2.Text);
                    parameter.creep = Convert.ToSingle(Tbx_CreepH_X2.Text);
                    parameter.homeMode = global.systemIO.Axis.iAxisX2.HomeModel;

                    //global.motion.SetDatumIn(nAxis, Convert.ToInt32(global.iNDatas1[19].INName2), ref err);
                    //global.motion.SetFwdIn(nAxis, Convert.ToInt32(global.iNDatas1[19].INName3), ref err);
                    //global.motion.SetRevIn(nAxis, Convert.ToInt32(global.iNDatas1[19].INName4), ref err);

                    ret = global.motion.Home(nAxis, parameter, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("X轴回零异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    if ((Seprays.Motion.Interface.MotionType)((int)global.Management.motionType) == Seprays.Motion.Interface.MotionType.GG)
                    {
                        global.motion.HomeWaitAxis(nAxis, ref err);
                    }
                    dpTimer.Start();
                }
                ////else
                ////{
                ////    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                ////}
            }
            catch
            {
                MessageBox.Show(Lang.T("X轴回零异常！\r\n请检查回零参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_Home_Y1_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int err = 0;
                bool ret = CheckZAxisRaised();
                if (!ret) return;
                nAxis = Convert.ToInt32(Cb_iAxisY1.Text);

                ret = global.LPlat.CoverClose(ref err);
                if (!ret)
                {
                    MessageBox.Show(Lang.T("左平台盖板关闭失败！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                ret = global.LPlat.CoverDown(ref err);
                if (!ret)
                {
                    MessageBox.Show(Lang.T("左平台下降失败！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                if (global.motion.Handle != (IntPtr)0)
                {

                    HomeParameter parameter = new HomeParameter();
                    parameter.units = Convert.ToSingle(Tbx_UnitsH_Y1.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_LspeedH_Y1.Text);
                    parameter.speed = Convert.ToSingle(Tbx_SpeedH_Y1.Text);
                    parameter.acc = Convert.ToSingle(Tbx_AccelH_Y1.Text);
                    parameter.dec = Convert.ToSingle(Tbx_DecelH_Y1.Text);
                    parameter.creep = Convert.ToSingle(Tbx_CreepH_Y1.Text);
                    parameter.homeMode = global.systemIO.Axis.iAxisY1.HomeModel;// home_mode;

                    global.motion.SetDatumIn(nAxis, global.systemIO.Input.DatumInY1.index, ref err);
                    if (global.systemIO.Input.FwdInY1.enable)
                    {
                        global.motion.SetFwdIn(nAxis, global.systemIO.Input.FwdInY1.index, ref err);
                    }
                    else
                    {
                        global.motion.SetFwdIn(nAxis, -1, ref err);
                    }
                    if (global.systemIO.Input.RevInY1.enable)
                    {
                        global.motion.SetRevIn(nAxis, global.systemIO.Input.RevInY1.index, ref err);
                    }
                    else
                    {
                        global.motion.SetRevIn(nAxis, -1, ref err);
                    }
                    ret = global.motion.Home(nAxis, parameter, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("平台Y1轴回零异常，异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    if ((Seprays.Motion.Interface.MotionType)((int)global.Management.motionType) == Seprays.Motion.Interface.MotionType.GG)
                    {
                        global.motion.HomeWaitAxis(nAxis, ref err);
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Y1轴回零异常！\r\n请检查回零参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_Home_Y2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int err = 0;
                bool ret = CheckZAxisRaised();
                if (!ret) return;
                ret = global.RPlat.CoverClose(ref err);
                if (!ret)
                {
                    MessageBox.Show(Lang.T("右平台盖板关闭失败！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                ret = global.RPlat.CoverDown(ref err);
                if (!ret)
                {
                    MessageBox.Show(Lang.T("右平台下降失败！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                nAxis = Convert.ToInt32(Cb_iAxisY2.Text);
                if (global.systemParameter.SinglePlatMode)
                    nAxis = Convert.ToInt32(Cb_iAxisY1.Text);
                if (global.motion.Handle != (IntPtr)0)
                {
                    HomeParameter parameter = new HomeParameter();
                    parameter.units = Convert.ToSingle(Tbx_UnitsH_Y2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_LspeedH_Y2.Text);
                    parameter.speed = Convert.ToSingle(Tbx_SpeedH_Y2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_AccelH_Y2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_DecelH_Y2.Text);
                    parameter.creep = Convert.ToSingle(Tbx_CreepH_Y2.Text);
                    parameter.homeMode = global.systemIO.Axis.iAxisY2.HomeModel;

                    //global.motion.SetDatumIn(nAxis, Convert.ToInt32(global.iNDatas1[2].INName4), ref err);
                    //global.motion.SetFwdIn(nAxis, Convert.ToInt32(global.iNDatas1[1].INName3), ref err);
                    //global.motion.SetRevIn(nAxis, Convert.ToInt32(global.iNDatas1[1].INName4), ref err);

                    global.motion.SetDatumIn(nAxis, global.systemIO.Input.DatumInY2.index, ref err);
                    if (global.systemIO.Input.FwdInY2.enable)
                    {
                        global.motion.SetFwdIn(nAxis, global.systemIO.Input.FwdInY2.index, ref err);
                    }
                    else
                    {
                        global.motion.SetFwdIn(nAxis, -1, ref err);
                    }
                    if (global.systemIO.Input.RevInY2.enable)
                    {
                        global.motion.SetRevIn(nAxis, global.systemIO.Input.RevInY2.index, ref err);
                    }
                    else
                    {
                        global.motion.SetRevIn(nAxis, -1, ref err);
                    }
                    ret = global.motion.Home(nAxis, parameter, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("平台Y1轴回零异常，异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    if ((Seprays.Motion.Interface.MotionType)((int)global.Management.motionType) == Seprays.Motion.Interface.MotionType.GG)
                    {
                        global.motion.HomeWaitAxis(nAxis, ref err);
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Y2轴回零异常！\r\n请检查回零参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }


        }

        private void Bt_Home_Z_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisZ.Text);

                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    HomeParameter parameter = new HomeParameter();
                    parameter.units = Convert.ToSingle(Tbx_UnitsH_Z.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_LspeedH_Z.Text);
                    parameter.speed = Convert.ToSingle(Tbx_SpeedH_Z.Text);
                    parameter.acc = Convert.ToSingle(Tbx_AccelH_Z.Text);
                    parameter.dec = Convert.ToSingle(Tbx_DecelH_Z.Text);
                    parameter.creep = Convert.ToSingle(Tbx_CreepH_Z.Text);
                    parameter.homeMode = global.systemIO.Axis.iAxisZ.HomeModel;//home_mode

                    global.motion.SetDatumIn(nAxis, global.systemIO.Input.DatumInZ.index, ref err);
                    if (global.systemIO.Input.FwdInZ.enable)
                    {
                        global.motion.SetFwdIn(nAxis, global.systemIO.Input.FwdInZ.index, ref err);
                    }
                    else
                    {
                        global.motion.SetFwdIn(nAxis, -1, ref err);
                    }
                    if (global.systemIO.Input.RevInZ.enable)
                    {
                        global.motion.SetRevIn(nAxis, global.systemIO.Input.RevInZ.index, ref err);
                    }
                    else
                    {
                        global.motion.SetRevIn(nAxis, -1, ref err);
                    }
                    bool ret = global.motion.Home(nAxis, parameter, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("Z轴回零异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    if ((Seprays.Motion.Interface.MotionType)((int)global.Management.motionType) == Seprays.Motion.Interface.MotionType.GG)
                    {
                        global.motion.HomeWaitAxis(nAxis, ref err);
                    }
                    dpTimer.Start();

                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴回零异常！\r\n请检查回零参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_Home_Z2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisZ2.Text);

                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    HomeParameter parameter = new HomeParameter();
                    parameter.units = Convert.ToSingle(Tbx_UnitsH_Z2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_LspeedH_Z2.Text);
                    parameter.speed = Convert.ToSingle(Tbx_SpeedH_Z2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_AccelH_Z2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_DecelH_Z2.Text);
                    parameter.creep = Convert.ToSingle(Tbx_CreepH_Z2.Text);
                    parameter.homeMode = global.systemIO.Axis.iAxisZ2.HomeModel;

                    //global.motion.SetDatumIn(nAxis, Convert.ToInt32(global.iNDatas1[20].INName3), ref err);
                    //global.motion.SetFwdIn(nAxis, Convert.ToInt32(global.iNDatas1[20].INName4), ref err);
                    //global.motion.SetRevIn(nAxis, Convert.ToInt32(global.iNDatas1[21].INName1), ref err);
                    bool ret = global.motion.Home(nAxis, parameter, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("Z轴回零异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    if ((Seprays.Motion.Interface.MotionType)((int)global.Management.motionType) == Seprays.Motion.Interface.MotionType.GG)
                    {
                        global.motion.HomeWaitAxis(nAxis, ref err);
                    }
                    dpTimer.Start();

                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴回零异常！\r\n请检查回零参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_Home_MX_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                bool ret = CheckZAxisRaised();
                if (!ret) return;
                nAxis = Convert.ToInt32(Cb_iAxisMX.Text);
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    HomeParameter parameter = new HomeParameter();
                    parameter.units = Convert.ToSingle(Tbx_UnitsH_MX.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_LspeedH_MX.Text);
                    parameter.speed = Convert.ToSingle(Tbx_SpeedH_MX.Text);
                    parameter.acc = Convert.ToSingle(Tbx_AccelH_MX.Text);
                    parameter.dec = Convert.ToSingle(Tbx_DecelH_MX.Text);
                    parameter.creep = Convert.ToSingle(Tbx_CreepH_MX.Text);
                    parameter.homeMode = global.systemIO.Axis.iAxisMX.HomeModel;//home_mode

                    global.motion.SetDatumIn(nAxis, global.systemIO.Input.DatumInMX.index, ref err);
                    if (global.systemIO.Input.FwdInMX.enable)
                    {
                        global.motion.SetFwdIn(nAxis, global.systemIO.Input.FwdInMX.index, ref err);
                    }
                    else
                    {
                        global.motion.SetFwdIn(nAxis, -1, ref err);
                    }
                    if (global.systemIO.Input.RevInMX.enable)
                    {
                        global.motion.SetRevIn(nAxis, global.systemIO.Input.RevInMX.index, ref err);
                    }
                    else
                    {
                        global.motion.SetRevIn(nAxis, -1, ref err);
                    }
                    ret = global.motion.Home(nAxis, parameter, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("MX轴回零异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    if ((Seprays.Motion.Interface.MotionType)((int)global.Management.motionType) == Seprays.Motion.Interface.MotionType.GG)
                    {
                        global.motion.HomeWaitAxis(nAxis, ref err);
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴回零异常！\r\n请检查回零参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_Home_MY_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;
                nAxis = Convert.ToInt32(Cb_iAxisMY.Text);
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    HomeParameter parameter = new HomeParameter();
                    parameter.units = Convert.ToSingle(Tbx_UnitsH_MY.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_LspeedH_MY.Text);
                    parameter.speed = Convert.ToSingle(Tbx_SpeedH_MY.Text);
                    parameter.acc = Convert.ToSingle(Tbx_AccelH_MY.Text);
                    parameter.dec = Convert.ToSingle(Tbx_DecelH_MY.Text);
                    parameter.creep = Convert.ToSingle(Tbx_CreepH_MY.Text);
                    parameter.homeMode = global.systemIO.Axis.iAxisMY.HomeModel;//home_mode;

                    //global.motion.SetDatumIn(nAxis, Convert.ToInt32(global.iNDatas1[15].INName3), ref err);
                    //global.motion.SetFwdIn(nAxis, Convert.ToInt32(global.iNDatas1[15].INName4), ref err);
                    //global.motion.SetRevIn(nAxis, Convert.ToInt32(global.iNDatas1[16].INName1), ref err);

                    global.motion.SetDatumIn(nAxis, global.systemIO.Input.DatumInMY.index, ref err);
                    if (global.systemIO.Input.FwdInMY.enable)
                    {
                        global.motion.SetFwdIn(nAxis, global.systemIO.Input.FwdInMY.index, ref err);
                    }
                    else
                    {
                        global.motion.SetFwdIn(nAxis, -1, ref err);
                    }
                    if (global.systemIO.Input.RevInMY.enable)
                    {
                        global.motion.SetRevIn(nAxis, global.systemIO.Input.RevInMY.index, ref err);
                    }
                    else
                    {
                        global.motion.SetRevIn(nAxis, -1, ref err);
                    }
                    ret = global.motion.Home(nAxis, parameter, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("MX轴回零异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    if ((Seprays.Motion.Interface.MotionType)((int)global.Management.motionType) == Seprays.Motion.Interface.MotionType.GG)
                    {
                        global.motion.HomeWaitAxis(nAxis, ref err);
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴回零异常！\r\n请检查回零参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_Home_MZ_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisMZ.Text);
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    HomeParameter parameter = new HomeParameter();
                    parameter.units = Convert.ToSingle(Tbx_UnitsH_MZ.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_LspeedH_MZ.Text);
                    parameter.speed = Convert.ToSingle(Tbx_SpeedH_MZ.Text);
                    parameter.acc = Convert.ToSingle(Tbx_AccelH_MZ.Text);
                    parameter.dec = Convert.ToSingle(Tbx_DecelH_MZ.Text);
                    parameter.creep = Convert.ToSingle(Tbx_CreepH_MZ.Text);
                    parameter.homeMode = global.systemIO.Axis.iAxisMZ.HomeModel;// home_mode;

                    global.motion.SetDatumIn(nAxis, global.systemIO.Input.DatumInMZ.index, ref err);
                    if (global.systemIO.Input.FwdInMZ.enable)
                    {
                        global.motion.SetFwdIn(nAxis, global.systemIO.Input.FwdInMZ.index, ref err);
                    }
                    else
                    {
                        global.motion.SetFwdIn(nAxis, -1, ref err);
                    }
                    if (global.systemIO.Input.RevInMZ.enable)
                    {
                        global.motion.SetRevIn(nAxis, global.systemIO.Input.RevInMZ.index, ref err);
                    }
                    else
                    {
                        global.motion.SetRevIn(nAxis, -1, ref err);
                    }

                    bool ret = global.motion.Home(nAxis, parameter, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("MZ轴回零异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    if ((Seprays.Motion.Interface.MotionType)((int)global.Management.motionType) == Seprays.Motion.Interface.MotionType.GG)
                    {
                        global.motion.HomeWaitAxis(nAxis, ref err);
                    }
                    dpTimer.Start();
                }
                else
                {
                    MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴回零异常！\r\n请检查回零参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_Home_MR_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisMR.Text);
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    HomeParameter parameter = new HomeParameter();
                    parameter.units = Convert.ToSingle(Tbx_UnitsH_MR.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_LspeedH_MR.Text);
                    parameter.speed = Convert.ToSingle(Tbx_SpeedH_MR.Text);
                    parameter.acc = Convert.ToSingle(Tbx_AccelH_MR.Text);
                    parameter.dec = Convert.ToSingle(Tbx_DecelH_MR.Text);
                    parameter.creep = Convert.ToSingle(Tbx_CreepH_MR.Text);
                    parameter.homeMode = global.systemIO.Axis.iAxisMR.HomeModel;// home_mode;

                    global.motion.SetDatumIn(nAxis, global.systemIO.Input.DatumInMR.index, ref err);
                    //global.motion.SetFwdIn(nAxis, global.systemIO.Input.FwdInMR.index, ref err);
                    //global.motion.SetRevIn(nAxis, global.systemIO.Input.RevInMR.index, ref err);
                    bool ret = global.motion.Home(nAxis, parameter, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("MX轴回零异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    if ((Seprays.Motion.Interface.MotionType)((int)global.Management.motionType) == Seprays.Motion.Interface.MotionType.GG)
                    {
                        global.motion.HomeWaitAxis(nAxis, ref err);
                    }
                    dpTimer.Start();
                }
                else
                {
                    MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴回零异常！\r\n请检查回零参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_Home_CJ_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisCJ.Text);
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    HomeParameter parameter = new HomeParameter();
                    parameter.units = Convert.ToSingle(Tbx_UnitsH_CJ.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_LspeedH_CJ.Text);
                    parameter.speed = Convert.ToSingle(Tbx_SpeedH_CJ.Text);
                    parameter.acc = Convert.ToSingle(Tbx_AccelH_CJ.Text);
                    parameter.dec = Convert.ToSingle(Tbx_DecelH_CJ.Text);
                    parameter.creep = Convert.ToSingle(Tbx_CreepH_CJ.Text);
                    parameter.homeMode = global.systemIO.Axis.iAxisCJ.HomeModel;// home_mode;

                    global.motion.SetDatumIn(nAxis, global.systemIO.Input.DatumInCJ.index, ref err);
                    //global.motion.SetFwdIn(nAxis, global.systemIO.Input.FwdInCJ.index, ref err);
                    //global.motion.SetRevIn(nAxis, global.systemIO.Input.RevInCJ.index, ref err);
                    bool ret = global.motion.Home(nAxis, parameter, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("MX轴回零异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    if ((Seprays.Motion.Interface.MotionType)((int)global.Management.motionType) == Seprays.Motion.Interface.MotionType.GG)
                    {
                        global.motion.HomeWaitAxis(nAxis, ref err);
                    }
                    dpTimer.Start();
                }
                else
                {
                    MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴回零异常！\r\n请检查回零参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_Home_IY_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisIY.Text);
                int err = 0;
                HomeParameter parameter = new HomeParameter();
                parameter.units = Convert.ToSingle(Tbx_UnitsH_IY.Text);
                parameter.lsSpeed = Convert.ToSingle(Tbx_LspeedH_IY.Text);
                parameter.speed = Convert.ToSingle(Tbx_SpeedH_IY.Text);
                parameter.creep = Convert.ToSingle(Tbx_CreepH_IY.Text);
                parameter.acc = Convert.ToSingle(Tbx_AccelH_IY.Text);
                parameter.dec = Convert.ToSingle(Tbx_DecelH_IY.Text);
                parameter.homeMode = global.systemIO.Axis.iAxisIY.HomeModel;
                global.motion.Home(nAxis, parameter, ref err);
                if ((Seprays.Motion.Interface.MotionType)((int)global.Management.motionType) == Seprays.Motion.Interface.MotionType.GG)
                {
                    global.motion.HomeWaitAxis(nAxis, ref err);
                }
            }
            catch
            {
                MessageBox.Show(Lang.T("移载IY轴回零异常，异常信息:"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_Home_IX_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisIX.Text);
                int err = 0;
                global.motion.SetPosition(nAxis, 0, ref err);

            }
            catch
            {
                MessageBox.Show(Lang.T("移载IX轴回零异常，异常信息:"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private void Bt_Home_OY_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisOY.Text);
                int err = 0;
                HomeParameter parameter = new HomeParameter();
                parameter.units = Convert.ToSingle(Tbx_UnitsH_OY.Text);
                parameter.lsSpeed = Convert.ToSingle(Tbx_LspeedH_OY.Text);
                parameter.speed = Convert.ToSingle(Tbx_SpeedH_OY.Text);
                parameter.creep = Convert.ToSingle(Tbx_CreepH_OY.Text);
                parameter.homeMode = global.systemIO.Axis.iAxisOY.HomeModel;
                parameter.acc = Convert.ToSingle(Tbx_AccelH_OY.Text);
                parameter.dec = Convert.ToSingle(Tbx_DecelH_OY.Text);

                global.motion.Home(nAxis, parameter, ref err);
                if ((Seprays.Motion.Interface.MotionType)((int)global.Management.motionType) == Seprays.Motion.Interface.MotionType.GG)
                {
                    global.motion.HomeWaitAxis(nAxis, ref err);
                }

            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴回零异常！\r\n请检查回零参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_Home_OX_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisOX.Text);
                int err = 0;

                global.motion.SetPosition(nAxis, 0, ref err);

            }
            catch
            {
                MessageBox.Show(Lang.T("OX轴异常！\r\n异常信息:"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 移动前检查Z轴上升
        /// </summary>
        /// <returns></returns>
        private bool CheckZAxisRaised()
        {
            if (!IsUMaintenance) return true;
            bool ret = true;
            if (global.Machine.currMachineState != MachineState.EMERG && !global.IsPause && MainWindow.RESET)
            {
                int err = 0;
                if (global.IsOnLine)
                {
                    //上升 气缸
                    ret = global.palletize.SwitchPalletizeOut(true, ref err);
                    if (!ret)
                    {
                        string msg = Lang.T("移载出料气缸上升失败,异常信息：") + Common.Common.GetErrDescription(err);
                        ZMSYSTEM.Localization.LocalizedMessageBox.Show(msg);
                        return false;
                    }


                    ret = global.palletize.SwitchPalletizeIn(true, ref err);
                    if (!ret)
                    {
                        string msg = Lang.T("移载入料气缸上升失败,异常信息：") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(err);
                        return false;
                    }

                    ///升移栽Z轴
                    nAxis = Convert.ToInt32(Cb_iAxisMZ.Text);
                    if (nAxis != -1)
                    {
                        AxisParameter parameter = new AxisParameter();
                        parameter.units = Convert.ToSingle(Tbx_Units_MZ.Text);
                        parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MZ.Text);
                        //parameter.speed = Convert.ToSingle(Tbx_Speed_MZ.Text);
                        parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MZ.Text);
                        parameter.acc = Convert.ToSingle(Tbx_Accel_MZ.Text);
                        parameter.dec = Convert.ToSingle(Tbx_Decel_MZ.Text);
                        parameter.sramp = Convert.ToSingle(Tbx_Sramp_MZ.Text);
                        //float pos = Convert.ToSingle(Tbx_SafeZ.Text);
                        ret = global.motion.Move(nAxis, parameter, 0, true, ref err);
                        if (!ret)
                        {
                            string msg = Lang.T("移载入料轴上升失败,异常信息：") + Common.Common.GetErrDescription(err);
                            Common.Common.ShowMessageBox(msg);
                            return false;
                        }
                        ret = global.motion.WaitAxis(nAxis, ref err);
                        if (!ret)
                        {
                            string msg = Lang.T("移载入料轴上升失败,异常信息：") + Common.Common.GetErrDescription(err);
                            Common.Common.ShowMessageBox(msg);
                            return false;
                        }
                    }
                    nAxis = Convert.ToInt32(Cb_iAxisMZ2.Text);
                    if (nAxis != -1)
                    {
                        AxisParameter parameter = new AxisParameter();
                        parameter.units = Convert.ToSingle(Tbx_Units_MZ2.Text);
                        parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MZ2.Text);
                        //parameter.speed = Convert.ToSingle(Tbx_Speed_MZ.Text);
                        parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MZ2.Text);
                        parameter.acc = Convert.ToSingle(Tbx_Accel_MZ2.Text);
                        parameter.dec = Convert.ToSingle(Tbx_Decel_MZ2.Text);
                        parameter.sramp = Convert.ToSingle(Tbx_Sramp_MZ2.Text);
                        //float pos = Convert.ToSingle(Tbx_SafeZ.Text);
                        ret = global.motion.Move(nAxis, parameter, 0, true, ref err);
                        if (!ret)
                        {
                            string msg = Lang.T("移载入料轴上升失败,异常信息：") + Common.Common.GetErrDescription(err);
                            Common.Common.ShowMessageBox(msg);
                            return false;
                        }
                        ret = global.motion.WaitAxis(nAxis, ref err);
                        if (!ret)
                        {
                            string msg = Lang.T("移载入料轴上升失败,异常信息：") + Common.Common.GetErrDescription(err);
                            Common.Common.ShowMessageBox(msg);
                            return false;
                        }
                    }
                }
                if (!string.IsNullOrEmpty(Cb_iAxisZ.Text))
                {
                    //升切割Z轴
                    nAxis = Convert.ToInt32(Cb_iAxisZ.Text);
                    if (nAxis != -1)
                    {
                        AxisParameter parameter = new AxisParameter();
                        parameter.units = Convert.ToSingle(Tbx_Units_Z.Text);
                        parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_Z.Text);
                        //parameter.speed = Convert.ToSingle(Tbx_Speed_Z.Text);
                        parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_Z.Text);
                        parameter.acc = Convert.ToSingle(Tbx_Accel_Z.Text);
                        parameter.dec = Convert.ToSingle(Tbx_Decel_Z.Text);
                        parameter.sramp = Convert.ToSingle(Tbx_Sramp_Z.Text);
                        float pos = Convert.ToSingle(Tbx_SafeZ.Text);

                        ret = global.motion.Move(nAxis, parameter, pos, true, ref err);
                        if (!ret)
                        {
                            string msg = Lang.T("切割Z轴1上升失败,异常信息：") + Common.Common.GetErrDescription(err);
                            Common.Common.ShowMessageBox(msg);
                            return false;
                        }
                        ret = global.motion.WaitAxis(nAxis, ref err);
                        if (!ret)
                        {
                            string msg = Lang.T("切割Z轴1上升失败,异常信息：") + Common.Common.GetErrDescription(err);
                            Common.Common.ShowMessageBox(msg);
                            return false;
                        }
                    }
                }
                if (!string.IsNullOrEmpty(Cb_iAxisZ2.Text))
                {
                    //升切割Z轴2
                    nAxis = Convert.ToInt32(Cb_iAxisZ2.Text);
                    if (nAxis != -1)
                    {
                        AxisParameter parameter = new AxisParameter();
                        parameter.units = Convert.ToSingle(Tbx_Units_Z2.Text);
                        parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_Z2.Text);
                        //parameter.speed = Convert.ToSingle(Tbx_Speed_Z2.Text);
                        parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_Z2.Text);
                        parameter.acc = Convert.ToSingle(Tbx_Accel_Z2.Text);
                        parameter.dec = Convert.ToSingle(Tbx_Decel_Z2.Text);
                        parameter.sramp = Convert.ToSingle(Tbx_Sramp_Z2.Text);
                        float pos = Convert.ToSingle(Tbx_SafeZ2.Text);
                        ret = global.motion.Move(nAxis, parameter, pos, true, ref err);
                        if (!ret)
                        {
                            string msg = Lang.T("切割Z轴2上升失败,异常信息：") + Common.Common.GetErrDescription(err);
                            Common.Common.ShowMessageBox(msg);
                            return false;
                        }
                        ret = global.motion.WaitAxis(nAxis, ref err);
                        if (!ret)
                        {
                            string msg = Lang.T("切割Z轴2上升失败,异常信息：") + Common.Common.GetErrDescription(err);
                            Common.Common.ShowMessageBox(msg);
                            return false;
                        }
                    }
                }
            }

            return ret;
        }

        #endregion
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var wa = SystemParameters.WorkArea;
            if (Width > wa.Width - 16) Width = Math.Max(800, wa.Width - 16);
            if (Height > wa.Height - 16) Height = Math.Max(560, wa.Height - 16);
            Left = wa.Left + (wa.Width - Width) / 2;
            Top = wa.Top + (wa.Height - Height) / 2;

            _isLoadingLanguage = true;
            try
            {
                Cb_Country.ItemsSource = Lang.AvailableLanguages;
                Cb_Country.SelectedValue = Lang.CurrentCode;
            }
            finally
            {
                _isLoadingLanguage = false;
            }
            if (global.curUserAccount.UserName == "Developer")
            {
                BtnSpindleTest.Visibility = Visibility.Visible;
               
            }
            else
            {
                BtnSpindleTest.Visibility = Visibility.Hidden;
               

            }

        }

        private void Window_ContentRendered(object sender, EventArgs e)
        {
            Init();
        }
        private void Worker_Completed(object sender, RunWorkerCompletedEventArgs e)
        {

        }
        private void Loads_Completed(object sender, EventArgs e)
        {

        }
        private void Init()
        {
            Dispatcher.Invoke(new Action(() =>
            {
                if (global.curUserAccount.Rights >= 4)
                {
                    tab_maintenance.Visibility = Visibility.Visible;
                    KnifePocketgrid.Visibility = Visibility.Visible;
                    tab_SoftwareSettings.Visibility = Visibility.Visible;
                }
                else
                {
                    tab_maintenance.Visibility = Visibility.Collapsed;
                    KnifePocketgrid.Visibility = Visibility.Collapsed;
                    tab_SoftwareSettings.Visibility = Visibility.Collapsed;
                }
                if (!global.IsOnLine)
                {
                    Cb_ManualMode.Visibility = Visibility.Collapsed;
                    tab_InputPLC.Visibility = Visibility.Hidden;
                    tab_OutputPLC.Visibility = Visibility.Hidden;
                }
                if (global.Management.EnablePLC)
                {
                    tab_InputPLC.Visibility = Visibility.Visible;
                    tab_OutputPLC.Visibility = Visibility.Visible;
                }
                else
                {
                    tab_InputPLC.Visibility = Visibility.Hidden;
                    tab_OutputPLC.Visibility = Visibility.Hidden;
                }

            }));

            MainWindow.mainWindow.dpTimer.Stop();

            global.Machine.SetMachineState(MachineState.OPERATE);
            InitTabEnvironmental();
            InitTabWork();
            InitTabSoftware();
            InitTabExtend();
            InitLoginRecord();
            if (global.curUserAccount.UserName == "Developer")
            {
                Tab_Machine.Visibility = Visibility.Visible;
                Tab_System.Visibility = Visibility.Visible;
                Cb_IgnoreMark.Visibility = Visibility.Visible;
                Lal39.Visibility= Visibility.Visible;
                InitTabSystem();
                InitTabMachine();
              
            }
            else
            {
                Tab_Machine.Visibility = Visibility.Collapsed;
                Tab_System.Visibility = Visibility.Collapsed;
                Cb_IgnoreMark.Visibility = Visibility.Collapsed;
                Lal39.Visibility = Visibility.Collapsed;
            }

            dpTimer = new DispatcherTimer();
            dpTimer.Interval = TimeSpan.FromMilliseconds(300);
            dpTimer.Tick += Dptimer_Tick;

            dpTimerIO = new DispatcherTimer();
            dpTimerIO.Interval = TimeSpan.FromMilliseconds(500);
            dpTimerIO.Tick += DpTimerIO_Tick;
            LoadFinish = true;
        }

        private void DpTimerIO_Tick(object sender, EventArgs e)
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                //这里需要修改
                if (global.motion.Handle != (IntPtr)0)
                {
                    uint iostate = 0;
                    int err = 0;
                    Type t = global.systemIO.Input.GetType();
                    FieldInfo[] PropertyList = t.GetFields();
                    foreach (FieldInfo item in PropertyList)
                    {
                        IOConfig value = (IOConfig)item.GetValue(global.systemIO.Input);
                        //if (value.name == "左台板升降气缸上升")
                        //{
                        //    if (value.Status)
                        //    {
                        //        global.leftParameter.MuchMark = true;
                        //    }
                        //    else
                        //    {
                        //        global.leftParameter.MuchMark = false;
                        //    }
                        //}
                        //if (value.name == "右台板升降气缸上升")
                        //{
                        //    if (value.Status)
                        //    {
                        //        global.rightParameter.MuchMark = true;
                        //    }
                        //    else
                        //    {
                        //        global.rightParameter.MuchMark = false;
                        //    }
                        //}
                        if (value == null) continue;
                        if (value.enable)
                        {
                            Button button = GetButton(value.index, true);
                            if (button != null)
                            {
                                if (value.type == IOType.Card)
                                {
                                    global.motion.GetInput(value.index, ref iostate, ref err);
                                }
                                else if (value.type == IOType.PLC)
                                {
                                    global.plc.GetInput(value.index, ref iostate, ref err);
                                }

                                if (iostate == 1)
                                {
                                    this.Dispatcher.BeginInvoke(new Action(() =>
                                    {
                                        button.Style = FindResource("ButtonStyle8") as Style;
                                    }));
                                }
                                else
                                {
                                    this.Dispatcher.BeginInvoke(new Action(() =>
                                    {
                                        button.Style = FindResource("ButtonStyle7") as Style;
                                    }));
                                }
                            }
                        }
                    }
                }
            }));
        }

        #region 初始化各tab参数

        /// <summary>
        /// 初始化设备参数
        /// </summary>
        private void InitTabMachine()
        {
            isInitTabMachine = true;
            try
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    if (global.curUserAccount.UserName == "Developer")
                    {
                        Tab_Machine.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        Tab_Machine.Visibility = Visibility.Collapsed;
                    }
                    //其他的参数暂未开发


                    Cb_DustModel.SelectedIndex = (int)global.systemParameter.DustModel;
                    Cb_DustStructure.SelectedIndex = (int)global.systemParameter.DustStructure;

                    string[] PortList = SerialPort.GetPortNames().ToArray();

                    Co_SpindleCom.Items.Clear();
                    for (int i = 0; i < PortList.Length; i++)
                        Co_SpindleCom.Items.Add(PortList[i]);
                    Co_SpindleCom2.Items.Clear();
                    for (int i = 0; i < PortList.Length; i++)
                        Co_SpindleCom2.Items.Add(PortList[i]);
                    Co_SawCom.Items.Clear();
                    for (int i = 0; i < PortList.Length; i++)
                        Co_SawCom.Items.Add(PortList[i]);

                    Co_SawCom2.Items.Clear();
                    for (int i = 0; i < PortList.Length; i++)
                        Co_SawCom2.Items.Add(PortList[i]);

                    //铣刀主轴
                    Cb_SpindleControllerModel.SelectedValue = global.systemParameter.SpindleController;
                    Cb_SpindleModel.SelectedValue = global.systemParameter.SpindleModel;
                    Cb_SpindleCom.IsChecked = global.systemParameter.Spindle_Con_Com;
                    Cb_SpindleIP.IsChecked = global.systemParameter.Spindle_Con_IP;
                    Cb_SpindleMontion.IsChecked = global.systemParameter.Spindle_Con_Card;
                    Tb_SpindleIP.Text = global.systemParameter.SpindleIP;
                    Co_SpindleCom.Text = global.systemParameter.SpindleCom;
                    Cb_DoubleSpindle.IsChecked = global.systemParameter.DoubleSpindle;
                    Tb_SpindleIP2.Text = global.systemParameter.SpindleIP2;
                    Co_SpindleCom2.Text = global.systemParameter.SpindleCom2;

                    //锯片主轴
                    Cb_SawControllerModel.SelectedValue = global.systemParameter.SawController;
                    Cb_SawModel.SelectedValue = global.systemParameter.SawModel;
                    Cb_SawCom.IsChecked = global.systemParameter.Saw_Con_Com;
                    Cb_SawIP.IsChecked = global.systemParameter.Saw_Con_IP;
                    Cb_SawMontion.IsChecked = global.systemParameter.Saw_Con_Card;
                    Tb_SawIP.Text = global.systemParameter.SawIP;
                    Co_SawCom.Text = global.systemParameter.SawCom;
                    Cb_DoubleSaw.IsChecked = global.systemParameter.DoubleSaw;
                    Tb_SawIP2.Text = global.systemParameter.SawIP2;
                    Co_SawCom2.Text = global.systemParameter.SawCom2;
                    cb_SaveOrgData.IsChecked = global.systemParameter.bSaveOrgData;
                    Tb_SawSpeedRatio.Text = global.systemParameter.SawSpeedRatio.ToString();
                    Tb_SpeedRatio.Text = global.systemParameter.SpeedRatio.ToString();

                    //4041丢刀参数
                    Tb_StartSpeed.Text = global.systemParameter.Loss.StartSpeed.ToString();
                    Tb_RunSpeed.Text = global.systemParameter.Loss.RunSpeed.ToString();
                    Tb_ACC.Text = global.systemParameter.Loss.Acc.ToString();
                    Tb_DEC.Text = global.systemParameter.Loss.Dec.ToString();
                    Tb_StartPos.Text = global.systemParameter.Loss.StartPos.ToString();
                    Tb_EndPos.Text = global.systemParameter.Loss.EndPos.ToString();
                    Tb_Trips.Text = global.systemParameter.Loss.Trips.ToString();

                    if (global.systemParameter.InitialWindown && !string.IsNullOrWhiteSpace(global.systemParameter.CompanyName))
                    {
                        Tb_Company.Text = global.systemParameter.CompanyName;
                    }
                    else
                    {
                        Tb_Company.Text = Lang.T("东莞市智茂自动化设备有限公司");
                    }
                    if (global.systemParameter.InitialWindownSet && !string.IsNullOrWhiteSpace(global.systemParameter.ModelName))
                    {
                        Tb_MachineModel.Text = global.systemParameter.ModelName;
                    }
                    else
                    {
                        Tb_MachineModel.Text = global.Management.deviceType.ToString();
                    }

                    Cb_InitialWindown.IsChecked = global.systemParameter.InitialWindown;
                    Cb_InitialWindownSet.IsChecked = global.systemParameter.InitialWindownSet;
                }));
            }
            catch
            {
            }
        }

        /// <summary>
        /// 初始化扩展模块
        /// </summary>
        private void InitTabExtend()
        {
            isInitTabExtend = true;
            string[] PortList = SerialPort.GetPortNames().ToArray();
            Cb_WindCom.Items.Clear();
            for (int i = 0; i < PortList.Length; i++)
                Cb_WindCom.Items.Add(PortList[i]);

            Cb_WindCom2.Items.Clear();
            for (int i = 0; i < PortList.Length; i++)
                Cb_WindCom2.Items.Add(PortList[i]);





            try
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    if (global.curUserAccount.UserName == "Root")
                    {
                        Tab_Extend.Visibility = Visibility.Visible;
                        //Cb_IgnoreMark.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        Tab_Extend.Visibility = Visibility.Collapsed;
                        //Cb_IgnoreMark.Visibility = Visibility.Collapsed;
                    }

                    Cb_EnableWindTest.IsChecked = global.systemParameter.bUseWind;
                    Cb_EnableWindTest2.IsChecked = global.systemParameter.bUseWind2;
                    Tb_SPEC_UL.Text = global.systemParameter.WindSpecUp.ToString("f3"); 
                    Tb_SPEC_DL.Text = global.systemParameter.WindSpecDn.ToString("f3");
                    Tb_SPEC_UL2.Text = global.systemParameter.WindSpecUp2.ToString("f3");
                    Tb_SPEC_DL2.Text = global.systemParameter.WindSpecDn2.ToString("f3");

                    Cb_EnableChiefAxisTest.IsChecked = global.systemParameter.bUseChiefTest;
                    Cb_EnableChiefAxisTest2.IsChecked = global.systemParameter.bUseChiefTest2;




                }));
            }
            catch
            {
            }
        }



        /// <summary>
        /// 初始化系统参数界面--当前界面仅限开发者权限可见
        /// </summary>
        private void InitTabSystem()
        {
            isInitTabSystem = true;
            try
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    if (global.curUserAccount.UserName == "Developer")
                    {
                        Tab_System.Visibility = Visibility.Visible;
                        Cb_DoorTestCloseSystem.Visibility = Visibility.Visible;
                        Cb_LightTestCloseSystem.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        Tab_System.Visibility = Visibility.Collapsed;
                        Cb_DoorTestCloseSystem.Visibility = Visibility.Hidden;
                        Cb_LightTestCloseSystem.Visibility = Visibility.Hidden;
                    }

                    Cb_BacklashX.IsChecked = global.systemParameter.BacklashX1;
                    Cb_BacklashX2.IsChecked = global.systemParameter.BacklashX2;
                    Cb_BacklashY1.IsChecked = global.systemParameter.BacklashY1;
                    Cb_BacklashY2.IsChecked = global.systemParameter.BacklashY2;
                    Tb_BacklashXUnit.Text = global.systemParameter.BacklashX1Unit.ToString("f3");
                    Tb_BacklashX2Unit.Text = global.systemParameter.BacklashX2Unit.ToString("f3");
                    Tb_BacklashY1Unit.Text = global.systemParameter.BacklashY1Unit.ToString("f3");
                    Tb_BacklashY2Unit.Text = global.systemParameter.BacklashY2Unit.ToString("f3");

                    Cb_CuttingExtension.IsChecked = global.systemParameter.CuttingExtension;
                    Tb_CuttingExtension.Text = global.systemParameter.ExtensionLength.ToString("f3");
                    Cb_DoorTestCloseSystem.IsChecked = global.systemParameter.DoorTestCloseSystem;
                    Cb_LightTestCloseSystem.IsChecked = global.systemParameter.LightTestCloseSystem;
                    Cb_EnableVisible.IsChecked = global.systemParameter.EnableVisible;
                    Cb_EnableLaserWorkHeight.IsChecked = global.systemParameter.EnableLaserWorkHeight;
                    UpdateLaserWorkHeightVisibility(global.systemParameter.EnableLaserWorkHeight);

                    Cb_CuttingDirection.IsChecked = global.systemParameter.CuttingDirection;
                    Cb_LeftToRight.IsChecked = global.systemParameter.LeftToRight;
                    Cb_RightToLeft.IsChecked = global.systemParameter.RightToLeft;
                    Cb_BottomToTop.IsChecked = global.systemParameter.BottomToTop;
                    Cb_TopToBottom.IsChecked = global.systemParameter.TopToBottom;
                    Tb_DueDate.Text = global.systemParameter.DueDate.ToString();
                    Tb_CameraViewWidth.Text = global.systemParameter.CameraViewWidth.ToString();
                    Tb_CameraViewHeight.Text = global.systemParameter.CameraViewHeight.ToString();
                    Cb_Camera_ReverseX.IsChecked = global.systemParameter.CameraReverseX;
                    Cb_Camera_ReverseY.IsChecked = global.systemParameter.CameraReverseY;
                }));
            }
            catch
            {
            }

        }

        /// <summary>
        /// 初始化环境设定
        /// </summary>
        private void InitTabEnvironmental()
        {
            isInitTabEnvironmental = true;
            try
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Tb_LeftWorkHeight.Text = global.leftParameter.WorkingHeight.ToString("f3");
                    Tb_RightWorkHeight.Text = global.rightParameter.WorkingHeight.ToString("f3");
                    Tb_LeftWorkHeight2.Text = global.leftParameter.WorkingHeight2.ToString("f3");
                    Tb_RightWorkHeight2.Text = global.rightParameter.WorkingHeight2.ToString("f3");

                    //for (int i = 0; i < SystemCofigXml.SupportLanguage.Length; i++)
                    //{
                    //    Cb_Country.Items.Add(SystemCofigXml.SupportLanguage[i]);
                    //}
                    //Cb_Country.SelectedIndex = SystemCofigXml.DefLanguage;

                }));
            }
            catch
            {
                Tb_LeftWorkHeight.Text = "0";
                Tb_RightWorkHeight.Text = "0";
                Tb_LeftWorkHeight2.Text = "0";
                Tb_RightWorkHeight2.Text = "0";
            }
            if (global.systemParameter.spindlesType == SpindlesType.Saw)
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    lb_WorkHeight.Visibility = Visibility.Collapsed;
                    lb_WorkHeightUnit.Visibility = Visibility.Collapsed;
                    Tb_LeftWorkHeight.Visibility = Visibility.Collapsed;
                    Tb_RightWorkHeight.Visibility = Visibility.Collapsed;
                    Tb_LeftCutterGroove1X.Visibility = Visibility.Collapsed;
                    Tb_LeftCutterGroove1Y.Visibility = Visibility.Collapsed;
                    Tb_RightCutterGroove1X.Visibility = Visibility.Collapsed;
                    Tb_RightCutterGroove1Y.Visibility = Visibility.Collapsed;
                    Tb_LeftCutterGroove2X.Visibility = Visibility.Collapsed;
                    Tb_LeftCutterGroove2Y.Visibility = Visibility.Collapsed;
                    Tb_RightCutterGroove2X.Visibility = Visibility.Collapsed;
                    Tb_RightCutterGroove2Y.Visibility = Visibility.Collapsed;
                    Tb_LeftCutterGroove3X.Visibility = Visibility.Collapsed;
                    Tb_LeftCutterGroove3Y.Visibility = Visibility.Collapsed;
                    Tb_RightCutterGroove3X.Visibility = Visibility.Collapsed;
                    Tb_RightCutterGroove3Y.Visibility = Visibility.Collapsed;
                    Tb_LeftCutterGroove4X.Visibility = Visibility.Collapsed;
                    Tb_LeftCutterGroove4Y.Visibility = Visibility.Collapsed;
                    Tb_RightCutterGroove4X.Visibility = Visibility.Collapsed;
                    Tb_RightCutterGroove4Y.Visibility = Visibility.Collapsed;
                    Tb_LeftCutterGroove5X.Visibility = Visibility.Collapsed;
                    Tb_LeftCutterGroove5Y.Visibility = Visibility.Collapsed;
                    Tb_RightCutterGroove5X.Visibility = Visibility.Collapsed;
                    Tb_RightCutterGroove5Y.Visibility = Visibility.Collapsed;
                    Tb_LeftCutterGroove6X.Visibility = Visibility.Collapsed;
                    Tb_LeftCutterGroove6Y.Visibility = Visibility.Collapsed;
                    Tb_RightCutterGroove6X.Visibility = Visibility.Collapsed;
                    Tb_RightCutterGroove6Y.Visibility = Visibility.Collapsed;

                    lb_LeftCutterGroove1X.Visibility = Visibility.Collapsed;
                    lb_LeftCutterGroove1Y.Visibility = Visibility.Collapsed;
                    lb_LeftCutterGroove2X.Visibility = Visibility.Collapsed;
                    lb_LeftCutterGroove2Y.Visibility = Visibility.Collapsed;
                    lb_LeftCutterGroove3X.Visibility = Visibility.Collapsed;
                    lb_LeftCutterGroove3Y.Visibility = Visibility.Collapsed;
                    lb_LeftCutterGroove4X.Visibility = Visibility.Collapsed;
                    lb_LeftCutterGroove4Y.Visibility = Visibility.Collapsed;
                    lb_LeftCutterGroove5X.Visibility = Visibility.Collapsed;
                    lb_LeftCutterGroove5Y.Visibility = Visibility.Collapsed;
                    lb_LeftCutterGroove6X.Visibility = Visibility.Collapsed;
                    lb_LeftCutterGroove6Y.Visibility = Visibility.Collapsed;

                    lb_LeftCutterGroove1XUnit.Visibility = Visibility.Collapsed;
                    lb_LeftCutterGroove1YUnit.Visibility = Visibility.Collapsed;
                    lb_LeftCutterGroove2XUnit.Visibility = Visibility.Collapsed;
                    lb_LeftCutterGroove2YUnit.Visibility = Visibility.Collapsed;
                    lb_LeftCutterGroove3XUnit.Visibility = Visibility.Collapsed;
                    lb_LeftCutterGroove3YUnit.Visibility = Visibility.Collapsed;
                    lb_LeftCutterGroove4XUnit.Visibility = Visibility.Collapsed;
                    lb_LeftCutterGroove4YUnit.Visibility = Visibility.Collapsed;
                    lb_LeftCutterGroove5XUnit.Visibility = Visibility.Collapsed;
                    lb_LeftCutterGroove5YUnit.Visibility = Visibility.Collapsed;
                    lb_LeftCutterGroove6XUnit.Visibility = Visibility.Collapsed;
                    lb_LeftCutterGroove6YUnit.Visibility = Visibility.Collapsed;
                    Border_CutterBladeLength.Visibility = Visibility.Collapsed;
                    lb_CutterBladeLengthTitle.Visibility = Visibility.Collapsed;

                }));
            }
            else if (global.systemParameter.spindlesType == SpindlesType.Cutter || global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    lb_WorkHeight2.Visibility = Visibility.Collapsed;
                    Tb_LeftWorkHeight2.Visibility = Visibility.Collapsed;
                    Tb_RightWorkHeight2.Visibility = Visibility.Collapsed;
                    lb_RightWorkHeight2.Visibility = Visibility.Collapsed;

                }));
            }
            Tb_LeftCutterGroove1X.Text = global.systemParameter.BaseCutterPos[0].X.ToString("f3");
            Tb_BladeLength_0_5.Text = global.systemParameter.CutterBladeLength_0_5.ToString("f3");
            Tb_BladeLength_0_8.Text = global.systemParameter.CutterBladeLength_0_8.ToString("f3");
            Tb_BladeLength_1_0.Text = global.systemParameter.CutterBladeLength_1_0.ToString("f3");
            Tb_BladeLength_1_2.Text = global.systemParameter.CutterBladeLength_1_2.ToString("f3");
            Tb_BladeLength_1_5.Text = global.systemParameter.CutterBladeLength_1_5.ToString("f3");
            Tb_BladeLength_1_6.Text = global.systemParameter.CutterBladeLength_1_6.ToString("f3");
            Tb_BladeLength_1_8.Text = global.systemParameter.CutterBladeLength_1_8.ToString("f3");
            Tb_BladeLength_2_0.Text = global.systemParameter.CutterBladeLength_2_0.ToString("f3");
            Tb_BladeLength_2_5.Text = global.systemParameter.CutterBladeLength_2_5.ToString("f3");
            Tb_LeftCutterGroove1Y.Text = global.systemParameter.BaseCutterPos[0].Y.ToString("f3");
            Tb_RightCutterGroove1X.Text = global.systemParameter.BaseCutterPos[10].X.ToString("f3");
            Tb_RightCutterGroove1Y.Text = global.systemParameter.BaseCutterPos[10].Y.ToString("f3");
            Tb_LeftCutterGroove2X.Text = global.systemParameter.BaseCutterPos[1].X.ToString("f3");
            Tb_LeftCutterGroove2Y.Text = global.systemParameter.BaseCutterPos[1].Y.ToString("f3");
            Tb_RightCutterGroove2X.Text = global.systemParameter.BaseCutterPos[11].X.ToString("f3");
            Tb_RightCutterGroove2Y.Text = global.systemParameter.BaseCutterPos[11].Y.ToString("f3");
            Tb_LeftCutterGroove3X.Text = global.systemParameter.BaseCutterPos[2].X.ToString("f3");
            Tb_LeftCutterGroove3Y.Text = global.systemParameter.BaseCutterPos[2].Y.ToString("f3");
            Tb_RightCutterGroove3X.Text = global.systemParameter.BaseCutterPos[12].X.ToString("f3");
            Tb_RightCutterGroove3Y.Text = global.systemParameter.BaseCutterPos[12].Y.ToString("f3");
            Tb_LeftCutterGroove4X.Text = global.systemParameter.BaseCutterPos[3].X.ToString("f3");
            Tb_LeftCutterGroove4Y.Text = global.systemParameter.BaseCutterPos[3].Y.ToString("f3");
            Tb_RightCutterGroove4X.Text = global.systemParameter.BaseCutterPos[13].X.ToString("f3");
            Tb_RightCutterGroove4Y.Text = global.systemParameter.BaseCutterPos[13].Y.ToString("f3");
            Tb_LeftCutterGroove5X.Text = global.systemParameter.BaseCutterPos[4].X.ToString("f3");
            Tb_LeftCutterGroove5Y.Text = global.systemParameter.BaseCutterPos[4].Y.ToString("f3");
            Tb_RightCutterGroove5X.Text = global.systemParameter.BaseCutterPos[14].X.ToString("f3");
            Tb_RightCutterGroove5Y.Text = global.systemParameter.BaseCutterPos[14].Y.ToString("f3");
            Tb_LeftCutterGroove6X.Text = global.systemParameter.BaseCutterPos[5].X.ToString("f3");
            Tb_LeftCutterGroove6Y.Text = global.systemParameter.BaseCutterPos[5].Y.ToString("f3");
            Tb_RightCutterGroove6X.Text = global.systemParameter.BaseCutterPos[15].X.ToString("f3");
            Tb_RightCutterGroove6Y.Text = global.systemParameter.BaseCutterPos[15].Y.ToString("f3");
            if (global.RPlat == null)
            {
                Tb_RightWorkHeight.Visibility = Visibility.Hidden;
                Tb_RightWorkHeight2.Visibility = Visibility.Hidden;
                Tb_RightWorkHeight.Visibility = Visibility.Collapsed;
                Tb_RightCutterGroove1X.Visibility = Visibility.Collapsed;
                Tb_RightCutterGroove1Y.Visibility = Visibility.Collapsed;
                Tb_RightCutterGroove2X.Visibility = Visibility.Collapsed;
                Tb_RightCutterGroove2Y.Visibility = Visibility.Collapsed;
                Tb_RightCutterGroove3X.Visibility = Visibility.Collapsed;
                Tb_RightCutterGroove3Y.Visibility = Visibility.Collapsed;
                Tb_RightCutterGroove4X.Visibility = Visibility.Collapsed;
                Tb_RightCutterGroove4Y.Visibility = Visibility.Collapsed;
                Tb_RightCutterGroove5X.Visibility = Visibility.Collapsed;
                Tb_RightCutterGroove5Y.Visibility = Visibility.Collapsed;
                Tb_RightCutterGroove6X.Visibility = Visibility.Collapsed;
                Tb_RightCutterGroove6Y.Visibility = Visibility.Collapsed;
                Tb_RightProjPath.Visibility = Visibility.Collapsed;
                lb_RightProjPath.Visibility = Visibility.Collapsed;
            }
        }

        /// <summary>
        /// 初始化工作设定
        /// </summary>
        private void InitTabWork()
        {
            isInitTabWork = true;

            if (global.systemParameter.EnableVisible)
            {
                Cb_DoorTestClose.Visibility = Visibility.Hidden;
                Cb_LightTestClose.Visibility = Visibility.Hidden;
            }
            else
            {
                Cb_DoorTestClose.Visibility = Visibility.Visible;
                Cb_LightTestClose.Visibility = Visibility.Visible;
            }

            if (global.systemParameter.spindlesType == SpindlesType.Saw)
            {
                lb_CutterTotalNum.Visibility = Visibility.Collapsed;
                Tb_CutterTotalNum.Visibility = Visibility.Collapsed;
                lb_platCutterNum.Visibility = Visibility.Collapsed;
                Tb_platCutterNum.Visibility = Visibility.Collapsed;
                lb_SpLowTime.Visibility = Visibility.Collapsed;
                Tb_SpLowTime.Visibility = Visibility.Collapsed;
                Rb_AutoToolChange.Visibility = Visibility.Collapsed;
                lb_ChangeCheck.Visibility = Visibility.Collapsed;
                Cb_BrokenCheck.Visibility = Visibility.Collapsed;
                Cb_DiameterCheck.Visibility = Visibility.Collapsed;
                Tb_DeepenDistance.Visibility = Visibility.Collapsed;
                lb_DeepenDistance.Visibility = Visibility.Collapsed;
                lb_DeepenDistanceT.Visibility = Visibility.Collapsed;
                lb_DeepenDistanceD.Visibility = Visibility.Collapsed;
            }
            this.Dispatcher.Invoke(new Action(() =>
            {
                Cb_TestMode.IsChecked = global.systemParameter.TestMode;
                Tb_LeftPlungeCutSpeed.Text = global.systemParameter.LeftPlungeCutSpeed.ToString("f1");
                Tb_RightPlungeCutSpeed.Text = global.systemParameter.RightPlungeCutSpeed.ToString("f1");
                Tb_LeftBackCutSpeed.Text = global.systemParameter.LeftBackCutSpeed.ToString("f1");
                Tb_RightBackCutSpeed.Text = global.systemParameter.RightBackCutSpeed.ToString("f1");
                Tb_DeepenDistance.Text = global.systemParameter.DeepenDistance.ToString("f2");
                Tb_CutterTotalNum.Text = global.systemParameter.CutterTotalNum.ToString();
                Tb_platCutterNum.Text = global.systemParameter.platCutterNum.ToString();
                Tb_SpLowTime.Text = global.systemParameter.SpLowTime.ToString();
                Cb_LightTestClose.IsChecked = global.systemParameter.LightTestClose;
                Tb_SpindleStandbyTime.Text = global.systemParameter.SpindleStandbyTime.ToString();
                Tb_SpindleMaintenanceTime.Text = global.systemParameter.SpindleMaintenanceTime.ToString();
                Tb_DustStandbyDelay.Text = global.systemParameter.DustStandbyDelay.ToString();
                Tb_DustStartDelay.Text = global.systemParameter.DustStartDelay.ToString();
                Tb_DustStopDelay.Text = global.systemParameter.DustStopDelay.ToString();

                if (global.systemParameter.ToolChangeIndicate == 0 ||
                        global.systemParameter.ToolChangeIndicate == 1)
                {
                    global.systemParameter.ToolChangeIndicate = 1;
                    Rb_ForceToolChange.IsChecked = true;
                }
                else
                {
                    Rb_PromptToolChange.IsChecked = true;
                }
                if (global.systemParameter.spindlesType == SpindlesType.Saw)
                {
                    Rb_HandMovementToolChange.IsChecked = true;
                }
                else
                {
                    if (global.systemParameter.ToolChangeMode == 0 || global.systemParameter.ToolChangeMode == 1)
                    {
                        global.systemParameter.ToolChangeMode = 1;
                        Rb_AutoToolChange.IsChecked = true;
                    }
                    else
                    {
                        Rb_HandMovementToolChange.IsChecked = true;
                    }
                }
                Cb_DoorTestClose.IsChecked = global.systemParameter.DoorTestClose;
                Cb_ManualMode.IsChecked = global.systemParameter.ManualMode;
                Cb_SinglePlatMode.IsChecked = global.systemParameter.SinglePlatMode;
                Cb_EnableLeftPlatform.IsChecked = global.systemParameter.EnableLeftPlatform;
                Cb_EnableRightPlatform.IsChecked = global.systemParameter.EnableRightPlatform;
                Cb_BrokenCheck.IsChecked = global.systemParameter.BrokenCheck;
                if (Cb_BrokenCheck.IsChecked == false)
                {
                    Cb_DiameterCheck.IsChecked = false;
                    Cb_DiameterCheck.IsEnabled = false;
                }
                Cb_DropKnife.IsChecked = global.systemParameter.DropKnife;
                Cb_DiameterCheck.IsChecked = global.systemParameter.DiameterCheck;
                Tb_ReturnDst.Text = global.systemParameter.ReturnDst.ToString("f2");
                Tb_SlowDownDistance.Text = global.systemParameter.SlowDownDistance.ToString("f2");
                Cb_CoverPlate.IsChecked = global.systemParameter.CoverPlate;

                if (global.RPlat == null || !global.IsDoublePlat)
                {
                    Tb_RightPlungeCutSpeed.Visibility = Visibility.Collapsed;
                    Tb_RightBackCutSpeed.Visibility = Visibility.Collapsed;
                    Cb_SinglePlatMode.Visibility = Visibility.Collapsed;
                    Cb_EnableLeftPlatform.Visibility = Visibility.Collapsed;
                    Cb_EnableRightPlatform.Visibility = Visibility.Collapsed;

                }

            }));
        }

        /// <summary>
        /// 初始化软体设定
        /// </summary>
        private void InitTabSoftware()
        {
            isInitSoftware = true;
            UpdateLaserWorkHeightVisibility(IsLaserWorkHeightEnabledInDialog());
            Cb_IgnoreMainAxis.Visibility = Visibility.Hidden ;
            if (global.systemParameter.spindlesType == SpindlesType.Saw)
            {
                lb_LeftCutterDiameterCompensation.Visibility = Visibility.Collapsed;
                Tb_LeftCutterDiameterCompensation.Visibility = Visibility.Collapsed;
                lb_LeftCutterDiameterCompensationUnit.Visibility = Visibility.Collapsed;
                lb_RightCutterDiameterCompensation.Visibility = Visibility.Collapsed;
                Tb_RightCutterDiameterCompensation.Visibility = Visibility.Collapsed;
                lb_RightCutterDiameterCompensationUnit.Visibility = Visibility.Collapsed;
                Cb_CutterPosOffsetCheck.Visibility = Visibility.Collapsed;
                Tb_CutterPosOffset.Visibility = Visibility.Collapsed;
                lb_CutterPosOffsetUnit.Visibility = Visibility.Collapsed;
                Btn_TargetSet.Visibility = Visibility.Collapsed;

                Tb_DeviationXR.Visibility = Visibility.Visible;
                Tb_DeviationYR.Visibility = Visibility.Visible;
                Tb_DeviationXN.Visibility = Visibility.Visible;
                Tb_DeviationYN.Visibility = Visibility.Visible;
                Tb_DeviationX.Visibility = Visibility.Hidden;
                Tb_DeviationY.Visibility = Visibility.Hidden;
                lb_saw0.Visibility = Visibility.Visible;
                lb_saw90.Visibility = Visibility.Visible;
                lb_mill.Visibility = Visibility.Hidden;

                Tb_SawDistance.Visibility = Visibility.Visible;
                lb_SawDistance.Visibility = Visibility.Visible;
                lb_SawDistanceUnit.Visibility = Visibility.Visible;
            }
            else if (global.systemParameter.spindlesType == SpindlesType.Cutter)
            {
                Tb_SawDistance.Visibility = Visibility.Hidden;
                lb_SawDistance.Visibility = Visibility.Hidden;
                lb_SawDistanceUnit.Visibility = Visibility.Hidden;
            }
            else if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {
                Tb_DeviationX2.Visibility = Visibility.Visible;
                Tb_DeviationY2.Visibility = Visibility.Visible;
                Tb_ResolutionX2.Visibility = Visibility.Visible;
                Tb_ResolutionY2.Visibility = Visibility.Visible;
            }
            else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                Cb_IgnoreMainAxis.Visibility = Visibility.Visible;
                lb_saw0.Visibility = Visibility.Visible;
                lb_saw90.Visibility = Visibility.Visible;
                Tb_SawDistance.Visibility = Visibility.Visible;
                lb_SawDistance.Visibility = Visibility.Visible;
                lb_SawDistanceUnit.Visibility = Visibility.Visible;
                Tb_DeviationXR.Visibility = Visibility.Visible;
                Tb_DeviationYR.Visibility = Visibility.Visible;
                Tb_DeviationXN.Visibility = Visibility.Visible;
                Tb_DeviationYN.Visibility = Visibility.Visible;
            }
            if (!global.IsDoublePlat)
            {
                Tb_RightDefaultFocusPosition.Visibility = Visibility.Hidden;
            }

            if (global.systemParameter.DoubleSaw || global.systemParameter.DoubleSpindle)
            {
                Cb_EnableRingLightRight.Visibility = Visibility.Visible;
                Cb_EnableCoaxialLightRight.Visibility = Visibility.Visible;
            }
            else
            {
                Cb_EnableRingLightRight.Visibility = Visibility.Hidden;
                Cb_EnableCoaxialLightRight.Visibility = Visibility.Hidden;
            }

            this.Dispatcher.Invoke(new Action(() =>
            {
                Tb_ResolutionX.Text = global.systemParameter.ResolutionX.ToString("f5");
                Tb_ResolutionY.Text = global.systemParameter.ResolutionY.ToString("f5");
                Tb_ResolutionX2.Text = global.systemParameter.ResolutionX2.ToString("f5");
                Tb_ResolutionY2.Text = global.systemParameter.ResolutionY2.ToString("f5");
                Tb_DeviationX.Text = global.systemParameter.deviationXY.X.ToString("f3");
                Tb_DeviationY.Text = global.systemParameter.deviationXY.Y.ToString("f3");

                Tb_DeviationX2.Text = global.systemParameter.deviationXY2.X.ToString("f3");
                Tb_DeviationY2.Text = global.systemParameter.deviationXY2.Y.ToString("f3");

                Tb_DeviationXR.Text = global.systemParameter.deviationXYR.X.ToString("f3");
                Tb_DeviationYR.Text = global.systemParameter.deviationXYR.Y.ToString("f3");

                Tb_DeviationXN.Text = global.systemParameter.deviationXYN.X.ToString("f3");
                Tb_DeviationYN.Text = global.systemParameter.deviationXYN.Y.ToString("f3");

                Tb_MarkDeviationUpperLimit.Text = global.systemParameter.MarkDeviationUpperLimit.ToString("f3");
                Tb_LeftCutterDiameterCompensation.Text = global.systemParameter.LeftCutterDiameterCompensation.ToString("f3");
                Tb_RightCutterDiameterCompensation.Text = global.systemParameter.RightCutterDiameterCompensation.ToString("f3");
                Tb_FeedTrackWidthCompensate.Text = global.systemParameter.FeedTrackWidthCompensate.ToString("f3");
                Tb_OutputTrackWidthCompensate.Text = global.systemParameter.OutputTrackWidthCompensate.ToString("f3");
                Tb_LeftDefaultFocusPosition.Text = global.systemParameter.DefaultFocusPosition.ToString("f3");
                Tb_RightDefaultFocusPosition.Text = global.systemParameter.RightDefaultFocusPosition.ToString("f3");
                Cb_CutterPosOffsetCheck.IsChecked = global.systemParameter.CutterPosOffsetCheck;
                Tb_CutterPosOffset.Text = global.systemParameter.CutterPosOffset.ToString("f3");
                Cb_AlignWithoutCorrect.IsChecked = global.systemParameter.AlignWithoutCorrect;
                Cb_FoolProof.IsChecked = global.systemParameter.FoolProof;
                Tb_MarkDelay.Text = global.systemParameter.MarkDelay.ToString();

                Cb_DebugLog.IsChecked = global.systemParameter.DebugLog;
                Scan_Open.IsChecked = global.systemParameter.ScanOpenFile;
                Cb_EnableExtramanp.IsChecked = global.systemParameter.ExtramanpModel;
                //20260625
                Cb_EnableFixUpDnCylinder.IsChecked = global.systemParameter.EnableFixUpDnCylinder;
                Cb_AltimetryRetry.IsChecked = global.systemParameter.AltimetryRetry;
                Cb_PlatAvoid.IsChecked = global.systemParameter.PlatAvoid;

                Cb_EnableRingLightLeft.IsChecked = global.systemParameter.EnableRingLightLeft;
                Cb_EnableCoaxialLightLeft.IsChecked = global.systemParameter.EnableCoaxialLightLeft;
                Cb_EnableRingLightRight.IsChecked = global.systemParameter.EnableRingLightRight;
                Cb_EnableCoaxialLightRight.IsChecked = global.systemParameter.EnableCoaxialLightRight;

                // 左右档案存储路径
                Tb_LeftProjPath.Text = global.systemParameter.LeftProjPath;
                Tb_RightProjPath.Text = global.systemParameter.RightProjPath;

                Tb_ScanCCDOffsetX.Text = global.systemParameter.ScanCCDOffsetX.ToString("F2");
                Tb_ScanCCDOffsetY.Text = global.systemParameter.ScanCCDOffsetY.ToString("F2");

                Cb_PCBBoardLaserAltimetryOffsetCheck.IsChecked = global.systemParameter.AltimetryCheck;
                Tb_PCBBoardLaserAltimetryOffset.Text = global.systemParameter.PcbLaserMeaHeightDevVal.ToString("F2");
                Tb_PlatenLaserAltimetryOffset.Text = global.systemParameter.PlatLaserMeaHeightDevVal.ToString("F2");
                Tb_ProductExistLasertAltimetryOffset.Text = global.systemParameter.PlatLasertDevVal.ToString("F2");
                Tb_CCDDeviationX.Text = global.systemParameter.MeaHtCCDOffsetX.ToString("F2");
                Tb_CCDDeviationY.Text = global.systemParameter.MeaHtCCDOffsetY.ToString("F2");
                Tb_CCDDeviationX2.Text = global.systemParameter.MeaHtCCDOffsetX2.ToString("F2");
                Tb_CCDDeviationY2.Text = global.systemParameter.MeaHtCCDOffsetY2.ToString("F2");
                RB_Z.IsChecked = global.systemParameter.LaserLocationZ;
                RB_M.IsChecked = global.systemParameter.LaserLocationMZ;
                Tb_SawDistance.Text = global.systemParameter.SawDistance.ToString("F2");
                Cb_LRConsistency.IsChecked = global.systemParameter.LRConsistency;
                Cb_ManualCalMark.IsChecked = global.systemParameter.ManualCalMark;
                Cb_IgnoreMark.IsChecked = global.systemParameter.IgnoreMark;
                Cb_IgnoreMainAxis.IsChecked = global.systemParameter.bSawSpinCloseMainAxis;
                Cb_EnableIonWind.IsChecked = global.systemParameter.EnableIonWind;
                Cb_EnableVacuumPump.IsChecked = global.systemParameter.EnableVacuumPump;
                Cb_Permission.IsChecked = global.systemParameter.EnablePermission;
                Tb_PermissionTimeOut.Text = global.systemParameter.PermissionTimeOut.ToString();
                Tb_SpindleStartTimeOut.Text = global.systemParameter.SpindleStartTimeOut.ToString();
                Cb_MarkRetry.IsChecked = global.systemParameter.MarkRetry;
                Cb_AluminumSpindle.IsChecked = global.systemParameter.AluminumSpindle;
                Cb_MarkRetryManual.IsChecked = global.systemParameter.MarkRetryManual;

                Tb_PlatOffsetX.Text = global.systemParameter.PlatOffsetX.ToString("F2");
                Tb_PlatOffsetY.Text = global.systemParameter.PlatOffsetY.ToString("F2");

                Cb_CutCheck.IsChecked = global.systemParameter.CutCheck;
                Tb_CutUpper.Text = global.systemParameter.CutUpperLimit.ToString("F3");
                Tb_CutDown.Text = global.systemParameter.CutLowerLimit.ToString("F3");
                Tb_CutAngle.Text = global.systemParameter.CutAngleLimit.ToString("F3");

                string[] PortList = SerialPort.GetPortNames().ToArray();
                Cb_ScanCom.Items.Clear();
                for (int i = 0; i < PortList.Length; i++)
                    Cb_ScanCom.Items.Add(PortList[i]);

                Cb_Laser1Com.Items.Clear();
                for (int i = 0; i < PortList.Length; i++)
                    Cb_Laser1Com.Items.Add(PortList[i]);
                
                //主轴监控
                Cb_MainAixCom.Items.Clear();
                for (int i = 0; i < PortList.Length; i++)
                    Cb_MainAixCom.Items.Add(PortList[i]);
                //风速监控 
                Cb_WindCom.Items.Clear();
                for (int i = 0; i < PortList.Length; i++)
                    Cb_WindCom.Items.Add(PortList[i]);
                Cb_WindCom2.Items.Clear();
                for (int i = 0; i < PortList.Length; i++)
                    Cb_WindCom2.Items.Add(PortList[i]);


                //扫码枪2，主轴监控 如果双主轴则显示
                if (global.systemParameter.DoubleSpindle)
                {
                    lb_Barcode2.Visibility = Visibility.Visible;
                    lb_Com2.Visibility = Visibility.Visible;
                    Cb_ScanCom2.Visibility = Visibility.Visible;
                    lb_IP2.Visibility = Visibility.Visible;
                    Tb_IP2.Visibility = Visibility.Visible;

                    Cb_MainAixCom2.Visibility = Visibility.Visible;
                    lb_MainAixCom2.Visibility = Visibility.Visible;
                    Cb_EnableChiefAxisTest2.Visibility = Visibility.Visible;

                    Cb_ScanCom2.Items.Clear();
                    for (int i = 0; i < PortList.Length; i++)
                        Cb_ScanCom2.Items.Add(PortList[i]);

                    Cb_MainAixCom2.Items.Clear();
                    for (int i = 0; i < PortList.Length; i++)
                        Cb_MainAixCom2.Items.Add(PortList[i]);

                    Cb_Laser2Com.Items.Clear();
                    for (int i = 0; i < PortList.Length; i++)
                        Cb_Laser2Com.Items.Add(PortList[i]);
                    Cb_ScanCom2.Text = global.systemParameter.ScanCom2;
                    Tb_IP2.Text = global.systemParameter.ScanIP2;
                }
                else
                {
                    lb_Barcode2.Visibility = Visibility.Collapsed;
                    lb_Com2.Visibility = Visibility.Collapsed;
                    Cb_ScanCom2.Visibility = Visibility.Collapsed;
                    lb_IP2.Visibility = Visibility.Collapsed;
                    Tb_IP2.Visibility = Visibility.Collapsed;
                    Cb_MainAixCom2.Visibility = Visibility.Collapsed;
                    lb_MainAixCom2.Visibility = Visibility.Collapsed;
                    Cb_EnableChiefAxisTest2.Visibility = Visibility.Collapsed;
                }
                //激光
                Cb_LaserType.SelectedIndex =(int)global.systemParameter.LaserType;

                //扫码模块
                Cb_ScanCodeType.SelectedValue = global.systemParameter.ScanCodeType;
                Cb_Substrate.IsChecked = global.systemParameter.SubstrateScan;
                Cb_Track.IsChecked = global.systemParameter.TrackScan;
                Cb_Transfer.IsChecked = global.systemParameter.TransferScan;
                Cb_TransferTray.IsChecked = global.systemParameter.TransferTrayScan;
                Tb_ScanTimeOut.Text = global.systemParameter.TimeOutScan.ToString();
                Cb_ScanCom.Text = global.systemParameter.ScanCom;
                Cb_ScanCom2.Text = global.systemParameter.ScanCom2;
                Cb_Laser1Com.Text = global.systemParameter.LaserCom;
                Cb_Laser2Com.Text = global.systemParameter.LaserCom2;
                Cb_Com.IsChecked = global.systemParameter.Scan_Con_Com;
                Cb_IP.IsChecked = global.systemParameter.Scan_Con_IP;
                Cb_LaserCom.IsChecked = global.systemParameter.Laser_Con_Com;
                Cb_laserIP.IsChecked = global.systemParameter.Laser_Con_IP;
                Tb_IP.Text = global.systemParameter.ScanIP;
                Tb_IP2.Text = global.systemParameter.ScanIP2;
                Cb_Scan.IsChecked = global.systemParameter.KeyenceScan;
                Cb_CCD.IsChecked = global.systemParameter.CCDScan;
                //主轴检测
                Cb_MainAixCom.Text = global.systemParameter.ChiefTestCom;
                Cb_MainAixCom2.Text = global.systemParameter.ChiefTestCom2;
                Cb_EnableChiefAxisTest.IsChecked = global.systemParameter.bUseChiefTest;
                Cb_EnableChiefAxisTest2.IsChecked = global.systemParameter.bUseChiefTest2;
                // 风速测试
                Cb_WindCom.Text = global.systemParameter.WindCom;
                Cb_WindCom2.Text = global.systemParameter.WindCom2;
                Cb_EnableWindTest.IsChecked = global.systemParameter.bUseWind;
                Cb_EnableWindTest2.IsChecked = global.systemParameter.bUseWind2;

                Tb_MesDataCollectionInterval.Text = global.systemParameter.mesDataCollectionInterval.ToString();
            }));
            UpdateBasicMarkStylefun();
        }

        /// <summary>
        /// 初始化权限设定
        /// </summary>
        private void InitTabPermission()
        {
            isInitTabPermission = true;
            this.Dispatcher.Invoke(new Action(() =>
            {
                Cb_StartUsingFingerMode.IsChecked = global.systemParameter.StartUsingFingerMode;
                if (global.Management.Fingerprint)
                {
                    Cb_StartUsingFingerMode.Visibility = Visibility.Visible;
                }
                else
                {
                    Cb_StartUsingFingerMode.Visibility = Visibility.Hidden;
                }

            }));
        }

        /// <summary>
        /// 初始化MES设定
        /// </summary>
        private void InitMesSetting()
        {
            isInitMesSetting = true;
            //this.Dispatcher.Invoke(new Action(() =>
            //{


            //}));
        }



        /// <summary>
        /// 初始化维护程式
        /// </summary>
        private void InitMaintenance()
        {
            isInittabMaintenance = true;
            InitIoStatus();
            InitIoSet();
            InitTabAxisX();
            InitTabAxisY1();
            InitTabAxisY2();
            InitTabAxisZ();
            InitTabAxisZ2();
            InitTabAxisX2();
            InitTabAxisR();
            InitTabAxisMX();
            InitTabAxisMX2();
            InitTabAxisMY();
            InitTabAxisMZ();
            InitTabAxisMZ2();
            InitTabAxisMR();
            InitTabAxisCJ();
            InitTabAxisIX();
            InitTabAxisIY();
            InitTabAxisOX();
            InitTabAxisOY();
            InitTabAxisNG();
            InitTabAxisWX();
            InitTabAxisRF();
            InitTabAxisOP();
            InitTabOtherSettings();
            InitTabOther1();
            InitTabOtherNew();
        }
        /// <summary>
        /// 初始化切割X轴
        /// </summary>
        private void InitTabAxisX()
        {
            Cb_iAxisX.Text = global.systemParameter.iAxisX.ToString();
            if (global.systemParameter.iAxisX == -1)
                TabX1.Visibility = Visibility.Collapsed;
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Tbx_Units_X.Text = global.systemParameter.Units_X.ToString();
                    Tbx_Lspeed_X.Text = global.systemParameter.Lspeed_X.ToString();
                    Tbx_Speed_X.Text = global.systemParameter.Speed_X.ToString();
                    Tbx_ManualSpeed_X.Text = global.systemParameter.ManualSpeed_X.ToString();
                    Tbx_Accel_X.Text = global.systemParameter.Accel_X.ToString();
                    Tbx_Decel_X.Text = global.systemParameter.Decel_X.ToString();
                    Tbx_Sramp_X.Text = global.systemParameter.Sramp_X.ToString();
                    Tbx_Step_X.Text = global.systemParameter.Step_X.ToString();

                    Tbx_UnitsH_X.Text = global.systemParameter.UnitsH_X.ToString();
                    Tbx_LspeedH_X.Text = global.systemParameter.LspeedH_X.ToString();
                    Tbx_SpeedH_X.Text = global.systemParameter.SpeedH_X.ToString();
                    Tbx_AccelH_X.Text = global.systemParameter.AccelH_X.ToString();
                    Tbx_DecelH_X.Text = global.systemParameter.DecelH_X.ToString();
                    Tbx_CreepH_X.Text = global.systemParameter.CreepH_X.ToString();
                    Tbx_FsLimit_X.Text = global.systemParameter.FsLimit_X.ToString();
                    Tbx_RsLimit_X.Text = global.systemParameter.RsLimit_X.ToString();

                    Tbx_RightDiameterTestPosX.Text = global.systemParameter.RightDiameterTestPosX.ToString("f3");
                    Tbx_LeftDiameterTestPosX.Text = global.systemParameter.LeftDiameterTestPosX.ToString("f3");
                    Tbx_LeftCutterDiscardPosX.Text = global.systemParameter.LeftCutterDiscardPosX.ToString("f3");
                    Tbx_RightCutterDiscardPosX.Text = global.systemParameter.RightCutterDiscardPosX.ToString("f3");
                    Tbx_SafeLocationX.Text = global.systemParameter.SafeLocationX.ToString("f3");
                    Tbx_ChangeLocationX.Text = global.systemParameter.ChangeLocationX.ToString("f3");
                    Tbx_SafeAvoidanceX1.Text = global.systemParameter.SafeAvoidanceX.ToString("f3");
                    Tbx_ChangeFristX.Text = (float.Parse(Tb_LeftCutterGroove1X.Text) + global.systemParameter.deviationXY.X).ToString("f3");
                }));
            }
        }

        /// <summary>
        /// 初始化Y1轴
        /// </summary>
        private void InitTabAxisY1()
        {
            Cb_iAxisY1.Text = global.systemParameter.iAxisY1.ToString();
            if (global.systemParameter.iAxisY1 == -1)
                TabY1.Visibility = Visibility.Collapsed;
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Tbx_Units_Y1.Text = global.systemParameter.Units_Y1.ToString();
                    Tbx_Lspeed_Y1.Text = global.systemParameter.Lspeed_Y1.ToString();
                    Tbx_ManualSpeed_Y1.Text = global.systemParameter.ManualSpeed_Y1.ToString();
                    Tbx_Speed_Y1.Text = global.systemParameter.Speed_Y1.ToString();
                    Tbx_Accel_Y1.Text = global.systemParameter.Accel_Y1.ToString();
                    Tbx_Decel_Y1.Text = global.systemParameter.Decel_Y1.ToString();
                    Tbx_Sramp_Y1.Text = global.systemParameter.Sramp_Y1.ToString();
                    Tbx_Step_Y1.Text = global.systemParameter.Step_Y1.ToString();

                    Tbx_UnitsH_Y1.Text = global.systemParameter.UnitsH_Y1.ToString();
                    Tbx_LspeedH_Y1.Text = global.systemParameter.LspeedH_Y1.ToString();
                    Tbx_SpeedH_Y1.Text = global.systemParameter.SpeedH_Y1.ToString();
                    Tbx_AccelH_Y1.Text = global.systemParameter.AccelH_Y1.ToString();
                    Tbx_DecelH_Y1.Text = global.systemParameter.DecelH_Y1.ToString();
                    Tbx_CreepH_Y1.Text = global.systemParameter.CreepH_Y1.ToString();
                    Tbx_FsLimit_Y1.Text = global.systemParameter.FsLimit_Y1.ToString();
                    Tbx_RsLimit_Y1.Text = global.systemParameter.RsLimit_Y1.ToString();

                    Tbx_DiameterTestStartPosY1.Text = global.systemParameter.DiameterTestStartPosY1.ToString("f3");
                    Tbx_DiameterTestEndPosY1.Text = global.systemParameter.DiameterTestEndPosY1.ToString("f3");
                    Tbx_CutterDiscardPosY1.Text = global.systemParameter.CutterDiscardPosY1.ToString("f3");
                    Tbx_SafeLocationY1.Text = global.systemParameter.SafeLocationY1.ToString("f3");
                    Tbx_LeftCoverSafePos.Text = global.systemParameter.LeftCoverSafePos.ToString();
                    Tbx_LeftCuttingPosition.Text = global.systemParameter.LeftCuttingPosition.ToString("f3");

                    Tbx_MaterialPlacePosY1.Text = global.systemParameter.MaterialPlacePosY1.ToString("f3");
                    Tbx_PickUpPosY1.Text = global.systemParameter.PickUpPosY1.ToString("f3");
                    Tbx_OnLineSafePosY1.Text = global.systemParameter.OnLineSafePosY1.ToString("f3");
                    Tbx_ChangeFristY1.Text = (float.Parse(Tb_LeftCutterGroove1Y.Text) + global.systemParameter.deviationXY.Y).ToString("f3");
                    //for (int i = 0; i < Max_VirtuAxises; i++)
                    //    Cb_iAxisY1.Items.Add(i.ToString());
                    //Cb_iAxisY1.Text = global.systemParameter.iAxisY1.ToString();
                }));
            }
        }

        /// <summary>
        /// 初始化Y2轴
        /// </summary>
        private void InitTabAxisY2()
        {
            Cb_iAxisY2.Text = global.systemParameter.iAxisY2.ToString();
            if (global.systemParameter.iAxisY2 == -1)
                TabY2.Visibility = Visibility.Collapsed;
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Tbx_Units_Y2.Text = global.systemParameter.Units_Y2.ToString();
                    Tbx_Lspeed_Y2.Text = global.systemParameter.Lspeed_Y2.ToString();
                    Tbx_ManualSpeed_Y2.Text = global.systemParameter.ManualSpeed_Y2.ToString();
                    Tbx_Speed_Y2.Text = global.systemParameter.Speed_Y2.ToString();
                    Tbx_Accel_Y2.Text = global.systemParameter.Accel_Y2.ToString();
                    Tbx_Decel_Y2.Text = global.systemParameter.Decel_Y2.ToString();
                    Tbx_Sramp_Y2.Text = global.systemParameter.Sramp_Y2.ToString();
                    Tbx_Step_Y2.Text = global.systemParameter.Step_Y2.ToString();

                    Tbx_UnitsH_Y2.Text = global.systemParameter.UnitsH_Y2.ToString();
                    Tbx_LspeedH_Y2.Text = global.systemParameter.LspeedH_Y2.ToString();
                    Tbx_SpeedH_Y2.Text = global.systemParameter.SpeedH_Y2.ToString();
                    Tbx_AccelH_Y2.Text = global.systemParameter.AccelH_Y2.ToString();
                    Tbx_DecelH_Y2.Text = global.systemParameter.DecelH_Y2.ToString();
                    Tbx_CreepH_Y2.Text = global.systemParameter.CreepH_Y2.ToString();
                    Tbx_FsLimit_Y2.Text = global.systemParameter.FsLimit_Y2.ToString();
                    Tbx_RsLimit_Y2.Text = global.systemParameter.RsLimit_Y2.ToString();

                    Tbx_DiameterTestStartPosY2.Text = global.systemParameter.DiameterTestStartPosY2.ToString("f3");
                    Tbx_DiameterTestEndPosY2.Text = global.systemParameter.DiameterTestEndPosY2.ToString("f3");
                    Tbx_CutterDiscardPosY2.Text = global.systemParameter.CutterDiscardPosY2.ToString("f3");
                    Tbx_SafeLocationY2.Text = global.systemParameter.SafeLocationY2.ToString("f3");
                    Tbx_RightCoverSafePos.Text = global.systemParameter.RightCoverSafePos.ToString();
                    Tbx_RightCuttingPosition.Text = global.systemParameter.RightCuttingPosition.ToString("f3");
                    Tbx_MaterialPlacePosY2.Text = global.systemParameter.MaterialPlacePosY2.ToString("f3");
                    Tbx_PickUpPosY2.Text = global.systemParameter.PickUpPosY2.ToString("f3");
                    Tbx_OnLineSafePosY2.Text = global.systemParameter.OnLineSafePosY2.ToString("f3");
                    Tbx_ChangeFristY2.Text = (float.Parse(Tb_RightCutterGroove1Y.Text) + global.systemParameter.deviationXY2.Y).ToString("f3");
                    //for (int i = 0; i < Max_VirtuAxises; i++)
                    //    Cb_iAxisY2.Items.Add(i.ToString());
                    //Cb_iAxisY2.Text = global.systemParameter.iAxisY2.ToString();
                }));
            }
        }


        /// <summary>
        /// 初始化Z轴
        /// </summary>
        private void InitTabAxisZ()
        {
            Cb_iAxisZ.Text = global.systemParameter.iAxisZ.ToString();
            if (global.systemParameter.iAxisZ == -1)
                TabZ1.Visibility = Visibility.Collapsed;
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Tbx_Units_Z.Text = global.systemParameter.Units_Z.ToString();
                    Tbx_Lspeed_Z.Text = global.systemParameter.Lspeed_Z.ToString();
                    Tbx_ManualSpeed_Z.Text = global.systemParameter.ManualSpeed_Z.ToString();
                    Tbx_Speed_Z.Text = global.systemParameter.Speed_Z.ToString();
                    Tbx_Accel_Z.Text = global.systemParameter.Accel_Z.ToString();
                    Tbx_Decel_Z.Text = global.systemParameter.Decel_Z.ToString();
                    Tbx_Sramp_Z.Text = global.systemParameter.Sramp_Z.ToString();
                    Tbx_Step_Z.Text = global.systemParameter.Step_Z.ToString();

                    Tbx_UnitsH_Z.Text = global.systemParameter.UnitsH_Z.ToString();
                    Tbx_LspeedH_Z.Text = global.systemParameter.LspeedH_Z.ToString();
                    Tbx_SpeedH_Z.Text = global.systemParameter.SpeedH_Z.ToString();
                    Tbx_AccelH_Z.Text = global.systemParameter.AccelH_Z.ToString();
                    Tbx_DecelH_Z.Text = global.systemParameter.DecelH_Z.ToString();
                    Tbx_CreepH_Z.Text = global.systemParameter.CreepH_Z.ToString();
                    Tbx_FsLimit_Z.Text = global.systemParameter.FsLimit_Z.ToString();
                    Tbx_RsLimit_Z.Text = global.systemParameter.RsLimit_Z.ToString();

                    Tbx_DiameterTestPosZ.Text = global.systemParameter.DiameterTestPosZ.ToString("f3");
                    Tbx_GraspingNeedlePosZ.Text = global.systemParameter.GraspingNeedlePosZ.ToString("f3");
                    Tbx_CutterDiscardHeightZ.Text = global.systemParameter.CutterDiscardHeightZ.ToString("f3");
                    Tbx_BrokenNeedleTestHeightZ.Text = global.systemParameter.BrokenNeedleTestHeightZ.ToString("f3");
                    Tbx_CutterTestHeightZ.Text = global.systemParameter.CutterTestHeightZ.ToString("f3");
                    Tbx_SafeZ.Text = global.systemParameter.SafeZ.ToString();
                    SelectStandardCutterDiameterCombo(Cb_StandardCutterDiameterZ, global.systemParameter.GetNormalizedStandardCutterDiameter(1));

                    //for (int i = 0; i < Max_VirtuAxises; i++)
                    //    Cb_iAxisZ.Items.Add(i.ToString());
                    //Cb_iAxisZ.Text = global.systemParameter.iAxisZ.ToString();
                }));
            }
        }


        /// <summary>
        /// 初始化Z2轴
        /// </summary>
        private void InitTabAxisZ2()
        {
            Cb_iAxisZ2.Text = global.systemParameter.iAxisZ2.ToString();
            if (global.systemParameter.iAxisZ2 == -1)
                TabZ2.Visibility = Visibility.Collapsed;
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Tbx_Units_Z2.Text = global.systemParameter.Units_Z2.ToString();
                    Tbx_Lspeed_Z2.Text = global.systemParameter.Lspeed_Z2.ToString();
                    Tbx_ManualSpeed_Z2.Text = global.systemParameter.ManualSpeed_Z2.ToString();
                    Tbx_Speed_Z2.Text = global.systemParameter.Speed_Z2.ToString();
                    Tbx_Accel_Z2.Text = global.systemParameter.Accel_Z2.ToString();
                    Tbx_Decel_Z2.Text = global.systemParameter.Decel_Z2.ToString();
                    Tbx_Sramp_Z2.Text = global.systemParameter.Sramp_Z2.ToString();
                    Tbx_Step_Z2.Text = global.systemParameter.Step_Z2.ToString();

                    Tbx_UnitsH_Z2.Text = global.systemParameter.UnitsH_Z2.ToString();
                    Tbx_LspeedH_Z2.Text = global.systemParameter.LspeedH_Z2.ToString();
                    Tbx_SpeedH_Z2.Text = global.systemParameter.SpeedH_Z2.ToString();
                    Tbx_AccelH_Z2.Text = global.systemParameter.AccelH_Z2.ToString();
                    Tbx_DecelH_Z2.Text = global.systemParameter.DecelH_Z2.ToString();
                    Tbx_CreepH_Z2.Text = global.systemParameter.CreepH_Z2.ToString();
                    Tbx_FsLimit_Z2.Text = global.systemParameter.FsLimit_Z2.ToString();
                    Tbx_RsLimit_Z2.Text = global.systemParameter.RsLimit_Z2.ToString();

                    Tbx_DiameterTestPosZ2.Text = global.systemParameter.DiameterTestPosZ2.ToString("f3");
                    Tbx_GraspingNeedlePosZ2.Text = global.systemParameter.GraspingNeedlePosZ2.ToString("f3");
                    Tbx_CutterDiscardHeightZ2.Text = global.systemParameter.CutterDiscardHeightZ2.ToString("f3");
                    Tbx_BrokenNeedleTestHeightZ2.Text = global.systemParameter.BrokenNeedleTestHeightZ2.ToString("f3");
                    Tbx_CutterTestHeightZ2.Text = global.systemParameter.CutterTestHeightZ2.ToString("f3");
                    Tbx_SafeZ2.Text = global.systemParameter.SafeZ2.ToString();
                    SelectStandardCutterDiameterCombo(Cb_StandardCutterDiameterZ2, global.systemParameter.GetNormalizedStandardCutterDiameter(2));

                    //for (int i = 0; i < Max_VirtuAxises; i++)
                    //    Cb_iAxisZ2.Items.Add(i.ToString());
                    //Cb_iAxisZ2.Text = global.systemParameter.iAxisZ2.ToString();
                }));
            }
        }

        private void SelectStandardCutterDiameterCombo(ComboBox combo, float diameter)
        {
            if (combo == null) return;
            for (int i = 0; i < combo.Items.Count; i++)
            {
                string itemText = (combo.Items[i] as ComboBoxItem)?.Content?.ToString() ?? combo.Items[i]?.ToString();
                if (float.TryParse(itemText, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float v)
                    && Math.Abs(v - diameter) < 0.01f)
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
            if (combo.Items.Count > 2) combo.SelectedIndex = 2; // 默认 1.0
        }

        private float GetStandardCutterDiameterFromCombo(ComboBox combo, string desc, float oldVal)
        {
            string selectedText = (combo?.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? combo?.Text;
            if (!float.TryParse(selectedText, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float newVal))
            {
                return oldVal;
            }
            if (Math.Abs(newVal - oldVal) > 0.001f)
            {
                Common.Common.WriteMessage(true, ThisFile, "Btn_Ok_Click", (int)SystemErr.Err_None,
                    Lang.T("参数") + $"-->{desc}:" + oldVal.ToString("f1", System.Globalization.CultureInfo.InvariantCulture) + "->" + newVal.ToString("f1", System.Globalization.CultureInfo.InvariantCulture));
            }
            return newVal;
        }

        /// <summary>
        /// 初始化X2轴
        /// </summary>
        private void InitTabAxisX2()
        {
            Cb_iAxisX2.Text = global.systemParameter.iAxisX2.ToString();
            if (global.systemParameter.iAxisX2 == -1)
                TabX2.Visibility = Visibility.Collapsed;
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Tbx_Units_X2.Text = global.systemParameter.Units_X2.ToString();
                    Tbx_Lspeed_X2.Text = global.systemParameter.Lspeed_X2.ToString();
                    Tbx_ManualSpeed_X2.Text = global.systemParameter.ManualSpeed_X2.ToString();
                    Tbx_Speed_X2.Text = global.systemParameter.Speed_X2.ToString();
                    Tbx_Accel_X2.Text = global.systemParameter.Accel_X2.ToString();
                    Tbx_Decel_X2.Text = global.systemParameter.Decel_X2.ToString();
                    Tbx_Sramp_X2.Text = global.systemParameter.Sramp_X2.ToString();
                    Tbx_Step_X2.Text = global.systemParameter.Step_X2.ToString();

                    Tbx_UnitsH_X2.Text = global.systemParameter.UnitsH_X2.ToString();
                    Tbx_LspeedH_X2.Text = global.systemParameter.LspeedH_X2.ToString();
                    Tbx_SpeedH_X2.Text = global.systemParameter.SpeedH_X2.ToString();
                    Tbx_AccelH_X2.Text = global.systemParameter.AccelH_X2.ToString();
                    Tbx_DecelH_X2.Text = global.systemParameter.DecelH_X2.ToString();
                    Tbx_CreepH_X2.Text = global.systemParameter.CreepH_X2.ToString();
                    Tbx_FsLimit_X2.Text = global.systemParameter.FsLimit_X2.ToString();
                    Tbx_RsLimit_X2.Text = global.systemParameter.RsLimit_X2.ToString();

                    Tbx_LeftDiameterTestPosX2.Text = global.systemParameter.LeftDiameterTestPosX2.ToString("f3");
                    Tbx_RightDiameterTestPosX2.Text = global.systemParameter.RightDiameterTestPosX2.ToString("f3");
                    Tbx_SafeLocationX2.Text = global.systemParameter.SafeLocationX2.ToString("f3");
                    Tbx_ChangeLocationX2.Text = global.systemParameter.ChangeLocationX2.ToString("f3");
                    Tbx_LeftCutterDiscardPosX2.Text = global.systemParameter.LeftCutterDiscardPosX2.ToString("f3");
                    Tbx_RightCutterDiscardPosX2.Text = global.systemParameter.RightCutterDiscardPosX2.ToString("f3");
                    Tbx_SafeAvoidanceX2.Text = global.systemParameter.SafeAvoidanceX2.ToString("f3");
                    Tbx_ChangeFristX2.Text = (float.Parse(Tb_RightCutterGroove1X.Text) + global.systemParameter.deviationXY2.X).ToString("f3");


                }));
            }
        }

        /// <summary>
        /// 初始化R轴
        /// </summary>
        private void InitTabAxisR()
        {
            Cb_iAxisR.Text = global.systemParameter.iAxisR.ToString();
            if (global.systemParameter.iAxisR == -1)
                TabR.Visibility = Visibility.Collapsed;
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Tbx_Units_R.Text = global.systemParameter.Units_R.ToString();
                    Tbx_Lspeed_R.Text = global.systemParameter.Lspeed_R.ToString();
                    Tbx_ManualSpeed_R.Text = global.systemParameter.ManualSpeed_R.ToString();
                    Tbx_Speed_R.Text = global.systemParameter.Speed_R.ToString();
                    Tbx_Accel_R.Text = global.systemParameter.Accel_R.ToString();
                    Tbx_Decel_R.Text = global.systemParameter.Decel_R.ToString();
                    Tbx_Sramp_R.Text = global.systemParameter.Sramp_R.ToString();
                    Tbx_Step_R.Text = global.systemParameter.Step_R.ToString();

                    Tbx_UnitsH_R.Text = global.systemParameter.UnitsH_R.ToString();
                    Tbx_LspeedH_R.Text = global.systemParameter.LspeedH_R.ToString();
                    Tbx_SpeedH_R.Text = global.systemParameter.SpeedH_R.ToString();
                    Tbx_AccelH_R.Text = global.systemParameter.AccelH_R.ToString();
                    Tbx_DecelH_R.Text = global.systemParameter.DecelH_R.ToString();
                    Tbx_CreepH_R.Text = global.systemParameter.CreepH_R.ToString();
                    Tbx_FsLimit_R.Text = global.systemParameter.FsLimit_R.ToString();
                    Tbx_RsLimit_R.Text = global.systemParameter.RsLimit_R.ToString();

                    Tbx_SafeR.Text = global.systemParameter.SafeR.ToString();
                    Tbx_RotateSafeZ.Text = global.systemParameter.RotateSafeZ.ToString();
                    Tbx_RotateSafeXMin.Text = global.systemParameter.RotateSafeXMin.ToString();
                    Tbx_RotateSafeXMax.Text = global.systemParameter.RotateSafeXMax.ToString();
                    Tbx_CompensateR.Text = global.systemParameter.CompensateR.ToString();
                    Tbx_CompensateCCD.Text = global.systemParameter.CompensateCCD_R.ToString();


                    //for (int i = 0; i < Max_VirtuAxises; i++)
                    //    Cb_iAxisR.Items.Add(i.ToString());
                    //Cb_iAxisR.Text = global.systemParameter.iAxisR.ToString();
                }));
            }
        }

        /// <summary>
        /// 初始化MX轴
        /// </summary>
        private void InitTabAxisMX()
        {
            Cb_iAxisMX.Text = global.systemParameter.iAxisMX.ToString();
            if (global.systemParameter.iAxisMX == -1)
                TabMX.Visibility = Visibility.Collapsed;
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Tbx_Units_MX.Text = global.systemParameter.Units_MX.ToString();
                    Tbx_Lspeed_MX.Text = global.systemParameter.Lspeed_MX.ToString();
                    Tbx_ManualSpeed_MX.Text = global.systemParameter.ManualSpeed_MX.ToString();
                    Tbx_Speed_MX.Text = global.systemParameter.Speed_MX.ToString();
                    Tbx_Accel_MX.Text = global.systemParameter.Accel_MX.ToString();
                    Tbx_Decel_MX.Text = global.systemParameter.Decel_MX.ToString();
                    Tbx_Sramp_MX.Text = global.systemParameter.Sramp_MX.ToString();
                    Tbx_Step_MX.Text = global.systemParameter.Step_MX.ToString();

                    Tbx_UnitsH_MX.Text = global.systemParameter.UnitsH_MX.ToString();
                    Tbx_LspeedH_MX.Text = global.systemParameter.LspeedH_MX.ToString();
                    Tbx_SpeedH_MX.Text = global.systemParameter.SpeedH_MX.ToString();
                    Tbx_AccelH_MX.Text = global.systemParameter.AccelH_MX.ToString();
                    Tbx_DecelH_MX.Text = global.systemParameter.DecelH_MX.ToString();
                    Tbx_CreepH_MX.Text = global.systemParameter.CreepH_MX.ToString();
                    Tbx_FsLimit_MX.Text = global.systemParameter.FsLimit_MX.ToString();
                    Tbx_RsLimit_MX.Text = global.systemParameter.RsLimit_MX.ToString();

                    Tbx_WorkPos_MX.Text = global.systemParameter.WorkPos_MX.ToString();
                    Tbx_PcbInPos_MX.Text = global.systemParameter.PcbInPos_MX.ToString();
                    Tbx_PcbPutPos_MX.Text = global.systemParameter.PcbPutPos_MX.ToString();
                    Tbx_PcbTakePos_MX.Text = global.systemParameter.PcbTakePos_MX.ToString();
                    Tbx_PcbPutPos2_MX.Text = global.systemParameter.PcbPutPos2_MX.ToString();
                    Tbx_PcbTakePos2_MX.Text = global.systemParameter.PcbTakePos2_MX.ToString();
                    Tbx_WastePos_MX.Text = global.systemParameter.WastePos_MX.ToString();
                    Tbx_PcbOutPos_MX.Text = global.systemParameter.PcbOutPos_MX.ToString();
                    Tbx_PcbOutCompensate_MX.Text = global.systemParameter.PcbOutCompensate_MX.ToString();
                    Tbx_SafeRevolve_MX.Text = global.systemParameter.SafeRevolve_MX.ToString();


                }));
            }
        }

        /// <summary>
        /// 初始化MX2轴
        /// </summary>
        private void InitTabAxisMX2()
        {
            Cb_iAxisMX2.Text = global.systemParameter.iAxisMX2.ToString();
            if (global.systemParameter.iAxisMX2 == -1)
                TabMX2.Visibility = Visibility.Collapsed;
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Tbx_Units_MX2.Text = global.systemParameter.Units_MX2.ToString();
                    Tbx_Lspeed_MX2.Text = global.systemParameter.Lspeed_MX2.ToString();
                    Tbx_ManualSpeed_MX2.Text = global.systemParameter.ManualSpeed_MX2.ToString();
                    Tbx_Speed_MX2.Text = global.systemParameter.Speed_MX2.ToString();
                    Tbx_Accel_MX2.Text = global.systemParameter.Accel_MX2.ToString();
                    Tbx_Decel_MX2.Text = global.systemParameter.Decel_MX2.ToString();
                    Tbx_Sramp_MX2.Text = global.systemParameter.Sramp_MX2.ToString();
                    Tbx_Step_MX2.Text = global.systemParameter.Step_MX2.ToString();

                    Tbx_UnitsH_MX2.Text = global.systemParameter.UnitsH_MX2.ToString();
                    Tbx_LspeedH_MX2.Text = global.systemParameter.LspeedH_MX2.ToString();
                    Tbx_SpeedH_MX2.Text = global.systemParameter.SpeedH_MX2.ToString();
                    Tbx_AccelH_MX2.Text = global.systemParameter.AccelH_MX2.ToString();
                    Tbx_DecelH_MX2.Text = global.systemParameter.DecelH_MX2.ToString();
                    Tbx_CreepH_MX2.Text = global.systemParameter.CreepH_MX2.ToString();
                    Tbx_FsLimit_MX2.Text = global.systemParameter.FsLimit_MX2.ToString();
                    Tbx_RsLimit_MX2.Text = global.systemParameter.RsLimit_MX2.ToString();

                    Tbx_WorkPos_MX2.Text = global.systemParameter.WorkPos_MX2.ToString();
                    Tbx_PcbInPos_MX2.Text = global.systemParameter.PcbInPos_MX2.ToString();
                    Tbx_PcbPutPos_MX2.Text = global.systemParameter.PcbPutPos_MX2.ToString();
                    Tbx_PcbTakePos_MX2.Text = global.systemParameter.PcbTakePos_MX2.ToString();
                    Tbx_PcbPutPos2_MX2.Text = global.systemParameter.PcbPutPos2_MX2.ToString();
                    Tbx_PcbTakePos2_MX2.Text = global.systemParameter.PcbTakePos2_MX2.ToString();
                    Tbx_WastePos_MX2.Text = global.systemParameter.WastePos_MX2.ToString();
                    Tbx_PcbOutPos_MX2.Text = global.systemParameter.PcbOutPos_MX2.ToString();
                    Tbx_PcbOutCompensate_MX.Text = global.systemParameter.PcbOutCompensate_MX2.ToString();
                    Tbx_SafeRevolve_MX2.Text = global.systemParameter.SafeRevolve_MX2.ToString();


                }));
            }
        }
        /// <summary>
        /// 初始化MY轴
        /// </summary>
        private void InitTabAxisMY()
        {
            Cb_iAxisMY.Text = global.systemParameter.iAxisMY.ToString();
            if (global.systemParameter.iAxisMY == -1)
                TabMY.Visibility = Visibility.Collapsed;
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Tbx_Units_MY.Text = global.systemParameter.Units_MY.ToString();
                    Tbx_Lspeed_MY.Text = global.systemParameter.Lspeed_MY.ToString();
                    Tbx_ManualSpeed_MY.Text = global.systemParameter.ManualSpeed_MY.ToString();
                    Tbx_Speed_MY.Text = global.systemParameter.Speed_MY.ToString();
                    Tbx_Accel_MY.Text = global.systemParameter.Accel_MY.ToString();
                    Tbx_Decel_MY.Text = global.systemParameter.Decel_MY.ToString();
                    Tbx_Sramp_MY.Text = global.systemParameter.Sramp_MY.ToString();
                    Tbx_Step_MY.Text = global.systemParameter.Step_MY.ToString();

                    Tbx_UnitsH_MY.Text = global.systemParameter.UnitsH_MY.ToString();
                    Tbx_LspeedH_MY.Text = global.systemParameter.LspeedH_MY.ToString();
                    Tbx_SpeedH_MY.Text = global.systemParameter.SpeedH_MY.ToString();
                    Tbx_AccelH_MY.Text = global.systemParameter.AccelH_MY.ToString();
                    Tbx_DecelH_MY.Text = global.systemParameter.DecelH_MY.ToString();
                    Tbx_CreepH_MY.Text = global.systemParameter.CreepH_MY.ToString();
                    Tbx_FsLimit_MY.Text = global.systemParameter.FsLimit_MY.ToString();
                    Tbx_RsLimit_MY.Text = global.systemParameter.RsLimit_MY.ToString();

                    Tbx_WorkPos_MY.Text = global.systemParameter.WorkPos_MY.ToString();
                    Tbx_PcbInPos_MY.Text = global.systemParameter.PcbInPos_MY.ToString();
                    Tbx_PcbPutPos_MY.Text = global.systemParameter.PcbPutPos_MY.ToString();
                    Tbx_PcbTakePos_MY.Text = global.systemParameter.PcbTakePos_MY.ToString();
                    Tbx_PcbPutPos2_MY.Text = global.systemParameter.PcbPutPos2_MY.ToString();
                    Tbx_PcbTakePos2_MY.Text = global.systemParameter.PcbTakePos2_MY.ToString();
                    Tbx_WastePos_MY.Text = global.systemParameter.WastePos_MY.ToString();
                    Tbx_PcbOutPos_MY.Text = global.systemParameter.PcbOutPos_MY.ToString();
                    Tbx_PcbOutCompensate_MY.Text = global.systemParameter.PcbOutCompensate_MY.ToString();
                    Tbx_SafeRevolve_MY.Text = global.systemParameter.SafeRevolve_MY.ToString();

                    //for (int i = 0; i < Max_VirtuAxises; i++)
                    //    Cb_iAxisMY.Items.Add(i.ToString());
                    //Cb_iAxisMY.Text = global.systemParameter.iAxisMY.ToString();
                }));
            }
        }

        /// <summary>
        /// 初始化MZ轴
        /// </summary>
        private void InitTabAxisMZ()
        {
            Cb_iAxisMZ.Text = global.systemParameter.iAxisMZ.ToString();
            if (global.systemParameter.iAxisMZ == -1)
                TabMZ.Visibility = Visibility.Collapsed;
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Tbx_Units_MZ.Text = global.systemParameter.Units_MZ.ToString();
                    Tbx_Lspeed_MZ.Text = global.systemParameter.Lspeed_MZ.ToString();
                    Tbx_ManualSpeed_MZ.Text = global.systemParameter.ManualSpeed_MZ.ToString();
                    Tbx_Speed_MZ.Text = global.systemParameter.Speed_MZ.ToString();
                    Tbx_Accel_MZ.Text = global.systemParameter.Accel_MZ.ToString();
                    Tbx_Decel_MZ.Text = global.systemParameter.Decel_MZ.ToString();
                    Tbx_Sramp_MZ.Text = global.systemParameter.Sramp_MZ.ToString();
                    Tbx_Step_MZ.Text = global.systemParameter.Step_MZ.ToString();

                    Tbx_UnitsH_MZ.Text = global.systemParameter.UnitsH_MZ.ToString();
                    Tbx_LspeedH_MZ.Text = global.systemParameter.LspeedH_MZ.ToString();
                    Tbx_SpeedH_MZ.Text = global.systemParameter.SpeedH_MZ.ToString();
                    Tbx_AccelH_MZ.Text = global.systemParameter.AccelH_MZ.ToString();
                    Tbx_DecelH_MZ.Text = global.systemParameter.DecelH_MZ.ToString();
                    Tbx_CreepH_MZ.Text = global.systemParameter.CreepH_MZ.ToString();
                    Tbx_FsLimit_MZ.Text = global.systemParameter.FsLimit_MZ.ToString();
                    Tbx_RsLimit_MZ.Text = global.systemParameter.RsLimit_MZ.ToString();

                    Tbx_WorkPos_MZ.Text = global.systemParameter.WorkPos_MZ.ToString();
                    Tbx_PcbInPos_MZ.Text = global.systemParameter.PcbInPos_MZ.ToString();
                    Tbx_PcbPutPos_MZ.Text = global.systemParameter.PcbPutPos_MZ.ToString();
                    Tbx_PcbTakePos_MZ.Text = global.systemParameter.PcbTakePos_MZ.ToString();
                    Tbx_PcbOutLiftingHeight_MZ.Text = global.systemParameter.PcbOutLiftingHeight_MZ.ToString();
                    Tbx_PcbDownDecPos_MZ.Text = global.systemParameter.PcbDownDecPos_MZ.ToString();
                    Tbx_PcbUpDecPos_MZ.Text = global.systemParameter.PcbUpDecPos_MZ.ToString();
                    Tbx_PcbPutDecPos_MZ.Text = global.systemParameter.PcbPutDecPos_MZ.ToString();
                    Tbx_PcbTakeDecPos_MZ.Text = global.systemParameter.PcbTakeDecPos_MZ.ToString();
                    Tbx_SlowSpeed_MZ.Text = global.systemParameter.PcbDecSpeed_MZ.ToString();

                }));
            }
        }

        /// <summary>
        /// 初始化MZ2轴
        /// </summary>
        private void InitTabAxisMZ2()
        {
            Cb_iAxisMZ2.Text = global.systemParameter.iAxisMZ2.ToString();
            if (global.systemParameter.iAxisMZ2 == -1)
                TabMZ2.Visibility = Visibility.Collapsed;
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Tbx_Units_MZ2.Text = global.systemParameter.Units_MZ2.ToString();
                    Tbx_Lspeed_MZ2.Text = global.systemParameter.Lspeed_MZ2.ToString();
                    Tbx_ManualSpeed_MZ2.Text = global.systemParameter.ManualSpeed_MZ2.ToString();
                    Tbx_Speed_MZ2.Text = global.systemParameter.Speed_MZ2.ToString();
                    Tbx_Accel_MZ2.Text = global.systemParameter.Accel_MZ2.ToString();
                    Tbx_Decel_MZ2.Text = global.systemParameter.Decel_MZ2.ToString();
                    Tbx_Sramp_MZ2.Text = global.systemParameter.Sramp_MZ2.ToString();
                    Tbx_Step_MZ2.Text = global.systemParameter.Step_MZ2.ToString();

                    Tbx_UnitsH_MZ2.Text = global.systemParameter.UnitsH_MZ2.ToString();
                    Tbx_LspeedH_MZ2.Text = global.systemParameter.LspeedH_MZ2.ToString();
                    Tbx_SpeedH_MZ2.Text = global.systemParameter.SpeedH_MZ2.ToString();
                    Tbx_AccelH_MZ2.Text = global.systemParameter.AccelH_MZ2.ToString();
                    Tbx_DecelH_MZ2.Text = global.systemParameter.DecelH_MZ2.ToString();
                    Tbx_CreepH_MZ2.Text = global.systemParameter.CreepH_MZ2.ToString();
                    Tbx_FsLimit_MZ2.Text = global.systemParameter.FsLimit_MZ2.ToString();
                    Tbx_RsLimit_MZ2.Text = global.systemParameter.RsLimit_MZ2.ToString();

                    //Tbx_WorkPos_MZ2.Text = global.systemParameter.WorkPos_MZ2.ToString();
                    //Tbx_PcbInPos_MZ2.Text = global.systemParameter.PcbInPos_MZ2.ToString();
                    //Tbx_PcbPutPos_MZ2.Text = global.systemParameter.PcbPutPos_MZ2.ToString();
                    //Tbx_PcbTakePos_MZ2.Text = global.systemParameter.PcbTakePos_MZ2.ToString();
                    //Tbx_PcbOutLiftingHeight_MZ2.Text = global.systemParameter.PcbOutLiftingHeight_MZ2.ToString();
                    //Tbx_PcbDownDecPos_MZ2.Text = global.systemParameter.PcbDownDecPos_MZ2.ToString();
                    //Tbx_PcbUpDecPos_MZ2.Text = global.systemParameter.PcbUpDecPos_MZ2.ToString();
                    //Tbx_PcbPutDecPos_MZ.Text = global.systemParameter.PcbPutDecPos_MZ2.ToString();
                    //Tbx_PcbTakeDecPos_MZ.Text = global.systemParameter.PcbTakeDecPos_MZ2.ToString();

                }));
            }
        }
        /// <summary>
        /// 初始化MR轴
        /// </summary>
        private void InitTabAxisMR()
        {
            Cb_iAxisMR.Text = global.systemParameter.iAxisMR.ToString();
            if (global.systemParameter.iAxisMR == -1)
                TabMR.Visibility = Visibility.Collapsed;
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Tbx_Units_MR.Text = global.systemParameter.Units_MR.ToString();
                    Tbx_Lspeed_MR.Text = global.systemParameter.Lspeed_MR.ToString();
                    Tbx_ManualSpeed_MR.Text = global.systemParameter.ManualSpeed_MR.ToString();
                    Tbx_Speed_MR.Text = global.systemParameter.Speed_MR.ToString();
                    Tbx_Accel_MR.Text = global.systemParameter.Accel_MR.ToString();
                    Tbx_Decel_MR.Text = global.systemParameter.Decel_MR.ToString();
                    Tbx_Sramp_MR.Text = global.systemParameter.Sramp_MR.ToString();
                    Tbx_Step_MR.Text = global.systemParameter.Step_MR.ToString();

                    Tbx_UnitsH_MR.Text = global.systemParameter.UnitsH_MR.ToString();
                    Tbx_LspeedH_MR.Text = global.systemParameter.LspeedH_MR.ToString();
                    Tbx_SpeedH_MR.Text = global.systemParameter.SpeedH_MR.ToString();
                    Tbx_AccelH_MR.Text = global.systemParameter.AccelH_MR.ToString();
                    Tbx_DecelH_MR.Text = global.systemParameter.DecelH_MR.ToString();
                    Tbx_CreepH_MR.Text = global.systemParameter.CreepH_MR.ToString();
                    Tbx_FsLimit_MR.Text = global.systemParameter.FsLimit_MR.ToString();
                    Tbx_RsLimit_MR.Text = global.systemParameter.RsLimit_MR.ToString();

                    Tbx_WorkPos_MR.Text = global.systemParameter.WorkPos_MR.ToString();
                    Tbx_PcbInPos_MR.Text = global.systemParameter.PcbInPos_MR.ToString();
                    Tbx_PcbPutPos_MR.Text = global.systemParameter.PcbPutPos_MR.ToString();
                    Tbx_PcbTakePos_MR.Text = global.systemParameter.PcbTakePos_MR.ToString();
                    Tbx_PcbPutPos2_MR.Text = global.systemParameter.PcbPutPos2_MR.ToString();
                    Tbx_PcbTakePos2_MR.Text = global.systemParameter.PcbTakePos2_MR.ToString();
                    Tbx_WastePos_MR.Text = global.systemParameter.WastePos_MR.ToString();
                    Tbx_PcbOutPos_MR.Text = global.systemParameter.PcbOutPos_MR.ToString();
                    Tbx_SafeLimitPos_MR.Text = global.systemParameter.SafeLimitPos_MR.ToString();

                    //for (int i = 0; i < Max_VirtuAxises; i++)
                    //    Cb_iAxisMR.Items.Add(i.ToString());
                    //Cb_iAxisMR.Text = global.systemParameter.iAxisMR.ToString();
                }));
            }
        }

        /// <summary>
        /// 初始化CJ轴
        /// </summary>
        private void InitTabAxisCJ()
        {
            Cb_iAxisCJ.Text = global.systemParameter.iAxisCJ.ToString();
            if (global.systemParameter.iAxisCJ == -1)
                TabCJ.Visibility = Visibility.Collapsed;
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Tbx_Units_CJ.Text = global.systemParameter.Units_CJ.ToString();
                    Tbx_Lspeed_CJ.Text = global.systemParameter.Lspeed_WCJ.ToString();
                    Tbx_ManualSpeed_CJ.Text = global.systemParameter.ManualSpeed_CJ.ToString();
                    Tbx_Speed_CJ.Text = global.systemParameter.Speed_CJ.ToString();
                    Tbx_Accel_CJ.Text = global.systemParameter.Accel_CJ.ToString();
                    Tbx_Decel_CJ.Text = global.systemParameter.Decel_CJ.ToString();
                    Tbx_Sramp_CJ.Text = global.systemParameter.Sramp_CJ.ToString();
                    Tbx_Step_CJ.Text = global.systemParameter.Step_CJ.ToString();

                    Tbx_UnitsH_CJ.Text = global.systemParameter.UnitsH_CJ.ToString();
                    Tbx_LspeedH_CJ.Text = global.systemParameter.LspeedH_CJ.ToString();
                    Tbx_SpeedH_CJ.Text = global.systemParameter.SpeedH_CJ.ToString();
                    Tbx_AccelH_CJ.Text = global.systemParameter.AccelH_CJ.ToString();
                    Tbx_DecelH_CJ.Text = global.systemParameter.DecelH_CJ.ToString();
                    Tbx_CreepH_CJ.Text = global.systemParameter.CreepH_CJ.ToString();
                    Tbx_FsLimit_CJ.Text = global.systemParameter.FsLimit_CJ.ToString();
                    Tbx_RsLimit_CJ.Text = global.systemParameter.RsLimit_CJ.ToString();

                    Tbx_WorkPos_CJ.Text = global.systemParameter.WorkPos_CJ.ToString();
                    Tbx_PcbInPos_CJ.Text = global.systemParameter.PcbInPos_CJ.ToString();
                    Tbx_PcbPutPos_CJ.Text = global.systemParameter.PcbPutPos_CJ.ToString();
                    Tbx_PcbTakePos_CJ.Text = global.systemParameter.PcbTakePos_CJ.ToString();
                    Tbx_PcbPutPos2_CJ.Text = global.systemParameter.PcbPutPos2_CJ.ToString();
                    Tbx_PcbTakePos2_CJ.Text = global.systemParameter.PcbTakePos2_CJ.ToString();
                    Tbx_WastePos_CJ.Text = global.systemParameter.WastePos_CJ.ToString();
                    Tbx_PcbOutPos_CJ.Text = global.systemParameter.PcbOutPos_CJ.ToString();
                    Tbx_SafeLimitPos_CJ.Text = global.systemParameter.SafeLimitPos_CJ.ToString();

                    //for (int i = 0; i < Max_VirtuAxises; i++)
                    //    Cb_iAxisCJ.Items.Add(i.ToString());
                    //Cb_iAxisCJ.Text = global.systemParameter.iAxisCJ.ToString();
                }));
            }
        }


        /// <summary>
        /// 初始化IY轴
        /// </summary>
        private void InitTabAxisIY()
        {
            Cb_iAxisIY.Text = global.systemParameter.iAxisIY.ToString();
            if (global.systemParameter.iAxisIY == -1)
                TabIY.Visibility = Visibility.Collapsed;
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Tbx_Units_IY.Text = global.systemParameter.Units_IY.ToString();
                    Tbx_Lspeed_IY.Text = global.systemParameter.Lspeed_IY.ToString();
                    Tbx_ManualSpeed_IY.Text = global.systemParameter.ManualSpeed_IY.ToString();
                    Tbx_Speed_IY.Text = global.systemParameter.Speed_IY.ToString();
                    Tbx_Accel_IY.Text = global.systemParameter.Accel_IY.ToString();
                    Tbx_Decel_IY.Text = global.systemParameter.Decel_IY.ToString();
                    Tbx_Sramp_IY.Text = global.systemParameter.Sramp_IY.ToString();
                    Tbx_Step_IY.Text = global.systemParameter.Step_IY.ToString();

                    Tbx_UnitsH_IY.Text = global.systemParameter.UnitsH_IY.ToString();
                    Tbx_LspeedH_IY.Text = global.systemParameter.LspeedH_IY.ToString();
                    Tbx_SpeedH_IY.Text = global.systemParameter.SpeedH_IY.ToString();
                    Tbx_AccelH_IY.Text = global.systemParameter.AccelH_IY.ToString();
                    Tbx_DecelH_IY.Text = global.systemParameter.DecelH_IY.ToString();
                    Tbx_CreepH_IY.Text = global.systemParameter.CreepH_IY.ToString();
                    Tbx_FsLimit_IY.Text = global.systemParameter.FsLimit_IY.ToString();
                    Tbx_RsLimit_IY.Text = global.systemParameter.RsLimit_IY.ToString();

                    Tbx_WorkPos_IY.Text = global.systemParameter.WorkPos_IY.ToString();
                    Tbx_PcbClampPos_IY.Text = global.systemParameter.PcbClampPos_IY.ToString();
                    Tbx_HomeOffset_IY.Text = global.systemParameter.HomeOffset_IY.ToString();
                    Tbx_PCBWidth.Text = global.systemParameter.PCBWidth.ToString();

                }));
            }
        }

        /// <summary>
        /// 初始化IX轴
        /// </summary>
        private void InitTabAxisIX()
        {
            Cb_iAxisIX.Text = global.systemParameter.iAxisIX.ToString();
            if (global.systemParameter.iAxisIX == -1)
                TabIX.Visibility = Visibility.Collapsed;
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Tbx_Units_IX.Text = global.systemParameter.Units_IX.ToString();
                    Tbx_Lspeed_IX.Text = global.systemParameter.Lspeed_IX.ToString();
                    Tbx_ManualSpeed_IX.Text = global.systemParameter.ManualSpeed_IX.ToString();
                    Tbx_Speed_IX.Text = global.systemParameter.Speed_IX.ToString();
                    Tbx_Accel_IX.Text = global.systemParameter.Accel_IX.ToString();
                    Tbx_Decel_IX.Text = global.systemParameter.Decel_IX.ToString();
                    Tbx_Sramp_IX.Text = global.systemParameter.Sramp_IX.ToString();
                    Tbx_Step_IX.Text = global.systemParameter.Step_IX.ToString();

                    Tbx_UnitsH_IX.Text = global.systemParameter.UnitsH_IX.ToString();
                    Tbx_LspeedH_IX.Text = global.systemParameter.LspeedH_IX.ToString();
                    Tbx_SpeedH_IX.Text = global.systemParameter.SpeedH_IX.ToString();
                    Tbx_AccelH_IX.Text = global.systemParameter.AccelH_IX.ToString();
                    Tbx_DecelH_IX.Text = global.systemParameter.DecelH_IX.ToString();
                    Tbx_CreepH_IX.Text = global.systemParameter.CreepH_IX.ToString();
                    Tbx_FsLimit_IX.Text = global.systemParameter.FsLimit_IX.ToString();
                    Tbx_RsLimit_IX.Text = global.systemParameter.RsLimit_IX.ToString();

                    Tbx_TransportLength_IX.Text = global.systemParameter.TransportLength_IX.ToString();
                    Tbx_TransportInterval_IX.Text = global.systemParameter.TransportInterval_IX.ToString();
                    Tbx_WorkPos_IX.Text = global.systemParameter.WorkPos_IX.ToString();
                    Tbx_WorkPos2_IX.Text = global.systemParameter.WorkPos2_IX.ToString();
                    Tbx_WorkPos3_IX.Text = global.systemParameter.WorkPos3_IX.ToString();
                    Tbx_TransportSpeed_IX.Text = global.systemParameter.TransportSpeed_IX.ToString();
                    Tbx_DoubleSubstrate_IX.Text = global.systemParameter.DoubleSubstrate_IX.ToString();
                    Tbx_BackEnable_IX.Text = global.systemParameter.BackEnable_IX.ToString();
                    //Tbx_OutFirst_IX.Text = global.systemParameter.OutFirst_IX.ToString();
                  

                    Tbx_TimeOut_IX.Text = global.systemParameter.TimeOut_IX.ToString();
                    Cb_Discharge_Pulling_Enable.IsChecked = global.systemParameter.Discharge_Pulling_Enable;
                    Cb_Discharge_Track_Enable.IsChecked = global.systemParameter.Discharge_Track_Enable;
                    Cb_NG_Pull_Enable.IsChecked = global.systemParameter.NG_Pull_Enable;
                    Cb_NG_X_Enable.IsChecked = global.systemParameter.NG_X_Enable;
                    Cb_Waste_Pull_Enable.IsChecked = global.systemParameter.Waste_Pull_Enable;
                }));
            }
        }


        /// <summary>
        /// 初始化OX轴
        /// </summary>
        private void InitTabAxisOX()
        {
            Cb_iAxisOX.Text = global.systemParameter.iAxisOX.ToString();
            if (global.systemParameter.iAxisOX == -1)
                TabOX.Visibility = Visibility.Collapsed;
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Tbx_Units_OX.Text = global.systemParameter.Units_OX.ToString();
                    Tbx_Lspeed_OX.Text = global.systemParameter.Lspeed_OX.ToString();
                    Tbx_ManualSpeed_OX.Text = global.systemParameter.ManualSpeed_OX.ToString();
                    Tbx_Speed_OX.Text = global.systemParameter.Speed_OX.ToString();
                    Tbx_Accel_OX.Text = global.systemParameter.Accel_OX.ToString();
                    Tbx_Decel_OX.Text = global.systemParameter.Decel_OX.ToString();
                    Tbx_Sramp_OX.Text = global.systemParameter.Sramp_OX.ToString();
                    Tbx_Step_OX.Text = global.systemParameter.Step_OX.ToString();

                    Tbx_UnitsH_OX.Text = global.systemParameter.UnitsH_OX.ToString();
                    Tbx_LspeedH_OX.Text = global.systemParameter.LspeedH_OX.ToString();
                    Tbx_SpeedH_OX.Text = global.systemParameter.SpeedH_OX.ToString();
                    Tbx_AccelH_OX.Text = global.systemParameter.AccelH_OX.ToString();
                    Tbx_DecelH_OX.Text = global.systemParameter.DecelH_OX.ToString();
                    Tbx_CreepH_OX.Text = global.systemParameter.CreepH_OX.ToString();
                    Tbx_FsLimit_OX.Text = global.systemParameter.FsLimit_OX.ToString();
                    Tbx_RsLimit_OX.Text = global.systemParameter.RsLimit_OX.ToString();

                    Tbx_TransportLength_OX.Text = global.systemParameter.TransportLength_OX.ToString();
                    Tbx_TransportInterval_OX.Text = global.systemParameter.TransportInterval_OX.ToString();
                    Tbx_TransportSpeed_OX.Text = global.systemParameter.TransportSpeed_OX.ToString();
                    Tbx_BackSlowSpeed_OX.Text = "0";
                    Tbx_DoubleSubstrate_OX.Text = "0";
                    Tbx_BackEnable_OX.Text = "0";
                    Tbx_TimeOut_OX.Text = global.systemParameter.TimeOut_OX.ToString();
                    //for (int i = 0; i < Max_VirtuAxises; i++)
                    //    Cb_iAxisOX.Items.Add(i.ToString());
                    //Cb_iAxisOX.Text = global.systemParameter.iAxisOX.ToString();
                }));
            }
        }

        /// <summary>
        /// 初始化OY轴
        /// </summary>
        private void InitTabAxisOY()
        {
            Cb_iAxisOY.Text = global.systemParameter.iAxisOY.ToString();
            if (global.systemParameter.iAxisOY == -1)
                TabOY.Visibility = Visibility.Collapsed;
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Tbx_Units_OY.Text = global.systemParameter.Units_OY.ToString();
                    Tbx_Lspeed_OY.Text = global.systemParameter.Lspeed_OY.ToString();
                    Tbx_ManualSpeed_OY.Text = global.systemParameter.ManualSpeed_OY.ToString();
                    Tbx_Speed_OY.Text = global.systemParameter.Speed_OY.ToString();
                    Tbx_Accel_OY.Text = global.systemParameter.Accel_OY.ToString();
                    Tbx_Decel_OY.Text = global.systemParameter.Decel_OY.ToString();
                    Tbx_Sramp_OY.Text = global.systemParameter.Sramp_OY.ToString();
                    Tbx_Step_OY.Text = global.systemParameter.Step_OY.ToString();

                    Tbx_UnitsH_OY.Text = global.systemParameter.UnitsH_OY.ToString();
                    Tbx_LspeedH_OY.Text = global.systemParameter.LspeedH_OY.ToString();
                    Tbx_SpeedH_OY.Text = global.systemParameter.SpeedH_OY.ToString();
                    Tbx_AccelH_OY.Text = global.systemParameter.AccelH_OY.ToString();
                    Tbx_DecelH_OY.Text = global.systemParameter.DecelH_OY.ToString();
                    Tbx_CreepH_OY.Text = global.systemParameter.CreepH_OY.ToString();
                    Tbx_FsLimit_OY.Text = global.systemParameter.FsLimit_OY.ToString();
                    Tbx_RsLimit_OY.Text = global.systemParameter.RsLimit_OY.ToString();

                    Tbx_WorkPos_OY.Text = global.systemParameter.WorkPos_OY.ToString();
                    Tbx_PcbClampPos_OY.Text = global.systemParameter.PcbClampPos_OY.ToString();
                    Tbx_HomeOffset_OY.Text = global.systemParameter.HomeOffset_OY.ToString();
                    Tbx_OutPCBWidth.Text = global.systemParameter.OutPCBWidth.ToString();

                    //for (int i = 0; i < Max_VirtuAxises; i++)
                    //    Cb_iAxisOY.Items.Add(i.ToString());
                    //Cb_iAxisOY.Text = global.systemParameter.iAxisOY.ToString();
                }));
            }
        }


        /// <summary>
        /// 初始化OX轴
        /// </summary>
        private void InitTabAxisNG()
        {
            Cb_iAxisNG.Text = global.systemParameter.iAxisNG.ToString();
            if (global.systemParameter.iAxisNG == -1)
                TabNG.Visibility = Visibility.Collapsed;
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Tbx_Units_NG.Text = global.systemParameter.Units_NG.ToString();
                    Tbx_Lspeed_NG.Text = global.systemParameter.Lspeed_NG.ToString();
                    Tbx_ManualSpeed_NG.Text = global.systemParameter.ManualSpeed_NG.ToString();
                    Tbx_Speed_NG.Text = global.systemParameter.Speed_NG.ToString();
                    Tbx_Accel_NG.Text = global.systemParameter.Accel_NG.ToString();
                    Tbx_Decel_NG.Text = global.systemParameter.Decel_NG.ToString();
                    Tbx_Sramp_NG.Text = global.systemParameter.Sramp_NG.ToString();
                    Tbx_Step_NG.Text = global.systemParameter.Step_NG.ToString();

                    Tbx_UnitsH_NG.Text = global.systemParameter.UnitsH_NG.ToString();
                    Tbx_LspeedH_NG.Text = global.systemParameter.LspeedH_NG.ToString();
                    Tbx_SpeedH_NG.Text = global.systemParameter.SpeedH_NG.ToString();
                    Tbx_AccelH_NG.Text = global.systemParameter.AccelH_NG.ToString();
                    Tbx_DecelH_NG.Text = global.systemParameter.DecelH_NG.ToString();
                    Tbx_CreepH_NG.Text = global.systemParameter.CreepH_NG.ToString();
                    Tbx_FsLimit_NG.Text = global.systemParameter.FsLimit_NG.ToString();
                    Tbx_RsLimit_NG.Text = global.systemParameter.RsLimit_NG.ToString();

                }));
            }
        }

        /// <summary>
        /// 初始化WX轴
        /// </summary>
        private void InitTabAxisWX()
        {
            Cb_iAxisWX.Text = global.systemParameter.iAxisWX.ToString();
            if (global.systemParameter.iAxisWX == -1)
                TabWX.Visibility = Visibility.Collapsed;
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Tbx_Units_WX.Text = global.systemParameter.Units_WX.ToString();
                    Tbx_Lspeed_WX.Text = global.systemParameter.Lspeed_WX.ToString();
                    Tbx_ManualSpeed_WX.Text = global.systemParameter.ManualSpeed_WX.ToString();
                    Tbx_Speed_WX.Text = global.systemParameter.Speed_WX.ToString();
                    Tbx_Accel_WX.Text = global.systemParameter.Accel_WX.ToString();
                    Tbx_Decel_WX.Text = global.systemParameter.Decel_WX.ToString();
                    Tbx_Sramp_WX.Text = global.systemParameter.Sramp_WX.ToString();
                    Tbx_Step_WX.Text = global.systemParameter.Step_WX.ToString();

                    Tbx_UnitsH_WX.Text = global.systemParameter.UnitsH_WX.ToString();
                    Tbx_LspeedH_WX.Text = global.systemParameter.LspeedH_WX.ToString();
                    Tbx_SpeedH_WX.Text = global.systemParameter.SpeedH_WX.ToString();
                    Tbx_AccelH_WX.Text = global.systemParameter.AccelH_WX.ToString();
                    Tbx_DecelH_WX.Text = global.systemParameter.DecelH_WX.ToString();
                    Tbx_CreepH_WX.Text = global.systemParameter.CreepH_WX.ToString();
                    Tbx_FsLimit_WX.Text = global.systemParameter.FsLimit_WX.ToString();
                    Tbx_RsLimit_WX.Text = global.systemParameter.RsLimit_WX.ToString();

                    Tbx_TransportLength_WX.Text = global.systemParameter.WXTransportLengt.ToString();
                    Tbx_TransportInterval_WX.Text = global.systemParameter.WXTransportInterval.ToString();
                }));
            }
        }

        /// <summary>
        /// 初始化RF轴
        /// </summary>
        private void InitTabAxisRF()
        {
            Cb_iAxisRF.Text = global.systemParameter.iAxisRF.ToString();
            if (global.systemParameter.iAxisRF == -1)
                TabRF.Visibility = Visibility.Collapsed;
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Tbx_Units_RF.Text = global.systemParameter.Units_RF.ToString();
                    Tbx_Lspeed_RF.Text = global.systemParameter.Lspeed_RF.ToString();
                    Tbx_ManualSpeed_RF.Text = global.systemParameter.ManualSpeed_RF.ToString();
                    Tbx_Speed_RF.Text = global.systemParameter.Speed_RF.ToString();
                    Tbx_Accel_RF.Text = global.systemParameter.Accel_RF.ToString();
                    Tbx_Decel_RF.Text = global.systemParameter.Decel_RF.ToString();
                    Tbx_Sramp_RF.Text = global.systemParameter.Sramp_RF.ToString();
                    Tbx_Step_RF.Text = global.systemParameter.Step_RF.ToString();

                    Tbx_UnitsH_RF.Text = global.systemParameter.UnitsH_RF.ToString();
                    Tbx_LspeedH_RF.Text = global.systemParameter.LspeedH_RF.ToString();
                    Tbx_SpeedH_RF.Text = global.systemParameter.SpeedH_RF.ToString();
                    Tbx_AccelH_RF.Text = global.systemParameter.AccelH_RF.ToString();
                    Tbx_DecelH_RF.Text = global.systemParameter.DecelH_RF.ToString();
                    Tbx_CreepH_RF.Text = global.systemParameter.CreepH_RF.ToString();
                    Tbx_FsLimit_RF.Text = global.systemParameter.FsLimit_RF.ToString();
                    Tbx_RsLimit_RF.Text = global.systemParameter.RsLimit_RF.ToString();

                    Tbx_TransportLength_RF.Text = global.systemParameter.RFTransportLengt.ToString();
                    Tbx_TransportInterval_RF.Text = global.systemParameter.RFTransportInterval.ToString();
                }));
            }
        }

        /// <summary>
        /// 初始化OP轴
        /// </summary>
        private void InitTabAxisOP()
        {
            Cb_iAxisOP.Text = global.systemParameter.iAxisOP.ToString();
            if (global.systemParameter.iAxisOP == -1)
                TabOP.Visibility = Visibility.Collapsed;
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Tbx_Units_OP.Text = global.systemParameter.Units_OP.ToString();
                    Tbx_Lspeed_OP.Text = global.systemParameter.Lspeed_OP.ToString();
                    Tbx_ManualSpeed_OP.Text = global.systemParameter.ManualSpeed_OP.ToString();
                    Tbx_Speed_OP.Text = global.systemParameter.Speed_OP.ToString();
                    Tbx_Accel_OP.Text = global.systemParameter.Accel_OP.ToString();
                    Tbx_Decel_OP.Text = global.systemParameter.Decel_OP.ToString();
                    Tbx_Sramp_OP.Text = global.systemParameter.Sramp_OP.ToString();
                    Tbx_Step_OP.Text = global.systemParameter.Step_OP.ToString();

                    Tbx_UnitsH_OP.Text = global.systemParameter.UnitsH_OP.ToString();
                    Tbx_LspeedH_OP.Text = global.systemParameter.LspeedH_OP.ToString();
                    Tbx_SpeedH_OP.Text = global.systemParameter.SpeedH_OP.ToString();
                    Tbx_AccelH_OP.Text = global.systemParameter.AccelH_OP.ToString();
                    Tbx_DecelH_OP.Text = global.systemParameter.DecelH_OP.ToString();
                    Tbx_CreepH_OP.Text = global.systemParameter.CreepH_OP.ToString();
                    Tbx_FsLimit_OP.Text = global.systemParameter.FsLimit_OP.ToString();
                    Tbx_RsLimit_OP.Text = global.systemParameter.RsLimit_OP.ToString();

                    Tbx_OutPos_OP.Text = global.systemParameter.OPOutPos.ToString();
                    Tbx_PutPos_OP.Text = global.systemParameter.OPPutPos.ToString();
                }));
            }
        }
        /// <summary>
        /// 其他设定
        /// </summary>
        private void InitTabOtherSettings()
        {
            this.Dispatcher.Invoke(new Action(() =>
            {
                Cb_PcbOutNG.IsChecked = global.systemParameter.PcbOutNG;
                Tb_SafeDoorReleaseTime.Text = global.systemParameter.SafeDoorReleaseTime.ToString();
                Tb_DustNegativeDelay.Text = global.systemParameter.DustNegativeDelay.ToString();
                Cb_PcbOutCheckClose.IsChecked = global.systemParameter.PcbOutCheckClose;
                Cb_WasteCylinderNotDown.IsChecked = global.systemParameter.WasteCylinderNotDown;
                Cb_GratingSetting.IsChecked = global.systemParameter.GratingSetting;
                Cb_PcbTaskFailAgain.IsChecked = global.systemParameter.PcbTaskFailAgain;
                Tb_DustStopDelay.Text = global.systemParameter.DustStopDelay.ToString();
                Tb_VacuumOpenTime.Text = global.systemParameter.VacuumOpenTime.ToString();
                Tb_PcbInVacuumCloseTime.Text = global.systemParameter.PcbInVacuumCloseTime.ToString();
                Tb_PcbOutVacuumCloseTime.Text = global.systemParameter.PcbOutVacuumCloseTime.ToString();
                Cb_TransferDualCylinder.IsChecked = global.systemParameter.TransferDualCylinder;
                Tb_PlatVacuumCloseTime.Text = global.systemParameter.PlatVacuumCloseTime.ToString();
                Tb_VacuumGroupQty.Text = global.systemParameter.VacuumGroupQty.ToString();
                Tb_OutVacuumGroupQty.Text = global.systemParameter.OutVacuumGroupQty.ToString();
                Cb_FeedCylinder.IsChecked = global.systemParameter.FeedCylinder;
                Cb_InMatNotUsedWasteVac.IsChecked = global.systemParameter.InMatNotUsedWasteVac;
                //Tb_PcbDecSpeed_MZ.Text = global.systemParameter.PcbDecSpeed_MZ.ToString() ;
                Cb_FeedByMauch.IsChecked = global.systemParameter.FeedByMauch;
                Cb_DischargeByMauch.IsChecked = global.systemParameter.DischargeByMauch;
                Cb_PassMode.IsChecked = global.systemParameter.PassMode;
                Cb_DownReflux.IsChecked = global.systemParameter.DownReflux;
                Cb_KeepFeed.IsChecked = global.systemParameter.KeepFeed;
            }));
        }

        /// <summary>
        /// 进出料设定
        /// </summary>
        private void InitTabOther1()
        {

            if (!global.IsOnLine)
                TabOther1Settings.Visibility = Visibility.Collapsed;
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Cb_OutFirst_IX.IsChecked = global.systemParameter.OutFirst_IX;
                    Cb_NotDropWaste.IsChecked = global.systemParameter.NotDropWaste;
                    Cb_BeltKeepRun.IsChecked = global.systemParameter.BeltKeepRun;
                    Cb_BeltConveyorStop.IsChecked = global.systemParameter.BeltConveyorStop;
                    Cb_BeltConveyorStep.IsChecked = global.systemParameter.BeltConveyorStep;
                    Cb_BeltToBelt.IsChecked = global.systemParameter.BeltToBelt;

                    Cb_ExternalFixtures.IsChecked = global.systemParameter.ExternalFixtures;
                    Cb_ExternalFixtures2.IsChecked = global.systemParameter.ExternalFixtures2;
                    Cb_InternalFixture.IsChecked = global.systemParameter.InternalFixture;
                    Cb_InternalFixture2.IsChecked = global.systemParameter.InternalFixture2;
                    CmbWasteCloseCover.SelectedIndex = (int)global.systemParameter.CoverOper;
                }));
            }
        }

        /// <summary>
        /// 进出料设定
        /// </summary>
        private void InitTabOtherNew()
        {
            if (!global.IsOnLine)
                TabOther1SettingsNew.Visibility = Visibility.Collapsed;
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    CmbWasteCloseCover2.SelectedIndex = (int)global.systemParameter.CoverOper;
                    CmbDischargeSetting.SelectedIndex = (int)global.systemParameter.DischargePriority;
                    CmbFERail.SelectedIndex = (int)global.systemParameter.FEWithTab;

                    CmbDischargeModule.SelectedIndex = (int)global.systemParameter.DischargeModule;
                    CmbNgModule.SelectedIndex = (int)global.systemParameter.NgModule;
                    CmbWasteDischargeMethod.SelectedValue = global.systemParameter.WasteDischargeMethod;
                    DeviceFlowDirection.SelectedValue = global.systemParameter.DeviceFlowType;
                    RefluxTrackFlowDirection.SelectedValue = global.systemParameter.RefluxFlowType;
                    CmbDischargeType.SelectedValue = global.systemParameter.DischargeType;
                }));
            }
        }

        #endregion
        public void InitLoginRecord()
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                string sqlstr = "SELECT * FROM LoginRecord";
                DataSet ds = DBManageHelper.SelectLogin(sqlstr);
                //DataSet ds = await DataFactory.Database().GetDataSetBySqlAsync(sqlstr);
                if (ds.Tables.Count > 0)
                {
                    DataTable dt = ds.Tables[0];
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        string datetime = dt.Rows[i]["DateTime"].ToString();
                        string info = dt.Rows[i]["Info"].ToString();
                        this.Dispatcher.Invoke(() =>
                        {
                            Lb_LoginRecord.Items.Add(datetime + "-->" + info);
                        });
                    }
                }
            }));
        }


        /// <summary>
        /// 初始化输出IO
        /// </summary>
        public void InitIoStatus()
        {
            uint iostate = 0;
            int err = 0;

            Type t = global.systemIO.Input.GetType();
            FieldInfo[] PropertyList = t.GetFields();
            foreach (FieldInfo item in PropertyList)
            {
                IOConfig value = (IOConfig)item.GetValue(global.systemIO.Input);
                if (value == null) continue;
                if (!value.enable) continue;

                if (value.type == IOType.Card) inputIO.Add(value);
                if (value.type == IOType.PLC) plcInputIO.Add(value);
            }

            Type t1 = global.systemIO.Output.GetType();
            FieldInfo[] PropertyList1 = t1.GetFields();
            foreach (FieldInfo item in PropertyList1)
            {
                iostate = 0;
                err = 0;
                IOConfig value = (IOConfig)item.GetValue(global.systemIO.Output);
                if (value == null) continue;
                if (!value.enable) continue;
                if (value.type == IOType.Card)
                {
                    global.motion.GetOutput(value.index, ref iostate, ref err);
                    value.reverse = iostate == 1;
                    outputIO.Add(value);
                }
                else if (value.type == IOType.PLC)
                {
                    global.plc.GetOutput(value.index, ref iostate, ref err);
                    value.reverse = iostate == 1;
                    plcOutputIO.Add(value);
                }
            }
        }

        public void InitIoSet()
        {
            this.Dispatcher.Invoke(new Action(() =>
            {
                InputGrid.ItemsSource = inputIO;
                OutputGrid.ItemsSource = outputIO;
                InputPLCGrid.ItemsSource = plcInputIO;
                OutputPLCGrid.ItemsSource = plcOutputIO;
            }));
        }
        public void UpdateCutterGroove()
        {
            try
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Tb_LeftCutterGroove1X.Text = global.systemParameter.BaseCutterPos[0].X.ToString("f3");
            Tb_BladeLength_0_5.Text = global.systemParameter.CutterBladeLength_0_5.ToString("f3");
            Tb_BladeLength_0_8.Text = global.systemParameter.CutterBladeLength_0_8.ToString("f3");
            Tb_BladeLength_1_0.Text = global.systemParameter.CutterBladeLength_1_0.ToString("f3");
            Tb_BladeLength_1_2.Text = global.systemParameter.CutterBladeLength_1_2.ToString("f3");
            Tb_BladeLength_1_5.Text = global.systemParameter.CutterBladeLength_1_5.ToString("f3");
            Tb_BladeLength_1_6.Text = global.systemParameter.CutterBladeLength_1_6.ToString("f3");
            Tb_BladeLength_1_8.Text = global.systemParameter.CutterBladeLength_1_8.ToString("f3");
            Tb_BladeLength_2_0.Text = global.systemParameter.CutterBladeLength_2_0.ToString("f3");
            Tb_BladeLength_2_5.Text = global.systemParameter.CutterBladeLength_2_5.ToString("f3");
                    Tb_LeftCutterGroove1Y.Text = global.systemParameter.BaseCutterPos[0].Y.ToString("f3");
                    Tb_RightCutterGroove1X.Text = global.systemParameter.BaseCutterPos[10].X.ToString("f3");
                    Tb_RightCutterGroove1Y.Text = global.systemParameter.BaseCutterPos[10].Y.ToString("f3");
                    Tb_LeftCutterGroove2X.Text = global.systemParameter.BaseCutterPos[1].X.ToString("f3");
                    Tb_LeftCutterGroove2Y.Text = global.systemParameter.BaseCutterPos[1].Y.ToString("f3");
                    Tb_RightCutterGroove2X.Text = global.systemParameter.BaseCutterPos[11].X.ToString("f3");
                    Tb_RightCutterGroove2Y.Text = global.systemParameter.BaseCutterPos[11].Y.ToString("f3");
                    Tb_LeftCutterGroove3X.Text = global.systemParameter.BaseCutterPos[2].X.ToString("f3");
                    Tb_LeftCutterGroove3Y.Text = global.systemParameter.BaseCutterPos[2].Y.ToString("f3");
                    Tb_RightCutterGroove3X.Text = global.systemParameter.BaseCutterPos[12].X.ToString("f3");
                    Tb_RightCutterGroove3Y.Text = global.systemParameter.BaseCutterPos[12].Y.ToString("f3");
                    Tb_LeftCutterGroove4X.Text = global.systemParameter.BaseCutterPos[3].X.ToString("f3");
                    Tb_LeftCutterGroove4Y.Text = global.systemParameter.BaseCutterPos[3].Y.ToString("f3");
                    Tb_RightCutterGroove4X.Text = global.systemParameter.BaseCutterPos[13].X.ToString("f3");
                    Tb_RightCutterGroove4Y.Text = global.systemParameter.BaseCutterPos[13].Y.ToString("f3");
                    Tb_LeftCutterGroove5X.Text = global.systemParameter.BaseCutterPos[4].X.ToString("f3");
                    Tb_LeftCutterGroove5Y.Text = global.systemParameter.BaseCutterPos[4].Y.ToString("f3");
                    Tb_RightCutterGroove5X.Text = global.systemParameter.BaseCutterPos[14].X.ToString("f3");
                    Tb_RightCutterGroove5Y.Text = global.systemParameter.BaseCutterPos[14].Y.ToString("f3");
                    Tb_LeftCutterGroove6X.Text = global.systemParameter.BaseCutterPos[5].X.ToString("f3");
                    Tb_LeftCutterGroove6Y.Text = global.systemParameter.BaseCutterPos[5].Y.ToString("f3");
                    Tb_RightCutterGroove6X.Text = global.systemParameter.BaseCutterPos[15].X.ToString("f3");
                    Tb_RightCutterGroove6Y.Text = global.systemParameter.BaseCutterPos[15].Y.ToString("f3");
                }));
            }
            catch
            {

            }
        }

        private void Btn_ResolutionCompute_Click(object sender, RoutedEventArgs e)
        {
            if (global.Machine.currMachineState == MachineState.IDEL)
            {
                MessageBox.Show(Lang.T("请先复位系统，在进行当前设置！"));
                return;
            }
            this.Hide();

            //int err = 0;

            MainWindow.mainWindow.MainMenu.Visibility = Visibility.Hidden;
            MainWindow.mainWindow.CameraBorder.Visibility = Visibility.Visible;
            MainWindow.mainWindow.CameraContainer.Visibility = Visibility.Visible;
            MainWindow.cameraPage.CameraSwitch(true);
            //79 
            Common.Common.EnvironmentLights(global.LPlat.PlatName, true);
            if (global.IsDoubleSpindles)
            {
                Common.Common.EnvironmentLights(global.RPlat.PlatName, true);
            }


            MainWindow.mainWindow.InfoTable.Visibility = Visibility.Hidden;
            MainWindow.mainWindow.InfopageContainer.Visibility = Visibility.Visible;
            ZMSYSTEM.UI.Pages.resolutionComputePage resolutionpage = new Pages.resolutionComputePage();
            MainWindow.mainWindow.InfopageContainer.Content = resolutionpage;
            resolutionpage.UpdateResolutionFun += Resolutionpage_UpdateResolutionFun;
            resolutionpage.ShowParameterWindowFun += ShowParameterWindowFun;
            //MainWindow.mainWindow.InfopageContainer.Source = new Uri("pages/resolutionComputePage.xaml", UriKind.RelativeOrAbsolute);


        }

        private bool IsLaserWorkHeightEnabledInDialog()
        {
            return isInitTabSystem && Cb_EnableLaserWorkHeight != null
                ? Cb_EnableLaserWorkHeight.IsChecked == true
                : (global.systemParameter != null && global.systemParameter.EnableLaserWorkHeight);
        }

        private void UpdateLaserWorkHeightVisibility(bool enabled)
        {
            if (Btn_LaserWorkHeightSet != null)
            {
                Btn_LaserWorkHeightSet.Visibility = enabled ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private void Cb_EnableLaserWorkHeight_Changed(object sender, RoutedEventArgs e)
        {
            UpdateLaserWorkHeightVisibility(Cb_EnableLaserWorkHeight != null && Cb_EnableLaserWorkHeight.IsChecked == true);
        }

        private void Btn_LaserWorkHeightSet_Click(object sender, RoutedEventArgs e)
        {
            if (!IsLaserWorkHeightEnabledInDialog()) return;
            if (global.Machine.currMachineState == MachineState.IDEL)
            {
                MessageBox.Show(Lang.T("请先复位系统，在进行当前设置！"));
                return;
            }
            this.Hide();

            MainWindow.mainWindow.MainMenu.Visibility = Visibility.Hidden;
            MainWindow.mainWindow.CameraBorder.Visibility = Visibility.Visible;
            MainWindow.mainWindow.CameraContainer.Visibility = Visibility.Visible;
            MainWindow.cameraPage.CameraSwitch(true);

            Common.Common.EnvironmentLights(global.LPlat.PlatName, true);
            if (global.IsDoubleSpindles)
            {
                Common.Common.EnvironmentLights(global.RPlat.PlatName, true);
            }

            MainWindow.mainWindow.InfoTable.Visibility = Visibility.Hidden;
            MainWindow.mainWindow.InfopageContainer.Visibility = Visibility.Visible;
            ZMSYSTEM.UI.Pages.LaserWorkHeightSetPage laserWorkHeightPage = new Pages.LaserWorkHeightSetPage();
            MainWindow.mainWindow.InfopageContainer.Content = laserWorkHeightPage;
            laserWorkHeightPage.ShowParameterWindowFun += ShowParameterWindowFun;
        }

        private void ShowParameterWindowFun()
        {
            MainWindow.cameraPage.CameraSwitch(false);
            this.ShowDialog();
        }

        private void Resolutionpage_UpdateResolutionFun(float ResolutionX, float ResolutionY)
        {
            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    Tb_ResolutionX.Text = ResolutionX.ToString("f5");
                    Tb_ResolutionY.Text = ResolutionY.ToString("f5");
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    Tb_ResolutionX2.Text = ResolutionX.ToString("f5");
                    Tb_ResolutionY2.Text = ResolutionY.ToString("f5");
                }
            }
            else
            {
                Tb_ResolutionX.Text = ResolutionX.ToString("f5");
                Tb_ResolutionY.Text = ResolutionY.ToString("f5");
            }

        }

        private void Btn_SetLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (setLoginWindow == null)
                {
                    setLoginWindow = new SetLoginWindow();
                    setLoginWindow.Owner = this.Owner;
                    setLoginWindow.ShowDialog();
                }
            }
            catch { }
        }

        private void Btn_ClearRecord_Click(object sender, RoutedEventArgs e)
        {
            Lb_LoginRecord.Items.Clear();
            string sqlstr = "DELETE FROM LoginRecord";
            int ret = DBManageHelper.DealLogin(sqlstr);
        }


        private void Tb_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var textBox = sender as TextBox;
            //这是对中文值的判断
            if (textBox == null) return;
            //匹配只能输入一个小数点的浮点数
            //Regex numbeRegex = new Regex("^[0-9]*$");
            Regex numbeRegex = new Regex("^[.][0-9]+$|^[0-9]*[.]{0,1}[0-9]*$");
            e.Handled =
                    !numbeRegex.IsMatch(
                        textBox.Text.Insert(
                            textBox.SelectionStart, e.Text));
            textBox.Text = textBox.Text.Trim();
        }

        private void Tb_LeftPlungeCutSpeed_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToDouble(Tb_LeftPlungeCutSpeed.Text) < 1)
                {
                    Tb_LeftPlungeCutSpeed.Text = "1.0";
                }
                if (Convert.ToDouble(Tb_LeftPlungeCutSpeed.Text) > 20)
                {
                    Tb_LeftPlungeCutSpeed.Text = "20.0";
                }
            }
            catch { }
        }

        private void Tb_RightPlungeCutSpeed_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToDouble(Tb_RightPlungeCutSpeed.Text) < 1)
                {
                    Tb_RightPlungeCutSpeed.Text = "1.0";
                }
                if (Convert.ToDouble(Tb_RightPlungeCutSpeed.Text) > 20)
                {
                    Tb_RightPlungeCutSpeed.Text = "20.0";
                }
            }
            catch { }
        }

        private void Tb_LeftBackCutSpeed_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToDouble(Tb_LeftBackCutSpeed.Text) < 1)
                {
                    Tb_LeftBackCutSpeed.Text = "1.0";
                }
                if (Convert.ToDouble(Tb_LeftBackCutSpeed.Text) > 20)
                {
                    Tb_LeftBackCutSpeed.Text = "20.0";
                }
            }
            catch { }
        }

        private void Tb_RightBackCutSpeed_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToDouble(Tb_RightBackCutSpeed.Text) < 1)
                {
                    Tb_RightBackCutSpeed.Text = "1.0";
                }
                if (Convert.ToDouble(Tb_RightBackCutSpeed.Text) > 20)
                {
                    Tb_RightBackCutSpeed.Text = "20.0";
                }
            }
            catch { }
        }

        private void Tb_DeepenDistance_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToDouble(Tb_DeepenDistance.Text) < 0)
                {
                    Tb_DeepenDistance.Text = "0.00";
                }
                if (Convert.ToDouble(Tb_DeepenDistance.Text) > 3)
                {
                    Tb_DeepenDistance.Text = "3.00";
                }
            }
            catch { }
        }

        private void Tb_WorkHeight_KeyDown(object sender, KeyEventArgs e)
        {
            //if ((e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9 &&
            //    e.KeyboardDevice.Modifiers != ModifierKeys.Shift)
            //    ||
            //    (e.Key >= Key.D0 && e.Key <= Key.D9 &&
            //    e.KeyboardDevice.Modifiers != ModifierKeys.Shift) ||
            //    e.Key == Key.Back || e.Key == Key.Left || e.Key == Key.Right ||
            //    e.Key == Key.Enter || e.Key == Key.Decimal ||
            //    e.Key == Key.OemPeriod || e.Key == Key.OemMinus)
            //{
            //    if (e.KeyboardDevice.Modifiers != ModifierKeys.None)
            //    {
            //        e.Handled = false;
            //    }
            //}
            //else
            //{
            //    e.Handled = true;
            //}

            ////输入为负号时，只能输入一次且只能输入一次
            //if (e.Key == Key.OemMinus && (((TextBox)sender).SelectionStart != 0 || ((TextBox)sender).Text.IndexOf("-") >= 0)) e.Handled = true;
            ////输入为小数点时，只能输入一次且只能输入一次
            //if (e.Key == Key.OemPeriod && ((TextBox)sender).Text.IndexOf(".") >= 0) e.Handled = true;
            var textBox = sender as TextBox;

            bool flag = (e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9 && e.KeyboardDevice.Modifiers != ModifierKeys.Shift) ||
                (e.Key >= Key.D0 && e.Key <= Key.D9 && e.KeyboardDevice.Modifiers != ModifierKeys.Shift)
                || e.Key == Key.Back || e.Key == Key.Left || e.Key == Key.Right || e.Key == Key.Enter
                || e.Key == Key.Decimal ||
                e.Key == Key.OemPeriod || e.Key == Key.OemMinus;
            if (!flag)
            {
                e.Handled = true;
                return;
            }
            if (e.Key == Key.OemMinus)
            {
                e.Handled = textBox.SelectionStart != 0 || textBox.Text.Contains("-");
                return;
            }
            if (e.Key == Key.Decimal || e.Key == Key.OemPeriod)
            {
                e.Handled = textBox.Text.Contains(".");
                return;
            }
        }

        private void Btn_OUT_Click(object sender, RoutedEventArgs e)
        {
            uint iostate = 0;
            Button bt = sender as Button;
            string sAdd;
            int iAdd;
            if (bt.Name.Length == 8)
            {
                sAdd = bt.Name.Substring(7, 1);
            }
            else
            {
                sAdd = bt.Name.Substring(7, 2);
            }
            iAdd = Convert.ToInt32(sAdd);
            int err = 0;
            global.motion.GetOutput(iAdd, ref iostate, ref err);
            if (iostate == 1)
            {
                bt.Style = FindResource("ButtonStyle7") as Style;
                global.motion.SetOutput(iAdd, 0, ref err);
            }
            else
            {
                bt.Style = FindResource("ButtonStyle8") as Style;
                global.motion.SetOutput(iAdd, 1, ref err);
            }


        }


        private void Item_GotFocus(object sender, RoutedEventArgs e)
        {
            //try
            //{
            //    var item = (DataGridRow)sender;
            //    int rowIndex = item.GetIndex();
            //    int colIndex = this.RightDataGrid.CurrentColumn.DisplayIndex;
            //    if (rowIndex == 0 && colIndex == 2)
            //    {
            //        if (userDatas[0].Check)
            //        {
            //            for (int i = 1; i < userDatas.Count; i++)
            //            {
            //                userDatas[i].Check = true;
            //            }
            //        }
            //        else
            //        {
            //            for (int i = 1; i < userDatas.Count; i++)
            //            {
            //                userDatas[i].Check = false;
            //            }
            //        }
            //    }
            //}
            //catch { }
        }

        private void Tb_PreviewTextInput1(object sender, TextCompositionEventArgs e)
        {
            var textBox = sender as TextBox;
            //这是对中文值的判断
            if (textBox == null) return;
            //if (Regex.IsMatch(textBox.Text, @"[\u4e00-\u9fbb]+$"))
            //{
            //textBox.Text = "";
            //   e.Handled = true;
            //  return;
            //}
            //匹配只能输入一个小数点的浮点数
            Regex numbeRegex = new Regex("^[0-9]*$|^-[0-9]*$");
            //Regex numbeRegex = new Regex("^[.][0-9]+$|^[0-9]*[.]{0,1}[0-9]*$");
            e.Handled =
                    !numbeRegex.IsMatch(
                        textBox.Text.Insert(
                            textBox.SelectionStart, e.Text));
            textBox.Text = textBox.Text.Trim();
        }

        private void TextBox_PreviewTextInput2(object sender, TextCompositionEventArgs e)
        {
            var textBox = sender as TextBox;

            //这是对中文值的判断
            if (textBox == null) return;
            Regex numbeRegex = new Regex("^[.][0-9]+$|^[0-9]*[.]{0,1}[0-9]*$|^-[.][0-9]+$|^-[0-9]*[.]{0,1}[0-9]*$");
            if (textBox.SelectedText == textBox.Text)
            {
                e.Handled = !numbeRegex.IsMatch(e.Text);
            }
            else
            {
                e.Handled = !numbeRegex.IsMatch(textBox.Text.Insert(
                   textBox.SelectionStart, e.Text));

                if (textBox.Text.Insert(textBox.SelectionStart, e.Text) == "00")
                {
                    e.Handled = true;
                }
            }

            textBox.Text = textBox.Text.Trim();

            //var textBox = sender as TextBox;
            ////这是对中文值的判断
            //if (textBox == null) return;
            //string Rx = @"^\+?(:?(:?\d+\.\d+)|(:?\d+))|(-?\d+)(\.\d+)?$";
            //if (Regex.IsMatch(e.Text, Rx))
            //{
            //    textBox.Text = textBox.Text.Trim();
            //}
            //else
            //{
            //    e.Handled = true; // 阻止输入
            //}
        }


        private void Tbx_FsLimit_X_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetFsLimit(Convert.ToInt32(Cb_iAxisX.Text), Convert.ToSingle(Tbx_FsLimit_X.Text), ref err);
            }
            catch { }
        }
        private void Tbx_FsLimit_X2_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetFsLimit(Convert.ToInt32(Cb_iAxisX2.Text), Convert.ToSingle(Tbx_FsLimit_X2.Text), ref err);
            }
            catch { }
        }

        private void Tbx_RsLimit_X_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetRsLimit(Convert.ToInt32(Cb_iAxisX.Text), Convert.ToSingle(Tbx_RsLimit_X.Text), ref err);
            }
            catch { }
        }
        private void Tbx_RsLimit_X2_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetRsLimit(Convert.ToInt32(Cb_iAxisX2.Text), Convert.ToSingle(Tbx_RsLimit_X2.Text), ref err);
            }
            catch { }
        }

        private void Tbx_FsLimit_Y1_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetFsLimit(Convert.ToInt32(Cb_iAxisY1.Text), Convert.ToSingle(Tbx_FsLimit_Y1.Text), ref err);
            }
            catch { }
        }

        private void Tbx_RsLimit_Y1_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetRsLimit(Convert.ToInt32(Cb_iAxisY1.Text), Convert.ToSingle(Tbx_RsLimit_Y1.Text), ref err);
            }
            catch { }
        }

        private void Tbx_FsLimit_Y2_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetFsLimit(Convert.ToInt32(Cb_iAxisY2.Text), Convert.ToSingle(Tbx_FsLimit_Y2.Text), ref err);
            }
            catch { }
        }

        private void Tbx_RsLimit_Y2_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetRsLimit(Convert.ToInt32(Cb_iAxisY2.Text), Convert.ToSingle(Tbx_RsLimit_Y2.Text), ref err);
            }
            catch { }
        }

        private void Tbx_FsLimit_Z_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetFsLimit(Convert.ToInt32(Cb_iAxisZ.Text), Convert.ToSingle(Tbx_FsLimit_Z.Text), ref err);
            }
            catch { }
        }

        private void Tbx_FsLimit_Z2_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetFsLimit(Convert.ToInt32(Cb_iAxisZ2.Text), Convert.ToSingle(Tbx_FsLimit_Z2.Text), ref err);
            }
            catch { }
        }

        private void Tbx_RsLimit_Z_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetRsLimit(Convert.ToInt32(Cb_iAxisZ.Text), Convert.ToSingle(Tbx_RsLimit_Z.Text), ref err);
            }
            catch { }
        }
        private void Tbx_RsLimit_Z2_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetRsLimit(Convert.ToInt32(Cb_iAxisZ2.Text), Convert.ToSingle(Tbx_RsLimit_Z2.Text), ref err);
            }
            catch { }
        }

        private void Btn_TargetSet_Click(object sender, RoutedEventArgs e)
        {
            if (global.Machine.currMachineState == MachineState.IDEL)
            {
                MessageBox.Show(Lang.T("请先复位系统，在进行当前设置！"));
                return;
            }
            this.Hide();
            //AutomaticToolChangeWindow automaticToolChangeWindow = new AutomaticToolChangeWindow();
            //automaticToolChangeWindow.ShowParameterWindowFun += new AutomaticToolChangeWindow.ShowParameterWindowHandler(ShowParameterWindowFun);
            ////automaticToolChangeWindow.UpdateResolutionFun += new ResolutionComputeWindow.UpdateResolutionHandler(UpdateResolutionFun);
            //automaticToolChangeWindow.Left = 0;
            //automaticToolChangeWindow.Top = 40;
            //automaticToolChangeWindow.Width = global.CameraUIView_Width;
            //automaticToolChangeWindow.Height = global.CameraUIView_Height;
            //automaticToolChangeWindow.Show();
            MainWindow.mainWindow.ShowCarmer();

            MainWindow.mainWindow.InfoTable.Visibility = Visibility.Hidden;
            MainWindow.mainWindow.InfopageContainer.Visibility = Visibility.Visible;
            AutomaticToolChangePage atcp = new AutomaticToolChangePage();
            atcp.ShowParameterWindowFun += new AutomaticToolChangePage.ShowParameterWindowHandler(ShowParameterWindowFun);
            MainWindow.mainWindow.InfopageContainer.Content = atcp;


        }

        private void Cb_SinglePlatMode_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                int err = 0;
                if (!LoadFinish)
                    return;
                if (!MainWindow.RESET)
                {
                    MessageBox.Show(Lang.T("请先复归再勾选二合一单平台模式！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    Cb_SinglePlatMode.IsChecked = false;
                    global.systemParameter.SinglePlatMode = false;

                    if (global.RPlat != null)
                    {
                        global.motion.AddAxis(global.RPlat.DevParameter.AxisIndex, -1, ref err);
                    }
                    return;
                }
                //获取盖板状态
                if (global.systemParameter.CoverPlate)
                {
                    uint input1 = 0;
                    uint input2 = 0;
                    global.motion.GetInput(global.systemIO.Input.CoverOpen.index, ref input1, ref err);
                    global.motion.GetInput(global.systemIO.Input.CoverOpen2.index, ref input2, ref err);
                    if (input1 == 1 || input2 == 1)
                    {
                        Cb_SinglePlatMode.IsChecked = false;
                        global.systemParameter.SinglePlatMode = false;
                        MessageBox.Show(Lang.T("当前功能需先关闭盖板功能，拆除盖板！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }

                if (global.RPlat != null)
                {
                    float curpos = 0;
                    float curpos1 = 0;
                    int nAxis = global.RPlat.DevParameter.AxisIndex;
                    global.motion.GetPosition(nAxis, ref curpos, ref err);

                    nAxis = global.LPlat.DevParameter.AxisIndex;
                    global.motion.GetPosition(nAxis, ref curpos1, ref err);
                    if (Math.Abs(curpos - curpos1) > 10)
                    {
                        MessageBox.Show(Lang.T("平台未对齐，请先将平台对齐\r\n再勾选二合一单平台模式！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        Cb_SinglePlatMode.IsChecked = false;
                        global.systemParameter.SinglePlatMode = false;
                        global.motion.AddAxis(global.RPlat.DevParameter.AxisIndex, -1, ref err);
                        return;
                    }
                    Cb_CoverPlate.IsChecked = false;
                    global.systemParameter.SinglePlatMode = true;
                    global.motion.AddAxis(global.RPlat.DevParameter.AxisIndex, global.LPlat.DevParameter.AxisIndex, ref err);
                    MainWindow.RESET = false;
                }
            }
            catch { }
        }

        private void Cb_SinglePlatMode_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                int err = 0;
                global.systemParameter.SinglePlatMode = false;
                if (global.RPlat != null)
                {
                    global.motion.AddAxis(global.RPlat.DevParameter.AxisIndex, -1, ref err);
                    MainWindow.RESET = false;
                }
            }
            catch { }
        }

        private void Tb_MarkDeviationUpperLimit_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToDouble(Tb_MarkDeviationUpperLimit.Text) < 0.1)
                {
                    if (Tb_MarkDeviationUpperLimit.Text == "0" || Tb_MarkDeviationUpperLimit.Text == "0.")
                    {
                        Tb_WorkHeight_KeyDown(null, null);
                    }
                    else
                    {
                        Tb_MarkDeviationUpperLimit.Text = "0.1";
                    }
                }
                if (Convert.ToDouble(Tb_MarkDeviationUpperLimit.Text) > 1)
                {
                    Tb_MarkDeviationUpperLimit.Text = "1.0";
                }
            }
            catch { }
        }

        private void Tb_CutterPosOffset_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToDouble(Tb_CutterPosOffset.Text) < 0.0)
                {
                    Tb_CutterPosOffset.Text = "0.0";
                }
                if (Convert.ToDouble(Tb_CutterPosOffset.Text) > 1)
                {
                    Tb_CutterPosOffset.Text = "1.0";
                }
            }
            catch { }
        }

        private void Tb_PCBBoardLaserAltimetryOffset_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToDouble(Tb_PCBBoardLaserAltimetryOffset.Text) < 0.1)
                {
                    Tb_PCBBoardLaserAltimetryOffset.Text = "0.1";
                }
                if (Convert.ToDouble(Tb_PCBBoardLaserAltimetryOffset.Text) > 2)
                {
                    Tb_PCBBoardLaserAltimetryOffset.Text = "2.0";
                }
            }
            catch { }
        }

        private void Tb_PlatenLaserAltimetryOffset_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToDouble(Tb_PlatenLaserAltimetryOffset.Text) < 0.1)
                {
                    Tb_PlatenLaserAltimetryOffset.Text = "0.1";
                }
                if (Convert.ToDouble(Tb_PlatenLaserAltimetryOffset.Text) > 2)
                {
                    Tb_PlatenLaserAltimetryOffset.Text = "2.0";
                }
            }
            catch { }
        }

        private void Tbx_FsLimit_MZ_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetFsLimit(Convert.ToInt32(Cb_iAxisMZ.Text), Convert.ToSingle(Tbx_FsLimit_MZ.Text), ref err);
            }
            catch { }
        }

        private void Tbx_RsLimit_MZ_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetRsLimit(Convert.ToInt32(Cb_iAxisMZ.Text), Convert.ToSingle(Tbx_RsLimit_MZ.Text), ref err);
            }
            catch { }
        }

        private void Tbx_FsLimit_MX_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetFsLimit(Convert.ToInt32(Cb_iAxisMX.Text), Convert.ToSingle(Tbx_FsLimit_MX.Text), ref err);
            }
            catch { }
        }
        private void Tbx_FsLimit_MR_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetFsLimit(Convert.ToInt32(Cb_iAxisMR.Text), Convert.ToSingle(Tbx_FsLimit_MR.Text), ref err);
            }
            catch { }
        }
        private void Tbx_FsLimit_CJ_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetFsLimit(Convert.ToInt32(Cb_iAxisCJ.Text), Convert.ToSingle(Tbx_FsLimit_CJ.Text), ref err);
            }
            catch { }
        }
        private void Tbx_FsLimit_MY_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetFsLimit(Convert.ToInt32(Cb_iAxisMY.Text), Convert.ToSingle(Tbx_FsLimit_MY.Text), ref err);
            }
            catch { }
        }

        private void Tbx_RsLimit_MX_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetRsLimit(Convert.ToInt32(Cb_iAxisMX.Text), Convert.ToSingle(Tbx_RsLimit_MX.Text), ref err);
            }
            catch { }
        }
        private void Tbx_RsLimit_MR_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetRsLimit(Convert.ToInt32(Cb_iAxisMR.Text), Convert.ToSingle(Tbx_RsLimit_MR.Text), ref err);
            }
            catch { }
        }
        private void Tbx_RsLimit_CJ_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetRsLimit(Convert.ToInt32(Cb_iAxisCJ.Text), Convert.ToSingle(Tbx_RsLimit_CJ.Text), ref err);
            }
            catch { }
        }
        private void Tbx_RsLimit_MY_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetRsLimit(Convert.ToInt32(Cb_iAxisMY.Text), Convert.ToSingle(Tbx_RsLimit_MY.Text), ref err);
            }
            catch { }
        }

        private void Tbx_FsLimit_IY_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetFsLimit(Convert.ToInt32(Cb_iAxisIY.Text), Convert.ToSingle(Tbx_FsLimit_IY.Text), ref err);
            }
            catch { }
        }

        private void Tbx_RsLimit_IY_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetRsLimit(Convert.ToInt32(Cb_iAxisIY.Text), Convert.ToSingle(Tbx_RsLimit_IY.Text), ref err);
            }
            catch { }
        }

        private void Cb_iAxisX_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //try
            //{
            //    int err = 0;
            //    global.motion.SetInvertStep(Cb_iAxisX.SelectedIndex, 4, ref err);
            //}
            //catch { }
        }
        private void Cb_iAxisX2_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //try
            //{
            //    int err = 0;
            //    global.motion.SetInvertStep(Cb_iAxisX.SelectedIndex, 4, ref err);
            //}
            //catch { }
        }

        private void Cb_iAxisY1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //try
            //{
            //    int err = 0;
            //    global.motion.SetInvertStep(Cb_iAxisY1.SelectedIndex, 4, ref err);
            //}
            //catch { }
        }

        private void Cb_iAxisY2_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //try
            //{
            //    int err = 0;
            //    global.motion.SetInvertStep(Cb_iAxisY2.SelectedIndex, 4, ref err);
            //}
            //catch { }
        }

        private void Cb_iAxisZ_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //try
            //{
            //    int err = 0;
            //    global.motion.SetInvertStep(Cb_iAxisZ.SelectedIndex, 4, ref err);
            //}
            //catch { }
        }
        private void Cb_iAxisZ2_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //try
            //{
            //    int err = 0;
            //    global.motion.SetInvertStep(Cb_iAxisZ.SelectedIndex, 4, ref err);
            //}
            //catch { }
        }

        private void Cb_iAxisMX_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //try
            //{
            //    int err = 0;
            //    global.motion.SetInvertStep(Cb_iAxisMX.SelectedIndex, 4, ref err);
            //}
            //catch { }
        }
        private void Cb_iAxisMR_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //try
            //{
            //    int err = 0;
            //    global.motion.SetInvertStep(Cb_iAxisMX.SelectedIndex, 4, ref err);
            //}
            //catch { }
        }

        private void Cb_iAxisCJ_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //try
            //{
            //    int err = 0;
            //    global.motion.SetInvertStep(Cb_iAxisMX.SelectedIndex, 4, ref err);
            //}
            //catch { }
        }
        private void Cb_iAxisMY_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //try
            //{
            //    int err = 0;
            //    global.motion.SetInvertStep(Cb_iAxisMY.SelectedIndex, 4, ref err);
            //}
            //catch { }
        }

        private void Cb_iAxisMZ_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //try
            //{
            //    int err = 0;
            //    global.motion.SetInvertStep(Cb_iAxisMZ.SelectedIndex, 4, ref err);
            //}
            //catch { }
        }

        private void Cb_iAxisIY_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //try
            //{
            //    int err = 0;
            //    global.motion.SetInvertStep(Cb_iAxisIY.SelectedIndex, 3, ref err);
            //}
            //catch { }
        }

        private void Cb_iAxisIX_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //try
            //{
            //    int err = 0;
            //    global.motion.SetInvertStep(Cb_iAxisIX.SelectedIndex, 3, ref err);
            //}
            //catch { }
        }

        private void Cb_iAxisOY_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //try
            //{
            //    int err = 0;
            //    global.motion.SetInvertStep(Cb_iAxisOY.SelectedIndex, 3, ref err);
            //}
            //catch { }
        }

        private void Cb_iAxisOX_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //try
            //{
            //    int err = 0;
            //    global.motion.SetInvertStep(Cb_iAxisOX.SelectedIndex, 3, ref err);
            //}
            //catch { }
        }

        private void Tbx_FsLimit_OY_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetFsLimit(Convert.ToInt32(Cb_iAxisOY.Text), Convert.ToSingle(Tbx_FsLimit_OY.Text), ref err);
            }
            catch { }
        }

        private void Tbx_RsLimit_OY_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetRsLimit(Convert.ToInt32(Cb_iAxisOY.Text), Convert.ToSingle(Tbx_RsLimit_OY.Text), ref err);
            }
            catch { }
        }

        /*        private void Cb_Country_SelectionChanged(object sender, SelectionChangedEventArgs e)
                {
                    MainWindow mainWindow = (MainWindow)Application.Current.MainWindow;
                    //Dictionary<string, string> Item = new Dictionary<string, string>();
                    //Item.Add("DefLanguage", Cb_Country.SelectedIndex.ToString());
                    //SystemCofigXml.Update(ref Item);

                    if (this.Cb_Country.SelectedValue == null)
                        {
                            return;
                        }


                    // 文本输出示例
                    //MessageBox.Show(LanguageManager.Instance["longTest"]);
                    //XXLabel.Content = LanguageManager.Instance["lbl_status"];

                    switch (Cb_Country.SelectedIndex)
                    {
                        // 简体中文
                        case (0):
                            //string chinese = "Config/zh-CN.xaml";
                            //string chinese = "pack://siteOfOrigin:,,,/Config/zh-CN.xaml";
                            //Application.Current.Resources.MergedDictionaries[0].Source = new Uri(chinese);
                            Services.LanguageHelper.ChangeLanguage("zh-CN");
                            LanguageManager.Instance.ChangeLanguage(new CultureInfo("zh-CN"));
                            OperateIniFile.Write("LANGUAGE", "CurrentLanguage", "zh-CN", filePath);
                            mainWindow.InitMainUI();
                            break;
                        // 英语
                        case (1):
                            //string english = "Config/en.xaml";
                            //string english = "pack://siteOfOrigin:,,,/Config/zh-CN.xaml";
                            //Application.Current.Resources.MergedDictionaries[0].Source = new Uri(english);
                            Services.LanguageHelper.ChangeLanguage("en");
                            LanguageManager.Instance.ChangeLanguage(new CultureInfo("en"));
                            OperateIniFile.Write("LANGUAGE", "CurrentLanguage", "en", filePath);
                            mainWindow.InitMainUI();
                            break;
                    }

                    mainWindow.Window_SizeChanged(null, null);
                }*/

        private void Cb_Country_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isLoadingLanguage || this.Cb_Country.SelectedValue == null) return;

            string langCode = this.Cb_Country.SelectedValue.ToString();
            if (string.Equals(langCode, Lang.CurrentCode, StringComparison.OrdinalIgnoreCase)) return;

            Lang.Switch(langCode);
            string cfgDir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(cfgDir) && !Directory.Exists(cfgDir))
            {
                Directory.CreateDirectory(cfgDir);
            }
            OperateIniFile.Write("LANGUAGE", "CurrentLanguage", Lang.CurrentCode, filePath);
            global.IndexLanguage = Lang.IsDefaultChinese ? 0 : 1;

            MainWindow mainWindow = Application.Current.MainWindow as MainWindow;
            if (mainWindow != null)
            {
                mainWindow.InitMainUI();
                mainWindow.Window_SizeChanged(null, null);
            }
        }


        /// <summary>
        /// mark点样式
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_BasicMarkStyleAcquisition_Click(object sender, RoutedEventArgs e)
        {
            if (global.Machine.currMachineState == MachineState.IDEL)
            {
                MessageBox.Show(Lang.T("请先复位系统，在进行当前设置！"));
                return;
            }
            this.Hide();

            //int err = 0;

            MainWindow.mainWindow.MainMenu.Visibility = Visibility.Hidden;
            MainWindow.mainWindow.CameraBorder.Visibility = Visibility.Visible;
            MainWindow.mainWindow.CameraContainer.Visibility = Visibility.Visible;
            MainWindow.cameraPage.CameraSwitch(true);
            Common.Common.EnvironmentLights(global.LPlat.PlatName, true);
            if (global.IsDoubleSpindles)
            {
                Common.Common.EnvironmentLights(global.RPlat.PlatName, true);
            }

            MainWindow.mainWindow.InfoTable.Visibility = Visibility.Hidden;
            MainWindow.mainWindow.InfopageContainer.Visibility = Visibility.Visible;
            ZMSYSTEM.UI.Pages.SetBasicMarkStylePage resolutionpage = new Pages.SetBasicMarkStylePage();
            MainWindow.mainWindow.InfopageContainer.Content = resolutionpage;
            resolutionpage.ShowParameterWindowFun += ShowParameterWindowFun;
            resolutionpage.UpdateBasicMarkStyleFun += new SetBasicMarkStylePage.UpdateBasicMarkStyleHandler(UpdateBasicMarkStylefun);


        }

        private void UpdateBasicMarkStylefun()
        {
            try
            {
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    if (!(global.systemParameter.ho_ImageBaskMarkStyle1 is null))
                    {
                        Bitmap bitmap1 = (Bitmap)global.systemParameter.ho_ImageBaskMarkStyle1.Clone();
                        if (bitmap1 != null)
                        {
                            BasicMarkStyle1.Source = Common.Common.ToBitmapSource(bitmap1);
                        }
                    }
                    Cb_BasicMarkStyle.IsChecked = global.systemParameter.BaskMarkStyle1;
                }));
            }
            catch
            { }
        }

        private void Tbx_GotFocus(object sender, RoutedEventArgs e)
        {
            MotionTextBox = sender as TextBox;
        }

        private void Bt_AbsMove_X_Click(object sender, RoutedEventArgs e)
        {
            float dst = 0;
            int err = 0;
            if (MotionTextBox == null)
            {
                return;
            }
            try
            {
                dst = Convert.ToSingle(MotionTextBox.Text);
            }
            catch
            {
                MessageBox.Show(Lang.T("请输入正确的位置"));
                return;
            }
            nAxis = Convert.ToInt32(Cb_iAxisX.Text);
            AxisParameter ap = new AxisParameter();
            ap.units = Convert.ToSingle(Tbx_Units_X.Text);
            ap.lsSpeed = Convert.ToSingle(Tbx_Lspeed_X.Text);
            // ap.speed = Convert.ToSingle(Tbx_Speed_X.Text);
            ap.speed = Convert.ToSingle(Tbx_ManualSpeed_X.Text);
            ap.acc = Convert.ToSingle(Tbx_Accel_X.Text);
            ap.dec = Convert.ToSingle(Tbx_Decel_X.Text);
            ap.sramp = Convert.ToSingle(Tbx_Sramp_X.Text);
            if (!global.motion.Move(nAxis, ap, dst, true, ref err))
            {
                Common.Common.ShowMessageBox(err);
            }
            MotionTextBox.Focus();
            MotionTextBox = null;

        }

        private void Bt_GetCurrentPosition_X_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            bool runstate = false;
            float curpos = 0;
            nAxis = Convert.ToInt32(Cb_iAxisX.Text);
            if (nAxis != -1)
            {
                if (MotionTextBox == null)
                {
                    return;
                }

                global.motion.IsStop(nAxis, ref runstate, ref err);
                if (!runstate)
                {
                    MessageBox.Show(Lang.T("当前轴未停止，请在轴停止后操作！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                    return;
                }
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                MotionTextBox.Text = curpos.ToString("f3");
            }

            MotionTextBox.Focus();
            MotionTextBox = null;

        }

        private void Bt_AbsMove_X2_Click(object sender, RoutedEventArgs e)
        {
            float dst = 0;
            int err = 0;
            if (MotionTextBox == null)
            {
                return;
            }
            try
            {
                dst = Convert.ToSingle(MotionTextBox.Text);
            }
            catch
            {
                MessageBox.Show(Lang.T("请输入正确的位置"));
                return;
            }
            nAxis = Convert.ToInt32(Cb_iAxisX2.Text);
            AxisParameter ap = new AxisParameter();
            ap.units = Convert.ToSingle(Tbx_Units_X2.Text);
            ap.lsSpeed = Convert.ToSingle(Tbx_Lspeed_X2.Text);
            //ap.speed = Convert.ToSingle(Tbx_Speed_X2.Text);
            ap.speed = Convert.ToSingle(Tbx_ManualSpeed_X2.Text);
            ap.acc = Convert.ToSingle(Tbx_Accel_X2.Text);
            ap.dec = Convert.ToSingle(Tbx_Decel_X2.Text);
            ap.sramp = Convert.ToSingle(Tbx_Sramp_X2.Text);
            if (!global.motion.Move(nAxis, ap, dst, true, ref err))
            {
                Common.Common.ShowMessageBox(err);
            }
            MotionTextBox.Focus();
            MotionTextBox = null;

        }

        private void Bt_AbsMove_Y1_Click(object sender, RoutedEventArgs e)
        {
            float dst = 0;
            int err = 0;
            if (MotionTextBox == null)
            {
                return;
            }
            try
            {
                dst = Convert.ToSingle(MotionTextBox.Text);
            }
            catch
            {
                MessageBox.Show(Lang.T("请输入正确的位置"));
                return;
            }
            if (global.systemParameter.CoverPlate)
            {
                if (!global.LPlat.DevParameter.ioSet.Isclose1)
                {
                    MessageBox.Show(Lang.T("设备将关闭平台盖板"));
                }
                global.LPlat.CoverClose(ref err);
                global.LPlat.CoverDown(ref err);
            }
            nAxis = Convert.ToInt32(Cb_iAxisY1.Text);
            AxisParameter ap = new AxisParameter();
            ap.units = Convert.ToSingle(Tbx_Units_Y1.Text);
            ap.lsSpeed = Convert.ToSingle(Tbx_Lspeed_Y1.Text);
            //ap.speed = Convert.ToSingle(Tbx_Speed_Y1.Text);
            ap.speed = Convert.ToSingle(Tbx_ManualSpeed_Y1.Text);
            ap.acc = Convert.ToSingle(Tbx_Accel_Y1.Text);
            ap.dec = Convert.ToSingle(Tbx_Decel_Y1.Text);
            ap.sramp = Convert.ToSingle(Tbx_Sramp_Y1.Text);
            if (!global.motion.Move(nAxis, ap, dst, true, ref err))
            {
                Common.Common.ShowMessageBox(err);
            }
            MotionTextBox.Focus();
            MotionTextBox = null;
        }

        private void Bt_AbsMove_Y2_Click(object sender, RoutedEventArgs e)
        {
            float dst = 0;
            int err = 0;
            if (MotionTextBox == null)
            {
                return;
            }
            try
            {
                dst = Convert.ToSingle(MotionTextBox.Text);
            }
            catch
            {
                MessageBox.Show(Lang.T("请输入正确的位置"));
                return;
            }
            if (global.systemParameter.CoverPlate)
            {
                if (!global.RPlat.DevParameter.ioSet.Isclose2)
                {
                    MessageBox.Show(Lang.T("设备将关闭平台盖板"));
                }
                global.RPlat.CoverClose(ref err);
            }
            nAxis = Convert.ToInt32(Cb_iAxisY2.Text);
            AxisParameter ap = new AxisParameter();
            ap.units = Convert.ToSingle(Tbx_Units_Y2.Text);
            ap.lsSpeed = Convert.ToSingle(Tbx_Lspeed_Y2.Text);
            //ap.speed = Convert.ToSingle(Tbx_Speed_Y2.Text);
            ap.speed = Convert.ToSingle(Tbx_ManualSpeed_Y2.Text);
            ap.acc = Convert.ToSingle(Tbx_Accel_Y2.Text);
            ap.dec = Convert.ToSingle(Tbx_Decel_Y2.Text);
            ap.sramp = Convert.ToSingle(Tbx_Sramp_Y2.Text);
            if (!global.motion.Move(nAxis, ap, dst, true, ref err))
            {
                Common.Common.ShowMessageBox(err);
            }
            MotionTextBox.Focus();
            MotionTextBox = null;
        }

        private void Bt_AbsMove_Z_Click(object sender, RoutedEventArgs e)
        {
            float dst = 0;
            int err = 0;
            if (MotionTextBox == null)
            {
                return;
            }
            try
            {
                dst = Convert.ToSingle(MotionTextBox.Text);
            }
            catch
            {
                MessageBox.Show(Lang.T("请输入正确的位置"));
                return;
            }

            nAxis = Convert.ToInt32(Cb_iAxisZ.Text);
            AxisParameter ap = new AxisParameter();
            ap.units = Convert.ToSingle(Tbx_Units_Z.Text);
            ap.lsSpeed = Convert.ToSingle(Tbx_Lspeed_Z.Text);
            //ap.speed = Convert.ToSingle(Tbx_Speed_Z.Text);
            ap.speed = Convert.ToSingle(Tbx_ManualSpeed_Z.Text);
            ap.acc = Convert.ToSingle(Tbx_Accel_Z.Text);
            ap.dec = Convert.ToSingle(Tbx_Decel_Z.Text);
            ap.sramp = Convert.ToSingle(Tbx_Sramp_Z.Text);
            if (!global.motion.Move(nAxis, ap, dst, true, ref err))
            {
                Common.Common.ShowMessageBox(err);
            }
            MotionTextBox.Focus();
            MotionTextBox = null;
        }

        private void Bt_AbsMove_Z2_Click(object sender, RoutedEventArgs e)
        {
            float dst = 0;
            int err = 0;
            if (MotionTextBox == null)
            {
                return;
            }
            try
            {
                dst = Convert.ToSingle(MotionTextBox.Text);
            }
            catch
            {
                MessageBox.Show(Lang.T("请输入正确的位置"));
                return;
            }

            nAxis = Convert.ToInt32(Cb_iAxisZ2.Text);
            AxisParameter ap = new AxisParameter();
            ap.units = Convert.ToSingle(Tbx_Units_Z2.Text);
            ap.lsSpeed = Convert.ToSingle(Tbx_Lspeed_Z2.Text);
            //ap.speed = Convert.ToSingle(Tbx_Speed_Z2.Text);
            ap.speed = Convert.ToSingle(Tbx_ManualSpeed_Z2.Text);
            ap.acc = Convert.ToSingle(Tbx_Accel_Z2.Text);
            ap.dec = Convert.ToSingle(Tbx_Decel_Z2.Text);
            ap.sramp = Convert.ToSingle(Tbx_Sramp_Z2.Text);
            if (!global.motion.Move(nAxis, ap, dst, true, ref err))
            {
                Common.Common.ShowMessageBox(err);
            }
            MotionTextBox.Focus();
            MotionTextBox = null;
        }

        private void Cb_BrokenCheck_Unchecked(object sender, RoutedEventArgs e)
        {
            Cb_DiameterCheck.IsChecked = false;
            Cb_DiameterCheck.IsEnabled = false;
            Rb_AutoToolChange.IsChecked = false;
            Rb_HandMovementToolChange.IsChecked = true;
        }

        private void Cb_BrokenCheck_Checked(object sender, RoutedEventArgs e)
        {
            Cb_DiameterCheck.IsEnabled = true;
        }
      
        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            //屏蔽中文输入和粘贴输入
            TextBox textBox = sender as TextBox;
            TextChange[] change = new TextChange[e.Changes.Count];
            e.Changes.CopyTo(change, 0);

            int offset = change[0].Offset;
            if (change[0].AddedLength > 0)
            {
                double num = 0;
                if (!Double.TryParse(textBox.Text, out num))
                {
                    textBox.Text = textBox.Text.Remove(offset, change[0].AddedLength);
                    textBox.Select(offset, 0);
                }
            }
        }


        /// <summary>
        /// 打开输出
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OutputCheck_Checked(object sender, RoutedEventArgs e)
        {
            CheckBox checkBox = (CheckBox)sender;
            if (checkBox.IsFocused) //添加焦点判定 用于避免界面控件刷新时触发事件
            {

                if (checkBox.IsChecked == true)
                {
                    int index = (int)checkBox.Tag;
                    IOConfig value = GetIOConfig(index);
                    //输出需要修改状态
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        Button button = GetButton(index, false);
                        button.Style = FindResource("ButtonStyle8") as Style;
                    }));
                    int err = 0;
                    if (value != null)
                    {
                        if (value.type == IOType.Card)
                        {
                            global.motion.SetOutput(index, 1, ref err);
                        }
                        else if (value.type == IOType.PLC)
                        {
                            global.plc.SetOutput(index, 1, ref err);
                        }
                    }

                }
            }
        }


        /// <summary>
        /// 关闭输出
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OutputCheck_Unchecked(object sender, RoutedEventArgs e)
        {
            CheckBox checkBox = (CheckBox)sender;
            if (checkBox.IsFocused)//添加焦点判定 用于避免界面控件刷新时触发事件
            {

                if (checkBox.IsChecked != true)
                {
                    int index = (int)checkBox.Tag;
                    IOConfig value = GetIOConfig(index);
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        Button button = GetButton(index, false);
                        button.Style = FindResource("ButtonStyle7") as Style;
                    }));
                    int err = 0;
                    if (value != null)
                    {
                        if (value.type == IOType.Card)
                        {
                            global.motion.SetOutput(index, 0, ref err);
                        }
                        else if (value.type == IOType.PLC)
                        {
                            global.plc.SetOutput(index, 0, ref err);
                        }
                    }
                }
            }
        }
        /// <summary>
        /// 输入反转
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void InputCheck_Checked(object sender, RoutedEventArgs e)
        {
            CheckBox checkBox = (CheckBox)sender;
            if (checkBox.IsFocused) //添加焦点判定 用于避免界面控件刷新时触发事件
            {

                if (checkBox.IsChecked == true)
                {
                    int index = (int)checkBox.Tag;
                    //输出需要修改状态
                    //Button button = GetButton(index);
                    //button.Style = FindResource("ButtonStyle8") as Style;
                    //输入需要保存数据
                    SetInputReverse(index, true);
                }
            }
        }
        /// <summary>
        /// 取消输入反转
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void InputCheck_Unchecked(object sender, RoutedEventArgs e)
        {
            CheckBox checkBox = (CheckBox)sender;
            if (checkBox.IsFocused)//添加焦点判定 用于避免界面控件刷新时触发事件
            {

                if (checkBox.IsChecked != true)
                {
                    int index = (int)checkBox.Tag;
                    //Button button = GetButton(index);
                    //button.Style = FindResource("ButtonStyle7") as Style;
                    SetInputReverse(index, false);
                }
            }
        }
        public bool SetInputReverse(int index, bool reverse)
        {

            try
            {

                bool ret = false;
                Type t = global.systemIO.Input.GetType();
                FieldInfo[] PropertyList = t.GetFields();
                foreach (FieldInfo item in PropertyList)
                {
                    IOConfig value = (IOConfig)item.GetValue(global.systemIO.Input);
                    if (value.enable)
                    {
                        if (value.index == index)
                        {
                            int err = 0;
                            if (value.type == IOType.Card)
                            {
                                global.motion.SetInvertInput(index, reverse ? 1 : 0, ref err);
                            }
                            else if (value.type == IOType.PLC)
                            {
                                MessageBox.Show(Lang.T("PLC类型IO 不支持反转功能！"));
                                return true;
                            }
                            value.reverse = reverse;
                            this.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                string name = item.Name;
                                Type type = global.systemIO.Input.GetType();
                                type.GetField(name).SetValue(global.systemIO.Input, value);
                            }));
                            ret = true;
                            break;
                        }
                    }
                }

                return ret;
            }
            catch (Exception ex)
            {
                Seprays.Core.Control.MessageWindow.ShowDialog(ex.Message, MessageButton.Yes);
            }
            return false;
        }

        /// <summary>
        /// 这个可以用来实时监控IO状态       
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        private Button GetButton(int index, bool input)
        {
            Button button = null;
            try
            {
                string btnName = input ? "Btn_In" : "Btn_Out";
                DataGrid grid = InputGrid;
                if (tab_OutputIO.IsSelected) grid = OutputGrid;
                if (tab_InputPLC.IsSelected) grid = InputPLCGrid;
                if (tab_OutputPLC.IsSelected) grid = OutputPLCGrid;
                //if (type == IOType.PLC)
                //{
                //    grid = input ? InputPLCGrid : OutputPLCGrid;
                //}
                if (input)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        if (global.curUserAccount != null)
                        {
                            ///权限判断
                            if (global.curUserAccount.Rights >= 4)
                            {
                                grid.Columns[4].Visibility = Visibility.Visible;
                            }
                            else
                            {
                                grid.Columns[4].Visibility = Visibility.Hidden;
                            }
                        }
                        else
                        {
                            grid.Columns[4].Visibility = Visibility.Hidden;
                        }
                    }));
                }
                for (int i = 0; i < grid.Items.Count; i++)
                {
                    DataGridTemplateColumn tempColumn = grid.Columns[3] as DataGridTemplateColumn;
                    FrameworkElement element = grid.Columns[3].GetCellContent(grid.Items[i]);

                    if (element != null)
                    {
                        Button btn = tempColumn.CellTemplate.FindName(btnName, element) as Button;
                        if (btn != null)
                        {
                            int tag = (int)btn.Tag;
                            if (tag == index)
                            {
                                button = btn;
                                break;
                            }
                        }
                    }

                }
            }
            catch
            {

            }
            return button;
        }
        /// <summary>
        /// 获取输入端checkBox
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        private CheckBox GetCheckBox(int index, bool input)
        {
            CheckBox check = null;
            string btnName = input ? "InputCheck" : "OutputCheck";
            for (int i = 0; i < InputGrid.Items.Count; i++)
            {
                DataGridTemplateColumn tempColumn = InputGrid.Columns[4] as DataGridTemplateColumn;
                FrameworkElement element = InputGrid.Columns[4].GetCellContent(InputGrid.Items[i]);
                if (element != null)
                {
                    CheckBox btn = tempColumn.CellTemplate.FindName(btnName, element) as CheckBox;
                    int tag = (int)btn.Tag;
                    if (tag == index)
                    {
                        check = btn;
                        break;
                    }
                }
            }
            return check;
        }

        /// <summary>
        /// Tab表切换事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            //if (tab_OutputIO.IsSelected)
            //{
            //    dpTimerIO.Stop();
            //    dpTimer.Stop();
            //}
        }

        /// <summary>
        /// 获取IO数据
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        private IOConfig GetIOConfig(int index)
        {
            IOConfig config = null;
            Type t = global.systemIO.Output.GetType();
            FieldInfo[] PropertyList = t.GetFields();
            foreach (FieldInfo item in PropertyList)
            {
                IOConfig value = (IOConfig)item.GetValue(global.systemIO.Output);
                if (value.enable)
                {
                    if (value.index == index)
                    {
                        config = value;
                        break;
                    }
                }
            }
            return config;
        }

        bool IsUMaintenance = false;
        private void TabControl_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {
            if (TabEnvironmental != null && TabEnvironmental.IsSelected)
            {
                if (!isInitTabEnvironmental)
                {
                    InitTabEnvironmental();
                }
            }

            if (Tab_System != null && Tab_System.IsSelected)
            {
                if (!isInitTabSystem)
                {
                    InitTabSystem();
                }
            }
            if (Tab_Machine != null && Tab_Machine.IsSelected)
            {
                if (!isInitTabMachine)
                {
                    InitTabMachine();
                }
            }


            if (TabWork != null && TabWork.IsSelected)
            {
                if (!isInitTabWork)
                {
                    InitTabWork();
                }
            }
            if (tab_SoftwareSettings != null && tab_SoftwareSettings.IsSelected)
            {
                if (!isInitSoftware)
                {
                    InitTabSoftware();
                }
            }
            if (TabPermission != null && TabPermission.IsSelected)
            {
                if (!isInitTabPermission)
                {
                    InitTabPermission();
                }
            }
            if (tab_MesSetting != null && tab_MesSetting.IsSelected)
            {
                if (!isInitMesSetting)
                {
                    InitMesSetting();
                }
            }
            if (tab_maintenance != null && tab_maintenance.IsSelected)
            {
                if (!isInittabMaintenance)
                {
                    IsUMaintenance = true;
                    InitMaintenance();
                }

                if (tab_Axis.IsSelected)
                {

                    dpTimer.Start();
                    dpTimerIO.Stop();
                    MainWindow.mainWindow.dpTimer.Stop();
                }
                if (tab_IO.IsSelected)
                {
                    dpTimer.Stop();
                    if (tab_InputIO.IsSelected)
                    {
                        dpTimerIO.Start();
                    }
                    if (tab_OutputIO.IsSelected)
                    {
                        dpTimerIO.Stop();
                    }
                }
            }



        }

        /// <summary>
        /// 出料形态
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DischargeType_Click(object sender, RoutedEventArgs e)
        {
            CheckBox checkBox = (CheckBox)sender;
            if (checkBox.IsFocused) //添加焦点判定 用于避免界面控件刷新时触发事件
            {

                if (checkBox.IsChecked == true)
                {
                    int index = Convert.ToInt32(checkBox.Tag);
                    //将其他形态取消
                    SetDischargeType(index);
                }
            }
        }

        private void SetDischargeType(int tag)
        {
            switch (tag)
            {
                //出料形态 后续改成枚举吧
                case 0:
                    Cb_BeltConveyorStop.IsChecked = false;
                    Cb_BeltConveyorStep.IsChecked = false;
                    Cb_BeltToBelt.IsChecked = false;
                    Cb_ExternalFixtures.IsChecked = false;
                    Cb_ExternalFixtures2.IsChecked = false;
                    Cb_InternalFixture.IsChecked = false;
                    Cb_InternalFixture2.IsChecked = false;
                    break;
                case 1:
                    Cb_BeltKeepRun.IsChecked = false;
                    Cb_BeltConveyorStep.IsChecked = false;
                    Cb_BeltToBelt.IsChecked = false;
                    Cb_ExternalFixtures.IsChecked = false;
                    Cb_ExternalFixtures2.IsChecked = false;
                    Cb_InternalFixture.IsChecked = false;
                    Cb_InternalFixture2.IsChecked = false;
                    break;
                case 2:
                    Cb_BeltKeepRun.IsChecked = false;
                    Cb_BeltConveyorStop.IsChecked = false;
                    Cb_BeltToBelt.IsChecked = false;
                    Cb_ExternalFixtures.IsChecked = false;
                    Cb_ExternalFixtures2.IsChecked = false;
                    Cb_InternalFixture.IsChecked = false;
                    Cb_InternalFixture2.IsChecked = false;
                    break;
                case 3:
                    Cb_BeltKeepRun.IsChecked = false;
                    Cb_BeltConveyorStop.IsChecked = false;
                    Cb_BeltConveyorStep.IsChecked = false;
                    Cb_ExternalFixtures.IsChecked = false;
                    Cb_ExternalFixtures2.IsChecked = false;
                    Cb_InternalFixture.IsChecked = false;
                    Cb_InternalFixture2.IsChecked = false;
                    break;
                case 4:
                    Cb_BeltKeepRun.IsChecked = false;
                    Cb_BeltConveyorStop.IsChecked = false;
                    Cb_BeltConveyorStep.IsChecked = false;
                    Cb_BeltToBelt.IsChecked = false;
                    Cb_ExternalFixtures2.IsChecked = false;
                    Cb_InternalFixture.IsChecked = false;
                    Cb_InternalFixture2.IsChecked = false;
                    break;
                case 5:
                    Cb_BeltKeepRun.IsChecked = false;
                    Cb_BeltConveyorStop.IsChecked = false;
                    Cb_BeltConveyorStep.IsChecked = false;
                    Cb_ExternalFixtures.IsChecked = false;
                    Cb_BeltToBelt.IsChecked = false;
                    Cb_InternalFixture.IsChecked = false;
                    Cb_InternalFixture2.IsChecked = false;
                    break;

                case 6:
                    Cb_BeltKeepRun.IsChecked = false;
                    Cb_BeltConveyorStop.IsChecked = false;
                    Cb_BeltConveyorStep.IsChecked = false;
                    Cb_ExternalFixtures.IsChecked = false;
                    Cb_ExternalFixtures2.IsChecked = false;
                    Cb_BeltToBelt.IsChecked = false;
                    Cb_InternalFixture2.IsChecked = false;
                    break;
                case 7:
                    Cb_BeltKeepRun.IsChecked = false;
                    Cb_BeltConveyorStop.IsChecked = false;
                    Cb_BeltConveyorStep.IsChecked = false;
                    Cb_ExternalFixtures.IsChecked = false;
                    Cb_ExternalFixtures2.IsChecked = false;
                    Cb_InternalFixture.IsChecked = false;
                    Cb_BeltToBelt.IsChecked = false;
                    break;
                default:
                    break;
            }

        }

        /// <summary>
        /// 关闭安全门检知
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Cb_DoorTestClose_Checked(object sender, RoutedEventArgs e)
        {
            if (MainWindow.mainWindow.SafeWindow != null)
            {
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    MainWindow.mainWindow.SafeWindow.CloseShow();
                }));
            }
        }

        /// <summary>
        /// R轴寸动+
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Bt_MoveStraight_R_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisR.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_R.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_R.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_Z2.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_R.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_R.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_R.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_R.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;
                    bool ret = global.LCut.SwitchRCylinder(true, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("R轴夹紧气缸打开异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_R.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("R轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch
            {
                MessageBox.Show(Lang.T("R轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        /// <summary>
        ///  R轴寸动-
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Bt_MoveBurden_R_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int err = 0;
                nAxis = Convert.ToInt32(Cb_iAxisR.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_R.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_R.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_Z2.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_R.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_R.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_R.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_R.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;
                    bool ret = global.LCut.SwitchRCylinder(true, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("R轴夹紧气缸打开异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_R.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("R轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch
            {
                MessageBox.Show(Lang.T("R轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        ///  R轴相对运动+
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Bt_VMoveStraight_R_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                int err = 0;
                nAxis = Convert.ToInt32(Cb_iAxisR.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_R.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_R.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_Z2.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_R.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_R.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_R.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_R.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;
                    bool ret = global.LCut.SwitchRCylinder(true, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("R轴夹紧气缸打开异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    ret = global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("R轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch
            {
                MessageBox.Show(Lang.T("R轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        ///  R轴取消运动
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Bt_VMoveStraight_R_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisR.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }
        /// <summary>
        /// R轴相对运动-
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Bt_VMoveBurden_R_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisR.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_R.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_R.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_Z2.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_R.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_R.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_R.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_R.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;
                    bool ret = global.LCut.SwitchRCylinder(true, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("R轴夹紧气缸打开异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    ret = global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("R轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("R轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        /// <summary>
        ///  R轴取消运动
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Bt_VMoveBurden_R_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisR.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }
        /// <summary>
        ///   R轴回零
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Bt_Home_R_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisR.Text);

                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    HomeParameter parameter = new HomeParameter();
                    parameter.units = Convert.ToSingle(Tbx_UnitsH_R.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_LspeedH_R.Text);
                    parameter.speed = Convert.ToSingle(Tbx_SpeedH_R.Text);
                    parameter.acc = Convert.ToSingle(Tbx_AccelH_R.Text);
                    parameter.dec = Convert.ToSingle(Tbx_DecelH_R.Text);
                    parameter.creep = Convert.ToSingle(Tbx_CreepH_R.Text);
                    parameter.homeMode = home_mode;
                    bool ret = global.LCut.SwitchRCylinder(true, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("R轴夹紧气缸打开异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    ret = global.motion.Home(nAxis, parameter, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("R轴回零异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    if ((Seprays.Motion.Interface.MotionType)((int)global.Management.motionType) == Seprays.Motion.Interface.MotionType.GG)
                    {
                        global.motion.HomeWaitAxis(nAxis, ref err);
                    }
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("R轴回零异常！\r\n请检查回零参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// R轴绝对运动
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Bt_AbsMove_R_Click(object sender, RoutedEventArgs e)
        {
            float dst = 0;
            int err = 0;
            if (MotionTextBox == null)
            {
                return;
            }
            try
            {
                dst = Convert.ToSingle(MotionTextBox.Text);
            }
            catch
            {
                MessageBox.Show(Lang.T("请输入正确的位置"));
                return;
            }

            nAxis = Convert.ToInt32(Cb_iAxisR.Text);
            AxisParameter ap = new AxisParameter();
            ap.units = Convert.ToSingle(Tbx_Units_R.Text);
            ap.lsSpeed = Convert.ToSingle(Tbx_Lspeed_R.Text);
            //ap.speed = Convert.ToSingle(Tbx_Speed_Z2.Text);
            ap.speed = Convert.ToSingle(Tbx_ManualSpeed_R.Text);
            ap.acc = Convert.ToSingle(Tbx_Accel_R.Text);
            ap.dec = Convert.ToSingle(Tbx_Decel_R.Text);
            ap.sramp = Convert.ToSingle(Tbx_Sramp_R.Text);
            bool ret = global.LCut.SwitchRCylinder(true, ref err);
            if (!ret)
            {
                MessageBox.Show(Lang.T("R轴夹紧气缸打开异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!global.motion.Move(nAxis, ap, dst, true, ref err))
            {
                Common.Common.ShowMessageBox(err);
            }
            MotionTextBox.Focus();
            MotionTextBox = null;
        }

        private void Cb_iAxisR_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Tbx_SafeZ_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToDouble(Tbx_SafeZ.Text) > 0)
                {
                    Tbx_SafeZ.Text = "0";
                }
                if (Convert.ToDouble(Tbx_SafeZ.Text) < Convert.ToDouble(Tbx_RsLimit_Z.Text))
                {
                    Tbx_SafeZ.Text = Tbx_RsLimit_Z.Text;
                }
            }
            catch { }
        }

        private void Tbx_SafeZ2_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToDouble(Tbx_SafeZ2.Text) > 0)
                {
                    Tbx_SafeZ2.Text = "0";
                }
                if (Convert.ToDouble(Tbx_SafeZ2.Text) < Convert.ToDouble(Tbx_RsLimit_Z2.Text))
                {
                    Tbx_SafeZ2.Text = Tbx_RsLimit_Z2.Text;
                }
            }
            catch { }
        }

        private void Cb_LightTestClose_Checked(object sender, RoutedEventArgs e)
        {
            if (MainWindow.mainWindow.SafeWindow != null)
            {
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    MainWindow.mainWindow.SafeWindow.CloseShow();
                }));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MoveMouseLeave(object sender, MouseEventArgs e)
        {
            int err = 0;
            global.motion.StopAll(ref err, 2);
        }

        private void Bt_AbsMove_MX_Click(object sender, RoutedEventArgs e)
        {
            float dst = 0;
            int err = 0;
            if (MotionTextBox == null)
            {
                return;
            }
            try
            {
                dst = Convert.ToSingle(MotionTextBox.Text);
            }
            catch
            {
                MessageBox.Show(Lang.T("请输入正确的位置"));
                return;
            }

            nAxis = Convert.ToInt32(Cb_iAxisMX.Text);
            AxisParameter ap = new AxisParameter();
            ap.units = Convert.ToSingle(Tbx_Units_MX.Text);
            ap.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MX.Text);
            //ap.speed = Convert.ToSingle(Tbx_Speed_MX.Text);
            ap.speed = Convert.ToSingle(Tbx_ManualSpeed_MX.Text);
            ap.acc = Convert.ToSingle(Tbx_Accel_MX.Text);
            ap.dec = Convert.ToSingle(Tbx_Decel_MX.Text);
            ap.sramp = Convert.ToSingle(Tbx_Sramp_MX.Text);
            if (!global.motion.Move(nAxis, ap, dst, true, ref err))
            {
                Common.Common.ShowMessageBox(err);
            }
            MotionTextBox.Focus();
            MotionTextBox = null;
        }

        private void Bt_AbsMove_MY_Click(object sender, RoutedEventArgs e)
        {
            float dst = 0;
            int err = 0;
            if (MotionTextBox == null)
            {
                return;
            }
            try
            {
                dst = Convert.ToSingle(MotionTextBox.Text);
            }
            catch
            {
                MessageBox.Show(Lang.T("请输入正确的位置"));
                return;
            }

            nAxis = Convert.ToInt32(Cb_iAxisMY.Text);
            AxisParameter ap = new AxisParameter();
            ap.units = Convert.ToSingle(Tbx_Units_MY.Text);
            ap.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MY.Text);
            //ap.speed = Convert.ToSingle(Tbx_Speed_MY.Text);
            ap.speed = Convert.ToSingle(Tbx_ManualSpeed_MY.Text);
            ap.acc = Convert.ToSingle(Tbx_Accel_MY.Text);
            ap.dec = Convert.ToSingle(Tbx_Decel_MY.Text);
            ap.sramp = Convert.ToSingle(Tbx_Sramp_MY.Text);
            if (!global.motion.Move(nAxis, ap, dst, true, ref err))
            {
                Common.Common.ShowMessageBox(err);
            }
            MotionTextBox.Focus();
            MotionTextBox = null;
        }

        private void Bt_AbsMove_MZ_Click(object sender, RoutedEventArgs e)
        {
            float dst = 0;
            int err = 0;
            if (MotionTextBox == null)
            {
                return;
            }
            try
            {
                dst = Convert.ToSingle(MotionTextBox.Text);
            }
            catch
            {
                MessageBox.Show(Lang.T("请输入正确的位置"));
                return;
            }

            nAxis = Convert.ToInt32(Cb_iAxisMZ.Text);
            AxisParameter ap = new AxisParameter();
            ap.units = Convert.ToSingle(Tbx_Units_MZ.Text);
            ap.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MZ.Text);
            //ap.speed = Convert.ToSingle(Tbx_Speed_MZ.Text);
            ap.speed = Convert.ToSingle(Tbx_ManualSpeed_MZ.Text);
            ap.acc = Convert.ToSingle(Tbx_Accel_MZ.Text);
            ap.dec = Convert.ToSingle(Tbx_Decel_MZ.Text);
            ap.sramp = Convert.ToSingle(Tbx_Sramp_MZ.Text);
            if (!global.motion.Move(nAxis, ap, dst, true, ref err))
            {
                Common.Common.ShowMessageBox(err);
            }
            MotionTextBox.Focus();
            MotionTextBox = null;
        }

        private void Bt_AbsMove_MR_Click(object sender, RoutedEventArgs e)
        {
            float dst = 0;
            int err = 0;
            if (MotionTextBox == null)
            {
                return;
            }
            try
            {
                dst = Convert.ToSingle(MotionTextBox.Text);
            }
            catch
            {
                MessageBox.Show(Lang.T("请输入正确的位置"));
                return;
            }

            nAxis = Convert.ToInt32(Cb_iAxisMR.Text);
            AxisParameter ap = new AxisParameter();
            ap.units = Convert.ToSingle(Tbx_Units_MR.Text);
            ap.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MR.Text);
            //ap.speed = Convert.ToSingle(Tbx_Speed_MR.Text);
            ap.speed = Convert.ToSingle(Tbx_ManualSpeed_MR.Text);
            ap.acc = Convert.ToSingle(Tbx_Accel_MR.Text);
            ap.dec = Convert.ToSingle(Tbx_Decel_MR.Text);
            ap.sramp = Convert.ToSingle(Tbx_Sramp_MR.Text);
            if (!global.motion.Move(nAxis, ap, dst, true, ref err))
            {
                Common.Common.ShowMessageBox(err);
            }
            MotionTextBox.Focus();
            MotionTextBox = null;
        }

        private void Bt_AbsMove_CJ_Click(object sender, RoutedEventArgs e)
        {
            float dst = 0;
            int err = 0;
            if (MotionTextBox == null)
            {
                return;
            }
            try
            {
                dst = Convert.ToSingle(MotionTextBox.Text);
            }
            catch
            {
                MessageBox.Show(Lang.T("请输入正确的位置"));
                return;
            }

            nAxis = Convert.ToInt32(Cb_iAxisCJ.Text);
            AxisParameter ap = new AxisParameter();
            ap.units = Convert.ToSingle(Tbx_Units_CJ.Text);
            ap.lsSpeed = Convert.ToSingle(Tbx_Lspeed_CJ.Text);
            //ap.speed = Convert.ToSingle(Tbx_Speed_CJ.Text);
            ap.speed = Convert.ToSingle(Tbx_ManualSpeed_CJ.Text);
            ap.acc = Convert.ToSingle(Tbx_Accel_CJ.Text);
            ap.dec = Convert.ToSingle(Tbx_Decel_CJ.Text);
            ap.sramp = Convert.ToSingle(Tbx_Sramp_CJ.Text);
            if (!global.motion.Move(nAxis, ap, dst, true, ref err))
            {
                Common.Common.ShowMessageBox(err);
            }
            MotionTextBox.Focus();
            MotionTextBox = null;
        }

        private void Bt_AbsMove_IY_Click(object sender, RoutedEventArgs e)
        {
            float dst = 0;
            int err = 0;
            if (MotionTextBox == null)
            {
                return;
            }
            try
            {
                dst = Convert.ToSingle(MotionTextBox.Text);
            }
            catch
            {
                MessageBox.Show(Lang.T("请输入正确的位置"));
                return;
            }

            nAxis = Convert.ToInt32(Cb_iAxisIY.Text);
            AxisParameter ap = new AxisParameter();
            ap.units = Convert.ToSingle(Tbx_Units_IY.Text);
            ap.lsSpeed = Convert.ToSingle(Tbx_Lspeed_IY.Text);
            //ap.speed = Convert.ToSingle(Tbx_Speed_IY.Text);
            ap.speed = Convert.ToSingle(Tbx_ManualSpeed_IY.Text);
            ap.acc = Convert.ToSingle(Tbx_Accel_IY.Text);
            ap.dec = Convert.ToSingle(Tbx_Decel_IY.Text);
            ap.sramp = Convert.ToSingle(Tbx_Sramp_IY.Text);
            if (!global.motion.Move(nAxis, ap, dst, true, ref err))
            {
                Common.Common.ShowMessageBox(err);
            }
            MotionTextBox.Focus();
            MotionTextBox = null;
        }

        private void Bt_AbsMove_OY_Click(object sender, RoutedEventArgs e)
        {
            float dst = 0;
            int err = 0;
            if (MotionTextBox == null)
            {
                return;
            }
            try
            {
                dst = Convert.ToSingle(MotionTextBox.Text);
            }
            catch
            {
                MessageBox.Show(Lang.T("请输入正确的位置"));
                return;
            }

            nAxis = Convert.ToInt32(Cb_iAxisOY.Text);
            AxisParameter ap = new AxisParameter();
            ap.units = Convert.ToSingle(Tbx_Units_OY.Text);
            ap.lsSpeed = Convert.ToSingle(Tbx_Lspeed_OY.Text);
            //ap.speed = Convert.ToSingle(Tbx_Speed_OY.Text);
            ap.speed = Convert.ToSingle(Tbx_ManualSpeed_OY.Text);
            ap.acc = Convert.ToSingle(Tbx_Accel_OY.Text);
            ap.dec = Convert.ToSingle(Tbx_Decel_OY.Text);
            ap.sramp = Convert.ToSingle(Tbx_Sramp_OY.Text);
            if (!global.motion.Move(nAxis, ap, dst, true, ref err))
            {
                Common.Common.ShowMessageBox(err);
            }
            MotionTextBox.Focus();
            MotionTextBox = null;
        }

        private void Bt_GetCurrentPosition_X2_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            bool runstate = false;
            float curpos = 0;
            nAxis = Convert.ToInt32(Cb_iAxisX2.Text);
            if (nAxis != -1)
            {
                if (MotionTextBox == null)
                {
                    return;
                }

                global.motion.IsStop(nAxis, ref runstate, ref err);
                if (!runstate)
                {
                    MessageBox.Show(Lang.T("当前轴未停止，请在轴停止后操作！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                    return;
                }
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                MotionTextBox.Text = curpos.ToString("f3");
            }

            MotionTextBox.Focus();
            MotionTextBox = null;

        }

        private void Bt_GetCurrentPosition_Y1_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            bool runstate = false;
            float curpos = 0;
            nAxis = Convert.ToInt32(Cb_iAxisY1.Text);
            if (nAxis != -1)
            {
                if (MotionTextBox == null)
                {
                    return;
                }

                global.motion.IsStop(nAxis, ref runstate, ref err);
                if (!runstate)
                {
                    MessageBox.Show(Lang.T("当前轴未停止，请在轴停止后操作！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                    return;
                }
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                MotionTextBox.Text = curpos.ToString("f3");
            }

            MotionTextBox.Focus();
            MotionTextBox = null;

        }

        private void Bt_GetCurrentPosition_Y2_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            bool runstate = false;
            float curpos = 0;
            nAxis = Convert.ToInt32(Cb_iAxisY2.Text);
            if (nAxis != -1)
            {
                if (MotionTextBox == null)
                {
                    return;
                }

                global.motion.IsStop(nAxis, ref runstate, ref err);
                if (!runstate)
                {
                    MessageBox.Show(Lang.T("当前轴未停止，请在轴停止后操作！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                    return;
                }
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                MotionTextBox.Text = curpos.ToString("f3");
            }

            MotionTextBox.Focus();
            MotionTextBox = null;

        }

        private void Bt_GetCurrentPosition_Z_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            bool runstate = false;
            float curpos = 0;
            nAxis = Convert.ToInt32(Cb_iAxisZ.Text);
            if (nAxis != -1)
            {
                if (MotionTextBox == null)
                {
                    return;
                }

                global.motion.IsStop(nAxis, ref runstate, ref err);
                if (!runstate)
                {
                    MessageBox.Show(Lang.T("当前轴未停止，请在轴停止后操作！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                    return;
                }
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                MotionTextBox.Text = curpos.ToString("f3");
            }

            MotionTextBox.Focus();
            MotionTextBox = null;

        }

        private void Bt_GetCurrentPosition_Z2_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            bool runstate = false;
            float curpos = 0;
            nAxis = Convert.ToInt32(Cb_iAxisZ2.Text);
            if (nAxis != -1)
            {
                if (MotionTextBox == null)
                {
                    return;
                }

                global.motion.IsStop(nAxis, ref runstate, ref err);
                if (!runstate)
                {
                    MessageBox.Show(Lang.T("当前轴未停止，请在轴停止后操作！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                    return;
                }
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                MotionTextBox.Text = curpos.ToString("f3");
            }

            MotionTextBox.Focus();
            MotionTextBox = null;

        }

        private void Bt_GetCurrentPosition_R_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            bool runstate = false;
            float curpos = 0;
            nAxis = Convert.ToInt32(Cb_iAxisR.Text);
            if (nAxis != -1)
            {
                if (MotionTextBox == null)
                {
                    return;
                }

                global.motion.IsStop(nAxis, ref runstate, ref err);
                if (!runstate)
                {
                    MessageBox.Show(Lang.T("当前轴未停止，请在轴停止后操作！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                    return;
                }
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                MotionTextBox.Text = curpos.ToString("f3");
            }

            MotionTextBox.Focus();
            MotionTextBox = null;

        }

        private void Bt_GetCurrentPosition_MX_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            bool runstate = false;
            float curpos = 0;
            nAxis = Convert.ToInt32(Cb_iAxisMX.Text);
            if (nAxis != -1)
            {
                if (MotionTextBox == null)
                {
                    return;
                }

                global.motion.IsStop(nAxis, ref runstate, ref err);
                if (!runstate)
                {
                    MessageBox.Show(Lang.T("当前轴未停止，请在轴停止后操作！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                    return;
                }
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                MotionTextBox.Text = curpos.ToString("f3");
            }

            MotionTextBox.Focus();
            MotionTextBox = null;

        }

        private void Bt_GetCurrentPosition_MY_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            bool runstate = false;
            float curpos = 0;
            nAxis = Convert.ToInt32(Cb_iAxisMY.Text);
            if (nAxis != -1)
            {
                if (MotionTextBox == null)
                {
                    return;
                }

                global.motion.IsStop(nAxis, ref runstate, ref err);
                if (!runstate)
                {
                    MessageBox.Show(Lang.T("当前轴未停止，请在轴停止后操作！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                    return;
                }
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                MotionTextBox.Text = curpos.ToString("f3");
            }

            MotionTextBox.Focus();
            MotionTextBox = null;

        }

        private void Bt_GetCurrentPosition_MZ_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            bool runstate = false;
            float curpos = 0;
            nAxis = Convert.ToInt32(Cb_iAxisMZ.Text);
            if (nAxis != -1)
            {
                if (MotionTextBox == null)
                {
                    return;
                }

                global.motion.IsStop(nAxis, ref runstate, ref err);
                if (!runstate)
                {
                    MessageBox.Show(Lang.T("当前轴未停止，请在轴停止后操作！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                    return;
                }
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                MotionTextBox.Text = curpos.ToString("f3");
            }

            MotionTextBox.Focus();
            MotionTextBox = null;

        }

        private void Bt_GetCurrentPosition_MR_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            bool runstate = false;
            float curpos = 0;
            nAxis = Convert.ToInt32(Cb_iAxisMR.Text);
            if (nAxis != -1)
            {
                if (MotionTextBox == null)
                {
                    return;
                }

                global.motion.IsStop(nAxis, ref runstate, ref err);
                if (!runstate)
                {
                    MessageBox.Show(Lang.T("当前轴未停止，请在轴停止后操作！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                    return;
                }
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                MotionTextBox.Text = curpos.ToString("f3");
            }

            MotionTextBox.Focus();
            MotionTextBox = null;

        }

        private void Bt_GetCurrentPosition_CJ_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            bool runstate = false;
            float curpos = 0;
            nAxis = Convert.ToInt32(Cb_iAxisCJ.Text);
            if (nAxis != -1)
            {
                if (MotionTextBox == null)
                {
                    return;
                }

                global.motion.IsStop(nAxis, ref runstate, ref err);
                if (!runstate)
                {
                    MessageBox.Show(Lang.T("当前轴未停止，请在轴停止后操作！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                    return;
                }
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                MotionTextBox.Text = curpos.ToString("f3");
            }

            MotionTextBox.Focus();
            MotionTextBox = null;

        }

        private void Bt_GetCurrentPosition_IY_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            bool runstate = false;
            float curpos = 0;
            nAxis = Convert.ToInt32(Cb_iAxisIY.Text);
            if (nAxis != -1)
            {
                if (MotionTextBox == null)
                {
                    return;
                }

                global.motion.IsStop(nAxis, ref runstate, ref err);
                if (!runstate)
                {
                    MessageBox.Show(Lang.T("当前轴未停止，请在轴停止后操作！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                    return;
                }
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                MotionTextBox.Text = curpos.ToString("f3");
            }

            MotionTextBox.Focus();
            MotionTextBox = null;

        }

        private void Bt_GetCurrentPosition_OY_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            bool runstate = false;
            float curpos = 0;
            nAxis = Convert.ToInt32(Cb_iAxisOY.Text);
            if (nAxis != -1)
            {
                if (MotionTextBox == null)
                {
                    return;
                }

                global.motion.IsStop(nAxis, ref runstate, ref err);
                if (!runstate)
                {
                    MessageBox.Show(Lang.T("当前轴未停止，请在轴停止后操作！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                    return;
                }
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                MotionTextBox.Text = curpos.ToString("f3");
            }

            MotionTextBox.Focus();
            MotionTextBox = null;

        }



     
        private void gridMesSetting_Loaded(object sender, RoutedEventArgs e)
        {
            // 动态创建用户控件并应用多语言热切换适配
            //var FORVIA_FKS_UI = new FORVIA_FKS_UI();
            //gridMesSetting.Children.Add(FORVIA_FKS_UI);
            var mesUI = global.mes.GetMesUI();
            ZMSYSTEM.MES.MesViewLocalization.AttachFrame(gridMesSetting);
            ZMSYSTEM.MES.MesViewLocalization.Apply(mesUI);
            gridMesSetting.Navigate(mesUI);
            //this.Content = gridMesSetting;
        }

        private void Tb_SlowDownDistance_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToDouble(Tb_SlowDownDistance.Text) < 1)
                {
                    Tb_SlowDownDistance.Text = "1";
                }
                if (Convert.ToDouble(Tb_SlowDownDistance.Text) > 5)
                {
                    Tb_SlowDownDistance.Text = "5";
                }
            }
            catch { }
        }

        private void Cb_DoorTestClose_Unchecked(object sender, RoutedEventArgs e)
        {
            global.systemParameter.DoorTestClose = false;
            global.systemParameter.DoorTestCloseSystem = false;
            Cb_DoorTestCloseSystem.IsChecked = false;
        }

        private void Cb_LightTestClose_Unchecked(object sender, RoutedEventArgs e)
        {
            global.systemParameter.LightTestClose = false;
            global.systemParameter.LightTestCloseSystem = false;
            Cb_LightTestCloseSystem.IsChecked = false;
        }

        #region NG拉带
        private void Bt_MoveStraight_NG_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisNG.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_NG.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_NG.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_NG.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_NG.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_NG.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_NG.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_NG.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("NG轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("NG轴异常！\r\n异常信息:"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void Bt_MoveBurden_NG_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisNG.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_NG.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_NG.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_NG.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_NG.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_NG.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_NG.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_NG.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("NG轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("NG轴异常！\r\n异常信息:"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_NG_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisNG.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_NG.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_NG.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_NG.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_NG.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_NG.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_NG.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("NG轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("NG轴异常！\r\n异常信息:"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_NG_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisNG.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_VMoveBurden_NG_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisNG.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_NG.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_NG.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_NG.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_NG.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_NG.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_NG.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("NG轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("NG轴异常！\r\n异常信息:"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveBurden_NG_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisNG.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_Home_NG_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisNG.Text);
                int err = 0;
                global.motion.SetPosition(nAxis, 0, ref err);
            }
            catch
            {
                MessageBox.Show(Lang.T("NG轴异常！\r\n异常信息:"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region 废料拉带
        private void Bt_MoveStraight_WX_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisWX.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_WX.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_WX.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_WX.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_WX.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_WX.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_WX.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_WX.Text), false, ref err);

                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("废料拉带轴异常！\r\n异常信息:"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_MoveBurden_WX_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisWX.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_WX.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_WX.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_WX.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_WX.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_WX.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_WX.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;


                    global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_WX.Text), false, ref err);

                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("废料拉带轴异常！\r\n异常信息:"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_WX_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisWX.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_WX.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_WX.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_WX.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_WX.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_WX.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_WX.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;


                    global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);

                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("NG轴异常！\r\n异常信息:"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_WX_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisWX.Text);
            int err = 0;

            global.motion.Stop(nAxis, ref err, 2);

        }

        private void Bt_VMoveBurden_WX_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisWX.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_WX.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_WX.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_WX.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_WX.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_WX.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_WX.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;


                    global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);

                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("废料拉带轴异常！\r\n异常信息:"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveBurden_WX_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisWX.Text);
            int err = 0;

            global.motion.Stop(nAxis, ref err, 2);

        }

        private void Bt_Home_WX_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisWX.Text);
                int err = 0;
                global.motion.SetPosition(nAxis, 0, ref err);

            }
            catch
            {
                MessageBox.Show(Lang.T("废料拉带轴异常！\r\n异常信息:"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        #endregion

        #region 进出料形态设置
        private void Cb_Discharge_Pulling_Enable_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_Discharge_Pulling_Enable.IsFocused)
            {
                Cb_Discharge_Track_Enable.IsChecked = false;
                global.systemIO.Axis.iAxisOY.Enable = false;
                global.systemParameter.iAxisOY = -1;
                TabOY.Visibility = Visibility.Collapsed;
            }
        }

        private void Cb_Discharge_Pulling_Enable_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Cb_Discharge_Pulling_Enable.IsFocused)
            {
                Cb_Discharge_Track_Enable.IsChecked = true;
                global.systemIO.Axis.iAxisOY.Enable = true;
                global.systemParameter.iAxisOY = global.systemIO.Axis.iAxisOY.Index;
                TabOY.Visibility = Visibility.Visible;
            }
        }

        private void Cb_Discharge_Track_Enable_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_Discharge_Track_Enable.IsFocused)
            {
                Cb_Discharge_Pulling_Enable.IsChecked = false;
                global.systemIO.Axis.iAxisOY.Enable = true;
                global.systemParameter.iAxisOY = global.systemIO.Axis.iAxisOY.Index;
                TabOY.Visibility = Visibility.Visible;
            }
        }

        private void Cb_Discharge_Track_Enable_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Cb_Discharge_Track_Enable.IsFocused)
            {
                Cb_Discharge_Pulling_Enable.IsChecked = true;
                global.systemIO.Axis.iAxisOY.Enable = false;
                global.systemParameter.iAxisOY = -1;
                TabOY.Visibility = Visibility.Collapsed;
            }
        }

        private void Cb_NG_Pull_Enable_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_NG_Pull_Enable.IsFocused)
            {
                global.systemIO.Axis.iAxisNG.Enable = true;
                global.systemParameter.iAxisNG = global.systemIO.Axis.iAxisNG.Index;
                TabOY.Visibility = Visibility.Visible;
            }
        }

        private void Cb_NG_Pull_Enable_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Cb_NG_Pull_Enable.IsFocused)
            {
                global.systemIO.Axis.iAxisNG.Enable = false;
                global.systemParameter.iAxisNG = -1;
                TabOY.Visibility = Visibility.Collapsed;
            }
        }

        private void Cb_NG_X_Enable_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void Cb_NG_X_Enable_Unchecked(object sender, RoutedEventArgs e)
        {

        }

        private void Cb_Waste_Pull_Enable_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void Cb_Waste_Pull_Enable_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Cb_Waste_Pull_Enable.IsFocused)
            {
                global.systemIO.Axis.iAxisWX.Enable = false;
                global.systemParameter.iAxisWX = -1;
                TabWX.Visibility = Visibility.Collapsed;
            }
        }

        #endregion

        #region 切割方向限制
        private void Cb_LeftToRight_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_LeftToRight.IsFocused)
            {
                Cb_RightToLeft.IsChecked = false;
            }
        }

        private void Cb_RightToLeft_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_RightToLeft.IsFocused)
            {
                Cb_LeftToRight.IsChecked = false;
            }
        }
        private void Cb_BottomToTop_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_BottomToTop.IsFocused)
            {
                Cb_TopToBottom.IsChecked = false;
            }
        }
        private void Cb_TopToBottom_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_TopToBottom.IsFocused)
            {
                Cb_BottomToTop.IsChecked = false;
            }
        }

        #endregion

        private void Cb_CoverPlate_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_CoverPlate.IsFocused)
            {
                if ((bool)Cb_SinglePlatMode.IsChecked)
                {
                    Cb_CoverPlate.IsChecked = false;
                    MessageBox.Show(Lang.T("当前是双台版单一模式，不能开启盖板功能，请确认！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
        }

        private void Cb_CoverPlate_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Cb_CoverPlate.IsFocused)
            {
                int err = 0;
                if (!global.LPlat.IsClose() || (global.RPlat != null && !global.RPlat.IsClose()))
                {
                    MessageResult result = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("当前盖板处于打开状态，点击 确认按钮 后将关闭盖板，点击 取消按钮 不做处理。请确认！"), MessageButton.YesNo);
                    if (result.Type == ResultType.Yes)
                    {
                        bool ret = global.LPlat.CoverCloseTask(ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (global.RPlat != null)
                        {
                            ret = global.RPlat.CoverClose(ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        ret = global.LPlat.WaitCoverCloseTask(ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                        return;
                    ERR:
                        string msg = Common.Common.GetErrDescription(err);
                        Cb_CoverPlate.IsChecked = true;
                        Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageLevel.Warn);
                    }
                }


            }
        }

        /// <summary>
        /// 扫码枪串口连接
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Cb_Com_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_Com.IsFocused)
            {
                Cb_IP.IsChecked = false;
            }
        }

        private void Cb_Com_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Cb_Com.IsFocused)
            {
                Cb_Com.IsChecked = false;
            }
        }

        private void Cb_IP_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_IP.IsFocused)
            {
                Cb_Com.IsChecked = false;
            }
        }

        private void Cb_IP_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Cb_IP.IsFocused)
            {
                Cb_IP.IsChecked = false;
            }
        }

        private void Cb_Scan_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_Scan.IsFocused)
            {
                Cb_CCD.IsChecked = false;
            }
        }

        private void Cb_Scan_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Cb_Scan.IsFocused)
            {
                Cb_Scan.IsChecked = false;
            }

        }

        private void Btn_Activate_Click(object sender, RoutedEventArgs e)
        {
            Activation activation = new Activation(global.Type, global.Date);
            bool? result = activation.ShowDialog();
            if (result != true)
            {
                activation.Close();
            }

        }

        private void Tb_ReturnDst_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToDouble(Tb_ReturnDst.Text) < 0)
                {
                    Tb_ReturnDst.Text = "0.00";
                }
                if (Convert.ToDouble(Tb_ReturnDst.Text) > 10)
                {
                    Tb_ReturnDst.Text = "10.00";
                }
            }
            catch { }
        }

        private void Cb_ManualMode_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_ManualMode.IsFocused)
            {
                Cb_LRConsistency.IsChecked = false;
                global.systemParameter.LRConsistency = false;
            }
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            if (dpTimer != null)
            {
                dpTimer.Stop();
                dpTimer.Tick -= Dptimer_Tick;
            }
            if (dpTimerIO != null)
            {
                dpTimerIO.Stop();
                dpTimerIO.Tick -= DpTimerIO_Tick;
            }
            parameterWindow = null;
            //MainWindow.mainWindow.parameterWindow = null;
            Common.PublicModelMethod.FlushMemory();
        }

        #region 移载X2轴
        private void Bt_MoveStraight_MX2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;
                nAxis = Convert.ToInt32(Cb_iAxisMX2.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_MX2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MX2.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_MX.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MX2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_MX2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_MX2.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_MX2.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_MX2.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("MX轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_MoveBurden_MX2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;
                nAxis = Convert.ToInt32(Cb_iAxisMX2.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_MX2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MX2.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_MX.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MX2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_MX2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_MX2.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_MX2.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_MX2.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("MX轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_MX2_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;
                nAxis = Convert.ToInt32(Cb_iAxisMX2.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_MX2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MX2.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_MX.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MX2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_MX2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_MX2.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_MX2.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("移载X轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_MX2_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisMX2.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_VMoveBurden_MX2_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;
                nAxis = Convert.ToInt32(Cb_iAxisMX2.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_MX2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MX2.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_MX.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MX2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_MX2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_MX2.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_MX2.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("移载X轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveBurden_MX2_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisMX2.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_Home_MX2_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                bool ret = CheckZAxisRaised();
                if (!ret) return;
                nAxis = Convert.ToInt32(Cb_iAxisMX2.Text);
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    HomeParameter parameter = new HomeParameter();
                    parameter.units = Convert.ToSingle(Tbx_UnitsH_MX2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_LspeedH_MX2.Text);
                    parameter.speed = Convert.ToSingle(Tbx_SpeedH_MX2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_AccelH_MX2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_DecelH_MX2.Text);
                    parameter.creep = Convert.ToSingle(Tbx_CreepH_MX2.Text);
                    parameter.homeMode = home_mode;//home_mode

                    global.motion.SetDatumIn(nAxis, global.systemIO.Input.DatumInMX2.index, ref err);
                    if (global.systemIO.Input.FwdInMX2.enable)
                    {
                        global.motion.SetFwdIn(nAxis, global.systemIO.Input.FwdInMX2.index, ref err);
                    }
                    else
                    {
                        global.motion.SetFwdIn(nAxis, -1, ref err);
                    }
                    if (global.systemIO.Input.RevInMX2.enable)
                    {
                        global.motion.SetRevIn(nAxis, global.systemIO.Input.RevInMX2.index, ref err);
                    }
                    else
                    {
                        global.motion.SetRevIn(nAxis, -1, ref err);
                    }
                    ret = global.motion.Home(nAxis, parameter, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("MX轴回零异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    if ((Seprays.Motion.Interface.MotionType)((int)global.Management.motionType) == Seprays.Motion.Interface.MotionType.GG)
                    {
                        global.motion.HomeWaitAxis(nAxis, ref err);
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴回零异常！\r\n请检查回零参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_AbsMove_MX2_Click(object sender, RoutedEventArgs e)
        {
            float dst = 0;
            int err = 0;
            if (MotionTextBox == null)
            {
                return;
            }
            try
            {
                dst = Convert.ToSingle(MotionTextBox.Text);
            }
            catch
            {
                MessageBox.Show(Lang.T("请输入正确的位置"));
                return;
            }

            nAxis = Convert.ToInt32(Cb_iAxisMX2.Text);
            AxisParameter ap = new AxisParameter();
            ap.units = Convert.ToSingle(Tbx_Units_MX2.Text);
            ap.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MX2.Text);
            //ap.speed = Convert.ToSingle(Tbx_Speed_MX.Text);
            ap.speed = Convert.ToSingle(Tbx_ManualSpeed_MX2.Text);
            ap.acc = Convert.ToSingle(Tbx_Accel_MX2.Text);
            ap.dec = Convert.ToSingle(Tbx_Decel_MX2.Text);
            ap.sramp = Convert.ToSingle(Tbx_Sramp_MX2.Text);
            if (!global.motion.Move(nAxis, ap, dst, true, ref err))
            {
                Common.Common.ShowMessageBox(err);
            }
            MotionTextBox.Focus();
            MotionTextBox = null;
        }

        private void Bt_GetCurrentPosition_MX2_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            bool runstate = false;
            float curpos = 0;
            nAxis = Convert.ToInt32(Cb_iAxisMX2.Text);
            if (nAxis != -1)
            {
                if (MotionTextBox == null)
                {
                    return;
                }

                global.motion.IsStop(nAxis, ref runstate, ref err);
                if (!runstate)
                {
                    MessageBox.Show(Lang.T("当前轴未停止，请在轴停止后操作！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                    return;
                }
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                MotionTextBox.Text = curpos.ToString("f3");
            }

            MotionTextBox.Focus();
            MotionTextBox = null;
        }
        private void Tbx_RsLimit_MX2_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetRsLimit(Convert.ToInt32(Cb_iAxisMX2.Text), Convert.ToSingle(Tbx_RsLimit_MX2.Text), ref err);
            }
            catch { }
        }

        private void Tbx_FsLimit_MX2_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetFsLimit(Convert.ToInt32(Cb_iAxisMX2.Text), Convert.ToSingle(Tbx_FsLimit_MX2.Text), ref err);
            }
            catch { }
        }
        #endregion

        #region 移载Z2轴
        private void Bt_MoveStraight_MZ2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisMZ2.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_MZ2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MZ2.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_MZ.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MZ2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_MZ2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_MZ2.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_MZ2.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_MZ2.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("MZ轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_MoveBurden_MZ2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisMZ2.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_MZ2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MZ2.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_MZ.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MZ2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_MZ2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_MZ2.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_MZ2.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_MZ2.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("MZ轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_MZ2_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisMZ2.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_MZ2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MZ2.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_MZ.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MZ2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_MZ2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_MZ2.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_MZ2.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("MZ轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_MZ2_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisMZ2.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_VMoveBurden_MZ2_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisMZ2.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_MZ2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MZ2.Text);
                    //parameter.speed = Convert.ToSingle(Tbx_Speed_MZ.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_MZ2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_MZ2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_MZ2.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_MZ2.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("MZ轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveBurden_MZ2_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisMZ2.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_Home_MZ2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisMZ2.Text);
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    HomeParameter parameter = new HomeParameter();
                    parameter.units = Convert.ToSingle(Tbx_UnitsH_MZ2.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_LspeedH_MZ2.Text);
                    parameter.speed = Convert.ToSingle(Tbx_SpeedH_MZ2.Text);
                    parameter.acc = Convert.ToSingle(Tbx_AccelH_MZ2.Text);
                    parameter.dec = Convert.ToSingle(Tbx_DecelH_MZ2.Text);
                    parameter.creep = Convert.ToSingle(Tbx_CreepH_MZ2.Text);
                    parameter.homeMode = home_mode;// home_mode;

                    global.motion.SetDatumIn(nAxis, global.systemIO.Input.DatumInMZ2.index, ref err);
                    if (global.systemIO.Input.FwdInMZ2.enable)
                    {
                        global.motion.SetFwdIn(nAxis, global.systemIO.Input.FwdInMZ2.index, ref err);
                    }
                    else
                    {
                        global.motion.SetFwdIn(nAxis, -1, ref err);
                    }
                    if (global.systemIO.Input.RevInMZ2.enable)
                    {
                        global.motion.SetRevIn(nAxis, global.systemIO.Input.RevInMZ2.index, ref err);
                    }
                    else
                    {
                        global.motion.SetRevIn(nAxis, -1, ref err);
                    }

                    bool ret = global.motion.Home(nAxis, parameter, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("MZ轴回零异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    if ((Seprays.Motion.Interface.MotionType)((int)global.Management.motionType) == Seprays.Motion.Interface.MotionType.GG)
                    {
                        global.motion.HomeWaitAxis(nAxis, ref err);
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("MZ轴回零异常！\r\n异常信息:"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_AbsMove_MZ2_Click(object sender, RoutedEventArgs e)
        {
            float dst = 0;
            int err = 0;
            if (MotionTextBox == null)
            {
                return;
            }
            try
            {
                dst = Convert.ToSingle(MotionTextBox.Text);
            }
            catch
            {
                MessageBox.Show(Lang.T("请输入正确的位置"));
                return;
            }

            nAxis = Convert.ToInt32(Cb_iAxisMZ2.Text);
            AxisParameter ap = new AxisParameter();
            ap.units = Convert.ToSingle(Tbx_Units_MZ2.Text);
            ap.lsSpeed = Convert.ToSingle(Tbx_Lspeed_MZ2.Text);
            //ap.speed = Convert.ToSingle(Tbx_Speed_MZ.Text);
            ap.speed = Convert.ToSingle(Tbx_ManualSpeed_MZ2.Text);
            ap.acc = Convert.ToSingle(Tbx_Accel_MZ2.Text);
            ap.dec = Convert.ToSingle(Tbx_Decel_MZ2.Text);
            ap.sramp = Convert.ToSingle(Tbx_Sramp_MZ2.Text);
            if (!global.motion.Move(nAxis, ap, dst, true, ref err))
            {
                Common.Common.ShowMessageBox(err);
            }
            MotionTextBox.Focus();
            MotionTextBox = null;
        }

        private void Bt_GetCurrentPosition_MZ2_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            bool runstate = false;
            float curpos = 0;
            nAxis = Convert.ToInt32(Cb_iAxisMZ2.Text);
            if (nAxis != -1)
            {
                if (MotionTextBox == null)
                {
                    return;
                }

                global.motion.IsStop(nAxis, ref runstate, ref err);
                if (!runstate)
                {
                    MessageBox.Show(Lang.T("当前轴未停止，请在轴停止后操作！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                    return;
                }
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                MotionTextBox.Text = curpos.ToString("f3");
            }

            MotionTextBox.Focus();
            MotionTextBox = null;
        }

        private void Tbx_RsLimit_MZ2_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetRsLimit(Convert.ToInt32(Cb_iAxisMZ2.Text), Convert.ToSingle(Tbx_RsLimit_MZ2.Text), ref err);
            }
            catch { }
        }

        private void Tbx_FsLimit_MZ2_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetFsLimit(Convert.ToInt32(Cb_iAxisMZ2.Text), Convert.ToSingle(Tbx_FsLimit_MZ2.Text), ref err);
            }
            catch { }
        }

        #endregion

        #region 入料拉带轴2
        private void Bt_MoveStraight_IX2_Click(object sender, RoutedEventArgs e)
        {
            //try
            //{
            //    nAxis = Convert.ToInt32(Cb_iAxisIX2.Text);
            //    dir = 1;
            //    if (global.motion.Handle != (IntPtr)0)
            //    {
            //        int err = 0;
            //        AxisParameter parameter = new AxisParameter();
            //        parameter.units = Convert.ToSingle(Tbx_Units_IX2.Text);
            //        parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_IX2.Text);
            //        //parameter.speed = Convert.ToSingle(Tbx_Speed_IX.Text);
            //        parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_IX2.Text);
            //        parameter.acc = Convert.ToSingle(Tbx_Accel_IX2.Text);
            //        parameter.dec = Convert.ToSingle(Tbx_Decel_IX2.Text);
            //        parameter.sramp = Convert.ToSingle(Tbx_Sramp_IX2.Text);
            //        if (parameter.speed <= 0) parameter.speed = 1;

            //        bool ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_IX2.Text), false, ref err);
            //        if (!ret)
            //        {
            //            MessageBox.Show(System.Windows.Application.Current.Resources["IX_AXIS_FAULT"] as string + global.motion.GetErrDescription(err), Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
            //        }
            //    }
            //    else
            //    {
            //        MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
            //    }
            //}
            //catch
            //{
            //    MessageBox.Show(System.Windows.Application.Current.Resources["IX_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
            //}
        }

        private void Bt_MoveBurden_IX2_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Bt_VMoveStraight_IX2_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void Bt_VMoveStraight_IX2_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {

        }

        private void Bt_VMoveBurden_IX2_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void Bt_VMoveBurden_IX2_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {

        }

        private void Bt_Home_IX2_Click(object sender, RoutedEventArgs e)
        {

        }
        #endregion
        #region 回流轨道
        /// <summary>
        /// 寸动+
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Bt_MoveStraight_RF_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisRF.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_RF.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_RF.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_RF.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_RF.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_RF.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_RF.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_RF.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("RF轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        /// <summary>
        /// 寸动-
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Bt_MoveBurden_RF_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisRF.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_RF.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_RF.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_RF.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_RF.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_RF.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_RF.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    bool ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_RF.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("RF轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
                //else
                //{
                //    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                //}
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        /// <summary>
        /// 相对运动+
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Bt_VMoveStraight_RF_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisRF.Text);
                dir = 1;
                int err = 0;
                AxisParameter parameter = new AxisParameter();
                parameter.units = Convert.ToSingle(Tbx_Units_RF.Text);
                parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_RF.Text);
                parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_RF.Text);
                parameter.acc = Convert.ToSingle(Tbx_Accel_RF.Text);
                parameter.dec = Convert.ToSingle(Tbx_Decel_RF.Text);
                parameter.sramp = Convert.ToSingle(Tbx_Sramp_RF.Text);
                if (parameter.speed <= 0) parameter.speed = 1;

                bool ret = global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                if (!ret)
                {
                    MessageBox.Show(Lang.T("RF轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                dpTimer.Start();
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Bt_VMoveStraight_RF_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisRF.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_VMoveBurden_RF_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisRF.Text);
                dir = 1;
                int err = 0;
                AxisParameter parameter = new AxisParameter();
                parameter.units = Convert.ToSingle(Tbx_Units_RF.Text);
                parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_RF.Text);
                parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_RF.Text);
                parameter.acc = Convert.ToSingle(Tbx_Accel_RF.Text);
                parameter.dec = Convert.ToSingle(Tbx_Decel_RF.Text);
                parameter.sramp = Convert.ToSingle(Tbx_Sramp_RF.Text);
                if (parameter.speed <= 0) parameter.speed = 1;

                bool ret = global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                if (!ret)
                {
                    MessageBox.Show(Lang.T("RF轴异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                dpTimer.Start();
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveBurden_RF_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisRF.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_Home_RF_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                nAxis = Convert.ToInt32(Cb_iAxisRF.Text);
                int err = 0;
                global.motion.SetPosition(nAxis, 0, ref err);
            }
            catch
            {
                MessageBox.Show(Lang.T("RF轴异常！\r\n异常信息:"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        #endregion
        #region 限位设置

        private void Tbx_RsLimit_IX_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (global.IsOnLine && !global.Management.EnablePLC)
                {
                    int err = 0;
                    global.motion.SetRsLimit(Convert.ToInt32(Cb_iAxisIX.Text), Convert.ToSingle(Tbx_RsLimit_IX.Text), ref err);
                    if (global.systemParameter.iAxisIX2 != -1)
                    {
                        global.motion.SetRsLimit(global.systemParameter.iAxisIX2, Convert.ToSingle(Tbx_RsLimit_IX.Text), ref err);
                    }
                }
            }
            catch { }
        }
        private void Tbx_FsLimit_IX_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (global.IsOnLine && !global.Management.EnablePLC)
                {
                    int err = 0;
                    global.motion.SetFsLimit(Convert.ToInt32(Cb_iAxisIX.Text), Convert.ToSingle(Tbx_FsLimit_IX.Text), ref err);
                    if (global.systemParameter.iAxisIX2 != -1)
                    {
                        global.motion.SetFsLimit(global.systemParameter.iAxisIX2, Convert.ToSingle(Tbx_FsLimit_IX.Text), ref err);
                    }
                }
            }
            catch { }
        }

        //private void Tbx_RsLimit_IX2_TextChanged(object sender, TextChangedEventArgs e)
        //{
        //    try
        //    {
        //        if (global.IsOnLine && !global.Management.EnablePLC)
        //        {
        //            int err = 0;
        //            global.motion.SetFsLimit(Convert.ToInt32(Cb_iAxisIX2.Text), Convert.ToSingle(Tbx_FsLimit_IX2.Text), ref err);
        //        }
        //    }
        //    catch { }
        //}

        //private void Tbx_FsLimit_IX2_TextChanged(object sender, TextChangedEventArgs e)
        //{

        //}

        private void Tbx_RsLimit_OX_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (global.IsOnLine && !global.Management.EnablePLC)
                {
                    int err = 0;
                    global.motion.SetRsLimit(Convert.ToInt32(Cb_iAxisOX.Text), Convert.ToSingle(Tbx_RsLimit_OX.Text), ref err);
                }
            }
            catch { }
        }

        private void Tbx_FsLimit_OX_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (global.IsOnLine && !global.Management.EnablePLC)
                {
                    int err = 0;
                    global.motion.SetFsLimit(Convert.ToInt32(Cb_iAxisOX.Text), Convert.ToSingle(Tbx_FsLimit_OX.Text), ref err);
                }
            }
            catch { }
        }

        private void Tbx_RsLimit_WX_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (global.IsOnLine && !global.Management.EnablePLC)
                {
                    int err = 0;
                    global.motion.SetRsLimit(Convert.ToInt32(Cb_iAxisWX.Text), Convert.ToSingle(Tbx_RsLimit_WX.Text), ref err);
                }
            }
            catch { }
        }

        private void Tbx_FsLimit_WX_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (global.IsOnLine && !global.Management.EnablePLC)
                {
                    int err = 0;
                    global.motion.SetFsLimit(Convert.ToInt32(Cb_iAxisWX.Text), Convert.ToSingle(Tbx_FsLimit_WX.Text), ref err);
                }
            }
            catch { }
        }

        private void Tbx_RsLimit_RF_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (global.IsOnLine)
                {
                    int err = 0;
                    global.motion.SetRsLimit(Convert.ToInt32(Cb_iAxisRF.Text), Convert.ToSingle(Tbx_RsLimit_RF.Text), ref err);
                }
            }
            catch { }
        }

        private void Tbx_FsLimit_RF_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (global.IsOnLine)
                {
                    int err = 0;
                    global.motion.SetFsLimit(Convert.ToInt32(Cb_iAxisRF.Text), Convert.ToSingle(Tbx_FsLimit_RF.Text), ref err);
                }
            }
            catch { }
        }

        #endregion

        private void Cb_CCD_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_CCD.IsFocused)
            {
                Cb_Scan.IsChecked = false;
            }
        }

        private void Cb_CCD_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Cb_CCD.IsFocused)
            {
                Cb_CCD.IsChecked = false;
            }
        }

        private void Cb_LaserCom_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_LaserCom.IsFocused)
            {
                Cb_laserIP.IsChecked = false;
            }
        }

        private void Cb_laserIP_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_laserIP.IsFocused)
            {
                Cb_LaserCom.IsChecked = false;
            }
        }

        private void Tb_ProductExistLasertAltimetryOffset_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToDouble(Tb_ProductExistLasertAltimetryOffset.Text) < 0.1)
                {
                    Tb_ProductExistLasertAltimetryOffset.Text = "0.1";
                }
                if (Convert.ToDouble(Tb_ProductExistLasertAltimetryOffset.Text) > 2)
                {
                    Tb_ProductExistLasertAltimetryOffset.Text = "2.0";
                }
            }
            catch { }
        }

        private void Cb_InitialWindown_Checked(object sender, RoutedEventArgs e)
        {
            global.systemParameter.InitialWindown = true;
        }

        private void Cb_InitialWindown_Unchecked(object sender, RoutedEventArgs e)
        {
            global.systemParameter.InitialWindown = false;
        }

        private void Cb_InitialWindownSet_Checked(object sender, RoutedEventArgs e)
        {
            global.systemParameter.InitialWindownSet = true;
        }

        private void Cb_InitialWindownSet_Unchecked(object sender, RoutedEventArgs e)
        {
            global.systemParameter.InitialWindownSet = false;
        }

        private void Rb_AutoToolChange_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb != null)
            {
                if(Cb_BrokenCheck!=null) Cb_BrokenCheck.IsChecked = true;

                global.systemParameter.BrokenCheck = true;
            }
        }

        private void Rb_AutoToolChange_Unchecked(object sender, RoutedEventArgs e)
        {
            //RadioButton rb = sender as RadioButton;
            //if (rb != null)
            //{
            //    if (Cb_BrokenCheck != null) Cb_BrokenCheck.IsChecked = false;
            //    global.systemParameter.BrokenCheck = false;
            //}
        }

        #region 出料平台轴
        private void Tbx_FsLimit_OP_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetFsLimit(Convert.ToInt32(Cb_iAxisOP.Text), Convert.ToSingle(Tbx_FsLimit_OP.Text), ref err);
            }
            catch { }
        }

        private void Tbx_RsLimit_OP_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                int err = 0;
                global.motion.SetRsLimit(Convert.ToInt32(Cb_iAxisOP.Text), Convert.ToSingle(Tbx_RsLimit_OP.Text), ref err);
            }
            catch { }
        }

        private void Bt_VMoveBurden_OP_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;

                nAxis = Convert.ToInt32(Cb_iAxisOP.Text);
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_OP.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_OP.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_OP.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_OP.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_OP.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_OP.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.F("出料平台轴相对运动失败,异常信息:{0}", global.motion.GetErrDescription(err)), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(Lang.F("出料平台轴相对运动失败,异常信息:{0}", ex.ToString()), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveBurden_OP_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisOP.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_VMoveStraight_OP_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;

                nAxis = Convert.ToInt32(Cb_iAxisOP.Text);
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_OP.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_OP.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_OP.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_OP.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_OP.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_OP.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.F("出料平台轴相对运动失败,异常信息:{0}", global.motion.GetErrDescription(err)), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(Lang.F("出料平台轴相对运动失败,异常信息:{0}", ex.ToString()), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_VMoveStraight_OP_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            nAxis = Convert.ToInt32(Cb_iAxisOP.Text);
            if (global.motion.Handle != (IntPtr)0)
            {
                int err = 0;
                global.motion.Stop(nAxis, ref err, 2);
            }
        }

        private void Bt_MoveBurden_OP_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = false;
                // 在寸动距离大于1时先抬升Z轴
                if (float.TryParse(Tbx_Step_OP.Text, out float tempFloat) && tempFloat >= 1)
                {
                    ret = CheckZAxisRaised();
                    if (!ret) return;
                }

                nAxis = Convert.ToInt32(Cb_iAxisOP.Text);
                dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_OP.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_OP.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_OP.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_OP.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_OP.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_OP.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_OP.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.F("出料平台轴寸动失败,异常信息:{0}", global.motion.GetErrDescription(err)), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(Lang.F("出料平台轴寸动失败,异常信息:{0}", ex.ToString()), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_MoveStraight_OP_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = false;
                // 在寸动距离大于1时先抬升Z轴
                if (float.TryParse(Tbx_Step_OP.Text, out float tempFloat) && tempFloat >= 1)
                {
                    ret = CheckZAxisRaised();
                    if (!ret) return;
                }

                nAxis = Convert.ToInt32(Cb_iAxisOP.Text);
                dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    AxisParameter parameter = new AxisParameter();
                    parameter.units = Convert.ToSingle(Tbx_Units_OP.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_Lspeed_OP.Text);
                    parameter.speed = Convert.ToSingle(Tbx_ManualSpeed_OP.Text);
                    parameter.acc = Convert.ToSingle(Tbx_Accel_OP.Text);
                    parameter.dec = Convert.ToSingle(Tbx_Decel_OP.Text);
                    parameter.sramp = Convert.ToSingle(Tbx_Sramp_OP.Text);
                    if (parameter.speed <= 0) parameter.speed = 1;

                    ret = global.motion.Move(nAxis, parameter, dir * Convert.ToSingle(Tbx_Step_OP.Text), false, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.F("出料平台轴寸动失败,异常信息:{0}", global.motion.GetErrDescription(err)), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    dpTimer.Start();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(Lang.F("出料平台轴寸动失败,异常信息:{0}", ex.ToString()), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void Bt_Home_OP_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = CheckZAxisRaised();
                if (!ret) return;

                nAxis = Convert.ToInt32(Cb_iAxisOP.Text);
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    HomeParameter parameter = new HomeParameter();
                    parameter.units = Convert.ToSingle(Tbx_UnitsH_OP.Text);
                    parameter.lsSpeed = Convert.ToSingle(Tbx_LspeedH_OP.Text);
                    parameter.speed = Convert.ToSingle(Tbx_SpeedH_OP.Text);
                    parameter.acc = Convert.ToSingle(Tbx_AccelH_OP.Text);
                    parameter.dec = Convert.ToSingle(Tbx_DecelH_OP.Text);
                    parameter.creep = Convert.ToSingle(Tbx_CreepH_OP.Text);
                    parameter.homeMode = global.systemIO.Axis.iAxisOP.HomeModel;

                    ret = global.motion.Home(nAxis, parameter, ref err);
                    if (!ret)
                    {
                        MessageBox.Show(Lang.T("X轴回零异常！\r\n异常信息:") + global.motion.GetErrDescription(err), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    if ((Seprays.Motion.Interface.MotionType)((int)global.Management.motionType) == Seprays.Motion.Interface.MotionType.GG)
                    {
                        global.motion.HomeWaitAxis(nAxis, ref err);
                    }
                    dpTimer.Start();
                }
            }
            catch
            {
                MessageBox.Show(Lang.T("X轴回零异常！\r\n请检查回零参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion


        /// <summary>
        /// 集尘重置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_DustSet_Click(object sender, RoutedEventArgs e)
        {

        }
        /// <summary>
        /// 废料重置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_WaseSet_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Tb_LeftWorkHeight_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                //if (Convert.ToDouble(Tb_LeftWorkHeight.Text) < 25)
                //{
                //    Tb_LeftWorkHeight.Text = "25";
                //}
            }
            catch { }
        }

        private void Tb_RightWorkHeight_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                //if (Convert.ToDouble(Tb_RightWorkHeight.Text) < 25)
                //{
                //    Tb_RightWorkHeight.Text = "25";
                //}
            }
            catch { }
        }

        private void Tb_LeftWorkHeight2_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                //if (Convert.ToDouble(Tb_LeftWorkHeight2.Text) < 25)
                //{
                //    Tb_LeftWorkHeight2.Text = "25";
                //}
            }
            catch { }
        }

        private void Tb_RightWorkHeight2_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                //if (Convert.ToDouble(Tb_RightWorkHeight2.Text) < 25)
                //{
                //    Tb_RightWorkHeight2.Text = "25";
                //}
            }
            catch { }
        }

        private void Cb_EnableLeftPlatform_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_EnableLeftPlatform.Focusable)
            {
                Cb_EnableLeftPlatform.Focusable = false;
                if(Cb_EnableRightPlatform !=null)
                Cb_EnableRightPlatform.IsChecked = false;
            }

        }

        private void Cb_EnableRightPlatform_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_EnableRightPlatform.Focusable)
            {
                Cb_EnableRightPlatform.Focusable = false;
                if (Cb_EnableLeftPlatform != null)
                    Cb_EnableLeftPlatform.IsChecked = false;
            }
        }

        private void Cb_DropKnife_Unchecked(object sender, RoutedEventArgs e)
        {

        }

        private void Cb_DropKnife_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void Spindle_Test(object sender, RoutedEventArgs e)
        {
            MainAxis mainAxis = new MainAxis();
            mainAxis.Owner = this;
            mainAxis.style = 1;
            mainAxis.ShowDialog();
        }
    }

}
