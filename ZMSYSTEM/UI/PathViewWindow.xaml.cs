using Seprays.Model.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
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
using System.Windows.Shapes;
using HalconDotNet;
using Seprays.Core;
using Seprays.Model;

namespace ZMSYSTEM.UI
{
    /// <summary>
    /// PathViewWindow.xaml 的交互逻辑
    /// </summary>
    public partial class PathViewWindow : Window
    {
        public const string ThisFile = "ThisFile";
        public double canvasWidth = 0;
        public double canvasHeight = 0;
        bool STOP = false;
        private int STEP = 0;
        private int FSTEP = 0;
        private int PLSTEP = 0;
        private float nPercent = 1;
        private float nPercentW = 1;
        private float nPercentH = 1;

        public DataTable dt = new DataTable();
        public int ZIndex = 0;
        private float ResolutionX;
        private float ResolutionY;
        public int MSINDEX = 0;
        public int Workpiece = 0;
        public List<DataTable> ds = new List<DataTable>();
        public LRParam lrParamOrg;
        public bool isDisplayScanImg = global.systemParameter.DisplayScanImg;

        public PathViewWindow()
        {
            InitializeComponent();
        }

        [DllImport("kernel32.dll")]
        private static extern bool SetProcessWorkingSetSize(IntPtr process, int minSize, int maxSize);

        private void Window_Closed(object sender, EventArgs e)
        {
            Common.PublicModelMethod.FlushMemory();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // 使用 Actual 尺寸（布局完成后的真实尺寸）
            canvasWidth = canvas1.ActualWidth;
            canvasHeight = canvas1.ActualHeight;

            // canvas1.Width = this.Width;
            // canvas1.Height = this.Height;

            ResolutionX = global.systemParameter.ResolutionX;
            ResolutionY = global.systemParameter.ResolutionY;
            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter && global.PlatformIndexP == 2)
            {
                ResolutionX = global.systemParameter.ResolutionX2;
                ResolutionY = global.systemParameter.ResolutionY2;
            }

            if (global.PlatformIndexP == 1)
            {
                lrParamOrg = global.leftParameter;
            }
            else
            {
                lrParamOrg = global.rightParameter;
            }


            Thread pathViewThread = new Thread(PathViewThreadFun);
            pathViewThread.IsBackground = true;
            pathViewThread.Start();
        }

        private System.Windows.Point _dragStartPoint;
        private System.Windows.Point _translateStartPoint;
        private double _minScale = 0.1;
        private double _maxScale = 5.0;
        private bool _isDragging = false;

        /// <summary>
        /// 鼠标滚轮缩放
        /// </summary>
        private void Image_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            var scaleFactor = e.Delta > 0 ? 1.1 : 0.9;
            var newScale = ScaleTransform.ScaleX * scaleFactor;

            // 限制缩放范围
            if (newScale < _minScale || newScale > _maxScale)
                return;

            // 获取鼠标相对于Canvas的位置
            var mousePos = e.GetPosition(canvas1);

            // 计算缩放中心点相对于图像位置的偏移
            var imagePos = new System.Windows.Point(TranslateTransform.X, TranslateTransform.Y);
            var centerOffset = new System.Windows.Point(
                mousePos.X - imagePos.X,
                mousePos.Y - imagePos.Y
            );

            // 应用缩放
            ScaleTransform.ScaleX = newScale;
            ScaleTransform.ScaleY = newScale;

            // 调整平移，使鼠标位置保持不变
            var newImagePos = new System.Windows.Point(
                mousePos.X - centerOffset.X * scaleFactor,
                mousePos.Y - centerOffset.Y * scaleFactor
            );

            TranslateTransform.X = newImagePos.X;
            TranslateTransform.Y = newImagePos.Y;

            ClampTranslate();

