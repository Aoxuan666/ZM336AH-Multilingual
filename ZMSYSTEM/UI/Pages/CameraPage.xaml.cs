using Seprays.Model.Localization;
using HalconDotNet;
using Seprays.Apparatus;
using Seprays.Camera;
using Seprays.Core;
using Seprays.Core.Control;
using Seprays.Model;
using Seprays.Model.Enum;
using Seprays.Motion;
using Seprays.Platform;
using Seprays.Vision;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using ZMSYSTEM.Common;
using Seprays.EdgeFound;
using System.Windows.Threading;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;

namespace ZMSYSTEM.UI.Pages
{
    /// <summary>
    /// CameraPage.xaml 的交互逻辑
    /// </summary>
    public partial class CameraPage : Page
    {
        public float pointX1;
        public float pointX2;
        public float pointY1;
        public float pointY2;
        public float moveX;
        public float moveY;
        public float ResolutionX;
        public float ResolutionY;
        public HObject ho_ImageMark;
        //public static bool STOP = false;
        public double Score;
        public PointF BaseMarkPoint;
        public int MoErr;
        //private bool ShowFlag = false;
        public bool EnableCursor = false;
        private WriteableBitmap _wbmp;
        private bool _inited = false;
        #region 相机窗口新增
        private Line lineD = new Line();
        public Line lineV = new Line();
        public Line lineH = new Line();
        private Line lineV1 = new Line();
        private Line lineV2 = new Line();
        private Line lineH1 = new Line();
        private Line lineH2 = new Line();
        //20260525
        private Line lineEdge = new Line();
        //20260525
        public Line lineA = new Line();
        //20260525
        public Line lineB = new Line();
        public double  canvWidth=1;
        public double canvHeight = 1;

        public long orgExposureTime;
        public long orgSaturation;
        public float orgGamma;
        private ICamera camera = null;

        #endregion

        public CameraPage()
        {
            ResolutionX = global.systemParameter.ResolutionX;
            ResolutionY = global.systemParameter.ResolutionY;
            camera = global.cameraOne;
            if (global.CurrPlat == null)
            {
                if (global.RPlat != null)
                {
                    if (global.RPlat.CurrPlatPos != PlatPos.SafePos)
                    {
                        global.CurrPlat = global.RPlat;
                        global.CurrCut = global.RCut;
                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                        {
                            camera = global.cameraTwo;
                            ResolutionX = global.systemParameter.ResolutionX2;
                            ResolutionY = global.systemParameter.ResolutionY2;
                        }
                    }
                    else if (global.LPlat.CurrPlatPos != PlatPos.SafePos)
                    {
                        global.CurrPlat = global.LPlat;
                        global.CurrCut = global.LCut;
                    }
                    else
                    {
                        global.CurrPlat = global.LPlat;
                        global.CurrCut = global.LCut;
                    }
                }
                else
                {
                    global.CurrPlat = global.LPlat;
                    global.CurrCut = global.LCut;
                }
            }
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {

                #region 相机窗口新增
                //canvas.Width = (this.Height - 2) * 1.25;
                //canvas.Height = (this.Height - 2);
                canvas.Width = MainWindow.mainWindow.CameraBorder.Width;
                canvas.Height = MainWindow.mainWindow.CameraBorder.Height;
                //20260525
                canvWidth = canvas.Width;
                canvHeight = canvas.Height;

                if (global.systemParameter.spindlesType == SpindlesType.Saw)
                {
                    double mouseHeight = global.systemParameter.ResolutionY * global.CameraView_Height;
                    if (mouseHeight == 0)
                    {
                        throw new ArgumentException(Lang.T("分辨率参数错误！除数不能为0"));
                    }
                    global.MouseWidth = 300;
                    global.MouseHeight = global.systemParameter.SawThickness * MainWindow.mainWindow.CameraBorder.Height / (global.systemParameter.ResolutionY * global.CameraView_Height);
                }
                else
                {
                    double MouseWidth = ResolutionX * global.CameraView_Width;
                    double MouseHeight = ResolutionY * global.CameraView_Height;
                    if (MouseWidth == 0 || MouseHeight == 0)
                    {
                        throw new ArgumentException(Lang.T("相机视野参数错误！除数为0"));
                    }
                    global.MouseWidth = global.leftParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Width / (ResolutionX * global.CameraView_Width);
                    global.MouseHeight = global.leftParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Height / (ResolutionY * global.CameraView_Height);
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter && global.CurrPlat.PlatName == 2)
                    {
                        global.MouseWidth = global.rightParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Width / (ResolutionX * global.CameraView_Width);
                        global.MouseHeight = global.rightParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Height / (ResolutionY * global.CameraView_Height);
                    }

                }
                //Bitmap bitmap = new Bitmap(Math.Max(1, (int)Math.Round(global.MouseWidth)), Math.Max(1, (int)Math.Round(global.MouseHeight)), System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                //SetCursor(bitmap);
                using (Bitmap bitmap = new Bitmap(Math.Max(1, (int)Math.Round(global.MouseWidth)), Math.Max(1, (int)Math.Round(global.MouseHeight)), System.Drawing.Imaging.PixelFormat.Format32bppArgb))
                 {
                   SetCursor(bitmap);
                  }
                img.Width = canvas.Width;
                img.Height = canvas.Height;
                Canvas.SetLeft(img, 0);
                Canvas.SetTop(img, 0);
                //Line lineV = new Line();
                Thickness thickness = new Thickness(0, 0, 0, 0);
                lineV.Margin = thickness;
                lineV.Visibility = System.Windows.Visibility.Visible;
                lineV.StrokeThickness = 1;
                lineV.Stroke = System.Windows.Media.Brushes.Yellow;
                lineV.X1 = canvas.Width / 2;
                lineV.X2 = canvas.Width / 2;
                lineV.Y1 = 0;
                lineV.Y2 = canvas.Height;
                Canvas.SetZIndex(lineV, 2);

                //Line lineH = new Line();
                lineH.Margin = thickness;
                lineH.Visibility = System.Windows.Visibility.Visible;
                lineH.StrokeThickness = 1;
                lineH.Stroke = System.Windows.Media.Brushes.Yellow;
                lineH.X1 = 0;
                lineH.X2 = canvas.Width;
                lineH.Y1 = canvas.Height / 2;
                lineH.Y2 = canvas.Height / 2;
                Canvas.SetZIndex(lineH, 3);

                thickness = new Thickness(0, 0, 0, 0);
                lineV1.Margin = thickness;
                lineV1.Visibility = System.Windows.Visibility.Hidden;
                lineV1.StrokeThickness = 1;
                lineV1.Stroke = System.Windows.Media.Brushes.Red;
                lineV1.X1 = canvas.Width / 2 - global.MouseWidth / 2;
                lineV1.X2 = canvas.Width / 2 - global.MouseWidth / 2;
                lineV1.Y1 = 0;
                lineV1.Y2 = canvas.Height;
                Canvas.SetZIndex(lineV1, 18);

                thickness = new Thickness(0, 0, 0, 0);
                lineV2.Margin = thickness;
                lineV2.Visibility = System.Windows.Visibility.Hidden;
                lineV2.StrokeThickness = 1;
                lineV2.Stroke = System.Windows.Media.Brushes.Red;
                lineV2.X1 = canvas.Width / 2 + global.MouseWidth / 2;
                lineV2.X2 = canvas.Width / 2 + global.MouseWidth / 2;
                lineV2.Y1 = 0;
                lineV2.Y2 = canvas.Height;
                Canvas.SetZIndex(lineV2, 19);

                thickness = new Thickness(0, 0, 0, 0);
                lineH1.Margin = thickness;
                lineH1.Visibility = System.Windows.Visibility.Hidden;
                lineH1.StrokeThickness = 1;
                lineH1.Stroke = System.Windows.Media.Brushes.Red;
                lineH1.X1 = 0;
                lineH1.X2 = canvas.Width;
                lineH1.Y1 = canvas.Height / 2 - global.MouseHeight / 2;
                lineH1.Y2 = canvas.Height / 2 - global.MouseHeight / 2;
                Canvas.SetZIndex(lineH1, 20);

                thickness = new Thickness(0, 0, 0, 0);
                lineH2.Margin = thickness;
                lineH2.Visibility = System.Windows.Visibility.Hidden;
                lineH2.StrokeThickness = 1;
                lineH2.Stroke = System.Windows.Media.Brushes.Red;
                lineH2.X1 = 0;
                lineH2.X2 = canvas.Width;
                lineH2.Y1 = canvas.Height / 2 + global.MouseHeight / 2;
                lineH2.Y2 = canvas.Height / 2 + global.MouseHeight / 2;
                Canvas.SetZIndex(lineH2, 21);

                lineD.Margin = thickness;
                lineD.Visibility = System.Windows.Visibility.Visible;
                lineD.StrokeThickness = 1;
                lineD.Stroke = System.Windows.Media.Brushes.Yellow;
                lineD.X1 = 0;
                lineD.X2 = 0;
                lineD.Y1 = 0;
                lineD.Y2 = 0;
                Canvas.SetZIndex(lineD, 4);
                //20260525
                lineA.Margin = thickness;
                lineA.Visibility = System.Windows.Visibility.Visible;
                lineA.StrokeThickness = 1;
                lineA.Stroke = System.Windows.Media.Brushes.Green;
                lineA.StrokeDashArray = new DoubleCollection() { 4, 2 };
                lineA.X1 = 0;
                lineA.X2 = 0;
                lineA.Y1 = 0;
                lineA.Y2 = 0;
                Canvas.SetZIndex(lineA, 18);
                //20260525
                lineB.Margin = thickness;
                lineB.Visibility = System.Windows.Visibility.Visible;
                lineB.StrokeThickness = 1;
                lineB.Stroke = System.Windows.Media.Brushes.Green;
                lineB.X1 = 0;
                lineB.X2 = 0;
                lineB.Y1 = 0;
                lineB.Y2 = 0;
                lineB.StrokeDashArray = new DoubleCollection() { 4, 2 };
                Canvas.SetZIndex(lineB, 18);
              
                lineEdge.Margin = thickness;
                lineEdge.Visibility = System.Windows.Visibility.Visible;
                lineEdge.StrokeThickness = 2;
                lineEdge.Stroke = System.Windows.Media.Brushes.Blue;
                lineEdge.StrokeDashArray = new DoubleCollection() { 4, 2 };
                lineEdge.X1 = 0;
                lineEdge.X2 = 0;
                lineEdge.Y1 = 0;
                lineEdge.Y2 = 0;
                Canvas.SetZIndex(lineEdge, 17);





                Canvas.SetZIndex(rect1, 5);
                Canvas.SetZIndex(rect, 6);
                Canvas.SetZIndex(rect2, 16);
                Canvas.SetZIndex(ellipse, 17);
                Canvas.SetZIndex(Bt_TopAdd, 7);
                Canvas.SetZIndex(Bt_TopReduce, 8);
                Canvas.SetZIndex(Bt_ButtonAdd, 9);
                Canvas.SetZIndex(Bt_ButtonReduce, 10);
                Canvas.SetZIndex(Bt_LeftAdd, 11);
                Canvas.SetZIndex(Bt_LeftReduce, 12);
                Canvas.SetZIndex(Bt_RightAdd, 13);
                Canvas.SetZIndex(Bt_RightReduce, 14);
                Canvas.SetZIndex(curRect, 15);
                //Canvas.SetZIndex(Rb_CameraOne, 18);
                //Canvas.SetZIndex(Rb_CameraTwo, 19);
                Canvas.SetZIndex(Tb_Cursor, 20);
                Canvas.SetZIndex(ellipse1, 21);
                rect2.Width = global.MouseWidth;
                rect2.Height = global.MouseHeight * 2;

                ellipse.Width = global.MouseWidth;
                ellipse.Height = global.MouseHeight;
                ellipse1.Width = rect.Width;
                ellipse1.Height = rect.Height;
                Canvas.SetLeft(rect2, canvas.Width / 2 - rect2.Width / 2);
                Canvas.SetTop(rect2, canvas.Height / 2 - rect2.Height / 2);
                Canvas.SetLeft(ellipse, canvas.Width / 2 - ellipse.Width / 2);
                Canvas.SetTop(ellipse, canvas.Height / 2 - ellipse.Height / 2);
                Canvas.SetLeft(ellipse1, canvas.Width / 2 - ellipse1.Width / 2);
                Canvas.SetTop(ellipse1, canvas.Height / 2 - ellipse1.Height / 2);
                canvas.Children.Add(lineV);
                canvas.Children.Add(lineH);
                canvas.Children.Add(lineD);
                canvas.Children.Add(lineV1);
                canvas.Children.Add(lineV2);
                canvas.Children.Add(lineH1);
                canvas.Children.Add(lineH2);
                canvas.Children.Add(lineEdge);
                canvas.Children.Add(lineA);
                canvas.Children.Add(lineB);
                lineD.Visibility = Visibility.Hidden;

                //Canvas.SetLeft(Rb_CameraOne, 10);
                //Canvas.SetTop(Rb_CameraOne, 30);
                Tb_Cursor.Visibility = Visibility.Hidden;

                //Canvas.SetLeft(Rb_CameraOne, 10);
                //Canvas.SetTop(Rb_CameraOne, 10);
                //Rb_CameraOne.Visibility = Visibility.Hidden;

                //Canvas.SetLeft(Rb_CameraTwo, 50);
                //Canvas.SetTop(Rb_CameraTwo, 10);
                //Rb_CameraTwo.Visibility = Visibility.Hidden;

                Canvas.SetLeft(Bt_TopAdd, canvas.Width / 2 - Bt_TopAdd.Width / 2);
                Canvas.SetTop(Bt_TopAdd, 0);
                Bt_TopAdd.Visibility = Visibility.Visible;

                Canvas.SetLeft(Bt_TopReduce, canvas.Width / 2 - Bt_TopReduce.Width / 2);
                Canvas.SetTop(Bt_TopReduce, Bt_TopAdd.Height);
                Bt_TopReduce.Visibility = Visibility.Visible;

                Canvas.SetLeft(Bt_ButtonAdd, canvas.Width / 2 - Bt_TopAdd.Width / 2);
                Canvas.SetTop(Bt_ButtonAdd, canvas.Height - Bt_ButtonAdd.Height);
                Bt_ButtonAdd.Visibility = Visibility.Visible;

                Canvas.SetLeft(Bt_ButtonReduce, canvas.Width / 2 - Bt_TopReduce.Width / 2);
                Canvas.SetTop(Bt_ButtonReduce, canvas.Height - Bt_ButtonAdd.Height - Bt_ButtonReduce.Height);
                Bt_ButtonReduce.Visibility = Visibility.Visible;

                Canvas.SetLeft(Bt_LeftAdd, 0);
                Canvas.SetTop(Bt_LeftAdd, canvas.Height / 2 - Bt_LeftAdd.Height / 2);
                Bt_LeftAdd.Visibility = Visibility.Visible;

                Canvas.SetLeft(Bt_LeftReduce, Bt_LeftReduce.Width);
                Canvas.SetTop(Bt_LeftReduce, canvas.Height / 2 - Bt_LeftReduce.Height / 2);
                Bt_LeftReduce.Visibility = Visibility.Visible;

                Canvas.SetLeft(Bt_RightAdd, canvas.Width - Bt_RightAdd.Width);
                Canvas.SetTop(Bt_RightAdd, canvas.Height / 2 - Bt_RightAdd.Height / 2);
                Bt_RightAdd.Visibility = Visibility.Visible;

                Canvas.SetLeft(Bt_RightReduce, canvas.Width - Bt_RightAdd.Width - Bt_RightReduce.Width);
                Canvas.SetTop(Bt_RightReduce, canvas.Height / 2 - Bt_RightReduce.Height / 2);
                Bt_RightReduce.Visibility = Visibility.Visible;

                rect1.Visibility = Visibility.Hidden;
                ellipse1.Visibility = Visibility.Hidden;
                Slider_ExposureTime.Value = camera.ExposureTime;
                camera.SaturationEnable = true;
                Slider_Saturation.Value = camera.Saturation;
                //MainWindow.cameraMVS.ContrastRotioEnable = true;
                //Slider_ContrastRotio.Value = MainWindow.cameraMVS.ContrastRotio;
                camera.GammaEnable = true;
                uint value = 0;
                int err = 0;
                camera.GetContrastRotio(ref value, ref err);
                Slider_ContrastRotio.Value = value;
                orgExposureTime = camera.ExposureTime;
                orgSaturation = camera.Saturation;
                orgGamma = camera.Gamma;

                if (global.systemParameter.spindlesType == SpindlesType.Saw)
                {
                    ellipse.Visibility = Visibility.Hidden;
                }
                if (global.systemParameter.iAxisR != -1)
                {
                    Btn_RLeft.Visibility = Visibility.Visible;
                    Btn_RRight.Visibility = Visibility.Visible;
                }
                else
                {
                    Btn_RLeft.Visibility = Visibility.Hidden;
                    Btn_RRight.Visibility = Visibility.Hidden;
                }

                Tb_ExposureTime.Text = Slider_ExposureTime.Value.ToString("f0");
                Common.Common.CloseAllLed();
                #endregion
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
            }
        }

