using Seprays.Model.Localization;
using HalconDotNet;
using Seprays.Core;
using ZMSYSTEM.Common;
using Seprays.Core.Tools;
using Seprays.Motion;
using Seprays.Platform;
using Seprays.Vision;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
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
using Seprays.Model;
using Seprays.Core.Control;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;

namespace ZMSYSTEM.UI.Pages
{
    /// <summary>
    /// SimulatedPage.xaml 的交互逻辑
    /// </summary>
    public partial class SimulatedPage : Page, IPageBase
    {
        private const string ThisFile = "SimulatedPage";
        private int status1 = 1;
        private int status2 = 1;
        private int status3 = 1;
        private int status5 = 1;
        private int status6 = 1;
        private int status7 = 1;
        private int Xaxis = 100;
        private int Yaxis = 100;
        private int Zaxis = 100;
        private int err = 0;
        private int MoErr = 0;
        private bool ShiftingAppointStatus;
        private int ShiftingAppointPathStatus = 1;
        public static int MSINDEX = 0;
        private bool MSELECT = false;
        private List<DataTable> ds = new List<DataTable>();
        public delegate void RefreshDataGridHandler();
        public event RefreshDataGridHandler RefreshDataGridFun;
        //private PointF CurPoint1 = new PointF();
        //private PointF CurPoint2 = new PointF();
        private LRParam lParamOrg;
        private LRParam rParamOrg;
        public static int PathIndex = 0;
        public static bool Update = false;
        private PointF orgPointF = new PointF();
        private Line lineD = new Line();
        private Line lineV = new Line();
        private Line lineH = new Line();
        private Line lineV1 = new Line();
        private Line lineV2 = new Line();
        private Line lineH1 = new Line();
        private Line lineH2 = new Line();
        private double canvasWidth = 0;
        private double canvasHeight = 0;
        private ManualResetEvent updateEvent = new ManualResetEvent(false);
        public static bool uRun = false;
        private bool sRun = false;
        private bool cutDownBtnUp = false;
        public static bool run = false;
        public static bool INITCOMPLETE = false;
        //是否启用键盘方向键
        bool bkeyIsEnable = true;

        public static int USTEP = 0;
        public SimulatedPage()
        {

            InitializeComponent();
         
        }

        /// <summary>
        /// 慢速
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Rb_Speed1_Checked(object sender, RoutedEventArgs e)
        {
            if (global.CurrPlat.PlatName == 1)
            {
                global.leftParameter.SimulatedSpeed = 2;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                global.rightParameter.SimulatedSpeed = 2;
            }
        }

        /// <summary>
        /// 中速
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Rb_Speed2_Checked(object sender, RoutedEventArgs e)
        {
            if (global.CurrPlat.PlatName == 1)
            {
                global.leftParameter.SimulatedSpeed = 8;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                global.rightParameter.SimulatedSpeed = 8;
            }
        }

        /// <summary>
        /// 快速
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Rb_Speed3_Checked(object sender, RoutedEventArgs e)
        {
            if (global.CurrPlat.PlatName == 1)
            {
                global.leftParameter.SimulatedSpeed = 16;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                global.rightParameter.SimulatedSpeed = 16;
            }
        }

