using Seprays.Model.Localization;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using ZMSYSTEM.Common;
using ZMSYSTEM.Altimetry;
using System.Globalization;
using Seprays.Motion;
using Seprays.Platform;

using Seprays.Core;
using Seprays.Model;
using Seprays.Core.Tools;
using Seprays.Core.Control;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;

namespace ZMSYSTEM.UI.Pages
{
    /// <summary>
    /// WorkingHeightPage.xaml 的交互逻辑
    /// </summary>
    public partial class WorkingHeightPage : Page, IPageBase
    {

        private const string ThisFile = "WorkingHeightPage";
        int MoErr = 0;
        private bool InitCompleted = false;
        private PointF xyPonit = new PointF(0,0);
        private TaskState state = TaskState.IDEL;
        private PointF start = new  PointF(0,0);
        private bool _isLaserMeasuring = false;
        public WorkingHeightPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {

            Common.Common.WriteMessage(true, ThisFile, "Page_Loaded", (int)SystemErr.Err_None, Lang.T("作业高度界面加载完成"));
            // 设定相机亮度
            global.Machine.SetMachineState(MachineState.OPERATE);
            global.cameraOne.ExposureTime = global.leftParameter.LightFunction6;
            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {
                global.cameraTwo.ExposureTime = global.rightParameter.LightFunction6;
            }
            MainWindow.cameraPage.Cb_EnableCursor.Visibility = Visibility.Hidden;
            MainWindow.cameraPage.Cb_MillingCutterMarkLine.Visibility = Visibility.Hidden;
             if (global.curUserAccount.UserName != "Developer")
            {
                MainWindow.cameraPage.Btn_Grage.Visibility = Visibility.Hidden;
            }
            global.currentPage = CurrentPage.WorkingHeightPage;
            global.Machine.SetMachineState(MachineState.OPERATE);
            MainWindow.cameraPage.canvas.IsEnabled = false;
            MainWindow.mainWindow.sidePanel.Visibility = Visibility.Hidden;
            global.cutterType = CutterType.Milling;
            if (global.systemParameter.spindlesType == SpindlesType.Cutter || global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {
                Rb_1Mill.Visibility = Visibility.Visible;
                Rb_1Mill.IsChecked = true;
                Rb_2Saw.Visibility = Visibility.Hidden;
                Rb_2Saw.IsChecked = false;
                Cb_AngleSelect.Visibility = Visibility.Hidden;
                Btn_Angle.Visibility = Visibility.Hidden;
            }
            else if(global.systemParameter.spindlesType == SpindlesType.Saw )
            {
                Rb_1Mill.Visibility = Visibility.Hidden;
                Rb_1Mill.IsChecked = false;
                Rb_2Saw.Visibility = Visibility.Visible;
                Rb_2Saw.IsChecked = true;
                Cb_AngleSelect.Visibility = Visibility.Visible;
                Btn_Angle.Visibility = Visibility.Visible;
            }
            else if(global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                Rb_1Mill.Visibility = Visibility.Visible;
                Rb_1Mill.IsChecked = true;
                Rb_2Saw.Visibility = Visibility.Visible;
                Rb_2Saw.IsChecked = false;
                Cb_AngleSelect.Visibility = Visibility.Hidden;
                Btn_Angle.Visibility = Visibility.Hidden;
            }

            float pos = 0;
            int err = 0;
            ApplyLaserWorkHeightVisibility();
            Btn_PosCheck.IsEnabled = false;
            Btn_LaserAltimetry.IsEnabled = false;
            Rb_1Mill.IsEnabled = false;
            Rb_2Saw.IsEnabled = false;
            global.LPlat.RecvEvent -= CurrPlat_RecvEvent;
            global.LPlat.RecvEvent += CurrPlat_RecvEvent;
            if (global.RPlat != null)
            {
                global.RPlat.RecvEvent -= CurrPlat_RecvEvent;
                global.RPlat.RecvEvent += CurrPlat_RecvEvent;
            }
            global.LPlat.CurrPlatPos = PlatPos.SafePos;
            global.motion.WaitAxis(global.LPlat.DevParameter.AxisIndex, ref MoErr);
            global.motion.WaitAxis(global.LCut.AxisX, ref MoErr);
            global.motion.WaitAxis(global.LCut.AxisZ, ref MoErr);
            global.motion.GetPosition(global.LPlat.DevParameter.AxisIndex, ref pos, ref err);
            if (pos - global.systemParameter.SafeLocationY1 >= 50.1f)
            {
                global.LPlat.CurrPlatPos = PlatPos.Workpos;
                global.CurrCut = global.LCut;
                MainWindow.cameraPage.CameraChange(1);
                ////自动对位
                //global.CurrCut.MoveToCameraFocalDistance(true, false, ref MoErr);
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    if((bool)Rb_1Mill.IsChecked)
                    {
                        Tb_WorkingHeight.Text = global.leftParameter.WorkingHeight.ToString();
                    }
                    if((bool)Rb_2Saw.IsChecked)
                    {
                        Tb_WorkingHeight.Text = global.leftParameter.WorkingHeight2.ToString();
                    }
                    MainWindow.cameraPage.canvas.IsEnabled = true;
                    Btn_PosCheck.IsEnabled = true;
                    Btn_LaserAltimetry.IsEnabled = IsLaserWorkHeightEnabled();
                    Rb_1Mill.IsEnabled = true;
                    Rb_2Saw.IsEnabled = true;
                }));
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
                    global.RPlat.CurrPlatPos = PlatPos.Workpos;
                    global.CurrCut = global.RCut;
                    MainWindow.cameraPage.CameraChange(2);
                    ////自动对位
                    //global.CurrCut.MoveToCameraFocalDistance(true, false, ref MoErr);
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        if ((bool)Rb_1Mill.IsChecked)
                        {
                            Tb_WorkingHeight.Text = global.rightParameter.WorkingHeight.ToString();
                        }
                        if ((bool)Rb_2Saw.IsChecked)
                        {
                            Tb_WorkingHeight.Text = global.rightParameter.WorkingHeight2.ToString();
                        }
                        MainWindow.cameraPage.canvas.IsEnabled = true;
                        Btn_PosCheck.IsEnabled = true;
                        Btn_LaserAltimetry.IsEnabled = IsLaserWorkHeightEnabled();
                        Rb_1Mill.IsEnabled = true;
                        Rb_2Saw.IsEnabled = true;
                    }));
                }
            }
            Thread RotateTread = new Thread(RotateTreadFun);
            RotateTread.IsBackground = true;
            RotateTread.Start();
            SetCameraCont();
        }
        private void RotateTreadFun()
        {
            //当前逻辑实际存在问题 如果是铣刀锯片一体机 需要单独处理逻辑
            int err = 0;
            if (global.systemParameter.spindlesType == SpindlesType.Saw || global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                bool ret = global.CurrCut.MoveZToSafe(ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                //旋转R轴
                ret = global.CurrCut.AxisRRotateForUI(true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                this.Dispatcher.Invoke(new Action(() =>
                {
                    Cb_AngleSelect.SelectedIndex = 1;
                }));
            }
            return;
        ERR:

            this.Dispatcher.Invoke(new Action(() =>
            {
                MainWindow.cameraPage.canvas.IsEnabled = false;
            }));
            Enum e = EnumTool.GetEnumByValue(typeof(SystemErr), err.ToString());
            string msg = EnumTool.GetEnumDescription(e);
            MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
        }

        private void SetCameraCont()
        {
            MainWindow.cameraPage.lineV.Visibility = System.Windows.Visibility.Visible;
            MainWindow.cameraPage.lineH.Visibility = System.Windows.Visibility.Visible;
            //MainWindow.cameraPage.lineD.Visibility = System.Windows.Visibility.Visible;
            MainWindow.cameraPage.SetrectVisiblity(true);
            MainWindow.cameraPage.SetrectVisiblity(false);
            MainWindow.cameraPage.Setrect1Visiblity(true);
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
        private void CurrPlat_RecvEvent(string sType, int flag)
        {
            if (InitCompleted) return;
            int err = 0;
            bool ret = true;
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
                                    MainWindow.cameraPage.SetCursor(1);
                                }));
                                ret = global.CurrCut.MoveInWorkPos(ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }

                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    if ((bool)Rb_1Mill.IsChecked)
                                    {
                                        Tb_WorkingHeight.Text = global.leftParameter.WorkingHeight.ToString();
                                    }
                                    if ((bool)Rb_2Saw.IsChecked)
                                    {
                                        Tb_WorkingHeight.Text = global.leftParameter.WorkingHeight2.ToString();
                                    }
                                    MainWindow.cameraPage.canvas.IsEnabled = true;
                                    Btn_PosCheck.IsEnabled = true;
                                    Btn_LaserAltimetry.IsEnabled = IsLaserWorkHeightEnabled();
                                    Rb_1Mill.IsEnabled = true;
                                    Rb_2Saw.IsEnabled = true;
                                }));
                            }
                            break;
                        case "PlatDoubleClick":
                            if (global.LPlat.CurrPlatPos == PlatPos.Workpos)
                            {
                                ret = global.CurrCut.MoveToSafePos(ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }

                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.canvas.IsEnabled = false;
                                    Btn_PosCheck.IsEnabled = false;
                                    Btn_LaserAltimetry.IsEnabled = false;
                                    Rb_1Mill.IsEnabled = false;
                                    Rb_2Saw.IsEnabled = false;
                                    Btn_Close.IsEnabled = true;
                                    Common.Common.CloseAllPopups();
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
                                    MainWindow.cameraPage.SetCursor(1);
                                }));
                                ret = global.CurrCut.MoveInWorkPos(ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }

                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    if ((bool)Rb_1Mill.IsChecked)
                                    {
                                        Tb_WorkingHeight.Text = global.rightParameter.WorkingHeight.ToString();
                                    }
                                    if ((bool)Rb_2Saw.IsChecked)
                                    {
                                        Tb_WorkingHeight.Text = global.rightParameter.WorkingHeight2.ToString();
                                    }
                                    MainWindow.cameraPage.canvas.IsEnabled = true;
                                    Btn_PosCheck.IsEnabled = true;
                                    Btn_LaserAltimetry.IsEnabled = IsLaserWorkHeightEnabled();
                                    Rb_1Mill.IsEnabled = true;
                                    Rb_2Saw.IsEnabled = true;
                                }));
                            }
                            break;
                        case "PlatDoubleClick":
                            if (global.RPlat.CurrPlatPos == PlatPos.Workpos)
                            {
                                ret= global.CurrCut.MoveToSafePos(ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }

                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.canvas.IsEnabled = false;
                                    Btn_PosCheck.IsEnabled = false;
                                    Btn_LaserAltimetry.IsEnabled = false;
                                    Rb_1Mill.IsEnabled = false;
                                    Rb_2Saw.IsEnabled = false;
                                    Btn_Close.IsEnabled = true;
                                    Common.Common.CloseAllPopups();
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
                string msg = "";
                Enum e = EnumTool.GetEnumByValue(typeof(SystemErr), err.ToString());
                if (string.IsNullOrEmpty(msg))
                    msg = EnumTool.GetEnumDescription(e);
                Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
            }
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            int err = 0;
            global.CurrCut.ChiefAxisStop(ref err);
            if (global.LPlat != null)
            {
                global.LPlat.RecvEvent -= CurrPlat_RecvEvent;
            }
            if (global.RPlat != null)
            {
                global.RPlat.RecvEvent -= CurrPlat_RecvEvent;
            }
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                MainWindow.cameraPage.canvas.IsEnabled = true;
                Common.PublicModelMethod.FlushMemory();
            }));
            Common.Common.CloseAllLed();
            Common.Common.WriteMessage(true, ThisFile, "Page_Unloaded", (int)SystemErr.Err_None, Lang.T("作业高度界面退出完成"));
            global.CameraCanvasClick = false;

        }
        private void border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            //Tb_Similarity.Focusable = false;
        }

        private void Cb_PrincipalAxis_Checked(object sender, RoutedEventArgs e)
        {
            if (!global.motion.Opened)
            {
                MessageBox.Show(Lang.T("未链接到控制器!"), Lang.T("提示"));
                return;
            }
            try
            {
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    int err = 0;
                    if ((bool)Rb_1Mill.IsChecked)
                    {
                        //global.CurrCut.SetChiefAxisCooling(true, ref err);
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

        private void Cb_PrincipalAxis_Unchecked(object sender, RoutedEventArgs e)
        {
            if (!global.motion.Opened)
            {
                MessageBox.Show(Lang.T("未链接到控制器!"), Lang.T("提示"));
                return;
            }
            try
            {
                int err = 0;
                global.CurrCut.ChiefAxisStop(ref err);
                //global.CurrCut.SetChiefAxisCooling(false, ref err);
            }
            catch { }
        }

        private void Btn_PosCheckPopupClose_Click(object sender, RoutedEventArgs e)
        {
            Btn_Close.IsEnabled = true;
            Btn_Close.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 0, 0));
            Btn_PosCheck.IsEnabled = true;
            Btn_LaserAltimetry.IsEnabled = IsLaserWorkHeightEnabled();
            PosCheckPopup.IsOpen = false;
            Thread backCameraPosThread = new Thread(BackCameraPosThreadFun);
            backCameraPosThread.IsBackground = true;
            backCameraPosThread.Start();
            MainWindow.cameraPage.canvas.IsEnabled = true;
        }

        private bool _posCheckRotatedR = false;

        private  void BackCameraPosThreadFun()
        {
            int err = 0;
            string msg = "";
            bool Re =  global.CurrCut.MoveZToSafe(ref MoErr);
            if (!Re)
            {
                msg = Lang.T("Z轴没有移动到原点位置！");
                MessageBox.Show(msg);
                return;
            }

            if (_posCheckRotatedR && (global.systemParameter.spindlesType == SpindlesType.Saw || global.systemParameter.spindlesType == SpindlesType.Cutter_Saw))
            {
                _posCheckRotatedR = false;
                bool rRet = global.CurrCut.AxisRRotate(-global.systemParameter.CompensateCCD_R, ref err);
                if (!rRet || err != 0)
                {
                    MoErr = err;
                    goto ERR;
                }
            }

            int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
            float[] poslist = { start.X, start.Y };

            global.motion.InterpolationMove(2, axislist, poslist, true, ref MoErr);
            if (MoErr != 0)
                goto ERR;
            global.motion.WaitAxis(axislist, poslist, 0.1f,ref MoErr);
            if (MoErr != 0)
                goto ERR;

            return;
        ERR:
            msg = Common.Common.GetErrDescription(MoErr);
            if (!string.IsNullOrEmpty(msg))
                Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);

        }

        private void Bt_ZUp_PosCheck_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            global.CameraCanvasClick = true;
            try
            {
                int dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    AxisParameter ap = new AxisParameter();
                    ap.speed = Convert.ToSingle(Cb_Step_PosCheck.Text);
                    if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                    {
                        if ((bool)Rb_1Mill.IsChecked)
                        {
                            global.motion.Move(global.CurrCut.AxisZ, ap, (MotionDirection)dir, ref MoErr);
                        }
                        else if ((bool)Rb_2Saw.IsChecked)
                        {
                            global.motion.Move(global.CurrCut.AxisZ2, ap, (MotionDirection)dir, ref MoErr);
                        }
                    }
                    else
                    {
                        global.motion.Move(global.CurrCut.AxisZ, ap, (MotionDirection)dir, ref MoErr);
                    }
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

        private void Bt_ZUp_PosCheck_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            global.motion.Stop(global.CurrCut.AxisZ, ref MoErr, 2);
            if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                global.motion.Stop(global.CurrCut.AxisZ2, ref MoErr, 2);
            }
            global.CameraCanvasClick = false;
        }

        private void Bt_ZDown_PosCheck_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            global.CameraCanvasClick = true;
            try
            {
                int dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    AxisParameter ap = new AxisParameter();
                    ap.speed = Convert.ToSingle(Cb_Step_PosCheck.Text);
                    if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                    {
                        if( (bool)Rb_1Mill.IsChecked)
                        {
                            global.motion.Move(global.CurrCut.AxisZ, ap, (MotionDirection)dir, ref MoErr);
                        }
                        else if ((bool)Rb_2Saw.IsChecked)
                        {
                            global.motion.Move(global.CurrCut.AxisZ2, ap, (MotionDirection)dir, ref MoErr);
                        }
                    }
                    else
                    {
                        global.motion.Move(global.CurrCut.AxisZ, ap, (MotionDirection)dir, ref MoErr);
                    }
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

        private void Bt_ZDown_PosCheck_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            global.motion.Stop(global.CurrCut.AxisZ, ref MoErr, 2);
            if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                global.motion.Stop(global.CurrCut.AxisZ2, ref MoErr, 2);
            }
            global.CameraCanvasClick = false;
        }

        private void Btn_WorkingHeightSet_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                float curpos = 0;
                int  nAxis = global.CurrCut.AxisZ;
                if(global.systemParameter.spindlesType == SpindlesType.Cutter_Saw )
                {
                    if((bool)Rb_2Saw.IsChecked )
                    {
                        nAxis = global.CurrCut.AxisZ2;
                    }
                }
                global.motion.GetPosition(nAxis, ref curpos, ref MoErr);
                Tb_WorkingHeight.Text = curpos.ToString("f3");
                Btn_Close.IsEnabled = true;
                Btn_Close.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 0, 0));
                Btn_PosCheck.IsEnabled = true;
                Btn_LaserAltimetry.IsEnabled = IsLaserWorkHeightEnabled();
                PosCheckPopup.IsOpen = false;

                if (global.CurrPlat.PlatName == 1)
                {
                    try
                    {
                        if((bool)Rb_1Mill.IsChecked)
                        {
                            Common.Common.WriteMessage(true, ThisFile, "Btn_WorkingHeightSet_Click", (int)SystemErr.Err_None,Lang.T("操作:") + Lang.T("修改左平台文档:") + global.systemParameter.LeftProjName + Lang.T("工作高度：") + global.leftParameter.WorkingHeight.ToString("f4") + "->" + Tb_WorkingHeight.Text);
                            global.leftParameter.WorkingHeight = Convert.ToSingle(Tb_WorkingHeight.Text);
                        }
                        if ((bool)Rb_2Saw.IsChecked)
                        {
                            Common.Common.WriteMessage(true, ThisFile, "Btn_WorkingHeightSet_Click", (int)SystemErr.Err_None,Lang.T("操作:") + Lang.T("修改左平台文档:") + global.systemParameter.LeftProjName + Lang.T("工作高度：") + global.leftParameter.WorkingHeight2.ToString("f4") + "->" + Tb_WorkingHeight.Text);
                            global.leftParameter.WorkingHeight2 = Convert.ToSingle(Tb_WorkingHeight.Text);
                        }
                        if (!Directory.Exists(global.systemParameter.LeftProjPath))
                        {
                            Directory.CreateDirectory(global.systemParameter.LeftProjPath);
                        }
                        Common.Common.SaveProductData(true);
                    }
                    catch
                    { }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    try
                    {
                        if ((bool)Rb_1Mill.IsChecked)
                        {
                            Common.Common.WriteMessage(true, ThisFile, "Btn_WorkingHeightSet_Click", (int)SystemErr.Err_None,Lang.T("操作:") + Lang.T("修改右平台文档:") + global.systemParameter.RightProjName + Lang.T("工作高度：") + global.rightParameter.WorkingHeight.ToString("f4") + "->" + Tb_WorkingHeight.Text);
                            global.rightParameter.WorkingHeight = Convert.ToSingle(Tb_WorkingHeight.Text);
                        }
                        if ((bool)Rb_2Saw.IsChecked)
                        {
                            Common.Common.WriteMessage(true, ThisFile, "Btn_WorkingHeightSet_Click", (int)SystemErr.Err_None,Lang.T("操作:") + Lang.T("修改右平台文档:") + global.systemParameter.RightProjName + Lang.T("工作高度：") + global.rightParameter.WorkingHeight2.ToString("f4") + "->" + Tb_WorkingHeight.Text);
                            global.rightParameter.WorkingHeight2 = Convert.ToSingle(Tb_WorkingHeight.Text);
                        }
                        if (!Directory.Exists(global.systemParameter.RightProjPath))
                        {
                            Directory.CreateDirectory(global.systemParameter.RightProjPath);
                        }
                        Common.Common.SaveProductData(false);
                    }
                    catch (Exception ex)
                    {
                        MyLog.ErrLog(" ERR:" + ex);
                    }
                }
                MainWindow.cameraPage.canvas.IsEnabled = true;
                Thread backCameraPosThread = new Thread(BackCameraPosThreadFun);
                backCameraPosThread.IsBackground = true;
                backCameraPosThread.Start();
            }
            catch { }
        }

        private async void Btn_PosCheck_Click(object sender, RoutedEventArgs e)
        {
            global.CameraCanvasClick = true;
            MainWindow.cameraPage.canvas.IsEnabled = false;
            MainWindow.cameraPage.CameraPopup.IsOpen = false;
            Btn_Close.IsEnabled = false;
            Btn_Close.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(180, 180, 180));
            Btn_PosCheck.IsEnabled = false;
            Btn_LaserAltimetry.IsEnabled = false;
            Button btn = sender as Button;
            PosCheckPopup.VerticalOffset = 20;
            PosCheckPopup.HorizontalOffset = 5;
            PosCheckPopup.IsOpen = true;

            await MoveToCutterHeadPos((bool)Rb_2Saw.IsChecked,Cb_AngleSelect.SelectedIndex);
            //Thread backCameraPosThread = new Thread(MoveToCutterHeadPos);
            //backCameraPosThread.IsBackground = true;
            //backCameraPosThread.Start();
        }

        private bool IsLaserWorkHeightEnabled()
        {
            return global.systemParameter != null && global.systemParameter.EnableLaserWorkHeight;
        }

        private void ApplyLaserWorkHeightVisibility()
        {
            bool enabled = IsLaserWorkHeightEnabled();
            Btn_LaserAltimetry.Visibility = enabled ? Visibility.Visible : Visibility.Collapsed;
            Grid.SetColumnSpan(Btn_PosCheck, enabled ? 1 : 3);
            if (!enabled)
            {
                Btn_LaserAltimetry.IsEnabled = false;
            }
        }

        private async void Btn_LaserAltimetry_Click(object sender, RoutedEventArgs e)
        {
            if (!IsLaserWorkHeightEnabled()) return;
            if (_isLaserMeasuring) return;
            if (global.motion == null || global.motion.Handle == (IntPtr)0)
            {
                MessageBox.Show(Lang.T("未连接控制器！请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (global.CurrPlat == null || global.CurrCut == null)
            {
                MessageBox.Show(Lang.T("请先将平台移入工作位！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (Rb_2Saw.IsChecked == true)
            {
                MessageBox.Show(Lang.T("激光测高仅适用于铣刀作业高度设定！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int platName = global.CurrPlat.PlatName == 2 ? 2 : 1;
            string missingItemKey;
            if (!global.systemParameter.IsLaserWorkHeightReady(platName, out missingItemKey))
            {
                MessageBox.Show(
                    Lang.T("当前平台激光作业高度标准参数尚未标定完成，缺少：") + missingItemKey + "\r\n" +
                    Lang.T("请先在 参数 -> 软体设定 -> 激光作业高度设定 中完成标定！"),
                    Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _isLaserMeasuring = true;
            global.CameraCanvasClick = true;
            MainWindow.cameraPage.canvas.IsEnabled = false;
            MainWindow.cameraPage.CameraPopup.IsOpen = false;
            Btn_PosCheck.IsEnabled = false;
            Btn_LaserAltimetry.IsEnabled = false;
            Btn_Close.IsEnabled = false;

            try
            {
                float baseMeasureZ = platName == 2
                    ? global.systemParameter.RightLaserWorkHeightBaseMeasureZ
                    : global.systemParameter.LeftLaserWorkHeightBaseMeasureZ;
                bool applyCcdOffset = global.systemParameter.LaserLocationZ;

                bool measureOk = false;
                int laserAD = 0;
                float actualMeasureZ = 0f;
                string errMsg = string.Empty;

                await Task.Run(() =>
                {
                    measureOk = LaserAltimetry.MeasureLaserAtCurrentCcdPoint(
                        platName, applyCcdOffset, baseMeasureZ, out laserAD, out actualMeasureZ, out errMsg);
                });

                if (!measureOk)
                {
                    string failMsg = Lang.T("激光测高失败：") + errMsg;
                    Common.Common.WriteMessage(false, ThisFile, "Btn_LaserAltimetry_Click", (int)SystemErr.ERR_ALTIMETRY, failMsg);
                    MessageBox.Show(failMsg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                float workingHeight = 0f;
                float heightDiffMm = 0f;
                string calcErrKey;
                if (!global.systemParameter.TryCalculateLaserWorkingHeight(
                    platName, laserAD, actualMeasureZ, out workingHeight, out heightDiffMm, out calcErrKey))
                {
                    MessageBox.Show(Lang.T("计算作业高度失败，请检查标准参数：") + calcErrKey,
                        Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Z轴软限位校验
                float rsLimit = (global.IsDoubleSpindles && platName == 2) ? global.systemParameter.RsLimit_Z2 : global.systemParameter.RsLimit_Z;
                float fsLimit = (global.IsDoubleSpindles && platName == 2) ? global.systemParameter.FsLimit_Z2 : global.systemParameter.FsLimit_Z;
                if (fsLimit > rsLimit && (workingHeight < rsLimit || workingHeight > fsLimit))
                {
                    string limitMsg = $"{Lang.T("计算得到的作业高度超出Z轴软限位范围：")}{workingHeight:F3} mm ({rsLimit:F2} ~ {fsLimit:F2} mm)";
                    Common.Common.WriteMessage(false, ThisFile, "Btn_LaserAltimetry_Click", (int)SystemErr.ERR_ALTIMETRY, limitMsg);
                    MessageBox.Show(limitMsg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                float roundedWorkingHeight = (float)Math.Round(workingHeight, 3);
                Tb_WorkingHeight.Text = roundedWorkingHeight.ToString("f3", CultureInfo.InvariantCulture);

                if (platName == 1)
                {
                    float oldVal = global.leftParameter.WorkingHeight;
                    global.leftParameter.WorkingHeight = roundedWorkingHeight;
                    Common.Common.WriteMessage(true, ThisFile, "Btn_LaserAltimetry_Click", (int)SystemErr.Err_None,
                        $"{Lang.T("操作:")}{Lang.T("激光测高生成左平台文档:")}{global.systemParameter.LeftProjName} {Lang.T("工作高度：")}{oldVal:F4}->{roundedWorkingHeight:F3} (AD={laserAD}, Δh={heightDiffMm:F3}mm)");
                    if (!string.IsNullOrEmpty(global.systemParameter.LeftProjPath) && !Directory.Exists(global.systemParameter.LeftProjPath))
                    {
                        Directory.CreateDirectory(global.systemParameter.LeftProjPath);
                    }
                    Common.Common.SaveProductData(true);
                }
                else
                {
                    float oldVal = global.rightParameter.WorkingHeight;
                    global.rightParameter.WorkingHeight = roundedWorkingHeight;
                    Common.Common.WriteMessage(true, ThisFile, "Btn_LaserAltimetry_Click", (int)SystemErr.Err_None,
                        $"{Lang.T("操作:")}{Lang.T("激光测高生成右平台文档:")}{global.systemParameter.RightProjName} {Lang.T("工作高度：")}{oldVal:F4}->{roundedWorkingHeight:F3} (AD={laserAD}, Δh={heightDiffMm:F3}mm)");
                    if (!string.IsNullOrEmpty(global.systemParameter.RightProjPath) && !Directory.Exists(global.systemParameter.RightProjPath))
                    {
                        Directory.CreateDirectory(global.systemParameter.RightProjPath);
                    }
                    Common.Common.SaveProductData(false);
                }

                MessageBox.Show(
                    $"{Lang.T("激光测高完成，已自动生成作业高度！")}\r\n" +
                    $"{Lang.T("激光测量AD：")}{laserAD}\r\n" +
                    $"{Lang.T("相对基准高差：")}{heightDiffMm:F3} mm\r\n" +
                    $"{Lang.T("生成工作高度：")}{roundedWorkingHeight:F3} mm",
                    Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MyLog.ErrLog("Btn_LaserAltimetry_Click ERR:" + ex);
                MessageBox.Show(Lang.T("激光测高异常：") + ex.Message, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                _isLaserMeasuring = false;
                global.CameraCanvasClick = false;
                MainWindow.cameraPage.canvas.IsEnabled = true;
                Btn_PosCheck.IsEnabled = true;
                Btn_LaserAltimetry.IsEnabled = IsLaserWorkHeightEnabled();
                Btn_Close.IsEnabled = true;
            }
        }
        /// <summary>
        /// 根据圆心查找旋转坐标
        /// </summary>
        /// <param name="center">圆心坐标</param>
        /// <param name="ARotate">旋转角度</param>
        /// <param name="before">当前坐标</param>
        /// <returns>旋转后的坐标</returns>
        public PointF RotateAngle(PointF center, double ARotate, PointF before)
        {
            try
            {
                PointF After = new PointF();
                double Rad = 0;
                Rad = ARotate * Math.Acos(-1) / 180;
                After.X = (float)((before.X - center.X) * Math.Cos(Rad) - (before.Y - center.Y) * Math.Sin(Rad) + center.X);
                After.Y = (float)((before.Y - center.Y) * Math.Cos(Rad) + (before.X - center.X) * Math.Sin(Rad) + center.Y);

                After.X = before.X - After.X;
                After.Y = before.Y - After.Y;
                return After;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task MoveToCutterHeadPos(bool saw, int index)
        {
            await Task.Run(() =>
            {

                int err = 0;
                _posCheckRotatedR = false;
                //先抬升切割Z轴
                if (!global.CurrCut.MoveZToSafe(ref err))
                {
                    string msg = Lang.T("Z轴没有移动到原点位置！");
                    MessageBox.Show(msg);
                    return;
                }
                float x = 0;
                float y = 0;
                global.motion.GetPosition(global.CurrCut.AxisX, ref x, ref err);
                PointF center = new PointF();
                center.X = x;
                global.motion.GetPosition(global.CurrCut.AxisY, ref y, ref err);
                start = new PointF(x, y);
                if (saw)
                {
                    //先计算角度差异 默认当前处于垂直状态
                    float r = 0;
                    global.motion.GetPosition(global.CurrCut.AxisR, ref r, ref err);
                    center.Y = y + global.systemParameter.SawDistance;
                    xyPonit = RotateAngle(center, global.systemParameter.CompensateCCD_R, start);

                    if (!global.CurrCut.AxisRRotate(global.systemParameter.CompensateCCD_R, ref err))
                    {
                        return;
                    }
                    _posCheckRotatedR = true;

                    int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                    float[] poslist = { global.systemParameter.deviationXYN.X + xyPonit.X, global.systemParameter.deviationXYN.Y + xyPonit.Y };
                    if (index == 0)
                    {
                        poslist = new float[] { global.systemParameter.deviationXYR.X + xyPonit.X, global.systemParameter.deviationXYR.Y + xyPonit.Y };
                    }
                    global.motion.InterpolationMove(2, axislist, poslist, false, ref err);
                    global.motion.WaitAxis(axislist, poslist, 0.1f, ref MoErr);
                }
                else
                {
                    center.Y = y;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                        float[] poslist = { global.systemParameter.deviationXY.X, global.systemParameter.deviationXY.Y };
                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter && global.CurrPlat.PlatName == 2)
                        {
                            poslist = new float[] { global.systemParameter.deviationXY2.X, global.systemParameter.deviationXY2.Y };
                        }
                        global.motion.InterpolationMove(2, axislist, poslist, false, ref err);
                        global.motion.WaitAxis(axislist, poslist, 0.1f, ref MoErr);
                    }
                    else
                    {
                        MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                    }
                }
                global.CameraCanvasClick = false;
            });

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                MainWindow.cameraPage.Cb_EnableCursor.Visibility = Visibility.Visible;
                MainWindow.cameraPage.Cb_MillingCutterMarkLine.Visibility = Visibility.Visible;
                MainWindow.cameraPage.Btn_Grage.Visibility = Visibility.Visible;
                int err = 0;
                global.systemParameter.PrincipalAxisStatus = (bool)Cb_PrincipalAxis.IsChecked;
               global.cameraOne.UserSetSave();

                global.LCut.ChiefAxisStop(ref err);
                //global.LCut.SetChiefAxisCooling(false, ref err);
                if(global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    global.RCut.ChiefAxisStop(ref err);
                    //global.RCut.SetChiefAxisCooling(false, ref err);
                }
                MainWindow.mainWindow.ShowMainMenu();
                MainWindow.mainWindow.sidePanel.Visibility = Visibility.Visible;
                MainWindow.cameraPage.Cb_EnableCursor.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.Cb_MillingCutterMarkLine.Visibility = Visibility.Hidden;
                 if (global.curUserAccount.UserName == "Developer")
                {
                    MainWindow.cameraPage.Btn_Grage.Visibility = Visibility.Hidden;
                }
                global.CurrCut.MoveToCameraFocalDistance(false, false, ref MoErr);
                Common.Common.MoveRToSafe(ref MoErr);
                if (global.Machine.currMachineState == MachineState.OPERATE)
                {
                    global.Machine.SetMachineState(MachineState.STANDBY);
                }
                MainWindow.cameraPage.SaveLight();
                Common.Common.CloseAllLed();
                //global.isKeyPressing = false;
                //global.isMouseMoving = false;
                //global.isKeyUnEnable = false;
            }
            catch { }
        }

        private bool[] KEYPRESS = new bool[8] { true, true, true, true, true, true, true, true };
        private bool[] CTIME = new bool[8] { true, true, true, true, true, true, true, true };
        //DateTime dt1 = DateTime.Now;
        private DateTime[] dtPress = new DateTime[8];
        public void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            //if (global.isMouseMoving)
            //{
            //    return;
            //}
            //global.isKeyPressing = true;
            global.CameraCanvasClick = true;
            e.Handled = true;
            MainWindow.cameraPage.DisableCameraPopup();
            int err = 0;
            if (e.Key == Key.Space)
            {
                if (Common.Common.IsAnyControlKeyDown1())
                {
                    return;
                }
                // 忽略系统自动重复，避免长按时反复进入判定逻辑
                if (e.IsRepeat)
                    return;
                if (global.CurrPlat.PlatName == 1)
                {
                    global.leftParameter.KeySt = 1;
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    global.rightParameter.KeySt = 1;
                }
                global.CameraCanvasClick = false;
            }
            else if (e.Key == Key.Left && Keyboard.Modifiers == ModifierKeys.Shift)
            {
                e.Handled = true;
                if (CTIME[0])
                {
                    dtPress[0] = DateTime.Now;
                    CTIME[0] = false;
                }
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2.Subtract(dtPress[0]);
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
                e.Handled = true;
                if (CTIME[1])
                {
                    dtPress[1] = DateTime.Now;
                    CTIME[1] = false;
                }
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2.Subtract(dtPress[1]);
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
                e.Handled = true;
                if (CTIME[2])
                {
                    dtPress[2] = DateTime.Now;
                    CTIME[2] = false;
                }
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2.Subtract(dtPress[2]);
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
                e.Handled = true;
                if (CTIME[3])
                {
                    dtPress[3] = DateTime.Now;
                    CTIME[3] = false;
                }
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2.Subtract(dtPress[3]);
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
                e.Handled = true;
                if (CTIME[4])
                {
                    dtPress[4] = DateTime.Now;
                    CTIME[4] = false;
                }
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2.Subtract(dtPress[4]);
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
                e.Handled = true;
                if (CTIME[5])
                {
                    dtPress[5] = DateTime.Now;
                    CTIME[5] = false;
                }
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2.Subtract(dtPress[5]);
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
                e.Handled = true;
                if (CTIME[6])
                {
                    dtPress[6] = DateTime.Now;
                    CTIME[6] = false;
                }
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2.Subtract(dtPress[6]);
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
                e.Handled = true;
                if (CTIME[7])
                {
                    dtPress[7] = DateTime.Now;
                    CTIME[7] = false;
                }
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2.Subtract(dtPress[7]);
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

            e.Handled = true;
            int err = 0;
            if (e.Key == Key.Left && Keyboard.Modifiers == ModifierKeys.Shift /*&& !KEYPRESS[0]*/)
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
            else if (e.Key == Key.Right && Keyboard.Modifiers == ModifierKeys.Shift/* && !KEYPRESS[1]*/)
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
            else if (e.Key == Key.Up && Keyboard.Modifiers == ModifierKeys.Shift/* && !KEYPRESS[2]*/)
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
            else if (e.Key == Key.Down && Keyboard.Modifiers == ModifierKeys.Shift/* && !KEYPRESS[3]*/)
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
            else if (e.Key == Key.Left/* && !KEYPRESS[4]*/)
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
            else if (e.Key == Key.Right /*&& !KEYPRESS[5]*/)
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
            else if (e.Key == Key.Up/* && !KEYPRESS[6]*/)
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
            else if (e.Key == Key.Down/* && !KEYPRESS[7]*/)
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
            else if (e.Key == Key.LeftShift || e.Key == Key.RightShift)
            {
                for (int i = 0; i < KEYPRESS.Length; i++) KEYPRESS[i] = true;
                for (int i = 0; i < CTIME.Length; i++) CTIME[i] = true;
                if (global.motion.Handle != (IntPtr)0)
                {
                    global.motion.StopAll(ref err, 2);
                }
            }

            //if (!Common.Common.IsAnyControlKeyDown1())
            //{
            //    global.isKeyPressing = false;
            //}

            global.CameraCanvasClick = false;
        }
        public void PageKeyDown(object sender, KeyEventArgs e)
        {
            Window_PreviewKeyDown(sender, e);
        }
        public void PageKeyUp(object sender, KeyEventArgs e)
        {
            Window_PreviewKeyUp(sender, e);
        }

        private void Rb_1Mill_Checked(object sender, RoutedEventArgs e)
        {
            if(Rb_1Mill.IsFocused && global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                Rb_2Saw.IsChecked = false;
                int err = 0;
                global.LCut.MoveZToSafe(ref err);
                global.cutterType = CutterType.Milling;
                Cb_AngleSelect.Visibility = Visibility.Hidden;
                Btn_Angle.Visibility = Visibility.Hidden;
                if (global.CurrPlat.PlatName == global.LPlat.PlatName)
                {
                    Tb_WorkingHeight.Text = global.leftParameter.WorkingHeight.ToString();
                }
                else if (global.RPlat!=null && global.CurrPlat.PlatName == global.RPlat.PlatName)
                {
                    Tb_WorkingHeight.Text = global.rightParameter.WorkingHeight.ToString();
                }
            }

            MainWindow.cameraPage.SetCursor(false);
        }

        private void Rb_1Mill_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Rb_1Mill.IsFocused && global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                Rb_2Saw.IsChecked = true;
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
                int err = 0;
                global.LCut.MoveZToSafe(ref err);
                global.cutterType = CutterType.Saw;
                Cb_AngleSelect.Visibility = Visibility.Visible;
                Btn_Angle.Visibility = Visibility.Visible;
                if (global.CurrPlat.PlatName == global.LPlat.PlatName)
                {
                    Tb_WorkingHeight.Text = global.leftParameter.WorkingHeight2.ToString();
                }
                else if (global.RPlat != null && global.CurrPlat.PlatName == global.RPlat.PlatName)
                {
                    Tb_WorkingHeight.Text = global.rightParameter.WorkingHeight2.ToString();
                }
            }
            MainWindow.cameraPage.SetCursor(true, true);
        }

        private void Rb_2Saw_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Rb_2Saw.IsFocused && global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                Rb_1Mill.IsChecked = true;
                int err = 0;
                global.LCut.MoveZToSafe(ref err);
                global.cutterType = CutterType.Milling;
                Cb_AngleSelect.Visibility = Visibility.Hidden;
                Btn_Angle.Visibility = Visibility.Hidden;
            }
        }

        private void Cb_AngleSelect_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //切换时将Z轴升起
            int err = 0;
            bool ret = global.CurrCut.MoveZToSafe(ref err);
            if (!ret)
            {
                Enum em = EnumTool.GetEnumByValue(typeof(SystemErr), err.ToString());
                MessageBox.Show(Lang.T("Z轴上升到安全位异常，异常消息：") + EnumTool.GetEnumDescription(em));
            }
        }

        private void Btn_Angle_Click(object sender, RoutedEventArgs e)
        {
            if (state == TaskState.WORK) return;
            bool value = true;
            int err = 0;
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

            });
            task.Start();
        }
    }
}
