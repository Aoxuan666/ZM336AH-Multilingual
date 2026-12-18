using Seprays.Model.Localization;
using HalconDotNet;
using Seprays.Core;
using ZMSYSTEM.Common;
using Seprays.Platform;
using Seprays.Vision;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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

using Seprays.Motion;
using Seprays.Model;
using Seprays.Core.Tools;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;

namespace ZMSYSTEM.UI.Pages
{
    /// <summary>
    /// SetBasicMarkStylePage.xaml 的交互逻辑
    /// </summary>
    public partial class SetBasicMarkStylePage : Page, IPageBase
    {
        private int err = 0;
        private Bitmap ho_ImageBaskMarkStyle1 = null;
        private double BaskMarkStyleScore1;
        private bool BaskMarkStyleChange1 = false;
        private double Score;
        private Bitmap ho_ImageMark = null;
        private PointF BaseMarkPoint;
        private HTuple ShapeModel;
        public delegate void ShowParameterWindowHandler();
        public event ShowParameterWindowHandler ShowParameterWindowFun;
        public delegate void UpdateBasicMarkStyleHandler();
        public event UpdateBasicMarkStyleHandler UpdateBasicMarkStyleFun;
        private CameraPage camerapage;
        private static string ThisFile = "SetBasicMarkStylePage";
        public SetBasicMarkStylePage()
        {
            InitializeComponent();
        }

        private void SetCameraCont()
        {
            MainWindow.cameraPage.lineV.Visibility = System.Windows.Visibility.Visible;
            MainWindow.cameraPage.lineH.Visibility = System.Windows.Visibility.Visible;
            MainWindow.cameraPage.SetrectVisiblity(true);
            MainWindow.cameraPage.SetrectVisiblity(false);
            MainWindow.cameraPage.Setrect1Visiblity(false);
            MainWindow.cameraPage.SetDirecBtnVisual(false);
            MainWindow.cameraPage.rect2.Visibility = Visibility.Visible;
            MainWindow.cameraPage.ellipse.Visibility = Visibility.Visible;
            if (global.systemParameter.spindlesType == SpindlesType.Saw)
            {
                MainWindow.cameraPage.ellipse.Visibility = Visibility.Hidden;
                //MainWindow.cameraPage.rect1.Visibility = Visibility.Hidden;
            }
            MainWindow.cameraPage.Btn_CameraFocalDistance.Visibility = Visibility.Hidden;
        }

        /// <summary>
        /// 取消
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Close_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.mainWindow.ShowMainMenu();
            Common.Common.CloseAllLed();
            ShowParameterWindowFun();
            //global.isKeyPressing = false;
            //global.isMouseMoving = false;
            //global.isKeyUnEnable = false;
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Save_Click(object sender, RoutedEventArgs e)
        {
            if (BaskMarkStyleChange1 == true)
            {
                global.systemParameter.BaskMarkStyleScore1 = BaskMarkStyleScore1;
                global.systemParameter.ho_ImageBaskMarkStyle1 =(Bitmap) ho_ImageBaskMarkStyle1.Clone();
                if (ho_ImageBaskMarkStyle1 != null)
                {
                    ho_ImageBaskMarkStyle1.Dispose();
                }
                try
                {
                    Common.Common.SaveSystemData();
                    SystemParam systemParameter0 = BinaryFormatterClass.Deserialize() as SystemParam;
                 }
                catch
                { }
                UpdateBasicMarkStyleFun();
            }
          
            if (ShowParameterWindowFun != null)
            {
                App.Current.Dispatcher.BeginInvoke(new Action(() =>
                {
                    ShowParameterWindowFun();
                }));
            }
            MainWindow.mainWindow.ShowMainMenu();
        }