        /// <summary>
        /// 开始
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Start_Click(object sender, RoutedEventArgs e)
        {
            Btn_Start.Focusable = false;
            if (status1 == 1)
            {
                status1 = 2;
                Btn_BackPoint.IsEnabled = false;
                Btn_NextPoint.IsEnabled = false;
                Btn_CutDown.IsEnabled = false;
                Btn_Program5.IsEnabled = false;
                Btn_Program6.IsEnabled = false;
                Btn_Program7.IsEnabled = false;
                Cb_MarkGroupSelect.IsEnabled = false;
                Btn_Pause.IsEnabled = false;
                Bt_Save.IsEnabled = false;
                Btn_Start.Style = FindResource("ButtonStyle15") as Style;
                if (status2 == 2)
                {
                    status2 = 2;
                    Btn_Pause_Click(null, null);
                }
                else
                {
                    run = false;
                    sRun = false;
                    global.motion.StopAll(ref err, 2);
                    status3 = 2;
                    Btn_Stop_Click(null, null);
                    try
                    {
                        if (global.CurrPlat.PlatName == 1)
                        {
                            global.leftParameter.SimulatedStopTime = Convert.ToSingle(Tb_StopTime.Text);
                        }
                        else if (global.CurrPlat.PlatName == 2)
                        {
                            global.rightParameter.SimulatedStopTime = Convert.ToSingle(Tb_StopTime.Text);
                        }
                    }
                    catch
                    {
                        global.leftParameter.SimulatedStopTime = 0.5f;
                    }

                    Thread simulatedThread = new Thread(SimulatedThreadFun);
                    simulatedThread.IsBackground = true;
                    simulatedThread.Start();
                }
            }
            else
            {
                status1 = 1;
                run = false;
                sRun = false;
                Btn_BackPoint.IsEnabled = true;
                Btn_NextPoint.IsEnabled = true;
                Btn_CutDown.IsEnabled = true;
                Btn_Program5.IsEnabled = true;
                Btn_Program6.IsEnabled = true;
                Btn_Program7.IsEnabled = true;
                Cb_MarkGroupSelect.IsEnabled = true;
                Btn_Pause.IsEnabled = true;
                Btn_Stop.IsEnabled = true;
                Bt_Save.IsEnabled = true;

                if (global.motion.Handle != (IntPtr)0)
                {
                    //zmcaux.ZAux_Direct_Rapidstop(global.motion.Handle, 2);
                    global.motion.StopAll(ref err, 2);
                }
                Btn_Start.Style = FindResource("ButtonStyle14") as Style;
            }

        }
        private void SimulatedThreadFun()
        {
            this.Dispatcher.Invoke(new Action(() =>
            {
                MainWindow.cameraPage.canvas.IsEnabled = false;
            }));
            run = true;
            sRun = true;
            PointF curPointF0 = new PointF();
            PointF curPointF1 = new PointF();
            PointF curPointF = new PointF();
            PointF pointF0 = new PointF();
            PointF pointF = new PointF();
            //float stopTime = 0.5f;
            AxisParameter parameter = new AxisParameter();
            if (global.CurrPlat.PlatName == 1)
            {
                parameter.speed = global.leftParameter.SimulatedSpeed;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                parameter.speed = global.rightParameter.SimulatedSpeed;
            }
            int angle = 0;
            CutterType cutterModel = CutterType.Milling;
            string msg = "";
            float cameraFocal = 0;
            int[] axislist = { Xaxis, Yaxis };
            float[] poslist = new float[2];
            if (global.CurrPlat.PlatName == 1)
            {
                cameraFocal = global.leftParameter.CameraFocalDistance;
                PathIndex = global.leftParameter.CutAmountStart - 1;
                if (global.leftParameter.Workpiece > 1)
                {
                    PathIndex = 0;
                }
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                cameraFocal = global.rightParameter.CameraFocalDistance;
                PathIndex = global.rightParameter.CutAmountStart - 1;
                if (global.rightParameter.Workpiece > 1)
                {
                    PathIndex = 0;
                }
            }

            //移动相机到焦点位
            bool ret = global.motion.Move(Zaxis, cameraFocal, true, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = global.motion.WaitAxis(Zaxis, cameraFocal, 0.1f, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            START:
            if (global.CurrPlat.PlatName == 1)
            {
                if (global.leftParameter.Workpiece <= 1)
                {
                    if (PathIndex >= global.leftParameter.dt.Rows.Count || PathIndex >= global.leftParameter.CutAmountEnd)
                    {
                        sRun = false;
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Btn_Start_Click(null, null);
                            MainWindow.cameraPage.canvas.IsEnabled = true;
                        }));
                        return;
                    }
                    if (global.leftParameter.CutAmountAppoint)
                    {
                        for (int i = PathIndex + 1 - Convert.ToInt32(global.leftParameter.appointDt.Rows[0][0].ToString()); i < global.leftParameter.appointDt.Rows.Count; i++)
                        {
                            if (Convert.ToBoolean(global.leftParameter.appointDt.Rows[i][2].ToString()))
                            {
                                break;
                            }
                            else
                            {
                                PathIndex++;
                            }
                        }
                    }
                }
                else
                {
                    if (PathIndex >= global.leftParameter.dt.Rows.Count)
                    {

                        sRun = false;
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Btn_Start_Click(null, null);
                            MainWindow.cameraPage.canvas.IsEnabled = true;
                        }));
                        return;
                    }
                }

                pointF = new PointF();
                pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][3].ToString());
                pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][4].ToString());
                curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                poslist = new float[] { curPointF.X, curPointF.Y };

                //先旋转R轴

                cutterModel = (CutterType)Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][13].ToString());
                if (cutterModel == CutterType.Saw)
                {
                    angle = Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][12].ToString());
                }

            }
            else if (global.CurrPlat.PlatName == 2)
            {
                if (global.rightParameter.Workpiece <= 1)
                {
                    if (PathIndex >= global.rightParameter.dt.Rows.Count || PathIndex >= global.rightParameter.CutAmountEnd)
                    {
                        sRun = false;
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Btn_Start_Click(null, null);
                            MainWindow.cameraPage.canvas.IsEnabled = true;
                        }));
                        return;
                    }
                    if (global.rightParameter.CutAmountAppoint)
                    {

                        for (int i = PathIndex + 1 - Convert.ToInt32(global.rightParameter.appointDt.Rows[0][0].ToString()); i < global.rightParameter.appointDt.Rows.Count; i++)
                        {
                            if (Convert.ToBoolean(global.rightParameter.appointDt.Rows[i][2].ToString()))
                            {
                                break;
                            }
                            else
                            {
                                PathIndex++;
                            }
                        }

                    }
                }
                else
                {
                    if (PathIndex >= global.rightParameter.dt.Rows.Count)
                    {
                        sRun = false;
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Btn_Start_Click(null, null);
                        }));
                        return;
                    }
                }
                //先旋转R轴
                cutterModel = (CutterType)Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][13].ToString());
                if (cutterModel == CutterType.Saw)
                {
                    angle = Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][12].ToString());
                }
                pointF = new PointF();
                pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][3].ToString());
                pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][4].ToString());
                curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2); ;
                poslist = new float[] { curPointF.X, curPointF.Y };
            }
            //先旋转r轴
            if (!sRun)
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    MainWindow.cameraPage.canvas.IsEnabled = true;
                }));
                return;
            }
            if (cutterModel == CutterType.Saw)
            {
                if (angle == 0)
                {
                    ret = global.CurrCut.AxisRRotateForUI(false, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    MainWindow.cameraPage.SetCursor(true, false);

                }
                else
                {
                    ret = global.CurrCut.AxisRRotateForUI(true, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    MainWindow.cameraPage.SetCursor(true, true);

                }
            }
            else
            {
                MainWindow.cameraPage.SetCursor(false, false);
            }

            if (!sRun)
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    MainWindow.cameraPage.canvas.IsEnabled = true;
                }));
                return;
            }
            ret = global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = global.motion.WaitAxis(axislist, poslist, 0.1f, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //Dispatcher.Invoke(new Action(() =>
            //{
                MainWindow.mainWindow.RefreshDataGridPos(global.CurrPlat.PlatName, PathIndex, 3);
                //stopTime =Convert.ToSingle( Tb_StopTime.Text);
            //}));
            if (!sRun)
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    MainWindow.cameraPage.canvas.IsEnabled = true;
                }));
                return;
            }
          
            Thread.Sleep((int)(global.leftParameter.SimulatedStopTime * 1000));
            
            try
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    switch (Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][11].ToString()))
                    {
                        case 1:
                        case 31:
                        case 32:
                        case 61:
                        case 62:
                        case 63:

                            pointF = new PointF();
                            pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][7].ToString());
                            pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][8].ToString());
                            curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                            poslist = new float[] { curPointF.X, curPointF.Y };

                            ret = global.motion.InterpolationMove(axislist.Length, axislist, poslist, parameter, true, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = global.motion.WaitAxis(axislist, poslist, 0.1f, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            if (!sRun)
                            {
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.canvas.IsEnabled = true;
                                }));
                                return;
                            }
                            PathIndex++;
                            Thread.Sleep((int)(global.leftParameter.SimulatedStopTime * 1000));
                            goto START;
                        case 2:
                            PathIndex++;
                            Thread.Sleep((int)(global.leftParameter.SimulatedStopTime * 1000));
                            goto START;
                        case 4:

                            pointF0 = new PointF();
                            pointF0.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][5].ToString());
                            pointF0.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][6].ToString());
                            curPointF0 = CutTool.CalibratedCoordinate(pointF0, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                            pointF = new PointF();
                            pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][7].ToString());
                            pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][8].ToString());
                            curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                            poslist = new float[] { curPointF.X, curPointF.Y };
                            float[] midlist = { curPointF0.X, curPointF0.Y, curPointF.X, curPointF.Y };

                            ret = global.motion.MoveCirc(2, axislist, midlist, parameter, true, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = global.motion.WaitAxis(axislist, poslist, 0.1f, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            if (!sRun)
                            {
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.canvas.IsEnabled = true;
                                }));
                                return;
                            }
                            PathIndex++;
                            Thread.Sleep((int)(global.leftParameter.SimulatedStopTime * 1000));

                            goto START;
                        case 5:

                            float X, Y, R;
                            pointF0 = new PointF();
                            pointF0.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][5].ToString());
                            pointF0.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][6].ToString());
                            PointF pointF1 = new PointF();
                            pointF1.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][7].ToString());
                            pointF1.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][8].ToString());

                            pointF = new PointF();
                            pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][3].ToString());
                            pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][4].ToString());
                            CutTool.CalculateCicular(pointF, pointF0, pointF1, out X, out Y, out R);
                            pointF0.X = X;
                            pointF0.Y = Y;

                            curPointF0 = CutTool.CalibratedCoordinate(pointF0, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                            curPointF1 = CutTool.CalibratedCoordinate(pointF1, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                            curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                            poslist = new float[] { curPointF.X, curPointF.Y };
                            float[] midlist1 = { curPointF0.X, curPointF0.Y };
                            float[] midlist2 = { curPointF0.X - curPointF.X, curPointF0.Y - curPointF.Y };
                            pointF0.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][5].ToString());
                            pointF0.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][6].ToString());
                            int dir = CutTool.DirectionCircle(pointF, pointF0, pointF1);

                            //ret = global.motion.MoveMEclipse(2, axislist, poslist[0], poslist[1], midlist1[0], midlist1[1], dir, R, R, parameter, true, ref err);
                            //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            ret = global.motion.MoveMEclipse(2, axislist, 0, 0, midlist2[0], midlist2[1], dir, R, R, parameter, false, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = global.motion.WaitAxis(axislist, poslist, 0.1F, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            if (!sRun)
                            {
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.canvas.IsEnabled = true;
                                }));
                                return;
                            }
                            PathIndex++;
                            Thread.Sleep((int)(global.leftParameter.SimulatedStopTime * 1000));

                            goto START;
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    switch (Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][11].ToString()))
                    {
                        case 1:
                        case 31:
                        case 32:
                        case 61:
                        case 62:
                        case 63:

                            pointF = new PointF();
                            pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][7].ToString());
                            pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][8].ToString());
                            curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                            poslist = new float[] { curPointF.X, curPointF.Y };
                            ret = global.motion.InterpolationMove(axislist.Length, axislist, poslist, parameter, true, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = global.motion.WaitAxis(axislist, poslist, 0.1f, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            if (!sRun)
                            {
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.canvas.IsEnabled = true;
                                }));
                                return;
                            }
                            PathIndex++;
                            Thread.Sleep((int)(global.rightParameter.SimulatedStopTime * 1000));
                            goto START;
                        case 2:
                            PathIndex++;
                            Thread.Sleep((int)(global.rightParameter.SimulatedStopTime * 1000));
                            goto START;
                        case 4:

                            pointF0 = new PointF();
                            pointF0.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][5].ToString());
                            pointF0.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][6].ToString());
                            curPointF0 = CutTool.CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                            pointF = new PointF();
                            pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][7].ToString());
                            pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][8].ToString());
                            curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                            poslist = new float[] { curPointF.X, curPointF.Y };
                            float[] midlist = { curPointF0.X, curPointF0.Y, curPointF.X, curPointF.Y };

                            parameter.speed = global.rightParameter.SimulatedSpeed;
                            ret = global.motion.MoveCirc(2, axislist, midlist, parameter, true, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = global.motion.WaitAxis(axislist, poslist, 0.1f, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            if (!sRun)
                            {
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.canvas.IsEnabled = true;
                                }));
                                return;
                            }
                            PathIndex++;
                            Thread.Sleep((int)(global.rightParameter.SimulatedStopTime * 1000));

                            goto START;
                        case 5:

                            float X, Y, R;
                            pointF0 = new PointF();
                            pointF0.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][5].ToString());
                            pointF0.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][6].ToString());
                            PointF pointF1 = new PointF();
                            pointF1.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][7].ToString());
                            pointF1.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][8].ToString());

                            pointF = new PointF();
                            pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][3].ToString());
                            pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][4].ToString());
                            CutTool.CalculateCicular(pointF, pointF0, pointF1, out X, out Y, out R);
                            pointF0.X = X;
                            pointF0.Y = Y;
                            //PointF pointF2 = CalculateCirclePointF(pointF, pointF1, X, Y, R);
                            curPointF0 = CutTool.CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                            curPointF1 = CutTool.CalibratedCoordinate(pointF1, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                            curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                            poslist = new float[] { curPointF.X, curPointF.Y };
                            float[] midlist1 = { curPointF0.X, curPointF0.Y };
                            float[] midlist2 = { curPointF0.X - curPointF.X, curPointF0.Y - curPointF.Y };

                            pointF0.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][5].ToString());
                            pointF0.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][6].ToString());
                            int dir = CutTool.DirectionCircle(pointF, pointF0, pointF1);

                            AxisParameter parameter1 = new AxisParameter();
                            parameter1.speed = global.rightParameter.SimulatedSpeed;

                            //ret = global.motion.MoveMEclipse(2, axislist, poslist[0], poslist[1], midlist1[0], midlist1[1], dir, R, R, true, ref err);
                            //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = global.motion.MoveMEclipse(2, axislist, 0, 0, midlist2[0], midlist2[1], dir, R, R, parameter, false, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            ret = global.motion.WaitAxis(axislist, poslist, 0.1F, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            if (!sRun)
                            {
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.canvas.IsEnabled = true;
                                }));
                                return;
                            }
                            PathIndex++;
                            Thread.Sleep((int)(global.rightParameter.SimulatedStopTime * 1000));

                            goto START;
                    }
                }
            }
            catch { }

            run = false;
            sRun = false;
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                Btn_Start_Click(null, null);
                MainWindow.cameraPage.canvas.IsEnabled = true;
            }));
            return;
        ERR:
            if (!sRun)
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    MainWindow.cameraPage.canvas.IsEnabled = true;
                }));
                return;
            }
            run = false;
            sRun = false;
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                Btn_Start_Click(null, null);
                MainWindow.cameraPage.canvas.IsEnabled = true;
            }));
            msg += Lang.T("模拟运动异常，请关闭模拟窗体，重新模拟") /*+ Common.Common.GetErrDescription(err)*/;
            MessageBox.Show(msg);
            return;
        }


        /// <summary>
        /// 暂停
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Pause_Click(object sender, RoutedEventArgs e)
        {
            Btn_Pause.Focusable = false;
            if (status2 == 1)
            {
                status2 = 2;
                Btn_Pause.Style = FindResource("ButtonStyle17") as Style;
                global.motion.MovePauseAll(0, ref err);
                //global.motion.MovePauseAll(1, ref err);
                //global.motion.MovePauseAll(2, ref err);
                //global.motion.MovePauseAll(3, ref err);
                //updateEvent.Reset();
                global.IsPause = true;

                Btn_Stop.IsEnabled = false;
                Btn_Start.IsEnabled = false;

                //status1 = 1;
                //Btn_Start.Style = FindResource("ButtonStyle14") as Style;

            }
            else
            {
                status2 = 1;
                Btn_Pause.Style = FindResource("ButtonStyle16") as Style;
                global.IsPause = false;

                Btn_Stop.IsEnabled = true;
                Btn_Start.IsEnabled = true;

                global.motion.MoveResumeAll(ref err);
            }
        }

        /// <summary>
        /// 停止
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Stop_Click(object sender, RoutedEventArgs e)
        {
            Btn_Stop.Focusable = false;
            if (status3 == 1)
            {
                status3 = 2;
                Btn_Stop.Style = FindResource("ButtonStyle19") as Style;
                sRun = false;

                Btn_BackPoint.IsEnabled = true;
                Btn_NextPoint.IsEnabled = true;
                Btn_CutDown.IsEnabled = true;
                Btn_Program5.IsEnabled = true;
                Btn_Program6.IsEnabled = true;
                Btn_Program7.IsEnabled = true;

                Btn_Pause.IsEnabled = false;
                Btn_Start.IsEnabled = false;

                global.motion.StopAll(ref err, 2);
                status1 = 2;
                Btn_Start_Click(null, null);
                status2 = 2;
                Btn_Pause_Click(null, null);

                MainWindow.cameraPage.canvas.IsEnabled = true;
            }
            else
            {
                status3 = 1;

                Btn_Pause.IsEnabled = true;
                Btn_Start.IsEnabled = true;

                Btn_Stop.Style = FindResource("ButtonStyle18") as Style;
            }
        }

        /// <summary>
        /// 关闭
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //修正按钮未关闭时，提醒关闭
            if (status6 == 2)
            {
                MessageBox.Show(Lang.T("修正按钮已打开，请先关掉修正按钮再关闭界面"), Lang.T("提示"), MessageBoxButton.OK);
                return;
            }
            MainWindow.cameraPage.Cb_EnableCursor.Visibility = Visibility.Visible;
            MainWindow.cameraPage.Cb_MillingCutterMarkLine.Visibility = Visibility.Visible;
            MainWindow.cameraPage.Cb_MillingCutterMarkLine.IsChecked = false;

            MainWindow.cameraPage.Btn_Grage.Visibility = Visibility.Visible;

            global.motion.StopAll(ref err, 2);
            status2 = 2;
            Btn_Pause_Click(null, null);

            uRun = true;
            run = false;
            MainWindow.mainWindow.MainControlEnable37(true);
            Common.Common.CloseAllLed();


          //  if (MessageBox.Show(System.Windows.Application.Current.Resources["SAVE_PROGRAM"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
            {
                INITCOMPLETE = false;
                MSINDEX = 0;
                sRun = false;
                cutDownBtnUp = false;
                global.motion.StopAll(ref err, 2);
                global.motion.MoveResumeAll(ref err);
                global.motion.StopAll(ref err, 2);
                global.cameraOne.UserSetSave();
                global.leftParameter.BtSt = -1;
                global.leftParameter.KeySt = -1;
                global.leftParameter.BaseMarkPoint1St = false;
                global.leftParameter.BaseMarkPoint2St = false;
                global.rightParameter.BtSt = -1;
                global.rightParameter.KeySt = -1;
                global.rightParameter.BaseMarkPoint1St = false;
                global.rightParameter.BaseMarkPoint2St = false;
                if (global.CurrPlat.PlatName == 1)
                {
                    try
                    {
                        global.leftParameter.SimulatedStopTime = Convert.ToSingle(Tb_StopTime.Text);
                        global.leftParameter.SimulatedSpeed1 = Rb_Speed1.IsChecked.Value;
                        global.leftParameter.SimulatedSpeed2 = Rb_Speed2.IsChecked.Value;
                        global.leftParameter.SimulatedSpeed3 = Rb_Speed3.IsChecked.Value;
                        if (lParamOrg != null)
                        {
                            lParamOrg.CurMarkPoint1.X = global.leftParameter.CurMarkPoint1.X;
                            lParamOrg.CurMarkPoint1.Y = global.leftParameter.CurMarkPoint1.Y;
                            lParamOrg.CurMarkPoint2.X = global.leftParameter.CurMarkPoint2.X;
                            lParamOrg.CurMarkPoint2.Y = global.leftParameter.CurMarkPoint2.Y;

                            if (global.leftParameter.Workpiece > 1)
                            {
                                if (lParamOrg != null)
                                {
                                    ds[Cb_MarkGroupSelect.SelectedIndex] = global.leftParameter.dt.Copy();
                                    ResetDataTable(1);
                                }
                            }
                            if (!Common.Common.CompareObj(lParamOrg, global.leftParameter))
                            {
                                if (MessageBox.Show(Lang.T("是否保存程序"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
                                {
                                    try
                                    {
                                        RefreshDataGridFun();
                                        global.cameraOne.UserSetSave();
                                    }
                                    catch { }
                                    if (!Directory.Exists(global.systemParameter.LeftProjPath))
                                    {
                                        Directory.CreateDirectory(global.systemParameter.LeftProjPath);
                                    }
                                    Common.Common.SaveProductData(true);
                                }
                                else
                                {
                                    BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.LeftProjPath, global.systemParameter.LeftProjName);
                                    global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;
                                }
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
                        global.rightParameter.SimulatedStopTime = Convert.ToSingle(Tb_StopTime.Text);
                        global.rightParameter.SimulatedSpeed1 = Rb_Speed1.IsChecked.Value;
                        global.rightParameter.SimulatedSpeed2 = Rb_Speed2.IsChecked.Value;
                        global.rightParameter.SimulatedSpeed3 = Rb_Speed3.IsChecked.Value;
                        if (rParamOrg != null)
                        {
                            rParamOrg.CurMarkPoint1.X = global.rightParameter.CurMarkPoint1.X;
                            rParamOrg.CurMarkPoint1.Y = global.rightParameter.CurMarkPoint1.Y;
                            rParamOrg.CurMarkPoint2.X = global.rightParameter.CurMarkPoint2.X;
                            rParamOrg.CurMarkPoint2.Y = global.rightParameter.CurMarkPoint2.Y;

                            if (global.rightParameter.Workpiece > 1)
                            {
                                if (rParamOrg != null)
                                {
                                    ds[Cb_MarkGroupSelect.SelectedIndex] = global.rightParameter.dt.Copy();
                                    ResetDataTable(2);
                                }
                            }
                            if (!Common.Common.CompareObj(rParamOrg, global.rightParameter))
                            {
                                if (MessageBox.Show(Lang.T("是否保存程序"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
                                {
                                    try
                                    {
                                        global.cameraOne.UserSetSave();
                                    }
                                    catch { }
                                    if (!Directory.Exists(global.systemParameter.RightProjPath))
                                    {
                                        Directory.CreateDirectory(global.systemParameter.RightProjPath);
                                    }
                                    Common.Common.SaveProductData(false);
                                }
                                else
                                {
                                    BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.RightProjPath, global.systemParameter.RightProjName);
                                    global.rightParameter = BinaryFormatterClass.Deserialize() as LRParam;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MyLog.ErrLog(" ERR:" + ex);
                    }
                }

                MainWindow.mainWindow.RefreshDataGridFun();
            }

            MainWindow.cameraPage.img.Visibility = Visibility.Visible;
            MainWindow.cameraPage.rect2.Visibility = Visibility.Visible;
            MainWindow.cameraPage.ellipse.Visibility = Visibility.Visible;
            if (global.systemParameter.spindlesType == SpindlesType.Saw)
            {
                MainWindow.cameraPage.ellipse.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.rect1.Visibility = Visibility.Hidden;
            }
            lineV.Visibility = Visibility.Visible;
            lineH.Visibility = Visibility.Visible;
            DeletePath();
            //MainWindow.cameraPage.canvas.Children.Remove(lineV);
            //MainWindow.cameraPage.canvas.Children.Remove(lineH);
            //MainWindow.cameraPage.canvas.Children.Remove(lineD);
            //MainWindow.cameraPage.canvas.Children.Remove(lineV1);
            //MainWindow.cameraPage.canvas.Children.Remove(lineV2);
            //MainWindow.cameraPage.canvas.Children.Remove(lineH1);
            //MainWindow.cameraPage.canvas.Children.Remove(lineH2);

            MainWindow.mainWindow.RightDataGrid.IsEnabled = false;
            MainWindow.mainWindow.LeftDataGrid.IsEnabled = false;
            MainWindow.mainWindow.ShowMainMenu();
            MainWindow.cameraPage.canvas.IsEnabled = true;
            MainWindow.mainWindow.sidePanel.Visibility = Visibility.Visible;
            global.CurrCut.MoveToCameraFocalDistance(false, false, ref err);
            Common.Common.MoveRToSafe(ref err);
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

        private void Tb_StopTime_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var textBox = sender as TextBox;
            //这是对中文值的判断
            if (textBox == null) return;

            Regex numbeRegex = new Regex("^[.][0-9]+$|^[0-9]*[.]{0,1}[0-9]*$");
            e.Handled =
                    !numbeRegex.IsMatch(
                        textBox.Text.Insert(
                            textBox.SelectionStart, e.Text));
            textBox.Text = textBox.Text.Trim();
        }

        private void Tb_StopTime_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    global.leftParameter.SimulatedStopTime = Convert.ToSingle(Tb_StopTime.Text);
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    global.rightParameter.SimulatedStopTime = Convert.ToSingle(Tb_StopTime.Text);
                }
            }
            catch { }
        }

        /// <summary>
        /// 上一点
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_BackPoint_Click(object sender, RoutedEventArgs e)
        {
            global.motion.StopAll(ref err, 2);
            status2 = 2;
            Btn_Pause_Click(null, null);
            //global.isKeyUnEnable = true;
            bkeyIsEnable = false;
            Btn_Start.IsEnabled = false;
            Btn_Pause.IsEnabled = false;
            Btn_Stop.IsEnabled = false;
            Btn_BackPoint.IsEnabled = false;
            Btn_NextPoint.IsEnabled = false;
            Btn_CutDown.IsEnabled = false;
            Btn_Program5.IsEnabled = false;
            Btn_Program6.IsEnabled = false;
            Btn_Program7.IsEnabled = false;
            Bt_Save.IsEnabled = false;
            Cb_MarkGroupSelect.IsEnabled = false;
            Thread simulateBackThread = new Thread(SimulatedBackThreadFun);
            simulateBackThread.IsBackground = true;
            simulateBackThread.Start();
        }
        private void SimulatedBackThreadFun()
        {
            run = true;
            Thread.Sleep(200);
            PointF curPointF = new PointF();
            string msg = "";
            float cameraFocal = 0;
            if (global.CurrPlat.PlatName == 1)
                cameraFocal = global.leftParameter.CameraFocalDistance;
            else if (global.CurrPlat.PlatName == 2)
                cameraFocal = global.rightParameter.CameraFocalDistance;

            //移动相机到焦点位
            bool ret = global.motion.Move(Zaxis, cameraFocal, true, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = global.motion.WaitAxis(Zaxis, cameraFocal, 0.1f, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            try
            {
                if (global.leftParameter.dt.Rows.Count == 0)
                {
                    run = false;
                    return;
                }
                if (global.CurrPlat.PlatName == 1)
                {
                    if (global.leftParameter.dt.Rows.Count == 0)
                    {
                        run = false;
                        return;
                    }
                    if (global.LPINDEX == -1)
                    {
                        global.LPINDEX = 0;
                        global.LPCINDEX = 3;
                    }
                    else
                    {
                        int lpc = 0;
                        switch (Convert.ToInt32(global.leftParameter.dt.Rows[global.LPINDEX][11].ToString()))
                        {
                            case 1:
                            case 31:
                            case 61:
                                lpc = global.LPCINDEX;
                                if (lpc == 7)
                                {
                                    global.LPCINDEX = 3;
                                }
                                else if (lpc == 3)
                                {
                                    global.LPINDEX--;
                                    if (global.LPINDEX < 0)
                                        global.LPINDEX = global.leftParameter.dt.Rows.Count - 1;
                                    switch (Convert.ToInt32(global.leftParameter.dt.Rows[global.LPINDEX][11].ToString()))
                                    {
                                        case 1:
                                        case 31:
                                        case 61:
                                        case 4:
                                        case 5:
                                        case 32:
                                        case 62:
                                        case 63:
                                            global.LPCINDEX = 7;
                                            break;
                                        case 2:
                                            global.LPCINDEX = 3;
                                            break;
                                    }
                                }
                                break;
                            case 32:
                            case 62:
                            case 63:
                            case 2:
                                global.LPINDEX--;
                                if (global.LPINDEX < 0)
                                    global.LPINDEX = global.leftParameter.dt.Rows.Count - 1;
                                switch (Convert.ToInt32(global.leftParameter.dt.Rows[global.LPINDEX][11].ToString()))
                                {
                                    case 1:
                                    case 31:
                                    case 61:
                                    case 4:
                                    case 5:
                                    case 32:
                                    case 62:
                                    case 63:
                                        global.LPCINDEX = 7;
                                        break;
                                    case 2:
                                        global.LPCINDEX = 3;
                                        break;
                                }
                                break;
                            case 4:
                            case 5:
                                lpc = global.LPCINDEX;
                                if (lpc == 7)
                                {
                                    global.LPCINDEX = 5;
                                }
                                else if (lpc == 5)
                                {
                                    global.LPCINDEX = 3;
                                }
                                else if (lpc == 3)
                                {
                                    global.LPINDEX--;
                                    if (global.LPINDEX < 0)
                                        global.LPINDEX = global.leftParameter.dt.Rows.Count - 1;
                                    switch (Convert.ToInt32(global.leftParameter.dt.Rows[global.LPINDEX][11].ToString()))
                                    {
                                        case 1:
                                        case 31:
                                        case 61:
                                        case 4:
                                        case 5:
                                        case 32:
                                        case 62:
                                        case 63:
                                            global.LPCINDEX = 7;
                                            break;
                                        case 2:
                                            global.LPCINDEX = 3;
                                            break;
                                    }
                                }
                                break;
                        }
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    if (global.rightParameter.dt.Rows.Count == 0)
                    {
                        run = false;
                        return;
                    }
                    if (global.RPINDEX == -1)
                    {
                        global.RPINDEX = 0;
                        global.RPCINDEX = 3;
                    }
                    else
                    {
                        int rpc = 0;
                        switch (Convert.ToInt32(global.rightParameter.dt.Rows[global.RPINDEX][11].ToString()))
                        {
                            case 1:
                            case 31:
                            case 61:
                                rpc = global.RPCINDEX;
                                if (rpc == 7)
                                {
                                    global.RPCINDEX = 3;
                                }
                                else if (rpc == 3)
                                {
                                    global.RPINDEX--;
                                    if (global.RPINDEX < 0)
                                        global.RPINDEX = global.rightParameter.dt.Rows.Count - 1;
                                    switch (Convert.ToInt32(global.rightParameter.dt.Rows[global.RPINDEX][11].ToString()))
                                    {
                                        case 1:
                                        case 31:
                                        case 61:
                                        case 4:
                                        case 5:
                                        case 32:
                                        case 62:
                                        case 63:
                                            global.RPCINDEX = 7;
                                            break;
                                        case 2:
                                            global.RPCINDEX = 3;
                                            break;
                                    }
                                }
                                break;
                            case 32:
                            case 62:
                            case 63:
                            case 2:
                                global.RPINDEX--;
                                if (global.RPINDEX < 0)
                                    global.RPINDEX = global.rightParameter.dt.Rows.Count - 1;
                                switch (Convert.ToInt32(global.rightParameter.dt.Rows[global.RPINDEX][11].ToString()))
                                {
                                    case 1:
                                    case 31:
                                    case 61:
                                    case 4:
                                    case 5:
                                    case 32:
                                    case 62:
                                    case 63:
                                        global.RPCINDEX = 7;
                                        break;
                                    case 2:
                                        global.RPCINDEX = 3;
                                        break;
                                }
                                break;
                            case 4:
                            case 5:
                                rpc = global.RPCINDEX;
                                if (rpc == 7)
                                {
                                    global.RPCINDEX = 5;
                                }
                                else if (rpc == 5)
                                {
                                    global.RPCINDEX = 3;
                                }
                                else if (rpc == 3)
                                {
                                    global.RPINDEX--;
                                    if (global.RPINDEX < 0)
                                        global.RPINDEX = global.rightParameter.dt.Rows.Count - 1;
                                    switch (Convert.ToInt32(global.rightParameter.dt.Rows[global.RPINDEX][11].ToString()))
                                    {
                                        case 1:
                                        case 31:
                                        case 61:
                                        case 4:
                                        case 5:
                                        case 32:
                                        case 62:
                                        case 63:
                                            global.RPCINDEX = 7;
                                            break;
                                        case 2:
                                            global.RPCINDEX = 3;
                                            break;
                                    }
                                }
                                break;
                        }
                    }
                }
            }
            catch
            {
                msg = Lang.T("计算位置异常！");
                goto ERR;
            }

            int PINDEX = 0;
            int PCINDEX = 0;
            int[] axislist = { Xaxis, Yaxis };
            float SimulatedStopTime = 0;
            PointF pointF = new PointF();
            if (global.CurrPlat.PlatName == 1)
            {
                SimulatedStopTime = global.leftParameter.SimulatedStopTime;
                PINDEX = global.LPINDEX;
                PCINDEX = global.LPCINDEX;
                pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[global.LPINDEX][global.LPCINDEX].ToString());
                pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[global.LPINDEX][global.LPCINDEX + 1].ToString());
                curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                SimulatedStopTime = global.rightParameter.SimulatedStopTime;
                PINDEX = global.RPINDEX;
                PCINDEX = global.RPCINDEX;
                pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[global.RPINDEX][global.RPCINDEX].ToString());
                pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[global.RPINDEX][global.RPCINDEX + 1].ToString());
                curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2); ;
            }
            float[] poslist = { curPointF.X, curPointF.Y };

            ret = global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = global.motion.WaitAxis(axislist, poslist, 0.1f, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            MainWindow.mainWindow.RefreshDataGridPos(global.CurrPlat.PlatName, PINDEX, PCINDEX);

            Dispatcher.Invoke(new Action(() =>
            {
            
                Btn_Start.IsEnabled = true;
                Btn_Pause.IsEnabled = true;
                Btn_Stop.IsEnabled = true;
                Btn_BackPoint.IsEnabled = true;
                Btn_NextPoint.IsEnabled = true;
                Btn_CutDown.IsEnabled = true;
                Btn_Program5.IsEnabled = true;
                Btn_Program6.IsEnabled = true;
                Btn_Program7.IsEnabled = true;
                Bt_Save.IsEnabled = true;
                //global.isKeyUnEnable = false;
                bkeyIsEnable = true;
                Cb_MarkGroupSelect.IsEnabled = true;

                if (global.CurrPlat.PlatName == 1)
                {
                    CutterType cutterModel = (CutterType)Convert.ToInt32(global.leftParameter.dt.Rows[PINDEX][13].ToString());
                    if (cutterModel == CutterType.Saw)
                    {
                        int angle = Convert.ToInt32(global.leftParameter.dt.Rows[PINDEX][12].ToString());
                        if (angle == 0)
                        {
                            MainWindow.cameraPage.SetCursor(true, false);
                        }
                        else
                        {
                            MainWindow.cameraPage.SetCursor(true, true);
                        }
                    }
                    else
                    {
                        MainWindow.cameraPage.SetCursor(false, false);
                    }
                }
                else
                {
                    CutterType cutterModel = (CutterType)Convert.ToInt32(global.rightParameter.dt.Rows[PINDEX][13].ToString());
                    if (cutterModel == CutterType.Saw)
                    {
                        int angle = Convert.ToInt32(global.rightParameter.dt.Rows[PINDEX][12].ToString());
                        if (angle == 0)
                        {
                            MainWindow.cameraPage.SetCursor(true, false);
                        }
                        else
                        {
                            MainWindow.cameraPage.SetCursor(true, true);
                        }
                    }
                    else
                    {
                        MainWindow.cameraPage.SetCursor(false, false);
                    }
                }
               
            }));
            Thread.Sleep((int)(SimulatedStopTime * 1000));
            run = false;
            return;
        ERR:
            run = false;
            Enum e = EnumTool.GetEnumByValue(typeof(SystemErr), err.ToString());
            if (string.IsNullOrEmpty(msg))
                msg = Lang.T("上一点 异常，异常消息：") + EnumTool.GetEnumDescription(e);
            MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);

        }

        /// <summary>
        /// 下一点
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_NextPoint_Click(object sender, RoutedEventArgs e)
        {
            global.motion.StopAll(ref err, 2);
            status2 = 2;
            Btn_Pause_Click(null, null);

            //global.isKeyUnEnable = true;
            bkeyIsEnable = false;
            Btn_Start.IsEnabled = false;
            Btn_Pause.IsEnabled = false;
            Btn_Stop.IsEnabled = false;
            Btn_BackPoint.IsEnabled = false;
            Btn_NextPoint.IsEnabled = false;
            Btn_CutDown.IsEnabled = false;
            Btn_Program5.IsEnabled = false;
            Btn_Program6.IsEnabled = false;
            Btn_Program7.IsEnabled = false;
            Bt_Save.IsEnabled = false;
            Cb_MarkGroupSelect.IsEnabled = false;
            Thread simulatedNextThread = new Thread(SimulatedNextThreadFun);
            simulatedNextThread.IsBackground = true;
            simulatedNextThread.Start();
        }

        private void SimulatedNextThreadFun()
        {
            run = true;
            Thread.Sleep(200);
            PointF curPointF = new PointF();
            string msg = "";
            float cameraFocal = 0;
            if (global.CurrPlat.PlatName == 1)
                cameraFocal = global.leftParameter.CameraFocalDistance;
            else if (global.CurrPlat.PlatName == 2)
                cameraFocal = global.rightParameter.CameraFocalDistance;

            //移动相机到焦点位
            bool ret = global.motion.Move(Zaxis, cameraFocal, true, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = global.motion.WaitAxis(Zaxis, cameraFocal, 0.1f, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            try
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    if (global.LPINDEX == -1)
                    {
                        global.LPINDEX = 0;
                        global.LPCINDEX = 3;
                    }
                    else
                    {
                        int lpc = 0;
                        switch (Convert.ToInt32(global.leftParameter.dt.Rows[global.LPINDEX][11].ToString()))
                        {
                            case 1:
                            case 31:
                            case 61:
                                lpc = global.LPCINDEX;
                                if (lpc == 3)
                                {
                                    global.LPCINDEX = 7;
                                }
                                else if (lpc == 7)
                                {
                                    global.LPINDEX++;
                                    if (global.LPINDEX >= global.leftParameter.dt.Rows.Count)
                                        global.LPINDEX = 0;
                                    switch (Convert.ToInt32(global.leftParameter.dt.Rows[global.LPINDEX][11].ToString()))
                                    {
                                        case 1:
                                        case 31:
                                        case 61:
                                        case 2:
                                        case 4:
                                        case 5:
                                            global.LPCINDEX = 3;
                                            break;
                                        case 32:
                                        case 62:
                                        case 63:
                                            global.LPCINDEX = 7;
                                            break;
                                    }
                                }
                                break;
                            case 32:
                            case 62:
                            case 63:
                            case 2:
                                global.LPINDEX++;
                                if (global.LPINDEX >= global.leftParameter.dt.Rows.Count)
                                    global.LPINDEX = 0;
                                switch (Convert.ToInt32(global.leftParameter.dt.Rows[global.LPINDEX][11].ToString()))
                                {
                                    case 1:
                                    case 31:
                                    case 61:
                                    case 2:
                                    case 4:
                                    case 5:
                                        global.LPCINDEX = 3;
                                        break;
                                    case 32:
                                    case 62:
                                    case 63:
                                        global.LPCINDEX = 7;
                                        break;
                                }
                                break;
                            case 4:
                            case 5:
                                lpc = global.LPCINDEX;
                                if (lpc == 3)
                                {
                                    global.LPCINDEX = 5;
                                }
                                else if (lpc == 5)
                                {
                                    global.LPCINDEX = 7;
                                }
                                else if (lpc == 7)
                                {
                                    global.LPINDEX++;
                                    if (global.LPINDEX >= global.leftParameter.dt.Rows.Count)
                                        global.LPINDEX = 0;
                                    switch (Convert.ToInt32(global.leftParameter.dt.Rows[global.LPINDEX][11].ToString()))
                                    {
                                        case 1:
                                        case 31:
                                        case 61:
                                        case 2:
                                        case 4:
                                        case 5:
                                            global.LPCINDEX = 3;
                                            break;
                                        case 32:
                                        case 62:
                                        case 63:
                                            global.LPCINDEX = 7;
                                            break;
                                    }
                                }
                                break;
                        }
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    if (global.RPINDEX == -1)
                    {
                        global.RPINDEX = 0;
                        global.RPCINDEX = 3;
                    }
                    else
                    {
                        int rpc = 0;
                        switch (Convert.ToInt32(global.rightParameter.dt.Rows[global.RPINDEX][11].ToString()))
                        {
                            case 1:
                            case 31:
                            case 61:
                                rpc = global.RPCINDEX;
                                if (rpc == 3)
                                {
                                    global.RPCINDEX = 7;
                                }
                                else if (rpc == 7)
                                {
                                    global.RPINDEX++;
                                    if (global.RPINDEX >= global.rightParameter.dt.Rows.Count)
                                        global.RPINDEX = 0;
                                    switch (Convert.ToInt32(global.rightParameter.dt.Rows[global.RPINDEX][11].ToString()))
                                    {
                                        case 1:
                                        case 31:
                                        case 61:
                                        case 2:
                                        case 4:
                                        case 5:
                                            global.RPCINDEX = 3;
                                            break;
                                        case 32:
                                        case 62:
                                        case 63:
                                            global.RPCINDEX = 7;
                                            break;
                                    }
                                }
                                break;
                            case 32:
                            case 62:
                            case 63:
                            case 2:
                                global.RPINDEX++;
                                if (global.RPINDEX >= global.rightParameter.dt.Rows.Count)
                                    global.RPINDEX = 0;
                                switch (Convert.ToInt32(global.rightParameter.dt.Rows[global.RPINDEX][11].ToString()))
                                {
                                    case 1:
                                    case 31:
                                    case 61:
                                    case 2:
                                    case 4:
                                    case 5:
                                        global.RPCINDEX = 3;
                                        break;
                                    case 32:
                                    case 62:
                                    case 63:
                                        global.RPCINDEX = 7;
                                        break;
                                }
                                break;
                            case 4:
                            case 5:
                                rpc = global.RPCINDEX;
                                if (rpc == 3)
                                {
                                    global.RPCINDEX = 5;
                                }
                                else if (rpc == 5)
                                {
                                    global.RPCINDEX = 7;
                                }
                                else if (rpc == 7)
                                {
                                    global.RPINDEX++;
                                    if (global.RPINDEX >= global.rightParameter.dt.Rows.Count)
                                        global.RPINDEX = 0;
                                    switch (Convert.ToInt32(global.rightParameter.dt.Rows[global.RPINDEX][11].ToString()))
                                    {
                                        case 1:
                                        case 31:
                                        case 61:
                                        case 2:
                                        case 4:
                                        case 5:
                                            global.RPCINDEX = 3;
                                            break;
                                        case 32:
                                        case 62:
                                        case 63:
                                            global.RPCINDEX = 7;
                                            break;
                                    }
                                }
                                break;
                        }
                    }
                }
            }
            catch
            {
                msg = Lang.T("计算位置异常！");
                goto ERR;
            }

            int PINDEX = 0;
            int PCINDEX = 0;
            int[] axislist = { Xaxis, Yaxis };
            float SimulatedStopTime = 0;
            PointF pointF = new PointF();
            if (global.CurrPlat.PlatName == 1)
            {
                SimulatedStopTime = global.leftParameter.SimulatedStopTime;
                PINDEX = global.LPINDEX;
                PCINDEX = global.LPCINDEX;
                pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[global.LPINDEX][global.LPCINDEX].ToString());
                pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[global.LPINDEX][global.LPCINDEX + 1].ToString());
                curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                SimulatedStopTime = global.rightParameter.SimulatedStopTime;
                PINDEX = global.RPINDEX;
                PCINDEX = global.RPCINDEX;
                pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[global.RPINDEX][global.RPCINDEX].ToString());
                pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[global.RPINDEX][global.RPCINDEX + 1].ToString());
                curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2); ;
            }
            float[] poslist = { curPointF.X, curPointF.Y };

            ret = global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = global.motion.WaitAxis(axislist, poslist, 0.1f, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            MainWindow.mainWindow.RefreshDataGridPos(global.CurrPlat.PlatName, PINDEX, PCINDEX);

            Dispatcher.Invoke(new Action(() =>
            {
              
                Btn_Start.IsEnabled = true;
                Btn_Pause.IsEnabled = true;
                Btn_Stop.IsEnabled = true;
                Btn_BackPoint.IsEnabled = true;
                Btn_NextPoint.IsEnabled = true;
                Btn_CutDown.IsEnabled = true;
                Btn_Program5.IsEnabled = true;
                Btn_Program6.IsEnabled = true;
                Btn_Program7.IsEnabled = true;
                Bt_Save.IsEnabled = true;
                //global.isKeyUnEnable = false;
                bkeyIsEnable = true;
                Cb_MarkGroupSelect.IsEnabled = true;
                if (global.CurrPlat.PlatName == 1)
                {
                    CutterType cutterModel = (CutterType)Convert.ToInt32(global.leftParameter.dt.Rows[PINDEX][13].ToString());
                    if (cutterModel == CutterType.Saw)
                    {
                        int angle = Convert.ToInt32(global.leftParameter.dt.Rows[PINDEX][12].ToString());
                        if (angle == 0)
                        {
                            MainWindow.cameraPage.SetCursor(true, false);
                        }
                        else
                        {
                            MainWindow.cameraPage.SetCursor(true, true);
                        }
                    }
                    else
                    {
                        MainWindow.cameraPage.SetCursor(false, false);
                    }
                }
                else
                {
                    CutterType cutterModel = (CutterType)Convert.ToInt32(global.rightParameter.dt.Rows[PINDEX][13].ToString());
                    if (cutterModel == CutterType.Saw)
                    {
                        int angle = Convert.ToInt32(global.rightParameter.dt.Rows[PINDEX][12].ToString());
                        if (angle == 0)
                        {
                            MainWindow.cameraPage.SetCursor(true, false);
                        }
                        else
                        {
                            MainWindow.cameraPage.SetCursor(true, true);
                        }
                    }
                    else
                    {
                        MainWindow.cameraPage.SetCursor(false, false);
                    }
                }
            }));
            Thread.Sleep((int)(SimulatedStopTime * 1000));
            run = false;
            return;
        ERR:
            run = false;
            Enum e = EnumTool.GetEnumByValue(typeof(SystemErr), err.ToString());
            if (string.IsNullOrEmpty(msg))
                msg = Lang.T("下一点 异常，异常消息：") + EnumTool.GetEnumDescription(e);
            MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);

        }

        private void Btn_CutDown_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            global.CameraCanvasClick = true;
            try
            {
                global.motion.StopAll(ref err, 2);
                status2 = 2;
                Btn_Pause_Click(null, null);

                if (global.CurrPlat.PlatName == 1)
                {
                    if (global.LPINDEX == -1)
                    {
                        MessageBox.Show(Lang.T("请先选择下刀点"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                        return;
                    }
                    else
                    {
                        orgPointF.X = global.leftParameter.BaseMarkPoint1[0].X + Convert.ToSingle(global.leftParameter.dt.Rows[global.LPINDEX][global.LPCINDEX].ToString());
                        orgPointF.Y = global.leftParameter.BaseMarkPoint1[0].Y + Convert.ToSingle(global.leftParameter.dt.Rows[global.LPINDEX][global.LPCINDEX + 1].ToString());
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    if (global.RPINDEX == -1)
                    {
                        MessageBox.Show(Lang.T("请先选择下刀点"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                        return;
                    }
                    else
                    {
                        orgPointF.X = global.rightParameter.BaseMarkPoint1[0].X + Convert.ToSingle(global.rightParameter.dt.Rows[global.RPINDEX][global.RPCINDEX].ToString());
                        orgPointF.Y = global.rightParameter.BaseMarkPoint1[0].Y + Convert.ToSingle(global.rightParameter.dt.Rows[global.RPINDEX][global.RPCINDEX + 1].ToString());
                    }
                }
                Thread cutDownThread = new Thread(CutDownThreadFun);
                cutDownThread.IsBackground = true;
                cutDownThread.Start();
            }
            catch { }
        }
        private void CutDownThreadFun()
        {
            run = true;
            cutDownBtnUp = false;
            bool cutDownRun = true;
            bool setPlungeSpeed = true;
            bool plungeCutCheck = false;
            bool backCutCheck = false;
            float plungeSpeed = 0;
            float backSpeed = 0;
            float curpos = 0;
            string msg = "";
            bool ret;

            ret = global.motion.SetOutput(global.systemIO.Output.SpindleStart.index, 1, ref err);
            ret = global.motion.SetOutput(global.systemIO.Output.SpindleCooling.index, 1, ref err);
            ret = global.motion.SetOutput(global.systemIO.Output.SpindleSpeed1.index, 0, ref err);
            ret = global.motion.SetOutput(global.systemIO.Output.SpindleSpeed2.index, 1, ref err);
            //ret = global.motion.SetOutput(global.systemParameter.OutNums[42], 1, ref err);
            Thread.Sleep(1000);

            if (global.CurrPlat.PlatName == 1)
            {
                plungeCutCheck = global.leftParameter.PlungeCutCheck;
                backCutCheck = global.leftParameter.BackCutCheck;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                plungeCutCheck = global.rightParameter.PlungeCutCheck;
                backCutCheck = global.rightParameter.BackCutCheck;
            }

            // 移动到相机位
            float dst = 0;
            if (global.CurrPlat.PlatName == 1)
                dst = global.leftParameter.CameraFocalDistance;
            else if (global.CurrPlat.PlatName == 2)
                dst = global.rightParameter.CameraFocalDistance;
            ret = global.motion.Move(Zaxis, dst, true, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            if (cutDownBtnUp) goto DRILL;
            ret = global.motion.WaitAxis(Zaxis, dst, 0.1f, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            Debug.Write(1 + "\r\n");
            //移动到校正位
            int[] axislist = { Xaxis, Yaxis };

            float[] poslist = { global.systemParameter.deviationXY.X, global.systemParameter.deviationXY.Y }; //刀头与相机镜头中心点实际坐标偏离值（校正值）
            ret = global.motion.InterpolationMove(axislist.Length, axislist, poslist, false, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            if (cutDownBtnUp) goto DRILL;

            ret = global.motion.WaitAxis(axislist[0], ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            Debug.Write(2 + "\r\n");
            Thread.Sleep(5000);


            if (plungeCutCheck)
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    plungeSpeed = global.systemParameter.LeftPlungeCutSpeed;
                    dst = global.leftParameter.WorkingHeight - global.systemParameter.DeepenDistance - global.leftParameter.PcbThickness;
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    plungeSpeed = global.systemParameter.RightPlungeCutSpeed;
                    dst = global.rightParameter.WorkingHeight - global.systemParameter.DeepenDistance - global.rightParameter.PcbThickness;
                }
            }
            else
            {
                if (global.CurrPlat.PlatName == 1)
                    dst = global.leftParameter.WorkingHeight;
                else if (global.CurrPlat.PlatName == 2)
                    dst = global.rightParameter.WorkingHeight;
            }

            ret = global.motion.Move(Zaxis, dst, true, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            Debug.Write(3 + "\r\n");
            bool stop = false;
            while (cutDownRun)
            {
                if (cutDownBtnUp)
                {
                    cutDownRun = false;
                    goto DRILL;
                }
                curpos = 0;
                ret = global.motion.IsStop(Zaxis, ref stop, ref err);
                if (!ret)
                {
                    cutDownRun = false;
                    goto ERR;
                }
                Debug.Write(4 + "\r\n");
                ret = global.motion.GetPosition(Zaxis, ref curpos, ref err);
                if (!ret)
                {
                    cutDownRun = false;
                    goto ERR;
                }
                if (global.rightParameter.PlungeCutCheck)
                {
                    if (curpos <= dst - 0.1 && setPlungeSpeed)
                    {
                        AxisParameter parameter = new AxisParameter();
                        parameter.speed = plungeSpeed;

                        if (global.CurrPlat.PlatName == 1)
                            dst = global.leftParameter.WorkingHeight;
                        else if (global.CurrPlat.PlatName == 2)
                            dst = global.rightParameter.WorkingHeight;

                        ret = global.motion.Move(Zaxis, parameter, dst, true, ref err);
                        if (!ret)
                        {
                            cutDownRun = false;
                            goto ERR;
                        }
                        setPlungeSpeed = false;
                        Debug.Write(5 + "\r\n");
                    }
                }
                if (stop)
                {
                    if (curpos > dst - 0.1 && curpos < dst + 0.1)
                    {
                        Thread.Sleep(500);
                        cutDownRun = false;
                    }
                    else
                    {
                        Thread.Sleep(20);
                        msg = Lang.T("Z轴移动不到位，请尝试复归操作");
                        cutDownRun = false;
                        goto ERR;
                    }

                }
            }


        DRILL:
            cutDownRun = false;
            ret = global.motion.StopAll(ref err, 2);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            Thread.Sleep(100);

            ret = global.motion.GetPosition(Zaxis, ref curpos, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            Debug.Write(6 + "\r\n");
            //缓提刀
            if (backCutCheck)
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    backSpeed = global.systemParameter.LeftBackCutSpeed;
                    dst = global.leftParameter.WorkingHeight - global.systemParameter.DeepenDistance - global.leftParameter.PcbThickness;
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    backSpeed = global.systemParameter.RightBackCutSpeed;
                    dst = global.rightParameter.WorkingHeight - global.systemParameter.DeepenDistance - global.rightParameter.PcbThickness;
                }
                AxisParameter parameter = new AxisParameter();
                parameter.speed = backSpeed;

                ret = global.motion.Move(Zaxis, parameter, dst, true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = global.motion.WaitAxis(Zaxis, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            Debug.Write(7 + "\r\n");
            //移动到相机位
            if (global.CurrPlat.PlatName == 1)
                dst = global.leftParameter.CameraFocalDistance;
            else if (global.CurrPlat.PlatName == 2)
                dst = global.rightParameter.CameraFocalDistance;

            ret = global.motion.Move(Zaxis, dst, true, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = global.motion.WaitAxis(Zaxis, dst, 0.1f, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            axislist = new int[2] { Xaxis, Yaxis };
            poslist = new float[] { orgPointF.X, orgPointF.Y };
            ret = global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = global.motion.WaitAxis(axislist, poslist, 0.1f, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            Debug.Write(8 + "\r\n");
            ret = global.motion.SetOutput(global.systemIO.Output.SpindleStart.index, 0, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            ret = global.motion.SetOutput(global.systemIO.Output.SpindleCooling.index, 0, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //ret = global.motion.SetOutput(global.systemParameter.OutNums[42], 0, ref err);
            //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            run = false;
            return;
        ERR:
            run = false;
            if (err == 0 && string.IsNullOrEmpty(msg)) return;
            Enum e = EnumTool.GetEnumByValue(typeof(SystemErr), err.ToString());
            if (string.IsNullOrEmpty(msg))
                msg = Lang.T("下刀 异常，异常消息：") + EnumTool.GetEnumDescription(e);
            MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);

        }
        private void Btn_CutDown_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            cutDownBtnUp = true;
            global.CameraCanvasClick = false;
        }

        /// <summary>
        /// 检视
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Program5_Click(object sender, RoutedEventArgs e)
        {
            Btn_Program5.Focusable = false;
            if (status5 == 1)
            {
                status5 = 2;
                Btn_Program5.Style = FindResource("ButtonStyle23") as Style;
                Btn_Start.IsEnabled = false;
                Btn_Pause.IsEnabled = false;
                Btn_Stop.IsEnabled = false;
                Btn_BackPoint.IsEnabled = false;
                Btn_NextPoint.IsEnabled = false;
                Btn_CutDown.IsEnabled = false;
                Btn_Program5.IsEnabled = true;
                Btn_Program6.IsEnabled = false;
                Btn_Program7.IsEnabled = false;
                Bt_Save.IsEnabled = false;
                Cb_MarkGroupSelect.IsEnabled = false;
                if (status6 == 2)
                    Btn_Program6_Click(sender, e);
                if (status7 == 2)
                    Btn_Program7_Click(sender, e);
                MainWindow.cameraPage.img.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.rect2.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.ellipse.Visibility = Visibility.Hidden;
                lineV.Visibility = Visibility.Hidden;
                lineH.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.canvas.IsEnabled = false;
                MainWindow.cameraPage.rect1.Visibility = Visibility.Hidden;
                //DrawPath();
                Thread pathViewThread = new Thread(PathViewThreadFun);
                pathViewThread.IsBackground = true;
                pathViewThread.Start();
            }
            else
            {
                status5 = 1;
                Btn_Program5.Style = FindResource("ButtonStyle22") as Style;
                Btn_Start.IsEnabled = true;
                Btn_Pause.IsEnabled = true;
                Btn_Stop.IsEnabled = true;
                Btn_BackPoint.IsEnabled = true;
                Btn_NextPoint.IsEnabled = true;
                Btn_CutDown.IsEnabled = true;
                Btn_Program5.IsEnabled = true;
                Btn_Program6.IsEnabled = true;
                Btn_Program7.IsEnabled = true;
                Bt_Save.IsEnabled = true;
                Cb_MarkGroupSelect.IsEnabled = true;
                MainWindow.cameraPage.canvas.IsEnabled = true;
                MainWindow.cameraPage.img.Visibility = Visibility.Visible;
                MainWindow.cameraPage.rect2.Visibility = Visibility.Visible;
                MainWindow.cameraPage.ellipse.Visibility = Visibility.Visible;
                MainWindow.cameraPage.rect1.Visibility = Visibility.Visible;
                if (global.systemParameter.spindlesType == SpindlesType.Saw)
                {
                    MainWindow.cameraPage.ellipse.Visibility = Visibility.Hidden;
                    MainWindow.cameraPage.rect1.Visibility = Visibility.Hidden;
                }
                lineV.Visibility = Visibility.Visible;
                lineH.Visibility = Visibility.Visible;
                DeletePath();
            }
        }


        #region 笔画
        private void PathViewThreadFun()
        {
            DrawPath();
        }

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

                        DrawMark(15 + orgX + (global.leftParameter.BaseMarkPoint1[MSINDEX].X - minX) / m, 15 + orgY + (global.leftParameter.BaseMarkPoint1[MSINDEX].Y - minY) / m);

                        DrawMark(15 + orgX + (global.leftParameter.BaseMarkPoint2[MSINDEX].X - minX) / m, 15 + orgY + (global.leftParameter.BaseMarkPoint2[MSINDEX].Y - minY) / m);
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
                        if (mirror)
                        {
                            DrawMark(canvasWidth - (15 + orgX + (global.rightParameter.BaseMarkPoint1[MSINDEX].X - minX) / m), 15 + orgY + (global.rightParameter.BaseMarkPoint1[MSINDEX].Y - minY) / m);

                            DrawMark(canvasWidth - (15 + orgX + (global.rightParameter.BaseMarkPoint2[MSINDEX].X - minX) / m), 15 + orgY + (global.rightParameter.BaseMarkPoint2[MSINDEX].Y - minY) / m);
                        }
                        else
                        {
                            DrawMark(15 + orgX + (global.rightParameter.BaseMarkPoint1[MSINDEX].X - minX) / m, 15 + orgY + (global.rightParameter.BaseMarkPoint1[MSINDEX].Y - minY) / m);

                            DrawMark(15 + orgX + (global.rightParameter.BaseMarkPoint2[MSINDEX].X - minX) / m, 15 + orgY + (global.rightParameter.BaseMarkPoint2[MSINDEX].Y - minY) / m);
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
                catch(Exception ex)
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

        private void DeletePath()
        {
            if (global.CurrPlat != null)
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
                { }
            }
        }
        #endregion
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

            Btn_Program6.Focusable = false;
            if (status6 == 1)
            {
                status6 = 2;
                Update = true;
                Btn_Program6.Style = FindResource("ButtonStyle25") as Style;
                Btn_Start.IsEnabled = false;
                Btn_Pause.IsEnabled = false;
                Btn_Stop.IsEnabled = false;
                Btn_BackPoint.IsEnabled = false;
                Btn_NextPoint.IsEnabled = false;
                Btn_CutDown.IsEnabled = false;
                Btn_Program5.IsEnabled = false;
                Btn_Program6.IsEnabled = true;
                Btn_Program7.IsEnabled = false;
                Bt_Save.IsEnabled = false;
                Cb_MarkGroupSelect.IsEnabled = false;
                if (status5 == 2)
                    Btn_Program5_Click(sender, e);
                if (status7 == 2)
                    Btn_Program7_Click(sender, e);
                global.leftParameter.BtSt = 6;
                global.rightParameter.BtSt = 6;
                Thread updatePathThread = new Thread(UpdatePathThreadFun);
                updatePathThread.IsBackground = true;
                updatePathThread.Start();
            }
            else
            {
                status6 = 1;
                //Update = false;
                //uRun = true;

                USTEP = 200;
                uRun = false;
                Update = false;

                //updateEvent.Set();//这个有顺序要求 当前行代码必须要在 uRun 之前

                Btn_Program6.Style = FindResource("ButtonStyle24") as Style;
                Btn_Start.IsEnabled = true;
                Btn_Pause.IsEnabled = true;
                Btn_Stop.IsEnabled = true;
                Btn_BackPoint.IsEnabled = true;
                Btn_NextPoint.IsEnabled = true;
                Btn_CutDown.IsEnabled = true;
                Btn_Program5.IsEnabled = true;
                Btn_Program6.IsEnabled = true;
                Btn_Program7.IsEnabled = true;
                Bt_Save.IsEnabled = true;
                Cb_MarkGroupSelect.IsEnabled = true;
                Thread.Sleep(100);
            }
        }


        private bool RefreshDataGrid(int startCol, int endCol, ref int err)
        {
            float curpos0 = 0;
            float curpos1 = 0;
            bool ret = false;
            if (global.leftParameter.KeySt == 1)
            {
                global.leftParameter.KeySt = -1;
                ret = global.motion.GetPosition(Xaxis, ref curpos0, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }

                ret = global.motion.GetPosition(Yaxis, ref curpos1, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }



                global.leftParameter.dt.Rows[PathIndex][startCol] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                global.leftParameter.dt.Rows[PathIndex][endCol] = (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");

                Dispatcher.Invoke(new Action(() =>
                {
                    MainWindow.mainWindow.RefreshDataGridFun();
                }));

            }
            else if (global.rightParameter.KeySt == 1)
            {
                global.rightParameter.KeySt = -1;

                ret = global.motion.GetPosition(Xaxis, ref curpos0, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }

                global.rightParameter.dt.Rows[PathIndex][startCol] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");

                ret = global.motion.GetPosition(Yaxis, ref curpos1, ref err);
                 if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }

                global.rightParameter.dt.Rows[PathIndex][endCol] = (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                Dispatcher.Invoke(new Action(() =>
                {
                    MainWindow.mainWindow.RefreshDataGridFun();
                }));
            }
            return true;
        }

        private bool MoveToGridPos(int startCol, int endCol, ref int err)
        {
            run = true;
            PointF pointF = new PointF();
            PointF curPointF = new PointF();
            int[] axislist = { Xaxis, Yaxis };
            float[] poslist = new float[2];
            bool ret = false;
            if (global.CurrPlat.PlatName == 1)
            {
                //pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][startCol].ToString());
                //pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][endCol].ToString());
                //curPointF.X = global.leftParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                //curPointF.Y = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;

                pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][startCol].ToString());
                pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][endCol].ToString());
                curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                poslist = new float[] { curPointF.X, curPointF.Y };
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                //pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][startCol].ToString());
                //pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][endCol].ToString());
                //curPointF.X = global.rightParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                //curPointF.Y = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;

                pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][startCol].ToString());
                pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][endCol].ToString());
                curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                poslist = new float[] { curPointF.X, curPointF.Y };
            }

            ret = global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
             if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
            ret = global.motion.WaitAxis(axislist, poslist, 0.1f, ref err);
             if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }
            //Dispatcher.Invoke(new Action(() =>
            //{
                MainWindow.mainWindow.RefreshDataGridPos(global.CurrPlat.PlatName, PathIndex, startCol);
            //}));
            run = false;
            return true;
        }

        /// <summary>
        /// 检查锯片修正数据
        /// </summary>
        /// <param name="platIndex"></param>
        /// <returns></returns>
        private bool CheckSawPath(int platIndex)
        {
            float curpos0 = 0;
            float curpos1 = 0;
            PointF pointF = new PointF();

            bool ret = global.motion.GetPosition(Xaxis, ref curpos0, ref err);
             if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }

            ret = global.motion.GetPosition(Yaxis, ref curpos1, ref err);
             if (!ret) { MyLog.ErrLog(" ERR:" + err); return ret; }

            if (platIndex == 1)
            {
                pointF.X = curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X;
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
                                return false;
                            }

                            if (global.systemParameter.TopToBottom && (y > pointF.Y))
                            {

                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                this.Focusable = true;
                                return false;
                            }
                        }

                        float x = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][3]);
                        if (Math.Abs(x - pointF.X) > 2)
                        {

                            //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点X轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.Warn);
                            this.Focusable = true;
                            return false;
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
                                return false;
                            }

                            if (global.systemParameter.RightToLeft && (x < pointF.X))
                            {
                                //删除当前错误记录

                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                this.Focusable = true;
                                return false;
                            }
                        }

                        float Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][4]);
                        if (Math.Abs(Y - pointF.Y) > 2)
                        {

                            //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点Y轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.Warn);
                            this.Focusable = true;
                            return false;
                        }

                    }


                }
            }
            else
            {
                pointF.X = curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X;
                pointF.Y = curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y;

                int angle = 0;
                CutterType cutterModel = (CutterType)Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][13].ToString());
                angle = Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][12].ToString());
                if (cutterModel == CutterType.Saw)
                {
                    //判断坐标制作方向是否准确
                    if (angle == 90)
                    {
                        //判断切割方向
                        if (global.systemParameter.CuttingDirection)
                        {
                            float y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][4]);
                            if (global.systemParameter.BottomToTop && (y < pointF.Y))
                            {

                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                this.Focusable = true;
                                return false;
                            }

                            if (global.systemParameter.TopToBottom && (y > pointF.Y))
                            {

                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                this.Focusable = true;
                                return false;
                            }
                        }

                        float x = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][3]);
                        if (Math.Abs(x - pointF.X) > 2)
                        {

                            //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_X_DIFF_TOO_LARGE"] as string);
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点X轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.Warn);
                            this.Focusable = true;
                            return false;
                        }

                    }
                    else
                    {
                        //判断切割方向
                        if (global.systemParameter.CuttingDirection)
                        {
                            float x = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][3]);

                            if (global.systemParameter.LeftToRight && (x > pointF.X))
                            {
                                //删除当前错误记录

                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                this.Focusable = true;
                                return false;
                            }

                            if (global.systemParameter.RightToLeft && (x < pointF.X))
                            {
                                //删除当前错误记录

                                //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_GENERATION_ERROR"] as string);
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，切割方向不对请确认！"), MessageButton.Yes, MessageLevel.Warn);
                                this.Focusable = true;
                                return false;
                            }
                        }

                        float Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][4]);
                        if (Math.Abs(Y - pointF.Y) > 2)
                        {

                            //MessageBox.Show(System.Windows.Application.Current.Resources["FILE_Y_DIFF_TOO_LARGE"] as string);
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案制作有误，起始点和终止点Y轴坐标差异过大，请确认当前切割角度！"), MessageButton.Yes, MessageLevel.Warn);
                            this.Focusable = true;
                            return false;
                        }

                    }


                }
            }



            return true;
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
            float dst = 0;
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
            if (global.CurrPlat.PlatName == 1)
            {
                dst = global.leftParameter.CameraFocalDistance;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                dst = global.rightParameter.CameraFocalDistance;
            }
            while (uRun)
            {
                try
                {
                    switch (USTEP)
                    {
                        case 0:

                            bool ret = global.motion.Move(Zaxis, dst, true, ref err);
                            if (!ret)
                            {
                                USTEP = 100;
                                break;
                            }
                            ret = global.motion.WaitAxis(Zaxis, dst, 0.1f, ref err);
                            if (!ret)
                            {
                                USTEP = 100;
                                break;
                            }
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
                                dst = 0;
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
                                    if (global.motion.Handle != (IntPtr)0)
                                    {
                                        int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                        PointF pointF = new PointF();
                                        //pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][3].ToString());
                                        //pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][4].ToString());
                                        //curPointF.X = global.leftParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                        //curPointF.Y = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                        //float[] poslist = { curPointF.X, curPointF.Y };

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
                                    if (global.motion.Handle != (IntPtr)0)
                                    {

                                        int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                        PointF pointF = new PointF();
                                        //pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][3].ToString());
                                        //pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][4].ToString());
                                        //curPointF.X = global.rightParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                        //curPointF.Y = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                        //float[] poslist = { curPointF.X, curPointF.Y };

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
                                        //global.leftParameter.dt.Rows[PathIndex][4] = (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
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
        }
        private void UpdatePathThreadFun1()
        {
            run = true;
            uRun = false;
            PathIndex = 0;
            string msg = "";
            float dst = 0;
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
            if (global.CurrPlat.PlatName == 1)
            {
                dst = global.leftParameter.CameraFocalDistance;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                dst = global.rightParameter.CameraFocalDistance;
            }
            bool ret = global.motion.Move(Zaxis, dst, true, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = global.motion.WaitAxis(Zaxis, dst, 0.1f, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            if (uRun)
                return;
            SATRT:
            //看看是否开启循环 
            if (global.CurrPlat.PlatName == 1)
            {
                if (PathIndex >= global.leftParameter.dt.Rows.Count)
                {
                    PathIndex = 0;
                }
                if (!string.IsNullOrEmpty(global.leftParameter.dt.Rows[PathIndex][13].ToString()))
                {
                    CutterType cutterModel = (CutterType)Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][13].ToString());
                    if (cutterModel == CutterType.Saw)
                    {
                        int angle = Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][12].ToString());
                        if (angle == 0)
                        {
                            ret = global.CurrCut.AxisRRotateForUI(false, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        else
                        {
                            ret = global.CurrCut.AxisRRotateForUI(true, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                    }

                }
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                if (PathIndex >= global.rightParameter.dt.Rows.Count)
                {
                    PathIndex = 0;
                }
                if (!string.IsNullOrEmpty(global.rightParameter.dt.Rows[PathIndex][13].ToString()))
                {
                    CutterType cutterModel = (CutterType)Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][13].ToString());
                    if (cutterModel == CutterType.Saw)
                    {
                        int angle = Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][12].ToString());
                        if (angle == 0)
                        {
                            ret = global.CurrCut.AxisRRotateForUI(false, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        else
                        {
                            ret = global.CurrCut.AxisRRotateForUI(true, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                    }

                }
            }


            if (uRun) return;
            ret = MoveToGridPos(3, 4, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            //等待按空格键
            updateEvent.WaitOne();
            if (uRun) return;
            ret = RefreshDataGrid(3, 4, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            try
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    switch (Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][11].ToString()))
                    {
                        case 1://线

                            ret = MoveToGridPos(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            UPDATE1:

                            //等待按空格键
                            updateEvent.WaitOne();
                            if (uRun) return;
                            //在这里添加锯片检测逻辑
                            ret = CheckSawPath(1);
                            if (!ret)
                            {
                                goto UPDATE1;
                            }
                            ret = RefreshDataGrid(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            PathIndex++;
                            goto SATRT;

                        case 31://L1
                            ret = MoveToGridPos(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            //等待按空格键
                            updateEvent.WaitOne();
                            if (uRun) return;
                            ret = RefreshDataGrid(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            PathIndex++;
                            global.leftParameter.dt.Rows[PathIndex][3] = global.leftParameter.dt.Rows[PathIndex - 1][7];
                            global.leftParameter.dt.Rows[PathIndex][4] = global.leftParameter.dt.Rows[PathIndex - 1][8];
                            Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.mainWindow.RefreshDataGridFun();
                            }));

                            ret = MoveToGridPos(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            //等待按空格键
                            updateEvent.WaitOne();
                            if (uRun) return;
                            ret = RefreshDataGrid(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            PathIndex++;
                            goto SATRT;

                        case 61:
                            ret = MoveToGridPos(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            //等待按空格键
                            updateEvent.WaitOne();
                            if (uRun) return;
                            ret = RefreshDataGrid(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            PathIndex++;
                            global.leftParameter.dt.Rows[PathIndex][3] = global.leftParameter.dt.Rows[PathIndex - 1][7];
                            global.leftParameter.dt.Rows[PathIndex][4] = global.leftParameter.dt.Rows[PathIndex - 1][8];
                            Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.mainWindow.RefreshDataGridFun();
                            }));

                            ret = MoveToGridPos(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            //等待按空格键
                            updateEvent.WaitOne();
                            if (uRun) return;
                            ret = RefreshDataGrid(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            PathIndex++;

                            global.leftParameter.dt.Rows[PathIndex][3] = global.leftParameter.dt.Rows[PathIndex - 1][7];
                            global.leftParameter.dt.Rows[PathIndex][4] = global.leftParameter.dt.Rows[PathIndex - 1][8];
                            Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.mainWindow.RefreshDataGridFun();
                            }));

                            ret = MoveToGridPos(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            //等待按空格键
                            updateEvent.WaitOne();
                            if (uRun) return;
                            ret = RefreshDataGrid(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            PathIndex++;

                            goto SATRT;
                        case 2:
                            PathIndex++;
                            goto SATRT;
                        case 4:
                        case 5:

                            ret = MoveToGridPos(5, 6, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            //等待按空格键
                            updateEvent.WaitOne();
                            if (uRun) return;
                            ret = RefreshDataGrid(5, 6, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            if (uRun) return;
                            ret = MoveToGridPos(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            //等待按空格键
                            updateEvent.WaitOne();
                            if (uRun) return;
                            ret = RefreshDataGrid(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            PathIndex++;
                            goto SATRT;
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    switch (Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][11].ToString()))
                    {
                        case 1://线

                            ret = MoveToGridPos(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            UPDATE2:
                            //等待按空格键
                            updateEvent.WaitOne();
                            if (uRun) return;
                            //在这里添加锯片检测逻辑
                            ret = CheckSawPath(2);
                            if (!ret)
                            {
                                goto UPDATE2;
                            }
                            ret = RefreshDataGrid(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            PathIndex++;
                            goto SATRT;

                        case 31://L1
                            ret = MoveToGridPos(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            //等待按空格键
                            updateEvent.WaitOne();
                            if (uRun) return;
                            ret = RefreshDataGrid(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            PathIndex++;
                            global.rightParameter.dt.Rows[PathIndex][3] = global.rightParameter.dt.Rows[PathIndex - 1][7];
                            global.rightParameter.dt.Rows[PathIndex][4] = global.rightParameter.dt.Rows[PathIndex - 1][8];
                            Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.mainWindow.RefreshDataGridFun();
                            }));

                            ret = MoveToGridPos(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            //等待按空格键
                            updateEvent.WaitOne();
                            if (uRun) return;
                            ret = RefreshDataGrid(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            PathIndex++;
                            goto SATRT;

                        case 61:
                            ret = MoveToGridPos(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            //等待按空格键
                            updateEvent.WaitOne();
                            if (uRun) return;
                            ret = RefreshDataGrid(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            PathIndex++;
                            global.rightParameter.dt.Rows[PathIndex][3] = global.rightParameter.dt.Rows[PathIndex - 1][7];
                            global.rightParameter.dt.Rows[PathIndex][4] = global.rightParameter.dt.Rows[PathIndex - 1][8];
                            Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.mainWindow.RefreshDataGridFun();
                            }));

                            ret = MoveToGridPos(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            //等待按空格键
                            updateEvent.WaitOne();
                            if (uRun) return;
                            ret = RefreshDataGrid(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            PathIndex++;

                            global.rightParameter.dt.Rows[PathIndex][3] = global.rightParameter.dt.Rows[PathIndex - 1][7];
                            global.rightParameter.dt.Rows[PathIndex][4] = global.rightParameter.dt.Rows[PathIndex - 1][8];
                            Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.mainWindow.RefreshDataGridFun();
                            }));

                            ret = MoveToGridPos(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            //等待按空格键
                            updateEvent.WaitOne();
                            if (uRun) return;
                            ret = RefreshDataGrid(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            PathIndex++;

                            goto SATRT;
                        case 2:
                            PathIndex++;
                            goto SATRT;
                        case 4:
                        case 5:

                            ret = MoveToGridPos(5, 6, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            //等待按空格键
                            updateEvent.WaitOne();
                            if (uRun) return;
                            ret = RefreshDataGrid(5, 6, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            if (uRun) return;
                            ret = MoveToGridPos(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            //等待按空格键
                            updateEvent.WaitOne();
                            if (uRun) return;
                            ret = RefreshDataGrid(7, 8, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            PathIndex++;
                            goto SATRT;
                    }
                }
            }
            catch { }

            run = false;
            return;
        ERR:
            run = false;
            Enum e = EnumTool.GetEnumByValue(typeof(SystemErr), err.ToString());
            if (string.IsNullOrEmpty(msg))
                msg = Lang.T("下刀 异常，异常消息：") + EnumTool.GetEnumDescription(e);
            MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
        }

        /// <summary>
        /// 偏移
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Program7_Click(object sender, RoutedEventArgs e)
        {
            if (status7 == 1)
            {
                status7 = 2;
                Btn_Program7.Style = FindResource("ButtonStyle27") as Style;
                Btn_Start.IsEnabled = false;
                Btn_Pause.IsEnabled = false;
                Btn_Stop.IsEnabled = false;
                Btn_BackPoint.IsEnabled = false;
                Btn_NextPoint.IsEnabled = false;
                Btn_CutDown.IsEnabled = false;
                Btn_Program5.IsEnabled = false;
                Btn_Program6.IsEnabled = false;
                Btn_Program7.IsEnabled = true;
                Bt_Save.IsEnabled = false;
                Cb_MarkGroupSelect.IsEnabled = false;
                if (status5 == 2)
                    Btn_Program5_Click(sender, e);
                if (status6 == 2)
                    Btn_Program6_Click(sender, e);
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
                ShiftingPopup.HorizontalOffset = (this.Width - MainWindow.cameraPage.canvas.Width + ShiftingPopupGrid.Width) / 2;
                ShiftingPopup.IsOpen = true;
            }
            else
            {
                status7 = 1;
                ShiftingPopup.IsOpen = false;
                Btn_Program7.Style = FindResource("ButtonStyle26") as Style;
                Btn_Start.IsEnabled = true;
                Btn_Pause.IsEnabled = true;
                Btn_Stop.IsEnabled = true;
                Btn_BackPoint.IsEnabled = true;
                Btn_NextPoint.IsEnabled = true;
                Btn_CutDown.IsEnabled = true;
                Btn_Program5.IsEnabled = true;
                Btn_Program6.IsEnabled = true;
                Btn_Program7.IsEnabled = true;
                Bt_Save.IsEnabled = true;
                Cb_MarkGroupSelect.IsEnabled = true;
            }
        }

        /// <summary>
        /// 存档
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Bt_Save_Click(object sender, RoutedEventArgs e)
        {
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
                    if (!Directory.Exists(global.systemParameter.LeftProjPath))
                    {
                        Directory.CreateDirectory(global.systemParameter.LeftProjPath);
                    }
                    Common.Common.SaveProductData(true);
                    global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;
                    lParamOrg = BinaryFormatterClass.Deserialize() as LRParam;
                    MessageBox.Show(Lang.T("保存成功"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                }
                catch
                {
                    MessageBox.Show(Lang.T("保存失败"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                }
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                try
                {
                    if (!Directory.Exists(global.systemParameter.RightProjPath))
                    {
                        Directory.CreateDirectory(global.systemParameter.RightProjPath);
                    }
                    Common.Common.SaveProductData(false);
                    global.rightParameter = BinaryFormatterClass.Deserialize() as LRParam;
                    rParamOrg = BinaryFormatterClass.Deserialize() as LRParam;
                    MessageBox.Show(Lang.T("保存成功"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                }
                catch
                {
                    MessageBox.Show(Lang.T("保存失败"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                }
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Common.Common.WriteMessage(true, ThisFile, "Page_Loaded", (int)SystemErr.Err_None, Lang.T("模拟界面加载完成"));
            // 设定相机亮度
            global.Machine.SetMachineState(MachineState.OPERATE);
            global.cameraOne.ExposureTime = global.leftParameter.LightFunction5;
            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {
                global.cameraTwo.ExposureTime = global.rightParameter.LightFunction5;
            }
            global.currentPage = CurrentPage.SimulatedPage;
            Rb_1Plate.Visibility = Visibility.Hidden;
            Rb_2Plate.Visibility = Visibility.Hidden;
            MainWindow.cameraPage.canvas.IsEnabled = false;
            MainWindow.mainWindow.LeftDataGrid.IsEnabled = false;
            MainWindow.mainWindow.RightDataGrid.IsEnabled = false;
            MainWindow.mainWindow.sidePanel.Visibility = Visibility.Hidden;
            if (global.curUserAccount.UserName != "Developer")
            {
                MainWindow.cameraPage.Btn_Grage.Visibility = Visibility.Hidden;
            }
            global.cutterType = CutterType.Milling;
            float pos = 0;
            int err = 0;
            try
            {

                canvasWidth = MainWindow.cameraPage.canvas.Width;
                canvasHeight = MainWindow.cameraPage.canvas.Height;

                //global.MouseWidth = global.systemParameter.CutterDiameter * MainWindow.cameraPage.canvas.Width / (global.systemParameter.ResolutionX * global.CameraView_Width);
                //global.MouseHeight = global.systemParameter.CutterDiameter * MainWindow.cameraPage.canvas.Height / (global.systemParameter.ResolutionY * global.CameraView_Height);

                if (global.systemParameter.spindlesType == SpindlesType.Saw)
                {
                    global.MouseWidth = 300;
                    global.MouseHeight = global.systemParameter.SawThickness * MainWindow.mainWindow.CameraBorder.Height / (global.systemParameter.ResolutionY * global.CameraView_Height);
                }
                else
                {
                    if (global.CurrPlat.PlatName == 1)
                    {
                        global.MouseWidth = global.leftParameter.CutterDiameter * MainWindow.cameraPage.canvas.Width / (global.systemParameter.ResolutionX * global.CameraView_Width);
                        global.MouseHeight = global.leftParameter.CutterDiameter * MainWindow.cameraPage.canvas.Height / (global.systemParameter.ResolutionY * global.CameraView_Height);
                    }
                    else
                    {
                        global.MouseWidth = global.rightParameter.CutterDiameter * MainWindow.cameraPage.canvas.Width / (global.systemParameter.ResolutionX * global.CameraView_Width);
                        global.MouseHeight = global.rightParameter.CutterDiameter * MainWindow.cameraPage.canvas.Height / (global.systemParameter.ResolutionY * global.CameraView_Height);
                    }
                }
                Bitmap bitmap = new Bitmap((int)global.MouseWidth, (int)global.MouseHeight, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                MainWindow.cameraPage.SetCursor(bitmap);
                MainWindow.cameraPage.img.Width = MainWindow.cameraPage.canvas.Width;
                MainWindow.cameraPage.img.Height = MainWindow.cameraPage.canvas.Height;

                lineD.Visibility = Visibility.Hidden;

                SetCameraCont();
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
            }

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

            Xaxis = global.LCut.AxisX;
            Yaxis = global.LPlat.DevParameter.AxisIndex;
            Zaxis = global.LCut.AxisZ;
            EnabledUI(global.LPlat.PlatName, false);
            global.motion.GetPosition(global.LPlat.DevParameter.AxisIndex, ref pos, ref err);
            if (pos - global.systemParameter.SafeLocationY1 >= 50.1f)
            {
                global.LPlat.CurrPlatPos = PlatPos.Workpos;
                global.CurrPlat = global.LPlat;
                global.CurrCut = global.LCut;
                MainWindow.cameraPage.CameraChange(1);
                MSELECT = false;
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
                    global.CurrPlat = global.RPlat;
                    global.CurrCut = global.RCut;
                    global.RPlat.CurrPlatPos = PlatPos.Workpos;
                    MainWindow.cameraPage.CameraChange(2);
                    MSELECT = false;
                    Thread platformRunTread = new Thread(PlatformRunTreadFun);
                    platformRunTread.IsBackground = true;
                    platformRunTread.Start();
                }
            }


        }
        private void SetCameraCont()
        {
            MainWindow.cameraPage.lineV.Visibility = System.Windows.Visibility.Visible;
            MainWindow.cameraPage.lineH.Visibility = System.Windows.Visibility.Visible;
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
                                Xaxis = global.CurrCut.AxisX;
                                Yaxis = global.CurrPlat.DevParameter.AxisIndex;
                                Zaxis = global.CurrCut.AxisZ;
                                ret = global.CurrCut.MoveInWorkPos(ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                //EnabledUI(global.LPlat.PlatName, true);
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
                                    EnabledUI(global.LPlat.PlatName, false);
                                    ret=global.CurrCut.MoveToCameraFocalDistance(false, false, ref err);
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
                                        MainWindow.cameraPage.canvas.IsEnabled = false;

                                        MainWindow.mainWindow.RightDataGrid.IsEnabled = false;
                                        MainWindow.mainWindow.LeftDataGrid.IsEnabled = false;
                                        Common.Common.CloseAllPopups();
                                    }));
                                    if (global.leftParameter.Workpiece > 1)
                                    {
                                        ResetDataTable(1);
                                    }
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
                                Xaxis = global.CurrCut.AxisX;
                                Yaxis = global.CurrPlat.DevParameter.AxisIndex;
                                Zaxis = global.CurrCut.AxisZ;
                                ret = global.CurrCut.MoveInWorkPos(ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                EnabledUI(global.RPlat.PlatName, true);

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
                                    EnabledUI(global.RPlat.PlatName, false);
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
                                        MainWindow.cameraPage.canvas.IsEnabled = false;
                                        MainWindow.mainWindow.RightDataGrid.IsEnabled = false;
                                        MainWindow.mainWindow.LeftDataGrid.IsEnabled = false;
                                        Common.Common.CloseAllPopups();
                                    }));
                                    if (global.rightParameter.Workpiece > 1)
                                    {
                                        ResetDataTable(2);
                                    }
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
                string msg = "";
                Enum e = EnumTool.GetEnumByValue(typeof(SystemErr), err.ToString());
                if (string.IsNullOrEmpty(msg))
                    msg = EnumTool.GetEnumDescription(e);
                Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
            }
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
            Common.Common.WriteMessage(true, ThisFile, "Page_Unloaded", (int)SystemErr.Err_None, Lang.T("模拟界面退出完成"));
            Common.PublicModelMethod.FlushMemory();
        }
        private void ResetDataTable(int index)
        {

            if (index == 1)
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
            else if (index == 2)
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
        private void Cb_1Plate_Checked(object sender, RoutedEventArgs e)
        {
            global.CurrPlat.RecvEvent -= CurrPlat_RecvEvent;
            global.CurrPlat = global.LPlat;
            global.CurrCut = global.LCut;

            Xaxis = global.CurrCut.AxisX;
            Yaxis = global.CurrPlat.DevParameter.AxisIndex;
            Zaxis = global.CurrCut.AxisZ;
            global.CurrPlat.RecvEvent += CurrPlat_RecvEvent;
        }

        private void Cb_2Plate_Checked(object sender, RoutedEventArgs e)
        {
            global.CurrPlat.RecvEvent -= CurrPlat_RecvEvent;
            global.CurrPlat = global.RPlat;
            global.CurrCut = global.RCut;

            Xaxis = global.CurrCut.AxisX;
            Yaxis = global.CurrPlat.DevParameter.AxisIndex;
            Zaxis = global.CurrCut.AxisZ;
            global.CurrPlat.RecvEvent += CurrPlat_RecvEvent;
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
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    if (Convert.ToInt32(Tb_ShiftingStart.Text) < 1 || Convert.ToInt32(Tb_ShiftingStart.Text) > global.rightParameter.dt.Rows.Count)
                    {
                        Tb_ShiftingStart.Text = "1";
                    }
                }
            }
            catch { }
        }

        private void Tb_Start_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var textBox = sender as TextBox;
            //这是对中文值的判断
            if (textBox == null) return;
            //匹配只能输入一个小数点的浮点数
            Regex numbeRegex = new Regex("^[0-9]*$");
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
            //匹配只能输入一个小数点的浮点数
            Regex numbeRegex = new Regex("^[0-9]*$");
            e.Handled =
                    !numbeRegex.IsMatch(
                        textBox.Text.Insert(
                            textBox.SelectionStart, e.Text));
            textBox.Text = textBox.Text.Trim();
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
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    if (Convert.ToInt32(Tb_ShiftingEnd.Text) < 1 || Convert.ToInt32(Tb_ShiftingEnd.Text) > global.rightParameter.dt.Rows.Count)
                    {
                        Tb_ShiftingEnd.Text = global.rightParameter.dt.Rows.Count.ToString();
                    }
                }
            }
            catch { }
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
        /// <summary>
        /// 偏移确定
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_ShiftingOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_ShiftingStart.Text) > Convert.ToInt32(Tb_ShiftingEnd.Text))
                {
                    Tb_CopyInfo.Text = Lang.T("切割编号与切割区块无法对应，请确认！");
                    CopyInfoPopup.VerticalOffset = MainWindow.cameraPage.canvas.Height * 1 / 2;
                    CopyInfoPopup.HorizontalOffset = MainWindow.cameraPage.canvas.Width * 1.3 / 3;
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
            catch
            { }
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
        private void OnTimedEvent1(Object source, System.Timers.ElapsedEventArgs e)
        {
            Dispatcher.Invoke(new Action(() =>
            {
                CopyInfoPopup.IsOpen = false;
            }));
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

        private void EnabledUI(int PlatformIndex, bool Enable)
        {
            try
            {
                //左平台
                if (PlatformIndex == 1)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        Rb_Speed1.IsEnabled = Enable;
                        Rb_Speed2.IsEnabled = Enable;
                        Rb_Speed3.IsEnabled = Enable;
                        Btn_Start.IsEnabled = Enable;
                        Btn_Pause.IsEnabled = Enable;
                        Btn_Stop.IsEnabled = Enable;
                        Tb_StopTime.IsEnabled = Enable;
                        Btn_BackPoint.IsEnabled = Enable;
                        Btn_NextPoint.IsEnabled = Enable;
                        Btn_CutDown.IsEnabled = Enable;
                        Btn_Program5.IsEnabled = Enable;
                        Btn_Program6.IsEnabled = Enable;
                        Btn_Program7.IsEnabled = Enable;
                        Bt_Save.IsEnabled = Enable;
                    }));

                    if (Enable && !MSELECT)
                    {
                        BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.LeftProjPath, global.systemParameter.LeftProjName);
                        lParamOrg = BinaryFormatterClass.Deserialize() as LRParam;
                        global.leftParameter.KeySt = -1;
                        lParamOrg.KeySt = -1;
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Tb_StopTime.Text = global.leftParameter.SimulatedStopTime.ToString();
                            Rb_Speed1.IsChecked = global.leftParameter.SimulatedSpeed1;
                            Rb_Speed2.IsChecked = global.leftParameter.SimulatedSpeed2;
                            Rb_Speed3.IsChecked = global.leftParameter.SimulatedSpeed3;
                            if (global.leftParameter.SimulatedSpeed1)
                            {
                                global.leftParameter.SimulatedSpeed = 2;
                            }
                            else if (global.leftParameter.SimulatedSpeed2)
                            {
                                global.leftParameter.SimulatedSpeed = 8;
                            }
                            else if (global.leftParameter.SimulatedSpeed2)
                            {
                                global.leftParameter.SimulatedSpeed = 16;
                            }
                            if (!Rb_Speed1.IsChecked.Value && !Rb_Speed2.IsChecked.Value && !Rb_Speed3.IsChecked.Value)
                                Rb_Speed1.IsChecked = true;
                        }));
                        if (global.leftParameter.CutAmountStart == 0)
                            global.leftParameter.CutAmountStart = 1;
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            RefreshDataGridFun();
                            if (status6 == 2)
                                Btn_Program6_Click(null, null);
                            if (global.leftParameter.Workpiece > 1)
                            {
                                MuchMarkGrid.Visibility = Visibility.Visible;
                                Cb_MarkGroupSelect.IsEnabled = Enable;
                                //if (!MSELECT)
                                {
                                    Cb_MarkGroupSelect.Items.Clear();
                                    for (int i = 0; i < global.leftParameter.Workpiece; i++)
                                        Cb_MarkGroupSelect.Items.Add((i + 1).ToString());
                                    Cb_MarkGroupSelect.SelectedIndex = 0;

                                    ds.Clear();
                                    for (int i = 0; i < global.leftParameter.Workpiece; i++)
                                    {
                                        DataTable t = lParamOrg.dt.Clone();
                                        ds.Add(t);
                                    }

                                    DataTable fullDt = lParamOrg.dt;   // ★ 用原始全量数据，不是 global.leftParameter.dt
                                    DataTable seg = fullDt.Clone();
                                    int lastWp = 1;

                                    for (int i = 0; i < fullDt.Rows.Count; i++)
                                    {
                                        int type = Convert.ToInt32(fullDt.Rows[i][11].ToString());
                                        int wp = Convert.ToInt32(fullDt.Rows[i][2].ToString());

                                        if (type == 7)   // 分段行
                                        {
                                            // 把已累积的 seg 存入对应工件槽（工件号 wp-1 前的那一段）
                                            if (lastWp <= ds.Count)
                                                ds[lastWp - 1] = seg.Copy();
                                            seg = fullDt.Clone();
                                            lastWp = wp;   // 分隔行的 [2] 表示"下一段的工件号"
                                        }
                                        else
                                        {
                                            seg.ImportRow(fullDt.Rows[i]);
                                        }
                                    }
                                    if (lastWp <= ds.Count)
                                        ds[lastWp - 1] = seg.Copy();

                                    // 初始显示第 1 组
                                    global.leftParameter.dt = ds[0].Copy();
                                    for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                                        global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                                }
                            }
                            else
                            {
                                MuchMarkGrid.Visibility = Visibility.Hidden;
                            }
                           RefreshDataGridFun();
                        }));
                    }

                }
                //右平台
                else if (PlatformIndex == 2)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {

                        Rb_Speed1.IsEnabled = Enable;
                        Rb_Speed2.IsEnabled = Enable;
                        Rb_Speed3.IsEnabled = Enable;
                        Btn_Start.IsEnabled = Enable;
                        Btn_Pause.IsEnabled = Enable;
                        Btn_Stop.IsEnabled = Enable;
                        Tb_StopTime.IsEnabled = Enable;
                        Btn_BackPoint.IsEnabled = Enable;
                        Btn_NextPoint.IsEnabled = Enable;
                        Btn_CutDown.IsEnabled = Enable;
                        Btn_Program5.IsEnabled = Enable;
                        Btn_Program6.IsEnabled = Enable;
                        Btn_Program7.IsEnabled = Enable;
                        Bt_Save.IsEnabled = Enable;
                    }));

                    if (Enable && !MSELECT)
                    {
                        BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.RightProjPath, global.systemParameter.RightProjName);
                        rParamOrg = BinaryFormatterClass.Deserialize() as LRParam;
                        global.rightParameter.KeySt = -1;
                        rParamOrg.KeySt = -1;
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Tb_StopTime.Text = global.rightParameter.SimulatedStopTime.ToString();
                            Rb_Speed1.IsChecked = global.rightParameter.SimulatedSpeed1;
                            Rb_Speed2.IsChecked = global.rightParameter.SimulatedSpeed2;
                            Rb_Speed3.IsChecked = global.rightParameter.SimulatedSpeed3;
                            if (global.rightParameter.SimulatedSpeed1)
                            {
                                global.rightParameter.SimulatedSpeed = 2;
                            }
                            else if (global.rightParameter.SimulatedSpeed2)
                            {
                                global.rightParameter.SimulatedSpeed = 8;
                            }
                            else if (global.rightParameter.SimulatedSpeed2)
                            {
                                global.rightParameter.SimulatedSpeed = 16;
                            }
                            if (!Rb_Speed1.IsChecked.Value && !Rb_Speed2.IsChecked.Value && !Rb_Speed3.IsChecked.Value)
                                Rb_Speed1.IsChecked = true;
                        }));
                        if (global.rightParameter.CutAmountStart == 0)
                            global.rightParameter.CutAmountStart = 1;
                        this.Dispatcher.Invoke(new Action(() =>
                        {
                            RefreshDataGridFun();
                            if (global.rightParameter.Workpiece > 1)
                            {
                                MuchMarkGrid.Visibility = Visibility.Visible;
                                Cb_MarkGroupSelect.IsEnabled = Enable;
                                //if (!MSELECT)
                                {
                                    Cb_MarkGroupSelect.Items.Clear();
                                    for (int i = 0; i < global.rightParameter.Workpiece; i++)
                                        Cb_MarkGroupSelect.Items.Add((i + 1).ToString());
                                    Cb_MarkGroupSelect.SelectedIndex = 0;

                                    ds.Clear();
                                    for (int i = 0; i < global.rightParameter.Workpiece; i++)
                                    {
                                        DataTable t = rParamOrg.dt.Clone();
                                        ds.Add(t);
                                    }

                                    DataTable fullDt = rParamOrg.dt;   // ★ 用原始全量数据，不是 global.leftParameter.dt
                                    DataTable seg = fullDt.Clone();
                                    int lastWp = 1;

                                    for (int i = 0; i < fullDt.Rows.Count; i++)
                                    {
                                        int type = Convert.ToInt32(fullDt.Rows[i][11].ToString());
                                        int wp = Convert.ToInt32(fullDt.Rows[i][2].ToString());

                                        if (type == 7)   // 分段行
                                        {
                                            // 把已累积的 seg 存入对应工件槽（工件号 wp-1 前的那一段）
                                            if (lastWp <= ds.Count)
                                                ds[lastWp - 1] = seg.Copy();
                                            seg = fullDt.Clone();
                                            lastWp = wp;   // 分隔行的 [2] 表示"下一段的工件号"
                                        }
                                        else
                                        {
                                            seg.ImportRow(fullDt.Rows[i]);
                                        }
                                    }
                                    if (lastWp <= ds.Count)
                                        ds[lastWp - 1] = seg.Copy();

                                    // 初始显示第 1 组
                                    global.rightParameter.dt = ds[0].Copy();
                                    for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                                        global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                                }
                            }
                            else
                            {
                                MuchMarkGrid.Visibility = Visibility.Hidden;
                            }
                            RefreshDataGridFun();
                        }));
                    }

                }
                else if (!Enable)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        Rb_Speed1.IsEnabled = Enable;
                        Rb_Speed2.IsEnabled = Enable;
                        Rb_Speed3.IsEnabled = Enable;
                        Btn_Start.IsEnabled = Enable;
                        Btn_Pause.IsEnabled = Enable;
                        Btn_Stop.IsEnabled = Enable;
                        Tb_StopTime.IsEnabled = Enable;
                        Btn_BackPoint.IsEnabled = Enable;
                        Btn_NextPoint.IsEnabled = Enable;
                        Btn_CutDown.IsEnabled = Enable;
                        Btn_Program5.IsEnabled = Enable;
                        Btn_Program6.IsEnabled = Enable;
                        Btn_Program7.IsEnabled = Enable;
                        Bt_Save.IsEnabled = Enable;
                        Cb_MarkGroupSelect.IsEnabled = Enable;
                        MuchMarkGrid.Visibility = Visibility.Hidden;
                    }));
                }
            }
            catch
            { }
        }
        private void Cb_MarkGroupSelect_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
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

        private bool CheckMark(int markIndex, ref string msg)
        {
            int ShotNum = 0;
        SHORT:
            Bitmap ho_Image = null;
            //HOperatorSet.GenEmptyObj(out ho_Image);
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
            if (ho_Image != null)
            {
                ho_Image.Dispose();
                //
            }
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
                    MainWindow.cameraPage.canvas.IsEnabled = true;
                    MainWindow.mainWindow.ManualCalMarkPopup.VerticalOffset = 360;
                    MainWindow.mainWindow.ManualCalMarkPopup.HorizontalOffset = MainWindow.cameraPage.canvas.Width + 50;
                    MainWindow.mainWindow.ManualCalMarkPopup.IsOpen = true;
                }));
                //Thread.Sleep(50);
                global.ManualCalMarkEvent.WaitOne();
                if (global.ManualOK)
                {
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
                            MainWindow.cameraPage.canvas.IsEnabled = false;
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
                            MainWindow.cameraPage.canvas.IsEnabled = false;
                        }));
                        Common.Common.WriteMessage(false, ThisFile, "CheckMark", (int)SystemErr.Err_CutTask_FIND_MARK_FAIL, Lang.T("->运行:-->MARK点查找失败,手动查找MARK"));
                        Common.Common.WriteMessage(false, ThisFile, "CheckMark", (int)0, Lang.F("已手动修正右平台MARK点{0}", markIndex));
                    }
                    return true;
                }
                else
                {
                    if (string.IsNullOrEmpty(msg))
                        msg = Lang.T("Mark1点寻找失败！");
                    return false;
                }
            }
            return true; ;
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
            INITCOMPLETE = false;
            run = true;
            string msg = "";
            float[] poslist = new float[2];
            bool visionPara = true;
            float cameraFocal = 0;
            err = 0;
            //判定是否需要Mark点对位
            if (global.CurrPlat.PlatName == 1)
            {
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
                //Z轴先升到0位
                //bool ret = global.motion.Move(Zaxis, 0, true, ref err);
                //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                //ret = global.motion.WaitAxis(Zaxis, 0, 0.1f, ref err);
                //if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                bool ret = global.CurrCut.MoveToCameraFocalDistance(false, false, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (!visionPara)
                {
                    ret = global.CurrPlat.MoveToWork(ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    bool bHaveData = false;
                    if (global.CurrPlat.PlatName == 1 && MainWindow.mainWindow.LeftDataGrid.Items.Count >= 1) bHaveData = true;
                    else if (global.CurrPlat.PlatName == 2 && MainWindow.mainWindow.RightDataGrid.Items.Count >= 1) bHaveData = true;
                    else bHaveData = false;
                    if(bHaveData)
                    EnabledUI(global.CurrPlat.PlatName, true);
                }
                else
                {
                    ret = global.CurrPlat.MoveToWork(ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    //移动到Mark 点位
                    int[] axislist = { Xaxis, Yaxis };
                    ret = global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    ret = global.motion.WaitAxis(axislist, poslist, 0.1f, ref err);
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
                        dstX = Math.Abs(global.leftParameter.CurMarkPoint2.X - global.leftParameter.BaseMarkPoint2[MSINDEX].X);
                        dstY = Math.Abs(global.leftParameter.CurMarkPoint2.Y - global.leftParameter.BaseMarkPoint2[MSINDEX].Y);
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        dstX = Math.Abs(global.rightParameter.CurMarkPoint2.X - global.rightParameter.BaseMarkPoint2[MSINDEX].X);
                        dstY = Math.Abs(global.rightParameter.CurMarkPoint2.Y - global.rightParameter.BaseMarkPoint2[MSINDEX].Y);
                    }
                    dst = (float)Math.Sqrt(dstX * dstX + dstY * dstY);
                    if (dst > global.systemParameter.MarkDeviationUpperLimit)
                    {
                        msg = Lang.T("Mark2点偏差值大于设定上限！");
                        goto ERR;
                    }
                    bool bHaveData = false;
                    if (global.CurrPlat.PlatName == 1 && MainWindow.mainWindow.LeftDataGrid.Items.Count >= 1) bHaveData = true;
                    else if (global.CurrPlat.PlatName == 2 && MainWindow.mainWindow.RightDataGrid.Items.Count >= 1) bHaveData = true;
                    else bHaveData = false;
                 
                        if (bHaveData)
                        EnabledUI(global.CurrPlat.PlatName, true);
                }
            }
            INITCOMPLETE = true;
            run = false;
            if (global.CurrPlat.PlatName == 1)
            {
                global.cameraOne.ExposureTime = global.leftParameter.LightFunction5;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    global.cameraTwo.ExposureTime = global.rightParameter.LightFunction5;
                }
                else
                {
                    global.cameraOne.ExposureTime = global.rightParameter.LightFunction5;
                }
            }
            this.Dispatcher.Invoke(new Action(() =>
            {
                MainWindow.cameraPage.canvas.IsEnabled = true;
                if (global.CurrPlat.PlatName == 1)
                {
                    MainWindow.mainWindow.LeftDataGrid.IsEnabled = true;
                    MainWindow.mainWindow.RightDataGrid.IsEnabled = false;
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    MainWindow.mainWindow.LeftDataGrid.IsEnabled = false;
                    MainWindow.mainWindow.RightDataGrid.IsEnabled = true;
                }
            }));
            return;
        ERR:
            if (global.CurrPlat.PlatName == 1)
            {
                global.cameraOne.ExposureTime = global.leftParameter.LightFunction5;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    global.cameraTwo.ExposureTime = global.rightParameter.LightFunction5;
                }
                else
                {
                    global.cameraOne.ExposureTime = global.rightParameter.LightFunction5;
                }
            }
            INITCOMPLETE = false;
            run = false;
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
            MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
        }

        private bool[] KEYPRESS = new bool[8] { true, true, true, true, true, true, true, true };
        private bool[] CTIME = new bool[8] { true, true, true, true, true, true, true, true };
        //DateTime dt1 = DateTime.Now;
        private DateTime[] dtPress = new DateTime[8];
        public void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            //if (global.isMouseMoving || global.isKeyUnEnable)
            //{
            //    return;
            //}
            //global.isKeyPressing = true;

            global.CameraCanvasClick = true;
            if (run) return;
            MainWindow.cameraPage.DisableCameraPopup();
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
                    //updateEvent.Set();
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    global.rightParameter.KeySt = 1;
                    //updateEvent.Set();
                }
                global.CameraCanvasClick = false;
                e.Handled = true;
            }
            else if (e.Key == Key.Left && Keyboard.Modifiers == ModifierKeys.Shift)
            {
                e.Handled = true;
                if (!bkeyIsEnable)
                {
                    return;
                }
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
                if (!bkeyIsEnable)
                {
                    return;
                }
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
                if (!bkeyIsEnable)
                {
                    return;
                }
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
                if (!bkeyIsEnable)
                {
                    return;
                }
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
                if (!bkeyIsEnable)
                {
                    return;
                }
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
                if (!bkeyIsEnable)
                {
                    return;
                }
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
                if (!bkeyIsEnable)
                {
                    return;
                }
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
                if (!bkeyIsEnable)
                {
                    return;
                }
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
            //if (global.isMouseMoving || global.isKeyUnEnable)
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

        private void Btn_CutDown_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
