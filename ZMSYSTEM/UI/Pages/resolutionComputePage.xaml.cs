using Seprays.Model.Localization;
using HalconDotNet;
using ZMSYSTEM.Common;
using Seprays.Vision;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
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
using Seprays.Core;
using System.Text.RegularExpressions;
using Seprays.Platform;
using Seprays.Motion;
using Seprays.Model;
using Seprays.Core.Control;
using Seprays.Core.Tools;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;

namespace ZMSYSTEM.UI.Pages
{
    /// <summary>
    /// resolutionComputePage.xaml 的交互逻辑
    /// </summary>
    public partial class resolutionComputePage : Page, IPageBase
    {

        //bool STOP = false;
        //private DispatcherTimer dpTimer; //在UI线程中，当UI线程暂停时，dpTimer也会中断。
        private Line lineD = new Line();
        private bool Result = true;
        private int MoErr = 0;
        public PointF BaseMarkPoint;
        public float pointX1;
        public float pointX2;
        public float pointY1;
        public float pointY2;
        public float moveX;
        public float moveY;
        public float ResolutionX;
        public float ResolutionY;
        public double Score;
        public Bitmap ho_ImageMark;
        public float TrimSpeed = 0.01f;
        public delegate void ShowParameterWindowHandler();
        public event ShowParameterWindowHandler ShowParameterWindowFun;
        public delegate void UpdateResolutionHandler(float ResolutionX, float ResolutionY);
        public event UpdateResolutionHandler UpdateResolutionFun;

        public resolutionComputePage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 放弃按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Close_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.cameraPage.Cb_EnableCursor.Visibility = Visibility.Visible;
            MainWindow.cameraPage.Cb_MillingCutterMarkLine.Visibility = Visibility.Visible;
            MainWindow.cameraPage.Btn_Grage.Visibility = Visibility.Visible;
            //MainWindow.cameraPage.ellipse1.Visibility = Visibility.Visible;
            //MainWindow.cameraPage.ellipse.Visibility = Visibility.Visible;
            MainWindow.mainWindow.ShowMainMenu();
            ShowParameterWindowFun();
            //global.isKeyPressing = false;
            //global.isMouseMoving = false;
            //global.isKeyUnEnable = false;
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            if (global.LPlat != null)
            {
                global.LPlat.RecvEvent -= CurrPlat_RecvEvent;
                // global.CurrPlat.RecvEvent -= CurrPlat_RecvEvent;
            }
            if (global.RPlat != null)
            {
                global.RPlat.RecvEvent -= CurrPlat_RecvEvent;
                // global.CurrPlat.RecvEvent -= CurrPlat_RecvEvent;
            }
            global.CameraCanvasClick = false;
            Common.Common.CloseAllLed();
            MainWindow.mainWindow.ShowMainMenu();
            Common.PublicModelMethod.FlushMemory();
        }

        private void Tb_Displacement_PreviewTextInput(object sender, TextCompositionEventArgs e)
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