        /// <summary>
        /// MARK点样式设置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_BasicMarkStyleConfirm_Click(object sender, RoutedEventArgs e)
        {
            Regex numbeRegex = new Regex(@"^\d{1,2}$");
            if (!numbeRegex.IsMatch(Tb_BaskMarkStyleScore1.Text))
            {
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    Lb_MessageBox.Items.Add(Lang.T("样式相似度最低要求值(1~2位整数)"));

                }));
                return;
            }
            else
            {
                BaskMarkStyleScore1 = Convert.ToDouble(Tb_BaskMarkStyleScore1.Text.Trim());
            }
            Btn_BasicMarkStyleConfirm.IsEnabled = false;

            try
            {
                Bitmap ho_Image = null;
                MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
                if (ho_Image == null)
                {
                    Lb_MessageBox.Items.Add(Lang.T("相机获取图像失败"));
                    return;
                }
                ThreadParam threadParam = new ThreadParam();
                threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                if (ho_Image != null)
                {
                    ho_Image.Dispose();
                    //
                }
                threadParam.rectangleView.X = 0;
                threadParam.rectangleView.Y = 0;
                threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;
                threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                Thread thread = new Thread(ThreadFun);
                thread.IsBackground = true;
                thread.Start(threadParam);

                MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
            }
            catch { }
        }

        private void ThreadFun(object ob)
        {
            HObject hImage;
            HOperatorSet.GenEmptyObj(out hImage);
            ThreadParam threadParam = ob as ThreadParam;
            try
            {
                global.vision.DealShapeModel(threadParam.ho_Image, threadParam.rectangleView, threadParam.rectangle, out BaseMarkPoint, out Score, out ho_ImageMark);
                // HDevelopExport.DealShapeModel(global.CameraView_Width, global.CameraView_Height, threadParam.ho_Image, (float)threadParam.ViewWidth, (float)threadParam.ViewHeight, threadParam.rectangleView, threadParam.rectangle, out BaseMarkPoint, out Score, out ho_ImageMark);
            }
            catch
            {
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    Lb_MessageBox.Items.Add(Lang.T("基础Mark点样式取图失败。"));
                    BaskMarkStyleChange1 = false;
                    ho_ImageMark.Dispose();
                    return;
                }));
            }
            try
            {
                Common.Common.Bitmap24ToHobject(ho_ImageMark, out hImage);
                HRegion ModelRegion;
                HImage imageReduced = (new HImage(hImage)).Rgb1ToGray();
                imageReduced.InspectShapeModel(out ModelRegion, 1, 30);
                HOperatorSet.CreateShapeModel(imageReduced, "auto", -0.39, 0.79, "auto", "none", "ignore_local_polarity", "auto", "auto", out ShapeModel);
                if (File.Exists(Directory.GetCurrentDirectory() + @"/MagnetModel_0.shm"))
                {
                    File.Delete(Directory.GetCurrentDirectory() + @"/MagnetModel_0.shm");
                    HOperatorSet.WriteShapeModel(ShapeModel, Directory.GetCurrentDirectory() + @"/MagnetModel_0.shm");
                }
                else
                {
                    HOperatorSet.WriteShapeModel(ShapeModel, Directory.GetCurrentDirectory() + @"/MagnetModel_0.shm");
                }
                ModelRegion.Dispose();
                imageReduced.Dispose();
            }
            catch
            {
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    Lb_MessageBox.Items.Add(Lang.T("基础Mark点样式取图失败。"));
                    BaskMarkStyleChange1 = false;
                }));
                return;
            }
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                ho_ImageBaskMarkStyle1 = (Bitmap)ho_ImageMark.Clone();
                Lb_MessageBox.Items.Add(Lang.T("基础Mark点样式取图成功。"));
                Btn_BasicMarkStyleConfirm.IsEnabled = true;
                BaskMarkStyleChange1 = true;
                Btn_Save.IsEnabled = true;
                ho_ImageMark.Dispose();
            }));

        }
        /// <summary>
        /// MARK点最低得分要求
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Tb_BaskMarkStyleScore1_TextChanged(object sender, TextChangedEventArgs e)
        {
            BaskMarkStyleChange1 = true;
        }

        private bool InitCompleted = false;
        private object _obj = new object();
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

                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    Btn_BasicMarkStyleConfirm.IsEnabled = true;
                                    Tb_BaskMarkStyleScore1.IsEnabled = true;
                                    MainWindow.cameraPage.canvas.IsEnabled = true;
                      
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
                                    Btn_BasicMarkStyleConfirm.IsEnabled = false;
                                    Tb_BaskMarkStyleScore1.IsEnabled = false;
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
                                ret =global.CurrCut.MoveInWorkPos(ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.canvas.IsEnabled = true;
                                    Btn_BasicMarkStyleConfirm.IsEnabled = true;
                                    Tb_BaskMarkStyleScore1.IsEnabled = true;
                                }));
                            }
                            break;
                        case "PlatDoubleClick":
                            if (global.RPlat.CurrPlatPos == PlatPos.Workpos)
                            {
                                ret = global.CurrCut.MoveToSafePos(ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.canvas.IsEnabled = false;
                                    Btn_BasicMarkStyleConfirm.IsEnabled = false;
                                    Tb_BaskMarkStyleScore1.IsEnabled = false;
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
                Seprays.Core.Control.MessageWindow.ShowDialog(msg, Seprays.Core.Control.MessageButton.Yes, Seprays.Core.Control.MessageLevel.Error);
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // 设定相机亮度
            global.cameraOne.ExposureTime = global.leftParameter.LightBasicMarkStyleAcquisition;
            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {
                global.cameraTwo.ExposureTime = global.rightParameter.LightBasicMarkStyleAcquisition;
            }
            global.currentPage = CurrentPage.SetBasicMarkStylePage;
            Rb_1Plate.Visibility = Visibility.Hidden;
            Rb_2Plate.Visibility = Visibility.Hidden;
            MainWindow.cameraPage.canvas.IsEnabled = false;
            float pos = 0;
            int err = 0;
            Btn_BasicMarkStyleConfirm.IsEnabled = false;
            Tb_BaskMarkStyleScore1.IsEnabled = false;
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
            global.motion.GetPosition(global.LPlat.DevParameter.AxisIndex, ref pos, ref err);
            if (pos - global.systemParameter.SafeLocationY1 >= 50.1f)
            {
                global.LPlat.CurrPlatPos = PlatPos.Workpos;
                global.CurrCut = global.LCut;
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    Btn_BasicMarkStyleConfirm.IsEnabled = true;
                    Tb_BaskMarkStyleScore1.IsEnabled = true;
                    MainWindow.cameraPage.canvas.IsEnabled = true;
                }));
            }
            if (global.RPlat != null)
            {
                global.RPlat.CurrPlatPos = PlatPos.SafePos;
                global.motion.WaitAxis(global.RPlat.DevParameter.AxisIndex, ref err);
                global.motion.WaitAxis(global.RCut.AxisX, ref err);
                global.motion.WaitAxis(global.RCut.AxisZ, ref err);
                global.motion.GetPosition(global.RPlat.DevParameter.AxisIndex, ref pos, ref err);
                if (pos - global.systemParameter.SafeLocationY2 >= 50.1f)
                {
                    global.RPlat.CurrPlatPos = PlatPos.Workpos;
                    global.CurrCut = global.RCut;
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        Btn_BasicMarkStyleConfirm.IsEnabled = true;
                        Tb_BaskMarkStyleScore1.IsEnabled = true;
                        MainWindow.cameraPage.canvas.IsEnabled = true;
                    }));
                }
            }
            SetCameraCont();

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
            global.CameraCanvasClick = false;
            Common.PublicModelMethod.FlushMemory();
        }

        private void Cb_1Plate_Checked(object sender, RoutedEventArgs e)
        {
            global.CurrPlat = global.LPlat;
            global.CurrCut = global.LCut;
        }

        private void Cb_2Plate_Checked(object sender, RoutedEventArgs e)
        {
            global.CurrPlat = global.RPlat;
            global.CurrCut = global.RCut;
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
                            parameter.speed = 2f;
                            global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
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
                            //zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                            //zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_X);
                            //zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_X);
                            //zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, 2f);
                            //zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_X);
                            //zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_X);
                            //zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_X);

                            //Common.Common.ZmqVmove(global.motion.Handle, nAxis, dir);
                            AxisParameter parameter = new AxisParameter();
                            parameter.speed = 2f;
                            global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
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
                            //int dir = -1;

                            //zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                            //zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y1);
                            //zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y1);
                            //zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, 2f);
                            //zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y1);
                            //zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y1);
                            //zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y1);

                            //Common.Common.ZmqVmove(global.motion.Handle, nAxis, dir);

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
                            //int dir = -1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                //zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                //zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y2);
                                //zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y2);
                                //zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, 2f);
                                //zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y2);
                                //zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y2);
                                //zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y2);

                                //Common.Common.ZmqVmove(global.motion.Handle, nAxis, dir);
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
                            //int dir = 1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                //zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                //zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y1);
                                //zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y1);
                                //zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, 2f);
                                //zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y1);
                                //zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y1);
                                //zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y1);

                                //Common.Common.ZmqVmove(global.motion.Handle, nAxis, dir);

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
                            //int dir = 1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                //zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                //zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y2);
                                //zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y2);
                                //zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, 2f);
                                //zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y2);
                                //zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y2);
                                //zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y2);

                                //Common.Common.ZmqVmove(global.motion.Handle, nAxis, dir);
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
                                //zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                //zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_X);
                                //zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_X);
                                //zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, 0.5f);
                                //zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_X);
                                //zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_X);
                                //zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_X);

                                //Common.Common.ZmqVmove(global.motion.Handle, nAxis, dir);
                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 0.5f;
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
                                //zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                //zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_X);
                                //zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_X);
                                //zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, 0.5f);
                                //zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_X);
                                //zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_X);
                                //zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_X);

                                //Common.Common.ZmqVmove(global.motion.Handle, nAxis, dir);
                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 0.5f;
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
                                //zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                //zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y1);
                                //zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y1);
                                //zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, 0.5f);
                                //zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y1);
                                //zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y1);
                                //zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y1);

                                //Common.Common.ZmqVmove(global.motion.Handle, nAxis, dir);

                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 0.5f;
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
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        try
                        {
                            int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            //int dir = -1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                //zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                //zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y2);
                                //zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y2);
                                //zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, 0.5f);
                                //zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y2);
                                //zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y2);
                                //zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y2);

                                //Common.Common.ZmqVmove(global.motion.Handle, nAxis, dir);

                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 0.5f;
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
                                //zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                //zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y1);
                                //zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y1);
                                //zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, 0.5f);
                                //zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y1);
                                //zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y1);
                                //zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y1);

                                //Common.Common.ZmqVmove(global.motion.Handle, nAxis, dir);

                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 0.5f;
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
                            //int dir = 1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                //zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                //zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y2);
                                //zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y2);
                                //zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, 0.5f);
                                //zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y2);
                                //zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y2);
                                //zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y2);

                                //Common.Common.ZmqVmove(global.motion.Handle, nAxis, dir);

                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 0.5f;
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

            //else if (e.Key == Key.A && Keyboard.Modifiers == ModifierKeys.Control)
            //{
            //    if (Bt_FixedPointSet.IsEnabled)
            //        Bt_FixedPointSet_Click(sender, e);
            //}
            //else if (e.Key == Key.B && Keyboard.Modifiers == ModifierKeys.Control)
            //{
            //    if (Btn_Fixtaking.IsEnabled)
            //        Btn_Fixtaking_Click(sender, e);
            //}
        }

        private void Window_PreviewKeyUp(object sender, KeyEventArgs e)
        {
            //if (global.isMouseMoving)
            //{
            //    return;
            //}
            e.Handled = true;

            if (e.Key == Key.Left && Keyboard.Modifiers == ModifierKeys.Shift/* && !KEYPRESS[0]*/)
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
            else if (e.Key == Key.Down && Keyboard.Modifiers == ModifierKeys.Shift /*&& !KEYPRESS[3]*/)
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
            else if (e.Key == Key.Left /*&& !KEYPRESS[4]*/)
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
            else if (e.Key == Key.Up /*&& !KEYPRESS[6]*/)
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
    }
}
