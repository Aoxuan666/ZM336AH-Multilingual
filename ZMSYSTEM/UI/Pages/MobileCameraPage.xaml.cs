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
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;

namespace ZMSYSTEM.UI.Pages
{
    /// <summary>
    /// CameraPage.xaml 的交互逻辑
    /// </summary>
    public partial class MobileCameraPage : Page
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
        public static bool STOP = false;
        public double Score;
        public PointF BaseMarkPoint;
        public int MoErr;
        private bool ShowFlag = false;
        public bool EnableCursor = false;
        public static bool bIsCaputreImage = false;
        #region 相机窗口新增
        private Line lineD = new Line();
        public Line lineV = new Line();
        public Line lineH = new Line();
        private Line lineV1 = new Line();
        private Line lineV2 = new Line();
        private Line lineH1 = new Line();
        private Line lineH2 = new Line();

        public long orgExposureTime;
        public long orgSaturation;
        public float orgGamma;
        private ICamera camera = null;



        #endregion

        public MobileCameraPage()
        {
            ResolutionX = global.systemParameter.ResolutionX;
            ResolutionY = global.systemParameter.ResolutionY;
            camera = global.cameraThree;
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {

                #region 相机窗口新增
                canvas.Width = MainWindow.mainWindow.CameraBorder.Width;
                canvas.Height = MainWindow.mainWindow.CameraBorder.Height;


                    double MouseWidth = ResolutionX * global.CameraView_Width;
                    double MouseHeight = ResolutionY * global.CameraView_Height;
                    if (MouseWidth == 0 || MouseHeight == 0)
                    {
                        throw new ArgumentException($"相机视野参数错误！除数为0");
                    }
                    //这里要修改
                global.MouseWidth = global.systemParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Width / (ResolutionX * global.CameraView_Width);
                global.MouseHeight = global.systemParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Height / (ResolutionY * global.CameraView_Height);

                Bitmap bitmap = new Bitmap(Math.Max(1, (int)Math.Round(global.MouseWidth)), Math.Max(1, (int)Math.Round(global.MouseHeight)), System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                SetCursor(bitmap);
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

                Canvas.SetZIndex(rect1, 5);
                Canvas.SetZIndex(rect, 6);
                Canvas.SetZIndex(rect2, 16);
                Canvas.SetZIndex(ellipse, 17);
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
                lineD.Visibility = Visibility.Hidden;
                Tb_Cursor.Visibility = Visibility.Hidden;

                rect1.Visibility = Visibility.Hidden;
                ellipse1.Visibility = Visibility.Hidden;
                Slider_ExposureTime.Value = camera.ExposureTime;
                camera.SaturationEnable = true;
                Slider_Saturation.Value = camera.Saturation;
                camera.GammaEnable = true;
                uint value = 0;
                int err = 0;
                camera.GetContrastRotio(ref value, ref err);
                Slider_ContrastRotio.Value = value;
                orgExposureTime = camera.ExposureTime;
                orgSaturation = camera.Saturation;
                orgGamma = camera.Gamma;
                if (global.systemParameter.iAxisMR != -1)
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
                Common.Common.EnvironmentLights(Common.Common.CARR_NAME,true);
            
                #endregion
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
            }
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
                        MouseWidth = 300;
                        MouseHeight = (int)(global.systemParameter.SawThickness * MainWindow.mainWindow.CameraBorder.Height / (global.systemParameter.ResolutionY * global.CameraView_Height));

                    }
                    else
                    {
                        //90°
                        MouseWidth = (int)(global.systemParameter.SawThickness * MainWindow.mainWindow.CameraBorder.Width / (global.systemParameter.ResolutionX * global.CameraView_Width));
                        MouseHeight = 300;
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

      
       

     
        #endregion

        private void canvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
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
                    var timer2 = (System.Timers.Timer)element.Tag;
                    timer2.Stop();
                    timer2.Dispose();
                    UIElement_Click(element, e);
                })));
                timer.Start();
                element.Tag = timer;
            }
        }
        private void canvas_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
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

                                MouseMoveXY(global.systemParameter.iAxisMY, speedX, speedY, dirX, dirY);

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

                                MouseMoveXY(global.systemParameter.iAxisMY, speedX, speedY, dirX, dirY);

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
        private void canvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (TEP != -1)
            {
                TEP = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    global.motion.Stop(global.systemParameter.iAxisMX, ref MoErr, 2);
                    global.motion.Stop(global.systemParameter.iAxisMY, ref MoErr, 2);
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
        }

        private void canvas_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (TEP != -1)
            {
                TEP = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    global.motion.Stop(global.systemParameter.iAxisMX, ref MoErr, 2);
                    global.motion.Stop(global.systemParameter.iAxisMY, ref MoErr, 2);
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
        }

        private void UIElement_Click(object sender, MouseButtonEventArgs e)
        {
            targetElement = Mouse.DirectlyOver as UIElement;
            System.Windows.Point point = rect.TranslatePoint(new System.Windows.Point(), canvas);
            startPoint = e.GetPosition(canvas);
            if (rect.Visibility == Visibility.Visible && (Math.Abs(startPoint.X - point.X) < 10 || Math.Abs(startPoint.X - point.X - rect.Width) < 10 || Math.Abs(startPoint.Y - point.Y) < 10 || Math.Abs(startPoint.Y - point.Y - rect.Height) < 10))
                targetElement = rect;
            Type t = targetElement.GetType();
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
                                MouseDownXY(global.systemParameter.iAxisMY, speedX, speedY);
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
                                MouseDownXY(global.systemParameter.iAxisMY, speedX, speedY);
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
                            MouseDownXY(global.systemParameter.iAxisMY, speedX, speedY);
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
                            MouseDownXY(global.systemParameter.iAxisMY, speedX, speedY);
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
        private void UIElement_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            //铣刀锯片一体机时逻辑要修改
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
                int[] axislist = { global.systemParameter.iAxisMX, global.systemParameter.iAxisMY };
                float[] poslist = { dstActX, dstActY };
                global.motion.InterpolationMove(axislist.Length, axislist, poslist, parameter, false, ref MoErr);

            }
        }
        private void MouseDownXY(int nAxis, float speedX, float speedY)
        {
            if (global.motion.Handle != (IntPtr)0)
            {
                IsUpZAxis(false);

                AxisParameter ap = new AxisParameter();
                ap.speed = speedY;
                global.motion.Move(nAxis, ap, (MotionDirection)sdirY, ref MoErr);

                nAxis = global.systemParameter.iAxisMX;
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

                nAxis = global.systemParameter.iAxisMX;
                ap.speed = speedY;
                global.motion.SetSpeed(nAxis, speedX, ref err);
                if (dirX != sdirX)
                {
                    sdirX = dirX;

                    global.motion.Move(nAxis, ap, (MotionDirection)sdirX, ref MoErr);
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
            //float pos2 = 0;

            cameraFocalDistance = global.leftParameter.MobileCameraFocalDistance;

            global.motion.GetPosition(global.systemParameter.iAxisMZ, ref pos, ref MoErr);

            if (Math.Abs(pos - cameraFocalDistance) > 0.1f)
            {
                global.motion.Move(global.systemParameter.iAxisMZ, cameraFocalDistance, true, ref MoErr);
                global.motion.WaitAxis(global.systemParameter.iAxisMZ, cameraFocalDistance, 0.1f, ref MoErr);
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
                    IsUpZAxis(true);

                    AxisParameter ap = new AxisParameter();

                    ap.speed = global.systemParameter.ManualSpeed_MX;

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

            int nAxis = global.systemParameter.iAxisMX;
            int dir = 1;
            if (global.motion.Handle != (IntPtr)0)
            {
                bool runstate = false;
                global.motion.IsStop(nAxis, ref runstate, ref MoErr);
                if (runstate)
                {
                    IsUpZAxis(true);

                    AxisParameter ap = new AxisParameter();

                    ap.speed = global.systemParameter.ManualSpeed_MX;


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

            int nAxis = global.systemParameter.iAxisMY;
            int dir = -1;
            if (global.motion.Handle != (IntPtr)0)
            {
                bool runstate = false;
                global.motion.IsStop(nAxis, ref runstate, ref MoErr);
                if (runstate)
                {
                    IsUpZAxis(true);

                    AxisParameter ap = new AxisParameter();

                    ap.speed = global.systemParameter.ManualSpeed_MY;

                    global.motion.Move(nAxis, ap, dir * Convert.ToSingle(Cb_Step.Text), false, ref MoErr);
                }
            }
            else
            {
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 照明灯
        /// </summary>      
        public void EnvironmentLights(bool status)
        {
            int MoErr = 0;
            if (status)
                global.motion.SetOutput(global.systemIO.Output.Light5.index, 1, ref MoErr);
            else
                global.motion.SetOutput(global.systemIO.Output.Light5.index, 0, ref MoErr);

        }

        private void Bt_YButton_Click(object sender, RoutedEventArgs e)
        {
            int nAxis = global.systemParameter.iAxisMY;
            int dir = 1;
            if (global.motion.Handle != (IntPtr)0)
            {
                bool runstate = false;
                global.motion.IsStop(nAxis, ref runstate, ref MoErr);
                if (runstate)
                {
                    IsUpZAxis(true);

                    AxisParameter ap = new AxisParameter();

                    ap.speed = global.systemParameter.ManualSpeed_MY;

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
            if (MessageWindow.Show(canvas.Width, CameraPopupGrid.Height * 2 / 3, "", Lang.T("请确认是否修改相机焦距")) == true)
            {
                float curpos = 0;
                int nAxis = global.systemParameter.iAxisMZ;
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                global.leftParameter.MobileCameraFocalDistance = (float)Math.Round(curpos, 3); //相机焦点位置
                Common.Common.SaveProductData(true);
            }
        }
        #endregion

        public void Camera1ThreadFun()
        {
            STOP = false;

            while (!STOP)
            {
                try
                {
                    if (bIsCaputreImage)
                    {
                        Thread.Sleep(30);
                        continue;
                    }
                    Bitmap ho_Image;
                    camera.GrabOneImage(out ho_Image);

                    if (ho_Image != null)
                    {
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            img.Source = Common.Common.ToBitmapSource(ho_Image);
                            ho_Image.Dispose();
                        }));
                    }
                    Thread.Sleep(30);
                }
                catch (Exception ex) 
                {
                    MyLog.ErrLog(" ERR:" + ex);
                }
            }
        }


        public bool GetHobjectImage(int index, ref Bitmap ho_RetrunImage)
        {
            try
            {
                Thread.Sleep(global.systemParameter.MarkDelay);//这个延时不能取消 要改成可配置的 
                //停止自动抓图占用相机资源
                //global.Shot = true;
                bIsCaputreImage = true;
                Thread.Sleep(40);
                Bitmap ho_Image;

                camera.GrabOneImage(out ho_Image);

                if (ho_Image == null)
                {
                    // global.Shot = false;
                    bIsCaputreImage = false;
                    return false;
                }
                ho_RetrunImage = (Bitmap)ho_Image.Clone();
                if (ho_Image != null)
                {
                    ho_Image.Dispose();

                }
                // global.Shot = false;
                bIsCaputreImage = false;
            }
            catch { }
            return true;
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
            global.motion.SetOutput(global.systemIO.Output.Light3.index, 0, ref MoErr);
            STOP = true;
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
        public void CameraSwitch(bool flag)
        {
            if (flag == true && ShowFlag == false)
            {
                ReSetCursor();
                ShowFlag = true;
                Thread Camera1Thread = new Thread(new ThreadStart(Camera1ThreadFun));
                Camera1Thread.IsBackground = true;
                Camera1Thread.Start();
            }
            else
            {
                STOP = true;
                ShowFlag = false;
            }
        }

        public void ReSetCursor()
        {
            try
            {

                global.MouseWidth = global.systemParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Width / (ResolutionX * global.CameraView_Width);
                global.MouseHeight = global.systemParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Height / (ResolutionY * global.CameraView_Height);
                rect2.Width = global.MouseWidth;
                rect2.Height = global.MouseHeight;
                ellipse.Width = global.MouseWidth;
                ellipse.Height = global.MouseHeight;
                Canvas.SetLeft(rect2, canvas.Width / 2 - rect2.Width / 2);
                Canvas.SetTop(rect2, canvas.Height / 2 - rect2.Height / 2);
                Canvas.SetLeft(ellipse, canvas.Width / 2 - ellipse.Width / 2);
                Canvas.SetTop(ellipse, canvas.Height / 2 - ellipse.Height / 2);
                Bitmap bitmap = new Bitmap((int)global.MouseWidth, (int)global.MouseHeight, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                SetCursor(bitmap);
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
            }

        }

        public static void Close()
        {
            int MoErr = 0;
            global.motion.SetOutput(global.systemIO.Output.Light3.index, 0, ref MoErr);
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

            global.leftParameter.LightFunctionCarr = camera.ExposureTime;
            //try
            //{
            //    switch (global.currentPage)
            //    {
            //        case CurrentPage.ParaPositionPage:
            //            global.systemParameter.LightFunction3 = camera.ExposureTime;
            //            if (global.CurrPlat.PlatName == 1)
            //            {
            //                global.leftParameter.LightFunction3 = camera.ExposureTime;
            //            }
            //            else if (global.CurrPlat.PlatName == 2)
            //            {
            //                global.rightParameter.LightFunction3 = camera.ExposureTime;
            //            }
            //            break;
            //        case CurrentPage.ProgramPage:
            //            global.systemParameter.LightFunction4 = camera.ExposureTime;
            //            if (global.CurrPlat.PlatName == 1)
            //            {
            //                global.leftParameter.LightFunction4 = camera.ExposureTime;
            //            }
            //            else if (global.CurrPlat.PlatName == 2)
            //            {
            //                global.rightParameter.LightFunction4 = camera.ExposureTime;
            //            }
            //            break;
            //        case CurrentPage.SimulatedPage:
            //            global.systemParameter.LightFunction5 = camera.ExposureTime;
            //            if (global.CurrPlat.PlatName == 1)
            //            {
            //                global.leftParameter.LightFunction5 = camera.ExposureTime;
            //            }
            //            else if (global.CurrPlat.PlatName == 2)
            //            {
            //                global.rightParameter.LightFunction5 = camera.ExposureTime;
            //            }
            //            break;
            //        case CurrentPage.WorkingHeightPage:
            //            global.systemParameter.LightFunction6 = camera.ExposureTime;
            //            if (global.CurrPlat.PlatName == 1)
            //            {
            //                global.leftParameter.LightFunction6 = camera.ExposureTime;
            //            }
            //            else if (global.CurrPlat.PlatName == 2)
            //            {
            //                global.rightParameter.LightFunction6 = camera.ExposureTime;
            //            }
            //            break;
            //        case CurrentPage.CenterCorrectionPage:
            //            global.systemParameter.LightFunction7 = camera.ExposureTime;
            //            if (global.CurrPlat.PlatName == 1)
            //            {
            //                global.leftParameter.LightFunction7 = camera.ExposureTime;
            //            }
            //            else if (global.CurrPlat.PlatName == 2)
            //            {
            //                global.rightParameter.LightFunction7 = camera.ExposureTime;
            //            }
            //            break;
            //        case CurrentPage.resolutionComputePage:
            //            global.systemParameter.LightResolutionCompute = camera.ExposureTime;
            //            if (global.CurrPlat.PlatName == 1)
            //            {
            //                global.leftParameter.LightResolutionCompute = camera.ExposureTime;
            //            }
            //            else if (global.CurrPlat.PlatName == 2)
            //            {
            //                global.rightParameter.LightResolutionCompute = camera.ExposureTime;
            //            }
            //            break;
            //        case CurrentPage.SetBasicMarkStylePage:
            //            global.systemParameter.LightBasicMarkStyleAcquisition = camera.ExposureTime;
            //            if (global.CurrPlat.PlatName == 1)
            //            {
            //                global.leftParameter.LightBasicMarkStyleAcquisition = camera.ExposureTime;
            //            }
            //            else if (global.CurrPlat.PlatName == 2)
            //            {
            //                global.rightParameter.LightBasicMarkStyleAcquisition = camera.ExposureTime;
            //            }
            //            break;
            //        case CurrentPage.AutomaticToolChangePage:
            //            global.systemParameter.LightTargetSet = camera.ExposureTime;
            //            if (global.CurrPlat.PlatName == 1)
            //            {
            //                global.leftParameter.LightTargetSet = camera.ExposureTime;
            //            }
            //            else if (global.CurrPlat.PlatName == 2)
            //            {
            //                global.rightParameter.LightTargetSet = camera.ExposureTime;
            //            }
            //            break;

            //    }
            //}
            //catch
            //{

            //}
        }

        private void Btn_RLeft_Click(object sender, RoutedEventArgs e)
        {

            int nAxis = global.systemParameter.iAxisMR;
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
            int nAxis = global.systemParameter.iAxisMR;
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
                //MainWindow.cameraPage.Bt_XLeft.Focusable = false;
                //MainWindow.cameraPage.Bt_XRight.Focusable = false;
                //MainWindow.cameraPage.Btn_RLeft.Focusable = false;
                //MainWindow.cameraPage.Btn_RRight.Focusable = false;
                //MainWindow.cameraPage.Bt_YButton.Focusable = false;
                //MainWindow.cameraPage.Bt_YTop.Focusable = false;
                //MainWindow.cameraPage.Bt_ZUp.Focusable = false;
                //MainWindow.cameraPage.Bt_ZDown.Focusable = false;
                //MainWindow.cameraPage.Bt_Camera.Focusable = false;
                //MainWindow.cameraPage.Btn_CameraFocalDistance.Focusable = false;
                //MainWindow.cameraPage.Btn_Grage.Focusable = false;
                //MainWindow.cameraPage.Btn_SaveLight.Focusable = false;
                //MainWindow.mainWindow.LeftDataGrid.Focusable = true;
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
                //global.Shot = true;
                bIsCaputreImage = true;
                Rb_CameraTwo.IsChecked = false;
                // global.Shot = false;
                bIsCaputreImage = true;

            }
        }

        private void Rb_CameraTwo_Checked(object sender, RoutedEventArgs e)
        {
            if (Rb_CameraTwo.Focusable)
            {
                // global.Shot = true;
                bIsCaputreImage = true;
                Rb_CameraOne.IsChecked = false;
                //  global.Shot = false;
                bIsCaputreImage = false;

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

       
        /// <summary>
        /// 保存视觉参数
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
    }
}
