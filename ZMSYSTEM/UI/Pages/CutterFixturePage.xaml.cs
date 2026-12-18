using Seprays.Model.Localization;
using Seprays.Core;
using Seprays.Core.Control;
using Seprays.Core.Tools;
using Seprays.Cutting.Interface;
using Seprays.Model;
using Seprays.Platform;
using System;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ZMSYSTEM.Common;
using ZMSYSTEM.Control;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;

namespace ZMSYSTEM.UI.Pages
{
    /// <summary>
    /// CutterFixtureWindow.xaml 的交互逻辑
    /// </summary>
    public partial class CutterFixturePage : Page
    {
        private const string ThisFile = "CutterFixturePage";
        public delegate void RefreshDataGridHandler();
        public event RefreshDataGridHandler RefreshDataGridFun;
        public LRParam leftParameter0;
        public LRParam rightParameter0;
        public SystemParam systemParameter0;
        public static bool Btn_CutterFixture3_Press = false;
        public int ASTEP = 0;
        public bool ARun = true;
        int MoErr = 0;
        public PointF BaseMarkPoint;
        public double Score;
        string msg = "";
        bool run = false;
        private CutterType Cutter = CutterType.Milling;
        public CutterFixturePage()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

            if (run)
            {
                MessageBox.Show(Lang.T("正在自动换刀中，不可以退出！"));
                return;
            }

            MainWindow.mainWindow.SetFunction2Style("ButtonStyle15");
            MainWindow.mainWindow.ShowMainMenu();
            if (!Common.Common.CompareObj(leftParameter0, global.leftParameter) || !Common.Common.CompareObj(rightParameter0, global.rightParameter) || !Common.Common.CompareObj(systemParameter0, global.systemParameter))
            {

                try
                {
                    if (!Directory.Exists(global.systemParameter.LeftProjPath))
                    {
                        Directory.CreateDirectory(global.systemParameter.LeftProjPath);
                    }
                    Common.Common.SaveProductData(true);
                    global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;

                    if (!Directory.Exists(global.systemParameter.RightProjPath))
                    {
                        Directory.CreateDirectory(global.systemParameter.RightProjPath);
                    }
                    Common.Common.SaveProductData(false);

                    Common.Common.SaveSystemData();
                }
                catch (Exception ex)
                {
                    MyLog.ErrLog(" ERR:" + ex);
                } 
                MainWindow.mainWindow.Btn_Exit.IsEnabled = true;
                MainWindow.mainWindow.Btn_Minimized.IsEnabled = true;

                Exit();
                MainWindow.mainWindow.Btn_Exit.IsEnabled = true;
                MainWindow.mainWindow.Btn_Minimized.IsEnabled = true;

            }
            else
            {
                Exit();
            }
        }

        public void Exit()
        {
            int err = 0;
            //MainWindow.Function2Status = 1;
            MainWindow.mainWindow.Btn_Function2.Style = FindResource("ButtonStyle15") as Style;
            MainWindow.mainWindow.InfoTable.Visibility = Visibility.Visible;
            MainWindow.mainWindow.InfopageContainer.Visibility = Visibility.Hidden;
            MainWindow.mainWindow.InfopageContainer.Source = new Uri("pages/HomePage.xaml", UriKind.RelativeOrAbsolute);
            MainWindow.mainWindow.sidePanel.Visibility = Visibility.Visible;
            MainWindow.cameraPage.CameraPopup.IsOpen = false;
            global.LCut.ChiefAxisStop(ref err);
            //global.LCut.SetChiefAxisCooling(false, ref err);
            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {
                global.RCut.ChiefAxisStop(ref err);
                //global.RCut.SetChiefAxisCooling(false, ref err);
            }
            global.CurrCut.MoveToCameraFocalDistance(false, false, ref MoErr);
            Common.Common.MoveRToSafe(ref MoErr);
           // RefreshDataGridFun();
            //MainWindow.mainWindow.SetMainWindowCutterDiameter(global.systemParameter.CutterDiameter);
            MainWindow.mainWindow.SetMainWindowCutterDiameter(global.leftParameter.CutterDiameter,global.rightParameter.CutterDiameter, global.systemParameter.CutterDiameter);
            MainWindow.mainWindow.UpdateProductionData();
            Common.Common.CloseAllLed();
            if (global.Machine.currMachineState == MachineState.OPERATE)
            {
                global.Machine.SetMachineState(MachineState.STANDBY);
            }
        }

        private void Btn_CutterFixture3_Click(object sender, RoutedEventArgs e)
        {
            Btn_CutterFixture3_Press = true;
            CutterSetWindow cutterSetWindow = new CutterSetWindow();
            cutterSetWindow.Width = MainWindow.mainWindow.InfopageContainer.Width;
            cutterSetWindow.Height = MainWindow.mainWindow.InfopageContainer.Height - 10;

            cutterSetWindow.Left = MainWindow.mainWindow.InfopageContainer.TransformToAncestor(MainWindow.mainWindow).Transform(new System.Windows.Point(0, 0)).X;//- (this.ActualWidth - cutterSetWindow.Width) / 2;
            cutterSetWindow.Top = MainWindow.mainWindow.InfopageContainer.TransformToAncestor(MainWindow.mainWindow).Transform(new System.Windows.Point(0, 0)).Y;// -160  - (this.ActualHeight - cutterSetWindow.Height) / 2;

            cutterSetWindow.ShowDialog();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            global.Machine.SetMachineState(MachineState.OPERATE);
            global.currentPage = CurrentPage.CutterFixturePage;
            Cb_Spline1.Visibility = Visibility.Collapsed;
            Cb_Spline2.Visibility = Visibility.Collapsed;
            if (global.systemParameter.spindlesType == SpindlesType.Saw)
            {
                Btn_CutterFixture1.Visibility = Visibility.Collapsed;
                Rb_1Mill.Visibility = Visibility.Hidden;
                Rb_1Mill.IsChecked = false;
                Rb_2Saw.Visibility = Visibility.Visible;
                Rb_2Saw.IsChecked = true;
                Btn_CutterFixture4.Visibility = Visibility.Collapsed;
            }
            else if (global.systemParameter.spindlesType == SpindlesType.Cutter || global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {
                Rb_1Mill.Visibility = Visibility.Visible;
                Rb_1Mill.IsChecked = true;
                Rb_2Saw.Visibility = Visibility.Hidden;
                Rb_2Saw.IsChecked = false;
                Btn_CutterFixture6.Visibility = Visibility.Collapsed;
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    Cb_Spline1.Visibility = Visibility.Visible;
                    Cb_Spline2.Visibility = Visibility.Visible;
                }
            }
            else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                Rb_1Mill.Visibility = Visibility.Visible;
                Rb_1Mill.IsChecked = true;
                Rb_2Saw.Visibility = Visibility.Visible;
                Rb_2Saw.IsChecked = false;
            }
            //设置手动换刀按钮状态
            int err = 0;
            Common.Common.SwitchToolChange(1, true, ref err);
            Common.Common.SwitchToolChange(2, true, ref err);
            if ((bool)Rb_1Mill.IsChecked)
            {
                if (global.LeftSpindle.Adjustable)
                {
                    Btn_CutterFixture4.Visibility = Visibility.Visible;
                }
                else
                {
                    Btn_CutterFixture4.Visibility = Visibility.Hidden;
                }
            }

