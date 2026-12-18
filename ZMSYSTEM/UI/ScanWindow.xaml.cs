using Seprays.Model.Localization;
using EdgeAlignInspect;
using HalconDotNet;
using Seprays.Camera;
using Seprays.Core;
using Seprays.Core.Control;
using Seprays.Core.Tools;
using Seprays.Model;
using Seprays.Motion;
using Seprays.Platform;
using Seprays.Vision;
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
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using ZMSYSTEM.Common;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;

namespace ZMSYSTEM.UI
{
    /// <summary>
    /// ScanWindow.xaml 的交互逻辑
    /// </summary>
    public partial class ScanWindow : Window
    {
        private const string ThisFile = "ScanWindow";
        bool STOP = false;
        private DispatcherTimer dpTimer; //在UI线程中，当UI线程暂停时，dpTimer也会中断。
        private Line lineV = new Line();
        private Line lineH = new Line();
        private Line lineD = new Line();
        private Line lineV1 = new Line();
        private Line lineV2 = new Line();
        private Line lineH1 = new Line();
        private Line lineH2 = new Line();
        private Line lineSV = new Line();
        private Line lineSH = new Line();
        private int STEP = 0;
        private static int MarkIndex = 0;
        private static int CurMarkIndex = 0;
        private int PathTypeStep = 0;
        private Thread platformThread = null;
        public static bool pTRun = true;
        public static int InsertPos = 0;
        public DataTable dt = new DataTable();
        public PointF BaseMarkPoint1 = new PointF();
        public PointF BaseMarkPoint2 = new PointF();
        private int FSTEP = 0;
        public static bool Shot = false;
        public int snAxis;

        private int ix;
        private int iy;

        public int ZIndex = 0;

        public static bool uRun = false;
        public static int PathIndex = 0;
        public static int USTEP = 0;
        public static bool cRun = false;
        public static int CSTEP = 0;
        public string msg = "";
        public PointF StartMarkPoint = new PointF();
        public PointF EndXMarkPoint = new PointF();
        public PointF EndYMarkPoint = new PointF();
        public double canvasWidth = 0;
        public double canvasHeight = 0;
        public LRParam lrParamOrg;
        public List<DataTable> ds = new List<DataTable>();
        public int MSINDEX = 0;
        public int Workpiece = 0;
        public int rowIndexM = 0;
        public int columnIndexM = 0;
        public float TrimSpeed = 0.01f;
        public long orgExposureTime;
        public long orgSaturation;
        public float orgGamma;
        private int MoErr = 0;
        private bool InitCompleted = false;
        private TaskState state = TaskState.IDEL;
        private float ResolutionX;
        private float ResolutionY;
        private ICamera camera;
        private bool stopScanFlag = false;
        public static PathViewWindow pathViewWindow = null;

        public ScanWindow()
        {
            InitializeComponent();

            dpTimer = new DispatcherTimer();
            dpTimer.Interval = TimeSpan.FromMilliseconds(100);
            dpTimer.Tick += Dptimer_Tick;
            dpTimer.Start();
            MainWindow.cameraPage.CameraSwitch(false);
            if (global.Camera_Ret)
            {
                Thread Camera1Thread = new Thread(new ThreadStart(Camera1ThreadFun));
                Camera1Thread.IsBackground = true;
                Camera1Thread.Start();
            }

            MainWindow.mainWindow.dpTimer.Stop();

            ResolutionX = global.systemParameter.ResolutionX;
            ResolutionY = global.systemParameter.ResolutionY;
            camera = global.cameraOne;
            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter && global.CurrPlat.PlatName == 2)
            {
                ResolutionX = global.systemParameter.ResolutionX2;
                ResolutionY = global.systemParameter.ResolutionY2;
                camera = global.cameraTwo;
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
            
            global.Machine.SetMachineState(MachineState.OPERATE);
            DataGrid.Focusable = false;
        }

        private void Cb_1Plate_Checked(object sender, RoutedEventArgs e)
        {
            global.CurrPlat.RecvEvent -= CurrPlat_RecvEvent;
            global.CurrPlat = global.LPlat;
            global.CurrCut = global.LCut;
            global.CurrPlat.RecvEvent += CurrPlat_RecvEvent;
        }

        private void Cb_2Plate_Checked(object sender, RoutedEventArgs e)
        {
            global.CurrPlat.RecvEvent -= CurrPlat_RecvEvent;
            global.CurrPlat = global.RPlat;
            global.CurrCut = global.RCut;
            global.CurrPlat.RecvEvent += CurrPlat_RecvEvent;
        }

        private object _obj = new object();
        private void CurrPlat_RecvEvent(string sType, int flag)
        {
            //限制整版扫描过程中按下平台
            if (stopScanFlag)
            {
                return;
            }
            if (global.CurrPlat.PlatName==1)
            {
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    global.MouseWidth = global.leftParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Width / (global.systemParameter.ResolutionX * global.CameraView_Width);
                    global.MouseHeight = global.leftParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Height / (global.systemParameter.ResolutionY * global.CameraView_Height);
                    MainWindow.cameraPage.SetCursor(1);
                }));

            }
            else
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
            }

            lock (_obj)
            {
               
                if (!CheckPathData(global.CurrPlat.PlatName))
                    return;

                if (status1 == 2)
                {
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请退出新增操作"), MessageButton.Yes, MessageLevel.None);
                    return;
                }
                if (status2 == 2)
                {
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请退出插入操作"), MessageButton.Yes, MessageLevel.None);
                    return;
                }
                if (status3 == 2)
                {
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请退出删除操作"), MessageButton.Yes, MessageLevel.None);
                    return;
                }
                if (status4 == 2)
                {
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请退出复制操作"), MessageButton.Yes, MessageLevel.None);
                    return;
                }
                if (status5 == 2)
                {
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请退出检视操作"), MessageButton.Yes, MessageLevel.None);
                    return;
                }
                if (status6 == 2)
                {
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请退出修正操作"), MessageButton.Yes, MessageLevel.None);
                    return;
                }
                if (status7 == 2)
                {
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请退出偏移操作"), MessageButton.Yes, MessageLevel.None);
                    return;
                }

                STOP = true;
                MarkRun = false;
                pTRun = false;
                if (!STOP || MarkRun || pTRun)
                {
                    return;
                }

                MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("是否退出整版扫描界面"), MessageButton.Yes, MessageLevel.None);
                if (r.Type == ResultType.Yes)
                {
                    int err = 0;
                    bool ret = true;
                    ret = global.CurrCut.MoveToSafePos(ref err);
                    if (!ret)
                    {
                        string msg = "";
                        Enum e = EnumTool.GetEnumByValue(typeof(SystemErr), err.ToString());
                        if (string.IsNullOrEmpty(msg))
                            msg = EnumTool.GetEnumDescription(e);
                        Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
                    }

                    Common.Common.EnvironmentLights(global.CurrPlat.PlatName, false);
                    EnabledUI(global.CurrPlat.PlatName, false);
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        Bt_Exit_Click(null, null);
                    });
                    
                }
            }

        }

        private void Dptimer_Tick(object sender, EventArgs e)
        {
            try
            {
                float curpos = 0;
                float curposX = 0;
                float curposY1 = 0;
                float curposY2 = 0;
                int err = 0;
                int nAxis = global.CurrCut.AxisZ;
                global.motion.GetPosition(nAxis, ref curpos, ref err);

                Label_Value_Z.Content = curpos.ToString();
                nAxis = global.CurrCut.AxisX;
                global.motion.GetPosition(nAxis, ref curposX, ref err);

                Label_Value_X.Content = curposX.ToString("f3");
                nAxis = global.LPlat.DevParameter.AxisIndex;

                global.motion.GetPosition(nAxis, ref curposY1, ref err);
                //curposY1 = global.MotionIO.allmpos[nAxis];
                Label_Value_Y1.Content = curposY1.ToString("f3");
                if (global.RPlat != null)
                {
                    nAxis = global.RPlat.DevParameter.AxisIndex;
                    global.motion.GetPosition(nAxis, ref curposY2, ref err);

                    Label_Value_Y2.Content = curposY2.ToString();
                }
                if (global.CurrPlat != null)
                {
                    if (global.CurrPlat.PlatName == 1)
                    {
                        double stX = (curposX - global.leftParameter.StartScanPoint.X) * img1.Width / (ResolutionX * global.CameraView_Width * global.leftParameter.nx);
                        double stY = (curposY1 - global.leftParameter.StartScanPoint.Y) * img1.Height / (ResolutionY * global.CameraView_Height * global.leftParameter.ny);
                        Canvas.SetLeft(rectS2, stX - rectS2.Width / 2);
                        Canvas.SetTop(rectS2, stY - rectS2.Height / 2);

                        lineSV.X1 = stX;
                        lineSV.X2 = stX;
                        lineSV.Y1 = stY - rectS2.Height / 2;
                        lineSV.Y2 = stY + rectS2.Height / 2;

                        lineSH.X1 = stX - rectS2.Width / 2;
                        lineSH.X2 = stX + rectS2.Width / 2;
                        lineSH.Y1 = stY;
                        lineSH.Y2 = stY;

                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        double stX = (curposX - global.rightParameter.StartScanPoint.X) * img1.Width / (ResolutionX * global.CameraView_Width * global.rightParameter.nx);
                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                        {
                            stX = (global.rightParameter.StartScanPoint.X - curposX) * img1.Width / (ResolutionX * global.CameraView_Width * global.rightParameter.nx);
                        }

                        double stY = (curposY2 - global.rightParameter.StartScanPoint.Y) * img1.Height / (ResolutionY * global.CameraView_Height * global.rightParameter.ny);

                        Canvas.SetLeft(rectS2, stX - rectS2.Width / 2);
                        Canvas.SetTop(rectS2, stY - rectS2.Height / 2);

                        lineSV.X1 = stX;
                        lineSV.X2 = stX;
                        lineSV.Y1 = stY - rectS2.Height / 2;
                        lineSV.Y2 = stY + rectS2.Height / 2;

                        lineSH.X1 = stX - rectS2.Width / 2;
                        lineSH.X2 = stX + rectS2.Width / 2;
                        lineSH.Y1 = stY;
                        lineSH.Y2 = stY;
                    }
                }
            }
            catch
            { }
        }

        public static bool MarkRun = false;


        private void EnabledUI(int PlatformIndex, bool Enable)
        {
            try
            {
                try
                {
                    Dispatcher.Invoke(new Action(() =>
                    {
                        WaitingBox.Show(this, () =>
                        {
                            if (PlatformIndex == 1)
                            {
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {

                                    Btn_CameraFocalDistance.IsEnabled = Enable;
                                    Slider_Saturation.IsEnabled = Enable;
                                    Slider_ContrastRotio.IsEnabled = Enable;
                                    Slider_ExposureTime.IsEnabled = Enable;
                                    Tb_ExposureTime.IsEnabled = Enable;
                                    Cb_MillingCutterMarkLine.IsEnabled = Enable;
                                    Btn_Program1.IsEnabled = Enable;
                                    Btn_Program2.IsEnabled = Enable;
                                    Btn_Program3.IsEnabled = Enable;
                                    Btn_Program4.IsEnabled = Enable;
                                    Btn_Program5.IsEnabled = Enable;
                                    Btn_Program6.IsEnabled = Enable;
                                    Btn_Program7.IsEnabled = Enable;
                                    Bt_StartScan.IsEnabled = Enable;
                                    Bt_StopScan.IsEnabled = Enable;
                                    DataGrid.IsEnabled = Enable;
                                }));
                                if (Enable)
                                {
                                    BinaryFormatterClass.filename = global.systemParameter.LeftProjPath + "\\" + global.systemParameter.LeftProjName;
                                    global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;
                                    lrParamOrg = BinaryFormatterClass.Deserialize() as LRParam;
                                    global.leftParameter.KeySt = -1;
                                    lrParamOrg.KeySt = -1;
                                    if (global.leftParameter.dt == null)
                                    {
                                        global.leftParameter.dt = new System.Data.DataTable();
                                        global.leftParameter.InitDataTable();
                                    }
                                    snAxis = global.LPlat.DevParameter.AxisIndex;
                                    BaseMarkPoint1 = global.leftParameter.BaseMarkPoint1[0];
                                    BaseMarkPoint2 = global.leftParameter.BaseMarkPoint2[0];

                                    this.Dispatcher.Invoke(new Action(() =>
                                    {
                                        //this.DataGrid.ItemsSource = dt.DefaultView;
                                        //this.DataGrid.UpdateLayout();
                                        if (global.leftParameter.ho_ImageScan != null)
                                        {
                                            Bitmap bitmap = (Bitmap)global.leftParameter.ho_ImageScan.Clone();
                                            if (bitmap != null)
                                            {
                                                img1.Source = ToBitmapSource1(bitmap);
                                            }
                                        }
                                        Workpiece = global.leftParameter.Workpiece;
                                        if (global.leftParameter.Workpiece > 1)
                                        {
                                            MuchMarkGrid.Visibility = Visibility.Visible;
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

                                            dt = ds[0].Copy();
                                            for (int i = 0; i < dt.Rows.Count; i++)
                                                dt.Rows[i][0] = (i + 1).ToString();
                                        }
                                        else
                                        {
                                            dt = global.leftParameter.dt.Copy();
                                            MuchMarkGrid.Visibility = Visibility.Hidden;
                                        }
                                        RefreshDataGridFun();
                                    }));
                                    float dx = Math.Abs(global.leftParameter.EndScanPoint.X - global.leftParameter.StartScanPoint.X);
                                    float dy = Math.Abs(global.leftParameter.EndScanPoint.Y - global.leftParameter.StartScanPoint.Y);
                                    global.leftParameter.nx = (int)(dx / (global.CameraView_Width * ResolutionX));
                                    if (dx % (global.CameraView_Width * ResolutionX) != 0)
                                        global.leftParameter.nx = global.leftParameter.nx + 1;
                                    global.leftParameter.ny = (int)(dy / (global.CameraView_Height * ResolutionY));
                                    if (dy % (global.CameraView_Height * ResolutionY) != 0)
                                        global.leftParameter.ny = global.leftParameter.ny + 1;
                                    if (global.leftParameter.ny == 0)
                                        global.leftParameter.ny = 1;
                                    if (global.leftParameter.nx == 0)
                                        global.leftParameter.nx = 1;
                                    this.Dispatcher.Invoke(new Action(() =>
                                    {

                                        double pf = global.leftParameter.ny * (global.CameraView_Height * ResolutionY) / (global.leftParameter.nx * (global.CameraView_Width * ResolutionX));
                                        if (pf > canvas1.Height / canvas1.Width)
                                        {

                                            img1.Width = canvas1.Height / pf;
                                            img1.Height = canvas1.Height;
                                        }
                                        else
                                        {
                                            img1.Width = canvas1.Width;
                                            img1.Height = canvas1.Width * pf;
                                        }
                                        double MouseWidth = img1.Width / global.leftParameter.nx;
                                        double MouseHeight = img1.Height / global.leftParameter.ny;
                                        rectS2.Width = MouseWidth;
                                        rectS2.Height = MouseHeight;
                                        Canvas.SetLeft(rectS2, 0);
                                        Canvas.SetTop(rectS2, 0);

                                        DeletePath1();
                                        ZIndex = 0;

                                    }));
                                    DrawPath1();
                                    this.Dispatcher.Invoke(new Action(() =>
                                    {
                                        ZIndex++;
                                        rectS2.Visibility = Visibility.Visible;
                                        Canvas.SetZIndex(rectS2, ZIndex);
                                        lineSV = new Line();
                                        Thickness thickness = new Thickness(0, 0, 0, 0);
                                        lineSV.Margin = thickness;
                                        lineSV.Visibility = System.Windows.Visibility.Visible;
                                        lineSV.StrokeThickness = 1;
                                        lineSV.Stroke = System.Windows.Media.Brushes.Red;
                                        lineSV.X1 = rectS2.Width / 2;
                                        lineSV.X2 = rectS2.Width / 2;
                                        lineSV.Y1 = 0;
                                        lineSV.Y2 = rectS2.Height;
                                        ZIndex++;
                                        Canvas.SetZIndex(lineSV, ZIndex);

                                        lineSH = new Line();
                                        lineSH.Margin = thickness;
                                        lineSH.Visibility = System.Windows.Visibility.Visible;
                                        lineSH.StrokeThickness = 1;
                                        lineSH.Stroke = System.Windows.Media.Brushes.Red;
                                        lineSH.X1 = 0;
                                        lineSH.X2 = rectS2.Width;
                                        lineSH.Y1 = rectS2.Height / 2;
                                        lineSH.Y2 = rectS2.Height / 2;
                                        ZIndex++;
                                        Canvas.SetZIndex(lineSH, ZIndex);
                                        canvas1.Children.Add(lineSV);
                                        canvas1.Children.Add(lineSH);
                                    }));
                                }
                            }
                            else if (PlatformIndex == 2)
                            {
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    Btn_CameraFocalDistance.IsEnabled = Enable;
                                    Slider_Saturation.IsEnabled = Enable;
                                    Slider_ContrastRotio.IsEnabled = Enable;
                                    Slider_ExposureTime.IsEnabled = Enable;
                                    Tb_ExposureTime.IsEnabled = Enable;
                                    Cb_MillingCutterMarkLine.IsEnabled = Enable;
                                    Btn_Program1.IsEnabled = Enable;
                                    Btn_Program2.IsEnabled = Enable;
                                    Btn_Program3.IsEnabled = Enable;
                                    Btn_Program4.IsEnabled = Enable;
                                    Btn_Program5.IsEnabled = Enable;
                                    Btn_Program6.IsEnabled = Enable;
                                    Btn_Program7.IsEnabled = Enable;
                                    Bt_StartScan.IsEnabled = Enable;
                                    Bt_StopScan.IsEnabled = Enable;
                                    DataGrid.IsEnabled = Enable;
                                }));
                                if (Enable)
                                {
                                    BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.RightProjPath, global.systemParameter.RightProjName);
                                    global.rightParameter = BinaryFormatterClass.Deserialize() as LRParam;
                                    lrParamOrg = BinaryFormatterClass.Deserialize() as LRParam;
                                    global.rightParameter.KeySt = -1;
                                    lrParamOrg.KeySt = -1;
                                    if (global.rightParameter.dt == null)
                                    {
                                        global.rightParameter.dt = new System.Data.DataTable();
                                        global.rightParameter.InitDataTable();
                                    }
                                    snAxis = global.RPlat.DevParameter.AxisIndex;
                                    BaseMarkPoint1 = global.rightParameter.BaseMarkPoint1[0];
                                    BaseMarkPoint2 = global.rightParameter.BaseMarkPoint2[0];
                                    //dt = global.rightParameter.dt.Copy();
                                    this.Dispatcher.Invoke(new Action(() =>
                                    {
                                        //RefreshDataGridFun();
                                        // Cb_PlungeCutCheck.IsChecked = global.rightParameter.PlungeCutCheck;
                                        // Cb_BackCutCheck.IsChecked = global.rightParameter.BackCutCheck;
                                        //this.DataGrid.ItemsSource = dt.DefaultView;
                                        //this.DataGrid.UpdateLayout();
                                        if (global.rightParameter.ho_ImageScan != null)
                                        {
                                            Bitmap bitmap = (Bitmap)global.rightParameter.ho_ImageScan.Clone();
                                            if (bitmap != null)
                                            {
                                                img1.Source = ToBitmapSource1(bitmap);
                                            }
                                        }
                                        Workpiece = global.rightParameter.Workpiece;
                                        if (global.rightParameter.Workpiece > 1)
                                        {
                                            MuchMarkGrid.Visibility = Visibility.Visible;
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

                                            dt = ds[0].Copy();
                                            for (int i = 0; i < dt.Rows.Count; i++)
                                                dt.Rows[i][0] = (i + 1).ToString();
                                        }
                                        else
                                        {
                                            dt = global.rightParameter.dt.Copy();
                                            MuchMarkGrid.Visibility = Visibility.Hidden;
                                        }
                                        RefreshDataGridFun();
                                    }));
                                    float dx = Math.Abs(global.rightParameter.EndScanPoint.X - global.rightParameter.StartScanPoint.X);
                                    float dy = Math.Abs(global.rightParameter.EndScanPoint.Y - global.rightParameter.StartScanPoint.Y);
                                    global.rightParameter.nx = (int)(dx / (global.CameraView_Width * ResolutionX));
                                    if (dx % (global.CameraView_Width * ResolutionX) != 0)
                                        global.rightParameter.nx = global.rightParameter.nx + 1;
                                    global.rightParameter.ny = (int)(dy / (global.CameraView_Height * ResolutionY));
                                    if (dy % (global.CameraView_Height * ResolutionY) != 0)
                                        global.rightParameter.ny = global.rightParameter.ny + 1;
                                    if (global.rightParameter.ny == 0)
                                        global.rightParameter.ny = 1;
                                    if (global.rightParameter.nx == 0)
                                        global.rightParameter.nx = 1;
                                    this.Dispatcher.Invoke(new Action(() =>
                                    {
                                        double pf = global.rightParameter.ny * (global.CameraView_Height * ResolutionY) / (global.rightParameter.nx * (global.CameraView_Width * ResolutionX));
                                        if (pf > canvas1.Height / canvas1.Width)
                                        {
                                            img1.Width = canvas1.Height / pf;
                                            img1.Height = canvas1.Height;
                                            global.rightParameter.ns = global.rightParameter.ny;
                                        }
                                        else
                                        {
                                            img1.Width = canvas1.Width;
                                            img1.Height = canvas1.Width * pf;
                                            global.rightParameter.ns = global.rightParameter.nx;
                                        }
                                        double MouseWidth = img1.Width / global.rightParameter.nx;
                                        double MouseHeight = img1.Height / global.rightParameter.ny;

                                        //Bitmap bitmap1 = new Bitmap((int)MouseWidth, (int)MouseHeight, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                                        //SetCursor1(bitmap1);
                                        rectS2.Width = MouseWidth;
                                        rectS2.Height = MouseHeight;
                                        //Canvas.SetLeft(rectS2, 0);
                                        //Canvas.SetTop(rectS2, 0);

                                        DeletePath1();
                                        ZIndex = 0;


                                    }));
                                    DrawPath1();
                                    this.Dispatcher.Invoke(new Action(() =>
                                    {
                                        ZIndex++;
                                        rectS2.Visibility = Visibility.Visible;
                                        Canvas.SetZIndex(rectS2, ZIndex);
                                        lineSV = new Line();
                                        Thickness thickness = new Thickness(0, 0, 0, 0);
                                        lineSV.Margin = thickness;
                                        lineSV.Visibility = System.Windows.Visibility.Visible;
                                        lineSV.StrokeThickness = 1;
                                        lineSV.Stroke = System.Windows.Media.Brushes.Red;
                                        lineSV.X1 = rectS2.Width / 2;
                                        lineSV.X2 = rectS2.Width / 2;
                                        lineSV.Y1 = 0;
                                        lineSV.Y2 = rectS2.Height;
                                        ZIndex++;
                                        Canvas.SetZIndex(lineSV, ZIndex);

                                        lineSH = new Line();
                                        lineSH.Margin = thickness;
                                        lineSH.Visibility = System.Windows.Visibility.Visible;
                                        lineSH.StrokeThickness = 1;
                                        lineSH.Stroke = System.Windows.Media.Brushes.Red;
                                        lineSH.X1 = 0;
                                        lineSH.X2 = rectS2.Width;
                                        lineSH.Y1 = rectS2.Height / 2;
                                        lineSH.Y2 = rectS2.Height / 2;
                                        ZIndex++;
                                        Canvas.SetZIndex(lineSH, ZIndex);
                                        canvas1.Children.Add(lineSV);
                                        canvas1.Children.Add(lineSH);
                                    }));
                                }
                            }
                            else if (!Enable)
                            {
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    Btn_CameraFocalDistance.IsEnabled = Enable;
                                    Slider_Saturation.IsEnabled = Enable;
                                    Slider_ContrastRotio.IsEnabled = Enable;
                                    Slider_ExposureTime.IsEnabled = Enable;
                                    Tb_ExposureTime.IsEnabled = Enable;
                                    Cb_MillingCutterMarkLine.IsEnabled = Enable;
                                    Btn_Program1.IsEnabled = Enable;
                                    Btn_Program2.IsEnabled = Enable;
                                    Btn_Program3.IsEnabled = Enable;
                                    Btn_Program4.IsEnabled = Enable;
                                    Btn_Program5.IsEnabled = Enable;
                                    Btn_Program6.IsEnabled = Enable;
                                    Btn_Program7.IsEnabled = Enable;
                                    Bt_StartScan.IsEnabled = Enable;
                                    Bt_StopScan.IsEnabled = Enable;
                                }));
                            }
                        }, Lang.T("数据处理中，请稍候..."));
                    }));
                }
                catch
                { }
            }
            catch
            { }
        }

        private void EnabledUI1( bool Enable)
        {
            try
            {
                try
                {
                    Dispatcher.Invoke(new Action(() =>
                    {
                        scanGrid.IsEnabled = Enable;
                        myBorder.IsEnabled = Enable;
                        Cb_MarkGroupSelect.IsEnabled = Enable;
                    }));
                }
                catch
                { }
            }
            catch
            { }
        }

        /// <summary>
        /// 离开按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Bt_Exit_Click(object sender, RoutedEventArgs e)
        {
            Dispatcher.Invoke(new Action(() =>
            {
                Cb_MillingCutterMarkLine.Visibility = Visibility.Visible;
                if (!CheckPathData(global.CurrPlat.PlatName))
                {
                    Bt_Exit.Focusable = false;
                    return;
                }


                USTEP = 200;
                uRun = false;

                //Cb_MillingCutterMarkLine.Visibility = Visibility.Visible;
                //if (!Common.Common.CheckPathData(global.CurrPlat.PlatName))
                //    return;

                MainWindow.mainWindow.dpTimer.Start();
                MainWindow.mainWindow.MainControlEnable37(true);

                {
                    STOP = true;
                    MarkRun = false;
                    pTRun = false;
                    //camera.UserSetSave();
                    global.leftParameter.BtSt = -1;
                    global.leftParameter.KeySt = -1;
                    global.leftParameter.BaseMarkPoint1St = false;
                    global.leftParameter.BaseMarkPoint2St = false;
                    if (global.rightParameter != null)
                    {
                        global.rightParameter.BtSt = -1;
                        global.rightParameter.KeySt = -1;
                        global.rightParameter.BaseMarkPoint1St = false;
                        global.rightParameter.BaseMarkPoint2St = false;
                    }
                    if (global.CurrPlat != null)
                    {
                        if (global.CurrPlat.PlatName == 1)
                        {
                            try
                            {
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    global.leftParameter.PlungeCutCheck = (bool)Cb_PlungeCutCheck.IsChecked;
                                    global.leftParameter.BackCutCheck = (bool)Cb_BackCutCheck.IsChecked;
                                }));
                                //global.leftParameter.dt = dt.Copy();
                                if (global.leftParameter.Workpiece > 1)
                                {
                                    ds[Cb_MarkGroupSelect.SelectedIndex] = dt.Copy();
                                    ResetDataTable(1);
                                }
                                else
                                {
                                    global.leftParameter.dt.Rows.Clear();
                                    global.leftParameter.dt = lrParamOrg.dt.Clone();
                                    global.leftParameter.dt = dt.Copy();
                                }
                                if (!Common.Common.CompareObj(lrParamOrg, global.leftParameter) || orgExposureTime != camera.ExposureTime || orgSaturation != camera.Saturation || orgGamma != camera.Gamma)
                                {
                                    MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("是否保存程序"), MessageButton.YesNo, MessageLevel.None);
                                    if (r.Type == ResultType.Yes)
                                    //if (MessageBox.Show(System.Windows.Application.Current.Resources["SAVE_PROGRAM"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
                                    {
                                        if (!CheckPathData(global.CurrPlat.PlatName))
                                        {
                                            Bt_Exit.Focusable = false;
                                            return;
                                        }
                                        try
                                        {
                                            camera.UserSetSave();
                                        }
                                        catch { }
                                        if (!Directory.Exists(global.systemParameter.LeftProjPath))// + global.systemParameter.LeftProjName))
                                        {
                                            Directory.CreateDirectory(global.systemParameter.LeftProjPath);// + global.systemParameter.LeftProjName);
                                        }
                                        Common.Common.SaveProductData(true);
                                        MainWindow.mainWindow.SetLeftCutAmount();
                                        MainWindow.mainWindow.SetLeftCutAmountUI();
                                    }
                                    else
                                    {
                                        BinaryFormatterClass.filename = global.systemParameter.LeftProjPath + "\\" + global.systemParameter.LeftProjName;
                                        global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;
                                    }
                                }
                            }
                            catch
                            { }
                        }
                        else if (global.CurrPlat.PlatName == 2)
                        {
                            try
                            {
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    global.rightParameter.PlungeCutCheck = (bool)Cb_PlungeCutCheck.IsChecked;
                                    global.rightParameter.BackCutCheck = (bool)Cb_BackCutCheck.IsChecked;
                                }));
                                //global.rightParameter.dt = dt.Copy();
                                if (global.rightParameter.Workpiece > 1)
                                {
                                    ds[Cb_MarkGroupSelect.SelectedIndex] = dt.Copy();
                                    ResetDataTable(2);
                                }
                                else
                                {
                                    global.rightParameter.dt.Rows.Clear();
                                    global.rightParameter.dt = lrParamOrg.dt.Clone();
                                    global.rightParameter.dt = dt.Copy();
                                }
                                if (!CheckPathData(global.CurrPlat.PlatName))
                                    return;
                                if (status1 == 2)
                                {
                                    //MessageBox.Show(System.Windows.Application.Current.Resources["EXIT_ADD_OPERATION"] as string);
                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请退出新增操作"), MessageButton.Yes, MessageLevel.None);
                                    return;
                                }
                                if (!Common.Common.CompareObj(lrParamOrg, global.rightParameter) || orgExposureTime != camera.ExposureTime || orgSaturation != camera.Saturation || orgGamma != camera.Gamma)
                                {
                                    MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("是否保存程序"), MessageButton.YesNo, MessageLevel.None);
                                    if (r.Type == ResultType.Yes)
                                    //if (MessageBox.Show(System.Windows.Application.Current.Resources["SAVE_PROGRAM"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
                                    {
                                        if (!CheckPathData(global.CurrPlat.PlatName))
                                        {
                                            Bt_Exit.Focusable = false;
                                            return;
                                        }
                                        try
                                        {
                                            camera.UserSetSave();
                                        }
                                        catch { }
                                        if (!Directory.Exists(global.systemParameter.RightProjPath))// + global.systemParameter.RightProjName))
                                        {
                                            Directory.CreateDirectory(global.systemParameter.RightProjPath);// + global.systemParameter.RightProjName);
                                        }
                                        Common.Common.SaveProductData(false);
                                        MainWindow.mainWindow.SetRightCutAmount();
                                        MainWindow.mainWindow.SetRightCutAmountUI();
                                    }
                                    else
                                    {
                                        BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.RightProjPath, global.systemParameter.RightProjName);
                                        global.rightParameter = BinaryFormatterClass.Deserialize() as LRParam;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                MyLog.ErrLog(" ERR:" + ex);
                            }
                        }
                        global.CurrPlat.RecvEvent -= CurrPlat_RecvEvent;
                    }


                }
                MainWindow.mainWindow.RefreshDataGridFun();
                dpTimer.Stop();

                //退出界面时检查检视按钮是否有取消，没有取消则手动关闭检视窗口，防止下次进入界面时黑屏
                if (pathViewWindow != null)
                    pathViewWindow.Close();
                pathViewWindow = null;

                global.Machine.SetMachineState(MachineState.STANDBY);
                Cb_EnableCursor.IsChecked = false;
                this.Close();
            }));
            global.CameraCanvasClick = false;
            //global.isKeyPressing = false;
            //global.isMouseMoving = false;
            //global.isKeyUnEnable = false;
        }

        public void ResetDataTable(int index)
        {

            if (index == 1)
            {
                global.leftParameter.dt.Rows.Clear();
                global.leftParameter.dt = lrParamOrg.dt.Clone();
                for (int i = 0; i < global.leftParameter.Workpiece; i++)
                {
                    global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), "M", (i + 1).ToString(), global.leftParameter.BaseMarkPoint1[i].X.ToString("f3"), global.leftParameter.BaseMarkPoint1[i].Y.ToString("f3"), "", "", global.leftParameter.BaseMarkPoint2[i].X.ToString("f3"), global.leftParameter.BaseMarkPoint2[i].Y.ToString("f3"), "10", "20", 7);
                    global.leftParameter.dt.Merge(ds[i]);
                }
                for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                    global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
            }
            else if (index == 2)
            {
                global.rightParameter.dt.Rows.Clear();
                global.rightParameter.dt = lrParamOrg.dt.Clone();
                for (int i = 0; i < global.rightParameter.Workpiece; i++)
                {
                    global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), "M", (i + 1).ToString(), global.rightParameter.BaseMarkPoint1[i].X.ToString("f3"), global.rightParameter.BaseMarkPoint1[i].Y.ToString("f3"), "", "", global.rightParameter.BaseMarkPoint2[i].X.ToString("f3"), global.rightParameter.BaseMarkPoint2[i].Y.ToString("f3"), "10", "20", 7);
                    global.rightParameter.dt.Merge(ds[i]);
                }
                for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                    global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (global.CurrPlat.PlatName == 0)
            {
                STOP = true;
                MarkRun = false;
                pTRun = false;
                this.Close();
                // MainWindow.programWindow = null;
                return;
            }

            MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("是否保存程序"), MessageButton.YesNo, MessageLevel.None);
            if (r.Type == ResultType.Yes)
            //if (MessageBox.Show(System.Windows.Application.Current.Resources["SAVE_PROGRAM"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
            {
                STOP = true;
                pTRun = false;
                camera.UserSetSave();
                //global.leftParameter.BtSt = -1;
                global.leftParameter.BaseMarkPoint1St = false;
                global.leftParameter.BaseMarkPoint2St = false;
                //global.rightParameter.BtSt = -1;
                global.rightParameter.BaseMarkPoint1St = false;
                global.rightParameter.BaseMarkPoint2St = false;
                if (global.CurrPlat.PlatName == 1)
                {
                    try
                    {
                        //global.systemParameter.LeftProjPath = "D:\\ProjFile\\";
                        //global.systemParameter.LeftProjName = "TestLeft";
                        if (!Directory.Exists(global.systemParameter.LeftProjPath))// + global.systemParameter.LeftProjName))
                        {
                            Directory.CreateDirectory(global.systemParameter.LeftProjPath);// + global.systemParameter.LeftProjName);
                        }
                        Common.Common.SaveProductData(true);
                        global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;
                    }
                    catch (Exception ex)
                    {
                        MyLog.ErrLog(" ERR:" + ex);
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    try
                    {
                        //global.systemParameter.RightProjPath = "D:\\ProjFile\\";
                        //global.systemParameter.RightProjName = "TestRight";
                        if (!Directory.Exists(global.systemParameter.RightProjPath))// + global.systemParameter.RightProjName))
                        {
                            Directory.CreateDirectory(global.systemParameter.RightProjPath);// + global.systemParameter.RightProjName);
                        }
                        Common.Common.SaveProductData(false);
                    }
                    catch (Exception ex)
                    {
                        MyLog.ErrLog(" ERR:" + ex);
                    }
                }
                MarkRun = false;
                pTRun = false;
                this.Close();
                // MainWindow.programWindow = null;
            }
            else
            {
                STOP = true;
                MarkRun = false;
                pTRun = false;
                this.Close();
                //  MainWindow.programWindow = null;
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                CViewW.Width = new GridLength(this.Height * 2 * 1.25 / 3.3, GridUnitType.Pixel);
                canvas.Width = (this.Height - 2) * 2 * 1.25 / 3.3;
                canvas.Height = (this.Height - 2) * 2 / 3.3;
                canvas1.Width = this.Width - canvas.Width;
                canvas1.Height = this.Height * 2.2 / 3.3;
                canvasWidth = canvas.Width;
                canvasHeight = canvas.Height;

                if (global.systemParameter.spindlesType == SpindlesType.Saw)
                {
                    global.MouseWidth = 300;
                    global.MouseHeight = global.systemParameter.SawThickness * MainWindow.mainWindow.CameraBorder.Height / (ResolutionY * global.CameraView_Height);
                }
                else
                {
                    if (global.CurrPlat.PlatName==1)
                    {
                        global.MouseWidth = global.leftParameter.CutterDiameter * canvas.Width / (ResolutionX * global.CameraView_Width);
                        global.MouseHeight = global.leftParameter.CutterDiameter * canvas.Height / (ResolutionY * global.CameraView_Height);
                    }
                    else
                    {
                        global.MouseWidth = global.rightParameter.CutterDiameter * canvas.Width / (ResolutionX * global.CameraView_Width);
                        global.MouseHeight = global.rightParameter.CutterDiameter * canvas.Height / (ResolutionY * global.CameraView_Height);
                    }
                }
                Bitmap bitmap = new Bitmap((int)global.MouseWidth, (int)global.MouseHeight, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                SetCursor(bitmap);
                img.Width = canvas.Width;
                img.Height = canvas.Height;
                Thread threadUI = new Thread(ThreadUIFun);//UI界面按钮是否可用状态刷新
                threadUI.IsBackground = true;
                threadUI.Start();
                Cb_PlungeCutCheck.IsEnabled = false;
                Cb_BackCutCheck.IsEnabled = false;
                Cb_Return.IsEnabled = false;
                Cb_Again.IsEnabled = false;
                Cb_VisionCutCheck.IsEnabled = false;
                lineV = new Line();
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

                lineH = new Line();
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
                Canvas.SetZIndex(Bt_TopAdd, 7);
                Canvas.SetZIndex(Bt_TopReduce, 8);
                Canvas.SetZIndex(Bt_ButtonAdd, 9);
                Canvas.SetZIndex(Bt_ButtonReduce, 10);
                Canvas.SetZIndex(Bt_LeftAdd, 11);
                Canvas.SetZIndex(Bt_LeftReduce, 12);
                Canvas.SetZIndex(Bt_RightAdd, 13);
                Canvas.SetZIndex(Bt_RightReduce, 14);
                Canvas.SetZIndex(curRect, 15);
                Canvas.SetZIndex(Tb_Cursor, 20);

                rect2.Width = global.MouseWidth;
                rect2.Height = global.MouseHeight;
                ellipse.Width = global.MouseWidth;
                ellipse.Height = global.MouseHeight;
                rect1.Width = 200;
                rect1.Height = 200;
                Canvas.SetLeft(rect1, canvas.Width / 2 - rect1.Width / 2);
                Canvas.SetTop(rect1, canvas.Height / 2 - rect1.Height / 2);
                Canvas.SetLeft(rect2, canvas.Width / 2 - rect2.Width / 2);
                Canvas.SetTop(rect2, canvas.Height / 2 - rect2.Height / 2);
                Canvas.SetLeft(ellipse, canvas.Width / 2 - ellipse.Width / 2);
                Canvas.SetTop(ellipse, canvas.Height / 2 - ellipse.Height / 2);
                Canvas.SetLeft(rect1, canvas.Width / 2 - rect1.Width / 2);
                Canvas.SetTop(rect1, canvas.Height / 2 - rect1.Height / 2);

                canvas.Children.Add(lineV);
                canvas.Children.Add(lineH);
                canvas.Children.Add(lineD);
                canvas.Children.Add(lineV1);
                canvas.Children.Add(lineV2);
                canvas.Children.Add(lineH1);
                canvas.Children.Add(lineH2);
                lineD.Visibility = Visibility.Hidden;
                Tb_Cursor.Visibility = Visibility.Hidden;
                if (global.Camera_Ret)
                {
                    Slider_ExposureTime.Value = camera.ExposureTime;
                    camera.SaturationEnable = true;
                    Slider_Saturation.Value = camera.Saturation;
                    camera.GammaEnable = true;
                    Slider_ContrastRotio.Value = camera.Gamma * 100.0f;
                    orgExposureTime = camera.ExposureTime;
                    orgSaturation = camera.Saturation;
                    orgGamma = camera.Gamma;
                }
                global.LPlat.RecvEvent -= CurrPlat_RecvEvent;
                if (global.RPlat != null)
                {
                    global.RPlat.RecvEvent -= CurrPlat_RecvEvent;
                }
                global.CurrPlat.RecvEvent -= CurrPlat_RecvEvent;
                global.CurrPlat.RecvEvent += CurrPlat_RecvEvent;
                if (global.systemParameter.spindlesType == SpindlesType.Saw)
                {
                    DataGrid.Columns[11].Visibility = Visibility.Visible;
                    ellipse.Visibility = Visibility.Hidden;
                    rect1.Visibility = Visibility.Hidden;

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

                    double imgWidth = img.Width;
                    double imgHeight = img.Height;
                    rotateLeft.CenterX = img.ActualWidth / 2;
                    rotateLeft.CenterY = img.ActualHeight / 2;

                    if (!global.IsRotateAngle)
                    {
                        this.Dispatcher.Invoke(new Action(() =>
                        {
                            rotateLeft.Angle = 0;
                            Cb_AngleSelect.SelectedIndex = 1;
                        }));
                    }
                    else
                    {
                        this.Dispatcher.Invoke(new Action(() =>
                        {
                            rotateLeft.Angle = 90;
                            Cb_AngleSelect.SelectedIndex = 0;
                        }));
                    }

                }
                else if (global.systemParameter.spindlesType == SpindlesType.Cutter || 
                         global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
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
                    Rb_2Saw.Visibility = Visibility.Visible;
                    Rb_1Mill.IsChecked = true;
                    DataGrid.Columns[11].Visibility = Visibility.Visible;
                    DataGrid.Columns[12].Visibility = Visibility.Visible;
                    Cb_AngleSelect.Visibility = Visibility.Collapsed;
                    Btn_Angle.Visibility = Visibility.Collapsed;
                    Cb_AngleSelect.SelectedIndex = 1;
                }
            }
            catch
            { }
            Common.Common.WriteMessage(true, ThisFile, "Window_Loaded", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("进入整版扫描窗口"));
        }

        public void ThreadUIFun()
        {
            float curpos = 0;
            int err = 0;
            int nAxis = global.CurrPlat.DevParameter.AxisIndex;
            //curpos = global.MotionIO.allmpos[nAxis];
            global.motion.GetPosition(nAxis, ref curpos, ref err);
            if (Math.Abs(global.systemParameter.SafeLocationY1 - curpos) > 10)
            {
                EnabledUI(global.CurrPlat.PlatName, true);
                InitCompleted = true;
            }
            else
            {
                EnabledUI(global.CurrPlat.PlatName, false);
                InitCompleted = false;
            }

        }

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
                //g.DrawImage(cursor, cursor.Width - hotX, cursor.Height - hotY, cursor.Width,cursor.Height);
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
                        MouseHeight = (int)(global.systemParameter.SawThickness * canvas.Height / (global.systemParameter.ResolutionY * global.CameraView_Height));

                    }
                    else
                    {
                        //90°
                        MouseWidth = (int)(global.systemParameter.SawThickness * canvas.Width / (global.systemParameter.ResolutionX * global.CameraView_Width));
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

        public void SetCursor1(Bitmap cursor)
        {
            Bitmap myNewCursor = new Bitmap(cursor.Width, cursor.Height);
            Graphics g = Graphics.FromImage(myNewCursor);
            g.Clear(System.Drawing.Color.FromArgb(0, 0, 0, 0));
            //g.DrawImage(cursor, cursor.Width - hotX, cursor.Height - hotY, cursor.Width,cursor.Height);
            g.DrawLine(new System.Drawing.Pen(System.Drawing.Brushes.Red), new PointF(0, cursor.Height / 2), new PointF(cursor.Width, cursor.Height / 2));
            g.DrawLine(new System.Drawing.Pen(System.Drawing.Brushes.Red), new PointF(cursor.Width / 2, 0), new PointF(cursor.Width / 2, cursor.Height));
            g.DrawRectangle(new System.Drawing.Pen(System.Drawing.Brushes.Red), new System.Drawing.Rectangle(0, 0, cursor.Width - 1, cursor.Height - 1));
            canvas1.Cursor = BitmapCursor.CreateBmpCursor(myNewCursor);

            g.Dispose();
            myNewCursor.Dispose();
        }

        public void Camera1ThreadFun()
        {
            Shot = false;
            while (!STOP)
            {
                try
                {
                    if (Shot)
                    {
                        Thread.Sleep(40);
                        continue;
                    }
                    //Thread.Sleep(global.systemParameter.MarkDelay);
                    Bitmap ho_Image = null;
                    camera.GrabOneImage(out ho_Image);

                    
                    if (MarkIndex == 1)
                    {
                        MarkIndex = 0;
                        ThreadParam threadParam = new ThreadParam();
                        threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                        threadParam.CurMarkIndex = 1;
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            threadParam.rectangleView.X = 0;
                            threadParam.rectangleView.Y = 0;
                            threadParam.rectangleView.Width = (float)canvas.Width;
                            threadParam.rectangleView.Height = (float)canvas.Height;
                            threadParam.rectangle = global.leftParameter.BaseMarkRect1[0];
                            threadParam.ViewWidth = (float)canvas.Width;
                            threadParam.ViewHeight = (float)canvas.Height;
                            Thread thread = new Thread(MarkThreadFun);
                            thread.IsBackground = true;
                            thread.Start(threadParam);
                        }));

                    }
                    else if (MarkIndex == 2)
                    {
                        MarkIndex = 0;
                        ThreadParam threadParam = new ThreadParam();
                        threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                        threadParam.CurMarkIndex = 2;
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            threadParam.rectangleView.X = 0;
                            threadParam.rectangleView.Y = 0;
                            threadParam.rectangleView.Width = (float)canvas.Width;
                            threadParam.rectangleView.Height = (float)canvas.Height;
                            threadParam.rectangle = global.rightParameter.BaseMarkRect1[0];
                            threadParam.ViewWidth = (float)canvas.Width;
                            threadParam.ViewHeight = (float)canvas.Height;
                            Thread thread = new Thread(MarkThreadFun);
                            thread.IsBackground = true;
                            thread.Start(threadParam);
                        }));

                    }
                    else if (MarkIndex == 3)
                    {
                        MarkIndex = 0;
                        ThreadParam threadParam = new ThreadParam();
                        threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                        threadParam.CurMarkIndex = 3;
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            threadParam.rectangleView.X = 0;
                            threadParam.rectangleView.Y = 0;
                            threadParam.rectangleView.Width = (float)canvas.Width;
                            threadParam.rectangleView.Height = (float)canvas.Height;
                            threadParam.rectangle = global.leftParameter.BaseMarkRect2[0];
                            threadParam.ViewWidth = (float)canvas.Width;
                            threadParam.ViewHeight = (float)canvas.Height;
                            Thread thread = new Thread(MarkThreadFun);
                            thread.IsBackground = true;
                            thread.Start(threadParam);
                        }));

                    }
                    else if (MarkIndex == 4)
                    {
                        MarkIndex = 0;
                        ThreadParam threadParam = new ThreadParam();
                        threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                        threadParam.CurMarkIndex = 4;
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            threadParam.rectangleView.X = 0;
                            threadParam.rectangleView.Y = 0;
                            threadParam.rectangleView.Width = (float)canvas.Width;
                            threadParam.rectangleView.Height = (float)canvas.Height;
                            threadParam.rectangle = global.rightParameter.BaseMarkRect2[0];
                            threadParam.ViewWidth = (float)canvas.Width;
                            threadParam.ViewHeight = (float)canvas.Height;
                            Thread thread = new Thread(MarkThreadFun);
                            thread.IsBackground = true;
                            thread.Start(threadParam);
                        }));

                    }
                    if (ho_Image != null)
                    {
                        Bitmap bitmap = (Bitmap)ho_Image.Clone();
                        if (bitmap != null)
                        {
                            this.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                img.Source = ToBitmapSource(bitmap);
                            }));

                        }

                        ho_Image.Dispose();
                       
                    }
                    Thread.Sleep(40);
                }
                catch (Exception ex) 
                {
                    MyLog.ErrLog(" ERR:" + ex);
                }
            }

        }

        private void MarkThreadFun(object ob)
        {
            ThreadParam threadParam = ob as ThreadParam;
            PointF BaseMarkPoint;
            double Score;
            Bitmap ho_ImageMark = null;
            double MinScore = 0;
            int err = 0;
            switch (threadParam.CurMarkIndex)
            {
                case 1:

                    ho_ImageMark = (Bitmap)global.leftParameter.ImageMark1[0].Clone();
                    MinScore = global.leftParameter.MinScore;
                    global.vision.FindShape(threadParam.ho_Image, threadParam.rectangleView, out BaseMarkPoint, out Score, ho_ImageMark);

                    //HDevelopExport.FindShape((float)global.CameraView_Width, (float)global.CameraView_Height, threadParam.ho_Image, (float)threadParam.ViewWidth, (float)threadParam.ViewHeight, threadParam.rectangleView, out BaseMarkPoint, out Score, ho_ImageMark);
                    CurMarkIndex = threadParam.CurMarkIndex;
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        if (Score * 100 > MinScore)
                        {
                            PointF pointF = new PointF();
                            pointF.X = BaseMarkPoint.X * (float)canvas.Width / (float)global.CameraView_Width;
                            pointF.Y = BaseMarkPoint.Y * (float)canvas.Height / (float)global.CameraView_Height;

                            curRect.Height = threadParam.rectangle.Height;
                            curRect.Width = threadParam.rectangle.Width;
                            Canvas.SetLeft(curRect, pointF.X - threadParam.rectangle.Width / 2);
                            Canvas.SetTop(curRect, pointF.Y - threadParam.rectangle.Height / 2);
                            curRect.Visibility = Visibility.Visible;
                            float curpos = 0;
                            int nAxis = global.CurrCut.AxisX;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            //global.leftParameter.BaseMarkPoint1[0].X = curpos - (BaseMarkPoint.X - global.CameraView_Width / 2) * MainWindow.CameraView_ActualWidth / global.CameraView_Width;
                            global.leftParameter.BaseMarkPoint1[0].X = curpos + (BaseMarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
                            nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            //global.leftParameter.BaseMarkPoint1[0].Y = curpos + (BaseMarkPoint.Y - global.CameraView_Height / 2) * MainWindow.CameraView_ActualHeight / global.CameraView_Height;
                            global.leftParameter.BaseMarkPoint1[0].Y = curpos + (BaseMarkPoint.Y - global.CameraView_Height / 2) * ResolutionY;
                        }
                        STEP = 90;
                    }));
                    break;
                case 2:
                    ho_ImageMark = (Bitmap)global.rightParameter.ImageMark1[0].Clone();
                    MinScore = global.rightParameter.MinScore;
                    global.vision.FindShape(threadParam.ho_Image, threadParam.rectangleView, out BaseMarkPoint, out Score, ho_ImageMark);

                    // HDevelopExport.FindShape((float)global.CameraView_Width, (float)global.CameraView_Height, threadParam.ho_Image, (float)threadParam.ViewWidth, (float)threadParam.ViewHeight, threadParam.rectangleView, out BaseMarkPoint, out Score, ho_ImageMark);

                    CurMarkIndex = threadParam.CurMarkIndex;
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        if (Score * 100 > MinScore)
                        {
                            PointF pointF = new PointF();
                            pointF.X = BaseMarkPoint.X * (float)canvas.Width / (float)global.CameraView_Width;
                            pointF.Y = BaseMarkPoint.Y * (float)canvas.Height / (float)global.CameraView_Height;

                            curRect.Height = threadParam.rectangle.Height;
                            curRect.Width = threadParam.rectangle.Width;
                            Canvas.SetLeft(curRect, pointF.X - threadParam.rectangle.Width / 2);
                            Canvas.SetTop(curRect, pointF.Y - threadParam.rectangle.Height / 2);
                            curRect.Visibility = Visibility.Visible;
                            float curpos = 0;
                            int nAxis = global.CurrCut.AxisX;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            //global.rightParameter.BaseMarkPoint1[0].X = curpos - (BaseMarkPoint.X - global.CameraView_Width / 2) * MainWindow.CameraView_ActualWidth / global.CameraView_Width;
                            if (global.systemParameter.DoubleSpindle)
                            {
                                global.rightParameter.BaseMarkPoint1[0].X = curpos - (BaseMarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
                            }
                            else
                            {
                                global.rightParameter.BaseMarkPoint1[0].X = curpos + (BaseMarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
                            }
                            nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            //global.rightParameter.BaseMarkPoint1[0].Y = curpos + (BaseMarkPoint.Y - global.CameraView_Height / 2) * MainWindow.CameraView_ActualHeight / global.CameraView_Height;
                            global.rightParameter.BaseMarkPoint1[0].Y = curpos + (BaseMarkPoint.Y - global.CameraView_Height / 2) * ResolutionY;
                        }
                        STEP = 90;
                    }));
                    break;
                case 3:
                    ho_ImageMark = (Bitmap)global.leftParameter.ImageMark2[0].Clone();
                    MinScore = global.leftParameter.MinScore;
                    global.vision.FindShape(threadParam.ho_Image, threadParam.rectangleView, out BaseMarkPoint, out Score, ho_ImageMark);
                    //HDevelopExport.FindShape((float)global.CameraView_Width, (float)global.CameraView_Height, threadParam.ho_Image, (float)threadParam.ViewWidth, (float)threadParam.ViewHeight, threadParam.rectangleView, out BaseMarkPoint, out Score, ho_ImageMark);
                    CurMarkIndex = threadParam.CurMarkIndex;
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        if (Score * 100 > MinScore)
                        {
                            PointF pointF = new PointF();
                            pointF.X = BaseMarkPoint.X * (float)canvas.Width / (float)global.CameraView_Width;
                            pointF.Y = BaseMarkPoint.Y * (float)canvas.Height / (float)global.CameraView_Height;

                            curRect.Height = threadParam.rectangle.Height;
                            curRect.Width = threadParam.rectangle.Width;
                            Canvas.SetLeft(curRect, pointF.X - threadParam.rectangle.Width / 2);
                            Canvas.SetTop(curRect, pointF.Y - threadParam.rectangle.Height / 2);
                            curRect.Visibility = Visibility.Visible;
                            float curpos = 0;
                            int nAxis = global.CurrCut.AxisX;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            //global.leftParameter.BaseMarkPoint2[0].X = curpos - (BaseMarkPoint.X - global.CameraView_Width / 2) * MainWindow.CameraView_ActualWidth / global.CameraView_Width;
                            global.leftParameter.BaseMarkPoint2[0].X = curpos + (BaseMarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
                            nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            //global.leftParameter.BaseMarkPoint2[0].Y = curpos + (BaseMarkPoint.Y - global.CameraView_Height / 2) * MainWindow.CameraView_ActualHeight / global.CameraView_Height;
                            global.leftParameter.BaseMarkPoint2[0].Y = curpos + (BaseMarkPoint.Y - global.CameraView_Height / 2) * ResolutionY;
                        }
                        STEP = 90;
                    }));
                    break;
                case 4:
                    ho_ImageMark = (Bitmap)global.rightParameter.ImageMark2[0].Clone();
                    MinScore = global.rightParameter.MinScore;
                    global.vision.FindShape(threadParam.ho_Image, threadParam.rectangleView, out BaseMarkPoint, out Score, ho_ImageMark);
                    //HDevelopExport.FindShape((float)global.CameraView_Width, (float)global.CameraView_Height, threadParam.ho_Image, (float)threadParam.ViewWidth, (float)threadParam.ViewHeight, threadParam.rectangleView, out BaseMarkPoint, out Score, ho_ImageMark);
                    CurMarkIndex = threadParam.CurMarkIndex;
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        if (Score * 100 > MinScore)
                        {
                            PointF pointF = new PointF();
                            pointF.X = BaseMarkPoint.X * (float)canvas.Width / (float)global.CameraView_Width;
                            pointF.Y = BaseMarkPoint.Y * (float)canvas.Height / (float)global.CameraView_Height;

                            curRect.Height = threadParam.rectangle.Height;
                            curRect.Width = threadParam.rectangle.Width;
                            Canvas.SetLeft(curRect, pointF.X - threadParam.rectangle.Width / 2);
                            Canvas.SetTop(curRect, pointF.Y - threadParam.rectangle.Height / 2);
                            curRect.Visibility = Visibility.Visible;
                            float curpos = 0;
                            int nAxis = global.CurrCut.AxisX;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            //global.rightParameter.BaseMarkPoint2[0].X = curpos - (BaseMarkPoint.X - global.CameraView_Width / 2) * MainWindow.CameraView_ActualWidth / global.CameraView_Width;
                            if (global.systemParameter.DoubleSpindle)
                            {
                                global.rightParameter.BaseMarkPoint2[0].X = curpos - (BaseMarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
                            }
                            else
                            {
                                global.rightParameter.BaseMarkPoint2[0].X = curpos + (BaseMarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
                            }
                            nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            //global.rightParameter.BaseMarkPoint2[0].Y = curpos + (BaseMarkPoint.Y - global.CameraView_Height / 2) * MainWindow.CameraView_ActualHeight / global.CameraView_Height;
                            global.rightParameter.BaseMarkPoint2[0].Y = curpos + (BaseMarkPoint.Y - global.CameraView_Height / 2) * ResolutionY;
                        }
                        STEP = 90;
                    }));
                    break;
            }

            if (threadParam.ho_Image != null)
            {
                threadParam.ho_Image.Dispose();
               
            }
        }

        [System.Runtime.InteropServices.DllImport("gdi32.dll")]
        public static extern bool DeleteObject(IntPtr hObject);

        public BitmapSource ToBitmapSource(System.Drawing.Bitmap source)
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

        System.Windows.Point targetPoint;
        System.Windows.Point startPoint;

        UIElement targetElement;
        System.Windows.Shapes.Rectangle rectangle = null;
        int TEP = -1;
        int sdirX = 1;
        int sdirY = 1;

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
                            else
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Width += pCanvas.X - startPoint.X;
                        rect1.Width += pCanvas.X - startPoint.X;
                        //ellipse1.Width += pCanvas.X - startPoint.X;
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
                            else
                            {
                                double newRect1Height = rectangle.Height + value + 60;
                                rect1.Height = Math.Max(newRect1Height, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Height += pCanvas.Y - startPoint.Y;
                        rect1.Height += pCanvas.Y - startPoint.Y;
                        //ellipse1.Height += pCanvas.Y - startPoint.Y;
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
                        //ellipse1.Width += startPoint.X - pCanvas.X;
                        //Canvas.SetLeft(ellipse1, pCanvas.X - targetPoint.X);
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
                        //ellipse1.Height += startPoint.Y - pCanvas.Y;
                        //Canvas.SetTop(ellipse1, pCanvas.Y - targetPoint.Y);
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
                        //ellipse1.Width += startPoint.X - pCanvas.X;
                        //Canvas.SetLeft(ellipse1, pCanvas.X - targetPoint.X);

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
                        rect1.Height += startPoint.Y - pCanvas.Y;
                        Canvas.SetTop(rect1, pCanvas.Y - targetPoint.Y - (rect1.Height - rectangle.Height) / 2);
                        //ellipse1.Height += startPoint.Y - pCanvas.Y;
                        //Canvas.SetTop(ellipse1, pCanvas.Y - targetPoint.Y);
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
                            else
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Width += pCanvas.X - startPoint.X;
                        rect1.Width += pCanvas.X - startPoint.X;
                        //ellipse1.Width += pCanvas.X - startPoint.X;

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
                        //ellipse1.Height += startPoint.Y - pCanvas.Y;
                        //Canvas.SetTop(ellipse1, pCanvas.Y - targetPoint.Y);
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
                        //ellipse1.Width += pCanvas.X - startPoint.X;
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
                        //ellipse1.Height += pCanvas.Y - startPoint.Y;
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
                            else
                            {
                                double newRect1Width = rectangle.Width + value + 60;
                                rect1.Width = Math.Max(newRect1Width, global.rightParameter.RestrictedArea);
                            }
                        }
                        rectangle.Width += startPoint.X - pCanvas.X;
                        Canvas.SetLeft(rectangle, pCanvas.X - targetPoint.X);
                        //ellipse1.Width += startPoint.X - pCanvas.X;
                        //Canvas.SetLeft(ellipse1, pCanvas.X - targetPoint.X);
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
                        //ellipse1.Height += pCanvas.Y - startPoint.Y;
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
            if (InitCompleted == false)
                return;
            var element = (FrameworkElement)sender;
            if (e.RightButton == MouseButtonState.Pressed && e.ClickCount == 1)
            {
                CameraPopup.VerticalOffset = -canvas.Height;
                CameraPopup.HorizontalOffset = canvas.Width;
                CameraPopupGrid.Width = canvas.Width * 1.2 / 2;
                CameraPopupGrid.Height = canvas.Height * 0.9;
                CameraPopup.IsOpen = true;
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

        public RECT rectmouse;
        [DllImport("user32.dll")]
        public static extern bool ClipCursor(IntPtr lpRect);
        [System.Runtime.InteropServices.DllImport("User32.dll")]
        public static extern bool ClipCursor(ref RECT lpRect);

        public void LimitMouse(int left, int top, int right, int bottom)
        {
            rectmouse = new RECT(left, top, right, bottom);
            ClipCursor(ref rectmouse);
        }
        public void LimitMouse()
        {
            ClipCursor(IntPtr.Zero);
        }

        private async void UIElement_Click(object sender, MouseButtonEventArgs e)
        {
            targetElement = Mouse.DirectlyOver as UIElement;
            System.Windows.Point point = rect.TranslatePoint(new System.Windows.Point(), canvas);
            startPoint = e.GetPosition(canvas);
            if (rect.Visibility == Visibility.Visible && (Math.Abs(startPoint.X - point.X) < 7 || Math.Abs(startPoint.X - point.X - rect.Width) < 7 || Math.Abs(startPoint.Y - point.Y) < 7 || Math.Abs(startPoint.Y - point.Y - rect.Height) < 7))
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
                        if (targetPoint.X > -7 && targetPoint.X < 7 && targetPoint.Y > -7 && targetPoint.Y < 7)
                        {
                            TEP = 6;
                        }
                        else if (targetPoint.X > rectangle.Width - 7 && targetPoint.X < rectangle.Width + 7 && targetPoint.Y > -7 && targetPoint.Y < 7)
                        {
                            TEP = 7;
                        }
                        else if (targetPoint.X > rectangle.Width - 7 && targetPoint.X < rectangle.Width + 7 && targetPoint.Y > rectangle.Height - 7 && targetPoint.Y < rectangle.Height + 7)
                        {
                            TEP = 8;
                        }
                        else if (targetPoint.X > -7 && targetPoint.X < 7 && targetPoint.Y > rectangle.Height - 7 && targetPoint.Y < rectangle.Height + 7)
                        {
                            TEP = 9;
                        }
                        else if (targetPoint.X > rectangle.Width - 7 && targetPoint.X < rectangle.Width + 7 && targetPoint.Y > 0 && targetPoint.Y < rectangle.Height)
                        {
                            TEP = 1;
                        }
                        else if (targetPoint.X > 0 && targetPoint.X < rectangle.Width && targetPoint.Y > rectangle.Height - 7 && targetPoint.Y < rectangle.Height + 7)
                        {
                            TEP = 2;
                        }
                        else if (targetPoint.X > -7 && targetPoint.X < 7 && targetPoint.Y > 0 && targetPoint.Y < rectangle.Height)
                        {
                            TEP = 3;
                        }
                        else if (targetPoint.X > 0 && targetPoint.X < rectangle.Width && targetPoint.Y > -7 && targetPoint.Y < 7)
                        {
                            TEP = 4;
                        }
                    }
                    else
                    {
                        System.Windows.Point pointcanvas = canvas.TranslatePoint(new System.Windows.Point(), this);
                        LimitMouse((int)pointcanvas.X, (int)pointcanvas.Y, (int)pointcanvas.X + (int)canvas.Width, (int)pointcanvas.Y + (int)canvas.Height);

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
                                if (global.CurrPlat.PlatName == 1)
                                {
                                    await MouseDownXY(global.CurrPlat.DevParameter.AxisIndex, speedX, speedY);
                                }
                                else if (global.CurrPlat.PlatName == 2)
                                {
                                    await MouseDownXY(global.CurrPlat.DevParameter.AxisIndex, speedX, speedY);
                                }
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
                                if (global.CurrPlat.PlatName == 1)
                                {
                                    await MouseDownXY(global.CurrPlat.DevParameter.AxisIndex, speedX, speedY);
                                }
                                else if (global.CurrPlat.PlatName == 2)
                                {
                                    await MouseDownXY(global.CurrPlat.DevParameter.AxisIndex, speedX, speedY);
                                }
                            }
                        }
                    }
                }
                else
                {
                    System.Windows.Point pointcanvas = canvas.TranslatePoint(new System.Windows.Point(), this);
                    LimitMouse((int)pointcanvas.X, (int)pointcanvas.Y, (int)pointcanvas.X + (int)canvas.Width, (int)pointcanvas.Y + (int)canvas.Height);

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
                            if (global.CurrPlat.PlatName == 1)
                            {
                                await MouseDownXY(global.CurrPlat.DevParameter.AxisIndex, speedX, speedY);
                            }
                            else if (global.CurrPlat.PlatName == 2)
                            {
                                await MouseDownXY(global.CurrPlat.DevParameter.AxisIndex, speedX, speedY);
                            }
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
                            if (global.CurrPlat.PlatName == 1)
                            {
                                await MouseDownXY(global.CurrPlat.DevParameter.AxisIndex, speedX, speedY);
                            }
                            else if (global.CurrPlat.PlatName == 2)
                            {
                                await MouseDownXY(global.CurrPlat.DevParameter.AxisIndex, speedX, speedY);
                            }
                        }
                    }
                }
            }
        }

        private void UIElement_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!global.IsPause)
            {
                //int err = 0;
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
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter && global.CurrPlat.PlatName == 2)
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
        private async Task MouseDownXY(int nAxis, float speedX, float speedY)
        {
            await Task.Run(() =>
            {
                int err = 0;
                if (global.motion.Handle != (IntPtr)0)
                {
                    if (!IsUpZAxis(false)) return;
                    AxisParameter ap = new AxisParameter();
                    ap.speed = speedY;
                    global.motion.Move(nAxis, ap, (MotionDirection)sdirY, ref err);

                    nAxis = global.CurrCut.AxisX;
                    ap.speed = speedX;

                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter && global.CurrPlat.PlatName == 2)
                    {
                        global.motion.Move(nAxis, ap, (MotionDirection)(sdirX * -1), ref err);
                    }
                    else
                    {
                        global.motion.Move(nAxis, ap, (MotionDirection)sdirX, ref err);
                    }
                }
                else
                {
                    //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("未连接控制器！\r\n请重新连接。"), MessageButton.Yes, MessageLevel.Error);
                }
            });
        }

        //检查是否需要抬升Z轴（同步等待抬升到位，避免与后续XY运动并发碰撞）
        private bool IsUpZAxis(bool isCheck)
        {
            if (isCheck)
            {
                float step = 0f;
                if (Dispatcher.CheckAccess())
                {
                    float.TryParse(Cb_Step.Text, out step);
                }
                else
                {
                    Dispatcher.Invoke(new Action(() =>
                    {
                        float.TryParse(Cb_Step.Text, out step);
                    }));
                }
                if (step <= 0.5f)
                {
                    return true;
                }
            }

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

            bool ret = global.motion.GetPosition(global.CurrCut.AxisZ, ref pos, ref MoErr);
            if (!ret) return false;
            if (global.CurrCut.AxisZ2 != -1)
            {
                ret = global.motion.GetPosition(global.CurrCut.AxisZ2, ref pos2, ref MoErr);
                if (!ret) return false;
            }

            if (Math.Abs(pos - cameraFocalDistance) > 0.1f)
            {
                ret = global.motion.Move(global.CurrCut.AxisZ, cameraFocalDistance, true, ref MoErr);
                if (!ret) return false;
                ret = global.motion.WaitAxis(global.CurrCut.AxisZ, cameraFocalDistance, 0.1f, ref MoErr);
                if (!ret) return false;
            }
            if (global.CurrCut.AxisZ2 != -1 && Math.Abs(pos2 - global.systemParameter.SafeZ2) > 0.1f)
            {
                ret = global.motion.Move(global.CurrCut.AxisZ2, global.systemParameter.SafeZ2, true, ref MoErr);
                if (!ret) return false;
                ret = global.motion.WaitAxis(global.CurrCut.AxisZ2, global.systemParameter.SafeZ2, 0.1f, ref MoErr);
                if (!ret) return false;
            }
            return true;
        }

        private async Task MouseMoveXY1(int nAxis, float speedX, float speedY, int dirX, int dirY)
        {
            await Task.Run(() =>
            {
                int err = 0;
                if (global.motion.Handle != (IntPtr)0)
                {
                    if (!IsUpZAxis(false)) return;
                    AxisParameter ap = new AxisParameter();
                    ap.speed = speedY;
                    global.motion.SetSpeed(nAxis, speedY, ref err);
                    if (dirY != sdirY)
                    {
                        sdirY = dirY;
                        global.motion.Move(nAxis, ap, (MotionDirection)sdirY, ref err);

                    }

                    nAxis = global.CurrCut.AxisX;
                    ap.speed = speedY;
                    global.motion.SetSpeed(nAxis, speedX, ref err);
                    if (dirX != sdirX)
                    {
                        sdirX = dirX;
                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter && global.CurrPlat.PlatName == 2)
                        {
                            global.motion.Move(nAxis, ap, (MotionDirection)(sdirX * -1), ref err);
                        }
                        else
                        {
                            global.motion.Move(nAxis, ap, (MotionDirection)sdirX, ref err);
                        }
                    }
                }
                else
                {
                    //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("未连接控制器！\r\n请重新连接。"), MessageButton.Yes, MessageLevel.Error);
                }
            });
        }

        private void MouseMoveXY(int nAxis, float speedX, float speedY, int dirX, int dirY)
        {
            if (global.IsPause) return;
            int err = 0;
            if (global.motion.Handle != (IntPtr)0)
            {
                if (!IsUpZAxis(false)) return;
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

        private async void canvas_MouseMove1(object sender, MouseEventArgs e)
        {
            switch (TEP)
            {
                case 1:
                    var pCanvas = e.GetPosition(canvas);
                    rectangle.Width += pCanvas.X - startPoint.X;
                    rect1.Width += pCanvas.X - startPoint.X;
                    startPoint = pCanvas;
                    break;
                case 2:
                    pCanvas = e.GetPosition(canvas);
                    rectangle.Height += pCanvas.Y - startPoint.Y;
                    rect1.Height += pCanvas.Y - startPoint.Y;
                    startPoint = pCanvas;
                    break;
                case 3:
                    pCanvas = e.GetPosition(canvas);
                    rectangle.Width += startPoint.X - pCanvas.X;
                    Canvas.SetLeft(rectangle, pCanvas.X - targetPoint.X);
                    rect1.Width += startPoint.X - pCanvas.X;
                    Canvas.SetLeft(rect1, pCanvas.X - targetPoint.X - (rect1.Width - rectangle.Width) / 2);
                    startPoint = pCanvas;
                    break;
                case 4:
                    pCanvas = e.GetPosition(canvas);
                    rectangle.Height += startPoint.Y - pCanvas.Y;
                    Canvas.SetTop(rectangle, pCanvas.Y - targetPoint.Y);
                    rect1.Height += startPoint.Y - pCanvas.Y;
                    Canvas.SetTop(rect1, pCanvas.Y - targetPoint.Y - (rect1.Height - rectangle.Height) / 2);
                    startPoint = pCanvas;
                    break;
                case 6:
                    pCanvas = e.GetPosition(canvas);
                    rectangle.Width += startPoint.X - pCanvas.X;
                    Canvas.SetLeft(rectangle, pCanvas.X - targetPoint.X);
                    rect1.Width += startPoint.X - pCanvas.X;
                    Canvas.SetLeft(rect1, pCanvas.X - targetPoint.X - (rect1.Width - rectangle.Width) / 2);
                    rectangle.Height += startPoint.Y - pCanvas.Y;
                    Canvas.SetTop(rectangle, pCanvas.Y - targetPoint.Y);
                    rect1.Height += startPoint.Y - pCanvas.Y;
                    Canvas.SetTop(rect1, pCanvas.Y - targetPoint.Y - (rect1.Height - rectangle.Height) / 2);
                    startPoint = pCanvas;
                    break;
                case 7:
                    pCanvas = e.GetPosition(canvas);
                    rectangle.Width += pCanvas.X - startPoint.X;
                    rect1.Width += pCanvas.X - startPoint.X;
                    rectangle.Height += startPoint.Y - pCanvas.Y;
                    Canvas.SetTop(rectangle, pCanvas.Y - targetPoint.Y);
                    rect1.Height += startPoint.Y - pCanvas.Y;
                    Canvas.SetTop(rect1, pCanvas.Y - targetPoint.Y - (rect1.Height - rectangle.Height) / 2);
                    startPoint = pCanvas;
                    break;
                case 8:
                    pCanvas = e.GetPosition(canvas);
                    rectangle.Width += pCanvas.X - startPoint.X;
                    rect1.Width += pCanvas.X - startPoint.X;
                    rectangle.Height += pCanvas.Y - startPoint.Y;
                    rect1.Height += pCanvas.Y - startPoint.Y;
                    startPoint = pCanvas;
                    break;
                case 9:
                    pCanvas = e.GetPosition(canvas);
                    rectangle.Width += startPoint.X - pCanvas.X;
                    Canvas.SetLeft(rectangle, pCanvas.X - targetPoint.X);
                    rect1.Width += startPoint.X - pCanvas.X;
                    Canvas.SetLeft(rect1, pCanvas.X - targetPoint.X - (rect1.Width - rectangle.Width) / 2);
                    rectangle.Height += pCanvas.Y - startPoint.Y;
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
                            speedX = 30 * Math.Abs((float)cosa) * (float)dst / (float)dstMax;
                            speedY = 30 * Math.Abs((float)sina) * (float)dst / (float)dstMax;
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
                               await MouseMoveXY1(global.CurrPlat.DevParameter.AxisIndex, speedX, speedY, dirX, dirY);
                            }
                            else if (global.CurrPlat.PlatName == 2)
                            {
                              await  MouseMoveXY1(global.CurrPlat.DevParameter.AxisIndex, speedX, speedY, dirX, dirY);
                            }
                        }
                        else if (sina > 0)
                        {
                            speedX = Math.Abs(30 * (float)cosa) * (float)dst / (float)dstMax;
                            speedY = Math.Abs(30 * (float)sina) * (float)dst / (float)dstMax;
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
                                await MouseMoveXY1(global.CurrPlat.DevParameter.AxisIndex, speedX, speedY, dirX, dirY);
                            }
                            else if (global.CurrPlat.PlatName == 2)
                            {
                                await MouseMoveXY1(global.CurrPlat.DevParameter.AxisIndex, speedX, speedY, dirX, dirY);
                            }
                        }
                    }
                    break;
            }
        }


        private void canvas_MouseUp1(object sender, MouseButtonEventArgs e)
        {
            int err = 0;
            if (TEP != -1)
            {
                TEP = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    global.motion.Stop(global.CurrCut.AxisX, ref err, 2);
                    global.motion.Stop(global.CurrPlat.DevParameter.AxisIndex, ref err, 2);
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
        }


        private void canvas_MouseLeave1(object sender, System.Windows.Input.MouseEventArgs e)
        {
            int err = 0;
            if (TEP != -1)
            {
                TEP = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    global.motion.Stop(global.CurrCut.AxisX, ref err, 2);
                    global.motion.Stop(global.CurrPlat.DevParameter.AxisIndex, ref err, 2);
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

        private void Bt_CameraPopupClose_Click(object sender, RoutedEventArgs e)
        {
            CameraPopup.IsOpen = false;
        }

        private int CameraStatus = 1;
        private void Bt_Camera_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            Bt_Camera.Focusable = false;
            var solidColorBrush = Bt_Camera.Background as SolidColorBrush;
            if (CameraStatus == 1)
            {
                CameraStatus = 2;
                Bt_Camera.Style = FindResource("ButtonStyle52") as Style;
                global.CurrCut.MoveToCameraFocalDistance(true, false, ref err);
            }
            else
            {
                CameraStatus = 1;
                Bt_Camera.Style = FindResource("ButtonStyle49") as Style;
                global.CurrCut.MoveToCameraFocalDistance(false, false, ref err);
            }
        }

        private void Bt_XLeft_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            int nAxis = global.CurrCut.AxisX;
            int dir = -1;
            if (global.motion.Handle != (IntPtr)0)
            {

                if (!IsUpZAxis(true)) return;
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter && global.CurrPlat.PlatName == 2)
                {
                    dir = 1;
                }
                global.motion.Move(nAxis, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
            }
            else
            {
                //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("未连接控制器！\r\n请重新连接。"), MessageButton.Yes, MessageLevel.Error);
            }

        }

        private void Bt_XRight_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            int nAxis = global.CurrCut.AxisX;
            int dir = 1;
            if (global.motion.Handle != (IntPtr)0)
            {
                if (!IsUpZAxis(true)) return;
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter && global.CurrPlat.PlatName == 2)
                {
                    dir = -1;
                }

                global.motion.Move(nAxis, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);

            }
            else
            {
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private void Bt_YTop_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            int nAxis = global.CurrPlat.DevParameter.AxisIndex;
            int dir = -1;
            if (global.motion.Handle != (IntPtr)0)
            {
                if (!IsUpZAxis(true)) return;
                global.motion.Move(nAxis, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
            }
            else
            {
                //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("未连接控制器！\r\n请重新连接。"), MessageButton.Yes, MessageLevel.Error);
            }
        }

        private void Bt_YButton_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            int nAxis = global.CurrPlat.DevParameter.AxisIndex;
            int dir = 1;
            if (global.motion.Handle != (IntPtr)0)
            {
                if (!IsUpZAxis(true)) return;
                global.motion.Move(nAxis, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
            }
            else
            {
                //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("未连接控制器！\r\n请重新连接。"), MessageButton.Yes, MessageLevel.Error);
            }
        }

        private void Bt_ZUp_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            global.CameraCanvasClick = true;
            int err = 0;
            int dir = -1;
            if (global.motion.Handle != (IntPtr)0)
            {
                AxisParameter ap = new AxisParameter();
                ap.speed = Convert.ToSingle(Cb_Step.Text);
                global.motion.Move(global.CurrCut.AxisZ, ap, (MotionDirection)dir, ref err);
            }
            else
            {
                //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("未连接控制器！\r\n请重新连接。"), MessageButton.Yes, MessageLevel.Error);
            }
        }

        private void Bt_ZUp_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            int err = 0;
            if (global.motion.Handle != (IntPtr)0)
            {
                global.motion.Stop(global.CurrCut.AxisZ, ref err, 2);
            }
            global.CameraCanvasClick = false;
        }

        private void Bt_ZDown_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            global.CameraCanvasClick = true;
            int dir = 1;
            int err = 0;
            if (global.motion.Handle != (IntPtr)0)
            {
                AxisParameter ap = new AxisParameter();
                ap.speed = Convert.ToSingle(Cb_Step.Text);
                //global.CurrCut.MoveToTarget(global.CurrCut.DevParameter.AxisZIndex, (MotionDirection)dir, ref MoErr, OldZAp);
                global.motion.Move(global.CurrCut.AxisZ, ap, (MotionDirection)dir, ref err);
            }
            else
            {
                //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("未连接控制器！\r\n请重新连接。"), MessageButton.Yes, MessageLevel.Error);
            }
        }

        private void Bt_ZDown_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            int err = 0;
            if (global.motion.Handle != (IntPtr)0)
            {
                global.motion.Stop(global.CurrCut.AxisZ, ref err, 2);
            }
            global.CameraCanvasClick = false;
        }

        private void Slider_ExposureTime_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            Tb_ExposureTime.Text = Slider_ExposureTime.Value.ToString("f0");
        }

        private void Tb_ExposureTime_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                camera.ExposureTime = Convert.ToInt64(Tb_ExposureTime.Text);
            }
            catch
            { }
        }

        private void Slider_Saturation_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            try
            {

                camera.Saturation = Convert.ToInt64(Slider_Saturation.Value.ToString("f0"));
                Tb_Saturation.Text = Slider_Saturation.Value.ToString("f0");
            }
            catch
            { }
        }

        private void Slider_ContrastRotio_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            try
            {
                //camera.ContrastRotio = Convert.ToInt64(Slider_ContrastRotio.Value.ToString("f0"));
                camera.Gamma = Convert.ToSingle(Slider_ContrastRotio.Value.ToString("f0")) / 100.0f;
                Tb_ContrastRotio.Text = Slider_ContrastRotio.Value.ToString("f0");
            }
            catch
            { }
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            Cb_MillingCutterMarkLine.Focusable = false;
            lineV1.Visibility = Visibility.Visible;
            lineV2.Visibility = Visibility.Visible;
            lineH1.Visibility = Visibility.Visible;
            lineH2.Visibility = Visibility.Visible;
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            Cb_MillingCutterMarkLine.Focusable = false;
            lineV1.Visibility = Visibility.Hidden;
            lineV2.Visibility = Visibility.Hidden;
            lineH1.Visibility = Visibility.Hidden;
            lineH2.Visibility = Visibility.Hidden;
        }

        private System.Windows.Point pointOrg;
        private System.Windows.Point pointOrgPos;
        private void CameraPopup_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                if (this.CameraPopup.IsOpen && !this.Cb_Step.IsMouseOver && !this.Tb_ExposureTime.IsMouseOver
    && !this.Slider_Saturation.IsMouseOver && !this.Slider_ContrastRotio.IsMouseOver && !this.Slider_ExposureTime.IsMouseOver)
                {
                    pointOrg = e.GetPosition(this);
                    pointOrgPos = e.GetPosition(this.CameraPopupGrid);
                }
            }
        }

        private void CameraPopup_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                if (this.CameraPopup.IsOpen && !this.Cb_Step.IsMouseOver && !this.Tb_ExposureTime.IsMouseOver
     && !this.Slider_Saturation.IsMouseOver && !this.Slider_ContrastRotio.IsMouseOver && !this.Slider_ExposureTime.IsMouseOver)
                {
                    pointOrg = e.GetPosition(this);
                    pointOrgPos = e.GetPosition(this.CameraPopupGrid);
                }
            }
        }

        private void CameraPopup_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                if (this.CameraPopup.IsOpen && !this.Cb_Step.IsMouseOver && !this.Tb_ExposureTime.IsMouseOver
                    && !this.Slider_Saturation.IsMouseOver && !this.Slider_ContrastRotio.IsMouseOver && !this.Slider_ExposureTime.IsMouseOver)
                {
                    var mousePosition = e.GetPosition(this);
                    this.CameraPopup.HorizontalOffset = pointOrg.X - pointOrgPos.X + mousePosition.X - pointOrg.X;
                    this.CameraPopup.VerticalOffset = -canvas.Height + pointOrg.Y - pointOrgPos.Y + mousePosition.Y - pointOrg.Y;
                }
            }
        }

        private void Bt_TopAdd_Click(object sender, RoutedEventArgs e)
        {
            Bt_TopAdd.Focusable = false;
            rect.Height += 2;
            startPoint = rect.TransformToAncestor(canvas).Transform(new System.Windows.Point(0, 0));
            Canvas.SetTop(rect, startPoint.Y - 2);
            rect1.Height += 2;
            startPoint = rect1.TransformToAncestor(canvas).Transform(new System.Windows.Point(0, 0));
            Canvas.SetTop(rect1, startPoint.Y - 2);
        }

        private void Bt_TopReduce_Click(object sender, RoutedEventArgs e)
        {
            Bt_TopReduce.Focusable = false;
            rect.Height += -2;
            startPoint = rect.TransformToAncestor(canvas).Transform(new System.Windows.Point(0, 0));
            Canvas.SetTop(rect, startPoint.Y + 2);
            rect1.Height += -2;
            startPoint = rect1.TransformToAncestor(canvas).Transform(new System.Windows.Point(0, 0));
            Canvas.SetTop(rect1, startPoint.Y + 2);
        }

        private void Bt_ButtonReduce_Click(object sender, RoutedEventArgs e)
        {
            Bt_ButtonReduce.Focusable = false;
            rect.Height += -2;
            rect1.Height += -2;
        }

        private void Bt_ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            Bt_ButtonAdd.Focusable = false;
            rect.Height += 2;
            rect1.Height += 2;
        }

        private void Bt_LeftReduce_Click(object sender, RoutedEventArgs e)
        {
            Bt_LeftReduce.Focusable = false;
            rect.Width += -2;
            startPoint = rect.TransformToAncestor(canvas).Transform(new System.Windows.Point(0, 0));
            Canvas.SetLeft(rect, startPoint.X + 2);
            rect1.Width += -2;
            startPoint = rect1.TransformToAncestor(canvas).Transform(new System.Windows.Point(0, 0));
            Canvas.SetLeft(rect1, startPoint.X + 2);
        }

        private void Bt_LeftAdd_Click(object sender, RoutedEventArgs e)
        {
            Bt_LeftAdd.Focusable = false;
            rect.Width += 2;
            startPoint = rect.TransformToAncestor(canvas).Transform(new System.Windows.Point(0, 0));
            Canvas.SetLeft(rect, startPoint.X - 2);
            rect1.Width += 2;
            startPoint = rect1.TransformToAncestor(canvas).Transform(new System.Windows.Point(0, 0));
            Canvas.SetLeft(rect1, startPoint.X - 2);
        }

        private void Bt_RightAdd_Click(object sender, RoutedEventArgs e)
        {
            Bt_RightAdd.Focusable = false;
            rect.Width += 2;
            rect1.Width += 2;
        }

        private void Bt_RightReduce_Click(object sender, RoutedEventArgs e)
        {
            Bt_RightReduce.Focusable = false;
            rect.Width += -2;
            rect1.Width += -2;
        }
        private void Btn_CameraFocalDistance_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            Btn_CameraFocalDistance.Focusable = false;
            if (MessageWindow.Show(this.Left + canvas.Width, this.Top + CameraPopupGrid.Height * 2 / 3, "", Lang.T("请确认是否修改相机焦距")) == true)
            {
                float curpos = 0;
                int nAxis = global.CurrCut.AxisZ;
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                if (global.CurrPlat.PlatName == 1)
                    global.leftParameter.CameraFocalDistance = curpos;
                else if (global.CurrPlat.PlatName == 2)
                    global.rightParameter.CameraFocalDistance = curpos;
            }
        }

        //private void MoveToCameraFocalDistance(bool status)
        //{
        //    try
        //    {
        //        int nAxis = global.CurrCut.AxisZ;
        //        //int dir = -1;
        //        float dst = 0;
        //        if (status)
        //        {
        //            if (global.CurrPlat.PlatName == 1)
        //                dst = global.leftParameter.CameraFocalDistance;
        //            else if (global.CurrPlat.PlatName == 2)
        //                dst = global.rightParameter.CameraFocalDistance;
        //        }
        //        if (global.motion.Handle != (IntPtr)0)
        //        {
        //            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
        //            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Z);
        //            zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Z);
        //            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Z);
        //            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Z);
        //            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Z);
        //            zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Z);
        //            //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
        //            //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
        //            //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
        //            Common.Common.ZmqSingleMoveAbs(global.motion.Handle, nAxis, dst);
        //        }
        //        else
        //        {
        //            MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
        //        }
        //    }
        //    catch
        //    {
        //        MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
        //    }
        //}

        [DllImport("kernel32.dll")]
        private static extern bool SetProcessWorkingSetSize(IntPtr process, int minSize, int maxSize);
        private void Window_Closed(object sender, EventArgs e)
        {
            STOP = true;
            stopScanFlag = true;
            if (dpTimer != null)
            {
                dpTimer.Stop();
                dpTimer.Tick -= Dptimer_Tick;
            }
            if (global.LPlat != null) global.LPlat.RecvEvent -= CurrPlat_RecvEvent;
            if (global.RPlat != null) global.RPlat.RecvEvent -= CurrPlat_RecvEvent;
            if (global.CurrPlat != null) global.CurrPlat.RecvEvent -= CurrPlat_RecvEvent;
            MainWindow.scanWindow = null;
            Common.Common.WriteMessage(true, ThisFile, "Window_Loaded", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("退出整版扫描窗口"));
            Common.PublicModelMethod.FlushMemory();
            Common.Common.CloseAllLed();
        }


        int status1 = 1;
        private void Btn_Program1_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckPathData(global.CurrPlat.PlatName))
                return;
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
                Cb_BackCutCheck.IsEnabled = true;
                Cb_Return.IsEnabled = true;
                Cb_Again.IsEnabled = true;

                Rb_1Mill.IsEnabled = false;
                Rb_2Saw.IsEnabled = false;
                Cb_VisionCutCheck.IsEnabled = true;
                Btn_Program2.IsEnabled = false;
                Btn_Program3.IsEnabled = false;
                Btn_Program4.IsEnabled = false;
                Btn_Program5.IsEnabled = false;
                Btn_Program6.IsEnabled = false;
                Btn_Program7.IsEnabled = false;
                Cb_MarkGroupSelect.IsEnabled = false;
                PathTypeStep = 0;
                global.leftParameter.BtSt = 1;
                global.rightParameter.BtSt = 1;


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
                global.leftParameter.BtSt = -1;
                global.rightParameter.BtSt = -1;
                Cb_PlungeCutCheck.IsEnabled = false;
                Cb_BackCutCheck.IsEnabled = false;
                Cb_Return.IsEnabled = false;
                Cb_Again.IsEnabled = false;
                Cb_VisionCutCheck.IsEnabled = false;

                Rb_1Mill.IsEnabled = true;
                Rb_2Saw.IsEnabled = true;
                Btn_Program1.IsEnabled = true;
                Btn_Program2.IsEnabled = true;
                Btn_Program3.IsEnabled = true;
                Btn_Program4.IsEnabled = true;
                Btn_Program5.IsEnabled = true;
                Btn_Program6.IsEnabled = true;
                Btn_Program7.IsEnabled = true;
                Cb_MarkGroupSelect.IsEnabled = true;
            }
        }

        int status2 = 1;
        private void Btn_Program2_Click(object sender, RoutedEventArgs e)
        {
            //if (!CheckPathData(global.CurrPlat.PlatName))
            //    return;
            if (PathTypeStep > 0)
            {
                if (!CheckPathData(global.CurrPlat.PlatName))
                    return;
            }
            if (status1 == 2)
            {
                MessageBox.Show(Lang.T("请结束新增操作"));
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

                Cb_VisionCutCheck.IsEnabled = true;

                Rb_1Mill.IsEnabled = false;
                Rb_2Saw.IsEnabled = false;
                Btn_Program1.IsEnabled = false;
                Btn_Program3.IsEnabled = false;
                Btn_Program4.IsEnabled = false;
                Btn_Program5.IsEnabled = false;
                Btn_Program6.IsEnabled = false;
                Btn_Program7.IsEnabled = false;

                Cb_MarkGroupSelect.IsEnabled = false;

                //PathTypeStep = 0;
                //global.leftParameter.BtSt = 2;
                //global.rightParameter.BtSt = 2;

                InsertPopup.VerticalOffset = -InsertPopupGrid.Height;
                InsertPopup.HorizontalOffset = (this.Width - canvas.Width - InsertPopupGrid.Width) / 2;
                InsertPopup.IsOpen = true;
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
                Cb_VisionCutCheck.IsEnabled = false;

                Rb_1Mill.IsEnabled = true;
                Rb_2Saw.IsEnabled = true;
                Btn_Program1.IsEnabled = true;
                Btn_Program2.IsEnabled = true;
                Btn_Program3.IsEnabled = true;
                Btn_Program4.IsEnabled = true;
                Btn_Program5.IsEnabled = true;
                Btn_Program6.IsEnabled = true;
                Btn_Program7.IsEnabled = true;
                Cb_MarkGroupSelect.IsEnabled = true;
                global.leftParameter.BtSt = -1;
                global.rightParameter.BtSt = -1;
                try
                {

                    int PathType;
                    if (Rb_Path1.IsChecked.Value)
                    {
                        PathType = 1;
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (dt.Rows[i][0].ToString() == InsertPos.ToString())
                            {
                                if (string.IsNullOrEmpty(dt.Rows[i][3].ToString()) && string.IsNullOrEmpty(dt.Rows[i][4].ToString()))
                                {
                                    dt.Rows.RemoveAt(i);
                                    for (int ix = 0; ix < dt.Rows.Count; ix++)
                                    {
                                        dt.Rows[ix][0] = (ix + 1).ToString();
                                    }
                                    break;
                                }
                            }
                        }
                    }
                    else if (Rb_Path2.IsChecked.Value)
                    {
                        PathType = 2;
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (dt.Rows[i][0].ToString() == InsertPos.ToString())
                            {
                                if (string.IsNullOrEmpty(dt.Rows[i][3].ToString()) && string.IsNullOrEmpty(dt.Rows[i][4].ToString()))
                                {
                                    dt.Rows.RemoveAt(i);
                                    for (int ix = 0; ix < dt.Rows.Count; ix++)
                                    {
                                        dt.Rows[ix][0] = (ix + 1).ToString();
                                    }
                                    break;
                                }
                            }
                        }
                    }
                    else if (Rb_Path3.IsChecked.Value)
                    {
                        PathType = 3;
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (dt.Rows[i][0].ToString() == InsertPos.ToString())
                            {
                                if (string.IsNullOrEmpty(dt.Rows[i][3].ToString()) && string.IsNullOrEmpty(dt.Rows[i][4].ToString()))
                                {
                                    dt.Rows.RemoveAt(i);
                                    dt.Rows.RemoveAt(i);
                                    for (int ix = 0; ix < dt.Rows.Count; ix++)
                                    {
                                        dt.Rows[ix][0] = (ix + 1).ToString();
                                    }
                                    break;
                                }
                            }
                        }
                    }
                    else if (Rb_Path4.IsChecked.Value)
                    {
                        PathType = 4;
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (dt.Rows[i][0].ToString() == InsertPos.ToString())
                            {
                                if (string.IsNullOrEmpty(dt.Rows[i][3].ToString()) && string.IsNullOrEmpty(dt.Rows[i][4].ToString()))
                                {
                                    dt.Rows.RemoveAt(i);
                                    for (int ix = 0; ix < dt.Rows.Count; ix++)
                                    {
                                        dt.Rows[ix][0] = (ix + 1).ToString();
                                    }
                                    break;
                                }
                            }
                        }
                    }
                    else if (Rb_Path5.IsChecked.Value)
                    {
                        PathType = 5;
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (dt.Rows[i][0].ToString() == InsertPos.ToString())
                            {
                                if (string.IsNullOrEmpty(dt.Rows[i][3].ToString()) && string.IsNullOrEmpty(dt.Rows[i][4].ToString()))
                                {
                                    dt.Rows.RemoveAt(i);
                                    for (int ix = 0; ix < dt.Rows.Count; ix++)
                                    {
                                        dt.Rows[ix][0] = (ix + 1).ToString();
                                    }
                                    break;
                                }
                            }
                        }
                    }
                    else if (Rb_Path6.IsChecked.Value)
                    {
                        PathType = 6;
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (dt.Rows[i][0].ToString() == InsertPos.ToString())
                            {
                                if (string.IsNullOrEmpty(dt.Rows[i][3].ToString()) && string.IsNullOrEmpty(dt.Rows[i][4].ToString()))
                                {
                                    dt.Rows.RemoveAt(i);
                                    dt.Rows.RemoveAt(i);
                                    dt.Rows.RemoveAt(i);
                                    for (int ix = 0; ix < dt.Rows.Count; ix++)
                                    {
                                        dt.Rows[ix][0] = (ix + 1).ToString();
                                    }
                                    break;
                                }
                            }
                        }
                    }

                }
                catch { }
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
                int cutSpeed = 0;
                int upCutter = 0;
                if (global.CurrPlat.PlatName == 1)
                {
                    cutSpeed = global.systemParameter.LeftCutSpeed;
                    upCutter = global.systemParameter.LeftUpCutter;
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    cutSpeed = global.systemParameter.RightCutSpeed;
                    upCutter = global.systemParameter.RightUpCutter;
                }

                int PathType = 0;
                if (Rb_Path1.IsChecked.Value)
                {
                    PathType = 1;
                }
                else if (Rb_Path2.IsChecked.Value)
                {
                    PathType = 2;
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
                Rb_Path1.IsEnabled = false;
                Rb_Path2.IsEnabled = false;
                Rb_Path3.IsEnabled = false;
                Rb_Path4.IsEnabled = false;
                Rb_Path5.IsEnabled = false;
                Rb_Path6.IsEnabled = false;

                InsertPos = Convert.ToInt32(Tb_Number.Text);

                if (Convert.ToInt32(dt.Rows[InsertPos - 1][11]) == 32)
                {
                    InsertPos -= 1;
                }
                else if (Convert.ToInt32(dt.Rows[InsertPos - 1][11]) == 62)
                {
                    InsertPos -= 1;
                }
                else if (Convert.ToInt32(dt.Rows[InsertPos - 1][11]) == 63)
                {
                    InsertPos -= 2;
                }
                switch (PathType)
                {
                    case 1:
                        DataRow dr = dt.NewRow();
                        dr[0] = InsertPos;
                        dr[1] = Lang.T("线");
                        dr[2] = "00";
                        dr[9] = cutSpeed;
                        dr[10] = upCutter;
                        dr[11] = PathType;
                        dr[12] = angle;
                        dr[13] = cutter;
                        dt.Rows.InsertAt(dr, InsertPos - 1);
                        break;
                    case 2:
                        DataRow dr2 = dt.NewRow();
                        dr2[0] = InsertPos;
                        dr2[1] = Lang.T("点");
                        dr2[2] = "00";
                        dr2[9] = cutSpeed;
                        dr2[10] = upCutter;
                        dr2[11] = PathType;
                        dr2[12] = angle;
                        dr2[13] = cutter;
                        dt.Rows.InsertAt(dr2, InsertPos - 1);
                        break;
                    case 4:
                        DataRow dr4 = dt.NewRow();
                        dr4[0] = InsertPos;
                        dr4[1] = Lang.T("弧");
                        dr4[2] = "00";
                        dr4[9] = cutSpeed;
                        dr4[10] = upCutter;
                        dr4[11] = PathType;
                        dr4[12] = angle;
                        dr4[13] = cutter;
                        dt.Rows.InsertAt(dr4, InsertPos - 1);
                        break;
                    case 5:
                        DataRow dr5 = dt.NewRow();
                        dr5[0] = InsertPos;
                        dr5[1] = Lang.T("圆");
                        dr5[2] = "00";
                        dr5[9] = cutSpeed;
                        dr5[10] = upCutter;
                        dr5[11] = PathType;
                        dr5[12] = angle;
                        dr5[13] = cutter;
                        dt.Rows.InsertAt(dr5, InsertPos - 1);
                        break;
                    case 3:
                        DataRow dr31 = dt.NewRow();
                        dr31[0] = InsertPos;
                        dr31[1] = Lang.T("L型1");
                        dr31[2] = "00";
                        dr31[9] = cutSpeed;
                        dr31[10] = upCutter;
                        dr31[11] = 31;
                        dr31[12] = angle;
                        dr31[13] = cutter;
                        dt.Rows.InsertAt(dr31, InsertPos - 1);
                        DataRow dr32 = dt.NewRow();
                        dr32[0] = InsertPos;
                        dr32[1] = Lang.T("L型2");
                        dr32[2] = "00";
                        dr32[9] = cutSpeed;
                        dr32[10] = upCutter;
                        dr32[11] = 32;
                        dr32[12] = angle;
                        dr32[13] = cutter;
                        dt.Rows.InsertAt(dr32, InsertPos);
                        break;
                    case 6:
                        DataRow dr61 = dt.NewRow();
                        dr61[0] = InsertPos;
                        dr61[1] = Lang.T("⨆型1");
                        dr61[2] = "00";
                        dr61[9] = cutSpeed;
                        dr61[10] = upCutter;
                        dr61[11] = 61;
                        dr61[12] = angle;
                        dr61[13] = cutter;
                        dt.Rows.InsertAt(dr61, InsertPos - 1);
                        DataRow dr62 = dt.NewRow();
                        dr62[0] = InsertPos;
                        dr62[1] = Lang.T("⨆型2");
                        dr62[2] = "00";
                        dr62[9] = cutSpeed;
                        dr62[10] = upCutter;
                        dr62[11] = 62;
                        dr62[12] = angle;
                        dr62[13] = cutter;
                        dt.Rows.InsertAt(dr62, InsertPos);

                        DataRow dr63 = dt.NewRow();
                        dr63[0] = InsertPos;
                        dr63[1] = Lang.T("⨆型3");
                        dr63[2] = "00";
                        dr63[9] = cutSpeed;
                        dr63[10] = upCutter;
                        dr63[11] = 63;
                        dr63[12] = angle;
                        dr63[13] = cutter;
                        dt.Rows.InsertAt(dr63, InsertPos + 1);
                        break;
                }
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dt.Rows[i][0] = (i + 1).ToString();
                }
                RefreshDataGridFun();
                DeletePath1();
                ZIndex = 0;
                DrawPath1();
                RefreshDataGridPos(InsertPos - 1, 1);
              
                this.DataGrid.UpdateLayout();
         

            }
            catch
            {

            }
            InsertPopup.IsOpen = false;
        }

        private void Btn_InsertCancel_Click(object sender, RoutedEventArgs e)
        {
            InsertPopup.IsOpen = false;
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
        private void Btn_Program3_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckPathData(global.CurrPlat.PlatName))
                return;
            if (status1 == 2)
                return;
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

                Cb_MarkGroupSelect.IsEnabled = false;
                //DeleteWindow deleteWindow = new DeleteWindow();
                //deleteWindow.RefreshDeleteFun += new DeleteWindow.RefreshDeleteHandler(RefreshDeleteFun);
                //deleteWindow.Left = this.Left + canvas.Width + (this.Width - canvas.Width - deleteWindow.Width) / 2;
                //deleteWindow.Top = this.Top + canvas.Height - 40 - deleteWindow.Height;
                //deleteWindow.ShowDialog();
                DeletePopup.VerticalOffset = -InsertPopupGrid.Height;
                DeletePopup.HorizontalOffset = (this.Width - canvas.Width - InsertPopupGrid.Width) / 2;
                DeletePopup.IsOpen = true;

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

                Cb_MarkGroupSelect.IsEnabled = true;
            }
        }
        private void Btn_DeleteOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_Start.Text) > Convert.ToInt32(Tb_End.Text))
                {
                    Tb_CopyInfo.Text = Lang.T("切割编号与切割区块无法对应，请确认！");
                    CopyInfoPopup.VerticalOffset = canvas.Height * 1 / 2;
                    CopyInfoPopup.HorizontalOffset = canvas.Width * 1.3 / 3;
                    CopyInfoPopup.IsOpen = true;
                    var timer1 = new System.Timers.Timer(2000);
                    timer1.AutoReset = false;
                    timer1.Elapsed += OnTimedEvent1;
                    timer1.Start();
                    return;
                }
                int startIndex = Convert.ToInt32(Tb_Start.Text);
                int endIndex = Convert.ToInt32(Tb_End.Text);

              
                    if (global.CurrPlat.PlatName == 1)
                    {
                        if (!(bool)Cb_All.IsChecked)
                        {
                            //判断当前笔画是否完整
                            int type = Convert.ToInt32(dt.Rows[startIndex - 1][11]);
                            if (type == 32 || type == 62)
                            {
                                startIndex -= 1;
                            }
                            else if (type == 63)
                            {
                                startIndex -= 2;
                            }

                            type = Convert.ToInt32(dt.Rows[endIndex - 1][11]);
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

                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                if (Convert.ToInt32(dt.Rows[i][0]) >= startIndex &&
                                    Convert.ToInt32(dt.Rows[i][0]) <= endIndex)
                                {
                                if (Convert.ToInt32(dt.Rows[i][2]) == 100)
                                {
                                    //删除切割检测数据
                                    if (global.CurrPlat.PlatName == 1)
                                    {
                                        global.leftParameter.NewVisionCut.Remove(dt.Rows[i][14].ToString());
                                    }
                                    else
                                    {
                                        global.rightParameter.NewVisionCut.Remove(dt.Rows[i][14].ToString());
                                    }
                                }
                                dt.Rows.RemoveAt(i);
                                    i--;
                                }
                            }
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                               dt.Rows[i][0] = (i + 1).ToString();
                            }
                        }
                        else
                        {
                            dt.Clear();
                            global.leftParameter.CutAmountAppoint = false;
                            global.leftParameter.appointDt.Clear();
                        }
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        if (!(bool)Cb_All.IsChecked)
                        {
                            //判断当前笔画是否完整
                            int type = Convert.ToInt32(dt.Rows[startIndex - 1][11]);
                            if (type == 32 || type == 62)
                            {
                                startIndex -= 1;
                            }
                            else if (type == 63)
                            {
                                startIndex -= 2;
                            }

                            type = Convert.ToInt32(dt.Rows[endIndex - 1][11]);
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
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                if (Convert.ToInt32(dt.Rows[i][0]) >= startIndex &&
                                    Convert.ToInt32(dt.Rows[i][0]) <= endIndex)
                                {
                                if (Convert.ToInt32(dt.Rows[i][2]) == 100)
                                {
                                    //删除切割检测数据
                                    if (global.CurrPlat.PlatName == 1)
                                    {
                                        global.leftParameter.NewVisionCut.Remove(dt.Rows[i][14].ToString());
                                    }
                                    else
                                    {
                                        global.rightParameter.NewVisionCut.Remove(dt.Rows[i][14].ToString());
                                    }
                                }
                                dt.Rows.RemoveAt(i);
                                    i--;
                                }
                            }
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                dt.Rows[i][0] = (i + 1).ToString();
                            }
                        }
                        else
                        {
                        if (global.CurrPlat.PlatName == 1)
                        {
                            global.leftParameter.NewVisionCut.Clear();
                        }
                        else
                        {
                            global.rightParameter.NewVisionCut.Clear();
                        }
                        dt.Clear();
                            global.rightParameter.CutAmountAppoint = false;
                            global.rightParameter.appointDt.Clear();
                        }
                    }


            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
            }
            RefreshDeleteFun();
            DeletePopup.IsOpen = false;
            DeletePath1();
            ZIndex = 0;
            DrawPath1();
        }

        private void Btn_DeleteCancel_Click(object sender, RoutedEventArgs e)
        {
            DeletePopup.IsOpen = false;
            RefreshDeleteFun();
        }

        private void Tb_Start_PreviewTextInput(object sender, TextCompositionEventArgs e)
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

        private void Tb_End_PreviewTextInput(object sender, TextCompositionEventArgs e)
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
                    Tb_End.Text = dt.Rows.Count.ToString();
                    Tb_End.IsEnabled = false;
                }
                if (global.CurrPlat.PlatName == 2)
                {
                    Tb_End.Text = dt.Rows.Count.ToString();
                    Tb_End.IsEnabled = false;
                }
            }
            catch
            { }
        }

        private void Cb_All_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_Start.Text = "1";
                Tb_Start.IsEnabled = true;
                if (global.CurrPlat.PlatName == 1)
                {
                    Tb_End.Text = dt.Rows.Count.ToString();
                    Tb_End.IsEnabled = true;
                }
                if (global.CurrPlat.PlatName == 2)
                {
                    Tb_End.Text = dt.Rows.Count.ToString();
                    Tb_End.IsEnabled = true;
                }
            }
            catch
            { }
        }

        private void RefreshDeleteFun()
        {
            Btn_Program3_Click(null, null);
            RefreshDataGridFun();
        }
        private void Tb_Start_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {

                if (Convert.ToInt32(Tb_Start.Text) < 1 || Convert.ToInt32(Tb_Start.Text) > dt.Rows.Count)
                {
                    Tb_Start.Text = "1";
                }

            }
            catch { }
        }

        private void Tb_End_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {

                if (Convert.ToInt32(Tb_End.Text) < 1 || Convert.ToInt32(Tb_End.Text) > dt.Rows.Count)
                {
                    if (dt.Rows.Count > 0)
                        Tb_End.Text = dt.Rows.Count.ToString();
                }

            }
            catch { }
        }

        int status4 = 1;
        private void Btn_Program4_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckPathData(global.CurrPlat.PlatName))
                return;
            if (status1 == 2)
                return;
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

                Cb_MarkGroupSelect.IsEnabled = false;
                CopyPopup.VerticalOffset = -CopyPopupGrid.Height;
                CopyPopup.HorizontalOffset = (this.Width - canvas.Width - CopyPopupGrid.Width) / 2;
                CopyPopup.IsOpen = true;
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

                Cb_MarkGroupSelect.IsEnabled = true;
            }
        }
        private void Cb_CopyAll_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_CopyStart.Text = "1";
                Tb_CopyStart.IsEnabled = false;
                if (global.CurrPlat.PlatName == 1)
                {
                    Tb_CopyEnd.Text = dt.Rows.Count.ToString();
                    Tb_CopyEnd.IsEnabled = false;
                }
                if (global.CurrPlat.PlatName == 2)
                {
                    Tb_CopyEnd.Text = dt.Rows.Count.ToString();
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
                    Tb_CopyEnd.Text = dt.Rows.Count.ToString();
                    Tb_CopyEnd.IsEnabled = true;
                }
                if (global.CurrPlat.PlatName == 2)
                {
                    Tb_CopyEnd.Text = dt.Rows.Count.ToString();
                    Tb_CopyEnd.IsEnabled = true;
                }
            }
            catch
            { }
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
                Tb_CopyInfo.Text = Lang.T("切割编号与切割区块无法对应，请确认！");
                CopyInfoPopup.VerticalOffset = canvas.Height * 1 / 2;
                CopyInfoPopup.HorizontalOffset = canvas.Width * 1.3 / 3;
                CopyInfoPopup.IsOpen = true;
                var timer1 = new System.Timers.Timer(2000);
                timer1.AutoReset = false;
                timer1.Elapsed += OnTimedEvent1;
                timer1.Start();
                return;
            }
            if (Convert.ToInt32(Tb_CopyX.Text) < 1 || Convert.ToInt32(Tb_CopyY.Text) < 1
                || (Convert.ToInt32(Tb_CopyX.Text) == 1 && Convert.ToInt32(Tb_CopyY.Text) == 1))
            {
                Tb_CopyInfo.Text = Lang.T("数量须大于1，请重新输入！");
                CopyInfoPopup.VerticalOffset = canvas.Height / 2;
                CopyInfoPopup.HorizontalOffset = canvas.Width * 1.3 / 3;
                CopyInfoPopup.IsOpen = true;
                var timer1 = new System.Timers.Timer(2000);
                timer1.AutoReset = false;
                timer1.Elapsed += OnTimedEvent1;
                timer1.Start();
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
            int err = 0;
            while (cRun)
            {
                switch (CSTEP)
                {
                    case 0:

                        global.CurrCut.MoveToCameraFocalDistance(true, false, ref err);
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
                                    CopyVisionStartPopup.VerticalOffset = -CopyVisionStartPopupGrid.Height;
                                    CopyVisionStartPopup.HorizontalOffset = (this.Width - canvas.Width - CopyVisionStartPopupGrid.Width) / 2;
                                    CopyVisionStartPopup.IsOpen = true;
                                    CSTEP = 300;
                                }
                                else
                                {
                                    CopyPopup.IsOpen = false;
                                    Bb_CopyVisionStart.Text = Lang.T("目前设定垂直Y复制阵列[光学]");
                                    CopyVisionStartPopup.VerticalOffset = -CopyVisionStartPopupGrid.Height;
                                    CopyVisionStartPopup.HorizontalOffset = (this.Width - canvas.Width - CopyVisionStartPopupGrid.Width) / 2;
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
                                CopyVisionEndXPopup.VerticalOffset = -CopyVisionEndXPopupGrid.Height;
                                CopyVisionEndXPopup.HorizontalOffset = (this.Width - canvas.Width - CopyVisionEndXPopupGrid.Width) / 2;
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
                                CopyVisionEndYPopup.VerticalOffset = -CopyVisionEndYPopupGrid.Height;
                                CopyVisionEndYPopup.HorizontalOffset = (this.Width - canvas.Width - CopyVisionEndYPopupGrid.Width) / 2;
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
                                CopyVisionCheckPopup.VerticalOffset = -CopyVisionCheckPopupGrid.Height;
                                CopyVisionCheckPopup.HorizontalOffset = (this.Width - canvas.Width - CopyVisionCheckPopupGrid.Width) / 2;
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
            int err = 0;
            while (cRun)
            {
                switch (CSTEP)
                {
                    case 0:
                        global.CurrCut.MoveToCameraFocalDistance(true, false, ref err);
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
                                    CopyHandMovementStartPopup.VerticalOffset = -CopyHandMovementStartPopupGrid.Height;
                                    CopyHandMovementStartPopup.HorizontalOffset = (this.Width - canvas.Width - CopyHandMovementStartPopupGrid.Width) / 2;
                                    CopyHandMovementStartPopup.IsOpen = true;
                                    CSTEP = 300;
                                }
                                else
                                {
                                    CopyPopup.IsOpen = false;
                                    Bb_CopyHandMovementStart.Text = Lang.T("目前设定垂直Y复制阵列[手动]");
                                    CopyHandMovementStartPopup.VerticalOffset = -CopyHandMovementStartPopupGrid.Height;
                                    CopyHandMovementStartPopup.HorizontalOffset = (this.Width - canvas.Width - CopyHandMovementStartPopupGrid.Width) / 2;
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
                                CopyHandMovementEndXPopup.VerticalOffset = -CopyHandMovementEndXPopupGrid.Height;
                                CopyHandMovementEndXPopup.HorizontalOffset = (this.Width - canvas.Width - CopyHandMovementEndXPopupGrid.Width) / 2;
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
                                CopyHandMovementEndYPopup.VerticalOffset = -CopyHandMovementEndYPopupGrid.Height;
                                CopyHandMovementEndYPopup.HorizontalOffset = (this.Width - canvas.Width - CopyHandMovementEndYPopupGrid.Width) / 2;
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
                                CopyHandMovementCheckPopup.VerticalOffset = -CopyHandMovementCheckPopupGrid.Height;
                                CopyHandMovementCheckPopup.HorizontalOffset = (this.Width - canvas.Width - CopyHandMovementCheckPopupGrid.Width) / 2;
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

        private void Btn_CopyVisionStartOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int err = 0;
                Thread.Sleep(global.systemParameter.MarkDelay);
                Shot = true;
                Thread.Sleep(30);
                Bitmap ho_Image;
                camera.GrabOneImage(out ho_Image);
                if (ho_Image == null)
                {
                    msg = Lang.T("相机获取图像失败");
                    STEP = 100;
                    Shot = false;
                    return;
                }
                ThreadParam threadParam = new ThreadParam();
                threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                if (ho_Image != null)
                {
                    ho_Image.Dispose();
                   
                }

                Shot = false;

                threadParam.rectangleView.X = 0;
                threadParam.rectangleView.Y = 0;
                threadParam.rectangleView.Width = (float)canvas.Width;
                threadParam.rectangleView.Height = (float)canvas.Height;

                //图片相对容器坐标
                threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;

                threadParam.ViewWidth = (float)canvas.Width;
                threadParam.ViewHeight = (float)canvas.Height;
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
                    Tb_CopyInfo.Text = Lang.T("Mark获取失败，请重新输入！");
                    CopyInfoPopup.VerticalOffset = canvas.Height / 2;
                    CopyInfoPopup.HorizontalOffset = canvas.Width * 1.3 / 3;
                    CopyInfoPopup.IsOpen = true;
                    var timer1 = new System.Timers.Timer(2000);
                    timer1.AutoReset = false;
                    timer1.Elapsed += OnTimedEvent1;
                    timer1.Start();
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
                int err = 0;
                Thread.Sleep(global.systemParameter.MarkDelay);
                Shot = true;
                Thread.Sleep(30);
                Bitmap ho_Image;
                camera.GrabOneImage(out ho_Image);
                if (ho_Image == null)
                {
                    msg = Lang.T("相机获取图像失败");
                    STEP = 100;
                    Shot = false;
                    return;
                }
                ThreadParam threadParam = new ThreadParam();
                threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                if (ho_Image != null)
                {
                    ho_Image.Dispose();
                   
                }
                Shot = false;

                threadParam.rectangleView.X = 0;
                threadParam.rectangleView.Y = 0;
                threadParam.rectangleView.Width = (float)canvas.Width;
                threadParam.rectangleView.Height = (float)canvas.Height;

                //图片相对容器坐标
                threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;

                threadParam.ViewWidth = (float)canvas.Width;
                threadParam.ViewHeight = (float)canvas.Height;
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
                    Tb_CopyInfo.Text = Lang.T("Mark获取失败，请重新输入！");
                    CopyInfoPopup.VerticalOffset = canvas.Height / 2;
                    CopyInfoPopup.HorizontalOffset = canvas.Width * 1.3 / 3;
                    CopyInfoPopup.IsOpen = true;
                    var timer1 = new System.Timers.Timer(2000);
                    timer1.AutoReset = false;
                    timer1.Elapsed += OnTimedEvent1;
                    timer1.Start();
                }

            }
            catch { }
        }

        private void Btn_CopyVisionEndYOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int err = 0;
                Thread.Sleep(global.systemParameter.MarkDelay);
                Shot = true;
                Thread.Sleep(30);
                Bitmap ho_Image;

                camera.GrabOneImage(out ho_Image);
                if (ho_Image == null)
                {
                    msg = Lang.T("相机获取图像失败");
                    STEP = 100;
                    Shot = false;
                    return;
                }
                ThreadParam threadParam = new ThreadParam();
                threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                if (ho_Image != null)
                {
                    ho_Image.Dispose();
                   
                }
                Shot = false;

                threadParam.rectangleView.X = 0;
                threadParam.rectangleView.Y = 0;
                threadParam.rectangleView.Width = (float)canvas.Width;
                threadParam.rectangleView.Height = (float)canvas.Height;

                //图片相对容器坐标
                threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;

                threadParam.ViewWidth = (float)canvas.Width;
                threadParam.ViewHeight = (float)canvas.Height;
                threadParam.CurMarkIndex = 1;

                if (Mark.MarkTool.AutoFindMark(threadParam, MSINDEX, ref err))
                {
                    if (global.CurrPlat.PlatName == 1)
                    {
                        EndYMarkPoint.X = global.leftParameter.CurMarkPoint1.X;
                        EndYMarkPoint.Y = global.leftParameter.CurMarkPoint1.Y;
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        EndYMarkPoint.X = global.rightParameter.CurMarkPoint1.X;
                        EndYMarkPoint.Y = global.rightParameter.CurMarkPoint1.Y;
                    }
                    CSTEP = 5;
                }
                else
                {
                    Tb_CopyInfo.Text = Lang.T("Mark获取失败，请重新输入！");
                    CopyInfoPopup.VerticalOffset = canvas.Height / 2;
                    CopyInfoPopup.HorizontalOffset = canvas.Width * 1.3 / 3;
                    CopyInfoPopup.IsOpen = true;
                    var timer1 = new System.Timers.Timer(2000);
                    timer1.AutoReset = false;
                    timer1.Elapsed += OnTimedEvent1;
                    timer1.Start();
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
                            int st = 0;
                            int ed = 0;
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                st = Convert.ToInt32(Tb_CopyStart.Text);
                                ed = Convert.ToInt32(Tb_CopyEnd.Text);
                            }));
                            for (int ix = st - 1; ix < ed; ix++)
                            {
                                switch (Convert.ToInt32(dt.Rows[ix][11].ToString()))
                                {
                                    case 1:
                                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("线"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"),
                                            dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                        break;
                                    case 31:
                                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("L型1"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                        break;
                                    case 32:
                                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("L型2"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                        break;
                                    case 61:
                                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("⨆型1"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                        break;
                                    case 62:
                                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("⨆型2"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                        break;
                                    case 63:
                                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("⨆型3"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                        break;
                                    case 2:
                                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("点"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", "", "", dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                        break;
                                    case 4:
                                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("弧"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][5].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][6].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                        break;
                                    case 5:
                                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("圆"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][5].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][6].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                        break;
                                }
                            }

                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                RefreshDataGridFun();
                            }));
                        }
                    }
                }
                else if (ctX > 1)
                {
                    for (int j = 1; j < ctX; j++)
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
                            switch (Convert.ToInt32(dt.Rows[ix][11].ToString()))
                            {
                                case 1:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("线"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 31:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("L型1"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 32:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("L型2"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 61:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("⨆型1"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 62:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("⨆型2"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 63:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("⨆型3"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 2:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("点"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", "", "", dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 4:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("弧"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][5].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][6].ToString()) + dstY1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 5:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("圆"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][5].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][6].ToString()) + dstY1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                            }
                        }
                        //this.Dispatcher.Invoke(new Action(() =>
                        //{
                        //    RefreshDataGridFun();
                        //}));
                    }
                }
                else if (ctY > 1)
                {
                    for (int i = 1; i < ctY; i++)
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
                            switch (Convert.ToInt32(dt.Rows[ix][11].ToString()))
                            {
                                case 1:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("线"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 31:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("L型1"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 32:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("L型2"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 61:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("⨆型1"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 62:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("⨆型2"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 63:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("⨆型3"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 2:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("点"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", "", "", dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 4:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("弧"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][5].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][6].ToString()) + dstY2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 5:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("圆"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][5].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][6].ToString()) + dstY2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                            }
                        }
                        //this.Dispatcher.Invoke(new Action(() =>
                        //{
                        //    RefreshDataGridFun();
                        //}));
                    }

                }
                this.Dispatcher.Invoke(new Action(() =>
                {
                    //RefreshDataGridFun();
                    DeletePath1();
                    ZIndex = 0;
                }));
                DrawPath1();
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

        private void Tb_CopyStart_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {

                if (Convert.ToInt32(Tb_CopyStart.Text) < 1 || Convert.ToInt32(Tb_CopyStart.Text) > dt.Rows.Count)
                {
                    Tb_CopyStart.Text = "1";
                }

            }
            catch { }
        }

        private void Tb_CopyEnd_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {

                if (Convert.ToInt32(Tb_CopyEnd.Text) < 1 || Convert.ToInt32(Tb_CopyEnd.Text) > dt.Rows.Count)
                {
                    if (dt.Rows.Count > 0)
                        Tb_CopyEnd.Text = dt.Rows.Count.ToString();
                }

            }
            catch { }
        }
        private void Btn_CopyHandMovementStartOk_Click(object sender, RoutedEventArgs e)
        {
            float curpos0 = 0;
            int nAxis;
            int err = 0;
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
            int err = 0;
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
            int err = 0;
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
                            int st = 0;
                            int ed = 0;
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                st = Convert.ToInt32(Tb_CopyStart.Text);
                                ed = Convert.ToInt32(Tb_CopyEnd.Text);
                            }));
                            for (int ix = st - 1; ix < ed; ix++)
                            {
                                switch (Convert.ToInt32(dt.Rows[ix][11].ToString()))
                                {
                                    case 1:
                                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("线"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                        break;
                                    case 31:
                                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("L型1"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                        break;
                                    case 32:
                                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("L型2"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                        break;
                                    case 61:
                                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("⨆型1"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                        break;
                                    case 62:
                                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("⨆型2"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                        break;
                                    case 63:
                                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("⨆型3"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                        break;
                                    case 2:
                                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("点"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), "", "", "", "", dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                        break;
                                    case 4:
                                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("弧"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][5].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][6].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                        break;
                                    case 5:
                                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("圆"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][5].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][6].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                        break;
                                }
                            }
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                RefreshDataGridFun();
                            }));

                        }
                    }
                }
                else if (ctX > 1)
                {
                    for (int j = 1; j < ctX; j++)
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
                            switch (Convert.ToInt32(dt.Rows[ix][11].ToString()))
                            {
                                case 1:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("线"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 31:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("L型1"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 32:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("L型2"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 61:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("⨆型1"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 62:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("⨆型2"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 63:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("⨆型3"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 2:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("点"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), "", "", "", "", dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 4:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("弧"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][5].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][6].ToString()) + dstY1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 5:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("圆"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][5].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][6].ToString()) + dstY1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX1 * j).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY1 * j).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                            }
                        }
                        this.Dispatcher.Invoke(new Action(() =>
                        {
                            RefreshDataGridFun();
                        }));

                    }
                }
                else if (ctY > 1)
                {
                    for (int i = 1; i < ctY; i++)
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
                            switch (Convert.ToInt32(dt.Rows[ix][11].ToString()))
                            {
                                case 1:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("线"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 31:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("L型1"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 32:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("L型2"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 61:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("⨆型1"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 62:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("⨆型2"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 63:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("⨆型3"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 2:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("点"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), "", "", "", "", dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 4:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("弧"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][5].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][6].ToString()) + dstY2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                                case 5:
                                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("圆"), "00", (Convert.ToSingle(dt.Rows[ix][3].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][4].ToString()) + dstY2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][5].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][6].ToString()) + dstY2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][7].ToString()) + dstX2 * i).ToString("f3"), (Convert.ToSingle(dt.Rows[ix][8].ToString()) + dstY2 * i).ToString("f3"), dt.Rows[ix][9].ToString(), dt.Rows[ix][10].ToString(), Convert.ToInt32(dt.Rows[ix][11].ToString()), Convert.ToInt32(dt.Rows[ix][12].ToString()), Convert.ToInt32(dt.Rows[ix][13].ToString()));
                                    break;
                            }
                        }
                        this.Dispatcher.Invoke(new Action(() =>
                        {
                            RefreshDataGridFun();
                        }));
                    }

                }
                this.Dispatcher.Invoke(new Action(() =>
                {
                    DeletePath1();
                    ZIndex = 0;

                }));
                DrawPath1();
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
            if (!CheckPathData(global.CurrPlat.PlatName))
                return;
            if (status1 == 2)
                return;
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

                Cb_MarkGroupSelect.IsEnabled = false;

                img.Visibility = Visibility.Hidden;
                rect2.Visibility = Visibility.Hidden;
                ellipse.Visibility = Visibility.Hidden;
                lineV.Visibility = Visibility.Hidden;
                lineH.Visibility = Visibility.Hidden;
                //DrawPath();

                if (pathViewWindow != null)
                {
                    pathViewWindow.Close();
                    pathViewWindow = null;
                }
                pathViewWindow = new PathViewWindow();
                global.PlatformIndexP = global.CurrPlat.PlatName;
                pathViewWindow.lrParamOrg = global.CurrPlat.PlatName == 1 ? global.leftParameter : global.rightParameter;
                pathViewWindow.Left = 0;
                pathViewWindow.Top = 0;
                //pathViewWindow.Left = MainWindow.cameraPage.canvas.TransformToAncestor(this).Transform(new System.Windows.Point(0, 0)).X;
                //pathViewWindow.Top = MainWindow.cameraPage.canvas.TransformToAncestor(this).Transform(new System.Windows.Point(0, 0)).Y;
                pathViewWindow.Width = canvas.ActualWidth;
                pathViewWindow.Height = canvas.ActualHeight;
                //pathViewWindow.Width = MainWindow.CameraUIView_Width;
                //pathViewWindow.Height = MainWindow.CameraUIView_Height;
                pathViewWindow.isDisplayScanImg = false;
                pathViewWindow.Show();
                //Thread pathViewThread = new Thread(PathViewThreadFun);
                //pathViewThread.IsBackground = true;
                //pathViewThread.Start();
            }
            else
            {
                status5 = 1;
                Btn_Program5.Style = FindResource("ButtonStyle22") as Style;
                img.Visibility = Visibility.Visible;
                rect2.Visibility = Visibility.Visible;
                ellipse.Visibility = Visibility.Visible;
                lineV.Visibility = Visibility.Visible;
                lineH.Visibility = Visibility.Visible;
                DeletePath();
                Btn_Program1.IsEnabled = true;
                Btn_Program2.IsEnabled = true;
                Btn_Program3.IsEnabled = true;
                Btn_Program4.IsEnabled = true;
                Btn_Program5.IsEnabled = true;
                Btn_Program6.IsEnabled = true;
                Btn_Program7.IsEnabled = true;

                Cb_MarkGroupSelect.IsEnabled = true;

                if (pathViewWindow != null)
                    pathViewWindow.Close();
                pathViewWindow = null;
            }
        }


        private void PathViewThreadFun()
        {
            DrawPath();
        }

        private void DrawPath()
        {
            try
            {
                double minX, minY, maxX, maxY;
                MinAndMaxXY(dt, BaseMarkPoint1, out minX, out minY, out maxX, out maxY);

                if (BaseMarkPoint1.X < minX)
                    minX = BaseMarkPoint1.X;
                if (BaseMarkPoint1.X > maxX)
                    maxX = BaseMarkPoint1.X;

                if (BaseMarkPoint2.X < minX)
                    minX = BaseMarkPoint2.X;
                if (BaseMarkPoint2.X > maxX)
                    maxX = BaseMarkPoint2.X;

                if (BaseMarkPoint1.Y < minY)
                    minY = BaseMarkPoint1.Y;
                if (BaseMarkPoint1.Y > maxY)
                    maxY = BaseMarkPoint1.Y;

                if (BaseMarkPoint2.Y < minY)
                    minY = BaseMarkPoint2.Y;
                if (BaseMarkPoint2.Y > maxY)
                    maxY = BaseMarkPoint2.Y;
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
                    DrawMark(15 + orgX + (BaseMarkPoint1.X - minX) / m, 15 + orgY + (BaseMarkPoint1.Y - minY) / m);

                    DrawMark(15 + orgX + (BaseMarkPoint2.X - minX) / m, 15 + orgY + (BaseMarkPoint2.Y - minY) / m);
                }));
                orgX1 = 15 + orgX + (BaseMarkPoint1.X - minX) / m;
                orgY1 = 15 + orgY + (BaseMarkPoint1.Y - minY) / m;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    switch (Convert.ToInt32(dt.Rows[i][11]))
                    {
                        case 1:
                            //
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                DrawDottedLine(dt, i, m, orgX1, orgY1);
                                DrawLine(dt, i, m, orgX1, orgY1);
                            }));
                            break;
                        case 2:
                            //
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                DrawDottedLine(dt, i, m, orgX1, orgY1);
                                DrawPoint(dt, i, m, orgX1, orgY1);
                            }));
                            break;
                        case 31:
                            //
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                DrawDottedLine(dt, i, m, orgX1, orgY1);
                                DrawLine(dt, i, m, orgX1, orgY1);
                            }));
                            break;
                        case 32:
                            //
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                DrawDottedLine36(dt, i, m, orgX1, orgY1);
                                DrawLine(dt, i, m, orgX1, orgY1);
                            }));
                            break;
                        case 61:
                            //
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                DrawDottedLine(dt, i, m, orgX1, orgY1);
                                DrawLine(dt, i, m, orgX1, orgY1);
                            }));
                            break;
                        case 62:
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                DrawLine(dt, i, m, orgX1, orgY1);
                            }));
                            break;
                        case 63:
                            //
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                DrawDottedLine36(dt, i, m, orgX1, orgY1);
                                DrawLine(dt, i, m, orgX1, orgY1);
                            }));
                            break;
                        case 5:
                            //
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                DrawDottedLine(dt, i, m, orgX1, orgY1);
                                DrawCircel(dt, i, m, orgX1, orgY1);
                            }));
                            break;
                        case 4:
                            //
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                DrawDottedLine(dt, i, m, orgX1, orgY1);
                                DrawArc(dt, i, m, orgX1, orgY1);
                            }));
                            break;
                    }
                }
            }
            catch
            { }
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
                if (minX == 0 && maxX == 0 && minY == 0 && maxY == 0)
                {
                    minX = markPoint1.X;
                    maxX = markPoint1.X;
                    minY = markPoint1.Y;
                    maxY = markPoint1.Y;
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
                canvas.Children.Add(lineM21);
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
                canvas.Children.Add(lineM22);
            }
            catch { }
        }

        public void DrawLine(DataTable dt, int i, double m, double orgX, double orgY)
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
                line1.X1 = orgX + Convert.ToDouble(dt.Rows[i][3]) / m;
                line1.X2 = orgX + Convert.ToDouble(dt.Rows[i][7]) / m;
                line1.Y1 = orgY + Convert.ToDouble(dt.Rows[i][4]) / m;
                line1.Y2 = orgY + Convert.ToDouble(dt.Rows[i][8]) / m; ;
                line1.Name = "line";
                canvas.Children.Add(line1);
                TextBlock textBlock = new TextBlock();
                textBlock.Name = "textBlock1";
                textBlock.Foreground = System.Windows.Media.Brushes.Blue;
                textBlock.Text = (i + 1).ToString();
                Canvas.SetLeft(textBlock, line1.X1);
                Canvas.SetTop(textBlock, line1.Y1);
                canvas.Children.Add(textBlock);
            }
            catch { }
        }

        public void DrawCircel(DataTable dt, int i, double m, double orgX, double orgY)
        {
            try
            {
                PointF pt1 = new PointF();
                PointF pt2 = new PointF();
                PointF pt3 = new PointF();
                pt1.X = (float)(orgX + Convert.ToDouble(dt.Rows[i][3]) / m);
                pt1.Y = (float)(orgY + Convert.ToDouble(dt.Rows[i][4]) / m);
                pt2.X = (float)(orgX + Convert.ToDouble(dt.Rows[i][5]) / m);
                pt2.Y = (float)(orgY + Convert.ToDouble(dt.Rows[i][6]) / m);
                pt3.X = (float)(orgX + Convert.ToDouble(dt.Rows[i][7]) / m);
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
                canvas.Children.Add(ellipse5);
                TextBlock textBlock = new TextBlock();
                textBlock.Name = "textBlock1";
                textBlock.Foreground = System.Windows.Media.Brushes.Blue;
                textBlock.Text = (i + 1).ToString();
                Canvas.SetLeft(textBlock, cx - r);
                Canvas.SetTop(textBlock, cy - r);
                canvas.Children.Add(textBlock);
            }
            catch { }
        }

        public void DrawArc(DataTable dt, int i, double m, double orgX, double orgY)
        {
            try
            {
                PointF pt51 = new PointF();
                PointF pt52 = new PointF();
                PointF pt53 = new PointF();
                pt51.X = (float)(orgX + Convert.ToDouble(dt.Rows[i][3]) / m);
                pt51.Y = (float)(orgY + Convert.ToDouble(dt.Rows[i][4]) / m);
                pt52.X = (float)(orgX + Convert.ToDouble(dt.Rows[i][5]) / m);
                pt52.Y = (float)(orgY + Convert.ToDouble(dt.Rows[i][6]) / m);
                pt53.X = (float)(orgX + Convert.ToDouble(dt.Rows[i][7]) / m);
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
                canvas.Children.Add(path);
                TextBlock textBlock = new TextBlock();
                textBlock.Name = "textBlock1";
                textBlock.Foreground = System.Windows.Media.Brushes.Blue;
                textBlock.Text = (i + 1).ToString();
                Canvas.SetLeft(textBlock, pt51.X);
                Canvas.SetTop(textBlock, pt51.Y);
                canvas.Children.Add(textBlock);
            }
            catch { }
        }

        public void DrawPoint(DataTable dt, int i, double m, double orgX, double orgY)
        {
            try
            {
                Ellipse ellipse = new Ellipse();
                ellipse.Fill = new SolidColorBrush(System.Windows.Media.Colors.White);
                ellipse.StrokeThickness = 1;
                ellipse.Stroke = new SolidColorBrush(System.Windows.Media.Colors.White); ;
                ellipse.Width = (double)4;
                ellipse.Height = (double)4;

                Canvas.SetLeft(ellipse, orgX + Convert.ToDouble(dt.Rows[i][3]) / m - 2);
                Canvas.SetTop(ellipse, orgY + Convert.ToDouble(dt.Rows[i][4]) / m - 2);
                ellipse.Name = "ellipse2";
                canvas.Children.Add(ellipse);
                TextBlock textBlock = new TextBlock();
                textBlock.Name = "textBlock1";
                textBlock.Foreground = System.Windows.Media.Brushes.Blue;
                textBlock.Text = (i + 1).ToString();
                Canvas.SetLeft(textBlock, orgX + Convert.ToDouble(dt.Rows[i][3]) / m - 2);
                Canvas.SetTop(textBlock, orgY + Convert.ToDouble(dt.Rows[i][4]) / m - 2);
                canvas.Children.Add(textBlock);
            }
            catch { }
        }

        public void DrawDottedLine(DataTable dt, int i, double m, double orgX, double orgY)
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
                    line0.X1 = orgX + Convert.ToDouble(dt.Rows[i][3]) / m;

                    line0.Y1 = orgY + Convert.ToDouble(dt.Rows[i][4]) / m;

                    if (Convert.ToInt32(dt.Rows[i - 1][11]) == 2)
                    {
                        line0.X2 = orgX + Convert.ToDouble(dt.Rows[i - 1][3]) / m;
                        line0.Y2 = orgY + Convert.ToDouble(dt.Rows[i - 1][4]) / m;
                    }
                    else
                    {
                        line0.X2 = orgX + Convert.ToDouble(dt.Rows[i - 1][7]) / m;
                        line0.Y2 = orgY + Convert.ToDouble(dt.Rows[i - 1][8]) / m;
                    }
                    line0.Name = "line";
                    canvas.Children.Add(line0);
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
                    line0.X1 = orgX + Convert.ToDouble(dt.Rows[i][3]) / m;

                    line0.Y1 = orgY + Convert.ToDouble(dt.Rows[i][4]) / m;

                    if (Convert.ToInt32(dt.Rows[i - 1][11]) == 2)
                    {
                        line0.X2 = orgX + Convert.ToDouble(dt.Rows[i - 1][3]) / m;
                        line0.Y2 = orgY + Convert.ToDouble(dt.Rows[i - 1][4]) / m;
                    }
                    else
                    {
                        line0.X2 = orgX + Convert.ToDouble(dt.Rows[i - 1][7]) / m;
                        line0.Y2 = orgY + Convert.ToDouble(dt.Rows[i - 1][8]) / m;
                    }
                    line0.Name = "line";
                    canvas.Children.Add(line0);

                    Line line01 = new Line();
                    Thickness thickness01 = new Thickness(0, 0, 0, 0);
                    line01.Margin = thickness01;
                    line01.Visibility = System.Windows.Visibility.Visible;
                    line01.StrokeThickness = 1;
                    line01.StrokeDashArray = new DoubleCollection() { 2, 3 };
                    line01.Stroke = System.Windows.Media.Brushes.Red;
                    if (Convert.ToInt32(dt.Rows[i][11]) == 2)
                    {
                        line01.X1 = orgX + Convert.ToDouble(dt.Rows[i][3]) / m;
                        line01.Y1 = orgY + Convert.ToDouble(dt.Rows[i][4]) / m;
                    }
                    else
                    {
                        line01.X1 = orgX + Convert.ToDouble(dt.Rows[i][7]) / m;
                        line01.Y1 = orgY + Convert.ToDouble(dt.Rows[i][8]) / m;
                    }

                    line01.X2 = orgX + Convert.ToDouble(dt.Rows[0][3]) / m;
                    line01.Y2 = orgY + Convert.ToDouble(dt.Rows[0][4]) / m;

                    line01.Name = "line";
                    canvas.Children.Add(line01);
                }
            }
            catch { }
        }

        public void DrawDottedLine36(DataTable dt, int i, double m, double orgX, double orgY)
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
                    line01.X1 = orgX - Convert.ToDouble(dt.Rows[i][7]) / m;

                    line01.Y1 = orgY + Convert.ToDouble(dt.Rows[i][8]) / m;

                    line01.X2 = orgX - Convert.ToDouble(dt.Rows[0][3]) / m;
                    line01.Y2 = orgY + Convert.ToDouble(dt.Rows[0][4]) / m;

                    line01.Name = "line";
                    canvas.Children.Add(line01);
                }
            }
            catch { }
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

        private void DeletePath()
        {
            if (global.CurrPlat.PlatName == 1 || global.CurrPlat.PlatName == 2)
            {
                try
                {
                    for (int i = 0; i < canvas.Children.Count; i++)
                    {
                        if (canvas.Children[i].GetType().Name == "Line")
                        {
                            var line = canvas.Children[i] as System.Windows.Shapes.Line;
                            if (line.Name == "line")
                            {
                                canvas.Children.RemoveAt(i);
                                i--;
                            }
                        }
                        else if (canvas.Children[i].GetType().Name == "Ellipse")
                        {
                            var ellipse = canvas.Children[i] as System.Windows.Shapes.Ellipse;

                            if (ellipse.Name == "ellipse2")
                            {
                                canvas.Children.RemoveAt(i);
                                i--;
                            }
                        }
                        else if (canvas.Children[i].GetType().Name == "Path")
                        {
                            var path = canvas.Children[i] as System.Windows.Shapes.Path;

                            if (path.Name == "path")
                            {
                                canvas.Children.RemoveAt(i);
                                i--;
                            }
                        }
                        else if (canvas.Children[i].GetType().Name == "TextBlock")
                        {
                            var textBlock = canvas.Children[i] as TextBlock;

                            if (textBlock.Name.Contains("textBlock1"))
                            {
                                canvas.Children.RemoveAt(i);
                                i--;
                            }
                        }
                        else if (canvas.Children[i].GetType().Name == "TextBlock")
                        {
                            var textBlock = canvas.Children[i] as TextBlock;

                            if (textBlock.Name.Contains("textBlock1"))
                            {
                                canvas.Children.RemoveAt(i);
                                i--;
                            }
                        }
                    }
                }
                catch
                { }
            }
        }

        int status6 = 1;
        /// <summary>
        /// 修正按钮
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
            if (!CheckPathData(global.CurrPlat.PlatName))
                return;
            if (status1 == 2)
                return;
            Btn_Program6.Focusable = false;
            if (status6 == 1)
            {
                status6 = 2;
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
                Btn_Program1.IsEnabled = false;
                Btn_Program2.IsEnabled = false;
                Btn_Program3.IsEnabled = false;
                Btn_Program4.IsEnabled = false;
                Btn_Program5.IsEnabled = false;
                Btn_Program7.IsEnabled = false;
                Cb_MarkGroupSelect.IsEnabled = false;
                //添加扫描、停止、离开，防止修正又点击扫描，出现扫面点位误触
                Bt_StartScan.IsEnabled = false;
                Bt_StopScan.IsEnabled = false;
                Bt_Exit.IsEnabled = false;
                global.leftParameter.BtSt = 6;
                global.rightParameter.BtSt = 6;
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
                Btn_Program1.IsEnabled = true;
                Btn_Program2.IsEnabled = true;
                Btn_Program3.IsEnabled = true;
                Btn_Program4.IsEnabled = true;
                Btn_Program5.IsEnabled = true;
                Btn_Program6.IsEnabled = true;
                Btn_Program7.IsEnabled = true;
                Bt_StartScan.IsEnabled = true;
                Bt_StopScan.IsEnabled = true;
                Bt_Exit.IsEnabled = true;
                Cb_MarkGroupSelect.IsEnabled = true;
            }
        }

        private void UpdatePathThreadFun()
        {
            int nAxis = 0;
            bool runstate = false;
            float curpos = 0;
            float curpos1 = 0;
            string msg = "";
            PathIndex = 0;
            //PointF curPointF0 = new PointF();
            //PointF curPointF1 = new PointF();
            PointF curPointF = new PointF();
            PointF pointF = new PointF();
            uRun = true;
            USTEP = 0;
            int[] axislist;
            float[] poslist;
            int err = 0;
            if (global.CurrPlat.PlatName == global.LPlat.PlatName)
            {
                global.leftParameter.BaseMarkPoint1[MSINDEX] = global.leftParameter.CurMarkPoint1;
                global.leftParameter.BaseMarkPoint2[MSINDEX] = global.leftParameter.CurMarkPoint2;

                global.CurMarkPoint1 = global.leftParameter.CurMarkPoint1;
                global.CurMarkPoint2 = global.leftParameter.CurMarkPoint2;
            }
            else if (global.CurrPlat.PlatName == global.RPlat.PlatName)
            {
                global.rightParameter.BaseMarkPoint1[MSINDEX] = global.rightParameter.CurMarkPoint1;
                global.rightParameter.BaseMarkPoint2[MSINDEX] = global.rightParameter.CurMarkPoint2;

                global.CurMarkPoint1 = global.rightParameter.CurMarkPoint1;
                global.CurMarkPoint2 = global.rightParameter.CurMarkPoint2;
            }
            while (uRun)
            {
                switch (USTEP)
                {
                    case 0:
                        global.CurrCut.MoveToCameraFocalDistance(true, false, ref err);
                        USTEP = 1;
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
                                if (PathIndex >= dt.Rows.Count)
                                {
                                    PathIndex = 0;
                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("当前为左档案路径最后一刀，请注意!"), MessageButton.Yes, MessageLevel.Error);
                                }

                                CutterType cutterModel = (CutterType)Convert.ToInt32(dt.Rows[PathIndex][13].ToString());
                                if (cutterModel == CutterType.Saw)
                                {
                                    int angle = Convert.ToInt32(dt.Rows[PathIndex][12].ToString());
                                    if (angle == 0)
                                    {
                                        SetCursor(true, false);
                                    }
                                    else
                                    {
                                        SetCursor(true, true);
                                    }
                                }
                                else
                                {
                                    SetCursor(false, false);
                                }

                                axislist = new int[2] { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                pointF = new PointF();
                                //pointF.X = Convert.ToSingle(dt.Rows[PathIndex][3].ToString());
                                //pointF.Y = Convert.ToSingle(dt.Rows[PathIndex][4].ToString());
                                //curPointF.X = global.leftParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                //curPointF.Y = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                
                                pointF.X = Convert.ToSingle(dt.Rows[PathIndex][3].ToString());
                                pointF.Y = Convert.ToSingle(dt.Rows[PathIndex][4].ToString());
                                curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.CurMarkPoint1, global.CurMarkPoint2);
                                poslist = new float[2] { curPointF.X, curPointF.Y };
                                MoErr = 0;
                                global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                if (MoErr != 0)
                                {
                                    msg = Common.Common.GetErrDescription(MoErr);
                                    USTEP = 100;
                                    break;
                                }
                                global.motion.WaitAxis(axislist, poslist, 0.01f, ref MoErr);
                                if (MoErr != 0)
                                {
                                    msg = Common.Common.GetErrDescription(MoErr);
                                    USTEP = 100;
                                    break;
                                }
                            }
                            else if (global.CurrPlat.PlatName == 2)
                            {
                                if (PathIndex >= dt.Rows.Count)
                                {
                                    PathIndex = 0;
                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("当前为右档案路径最后一刀，请注意!"), MessageButton.Yes, MessageLevel.Error);
                                }

                                CutterType cutterModel = (CutterType)Convert.ToInt32(dt.Rows[PathIndex][13].ToString());
                                if (cutterModel == CutterType.Saw)
                                {
                                    int angle = Convert.ToInt32(dt.Rows[PathIndex][12].ToString());
                                    if (angle == 0)
                                    {
                                        SetCursor(true, false);
                                    }
                                    else
                                    {
                                        SetCursor(true, true);
                                    }
                                }
                                else
                                {
                                    SetCursor(false, false);
                                }
                                axislist = new int[] { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                pointF = new PointF();
                                //pointF.X = Convert.ToSingle(dt.Rows[PathIndex][3].ToString());
                                //pointF.Y = Convert.ToSingle(dt.Rows[PathIndex][4].ToString());
                                //curPointF.X = global.rightParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                //curPointF.Y = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                //poslist = new float[] { curPointF.X, curPointF.Y };

                                pointF.X = Convert.ToSingle(dt.Rows[PathIndex][3].ToString());
                                pointF.Y = Convert.ToSingle(dt.Rows[PathIndex][4].ToString());
                                curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.CurMarkPoint1, global.CurMarkPoint2);
                                poslist = new float[] { curPointF.X, curPointF.Y };
                                
                                global.motion.InterpolationMove(2, axislist, poslist, true, ref MoErr);
                                if (MoErr != 0)
                                {
                                    msg = Common.Common.GetErrDescription(MoErr);
                                    USTEP = 100;
                                    break;
                                }
                                global.motion.WaitAxis(axislist, poslist, 0.01f, ref MoErr);
                                if (MoErr != 0)
                                {
                                    msg = Common.Common.GetErrDescription(MoErr);
                                    USTEP = 100;
                                    break;
                                }
                            }
                        }
                        catch(Exception ex)
                        {
                            MyLog.ErrLog(" ERR:" + ex);
                        }
                        Dispatcher.Invoke(new Action(() =>
                        {
                            RefreshDataGridPos(PathIndex, 3);
                        }));
                        USTEP = 4;
                        break;
                    case 3:

                        runstate = false;

                        break;
                    case 4:
                        float curpos0 = 0;

                        if (global.leftParameter.KeySt == 1)
                        {
                            global.leftParameter.KeySt = -1;
                            nAxis = global.CurrCut.AxisX;
                            global.motion.GetPosition(nAxis, ref curpos0, ref err);
                            dt.Rows[PathIndex][3] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                            nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            global.motion.GetPosition(nAxis, ref curpos0, ref err);
                            dt.Rows[PathIndex][4] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                            Dispatcher.Invoke(new Action(() =>
                            {
                               RefreshDataGridFun();
                                DeletePath1();
                                ZIndex = 0;
                                DrawPath1();

                                CutterType cutterModel = (CutterType)Convert.ToInt32(dt.Rows[PathIndex][13].ToString());
                                if (cutterModel == CutterType.Saw)
                                {
                                    int angle = Convert.ToInt32(dt.Rows[PathIndex][12].ToString());
                                    if (angle == 0)
                                    {
                                        SetCursor(true, false);
                                    }
                                    else
                                    {
                                        SetCursor(true, true);
                                    }
                                }
                                else
                                {
                                    SetCursor(false, false);
                                }
                            }));
                            USTEP = 5;
                        }
                        else if (global.rightParameter.KeySt == 1)
                        {
                            global.rightParameter.KeySt = -1;
                            nAxis = global.CurrCut.AxisX;
                            global.motion.GetPosition(nAxis, ref curpos0, ref err);
                            dt.Rows[PathIndex][3] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                            nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            global.motion.GetPosition(nAxis, ref curpos0, ref err);
                            dt.Rows[PathIndex][4] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                            Dispatcher.Invoke(new Action(() =>
                            {
                               RefreshDataGridFun();
                                DeletePath1();
                                ZIndex = 0;
                                DrawPath1();

                                CutterType cutterModel = (CutterType)Convert.ToInt32(dt.Rows[PathIndex][13].ToString());
                                if (cutterModel == CutterType.Saw)
                                {
                                    int angle = Convert.ToInt32(dt.Rows[PathIndex][12].ToString());
                                    if (angle == 0)
                                    {
                                        SetCursor(true, false);
                                    }
                                    else
                                    {
                                        SetCursor(true, true);
                                    }
                                }
                                else
                                {
                                    SetCursor(false, false);
                                }
                            }));
                            USTEP = 5;
                        }
                        break;
                    case 5:
                        try
                        {
                            if (global.CurrPlat.PlatName == 1)
                            {
                                switch (Convert.ToInt32(dt.Rows[PathIndex][11].ToString()))
                                {
                                    case 1:
                                    case 31:
                                    case 61:

                                        //if (PathIndex == dt.Rows.Count - 1)
                                        //{
                                        //    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("当前为左档案路径最后一刀，请注意!"), MessageButton.Yes, MessageLevel.Error);
                                        //}

                                        axislist = new int[] { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                        pointF = new PointF();
                                        //pointF.X = Convert.ToSingle(dt.Rows[PathIndex][7].ToString());
                                        //pointF.Y = Convert.ToSingle(dt.Rows[PathIndex][8].ToString());
                                        //curPointF.X = global.leftParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                        //curPointF.Y = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                        //poslist = new float[] { curPointF.X, curPointF.Y };

                                        pointF.X = Convert.ToSingle(dt.Rows[PathIndex][7].ToString());
                                        pointF.Y = Convert.ToSingle(dt.Rows[PathIndex][8].ToString());
                                        curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.CurMarkPoint1, global.CurMarkPoint2);
                                        poslist = new float[] { curPointF.X, curPointF.Y };

                                        global.motion.InterpolationMove(2, axislist, poslist, true, ref MoErr);
                                        if (MoErr != 0)
                                        {
                                            msg = Common.Common.GetErrDescription(MoErr);
                                            USTEP = 100;
                                            break;
                                        }
                                        global.motion.WaitAxis(axislist, poslist, 0.01f, ref MoErr);
                                        if (MoErr != 0)
                                        {
                                            msg = Common.Common.GetErrDescription(MoErr);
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
                                        axislist = new int[] { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };

                                        pointF = new PointF();
                                        //pointF.X = Convert.ToSingle(dt.Rows[PathIndex][5].ToString());
                                        //pointF.Y = Convert.ToSingle(dt.Rows[PathIndex][6].ToString());
                                        //curPointF.X = global.leftParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                        //curPointF.Y = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                        //poslist = new float[] { curPointF.X, curPointF.Y };

                                        pointF.X = Convert.ToSingle(dt.Rows[PathIndex][5].ToString());
                                        pointF.Y = Convert.ToSingle(dt.Rows[PathIndex][6].ToString());
                                        curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.CurMarkPoint1, global.CurMarkPoint2);
                                        poslist = new float[] { curPointF.X, curPointF.Y };
                                        global.motion.InterpolationMove(2, axislist, poslist, true, ref MoErr);
                                        if (MoErr != 0)
                                        {
                                            msg = Common.Common.GetErrDescription(MoErr);
                                            USTEP = 100;
                                            break;
                                        }
                                        global.motion.WaitAxis(axislist, poslist, 0.01f, ref MoErr);
                                        if (MoErr != 0)
                                        {
                                            msg = Common.Common.GetErrDescription(MoErr);
                                            USTEP = 100;
                                            break;
                                        }

                                        USTEP = 6;
                                        break;
                                }
                            }
                            else if (global.CurrPlat.PlatName == 2)
                            {
                                switch (Convert.ToInt32(dt.Rows[PathIndex][11].ToString()))
                                {
                                    case 1:
                                    case 31:
                                    case 61:

                                        axislist = new int[] { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                        pointF = new PointF();
                                        //pointF.X = Convert.ToSingle(dt.Rows[PathIndex][7].ToString());
                                        //pointF.Y = Convert.ToSingle(dt.Rows[PathIndex][8].ToString());
                                        //curPointF.X = global.rightParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                        //curPointF.Y = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                        //poslist = new float[] { curPointF.X, curPointF.Y };

                                        pointF.X = Convert.ToSingle(dt.Rows[PathIndex][7].ToString());
                                        pointF.Y = Convert.ToSingle(dt.Rows[PathIndex][8].ToString());
                                        curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.CurMarkPoint1, global.CurMarkPoint2);
                                        poslist = new float[] { curPointF.X, curPointF.Y };
                                        global.motion.InterpolationMove(2, axislist, poslist, true, ref MoErr);
                                        if (MoErr != 0)
                                        {
                                            msg = Common.Common.GetErrDescription(MoErr);
                                            USTEP = 100;
                                            break;
                                        }
                                        global.motion.WaitAxis(axislist, poslist, 0.01f, ref MoErr);
                                        if (MoErr != 0)
                                        {
                                            msg = Common.Common.GetErrDescription(MoErr);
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
                                        axislist = new int[] { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                        pointF = new PointF();
                                        //pointF.X = Convert.ToSingle(dt.Rows[PathIndex][5].ToString());
                                        //pointF.Y = Convert.ToSingle(dt.Rows[PathIndex][6].ToString());
                                        //curPointF.X = global.rightParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                        //curPointF.Y = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                        //poslist = new float[] { curPointF.X, curPointF.Y };

                                        pointF.X = Convert.ToSingle(dt.Rows[PathIndex][5].ToString());
                                        pointF.Y = Convert.ToSingle(dt.Rows[PathIndex][6].ToString());
                                        curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.CurMarkPoint1, global.CurMarkPoint2);
                                        poslist = new float[] { curPointF.X, curPointF.Y };

                                        global.motion.InterpolationMove(2, axislist, poslist, true, ref MoErr);
                                        if (MoErr != 0)
                                        {
                                            msg = Common.Common.GetErrDescription(MoErr);
                                            USTEP = 100;
                                            break;
                                        }
                                        global.motion.WaitAxis(axislist, poslist, 0.01f, ref MoErr);
                                        if (MoErr != 0)
                                        {
                                            msg = Common.Common.GetErrDescription(MoErr);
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

                        switch (Convert.ToInt32(dt.Rows[PathIndex][11].ToString()))
                        {
                            case 1:
                            case 31:
                            case 61:
                                Dispatcher.Invoke(new Action(() =>
                                {
                                    RefreshDataGridPos(PathIndex, 7);
                                }));
                                USTEP = 7;
                                break;
                            case 4:
                            case 5:
                                Dispatcher.Invoke(new Action(() =>
                                {
                                    RefreshDataGridPos(PathIndex, 5);
                                }));
                                USTEP = 7;
                                break;
                        }

                        break;
                    case 7:
                        curpos0 = 0;
                        curpos1 = 0;
                        if (global.leftParameter.KeySt == 1)
                        {
                            global.leftParameter.KeySt = -1;
                            switch (Convert.ToInt32(dt.Rows[PathIndex][11].ToString()))
                            {
                                case 1:
                                    nAxis = global.CurrCut.AxisX;
                                    global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                    nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                    global.motion.GetPosition(nAxis, ref curpos1, ref err);
                         

                                    pointF.X = curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X;
                                    pointF.Y = curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y;

                                    int angle = 0;
                                    CutterType cutterModel = (CutterType)Convert.ToInt32(dt.Rows[PathIndex][13].ToString());
                                    angle = Convert.ToInt32(dt.Rows[PathIndex][12].ToString());
                                    if (cutterModel == CutterType.Saw)
                                    {
                                        //判断坐标制作方向是否准确
                                        if (angle == 90)
                                        {
                                            //判断切割方向
                                            if (global.systemParameter.CuttingDirection)
                                            {
                                                float y = Convert.ToSingle(dt.Rows[PathIndex][4]);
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

                                            float x = Convert.ToSingle(dt.Rows[PathIndex][3]);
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
                                                float x = Convert.ToSingle(dt.Rows[PathIndex][3]);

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

                                            float Y = Convert.ToSingle(dt.Rows[PathIndex][4]);
                                            if (Math.Abs(Y - pointF.Y) > 2)
                                            {

                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点Y轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.Warn);
                                                this.Focusable = true;
                                                continue;
                                            }

                                        }
                                    }
 
                                    dt.Rows[PathIndex][7] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    dt.Rows[PathIndex][8] = (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");

                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                       RefreshDataGridFun();
                                        DeletePath1();
                                        ZIndex = 0;
                                        DrawPath1();
                                    }));
                                    PathIndex++;
                                    USTEP = 2;
                                    break;
                                case 31:
                                case 61:
                                    nAxis = global.CurrCut.AxisX;
                                    global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                    dt.Rows[PathIndex][7] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                    global.motion.GetPosition(nAxis, ref curpos1, ref err);
                                    dt.Rows[PathIndex][8] = (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");

                                    PathIndex++;
                                    dt.Rows[PathIndex][3] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    dt.Rows[PathIndex][4] = (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        RefreshDataGridFun();
                                        DeletePath1();
                                        ZIndex = 0;
                                        DrawPath1();
                                    }));
                                    USTEP = 8;
                                    break;
                                case 4:
                                case 5:
                                    nAxis = global.CurrCut.AxisX;
                                    global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                    dt.Rows[PathIndex][5] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                    global.motion.GetPosition(nAxis, ref curpos1, ref err);
                                    dt.Rows[PathIndex][6] = (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        RefreshDataGridFun();
                                        DeletePath1();
                                        ZIndex = 0;
                                        DrawPath1();
                                    }));
                                    USTEP = 8;
                                    break;
                            }
                        }
                        else if (global.rightParameter.KeySt == 1)
                        {
                            global.rightParameter.KeySt = -1;
                            switch (Convert.ToInt32(dt.Rows[PathIndex][11].ToString()))
                            {
                                case 1:
                                    nAxis = global.CurrCut.AxisX;
                                    global.motion.GetPosition(nAxis, ref curpos0, ref err);
                 
                                    nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                    global.motion.GetPosition(nAxis, ref curpos1, ref err);

                                    pointF.X = curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X;
                                    pointF.Y = curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y;

                                    int angle = 0;
                                    CutterType cutterModel = (CutterType)Convert.ToInt32(dt.Rows[PathIndex][13].ToString());
                                    angle = Convert.ToInt32(dt.Rows[PathIndex][12].ToString());
                                    if (cutterModel == CutterType.Saw)
                                    {
                                        //判断坐标制作方向是否准确
                                        if (angle == 90)
                                        {
                                            //判断切割方向
                                            if (global.systemParameter.CuttingDirection)
                                            {
                                                float y = Convert.ToSingle(dt.Rows[PathIndex][4]);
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

                                            float x = Convert.ToSingle(dt.Rows[PathIndex][3]);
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
                                                float x = Convert.ToSingle(dt.Rows[PathIndex][3]);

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

                                            float Y = Convert.ToSingle(dt.Rows[PathIndex][4]);
                                            if (Math.Abs(Y - pointF.Y) > 2)
                                            {

                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点Y轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.Warn);
                                                this.Focusable = true;
                                                continue;
                                            }
                                        }
                                    }

                                    dt.Rows[PathIndex][7] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    dt.Rows[PathIndex][8] = (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");

                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        RefreshDataGridFun();
                                        DeletePath1();
                                        ZIndex = 0;
                                        DrawPath1();
                                    }));
                                    PathIndex++;

                                    
                                    USTEP = 2;
                                    break;
                                case 31:
                                case 61:
                                    nAxis = global.CurrCut.AxisX;
                                    global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                    dt.Rows[PathIndex][7] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                    global.motion.GetPosition(nAxis, ref curpos1, ref err);
                                    dt.Rows[PathIndex][8] = (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");

                                    PathIndex++;
                                    dt.Rows[PathIndex][3] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    dt.Rows[PathIndex][4] = (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        RefreshDataGridFun();
                                        DeletePath1();
                                        ZIndex = 0;
                                        DrawPath1();
                                    }));
                                    USTEP = 8;
                                    break;
                                case 4:
                                case 5:
                                    nAxis = global.CurrCut.AxisX;
                                    global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                    dt.Rows[PathIndex][5] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                    global.motion.GetPosition(nAxis, ref curpos1, ref err);
                                    dt.Rows[PathIndex][6] = (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        RefreshDataGridFun();
                                        DeletePath1();
                                        ZIndex = 0;
                                        DrawPath1();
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
                                switch (Convert.ToInt32(dt.Rows[PathIndex][11].ToString()))
                                {
                                    case 32:
                                    case 62:
                                    case 4:
                                    case 5:
                                        //if (PathIndex == dt.Rows.Count - 1)
                                        //{
                                        //    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("当前为左档案路径最后一刀，请注意!"), MessageButton.Yes, MessageLevel.Error);
                                        //}
                                        axislist = new int[] { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                        pointF = new PointF();
                                        //pointF.X = Convert.ToSingle(dt.Rows[PathIndex][7].ToString());
                                        //pointF.Y = Convert.ToSingle(dt.Rows[PathIndex][8].ToString());
                                        //curPointF.X = global.leftParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                        //curPointF.Y = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;

                                        pointF.X = Convert.ToSingle(dt.Rows[PathIndex][7].ToString());
                                        pointF.Y = Convert.ToSingle(dt.Rows[PathIndex][8].ToString());
                                        curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.CurMarkPoint1, global.CurMarkPoint2);
                                        poslist = new float[] { curPointF.X, curPointF.Y };

                                        global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                        if (MoErr != 0)
                                        {
                                            msg = Common.Common.GetErrDescription(MoErr);
                                            USTEP = 100;
                                            break;
                                        }
                                        global.motion.WaitAxis(axislist, poslist, 0.01f, ref MoErr);
                                        if (MoErr != 0)
                                        {
                                            msg = Common.Common.GetErrDescription(MoErr);
                                            USTEP = 100;
                                            break;
                                        }
                                        //}
                                        //else
                                        //{
                                        //    //MessageBox.Show(System.Windows.Application.Current.Resources["CONTROLLER_CONNECT_FAIL"] as string, System.Windows.Application.Current.Resources["WARNING"] as string);
                                        //    msg = System.Windows.Application.Current.Resources["CONTROLLER_CONNECT_FAIL"] as string;
                                        //    USTEP = 100;
                                        //    break;
                                        //}
                                        USTEP = 9;
                                        break;
                                }
                            }
                            else if (global.CurrPlat.PlatName == 2)
                            {
                                switch (Convert.ToInt32(dt.Rows[PathIndex][11].ToString()))
                                {
                                    case 32:
                                    case 62:
                                    case 4:
                                    case 5:
                                        axislist = new int[] { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                        pointF = new PointF();
                                        //pointF.X = Convert.ToSingle(dt.Rows[PathIndex][7].ToString());
                                        //pointF.Y = Convert.ToSingle(dt.Rows[PathIndex][8].ToString());
                                        //curPointF.X = global.rightParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                        //curPointF.Y = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;

                                        pointF.X = Convert.ToSingle(dt.Rows[PathIndex][7].ToString());
                                        pointF.Y = Convert.ToSingle(dt.Rows[PathIndex][8].ToString());
                                        curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.CurMarkPoint1, global.CurMarkPoint2);
                                        poslist = new float[] { curPointF.X, curPointF.Y };

                                        global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                        if (MoErr != 0)
                                        {
                                            msg = Common.Common.GetErrDescription(MoErr);
                                            USTEP = 100;
                                            break;
                                        }
                                        global.motion.WaitAxis(axislist, poslist, 0.01f, ref MoErr);
                                        if (MoErr != 0)
                                        {
                                            msg = Common.Common.GetErrDescription(MoErr);
                                            USTEP = 100;
                                            break;
                                        }

                                        USTEP = 9;
                                        break;
                                }
                            }
                        }
                        catch { }
                        break;
                    case 9:

                        switch (Convert.ToInt32(dt.Rows[PathIndex][11].ToString()))
                        {
                            case 32:
                            case 62:
                            case 4:
                            case 5:
                                Dispatcher.Invoke(new Action(() =>
                                {
                                    //MainWindow.mainWindow.RefreshDataGridPos(global.CurrPlat.PlatName, PathIndex, 7);
                                    RefreshDataGridPos(PathIndex, 7);
                                }));
                                USTEP = 10;
                                break;
                        }

                        break;
                    case 10:
                        curpos0 = 0;
                        curpos1 = 0;
                        if (global.leftParameter.KeySt == 1)
                        {
                            global.leftParameter.KeySt = -1;
                            switch (Convert.ToInt32(dt.Rows[PathIndex][11].ToString()))
                            {
                                case 32:
                                case 4:
                                case 5:
                                    nAxis = global.CurrCut.AxisX;
                                    global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                    dt.Rows[PathIndex][7] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                    global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                    dt.Rows[PathIndex][8] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        RefreshDataGridFun();
                                        DeletePath1();
                                        ZIndex = 0;
                                        DrawPath1();
                                    }));
                                    PathIndex++;
                                    USTEP = 2;
                                    break;
                                case 62:
                                    nAxis = global.CurrCut.AxisX;
                                    global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                    dt.Rows[PathIndex][7] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                    global.motion.GetPosition(nAxis, ref curpos1, ref err);
                                    dt.Rows[PathIndex][8] = (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");

                                    PathIndex++;
                                    dt.Rows[PathIndex][3] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    dt.Rows[PathIndex][4] = (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                      RefreshDataGridFun();
                                        DeletePath1();
                                        ZIndex = 0;
                                        DrawPath1();
                                    }));
                                    USTEP = 11;
                                    break;
                            }
                        }
                        else if (global.rightParameter.KeySt == 1)
                        {
                            global.rightParameter.KeySt = -1;
                            switch (Convert.ToInt32(dt.Rows[PathIndex][11].ToString()))
                            {
                                case 32:
                                case 4:
                                case 5:
                                    nAxis = global.CurrCut.AxisX;
                                    global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                    dt.Rows[PathIndex][7] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                    global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                    dt.Rows[PathIndex][8] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                      RefreshDataGridFun();
                                        DeletePath1();
                                        ZIndex = 0;
                                        DrawPath1();
                                    }));
                                    PathIndex++;
                                    USTEP = 2;
                                    break;
                                case 62:
                                    nAxis = global.CurrCut.AxisX;
                                    global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                    dt.Rows[PathIndex][7] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                    global.motion.GetPosition(nAxis, ref curpos1, ref err);
                                    dt.Rows[PathIndex][8] = (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");

                                    PathIndex++;
                                    dt.Rows[PathIndex][3] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    dt.Rows[PathIndex][4] = (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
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
                                switch (Convert.ToInt32(dt.Rows[PathIndex][11].ToString()))
                                {
                                    case 63:
                                        //if (PathIndex == dt.Rows.Count - 1)
                                        //{
                                        //    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("当前为左档案路径最后一刀，请注意!"), MessageButton.Yes, MessageLevel.Error);
                                        //}
                                        axislist = new int[] { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                        pointF = new PointF();
                                        //pointF.X = Convert.ToSingle(dt.Rows[PathIndex][7].ToString());
                                        //pointF.Y = Convert.ToSingle(dt.Rows[PathIndex][8].ToString());
                                        //curPointF.X = global.leftParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                        //curPointF.Y = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;

                                        pointF.X = Convert.ToSingle(dt.Rows[PathIndex][7].ToString());
                                        pointF.Y = Convert.ToSingle(dt.Rows[PathIndex][8].ToString());
                                        curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.CurMarkPoint1, global.CurMarkPoint2);
                                        poslist = new float[] { curPointF.X, curPointF.Y };

                                        global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                        if (MoErr != 0)
                                        {
                                            msg = Common.Common.GetErrDescription(MoErr);
                                            USTEP = 100;
                                            break;
                                        }
                                        global.motion.WaitAxis(axislist, poslist, 0.01f, ref MoErr);
                                        if (MoErr != 0)
                                        {
                                            msg = Common.Common.GetErrDescription(MoErr);
                                            USTEP = 100;
                                            break;
                                        }

                                        USTEP = 12;
                                        break;
                                }
                            }
                            else if (global.CurrPlat.PlatName == 2)
                            {
                                switch (Convert.ToInt32(dt.Rows[PathIndex][11].ToString()))
                                {
                                    case 63:
                                        axislist = new int[] { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                        pointF = new PointF();
                                        //pointF.X = Convert.ToSingle(dt.Rows[PathIndex][7].ToString());
                                        //pointF.Y = Convert.ToSingle(dt.Rows[PathIndex][8].ToString());
                                        //curPointF.X = global.rightParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                        //curPointF.Y = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;

                                        pointF.X = Convert.ToSingle(dt.Rows[PathIndex][7].ToString());
                                        pointF.Y = Convert.ToSingle(dt.Rows[PathIndex][8].ToString());
                                        curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.CurMarkPoint1, global.CurMarkPoint2);
                                        poslist = new float[] { curPointF.X, curPointF.Y };
                                        global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                        if (MoErr != 0)
                                        {
                                            msg = Common.Common.GetErrDescription(MoErr);
                                            USTEP = 100;
                                            break;
                                        }
                                        global.motion.WaitAxis(axislist, poslist, 0.01f, ref MoErr);
                                        if (MoErr != 0)
                                        {
                                            msg = Common.Common.GetErrDescription(MoErr);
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
                        //runstate = 0;
                        //zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, 0, ref runstate);
                        //if (runstate != 0)
                        //{
                        //    float[] curpos2 = new float[2];
                        //     global.motion.GetPosition(global.motion.Handle, 0, ref curpos2[0]);
                        //    if (global.CurrPlat.PlatName == 1)
                        //    {
                        //         global.motion.GetPosition(global.motion.Handle, 1, ref curpos2[1]);
                        //        if (curpos2[0] > curPointF.X - 0.1 &&
                        //            curpos2[0] < curPointF.X + 0.1 &&
                        //            curpos2[1] > curPointF.Y - 0.1 &&
                        //            curpos2[1] < curPointF.Y + 0.1)
                        //        {
                        switch (Convert.ToInt32(dt.Rows[PathIndex][11].ToString()))
                        {
                            case 63:
                                Dispatcher.Invoke(new Action(() =>
                                {
                                    //MainWindow.mainWindow.RefreshDataGridPos(global.CurrPlat.PlatName, PathIndex, 7);
                                    RefreshDataGridPos(PathIndex, 7);
                                }));
                                USTEP = 13;
                                break;
                        }
                        //PathIndex++;
                        //Dispatcher.Invoke(new Action(() =>
                        //{
                        //    MainWindow.mainWindow.RefreshDataGridPos(global.CurrPlat.PlatName, PathIndex, 7);
                        //}));
                        //Thread.Sleep((int)(global.leftParameter.SimulatedStopTime * 1000));
                        //USTEP = 10;
                        //sRun = false;
                        //        }
                        //        else
                        //        {
                        //            msg = System.Windows.Application.Current.Resources["AXIS_MOVE_ERR"] as string;
                        //            USTEP = 100;
                        //        }
                        //    }
                        //    else if (global.CurrPlat.PlatName == 2)
                        //    {
                        //         global.motion.GetPosition(global.motion.Handle, 3, ref curpos2[1]);
                        //        if (curpos2[0] > curPointF.X - 0.1 &&
                        //            curpos2[0] < curPointF.X + 0.1 &&
                        //            curpos2[1] > curPointF.Y - 0.1 &&
                        //            curpos2[1] < curPointF.Y + 0.1)
                        //        {
                        //            switch (Convert.ToInt32(dt.Rows[PathIndex][11].ToString()))
                        //            {
                        //                case 63:
                        //                    Dispatcher.Invoke(new Action(() =>
                        //                    {
                        //                        //MainWindow.mainWindow.RefreshDataGridPos(global.CurrPlat.PlatName, PathIndex, 7);
                        //                        RefreshDataGridPos(PathIndex, 7);
                        //                    }));
                        //                    USTEP = 13;
                        //                    break;
                        //            }
                        //            //Dispatcher.Invoke(new Action(() =>
                        //            //{
                        //            //    MainWindow.mainWindow.RefreshDataGridPos(global.CurrPlat.PlatName, PathIndex, 7);
                        //            //}));
                        //            //PathIndex++;
                        //            //Thread.Sleep((int)(global.rightParameter.SimulatedStopTime * 1000));
                        //            //USTEP = 7;
                        //            //sRun = false;
                        //        }
                        //        else
                        //        {
                        //            msg = System.Windows.Application.Current.Resources["AXIS_MOVE_ERR"] as string;
                        //            USTEP = 100;
                        //        }
                        //    }
                        //}
                        break;
                    case 13:
                        curpos0 = 0;

                        if (global.leftParameter.KeySt == 1)
                        {
                            global.leftParameter.KeySt = -1;
                            switch (Convert.ToInt32(dt.Rows[PathIndex][11].ToString()))
                            {
                                case 63:
                                    nAxis = global.CurrCut.AxisX;
                                    global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                    dt.Rows[PathIndex][7] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                    global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                    dt.Rows[PathIndex][8] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        RefreshDataGridFun();
                                        DeletePath1();
                                        ZIndex = 0;
                                        DrawPath1();
                                    }));
                                    PathIndex++;
                                    USTEP = 2;
                                    break;
                            }
                        }
                        else if (global.rightParameter.KeySt == 1)
                        {
                            global.rightParameter.KeySt = -1;
                            switch (Convert.ToInt32(dt.Rows[PathIndex][11].ToString()))
                            {
                                case 63:
                                    nAxis = global.CurrCut.AxisX;
                                    global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                    dt.Rows[PathIndex][7] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                    global.motion.GetPosition(nAxis, ref curpos0, ref err);
                                    dt.Rows[PathIndex][8] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                      RefreshDataGridFun();
                                        DeletePath1();
                                        ZIndex = 0;
                                        DrawPath1();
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
                Thread.Sleep(30);
            }
        }

        int status7 = 1;
        private void Btn_Program7_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckPathData(global.CurrPlat.PlatName))
                return;
            if (status1 == 2)
                return;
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
                ShiftingPopup.VerticalOffset = -ShiftingPopupGrid.Height;
                ShiftingPopup.HorizontalOffset = (this.Width - canvas.Width - ShiftingPopupGrid.Width) / 2;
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
            }
        }

        private void Tb_ShiftingStart_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {

                if (Convert.ToInt32(Tb_ShiftingStart.Text) < 1 || Convert.ToInt32(Tb_ShiftingStart.Text) > dt.Rows.Count)
                {
                    Tb_ShiftingStart.Text = "1";
                }

            }
            catch { }
        }

        private void Tb_ShiftingEnd_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {

                if (Convert.ToInt32(Tb_ShiftingEnd.Text) < 1 || Convert.ToInt32(Tb_ShiftingEnd.Text) > dt.Rows.Count)
                {
                    if (dt.Rows.Count > 0)
                        Tb_ShiftingEnd.Text = dt.Rows.Count.ToString();
                }

            }
            catch { }
        }

        private void Btn_ShiftingOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_ShiftingStart.Text) > Convert.ToInt32(Tb_ShiftingEnd.Text))
                {
                    Tb_CopyInfo.Text = Lang.T("切割编号与切割区块无法对应，请确认！");
                    CopyInfoPopup.VerticalOffset = canvas.Height * 1 / 2;
                    CopyInfoPopup.HorizontalOffset = canvas.Width * 1.3 / 3;
                    CopyInfoPopup.IsOpen = true;
                    var timer1 = new System.Timers.Timer(2000);
                    timer1.AutoReset = false;
                    timer1.Elapsed += OnTimedEvent1;
                    timer1.Start();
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
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (Convert.ToInt32(dt.Rows[i][0]) >= Convert.ToInt32(Tb_ShiftingStart.Text) &&
                                Convert.ToInt32(dt.Rows[i][0]) <= Convert.ToInt32(Tb_ShiftingEnd.Text))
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
                                switch (Convert.ToInt32(dt.Rows[i][11].ToString()))
                                {
                                    case 1:
                                    case 31:
                                    case 61:
                                    case 32:
                                    case 62:
                                    case 63:
                                        dt.Rows[i][3] = (Convert.ToSingle(dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        dt.Rows[i][4] = (Convert.ToSingle(dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        dt.Rows[i][7] = (Convert.ToSingle(dt.Rows[i][7]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        dt.Rows[i][8] = (Convert.ToSingle(dt.Rows[i][8]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        break;
                                    case 2:
                                        dt.Rows[i][3] = (Convert.ToSingle(dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        dt.Rows[i][4] = (Convert.ToSingle(dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        break;
                                    case 4:
                                    case 5:
                                        dt.Rows[i][3] = (Convert.ToSingle(dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        dt.Rows[i][4] = (Convert.ToSingle(dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        dt.Rows[i][5] = (Convert.ToSingle(dt.Rows[i][5]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        dt.Rows[i][6] = (Convert.ToSingle(dt.Rows[i][6]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        dt.Rows[i][7] = (Convert.ToSingle(dt.Rows[i][7]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        dt.Rows[i][8] = (Convert.ToSingle(dt.Rows[i][8]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        break;
                                }
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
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
                                    dt.Rows[i][3] = (Convert.ToSingle(dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    dt.Rows[i][4] = (Convert.ToSingle(dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    dt.Rows[i][7] = (Convert.ToSingle(dt.Rows[i][7]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    dt.Rows[i][8] = (Convert.ToSingle(dt.Rows[i][8]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    break;
                                case 32:
                                case 62:
                                case 63:
                                    dt.Rows[i][3] = (Convert.ToSingle(dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    dt.Rows[i][4] = (Convert.ToSingle(dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    dt.Rows[i][7] = (Convert.ToSingle(dt.Rows[i][7]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    dt.Rows[i][8] = (Convert.ToSingle(dt.Rows[i][8]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    break;
                                case 2:
                                    dt.Rows[i][3] = (Convert.ToSingle(dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    dt.Rows[i][4] = (Convert.ToSingle(dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    break;
                                case 4:
                                case 5:
                                    dt.Rows[i][3] = (Convert.ToSingle(dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    dt.Rows[i][4] = (Convert.ToSingle(dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    dt.Rows[i][5] = (Convert.ToSingle(dt.Rows[i][5]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    dt.Rows[i][6] = (Convert.ToSingle(dt.Rows[i][6]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    dt.Rows[i][7] = (Convert.ToSingle(dt.Rows[i][7]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    dt.Rows[i][8] = Convert.ToSingle(dt.Rows[i][8]) - Convert.ToSingle(Tb_ShiftingY.Text);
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
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (Convert.ToInt32(dt.Rows[i][0]) >= Convert.ToInt32(Tb_ShiftingStart.Text) &&
                                Convert.ToInt32(dt.Rows[i][0]) <= Convert.ToInt32(Tb_ShiftingEnd.Text))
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
                                switch (Convert.ToInt32(dt.Rows[i][11].ToString()))
                                {
                                    case 1:
                                    case 31:
                                    case 61:
                                        dt.Rows[i][3] = (Convert.ToSingle(dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        dt.Rows[i][4] = (Convert.ToSingle(dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        dt.Rows[i][7] = (Convert.ToSingle(dt.Rows[i][7]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        dt.Rows[i][8] = (Convert.ToSingle(dt.Rows[i][8]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        break;
                                    case 32:
                                    case 62:
                                    case 63:
                                        dt.Rows[i][3] = (Convert.ToSingle(dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        dt.Rows[i][4] = (Convert.ToSingle(dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        dt.Rows[i][7] = (Convert.ToSingle(dt.Rows[i][7]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        dt.Rows[i][8] = (Convert.ToSingle(dt.Rows[i][8]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        break;
                                    case 2:
                                        dt.Rows[i][3] = (Convert.ToSingle(dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        dt.Rows[i][4] = (Convert.ToSingle(dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        break;
                                    case 4:
                                    case 5:
                                        dt.Rows[i][3] = (Convert.ToSingle(dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        dt.Rows[i][4] = (Convert.ToSingle(dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        dt.Rows[i][5] = (Convert.ToSingle(dt.Rows[i][5]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        dt.Rows[i][6] = (Convert.ToSingle(dt.Rows[i][6]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        dt.Rows[i][7] = (Convert.ToSingle(dt.Rows[i][7]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        dt.Rows[i][8] = (Convert.ToSingle(dt.Rows[i][8]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        break;
                                }
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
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
                            switch (Convert.ToInt32(dt.Rows[i][11].ToString()))
                            {
                                case 1:
                                case 31:
                                case 61:
                                    dt.Rows[i][3] = (Convert.ToSingle(dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    dt.Rows[i][4] = (Convert.ToSingle(dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    dt.Rows[i][7] = (Convert.ToSingle(dt.Rows[i][7]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    dt.Rows[i][8] = (Convert.ToSingle(dt.Rows[i][8]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    break;
                                case 32:
                                case 62:
                                case 63:
                                    dt.Rows[i][3] = (Convert.ToSingle(dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    dt.Rows[i][4] = (Convert.ToSingle(dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    dt.Rows[i][7] = (Convert.ToSingle(dt.Rows[i][7]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    dt.Rows[i][8] = (Convert.ToSingle(dt.Rows[i][8]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    break;
                                case 2:
                                    dt.Rows[i][3] = (Convert.ToSingle(dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    dt.Rows[i][4] = (Convert.ToSingle(dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    break;
                                case 4:
                                case 5:
                                    dt.Rows[i][3] = (Convert.ToSingle(dt.Rows[i][3]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    dt.Rows[i][4] = (Convert.ToSingle(dt.Rows[i][4]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    dt.Rows[i][5] = (Convert.ToSingle(dt.Rows[i][5]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    dt.Rows[i][6] = (Convert.ToSingle(dt.Rows[i][6]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    dt.Rows[i][7] = (Convert.ToSingle(dt.Rows[i][7]) + Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    dt.Rows[i][8] = (Convert.ToSingle(dt.Rows[i][8]) - Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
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
            DeletePath1();
            ZIndex = 0;
            DrawPath1();
            ShiftingPopup.IsOpen = false;
        }

        private void Btn_ShiftingCancel_Click(object sender, RoutedEventArgs e)
        {
            Btn_Program7_Click(null, null);
            ShiftingPopup.IsOpen = false;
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

            if (e.Key == Key.OemMinus && (((TextBox)sender).SelectionStart != 0 || ((TextBox)sender).Text.IndexOf("-") >= 0)) e.Handled = true;
            if (e.Key == Key.OemPeriod && ((TextBox)sender).Text.IndexOf(".") >= 0) e.Handled = true;
        }

        private void Cb_ShiftingAll_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_ShiftingStart.Text = "1";
                Tb_ShiftingStart.IsEnabled = false;
                if (global.CurrPlat.PlatName == 1)
                {
                    Tb_ShiftingEnd.Text = dt.Rows.Count.ToString();
                    Tb_ShiftingEnd.IsEnabled = false;
                }
                if (global.CurrPlat.PlatName == 2)
                {
                    Tb_ShiftingEnd.Text = dt.Rows.Count.ToString();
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
                    Tb_ShiftingEnd.Text = dt.Rows.Count.ToString();
                    Tb_ShiftingEnd.IsEnabled = true;
                }
                if (global.CurrPlat.PlatName == 2)
                {
                    Tb_ShiftingEnd.Text = dt.Rows.Count.ToString();
                    Tb_ShiftingEnd.IsEnabled = true;
                }
            }
            catch
            { }
        }

        public bool ShiftingAppointStatus;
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
                            global.leftParameter.sappointDt.Rows.Add(dt.Rows[i][0].ToString(), dt.Rows[i][1].ToString(), true, Convert.ToInt32(dt.Rows[i][11].ToString()));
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
                            global.rightParameter.sappointDt.Rows.Add(dt.Rows[i][0].ToString(), dt.Rows[i][1].ToString(), true, Convert.ToInt32(dt.Rows[i][11].ToString()));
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

        public static int ShiftingAppointPathStatus = 1;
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
        private void Rb_Path1_Checked(object sender, RoutedEventArgs e)
        {
            if (Rb_Path1.Focusable)
            {
                if (Rb_Path1.Focusable)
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
            //Cb_EdgeOffsetCheck.IsChecked = false;
            //Cb_AutoSearchCutPt.IsChecked = false;
        }

        private void Rb_Path2_Unchecked(object sender, RoutedEventArgs e)
        {
            Rb_Path2.Focusable = false;

        }

        private void Rb_Path3_Checked(object sender, RoutedEventArgs e)
        {
            Rb_Path3.Focusable = false;
            //Cb_EdgeOffsetCheck.IsChecked = false;
            //Cb_AutoSearchCutPt.IsChecked = false;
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
            //Cb_EdgeOffsetCheck.IsChecked = false;
            //Cb_AutoSearchCutPt.IsChecked = false;
        }

        private void Rb_Path4_Checked(object sender, RoutedEventArgs e)
        {
            Rb_Path4.Focusable = false;
            //Cb_EdgeOffsetCheck.IsChecked = false;
            //Cb_AutoSearchCutPt.IsChecked = false;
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
            //Cb_EdgeOffsetCheck.IsChecked = false;
            //Cb_AutoSearchCutPt.IsChecked = false;
        }

        private void Rb_Path5_Checked(object sender, RoutedEventArgs e)
        {
            Rb_Path5.Focusable = false;
            //Cb_EdgeOffsetCheck.IsChecked = false;
            //Cb_AutoSearchCutPt.IsChecked = false;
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
            //Cb_EdgeOffsetCheck.IsChecked = false;
            //Cb_AutoSearchCutPt.IsChecked = false;
        }

        private void Rb_Path6_Checked(object sender, RoutedEventArgs e)
        {
            Rb_Path6.Focusable = false;
            //Cb_EdgeOffsetCheck.IsChecked = false;
            //Cb_AutoSearchCutPt.IsChecked = false;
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
            //Cb_EdgeOffsetCheck.IsChecked = false;
            //Cb_AutoSearchCutPt.IsChecked = false;
        }


        //private void Rb_Path1_Checked(object sender, RoutedEventArgs e)
        //{

        //    Rb_Path1.Focusable = false;
        //}

        //private void Rb_Path1_Unchecked(object sender, RoutedEventArgs e)
        //{
        //    Rb_Path1.Focusable = false;
        //}

        //private void Rb_Path2_Checked(object sender, RoutedEventArgs e)
        //{

        //    Rb_Path2.Focusable = false;
        //}

        //private void Rb_Path2_Unchecked(object sender, RoutedEventArgs e)
        //{
        //    Rb_Path2.Focusable = false;
        //}

        //private void Rb_Path3_Checked(object sender, RoutedEventArgs e)
        //{
        //    Rb_Path3.Focusable = false;
        //}

        //private void Rb_Path3_Unchecked(object sender, RoutedEventArgs e)
        //{
        //    Rb_Path3.Focusable = false;
        //}

        //private void Rb_Path4_Checked(object sender, RoutedEventArgs e)
        //{
        //    Rb_Path4.Focusable = false;
        //}

        //private void Rb_Path4_Unchecked(object sender, RoutedEventArgs e)
        //{
        //    Rb_Path4.Focusable = false;
        //}

        //private void Rb_Path5_Checked(object sender, RoutedEventArgs e)
        //{
        //    Rb_Path5.Focusable = false;
        //}

        //private void Rb_Path5_Unchecked(object sender, RoutedEventArgs e)
        //{
        //    Rb_Path5.Focusable = false;
        //}

        //private void Rb_Path6_Checked(object sender, RoutedEventArgs e)
        //{
        //    Rb_Path6.Focusable = false;
        //}

        //private void Rb_Path6_Unchecked(object sender, RoutedEventArgs e)
        //{
        //    Rb_Path6.Focusable = false;
        //}

        private void RefreshDataGridFun()//刷新DataGrid表格
        {
            //this.DataGrid.ItemsSource = dt.DefaultView;

            //this.DataGrid.UpdateLayout();
            //this.DataGrid.Items.Refresh();

            this.Dispatcher.Invoke(new Action(() =>
            {
                this.DataGrid.CancelEdit();
                this.DataGrid.ItemsSource = dt.DefaultView;
                //LeftDataGrid.UpdateLayout();
                //LeftDataGrid.Items.Refresh();
            }));
            //}
            //if (global.CurrPlat.PlatName == 2)
            //{
            if (global.RPlat != null)
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    this.DataGrid.CancelEdit();
                    this.DataGrid.ItemsSource = dt.DefaultView;
                    //RightDataGrid.UpdateLayout();
                    //RightDataGrid.Items.Refresh();
                }));
            }
        }


        //public Bitmap Hobject2Bitmap24(HObject hObject)
        //{
        //    try
        //    {
        //        HTuple width0 = new HTuple();
        //        HTuple height0 = new HTuple();
        //        HTuple Pointer = new HTuple();
        //        HTuple type = new HTuple();
        //        HTuple width = new HTuple();
        //        HTuple height = new HTuple();
        //        HObject InterImage = new HObject();
        //        HOperatorSet.GetImageSize(hObject, out width0, out height0);
        //        HOperatorSet.GetImageSize(hObject, out width0, out height0);
        //        //创建交错格式图像
        //        HOperatorSet.InterleaveChannels(hObject, out InterImage, "rgb", 4 * width0, 0);
        //        //获取交错格式图像指针
        //        HOperatorSet.GetImagePointer1(InterImage, out Pointer, out type, out width, out height);
        //        IntPtr ptr = Pointer;
        //        //构建新Bitmap图像
        //        Bitmap bitmap = new Bitmap(width / 4, height, width, System.Drawing.Imaging.PixelFormat.Format24bppRgb, ptr);
        //        hObject.Dispose();

        //        return bitmap;
        //    }
        //    catch(Exception ex)
        //    {
        //        //Common.Common.WriteMessage(false, ThisFile, "Hobject2Bitmap24", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Application.Current.Resources["ID_ARROW"] as string + dt.Rows[i][0].ToString() + Application.Current.Resources["CUT_INCOMPLETE"] as string);
        //        return null;

        //    }
        //}

        // halcon rgb变量转C# bitmap变量        
        public static Bitmap Hobject2Bitmap3(HObject ho)
        {
            Bitmap bimp = null;

            //HTuple hred, hgreen, hblue, type, width, height;
            //HOperatorSet.GetImagePointer3(ho, out hred, out hgreen, out hblue, out type, out width, out height);
            //bimp = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
            //System.Drawing.Rectangle rect = new System.Drawing.Rectangle(0, 0, width, height);
            //BitmapData bitmapData = bimp.LockBits(rect, ImageLockMode.ReadWrite, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
            //unsafe
            //{
            //    byte* bptr = (byte*)bitmapData.Scan0;
            //    byte* r = ((byte*)hred.I);
            //    byte* g = ((byte*)hgreen.I);
            //    byte* b = ((byte*)hblue.I);
            //    for (int i = 0; i < width * height; i++)
            //    {
            //        bptr[i * 4] = (b)[i];
            //        bptr[i * 4 + 1] = (g)[i];
            //        bptr[i * 4 + 2] = (r)[i];
            //        // bptr[i * 4 + 3] = 255;
            //    }
            //}
            //bimp.UnlockBits(bitmapData);
            return bimp;
        }

        public void TileImagesOffset(HObject ho_imgs, HObject ho_Image, int ix, int iy, int nx, int ny, int ns, out HObject ho_TiledImage)
        {
            ho_TiledImage = null;
            HObject ho_TiledImage0;
            //HObject ho_imgs;
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_TiledImage0);
            HOperatorSet.GenEmptyObj(out ho_TiledImage);
            //HOperatorSet.GenEmptyObj(out ho_imgs);
            HObject ExpTmpOutVar_0;
            //HOperatorSet.ReadImage(out ho_imgs, "D:\\Scan1.bmp");

            HOperatorSet.ConcatObj(ho_imgs, ho_Image, out ExpTmpOutVar_0);
            ho_imgs.Dispose();
            ho_imgs = ExpTmpOutVar_0;
            ho_TiledImage0.Dispose();
            int tileW = Math.Max(1, (int)Math.Round((double)global.CameraView_Width / Math.Max(1, ns)));
            int tileH = Math.Max(1, (int)Math.Round((double)global.CameraView_Height / Math.Max(1, ns)));
            HOperatorSet.TileImagesOffset(ho_imgs, out ho_TiledImage0,
                (new HTuple(0)).TupleConcat(iy * tileH),
                (new HTuple(0)).TupleConcat(ix * tileW),
                (new HTuple(-1)).TupleConcat(-1), (new HTuple(-1)).TupleConcat(-1),
                (new HTuple(-1)).TupleConcat(-1), (new HTuple(-1)).TupleConcat(-1),
                nx * tileW, ny * tileH);
            //HOperatorSet.TileImages(ho_imgs,out ho_TiledImage0, nx, "horizontal");
            ho_imgs.Dispose();
            HOperatorSet.GenEmptyObj(out ho_imgs);
            {
                HObject ExpTmpOutVar_1;
                HOperatorSet.ConcatObj(ho_imgs, ho_TiledImage0, out ExpTmpOutVar_1);
                ho_TiledImage0.Dispose();
                ho_imgs.Dispose();
                ho_imgs = ExpTmpOutVar_1.Clone();
                //HOperatorSet.CropDomain(ho_TiledImage0, out ho_TiledImage);
                //HOperatorSet.CopyImage(ho_TiledImage0, out ho_TiledImage);
                ho_TiledImage.Dispose();
                ho_TiledImage = ho_imgs.Clone();
                ho_imgs.Dispose();
                ho_Image.Dispose();
                ExpTmpOutVar_1.Dispose();
            }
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


        private bool scanPosMoving = false;   // canvas1 取点移动是否进行中，防重入

        /// <summary>
        /// canvas1 鼠标按下：UI 线程只做判断和快照，运动交给后台线程
        /// XAML 的 MouseDown="canvas1_MouseDown" 不用改，async void 仍是合法处理器签名
        /// </summary>
        private async void canvas1_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton != MouseButton.Left || e.ClickCount != 1) return;
            await UIElement1_DoubleClickAsync(sender, e);
        }

        private async Task UIElement1_DoubleClickAsync(object sender, MouseButtonEventArgs e)
        {
            if (scanPosMoving) return;          // 上一次取点还没结束，直接丢弃本次
            if (img1.Source == null) return;

            System.Windows.Point MousePos = e.GetPosition(canvas1);
            double imgW = img1.Width;
            double imgH = img1.Height;
            if (MousePos.X > imgW || MousePos.Y > imgH) return;

            int platName = global.CurrPlat.PlatName;
            if (platName != 1 && platName != 2) return;

            //---------------- 2) 参数快照，纯计算 ----------------
            int cutAxisX = global.CurrCut.AxisX;
            int platAxis = global.CurrPlat.DevParameter.AxisIndex;
            bool isDoubleCutter = (global.systemParameter.spindlesType == SpindlesType.DoubleCutter);

            LRParam p = (platName == 1) ? global.leftParameter : global.rightParameter;
            if (imgW <= 0 || imgH <= 0 || p.nx <= 0 || p.ny <= 0) return;
            float startScanX = p.StartScanPoint.X;
            float startScanY = p.StartScanPoint.Y;
            float resX = ResolutionX, resY = ResolutionY;
            float camW = global.CameraView_Width, camH = global.CameraView_Height;

            float dstX = (float)(MousePos.X / imgW) * p.nx * camW * resX;
            float dstY = (float)(MousePos.Y / imgH) * p.ny * camH * resY;

            float dstActX = (platName == 2 && isDoubleCutter) ? startScanX - dstX : startScanX + dstX;
            float dstActY = startScanY + dstY;

            MarkRun = true;                  
            scanPosMoving = true;
            try
            {
                //---------------- 3) 运动部分：离开 UI 线程 ----------------
                await Task.Run(() =>
                {
                    int err = 0;
                    int[] axislist = { cutAxisX, platAxis };
                    float[] poslist = { dstActX, dstActY };

                    bool ret = global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
                    if (!ret || err != 0)
                    {
                        MarkRun = false;
                        ShowScanMoveErr(err);
                        return;
                    }

                    ret = global.motion.WaitAxis(axislist, poslist, 0.01f, ref err);
                    if (!ret || err != 0)
                    {
                        MarkRun = false;
                        ShowScanMoveErr(err);
                        return;
                    }
                });
            }
            finally
            {
                scanPosMoving = false;
            }
        }

        /// <summary>
        /// 错误提示统一回 UI 线程弹，避免在工作线程起模态窗
        /// </summary>
        private void ShowScanMoveErr(int err)
        {
            string text = Common.Common.GetErrDescription(err);
            if (string.IsNullOrEmpty(text)) text = Lang.T("移动到目标位置失败!");
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                Seprays.Core.Control.MessageWindow.ShowDialog(text, MessageButton.Yes, MessageLevel.Warn);
            }));
        }

        private void DrawPath1()
        {
            if (global.CurrPlat.PlatName == 1)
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
                    double lineW = global.leftParameter.CutterDiameter * img1Width * global.leftParameter.ns / (ResolutionX * global.leftParameter.ns * global.leftParameter.nx * global.CameraView_Width);
                    double lineH = global.leftParameter.CutterDiameter * img1Height * global.leftParameter.ns / (ResolutionY * global.leftParameter.ns * global.leftParameter.ny * global.CameraView_Height);
                    double lineT = (lineW + lineH) / 2;

                    float mark1x = global.leftParameter.BaseMarkPoint1[MSINDEX].X - global.leftParameter.StartScanPoint.X;
                    float mark1y = global.leftParameter.BaseMarkPoint1[MSINDEX].Y - global.leftParameter.StartScanPoint.Y;
                    double mark1px = mark1x * img1Width * global.leftParameter.ns / (ResolutionX * global.leftParameter.ns * global.leftParameter.nx * global.CameraView_Width);
                    double mark1py = mark1y * img1Height * global.leftParameter.ns / (ResolutionY * global.leftParameter.ns * global.leftParameter.ny * global.CameraView_Height);

                    this.Dispatcher.Invoke(new Action(() =>
                    {
                        DrawMark1(mark1px, mark1py, lineT);
                    }));
                    float mark2x = global.leftParameter.BaseMarkPoint2[MSINDEX].X - global.leftParameter.StartScanPoint.X;
                    float mark2y = global.leftParameter.BaseMarkPoint2[MSINDEX].Y - global.leftParameter.StartScanPoint.Y;
                    double mark2px = mark2x * img1Width * global.leftParameter.ns / (ResolutionX * global.leftParameter.ns * global.leftParameter.nx * global.CameraView_Width);
                    double mark2py = mark2y * img1Height * global.leftParameter.ns / (ResolutionY * global.leftParameter.ns * global.leftParameter.ny * global.CameraView_Height);
                    this.Dispatcher.Invoke(new Action(() =>
                    {
                        DrawMark1(mark2px, mark2py, lineT);
                    }));


                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        double X1, Y1, X2, Y2, X3, Y3;
                        float bx1, by1, bx2, by2, bx3, by3;
                        switch (Convert.ToInt32(dt.Rows[i][11]))
                        {
                            case 1:
                                bx1 = global.leftParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][3]) - global.leftParameter.StartScanPoint.X;
                                by1 = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][4]) - global.leftParameter.StartScanPoint.Y;
                                X1 = bx1 * img1Width * global.leftParameter.ns / (ResolutionX * global.leftParameter.ns * global.leftParameter.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * global.leftParameter.ns / (ResolutionY * global.leftParameter.ns * global.leftParameter.ny * global.CameraView_Height);
                                bx2 = global.leftParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][7]) - global.leftParameter.StartScanPoint.X;
                                by2 = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][8]) - global.leftParameter.StartScanPoint.Y;
                                X2 = bx2 * img1Width * global.leftParameter.ns / (ResolutionX * global.leftParameter.ns * global.leftParameter.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * global.leftParameter.ns / (ResolutionY * global.leftParameter.ns * global.leftParameter.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine1(X1, Y1, X2, Y2, lineT, i.ToString() + "S" + (1).ToString(), i);
                                }));
                                break;
                            case 2:
                                bx1 = global.leftParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][3]) - global.leftParameter.StartScanPoint.X;
                                by1 = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][4]) - global.leftParameter.StartScanPoint.Y;
                                X1 = bx1 * img1Width * global.leftParameter.ns / (ResolutionX * global.leftParameter.ns * global.leftParameter.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * global.leftParameter.ns / (ResolutionY * global.leftParameter.ns * global.leftParameter.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawPoint1(X1, Y1, lineT, i.ToString() + "S" + (2).ToString(), i);
                                }));
                                break;
                            case 31:
                                bx1 = global.leftParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][3]) - global.leftParameter.StartScanPoint.X;
                                by1 = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][4]) - global.leftParameter.StartScanPoint.Y;
                                X1 = bx1 * img1Width * global.leftParameter.ns / (ResolutionX * global.leftParameter.ns * global.leftParameter.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * global.leftParameter.ns / (ResolutionY * global.leftParameter.ns * global.leftParameter.ny * global.CameraView_Height);
                                bx2 = global.leftParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][7]) - global.leftParameter.StartScanPoint.X;
                                by2 = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][8]) - global.leftParameter.StartScanPoint.Y;
                                X2 = bx2 * img1Width * global.leftParameter.ns / (ResolutionX * global.leftParameter.ns * global.leftParameter.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * global.leftParameter.ns / (ResolutionY * global.leftParameter.ns * global.leftParameter.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine1(X1, Y1, X2, Y2, lineT, i.ToString() + "S" + (31).ToString(), i);
                                }));
                                break;
                            case 32:
                                bx1 = global.leftParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][3]) - global.leftParameter.StartScanPoint.X;
                                by1 = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][4]) - global.leftParameter.StartScanPoint.Y;
                                X1 = bx1 * img1Width * global.leftParameter.ns / (ResolutionX * global.leftParameter.ns * global.leftParameter.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * global.leftParameter.ns / (ResolutionY * global.leftParameter.ns * global.leftParameter.ny * global.CameraView_Height);
                                bx2 = global.leftParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][7]) - global.leftParameter.StartScanPoint.X;
                                by2 = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][8]) - global.leftParameter.StartScanPoint.Y;
                                X2 = bx2 * img1Width * global.leftParameter.ns / (ResolutionX * global.leftParameter.ns * global.leftParameter.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * global.leftParameter.ns / (ResolutionY * global.leftParameter.ns * global.leftParameter.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine1(X1, Y1, X2, Y2, lineT, i.ToString() + "S" + (32).ToString(), i);
                                }));
                                break;
                            case 61:
                                bx1 = global.leftParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][3]) - global.leftParameter.StartScanPoint.X;
                                by1 = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][4]) - global.leftParameter.StartScanPoint.Y;
                                X1 = bx1 * img1Width * global.leftParameter.ns / (ResolutionX * global.leftParameter.ns * global.leftParameter.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * global.leftParameter.ns / (ResolutionY * global.leftParameter.ns * global.leftParameter.ny * global.CameraView_Height);
                                bx2 = global.leftParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][7]) - global.leftParameter.StartScanPoint.X;
                                by2 = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][8]) - global.leftParameter.StartScanPoint.Y;
                                X2 = bx2 * img1Width * global.leftParameter.ns / (ResolutionX * global.leftParameter.ns * global.leftParameter.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * global.leftParameter.ns / (ResolutionY * global.leftParameter.ns * global.leftParameter.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine1(X1, Y1, X2, Y2, lineT, i.ToString() + "S" + (61).ToString(), i);
                                }));
                                break;
                            case 62:
                                bx1 = global.leftParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][3]) - global.leftParameter.StartScanPoint.X;
                                by1 = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][4]) - global.leftParameter.StartScanPoint.Y;
                                X1 = bx1 * img1Width * global.leftParameter.ns / (ResolutionX * global.leftParameter.ns * global.leftParameter.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * global.leftParameter.ns / (ResolutionY * global.leftParameter.ns * global.leftParameter.ny * global.CameraView_Height);
                                bx2 = global.leftParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][7]) - global.leftParameter.StartScanPoint.X;
                                by2 = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][8]) - global.leftParameter.StartScanPoint.Y;
                                X2 = bx2 * img1Width * global.leftParameter.ns / (ResolutionX * global.leftParameter.ns * global.leftParameter.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * global.leftParameter.ns / (ResolutionY * global.leftParameter.ns * global.leftParameter.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine1(X1, Y1, X2, Y2, lineT, i.ToString() + "S" + (62).ToString(), i);
                                }));
                                break;
                            case 63:
                                bx1 = global.leftParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][3]) - global.leftParameter.StartScanPoint.X;
                                by1 = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][4]) - global.leftParameter.StartScanPoint.Y;
                                X1 = bx1 * img1Width * global.leftParameter.ns / (ResolutionX * global.leftParameter.ns * global.leftParameter.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * global.leftParameter.ns / (ResolutionY * global.leftParameter.ns * global.leftParameter.ny * global.CameraView_Height);
                                bx2 = global.leftParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][7]) - global.leftParameter.StartScanPoint.X;
                                by2 = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][8]) - global.leftParameter.StartScanPoint.Y;
                                X2 = bx2 * img1Width * global.leftParameter.ns / (ResolutionX * global.leftParameter.ns * global.leftParameter.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * global.leftParameter.ns / (ResolutionY * global.leftParameter.ns * global.leftParameter.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine1(X1, Y1, X2, Y2, lineT, i.ToString() + "S" + (63).ToString(), i);
                                }));
                                break;
                            case 5:
                                bx1 = global.leftParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][3]) - global.leftParameter.StartScanPoint.X;
                                by1 = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][4]) - global.leftParameter.StartScanPoint.Y;
                                X1 = bx1 * img1Width * global.leftParameter.ns / (ResolutionX * global.leftParameter.ns * global.leftParameter.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * global.leftParameter.ns / (ResolutionY * global.leftParameter.ns * global.leftParameter.ny * global.CameraView_Height);
                                bx2 = global.leftParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][5]) - global.leftParameter.StartScanPoint.X;
                                by2 = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][6]) - global.leftParameter.StartScanPoint.Y;
                                X2 = bx2 * img1Width * global.leftParameter.ns / (ResolutionX * global.leftParameter.ns * global.leftParameter.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * global.leftParameter.ns / (ResolutionY * global.leftParameter.ns * global.leftParameter.ny * global.CameraView_Height);
                                bx3 = global.leftParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][7]) - global.leftParameter.StartScanPoint.X;
                                by3 = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][8]) - global.leftParameter.StartScanPoint.Y;
                                X3 = bx3 * img1Width * global.leftParameter.ns / (ResolutionX * global.leftParameter.ns * global.leftParameter.nx * global.CameraView_Width);
                                Y3 = by3 * img1Height * global.leftParameter.ns / (ResolutionY * global.leftParameter.ns * global.leftParameter.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawCircel1(X1, Y1, X2, Y2, X3, Y3, lineT, i.ToString() + "S" + (5).ToString(), i);
                                }));
                                break;
                            case 4:
                                bx1 = global.leftParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][3]) - global.leftParameter.StartScanPoint.X;
                                by1 = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][4]) - global.leftParameter.StartScanPoint.Y;
                                X1 = bx1 * img1Width * global.leftParameter.ns / (ResolutionX * global.leftParameter.ns * global.leftParameter.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * global.leftParameter.ns / (ResolutionY * global.leftParameter.ns * global.leftParameter.ny * global.CameraView_Height);
                                bx2 = global.leftParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][5]) - global.leftParameter.StartScanPoint.X;
                                by2 = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][6]) - global.leftParameter.StartScanPoint.Y;
                                X2 = bx2 * img1Width * global.leftParameter.ns / (ResolutionX * global.leftParameter.ns * global.leftParameter.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * global.leftParameter.ns / (ResolutionY * global.leftParameter.ns * global.leftParameter.ny * global.CameraView_Height);
                                bx3 = global.leftParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][7]) - global.leftParameter.StartScanPoint.X;
                                by3 = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][8]) - global.leftParameter.StartScanPoint.Y;
                                X3 = bx3 * img1Width * global.leftParameter.ns / (ResolutionX * global.leftParameter.ns * global.leftParameter.nx * global.CameraView_Width);
                                Y3 = by3 * img1Height * global.leftParameter.ns / (ResolutionY * global.leftParameter.ns * global.leftParameter.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawArc1(X1, Y1, X2, Y2, X3, Y3, lineT, i.ToString() + "S" + (4).ToString(), i);
                                }));
                                break;

                        }
                    }
                }
                catch
                { }
            }
            else if (global.CurrPlat.PlatName == 2)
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
                    double lineW = global.rightParameter.CutterDiameter * img1Width * global.rightParameter.ns / (ResolutionX * global.rightParameter.ns * global.rightParameter.nx * global.CameraView_Width);
                    double lineH = global.rightParameter.CutterDiameter * img1Height * global.rightParameter.ns / (ResolutionY * global.rightParameter.ns * global.rightParameter.ny * global.CameraView_Height);
                    double lineT = (lineW + lineH) / 2;

                    float mark1x = global.rightParameter.BaseMarkPoint1[MSINDEX].X - global.rightParameter.StartScanPoint.X;
                    float mark1y = global.rightParameter.BaseMarkPoint1[MSINDEX].Y - global.rightParameter.StartScanPoint.Y;
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        mark1x = global.rightParameter.StartScanPoint.X - global.rightParameter.BaseMarkPoint1[MSINDEX].X;
                    }
                    double mark1px = mark1x * img1Width * global.rightParameter.ns / (ResolutionX * global.rightParameter.ns * global.rightParameter.nx * global.CameraView_Width);
                    double mark1py = mark1y * img1Height * global.rightParameter.ns / (ResolutionY * global.rightParameter.ns * global.rightParameter.ny * global.CameraView_Height);

                    this.Dispatcher.Invoke(new Action(() =>
                    {
                        DrawMark1(mark1px, mark1py, lineT);
                    }));
                    float mark2x = global.rightParameter.BaseMarkPoint2[MSINDEX].X - global.rightParameter.StartScanPoint.X;
                    float mark2y = global.rightParameter.BaseMarkPoint2[MSINDEX].Y - global.rightParameter.StartScanPoint.Y;
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        mark2x = global.rightParameter.StartScanPoint.X - global.rightParameter.BaseMarkPoint2[MSINDEX].X;
                    }
                    double mark2px = mark2x * img1Width * global.rightParameter.ns / (ResolutionX * global.rightParameter.ns * global.rightParameter.nx * global.CameraView_Width);
                    double mark2py = mark2y * img1Height * global.rightParameter.ns / (ResolutionY * global.rightParameter.ns * global.rightParameter.ny * global.CameraView_Height);

                    this.Dispatcher.Invoke(new Action(() =>
                    {
                        DrawMark1(mark2px, mark2py, lineT);
                    }));

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        double X1, Y1, X2, Y2, X3, Y3;
                        float bx1, by1, bx2, by2, bx3, by3;
                        switch (Convert.ToInt32(dt.Rows[i][11]))
                        {
                            case 1:
                                bx1 = global.rightParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][3]) - global.rightParameter.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx1 = global.rightParameter.StartScanPoint.X - global.rightParameter.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(dt.Rows[i][3]);
                                }
                                by1 = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][4]) - global.rightParameter.StartScanPoint.Y;
                                X1 = bx1 * img1Width * global.rightParameter.ns / (ResolutionX * global.rightParameter.ns * global.rightParameter.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * global.rightParameter.ns / (ResolutionY * global.rightParameter.ns * global.rightParameter.ny * global.CameraView_Height);
                                bx2 = global.rightParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][7]) - global.rightParameter.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx2 = global.rightParameter.StartScanPoint.X - global.rightParameter.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(dt.Rows[i][7]);
                                }
                                by2 = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][8]) - global.rightParameter.StartScanPoint.Y;
                                X2 = bx2 * img1Width * global.rightParameter.ns / (ResolutionX * global.rightParameter.ns * global.rightParameter.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * global.rightParameter.ns / (ResolutionY * global.rightParameter.ns * global.rightParameter.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine1(X1, Y1, X2, Y2, lineT, i.ToString() + "S" + (1).ToString(), i);
                                }));
                                break;
                            case 2:
                                bx1 = global.rightParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][3]) - global.rightParameter.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx1 = global.rightParameter.StartScanPoint.X - global.rightParameter.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(dt.Rows[i][3]);
                                }
                                by1 = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][4]) - global.rightParameter.StartScanPoint.Y;
                                X1 = bx1 * img1Width * global.rightParameter.ns / (ResolutionX * global.rightParameter.ns * global.rightParameter.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * global.rightParameter.ns / (ResolutionY * global.rightParameter.ns * global.rightParameter.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawPoint1(X1, Y1, lineT, i.ToString() + "S" + (2).ToString(), i);
                                }));
                                break;
                            case 31:
                                bx1 = global.rightParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][3]) - global.rightParameter.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx1 = -global.rightParameter.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(dt.Rows[i][3]) + global.rightParameter.StartScanPoint.X;
                                }
                                by1 = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][4]) - global.rightParameter.StartScanPoint.Y;
                                X1 = bx1 * img1Width * global.rightParameter.ns / (ResolutionX * global.rightParameter.ns * global.rightParameter.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * global.rightParameter.ns / (ResolutionY * global.rightParameter.ns * global.rightParameter.ny * global.CameraView_Height);
                                bx2 = global.rightParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][7]) - global.rightParameter.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx2 = -global.rightParameter.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(dt.Rows[i][7]) + global.rightParameter.StartScanPoint.X;
                                }
                                by2 = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][8]) - global.rightParameter.StartScanPoint.Y;
                                X2 = bx2 * img1Width * global.rightParameter.ns / (ResolutionX * global.rightParameter.ns * global.rightParameter.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * global.rightParameter.ns / (ResolutionY * global.rightParameter.ns * global.rightParameter.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine1(X1, Y1, X2, Y2, lineT, i.ToString() + "S" + (31).ToString(), i);
                                }));
                                break;
                            case 32:
                                bx1 = global.rightParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][3]) - global.rightParameter.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx1 = -global.rightParameter.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(dt.Rows[i][3]) + global.rightParameter.StartScanPoint.X;
                                }
                                by1 = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][4]) - global.rightParameter.StartScanPoint.Y;
                                X1 = bx1 * img1Width * global.rightParameter.ns / (ResolutionX * global.rightParameter.ns * global.rightParameter.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * global.rightParameter.ns / (ResolutionY * global.rightParameter.ns * global.rightParameter.ny * global.CameraView_Height);
                                bx2 = global.rightParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][7]) - global.rightParameter.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx2 = -global.rightParameter.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(dt.Rows[i][7]) + global.rightParameter.StartScanPoint.X;
                                }
                                by2 = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][8]) - global.rightParameter.StartScanPoint.Y;
                                X2 = bx2 * img1Width * global.rightParameter.ns / (ResolutionX * global.rightParameter.ns * global.rightParameter.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * global.rightParameter.ns / (ResolutionY * global.rightParameter.ns * global.rightParameter.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine1(X1, Y1, X2, Y2, lineT, i.ToString() + "S" + (32).ToString(), i);
                                }));
                                break;
                            case 61:
                                bx1 = global.rightParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][3]) - global.rightParameter.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx1 = -global.rightParameter.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(dt.Rows[i][3]) + global.rightParameter.StartScanPoint.X;
                                }
                                by1 = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][4]) - global.rightParameter.StartScanPoint.Y;
                                X1 = bx1 * img1Width * global.rightParameter.ns / (ResolutionX * global.rightParameter.ns * global.rightParameter.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * global.rightParameter.ns / (ResolutionY * global.rightParameter.ns * global.rightParameter.ny * global.CameraView_Height);
                                bx2 = global.rightParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][7]) - global.rightParameter.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx2 = -global.rightParameter.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(dt.Rows[i][7]) + global.rightParameter.StartScanPoint.X;
                                }
                                by2 = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][8]) - global.rightParameter.StartScanPoint.Y;
                                X2 = bx2 * img1Width * global.rightParameter.ns / (ResolutionX * global.rightParameter.ns * global.rightParameter.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * global.rightParameter.ns / (ResolutionY * global.rightParameter.ns * global.rightParameter.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine1(X1, Y1, X2, Y2, lineT, i.ToString() + "S" + (61).ToString(), i);
                                }));
                                break;
                            case 62:
                                bx1 = global.rightParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][3]) - global.rightParameter.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx1 = -global.rightParameter.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(dt.Rows[i][3]) + global.rightParameter.StartScanPoint.X;
                                }
                                by1 = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][4]) - global.rightParameter.StartScanPoint.Y;
                                X1 = bx1 * img1Width * global.rightParameter.ns / (ResolutionX * global.rightParameter.ns * global.rightParameter.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * global.rightParameter.ns / (ResolutionY * global.rightParameter.ns * global.rightParameter.ny * global.CameraView_Height);
                                bx2 = global.rightParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][7]) - global.rightParameter.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx2 = -global.rightParameter.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(dt.Rows[i][7]) + global.rightParameter.StartScanPoint.X;
                                }
                                by2 = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][8]) - global.rightParameter.StartScanPoint.Y;
                                X2 = bx2 * img1Width * global.rightParameter.ns / (ResolutionX * global.rightParameter.ns * global.rightParameter.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * global.rightParameter.ns / (ResolutionY * global.rightParameter.ns * global.rightParameter.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine1(X1, Y1, X2, Y2, lineT, i.ToString() + "S" + (62).ToString(), i);
                                }));
                                break;
                            case 63:
                                bx1 = global.rightParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][3]) - global.rightParameter.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx1 = -global.rightParameter.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(dt.Rows[i][3]) + global.rightParameter.StartScanPoint.X;
                                }
                                by1 = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][4]) - global.rightParameter.StartScanPoint.Y;
                                X1 = bx1 * img1Width * global.rightParameter.ns / (ResolutionX * global.rightParameter.ns * global.rightParameter.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * global.rightParameter.ns / (ResolutionY * global.rightParameter.ns * global.rightParameter.ny * global.CameraView_Height);
                                bx2 = global.rightParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][7]) - global.rightParameter.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx2 = -global.rightParameter.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(dt.Rows[i][7]) + global.rightParameter.StartScanPoint.X;
                                }
                                by2 = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][8]) - global.rightParameter.StartScanPoint.Y;
                                X2 = bx2 * img1Width * global.rightParameter.ns / (ResolutionX * global.rightParameter.ns * global.rightParameter.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * global.rightParameter.ns / (ResolutionY * global.rightParameter.ns * global.rightParameter.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine1(X1, Y1, X2, Y2, lineT, i.ToString() + "S" + (63).ToString(), i);
                                }));
                                break;
                            case 5:
                                bx1 = global.rightParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][3]) - global.rightParameter.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx1 = -global.rightParameter.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(dt.Rows[i][3]) + global.rightParameter.StartScanPoint.X;
                                }
                                by1 = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][4]) - global.rightParameter.StartScanPoint.Y;
                                X1 = bx1 * img1Width * global.rightParameter.ns / (ResolutionX * global.rightParameter.ns * global.rightParameter.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * global.rightParameter.ns / (ResolutionY * global.rightParameter.ns * global.rightParameter.ny * global.CameraView_Height);
                                bx2 = global.rightParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][5]) - global.rightParameter.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx2 = -global.rightParameter.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(dt.Rows[i][5]) + global.rightParameter.StartScanPoint.X;
                                }
                                by2 = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][6]) - global.rightParameter.StartScanPoint.Y;
                                X2 = bx2 * img1Width * global.rightParameter.ns / (ResolutionX * global.rightParameter.ns * global.rightParameter.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * global.rightParameter.ns / (ResolutionY * global.rightParameter.ns * global.rightParameter.ny * global.CameraView_Height);
                                bx3 = global.rightParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][7]) - global.rightParameter.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx3 = -global.rightParameter.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(dt.Rows[i][7]) + global.rightParameter.StartScanPoint.X;
                                }
                                by3 = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][8]) - global.rightParameter.StartScanPoint.Y;
                                X3 = bx3 * img1Width * global.rightParameter.ns / (ResolutionX * global.rightParameter.ns * global.rightParameter.nx * global.CameraView_Width);
                                Y3 = by3 * img1Height * global.rightParameter.ns / (ResolutionY * global.rightParameter.ns * global.rightParameter.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawCircel1(X1, Y1, X2, Y2, X3, Y3, lineT, i.ToString() + "S" + (5).ToString(), i);
                                }));
                                break;
                            case 4:
                                bx1 = global.rightParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][3]) - global.rightParameter.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx1 = -global.rightParameter.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(dt.Rows[i][3]) + global.rightParameter.StartScanPoint.X;
                                }
                                by1 = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][4]) - global.rightParameter.StartScanPoint.Y;
                                X1 = bx1 * img1Width * global.rightParameter.ns / (ResolutionX * global.rightParameter.ns * global.rightParameter.nx * global.CameraView_Width);
                                Y1 = by1 * img1Height * global.rightParameter.ns / (ResolutionY * global.rightParameter.ns * global.rightParameter.ny * global.CameraView_Height);
                                bx2 = global.rightParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][5]) - global.rightParameter.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx2 = -global.rightParameter.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(dt.Rows[i][5]) + global.rightParameter.StartScanPoint.X;
                                }
                                by2 = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][6]) - global.rightParameter.StartScanPoint.Y;
                                X2 = bx2 * img1Width * global.rightParameter.ns / (ResolutionX * global.rightParameter.ns * global.rightParameter.nx * global.CameraView_Width);
                                Y2 = by2 * img1Height * global.rightParameter.ns / (ResolutionY * global.rightParameter.ns * global.rightParameter.ny * global.CameraView_Height);
                                bx3 = global.rightParameter.BaseMarkPoint1[MSINDEX].X + Convert.ToSingle(dt.Rows[i][7]) - global.rightParameter.StartScanPoint.X;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    bx3 = -global.rightParameter.BaseMarkPoint1[MSINDEX].X - Convert.ToSingle(dt.Rows[i][7]) + global.rightParameter.StartScanPoint.X;
                                }
                                by3 = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + Convert.ToSingle(dt.Rows[i][8]) - global.rightParameter.StartScanPoint.Y;
                                X3 = bx3 * img1Width * global.rightParameter.ns / (ResolutionX * global.rightParameter.ns * global.rightParameter.nx * global.CameraView_Width);
                                Y3 = by3 * img1Height * global.rightParameter.ns / (ResolutionY * global.rightParameter.ns * global.rightParameter.ny * global.CameraView_Height);
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawArc1(X1, Y1, X2, Y2, X3, Y3, lineT, i.ToString() + "S" + (4).ToString(), i);
                                }));
                                break;

                        }
                    }
                }
                catch
                { }
            }
        }

        public void DrawMark1(double XPix, double YPix, double lineT)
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
                ellipse.Stroke = new SolidColorBrush(System.Windows.Media.Colors.Yellow); ;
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
                //ellipse5.Fill = new SolidColorBrush(System.Windows.Media.Colors.White);
                ellipse5.StrokeThickness = lineT;
                ellipse5.Stroke = new SolidColorBrush(System.Windows.Media.Colors.Yellow); ;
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

        private void DeletePath1()
        {
            if (global.CurrPlat.PlatName == 1 || global.CurrPlat.PlatName == 2)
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
        /// <summary>
        /// 扫描按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Bt_StartScan_Click(object sender, RoutedEventArgs e)
        {
            if (img1.Source != null)
            {
                msg = "当前已经存在扫描图，是否替换?";
                MessageResult result = Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.YesNo, MessageLevel.Warn);
                if (result.Type == ResultType.Yes)
                {
                    DisableControl(false);
                    grid.IsEnabled = true;
                    //Operation.IsEnabled = true;
                    canvas1.IsEnabled = true;
                    Bt_StartScan.Focusable = false;
                    Bt_StartScan.IsEnabled = false;

                    Bt_StopScan.Focusable = false;

                    canvas.Focusable = true;
                    if (global.CurrPlat.PlatName == 1)
                    {
                        global.leftParameter.KeySt = -1;
                        global.leftParameter.BtSt = 8;
                        global.leftParameter.BaseMarkPoint1St = false;
                        global.leftParameter.BaseMarkPoint2St = false;
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        global.rightParameter.KeySt = -1;
                        global.rightParameter.BtSt = 8;
                        global.rightParameter.BaseMarkPoint1St = false;
                        global.rightParameter.BaseMarkPoint2St = false;
                    }
                    scanInfoPopupGrid.Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(159, 251, 218));
                    Tb_ScanInfo.Text = Lang.T("请确认整板扫描的起始点，将相机中心移至左上角的起始点位置，然后按空格键确定。");
                    scanInfoPopup.VerticalOffset = -canvas1.Height * 9 / 10;
                    scanInfoPopup.HorizontalOffset = canvas1.Width / 10;
                    scanInfoPopup.IsOpen = true;//选择左上角坐标提示
                    Thread scanTread = new Thread(ScanTreadFun);
                    scanTread.IsBackground = true;
                    scanTread.Start();
                }
                else
                {
                    return;
                }
            }
            else
            {
                DisableControl(false);
                grid.IsEnabled = true;
                //Operation.IsEnabled = true;
                canvas1.IsEnabled = true;
                Bt_StartScan.Focusable = false;
                Bt_StartScan.IsEnabled = false;

                Bt_StopScan.Focusable = false;

                canvas.Focusable = true;
                if (global.CurrPlat.PlatName == 1)
                {
                    global.leftParameter.KeySt = -1;
                    global.leftParameter.BtSt = 8;
                    global.leftParameter.BaseMarkPoint1St = false;
                    global.leftParameter.BaseMarkPoint2St = false;
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    global.rightParameter.KeySt = -1;
                    global.rightParameter.BtSt = 8;
                    global.rightParameter.BaseMarkPoint1St = false;
                    global.rightParameter.BaseMarkPoint2St = false;
                }
                scanInfoPopupGrid.Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(159, 251, 218));
                Tb_ScanInfo.Text = Lang.T("请确认整板扫描的起始点，将相机中心移至左上角的起始点位置，然后按空格键确定。");
                scanInfoPopup.VerticalOffset = -canvas1.Height * 9 / 10;
                scanInfoPopup.HorizontalOffset = canvas1.Width / 10;
                scanInfoPopup.IsOpen = true;//选择左上角坐标提示
                Thread scanTread = new Thread(ScanTreadFun);
                scanTread.IsBackground = true;
                scanTread.Start();
            }
        }
        public void Bitmap2HObjectBpp24(Bitmap bmp, out HObject image)
        {
            try
            {
                System.Drawing.Rectangle rect = new System.Drawing.Rectangle(0, 0, bmp.Width, bmp.Height);

                BitmapData srcBmpData = bmp.LockBits(rect, ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
                HOperatorSet.GenImageInterleaved(out image, srcBmpData.Scan0, "bgr", bmp.Width, bmp.Height, 0, "byte", 0, 0, 0, 0, -1, 0);
                bmp.UnlockBits(srcBmpData);

            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
                image = null;
            }
        }
        private void ScanTreadFun(object ob)
        {
            int nAxis = 0;
            MarkRun = true;
            FSTEP = 0;
            bool runstate = false;
            string msg = "";
            float curpos = 0;
            float px = 0;
            float py = 0;
            int sdir = 1;
            PointF StartScanPoint = new PointF();
            PointF EndScanPoint = new PointF();
            int nx = 0, ny = 0, ns = 1;
            HObject ho_ImageScan1 = null;
            Bitmap ho_bit = null;
            Bitmap bit = null;
            Bitmap bitmap = null;
            Bitmap bitmap1 = null;
            int ShotNum = 0;
            int err = 0;
            while (MarkRun)
            {
                stopScanFlag = true;
                switch (FSTEP)
                {
                    case 0:
                        curpos = 0;
                        if (global.leftParameter.KeySt == 1)
                        {
                            global.leftParameter.KeySt = -1;
                            switch (global.leftParameter.BtSt)
                            {
                                case 8:
                                    nAxis = global.CurrCut.AxisX;
                                    global.leftParameter.BtSt = 9;
                                    global.motion.GetPosition(nAxis, ref curpos, ref err);
                                    StartScanPoint.X = curpos;
                                    nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                    global.motion.GetPosition(nAxis, ref curpos, ref err);
                                    StartScanPoint.Y = curpos;
                                    this.Dispatcher.BeginInvoke(new Action(() =>
                                    {
                                        scanInfoPopupGrid.Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(213, 251, 159));
                                        scanInfoPopup.VerticalOffset = -canvas1.Height * 7 / 10;
                                        scanInfoPopup.HorizontalOffset = canvas1.Width * 3 / 10;
                                        Tb_ScanInfo.Text = Lang.T("请确认整板扫描的结束点，将相机中心移至右下角的结束位置，然后按空格键确定。");
                                        //scanInfoPopup.IsOpen = true;
                                    }));
                                    FSTEP = 1;
                                    break;
                            }
                        }
                        else if (global.rightParameter.KeySt == 1)
                        {
                            global.rightParameter.KeySt = -1;
                            switch (global.rightParameter.BtSt)
                            {
                                case 8:
                                    nAxis = global.CurrCut.AxisX;
                                    global.rightParameter.BtSt = 9;
                                    global.motion.GetPosition(nAxis, ref curpos, ref err);
                                    StartScanPoint.X = curpos;
                                    nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                    global.motion.GetPosition(nAxis, ref curpos, ref err);
                                    StartScanPoint.Y = curpos;
                                    this.Dispatcher.BeginInvoke(new Action(() =>
                                    {
                                        scanInfoPopupGrid.Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(213, 251, 159));
                                        Tb_ScanInfo.Text = Lang.T("请确认整板扫描的结束点，将相机中心移至右下角的结束位置，然后按空格键确定。");
                                        scanInfoPopup.VerticalOffset = -canvas1.Height * 7 / 10;
                                        scanInfoPopup.HorizontalOffset = canvas1.Width * 3 / 10;
                                        //scanInfoPopup.IsOpen = true;
                                    }));
                                    FSTEP = 1;
                                    break;
                            }
                        }
                        break;
                    case 1:
                        curpos = 0;
                        if (global.leftParameter.KeySt == 1)
                        {
                            global.leftParameter.KeySt = -1;
                            switch (global.leftParameter.BtSt)
                            {
                                case 9:
                                    nAxis = global.CurrCut.AxisX;
                                    global.leftParameter.BtSt = -1;
                                    global.motion.GetPosition(nAxis, ref curpos, ref err);
                                    EndScanPoint.X = curpos;
                                    nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                    global.motion.GetPosition(nAxis, ref curpos, ref err);
                                    EndScanPoint.Y = curpos;
                                    this.Dispatcher.BeginInvoke(new Action(() =>
                                    {
                                        //scanInfoPopupGrid.Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(159, 251, 218));
                                        //Tb_ScanInfo.Text = System.Windows.Application.Current.Resources["SCAN_END_CFM"] as string;
                                        scanInfoPopup.IsOpen = false;

                                        //img1.Source = null;
                                    }));
                                    FSTEP = 3;
                                    break;
                            }
                        }
                        else if (global.rightParameter.KeySt == 1)
                        {
                            global.rightParameter.KeySt = -1;
                            switch (global.rightParameter.BtSt)
                            {
                                case 9:
                                    nAxis = global.CurrCut.AxisX;
                                    global.rightParameter.BtSt = -1;
                                    global.motion.GetPosition(nAxis, ref curpos, ref err);
                                    EndScanPoint.X = curpos;
                                    nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                    global.motion.GetPosition(nAxis, ref curpos, ref err);
                                    EndScanPoint.Y = curpos;
                                    this.Dispatcher.BeginInvoke(new Action(() =>
                                    {
                                        //scanInfoPopupGrid.Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(159, 251, 218));
                                        //Tb_ScanInfo.Text = System.Windows.Application.Current.Resources["SCAN_END_CFM"] as string;
                                        scanInfoPopup.IsOpen = false;

                                        //img1.Source = null;
                                    }));
                                    FSTEP = 3;
                                    break;
                            }
                        }
                        break;
                    case 2:
                        //if (global.CurrPlat.PlatName == 1)
                        //{
                        try
                        {
                            float dx = Math.Abs(EndScanPoint.X - StartScanPoint.X);
                            float dy = Math.Abs(EndScanPoint.Y - StartScanPoint.Y);
                            nx = (int)(dx / (global.CameraView_Width * ResolutionX));
                            if (dx % (global.CameraView_Width * ResolutionX) != 0)
                                nx = nx + 1;
                            ny = (int)(dy / (global.CameraView_Height * ResolutionY));
                            if (dy % (global.CameraView_Height * ResolutionY) != 0)
                                ny = ny + 1;
                            if (ny == 0)
                                ny = 1;
                            if (nx == 0)
                                nx = 1;
                            this.Dispatcher.Invoke(new Action(() =>
                            {

                                double pf = ny * (global.CameraView_Height * ResolutionY) / (nx * (global.CameraView_Width * ResolutionX));
                                if (pf > canvas1.Height / canvas1.Width)
                                {
                                    img1.Width = canvas1.Height / pf;
                                    img1.Height = canvas1.Height;
                                    ns = ny;
                                }
                                else
                                {
                                    img1.Width = canvas1.Width;
                                    img1.Height = canvas1.Width * pf;
                                    ns = nx;
                                }
                                double MouseWidth = img1.Width / nx;
                                double MouseHeight = img1.Height / ny;

                                //Bitmap bitmap1 = new Bitmap((int)MouseWidth, (int)MouseHeight, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                                //SetCursor1(bitmap1);
                                rectS2.Width = MouseWidth;
                                rectS2.Height = MouseHeight;
                            }));
                            if (global.CurrPlat.PlatName == 1)
                            {
                                global.leftParameter.StartScanPoint.X = StartScanPoint.X;
                                global.leftParameter.StartScanPoint.Y = StartScanPoint.Y;
                                global.leftParameter.EndScanPoint.X = EndScanPoint.X;
                                global.leftParameter.EndScanPoint.Y = EndScanPoint.Y;
                                global.leftParameter.nx = nx;
                                global.leftParameter.ny = ny;
                                global.leftParameter.ns = ns;
                            }
                            else if (global.CurrPlat.PlatName == 2)
                            {
                                global.rightParameter.StartScanPoint.X = StartScanPoint.X;
                                global.rightParameter.StartScanPoint.Y = StartScanPoint.Y;
                                global.rightParameter.EndScanPoint.X = EndScanPoint.X;
                                global.rightParameter.EndScanPoint.Y = EndScanPoint.Y;
                                global.rightParameter.nx = nx;
                                global.rightParameter.ny = ny;
                                global.rightParameter.ns = ns;
                            }
                            HObject ho_Image0, ho_ImageCleared1, ho_ImageCleared2;
                            HObject ho_ImageCleared3, ho_Image1, ho_Image2, ho_imgs;
                            HObject ho_TiledImage;
                            // Initialize local and output iconic variables 
                            HOperatorSet.GenEmptyObj(out ho_Image0);
                            HOperatorSet.GenEmptyObj(out ho_ImageCleared1);
                            HOperatorSet.GenEmptyObj(out ho_ImageCleared2);
                            HOperatorSet.GenEmptyObj(out ho_ImageCleared3);
                            HOperatorSet.GenEmptyObj(out ho_Image1);
                            HOperatorSet.GenEmptyObj(out ho_Image2);
                            HOperatorSet.GenEmptyObj(out ho_imgs);
                            HOperatorSet.GenEmptyObj(out ho_TiledImage);
                            ho_Image0.Dispose();
                            ////Thread.Sleep(100);
                            int scanTileW = Math.Max(1, (int)Math.Round((double)global.CameraView_Width / Math.Max(1, ns)));
                            int scanTileH = Math.Max(1, (int)Math.Round((double)global.CameraView_Height / Math.Max(1, ns)));
                            HOperatorSet.GenImageConst(out ho_Image0, "byte", nx * scanTileW, ny * scanTileH);

                            ho_ImageCleared1.Dispose();
                            HOperatorSet.GenImageProto(ho_Image0, out ho_ImageCleared1, 0);
                            ho_ImageCleared2.Dispose();
                            HOperatorSet.GenImageProto(ho_Image0, out ho_ImageCleared2, 0);
                            ho_ImageCleared3.Dispose();
                            HOperatorSet.GenImageProto(ho_Image0, out ho_ImageCleared3, 0);
                            ho_Image1.Dispose();
                            HOperatorSet.Compose3(ho_ImageCleared1, ho_ImageCleared2, ho_ImageCleared3, out ho_Image1);

                            ho_imgs.Dispose();
                            HOperatorSet.GenEmptyObj(out ho_imgs);
                            //{
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ConcatObj(ho_imgs, ho_Image1, out ExpTmpOutVar_0);
                            ho_imgs.Dispose();
                            ho_imgs = ExpTmpOutVar_0.Clone();
                            //Thread.Sleep(1000);

                            if (ho_ImageScan1 != null)
                            {
                                ho_ImageScan1.Dispose();
                                ho_ImageScan1 = null;
                                HOperatorSet.GenEmptyObj(out ho_ImageScan1);
                            }

                            ho_ImageScan1 = ho_imgs.Clone();
                            ho_imgs.Dispose();
                            //}
                            Common.Common.HobjectToBitmap24(ho_ImageScan1.Clone(), out bitmap1);
                            if (bitmap1 != null)
                            {
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    //DeletePath1();
                                    img1.Source = ToBitmapSource1(bitmap1);
                                }));
                            }
                        }
                        catch
                        {
                            msg = Lang.T("合成图像失败");
                            FSTEP = 100;
                            break;
                        }

                        sdir = 1;
                        FSTEP = 4;
                        break;
                    case 3:
                        MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("是否开始整板扫描"), MessageButton.YesNo, MessageLevel.None);
                        if (r.Type == ResultType.Yes)
                        //if (MessageBox.Show(System.Windows.Application.Current.Resources["SCAN_START_CFM_2"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OKCancel, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.OK)
                        {
                            DisableControl(false);
                            ix = 0;
                            iy = 0;
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                DeletePath1();
                                img1.Source = null;

                            }));
                            FSTEP = 2;
                        }
                        else
                        {
                            FSTEP = 200;
                            MarkRun = false;
                            this.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                Bt_StartScan.IsEnabled = true;
                            }));
                        }
                        break;
                    case 4:

                        if (global.CurrPlat.PlatName == 1)
                        {
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                px = StartScanPoint.X + (global.CameraView_Width * ResolutionX / 2) + ix * (global.CameraView_Width * ResolutionX);
                                py = StartScanPoint.Y + (global.CameraView_Height * ResolutionY / 2) + iy * (global.CameraView_Height * ResolutionY);
                                int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                float[] poslist = { px, py };

                                bool ret = global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
                                if (!ret)
                                {
                                    msg = Lang.T("XY1移动不到位，请尝试复归操作");
                                    FSTEP = 100;
                                    break;
                                }
                                ret = global.motion.WaitAxis(axislist, poslist, 0.01f, ref err);
                                if (!ret)
                                {
                                    msg = Lang.T("XY1移动不到位，请尝试复归操作");
                                    FSTEP = 100;
                                    break;
                                }
                            }
                            else
                            {
                                //MessageBox.Show(System.Windows.Application.Current.Resources["CONTROLLER_CONNECT_FAIL"] as string, System.Windows.Application.Current.Resources["WARNING"] as string);
                                msg = Lang.T("控制器链接失败，请检测IP地址!");
                                FSTEP = 100;
                                break;
                            }
                        }
                        else if (global.CurrPlat.PlatName == 2)
                        {
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    px = StartScanPoint.X - (global.CameraView_Width * ResolutionX / 2) - ix * (global.CameraView_Width * ResolutionX);
                                }
                                else
                                {
                                    px = StartScanPoint.X + (global.CameraView_Width * ResolutionX / 2) + ix * (global.CameraView_Width * ResolutionX);
                                }
                                py = StartScanPoint.Y + (global.CameraView_Height * ResolutionY / 2) + iy * (global.CameraView_Height * ResolutionY);

                                float[] poslist = { px, py };
                                bool ret = global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
                                if (!ret)
                                {
                                    msg = Lang.T("XY2移动不到位，请尝试复归操作");
                                    FSTEP = 100;
                                    break;
                                }
                                ret = global.motion.WaitAxis(axislist, poslist, 0.01f, ref err);
                                if (!ret)
                                {
                                    msg = Lang.T("XY2移动不到位，请尝试复归操作");
                                    FSTEP = 100;
                                    break;
                                }
                            }
                            else
                            {
                                //MessageBox.Show(System.Windows.Application.Current.Resources["CONTROLLER_CONNECT_FAIL"] as string, System.Windows.Application.Current.Resources["WARNING"] as string);
                                msg = Lang.T("控制器链接失败，请检测IP地址!");
                                FSTEP = 100;
                                break;
                            }
                        }
                        FSTEP = 5;
                        break;
                    case 5:
                        bool runstateX = false;
                        bool runstateY = false;
                        global.motion.IsStop(global.CurrCut.AxisX, ref runstateX, ref err);
                        global.motion.IsStop(global.CurrPlat.DevParameter.AxisIndex, ref runstateY, ref err);
                        runstate = runstateX && runstateY;

                        if (runstate)
                        {
                            float[] curpos0 = new float[2];
                            global.motion.GetPosition(global.CurrCut.AxisX, ref curpos0[0], ref err);
                            if (global.CurrPlat.PlatName == 1)
                            {
                                global.motion.GetPosition(global.CurrPlat.DevParameter.AxisIndex, ref curpos0[1], ref err);
                                if (curpos0[0] > px - 0.02 && curpos0[0] < px + 0.02 && curpos0[1] > py - 0.02 && curpos0[1] < py + 0.02)
                                {
                                    FSTEP = 6;
                                    ShotNum = 0;
                                }
                                else
                                {
                                    msg = Lang.T("XY1移动不到位，请尝试复归操作");
                                    FSTEP = 100;
                                    break;
                                }
                            }
                            else if (global.CurrPlat.PlatName == 2)
                            {
                                global.motion.GetPosition(global.CurrPlat.DevParameter.AxisIndex, ref curpos0[1], ref err);
                                if (curpos0[0] > px - 0.02 && curpos0[0] < px + 0.02 && curpos0[1] > py - 0.02 && curpos0[1] < py + 0.02)
                                {
                                    FSTEP = 6;
                                    ShotNum = 0;
                                }
                                else
                                {
                                    msg = Lang.T("XY2移动不到位，请尝试复归操作");
                                    FSTEP = 100;
                                    break;
                                }
                            }
                        }
                        break;
                    case 6:
                        try
                        {
                            Thread.Sleep(global.systemParameter.MarkDelay);
                            Shot = true;
                            Thread.Sleep(50);
                            bitmap = null;
                            //HOperatorSet.GrabImageAsync(out ho_Image, hv_AcqHandle1, -1);
                            camera.GrabOneImage(out bitmap);

                            if (bitmap == null)
                            {
                                msg = Lang.T("相机获取图像失败");
                                ShotNum++;
                                if (ShotNum > 5)
                                {
                                    FSTEP = 100;
                                    Shot = false;
                                }
                                Thread.Sleep(30);
                                break;
                            }

                            HObject ho_ImageT = null;
                            //HOperatorSet.GenEmptyObj(out ho_ImageT);
                            //Bitmap2HObjectBpp24((Bitmap)bitmap.Clone(), out ho_ImageT);

                            using (Bitmap cloneBmp = (Bitmap)bitmap.Clone())
                            {
                                Bitmap2HObjectBpp24(cloneBmp, out ho_ImageT);
                            }
                            if (bitmap != null)
                            {
                                bitmap.Dispose();
                            }
                            Shot = false;
                            Thread.Sleep(150);
                            //if (global.CurrPlat.PlatName == 1)
                            //{
                            HObject ho_ImageT1;
                            //HOperatorSet.GenEmptyObj(out ho_ImageT1);
                            int zoomTileW = Math.Max(1, (int)Math.Round((double)global.CameraView_Width / Math.Max(1, ns)));
                            int zoomTileH = Math.Max(1, (int)Math.Round((double)global.CameraView_Height / Math.Max(1, ns)));
                            HOperatorSet.ZoomImageSize(ho_ImageT, out ho_ImageT1, zoomTileW, zoomTileH, "constant");
                            TileImagesOffset(ho_ImageScan1, ho_ImageT1, ix, iy, nx, ny, ns, out ho_ImageScan1);
                            //Thread.Sleep(150);
                            //Common.Common.HobjectToBitmap24(ho_ImageScan1.Clone(), out bit);
                            // HobjectToBitmap24 内部不会释放传入图像，不要多余 .Clone()（否则泄漏整张大图）
                            Common.Common.HobjectToBitmap24(ho_ImageScan1, out bit);
                            ho_ImageT1.Dispose();
                            ho_ImageT.Dispose();
                            if (bit != null)
                            {
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    img1.Source = ToBitmapSource1(bit);

                                }));
                            }
                            if (ix < nx && ix >= 0)
                            {
                                ix += sdir;
                            }
                            if (ix >= nx)
                            {
                                ix--;
                                iy++;
                                sdir = -1;
                            }
                            if (ix < 0)
                            {
                                ix++;
                                iy++;
                                sdir = 1;
                            }
                            if (iy >= ny)
                            {
                                FSTEP = 90;

                                break;
                            }


                            FSTEP = 4;
                        }
                        catch (Exception ex)
                        {
                            MyLog.ErrLog(" ERR:" + ex);
                            msg = Lang.T("合成图像失败！");
                            FSTEP = 100;
                            break;
                        }

                        break;
                    case 90:
                        if (global.CurrPlat.PlatName == 1)
                        {
                            global.leftParameter.StartScanPoint.X = StartScanPoint.X;
                            global.leftParameter.StartScanPoint.Y = StartScanPoint.Y;
                            global.leftParameter.EndScanPoint.X = EndScanPoint.X;
                            global.leftParameter.EndScanPoint.Y = EndScanPoint.Y;
                            global.leftParameter.nx = nx;
                            global.leftParameter.ny = ny;
                            global.leftParameter.ns = ns;
                            //ho_bit = Hobject2Bitmap24(ho_ImageScan1.Clone());
                            Common.Common.HobjectToBitmap24(ho_ImageScan1.Clone(), out ho_bit);
                            global.leftParameter.ho_ImageScan = Common.Common.DeepCopyBitmap((Bitmap)ho_bit.Clone());
                            ho_ImageScan1.Dispose();
                            ho_bit.Dispose();
                        }
                        else if (global.CurrPlat.PlatName == 2)
                        {
                            global.rightParameter.StartScanPoint.X = StartScanPoint.X;
                            global.rightParameter.StartScanPoint.Y = StartScanPoint.Y;
                            global.rightParameter.EndScanPoint.X = EndScanPoint.X;
                            global.rightParameter.EndScanPoint.Y = EndScanPoint.Y;
                            global.rightParameter.nx = nx;
                            global.rightParameter.ny = ny;
                            global.rightParameter.ns = ns;
                            //ho_bit = Hobject2Bitmap24(ho_ImageScan1.Clone());
                            Common.Common.HobjectToBitmap24(ho_ImageScan1.Clone(), out ho_bit);
                            global.rightParameter.ho_ImageScan = Common.Common.DeepCopyBitmap((Bitmap)ho_bit.Clone());
                            ho_ImageScan1.Dispose();
                            ho_bit.Dispose();
                        }
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            DeletePath1();
                            ZIndex = 0;
                            DrawPath1();
                            ZIndex++;
                            Canvas.SetZIndex(rectS2, ZIndex);
                            ZIndex++;
                            Canvas.SetZIndex(lineSV, ZIndex);
                            ZIndex++;
                            Canvas.SetZIndex(lineSH, ZIndex);
                        }));
                        FSTEP = 200;
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Bt_StartScan.IsEnabled = true;
                            DisableControl(true);
                        }));
                        MarkRun = false;
                        stopScanFlag = false;
                        break;
                    case 100:

                        FSTEP = 200;
                        MarkRun = false;
                        //MessageBox.Show(msg, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                        Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Bt_StartScan.IsEnabled = true;
                            DisableControl(true);
                        }));
                        break;
                }
                Thread.Sleep(40);
            }
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                Bt_StartScan.IsEnabled = true;
                DisableControl(true);
            }));
        }

        /// <summary>
        /// 停止按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Bt_StopScan_Click(object sender, RoutedEventArgs e)
        {
            //Bt_StopScan.Focusable = false;
            MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("是否停止扫描"), MessageButton.YesNo, MessageLevel.None);
            if (r.Type == ResultType.Yes)
            //if (System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["SCAN_STOP_CFM"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.YesNo, MessageBoxImage.Information, MessageBoxResult.Yes, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.Yes)
            {
                Thread stopScanThread = new Thread(StopScanThreadFun);
                stopScanThread.IsBackground = true;
                stopScanFlag = false;
                stopScanThread.Start();
            }

        }

        private void StopScanThreadFun()
        {
            FSTEP = 200;// allen，最好是加锁，不然会被冲掉
            MarkRun = false;
            Thread.Sleep(300);
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                Bt_StartScan.IsEnabled = true;
                scanInfoPopup.IsOpen = false;
                if (global.CurrPlat.PlatName == 1)
                {
                    if (global.leftParameter.ho_ImageScan != null)
                    {
                        Bitmap bitmap = (Bitmap)global.leftParameter.ho_ImageScan.Clone();
                        if (bitmap != null)
                        {
                            img1.Source = ToBitmapSource1(bitmap);
                        }
                    }
                    DeletePath1();
                    ZIndex = 0;
                    DrawPath1();

                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    if (global.rightParameter.ho_ImageScan != null)
                    {
                        Bitmap bitmap = (Bitmap)global.rightParameter.ho_ImageScan.Clone();
                        if (bitmap != null)
                        {
                            img1.Source = ToBitmapSource1(bitmap);
                        }
                    }
                    DeletePath1();
                    ZIndex = 0;
                    DrawPath1();
                }
            }));

        }

        private void Bt_SetScan_Click(object sender, RoutedEventArgs e)
        {
            Bt_SetScan.Focusable = false;
        }

        private void Bt_Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!CheckPathData(global.CurrPlat.PlatName))
                {
                    Bt_Save.Focusable = false;
                    return;
                }
                if (status1 == 2)
                    Btn_Program1_Click(null, null);
                Bt_Save.Focusable = false;
                global.leftParameter.BtSt = -1;
                global.leftParameter.BaseMarkPoint1St = false;
                global.leftParameter.BaseMarkPoint2St = false;
                global.rightParameter.BtSt = -1;
                global.rightParameter.BaseMarkPoint1St = false;
                global.rightParameter.BaseMarkPoint2St = false;
                try
                {
                    camera.UserSetSave();
                }
                catch { }
                if (global.CurrPlat.PlatName == 1)
                {
                    try
                    {
                        global.leftParameter.PlungeCutCheck = (bool)Cb_PlungeCutCheck.IsChecked;
                        global.leftParameter.BackCutCheck = (bool)Cb_BackCutCheck.IsChecked;
                        if (global.leftParameter.Workpiece > 1)
                        {
                            ds[Cb_MarkGroupSelect.SelectedIndex] = dt.Copy();
                            ResetDataTable(1);
                        }
                        else
                        {
                            global.leftParameter.dt = dt.Copy();
                        }
                        if (!Directory.Exists(global.systemParameter.LeftProjPath))// + global.systemParameter.LeftProjName))
                        {
                            Directory.CreateDirectory(global.systemParameter.LeftProjPath);// + global.systemParameter.LeftProjName);
                        }

                        //检查整版扫描图片对象是否存在

                        try
                        {
                            if (global.leftParameter.ho_ImageScan != null)
                            {
                                int h = global.leftParameter.ho_ImageScan.Height;
                            }
                        }
                        catch
                        {
                            if (img1.Source != null)
                            {
                                BitmapSource source = ((BitmapSource)img1.Source).Clone();
                                Bitmap bitmap = Common.Common.BitmapSourceToBitmap(source);
                                global.leftParameter.ho_ImageScan = (Bitmap)bitmap.Clone();
                            }
                        }


                        Common.Common.SaveProductData(true);
                        MainWindow.mainWindow.SetLeftCutAmount();
                        MainWindow.mainWindow.SetLeftCutAmountUI();
                        if (global.leftParameter.Workpiece > 1)
                        {
                            dt = ds[MSINDEX].Copy();
                            for (int i = 0; i < dt.Rows.Count; i++)
                                dt.Rows[i][0] = (i + 1).ToString();
                        }
                        RefreshDataGridFun();
                        //if (bitmap != null)
                        //{
                        //    bitmap.Dispose();
                        //   
                        //}
                        //MessageBox.Show(System.Windows.Application.Current.Resources["SAVE_SUCC"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("保存成功"), MessageButton.Yes, MessageLevel.None);
                    }
                    catch (Exception ex)
                    {
                        MyLog.ErrLog(" ERR:" + ex);
                        //MessageBox.Show(System.Windows.Application.Current.Resources["SAVE_FAIL"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("保存失败"), MessageButton.Yes, MessageLevel.Error);
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    try
                    {
                        //Bitmap bitmap = (Bitmap)global.rightParameter.ho_ImageScan.Clone();
                        global.rightParameter.PlungeCutCheck = (bool)Cb_PlungeCutCheck.IsChecked;
                        global.rightParameter.BackCutCheck = (bool)Cb_BackCutCheck.IsChecked;
                        if (global.rightParameter.Workpiece > 1)
                        {
                            ds[Cb_MarkGroupSelect.SelectedIndex] = dt.Copy();
                            ResetDataTable(2);
                        }
                        else
                        {
                            global.rightParameter.dt = dt.Copy();
                        }
                        if (!Directory.Exists(global.systemParameter.RightProjPath))// + global.systemParameter.RightProjName))
                        {
                            Directory.CreateDirectory(global.systemParameter.RightProjPath);// + global.systemParameter.RightProjName);
                        }
                        try
                        {
                            if (global.rightParameter.ho_ImageScan != null)
                            {

                                int h = global.rightParameter.ho_ImageScan.Height;
                            }
                        }
                        catch
                        {
                            if (img1.Source != null)
                            {
                                BitmapSource source = ((BitmapSource)img1.Source).Clone();
                                Bitmap bitmap = Common.Common.BitmapSourceToBitmap(source);
                                global.rightParameter.ho_ImageScan = (Bitmap)bitmap.Clone();
                            }
                        }

                        Common.Common.SaveProductData(false);
                        MainWindow.mainWindow.SetRightCutAmount();
                        MainWindow.mainWindow.SetRightCutAmountUI();
                        if (global.rightParameter.Workpiece > 1)
                        {
                            dt = ds[MSINDEX].Copy();
                            for (int i = 0; i < dt.Rows.Count; i++)
                                dt.Rows[i][0] = (i + 1).ToString();
                        }
                        RefreshDataGridFun();
                        //if (bitmap != null)
                        //{
                        //    bitmap.Dispose();
                        //   
                        //}
                        //MessageBox.Show(System.Windows.Application.Current.Resources["SAVE_SUCC"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("保存成功"), MessageButton.Yes, MessageLevel.None);
                    }
                    catch (Exception ex)
                    {
                        MyLog.ErrLog(" ERR:" + ex);
                        //MessageBox.Show(System.Windows.Application.Current.Resources["SAVE_FAIL"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("保存失败"), MessageButton.Yes, MessageLevel.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
                //MessageBox.Show(System.Windows.Application.Current.Resources["SAVE_FAIL"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("保存失败"), MessageButton.Yes, MessageLevel.Error);
            }
        }


        private void Cb_MarkGroupSelect_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (Cb_MarkGroupSelect.SelectedIndex == -1 || string.IsNullOrEmpty(Cb_MarkGroupSelect.Text))
                    return;
                EnabledUI1(false);
                MSINDEX = Cb_MarkGroupSelect.SelectedIndex;
                if (global.CurrPlat.PlatName == 1)
                {
                    BaseMarkPoint1 = global.leftParameter.BaseMarkPoint1[MSINDEX];
                    BaseMarkPoint2 = global.leftParameter.BaseMarkPoint2[MSINDEX];
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    BaseMarkPoint1 = global.rightParameter.BaseMarkPoint1[MSINDEX];
                    BaseMarkPoint2 = global.rightParameter.BaseMarkPoint2[MSINDEX];
                }
                
                //MSELECT = true;
                ds[Convert.ToInt32(Cb_MarkGroupSelect.Text) - 1] = dt.Copy();
                dt = ds[Cb_MarkGroupSelect.SelectedIndex].Copy();
                for (int i = 0; i < dt.Rows.Count; i++)
                    dt.Rows[i][0] = (i + 1).ToString();
                RefreshDataGridFun();
                DeletePath1();
                ZIndex = 0;
                DrawPath1();

                Thread platformRunTread = new Thread(PlatformRunTreadFun);
                platformRunTread.IsBackground = true;
                platformRunTread.Start();
            }
            catch { }
        }

        private void PlatformRunTreadFun()
        {
            if (global.CurrPlat.PlatName == 1)
            {
                global.cameraOne.ExposureTime = global.leftParameter.LightFunction3;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    global.cameraTwo.ExposureTime = global.rightParameter.LightFunction3;
                }
                else
                {
                    global.cameraOne.ExposureTime = global.rightParameter.LightFunction3;
                }
            }
            bool run = true;
            string msg = "";
            float[] poslist = new float[2];
            bool visionPara = true;
            float cameraFocal = 0;
            int err = 0;
            //判定是否需要Mark点对位
            if (global.CurrPlat.PlatName == 1)
            {
                EnabledUI1(false);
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
                EnabledUI1(false);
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
                    ret = global.CurrCut.AxisRRotateForUI(true, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    this.Dispatcher.Invoke(new Action(() =>
                    {
                        //double imgWidth = MainWindow.cameraPage.img.Width;
                        //double imgHeight = MainWindow.cameraPage.img.Height;
                        //MainWindow.cameraPage.rotateLeft.CenterX = MainWindow.cameraPage.img.ActualWidth / 2;
                        //MainWindow.cameraPage.rotateLeft.CenterY = MainWindow.cameraPage.img.ActualHeight / 2;

                        //global.IsRotateAngle = false;
                        //MainWindow.cameraPage.rotateLeft.Angle = 0;
                        Cb_AngleSelect.SelectedIndex = 1;
                    }));

                }

                if (!visionPara)
                {
                    ret = global.CurrPlat.MoveToWork(ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    EnabledUI1(true);
                }
                else
                {
                    ret = global.CurrPlat.MoveToWork(ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    //移动到Mark 点位
                    int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                    ret = global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = global.motion.WaitAxis(axislist, poslist, 0.1f, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    //相机移动到焦点位

                    ret = global.motion.Move(global.CurrCut.AxisZ, cameraFocal, true, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = global.motion.WaitAxis(global.CurrCut.AxisZ, cameraFocal, 0.1f, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    if (global.CurrPlat.PlatName == 1)
                    {
                        PathIndex = global.leftParameter.CutAmountStart - 1;
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        PathIndex = global.rightParameter.CutAmountStart - 1;
                    }

                    ret = CheckMark(1, ref msg);
                    if (!ret)
                    {
                        goto ERR;
                    }
                    float dstX = 0;
                    float dstY = 0;
                    if (global.CurrPlat.PlatName == 1)
                    {
                        dstX = Math.Abs(global.leftParameter.CurMarkPoint1.X - global.leftParameter.BaseMarkPoint1[MSINDEX].X);
                        dstY = Math.Abs(global.leftParameter.CurMarkPoint1.Y - global.leftParameter.BaseMarkPoint1[MSINDEX].Y);
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        dstX = Math.Abs(global.rightParameter.CurMarkPoint1.X - global.rightParameter.BaseMarkPoint1[MSINDEX].X);
                        dstY = Math.Abs(global.rightParameter.CurMarkPoint1.Y - global.rightParameter.BaseMarkPoint1[MSINDEX].Y);
                    }
                    float dst = (float)Math.Sqrt(dstX * dstX + dstY * dstY);
                    if (dst > global.systemParameter.MarkDeviationUpperLimit)
                    {
                        msg = Lang.T("Mark1点偏差值大于设定上限！");
                        goto ERR;
                    }


                    //查找第二组mark 点

                    if (global.CurrPlat.PlatName == 1)
                    {
                        if (global.leftParameter.BaseMarkPoint2[MSINDEX].X == 0 && global.leftParameter.BaseMarkPoint2[MSINDEX].Y == 0)
                        {
                            global.leftParameter.BaseMarkPoint2[MSINDEX].X = global.systemParameter.RsLimit_X / 4;
                            global.leftParameter.BaseMarkPoint2[MSINDEX].Y = global.systemParameter.LeftCuttingPosition;
                        }
                        poslist = new float[] { global.leftParameter.BaseMarkPoint2[MSINDEX].X, global.leftParameter.BaseMarkPoint2[MSINDEX].Y };
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        if (global.rightParameter.BaseMarkPoint2[MSINDEX].X == 0 && global.rightParameter.BaseMarkPoint2[MSINDEX].Y == 0)
                        {
                            global.rightParameter.BaseMarkPoint2[MSINDEX].X = global.systemParameter.RsLimit_X * 3 / 4;
                            global.rightParameter.BaseMarkPoint2[MSINDEX].Y = global.systemParameter.RightCuttingPosition;
                        }
                        poslist = new float[] { global.rightParameter.BaseMarkPoint2[MSINDEX].X, global.rightParameter.BaseMarkPoint2[MSINDEX].Y };
                    }

                    ret = global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = global.motion.WaitAxis(axislist, poslist, 0.1f, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    ret = CheckMark(2, ref msg);
                    if (!ret)
                    {
                        goto ERR;
                    }

                    dstX = 0;
                    dstY = 0;
                    if (global.CurrPlat.PlatName == 1)
                    {
                        dstX = Math.Abs(global.leftParameter.CurMarkPoint1.X - global.leftParameter.BaseMarkPoint1[MSINDEX].X);
                        dstY = Math.Abs(global.leftParameter.CurMarkPoint1.Y - global.leftParameter.BaseMarkPoint1[MSINDEX].Y);

                        global.CurMarkPoint1 = global.leftParameter.CurMarkPoint1;
                        global.CurMarkPoint2 = global.leftParameter.CurMarkPoint2;
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        dstX = Math.Abs(global.rightParameter.CurMarkPoint1.X - global.rightParameter.BaseMarkPoint1[MSINDEX].X);
                        dstY = Math.Abs(global.rightParameter.CurMarkPoint1.Y - global.rightParameter.BaseMarkPoint1[MSINDEX].Y);

                        global.CurMarkPoint1 = global.rightParameter.CurMarkPoint1;
                        global.CurMarkPoint2 = global.rightParameter.CurMarkPoint2;
                    }
                    dst = (float)Math.Sqrt(dstX * dstX + dstY * dstY);
                    if (dst > global.systemParameter.MarkDeviationUpperLimit)
                    {
                        msg = Lang.T("Mark2点偏差值大于设定上限！");
                        goto ERR;
                    }
                    EnabledUI1(true);
                    
                }
            }
            run = false;
            if (global.CurrPlat.PlatName == 1)
            {
                global.cameraOne.ExposureTime = global.leftParameter.LightFunction4;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    global.cameraTwo.ExposureTime = global.rightParameter.LightFunction4;
                }
                else
                {
                    global.cameraOne.ExposureTime = global.rightParameter.LightFunction4;
                }
            }
            System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
            {
                canvas.IsEnabled = true;
            }));
           
            return;
        ERR:
            if (global.CurrPlat.PlatName == 1)
            {
                global.cameraOne.ExposureTime = global.leftParameter.LightFunction4;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    global.cameraTwo.ExposureTime = global.rightParameter.LightFunction4;
                }
                else
                {
                    global.cameraOne.ExposureTime = global.rightParameter.LightFunction4;
                }
            }
            run = false;
            if (global.CurrPlat.PlatName == 1)
            {
                EnabledUI1(true);
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                EnabledUI1(true);
            }
            System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
            {
                canvas.IsEnabled = false;
            }));

            Enum e = EnumTool.GetEnumByValue(typeof(SystemErr), err.ToString());
            if (string.IsNullOrEmpty(msg))
                msg = Lang.T("查找MARK点出现异常，异常消息：") + EnumTool.GetEnumDescription(e);
            //MessageBox.Show(msg, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
            Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
        }

        

        private bool CheckMark(int markIndex, ref string msg)
        {
            try
            {
                int ShotNum = 0;
                //停止自动抓图占用相机资源
                Shot = true;
                Thread.Sleep(100);
            SHORT:
                Bitmap ho_Image = null;
                MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
                camera.GrabOneImage(out ho_Image);
                if (ho_Image == null)
                {
                    msg = Lang.T("相机获取图像失败");
                    ShotNum++;
                    if (ShotNum > 5)
                    {
                        return false;
                    }
                    Thread.Sleep(global.systemParameter.MarkDelay);//这个延时不能取消 要改成可配置的 );
                    goto SHORT;
                }

                Shot = false;

                ThreadParam threadParam = new ThreadParam();
                threadParam.ho_Image = (Bitmap)ho_Image.Clone();

                if (ho_Image != null)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        img.Source = Common.Common.ToBitmapSource(ho_Image);
                        ho_Image.Dispose();
                    }));
                }
                //if (ho_Image != null)
                //{
                //    ho_Image.Dispose();
                //}
                this.Dispatcher.Invoke(new Action(() =>
                {
                    threadParam.rectangleView.X = 0;
                    threadParam.rectangleView.Y = 0;
                    threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                    threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                    threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                    threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                    threadParam.CurMarkIndex = markIndex;
                }));

                bool ret = Mark.MarkTool.FindMark(global.CurrPlat.PlatName, MSINDEX, threadParam);

                if (!ret)
                {
                    System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                    {
                        canvas.IsEnabled = true;
                        MainWindow.mainWindow.ManualCalMarkPopup.VerticalOffset = 360;
                        MainWindow.mainWindow.ManualCalMarkPopup.HorizontalOffset = MainWindow.cameraPage.canvas.Width + 50;
                        MainWindow.mainWindow.ManualCalMarkPopup.IsOpen = true;
                    }));
                    //Thread.Sleep(50);
                    global.ManualCalMarkEvent.WaitOne();
                    if (global.ManualOK)
                    {
                        int err = 0;
                        if (global.CurrPlat.PlatName == 1)
                        {
                            float curposX = 0, curposY = 0;
                            global.motion.GetPosition(global.LCut.AxisX, ref curposX, ref err);
                            global.motion.GetPosition(global.LCut.AxisY, ref curposY, ref err);
                            switch (Convert.ToInt32(markIndex))
                            {
                                case 1:
                                    global.leftParameter.CurMarkPoint1.X = curposX;
                                    global.leftParameter.CurMarkPoint1.Y = curposY;
                                    break;
                                case 2:
                                    global.leftParameter.CurMarkPoint2.X = curposX;
                                    global.leftParameter.CurMarkPoint2.Y = curposY;
                                    if (!global.leftParameter.FoolProofParaPosition)
                                    {
                                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                        {
                                            global.cameraTwo.ExposureTime = global.leftParameter.LightFunction4;
                                        }
                                        else
                                        {
                                            global.cameraOne.ExposureTime = global.leftParameter.LightFunction4;
                                        }
                                    }
                                    break;
                                case 3:
                                    global.LCut.MarkSearch = true;
                                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                    {
                                        global.cameraTwo.ExposureTime = global.leftParameter.LightFunction4;
                                    }
                                    else
                                    {
                                        global.cameraOne.ExposureTime = global.leftParameter.LightFunction4;
                                    }
                                    break;
                            }


                            System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                canvas.IsEnabled = false;
                            }));
                            Common.Common.WriteMessage(false, ThisFile, "CheckMark", (int)SystemErr.Err_CutTask_FIND_MARK_FAIL, Lang.T("->运行:-->MARK点查找失败,手动查找MARK"));
                            Common.Common.WriteMessage(false, ThisFile, "CheckMark", (int)0, Lang.F("已手动修正左平台MARK点{0}", markIndex));
                        }
                        else
                        {
                            float curposX = 0, curposY = 0;
                            global.motion.GetPosition(global.RCut.AxisX, ref curposX, ref err);
                            global.motion.GetPosition(global.RCut.AxisY, ref curposY, ref err);
                            switch (markIndex)
                            {
                                case 1:
                                    global.rightParameter.CurMarkPoint1.X = curposX;
                                    global.rightParameter.CurMarkPoint1.Y = curposY;
                                    break;
                                case 2:
                                    global.rightParameter.CurMarkPoint2.X = curposX;
                                    global.rightParameter.CurMarkPoint2.Y = curposY;
                                    if (!global.rightParameter.FoolProofParaPosition)
                                    {
                                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                        {
                                            global.cameraTwo.ExposureTime = global.rightParameter.LightFunction4;
                                        }
                                        else
                                        {
                                            global.cameraOne.ExposureTime = global.rightParameter.LightFunction4;
                                        }
                                    }
                                    break;
                                case 3:
                                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                    {
                                        global.cameraTwo.ExposureTime = global.rightParameter.LightFunction4;
                                    }
                                    else
                                    {
                                        global.cameraOne.ExposureTime = global.rightParameter.LightFunction4;
                                    }
                                    break;
                            }


                            System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                canvas.IsEnabled = false;
                            }));

                            Common.Common.WriteMessage(false, ThisFile, "CheckMark", (int)SystemErr.Err_CutTask_FIND_MARK_FAIL, Lang.T("->运行:-->MARK点查找失败,手动查找MARK"));
                            Common.Common.WriteMessage(false, ThisFile, "CheckMark", (int)0, Lang.F("已手动修正右平台MARK点{0}", markIndex));
                        }
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(msg))
                            msg = Lang.T("Mark1点寻找失败！");
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
                return false;
            }
            
        }

        private void Btn_CopySectionData_Click(object sender, RoutedEventArgs e)
        {
            //try
            //{
            //    MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["COPY_FIRST_GROUP_CUTTING_DATA"] as string, MessageButton.YesNo, MessageLevel.None);
            //    if (r.Type == ResultType.Yes)
            //    //if (MessageBox.Show(System.Windows.Application.Current.Resources["COPY_FIRST_GROUP_CUTTING_DATA"] as string, "Information", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
            //    {
            //        if (MSINDEX == 0)
            //        {
            //            ds[0] = dt.Copy();
            //        }
            //        for (int i = 1; i < Workpiece; i++)
            //        {
            //            ds[i] = ds[0].Copy();
            //        }
            //        dt = ds[MSINDEX];
            //        RefreshDataGridFun();
            //    }
            //}
            //catch { }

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
                        RefreshDataGridFun();
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        for (int i = 0; i < global.rightParameter.Workpiece; i++)
                        {
                            ds[i] = ds[MSINDEX].Copy();
                        }
                        global.rightParameter.dt = ds[MSINDEX];
                        RefreshDataGridFun();
                    }
                }
            }
            catch { }
        }


        private int OldPathType = 0;
        private bool[] KEYPRESS = new bool[8] { true, true, true, true, true, true, true, true };
        private bool[] CTIME = new bool[8] { true, true, true, true, true, true, true, true };
        private DateTime[] dtPress = new DateTime[8];
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            //if (global.isMouseMoving)
            //{
            //    return;
            //}
            //global.isKeyPressing = true;

            global.CameraCanvasClick = true;
            DisableCameraPopup();

            Cb_PlungeCutCheck.Focusable = false;
            Cb_BackCutCheck.Focusable = false;
            Cb_Return.Focusable = false;
            Cb_Again.Focusable = false;
            Cb_VisionCutCheck.Focusable = false;
            Bt_CutVision.Focusable = false;
            DataGrid.Focusable = false;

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

                e.Handled = true;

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

                                if (EnableCursor)
                                {
                                    System.Windows.Point point = GetMousePos();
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
                                PathTypeStep++;

                                string pattern = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck.IsChecked, (bool)Cb_BackCutCheck.IsChecked,
                                 (bool)Cb_Return.IsChecked, (bool)Cb_Again.IsChecked, (bool)Cb_VisionCutCheck.IsChecked);

                                int angle = 0;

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
                                                float y = Convert.ToSingle(dt.Rows[dt.Rows.Count - 1][4]);
                                                if (global.systemParameter.BottomToTop && (y < pointF.Y))
                                                {
                                                    DeletePath(dt.Rows.Count - 1);
                                                    //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.None);
                                                    this.Focusable = true;
                                                    return;
                                                }

                                                if (global.systemParameter.TopToBottom && (y > pointF.Y))
                                                {
                                                    DeletePath(dt.Rows.Count - 1);
                                                    //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.None);
                                                    this.Focusable = true;
                                                    return;
                                                }
                                            }

                                            float x = Convert.ToSingle(dt.Rows[dt.Rows.Count - 1][3]);
                                            if (Math.Abs(x - pointF.X) > 2)
                                            {
                                                DeletePath(dt.Rows.Count - 1);
                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点X轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.None);
                                                this.Focusable = true;
                                                return;
                                            }


                                            //if (global.systemParameter.spindlesType == SpindlesType.Saw)
                                            //{
                                            //    float Y = Convert.ToSingle(dt.Rows[dt.Rows.Count - 1][4]);
                                            //    if (Math.Abs(Y - pointF.Y) > 2)
                                            //    {
                                            //        DeletePath(dt.Rows.Count - 1);
                                            //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                            //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.None);
                                            //        this.Focusable = true;
                                            //        return;
                                            //    }
                                            //}
                                            //else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                                            //{
                                            //    float x = Convert.ToSingle(dt.Rows[dt.Rows.Count - 1][3]);
                                            //    if (Math.Abs(x - pointF.X) > 2)
                                            //    {
                                            //        DeletePath(dt.Rows.Count - 1);
                                            //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                                            //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.None);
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
                                                float x = Convert.ToSingle(dt.Rows[dt.Rows.Count - 1][3]);

                                                if (global.systemParameter.LeftToRight && (x > pointF.X))
                                                {
                                                    //删除当前错误记录
                                                    DeletePath(dt.Rows.Count - 1);
                                                    //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.None);
                                                    this.Focusable = true;
                                                    return;
                                                }

                                                if (global.systemParameter.RightToLeft && (x < pointF.X))
                                                {
                                                    //删除当前错误记录
                                                    DeletePath(dt.Rows.Count - 1);
                                                    //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.None);
                                                    this.Focusable = true;
                                                    return;
                                                }
                                            }

                                            float Y = Convert.ToSingle(dt.Rows[dt.Rows.Count - 1][4]);
                                            if (Math.Abs(Y - pointF.Y) > 2)
                                            {
                                                DeletePath(dt.Rows.Count - 1);
                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点Y轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.None);
                                                this.Focusable = true;
                                                return;
                                            }


                                            //if (global.systemParameter.spindlesType == SpindlesType.Saw)
                                            //{
                                            //    float x = Convert.ToSingle(dt.Rows[dt.Rows.Count - 1][3]);
                                            //    if (Math.Abs(x - pointF.X) > 2)
                                            //    {
                                            //        DeletePath(dt.Rows.Count - 1);
                                            //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                                            //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.None);
                                            //        this.Focusable = true;
                                            //        return;
                                            //    }
                                            //}
                                            //else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                                            //{
                                            //    float Y = Convert.ToSingle(dt.Rows[dt.Rows.Count - 1][4]);
                                            //    if (Math.Abs(Y - pointF.Y) > 2)
                                            //    {
                                            //        DeletePath(dt.Rows.Count - 1);
                                            //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                            //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.None);
                                            //        this.Focusable = true;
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

                                AddPathDataFun(pointF, PathType, PathTypeStep, pattern, angle, cutter);

                                DeletePath1();
                                ZIndex = 0;
                                DrawPath1();
                            }
                            catch { }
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
                                            dt.Rows[InsertPos - 1][3] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][4] = pointF.Y.ToString("f3");
                                        }
                                        else
                                        {
                                            dt.Rows[InsertPos - 1][7] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][8] = pointF.Y.ToString("f3");
                                            int angle = 0;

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
                                                            float y = Convert.ToSingle(dt.Rows[InsertPos - 1][4]);
                                                            if (global.systemParameter.BottomToTop && (y < pointF.Y))
                                                            {
                                                                DeletePath(InsertPos - 1);
                                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.None);
                                                                Btn_Program2_Click(sender, e);
                                                                return;
                                                            }

                                                            if (global.systemParameter.TopToBottom && (y > pointF.Y))
                                                            {
                                                                DeletePath(InsertPos - 1);
                                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.None);
                                                                Btn_Program2_Click(sender, e);
                                                                return;
                                                            }
                                                        }

                                                        float x = Convert.ToSingle(dt.Rows[InsertPos - 1][3]);
                                                        if (Math.Abs(x - pointF.X) > 2)
                                                        {
                                                            DeletePath(InsertPos - 1);
                                                            //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                                                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点X轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.None);
                                                            Btn_Program2_Click(sender, e);
                                                            return;
                                                        }

                                                        //if (global.systemParameter.spindlesType == SpindlesType.Saw)
                                                        //{
                                                        //    float Y = Convert.ToSingle(dt.Rows[InsertPos - 1][4]);
                                                        //    if (Math.Abs(Y - pointF.Y) > 2)
                                                        //    {
                                                        //        DeletePath(InsertPos - 1);
                                                        //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                                        //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.None);
                                                        //        Btn_Program2_Click(sender, e);
                                                        //        return;
                                                        //    }
                                                        //}
                                                        //else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                                                        //{
                                                        //    float x = Convert.ToSingle(dt.Rows[InsertPos - 1][3]);
                                                        //    if (Math.Abs(x - pointF.X) > 2)
                                                        //    {
                                                        //        DeletePath(InsertPos - 1);
                                                        //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                                                        //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.None);
                                                        //        Btn_Program2_Click(sender, e);
                                                        //        return;
                                                        //    }
                                                        //}
                                                    }
                                                    else
                                                    {
                                                        //判断切割方向
                                                        if (global.systemParameter.CuttingDirection)
                                                        {
                                                            float x = Convert.ToSingle(dt.Rows[InsertPos - 1][3]);

                                                            if (global.systemParameter.LeftToRight && (x > pointF.X))
                                                            {
                                                                //删除当前错误记录
                                                                DeletePath(InsertPos - 1);
                                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.None);
                                                                Btn_Program2_Click(sender, e);
                                                                return;
                                                            }

                                                            if (global.systemParameter.RightToLeft && (x < pointF.X))
                                                            {
                                                                //删除当前错误记录
                                                                DeletePath(InsertPos - 1);
                                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.None);
                                                                Btn_Program2_Click(sender, e);
                                                                return;
                                                            }
                                                        }

                                                        float Y = Convert.ToSingle(dt.Rows[InsertPos - 1][4]);
                                                        if (Math.Abs(Y - pointF.Y) > 2)
                                                        {
                                                            DeletePath(InsertPos - 1);
                                                            //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点Y轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.None);
                                                            Btn_Program2_Click(sender, e);
                                                            return;
                                                        }


                                                        //if (global.systemParameter.spindlesType == SpindlesType.Saw)
                                                        //{
                                                        //    float x = Convert.ToSingle(dt.Rows[InsertPos - 1][3]);
                                                        //    if (Math.Abs(x - pointF.X) > 2)
                                                        //    {
                                                        //        DeletePath(InsertPos - 1);
                                                        //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                                                        //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.None);
                                                        //        Btn_Program2_Click(sender, e);
                                                        //        return;
                                                        //    }
                                                        //}
                                                        //else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                                                        //{
                                                        //    float Y = Convert.ToSingle(dt.Rows[InsertPos - 1][4]);
                                                        //    if (Math.Abs(Y - pointF.Y) > 2)
                                                        //    {
                                                        //        DeletePath(InsertPos - 1);
                                                        //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                                        //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.None);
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
                                            dt.Rows[InsertPos - 1][3] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][4] = pointF.Y.ToString("f3");
                                            Btn_Program2_Click(sender, e);
                                        }
                                        break;
                                    case 3:
                                        if (PathTypeStep == 1)
                                        {
                                            dt.Rows[InsertPos - 1][3] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][4] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 2)
                                        {

                                            dt.Rows[InsertPos - 1][7] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][8] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 3)
                                        {
                                            dt.Rows[InsertPos][3] = dt.Rows[InsertPos - 1][7];
                                            dt.Rows[InsertPos][4] = dt.Rows[InsertPos - 1][8];
                                            dt.Rows[InsertPos][7] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos][8] = pointF.Y.ToString("f3");
                                            Btn_Program2_Click(sender, e);
                                        }
                                        break;
                                    case 4:
                                        if (PathTypeStep == 1)
                                        {
                                            dt.Rows[InsertPos - 1][3] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][4] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 2)
                                        {

                                            dt.Rows[InsertPos - 1][5] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][6] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 3)
                                        {

                                            dt.Rows[InsertPos - 1][7] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][8] = pointF.Y.ToString("f3");
                                            Btn_Program2_Click(sender, e);
                                        }
                                        break;
                                    case 5:
                                        if (PathTypeStep == 1)
                                        {
                                            dt.Rows[InsertPos - 1][3] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][4] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 2)
                                        {

                                            dt.Rows[InsertPos - 1][5] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][6] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 3)
                                        {

                                            dt.Rows[InsertPos - 1][7] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][8] = pointF.Y.ToString("f3");
                                            Btn_Program2_Click(sender, e);
                                        }
                                        break;
                                    case 6:
                                        if (PathTypeStep == 1)
                                        {
                                            dt.Rows[InsertPos - 1][3] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][4] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 2)
                                        {

                                            dt.Rows[InsertPos - 1][7] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][8] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 3)
                                        {
                                            dt.Rows[InsertPos][3] = dt.Rows[InsertPos - 1][7];
                                            dt.Rows[InsertPos][4] = dt.Rows[InsertPos - 1][8];
                                            dt.Rows[InsertPos][7] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos][8] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 4)
                                        {
                                            dt.Rows[InsertPos + 1][3] = dt.Rows[InsertPos][7];
                                            dt.Rows[InsertPos + 1][4] = dt.Rows[InsertPos][8];
                                            dt.Rows[InsertPos + 1][7] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos + 1][8] = pointF.Y.ToString("f3");
                                            Btn_Program2_Click(sender, e);
                                        }
                                        break;
                                }
                            }
                            catch { }
                            RefreshDataGridFun();
                            DeletePath1();
                            ZIndex = 0;
                            DrawPath1();
                            break;
                        case 6:
                            global.leftParameter.KeySt = 1;
                            break;
                        case 8:
                        case 9:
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
                    switch (global.rightParameter.BtSt)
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

                                if (EnableCursor)
                                {
                                    System.Windows.Point point = GetMousePos();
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
                                PathTypeStep++;

                                string pattern = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck.IsChecked, (bool)Cb_BackCutCheck.IsChecked,
                                                (bool)Cb_Return.IsChecked, (bool)Cb_Again.IsChecked, (bool)Cb_VisionCutCheck.IsChecked);
                                int angle = 0;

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
                                                float y = Convert.ToSingle(dt.Rows[dt.Rows.Count - 1][4]);
                                                if (global.systemParameter.BottomToTop && (y < pointF.Y))
                                                {
                                                    DeletePath(dt.Rows.Count - 1);
                                                    //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.None);
                                                    return;
                                                }

                                                if (global.systemParameter.TopToBottom && (y > pointF.Y))
                                                {
                                                    DeletePath(dt.Rows.Count - 1);
                                                    //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.None);
                                                    return;
                                                }
                                            }

                                            float x = Convert.ToSingle(dt.Rows[dt.Rows.Count - 1][3]);
                                            if (Math.Abs(x - pointF.X) > 2)
                                            {
                                                DeletePath(dt.Rows.Count - 1);
                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点X轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.None);
                                                return;
                                            }

                                            //if (global.systemParameter.spindlesType == SpindlesType.Saw)
                                            //{
                                            //    float Y = Convert.ToSingle(dt.Rows[dt.Rows.Count - 1][4]);
                                            //    if (Math.Abs(Y - pointF.Y) > 2)
                                            //    {
                                            //        DeletePath(dt.Rows.Count - 1);
                                            //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                            //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.None);
                                            //        return;
                                            //    }
                                            //}
                                            //else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                                            //{
                                            //    float x = Convert.ToSingle(dt.Rows[dt.Rows.Count - 1][3]);
                                            //    if (Math.Abs(x - pointF.X) > 2)
                                            //    {
                                            //        DeletePath(dt.Rows.Count - 1);
                                            //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                                            //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.None);
                                            //        return;
                                            //    }
                                            //}
                                        }
                                        else
                                        {
                                            if (global.systemParameter.CuttingDirection)
                                            {
                                                float x = Convert.ToSingle(dt.Rows[dt.Rows.Count - 1][3]);
                                                if (global.systemParameter.LeftToRight && (x > pointF.X))
                                                {
                                                    //删除当前错误记录
                                                    DeletePath(dt.Rows.Count - 1);
                                                    //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.None);
                                                    return;
                                                }

                                                if (global.systemParameter.RightToLeft && (x < pointF.X))
                                                {
                                                    //删除当前错误记录
                                                    DeletePath(dt.Rows.Count - 1);
                                                    //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.None);
                                                    return;
                                                }
                                            }

                                            float Y = Convert.ToSingle(dt.Rows[dt.Rows.Count - 1][4]);
                                            if (Math.Abs(Y - pointF.Y) > 2)
                                            {
                                                DeletePath(dt.Rows.Count - 1);
                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点Y轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.None);
                                                return;
                                            }

                                            //if (global.systemParameter.spindlesType == SpindlesType.Saw)
                                            //{
                                            //    float x = Convert.ToSingle(dt.Rows[dt.Rows.Count - 1][3]);
                                            //    if (Math.Abs(x - pointF.X) > 2)
                                            //    {
                                            //        DeletePath(dt.Rows.Count - 1);
                                            //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                                            //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.None);
                                            //        return;
                                            //    }
                                            //}
                                            //else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                                            //{
                                            //    float Y = Convert.ToSingle(dt.Rows[dt.Rows.Count - 1][4]);
                                            //    if (Math.Abs(Y - pointF.Y) > 2)
                                            //    {
                                            //        DeletePath(dt.Rows.Count - 1);
                                            //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                            //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.None);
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

                                AddPathDataFun(pointF, PathType, PathTypeStep, pattern, angle, cutter);

                                DeletePath1();
                                ZIndex = 0;
                                DrawPath1();
                            }
                            catch { }
                            break;
                        case 2:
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
                                            dt.Rows[InsertPos - 1][3] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][4] = pointF.Y.ToString("f3");
                                        }
                                        else
                                        {
                                            dt.Rows[InsertPos - 1][7] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][8] = pointF.Y.ToString("f3");
                                            int angle = 0;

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
                                                            float y = Convert.ToSingle(dt.Rows[InsertPos - 1][4]);
                                                            if (global.systemParameter.BottomToTop && (y < pointF.Y))
                                                            {
                                                                DeletePath(InsertPos - 1);
                                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.None);
                                                                Btn_Program2_Click(sender, e);
                                                                return;
                                                            }

                                                            if (global.systemParameter.TopToBottom && (y > pointF.Y))
                                                            {
                                                                DeletePath(InsertPos - 1);
                                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.None);
                                                                Btn_Program2_Click(sender, e);
                                                                return;
                                                            }
                                                        }

                                                        float x = Convert.ToSingle(dt.Rows[InsertPos - 1][3]);
                                                        if (Math.Abs(x - pointF.X) > 2)
                                                        {
                                                            DeletePath(InsertPos - 1);
                                                            //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                                                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点X轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.None);
                                                            Btn_Program2_Click(sender, e);
                                                            return;
                                                        }

                                                        //if (global.systemParameter.spindlesType == SpindlesType.Saw)
                                                        //{
                                                        //    float Y = Convert.ToSingle(dt.Rows[InsertPos - 1][4]);
                                                        //    if (Math.Abs(Y - pointF.Y) > 2)
                                                        //    {
                                                        //        DeletePath(InsertPos - 1);
                                                        //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                                        //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.None);
                                                        //        Btn_Program2_Click(sender, e);
                                                        //        return;
                                                        //    }
                                                        //}
                                                        //else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                                                        //{
                                                        //    float x = Convert.ToSingle(dt.Rows[InsertPos - 1][3]);
                                                        //    if (Math.Abs(x - pointF.X) > 2)
                                                        //    {
                                                        //        DeletePath(InsertPos - 1);
                                                        //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                                                        //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.None);
                                                        //        Btn_Program2_Click(sender, e);
                                                        //        return;
                                                        //    }
                                                        //}
                                                    }
                                                    else
                                                    {

                                                        if (global.systemParameter.CuttingDirection)
                                                        {
                                                            float x = Convert.ToSingle(dt.Rows[InsertPos - 1][3]);
                                                            if (global.systemParameter.LeftToRight && (x > pointF.X))
                                                            {
                                                                //删除当前错误记录
                                                                DeletePath(InsertPos - 1);
                                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.None);
                                                                Btn_Program2_Click(sender, e);
                                                                return;
                                                            }

                                                            if (global.systemParameter.RightToLeft && (x < pointF.X))
                                                            {
                                                                //删除当前错误记录
                                                                DeletePath(InsertPos - 1);
                                                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.None);
                                                                Btn_Program2_Click(sender, e);
                                                                return;
                                                            }
                                                        }

                                                        float Y = Convert.ToSingle(dt.Rows[InsertPos - 1][4]);
                                                        if (Math.Abs(Y - pointF.Y) > 2)
                                                        {
                                                            DeletePath(InsertPos - 1);
                                                            //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点Y轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.None);
                                                            Btn_Program2_Click(sender, e);
                                                            return;
                                                        }

                                                        //if (global.systemParameter.spindlesType == SpindlesType.Saw)
                                                        //{
                                                        //    float x = Convert.ToSingle(dt.Rows[InsertPos - 1][3]);
                                                        //    if (Math.Abs(x - pointF.X) > 2)
                                                        //    {
                                                        //        DeletePath(InsertPos - 1);
                                                        //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                                                        //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.None);
                                                        //        Btn_Program2_Click(sender, e);
                                                        //        return;
                                                        //    }
                                                        //}
                                                        //else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                                                        //{
                                                        //    float Y = Convert.ToSingle(dt.Rows[InsertPos - 1][4]);
                                                        //    if (Math.Abs(Y - pointF.Y) > 2)
                                                        //    {
                                                        //        DeletePath(InsertPos - 1);
                                                        //        //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                                                        //        Seprays.Core.Control.MessageWindow.ShowDialog(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string, MessageButton.Yes, MessageLevel.None);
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
                                            dt.Rows[InsertPos - 1][3] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][4] = pointF.Y.ToString("f3");
                                            Btn_Program2_Click(sender, e);
                                        }
                                        break;
                                    case 3:
                                        if (PathTypeStep == 1)
                                        {
                                            dt.Rows[InsertPos - 1][3] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][4] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 2)
                                        {

                                            dt.Rows[InsertPos - 1][7] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][8] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 3)
                                        {
                                            dt.Rows[InsertPos][3] = dt.Rows[InsertPos - 1][7];
                                            dt.Rows[InsertPos][4] = dt.Rows[InsertPos - 1][8];
                                            dt.Rows[InsertPos][7] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos][8] = pointF.Y.ToString("f3");
                                            Btn_Program2_Click(sender, e);
                                        }
                                        break;
                                    case 4:
                                        if (PathTypeStep == 1)
                                        {
                                            dt.Rows[InsertPos - 1][3] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][4] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 2)
                                        {

                                            dt.Rows[InsertPos - 1][5] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][6] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 3)
                                        {

                                            dt.Rows[InsertPos - 1][7] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][8] = pointF.Y.ToString("f3");
                                            Btn_Program2_Click(sender, e);
                                        }
                                        break;
                                    case 5:
                                        if (PathTypeStep == 1)
                                        {
                                            dt.Rows[InsertPos - 1][3] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][4] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 2)
                                        {

                                            dt.Rows[InsertPos - 1][5] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][6] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 3)
                                        {

                                            dt.Rows[InsertPos - 1][7] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][8] = pointF.Y.ToString("f3");
                                            Btn_Program2_Click(sender, e);
                                        }
                                        break;
                                    case 6:
                                        if (PathTypeStep == 1)
                                        {
                                            dt.Rows[InsertPos - 1][3] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][4] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 2)
                                        {

                                            dt.Rows[InsertPos - 1][7] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos - 1][8] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 3)
                                        {
                                            dt.Rows[InsertPos][3] = dt.Rows[InsertPos - 1][7];
                                            dt.Rows[InsertPos][4] = dt.Rows[InsertPos - 1][8];
                                            dt.Rows[InsertPos][7] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos][8] = pointF.Y.ToString("f3");
                                        }
                                        else if (PathTypeStep == 4)
                                        {
                                            dt.Rows[InsertPos + 1][3] = dt.Rows[InsertPos][7];
                                            dt.Rows[InsertPos + 1][4] = dt.Rows[InsertPos][8];
                                            dt.Rows[InsertPos + 1][7] = pointF.X.ToString("f3");
                                            dt.Rows[InsertPos + 1][8] = pointF.Y.ToString("f3");
                                            Btn_Program2_Click(sender, e);
                                        }
                                        break;
                                }
                            }
                            catch { }
                            RefreshDataGridFun();
                            DeletePath1();
                            ZIndex = 0;
                            DrawPath1();
                            break;
                        case 6:
                            global.rightParameter.KeySt = 1;
                            break;
                        case 8:
                        case 9:
                            global.rightParameter.KeySt = 1;
                            break;
                    }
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
                            }                        }
                        catch
                        {
                            //MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Z轴异常！\r\n请检查参数。"), MessageButton.Yes, MessageLevel.Error);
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
                            }                        }
                        catch
                        {
                            //MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Z轴异常！\r\n请检查参数。"), MessageButton.Yes, MessageLevel.Error);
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
                                parameter.speed = 2f;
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
            }
            else if (e.Key == Key.Down && Keyboard.Modifiers == ModifierKeys.Shift)
            {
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
                                parameter.speed = 2f;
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
            }
            else if (e.Key == Key.Left)
            {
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

                            if (global.motion.Handle != (IntPtr)0)
                            {
                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 0.5f;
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
                                }                            }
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

                            if (global.motion.Handle != (IntPtr)0)
                            {
                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 0.5f;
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
                                }                            }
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
            //if (stopScanFlag)
            //{
            //    return;
            //}

            int err = 0;
            if (stopScanFlag)
            {
                DataGrid.IsEnabled = false;
            }
            else
            {
                DataGrid.IsEnabled = true;
            }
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
            else if ((e.Key == Key.Left || e.Key == Key.LeftShift)/* && !KEYPRESS[4]*/)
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
            else if ((e.Key == Key.Right || e.Key == Key.RightShift)/* && !KEYPRESS[5]*/)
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

        private void OnTimedEvent1(Object source, System.Timers.ElapsedEventArgs e)
        {
            Dispatcher.Invoke(new Action(() =>
            {
                CopyInfoPopup.IsOpen = false;
            }));
        }

        private void OnTimedEvent(Object source, System.Timers.ElapsedEventArgs e)
        {
            Dispatcher.Invoke(new Action(() =>
            {
                rect.Visibility = Visibility.Hidden;
            }));
        }
        public void RefreshDataGridPos(int PathIndex, int ColIndex)
        {
            try
            {
                DataGrid.SelectedCells.Clear();
                //RightDataGrid.Focus();
                DataGrid.CurrentCell = new DataGridCellInfo(DataGrid.Items[PathIndex], DataGrid.Columns[ColIndex]);
                DataGridCellInfo CurrentCell1 = new DataGridCellInfo(DataGrid.Items[PathIndex], DataGrid.Columns[ColIndex + 1]);
                //RightDataGrid.CurrentCell = new DataGridCellInfo(RightDataGrid.CurrentCell.Item, RightDataGrid.Columns[3]);
                DataGrid.SelectedCells.Add(DataGrid.CurrentCell);
                DataGrid.SelectedCells.Add(CurrentCell1);
                for (int i = 0; i < DataGrid.Items.Count; i++)
                {
                    if (i == PathIndex)
                    {
                        var row = DataGrid.ItemContainerGenerator.ContainerFromItem(DataGrid.Items[PathIndex]) as DataGridRow;
                        if (row != null)
                            row.Background = new SolidColorBrush(Colors.Yellow);
                    }
                    else
                    {
                        var row = DataGrid.ItemContainerGenerator.ContainerFromItem(DataGrid.Items[i]) as DataGridRow;
                        if (row != null)
                            row.Background = new SolidColorBrush(Colors.White);
                    }
                }
                this.DataGrid.ScrollIntoView(DataGrid.Items[PathIndex]);
                for (int i = 0; i < canvas1.Children.Count; i++)
                {
                    Shape shape = null;
                    switch (canvas1.Children[i].GetType().Name)
                    {
                        case "Line":
                            shape = (Line)canvas1.Children[i];
                            break;
                        case "Ellipse":
                            shape = (Ellipse)canvas1.Children[i];
                            break;
                        case "Path":
                            shape = (System.Windows.Shapes.Path)canvas1.Children[i];
                            break;
                    }
                    if (shape != null && shape.Name == "TYPES" + PathIndex.ToString() + "S" + dt.Rows[PathIndex][11].ToString())
                    {
                        shape.Stroke = System.Windows.Media.Brushes.Blue;
                        string[] t = shape.Name.Split('S');
                        if (t.Length >= 3 && t[2] == "2")
                            shape.Fill = System.Windows.Media.Brushes.Blue;
                    }
                    else if (shape != null)
                    {
                        shape.Stroke = System.Windows.Media.Brushes.Yellow;
                        string[] t = shape.Name.Split('S');
                        if (t.Length >= 3 && t[2] == "2")
                            shape.Fill = System.Windows.Media.Brushes.Yellow;
                    }
                }
            }
            catch { }
        }
        //public bool CompareObj(LRParam obj1, LRParam obj2)
        //{
        //    // If comparison object is null or is a different type, no further comparisons are necessary...
        //    if (obj1 == null || obj2 == null || obj1.GetType() != obj2.GetType())
        //    {
        //        return false;
        //    }

        //    // Compare objects using byte arrays...
        //    using (MemoryStream memStream = new MemoryStream())
        //    {
        //        BinaryFormatter binaryFormatter = new BinaryFormatter(null, new StreamingContext(StreamingContextStates.Clone));

        //        // Get byte array of"this" object...
        //        binaryFormatter.Serialize(memStream, obj1);
        //        byte[] b1 = memStream.ToArray();

        //        // Get byte array of object to be compared...
        //        memStream.SetLength(0);
        //        binaryFormatter.Serialize(memStream, obj2);
        //        byte[] b2 = memStream.ToArray();

        //        // Compare array sizes. If equal, no further comparisons are necessary...
        //        if (b1.Length != b2.Length)
        //            return false;

        //        // If sizes are equal, compare each byte while inequality is not found...
        //        for (int i = 0; i < b1.Length; i++)
        //        {
        //            if (b1[i] != b2[i])
        //                return false;
        //        }
        //    }

        //    return true;
        //}
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {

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

        //private void AddPathDataFun(PointF pointF, int PathType, int PathTypeStep, string pattern, int angle, int cutter)
        //{
        //    try
        //    {
        //        switch (PathType)
        //        {
        //            case 1:
        //                if (PathTypeStep == 1)
        //                {
        //                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), System.Windows.Application.Current.Resources["LINE"] as string, pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), PathType, angle, cutter);

        //                }
        //                else
        //                {
        //                    dt.Rows[dt.Rows.Count - 1][7] = pointF.X.ToString("f3");
        //                    dt.Rows[dt.Rows.Count - 1][8] = pointF.Y.ToString("f3");
        //                }
        //                break;
        //            case 2:
        //                if (PathTypeStep == 1)
        //                {
        //                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), System.Windows.Application.Current.Resources["POINT"] as string, pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), PathType, angle, cutter);
        //                }
        //                break;
        //            case 3:
        //                if (PathTypeStep == 1)
        //                {
        //                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), System.Windows.Application.Current.Resources["L_TYPE_1"] as string, pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), 31, angle, cutter);
        //                }
        //                else if (PathTypeStep == 2)
        //                {
        //                    dt.Rows[dt.Rows.Count - 1][7] = pointF.X.ToString("f3");
        //                    dt.Rows[dt.Rows.Count - 1][8] = pointF.Y.ToString("f3");
        //                }
        //                else if (PathTypeStep == 3)
        //                {
        //                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), System.Windows.Application.Current.Resources["L_TYPE_2"] as string, pattern, dt.Rows[dt.Rows.Count - 1][7], dt.Rows[dt.Rows.Count - 1][8], "", "", pointF.X.ToString("f3"), pointF.Y.ToString("f3"), global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), 32, angle, cutter);
        //                }
        //                break;
        //            case 4:
        //                if (PathTypeStep == 1)
        //                {
        //                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), System.Windows.Application.Current.Resources["ARC"] as string, pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), PathType, angle, cutter);
        //                }
        //                else if (PathTypeStep == 2)
        //                {
        //                    dt.Rows[dt.Rows.Count - 1][5] = pointF.X.ToString("f3");
        //                    dt.Rows[dt.Rows.Count - 1][6] = pointF.Y.ToString("f3");
        //                }
        //                else if (PathTypeStep == 3)
        //                {
        //                    dt.Rows[dt.Rows.Count - 1][7] = pointF.X.ToString("f3");
        //                    dt.Rows[dt.Rows.Count - 1][8] = pointF.Y.ToString("f3");
        //                }
        //                break;
        //            case 5:
        //                if (PathTypeStep == 1)
        //                {
        //                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), System.Windows.Application.Current.Resources["CIRCLE"] as string, pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), PathType, angle, cutter);
        //                }
        //                else if (PathTypeStep == 2)
        //                {
        //                    dt.Rows[dt.Rows.Count - 1][5] = pointF.X.ToString("f3");
        //                    dt.Rows[dt.Rows.Count - 1][6] = pointF.Y.ToString("f3");
        //                }
        //                else if (PathTypeStep == 3)
        //                {
        //                    dt.Rows[dt.Rows.Count - 1][7] = pointF.X.ToString("f3");
        //                    dt.Rows[dt.Rows.Count - 1][8] = pointF.Y.ToString("f3");
        //                }
        //                break;
        //            case 6:
        //                if (PathTypeStep == 1)
        //                {
        //                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), System.Windows.Application.Current.Resources["U_TYPE_1"] as string, pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), 61, angle, cutter);
        //                }
        //                else if (PathTypeStep == 2)
        //                {
        //                    dt.Rows[dt.Rows.Count - 1][7] = pointF.X.ToString("f3");
        //                    dt.Rows[dt.Rows.Count - 1][8] = pointF.Y.ToString("f3");
        //                }
        //                else if (PathTypeStep == 3)
        //                {
        //                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), System.Windows.Application.Current.Resources["U_TYPE_2"] as string, pattern, dt.Rows[dt.Rows.Count - 1][7], dt.Rows[dt.Rows.Count - 1][8], "", "", pointF.X.ToString("f3"), pointF.Y.ToString("f3"), global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), 62, angle, cutter);
        //                }
        //                else if (PathTypeStep == 4)
        //                {
        //                    dt.Rows.Add((dt.Rows.Count + 1).ToString(), System.Windows.Application.Current.Resources["U_TYPE_3"] as string, pattern, dt.Rows[dt.Rows.Count - 1][7], dt.Rows[dt.Rows.Count - 1][8], "", "", pointF.X.ToString("f3"), pointF.Y.ToString("f3"), global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), 63, angle, cutter);
        //                }
        //                break;
        //        }
        //        this.DataGrid.ItemsSource = dt.DefaultView;
        //        this.DataGrid.UpdateLayout();
        //        this.DataGrid.ScrollIntoView(this.DataGrid.Items[dt.Rows.Count - 1]);
        //    }
        //    catch { }

        //}

        private void AddPathDataFun(PointF pointF, int PathType, int PathTypeStep, string pattern, int angle, int cutter)
        {
            switch (PathType)
            {
                case 1:
                    if (PathTypeStep == 1)
                    {

                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("线"), pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), PathType, angle, cutter, "", false, false);

                    }
                    else
                    {
                        dt.Rows[dt.Rows.Count - 1][7] = pointF.X.ToString("f3");
                        dt.Rows[dt.Rows.Count - 1][8] = pointF.Y.ToString("f3");
                    }
                    break;
                case 100:
                    if (PathTypeStep == 1)
                    {
                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("检测"), pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", "", "", PathType, "0", "100", Guid.NewGuid().ToString(), false, false);

                    }
                    break;
                case 2:
                    if (PathTypeStep == 1)
                    {

                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("点"), pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), PathType, angle, cutter, "", false, false);

                    }
                    break;
                case 3:
                    if (PathTypeStep == 1)
                    {
                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("L型1"), pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), 31, angle, cutter, "", false, false);
                    }
                    else if (PathTypeStep == 2)
                    {
                        dt.Rows[dt.Rows.Count - 1][7] = pointF.X.ToString("f3");
                        dt.Rows[dt.Rows.Count - 1][8] = pointF.Y.ToString("f3");
                    }
                    else if (PathTypeStep == 3)
                    {
                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("L型2"), pattern, dt.Rows[dt.Rows.Count - 1][7], dt.Rows[dt.Rows.Count - 1][8], "", "", pointF.X.ToString("f3"), pointF.Y.ToString("f3"), global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), 32, angle, cutter, "", false, false);
                    }
                    break;
                case 4:
                    if (PathTypeStep == 1)
                    {
                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("弧"), pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), PathType, angle, cutter);
                    }
                    else if (PathTypeStep == 2)
                    {
                        dt.Rows[dt.Rows.Count - 1][5] = pointF.X.ToString("f3");
                        dt.Rows[dt.Rows.Count - 1][6] = pointF.Y.ToString("f3");
                    }
                    else if (PathTypeStep == 3)
                    {
                        dt.Rows[dt.Rows.Count - 1][7] = pointF.X.ToString("f3");
                        dt.Rows[dt.Rows.Count - 1][8] = pointF.Y.ToString("f3");
                    }
                    break;
                case 5:
                    if (PathTypeStep == 1)
                    {
                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("圆"), pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), PathType, angle, cutter, "", false, false);
                    }
                    else if (PathTypeStep == 2)
                    {
                        dt.Rows[dt.Rows.Count - 1][5] = pointF.X.ToString("f3");
                        dt.Rows[dt.Rows.Count - 1][6] = pointF.Y.ToString("f3");
                    }
                    else if (PathTypeStep == 3)
                    {
                        dt.Rows[dt.Rows.Count - 1][7] = pointF.X.ToString("f3");
                        dt.Rows[dt.Rows.Count - 1][8] = pointF.Y.ToString("f3");
                    }
                    break;
                case 6:
                    if (PathTypeStep == 1)
                    {
                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("⨆型1"), pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), 61, angle, cutter, "", false, false);
                    }
                    else if (PathTypeStep == 2)
                    {
                        dt.Rows[dt.Rows.Count - 1][7] = pointF.X.ToString("f3");
                        dt.Rows[dt.Rows.Count - 1][8] = pointF.Y.ToString("f3");
                    }
                    else if (PathTypeStep == 3)
                    {
                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("⨆型2"), pattern, dt.Rows[dt.Rows.Count - 1][7], dt.Rows[dt.Rows.Count - 1][8], "", "", pointF.X.ToString("f3"), pointF.Y.ToString("f3"), global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), 62, angle, cutter, "", false, false);
                    }
                    else if (PathTypeStep == 4)
                    {
                        dt.Rows.Add((dt.Rows.Count + 1).ToString(), Lang.T("⨆型3"), pattern, dt.Rows[dt.Rows.Count - 1][7], dt.Rows[dt.Rows.Count - 1][8], "", "", pointF.X.ToString("f3"), pointF.Y.ToString("f3"), global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), 63, angle, cutter, "", false, false);
                    }
                    break;
            }
                this.Dispatcher.Invoke(new Action(() =>
                {
                    this.DataGrid.ItemsSource = dt.DefaultView;
                    this.DataGrid.UpdateLayout();
                    this.DataGrid.ScrollIntoView(this.DataGrid.Items[dt.Rows.Count - 1]);
                    RefreshDataGridPos(dt.Rows.Count - 1, 1);

                }));
            }
        public void RefreshDataGridPos(int PlatIndex, int PathIndex, int ColIndex)
        {
            try
            {
                if (PlatIndex == 1)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        DataGrid.SelectedCells.Clear();
                        DataGrid.CurrentCell = new DataGridCellInfo(DataGrid.Items[PathIndex], DataGrid.Columns[ColIndex]);
                        DataGridCellInfo CurrentCell1 = new DataGridCellInfo(DataGrid.Items[PathIndex], DataGrid.Columns[ColIndex + 1]);
                        DataGrid.SelectedCells.Add(DataGrid.CurrentCell);
                        DataGrid.SelectedCells.Add(CurrentCell1);
                        for (int i = 0; i < DataGrid.Items.Count; i++)
                        {
                            if (i == PathIndex)
                            {
                                var row = DataGrid.ItemContainerGenerator.ContainerFromItem(DataGrid.Items[PathIndex]) as DataGridRow;
                                if (row != null)
                                    row.Background = new SolidColorBrush(Colors.Yellow);
                            }
                            else
                            {
                                var row = DataGrid.ItemContainerGenerator.ContainerFromItem(DataGrid.Items[i]) as DataGridRow;
                                if (row != null)
                                    row.Background = new SolidColorBrush(Colors.White);
                            }
                        }
                        this.DataGrid.ScrollIntoView(DataGrid.Items[PathIndex]);
                    }));
                }
            
            }
            catch { }
        }
        public void Window_KeyDownUser(object sender, KeyEventArgs e)
        {
            Window_KeyDown(sender, e);
        }
        private async void LeftDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                //if (global.isKeyPressing)
                //{
                //    return;
                //}
                if (!IsUpZAxis(false)) return;
                PointF pointF = new PointF();
                PointF curPointF = new PointF();
                System.Windows.Point aP = e.GetPosition(this.DataGrid);
                IInputElement obj = this.DataGrid.InputHitTest(aP);
                DependencyObject target = obj as DependencyObject;
                int err = 0;
                bool ret = true;
                if (target != null && (target is TextBlock || target is Border) && aP.Y > this.DataGrid.ColumnHeaderHeight)
                {
                    System.Windows.Controls.DataGrid dg = sender as System.Windows.Controls.DataGrid;
                    var cell = dg.CurrentCell;//CurrentCell;
                    if (cell.Item != null && cell.Column != null)
                    {
                        int rowIndex = dg.Items.IndexOf(cell.Item);
                        int columnIndex = cell.Column.DisplayIndex;

                        if (!string.IsNullOrEmpty(dt.Rows[rowIndex][13].ToString()))
                        {
                            CutterType cutterModel = (CutterType)Convert.ToInt32(dt.Rows[rowIndex][13].ToString());
                            if (cutterModel == CutterType.Saw)
                            {
                                int angle = Convert.ToInt32(dt.Rows[rowIndex][12].ToString());
                                if (angle == 0)
                                {
                                    SetCursor(true, false);
                                    ret = global.LCut.AxisRRotateForUI(false, ref err);
                                    if (!ret)
                                    {
                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("R轴旋转异常，异常详细信息：") + Common.Common.GetErrDescription(err), MessageButton.Yes, MessageLevel.Warn);
                                        return;
                                    }
                                    if (global.systemParameter.spindlesType == SpindlesType.Saw)
                                    {
                                        this.Dispatcher.Invoke(new Action(() =>
                                        {
                                            Cb_AngleSelect.SelectedIndex = 0;
                                        }));
                                    }
                                }
                                else
                                {
                                    SetCursor(true, true);
                                    ret = global.LCut.AxisRRotateForUI(true, ref err);
                                    if (!ret)
                                    {
                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("R轴旋转异常，异常详细信息：") + Common.Common.GetErrDescription(err), MessageButton.Yes, MessageLevel.Warn);
                                        return;
                                    }
                                    if (global.systemParameter.spindlesType == SpindlesType.Saw)
                                    {
                                        this.Dispatcher.Invoke(new Action(() =>
                                        {
                                            Cb_AngleSelect.SelectedIndex = 1;
                                        }));
                                    }

                                }
                            }
                            else
                            {
                                SetCursor(false, false);
                            }
                        }

                        if (uRun)
                        {
                            switch (Convert.ToInt32(dt.Rows[rowIndex][11]))
                            {
                                case 1:
                                case 31:
                                case 61:
                                    if (columnIndex == 3 || columnIndex == 4)
                                    {
                                        PathIndex = rowIndex;
                                        USTEP = 2;
                                    }
                                    else if (columnIndex == 7 || columnIndex == 8)
                                    {
                                        PathIndex = rowIndex;
                                        USTEP = 5;
                                    }
                                    break;
                                case 32:
                                case 62:
                                    if (columnIndex == 3 || columnIndex == 4)
                                    {
                                        PathIndex = rowIndex - 1;
                                        USTEP = 5;
                                    }
                                    else if (columnIndex == 7 || columnIndex == 8)
                                    {
                                        PathIndex = rowIndex;
                                        USTEP = 8;
                                    }
                                    break;
                                case 63:
                                    if (columnIndex == 3 || columnIndex == 4)
                                    {
                                        PathIndex = rowIndex - 1;
                                        USTEP = 8;
                                    }
                                    else if (columnIndex == 7 || columnIndex == 8)
                                    {
                                        PathIndex = rowIndex;
                                        USTEP = 11;
                                    }
                                    break;
                                case 2:
                                    if (columnIndex == 3 || columnIndex == 4)
                                    {
                                        PathIndex = rowIndex;
                                        USTEP = 2;
                                    }
                                    break;
                                case 4:
                                case 5:
                                    if (columnIndex == 3 || columnIndex == 4)
                                    {
                                        PathIndex = rowIndex;
                                        USTEP = 2;
                                    }
                                    else if (columnIndex == 5 || columnIndex == 6)
                                    {
                                        PathIndex = rowIndex;
                                        USTEP = 5;
                                    }
                                    else if (columnIndex == 7 || columnIndex == 8)
                                    {
                                        PathIndex = rowIndex;
                                        USTEP = 8;
                                    }
                                    break;
                            }
                        }
                        else
                        {
                            switch (Convert.ToInt32(dt.Rows[rowIndex][11]))
                            {
                                case 1:
                                case 31:
                                case 32:
                                case 61:
                                case 62:
                                case 63:
                                    if (columnIndex == 3 || columnIndex == 4)
                                    {
                                        pointF.X = Convert.ToSingle(dt.Rows[rowIndex][3].ToString());
                                        pointF.Y = Convert.ToSingle(dt.Rows[rowIndex][4].ToString());
                                        RefreshDataGridPos(global.CurrPlat.PlatName, rowIndex, 3);
                                        if (global.CurrPlat.PlatName == 2)
                                        {
                                            curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.CurMarkPoint1, global.CurMarkPoint2);
                                        }
                                        else
                                        {
                                            curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.CurMarkPoint1, global.CurMarkPoint2);
                                        }
                                        await MoveToPointAbs(curPointF, snAxis);
                                    }
                                    else if (columnIndex == 7 || columnIndex == 8)
                                    {

                                        pointF.X = Convert.ToSingle(dt.Rows[rowIndex][7].ToString());
                                        pointF.Y = Convert.ToSingle(dt.Rows[rowIndex][8].ToString());
                                        RefreshDataGridPos(global.CurrPlat.PlatName, rowIndex, 3);
                                        if (global.CurrPlat.PlatName == 2)
                                        {
                                            curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.CurMarkPoint1, global.CurMarkPoint2);
                                        }
                                        else
                                        {
                                            curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.CurMarkPoint1, global.CurMarkPoint2);

                                        }
                                        await MoveToPointAbs(curPointF, snAxis);
                                    }

                                    break;
                                case 2:
                                    if (columnIndex == 3 || columnIndex == 4)
                                    {
                                        pointF.X = Convert.ToSingle(dt.Rows[rowIndex][3].ToString());
                                        pointF.Y = Convert.ToSingle(dt.Rows[rowIndex][4].ToString());
                                        RefreshDataGridPos(global.CurrPlat.PlatName, rowIndex, 3);
                                        if (global.CurrPlat.PlatName == 2)
                                        {
                                            curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.CurMarkPoint1, global.CurMarkPoint2);
                                        }
                                        else
                                        {
                                            curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.CurMarkPoint1, global.CurMarkPoint2);
                                        }
                                        await MoveToPointAbs(curPointF, snAxis);
                                    }
                                    break;
                                case 4:
                                case 5:
                                    if (columnIndex == 3 || columnIndex == 4)
                                    {
                                        pointF.X = Convert.ToSingle(dt.Rows[rowIndex][3].ToString());
                                        pointF.Y = Convert.ToSingle(dt.Rows[rowIndex][4].ToString());
                                        RefreshDataGridPos(global.CurrPlat.PlatName, rowIndex, 3);
                                        if (global.CurrPlat.PlatName == 2)
                                        {
                                            curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.CurMarkPoint1, global.CurMarkPoint2);
                                        }
                                        else
                                        {
                                            curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.CurMarkPoint1, global.CurMarkPoint2);
                                        }
                                        await MoveToPointAbs(curPointF, snAxis);
                                    }
                                    else if (columnIndex == 5 || columnIndex == 6)
                                    {

                                        pointF.X = Convert.ToSingle(dt.Rows[rowIndex][5].ToString());
                                        pointF.Y = Convert.ToSingle(dt.Rows[rowIndex][6].ToString());
                                        RefreshDataGridPos(global.CurrPlat.PlatName, rowIndex, 3);
                                        if (global.CurrPlat.PlatName == 2)
                                        {
                                           
                                            curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.CurMarkPoint1, global.CurMarkPoint2);
                                        }
                                        else
                                        {
                                           
                                            curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.CurMarkPoint1, global.CurMarkPoint2);
                                        }
                                        await MoveToPointAbs(curPointF, snAxis);
                                    }
                                    else if (columnIndex == 7 || columnIndex == 8)
                                    {
                                        pointF.X = Convert.ToSingle(dt.Rows[rowIndex][7].ToString());
                                        pointF.Y = Convert.ToSingle(dt.Rows[rowIndex][8].ToString());
                                        RefreshDataGridPos(global.CurrPlat.PlatName, rowIndex, 3);
                                        if (global.CurrPlat.PlatName == 2)
                                        {
                                           
                                            curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.CurMarkPoint1, global.CurMarkPoint2);
                                        }
                                        else
                                        {
                                            
                                            curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.CurMarkPoint1, global.CurMarkPoint2);
                                        }
                                        await MoveToPointAbs(curPointF, snAxis);
                                    }
                                    break;
                            }
                        }
                        for (int i = 0; i < canvas1.Children.Count; i++)
                        {
                            Shape shape = null;
                            switch (canvas1.Children[i].GetType().Name)
                            {
                                case "Line":
                                    shape = (Line)canvas1.Children[i];
                                    break;
                                case "Ellipse":
                                    shape = (Ellipse)canvas1.Children[i];
                                    break;
                                case "Path":
                                    shape = (System.Windows.Shapes.Path)canvas1.Children[i];
                                    break;
                            }
                            if (shape != null && shape.Name == "TYPES" + rowIndex.ToString() + "S" + dt.Rows[rowIndex][11].ToString())
                            {

                                shape.Stroke = System.Windows.Media.Brushes.Blue;
                                string[] t = shape.Name.Split('S');
                                if (t.Length >= 3 && t[2] == "2")
                                    shape.Fill = System.Windows.Media.Brushes.Blue;
                            }
                            else if (shape != null)
                            {
                                shape.Stroke = System.Windows.Media.Brushes.Yellow;
                                string[] t = shape.Name.Split('S');
                                if (t.Length >= 3 && t[2] == "2")
                                    shape.Fill = System.Windows.Media.Brushes.Yellow;
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private async Task MoveToPointAbs(PointF pointF, int nAxis)
        {
            await Task.Run(() =>
            {
                if (global.motion.Handle != (IntPtr)0)
                {
                    int err = 0;
                    int[] axislist = new int[2];
                    axislist[0] = global.CurrCut.AxisX;
                    axislist[1] = global.CurrPlat.DevParameter.AxisIndex;


                    float[] poslist = { pointF.X, pointF.Y };


                    bool ret = global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
                    if (!ret)
                    {
                        //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["MOVE_TARGET_FAIL"] as string, System.Windows.Application.Current.Resources["WARNING"] as string);
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("移动到目标位置失败!"), MessageButton.Yes, MessageLevel.Warn);
                        return;
                    }
                    ret = global.motion.WaitAxis(axislist, poslist, 0.1f, ref err);
                    if (!ret)
                    {
                        //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["MOVE_TARGET_FAIL"] as string, System.Windows.Application.Current.Resources["WARNING"] as string);
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("移动到目标位置失败!"), MessageButton.Yes, MessageLevel.Warn);
                        return;
                    }
                }
                else
                {
                    //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["CONTROLLER_CONNECT_FAIL"] as string, System.Windows.Application.Current.Resources["WARNING"] as string);
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("控制器链接失败，请检测IP地址!"), MessageButton.Yes, MessageLevel.Warn);
                }
            });

        }

        private void LeftDataGrid_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                //VisualTreeHelper.HitTest() 有三个重载
                //
                // 摘要:
                //     通过指定 System.Windows.Point 返回命中测试的最顶层 System.Windows.Media.Visual 对象。
                //
                // 参数:
                //   reference:
                //     要进行命中测试的 System.Windows.Media.Visual。
                //
                //   point:
                //     要进行命中测试的点值。
                //
                // 返回结果:
                //     System.Windows.Media.Visual 的命中测试结果，作为 System.Windows.Media.HitTestResult 类型返回。

                var hit = VisualTreeHelper.HitTest((Visual)sender, e.GetPosition((IInputElement)sender));
                DependencyObject dcell = VisualTreeHelper.GetParent(hit.VisualHit);
                while (dcell != null && !(dcell is System.Windows.Controls.DataGridCell))
                    dcell = VisualTreeHelper.GetParent(dcell);
                System.Windows.Controls.DataGridCell targetCell = dcell as System.Windows.Controls.DataGridCell;
                DependencyObject row = targetCell as DependencyObject;
                while (row != null && !(row is DataGridRow))
                {
                    row = VisualTreeHelper.GetParent(row);
                }

                if (row != null)
                {
                    DataGridRow gridrow = (DataGridRow)row;
                    rowIndexM = gridrow.GetIndex();
                    columnIndexM = targetCell.Column.DisplayIndex;
                    switch (columnIndexM)
                    {
                        case 0:
                        case 1:
                            Btn_LeftGoTo.IsEnabled = false;
                            Btn_LeftUpdate.IsEnabled = false;
                            Btn_LeftDir.IsEnabled = false;
                            if (rowIndexM == 0)
                                Btn_LeftUp.IsEnabled = false;
                            else
                                Btn_LeftUp.IsEnabled = true;
                            if (rowIndexM == dt.Rows.Count - 1)
                                Btn_LeftDown.IsEnabled = false;
                            else
                                Btn_LeftDown.IsEnabled = true;
                            if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                                Btn_LeftDel.IsEnabled = false;
                            else
                                Btn_LeftDel.IsEnabled = true;
                            LeftDataGridMenuPopup.VerticalOffset = this.Height * 2.2 / 3.3 + LeftDataGridMenuPopupGrid.Height + 25;
                            LeftDataGridMenuPopup.HorizontalOffset = targetCell.ActualWidth * (columnIndexM + 1);
                            LeftDataGridMenuPopup.IsOpen = true;
                            RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                            break;
                        case 2:
                            Btn_LeftGoTo.IsEnabled = false;
                            Btn_LeftUpdate.IsEnabled = true;
                            Btn_LeftDir.IsEnabled = false;
                            if (rowIndexM == 0)
                                Btn_LeftUp.IsEnabled = false;
                            else
                                Btn_LeftUp.IsEnabled = true;
                            if (rowIndexM == dt.Rows.Count - 1)
                                Btn_LeftDown.IsEnabled = false;
                            else
                                Btn_LeftDown.IsEnabled = true;
                            if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                                Btn_LeftDel.IsEnabled = false;
                            else
                                Btn_LeftDel.IsEnabled = true;
                            LeftDataGridMenuPopup.VerticalOffset = this.Height * 2.2 / 3.3 + LeftDataGridMenuPopupGrid.Height + 25;
                            LeftDataGridMenuPopup.HorizontalOffset = targetCell.ActualWidth * (columnIndexM + 1);
                            LeftDataGridMenuPopup.IsOpen = true;
                            RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                            break;
                        case 3:
                        case 4:
                            Btn_LeftGoTo.IsEnabled = true;
                            Btn_LeftUpdate.IsEnabled = true;
                            switch (Convert.ToInt32(dt.Rows[rowIndexM][11]))
                            {
                                case 1:
                                case 4:
                                case 5:
                                    Btn_LeftDir.IsEnabled = true;
                                    break;
                                default:
                                    Btn_LeftDir.IsEnabled = false;
                                    break;
                            }

                            if (rowIndexM == 0)
                                Btn_LeftUp.IsEnabled = false;
                            else
                                Btn_LeftUp.IsEnabled = true;
                            if (rowIndexM == dt.Rows.Count - 1)
                                Btn_LeftDown.IsEnabled = false;
                            else
                                Btn_LeftDown.IsEnabled = true;
                            if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                                Btn_LeftDel.IsEnabled = false;
                            else
                                Btn_LeftDel.IsEnabled = true;
                            LeftDataGridMenuPopup.VerticalOffset = this.Height * 2.2 / 3.3 + LeftDataGridMenuPopupGrid.Height + 25;
                            LeftDataGridMenuPopup.HorizontalOffset = targetCell.ActualWidth * (columnIndexM + 1);
                            LeftDataGridMenuPopup.IsOpen = true;
                            RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                            break;
                        case 5:
                        case 6:

                            switch (Convert.ToInt32(dt.Rows[rowIndexM][11]))
                            {
                                case 1:
                                case 2:
                                case 31:
                                case 32:
                                case 61:
                                case 62:
                                case 63:
                                    Btn_LeftGoTo.IsEnabled = false;
                                    Btn_LeftUpdate.IsEnabled = false;
                                    break;
                                case 4:
                                case 5:
                                    Btn_LeftGoTo.IsEnabled = true;
                                    Btn_LeftUpdate.IsEnabled = true;
                                    break;
                            }
                            switch (Convert.ToInt32(dt.Rows[rowIndexM][11]))
                            {
                                case 1:
                                case 4:
                                case 5:
                                    Btn_LeftDir.IsEnabled = true;
                                    break;
                                default:
                                    Btn_LeftDir.IsEnabled = false;
                                    break;
                            }

                            if (rowIndexM == 0)
                                Btn_LeftUp.IsEnabled = false;
                            else
                                Btn_LeftUp.IsEnabled = true;
                            if (rowIndexM == dt.Rows.Count - 1)
                                Btn_LeftDown.IsEnabled = false;
                            else
                                Btn_LeftDown.IsEnabled = true;
                            if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                                Btn_LeftDel.IsEnabled = false;
                            else
                                Btn_LeftDel.IsEnabled = true;
                            LeftDataGridMenuPopup.VerticalOffset = this.Height * 2.2 / 3.3 + LeftDataGridMenuPopupGrid.Height + 25;
                            LeftDataGridMenuPopup.HorizontalOffset = targetCell.ActualWidth * (columnIndexM + 1);
                            LeftDataGridMenuPopup.IsOpen = true;
                            RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                            break;
                        case 7:
                        case 8:
                            switch (Convert.ToInt32(dt.Rows[rowIndexM][11]))
                            {
                                case 1:
                                case 31:
                                case 32:
                                case 61:
                                case 62:
                                case 63:
                                case 4:
                                case 5:
                                    Btn_LeftGoTo.IsEnabled = true;
                                    Btn_LeftUpdate.IsEnabled = true;
                                    break;
                                case 2:
                                    Btn_LeftGoTo.IsEnabled = false;
                                    Btn_LeftUpdate.IsEnabled = false;
                                    break;
                            }
                            switch (Convert.ToInt32(dt.Rows[rowIndexM][11]))
                            {
                                case 1:
                                case 4:
                                case 5:
                                    Btn_LeftDir.IsEnabled = true;
                                    break;
                                default:
                                    Btn_LeftDir.IsEnabled = false;
                                    break;
                            }
                            if (rowIndexM == 0)
                                Btn_LeftUp.IsEnabled = false;
                            else
                                Btn_LeftUp.IsEnabled = true;
                            if (rowIndexM == dt.Rows.Count - 1)
                                Btn_LeftDown.IsEnabled = false;
                            else
                                Btn_LeftDown.IsEnabled = true;
                            if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                                Btn_LeftDel.IsEnabled = false;
                            else
                                Btn_LeftDel.IsEnabled = true;
                            LeftDataGridMenuPopup.VerticalOffset = this.Height * 2.2 / 3.3 + LeftDataGridMenuPopupGrid.Height + 25;
                            LeftDataGridMenuPopup.HorizontalOffset = targetCell.ActualWidth * (columnIndexM + 1);
                            LeftDataGridMenuPopup.IsOpen = true;
                            RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                            break;
                        case 9:
                            Btn_LeftGoTo.IsEnabled = false;
                            Btn_LeftUpdate.IsEnabled = true;
                            Btn_LeftDir.IsEnabled = false;
                            if (rowIndexM == 0)
                                Btn_LeftUp.IsEnabled = false;
                            else
                                Btn_LeftUp.IsEnabled = true;
                            if (rowIndexM == dt.Rows.Count - 1)
                                Btn_LeftDown.IsEnabled = false;
                            else
                                Btn_LeftDown.IsEnabled = true;
                            if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                                Btn_LeftDel.IsEnabled = false;
                            else
                                Btn_LeftDel.IsEnabled = true;
                            LeftDataGridMenuPopup.VerticalOffset = this.Height * 2.2 / 3.3 + LeftDataGridMenuPopupGrid.Height + 25;
                            LeftDataGridMenuPopup.HorizontalOffset = DataGrid.ActualWidth - LeftDataGridMenuPopupGrid.Width;
                            LeftDataGridMenuPopup.IsOpen = true;
                            RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                            break;
                        case 10:
                            Btn_LeftGoTo.IsEnabled = false;
                            Btn_LeftUpdate.IsEnabled = true;
                            Btn_LeftDir.IsEnabled = false;
                            if (rowIndexM == 0)
                                Btn_LeftUp.IsEnabled = false;
                            else
                                Btn_LeftUp.IsEnabled = true;
                            if (rowIndexM == dt.Rows.Count - 1)
                                Btn_LeftDown.IsEnabled = false;
                            else
                                Btn_LeftDown.IsEnabled = true;
                            if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                                Btn_LeftDel.IsEnabled = false;
                            else
                                Btn_LeftDel.IsEnabled = true;
                            LeftDataGridMenuPopup.VerticalOffset = this.Height * 2.2 / 3.3 + LeftDataGridMenuPopupGrid.Height + 25;
                            LeftDataGridMenuPopup.HorizontalOffset = DataGrid.ActualWidth - LeftDataGridMenuPopupGrid.Width;
                            LeftDataGridMenuPopup.IsOpen = true;
                            RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                            break;
                    }
                }
            }
            catch (Exception ex) 
            {
                MyLog.ErrLog(" ERR:" + ex);
            }
        }

        private async void Btn_LeftGoTo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                PointF pointF;
                switch (columnIndexM)
                {
                    case 3:
                    case 4:
                        pointF = new PointF();
                        pointF.X = BaseMarkPoint1.X + Convert.ToSingle(dt.Rows[rowIndexM][3]);
                        pointF.Y = BaseMarkPoint1.Y + Convert.ToSingle(dt.Rows[rowIndexM][4]);
                        if (global.CurrPlat.PlatName == 1)
                          await  MoveToPointAbs(pointF, 1);
                        else if (global.CurrPlat.PlatName == 2)
                            await MoveToPointAbs(pointF, 3);
                        break;
                    case 5:
                    case 6:
                        pointF = new PointF();
                        pointF.X = BaseMarkPoint1.X + Convert.ToSingle(dt.Rows[rowIndexM][5]);
                        pointF.Y = BaseMarkPoint1.Y + Convert.ToSingle(dt.Rows[rowIndexM][6]);
                        if (global.CurrPlat.PlatName == 1)
                            await MoveToPointAbs(pointF, 1);
                        else if (global.CurrPlat.PlatName == 2)
                            await MoveToPointAbs(pointF, 3);
                        break;
                    case 7:
                    case 8:
                        pointF = new PointF();
                        pointF.X = BaseMarkPoint1.X + Convert.ToSingle(dt.Rows[rowIndexM][7]);
                        pointF.Y = BaseMarkPoint1.Y + Convert.ToSingle(dt.Rows[rowIndexM][8]);
                        if (global.CurrPlat.PlatName == 1)
                            await MoveToPointAbs(pointF, 1);
                        else if (global.CurrPlat.PlatName == 2)
                            await MoveToPointAbs(pointF, 3);
                        break;
                }
            }
            catch { }
        }

        private void Btn_LeftUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                switch (columnIndexM)
                {
                    case 2:
                        LeftDataGridMenuPopup.IsOpen = false;
                        LeftDataGridModePopup.VerticalOffset = this.Height * 2.2 / 3.3 - LeftDataGridModePopupGrid.Height / 2;
                        LeftDataGridModePopup.HorizontalOffset = Mouse.GetPosition(DataGrid).X;
                        Tb_LeftStart1.Text = (rowIndexM + 1).ToString();
                        Tb_LeftEnd1.Text = (rowIndexM + 1).ToString();

                        //获取当前行模式 
                        int model = Convert.ToInt32((dt.Rows[rowIndexM][2]).ToString(), 16);
                        bool plunge = false, back = false, return1 = false, again = false;
                        Common.Common.GetPatternTypeCheck((PatiernType)model, ref plunge, ref back, ref return1, ref again);
                        Cb_PlungeCutCheck1.IsChecked = plunge;
                        Cb_BackCutCheck1.IsChecked = back;
                        Cb_Return1.IsChecked = return1;
                        Cb_Again1.IsChecked = again;

                        LeftDataGridModePopup.IsOpen = true;
                        if (Convert.ToInt32(Tb_LeftStart1.Text) == Convert.ToInt32(Tb_LeftEnd1.Text))
                        {
                            Tb_UpdateCount1.Text = Lang.T("目前正在修改第") + Tb_LeftStart1.Text + Lang.T("笔");
                        }
                        else
                        {
                            Tb_UpdateCount1.Text = Lang.T("目前正在修改第") + Tb_LeftStart1.Text + Lang.T("笔到第") + Tb_LeftEnd1.Text + Lang.T("笔");
                        }
                        break;
                    case 3:
                    case 4:
                        LeftDataGridMenuPopup.IsOpen = false;
                        LeftDataGridPosPopup.VerticalOffset = this.Height * 2.2 / 3.3 - LeftDataGridPosPopupGrid.Height / 2;
                        LeftDataGridPosPopup.HorizontalOffset = Mouse.GetPosition(DataGrid).X;
                        LeftDataGridPosPopup.IsOpen = true;
                        Tb_UpdatePos1.Text = Lang.T("目前正在修改第") + (rowIndexM + 1).ToString() + Lang.T("笔");
                        break;
                    case 5:
                    case 6:
                        LeftDataGridMenuPopup.IsOpen = false;
                        LeftDataGridPosPopup.VerticalOffset = this.Height * 2.2 / 3.3 - LeftDataGridPosPopupGrid.Height / 2;
                        LeftDataGridPosPopup.HorizontalOffset = Mouse.GetPosition(DataGrid).X;
                        LeftDataGridPosPopup.IsOpen = true;
                        Tb_UpdatePos1.Text = Lang.T("目前正在修改第") + (rowIndexM + 1).ToString() + Lang.T("笔");
                        break;
                    case 7:
                    case 8:
                        LeftDataGridMenuPopup.IsOpen = false;
                        LeftDataGridPosPopup.VerticalOffset = this.Height * 2.2 / 3.3 - LeftDataGridPosPopupGrid.Height / 2;
                        LeftDataGridPosPopup.HorizontalOffset = Mouse.GetPosition(DataGrid).X;
                        LeftDataGridPosPopup.IsOpen = true;
                        Tb_UpdatePos1.Text = Lang.T("目前正在修改第") + (rowIndexM + 1).ToString() + Lang.T("笔");
                        break;
                    case 9:
                        LeftDataGridMenuPopup.IsOpen = false;
                        LeftDataGridSpeedPopup.VerticalOffset = this.Height * 2.2 / 3.3 - LeftDataGridSpeedPopupGrid.Height / 2;
                        LeftDataGridSpeedPopup.HorizontalOffset = Mouse.GetPosition(DataGrid).X;
                        LeftDataGridSpeedPopup.IsOpen = true;
                        Tb_LeftStart2.Text = (rowIndexM + 1).ToString();
                        Tb_LeftEnd2.Text = (rowIndexM + 1).ToString();
                        Tb_LeftSpeed.Text = dt.Rows[rowIndexM][9].ToString();
                        break;
                    case 10:
                        LeftDataGridMenuPopup.IsOpen = false;
                        LeftDataGridGriffePopup.VerticalOffset = this.Height * 2.2 / 3.3 - LeftDataGridGriffePopupGrid.Height / 2;
                        LeftDataGridGriffePopup.HorizontalOffset = Mouse.GetPosition(DataGrid).X;
                        LeftDataGridGriffePopup.IsOpen = true;
                        Tb_LeftStart3.Text = (rowIndexM + 1).ToString();
                        Tb_LeftEnd3.Text = (rowIndexM + 1).ToString();
                        Tb_LeftGriffe.Text = dt.Rows[rowIndexM][10].ToString();
                        break;
                }
            }
            catch { }
        }

        private void Btn_LeftDir_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("路径是否反向？"), MessageButton.YesNo, MessageLevel.None);
                if (r.Type == ResultType.Yes)
                //if (System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["REVERSE_PATH_YN"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.YesNo, MessageBoxImage.Information, MessageBoxResult.Yes, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.Yes)
                {
                    float tempX = Convert.ToSingle(dt.Rows[rowIndexM][3]);
                    float tempY = Convert.ToSingle(dt.Rows[rowIndexM][4]);
                    dt.Rows[rowIndexM][3] = dt.Rows[rowIndexM][7];
                    dt.Rows[rowIndexM][4] = dt.Rows[rowIndexM][8];
                    dt.Rows[rowIndexM][7] = tempX.ToString("f3");
                    dt.Rows[rowIndexM][8] = tempY.ToString("f3");
                }
            }
            catch
            { }
        }

        private void Btn_LeftUp_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                rowIndexM--;
                switch (columnIndexM)
                {
                    case 0:
                    case 1:
                        Btn_LeftGoTo.IsEnabled = false;
                        Btn_LeftUpdate.IsEnabled = false;
                        Btn_LeftDir.IsEnabled = false;
                        if (rowIndexM == 0)
                            Btn_LeftUp.IsEnabled = false;
                        else
                            Btn_LeftUp.IsEnabled = true;
                        if (rowIndexM == dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 2:
                        Btn_LeftGoTo.IsEnabled = false;
                        Btn_LeftUpdate.IsEnabled = true;
                        Btn_LeftDir.IsEnabled = false;
                        if (rowIndexM == 0)
                            Btn_LeftUp.IsEnabled = false;
                        else
                            Btn_LeftUp.IsEnabled = true;
                        if (rowIndexM == dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 3:
                    case 4:
                        Btn_LeftGoTo.IsEnabled = true;
                        Btn_LeftUpdate.IsEnabled = true;
                        switch (Convert.ToInt32(dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 4:
                            case 5:
                                Btn_LeftDir.IsEnabled = true;
                                break;
                            default:
                                Btn_LeftDir.IsEnabled = false;
                                break;
                        }
                        if (rowIndexM == 0)
                            Btn_LeftUp.IsEnabled = false;
                        else
                            Btn_LeftUp.IsEnabled = true;
                        if (rowIndexM == dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 5:
                    case 6:
                        switch (Convert.ToInt32(dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 2:
                            case 31:
                            case 32:
                            case 61:
                            case 62:
                            case 63:
                                Btn_LeftGoTo.IsEnabled = false;
                                Btn_LeftUpdate.IsEnabled = false;
                                break;
                            case 4:
                            case 5:
                                Btn_LeftGoTo.IsEnabled = true;
                                Btn_LeftUpdate.IsEnabled = true;
                                break;
                        }
                        switch (Convert.ToInt32(dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 4:
                            case 5:
                                Btn_LeftDir.IsEnabled = true;
                                break;
                            default:
                                Btn_LeftDir.IsEnabled = false;
                                break;
                        }
                        if (rowIndexM == 0)
                            Btn_LeftUp.IsEnabled = false;
                        else
                            Btn_LeftUp.IsEnabled = true;
                        if (rowIndexM == dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 7:
                    case 8:
                        switch (Convert.ToInt32(dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 31:
                            case 32:
                            case 61:
                            case 62:
                            case 63:
                            case 4:
                            case 5:
                                Btn_LeftGoTo.IsEnabled = true;
                                Btn_LeftUpdate.IsEnabled = true;
                                break;
                            case 2:
                                Btn_LeftGoTo.IsEnabled = false;
                                Btn_LeftUpdate.IsEnabled = false;
                                break;
                        }
                        switch (Convert.ToInt32(dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 4:
                            case 5:
                                Btn_LeftDir.IsEnabled = true;
                                break;
                            default:
                                Btn_LeftDir.IsEnabled = false;
                                break;
                        }
                        if (rowIndexM == 0)
                            Btn_LeftUp.IsEnabled = false;
                        else
                            Btn_LeftUp.IsEnabled = true;
                        if (rowIndexM == dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 9:
                        Btn_LeftGoTo.IsEnabled = false;
                        Btn_LeftUpdate.IsEnabled = true;
                        Btn_LeftDir.IsEnabled = false;
                        if (rowIndexM == 0)
                            Btn_LeftUp.IsEnabled = false;
                        else
                            Btn_LeftUp.IsEnabled = true;
                        if (rowIndexM == dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 10:
                        Btn_LeftGoTo.IsEnabled = false;
                        Btn_LeftUpdate.IsEnabled = true;
                        Btn_LeftDir.IsEnabled = false;
                        if (rowIndexM == 0)
                            Btn_LeftUp.IsEnabled = false;
                        else
                            Btn_LeftUp.IsEnabled = true;
                        if (rowIndexM == dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                }
                //获取当前行数据类型
                //获取上一行数据类型
                int startIndex = rowIndexM + 1;
                int endIndex = rowIndexM + 1;
                int insertIndex = rowIndexM;
                int currType = Convert.ToInt32(dt.Rows[rowIndexM + 1][11]);
                int prType = Convert.ToInt32(dt.Rows[rowIndexM][11]);
                //计算当前起始、终止索引
                Common.Common.GetStartAndEndIndex(currType, rowIndexM, ref startIndex, ref endIndex);
                //获取插入索引
                insertIndex = Common.Common.GetInsertIndex(dt, rowIndexM, prType, 1);
                Common.Common.DataTableMoveUp(dt, startIndex, endIndex, insertIndex);
                LeftDataGridMenuPopup.IsOpen = false;
            }
            catch { }
        }

        private void Btn_LeftDown_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                rowIndexM++;
                switch (columnIndexM)
                {
                    case 0:
                    case 1:
                        Btn_LeftGoTo.IsEnabled = false;
                        Btn_LeftUpdate.IsEnabled = false;
                        Btn_LeftDir.IsEnabled = false;
                        if (rowIndexM == 0)
                            Btn_LeftUp.IsEnabled = false;
                        else
                            Btn_LeftUp.IsEnabled = true;
                        if (rowIndexM == dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 2:
                        Btn_LeftGoTo.IsEnabled = false;
                        Btn_LeftUpdate.IsEnabled = true;
                        Btn_LeftDir.IsEnabled = false;
                        if (rowIndexM == 0)
                            Btn_LeftUp.IsEnabled = false;
                        else
                            Btn_LeftUp.IsEnabled = true;
                        if (rowIndexM == dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 3:
                    case 4:
                        Btn_LeftGoTo.IsEnabled = true;
                        Btn_LeftUpdate.IsEnabled = true;
                        switch (Convert.ToInt32(dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 4:
                            case 5:
                                Btn_LeftDir.IsEnabled = true;
                                break;
                            default:
                                Btn_LeftDir.IsEnabled = false;
                                break;
                        }
                        if (rowIndexM == 0)
                            Btn_LeftUp.IsEnabled = false;
                        else
                            Btn_LeftUp.IsEnabled = true;
                        if (rowIndexM == dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 5:
                    case 6:
                        switch (Convert.ToInt32(dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 2:
                            case 31:
                            case 32:
                            case 61:
                            case 62:
                            case 63:
                                Btn_LeftGoTo.IsEnabled = false;
                                Btn_LeftUpdate.IsEnabled = false;
                                break;
                            case 4:
                            case 5:
                                Btn_LeftGoTo.IsEnabled = true;
                                Btn_LeftUpdate.IsEnabled = true;
                                break;
                        }
                        switch (Convert.ToInt32(dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 4:
                            case 5:
                                Btn_LeftDir.IsEnabled = true;
                                break;
                            default:
                                Btn_LeftDir.IsEnabled = false;
                                break;
                        }
                        if (rowIndexM == 0)
                            Btn_LeftUp.IsEnabled = false;
                        else
                            Btn_LeftUp.IsEnabled = true;
                        if (rowIndexM == dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 7:
                    case 8:
                        switch (Convert.ToInt32(dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 31:
                            case 32:
                            case 61:
                            case 62:
                            case 63:
                            case 4:
                            case 5:
                                Btn_LeftGoTo.IsEnabled = true;
                                Btn_LeftUpdate.IsEnabled = true;
                                break;
                            case 2:
                                Btn_LeftGoTo.IsEnabled = false;
                                Btn_LeftUpdate.IsEnabled = false;
                                break;
                        }
                        switch (Convert.ToInt32(dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 4:
                            case 5:
                                Btn_LeftDir.IsEnabled = true;
                                break;
                            default:
                                Btn_LeftDir.IsEnabled = false;
                                break;
                        }
                        if (rowIndexM == 0)
                            Btn_LeftUp.IsEnabled = false;
                        else
                            Btn_LeftUp.IsEnabled = true;
                        if (rowIndexM == dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 9:
                        Btn_LeftGoTo.IsEnabled = false;
                        Btn_LeftUpdate.IsEnabled = true;
                        Btn_LeftDir.IsEnabled = false;
                        if (rowIndexM == 0)
                            Btn_LeftUp.IsEnabled = false;
                        else
                            Btn_LeftUp.IsEnabled = true;
                        if (rowIndexM == dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 10:
                        Btn_LeftGoTo.IsEnabled = false;
                        Btn_LeftUpdate.IsEnabled = true;
                        Btn_LeftDir.IsEnabled = false;
                        if (rowIndexM == 0)
                            Btn_LeftUp.IsEnabled = false;
                        else
                            Btn_LeftUp.IsEnabled = true;
                        if (rowIndexM == dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                }
                //获取当前行数据类型
                //获取上一行数据类型
                int startIndex = rowIndexM - 1;
                int endIndex = rowIndexM - 1;
                int insertIndex = rowIndexM;
                int currType = Convert.ToInt32(dt.Rows[rowIndexM - 1][11]);
                int nextType = Convert.ToInt32(dt.Rows[rowIndexM][11]);
                //计算当前起始、终止索引
                Common.Common.GetStartAndEndIndex(currType, rowIndexM - 2, ref startIndex, ref endIndex);
                //获取插入索引
                insertIndex = Common.Common.GetInsertIndex(dt, rowIndexM, nextType, 2);
                Common.Common.DataTableMoveDown(dt, startIndex, endIndex, insertIndex);
                LeftDataGridMenuPopup.IsOpen = false;
            }
            catch
            {
            }
        }

        private void Btn_LeftDel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                switch (Convert.ToInt32(dt.Rows[rowIndexM][11]))
                {
                    case 1:
                    case 2:
                    case 4:
                    case 5:
                    case 100:
                        if (Convert.ToInt32(dt.Rows[rowIndexM][2]) == 100)
                        {
                            if (global.CurrPlat.PlatName == 1)
                            {
                                global.leftParameter.NewVisionCut.Remove(dt.Rows[rowIndexM][14].ToString());
                            }
                            else
                            {
                                global.rightParameter.NewVisionCut.Remove(dt.Rows[rowIndexM][14].ToString());
                            }
                        }
                        dt.Rows.RemoveAt(rowIndexM);
                        for (int i = 0; i < dt.Rows.Count; i++)
                            dt.Rows[i][0] = (i + 1).ToString();
                        if (rowIndexM > 0)
                            rowIndexM--;
                        break;
                    case 31:
                        dt.Rows.RemoveAt(rowIndexM + 1);
                        dt.Rows.RemoveAt(rowIndexM);
                        for (int i = 0; i < dt.Rows.Count; i++)
                            dt.Rows[i][0] = (i + 1).ToString();
                        if (rowIndexM > 0)
                            rowIndexM--;
                        break;
                    case 32:
                        dt.Rows.RemoveAt(rowIndexM);
                        dt.Rows.RemoveAt(rowIndexM - 1);
                        for (int i = 0; i < dt.Rows.Count; i++)
                            dt.Rows[i][0] = (i + 1).ToString();
                        if (rowIndexM - 1 > 0)
                            rowIndexM -= 2;
                        break;
                    case 61:
                        dt.Rows.RemoveAt(rowIndexM + 2);
                        dt.Rows.RemoveAt(rowIndexM + 1);
                        dt.Rows.RemoveAt(rowIndexM);
                        for (int i = 0; i < dt.Rows.Count; i++)
                            dt.Rows[i][0] = (i + 1).ToString();
                        if (rowIndexM > 0)
                            rowIndexM--;
                        break;
                    case 62:
                        dt.Rows.RemoveAt(rowIndexM + 1);
                        dt.Rows.RemoveAt(rowIndexM);
                        dt.Rows.RemoveAt(rowIndexM - 1);
                        for (int i = 0; i < dt.Rows.Count; i++)
                            dt.Rows[i][0] = (i + 1).ToString();
                        if (rowIndexM - 1 > 0)
                            rowIndexM -= 2;

                        break;
                    case 63:
                        dt.Rows.RemoveAt(rowIndexM);
                        dt.Rows.RemoveAt(rowIndexM - 1);
                        dt.Rows.RemoveAt(rowIndexM - 2);
                        for (int i = 0; i < dt.Rows.Count; i++)
                            dt.Rows[i][0] = (i + 1).ToString();
                        if (rowIndexM - 2 > 0)
                            rowIndexM -= 3;
                        break;
                }
                switch (columnIndexM)
                {
                    case 0:
                    case 1:
                        Btn_LeftGoTo.IsEnabled = false;
                        Btn_LeftUpdate.IsEnabled = false;
                        Btn_LeftDir.IsEnabled = false;
                        if (rowIndexM == 0)
                            Btn_LeftUp.IsEnabled = false;
                        else
                            Btn_LeftUp.IsEnabled = true;
                        if (rowIndexM == dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 2:
                        Btn_LeftGoTo.IsEnabled = false;
                        Btn_LeftUpdate.IsEnabled = true;
                        Btn_LeftDir.IsEnabled = false;
                        if (rowIndexM == 0)
                            Btn_LeftUp.IsEnabled = false;
                        else
                            Btn_LeftUp.IsEnabled = true;
                        if (rowIndexM == dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 3:
                    case 4:
                        Btn_LeftGoTo.IsEnabled = true;
                        Btn_LeftUpdate.IsEnabled = true;
                        switch (Convert.ToInt32(dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 4:
                            case 5:
                                Btn_LeftDir.IsEnabled = true;
                                break;
                            default:
                                Btn_LeftDir.IsEnabled = false;
                                break;
                        }
                        if (rowIndexM == 0)
                            Btn_LeftUp.IsEnabled = false;
                        else
                            Btn_LeftUp.IsEnabled = true;
                        if (rowIndexM == dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 5:
                    case 6:
                        switch (Convert.ToInt32(dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 2:
                            case 31:
                            case 32:
                            case 61:
                            case 62:
                            case 63:
                                Btn_LeftGoTo.IsEnabled = false;
                                Btn_LeftUpdate.IsEnabled = false;
                                break;
                            case 4:
                            case 5:
                                Btn_LeftGoTo.IsEnabled = true;
                                Btn_LeftUpdate.IsEnabled = true;
                                break;
                        }
                        switch (Convert.ToInt32(dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 4:
                            case 5:
                                Btn_LeftDir.IsEnabled = true;
                                break;
                            default:
                                Btn_LeftDir.IsEnabled = false;
                                break;
                        }
                        if (rowIndexM == 0)
                            Btn_LeftUp.IsEnabled = false;
                        else
                            Btn_LeftUp.IsEnabled = true;
                        if (rowIndexM == dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 7:
                    case 8:
                        switch (Convert.ToInt32(dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 31:
                            case 32:
                            case 61:
                            case 62:
                            case 63:
                            case 4:
                            case 5:
                                Btn_LeftGoTo.IsEnabled = true;
                                Btn_LeftUpdate.IsEnabled = true;
                                break;
                            case 2:
                                Btn_LeftGoTo.IsEnabled = false;
                                Btn_LeftUpdate.IsEnabled = false;
                                break;
                        }
                        switch (Convert.ToInt32(dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 4:
                            case 5:
                                Btn_LeftDir.IsEnabled = true;
                                break;
                            default:
                                Btn_LeftDir.IsEnabled = false;
                                break;
                        }
                        if (rowIndexM == 0)
                            Btn_LeftUp.IsEnabled = false;
                        else
                            Btn_LeftUp.IsEnabled = true;
                        if (rowIndexM == dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 9:
                        Btn_LeftGoTo.IsEnabled = false;
                        Btn_LeftUpdate.IsEnabled = true;
                        Btn_LeftDir.IsEnabled = false;
                        if (rowIndexM == 0)
                            Btn_LeftUp.IsEnabled = false;
                        else
                            Btn_LeftUp.IsEnabled = true;
                        if (rowIndexM == dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 10:
                        Btn_LeftGoTo.IsEnabled = false;
                        Btn_LeftUpdate.IsEnabled = true;
                        Btn_LeftDir.IsEnabled = false;
                        if (rowIndexM == 0)
                            Btn_LeftUp.IsEnabled = false;
                        else
                            Btn_LeftUp.IsEnabled = true;
                        if (rowIndexM == dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                }
                RefreshDataGridFun();
                DeletePath1();
                ZIndex = 0;
                DrawPath1();
            }
            catch { }
        }

        private void Tb_LeftStart1_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_LeftStart1.Text) < 1 || Convert.ToInt32(Tb_LeftStart1.Text) > dt.Rows.Count)
                {
                    Tb_LeftStart1.Text = "1";
                }

            }
            catch { }
        }

        private void Tb_LeftEnd1_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_LeftEnd1.Text) < 1 || Convert.ToInt32(Tb_LeftEnd1.Text) > dt.Rows.Count)
                {
                    if (dt.Rows.Count > 0)
                        Tb_LeftEnd1.Text = dt.Rows.Count.ToString();
                }
            }
            catch { }
        }

        private void Cb_LeftAll1_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_LeftStart1.Text = "1";
                Tb_LeftStart1.IsEnabled = false;
                Tb_LeftEnd1.Text = dt.Rows.Count.ToString();
                Tb_LeftEnd1.IsEnabled = false;
            }
            catch
            { }
        }

        private void Cb_LeftAll1_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_LeftStart1.Text = "1";
                Tb_LeftStart1.IsEnabled = true;
                Tb_LeftEnd1.Text = dt.Rows.Count.ToString();
                Tb_LeftEnd1.IsEnabled = true;
            }
            catch
            { }
        }

        private void Btn_LeftModeOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_LeftStart1.Text) > Convert.ToInt32(Tb_LeftEnd1.Text))
                {
                    //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["START_ID_GT_END_ID"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("起始编号不能大于结束编号"), MessageButton.Yes, MessageLevel.Error);
                    return;
                }
                for (int i = Convert.ToInt32(Tb_LeftStart1.Text) - 1; i < Convert.ToInt32(Tb_LeftEnd1.Text); i++)
                {
                    switch (Convert.ToInt32(dt.Rows[i][11]))
                    {
                        case 1:
                        case 2:
                        case 4:
                        case 5:
                            dt.Rows[i][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                             (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, (bool)Cb_VisionCutCheck.IsChecked);
                            break;
                        case 31:
                            dt.Rows[i][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                                 (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, (bool)Cb_VisionCutCheck.IsChecked);
                            dt.Rows[i + 1][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                                 (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, (bool)Cb_VisionCutCheck.IsChecked);
                            break;
                        case 32:
                            dt.Rows[i][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                                 (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, (bool)Cb_VisionCutCheck.IsChecked);
                            dt.Rows[i - 1][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                                 (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, (bool)Cb_VisionCutCheck.IsChecked);
                            break;
                        case 61:
                            dt.Rows[i][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                                 (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, (bool)Cb_VisionCutCheck.IsChecked);
                            dt.Rows[i + 1][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                                 (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, (bool)Cb_VisionCutCheck.IsChecked);
                            dt.Rows[i + 2][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                                 (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, (bool)Cb_VisionCutCheck.IsChecked);
                            break;
                        case 62:
                            dt.Rows[i][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                                 (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, (bool)Cb_VisionCutCheck.IsChecked);
                            dt.Rows[i + 1][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                                 (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, (bool)Cb_VisionCutCheck.IsChecked);
                            dt.Rows[i - 1][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                                 (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, (bool)Cb_VisionCutCheck.IsChecked);
                            break;
                        case 63:
                            dt.Rows[i][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                                 (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, (bool)Cb_VisionCutCheck.IsChecked);
                            dt.Rows[i - 2][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                                 (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, (bool)Cb_VisionCutCheck.IsChecked);
                            dt.Rows[i - 1][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                                 (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, (bool)Cb_VisionCutCheck.IsChecked);
                            break;
                    }
                }
                LeftDataGridModePopup.IsOpen = false;
                RefreshDataGridFun();
            }
            catch { }
        }

        private void Btn_LeftModeCancel_Click(object sender, RoutedEventArgs e)
        {
            LeftDataGridModePopup.IsOpen = false;
        }

        private void Btn_LeftPosOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int err = 0;
                float curpos = 0;
                int nAxis = 0;
                PointF pointF;
                switch (columnIndexM)
                {
                    case 3:
                    case 4:
                        curpos = 0;
                        nAxis = global.CurrCut.AxisX;
                        pointF = new PointF();
                        global.motion.GetPosition(nAxis, ref curpos, ref err);
                        pointF.X = curpos - BaseMarkPoint1.X;

                        nAxis = global.CurrPlat.DevParameter.AxisIndex;
                        global.motion.GetPosition(nAxis, ref curpos, ref err);
                        pointF.Y = curpos - BaseMarkPoint1.Y;
                        dt.Rows[rowIndexM][3] = pointF.X.ToString("f3");
                        dt.Rows[rowIndexM][4] = pointF.Y.ToString("f3");
                        break;
                    case 5:
                    case 6:
                        curpos = 0;
                        nAxis = global.CurrCut.AxisX;
                        pointF = new PointF();
                        global.motion.GetPosition(nAxis, ref curpos, ref err);
                        pointF.X = curpos - BaseMarkPoint1.X;

                        nAxis = global.CurrPlat.DevParameter.AxisIndex;
                        global.motion.GetPosition(nAxis, ref curpos, ref err);
                        pointF.Y = curpos - BaseMarkPoint1.Y;
                        dt.Rows[rowIndexM][5] = pointF.X.ToString("f3");
                        dt.Rows[rowIndexM][6] = pointF.Y.ToString("f3");
                        break;
                    case 7:
                    case 8:
                        curpos = 0;
                        nAxis = global.CurrCut.AxisX;
                        pointF = new PointF();
                        global.motion.GetPosition(nAxis, ref curpos, ref err);
                        pointF.X = curpos - BaseMarkPoint1.X;
                        nAxis = global.CurrPlat.DevParameter.AxisIndex;
                        global.motion.GetPosition(nAxis, ref curpos, ref err);
                        pointF.Y = curpos - BaseMarkPoint1.Y;
                        dt.Rows[rowIndexM][7] = pointF.X.ToString("f3");
                        dt.Rows[rowIndexM][8] = pointF.Y.ToString("f3");
                        break;
                }
                LeftDataGridPosPopup.IsOpen = false;
                DeletePath1();
                ZIndex = 0;
                DrawPath1();
            }
            catch { }
        }

        private void Btn_LeftPosCancel_Click(object sender, RoutedEventArgs e)
        {
            LeftDataGridPosPopup.IsOpen = false;
        }

        private void Tb_LeftStart2_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_LeftStart2.Text) < 1 || Convert.ToInt32(Tb_LeftStart2.Text) > dt.Rows.Count)
                {
                    Tb_LeftStart2.Text = "1";
                }

            }
            catch { }
        }

        private void Tb_LeftEnd2_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_LeftEnd2.Text) < 1 || Convert.ToInt32(Tb_LeftEnd2.Text) > dt.Rows.Count)
                {
                    if (dt.Rows.Count > 0)
                        Tb_LeftEnd2.Text = dt.Rows.Count.ToString();
                }
            }
            catch { }
        }

        private void Cb_LeftAll2_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_LeftStart2.Text = "1";
                Tb_LeftStart2.IsEnabled = false;
                Tb_LeftEnd2.Text = dt.Rows.Count.ToString();
                Tb_LeftEnd2.IsEnabled = false;
            }
            catch
            { }
        }

        private void Cb_LeftAll2_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_LeftStart2.Text = "1";
                Tb_LeftStart2.IsEnabled = true;
                Tb_LeftEnd2.Text = dt.Rows.Count.ToString();
                Tb_LeftEnd2.IsEnabled = true;
            }
            catch
            { }
        }

        private void Cb_LeftPresets_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_LeftSpeed.IsEnabled = false;
                Tb_LeftSpeed.Text = "20";
            }
            catch { }
        }

        private void Cb_LeftPresets_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_LeftSpeed.IsEnabled = true;
            }
            catch { }
        }

        private void Btn_LeftSpeedOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_LeftStart2.Text) > Convert.ToInt32(Tb_LeftEnd2.Text))
                {
                    //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["START_ID_GT_END_ID"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("起始编号不能大于结束编号"), MessageButton.Yes, MessageLevel.Error);
                    return;
                }
                for (int i = Convert.ToInt32(Tb_LeftStart2.Text) - 1; i < Convert.ToInt32(Tb_LeftEnd2.Text); i++)
                {
                    dt.Rows[i][9] = Tb_LeftSpeed.Text;
                }
                LeftDataGridSpeedPopup.IsOpen = false;
                RefreshDataGridFun();
            }
            catch { }
        }

        private void Btn_LeftSpeedCancel_Click(object sender, RoutedEventArgs e)
        {
            LeftDataGridSpeedPopup.IsOpen = false;
        }

        private void Tb_LeftStart3_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_LeftStart3.Text) < 1 || Convert.ToInt32(Tb_LeftStart3.Text) > dt.Rows.Count)
                {
                    Tb_LeftStart3.Text = "1";
                }

            }
            catch { }
        }

        private void Tb_LeftEnd3_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_LeftEnd3.Text) < 1 || Convert.ToInt32(Tb_LeftEnd3.Text) > dt.Rows.Count)
                {
                    if (dt.Rows.Count > 0)
                        Tb_LeftEnd3.Text = dt.Rows.Count.ToString();
                }
            }
            catch { }
        }

        private void Cb_LeftAll3_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_LeftStart3.Text = "1";
                Tb_LeftStart3.IsEnabled = false;
                Tb_LeftEnd3.Text = dt.Rows.Count.ToString();
                Tb_LeftEnd3.IsEnabled = false;
            }
            catch
            { }
        }

        private void Cb_LeftAll3_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_LeftStart3.Text = "1";
                Tb_LeftStart3.IsEnabled = true;
                Tb_LeftEnd3.Text = dt.Rows.Count.ToString();
                Tb_LeftEnd3.IsEnabled = true;
            }
            catch
            { }
        }

        private void Cb_LeftGriffe_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_LeftGriffe.IsEnabled = false;
                Tb_LeftGriffe.Text = "20";
            }
            catch { }
        }

        private void Cb_LeftGriffe_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_LeftGriffe.IsEnabled = true;
            }
            catch { }
        }

        private void Btn_LeftGriffeOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_LeftStart3.Text) > Convert.ToInt32(Tb_LeftEnd3.Text))
                {
                    //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["START_ID_GT_END_ID"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("起始编号不能大于结束编号"), MessageButton.Yes, MessageLevel.Error);
                    return;
                }
                for (int i = Convert.ToInt32(Tb_LeftStart3.Text) - 1; i < Convert.ToInt32(Tb_LeftEnd3.Text); i++)
                {
                    dt.Rows[i][10] = Tb_LeftGriffe.Text;
                }
                LeftDataGridGriffePopup.IsOpen = false;
                RefreshDataGridFun();
            }
            catch { }
        }

        private void Btn_LeftGriffeCancel_Click(object sender, RoutedEventArgs e)
        {
            LeftDataGridGriffePopup.IsOpen = false;
        }

        private void Btn_LeftX_Click(object sender, RoutedEventArgs e)
        {
            LeftDataGridMenuPopup.IsOpen = false;
        }

        public void RefreshDataGridMenuPos(int PlatIndex, int PathIndex, int ColIndex)//datagrid当前行的变更
        {
            try
            {
                DataGrid.SelectedCells.Clear();
                //RightDataGrid.Focus();
                DataGrid.CurrentCell = new DataGridCellInfo(DataGrid.Items[PathIndex], DataGrid.Columns[ColIndex]);
                ////DataGridCellInfo CurrentCell1 = new DataGridCellInfo(LeftDataGrid.Items[PathIndex], LeftDataGrid.Columns[ColIndex + 1]);
                //////RightDataGrid.CurrentCell = new DataGridCellInfo(RightDataGrid.CurrentCell.Item, RightDataGrid.Columns[3]);
                DataGrid.SelectedCells.Add(DataGrid.CurrentCell);
                ////LeftDataGrid.SelectedCells.Add(CurrentCell1);
                for (int i = 0; i < DataGrid.Items.Count; i++)
                {
                    if (i == PathIndex)
                    {
                        var row = DataGrid.ItemContainerGenerator.ContainerFromItem(DataGrid.Items[PathIndex]) as DataGridRow;
                        if (row != null)
                            row.Background = new SolidColorBrush(Colors.Yellow);
                    }
                    else
                    {
                        var row = DataGrid.ItemContainerGenerator.ContainerFromItem(DataGrid.Items[i]) as DataGridRow;
                        if (row != null)
                            row.Background = new SolidColorBrush(Colors.White);
                    }
                }
                this.DataGrid.ScrollIntoView(DataGrid.Items[PathIndex]);

            }
            catch { }
        }

        private void Tb_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var textBox = sender as System.Windows.Controls.TextBox;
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

        private bool CheckPathData(int PlatType)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                switch (Convert.ToInt32(dt.Rows[i][11].ToString()))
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
                            if (Convert.ToInt32((dt.Rows[i][11])) == 31)
                            {
                                if (Convert.ToInt32((dt.Rows[i][0])) == dt.Rows.Count)
                                {
                                    App.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        Common.Common.WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                        //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["CUT_DATA_EDIT"] as string, System.Windows.Application.Current.Resources["INFO"] as string);
                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请完善切削笔记录数据.  或使用鼠标右键\r\n      单击下方表格对应的切削记录，选择修改"), MessageButton.Yes, MessageLevel.None);
                                    }));
                                    return false;
                                }
                                if (Convert.ToInt32((dt.Rows[i + 1][11])) != 32)
                                {
                                    App.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        Common.Common.WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                        //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["CUT_DATA_EDIT"] as string, System.Windows.Application.Current.Resources["INFO"] as string);
                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请完善切削笔记录数据.  或使用鼠标右键\r\n      单击下方表格对应的切削记录，选择修改"), MessageButton.Yes, MessageLevel.None);
                                    }));
                                    return false;
                                }
                            }
                            if (Convert.ToInt32((dt.Rows[i][11])) == 61)
                            {
                                if (Convert.ToInt32((dt.Rows[i][0])) == dt.Rows.Count)
                                {
                                    App.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        Common.Common.WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                        //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["CUT_DATA_EDIT"] as string, System.Windows.Application.Current.Resources["INFO"] as string);
                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请完善切削笔记录数据.  或使用鼠标右键\r\n      单击下方表格对应的切削记录，选择修改"), MessageButton.Yes, MessageLevel.None);
                                    }));
                                    return false;
                                }
                                if (Convert.ToInt32((dt.Rows[i + 1][11])) != 62)
                                {
                                    App.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        Common.Common.WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                        //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["CUT_DATA_EDIT"] as string, System.Windows.Application.Current.Resources["INFO"] as string);
                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请完善切削笔记录数据.  或使用鼠标右键\r\n      单击下方表格对应的切削记录，选择修改"), MessageButton.Yes, MessageLevel.None);
                                    }));
                                    return false;
                                }
                            }

                            if (Convert.ToInt32((dt.Rows[i][11])) == 62)
                            {
                                if (Convert.ToInt32((dt.Rows[i][0])) == dt.Rows.Count)
                                {
                                    App.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        Common.Common.WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                        //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["CUT_DATA_EDIT"] as string, System.Windows.Application.Current.Resources["INFO"] as string);
                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请完善切削笔记录数据.  或使用鼠标右键\r\n      单击下方表格对应的切削记录，选择修改"), MessageButton.Yes, MessageLevel.None);
                                    }));
                                    return false;
                                }
                                if (Convert.ToInt32((dt.Rows[i + 1][11])) != 63)
                                {
                                    App.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        Common.Common.WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                        //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["CUT_DATA_EDIT"] as string, System.Windows.Application.Current.Resources["INFO"] as string);
                                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请完善切削笔记录数据.  或使用鼠标右键\r\n      单击下方表格对应的切削记录，选择修改"), MessageButton.Yes, MessageLevel.None);
                                    }));
                                    return false;
                                }
                            }

                            if (string.IsNullOrEmpty(dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(dt.Rows[i][4].ToString())
                                || string.IsNullOrEmpty(dt.Rows[i][7].ToString()) || string.IsNullOrEmpty(dt.Rows[i][8].ToString()))
                            {
                                App.Current.Dispatcher.Invoke(new Action(() =>
                                {
                                    Common.Common.WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                    //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["CUT_DATA_EDIT"] as string, System.Windows.Application.Current.Resources["INFO"] as string);
                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请完善切削笔记录数据.  或使用鼠标右键\r\n      单击下方表格对应的切削记录，选择修改"), MessageButton.Yes, MessageLevel.None);
                                }));
                                return false;
                            }
                        }
                        catch
                        { }
                        break;
                    case 2:
                        try
                        {
                            if (string.IsNullOrEmpty(dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(dt.Rows[i][4].ToString()))
                            {
                                App.Current.Dispatcher.Invoke(new Action(() =>
                                {
                                    Common.Common.WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                    //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["CUT_DATA_EDIT"] as string, System.Windows.Application.Current.Resources["INFO"] as string);
                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请完善切削笔记录数据.  或使用鼠标右键\r\n      单击下方表格对应的切削记录，选择修改"), MessageButton.Yes, MessageLevel.None);
                                }));
                                return false;
                            }
                        }
                        catch
                        { }
                        break;
                    case 4:
                    case 5:
                        try
                        {
                            if (string.IsNullOrEmpty(dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(dt.Rows[i][4].ToString())
                                || string.IsNullOrEmpty(dt.Rows[i][5].ToString()) || string.IsNullOrEmpty(dt.Rows[i][6].ToString())
                                || string.IsNullOrEmpty(dt.Rows[i][7].ToString()) || string.IsNullOrEmpty(dt.Rows[i][8].ToString()))
                            {
                                App.Current.Dispatcher.Invoke(new Action(() =>
                                {
                                    Common.Common.WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                    //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["CUT_DATA_EDIT"] as string, System.Windows.Application.Current.Resources["INFO"] as string);
                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请完善切削笔记录数据.  或使用鼠标右键\r\n      单击下方表格对应的切削记录，选择修改"), MessageButton.Yes, MessageLevel.None);
                                }));
                                return false;
                            }
                        }
                        catch
                        { }
                        break;
                }
            }
            return true;
        }

        private bool CheckLastPathData()
        {
            int i = 0;

            if (dt.Rows.Count >= 1)
                i = dt.Rows.Count - 1;
            else
                return true;


            switch (Convert.ToInt32(dt.Rows[i][11].ToString()))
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
                        if (Convert.ToInt32((dt.Rows[i][11])) == 31)
                        {
                            if (Convert.ToInt32((dt.Rows[i][0])) == dt.Rows.Count)
                            {
                                App.Current.Dispatcher.Invoke(new Action(() =>
                                {
                                    Common.Common.WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                    ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("请完善切削笔记录数据.  或使用鼠标右键\r\n      单击下方表格对应的切削记录，选择修改"), Lang.T("信息"));
                                }));
                                return false;
                            }
                            if (Convert.ToInt32((dt.Rows[i + 1][11])) != 32)
                            {
                                App.Current.Dispatcher.Invoke(new Action(() =>
                                {
                                    Common.Common.WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                    //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["CUT_DATA_EDIT"] as string, System.Windows.Application.Current.Resources["INFO"] as string);
                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请完善切削笔记录数据.  或使用鼠标右键\r\n      单击下方表格对应的切削记录，选择修改"), MessageButton.Yes, MessageLevel.None);
                                }));
                                return false;
                            }
                        }
                        if (Convert.ToInt32((dt.Rows[i][11])) == 61)
                        {
                            if (Convert.ToInt32((dt.Rows[i][0])) == dt.Rows.Count)
                            {
                                App.Current.Dispatcher.Invoke(new Action(() =>
                                {
                                    Common.Common.WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                    //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["CUT_DATA_EDIT"] as string, System.Windows.Application.Current.Resources["INFO"] as string);
                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请完善切削笔记录数据.  或使用鼠标右键\r\n      单击下方表格对应的切削记录，选择修改"), MessageButton.Yes, MessageLevel.None);
                                }));
                                return false;
                            }
                            if (Convert.ToInt32((dt.Rows[i + 1][11])) != 62)
                            {
                                App.Current.Dispatcher.Invoke(new Action(() =>
                                {
                                    Common.Common.WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                    //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["CUT_DATA_EDIT"] as string, System.Windows.Application.Current.Resources["INFO"] as string);
                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请完善切削笔记录数据.  或使用鼠标右键\r\n      单击下方表格对应的切削记录，选择修改"), MessageButton.Yes, MessageLevel.None);
                                }));
                                return false;
                            }
                        }

                        if (Convert.ToInt32((dt.Rows[i][11])) == 62)
                        {
                            if (Convert.ToInt32((dt.Rows[i][0])) == dt.Rows.Count)
                            {
                                App.Current.Dispatcher.Invoke(new Action(() =>
                                {
                                    Common.Common.WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                    //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["CUT_DATA_EDIT"] as string, System.Windows.Application.Current.Resources["INFO"] as string);
                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请完善切削笔记录数据.  或使用鼠标右键\r\n      单击下方表格对应的切削记录，选择修改"), MessageButton.Yes, MessageLevel.None);
                                }));
                                return false;
                            }
                            if (Convert.ToInt32((dt.Rows[i + 1][11])) != 63)
                            {
                                App.Current.Dispatcher.Invoke(new Action(() =>
                                {
                                    Common.Common.WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                    //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["CUT_DATA_EDIT"] as string, System.Windows.Application.Current.Resources["INFO"] as string);
                                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请完善切削笔记录数据.  或使用鼠标右键\r\n      单击下方表格对应的切削记录，选择修改"), MessageButton.Yes, MessageLevel.None);
                                }));
                                return false;
                            }
                        }

                        if (string.IsNullOrEmpty(dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(dt.Rows[i][4].ToString())
                            || string.IsNullOrEmpty(dt.Rows[i][7].ToString()) || string.IsNullOrEmpty(dt.Rows[i][8].ToString()))
                        {
                            App.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                Common.Common.WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["CUT_DATA_EDIT"] as string, System.Windows.Application.Current.Resources["INFO"] as string);
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请完善切削笔记录数据.  或使用鼠标右键\r\n      单击下方表格对应的切削记录，选择修改"), MessageButton.Yes, MessageLevel.None);
                            }));
                            return false;
                        }
                    }
                    catch
                    { }
                    break;
                case 2:
                    try
                    {
                        if (string.IsNullOrEmpty(dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(dt.Rows[i][4].ToString()))
                        {
                            App.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                Common.Common.WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["CUT_DATA_EDIT"] as string, System.Windows.Application.Current.Resources["INFO"] as string);
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请完善切削笔记录数据.  或使用鼠标右键\r\n      单击下方表格对应的切削记录，选择修改"), MessageButton.Yes, MessageLevel.None);
                            }));
                            return false;
                        }
                    }
                    catch
                    { }
                    break;
                case 4:
                case 5:
                    try
                    {
                        if (string.IsNullOrEmpty(dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(dt.Rows[i][4].ToString())
                            || string.IsNullOrEmpty(dt.Rows[i][5].ToString()) || string.IsNullOrEmpty(dt.Rows[i][6].ToString())
                            || string.IsNullOrEmpty(dt.Rows[i][7].ToString()) || string.IsNullOrEmpty(dt.Rows[i][8].ToString()))
                        {
                            App.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                Common.Common.WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                //System.Windows.MessageBox.Show(System.Windows.Application.Current.Resources["CUT_DATA_EDIT"] as string, System.Windows.Application.Current.Resources["INFO"] as string);
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请完善切削笔记录数据.  或使用鼠标右键\r\n      单击下方表格对应的切削记录，选择修改"), MessageButton.Yes, MessageLevel.None);
                            }));
                            return false;
                        }
                    }
                    catch
                    { }
                    break;
            }

            return true;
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
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Z轴上升到安全位异常，异常消息：") + EnumTool.GetEnumDescription(em), MessageButton.Yes, MessageLevel.None);
            }
        }
        /// <summary>
        /// R轴旋转逻辑 待封装
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Angle_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            if (state == TaskState.WORK) return;
            bool value = true;
            if (Cb_AngleSelect.Text == "0")
            {
                value = false;
            }
            Task task = new Task(() =>
            {
                state = TaskState.WORK;
                SetCursor(true, value);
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
                //        double imgWidth = img.Width;
                //        double imgHeight = img.Height;
                //        rotateLeft.CenterX = img.ActualWidth / 2;
                //        rotateLeft.CenterY = img.ActualHeight / 2;
                //        if (value)
                //        {
                //            global.IsRotateAngle = false;
                //            rotateLeft.Angle = 0;
                //        }
                //        else
                //        {
                //            global.IsRotateAngle = true;
                //            rotateLeft.Angle = 90;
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
        private void Rb_Path1_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (CheckLastPathData() == false)
            {
                // RestRbSelect(CurrPathType);
                e.Handled = true;
                return;
            }
        }

        private void Rb_1Mill_Checked(object sender, RoutedEventArgs e)
        {
            if (Rb_1Mill.Focusable)
            {
                Cb_AngleSelect.Visibility = Visibility.Collapsed;
                Btn_Angle.Visibility = Visibility.Collapsed;
                Rb_Path2.Visibility = Visibility.Visible;
                Rb_Path3.Visibility = Visibility.Visible;
                Rb_Path4.Visibility = Visibility.Visible;
                Rb_Path5.Visibility = Visibility.Visible;
                Rb_Path6.Visibility = Visibility.Visible;
                Cb_Again.Visibility = Visibility.Visible;
                Cb_Return.Visibility = Visibility.Visible;
            }
            SetCursor(false);
        }

        private void Rb_1Mill_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Rb_1Mill.Focusable)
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
            }
        }

        private void Rb_2Saw_Checked(object sender, RoutedEventArgs e)
        {
            if (Rb_2Saw.Focusable)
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
                Rb_Path1.IsChecked = true;
            }
            SetCursor(true, true);
        }

        private void Rb_2Saw_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Rb_2Saw.Focusable)
            {
                Cb_AngleSelect.Visibility = Visibility.Collapsed;
                Btn_Angle.Visibility = Visibility.Collapsed;
                Rb_Path2.Visibility = Visibility.Visible;
                Rb_Path3.Visibility = Visibility.Visible;
                Rb_Path4.Visibility = Visibility.Visible;
                Rb_Path5.Visibility = Visibility.Visible;
                Rb_Path6.Visibility = Visibility.Visible;
                Cb_Again.Visibility = Visibility.Visible;
                Cb_Return.Visibility = Visibility.Visible;
            }
        }

        private void DeletePath(int rowIndexM)
        {
            try
            {

                switch (Convert.ToInt32(dt.Rows[rowIndexM][11]))
                {
                    case 1:
                    case 2:
                    case 4:
                    case 5:
                        dt.Rows.RemoveAt(rowIndexM);
                        for (int i = 0; i < dt.Rows.Count; i++)
                            dt.Rows[i][0] = (i + 1).ToString();
                        if (rowIndexM > 0)
                            rowIndexM--;
                        break;
                    case 31:
                        dt.Rows.RemoveAt(rowIndexM + 1);
                        dt.Rows.RemoveAt(rowIndexM);
                        for (int i = 0; i < dt.Rows.Count; i++)
                            dt.Rows[i][0] = (i + 1).ToString();
                        if (rowIndexM > 0)
                            rowIndexM--;
                        break;
                    case 32:
                        dt.Rows.RemoveAt(rowIndexM);
                        dt.Rows.RemoveAt(rowIndexM - 1);
                        for (int i = 0; i < dt.Rows.Count; i++)
                            dt.Rows[i][0] = (i + 1).ToString();
                        if (rowIndexM - 1 > 0)
                            rowIndexM -= 2;
                        break;
                    case 61:
                        dt.Rows.RemoveAt(rowIndexM + 2);
                        dt.Rows.RemoveAt(rowIndexM + 1);
                        dt.Rows.RemoveAt(rowIndexM);
                        for (int i = 0; i < dt.Rows.Count; i++)
                            dt.Rows[i][0] = (i + 1).ToString();
                        if (rowIndexM > 0)
                            rowIndexM--;
                        break;
                    case 62:
                        dt.Rows.RemoveAt(rowIndexM + 1);
                        dt.Rows.RemoveAt(rowIndexM);
                        dt.Rows.RemoveAt(rowIndexM - 1);
                        for (int i = 0; i < dt.Rows.Count; i++)
                            dt.Rows[i][0] = (i + 1).ToString();
                        if (rowIndexM - 1 > 0)
                            rowIndexM -= 2;

                        break;
                    case 63:
                        dt.Rows.RemoveAt(rowIndexM);
                        dt.Rows.RemoveAt(rowIndexM - 1);
                        dt.Rows.RemoveAt(rowIndexM - 2);
                        for (int i = 0; i < dt.Rows.Count; i++)
                            dt.Rows[i][0] = (i + 1).ToString();
                        if (rowIndexM - 2 > 0)
                            rowIndexM -= 3;
                        break;
                }

                RefreshDataGridFun();
            }
            catch { }
        }

        /// <summary>
        /// 禁用相机轴辅助运动功能
        /// </summary>
        public void DisableCameraPopup()
        {
            //if (CameraPopup.IsOpen)
            //{
            Bt_XLeft.Focusable = false;
            Bt_XRight.Focusable = false;
            Bt_YButton.Focusable = false;
            Bt_YTop.Focusable = false;
            Bt_ZUp.Focusable = false;
            Bt_ZDown.Focusable = false;
            Bt_Camera.Focusable = false;
            Btn_CameraFocalDistance.Focusable = false;
            DataGrid.Focusable = false;
            //DataGrid.IsEnabled = false;
            Cb_AngleSelect.Focusable = false;
            Btn_Angle.Focusable = false;
            Bt_CutVision.Focusable = false;
            //}
            //else
            //{
            //    DataGrid.Focusable = false;
            //}
        }

        /// <summary>
        /// 整版扫描时禁用界面按钮
        /// </summary>
        /// <param name="state"></param>
        public void DisableControl(bool state)
        {
            Dispatcher.Invoke(new Action(() =>
            {
                DataGrid.IsEnabled = state;
                Operation.IsEnabled = state;
                Bt_Save.IsEnabled = state;
                Bt_Exit.IsEnabled = state;
                grid.IsEnabled = state;
                img1.IsEnabled = state;
                canvas1.IsEnabled = state;
            }));
        }
        public bool EnableCursor = false;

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

        /// <summary>
        /// 切割参数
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
                    if (dt.Rows[PathIndex][2].ToString() == "100")
                    {
                        string ID = dt.Rows[PathIndex][14].ToString();
                        EdgeInspectJob job = new EdgeInspectJob();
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
                    if (dt.Rows[PathIndex][2].ToString() == "100")
                    {
                        if (global.IsDoubleSpindles)
                        {
                            options.PixelResolutionX = global.systemParameter.ResolutionX2;
                            options.PixelResolutionY = global.systemParameter.ResolutionY2;
                        }
                        string ID = dt.Rows[PathIndex][14].ToString();
                        EdgeInspectJob job = new EdgeInspectJob();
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

                        job = global.VisionCut.OpenSetupDialog((Bitmap)bitmap.Clone(), job, options);
                        if(job!=null)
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

        private void Cb_VisionCutCheck_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_VisionCutCheck.Focusable)
            {
                Cb_VisionCutCheck.Focusable = false;
                Rb_Path2.IsChecked = true;
            }
        }

        private void Cb_VisionCutCheck_Unchecked(object sender, RoutedEventArgs e)
        {
            Cb_VisionCutCheck.Focusable = false;
        }
    }
}