        /// <summary>
        /// 标靶设定
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_ResolutionCompute7_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                MainWindow.cameraPage.rect.Visibility = Visibility.Visible;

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
                threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;
                threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                Thread thread = new Thread(ThreadFun);
                thread.IsBackground = true;
                thread.Start(threadParam);

            }
            catch
            { }
        }

        private void ThreadFun(object ob)
        {
            ThreadParam threadParam = ob as ThreadParam;
            global.vision.DealShapeModel(threadParam.ho_Image, threadParam.rectangleView, threadParam.rectangle, out BaseMarkPoint, out Score, out ho_ImageMark);
            //HDevelopExport.DealShapeModel(global.CameraView_Width, global.CameraView_Height, threadParam.ho_Image, (float)threadParam.ViewWidth, (float)threadParam.ViewHeight, threadParam.rectangleView, threadParam.rectangle, out BaseMarkPoint, out Score, out ho_ImageMark);
            double minScore = 30;
            if (global.CurrPlat.PlatName == 1)
            {
                minScore = global.leftParameter.MinScore;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                minScore = global.rightParameter.MinScore;
            }
            if (Score * 100 > minScore)
            {
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    Lb_ResolutionCompute.Items.Add(Lang.T("标靶设定成功。"));
                    Lb_ResolutionCompute.ScrollIntoView(Lb_ResolutionCompute.Items[Lb_ResolutionCompute.Items.Count - 1]);
                }));
            }
            else
            {
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    Lb_ResolutionCompute.Items.Add(Lang.T("标靶设定失败，请选择新区域"));
                    Lb_ResolutionCompute.ScrollIntoView(Lb_ResolutionCompute.Items[Lb_ResolutionCompute.Items.Count - 1]);
                }));
            }
        }

        private void Btn_ResolutionCompute1_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                if (ho_ImageMark == null)
                {

                    Lb_ResolutionCompute.Items.Add(Lang.T("请先制作 标靶设定"));
                    return;
                }
                Bitmap ho_Image = null;
                MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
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
                //threadParam.rectangle = MainWindow.rightParameter.BaseMarkRect2[0];
                threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                threadParam.CurMarkIndex = 1;
                Thread thread = new Thread(MarkThreadFun);
                thread.IsBackground = true;
                thread.Start(threadParam);
            }
            catch
            {

            }

        }

        public void MarkThreadFun(object ob)
        {
            ThreadParam threadParam = ob as ThreadParam;
            global.vision.FindShape(threadParam.ho_Image, threadParam.rectangleView, out BaseMarkPoint, out Score, ho_ImageMark);
            double minScore = 30;
            if (global.CurrPlat.PlatName == 1)
            {
                minScore = global.leftParameter.MinScore;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                minScore = global.rightParameter.MinScore;
            }
            if (Score * 100 > minScore)
            {
                MyLog.TLog("resolu", "MarkThreadFun", 0, "BaseMarkPoint.x:" + BaseMarkPoint.X.ToString() + " | BaseMarkPoint.y:" + BaseMarkPoint.Y.ToString());
                switch (threadParam.CurMarkIndex)
                {

                    case 1:
                        pointX1 = BaseMarkPoint.X;
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Lb_ResolutionCompute.Items.Add("X1 = " + pointX1.ToString("f0"));
                            PointF pointF = new PointF();
                            pointF.X = BaseMarkPoint.X * (float)threadParam.rectangleView.Width / (float)global.CameraView_Width;
                            pointF.Y = BaseMarkPoint.Y * (float)threadParam.rectangleView.Height / (float)global.CameraView_Height;
                            CheckAllStepsComplete(); 
                            Lb_ResolutionCompute.ScrollIntoView(Lb_ResolutionCompute.Items[Lb_ResolutionCompute.Items.Count - 1]);
                        }));
                        _resolutionStepCompleteCount += 1;
                        break;
                    case 2:
                        pointY1 = BaseMarkPoint.Y;
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Lb_ResolutionCompute.Items.Add("Y1 = " + pointY1.ToString("f0"));
                            PointF pointF = new PointF();
                            pointF.X = BaseMarkPoint.X * (float)threadParam.rectangleView.Width / (float)global.CameraView_Width;
                            pointF.Y = BaseMarkPoint.Y * (float)threadParam.rectangleView.Height / (float)global.CameraView_Height;
                            _resolutionStepCompleteCount++;
                            CheckAllStepsComplete();
                            Lb_ResolutionCompute.ScrollIntoView(Lb_ResolutionCompute.Items[Lb_ResolutionCompute.Items.Count - 1]);
                        }));
                        break;
                    case 3:
                        pointX2 = BaseMarkPoint.X;
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Lb_ResolutionCompute.Items.Add("X2 = " + pointX2.ToString("f0"));
                            Btn_ResolutionCompute8.IsEnabled = true;
                            PointF pointF = new PointF();
                            pointF.X = BaseMarkPoint.X * (float)threadParam.rectangleView.Width / (float)global.CameraView_Width;
                            pointF.Y = BaseMarkPoint.Y * (float)threadParam.rectangleView.Height / (float)global.CameraView_Height;
                            _resolutionStepCompleteCount++;
                            CheckAllStepsComplete();
                            Lb_ResolutionCompute.ScrollIntoView(Lb_ResolutionCompute.Items[Lb_ResolutionCompute.Items.Count - 1]);
                        }));
                        break;
                    case 4:
                        pointY2 = BaseMarkPoint.Y;
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Lb_ResolutionCompute.Items.Add("Y2 = " + pointY2.ToString("f0"));
                            Btn_ResolutionCompute8.IsEnabled = true;
                            PointF pointF = new PointF();
                            pointF.X = BaseMarkPoint.X * (float)threadParam.rectangleView.Width / (float)global.CameraView_Width;
                            pointF.Y = BaseMarkPoint.Y * (float)threadParam.rectangleView.Height / (float)global.CameraView_Height;
                            _resolutionStepCompleteCount++;
                            CheckAllStepsComplete();
                            Lb_ResolutionCompute.ScrollIntoView(Lb_ResolutionCompute.Items[Lb_ResolutionCompute.Items.Count - 1]);
                        }));
                        break;
                }
            }
            else
            {
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    Lb_ResolutionCompute.Items.Add(Lang.T("图片相似度未达标！"));

                    Lb_ResolutionCompute.ScrollIntoView(Lb_ResolutionCompute.Items[Lb_ResolutionCompute.Items.Count - 1]);
                }));
            }
        }

        /// <summary>
        /// 像素信息
        /// </summary>
        private void CheckAllStepsComplete()
        {
            if (_resolutionStepCompleteCount==4)
            {
                float deltaX = Math.Abs(pointX2 - pointX1);
                float deltaY = Math.Abs(pointY2 - pointY1);
                if (deltaX < 1e-3f || deltaY < 1e-3f || moveX <= 0 || moveY <= 0)
                {
                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        Lb_ResolutionCompute.Items.Add(Lang.T("数据无效，请重新取回！"));
                        Lb_ResolutionCompute.ScrollIntoView(Lb_ResolutionCompute.Items[Lb_ResolutionCompute.Items.Count - 1]);
                        _resolutionStepCompleteCount = 0;
                    }));
                    return;
                }

                //避免影响
                //ResolutionX = Math.Abs(moveX / (pointX2 - pointX1));
                //ResolutionY = Math.Abs(moveY / (pointY2 - pointY1));
                float XResolution = Math.Abs(moveX / deltaX);
                float YResolution = Math.Abs(moveY / deltaY);
                if (float.IsNaN(XResolution) || float.IsInfinity(XResolution) || XResolution <= 0 ||
                    float.IsNaN(YResolution) || float.IsInfinity(YResolution) || YResolution <= 0)
                {
                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        Lb_ResolutionCompute.Items.Add(Lang.T("数据无效，请重新取回！"));
                        Lb_ResolutionCompute.ScrollIntoView(Lb_ResolutionCompute.Items[Lb_ResolutionCompute.Items.Count - 1]);
                        _resolutionStepCompleteCount = 0;
                    }));
                    return;
                }
                
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    if (global.curUserAccount.UserName == "Developer")
                    {
                        ResolutionX = XResolution;
                        ResolutionY = YResolution;
                        Lb_ResolutionCompute.Items.Add(Lang.T("X像素解析度：") + ResolutionX.ToString("f5"));
                        Lb_ResolutionCompute.Items.Add(Lang.T("Y像素解析度：") + ResolutionY.ToString("f5"));
                    }
                    Lb_ResolutionCompute.Items.Add("\n"+ Lang.T("===== 解析度结果 ====="));
                    Lb_ResolutionCompute.Items.Add($"X ：{XResolution:F6} mm/pixel");
                    Lb_ResolutionCompute.Items.Add($"Y ：{YResolution:F6} mm/pixel");
                    Lb_ResolutionCompute.ScrollIntoView(Lb_ResolutionCompute.Items[Lb_ResolutionCompute.Items.Count - 1]);
                    _resolutionStepCompleteCount = 0;
                }));
            }
        }
        private void Btn_ResolutionCompute2_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                if (ho_ImageMark == null)
                {
                    Lb_ResolutionCompute.Items.Add(Lang.T("请先制作 标靶设定"));
                    return;
                }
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
                //threadParam.rectangle = MainWindow.rightParameter.BaseMarkRect2[0];
                threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                threadParam.CurMarkIndex = 2;
                Thread thread = new Thread(MarkThreadFun);
                thread.IsBackground = true;
                thread.Start(threadParam);
                thread.Join();
            }
            catch
            { }

        }

        private void Btn_ResolutionCompute5_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                if (ho_ImageMark == null)
                {
                    Lb_ResolutionCompute.Items.Add(Lang.T("请先制作 标靶设定"));
                    return;
                }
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
                //threadParam.rectangle = MainWindow.rightParameter.BaseMarkRect2[0];
                threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                threadParam.CurMarkIndex = 3;
                Thread thread = new Thread(MarkThreadFun);
                thread.IsBackground = true;
                thread.Start(threadParam);

            }
            catch
            { }

        }

        private void Btn_ResolutionCompute6_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                if (ho_ImageMark == null)
                {
                    Lb_ResolutionCompute.Items.Add(Lang.T("请先制作 标靶设定"));
                    return;
                }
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
                //threadParam.rectangle = MainWindow.rightParameter.BaseMarkRect2[0];
                threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                threadParam.CurMarkIndex = 4;
                Thread thread = new Thread(MarkThreadFun);
                thread.IsBackground = true;
                thread.Start(threadParam);

            }
            catch
            { }

        }

        private async void Btn_ResolutionCompute3_Click(object sender, RoutedEventArgs e)
        {
            float pos = Convert.ToSingle(Tb_Displacement.Text);
            await Task.Run(() =>
            {
                try
                {
                    int nAxis = global.CurrCut.AxisX;
                    int dir = 1;

                    if (global.motion.Handle != (IntPtr)0)
                    {
                        float beforePos = 0;
                        if (!global.motion.GetPosition(nAxis, ref beforePos, ref MoErr))
                        {
                            return;
                        }
                        float targetPos = beforePos + dir * pos;
                        if (!global.motion.Move(nAxis, dir * pos, false, ref MoErr))
                        {
                            return;
                        }
                        if (!global.motion.WaitAxis(nAxis, targetPos, 0.01f, ref MoErr))
                        {
                            moveX = 0;
                            return;
                        }
                        float afterPos = 0;
                        if (global.motion.GetPosition(nAxis, ref afterPos, ref MoErr))
                        {
                            moveX = Math.Abs(afterPos - beforePos);
                        }
                        else
                        {
                            moveX = Math.Abs(pos);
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
            });

        }

        private async void Btn_ResolutionCompute4_Click(object sender, RoutedEventArgs e)
        {
            float pos = Convert.ToSingle(Tb_Displacement.Text);
            await Task.Run(() =>
            {
                try
                {
                    int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                    int dir = -1;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        float beforePos = 0;
                        if (!global.motion.GetPosition(nAxis, ref beforePos, ref MoErr))
                        {
                            return;
                        }
                        float targetPos = beforePos + dir * pos;
                        if (!global.motion.Move(nAxis, dir * pos, false, ref MoErr))
                        {
                            return;
                        }
                        if (!global.motion.WaitAxis(nAxis, targetPos, 0.01f, ref MoErr))
                        {
                            moveY = 0;
                            return;
                        }
                        float afterPos = 0;
                        if (global.motion.GetPosition(nAxis, ref afterPos, ref MoErr))
                        {
                            moveY = Math.Abs(afterPos - beforePos);
                        }
                        else
                        {
                            moveY = Math.Abs(pos);
                        }
                    }
                    else
                    {
                        MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch
                {
                    MessageBox.Show(Lang.T("Y1轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            });
        
        }

        /// <summary>
        /// 取回按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_ResolutionCompute8_Click(object sender, RoutedEventArgs e)
        {
            float deltaX = Math.Abs(pointX2 - pointX1);
            float deltaY = Math.Abs(pointY2 - pointY1);
            ResolutionX = (deltaX >= 1e-3f && moveX > 0) ? Math.Abs(moveX / deltaX) : float.NaN;
            ResolutionY = (deltaY >= 1e-3f && moveY > 0) ? Math.Abs(moveY / deltaY) : float.NaN;
            if (float.IsNaN(ResolutionX) || float.IsInfinity(ResolutionX) || ResolutionX <= 0 ||
                float.IsNaN(ResolutionY) || float.IsInfinity(ResolutionY) || ResolutionY <= 0)
            {
                MainWindow.cameraPage.Cb_EnableCursor.Visibility = Visibility.Visible;
                MainWindow.cameraPage.Cb_MillingCutterMarkLine.Visibility = Visibility.Visible;
                MainWindow.cameraPage.Btn_Grage.Visibility = Visibility.Visible;
                MessageBox.Show(Lang.T("数据无效，请重新取回！"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information);
                return;
            }
            //Lb_ResolutionCompute.Items.Add(System.Windows.Application.Current.Resources["X_PIXEL_RESOLUTION"] as string + ResolutionX.ToString("f5"));
            //Lb_ResolutionCompute.Items.Add(System.Windows.Application.Current.Resources["Y_PIXEL_RESOLUTION"] as string + ResolutionY.ToString("f5"));
            if (MessageBox.Show(Lang.T("是否保存程序"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
            {

                //global.cameraOne.UserSetSave();
                global.leftParameter.BtSt = -1;
                global.leftParameter.BaseMarkPoint1St = false;
                global.leftParameter.BaseMarkPoint2St = false;
                global.rightParameter.BtSt = -1;
                global.rightParameter.BaseMarkPoint1St = false;
                global.rightParameter.BaseMarkPoint2St = false;
                try
                {

                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter && global.CurrPlat.PlatName == 2)
                    {
                        global.cameraTwo.UserSetSave();
                    }
                    else
                    {
                        global.cameraOne.UserSetSave();
                    }

                }
                catch (Exception ex)
                {
                    global.logger.Info(Lang.T("UserSetSave左台版保存失败") + ex);
                }
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    if (global.CurrPlat.PlatName == 1)
                    {
                        global.systemParameter.ResolutionX = ResolutionX;
                        global.systemParameter.ResolutionY = ResolutionY;
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        global.systemParameter.ResolutionX2 = ResolutionX;
                        global.systemParameter.ResolutionY2 = ResolutionY;
                    }
                }
                else
                {
                    global.systemParameter.ResolutionX = ResolutionX;
                    global.systemParameter.ResolutionY = ResolutionY;
                }

                UpdateResolutionFun(ResolutionX, ResolutionY);


            }
            else
            {

            }
            MainWindow.mainWindow.ShowMainMenu();
            MainWindow.cameraPage.Cb_EnableCursor.Visibility = Visibility.Visible;
            MainWindow.cameraPage.Cb_MillingCutterMarkLine.Visibility = Visibility.Visible;
            MainWindow.cameraPage.Btn_Grage.Visibility = Visibility.Visible;
            //MainWindow.cameraPage.ellipse1.Visibility = Visibility.Visible;
            //MainWindow.cameraPage.ellipse.Visibility = Visibility.Visible;

            ShowParameterWindowFun();
        }

        /// <summary>
        /// 页面加载
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // 设定相机亮度
            global.cameraOne.ExposureTime = global.leftParameter.LightResolutionCompute;
            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {
                global.cameraTwo.ExposureTime = global.rightParameter.LightResolutionCompute;
            }
            MainWindow.cameraPage.ellipse1.Visibility = Visibility.Hidden;
            MainWindow.cameraPage.ellipse.Visibility = Visibility.Hidden;
            global.currentPage = CurrentPage.resolutionComputePage;
            global.Machine.SetMachineState(MachineState.OPERATE);
            Rb_1Plate.Visibility = Visibility.Hidden;
            Rb_2Plate.Visibility = Visibility.Hidden;
            MainWindow.cameraPage.canvas.IsEnabled = false;
            MainWindow.cameraPage.Cb_EnableCursor.Visibility = Visibility.Hidden;
            MainWindow.cameraPage.Cb_MillingCutterMarkLine.Visibility = Visibility.Hidden;

             if (global.curUserAccount.UserName != "Developer")
            {
                MainWindow.cameraPage.Btn_Grage.Visibility = Visibility.Hidden;
            }
            float pos = 0;
            int err = 0;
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
            EnableUI(false);
            global.motion.GetPosition(global.LPlat.DevParameter.AxisIndex, ref pos, ref err);
            if (pos - global.systemParameter.SafeLocationY1 >= 50.1f)
            {
                EnableUI(true);
                MainWindow.cameraPage.canvas.IsEnabled = true;
                global.LPlat.CurrPlatPos = PlatPos.Workpos;
                global.CurrCut = global.LCut;
                MainWindow.cameraPage.CameraChange(1);
                global.CurrCut.MoveToCameraFocalDistance(true, false, ref MoErr);
            }
            if (global.RPlat != null)
            {
                global.RPlat.CurrPlatPos = PlatPos.SafePos;
                global.motion.WaitAxis(global.RPlat.DevParameter.AxisIndex, ref MoErr);
                global.motion.WaitAxis(global.RCut.AxisX, ref MoErr);
                global.motion.WaitAxis(global.RCut.AxisZ, ref MoErr);

                global.motion.GetPosition(global.RPlat.DevParameter.AxisIndex, ref pos, ref err);
                if (pos - global.systemParameter.SafeLocationY2 >= 50.1f)
                {
                    EnableUI(true);
                    MainWindow.cameraPage.canvas.IsEnabled = true;
                    global.RPlat.CurrPlatPos = PlatPos.Workpos;
                    global.CurrCut = global.RCut;
                    MainWindow.cameraPage.CameraChange(2);
                    global.CurrCut.MoveToCameraFocalDistance(true, false, ref MoErr);
                }
            }
            SetCameraCont();
        }

        private void EnableUI(bool enable)
        {
            this.Dispatcher.Invoke(new Action(() =>
            {
                Tb_Displacement.IsEnabled = enable;
                Btn_ResolutionCompute1.IsEnabled = enable;
                Btn_ResolutionCompute2.IsEnabled = enable;
                Btn_ResolutionCompute3.IsEnabled = enable;
                Btn_ResolutionCompute4.IsEnabled = enable;
                Btn_ResolutionCompute5.IsEnabled = enable;
                Btn_ResolutionCompute6.IsEnabled = enable;
                Btn_ResolutionCompute7.IsEnabled = enable;
                Btn_ResolutionCompute8.IsEnabled = enable;
            }));
        }
        private void SetCameraCont()
        {
            MainWindow.cameraPage.lineV.Visibility = System.Windows.Visibility.Visible;
            MainWindow.cameraPage.lineH.Visibility = System.Windows.Visibility.Visible;
            //MainWindow.cameraPage.lineD.Visibility = System.Windows.Visibility.Visible;
            MainWindow.cameraPage.SetrectVisiblity(true);
            MainWindow.cameraPage.SetrectVisiblity(true);
            MainWindow.cameraPage.Setrect1Visiblity(true);
            MainWindow.cameraPage.SetDirecBtnVisual(true);
            MainWindow.cameraPage.rect2.Visibility = Visibility.Visible;
            MainWindow.cameraPage.ellipse.Visibility = Visibility.Visible;
            if (global.systemParameter.spindlesType == SpindlesType.Saw)
            {
                MainWindow.cameraPage.ellipse.Visibility = Visibility.Hidden;
                //MainWindow.cameraPage.rect1.Visibility = Visibility.Hidden;
            }
            MainWindow.cameraPage.Btn_CameraFocalDistance.Visibility = Visibility.Hidden;
            MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
            MainWindow.cameraPage.ellipse1.Visibility = Visibility.Hidden;
            MainWindow.cameraPage.ellipse.Visibility = Visibility.Hidden;
            MainWindow.cameraPage.rect2.Visibility = Visibility.Hidden;
            MainWindow.cameraPage.Markrect.Visibility = Visibility.Hidden;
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
        private bool InitCompleted = false;
        private object _obj = new object();
        private void CurrPlat_RecvEvent(string sType, int flag)
        {
            bool ret = true;
            int err = 0;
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
                                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                                ret = global.CurrCut.MoveToCameraFocalDistance(true, false, ref MoErr);
                              if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                EnableUI(true);
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.canvas.IsEnabled = true;
                                }));
                            }
                            break;
                        case "PlatDoubleClick":
                            if (global.LPlat.CurrPlatPos == PlatPos.Workpos)
                            {
                                ret = global.CurrCut.MoveToCameraFocalDistance(false, false, ref MoErr);
                              if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = global.CurrCut.MoveToSafePos(ref err);
                              if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                EnableUI(false);
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.canvas.IsEnabled = false;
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
                                    MainWindow.cameraPage.SetCursor(0);
                                }));
                                ret = global.CurrCut.MoveInWorkPos(ref err);
                              if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = global.CurrCut.MoveToCameraFocalDistance(true, false, ref MoErr);
                              if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                EnableUI(true);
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
                              if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = global.CurrCut.MoveToSafePos(ref err);
                              if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                EnableUI(false);
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.canvas.IsEnabled = false;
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
        private bool[] KEYPRESS = new bool[8] { true, true, true, true, true, true, true, true };
        private bool[] CTIME = new bool[8] { true, true, true, true, true, true, true, true };
       // DateTime dt1 = DateTime.Now;
        private DateTime[] dtPress = new DateTime[8];
        public void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            //if (global.isMouseMoving)
            //{
            //    return;
            //}
            //global.isKeyPressing = true;
            global.CameraCanvasClick = true;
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
            else if (e.Key == Key.Right/* && !KEYPRESS[5]*/)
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
        private int _resolutionStepCompleteCount = 0;
        private async void Btn_ResolutionCompute81_Click(object sender, RoutedEventArgs e)
        {
            if (ho_ImageMark == null)
            {

                Lb_ResolutionCompute.Items.Add(Lang.T("请先制作 标靶设定"));
                return;
            }
            _resolutionStepCompleteCount = 0;
            Btn_ResolutionCompute8_Copy.IsEnabled = false;
            try
            {

                await ComputeX1Async();
                await MoveXAsync();      
                await ComputeX2Async();
                await ComputeY1Async();
                await MoveYAsync();      
                await ComputeY2Async();     
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
            }
            finally
            {
                Btn_ResolutionCompute8_Copy.IsEnabled = true;
            }
        }

        /// <summary>
        /// 移动X
        /// </summary>
        /// <returns></returns>
        private Task MoveXAsync()
        {
            float displacementValue = 0;
            int dir = 1;
            Dispatcher.Invoke(() =>
            {
                displacementValue = Convert.ToSingle(Tb_Displacement.Text);
            });
            float relativeDisplacement = dir * displacementValue;

            return Task.Run(() =>
            {
                int nAxis = global.CurrCut.AxisX;
                int err = 0;
                if (global.motion.Handle != (IntPtr)0)
                {
                    float beforePos = 0;
                    if (!global.motion.GetPosition(nAxis, ref beforePos, ref err))
                    {
                        moveX = 0;
                        return;
                    }
                    float targetPos = beforePos + relativeDisplacement;
                    bool moveSuccess = global.motion.Move(nAxis, relativeDisplacement, false, ref err);
                    if (!moveSuccess)
                    {
                        moveX = 0;
                        return;
                    }
                    if (!global.motion.WaitAxis(nAxis, targetPos, 0.01f, ref err))
                    {
                        moveX = 0;
                        return;
                    }
                    float afterPos = 0;
                    if (global.motion.GetPosition(nAxis, ref afterPos, ref err))
                    {
                        moveX = Math.Abs(afterPos - beforePos);
                    }
                    else
                    {
                        moveX = Math.Abs(displacementValue);
                    }
                }
                else
                {
                    moveX = 0;
                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"),
                            Lang.T("提示"),
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }));
                }
            });
        }
        /// <summary>
        /// 移动Y
        /// </summary>
        /// <returns></returns>
        private Task MoveYAsync()
        {
            float displacementValue = 0;
            int dir = -1;
            Dispatcher.Invoke(() =>
            {
                displacementValue = Convert.ToSingle(Tb_Displacement.Text);
            });
            float relativeDisplacement = dir * displacementValue;

            return Task.Run(() =>
            {
                int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                int err = 0;

                if (global.motion.Handle != (IntPtr)0)
                {
                    float beforePos = 0;
                    if (!global.motion.GetPosition(nAxis, ref beforePos, ref err))
                    {
                        moveY = 0;
                        return;
                    }
                    float targetPos = beforePos + relativeDisplacement;
                    bool moveSuccess = global.motion.Move(nAxis, relativeDisplacement, false, ref err);
                    if (!moveSuccess)
                    {
                        moveY = 0;
                        Dispatcher.BeginInvoke(new Action(() =>
                        {
                            MessageBox.Show($"Y Axis move failed，ErrID：{err}",
                                Lang.T("提示"),
                                MessageBoxButton.OK, MessageBoxImage.Error);
                        }));
                        return;
                    }
                    if (!global.motion.WaitAxis(nAxis, targetPos, 0.01f, ref err))
                    {
                        moveY = 0;
                        return;
                    }
                    float afterPos = 0;
                    if (global.motion.GetPosition(nAxis, ref afterPos, ref err))
                    {
                        moveY = Math.Abs(afterPos - beforePos);
                    }
                    else
                    {
                        moveY = Math.Abs(displacementValue);
                    }
                }
                else
                {
                    moveY = 0;
                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"),
                            Lang.T("提示"),
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }));
                }
            });
        }
        /// <summary>
        /// 计算X1
        /// </summary>
        /// <returns></returns>
        private Task ComputeX1Async()
        {
            float canvasWidth = 0;
            float canvasHeight = 0;
            Dispatcher.Invoke(() =>
            {
                canvasWidth = (float)MainWindow.cameraPage.canvas.Width;
                canvasHeight = (float)MainWindow.cameraPage.canvas.Height;
            });

            return Task.Run(() =>
            {
                try
                {
                    if (ho_ImageMark == null)
                    {
                        Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Lb_ResolutionCompute.Items.Add(Lang.T("请先制作 标靶设定"));
                            Lb_ResolutionCompute.ScrollIntoView(Lb_ResolutionCompute.Items[Lb_ResolutionCompute.Items.Count - 1]);
                        }));
                        return;
                    }

                    Bitmap ho_Image = null;
                    MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
                    if (ho_Image == null)
                    {
                        Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Lb_ResolutionCompute.Items.Add("[X1]"+ Lang.T("相机获取图像失败"));
                        }));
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
                    threadParam.rectangleView.Width = canvasWidth;
                    threadParam.rectangleView.Height = canvasHeight;
                    //threadParam.rectangle = MainWindow.rightParameter.BaseMarkRect2[0];
                    threadParam.ViewWidth = canvasWidth;
                    threadParam.ViewHeight = canvasHeight;
                    threadParam.CurMarkIndex = 1;
                    Thread thread = new Thread(MarkThreadFun);
                    thread.IsBackground = true;
                    thread.Start(threadParam);
                    thread.Join();
                }
                catch (Exception ex)
                {
                    string str = "[X1]" + Lang.T("执行失败!") + "：" + ex.Message;
                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        Lb_ResolutionCompute.Items.Add(str);
                    }));
                }
            });
        }
        /// <summary>
        /// 计算X2
        /// </summary>
        /// <returns></returns>
        private Task ComputeX2Async()
        {
            float canvasWidth = 0;
            float canvasHeight = 0;
            Dispatcher.Invoke(() =>
            {
                canvasWidth = (float)MainWindow.cameraPage.canvas.Width;
                canvasHeight = (float)MainWindow.cameraPage.canvas.Height;
            });

            return Task.Run(() =>
            {
                try
                {
                    if (ho_ImageMark == null)
                    {
                        Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Lb_ResolutionCompute.Items.Add(Lang.T("请先制作 标靶设定"));
                            Lb_ResolutionCompute.ScrollIntoView(Lb_ResolutionCompute.Items[Lb_ResolutionCompute.Items.Count - 1]);
                        }));
                        return;
                    }

                    Bitmap ho_Image = null;
                    MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
                    if (ho_Image == null)
                    {
                        Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Lb_ResolutionCompute.Items.Add("[X2]"+ Lang.T("相机获取图像失败"));
                        }));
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
                    threadParam.rectangleView.Width = canvasWidth;
                    threadParam.rectangleView.Height = canvasHeight;
                    //threadParam.rectangle = MainWindow.rightParameter.BaseMarkRect2[0];
                    threadParam.ViewWidth = canvasWidth;
                    threadParam.ViewHeight = canvasHeight;
                    threadParam.CurMarkIndex = 3;
                    Thread thread = new Thread(MarkThreadFun);
                    thread.IsBackground = true;
                    thread.Start(threadParam);
                    thread.Join();
                }
                catch (Exception ex)
                {
                    string str = "[X2]" + Lang.T("执行失败!") + "：" + ex.Message;
                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        Lb_ResolutionCompute.Items.Add(str);
                    }));
                }
            });
        }
        /// <summary>
        /// 计算Y1
        /// </summary>
        /// <returns></returns>
        private Task ComputeY1Async()
        {
            float canvasWidth = 0;
            float canvasHeight = 0;
            Dispatcher.Invoke(() =>
            {
                canvasWidth = (float)MainWindow.cameraPage.canvas.Width;
                canvasHeight = (float)MainWindow.cameraPage.canvas.Height;
            });

            return Task.Run(() =>
            {
                try
                {
                    if (ho_ImageMark == null)
                    {
                        Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Lb_ResolutionCompute.Items.Add(Lang.T("请先制作 标靶设定"));
                            Lb_ResolutionCompute.ScrollIntoView(Lb_ResolutionCompute.Items[Lb_ResolutionCompute.Items.Count - 1]);
                        }));
                        return;
                    }

                    Bitmap ho_Image = null;
                    MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
                    if (ho_Image == null)
                    {
                        Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Lb_ResolutionCompute.Items.Add("[Y1]"+ Lang.T("相机获取图像失败"));
                        }));
                        return;
                    }

                    ThreadParam threadParam = new ThreadParam();
                    threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                    if (ho_Image != null)
                    {
                        ho_Image.Dispose();
                        ////
                    }
                    threadParam.rectangleView.X = 0;
                    threadParam.rectangleView.Y = 0;
                    threadParam.rectangleView.Width = canvasWidth;
                    threadParam.rectangleView.Height = canvasHeight;
                    //threadParam.rectangle = MainWindow.rightParameter.BaseMarkRect2[0];
                    threadParam.ViewWidth = canvasWidth;
                    threadParam.ViewHeight = canvasHeight;
                    threadParam.CurMarkIndex = 2;
                    Thread thread = new Thread(MarkThreadFun);
                    thread.IsBackground = true;
                    thread.Start(threadParam);
                    thread.Join();
                }
                catch (Exception ex)
                {
                    string str = "[Y1]" + Lang.T("执行失败!") + "：" + ex.Message;
                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        Lb_ResolutionCompute.Items.Add(str);
                    }));
                }
            });
        }
        /// <summary>
        /// 计算Y2
        /// </summary>
        /// <returns></returns>
        private Task ComputeY2Async()
        {
            float canvasWidth = 0;
            float canvasHeight = 0;
            Dispatcher.Invoke(() =>
            {
                canvasWidth = (float)MainWindow.cameraPage.canvas.Width;
                canvasHeight = (float)MainWindow.cameraPage.canvas.Height;
            });

            return Task.Run(() =>
            {
                try
                {
                    if (ho_ImageMark == null)
                    {
                        Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Lb_ResolutionCompute.Items.Add(Lang.T("请先制作 标靶设定"));
                            Lb_ResolutionCompute.ScrollIntoView(Lb_ResolutionCompute.Items[Lb_ResolutionCompute.Items.Count - 1]);
                        }));
                        return;
                    }

                    Bitmap ho_Image = null;
                    MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
                    if (ho_Image == null)
                    { 
                        Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Lb_ResolutionCompute.Items.Add("[Y2]"+ Lang.T("相机获取图像失败"));
                        }));
                        return;
                    }

                    ThreadParam threadParam = new ThreadParam();
                    threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                    if (ho_Image != null)
                    {
                        ho_Image.Dispose();
                        ////
                    }
                    threadParam.rectangleView.X = 0;
                    threadParam.rectangleView.Y = 0;
                    threadParam.rectangleView.Width = canvasWidth;
                    threadParam.rectangleView.Height = canvasHeight;
                    //threadParam.rectangle = MainWindow.rightParameter.BaseMarkRect2[0];
                    threadParam.ViewWidth = canvasWidth;
                    threadParam.ViewHeight = canvasHeight;
                    threadParam.CurMarkIndex = 4;
                    Thread thread = new Thread(MarkThreadFun);
                    thread.IsBackground = true;
                    thread.Start(threadParam);
                    thread.Join();
                }
                catch (Exception ex)
                {
                    string str = "[Y2]" + Lang.T("执行失败!") + "：" + ex.Message;
                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                          Lb_ResolutionCompute.Items.Add(str);
                    }));
                }
            });
        }
    }
}