            if ((bool)Rb_2Saw.IsChecked)
            {
                if (global.LeftSawSpindle.Adjustable)
                {
                    Btn_CutterFixture4.Visibility = Visibility.Visible;
                }
                else
                {
                    Btn_CutterFixture4.Visibility = Visibility.Hidden;
                }
            }


            MainWindow.cameraPage.canvas.IsEnabled = false;
            MainWindow.mainWindow.sidePanel.Visibility = Visibility.Hidden;
            global.cutterType = CutterType.Milling;
            float pos = 0;
            err = 0;
            //global.LPlat.RecvEvent -= CurrPlat_RecvEvent;
            //global.LPlat.RecvEvent += CurrPlat_RecvEvent;
            //if (global.RPlat != null)
            //{
            //    global.RPlat.RecvEvent -= CurrPlat_RecvEvent;
            //    global.RPlat.RecvEvent += CurrPlat_RecvEvent;
            //}
            global.LPlat.CurrPlatPos = PlatPos.SafePos;

            global.motion.WaitAxis(global.LPlat.DevParameter.AxisIndex, ref MoErr);
            global.motion.WaitAxis(global.LCut.AxisX, ref MoErr);
            global.motion.WaitAxis(global.LCut.AxisZ, ref MoErr);

            global.motion.GetPosition(global.LPlat.DevParameter.AxisIndex, ref pos, ref err);
            if (pos - global.systemParameter.SafeLocationY1 >= 50.1f)
            {
                MainWindow.cameraPage.canvas.IsEnabled = true;
                global.LPlat.CurrPlatPos = PlatPos.Workpos;
                global.CurrCut = global.LCut;
                MainWindow.cameraPage.CameraChange(1);
            }
            if (global.RPlat != null && !global.systemParameter.SinglePlatMode)
            {
                global.RPlat.CurrPlatPos = PlatPos.SafePos;
                global.motion.WaitAxis(global.RPlat.DevParameter.AxisIndex, ref MoErr);
                global.motion.WaitAxis(global.RCut.AxisX, ref MoErr);
                global.motion.WaitAxis(global.RCut.AxisZ, ref MoErr);

                global.motion.GetPosition(global.RPlat.DevParameter.AxisIndex, ref pos, ref err);
                if (pos - global.systemParameter.SafeLocationY2 >= 50.1f)
                {
                    MainWindow.cameraPage.canvas.IsEnabled = true;
                    global.RPlat.CurrPlatPos = PlatPos.Workpos;
                    global.CurrCut = global.RCut;
                    MainWindow.cameraPage.CameraChange(2);
                }
            }
            SetCameraCont();
            try
            {
                BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.LeftProjPath, global.systemParameter.LeftProjName);
                global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;
                if (global.leftParameter == null)
                    global.leftParameter = new LRParam();
                leftParameter0 = BinaryFormatterClass.Deserialize() as LRParam;
                if (leftParameter0 == null)
                    leftParameter0 = new LRParam();
                BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.RightProjPath, global.systemParameter.RightProjName);
                global.rightParameter = BinaryFormatterClass.Deserialize() as LRParam;
                if (global.rightParameter == null)
                    global.rightParameter = new LRParam();
                rightParameter0 = BinaryFormatterClass.Deserialize() as LRParam;
                if (rightParameter0 == null)
                    rightParameter0 = new LRParam();
                BinaryFormatterClass.filename = System.Windows.Forms.Application.StartupPath + "\\SysParam.dat";
                global.systemParameter = BinaryFormatterClass.Deserialize() as SystemParam;
                systemParameter0 = BinaryFormatterClass.Deserialize() as SystemParam;
            }
            catch { }
            global.LCut.RecvEvent -= CropChangeToolTaskPublicMethod_RecvEvent;
            global.LCut.RecvEvent += CropChangeToolTaskPublicMethod_RecvEvent;
            if (global.RCut != null)
            {
                global.RCut.RecvEvent -= CropChangeTool_RecvEvent;
                global.RCut.RecvEvent += CropChangeTool_RecvEvent;
            }
        }

        private void CropChangeToolTaskPublicMethod_RecvEvent(string sType, int flag)
        {
            int err = 0;
            switch (flag)
            {
                case (int)EventType.FINDMARK:
                    global.cameraOne.ExposureTime = global.leftParameter.LightTargetSet;
                    global.LCut.EventReturnFlag = Mark.MarkTool.FindCutterMark(1, ref err);
                    global.cameraOne.ExposureTime = global.leftParameter.LightFunction4;
                    break;
                case (int)EventType.CUTLENGTH_FAIL:
                case (int)EventType.DIAMETER_FAIL:
                    Common.Common.WriteMessage(false, ThisFile, "CropChangeToolTaskPublicMethod_RecvEvent", flag, Lang.T("操作:") + sType);
                    break;
                case (int)EventType.DIAMETER_SUCCESS:

                    break;
            }

            if (flag == -1)
            {
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("设备运行异常，异常详细信息：") + msg, MessageButton.Yes, MessageLevel.Warn);
            }
        }
        private void CropChangeTool_RecvEvent(string sType, int flag)
        {
            int err = 0;
            switch (flag)
            {
                case (int)EventType.FINDMARK:
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        global.cameraTwo.ExposureTime = global.rightParameter.LightTargetSet;
                    }
                    else
                    {
                        global.cameraOne.ExposureTime = global.rightParameter.LightTargetSet;
                    }
                    global.RCut.EventReturnFlag = Mark.MarkTool.FindCutterMark(2, ref err);
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        global.cameraTwo.ExposureTime = global.rightParameter.LightFunction4;
                    }
                    else
                    {
                        global.cameraOne.ExposureTime = global.rightParameter.LightFunction4;
                    }
                    break;
                case (int)EventType.CUTLENGTH_FAIL:
                case (int)EventType.DIAMETER_FAIL:
                    Common.Common.WriteMessage(false, ThisFile, "CropChangeTool_RecvEvent", flag, Lang.T("操作:") + sType);
                    break;
                case (int)EventType.DIAMETER_SUCCESS:

                    break;
            }
        }

        private void SetCameraCont()
        {
            MainWindow.cameraPage.lineV.Visibility = System.Windows.Visibility.Visible;
            MainWindow.cameraPage.lineH.Visibility = System.Windows.Visibility.Visible;
            //MainWindow.cameraPage.lineD.Visibility = System.Windows.Visibility.Visible;
            MainWindow.cameraPage.SetrectVisiblity(false);
            MainWindow.cameraPage.Setrect1Visiblity(true);
            MainWindow.cameraPage.SetDirecBtnVisual(true);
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
            int err = 0;
            bool ret = true;
            if (InitCompleted) return;
            if (run) return;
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
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        MainWindow.cameraPage.CameraChange(1);
                    }
                    switch (sType)
                    {
                        case "PlatClick":
                            if (global.LPlat.CurrPlatPos == PlatPos.SafePos)
                            {
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    global.MouseWidth = global.leftParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Width / (global.systemParameter.ResolutionX * global.CameraView_Width);
                                    global.MouseHeight = global.leftParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Height / (global.systemParameter.ResolutionY * global.CameraView_Height);
                                    MainWindow.cameraPage.SetCursor(0);
                                }));
                                ret = global.CurrCut.MoveInWorkPos(ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                ret = global.CurrCut.MoveToCameraFocalDistance(true, false, ref MoErr);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.canvas.IsEnabled = true;
                                }));
                            }
                            break;
                        case "PlatDoubleClick":
                            if (global.LPlat.CurrPlatPos == PlatPos.Workpos)
                            {
                                ret= global.CurrCut.MoveToCameraFocalDistance(false, false, ref MoErr);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                ret = global.CurrCut.MoveToSafePos(ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.canvas.IsEnabled = false;
                                }));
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
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        MainWindow.cameraPage.CameraChange(2);
                    }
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
                                    MainWindow.cameraPage.SetCursor(0);
                                }));
                                ret = global.CurrCut.MoveInWorkPos(ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                ret = global.CurrCut.MoveToCameraFocalDistance(true, false, ref MoErr);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.canvas.IsEnabled = true;
                                }));
                            }
                            break;
                        case "PlatDoubleClick":
                            if (global.RPlat.CurrPlatPos == PlatPos.Workpos)
                            {
                                ret = global.CurrCut.MoveToCameraFocalDistance(false, false, ref MoErr);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                ret = global.CurrCut.MoveToSafePos(ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.canvas.IsEnabled = false;
                                }));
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
                    msg = EnumTool.GetEnumDescription(e);
                Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
            }
        }
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            MainWindow.cameraPage.DisableCameraPopup();
            MainWindow.mainWindow.Window_PreviewKeyDown(sender, e);
            if (e.KeyStates == Keyboard.GetKeyStates(Key.A) && Keyboard.Modifiers == ModifierKeys.Control)
            {
                if (!Btn_CutterFixture3_Press)
                    Btn_CutterFixture3_Click(sender, e);
            }
        }

        int status1 = 1;
        private void Btn_CutterFixture1_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int err = 0;

                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    if (!(bool)Cb_Spline1.IsChecked && !(bool)Cb_Spline2.IsChecked)
                    {
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先勾选相应的主轴!"), MessageButton.Yes, MessageLevel.Warn);
                        return;
                    }
                }
                if (status1 == 1)
                {
                    status1 = 2;
                    Btn_CutterFixture1.Style = FindResource("ButtonStyle4") as Style;

                    if (global.CurrPlat.PlatName == 1)
                    {
                        global.systemParameter.CurSegmentNuber = 1;
                        global.systemParameter.CutterLength = 0;
                        global.systemParameter.CutDistance = 0;
                        global.LeftDiaMeasure = true;

                    }
                    else
                    {
                        global.systemParameter.CurSegmentNuber2 = 1;
                        global.systemParameter.CutterLength2 = 0;
                        global.systemParameter.CutDistance2 = 0;
                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                        {
                            global.RightDiaMeasure = true;
                        }
                        else if (global.systemParameter.spindlesType == SpindlesType.Cutter || global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                        {
                            global.LeftDiaMeasure = true;
                        }

                    }
                    Btn_Close.IsEnabled = false;
                    MainWindow.mainWindow.Btn_Exit.IsEnabled = false;
                    MainWindow.mainWindow.Btn_Minimized.IsEnabled = false; global.CurrCut.SetChiefAxisclamp(true, ref err);
                    global.CurrCut.SetChiefAxisclamp(true, ref err);
                }
                else
                {
                    status1 = 1;
                    Btn_CutterFixture1.Style = FindResource("ButtonStyle3") as Style;
                    global.CurrCut.SetChiefAxisclamp(false, ref err);
                    Btn_Close.IsEnabled = true;
                    MainWindow.mainWindow.Btn_Exit.IsEnabled = true;
                    MainWindow.mainWindow.Btn_Minimized.IsEnabled = true;
                }
            }
            catch
            {
                Btn_Close.IsEnabled = true;
                MainWindow.mainWindow.Btn_Exit.IsEnabled = true;
                MainWindow.mainWindow.Btn_Minimized.IsEnabled = true;

            }
        }

        /// <summary>
        /// 自动换刀逻辑
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        private void AutoToolChangeThreadFun(ref int err)
        {
            run = true;
            bool ret = true;
            bool complete = false;


            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {

                //if (global.LPlat.CurrPlatPos != PlatPos.Workpos && global.RPlat.CurrPlatPos != PlatPos.Workpos)
                //{
                //    Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["mes38"] as string, MessageButton.Yes, MessageLevel.Warn);
                //    goto ERR;
                //}
                //待添加双主轴逻辑
                if (global.CurrPlat.PlatName == global.LPlat.PlatName)
                {
                    global.systemParameter.CutDistance = 0;
                    global.systemParameter.CurSegmentNuber = 1;
                    global.systemParameter.CutterLength = 0;

                    if (global.systemParameter.LeftCutterNumber > 0)
                    {
                        ret = global.LCut.AutoChangeTool(CutterType.Milling, true, ref complete, ref err,true);
                        if (!ret)
                        {
                            if (err != 0)
                            {
                                string msg = Common.Common.GetErrDescription(err);
                                Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
                                goto ERR;
                            }
                        }
                        if (!complete)
                        {
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("换刀失败！"), MessageButton.Yes, MessageLevel.Error);
                            goto ERR;
                        }
                        else
                        {
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("换刀成功，请确认"), MessageButton.Yes, MessageLevel.None);
                            goto ERR;
                        }
                    }
                    else
                    {
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("当前平台已无刀具，请确认是否已更新刀具状态!"), MessageButton.Yes, MessageLevel.Warn);
                        goto ERR;
                    }
                }

                if (global.CurrPlat.PlatName == global.RPlat.PlatName)
                {
                    global.systemParameter.CutDistance2 = 0;
                    global.systemParameter.CurSegmentNuber2 = 1;
                    global.systemParameter.CutterLength2 = 0;
                    if (global.systemParameter.RightCutterNumber > 0)
                    {
                        ret = global.RCut.AutoChangeTool(CutterType.Milling, true, ref complete, ref err,true);
                        if (!ret)
                        {
                            if (err != 0)
                            {
                                string msg = Common.Common.GetErrDescription(err);
                                Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
                                goto ERR;
                            }
                        }
                        if (!complete)
                        {
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("换刀失败！"), MessageButton.Yes, MessageLevel.Error);
                            goto ERR;
                        }
                        else
                        {
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("换刀成功，请确认"), MessageButton.Yes, MessageLevel.None);
                            goto ERR;
                        }
                    }
                    else
                    {
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("当前平台已无刀具，请确认是否已更新刀具状态!"), MessageButton.Yes, MessageLevel.Warn);
                        goto ERR;
                    }
                }


            }
            else if (global.systemParameter.spindlesType == SpindlesType.Cutter || global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                global.systemParameter.CutDistance = 0;
                global.systemParameter.CurSegmentNuber = 1;
                global.systemParameter.CutterLength = 0;
                if (global.RPlat != null)
                {
                    //先判定剩余刀数 
                    //左平台有刀 先换左平台
                    if (global.systemParameter.LeftCutterNumber > 0)
                    {
                        ret = global.LCut.AutoChangeTool(CutterType.Milling, true, ref complete, ref err);
                        if (!ret)
                        {
                            if (err != (int)SystemErr.Err_Cutter_Inventory_Failed)
                            {
                                string msg = Common.Common.GetErrDescription(err);
                                Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
                                goto ERR;
                            }
                        }
                        if (!complete)
                        {
                            if (global.systemParameter.CutterTotalNum == global.systemParameter.platCutterNum)
                            {
                                string msg = Common.Common.GetErrDescription((int)SystemErr.Err_Cutter_Inventory_Failed);
                                Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", (int)SystemErr.Err_Cutter_Inventory_Failed, msg);
                                Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes);
                                goto ERR;
                            }
                            ret = global.RCut.AutoChangeTool(CutterType.Milling, false, ref complete, ref err);
                            if (!ret)
                            {
                                if (err != (int)SystemErr.Err_Cutter_Inventory_Failed)
                                {
                                    string msg = Common.Common.GetErrDescription(err);
                                    Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
                                    goto ERR;
                                }
                            }
                            if (!complete)
                            {
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("换刀失败！"), MessageButton.Yes, MessageLevel.Error);
                                goto ERR;
                            }
                        }
                        else
                        {
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("换刀成功，请确认"), MessageButton.Yes, MessageLevel.None);
                            goto ERR;
                        }
                    }
                    else
                    {
                        if (global.systemParameter.CutterTotalNum == global.systemParameter.platCutterNum)
                        {
                            string msg = Common.Common.GetErrDescription((int)SystemErr.Err_Cutter_Inventory_Failed);
                            Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", (int)SystemErr.Err_Cutter_Inventory_Failed, msg);
                            Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes);
                            goto ERR;
                        }
                        ret = global.RCut.AutoChangeTool(CutterType.Milling, true, ref complete, ref err);
                        if (!ret)
                        {
                            if (err != (int)SystemErr.Err_Cutter_Inventory_Failed)
                            {
                                string msg = Common.Common.GetErrDescription(err);
                                Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
                                goto ERR;
                            }
                        }
                        if (!complete)
                        {
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("换刀失败！"), MessageButton.Yes, MessageLevel.Error);
                            goto ERR;
                        }
                        else
                        {
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("换刀成功，请确认"), MessageButton.Yes, MessageLevel.None);
                            goto ERR;
                        }
                    }

                }
                else
                {
                    if (global.systemParameter.LeftCutterNumber > 0)
                    {
                        ret = global.LCut.AutoChangeTool(CutterType.Milling, true, ref complete, ref err);
                        if (!ret)
                        {
                            string msg = Common.Common.GetErrDescription(err);
                            Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
                            goto ERR;
                        }
                        if (!complete)
                        {
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("换刀失败！"), MessageButton.Yes, MessageLevel.Error);
                            goto ERR;
                        }
                        else
                        {
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("换刀成功，请确认"), MessageButton.Yes, MessageLevel.None);
                            goto ERR;
                        }
                    }
                    else
                    {
                        if (global.systemParameter.CutterTotalNum == global.systemParameter.platCutterNum)
                        {
                            string msg = Common.Common.GetErrDescription((int)SystemErr.Err_Cutter_Inventory_Failed);
                            Common.Common.WriteMessage(false, ThisFile, "ChangeToolThread", (int)SystemErr.Err_Cutter_Inventory_Failed, msg);
                            Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes);
                            goto ERR;
                        }
                    }
                }
            }
            this.Dispatcher.Invoke(() =>
            {
                Btn_ToolChangeOk.IsEnabled = true;
                Btn_CutterFixture1.IsEnabled = true;
                Btn_CutterFixture2.IsEnabled = true;
                Btn_CutterFixture3.IsEnabled = true;
                Btn_CutterFixture4.IsEnabled = true;
                Btn_CutterFixture5.IsEnabled = true;
                Btn_CutterFixture6.IsEnabled = true;
                Btn_Close.IsEnabled = true;
                MainWindow.mainWindow.Btn_Exit.IsEnabled = true;
                MainWindow.mainWindow.Btn_Minimized.IsEnabled = true;
                run = false;
            });
            return;
        ERR:
            this.Dispatcher.Invoke(() =>
            {
                Btn_ToolChangeOk.IsEnabled = true;
                Btn_CutterFixture1.IsEnabled = true;
                Btn_CutterFixture2.IsEnabled = true;
                Btn_CutterFixture3.IsEnabled = true;
                Btn_CutterFixture4.IsEnabled = true;
                Btn_CutterFixture5.IsEnabled = true;
                Btn_CutterFixture6.IsEnabled = true;
                Btn_Close.IsEnabled = true;
                MainWindow.mainWindow.Btn_Exit.IsEnabled = true;
                MainWindow.mainWindow.Btn_Minimized.IsEnabled = true;
                run = false;
            });
        }

        //int CutterFixture2 = 0;
        private void Btn_CutterFixture2_Click(object sender, RoutedEventArgs e)
        {
            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {
                if (!(bool)Cb_Spline1.IsChecked && !(bool)Cb_Spline2.IsChecked)
                {
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先勾选相应的主轴!"), MessageButton.Yes, MessageLevel.Warn);
                    return;
                }
            }
            Common.Common.WriteMessage(true, ThisFile, "KnifeChange", 0, Lang.T("换刀按钮被按下"));
            int err = 0;
            try
            {
                Btn_CutterFixture1.IsEnabled = false;
                Btn_CutterFixture2.IsEnabled = false;
                Btn_CutterFixture3.IsEnabled = false;
                Btn_CutterFixture4.IsEnabled = false;
                Btn_CutterFixture5.IsEnabled = false;
                Btn_CutterFixture6.IsEnabled = false;
                Btn_Close.IsEnabled = false;
                MainWindow.mainWindow.Btn_Exit.IsEnabled = false;
                MainWindow.mainWindow.Btn_Minimized.IsEnabled = false;

                global.LCut.SysParam = global.systemParameter;
                if (global.RCut != null)
                {
                    global.RCut.SysParam = global.systemParameter;
                }
                if (global.systemParameter.ToolChangeMode == 1)
                {
                    if ((bool)Rb_1Mill.IsChecked)
                    {
                        Cutter = CutterType.Milling;
                        if (MessageWindow.Show(MainWindow.cameraPage.canvas.Width, MainWindow.mainWindow.InfoBorder.Height * 2 / 3, "", Lang.T("请确认是否开始自动换刀")) == false)
                        {
                            Btn_CutterFixture1.IsEnabled = true;
                            Btn_CutterFixture2.IsEnabled = true;
                            Btn_CutterFixture3.IsEnabled = true;
                            if (global.systemParameter.spindlesType != SpindlesType.Saw)
                                Btn_CutterFixture4.IsEnabled = true;
                            else
                                Btn_CutterFixture4.IsEnabled = false;
                            Btn_CutterFixture5.IsEnabled = true;
                            if (global.systemParameter.spindlesType != SpindlesType.Cutter)
                                Btn_CutterFixture6.IsEnabled = true;
                            else
                                Btn_CutterFixture4.IsEnabled = false;
                            Btn_Close.IsEnabled = true;
                            MainWindow.mainWindow.Btn_Exit.IsEnabled = true;
                            MainWindow.mainWindow.Btn_Minimized.IsEnabled = true;
                            return;
                        }
                        if (global.systemParameter.CutterNumber == 0)
                        {
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("刀具库存为零，请先添加刀具库存！"), MessageButton.Yes, MessageLevel.Error);
                            Btn_CutterFixture1.IsEnabled = true;
                            Btn_CutterFixture2.IsEnabled = true;
                            Btn_CutterFixture3.IsEnabled = true;
                            if (global.systemParameter.spindlesType != SpindlesType.Saw)
                                Btn_CutterFixture4.IsEnabled = true;
                            else
                                Btn_CutterFixture4.IsEnabled = true;
                            Btn_CutterFixture5.IsEnabled = true;
                            if (global.systemParameter.spindlesType != SpindlesType.Cutter)
                                Btn_CutterFixture6.IsEnabled = true;
                            else
                                Btn_CutterFixture6.IsEnabled = false;
                            Btn_Close.IsEnabled = true;
                            MainWindow.mainWindow.Btn_Exit.IsEnabled = true;
                            MainWindow.mainWindow.Btn_Minimized.IsEnabled = true;
                            return;
                        }

                        new Thread(() =>
                        {
                            AutoToolChangeThreadFun(ref err);
                        }).Start();

                    }
                    else if ((bool)Rb_2Saw.IsChecked)
                    {
                        Cutter = CutterType.Saw;
                        lb_CutterTitle.Text = Lang.T("更换锯片");
                        Tb_CutterDiameter.Visibility = Visibility.Collapsed;
                        ToolChangePopup.VerticalOffset = -ToolChangePopupGrid.Height;
                        ToolChangePopup.HorizontalOffset = -ToolChangePopupGrid.Width;
                        ToolChangePopup.IsOpen = true;
                    }

                }
                else
                {
                    if ((bool)Rb_2Saw.IsChecked)
                    {
                        Cutter = CutterType.Saw;
                        lb_CutterTitle.Text = Lang.T("更换锯片");
                        Tb_CutterDiameter.Visibility = Visibility.Collapsed;
                    }
                    else if ((bool)Rb_1Mill.IsChecked)
                    {
                        Cutter = CutterType.Milling;
                        lb_CutterTitle.Text = Lang.T("更换铣刀？");
                        Tb_CutterDiameter.Text = Lang.T("(铣刀直径:") + global.systemParameter.CutterDiameter.ToString("f2") + "mm)";

                    }
                    ToolChangePopup.VerticalOffset = -ToolChangePopupGrid.Height;
                    ToolChangePopup.HorizontalOffset = -ToolChangePopupGrid.Width;
                    ToolChangePopup.IsOpen = true;
                }
            }
            catch { }
        }

        private void Btn_ToolChangeCheckOk_Click(object sender, RoutedEventArgs e)
        {
            global.systemParameter.CurSegmentNuber = 1;
            global.systemParameter.CutterLength = 0;
            Btn_CutterFixture1.IsEnabled = false;
            Btn_CutterFixture2.IsEnabled = false;
            Btn_CutterFixture3.IsEnabled = false;
            Btn_CutterFixture4.IsEnabled = false;
            Btn_CutterFixture5.IsEnabled = false;
            Btn_CutterFixture6.IsEnabled = false;
            ToolChangeCheckPopup.IsOpen = false;
            Btn_Close.IsEnabled = false;
            MainWindow.mainWindow.Btn_Exit.IsEnabled = false;
            MainWindow.mainWindow.Btn_Minimized.IsEnabled = false;
            global.systemParameter.CutDistance = 0;

            MainWindow.mainWindow.UpdateProductionData();
        }

        int status2 = 1;
        private void Btn_MainShaftColletChuck_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int err = 0;
                if (status2 == 1)
                {
                    status2 = 2;
                    Btn_CutterFixture1.Style = FindResource("ButtonStyle9") as Style;
                    global.CurrCut.SetChiefAxisclamp(true, ref err);
                }
                else
                {
                    status2 = 1;
                    Btn_CutterFixture1.Style = FindResource("ButtonStyle8") as Style;
                    global.CurrCut.SetChiefAxisclamp(false, ref err);
                }
            }
            catch { }
        }

        private void Btn_ToolChangeOk_Click(object sender, RoutedEventArgs e)
        {
            Thread toolChangeOkThreadFun = new Thread(ToolChangeOkThreadFun);
            toolChangeOkThreadFun.IsBackground = true;
            toolChangeOkThreadFun.Start();
            Btn_ToolChangeOk.IsEnabled = false;
            ToolChangePopup.IsOpen = false;
        }

        /// <summary>
        /// 手动换刀
        /// </summary>
        private void ToolChangeOkThreadFun()
        {
            int err = 0;
            run = true;
            bool ret = global.CurrCut.MoveZToSafe(ref err);
            if (!ret)
            {
                Common.Common.ShowMessageBox(Common.Common.GetErrDescription(err));
                goto ERR;
            }
            //关闭盖板
            if (global.RPlat != null)
            {
                string msg = "";
                ret = Common.Common.CloseCover(ref msg);
                if (!ret)
                {
                    MessageBox.Show(msg);
                    goto ERR;
                }
                //右平台移动到安全位
                ret = global.RPlat.MoveToSafebyTask(ref err);
                if (!ret)
                {
                    Common.Common.ShowMessageBox(Common.Common.GetErrDescription(err));
                    goto ERR;
                }
                if (!global.IsDoubleSpindles && global.systemParameter.CutterTotalNum == global.systemParameter.platCutterNum)
                {
                    global.CurrCut = global.LCut;
                }
                ret = global.CurrCut.ManualChangeTool(Cutter, ref err,true);
                this.Dispatcher.Invoke(() =>
                {
                    ToolChangePopup.IsOpen = false;
                });
                if (ret)
                {
                    Application.Current.Dispatcher.Invoke(new Action(() =>
                    {
                        ManualWindow manual = new ManualWindow(global.CurrCut, Cutter);
                        manual.ShowDialog();
                    }));

                    global.LPlat.MoveToSafe(false, ref err);
                    if (global.RPlat != null)
                    {
                        global.RPlat.CoverUp(ref err);
                        global.RPlat.CoverOpen(ref err);
                    }

                }
                else
                {
                    Common.Common.ShowMessageBox(Lang.T("移动到换刀位置失败") + Common.Common.GetErrDescription(err));
                    goto ERR;
                }

            }
            else
            {
                //直接进行手动换刀
                ret = global.LCut.ManualChangeTool(Cutter, ref err,true);
                this.Dispatcher.Invoke(() =>
                {
                    ToolChangePopup.IsOpen = false;
                });
                if (ret)
                {
                    Application.Current.Dispatcher.Invoke(new Action(() =>
                    {
                        ManualWindow manual = new ManualWindow(global.CurrCut, Cutter);
                        manual.ShowDialog();
                    }));
                    global.LPlat.MoveToSafe(false,ref err);
                }
                else
                {
                    Common.Common.ShowMessageBox(Lang.T("移动到换刀位置失败") + Common.Common.GetErrDescription(err));
                    goto ERR;
                }
            }

            this.Dispatcher.Invoke(() =>
            {
                Btn_ToolChangeOk.IsEnabled = true;
                Btn_CutterFixture1.IsEnabled = true;
                Btn_CutterFixture2.IsEnabled = true;
                Btn_CutterFixture3.IsEnabled = true;
                if (global.systemParameter.spindlesType != SpindlesType.Saw)
                    Btn_CutterFixture4.IsEnabled = true;
                else
                    Btn_CutterFixture4.IsEnabled = false;
                Btn_CutterFixture5.IsEnabled = true;

                if (global.systemParameter.spindlesType != SpindlesType.Cutter)
                    Btn_CutterFixture6.IsEnabled = true;
                else
                    Btn_CutterFixture6.IsEnabled = false;

                Btn_Close.IsEnabled = true;
                MainWindow.mainWindow.Btn_Exit.IsEnabled = true;
                MainWindow.mainWindow.Btn_Minimized.IsEnabled = true;                run = false;
            });

            Common.Common.WriteMessage(true, ThisFile, "KnifeChange", 0, Lang.T("换刀完成"));

            return;
        ERR:

            this.Dispatcher.Invoke(() =>
            {
                Btn_ToolChangeOk.IsEnabled = true;
                Btn_CutterFixture1.IsEnabled = true;
                Btn_CutterFixture2.IsEnabled = true;
                Btn_CutterFixture3.IsEnabled = true;
                if (global.systemParameter.spindlesType != SpindlesType.Saw)
                    Btn_CutterFixture4.IsEnabled = true;
                else
                    Btn_CutterFixture4.IsEnabled = false;
                Btn_CutterFixture5.IsEnabled = true;

                if (global.systemParameter.spindlesType != SpindlesType.Cutter)
                    Btn_CutterFixture6.IsEnabled = true;
                else
                    Btn_CutterFixture6.IsEnabled = false;

                Btn_Close.IsEnabled = true;
                MainWindow.mainWindow.Btn_Exit.IsEnabled = true;
                MainWindow.mainWindow.Btn_Minimized.IsEnabled = true;              
                run = false;
            });

            Common.Common.WriteMessage(true, ThisFile, "KnifeChange", 0, Lang.T("换刀失败！"));
        }

        private void Btn_ToolChangeCancel_Click(object sender, RoutedEventArgs e)
        {
            Btn_ToolChangeOk.IsEnabled = true;
            Btn_CutterFixture1.IsEnabled = true;
            Btn_CutterFixture2.IsEnabled = true;
            Btn_CutterFixture3.IsEnabled = true;
            if (global.systemParameter.spindlesType != SpindlesType.Saw)
                Btn_CutterFixture4.IsEnabled = true;
            else
                Btn_CutterFixture4.IsEnabled = false;
            Btn_CutterFixture5.IsEnabled = true;

            if (global.systemParameter.spindlesType != SpindlesType.Cutter)
                Btn_CutterFixture6.IsEnabled = true;
            else
                Btn_CutterFixture6.IsEnabled = false;

            Btn_Close.IsEnabled = true;
            ToolChangePopup.IsOpen = false;

            MainWindow.mainWindow.Btn_Exit.IsEnabled = true;
            MainWindow.mainWindow.Btn_Minimized.IsEnabled = true;     
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            int err = 0;
            Common.Common.SwitchToolChange(1, false, ref err);
            Common.Common.SwitchToolChange(2, false, ref err);
            if (global.LPlat != null)
            {
                global.LCut.RecvEvent -= CropChangeToolTaskPublicMethod_RecvEvent;
                //global.LPlat.RecvEvent -= CurrPlat_RecvEvent;
            }
            if (global.RPlat != null)
            {
                //global.RPlat.RecvEvent -= CurrPlat_RecvEvent;
                global.RCut.RecvEvent -= CropChangeTool_RecvEvent;
            }
            Common.PublicModelMethod.FlushMemory();
        }

        private void Cb_1Plate_Checked(object sender, RoutedEventArgs e)
        {
            //global.CurrPlat.RecvEvent -= CurrPlat_RecvEvent;
            global.CurrPlat = global.LPlat;
            global.CurrCut = global.LCut;
            //global.CurrPlat.RecvEvent += CurrPlat_RecvEvent;
        }

        private void Cb_2Plate_Checked(object sender, RoutedEventArgs e)
        {
            //global.CurrPlat.RecvEvent -= CurrPlat_RecvEvent;
            global.CurrPlat = global.RPlat;
            global.CurrCut = global.RCut;
            //global.CurrPlat.RecvEvent += CurrPlat_RecvEvent;
        }

        private int CutterFixture4 = 0;
        /// <summary>
        /// 主轴转速设定
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_CutterFixture4_Click(object sender, RoutedEventArgs e)
        {
            if (CutterFixture4 == 0)
            {
                CutterFixture4 = 1;
                if (global.CurrPlat.PlatName == 1)
                {
                    Tb_SpindleSpeed.Text = global.systemParameter.SpindleSpeed.ToString();
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        Tb_SpindleSpeed.Text = global.systemParameter.SpindleSpeed2.ToString();
                    }
                    else
                    {
                        Tb_SpindleSpeed.Text = global.systemParameter.SpindleSpeed.ToString();
                    }
                }
                System.Windows.Point mousePoint = Mouse.GetPosition(Btn_CutterFixture4);
                SpindlePopup.VerticalOffset = 10;
                SpindlePopup.HorizontalOffset = 10;
                SpindlePopup.IsOpen = true;
                SawPopup.IsOpen = false;
            }
            else
            {
                CutterFixture4 = 0;
                SpindlePopup.IsOpen = false;
            }
        }
        private void Tb_PreviewTextInput1(object sender, TextCompositionEventArgs e)
        {
            try
            {
                var textBox = sender as TextBox;
                //这是对中文值的判断
                if (textBox == null) return;
                textBox.SetValue(InputMethod.IsInputMethodEnabledProperty, false);

                Regex numbeRegex = new Regex("^[0-9]*$");
                e.Handled = !Common.RegexMatch.IsNonZeroInt(textBox.Text.Insert(
                                 textBox.SelectionStart, e.Text));
                //textBox.Text = textBox.Text.Trim();
            }
            catch
            {

            }
        }
        /// <summary>
        /// 设置转速
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_SpindleSet_Click(object sender, RoutedEventArgs e)
        {
            if (global.CurrPlat.PlatName == 1)
            {
                global.LeftSpindle.RunSpeed = Convert.ToInt32(Tb_SpindleSpeed.Text);
                global.systemParameter.SpindleSpeed = Convert.ToInt32(Tb_SpindleSpeed.Text);
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                global.RightSpindle.RunSpeed = Convert.ToInt32(Tb_SpindleSpeed.Text);
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    global.systemParameter.SpindleSpeed2 = Convert.ToInt32(Tb_SpindleSpeed.Text);
                }
                else
                {
                    global.systemParameter.SpindleSpeed = Convert.ToInt32(Tb_SpindleSpeed.Text);
                }
            }

            Common.Common.SaveSystemData();
        }

        private void Tb_SpindleSpeed_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (global.LeftSpindle != null)
                {
                    if (Convert.ToInt32(Tb_SpindleSpeed.Text) < global.LeftSpindle.MinSpeed)
                    {
                        Tb_SpindleSpeed.Text = global.LeftSpindle.MinSpeed.ToString();
                    }
                    if (Convert.ToInt32(Tb_SpindleSpeed.Text) > global.LeftSpindle.MaxSpeed)
                    {
                        Tb_SpindleSpeed.Text = global.LeftSpindle.MaxSpeed.ToString();
                    }
                }
            }
            catch
            {

            }
        }

        private void Btn_SpindleGet_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int speed = 0;
                int err = 0;
                if (global.CurrPlat.PlatName == 1)
                {
                    global.LeftSpindle.GetSpeed(ref speed, ref err);
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    global.RightSpindle.GetSpeed(ref speed, ref err);
                }
                else
                {
                    global.LeftSpindle.GetSpeed(ref speed, ref err);
                }
                Tb_CurrentSpeed.Text = speed.ToString();
            }
            catch
            {

            }
        }

        private void Cb_SpindleRun_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_SpindleRun.Focusable)
            {
                try
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        int err = 0;
                        if ((bool)Rb_1Mill.IsChecked)
                        {
                            global.CurrCut.ChiefAxisStart(CutterType.Milling, ref err);
                        }
                        else if ((bool)Rb_2Saw.IsChecked)
                        {
                            global.CurrCut.ChiefAxisStart(CutterType.Saw, ref err);
                        }
                    }));

                }
                catch { }
            }
        }

        private void Cb_SpindleRun_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Cb_SpindleRun.Focusable)
            {
                try
                {
                    int err = 0;
                    global.CurrCut.ChiefAxisStop(ref err);
                }
                catch { }
            }
        }

        private int CutterFixture6 = 0;
        /// <summary>
        /// 锯片主轴转速设定
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_CutterFixture6_Click(object sender, RoutedEventArgs e)
        {
            if (CutterFixture6 == 0)
            {
                CutterFixture6 = 1;
                if (global.CurrPlat.PlatName == 1)
                {
                    Tb_SawSpeed.Text = global.systemParameter.SawSpeed.ToString();
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleSaw)
                    {
                        Tb_SawSpeed.Text = global.systemParameter.SawSpeed2.ToString();
                    }
                    else
                    {
                        Tb_SawSpeed.Text = global.systemParameter.SawSpeed.ToString();
                    }
                }
                System.Windows.Point mousePoint = Mouse.GetPosition(Btn_CutterFixture6);
                SawPopup.VerticalOffset = 10;
                SawPopup.HorizontalOffset = 10;
                SawPopup.IsOpen = true;
                SpindlePopup.IsOpen = false;
            }
            else
            {
                CutterFixture6 = 0;
                SawPopup.IsOpen = false;
            }
        }

        private void Tb_SawSpeed_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (global.LeftSawSpindle == null) return;
                if (Convert.ToInt32(Tb_SawSpeed.Text) < global.LeftSawSpindle.MinSpeed)
                {
                    Tb_SawSpeed.Text = global.LeftSawSpindle.MinSpeed.ToString();
                }
                if (Convert.ToInt32(Tb_SawSpeed.Text) > global.LeftSawSpindle.MaxSpeed)
                {
                    Tb_SawSpeed.Text = global.LeftSawSpindle.MaxSpeed.ToString();
                }
            }
            catch
            {

            }
        }

        private void Btn_SawSet_Click(object sender, RoutedEventArgs e)
        {
            if (global.CurrPlat.PlatName == 1)
            {
                global.LeftSawSpindle.RunSpeed = Convert.ToInt32(Tb_SawSpeed.Text);
                global.systemParameter.SawSpeed = Convert.ToInt32(Tb_SawSpeed.Text);
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                global.RightSawSpindle.RunSpeed = Convert.ToInt32(Tb_SawSpeed.Text);
                if (global.systemParameter.spindlesType == SpindlesType.DoubleSaw)
                {
                    global.systemParameter.SawSpeed2 = Convert.ToInt32(Tb_SawSpeed.Text);
                }
                else
                {
                    global.systemParameter.SawSpeed = Convert.ToInt32(Tb_SawSpeed.Text);
                }
            }

            Common.Common.SaveSystemData();
        }

        private void Cb_SawRun_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_SawRun.Focusable)
            {
                try
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        int err = 0;
                        if ((bool)Rb_2Saw.IsChecked)
                        {
                            //global.CurrCut.SetChiefAxisCooling(true, ref err);
                            global.CurrCut.ChiefAxisStart(CutterType.Saw, ref err);
                            if (err != 0)
                            {
                                string msg = Common.Common.GetErrDescription(err);
                                Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
                            }
                        }
                    }));

                }
                catch { }
            }
        }

        private void Cb_SawRun_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Cb_SawRun.Focusable)
            {
                try
                {
                    int err = 0;
                    global.CurrCut.ChiefAxisStop(ref err);
                    //global.CurrCut.SetChiefAxisCooling(false, ref err);
                }
                catch { }
            }
        }

        private void Btn_SawGet_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int speed = 0;
                int err = 0;
                if (global.CurrPlat.PlatName == 1)
                {
                    global.LeftSawSpindle.GetSpeed(ref speed, ref err);
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    global.RightSawSpindle.GetSpeed(ref speed, ref err);
                }
                Tb_SawCurrentSpeed.Text = speed.ToString();
            }
            catch
            {

            }
        }

        private void Rb_1Mill_Checked(object sender, RoutedEventArgs e)
        {
            if (Rb_1Mill.Focusable)
            {
                Btn_CutterFixture4.IsEnabled = true;
                Btn_CutterFixture6.IsEnabled = false;
                SawPopup.IsOpen = false;
                Rb_2Saw.IsChecked = false;
            }

        }

        private void Rb_1Mill_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Rb_1Mill.Focusable)
            {
                Btn_CutterFixture4.IsEnabled = false;
                Btn_CutterFixture6.IsEnabled = true;
                SawPopup.IsOpen = false;
                SpindlePopup.IsOpen = false;
                Rb_2Saw.IsChecked = true;
            }
        }

        private void Rb_2Saw_Checked(object sender, RoutedEventArgs e)
        {
            if (Rb_2Saw.Focusable)
            {
                Btn_CutterFixture4.IsEnabled = false;
                Btn_CutterFixture6.IsEnabled = true;
                SpindlePopup.IsOpen = false;
                Rb_1Mill.IsChecked = false;
            }
        }

        private void Rb_2Saw_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Rb_2Saw.Focusable)
            {
                Btn_CutterFixture4.IsEnabled = true;
                Btn_CutterFixture6.IsEnabled = false;
                SawPopup.IsOpen = false;
                Rb_1Mill.IsChecked = true;
            }
        }

        /// <summary>
        /// 主轴1
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Cb_Spline1_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_Spline1.Focusable)
            {
                Cb_Spline2.IsChecked = false;
                global.CurrPlat = global.LPlat;
                global.CurrCut = global.LCut;
                MainWindow.cameraPage.CameraChange(1);
                global.MouseWidth = global.leftParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Width / (global.systemParameter.ResolutionX * global.CameraView_Width);
                global.MouseHeight = global.leftParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Height / (global.systemParameter.ResolutionY * global.CameraView_Height);
                MainWindow.cameraPage.SetCursor(0);
            }
        }

        private void Cb_Spline2_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_Spline2.Focusable)
            {
                Cb_Spline1.IsChecked = false;
                global.CurrPlat = global.RPlat;
                global.CurrCut = global.RCut;
                MainWindow.cameraPage.CameraChange(2);
                MainWindow.cameraPage.SetCursor(0);
                global.MouseWidth = global.rightParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Width / (global.systemParameter.ResolutionX2 * global.CameraView_Width);
                global.MouseHeight = global.rightParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Height / (global.systemParameter.ResolutionY2 * global.CameraView_Height);
            }
        }
    }
}