        /// <summary>
        /// 切换相机设置
        /// </summary>
        public void CameraChange(int platName)
        {
            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter && platName == 2)
            {
                camera = global.cameraTwo;
                ResolutionX = global.systemParameter.ResolutionX2;
                ResolutionY = global.systemParameter.ResolutionY2;
            }
            else
            {
                camera = global.cameraOne;
                ResolutionX = global.systemParameter.ResolutionX;
                ResolutionY = global.systemParameter.ResolutionY;
            }
            Common.Common.EnvironmentLights(platName, true);
            uint value = 0;
            int err = 0;
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                UpdateCutterOverlay(platName);

                Slider_ExposureTime.Value = camera.ExposureTime;
                camera.SaturationEnable = true;
                Slider_Saturation.Value = camera.Saturation;
                camera.GammaEnable = true;

                camera.GetContrastRotio(ref value, ref err);
                Slider_ContrastRotio.Value = value;
                orgExposureTime = camera.ExposureTime;
                orgSaturation = camera.Saturation;
                orgGamma = camera.Gamma;
                if (global.currentPage == CurrentPage.ProgramPage)
                {
                    if (EnableCursor)
                    {
                        Tb_Cursor.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        Tb_Cursor.Visibility = Visibility.Hidden;
                    }
                }
                else
                {
                    Tb_Cursor.Visibility = Visibility.Hidden;
                }
            }));
        }
        #region canvas界面操作鼠标操作方法方法组

        System.Windows.Point targetPoint;
        System.Windows.Point startPoint;
        //选中控件
        UIElement targetElement;
        System.Windows.Shapes.Rectangle rectangle = null;
        int TEP = -1;
        int sdirX = 1;
        int sdirY = 1;

        public RECT rectmouse;
        [DllImport("user32.dll")]
        public static extern bool ClipCursor(IntPtr lpRect);
        [System.Runtime.InteropServices.DllImport("User32.dll")]
        public static extern bool ClipCursor(ref RECT lpRect);

        public void SetCursor(Bitmap cursor)
        {

            if (global.systemParameter.spindlesType == SpindlesType.Saw)
            {
                Bitmap myNewCursor = new Bitmap(100, 100);
                Graphics g = Graphics.FromImage(myNewCursor);
                g.Clear(System.Drawing.Color.FromArgb(0, 0, 0, 0));
                g.DrawLine(new System.Drawing.Pen(System.Drawing.Brushes.Yellow), new PointF(10, 50), new PointF(90, 50));
                g.DrawLine(new System.Drawing.Pen(System.Drawing.Brushes.Yellow), new PointF(50, 10), new PointF(50, 90));
                canvas.Cursor = BitmapCursor.CreateBmpCursor(myNewCursor);

                g.Dispose();
                myNewCursor.Dispose();

            }
            else
            {
                Bitmap myNewCursor = new Bitmap(cursor.Width, cursor.Height);
                Graphics g = Graphics.FromImage(myNewCursor);
                g.Clear(System.Drawing.Color.FromArgb(0, 0, 0, 0));
                g.DrawLine(new System.Drawing.Pen(System.Drawing.Brushes.Yellow), new PointF(0 + cursor.Width / 10, cursor.Height / 2), new PointF(cursor.Width - cursor.Width / 10, cursor.Height / 2));
                g.DrawLine(new System.Drawing.Pen(System.Drawing.Brushes.Yellow), new PointF(cursor.Width / 2, 0 + cursor.Height / 10), new PointF(cursor.Width / 2, cursor.Height - cursor.Height / 10));
                g.DrawEllipse(new System.Drawing.Pen(System.Drawing.Brushes.Yellow), new RectangleF(0, 0, cursor.Width - 1, cursor.Height - 1));
                canvas.Cursor = BitmapCursor.CreateBmpCursor(myNewCursor);

                g.Dispose();
                myNewCursor.Dispose();

            }


            if (global.systemParameter.spindlesType == SpindlesType.Saw)
            {
                ellipse.Visibility = Visibility.Hidden;
                rect1.Visibility = Visibility.Hidden;
            }
        }

        public void SetCursor(bool saw, bool anagle = false)
        {
            this.Dispatcher.Invoke(new Action(() =>
            {
                if (saw)
                {
                    int MouseWidth = 100;
                    int MouseHeight = 100;
                    if (!anagle)
                    {
                        //0°
                        MouseWidth = (int)(8 * canvas.Width / (global.systemParameter.ResolutionX * global.CameraView_Width));
                        MouseHeight = (int)(global.systemParameter.SawThickness * MainWindow.mainWindow.CameraBorder.Height / (global.systemParameter.ResolutionY * global.CameraView_Height));

                    }
                    else
                    {
                        //90°
                        MouseWidth = (int)(global.systemParameter.SawThickness * MainWindow.mainWindow.CameraBorder.Width / (global.systemParameter.ResolutionX * global.CameraView_Width));
                        MouseHeight = (int)(8 * canvas.Height / (global.systemParameter.ResolutionY * global.CameraView_Height));
                    }
                    Bitmap myNewCursor = new Bitmap(100, 100);
                    Graphics g = Graphics.FromImage(myNewCursor);
                    g.Clear(System.Drawing.Color.FromArgb(0, 0, 0, 0));
                    g.DrawLine(new System.Drawing.Pen(System.Drawing.Brushes.Yellow), new PointF(10, 50), new PointF(90, 50));
                    g.DrawLine(new System.Drawing.Pen(System.Drawing.Brushes.Yellow), new PointF(50, 10), new PointF(50, 90));
                    canvas.Cursor = BitmapCursor.CreateBmpCursor(myNewCursor);

                    g.Dispose();
                    myNewCursor.Dispose();
                    ellipse.Visibility = Visibility.Hidden;
                    rect1.Visibility = Visibility.Hidden;
                    rect2.Width = MouseWidth;
                    rect2.Height = MouseHeight;
                    Canvas.SetLeft(rect2, canvas.Width / 2 - rect2.Width / 2);
                    Canvas.SetTop(rect2, canvas.Height / 2 - rect2.Height / 2);
                }
                else
                {
                    Bitmap myNewCursor = new Bitmap((int)global.MouseWidth, (int)global.MouseHeight);
                    Graphics g = Graphics.FromImage(myNewCursor);
                    g.Clear(System.Drawing.Color.FromArgb(0, 0, 0, 0));
                    g.DrawLine(new System.Drawing.Pen(System.Drawing.Brushes.Yellow), new PointF(0 + (int)global.MouseWidth / 10, (int)global.MouseHeight / 2), new PointF((int)global.MouseWidth - (int)global.MouseWidth / 10, (int)global.MouseHeight / 2));
                    g.DrawLine(new System.Drawing.Pen(System.Drawing.Brushes.Yellow), new PointF((int)global.MouseWidth / 2, 0 + (int)global.MouseHeight / 10), new PointF((int)global.MouseWidth / 2, (int)global.MouseHeight - (int)global.MouseHeight / 10));
                    g.DrawEllipse(new System.Drawing.Pen(System.Drawing.Brushes.Yellow), new RectangleF(0, 0, (int)global.MouseWidth - 1, (int)global.MouseHeight - 1));
                    canvas.Cursor = BitmapCursor.CreateBmpCursor(myNewCursor);

                    g.Dispose();
                    myNewCursor.Dispose();
                    rect2.Width = global.MouseWidth;
                    rect2.Height = global.MouseHeight;
                    Canvas.SetLeft(rect2, canvas.Width / 2 - rect2.Width / 2);
                    Canvas.SetTop(rect2, canvas.Height / 2 - rect2.Height / 2);
                    ellipse.Visibility = Visibility.Visible;
                    rect1.Visibility = Visibility.Visible;


                }
            }));
        }

        public void SetCursor(int showEllipse)
        {
            this.Dispatcher.Invoke(new Action(() =>
            {
                int bmpW = Math.Max(1, (int)Math.Round(global.MouseWidth));
                int bmpH = Math.Max(1, (int)Math.Round(global.MouseHeight));
                Bitmap myNewCursor = new Bitmap(bmpW, bmpH);
                Graphics g = Graphics.FromImage(myNewCursor);
                g.Clear(System.Drawing.Color.FromArgb(0, 0, 0, 0));
                g.DrawLine(new System.Drawing.Pen(System.Drawing.Brushes.Yellow), new PointF(0 + bmpW / 10, bmpH / 2), new PointF(bmpW - bmpW / 10, bmpH / 2));
                g.DrawLine(new System.Drawing.Pen(System.Drawing.Brushes.Yellow), new PointF(bmpW / 2, 0 + bmpH / 10), new PointF(bmpW / 2, bmpH - bmpH / 10));
                g.DrawEllipse(new System.Drawing.Pen(System.Drawing.Brushes.Yellow), new RectangleF(0, 0, Math.Max(1, bmpW - 1), Math.Max(1, bmpH - 1)));
                canvas.Cursor = BitmapCursor.CreateBmpCursor(myNewCursor);

                g.Dispose();
                myNewCursor.Dispose();
               
                if (showEllipse == 1)
                {
                    rect2.Width = global.MouseWidth;
                    rect2.Height = global.MouseHeight;
                    Canvas.SetLeft(rect2, canvas.Width / 2 - rect2.Width / 2);
                    Canvas.SetTop(rect2, canvas.Height / 2 - rect2.Height / 2);
                    ellipse.Width = global.MouseWidth;
                    ellipse.Height = global.MouseHeight;
                    Canvas.SetLeft(ellipse, canvas.Width / 2 - ellipse.Width / 2);
                    Canvas.SetTop(ellipse, canvas.Height / 2 - ellipse.Height / 2);
                    //ellipse.Visibility = Visibility.Visible;
                    //rect1.Visibility = Visibility.Visible;
                }
                
            }));
        }

        public void LimitMouse(int left, int top, int right, int bottom)//限定鼠标在一个指定的区域内
        {
            rectmouse = new RECT(left, top, right, bottom);
            ClipCursor(ref rectmouse);
        }
        public void LimitMouse()//取消限定鼠标在一个指定的区域内
        {
            ClipCursor(IntPtr.Zero);
        }

        #region 八个方向

        /// <summary>
        /// 检查矩形是否可以向指定方向缩小（边到中心距离不能小于10）
        /// </summary>
        /// <param name="shape">要操作的矩形</param>
        /// <param name="direction">方向：Top/Bottom/Left/Right</param>
        /// <returns>true=可以缩小，false=禁止</returns>
        private bool CanReduceToCenter(Shape shape, string direction)
        {
            if (shape == null)
                return true;

            // 画布中心
            double canvasCx = canvas.Width / 2;
            double canvasCy = canvas.Height / 2;

            double left= Canvas.GetLeft(shape);
            double top = Canvas.GetTop(shape);
            double right = left + shape.Width;
            double button = top + shape.Height;

            double dis = 0;

            // ========== 判断矩形四条边到中心距离,距离小于10 禁止缩小 ==========
            switch (direction)
            {
                case "Top":
                    dis = Math.Abs(top - canvasCy);
                    break;
                case "Button":
                    dis = Math.Abs(button - canvasCy);
                    break;
                case "Left":
                    dis = Math.Abs(left - canvasCx);
                    break;
                case "Right":
                    dis = Math.Abs(right - canvasCx);
                    break;
                default:
                    break;
            }

            return dis < 10;
        }

        /// <summary>
        /// 增大专用：判断当前方向放大后是否超出画布边缘10像素安全距离
        /// </summary>
        private bool IsForbidAddByDir(Shape shape, string direction)
        {
            if (shape == null) return true;

            // 边缘安全距离 10
            const int safeMargin = 10;
            double canvasW = canvas.Width;
            double canvasH = canvas.Height;

            double left = Canvas.GetLeft(shape);
            double top = Canvas.GetTop(shape);
            double right = left + shape.Width;
            double button = top + shape.Height;

            switch (direction)
            {
                // 向上增大：顶部不能小于边缘10
                case "Top":
                    return top - 2 <= safeMargin;
                // 向下增大：底部不能大于画布高-10
                case "Button":
                    return button + 2 >= canvasH - safeMargin;
                // 向左增大：左边不能小于边缘10
                case "Left":
                    return left - 2 <= safeMargin;
                // 向右增大：右边不能大于画布宽-10
                case "Right":
                    return right + 2 >= canvasW - safeMargin;
            }
            return false;
        }

        private void Bt_TopAdd_Click(object sender, RoutedEventArgs e)
        {
            //Tb_Similarity.Focusable = false;
            Bt_TopAdd.Focusable = false;

            if (IsForbidAddByDir(rect1, "Top")) return;

            //rect.Height += 2;
            SetRectValue(rect, 0, 2, 10, 10, 0, 0);
            startPoint = rect.TransformToAncestor(canvas).Transform(new System.Windows.Point(0, 0));
            Canvas.SetTop(rect, startPoint.Y - 2);
            //rect1.Height += 2;
            SetRectValue(rect1, 0, 2, 10, 10, 0, 0);
            startPoint = rect1.TransformToAncestor(canvas).Transform(new System.Windows.Point(0, 0));
            Canvas.SetTop(rect1, startPoint.Y - 2);
            //ellipse1.Height += 2;
            SetRectValue(ellipse1, 0, 2, 10, 10, 0, 0);
            startPoint = ellipse1.TransformToAncestor(canvas).Transform(new System.Windows.Point(0, 0));
            Canvas.SetTop(ellipse1, startPoint.Y - 2);
        }

        private void Bt_TopReduce_Click(object sender, RoutedEventArgs e)
        {
            //Tb_Similarity.Focusable = false;
            Bt_TopReduce.Focusable = false;

            if (CanReduceToCenter(rect, "Top")) return;
            //rect.Height += -2;
            SetRectValue(rect, 0, -2, 10, 10, 0, 0);
            startPoint = rect.TransformToAncestor(canvas).Transform(new System.Windows.Point(0, 0));
            Canvas.SetTop(rect, startPoint.Y + 2);
            //rect1.Height += -2;
            SetRectValue(rect1, 0, -2, 10, 10, 0, 0);
            startPoint = rect1.TransformToAncestor(canvas).Transform(new System.Windows.Point(0, 0));
            Canvas.SetTop(rect1, startPoint.Y + 2);

            //ellipse1.Height += -2;
            SetRectValue(ellipse1, 0, -2, 10, 10, 0, 0);
            startPoint = ellipse1.TransformToAncestor(canvas).Transform(new System.Windows.Point(0, 0));
            Canvas.SetTop(ellipse1, startPoint.Y + 2);

        }

        private void Bt_ButtonReduce_Click(object sender, RoutedEventArgs e)
        {
            //Tb_Similarity.Focusable = false;
            Bt_ButtonReduce.Focusable = false;
            if (CanReduceToCenter(rect, "Button")) return;
            //rect.Height += -2;
            SetRectValue(rect, 0, -2, 10, 10, 0, 0);
            //rect1.Height += -2;
            SetRectValue(rect1, 0, -2, 10, 10, 0, 0);
            //ellipse1.Height += -2;
            SetRectValue(ellipse1, 0, -2, 10, 10, 0, 0);
        }

        private void Bt_ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            //Tb_Similarity.Focusable = false;
            Bt_ButtonAdd.Focusable = false;

            if (IsForbidAddByDir(rect1, "Button")) return;
            //rect.Height += 2;
            SetRectValue(rect, 0, 2, 10, 10, 0, 0);
            //rect1.Height += 2;
            SetRectValue(rect1, 0, 2, 10, 10, 0, 0);
            //ellipse1.Height += 2;
            SetRectValue(ellipse1, 0, 2, 10, 10, 0, 0);
        }

        private void Bt_LeftReduce_Click(object sender, RoutedEventArgs e)
        {
            //Tb_Similarity.Focusable = false;
            Bt_LeftReduce.Focusable = false;
            if (CanReduceToCenter(rect, "Left")) return;
            //rect.Width += -2;
            SetRectValue(rect, -2, 0, 10, 10, 0, 0);
            startPoint = rect.TransformToAncestor(canvas).Transform(new System.Windows.Point(0, 0));
            Canvas.SetLeft(rect, startPoint.X + 2);
            //rect1.Width += -2;
            SetRectValue(rect1, -2, 0, 10, 10, 0, 0);
            startPoint = rect1.TransformToAncestor(canvas).Transform(new System.Windows.Point(0, 0));
            Canvas.SetLeft(rect1, startPoint.X + 2);
            //ellipse1.Width += -2;
            SetRectValue(ellipse1, -2, 0, 10, 10, 0, 0);
            startPoint = ellipse1.TransformToAncestor(canvas).Transform(new System.Windows.Point(0, 0));
            Canvas.SetLeft(ellipse1, startPoint.X + 2);
        }

        private void Bt_LeftAdd_Click(object sender, RoutedEventArgs e)
        {
            //Tb_Similarity.Focusable = false;
            Bt_LeftAdd.Focusable = false;

            if (IsForbidAddByDir(rect1, "Left")) return;
            //rect.Width += 2;
            SetRectValue(rect, 2, 0, 10, 10, 0, 0);
            startPoint = rect.TransformToAncestor(canvas).Transform(new System.Windows.Point(0, 0));
            Canvas.SetLeft(rect, startPoint.X - 2);
            //rect1.Width += 2;
            SetRectValue(rect1, 2, 0, 10, 10, 0, 0);
            startPoint = rect1.TransformToAncestor(canvas).Transform(new System.Windows.Point(0, 0));
            Canvas.SetLeft(rect1, startPoint.X - 2);

            //ellipse1.Width += 2;
            SetRectValue(ellipse1, 2, 0, 10, 10, 0, 0);
            startPoint = ellipse1.TransformToAncestor(canvas).Transform(new System.Windows.Point(0, 0));
            Canvas.SetLeft(ellipse1, startPoint.X - 2);
        }

        private void Bt_RightAdd_Click(object sender, RoutedEventArgs e)
        {
            //Tb_Similarity.Focusable = false;
            Bt_RightAdd.Focusable = false;

            if (IsForbidAddByDir(rect1, "Right")) return;
            //rect.Width += 2;
            SetRectValue(rect, 2, 0, 10, 10, 0, 0);
            // rect1.Width += 2;
            SetRectValue(rect1, 2, 0, 10, 10, 0, 0);
            //ellipse1.Width += 2;
            SetRectValue(ellipse1, 2, 0, 10, 10, 0, 0);
        }

        private void Bt_RightReduce_Click(object sender, RoutedEventArgs e)
        {
            //Tb_Similarity.Focusable = false;
            Bt_RightReduce.Focusable = false;
            if (CanReduceToCenter(rect, "Right")) return;
            ///rect.Width += -2;
            SetRectValue(rect, -2, 0, 10, 10, 0, 0);
            //rect1.Width += -2;
            SetRectValue(rect1, -2, 0, 10, 10, 0, 0);
            //ellipse1.Width += -2;
            SetRectValue(ellipse1, -2, 0, 10, 10, 0, 0);
        }
        #endregion

        private void canvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            //if (global.isKeyPressing)
            //{
            //    return;
            //}
            //global.isMouseMoving = true;
            global.CameraCanvasClick = true;
          
            var element = (FrameworkElement)sender;

            // 捕获鼠标，保证 MouseUp / MouseLeave 一定能收到
            Mouse.Capture(element);

            if (e.RightButton == MouseButtonState.Pressed && e.ClickCount == 1)
            {
                CameraPopup.VerticalOffset = -canvas.Height;
                CameraPopup.HorizontalOffset = canvas.Width;
                CameraPopupGrid.Width = canvas.Width * 1.2 / 2;
                CameraPopupGrid.Height = canvas.Height * 0.9;
                CameraPopup.IsOpen = true;
                Slider_ExposureTime.Value = camera.ExposureTime;
                Tb_ExposureTime.Text = Slider_ExposureTime.Value.ToString("f0");
            }
            else if (e.ChangedButton == MouseButton.Left && e.ClickCount == 2)
            {
                // 取消第一击留下的单击定时器，并置空 Tag，
                // 让第一击 Elapsed 回调里的 ReferenceEquals 判断失败，避免再走单击移动
                var timer = element.Tag as System.Timers.Timer;
                if (timer != null)
                {
                    try { timer.Stop(); timer.Dispose(); } catch { }
                }
                element.Tag = null;

                // 更新基准点：双击位移以当前双击位置为基准
                startPoint = e.GetPosition(canvas);
                targetPoint = startPoint;

                UIElement_DoubleClick(sender, e);
            }
            else if (e.ChangedButton == MouseButton.Left && e.ClickCount == 1)
            {
                var timer = new System.Timers.Timer(200);
                timer.AutoReset = false;
                timer.Elapsed += new ElapsedEventHandler((o, ex) => element.Dispatcher.Invoke(new Action(() =>
                {
                    if (!ReferenceEquals(element.Tag, timer)) return;
                    if (!global.CameraCanvasClick) return;
                    if (Mouse.LeftButton != MouseButtonState.Pressed) return;

                    timer.Stop();
                    timer.Dispose();
                    element.Tag = null;
                    UIElement_Click(element, e);
                })));
                timer.Start();
                element.Tag = timer;
            }
            //global.isMouseMoving = false;
        }

        private void canvas_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
        {
            //if (global.isKeyPressing)
            //{
            //    return;
            //}
            // 只有当“TEP 正在驱动拖拽”而左键已经松开时，才停止。
            // 双击（TEP 保持 -1）的移动不会被这里干扰。
            if (TEP != -1 && e.LeftButton != MouseButtonState.Pressed)
            {
                TEP = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    global.motion.Stop(global.CurrCut.AxisX, ref MoErr, 2);
                    global.motion.Stop(global.CurrPlat.DevParameter.AxisIndex, ref MoErr, 2);
                }
                return;
            }
            

            try
            {
                //if (e.LeftButton == MouseButtonState.Pressed)
                //{
                //    global.isMouseMoving = true;
                //}

                double width = 0;
                double height = 0;
                double value = 0;
                if (rectangle != null)
                {
                    width = rectangle.Width;
                    height = rectangle.Height;
                }
                switch (TEP)
                {
                    case 1://右  仅宽度
                        var pCanvas = e.GetPosition(canvas);
                        if ((width += pCanvas.X - startPoint.X) < 10)
                        {
                            return;
                        }
                        value = ClampHelper(pCanvas.X - startPoint.X, -5, 5);
                        if (value > 0)
                        {
                            if ((rectangle.Width + value) >= rect1.Width - 60)
                            {
                                rect1.Width = rectangle.Width + value + 60;
                            }
                        }
                        else
                        {
                            if (global.CurrPlat.PlatName == 1 && rect1.Width > global.leftParameter.RestrictedArea)
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.leftParameter.RestrictedArea);
                            }
                            else if(global.CurrPlat.PlatName == 2 && rect1.Width > global.rightParameter.RestrictedArea)
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Width += pCanvas.X - startPoint.X;
                        rect1.Width += pCanvas.X - startPoint.X;
                        ellipse1.Width += pCanvas.X - startPoint.X;
                        startPoint = pCanvas;
                        break;

                    case 2:// 下  仅高度
                        pCanvas = e.GetPosition(canvas);
                        if ((height += pCanvas.Y - startPoint.Y) < 10)
                        {
                            return;
                        }
                        value = ClampHelper(pCanvas.Y - startPoint.Y, -5, 5);
                        if (value > 0)
                        {
                            if ((rectangle.Height + value) >= rect1.Height - 60)
                            {
                                rect1.Height = rectangle.Height + value + 60;
                            }
                        }
                        else
                        {
                            if (global.CurrPlat.PlatName == 1 && rect1.Height > global.leftParameter.RestrictedArea)
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.leftParameter.RestrictedArea);
                            }
                            else if (global.CurrPlat.PlatName == 2 && rect1.Height > global.rightParameter.RestrictedArea)
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Height += pCanvas.Y - startPoint.Y;
                        rect1.Height += pCanvas.Y - startPoint.Y;
                        ellipse1.Height += pCanvas.Y - startPoint.Y;
                        startPoint = pCanvas;
                        break;

                    case 3://左 仅宽度
                        pCanvas = e.GetPosition(canvas);
                        if ((width += startPoint.X - pCanvas.X) < 10)
                        {
                            return;
                        }
                        value = ClampHelper(startPoint.X - pCanvas.X, -5, 5);
                        if (value > 0)
                        {
                            if ((rectangle.Width + value) >= rect1.Width - 60)
                            {
                                rect1.Width = rectangle.Width + value + 60;
                            }
                        }
                        else
                        {
                            if (global.CurrPlat.PlatName == 1 && rect1.Width > global.leftParameter.RestrictedArea)
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.leftParameter.RestrictedArea);
                            }
                            else if (global.CurrPlat.PlatName == 2 && rect1.Width > global.rightParameter.RestrictedArea)
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Width += startPoint.X - pCanvas.X;
                        Canvas.SetLeft(rectangle, pCanvas.X - targetPoint.X);
                        rect1.Width += startPoint.X - pCanvas.X;
                        Canvas.SetLeft(rect1, pCanvas.X - targetPoint.X - (rect1.Width - rectangle.Width) / 2);
                        ellipse1.Width += startPoint.X - pCanvas.X;
                        Canvas.SetLeft(ellipse1, pCanvas.X - targetPoint.X);
                        startPoint = pCanvas;
                        break;

                    case 4://上 仅高度
                        pCanvas = e.GetPosition(canvas);
                        if ((height += startPoint.Y - pCanvas.Y) < 10)
                        {
                            return;
                        }
                        value = ClampHelper(startPoint.Y - pCanvas.Y, -5, 5);
                        if (value > 0)
                        {
                            if ((rectangle.Height + value) >= rect1.Height - 60)
                            {
                                rect1.Height = rectangle.Height + value + 60;
                            }
                        }
                        else
                        {
                            if (global.CurrPlat.PlatName == 1 && rect1.Height > global.leftParameter.RestrictedArea)
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.leftParameter.RestrictedArea);
                            }
                            else if (global.CurrPlat.PlatName == 2 && rect1.Height > global.rightParameter.RestrictedArea)
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Height += startPoint.Y - pCanvas.Y;
                        Canvas.SetTop(rectangle, pCanvas.Y - targetPoint.Y);
                        rect1.Height += startPoint.Y - pCanvas.Y;
                        Canvas.SetTop(rect1, pCanvas.Y - targetPoint.Y - (rect1.Height - rectangle.Height) / 2);
                        ellipse1.Height += startPoint.Y - pCanvas.Y;
                        Canvas.SetTop(ellipse1, pCanvas.Y - targetPoint.Y);
                        startPoint = pCanvas;
                        break;

                    case 6: //左上 调整宽高度
                        pCanvas = e.GetPosition(canvas);
                        if ((width += startPoint.X - pCanvas.X) < 10)
                        {
                            return;
                        }
                        value = ClampHelper(startPoint.X - pCanvas.X, -5, 5);
                        if (value > 0)
                        {
                            if ((rectangle.Width + value) >= rect1.Width - 60)
                                rect1.Width = rectangle.Width + value + 60;
                        }
                        else
                        {
                            if (global.CurrPlat.PlatName == 1 && rect1.Width > global.leftParameter.RestrictedArea)
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.leftParameter.RestrictedArea);
                            }
                            else if (global.CurrPlat.PlatName == 2 && rect1.Width > global.rightParameter.RestrictedArea)
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Width += startPoint.X - pCanvas.X;
                        Canvas.SetLeft(rectangle, pCanvas.X - targetPoint.X);
                        rect1.Width += startPoint.X - pCanvas.X;
                        Canvas.SetLeft(rect1, pCanvas.X - targetPoint.X - (rect1.Width - rectangle.Width) / 2);
                        ellipse1.Width += startPoint.X - pCanvas.X;
                        Canvas.SetLeft(ellipse1, pCanvas.X - targetPoint.X);

                        if ((height += startPoint.Y - pCanvas.Y) < 10)
                        {
                            return;
                        }
                        value = ClampHelper(startPoint.Y - pCanvas.Y, -5, 5);
                        if (value > 0)
                        {
                            if ((rectangle.Height + value) >= rect1.Height - 60)
                                rect1.Height = rectangle.Height + value + 60;
                        }
                        else
                        {
                            if (global.CurrPlat.PlatName == 1 && rect1.Height > global.leftParameter.RestrictedArea)
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.leftParameter.RestrictedArea);
                            }
                            else if (global.CurrPlat.PlatName == 2 && rect1.Height > global.rightParameter.RestrictedArea)
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Height += startPoint.Y - pCanvas.Y;
                        Canvas.SetTop(rectangle, pCanvas.Y - targetPoint.Y);
                        rect1.Height += startPoint.Y - pCanvas.Y;
                        Canvas.SetTop(rect1, pCanvas.Y - targetPoint.Y - (rect1.Height - rectangle.Height) / 2);
                        ellipse1.Height += startPoint.Y - pCanvas.Y;
                        Canvas.SetTop(ellipse1, pCanvas.Y - targetPoint.Y);
                        startPoint = pCanvas;
                        break;

                    case 7://右上 调整宽度高度
                        pCanvas = e.GetPosition(canvas);
                        if ((width += pCanvas.X - startPoint.X) < 10)
                        {
                            return;
                        }
                        value = ClampHelper(pCanvas.X - startPoint.X, -5, 5);
                        if (value > 0)
                        {
                            if ((rectangle.Width + value) >= rect1.Width - 60)
                                rect1.Width = rectangle.Width + value + 60;
                        }
                        else
                        {
                            if (global.CurrPlat.PlatName == 1 && rect1.Width > global.leftParameter.RestrictedArea)
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.leftParameter.RestrictedArea);
                            }
                            else if (global.CurrPlat.PlatName == 2 && rect1.Width > global.rightParameter.RestrictedArea)
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Width += pCanvas.X - startPoint.X;
                        rect1.Width += pCanvas.X - startPoint.X;
                        ellipse1.Width += pCanvas.X - startPoint.X;

                        if ((height += startPoint.Y - pCanvas.Y) < 10)
                        {
                            return;
                        }
                        value = ClampHelper(startPoint.Y - pCanvas.Y, -5, 5);
                        if (value > 0)
                        {
                            if ((rectangle.Height + value) >= rect1.Height - 60)
                                rect1.Height = rectangle.Height + value + 60;
                        }
                        else
                        {
                            if (global.CurrPlat.PlatName == 1 && rect1.Height > global.leftParameter.RestrictedArea)
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.leftParameter.RestrictedArea);
                            }
                            else if (global.CurrPlat.PlatName == 2 && rect1.Height > global.rightParameter.RestrictedArea)
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Height += startPoint.Y - pCanvas.Y;
                        Canvas.SetTop(rectangle, pCanvas.Y - targetPoint.Y);
                        ellipse1.Height += startPoint.Y - pCanvas.Y;
                        Canvas.SetTop(ellipse1, pCanvas.Y - targetPoint.Y);
                        rect1.Height += startPoint.Y - pCanvas.Y;
                        Canvas.SetTop(rect1, pCanvas.Y - targetPoint.Y - (rect1.Height - rectangle.Height) / 2);
                        startPoint = pCanvas;
                        break;

                    case 8:// 右下 调整宽度高度
                        pCanvas = e.GetPosition(canvas);
                        if ((width += pCanvas.X - startPoint.X) < 10)
                        {
                            return;
                        }
                        value = ClampHelper(pCanvas.X - startPoint.X, -5, 5);
                        if (value > 0)
                        {
                            if ((rectangle.Width + value) >= rect1.Width - 60)
                                rect1.Width = rectangle.Width + value + 60;
                        }
                        else
                        {
                            if (global.CurrPlat.PlatName == 1 && rect1.Width > global.leftParameter.RestrictedArea)
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.leftParameter.RestrictedArea);
                            }
                            else if (global.CurrPlat.PlatName == 2 && rect1.Width > global.rightParameter.RestrictedArea)
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Width += pCanvas.X - startPoint.X;
                        ellipse1.Width += pCanvas.X - startPoint.X;
                        rect1.Width += pCanvas.X - startPoint.X;

                        if ((height += pCanvas.Y - startPoint.Y) < 10)
                        {
                            return;
                        }
                        value = ClampHelper(pCanvas.Y - startPoint.Y, -5, 5);
                        if (value > 0)
                        {
                            if ((rectangle.Height + value) >= rect1.Height - 60)
                                rect1.Height = rectangle.Height + value + 60;
                        }
                        else
                        {
                            if (global.CurrPlat.PlatName == 1 && rect1.Height > global.leftParameter.RestrictedArea)
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.leftParameter.RestrictedArea);
                            }
                            else if (global.CurrPlat.PlatName == 2 && rect1.Height > global.rightParameter.RestrictedArea)
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Height += pCanvas.Y - startPoint.Y;
                        ellipse1.Height += pCanvas.Y - startPoint.Y;
                        rect1.Height += pCanvas.Y - startPoint.Y;
                        startPoint = pCanvas;
                        break;

                    case 9:// 左下 调整宽度高度
                        pCanvas = e.GetPosition(canvas);
                        if ((width += startPoint.X - pCanvas.X) < 10)
                        {
                            return;
                        }
                        value = ClampHelper(startPoint.X - pCanvas.X, -5, 5);
                        if (value > 0)
                        {
                            if ((rectangle.Width + value) >= rect1.Width - 60)
                                rect1.Width = rectangle.Width + value + 60;
                        }
                        else
                        {
                            if (global.CurrPlat.PlatName == 1 && rect1.Width > global.leftParameter.RestrictedArea)
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.leftParameter.RestrictedArea);
                            }
                            else if (global.CurrPlat.PlatName == 2 && rect1.Width > global.rightParameter.RestrictedArea)
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Width += startPoint.X - pCanvas.X;
                        Canvas.SetLeft(rectangle, pCanvas.X - targetPoint.X);
                        ellipse1.Width += startPoint.X - pCanvas.X;
                        Canvas.SetLeft(ellipse1, pCanvas.X - targetPoint.X);
                        rect1.Width += startPoint.X - pCanvas.X;
                        Canvas.SetLeft(rect1, pCanvas.X - targetPoint.X - (rect1.Width - rectangle.Width) / 2);

                        if ((height += pCanvas.Y - startPoint.Y) < 10)
                        {
                            return;
                        }
                        value = ClampHelper(startPoint.Y - pCanvas.Y, -5, 5);
                        if (value > 0)
                        {
                            if ((rectangle.Height + value) >= rect1.Height - 60)
                                rect1.Height = rectangle.Height + value + 60;
                        }
                        else
                        {
                            if (global.CurrPlat.PlatName == 1 && rect1.Height > global.leftParameter.RestrictedArea)
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.leftParameter.RestrictedArea);
                            }
                            else if (global.CurrPlat.PlatName == 2 && rect1.Height > global.rightParameter.RestrictedArea)
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Height += pCanvas.Y - startPoint.Y;
                        ellipse1.Height += pCanvas.Y - startPoint.Y;
                        rect1.Height += pCanvas.Y - startPoint.Y;
                        startPoint = pCanvas;
                        break;

                    case 5:
                        startPoint = e.GetPosition(canvas);
                        lineD.X1 = canvas.Width / 2;
                        lineD.Y1 = canvas.Height / 2;
                        lineD.X2 = startPoint.X;
                        lineD.Y2 = startPoint.Y;
                        lineD.Visibility = Visibility.Visible;
                        double dst = Math.Sqrt((startPoint.X - canvas.Width / 2) * (startPoint.X - canvas.Width / 2) + (startPoint.Y - canvas.Height / 2) * (startPoint.Y - canvas.Height / 2));
                        double dstMax = Math.Sqrt((canvas.Width / 2) * (canvas.Width / 2) + (canvas.Height / 2) * (canvas.Height / 2));
                        if (dst != 0)
                        {
                            double sina = (startPoint.Y - canvas.Height / 2) / dst;
                            double cosa = (startPoint.X - canvas.Width / 2) / dst;
                            float speedX = 0;
                            float speedY = 0;
                            int dirX = 1;
                            int dirY = 1;
                            if (sina <= 0)
                            {
                                speedX = 60 * Math.Abs((float)cosa) * (float)dst / (float)dstMax;
                                speedY = 60 * Math.Abs((float)sina) * (float)dst / (float)dstMax;
                                dirY = -1;
                                if (cosa >= 0)
                                {
                                    dirX = 1;
                                }
                                else
                                {
                                    dirX = -1;
                                }
                                if (global.CurrPlat.PlatName == 1)
                                {
                                    MouseMoveXY(global.CurrPlat.DevParameter.AxisIndex, speedX, speedY, dirX, dirY);
                                }
                                else if (global.CurrPlat.PlatName == 2)
                                {
                                    MouseMoveXY(global.CurrPlat.DevParameter.AxisIndex, speedX, speedY, dirX, dirY);
                                }
                            }
                            else if (sina > 0)
                            {
                                speedX = Math.Abs(60 * (float)cosa) * (float)dst / (float)dstMax;
                                speedY = Math.Abs(60 * (float)sina) * (float)dst / (float)dstMax;
                                dirY = 1;
                                if (cosa >= 0)
                                {
                                    dirX = 1;
                                }
                                else
                                {
                                    dirX = -1;
                                }
                                if (global.CurrPlat.PlatName == 1)
                                {
                                    MouseMoveXY(global.CurrPlat.DevParameter.AxisIndex, speedX, speedY, dirX, dirY);
                                }
                                else if (global.CurrPlat.PlatName == 2)
                                {
                                    MouseMoveXY(global.CurrPlat.DevParameter.AxisIndex, speedX, speedY, dirX, dirY);
                                }
                            }
                        }
                        break;
                }

                //global.isMouseMoving = false;
            }
            catch
            {
            }
        }

        private void canvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            //if (global.isKeyPressing)
            //{
            //    return;
            //}
            // 只有 TEP 驱动的拖拽才停止；双击（TEP 仍为 -1）让其走完
            if (TEP != -1)
            {
                TEP = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    global.motion.Stop(global.CurrCut.AxisX, ref MoErr, 2);
                    global.motion.Stop(global.CurrPlat.DevParameter.AxisIndex, ref MoErr, 2);
                }
            }

            LimitMouse();
            Mouse.Capture(null);
            lineD.Visibility = Visibility.Hidden;

            var element = (FrameworkElement)sender;
            var timer = element.Tag as System.Timers.Timer;
            if (timer != null)
            {
                try { timer.Stop(); timer.Dispose(); } catch { }
            }
            global.CameraCanvasClick = false;
            //global.isMouseMoving = false;
        }

        private void canvas_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            //if (global.isKeyPressing)
            //{
            //    return;
            //}
            if (TEP != -1)
            {
                TEP = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    global.motion.Stop(global.CurrCut.AxisX, ref MoErr, 2);
                    global.motion.Stop(global.CurrPlat.DevParameter.AxisIndex, ref MoErr, 2);
                }
            }

            Mouse.Capture(null);
            lineD.Visibility = Visibility.Hidden;

            var element = (FrameworkElement)sender;
            var timer = element.Tag as System.Timers.Timer;
            if (timer != null)
            {
                try { timer.Stop(); timer.Dispose(); } catch { }
            }
            global.CameraCanvasClick = false;
            //global.isMouseMoving = false;
        }

        private void canvas_MouseDown1(object sender, MouseButtonEventArgs e)
        {
            global.CameraCanvasClick = true;
            var element = (FrameworkElement)sender;
            if (e.RightButton == MouseButtonState.Pressed && e.ClickCount == 1)
            {
                CameraPopup.VerticalOffset = -canvas.Height;
                CameraPopup.HorizontalOffset = canvas.Width;
                CameraPopupGrid.Width = canvas.Width * 1.2 / 2;
                CameraPopupGrid.Height = canvas.Height * 0.9;
                CameraPopup.IsOpen = true;
                Slider_ExposureTime.Value = camera.ExposureTime;
                Tb_ExposureTime.Text = Slider_ExposureTime.Value.ToString("f0");

            }
            else if (e.ChangedButton == MouseButton.Left && e.ClickCount == 2)
            {
                var timer = element.Tag as System.Timers.Timer;
                if (timer != null)
                {
                    timer.Stop();
                    timer.Dispose();
                    UIElement_DoubleClick(sender, e);
                }
            }
            else if (e.ChangedButton == MouseButton.Left && e.ClickCount == 1)
            {
                var timer = new System.Timers.Timer(200);
                timer.AutoReset = false;
                timer.Elapsed += new ElapsedEventHandler((o, ex) => element.Dispatcher.Invoke(new Action(() =>
                {
                    //var timer2 = (System.Timers.Timer)element.Tag;
                    //timer2.Stop();
                    //timer2.Dispose();

                    if (!ReferenceEquals(element.Tag, timer)) return;
                    if (!global.CameraCanvasClick) return;
                    if (Mouse.LeftButton != MouseButtonState.Pressed) return;

                    timer.Stop();
                    timer.Dispose();
                    element.Tag = null;
                    UIElement_Click(element, e);
                })));
                timer.Start();
                element.Tag = timer;
            }
        }
        private void canvas_MouseMove1(object sender, System.Windows.Input.MouseEventArgs e)
        {
            try
            {
                double width = 0;
                double height = 0;
                double value = 0;
                if (rectangle != null)
                {
                    width = rectangle.Width;
                    height = rectangle.Height;
                }
                switch (TEP)
                {
                    case 1://右  仅宽度
                        var pCanvas = e.GetPosition(canvas);
                        if ((width += pCanvas.X - startPoint.X) < 10)
                        {
                            return;
                        }
                        //value = pCanvas.X - startPoint.X;
                        value = ClampHelper(pCanvas.X - startPoint.X, -5, 5);
                        if (value > 0)
                        {
                            // 变大
                            if ((rectangle.Width + value) >= rect1.Width - 60)
                            {
                                rect1.Width = rectangle.Width + value + 60;
                            }
                        }
                        else
                        {
                            // 缩小
                            if (global.CurrPlat.PlatName == 1 && rect1.Width > global.leftParameter.RestrictedArea)
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.leftParameter.RestrictedArea);
                            }
                            else
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.rightParameter.RestrictedArea);
                            }
                        }

                        rectangle.Width += pCanvas.X - startPoint.X;
                        rect1.Width += pCanvas.X - startPoint.X;
                        ellipse1.Width += pCanvas.X - startPoint.X;
                        startPoint = pCanvas;
                        break;
                    case 2:// 下  仅高度
                        pCanvas = e.GetPosition(canvas);
                        if ((height += pCanvas.Y - startPoint.Y) < 10)
                        {
                            return;
                        }
                        //value = pCanvas.Y - startPoint.Y;
                        value = ClampHelper(pCanvas.Y - startPoint.Y, -5, 5);
                        if (value > 0)
                        {
                            // 变大
                            if ((rectangle.Height + value) >= rect1.Height - 60)
                            {
                                rect1.Height = rectangle.Height + value + 60;
                            }
                        }
                        else
                        {
                            // 缩小
                            if (global.CurrPlat.PlatName == 1 && rect1.Height > global.leftParameter.RestrictedArea)
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.leftParameter.RestrictedArea);
                            }
                            else
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Height += pCanvas.Y - startPoint.Y;
                        rect1.Height += pCanvas.Y - startPoint.Y;
                        ellipse1.Height += pCanvas.Y - startPoint.Y;
                        startPoint = pCanvas;
                        break;
                    case 3://左 仅宽度
                        pCanvas = e.GetPosition(canvas);
                        if ((width += startPoint.X - pCanvas.X) < 10)
                        {
                            return;
                        }
                        //value = startPoint.X - pCanvas.X;
                        value = ClampHelper(startPoint.X - pCanvas.X, -5, 5);
                        if (value > 0)
                        {
                            if ((rectangle.Width + value) >= rect1.Width - 60)
                            {
                                rect1.Width = rectangle.Width + value + 60;
                            }
                        }
                        else
                        {
                            if (global.CurrPlat.PlatName == 1 && rect1.Width > global.leftParameter.RestrictedArea)
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.leftParameter.RestrictedArea);
                            }
                            else
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Width += startPoint.X - pCanvas.X;
                        Canvas.SetLeft(rectangle, pCanvas.X - targetPoint.X);
                        rect1.Width += startPoint.X - pCanvas.X;
                        Canvas.SetLeft(rect1, pCanvas.X - targetPoint.X - (rect1.Width - rectangle.Width) / 2);
                        ellipse1.Width += startPoint.X - pCanvas.X;
                        Canvas.SetLeft(ellipse1, pCanvas.X - targetPoint.X);
                        startPoint = pCanvas;
                        break;
                    case 4://上 仅高度
                        pCanvas = e.GetPosition(canvas);
                        if ((height += startPoint.Y - pCanvas.Y) < 10)
                        {
                            return;
                        }
                        //value = startPoint.Y - pCanvas.Y;
                        value = ClampHelper(startPoint.Y - pCanvas.Y, -5, 5);
                        if (value > 0)
                        {
                            if ((rectangle.Height + value) >= rect1.Height - 60)
                            {
                                rect1.Height = rectangle.Height + value + 60;
                            }
                        }
                        else
                        {
                            if (global.CurrPlat.PlatName == 1 && rect1.Height > global.leftParameter.RestrictedArea)
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.leftParameter.RestrictedArea);
                            }
                            else
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.rightParameter.RestrictedArea);
                            }

                        }
                        rectangle.Height += startPoint.Y - pCanvas.Y;
                        Canvas.SetTop(rectangle, pCanvas.Y - targetPoint.Y);
                        rect1.Height += startPoint.Y - pCanvas.Y;
                        Canvas.SetTop(rect1, pCanvas.Y - targetPoint.Y - (rect1.Height - rectangle.Height) / 2);

                        ellipse1.Height += startPoint.Y - pCanvas.Y;
                        Canvas.SetTop(ellipse1, pCanvas.Y - targetPoint.Y);
                        startPoint = pCanvas;
                        break;
                    case 6: //左上 调整宽高度
                        pCanvas = e.GetPosition(canvas);
                        if ((width += startPoint.X - pCanvas.X) < 10)
                        {
                            return;
                        }
                        //value = startPoint.X - pCanvas.X;
                        value = ClampHelper(startPoint.X - pCanvas.X, -5, 5);
                        if (value > 0)
                        {
                            if ((rectangle.Width + value) >= rect1.Width - 60)
                                rect1.Width = rectangle.Width + value + 60;
                        }
                        else
                        {
                            if (global.CurrPlat.PlatName == 1 && rect1.Width > global.leftParameter.RestrictedArea)
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.leftParameter.RestrictedArea);
                            }
                            else
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Width += startPoint.X - pCanvas.X;
                        Canvas.SetLeft(rectangle, pCanvas.X - targetPoint.X);
                        rect1.Width += startPoint.X - pCanvas.X;
                        Canvas.SetLeft(rect1, pCanvas.X - targetPoint.X - (rect1.Width - rectangle.Width) / 2);

                        ellipse1.Width += startPoint.X - pCanvas.X;
                        Canvas.SetLeft(ellipse1, pCanvas.X - targetPoint.X);
                        if ((height += startPoint.Y - pCanvas.Y) < 10)
                        {
                            return;
                        }
                        //value = startPoint.Y - pCanvas.Y;
                        value = ClampHelper(startPoint.Y - pCanvas.Y, -5, 5);
                        if (value > 0)
                        {
                            if ((rectangle.Height + value) >= rect1.Height - 60)
                                rect1.Height = rectangle.Height + value + 60;
                        }
                        else
                        {
                            if (global.CurrPlat.PlatName == 1 && rect1.Height > global.leftParameter.RestrictedArea)
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.leftParameter.RestrictedArea);
                            }
                            else
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Height += startPoint.Y - pCanvas.Y;
                        Canvas.SetTop(rectangle, pCanvas.Y - targetPoint.Y);
                        rect1.Height += startPoint.Y - pCanvas.Y;
                        Canvas.SetTop(rect1, pCanvas.Y - targetPoint.Y - (rect1.Height - rectangle.Height) / 2);
                        ellipse1.Height += startPoint.Y - pCanvas.Y;
                        Canvas.SetTop(ellipse1, pCanvas.Y - targetPoint.Y);
                        startPoint = pCanvas;
                        break;
                    case 7://右上 调整宽度高度
                        pCanvas = e.GetPosition(canvas);
                        if ((width += pCanvas.X - startPoint.X) < 10)
                        {
                            return;
                        }
                        //value = pCanvas.X - startPoint.X;
                        value = ClampHelper(pCanvas.X - startPoint.X, -5, 5);
                        if (value > 0)
                        {
                            if ((rectangle.Width + value) >= rect1.Width - 60)
                                rect1.Width = rectangle.Width + value + 60;
                        }
                        else
                        {
                            if (global.CurrPlat.PlatName == 1 && rect1.Width > global.leftParameter.RestrictedArea)
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.leftParameter.RestrictedArea);
                            }
                            else
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Width += pCanvas.X - startPoint.X;
                        rect1.Width += pCanvas.X - startPoint.X;
                        ellipse1.Width += pCanvas.X - startPoint.X;
                        if ((height += startPoint.Y - pCanvas.Y) < 10)
                        {
                            return;
                        }

                        value = ClampHelper(startPoint.Y - pCanvas.Y, -5, 5);
                        if (value > 0)
                        {
                            if ((rectangle.Height + value) >= rect1.Height - 60)
                                rect1.Height = rectangle.Height + value + 60;
                        }
                        else
                        {
                            if (global.CurrPlat.PlatName == 1 && rect1.Height > global.leftParameter.RestrictedArea)
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.leftParameter.RestrictedArea);
                            }
                            else
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Height += startPoint.Y - pCanvas.Y;
                        Canvas.SetTop(rectangle, pCanvas.Y - targetPoint.Y);
                        ellipse1.Height += startPoint.Y - pCanvas.Y;
                        Canvas.SetTop(ellipse1, pCanvas.Y - targetPoint.Y);
                        rect1.Height += startPoint.Y - pCanvas.Y;
                        Canvas.SetTop(rect1, pCanvas.Y - targetPoint.Y - (rect1.Height - rectangle.Height) / 2);
                        startPoint = pCanvas;
                        break;
                    case 8:// 右下 调整宽度高度
                        pCanvas = e.GetPosition(canvas);
                        if ((width += pCanvas.X - startPoint.X) < 10)
                        {
                            return;
                        }
                        value = ClampHelper(pCanvas.X - startPoint.X, -5, 5);
                        if (value > 0)
                        {
                            if ((rectangle.Width + value) >= rect1.Width - 60)
                                rect1.Width = rectangle.Width + value + 60;
                        }
                        else
                        {
                            if (global.CurrPlat.PlatName == 1 && rect1.Width > global.leftParameter.RestrictedArea)
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.leftParameter.RestrictedArea);
                            }
                            else
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Width += pCanvas.X - startPoint.X;
                        ellipse1.Width += pCanvas.X - startPoint.X;
                        rect1.Width += pCanvas.X - startPoint.X;
                        if ((height += pCanvas.Y - startPoint.Y) < 10)
                        {
                            return;
                        }
                        value = ClampHelper(pCanvas.Y - startPoint.Y, -5, 5);
                        if (value > 0)
                        {
                            if ((rectangle.Height + value) >= rect1.Height - 60)
                                rect1.Height = rectangle.Height + value + 60;
                        }
                        else
                        {
                            if (global.CurrPlat.PlatName == 1 && rect1.Height > global.leftParameter.RestrictedArea)
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.leftParameter.RestrictedArea);
                            }
                            else
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Height += pCanvas.Y - startPoint.Y;
                        ellipse1.Height += pCanvas.Y - startPoint.Y;
                        rect1.Height += pCanvas.Y - startPoint.Y;
                        startPoint = pCanvas;
                        break;
                    case 9:// 左下 调整宽度高度
                        pCanvas = e.GetPosition(canvas);
                        if ((width += startPoint.X - pCanvas.X) < 10)
                        {
                            return;
                        }
                        //value = startPoint.X - pCanvas.X;
                        value = ClampHelper(startPoint.X - pCanvas.X, -5, 5);
                        if (value > 0)
                        {
                            if ((rectangle.Width + value) >= rect1.Width - 60)
                                rect1.Width = rectangle.Width + value + 60;
                        }
                        else
                        {
                            if (global.CurrPlat.PlatName == 1 && rect1.Width > global.leftParameter.RestrictedArea)
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.leftParameter.RestrictedArea);
                            }
                            else
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Width += startPoint.X - pCanvas.X;
                        Canvas.SetLeft(rectangle, pCanvas.X - targetPoint.X);
                        ellipse1.Width += startPoint.X - pCanvas.X;
                        Canvas.SetLeft(ellipse1, pCanvas.X - targetPoint.X);
                        rect1.Width += startPoint.X - pCanvas.X;
                        Canvas.SetLeft(rect1, pCanvas.X - targetPoint.X - (rect1.Width - rectangle.Width) / 2);
                        if ((height += pCanvas.Y - startPoint.Y) < 10)
                        {
                            return;
                        }
                        value = ClampHelper(startPoint.Y - pCanvas.Y, -5, 5);
                        if (value > 0)
                        {
                            if ((rectangle.Height + value) >= rect1.Height - 60)
                                rect1.Height = rectangle.Height + value + 60;
                        }
                        else
                        {
                            if (global.CurrPlat.PlatName == 1 && rect1.Height > global.leftParameter.RestrictedArea)
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.leftParameter.RestrictedArea);
                            }
                            else
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Height += pCanvas.Y - startPoint.Y;
                        ellipse1.Height += pCanvas.Y - startPoint.Y;
                        rect1.Height += pCanvas.Y - startPoint.Y;
                        startPoint = pCanvas;
                        break;
                    case 5:
                        startPoint = e.GetPosition(canvas);
                        lineD.X1 = canvas.Width / 2;
                        lineD.Y1 = canvas.Height / 2;
                        lineD.X2 = startPoint.X;
                        lineD.Y2 = startPoint.Y;
                        lineD.Visibility = Visibility.Visible;
                        double dst = Math.Sqrt((startPoint.X - canvas.Width / 2) * (startPoint.X - canvas.Width / 2) + (startPoint.Y - canvas.Height / 2) * (startPoint.Y - canvas.Height / 2));
                        double dstMax = Math.Sqrt((canvas.Width / 2) * (canvas.Width / 2) + (canvas.Height / 2) * (canvas.Height / 2));
                        if (dst != 0)
                        {
                            double sina = (startPoint.Y - canvas.Height / 2) / dst;
                            double cosa = (startPoint.X - canvas.Width / 2) / dst;
                            float speedX = 0;
                            float speedY = 0;
                            int dirX = 1;
                            int dirY = 1;
                            if (sina <= 0)
                            {
                                speedX = 60 * Math.Abs((float)cosa) * (float)dst / (float)dstMax;
                                speedY = 60 * Math.Abs((float)sina) * (float)dst / (float)dstMax;
                                dirY = -1;
                                if (cosa >= 0)
                                {
                                    dirX = 1;
                                }
                                else
                                {
                                    dirX = -1;
                                }
                                if (global.CurrPlat.PlatName == 1)
                                {
                                    MouseMoveXY(global.CurrPlat.DevParameter.AxisIndex, speedX, speedY, dirX, dirY);
                                }
                                else if (global.CurrPlat.PlatName == 2)
                                {
                                    MouseMoveXY(global.CurrPlat.DevParameter.AxisIndex, speedX, speedY, dirX, dirY);
                                }
                            }
                            else if (sina > 0)
                            {
                                speedX = Math.Abs(60 * (float)cosa) * (float)dst / (float)dstMax;
                                speedY = Math.Abs(60 * (float)sina) * (float)dst / (float)dstMax;
                                dirY = 1;
                                if (cosa >= 0)
                                {
                                    dirX = 1;
                                }
                                else
                                {
                                    dirX = -1;
                                }
                                if (global.CurrPlat.PlatName == 1)
                                {
                                    MouseMoveXY(global.CurrPlat.DevParameter.AxisIndex, speedX, speedY, dirX, dirY);
                                }
                                else if (global.CurrPlat.PlatName == 2)
                                {
                                    MouseMoveXY(global.CurrPlat.DevParameter.AxisIndex, speedX, speedY, dirX, dirY);
                                }
                            }
                        }
                        break;
                }
            }
            catch
            {

            }
        }

        /// <summary>
        /// 现在每次运动的最大最小值解决突然跳来跳去的
        /// </summary>
        /// <returns></returns>
        private static double ClampHelper(double value, double min, double max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
        private void canvas_MouseUp1(object sender, MouseButtonEventArgs e)
        {
            if (TEP != -1)
            {
                TEP = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    global.motion.Stop(global.CurrCut.AxisX, ref MoErr, 2);
                    global.motion.Stop(global.CurrPlat.DevParameter.AxisIndex, ref MoErr, 2);
                }
            }
            LimitMouse();
            Mouse.Capture(null);
            lineD.Visibility = Visibility.Hidden;
            var element = (FrameworkElement)sender;
            var timer = element.Tag as System.Timers.Timer;
            if (timer != null)
            {
                timer.Stop();
                timer.Dispose();
            }
            global.CameraCanvasClick = false;
            //element.Tag = null;
        }

        private void canvas_MouseLeave1(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (TEP != -1)
            {
                TEP = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    global.motion.Stop(global.CurrCut.AxisX, ref MoErr, 2);
                    global.motion.Stop(global.CurrPlat.DevParameter.AxisIndex, ref MoErr, 2);
                }
            }
            Mouse.Capture(null);
            lineD.Visibility = Visibility.Hidden;
            var element = (FrameworkElement)sender;
            var timer = element.Tag as System.Timers.Timer;
            if (timer != null)
            {
                timer.Stop();
                timer.Dispose();
            }
            global.CameraCanvasClick = false;
            element.Tag = null;
        }
        //20260525
        public void ShowEdgeLine(PointF p1, PointF p2, bool bShow)
        {
            if (!bShow) lineEdge.Visibility = Visibility.Hidden;
            else
            {
                double xof = global.CameraView_Width / (float)canvas.Width; double yof = global.CameraView_Height / (float)canvas.Height;
                lineEdge.X1 = p1.X / xof;
                lineEdge.Y1 = p1.Y / yof;
                lineEdge.X2 = p2.X / xof;
                lineEdge.Y2 = p2.Y / yof;

                lineEdge.Visibility = Visibility.Visible;
            }
              
        }
        //20260525 寻边补尝
        public double ProcessEdgeOffset(Bitmap Testbitmap, ref EdgeSearchPar par, bool isNewAdd, bool bSaveImge, ref PointF p1, ref PointF p2)
        {

            if (Testbitmap == null) return 99999;
            try
            {
                //BitmapSource source = ((BitmapSource)img.Source).Clone();

                //   Bitmap bitmap = Common.Common.BitmapSourceToBitmap(source);
                  Bitmap bitmap = Testbitmap;
                   HObject obj = GetEdgeProcessImage(bitmap, par.pixPoint);
                EdgeSearchForOffset edgeSearchForOffset = new EdgeSearchForOffset();
           //     EdgeSearchPar par;

                EdgeSearchResult rst = new EdgeSearchResult();
                //if (global.CurrPlat.PlatName == 1) par = global.leftParameter.SearchForOffsetStart[index.ToString()];
                //else par = global.rightParameter.SearchForOffsetStart[index.ToString()];
                double oldDist = par.stdDistance;
                if(par.SavePath==null) par.SavePath = @"D:\EdgeVisionRuns";
                if (!Directory.Exists(par.SavePath)) Directory.CreateDirectory(par.SavePath);
                string Datedate = DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss");//年月日小时分钟秒
                string strSaveFile = par.SavePath + "/" + Datedate + ".png";
                if (bSaveImge) HOperatorSet.WriteImage(obj, "png", 0, strSaveFile);
                rst = edgeSearchForOffset.RunInspection(obj, ref par);

                if (rst.Success)
                {
                    p1 = rst.P1; p2 = rst.P2;
                    //是否是新增加
                    if (isNewAdd)
                    {
                        par.stdDistance = rst.DistancePx;
                        //global.leftParameter.SearchForOffsetStart[index.ToString()] = par.Clone();
                        //   if (global.CurrPlat.PlatName == 1) global.leftParameter.SearchForOffsetStart[index.ToString()] = par.Clone(); else global.rightParameter.SearchForOffsetStart[index.ToString()] = par.Clone();
                        return rst.DistancePx;
                    }
                    else return rst.DistancePx;

                }
                else
                {
                    //如果失败了，自动记录图片供分析
                    Datedate = DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss");//年月日小时分钟秒
                    strSaveFile = par.SavePath + "/" + Datedate + "_NG.png";
                    HOperatorSet.WriteImage(obj, "png", 0, strSaveFile);
                }
            }
            catch (Exception e)
            {
                MyLog.ErrLog(" ERR:" + e);
            }
         
          
            return 99999;
        }
       
        //20250525裁切所需要的图片
        public HObject GetEdgeProcessImage(Bitmap bitmap, PointF CurrCutPt)
        {
            HObject obj, obj2, obj3, roiReg;
            HOperatorSet.GenEmptyObj(out obj2);
            HOperatorSet.GenEmptyObj(out obj);
            HOperatorSet.GenEmptyObj(out roiReg);
            HOperatorSet.GenEmptyObj(out obj3);
            Common.Common.Bitmap24ToHobject(bitmap, out obj);
            double xo = global.MouseWidth * global.CameraView_Width / canvWidth; double yo = global.MouseHeight * global.CameraView_Height / canvHeight;
            //上下左右各扩展10个像素，防止选择时位置偏差
            HOperatorSet.GenRectangle2(out roiReg, CurrCutPt.Y, CurrCutPt.X, 0, global.MouseWidth + 10, global.MouseHeight + 10);
           
            HOperatorSet.ReduceDomain(obj, roiReg, out obj2);
           return obj2;
        
        }
        //20250525 显示MARK线
        public void ShowMarkDoubleLine(Tools.EdgeLineFitA line1  , Tools.EdgeLineFitA line2, bool bShow)
        {
            if (!bShow || line1 == null || line2 == null || canvas.Width <= 0 || canvas.Height <= 0 || global.CameraView_Width <= 0 || global.CameraView_Height <= 0)
            {
                lineA.Visibility = Visibility.Hidden;
                lineB.Visibility = Visibility.Hidden;
                return;
            }
            
            double xof = global.CameraView_Width / (float)canvas.Width; double yof = global.CameraView_Height / (float)canvas.Height;
            lineA.X1 = line1.P1.X / xof;
            lineA.Y1 = line1.P1.Y / yof;
            lineA.X2 = line1.P2.X / xof;
            lineA.Y2 = line1.P2.Y / yof;
            lineB.X1 = line2.P1.X / xof;
            lineB.Y1 = line2.P1.Y / yof;
            lineB.X2 = line2.P2.X / xof;
            lineB.Y2 = line2.P2.Y / yof;

            lineA.Visibility = Visibility.Visible;
            lineB.Visibility = Visibility.Visible;


        }

        private void UIElement_Click(object sender, MouseButtonEventArgs e)
        {
            if (!global.CameraCanvasClick || Mouse.LeftButton != MouseButtonState.Pressed)
                return;
            targetElement = Mouse.DirectlyOver as UIElement;
            System.Windows.Point point = rect.TranslatePoint(new System.Windows.Point(), canvas);
            startPoint = e.GetPosition(canvas);
            if (rect.Visibility == Visibility.Visible && (Math.Abs(startPoint.X - point.X) < 10 || Math.Abs(startPoint.X - point.X - rect.Width) < 10 || Math.Abs(startPoint.Y - point.Y) < 10 || Math.Abs(startPoint.Y - point.Y - rect.Height) < 10))
                targetElement = rect;
            Type t = targetElement.GetType();
           //20260525 关闭MARK线和寻边线
                if (lineA.Visibility == Visibility.Visible) MainWindow.cameraPage.ShowMarkDoubleLine(null, null, false);

            if (lineEdge.Visibility==Visibility.Visible) MainWindow.cameraPage.ShowEdgeLine(new PointF(0,0), new PointF(0,0), false);



            if (targetElement != null)
            {
                if (targetElement.GetType().Name == "Rectangle")
                {
                    rectangle = targetElement as System.Windows.Shapes.Rectangle;
                    if (rectangle.Name == "rect")
                    {
                        targetPoint = e.GetPosition(targetElement);
                        startPoint = e.GetPosition(canvas);
                        targetElement.CaptureMouse();
                        if (targetPoint.X > -10 && targetPoint.X < 10 && targetPoint.Y > -10 && targetPoint.Y < 10)
                        {
                            TEP = 6;
                        }
                        else if (targetPoint.X > rectangle.Width - 10 && targetPoint.X < rectangle.Width + 10 && targetPoint.Y > -10 && targetPoint.Y < 10)
                        {
                            TEP = 7;
                        }
                        else if (targetPoint.X > rectangle.Width - 10 && targetPoint.X < rectangle.Width + 10 && targetPoint.Y > rectangle.Height - 10 && targetPoint.Y < rectangle.Height + 10)
                        {
                            TEP = 8;
                        }
                        else if (targetPoint.X > -7 && targetPoint.X < 10 && targetPoint.Y > rectangle.Height - 10 && targetPoint.Y < rectangle.Height + 10)
                        {
                            TEP = 9;
                        }
                        else if (targetPoint.X > rectangle.Width - 10 && targetPoint.X < rectangle.Width + 10 && targetPoint.Y > 0 && targetPoint.Y < rectangle.Height)
                        {
                            TEP = 1;
                        }
                        else if (targetPoint.X > 0 && targetPoint.X < rectangle.Width && targetPoint.Y > rectangle.Height - 10 && targetPoint.Y < rectangle.Height + 10)
                        {
                            TEP = 2;
                        }
                        else if (targetPoint.X > -10 && targetPoint.X < 10 && targetPoint.Y > 0 && targetPoint.Y < rectangle.Height)
                        {
                            TEP = 3;
                        }
                        else if (targetPoint.X > 0 && targetPoint.X < rectangle.Width && targetPoint.Y > -10 && targetPoint.Y < 10)
                        {
                            TEP = 4;
                        }
                    }
                    else
                    {
                        System.Windows.Point pointcanvas = canvas.TranslatePoint(new System.Windows.Point(), MainWindow.mainWindow);
                        LimitMouse((int)pointcanvas.X, (int)pointcanvas.Y, (int)pointcanvas.X + (int)canvas.Width - 10, (int)pointcanvas.Y + (int)canvas.Height - 10);


                        TEP = 5;
                        startPoint = e.GetPosition(canvas);
                        lineD.X1 = canvas.Width / 2;
                        lineD.Y1 = canvas.Height / 2;
                        lineD.X2 = startPoint.X;
                        lineD.Y2 = startPoint.Y;
                        lineD.Visibility = Visibility.Visible;
                        double dst = Math.Sqrt((startPoint.X - canvas.Width / 2) * (startPoint.X - canvas.Width / 2) + (startPoint.Y - canvas.Height / 2) * (startPoint.Y - canvas.Height / 2));
                        double dstMax = Math.Sqrt((canvas.Width / 2) * (canvas.Width / 2) + (canvas.Height / 2) * (canvas.Height / 2));
                        if (dst != 0)
                        {
                            double sina = (startPoint.Y - canvas.Height / 2) / dst;
                            double cosa = (startPoint.X - canvas.Width / 2) / dst;
                            float speedX = 0;
                            float speedY = 0;
                            if (sina <= 0)
                            {
                                speedX = 30 * Math.Abs((float)cosa) * (float)dst / (float)dstMax;
                                speedY = 30 * Math.Abs((float)sina) * (float)dst / (float)dstMax;
                                sdirY = -1;
                                if (cosa >= 0)
                                {
                                    sdirX = -1;
                                }
                                else
                                {
                                    sdirX = 1;
                                }
                                MouseDownXY(global.CurrPlat.DevParameter.AxisIndex, speedX, speedY);
                            }
                            else if (sina > 0)
                            {
                                speedX = Math.Abs(30 * (float)cosa) * (float)dst / (float)dstMax;
                                speedY = Math.Abs(30 * (float)sina) * (float)dst / (float)dstMax;
                                sdirY = 1;
                                if (cosa >= 0)
                                {
                                    sdirX = -1;
                                }
                                else
                                {
                                    sdirX = 1;
                                }
                                MouseDownXY(global.CurrPlat.DevParameter.AxisIndex, speedX, speedY);
                            }
                        }
                    }
                }
                else
                {
                    System.Windows.Point pointcanvas = canvas.TranslatePoint(new System.Windows.Point(), MainWindow.mainWindow);
                    //LimitMouse((int)this.Left + (int)pointcanvas.X, (int)this.Top + (int)pointcanvas.Y, (int)this.Left + (int)pointcanvas.X + (int)canvas.Width, (int)this.Top + (int)pointcanvas.Y + (int)canvas.Height);
                    LimitMouse((int)pointcanvas.X, (int)pointcanvas.Y, (int)pointcanvas.X + (int)canvas.Width - 10, (int)pointcanvas.Y + (int)canvas.Height - 10);


                    TEP = 5;
                    startPoint = e.GetPosition(canvas);
                    lineD.X1 = canvas.Width / 2;
                    lineD.Y1 = canvas.Height / 2;
                    lineD.X2 = startPoint.X;
                    lineD.Y2 = startPoint.Y;
                    lineD.Visibility = Visibility.Visible;
                    double dst = Math.Sqrt((startPoint.X - canvas.Width / 2) * (startPoint.X - canvas.Width / 2) + (startPoint.Y - canvas.Height / 2) * (startPoint.Y - canvas.Height / 2));
                    double dstMax = Math.Sqrt((canvas.Width / 2) * (canvas.Width / 2) + (canvas.Height / 2) * (canvas.Height / 2));
                    if (dst != 0)
                    {
                        double sina = (startPoint.Y - canvas.Height / 2) / dst;
                        double cosa = (startPoint.X - canvas.Width / 2) / dst;
                        float speedX = 0;
                        float speedY = 0;
                        if (sina <= 0)
                        {
                            speedX = 30 * Math.Abs((float)cosa) * (float)dst / (float)dstMax;
                            speedY = 30 * Math.Abs((float)sina) * (float)dst / (float)dstMax;
                            sdirY = -1;
                            if (cosa >= 0)
                            {
                                sdirX = 1;
                            }
                            else
                            {
                                sdirX = -1;
                            }
                            MouseDownXY(global.CurrPlat.DevParameter.AxisIndex, speedX, speedY);
                        }
                        else if (sina > 0)
                        {
                            speedX = Math.Abs(30 * (float)cosa) * (float)dst / (float)dstMax;
                            speedY = Math.Abs(30 * (float)sina) * (float)dst / (float)dstMax;
                            sdirY = 1;
                            if (cosa >= 0)
                            {
                                sdirX = 1;
                            }
                            else
                            {
                                sdirX = -1;
                            }
                            MouseDownXY(global.CurrPlat.DevParameter.AxisIndex, speedX, speedY);
                        }
                    }
                }
            }
        }
        /// <summary>
        /// 获取鼠标相对相机画面中心点坐标
        /// </summary>
        /// <returns></returns>
        public System.Windows.Point GetMousePos()
        {
            //待添加 双主轴逻辑
            System.Windows.Point MousePos = Mouse.GetPosition(canvas);
            PointF pointF = new PointF();
            pointF.X = ((float)MousePos.X * global.CameraView_Width) / (float)canvas.Width;
            pointF.Y = ((float)MousePos.Y * global.CameraView_Height) / (float)canvas.Height;
            float dstX = pointF.X - global.CameraView_Width / 2f;
            float dstY = pointF.Y - global.CameraView_Height / 2f;
            float dstActX = dstX * ResolutionX;
            float dstActY = dstY * ResolutionY;
            return new System.Windows.Point(dstActX, dstActY);
        }
        //20260525
        /// <summary>
        /// 获取图片中心鼠标坐标也是寻边的切割点鼠标坐标 
        /// </summary>
        /// <returns></returns>
        public PointF GetCurrMousePos()
        {
        //    System.Windows.Point MousePos = Mouse.GetPosition(canvas);
            PointF pointF = new PointF();
        //    pointF.X = (float)MousePos.X /** global.CameraView_Width) / (float)canvas.Width*/;
        //    pointF.Y = (float)MousePos.Y /** global.CameraView_Height) / (float)canvas.Height*/;
           pointF.X = global.CameraView_Width / 2f /** global.CameraView_Width / (float)canvas.Width*/;
            pointF.Y= global.CameraView_Height / 2f /** global.CameraView_Height/ (float)canvas.Height*/;
            return pointF;

        }
        private void UIElement_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            //铣刀锯片一体机时逻辑要修改

            //20260525
            if (lineA.Visibility == Visibility.Visible) MainWindow.cameraPage.ShowMarkDoubleLine(null, null, false);

            if (lineEdge.Visibility == Visibility.Visible) MainWindow.cameraPage.ShowEdgeLine(new PointF(0, 0), new PointF(0, 0), false);



            if (!global.IsPause)
            {
                if (global.currentPage == CurrentPage.AutomaticToolChangePage)
                {
                    global.CurrCut.MoveToCameraFocalDistance(true, true, ref MoErr);
                }
                else
                {
                    global.CurrCut.MoveToCameraFocalDistance(true, false, ref MoErr);
                }
                // 使用 e.GetPosition(img) 自动应用 img.RenderTransform（含 90° 旋转）的逆变换，得到原始未旋转图像坐标系内的精确点击位置
                double viewW = img.ActualWidth > 0 ? img.ActualWidth : canvas.Width;
                double viewH = img.ActualHeight > 0 ? img.ActualHeight : canvas.Height;
                if (viewW <= 0 || viewH <= 0) return;

                System.Windows.Point MousePos = img.ActualWidth > 0 && img.ActualHeight > 0
                    ? e.GetPosition(img)
                    : e.GetPosition(canvas);
                float dstX = ((float)(MousePos.X / viewW) - 0.5f) * global.CameraView_Width;
                float dstY = ((float)(MousePos.Y / viewH) - 0.5f) * global.CameraView_Height;
                float dstActX = dstX * ResolutionX;
                float dstActY = dstY * ResolutionY;
                if (global.CurrPlat.PlatName == 2 && global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    dstActX = dstActX * -1;
                }
                AxisParameter parameter = new AxisParameter();
                parameter.speed = 20;
                parameter.acc = 100;
                parameter.dec = 100;
                int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                float[] poslist = { dstActX, dstActY };
                global.motion.InterpolationMove(axislist.Length, axislist, poslist, parameter, false, ref MoErr);

            }
        }
        private void MouseDownXY(int nAxis, float speedX, float speedY)
        {
            if (global.IsPause) return;
            if (global.motion.Handle != (IntPtr)0)
            {
                IsUpZAxis(false);
                AxisParameter ap = new AxisParameter();
                ap.speed = speedY;
                global.motion.Move(nAxis, ap, (MotionDirection)sdirY, ref MoErr);

                nAxis = global.CurrCut.AxisX;
                ap.speed = speedX;
                if (global.CurrPlat.PlatName == 2 && global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    global.motion.Move(nAxis, ap, (MotionDirection)(sdirX * -1), ref MoErr);
                }
                else
                {
                    global.motion.Move(nAxis, ap, (MotionDirection)sdirX, ref MoErr);
                }


            }
            else
            {
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MouseMoveXY(int nAxis, float speedX, float speedY, int dirX, int dirY)
        {
            if (global.IsPause) return;
            int err = 0;
            if (global.motion.Handle != (IntPtr)0)
            {
                IsUpZAxis(false);
                AxisParameter ap = new AxisParameter();
                ap.speed = speedY;
                global.motion.SetSpeed(nAxis, speedY, ref err);
                if (dirY != sdirY)
                {
                    sdirY = dirY;
                    global.motion.Move(nAxis, ap, (MotionDirection)sdirY, ref MoErr);

                }

                nAxis = global.CurrCut.AxisX;
                ap.speed = speedX;
                global.motion.SetSpeed(nAxis, speedX, ref err);
                if (dirX != sdirX)
                {
                    sdirX = dirX;
                    if (global.CurrPlat.PlatName == 2 && global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        global.motion.Move(nAxis, ap, (MotionDirection)(sdirX * -1), ref MoErr);
                    }
                    else
                    {
                        global.motion.Move(nAxis, ap, (MotionDirection)sdirX, ref MoErr);
                    }

                }
            }
            else
            {
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region CameraPopup窗口方法

        private void MillingCutterMarkLine_CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            Cb_MillingCutterMarkLine.Focusable = false;

            canvas.Children.Remove(lineV1);
            canvas.Children.Remove(lineV2);
            canvas.Children.Remove(lineH1);
            canvas.Children.Remove(lineH2);

            Thickness thickness = new Thickness(0, 0, 0, 0);
            lineV1.Margin = thickness;
            lineV1.Visibility = System.Windows.Visibility.Hidden;
            lineV1.StrokeThickness = 1;
            lineV1.Stroke = System.Windows.Media.Brushes.Red;
            lineV1.X1 = canvas.Width / 2 - global.MouseWidth / 2;
            lineV1.X2 = canvas.Width / 2 - global.MouseWidth / 2;
            lineV1.Y1 = 0;
            lineV1.Y2 = canvas.Height;
            Canvas.SetZIndex(lineV1, 18);

            thickness = new Thickness(0, 0, 0, 0);
            lineV2.Margin = thickness;
            lineV2.Visibility = System.Windows.Visibility.Hidden;
            lineV2.StrokeThickness = 1;
            lineV2.Stroke = System.Windows.Media.Brushes.Red;
            lineV2.X1 = canvas.Width / 2 + global.MouseWidth / 2;
            lineV2.X2 = canvas.Width / 2 + global.MouseWidth / 2;
            lineV2.Y1 = 0;
            lineV2.Y2 = canvas.Height;
            Canvas.SetZIndex(lineV2, 19);

            thickness = new Thickness(0, 0, 0, 0);
            lineH1.Margin = thickness;
            lineH1.Visibility = System.Windows.Visibility.Hidden;
            lineH1.StrokeThickness = 1;
            lineH1.Stroke = System.Windows.Media.Brushes.Red;
            lineH1.X1 = 0;
            lineH1.X2 = canvas.Width;
            lineH1.Y1 = canvas.Height / 2 - global.MouseHeight / 2;
            lineH1.Y2 = canvas.Height / 2 - global.MouseHeight / 2;
            Canvas.SetZIndex(lineH1, 20);

            thickness = new Thickness(0, 0, 0, 0);
            lineH2.Margin = thickness;
            lineH2.Visibility = System.Windows.Visibility.Hidden;
            lineH2.StrokeThickness = 1;
            lineH2.Stroke = System.Windows.Media.Brushes.Red;
            lineH2.X1 = 0;
            lineH2.X2 = canvas.Width;
            lineH2.Y1 = canvas.Height / 2 + global.MouseHeight / 2;
            lineH2.Y2 = canvas.Height / 2 + global.MouseHeight / 2;
            Canvas.SetZIndex(lineH2, 21);

            canvas.Children.Add(lineV1);
            canvas.Children.Add(lineV2);
            canvas.Children.Add(lineH1);
            canvas.Children.Add(lineH2);



            lineV1.Visibility = Visibility.Visible;
            lineV2.Visibility = Visibility.Visible;
            lineH1.Visibility = Visibility.Visible;
            lineH2.Visibility = Visibility.Visible;
        }

        private void MillingCutterMarkLine_CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            Cb_MillingCutterMarkLine.Focusable = false;
            lineV1.Visibility = Visibility.Hidden;
            lineV2.Visibility = Visibility.Hidden;
            lineH1.Visibility = Visibility.Hidden;
            lineH2.Visibility = Visibility.Hidden;
        }
        private void Bt_CameraPopupClose_Click(object sender, RoutedEventArgs e)
        {
            CameraPopup.IsOpen = false;
            Cb_Step.SelectedIndex = 0;
        }

        private int CameraStatus = 1;
        private void Bt_Camera_Click(object sender, RoutedEventArgs e)
        {
            Bt_Camera.Focusable = false;
            bool ToolChangeFlag = false;
            if (MainWindow.Infopage != null)
            {
                if (Common.Common.GetActualTypeName(MainWindow.Infopage).IndexOf("AutomaticTool") >= 0)
                {
                    ToolChangeFlag = true;
                }
            }

            var solidColorBrush = Bt_Camera.Background as SolidColorBrush;
            if (CameraStatus == 1)
            {
                CameraStatus = 2;
                Bt_Camera.Style = FindResource("ButtonStyle42") as Style;
                if (global.CurrPlat.PlatName == 1)
                {
                    global.LCut.MoveToCameraFocalDistance(true, ToolChangeFlag, ref MoErr);
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    global.RCut.MoveToCameraFocalDistance(true, ToolChangeFlag, ref MoErr);
                }

            }
            else
            {
                CameraStatus = 1;
                Bt_Camera.Style = FindResource("ButtonStyle40") as Style;
                if (global.CurrPlat.PlatName == 1)
                {
                    global.LCut.MoveToCameraFocalDistance(false, ToolChangeFlag, ref MoErr);
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    global.RCut.MoveToCameraFocalDistance(false, ToolChangeFlag, ref MoErr);
                }
            }
        }

        //检查是否需要抬升Z轴
        private void IsUpZAxis(bool isCheck)
        {
            if (isCheck)
            {
                if (Convert.ToSingle(Cb_Step.Text) > 0.5)
                {
                    goto START;
                }
                else
                {
                    return;
                }
            }

        START:
            //移动XY前先抬升Z轴到对焦位，Z2轴到安全位
            float cameraFocalDistance = 0;
            float pos = 0;
            float pos2 = 0;
            if (global.CurrPlat.PlatName == 1)
            {
                cameraFocalDistance = global.leftParameter.CameraFocalDistance;
            }
            else
            {
                cameraFocalDistance = global.rightParameter.CameraFocalDistance;
            }

            global.motion.GetPosition(global.CurrCut.AxisZ, ref pos, ref MoErr);
            if (global.CurrCut.AxisZ2 != -1)
            {
                global.motion.GetPosition(global.CurrCut.AxisZ2, ref pos2, ref MoErr);
            }
                
            if (Math.Abs(pos - cameraFocalDistance) > 0.1f)
            {
                global.motion.Move(global.CurrCut.AxisZ, cameraFocalDistance, true, ref MoErr);
                global.motion.WaitAxis(global.CurrCut.AxisZ, cameraFocalDistance, 0.1f, ref MoErr);
            }
            if (global.CurrCut.AxisZ2 != -1 && Math.Abs(pos2 - global.systemParameter.SafeZ2) > 0.1f)
            {
                global.motion.Move(global.CurrCut.AxisZ2, global.systemParameter.SafeZ2, true, ref MoErr);
                global.motion.WaitAxis(global.CurrCut.AxisZ2, global.systemParameter.SafeZ2, 0.1f, ref MoErr);
            }
        }

        private void Bt_XLeft_Click(object sender, RoutedEventArgs e)
        {

            int nAxis = global.CurrCut.AxisX;
            int dir = -1;

            if (global.motion.Handle != (IntPtr)0)
            {
                bool runstate = false;
                global.motion.IsStop(nAxis, ref runstate, ref MoErr);
                if (runstate)
                {
                    IsUpZAxis(true);

                    AxisParameter ap = new AxisParameter();
                    if (nAxis == global.systemParameter.iAxisX)
                    {
                        ap.speed = global.systemParameter.ManualSpeed_X;
                    }
                    else if (nAxis == global.systemParameter.iAxisX2)
                    {
                        ap.speed = global.systemParameter.ManualSpeed_X2;
                    }
                    else
                    {
                        ap.speed = 50;
                    }
                    if (global.CurrPlat.PlatName == 2 && global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        dir = dir * -1;
                    }
                    global.motion.Move(nAxis, ap, dir * Convert.ToSingle(Cb_Step.Text), false, ref MoErr);
                }
            }
            else
            {
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private void Bt_XRight_Click(object sender, RoutedEventArgs e)
        {

            int nAxis = global.CurrCut.AxisX;
            int dir = 1;
            if (global.motion.Handle != (IntPtr)0)
            {
                bool runstate = false;
                global.motion.IsStop(nAxis, ref runstate, ref MoErr);
                if (runstate)
                {
                    IsUpZAxis(true);

                    AxisParameter ap = new AxisParameter();
                    if (nAxis == global.systemParameter.iAxisX)
                    {
                        ap.speed = global.systemParameter.ManualSpeed_X;
                    }
                    else if (nAxis == global.systemParameter.iAxisX2)
                    {
                        ap.speed = global.systemParameter.ManualSpeed_X2;
                    }
                    else
                    {
                        ap.speed = 50;
                    }
                    if (global.CurrPlat.PlatName == 2 && global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        dir = dir * -1;
                    }
                    global.motion.Move(nAxis, ap, dir * Convert.ToSingle(Cb_Step.Text), false, ref MoErr);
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
            if (global.motion.Handle != (IntPtr)0)
            {
                bool runstate = false;
                global.motion.IsStop(nAxis, ref runstate, ref MoErr);
                if (runstate)
                {
                    IsUpZAxis(true);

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
            else
            {
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_YButton_Click(object sender, RoutedEventArgs e)
        {
            int nAxis = global.CurrPlat.DevParameter.AxisIndex;
            int dir = 1;
            if (global.motion.Handle != (IntPtr)0)
            {
                bool runstate = false;
                global.motion.IsStop(nAxis, ref runstate, ref MoErr);
                if (runstate)
                {
                    IsUpZAxis(true);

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
            else
            {
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_ZUp_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            global.CameraCanvasClick = true;
            int dir = -1;
            if (global.motion.Handle != (IntPtr)0)
            {
                bool runstate = false;
                int nAxis = global.CurrCut.AxisZ;
                if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                {
                    if (global.cutterType == CutterType.Saw)
                    {
                        nAxis = global.CurrCut.AxisZ2;
                    }
                }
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
                int nAxis = global.CurrCut.AxisZ;
                if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                {
                    if (global.cutterType == CutterType.Saw)
                    {
                        nAxis = global.CurrCut.AxisZ2;
                    }
                }
                global.motion.Stop(nAxis, ref MoErr, 2);
            }
            global.CameraCanvasClick = false;
        }

        private void Bt_ZDown_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            global.CameraCanvasClick = true;
            int dir = 1;
            if (global.motion.Handle != (IntPtr)0)
            {
                bool runstate = false;
                int nAxis = global.CurrCut.AxisZ;
                if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                {
                    if (global.cutterType == CutterType.Saw)
                    {
                        nAxis = global.CurrCut.AxisZ2;
                    }
                }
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
                int nAxis = global.CurrCut.AxisZ;
                if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                {
                    if (global.cutterType == CutterType.Saw)
                    {
                        nAxis = global.CurrCut.AxisZ2;
                    }
                }
                global.motion.Stop(nAxis, ref MoErr, 2);
            }
            global.CameraCanvasClick = false;
        }

        private void Slider_ExposureTime_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            try
            {
                if (Tb_ExposureTime != null)
                {
                    Tb_ExposureTime.Text = Slider_ExposureTime.Value.ToString("f0");
                }
            }
            catch
            {

            }
        }

        private void Tb_ExposureTime_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                //if (Tb_ExposureTime.Focusable)
                //{
                camera.ExposureTime = Convert.ToInt64(Tb_ExposureTime.Text);
                Slider_ExposureTime.Value = Convert.ToInt64(Tb_ExposureTime.Text);
                //}
            }
            catch
            { }
        }

        private void Slider_Saturation_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            try
            {
                //Tb_Similarity.Focusable = false;
                if (Slider_Saturation.Focusable && Tb_Saturation != null)
                {
                    camera.Saturation = Convert.ToInt64(Slider_Saturation.Value.ToString("f0"));
                    Tb_Saturation.Text = Slider_Saturation.Value.ToString("f0");
                }
            }
            catch
            { }
        }

        private void Slider_ContrastRotio_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            try
            {
                if (Tb_ContrastRotio != null)
                {
                    int err = 0;
                    camera.SetContrastRotio(Convert.ToUInt32(Slider_ContrastRotio.Value), ref err);
                    Tb_ContrastRotio.Text = Slider_ContrastRotio.Value.ToString("f0");
                }
            }
            catch
            { }
        }
        private void Btn_CameraFocalDistance_Click(object sender, RoutedEventArgs e)//修正当前Z轴位置为相机焦点位置
        {
            int err = 0;
            bool ToolChangeFlag = false;
            if (Common.Common.GetActualTypeName(MainWindow.Infopage).IndexOf("AutomaticTool") >= 0)
            {
                ToolChangeFlag = true;
            }
            if (MessageWindow.Show(canvas.Width, CameraPopupGrid.Height * 2 / 3, "", Lang.T("请确认是否修改相机焦距")) == true)
            {
                float curpos = 0;
                int nAxis = global.CurrCut.AxisZ;
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                if (global.CurrPlat.PlatName == 1)
                {
                    if (ToolChangeFlag)
                    {
                        global.systemParameter.LeftCutterTestFocalDistance = curpos;
                    }
                    else
                    {
                        global.leftParameter.CameraFocalDistance = curpos;//相机焦点位置
                        global.systemParameter.DefaultFocusPosition = curpos;

                    }
                    Common.Common.SaveProductData(true);
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    if (ToolChangeFlag)
                    {
                        global.systemParameter.RightCutterTestFocalDistance = curpos;
                    }
                    else
                    {
                        if (global.RCut != null)
                        {
                            global.rightParameter.CameraFocalDistance = curpos;//相机焦点位置
                            global.systemParameter.RightDefaultFocusPosition = curpos;
                        }
                        else
                        {
                            if (global.leftParameter.CameraFocalDistance == 0)
                            {
                                global.leftParameter.CameraFocalDistance = curpos;
                            }
                            global.rightParameter.CameraFocalDistance = global.leftParameter.CameraFocalDistance;
                        }
                    }

                    Common.Common.SaveProductData(false);
                }
                Common.Common.SaveSystemData();

            }
        }
        #endregion

        //public void Camera1ThreadFun()
        //{
        //    STOP = false;

        //    while (!STOP)
        //    {
        //        try
        //        {
        //            if (global.Shot)
        //            {
        //                Thread.Sleep(30);
        //                continue;
        //            }
        //            Bitmap ho_Image;
        //            camera.GrabOneImage(out ho_Image);

        //            if (ho_Image != null)
        //            {
        //                this.Dispatcher.BeginInvoke(new Action(() =>
        //                {
        //                   // img.Source = Common.Common.ToBitmapSource(ho_Image);
        //                    DisplayFrame(ho_Image);


        //                    ho_Image.Dispose();
        //                }));
        //            }
        //            Thread.Sleep(30);
        //        }
        //        catch (Exception ex) { }
        //    }
        //}


        public void DisplayFrame(System.Drawing.Bitmap frame)
        {
            if (frame == null) return;
            int width = frame.Width;
            int height = frame.Height;
            if (width <= 0 || height <= 0) return;

            // 同步实际帧尺寸到全局相机视野像素宽高，防止默认值与实际分辨率不匹配造成中心与比例偏移
            if (global.CameraView_Width != width || global.CameraView_Height != height)
            {
                global.CameraView_Width = width;
                global.CameraView_Height = height;
                ReSetCursor();
            }

            // 首次或切换分辨率不同的相机时重建 WriteableBitmap
            if (!_inited || _wbmp == null || _wbmp.PixelWidth != width || _wbmp.PixelHeight != height)
            {
                _wbmp = new WriteableBitmap(
                    width, height, 96, 96,
                    PixelFormats.Bgr24,    // 匹配 Bitmap 像素格式
                    null);
                img.Source = _wbmp;
                _inited = true;
            }

            // 后续每帧：只更新像素，不重建 Source
            var rect = new System.Drawing.Rectangle(0, 0, width, height);
            var bmpData = frame.LockBits(rect,
                System.Drawing.Imaging.ImageLockMode.ReadOnly,
                System.Drawing.Imaging.PixelFormat.Format24bppRgb);

            try
            {
                // 直接写入 WriteableBitmap，无需经过 BitmapSource 中间层
                _wbmp.WritePixels(
                    new Int32Rect(0, 0, width, height),
                    bmpData.Scan0,
                    bmpData.Stride * height,
                    bmpData.Stride);
            }
            finally
            {
                frame.UnlockBits(bmpData);
            }
        }

        //public bool GetHobjectImage(ref Bitmap ho_RetrunImage)
        //{
        //    try
        //    {
        //        Thread.Sleep(SystemCofigXml.findMarkWait);
        //        global.Shot = true;
        //        Thread.Sleep(40);
        //        Bitmap ho_Image;
        //        camera.GrabOneImage(out ho_Image);
        //        if (ho_Image == null)
        //        {
        //            global.Shot = false;
        //            return false;
        //        }
        //        ho_RetrunImage = (Bitmap)ho_Image.Clone();
        //        if (ho_Image != null)
        //        {
        //            ho_Image.Dispose();
        //           
        //        }
        //        global.Shot = false;
        //    }
        //    catch { }
        //    return true;
        //}

        public bool GetHobjectImage(int index, ref Bitmap ho_RetrunImage)
        {
            try
            {
                Thread.Sleep(global.systemParameter.MarkDelay);//这个延时不能取消 要改成可配置的 
                //停止自动抓图占用相机资源
                global.Shot = true;
                Thread.Sleep(40);
                Bitmap ho_Image = null;
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    if (index == 1)
                    {
                        global.cameraOne.GrabOneImage(out ho_Image);
                    }
                    else
                    {
                        global.cameraTwo.GrabOneImage(out ho_Image);
                    }

                }
                else
                {
                    camera.GrabOneImage(out ho_Image);
                }
                if (ho_Image == null)
                {
                    return false;
                }
                ho_RetrunImage = (Bitmap)ho_Image.Clone();
                ho_Image.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                MyLog.ErrLog("GetHobjectImage ERR:" + ex);
                return false;
            }
            finally
            {
                global.Shot = false;
            }
        }

        public void SetrectPos(PointF pointF)
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                Canvas.SetLeft(rect, pointF.X - rect.Width / 2);
                Canvas.SetTop(rect, pointF.Y - rect.Height / 2);
            }));
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            int MoErr = 0;
            if (global.systemParameter.EnableRingLightLeft)
            {
                if (global.systemIO.Output.Light.enable)
                {
                    global.motion.SetOutput(global.systemIO.Output.Light.index, 0, ref MoErr);
                }
            }

            //global.motion.SetOutput(global.systemIO.Output.Light.index, 0, ref MoErr);
            if (global.systemParameter.EnableRingLightRight)
            {
                if (global.systemIO.Output.Light2.enable)
                {
                    global.motion.SetOutput(global.systemIO.Output.Light2.index, 0, ref MoErr);
                }
            }

            if (global.systemParameter.EnableCoaxialLightLeft)
            {
                if (global.systemIO.Output.Light3.enable)
                {
                    global.motion.SetOutput(global.systemIO.Output.Light3.index, 0, ref MoErr);
                }
            }

            if (global.systemParameter.EnableCoaxialLightRight)
            {
                if (global.systemIO.Output.Light4.enable)
                {
                    global.motion.SetOutput(global.systemIO.Output.Light4.index, 0, ref MoErr);
                }
            }
            STOP = true;
            ShowFlag = false;
            canvas.Children.Remove(lineV);
            canvas.Children.Remove(lineH);
            canvas.Children.Remove(lineD);
            canvas.Children.Remove(lineV1);
            canvas.Children.Remove(lineV2);
            canvas.Children.Remove(lineH1);
            canvas.Children.Remove(lineH2);
        }

        public void SetrectVisiblity(bool flag)
        {
            if (flag)
            {
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    //CameraChange(1);
                    Canvas.SetLeft(rect, canvas.Width / 2 - rect.Width / 2);
                    Canvas.SetTop(rect, canvas.Height / 2 - rect.Height / 2);
                    rect.Visibility = Visibility.Visible;
                }));
            }
            else
            {
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    rect.Visibility = Visibility.Hidden;
                }));
            }
        }
        public void Setrect1Visiblity(bool flag)
        {
            if (flag)
            {
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    Canvas.SetLeft(rect1, canvas.Width / 2 - rect1.Width / 2);
                    Canvas.SetTop(rect1, canvas.Height / 2 - rect1.Height / 2);

                    rect1.Visibility = Visibility.Visible;
                    if (global.systemParameter.spindlesType == SpindlesType.Saw)
                    {
                        //rect1.Visibility = Visibility.Hidden;
                    }
                }));
            }
            else
            {
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    rect1.Visibility = Visibility.Hidden;
                }));
            }
        }
        //public void CameraSwitch(bool flag)
        //{
        //    if (flag == true && ShowFlag == false)
        //    {
        //        ReSetCursor();
        //        ShowFlag = true;
        //        Thread Camera1Thread = new Thread(new ThreadStart(Camera1ThreadFun));
        //        Camera1Thread.IsBackground = true;
        //        Camera1Thread.Start();
        //    }
        //    else
        //    {
        //        STOP = true;
        //        ShowFlag = false;
        //    }
        //}

        // 增加volatile，保证多线程立即可见
        public static volatile bool STOP = false;
        private volatile bool ShowFlag = false;
        private Thread Camera1Thread = null; // 保存线程实例，用于等待退出
        // 单帧背压标志：0=空闲，1=上一帧仍在UI渲染队列中（新帧直接丢弃，防止内存暴涨）
        private int _isFramePending = 0;
        /// <summary>
        /// 打开/关闭相机画面
        /// </summary>
        public void CameraSwitch(bool flag)
        {
            if (flag == true && ShowFlag == false)
            {
                //ReSetCursor();
                //ShowFlag = true;
                //STOP = false;
                //Camera1Thread = new Thread(new ThreadStart(Camera1ThreadFun));
                //Camera1Thread.IsBackground = true;
                //Camera1Thread.Start();
                // 若上次停止时旧线程未及时退出，先等一下避免双抓图线程并发
                if (Camera1Thread != null && Camera1Thread.IsAlive)
                {
                    STOP = true;
                    Camera1Thread.Join(500);
                }
                ReSetCursor();
                Interlocked.Exchange(ref _isFramePending, 0);
                ShowFlag = true;
                STOP = false;
                Camera1Thread = new Thread(new ThreadStart(Camera1ThreadFun));
                Camera1Thread.IsBackground = true;
                Camera1Thread.Start();
            }
            else
            {
                // 请求停止
                STOP = true;
                ShowFlag = false;
                // 等待摄像线程安全退出，防止多线程并发
                if (Camera1Thread != null && Camera1Thread.IsAlive)
                {
                    Camera1Thread.Join(500); // 最多等待500ms，避免卡死主线程
                }
                Camera1Thread = null;
                Interlocked.Exchange(ref _isFramePending, 0);
            }
        }

        public void Camera1ThreadFun()
        {
            //STOP = false;
            //while (!STOP)
            //{
            //    Bitmap ho_Image = null;
            //    try
            //    {
            //        if (global.Shot)
            //        {
            //            Thread.Sleep(30);
            //            continue;
            //        }
            //        bool grabOk = camera.GrabOneImage(out ho_Image);
            //        if (grabOk && ho_Image != null)
            //        {
            //            // ==========重点：拷贝一份用于UI显示，原图立刻释放，不要放到UI回调Dispose==========
            //            Bitmap copyBmp = new Bitmap(ho_Image);
            //            ho_Image.Dispose();
            //            ho_Image = null;

            //            // UI只使用拷贝出来的副本
            //            this.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
            //            {
            //                try
            //                {
            //                    DisplayFrame(copyBmp);
            //                }
            //                finally
            //                {
            //                    copyBmp.Dispose(); // UI层用完副本再释放
            //                }
            //            }));
            //        }
            //        Thread.Sleep(30);
            //    }
            //    catch (Exception ex)
            //    {
            //        MyLog.ErrLog(" ERR:" + ex);
            //    }
            //    finally
            //    {
            //        // 异常场景兜底释放原图
            //        ho_Image?.Dispose();
            //    }
            //}


            STOP = false;
            while (!STOP)
            {
                Bitmap ho_Image = null;
                try
                {
                    if (global.Shot)
                    {
                        Thread.Sleep(30);
                        continue;
                    }
                    bool grabOk = camera.GrabOneImage(out ho_Image);
                    if (grabOk && ho_Image != null)
                    {
                        // 若上一帧尚未渲染完成，直接丢弃当前帧，防止 Dispatcher 队列积压 GB 级 Bitmap
                        if (this.Dispatcher.HasShutdownStarted || this.Dispatcher.HasShutdownFinished
                          || Interlocked.CompareExchange(ref _isFramePending, 1, 0) != 0)
                        {

                            ho_Image.Dispose();
                            ho_Image = null;
                        }
                        else
                        {
                            // 若已是 24bpp 直接交由 UI 消费（零拷贝）；否则一次性转 24bpp，避免 32bpp->24bpp 双重转换
                            Bitmap copyBmp;
                            if (ho_Image.PixelFormat == System.Drawing.Imaging.PixelFormat.Format24bppRgb)
                            {

                                copyBmp = ho_Image;
                                ho_Image = null;
                            }
                            else
                            {

                                var rect = new System.Drawing.Rectangle(0, 0, ho_Image.Width, ho_Image.Height);
                                copyBmp = ho_Image.Clone(rect, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
                                ho_Image.Dispose();
                                ho_Image = null;
                            }


                            var op = this.Dispatcher.BeginInvoke(DispatcherPriority.Render, new Action(() =>
                            {
                                try
                                {
                                    DisplayFrame(copyBmp);
                                }
                                finally
                                {
                                    copyBmp.Dispose();
                                    Interlocked.Exchange(ref _isFramePending, 0);
                                }
                            }));
                            if (op.Status == DispatcherOperationStatus.Aborted)
                            {
                                copyBmp.Dispose();
                                Interlocked.Exchange(ref _isFramePending, 0);
                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    MyLog.ErrLog(" ERR:" + ex);
                    Thread.Sleep(200); // 相机异常时降频，防止 100% CPU 死循环狂刷日志
                }
                finally
                {
                    // 异常场景兜底释放原图
                    ho_Image?.Dispose();
                }
                Thread.Sleep(30); // 放在 try 外层，保证任何路径都休眠
            }
        }


        public void SetDirecBtnVisual(bool Flag)
        {
            if (Flag)
            {
                Bt_TopAdd.Visibility = Visibility.Visible;
                Bt_TopReduce.Visibility = Visibility.Visible;
                Bt_ButtonAdd.Visibility = Visibility.Visible;
                Bt_ButtonReduce.Visibility = Visibility.Visible;
                Bt_LeftAdd.Visibility = Visibility.Visible;
                Bt_LeftReduce.Visibility = Visibility.Visible;
                Bt_RightAdd.Visibility = Visibility.Visible;
                Bt_RightReduce.Visibility = Visibility.Visible;
            }
            else
            {
                Bt_TopAdd.Visibility = Visibility.Hidden;
                Bt_TopReduce.Visibility = Visibility.Hidden;
                Bt_ButtonAdd.Visibility = Visibility.Hidden;
                Bt_ButtonReduce.Visibility = Visibility.Hidden;
                Bt_LeftAdd.Visibility = Visibility.Hidden;
                Bt_LeftReduce.Visibility = Visibility.Hidden;
                Bt_RightAdd.Visibility = Visibility.Hidden;
                Bt_RightReduce.Visibility = Visibility.Hidden;
            }
        }

        public void ReSetCursor()
        {
            int platName = global.CurrPlat != null ? global.CurrPlat.PlatName : 1;
            UpdateCutterOverlay(platName);
        }

        private void UpdateCutterOverlay(int platName)
        {
            try
            {
                if (ResolutionX <= 0 || ResolutionY <= 0 || global.CameraView_Width <= 0 || global.CameraView_Height <= 0)
                {
                    return;
                }
                double borderW = MainWindow.mainWindow.CameraBorder.Width;
                double borderH = MainWindow.mainWindow.CameraBorder.Height;
                if (double.IsNaN(borderW) || borderW <= 0) borderW = canvas.Width;
                if (double.IsNaN(borderH) || borderH <= 0) borderH = canvas.Height;

                if (global.systemParameter.spindlesType == SpindlesType.Saw)
                {
                    global.MouseWidth = 300;
                    global.MouseHeight = global.systemParameter.SawThickness * borderH / (ResolutionY * global.CameraView_Height);
                }
                else
                {
                    if (platName == 1)
                    {
                        global.MouseWidth = global.leftParameter.CutterDiameter * borderW / (ResolutionX * global.CameraView_Width);
                        global.MouseHeight = global.leftParameter.CutterDiameter * borderH / (ResolutionY * global.CameraView_Height);
                    }
                    else
                    {
                        global.MouseWidth = global.rightParameter.CutterDiameter * borderW / (ResolutionX * global.CameraView_Width);
                        global.MouseHeight = global.rightParameter.CutterDiameter * borderH / (ResolutionY * global.CameraView_Height);
                    }
                }

                rect2.Width = global.MouseWidth;
                rect2.Height = global.MouseHeight;
                ellipse.Width = global.MouseWidth;
                ellipse.Height = global.MouseHeight;
                Canvas.SetLeft(rect2, canvas.Width / 2 - rect2.Width / 2);
                Canvas.SetTop(rect2, canvas.Height / 2 - rect2.Height / 2);
                Canvas.SetLeft(ellipse, canvas.Width / 2 - ellipse.Width / 2);
                Canvas.SetTop(ellipse, canvas.Height / 2 - ellipse.Height / 2);

                lineV1.X1 = canvas.Width / 2 - global.MouseWidth / 2;
                lineV1.X2 = canvas.Width / 2 - global.MouseWidth / 2;
                lineV2.X1 = canvas.Width / 2 + global.MouseWidth / 2;
                lineV2.X2 = canvas.Width / 2 + global.MouseWidth / 2;
                lineH1.Y1 = canvas.Height / 2 - global.MouseHeight / 2;
                lineH1.Y2 = canvas.Height / 2 - global.MouseHeight / 2;
                lineH2.Y1 = canvas.Height / 2 + global.MouseHeight / 2;
                lineH2.Y2 = canvas.Height / 2 + global.MouseHeight / 2;

                //Bitmap bitmap = new Bitmap(Math.Max(1, (int)Math.Round(global.MouseWidth)), Math.Max(1, (int)Math.Round(global.MouseHeight)), System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                //SetCursor(bitmap);
                using (Bitmap bitmap = new Bitmap(Math.Max(1, (int)Math.Round(global.MouseWidth)), Math.Max(1, (int)Math.Round(global.MouseHeight)), System.Drawing.Imaging.PixelFormat.Format32bppArgb))
                   {
                    SetCursor(bitmap);
                     }

                if (global.systemParameter.spindlesType == SpindlesType.Saw)
                {
                    ellipse.Visibility = Visibility.Hidden;
                    rect1.Visibility = Visibility.Hidden;
                }
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
            }
        }

        public static void Close()
        {
            Common.Common.CloseAllLed();
            STOP = true;
        }

        private void Btn_Grage_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Bitmap ho_Image = null;
                GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
                string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image");
                if (!Directory.Exists(path))
                {
                    DirectoryInfo directoryInfo = new DirectoryInfo(path);
                    directoryInfo.Create();
                }
                ho_Image.Save(System.IO.Path.Combine(path, "image.bmp"));
                // HOperatorSet.WriteImage(ho_Image, "bmp", 0, "ho_Image1.bmp");
                //MessageBox.Show("抓图成功");
            }
            catch
            {

            }
        }

        private void Btn_SaveLight_Click(object sender, RoutedEventArgs e)
        {
            SaveLight();
        }

        public void SaveLight()
        {
            try
            {
                switch (global.currentPage)
                {
                    case CurrentPage.ParaPositionPage:
                        global.systemParameter.LightFunction3 = camera.ExposureTime;
                        if (global.CurrPlat.PlatName == 1)
                        {
                            global.leftParameter.LightFunction3 = camera.ExposureTime;
                        }
                        else if (global.CurrPlat.PlatName == 2)
                        {
                            global.rightParameter.LightFunction3 = camera.ExposureTime;
                        }
                        break;
                    case CurrentPage.ProgramPage:
                        global.systemParameter.LightFunction4 = camera.ExposureTime;
                        if (global.CurrPlat.PlatName == 1)
                        {
                            global.leftParameter.LightFunction4 = camera.ExposureTime;
                        }
                        else if (global.CurrPlat.PlatName == 2)
                        {
                            global.rightParameter.LightFunction4 = camera.ExposureTime;
                        }
                        break;
                    case CurrentPage.SimulatedPage:
                        global.systemParameter.LightFunction5 = camera.ExposureTime;
                        if (global.CurrPlat.PlatName == 1)
                        {
                            global.leftParameter.LightFunction5 = camera.ExposureTime;
                        }
                        else if (global.CurrPlat.PlatName == 2)
                        {
                            global.rightParameter.LightFunction5 = camera.ExposureTime;
                        }
                        break;
                    case CurrentPage.WorkingHeightPage:
                        global.systemParameter.LightFunction6 = camera.ExposureTime;
                        if (global.CurrPlat.PlatName == 1)
                        {
                            global.leftParameter.LightFunction6 = camera.ExposureTime;
                        }
                        else if (global.CurrPlat.PlatName == 2)
                        {
                            global.rightParameter.LightFunction6 = camera.ExposureTime;
                        }
                        break;
                    case CurrentPage.CenterCorrectionPage:
                        global.systemParameter.LightFunction7 = camera.ExposureTime;
                        if (global.CurrPlat.PlatName == 1)
                        {
                            global.leftParameter.LightFunction7 = camera.ExposureTime;
                        }
                        else if (global.CurrPlat.PlatName == 2)
                        {
                            global.rightParameter.LightFunction7 = camera.ExposureTime;
                        }
                        break;
                    case CurrentPage.resolutionComputePage:
                    case CurrentPage.LaserWorkHeightSetPage:
                        global.systemParameter.LightResolutionCompute = camera.ExposureTime;
                        if (global.CurrPlat.PlatName == 1)
                        {
                            global.leftParameter.LightResolutionCompute = camera.ExposureTime;
                        }
                        else if (global.CurrPlat.PlatName == 2)
                        {
                            global.rightParameter.LightResolutionCompute = camera.ExposureTime;
                        }
                        break;
                    case CurrentPage.SetBasicMarkStylePage:
                        global.systemParameter.LightBasicMarkStyleAcquisition = camera.ExposureTime;
                        if (global.CurrPlat.PlatName == 1)
                        {
                            global.leftParameter.LightBasicMarkStyleAcquisition = camera.ExposureTime;
                        }
                        else if (global.CurrPlat.PlatName == 2)
                        {
                            global.rightParameter.LightBasicMarkStyleAcquisition = camera.ExposureTime;
                        }
                        break;
                    case CurrentPage.AutomaticToolChangePage:
                        global.systemParameter.LightTargetSet = camera.ExposureTime;
                        if (global.CurrPlat.PlatName == 1)
                        {
                            global.leftParameter.LightTargetSet = camera.ExposureTime;
                        }
                        else if (global.CurrPlat.PlatName == 2)
                        {
                            global.rightParameter.LightTargetSet = camera.ExposureTime;
                        }
                        break;

                }
                //Common.Common.SaveSystemData();
                //Common.Common.SaveProductData(true);
                //if (global.IsDoublePlat)
                //{
                //    Common.Common.SaveProductData(false);
                //}
            }
            catch
            {

            }
        }

        private void Btn_RLeft_Click(object sender, RoutedEventArgs e)
        {

            int nAxis = global.CurrCut.AxisR;
            if (nAxis != -1)
            {
                float pos = Convert.ToSingle(Cb_Step.Text);
                if (pos > 0.5)
                {
                    pos = 0.5f;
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
            int nAxis = global.CurrCut.AxisR;
            if (nAxis != -1)
            {
                float pos = Convert.ToSingle(Cb_Step.Text);
                if (pos > 0.5)
                {
                    pos = 0.5f;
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

        /// <summary>
        /// 禁用相机轴辅助运动功能
        /// </summary>
        public void DisableCameraPopup()
        {
            if (MainWindow.cameraPage.CameraPopup.IsOpen)
            {
                MainWindow.cameraPage.Bt_XLeft.Focusable = false;
                MainWindow.cameraPage.Bt_XRight.Focusable = false;
                MainWindow.cameraPage.Btn_RLeft.Focusable = false;
                MainWindow.cameraPage.Btn_RRight.Focusable = false;
                MainWindow.cameraPage.Bt_YButton.Focusable = false;
                MainWindow.cameraPage.Bt_YTop.Focusable = false;
                MainWindow.cameraPage.Bt_ZUp.Focusable = false;
                MainWindow.cameraPage.Bt_ZDown.Focusable = false;
                MainWindow.cameraPage.Bt_Camera.Focusable = false;
                MainWindow.cameraPage.Btn_CameraFocalDistance.Focusable = false;
                MainWindow.cameraPage.Btn_Grage.Focusable = false;
                MainWindow.cameraPage.Btn_SaveLight.Focusable = false;
                MainWindow.mainWindow.LeftDataGrid.Focusable = true;
            }
        }

        private void Cb_EnableCursor_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_EnableCursor.IsFocused)
            {
                EnableCursor = true;
                Tb_Cursor.Visibility = Visibility.Visible;
            }
        }

        private void Cb_EnableCursor_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Cb_EnableCursor.IsFocused)
            {
                EnableCursor = false;
                Tb_Cursor.Visibility = Visibility.Hidden;
            }
        }

        private void Rb_CameraOne_Checked(object sender, RoutedEventArgs e)
        {
            if (Rb_CameraOne.Focusable)
            {
                global.Shot = true;
                Rb_CameraTwo.IsChecked = false;
                CameraChange(1);
                global.Shot = false;

            }
        }

        private void Rb_CameraTwo_Checked(object sender, RoutedEventArgs e)
        {
            if (Rb_CameraTwo.Focusable)
            {
                global.Shot = true;
                Rb_CameraOne.IsChecked = false;
                CameraChange(2);
                global.Shot = false;

            }
        }

        private void MenuItem_CameraPopup_Click(object sender, RoutedEventArgs e)
        {

            CameraPopup.VerticalOffset = -canvas.Height;
            CameraPopup.HorizontalOffset = canvas.Width;
            CameraPopupGrid.Width = canvas.Width * 1.2 / 2;
            CameraPopupGrid.Height = canvas.Height * 0.9;
            CameraPopup.IsOpen = true;
            Slider_ExposureTime.Value = camera.ExposureTime;
            Tb_ExposureTime.Text = Slider_ExposureTime.Value.ToString("f0");
        }

        /// <summary>
        /// 设置控件宽高度
        /// </summary>
        /// <param name="rect">控件</param>
        /// <param name="width">变化宽度</param>
        /// <param name="height">变化高度</param>
        /// <param name="wLimit">限定最小宽</param>
        /// <param name="hLimt">限定最小高</param>
        /// <param name="wUplimit">限定最大宽</param>
        /// <param name="hUplimit">限定最大高</param>
        private void SetRectValue(Shape shape, int width, int height, int wLimit = 10, int hLimt = 10, int wUplimit = 400, int hUplimit = 400)
        {
            //控件名称
            //如果rect.width+width<wLimit  rect.width=wLimit
            //如果rect.height+height<hLimt  rect.height=hLimt
            //如果rect.height+height>hUplimit  rect.height=hUplimit
            //如果rect.width+width>wUplimit  rect.width=wUplimit
            //否则  rect.width=NewWith
            //否则  rect.height=NewHeight

            wUplimit = (int)canvas.Width - 10;
            hUplimit = (int)canvas.Height - 10;
            Console.WriteLine(shape.Name);
            if (shape == null)
            {
                return;
            }
            double NewWith = shape.Width + width;
            double NewHeight = shape.Height + height;
            if (NewWith < wLimit)
            {
                NewWith = wLimit;
            }
            else if (NewWith > wUplimit)
            {
                NewWith = wUplimit;
            }
            if (NewHeight < hLimt)
            {
                NewHeight = hLimt;
            }
            else if (NewHeight > hUplimit)
            {
                NewHeight = hUplimit;
            }
            shape.Width = NewWith;
            shape.Height = NewHeight;
        }

        private void Bt_ZDown_Click(object sender, RoutedEventArgs e)
        {

        }
        /// <summary>
        /// 保存视觉参数
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
    }
}