            e.Handled = true;
        }

        /// <summary>
        /// 鼠标按下 - 开始拖拽
        /// </summary>
        private void Image_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                ResetTransform();
                e.Handled = true;
                return;
            }

            // 如果图片小于画布，不允许拖动
            if (IsImageSmallerThanCanvas())
            {
                e.Handled = true;
                return;
            }

            _isDragging = true;
            _dragStartPoint = e.GetPosition(canvas1);
            _translateStartPoint = new System.Windows.Point(TranslateTransform.X, TranslateTransform.Y);
            img1.CaptureMouse();
            e.Handled = true;
        }

        /// <summary>
        /// 鼠标移动 - 执行拖拽
        /// </summary>
        private void Image_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_isDragging || e.LeftButton != MouseButtonState.Pressed)
                return;

            // 如果图片小于画布，取消拖拽状态（防止意外）
            if (IsImageSmallerThanCanvas())
            {
                _isDragging = false;
                img1.ReleaseMouseCapture();
                return;
            }

            var currentPoint = e.GetPosition(canvas1);
            var deltaX = currentPoint.X - _dragStartPoint.X;
            var deltaY = currentPoint.Y - _dragStartPoint.Y;

            TranslateTransform.X = _translateStartPoint.X + deltaX;
            TranslateTransform.Y = _translateStartPoint.Y + deltaY;

            ClampTranslate();
            e.Handled = true;
        }

        /// <summary>
        /// 鼠标释放 - 结束拖拽
        /// </summary>
        private void Image_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_isDragging)
            {
                _isDragging = false;
                img1.ReleaseMouseCapture();
                e.Handled = true;
            }
        }

        /// <summary>
        /// 重置缩放和位置
        /// </summary>
        private void ResetTransform()
        {
            ScaleTransform.ScaleX = 1;
            ScaleTransform.ScaleY = 1;
            TranslateTransform.X = 0;
            TranslateTransform.Y = 0;
        }

        private void ClampTranslate()
        {
            if (img1.Source == null || canvas1.ActualWidth == 0 || canvas1.ActualHeight == 0) return;

            double imgRenderWidth = img1.Width * ScaleTransform.ScaleX;
            double imgRenderHeight = img1.Height * ScaleTransform.ScaleY;

            // 如果图片小于画布，居中并退出（不再做范围限制）
            if (imgRenderWidth <= canvas1.ActualWidth && imgRenderHeight <= canvas1.ActualHeight)
            {
                TranslateTransform.X = (canvas1.ActualWidth - imgRenderWidth) / 2;
                TranslateTransform.Y = (canvas1.ActualHeight - imgRenderHeight) / 2;
                return;
            }

            // 图片大于画布时，进行平移范围限制（防止完全移出）
            double minX = -imgRenderWidth + 1;
            double maxX = canvas1.ActualWidth - 1;
            double minY = -imgRenderHeight + 1;
            double maxY = canvas1.ActualHeight - 1;

            TranslateTransform.X = Math.Max(minX, Math.Min(maxX, TranslateTransform.X));
            TranslateTransform.Y = Math.Max(minY, Math.Min(maxY, TranslateTransform.Y));
        }

        private bool IsImageSmallerThanCanvas()
        {
            if (img1.Source == null) return true;
            double imgRenderWidth = img1.Width * ScaleTransform.ScaleX;
            double imgRenderHeight = img1.Height * ScaleTransform.ScaleY;
            return imgRenderWidth < canvas1.ActualWidth && imgRenderHeight < canvas1.ActualHeight;
        }

        private void PathViewThreadFun()
        {
            if (isDisplayScanImg)
            {
                if (global.PlatformIndexP == 1)
                {
                    if (lrParamOrg.ho_ImageScan != null)
                    {
                        this.Dispatcher.Invoke(new Action(() =>
                        {
                            if (lrParamOrg.ho_ImageScan != null)
                            {
                                // 使用 Actual 尺寸
                                Bitmap bitmap = resizeImage((Bitmap)lrParamOrg.ho_ImageScan.Clone(), new System.Drawing.Size((int)canvas1.ActualWidth, (int)canvas1.ActualHeight));
                                if (bitmap != null)
                                {
                                    img1.Source = ToBitmapSource1(bitmap);
                                }
                            }
                            Workpiece = lrParamOrg.Workpiece;
                            if (lrParamOrg.Workpiece > 1)
                            {
                                ds.Clear();
                                DataTable dataTable = new DataTable();
                                dataTable = lrParamOrg.dt.Clone();
                                for (int i = 0; i < lrParamOrg.Workpiece; i++)
                                {
                                    dataTable = new DataTable();
                                    dataTable = lrParamOrg.dt.Clone();
                                    ds.Add(dataTable);
                                }
                                int MI = 1;
                                for (int i = 0; i < lrParamOrg.dt.Rows.Count; i++)
                                {
                                    switch (Convert.ToInt32(lrParamOrg.dt.Rows[i][11].ToString()))
                                    {
                                        case 7:
                                            if (Convert.ToInt32(lrParamOrg.dt.Rows[i][2].ToString()) > 1)
                                            {
                                                ds[Convert.ToInt32(lrParamOrg.dt.Rows[i][2].ToString()) - 2] = dataTable.Copy();
                                                MI++;
                                            }
                                            dataTable = new DataTable();
                                            dataTable = lrParamOrg.dt.Clone();
                                            break;
                                        default:
                                            dataTable.ImportRow(lrParamOrg.dt.Rows[i]);
                                            break;
                                    }
                                }
                                ds[MI - 1] = dataTable.Copy();
                                dt = ds[0].Copy();
                                for (int i = 0; i < dt.Rows.Count; i++)
                                    dt.Rows[i][0] = (i + 1).ToString();
                            }
                            else
                            {
                                dt = lrParamOrg.dt.Copy();
                            }
                        }));

                        float dx = Math.Abs(lrParamOrg.EndScanPoint.X - lrParamOrg.StartScanPoint.X);
                        float dy = Math.Abs(lrParamOrg.EndScanPoint.Y - lrParamOrg.StartScanPoint.Y);
                        lrParamOrg.nx = (int)(dx / (global.CameraView_Width * ResolutionX));
                        if (dx % (global.CameraView_Width * ResolutionX) != 0)
                            lrParamOrg.nx = lrParamOrg.nx + 1;
                        lrParamOrg.ny = (int)(dy / (global.CameraView_Height * ResolutionY));
                        if (dy % (global.CameraView_Height * ResolutionY) != 0)
                            lrParamOrg.ny = lrParamOrg.ny + 1;
                        if (lrParamOrg.ny == 0)
                            lrParamOrg.ny = 1;
                        if (lrParamOrg.nx == 0)
                            lrParamOrg.nx = 1;

                        this.Dispatcher.Invoke(new Action(() =>
                        {
                            // 使用 Actual 尺寸
                            double canvasW = canvas1.ActualWidth;
                            double canvasH = canvas1.ActualHeight;

                            double pf = lrParamOrg.ny * (global.CameraView_Height * ResolutionY) / (lrParamOrg.nx * (global.CameraView_Width * ResolutionX));
                            if (pf > canvasH / canvasW)
                            {
                                img1.Width = canvasH / pf;
                                img1.Height = canvasH;
                            }
                            else
                            {
                                img1.Width = canvasW;
                                img1.Height = canvasW * pf;
                            }

                            DeletePath1();
                            ZIndex = 0;
                        }));
                        DrawPath1();
                    }
                    else
                    {
                        DrawPath();
                    }
                }
                else // PlatformIndexP == 2
                {
                    if (lrParamOrg.ho_ImageScan != null)
                    {
                        this.Dispatcher.Invoke(new Action(() =>
                        {
                            if (lrParamOrg.ho_ImageScan != null)
                            {
                                Bitmap bitmap = resizeImage((Bitmap)lrParamOrg.ho_ImageScan.Clone(), new System.Drawing.Size((int)canvas1.ActualWidth, (int)canvas1.ActualHeight));
                                if (bitmap != null)
                                {
                                    img1.Source = ToBitmapSource1(bitmap);
                                }
                            }
                            Workpiece = lrParamOrg.Workpiece;
                            if (lrParamOrg.Workpiece > 1)
                            {
                                ds.Clear();
                                DataTable dataTable = new DataTable();
                                dataTable = lrParamOrg.dt.Clone();
                                for (int i = 0; i < lrParamOrg.Workpiece; i++)
                                {
                                    dataTable = new DataTable();
                                    dataTable = lrParamOrg.dt.Clone();
                                    ds.Add(dataTable);
                                }
                                int MI = 1;
                                for (int i = 0; i < lrParamOrg.dt.Rows.Count; i++)
                                {
                                    switch (Convert.ToInt32(lrParamOrg.dt.Rows[i][11].ToString()))
                                    {
                                        case 7:
                                            if (Convert.ToInt32(lrParamOrg.dt.Rows[i][2].ToString()) > 1)
                                            {
                                                ds[Convert.ToInt32(lrParamOrg.dt.Rows[i][2].ToString()) - 2] = dataTable.Copy();
                                                MI++;
                                            }
                                            dataTable = new DataTable();
                                            dataTable = lrParamOrg.dt.Clone();
                                            break;
                                        default:
                                            dataTable.ImportRow(lrParamOrg.dt.Rows[i]);
                                            break;
                                    }
                                }
                                ds[MI - 1] = dataTable.Copy();
                                dt = ds[0].Copy();
                                for (int i = 0; i < dt.Rows.Count; i++)
                                    dt.Rows[i][0] = (i + 1).ToString();
                            }
                            else
                            {
                                dt = lrParamOrg.dt.Copy();
                            }
                        }));

                        float dx = Math.Abs(lrParamOrg.EndScanPoint.X - lrParamOrg.StartScanPoint.X);
                        float dy = Math.Abs(lrParamOrg.EndScanPoint.Y - lrParamOrg.StartScanPoint.Y);
                        lrParamOrg.nx = (int)(dx / (global.CameraView_Width * ResolutionX));
                        if (dx % (global.CameraView_Width * ResolutionX) != 0)
                            lrParamOrg.nx = lrParamOrg.nx + 1;
                        lrParamOrg.ny = (int)(dy / (global.CameraView_Height * ResolutionY));
                        if (dy % (global.CameraView_Height * ResolutionY) != 0)
                            lrParamOrg.ny = lrParamOrg.ny + 1;
                        if (lrParamOrg.ny == 0)
                            lrParamOrg.ny = 1;
                        if (lrParamOrg.nx == 0)
                            lrParamOrg.nx = 1;

                        this.Dispatcher.Invoke(new Action(() =>
                        {
                            double canvasW = canvas1.ActualWidth;
                            double canvasH = canvas1.ActualHeight;

                            double pf = lrParamOrg.ny * (global.CameraView_Height * ResolutionY) / (lrParamOrg.nx * (global.CameraView_Width * ResolutionX));
                            if (pf > canvasH / canvasW)
                            {
                                img1.Width = canvasH / pf;
                                img1.Height = canvasH;
                            }
                            else
                            {
                                img1.Width = canvasW;
                                img1.Height = canvasW * pf;
                            }

                            DeletePath1();
                            ZIndex = 0;
                        }));
                        DrawPath1();
                    }
                    else
                    {
                        DrawPath();
                    }
                }
            }
            else
            {
                DrawPath();
            }
        }

        private Bitmap resizeImage(System.Drawing.Image imgToResize, System.Drawing.Size size)
        {
            int sourceWidth = imgToResize.Width;
            int sourceHeight = imgToResize.Height;

            nPercentW = ((float)size.Width / (float)sourceWidth);
            nPercentH = ((float)size.Height / (float)sourceHeight);

            if (nPercentH < nPercentW)
                nPercent = nPercentH;
            else
                nPercent = nPercentW;

            int destWidth = (int)(sourceWidth * nPercent);
            int destHeight = (int)(sourceHeight * nPercent);

            Bitmap b = new Bitmap(destWidth, destHeight);
            Graphics g = Graphics.FromImage((System.Drawing.Image)b);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(imgToResize, 0, 0, destWidth, destHeight);
            g.Dispose();
            return b;
        }

        public static BitmapImage GetBitmapImageBybitmap(Bitmap bitmap)
        {
            BitmapImage bitmapImage = new BitmapImage();
            try
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    bitmapImage.BeginInit();
                    bitmapImage.StreamSource = ms;
                    bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                    bitmapImage.EndInit();
                    bitmapImage.Freeze();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return bitmapImage;
        }

        public BitmapSource ToBitmapSource1(System.Drawing.Bitmap source)
        {
            BitmapSource bitSrc = null;
            try
            {
                var hBitmap = source.GetHbitmap();
                try
                {
                    bitSrc = System.Windows.Interop.Imaging.CreateBitmapSourceFromHBitmap(
                        hBitmap,
                        IntPtr.Zero,
                        Int32Rect.Empty,
                        BitmapSizeOptions.FromEmptyOptions());
                }
                catch (Exception)
                {
                    bitSrc = null;
                }
                finally
                {
                    DeleteObject(hBitmap);
                    source.Dispose();
                }
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
            }
            return bitSrc;
        }

        [System.Runtime.InteropServices.DllImport("gdi32.dll")]
        public static extern bool DeleteObject(IntPtr hObject);

        public Bitmap Hobject2Bitmap24(HObject hObject)
        {
            HTuple width0 = new HTuple();
            HTuple height0 = new HTuple();
            HTuple Pointer = new HTuple();
            HTuple type = new HTuple();
            HTuple width = new HTuple();
            HTuple height = new HTuple();
            HObject InterImage = new HObject();
            HOperatorSet.GetImageSize(hObject, out width0, out height0);
            HOperatorSet.GetImageSize(hObject, out width0, out height0);
            HOperatorSet.InterleaveChannels(hObject, out InterImage, "rgb", 4 * width0, 0);
            HOperatorSet.GetImagePointer1(InterImage, out Pointer, out type, out width, out height);
            IntPtr ptr = Pointer;
            Bitmap bitmap = new Bitmap(width / 4, height, width, System.Drawing.Imaging.PixelFormat.Format24bppRgb, ptr);
            hObject.Dispose();
            return bitmap;
        }

        public static Bitmap Hobject2Bitmap3(HObject ho)
        {
            Bitmap bimp = null;
            // 原方法被注释，保留空实现
            return bimp;
        }

        private void DrawPath1()
        {
            if (global.PlatformIndexP == 1)
            {
                try
                {
                    double img1Width = 0;
                    double img1Height = 0;

                    this.Dispatcher.Invoke(new Action(() =>
                    {
                        img1Width = img1.Width;
                        img1Height = img1.Height;
                    }));
                    double lineW = global.leftParameter.CutterDiameter * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                    double lineH = global.leftParameter.CutterDiameter * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                    double lineT = (lineW + lineH) / 2;

                    for (int ii = 0; ii < lrParamOrg.BaseMarkPoint1.Length; ii++)
                    {
                        MSINDEX = ii;

                        int curIndex = 2*ii + 1;

                        float mark1x = lrParamOrg.BaseMarkPoint1[MSINDEX].X - lrParamOrg.StartScanPoint.X;
                        float mark1y = lrParamOrg.BaseMarkPoint1[MSINDEX].Y - lrParamOrg.StartScanPoint.Y;
                        double mark1px = mark1x * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                        double mark1py = mark1y * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);

                        this.Dispatcher.Invoke(new Action(() =>
                        {
                            DrawMark1(mark1px, mark1py, lineT, curIndex);
                        }));

                        curIndex = 2* ii + 2;
                        float mark2x = lrParamOrg.BaseMarkPoint2[MSINDEX].X - lrParamOrg.StartScanPoint.X;
                        float mark2y = lrParamOrg.BaseMarkPoint2[MSINDEX].Y - lrParamOrg.StartScanPoint.Y;
                        double mark2px = mark2x * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                        double mark2py = mark2y * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                        this.Dispatcher.Invoke(new Action(() =>
                        {
                            DrawMark1(mark2px, mark2py, lineT, curIndex);
                        }));
                    }

                    MSINDEX = 0;
                    for (int i = 0; i < lrParamOrg.dt.Rows.Count; i++)
                    {
                        double X1, Y1, X2, Y2, X3, Y3;
                        float bx1, by1, bx2, by2, bx3, by3;
                        switch (Convert.ToInt32(lrParamOrg.dt.Rows[i][11]))
                        {
                            case 1:
                                bx1 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) - lrParamOrg.StartScanPoint.X;
                                by1 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][4]) - lrParamOrg.StartScanPoint.Y;
                                X1 = bx1 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                bx2 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][7]) - lrParamOrg.StartScanPoint.X;
                                by2 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][8]) - lrParamOrg.StartScanPoint.Y;
                                X2 = bx2 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine1(X1, Y1, X2, Y2, lineT, i.ToString() + "S" + (1).ToString(), i);
                                }));
                                break;
                            case 2:
                                bx1 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) - lrParamOrg.StartScanPoint.X;
                                by1 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][4]) - lrParamOrg.StartScanPoint.Y;
                                X1 = bx1 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawPoint1(X1, Y1, lineT, i.ToString() + "S" + (2).ToString(), i);
                                }));
                                break;
                            case 31:
                                bx1 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) - lrParamOrg.StartScanPoint.X;
                                by1 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][4]) - lrParamOrg.StartScanPoint.Y;
                                X1 = bx1 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                bx2 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][7]) - lrParamOrg.StartScanPoint.X;
                                by2 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][8]) - lrParamOrg.StartScanPoint.Y;
                                X2 = bx2 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine1(X1, Y1, X2, Y2, lineT, i.ToString() + "S" + (31).ToString(), i);
                                }));
                                break;
                            case 32:
                                bx1 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) - lrParamOrg.StartScanPoint.X;
                                by1 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][4]) - lrParamOrg.StartScanPoint.Y;
                                X1 = bx1 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                bx2 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][7]) - lrParamOrg.StartScanPoint.X;
                                by2 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][8]) - lrParamOrg.StartScanPoint.Y;
                                X2 = bx2 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine1(X1, Y1, X2, Y2, lineT, i.ToString() + "S" + (32).ToString(), i);
                                }));
                                break;
                            case 61:
                                bx1 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) - lrParamOrg.StartScanPoint.X;
                                by1 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][4]) - lrParamOrg.StartScanPoint.Y;
                                X1 = bx1 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                bx2 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][7]) - lrParamOrg.StartScanPoint.X;
                                by2 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][8]) - lrParamOrg.StartScanPoint.Y;
                                X2 = bx2 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine1(X1, Y1, X2, Y2, lineT, i.ToString() + "S" + (61).ToString(), i);
                                }));
                                break;
                            case 62:
                                bx1 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) - lrParamOrg.StartScanPoint.X;
                                by1 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][4]) - lrParamOrg.StartScanPoint.Y;
                                X1 = bx1 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                bx2 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][7]) - lrParamOrg.StartScanPoint.X;
                                by2 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][8]) - lrParamOrg.StartScanPoint.Y;
                                X2 = bx2 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine1(X1, Y1, X2, Y2, lineT, i.ToString() + "S" + (62).ToString(), i);
                                }));
                                break;
                            case 63:
                                bx1 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) - lrParamOrg.StartScanPoint.X;
                                by1 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][4]) - lrParamOrg.StartScanPoint.Y;
                                X1 = bx1 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                bx2 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][7]) - lrParamOrg.StartScanPoint.X;
                                by2 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][8]) - lrParamOrg.StartScanPoint.Y;
                                X2 = bx2 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine1(X1, Y1, X2, Y2, lineT, i.ToString() + "S" + (63).ToString(), i);
                                }));
                                break;
                            case 5:
                                bx1 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) - lrParamOrg.StartScanPoint.X;
                                by1 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][4]) - lrParamOrg.StartScanPoint.Y;
                                X1 = bx1 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                bx2 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][5]) - lrParamOrg.StartScanPoint.X;
                                by2 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][6]) - lrParamOrg.StartScanPoint.Y;
                                X2 = bx2 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                bx3 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][7]) - lrParamOrg.StartScanPoint.X;
                                by3 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][8]) - lrParamOrg.StartScanPoint.Y;
                                X3 = bx3 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y3 = by3 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawCircel1(X1, Y1, X2, Y2, X3, Y3, lineT, i.ToString() + "S" + (5).ToString(), i);
                                }));
                                break;
                            case 4:
                                bx1 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) - lrParamOrg.StartScanPoint.X;
                                by1 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][4]) - lrParamOrg.StartScanPoint.Y;
                                X1 = bx1 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                bx2 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][5]) - lrParamOrg.StartScanPoint.X;
                                by2 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][6]) - lrParamOrg.StartScanPoint.Y;
                                X2 = bx2 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                bx3 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][7]) - lrParamOrg.StartScanPoint.X;
                                by3 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][8]) - lrParamOrg.StartScanPoint.Y;
                                X3 = bx3 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y3 = by3 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawArc1(X1, Y1, X2, Y2, X3, Y3, lineT, i.ToString() + "S" + (4).ToString(), i);
                                }));
                                break;
                            case 7:
                                if (i > 0)
                                {
                                    MSINDEX++;
                                }
                                break;
                        }
                    }
                }
                catch { }
            }
            else if (global.PlatformIndexP == 2)
            {
                try
                {
                    double img1Width = 0;
                    double img1Height = 0;
                    this.Dispatcher.Invoke(new Action(() =>
                    {
                        img1Width = img1.Width;
                        img1Height = img1.Height;
                    }));
                    double lineW = global.rightParameter.CutterDiameter * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                    double lineH = global.rightParameter.CutterDiameter * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                    double lineT = (lineW + lineH) / 2;

                    for (int ii = 0; ii < lrParamOrg.BaseMarkPoint1.Length; ii++)
                    {
                        int curIndex = ii + 1;
                        float mark1x = lrParamOrg.BaseMarkPoint1[MSINDEX].X - lrParamOrg.StartScanPoint.X;
                        float mark1y = lrParamOrg.BaseMarkPoint1[MSINDEX].Y - lrParamOrg.StartScanPoint.Y;
                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                        {
                            mark1x = lrParamOrg.StartScanPoint.X - lrParamOrg.BaseMarkPoint1[MSINDEX].X;
                        }
                        double mark1px = mark1x * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                        double mark1py = mark1y * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);

                        this.Dispatcher.Invoke(new Action(() =>
                        {
                            DrawMark1(mark1px, mark1py, lineT, curIndex);
                        }));

                        curIndex = ii + 2;
                        float mark2x = lrParamOrg.BaseMarkPoint2[MSINDEX].X - lrParamOrg.StartScanPoint.X;
                        float mark2y = lrParamOrg.BaseMarkPoint2[MSINDEX].Y - lrParamOrg.StartScanPoint.Y;
                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                        {
                            mark2x = lrParamOrg.StartScanPoint.X - lrParamOrg.BaseMarkPoint2[MSINDEX].X;
                        }
                        double mark2px = mark2x * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                        double mark2py = mark2y * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);

                        this.Dispatcher.Invoke(new Action(() =>
                        {
                            DrawMark1(mark2px, mark2py, lineT, curIndex);
                        }));
                    }

                    for (int i = 0; i < lrParamOrg.dt.Rows.Count; i++)
                    {
                        double X1, Y1, X2, Y2, X3, Y3;
                        float bx1, by1, bx2, by2, bx3, by3;

                        switch (Convert.ToInt32(lrParamOrg.dt.Rows[i][11]))
                        {
                            case 1:
                                bx1 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) - lrParamOrg.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx1 = lrParamOrg.StartScanPoint.X - lrParamOrg.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(lrParamOrg.dt.Rows[i][3]);
                                }
                                by1 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][4]) - lrParamOrg.StartScanPoint.Y;
                                X1 = bx1 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                bx2 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][7]) - lrParamOrg.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx2 = lrParamOrg.StartScanPoint.X - lrParamOrg.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(lrParamOrg.dt.Rows[i][7]);
                                }
                                by2 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][8]) - lrParamOrg.StartScanPoint.Y;
                                X2 = bx2 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine1(X1, Y1, X2, Y2, lineT, i.ToString() + "S" + (1).ToString(), i);
                                }));
                                break;
                            case 2:
                                bx1 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) - lrParamOrg.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx1 = lrParamOrg.StartScanPoint.X - lrParamOrg.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(lrParamOrg.dt.Rows[i][3]);
                                }
                                by1 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][4]) - lrParamOrg.StartScanPoint.Y;
                                X1 = bx1 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawPoint1(X1, Y1, lineT, i.ToString() + "S" + (2).ToString(), i);
                                }));
                                break;
                            case 31:
                                bx1 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) - lrParamOrg.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx1 = -lrParamOrg.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) + lrParamOrg.StartScanPoint.X;
                                }
                                by1 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][4]) - lrParamOrg.StartScanPoint.Y;
                                X1 = bx1 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                bx2 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][7]) - lrParamOrg.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx2 = -lrParamOrg.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(lrParamOrg.dt.Rows[i][7]) + lrParamOrg.StartScanPoint.X;
                                }
                                by2 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][8]) - lrParamOrg.StartScanPoint.Y;
                                X2 = bx2 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine1(X1, Y1, X2, Y2, lineT, i.ToString() + "S" + (31).ToString(), i);
                                }));
                                break;
                            case 32:
                                bx1 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) - lrParamOrg.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx1 = -lrParamOrg.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) + lrParamOrg.StartScanPoint.X;
                                }
                                by1 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][4]) - lrParamOrg.StartScanPoint.Y;
                                X1 = bx1 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                bx2 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][7]) - lrParamOrg.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx2 = -lrParamOrg.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(lrParamOrg.dt.Rows[i][7]) + lrParamOrg.StartScanPoint.X;
                                }
                                by2 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][8]) - lrParamOrg.StartScanPoint.Y;
                                X2 = bx2 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine1(X1, Y1, X2, Y2, lineT, i.ToString() + "S" + (32).ToString(), i);
                                }));
                                break;
                            case 61:
                                bx1 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) - lrParamOrg.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx1 = -lrParamOrg.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) + lrParamOrg.StartScanPoint.X;
                                }
                                by1 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][4]) - lrParamOrg.StartScanPoint.Y;
                                X1 = bx1 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                bx2 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][7]) - lrParamOrg.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx2 = -lrParamOrg.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(lrParamOrg.dt.Rows[i][7]) + lrParamOrg.StartScanPoint.X;
                                }
                                by2 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][8]) - lrParamOrg.StartScanPoint.Y;
                                X2 = bx2 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine1(X1, Y1, X2, Y2, lineT, i.ToString() + "S" + (61).ToString(), i);
                                }));
                                break;
                            case 62:
                                bx1 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) - lrParamOrg.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx1 = -lrParamOrg.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) + lrParamOrg.StartScanPoint.X;
                                }
                                by1 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][4]) - lrParamOrg.StartScanPoint.Y;
                                X1 = bx1 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                bx2 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][7]) - lrParamOrg.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx2 = -lrParamOrg.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(lrParamOrg.dt.Rows[i][7]) + lrParamOrg.StartScanPoint.X;
                                }
                                by2 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][8]) - lrParamOrg.StartScanPoint.Y;
                                X2 = bx2 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine1(X1, Y1, X2, Y2, lineT, i.ToString() + "S" + (62).ToString(), i);
                                }));
                                break;
                            case 63:
                                bx1 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) - lrParamOrg.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx1 = -lrParamOrg.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) + lrParamOrg.StartScanPoint.X;
                                }
                                by1 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][4]) - lrParamOrg.StartScanPoint.Y;
                                X1 = bx1 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                bx2 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][7]) - lrParamOrg.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx2 = -lrParamOrg.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(lrParamOrg.dt.Rows[i][7]) + lrParamOrg.StartScanPoint.X;
                                }
                                by2 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][8]) - lrParamOrg.StartScanPoint.Y;
                                X2 = bx2 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine1(X1, Y1, X2, Y2, lineT, i.ToString() + "S" + (63).ToString(), i);
                                }));
                                break;
                            case 5:
                                bx1 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) - lrParamOrg.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx1 = -lrParamOrg.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) + lrParamOrg.StartScanPoint.X;
                                }
                                by1 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][4]) - lrParamOrg.StartScanPoint.Y;
                                X1 = bx1 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                bx2 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][5]) - lrParamOrg.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx2 = -lrParamOrg.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(lrParamOrg.dt.Rows[i][5]) + lrParamOrg.StartScanPoint.X;
                                }
                                by2 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][6]) - lrParamOrg.StartScanPoint.Y;
                                X2 = bx2 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                bx3 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][7]) - lrParamOrg.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx3 = -lrParamOrg.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(lrParamOrg.dt.Rows[i][7]) + lrParamOrg.StartScanPoint.X;
                                }
                                by3 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][8]) - lrParamOrg.StartScanPoint.Y;
                                X3 = bx3 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y3 = by3 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawCircel1(X1, Y1, X2, Y2, X3, Y3, lineT, i.ToString() + "S" + (5).ToString(), i);
                                }));
                                break;
                            case 4:
                                bx1 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) - lrParamOrg.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx1 = -lrParamOrg.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(lrParamOrg.dt.Rows[i][3]) + lrParamOrg.StartScanPoint.X;
                                }
                                by1 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][4]) - lrParamOrg.StartScanPoint.Y;
                                X1 = bx1 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                bx2 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][5]) - lrParamOrg.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx2 = -lrParamOrg.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(lrParamOrg.dt.Rows[i][5]) + lrParamOrg.StartScanPoint.X;
                                }
                                by2 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][6]) - lrParamOrg.StartScanPoint.Y;
                                X2 = bx2 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                bx3 = lrParamOrg.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(lrParamOrg.dt.Rows[i][7]) - lrParamOrg.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx3 = -lrParamOrg.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(lrParamOrg.dt.Rows[i][7]) + lrParamOrg.StartScanPoint.X;
                                }
                                by3 = lrParamOrg.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(lrParamOrg.dt.Rows[i][8]) - lrParamOrg.StartScanPoint.Y;
                                X3 = bx3 * img1Width * lrParamOrg.ns / (ResolutionX * lrParamOrg.ns * lrParamOrg.nx * global.CameraView_Width);
                                Y3 = by3 * img1Height * lrParamOrg.ns / (ResolutionY * lrParamOrg.ns * lrParamOrg.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawArc1(X1, Y1, X2, Y2, X3, Y3, lineT, i.ToString() + "S" + (4).ToString(), i);
                                }));
                                break;
                            case 7:
                                if (i > 0)
                                {
                                    MSINDEX++;
                                }
                                break;
                        }
                    }
                }
                catch { }
            }
        }

        public void DrawMark1(double XPix, double YPix, double lineT,int showNum=0)
        {
            try
            {

                Line lineM21 = new Line();
                Thickness thickness = new Thickness(0, 0, 0, 0);
                lineM21.Margin = thickness;
                lineM21.Visibility = System.Windows.Visibility.Visible;
                lineM21.StrokeThickness = lineT;
                lineM21.Stroke = System.Windows.Media.Brushes.Blue;
                lineM21.X1 = XPix - 5;
                lineM21.X2 = XPix + 5;
                lineM21.Y1 = YPix;
                lineM21.Y2 = YPix;
                lineM21.Name = "line";
                ZIndex++;
                Canvas.SetZIndex(lineM21, ZIndex);
                canvas1.Children.Add(lineM21);

                Line lineM22 = new Line();
                thickness = new Thickness(0, 0, 0, 0);
                lineM22.Margin = thickness;
                lineM22.Visibility = System.Windows.Visibility.Visible;
                lineM22.StrokeThickness = lineT;
                lineM22.Stroke = System.Windows.Media.Brushes.Blue;
                lineM22.X1 = XPix;
                lineM22.X2 = XPix;
                lineM22.Y1 = YPix - 5;
                lineM22.Y2 = YPix + 5;
                lineM22.Name = "line";
                ZIndex++;
                Canvas.SetZIndex(lineM22, ZIndex);
                canvas1.Children.Add(lineM22);

                // 绘制序号文本
                if (showNum > 0)
                {
                    TextBlock tb = new TextBlock();
                    tb.Text = showNum.ToString();
                    tb.Foreground = System.Windows.Media.Brushes.Red;     // 文字红色，和蓝色十字区分
                    tb.FontSize = 10;
                    // 文字偏移：十字右下角，避免压十字；可以按需调偏移值
                    Canvas.SetLeft(tb, XPix + 7);
                    Canvas.SetTop(tb, YPix + 2);
                    ZIndex++;
                    Canvas.SetZIndex(tb, ZIndex);
                    canvas1.Children.Add(tb);
                }
            }
            catch { }
        }

        public void DrawLine1(double X1, double Y1, double X2, double Y2, double lineT, string type, int i)
        {
            try
            {
                Line line1 = new Line();
                Thickness thickness1 = new Thickness(0, 0, 0, 0);
                line1.Margin = thickness1;
                line1.Visibility = System.Windows.Visibility.Visible;
                line1.StrokeThickness = lineT;
                line1.Stroke = System.Windows.Media.Brushes.Yellow;
                line1.StrokeStartLineCap = PenLineCap.Round;
                line1.StrokeEndLineCap = PenLineCap.Round;
                line1.X1 = X1;
                line1.X2 = X2;
                line1.Y1 = Y1;
                line1.Y2 = Y2;
                line1.Name = "TYPE" + "S" + type;
                ZIndex++;
                Canvas.SetZIndex(line1, ZIndex);
                canvas1.Children.Add(line1);

                TextBlock textBlock = new TextBlock();
                textBlock.Name = "textBlock1";
                textBlock.Foreground = System.Windows.Media.Brushes.Blue;
                textBlock.Text = (i + 1).ToString();
                Canvas.SetLeft(textBlock, X1);
                Canvas.SetTop(textBlock, Y1);
                canvas1.Children.Add(textBlock);
            }
            catch { }
        }

        public void DrawPoint1(double X1, double Y1, double lineT, string type, int i)
        {
            try
            {
                Ellipse ellipse = new Ellipse();
                ellipse.Fill = new SolidColorBrush(System.Windows.Media.Colors.Yellow);
                ellipse.StrokeThickness = 1;
                ellipse.Stroke = new SolidColorBrush(System.Windows.Media.Colors.Yellow);
                ellipse.Width = lineT;
                ellipse.Height = lineT;

                Canvas.SetLeft(ellipse, X1 - lineT / 2);
                Canvas.SetTop(ellipse, Y1 - lineT / 2);
                ellipse.Name = "TYPE" + "S" + type;
                ZIndex++;
                Canvas.SetZIndex(ellipse, ZIndex);
                canvas1.Children.Add(ellipse);

                TextBlock textBlock = new TextBlock();
                textBlock.Name = "textBlock1";
                textBlock.Foreground = System.Windows.Media.Brushes.Blue;
                textBlock.Text = (i + 1).ToString();
                Canvas.SetLeft(textBlock, X1 - lineT / 2);
                Canvas.SetTop(textBlock, Y1 - lineT / 2);
                canvas1.Children.Add(textBlock);
            }
            catch { }
        }

        public void DrawArc1(double X1, double Y1, double X2, double Y2, double X3, double Y3, double lineT, string type, int i)
        {
            try
            {
                PointF pt51 = new PointF();
                PointF pt52 = new PointF();
                PointF pt53 = new PointF();
                pt51.X = (float)X1;
                pt51.Y = (float)Y1;
                pt52.X = (float)X2;
                pt52.Y = (float)Y2;
                pt53.X = (float)X3;
                pt53.Y = (float)Y3;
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
                path.Stroke = System.Windows.Media.Brushes.Yellow;
                path.StrokeThickness = lineT;
                path.Name = "TYPE" + "S" + type;
                ZIndex++;
                Canvas.SetZIndex(path, ZIndex);
                canvas1.Children.Add(path);

                TextBlock textBlock = new TextBlock();
                textBlock.Name = "textBlock1";
                textBlock.Foreground = System.Windows.Media.Brushes.Blue;
                textBlock.Text = (i + 1).ToString();
                Canvas.SetLeft(textBlock, cx5 - r5);
                Canvas.SetTop(textBlock, cy5 - r5);
                canvas1.Children.Add(textBlock);
            }
            catch { }
        }

        public void DrawCircel1(double X1, double Y1, double X2, double Y2, double X3, double Y3, double lineT, string type, int i)
        {
            try
            {
                PointF pt1 = new PointF();
                PointF pt2 = new PointF();
                PointF pt3 = new PointF();
                pt1.X = (float)X1;
                pt1.Y = (float)Y1;
                pt2.X = (float)X2;
                pt2.Y = (float)Y2;
                pt3.X = (float)X3;
                pt3.Y = (float)Y3;
                float cx;
                float cy;
                float r;
                CalculateCicular(pt1, pt2, pt3, out cx, out cy, out r);

                Ellipse ellipse5 = new Ellipse();
                ellipse5.StrokeThickness = lineT;
                ellipse5.Stroke = new SolidColorBrush(System.Windows.Media.Colors.Yellow);
                ellipse5.Width = (double)2 * r;
                ellipse5.Height = (double)2 * r;

                Canvas.SetLeft(ellipse5, cx - r);
                Canvas.SetTop(ellipse5, cy - r);
                ellipse5.Name = "TYPE" + "S" + type;
                ZIndex++;
                Canvas.SetZIndex(ellipse5, ZIndex);
                canvas1.Children.Add(ellipse5);

                TextBlock textBlock = new TextBlock();
                textBlock.Name = "textBlock1";
                textBlock.Foreground = System.Windows.Media.Brushes.Blue;
                textBlock.Text = (i + 1).ToString();
                Canvas.SetLeft(textBlock, cx - r);
                Canvas.SetTop(textBlock, cy - r);
                canvas1.Children.Add(textBlock);
            }
            catch { }
        }


        public void DrawPath()
        {
            if (global.PlatformIndexP == 1)
            {
                try
                {
                    double minX, minY, maxX, maxY;
                    MinAndMaxXY(lrParamOrg.dt, lrParamOrg.BaseMarkPoint1, out minX, out minY, out maxX, out maxY);
                    for (int i = 0; i < lrParamOrg.Workpiece; i++)
                    {
                        if (lrParamOrg.BaseMarkPoint1[i].X < minX)
                            minX = lrParamOrg.BaseMarkPoint1[i].X;
                        if (lrParamOrg.BaseMarkPoint1[i].X > maxX)
                            maxX = lrParamOrg.BaseMarkPoint1[i].X;

                        if (lrParamOrg.BaseMarkPoint2[i].X < minX)
                            minX = lrParamOrg.BaseMarkPoint2[i].X;
                        if (lrParamOrg.BaseMarkPoint2[i].X > maxX)
                            maxX = lrParamOrg.BaseMarkPoint2[i].X;

                        if (lrParamOrg.BaseMarkPoint1[i].Y < minY)
                            minY = lrParamOrg.BaseMarkPoint1[i].Y;
                        if (lrParamOrg.BaseMarkPoint1[i].Y > maxY)
                            maxY = lrParamOrg.BaseMarkPoint1[i].Y;

                        if (lrParamOrg.BaseMarkPoint2[i].Y < minY)
                            minY = lrParamOrg.BaseMarkPoint2[i].Y;
                        if (lrParamOrg.BaseMarkPoint2[i].Y > maxY)
                            maxY = lrParamOrg.BaseMarkPoint2[i].Y;
                    }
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
                        XPix = ((canvasWidth) * dstX / Math.Abs(dstX)) * nPercentW;
                        m = Math.Abs(dstX) / canvasWidth;
                        YPix = dstY / m;
                        orgY = (canvasHeight - YPix) / 2;
                    }
                    else
                    {
                        YPix = ((canvasHeight) * dstY / Math.Abs(dstY)) * nPercentH;
                        m = Math.Abs(dstY) / canvasHeight;
                        XPix = dstX / m;
                        orgX = (canvasWidth - XPix) / 2;
                    }

                    double lineT = global.leftParameter.CutterDiameter / m;
                    if (lrParamOrg.Workpiece < 2)
                    {
                        this.Dispatcher.Invoke(new Action(() =>
                        {
                            DrawMark(orgX + (lrParamOrg.BaseMarkPoint1[0].X - minX) / m, orgY + (lrParamOrg.BaseMarkPoint1[0].Y - minY) / m, lineT, 0);

                            DrawMark(orgX + (lrParamOrg.BaseMarkPoint2[0].X - minX) / m, orgY + (lrParamOrg.BaseMarkPoint2[0].Y - minY) / m, lineT, 1);
                        }));
                        orgX1 = orgX + (lrParamOrg.BaseMarkPoint1[0].X - minX) / m;
                        orgY1 = orgY + (lrParamOrg.BaseMarkPoint1[0].Y - minY) / m;
                    }
                    for (int i = 0; i < lrParamOrg.dt.Rows.Count; i++)
                    {
                        switch (Convert.ToInt32(lrParamOrg.dt.Rows[i][11]))
                        {
                            case 1:
                                //DrawDottedLine(lrParamOrg.dt, i, m, orgX, orgY);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine(lrParamOrg.dt, i, m, orgX1, orgY1, lineT);
                                }));
                                break;
                            case 2:
                                //DrawDottedLine(lrParamOrg.dt, i, m, orgX, orgY);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawPoint(lrParamOrg.dt, i, m, orgX1, orgY1, lineT);
                                }));
                                break;
                            case 31:
                                //DrawDottedLine(lrParamOrg.dt, i, m, orgX, orgY);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine(lrParamOrg.dt, i, m, orgX1, orgY1, lineT);
                                }));
                                break;
                            case 32:
                                //DrawDottedLine36(lrParamOrg.dt, i, m, orgX, orgY);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine(lrParamOrg.dt, i, m, orgX1, orgY1, lineT);
                                }));
                                break;
                            case 61:
                                //DrawDottedLine(lrParamOrg.dt, i, m, orgX, orgY);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine(lrParamOrg.dt, i, m, orgX1, orgY1, lineT);
                                }));
                                break;
                            case 62:
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine(lrParamOrg.dt, i, m, orgX1, orgY1, lineT);
                                }));
                                break;
                            case 63:
                                //DrawDottedLine36(lrParamOrg.dt, i, m, orgX, orgY);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine(lrParamOrg.dt, i, m, orgX1, orgY1, lineT);
                                }));
                                break;
                            case 5:
                                //DrawDottedLine(lrParamOrg.dt, i, m, orgX, orgY);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawCircel(lrParamOrg.dt, i, m, orgX1, orgY1, lineT);
                                }));
                                break;
                            case 4:
                                //DrawDottedLine(lrParamOrg.dt, i, m, orgX, orgY);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawArc(lrParamOrg.dt, i, m, orgX1, orgY1, lineT);
                                }));
                                break;
                            case 7:
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawMark(orgX + (lrParamOrg.BaseMarkPoint1[Convert.ToInt32(lrParamOrg.dt.Rows[i][2]) - 1].X - minX) / m, orgY + (lrParamOrg.BaseMarkPoint1[Convert.ToInt32(lrParamOrg.dt.Rows[i][2]) - 1].Y - minY) / m, lineT, (Convert.ToInt32(lrParamOrg.dt.Rows[i][2]) - 1) * 2);
                                    DrawMark(orgX + (lrParamOrg.BaseMarkPoint2[Convert.ToInt32(lrParamOrg.dt.Rows[i][2]) - 1].X - minX) / m, orgY + (lrParamOrg.BaseMarkPoint2[Convert.ToInt32(lrParamOrg.dt.Rows[i][2]) - 1].Y - minY) / m, lineT, (Convert.ToInt32(lrParamOrg.dt.Rows[i][2]) - 1) * 2 + 1);
                                }));
                                orgX1 = orgX + (lrParamOrg.BaseMarkPoint1[Convert.ToInt32(lrParamOrg.dt.Rows[i][2]) - 1].X - minX) / m;
                                orgY1 = orgY + (lrParamOrg.BaseMarkPoint1[Convert.ToInt32(lrParamOrg.dt.Rows[i][2]) - 1].Y - minY) / m;
                                break;
                        }

                    }
                }
                catch
                (Exception ex)
                {
                    global.logger.Info(Lang.T("左平台相机异常") + ex);
                }
            }
            else if (global.PlatformIndexP == 2)
            {
                try
                {
                    double minX, minY, maxX, maxY;
                    MinAndMaxXY(lrParamOrg.dt, lrParamOrg.BaseMarkPoint1, out minX, out minY, out maxX, out maxY);
                    for (int i = 0; i < lrParamOrg.Workpiece; i++)
                    {
                        if (lrParamOrg.BaseMarkPoint1[i].X < minX)
                            minX = lrParamOrg.BaseMarkPoint1[i].X;
                        if (lrParamOrg.BaseMarkPoint1[i].X > maxX)
                            maxX = lrParamOrg.BaseMarkPoint1[i].X;

                        if (lrParamOrg.BaseMarkPoint2[i].X < minX)
                            minX = lrParamOrg.BaseMarkPoint2[i].X;
                        if (lrParamOrg.BaseMarkPoint2[i].X > maxX)
                            maxX = lrParamOrg.BaseMarkPoint2[i].X;

                        if (lrParamOrg.BaseMarkPoint1[i].Y < minY)
                            minY = lrParamOrg.BaseMarkPoint1[i].Y;
                        if (lrParamOrg.BaseMarkPoint1[i].Y > maxY)
                            maxY = lrParamOrg.BaseMarkPoint1[i].Y;

                        if (lrParamOrg.BaseMarkPoint2[i].Y < minY)
                            minY = lrParamOrg.BaseMarkPoint2[i].Y;
                        if (lrParamOrg.BaseMarkPoint2[i].Y > maxY)
                            maxY = lrParamOrg.BaseMarkPoint2[i].Y;
                    }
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
                        XPix = (canvasWidth) * dstX / Math.Abs(dstX);
                        m = Math.Abs(dstX) / canvasWidth;
                        YPix = dstY / m;
                        orgY = (canvasHeight - YPix) / 2;
                    }
                    else
                    {
                        YPix = (canvasHeight) * dstY / Math.Abs(dstY);
                        m = Math.Abs(dstY) / canvasHeight;
                        XPix = dstX / m;
                        orgX = (canvasWidth - XPix) / 2;
                    }
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        mirror = true;
                    }
                    double lineT = global.rightParameter.CutterDiameter / m;
                    if (lrParamOrg.Workpiece < 2)
                    {
                        this.Dispatcher.Invoke(new Action(() =>
                        {
                            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                            {
                                DrawMark(canvasWidth - (orgX + (lrParamOrg.BaseMarkPoint1[0].X - minX) / m), orgY + (lrParamOrg.BaseMarkPoint1[0].Y - minY) / m, lineT, 0);

                                DrawMark(canvasWidth - (orgX + (lrParamOrg.BaseMarkPoint2[0].X - minX) / m), orgY + (lrParamOrg.BaseMarkPoint2[0].Y - minY) / m, lineT, 1);
                            }
                            else
                            {
                                DrawMark(orgX + (lrParamOrg.BaseMarkPoint1[0].X - minX) / m, orgY + (lrParamOrg.BaseMarkPoint1[0].Y - minY) / m, lineT, 0);

                                DrawMark(orgX + (lrParamOrg.BaseMarkPoint2[0].X - minX) / m, orgY + (lrParamOrg.BaseMarkPoint2[0].Y - minY) / m, lineT, 1);
                            }

                        }));

                        orgX1 = orgX + (lrParamOrg.BaseMarkPoint1[0].X - minX) / m;
                        orgY1 = orgY + (lrParamOrg.BaseMarkPoint1[0].Y - minY) / m;
                    }
                    for (int i = 0; i < lrParamOrg.dt.Rows.Count; i++)
                    {
                        switch (Convert.ToInt32(lrParamOrg.dt.Rows[i][11]))
                        {
                            case 1:
                                //DrawDottedLine(lrParamOrg.dt, i, m, orgX, orgY);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine(lrParamOrg.dt, i, m, orgX1, orgY1, lineT, mirror);
                                }));
                                break;
                            case 2:
                                //DrawDottedLine(lrParamOrg.dt, i, m, orgX, orgY);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawPoint(lrParamOrg.dt, i, m, orgX1, orgY1, lineT, mirror);
                                }));
                                break;
                            case 31:
                                //DrawDottedLine(lrParamOrg.dt, i, m, orgX, orgY);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine(lrParamOrg.dt, i, m, orgX1, orgY1, lineT, mirror);
                                }));
                                break;
                            case 32:
                                //DrawDottedLine36(lrParamOrg.dt, i, m, orgX, orgY);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine(lrParamOrg.dt, i, m, orgX1, orgY1, lineT, mirror);
                                }));
                                break;
                            case 61:
                                //DrawDottedLine(lrParamOrg.dt, i, m, orgX, orgY);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine(lrParamOrg.dt, i, m, orgX1, orgY1, lineT, mirror);
                                }));
                                break;
                            case 62:
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine(lrParamOrg.dt, i, m, orgX1, orgY1, lineT, mirror);
                                }));
                                break;
                            case 63:
                                //DrawDottedLine36(lrParamOrg.dt, i, m, orgX, orgY);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine(lrParamOrg.dt, i, m, orgX1, orgY1, lineT, mirror);
                                }));
                                break;
                            case 5:
                                //DrawDottedLine(lrParamOrg.dt, i, m, orgX, orgY);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawCircel(lrParamOrg.dt, i, m, orgX1, orgY1, lineT, mirror);
                                }));
                                break;
                            case 4:
                                //DrawDottedLine(lrParamOrg.dt, i, m, orgX, orgY);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawArc(lrParamOrg.dt, i, m, orgX1, orgY1, lineT, mirror);
                                }));
                                break;
                            case 7:
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawMark(orgX + (lrParamOrg.BaseMarkPoint1[Convert.ToInt32(lrParamOrg.dt.Rows[i][2]) - 1].X - minX) / m, orgY + (lrParamOrg.BaseMarkPoint1[Convert.ToInt32(lrParamOrg.dt.Rows[i][2]) - 1].Y - minY) / m, lineT, (Convert.ToInt32(lrParamOrg.dt.Rows[i][2]) - 1) * 2);

                                    DrawMark(orgX + (lrParamOrg.BaseMarkPoint2[Convert.ToInt32(lrParamOrg.dt.Rows[i][2]) - 1].X - minX) / m, orgY + (lrParamOrg.BaseMarkPoint2[Convert.ToInt32(lrParamOrg.dt.Rows[i][2]) - 1].Y - minY) / m, lineT, (Convert.ToInt32(lrParamOrg.dt.Rows[i][2]) - 1) * 2 + 1);
                                }));

                                orgX1 = orgX + (lrParamOrg.BaseMarkPoint1[Convert.ToInt32(lrParamOrg.dt.Rows[i][2]) - 1].X - minX) / m;
                                orgY1 = orgY + (lrParamOrg.BaseMarkPoint1[Convert.ToInt32(lrParamOrg.dt.Rows[i][2]) - 1].Y - minY) / m;
                                break;
                        }
                    }
                }
                catch
                (Exception ex)
                {
                    global.logger.Info(Lang.T("右平台相机异常") + ex);
                }
            }
        }


        public void MinAndMaxXY(DataTable dt, PointF[] markPoint1, out double minX, out double minY, out double maxX, out double maxY)
        {
            minX = 0;
            maxX = 0;
            minY = 0;
            maxY = 0;
            try
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (Convert.ToInt32(dt.Rows[i][11]) == 7)
                        continue;
                    minX = markPoint1[0].X + Convert.ToDouble(dt.Rows[i][3]);
                    maxX = markPoint1[0].X + Convert.ToDouble(dt.Rows[i][3]);
                    minY = markPoint1[0].Y + Convert.ToDouble(dt.Rows[i][4]);
                    maxY = markPoint1[0].Y + Convert.ToDouble(dt.Rows[i][4]);
                    break;
                }
                int MI = 0;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    switch (dt.Rows[i][11])
                    {
                        case 1:
                            if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][3]) < minX)
                            {
                                minX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][3]);
                            }
                            else if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][3]) > maxX)
                            {
                                maxX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][3]);
                            }

                            if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][4]) < minY)
                            {
                                minY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][4]);
                            }
                            else if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][4]) > maxY)
                            {
                                maxY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][4]);
                            }

                            if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]) < minX)
                            {
                                minX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]);
                            }
                            else if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]) > maxX)
                            {
                                maxX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]);
                            }

                            if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]) < minY)
                            {
                                minY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            else if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]) > maxY)
                            {
                                maxY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            break;
                        case 2:
                            if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][3]) < minX)
                            {
                                minX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][3]);
                            }
                            else if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][3]) > maxX)
                            {
                                maxX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][3]);
                            }

                            if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][4]) < minY)
                            {
                                minY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][4]);
                            }
                            else if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][4]) > maxY)
                            {
                                maxY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][4]);
                            }
                            break;
                        case 31:
                            if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][3]) < minX)
                            {
                                minX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][3]);
                            }
                            else if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][3]) > maxX)
                            {
                                maxX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][3]);
                            }

                            if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][4]) < minY)
                            {
                                minY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][4]);
                            }
                            else if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][4]) > maxY)
                            {
                                maxY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][4]);
                            }

                            if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]) < minX)
                            {
                                minX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]);
                            }
                            else if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]) > maxX)
                            {
                                maxX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]);
                            }

                            if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]) < minY)
                            {
                                minY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            else if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]) > maxY)
                            {
                                maxY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            break;
                        case 32:
                            if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]) < minX)
                            {
                                minX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]);
                            }
                            else if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]) > maxX)
                            {
                                maxX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]);
                            }

                            if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]) < minY)
                            {
                                minY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            else if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]) > maxY)
                            {
                                maxY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            break;
                        case 61:
                            if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][3]) < minX)
                            {
                                minX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][3]);
                            }
                            else if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][3]) > maxX)
                            {
                                maxX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][3]);
                            }

                            if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][4]) < minY)
                            {
                                minY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][4]);
                            }
                            else if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][4]) > maxY)
                            {
                                maxY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][4]);
                            }

                            if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]) < minX)
                            {
                                minX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]);
                            }
                            else if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]) > maxX)
                            {
                                maxX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]);
                            }

                            if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]) < minY)
                            {
                                minY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            else if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]) > maxY)
                            {
                                maxY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            break;
                        case 62:
                            if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]) < minX)
                            {
                                minX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]);
                            }
                            else if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]) > maxX)
                            {
                                maxX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]);
                            }

                            if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]) < minY)
                            {
                                minY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            else if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]) > maxY)
                            {
                                maxY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            break;
                        case 63:
                            if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]) < minX)
                            {
                                minX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]);
                            }
                            else if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]) > maxX)
                            {
                                maxX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]);
                            }

                            if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]) < minY)
                            {
                                minY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            else if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]) > maxY)
                            {
                                maxY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            break;
                        case 5:
                            if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][3]) < minX)
                            {
                                minX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][3]);
                            }
                            else if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][3]) > maxX)
                            {
                                maxX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][3]);
                            }

                            if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][4]) < minY)
                            {
                                minY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][4]);
                            }
                            else if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][4]) > maxY)
                            {
                                maxY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][4]);
                            }

                            if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][5]) < minX)
                            {
                                minX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][5]);
                            }
                            else if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][5]) > maxX)
                            {
                                maxX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][5]);
                            }

                            if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][6]) < minY)
                            {
                                minY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][6]);
                            }
                            else if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][6]) > maxY)
                            {
                                maxY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][6]);
                            }

                            if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]) < minX)
                            {
                                minX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]);
                            }
                            else if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]) > maxX)
                            {
                                maxX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]);
                            }

                            if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]) < minY)
                            {
                                minY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            else if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]) > maxY)
                            {
                                maxY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            break;
                        case 4:
                            if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][3]) < minX)
                            {
                                minX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][3]);
                            }
                            else if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][3]) > maxX)
                            {
                                maxX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][3]);
                            }

                            if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][4]) < minY)
                            {
                                minY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][4]);
                            }
                            else if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][4]) > maxY)
                            {
                                maxY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][4]);
                            }

                            if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][5]) < minX)
                            {
                                minX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][5]);
                            }
                            else if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][5]) > maxX)
                            {
                                maxX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][5]);
                            }

                            if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][6]) < minY)
                            {
                                minY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][6]);
                            }
                            else if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][6]) > maxY)
                            {
                                maxY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][6]);
                            }

                            if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]) < minX)
                            {
                                minX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]);
                            }
                            else if (markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]) > maxX)
                            {
                                maxX = markPoint1[MI].X + Convert.ToDouble(dt.Rows[i][7]);
                            }

                            if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]) < minY)
                            {
                                minY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            else if (markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]) > maxY)
                            {
                                maxY = markPoint1[MI].Y + Convert.ToDouble(dt.Rows[i][8]);
                            }
                            break;
                        case 7:
                            MI = Convert.ToInt32(dt.Rows[i][2]) - 1;
                            break;
                    }
                }
                if (minX == 0 && maxX == 0 && minY == 0 && maxY == 0)
                {
                    minX = markPoint1[0].X;
                    maxX = markPoint1[0].X;
                    minY = markPoint1[0].Y;
                    maxY = markPoint1[0].Y;
                }
            }
            catch
            (Exception ex)
            {
                global.logger.Info(Lang.T("MinAndMaxXY相机异常") + ex);
            }
        }

        public void DrawMark(double XPix, double YPix, double lineT, int i)
        {
            try
            {
                Line lineM21 = new Line();
                Thickness thickness = new Thickness(0, 0, 0, 0);
                lineM21.Margin = thickness;
                lineM21.Visibility = System.Windows.Visibility.Visible;
                lineM21.StrokeThickness = lineT;
                lineM21.Stroke = System.Windows.Media.Brushes.Green;
                lineM21.X1 = XPix - 5 - lineT / 2;
                lineM21.X2 = XPix + 5 + lineT / 2;
                lineM21.Y1 = YPix;
                lineM21.Y2 = YPix;
                lineM21.Name = "mark1" + i.ToString();
                canvas1.Children.Add(lineM21);
                canvas1.RegisterName("mark1" + i.ToString(), lineM21);
                Line lineM22 = new Line();
                thickness = new Thickness(0, 0, 0, 0);
                lineM22.Margin = thickness;
                lineM22.Visibility = System.Windows.Visibility.Visible;
                lineM22.StrokeThickness = lineT;
                lineM22.Stroke = System.Windows.Media.Brushes.Green;
                lineM22.X1 = XPix;
                lineM22.X2 = XPix;
                lineM22.Y1 = YPix - 5 - lineT / 2;
                lineM22.Y2 = YPix + 5 + lineT / 2;
                lineM22.Name = "mark2" + i.ToString();
                canvas1.Children.Add(lineM22);
                canvas1.RegisterName("mark2" + i.ToString(), lineM22);
                if (global.systemParameter.FoolProof)
                {
                    Line lineM23 = new Line();
                    thickness = new Thickness(0, 0, 0, 0);
                    lineM23.Margin = thickness;
                    lineM23.Visibility = System.Windows.Visibility.Visible;
                    lineM23.StrokeThickness = lineT;
                    lineM23.Stroke = System.Windows.Media.Brushes.Green;
                    lineM23.X1 = XPix - 5 - lineT / 2;
                    lineM23.X2 = XPix + 5 + lineT / 2;
                    lineM23.Y1 = YPix;
                    lineM23.Y2 = YPix;
                    lineM23.Name = "FoolMark";
                    canvas1.Children.Add(lineM23);
                    canvas1.RegisterName("FoolMark", lineM23);
                }

                // 绘制序号文本
                if (i+1 > 0)
                {
                    TextBlock tb = new TextBlock();
                    tb.Text = (i+1).ToString();
                    tb.Foreground = System.Windows.Media.Brushes.Red;     // 文字红色，和蓝色十字区分
                    tb.FontSize = 10;
                    // 文字偏移：十字右下角，避免压十字；可以按需调偏移值
                    Canvas.SetLeft(tb, XPix + 7);
                    Canvas.SetTop(tb, YPix + 2);
                    ZIndex++;
                    Canvas.SetZIndex(tb, ZIndex);
                    canvas1.Children.Add(tb);
                }

            }
            catch
           (Exception ex)
            {
                global.logger.Info(Lang.T("DrawMark相机异常") + ex);
            }
        }

        public void DrawLine(DataTable dt, int i, double m, double orgX, double orgY, double lineT, bool mirror = false)
        {
            try
            {
                Line line1 = new Line();
                Thickness thickness1 = new Thickness(0, 0, 0, 0);
                line1.Margin = thickness1;
                line1.Visibility = System.Windows.Visibility.Visible;
                line1.StrokeThickness = lineT;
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
                line1.Name = "line" + i.ToString();
                canvas1.Children.Add(line1);
                canvas1.RegisterName("line" + i.ToString(), line1);
                TextBlock textBlock = new TextBlock();
                textBlock.Foreground = System.Windows.Media.Brushes.Blue;
                textBlock.Text = (i + 1).ToString();
                Canvas.SetLeft(textBlock, line1.X1);
                Canvas.SetTop(textBlock, line1.Y1);
                canvas1.Children.Add(textBlock);
            }
            catch
            (Exception ex)
            {
                global.logger.Info(Lang.T("DrawLine相机异常") + ex);
            }
        }

        public void DrawCircel(DataTable dt, int i, double m, double orgX, double orgY, double lineT, bool mirror = false)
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
                ellipse5.StrokeThickness = lineT;
                ellipse5.Stroke = new SolidColorBrush(System.Windows.Media.Colors.White); ;
                ellipse5.Width = (double)2 * r;
                ellipse5.Height = (double)2 * r;
                //椭圆对象相对于父容器对象Canvas的位置，左边距、上边距
                Canvas.SetLeft(ellipse5, cx - r);
                Canvas.SetTop(ellipse5, cy - r);
                ellipse5.Name = "ellipse2" + i.ToString();
                canvas1.Children.Add(ellipse5);
                canvas1.RegisterName("ellipse2" + i.ToString(), ellipse5);
                TextBlock textBlock = new TextBlock();
                textBlock.Foreground = System.Windows.Media.Brushes.Blue;
                textBlock.Text = (i + 1).ToString();
                Canvas.SetLeft(textBlock, cx - r);
                Canvas.SetTop(textBlock, cy - r);
                canvas1.Children.Add(textBlock);
            }
            catch (Exception ex) { global.logger.Info(Lang.T("DrawCircel相机异常") + ex); }
        }

        public void DrawArc(DataTable dt, int i, double m, double orgX, double orgY, double lineT, bool mirror = false)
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
                path.StrokeThickness = lineT;
                path.Name = "path" + i.ToString();
                canvas1.Children.Add(path);
                canvas1.RegisterName("path" + i.ToString(), path);
                TextBlock textBlock = new TextBlock();
                textBlock.Foreground = System.Windows.Media.Brushes.Blue;
                textBlock.Text = (i + 1).ToString();
                Canvas.SetLeft(textBlock, cx5 - r5);
                Canvas.SetTop(textBlock, cy5 - r5);
                canvas1.Children.Add(textBlock);
            }
            catch (Exception ex) { global.logger.Info(Lang.T("DrawArc相机异常") + ex); }
        }

        public void DrawPoint(DataTable dt, int i, double m, double orgX, double orgY, double lineT, bool mirror = false)
        {
            try
            {
                Ellipse ellipse = new Ellipse();
                ellipse.Fill = new SolidColorBrush(System.Windows.Media.Colors.White);
                ellipse.StrokeThickness = 1;
                ellipse.Stroke = new SolidColorBrush(System.Windows.Media.Colors.White);
                ellipse.Width = lineT;
                ellipse.Height = lineT;
                //椭圆对象相对于父容器对象Canvas的位置，左边距、上边距
                if (mirror)
                {
                    Canvas.SetLeft(ellipse, canvasWidth - (orgX + Convert.ToDouble(dt.Rows[i][3]) / m - (lineT / 2)));
                }
                else
                {
                    Canvas.SetLeft(ellipse, orgX + Convert.ToDouble(dt.Rows[i][3]) / m - (lineT / 2));
                }
                Canvas.SetTop(ellipse, orgY + Convert.ToDouble(dt.Rows[i][4]) / m - (lineT / 2));
                ellipse.Name = "ellipse2" + i.ToString();
                canvas1.Children.Add(ellipse);
                canvas1.RegisterName("ellipse2" + i.ToString(), ellipse);
                TextBlock textBlock = new TextBlock();
                textBlock.Foreground = System.Windows.Media.Brushes.Blue;
                textBlock.Text = (i + 1).ToString();
                if (mirror)
                {
                    Canvas.SetLeft(textBlock, canvasWidth - (orgX + Convert.ToDouble(dt.Rows[i][3]) / m - (lineT / 2)));
                }
                else
                {
                    Canvas.SetLeft(textBlock, orgX + Convert.ToDouble(dt.Rows[i][3]) / m - (lineT / 2));
                }
                Canvas.SetTop(textBlock, orgY + Convert.ToDouble(dt.Rows[i][4]) / m - (lineT / 2));
                canvas1.Children.Add(textBlock);
            }
            catch (Exception ex) { global.logger.Info(Lang.T("DrawPoint相机异常") + ex); }
        }


        private void DeletePath1()
        {
            if (global.PlatformIndexP == 1 || global.PlatformIndexP == 2)
            {
                try
                {
                    for (int i = 0; i < canvas1.Children.Count; i++)
                    {
                        if (canvas1.Children[i].GetType().Name == "Line")
                        {
                            var line = canvas1.Children[i] as System.Windows.Shapes.Line;
                            if (line.Name == "line" || line.Name.Contains("TYPE"))
                            {
                                canvas1.Children.RemoveAt(i);
                                i--;
                            }
                        }
                        else if (canvas1.Children[i].GetType().Name == "Ellipse")
                        {
                            var ellipse = canvas1.Children[i] as System.Windows.Shapes.Ellipse;

                            if (ellipse.Name.Contains("TYPE"))
                            {
                                canvas1.Children.RemoveAt(i);
                                i--;
                            }
                        }
                        else if (canvas1.Children[i].GetType().Name == "Path")
                        {
                            var path = canvas1.Children[i] as System.Windows.Shapes.Path;

                            if (path.Name.Contains("TYPE"))
                            {
                                canvas1.Children.RemoveAt(i);
                                i--;
                            }
                        }
                        else if (canvas1.Children[i].GetType().Name == "TextBlock")
                        {
                            var textBlock = canvas1.Children[i] as TextBlock;

                            if (textBlock.Name.Contains("textBlock1"))
                            {
                                canvas1.Children.RemoveAt(i);
                                i--;
                            }
                        }
                    }
                }
                catch
                { }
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

        public System.Windows.Shapes.Line line = null;
        public System.Windows.Shapes.Ellipse ellipse = null;
        public System.Windows.Shapes.Path path = null;
        public void CurPath(int ix, int type)
        {
            try
            {
                switch (type)
                {
                    case 1:
                    case 31:
                    case 32:
                    case 61:
                    case 62:
                    case 63:
                        line = (System.Windows.Shapes.Line)canvas1.FindName("line" + ix.ToString());
                        if (line != null)
                            line.Stroke = System.Windows.Media.Brushes.Red;
                        break;
                    case 2:
                    case 5:
                        ellipse = (System.Windows.Shapes.Ellipse)canvas1.FindName("ellipse2" + ix.ToString());
                        if (ellipse != null)
                        {
                            ellipse.Fill = new SolidColorBrush(System.Windows.Media.Colors.Red);
                            ellipse.Stroke = new SolidColorBrush(System.Windows.Media.Colors.Red);
                        }
                        break;
                    case 4:
                        path = (System.Windows.Shapes.Path)canvas1.FindName("path" + ix.ToString());
                        if (path != null)
                            path.Stroke = System.Windows.Media.Brushes.Red;
                        break;
                    case 7:
                        line = (System.Windows.Shapes.Line)canvas1.FindName("mark1" + ix.ToString());
                        if (line != null)
                            line.Stroke = System.Windows.Media.Brushes.Red;
                        line = (System.Windows.Shapes.Line)canvas1.FindName("mark2" + ix.ToString());
                        if (line != null)
                            line.Stroke = System.Windows.Media.Brushes.Red;
                        if (global.systemParameter.FoolProof)
                        {
                            line = (System.Windows.Shapes.Line)canvas1.FindName("FoolMark");
                            if (line != null)
                                line.Stroke = System.Windows.Media.Brushes.Red;
                        }
                        break;
                }
            }
            catch
            (Exception ex)
            {
                global.logger.Info(Lang.T("CalculateCicular相机异常") + ex);
            }
        }

        public void AllPath()
        {
            try
            {
                for (int i = 0; i < canvas1.Children.Count; i++)
                {
                    if (canvas1.Children[i].GetType().Name == "Line")
                    {
                        var line = canvas1.Children[i] as System.Windows.Shapes.Line;
                        if (line.Name.Contains("line"))
                        {
                            line.Stroke = System.Windows.Media.Brushes.White;
                        }
                        else if (line.Name.Contains("mark"))
                        {
                            line.Stroke = System.Windows.Media.Brushes.Green;
                        }
                    }
                    else if (canvas1.Children[i].GetType().Name == "Ellipse")
                    {
                        var ellipse = canvas1.Children[i] as System.Windows.Shapes.Ellipse;

                        if (ellipse.Name.Contains("ellipse2"))
                        {
                            ellipse.Fill = new SolidColorBrush(System.Windows.Media.Colors.White);
                            ellipse.Stroke = new SolidColorBrush(System.Windows.Media.Colors.White);
                        }
                    }
                    else if (canvas1.Children[i].GetType().Name == "Path")
                    {
                        var path = canvas1.Children[i] as System.Windows.Shapes.Path;

                        if (path.Name.Contains("path"))
                        {
                            path.Stroke = System.Windows.Media.Brushes.White;
                        }
                    }
                }
            }
            catch (Exception ex) { global.logger.Info(Lang.T("AllPath相机异常") + ex); }
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            MainWindow.mainWindow.Window_PreviewKeyDown(sender, e);
        }
    }
}
