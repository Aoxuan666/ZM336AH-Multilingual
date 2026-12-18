using Seprays.Model.Localization;
using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Resources;
using System.Windows.Shapes;
using System.Windows.Threading;
using Seprays.Core;
using ZMSYSTEM.Common;
using Seprays.Motion;
using Seprays.Platform;
using Seprays.Core.Tools;
using Seprays.Vision;
using Seprays.Apparatus.Scan;
using QRCoder;
using System.Reflection;
using Seprays.Apparatus.Model;
using Seprays.Apparatus.Enum;
using Seprays.Core.Control;
using ZMSYSTEM.Altimetry;
using ZMSYSTEM.Scan;
using Seprays.Model;
using ZMSYSTEM.Control;
using Seprays.EdgeFound;
using EdgeAlignInspect;
using Seprays.Apparatus;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;

namespace ZMSYSTEM.UI.Pages
{
    /// <summary>
    /// ProgramPage.xaml 的交互逻辑
    /// </summary>
    public partial class ProgramPage : Page, IPageBase
    {
        #region Variable

        private const string ThisFile = "ProgramPage";
        private int MoErr = 0;
        private int err = 0;
        private int PathTypeStep = 0;
        public delegate void AddPathDataHandler(PointF pointF, int PathType, int PathTypeStep, string pattern, int angle, int cutter);
        public event AddPathDataHandler AddPathDataFun;
        public delegate void RefreshDataGridHandler();
        public event RefreshDataGridHandler RefreshDataGridFun;

        public static int InsertPos = 0;
        public static bool uRun = false;
        public static int PathIndex = 0;
        public static bool Update = false;
        public static int USTEP = 0;
        public static bool cRun = false;
        public static int CSTEP = 0;
        public string msg = "";

        private int Xaxis = 100;
        private int Yaxis = 100;
        private int Zaxis = 100;

        public PointF StartMarkPoint = new PointF();
        public PointF EndXMarkPoint = new PointF();
        public PointF EndYMarkPoint = new PointF();
        public double canvasWidth = 0;
        public double canvasHeight = 0;
        public LRParam lParamOrg;
        public LRParam rParamOrg;
        public List<DataTable> ds = new List<DataTable>();
        public DataTable dtLeftCopy = new DataTable();  //左档案副本，用于不保存路径时使用
        public DataTable dtRightCopy = new DataTable(); //右档案副本，用于不保存路径时使用
        public static int MSINDEX = 0;
        public static bool INITCOMPLETE = false;
        public bool MSELECT = false;
        public float TrimSpeed = 0.01f;
        public PointF CurPoint1 = new PointF();
        public PointF CurPoint2 = new PointF();

        public bool LeftPlatFindMark = false;
        public bool RightPlatFindMark = false;
        public bool FindMarkFlag = false;
        private bool run = false;

        private TaskState state = TaskState.IDEL;
        //20260525
        private bool useEgeOffset = false; //是否启用寻边检测
        private bool useAutoCutPt = false;//是否启用自动找切割点
        EdgeSearchPar EdgeCutpar = new EdgeSearchPar();
        #endregion Variable

        public ProgramPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {

            global.Machine.SetMachineState(MachineState.OPERATE);
            try
            {

                int err = 0;
                Common.Common.WriteMessage(true, ThisFile, "Page_Loaded", (int)SystemErr.Err_None, Lang.T("程式界面加载完成"));
                if (global.curUserAccount.UserName != "Developer")
                {
                    MainWindow.cameraPage.Btn_Grage.Visibility = Visibility.Hidden;
                }
                // 设定相机亮度
                MainWindow.cameraPage.canvas.IsEnabled = false;
                global.cameraOne.ExposureTime = global.leftParameter.LightFunction4;
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    global.cameraTwo.ExposureTime = global.rightParameter.LightFunction4;
                }
                global.currentPage = CurrentPage.ProgramPage;
                global.cutterType = CutterType.Milling;
                if (global.systemParameter.spindlesType == SpindlesType.Saw)
                {
                    Cb_AngleSelect.Visibility = Visibility.Visible;
                    Btn_Angle.Visibility = Visibility.Visible;
                    Rb_Path2.Visibility = Visibility.Hidden;
                    Rb_Path3.Visibility = Visibility.Hidden;
                    Rb_Path4.Visibility = Visibility.Hidden;
                    Rb_Path5.Visibility = Visibility.Hidden;
                    Rb_Path6.Visibility = Visibility.Hidden;
                    Cb_Again.Visibility = Visibility.Hidden;
                    Cb_Return.Visibility = Visibility.Hidden;
                    Cb_AngleSelect.SelectedIndex = 1;
                    Rb_1Mill.Visibility = Visibility.Hidden;
                    Rb_1Mill.IsChecked = false;
                    Rb_2Saw.Visibility = Visibility.Visible;
                    Rb_2Saw.IsChecked = true;
                }
                else if (global.systemParameter.spindlesType == SpindlesType.Cutter || global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    Cb_AngleSelect.Visibility = Visibility.Collapsed;
                    Btn_Angle.Visibility = Visibility.Collapsed;

                    Rb_1Mill.Visibility = Visibility.Visible;
                    Rb_1Mill.IsChecked = true;
                    Rb_2Saw.Visibility = Visibility.Hidden;
                    Rb_2Saw.IsChecked = false;
                }
                else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                {
                    Rb_1Mill.Visibility = Visibility.Visible;
                    Rb_1Mill.IsChecked = true;
                    Rb_2Saw.Visibility = Visibility.Visible;
                    Rb_2Saw.IsChecked = false;

                    Cb_AngleSelect.Visibility = Visibility.Collapsed;
                    Btn_Angle.Visibility = Visibility.Collapsed;
                }

                if (!global.systemParameter.SubstrateScan && !global.systemParameter.TrackScan)
                {
                    if (!global.systemParameter.SubstrateScan) Bt_Scan.Visibility = Visibility.Hidden;
                    if (!global.systemParameter.TrackScan) Cb_EnableTrackScan.Visibility = Visibility.Hidden;
                    Cb_EnableScan.Visibility = Visibility.Hidden;
                    Cb_PlungeCutCheck_Copy1.Visibility = Visibility.Hidden;
                  
                }
                else
                {

                    if (global.systemParameter.Scan_Con_Com)
                    {
                        if (string.IsNullOrWhiteSpace(global.systemParameter.ScanCom)) global.systemParameter.ScanCom = "COM4";
                        global.scanner.UpdateParameter(global.systemParameter.ScanCom);

                        if (global.IsDoubleSpindles)
                        {
                            if (string.IsNullOrWhiteSpace(global.systemParameter.ScanCom2)) global.systemParameter.ScanCom2 = "COM3";
                            global.scanner2.UpdateParameter(global.systemParameter.ScanCom2);
                        }
                    }
                    else if (global.systemParameter.Scan_Con_IP)
                    {
                        if (!global.scanner.IsOpen)
                        {
                            if (string.IsNullOrWhiteSpace(global.systemParameter.ScanIP))
                                global.systemParameter.ScanIP = "169.254.153.0";
                            global.scanner.UpdateParameter(global.systemParameter.ScanIP);
                        }
                        if (!global.scanner2.IsOpen)
                        {
                            if (global.IsDoubleSpindles)
                            {
                                if (string.IsNullOrWhiteSpace(global.systemParameter.ScanIP2)) global.systemParameter.ScanIP2 = "169.254.153.1";
                                global.scanner2.UpdateParameter(global.systemParameter.ScanIP2);
                            }
                        }
                    }
                }
                if (!global.systemParameter.AltimetryCheck)
                {
                    Bt_EditAltimetryPos.Visibility = Visibility.Hidden;
                    Cb_EnableAltimetry.Visibility = Visibility.Hidden;
                }

                if (global.systemParameter.CutCheck)
                {
                    Cb_VisionCutCheck.Visibility = Visibility.Visible;
                    Bt_CutVision.Visibility = Visibility.Visible;
                }
                else
                {
                    Cb_VisionCutCheck.Visibility = Visibility.Hidden;
                    Bt_CutVision.Visibility = Visibility.Hidden;
                }
                MainWindow.mainWindow.sidePanel.Visibility = Visibility.Hidden;
                Cb_PlungeCutCheck.IsEnabled = false;
                Cb_BackCutCheck.IsEnabled = false;
                Cb_Return.IsEnabled = false;
                Cb_Again.IsEnabled = false;
                Cb_VisionCutCheck.IsEnabled = false;
                cRun = false;
                uRun = false;
                INITCOMPLETE = false;
                MSINDEX = 0;
              //global.Machine.SetMachineState(MachineState.OPERATE);
                canvasWidth = MainWindow.cameraPage.canvas.Width;
                canvasHeight = MainWindow.cameraPage.canvas.Height;
                Btn_Exit.Focusable = false;
                MainWindow.cameraPage.canvas.IsEnabled = false;
                MainWindow.mainWindow.RightDataGrid.IsEnabled = false;
                MainWindow.mainWindow.LeftDataGrid.IsEnabled = false;
                float pos = 0;
                global.LPlat.RecvEvent -= CurrPlat_RecvEvent;
                global.LPlat.RecvEvent += CurrPlat_RecvEvent;
                if (global.RPlat != null)
                {
                    global.RPlat.RecvEvent -= CurrPlat_RecvEvent;
                    global.RPlat.RecvEvent += CurrPlat_RecvEvent;
                }
                global.LPlat.CurrPlatPos = PlatPos.SafePos;

                global.motion.WaitAxis(global.LPlat.DevParameter.AxisIndex, ref err);
                global.motion.WaitAxis(global.LCut.AxisX, ref err);
                global.motion.WaitAxis(global.LCut.AxisZ, ref err);
                EnabledUI(global.LPlat.PlatName, false);
                // 先初始化相机界面叠加层，避免后续启动台板找Mark线程与SetCameraCont产生竞态覆盖
                SetCameraCont();
                global.motion.GetPosition(global.LPlat.DevParameter.AxisIndex, ref pos, ref err);
                if (pos - global.systemParameter.SafeLocationY1 >= 50.1f)
                {
                    Xaxis = global.LCut.AxisX;
                    Yaxis = global.LPlat.DevParameter.AxisIndex;
                    Zaxis = global.LCut.AxisZ;
                    MainWindow.cameraPage.CameraChange(1);
                    global.LPlat.CurrPlatPos = PlatPos.Workpos;
                    global.CurrPlat = global.LPlat;
                    global.CurrCut = global.LCut;
                    MSELECT = false;
                    INITCOMPLETE = true;
                    MainWindow.mainWindow.RightDataGrid.IsEnabled = false;
                    MainWindow.mainWindow.LeftDataGrid.IsEnabled = true;
                    Thread platformRunTread = new Thread(PlatformRunTreadFun);
                    platformRunTread.IsBackground = true;
                    platformRunTread.Start();
                }
                if (global.RPlat != null && !global.systemParameter.SinglePlatMode)
                {
                    global.RPlat.CurrPlatPos = PlatPos.SafePos;
                    global.motion.WaitAxis(global.RPlat.DevParameter.AxisIndex, ref err);
                    global.motion.WaitAxis(global.RCut.AxisX, ref err);
                    global.motion.WaitAxis(global.RCut.AxisZ, ref err);

                    global.motion.GetPosition(global.RPlat.DevParameter.AxisIndex, ref pos, ref err);
                    if (pos - global.systemParameter.SafeLocationY2 >= 50.1f)
                    {
                        Xaxis = global.RCut.AxisX;
                        Yaxis = global.RPlat.DevParameter.AxisIndex;
                        Zaxis = global.RCut.AxisZ;
                        global.RPlat.CurrPlatPos = PlatPos.Workpos;
                        global.CurrPlat = global.RPlat;
                        global.CurrCut = global.RCut;
                        MSELECT = false;
                        INITCOMPLETE = true;
                        MainWindow.cameraPage.CameraChange(2);
                        MainWindow.mainWindow.RightDataGrid.IsEnabled = true;
                        MainWindow.mainWindow.LeftDataGrid.IsEnabled = false;
                        Thread platformRunTread = new Thread(PlatformRunTreadFun);
                        platformRunTread.IsBackground = true;
                        platformRunTread.Start();
                    }
                }
                dtLeftCopy = global.leftParameter.dt.Copy();
                dtRightCopy = global.rightParameter.dt.Copy();
                SFE_Frm.ChangeLangu(global.IndexLanguage);
            }


            catch
            { }
            //20260525
            EdgeCutpar = new EdgeSearchPar();
            EdgeCutpar.ini();
            if (global.curUserAccount.UserName == "Developer")
            {
                Btn_EdgeOffsetPar.Visibility = Visibility.Visible;
                Cb_EdgeOffsetCheck.Visibility = Visibility.Visible;
            }
            else
            {
                Btn_EdgeOffsetPar.Visibility = Visibility.Hidden;
                Cb_EdgeOffsetCheck.Visibility = Visibility.Hidden;

            }

            MainWindow.cameraPage.Cb_EnableCursor.Visibility = Visibility.Visible;

            //当扫码枪为海康扫码枪时，禁用相关控件
            if (global.systemParameter.ScanCodeType == ScannerType.HK_ID2016M)
            {
                BtnAdjustScanner.IsEnabled = false;
                BtnStopScanner.IsEnabled = false;
                BtnAreaData.IsEnabled = false;
            }

            if (global.CurrPlat.PlatName == 1)
            {
                if (global.leftParameter.UserPlateAlt)
                {
                    CkbUserPlateAlt.IsChecked = true;
                    PlateHeightTabItem.Visibility = Visibility.Visible;
                }
                else
                {
                    CkbUserPlateAlt.IsChecked = false;
                    PlateHeightTabItem.Visibility = Visibility.Collapsed;
                }

                if (global.leftParameter.UserExistAlt)
                {
                    CkbUseProductExistAlt.IsChecked = true;
                    ExistHeightTabItem.Visibility = Visibility.Visible;
                }
                else
                {
                    CkbUseProductExistAlt.IsChecked = false;
                    ExistHeightTabItem.Visibility = Visibility.Collapsed;
                }
            }
            else
            {
                if (global.rightParameter.UserPlateAlt)
                {
                    CkbUserPlateAlt.IsChecked = true;
                    PlateHeightTabItem.Visibility = Visibility.Visible;
                }
                else
                {
                    CkbUserPlateAlt.IsChecked = false;
                    PlateHeightTabItem.Visibility = Visibility.Collapsed;
                }

                if (global.rightParameter.UserExistAlt)
                {
                    CkbUseProductExistAlt.IsChecked = true;
                    ExistHeightTabItem.Visibility = Visibility.Visible;
                }
                else
                {
                    CkbUseProductExistAlt.IsChecked = false;
                    ExistHeightTabItem.Visibility = Visibility.Collapsed;
                }
            }
        }

        private void SetCameraCont()
        {
            MainWindow.cameraPage.img.Visibility = Visibility.Visible;
            MainWindow.cameraPage.lineV.Visibility = System.Windows.Visibility.Visible;
            MainWindow.cameraPage.lineH.Visibility = System.Windows.Visibility.Visible;
            MainWindow.cameraPage.SetrectVisiblity(false);
            MainWindow.cameraPage.Setrect1Visiblity(false);
            MainWindow.cameraPage.curRect.Visibility = Visibility.Hidden;
            MainWindow.cameraPage.ellipse1.Visibility = Visibility.Hidden;
            MainWindow.cameraPage.ShowMarkDoubleLine(null, null, false);
            MainWindow.cameraPage.SetDirecBtnVisual(false);
            MainWindow.cameraPage.rect2.Visibility = Visibility.Visible;
            MainWindow.cameraPage.ellipse.Visibility = Visibility.Visible;
            if (global.systemParameter.spindlesType == SpindlesType.Saw)
            {
                MainWindow.cameraPage.ellipse.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.rect1.Visibility = Visibility.Hidden;
            }
            MainWindow.cameraPage.Btn_CameraFocalDistance.Visibility = Visibility.Hidden;
        }

        private object _obj = new object();
        private bool InitCompleted = false;
        private void CurrPlat_RecvEvent(string sType, int flag)
        {
            bool ret = true;
            if (InitCompleted) return;
            lock (_obj)
            {
                InitCompleted = true;
                if (flag == 1)
                {
                    if (global.RPlat != null)
                    {
                        if (global.RPlat.CurrPlatPos != PlatPos.SafePos || global.RPlat.DevParameter.State == TaskState.WORK)
                        {
                            global.LPlat.ClearPlatClickState();
                            InitCompleted = false;
                            return;
                        }
                    }
                    global.CurrPlat = global.LPlat;
                    global.CurrCut = global.LCut;
                    MainWindow.cameraPage.CameraChange(1);
                    switch (sType)
                    {
                        case "PlatClick":
                            if (global.LPlat.CurrPlatPos == PlatPos.SafePos)
                            {
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    global.MouseWidth = global.leftParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Width / (global.systemParameter.ResolutionX * global.CameraView_Width);
                                    global.MouseHeight = global.leftParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Height / (global.systemParameter.ResolutionY * global.CameraView_Height);
                                    MainWindow.cameraPage.SetCursor(1);
                                }));
                                Xaxis = global.CurrCut.AxisX;
                                Yaxis = global.CurrPlat.DevParameter.AxisIndex;
                                Zaxis = global.CurrCut.AxisZ;
                                Common.Common.EnvironmentLights(global.LPlat.PlatName, true);
                                ret = global.CurrCut.MoveInWorkPos(ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    MainWindow.mainWindow.RightDataGrid.IsEnabled = false;
                                    MainWindow.mainWindow.LeftDataGrid.IsEnabled = true;

                                }));

                                Thread platformRunTread = new Thread(PlatformRunTreadFun);
                                platformRunTread.IsBackground = true;
                                platformRunTread.Start();
                            }
                            break;
                        case "PlatDoubleClick":
                            if (!run)
                            {
                                if (global.LPlat.CurrPlatPos == PlatPos.Workpos)
                                {
                                    if (status1 == 2)
                                    {
                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请退出新增操作"), MessageButton.Yes, MessageLevel.None);
                                        break;
                                    }
                                    if (status2 == 2)
                                    {
                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请退出插入操作"), MessageButton.Yes, MessageLevel.None);
                                        break;
                                    }
                                    if (status3 == 2)
                                    {
                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请退出删除操作"), MessageButton.Yes, MessageLevel.None);
                                        break;
                                    }
                                    if (status4 == 2)
                                    {
                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请退出复制操作"), MessageButton.Yes, MessageLevel.None);
                                        break;
                                    }
                                    if (status5 == 2)
                                    {
                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请退出检视操作"), MessageButton.Yes, MessageLevel.None);
                                        break;
                                    }
                                    if (status6 == 2)
                                    {
                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请退出修正操作"), MessageButton.Yes, MessageLevel.None);
                                        break;
                                    }
                                    if (status7 == 2)
                                    {
                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请退出偏移操作"), MessageButton.Yes, MessageLevel.None);
                                        break;
                                    }
                                    EnabledUI(global.LPlat.PlatName, false);
                                    SaveProject();
                                    DeletePath();
                                   // RefreshDataGridFun();
                                    ret= global.CurrCut.MoveToCameraFocalDistance(false, false, ref err);
                                    if (!ret)
                                    {
                                        goto ERR;
                                    }
                                    ret = global.CurrCut.MoveToSafePos(ref err);
                                    if (!ret)
                                    {
                                        goto ERR;
                                    }
                                    ret = Common.Common.MoveRToSafe(ref err);
                                    if (!ret)
                                    {
                                        goto ERR;
                                    }

                                    this.Dispatcher.BeginInvoke(new Action(() =>
                                    {
                                        INITCOMPLETE = false;
                                        MainWindow.mainWindow.RightDataGrid.IsEnabled = false;
                                        MainWindow.mainWindow.LeftDataGrid.IsEnabled = false;
                                        MainWindow.cameraPage.canvas.IsEnabled = false;
                                    }));
                                    Common.Common.CloseAllPopups();

                                }
                            }
                            break;
                    }
                }
                else if (flag == 2)
                {
                    if (global.LPlat.CurrPlatPos != PlatPos.SafePos || global.LPlat.DevParameter.State == TaskState.WORK)
                    {
                        global.RPlat.ClearPlatClickState();
                        InitCompleted = false;
                        return;
                    }
                    global.CurrPlat = global.RPlat;
                    global.CurrCut = global.RCut;

                    MainWindow.cameraPage.CameraChange(2);
                    switch (sType)
                    {
                        case "PlatClick":
                            if (global.RPlat.CurrPlatPos == PlatPos.SafePos)
                            {
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                    {
                                        global.MouseWidth = global.rightParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Width / (global.systemParameter.ResolutionX2 * global.CameraView_Width);
                                        global.MouseHeight = global.rightParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Height / (global.systemParameter.ResolutionY2 * global.CameraView_Height);
                                    }
                                    else
                                    {
                                        global.MouseWidth = global.rightParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Width / (global.systemParameter.ResolutionX * global.CameraView_Width);
                                        global.MouseHeight = global.rightParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Height / (global.systemParameter.ResolutionY * global.CameraView_Height);
                                    }
                                    MainWindow.cameraPage.SetCursor(1);
                                }));
                                Xaxis = global.CurrCut.AxisX;
                                Yaxis = global.CurrPlat.DevParameter.AxisIndex;
                                Zaxis = global.CurrCut.AxisZ;
                                Common.Common.EnvironmentLights(global.RPlat.PlatName, true);
                                ret = global.CurrCut.MoveInWorkPos(ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    MainWindow.mainWindow.RightDataGrid.IsEnabled = true;
                                    MainWindow.mainWindow.LeftDataGrid.IsEnabled = false;
                                }));

                                Thread platformRunTread = new Thread(PlatformRunTreadFun);
                                platformRunTread.IsBackground = true;
                                platformRunTread.Start();
                            }
                            break;
                        case "PlatDoubleClick":
                            if (!run)
                            {
                                if (global.RPlat.CurrPlatPos == PlatPos.Workpos)
                                {
                                    if (status1 == 2)
                                    {
                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请退出新增操作"), MessageButton.Yes, MessageLevel.None);
                                        break;
                                    }
                                    if (status2 == 2)
                                    {
                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请退出插入操作"), MessageButton.Yes, MessageLevel.None);
                                        break;
                                    }
                                    if (status3 == 2)
                                    {
                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请退出删除操作"), MessageButton.Yes, MessageLevel.None);
                                        break;
                                    }
                                    if (status4 == 2)
                                    {
                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请退出复制操作"), MessageButton.Yes, MessageLevel.None);
                                        break;
                                    }
                                    if (status5 == 2)
                                    {
                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请退出检视操作"), MessageButton.Yes, MessageLevel.None);
                                        break;
                                    }
                                    if (status6 == 2)
                                    {
                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请退出修正操作"), MessageButton.Yes, MessageLevel.None);
                                        break;
                                    }
                                    if (status7 == 2)
                                    {
                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请退出偏移操作"), MessageButton.Yes, MessageLevel.None);
                                        break;
                                    }
                                    EnabledUI(global.RPlat.PlatName, false);
                                    SaveProject();
                                    DeletePath();
                                    RefreshDataGridFun();
                                    ret = global.CurrCut.MoveToCameraFocalDistance(false, false, ref err);
                                    if (!ret)
                                    {
                                        goto ERR;
                                    }
                                    ret = global.CurrCut.MoveToSafePos(ref err);
                                    if (!ret)
                                    {
                                        goto ERR;
                                    }
                                    ret = Common.Common.MoveRToSafe(ref err);
                                    if (!ret)
                                    {
                                        goto ERR;
                                    }

                                    this.Dispatcher.BeginInvoke(new Action(() =>
                                    {
                                        INITCOMPLETE = false;
                                        MainWindow.mainWindow.RightDataGrid.IsEnabled = false;
                                        MainWindow.mainWindow.LeftDataGrid.IsEnabled = false;
                                        MainWindow.cameraPage.canvas.IsEnabled = false;
                                    }));
                                    Common.Common.CloseAllPopups();
                                }
                            }

                            break;
                    }
                }
                else
                {
                    Common.Common.ShowMessageBox(flag);
                }
                InitCompleted = false;

                return;

              ERR:
                Enum e = EnumTool.GetEnumByValue(typeof(SystemErr), err.ToString());
                if (string.IsNullOrEmpty(msg))
                    msg =EnumTool.GetEnumDescription(e);
                Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
            }
        }

        /// <summary>
        /// 参考对位界面标靶测试，准备查找 Mark 点时的相机视觉叠加框（显示搜索框、模板框/圆框，隐藏刀径框）
        /// </summary>
        private void PrepareMarkSearchVisuals(int platName, int markIndex, int groupIndex)
        {
            LRParam param = (platName == 1) ? global.leftParameter : global.rightParameter;
            if (param == null) return;

            Bitmap markImg = null;
            MyRect savedSearch = new MyRect();
            if (markIndex == 1)
            {
                if (param.ImageMark1 != null && groupIndex >= 0 && groupIndex < param.ImageMark1.Length)
                    markImg = param.ImageMark1[groupIndex];
                if (markImg == null && param.ImageMark1 != null && param.ImageMark1.Length > 0)
                    markImg = param.ImageMark1[0];
                if (param.SearchRectangle1 != null && groupIndex >= 0 && groupIndex < param.SearchRectangle1.Length)
                    savedSearch = param.SearchRectangle1[groupIndex];
            }
            else if (markIndex == 2)
            {
                if (param.ImageMark2 != null && groupIndex >= 0 && groupIndex < param.ImageMark2.Length)
                    markImg = param.ImageMark2[groupIndex];
                if (markImg == null && param.ImageMark2 != null && param.ImageMark2.Length > 0)
                    markImg = param.ImageMark2[0];
                if (param.SearchRectangle2 != null && groupIndex >= 0 && groupIndex < param.SearchRectangle2.Length)
                    savedSearch = param.SearchRectangle2[groupIndex];
            }

            int tplPixelW = markImg != null ? markImg.Width : 0;
            int tplPixelH = markImg != null ? markImg.Height : 0;
            bool isCircleTemplate = (param.markType == Seprays.Model.MarkSearchType.Template_Circle);
            double restrictedArea = param.RestrictedArea;

            this.Dispatcher.Invoke(new Action(() =>
            {
                double canvasW = MainWindow.cameraPage.canvas.Width;
                double canvasH = MainWindow.cameraPage.canvas.Height;
                if (double.IsNaN(canvasW) || canvasW <= 0) canvasW = MainWindow.cameraPage.canvas.ActualWidth;
                if (double.IsNaN(canvasH) || canvasH <= 0) canvasH = MainWindow.cameraPage.canvas.ActualHeight;

                MainWindow.cameraPage.img.Visibility = Visibility.Visible;
                MainWindow.cameraPage.lineV.Visibility = Visibility.Visible;
                MainWindow.cameraPage.lineH.Visibility = Visibility.Visible;
                MainWindow.cameraPage.rect2.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.ellipse.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.curRect.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.ShowMarkDoubleLine(null, null, false);

                // 显示实际保存的搜索区域框 rect1（若未保存则按限制区居中显示）
                if (savedSearch != null && savedSearch.Width > 0 && savedSearch.Height > 0)
                {
                    MainWindow.cameraPage.rect1.Width = savedSearch.Width;
                    MainWindow.cameraPage.rect1.Height = savedSearch.Height;
                    Canvas.SetLeft(MainWindow.cameraPage.rect1, savedSearch.X);
                    Canvas.SetTop(MainWindow.cameraPage.rect1, savedSearch.Y);
                }
                else
                {
                    if (restrictedArea > 0)
                    {
                        MainWindow.cameraPage.rect1.Width = restrictedArea;
                        MainWindow.cameraPage.rect1.Height = restrictedArea;
                    }
                    Canvas.SetLeft(MainWindow.cameraPage.rect1, canvasW / 2 - MainWindow.cameraPage.rect1.Width / 2);
                    Canvas.SetTop(MainWindow.cameraPage.rect1, canvasH / 2 - MainWindow.cameraPage.rect1.Height / 2);
                }
                MainWindow.cameraPage.rect1.Visibility = Visibility.Visible;

                // 按模板像素尺寸缩放并居中显示模板框 rect 与圆形模板框 ellipse1
                if (tplPixelW > 0 && tplPixelH > 0 && global.CameraView_Width > 0 && global.CameraView_Height > 0)
                {
                    double tplW = tplPixelW * canvasW / global.CameraView_Width;
                    double tplH = tplPixelH * canvasH / global.CameraView_Height;
                    MainWindow.cameraPage.rect.Width = tplW;
                    MainWindow.cameraPage.rect.Height = tplH;
                    Canvas.SetLeft(MainWindow.cameraPage.rect, canvasW / 2 - tplW / 2);
                    Canvas.SetTop(MainWindow.cameraPage.rect, canvasH / 2 - tplH / 2);
                    MainWindow.cameraPage.rect.Visibility = Visibility.Visible;

                    MainWindow.cameraPage.ellipse1.Width = tplW;
                    MainWindow.cameraPage.ellipse1.Height = tplH;
                    Canvas.SetLeft(MainWindow.cameraPage.ellipse1, canvasW / 2 - tplW / 2);
                    Canvas.SetTop(MainWindow.cameraPage.ellipse1, canvasH / 2 - tplH / 2);
                    MainWindow.cameraPage.ellipse1.Visibility = isCircleTemplate ? Visibility.Visible : Visibility.Hidden;
                }
                else
                {
                    MainWindow.cameraPage.rect.Visibility = Visibility.Hidden;
                    MainWindow.cameraPage.ellipse1.Visibility = Visibility.Hidden;
                }
            }));
        }

        /// <summary>
        /// 查找 Mark 点结束后恢复编程界面相机叠加层，清除残留搜索框/模板框/寻边双线并同步曝光滑条
        /// </summary>
        private void RestoreProgramCameraVisuals(long exposureTime)
        {
            this.Dispatcher.Invoke(new Action(() =>
            {
                MainWindow.cameraPage.img.Visibility = Visibility.Visible;
                MainWindow.cameraPage.lineV.Visibility = Visibility.Visible;
                MainWindow.cameraPage.lineH.Visibility = Visibility.Visible;
                MainWindow.cameraPage.rect.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.rect1.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.curRect.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.ellipse1.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.ShowMarkDoubleLine(null, null, false);
                MainWindow.cameraPage.rect2.Visibility = Visibility.Visible;
                MainWindow.cameraPage.ellipse.Visibility = (global.systemParameter.spindlesType == SpindlesType.Saw)
                    ? Visibility.Hidden
                    : Visibility.Visible;

                if (MainWindow.cameraPage.Slider_ExposureTime != null && exposureTime > 0)
                {
                    double clamped = exposureTime;
                    if (MainWindow.cameraPage.Slider_ExposureTime.Maximum > MainWindow.cameraPage.Slider_ExposureTime.Minimum)
                    {
                        if (clamped < MainWindow.cameraPage.Slider_ExposureTime.Minimum)
                            clamped = MainWindow.cameraPage.Slider_ExposureTime.Minimum;
                        if (clamped > MainWindow.cameraPage.Slider_ExposureTime.Maximum)
                            clamped = MainWindow.cameraPage.Slider_ExposureTime.Maximum;
                    }
                    MainWindow.cameraPage.Slider_ExposureTime.Value = clamped;
                }
            }));
        }

        /// <summary>
        /// 在日志栏打印当前 Mark 点坐标、原始 Mark 点坐标及对比差值
        /// </summary>
        private void LogMarkComparison(int platName, int markIndex, int groupIndex, PointF curMark, PointF baseMark, float limit, bool isWithinLimit, string statusTag)
        {
            float diffX = curMark.X - baseMark.X;
            float diffY = curMark.Y - baseMark.Y;
            float dist = (float)Math.Sqrt(diffX * diffX + diffY * diffY);
            string platStr = (platName == 1) ? "左平台" : "右平台";
            string status = isWithinLimit ? statusTag : "偏差超限";
            string logText = string.Format(
                "-->[{0}][组{1}] Mark{2}{3} | 当前坐标(X:{4:F3}, Y:{5:F3}) | 原始坐标(X:{6:F3}, Y:{7:F3}) | 对比差值(ΔX:{8:+0.000;-0.000;0.000}, ΔY:{9:+0.000;-0.000;0.000}, 距离:{10:F3}mm, 上限:{11:F3}mm)",
                platStr, groupIndex + 1, markIndex, status,
                curMark.X, curMark.Y,
                baseMark.X, baseMark.Y,
                diffX, diffY, dist, limit);
            Common.Common.WriteMessage(
                isWithinLimit,
                ThisFile,
                "PlatformRunTreadFun",
                isWithinLimit ? (int)SystemErr.Err_None : (int)SystemErr.Err_CutTask_FIND_MARK_FAIL,
                logText);
        }

        /// <summary>
        /// 在日志栏打印双 Mark 对位偏转角与间距对比汇总
        /// </summary>
        private void LogMarkPairSummary(int platName, int groupIndex, PointF base1, PointF base2, PointF cur1, PointF cur2)
        {
            double bx = (double)base2.X - base1.X;
            double by = (double)base2.Y - base1.Y;
            double cx = (double)cur2.X - cur1.X;
            double cy = (double)cur2.Y - cur1.Y;
            double baseLen = Math.Sqrt(bx * bx + by * by);
            double curLen = Math.Sqrt(cx * cx + cy * cy);
            if (baseLen < 1e-6 || curLen < 1e-6) return;

            double angleDeg = Math.Atan2(bx * cy - by * cx, bx * cx + by * cy) * (180.0 / Math.PI);
            double deltaLen = curLen - baseLen;
            string platStr = (platName == 1) ? "左平台" : "右平台";
            string logText = string.Format(
                "-->[{0}][组{1}] Mark对位完成 | 偏转角:{2:+0.000;-0.000;0.000}° | 两Mark间距差:{3:+0.000;-0.000;0.000}mm (实测:{4:F3}mm / 原始:{5:F3}mm)",
                platStr, groupIndex + 1, angleDeg, deltaLen, curLen, baseLen);
            Common.Common.WriteMessage(true, ThisFile, "PlatformRunTreadFun", (int)SystemErr.Err_None, logText);
        }

        private bool CheckMark(int markIndex, ref string msg)
        {
            bool manualCorrected;
            return CheckMark(markIndex, ref msg, out manualCorrected);
        }

        private bool CheckMark(int markIndex, ref string msg, out bool manualCorrected)
        {
            manualCorrected = false;
            PrepareMarkSearchVisuals(global.CurrPlat.PlatName, markIndex, MSINDEX);

            int ShotNum = 0;
        SHORT:
            Bitmap ho_Image = null;
            MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
            if (ho_Image == null)
            {
                msg = Lang.T("相机获取图像失败");
                ShotNum++;
                if (ShotNum > 5)
                {
                    return false;
                }
                goto SHORT;
            }

            ThreadParam threadParam = new ThreadParam();
            threadParam.ho_Image = (Bitmap)ho_Image.Clone();
            ho_Image.Dispose();

            this.Dispatcher.Invoke(new Action(() =>
            {
                // 控件容器大小
                threadParam.rectangleView.X = 0;
                threadParam.rectangleView.Y = 0;
                threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                // 模板框相对容器坐标（与对位界面标靶测试保持一致）
                threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;
                // 搜索区域相对容器坐标
                threadParam.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                threadParam.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                threadParam.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                threadParam.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;

                threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                threadParam.CurMarkIndex = markIndex;
            }));

            bool ret = Mark.MarkTool.FindMark(global.CurrPlat.PlatName, MSINDEX, threadParam);
            if (!ret)
            {
                string platStr = (global.CurrPlat.PlatName == 1) ? "左平台" : "右平台";
                if (!global.systemParameter.ManualCalMark)
                {
                    Common.Common.WriteMessage(false, ThisFile, "CheckMark", (int)SystemErr.Err_CutTask_FIND_MARK_FAIL,
                        string.Format("-->[{0}][组{1}] Mark{2}自动查找失败 ({3})", platStr, MSINDEX + 1, markIndex, Lang.T("-->运行:-->MARK点查找失败")));
                    if (string.IsNullOrEmpty(msg))
                        msg = (markIndex == 2)
                            ? Lang.T("Mark2点寻找失败！")
                            : Lang.T("Mark1点寻找失败！");
                    return false;
                }

                // 开启手动校正：隐藏搜索/模板框并启用画布交互，便于人工对准十字中心
                System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                {
                    MainWindow.cameraPage.rect.Visibility = Visibility.Hidden;
                    MainWindow.cameraPage.rect1.Visibility = Visibility.Hidden;
                    MainWindow.cameraPage.curRect.Visibility = Visibility.Hidden;
                    MainWindow.cameraPage.ellipse1.Visibility = Visibility.Hidden;
                    MainWindow.cameraPage.ShowMarkDoubleLine(null, null, false);
                    MainWindow.cameraPage.canvas.IsEnabled = true;
                    MainWindow.mainWindow.ManualCalMarkPopup.VerticalOffset = 360;
                    MainWindow.mainWindow.ManualCalMarkPopup.HorizontalOffset = MainWindow.cameraPage.canvas.Width + 50;
                    MainWindow.mainWindow.ManualCalMarkPopup.IsOpen = true;
                }));
                global.ManualCalMarkEvent.WaitOne();
                System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                {
                    MainWindow.cameraPage.canvas.IsEnabled = false;
                }));

                if (global.ManualOK)
                {
                    manualCorrected = true;
                    float curposX = 0, curposY = 0;
                    global.motion.GetPosition(global.CurrCut.AxisX, ref curposX, ref err);
                    global.motion.GetPosition(global.CurrPlat.DevParameter.AxisIndex, ref curposY, ref err);
                    if (global.CurrPlat.PlatName == 1)
                    {
                        switch (markIndex)
                        {
                            case 1:
                                global.leftParameter.CurMarkPoint1.X = curposX;
                                global.leftParameter.CurMarkPoint1.Y = curposY;
                                break;
                            case 2:
                                global.leftParameter.CurMarkPoint2.X = curposX;
                                global.leftParameter.CurMarkPoint2.Y = curposY;
                                break;
                            case 3:
                                global.LCut.MarkSearch = true;
                                break;
                        }
                    }
                    else
                    {
                        switch (markIndex)
                        {
                            case 1:
                                global.rightParameter.CurMarkPoint1.X = curposX;
                                global.rightParameter.CurMarkPoint1.Y = curposY;
                                break;
                            case 2:
                                global.rightParameter.CurMarkPoint2.X = curposX;
                                global.rightParameter.CurMarkPoint2.Y = curposY;
                                break;
                        }
                    }

                    Common.Common.WriteMessage(false, ThisFile, "CheckMark", (int)SystemErr.Err_CutTask_FIND_MARK_FAIL,
                        string.Format("-->[{0}][组{1}] Mark{2}自动查找失败，已手动修正至(X:{3:F3}, Y:{4:F3})", platStr, MSINDEX + 1, markIndex, curposX, curposY));
                    return true;
                }
                else
                {
                    Common.Common.WriteMessage(false, ThisFile, "CheckMark", (int)SystemErr.Err_CutTask_FIND_MARK_FAIL,
                        string.Format("-->[{0}][组{1}] Mark{2}自动查找失败且取消手动修正", platStr, MSINDEX + 1, markIndex));
                    if (string.IsNullOrEmpty(msg))
                        msg = (markIndex == 2)
                            ? Lang.T("Mark2点寻找失败！")
                            : Lang.T("Mark1点寻找失败！");
                    return false;
                }
            }
            return true;
        }
        private void PlatformRunTreadFun()
        {
            long markExposure = 0;
            long progExposure = 0;
            if (global.CurrPlat.PlatName == 1)
            {
                markExposure = global.leftParameter.LightFunction3;
                progExposure = global.leftParameter.LightFunction4;
                global.cameraOne.ExposureTime = markExposure;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                markExposure = global.rightParameter.LightFunction3;
                progExposure = global.rightParameter.LightFunction4;
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    global.cameraTwo.ExposureTime = markExposure;
                }
                else
                {
                    global.cameraOne.ExposureTime = markExposure;
                }
            }
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (MainWindow.cameraPage.Slider_ExposureTime != null && markExposure > 0)
                {
                    double clamped = markExposure;
                    if (MainWindow.cameraPage.Slider_ExposureTime.Maximum > MainWindow.cameraPage.Slider_ExposureTime.Minimum)
                    {
                        if (clamped < MainWindow.cameraPage.Slider_ExposureTime.Minimum)
                            clamped = MainWindow.cameraPage.Slider_ExposureTime.Minimum;
                        if (clamped > MainWindow.cameraPage.Slider_ExposureTime.Maximum)
                            clamped = MainWindow.cameraPage.Slider_ExposureTime.Maximum;
                    }
                    MainWindow.cameraPage.Slider_ExposureTime.Value = clamped;
                }
            }));

            run = true;
            string msg = "";
            float[] poslist = new float[2];
            bool visionPara = true;
            float cameraFocal = 0;
            err = 0;
            string platStr = (global.CurrPlat.PlatName == 1) ? "左平台" : "右平台";
            Common.Common.WriteMessage(true, ThisFile, "PlatformRunTreadFun", (int)SystemErr.Err_None,
                string.Format("-->[{0}][组{1}] 台板进入，开始查找Mark点...", platStr, MSINDEX + 1));

            //判定是否需要Mark点对位
            if (global.CurrPlat.PlatName == 1)
            {
                EnabledUI(global.LPlat.PlatName, false);
                //20260707
                bool hasMark1Img = global.leftParameter.ImageMark1 != null
                    && MSINDEX >= 0 && MSINDEX < global.leftParameter.ImageMark1.Length
                    && global.leftParameter.ImageMark1[MSINDEX] != null;
                if (!hasMark1Img && !global.systemParameter.IgnoreMark)
                {
                    
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先设定基础MARK点再操作"), MessageButton.Yes, MessageLevel.None);
                    Common.Common.WriteMessage(false, ThisFile, "PlatformRunTreadFun", (int)SystemErr.Err_None,"-->" + Lang.T("左台板") + Lang.T("请先设定基础MARK点再操作"));

                    run = false;
                    INITCOMPLETE = false;
                    global.cameraOne.ExposureTime = progExposure;
                    RestoreProgramCameraVisuals(progExposure);
                    return;
                }
                //visionPara = global.systemParameter.LeftVisionParaPosition;
                if (global.leftParameter.BaseMarkPoint1[MSINDEX].X == 0 && global.leftParameter.BaseMarkPoint1[MSINDEX].Y == 0)
                {
                    global.leftParameter.BaseMarkPoint1[MSINDEX].X = global.systemParameter.RsLimit_X / 4;
                    global.leftParameter.BaseMarkPoint1[MSINDEX].Y = global.systemParameter.LeftCuttingPosition;
                }
                poslist = new float[] { global.leftParameter.BaseMarkPoint1[MSINDEX].X, global.leftParameter.BaseMarkPoint1[MSINDEX].Y };
                cameraFocal = global.leftParameter.CameraFocalDistance;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                EnabledUI(global.RPlat.PlatName, false);
                bool hasMark1Img = global.rightParameter.ImageMark1 != null
                    && MSINDEX >= 0 && MSINDEX < global.rightParameter.ImageMark1.Length
                    && global.rightParameter.ImageMark1[MSINDEX] != null;
                if (!hasMark1Img && !global.systemParameter.IgnoreMark)
                {
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先设定基础MARK点再操作"), MessageButton.Yes, MessageLevel.None);

                    run = false;
                    INITCOMPLETE = false;
                    Common.Common.WriteMessage(false, ThisFile, "PlatformRunTreadFun", (int)SystemErr.Err_None, "-->" + Lang.T("右台板") + Lang.T("请先设定基础MARK点再操作"));
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                        global.cameraTwo.ExposureTime = progExposure;
                    else
                        global.cameraOne.ExposureTime = progExposure;
                    RestoreProgramCameraVisuals(progExposure);
                    return;
                }
                //visionPara = global.systemParameter.RightVisionParaPosition;
                if (global.rightParameter.BaseMarkPoint1[MSINDEX].X == 0 && global.rightParameter.BaseMarkPoint1[MSINDEX].Y == 0)
                {
                    global.rightParameter.BaseMarkPoint1[MSINDEX].X = global.systemParameter.RsLimit_X * 3 / 4;
                    global.rightParameter.BaseMarkPoint1[MSINDEX].Y = global.systemParameter.RightCuttingPosition;
                }
                poslist = new float[] { global.rightParameter.BaseMarkPoint1[MSINDEX].X, global.rightParameter.BaseMarkPoint1[MSINDEX].Y };
                cameraFocal = global.rightParameter.CameraFocalDistance;
            }
            if (global.CurrPlat.CurrPlatPos != PlatPos.SafePos)
            {
                bool ret = global.CurrCut.MoveZToSafe(ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                //当前逻辑实际存在问题 如果是铣刀锯片一体机 需要单独处理逻辑
                if (global.systemParameter.spindlesType == SpindlesType.Saw)
                {
                    //旋转R轴
                    MainWindow.cameraPage.SetCursor(true, true);
                    ret = global.CurrCut.AxisRRotateForUI(true, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    this.Dispatcher.Invoke(new Action(() =>
                    {
                        Cb_AngleSelect.SelectedIndex = 1;
                    }));

                }

                if (!visionPara)
                {
                    ret = global.CurrPlat.MoveToWork(ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    EnabledUI(global.CurrPlat.PlatName, true);
                }
                else
                {
                    ret = global.CurrPlat.MoveToWork(ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    //移动到Mark1点位（收紧XY定位容差至0.01mm，与标靶测试保持一致）
                    int[] axislist = { Xaxis, Yaxis };
                    ret = global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = global.motion.WaitAxis(axislist, poslist, 0.01f, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    //相机移动到焦点位
                    ret = global.motion.Move(Zaxis, cameraFocal, true, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = global.motion.WaitAxis(Zaxis, cameraFocal, 0.1f, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    if (global.CurrPlat.PlatName == 1)
                    {
                        PathIndex = global.leftParameter.CutAmountStart - 1;
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        PathIndex = global.rightParameter.CutAmountStart - 1;
                    }

                    bool manual1 = false;
                    if (global.systemParameter.IgnoreMark)
                    {
                        ret = true;
                    }
                    else
                    {
                        ret = CheckMark(1, ref msg, out manual1);
                    }
                    if (!ret)
                    {
                        goto ERR;
                    }

                    PointF baseMark1 = (global.CurrPlat.PlatName == 1)
                        ? global.leftParameter.BaseMarkPoint1[MSINDEX]
                        : global.rightParameter.BaseMarkPoint1[MSINDEX];
                    if (global.systemParameter.IgnoreMark)
                    {
                        if (global.CurrPlat.PlatName == 1)
                        {
                            global.leftParameter.CurMarkPoint1.X = baseMark1.X;
                            global.leftParameter.CurMarkPoint1.Y = baseMark1.Y;
                        }
                        else if (global.CurrPlat.PlatName == 2)
                        {
                            global.rightParameter.CurMarkPoint1.X = baseMark1.X;
                            global.rightParameter.CurMarkPoint1.Y = baseMark1.Y;
                        }
                    }
                    PointF curMark1 = (global.CurrPlat.PlatName == 1)
                        ? global.leftParameter.CurMarkPoint1
                        : global.rightParameter.CurMarkPoint1;
                    float dstX = curMark1.X - baseMark1.X;
                    float dstY = curMark1.Y - baseMark1.Y;
                    float dst = (float)Math.Sqrt(dstX * dstX + dstY * dstY);
                    bool mark1WithinLimit = (dst <= global.systemParameter.MarkDeviationUpperLimit);
                    string mark1Tag = global.systemParameter.IgnoreMark ? "已忽略(沿用原始)" : (manual1 ? "手动修正成功" : "查找成功");
                    LogMarkComparison(global.CurrPlat.PlatName, 1, MSINDEX, curMark1, baseMark1, global.systemParameter.MarkDeviationUpperLimit, mark1WithinLimit, mark1Tag);
                    if (!mark1WithinLimit)
                    {
                        msg = string.Format("{0} (ΔX:{1:+0.000;-0.000;0.000}, ΔY:{2:+0.000;-0.000;0.000}, 距离:{3:F3}mm > 上限:{4:F3}mm)",
                            Lang.T("Mark1点偏差值大于设定上限！"),
                            dstX, dstY, dst, global.systemParameter.MarkDeviationUpperLimit);
                        goto ERR;
                    }

                    // 参考对位界面标靶测试：找到 Mark1 后将相机居中对准实际 Mark1，使画面十字中心与 Mark 实体一致
                    if (!global.systemParameter.IgnoreMark && !manual1)
                    {
                        float[] centerPos1 = { curMark1.X, curMark1.Y };
                        ret = global.motion.InterpolationMove(axislist.Length, axislist, centerPos1, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        ret = global.motion.WaitAxis(axislist, centerPos1, 0.01f, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }

                    //查找第二组mark 点
                    if (global.CurrPlat.PlatName == 1)
                    {
                        //20260707
                        bool hasMark2Img = global.leftParameter.ImageMark2 != null
                            && MSINDEX >= 0 && MSINDEX < global.leftParameter.ImageMark2.Length
                            && global.leftParameter.ImageMark2[MSINDEX] != null;
                        if ((!hasMark2Img && !global.systemParameter.IgnoreMark) ||
                            (global.leftParameter.BaseMarkPoint2[MSINDEX].X == 0 && global.leftParameter.BaseMarkPoint2[MSINDEX].Y == 0 && global.systemParameter.IgnoreMark))
                        {
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先设定基础MARK点再操作"), MessageButton.Yes, MessageLevel.None);
                            Common.Common.WriteMessage(false, ThisFile, "PlatformRunTreadFun", (int)SystemErr.Err_None, "-->" + Lang.T("左台板") + Lang.T("请先设定基础MARK点再操作"));
                            run = false;
                            INITCOMPLETE = false;
                            global.cameraOne.ExposureTime = progExposure;
                            RestoreProgramCameraVisuals(progExposure);
                            return;
                        }

                        if (global.leftParameter.BaseMarkPoint2[MSINDEX].X == 0 && global.leftParameter.BaseMarkPoint2[MSINDEX].Y == 0)
                        {
                            global.leftParameter.BaseMarkPoint2[MSINDEX].X = global.systemParameter.RsLimit_X / 4;
                            global.leftParameter.BaseMarkPoint2[MSINDEX].Y = global.systemParameter.LeftCuttingPosition;
                        }
                        poslist = new float[] { global.leftParameter.BaseMarkPoint2[MSINDEX].X, global.leftParameter.BaseMarkPoint2[MSINDEX].Y };
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        //20260707
                        bool hasMark2Img = global.rightParameter.ImageMark2 != null
                            && MSINDEX >= 0 && MSINDEX < global.rightParameter.ImageMark2.Length
                            && global.rightParameter.ImageMark2[MSINDEX] != null;
                        if ((!hasMark2Img && !global.systemParameter.IgnoreMark) ||
                            (global.rightParameter.BaseMarkPoint2[MSINDEX].X == 0 && global.rightParameter.BaseMarkPoint2[MSINDEX].Y == 0 && global.systemParameter.IgnoreMark))
                        {
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先设定基础MARK点再操作"), MessageButton.Yes, MessageLevel.None);
                            Common.Common.WriteMessage(false, ThisFile, "PlatformRunTreadFun", (int)SystemErr.Err_None, "-->" + Lang.T("右台板") + Lang.T("请先设定基础MARK点再操作"));
                            run = false;
                            INITCOMPLETE = false;
                            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                global.cameraTwo.ExposureTime = progExposure;
                            else
                                global.cameraOne.ExposureTime = progExposure;
                            RestoreProgramCameraVisuals(progExposure);
                            return;
                        }
                        if (global.rightParameter.BaseMarkPoint2[MSINDEX].X == 0 && global.rightParameter.BaseMarkPoint2[MSINDEX].Y == 0)
                        {
                            global.rightParameter.BaseMarkPoint2[MSINDEX].X = global.systemParameter.RsLimit_X * 3 / 4;
                            global.rightParameter.BaseMarkPoint2[MSINDEX].Y = global.systemParameter.RightCuttingPosition;
                        }
                        poslist = new float[] { global.rightParameter.BaseMarkPoint2[MSINDEX].X, global.rightParameter.BaseMarkPoint2[MSINDEX].Y };
                    }

                    bool manual2 = false;
                    if (global.systemParameter.IgnoreMark)
                    {
                        ret = true;
                    }
                    else
                    {
                        ret = global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        ret = global.motion.WaitAxis(axislist, poslist, 0.01f, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        ret = CheckMark(2, ref msg, out manual2);
                    }
                    if (!ret)
                    {
                        goto ERR;
                    }

                    PointF baseMark2 = (global.CurrPlat.PlatName == 1)
                        ? global.leftParameter.BaseMarkPoint2[MSINDEX]
                        : global.rightParameter.BaseMarkPoint2[MSINDEX];
                    if (global.systemParameter.IgnoreMark)
                    {
                        if (global.CurrPlat.PlatName == 1)
                        {
                            global.leftParameter.CurMarkPoint2.X = baseMark2.X;
                            global.leftParameter.CurMarkPoint2.Y = baseMark2.Y;
                        }
                        else if (global.CurrPlat.PlatName == 2)
                        {
                            global.rightParameter.CurMarkPoint2.X = baseMark2.X;
                            global.rightParameter.CurMarkPoint2.Y = baseMark2.Y;
                        }
                    }
                    PointF curMark2 = (global.CurrPlat.PlatName == 1)
                        ? global.leftParameter.CurMarkPoint2
                        : global.rightParameter.CurMarkPoint2;
                    dstX = curMark2.X - baseMark2.X;
                    dstY = curMark2.Y - baseMark2.Y;
                    dst = (float)Math.Sqrt(dstX * dstX + dstY * dstY);
                    bool mark2WithinLimit = (dst <= global.systemParameter.MarkDeviationUpperLimit);
                    string mark2Tag = global.systemParameter.IgnoreMark ? "已忽略(沿用原始)" : (manual2 ? "手动修正成功" : "查找成功");
                    LogMarkComparison(global.CurrPlat.PlatName, 2, MSINDEX, curMark2, baseMark2, global.systemParameter.MarkDeviationUpperLimit, mark2WithinLimit, mark2Tag);
                    if (!mark2WithinLimit)
                    {
                        msg = string.Format("{0} (ΔX:{1:+0.000;-0.000;0.000}, ΔY:{2:+0.000;-0.000;0.000}, 距离:{3:F3}mm > 上限:{4:F3}mm)",
                            Lang.T("Mark2点偏差值大于设定上限！"),
                            dstX, dstY, dst, global.systemParameter.MarkDeviationUpperLimit);
                        goto ERR;
                    }

                    // 参考对位界面标靶测试：找到 Mark2 后将相机居中对准实际 Mark2
                    if (!global.systemParameter.IgnoreMark && !manual2)
                    {
                        float[] centerPos2 = { curMark2.X, curMark2.Y };
                        ret = global.motion.InterpolationMove(axislist.Length, axislist, centerPos2, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        ret = global.motion.WaitAxis(axislist, centerPos2, 0.01f, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }

                    LogMarkPairSummary(global.CurrPlat.PlatName, MSINDEX, baseMark1, baseMark2, curMark1, curMark2);
                    EnabledUI(global.CurrPlat.PlatName, true);
                }
            }
            run = false;
            INITCOMPLETE = true;
            if (global.CurrPlat.PlatName == 1)
            {
                global.cameraOne.ExposureTime = progExposure;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    global.cameraTwo.ExposureTime = progExposure;
                }
                else
                {
                    global.cameraOne.ExposureTime = progExposure;
                }
            }
            RestoreProgramCameraVisuals(progExposure);
            this.Dispatcher.Invoke(new Action(() =>
            {
                MainWindow.cameraPage.canvas.IsEnabled = true;
            }));
            return;
        ERR:
            if (global.CurrPlat.PlatName == 1)
            {
                global.cameraOne.ExposureTime = progExposure;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    global.cameraTwo.ExposureTime = progExposure;
                }
                else
                {
                    global.cameraOne.ExposureTime = progExposure;
                }
            }
            RestoreProgramCameraVisuals(progExposure);
            run = false;
            INITCOMPLETE = false;
            if (global.CurrPlat.PlatName == 1)
            {
                EnabledUI(global.LPlat.PlatName, false);
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                EnabledUI(global.RPlat.PlatName, false);
            }
            this.Dispatcher.Invoke(new Action(() =>
            {
                MainWindow.cameraPage.canvas.IsEnabled = false;
            }));
            Enum e = EnumTool.GetEnumByValue(typeof(SystemErr), err.ToString());
            if (string.IsNullOrEmpty(msg))
                msg = Lang.T("查找MARK点出现异常，异常消息：") + EnumTool.GetEnumDescription(e);
            Common.Common.WriteMessage(false, ThisFile, "PlatformRunTreadFun", err != 0 ? err : (int)SystemErr.Err_CutTask_FIND_MARK_FAIL,
                string.Format("-->[{0}][组{1}] Mark查找终止: {2}", platStr, MSINDEX + 1, msg));
            //MessageBox.Show(msg, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
            Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);

        }

        private void EnabledUI(int PlatformIndex, bool Enable)
        {
            try
            {
                //左平台
                if (global.CurrPlat.PlatName == 1)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {

                        Btn_Program1.IsEnabled = Enable;
                        Btn_Program2.IsEnabled = Enable;
                        Btn_Program3.IsEnabled = Enable;
                        Btn_Program4.IsEnabled = Enable;
                        Btn_Program5.IsEnabled = Enable;
                        Btn_Program6.IsEnabled = Enable;
                        Btn_Program7.IsEnabled = Enable;
                        Bt_ScanWindow.IsEnabled = Enable;
                        Bt_Save.IsEnabled = Enable;
                        Cb_EnableScan.IsEnabled = Enable;
                        Cb_EnableTrackScan.IsEnabled = Enable;
                        Cb_PlungeCutCheck_Copy1.IsEnabled = Enable;
                        Cb_EnableAltimetry.IsEnabled = Enable;
                        Bt_CutVision.IsEnabled = Enable;
                        if (Enable)
                        {
                          
                            Bt_Scan.IsEnabled = (bool)Cb_EnableScan.IsChecked || (bool)Cb_EnableTrackScan.IsChecked; 
                            Bt_EditAltimetryPos.IsEnabled = (bool)Cb_EnableAltimetry.IsChecked;
                        }
                        else
                        {
                            Bt_Scan.IsEnabled = Enable;
                            Bt_EditAltimetryPos.IsEnabled = Enable;
                        }
                        //Cb_PlungeCutCheck.IsEnabled = Enable;
                        //Cb_BackCutCheck.IsEnabled = Enable;
                        Cb_MarkGroupSelect.IsEnabled = Enable;
                        Btn_CopySectionData.IsEnabled = Enable;
                        Cb_AngleSelect.IsEnabled = Enable;
                        Btn_Angle.IsEnabled = Enable;
                    }));
                    if (Enable && !MSELECT)
                    {
                        BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.LeftProjPath, global.systemParameter.LeftProjName);
                        //global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;
                        lParamOrg = BinaryFormatterClass.Deserialize() as LRParam;
                        global.leftParameter.KeySt = -1;
                        lParamOrg.KeySt = -1;
                        if (CurPoint1.X != 0 && CurPoint1.Y != 0)
                            global.leftParameter.CurMarkPoint1 = CurPoint1;
                        if (CurPoint2.X != 0 && CurPoint2.Y != 0)
                            global.leftParameter.CurMarkPoint2 = CurPoint2;
                        if (global.leftParameter.dt == null)
                        {
                            global.leftParameter.dt = new System.Data.DataTable();
                            global.leftParameter.InitDataTable();
                        }
                        if (global.leftParameter.appointDt == null)
                        {
                            global.leftParameter.appointDt = new System.Data.DataTable();
                            global.leftParameter.InitAppointDataTable();
                        }
                        if (global.leftParameter.sappointDt == null)
                        {

                            global.leftParameter.sappointDt = new System.Data.DataTable();
                            global.leftParameter.InitShiftingAppointDataTable();
                        }


                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            RefreshDataGridFun();
                            Cb_PlungeCutCheck.IsChecked = global.leftParameter.PlungeCutCheck;
                            Cb_BackCutCheck.IsChecked = global.leftParameter.BackCutCheck;
                            Cb_EnableAltimetry.IsChecked = global.leftParameter.EnableAltimetry;
                            Cb_EnableScan.IsChecked = global.leftParameter.EnableScan;
                            Cb_EnableTrackScan.IsChecked = global.leftParameter.EnableTrackScan;
                            Bt_Scan.IsEnabled = ((bool)Cb_EnableScan.IsChecked || (bool)Cb_EnableTrackScan.IsChecked);
                            Bt_EditAltimetryPos.IsEnabled = (bool)Cb_EnableAltimetry.IsChecked;
                            RefreshMeaHtDataGrid();
                            RefreshScanDataGrid();
                            if (status6 == 2)
                                Btn_Program6_Click(null, null);
                            if (global.leftParameter.Workpiece > 1)
                            {
                                MuchMarkGrid.Visibility = Visibility.Visible;
                                //if (!MSELECT)
                                {
                                    Cb_MarkGroupSelect.Items.Clear();
                                    for (int i = 0; i < global.leftParameter.Workpiece; i++)
                                        Cb_MarkGroupSelect.Items.Add((i + 1).ToString());
                                    Cb_MarkGroupSelect.SelectedIndex = 0;

                                    ds.Clear();
                                    DataTable dataTable = new DataTable();
                                    dataTable = global.leftParameter.dt.Clone();
                                    for (int i = 0; i < global.leftParameter.Workpiece; i++)
                                    {
                                        dataTable = new DataTable();
                                        dataTable = global.leftParameter.dt.Clone();
                                        ds.Add(dataTable);
                                    }
                                    dataTable = new DataTable();
                                    dataTable = global.leftParameter.dt.Clone();
                                    int MI = 1;

                                    for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                                    {
                                        switch (Convert.ToInt32(global.leftParameter.dt.Rows[i][11].ToString()))
                                        {
                                            case 7:
                                                if (Convert.ToInt32(global.leftParameter.dt.Rows[i][2].ToString()) > 1)
                                                {
                                                    ds[Convert.ToInt32(global.leftParameter.dt.Rows[i][2].ToString()) - 2] = dataTable.Copy();

                                                    MI++;
                                                }

                                                dataTable = new DataTable();
                                                dataTable = global.leftParameter.dt.Clone();
                                                break;
                                            default:
                                                dataTable.ImportRow(global.leftParameter.dt.Rows[i]);
                                                break;
                                        }
                                    }
                                    ds[MI - 1] = dataTable.Copy();

                                    global.leftParameter.dt = ds[0].Copy();
                                    for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                                        global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                                }
                            }
                            else
                            {
                                MuchMarkGrid.Visibility = Visibility.Hidden;
                            }
                       RefreshDataGrid();
                        }));

                    }
                }
                //右平台
                else if (global.CurrPlat.PlatName == 2)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        Btn_Program1.IsEnabled = Enable;
                        Btn_Program2.IsEnabled = Enable;
                        Btn_Program3.IsEnabled = Enable;
                        Btn_Program4.IsEnabled = Enable;
                        Btn_Program5.IsEnabled = Enable;
                        Btn_Program6.IsEnabled = Enable;
                        Btn_Program7.IsEnabled = Enable;
                        Bt_ScanWindow.IsEnabled = Enable;
                        Bt_Save.IsEnabled = Enable;
                        Cb_EnableScan.IsEnabled = Enable;
                        Cb_EnableTrackScan.IsEnabled = Enable;
                        Cb_EnableTrackScan.IsEnabled = Enable;
                        Cb_EnableTrackScan.IsEnabled = Enable;
                        Cb_PlungeCutCheck_Copy1.IsEnabled = Enable;
                        Cb_EnableAltimetry.IsEnabled = Enable;
                        Bt_CutVision.IsEnabled = Enable;
                        if (Enable)
                        {
                            Bt_Scan.IsEnabled = (bool)Cb_EnableScan.IsChecked || (bool)Cb_EnableTrackScan.IsChecked;
                            Bt_EditAltimetryPos.IsEnabled = (bool)Cb_EnableAltimetry.IsChecked;
                        }
                        else
                        {
                            Bt_Scan.IsEnabled = Enable;
                            Bt_EditAltimetryPos.IsEnabled = Enable;
                        }
                        //Cb_PlungeCutCheck.IsEnabled = Enable;
                        //Cb_BackCutCheck.IsEnabled = Enable;
                        Cb_MarkGroupSelect.IsEnabled = Enable;
                        Btn_CopySectionData.IsEnabled = Enable;
                        Cb_AngleSelect.IsEnabled = Enable;
                        Btn_Angle.IsEnabled = Enable;
                    }));
                    if (Enable && !MSELECT)
                    {
                        BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.RightProjPath, global.systemParameter.RightProjName);
                        //global.rightParameter = BinaryFormatterClass.Deserialize() as LRParam;
                        rParamOrg = BinaryFormatterClass.Deserialize() as LRParam;
                        global.rightParameter.KeySt = -1;
                        rParamOrg.KeySt = -1;
                        if (CurPoint1.X != 0 && CurPoint1.Y != 0)
                            global.rightParameter.CurMarkPoint1 = CurPoint1;
                        if (CurPoint2.X != 0 && CurPoint2.Y != 0)
                            global.rightParameter.CurMarkPoint2 = CurPoint2;
                        if (global.rightParameter.dt == null)
                        {
                            global.rightParameter.dt = new System.Data.DataTable();
                            global.rightParameter.InitDataTable();
                        }
                        if (global.rightParameter.appointDt == null)
                        {
                            global.rightParameter.appointDt = new System.Data.DataTable();
                            global.rightParameter.InitAppointDataTable();
                        }
                        if (global.rightParameter.sappointDt == null)
                        {
                            global.rightParameter.sappointDt = new System.Data.DataTable();
                            global.rightParameter.InitShiftingAppointDataTable();
                        }
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            RefreshDataGridFun();
                            RefreshMeaHtDataGrid();
                            RefreshScanDataGrid();
                            Cb_PlungeCutCheck.IsChecked = global.rightParameter.PlungeCutCheck;
                            Cb_BackCutCheck.IsChecked = global.rightParameter.BackCutCheck;
                            Cb_EnableAltimetry.IsChecked = global.rightParameter.EnableAltimetry;
                            Cb_EnableScan.IsChecked = global.rightParameter.EnableScan;
                            Cb_EnableTrackScan.IsChecked = global.rightParameter.EnableTrackScan;
                            Bt_Scan.IsEnabled = (bool)Cb_EnableScan.IsChecked || (bool)Cb_EnableTrackScan.IsChecked;
                            Bt_EditAltimetryPos.IsEnabled = (bool)Cb_EnableAltimetry.IsChecked;
                            if (status6 == 2)
                                Btn_Program6_Click(null, null);
                            if (global.rightParameter.Workpiece > 1)
                            {
                                MuchMarkGrid.Visibility = Visibility.Visible;
                                //if (!MSELECT)
                                {
                                    Cb_MarkGroupSelect.Items.Clear();
                                    for (int i = 0; i < global.rightParameter.Workpiece; i++)
                                        Cb_MarkGroupSelect.Items.Add((i + 1).ToString());
                                    Cb_MarkGroupSelect.SelectedIndex = 0;

                                    ds.Clear();
                                    DataTable dataTable = new DataTable();
                                    dataTable = global.rightParameter.dt.Clone();
                                    for (int i = 0; i < global.rightParameter.Workpiece; i++)
                                    {
                                        dataTable = new DataTable();
                                        dataTable = global.rightParameter.dt.Clone();
                                        ds.Add(dataTable);

                                    }
                                    dataTable = new DataTable();
                                    dataTable = global.rightParameter.dt.Clone();
                                    int MI = 1;
                                    for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                                    {
                                        switch (Convert.ToInt32(global.rightParameter.dt.Rows[i][11].ToString()))
                                        {
                                            case 7:
                                                if (Convert.ToInt32(global.rightParameter.dt.Rows[i][2].ToString()) > 1)
                                                {
                                                    ds[Convert.ToInt32(global.rightParameter.dt.Rows[i][2].ToString()) - 2] = dataTable.Copy();
                                                    MI++;
                                                }

                                                dataTable = new DataTable();
                                                dataTable = global.rightParameter.dt.Clone();
                                                break;
                                            default:
                                                dataTable.ImportRow(global.rightParameter.dt.Rows[i]);
                                                break;
                                        }
                                    }
                                    ds[MI - 1] = dataTable.Copy();

                                    global.rightParameter.dt = ds[0].Copy();
                                    for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                                        global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                                }
                            }
                            else
                            {
                                MuchMarkGrid.Visibility = Visibility.Hidden;
                            }
                            RefreshDataGrid();
                        }));

                    }
                }
                else if (!Enable)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        Btn_Program1.IsEnabled = Enable;
                        Btn_Program2.IsEnabled = Enable;
                        Btn_Program3.IsEnabled = Enable;
                        Btn_Program4.IsEnabled = Enable;
                        Btn_Program5.IsEnabled = Enable;
                        Btn_Program6.IsEnabled = Enable;
                        Btn_Program7.IsEnabled = Enable;
                        Bt_ScanWindow.IsEnabled = Enable;
                        Bt_Save.IsEnabled = Enable;
                        Bt_Scan.IsEnabled = (bool)Cb_EnableScan.IsChecked || (bool)Cb_EnableTrackScan.IsChecked; 
                        Cb_EnableScan.IsEnabled = Enable;
                        Cb_EnableTrackScan.IsEnabled = Enable;
                        Cb_PlungeCutCheck_Copy1.IsEnabled = Enable;
                        Bt_EditAltimetryPos.IsEnabled = (bool)Cb_EnableAltimetry.IsChecked;
                        Cb_EnableAltimetry.IsEnabled = Enable;
                        //Cb_PlungeCutCheck.IsEnabled = Enable;
                        //Cb_BackCutCheck.IsEnabled = Enable;
                        MuchMarkGrid.Visibility = Visibility.Hidden;
                        Cb_MarkGroupSelect.IsEnabled = Enable;
                        Btn_CopySectionData.IsEnabled = Enable;
                        Cb_AngleSelect.IsEnabled = Enable;
                        Btn_Angle.IsEnabled = Enable;
                    }));
                }
            }
            catch (Exception ex)
            {
                Common.Common.WriteMessage(false, ThisFile, "EnabledUI", (int)SystemErr.Err_SYSTEM_Enable_FAIL, Lang.T("操作:") + Lang.T("EnabledUI异常") + ex.Message);
            }
        }


        private void Button_Click(object sender, RoutedEventArgs e)//退出ProgramWindow窗口，更新
        {
            MainWindow.cameraPage.Btn_Grage.Visibility = Visibility.Visible;
            if (!Common.Common.CheckPathData(global.CurrPlat.PlatName))
                return;
            {
                global.CurrCut.MoveZToSafe(ref err);
                Common.Common.MoveRToSafe(ref err);
                //if(! MoveRToSafe(ref err))
                // {
                //     Seprays.Core.Control.MessageWindow.ShowDialog("R轴运行到安全位异常，异常详细信息：" + Common.Common.GetErrDescription(err), MessageButton.Yes, MessageLevel.Warn);
                //     return;
                // }
                MainWindow.mainWindow.MainControlEnable37(true);
                USTEP = 200;
                uRun = false;
                INITCOMPLETE = false;
                MSINDEX = 0;
                //global.cameraOne.UserSetSave();
                global.leftParameter.BtSt = -1;
                global.leftParameter.KeySt = -1;
                global.leftParameter.BaseMarkPoint1St = false;
                global.leftParameter.BaseMarkPoint2St = false;
                global.rightParameter.BtSt = -1;
                global.rightParameter.KeySt = -1;
                global.rightParameter.BaseMarkPoint1St = false;
                global.rightParameter.BaseMarkPoint2St = false;
                SaveProject();
                DeletePath();
                if (global.CurrPlat.PlatName == 1)
                {
                    ResetDataTable(1);
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    ResetDataTable(2);
                }
                RefreshDataGridFun();

                MainWindow.mainWindow.RightDataGridMenuPopup.IsOpen = false;
                MainWindow.mainWindow.ShowMainMenu();
                MainWindow.mainWindow.RightDataGrid.IsEnabled = true;
                MainWindow.mainWindow.LeftDataGrid.IsEnabled = true;
                MainWindow.mainWindow.sidePanel.Visibility = Visibility.Visible;
                MainWindow.cameraPage.CameraPopup.IsOpen = false;
                global.CurrCut.MoveToCameraFocalDistance(false, false, ref MoErr);
                if (global.Machine.currMachineState == MachineState.OPERATE)
                {
                    global.Machine.SetMachineState(MachineState.STANDBY);
                }

                //退出界面时检查检视按钮是否有取消，没有取消则手动取消，防止下次进入界面时黑屏
                if (status5 == 2)
                {
                    status5 = 1;
                    Btn_Program5.Style = FindResource("ButtonStyle22") as Style;
                    MainWindow.cameraPage.img.Visibility = Visibility.Visible;
                    MainWindow.cameraPage.rect2.Visibility = Visibility.Visible;
                    MainWindow.cameraPage.ellipse.Visibility = Visibility.Visible;
                    if (global.systemParameter.spindlesType == SpindlesType.Saw)
                    {
                        MainWindow.cameraPage.ellipse.Visibility = Visibility.Hidden;
                        MainWindow.cameraPage.rect1.Visibility = Visibility.Hidden;
                    }
                    MainWindow.cameraPage.lineV.Visibility = Visibility.Visible;
                    MainWindow.cameraPage.lineH.Visibility = Visibility.Visible;
                    DeletePath();
                    Btn_Program1.IsEnabled = true;
                    Btn_Program2.IsEnabled = true;
                    Btn_Program3.IsEnabled = true;
                    Btn_Program4.IsEnabled = true;
                    Btn_Program5.IsEnabled = true;
                    Btn_Program6.IsEnabled = true;
                    Btn_Program7.IsEnabled = true;
                    Cb_EnableScan.IsEnabled = true;
                    Cb_EnableTrackScan.IsEnabled = true;
                    Cb_MarkGroupSelect.IsEnabled = true;
                    Cb_PlungeCutCheck_Copy1.IsEnabled = true;
                    Btn_CopySectionData.IsEnabled = true;
                    Cb_EnableAltimetry.IsEnabled = true;
                    Bt_Scan.IsEnabled = (bool)Cb_EnableScan.IsChecked || (bool)Cb_EnableTrackScan.IsChecked; ;
                    Bt_EditAltimetryPos.IsEnabled = (bool)Cb_EnableAltimetry.IsChecked;
                    Bt_ScanWindow.IsEnabled = true;
                }

            }
            //20260525
            MainWindow.cameraPage.Dispatcher.BeginInvoke(new Action(() =>
            {
                MainWindow.cameraPage.ShowEdgeLine(new PointF(0, 0), new PointF(0, 0), false);
                MainWindow.cameraPage.ShowMarkDoubleLine(null, null, false);
                MainWindow.cameraPage.Cb_MillingCutterMarkLine.IsChecked = false;
                MainWindow.cameraPage.Cb_EnableCursor.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.Cb_EnableCursor.IsChecked = false;
                MainWindow.cameraPage.EnableCursor = false;
                MainWindow.cameraPage.Tb_Cursor.Visibility = Visibility.Hidden;
            }));
            MainWindow.mainWindow.RightDataGrid.IsEnabled = false;
            MainWindow.mainWindow.LeftDataGrid.IsEnabled = false;
            MainWindow.cameraPage.SaveLight();
            Common.Common.CloseAllLed();
            //global.isKeyPressing = false;
            //global.isMouseMoving = false;
            //global.isKeyUnEnable = false;
        }
        private void SaveProject()
        {
            #region
            //this.Dispatcher.Invoke(new Action(() =>
            //{
            //    if (status1 == 2)
            //        Btn_Program1_Click(null, null);
            //    if (status2 == 2)
            //        Btn_Program1_Click(null, null);
            //    if (status3 == 2)
            //        Btn_Program3_Click(null, null);
            //    if (status4 == 2)
            //        Btn_Program4_Click(null, null);
            //    if (status5 == 2)
            //        Btn_Program5_Click(null, null);
            //    if (status6 == 2)
            //        Btn_Program6_Click(null, null);
            //    if (status7 == 2)
            //        Btn_Program7_Click(null, null);

            //    if (global.CurrPlat.PlatName == 1)
            //    {
            //        try
            //        {
            //            global.leftParameter.PlungeCutCheck = (bool)Cb_PlungeCutCheck.IsChecked;
            //            global.leftParameter.BackCutCheck = (bool)Cb_BackCutCheck.IsChecked;
            //            if (lParamOrg != null)
            //            {
            //                try
            //                {
            //                    lParamOrg.CurMarkPoint1.X = global.leftParameter.CurMarkPoint1.X;
            //                    lParamOrg.CurMarkPoint1.Y = global.leftParameter.CurMarkPoint1.Y;
            //                    lParamOrg.CurMarkPoint2.X = global.leftParameter.CurMarkPoint2.X;
            //                    lParamOrg.CurMarkPoint2.Y = global.leftParameter.CurMarkPoint2.Y;
            //                }
            //                catch
            //                { }
            //                if (global.leftParameter.Workpiece > 1)
            //                {
            //                    //ds[Cb_MarkGroupSelect.SelectedIndex] = global.leftParameter.dt.Copy();
            //                    ResetDataTable(1);
            //                }
            //                if (!CompareObj(lParamOrg, global.leftParameter)/* || global.systemParameter.LightFunction4 != global.cameraOne.ExposureTime*/)
            //                {
            //                    MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["SAVE_PROGRAM"] as string, MessageButton.YesNo, MessageLevel.None);
            //                    //if (MessageBox.Show(System.Windows.Application.Current.Resources["SAVE_PROGRAM"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.YesNo, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.Yes)
            //                    if(r.Type  ==  ResultType.Yes)
            //                    {
            //                        try
            //                        {
            //                            global.cameraOne.UserSetSave();//调用相机方法，保存相机参数

            //                        }
            //                        catch (Exception ex)
            //                        {
            //                            Common.Common.WriteMessage(false, ThisFile, "Button_Click", (int)SystemErr.Err_Camera_Save_Failed, System.Windows.Application.Current.Resources["ACTION"] as string + System.Windows.Application.Current.Resources["USER_SET_SAVE_LEFT_FAILED_2"] as string + ex);
            //                        }
            //                        if (!Directory.Exists(global.systemParameter.LeftProjPath))
            //                        {
            //                            Directory.CreateDirectory(global.systemParameter.LeftProjPath);
            //                        }
            //                        MainWindow.mainWindow.SetLeftCutAmount();
            //                        MainWindow.mainWindow.SetLeftCutAmountUI();

            //                        Common.Common.SaveProductData(true);
            //                    }
            //                    else
            //                    {
            //                        BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.LeftProjPath, global.systemParameter.LeftProjName);
            //                        global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;
            //                    }
            //                }
            //            }
            //        }
            //        catch
            //        { }
            //    }
            //    else if (global.CurrPlat.PlatName == 2)
            //    {
            //        try
            //        {
            //            global.rightParameter.PlungeCutCheck = (bool)Cb_PlungeCutCheck.IsChecked;
            //            global.rightParameter.BackCutCheck = (bool)Cb_BackCutCheck.IsChecked;
            //            if (rParamOrg != null)
            //            {
            //                try
            //                {
            //                    rParamOrg.CurMarkPoint1.X = global.rightParameter.CurMarkPoint1.X;
            //                    rParamOrg.CurMarkPoint1.Y = global.rightParameter.CurMarkPoint1.Y;
            //                    rParamOrg.CurMarkPoint2.X = global.rightParameter.CurMarkPoint2.X;
            //                    rParamOrg.CurMarkPoint2.Y = global.rightParameter.CurMarkPoint2.Y;
            //                }
            //                catch
            //                { }
            //                if (global.rightParameter.Workpiece > 1)
            //                {
            //                    //ds[Cb_MarkGroupSelect.SelectedIndex] = global.rightParameter.dt.Copy();
            //                    ResetDataTable(2);
            //                }
            //                if (!CompareObj(rParamOrg, global.rightParameter))
            //                {
            //                    MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["SAVE_PROGRAM"] as string, MessageButton.YesNo, MessageLevel.None);
            //                    //if (MessageBox.Show(System.Windows.Application.Current.Resources["SAVE_PROGRAM"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.YesNo, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.Yes)
            //                    if(r.Type  ==  ResultType.Yes)
            //                    {
            //                        try
            //                        {
            //                            global.cameraOne.UserSetSave();

            //                        }
            //                        catch (Exception ex)
            //                        {
            //                            Common.Common.WriteMessage(false, ThisFile, "Button_Click", (int)SystemErr.Err_Camera_Save_Failed, System.Windows.Application.Current.Resources["ACTION"] as string + System.Windows.Application.Current.Resources["USER_SET_SAVE_RIGHT_FAILED"] as string + ex);
            //                        }
            //                        if (!Directory.Exists(global.systemParameter.RightProjPath))
            //                        {
            //                            Directory.CreateDirectory(global.systemParameter.RightProjPath);
            //                        }
            //                        MainWindow.mainWindow.SetRightCutAmount();
            //                        MainWindow.mainWindow.SetRightCutAmountUI();
            //                        Common.Common.SaveProductData(false);
            //                    }
            //                    else
            //                    {
            //                        BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.RightProjPath, global.systemParameter.RightProjName);
            //                        global.rightParameter = BinaryFormatterClass.Deserialize() as LRParam;
            //                    }
            //                }
            //            }
            //        }
            //        catch (Exception ex)
            //        {
            //            Common.Common.WriteMessage(false, ThisFile, "Button_Click", (int)SystemErr.Err_System_Save_Failed, System.Windows.Application.Current.Resources["ACTION"] as string + System.Windows.Application.Current.Resources["PARAM_SAVE_ERR"] as string + ex);
            //        }
            //    }
            //}));
            #endregion
            MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("是否保存程序"), MessageButton.YesNo, MessageLevel.None);
            if (r.Type == ResultType.Yes)
            {
                this.Dispatcher.Invoke(new Action(() =>
                {

                    //RefreshDataGridFun();
                    if (!Common.Common.CheckPathData(global.CurrPlat.PlatName))
                    {
                        Bt_Save.Focusable = false;
                        return;
                    }

                    if (global.leftParameter.BtSt == 1 || global.rightParameter.BtSt == 1)
                    {
                        Btn_Program1_Click(null, null);
                    }
                    if (global.leftParameter.BtSt == 2 || global.rightParameter.BtSt == 2)
                    {
                        Btn_Program2_Click(null, null);
                    }
                    Bt_Save.Focusable = false;
                    global.leftParameter.BtSt = -1;
                    global.leftParameter.BaseMarkPoint1St = false;
                    global.leftParameter.BaseMarkPoint2St = false;
                    global.rightParameter.BtSt = -1;
                    global.rightParameter.BaseMarkPoint1St = false;
                    global.rightParameter.BaseMarkPoint2St = false;

                    try
                    {
                        global.cameraOne.UserSetSave();
                    }
                    catch
                    { }
                    if (global.CurrPlat.PlatName == 1)
                    {
                        try
                        {
                            global.leftParameter.PlungeCutCheck = (bool)Cb_PlungeCutCheck.IsChecked;
                            global.leftParameter.BackCutCheck = (bool)Cb_BackCutCheck.IsChecked;
                            if (global.leftParameter.Workpiece > 1)
                            {
                                if (lParamOrg != null)
                                {
                                    ds[Cb_MarkGroupSelect.SelectedIndex] = global.leftParameter.dt.Copy();
                                    ResetDataTable(1);
                                }
                            }
                            if (!Directory.Exists(global.systemParameter.LeftProjPath))
                            {
                                Directory.CreateDirectory(global.systemParameter.LeftProjPath);
                            }
                            Common.Common.SaveProductData(true);

                            global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;
                            lParamOrg = BinaryFormatterClass.Deserialize() as LRParam;
                            MainWindow.mainWindow.SetLeftCutAmount();
                            MainWindow.mainWindow.SetLeftCutAmountUI();
                            if (global.leftParameter.Workpiece > 1 && ds.Count > 0)
                            {
                                global.leftParameter.dt = ds[MSINDEX].Copy();
                                for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                                    global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                            }
                            RefreshDataGrid();

                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("保存成功"), MessageButton.Yes, MessageLevel.None);
                            //如果保存则更新副本
                            dtLeftCopy = global.leftParameter.dt;
                            dtRightCopy = global.rightParameter.dt;
                        }
                        catch (Exception ex)
                        {
                            MyLog.ErrLog(" ERR:" + ex);
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("保存失败"), MessageButton.Yes, MessageLevel.Error);
                        }
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        try
                        {
                            global.rightParameter.PlungeCutCheck = (bool)Cb_PlungeCutCheck.IsChecked;
                            global.rightParameter.BackCutCheck = (bool)Cb_BackCutCheck.IsChecked;
                            if (global.rightParameter.Workpiece > 1)
                            {
                                if (rParamOrg != null)
                                {
                                    ds[Cb_MarkGroupSelect.SelectedIndex] = global.rightParameter.dt.Copy();
                                    ResetDataTable(2);
                                }
                            }
                            if (!Directory.Exists(global.systemParameter.RightProjPath))
                            {
                                Directory.CreateDirectory(global.systemParameter.RightProjPath);
                            }
                            Common.Common.SaveProductData(false);
                            global.rightParameter = BinaryFormatterClass.Deserialize() as LRParam;
                            rParamOrg = BinaryFormatterClass.Deserialize() as LRParam;
                            MainWindow.mainWindow.SetRightCutAmount();
                            MainWindow.mainWindow.SetRightCutAmountUI();
                            if (global.rightParameter.Workpiece > 1 && ds.Count > 0)
                            {
                                global.rightParameter.dt = ds[MSINDEX].Copy();
                                for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                                    global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                            }
                            RefreshDataGrid();
                            //MessageBox.Show(System.Windows.Application.Current.Resources["SAVE_SUCC"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("保存成功"), MessageButton.Yes, MessageLevel.None);
                            //如果保存则更新副本
                            dtLeftCopy = global.leftParameter.dt;
                            dtRightCopy = global.rightParameter.dt;
                        }
                        catch (Exception ex)
                        {
                            MyLog.ErrLog(" ERR:" + ex);
                            //MessageBox.Show(System.Windows.Application.Current.Resources["SAVE_FAIL"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("保存失败"), MessageButton.Yes, MessageLevel.Error);
                        }
                    }
                }));
            }
            else //如果不保存则用副本代替
            {
                global.leftParameter.dt = dtLeftCopy;
                global.rightParameter.dt = dtRightCopy;
            }
        }
        public void ResetDataTable(int index)
        {

            if (index == 1)
            {
                if (global.leftParameter.Workpiece > 1 && ds.Count > 0)
                {
                    global.leftParameter.dt.Rows.Clear();
                    //global.leftParameter.dt = lParamOrg.dt.Clone();
                    for (int i = 0; i < global.leftParameter.Workpiece; i++)
                    {
                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), "M", (i + 1).ToString(), global.leftParameter.BaseMarkPoint1[i].X.ToString("f3"), global.leftParameter.BaseMarkPoint1[i].Y.ToString("f3"), "", "", global.leftParameter.BaseMarkPoint2[i].X.ToString("f3"), global.leftParameter.BaseMarkPoint2[i].Y.ToString("f3"), "10", "20", 7);
                        global.leftParameter.dt.Merge(ds[i]);
                    }
                    for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                        global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                }
            }
            else if (index == 2)
            {
                if (global.rightParameter.Workpiece > 1 && ds.Count > 0)
                {
                    global.rightParameter.dt.Rows.Clear();
                    //global.rightParameter.dt = rParamOrg.dt.Clone();
                    for (int i = 0; i < global.rightParameter.Workpiece; i++)
                    {
                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), "M", (i + 1).ToString(), global.rightParameter.BaseMarkPoint1[i].X.ToString("f3"), global.rightParameter.BaseMarkPoint1[i].Y.ToString("f3"), "", "", global.rightParameter.BaseMarkPoint2[i].X.ToString("f3"), global.rightParameter.BaseMarkPoint2[i].Y.ToString("f3"), "10", "20", 7);
                        global.rightParameter.dt.Merge(ds[i]);
                    }
                    for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                        global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                }
            }
        }
        private void MoveToCameraFocalDistance(bool status)
        {
            try
            {
                global.CurrCut.MoveToCameraFocalDistance(status, false, ref MoErr);
            }
            catch
            {
                //MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Z轴异常！\r\n请检查参数。"), MessageButton.Yes, MessageLevel.Error);
            }
        }

        private bool MoveToCameraFocalDistance1(bool status, int PlatformIndex)
        {
            bool Re_bool = false;

            //if (PlatformIndex == 1)
            //{
            Re_bool = global.CurrCut.MoveToCameraFocalDistance(status, false, ref MoErr);
            //}
            //else
            //{
            //    Re_bool =  global.RCutter.MoveToCameraFocalDistance(status, false, ref MoErr);
            //}
            return Re_bool;
        }
        int status1 = 1;

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Program1_Click(object sender, RoutedEventArgs e)
        {

            //PointF p1 = new PointF();PointF  p2=new PointF();
            //PointF p0 = new PointF(100, 100);
            //MainWindow.cameraPage.ProcessEdgeOffset(p0,0, true, false, ref p1, ref p2);
            if (!Common.Common.CheckPathData(global.CurrPlat.PlatName))
                return;
            //if (status1 == 2)
            //    return;
            Btn_Program1.Focusable = false;
            if (status1 == 1)
            {
                status1 = 2;
                Btn_Program1.Style = FindResource("ButtonStyle15") as Style;

                if (status2 == 2)
                    Btn_Program2_Click(sender, e);
                if (status3 == 2)
                    Btn_Program3_Click(sender, e);
                if (status4 == 2)
                    Btn_Program4_Click(sender, e);
                if (status5 == 2)
                    Btn_Program5_Click(sender, e);
                if (status6 == 2)
                    Btn_Program6_Click(sender, e);
                if (status7 == 2)
                    Btn_Program7_Click(sender, e);
                Rb_Path1.IsEnabled = true;
                Rb_Path2.IsEnabled = true;
                Rb_Path3.IsEnabled = true;
                Rb_Path4.IsEnabled = true;
                Rb_Path5.IsEnabled = true;
                Rb_Path6.IsEnabled = true;
                Cb_PlungeCutCheck.IsEnabled = true;
                Cb_VisionCutCheck.IsEnabled = true;
                Cb_BackCutCheck.IsEnabled = true;
                Cb_Return.IsEnabled = true;
                Cb_Again.IsEnabled = true;

                Rb_1Mill.IsEnabled = false;
                Rb_2Saw.IsEnabled = false;
                Btn_Program2.IsEnabled = false;
                Btn_Program3.IsEnabled = false;
                Btn_Program4.IsEnabled = false;
                Btn_Program5.IsEnabled = false;
                Btn_Program6.IsEnabled = false;
                Btn_Program7.IsEnabled = false;

                Bt_Scan.IsEnabled = false;
                Bt_EditAltimetryPos.IsEnabled = false;
                Cb_EnableScan.IsEnabled = false;
                Cb_EnableTrackScan.IsEnabled = false;
                Cb_PlungeCutCheck_Copy1.IsEnabled = false;
                Cb_EnableAltimetry.IsEnabled = false;
                Bt_ScanWindow.IsEnabled = false;
                Btn_CopySectionData.IsEnabled = false;
                PathTypeStep = 0;
                Cb_MarkGroupSelect.IsEnabled = false;
                global.leftParameter.BtSt = 1;
                global.rightParameter.BtSt = 1;

                if (global.CurrPlat.PlatName == 1)
                    Common.Common.WriteMessage(true, ThisFile, "Btn_Program1_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("程式左平台新增：按下"));
                else if (global.CurrPlat.PlatName == 2)
                    Common.Common.WriteMessage(true, ThisFile, "Btn_Program1_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("程式右平台新增：按下"));

            }
            else
            {
                status1 = 1;
                Btn_Program1.Style = FindResource("ButtonStyle14") as Style;
                Rb_Path1.IsEnabled = false;
                Rb_Path2.IsEnabled = false;
                Rb_Path3.IsEnabled = false;
                Rb_Path4.IsEnabled = false;
                Rb_Path5.IsEnabled = false;
                Rb_Path6.IsEnabled = false;
                Cb_PlungeCutCheck.IsEnabled = false;
                Cb_VisionCutCheck.IsEnabled = false;
                Cb_BackCutCheck.IsEnabled = false;
                Cb_Return.IsEnabled = false;
                Cb_Again.IsEnabled = false;

                Rb_1Mill.IsEnabled = true;
                Rb_2Saw.IsEnabled = true;
                Btn_Program1.IsEnabled = true;
                Btn_Program2.IsEnabled = true;
                Btn_Program3.IsEnabled = true;
                Btn_Program4.IsEnabled = true;
                Btn_Program5.IsEnabled = true;
                Btn_Program6.IsEnabled = true;
                Btn_Program7.IsEnabled = true;
                Btn_CopySectionData.IsEnabled = true;
                Cb_MarkGroupSelect.IsEnabled = true;
                Cb_PlungeCutCheck.IsChecked = false;
                Cb_BackCutCheck.IsChecked = false;
                Cb_PlungeCutCheck.Focusable = false;
                Cb_BackCutCheck.Focusable = false;
                Cb_Return.IsChecked = false;
                Cb_Again.IsChecked = false;
                Cb_VisionCutCheck.IsChecked = false;
                global.leftParameter.BtSt = -1;
                global.rightParameter.BtSt = -1;
                Cb_EnableTrackScan.IsEnabled = true;
                Cb_EnableScan.IsEnabled = true;
                Cb_PlungeCutCheck_Copy1.IsEnabled = true;
                Cb_EnableAltimetry.IsEnabled = true;
                Bt_Scan.IsEnabled = (bool)Cb_EnableScan.IsChecked || (bool)Cb_EnableTrackScan.IsChecked; 
                Bt_EditAltimetryPos.IsEnabled = (bool)Cb_EnableAltimetry.IsChecked;
                Bt_ScanWindow.IsEnabled = true;
            }
        }

        int status2 = 1;

        /// <summary>
        /// 插入
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Program2_Click(object sender, RoutedEventArgs e)
        {
            if (global.CurrPlat.PlatName == 1)
            {
                if (MainWindow.mainWindow.LeftDataGrid.Items.Count == 0)
                    return;
            }
            else
            {
                if (MainWindow.mainWindow.RightDataGrid.Items.Count == 0)
                    return;
            }
            if (PathTypeStep > 0)
            {
                if (!Common.Common.CheckPathData(global.CurrPlat.PlatName))
                    return;
            }
            if (status1 == 2)
            {
                //MessageBox.Show(System.Windows.Application.Current.Resources["OP_END_ADD"] as string);
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请结束新增操作"), MessageButton.Yes, MessageLevel.None);
                return;
            }
            Btn_Program2.Focusable = false;
            if (status2 == 1)
            {
                status2 = 2;
                Btn_Program2.Style = FindResource("ButtonStyle17") as Style;

                if (status1 == 2)
                    Btn_Program1_Click(sender, e);
                if (status3 == 2)
                    Btn_Program3_Click(sender, e);
                if (status4 == 2)
                    Btn_Program4_Click(sender, e);
                if (status5 == 2)
                    Btn_Program5_Click(sender, e);
                if (status6 == 2)
                    Btn_Program6_Click(sender, e);
                if (status7 == 2)
                    Btn_Program7_Click(sender, e);

                Rb_Path1.IsEnabled = true;
                Rb_Path2.IsEnabled = true;
                Rb_Path3.IsEnabled = true;
                Rb_Path4.IsEnabled = true;
                Rb_Path5.IsEnabled = true;
                Rb_Path6.IsEnabled = true;
                Cb_PlungeCutCheck.IsEnabled = true;
                Cb_VisionCutCheck.IsEnabled = true;
                Cb_BackCutCheck.IsEnabled = true;
                Cb_Return.IsEnabled = true;
                Cb_Again.IsEnabled = true;
                Rb_1Mill.IsEnabled = false;
                Rb_2Saw.IsEnabled = false; 
                Cb_MarkGroupSelect.IsEnabled = false;
                Btn_Program1.IsEnabled = false;
                Btn_Program3.IsEnabled = false;
                Btn_Program4.IsEnabled = false;
                Btn_Program5.IsEnabled = false;
                Btn_Program6.IsEnabled = false;
                Btn_Program7.IsEnabled = false;
                Bt_Scan.IsEnabled = false;
                Bt_EditAltimetryPos.IsEnabled = false;
                Cb_EnableScan.IsEnabled = false;
                Cb_EnableTrackScan.IsEnabled = false;
                Cb_PlungeCutCheck_Copy1.IsEnabled = false;
                Cb_EnableAltimetry.IsEnabled = false;
                Bt_ScanWindow.IsEnabled = false;
                Btn_CopySectionData.IsEnabled = false;
                // PathTypeStep = 0;
                // global.leftParameter.BtSt = 2;
                //  global.rightParameter.BtSt = 2;
                InsertPopup.VerticalOffset = -InsertPopupGrid.Height;
                InsertPopup.HorizontalOffset = 10;
                InsertPopup.IsOpen = true;

                if (global.CurrPlat.PlatName == 1)
                    Common.Common.WriteMessage(true, ThisFile, "Btn_Program2_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("程式左平台插入：按下"));
                else if (global.CurrPlat.PlatName == 2)
                    Common.Common.WriteMessage(true, ThisFile, "Btn_Program2_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("程式右平台插入：按下"));


            }
            else
            {
                status2 = 1;
                Rb_Path1.IsEnabled = false;
                Rb_Path2.IsEnabled = false;
                Rb_Path3.IsEnabled = false;
                Rb_Path4.IsEnabled = false;
                Rb_Path5.IsEnabled = false;
                Rb_Path6.IsEnabled = false;
                Cb_PlungeCutCheck.IsEnabled = false;
                Cb_VisionCutCheck.IsEnabled = false;
                Cb_BackCutCheck.IsEnabled = false;
                Cb_Return.IsEnabled = false;
                Cb_Again.IsEnabled = false;
                Rb_1Mill.IsEnabled = true;

                Rb_2Saw.IsEnabled = true; 
                Btn_Program1.IsEnabled = true;
                Btn_Program2.IsEnabled = true;
                Btn_Program3.IsEnabled = true;
                Btn_Program4.IsEnabled = true;
                Btn_Program5.IsEnabled = true;
                Btn_Program6.IsEnabled = true;
                Btn_Program7.IsEnabled = true;
                Cb_EnableScan.IsEnabled = true;
                Cb_EnableTrackScan.IsEnabled = true;
                Cb_MarkGroupSelect.IsEnabled = true;
                Cb_PlungeCutCheck_Copy1.IsEnabled = true;
                Cb_EnableAltimetry.IsEnabled = true;
                Btn_CopySectionData.IsEnabled = true;
                Bt_Scan.IsEnabled = (bool)Cb_EnableScan.IsChecked || (bool)Cb_EnableTrackScan.IsChecked;
                Bt_EditAltimetryPos.IsEnabled = (bool)Cb_EnableAltimetry.IsChecked;
                Bt_ScanWindow.IsEnabled = true;
                Cb_PlungeCutCheck.IsChecked = false;
                Cb_BackCutCheck.IsChecked = false;
                Cb_PlungeCutCheck.Focusable = false;
                Cb_BackCutCheck.Focusable = false;
                Cb_Return.IsChecked = false;
                Cb_Again.IsChecked = false;
                global.leftParameter.BtSt = -1;
                global.rightParameter.BtSt = -1;
                try
                {
                    if (global.CurrPlat.PlatName == 1)
                    {
                        int PathType = 0;
                        if (Rb_Path1.IsChecked.Value)
                        {
                            PathType = 1;
                            for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                            {
                                if (global.leftParameter.dt.Rows[i][0].ToString() == InsertPos.ToString())
                                {
                                    if (string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][3].ToString()) && string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][4].ToString()))
                                    {
                                        global.leftParameter.dt.Rows.RemoveAt(i);
                                        for (int ix = 0; ix < global.leftParameter.dt.Rows.Count; ix++)
                                        {
                                            global.leftParameter.dt.Rows[ix][0] = (ix + 1).ToString();
                                        }
                                        break;
                                    }
                                }
                            }
                        }
                        else if (Rb_Path2.IsChecked.Value)
                        {
                            PathType = 2;
                            for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                            {
                                if (global.leftParameter.dt.Rows[i][0].ToString() == InsertPos.ToString())
                                {
                                    if (string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][3].ToString()) && string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][4].ToString()))
                                    {
                                        global.leftParameter.dt.Rows.RemoveAt(i);
                                        for (int ix = 0; ix < global.leftParameter.dt.Rows.Count; ix++)
                                        {
                                            global.leftParameter.dt.Rows[ix][0] = (ix + 1).ToString();
                                        }
                                        break;
                                    }
                                }
                            }
                        }
                        else if (Rb_Path3.IsChecked.Value)
                        {
                            PathType = 3;
                            for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                            {
                                if (global.leftParameter.dt.Rows[i][0].ToString() == InsertPos.ToString())
                                {
                                    if (string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][3].ToString()) && string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][4].ToString()))
                                    {
                                        global.leftParameter.dt.Rows.RemoveAt(i);
                                        global.leftParameter.dt.Rows.RemoveAt(i);
                                        for (int ix = 0; ix < global.rightParameter.dt.Rows.Count; ix++)
                                        {
                                            global.leftParameter.dt.Rows[ix][0] = (ix + 1).ToString();
                                        }
                                        break;
                                    }
                                }
                            }
                        }
                        else if (Rb_Path4.IsChecked.Value)
                        {
                            PathType = 4;
                            for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                            {
                                if (global.leftParameter.dt.Rows[i][0].ToString() == InsertPos.ToString())
                                {
                                    if (string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][3].ToString()) && string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][4].ToString()))
                                    {
                                        global.leftParameter.dt.Rows.RemoveAt(i);
                                        for (int ix = 0; ix < global.leftParameter.dt.Rows.Count; ix++)
                                        {
                                            global.leftParameter.dt.Rows[ix][0] = (ix + 1).ToString();
                                        }
                                        break;
                                    }
                                }
                            }
                        }
                        else if (Rb_Path5.IsChecked.Value)
                        {
                            PathType = 5;
                            for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                            {
                                if (global.leftParameter.dt.Rows[i][0].ToString() == InsertPos.ToString())
                                {
                                    if (string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][3].ToString()) && string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][4].ToString()))
                                    {
                                        global.leftParameter.dt.Rows.RemoveAt(i);
                                        for (int ix = 0; ix < global.leftParameter.dt.Rows.Count; ix++)
                                        {
                                            global.leftParameter.dt.Rows[ix][0] = (ix + 1).ToString();
                                        }
                                        break;
                                    }
                                }
                            }
                        }
                        else if (Rb_Path6.IsChecked.Value)
                        {
                            PathType = 6;
                            for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                            {
                                if (global.leftParameter.dt.Rows[i][0].ToString() == InsertPos.ToString())
                                {
                                    if (string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][3].ToString()) && string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][4].ToString()))
                                    {
                                        global.leftParameter.dt.Rows.RemoveAt(i);
                                        global.leftParameter.dt.Rows.RemoveAt(i);
                                        global.leftParameter.dt.Rows.RemoveAt(i);
                                        for (int ix = 0; ix < global.leftParameter.dt.Rows.Count; ix++)
                                        {
                                            global.leftParameter.dt.Rows[ix][0] = (ix + 1).ToString();
                                        }
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        int PathType;
                        if (Rb_Path1.IsChecked.Value)
                        {
                            PathType = 1;
                            for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                            {
                                if (global.rightParameter.dt.Rows[i][0].ToString() == InsertPos.ToString())
                                {
                                    if (string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][3].ToString()) && string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][4].ToString()))
                                    {
                                        global.rightParameter.dt.Rows.RemoveAt(i);
                                        for (int ix = 0; ix < global.rightParameter.dt.Rows.Count; ix++)
                                        {
                                            global.rightParameter.dt.Rows[ix][0] = (ix + 1).ToString();
                                        }
                                        break;
                                    }
                                }
                            }
                        }
                        else if (Rb_Path2.IsChecked.Value)
                        {
                            PathType = 2;
                            for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                            {
                                if (global.rightParameter.dt.Rows[i][0].ToString() == InsertPos.ToString())
                                {
                                    if (string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][3].ToString()) && string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][4].ToString()))
                                    {
                                        global.rightParameter.dt.Rows.RemoveAt(i);
                                        for (int ix = 0; ix < global.rightParameter.dt.Rows.Count; ix++)
                                        {
                                            global.rightParameter.dt.Rows[ix][0] = (ix + 1).ToString();
                                        }
                                        break;
                                    }
                                }
                            }
                        }
                        else if (Rb_Path3.IsChecked.Value)
                        {
                            PathType = 3;
                            for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                            {
                                if (global.rightParameter.dt.Rows[i][0].ToString() == InsertPos.ToString())
                                {
                                    if (string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][3].ToString()) && string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][4].ToString()))
                                    {
                                        global.rightParameter.dt.Rows.RemoveAt(i);
                                        global.rightParameter.dt.Rows.RemoveAt(i);
                                        for (int ix = 0; ix < global.rightParameter.dt.Rows.Count; ix++)
                                        {
                                            global.rightParameter.dt.Rows[ix][0] = (ix + 1).ToString();
                                        }
                                        break;
                                    }
                                }
                            }
                        }
                        else if (Rb_Path4.IsChecked.Value)
                        {
                            PathType = 4;
                            for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                            {
                                if (global.rightParameter.dt.Rows[i][0].ToString() == InsertPos.ToString())
                                {
                                    if (string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][3].ToString()) && string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][4].ToString()))
                                    {
                                        global.rightParameter.dt.Rows.RemoveAt(i);
                                        for (int ix = 0; ix < global.rightParameter.dt.Rows.Count; ix++)
                                        {
                                            global.rightParameter.dt.Rows[ix][0] = (ix + 1).ToString();
                                        }
                                        break;
                                    }
                                }
                            }
                        }
                        else if (Rb_Path5.IsChecked.Value)
                        {
                            PathType = 5;
                            for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                            {
                                if (global.rightParameter.dt.Rows[i][0].ToString() == InsertPos.ToString())
                                {
                                    if (string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][3].ToString()) && string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][4].ToString()))
                                    {
                                        global.rightParameter.dt.Rows.RemoveAt(i);
                                        for (int ix = 0; ix < global.rightParameter.dt.Rows.Count; ix++)
                                        {
                                            global.rightParameter.dt.Rows[ix][0] = (ix + 1).ToString();
                                        }
                                        break;
                                    }
                                }
                            }
                        }
                        else if (Rb_Path6.IsChecked.Value)
                        {
                            PathType = 6;
                            for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                            {
                                if (global.rightParameter.dt.Rows[i][0].ToString() == InsertPos.ToString())
                                {
                                    if (string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][3].ToString()) && string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][4].ToString()))
                                    {
                                        global.rightParameter.dt.Rows.RemoveAt(i);
                                        global.rightParameter.dt.Rows.RemoveAt(i);
                                        global.rightParameter.dt.Rows.RemoveAt(i);
                                        for (int ix = 0; ix < global.rightParameter.dt.Rows.Count; ix++)
                                        {
                                            global.rightParameter.dt.Rows[ix][0] = (ix + 1).ToString();
                                        }
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
                catch { }
                //this.Dispatcher.Invoke(new Action(() =>
                //{
                    MainWindow.mainWindow.RefreshDataGridPos(global.CurrPlat.PlatName, InsertPos - 1, 3);
                //}));

              
                InsertPos = 0;
                InsertPopup.IsOpen = false;
                Btn_Program2.Style = FindResource("ButtonStyle16") as Style;

            }
        }

        private void Btn_InsertOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int angle = 0;
                int cutter = 0;
                PathTypeStep = 0;
                global.leftParameter.BtSt = 2;

                global.rightParameter.BtSt = 2; 
                if ((bool)Rb_2Saw.IsChecked)
                {
                    angle = Convert.ToInt32(Cb_AngleSelect.Text);
                    cutter = 1;
                }
                int PathType = 0;
                if (Rb_Path1.IsChecked.Value)
                {
                    PathType = 1;
                }
                else if (Rb_Path2.IsChecked.Value)
                {
                    if (Cb_VisionCutCheck.IsChecked.Value)
                    {
                        PathType = 100;
                    }
                    else
                    {
                        PathType = 2;
                    }
                }
                else if (Rb_Path3.IsChecked.Value)
                {
                    PathType = 3;
                }
                else if (Rb_Path4.IsChecked.Value)
                {
                    PathType = 4;
                }
                else if (Rb_Path5.IsChecked.Value)
                {
                    PathType = 5;
                }
                else if (Rb_Path6.IsChecked.Value)
                {
                    PathType = 6;
                }
                if (global.CurrPlat.PlatName == 1)
                {
                    InsertPos = Convert.ToInt32(Tb_Number.Text);

                    if (Convert.ToInt32(global.leftParameter.dt.Rows[InsertPos - 1][11]) == 32)
                    {
                        InsertPos -= 1;
                    }
                    else if (Convert.ToInt32(global.leftParameter.dt.Rows[InsertPos - 1][11]) == 62)
                    {
                        InsertPos -= 1;
                    }
                    else if (Convert.ToInt32(global.leftParameter.dt.Rows[InsertPos - 1][11]) == 63)
                    {
                        InsertPos -= 2;
                    }
                    switch (PathType)
                    {
                        case 1:
                            DataRow dr = global.leftParameter.dt.NewRow();
                            dr[0] = InsertPos;
                            dr[1] = Lang.T("线");
                            dr[2] = "00";
                            dr[9] = global.systemParameter.LeftCutSpeed.ToString();
                            dr[10] = global.systemParameter.LeftUpCutter.ToString();
                            dr[11] = PathType;
                            dr[12] = angle;
                            dr[13] = cutter;
                            global.leftParameter.dt.Rows.InsertAt(dr, InsertPos - 1);
                            break;
                        case 2:
                            DataRow dr2 = global.leftParameter.dt.NewRow();
                            dr2[0] = InsertPos;
                            dr2[1] = Lang.T("点");
                            dr2[2] = "00";
                            dr2[9] = global.systemParameter.LeftCutSpeed.ToString();
                            dr2[10] = global.systemParameter.LeftUpCutter.ToString();
                            dr2[11] = PathType;
                            dr2[12] = angle;
                            dr2[13] = cutter;
                            global.leftParameter.dt.Rows.InsertAt(dr2, InsertPos - 1);
                            break;
                        case 100:
                            DataRow dr100 = global.leftParameter.dt.NewRow();
                            dr100[0] = InsertPos;
                            dr100[1] = "检测";
                            dr100[2] = "100";
                            dr100[9] = global.systemParameter.LeftCutSpeed.ToString();
                            dr100[10] = global.systemParameter.LeftUpCutter.ToString();
                            dr100[11] = PathType;
                            dr100[12] = angle;
                            dr100[13] = cutter;
                            global.leftParameter.dt.Rows.InsertAt(dr100, InsertPos - 1);
                            break;
                        case 4:
                            DataRow dr4 = global.leftParameter.dt.NewRow();
                            dr4[0] = InsertPos;
                            dr4[1] = Lang.T("弧");
                            dr4[2] = "00";
                            dr4[9] = global.systemParameter.LeftCutSpeed.ToString();
                            dr4[10] = global.systemParameter.LeftUpCutter.ToString();
                            dr4[11] = PathType;
                            dr4[12] = angle;
                            dr4[13] = cutter;
                            global.leftParameter.dt.Rows.InsertAt(dr4, InsertPos - 1);
                            break;
                        case 5:
                            DataRow dr5 = global.leftParameter.dt.NewRow();
                            dr5[0] = InsertPos;
                            dr5[1] = Lang.T("圆");
                            dr5[2] = "00";
                            dr5[9] = global.systemParameter.LeftCutSpeed.ToString();
                            dr5[10] = global.systemParameter.LeftUpCutter.ToString();
                            dr5[11] = PathType;
                            dr5[12] = angle;
                            dr5[13] = cutter;
                            global.leftParameter.dt.Rows.InsertAt(dr5, InsertPos - 1);
                            break;
                        case 3:
                            DataRow dr31 = global.leftParameter.dt.NewRow();
                            dr31[0] = InsertPos;
                            dr31[1] = Lang.T("L型1");
                            dr31[2] = "00";
                            dr31[9] = global.systemParameter.LeftCutSpeed.ToString();
                            dr31[10] = global.systemParameter.LeftUpCutter.ToString();
                            dr31[11] = 31;
                            dr31[12] = angle;
                            dr31[13] = cutter;
                            global.leftParameter.dt.Rows.InsertAt(dr31, InsertPos - 1);
                            DataRow dr32 = global.leftParameter.dt.NewRow();
                            dr32[0] = InsertPos;
                            dr32[1] = Lang.T("L型2");
                            dr32[2] = "00";
                            dr32[9] = global.systemParameter.LeftCutSpeed.ToString();
                            dr32[10] = global.systemParameter.LeftUpCutter.ToString();
                            dr32[11] = 32;
                            dr32[12] = angle;
                            dr32[13] = cutter;
                            global.leftParameter.dt.Rows.InsertAt(dr32, InsertPos);
                            break;
                        case 6:
                            DataRow dr61 = global.leftParameter.dt.NewRow();
                            dr61[0] = InsertPos;
                            dr61[1] = Lang.T("⨆型1");
                            dr61[2] = "00";
                            dr61[9] = global.systemParameter.LeftCutSpeed.ToString();
                            dr61[10] = global.systemParameter.LeftUpCutter.ToString();
                            dr61[11] = 61;
                            dr61[12] = angle;
                            dr61[13] = cutter;
                            global.leftParameter.dt.Rows.InsertAt(dr61, InsertPos - 1);
                            DataRow dr62 = global.leftParameter.dt.NewRow();
                            dr62[0] = InsertPos;
                            dr62[1] = Lang.T("⨆型2");
                            dr62[2] = "00";
                            dr62[9] = global.systemParameter.LeftCutSpeed.ToString();
                            dr62[10] = global.systemParameter.LeftUpCutter.ToString();
                            dr62[11] = 62;
                            dr62[12] = angle;
                            dr62[13] = cutter;
                            global.leftParameter.dt.Rows.InsertAt(dr62, InsertPos);

                            DataRow dr63 = global.leftParameter.dt.NewRow();
                            dr63[0] = InsertPos;
                            dr63[1] = Lang.T("⨆型3");
                            dr63[2] = "00";
                            dr63[9] = global.systemParameter.LeftCutSpeed.ToString();
                            dr63[10] = global.systemParameter.LeftUpCutter.ToString();
                            dr63[11] = 63;
                            dr63[12] = angle;
                            dr63[13] = cutter;
                            global.leftParameter.dt.Rows.InsertAt(dr63, InsertPos + 1);
                            break;
                    }
                    for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                    {
                        global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                    }
                    RefreshDataGridFun();
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    InsertPos = Convert.ToInt32(Tb_Number.Text);

                    if (Convert.ToInt32(global.rightParameter.dt.Rows[InsertPos - 1][11]) == 32)
                    {
                        InsertPos -= 1;
                    }
                    else if (Convert.ToInt32(global.rightParameter.dt.Rows[InsertPos - 1][11]) == 62)
                    {
                        InsertPos -= 1;
                    }
                    else if (Convert.ToInt32(global.rightParameter.dt.Rows[InsertPos - 1][11]) == 63)
                    {
                        InsertPos -= 2;
                    }
                    switch (PathType)
                    {
                        case 1:
                            DataRow dr = global.rightParameter.dt.NewRow();
                            dr[0] = InsertPos;
                            dr[1] = Lang.T("线");
                            dr[2] = "00";
                            dr[9] = global.systemParameter.RightCutSpeed.ToString();
                            dr[10] = global.systemParameter.RightUpCutter.ToString();
                            dr[11] = PathType;
                            dr[12] = angle;
                            dr[13] = cutter;
                            global.rightParameter.dt.Rows.InsertAt(dr, InsertPos - 1);
                            break;
                        case 2:
                            DataRow dr2 = global.rightParameter.dt.NewRow();
                            dr2[0] = InsertPos;
                            dr2[1] = Lang.T("点");
                            dr2[2] = "00";
                            dr2[9] = global.systemParameter.RightCutSpeed.ToString();
                            dr2[10] = global.systemParameter.RightUpCutter.ToString();
                            dr2[11] = PathType;
                            dr2[12] = angle;
                            dr2[13] = cutter;
                            global.rightParameter.dt.Rows.InsertAt(dr2, InsertPos - 1);
                            break;
                        case 100:
                            DataRow dr100 = global.rightParameter.dt.NewRow();
                            dr100[0] = InsertPos;
                            dr100[1] = "检测";
                            dr100[2] = "100";
                            dr100[9] = global.systemParameter.RightCutSpeed.ToString();
                            dr100[10] = global.systemParameter.RightUpCutter.ToString();
                            dr100[11] = PathType;
                            dr100[12] = angle;
                            dr100[13] = cutter;
                            global.rightParameter.dt.Rows.InsertAt(dr100, InsertPos - 1);
                            break;
                        case 4:
                            DataRow dr4 = global.rightParameter.dt.NewRow();
                            dr4[0] = InsertPos;
                            dr4[1] = Lang.T("弧");
                            dr4[2] = "00";
                            dr4[9] = global.systemParameter.RightCutSpeed.ToString();
                            dr4[10] = global.systemParameter.RightUpCutter.ToString();
                            dr4[11] = PathType;
                            dr4[12] = angle;
                            dr4[13] = cutter;
                            global.rightParameter.dt.Rows.InsertAt(dr4, InsertPos - 1);
                            break;
                        case 5:
                            DataRow dr5 = global.rightParameter.dt.NewRow();
                            dr5[0] = InsertPos;
                            dr5[1] = Lang.T("圆");
                            dr5[2] = "00";
                            dr5[9] = global.systemParameter.RightCutSpeed.ToString();
                            dr5[10] = global.systemParameter.RightUpCutter.ToString();
                            dr5[11] = PathType;
                            dr5[12] = angle;
                            dr5[13] = cutter;
                            global.rightParameter.dt.Rows.InsertAt(dr5, InsertPos - 1);
                            break;
                        case 3:
                            DataRow dr31 = global.rightParameter.dt.NewRow();
                            dr31[0] = InsertPos;
                            dr31[1] = Lang.T("L型1");
                            dr31[2] = "00";
                            dr31[9] = global.systemParameter.RightCutSpeed.ToString();
                            dr31[10] = global.systemParameter.RightUpCutter.ToString();
                            dr31[11] = 31;
                            dr31[12] = angle;
                            dr31[13] = cutter;
                            global.rightParameter.dt.Rows.InsertAt(dr31, InsertPos - 1);
                            DataRow dr32 = global.rightParameter.dt.NewRow();
                            dr32[0] = InsertPos;
                            dr32[1] = Lang.T("L型2");
                            dr32[2] = "00";
                            dr32[9] = global.systemParameter.RightCutSpeed.ToString();
                            dr32[10] = global.systemParameter.RightUpCutter.ToString();
                            dr32[11] = 32;
                            dr32[12] = angle;
                            dr32[13] = cutter;
                            global.rightParameter.dt.Rows.InsertAt(dr32, InsertPos);
                            break;
                        case 6:
                            DataRow dr61 = global.rightParameter.dt.NewRow();
                            dr61[0] = InsertPos;
                            dr61[1] = Lang.T("⨆型1");
                            dr61[2] = "00";
                            dr61[9] = global.systemParameter.RightCutSpeed.ToString();
                            dr61[10] = global.systemParameter.RightUpCutter.ToString();
                            dr61[11] = 61;
                            dr61[12] = angle;
                            dr61[13] = cutter;
                            global.rightParameter.dt.Rows.InsertAt(dr61, InsertPos - 1);
                            DataRow dr62 = global.rightParameter.dt.NewRow();
                            dr62[0] = InsertPos;
                            dr62[1] = Lang.T("⨆型2");
                            dr62[2] = "00";
                            dr62[9] = global.systemParameter.RightCutSpeed.ToString();
                            dr62[10] = global.systemParameter.RightUpCutter.ToString();
                            dr62[11] = 62;
                            dr62[12] = angle;
                            dr62[13] = cutter;
                            global.rightParameter.dt.Rows.InsertAt(dr62, InsertPos);

                            DataRow dr63 = global.rightParameter.dt.NewRow();
                            dr63[0] = InsertPos;
                            dr63[1] = Lang.T("⨆型3");
                            dr63[2] = "00";
                            dr63[9] = global.systemParameter.RightCutSpeed.ToString();
                            dr63[10] = global.systemParameter.RightUpCutter.ToString();
                            dr63[11] = 63;
                            dr63[12] = angle;
                            dr63[13] = cutter;
                            global.rightParameter.dt.Rows.InsertAt(dr63, InsertPos + 1);
                            break;
                    }
                    for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                    {
                        global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                    }
                    RefreshDataGridFun();
                }
            }
            catch
            (Exception ex)
            {
                Common.Common.WriteMessage(false, ThisFile, "Btn_InsertOk_Click", (int)SystemErr.Err_System_Insert_Failed, Lang.T("操作:") + Lang.T("Btn_InsertOk_Click异常") + ex);
            }
            InsertPopup.IsOpen = false;
            Cb_VisionCutCheck.IsChecked = false;
        }

        private void Btn_InsertCancel_Click(object sender, RoutedEventArgs e)
        {
            InsertPopup.IsOpen = false;
            Btn_Program2_Click(null, null);
            Cb_VisionCutCheck.IsChecked = false;
        }

        private void Tb_Number_PreviewTextInput(object sender, TextCompositionEventArgs e)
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
            Regex numbeRegex = new Regex("^[0-9]*$");
            //Regex numbeRegex = new Regex("^[.][0-9]+$|^[0-9]*[.]{0,1}[0-9]*$");
            e.Handled =
                    !numbeRegex.IsMatch(
                        textBox.Text.Insert(
                            textBox.SelectionStart, e.Text));
            textBox.Text = textBox.Text.Trim();
        }

        int status3 = 1;
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Program3_Click(object sender, RoutedEventArgs e)
        {
            if (!Common.Common.CheckPathData(global.CurrPlat.PlatName))
                return;
            if (status1 == 2)
            {
                //MessageBox.Show(System.Windows.Application.Current.Resources["OP_END_ADD"] as string);
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请结束新增操作"), MessageButton.Yes, MessageLevel.None);
                return;
            }
            Btn_Program3.Focusable = false;
            if (status3 == 1)
            {
                status3 = 2;
                Btn_Program3.Style = FindResource("ButtonStyle19") as Style;

                if (status1 == 2)
                    Btn_Program1_Click(sender, e);
                if (status2 == 2)
                    Btn_Program2_Click(sender, e);
                if (status4 == 2)
                    Btn_Program4_Click(sender, e);
                if (status5 == 2)
                    Btn_Program5_Click(sender, e);
                if (status6 == 2)
                    Btn_Program6_Click(sender, e);
                if (status7 == 2)
                    Btn_Program7_Click(sender, e);

                Btn_Program1.IsEnabled = false;
                Btn_Program2.IsEnabled = false;
                Btn_Program4.IsEnabled = false;
                Btn_Program5.IsEnabled = false;
                Btn_Program6.IsEnabled = false;
                Btn_Program7.IsEnabled = false;
                Bt_Scan.IsEnabled = false;
                Bt_EditAltimetryPos.IsEnabled = false;
                Cb_EnableScan.IsEnabled = false;
                Cb_EnableTrackScan.IsEnabled = false;
                Cb_PlungeCutCheck_Copy1.IsEnabled = false;
                Cb_EnableAltimetry.IsEnabled = false;
                Bt_ScanWindow.IsEnabled = false;
                Cb_MarkGroupSelect.IsEnabled = false;
                Btn_CopySectionData.IsEnabled = false;
                DeletePopup.VerticalOffset = -CopyPopupGrid.Height;
                DeletePopup.HorizontalOffset = 10;
                DeletePopup.IsOpen = true;
                if (global.CurrPlat.PlatName == 1)
                    Common.Common.WriteMessage(true, ThisFile, "Btn_Program3_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("程式左平台删除：按下"));
                else if (global.CurrPlat.PlatName == 2)
                    Common.Common.WriteMessage(true, ThisFile, "Btn_Program3_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("程式右平台删除：按下"));


            }
            else
            {
                status3 = 1;
                DeletePopup.IsOpen = false;
                Btn_Program3.Style = FindResource("ButtonStyle18") as Style;
                Btn_Program1.IsEnabled = true;
                Btn_Program2.IsEnabled = true;
                Btn_Program3.IsEnabled = true;
                Btn_Program4.IsEnabled = true;
                Btn_Program5.IsEnabled = true;
                Btn_Program6.IsEnabled = true;
                Btn_Program7.IsEnabled = true;
                Cb_EnableScan.IsEnabled = true;
                Cb_EnableTrackScan.IsEnabled = true;
                Cb_PlungeCutCheck_Copy1.IsEnabled = true;
                Cb_MarkGroupSelect.IsEnabled = true;
                Cb_EnableAltimetry.IsEnabled = true;
                Btn_CopySectionData.IsEnabled = true;
                Bt_Scan.IsEnabled = (bool)Cb_EnableScan.IsChecked || (bool)Cb_EnableTrackScan.IsChecked;
                Bt_EditAltimetryPos.IsEnabled = (bool)Cb_EnableAltimetry.IsChecked;
                Bt_ScanWindow.IsEnabled = true;
            }
        }

        private void Btn_DeleteOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_Start.Text) > Convert.ToInt32(Tb_End.Text))
                {
                    ShowTip(Lang.T("切割编号与切割区块无法对应，请确认！"));
                    //Tb_CopyInfo.Text = System.Windows.Application.Current.Resources["CUT_ID_BLOCK_MISMATCH"] as string;
                    //CopyInfoPopup.VerticalOffset = -CopyPopupGrid.Height;
                    //CopyInfoPopup.HorizontalOffset = 10;
                    //CopyInfoPopup.IsOpen = true;
                    //var timer1 = new System.Timers.Timer(2000);
                    //timer1.AutoReset = false;
                    //timer1.Elapsed += OnTimedEvent1;
                    //timer1.Start();
                    return;
                }
                int startIndex = Convert.ToInt32(Tb_Start.Text);
                int endIndex = Convert.ToInt32(Tb_End.Text);

                if (global.CurrPlat.PlatName == 1)
                {
                    if (!(bool)Cb_All.IsChecked)
                    {
                        //判断当前笔画是否完整
                        int type = Convert.ToInt32(global.leftParameter.dt.Rows[startIndex - 1][11]);
                        if (type == 32 || type == 62)
                        {
                            startIndex -= 1;
                        }
                        else if (type == 63)
                        {
                            startIndex -= 2;
                        }

                        type = Convert.ToInt32(global.leftParameter.dt.Rows[endIndex - 1][11]);
                        if (type == 31 || type == 62)
                        {
                            endIndex += 1;
                        }
                        else if (type == 61)
                        {
                            endIndex += 2;
                        }

                        if (global.leftParameter.CutAmountAppoint)
                        {
                            if ((startIndex >= global.leftParameter.CutAmountStart && startIndex <= global.leftParameter.CutAmountEnd - 1) ||
                                (endIndex >= global.leftParameter.CutAmountStart && endIndex <= global.leftParameter.CutAmountEnd - 1)
                                )
                            {
                                global.leftParameter.CutAmountAppoint = false;
                                global.leftParameter.appointDt.Clear();
                            }
                        }

                        for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                        {
                            if (Convert.ToInt32(global.leftParameter.dt.Rows[i][0]) >= startIndex &&
                                Convert.ToInt32(global.leftParameter.dt.Rows[i][0]) <= endIndex)
                            {
                                if (Convert.ToInt32(global.leftParameter.dt.Rows[i][2]) == 100)
                                {
                                    //删除切割检测数据
                                    global.leftParameter.NewVisionCut.Remove(global.leftParameter.dt.Rows[i][14].ToString());
                                }
                                global.leftParameter.dt.Rows.RemoveAt(i);
                                i--;
                            }
                        }
                        for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                        {
                            global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                        }
                    }
                    else
                    {
                        //删除切割检测数据

                        global.leftParameter.NewVisionCut.Clear();
                        global.leftParameter.dt.Clear();
                        global.leftParameter.CutAmountAppoint = false;
                        global.leftParameter.appointDt.Clear();
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    if (!(bool)Cb_All.IsChecked)
                    {
                        //判断当前笔画是否完整
                        int type = Convert.ToInt32(global.rightParameter.dt.Rows[startIndex - 1][11]);
                        if (type == 32 || type == 62)
                        {
                            startIndex -= 1;
                        }
                        else if (type == 63)
                        {
                            startIndex -= 2;
                        }

                        type = Convert.ToInt32(global.rightParameter.dt.Rows[endIndex - 1][11]);
                        if (type == 31 || type == 62)
                        {
                            endIndex += 1;
                        }
                        else if (type == 61)
                        {
                            endIndex += 2;
                        }

                        if (global.rightParameter.CutAmountAppoint)
                        {
                            if ((startIndex >= global.rightParameter.CutAmountStart && startIndex <= global.rightParameter.CutAmountEnd - 1) ||
                                (endIndex >= global.rightParameter.CutAmountStart && endIndex <= global.rightParameter.CutAmountEnd - 1)
                                )
                            {
                                global.rightParameter.CutAmountAppoint = false;
                                global.rightParameter.appointDt.Clear();
                            }
                        }
                        for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                        {
                            if (Convert.ToInt32(global.rightParameter.dt.Rows[i][0]) >= startIndex &&
                                Convert.ToInt32(global.rightParameter.dt.Rows[i][0]) <= endIndex)
                            {
                                if (Convert.ToInt32(global.rightParameter.dt.Rows[i][2]) == 100)
                                {
                                    //删除切割检测数据

                                    global.rightParameter.NewVisionCut.Remove(global.rightParameter.dt.Rows[i][14].ToString());
                                }
                                global.rightParameter.dt.Rows.RemoveAt(i);
                                i--;
                            }
                        }
                        for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                        {
                            global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                        }
                    }
                    else
                    {
                        //删除切割检测数据

                        global.leftParameter.NewVisionCut.Clear();
                        global.rightParameter.dt.Clear();
                        global.rightParameter.CutAmountAppoint = false;
                        global.rightParameter.appointDt.Clear();
                    }
                }
            }
            catch
            (Exception ex)
            {
                Common.Common.WriteMessage(false, ThisFile, "Btn_DeleteOk_Click", (int)SystemErr.Err_System_Delete_Failed, Lang.T("操作:") + Lang.T("Btn_DeleteOk_Click异常") + ex);
            }
            RefreshDeleteFun();
            DeletePopup.IsOpen = false;
        }

        private void Btn_DeleteCancel_Click(object sender, RoutedEventArgs e)
        {
            DeletePopup.IsOpen = false;
            RefreshDeleteFun();
        }

        private void Tb_Start_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    if (Convert.ToInt32(Tb_Start.Text) < 1 || Convert.ToInt32(Tb_Start.Text) > global.leftParameter.dt.Rows.Count)
                    {
                        Tb_Start.Text = "1";
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    if (Convert.ToInt32(Tb_Start.Text) < 1 || Convert.ToInt32(Tb_Start.Text) > global.rightParameter.dt.Rows.Count)
                    {
                        Tb_Start.Text = "1";
                    }
                }
            }
            catch { }
        }

        private void Tb_End_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    if (Convert.ToInt32(Tb_End.Text) < 1 || Convert.ToInt32(Tb_End.Text) > global.leftParameter.dt.Rows.Count)
                    {
                        Tb_End.Text = global.leftParameter.dt.Rows.Count.ToString();
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    if (Convert.ToInt32(Tb_End.Text) < 1 || Convert.ToInt32(Tb_End.Text) > global.rightParameter.dt.Rows.Count)
                    {
                        Tb_End.Text = global.rightParameter.dt.Rows.Count.ToString();
                    }
                }
            }
            catch { }
        }

        private void Tb_Start_PreviewTextInput(object sender, TextCompositionEventArgs e)//对文本框输入字符进行判断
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
            Regex numbeRegex = new Regex("^[0-9]*$");
            //Regex numbeRegex = new Regex("^[.][0-9]+$|^[0-9]*[.]{0,1}[0-9]*$");
            e.Handled =
                    !numbeRegex.IsMatch(
                        textBox.Text.Insert(
                            textBox.SelectionStart, e.Text));
            textBox.Text = textBox.Text.Trim();
        }

        private void Tb_End_PreviewTextInput(object sender, TextCompositionEventArgs e)//对文本框输入字符进行判断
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
            Regex numbeRegex = new Regex("^[0-9]*$");
            //Regex numbeRegex = new Regex("^[.][0-9]+$|^[0-9]*[.]{0,1}[0-9]*$");
            e.Handled =
                    !numbeRegex.IsMatch(
                        textBox.Text.Insert(
                            textBox.SelectionStart, e.Text));
            textBox.Text = textBox.Text.Trim();
        }

        private void Cb_All_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_Start.Text = "1";
                Tb_Start.IsEnabled = false;
                if (global.CurrPlat.PlatName == 1)
                {
                    Tb_End.Text = global.leftParameter.dt.Rows.Count.ToString();
                    Tb_End.IsEnabled = false;
                }
                if (global.CurrPlat.PlatName == 2)
                {
                    Tb_End.Text = global.rightParameter.dt.Rows.Count.ToString();
                    Tb_End.IsEnabled = false;
                }
            }
            catch
            (Exception ex)
            {
                Common.Common.WriteMessage(false, ThisFile, "Cb_All_Checked", (int)SystemErr.Err_System_All_Checked_Failed, Lang.T("操作:") + Lang.T("Cb_All_Checked异常") + ex);
            }
        }

        private void Cb_All_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_Start.Text = "1";
                Tb_Start.IsEnabled = true;
                if (global.CurrPlat.PlatName == 1)
                {
                    Tb_End.Text = global.leftParameter.dt.Rows.Count.ToString();
                    Tb_End.IsEnabled = true;
                }
                if (global.CurrPlat.PlatName == 2)
                {
                    Tb_End.Text = global.rightParameter.dt.Rows.Count.ToString();
                    Tb_End.IsEnabled = true;
                }
            }
            catch
            (Exception ex)
            {
                Common.Common.WriteMessage(false, ThisFile, "Cb_All_Unchecked", (int)SystemErr.Err_System_All_UnCheck_Failed, Lang.T("操作:") + Lang.T("Cb_All_Unchecked异常") + ex);
            }
        }

        private void RefreshDeleteFun()
        {
            Btn_Program3_Click(null, null);
            RefreshDataGridFun();
        }

        int status4 = 1;
        private void Btn_Program4_Click(object sender, RoutedEventArgs e)
        {
            if (!Common.Common.CheckPathData(global.CurrPlat.PlatName))
                return;
            if (status1 == 2)
            {
                //MessageBox.Show(System.Windows.Application.Current.Resources["OP_END_ADD"] as string);
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请结束新增操作"), MessageButton.Yes, MessageLevel.None);
                return;
            }
            Btn_Program4.Focusable = false;
            if (cRun)
                return;
            if (status4 == 1)
            {
                status4 = 2;
                Btn_Program4.Style = FindResource("ButtonStyle21") as Style;
                if (status1 == 2)
                    Btn_Program1_Click(sender, e);
                if (status2 == 2)
                    Btn_Program2_Click(sender, e);
                if (status3 == 2)
                    Btn_Program3_Click(sender, e);
                if (status5 == 2)
                    Btn_Program5_Click(sender, e);
                if (status6 == 2)
                    Btn_Program6_Click(sender, e);
                if (status7 == 2)
                    Btn_Program7_Click(sender, e);
                Btn_Program1.IsEnabled = false;
                Btn_Program2.IsEnabled = false;
                Btn_Program3.IsEnabled = false;
                Btn_Program5.IsEnabled = false;
                Btn_Program6.IsEnabled = false;
                Btn_Program7.IsEnabled = false;
                Bt_Scan.IsEnabled = false;
                Cb_MarkGroupSelect.IsEnabled = false;
                Bt_EditAltimetryPos.IsEnabled = false;
                Cb_EnableScan.IsEnabled = false;
                Cb_EnableTrackScan.IsEnabled = false;
                Cb_PlungeCutCheck_Copy1.IsEnabled = false;
                Cb_EnableAltimetry.IsEnabled = false;
                Bt_ScanWindow.IsEnabled = false;
                Btn_CopySectionData.IsEnabled = false;
                CopyPopup.VerticalOffset = -CopyPopupGrid.Height;
                CopyPopup.HorizontalOffset = 10;
                CopyPopup.IsOpen = true;
                if (global.CurrPlat.PlatName == 1)
                    Common.Common.WriteMessage(true, ThisFile, "Btn_Program4_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("程式左平台复制：按下"));
                else if (global.CurrPlat.PlatName == 2)
                    Common.Common.WriteMessage(true, ThisFile, "Btn_Program4_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("程式右平台复制：按下"));


            }
            else
            {
                status4 = 1;
                Btn_Program4.Style = FindResource("ButtonStyle20") as Style;
                CopyPopup.IsOpen = false;
                Btn_Program1.IsEnabled = true;
                Btn_Program2.IsEnabled = true;
                Btn_Program3.IsEnabled = true;
                Btn_Program4.IsEnabled = true;
                Btn_Program5.IsEnabled = true;
                Btn_Program6.IsEnabled = true;
                Btn_Program7.IsEnabled = true;
                Cb_EnableScan.IsEnabled = true;
                Cb_EnableTrackScan.IsEnabled = true;
                Cb_MarkGroupSelect.IsEnabled = true;
                Cb_PlungeCutCheck_Copy1.IsEnabled = true;
                Cb_EnableAltimetry.IsEnabled = true;
                Btn_CopySectionData.IsEnabled = true;
                Bt_Scan.IsEnabled = (bool)Cb_EnableScan.IsChecked || (bool)Cb_EnableTrackScan.IsChecked; ;
                Bt_EditAltimetryPos.IsEnabled = (bool)Cb_EnableAltimetry.IsChecked;
                Bt_ScanWindow.IsEnabled = true;
            }
        }

        private void Btn_CopyCancel_Click(object sender, RoutedEventArgs e)
        {
            Btn_Program4_Click(null, null);
            CopyPopup.IsOpen = false;
        }

        private void Btn_CopyOk_Click(object sender, RoutedEventArgs e)
        {
            if (Convert.ToInt32(Tb_CopyStart.Text) > Convert.ToInt32(Tb_CopyEnd.Text))
            {
                ShowTip(Lang.T("切割编号与切割区块无法对应，请确认！"));
                //Tb_CopyInfo.Text = System.Windows.Application.Current.Resources["CUT_ID_BLOCK_MISMATCH"] as string;
                ////CopyInfoPopup.VerticalOffset = MainWindow.cameraPage.canvas.Height * 1 / 2;
                ////CopyInfoPopup.HorizontalOffset = MainWindow.cameraPage.canvas.Width * 1.3 / 3;
                //CopyInfoPopup.VerticalOffset = -CopyPopupGrid.Height;
                //CopyInfoPopup.HorizontalOffset = 10;
                //CopyInfoPopup.IsOpen = true;
                //var timer1 = new System.Timers.Timer(2000);
                //timer1.AutoReset = false;
                //timer1.Elapsed += OnTimedEvent1;
                //timer1.Start();
                return;
            }
            if (Convert.ToInt32(Tb_CopyX.Text) < 1 || Convert.ToInt32(Tb_CopyY.Text) < 1
                || (Convert.ToInt32(Tb_CopyX.Text) == 1 && Convert.ToInt32(Tb_CopyY.Text) == 1))
            {
                ShowTip(Lang.T("数量须大于1，请重新输入！"));
                //Tb_CopyInfo.Text = System.Windows.Application.Current.Resources["PARAM_RANGE_ERR"] as string;
                //CopyInfoPopup.VerticalOffset = -CopyPopupGrid.Height;
                //CopyInfoPopup.HorizontalOffset = 10;
                //CopyInfoPopup.IsOpen = true;
                //var timer1 = new System.Timers.Timer(2000);
                //timer1.AutoReset = false;
                //timer1.Elapsed += OnTimedEvent1;
                //timer1.Start();
                return;
            }
            CopyPopup.IsOpen = false;
            if ((bool)Rb_Vision.IsChecked)
            {
                Thread copyVisionThread = new Thread(CopyVisionThreadFun);
                copyVisionThread.IsBackground = true;
                copyVisionThread.Start();
            }
            else if ((bool)Rb_HandMovement.IsChecked)
            {
                Thread copyHandMovementThread = new Thread(CopyHandMovementThreadFun);
                copyHandMovementThread.IsBackground = true;
                copyHandMovementThread.Start();

            }
        }

        private void CopyVisionThreadFun()
        {
            int nAxis = 0;
            bool runstate = false;
            float curpos = 0;
            //float curpos1 = 0;
            msg = "";
            PathIndex = 0;
            //PointF curPointF0 = new PointF();
            //PointF curPointF1 = new PointF();
            //PointF curPointF = new PointF();
            cRun = true;
            CSTEP = 0;
            while (cRun)
            {
                switch (CSTEP)
                {
                    case 0:
                        MoveToCameraFocalDistance(true);
                        CSTEP = 1;
                        break;
                    case 1:
                        nAxis = global.CurrCut.AxisZ;
                        runstate = false;
                        curpos = 0;
                        global.motion.IsStop(nAxis, ref runstate, ref err);
                        global.motion.GetPosition(nAxis, ref curpos, ref err);
                        //zmcaux.ZAux_Direct_GetVpSpeed(global.motion.Handle, nAxis, ref curspeed);
                        if (runstate)
                        {
                            float dst = 0;
                            if (global.CurrPlat.PlatName == 1)
                                dst = global.leftParameter.CameraFocalDistance;
                            else if (global.CurrPlat.PlatName == 2)
                                dst = global.rightParameter.CameraFocalDistance;
                            if (curpos > dst - 0.1 && curpos < dst + 0.1)
                            {
                                CSTEP = 2;
                            }
                            else
                            {
                                msg = Lang.T("Z轴没有移动到焦点位置！");
                                CSTEP = 100;
                            }
                        }
                        break;
                    case 2:
                        try
                        {
                            Dispatcher.Invoke(new Action(() =>
                            {
                                if (Convert.ToInt32(Tb_CopyX.Text) > 1)
                                {
                                    CopyPopup.IsOpen = false;
                                    Bb_CopyVisionStart.Text = Lang.T("目前设定水平X复制阵列[光学]");
                                    CopyVisionStartPopup.VerticalOffset = -CopyPopupGrid.Height;
                                    CopyVisionStartPopup.HorizontalOffset = 10;
                                    CopyVisionStartPopup.IsOpen = true;
                                    CSTEP = 300;//步骤300
                                }
                                else
                                {
                                    CopyPopup.IsOpen = false;
                                    Bb_CopyVisionStart.Text = Lang.T("目前设定垂直Y复制阵列[光学]");
                                    CopyVisionStartPopup.VerticalOffset = -CopyPopupGrid.Height;
                                    CopyVisionStartPopup.HorizontalOffset = 10;
                                    CopyVisionStartPopup.IsOpen = true;
                                    CSTEP = 301;
                                }
                            }));
                        }
                        catch { }
                        break;
                    case 3:
                        try
                        {
                            Dispatcher.Invoke(new Action(() =>
                            {
                                CopyVisionStartPopup.IsOpen = false;
                                CopyVisionEndXPopup.VerticalOffset = -CopyPopupGrid.Height;
                                CopyVisionEndXPopup.HorizontalOffset = 10;
                                CopyVisionEndXPopup.IsOpen = true;
                                CSTEP = 302;
                            }));
                        }
                        catch { }
                        break;
                    case 4:
                        try
                        {
                            Dispatcher.Invoke(new Action(() =>
                            {
                                CopyVisionStartPopup.IsOpen = false;
                                CopyVisionEndXPopup.IsOpen = false;
                                CopyVisionEndYPopup.VerticalOffset = -CopyPopupGrid.Height;
                                CopyVisionEndYPopup.HorizontalOffset = 10;
                                CopyVisionEndYPopup.IsOpen = true;
                                CSTEP = 303;
                            }));
                        }
                        catch { }
                        break;
                    case 5:
                        try
                        {
                            Dispatcher.Invoke(new Action(() =>
                            {
                                CopyVisionStartPopup.IsOpen = false;
                                CopyVisionEndXPopup.IsOpen = false;
                                CopyVisionEndYPopup.IsOpen = false;
                                CopyVisionCheckPopup.VerticalOffset = -CopyPopupGrid.Height;
                                CopyVisionCheckPopup.HorizontalOffset = 10;
                                CopyVisionCheckPopup.IsOpen = true;
                                CSTEP = 304;
                            }));
                        }
                        catch { }
                        break;
                    case 100:
                        CSTEP = 200;
                        cRun = false;
                        //MessageBox.Show(msg, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                        Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);

                        break;
                }
                Thread.Sleep(30);
            }
        }

        private void Btn_CopyVisionStartOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Bitmap ho_Image = null;
                MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);

                ThreadParam threadParam = new ThreadParam();
                threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                if (ho_Image != null)
                {
                    ho_Image.Dispose();

                }

                threadParam.rectangleView.X = 0;
                threadParam.rectangleView.Y = 0;
                threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;

                //图片相对容器坐标
                threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;

                threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                threadParam.CurMarkIndex = 1;

                if (Mark.MarkTool.AutoFindMark(threadParam, MSINDEX, ref err))
                {
                    if (global.CurrPlat.PlatName == 1)
                    {
                        StartMarkPoint.X = global.leftParameter.CurMarkPoint1.X;
                        StartMarkPoint.Y = global.leftParameter.CurMarkPoint1.Y;
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        StartMarkPoint.X = global.rightParameter.CurMarkPoint1.X;
                        StartMarkPoint.Y = global.rightParameter.CurMarkPoint1.Y;
                    }
                    if (CSTEP == 300)
                        CSTEP = 3;
                    else if (CSTEP == 301)
                        CSTEP = 4;
                }
                else
                {
                    if (threadParam.ho_Image != null)
                    {
                        threadParam.ho_Image.Dispose();
                    }
                    if (string.IsNullOrEmpty(msg))
                    {
                        msg = Lang.T("Mark获取失败，请重新输入！");
                    }
                    ShowTip(msg);
                }

            }
            catch { }
        }

        private void Btn_CopyVisionStartCancel_Click(object sender, RoutedEventArgs e)
        {
            cRun = false;
            CSTEP = 200;
            Btn_Program4_Click(null, null);
            CopyVisionStartPopup.IsOpen = false;
        }

        private void Btn_CopyVisionEndXCancel_Click(object sender, RoutedEventArgs e)
        {
            cRun = false;
            CSTEP = 200;
            Btn_Program4_Click(null, null);
            CopyVisionEndXPopup.IsOpen = false;
        }

        private void Btn_CopyVisionEndXOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Bitmap ho_Image = null;
                MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);

                ThreadParam threadParam = new ThreadParam();
                threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                if (ho_Image != null)
                {
                    ho_Image.Dispose();

                }
                threadParam.rectangleView.X = 0;
                threadParam.rectangleView.Y = 0;
                threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;

                //图片相对容器坐标
                threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;

                //threadParam.rectangle = global.rightParameter.BaseMarkRect2[0];
                threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                threadParam.CurMarkIndex = 1;

                if (Mark.MarkTool.AutoFindMark(threadParam, MSINDEX, ref err))
                {
                    if (global.CurrPlat.PlatName == 1)
                    {
                        EndXMarkPoint.X = global.leftParameter.CurMarkPoint1.X;
                        EndXMarkPoint.Y = global.leftParameter.CurMarkPoint1.Y;
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        EndXMarkPoint.X = global.rightParameter.CurMarkPoint1.X;
                        EndXMarkPoint.Y = global.rightParameter.CurMarkPoint1.Y;
                    }
                    int ctY = Convert.ToInt32(Tb_CopyY.Text);
                    if (ctY > 1)
                    {
                        CSTEP = 4;
                    }
                    else
                    {
                        CSTEP = 5;
                    }

                }
                else
                {
                    if (threadParam.ho_Image != null)
                    {
                        threadParam.ho_Image.Dispose();
                    }
                    if (string.IsNullOrEmpty(msg))
                        msg = Lang.T("Mark获取失败，请重新输入！");
                    ShowTip(msg);
                }

            }
            catch { }
        }

        private void Btn_CopyVisionEndYOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Bitmap ho_Image = null;
                MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);

                ThreadParam threadParam = new ThreadParam();
                threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                if (ho_Image != null)
                {
                    ho_Image.Dispose();

                }
                threadParam.rectangleView.X = 0;
                threadParam.rectangleView.Y = 0;
                threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;

                //图片相对容器坐标
                threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;

                //threadParam.rectangle = global.rightParameter.BaseMarkRect2[0];
                threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                threadParam.CurMarkIndex = 1;
                if (Mark.MarkTool.AutoFindMark(threadParam, MSINDEX, ref err))
                {
                    if (global.CurrPlat.PlatName == 1)
                    {
                        EndYMarkPoint.X = global.leftParameter.CurMarkPoint1.X;
                        EndYMarkPoint.Y = global.leftParameter.CurMarkPoint1.Y;
                        global.leftParameter.CurMarkPoint1.X = global.leftParameter.BaseMarkPoint1[0].X;
                        global.leftParameter.CurMarkPoint1.Y = global.leftParameter.BaseMarkPoint1[0].Y;
                        global.leftParameter.CurMarkPoint2.X = global.leftParameter.BaseMarkPoint2[0].X;
                        global.leftParameter.CurMarkPoint2.Y = global.leftParameter.BaseMarkPoint2[0].Y;
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        EndYMarkPoint.X = global.rightParameter.CurMarkPoint1.X;
                        EndYMarkPoint.Y = global.rightParameter.CurMarkPoint1.Y;
                        global.rightParameter.CurMarkPoint1.X = global.rightParameter.BaseMarkPoint1[0].X;
                        global.rightParameter.CurMarkPoint1.Y = global.rightParameter.BaseMarkPoint1[0].Y;
                        global.rightParameter.CurMarkPoint2.X = global.rightParameter.BaseMarkPoint2[0].X;
                        global.rightParameter.CurMarkPoint2.Y = global.rightParameter.BaseMarkPoint2[0].Y;
                    }
                    CSTEP = 5;
                }
                else
                {
                    if (threadParam.ho_Image != null)
                    {
                        threadParam.ho_Image.Dispose();
                    }
                    if (string.IsNullOrEmpty(msg))
                        msg = Lang.T("Mark获取失败，请重新输入！");
                    ShowTip(msg);
                }

            }
            catch { }
        }

        private void Btn_CopyVisionEndYCancel_Click(object sender, RoutedEventArgs e)
        {
            cRun = false;
            CSTEP = 200;
            Btn_Program4_Click(null, null);
            CopyVisionEndYPopup.IsOpen = false;
        }

        private void Btn_CopyVisionCheckOk_Click(object sender, RoutedEventArgs e)
        {
            ThreadCopyVisionCheckFun();
            CopyVisionCheckPopup.IsOpen = false;
        }

        private void ThreadCopyVisionCheckFun()
        {
            try
            {
                float dstX1 = 0;
                float dstY1 = 0;
                int ctX = 1;
                this.Dispatcher.Invoke(new Action(() =>
                {
                    ctX = Convert.ToInt32(Tb_CopyX.Text);
                }));
                if (ctX > 1)
                {
                    dstX1 = (EndXMarkPoint.X - StartMarkPoint.X) / (ctX - 1);
                    dstY1 = (EndXMarkPoint.Y - StartMarkPoint.Y) / (ctX - 1);
                }
                float dstX2 = 0;
                float dstY2 = 0;
                int ctY = 1;
                this.Dispatcher.Invoke(new Action(() =>
                {
                    ctY = Convert.ToInt32(Tb_CopyY.Text);
                }));
                if (ctY > 1)
                {
                    dstX2 = (EndYMarkPoint.X - StartMarkPoint.X) / (ctY - 1);
                    dstY2 = (EndYMarkPoint.Y - StartMarkPoint.Y) / (ctY - 1);
                }
                if (ctX > 1 && ctY > 1)
                {
                    for (int i = 0; i < ctY; i++)
                    {
                        for (int j = 0; j < ctX; j++)
                        {
                            if (i == 0 && j == 0)
                            {
                                //j++;
                                continue;
                            }
                            if (global.CurrPlat.PlatName == 1)
                            {
                                int st = 0;
                                int ed = 0;
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    st = Convert.ToInt32(Tb_CopyStart.Text);
                                    ed = Convert.ToInt32(Tb_CopyEnd.Text);
                                }));
                                for (int ix = st - 1; ix < ed; ix++)
                                {
                                    switch (Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()))
                                    {
                                        case 1:
                                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("线"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 31:
                                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型1"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 32:
                                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型2"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 61:
                                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型1"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 62:
                                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型2"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 63:
                                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型3"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 2:
                                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("点"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", "", "", global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 4:
                                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("弧"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][5].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][6].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 5:
                                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("圆"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][5].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][6].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                    }
                                }
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    RefreshDataGrid();
                                }));
                            }
                            else if (global.CurrPlat.PlatName == 2)
                            {
                                int st = 0;
                                int ed = 0;
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    st = Convert.ToInt32(Tb_CopyStart.Text);
                                    ed = Convert.ToInt32(Tb_CopyEnd.Text);
                                }));
                                for (int ix = st - 1; ix < ed; ix++)
                                {
                                    switch (Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()))
                                    {
                                        case 1:
                                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("线"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"),
                                                global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 31:
                                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型1"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 32:
                                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型2"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 61:
                                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型1"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 62:
                                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型2"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 63:
                                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型2"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 2:
                                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("点"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", "", "", global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 4:
                                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("弧"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][5].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][6].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 5:
                                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("圆"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][5].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][6].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                    }
                                }
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    RefreshDataGrid();
                                }));
                            }
                        }
                    }
                }
                else if (ctX > 1)
                {
                    for (int j = 1; j < ctX; j++)
                    {
                        if (global.CurrPlat.PlatName == 1)
                        {
                            int st = 0;
                            int ed = 0;
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                st = Convert.ToInt32(Tb_CopyStart.Text);
                                ed = Convert.ToInt32(Tb_CopyEnd.Text);
                            }));
                            for (int ix = st - 1; ix < ed; ix++)
                            {
                                switch (Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()))
                                {
                                    case 1:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("线"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 31:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型1"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"),
                                        global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 32:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型2"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"),
                                        global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 61:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型1"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"),
                                        global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 62:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型2"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"),
                                        global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 63:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型3"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"),
                                        global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 2:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("点"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", "", "",
                                        global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 4:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("弧"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][5].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][6].ToString()) + dstY1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"),
                                        global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 5:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("圆"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][5].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][6].ToString()) + dstY1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"),
                                        global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                }
                            }
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                RefreshDataGrid();
                            }));
                        }
                        else if (global.CurrPlat.PlatName == 2)
                        {
                            int st = 0;
                            int ed = 0;
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                st = Convert.ToInt32(Tb_CopyStart.Text);
                                ed = Convert.ToInt32(Tb_CopyEnd.Text);
                            }));
                            for (int ix = st - 1; ix < ed; ix++)
                            {
                                switch (Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()))
                                {
                                    case 1:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("线"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"),
                                        global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 31:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型1"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"),
                                        global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 32:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型2"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"),
                                        global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 61:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型1"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"),
                                        global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 62:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型2"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"),
                                        global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 63:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型3"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"),
                                        global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 2:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("点"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", "", "",
                                        global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 4:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("弧"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][5].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][6].ToString()) + dstY1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"),
                                        global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 5:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("圆"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][5].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][6].ToString()) + dstY1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"),
                                        global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                }
                            }
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                RefreshDataGrid();
                            }));
                        }
                    }
                }
                else if (ctY > 1)
                {
                    for (int i = 1; i < ctY; i++)
                    {
                        if (global.CurrPlat.PlatName == 1)
                        {
                            int st = 0;
                            int ed = 0;
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                st = Convert.ToInt32(Tb_CopyStart.Text);
                                ed = Convert.ToInt32(Tb_CopyEnd.Text);
                            }));
                            for (int ix = st - 1; ix < ed; ix++)
                            {
                                switch (Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()))
                                {
                                    case 1:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("线"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"),
                                        global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 31:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型1"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"),
                                        global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 32:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型2"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 61:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型1"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 62:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型2"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 63:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型3"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 2:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("点"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", "", "", global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 4:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("弧"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][5].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][6].ToString()) + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 5:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("圆"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][5].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][6].ToString()) + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                }
                            }
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                RefreshDataGrid();
                            }));
                        }
                        else if (global.CurrPlat.PlatName == 2)
                        {
                            int st = 0;
                            int ed = 0;
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                st = Convert.ToInt32(Tb_CopyStart.Text);
                                ed = Convert.ToInt32(Tb_CopyEnd.Text);
                            }));
                            for (int ix = st - 1; ix < ed; ix++)
                            {
                                switch (Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()))
                                {
                                    case 1:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("线"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 31:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型1"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 32:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型2"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 61:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型1"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 62:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型2"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 63:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型3"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 2:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("点"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", "", "", global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 4:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("弧"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][5].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][6].ToString()) + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 5:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("圆"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][5].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][6].ToString()) + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                }
                            }
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                RefreshDataGrid();
                            }));
                        }
                    }

                }
                cRun = false;
                CSTEP = 200;
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Btn_Program4_Click(null, null);

                }));

            }
            catch
            { }
        }

        private void Btn_CopyVisionCheckCancel_Click(object sender, RoutedEventArgs e)
        {
            cRun = false;
            CSTEP = 200;
            Btn_Program4_Click(null, null);
            CopyVisionCheckPopup.IsOpen = false;
        }

        private void Cb_CopyAll_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_CopyStart.Text = "1";
                Tb_CopyStart.IsEnabled = false;
                if (global.CurrPlat.PlatName == 1)
                {
                    Tb_CopyEnd.Text = global.leftParameter.dt.Rows.Count.ToString();
                    Tb_CopyEnd.IsEnabled = false;
                }
                if (global.CurrPlat.PlatName == 2)
                {
                    Tb_CopyEnd.Text = global.rightParameter.dt.Rows.Count.ToString();
                    Tb_CopyEnd.IsEnabled = false;
                }
            }
            catch
            { }
        }

        private void Cb_CopyAll_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_CopyStart.Text = "1";
                Tb_CopyStart.IsEnabled = true;
                if (global.CurrPlat.PlatName == 1)
                {
                    Tb_CopyEnd.Text = global.leftParameter.dt.Rows.Count.ToString();
                    Tb_CopyEnd.IsEnabled = true;
                }
                if (global.CurrPlat.PlatName == 2)
                {
                    Tb_CopyEnd.Text = global.rightParameter.dt.Rows.Count.ToString();
                    Tb_CopyEnd.IsEnabled = true;
                }
            }
            catch
            { }
        }

        private void Tb_CopyStart_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    if (Convert.ToInt32(Tb_CopyStart.Text) < 1 || Convert.ToInt32(Tb_CopyStart.Text) > global.leftParameter.dt.Rows.Count)
                    {
                        Tb_CopyStart.Text = "1";
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    if (Convert.ToInt32(Tb_CopyStart.Text) < 1 || Convert.ToInt32(Tb_CopyStart.Text) > global.rightParameter.dt.Rows.Count)
                    {
                        Tb_CopyStart.Text = "1";
                    }
                }
            }
            catch { }
        }

        private void Tb_CopyEnd_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    if (Convert.ToInt32(Tb_CopyEnd.Text) < 1 || Convert.ToInt32(Tb_CopyEnd.Text) > global.leftParameter.dt.Rows.Count)
                    {
                        Tb_CopyEnd.Text = global.leftParameter.dt.Rows.Count.ToString();
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    if (Convert.ToInt32(Tb_CopyEnd.Text) < 1 || Convert.ToInt32(Tb_CopyEnd.Text) > global.rightParameter.dt.Rows.Count)
                    {
                        Tb_CopyEnd.Text = global.rightParameter.dt.Rows.Count.ToString();
                    }
                }
            }
            catch { }
        }

        private void CopyHandMovementThreadFun()
        {
            int nAxis = 0;
            bool runstate = false;
            float curpos = 0;
            //float curpos1 = 0;
            msg = "";
            PathIndex = 0;
            //PointF curPointF0 = new PointF();
            //PointF curPointF1 = new PointF();
            //PointF curPointF = new PointF();
            cRun = true;
            CSTEP = 0;
            while (cRun)
            {
                switch (CSTEP)
                {
                    case 0:
                        MoveToCameraFocalDistance(true);
                        CSTEP = 1;
                        break;
                    case 1:
                        nAxis = global.CurrCut.AxisZ;
                        runstate = false;
                        curpos = 0;
                        global.motion.IsStop(nAxis, ref runstate, ref err);
                        global.motion.GetPosition(nAxis, ref curpos, ref err);

                        if (runstate)
                        {
                            float dst = 0;
                            if (global.CurrPlat.PlatName == 1)
                                dst = global.leftParameter.CameraFocalDistance;
                            else if (global.CurrPlat.PlatName == 2)
                                dst = global.rightParameter.CameraFocalDistance;
                            if (curpos > dst - 0.1 && curpos < dst + 0.1)
                            {
                                CSTEP = 2;
                            }
                            else
                            {
                                msg = Lang.T("Z轴没有移动到焦点位置！");
                                CSTEP = 100;
                            }
                        }
                        break;
                    case 2:
                        try
                        {
                            Dispatcher.Invoke(new Action(() =>
                            {
                                if (Convert.ToInt32(Tb_CopyX.Text) > 1)
                                {
                                    CopyPopup.IsOpen = false;
                                    Bb_CopyHandMovementStart.Text = Lang.T("目前设定水平X复制阵列[手动]");
                                    CopyHandMovementStartPopup.VerticalOffset = -CopyPopupGrid.Height;
                                    CopyHandMovementStartPopup.HorizontalOffset = 10;
                                    CopyHandMovementStartPopup.IsOpen = true;
                                    CSTEP = 300;
                                }
                                else
                                {
                                    CopyPopup.IsOpen = false;
                                    Bb_CopyHandMovementStart.Text = Lang.T("目前设定垂直Y复制阵列[手动]");
                                    CopyHandMovementStartPopup.VerticalOffset = -CopyPopupGrid.Height;
                                    CopyHandMovementStartPopup.HorizontalOffset = 10;
                                    CopyHandMovementStartPopup.IsOpen = true;
                                    CSTEP = 301;
                                }
                            }));
                        }
                        catch { }
                        break;
                    case 3:
                        try
                        {
                            Dispatcher.Invoke(new Action(() =>
                            {
                                CopyHandMovementStartPopup.IsOpen = false;
                                CopyHandMovementEndXPopup.VerticalOffset = -CopyPopupGrid.Height;
                                CopyHandMovementEndXPopup.HorizontalOffset = 10;
                                CopyHandMovementEndXPopup.IsOpen = true;
                                CSTEP = 302;
                            }));
                        }
                        catch { }
                        break;
                    case 4:
                        try
                        {
                            Dispatcher.Invoke(new Action(() =>
                            {
                                CopyHandMovementStartPopup.IsOpen = false;
                                CopyHandMovementEndXPopup.IsOpen = false;
                                CopyHandMovementEndYPopup.VerticalOffset = -CopyPopupGrid.Height;
                                CopyHandMovementEndYPopup.HorizontalOffset = 10;
                                CopyHandMovementEndYPopup.IsOpen = true;
                                CSTEP = 303;
                            }));
                        }
                        catch { }
                        break;
                    case 5:
                        try
                        {
                            Dispatcher.Invoke(new Action(() =>
                            {
                                CopyHandMovementStartPopup.IsOpen = false;
                                CopyHandMovementEndXPopup.IsOpen = false;
                                CopyHandMovementEndYPopup.IsOpen = false;
                                CopyHandMovementCheckPopup.VerticalOffset = -CopyPopupGrid.Height;
                                CopyHandMovementCheckPopup.HorizontalOffset = 10;
                                CopyHandMovementCheckPopup.IsOpen = true;
                                CSTEP = 304;
                            }));
                        }
                        catch { }
                        break;
                    case 100:
                        CSTEP = 200;
                        cRun = false;
                        //MessageBox.Show(msg, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                        Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
                        break;
                }
                Thread.Sleep(30);
            }
        }

        private void Btn_CopyHandMovementStartOk_Click(object sender, RoutedEventArgs e)
        {
            float curpos0 = 0;
            int nAxis;
            err = 0;
            if (global.CurrPlat.PlatName == 1)
            {
                nAxis = global.CurrCut.AxisX;
                global.motion.GetPosition(nAxis, ref curpos0, ref err);
                StartMarkPoint.X = curpos0;
                nAxis = global.CurrPlat.DevParameter.AxisIndex;
                global.motion.GetPosition(nAxis, ref curpos0, ref err);
                StartMarkPoint.Y = curpos0;

            }
            else if (global.CurrPlat.PlatName == 2)
            {
                nAxis = global.CurrCut.AxisX;
                global.motion.GetPosition(nAxis, ref curpos0, ref err);
                StartMarkPoint.X = curpos0;
                nAxis = global.CurrPlat.DevParameter.AxisIndex;
                global.motion.GetPosition(nAxis, ref curpos0, ref err);
                StartMarkPoint.Y = curpos0;
            }
            if (CSTEP == 300)
                CSTEP = 3;
            else if (CSTEP == 301)
                CSTEP = 4;
        }

        private void Btn_CopyHandMovementStartCancel_Click(object sender, RoutedEventArgs e)
        {
            cRun = false;
            CSTEP = 200;
            Btn_Program4_Click(null, null);
            CopyHandMovementStartPopup.IsOpen = false;
        }

        private void Btn_CopyHandMovementEndXOk_Click(object sender, RoutedEventArgs e)
        {
            float curpos0 = 0;
            int nAxis;
            err = 0;
            if (global.CurrPlat.PlatName == 1)
            {
                nAxis = global.CurrCut.AxisX;
                global.motion.GetPosition(nAxis, ref curpos0, ref err);
                EndXMarkPoint.X = curpos0;
                nAxis = global.CurrPlat.DevParameter.AxisIndex;
                global.motion.GetPosition(nAxis, ref curpos0, ref err);
                EndXMarkPoint.Y = curpos0;

            }
            else if (global.CurrPlat.PlatName == 2)
            {
                nAxis = global.CurrCut.AxisX;
                global.motion.GetPosition(nAxis, ref curpos0, ref err);
                EndXMarkPoint.X = curpos0;
                nAxis = global.CurrPlat.DevParameter.AxisIndex;
                global.motion.GetPosition(nAxis, ref curpos0, ref err);
                EndXMarkPoint.Y = curpos0;
            }
            int ctY = Convert.ToInt32(Tb_CopyY.Text);
            if (ctY > 1)
            {
                CSTEP = 4;
            }
            else
            {
                CSTEP = 5;
            }
        }

        private void Btn_CopyHandMovementEndXCancel_Click(object sender, RoutedEventArgs e)
        {
            cRun = false;
            CSTEP = 200;
            Btn_Program4_Click(null, null);
            CopyHandMovementEndXPopup.IsOpen = false;
        }

        private void Btn_CopyHandMovementEndYOk_Click(object sender, RoutedEventArgs e)
        {
            float curpos0 = 0;
            int nAxis;
            err = 0;
            if (global.CurrPlat.PlatName == 1)
            {
                nAxis = global.CurrCut.AxisX;
                global.motion.GetPosition(nAxis, ref curpos0, ref err);
                EndYMarkPoint.X = curpos0;
                nAxis = global.CurrPlat.DevParameter.AxisIndex;
                global.motion.GetPosition(nAxis, ref curpos0, ref err);
                EndYMarkPoint.Y = curpos0;

            }
            else if (global.CurrPlat.PlatName == 2)
            {
                nAxis = global.CurrCut.AxisX;
                global.motion.GetPosition(nAxis, ref curpos0, ref err);
                EndYMarkPoint.X = curpos0;
                nAxis = global.CurrPlat.DevParameter.AxisIndex;
                global.motion.GetPosition(nAxis, ref curpos0, ref err);
                EndYMarkPoint.Y = curpos0;
            }
            CSTEP = 5;
        }

        private void Btn_CopyHandMovementEndYCancel_Click(object sender, RoutedEventArgs e)
        {
            cRun = false;
            CSTEP = 200;
            Btn_Program4_Click(null, null);
            CopyHandMovementEndYPopup.IsOpen = false;
        }

        private void Btn_CopyHandMovementCheckOk_Click(object sender, RoutedEventArgs e)
        {
            //Thread threadCopyHandMovementCheck = new Thread(ThreadCopyHandMovementCheckFun);
            //threadCopyHandMovementCheck.IsBackground = true;
            //threadCopyHandMovementCheck.Start();
            ThreadCopyHandMovementCheckFun();
            CopyHandMovementCheckPopup.IsOpen = false;
        }

        private void ThreadCopyHandMovementCheckFun()
        {
            try
            {
                float dstX1 = 0;
                float dstY1 = 0;
                int ctX = 1;
                this.Dispatcher.Invoke(new Action(() =>
                {
                    ctX = Convert.ToInt32(Tb_CopyX.Text);
                }));
                if (ctX > 1)
                {
                    dstX1 = (EndXMarkPoint.X - StartMarkPoint.X) / (ctX - 1);
                    dstY1 = (EndXMarkPoint.Y - StartMarkPoint.Y) / (ctX - 1);
                }
                float dstX2 = 0;
                float dstY2 = 0;
                int ctY = 1;
                this.Dispatcher.Invoke(new Action(() =>
                {
                    ctY = Convert.ToInt32(Tb_CopyY.Text);
                }));
                if (ctY > 1)
                {
                    dstX2 = (EndYMarkPoint.X - StartMarkPoint.X) / (ctY - 1);
                    dstY2 = (EndYMarkPoint.Y - StartMarkPoint.Y) / (ctY - 1);
                }
                if (ctX > 1 && ctY > 1)
                {
                    for (int i = 0; i < ctY; i++)
                    {
                        for (int j = 0; j < ctX; j++)
                        {
                            if (i == 0 && j == 0)
                            {
                                //j++;
                                continue;
                            }
                            if (global.CurrPlat.PlatName == 1)
                            {
                                int st = 0;
                                int ed = 0;
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    st = Convert.ToInt32(Tb_CopyStart.Text);
                                    ed = Convert.ToInt32(Tb_CopyEnd.Text);
                                }));
                                for (int ix = st - 1; ix < ed; ix++)
                                {
                                    switch (Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()))
                                    {
                                        case 1:
                                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("线"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 31:
                                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型1"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 32:
                                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型2"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 61:
                                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型1"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 62:
                                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型2"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 63:
                                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型3"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 2:
                                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("点"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", "", "", global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 4:
                                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("弧"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][5].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][6].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 5:
                                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("圆"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][5].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][6].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                    }
                                }
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    RefreshDataGrid();
                                }));
                            }
                            else if (global.CurrPlat.PlatName == 2)
                            {
                                int st = 0;
                                int ed = 0;
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    st = Convert.ToInt32(Tb_CopyStart.Text);
                                    ed = Convert.ToInt32(Tb_CopyEnd.Text);
                                }));
                                for (int ix = st - 1; ix < ed; ix++)
                                {
                                    switch (Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()))
                                    {
                                        case 1:
                                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("线"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 31:
                                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型1"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 32:
                                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型2"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 61:
                                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型1"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 62:
                                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型2"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 63:
                                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型3"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 2:
                                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("点"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", "", "", global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 4:
                                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("弧"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][5].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][6].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                        case 5:
                                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("圆"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][5].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][6].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                            break;
                                    }
                                }
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    RefreshDataGrid();
                                }));
                            }
                        }
                    }
                }
                else if (ctX > 1)
                {
                    for (int j = 1; j < ctX; j++)
                    {
                        if (global.CurrPlat.PlatName == 1)
                        {
                            int st = 0;
                            int ed = 0;
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                st = Convert.ToInt32(Tb_CopyStart.Text);
                                ed = Convert.ToInt32(Tb_CopyEnd.Text);
                            }));
                            for (int ix = st - 1; ix < ed; ix++)
                            {
                                switch (Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()))
                                {
                                    case 1:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("线"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 31:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型1"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 32:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型2"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 61:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型1"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 62:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型2"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 63:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型3"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 2:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("点"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", "", "", global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 4:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("弧"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][5].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][6].ToString()) + dstY1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 5:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("圆"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][5].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][6].ToString()) + dstY1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                }
                            }
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                RefreshDataGrid();
                            }));
                        }
                        else if (global.CurrPlat.PlatName == 2)
                        {
                            int st = 0;
                            int ed = 0;
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                st = Convert.ToInt32(Tb_CopyStart.Text);
                                ed = Convert.ToInt32(Tb_CopyEnd.Text);
                            }));
                            for (int ix = st - 1; ix < ed; ix++)
                            {
                                switch (Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()))
                                {
                                    case 1:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("线"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 31:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型1"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 32:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型2"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 61:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型1"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 62:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型2"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 63:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型3"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 2:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("点"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", "", "", global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 4:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("弧"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][5].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][6].ToString()) + dstY1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 5:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("圆"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][5].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][6].ToString()) + dstY1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                }
                            }
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                RefreshDataGrid();
                            }));
                        }
                    }
                }
                else if (ctY > 1)
                {
                    for (int i = 1; i < ctY; i++)
                    {
                        if (global.CurrPlat.PlatName == 1)
                        {
                            int st = 0;
                            int ed = 0;
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                st = Convert.ToInt32(Tb_CopyStart.Text);
                                ed = Convert.ToInt32(Tb_CopyEnd.Text);
                            }));
                            for (int ix = st - 1; ix < ed; ix++)
                            {
                                switch (Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()))
                                {
                                    case 1:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("线"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 31:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型1"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 32:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型2"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 61:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型1"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 62:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型2"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 63:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型3"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 2:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("点"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", "", "", global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 4:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("弧"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][5].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][6].ToString()) + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 5:
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("圆"), "00", (Convert.ToSingle(global.leftParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][5].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][6].ToString()) + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.leftParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.leftParameter.dt.Rows[ix][9].ToString(), global.leftParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.leftParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.leftParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                }
                            }
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                RefreshDataGrid();
                            }));
                        }
                        else if (global.CurrPlat.PlatName == 2)
                        {
                            int st = 0;
                            int ed = 0;
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                st = Convert.ToInt32(Tb_CopyStart.Text);
                                ed = Convert.ToInt32(Tb_CopyEnd.Text);
                            }));
                            for (int ix = st - 1; ix < ed; ix++)
                            {
                                switch (Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()))
                                {
                                    case 1:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("线"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 31:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型1"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 32:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型2"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 61:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型1"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 62:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型2"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 63:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型3"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 2:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("点"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", "", "", global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 4:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("弧"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][5].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][6].ToString()) + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                    case 5:
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("圆"), "00", (Convert.ToSingle(global.rightParameter.dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][5].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][6].ToString()) + dstY2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(global.rightParameter.dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), global.rightParameter.dt.Rows[ix][9].ToString(), global.rightParameter.dt.Rows[ix][10].ToString(), Convert.ToInt32(global.rightParameter.dt.Rows[ix][11].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][12].ToString()), Convert.ToInt32(global.rightParameter.dt.Rows[ix][13].ToString()));
                                        break;
                                }
                            }
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                RefreshDataGrid();
                            }));
                        }
                    }

                }
                cRun = false;
                CSTEP = 200;
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Btn_Program4_Click(null, null);

                }));

            }
            catch
            { }
        }

        private void Btn_CopyHandMovementCheckCancel_Click(object sender, RoutedEventArgs e)
        {
            cRun = false;
            CSTEP = 200;
            Btn_Program4_Click(null, null);
            CopyHandMovementCheckPopup.IsOpen = false;
        }


        int status5 = 1;
        private void Btn_Program5_Click(object sender, RoutedEventArgs e)
        {
            if (!Common.Common.CheckPathData(global.CurrPlat.PlatName))
                return;
            if (status1 == 2)
            {
                //MessageBox.Show(System.Windows.Application.Current.Resources["OP_END_ADD"] as string);
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请结束新增操作"), MessageButton.Yes, MessageLevel.None);
                return;
            }
            Btn_Program5.Focusable = false;
            if (status5 == 1)
            {
                status5 = 2;
                Btn_Program5.Style = FindResource("ButtonStyle23") as Style;
                if (status1 == 2)
                    Btn_Program1_Click(sender, e);
                if (status2 == 2)
                    Btn_Program2_Click(sender, e);
                if (status3 == 2)
                    Btn_Program3_Click(sender, e);
                if (status4 == 2)
                    Btn_Program4_Click(sender, e);
                if (status6 == 2)
                    Btn_Program6_Click(sender, e);
                if (status7 == 2)
                    Btn_Program7_Click(sender, e);

                Btn_Program1.IsEnabled = false;
                Btn_Program2.IsEnabled = false;
                Btn_Program3.IsEnabled = false;
                Btn_Program4.IsEnabled = false;
                Btn_Program6.IsEnabled = false;
                Btn_Program7.IsEnabled = false;
                Bt_Scan.IsEnabled = false;
                Bt_EditAltimetryPos.IsEnabled = false;
                Cb_EnableScan.IsEnabled = false;
                Cb_EnableTrackScan.IsEnabled = false;
                Cb_PlungeCutCheck_Copy1.IsEnabled = false;
                Cb_EnableAltimetry.IsEnabled = false;
                Bt_ScanWindow.IsEnabled = false;
                Cb_MarkGroupSelect.IsEnabled = false;
                Btn_CopySectionData.IsEnabled = false;
                MainWindow.cameraPage.img.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.rect2.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.ellipse.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.lineV.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.lineH.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.rect1.Visibility = Visibility.Hidden;
                //DrawPath();
                Thread pathViewThread = new Thread(PathViewThreadFun);
                pathViewThread.IsBackground = true;
                pathViewThread.Start();

                if (global.CurrPlat.PlatName == 1)
                    Common.Common.WriteMessage(true, ThisFile, "Btn_Program5_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("程式左平台检视：按下"));
                else if (global.CurrPlat.PlatName == 2)
                    Common.Common.WriteMessage(true, ThisFile, "Btn_Program5_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("程式右平台检视：按下"));
            }
            else
            {
                status5 = 1;
                Btn_Program5.Style = FindResource("ButtonStyle22") as Style;
                MainWindow.cameraPage.img.Visibility = Visibility.Visible;
                MainWindow.cameraPage.rect2.Visibility = Visibility.Visible;
                MainWindow.cameraPage.ellipse.Visibility = Visibility.Visible;
                if (global.systemParameter.spindlesType == SpindlesType.Saw)
                {
                    MainWindow.cameraPage.ellipse.Visibility = Visibility.Hidden;
                    MainWindow.cameraPage.rect1.Visibility = Visibility.Hidden;
                }
                MainWindow.cameraPage.lineV.Visibility = Visibility.Visible;
                MainWindow.cameraPage.lineH.Visibility = Visibility.Visible;
                DeletePath();
                Btn_Program1.IsEnabled = true;
                Btn_Program2.IsEnabled = true;
                Btn_Program3.IsEnabled = true;
                Btn_Program4.IsEnabled = true;
                Btn_Program5.IsEnabled = true;
                Btn_Program6.IsEnabled = true;
                Btn_Program7.IsEnabled = true;
                Cb_EnableScan.IsEnabled = true;
                Cb_EnableTrackScan.IsEnabled = true;
                Cb_MarkGroupSelect.IsEnabled = true;
                Cb_PlungeCutCheck_Copy1.IsEnabled = true;
                Btn_CopySectionData.IsEnabled = true;
                Cb_EnableAltimetry.IsEnabled = true;
                Bt_Scan.IsEnabled = (bool)Cb_EnableScan.IsChecked || (bool)Cb_EnableTrackScan.IsChecked;
                Bt_EditAltimetryPos.IsEnabled = (bool)Cb_EnableAltimetry.IsChecked;
                Bt_ScanWindow.IsEnabled = true;
            }
        }


        private void PathViewThreadFun()
        {
            DrawPath();

        }
        /*
        #region 20251107 新绘制方法

        /// <summary>
        /// 绘制路径主方法（根据当前平台区分左/右平台逻辑）
        /// </summary>
        private void DrawPath()
        {
            try
            {
                // 根据当前平台选择对应的参数和异常消息
                if (global.CurrPlat.PlatName == 1)
                {
                    DrawPlatformPath(
                        global.leftParameter,
                        Lang.T("左台板DrawPath异常")
                    );
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    DrawPlatformPath(
                        global.rightParameter,
                        Lang.T("右台板DrawPath异常")
                    );
                }
            }
            catch (Exception ex)
            {
                // 捕获平台判断外的全局异常
                Common.Common.WriteMessage(
                    false,
                    ThisFile,
                    "DrawPath",
                    (int)SystemErr.Err_SYSTEM_DrawPath_FAIL,
                    $"{Lang.T("操作:")}：{ex.Message}"
                );
            }
        }

        /// <summary>
        /// 公共绘制方法（左/右平台通用）
        /// </summary>
        /// <param name="param">左/右平台参数对象</param>
        /// <param name="errorMsg">异常提示文本</param>
        private void DrawPlatformPath(LRParam param, string errorMsg)
        {
            if (param == null || param.dt == null)
            {
                Common.Common.WriteMessage(false, ThisFile, "DrawPlatformPath", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, Lang.T("操作:") + Lang.T("右台板DrawPath异常"));
                return;
            }

            try
            {
                // 计算所有相关点的XY极值
                double minX, minY, maxX, maxY;
                // 初始从数据表格提取极值
                MinAndMaxXY(param.dt, param.BaseMarkPoint1[MSINDEX], out minX, out minY, out maxX, out maxY);

                // 补充MARK点1、2的XY值到极值计算
                UpdateMinMax(param.BaseMarkPoint1[MSINDEX].X, param.BaseMarkPoint1[MSINDEX].Y, ref minX, ref minY, ref maxX, ref maxY);
                UpdateMinMax(param.BaseMarkPoint2[MSINDEX].X, param.BaseMarkPoint2[MSINDEX].Y, ref minX, ref minY, ref maxX, ref maxY);

                // 补充数据表格中所有行的点到极值计算，确保所有绘制点都参与边界计算
                foreach (DataRow row in param.dt.Rows)
                {
                    // 假设行中X/Y坐标在索引0和1（根据实际数据结构调整）
                    if (double.TryParse(row[0].ToString(), out double x) && double.TryParse(row[1].ToString(), out double y))
                    {
                        UpdateMinMax(x, y, ref minX, ref minY, ref maxX, ref maxY);
                    }
                }

                // 计算宽高差值（确保非负，避免点位顺序导致的画面丢失）
                double dstX = maxX - minX; // 始终为非负数（max >= min）
                double dstY = maxY - minY; // 始终为非负数

                // 计算缩放比例和偏移量（居中显示）
                double scale = 1; // 缩放比例
                double offsetX = 0; // X轴偏移（用于居中）
                double offsetY = 0; // Y轴偏移（用于居中）
                const int margin = 30; // 画布边距

                // 根据宽高比决定缩放基准（避免拉伸）
                if (dstX > 0 && dstY > 0)
                {
                    if (dstX / dstY > 1.25) // 偏宽图形：按宽度缩放
                    {
                        scale = dstX / (canvasWidth - margin);
                        double scaledHeight = dstY / scale;
                        offsetY = (canvasHeight - margin - scaledHeight) / 2; // 垂直居中
                    }
                    else // 偏窄或正方形：按高度缩放
                    {
                        scale = dstY / (canvasHeight - margin);
                        double scaledWidth = dstX / scale;
                        offsetX = (canvasWidth - margin - scaledWidth) / 2; // 水平居中
                    }
                }
                // 处理无有效宽高的特殊情况
                else
                {
                    scale = 1;
                    offsetX = (canvasWidth - margin) / 2;
                    offsetY = (canvasHeight - margin) / 2;
                }

                // 转换原始坐标到画布坐标
                (double mark1X, double mark1Y) = ConvertToCanvasCoord(
                    param.BaseMarkPoint1[MSINDEX].X, param.BaseMarkPoint1[MSINDEX].Y,
                    minX, minY, scale, offsetX, offsetY, margin
                );
                (double mark2X, double mark2Y) = ConvertToCanvasCoord(
                    param.BaseMarkPoint2[MSINDEX].X, param.BaseMarkPoint2[MSINDEX].Y,
                    minX, minY, scale, offsetX, offsetY, margin
                );

                // 统一在UI线程执行所有绘制操作
                this.Dispatcher.Invoke(new Action(() =>
                {
                    // 绘制MARK点
                    DrawMark(mark1X, mark1Y);
                    DrawMark(mark2X, mark2Y);

                    // 遍历数据行绘制图形
                    for (int i = 0; i < param.dt.Rows.Count; i++)
                    {
                        // 安全转换类型
                        if (!int.TryParse(param.dt.Rows[i][11].ToString(), out int type))
                        {
                            continue; // 类型无效时跳过
                        }

                        // 根据类型绘制对应图形
                        switch (type)
                        {
                            case 1:
                            case 31:
                            case 61:
                                // 绘制虚线+实线
                                DrawDottedLine(param.dt, i, scale, mark1X, mark1Y, minX, minY);
                                DrawLine(param.dt, i, scale, mark1X, mark1Y, minX, minY);
                                break;
                            case 2:
                                // 绘制虚线+点
                                DrawDottedLine(param.dt, i, scale, mark1X, mark1Y, minX, minY);
                                DrawPoint(param.dt, i, scale, mark1X, mark1Y, minX, minY);
                                break;
                            case 32:
                            case 63:
                                // 绘制36类型虚线+实线
                                DrawDottedLine36(param.dt, i, scale, mark1X, mark1Y, minX, minY);
                                DrawLine(param.dt, i, scale, mark1X, mark1Y, minX, minY);
                                break;
                            case 62:
                                // 绘制实线
                                DrawLine(param.dt, i, scale, mark1X, mark1Y, minX, minY);
                                break;
                            case 5:
                                // 绘制虚线+圆形
                                DrawDottedLine(param.dt, i, scale, mark1X, mark1Y, minX, minY);
                                DrawCircle(param.dt, i, scale, mark1X, mark1Y, minX, minY);
                                break;
                            case 4:
                                // 绘制虚线+圆弧
                                DrawDottedLine(param.dt, i, scale, mark1X, mark1Y, minX, minY);
                                DrawArc(param.dt, i, scale, mark1X, mark1Y, minX, minY);
                                break;
                        }
                    }
                }));
            }
            catch (Exception ex)
            {
                Common.Common.WriteMessage(
                    false,
                    ThisFile,
                    "DrawPlatformPath",
                    (int)SystemErr.Err_SYSTEM_DrawPath_FAIL,
                    $"{Lang.T("操作:")}：{errorMsg}，{ex.Message}"
                );
            }
        }

        /// <summary>
        /// 将原始坐标转换为画布坐标
        /// </summary>
        /// <param name="originalX">原始X坐标</param>
        /// <param name="originalY">原始Y坐标</param>
        /// <param name="minX">X轴最小值</param>
        /// <param name="minY">Y轴最小值</param>
        /// <param name="scale">缩放比例</param>
        /// <param name="offsetX">X轴偏移（居中用）</param>
        /// <param name="offsetY">Y轴偏移（居中用）</param>
        /// <param name="margin">边距</param>
        /// <returns>画布坐标（X,Y）</returns>
        private (double, double) ConvertToCanvasCoord(
            double originalX, double originalY,
            double minX, double minY,
            double scale, double offsetX, double offsetY, int margin)
        {
            // 计算相对偏移（相对于minX/minY）→ 缩放 → 加上边距和居中偏移
            double canvasX = margin / 2 + offsetX + (originalX - minX) / scale;
            double canvasY = margin / 2 + offsetY + (originalY - minY) / scale;
            return (canvasX, canvasY);
        }

        /// <summary>
        /// 计算所有绘制点的XY轴极值
        /// </summary>
        /// <param name="dt">数据表格（存储绘制参数）</param>
        /// <param name="markPoint1">MARK点1（用于计算绝对坐标）</param>
        /// <param name="minX">输出X轴最小值</param>
        /// <param name="minY">输出Y轴最小值</param>
        /// <param name="maxX">输出X轴最大值</param>
        /// <param name="maxY">输出Y轴最大值</param>
        public void MinAndMaxXY(DataTable dt, PointF markPoint1, out double minX, out double minY, out double maxX, out double maxY)
        {
            // 初始化极值为double的边界值（避免初始值0干扰极值计算，如数据全为负数时）
            minX = double.MaxValue;
            minY = double.MaxValue;
            maxX = double.MinValue;
            maxY = double.MinValue;

            // 定义不同绘制类型对应的列索引映射（key：绘制类型，value：需要处理的X/Y列索引数组）
            // 列索引说明：3=起点X，4=起点Y，7=终点X，8=终点Y，5=中间点X，6=中间点Y
            Dictionary<int, int[][]> columnMap = new Dictionary<int, int[][]>
        {
            {1, new[] {new[] {3,4}, new[] {7,8}}},       // 类型1：处理3/4、7/8列
            {2, new[] {new[] {3,4}}},                   // 类型2：处理3/4列
            {31, new[] {new[] {3,4}, new[] {7,8}}},     // 类型31：处理3/4、7/8列
            {32, new[] {new[] {7,8}}},                  // 类型32：处理7/8列
            {61, new[] {new[] {3,4}, new[] {7,8}}},     // 类型61：处理3/4、7/8列
            {62, new[] {new[] {7,8}}},                  // 类型62：处理7/8列
            {63, new[] {new[] {7,8}}},                  // 类型63：处理7/8列
            {5, new[] {new[] {3,4}, new[] {5,6}, new[] {7,8}}}, // 类型5：处理3/4、5/6、7/8列
            {4, new[] {new[] {3,4}, new[] {5,6}, new[] {7,8}}}  // 类型4：处理3/4、5/6、7/8列
        };

            try
            {
                if (dt?.Rows.Count == 0)
                {
                    MyLog.TLog(ThisFile, "MinAndMaxXY", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, EnumTool.GetEnumDescription(EnumTool.GetEnumByValue(typeof(MachineState), ((int)global.Machine.currMachineState).ToString())) + "|" + "数据表格为空，无法计算极值");
                    return;
                }

                // 遍历所有数据行，计算极值
                foreach (DataRow row in dt.Rows)
                {
                    // 安全转换绘制类型（第11列）
                    if (!int.TryParse(row[11]?.ToString(), out int drawType) || !columnMap.ContainsKey(drawType))
                    {
                        MyLog.TLog(ThisFile, "MinAndMaxXY", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, EnumTool.GetEnumDescription(EnumTool.GetEnumByValue(typeof(MachineState), ((int)global.Machine.currMachineState).ToString())) + "|" + $"数据行绘制类型无效，行索引：{row.Table.Rows.IndexOf(row)}");
                        continue;
                    }

                    // 获取当前类型需要处理的列组合（如[3,4]代表X列3、Y列4）
                    int[][] columnPairs = columnMap[drawType];
                    foreach (var columnPair in columnPairs)
                    {
                        int xCol = columnPair[0];
                        int yCol = columnPair[1];

                        // 安全转换列值为double
                        if (!double.TryParse(row[xCol]?.ToString(), out double xVal) || !double.TryParse(row[yCol]?.ToString(), out double yVal))
                        {
                            MyLog.TLog(ThisFile, "MinAndMaxXY", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, EnumTool.GetEnumDescription(EnumTool.GetEnumByValue(typeof(MachineState), ((int)global.Machine.currMachineState).ToString())) + "|" + $"数据行列值转换失败，行索引：{row.Table.Rows.IndexOf(row)}，列索引：{xCol}/{yCol}");
                            continue;
                        }

                        // 计算绝对坐标（MARK点+列值偏移）
                        double absoluteX = markPoint1.X + xVal;
                        double absoluteY = markPoint1.Y + yVal;

                        // 更新极值
                        UpdateMinMax(absoluteX, absoluteY, ref minX, ref minY, ref maxX, ref maxY);
                    }
                }

                // 处理极值未更新的情况（所有数据转换失败）
                if (minX == double.MaxValue || maxX == double.MinValue)
                {
                    minX = maxX = markPoint1.X;
                    minY = maxY = markPoint1.Y;
                    MyLog.TLog(ThisFile, "MinAndMaxXY", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, EnumTool.GetEnumDescription(EnumTool.GetEnumByValue(typeof(MachineState), ((int)global.Machine.currMachineState).ToString())) + "|" + "无有效数据，极值默认使用MARK点坐标");
                }
            }
            catch (Exception ex)
            {
                MyLog.TLog(ThisFile, "MinAndMaxXY", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, EnumTool.GetEnumDescription(EnumTool.GetEnumByValue(typeof(MachineState), ((int)global.Machine.currMachineState).ToString())) + "|" + $"计算极值异常：{ex.Message}");
            }
        }

        /// <summary>
        /// 画布引用
        /// </summary>
        private Canvas DrawCanvas => MainWindow.cameraPage.canvas;

        /// <summary>
        /// 绘制MARK点（十字线）
        /// </summary>
        /// <param name="canvasX">画布X坐标</param>
        /// <param name="canvasY">画布Y坐标</param>
        public void DrawMark(double canvasX, double canvasY)
        {
            try
            {
                // 清除画布上所有旧的mark点（Tag筛选）
                var oldMarks = DrawCanvas.Children.OfType<Line>().Where(l => l.Tag?.ToString() == "MarkLine").ToList();
                foreach (var oldMark in oldMarks)
                {
                    DrawCanvas.Children.Remove(oldMark);
                }
                // 公共线属性（横向+纵向十字线通用）
                Action<Line> setLineCommonProps = line =>
                {
                    line.Margin = new Thickness(0);
                    line.Visibility = Visibility.Visible;
                    line.StrokeThickness = 3;
                    line.Stroke = System.Windows.Media.Brushes.Green;
                    line.Tag = "MarkLine"; // Tag标识
                };

                // 绘制横向十字线（左右延伸）
                Line horizontalLine = new Line
                {
                    X1 = canvasX - 5,
                    X2 = canvasX + 5,
                    Y1 = canvasY,
                    Y2 = canvasY
                };
                setLineCommonProps(horizontalLine);
                DrawCanvas.Children.Add(horizontalLine);

                // 绘制纵向十字线（上下延伸）
                Line verticalLine = new Line
                {
                    X1 = canvasX,
                    X2 = canvasX,
                    Y1 = canvasY - 5,
                    Y2 = canvasY + 5
                };
                setLineCommonProps(verticalLine);
                DrawCanvas.Children.Add(verticalLine);
            }
            catch (Exception ex)
            {
                Common.Common.WriteMessage(false, ThisFile, "DrawMark", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, Lang.T("操作:") + Lang.T("DrawMark异常"));
            }
        }

        /// <summary>
        /// 绘制实线
        /// </summary>
        /// <param name="dt">数据表格</param>
        /// <param name="rowIndex">数据行索引</param>
        /// <param name="scale">缩放比例</param>
        /// <param name="baseCanvasX">MARK点画布X坐标</param>
        /// <param name="baseCanvasY">MARK点画布Y坐标</param>
        /// <param name="minX">X轴最小值（原始坐标）</param>
        /// <param name="minY">Y轴最小值（原始坐标）</param>
        public void DrawLine(DataTable dt, int rowIndex, double scale, double baseCanvasX, double baseCanvasY, double minX, double minY)
        {
            try
            {
                DataRow row = dt.Rows[rowIndex];

                // 安全转换起点/终点坐标（原始坐标=MARK点+列值偏移）
                if (!double.TryParse(row[3]?.ToString(), out double startXOffset) || !double.TryParse(row[4]?.ToString(), out double startYOffset) ||
                    !double.TryParse(row[7]?.ToString(), out double endXOffset) || !double.TryParse(row[8]?.ToString(), out double endYOffset))
                {
                    Common.Common.WriteMessage(false, ThisFile, "DrawLine", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, Lang.T("操作:") + Lang.T("DrawLine异常"));
                    return;
                }

                // 原始坐标 = MARK点坐标 + 偏移量
                double originalStartX = global.CurrPlat.PlatName == 1 ? global.leftParameter.BaseMarkPoint1[MSINDEX].X + startXOffset : global.rightParameter.BaseMarkPoint1[MSINDEX].X + startXOffset;
                double originalStartY = global.CurrPlat.PlatName == 1 ? global.leftParameter.BaseMarkPoint1[MSINDEX].Y + startYOffset : global.rightParameter.BaseMarkPoint1[MSINDEX].Y + startYOffset;
                double originalEndX = global.CurrPlat.PlatName == 1 ? global.leftParameter.BaseMarkPoint1[MSINDEX].X + endXOffset : global.rightParameter.BaseMarkPoint1[MSINDEX].X + endXOffset;
                double originalEndY = global.CurrPlat.PlatName == 1 ? global.leftParameter.BaseMarkPoint1[MSINDEX].Y + endYOffset : global.rightParameter.BaseMarkPoint1[MSINDEX].Y + endYOffset;

                // 转换为画布坐标（与前文ConvertToCanvasCoord逻辑一致）
                double canvasStartX = baseCanvasX + (originalStartX - minX) / scale;
                double canvasStartY = baseCanvasY + (originalStartY - minY) / scale;
                double canvasEndX = baseCanvasX + (originalEndX - minX) / scale;
                double canvasEndY = baseCanvasY + (originalEndY - minY) / scale;

                // 创建实线
                Line line = new Line
                {
                    X1 = canvasStartX,
                    Y1 = canvasStartY,
                    X2 = canvasEndX,
                    Y2 = canvasEndY,
                    Stroke = System.Windows.Media.Brushes.White,
                    StrokeThickness = 3,
                    StrokeStartLineCap = PenLineCap.Round,
                    StrokeEndLineCap = PenLineCap.Round,
                    Tag = "DrawLine"
                };
                DrawCanvas.Children.Add(line);

                // 创建序号文本
                TextBlock textBlock = new TextBlock
                {
                    Text = (rowIndex + 1).ToString(),
                    Foreground = System.Windows.Media.Brushes.Blue,
                    Tag = "LineText"
                };
                Canvas.SetLeft(textBlock, canvasStartX);
                Canvas.SetTop(textBlock, canvasStartY);
                DrawCanvas.Children.Add(textBlock);
            }
            catch (Exception ex)
            {
                Common.Common.WriteMessage(false, ThisFile, "DrawLine", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, Lang.T("操作:") + Lang.T("DrawLine异常"));
            }
        }

        /// <summary>
        /// 绘制圆形（基于三点确定圆心和半径）
        /// </summary>
        /// <param name="dt">数据表格</param>
        /// <param name="rowIndex">数据行索引</param>
        /// <param name="scale">缩放比例</param>
        /// <param name="baseCanvasX">MARK点画布X坐标</param>
        /// <param name="baseCanvasY">MARK点画布Y坐标</param>
        /// <param name="minX">X轴最小值（原始坐标）</param>
        /// <param name="minY">Y轴最小值（原始坐标）</param>
        public void DrawCircle(DataTable dt, int rowIndex, double scale, double baseCanvasX, double baseCanvasY, double minX, double minY)
        {
            try
            {
                DataRow row = dt.Rows[rowIndex];

                // 安全转换三点坐标偏移量（3=起点，5=中间点，7=终点）
                double[] xOffsets = new double[3];
                double[] yOffsets = new double[3];
                if (!double.TryParse(row[3]?.ToString(), out xOffsets[0]) || !double.TryParse(row[4]?.ToString(), out yOffsets[0]) ||
                    !double.TryParse(row[5]?.ToString(), out xOffsets[1]) || !double.TryParse(row[6]?.ToString(), out yOffsets[1]) ||
                    !double.TryParse(row[7]?.ToString(), out xOffsets[2]) || !double.TryParse(row[8]?.ToString(), out yOffsets[2]))
                {
                    Common.Common.WriteMessage(false, ThisFile, "DrawCircle", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, Lang.T("操作:") + Lang.T("DrawCircel异常"));
                    return;
                }

                // 获取当前平台的MARK点
                PointF baseMarkPoint = global.CurrPlat.PlatName == 1 ? global.leftParameter.BaseMarkPoint1[MSINDEX] : global.rightParameter.BaseMarkPoint1[MSINDEX];

                // 计算三点原始坐标 + 转换为画布坐标
                PointF[] canvasPoints = new PointF[3];
                for (int i = 0; i < 3; i++)
                {
                    double originalX = baseMarkPoint.X + xOffsets[i];
                    double originalY = baseMarkPoint.Y + yOffsets[i];
                    canvasPoints[i] = new PointF(
                        (float)(baseCanvasX + (originalX - minX) / scale),
                        (float)(baseCanvasY + (originalY - minY) / scale)
                    );
                }

                // 计算圆心和半径
                if (!CalculateCicular(canvasPoints[0], canvasPoints[1], canvasPoints[2], out float centerX, out float centerY, out float radius))
                {
                    Common.Common.WriteMessage(false, ThisFile, "DrawCircle", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, Lang.T("操作:") + Lang.T("DrawCircel异常"));
                    // 绘制三点连线作为替代
                    DrawLineBetweenPoints(canvasPoints[0], canvasPoints[1]);
                    DrawLineBetweenPoints(canvasPoints[1], canvasPoints[2]);
                    return;
                }

                // 创建圆形（Ellipse模拟圆形，宽高相等）
                Ellipse ellipse = new Ellipse
                {
                    Width = 2 * radius,
                    Height = 2 * radius,
                    Stroke = System.Windows.Media.Brushes.White,
                    StrokeThickness = 3,
                    Tag = "DrawCircle"
                };
                Canvas.SetLeft(ellipse, centerX - radius);
                Canvas.SetTop(ellipse, centerY - radius);
                DrawCanvas.Children.Add(ellipse);

                // 创建序号文本
                TextBlock textBlock = new TextBlock
                {
                    Text = (rowIndex + 1).ToString(),
                    Foreground = System.Windows.Media.Brushes.Blue,
                    Tag = "CircleText"
                };
                Canvas.SetLeft(textBlock, centerX - radius);
                Canvas.SetTop(textBlock, centerY - radius);
                DrawCanvas.Children.Add(textBlock);
            }
            catch (Exception ex)
            {
                Common.Common.WriteMessage(false, ThisFile, "DrawCircle", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, $"{Lang.T("操作:")}：{Lang.T("DrawCircel异常")}，{Lang.T("异常信息：")}{ex.Message}");
            }
        }

        /// <summary>
        /// 绘制圆弧（基于三点确定圆心、半径和圆弧方向）
        /// </summary>
        /// <param name="dt">数据表格</param>
        /// <param name="rowIndex">数据行索引</param>
        /// <param name="scale">缩放比例</param>
        /// <param name="baseCanvasX">MARK点画布X坐标</param>
        /// <param name="baseCanvasY">MARK点画布Y坐标</param>
        /// <param name="minX">X轴最小值（原始坐标）</param>
        /// <param name="minY">Y轴最小值（原始坐标）</param>
        public void DrawArc(DataTable dt, int rowIndex, double scale, double baseCanvasX, double baseCanvasY, double minX, double minY)
        {
            try
            {
                DataRow row = dt.Rows[rowIndex];

                // 安全转换三点坐标偏移量（3=起点，5=中间点，7=终点）
                double[] xOffsets = new double[3];
                double[] yOffsets = new double[3];
                if (!double.TryParse(row[3]?.ToString(), out xOffsets[0]) || !double.TryParse(row[4]?.ToString(), out yOffsets[0]) ||
                    !double.TryParse(row[5]?.ToString(), out xOffsets[1]) || !double.TryParse(row[6]?.ToString(), out yOffsets[1]) ||
                    !double.TryParse(row[7]?.ToString(), out xOffsets[2]) || !double.TryParse(row[8]?.ToString(), out yOffsets[2]))
                {
                    Common.Common.WriteMessage(false, ThisFile, "DrawArc", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, Lang.T("操作:") + Lang.T("DrawArc异常"));
                    return;
                }

                // 获取当前平台的MARK点
                PointF baseMarkPoint = global.CurrPlat.PlatName == 1 ? global.leftParameter.BaseMarkPoint1[MSINDEX] : global.rightParameter.BaseMarkPoint1[MSINDEX];

                // 计算三点原始坐标 + 转换为画布坐标
                PointF[] canvasPoints = new PointF[3];
                for (int i = 0; i < 3; i++)
                {
                    double originalX = baseMarkPoint.X + xOffsets[i];
                    double originalY = baseMarkPoint.Y + yOffsets[i];
                    canvasPoints[i] = new PointF(
                        (float)(baseCanvasX + (originalX - minX) / scale),
                        (float)(baseCanvasY + (originalY - minY) / scale)
                    );
                }

                // 计算圆心和半径（失败时绘制直线替代）
                if (!CalculateCicular(canvasPoints[0], canvasPoints[1], canvasPoints[2], out float centerX, out float centerY, out float radius))
                {
                    Common.Common.WriteMessage(false, ThisFile, "DrawArc", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, Lang.T("操作:") + Lang.T("DrawArc异常"));
                    // 绘制三点连线替代
                    DrawLineBetweenPoints(canvasPoints[0], canvasPoints[2]);
                    return;
                }

                if (radius < 1e-3)
                {
                    Common.Common.WriteMessage(false, ThisFile, "DrawArc", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, Lang.T("操作:") + Lang.T("DrawArc异常"));
                    DrawLineBetweenPoints(canvasPoints[0], canvasPoints[2]);
                    return;
                }

                // 确定圆弧绘制方向（顺时针/逆时针）
                SweepDirection sweepDir = ((canvasPoints[1].X - canvasPoints[0].X) * (canvasPoints[2].Y - canvasPoints[0].Y) -
                                           (canvasPoints[2].X - canvasPoints[0].X) * (canvasPoints[1].Y - canvasPoints[0].Y)) < 0
                    ? SweepDirection.Counterclockwise
                    : SweepDirection.Clockwise;

                // 创建圆弧路径
                PathGeometry geometry = new PathGeometry();
                PathFigure figure = new PathFigure
                {
                    StartPoint = new System.Windows.Point(canvasPoints[0].X, canvasPoints[0].Y),
                    IsClosed = false
                };
                ArcSegment arc = new ArcSegment
                {
                    Point = new System.Windows.Point(canvasPoints[2].X, canvasPoints[2].Y),
                    Size = new System.Windows.Size(radius, radius), // 宽高等于半径
                    RotationAngle = 0,
                    IsLargeArc = false, // 是否绘制大圆弧
                    SweepDirection = sweepDir,
                    IsStroked = true
                };
                figure.Segments.Add(arc);
                geometry.Figures.Add(figure);

                // 创建路径控件
                System.Windows.Shapes.Path path = new System.Windows.Shapes.Path
                {
                    Data = geometry,
                    Stroke = System.Windows.Media.Brushes.White,
                    StrokeThickness = 3,
                    Tag = "DrawArc"
                };
                DrawCanvas.Children.Add(path);

                // 创建序号文本
                TextBlock textBlock = new TextBlock
                {
                    Text = (rowIndex + 1).ToString(),
                    Foreground = System.Windows.Media.Brushes.Blue,
                    Tag = "ArcText"
                };
                Canvas.SetLeft(textBlock, canvasPoints[0].X);
                Canvas.SetTop(textBlock, canvasPoints[0].Y);
                DrawCanvas.Children.Add(textBlock);
            }
            catch (Exception ex)
            {
                Common.Common.WriteMessage(false, ThisFile, "DrawArc", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, Lang.T("操作:") + Lang.T("DrawArc异常"));
            }
        }

        /// <summary>
        /// 绘制点（实心小圆）
        /// </summary>
        /// <param name="dt">数据表格</param>
        /// <param name="rowIndex">数据行索引</param>
        /// <param name="scale">缩放比例</param>
        /// <param name="baseCanvasX">MARK点画布X坐标</param>
        /// <param name="baseCanvasY">MARK点画布Y坐标</param>
        /// <param name="minX">X轴最小值（原始坐标）</param>
        /// <param name="minY">Y轴最小值（原始坐标）</param>
        public void DrawPoint(DataTable dt, int rowIndex, double scale, double baseCanvasX, double baseCanvasY, double minX, double minY)
        {
            try
            {
                DataRow row = dt.Rows[rowIndex];

                // 安全转换点坐标偏移量（3=X偏移，4=Y偏移）
                if (!double.TryParse(row[3]?.ToString(), out double xOffset) || !double.TryParse(row[4]?.ToString(), out double yOffset))
                {
                    Common.Common.WriteMessage(false, ThisFile, "DrawPoint", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, Lang.T("操作:") + Lang.T("DrawPoint异常"));
                    return;
                }

                // 获取当前平台的MARK点
                PointF baseMarkPoint = global.CurrPlat.PlatName == 1 ? global.leftParameter.BaseMarkPoint1[MSINDEX] : global.rightParameter.BaseMarkPoint1[MSINDEX];

                // 计算原始坐标 + 转换为画布坐标
                double originalX = baseMarkPoint.X + xOffset;
                double originalY = baseMarkPoint.Y + yOffset;
                double canvasX = baseCanvasX + (originalX - minX) / scale;
                double canvasY = baseCanvasY + (originalY - minY) / scale;

                // 创建实心点（Ellipse）
                Ellipse ellipse = new Ellipse
                {
                    Width = 4,
                    Height = 4,
                    Fill = System.Windows.Media.Brushes.White,
                    Stroke = System.Windows.Media.Brushes.White,
                    StrokeThickness = 1,
                    Tag = "DrawPoint"
                };
                // 居中绘制（椭圆左上角坐标 = 目标坐标 - 半径）
                Canvas.SetLeft(ellipse, canvasX - 2);
                Canvas.SetTop(ellipse, canvasY - 2);
                DrawCanvas.Children.Add(ellipse);

                // 创建序号文本
                TextBlock textBlock = new TextBlock
                {
                    Text = (rowIndex + 1).ToString(),
                    Foreground = System.Windows.Media.Brushes.Blue,
                    Tag = "PointText"
                };
                Canvas.SetLeft(textBlock, canvasX - 2);
                Canvas.SetTop(textBlock, canvasY - 2);
                DrawCanvas.Children.Add(textBlock);
            }
            catch (Exception ex)
            {
                Common.Common.WriteMessage(false, ThisFile, "DrawPoint", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, $"{Lang.T("操作:")}：{Lang.T("DrawPoint异常")}，{Lang.T("异常信息：")}{ex.Message}");
            }
        }

        /// <summary>
        /// 绘制虚线（连接当前点与上一个点，最后一个点连接起点）
        /// </summary>
        /// <param name="dt">当前平台的数据表格</param>
        /// <param name="rowIndex">数据行索引</param>
        /// <param name="scale">缩放比例</param>
        /// <param name="baseCanvasX">MARK点画布X坐标</param>
        /// <param name="baseCanvasY">MARK点画布Y坐标</param>
        /// <param name="minX">X轴最小值（原始坐标）</param>
        /// <param name="minY">Y轴最小值（原始坐标）</param>
        public void DrawDottedLine(DataTable dt, int rowIndex, double scale, double baseCanvasX, double baseCanvasY, double minX, double minY)
        {
            try
            {
                if (dt.Rows.Count <= 1) return;

                DataRow currentRow = dt.Rows[rowIndex];
                // 避免行索引越界
                if (rowIndex < 0 || rowIndex >= dt.Rows.Count)
                {
                    MyLog.TLog(ThisFile, "DrawDottedLine", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, EnumTool.GetEnumDescription(EnumTool.GetEnumByValue(typeof(MachineState), ((int)global.Machine.currMachineState).ToString())) + "|" + $"行索引无效：{rowIndex}");
                    return;
                }

                // 连接当前点与起点
                if (rowIndex == dt.Rows.Count - 1)
                {
                    DataRow startRow = dt.Rows[0]; 
                                                   
                    if (startRow == null)
                    {
                        MyLog.TLog(ThisFile, "DrawDottedLine", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, EnumTool.GetEnumDescription(EnumTool.GetEnumByValue(typeof(MachineState), ((int)global.Machine.currMachineState).ToString())) + "|" + $"起点行数据为空：{rowIndex}");
                        return;
                    }
                    // 绘制当前点到起点的虚线
                    DrawDashedLineSegment(currentRow, startRow, scale, baseCanvasX, baseCanvasY, minX, minY);
                }

                // 非第一行连接当前点与上一行
                if (rowIndex > 0)
                {
                    DataRow prevRow = dt.Rows[rowIndex - 1];
                    DrawDashedLineSegment(currentRow, prevRow, scale, baseCanvasX, baseCanvasY, minX, minY);
                }
            }
            catch (Exception ex)
            {
                MyLog.TLog(ThisFile, "DrawDottedLine", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, EnumTool.GetEnumDescription(EnumTool.GetEnumByValue(typeof(MachineState), ((int)global.Machine.currMachineState).ToString())) + "|" + $"DrawDottedLine方法异常：{ex}");
            }
        }

        /// <summary>
        /// 绘制36类型虚线（最后一个点连接起点）
        /// </summary>
        /// <param name="dt">当前平台的数据表格</param>
        /// <param name="rowIndex">数据行索引</param>
        /// <param name="scale">缩放比例</param>
        /// <param name="baseCanvasX">MARK点画布X坐标</param>
        /// <param name="baseCanvasY">MARK点画布Y坐标</param>
        /// <param name="minX">X轴最小值（原始坐标）</param>
        /// <param name="minY">Y轴最小值（原始坐标）</param>
        public void DrawDottedLine36(DataTable dt, int rowIndex, double scale, double baseCanvasX, double baseCanvasY, double minX, double minY)
        {
            try
            {
                if (dt.Rows.Count <= 1 || rowIndex != dt.Rows.Count - 1) return;

                DataRow currentRow = dt.Rows[rowIndex];
                DataRow startRow = dt.Rows[0];
                if (startRow == null)
                {
                    MyLog.TLog(ThisFile, "DrawDottedLine36", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, EnumTool.GetEnumDescription(EnumTool.GetEnumByValue(typeof(MachineState), ((int)global.Machine.currMachineState).ToString())) + "|" + $"起点数据为空");
                    return;
                }

                // 强制使用当前平台MARK点
                PointF baseMarkPoint = global.CurrPlat.PlatName == 1
                    ? global.leftParameter.BaseMarkPoint1[MSINDEX]
                    : global.rightParameter.BaseMarkPoint1[MSINDEX];
                // 重新计算起点坐标
                double startXOffset = double.TryParse(startRow[3]?.ToString(), out double x) ? x : 0;
                double startYOffset = double.TryParse(startRow[4]?.ToString(), out double y) ? y : 0;
                double originalStartX = baseMarkPoint.X + startXOffset;
                double originalStartY = baseMarkPoint.Y + startYOffset;
                double startCanvasX = baseCanvasX + (originalStartX - minX) / scale;
                double startCanvasY = baseCanvasY + (originalStartY - minY) / scale;

                // 绘制最后一条虚线
                Line dashedLine = new Line
                {
                    X1 = GetCurrentPointX(currentRow, scale, baseCanvasX, minX, baseMarkPoint),
                    Y1 = GetCurrentPointY(currentRow, scale, baseCanvasY, minY, baseMarkPoint),
                    X2 = startCanvasX,
                    Y2 = startCanvasY,
                    Stroke = System.Windows.Media.Brushes.Red,
                    StrokeThickness = 1,
                    StrokeDashArray = new DoubleCollection { 2, 3 },
                    Tag = "DottedLine36"
                };
                DrawCanvas.Children.Add(dashedLine);
            }
            catch (Exception ex)
            {
                MyLog.TLog(ThisFile, "DrawDottedLine36", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, EnumTool.GetEnumDescription(EnumTool.GetEnumByValue(typeof(MachineState), ((int)global.Machine.currMachineState).ToString())) + "|" + $"DrawDottedLine36方法异常：{ex}");
            }
        }

        /// <summary>
        /// 计算三点确定的圆（圆心+半径）
        /// </summary>
        /// <param name="p1">点1（画布坐标）</param>
        /// <param name="p2">点2（画布坐标）</param>
        /// <param name="p3">点3（画布坐标）</param>
        /// <param name="centerX">输出圆心X坐标</param>
        /// <param name="centerY">输出圆心Y坐标</param>
        /// <param name="radius">输出半径</param>
        /// <returns>是否计算成功（false=三点共线）</returns>
        public bool CalculateCicular(PointF p1, PointF p2, PointF p3, out float centerX, out float centerY, out float radius)
        {
            centerX = 0;
            centerY = 0;
            radius = 0;

            try
            {
                float x1 = p1.X, y1 = p1.Y;
                float x2 = p2.X, y2 = p2.Y;
                float x3 = p3.X, y3 = p3.Y;

                // 先判断三点是否共线（三点组成的三角形面积为0则共线）
                float area = (x2 - x1) * (y3 - y1) - (x3 - x1) * (y2 - y1);
                if (Math.Abs(area) < 1e-3) // 允许微小像素误差
                {
                    MyLog.TLog(ThisFile, "CalculateCicular", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, EnumTool.GetEnumDescription(EnumTool.GetEnumByValue(typeof(MachineState), ((int)global.Machine.currMachineState).ToString())) + "|" + $"计算圆参数异常");
                    return false;
                }

                // 计算系数（两点连线的中垂线方程系数）
                float e = 2 * (x2 - x1);
                float f = 2 * (y2 - y1);
                float g = x2 * x2 - x1 * x1 + y2 * y2 - y1 * y1;
                float a = 2 * (x3 - x2);
                float b = 2 * (y3 - y2);
                float c = x3 * x3 - x2 * x2 + y3 * y3 - y2 * y2;

                // 计算分母
                float denominator = e * b - a * f;
                if (Math.Abs(denominator) < 1e-6)
                {
                    MyLog.TLog(ThisFile, "CalculateCicular", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, EnumTool.GetEnumDescription(EnumTool.GetEnumByValue(typeof(MachineState), ((int)global.Machine.currMachineState).ToString())) + "|" + $"计算圆参数异常");
                    return false;
                }

                // 计算圆心坐标
                centerX = (g * b - c * f) / denominator;
                centerY = (a * g - c * e) / denominator;

                // 计算半径
                radius = (float)Math.Sqrt(Math.Pow(centerX - x1, 2) + Math.Pow(centerY - y1, 2));
                if (radius < 1e-3) // 半径小于1像素
                {
                    MyLog.TLog(ThisFile, "CalculateCicular", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, EnumTool.GetEnumDescription(EnumTool.GetEnumByValue(typeof(MachineState), ((int)global.Machine.currMachineState).ToString())) + "|" + $"计算圆参数异常");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                MyLog.TLog(ThisFile, "CalculateCicular", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, EnumTool.GetEnumDescription(EnumTool.GetEnumByValue(typeof(MachineState), ((int)global.Machine.currMachineState).ToString())) + "|" + $"计算圆参数异常：{ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 更新XY轴极值
        /// </summary>
        private void UpdateMinMax(double x, double y, ref double minX, ref double minY, ref double maxX, ref double maxY)
        {
            minX = Math.Min(minX, x);
            maxX = Math.Max(maxX, x);
            minY = Math.Min(minY, y);
            maxY = Math.Max(maxY, y);
        }

        /// <summary>
        /// 获取目标点的画布坐标（根据行数据类型确定使用的列）
        /// </summary>
        private (double x, double y) GetTargetPointCanvasCoord(DataRow row, double scale, double baseCanvasX, double baseCanvasY, double minX, double minY)
        {
            int drawType = int.TryParse(row[11]?.ToString(), out int type) ? type : 0;
            double xOffset, yOffset;

            // 类型2使用3/4列（起点），其他类型使用7/8列（终点）
            if (drawType == 2)
            {
                xOffset = double.TryParse(row[3]?.ToString(), out double x) ? x : 0;
                yOffset = double.TryParse(row[4]?.ToString(), out double y) ? y : 0;
            }
            else
            {
                xOffset = double.TryParse(row[7]?.ToString(), out double x) ? x : 0;
                yOffset = double.TryParse(row[8]?.ToString(), out double y) ? y : 0;
            }

            // 获取当前平台的MARK点
            PointF baseMarkPoint = global.CurrPlat.PlatName == 1 ? global.leftParameter.BaseMarkPoint1[MSINDEX] : global.rightParameter.BaseMarkPoint1[MSINDEX];

            // 计算原始坐标 + 画布坐标
            double originalX = baseMarkPoint.X + xOffset;
            double originalY = baseMarkPoint.Y + yOffset;
            return (
                baseCanvasX + (originalX - minX) / scale,
                baseCanvasY + (originalY - minY) / scale
            );
        }

        /// <summary>
        /// 绘制单段虚线
        /// </summary>
        /// <param name="currentRow">当前点行数据</param>
        /// <param name="targetRow">目标点行数据</param>
        /// <param name="scale">缩放比例</param>
        /// <param name="baseCanvasX">MARK点画布X坐标</param>
        /// <param name="baseCanvasY">MARK点画布Y坐标</param>
        /// <param name="minX">X轴最小值（原始坐标）</param>
        /// <param name="minY">Y轴最小值（原始坐标）</param>
        /// <param name="isType36">是否为36类型虚线（仅用于Tag标识）</param>
        private void DrawDashedLineSegment(DataRow currentRow, DataRow targetRow, double scale, double baseCanvasX, double baseCanvasY, double minX, double minY, bool isType36 = false)
        {
            // 获取当前点画布坐标（使用3/4列：起点）
            if (!double.TryParse(currentRow[3]?.ToString(), out double currXOffset) || !double.TryParse(currentRow[4]?.ToString(), out double currYOffset))
            {
                MyLog.TLog(ThisFile, "DrawDashedLineSegment", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, EnumTool.GetEnumDescription(EnumTool.GetEnumByValue(typeof(MachineState), ((int)global.Machine.currMachineState).ToString())) + "|" + "虚线当前点坐标转换失败");
                return;
            }

            // 获取目标点画布坐标
            var (targetX, targetY) = GetTargetPointCanvasCoord(targetRow, scale, baseCanvasX, baseCanvasY, minX, minY);

            // 获取当前平台的MARK点
            PointF baseMarkPoint = global.CurrPlat.PlatName == 1 ? global.leftParameter.BaseMarkPoint1[MSINDEX] : global.rightParameter.BaseMarkPoint1[MSINDEX];

            // 计算当前点原始坐标 + 画布坐标
            double originalCurrX = baseMarkPoint.X + currXOffset;
            double originalCurrY = baseMarkPoint.Y + currYOffset;
            double currCanvasX = baseCanvasX + (originalCurrX - minX) / scale;
            double currCanvasY = baseCanvasY + (originalCurrY - minY) / scale;

            // 创建虚线
            Line dashedLine = new Line
            {
                X1 = currCanvasX,
                Y1 = currCanvasY,
                X2 = targetX,
                Y2 = targetY,
                Stroke = System.Windows.Media.Brushes.Red,
                StrokeThickness = 1,
                StrokeDashArray = new DoubleCollection { 2, 3 }, // 虚线样式：2像素实线+3像素空白
                Tag = isType36 ? "DottedLine36" : "DottedLine"
            };
            DrawCanvas.Children.Add(dashedLine);
        }

        /// <summary>
        /// 获取当前点的画布X坐标
        /// </summary>
        /// <param name="row"></param>
        /// <param name="scale"></param>
        /// <param name="baseCanvasX"></param>
        /// <param name="minX"></param>
        /// <param name="baseMarkPoint"></param>
        /// <returns></returns>
        private double GetCurrentPointX(DataRow row, double scale, double baseCanvasX, double minX, PointF baseMarkPoint)
        {
            double xOffset = double.TryParse(row[3]?.ToString(), out double x) ? x : 0;
            double originalX = baseMarkPoint.X + xOffset;
            return baseCanvasX + (originalX - minX) / scale;
        }

        /// <summary>
        /// 获取当前点的画布Y坐标
        /// </summary>
        /// <param name="row"></param>
        /// <param name="scale"></param>
        /// <param name="baseCanvasY"></param>
        /// <param name="minY"></param>
        /// <param name="baseMarkPoint"></param>
        /// <returns></returns>
        private double GetCurrentPointY(DataRow row, double scale, double baseCanvasY, double minY, PointF baseMarkPoint)
        {
            double yOffset = double.TryParse(row[4]?.ToString(), out double y) ? y : 0;
            double originalY = baseMarkPoint.Y + yOffset;
            return baseCanvasY + (originalY - minY) / scale;
        }


        /// <summary>
        /// 圆/圆弧绘制失败时改为绘制直线
        /// </summary>
        /// <param name="p1"></param>
        /// <param name="p2"></param>
        private void DrawLineBetweenPoints(PointF p1, PointF p2)
        {
            Line line = new Line
            {
                X1 = p1.X,
                Y1 = p1.Y,
                X2 = p2.X,
                Y2 = p2.Y,
                Stroke = System.Windows.Media.Brushes.Yellow, // 黄色区分
                StrokeThickness = 3,
                Tag = "FallbackLine"
            };
            DrawCanvas.Children.Add(line);
        }
        #endregion
        */

        #region 20251107 弃用旧绘制方法
        private void DrawPath()
        {
            if (global.CurrPlat.PlatName == 1)
            {
                try
                {
                    double minX, minY, maxX, maxY;
                    MinAndMaxXY(global.leftParameter.dt, global.leftParameter.BaseMarkPoint1[MSINDEX], out minX, out minY, out maxX, out maxY);

                    if (global.leftParameter.BaseMarkPoint1[MSINDEX].X < minX)
                        minX = global.leftParameter.BaseMarkPoint1[MSINDEX].X;
                    if (global.leftParameter.BaseMarkPoint1[MSINDEX].X > maxX)
                        maxX = global.leftParameter.BaseMarkPoint1[MSINDEX].X;

                    if (global.leftParameter.BaseMarkPoint2[MSINDEX].X < minX)
                        minX = global.leftParameter.BaseMarkPoint2[MSINDEX].X;
                    if (global.leftParameter.BaseMarkPoint2[MSINDEX].X > maxX)
                        maxX = global.leftParameter.BaseMarkPoint2[MSINDEX].X;

                    if (global.leftParameter.BaseMarkPoint1[MSINDEX].Y < minY)
                        minY = global.leftParameter.BaseMarkPoint1[MSINDEX].Y;
                    if (global.leftParameter.BaseMarkPoint1[MSINDEX].Y > maxY)
                        maxY = global.leftParameter.BaseMarkPoint1[MSINDEX].Y;

                    if (global.leftParameter.BaseMarkPoint2[MSINDEX].Y < minY)
                        minY = global.leftParameter.BaseMarkPoint2[MSINDEX].Y;
                    if (global.leftParameter.BaseMarkPoint2[MSINDEX].Y > maxY)
                        maxY = global.leftParameter.BaseMarkPoint2[MSINDEX].Y;
                    double dstY = maxY - minY;
                    double dstX = maxX - minX;

                    double YPix = 0;
                    double XPix = 0;
                    //double odX = 0;
                    //double odY = 0;
                    //double od = 0;
                    double m = 1;
                    double orgX = 0;
                    double orgY = 0;
                    double orgX1 = 0;
                    double orgY1 = 0;

                    if ((Math.Abs(dstX / dstY)) > 1.25)
                    {
                        XPix = (canvasWidth - 30) * dstX / Math.Abs(dstX);
                        m = Math.Abs(dstX) / (canvasWidth - 30);
                        YPix = dstY / m;
                        orgY = (canvasHeight - 30 - YPix) / 2;
                    }
                    else
                    {
                        YPix = (canvasHeight - 30) * dstY / Math.Abs(dstY);
                        m = Math.Abs(dstY) / (canvasHeight - 30);
                        XPix = dstX / m;
                        orgX = (canvasWidth - 30 - XPix) / 2;
                    }
                    this.Dispatcher.Invoke(new Action(() =>
                    {

                        DrawMark(15 + orgX + (global.leftParameter.BaseMarkPoint1[MSINDEX].X - minX) / m, orgY + (global.leftParameter.BaseMarkPoint1[MSINDEX].Y - minY) / m);

                        DrawMark(15 + orgX + (global.leftParameter.BaseMarkPoint2[MSINDEX].X - minX) / m, orgY + (global.leftParameter.BaseMarkPoint2[MSINDEX].Y - minY) / m);
                    }));
                    orgX1 = 15 + orgX + (global.leftParameter.BaseMarkPoint1[MSINDEX].X - minX) / m;
                    orgY1 = 15 + orgY + (global.leftParameter.BaseMarkPoint1[MSINDEX].Y - minY) / m;

                    for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                    {
                        switch (Convert.ToInt32(global.leftParameter.dt.Rows[i][11]))
                        {
                            case 1:
                                //
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawDottedLine(global.leftParameter.dt, i, m, orgX1, orgY1);
                                    DrawLine(global.leftParameter.dt, i, m, orgX1, orgY1);
                                }));
                                break;
                            case 2:
                                //
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawDottedLine(global.leftParameter.dt, i, m, orgX1, orgY1);
                                    DrawPoint(global.leftParameter.dt, i, m, orgX1, orgY1);
                                }));
                                break;
                            case 31:
                                //
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawDottedLine(global.leftParameter.dt, i, m, orgX1, orgY1);
                                    DrawLine(global.leftParameter.dt, i, m, orgX1, orgY1);
                                }));
                                break;
                            case 32:
                                //
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawDottedLine36(global.leftParameter.dt, i, m, orgX1, orgY1);
                                    DrawLine(global.leftParameter.dt, i, m, orgX1, orgY1);
                                }));
                                break;
                            case 61:
                                //
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawDottedLine(global.leftParameter.dt, i, m, orgX1, orgY1);
                                    DrawLine(global.leftParameter.dt, i, m, orgX1, orgY1);
                                }));
                                break;
                            case 62:
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine(global.leftParameter.dt, i, m, orgX1, orgY1);
                                }));
                                break;
                            case 63:
                                //
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawDottedLine36(global.leftParameter.dt, i, m, orgX1, orgY1);
                                    DrawLine(global.leftParameter.dt, i, m, orgX1, orgY1);
                                }));
                                break;
                            case 5:
                                //
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawDottedLine(global.leftParameter.dt, i, m, orgX1, orgY1);
                                    DrawCircel(global.leftParameter.dt, i, m, orgX1, orgY1);
                                }));
                                break;
                            case 4:
                                //
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawDottedLine(global.leftParameter.dt, i, m, orgX1, orgY1);
                                    DrawArc(global.leftParameter.dt, i, m, orgX1, orgY1);
                                }));
                                break;
                        }
                    }
                }
                catch
                (Exception ex)
                {
                    MyLog.ErrLog(" ERR:" + ex);
                    Common.Common.WriteMessage(false, ThisFile, "DrawPath", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, Lang.T("操作:") + Lang.T("左台板DrawPath异常"));
                }
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                try
                {
                    double minX, minY, maxX, maxY;
                    MinAndMaxXY(global.rightParameter.dt, global.rightParameter.BaseMarkPoint1[MSINDEX], out minX, out minY, out maxX, out maxY);

                    if (global.rightParameter.BaseMarkPoint1[MSINDEX].X < minX)
                        minX = global.rightParameter.BaseMarkPoint1[MSINDEX].X;
                    if (global.rightParameter.BaseMarkPoint1[MSINDEX].X > maxX)
                        maxX = global.rightParameter.BaseMarkPoint1[MSINDEX].X;

                    if (global.rightParameter.BaseMarkPoint2[MSINDEX].X < minX)
                        minX = global.rightParameter.BaseMarkPoint2[MSINDEX].X;
                    if (global.rightParameter.BaseMarkPoint2[MSINDEX].X > maxX)
                        maxX = global.rightParameter.BaseMarkPoint2[MSINDEX].X;

                    if (global.rightParameter.BaseMarkPoint1[MSINDEX].Y < minY)
                        minY = global.rightParameter.BaseMarkPoint1[MSINDEX].Y;
                    if (global.rightParameter.BaseMarkPoint1[MSINDEX].Y > maxY)
                        maxY = global.rightParameter.BaseMarkPoint1[MSINDEX].Y;

                    if (global.rightParameter.BaseMarkPoint2[MSINDEX].Y < minY)
                        minY = global.rightParameter.BaseMarkPoint2[MSINDEX].Y;
                    if (global.rightParameter.BaseMarkPoint2[MSINDEX].Y > maxY)
                        maxY = global.rightParameter.BaseMarkPoint2[MSINDEX].Y;
                    double dstY = maxY - minY;
                    double dstX = maxX - minX;
                    double YPix = 0;
                    double XPix = 0;
                    //double odX = 0;
                    //double odY = 0;
                    //double od = 0;
                    double m = 1;
                    double orgX = 0;
                    double orgY = 0;
                    double orgX1 = 0;
                    double orgY1 = 0;
                    bool mirror = false;
                    if ((Math.Abs(dstX / dstY)) > 1.25)
                    {
                        XPix = (canvasWidth - 30) * dstX / Math.Abs(dstX);
                        m = Math.Abs(dstX) / (canvasWidth - 30);
                        YPix = dstY / m;
                        orgY = (canvasHeight - 30 - YPix) / 2;
                    }
                    else
                    {
                        YPix = (canvasHeight - 30) * dstY / Math.Abs(dstY);
                        m = Math.Abs(dstY) / (canvasHeight - 30);
                        XPix = dstX / m;
                        orgX = (canvasWidth - 30 - XPix) / 2;
                    }
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        mirror = true;
                    }
                    this.Dispatcher.Invoke(new Action(() =>
                    {
                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                        {
                            DrawMark(canvasWidth - (15 + orgX + (global.rightParameter.BaseMarkPoint1[MSINDEX].X - minX) / m), orgY + (global.rightParameter.BaseMarkPoint1[MSINDEX].Y - minY) / m);

                            DrawMark(canvasWidth - (15 + orgX + (global.rightParameter.BaseMarkPoint2[MSINDEX].X - minX) / m), orgY + (global.rightParameter.BaseMarkPoint2[MSINDEX].Y - minY) / m);
                        }
                        else
                        {
                            DrawMark(15 + orgX + (global.rightParameter.BaseMarkPoint1[MSINDEX].X - minX) / m, orgY + (global.rightParameter.BaseMarkPoint1[MSINDEX].Y - minY) / m);

                            DrawMark(15 + orgX + (global.rightParameter.BaseMarkPoint2[MSINDEX].X - minX) / m, orgY + (global.rightParameter.BaseMarkPoint2[MSINDEX].Y - minY) / m);
                        }

                    }));
                    orgX1 = 15 + orgX + (global.rightParameter.BaseMarkPoint1[MSINDEX].X - minX) / m;
                    orgY1 = 15 + orgY + (global.rightParameter.BaseMarkPoint1[MSINDEX].Y - minY) / m;
                    for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                    {
                        switch (Convert.ToInt32(global.rightParameter.dt.Rows[i][11]))
                        {
                            case 1:
                                //
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawDottedLine(global.rightParameter.dt, i, m, orgX1, orgY1, mirror);
                                    DrawLine(global.rightParameter.dt, i, m, orgX1, orgY1, mirror);
                                }));
                                break;
                            case 2:
                                //
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawDottedLine(global.rightParameter.dt, i, m, orgX1, orgY1, mirror);
                                    DrawPoint(global.rightParameter.dt, i, m, orgX1, orgY1, mirror);
                                }));
                                break;
                            case 31:
                                //
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawDottedLine(global.rightParameter.dt, i, m, orgX1, orgY1, mirror);
                                    DrawLine(global.rightParameter.dt, i, m, orgX1, orgY1, mirror);
                                }));
                                break;
                            case 32:
                                //
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawDottedLine36(global.rightParameter.dt, i, m, orgX1, orgY1, mirror);
                                    DrawLine(global.rightParameter.dt, i, m, orgX1, orgY1, mirror);
                                }));
                                break;
                            case 61:
                                //
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawDottedLine(global.rightParameter.dt, i, m, orgX1, orgY1, mirror);
                                    DrawLine(global.rightParameter.dt, i, m, orgX1, orgY1, mirror);
                                }));
                                break;
                            case 62:
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine(global.rightParameter.dt, i, m, orgX1, orgY1, mirror);
                                }));
                                break;
                            case 63:
                                //
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawDottedLine36(global.rightParameter.dt, i, m, orgX1, orgY1, mirror);
                                    DrawLine(global.rightParameter.dt, i, m, orgX1, orgY1, mirror);
                                }));
                                break;
                            case 5:
                                //
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawDottedLine(global.rightParameter.dt, i, m, orgX1, orgY1, mirror);
                                    DrawCircel(global.rightParameter.dt, i, m, orgX1, orgY1, mirror);
                                }));
                                break;
                            case 4:
                                //
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawDottedLine(global.rightParameter.dt, i, m, orgX1, orgY1, mirror);
                                    DrawArc(global.rightParameter.dt, i, m, orgX1, orgY1, mirror);
                                }));
                                break;
                        }
                    }
                }
                catch
                (Exception ex)
                {
                    MyLog.ErrLog(" ERR:" + ex);
                    Common.Common.WriteMessage(false, ThisFile, "DrawPath", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, Lang.T("操作:") + Lang.T("右台板DrawPath异常"));
                }
            }
        }

        public void MinAndMaxXY(DataTable dt, PointF markPoint1, out double minX, out double minY, out double maxX, out double maxY)
        {
            minX = 0;
            maxX = 0;
            minY = 0;
            maxY = 0;
            try
            {
                if (dt.Rows.Count > 0)
                {
                    minX = markPoint1.X + Convert.ToDouble(dt.Rows[0][3]);
                    maxX = markPoint1.X + Convert.ToDouble(dt.Rows[0][3]);
                    minY = markPoint1.Y + Convert.ToDouble(dt.Rows[0][4]);
                    maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[0][4]);
                }
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    switch (dt.Rows[i][11])
                    {
                        case 1:
                            if (markPoint1.X + Convert.ToDouble(dt.Rows[i][3]) < minX)
                            {
                                minX = markPoint1.X + Convert.ToDouble(dt.Rows[i][3]);
                            }
                            else if (markPoint1.X + Convert.ToDouble(dt.Rows[i][3]) > maxX)
                            {
                                maxX = markPoint1.X + Convert.ToDouble(dt.Rows[i][3]);
                            }

                            if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]) < minY)
                            {
                                minY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]);
                            }
                            else if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]) > maxY)
                            {
                                maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]);
                            }

                            if (markPoint1.X + Convert.ToDouble(dt.Rows[i][7]) < minX)
                            {
                                minX = markPoint1.X + Convert.ToDouble(dt.Rows[i][7]);
                            }
                            else if (markPoint1.X + Convert.ToDouble(dt.Rows[i][7]) > maxX)
                            {
                                maxX = markPoint1.X + Convert.ToDouble(dt.Rows[i][7]);
                            }

                            if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]) < minY)
                            {
                                minY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            else if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]) > maxY)
                            {
                                maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            break;
                        case 2:
                            if (markPoint1.X + Convert.ToDouble(dt.Rows[i][3]) < minX)
                            {
                                minX = markPoint1.X + Convert.ToDouble(dt.Rows[i][3]);
                            }
                            else if (markPoint1.X + Convert.ToDouble(dt.Rows[i][3]) > maxX)
                            {
                                maxX = markPoint1.X + Convert.ToDouble(dt.Rows[i][3]);
                            }

                            if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]) < minY)
                            {
                                minY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]);
                            }
                            else if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]) > maxY)
                            {
                                maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]);
                            }
                            break;
                        case 31:
                            if (markPoint1.X + Convert.ToDouble(dt.Rows[i][3]) < minX)
                            {
                                minX = markPoint1.X + Convert.ToDouble(dt.Rows[i][3]);
                            }
                            else if (markPoint1.X + Convert.ToDouble(dt.Rows[i][3]) > maxX)
                            {
                                maxX = markPoint1.X + Convert.ToDouble(dt.Rows[i][3]);
                            }

                            if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]) < minY)
                            {
                                minY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]);
                            }
                            else if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]) > maxY)
                            {
                                maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]);
                            }

                            if (markPoint1.X + Convert.ToDouble(dt.Rows[i][7]) < minX)
                            {
                                minX = markPoint1.X + Convert.ToDouble(dt.Rows[i][7]);
                            }
                            else if (markPoint1.X + Convert.ToDouble(dt.Rows[i][7]) > maxX)
                            {
                                maxX = markPoint1.X + Convert.ToDouble(dt.Rows[i][7]);
                            }

                            if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]) < minY)
                            {
                                minY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            else if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]) > maxY)
                            {
                                maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            break;
                        case 32:
                            if (markPoint1.X + Convert.ToDouble(dt.Rows[i][7]) < minX)
                            {
                                minX = markPoint1.X + Convert.ToDouble(dt.Rows[i][7]);
                            }
                            else if (markPoint1.X + Convert.ToDouble(dt.Rows[i][7]) > maxX)
                            {
                                maxX = markPoint1.X + Convert.ToDouble(dt.Rows[i][7]);
                            }

                            if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]) < minY)
                            {
                                minY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            else if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]) > maxY)
                            {
                                maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            break;
                        case 61:
                            if (markPoint1.X + Convert.ToDouble(dt.Rows[i][3]) < minX)
                            {
                                minX = markPoint1.X + Convert.ToDouble(dt.Rows[i][3]);
                            }
                            else if (markPoint1.X + Convert.ToDouble(dt.Rows[i][3]) > maxX)
                            {
                                maxX = markPoint1.X + Convert.ToDouble(dt.Rows[i][3]);
                            }

                            if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]) < minY)
                            {
                                minY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]);
                            }
                            else if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]) > maxY)
                            {
                                maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]);
                            }

                            if (markPoint1.X + Convert.ToDouble(dt.Rows[i][7]) < minX)
                            {
                                minX = markPoint1.X + Convert.ToDouble(dt.Rows[i][7]);
                            }
                            else if (markPoint1.X + Convert.ToDouble(dt.Rows[i][7]) > maxX)
                            {
                                maxX = markPoint1.X + Convert.ToDouble(dt.Rows[i][7]);
                            }

                            if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]) < minY)
                            {
                                minY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            else if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]) > maxY)
                            {
                                maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            break;
                        case 62:
                            if (markPoint1.X + Convert.ToDouble(dt.Rows[i][7]) < minX)
                            {
                                minX = markPoint1.X + Convert.ToDouble(dt.Rows[i][7]);
                            }
                            else if (markPoint1.X + Convert.ToDouble(dt.Rows[i][7]) > maxX)
                            {
                                maxX = markPoint1.X + Convert.ToDouble(dt.Rows[i][7]);
                            }

                            if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]) < minY)
                            {
                                minY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            else if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]) > maxY)
                            {
                                maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            break;
                        case 63:
                            if (markPoint1.X + Convert.ToDouble(dt.Rows[i][7]) < minX)
                            {
                                minX = markPoint1.X + Convert.ToDouble(dt.Rows[i][7]);
                            }
                            else if (markPoint1.X + Convert.ToDouble(dt.Rows[i][7]) > maxX)
                            {
                                maxX = markPoint1.X + Convert.ToDouble(dt.Rows[i][7]);
                            }

                            if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]) < minY)
                            {
                                minY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            else if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]) > maxY)
                            {
                                maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            break;
                        case 5:
                            if (markPoint1.X + Convert.ToDouble(dt.Rows[i][3]) < minX)
                            {
                                minX = markPoint1.X + Convert.ToDouble(dt.Rows[i][3]);
                            }
                            else if (markPoint1.X + Convert.ToDouble(dt.Rows[i][3]) > maxX)
                            {
                                maxX = markPoint1.X + Convert.ToDouble(dt.Rows[i][3]);
                            }

                            if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]) < minY)
                            {
                                minY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]);
                            }
                            else if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]) > maxY)
                            {
                                maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]);
                            }

                            if (markPoint1.X + Convert.ToDouble(dt.Rows[i][5]) < minX)
                            {
                                minX = markPoint1.X + Convert.ToDouble(dt.Rows[i][5]);
                            }
                            else if (markPoint1.X + Convert.ToDouble(dt.Rows[i][5]) > maxX)
                            {
                                maxX = markPoint1.X + Convert.ToDouble(dt.Rows[i][5]);
                            }

                            if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][6]) < minY)
                            {
                                minY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][6]);
                            }
                            else if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][6]) > maxY)
                            {
                                maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][6]);
                            }

                            if (markPoint1.X + Convert.ToDouble(dt.Rows[i][7]) < minX)
                            {
                                minX = markPoint1.X + Convert.ToDouble(dt.Rows[i][7]);
                            }
                            else if (markPoint1.X + Convert.ToDouble(dt.Rows[i][7]) > maxX)
                            {
                                maxX = markPoint1.X + Convert.ToDouble(dt.Rows[i][7]);
                            }

                            if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]) < minY)
                            {
                                minY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            else if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]) > maxY)
                            {
                                maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            break;
                        case 4:
                            if (markPoint1.X + Convert.ToDouble(dt.Rows[i][3]) < minX)
                            {
                                minX = markPoint1.X + Convert.ToDouble(dt.Rows[i][3]);
                            }
                            else if (markPoint1.X + Convert.ToDouble(dt.Rows[i][3]) > maxX)
                            {
                                maxX = markPoint1.X + Convert.ToDouble(dt.Rows[i][3]);
                            }

                            if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]) < minY)
                            {
                                minY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]);
                            }
                            else if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]) > maxY)
                            {
                                maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]);
                            }

                            if (markPoint1.X + Convert.ToDouble(dt.Rows[i][5]) < minX)
                            {
                                minX = markPoint1.X + Convert.ToDouble(dt.Rows[i][5]);
                            }
                            else if (markPoint1.X + Convert.ToDouble(dt.Rows[i][5]) > maxX)
                            {
                                maxX = markPoint1.X + Convert.ToDouble(dt.Rows[i][5]);
                            }

                            if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][6]) < minY)
                            {
                                minY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][6]);
                            }
                            else if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][6]) > maxY)
                            {
                                maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][6]);
                            }

                            if (markPoint1.X + Convert.ToDouble(dt.Rows[i][7]) < minX)
                            {
                                minX = markPoint1.X + Convert.ToDouble(dt.Rows[i][7]);
                            }
                            else if (markPoint1.X + Convert.ToDouble(dt.Rows[i][7]) > maxX)
                            {
                                maxX = markPoint1.X + Convert.ToDouble(dt.Rows[i][7]);
                            }

                            if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]) < minY)
                            {
                                minY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            else if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]) > maxY)
                            {
                                maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            break;
                    }
                }
            }
            catch
            { }
        }

        public void DrawMark(double XPix, double YPix)
        {
            try
            {
                Line lineM21 = new Line();
                Thickness thickness = new Thickness(0, 0, 0, 0);
                lineM21.Margin = thickness;
                lineM21.Visibility = System.Windows.Visibility.Visible;
                lineM21.StrokeThickness = 3;
                lineM21.Stroke = System.Windows.Media.Brushes.Green;
                lineM21.X1 = XPix - 5;
                lineM21.X2 = XPix + 5;
                lineM21.Y1 = YPix;
                lineM21.Y2 = YPix;
                lineM21.Name = "line";
                MainWindow.cameraPage.canvas.Children.Add(lineM21);
                Line lineM22 = new Line();
                thickness = new Thickness(0, 0, 0, 0);
                lineM22.Margin = thickness;
                lineM22.Visibility = System.Windows.Visibility.Visible;
                lineM22.StrokeThickness = 3;
                lineM22.Stroke = System.Windows.Media.Brushes.Green;
                lineM22.X1 = XPix;
                lineM22.X2 = XPix;
                lineM22.Y1 = YPix - 5;
                lineM22.Y2 = YPix + 5;
                lineM22.Name = "line";
                MainWindow.cameraPage.canvas.Children.Add(lineM22);
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
                Common.Common.WriteMessage(false, ThisFile, "DrawMark", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, Lang.T("操作:") + Lang.T("DrawMark异常"));
            }
        }

        public void DrawLine(DataTable dt, int i, double m, double orgX, double orgY, bool mirror = false)
        {
            try
            {
                Line line1 = new Line();
                Thickness thickness1 = new Thickness(0, 0, 0, 0);
                line1.Margin = thickness1;
                line1.Visibility = System.Windows.Visibility.Visible;
                line1.StrokeThickness = 3;
                line1.Stroke = System.Windows.Media.Brushes.White;
                line1.StrokeStartLineCap = PenLineCap.Round;
                line1.StrokeEndLineCap = PenLineCap.Round;
                if (mirror)
                {
                    line1.X1 = canvasWidth - (orgX + Convert.ToDouble(dt.Rows[i][3]) / m);
                    line1.X2 = canvasWidth - (orgX + Convert.ToDouble(dt.Rows[i][7]) / m);
                }
                else
                {
                    line1.X1 = orgX + Convert.ToDouble(dt.Rows[i][3]) / m;
                    line1.X2 = orgX + Convert.ToDouble(dt.Rows[i][7]) / m;
                }
                line1.Y1 = orgY + Convert.ToDouble(dt.Rows[i][4]) / m;
                line1.Y2 = orgY + Convert.ToDouble(dt.Rows[i][8]) / m;
                line1.Name = "line";
                MainWindow.cameraPage.canvas.Children.Add(line1);
                TextBlock textBlock = new TextBlock();
                textBlock.Name = "textBlock1";
                textBlock.Foreground = System.Windows.Media.Brushes.Blue;
                textBlock.Text = (i + 1).ToString();
                Canvas.SetLeft(textBlock, line1.X1);
                Canvas.SetTop(textBlock, line1.Y1);
                MainWindow.cameraPage.canvas.Children.Add(textBlock);
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
                Common.Common.WriteMessage(false, ThisFile, "DrawLine", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, Lang.T("操作:") + Lang.T("DrawLine异常"));
            }
        }

        public void DrawCircel(DataTable dt, int i, double m, double orgX, double orgY, bool mirror = false)
        {
            try
            {
                PointF pt1 = new PointF();
                PointF pt2 = new PointF();
                PointF pt3 = new PointF();
                if (mirror)
                {
                    pt1.X = (float)(canvasWidth - (orgX + Convert.ToDouble(dt.Rows[i][3]) / m));
                    pt2.X = (float)(canvasWidth - (orgX + Convert.ToDouble(dt.Rows[i][5]) / m));
                    pt3.X = (float)(canvasWidth - (orgX + Convert.ToDouble(dt.Rows[i][7]) / m));
                }
                else
                {
                    pt1.X = (float)(orgX + Convert.ToDouble(dt.Rows[i][3]) / m);
                    pt2.X = (float)(orgX + Convert.ToDouble(dt.Rows[i][5]) / m);
                    pt3.X = (float)(orgX + Convert.ToDouble(dt.Rows[i][7]) / m);
                }
                pt1.Y = (float)(orgY + Convert.ToDouble(dt.Rows[i][4]) / m);
                pt2.Y = (float)(orgY + Convert.ToDouble(dt.Rows[i][6]) / m);
                pt3.Y = (float)(orgY + Convert.ToDouble(dt.Rows[i][8]) / m);
                float cx;
                float cy;
                float r;
                CalculateCicular(pt1, pt2, pt3, out cx, out cy, out r);
                Ellipse ellipse5 = new Ellipse();
                //ellipse5.Fill = new SolidColorBrush(System.Windows.Media.Colors.White);
                ellipse5.StrokeThickness = 3;
                ellipse5.Stroke = new SolidColorBrush(System.Windows.Media.Colors.White); ;
                ellipse5.Width = (double)2 * r;
                ellipse5.Height = (double)2 * r;
                Canvas.SetLeft(ellipse5, cx - r);
                Canvas.SetTop(ellipse5, cy - r);
                ellipse5.Name = "ellipse2";
                MainWindow.cameraPage.canvas.Children.Add(ellipse5);
                TextBlock textBlock = new TextBlock();
                textBlock.Name = "textBlock1";
                textBlock.Foreground = System.Windows.Media.Brushes.Blue;
                textBlock.Text = (i + 1).ToString();
                Canvas.SetLeft(textBlock, cx - r);
                Canvas.SetTop(textBlock, cy - r);
                MainWindow.cameraPage.canvas.Children.Add(textBlock);
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
                Common.Common.WriteMessage(false, ThisFile, "DrawCircel", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, Lang.T("操作:") + Lang.T("DrawCircel异常"));
            }
        }

        public void DrawArc(DataTable dt, int i, double m, double orgX, double orgY, bool mirror = false)
        {
            try
            {
                PointF pt51 = new PointF();
                PointF pt52 = new PointF();
                PointF pt53 = new PointF();
                if (mirror)
                {
                    pt51.X = (float)(canvasWidth - (orgX + Convert.ToDouble(dt.Rows[i][3]) / m));
                    pt52.X = (float)(canvasWidth - (orgX + Convert.ToDouble(dt.Rows[i][5]) / m));
                    pt53.X = (float)(canvasWidth - (orgX + Convert.ToDouble(dt.Rows[i][7]) / m));
                }
                else
                {
                    pt51.X = (float)(orgX + Convert.ToDouble(dt.Rows[i][3]) / m);
                    pt52.X = (float)(orgX + Convert.ToDouble(dt.Rows[i][5]) / m);
                    pt53.X = (float)(orgX + Convert.ToDouble(dt.Rows[i][7]) / m);
                }

                pt51.Y = (float)(orgY + Convert.ToDouble(dt.Rows[i][4]) / m);
                pt52.Y = (float)(orgY + Convert.ToDouble(dt.Rows[i][6]) / m);
                pt53.Y = (float)(orgY + Convert.ToDouble(dt.Rows[i][8]) / m);
                float cx5;
                float cy5;
                float r5;
                CalculateCicular(pt51, pt52, pt53, out cx5, out cy5, out r5);
                System.Windows.Shapes.Path path = new System.Windows.Shapes.Path();
                PathGeometry pathGeometry = new PathGeometry();

                SweepDirection sd = SweepDirection.Clockwise;
                if ((pt52.X - pt51.X) * (pt53.Y - pt51.Y) - (pt53.X - pt51.X) * (pt52.Y - pt51.Y) < 0)
                    sd = SweepDirection.Counterclockwise;
                else
                    sd = SweepDirection.Clockwise;
                ArcSegment arc = new ArcSegment(new System.Windows.Point(pt53.X, pt53.Y), new System.Windows.Size(r5, r5), 0, false, sd, true);
                PathFigure figure = new PathFigure();
                figure.StartPoint = new System.Windows.Point(pt51.X, pt51.Y);
                figure.Segments.Add(arc);
                pathGeometry.Figures.Add(figure);
                path.Data = pathGeometry;
                path.Stroke = System.Windows.Media.Brushes.White;
                path.StrokeThickness = 3;
                path.Name = "path";
                MainWindow.cameraPage.canvas.Children.Add(path);
                TextBlock textBlock = new TextBlock();
                textBlock.Name = "textBlock1";
                textBlock.Foreground = System.Windows.Media.Brushes.Blue;
                textBlock.Text = (i + 1).ToString();
                Canvas.SetLeft(textBlock, pt51.X);
                Canvas.SetTop(textBlock, pt51.Y);
                MainWindow.cameraPage.canvas.Children.Add(textBlock);
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
                Common.Common.WriteMessage(false, ThisFile, "DrawArc", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, Lang.T("操作:") + Lang.T("DrawArc异常"));
            }
        }

        public void DrawPoint(DataTable dt, int i, double m, double orgX, double orgY, bool mirror = false)
        {
            try
            {
                Ellipse ellipse = new Ellipse();
                ellipse.Fill = new SolidColorBrush(System.Windows.Media.Colors.White);
                ellipse.StrokeThickness = 1;
                ellipse.Stroke = new SolidColorBrush(System.Windows.Media.Colors.White); ;
                ellipse.Width = (double)4;
                ellipse.Height = (double)4;
                if (mirror)
                {
                    Canvas.SetLeft(ellipse, canvasWidth - (orgX + Convert.ToDouble(dt.Rows[i][3]) / m - 2));
                }
                else
                {
                    Canvas.SetLeft(ellipse, orgX + Convert.ToDouble(dt.Rows[i][3]) / m - 2);
                }
                Canvas.SetTop(ellipse, orgY + Convert.ToDouble(dt.Rows[i][4]) / m - 2);
                ellipse.Name = "ellipse2";
                MainWindow.cameraPage.canvas.Children.Add(ellipse);
                TextBlock textBlock = new TextBlock();
                textBlock.Name = "textBlock1";
                textBlock.Foreground = System.Windows.Media.Brushes.Blue;
                textBlock.Text = (i + 1).ToString();
                if (mirror)
                {
                    Canvas.SetLeft(textBlock, canvasWidth - (orgX + Convert.ToDouble(dt.Rows[i][3]) / m - 2));
                }
                else
                {
                    Canvas.SetLeft(textBlock, orgX + Convert.ToDouble(dt.Rows[i][3]) / m - 2);
                }
                Canvas.SetTop(textBlock, orgY + Convert.ToDouble(dt.Rows[i][4]) / m - 2);
                MainWindow.cameraPage.canvas.Children.Add(textBlock);
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
                Common.Common.WriteMessage(false, ThisFile, "DrawPoint", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, Lang.T("操作:") + Lang.T("DrawPoint异常"));
            }
        }

        public void DrawDottedLine(DataTable dt, int i, double m, double orgX, double orgY, bool mirror = false)
        {
            try
            {
                if (i > 0 && i < dt.Rows.Count - 1)
                {
                    Line line0 = new Line();
                    Thickness thickness0 = new Thickness(0, 0, 0, 0);
                    line0.Margin = thickness0;
                    line0.Visibility = System.Windows.Visibility.Visible;
                    line0.StrokeThickness = 1;
                    line0.StrokeDashArray = new DoubleCollection() { 2, 3 };
                    line0.Stroke = System.Windows.Media.Brushes.Red;
                    if (mirror)
                    {
                        line0.X1 = canvasWidth - (orgX + Convert.ToDouble(dt.Rows[i][3]) / m);
                    }
                    else
                    {
                        line0.X1 = orgX + Convert.ToDouble(dt.Rows[i][3]) / m;
                    }
                    line0.Y1 = orgY + Convert.ToDouble(dt.Rows[i][4]) / m;

                    if (Convert.ToInt32(dt.Rows[i - 1][11]) == 2)
                    {
                        if (mirror)
                        {
                            line0.X2 = canvasWidth - (orgX + Convert.ToDouble(dt.Rows[i - 1][3]) / m);
                        }
                        else
                        {
                            line0.X2 = orgX + Convert.ToDouble(dt.Rows[i - 1][3]) / m;
                        }
                        line0.Y2 = orgY + Convert.ToDouble(dt.Rows[i - 1][4]) / m;
                    }
                    else
                    {
                        if (mirror)
                        {
                            line0.X2 = canvasWidth - (orgX + Convert.ToDouble(dt.Rows[i - 1][7]) / m);
                        }
                        else
                        {
                            line0.X2 = orgX + Convert.ToDouble(dt.Rows[i - 1][7]) / m;
                        }
                        line0.Y2 = orgY + Convert.ToDouble(dt.Rows[i - 1][8]) / m;
                    }
                    line0.Name = "line";
                    MainWindow.cameraPage.canvas.Children.Add(line0);
                }
                else if (i == dt.Rows.Count - 1)
                {
                    Line line0 = new Line();
                    Thickness thickness0 = new Thickness(0, 0, 0, 0);
                    line0.Margin = thickness0;
                    line0.Visibility = System.Windows.Visibility.Visible;
                    line0.StrokeThickness = 1;
                    line0.StrokeDashArray = new DoubleCollection() { 2, 3 };
                    line0.Stroke = System.Windows.Media.Brushes.Red;
                    if (mirror)
                    {
                        line0.X1 = canvasWidth - (orgX + Convert.ToDouble(dt.Rows[i][3]) / m);
                    }
                    else
                    {
                        line0.X1 = orgX + Convert.ToDouble(dt.Rows[i][3]) / m;
                    }
                    line0.Y1 = orgY + Convert.ToDouble(dt.Rows[i][4]) / m;

                    if (Convert.ToInt32(dt.Rows[i - 1][11]) == 2)
                    {
                        if (mirror)
                        {
                            line0.X2 = canvasWidth - (orgX + Convert.ToDouble(dt.Rows[i - 1][3]) / m);
                        }
                        else
                        {
                            line0.X2 = orgX + Convert.ToDouble(dt.Rows[i - 1][3]) / m;
                        }
                        line0.Y2 = orgY + Convert.ToDouble(dt.Rows[i - 1][4]) / m;
                    }
                    else
                    {
                        if (mirror)
                        {
                            line0.X2 = canvasWidth - (orgX + Convert.ToDouble(dt.Rows[i - 1][7]) / m);
                        }
                        else
                        {
                            line0.X2 = orgX + Convert.ToDouble(dt.Rows[i - 1][7]) / m;
                        }
                        line0.Y2 = orgY + Convert.ToDouble(dt.Rows[i - 1][8]) / m;
                    }
                    line0.Name = "line";
                    MainWindow.cameraPage.canvas.Children.Add(line0);

                    Line line01 = new Line();
                    Thickness thickness01 = new Thickness(0, 0, 0, 0);
                    line01.Margin = thickness01;
                    line01.Visibility = System.Windows.Visibility.Visible;
                    line01.StrokeThickness = 1;
                    line01.StrokeDashArray = new DoubleCollection() { 2, 3 };
                    line01.Stroke = System.Windows.Media.Brushes.Red;
                    if (Convert.ToInt32(dt.Rows[i][11]) == 2)
                    {
                        if (mirror)
                        {
                            line01.X1 = canvasWidth - (orgX + Convert.ToDouble(dt.Rows[i][3]) / m);
                        }
                        else
                        {
                            line01.X1 = orgX + Convert.ToDouble(dt.Rows[i][3]) / m;
                        }
                        line01.Y1 = orgY + Convert.ToDouble(dt.Rows[i][4]) / m;
                    }
                    else
                    {
                        if (mirror)
                        {
                            line01.X1 = canvasWidth - (orgX + Convert.ToDouble(dt.Rows[i][7]) / m);
                        }
                        else
                        {
                            line01.X1 = orgX + Convert.ToDouble(dt.Rows[i][7]) / m;
                        }
                        line01.Y1 = orgY + Convert.ToDouble(dt.Rows[i][8]) / m;
                    }
                    if (mirror)
                    {
                        line01.X2 = canvasWidth - (orgX + Convert.ToDouble(dt.Rows[0][3]) / m);
                    }
                    else
                    {
                        line01.X2 = orgX + Convert.ToDouble(dt.Rows[0][3]) / m;
                    }
                    line01.Y2 = orgY + Convert.ToDouble(dt.Rows[0][4]) / m;

                    line01.Name = "line";
                    MainWindow.cameraPage.canvas.Children.Add(line01);
                }
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
                Common.Common.WriteMessage(false, ThisFile, "DrawDottedLine", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, Lang.T("操作:") + Lang.T("DrawDottedLine异常"));
            }
        }

        public void DrawDottedLine36(DataTable dt, int i, double m, double orgX, double orgY, bool mirror = false)
        {
            try
            {
                if (i == global.rightParameter.dt.Rows.Count - 1)
                {
                    Line line01 = new Line();
                    Thickness thickness01 = new Thickness(0, 0, 0, 0);
                    line01.Margin = thickness01;
                    line01.Visibility = System.Windows.Visibility.Visible;
                    line01.StrokeThickness = 1;
                    line01.StrokeDashArray = new DoubleCollection() { 2, 3 };
                    line01.Stroke = System.Windows.Media.Brushes.Red;
                    if (mirror)
                    {
                        line01.X1 = canvasWidth - (orgX + Convert.ToDouble(dt.Rows[i][7]) / m);
                        line01.X2 = canvasWidth - (orgX + Convert.ToDouble(dt.Rows[0][3]) / m);
                    }
                    else
                    {
                        line01.X1 = orgX + Convert.ToDouble(dt.Rows[i][7]) / m;
                        line01.X2 = orgX + Convert.ToDouble(dt.Rows[0][3]) / m;
                    }
                    line01.Y1 = orgY + Convert.ToDouble(dt.Rows[i][8]) / m;
                    line01.Y2 = orgY + Convert.ToDouble(dt.Rows[0][4]) / m;

                    line01.Name = "line";
                    MainWindow.cameraPage.canvas.Children.Add(line01);
                }
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
                Common.Common.WriteMessage(false, ThisFile, "DrawDottedLine36", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, Lang.T("操作:") + Lang.T("DrawDottedLine36异常"));
            }
        }

        public void CalculateCicular(PointF px1, PointF px2, PointF px3, out float X, out float Y, out float R)
        {
            float x1, y1, x2, y2, x3, y3;
            float a, b, c, g, e, f;
            x1 = px1.X;
            y1 = px1.Y;
            x2 = px2.X;
            y2 = px2.Y;
            x3 = px3.X;
            y3 = px3.Y;
            e = 2 * (x2 - x1);
            f = 2 * (y2 - y1);
            g = x2 * x2 - x1 * x1 + y2 * y2 - y1 * y1;
            a = 2 * (x3 - x2);
            b = 2 * (y3 - y2);
            c = x3 * x3 - x2 * x2 + y3 * y3 - y2 * y2;
            X = (g * b - c * f) / (e * b - a * f);
            Y = (a * g - c * e) / (a * f - b * e);
            R = (float)Math.Sqrt((X - x1) * (X - x1) + (Y - y1) * (Y - y1));
        }

        #endregion
        private void DeletePath()
        {
            this.Dispatcher.Invoke(new Action(() =>
            {
                if (global.CurrPlat.PlatName == 1 || global.CurrPlat.PlatName == 2)
                {
                    try
                    {
                        for (int i = 0; i < MainWindow.cameraPage.canvas.Children.Count; i++)
                        {
                            if (MainWindow.cameraPage.canvas.Children[i].GetType().Name == "Line")
                            {
                                var line = MainWindow.cameraPage.canvas.Children[i] as System.Windows.Shapes.Line;
                                if (line.Name == "line")
                                {
                                    MainWindow.cameraPage.canvas.Children.RemoveAt(i);
                                    i--;
                                }
                            }
                            else if (MainWindow.cameraPage.canvas.Children[i].GetType().Name == "Ellipse")
                            {
                                var ellipse = MainWindow.cameraPage.canvas.Children[i] as System.Windows.Shapes.Ellipse;

                                if (ellipse.Name == "ellipse2")
                                {
                                    MainWindow.cameraPage.canvas.Children.RemoveAt(i);
                                    i--;
                                }
                            }
                            else if (MainWindow.cameraPage.canvas.Children[i].GetType().Name == "Path")
                            {
                                var path = MainWindow.cameraPage.canvas.Children[i] as System.Windows.Shapes.Path;

                                if (path.Name == "path")
                                {
                                    MainWindow.cameraPage.canvas.Children.RemoveAt(i);
                                    i--;
                                }
                            }
                            else if (MainWindow.cameraPage.canvas.Children[i].GetType().Name == "TextBlock")
                            {
                                var textBlock = MainWindow.cameraPage.canvas.Children[i] as TextBlock;

                                if (textBlock.Name.Contains("textBlock1"))
                                {
                                    MainWindow.cameraPage.canvas.Children.RemoveAt(i);
                                    i--;
                                }
                            }
                        }
                    }
                    catch
                    (Exception ex)
                    {
                        MyLog.ErrLog(" ERR:" + ex);
                        Common.Common.WriteMessage(false, ThisFile, "DeletePath", (int)SystemErr.Err_SYSTEM_DrawPath_FAIL, Lang.T("操作:") + Lang.T("DeletePath异常"));
                    }
                }
            }));
        }

        int status6 = 1;
        /// <summary>
        /// 修正
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Program6_Click(object sender, RoutedEventArgs e)
        {
            if (global.CurrPlat.PlatName == 1)
            {
                if (global.leftParameter.dt.Rows.Count <= 0)
                {
                    MessageResult UpdatePath = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案切割轨迹为空，请检查"), MessageButton.Yes, MessageLevel.Warn);
                    return;
                }
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                if (global.rightParameter.dt.Rows.Count <= 0)
                {
                    MessageResult UpdatePath = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案切割轨迹为空，请检查"), MessageButton.Yes, MessageLevel.Warn);
                    return;
                }
            }
            if (!Common.Common.CheckPathData(global.CurrPlat.PlatName))
                return;
            if (status1 == 2)
            {
                //MessageBox.Show(System.Windows.Application.Current.Resources["OP_END_ADD"] as string);
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请结束新增操作"), MessageButton.Yes, MessageLevel.None);
                return;
            }
            Btn_Program6.Focusable = false;
            if (status6 == 1)
            {
                status6 = 2;
                Update = true;
                Btn_Program6.Style = FindResource("ButtonStyle25") as Style;
                if (status1 == 2)
                    Btn_Program1_Click(sender, e);
                if (status2 == 2)
                    Btn_Program2_Click(sender, e);
                if (status3 == 2)
                    Btn_Program3_Click(sender, e);
                if (status4 == 2)
                    Btn_Program4_Click(sender, e);
                if (status5 == 2)
                    Btn_Program5_Click(sender, e);
                if (status7 == 2)
                    Btn_Program7_Click(sender, e);
                Cb_MarkGroupSelect.IsEnabled = false;
                Btn_Program1.IsEnabled = false;
                Btn_Program2.IsEnabled = false;
                Btn_Program3.IsEnabled = false;
                Btn_Program4.IsEnabled = false;
                Btn_Program5.IsEnabled = false;
                Btn_Program7.IsEnabled = false;
                Bt_Scan.IsEnabled = false;
                Bt_EditAltimetryPos.IsEnabled = false;
                Cb_EnableScan.IsEnabled = false;
                Cb_EnableTrackScan.IsEnabled = false;
                Cb_PlungeCutCheck_Copy1.IsEnabled = false;
                Cb_EnableAltimetry.IsEnabled = false;
                Bt_ScanWindow.IsEnabled = false;
                Btn_CopySectionData.IsEnabled = false;
                global.leftParameter.BtSt = 6;
                global.rightParameter.BtSt = 6;

                //获取第一条记录切割模式

                if (global.CurrPlat.PlatName == 1)
                {
                    if (global.leftParameter.dt.Rows.Count <= 0)
                    {
                        MessageResult UpdatePath = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案切割轨迹为空，请检查"), MessageButton.Yes, MessageLevel.Warn);
                        return;
                    }
                    CutterType cutterModel = CutterType.Milling;
                    int angle = 0;
                    if (global.leftParameter.Workpiece > 1)
                    {
                        cutterModel = (CutterType)Convert.ToInt32(global.leftParameter.dt.Rows[1][13].ToString());
                        angle = Convert.ToInt32(global.leftParameter.dt.Rows[1][12].ToString());
                    }
                    else
                    {
                        cutterModel = (CutterType)Convert.ToInt32(global.leftParameter.dt.Rows[0][13].ToString());
                        angle = Convert.ToInt32(global.leftParameter.dt.Rows[0][12].ToString());
                    }
                    if (cutterModel == CutterType.Saw)
                    {
                        Rb_2Saw.IsChecked = true;
                        Cb_AngleSelect.Visibility = Visibility.Visible;
                        Btn_Angle.Visibility = Visibility.Visible;
                        Rb_Path2.Visibility = Visibility.Hidden;
                        Rb_Path3.Visibility = Visibility.Hidden;
                        Rb_Path4.Visibility = Visibility.Hidden;
                        Rb_Path5.Visibility = Visibility.Hidden;
                        Rb_Path6.Visibility = Visibility.Hidden;
                        Cb_Again.Visibility = Visibility.Hidden;
                        Cb_Return.Visibility = Visibility.Hidden;
                        global.cutterType = CutterType.Saw;
                        if (angle == 0)
                        {
                            Cb_AngleSelect.SelectedIndex = 0;
                        }
                        else
                        {
                            Cb_AngleSelect.SelectedIndex = 1;
                        }
                    }

                    Common.Common.WriteMessage(true, ThisFile, "Btn_Program6_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("程式左平台修正：按下"));
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    CutterType cutterModel = CutterType.Milling;
                    int angle = 0;
                    if (global.rightParameter.Workpiece > 1)
                    {
                        cutterModel = (CutterType)Convert.ToInt32(global.rightParameter.dt.Rows[1][13].ToString());
                        angle = Convert.ToInt32(global.rightParameter.dt.Rows[1][12].ToString());
                    }
                    else
                    {
                        cutterModel = (CutterType)Convert.ToInt32(global.rightParameter.dt.Rows[0][13].ToString());
                        angle = Convert.ToInt32(global.rightParameter.dt.Rows[0][12].ToString());
                    }
                    if (cutterModel == CutterType.Saw)
                    {
                        Rb_2Saw.IsChecked = true;
                        Cb_AngleSelect.Visibility = Visibility.Visible;
                        Btn_Angle.Visibility = Visibility.Visible;
                        Rb_Path2.Visibility = Visibility.Hidden;
                        Rb_Path3.Visibility = Visibility.Hidden;
                        Rb_Path4.Visibility = Visibility.Hidden;
                        Rb_Path5.Visibility = Visibility.Hidden;
                        Rb_Path6.Visibility = Visibility.Hidden;
                        Cb_Again.Visibility = Visibility.Hidden;
                        Cb_Return.Visibility = Visibility.Hidden;
                        global.cutterType = CutterType.Saw;
                        if (angle == 0)
                        {
                            Cb_AngleSelect.SelectedIndex = 0;
                        }
                        else
                        {
                            Cb_AngleSelect.SelectedIndex = 1;
                        }
                    }

                    Common.Common.WriteMessage(true, ThisFile, "Btn_Program6_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("程式右平台修正：按下"));
                }

                if (global.cutterType == CutterType.Saw)
                  {
                    Rb_1Mill.IsChecked = false;
                    Rb_2Saw.IsChecked = true;
                }
                else
                {
                    Rb_1Mill.IsChecked = true;
                    Rb_2Saw.IsChecked = false;
                }





                Thread updatePathThread = new Thread(UpdatePathThreadFun);
                updatePathThread.IsBackground = true;
                updatePathThread.Start();
            }
            else
            {
                status6 = 1;
                Btn_Program6.Style = FindResource("ButtonStyle24") as Style;
                USTEP = 200;
                uRun = false;
                Update = false;
                Cb_MarkGroupSelect.IsEnabled = true;
                Btn_Program1.IsEnabled = true;
                Btn_Program2.IsEnabled = true;
                Btn_Program3.IsEnabled = true;
                Btn_Program4.IsEnabled = true;
                Btn_Program5.IsEnabled = true;
                Btn_Program6.IsEnabled = true;
                Btn_Program7.IsEnabled = true;
                Cb_EnableScan.IsEnabled = true;
                Cb_EnableTrackScan.IsEnabled = true;
                Cb_PlungeCutCheck_Copy1.IsEnabled = true;
                Btn_CopySectionData.IsEnabled = true;
                Cb_EnableAltimetry.IsEnabled = true;
                Bt_Scan.IsEnabled = (bool)Cb_EnableScan.IsChecked || (bool)Cb_EnableTrackScan.IsChecked;
                Bt_EditAltimetryPos.IsEnabled = (bool)Cb_EnableAltimetry.IsChecked;
                Bt_ScanWindow.IsEnabled = true;
            }
        }
        /// <summary>
        /// 修正
        /// </summary>
        private void UpdatePathThreadFun()
        {
            int nAxis = 0;
            bool runstate = false;
            float curpos = 0;
            float curpos1 = 0;
            string msg = "";
            PathIndex = 0;
            PointF curPointF = new PointF();
            uRun = true;
            USTEP = 0;
            err = 0;
            if (global.CurrPlat.PlatName == global.LPlat.PlatName)
            {
                global.leftParameter.BaseMarkPoint1[MSINDEX] = global.leftParameter.CurMarkPoint1;
                global.leftParameter.BaseMarkPoint2[MSINDEX] = global.leftParameter.CurMarkPoint2;
            }
            else if (global.CurrPlat.PlatName == global.RPlat.PlatName)
            {
                global.rightParameter.BaseMarkPoint1[MSINDEX] = global.rightParameter.CurMarkPoint1;
                global.rightParameter.BaseMarkPoint2[MSINDEX] = global.rightParameter.CurMarkPoint2;
            }

            while (uRun)
            {
                try
                {
                    switch (USTEP)
                    {
                        case 0:
                            MoveToCameraFocalDistance(true);
                            USTEP = 1;
                            break;
                        case 1:
                            nAxis = global.CurrCut.AxisZ;
                            runstate = false;
                            curpos = 0;
                            global.motion.IsStop(nAxis, ref runstate, ref err);
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            if (runstate)
                            {
                                float dst = 0;
                                if (global.CurrPlat.PlatName == 1)
                                    dst = global.leftParameter.CameraFocalDistance;
                                else if (global.CurrPlat.PlatName == 2)
                                    dst = global.rightParameter.CameraFocalDistance;
                                if (curpos > dst - 0.1 && curpos < dst + 0.1)
                                {
                                    USTEP = 2;
                                }
                                else
                                {
                                    msg = Lang.T("Z轴没有移动到焦点位置！");
                                    USTEP = 100;
                                }
                            }
                            break;
                        case 2:
                            try
                            {
                                if (global.CurrPlat.PlatName == 1)
                                {
                                    if (PathIndex >= global.leftParameter.dt.Rows.Count)
                                    {
                                        PathIndex = 0;
                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("当前为左档案路径最后一刀，请注意!"), MessageButton.Yes, MessageLevel.Error);
                                    }

                                    CutterType cutterModel = (CutterType)Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][13].ToString());

                                    this.Dispatcher.BeginInvoke(new Action(() =>
                                    {
                                        if (cutterModel == CutterType.Saw)
                                        {
                                            Rb_1Mill.IsChecked = false;
                                            Rb_2Saw.IsChecked = true;
                                        }
                                        else
                                        {
                                            Rb_1Mill.IsChecked = true;
                                            Rb_2Saw.IsChecked = false;
                                        }
                                    }));

                                    if (global.motion.Handle != (IntPtr)0)
                                    {
                                        int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                        PointF pointF = new PointF();
                                        pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][3].ToString());
                                        pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][4].ToString());
                                        curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                        float[] poslist = { curPointF.X, curPointF.Y };

                                        global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                    }
                                    else
                                    {
                                        msg = Lang.T("控制器链接失败，请检测IP地址!");
                                        USTEP = 100;
                                        break;
                                    }
                                }
                                else if (global.CurrPlat.PlatName == 2)
                                {
                                    if (PathIndex >= global.rightParameter.dt.Rows.Count)
                                    {
                                        PathIndex = 0;
                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("当前为右档案路径最后一刀，请注意!"), MessageButton.Yes, MessageLevel.Error);
                                    }

                                    CutterType cutterModel = (CutterType)Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][13].ToString());

                                    this.Dispatcher.BeginInvoke(new Action(() =>
                                    {
                                        if (cutterModel == CutterType.Saw)
                                        {
                                            Rb_1Mill.IsChecked = false;
                                            Rb_2Saw.IsChecked = true;
                                        }
                                        else
                                        {
                                            Rb_1Mill.IsChecked = true;
                                            Rb_2Saw.IsChecked = false;
                                        }
                                    }));
                                    if (global.motion.Handle != (IntPtr)0)
                                    {

                                        int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                        PointF pointF = new PointF();
                                        pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][3].ToString());
                                        pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][4].ToString());
                                        curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                        float[] poslist = { curPointF.X, curPointF.Y };

                                        global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                    }
                                    else
                                    {
                                        msg = Lang.T("控制器链接失败，请检测IP地址!");
                                        USTEP = 100;
                                        break;
                                    }
                                }
                                

                            }
                            catch { }

                            USTEP = 3;
                            break;
                        case 3:

                            runstate = false;
                            global.motion.IsStop(global.CurrCut.AxisX, ref runstate, ref err);
                            if (runstate)
                            {
                                float[] curpos2 = new float[2];
                                global.motion.GetPosition(global.CurrCut.AxisX, ref curpos2[0], ref err);
                                if (global.CurrPlat.PlatName == 1)
                                {
                                    global.motion.GetPosition(global.CurrPlat.DevParameter.AxisIndex, ref curpos2[1], ref err);

                                    if (curpos2[0] > curPointF.X - 0.1 &&
                                        curpos2[0] < curPointF.X + 0.1 &&
                                        curpos2[1] > curPointF.Y - 0.1 &&
                                        curpos2[1] < curPointF.Y + 0.1)
                                    {
                                        //bool value = false;
                                        //先旋转R轴
                                        CutterType cutterModel = (CutterType)Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][13].ToString());
                                        if (cutterModel == CutterType.Saw)
                                        {
                                            int angle = Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][12].ToString());
                                            if (angle == 0)
                                            {
                                                MainWindow.cameraPage.SetCursor(true, false);
                                                if (!global.CurrCut.AxisRRotateForUI(false, ref err))
                                                {
                                                    msg = Lang.T("R轴旋转到目标位置失败！");
                                                    USTEP = 100;
                                                    break;
                                                }

                                            }
                                            else
                                            {
                                                MainWindow.cameraPage.SetCursor(true, true);
                                                if (!global.CurrCut.AxisRRotateForUI(true, ref err))
                                                {
                                                    msg = Lang.T("R轴旋转到目标位置失败！");
                                                    USTEP = 100;
                                                    break;
                                                }
                                                //value = true;
                                            }
                                        }
                                        else
                                        {
                                            MainWindow.cameraPage.SetCursor(false, false);
                                        }
                                        
                                        //this.Dispatcher.Invoke(new Action(() =>
                                        //{
                                            MainWindow.mainWindow.RefreshDataGridPos(global.CurrPlat.PlatName, PathIndex, 3);
                                        //}));
                                        USTEP = 4;
                                    }
                                    else
                                    {
                                        msg = Lang.T("XY1轴移动不到位，请尝试复归操作");
                                        USTEP = 100;
                                    }
                                }
                                else if (global.CurrPlat.PlatName == 2)
                                {
                                    global.motion.GetPosition(global.CurrPlat.DevParameter.AxisIndex, ref curpos2[1], ref err);

                                    if (curpos2[0] > curPointF.X - 0.1 &&
                                        curpos2[0] < curPointF.X + 0.1 &&
                                        curpos2[1] > curPointF.Y - 0.1 &&
                                        curpos2[1] < curPointF.Y + 0.1)
                                    {
                                        //bool value = false;
                                        //先旋转R轴
                                        CutterType cutterModel = (CutterType)Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][13].ToString());
                                        if (cutterModel == CutterType.Saw)
                                        {
                                            int angle = Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][12].ToString());
                                            if (angle == 0)
                                            {
                                                MainWindow.cameraPage.SetCursor(true, false);
                                                if (!global.CurrCut.AxisRRotateForUI(false, ref err))
                                                {
                                                    msg = Lang.T("R轴旋转到目标位置失败！");
                                                    USTEP = 100;
                                                    break;
                                                }

                                            }
                                            else
                                            {
                                                MainWindow.cameraPage.SetCursor(true, true);
                                                if (!global.CurrCut.AxisRRotateForUI(true, ref err))
                                                {
                                                    msg = Lang.T("R轴旋转到目标位置失败！");
                                                    USTEP = 100;
                                                    break;
                                                }
                                                //value = true;
                                            }
                                        }
                                        else
                                        {
                                            MainWindow.cameraPage.SetCursor(false, false);
                                        }

                                        //this.Dispatcher.Invoke(new Action(() =>
                                        //{
                                            MainWindow.mainWindow.RefreshDataGridPos(global.CurrPlat.PlatName, PathIndex, 3);
                                        //}));

                                        USTEP = 4;
                                    }
                                    else
                                    {
                                        msg = Lang.T("XY2轴移动不到位，请尝试复归操作");
                                        USTEP = 100;
                                    }
                                }
                            }
                            break;
                        case 4:
                            float curpos0 = 0;

                            if (global.leftParameter.KeySt == 1)
                            {
                                global.leftParameter.KeySt = -1;
                                nAxis = global.CurrCut.AxisX;

                                global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->左档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行第一点X:") + global.leftParameter.dt.Rows[PathIndex][3] +
                                    Lang.T("变更为 X:") + (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X));
                                global.leftParameter.dt.Rows[PathIndex][3] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                nAxis = global.CurrPlat.DevParameter.AxisIndex;

                                global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->左档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行第一点Y:") + global.leftParameter.dt.Rows[PathIndex][4] +
                                    Lang.T("变更为 Y:") + (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y));
                                global.leftParameter.dt.Rows[PathIndex][4] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                Dispatcher.Invoke(new Action(() =>
                                {
                                    RefreshDataGridFun();
                                }));
                                USTEP = 5;
                            }
                            else if (global.rightParameter.KeySt == 1)
                            {
                                global.rightParameter.KeySt = -1;
                                nAxis = global.CurrCut.AxisX;

                                global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->右档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行第一点X:") + global.rightParameter.dt.Rows[PathIndex][3] +
                                    Lang.T("变更为 X:") + (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X));
                                global.rightParameter.dt.Rows[PathIndex][3] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                nAxis = global.CurrPlat.DevParameter.AxisIndex;

                                global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->右档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行第一点Y:") + global.rightParameter.dt.Rows[PathIndex][4] +
                                    Lang.T("变更为 Y:") + (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y));
                                global.rightParameter.dt.Rows[PathIndex][4] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                Dispatcher.Invoke(new Action(() =>
                                {
                                    RefreshDataGridFun();
                                }));
                                USTEP = 5;
                            }
                            break;
                        case 5:
                            try
                            {
                                if (global.CurrPlat.PlatName == 1)
                                {
                                    switch (Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][11].ToString()))
                                    {
                                        case 1:
                                        case 31:
                                        case 61:
                                            if (global.motion.Handle != (IntPtr)0)
                                            {
                                                int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                                PointF pointF = new PointF();
                                                pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][7].ToString());
                                                pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][8].ToString());
                                                curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                float[] poslist = { curPointF.X, curPointF.Y };
                                                global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                            }
                                            else
                                            {
                                                msg = Lang.T("控制器链接失败，请检测IP地址!");
                                                USTEP = 100;
                                                break;
                                            }
                                            USTEP = 6;
                                            break;
                                        case 2:
                                            PathIndex++;
                                            USTEP = 2;
                                            break;
                                        case 4:
                                        case 5:
                                            if (global.motion.Handle != (IntPtr)0)
                                            {
                                                int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                                PointF pointF = new PointF();
                                                //pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][5].ToString());
                                                //pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][6].ToString());
                                                //curPointF.X = global.leftParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                                //curPointF.Y = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                                //float[] poslist = { curPointF.X, curPointF.Y };

                                                pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][5].ToString());
                                                pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][6].ToString());
                                                curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                float[] poslist = { curPointF.X, curPointF.Y };
                                                global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                            }
                                            else
                                            {
                                                //MessageBox.Show(System.Windows.Application.Current.Resources["CONTROLLER_CONNECT_FAIL"] as string, System.Windows.Application.Current.Resources["WARNING"] as string);
                                                msg = Lang.T("控制器链接失败，请检测IP地址!");
                                                USTEP = 100;
                                                break;
                                            }
                                            USTEP = 6;
                                            break;
                                    }
                                }
                                else if (global.CurrPlat.PlatName == 2)
                                {
                                    switch (Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][11].ToString()))
                                    {
                                        case 1:
                                        case 31:
                                        case 61:
                                            if (global.motion.Handle != (IntPtr)0)
                                            {
                                                int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                                PointF pointF = new PointF();
                                                //pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][7].ToString());
                                                //pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][8].ToString());
                                                //curPointF.X = global.rightParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                                //curPointF.Y = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                                //float[] poslist = { curPointF.X, curPointF.Y };

                                                pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][7].ToString());
                                                pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][8].ToString());
                                                curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                float[] poslist = { curPointF.X, curPointF.Y };
                                                global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                            }
                                            else
                                            {

                                                msg = Lang.T("控制器链接失败，请检测IP地址!");
                                                USTEP = 100;
                                                break;
                                            }

                                            USTEP = 6;
                                            break;
                                        case 2:
                                            PathIndex++;

                                            USTEP = 2;
                                            break;
                                        case 4:
                                        case 5:
                                            if (global.motion.Handle != (IntPtr)0)
                                            {

                                                int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                                PointF pointF = new PointF();
                                                //pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][5].ToString());
                                                //pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][6].ToString());
                                                //curPointF.X = global.rightParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                                //curPointF.Y = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                                //float[] poslist = { curPointF.X, curPointF.Y };

                                                pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][5].ToString());
                                                pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][6].ToString());
                                                curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                float[] poslist = { curPointF.X, curPointF.Y };
                                                global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                            }
                                            else
                                            {

                                                msg = Lang.T("控制器链接失败，请检测IP地址!");
                                                USTEP = 100;
                                                break;
                                            }
                                            USTEP = 6;
                                            break;
                                    }
                                }
                            }
                            catch { }

                            break;
                        case 6:
                            runstate = false;
                            global.motion.IsStop(global.CurrCut.AxisX, ref runstate, ref err);

                            if (runstate)
                            {
                                float[] curpos2 = new float[2];

                                global.motion.GetPosition(global.CurrCut.AxisX, ref curpos2[0], ref err);
                                if (global.CurrPlat.PlatName == 1)
                                {
                                    global.motion.GetPosition(global.CurrPlat.DevParameter.AxisIndex, ref curpos2[1], ref err);

                                    if (curpos2[0] > curPointF.X - 0.1 &&
                                        curpos2[0] < curPointF.X + 0.1 &&
                                        curpos2[1] > curPointF.Y - 0.1 &&
                                        curpos2[1] < curPointF.Y + 0.1)
                                    {
                                        switch (Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][11].ToString()))
                                        {
                                            case 1:
                                            case 31:
                                            case 61:
                                                //Dispatcher.Invoke(new Action(() =>
                                                //{
                                                    MainWindow.mainWindow.RefreshDataGridPos(global.CurrPlat.PlatName, PathIndex, 7);
                                                //}));
                                                USTEP = 7;
                                                break;
                                            case 4:
                                            case 5:
                                                //Dispatcher.Invoke(new Action(() =>
                                                //{
                                                    MainWindow.mainWindow.RefreshDataGridPos(global.CurrPlat.PlatName, PathIndex, 5);
                                                //}));
                                                USTEP = 7;
                                                break;
                                        }

                                    }
                                    else
                                    {
                                        msg = Lang.T("轴移动不到位，请尝试复归操作");
                                        USTEP = 100;
                                    }
                                }
                                else if (global.CurrPlat.PlatName == 2)
                                {
                                    global.motion.GetPosition(global.CurrPlat.DevParameter.AxisIndex, ref curpos2[1], ref err);

                                    if (curpos2[0] > curPointF.X - 0.1 &&
                                        curpos2[0] < curPointF.X + 0.1 &&
                                        curpos2[1] > curPointF.Y - 0.1 &&
                                        curpos2[1] < curPointF.Y + 0.1)
                                    {
                                        switch (Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][11].ToString()))
                                        {
                                            case 1:
                                            case 31:
                                            case 61:
                                                //Dispatcher.Invoke(new Action(() =>
                                                //{
                                                    MainWindow.mainWindow.RefreshDataGridPos(global.CurrPlat.PlatName, PathIndex, 7);
                                                //}));
                                                USTEP = 7;
                                                break;
                                            case 4:
                                            case 5:
                                                //Dispatcher.Invoke(new Action(() =>
                                                //{
                                                    MainWindow.mainWindow.RefreshDataGridPos(global.CurrPlat.PlatName, PathIndex, 5);
                                                //}));
                                                USTEP = 7;
                                                break;
                                        }

                                    }
                                    else
                                    {
                                        msg = Lang.T("轴移动不到位，请尝试复归操作");
                                        USTEP = 100;
                                    }
                                }
                            }
                            break;
                        case 7:
                            curpos0 = 0;
                            curpos1 = 0;
                            if (global.leftParameter.KeySt == 1)
                            {
                                global.leftParameter.KeySt = -1;
                                switch (Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][11].ToString()))
                                {
                                    case 1:
                                        PointF pointF = new PointF();
                                        nAxis = global.CurrCut.AxisX;
                                        global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行终止点X:") + global.leftParameter.dt.Rows[PathIndex][7] +
                                            Lang.T("变更为 X:") + (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X));
                                        pointF.X = curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X;


                                        nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                        global.motion.GetPosition(nAxis, ref curpos1, ref err);
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行终止点Y:") + global.leftParameter.dt.Rows[PathIndex][8] +
                                            Lang.T("变更为 Y:") + (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y));
                                        pointF.Y = curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y;

                                        int angle = 0;
                                        CutterType cutterModel = (CutterType)Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][13].ToString());
                                        angle = Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][12].ToString());
                                        if (cutterModel == CutterType.Saw)
                                        {
                                            //判断坐标制作方向是否准确
                                            if (angle == 90)
                                            {
                                                //判断切割方向
                                                if (global.systemParameter.CuttingDirection)
                                                {
                                                    float y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][4]);
                                                    if (global.systemParameter.BottomToTop && (y < pointF.Y))
                                                    {

                                                        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                                        this.Focusable = true;
                                                        continue;
                                                    }

                                                    if (global.systemParameter.TopToBottom && (y > pointF.Y))
                                                    {

                                                        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                                        this.Focusable = true;
                                                        continue;
                                                    }
                                                }

                                                float x = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][3]);
                                                if (Math.Abs(x - pointF.X) > 2)
                                                {

                                                    //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点X轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.Warn);
                                                    this.Focusable = true;
                                                    continue;
                                                }

                                            }
                                            else
                                            {
                                                //判断切割方向
                                                if (global.systemParameter.CuttingDirection)
                                                {
                                                    float x = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][3]);

                                                    if (global.systemParameter.LeftToRight && (x > pointF.X))
                                                    {
                                                        //删除当前错误记录

                                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                                        this.Focusable = true;
                                                        continue;
                                                    }

                                                    if (global.systemParameter.RightToLeft && (x < pointF.X))
                                                    {
                                                        //删除当前错误记录

                                                        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                                        this.Focusable = true;
                                                        continue;
                                                    }
                                                }

                                                float Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][4]);
                                                if (Math.Abs(Y - pointF.Y) > 2)
                                                {

                                                    //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点Y轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.Warn);
                                                    this.Focusable = true;
                                                    continue;
                                                }

                                            }


                                        }

                                        global.leftParameter.dt.Rows[PathIndex][7] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                        global.leftParameter.dt.Rows[PathIndex][8] = (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                        Dispatcher.Invoke(new Action(() =>
                                        {
                                            RefreshDataGridFun();
                                        }));
                                        PathIndex++;
                                        USTEP = 2;
                                        break;
                                    case 31:
                                    case 61:
                                        nAxis = global.CurrCut.AxisX;

                                        global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行终止点X:") + global.leftParameter.dt.Rows[PathIndex][7] +
                                         Lang.T("变更为 X:") + (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X));
                                        global.leftParameter.dt.Rows[PathIndex][7] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                        nAxis = global.CurrPlat.DevParameter.AxisIndex;

                                        global.motion.GetPosition(nAxis, ref curpos1, ref err);
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行终止点Y:") + global.leftParameter.dt.Rows[PathIndex][8] +
                                          Lang.T("变更为 Y:") + (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y));
                                        global.leftParameter.dt.Rows[PathIndex][8] = (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");

                                        PathIndex++;
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行第一点X:") + global.leftParameter.dt.Rows[PathIndex][3] +
                                          Lang.T("变更为 X:") + (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X));
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行第一点Y:") + global.leftParameter.dt.Rows[PathIndex][4] +
                                          Lang.T("变更为 Y:") + (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y));
                                        global.leftParameter.dt.Rows[PathIndex][3] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                        global.leftParameter.dt.Rows[PathIndex][4] = (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                        Dispatcher.Invoke(new Action(() =>
                                        {
                                            RefreshDataGridFun();
                                        }));
                                        USTEP = 8;
                                        break;
                                    case 4:
                                    case 5:
                                        nAxis = global.CurrCut.AxisX;

                                        global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行第二点X:") + global.leftParameter.dt.Rows[PathIndex][5] +
                                         Lang.T("变更为 X:") + (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X));
                                        global.leftParameter.dt.Rows[PathIndex][5] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                        nAxis = global.CurrPlat.DevParameter.AxisIndex;

                                        global.motion.GetPosition(nAxis, ref curpos1, ref err);
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行第二点Y:") + global.leftParameter.dt.Rows[PathIndex][6] +
                                          Lang.T("变更为 Y:") + (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y));
                                        global.leftParameter.dt.Rows[PathIndex][6] = (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                        Dispatcher.Invoke(new Action(() =>
                                        {
                                            RefreshDataGridFun();
                                        }));
                                        USTEP = 8;
                                        break;
                                }
                            }
                            else if (global.rightParameter.KeySt == 1)
                            {
                                global.rightParameter.KeySt = -1;
                                switch (Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][11].ToString()))
                                {
                                    case 1:
                                        nAxis = global.CurrCut.AxisX;
                                        PointF pointF = new PointF();

                                        global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行终止点X:") + global.rightParameter.dt.Rows[PathIndex][7] +
                                        Lang.T("变更为 X:") + (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X));
                                        pointF.X = curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X;

                                        nAxis = global.CurrPlat.DevParameter.AxisIndex;

                                        global.motion.GetPosition(nAxis, ref curpos1, ref err);
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行终止点Y:") + global.rightParameter.dt.Rows[PathIndex][8] +
                                        Lang.T("变更为 Y:") + (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y));
                                        pointF.Y = curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y;

                                        //当前位置添加
                                        int angle = 0;
                                        CutterType cutterModel = (CutterType)Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][13].ToString());
                                        angle = Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][12].ToString());
                                        if (cutterModel == CutterType.Saw)
                                        {
                                            //判断坐标制作方向是否准确
                                            if (angle == 90)
                                            {
                                                if (global.systemParameter.CuttingDirection)
                                                {
                                                    float y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][4]);
                                                    if (global.systemParameter.BottomToTop && (y < pointF.Y))
                                                    {
                                                        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                                        continue;
                                                    }

                                                    if (global.systemParameter.TopToBottom && (y > pointF.Y))
                                                    {
                                                        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                                        continue;
                                                    }
                                                }

                                                float x = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][3]);
                                                if (Math.Abs(x - pointF.X) > 2)
                                                {
                                                    //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点X轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.Warn);
                                                    continue;
                                                }
                                            }
                                            else
                                            {
                                                if (global.systemParameter.CuttingDirection)
                                                {
                                                    float x = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][3]);
                                                    if (global.systemParameter.LeftToRight && (x > pointF.X))
                                                    {
                                                        //删除当前错误记录
                                                        MessageBox.Show(Lang.T("档案制作有误，切割方向不对请确认！"));
                                                        continue;
                                                    }

                                                    if (global.systemParameter.RightToLeft && (x < pointF.X))
                                                    {
                                                        //删除当前错误记录
                                                        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                                        continue;
                                                    }
                                                }

                                                float Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][4]);
                                                if (Math.Abs(Y - pointF.Y) > 2)
                                                {

                                                    //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点Y轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.Warn);
                                                    continue;
                                                }
                                            }
                                        }

                                        global.rightParameter.dt.Rows[PathIndex][7] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                        global.rightParameter.dt.Rows[PathIndex][8] = (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");



                                        Dispatcher.Invoke(new Action(() =>
                                        {
                                            RefreshDataGridFun();
                                        }));
                                        PathIndex++;
                                        USTEP = 2;
                                        break;
                                    case 31:
                                    case 61:
                                        nAxis = global.CurrCut.AxisX;

                                        global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行终止点X:") + global.rightParameter.dt.Rows[PathIndex][7] +
                                         Lang.T("变更为 X:") + (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X));
                                        global.rightParameter.dt.Rows[PathIndex][7] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                        nAxis = global.CurrPlat.DevParameter.AxisIndex;

                                        global.motion.GetPosition(nAxis, ref curpos1, ref err);
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行终止点Y:") + global.rightParameter.dt.Rows[PathIndex][8] +
                                        Lang.T("变更为 Y:") + (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y));
                                        global.rightParameter.dt.Rows[PathIndex][8] = (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");

                                        PathIndex++;
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行第一点X:") + global.rightParameter.dt.Rows[PathIndex][3] +
                                        Lang.T("变更为 X:") + (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X));
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行第一点Y:") + global.rightParameter.dt.Rows[PathIndex][4] +
                                        Lang.T("变更为 Y:") + (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y));
                                        global.rightParameter.dt.Rows[PathIndex][3] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                        global.rightParameter.dt.Rows[PathIndex][4] = (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                        Dispatcher.Invoke(new Action(() =>
                                        {
                                            RefreshDataGridFun();
                                        }));
                                        USTEP = 8;
                                        break;
                                    case 4:
                                    case 5:
                                        nAxis = global.CurrCut.AxisX;

                                        global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行第二点X:") + global.rightParameter.dt.Rows[PathIndex][5] +
                                        Lang.T("变更为 X:") + (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X));
                                        global.rightParameter.dt.Rows[PathIndex][5] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                        nAxis = global.CurrPlat.DevParameter.AxisIndex;

                                        global.motion.GetPosition(nAxis, ref curpos1, ref err);
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行第二点Y:") + global.rightParameter.dt.Rows[PathIndex][6] +
                                          Lang.T("变更为 Y:") + (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y));
                                        global.rightParameter.dt.Rows[PathIndex][6] = (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                        Dispatcher.Invoke(new Action(() =>
                                        {
                                            RefreshDataGridFun();
                                        }));
                                        USTEP = 8;
                                        break;
                                }
                            }
                            break;
                        case 8:
                            try
                            {
                                if (global.CurrPlat.PlatName == 1)
                                {
                                    switch (Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][11].ToString()))
                                    {
                                        case 32:
                                        case 62:
                                        case 4:
                                        case 5:
                                            if (global.motion.Handle != (IntPtr)0)
                                            {
                                                int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                                PointF pointF = new PointF();
                                                //pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][7].ToString());
                                                //pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][8].ToString());
                                                //curPointF.X = global.leftParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                                //curPointF.Y = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                                //float[] poslist = { curPointF.X, curPointF.Y };

                                                pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][7].ToString());
                                                pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][8].ToString());
                                                curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                float[] poslist = { curPointF.X, curPointF.Y };
                                                global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                            }
                                            else
                                            {

                                                msg = Lang.T("控制器链接失败，请检测IP地址!");
                                                USTEP = 100;
                                                break;
                                            }
                                            USTEP = 9;
                                            break;
                                    }
                                }
                                else if (global.CurrPlat.PlatName == 2)
                                {
                                    switch (Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][11].ToString()))
                                    {
                                        case 32:
                                        case 62:
                                        case 4:
                                        case 5:
                                            if (global.motion.Handle != (IntPtr)0)
                                            {
                                                int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                                PointF pointF = new PointF();
                                                //pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][7].ToString());
                                                //pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][8].ToString());
                                                //curPointF.X = global.rightParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                                //curPointF.Y = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                                //float[] poslist = { curPointF.X, curPointF.Y };

                                                pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][7].ToString());
                                                pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][8].ToString());
                                                curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                float[] poslist = { curPointF.X, curPointF.Y };
                                                global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                            }
                                            else
                                            {

                                                msg = Lang.T("控制器链接失败，请检测IP地址!");
                                                USTEP = 100;
                                                break;
                                            }
                                            USTEP = 9;
                                            break;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {

                                Common.Common.WriteMessage(false, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_SYSTEM_UpdatePath_FAIL, Lang.T("操作:") + Lang.T("UpdatePathThreadFun异常") + ex);

                            }
                            break;
                        case 9:
                            runstate = false;
                            global.motion.IsStop(global.CurrCut.AxisX, ref runstate, ref err);

                            if (runstate)
                            {
                                float[] curpos2 = new float[2];
                                global.motion.GetPosition(global.CurrCut.AxisX, ref curpos2[0], ref err);

                                if (global.CurrPlat.PlatName == 1)
                                {
                                    global.motion.GetPosition(global.CurrPlat.DevParameter.AxisIndex, ref curpos2[1], ref err);

                                    if (curpos2[0] > curPointF.X - 0.1 &&
                                        curpos2[0] < curPointF.X + 0.1 &&
                                        curpos2[1] > curPointF.Y - 0.1 &&
                                        curpos2[1] < curPointF.Y + 0.1)
                                    {
                                        switch (Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][11].ToString()))
                                        {
                                            case 32:
                                            case 62:
                                            case 4:
                                            case 5:
                                                //Dispatcher.Invoke(new Action(() =>
                                                //{
                                                    MainWindow.mainWindow.RefreshDataGridPos(global.CurrPlat.PlatName, PathIndex, 7);
                                                //}));
                                                USTEP = 10;
                                                break;
                                        }

                                    }
                                    else
                                    {
                                        msg = Lang.T("轴移动不到位，请尝试复归操作");
                                        USTEP = 100;
                                    }
                                }
                                else if (global.CurrPlat.PlatName == 2)
                                {
                                    global.motion.GetPosition(global.CurrPlat.DevParameter.AxisIndex, ref curpos2[1], ref err);
                                    if (curpos2[0] > curPointF.X - 0.1 &&
                                        curpos2[0] < curPointF.X + 0.1 &&
                                        curpos2[1] > curPointF.Y - 0.1 &&
                                        curpos2[1] < curPointF.Y + 0.1)
                                    {
                                        switch (Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][11].ToString()))
                                        {
                                            case 32:
                                            case 62:
                                            case 4:
                                            case 5:
                                                //Dispatcher.Invoke(new Action(() =>
                                                //{
                                                    MainWindow.mainWindow.RefreshDataGridPos(global.CurrPlat.PlatName, PathIndex, 7);
                                                //}));
                                                USTEP = 10;
                                                break;
                                        }

                                    }
                                    else
                                    {
                                        msg = Lang.T("轴移动不到位，请尝试复归操作");
                                        USTEP = 100;
                                    }
                                }
                            }
                            break;
                        case 10:
                            curpos0 = 0;
                            curpos1 = 0;
                            if (global.leftParameter.KeySt == 1)
                            {
                                global.leftParameter.KeySt = -1;
                                switch (Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][11].ToString()))
                                {
                                    case 32:
                                    case 4:
                                    case 5:
                                        nAxis = global.CurrCut.AxisX;

                                        global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行终止点X:") + global.leftParameter.dt.Rows[PathIndex][7] +
                                         Lang.T("变更为 X:") + (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X));
                                        global.leftParameter.dt.Rows[PathIndex][7] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                        nAxis = global.CurrPlat.DevParameter.AxisIndex;

                                        global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行终止点Y:") + global.leftParameter.dt.Rows[PathIndex][8] +
                                          Lang.T("变更为 Y:") + (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y));
                                        global.leftParameter.dt.Rows[PathIndex][8] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                        Dispatcher.Invoke(new Action(() =>
                                        {
                                            RefreshDataGridFun();
                                        }));
                                        PathIndex++;
                                        USTEP = 2;
                                        break;
                                    case 62:
                                        nAxis = global.CurrCut.AxisX;

                                        global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行终止点X:") + global.leftParameter.dt.Rows[PathIndex][7] +
                                         Lang.T("变更为 X:") + (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X));
                                        global.leftParameter.dt.Rows[PathIndex][7] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                        nAxis = global.CurrPlat.DevParameter.AxisIndex;

                                        global.motion.GetPosition(nAxis, ref curpos1, ref err);
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行终止点Y:") + global.leftParameter.dt.Rows[PathIndex][8] +
                                          Lang.T("变更为 Y:") + (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y));
                                        global.leftParameter.dt.Rows[PathIndex][8] = (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");

                                        PathIndex++;
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行第一点X:") + global.leftParameter.dt.Rows[PathIndex][3] +
                                         Lang.T("变更为 X:") + (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X));

                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行第一点Y:") + global.leftParameter.dt.Rows[PathIndex][4] +
                                        Lang.T("变更为 Y:") + (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y));
                                        global.leftParameter.dt.Rows[PathIndex][3] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                        global.leftParameter.dt.Rows[PathIndex][4] = (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                        Dispatcher.Invoke(new Action(() =>
                                        {
                                            RefreshDataGridFun();
                                        }));
                                        USTEP = 11;
                                        break;
                                }
                            }
                            else if (global.rightParameter.KeySt == 1)
                            {
                                global.rightParameter.KeySt = -1;
                                switch (Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][11].ToString()))
                                {
                                    case 32:
                                    case 4:
                                    case 5:
                                        nAxis = global.CurrCut.AxisX;

                                        global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行终止点X:") + global.rightParameter.dt.Rows[PathIndex][7] +
                                    Lang.T("变更为 X:") + (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X));
                                        global.rightParameter.dt.Rows[PathIndex][7] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                        nAxis = global.CurrPlat.DevParameter.AxisIndex;

                                        global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行终止点Y:") + global.rightParameter.dt.Rows[PathIndex][8] +
                                       Lang.T("变更为 Y:") + (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y));
                                        global.rightParameter.dt.Rows[PathIndex][8] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                        Dispatcher.Invoke(new Action(() =>
                                        {
                                            RefreshDataGridFun();
                                        }));
                                        PathIndex++;
                                        USTEP = 2;
                                        break;
                                    case 62:
                                        nAxis = global.CurrCut.AxisX;

                                        global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行终止点X:") + global.rightParameter.dt.Rows[PathIndex][7] +
                                        Lang.T("变更为 X:") + (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X));
                                        global.rightParameter.dt.Rows[PathIndex][7] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                        nAxis = global.CurrPlat.DevParameter.AxisIndex;

                                        global.motion.GetPosition(nAxis, ref curpos1, ref err);
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行终止点Y:") + global.rightParameter.dt.Rows[PathIndex][8] +
                                        Lang.T("变更为 Y:") + (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y));
                                        global.rightParameter.dt.Rows[PathIndex][8] = (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");

                                        PathIndex++;
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行第一点X:") + global.rightParameter.dt.Rows[PathIndex][3] +
                                        Lang.T("变更为 X:") + (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X));
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行第一点Y:") + global.rightParameter.dt.Rows[PathIndex][4] +
                                        Lang.T("变更为 Y:") + (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y));
                                        global.rightParameter.dt.Rows[PathIndex][3] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                        global.rightParameter.dt.Rows[PathIndex][4] = (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                        Dispatcher.Invoke(new Action(() =>
                                        {
                                            RefreshDataGridFun();
                                        }));
                                        USTEP = 11;
                                        break;
                                }
                            }
                            break;
                        case 11:
                            try
                            {
                                if (global.CurrPlat.PlatName == 1)
                                {
                                    switch (Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][11].ToString()))
                                    {
                                        case 63:
                                            if (global.motion.Handle != (IntPtr)0)
                                            {
                                                int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                                PointF pointF = new PointF();
                                                //pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][7].ToString());
                                                //pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][8].ToString());
                                                //curPointF.X = global.leftParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                                //curPointF.Y = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                                //float[] poslist = { curPointF.X, curPointF.Y };

                                                pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][7].ToString());
                                                pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][8].ToString());
                                                curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                float[] poslist = { curPointF.X, curPointF.Y };
                                                global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                            }
                                            else
                                            {
                                                msg = Lang.T("控制器链接失败，请检测IP地址!");
                                                USTEP = 100;
                                                break;
                                            }
                                            USTEP = 12;
                                            break;
                                    }
                                }
                                else if (global.CurrPlat.PlatName == 2)
                                {
                                    switch (Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][11].ToString()))
                                    {
                                        case 63:
                                            if (global.motion.Handle != (IntPtr)0)
                                            {
                                                int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                                PointF pointF = new PointF();
                                                //pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][7].ToString());
                                                //pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][8].ToString());
                                                //curPointF.X = global.rightParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                                //curPointF.Y = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                                //float[] poslist = { curPointF.X, curPointF.Y };

                                                pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][7].ToString());
                                                pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][8].ToString());
                                                curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                float[] poslist = { curPointF.X, curPointF.Y };
                                                global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                            }
                                            else
                                            {

                                                msg = Lang.T("控制器链接失败，请检测IP地址!");
                                                USTEP = 100;
                                                break;
                                            }
                                            USTEP = 12;
                                            break;
                                    }
                                }
                            }
                            catch { }
                            break;
                        case 12:
                            global.motion.IsStop(global.CurrCut.AxisX, ref runstate, ref err);

                            if (runstate)
                            {
                                float[] curpos2 = new float[2];

                                global.motion.GetPosition(global.CurrCut.AxisX, ref curpos2[0], ref err);
                                if (global.CurrPlat.PlatName == 1)
                                {
                                    global.motion.GetPosition(global.CurrPlat.DevParameter.AxisIndex, ref curpos2[1], ref err);

                                    if (curpos2[0] > curPointF.X - 0.1 &&
                                        curpos2[0] < curPointF.X + 0.1 &&
                                        curpos2[1] > curPointF.Y - 0.1 &&
                                        curpos2[1] < curPointF.Y + 0.1)
                                    {
                                        switch (Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][11].ToString()))
                                        {
                                            case 63:
                                                //Dispatcher.Invoke(new Action(() =>
                                                //{
                                                    MainWindow.mainWindow.RefreshDataGridPos(global.CurrPlat.PlatName, PathIndex, 7);
                                                //}));
                                                USTEP = 13;
                                                break;
                                        }

                                    }
                                    else
                                    {
                                        msg = Lang.T("轴移动不到位，请尝试复归操作");
                                        USTEP = 100;
                                    }
                                }
                                else if (global.CurrPlat.PlatName == 2)
                                {
                                    global.motion.GetPosition(global.CurrPlat.DevParameter.AxisIndex, ref curpos2[1], ref err);
                                    if (curpos2[0] > curPointF.X - 0.1 &&
                                        curpos2[0] < curPointF.X + 0.1 &&
                                        curpos2[1] > curPointF.Y - 0.1 &&
                                        curpos2[1] < curPointF.Y + 0.1)
                                    {
                                        switch (Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][11].ToString()))
                                        {
                                            case 63:
                                                //Dispatcher.Invoke(new Action(() =>
                                                //{
                                                    MainWindow.mainWindow.RefreshDataGridPos(global.CurrPlat.PlatName, PathIndex, 7);
                                                //}));
                                                USTEP = 13;
                                                break;
                                        }
                                    }
                                    else
                                    {
                                        msg = Lang.T("轴移动不到位，请尝试复归操作");
                                        USTEP = 100;
                                    }
                                }
                            }
                            break;
                        case 13:
                            curpos0 = 0;

                            if (global.leftParameter.KeySt == 1)
                            {
                                global.leftParameter.KeySt = -1;
                                switch (Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][11].ToString()))
                                {
                                    case 63:
                                        nAxis = global.CurrCut.AxisX;

                                        global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行终止点X:") + global.leftParameter.dt.Rows[PathIndex][7] +
                                       Lang.T("变更为 X:") + (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X));
                                        global.leftParameter.dt.Rows[PathIndex][7] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                        nAxis = global.CurrPlat.DevParameter.AxisIndex;

                                        global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行终止点Y:") + global.leftParameter.dt.Rows[PathIndex][8] +
                                    Lang.T("变更为 Y:") + (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y));
                                        global.leftParameter.dt.Rows[PathIndex][8] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                        Dispatcher.Invoke(new Action(() =>
                                        {
                                            RefreshDataGridFun();
                                        }));
                                        PathIndex++;
                                        USTEP = 2;
                                        break;
                                }
                            }
                            else if (global.rightParameter.KeySt == 1)
                            {
                                global.rightParameter.KeySt = -1;
                                switch (Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][11].ToString()))
                                {
                                    case 63:
                                        nAxis = global.CurrCut.AxisX;

                                        global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行终止点X:") + global.rightParameter.dt.Rows[PathIndex][7] +
                                    Lang.T("变更为 X:") + (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X));
                                        global.rightParameter.dt.Rows[PathIndex][7] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                        nAxis = global.CurrPlat.DevParameter.AxisIndex;

                                        global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                        Common.Common.WriteMessage(true, ThisFile, "UpdatePathThreadFun", (int)SystemErr.Err_None, Lang.T("-->档案修正操作:-->") + Lang.T("第") + (PathIndex + 1) + Lang.T("行终止点Y:") + global.rightParameter.dt.Rows[PathIndex][8] +
                                       Lang.T("变更为 Y:") + (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y));
                                        global.rightParameter.dt.Rows[PathIndex][8] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                        Dispatcher.Invoke(new Action(() =>
                                        {
                                            RefreshDataGridFun();
                                        }));
                                        PathIndex++;
                                        USTEP = 2;
                                        break;
                                }
                            }
                            break;
                        case 100:
                            USTEP = 200;
                            uRun = false;
                            //MessageBox.Show(msg, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                            Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);

                            break;
                    }
                }
                catch { }
                Thread.Sleep(30);
            }


            this.Dispatcher.Invoke(new Action(() =>
            {
              
                    Rb_1Mill.IsChecked = true;
                    Rb_2Saw.IsChecked = false;
              
            }));

        }

        int status7 = 1;
        private void Btn_Program7_Click(object sender, RoutedEventArgs e)
        {
            if (!Common.Common.CheckPathData(global.CurrPlat.PlatName))
                return;
            if (status1 == 2)
            {
                //MessageBox.Show(System.Windows.Application.Current.Resources["OP_END_ADD"] as string);
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请结束新增操作"), MessageButton.Yes, MessageLevel.None);
                return;
            }
            Btn_Program7.Focusable = false;
            if (status7 == 1)
            {
                status7 = 2;
                Btn_Program7.Style = FindResource("ButtonStyle27") as Style;
                if (status1 == 2)
                    Btn_Program1_Click(sender, e);
                if (status2 == 2)
                    Btn_Program2_Click(sender, e);
                if (status3 == 2)
                    Btn_Program3_Click(sender, e);
                if (status4 == 2)
                    Btn_Program4_Click(sender, e);
                if (status5 == 2)
                    Btn_Program5_Click(sender, e);
                if (status6 == 2)
                    Btn_Program6_Click(sender, e);

                Btn_Program1.IsEnabled = false;
                Btn_Program2.IsEnabled = false;
                Btn_Program3.IsEnabled = false;
                Btn_Program4.IsEnabled = false;
                Btn_Program5.IsEnabled = false;
                Btn_Program6.IsEnabled = false;
                Bt_Scan.IsEnabled = false;
                Bt_EditAltimetryPos.IsEnabled = false;
                Cb_EnableScan.IsEnabled = false;
                Cb_EnableTrackScan.IsEnabled = false;
                Cb_PlungeCutCheck_Copy1.IsEnabled = false;
                Cb_EnableAltimetry.IsEnabled = false;
                Cb_MarkGroupSelect.IsEnabled = false;
                Bt_ScanWindow.IsEnabled = false;
                Btn_CopySectionData.IsEnabled = false;
                if (global.CurrPlat.PlatName == 1)
                    Common.Common.WriteMessage(true, ThisFile, "Btn_Program7_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("程式左平台偏移：按下"));
                else if (global.CurrPlat.PlatName == 2)
                    Common.Common.WriteMessage(true, ThisFile, "Btn_Program7_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("程式右平台偏移：按下"));


                if (global.CurrPlat.PlatName == 1)
                {
                    Cb_ShiftingAll.IsChecked = global.leftParameter.ShiftingAll;
                    Tb_ShiftingStart.Text = global.leftParameter.ShiftingStart.ToString();
                    Tb_ShiftingEnd.Text = global.leftParameter.ShiftingEnd.ToString();
                    ShiftingAppointStatus = global.leftParameter.ShiftingAppoint;
                    Cb_ShiftingAppoint.IsChecked = global.leftParameter.ShiftingAppoint;
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    Cb_ShiftingAll.IsChecked = global.rightParameter.ShiftingAll;
                    Tb_ShiftingStart.Text = global.rightParameter.ShiftingStart.ToString();
                    Tb_ShiftingEnd.Text = global.rightParameter.ShiftingEnd.ToString();
                    ShiftingAppointStatus = global.rightParameter.ShiftingAppoint;
                    Cb_ShiftingAppoint.IsChecked = global.rightParameter.ShiftingAppoint;
                }
                ShiftingAppointRow.Height = new GridLength(0, GridUnitType.Star);
                ShiftingAppointPathStatus = 1;
                Btn_ShiftingAppointPath.Style = FindResource("ButtonStyle33") as Style;
                ShiftingPopupGrid.Height = 280 * 2.9 / 5.9;

                ShiftingPopup.VerticalOffset = -ShiftingPopupGrid.Height;
                //(this.Width - MainWindow.cameraPage.canvas.Width - ShiftingPopupGrid.Width) / 2;
                ShiftingPopup.HorizontalOffset = 10;
                ShiftingPopup.IsOpen = true;
            }
            else
            {
                status7 = 1;
                ShiftingPopup.IsOpen = false;
                Btn_Program7.Style = FindResource("ButtonStyle26") as Style;
                Btn_Program1.IsEnabled = true;
                Btn_Program2.IsEnabled = true;
                Btn_Program3.IsEnabled = true;
                Btn_Program4.IsEnabled = true;
                Btn_Program5.IsEnabled = true;
                Btn_Program6.IsEnabled = true;
                Btn_Program7.IsEnabled = true;
                Cb_EnableScan.IsEnabled = true;
                Cb_EnableTrackScan.IsEnabled = true;
                Cb_MarkGroupSelect.IsEnabled = true;
                Cb_PlungeCutCheck_Copy1.IsEnabled = true;
                Cb_EnableAltimetry.IsEnabled = true;
                Btn_CopySectionData.IsEnabled = true;
                Bt_Scan.IsEnabled = (bool)Cb_EnableScan.IsChecked || (bool)Cb_EnableTrackScan.IsChecked;
                Bt_EditAltimetryPos.IsEnabled = (bool)Cb_EnableAltimetry.IsChecked;
                Bt_ScanWindow.IsEnabled = true;
            }
        }


        public bool ShiftingAppointStatus;
        public static int ShiftingAppointPathStatus = 1;

        private void Btn_ShiftingOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_ShiftingStart.Text) > Convert.ToInt32(Tb_ShiftingEnd.Text))
                {
                    ShowTip(Lang.T("切割编号与切割区块无法对应，请确认！"));
                    return;
                }
                if (global.CurrPlat.PlatName == 1)
                {
                    global.leftParameter.ShiftingStart = Convert.ToInt32(Tb_ShiftingStart.Text);
                    global.leftParameter.ShiftingEnd = Convert.ToInt32(Tb_ShiftingEnd.Text);
                    global.leftParameter.ShiftingAll = (bool)Cb_ShiftingAll.IsChecked;
                    global.leftParameter.ShiftingAppoint = (bool)Cb_ShiftingAppoint.IsChecked;
                    if (!(bool)Cb_ShiftingAll.IsChecked)
                    {
                        for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                        {
                            if (Convert.ToInt32(global.leftParameter.dt.Rows[i][0]) >= Convert.ToInt32(Tb_ShiftingStart.Text) &&
                                Convert.ToInt32(global.leftParameter.dt.Rows[i][0]) <= Convert.ToInt32(Tb_ShiftingEnd.Text))
                            {
                                if (global.leftParameter.ShiftingAppoint)
                                {
                                    for (int k = i + 1 - Convert.ToInt32(global.leftParameter.sappointDt.Rows[0][0].ToString()); k < global.leftParameter.sappointDt.Rows.Count; k++)
                                    {
                                        if (Convert.ToBoolean(global.leftParameter.sappointDt.Rows[k][2].ToString()))
                                        {
                                            break;
                                        }
                                        else
                                        {
                                            i++;
                                        }
                                    }
                                }
                                switch (Convert.ToInt32(global.leftParameter.dt.Rows[i][11].ToString()))
                                {
                                    case 1:
                                    case 31:
                                    case 61:
                                    case 32:
                                    case 62:
                                    case 63:
                                        global.leftParameter.dt.Rows[i][3] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.leftParameter.dt.Rows[i][4] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        global.leftParameter.dt.Rows[i][7] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][7]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.leftParameter.dt.Rows[i][8] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][8]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        break;
                                    case 2:
                                        global.leftParameter.dt.Rows[i][3] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.leftParameter.dt.Rows[i][4] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        break;
                                    case 4:
                                    case 5:
                                        global.leftParameter.dt.Rows[i][3] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.leftParameter.dt.Rows[i][4] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        global.leftParameter.dt.Rows[i][5] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][5]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.leftParameter.dt.Rows[i][6] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][6]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        global.leftParameter.dt.Rows[i][7] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][7]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.leftParameter.dt.Rows[i][8] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][8]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        break;
                                }
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                        {
                            if (global.leftParameter.ShiftingAppoint)
                            {
                                for (int k = i + 1 - Convert.ToInt32(global.leftParameter.sappointDt.Rows[0][0].ToString()); k < global.leftParameter.sappointDt.Rows.Count; k++)
                                {
                                    if (Convert.ToBoolean(global.leftParameter.sappointDt.Rows[k][2].ToString()))
                                    {
                                        break;
                                    }
                                    else
                                    {
                                        i++;
                                    }
                                }
                            }
                            switch (Convert.ToInt32(global.leftParameter.dt.Rows[i][11].ToString()))
                            {
                                case 1:
                                case 31:
                                case 61:
                                    global.leftParameter.dt.Rows[i][3] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.leftParameter.dt.Rows[i][4] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    global.leftParameter.dt.Rows[i][7] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][7]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.leftParameter.dt.Rows[i][8] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][8]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    break;
                                case 32:
                                case 62:
                                case 63:
                                    global.leftParameter.dt.Rows[i][3] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.leftParameter.dt.Rows[i][4] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    global.leftParameter.dt.Rows[i][7] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][7]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.leftParameter.dt.Rows[i][8] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][8]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    break;
                                case 2:
                                    global.leftParameter.dt.Rows[i][3] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.leftParameter.dt.Rows[i][4] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    break;
                                case 4:
                                case 5:
                                    global.leftParameter.dt.Rows[i][3] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.leftParameter.dt.Rows[i][4] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    global.leftParameter.dt.Rows[i][5] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][5]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.leftParameter.dt.Rows[i][6] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][6]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    global.leftParameter.dt.Rows[i][7] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][7]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.leftParameter.dt.Rows[i][8] = Convert.ToSingle(global.leftParameter.dt.Rows[i][8]) - Convert.ToSingle(Tb_ShiftingY.Text);
                                    break;
                            }
                        }
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    global.rightParameter.ShiftingStart = Convert.ToInt32(Tb_ShiftingStart.Text);
                    global.rightParameter.ShiftingEnd = Convert.ToInt32(Tb_ShiftingEnd.Text);
                    global.rightParameter.ShiftingAll = (bool)Cb_ShiftingAll.IsChecked;
                    global.rightParameter.ShiftingAppoint = (bool)Cb_ShiftingAppoint.IsChecked;
                    if (!(bool)Cb_ShiftingAll.IsChecked)
                    {
                        for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                        {
                            if (Convert.ToInt32(global.rightParameter.dt.Rows[i][0]) >= Convert.ToInt32(Tb_ShiftingStart.Text) &&
                                Convert.ToInt32(global.rightParameter.dt.Rows[i][0]) <= Convert.ToInt32(Tb_ShiftingEnd.Text))
                            {
                                if (global.rightParameter.ShiftingAppoint)
                                {
                                    for (int k = i + 1 - Convert.ToInt32(global.rightParameter.sappointDt.Rows[0][0].ToString()); k < global.rightParameter.sappointDt.Rows.Count; k++)
                                    {
                                        if (Convert.ToBoolean(global.rightParameter.sappointDt.Rows[k][2].ToString()))
                                        {
                                            break;
                                        }
                                        else
                                        {
                                            i++;
                                        }
                                    }
                                }
                                switch (Convert.ToInt32(global.rightParameter.dt.Rows[i][11].ToString()))
                                {
                                    case 1:
                                    case 31:
                                    case 61:
                                        global.rightParameter.dt.Rows[i][3] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.rightParameter.dt.Rows[i][4] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        global.rightParameter.dt.Rows[i][7] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][7]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.rightParameter.dt.Rows[i][8] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][8]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        break;
                                    case 32:
                                    case 62:
                                    case 63:
                                        global.rightParameter.dt.Rows[i][3] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.rightParameter.dt.Rows[i][4] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        global.rightParameter.dt.Rows[i][7] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][7]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.rightParameter.dt.Rows[i][8] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][8]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        break;
                                    case 2:
                                        global.rightParameter.dt.Rows[i][3] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.rightParameter.dt.Rows[i][4] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        break;
                                    case 4:
                                    case 5:
                                        global.rightParameter.dt.Rows[i][3] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.rightParameter.dt.Rows[i][4] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        global.rightParameter.dt.Rows[i][5] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][5]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.rightParameter.dt.Rows[i][6] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][6]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        global.rightParameter.dt.Rows[i][7] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][7]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.rightParameter.dt.Rows[i][8] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][8]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        break;
                                }
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                        {
                            if (global.rightParameter.ShiftingAppoint)
                            {
                                for (int k = i + 1 - Convert.ToInt32(global.rightParameter.sappointDt.Rows[0][0].ToString()); k < global.rightParameter.sappointDt.Rows.Count; k++)
                                {
                                    if (Convert.ToBoolean(global.rightParameter.sappointDt.Rows[k][2].ToString()))
                                    {
                                        break;
                                    }
                                    else
                                    {
                                        i++;
                                    }
                                }
                            }
                            switch (Convert.ToInt32(global.rightParameter.dt.Rows[i][11].ToString()))
                            {
                                case 1:
                                case 31:
                                case 61:
                                    global.rightParameter.dt.Rows[i][3] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.rightParameter.dt.Rows[i][4] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    global.rightParameter.dt.Rows[i][7] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][7]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.rightParameter.dt.Rows[i][8] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][8]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    break;
                                case 32:
                                case 62:
                                case 63:
                                    global.rightParameter.dt.Rows[i][3] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.rightParameter.dt.Rows[i][4] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    global.rightParameter.dt.Rows[i][7] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][7]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.rightParameter.dt.Rows[i][8] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][8]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    break;
                                case 2:
                                    global.rightParameter.dt.Rows[i][3] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.rightParameter.dt.Rows[i][4] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    break;
                                case 4:
                                case 5:
                                    global.rightParameter.dt.Rows[i][3] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.rightParameter.dt.Rows[i][4] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    global.rightParameter.dt.Rows[i][5] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][5]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.rightParameter.dt.Rows[i][6] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][6]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    global.rightParameter.dt.Rows[i][7] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][7]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.rightParameter.dt.Rows[i][8] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][8]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
            }
            Btn_Program7_Click(null, null);
            RefreshDataGridFun();
            ShiftingPopup.IsOpen = false;
        }

        private void Btn_ShiftingCancel_Click(object sender, RoutedEventArgs e)
        {
            Btn_Program7_Click(null, null);
            ShiftingPopup.IsOpen = false;
        }


        private void Cb_ShiftingAppoint_Checked(object sender, RoutedEventArgs e)
        {
            try
            {

                Tb_ShiftingStart.IsEnabled = false;
                Tb_ShiftingEnd.IsEnabled = false;
                Cb_ShiftingAll.IsEnabled = false;
                if (global.CurrPlat.PlatName == 1)
                {
                    if (Convert.ToInt32(Tb_ShiftingStart.Text) != global.leftParameter.ShiftingStart || Convert.ToInt32(Tb_ShiftingEnd.Text) != global.leftParameter.ShiftingEnd || Cb_ShiftingAppoint.IsChecked != ShiftingAppointStatus)
                    {
                        global.leftParameter.sappointDt.Rows.Clear();
                        for (int i = Convert.ToInt32(Tb_ShiftingStart.Text) - 1; i < Convert.ToInt32(Tb_ShiftingEnd.Text); i++)
                        {
                            global.leftParameter.sappointDt.Rows.Add(global.leftParameter.dt.Rows[i][0].ToString(), global.leftParameter.dt.Rows[i][1].ToString(), true, Convert.ToInt32(global.leftParameter.dt.Rows[i][11].ToString()));
                        }
                    }
                    ShiftingAppointDataGrid.ItemsSource = global.leftParameter.sappointDt.DefaultView;
                    ShiftingAppointDataGrid.UpdateLayout();
                    ShiftingAppointStatus = true;
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    if (Convert.ToInt32(Tb_ShiftingStart.Text) != global.rightParameter.ShiftingStart || Convert.ToInt32(Tb_ShiftingEnd.Text) != global.rightParameter.ShiftingEnd || Cb_ShiftingAppoint.IsChecked != ShiftingAppointStatus)
                    {
                        global.rightParameter.sappointDt.Rows.Clear();
                        for (int i = Convert.ToInt32(Tb_ShiftingStart.Text) - 1; i < Convert.ToInt32(Tb_ShiftingEnd.Text); i++)
                        {
                            global.rightParameter.sappointDt.Rows.Add(global.rightParameter.dt.Rows[i][0].ToString(), global.rightParameter.dt.Rows[i][1].ToString(), true, Convert.ToInt32(global.rightParameter.dt.Rows[i][11].ToString()));
                        }
                    }
                    ShiftingAppointDataGrid.ItemsSource = global.rightParameter.sappointDt.DefaultView;
                    ShiftingAppointDataGrid.UpdateLayout();
                    ShiftingAppointStatus = true;
                }
            }
            catch { }
        }

        private void Cb_ShiftingAppoint_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                ShiftingAppointStatus = false;
                Tb_ShiftingStart.IsEnabled = true;
                Tb_ShiftingEnd.IsEnabled = true;
                Cb_ShiftingAll.IsEnabled = true;
                if (global.CurrPlat.PlatName == 1)
                {
                    global.leftParameter.sappointDt.Rows.Clear();
                    ShiftingAppointDataGrid.ItemsSource = global.leftParameter.sappointDt.DefaultView;
                    ShiftingAppointDataGrid.UpdateLayout();
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    global.rightParameter.sappointDt.Rows.Clear();
                    ShiftingAppointDataGrid.ItemsSource = global.rightParameter.sappointDt.DefaultView;
                    ShiftingAppointDataGrid.UpdateLayout();
                }
            }
            catch { }
        }

        private void Btn_ShiftingAppointPath_Click(object sender, RoutedEventArgs e)
        {
            if (ShiftingAppointPathStatus == 1)
            {
                ShiftingAppointPathStatus = 2;
                Btn_ShiftingAppointPath.Style = FindResource("ButtonStyle34") as Style;
                ShiftingAppointRow.Height = new GridLength(3, GridUnitType.Star);
                ShiftingPopupGrid.Height = ShiftingPopupGrid.Height * 5.9 / 2.9;
            }
            else
            {
                ShiftingAppointPathStatus = 1;
                Btn_ShiftingAppointPath.Style = FindResource("ButtonStyle33") as Style;
                ShiftingAppointRow.Height = new GridLength(0, GridUnitType.Star);
                ShiftingPopupGrid.Height = ShiftingPopupGrid.Height * 2.9 / 5.9;
            }
        }

        private void ShiftingDgAppoint_Click(object sender, RoutedEventArgs e)
        {
            if (global.CurrPlat.PlatName == 1)
            {
                try
                {
                    System.Windows.Controls.CheckBox cb = sender as System.Windows.Controls.CheckBox;

                    var cell = ShiftingAppointDataGrid.CurrentCell;//CurrentCell;
                    if (cell.Item != null && cell.Column != null)
                    {
                        int rowIndex = ShiftingAppointDataGrid.Items.IndexOf(cell.Item);
                        int columnIndex = cell.Column.DisplayIndex;
                        switch (Convert.ToInt32(global.leftParameter.sappointDt.Rows[rowIndex][3]))
                        {
                            case 31:
                                global.leftParameter.sappointDt.Rows[rowIndex + 1][2] = cb.IsChecked;
                                break;
                            case 32:
                                global.leftParameter.sappointDt.Rows[rowIndex - 1][2] = cb.IsChecked;
                                break;
                            case 61:
                                global.leftParameter.sappointDt.Rows[rowIndex + 1][2] = cb.IsChecked;
                                global.leftParameter.sappointDt.Rows[rowIndex + 2][2] = cb.IsChecked;
                                break;
                            case 62:
                                global.leftParameter.sappointDt.Rows[rowIndex + 1][2] = cb.IsChecked;
                                global.leftParameter.sappointDt.Rows[rowIndex - 1][2] = cb.IsChecked;
                                break;
                            case 63:
                                global.leftParameter.sappointDt.Rows[rowIndex - 2][2] = cb.IsChecked;
                                global.leftParameter.sappointDt.Rows[rowIndex - 1][2] = cb.IsChecked;
                                break;
                        }
                        ShiftingAppointDataGrid.ItemsSource = global.leftParameter.sappointDt.DefaultView;
                        ShiftingAppointDataGrid.UpdateLayout();
                    }
                }
                catch { }
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                try
                {
                    System.Windows.Controls.CheckBox cb = sender as System.Windows.Controls.CheckBox;

                    var cell = ShiftingAppointDataGrid.CurrentCell;//CurrentCell;
                    if (cell.Item != null && cell.Column != null)
                    {
                        int rowIndex = ShiftingAppointDataGrid.Items.IndexOf(cell.Item);
                        int columnIndex = cell.Column.DisplayIndex;
                        switch (Convert.ToInt32(global.rightParameter.sappointDt.Rows[rowIndex][3]))
                        {
                            case 31:
                                global.rightParameter.sappointDt.Rows[rowIndex + 1][2] = cb.IsChecked;
                                break;
                            case 32:
                                global.rightParameter.sappointDt.Rows[rowIndex - 1][2] = cb.IsChecked;
                                break;
                            case 61:
                                global.rightParameter.sappointDt.Rows[rowIndex + 1][2] = cb.IsChecked;
                                global.rightParameter.sappointDt.Rows[rowIndex + 2][2] = cb.IsChecked;
                                break;
                            case 62:
                                global.rightParameter.sappointDt.Rows[rowIndex + 1][2] = cb.IsChecked;
                                global.rightParameter.sappointDt.Rows[rowIndex - 1][2] = cb.IsChecked;
                                break;
                            case 63:
                                global.rightParameter.sappointDt.Rows[rowIndex - 2][2] = cb.IsChecked;
                                global.rightParameter.sappointDt.Rows[rowIndex - 1][2] = cb.IsChecked;
                                break;
                        }
                        ShiftingAppointDataGrid.ItemsSource = global.rightParameter.sappointDt.DefaultView;
                        ShiftingAppointDataGrid.UpdateLayout();
                    }
                }
                catch { }
            }
        }

        private void Cb_ShiftingAll_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_ShiftingStart.Text = "1";
                Tb_ShiftingStart.IsEnabled = false;
                if (global.CurrPlat.PlatName == 1)
                {
                    Tb_ShiftingEnd.Text = global.leftParameter.dt.Rows.Count.ToString();
                    Tb_ShiftingEnd.IsEnabled = false;
                }
                if (global.CurrPlat.PlatName == 2)
                {
                    Tb_ShiftingEnd.Text = global.rightParameter.dt.Rows.Count.ToString();
                    Tb_ShiftingEnd.IsEnabled = false;
                }
            }
            catch
            { }
        }

        private void Cb_ShiftingAll_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_ShiftingStart.Text = "1";
                Tb_ShiftingStart.IsEnabled = true;
                if (global.CurrPlat.PlatName == 1)
                {
                    Tb_ShiftingEnd.Text = global.leftParameter.dt.Rows.Count.ToString();
                    Tb_ShiftingEnd.IsEnabled = true;
                }
                if (global.CurrPlat.PlatName == 2)
                {
                    Tb_ShiftingEnd.Text = global.rightParameter.dt.Rows.Count.ToString();
                    Tb_ShiftingEnd.IsEnabled = true;
                }
            }
            catch
            { }
        }

        private void Tb_Start_PreviewTextInput1(object sender, TextCompositionEventArgs e)
        {
            //var textBox = sender as TextBox;
            ////这是对中文值的判断
            //if (textBox == null) return;
            ////if (Regex.IsMatch(textBox.Text, @"[\u4e00-\u9fbb]+$"))
            ////{
            ////textBox.Text = "";
            ////   e.Handled = true;
            ////  return;
            ////}
            ////匹配只能输入一个小数点的浮点数
            ////Regex numbeRegex = new Regex("^[0-9]*$");
            ////Regex numbeRegex = new Regex("^[.][0-9]+$|^[0-9]*[.]{0,1}[0-9]*$");
            //Regex numbeRegex = new Regex(@"^(-?\d+)(\.\d+)?$");
            //e.Handled =
            //        !numbeRegex.IsMatch(
            //            textBox.Text.Insert(
            //                textBox.SelectionStart, e.Text));
            //textBox.Text = textBox.Text.Trim();
        }

        private void Tb_ShiftingY_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9 &&
            e.KeyboardDevice.Modifiers != ModifierKeys.Shift)
            ||
            (e.Key >= Key.D0 && e.Key <= Key.D9 &&
            e.KeyboardDevice.Modifiers != ModifierKeys.Shift) ||
            e.Key == Key.Back || e.Key == Key.Left || e.Key == Key.Right ||
            e.Key == Key.Enter || e.Key == Key.Decimal ||
            e.Key == Key.OemPeriod || e.Key == Key.OemMinus)
            {
                if (e.KeyboardDevice.Modifiers != ModifierKeys.None)
                {
                    e.Handled = false;
                }
            }
            else
            {
                e.Handled = true;
            }

            //输入为负号时，只能输入一次且只能输入一次
            if (e.Key == Key.OemMinus && (((TextBox)sender).SelectionStart != 0 || ((TextBox)sender).Text.IndexOf("-") >= 0)) e.Handled = true;
            //输入为小数点时，只能输入一次且只能输入一次
            if (e.Key == Key.OemPeriod && ((TextBox)sender).Text.IndexOf(".") >= 0) e.Handled = true;
        }

        private void Tb_ShiftingStart_TextChanged(object sender, TextChangedEventArgs e)
        {


            try
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    if (Convert.ToInt32(Tb_ShiftingStart.Text) < 1 || Convert.ToInt32(Tb_ShiftingStart.Text) > global.leftParameter.dt.Rows.Count)
                    {
                        Tb_ShiftingStart.Text = "1";
                    }
                    else
                    {
                        switch (global.leftParameter.dt.Rows[Convert.ToInt32(Tb_ShiftingStart.Text) - 1][11])
                        {
                            case 32:
                                Tb_ShiftingStart.Text = (Convert.ToInt32(Tb_ShiftingStart.Text) - 1).ToString();
                                break;
                            case 62:
                                Tb_ShiftingStart.Text = (Convert.ToInt32(Tb_ShiftingStart.Text) - 1).ToString();
                                break;
                            case 63:
                                Tb_ShiftingStart.Text = (Convert.ToInt32(Tb_ShiftingStart.Text) - 2).ToString();
                                break;
                        }
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    if (Convert.ToInt32(Tb_ShiftingStart.Text) < 1 || Convert.ToInt32(Tb_ShiftingStart.Text) > global.rightParameter.dt.Rows.Count)
                    {
                        Tb_ShiftingStart.Text = "1";
                    }
                    else
                    {
                        switch (global.rightParameter.dt.Rows[Convert.ToInt32(Tb_ShiftingStart.Text) - 1][11])
                        {
                            case 32:
                                Tb_ShiftingStart.Text = (Convert.ToInt32(Tb_ShiftingStart.Text) - 1).ToString();
                                break;
                            case 62:
                                Tb_ShiftingStart.Text = (Convert.ToInt32(Tb_ShiftingStart.Text) - 1).ToString();
                                break;
                            case 63:
                                Tb_ShiftingStart.Text = (Convert.ToInt32(Tb_ShiftingStart.Text) - 2).ToString();
                                break;
                        }
                    }
                }
            }
            catch { }

            Tb_ShiftingStart.Select(Tb_ShiftingStart.Text.Length, 0);
            Tb_ShiftingStart.ScrollToEnd();
        }

        private void Tb_ShiftingEnd_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    if (Convert.ToInt32(Tb_ShiftingEnd.Text) < 1 || Convert.ToInt32(Tb_ShiftingEnd.Text) > global.leftParameter.dt.Rows.Count)
                    {
                        Tb_ShiftingEnd.Text = global.leftParameter.dt.Rows.Count.ToString();
                    }
                    else
                    {
                        switch (global.leftParameter.dt.Rows[Convert.ToInt32(Tb_ShiftingEnd.Text) - 1][11])
                        {
                            case 31:
                                Tb_ShiftingEnd.Text = (Convert.ToInt32(Tb_ShiftingEnd.Text) + 1).ToString();
                                break;
                            case 61:
                                Tb_ShiftingEnd.Text = (Convert.ToInt32(Tb_ShiftingEnd.Text) + 2).ToString();
                                break;
                            case 62:
                                Tb_ShiftingEnd.Text = (Convert.ToInt32(Tb_ShiftingEnd.Text) + 1).ToString();
                                break;
                        }
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    if (Convert.ToInt32(Tb_ShiftingEnd.Text) < 1 || Convert.ToInt32(Tb_ShiftingEnd.Text) > global.rightParameter.dt.Rows.Count)
                    {
                        Tb_ShiftingEnd.Text = global.rightParameter.dt.Rows.Count.ToString();
                    }
                    else
                    {
                        switch (global.rightParameter.dt.Rows[Convert.ToInt32(Tb_ShiftingEnd.Text) - 1][11])
                        {
                            case 31:
                                Tb_ShiftingEnd.Text = (Convert.ToInt32(Tb_ShiftingEnd.Text) + 1).ToString();
                                break;
                            case 61:
                                Tb_ShiftingEnd.Text = (Convert.ToInt32(Tb_ShiftingEnd.Text) + 2).ToString();
                                break;
                            case 62:
                                Tb_ShiftingEnd.Text = (Convert.ToInt32(Tb_ShiftingEnd.Text) + 1).ToString();
                                break;
                        }
                    }
                }
                Tb_ShiftingEnd.Select(Tb_ShiftingEnd.Text.Length, 0);
                Tb_ShiftingEnd.ScrollToEnd();




            }
            catch { }
        }

        private void Rb_Path1_Checked(object sender, RoutedEventArgs e)
        {
            if (Rb_Path1.Focusable )
            {
                Rb_Path1.Focusable = false;
                if (Cb_PlungeCutCheck != null)
                {
                    Cb_PlungeCutCheck.IsChecked = false;
                }
                if (Cb_BackCutCheck != null)
                {
                    Cb_BackCutCheck.IsChecked = false;
                    Cb_BackCutCheck.IsEnabled = true;
                }
                if (Cb_Return != null)
                {
                    Cb_Return.IsChecked = false;
                    Cb_Return.IsEnabled = true;
                }
                if (Cb_Again != null)
                {
                    Cb_Again.IsChecked = false;
                    Cb_Again.IsEnabled = true;
                }
            }
        }

        private void Rb_Path1_Unchecked(object sender, RoutedEventArgs e)
        {
            Rb_Path1.Focusable = false;
        }

        private void Rb_Path2_Checked(object sender, RoutedEventArgs e)
        {
            if (!((bool)Cb_VisionCutCheck.IsChecked))
            {
                Rb_Path2.Focusable = false;
                Cb_PlungeCutCheck.IsChecked = true;
                Cb_BackCutCheck.IsChecked = false;
                Cb_Return.IsChecked = false;
                Cb_Again.IsChecked = false;
                Cb_BackCutCheck.IsEnabled = false;
                Cb_Return.IsEnabled = false;
                Cb_Again.IsEnabled = false;

            }
            Cb_EdgeOffsetCheck.IsChecked = false;
            Cb_AutoSearchCutPt.IsChecked = false;
        }

        private void Rb_Path2_Unchecked(object sender, RoutedEventArgs e)
        {
            Rb_Path2.Focusable = false;

        }

        private void Rb_Path3_Checked(object sender, RoutedEventArgs e)
        {
            Rb_Path3.Focusable = false;
            Cb_EdgeOffsetCheck.IsChecked = false;
            Cb_AutoSearchCutPt.IsChecked = false;
            Cb_PlungeCutCheck.IsChecked = false;
            Cb_BackCutCheck.IsChecked = false;
            Cb_Return.IsChecked = false;
            Cb_Again.IsChecked = false;
            Cb_BackCutCheck.IsEnabled = true;
            Cb_Return.IsEnabled = true;
            Cb_Again.IsEnabled = true;
        }

        private void Rb_Path3_Unchecked(object sender, RoutedEventArgs e)
        {
            Rb_Path3.Focusable = false;
            Cb_EdgeOffsetCheck.IsChecked = false;
            Cb_AutoSearchCutPt.IsChecked = false;
        }

        private void Rb_Path4_Checked(object sender, RoutedEventArgs e)
        {
            Rb_Path4.Focusable = false;
            Cb_EdgeOffsetCheck.IsChecked = false;
            Cb_AutoSearchCutPt.IsChecked = false;
            Cb_PlungeCutCheck.IsChecked = false;
            Cb_BackCutCheck.IsChecked = false;
            Cb_Return.IsChecked = false;
            Cb_Again.IsChecked = false;
            Cb_BackCutCheck.IsEnabled = true;
            Cb_Return.IsEnabled = true;
            Cb_Again.IsEnabled = true;
        }

        private void Rb_Path4_Unchecked(object sender, RoutedEventArgs e)
        {
            Rb_Path4.Focusable = false;
            Cb_EdgeOffsetCheck.IsChecked = false;
            Cb_AutoSearchCutPt.IsChecked = false;
        }

        private void Rb_Path5_Checked(object sender, RoutedEventArgs e)
        {
            Rb_Path5.Focusable = false;
            Cb_EdgeOffsetCheck.IsChecked = false;
            Cb_AutoSearchCutPt.IsChecked = false;
            Cb_PlungeCutCheck.IsChecked = false;
            Cb_BackCutCheck.IsChecked = false;
            Cb_Return.IsChecked = false;
            Cb_Again.IsChecked = false;
            Cb_BackCutCheck.IsEnabled = true;
            Cb_Return.IsEnabled = true;
            Cb_Again.IsEnabled = true;
        }

        private void Rb_Path5_Unchecked(object sender, RoutedEventArgs e)
        {
            Rb_Path5.Focusable = false;
            Cb_EdgeOffsetCheck.IsChecked = false;
            Cb_AutoSearchCutPt.IsChecked = false;
        }

        private void Rb_Path6_Checked(object sender, RoutedEventArgs e)
        {
            Rb_Path6.Focusable = false;
            Cb_EdgeOffsetCheck.IsChecked = false;
            Cb_AutoSearchCutPt.IsChecked = false;
            Cb_PlungeCutCheck.IsChecked = false;
            Cb_BackCutCheck.IsChecked = false;
            Cb_Return.IsChecked = false;
            Cb_Again.IsChecked = false;
            Cb_BackCutCheck.IsEnabled = true;
            Cb_Return.IsEnabled = true;
            Cb_Again.IsEnabled = true;
        }

        private void Rb_Path6_Unchecked(object sender, RoutedEventArgs e)
        {
            Rb_Path6.Focusable = false;
            Cb_EdgeOffsetCheck.IsChecked = false;
            Cb_AutoSearchCutPt.IsChecked = false;
        }

        /// <summary>
        /// 打开扫码界面
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Bt_ScanWindow_Click(object sender, RoutedEventArgs e)
        {
            if (!Common.Common.CheckPathData(global.CurrPlat.PlatName))
                return;
            if (status1 == 2)
            {
                //MessageBox.Show(System.Windows.Application.Current.Resources["OP_END_ADD"] as string);
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请结束新增操作"), MessageButton.Yes, MessageLevel.None);
                return;
            }
            MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("将退出程式窗口，进入扫描窗口"), MessageButton.YesNo, MessageLevel.None);
            //if (MessageBox.Show(System.Windows.Application.Current.Resources["EXIT_TO_SCAN_WINDOW"] as string, System.Windows.Application.Current.Resources["OK"] as string, MessageBoxButton.OKCancel, MessageBoxImage.Information) == MessageBoxResult.OK)
            if (r.Type == ResultType.Yes)
            {
                if (global.CurrPlat.PlatName == global.LPlat.PlatName)
                {
                    global.CurMarkPoint1 = global.leftParameter.CurMarkPoint1;
                    global.CurMarkPoint2 = global.leftParameter.CurMarkPoint2;
                }
                else if (global.CurrPlat.PlatName == global.RPlat.PlatName)
                {
                    global.CurMarkPoint1 = global.rightParameter.CurMarkPoint1;
                    global.CurMarkPoint2 = global.rightParameter.CurMarkPoint2;
                }

                Button_Click(null, null);//退出ProgramWindow窗口
                                         //Exit();
                MainWindow.scanWindow  = new ScanWindow();
                MainWindow.scanWindow.Show();
                Common.Common.EnvironmentLights(global.CurrPlat.PlatName, true);
            }
        }

        public void Exit()
        {
            //STOP = true;
            //pTRun = false;
            //MarkRun = false;


        }



        private void Bt_Save_Click(object sender, RoutedEventArgs e)
        {
            #region 注释的代码
            //if (!Common.Common.CheckPathData(global.CurrPlat.PlatName))
            //{
            //    Bt_Save.Focusable = false;
            //    return;
            //}

            //if (global.leftParameter.BtSt == 1 || global.rightParameter.BtSt == 1)
            //{
            //    Btn_Program1_Click(null, null);
            //}
            //if (global.leftParameter.BtSt == 2 || global.rightParameter.BtSt == 2)
            //{
            //    Btn_Program2_Click(null, null);
            //}
            //Bt_Save.Focusable = false;
            //global.leftParameter.BtSt = -1;
            //global.leftParameter.BaseMarkPoint1St = false;
            //global.leftParameter.BaseMarkPoint2St = false;
            //global.rightParameter.BtSt = -1;
            //global.rightParameter.BaseMarkPoint1St = false;
            //global.rightParameter.BaseMarkPoint2St = false;
            //try
            //{
            //    global.cameraOne.UserSetSave();
            //}
            //catch
            //{ }
            //if (global.CurrPlat.PlatName == 1)
            //{
            //    try
            //    {
            //        global.leftParameter.PlungeCutCheck = (bool)Cb_PlungeCutCheck.IsChecked;
            //        global.leftParameter.BackCutCheck = (bool)Cb_BackCutCheck.IsChecked;
            //        if (global.leftParameter.Workpiece > 1)
            //        {
            //            ds[Cb_MarkGroupSelect.SelectedIndex] = global.leftParameter.dt.Copy();
            //            ResetDataTable(1);
            //        }
            //        if (!Directory.Exists(global.systemParameter.LeftProjPath))
            //        {
            //            Directory.CreateDirectory(global.systemParameter.LeftProjPath);
            //        }
            //        Common.Common.SaveProductData(true);

            //        global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;
            //        lParamOrg = BinaryFormatterClass.Deserialize() as LRParam;
            //        MainWindow.mainWindow.SetLeftCutAmount();
            //        MainWindow.mainWindow.SetLeftCutAmountUI();
            //        if (global.leftParameter.Workpiece > 1)
            //        {
            //            global.leftParameter.dt = ds[MSINDEX].Copy();
            //            for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
            //                global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
            //        }
            //        RefreshDataGrid();

            //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["SAVE_SUCC"] as string, MessageButton.Yes, MessageLevel.None);
            //    }
            //    catch (Exception ex)
            //    {
            //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["SAVE_FAIL"] as string, MessageButton.Yes, MessageLevel.Error);
            //    }
            //}
            //else if (global.CurrPlat.PlatName == 2)
            //{
            //    try
            //    {
            //        global.rightParameter.PlungeCutCheck = (bool)Cb_PlungeCutCheck.IsChecked;
            //        global.rightParameter.BackCutCheck = (bool)Cb_BackCutCheck.IsChecked;
            //        if (global.rightParameter.Workpiece > 1)
            //        {
            //            ds[Cb_MarkGroupSelect.SelectedIndex] = global.rightParameter.dt.Copy();
            //            ResetDataTable(2);
            //        }
            //        if (!Directory.Exists(global.systemParameter.RightProjPath))
            //        {
            //            Directory.CreateDirectory(global.systemParameter.RightProjPath);
            //        }
            //        Common.Common.SaveProductData(false);
            //        global.rightParameter = BinaryFormatterClass.Deserialize() as LRParam;
            //        rParamOrg = BinaryFormatterClass.Deserialize() as LRParam;
            //        MainWindow.mainWindow.SetRightCutAmount();
            //        MainWindow.mainWindow.SetRightCutAmountUI();
            //        if (global.rightParameter.Workpiece > 1)
            //        {
            //            global.rightParameter.dt = ds[MSINDEX].Copy();
            //            for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
            //                global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
            //        }
            //        RefreshDataGrid();
            //        //MessageBox.Show(System.Windows.Application.Current.Resources["SAVE_SUCC"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
            //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["SAVE_SUCC"] as string, MessageButton.Yes, MessageLevel.None);
            //    }
            //    catch (Exception ex)
            //    {
            //        //MessageBox.Show(System.Windows.Application.Current.Resources["SAVE_FAIL"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
            //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["SAVE_FAIL"] as string, MessageButton.Yes, MessageLevel.Error);
            //    }
            //}
            #endregion
            SetAllButtonsEnabled(this, false);
            SaveProject();
            SetAllButtonsEnabled(this, true);
            if (!(bool)Cb_EnableScan.IsChecked&& !(bool)Cb_EnableTrackScan.IsChecked)
            {
                Bt_Scan.IsEnabled = false;
            }
            if (!(bool)Cb_EnableAltimetry.IsChecked && !(bool)Cb_PlungeCutCheck_Copy1.IsChecked)
            {
                Bt_EditAltimetryPos.IsEnabled = false;
            }
        }

        public static void SetAllButtonsEnabled(UIElement parentContainer, bool isEnabled)
        {
            // 遍历父容器的所有可视化子元素
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parentContainer); i++)
            {
                var child = VisualTreeHelper.GetChild(parentContainer, i) as UIElement;
                if (child == null) continue;

                // 找到Button控件，设置启用状态
                if (child is Button button)
                {
                    button.IsEnabled = isEnabled;
                }

                // 递归遍历子元素的子元素（处理嵌套容器，如Grid里的StackPanel中的Button）
                SetAllButtonsEnabled(child, isEnabled);
            }
        }

        public bool CompareObj(LRParam obj1, LRParam obj2)
        {
            // If comparison object is null or is a different type, no further comparisons are necessary...
            if (obj1 == null || obj2 == null || obj1.GetType() != obj2.GetType())
            {
                return false;
            }

            // Compare objects using byte arrays...
            using (MemoryStream memStream = new MemoryStream())
            {
                BinaryFormatter binaryFormatter = new BinaryFormatter(null, new StreamingContext(StreamingContextStates.Clone));

                // Get byte array of"this" object...
                binaryFormatter.Serialize(memStream, obj1);
                byte[] b1 = memStream.ToArray();

                // Get byte array of object to be compared...
                memStream.SetLength(0);
                binaryFormatter.Serialize(memStream, obj2);
                byte[] b2 = memStream.ToArray();

                // Compare array sizes. If equal, no further comparisons are necessary...
                if (b1.Length != b2.Length)
                    return false;

                // If sizes are equal, compare each byte while inequality is not found...
                for (int i = 0; i < b1.Length; i++)
                {
                    if (b1[i] != b2[i])
                        return false;
                }
            }

            return true;
        }

        public void RefreshDataGrid()
        {
            RefreshDataGridFun();
        }

        private void OnTimedEvent(Object source, System.Timers.ElapsedEventArgs e)
        {
            Dispatcher.Invoke(new Action(() =>
            {
                MainWindow.cameraPage.rect.Visibility = Visibility.Hidden;
            }));
        }

        private void OnTimedEvent1(Object source, System.Timers.ElapsedEventArgs e)
        {
            Dispatcher.Invoke(new Action(() =>
            {
                CopyInfoPopup.IsOpen = false;
            }));
        }

        private int OldPathType = 0;
        private bool[] KEYPRESS = new bool[8] { true, true, true, true, true, true, true, true };
        private bool[] CTIME = new bool[8] { true, true, true, true, true, true, true, true };
        private DateTime[] dtPress = new DateTime[8];

        //20260525
        public bool RunEgdeOffsetCut(EdgeSearchPar par, ref PointF pointF)
        {

            PointF rstP1 = new PointF(); PointF rstP2 = new PointF(); PointF Pt = new PointF();
            float distT = 0;
            float dim = global.systemParameter.CutterDiameter;
            Pt = MainWindow.cameraPage.GetCurrMousePos();


            par.pixPoint = Pt;
            Bitmap bitmap = null;
            if (global.CurrPlat.PlatName == 1) MainWindow.cameraPage.GetHobjectImage(global.LPlat.PlatName, ref bitmap);
            else if (global.CurrPlat.PlatName == 2) MainWindow.cameraPage.GetHobjectImage(global.RPlat.PlatName, ref bitmap);

            float distP = (float)MainWindow.cameraPage.ProcessEdgeOffset(bitmap, ref par, true, false, ref rstP1, ref rstP2);
            float offset = 0;
            if (distP == 99999) return false;
            //  0:up 1:dn 2:left 3:right
            switch (par.searchIndex)
            {
                case 0:
                    distT = distP * global.systemParameter.ResolutionY;
                    offset = dim / 2 - distT;
                    pointF.Y += offset;
                    break;
                case 1:
                    distT = distP * global.systemParameter.ResolutionY;
                    offset = dim / 2 - distT;
                    pointF.Y -= offset;
                    break;
                case 2:
                    distT = distP * global.systemParameter.ResolutionX;
                    offset = dim / 2 - distT;
                    pointF.X += offset;
                    break;
                case 3:
                    distT = distP * global.systemParameter.ResolutionX;
                    offset = dim / 2 - distT;
                    pointF.X -= offset;
                    break;



            }
            if (distP > 0)
                MainWindow.cameraPage.Dispatcher.BeginInvoke(new Action(() =>
                {

                    MainWindow.cameraPage.ShowEdgeLine(rstP1, rstP2, true);

                }));
            return true;

        }
        public void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            //if (global.isMouseMoving)
            //{
            //    return;
            //}
            //global.isKeyPressing = true;
            MainWindow.cameraPage.DisableCameraPopup();
            Cb_PlungeCutCheck.Focusable = false;
            Cb_BackCutCheck.Focusable = false;
            Cb_Return.Focusable = false;
            Cb_Again.Focusable = false;
            Cb_VisionCutCheck.Focusable = false;
            Bt_CutVision.Focusable = false;
            int err = 0;
            int angle = 0;
            if (e.Key == Key.Space)
            {
                if (Common.Common.IsAnyControlKeyDown1())
                {
                    return;
                }
                // 忽略系统自动重复，避免长按时反复进入判定逻辑
                if (e.IsRepeat)
                    return;
                global.CameraCanvasClick = true;
                if (global.CurrPlat.PlatName == 1)
                {
                    float curpos = 0;
                    int nAxis = 0;
                    PointF pointF = new PointF();
                    int PathType = 0;
                    switch (global.leftParameter.BtSt)
                    {
                        case 1:
                            try
                            {
                                curpos = 0;
                                nAxis = global.CurrCut.AxisX;

                                global.motion.GetPosition(nAxis, ref curpos, ref err);
                                pointF.X = curpos - global.leftParameter.BaseMarkPoint1[MSINDEX].X;
                                nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                global.motion.GetPosition(nAxis, ref curpos, ref err);
                                pointF.Y = curpos - global.leftParameter.BaseMarkPoint1[MSINDEX].Y;

                                if (MainWindow.cameraPage.EnableCursor)
                                {
                                    System.Windows.Point point = MainWindow.cameraPage.GetMousePos();
                                    pointF.X = pointF.X + (float)point.X;
                                    pointF.Y = pointF.Y + (float)point.Y;
                                }


                                if (Cb_VisionCutCheck.IsChecked.Value)
                                {
                                    PathType = 100;
                                    if (PathTypeStep >= 1)
                                        PathTypeStep = 0;
                                    Cb_PlungeCutCheck.IsChecked = false;
                                    Cb_BackCutCheck.IsChecked = false;
                                    Cb_Return.IsChecked = false;
                                    Cb_Again.IsChecked = false;
                                }
                                else
                                {
                                    if (Rb_Path1.IsChecked.Value)
                                    {
                                        PathType = 1;
                                        if (PathTypeStep >= 2)
                                            PathTypeStep = 0;
                                    }
                                    else if (Rb_Path2.IsChecked.Value)
                                    {
                                        PathType = 2;
                                        if (PathTypeStep >= 1)
                                            PathTypeStep = 0;
                                        Cb_PlungeCutCheck.IsChecked = false;
                                        Cb_BackCutCheck.IsChecked = false;
                                        Cb_Return.IsChecked = false;
                                        Cb_Again.IsChecked = false;
                                    }
                                    else if (Rb_Path3.IsChecked.Value)
                                    {
                                        PathType = 3;
                                        if (PathTypeStep >= 3)
                                            PathTypeStep = 0;
                                    }
                                    else if (Rb_Path4.IsChecked.Value)
                                    {
                                        PathType = 4;
                                        if (PathTypeStep >= 3)
                                            PathTypeStep = 0;
                                    }
                                    else if (Rb_Path5.IsChecked.Value)
                                    {
                                        PathType = 5;
                                        if (PathTypeStep >= 3)
                                            PathTypeStep = 0;
                                    }
                                    else if (Rb_Path6.IsChecked.Value)
                                    {
                                        PathType = 6;
                                        if (PathTypeStep >= 4)
                                            PathTypeStep = 0;
                                    }
                                }
                                if (OldPathType != PathType)
                                {
                                    PathTypeStep = 0;
                                    OldPathType = PathType;
                                }
                                //20260525

                                if (PathType == 1)  //目前只支持线
                                {
                                    PointF rstP1 = new PointF(); PointF rstP2 = new PointF(); PointF Pt = new PointF();
                                    float distT = 0;

                                    int index = 0;
                                    if (PathTypeStep == 1) index = global.leftParameter.dt.Rows.Count + 1;
                                    //else index = global.leftParameter.dt.Rows.Count - 1;
                                    MainWindow.cameraPage.Dispatcher.BeginInvoke(new Action(() =>
                                    {

                                        MainWindow.cameraPage.ShowEdgeLine(rstP1, rstP2, false);

                                    }));
                                    if (useEgeOffset)
                                    {
                                        if (global.leftParameter.SearchForOffsetStart == null) global.leftParameter.SearchForOffsetStart = new Dictionary<string, EdgeSearchPar>();
                                        if (global.leftParameter.SearchForOffsetEnd == null) global.leftParameter.SearchForOffsetEnd = new Dictionary<string, EdgeSearchPar>();

                                        Pt = MainWindow.cameraPage.GetCurrMousePos();


                                        EdgeSearchPar par = new EdgeSearchPar();
                                        Bitmap bitmap = null;
                                        MainWindow.cameraPage.GetHobjectImage(global.LPlat.PlatName, ref bitmap);
                                        float distP = (float)MainWindow.cameraPage.ProcessEdgeOffset(bitmap, ref par, true, true, ref rstP1, ref rstP2);
                                        if (distP == 99999)
                                        {
                                            this.Dispatcher.BeginInvoke(new Action(() =>
                                            {
                                                MessageBox.Show(Lang.T("找板边失败，请重新选取切割位"));
                                                return;
                                            }));
                                        }
                                        if (par.searchIndex == 1 || par.searchIndex == 0) distT = distP * global.systemParameter.ResolutionY; else distT = distP * global.systemParameter.ResolutionX;
                                        par.stdDistance = distT;
                                        if (global.leftParameter.SearchForOffsetStart.ContainsKey(index.ToString())) global.leftParameter.SearchForOffsetStart.Remove(index.ToString());
                                        if (global.leftParameter.SearchForOffsetEnd.ContainsKey(index.ToString())) global.leftParameter.SearchForOffsetEnd.Remove(index.ToString());
                                        if (PathTypeStep == 0) global.leftParameter.SearchForOffsetStart.Add(index.ToString(), par);
                                        else if (PathTypeStep == 1) global.leftParameter.SearchForOffsetEnd.Add(index.ToString(), par);

                                        MainWindow.cameraPage.Dispatcher.BeginInvoke(new Action(() =>
                                        {
                                            MainWindow.cameraPage.ShowEdgeLine(rstP1, rstP2, true);

                                        }));

                                    }
                                }

                                PathTypeStep++;

                                string pattern = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck.IsChecked, (bool)Cb_BackCutCheck.IsChecked,
                                   (bool)Cb_Return.IsChecked, (bool)Cb_Again.IsChecked, (bool)Cb_VisionCutCheck.IsChecked);

                                if ((bool)Rb_2Saw.IsChecked)
                                {
                                    angle = Convert.ToInt32(Cb_AngleSelect.Text);

                                    if (PathType == 1 && PathTypeStep == 2)
                                    {
                                        //判断坐标制作方向是否准确
                                        if (angle == 90)
                                        {
                                            //判断切割方向
                                            if (global.systemParameter.CuttingDirection)
                                            {
                                                float y = Convert.ToSingle(global.leftParameter.dt.Rows[global.leftParameter.dt.Rows.Count - 1][4]);
                                                if (global.systemParameter.BottomToTop && (y < pointF.Y))
                                                {
                                                    DeletePath(global.CurrPlat.PlatName, global.leftParameter.dt.Rows.Count - 1);
                                                    //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                                    this.Focusable = true;
                                                    return;
                                                }

                                                if (global.systemParameter.TopToBottom && (y > pointF.Y))
                                                {
                                                    DeletePath(global.CurrPlat.PlatName, global.leftParameter.dt.Rows.Count - 1);
                                                    //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                                    this.Focusable = true;
                                                    return;
                                                }
                                            }

                                            float x = Convert.ToSingle(global.leftParameter.dt.Rows[global.leftParameter.dt.Rows.Count - 1][3]);
                                            if (Math.Abs(x - pointF.X) > 2)
                                            {
                                                DeletePath(global.CurrPlat.PlatName, global.leftParameter.dt.Rows.Count - 1);
                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点X轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.Warn);
                                                this.Focusable = true;
                                                return;
                                            }

                                        }
                                        else
                                        {
                                            //判断切割方向
                                            if (global.systemParameter.CuttingDirection)
                                            {
                                                float x = Convert.ToSingle(global.leftParameter.dt.Rows[global.leftParameter.dt.Rows.Count - 1][3]);

                                                if (global.systemParameter.LeftToRight && (x > pointF.X))
                                                {
                                                    //删除当前错误记录
                                                    DeletePath(global.CurrPlat.PlatName, global.leftParameter.dt.Rows.Count - 1);
                                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                                    this.Focusable = true;
                                                    return;
                                                }

                                                if (global.systemParameter.RightToLeft && (x < pointF.X))
                                                {
                                                    //删除当前错误记录
                                                    DeletePath(global.CurrPlat.PlatName, global.leftParameter.dt.Rows.Count - 1);
                                                    //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                                    this.Focusable = true;
                                                    return;
                                                }
                                            }

                                            float Y = Convert.ToSingle(global.leftParameter.dt.Rows[global.leftParameter.dt.Rows.Count - 1][4]);
                                            if (Math.Abs(Y - pointF.Y) > 2)
                                            {
                                                DeletePath(global.CurrPlat.PlatName, global.leftParameter.dt.Rows.Count - 1);
                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点Y轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.Warn);
                                                this.Focusable = true;
                                                return;
                                            }

                                        }
                                    }

                                }
                                int cutter = 0;
                                if ((bool)Rb_1Mill.IsChecked)
                                {
                                    cutter = (int)CutterType.Milling;
                                }
                                if ((bool)Rb_2Saw.IsChecked)
                                {
                                    cutter = (int)CutterType.Saw;
                                }

                                //20260525
                                if (PathType == 1 && useAutoCutPt)  //目前只支持线
                                {
                                    //PointF rstP1 = new PointF(); PointF rstP2 = new PointF(); PointF Pt = new PointF();
                                    //float distT = 0;

                                    if (!RunEgdeOffsetCut(EdgeCutpar, ref pointF))

                                    {
                                        this.Dispatcher.BeginInvoke(new Action(() =>
                                        {
                                            MessageBox.Show(Lang.T("找板边失败，请重新选取切割位"));
                                            return;
                                        }));

                                    }
                                }
                                //20260525

                                AddPathDataFun(pointF, PathType, PathTypeStep, pattern, angle, cutter);
                                int count = global.leftParameter.dt.Rows.Count;
                                if (global.leftParameter.dt.Columns.Count > 17)
                                {
                                    if (useEgeOffset && PathType == 1) global.leftParameter.dt.Rows[count - 1][17] = true;
                                    else global.leftParameter.dt.Rows[count - 1][17] = false;
                                }


                                if (PathTypeStep == 2 && PathType != 4 && PathType != 5)
                                {
                                    Cb_PlungeCutCheck.IsChecked = false;
                                    Cb_BackCutCheck.IsChecked = false;
                                    Cb_Return.IsChecked = false;
                                    Cb_Again.IsChecked = false;
                                }
                                if (PathTypeStep == 3)
                                {
                                    Cb_PlungeCutCheck.IsChecked = false;
                                    Cb_BackCutCheck.IsChecked = false;
                                    Cb_Return.IsChecked = false;
                                    Cb_Again.IsChecked = false;
                                }
                            }
                            catch (Exception ex)
                            {
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("新增档案异常，异常详细信息：") + ex.Message, MessageButton.Yes, MessageLevel.Warn);
                                return;
                            }
                            break;
                        case 2:
                            try
                            {
                                curpos = 0;
                                nAxis = global.CurrCut.AxisX;
                                global.motion.GetPosition(nAxis, ref curpos, ref err);
                                pointF.X = curpos - global.leftParameter.BaseMarkPoint1[MSINDEX].X;
                                nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                global.motion.GetPosition(nAxis, ref curpos, ref err);
                                pointF.Y = curpos - global.leftParameter.BaseMarkPoint1[MSINDEX].Y;
                                if (MainWindow.cameraPage.EnableCursor)
                                {
                                    System.Windows.Point point = MainWindow.cameraPage.GetMousePos();
                                    pointF.X = pointF.X + (float)point.X;
                                    pointF.Y = pointF.Y + (float)point.Y;
                                }

                                if (Rb_Path1.IsChecked.Value)
                                {
                                    PathType = 1;
                                    if (PathTypeStep >= 2)
                                        PathTypeStep = 0;
                                }
                                else if (Rb_Path2.IsChecked.Value)
                                {
                                    PathType = 2;
                                    if (PathTypeStep >= 1)
                                        PathTypeStep = 0;
                                }
                                else if (Rb_Path3.IsChecked.Value)
                                {
                                    PathType = 3;
                                    if (PathTypeStep >= 3)
                                        PathTypeStep = 0;
                                }
                                else if (Rb_Path4.IsChecked.Value)
                                {
                                    PathType = 4;
                                    if (PathTypeStep >= 3)
                                        PathTypeStep = 0;
                                }
                                else if (Rb_Path5.IsChecked.Value)
                                {
                                    PathType = 5;
                                    if (PathTypeStep >= 3)
                                        PathTypeStep = 0;
                                }
                                else if (Rb_Path6.IsChecked.Value)
                                {
                                    PathType = 6;
                                    if (PathTypeStep >= 4)
                                        PathTypeStep = 0;
                                }

                                if (OldPathType != PathType)
                                {
                                    PathTypeStep = 0;
                                    OldPathType = PathType;
                                }
                                PathTypeStep++;
                                switch (PathType)
                                {
                                    case 1:
                                        if (PathTypeStep == 1)
                                        {
                                            global.leftParameter.dt.Rows[InsertPos - 1][3] = pointF.X.ToString("f3");
                                            global.leftParameter.dt.Rows[InsertPos - 1][4] = pointF.Y.ToString("f3");
                                        }
                                        else
                                        {
                                            global.leftParameter.dt.Rows[InsertPos - 1][7] = pointF.X.ToString("f3");
                                            global.leftParameter.dt.Rows[InsertPos - 1][8] = pointF.Y.ToString("f3");
                                            if ((bool)Rb_2Saw.IsChecked)
                                            {
                                                angle = Convert.ToInt32(Cb_AngleSelect.Text);

                                                if (PathType == 1 && PathTypeStep == 2)
                                                {
                                                    //判断坐标制作方向是否准确
                                                    if (angle == 90)
                                                    {
                                                        //判断切割方向
                                                        if (global.systemParameter.CuttingDirection)
                                                        {
                                                            float y = Convert.ToSingle(global.leftParameter.dt.Rows[InsertPos - 1][4]);
                                                            if (global.systemParameter.BottomToTop && (y < pointF.Y))
                                                            {
                                                                DeletePath(global.CurrPlat.PlatName, InsertPos - 1);
                                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                                                Btn_Program2_Click(sender, e);
                                                                this.Focusable = true;
                                                                return;
                                                            }

                                                            if (global.systemParameter.TopToBottom && (y > pointF.Y))
                                                            {
                                                                DeletePath(global.CurrPlat.PlatName, InsertPos - 1);
                                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                                                Btn_Program2_Click(sender, e);
                                                                this.Focusable = true;
                                                                return;
                                                            }
                                                        }

                                                        float x = Convert.ToSingle(global.leftParameter.dt.Rows[InsertPos - 1][3]);
                                                        if (Math.Abs(x - pointF.X) > 2)
                                                        {
                                                            DeletePath(global.CurrPlat.PlatName, InsertPos - 1);
                                                            //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                                                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点X轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.Warn);
                                                            Btn_Program2_Click(sender, e);
                                                            this.Focusable = true;
                                                            return;
                                                        }


                                                        //if (global.systemParameter.spindlesType == SpindlesType.Saw)
                                                        //{
                                                        //    float Y = Convert.ToSingle(global.leftParameter.dt.Rows[InsertPos - 1][4]);
                                                        //    if (Math.Abs(Y - pointF.Y) > 2)
                                                        //    {
                                                        //        DeletePath(global.CurrPlat.PlatName, InsertPos - 1);
                                                        //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                                        //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.Warn);
                                                        //        Btn_Program2_Click(sender, e);
                                                        //        this.Focusable = true;
                                                        //        return;
                                                        //    }
                                                        //}
                                                        //else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                                                        //{
                                                        //    float x = Convert.ToSingle(global.leftParameter.dt.Rows[InsertPos - 1][3]);
                                                        //    if (Math.Abs(x - pointF.X) > 2)
                                                        //    {
                                                        //        DeletePath(global.CurrPlat.PlatName, InsertPos - 1);
                                                        //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                                                        //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.Warn);
                                                        //        Btn_Program2_Click(sender, e);
                                                        //        this.Focusable = true;
                                                        //        return;
                                                        //    }
                                                        //}
                                                    }
                                                    else
                                                    {
                                                        //判断切割方向
                                                        if (global.systemParameter.CuttingDirection)
                                                        {
                                                            float x = Convert.ToSingle(global.leftParameter.dt.Rows[InsertPos - 1][3]);

                                                            if (global.systemParameter.LeftToRight && (x > pointF.X))
                                                            {
                                                                //删除当前错误记录
                                                                DeletePath(global.CurrPlat.PlatName, InsertPos - 1);
                                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                                                Btn_Program2_Click(sender, e);
                                                                this.Focusable = true;
                                                                return;
                                                            }

                                                            if (global.systemParameter.RightToLeft && (x < pointF.X))
                                                            {
                                                                //删除当前错误记录
                                                                DeletePath(global.CurrPlat.PlatName, InsertPos - 1);
                                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                                                Btn_Program2_Click(sender, e);
                                                                this.Focusable = true;
                                                                return;
                                                            }
                                                        }

                                                        float Y = Convert.ToSingle(global.leftParameter.dt.Rows[InsertPos - 1][4]);
                                                        if (Math.Abs(Y - pointF.Y) > 2)
                                                        {
                                                            DeletePath(global.CurrPlat.PlatName, InsertPos - 1);
                                                            //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点Y轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.Warn);
                                                            Btn_Program2_Click(sender, e);
                                                            this.Focusable = true;
                                                            return;
                                                        }


                                                        //if (global.systemParameter.spindlesType == SpindlesType.Saw)
                                                        //{
                                                        //    float x = Convert.ToSingle(global.leftParameter.dt.Rows[InsertPos - 1][3]);
                                                        //    if (Math.Abs(x - pointF.X) > 2)
                                                        //    {
                                                        //        DeletePath(global.CurrPlat.PlatName, InsertPos - 1);
                                                        //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                                                        //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.Warn);
                                                        //        Btn_Program2_Click(sender, e);
                                                        //        this.Focusable = true;
                                                        //        return;
                                                        //    }
                                                        //}
                                                        //else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                                                        //{
                                                        //    float Y = Convert.ToSingle(global.leftParameter.dt.Rows[InsertPos - 1][4]);
                                                        //    if (Math.Abs(Y - pointF.Y) > 2)
                                                        //    {
                                                        //        DeletePath(global.CurrPlat.PlatName, InsertPos - 1);
                                                        //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                                        //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.Warn);
                                                        //        Btn_Program2_Click(sender, e);
                                                        //        this.Focusable = true;
                                                        //        return;
                                                        //    }
                                                        //}
                                                    }
                                                }

                                            }
                                            Btn_Program2_Click(sender, e);
                                        }
                                        break;
                                    case 2:
                                        if (PathTypeStep == 1)
                                        {
                                            global.leftParameter.dt.Rows[InsertPos - 1][3] = pointF.X.ToString("f3");
                                            global.leftParameter.dt.Rows[InsertPos - 1][4] = pointF.Y.ToString("f3");
                                            Btn_Program2_Click(sender, e);
                                        }
                                        break;
                                    case 3:
                                        if (PathTypeStep == 1)
                                        {
                                            global.leftParameter.dt.Rows[InsertPos - 1][3] = pointF.X.ToString("f3");
                                            global.leftParameter.dt.Rows[InsertPos - 1][4] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 2)
                                        {
                                            global.leftParameter.dt.Rows[InsertPos - 1][7] = pointF.X.ToString("f3");
                                            global.leftParameter.dt.Rows[InsertPos - 1][8] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 3)
                                        {
                                            global.leftParameter.dt.Rows[InsertPos][3] = global.leftParameter.dt.Rows[InsertPos - 1][7];
                                            global.leftParameter.dt.Rows[InsertPos][4] = global.leftParameter.dt.Rows[InsertPos - 1][8];
                                            global.leftParameter.dt.Rows[InsertPos][7] = pointF.X.ToString("f3");
                                            global.leftParameter.dt.Rows[InsertPos][8] = pointF.Y.ToString("f3");
                                            Btn_Program2_Click(sender, e);
                                        }
                                        break;
                                    case 4:
                                        if (PathTypeStep == 1)
                                        {

                                            global.leftParameter.dt.Rows[InsertPos - 1][3] = pointF.X.ToString("f3");
                                            global.leftParameter.dt.Rows[InsertPos - 1][4] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 2)
                                        {
                                            global.leftParameter.dt.Rows[InsertPos - 1][5] = pointF.X.ToString("f3");
                                            global.leftParameter.dt.Rows[InsertPos - 1][6] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 3)
                                        {
                                            global.leftParameter.dt.Rows[InsertPos - 1][7] = pointF.X.ToString("f3");
                                            global.leftParameter.dt.Rows[InsertPos - 1][8] = pointF.Y.ToString("f3");
                                            Btn_Program2_Click(sender, e);
                                        }
                                        break;
                                    case 5:
                                        if (PathTypeStep == 1)
                                        {
                                            global.leftParameter.dt.Rows[InsertPos - 1][3] = pointF.X.ToString("f3");
                                            global.leftParameter.dt.Rows[InsertPos - 1][4] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 2)
                                        {
                                            global.leftParameter.dt.Rows[InsertPos - 1][5] = pointF.X.ToString("f3");
                                            global.leftParameter.dt.Rows[InsertPos - 1][6] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 3)
                                        {
                                            global.leftParameter.dt.Rows[InsertPos - 1][7] = pointF.X.ToString("f3");
                                            global.leftParameter.dt.Rows[InsertPos - 1][8] = pointF.Y.ToString("f3");
                                            Btn_Program2_Click(sender, e);
                                        }
                                        break;
                                    case 6:
                                        if (PathTypeStep == 1)
                                        {
                                            global.leftParameter.dt.Rows[InsertPos - 1][3] = pointF.X.ToString("f3");
                                            global.leftParameter.dt.Rows[InsertPos - 1][4] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 2)
                                        {
                                            global.leftParameter.dt.Rows[InsertPos - 1][7] = pointF.X.ToString("f3");
                                            global.leftParameter.dt.Rows[InsertPos - 1][8] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 3)
                                        {
                                            global.leftParameter.dt.Rows[InsertPos][3] = global.leftParameter.dt.Rows[InsertPos - 1][7];
                                            global.leftParameter.dt.Rows[InsertPos][4] = global.leftParameter.dt.Rows[InsertPos - 1][8];
                                            global.leftParameter.dt.Rows[InsertPos][7] = pointF.X.ToString("f3");
                                            global.leftParameter.dt.Rows[InsertPos][8] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 4)
                                        {
                                            global.leftParameter.dt.Rows[InsertPos + 1][3] = global.leftParameter.dt.Rows[InsertPos][7];
                                            global.leftParameter.dt.Rows[InsertPos + 1][4] = global.leftParameter.dt.Rows[InsertPos][8];
                                            global.leftParameter.dt.Rows[InsertPos + 1][7] = pointF.X.ToString("f3");
                                            global.leftParameter.dt.Rows[InsertPos + 1][8] = pointF.Y.ToString("f3");
                                            Btn_Program2_Click(sender, e);
                                        }
                                        break;
                                }


                                if (PathTypeStep == 1)
                                    RefreshDataGridFun();
                            }
                            catch (Exception ex)
                            {
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("插入操作异常，异常详细信息：") + ex.Message, MessageButton.Yes, MessageLevel.Warn);
                                return;
                            }

                            break;
                        case 6:
                            global.leftParameter.KeySt = 1;
                            break;
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    float curpos = 0;
                    int nAxis = 0;
                    PointF pointF = new PointF();
                    int PathType = 0;
                    switch (global.leftParameter.BtSt)
                    {

                        case 1:
                            try
                            {
                                curpos = 0;
                                nAxis = global.CurrCut.AxisX;

                                global.motion.GetPosition(nAxis, ref curpos, ref err);
                                pointF.X = curpos - global.rightParameter.BaseMarkPoint1[MSINDEX].X;
                                nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                global.motion.GetPosition(nAxis, ref curpos, ref err);
                                pointF.Y = curpos - global.rightParameter.BaseMarkPoint1[MSINDEX].Y;

                                if (MainWindow.cameraPage.EnableCursor)
                                {
                                    System.Windows.Point point = MainWindow.cameraPage.GetMousePos();
                                    pointF.X = pointF.X + (float)point.X;
                                    pointF.Y = pointF.Y + (float)point.Y;
                                }


                                System.Windows.Point point1 = MainWindow.cameraPage.GetMousePos();
                                PointF PT1 = MainWindow.cameraPage.GetCurrMousePos();
                                if (Cb_VisionCutCheck.IsChecked.Value)
                                {
                                    PathType = 100;
                                    if (PathTypeStep >= 1)
                                        PathTypeStep = 0;
                                    Cb_PlungeCutCheck.IsChecked = false;
                                    Cb_BackCutCheck.IsChecked = false;
                                    Cb_Return.IsChecked = false;
                                    Cb_Again.IsChecked = false;
                                }
                                else
                                {
                                    if (Rb_Path1.IsChecked.Value)
                                    {
                                        PathType = 1;
                                        if (PathTypeStep >= 2)
                                            PathTypeStep = 0;
                                    }
                                    else if (Rb_Path2.IsChecked.Value)
                                    {
                                        PathType = 2;
                                        if (PathTypeStep >= 1)
                                            PathTypeStep = 0;
                                        Cb_PlungeCutCheck.IsChecked = false;
                                        Cb_BackCutCheck.IsChecked = false;
                                        Cb_Return.IsChecked = false;
                                        Cb_Again.IsChecked = false;
                                    }
                                    else if (Rb_Path3.IsChecked.Value)
                                    {
                                        PathType = 3;
                                        if (PathTypeStep >= 3)
                                            PathTypeStep = 0;
                                    }
                                    else if (Rb_Path4.IsChecked.Value)
                                    {
                                        PathType = 4;
                                        if (PathTypeStep >= 3)
                                            PathTypeStep = 0;
                                    }
                                    else if (Rb_Path5.IsChecked.Value)
                                    {
                                        PathType = 5;
                                        if (PathTypeStep >= 3)
                                            PathTypeStep = 0;
                                    }
                                    else if (Rb_Path6.IsChecked.Value)
                                    {
                                        PathType = 6;
                                        if (PathTypeStep >= 4)
                                            PathTypeStep = 0;
                                    }
                                }
                                if (OldPathType != PathType)
                                {
                                    PathTypeStep = 0;
                                    OldPathType = PathType;
                                }
                                //20260525

                                if (PathType == 1)  //目前只支持线
                                {
                                    PointF rstP1 = new PointF(); PointF rstP2 = new PointF(); PointF Pt = new PointF();
                                    float distT = 0;

                                    int index = 0;
                                    if (PathTypeStep == 0) index = global.rightParameter.dt.Rows.Count + 1;
                                    //else index = global.leftParameter.dt.Rows.Count - 1;
                                    MainWindow.cameraPage.Dispatcher.BeginInvoke(new Action(() =>
                                    {

                                        MainWindow.cameraPage.ShowEdgeLine(rstP1, rstP2, false);

                                    }));
                                    if (useEgeOffset)
                                    {
                                        if (global.rightParameter.SearchForOffsetStart == null) global.rightParameter.SearchForOffsetStart = new Dictionary<string, EdgeSearchPar>();
                                        if (global.rightParameter.SearchForOffsetEnd == null) global.rightParameter.SearchForOffsetEnd = new Dictionary<string, EdgeSearchPar>();



                                        Pt = MainWindow.cameraPage.GetCurrMousePos();
                                        EdgeSearchPar par = new EdgeSearchPar();
                                        double xof = global.CameraView_Width / (float)MainWindow.cameraPage.canvas.Width; double yof = global.CameraView_Height / (float)MainWindow.cameraPage.canvas.Height;
                                        PointF mouseHW = new PointF((float)(global.MouseWidth * xof), (float)(global.MouseHeight * yof));
                                        par.ini(); par.pixPoint = Pt; par.roiWidthHeight = mouseHW;
                                        Bitmap bitmap = null;
                                        //if (global.LPlat.PlatName == 1)
                                        //    MainWindow.cameraPage.GetHobjectImage(global.LPlat.PlatName, ref bitmap);
                                        //else
                                        MainWindow.cameraPage.GetHobjectImage(global.RPlat.PlatName, ref bitmap);
                                        float distP = (float)MainWindow.cameraPage.ProcessEdgeOffset(bitmap, ref par, true, true, ref rstP1, ref rstP2);
                                        if (distP == 99999)
                                        {
                                            MessageBox.Show(Lang.T("找板边失败，请重新选取切割位"));
                                            return;
                                        }

                                        if (par.searchIndex == 1) distT = distP * global.systemParameter.ResolutionY; else distT = distP * global.systemParameter.ResolutionX;
                                        par.stdDistance = distT;
                                        if (global.rightParameter.SearchForOffsetStart.ContainsKey(index.ToString())) global.rightParameter.SearchForOffsetStart.Remove(index.ToString());
                                        if (global.rightParameter.SearchForOffsetEnd.ContainsKey(index.ToString())) global.rightParameter.SearchForOffsetEnd.Remove(index.ToString());
                                        if (PathTypeStep == 0) global.rightParameter.SearchForOffsetStart.Add(index.ToString(), par);
                                        else if (PathTypeStep == 1) global.rightParameter.SearchForOffsetEnd.Add(index.ToString(), par);

                                        MainWindow.cameraPage.Dispatcher.BeginInvoke(new Action(() =>
                                        {

                                            MainWindow.cameraPage.ShowEdgeLine(rstP1, rstP2, true);

                                        }));
                                    }
                                }
                                PathTypeStep++;

                                string pattern = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck.IsChecked, (bool)Cb_BackCutCheck.IsChecked,
                                   (bool)Cb_Return.IsChecked, (bool)Cb_Again.IsChecked, (bool)Cb_VisionCutCheck.IsChecked);


                                if ((bool)Rb_2Saw.IsChecked)
                                {
                                    angle = Convert.ToInt32(Cb_AngleSelect.Text);
                                    if (PathType == 1 && PathTypeStep == 2)
                                    {
                                        //判断坐标制作方向是否准确
                                        if (angle == 90)
                                        {
                                            if (global.systemParameter.CuttingDirection)
                                            {
                                                float y = Convert.ToSingle(global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][4]);
                                                if (global.systemParameter.BottomToTop && (y < pointF.Y))
                                                {
                                                    DeletePath(global.CurrPlat.PlatName, global.rightParameter.dt.Rows.Count - 1);
                                                    //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                                    return;
                                                }

                                                if (global.systemParameter.TopToBottom && (y > pointF.Y))
                                                {
                                                    DeletePath(global.CurrPlat.PlatName, global.rightParameter.dt.Rows.Count - 1);
                                                    //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                                    return;
                                                }
                                            }

                                            float x = Convert.ToSingle(global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][3]);
                                            if (Math.Abs(x - pointF.X) > 2)
                                            {
                                                DeletePath(global.CurrPlat.PlatName, global.rightParameter.dt.Rows.Count - 1);
                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点X轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.Warn);
                                                return;
                                            }

                                            //if (global.systemParameter.spindlesType == SpindlesType.Saw)
                                            //{
                                            //    float Y = Convert.ToSingle(global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][4]);
                                            //    if (Math.Abs(Y - pointF.Y) > 2)
                                            //    {
                                            //        DeletePath(global.CurrPlat.PlatName, global.rightParameter.dt.Rows.Count - 1);
                                            //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                            //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.Warn);
                                            //        return;
                                            //    }
                                            //}
                                            //else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                                            //{
                                            //    float x = Convert.ToSingle(global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][3]);
                                            //    if (Math.Abs(x - pointF.X) > 2)
                                            //    {
                                            //        DeletePath(global.CurrPlat.PlatName, global.rightParameter.dt.Rows.Count - 1);
                                            //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                                            //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.Warn);
                                            //        return;
                                            //    }
                                            //}
                                        }
                                        else
                                        {
                                            if (global.systemParameter.CuttingDirection)
                                            {
                                                float x = Convert.ToSingle(global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][3]);
                                                if (global.systemParameter.LeftToRight && (x > pointF.X))
                                                {
                                                    //删除当前错误记录
                                                    DeletePath(global.CurrPlat.PlatName, global.rightParameter.dt.Rows.Count - 1);
                                                    MessageBox.Show(Lang.T("档案制作有误，切割方向不对请确认！"));
                                                    return;
                                                }

                                                if (global.systemParameter.RightToLeft && (x < pointF.X))
                                                {
                                                    //删除当前错误记录
                                                    DeletePath(global.CurrPlat.PlatName, global.rightParameter.dt.Rows.Count - 1);
                                                    //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                                    return;
                                                }
                                            }

                                            float Y = Convert.ToSingle(global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][4]);
                                            if (Math.Abs(Y - pointF.Y) > 2)
                                            {
                                                DeletePath(global.CurrPlat.PlatName, global.rightParameter.dt.Rows.Count - 1);
                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点Y轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.Warn);
                                                return;
                                            }


                                            //if (global.systemParameter.spindlesType == SpindlesType.Saw)
                                            //{
                                            //    float x = Convert.ToSingle(global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][3]);
                                            //    if (Math.Abs(x - pointF.X) > 2)
                                            //    {
                                            //        DeletePath(global.CurrPlat.PlatName, global.rightParameter.dt.Rows.Count - 1);
                                            //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                                            //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.Warn);
                                            //        return;
                                            //    }
                                            //}
                                            //else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                                            //{
                                            //    float Y = Convert.ToSingle(global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][4]);
                                            //    if (Math.Abs(Y - pointF.Y) > 2)
                                            //    {
                                            //        DeletePath(global.CurrPlat.PlatName, global.rightParameter.dt.Rows.Count - 1);
                                            //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                            //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.Warn);
                                            //        return;
                                            //    }
                                            //}
                                        }
                                    }

                                }
                                int cutter = 0;
                                if ((bool)Rb_1Mill.IsChecked)
                                {
                                    cutter = (int)CutterType.Milling;
                                }
                                if ((bool)Rb_2Saw.IsChecked)
                                {
                                    cutter = (int)CutterType.Saw;
                                }



                                //20260525
                                if (PathType == 1)  //目前只支持线
                                {
                                    PointF rstP1 = new PointF(); PointF rstP2 = new PointF(); PointF Pt = new PointF();
                                    float distT = 0;
                                    if (useAutoCutPt)
                                    {
                                        float dim = global.systemParameter.CutterDiameter;


                                        Pt = MainWindow.cameraPage.GetCurrMousePos();


                                        EdgeSearchPar par = new EdgeSearchPar();
                                        double xof = global.CameraView_Width / (float)MainWindow.cameraPage.canvas.Width; double yof = global.CameraView_Height / (float)MainWindow.cameraPage.canvas.Height;
                                        PointF mouseHW = new PointF((float)(global.MouseWidth * xof), (float)(global.MouseHeight * yof));
                                        par.ini(); par.pixPoint = Pt; par.roiWidthHeight = mouseHW;
                                        Bitmap bitmap = null;
                                        //if (global.LPlat.PlatName == 1)
                                        //    MainWindow.cameraPage.GetHobjectImage(global.LPlat.PlatName, ref bitmap);
                                        //else
                                        MainWindow.cameraPage.GetHobjectImage(global.RPlat.PlatName, ref bitmap);

                                        float distP = (float)MainWindow.cameraPage.ProcessEdgeOffset(bitmap, ref par, true, false, ref rstP1, ref rstP2);
                                        float offset = 0;
                                        if (distP == 99999) distP = 0;
                                        switch (par.searchIndex)
                                        {
                                            case 0:
                                                distT = distP * global.systemParameter.ResolutionY;
                                                offset = dim / 2 - distT;
                                                pointF.Y += offset;
                                                break;
                                            case 1:
                                                distT = distP * global.systemParameter.ResolutionY;
                                                offset = dim / 2 - distT;
                                                pointF.Y -= offset;
                                                break;
                                            case 2:
                                                distT = distP * global.systemParameter.ResolutionX;
                                                offset = dim / 2 - distT;
                                                pointF.X += offset;
                                                break;
                                            case 3:
                                                distT = distP * global.systemParameter.ResolutionX;
                                                offset = dim / 2 - distT;
                                                pointF.X -= offset;
                                                break;




                                        }
                                        if (distP > 0)
                                            MainWindow.cameraPage.Dispatcher.BeginInvoke(new Action(() =>
                                            {

                                                MainWindow.cameraPage.ShowEdgeLine(rstP1, rstP2, true);

                                            }));


                                    }
                                }


                                AddPathDataFun(pointF, PathType, PathTypeStep, pattern, angle, cutter);
                                //20260525
                                int count = global.rightParameter.dt.Rows.Count;
                                if (useEgeOffset && PathType == 1) global.rightParameter.dt.Rows[count - 1][17] = true;
                                else global.rightParameter.dt.Rows[count - 1][17] = false;


                                if (PathTypeStep == 2 && PathType != 4 && PathType != 5)
                                {
                                    Cb_PlungeCutCheck.IsChecked = false;
                                    Cb_BackCutCheck.IsChecked = false;
                                    Cb_Return.IsChecked = false;
                                    Cb_Again.IsChecked = false;
                                }
                                if (PathTypeStep == 3)
                                {
                                    Cb_PlungeCutCheck.IsChecked = false;
                                    Cb_BackCutCheck.IsChecked = false;
                                    Cb_Return.IsChecked = false;
                                    Cb_Again.IsChecked = false;
                                }

                            }
                            catch (Exception ex)
                            {
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("新增操作异常，异常详细信息：") + ex.Message, MessageButton.Yes, MessageLevel.Warn);
                                return;
                            }
                            break;
                        case 2:
                            try
                            {
                                curpos = 0;
                                nAxis = global.CurrCut.AxisX;
                                global.motion.GetPosition(nAxis, ref curpos, ref err);
                                //zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                                pointF.X = curpos - global.rightParameter.BaseMarkPoint1[MSINDEX].X;
                                nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                global.motion.GetPosition(nAxis, ref curpos, ref err);
                                //zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                                pointF.Y = curpos - global.rightParameter.BaseMarkPoint1[MSINDEX].Y;
                                if (MainWindow.cameraPage.EnableCursor)
                                {
                                    System.Windows.Point point = MainWindow.cameraPage.GetMousePos();
                                    pointF.X = pointF.X + (float)point.X;
                                    pointF.Y = pointF.Y + (float)point.Y;
                                }

                                if (Rb_Path1.IsChecked.Value)
                                {
                                    PathType = 1;
                                    if (PathTypeStep >= 2)
                                        PathTypeStep = 0;
                                }
                                else if (Rb_Path2.IsChecked.Value)
                                {
                                    PathType = 2;
                                    if (PathTypeStep >= 1)
                                        PathTypeStep = 0;
                                }
                                else if (Rb_Path3.IsChecked.Value)
                                {
                                    PathType = 3;
                                    if (PathTypeStep >= 3)
                                        PathTypeStep = 0;
                                }
                                else if (Rb_Path4.IsChecked.Value)
                                {
                                    PathType = 4;
                                    if (PathTypeStep >= 3)
                                        PathTypeStep = 0;
                                }
                                else if (Rb_Path5.IsChecked.Value)
                                {
                                    PathType = 5;
                                    if (PathTypeStep >= 3)
                                        PathTypeStep = 0;
                                }
                                else if (Rb_Path6.IsChecked.Value)
                                {
                                    PathType = 6;
                                    if (PathTypeStep >= 4)
                                        PathTypeStep = 0;
                                }

                                if (OldPathType != PathType)
                                {
                                    PathTypeStep = 0;
                                    OldPathType = PathType;
                                }
                                PathTypeStep++;
                                switch (PathType)
                                {
                                    case 1:
                                        if (PathTypeStep == 1)
                                        {
                                            global.rightParameter.dt.Rows[InsertPos - 1][3] = pointF.X.ToString("f3");
                                            global.rightParameter.dt.Rows[InsertPos - 1][4] = pointF.Y.ToString("f3");
                                        }
                                        else
                                        {

                                            global.rightParameter.dt.Rows[InsertPos - 1][7] = pointF.X.ToString("f3");
                                            global.rightParameter.dt.Rows[InsertPos - 1][8] = pointF.Y.ToString("f3");

                                            if ((bool)Rb_2Saw.IsChecked)
                                            {
                                                angle = Convert.ToInt32(Cb_AngleSelect.Text);
                                                if (PathType == 1 && PathTypeStep == 2)
                                                {
                                                    //判断坐标制作方向是否准确
                                                    if (angle == 90)
                                                    {
                                                        if (global.systemParameter.CuttingDirection)
                                                        {
                                                            float y = Convert.ToSingle(global.rightParameter.dt.Rows[InsertPos - 1][4]);
                                                            if (global.systemParameter.BottomToTop && (y < pointF.Y))
                                                            {
                                                                DeletePath(global.CurrPlat.PlatName, InsertPos - 1);
                                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                                                Btn_Program2_Click(sender, e);
                                                                return;
                                                            }

                                                            if (global.systemParameter.TopToBottom && (y > pointF.Y))
                                                            {
                                                                DeletePath(global.CurrPlat.PlatName, InsertPos - 1);
                                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                                                Btn_Program2_Click(sender, e);
                                                                return;
                                                            }
                                                        }

                                                        float x = Convert.ToSingle(global.rightParameter.dt.Rows[InsertPos - 1][3]);
                                                        if (Math.Abs(x - pointF.X) > 2)
                                                        {
                                                            DeletePath(global.CurrPlat.PlatName, InsertPos - 1);
                                                            //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                                                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点X轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.Warn);
                                                            Btn_Program2_Click(sender, e);
                                                            return;
                                                        }

                                                        //if (global.systemParameter.spindlesType == SpindlesType.Saw)
                                                        //{
                                                        //    float Y = Convert.ToSingle(global.rightParameter.dt.Rows[InsertPos - 1][4]);
                                                        //    if (Math.Abs(Y - pointF.Y) > 2)
                                                        //    {
                                                        //        DeletePath(global.CurrPlat.PlatName, InsertPos - 1);
                                                        //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                                        //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.Warn);
                                                        //        Btn_Program2_Click(sender, e);
                                                        //        return;
                                                        //    }
                                                        //}
                                                        //else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                                                        //{
                                                        //    float x = Convert.ToSingle(global.rightParameter.dt.Rows[InsertPos - 1][3]);
                                                        //    if (Math.Abs(x - pointF.X) > 2)
                                                        //    {
                                                        //        DeletePath(global.CurrPlat.PlatName, InsertPos - 1);
                                                        //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                                                        //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.Warn);
                                                        //        Btn_Program2_Click(sender, e);
                                                        //        return;
                                                        //    }
                                                        //}
                                                    }
                                                    else
                                                    {
                                                        if (global.systemParameter.CuttingDirection)
                                                        {
                                                            float x = Convert.ToSingle(global.rightParameter.dt.Rows[InsertPos - 1][3]);
                                                            if (global.systemParameter.LeftToRight && (x > pointF.X))
                                                            {
                                                                //删除当前错误记录
                                                                DeletePath(global.CurrPlat.PlatName, InsertPos - 1);
                                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                                                Btn_Program2_Click(sender, e);
                                                                return;
                                                            }

                                                            if (global.systemParameter.RightToLeft && (x < pointF.X))
                                                            {
                                                                //删除当前错误记录
                                                                DeletePath(global.CurrPlat.PlatName, InsertPos - 1);
                                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                                                Btn_Program2_Click(sender, e);
                                                                return;
                                                            }
                                                        }

                                                        float Y = Convert.ToSingle(global.rightParameter.dt.Rows[InsertPos - 1][4]);
                                                        if (Math.Abs(Y - pointF.Y) > 2)
                                                        {
                                                            DeletePath(global.CurrPlat.PlatName, InsertPos - 1);
                                                            //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点Y轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.Warn);
                                                            Btn_Program2_Click(sender, e);
                                                            return;
                                                        }

                                                        //if (global.systemParameter.spindlesType == SpindlesType.Saw)
                                                        //{
                                                        //    float x = Convert.ToSingle(global.rightParameter.dt.Rows[InsertPos - 1][3]);
                                                        //    if (Math.Abs(x - pointF.X) > 2)
                                                        //    {
                                                        //        DeletePath(global.CurrPlat.PlatName, InsertPos - 1);
                                                        //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                                                        //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.Warn);
                                                        //        Btn_Program2_Click(sender, e);
                                                        //        return;
                                                        //    }
                                                        //}
                                                        //else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                                                        //{
                                                        //    float Y = Convert.ToSingle(global.rightParameter.dt.Rows[InsertPos - 1][4]);
                                                        //    if (Math.Abs(Y - pointF.Y) > 2)
                                                        //    {
                                                        //        DeletePath(global.CurrPlat.PlatName, InsertPos - 1);
                                                        //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                                        //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.Warn);
                                                        //        Btn_Program2_Click(sender, e);
                                                        //        return;
                                                        //    }
                                                        //}
                                                    }
                                                }

                                            }
                                            Btn_Program2_Click(sender, e);
                                        }
                                        break;
                                    case 2:
                                        if (PathTypeStep == 1)
                                        {
                                            //Uri uri = new Uri("/Image/PathTypeImage2.png", UriKind.Relative);
                                            //BitmapImage bmp = new System.Windows.Media.Imaging.BitmapImage(uri);
                                            //global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), System.Windows.Application.Current.Resources["POINT"] as string, "00", pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", "10", "20", PathType);
                                            global.rightParameter.dt.Rows[InsertPos - 1][3] = pointF.X.ToString("f3");
                                            global.rightParameter.dt.Rows[InsertPos - 1][4] = pointF.Y.ToString("f3");
                                            Btn_Program2_Click(sender, e);
                                        }
                                        break;
                                    case 3:
                                        if (PathTypeStep == 1)
                                        {
                                            //Uri uri = new Uri("/Image/PathTypeImage31.png", UriKind.Relative);
                                            //BitmapImage bmp = new System.Windows.Media.Imaging.BitmapImage(uri);
                                            //global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), System.Windows.Application.Current.Resources["L_TYPE_1"] as string, "00", pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", "10", "20", PathType);
                                            global.rightParameter.dt.Rows[InsertPos - 1][3] = pointF.X.ToString("f3");
                                            global.rightParameter.dt.Rows[InsertPos - 1][4] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 2)
                                        {
                                            //global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][7] = pointF.X.ToString("f3");
                                            //global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][8] = pointF.Y.ToString("f3");
                                            global.rightParameter.dt.Rows[InsertPos - 1][7] = pointF.X.ToString("f3");
                                            global.rightParameter.dt.Rows[InsertPos - 1][8] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 3)
                                        {
                                            //Uri uri = new Uri("/Image/PathTypeImage32.png", UriKind.Relative);
                                            //BitmapImage bmp = new System.Windows.Media.Imaging.BitmapImage(uri);
                                            //global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), System.Windows.Application.Current.Resources["L_TYPE_2"] as string, "00", global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][7], global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][8], "", "", pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "10", "20", PathType);
                                            global.rightParameter.dt.Rows[InsertPos][3] = global.rightParameter.dt.Rows[InsertPos - 1][7];
                                            global.rightParameter.dt.Rows[InsertPos][4] = global.rightParameter.dt.Rows[InsertPos - 1][8];
                                            global.rightParameter.dt.Rows[InsertPos][7] = pointF.X.ToString("f3");
                                            global.rightParameter.dt.Rows[InsertPos][8] = pointF.Y.ToString("f3");
                                            Btn_Program2_Click(sender, e);
                                        }
                                        break;
                                    case 4:
                                        if (PathTypeStep == 1)
                                        {
                                            //Uri uri = new Uri("/Image/PathTypeImage4.png", UriKind.Relative);
                                            //BitmapImage bmp = new System.Windows.Media.Imaging.BitmapImage(uri);
                                            //global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), System.Windows.Application.Current.Resources["ARC"] as string, "00", pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", "10", "20", PathType);
                                            global.rightParameter.dt.Rows[InsertPos - 1][3] = pointF.X.ToString("f3");
                                            global.rightParameter.dt.Rows[InsertPos - 1][4] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 2)
                                        {
                                            //global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][5] = pointF.X.ToString("f3");
                                            //global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][6] = pointF.Y.ToString("f3");
                                            global.rightParameter.dt.Rows[InsertPos - 1][5] = pointF.X.ToString("f3");
                                            global.rightParameter.dt.Rows[InsertPos - 1][6] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 3)
                                        {
                                            //global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][7] = pointF.X.ToString("f3");
                                            //global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][8] = pointF.Y.ToString("f3");
                                            global.rightParameter.dt.Rows[InsertPos - 1][7] = pointF.X.ToString("f3");
                                            global.rightParameter.dt.Rows[InsertPos - 1][8] = pointF.Y.ToString("f3");
                                            Btn_Program2_Click(sender, e);
                                        }
                                        break;
                                    case 5:
                                        if (PathTypeStep == 1)
                                        {
                                            //Uri uri = new Uri("/Image/PathTypeImage5.png", UriKind.Relative);
                                            //BitmapImage bmp = new System.Windows.Media.Imaging.BitmapImage(uri);
                                            //global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), System.Windows.Application.Current.Resources["CIRCLE"] as string, "00", pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", "10", "20", PathType);
                                            global.rightParameter.dt.Rows[InsertPos - 1][3] = pointF.X.ToString("f3");
                                            global.rightParameter.dt.Rows[InsertPos - 1][4] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 2)
                                        {
                                            //global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][5] = pointF.X.ToString("f3");
                                            //global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][6] = pointF.Y.ToString("f3");
                                            global.rightParameter.dt.Rows[InsertPos - 1][5] = pointF.X.ToString("f3");
                                            global.rightParameter.dt.Rows[InsertPos - 1][6] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 3)
                                        {
                                            //global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][7] = pointF.X.ToString("f3");
                                            //global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][8] = pointF.Y.ToString("f3");
                                            global.rightParameter.dt.Rows[InsertPos - 1][7] = pointF.X.ToString("f3");
                                            global.rightParameter.dt.Rows[InsertPos - 1][8] = pointF.Y.ToString("f3");
                                            Btn_Program2_Click(sender, e);
                                        }
                                        break;
                                    case 6:
                                        if (PathTypeStep == 1)
                                        {
                                            //Uri uri = new Uri("/Image/PathTypeImage61.png", UriKind.Relative);
                                            //BitmapImage bmp = new System.Windows.Media.Imaging.BitmapImage(uri);
                                            //global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), System.Windows.Application.Current.Resources["U_TYPE_1"] as string, "00", pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", "10", "20", PathType);
                                            global.rightParameter.dt.Rows[InsertPos - 1][3] = pointF.X.ToString("f3");
                                            global.rightParameter.dt.Rows[InsertPos - 1][4] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 2)
                                        {
                                            //global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][7] = pointF.X.ToString("f3");
                                            //global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][8] = pointF.Y.ToString("f3");
                                            global.rightParameter.dt.Rows[InsertPos - 1][7] = pointF.X.ToString("f3");
                                            global.rightParameter.dt.Rows[InsertPos - 1][8] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 3)
                                        {
                                            //Uri uri = new Uri("/Image/PathTypeImage62.png", UriKind.Relative);
                                            //BitmapImage bmp = new System.Windows.Media.Imaging.BitmapImage(uri);
                                            //global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), System.Windows.Application.Current.Resources["U_TYPE_2"] as string, "00", global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][7], global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][8], "", "", pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "10", "20", PathType);
                                            global.rightParameter.dt.Rows[InsertPos][3] = global.rightParameter.dt.Rows[InsertPos - 1][7];
                                            global.rightParameter.dt.Rows[InsertPos][4] = global.rightParameter.dt.Rows[InsertPos - 1][8];
                                            global.rightParameter.dt.Rows[InsertPos][7] = pointF.X.ToString("f3");
                                            global.rightParameter.dt.Rows[InsertPos][8] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 4)
                                        {
                                            //Uri uri = new Uri("/Image/PathTypeImage63.png", UriKind.Relative);
                                            //BitmapImage bmp = new System.Windows.Media.Imaging.BitmapImage(uri);
                                            //global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), System.Windows.Application.Current.Resources["U_TYPE_3"] as string, "00", global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][7], global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][8], "", "", pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "10", "20", PathType);
                                            global.rightParameter.dt.Rows[InsertPos + 1][3] = global.rightParameter.dt.Rows[InsertPos][7];
                                            global.rightParameter.dt.Rows[InsertPos + 1][4] = global.rightParameter.dt.Rows[InsertPos][8];
                                            global.rightParameter.dt.Rows[InsertPos + 1][7] = pointF.X.ToString("f3");
                                            global.rightParameter.dt.Rows[InsertPos + 1][8] = pointF.Y.ToString("f3");
                                            Btn_Program2_Click(sender, e);
                                        }
                                        break;
                                }
                                if (PathTypeStep == 1)
                                    RefreshDataGridFun();
                            }
                            catch (Exception ex)
                            {
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("插入操作异常，异常详细信息：") + ex.Message, MessageButton.Yes, MessageLevel.Warn);
                                return;
                            }
                            break;
                        case 6:
                            global.rightParameter.KeySt = 1;
                            break;
                    }
                }
                global.CameraCanvasClick = false;
            }
            else if (e.Key == Key.Left && Keyboard.Modifiers == ModifierKeys.Shift)
            {
                global.CameraCanvasClick = true;
                e.Handled = true;
                if (CTIME[0])
                {
                    dtPress[0] = DateTime.Now;
                    CTIME[0] = false;
                }
                //DateTime dt2 = DateTime.Now;
                //TimeSpan ts = dt2.Subtract(dt1);
                TimeSpan ts = DateTime.Now.Subtract(dtPress[0]);
                if (ts.TotalMilliseconds > 800)
                {
                    KEYPRESS[0] = false;

                    if (global.CurrPlat.PlatName == 1 || global.CurrPlat.PlatName == 2)
                    {
                        try
                        {
                            int nAxis = global.CurrCut.AxisX;
                            AxisParameter parameter = new AxisParameter();
                            parameter.speed = 4f;
                            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                            {
                                if (global.CurrCut.CutIndex == 1)
                                {
                                    global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                                }
                                else
                                {
                                    global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                                }
                            }
                            else
                            {
                                global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                            }


                        }
                        catch
                        {
                            MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
            else if (e.Key == Key.Right && Keyboard.Modifiers == ModifierKeys.Shift)
            {
                global.CameraCanvasClick = true;
                e.Handled = true;
                if (CTIME[1])
                {
                    dtPress[1] = DateTime.Now;
                    CTIME[1] = false;
                }
                //DateTime dt2 = DateTime.Now;
                //TimeSpan ts = dt2.Subtract(dt1);
                TimeSpan ts = DateTime.Now.Subtract(dtPress[1]);
                if (ts.TotalMilliseconds > 800)
                {
                    KEYPRESS[1] = false;

                    if (global.CurrPlat.PlatName == 1 || global.CurrPlat.PlatName == 2)
                    {
                        try
                        {
                            int nAxis = global.CurrCut.AxisX;
                            AxisParameter parameter = new AxisParameter();
                            parameter.speed = 4f;
                            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                            {
                                if (global.CurrCut.CutIndex == 1)
                                {
                                    global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                                }
                                else
                                {
                                    global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                                }
                            }
                            else
                            {
                                global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                            }
                        }
                        catch
                        {
                            MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
            else if (e.Key == Key.Up && Keyboard.Modifiers == ModifierKeys.Shift)
            {
                global.CameraCanvasClick = true;
                e.Handled = true;
                if (CTIME[2])
                {
                    dtPress[2] = DateTime.Now;
                    CTIME[2] = false;
                }
                //DateTime dt2 = DateTime.Now;
                //TimeSpan ts = dt2.Subtract(dt1);
                TimeSpan ts = DateTime.Now.Subtract(dtPress[2]);
                if (ts.TotalMilliseconds > 800)
                {
                    KEYPRESS[2] = false;

                    if (global.CurrPlat.PlatName == 1)
                    {
                        try
                        {
                            int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            AxisParameter parameter = new AxisParameter();
                            parameter.speed = 2f;
                            global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                        }
                        catch
                        {
                            MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        try
                        {
                            int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 2f;
                                global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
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
                }
            }
            else if (e.Key == Key.Down && Keyboard.Modifiers == ModifierKeys.Shift)
            {
                global.CameraCanvasClick = true;
                e.Handled = true;
                if (CTIME[3])
                {
                    dtPress[3] = DateTime.Now;
                    CTIME[3] = false;
                }
                //DateTime dt2 = DateTime.Now;
                //TimeSpan ts = dt2.Subtract(dt1);
                TimeSpan ts = DateTime.Now.Subtract(dtPress[3]);
                if (ts.TotalMilliseconds > 800)
                {
                    KEYPRESS[3] = false;

                    if (global.CurrPlat.PlatName == 1)
                    {
                        try
                        {
                            int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 2f;
                                global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);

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
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        try
                        {
                            int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 2f;
                                global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);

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
                }
            }
            else if (e.Key == Key.Left)
            {
                global.CameraCanvasClick = true;
                e.Handled = true;
                if (CTIME[4])
                {
                    dtPress[4] = DateTime.Now;
                    CTIME[4] = false;
                }
                //DateTime dt2 = DateTime.Now;
                //TimeSpan ts = dt2.Subtract(dt1);
                TimeSpan ts = DateTime.Now.Subtract(dtPress[4]);
                if (ts.TotalMilliseconds > 800)
                {
                    KEYPRESS[4] = false;

                    if (global.CurrPlat.PlatName == 1 || global.CurrPlat.PlatName == 2)
                    {
                        try
                        {
                            int nAxis = global.CurrCut.AxisX;
                            //int dir = -1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 2f;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    if (global.CurrCut.CutIndex == 1)
                                    {
                                        global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                                    }
                                    else
                                    {
                                        global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                                    }
                                }
                                else
                                {
                                    global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                                }
                            }
                            else
                            {
                                //MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("未连接控制器！\r\n请重新连接。"), MessageButton.Yes, MessageLevel.Error);
                            }
                        }
                        catch
                        {
                            //MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Z轴异常！\r\n请检查参数。"), MessageButton.Yes, MessageLevel.Error);
                        }
                    }
                }
                else
                {
                    try
                    {
                        KEYPRESS[4] = false;
                        int nAxis = global.CurrCut.AxisX;
                        AxisParameter parameter = new AxisParameter();
                        parameter.speed = 10f;
                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                        {
                            if (global.CurrCut.CutIndex == 1)
                            {
                                global.motion.Move(nAxis, parameter, -0.01f, false, ref err);
                            }
                            else
                            {
                                global.motion.Move(nAxis, parameter, 0.01f, false, ref err);
                            }
                        }
                        else
                        {
                            global.motion.Move(nAxis, parameter, -0.01f, false, ref err);
                        }

                    }
                    catch
                    {
                        //MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Z轴异常！\r\n请检查参数。"), MessageButton.Yes, MessageLevel.Error);
                    }

                }
            }
            else if (e.Key == Key.Right)
            {
                global.CameraCanvasClick = true;
                e.Handled = true;
                if (CTIME[5])
                {
                    dtPress[5] = DateTime.Now;
                    CTIME[5] = false;
                }
                //DateTime dt2 = DateTime.Now;
                //TimeSpan ts = dt2.Subtract(dt1);
                TimeSpan ts = DateTime.Now.Subtract(dtPress[5]);
                if (ts.TotalMilliseconds > 800)
                {
                    KEYPRESS[5] = false;

                    if (global.CurrPlat.PlatName == 1 || global.CurrPlat.PlatName == 2)
                    {
                        try
                        {
                            int nAxis = global.CurrCut.AxisX;
                            //int dir = 1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 2f;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    if (global.CurrCut.CutIndex == 1)
                                    {
                                        global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                                    }
                                    else
                                    {
                                        global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                                    }
                                }
                                else
                                {
                                    global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                                }
                            }
                            else
                            {
                                //MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("未连接控制器！\r\n请重新连接。"), MessageButton.Yes, MessageLevel.Error);
                            }
                        }
                        catch
                        {
                            //MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Z轴异常！\r\n请检查参数。"), MessageButton.Yes, MessageLevel.Error);
                        }
                    }
                }
                else
                {
                    try
                    {
                        KEYPRESS[5] = false;
                        int nAxis = global.CurrCut.AxisX;
                        AxisParameter parameter = new AxisParameter();
                        parameter.speed = 10f;
                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                        {
                            if (global.CurrCut.CutIndex == 1)
                            {
                                global.motion.Move(nAxis, parameter, 0.01f, false, ref err);
                            }
                            else
                            {
                                global.motion.Move(nAxis, parameter, -0.01f, false, ref err);
                            }
                        }
                        else
                        {
                            global.motion.Move(nAxis, parameter, 0.01f, false, ref err);
                        }

                    }
                    catch
                    {
                        //MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Z轴异常！\r\n请检查参数。"), MessageButton.Yes, MessageLevel.Error);
                    }
                }
            }
            else if (e.Key == Key.Up)
            {
                global.CameraCanvasClick = true;
                e.Handled = true;
                if (CTIME[6])
                {
                    dtPress[6] = DateTime.Now;
                    CTIME[6] = false;
                }
                //DateTime dt2 = DateTime.Now;
                //TimeSpan ts = dt2.Subtract(dt1);
                TimeSpan ts = DateTime.Now.Subtract(dtPress[6]);
                if (ts.TotalMilliseconds > 800)
                {
                    KEYPRESS[6] = false;

                    if (global.CurrPlat.PlatName == 1)
                    {
                        try
                        {
                            int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            //int dir = -1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 0.5f;
                                global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);

                            }
                            else
                            {
                                //MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("未连接控制器！\r\n请重新连接。"), MessageButton.Yes, MessageLevel.Error);
                            }
                        }
                        catch
                        {
                            //MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Z轴异常！\r\n请检查参数。"), MessageButton.Yes, MessageLevel.Error);
                        }
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        try
                        {
                            int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            //int dir = -1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 0.5f;
                                global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);

                            }
                            else
                            {
                                //MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("未连接控制器！\r\n请重新连接。"), MessageButton.Yes, MessageLevel.Error);
                            }
                        }
                        catch
                        {
                            //MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Z轴异常！\r\n请检查参数。"), MessageButton.Yes, MessageLevel.Error);
                        }
                    }
                }
                else
                {
                    try
                    {
                        KEYPRESS[6] = false;
                        int nAxis = global.CurrCut.AxisY;

                        AxisParameter parameter = new AxisParameter();
                        parameter.speed = 10f;
                        global.motion.Move(nAxis, parameter, -0.01f, false, ref err);

                    }
                    catch
                    {
                        //MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Z轴异常！\r\n请检查参数。"), MessageButton.Yes, MessageLevel.Error);
                    }

                }
            }
            else if (e.Key == Key.Down)
            {
                global.CameraCanvasClick = true;
                e.Handled = true;
                if (CTIME[7])
                {
                    dtPress[7] = DateTime.Now;
                    CTIME[7] = false;
                }
                //DateTime dt2 = DateTime.Now;
                //TimeSpan ts = dt2.Subtract(dt1);
                TimeSpan ts = DateTime.Now.Subtract(dtPress[7]);
                if (ts.TotalMilliseconds > 800)
                {
                    KEYPRESS[7] = false;

                    if (global.CurrPlat.PlatName == 1)
                    {
                        try
                        {
                            int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            //int dir = 1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 0.5f;
                                global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);

                            }
                            else
                            {
                                //MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("未连接控制器！\r\n请重新连接。"), MessageButton.Yes, MessageLevel.Error);
                            }
                        }
                        catch
                        {
                            //MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Z轴异常！\r\n请检查参数。"), MessageButton.Yes, MessageLevel.Error);
                        }
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        try
                        {
                            int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            if (global.motion.Handle != (IntPtr)0)
                            {

                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 0.5f;
                                global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);

                            }
                            else
                            {
                                //MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("未连接控制器！\r\n请重新连接。"), MessageButton.Yes, MessageLevel.Error);
                            }
                        }
                        catch
                        {
                            //MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Z轴异常！\r\n请检查参数。"), MessageButton.Yes, MessageLevel.Error);
                        }
                    }
                }
                else
                {
                    try
                    {
                        int nAxis = global.CurrCut.AxisY;
                        KEYPRESS[7] = false;
                        AxisParameter parameter = new AxisParameter();
                        parameter.speed = 10f;
                        global.motion.Move(nAxis, parameter, 0.01f, false, ref err);

                    }
                    catch
                    {
                        //MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Z轴异常！\r\n请检查参数。"), MessageButton.Yes, MessageLevel.Error);
                    }

                }
            }

        }

        private void Window_PreviewKeyUp(object sender, KeyEventArgs e)
        {
            //if (global.isMouseMoving)
            //{
            //    return;
            //}
            int err = 0;
            if (e.Key == Key.Left && Keyboard.Modifiers == ModifierKeys.Shift)
            {
                //TrimSpeed = 0.01f;
                KEYPRESS[0] = true;
                CTIME[0] = true;
                if (global.CurrPlat.PlatName == 1 || global.CurrPlat.PlatName == 2)
                {
                    int nAxis = global.CurrCut.AxisX;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        //zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
            }
            else if (e.Key == Key.Right && Keyboard.Modifiers == ModifierKeys.Shift)
            {

                //TrimSpeed = 0.01f;
                KEYPRESS[1] = true;
                CTIME[1] = true;
                if (global.CurrPlat.PlatName == 1 || global.CurrPlat.PlatName == 2)
                {
                    int nAxis = global.CurrCut.AxisX;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
            }
            else if (e.Key == Key.Up && Keyboard.Modifiers == ModifierKeys.Shift)
            {
                //TrimSpeed = 0.01f;
                KEYPRESS[2] = true;
                CTIME[2] = true;
                if (global.CurrPlat.PlatName == 1)
                {
                    int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
            }
            else if (e.Key == Key.Down && Keyboard.Modifiers == ModifierKeys.Shift)
            {
                //TrimSpeed = 0.01f;
                KEYPRESS[3] = true;
                CTIME[3] = true;
                if (global.CurrPlat.PlatName == 1)
                {
                    int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
            }
            else if ((e.Key == Key.Left || e.Key == Key.LeftShift))
            {
                //TrimSpeed = 0.01f;
                KEYPRESS[4] = true;
                CTIME[4] = true;
                if (global.CurrPlat.PlatName == 1 || global.CurrPlat.PlatName == 2)
                {
                    int nAxis = global.CurrCut.AxisX;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
            }
            else if ((e.Key == Key.Right || e.Key == Key.RightShift))
            {
                //TrimSpeed = 0.01f;
                KEYPRESS[5] = true;
                CTIME[5] = true;
                if (global.CurrPlat.PlatName == 1 || global.CurrPlat.PlatName == 2)
                {
                    int nAxis = global.CurrCut.AxisX;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
            }
            else if (e.Key == Key.Up)
            {
                //TrimSpeed = 0.01f;
                KEYPRESS[6] = true;
                CTIME[6] = true;
                if (global.CurrPlat.PlatName == 1)
                {
                    int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
            }
            else if (e.Key == Key.Down)
            {
                //TrimSpeed = 0.01f;
                KEYPRESS[7] = true;
                CTIME[7] = true;
                if (global.CurrPlat.PlatName == 1)
                {
                    int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
            }
            else if (e.Key == Key.LeftShift)
            {
                global.motion.StopAll(ref err, 2);
            }
            //if (!Common.Common.IsAnyControlKeyDown1())
            //{
            //    global.isKeyPressing = false;
            //}
            global.CameraCanvasClick = false;
        }


        private void Cb_MarkGroupSelect_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //try
            //{
            //    if (Cb_MarkGroupSelect.SelectedIndex == -1 || string.IsNullOrEmpty(Cb_MarkGroupSelect.Text))
            //        return;
            //    MSINDEX = Cb_MarkGroupSelect.SelectedIndex;
            //    MSELECT = true;
            //    EnabledUI(global.CurrPlat.PlatName, false);
            //    if (global.CurrPlat.PlatName == 1)
            //    {
            //        ds[Convert.ToInt32(Cb_MarkGroupSelect.Text) - 1] = global.leftParameter.dt.Copy();
            //        global.leftParameter.dt = ds[Cb_MarkGroupSelect.SelectedIndex].Copy();
            //        for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
            //            global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
            //        RefreshDataGrid();
            //    }
            //    else if (global.CurrPlat.PlatName == 2)
            //    {
            //        ds[Convert.ToInt32(Cb_MarkGroupSelect.Text) - 1] = global.rightParameter.dt.Copy();
            //        global.rightParameter.dt = ds[Cb_MarkGroupSelect.SelectedIndex].Copy();
            //        for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
            //            global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
            //        RefreshDataGrid();
            //    }
            //    DeletePath();
            //    PlatThreadParam platThreadParam = new PlatThreadParam();
            //    platThreadParam.PLSTEP = 2;
            //    platThreadParam.PlatformIndexT = global.CurrPlat.PlatName;
            //    Thread platformRunTread = new Thread(new ParameterizedThreadStart(PlatformRunTreadFun));
            //    platformRunTread.IsBackground = true;
            //    platformRunTread.Start(platThreadParam);
            //}
            //catch { }

            try
            {
                if (Cb_MarkGroupSelect.SelectedIndex == -1 || string.IsNullOrEmpty(Cb_MarkGroupSelect.Text))
                    return;
                MSINDEX = Cb_MarkGroupSelect.SelectedIndex;
                MSELECT = true;
                EnabledUI(global.CurrPlat.PlatName, false);
                if (global.CurrPlat.PlatName == 1)
                {
                    ds[Convert.ToInt32(Cb_MarkGroupSelect.Text) - 1] = global.leftParameter.dt.Copy();
                    global.leftParameter.dt = ds[Cb_MarkGroupSelect.SelectedIndex].Copy();
                    for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                        global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                    RefreshDataGridFun();
                    if (status5 == 2)
                    {
                        DeletePath();
                        Thread pathViewThread = new Thread(PathViewThreadFun);
                        pathViewThread.IsBackground = true;
                        pathViewThread.Start();
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    ds[Convert.ToInt32(Cb_MarkGroupSelect.Text) - 1] = global.rightParameter.dt.Copy();
                    global.rightParameter.dt = ds[Cb_MarkGroupSelect.SelectedIndex].Copy();
                    for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                        global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                    RefreshDataGridFun();
                    if (status5 == 2)
                    {
                        DeletePath();
                        Thread pathViewThread = new Thread(PathViewThreadFun);
                        pathViewThread.IsBackground = true;
                        pathViewThread.Start();
                    }
                }

                Thread platformRunTread = new Thread(PlatformRunTreadFun);
                platformRunTread.IsBackground = true;
                platformRunTread.Start();
            }
            catch { }


        }


        private void Btn_CopySectionData_Click(object sender, RoutedEventArgs e)
        {
            if (!Common.Common.CheckPathData(global.CurrPlat.PlatName))
                return;
            if (status1 == 2)
                return;
            try
            {
                MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("将第") + (Cb_MarkGroupSelect.SelectedIndex + 1).ToString() + Lang.T("组切割资料复制到其它组"), MessageButton.YesNo, MessageLevel.None);
                //if (MessageBox.Show(System.Windows.Application.Current.Resources["COPY_FIRST_GROUP_CUTTING_DATA"] as string, "Information", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
                if (r.Type == ResultType.Yes)
                {
                    //if (MSINDEX == 0)
                    //{
                    //    if (global.CurrPlat.PlatName == 1)
                    //    {
                    //        ds[MSINDEX] = global.leftParameter.dt.Copy();
                    //    }
                    //    else if (global.CurrPlat.PlatName == 2)
                    //    {
                    //        ds[MSINDEX] = global.rightParameter.dt.Copy();
                    //    }
                    //}
                    if (global.CurrPlat.PlatName == 1)
                    {
                        for (int i = 0; i < global.leftParameter.Workpiece; i++)
                        {
                            ds[i] = ds[MSINDEX].Copy();
                        }
                        global.leftParameter.dt = ds[MSINDEX];
                        RefreshDataGrid();
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        for (int i = 0; i < global.rightParameter.Workpiece; i++)
                        {
                            ds[i] = ds[MSINDEX].Copy();
                        }
                        global.rightParameter.dt = ds[MSINDEX];
                        RefreshDataGrid();
                    }
                }
            }
            catch { }
        }


        private void Bt_EditAltimetryPos_Click(object sender, RoutedEventArgs e)
        {
            Dispatcher.BeginInvoke(DispatcherPriority.Render, new Action(() =>
            {
                AltimetryPopupGrid.Width = this.ActualWidth;
                AltimetryPopupGrid.Height = this.ActualHeight;
                AltimetryPopup.VerticalOffset = -this.ActualHeight;
                AltimetryPopup.HorizontalOffset = 0;
                if(global.systemParameter.LaserLocationMZ)
                {
                    Tb_LaserStabTime.Text = global.systemParameter.LaserStabTime.ToString();
                    RbAltCcd.IsEnabled = false;
                    RbAltCcd.IsChecked = false;
                    BtnAltCcdCorrect.Visibility = Visibility.Hidden;
                    RbAltLaser_Checked(null, null);
                }
                else
                {
                    BtnAltAxis.Visibility = Visibility.Hidden;
                    BtnAltPlat.Visibility = Visibility.Hidden;
                }
                AltimetryPopup.IsOpen = true;

                bool isAltLaserSelected = RbAltLaser.IsChecked ?? false;
                bool isAltCcdSelected = RbAltCcd.IsChecked ?? false;
                if (isAltLaserSelected)
                {
                    RbAltLaser_Checked(null, null);
                }
                else
                {
                    RbAltCcd_Checked(null, null);
                }
            }));
        }

        private void Btn_AltimetryClose_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;bool ret = false;
            AltimetryPopup.IsOpen = false;
            AxisPopup.IsOpen = false;
            AltimetryCcdCorrectPopup.IsOpen = false;
            Common.Common.EnvironmentLights(global.CurrPlat.PlatName, true);
          
             
            if (global.CurrPlat.PlatName == 1)
            {

                    if (global.systemParameter.SubstrateScan|| global.systemParameter.LaserLocationZ)
                    {
                        ret = global.LCut.MoveZToSafe(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    }
                    if (global.systemParameter.TransferScan || global.systemParameter.LaserLocationMZ || global.systemParameter.TransferTrayScan || global.systemParameter.TrackScan)
                    {
                        ret = global.motion.Move(global.systemParameter.iAxisMZ, 0, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        ret = global.motion.WaitAxis(global.systemParameter.iAxisMZ, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }



                    ret = global.LPlat.MoveToWork(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }



                }
                else
                {

                    if (global.systemParameter.SubstrateScan || global.systemParameter.LaserLocationZ)
                    {
                        ret = global.RCut.MoveZToSafe(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    }
                     if (global.systemParameter.TransferScan || global.systemParameter.LaserLocationMZ || global.systemParameter.TransferTrayScan|| global.systemParameter.TrackScan)
                    {
                        ret = global.motion.Move(global.systemParameter.iAxisMZ, 0, true, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        ret = global.motion.WaitAxis(global.systemParameter.iAxisMZ, ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }
                   


                    ret = global.RPlat.MoveToWork(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                }
            return;
        ERR:
            string msg = Common.Common.GetErrDescription(err);

            Common.Common.ShowMessageBox(msg);
            return;

        }


        private bool AutoDelIncompletePathData(int pIndexT)
        {
            bool DelFlag = false;
            bool ReturnFlag = false;
            bool CheckFinish = false;
            if (pIndexT == 1)
            {
                while (!CheckFinish)
                {
                    for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                    {
                        switch (Convert.ToInt32(global.leftParameter.dt.Rows[i][11].ToString()))
                        {
                            case 7:
                                break;
                            case 1:
                            case 31:
                            case 61:
                            case 32:
                            case 62:
                            case 63:
                                try
                                {
                                    if (Convert.ToInt32((global.leftParameter.dt.Rows[i][11])) == 31)
                                    {
                                        if (Convert.ToInt32((global.leftParameter.dt.Rows[i][0])) == global.leftParameter.dt.Rows.Count)
                                        {
                                            global.leftParameter.dt.Rows[i].Delete();
                                            DelFlag = true;
                                            break;
                                        }
                                        if (Convert.ToInt32((global.leftParameter.dt.Rows[i + 1][11])) != 32)
                                        {
                                            global.leftParameter.dt.Rows[i].Delete();
                                            DelFlag = true;
                                            break;
                                        }
                                    }
                                    if (Convert.ToInt32((global.leftParameter.dt.Rows[i][11])) == 61)
                                    {
                                        if (Convert.ToInt32((global.leftParameter.dt.Rows[i][0])) == global.leftParameter.dt.Rows.Count)
                                        {
                                            global.leftParameter.dt.Rows[i].Delete();
                                            DelFlag = true;
                                            break;
                                        }
                                        if (Convert.ToInt32((global.leftParameter.dt.Rows[i + 1][11])) != 62)
                                        {
                                            global.leftParameter.dt.Rows[i].Delete();
                                            DelFlag = true;
                                            break;
                                        }
                                    }

                                    if (Convert.ToInt32((global.leftParameter.dt.Rows[i][11])) == 62)
                                    {
                                        if (Convert.ToInt32((global.leftParameter.dt.Rows[i][0])) == global.leftParameter.dt.Rows.Count)
                                        {
                                            global.leftParameter.dt.Rows[i].Delete();
                                            DelFlag = true;
                                            break;
                                        }
                                        if (Convert.ToInt32((global.leftParameter.dt.Rows[i + 1][11])) != 63)
                                        {
                                            global.leftParameter.dt.Rows[i].Delete();
                                            DelFlag = true;
                                            break;
                                        }
                                    }

                                    if (string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][4].ToString())
                                        || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][7].ToString()) || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][8].ToString()))
                                    {
                                        global.leftParameter.dt.Rows[i].Delete();
                                        DelFlag = true;
                                        break;
                                    }
                                }
                                catch
                                { }
                                break;
                            case 2:
                                try
                                {
                                    if (string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][4].ToString()))
                                    {
                                        global.leftParameter.dt.Rows[i].Delete();
                                        DelFlag = true;
                                        break;
                                    }
                                }
                                catch
                                { }
                                break;
                            case 4:
                            case 5:
                                try
                                {
                                    if (string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][4].ToString())
                                        || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][5].ToString()) || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][6].ToString())
                                        || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][7].ToString()) || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][8].ToString()))
                                    {
                                        global.leftParameter.dt.Rows[i].Delete();
                                        DelFlag = true;
                                        break;
                                    }
                                }
                                catch
                                { }
                                break;
                        }
                        if (DelFlag)
                            break;
                    }
                    if (DelFlag)
                    {
                        CheckFinish = false;
                        ReturnFlag = true;
                    }
                    else
                    {
                        CheckFinish = true;
                    }
                }


            }
            else if (pIndexT == 2)
            {
                while (!CheckFinish)
                {
                    for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                    {
                        switch (Convert.ToInt32(global.rightParameter.dt.Rows[i][11].ToString()))
                        {
                            case 7:
                                break;
                            case 1:
                            case 31:

                            case 61:
                            case 32:
                            case 62:
                            case 63:
                                try
                                {
                                    if (Convert.ToInt32((global.rightParameter.dt.Rows[i][11])) == 31)
                                    {
                                        if (Convert.ToInt32((global.rightParameter.dt.Rows[i][0])) == global.rightParameter.dt.Rows.Count)
                                        {
                                            global.rightParameter.dt.Rows[i].Delete();
                                            DelFlag = true;
                                            break;
                                        }
                                        if (Convert.ToInt32((global.rightParameter.dt.Rows[i + 1][11])) != 32)
                                        {
                                            global.rightParameter.dt.Rows[i].Delete();
                                            DelFlag = true;
                                            break;
                                        }
                                    }
                                    if (Convert.ToInt32((global.rightParameter.dt.Rows[i][11])) == 61)
                                    {
                                        if (Convert.ToInt32((global.rightParameter.dt.Rows[i][0])) == global.rightParameter.dt.Rows.Count)
                                        {
                                            global.rightParameter.dt.Rows[i].Delete();
                                            DelFlag = true;
                                            break;
                                        }
                                        if (Convert.ToInt32((global.rightParameter.dt.Rows[i + 1][11])) != 62)
                                        {
                                            global.rightParameter.dt.Rows[i].Delete();
                                            DelFlag = true;
                                            break;
                                        }
                                    }

                                    if (Convert.ToInt32((global.rightParameter.dt.Rows[i][11])) == 62)
                                    {
                                        if (Convert.ToInt32((global.rightParameter.dt.Rows[i][0])) == global.rightParameter.dt.Rows.Count)
                                        {
                                            global.rightParameter.dt.Rows[i].Delete();
                                            DelFlag = true;
                                            break;
                                        }
                                        if (Convert.ToInt32((global.rightParameter.dt.Rows[i + 1][11])) != 63)
                                        {
                                            global.rightParameter.dt.Rows[i].Delete();
                                            DelFlag = true;
                                            break;
                                        }
                                    }

                                    if (string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][4].ToString())
                                        || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][7].ToString()) || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][8].ToString()))
                                    {
                                        global.rightParameter.dt.Rows[i].Delete();
                                        DelFlag = true;
                                        break;
                                    }
                                }
                                catch
                                { }
                                break;
                            case 2:
                                try
                                {
                                    if (string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][4].ToString()))
                                    {
                                        global.rightParameter.dt.Rows[i].Delete();
                                        DelFlag = true;
                                        break;
                                    }
                                }
                                catch
                                { }
                                break;
                            case 4:
                            case 5:
                                try
                                {
                                    if (string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][4].ToString())
                                        || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][5].ToString()) || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][6].ToString())
                                        || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][7].ToString()) || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][8].ToString()))
                                    {
                                        global.rightParameter.dt.Rows[i].Delete();
                                        DelFlag = true;
                                        break;
                                    }
                                }
                                catch
                                { }
                                break;
                        }
                        if (DelFlag)
                            break;
                    }
                    if (DelFlag)
                    {
                        CheckFinish = false;
                        ReturnFlag = true;
                    }
                    else
                    {
                        CheckFinish = true;
                    }
                }
            }

            return ReturnFlag;
        }

        private void Rb_Path_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            //if (status2 == 2 && PathTypeStep == 0)
            //{
            //    this.Dispatcher.BeginInvoke(DispatcherPriority.Background,
            //        (Action)(() => {
            //            RestRbSelect();
            //        }));
            //    return;
            //}
            //if (!Common.Common.CheckPathData(global.CurrPlat.PlatName))
            //{
            //   // RestRbSelect(CurrPathType);
            //    e.Handled = true;
            //    return;
            //}
        }

        private void RestRbSelect()
        {
            Thread.Sleep(100);
            global.leftParameter.dt.Rows.RemoveAt(InsertPos - 1);
            Btn_InsertOk_Click(null, null);
            RefreshDataGridFun();

        }
        public void PageKeyDown(object sender, KeyEventArgs e)
        {
            Window_PreviewKeyDown(sender, e);
        }
        public void PageKeyUp(object sender, KeyEventArgs e)
        {
            Window_PreviewKeyUp(sender, e);
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            if (global.LPlat != null)
            {
                global.LPlat.RecvEvent -= CurrPlat_RecvEvent;
            }
            if (global.RPlat != null)
            {
                global.RPlat.RecvEvent -= CurrPlat_RecvEvent;
            }
            MainWindow.mainWindow.ShowMainMenu();
            Common.Common.WriteMessage(true, ThisFile, "Page_Unloaded", (int)SystemErr.Err_None, Lang.T("程式界面退出完成"));
            Common.PublicModelMethod.FlushMemory();
        }


        private void Cb_PlungeCutCheck_Checked(object sender, RoutedEventArgs e)
        {
            Cb_PlungeCutCheck.Focusable = false;
        }

        private void Cb_PlungeCutCheck_Unchecked(object sender, RoutedEventArgs e)
        {
            Cb_PlungeCutCheck.Focusable = false;
        }

        private void Cb_BackCutCheck_Checked(object sender, RoutedEventArgs e)
        {
            Cb_BackCutCheck.Focusable = false;
        }

        private void Cb_BackCutCheck_Unchecked(object sender, RoutedEventArgs e)
        {
            Cb_BackCutCheck.Focusable = false;
        }

        private void Cb_AngleSelect_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            //切换时将Z轴升起
            int err = 0;
            bool ret = global.CurrCut.MoveZToSafe(ref err);
            if (!ret)
            {
                Enum em = EnumTool.GetEnumByValue(typeof(SystemErr), err.ToString());
                //MessageBox.Show(System.Windows.Application.Current.Resources["Z_ASCEND_SAFE_FAIL"] as string + EnumTool.GetEnumDescription(em));
                //      Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["Z_ASCEND_SAFE_FAIL"] as string, MessageButton.Yes, MessageLevel.Warn);
            }
        }
        /// <summary>
        /// R轴旋转逻辑 待封装
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Angle_Click(object sender, RoutedEventArgs e)
        {
            if (state == TaskState.WORK) return;
            bool value = true;
            if (Cb_AngleSelect.Text == "0")
            {
                value = false;
            }
            Task task = new Task(() =>
            {
                state = TaskState.WORK;
                MainWindow.cameraPage.SetCursor(true, value);
                bool ret = global.CurrCut.AxisRRotateForUI(value, ref err);
                if (!ret)
                {
                    string msg = Lang.T("R轴旋转异常，异常详细信息：") + Common.Common.GetErrDescription(err);
                    Common.Common.ShowMessageBox(msg);
                }
                state = TaskState.IDEL;

                //if (global.systemParameter.spindlesType == SpindlesType.Saw)
                //{
                //    this.Dispatcher.Invoke(new Action(() =>
                //    {
                //        double imgWidth = MainWindow.cameraPage.img.Width;
                //        double imgHeight = MainWindow.cameraPage.img.Height;
                //        MainWindow.cameraPage.rotateLeft.CenterX = MainWindow.cameraPage.img.ActualWidth / 2;
                //        MainWindow.cameraPage.rotateLeft.CenterY = MainWindow.cameraPage.img.ActualHeight / 2;
                //        if (value)
                //        {
                //            global.IsRotateAngle = false;
                //            MainWindow.cameraPage.rotateLeft.Angle = 0;
                //        //global.cameraOne.IsRotate = false;
                //    }
                //        else
                //        {
                //            global.IsRotateAngle = true;
                //            MainWindow.cameraPage.rotateLeft.Angle = 90;

                //        }
                //    }));
                //}

            });
            task.Start();

        }

        private void Cb_Return_Checked(object sender, RoutedEventArgs e)
        {
            Cb_Return.Focusable = false;
        }

        private void Cb_Return_Unchecked(object sender, RoutedEventArgs e)
        {
            Cb_Return.Focusable = false;
        }

        private void Cb_Again_Checked(object sender, RoutedEventArgs e)
        {
            Cb_Again.Focusable = false;
        }

        private void Cb_Again_Unchecked(object sender, RoutedEventArgs e)
        {
            Cb_Again.Focusable = false;
        }

        /// <summary>
        /// 使能条码扫描
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Cb_EnableScan_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_EnableScan.IsFocused)
            {
                Bt_Scan.IsEnabled = true;
                if (global.CurrPlat.PlatName == 1)
                {
                    global.leftParameter.EnableScan = true;
                    Common.Common.SaveProductData(true);
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    global.rightParameter.EnableScan = true;
                    Common.Common.SaveProductData(false);
                }
            }
        }
        private void Cb_EnableTrackScan_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_EnableTrackScan.IsFocused)
            {
                Bt_Scan.IsEnabled = true;

                //if (global.CurrPlat.PlatName == 1)
                //{
                    global.leftParameter.EnableTrackScan = true;
                    Common.Common.SaveProductData(true);

                //}
                //else if (global.CurrPlat.PlatName == 2)
                //{
                    global.rightParameter.EnableTrackScan = true;
                    Common.Common.SaveProductData(false);

                //}
            }
        }

        private void Cb_EnableTrackScan_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Cb_EnableTrackScan.IsFocused)
            {
                Bt_Scan.IsEnabled = false;

                //if (global.CurrPlat.PlatName == 1)
                //{
                    global.leftParameter.EnableTrackScan = false;
                    Common.Common.SaveProductData(true);

                //}
                //else if (global.CurrPlat.PlatName == 2)
                //{
                    global.rightParameter.EnableTrackScan = false;
                    Common.Common.SaveProductData(false);

                //}
            }
        }



        private void Cb_EnableScan_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Cb_EnableScan.IsFocused)
            {
                Bt_Scan.IsEnabled = false;
                if (global.CurrPlat.PlatName == 1)
                {
                    global.leftParameter.EnableScan = false;
                    Common.Common.SaveProductData(true);
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    global.rightParameter.EnableScan = false;
                    Common.Common.SaveProductData(false);
                }
            }
        }

        /// <summary>
        /// 使能基板测高
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Cb_EnableAltimetry_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Cb_EnableAltimetry.IsFocused)
                {
                    Bt_EditAltimetryPos.IsEnabled = true;
                    if (global.CurrPlat.PlatName == 1)
                    {
                        global.leftParameter.EnableAltimetry = true;
                        Common.Common.SaveProductData(true);
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        global.rightParameter.EnableAltimetry = true;
                        Common.Common.SaveProductData(false);

                    }
                }
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
                return;
            }
        }

        private void Cb_EnableAltimetry_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Cb_EnableAltimetry.IsFocused)
                {
                    Bt_EditAltimetryPos.IsEnabled = false;
                    if (global.CurrPlat.PlatName == 1)
                    {
                        global.leftParameter.EnableAltimetry = false;
                        Common.Common.SaveProductData(true);
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        global.rightParameter.EnableAltimetry = false;
                        Common.Common.SaveProductData(false);

                    }
                }
            }
            catch (Exception)
            {
                //TODO错误码待定
                return;
            }

        }

        #region 扫码页

        /// <summary>
        /// 启用扫码页的按钮
        /// </summary>
        private void EnabelScanPageBtn(bool isEnabel, bool isAll)
        {
            BtnAdjustScanner.IsEnabled = isEnabel;

            LaserOff.IsEnabled = isEnabel;
            LaserOn.IsEnabled = isEnabel;
            BtnStartScanner.IsEnabled = isEnabel;
            BtnStopScanner.IsEnabled = isEnabel;
            BtnScannerTest.IsEnabled = isEnabel;
            BtnCCDCorrect.IsEnabled = isEnabel;
            BtnAreaData.IsEnabled = isEnabel;

            if (isAll)
            {
                BtnScanAdd.IsEnabled = isEnabel;
                BtnScanDelete.IsEnabled = isEnabel;
                BtnScanEdit.IsEnabled = isEnabel;
                BtnScanInsert.IsEnabled = isEnabel;
            }

            if (global.systemParameter.TrackScan)
            {
                BtnScanAdd.IsEnabled = false;
                BtnScanDelete.IsEnabled = false;
                BtnScanEdit.IsEnabled = false;
                BtnScanInsert.IsEnabled = false;
            }

            //海康扫码枪，禁用相关控件
            if (global.systemParameter.ScanCodeType == ScannerType.HK_ID2016M)
            {
                BtnAdjustScanner.IsEnabled = false;
                BtnStopScanner.IsEnabled = false;
                BtnAreaData.IsEnabled = false;
            }
        }

        /// <summary>
        /// 编辑轨道扫码 按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Bt_Scan_Click(object sender, RoutedEventArgs e)
        {
            ScanPopupGrid.Width = this.ActualWidth;
            ScanPopupGrid.Height = this.ActualHeight;
            ScanPopup.VerticalOffset = -this.ActualHeight;
            ScanPopup.HorizontalOffset = 0;
            // ScanPopup.VerticalOffset = -CopyPopupGrid.Height;
            // ScanPopup.HorizontalOffset = 10;
            if (global.systemParameter.SubstrateScan)
            {
                rbCcd.IsEnabled = true;
            }
            else
            {
                rbCcd.IsEnabled = false;//目前只有基板扫描枪有CCD模式，其他均是普通扫描枪  
                BtnCCDCorrect.Visibility = Visibility.Hidden;
            }
       
            ScanPopup.IsOpen = true;
         
            //if (ret = global.LPlat.CoverClose(ref err);
            //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; })
            int err = 0;
            try
            {
                if(global.IsDoubleSpindles && global.CurrPlat.PlatName == global.RPlat.PlatName)
                {
                    if (!global.scanner2.IsOpen)
                     
                    {
                        if(ScanBorder.InitScan(global.RPlat.PlatName, ref err)) EnabelScanPageBtn(true, true);

                    }
                }
                else
                {
                    if (!global.scanner.IsOpen)
                    {
                        if(ScanBorder.InitScan(global.CurrPlat.PlatName, ref err))  EnabelScanPageBtn(true,true);

                    }
                }
            }
            catch (Exception ex)
            {
                Common.Common.WriteMessage(false, ThisFile, "Bt_Scan_Click", (int)SystemErr.ERR_SCANNER, $"-->{ex}");
            }
            bool isLaserSelected = rbLaser.IsChecked ?? false;
            bool isCcdSelected = rbCcd.IsChecked ?? false;
            if (isLaserSelected)
            {
                RbLaser_Checked(null, null);
            }
            else
            {
                RbCcd_Checked(null, null);
            }
            if (global.CurrPlat.PlatName == 1)
            {
                Cb_BarCodeUpType.SelectedIndex = (int)global.leftParameter.barCodeUp;
            }
            else
            {
                Cb_BarCodeUpType.SelectedIndex = (int)global.rightParameter.barCodeUp;
            }
        }

        /// <summary>
        /// 扫码页->关闭按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_ScanClose_Click(object sender, RoutedEventArgs e)
        {
            ScanPopup.IsOpen = false;
            int err = 0;bool ret=false;
            if (global.CurrPlat.PlatName == 1)
            {
                //Cb_BarCodeUpType.SelectedValue = global.leftParameter.barCodeUp;
                global.leftParameter.barCodeUp = (BarCodeUpType)Cb_BarCodeUpType.SelectedIndex;
                if (global.systemParameter.SubstrateScan || global.systemParameter.LaserLocationZ)
                { 
                    ret = global.LCut.MoveZToSafe(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                  
                }
               if (global.systemParameter.TransferScan || global.systemParameter.LaserLocationMZ || global.systemParameter.TransferTrayScan || global.systemParameter.TrackScan)
                {
                    ret = global.motion.Move(global.systemParameter.iAxisMZ, 0, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                   ret= global.motion.WaitAxis(global.systemParameter.iAxisMZ, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }



                ret = global.LPlat.MoveToWork(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }



            }
            else
            {
                global.rightParameter.barCodeUp = (BarCodeUpType)Cb_BarCodeUpType.SelectedIndex;

                if (global.systemParameter.SubstrateScan || global.systemParameter.LaserLocationZ)
                {
                    ret = global.RCut.MoveZToSafe(ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                }
                if (global.systemParameter.TransferScan || global.systemParameter.LaserLocationMZ || global.systemParameter.TransferTrayScan || global.systemParameter.TrackScan)
                {
                    ret = global.motion.Move(global.systemParameter.iAxisMZ, 0, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = global.motion.WaitAxis(global.systemParameter.iAxisMZ, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }



                ret = global.RPlat.MoveToWork(ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
         
            if (global.scanner.IsOpen)
                global.scanner.Close(ref err);
            if (global.IsDoubleSpindles)
            {
                if (global.scanner2.IsOpen)
                    global.scanner2.Close(ref err);
            }
            Common.Common.EnvironmentLights(global.CurrPlat.PlatName, true);
            return;

        ERR:
           string msg = Common.Common.GetErrDescription(err);

            Common.Common.ShowMessageBox(msg);
            return ;
        }

        /// <summary>
        /// 扫码->指示器开
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void LaserOn_Click(object sender, RoutedEventArgs e)
        {
            LaserOn.Style = FindResource("ButtonStyle69") as Style;
            LaserOff.Style = FindResource("ButtonStyle68") as Style;
            string errMsg;
            int err = 0;
            try
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    if (global.scanner.TurnOnLaser(ref err))
                    {
                        Common.Common.WriteMessage(true, ThisFile, "LaserOn_Click", (int)SystemErr.Err_None, Lang.T("-->扫码指示器 [开]"));
                        return;
                    }
                }
                else
                {
                    if (global.IsDoubleSpindles)
                    {
                        if (global.scanner2.TurnOnLaser(ref err))
                        {
                            Common.Common.WriteMessage(true, ThisFile, "LaserOn_Click", (int)SystemErr.Err_None, Lang.T("-->扫码指示器 [开]"));
                            return;
                        }
                    }
                    else
                    {
                        if (global.scanner.TurnOnLaser(ref err))
                        {
                            Common.Common.WriteMessage(true, ThisFile, "LaserOn_Click", (int)SystemErr.Err_None, Lang.T("-->扫码指示器 [开]"));
                            return;
                        }
                    }
                }
                errMsg = Lang.T("指示器打开失败!");
            }
            catch (Exception ex)
            {
                errMsg = $"{Lang.T("指示器打开失败!")}{ex}";
            }
            ShowTip(errMsg);
            Common.Common.WriteMessage(false, ThisFile, "LaserOn_Click", (int)SystemErr.ERR_SCANNER, $"-->{errMsg}");

        }

        /// <summary>
        /// 扫码->指示器关
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void LaserOff_Click(object sender, RoutedEventArgs e)
        {
            LaserOn.Style = FindResource("ButtonStyle68") as Style;
            //LaserOff.Style = FindResource("ButtonStyle69") as Style;
            string errMsg;
            int err = 0;
            try
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    if (global.scanner.TurnOffLaser(ref err))
                    {
                        Common.Common.WriteMessage(true, ThisFile, "LaserOff_Click", (int)SystemErr.Err_None, Lang.T("-->扫码指示器 [关]"));
                        return;
                    }
                }
                else
                {
                    if (global.IsDoubleSpindles)
                    {
                        if (global.scanner2.TurnOffLaser(ref err))
                        {
                            Common.Common.WriteMessage(true, ThisFile, "LaserOff_Click", (int)SystemErr.Err_None, Lang.T("-->扫码指示器 [关]"));
                            return;
                        }
                    }
                    else
                    {
                        if (global.scanner.TurnOffLaser(ref err))
                        {
                            Common.Common.WriteMessage(true, ThisFile, "LaserOff_Click", (int)SystemErr.Err_None, Lang.T("-->扫码指示器 [关]"));
                            return;
                        }
                    }
                }

                // 错误提示
                errMsg = Lang.T("指示器关闭失败!");
            }
            catch (Exception ex)
            {
                errMsg = $"{Lang.T("指示器关闭失败!")}{ex}";
            }
            ShowTip(errMsg);
            Common.Common.WriteMessage(false, ThisFile, "LaserOff_Click", (int)SystemErr.ERR_SCANNER, $"-->{errMsg}");
        }

        /// <summary>
        /// 条码读取
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnStartScanner_Click(object sender, RoutedEventArgs e)
        {
            BtnStartScanner.Style = FindResource("ButtonStyle69") as Style;
            BtnStopScanner.Style = FindResource("ButtonStyle68") as Style;
            string code = string.Empty;
            ScanBorder.ScannerRead(global.CurrPlat.PlatName, Cb_StorageSelect.SelectedIndex + 1, ref code);
            BtnStopScanner_Click(null, null);
        }



        /// <summary>
        /// 停止读取
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnStopScanner_Click(object sender, RoutedEventArgs e)
        {
            BtnStartScanner.Style = FindResource("ButtonStyle68") as Style;
            //BtnStopScanner.Style = FindResource("ButtonStyle69") as Style;
            int err = 0;
            string errMsg = string.Empty;
            try
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    if (global.scanner.StopScanner(ref err))
                    {
                        Common.Common.WriteMessage(true, ThisFile, "BtnStopScanner_Click", (int)SystemErr.Err_None, Lang.T("-->停止读取"));
                        return;
                    }
                }
                else
                {
                    if (global.IsDoubleSpindles)
                    {
                        if (global.scanner2.StopScanner(ref err))
                        {
                            Common.Common.WriteMessage(true, ThisFile, "BtnStopScanner_Click", (int)SystemErr.Err_None, Lang.T("-->停止读取"));
                            return;
                        }
                    }
                    else
                    {
                        if (global.scanner.StopScanner(ref err))
                        {
                            Common.Common.WriteMessage(true, ThisFile, "BtnStopScanner_Click", (int)SystemErr.Err_None, Lang.T("-->停止读取"));
                            return;
                        }
                    }
                }

                //errMsg = System.Windows.Application.Current.Resources["STOP_READING_FAILED"] as string;
            }
            catch (Exception ex)
            {
                errMsg = $"{Lang.T("停止读取失败!")}{ex}";
            }
            Common.Common.WriteMessage(false, ThisFile, "BtnStopScanner_Click", (int)SystemErr.ERR_SCANNER, $"-->{errMsg}");
            //BtnStopScanner.Style = FindResource("ButtonStyle68") as Style;
        }

        private int AdjustState = 1;
        /// <summary>
        /// 调整
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnAdjustScanner_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            if (AdjustState == 1)
            {
                AdjustState = 2;
                BtnAdjustScanner.Style = FindResource("ButtonStyle69") as Style;
                if (!global.scanner.IsOpen)
                {
                    global.scanner.Open(null, ref err);
                }
                EnabelScanPageBtn(true, true);
            }
            else
            {
                AdjustState = 1;
                BtnAdjustScanner.Style = FindResource("ButtonStyle68") as Style;
                global.scanner.Close(ref err);
                EnabelScanPageBtn(false, true);
                BtnAdjustScanner.IsEnabled = true;
            }
        }
        /// <summary>
        /// 扫码列表双击事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ScanDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                //转到激光坐标
                if (ScanDataGrid.Items.Count == 0) return;
                int index = ScanDataGrid.SelectedIndex;
                if (index < 0) return;
                // 运动并扫码
                EnabelScanPageBtn(false, true);
                if (!ScanBorder.MoveToTarget(global.CurrPlat.PlatName, index, (bool)rbLaser.IsChecked, ref err))
                {
                    Common.Common.WriteMessage(false, ThisFile, "ScanDataGrid_MouseDoubleClick", (int)SystemErr.ERR_SCANNER, Lang.T("-->扫码->双击移动到扫码位异常!"));
                }
                if (global.systemParameter.ScanCodeType == Seprays.Apparatus.ScannerType.USB || global.systemParameter.ScanCodeType == Seprays.Apparatus.ScannerType.Sr700)
                {
                    EnabelScanPageBtn(true, true);
                }
                else
                {
                    BtnScanAdd.IsEnabled = true;
                    BtnScanDelete.IsEnabled = true;
                    BtnScanEdit.IsEnabled = true;
                    BtnScanInsert.IsEnabled = true;
                    BtnScannerTest.IsEnabled = true;
                }

            }
            catch (Exception ex)
            {
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("双击移动到扫码位异常，异常详细信息：") + ex.Message, MessageButton.Yes, MessageLevel.Warn);
                return;
            }

        }

        /// <summary>
        /// 扫码测试
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnScannerTest_Click(object sender, RoutedEventArgs e)
        {
            if (ScanDataGrid.Items.Count == 0) return;
            int index = ScanDataGrid.SelectedIndex;
            if (index < 0) return;
            // 运动并扫码
            EnabelScanPageBtn(false, true);
            //待添加是否需要把界面参数写入到文档中
            if (global.systemParameter.ScanCodeType == Seprays.Apparatus.ScannerType.CCD)
            {
                //QRWindow qrWindow = new QRWindow();
                //qrWindow.ShowDialog();
                BtnScannerTest.IsEnabled = true;

                // 从相机抓取图片
                Bitmap ho_Image = null;
                MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);

                if (ho_Image == null)
                {
                    Common.Common.WriteMessage(false, ThisFile, "TakePhoto", 0, Lang.T("相机抓取图片失败"));
                }
                else
                {
                    bool popupWasOpen = ScanPopup.IsOpen;
                    if (popupWasOpen)
                    {
                        ScanPopup.IsOpen = false;
                    }
                    try
                    {
                        if (global.CurrPlat.PlatName == 1)
                        {
                            var dia = global.VisionCodeReader.OpenSetupDialog(ho_Image, global.leftParameter.QrCodeJob);
                            if (dia != null)
                                global.leftParameter.QrCodeJob = dia;
                        }
                        else
                        {
                            var dia = global.VisionCodeReader.OpenSetupDialog(ho_Image, global.rightParameter.QrCodeJob);
                            if (dia != null)
                                global.rightParameter.QrCodeJob = dia;
                        }
                    }
                    finally
                    {
                        if (popupWasOpen)
                        {
                            ScanPopup.IsOpen = true;
                            ho_Image?.Dispose();
                        }
                    }
                   
                    
                }
            }
            else
            {
                int err = 0;
                ScanPointModel scanPoint = null;
                ScanBorder.GetCurrSelectedScanPoint(global.CurrPlat.PlatName, index, true, ref scanPoint, ref err);
                if (null == scanPoint) return;

                //先上升Z轴
                if (!global.CurrCut.MoveToCameraFocalDistance(false, false, ref err))
                {
                    //  Common.Common.WriteMessage(false, ThisFile, "BtnScannerTest_Click", (int)SystemErr.ERR_SCANNER, $"{System.Windows.Application.Current.Resources["Z_ASCEND_SAFE_FAIL_2"] as string}{err}");
                    return;
                }

                int[] axis = { global.CurrCut.AxisX, global.CurrCut.AxisY };
                float[] posList = { (float)scanPoint.X, (float)scanPoint.Y };
                //这里运动到测试点不对
                bool ret = global.motion.InterpolationMove(axis.Length, axis, posList, true, ref err);
                if (!ret)
                {
                    Common.Common.WriteMessage(false, ThisFile, "BtnScannerTest_Click", (int)SystemErr.ERR_SCANNER, $"{Lang.T("-->扫码测试->XY运动到扫码位置失败!,错误码:")}{err}");
                    return;
                }

                ret = global.motion.WaitAxis(axis, posList, 0.1f, ref err);
                if (!ret)
                {
                    Common.Common.WriteMessage(false, ThisFile, "BtnScannerTest_Click", (int)SystemErr.ERR_SCANNER, $"{Lang.T("-->扫码测试->XY运动到扫码位置失败!,错误码:")}{err}");
                    return;
                }

                // 下Z轴
                if (!global.motion.Move(global.CurrCut.AxisZ, (float)scanPoint.Z, true, ref err))
                {
                    Common.Common.WriteMessage(false, ThisFile, "BtnScannerTest_Click", (int)SystemErr.ERR_SCANNER, $"{Lang.T("-->扫码测试->Z轴运动失败!位置:")}{scanPoint.Z},{Lang.T("错误码:")}{err}");
                    return;
                }
                if (!global.motion.WaitAxis(global.CurrCut.AxisZ, (float)scanPoint.Z, 0.1f, ref err))
                {
                    Common.Common.WriteMessage(false, ThisFile, "BtnScannerTest_Click", (int)SystemErr.ERR_SCANNER, $"{Lang.T("-->扫码测试->等待Z轴运动到位失败!位置:")}{scanPoint.Z},{Lang.T("错误码:")}{err}");
                    return;
                }
                string code = string.Empty;
                ScanBorder.ScannerRead(global.CurrPlat.PlatName, scanPoint.Index + 1, ref code);
                BtnStopScanner_Click(null, null);
                
            }
            EnabelScanPageBtn(true, true);
        }


        /// <summary>
        /// 坐标与CCD中心校正
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnCCDCorrect_Click(object sender, RoutedEventArgs e)
        {
            /// 中心校正
            ScanCcdCorrectGrid.Width = this.ActualWidth;
            ScanCcdCorrectGrid.Height = this.ActualHeight;
            ScanCcdCorrectPopup.VerticalOffset = -this.ActualHeight;
            ScanCcdCorrectPopup.HorizontalOffset = 0;
            ScanCcdCorrectPopup.IsOpen = true;

            ScanCcdCorrectStep = 0;
            txbScanCcdTip.Text = Lang.T("1.请将读码器红色激光点对准某一特征靶点中心");
        }

        /// <summary>
        /// 存储区数据
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnAreaData_Click(object sender, RoutedEventArgs e)
        {
            ScanParamLibWindow scanParamLibWindow = new ScanParamLibWindow();
            scanParamLibWindow.ShowDialog();
        }

        /// <summary>
        /// 扫码->新增
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnScanAdd_Click(object sender, RoutedEventArgs e)
        {
            int ind = 1;
            int libNo = Cb_StorageSelect.SelectedIndex + 1;

            ScanPointModel scanPoint = ScanBorder.GetCurrScanPointInfo(global.CurrPlat.PlatName, (bool)rbLaser.IsChecked, libNo);
            if (global.CurrPlat.PlatName == 1)
            {

                if (null == global.leftParameter.ScanPointList) global.leftParameter.ScanPointList = new List<ScanPointModel>();
                global.leftParameter.ScanPointList.Add(scanPoint);
                global.leftParameter.ScanPointList.ForEach(p => p.Index = ind++);
            }
            else if (2 == global.CurrPlat.PlatName)
            {
                if (null == global.rightParameter.ScanPointList) global.rightParameter.ScanPointList = new List<ScanPointModel>();
                global.rightParameter.ScanPointList.Add(scanPoint);
                global.rightParameter.ScanPointList.ForEach(p => p.Index = ind++);
            }
            RefreshScanDataGrid();
        }

        /// <summary>
        /// 扫码->删除
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnScanDelete_Click(object sender, RoutedEventArgs e)
        {
            int ind = 1;
            int index = ScanDataGrid.SelectedIndex;
            if (index < 0) return;
            if (global.CurrPlat.PlatName == 1)
            {
                if (index >= (global.leftParameter?.ScanPointList?.Count ?? 0)) return;
                global.leftParameter.ScanPointList.RemoveAt(index);
                global.leftParameter.ScanPointList.ForEach(p => p.Index = ind++);
            }
            else if (2 == global.CurrPlat.PlatName)
            {
                if (index >= (global.rightParameter?.ScanPointList?.Count ?? 0)) return;
                global.rightParameter.ScanPointList.RemoveAt(index);
                global.rightParameter.ScanPointList.ForEach(p => p.Index = ind++);
            }
            RefreshScanDataGrid();
        }

        /// <summary>
        /// 扫码->编辑
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnScanEdit_Click(object sender, RoutedEventArgs e)
        {
            int ind = 1;
            int index = ScanDataGrid.SelectedIndex;
            if (index < 0) return;
            if (global.CurrPlat.PlatName == 1)
            {
                if (index >= (global.leftParameter?.ScanPointList?.Count ?? 0)) return;
                int libNo = Cb_StorageSelect.SelectedIndex + 1;
                ScanPointModel scanPoint = ScanBorder.GetCurrScanPointInfo(global.CurrPlat.PlatName, (bool)rbLaser.IsChecked, libNo);
                global.leftParameter.ScanPointList[index] = scanPoint;
                global.leftParameter.ScanPointList.ForEach(p => p.Index = ind++);
            }
            else if (2 == global.CurrPlat.PlatName)
            {
                if (index >= (global.rightParameter?.ScanPointList?.Count ?? 0)) return;
                int libNo = Cb_StorageSelect.SelectedIndex + 1;
                ScanPointModel scanPoint = ScanBorder.GetCurrScanPointInfo(global.CurrPlat.PlatName, (bool)rbLaser.IsChecked, libNo);
                global.rightParameter.ScanPointList[index] = scanPoint;
                global.rightParameter.ScanPointList.ForEach(p => p.Index = ind++);
            }
            RefreshScanDataGrid();
        }

        /// <summary>
        /// 扫码->插入
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnScanInsert_Click(object sender, RoutedEventArgs e)
        {
            int ind = 1;
            int index = ScanDataGrid.SelectedIndex;
            if (index < 0) return;
            if (global.CurrPlat.PlatName == 1)
            {
                if (index >= (global.leftParameter?.ScanPointList?.Count ?? 0)) return;
                int libNo = Cb_StorageSelect.SelectedIndex + 1;
                ScanPointModel scanPoint = ScanBorder.GetCurrScanPointInfo(global.CurrPlat.PlatName, (bool)rbLaser.IsChecked, libNo);
                global.leftParameter.ScanPointList.Insert(index, scanPoint);
                global.leftParameter.ScanPointList.ForEach(p => p.Index = ind++);
            }
            else if (2 == global.CurrPlat.PlatName)
            {
                if (index >= (global.rightParameter?.ScanPointList?.Count ?? 0)) return;
                int libNo = Cb_StorageSelect.SelectedIndex + 1;
                ScanPointModel scanPoint = ScanBorder.GetCurrScanPointInfo(global.CurrPlat.PlatName, (bool)rbLaser.IsChecked, libNo);
                global.rightParameter.ScanPointList.Insert(index, scanPoint);
                global.rightParameter.ScanPointList.ForEach(p => p.Index = ind++);
            }
            RefreshScanDataGrid();
        }

        /// <summary>
        /// Laser选中事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RbLaser_Checked(object sender, RoutedEventArgs e)
        {
            if (!(ScanPopup?.IsOpen ?? false)) return;
            // 关灯
            Common.Common.EnvironmentLights(global.CurrPlat.PlatName, false);
            EnabelScanPageBtn(true, false);
            Common.Common.CloseAllLed();
            RefreshScanDataGrid();
        }

        /// <summary>
        /// CCD选中事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RbCcd_Checked(object sender, RoutedEventArgs e)
        {
            if (!(ScanPopup?.IsOpen ?? false)) return;
            // 禁用/开灯
            EnabelScanPageBtn(false, false);
            BtnScannerTest.IsEnabled = true;
            Common.Common.EnvironmentLights(global.CurrPlat.PlatName, true);
            RefreshScanDataGrid();
        }

        // 阵列功能



        /// <summary>
        /// 刷新扫码枪数据表
        /// </summary>
        private void RefreshScanDataGrid()
        {
            ScanDataGrid.ItemsSource = null;
            if (global.CurrPlat.PlatName == 1)
            {
                if (global.leftParameter.ScanPointList == null)
                {
                    global.leftParameter.ScanPointList = new List<ScanPointModel>();
                }

                ScanDataGrid.ItemsSource = global.leftParameter.ScanPointList;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                if (global.rightParameter.ScanPointList == null)
                {
                    global.rightParameter.ScanPointList = new List<ScanPointModel>();
                }
                ScanDataGrid.ItemsSource = global.rightParameter.ScanPointList;
            }
        }
        #endregion 扫码页

        #region 扫码页->中心校正

        private int ScanCcdCorrectStep = 0;
        private float ccdStepPosX = 0, ccdStepPosY = 0;

        private void BtnScanCcdCorrectOk_Click(object sender, RoutedEventArgs e)
        {
            if (ScanCcdCorrectStep == 0)
            {
                if (!Common.Common.GetAxisCurrentPos(global.CurrCut.AxisX, ref ccdStepPosX))
                {
                    ShowTip(Lang.T("获取X轴的位置出错!"));
                    Common.Common.WriteMessage(false, ThisFile, "BtnScanCcdCorrectOk_Click", (int)SystemErr.ERR_SCANNER, Lang.T("-->坐标与CCD中心校正->获取X轴的位置出错!"));
                    return;
                }
                if (!Common.Common.GetAxisCurrentPos(global.CurrCut.AxisY, ref ccdStepPosY))
                {
                    ShowTip(Lang.T("获取Y轴的位置出错!"));
                    Common.Common.WriteMessage(false, ThisFile, "BtnScanCcdCorrectOk_Click", (int)SystemErr.ERR_SCANNER, Lang.T("-->坐标与CCD中心校正->获取Y轴的位置出错!"));
                    return;
                }

                ScanCcdCorrectStep = 1;
                txbScanCcdTip.Text = Lang.T("2.请将激光靶点中心对准CCD十字线中心");
                Common.Common.EnvironmentLights(global.CurrPlat.PlatName, true);
                return;
            }
            float posX = 0f, posY = 0f;

            if (!Common.Common.GetAxisCurrentPos(global.CurrCut.AxisX, ref posX))
            {
                ShowTip(Lang.T("获取X轴的位置出错!"));
                Common.Common.WriteMessage(false, ThisFile, "BtnScanCcdCorrectOk_Click", (int)SystemErr.ERR_SCANNER, Lang.T("-->坐标与CCD中心校正->获取X轴的位置出错!"));
                return;
            }
            if (!Common.Common.GetAxisCurrentPos(global.CurrCut.AxisY, ref posY))
            {
                ShowTip(Lang.T("获取Y轴的位置出错!"));
                Common.Common.WriteMessage(false, ThisFile, "BtnScanCcdCorrectOk_Click", (int)SystemErr.ERR_SCANNER, Lang.T("-->坐标与CCD中心校正->获取Y轴的位置出错!"));
                return;
            }

            posX = posX - ccdStepPosX;
            posY = posY - ccdStepPosY;

            if (MessageBoxResult.Yes == MessageBox.Show($"{Lang.T("偏差值 X：")}{posX.ToString("F2")} Y：{posY.ToString("F2")}{Lang.T(",是否储存修改?")}", "Save", MessageBoxButton.YesNo, MessageBoxImage.None, MessageBoxResult.Yes, MessageBoxOptions.DefaultDesktopOnly))
            {
                global.systemParameter.ScanCCDOffsetX = posX;
                global.systemParameter.ScanCCDOffsetY = posY;
                Common.Common.SaveSystemData();
            }

            ScanCcdCorrectPopup.IsOpen = false;

            if ((bool)rbLaser.IsChecked)
            {
                Common.Common.EnvironmentLights(global.CurrPlat.PlatName, false);
            }
        }

        private void BtnScanCcdCorrectCancel_Click(object sender, RoutedEventArgs e)
        {
            ScanCcdCorrectPopup.IsOpen = false;
        }

        #endregion 扫码页->中心校正

        /// <summary>
        /// 显示提示信息
        /// </summary>
        /// <param name="tip">提示信息</param>
        /// <param name="displayTime">显示时长</param>
        private void ShowTip(string tip, int displayTime = 2000)
        {
            this.Dispatcher.Invoke(new Action(() =>
            {
                Tb_CopyInfo.Text = tip;
                CopyInfoPopup.VerticalOffset = -CopyPopupGrid.Height;
                CopyInfoPopup.HorizontalOffset = 10;
                CopyInfoPopup.IsOpen = true;
                var timer1 = new System.Timers.Timer(displayTime);
                timer1.AutoReset = false;
                timer1.Elapsed += OnTimedEvent1;
                timer1.Start();
            }));
        }

        /// <summary>
        /// 显示提示信息
        /// </summary>
        /// <param name="tip"></param>
        /// <param name="value"></param>
        private void ShowTip(string tip, bool value)
        {
            this.Dispatcher.Invoke(new Action(() =>
            {
                Tb_CopyInfo.Text = tip;
                CopyInfoPopup.VerticalOffset = -CopyPopupGrid.Height;
                CopyInfoPopup.HorizontalOffset = 10;
                CopyInfoPopup.IsOpen = value;
            }));
        }
        #region 基板测高
        /// <summary>
        /// 启用测高页的按钮
        /// </summary>
        private void EnabelAltimetryPageBtn(bool isEnabel)
        {
            BtnAdjustScanner.IsEnabled = isEnabel;
            BtnAltimetry.IsEnabled = isEnabel;
            BtnLearnStdValue.IsEnabled = isEnabel;
            BtnCalResolution.IsEnabled = isEnabel;
            BtnAltCcdCorrect.IsEnabled = isEnabel;
            BtnLaserStabTime.IsEnabled = isEnabel;

        }

        /// <summary>
        /// 基板测高->测高量测
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnAltimetry_Click(object sender, RoutedEventArgs e)
        {
            if (selectedIndex == 0)
            {
                if (PlaceMaterialDataGrid.Items.Count == 0)
                {
                    ShowTip(Lang.T("请先制作测高档案!"));
                    return;
                }
                int index = PlaceMaterialDataGrid.SelectedIndex;
                if (index < 0)
                {
                    ShowTip(Lang.T("请在列表中选择测高点!"));
                    return;
                }
                float value2 = 0f;
                float ad = LaserAltimetry.GetMeaHeight(global.CurrPlat.PlatName, index, selectedIndex);
                int err = 0;
                Thread.Sleep(500);
                int value = 0;
                if (!LaserAltimetry.PCBLaserMea(global.CurrPlat.PlatName, ref value, ref err))
                {
                    // 错误提示
                    Common.Common.WriteMessage(false, ThisFile, "BtnAltimetry_Click", (int)SystemErr.ERR_ALTIMETRY, Lang.T("-->基板测高->测高量测出错!"));
                    return;
                }
                float resolution = global.systemParameter.Resolution;
                if (resolution == 0) resolution = 1;
                value2 = (value - ad) * resolution;

                LblAltimetryVal.Content = $"{value2.ToString("F2")}mm";
                Common.Common.WriteMessage(true, ThisFile, "BtnAltimetry_Click", (int)SystemErr.Err_None, $"{Lang.T("-->基板测高->相对第")}{index + 1}{Lang.T("点差值:")}{LblAltimetryVal.Content}");
            }
            else if (selectedIndex == 1)
            {
                if (PlateHeightCheckDataGrid.Items.Count == 0)
                {
                    ShowTip(Lang.T("请先制作测高档案!"));
                    return;
                }
                int index = PlateHeightCheckDataGrid.SelectedIndex;
                if (index < 0)
                {
                    ShowTip(Lang.T("请在列表中选择测高点!"));
                    return;
                }
                float value2 = 0f;
                float ad = LaserAltimetry.GetMeaHeight(global.CurrPlat.PlatName, index, selectedIndex);
                int err = 0;
                Thread.Sleep(500);
                int value = 0;
                if (!LaserAltimetry.PCBLaserMea(global.CurrPlat.PlatName, ref value, ref err))
                {
                    // 错误提示
                    Common.Common.WriteMessage(false, ThisFile, "BtnAltimetry_Click", (int)SystemErr.ERR_ALTIMETRY, Lang.T("-->基板测高->测高量测出错!"));
                    return;
                }
                float resolution = global.systemParameter.Resolution;
                if (resolution == 0) resolution = 1;
                value2 = (value - ad) * resolution;

                LblAltimetryVal.Content = $"{value2.ToString("F2")}mm";
                Common.Common.WriteMessage(true, ThisFile, "BtnAltimetry_Click", (int)SystemErr.Err_None, $"{Lang.T("-->基板测高->相对第")}{index + 1}{Lang.T("点差值:")}{LblAltimetryVal.Content}");
            }
            else
            {
                if (ExistHeightCheckDataGrid.Items.Count == 0)
                {
                    ShowTip(Lang.T("请先制作测高档案!"));
                    return;
                }
                int index = ExistHeightCheckDataGrid.SelectedIndex;
                if (index < 0)
                {
                    ShowTip(Lang.T("请在列表中选择测高点!"));
                    return;
                }
                float value2 = 0f;
                float ad = LaserAltimetry.GetMeaHeight(global.CurrPlat.PlatName, index, selectedIndex);
                int err = 0;
                Thread.Sleep(500);
                int value = 0;
                if (!LaserAltimetry.PCBLaserMea(global.CurrPlat.PlatName, ref value, ref err))
                {
                    // 错误提示
                    Common.Common.WriteMessage(false, ThisFile, "BtnAltimetry_Click", (int)SystemErr.ERR_ALTIMETRY, Lang.T("-->基板测高->测高量测出错!"));
                    return;
                }
                float resolution = global.systemParameter.Resolution;
                if (resolution == 0) resolution = 1;
                value2 = (value - ad) * resolution;

                LblAltimetryVal.Content = $"{value2.ToString("F2")}mm";
                Common.Common.WriteMessage(true, ThisFile, "BtnAltimetry_Click", (int)SystemErr.Err_None, $"{Lang.T("-->基板测高->相对第")}{index + 1}{Lang.T("点差值:")}{LblAltimetryVal.Content}");
            }
        }

        /// <summary>
        /// 基板测高->学习标准值
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnLearnStdValue_Click(object sender, RoutedEventArgs e)
        {
            int ind = 1;
            if (selectedIndex == 0)
            {
                // 保存标准值
                for (int i = 0; i < PlaceMaterialDataGrid.Items.Count; i++)
                {
                    if (global.CurrPlat.PlatName == 1)
                    {
                        if (i >= (global.leftParameter?.MeaHeightPointList?.Count ?? 0)) return;
                        if (!LaserAltimetry.MoveToTarget(global.CurrPlat.PlatName, global.leftParameter.MeaHeightPointList[i], true, ref err))
                        {
                            Common.Common.WriteMessage(false, ThisFile, "BtnLearnStdValue_Click", (int)SystemErr.ERR_ALTIMETRY_Learn_FAIL, Lang.T("-->基板测高->学习标准值失败!"));
                            return;
                        }
                        global.leftParameter.MeaHeightPointList[i] = LaserAltimetry.GetCurrMeaHeightPointInfo(global.CurrPlat.PlatName, (bool)RbAltLaser.IsChecked);
                        global.leftParameter.MeaHeightPointList[i].Index = ind++;
                    }
                    else if (2 == global.CurrPlat.PlatName)
                    {
                        if (i >= (global.rightParameter?.MeaHeightPointList?.Count ?? 0)) return;
                        if (!LaserAltimetry.MoveToTarget(global.CurrPlat.PlatName, global.rightParameter.MeaHeightPointList[i], true, ref err))
                        {
                            Common.Common.WriteMessage(false, ThisFile, "BtnLearnStdValue_Click", (int)SystemErr.ERR_ALTIMETRY_Learn_FAIL, Lang.T("-->基板测高->学习标准值失败!"));
                            return;
                        }
                        global.rightParameter.MeaHeightPointList[i] = LaserAltimetry.GetCurrMeaHeightPointInfo(global.CurrPlat.PlatName, (bool)RbAltLaser.IsChecked);

                        global.rightParameter.MeaHeightPointList[i].Index = ind++;
                    }

                    //RefreshMeaHtDataGrid();
                }
            }
            else if(selectedIndex == 1)
            {
                // 保存标准值
                for (int i = 0; i < PlateHeightCheckDataGrid.Items.Count; i++)
                {
                    if (global.CurrPlat.PlatName == 1)
                    {
                        if (i >= (global.leftParameter?.PlatHeightPointList?.Count ?? 0)) return;
                        if (!LaserAltimetry.MoveToTarget(global.CurrPlat.PlatName, global.leftParameter.PlatHeightPointList[i], true, ref err))
                        {
                            Common.Common.WriteMessage(false, ThisFile, "BtnLearnStdValue_Click", (int)SystemErr.ERR_ALTIMETRY_Learn_FAIL, Lang.T("-->基板测高->学习标准值失败!"));
                            return;
                        }
                        global.leftParameter.PlatHeightPointList[i] = LaserAltimetry.GetCurrMeaHeightPointInfo(global.CurrPlat.PlatName, (bool)RbAltLaser.IsChecked);
                        global.leftParameter.PlatHeightPointList[i].Index = ind++;
                    }
                    else if (2 == global.CurrPlat.PlatName)
                    {
                        if (i >= (global.rightParameter?.PlatHeightPointList?.Count ?? 0)) return;
                        if (!LaserAltimetry.MoveToTarget(global.CurrPlat.PlatName, global.rightParameter.PlatHeightPointList[i], true, ref err))
                        {
                            Common.Common.WriteMessage(false, ThisFile, "BtnLearnStdValue_Click", (int)SystemErr.ERR_ALTIMETRY_Learn_FAIL, Lang.T("-->基板测高->学习标准值失败!"));
                            return;
                        }
                        global.rightParameter.PlatHeightPointList[i] = LaserAltimetry.GetCurrMeaHeightPointInfo(global.CurrPlat.PlatName, (bool)RbAltLaser.IsChecked);

                        global.rightParameter.PlatHeightPointList[i].Index = ind++;
                    }

                    //RefreshMeaHtDataGrid();
                }
            }
            else
            {
                // 保存标准值
                for (int i = 0; i < ExistHeightCheckDataGrid.Items.Count; i++)
                {
                    if (global.CurrPlat.PlatName == 1)
                    {
                        if (i >= (global.leftParameter?.ExistHeightPointList?.Count ?? 0)) return;
                        if (!LaserAltimetry.MoveToTarget(global.CurrPlat.PlatName, global.leftParameter.ExistHeightPointList[i], true, ref err))
                        {
                            Common.Common.WriteMessage(false, ThisFile, "BtnLearnStdValue_Click", (int)SystemErr.ERR_ALTIMETRY_Learn_FAIL, Lang.T("-->基板测高->学习标准值失败!"));
                            return;
                        }
                        global.leftParameter.ExistHeightPointList[i] = LaserAltimetry.GetCurrMeaHeightPointInfo(global.CurrPlat.PlatName, (bool)RbAltLaser.IsChecked);
                        global.leftParameter.ExistHeightPointList[i].Index = ind++;
                    }
                    else if (2 == global.CurrPlat.PlatName)
                    {
                        if (i >= (global.rightParameter?.ExistHeightPointList?.Count ?? 0)) return;
                        if (!LaserAltimetry.MoveToTarget(global.CurrPlat.PlatName, global.rightParameter.ExistHeightPointList[i], true, ref err))
                        {
                            Common.Common.WriteMessage(false, ThisFile, "BtnLearnStdValue_Click", (int)SystemErr.ERR_ALTIMETRY_Learn_FAIL, Lang.T("-->基板测高->学习标准值失败!"));
                            return;
                        }
                        global.rightParameter.ExistHeightPointList[i] = LaserAltimetry.GetCurrMeaHeightPointInfo(global.CurrPlat.PlatName, (bool)RbAltLaser.IsChecked);

                        global.rightParameter.ExistHeightPointList[i].Index = ind++;
                    }

                    //RefreshMeaHtDataGrid();
                }
            }
            RefreshMeaHtDataGrid();
        }



        /// <summary>
        /// 基板测高->移动到工作高度
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnMoveToWorkPos_Click(object sender, RoutedEventArgs e)
        {
            if (!global.CurrCut.MoveToCameraFocalDistance(true, false, ref err))
            {
                // 错误提示
                Common.Common.WriteMessage(false, ThisFile, "BtnMoveToWorkPos_Click", (int)SystemErr.ERR_ALTIMETRY_WORKHEIGHT_FAIL, Lang.T("-->基板测高->移动到测高工作高度异常!"));
                return;
            }
        }

        /// <summary>
        /// 基板测高->计算解析度
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnCalResolution_Click(object sender, RoutedEventArgs e)
        {
            if (state == TaskState.WORK) return;

            double zPos = 0;

            if (global.CurrPlat.PlatName == 1)
            {
                if (selectedIndex == 0)
                {
                    if (PlaceMaterialDataGrid.Items.Count == 0) return;
                    int index = PlaceMaterialDataGrid.SelectedIndex;
                    if (index < 0) return;

                    zPos = global.leftParameter.MeaHeightPointList[index].Z;
                }
                else if (selectedIndex == 1)
                {
                    if (PlateHeightCheckDataGrid.Items.Count == 0) return;
                    int index = PlateHeightCheckDataGrid.SelectedIndex;
                    if (index < 0) return;
                    zPos = global.leftParameter.PlatHeightPointList[index].Z;
                }
                else
                {
                    if (ExistHeightCheckDataGrid.Items.Count == 0) return;
                    int index = ExistHeightCheckDataGrid.SelectedIndex;
                    if (index < 0) return;
                    zPos = global.leftParameter.ExistHeightPointList[index].Z;
                }
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                if (selectedIndex == 0)
                {
                    if (PlaceMaterialDataGrid.Items.Count == 0) return;
                    int index = PlaceMaterialDataGrid.SelectedIndex;
                    if (index < 0) return;

                    zPos = global.rightParameter.MeaHeightPointList[index].Z;
                }
                else if (selectedIndex == 1)
                {
                    if (PlateHeightCheckDataGrid.Items.Count == 0) return;
                    int index = PlateHeightCheckDataGrid.SelectedIndex;
                    if (index < 0) return;
                    zPos = global.rightParameter.PlatHeightPointList[index].Z;
                }
                else
                {
                    if (ExistHeightCheckDataGrid.Items.Count == 0) return;
                    int index = ExistHeightCheckDataGrid.SelectedIndex;
                    if (index < 0) return;
                    zPos = global.rightParameter.ExistHeightPointList[index].Z;
                }
            }

            int time = Convert.ToInt32(Tb_LaserStabTime.Text);
            //
            Task task = new Task(() =>
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    BtnAltimetry.IsEnabled = false;
                    BtnLearnStdValue.IsEnabled = false;
                    BtnMoveToWorkPos.IsEnabled = false;
                    BtnCalResolution.IsEnabled = false;
                    BtnAltCcdCorrect.IsEnabled = false;
                    LaserAltimetry.CalResolution(global.CurrPlat.PlatName, zPos, time);
                    BtnAltimetry.IsEnabled = true;
                    BtnLearnStdValue.IsEnabled = true;
                    BtnMoveToWorkPos.IsEnabled = true;
                    BtnCalResolution.IsEnabled = true;
                    BtnAltCcdCorrect.IsEnabled = true;

                }));
            });
            task.Start();

        }

        /// <summary>
        /// 基板测高->坐标与CCD中心校正
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnAltCcdCorrect_Click(object sender, RoutedEventArgs e)
        {
            /// 中心校正
            AltimetryCcdCorrectGrid.Width = this.ActualWidth;
            AltimetryCcdCorrectGrid.Height = this.ActualHeight;
            AltimetryCcdCorrectPopup.VerticalOffset = -this.ActualHeight;
            AltimetryCcdCorrectPopup.HorizontalOffset = 0;
            AltimetryCcdCorrectPopup.IsOpen = true;

            AltimetryCorrectStep = 0;
            txbAltimetryCcdTip.Text = Lang.T("1.请将红色激光点对准某一特征靶点中心");

        }

        /// <summary>
        /// 基板测高->压板上
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnPlateUp_Click(object sender, RoutedEventArgs e)
        {
            bool ret = global.CurrPlat.CoverUp(ref err);
            if (!ret)
            {
                Common.Common.WriteMessage(false, ThisFile, "BtnPlateUp_Click", (int)SystemErr.Err_Platform_CoverUp_Failed, Lang.T("-->压板上->压板上升异常"));
                return;
            }
        }

        /// <summary>
        /// 基板测高->压板下
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnPlateDown_Click(object sender, RoutedEventArgs e)
        {
            bool ret = global.CurrPlat.CoverDown(ref err);
            if (!ret)
            {
                Common.Common.WriteMessage(false, ThisFile, "BtnPlateDown_Click", (int)SystemErr.Err_Platform_CoverDown_Failed, Lang.T("-->压板下->压板下降异常"));
                return;
            }
        }

        /// <summary>
        /// 镭射稳定时间
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnLaserStabTime_Click(object sender, RoutedEventArgs e)
        {
            global.systemParameter.LaserStabTime = Convert.ToInt32(Tb_LaserStabTime.Text);
            Common.Common.SaveSystemData();
        }

        /// <summary>
        /// 基板测高->添加测高点
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnAddAltPoint_Click(object sender, RoutedEventArgs e)
        {
            int ind = 1;

            MeaHeightPointModel meaHtPoint = LaserAltimetry.GetCurrMeaHeightPointInfo(global.CurrPlat.PlatName, (bool)RbAltLaser.IsChecked);

            if (selectedIndex == 0)
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    if (null == global.leftParameter.MeaHeightPointList) global.leftParameter.MeaHeightPointList = new List<MeaHeightPointModel>();
                    global.leftParameter.MeaHeightPointList.Add(meaHtPoint);
                    global.leftParameter.MeaHeightPointList.ForEach(p => p.Index = ind++);
                }
                else if (2 == global.CurrPlat.PlatName)
                {
                    if (null == global.rightParameter.MeaHeightPointList) global.rightParameter.MeaHeightPointList = new List<MeaHeightPointModel>();
                    global.rightParameter.MeaHeightPointList.Add(meaHtPoint);
                    global.rightParameter.MeaHeightPointList.ForEach(p => p.Index = ind++);
                }
            }
            else if(selectedIndex == 1)
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    if (null == global.leftParameter.PlatHeightPointList) global.leftParameter.PlatHeightPointList = new List<MeaHeightPointModel>();
                    global.leftParameter.PlatHeightPointList.Add(meaHtPoint);
                    global.leftParameter.PlatHeightPointList.ForEach(p => p.Index = ind++);
                }
                else if (2 == global.CurrPlat.PlatName)
                {
                    if (null == global.rightParameter.PlatHeightPointList) global.rightParameter.PlatHeightPointList = new List<MeaHeightPointModel>();
                    global.rightParameter.PlatHeightPointList.Add(meaHtPoint);
                    global.rightParameter.PlatHeightPointList.ForEach(p => p.Index = ind++);
                }
            }
            else
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    if (null == global.leftParameter.ExistHeightPointList) global.leftParameter.ExistHeightPointList = new List<MeaHeightPointModel>();
                    global.leftParameter.ExistHeightPointList.Add(meaHtPoint);
                    global.leftParameter.ExistHeightPointList.ForEach(p => p.Index = ind++);
                }
                else if (2 == global.CurrPlat.PlatName)
                {
                    if (null == global.rightParameter.ExistHeightPointList) global.rightParameter.ExistHeightPointList = new List<MeaHeightPointModel>();
                    global.rightParameter.ExistHeightPointList.Add(meaHtPoint);
                    global.rightParameter.ExistHeightPointList.ForEach(p => p.Index = ind++);
                }
            }
           
            RefreshMeaHtDataGrid();
        }

        /// <summary>
        /// 基板测高->删除测高点
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnDelAltPoint_Click(object sender, RoutedEventArgs e)
        {
            int ind = 1;
            if (selectedIndex==0)
            {
                int index = PlaceMaterialDataGrid.SelectedIndex;
                if (index < 0) return;
                if (global.CurrPlat.PlatName == 1)
                {
                    if (index >= (global.leftParameter?.MeaHeightPointList?.Count ?? 0)) return;
                    global.leftParameter.MeaHeightPointList.RemoveAt(index);
                    global.leftParameter.MeaHeightPointList.ForEach(p => p.Index = ind++);
                }
                else if (2 == global.CurrPlat.PlatName)
                {
                    if (index >= (global.rightParameter?.MeaHeightPointList?.Count ?? 0)) return;
                    global.rightParameter.MeaHeightPointList.RemoveAt(index);
                    global.rightParameter.MeaHeightPointList.ForEach(p => p.Index = ind++);
                }
            }
            else if (selectedIndex == 1)
            {
                int index = PlateHeightCheckDataGrid.SelectedIndex;
                if (index < 0) return;
                if (global.CurrPlat.PlatName == 1)
                {
                    if (index >= (global.leftParameter?.PlatHeightPointList?.Count ?? 0)) return;
                    global.leftParameter.PlatHeightPointList.RemoveAt(index);
                    global.leftParameter.PlatHeightPointList.ForEach(p => p.Index = ind++);
                }
                else if (2 == global.CurrPlat.PlatName)
                {
                    if (index >= (global.rightParameter?.PlatHeightPointList?.Count ?? 0)) return;
                    global.rightParameter.PlatHeightPointList.RemoveAt(index);
                    global.rightParameter.PlatHeightPointList.ForEach(p => p.Index = ind++);
                }
            }
            else
            {
                int index = ExistHeightCheckDataGrid.SelectedIndex;
                if (index < 0) return;
                if (global.CurrPlat.PlatName == 1)
                {
                    if (index >= (global.leftParameter?.ExistHeightPointList?.Count ?? 0)) return;
                    global.leftParameter.ExistHeightPointList.RemoveAt(index);
                    global.leftParameter.ExistHeightPointList.ForEach(p => p.Index = ind++);
                }
                else if (2 == global.CurrPlat.PlatName)
                {
                    if (index >= (global.rightParameter?.ExistHeightPointList?.Count ?? 0)) return;
                    global.rightParameter.ExistHeightPointList.RemoveAt(index);
                    global.rightParameter.ExistHeightPointList.ForEach(p => p.Index = ind++);
                }
            }
            RefreshMeaHtDataGrid();
        }

        /// <summary>
        /// 基板测高->编辑测高点
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnEditAltPoint_Click(object sender, RoutedEventArgs e)
        {
            int ind = 1;

            if (selectedIndex == 0)
            {
                int index = PlaceMaterialDataGrid.SelectedIndex;
                if (index < 0) return;
                if (global.CurrPlat.PlatName == 1)
                {
                    if (index >= (global.leftParameter?.MeaHeightPointList?.Count ?? 0)) return;
                    global.leftParameter.MeaHeightPointList[index] = LaserAltimetry.GetCurrMeaHeightPointInfo(global.CurrPlat.PlatName, (bool)RbAltLaser.IsChecked);
                    global.leftParameter.MeaHeightPointList.ForEach(p => p.Index = ind++);
                }
                else if (2 == global.CurrPlat.PlatName)
                {
                    if (index >= (global.rightParameter?.MeaHeightPointList?.Count ?? 0)) return;
                    global.rightParameter.MeaHeightPointList[index] = LaserAltimetry.GetCurrMeaHeightPointInfo(global.CurrPlat.PlatName, (bool)RbAltLaser.IsChecked);
                    global.rightParameter.MeaHeightPointList.ForEach(p => p.Index = ind++);
                }
            }
            else if(selectedIndex == 1)
            {
                int index = PlateHeightCheckDataGrid.SelectedIndex;
                if (index < 0) return;
                if (global.CurrPlat.PlatName == 1)
                {
                    if (index >= (global.leftParameter?.PlatHeightPointList?.Count ?? 0)) return;
                    global.leftParameter.PlatHeightPointList[index] = LaserAltimetry.GetCurrMeaHeightPointInfo(global.CurrPlat.PlatName, (bool)RbAltLaser.IsChecked);
                    global.leftParameter.PlatHeightPointList.ForEach(p => p.Index = ind++);
                }
                else if (2 == global.CurrPlat.PlatName)
                {
                    if (index >= (global.rightParameter?.PlatHeightPointList?.Count ?? 0)) return;
                    global.rightParameter.PlatHeightPointList[index] = LaserAltimetry.GetCurrMeaHeightPointInfo(global.CurrPlat.PlatName, (bool)RbAltLaser.IsChecked);
                    global.rightParameter.PlatHeightPointList.ForEach(p => p.Index = ind++);
                }
            }
            else
            {
                int index = ExistHeightCheckDataGrid.SelectedIndex;
                if (index < 0) return;
                if (global.CurrPlat.PlatName == 1)
                {
                    if (index >= (global.leftParameter?.ExistHeightPointList?.Count ?? 0)) return;
                    global.leftParameter.ExistHeightPointList[index] = LaserAltimetry.GetCurrMeaHeightPointInfo(global.CurrPlat.PlatName, (bool)RbAltLaser.IsChecked);
                    global.leftParameter.ExistHeightPointList.ForEach(p => p.Index = ind++);
                }
                else if (2 == global.CurrPlat.PlatName)
                {
                    if (index >= (global.rightParameter?.ExistHeightPointList?.Count ?? 0)) return;
                    global.rightParameter.ExistHeightPointList[index] = LaserAltimetry.GetCurrMeaHeightPointInfo(global.CurrPlat.PlatName, (bool)RbAltLaser.IsChecked);
                    global.rightParameter.ExistHeightPointList.ForEach(p => p.Index = ind++);
                }
            }
           
            RefreshMeaHtDataGrid();
        }

        /// <summary>
        /// 基板测高->插入测高点
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnInsertAltPoint_Click(object sender, RoutedEventArgs e)
        {
            int ind = 1;
            if (selectedIndex == 0)
            {
                int index = PlaceMaterialDataGrid.SelectedIndex;
                if (index < 0) return;
                if (global.CurrPlat.PlatName == 1)
                {
                    if (index >= (global.leftParameter?.MeaHeightPointList?.Count ?? 0)) return;
                    global.leftParameter.MeaHeightPointList.Insert(index, LaserAltimetry.GetCurrMeaHeightPointInfo(global.CurrPlat.PlatName, (bool)RbAltLaser.IsChecked));
                    global.leftParameter.MeaHeightPointList.ForEach(p => p.Index = ind++);
                }
                else if (2 == global.CurrPlat.PlatName)
                {
                    if (index >= (global.rightParameter?.MeaHeightPointList?.Count ?? 0)) return;
                    global.rightParameter.MeaHeightPointList.Insert(index, LaserAltimetry.GetCurrMeaHeightPointInfo(global.CurrPlat.PlatName, (bool)RbAltLaser.IsChecked));
                    global.rightParameter.MeaHeightPointList.ForEach(p => p.Index = ind++);
                }
            }
            else if(selectedIndex == 1)
            {
                int index = PlateHeightCheckDataGrid.SelectedIndex;
                if (index < 0) return;
                if (global.CurrPlat.PlatName == 1)
                {
                    if (index >= (global.leftParameter?.PlatHeightPointList?.Count ?? 0)) return;
                    global.leftParameter.PlatHeightPointList.Insert(index, LaserAltimetry.GetCurrMeaHeightPointInfo(global.CurrPlat.PlatName, (bool)RbAltLaser.IsChecked));
                    global.leftParameter.PlatHeightPointList.ForEach(p => p.Index = ind++);
                }
                else if (2 == global.CurrPlat.PlatName)
                {
                    if (index >= (global.rightParameter?.PlatHeightPointList?.Count ?? 0)) return;
                    global.rightParameter.PlatHeightPointList.Insert(index, LaserAltimetry.GetCurrMeaHeightPointInfo(global.CurrPlat.PlatName, (bool)RbAltLaser.IsChecked));
                    global.rightParameter.PlatHeightPointList.ForEach(p => p.Index = ind++);
                }
            }
            else
            {
                int index = ExistHeightCheckDataGrid.SelectedIndex;
                if (index < 0) return;
                if (global.CurrPlat.PlatName == 1)
                {
                    if (index >= (global.leftParameter?.ExistHeightPointList?.Count ?? 0)) return;
                    global.leftParameter.ExistHeightPointList.Insert(index, LaserAltimetry.GetCurrMeaHeightPointInfo(global.CurrPlat.PlatName, (bool)RbAltLaser.IsChecked));
                    global.leftParameter.ExistHeightPointList.ForEach(p => p.Index = ind++);
                }
                else if (2 == global.CurrPlat.PlatName)
                {
                    if (index >= (global.rightParameter?.ExistHeightPointList?.Count ?? 0)) return;
                    global.rightParameter.ExistHeightPointList.Insert(index, LaserAltimetry.GetCurrMeaHeightPointInfo(global.CurrPlat.PlatName, (bool)RbAltLaser.IsChecked));
                    global.rightParameter.ExistHeightPointList.ForEach(p => p.Index = ind++);
                }
            }

            RefreshMeaHtDataGrid();
        }

        /// <summary>
        /// 基板测高->Laser选中事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RbAltLaser_Checked(object sender, RoutedEventArgs e)
        {
            if (!(AltimetryPopup?.IsOpen ?? false)) return;
            // 禁用/开灯
            EnabelAltimetryPageBtn(true);
            Common.Common.EnvironmentLights(global.CurrPlat.PlatName, false);
            PlaceMaterialDataGrid.Columns[5].Visibility = Visibility.Visible;
            PlateHeightCheckDataGrid.Columns[5].Visibility = Visibility.Visible;
            ExistHeightCheckDataGrid.Columns[5].Visibility = Visibility.Visible;
        }

        /// <summary>
        /// 基板测高->CCD选中事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RbAltCcd_Checked(object sender, RoutedEventArgs e)
        {
            if (!(AltimetryPopup?.IsOpen ?? false)) return;
            // 禁用/开灯
            EnabelAltimetryPageBtn(false);
            Common.Common.EnvironmentLights(global.CurrPlat.PlatName, true);
            PlaceMaterialDataGrid.Columns[5].Visibility = Visibility.Hidden;
            PlateHeightCheckDataGrid.Columns[5].Visibility = Visibility.Hidden;
            ExistHeightCheckDataGrid.Columns[5].Visibility = Visibility.Hidden;
        }

        /// <summary>
        /// 刷新测高数据表
        /// </summary>
        private void RefreshMeaHtDataGrid()
        {
            PlaceMaterialDataGrid.ItemsSource = null;
            if (global.CurrPlat.PlatName == 1)
            {
                if (global.leftParameter.MeaHeightPointList == null) global.leftParameter.MeaHeightPointList = new List<MeaHeightPointModel>();
                PlaceMaterialDataGrid.ItemsSource = global.leftParameter.MeaHeightPointList;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                if (global.rightParameter.MeaHeightPointList == null) global.rightParameter.MeaHeightPointList = new List<MeaHeightPointModel>();
                PlaceMaterialDataGrid.ItemsSource = global.rightParameter.MeaHeightPointList;
            }
           
            PlateHeightCheckDataGrid.ItemsSource = null;
            if (global.CurrPlat.PlatName == 1)
            {
                if (global.leftParameter.PlatHeightPointList == null) global.leftParameter.PlatHeightPointList = new List<MeaHeightPointModel>();
                PlateHeightCheckDataGrid.ItemsSource = global.leftParameter.PlatHeightPointList;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                if (global.rightParameter.PlatHeightPointList == null) global.rightParameter.PlatHeightPointList = new List<MeaHeightPointModel>();
                PlateHeightCheckDataGrid.ItemsSource = global.rightParameter.PlatHeightPointList;
            }
           
            ExistHeightCheckDataGrid.ItemsSource = null;
            if (global.CurrPlat.PlatName == 1)
            {
                if (global.leftParameter.ExistHeightPointList == null) global.leftParameter.ExistHeightPointList = new List<MeaHeightPointModel>();
                ExistHeightCheckDataGrid.ItemsSource = global.leftParameter.ExistHeightPointList;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                if (global.rightParameter.ExistHeightPointList == null) global.rightParameter.ExistHeightPointList = new List<MeaHeightPointModel>();
                ExistHeightCheckDataGrid.ItemsSource = global.rightParameter.ExistHeightPointList;
            }
        }

        private int AltimetryCorrectStep = 0;
        /// <summary>
        /// CCD测高中心校正
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnAltimetryCcdCorrectOk_Click(object sender, RoutedEventArgs e)
        {
            if (AltimetryCorrectStep == 0)
            {
                if (!Common.Common.GetAxisCurrentPos(global.CurrCut.AxisX, ref ccdStepPosX))
                {
                    ShowTip(Lang.T("获取X轴的位置出错!"));
                    Common.Common.WriteMessage(false, ThisFile, "BtnAltimetryCcdCorrectOk_Click", (int)SystemErr.ERR_ALTIMETRY, Lang.T("-->坐标与CCD中心校正->获取X轴的位置出错!"));
                    return;
                }
                if (!Common.Common.GetAxisCurrentPos(global.CurrCut.AxisY, ref ccdStepPosY))
                {
                    ShowTip(Lang.T("获取Y轴的位置出错!"));
                    Common.Common.WriteMessage(false, ThisFile, "BtnAltimetryCcdCorrectOk_Click", (int)SystemErr.ERR_ALTIMETRY, Lang.T("-->坐标与CCD中心校正->获取Y轴的位置出错!"));
                    return;
                }

                AltimetryCorrectStep = 1;
                txbAltimetryCcdTip.Text = Lang.T("2.请将激光靶点中心对准CCD十字线中心");
                Common.Common.EnvironmentLights(global.CurrPlat.PlatName, true);
                return;
            }
            float posX = 0f, posY = 0f;

            if (!Common.Common.GetAxisCurrentPos(global.CurrCut.AxisX, ref posX))
            {
                ShowTip(Lang.T("获取X轴的位置出错!"));
                Common.Common.WriteMessage(false, ThisFile, "BtnAltimetryCcdCorrectOk_Click", (int)SystemErr.ERR_ALTIMETRY, Lang.T("-->坐标与CCD中心校正->获取X轴的位置出错!"));
                return;
            }
            if (!Common.Common.GetAxisCurrentPos(global.CurrCut.AxisY, ref posY))
            {
                ShowTip(Lang.T("获取Y轴的位置出错!"));
                Common.Common.WriteMessage(false, ThisFile, "BtnAltimetryCcdCorrectOk_Click", (int)SystemErr.ERR_ALTIMETRY, Lang.T("-->坐标与CCD中心校正->获取Y轴的位置出错!"));
                return;
            }

            posX = posX - ccdStepPosX;
            posY = posY - ccdStepPosY;

            if (MessageBoxResult.Yes == MessageBox.Show($"{Lang.T("偏差值 X：")}{posX.ToString("F2")} Y：{posY.ToString("F2")}{Lang.T(",是否储存修改?")}", "Save", MessageBoxButton.YesNo, MessageBoxImage.None, MessageBoxResult.Yes, MessageBoxOptions.DefaultDesktopOnly))
            {
                if (global.IsDoubleSpindles && global.CurrPlat.PlatName == global.RPlat.PlatName)
                {
                    global.systemParameter.MeaHtCCDOffsetX2 = posX;
                    global.systemParameter.MeaHtCCDOffsetY2 = posY;
                }
                else
                {
                    global.systemParameter.MeaHtCCDOffsetX = posX;
                    global.systemParameter.MeaHtCCDOffsetY = posY;
                }
                Common.Common.SaveSystemData();
            }

            AltimetryCcdCorrectPopup.IsOpen = false;
            if ((bool)RbAltLaser.IsChecked)
            {
                Common.Common.EnvironmentLights(global.CurrPlat.PlatName, false);
            }
        }

        /// <summary>
        /// 取消CCD测高中心校正
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnAltimetryCcdCorrectCancel_Click(object sender, RoutedEventArgs e)
        {
            AltimetryCorrectStep = 0;
            AltimetryCcdCorrectPopup.IsOpen = false;
        }

        /// <summary>
        /// 测高鼠标双击事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void PlaceMaterialDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            //转到激光坐标
            if (PlaceMaterialDataGrid.Items.Count == 0) return;
            int index = PlaceMaterialDataGrid.SelectedIndex;
            if (index < 0) return;
            List<MeaHeightPointModel> MeaHeightPointList = new List<MeaHeightPointModel>();
            if (global.CurrPlat.PlatName == 1)
            {
                MeaHeightPointList = global.leftParameter.MeaHeightPointList;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                MeaHeightPointList = global.rightParameter.MeaHeightPointList;
            }
            if (!LaserAltimetry.MoveToTarget(global.CurrPlat.PlatName, MeaHeightPointList[index], (bool)RbAltLaser.IsChecked, ref err))
            {
                Common.Common.WriteMessage(false, ThisFile, "PlaceMaterialDataGrid_MouseDoubleClick", (int)SystemErr.ERR_ALTIMETRY, Lang.T("-->基板测高->移动到指定坐标失败!"));
                return;
            }

        }

        #endregion 基板测高

        /// <summary>
        /// 铣刀模式
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Rb_1Mill_Checked(object sender, RoutedEventArgs e)
        {
            if (Rb_1Mill.IsFocused && global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                Rb_2Saw.IsChecked = false;
                Cb_AngleSelect.Visibility = Visibility.Collapsed;
                Btn_Angle.Visibility = Visibility.Collapsed;
                Rb_Path2.Visibility = Visibility.Visible;
                Rb_Path3.Visibility = Visibility.Visible;
                Rb_Path4.Visibility = Visibility.Visible;
                Rb_Path5.Visibility = Visibility.Visible;
                Rb_Path6.Visibility = Visibility.Visible;
                Cb_Again.Visibility = Visibility.Visible;
                Cb_Return.Visibility = Visibility.Visible;
                int err = 0;
                global.LCut.MoveZToSafe(ref err);
                global.cutterType = CutterType.Milling;
            }
            MainWindow.cameraPage.SetCursor(false);
        }

        private void Rb_1Mill_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Rb_1Mill.IsFocused && global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                Rb_2Saw.IsChecked = true;
                Cb_AngleSelect.Visibility = Visibility.Visible;
                Btn_Angle.Visibility = Visibility.Visible;
                Rb_Path2.Visibility = Visibility.Hidden;
                Rb_Path3.Visibility = Visibility.Hidden;
                Rb_Path4.Visibility = Visibility.Hidden;
                Rb_Path5.Visibility = Visibility.Hidden;
                Rb_Path6.Visibility = Visibility.Hidden;
                Cb_Again.Visibility = Visibility.Hidden;
                Cb_Return.Visibility = Visibility.Hidden;
                Cb_AngleSelect.SelectedIndex = 1;
                int err = 0;
                global.LCut.MoveZToSafe(ref err);
                global.cutterType = CutterType.Saw;
            }
        }

        private void Rb_2Saw_Checked(object sender, RoutedEventArgs e)
        {
            if (Rb_2Saw.IsFocused && global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                Rb_1Mill.IsChecked = false;
                Cb_AngleSelect.Visibility = Visibility.Visible;
                Btn_Angle.Visibility = Visibility.Visible;
                Rb_Path2.Visibility = Visibility.Hidden;
                Rb_Path3.Visibility = Visibility.Hidden;
                Rb_Path4.Visibility = Visibility.Hidden;
                Rb_Path5.Visibility = Visibility.Hidden;
                Rb_Path6.Visibility = Visibility.Hidden;
                Cb_Again.Visibility = Visibility.Hidden;
                Cb_Return.Visibility = Visibility.Hidden;
                Cb_AngleSelect.SelectedIndex = 1;
                Rb_Path1.IsChecked = true;
                int err = 0;
                global.LCut.MoveZToSafe(ref err);
                global.cutterType = CutterType.Saw;
            }
            MainWindow.cameraPage.SetCursor(true, true);
        }

        private void Rb_2Saw_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Rb_2Saw.IsFocused && global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                Rb_1Mill.IsChecked = true;
                Cb_AngleSelect.Visibility = Visibility.Collapsed;
                Btn_Angle.Visibility = Visibility.Collapsed;
                Rb_Path2.Visibility = Visibility.Visible;
                Rb_Path3.Visibility = Visibility.Visible;
                Rb_Path4.Visibility = Visibility.Visible;
                Rb_Path5.Visibility = Visibility.Visible;
                Rb_Path6.Visibility = Visibility.Visible;
                Cb_Again.Visibility = Visibility.Visible;
                Cb_Return.Visibility = Visibility.Visible;
                int err = 0;
                global.LCut.MoveZToSafe(ref err);
                global.cutterType = CutterType.Milling;
            }
        }

        /// <summary>
        /// 切割窗口
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Bt_CutVision_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                EdgeInspectionToleranceOptions options = new EdgeInspectionToleranceOptions();
                options.PixelResolutionX = global.systemParameter.ResolutionX;
                options.PixelResolutionY = global.systemParameter.ResolutionY;
                options.BurrToleranceMm = global.systemParameter.CutUpperLimit;
                options.DentToleranceMm = global.systemParameter.CutLowerLimit;
                options.OverEdgeToleranceMm = global.systemParameter.CutUpperLimit;
                options.CopperLeakToleranceMm = global.systemParameter.CutLowerLimit;
                if (global.CurrPlat.PlatName == global.LPlat.PlatName)
                {
                    if (global.leftParameter.dt.Rows[PathIndex][2].ToString() == "100")
                    {
                        string ID = global.leftParameter.dt.Rows[PathIndex][14].ToString();
                        EdgeInspectJob job = new EdgeInspectJob();

                        if (global.leftParameter.NewVisionCut == null) global.leftParameter.NewVisionCut = new Dictionary<string, EdgeInspectJob>();
                        global.leftParameter.NewVisionCut.TryGetValue(ID, out job);
                        int repet = 0;

                    START:
                        Bitmap bitmap = null;
                        MainWindow.cameraPage.GetHobjectImage(global.LPlat.PlatName, ref bitmap);
                        if (bitmap == null)
                        {
                            Thread.Sleep(10);
                            if (repet < 5)
                            {
                                repet++;
                                goto START;
                            }
                        }

                        job = global.VisionCut.OpenSetupDialog((Bitmap)bitmap.Clone(), job, options);
                        if(job !=null)
                        {
                            global.leftParameter.NewVisionCut[ID] = job;
                        }
                        job = null;
                        bitmap.Dispose();
                    }
                    else
                    {
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请在档案中选中切割检测点位"), MessageButton.Yes, MessageLevel.Warn);
                    }
                }
                else if (global.CurrPlat.PlatName == global.RPlat.PlatName)
                {
                    if (global.rightParameter.dt.Rows[PathIndex][2].ToString() == "100")
                    {
                        if(global.IsDoubleSpindles)
                        {
                            options.PixelResolutionX = global.systemParameter.ResolutionX2;
                            options.PixelResolutionY = global.systemParameter.ResolutionY2;   
                        }
                        string ID = global.rightParameter.dt.Rows[PathIndex][14].ToString();
                        EdgeInspectJob job = new EdgeInspectJob();

                        if (global.rightParameter.NewVisionCut == null) global.rightParameter.NewVisionCut = new Dictionary<string, EdgeInspectJob>();
                        global.rightParameter.NewVisionCut.TryGetValue(ID, out job);

                        int repet = 0;

                    START:
                        Bitmap bitmap = null;
                        MainWindow.cameraPage.GetHobjectImage(global.RPlat.PlatName, ref bitmap);
                        if (bitmap == null)
                        {
                            Thread.Sleep(10);
                            if (repet < 5)
                            {
                                repet++;
                                goto START;
                            }
                        }


                        job = global.VisionCut.OpenSetupDialog((Bitmap)bitmap.Clone(),  job,options);
                        if(job != null)
                        {
                            global.rightParameter.NewVisionCut[ID] = job;
                        }
                        job = null;
                        bitmap.Dispose();
                    }
                    else
                    {
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请在档案中选中切割检测点位"), MessageButton.Yes, MessageLevel.Warn);
                    }
                }
            }
            catch
            {

            }
        }

        private void Cb_EdgeOffsetCheck_Checked(object sender, RoutedEventArgs e)
        {
            useEgeOffset = true;
        }

        private void Cb_EdgeOffsetCheck_Unchecked(object sender, RoutedEventArgs e)
        {
            useEgeOffset = false;
        }

        private void Cb_VisionCutCheck_Checked(object sender, RoutedEventArgs e)
        {
         
            //if (Cb_VisionCutCheck.Focusable)
            //{
                Cb_VisionCutCheck.Focusable = false;
                Rb_Path2.IsChecked = true;
          
            //}
        }

        private void Cb_VisionCutCheck_Unchecked(object sender, RoutedEventArgs e)
        {
            Cb_VisionCutCheck.Focusable = false;
        }

        private void Cb_AutoCutPtCheck_Checked(object sender, RoutedEventArgs e)
        {

            useAutoCutPt = true;
        }

        private void Cb_AutoCutPtCheck_Unchecked(object sender, RoutedEventArgs e)
        {

            useAutoCutPt = false;
        }

        private void Bt_EdgeFindPar_Click(object sender, RoutedEventArgs e)
        {
            PointF Pt = new PointF();

            Bitmap bmp = null;
            MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref bmp);

            Pt = MainWindow.cameraPage.GetCurrMousePos();
            EdgeSearchForOffset edgeSearchForOffset = new EdgeSearchForOffset();
            EdgeSearchPar par = new EdgeSearchPar();
            PointF mouseHW = new PointF((float)global.MouseWidth, (float)global.MouseHeight);
            par.ini(); par.pixPoint = Pt; par.roiWidthHeight = mouseHW;
            if (edgeSearchForOffset.OpenSetupDialog(bmp, ref par))
            {
                EdgeCutpar = par.Clone();
            }
        }

        private void Btn_EdgeOffsetPar_Click(object sender, RoutedEventArgs e)
        {
            if (EdgeOfsetSpecPopup.IsOpen)
                EdgeOfsetSpecPopup.IsOpen = false;
            else EdgeOfsetSpecPopup.IsOpen = true;
        }

        private void Btn_MuchMarkCancel_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Btn_EdgeOffsetOK_Click(object sender, RoutedEventArgs e)
        {
            if (global.CurrPlat.PlatName == 1) global.leftParameter.edgeOffsetMax = float.Parse(TB_Edge_Offset.Text);
            else if (global.CurrPlat.PlatName == 2) global.rightParameter.edgeOffsetMax = float.Parse(TB_Edge_Offset.Text);
            EdgeOfsetSpecPopup.IsOpen = false;
        }

        private void Btn_EdgeOffsetCancel_Click(object sender, RoutedEventArgs e)
        {
            EdgeOfsetSpecPopup.IsOpen = false;
        }

        private void Cb_PlungeCutCheck_Copy1_Checked(object sender, RoutedEventArgs e)
        {

        }

        #region 移载激光测高
        private void BtnAltAxis_Click(object sender, RoutedEventArgs e)
        {
            AxisPopup.Width = this.ActualWidth;
            AxisPopup.Height = this.ActualHeight;
            AxisPopup.VerticalOffset = -this.ActualHeight;
            AxisPopup.HorizontalOffset = 0;
            AxisPopup.IsOpen = true;
        }

        private void Btn_RLeft_Click(object sender, RoutedEventArgs e)
        {

            int nAxis = global.systemParameter.iAxisMR;
            if (nAxis != -1)
            {
                float pos = Convert.ToSingle(Cb_Step.Text);
                if (pos > 50)
                {
                    pos = 50f;
                }
                int dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    bool runstate = false;
                    global.motion.IsStop(nAxis, ref runstate, ref MoErr);
                    if (runstate)
                    {
                        global.motion.Move(nAxis, dir * pos, false, ref MoErr);
                    }
                }
                else
                {
                    ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Btn_RRight_Click(object sender, RoutedEventArgs e)
        {
            int nAxis = global.systemParameter.iAxisMR;
            if (nAxis != -1)
            {
                float pos = Convert.ToSingle(Cb_Step.Text);
                if (pos > 50)
                {
                    pos = 50f;
                }
                int dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    bool runstate = false;
                    global.motion.IsStop(nAxis, ref runstate, ref MoErr);
                    if (runstate)
                    {
                        global.motion.Move(nAxis, dir * pos, false, ref MoErr);
                    }
                }
                else
                {
                    ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void Bt_XLeft_Click(object sender, RoutedEventArgs e)
        {

            int nAxis = global.systemParameter.iAxisMX;
            int dir = -1;

            if (global.motion.Handle != (IntPtr)0)
            {
                bool runstate = false;
                global.motion.IsStop(nAxis, ref runstate, ref MoErr);
                if (runstate)
                {
                    AxisParameter ap = new AxisParameter();
                    float pos = Convert.ToSingle(Cb_Step.Text);
                    if (pos > 50)
                    {
                        ap.speed = global.systemParameter.ManualSpeed_MX;
                    }
                    else
                    {
                        ap.speed = pos*2;
                    }
                    global.motion.Move(nAxis, ap, dir * Convert.ToSingle(Cb_Step.Text), false, ref MoErr);
                    global.motion.WaitAxis(nAxis, ref MoErr);
                }
            }
            else
            {
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private void Bt_XRight_Click(object sender, RoutedEventArgs e)
        {

            int nAxis = global.systemParameter.iAxisMX;
            int dir = 1;
            if (global.motion.Handle != (IntPtr)0)
            {
                bool runstate = false;
                global.motion.IsStop(nAxis, ref runstate, ref MoErr);
                if (runstate)
                {
                    AxisParameter ap = new AxisParameter();
                    float pos = Convert.ToSingle(Cb_Step.Text);
                    if (pos > 50)
                    {
                        ap.speed = global.systemParameter.ManualSpeed_MX;
                    }
                    else
                    {
                        ap.speed = pos * 2;
                    }
                    global.motion.Move(nAxis, ap, dir * Convert.ToSingle(Cb_Step.Text), false, ref MoErr);
                    global.motion.WaitAxis(nAxis, ref MoErr);
                }
            }
            else
            {
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private void Bt_YTop_Click(object sender, RoutedEventArgs e)
        {
            int nAxis = global.CurrPlat.DevParameter.AxisIndex;
            int dir = -1;
            bool runstate = false;
            if (global.motion.Handle != (IntPtr)0)
            {
                if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
                {
                    global.motion.IsStop(nAxis, ref runstate, ref MoErr);
                    if (runstate)
                    {
                        AxisParameter ap = new AxisParameter();
                        if (nAxis == global.systemParameter.iAxisY1)
                        {
                            ap.speed = global.systemParameter.ManualSpeed_Y1;
                        }
                        else if (nAxis == global.systemParameter.iAxisY2)
                        {
                            ap.speed = global.systemParameter.ManualSpeed_Y2;
                        }
                        else
                        {
                            ap.speed = 50;
                        }
                        global.motion.Move(nAxis, ap, dir * Convert.ToSingle(Cb_Step.Text), false, ref MoErr);
                    }
                }
                else if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                {
                    dir = 1;
                    nAxis = global.systemParameter.iAxisMY;
                    global.motion.IsStop(nAxis, ref runstate, ref MoErr);
                    if (runstate)
                    {
                        AxisParameter ap = new AxisParameter();
                        float pos = Convert.ToSingle(Cb_Step.Text);
                        if (pos > 50)
                        {
                            ap.speed = global.systemParameter.ManualSpeed_MY;
                        }
                        else
                        {
                            ap.speed = pos * 2;
                        }

                        global.motion.Move(nAxis, ap, dir * Convert.ToSingle(Cb_Step.Text), false, ref MoErr);
                    }
                }
                global.motion.WaitAxis(nAxis, ref MoErr);
            }
            else
            {
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_YButton_Click(object sender, RoutedEventArgs e)
        {
            int nAxis = global.CurrPlat.DevParameter.AxisIndex;
            int dir = 1;
            bool runstate = false;
            if (global.motion.Handle != (IntPtr)0)
            {
                if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
                {
                    global.motion.IsStop(nAxis, ref runstate, ref MoErr);
                    if (runstate)
                    {
                        AxisParameter ap = new AxisParameter();
                        if (nAxis == global.systemParameter.iAxisY1)
                        {
                            ap.speed = global.systemParameter.ManualSpeed_Y1;
                        }
                        else if (nAxis == global.systemParameter.iAxisY2)
                        {
                            ap.speed = global.systemParameter.ManualSpeed_Y2;
                        }
                        else
                        {
                            ap.speed = 50;
                        }
                        global.motion.Move(nAxis, ap, dir * Convert.ToSingle(Cb_Step.Text), false, ref MoErr);
                    }
                }
                else if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                {
                    dir = -1;
                    nAxis = global.systemParameter.iAxisMY;
                    global.motion.IsStop(nAxis, ref runstate, ref MoErr);
                    if (runstate)
                    {
                        AxisParameter ap = new AxisParameter();
                        float pos = Convert.ToSingle(Cb_Step.Text);
                        if (pos > 50)
                        {
                            ap.speed = global.systemParameter.ManualSpeed_MY;
                        }
                        else
                        {
                            ap.speed = pos * 2;
                        }
                        global.motion.Move(nAxis, ap, dir * Convert.ToSingle(Cb_Step.Text), false, ref MoErr);
                    }
                }
                global.motion.WaitAxis(nAxis, ref MoErr);
            }
            else
            {
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_ZUp_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {

            int dir = -1;
            if (global.motion.Handle != (IntPtr)0)
            {
                bool runstate = false;
                int nAxis = global.systemParameter.iAxisMZ;
                global.motion.IsStop(nAxis, ref runstate, ref MoErr);
                if (runstate)
                {
                    AxisParameter ap = new AxisParameter();
                    ap.speed = Convert.ToSingle(Cb_Step.Text);
                    global.motion.Move(nAxis, ap, (MotionDirection)dir, ref MoErr);
                }
            }
            else
            {
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_ZUp_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (global.motion.Handle != (IntPtr)0)
            {
                int nAxis = global.systemParameter.iAxisMZ;
                global.motion.Stop(nAxis, ref MoErr, 2);
            }
        }

        private void Bt_ZDown_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            int dir = 1;
            if (global.motion.Handle != (IntPtr)0)
            {
                bool runstate = false;
                int nAxis = global.systemParameter.iAxisMZ;
                global.motion.IsStop(nAxis, ref runstate, ref MoErr);
                if (runstate)
                {
                    AxisParameter ap = new AxisParameter();
                    ap.speed = Convert.ToSingle(Cb_Step.Text);
                    global.motion.Move(nAxis, ap, (MotionDirection)dir, ref MoErr);
                }
            }
            else
            {
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_ZDown_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {

            if (global.motion.Handle != (IntPtr)0)
            {
                int nAxis = global.systemParameter.iAxisMZ;
                global.motion.Stop(nAxis, ref MoErr, 2);
            }
        }
        private void Bt_CameraPopupClose_Click(object sender, RoutedEventArgs e)
        {
            AxisPopup.IsOpen = false;
        }
        private TaskState _taskState = TaskState.IDEL;
        /// <summary>
        /// 平台移动到待机位
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnAltPlat_Click(object sender, RoutedEventArgs e)
        {
            if (_taskState == TaskState.WORK) return;
            _taskState = TaskState.WORK;
            Task.Run(() =>
            {
                try
                {
                    this.Dispatcher.Invoke(() =>
                    {
                        bool ret = global.motion.Move(global.systemParameter.iAxisMZ, 0, true, ref err);
                        if (!ret)
                        {
                            // 错误提示
                            Common.Common.WriteMessage(false, ThisFile, "BtnMoveToWorkPos_Click", (int)SystemErr.ERR_ALTIMETRY_WORKHEIGHT_FAIL, Lang.T("-->基板测高->移动到测高工作高度异常!"));
                            return;
                        }
                        ret = global.motion.WaitAxis(global.systemParameter.iAxisMZ, 0, 0.1f, ref err);
                        if (!ret)
                        {
                            // 错误提示
                            Common.Common.WriteMessage(false, ThisFile, "BtnMoveToWorkPos_Click", (int)SystemErr.ERR_ALTIMETRY_WORKHEIGHT_FAIL, Lang.T("-->基板测高->移动到测高工作高度异常!"));
                            return;
                        }
                        global.CurrPlat.MoveToSafe(false, ref err);
                    });
                }
                catch
                {

                }
                _taskState = TaskState.IDEL;
            });
        }
        #endregion

        int selectedIndex = 0;
        private void AltimetryTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            TabControl tabControl = sender as TabControl;
            if (tabControl == null) return;

            selectedIndex = tabControl.SelectedIndex;
        }

        private void CkbUserPlateAlt_Checked(object sender, RoutedEventArgs e)
        {
            PlateHeightTabItem.Visibility = Visibility.Visible;
            PlateHeightCheckDataGrid.Visibility = Visibility.Visible;
            if (global.CurrPlat.PlatName == 1)
            {
                global.leftParameter.UserPlateAlt = true;
            }
            else
            {
                global.rightParameter.UserPlateAlt = true;
            }
        }

        private void CkbUserPlateAlt_Unchecked(object sender, RoutedEventArgs e)
        {
            PlateHeightTabItem.Visibility = Visibility.Collapsed;
            PlateHeightCheckDataGrid.Visibility = Visibility.Collapsed;
            if (global.CurrPlat.PlatName == 1)
            {
                global.leftParameter.UserPlateAlt = false;
            }
            else
            {
                global.rightParameter.UserPlateAlt = false;
            }
        }

        private void CkbUseProductExistAlt_Checked(object sender, RoutedEventArgs e)
        {
            ExistHeightTabItem.Visibility = Visibility.Visible;
            ExistHeightCheckDataGrid.Visibility = Visibility.Visible;
            if (global.CurrPlat.PlatName == 1)
            {
                global.leftParameter.UserExistAlt = true;
            }
            else
            {
                global.rightParameter.UserExistAlt = true;
            }
        }

        private void CkbUseProductExistAlt_Unchecked(object sender, RoutedEventArgs e)
        {
            ExistHeightTabItem.Visibility = Visibility.Collapsed;
            ExistHeightCheckDataGrid.Visibility = Visibility.Collapsed;
            if (global.CurrPlat.PlatName == 1)
            {
                global.leftParameter.UserExistAlt = false;
            }
            else
            {
                global.rightParameter.UserExistAlt = false;
            }
        }

        private void PlateHeightCheckDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            //转到激光坐标
            if (PlateHeightCheckDataGrid.Items.Count == 0) return;
            int index = PlateHeightCheckDataGrid.SelectedIndex;
            if (index < 0) return;
            List<MeaHeightPointModel> PlatHeightPointList = new List<MeaHeightPointModel>();
            if (global.CurrPlat.PlatName == 1)
            {
                PlatHeightPointList = global.leftParameter.PlatHeightPointList;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                PlatHeightPointList = global.rightParameter.PlatHeightPointList;
            }
            if (!LaserAltimetry.MoveToTarget(global.CurrPlat.PlatName, PlatHeightPointList[index], (bool)RbAltLaser.IsChecked, ref err))
            {
                Common.Common.WriteMessage(false, ThisFile, "PlateHeightCheckDataGrid_MouseDoubleClick", (int)SystemErr.ERR_ALTIMETRY, Lang.T("-->基板测高->移动到指定坐标失败!"));
                return;
            }
        }

        private void ExistHeightCheckDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            //转到激光坐标
            if (ExistHeightCheckDataGrid.Items.Count == 0) return;
            int index = ExistHeightCheckDataGrid.SelectedIndex;
            if (index < 0) return;
            List<MeaHeightPointModel> ExistHeightPointList = new List<MeaHeightPointModel>();
            if (global.CurrPlat.PlatName == 1)
            {
                ExistHeightPointList = global.leftParameter.ExistHeightPointList;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                ExistHeightPointList = global.rightParameter.ExistHeightPointList;
            }
            if (!LaserAltimetry.MoveToTarget(global.CurrPlat.PlatName, ExistHeightPointList[index], (bool)RbAltLaser.IsChecked, ref err))
            {
                Common.Common.WriteMessage(false, ThisFile, "ExistHeightCheckDataGrid_MouseDoubleClick", (int)SystemErr.ERR_ALTIMETRY, Lang.T("-->基板测高->移动到指定坐标失败!"));
                return;
            }
        }

        private void DeletePath(int platName, int rowIndexM)
        {
            try
            {
                if (platName == 1)
                {
                    switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]))
                    {
                        case 1:
                        case 2:
                        case 4:
                        case 5:
                            global.leftParameter.dt.Rows.RemoveAt(rowIndexM);
                            for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                                global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                            if (rowIndexM > 0)
                                rowIndexM--;
                            break;
                        case 31:
                            global.leftParameter.dt.Rows.RemoveAt(rowIndexM + 1);
                            global.leftParameter.dt.Rows.RemoveAt(rowIndexM);
                            for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                                global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                            if (rowIndexM > 0)
                                rowIndexM--;
                            break;
                        case 32:
                            global.leftParameter.dt.Rows.RemoveAt(rowIndexM);
                            global.leftParameter.dt.Rows.RemoveAt(rowIndexM - 1);
                            for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                                global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                            if (rowIndexM - 1 > 0)
                                rowIndexM -= 2;
                            break;
                        case 61:
                            global.leftParameter.dt.Rows.RemoveAt(rowIndexM + 2);
                            global.leftParameter.dt.Rows.RemoveAt(rowIndexM + 1);
                            global.leftParameter.dt.Rows.RemoveAt(rowIndexM);
                            for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                                global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                            if (rowIndexM > 0)
                                rowIndexM--;
                            break;
                        case 62:
                            global.leftParameter.dt.Rows.RemoveAt(rowIndexM + 1);
                            global.leftParameter.dt.Rows.RemoveAt(rowIndexM);
                            global.leftParameter.dt.Rows.RemoveAt(rowIndexM - 1);
                            for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                                global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                            if (rowIndexM - 1 > 0)
                                rowIndexM -= 2;

                            break;
                        case 63:
                            global.leftParameter.dt.Rows.RemoveAt(rowIndexM);
                            global.leftParameter.dt.Rows.RemoveAt(rowIndexM - 1);
                            global.leftParameter.dt.Rows.RemoveAt(rowIndexM - 2);
                            for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                                global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                            if (rowIndexM - 2 > 0)
                                rowIndexM -= 3;
                            break;
                    }
                }
                else if (platName == 2)
                {
                    switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]))
                    {
                        case 1:
                        case 2:
                        case 4:
                        case 5:
                            global.rightParameter.dt.Rows.RemoveAt(rowIndexM);
                            for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                                global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                            if (rowIndexM > 0)
                                rowIndexM--;
                            break;
                        case 31:
                            global.rightParameter.dt.Rows.RemoveAt(rowIndexM + 1);
                            global.rightParameter.dt.Rows.RemoveAt(rowIndexM);
                            for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                                global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                            if (rowIndexM > 0)
                                rowIndexM--;
                            break;
                        case 32:
                            global.rightParameter.dt.Rows.RemoveAt(rowIndexM);
                            global.rightParameter.dt.Rows.RemoveAt(rowIndexM - 1);
                            for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                                global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                            if (rowIndexM - 1 > 0)
                                rowIndexM -= 2;
                            break;
                        case 61:
                            global.rightParameter.dt.Rows.RemoveAt(rowIndexM + 2);
                            global.rightParameter.dt.Rows.RemoveAt(rowIndexM + 1);
                            global.rightParameter.dt.Rows.RemoveAt(rowIndexM);
                            for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                                global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                            if (rowIndexM > 0)
                                rowIndexM--;
                            break;
                        case 62:
                            global.rightParameter.dt.Rows.RemoveAt(rowIndexM + 1);
                            global.rightParameter.dt.Rows.RemoveAt(rowIndexM);
                            global.rightParameter.dt.Rows.RemoveAt(rowIndexM - 1);
                            for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                                global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                            if (rowIndexM - 1 > 0)
                                rowIndexM -= 2;

                            break;
                        case 63:
                            global.rightParameter.dt.Rows.RemoveAt(rowIndexM);
                            global.rightParameter.dt.Rows.RemoveAt(rowIndexM - 1);
                            global.rightParameter.dt.Rows.RemoveAt(rowIndexM - 2);
                            for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                                global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                            if (rowIndexM - 2 > 0)
                                rowIndexM -= 3;
                            break;
                    }
                }
                RefreshDataGridFun();
            }
            catch { }
        }

    }

}
