using Seprays.Model.Localization;
using Seprays.Vision;
using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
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
using Seprays.Core.Control;
//using ZMSYSTEM.SystemConfig;
using ZMSYSTEM.Services;
using Seprays.Motion;
using Seprays.Core;
using ZMSYSTEM.Common;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;


namespace ZMSYSTEM.UI
{
    /// <summary>
    /// SimulatedWindow.xaml 的交互逻辑
    /// </summary>
    public partial class SimulatedWindow : Window
    {
        public delegate void RefreshDataGridHandler();
        public event RefreshDataGridHandler RefreshDataGridFun;
        bool STOP = false;
        private DispatcherTimer dpTimer; //在UI线程中，当UI线程暂停时，dpTimer也会中断。
        private Line lineD = new Line();
        private Line lineV = new Line();
        private Line lineH = new Line();
        private Line lineV1 = new Line();
        private Line lineV2 = new Line();
        private Line lineH1 = new Line();
        private Line lineH2 = new Line();
        private bool Result = true;
        private int MarkIndex = 0;
        private int CurMarkIndex = 0;
        private int STEP = 0;
        private int PLSTEP = 0;
        private Thread platformThread = null;
        public static bool pTRun = true;
        public static bool Shot = false;
        public static bool sRun = true;
        public static int PathIndex = 0;
        public static PointF orgPointF = new PointF();
        public static bool cutDownBtnUp = false;
        public double canvasWidth = 0;
        public double canvasHeight = 0;
        public static bool uRun = false;
        public static int USTEP = 0;
        public LRParam lrParamOrg;
        public float TrimSpeed = 0.01f;
        public List<DataTable> ds = new List<DataTable>();
        public static int MSINDEX = 0;
        public static bool INITCOMPLETE = false;
        public bool MSELECT = false;
        public PointF CurPoint1 = new PointF();
        public PointF CurPoint2 = new PointF();
        //public bool LeftPlatMove = false;
        //public bool RightPlatMove = false;
        public bool LeftPlatFindMark = false;
        public bool RightPlatFindMark = false;
        public long orgExposureTime;
        public long orgSaturation;
        public float orgGamma;
        public SimulatedWindow()
        {
            InitializeComponent();
            INITCOMPLETE = false;
            MSINDEX = 0;
            //dpTimer = new DispatcherTimer();
            //dpTimer.Interval = TimeSpan.FromMilliseconds(100);
            //dpTimer.Tick += Dptimer_Tick;
            //dpTimer.Start();
            platformThread = new Thread(platformThreadFun);
            platformThread.IsBackground = true;
            platformThread.Start();
            Thread Camera1Thread = new Thread(new ThreadStart(Camera1ThreadFun));
            Camera1Thread.IsBackground = true;
            Camera1Thread.Start();
        }

        private void platformThreadFun()
        {
            pTRun = true;
            while (pTRun)
            {
                try
                {

                    if (global.motion.Handle != (IntPtr)0)
                    {
                        uint iostate = 0;
                        int nAxis = global.systemParameter.iAxisY1;
                        zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[16], ref iostate);
                        if (iostate == 1 && !MainWindow.LeftPlatMove)
                        {
                            int ct = 0;
                            while (true)
                            {
                                zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[16], ref iostate);
                                if (iostate != 1)
                                    break;
                                ct++;
                                if (ct > 2000)
                                    break;
                                Thread.Sleep(2);
                            }
                            if (MainWindow.LeftPlatformIndex == 0)
                            {
                                MainWindow.PlatformIndex = 1;
                                MainWindow.LeftPlatformIndex = 1;
                                int runstate = 0;
                                nAxis = global.systemParameter.iAxisY1;
                                //EnabledUI(MainWindow.PlatformIndex, true);
                                zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, nAxis, ref runstate);
                                if (runstate != 0)
                                {
                                    try
                                    {
                                        float curpos = 0;
                                        zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                                        if (curpos < global.systemParameter.SafeLocationY1 + 20)
                                        {
                                            int dir = 1;
                                            if (global.motion.Handle != (IntPtr)0)
                                            {
                                                //zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                                //zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y1);
                                                //zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y1);
                                                //zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Y1);
                                                //zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y1);
                                                //zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y1);
                                                //zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y1);
                                                ////zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                                ////zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                                ////zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                                //zmcaux.ZAux_Direct_Single_MoveAbs(global.motion.Handle, nAxis, dir * (250));
                                                MainWindow.LeftPlatMove = true;
                                                MainWindow.LeftAxisMove = true;
                                                PlatThreadParam platThreadParam = new PlatThreadParam();
                                                switch (SystemCofigXml.ModelType)
                                                {
                                                    case "ZM300N":
                                                    case "ZM360AT":
                                                        zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[14], 1);
                                                        if (SystemCofigXml.CoverPlate)
                                                            platThreadParam.PLSTEP = -7;
                                                        else
                                                            platThreadParam.PLSTEP = 0;
                                                        break;
                                                    default:
                                                        platThreadParam.PLSTEP = 0;
                                                        break;
                                                }
                                                platThreadParam.PlatformIndexT = 1;
                                                MSELECT = false;
                                                Thread platformRunTread = new Thread(new ParameterizedThreadStart(PlatformRunTreadFun));
                                                platformRunTread.IsBackground = true;
                                                platformRunTread.Start(platThreadParam);
                                            }
                                            else
                                            {
                                                MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                                            }
                                        }
                                    }
                                    catch
                                    {
                                        MessageBox.Show(Lang.T("Y1轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                                    }
                                }
                            }
                            else
                            {
                                if (MainWindow.PlatformIndex == 1)
                                {
                                    MainWindow.PlatformIndex = 0;
                                    EnabledUI(MainWindow.PlatformIndex, false);
                                }
                                //MainWindow.LeftPlatformIndex = 0;
                                int runstate = 0;
                                nAxis = global.systemParameter.iAxisY1;

                                zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, nAxis, ref runstate);
                                if (runstate != 0)
                                {
                                    try
                                    {
                                        float curpos = 0;
                                        zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                                        if (curpos >= global.systemParameter.SafeLocationY1)
                                        {
                                            int dir = 1;
                                            if (global.motion.Handle != (IntPtr)0)
                                            {
                                                if (RightPlatFindMark)
                                                    continue;
                                                MainWindow.LeftPlatMove = true;
                                                MainWindow.LeftAxisMove = true;
                                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y1);
                                                zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y1);
                                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Y1);
                                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y1);
                                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y1);
                                                zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y1);
                                                //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                                //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                                //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                                zmcaux.ZAux_Direct_Single_MoveAbs(global.motion.Handle, nAxis, dir * (global.systemParameter.SafeLocationY1));
                                                PlatThreadParam platThreadParam = new PlatThreadParam();
                                                platThreadParam.PLSTEP = 50;
                                                platThreadParam.PlatformIndexT = 1;
                                                Thread platformRunTread = new Thread(new ParameterizedThreadStart(PlatformRunTreadFun));
                                                platformRunTread.IsBackground = true;
                                                platformRunTread.Start(platThreadParam);
                                            }
                                            else
                                            {
                                                MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                                            }
                                        }
                                    }
                                    catch
                                    {
                                        MessageBox.Show(Lang.T("Y1轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                                    }
                                }
                            }
                        }
                        iostate = 0;
                        zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[17], ref iostate);
                        if (iostate == 1 && !MainWindow.RightPlatMove)
                        {
                            int ct = 0;
                            while (true)
                            {
                                zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[17], ref iostate);
                                if (iostate != 1)
                                    break;
                                ct++;
                                if (ct > 1000)
                                    break;
                                Thread.Sleep(2);
                            }
                            if (MainWindow.RightPlatformIndex == 0)
                            {
                                MainWindow.RightPlatformIndex = 1;
                                MainWindow.PlatformIndex = 2;
                                int runstate = 0;
                                nAxis = global.systemParameter.iAxisY2;
                                if(global.systemParameter.SinglePlatMode)
                                {
                                    MainWindow.PlatformIndex = 1;
                                    nAxis = global.systemParameter.iAxisY1;
                                }
                                //EnabledUI(MainWindow.PlatformIndex, true);
                                zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, nAxis, ref runstate);
                                if (runstate != 0)
                                {
                                    try
                                    {
                                        float curpos = 0;
                                        zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                                        if (curpos < global.systemParameter.SafeLocationY2 + 20)
                                        {
                                            int dir = 1;
                                            if (global.motion.Handle != (IntPtr)0)
                                            {
                                                //zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                                //zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y2);
                                                //zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y2);
                                                //zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Y2);
                                                //zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y2);
                                                //zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y2);
                                                //zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y2);
                                                ////zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                                ////zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                                ////zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                                //zmcaux.ZAux_Direct_Single_MoveAbs(global.motion.Handle, nAxis, dir * (250));
                                                MainWindow.RightPlatMove = true;
                                                MainWindow.RightAxisMove = true;
                                                PlatThreadParam platThreadParam = new PlatThreadParam();
                                                switch (SystemCofigXml.ModelType)
                                                {
                                                    case "ZM300N":
                                                    case "ZM360AT":
                                                        zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[14], 1);
                                                        if (SystemCofigXml.CoverPlate)
                                                            platThreadParam.PLSTEP = -7;
                                                        else
                                                            platThreadParam.PLSTEP = 0;
                                                        break;
                                                    default:
                                                        platThreadParam.PLSTEP = 0;
                                                        break;
                                                }
                                                platThreadParam.PlatformIndexT = 2;
                                                if(global.systemParameter.SinglePlatMode)
                                                    platThreadParam.PlatformIndexT = 1;
                                                MSELECT = false;
                                                Thread platformRunTread = new Thread(new ParameterizedThreadStart(PlatformRunTreadFun));
                                                platformRunTread.IsBackground = true;
                                                platformRunTread.Start(platThreadParam);
                                            }
                                            else
                                            {
                                                MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                                            }
                                        }
                                    }
                                    catch
                                    {
                                        MessageBox.Show(Lang.T("Y2轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                                    }
                                }
                            }
                            else
                            {
                                if (MainWindow.PlatformIndex == 2)
                                {
                                    MainWindow.PlatformIndex = 0;
                                    EnabledUI(MainWindow.PlatformIndex, false);
                                }
                                //MainWindow.RightPlatformIndex = 0;
                                int runstate = 0;
                                nAxis = global.systemParameter.iAxisY2;
                                if(global.systemParameter.SinglePlatMode)
                                {
                                    if (MainWindow.PlatformIndex == 1)
                                    {
                                        MainWindow.PlatformIndex = 0;
                                        EnabledUI(MainWindow.PlatformIndex, false);
                                    }
                                    nAxis = global.systemParameter.iAxisY1;
                                }
                                zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, nAxis, ref runstate);
                                if (runstate != 0)
                                {
                                    try
                                    {
                                        float curpos = 0;
                                        zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                                        if (curpos >= global.systemParameter.SafeLocationY2)
                                        {
                                            int dir = 1;
                                            if (global.motion.Handle != (IntPtr)0)
                                            {
                                                if (LeftPlatFindMark)
                                                    continue;
                                                MainWindow.RightPlatMove = true;
                                                MainWindow.RightAxisMove = true;
                                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y2);
                                                zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y2);
                                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Y2);
                                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y2);
                                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y2);
                                                zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y2);
                                                //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                                //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                                //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                                zmcaux.ZAux_Direct_Single_MoveAbs(global.motion.Handle, nAxis, dir * (global.systemParameter.SafeLocationY2));
                                                PlatThreadParam platThreadParam = new PlatThreadParam();
                                                platThreadParam.PLSTEP = 50;
                                                platThreadParam.PlatformIndexT = 2;
                                                if(global.systemParameter.SinglePlatMode)
                                                    platThreadParam.PlatformIndexT = 1;
                                                Thread platformRunTread = new Thread(new ParameterizedThreadStart(PlatformRunTreadFun));
                                                platformRunTread.IsBackground = true;
                                                platformRunTread.Start(platThreadParam);
                                            }
                                            else
                                            {
                                                MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                                            }
                                        }
                                    }
                                    catch
                                    {
                                        MessageBox.Show(Lang.T("Y2轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                                    }
                                }
                            }
                        }
                    }
                }
                catch
                { }
                Thread.Sleep(100);
            }
        }

        private void PlatformRunTreadFun(object ob)
        {
            PlatThreadParam platThreadParam = ob as PlatThreadParam;
            string msg = "";
            MainWindow.pLRun = true;
            int PLSTEP = platThreadParam.PLSTEP;
            int PlatformIndexT = platThreadParam.PlatformIndexT;
            int nAxis = global.systemParameter.iAxisX;
            int runstate;
            float curpos;
            float Pos = 0;
            uint iostate = 0;
            uint iostate1 = 0;
            int outtime = 0;
            int ShotNum = 0;
            while (MainWindow.pLRun)
            {
                switch (PLSTEP)
                {
                    case -7:
                        try
                        {
                            if (PlatformIndexT == 1)
                            {
                                if (RightPlatFindMark)
                                    break;
                            }
                            else if (PlatformIndexT == 2)
                            {
                                if (LeftPlatFindMark)
                                    break;
                            }
                            nAxis = global.systemParameter.iAxisZ;
                            //int dir = -1;
                            float dst = 0;

                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Z);
                                zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Z);
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Z);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Z);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Z);
                                zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Z);
                                //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                zmcaux.ZAux_Direct_Single_MoveAbs(global.motion.Handle, nAxis, dst);
                            }
                            else
                            {
                                //System.Windows.MessageBox.Show("控制器链接失败", "提示", MessageBoxButton.OK, MessageBoxImage.Error);
                                msg = "控制器链接失败";
                                global.logger.Info("定位-->当前步数:" + PLSTEP.ToString() + "-->信息：控制器链接失败");
                                PLSTEP = 100;
                                break;
                            }
                        }
                        catch
                        {
                            //System.Windows.MessageBox.Show("控制器链接异常", "提示", MessageBoxButton.OK, MessageBoxImage.Error);
                            msg = "控制器链接异常";
                            global.logger.Info("定位-->当前步数:" + PLSTEP.ToString() + "-->信息：控制器链接异常");
                            PLSTEP = 100;
                            break;
                        }
                        PLSTEP = -6;
                        break;
                    case -6:
                        nAxis = global.systemParameter.iAxisZ;
                        runstate = 0;
                        curpos = 0;
                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, nAxis, ref runstate);
                        zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                        //zmcaux.ZAux_Direct_GetVpSpeed(global.motion.Handle, nAxis, ref curspeed);
                        if (runstate != 0)
                        {
                            float dst = 0;
                            if (curpos > dst - 0.1 &&
                                    curpos < dst + 0.1)
                            {
                                PLSTEP = -5;
                            }
                            else
                            {
                                //System.Windows.MessageBox.Show("Z轴没有到原点位置！", "提示", MessageBoxButton.OK, MessageBoxImage.Error);
                                msg = "Z轴没有到原点位置";
                                global.logger.Info("定位-->当前步数:" + PLSTEP.ToString() + "-->信息：Z轴没有到原点位置！");
                                PLSTEP = 100;
                            }
                        }
                        break;
                    case -5:
                        if (PlatformIndexT == 1)
                        {
                            iostate = 0;
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[38], ref iostate);
                            if (iostate != 1)
                            {
                                iostate = 0;
                                zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[37], ref iostate);
                                if (iostate == 1)
                                {
                                    zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[20], 1);
                                    zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[21], 0);
                                }
                            }
                        }
                        if (PlatformIndexT == 2 || global.systemParameter.SinglePlatMode)
                        {
                            iostate = 0;
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[42], ref iostate);
                            if (iostate != 1)
                            {
                                iostate = 0;
                                zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[41], ref iostate);
                                if (iostate == 1)
                                {
                                    zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[24], 1);
                                    zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[25], 0);
                                }
                            }
                        }
                        PLSTEP = -4;
                        break;
                    case -4:
                        if (PlatformIndexT == 1)
                        {
                            iostate = 0;
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[30], ref iostate);
                            if (iostate == 1)
                            {
                                //HomeRun = false;
                                //System.Windows.MessageBox.Show("请不要触碰左光栅！", "提示", MessageBoxButton.OK, MessageBoxImage.Error);
                                msg = "请不要触碰左光栅！";
                                global.logger.Info("定位-->当前步数:" + PLSTEP.ToString() + "-->信息：请不要触碰左光栅！");
                                PLSTEP = 100;
                                break;
                            }
                        }
                        if (PlatformIndexT == 2 || global.systemParameter.SinglePlatMode)
                        {
                            iostate = 0;
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[31], ref iostate);
                            if (iostate == 1)
                            {
                                //HomeRun = false;
                                //System.Windows.MessageBox.Show("请不要触碰右光栅！", "提示", MessageBoxButton.OK, MessageBoxImage.Error);
                                msg = "请不要触碰右光栅！";
                                global.logger.Info("定位-->当前步数:" + PLSTEP.ToString() + "-->信息：请不要触碰右光栅！");
                                PLSTEP = 100;
                                break;
                            }
                        }
                        PLSTEP = -3;
                        break;
                    case -3:
                        if (PlatformIndexT == 1)
                        {
                            iostate = 0;
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[38], ref iostate);
                            if (iostate != 1)
                            {
                                zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[22], 1);
                                zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[23], 0);
                            }
                        }
                        if (PlatformIndexT == 2 || global.systemParameter.SinglePlatMode)
                        {
                            iostate = 0;
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[42], ref iostate);
                            if (iostate != 1)
                            {
                                zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[26], 1);
                                zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[27], 0);
                            }
                        }
                        PLSTEP = -2;
                        //LeftStatus = false;
                        //RightStatus = false;
                        outtime = 0;
                        break;
                    case -2:
                        if (PlatformIndexT == 1)
                        {
                            iostate = 0;
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[30], ref iostate);
                            if (iostate == 1)
                            {
                                iostate = 0;
                                zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[38], ref iostate);
                                if (iostate != 1)
                                {
                                    zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[22], 0);
                                    zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[23], 0);
                                    msg = "请不要触碰左光栅";
                                    global.logger.Info("定位-->当前步数:" + PLSTEP.ToString() + "-->信息：请不要触碰左光栅！");
                                    PLSTEP = 100;
                                    break;
                                }
                            }
                            iostate = 0;
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[38], ref iostate);
                            if (iostate == 1 && !global.systemParameter.SinglePlatMode)
                            {
                                zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[21], 1);
                                zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[20], 0);
                                PLSTEP = -1;
                                outtime = 0;
                            }
                        }
                        if (PlatformIndexT == 2 || global.systemParameter.SinglePlatMode)
                        {
                            iostate1 = 0;
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[31], ref iostate1);
                            if (iostate1 == 1)
                            {
                                iostate1 = 0;
                                zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[42], ref iostate1);
                                if (iostate1 != 1)
                                {
                                    zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[26], 0);
                                    zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[27], 0);
                                    msg = "请不要触碰右光栅";
                                    global.logger.Info("定位-->当前步数:" + PLSTEP.ToString() + "-->信息：请不要触碰右光栅！");
                                    PLSTEP = 100;
                                    break;
                                }
                            }
                            iostate1 = 0;
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[42], ref iostate1);
                            if (PlatformIndexT == 2 && !global.systemParameter.SinglePlatMode)
                                iostate = iostate1;
                            if (iostate == 1 && iostate1 == 1)
                            {
                                if (PlatformIndexT == 2 && !global.systemParameter.SinglePlatMode)
                                {
                                    zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[25], 1);
                                    zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[24], 0);
                                }
                                else
                                {
                                    zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[21], 1);
                                    zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[20], 0);
                                    zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[25], 1);
                                    zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[24], 0);
                                }
                                PLSTEP = -1;
                                outtime = 0;
                            }
                        }
                        outtime++;
                        if (outtime > 300)
                        {
                            if (iostate == 0)
                                msg = "传感器" + global.systemParameter.InNums[38].ToString() + "没感应到";
                            if (iostate1 == 0)
                                msg = "传感器" + global.systemParameter.InNums[42].ToString() + "没感应到";
                            //System.Windows.MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                            global.logger.Info("定位-->当前步数:" + PLSTEP.ToString() + "-->信息：" + msg);
                            PLSTEP = 100;
                        }
                        break;
                    case -1:
                        if (PlatformIndexT == 1)
                        {
                            iostate = 0;
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[37], ref iostate);
                            if (iostate == 1 && !global.systemParameter.SinglePlatMode)
                            {
                                PLSTEP = 0;
                            }
                        }
                        if (PlatformIndexT == 2 || global.systemParameter.SinglePlatMode)
                        {
                            iostate1 = 0;
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[41], ref iostate1);
                            if (PlatformIndexT == 2 && !global.systemParameter.SinglePlatMode)
                                iostate = iostate1;
                            if (iostate == 1 && iostate1 == 1)
                            {
                                PLSTEP = 0;
                            }
                        }
                        outtime++;
                        if (outtime > 300)
                        {
                            if (iostate == 0)
                                msg = "传感器" + global.systemParameter.InNums[37].ToString() + "没感应到";
                            if (iostate1 == 0)
                                msg = "传感器" + global.systemParameter.InNums[41].ToString() + "没感应到";
                            //System.Windows.MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                            global.logger.Info("定位-->当前步数:" + PLSTEP.ToString() + "-->信息：" + msg);
                            PLSTEP = 100;
                        }
                        break;
                    case 0:
                        int dir = 1;
                        if (PlatformIndexT == 1)
                        {
                            nAxis = global.systemParameter.iAxisY1;
                            Pos = global.systemParameter.LeftCuttingPosition;
                            LeftPlatFindMark = true;
                            if (RightPlatFindMark)
                                break;
                        }
                        else if (PlatformIndexT == 2)
                        {
                            nAxis = global.systemParameter.iAxisY2;
                            Pos = global.systemParameter.RightCuttingPosition;
                            RightPlatFindMark = true;
                            if (LeftPlatFindMark)
                                break;
                        }
                        zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                        zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y2);
                        zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y2);
                        zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Y2);
                        zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y2);
                        zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y2);
                        zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y2);
                        //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                        //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                        //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                        zmcaux.ZAux_Direct_Single_MoveAbs(global.motion.Handle, nAxis, dir * (Pos));
                        PLSTEP = 1;
                        break;
                    case 1:

                        runstate = 0;
                        curpos = 0;
                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, nAxis, ref runstate);
                        zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                        //zmcaux.ZAux_Direct_GetVpSpeed(global.motion.Handle, nAxis, ref curspeed);
                        if (runstate != 0)
                        {
                            if (curpos > Pos - 0.1 && curpos < Pos + 0.1)
                            {
                                PLSTEP = 2;
                                //pLRun = false;
                                //EnabledUI(MainWindow.PlatformIndex, true);
                            }
                            else
                            {
                                msg = "Z轴没有移动到焦点位置！";
                                PLSTEP = 100;
                            }
                        }
                        break;
                    case 2:
                        if (PlatformIndexT == 1)
                        {
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY1, 1);        //轴类型 脉冲轴
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY1, global.systemParameter.Units_Y1);          //脉冲当量 一 脉冲为单位

                                int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY1 };
                                if (global.leftParameter.BaseMarkPoint1[MSINDEX].X == 0 && global.leftParameter.BaseMarkPoint1[MSINDEX].Y == 0)
                                {
                                    global.leftParameter.BaseMarkPoint1[MSINDEX].X = global.systemParameter.RsLimit_X / 4;
                                    global.leftParameter.BaseMarkPoint1[MSINDEX].Y = global.systemParameter.LeftCuttingPosition;
                                }
                                float[] poslist = { global.leftParameter.BaseMarkPoint1[MSINDEX].X, global.leftParameter.BaseMarkPoint1[MSINDEX].Y };
                                zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                //插补运动使用的是主轴参数，及BASE的第一个轴
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                            }
                            else
                            {
                                //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                msg = "控制器链接失败，请检测IP地址!";
                                PLSTEP = 100;
                                break;
                            }
                        }
                        else if (PlatformIndexT == 2)
                        {
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY2, 1);        //轴类型 脉冲轴
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY2, global.systemParameter.Units_Y2);          //脉冲当量 一 脉冲为单位

                                int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY2 };
                                if (global.rightParameter.BaseMarkPoint1[MSINDEX].X == 0 && global.rightParameter.BaseMarkPoint1[MSINDEX].Y == 0)
                                {
                                    global.rightParameter.BaseMarkPoint1[MSINDEX].X = global.systemParameter.RsLimit_X * 3 / 4;
                                    global.rightParameter.BaseMarkPoint1[MSINDEX].Y = global.systemParameter.RightCuttingPosition;
                                }
                                float[] poslist = { global.rightParameter.BaseMarkPoint1[MSINDEX].X, global.rightParameter.BaseMarkPoint1[MSINDEX].Y };
                                zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                //插补运动使用的是主轴参数，及BASE的第一个轴
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                            }
                            else
                            {
                                //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                msg = "控制器链接失败，请检测IP地址!";
                                PLSTEP = 100;
                                break;
                            }
                        }
                        PLSTEP = 3;
                        break;
                    case 3:
                        runstate = 0;

                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, global.systemParameter.iAxisX, ref runstate);
                        if (runstate != 0)
                        {
                            float[] curpos1 = new float[2];
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisX, ref curpos1[0]);
                            if (PlatformIndexT == 1)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY1, ref curpos1[1]);
                                if (curpos1[0] > global.leftParameter.BaseMarkPoint1[MSINDEX].X - 0.1 &&
                                    curpos1[0] < global.leftParameter.BaseMarkPoint1[MSINDEX].X + 0.1 &&
                                    curpos1[1] > global.leftParameter.BaseMarkPoint1[MSINDEX].Y - 0.1 &&
                                    curpos1[1] < global.leftParameter.BaseMarkPoint1[MSINDEX].Y + 0.1)
                                {
                                    //Dispatcher.Invoke(new Action(() =>
                                    //{
                                    //    MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 3);
                                    //}));
                                    //Thread.Sleep(30);
                                    PLSTEP = 4;
                                }
                                else
                                {
                                    //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                    msg = "MARK1没有到位XY1!";
                                    PLSTEP = 100;
                                    break;
                                }
                            }
                            else if (PlatformIndexT == 2)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY2, ref curpos1[1]);
                                if (curpos1[0] > global.rightParameter.BaseMarkPoint1[MSINDEX].X - 0.1 &&
                                    curpos1[0] < global.rightParameter.BaseMarkPoint1[MSINDEX].X + 0.1 &&
                                    curpos1[1] > global.rightParameter.BaseMarkPoint1[MSINDEX].Y - 0.1 &&
                                    curpos1[1] < global.rightParameter.BaseMarkPoint1[MSINDEX].Y + 0.1)
                                {
                                    //Dispatcher.Invoke(new Action(() =>
                                    //{
                                    //    MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 3);
                                    //}));
                                    //Thread.Sleep(30);
                                    PLSTEP = 4;
                                }
                                else
                                {
                                    //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                    msg = "MARK1没有到位XY2!";
                                    PLSTEP = 100;
                                    break;
                                }
                            }
                        }
                        break;
                    case 4:
                        MoveToCameraFocalDistance1(true,PlatformIndexT);
                        PLSTEP = 5;
                        break;
                    case 5:
                        nAxis = global.systemParameter.iAxisZ;
                        runstate = 0;
                        curpos = 0;
                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, nAxis, ref runstate);
                        zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                        //zmcaux.ZAux_Direct_GetVpSpeed(global.motion.Handle, nAxis, ref curspeed);
                        if (runstate != 0)
                        {
                            float dst = 0;
                            if (PlatformIndexT == 1)
                                dst = global.leftParameter.CameraFocalDistance;
                            else if (PlatformIndexT == 2)
                                dst = global.rightParameter.CameraFocalDistance;
                            if (curpos > dst - 0.1 && curpos < dst + 0.1)
                            {

                                if (PlatformIndexT == 1)
                                {
                                    PathIndex = global.leftParameter.CutAmountStart - 1;
                                    PLSTEP = 6;
                                    ShotNum = 0;
                                }
                                else if (PlatformIndexT == 2)
                                {
                                    PathIndex = global.rightParameter.CutAmountStart - 1;
                                    PLSTEP = 6;
                                    ShotNum = 0;
                                }
                            }
                            else
                            {
                                msg = "Z轴没有移动到焦点位置！";
                                PLSTEP = 100;
                            }
                        }
                        break;
                    case 6:
                        try
                        {
                            global.Shot = true;
                            Thread.Sleep(40);
                            HObject ho_Image;
                            HOperatorSet.GenEmptyObj(out ho_Image);
                            Bitmap bitmap;
                            //HOperatorSet.GrabImageAsync(out ho_Image, hv_AcqHandle1, -1);
                           global.cameraOne.GrabOneImage(out ho_Image, out bitmap);
                            if (ho_Image == null)
                            {
                                msg = "相机获取图像失败";
                                ShotNum++;
                                if(ShotNum > 5)
                                PLSTEP = 100;
                                break;
                            }
                            ThreadParam threadParam = new ThreadParam();
                            threadParam.ho_Image = ho_Image.Clone();
                            if (ho_Image != null)
                                ho_Image.Dispose();
                            if (bitmap != null)
                            {
                                bitmap.Dispose();
                            }
                            Shot = false;
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                threadParam.rectangleView.X = 0;
                                threadParam.rectangleView.Y = 0;
                                threadParam.rectangleView.Width = (float)canvas.Width;
                                threadParam.rectangleView.Height = (float)canvas.Height;
                                //threadParam.rectangle = global.rightParameter.BaseMarkRect2[0];
                                threadParam.ViewWidth = (float)canvas.Width;
                                threadParam.ViewHeight = (float)canvas.Height;
                                threadParam.CurMarkIndex = 1;
                            }));
                            //Thread.Sleep(150);
                            if (FindMark(threadParam))
                            {
                                float dstX = 0;
                                float dstY = 0;
                                if (PlatformIndexT == 1)
                                {
                                    dstX = Math.Abs(global.leftParameter.CurMarkPoint1.X - global.leftParameter.BaseMarkPoint1[MSINDEX].X);
                                    dstY = Math.Abs(global.leftParameter.CurMarkPoint1.Y - global.leftParameter.BaseMarkPoint1[MSINDEX].Y);
                                }
                                else if (PlatformIndexT == 2)
                                {
                                    dstX = Math.Abs(global.rightParameter.CurMarkPoint1.X - global.rightParameter.BaseMarkPoint1[MSINDEX].X);
                                    dstY = Math.Abs(global.rightParameter.CurMarkPoint1.Y - global.rightParameter.BaseMarkPoint1[MSINDEX].Y);
                                }
                                float dst = (float)Math.Sqrt(dstX * dstX + dstY * dstY);
                                if (dst <= global.systemParameter.MarkDeviationUpperLimit)
                                {
                                    PLSTEP = 7;
                                }
                                else
                                {
                                    msg = "Mark1点偏差值大于设定上限！";
                                    //OSTEP = STEP;
                                    PLSTEP = 100;
                                }
                                
                            }
                            else
                            {
                                msg = "Mark1点寻找失败！";
                                PLSTEP = 100;
                            }

                        }
                        catch { }
                        break;
                    case 7:
                        if (PlatformIndexT == 1)
                        {
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY1, 1);        //轴类型 脉冲轴
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY1, global.systemParameter.Units_Y1);          //脉冲当量 一 脉冲为单位
                                int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY1 };
                                if (global.leftParameter.BaseMarkPoint2[MSINDEX].X == 0 && global.leftParameter.BaseMarkPoint2[MSINDEX].Y == 0)
                                {
                                    global.leftParameter.BaseMarkPoint2[MSINDEX].X = global.systemParameter.RsLimit_X / 4;
                                    global.leftParameter.BaseMarkPoint2[MSINDEX].Y = global.systemParameter.LeftCuttingPosition;
                                }
                                float[] poslist = { global.leftParameter.BaseMarkPoint2[MSINDEX].X, global.leftParameter.BaseMarkPoint2[MSINDEX].Y };
                                zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                //插补运动使用的是主轴参数，及BASE的第一个轴
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                            }
                            else
                            {
                                //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                msg = "控制器链接失败，请检测IP地址!";
                                PLSTEP = 100;
                                break;
                            }
                        }
                        else if (PlatformIndexT == 2)
                        {
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY2, 1);        //轴类型 脉冲轴
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY2, global.systemParameter.Units_Y2);          //脉冲当量 一 脉冲为单位
                                int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY2 };
                                if (global.rightParameter.BaseMarkPoint2[MSINDEX].X == 0 && global.rightParameter.BaseMarkPoint2[MSINDEX].Y == 0)
                                {
                                    global.rightParameter.BaseMarkPoint2[MSINDEX].X = global.systemParameter.RsLimit_X * 3 / 4;
                                    global.rightParameter.BaseMarkPoint2[MSINDEX].Y = global.systemParameter.RightCuttingPosition;
                                }
                                float[] poslist = { global.rightParameter.BaseMarkPoint2[MSINDEX].X, global.rightParameter.BaseMarkPoint2[MSINDEX].Y };
                                zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                //插补运动使用的是主轴参数，及BASE的第一个轴
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                            }
                            else
                            {
                                //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                msg = "控制器链接失败，请检测IP地址!";
                                PLSTEP = 100;
                                break;
                            }
                        }
                        PLSTEP = 8;
                        break;
                    case 8:
                        runstate = 0;

                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, global.systemParameter.iAxisX, ref runstate);
                        if (runstate != 0)
                        {
                            float[] curpos1 = new float[2];
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisX, ref curpos1[0]);
                            if (PlatformIndexT == 1)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY1, ref curpos1[1]);
                                if (curpos1[0] > global.leftParameter.BaseMarkPoint2[MSINDEX].X - 0.1 &&
                                    curpos1[0] < global.leftParameter.BaseMarkPoint2[MSINDEX].X + 0.1 &&
                                    curpos1[1] > global.leftParameter.BaseMarkPoint2[MSINDEX].Y - 0.1 &&
                                    curpos1[1] < global.leftParameter.BaseMarkPoint2[MSINDEX].Y + 0.1)
                                {
                                    //Dispatcher.Invoke(new Action(() =>
                                    //{
                                    //    MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 7);
                                    //}));
                                    //Thread.Sleep(30);
                                    PLSTEP = 9;
                                    ShotNum = 0;
                                }
                                else
                                {
                                    //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                    msg = "MARK2没有到位XY1!";
                                    PLSTEP = 100;
                                    break;
                                }
                            }
                            else if (PlatformIndexT == 2)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY2, ref curpos1[1]);
                                if (curpos1[0] > global.rightParameter.BaseMarkPoint2[MSINDEX].X - 0.1 &&
                                    curpos1[0] < global.rightParameter.BaseMarkPoint2[MSINDEX].X + 0.1 &&
                                    curpos1[1] > global.rightParameter.BaseMarkPoint2[MSINDEX].Y - 0.1 &&
                                    curpos1[1] < global.rightParameter.BaseMarkPoint2[MSINDEX].Y + 0.1)
                                {
                                    //Dispatcher.Invoke(new Action(() =>
                                    //{
                                    //    MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 7);
                                    //}));
                                    //Thread.Sleep(30);
                                    PLSTEP = 9;
                                    ShotNum = 0;
                                }
                                else
                                {
                                    //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                    msg = "MARK2没有到位XY2!";
                                    PLSTEP = 100;
                                    break;
                                }
                            }
                        }
                        break;
                    case 9:
                        try
                        {
                            Shot = true;
                            Thread.Sleep(40);
                            HObject ho_Image;
                            HOperatorSet.GenEmptyObj(out ho_Image);
                            Bitmap bitmap;
                            //HOperatorSet.GrabImageAsync(out ho_Image, hv_AcqHandle1, -1);
                           global.cameraOne.GrabOneImage(out ho_Image, out bitmap);
                            if (ho_Image == null)
                            {
                                msg = "相机获取图像失败";
                                ShotNum++;
                                if(ShotNum > 5)
                                PLSTEP = 100;
                                break;
                            }
                            ThreadParam threadParam = new ThreadParam();
                            threadParam.ho_Image = ho_Image.Clone();
                            if (ho_Image != null)
                                ho_Image.Dispose();
                            if (bitmap != null)
                            {
                                bitmap.Dispose();
                            }
                            Shot = false;
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                threadParam.rectangleView.X = 0;
                                threadParam.rectangleView.Y = 0;
                                threadParam.rectangleView.Width = (float)canvas.Width;
                                threadParam.rectangleView.Height = (float)canvas.Height;
                                //threadParam.rectangle = global.rightParameter.BaseMarkRect2[0];
                                threadParam.ViewWidth = (float)canvas.Width;
                                threadParam.ViewHeight = (float)canvas.Height;
                                threadParam.CurMarkIndex = 2;
                            }));
                            //Thread.Sleep(150);
                            if (FindMark(threadParam))
                            {
                                float dstX = 0;
                                float dstY = 0;
                                if (PlatformIndexT == 1)
                                {
                                    dstX = Math.Abs(global.leftParameter.CurMarkPoint1.X - global.leftParameter.BaseMarkPoint1[MSINDEX].X);
                                    dstY = Math.Abs(global.leftParameter.CurMarkPoint1.Y - global.leftParameter.BaseMarkPoint1[MSINDEX].Y);
                                }
                                else if (PlatformIndexT == 2)
                                {
                                    dstX = Math.Abs(global.rightParameter.CurMarkPoint1.X - global.rightParameter.BaseMarkPoint1[MSINDEX].X);
                                    dstY = Math.Abs(global.rightParameter.CurMarkPoint1.Y - global.rightParameter.BaseMarkPoint1[MSINDEX].Y);
                                }
                                float dst = (float)Math.Sqrt(dstX * dstX + dstY * dstY);
                                if (dst <= global.systemParameter.MarkDeviationUpperLimit)
                                {
                                    PLSTEP = 200;
                                    MainWindow.pLRun = false;
                                    //if (!MSELECT)
                                    EnabledUI(MainWindow.PlatformIndex, true);
                                    INITCOMPLETE = true;
                                    if (PlatformIndexT == 1)
                                    {
                                        MainWindow.LeftPlatMove = false;
                                        MainWindow.LeftAxisMove = false;
                                        LeftPlatFindMark = false;
                                    }
                                    if (PlatformIndexT == 2 || global.systemParameter.SinglePlatMode)
                                    {
                                        MainWindow.RightPlatMove = false;
                                        MainWindow.RightAxisMove = false;
                                        RightPlatFindMark = false;
                                    }
                                }
                                else
                                {
                                    msg = "Mark2点偏差值大于设定上限！";
                                    //OSTEP = STEP;
                                    PLSTEP = 100;
                                }
        
                            }
                            else
                            {
                                msg = "Mark2点寻找失败！";
                                PLSTEP = 100;
                            }

                        }
                        catch { }
                        break;
                    case 50:
                        runstate = 0;
                        curpos = 0;
                        if (PlatformIndexT == 1)
                        {
                            nAxis = global.systemParameter.iAxisY1;
                            Pos = global.systemParameter.SafeLocationY1;
                        }
                        else if (PlatformIndexT == 2)
                        {
                            nAxis = global.systemParameter.iAxisY2;
                            Pos = global.systemParameter.SafeLocationY2;
                        }
                        //Pos = 0;
                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, nAxis, ref runstate);
                        zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                        //zmcaux.ZAux_Direct_GetVpSpeed(global.motion.Handle, nAxis, ref curspeed);
                        if (runstate != 0)
                        {
                            if (curpos > Pos - 0.1 && curpos < Pos + 0.1)
                            {
                                switch (SystemCofigXml.ModelType)
                                {
                                    case "ZM300N":
                                    case "ZM360AT":
                                        if (PlatformIndexT == 1)
                                        {
                                            //if (MainWindow.RightPlatformIndex == 0)
                                                zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[14], 0);
                                        }
                                        else if (PlatformIndexT == 2)
                                        {
                                            //if (MainWindow.LeftPlatformIndex == 0)
                                                zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[14], 0);
                                        }
                                        if (SystemCofigXml.CoverPlate)
                                            PLSTEP = 51;
                                        else
                                        {
                                            PLSTEP = 200;
                                            MainWindow.pLRun = false;
                                            if (PlatformIndexT == 1)
                                            {
                                                MainWindow.LeftPlatMove = false;
                                                MainWindow.LeftAxisMove = false;
                                                MainWindow.LeftPlatformIndex = 0;
                                            }
                                            if (PlatformIndexT == 2 || global.systemParameter.SinglePlatMode)
                                            {
                                                MainWindow.RightPlatMove = false;
                                                MainWindow.RightAxisMove = false;
                                                MainWindow.RightPlatformIndex = 0;
                                            }
                                        }
                                        break;
                                    default:
                                        PLSTEP = 200;
                                        MainWindow.pLRun = false;
                                        if (PlatformIndexT == 1)
                                        {
                                            MainWindow.LeftPlatMove = false;
                                            MainWindow.LeftAxisMove = false;
                                            MainWindow.LeftPlatformIndex = 0;
                                        }
                                        if (PlatformIndexT == 2 || global.systemParameter.SinglePlatMode)
                                        {
                                            MainWindow.RightPlatMove = false;
                                            MainWindow.RightAxisMove = false;
                                            MainWindow.RightPlatformIndex = 0;
                                        }
                                        break;
                                }
                            }
                            else
                            {
                                msg = "Y轴没有移动到原点位置！";
                                global.logger.Info("定位-->当前步数:" + PLSTEP.ToString() + "-->信息：Y轴没有移动到原点位置");
                                PLSTEP = 100;
                            }
                        }
                        break;
                    case 51:
                        try
                        {
                            if (PlatformIndexT == 1)
                            {
                                if (RightPlatFindMark)
                                    break;
                            }
                            else if (PlatformIndexT == 2)
                            {
                                if (LeftPlatFindMark)
                                    break;
                            }
                            nAxis = global.systemParameter.iAxisZ;
                            //int dir = -1;
                            float dst = 0;

                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Z);
                                zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Z);
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Z);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Z);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Z);
                                zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Z);
                                //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                zmcaux.ZAux_Direct_Single_MoveAbs(global.motion.Handle, nAxis, dst);
                            }
                            else
                            {
                                //System.Windows.MessageBox.Show("控制器链接失败", "提示", MessageBoxButton.OK, MessageBoxImage.Error);
                                msg = "控制器链接失败";
                                global.logger.Info("定位-->当前步数:" + PLSTEP.ToString() + "-->信息：控制器链接失败");
                                PLSTEP = 100;
                                break;
                            }
                        }
                        catch
                        {
                            //System.Windows.MessageBox.Show("控制器链接异常", "提示", MessageBoxButton.OK, MessageBoxImage.Error);
                            msg = "控制器链接异常";
                            global.logger.Info("定位-->当前步数:" + PLSTEP.ToString() + "-->信息：控制器链接异常");
                            PLSTEP = 100;
                            break;
                        }
                        PLSTEP = 52;
                        break;
                    case 52:
                        nAxis = global.systemParameter.iAxisZ;
                        runstate = 0;
                        curpos = 0;
                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, nAxis, ref runstate);
                        zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                        //zmcaux.ZAux_Direct_GetVpSpeed(global.motion.Handle, nAxis, ref curspeed);
                        if (runstate != 0)
                        {
                            float dst = 0;
                            if (curpos > dst - 0.1 &&
                                    curpos < dst + 0.1)
                            {
                                PLSTEP = 53;
                            }
                            else
                            {
                                //System.Windows.MessageBox.Show("Z轴没有到原点位置！", "提示", MessageBoxButton.OK, MessageBoxImage.Error);
                                msg = "Z轴没有到原点位置";
                                global.logger.Info("定位-->当前步数:" + PLSTEP.ToString() + "-->信息：Z轴没有到原点位置！");
                                PLSTEP = 100;
                            }
                        }
                        break;
                    case 53:
                        if (PlatformIndexT == 1)
                        {
                            iostate = 0;
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[37], ref iostate);
                            if (iostate == 1)
                            {
                                zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[20], 1);
                                zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[21], 0);
                            }
                        }
                        if (PlatformIndexT == 2 || global.systemParameter.SinglePlatMode)
                        {
                            iostate = 0;
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[41], ref iostate);
                            if (iostate == 1)
                            {
                                zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[24], 1);
                                zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[25], 0);
                            }
                        }
                        PLSTEP = 54;
                        outtime = 0;
                        break;
                    case 54:
                        if (PlatformIndexT == 1)
                        {
                            iostate = 0;
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[36], ref iostate);
                            if (iostate == 1 && !global.systemParameter.SinglePlatMode)
                            {
                                PLSTEP = 55;
                                outtime = 0;
                            }
                        }
                        if (PlatformIndexT == 2 || global.systemParameter.SinglePlatMode)
                        {
                            iostate1 = 0;
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[40], ref iostate1);
                            if (PlatformIndexT == 2 && !global.systemParameter.SinglePlatMode)
                                iostate = iostate1;
                            if (iostate == 1 && iostate1 == 1)
                            {
                                PLSTEP = 55;
                                outtime = 0;
                            }
                        }
                        outtime++;
                        if (outtime > 300)
                        {
                            if (iostate == 0)
                                msg = "传感器" + global.systemParameter.InNums[36].ToString() + "没感应到";
                            if (iostate1 == 0)
                                msg = "传感器" + global.systemParameter.InNums[40].ToString() + "没感应到";
                            //System.Windows.MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                            global.logger.Info("定位-->当前步数:" + PLSTEP.ToString() + "-->信息：" + msg);
                            PLSTEP = 100;
                        }
                        break;
                    case 55:
                        if (PlatformIndexT == 1)
                        {
                            iostate = 0;
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[30], ref iostate);
                            if (iostate == 1)
                            {
                                //HomeRun = false;
                                //System.Windows.MessageBox.Show("请不要触碰左光栅！", "提示", MessageBoxButton.OK, MessageBoxImage.Error);
                                msg = "请不要触碰左光栅";
                                global.logger.Info("定位-->当前步数:" + PLSTEP.ToString() + "-->信息：请不要触碰左光栅！");
                                PLSTEP = 100;
                                break;
                            }
                        }
                        if (PlatformIndexT == 2 || global.systemParameter.SinglePlatMode)
                        {
                            iostate = 0;
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[31], ref iostate);
                            if (iostate == 1)
                            {
                                //HomeRun = false;
                                //System.Windows.MessageBox.Show("请不要触碰右光栅！", "提示", MessageBoxButton.OK, MessageBoxImage.Error);
                                msg = "请不要触碰右光栅";
                                global.logger.Info("定位-->当前步数:" + PLSTEP.ToString() + "-->信息：请不要触碰右光栅！");
                                PLSTEP = 100;
                                break;
                            }
                        }
                        PLSTEP = 56;
                        break;
                    case 56:
                        if (PlatformIndexT == 1)
                        {
                            iostate = 0;
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[39], ref iostate);
                            if (iostate != 1)
                            {
                                zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[23], 1);
                                zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[22], 0);
                            }
                        }
                        if (PlatformIndexT == 2 || global.systemParameter.SinglePlatMode)
                        {
                            iostate = 0;
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[43], ref iostate);
                            if (iostate != 1)
                            {
                                zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[27], 1);
                                zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[26], 0);
                            }
                        }
                        PLSTEP = 57;
                        outtime = 0;
                        //LeftStatus = false;
                        //RightStatus = false;
                        break;
                    case 57:
                        if (PlatformIndexT == 1)
                        {
                            iostate = 0;
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[30], ref iostate);
                            if (iostate == 1)
                            {
                                iostate = 0;
                                zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[39], ref iostate);
                                if (iostate != 1)
                                {
                                    zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[22], 0);
                                    zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[23], 0);
                                    //System.Windows.MessageBox.Show("请不要触碰左光栅！", "提示", MessageBoxButton.OK, MessageBoxImage.Error);
                                    msg = "请不要触碰左光栅";
                                    global.logger.Info("复归-->当前步数:" + PLSTEP.ToString() + "-->信息：请不要触碰左光栅！");
                                    PLSTEP = 100;
                                    break;

                                }
                            }
                            iostate = 0;
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[39], ref iostate);
                            if (iostate == 1 && !global.systemParameter.SinglePlatMode)
                            {
                                PLSTEP = 200;
                                MainWindow.pLRun = false;
                                MainWindow.LeftPlatMove = false;
                                MainWindow.LeftAxisMove = false;
                                MainWindow.LeftPlatformIndex = 0;
                            }
                        }
                        if (PlatformIndexT == 2 || global.systemParameter.SinglePlatMode)
                        {
                            iostate1 = 0;

                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[31], ref iostate1);
                            if (iostate1 == 1)
                            {
                                iostate1 = 0;
                                zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[43], ref iostate1);
                                if (iostate1 != 1)
                                {
                                    zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[26], 0);
                                    zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[27], 0);
                                    //System.Windows.MessageBox.Show("请不要触碰右光栅！", "提示", MessageBoxButton.OK, MessageBoxImage.Error);
                                    msg = "请不要触碰右光栅";
                                    global.logger.Info("复归-->当前步数:" + PLSTEP.ToString() + "-->信息：请不要触碰右光栅！");
                                    PLSTEP = 100;
                                    break;
                                }
                            }
                            iostate1 = 0;
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, global.systemParameter.InNums[43], ref iostate1);
                            if (PlatformIndexT == 2 && !global.systemParameter.SinglePlatMode)
                                iostate = iostate1;
                            if (iostate == 1 && iostate1 == 1)
                            {
                                PLSTEP = 200;
                                MainWindow.pLRun = false;
                                if (PlatformIndexT == 2 && !global.systemParameter.SinglePlatMode)
                                {
                                    MainWindow.RightPlatMove = false;
                                    MainWindow.RightAxisMove = false;
                                    MainWindow.RightPlatformIndex = 0;
                                }
                                else
                                {
                                    MainWindow.LeftPlatMove = false;
                                    MainWindow.RightPlatMove = false;
                                    MainWindow.LeftAxisMove = false;
                                    MainWindow.RightAxisMove = false;
                                    MainWindow.LeftPlatformIndex = 0;
                                    MainWindow.RightPlatformIndex = 0;
                                }
                            }
                        }
                        outtime++;
                        if (outtime > 300)
                        {
                            if (iostate == 0)
                                msg = "传感器" + global.systemParameter.InNums[39].ToString() + "没感应到";
                            if (iostate1 == 0)
                                msg = "传感器" + global.systemParameter.InNums[43].ToString() + "没感应到";
                            //System.Windows.MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                            global.logger.Info("复归-->当前步数:" + PLSTEP.ToString() + "-->信息：" + msg);
                            PLSTEP = 100;
                            MainWindow.PlatformIndex = 0;
                        }
                        break;
                    case 100:
                        PLSTEP = 200;
                        MainWindow.pLRun = false;
                        MainWindow.LeftPlatMove = false;
                        MainWindow.RightPlatMove = false;
                        MainWindow.LeftAxisMove = false;
                        MainWindow.RightAxisMove = false;
                        MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                        break;
                }
                Thread.Sleep(10);
            }
        }

        private void Dptimer_Tick(object sender, EventArgs e)
        {
            try
            {

                if (global.motion.Handle != (IntPtr)0)
                {
                    uint iostate = 0;
                    int nAxis = 1;
                    zmcaux.ZAux_Direct_GetIn(global.motion.Handle, 9, ref iostate);
                    if (iostate == 1)
                    {
                        int ct = 0;
                        while (true)
                        {
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, 9, ref iostate);
                            if (iostate != 1)
                                break;
                            ct++;
                            if (ct > 2000)
                                break;
                            Thread.Sleep(2);
                        }
                        if (MainWindow.LeftPlatformIndex == 0)
                        {
                            MainWindow.PlatformIndex = 1;
                            MainWindow.LeftPlatformIndex = 1;
                            int runstate = 0;
                            nAxis = 1;
                            EnabledUI(MainWindow.PlatformIndex, true);
                            zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, nAxis, ref runstate);
                            if (runstate != 0)
                            {
                                try
                                {
                                    float curpos = 0;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                                    if (curpos < 20)
                                    {
                                        int dir = 1;
                                        if (global.motion.Handle != (IntPtr)0)
                                        {
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y1);
                                            zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y1);
                                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Y1);
                                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y1);
                                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y1);
                                            zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y1);
                                            //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                            //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                            //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                            zmcaux.ZAux_Direct_Single_MoveAbs(global.motion.Handle, nAxis, dir * (250));
                                        }
                                        else
                                        {
                                            MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                                        }
                                    }
                                }
                                catch
                                {
                                    MessageBox.Show(Lang.T("Y1轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                                }
                            }
                        }
                        else
                        {
                            if (MainWindow.PlatformIndex == 1)
                            {
                                MainWindow.PlatformIndex = 0;
                                EnabledUI(MainWindow.PlatformIndex, false);
                            }
                            MainWindow.LeftPlatformIndex = 0;
                            int runstate = 0;
                            nAxis = 1;

                            zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, nAxis, ref runstate);
                            if (runstate != 0)
                            {
                                try
                                {
                                    float curpos = 0;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                                    if (curpos >= 20)
                                    {
                                        int dir = 1;
                                        if (global.motion.Handle != (IntPtr)0)
                                        {
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y1);
                                            zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y1);
                                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Y1);
                                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y1);
                                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y1);
                                            zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y1);
                                            //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                            //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                            //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                            zmcaux.ZAux_Direct_Single_MoveAbs(global.motion.Handle, nAxis, dir * (0));
                                        }
                                        else
                                        {
                                            MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                                        }
                                    }
                                }
                                catch
                                {
                                    MessageBox.Show(Lang.T("Y1轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                                }
                            }
                        }
                    }
                    zmcaux.ZAux_Direct_GetIn(global.motion.Handle, 10, ref iostate);
                    if (iostate == 1)
                    {
                        int ct = 0;
                        while (true)
                        {
                            zmcaux.ZAux_Direct_GetIn(global.motion.Handle, 10, ref iostate);
                            if (iostate != 1)
                                break;
                            ct++;
                            if (ct > 1000)
                                break;
                            Thread.Sleep(2);
                        }
                        if (MainWindow.RightPlatformIndex == 0)
                        {
                            MainWindow.RightPlatformIndex = 1;
                            MainWindow.PlatformIndex = 2;
                            int runstate = 0;
                            nAxis = 3;
                            EnabledUI(MainWindow.PlatformIndex, true);
                            zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, nAxis, ref runstate);
                            if (runstate != 0)
                            {
                                try
                                {
                                    float curpos = 0;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                                    if (curpos < 20)
                                    {
                                        int dir = 1;
                                        if (global.motion.Handle != (IntPtr)0)
                                        {
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y2);
                                            zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y2);
                                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Y2);
                                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y2);
                                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y2);
                                            zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y2);
                                            //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                            //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                            //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                            zmcaux.ZAux_Direct_Single_MoveAbs(global.motion.Handle, nAxis, dir * (250));
                                        }
                                        else
                                        {
                                            MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                                        }
                                    }
                                }
                                catch
                                {
                                    MessageBox.Show(Lang.T("Y2轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                                }
                            }
                        }
                        else
                        {
                            if (MainWindow.PlatformIndex == 2)
                            {
                                MainWindow.PlatformIndex = 0;
                                EnabledUI(MainWindow.PlatformIndex, false);
                            }
                            MainWindow.RightPlatformIndex = 0;
                            int runstate = 0;
                            nAxis = 3;

                            zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, nAxis, ref runstate);
                            if (runstate != 0)
                            {
                                try
                                {
                                    float curpos = 0;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                                    if (curpos >= 20)
                                    {
                                        int dir = 1;
                                        if (global.motion.Handle != (IntPtr)0)
                                        {
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y2);
                                            zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y2);
                                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Y2);
                                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y2);
                                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y2);
                                            zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y2);
                                            //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                            //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                            //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                            zmcaux.ZAux_Direct_Single_MoveAbs(global.motion.Handle, nAxis, dir * (0));
                                        }
                                        else
                                        {
                                            MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                                        }
                                    }
                                }
                                catch
                                {
                                    MessageBox.Show(Lang.T("Y2轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                                }
                            }
                        }
                    }
                }
            }
            catch
            { }
        }

        private void EnabledUI(int PlatformIndex, bool Enable)
        {
            try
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
                        BinaryFormatterClass.filename = global.systemParameter.LeftProjPath + global.systemParameter.LeftProjName + "\\" + global.systemParameter.LeftProjName + ".pro";
                        global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;
                        lrParamOrg = BinaryFormatterClass.Deserialize() as LRParam;
                        global.leftParameter.KeySt = -1;
                        lrParamOrg.KeySt = -1;
                        if (CurPoint1.X != 0 && CurPoint1.Y != 0)
                        global.leftParameter.CurMarkPoint1 = CurPoint1;
                        if (CurPoint2.X != 0 && CurPoint2.Y != 0)
                            global.leftParameter.CurMarkPoint2 = CurPoint2;
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Tb_StopTime.Text = global.leftParameter.SimulatedStopTime.ToString();
                            Rb_Speed1.IsChecked = global.leftParameter.SimulatedSpeed1;
                            Rb_Speed2.IsChecked = global.leftParameter.SimulatedSpeed2;
                            Rb_Speed3.IsChecked = global.leftParameter.SimulatedSpeed3;
                            if(global.leftParameter.SimulatedSpeed1)
                            {
                                global.leftParameter.SimulatedSpeed = 2;
                            }
                            else if(global.leftParameter.SimulatedSpeed2)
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
                            //Cb_PlungeCutCheck.IsChecked = global.leftParameter.PlungeCutCheck;
                            //Cb_BackCutCheck.IsChecked = global.leftParameter.BackCutCheck;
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
                            RefreshDataGridFun();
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
                        global.rightParameter = BinaryFormatterClass.Deserialize() as LRParam;
                        lrParamOrg = BinaryFormatterClass.Deserialize() as LRParam;
                        global.rightParameter.KeySt = -1;
                        lrParamOrg.KeySt = -1;
                        if (CurPoint1.X != 0 && CurPoint1.Y != 0)
                            global.rightParameter.CurMarkPoint1 = CurPoint1;
                        if (CurPoint2.X != 0 && CurPoint2.Y != 0)
                            global.rightParameter.CurMarkPoint2 = CurPoint2;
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
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            RefreshDataGridFun();
                            //Cb_PlungeCutCheck.IsChecked = global.rightParameter.PlungeCutCheck;
                            //Cb_BackCutCheck.IsChecked = global.rightParameter.BackCutCheck;
                            //if (status6 == 2)
                            //    Btn_Program6_Click(null, null);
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
                            RefreshDataGridFun();
                        }));
                    }

                }
                else if (!Enable)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        Btn_CameraFocalDistance.IsEnabled = Enable;
                        Slider_Saturation.IsEnabled = Enable;
                        Slider_ContrastRotio.IsEnabled = Enable;
                        Slider_ExposureTime.IsEnabled = Enable;
                        Tb_ExposureTime.IsEnabled = Enable;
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

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //bool[] Enable = new bool[12] { true, true, true, true, true, true, true, true, true, true, true, true };
            //MainWindow.mainWindow.MainControlEnable(Enable);
            if (MainWindow.RESET)
            {
                bool[] Enable = new bool[15] { true, global.curUserAccount.Right1, global.curUserAccount.Right2, global.curUserAccount.Right3, global.curUserAccount.Right4, global.curUserAccount.Right5, global.curUserAccount.Right6, global.curUserAccount.Right7, true, true, true, true, global.curUserAccount.Right8, global.curUserAccount.Right10, global.curUserAccount.Right11 };
                MainWindow.mainWindow.MainControlEnable(Enable);
                MainWindow.mainWindow.MainControlEnable37(true);
            }
            else
            {
                bool[] Enable = new bool[15] { true, false, false, false, false, false, false, true, true, false, false, false, false, false, false };
                MainWindow.mainWindow.MainControlEnable(Enable);
                MainWindow.mainWindow.MainControlEnable37(true);
            }
            if (MainWindow.PlatformIndex == 0)
            {
                STOP = true;
                pTRun = false;
                //pLRun = false;
                STEP = 200;
                sRun = false;
                USTEP = 200;
                uRun = false;
                MSINDEX = 0;
                INITCOMPLETE = false;
                if (global.motion.Handle != (IntPtr)0)
                {
                    zmcaux.ZAux_Direct_Rapidstop(global.motion.Handle, 2);
                }
                this.Close();
                return;
            }

            //if (MessageBox.Show(Lang.T("是否保存程序"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
            {
                STOP = true;
                pTRun = false;
                //pLRun = false;
                STEP = 200;
                sRun = false;
                USTEP = 200;
                uRun = false;
                MSINDEX = 0;
                INITCOMPLETE = false;
                if (global.motion.Handle != (IntPtr)0)
                {
                    zmcaux.ZAux_Direct_Rapidstop(global.motion.Handle, 2);
                }
               global.cameraOne.UserSetSave();
                global.leftParameter.BtSt = -1;
                global.leftParameter.KeySt = -1;
                global.leftParameter.BaseMarkPoint1St = false;
                global.leftParameter.BaseMarkPoint2St = false;
                global.rightParameter.BtSt = -1;
                global.rightParameter.KeySt = -1;
                global.rightParameter.BaseMarkPoint1St = false;
                global.rightParameter.BaseMarkPoint2St = false;
                if (MainWindow.PlatformIndex == 1)
                {
                    try
                    {
                        global.leftParameter.SimulatedStopTime = Convert.ToSingle(Tb_StopTime.Text);
                        global.leftParameter.SimulatedSpeed1 = Rb_Speed1.IsChecked.Value;
                        global.leftParameter.SimulatedSpeed2 = Rb_Speed2.IsChecked.Value;
                        global.leftParameter.SimulatedSpeed3 = Rb_Speed3.IsChecked.Value;
                        lrParamOrg.CurMarkPoint1.X = global.leftParameter.CurMarkPoint1.X;
                        lrParamOrg.CurMarkPoint1.Y = global.leftParameter.CurMarkPoint1.Y;
                        lrParamOrg.CurMarkPoint2.X = global.leftParameter.CurMarkPoint2.X;
                        lrParamOrg.CurMarkPoint2.Y = global.leftParameter.CurMarkPoint2.Y;
                        if (global.leftParameter.Workpiece > 1)
                        {
                            ds[Cb_MarkGroupSelect.SelectedIndex] = global.leftParameter.dt.Copy();
                            ResetDataTable(1);
                        }
                        if (!CompareObj(lrParamOrg, global.leftParameter) || orgExposureTime !=global.cameraOne.ExposureTime || orgSaturation !=global.cameraOne.Saturation || orgGamma !=global.cameraOne.Gamma)
                        {
                            if (MessageBox.Show(Lang.T("是否保存程序"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
                            {
                                try
                                {
                                   global.cameraOne.UserSetSave();
                                }
                                catch { }
                                if (!Directory.Exists(global.systemParameter.LeftProjPath + global.systemParameter.LeftProjName))
                                {
                                    Directory.CreateDirectory(global.systemParameter.LeftProjPath + global.systemParameter.LeftProjName);
                                }
                                Common.Common.SaveProductData(true);
                            }
                            else
                            {
                                BinaryFormatterClass.filename = global.systemParameter.LeftProjPath + global.systemParameter.LeftProjName + "\\" + global.systemParameter.LeftProjName + ".pro";
                                global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;
                            }
                        }
                    }
                    catch
                    { }
                }
                else if (MainWindow.PlatformIndex == 2)
                {
                    try
                    {
                        global.rightParameter.SimulatedStopTime = Convert.ToSingle(Tb_StopTime.Text);
                        global.rightParameter.SimulatedSpeed1 = Rb_Speed1.IsChecked.Value;
                        global.rightParameter.SimulatedSpeed2 = Rb_Speed2.IsChecked.Value;
                        global.rightParameter.SimulatedSpeed3 = Rb_Speed3.IsChecked.Value;
                        lrParamOrg.CurMarkPoint1.X = global.rightParameter.CurMarkPoint1.X;
                        lrParamOrg.CurMarkPoint1.Y = global.rightParameter.CurMarkPoint1.Y;
                        lrParamOrg.CurMarkPoint2.X = global.rightParameter.CurMarkPoint2.X;
                        lrParamOrg.CurMarkPoint2.Y = global.rightParameter.CurMarkPoint2.Y;
                        if (global.rightParameter.Workpiece > 1)
                        {
                            ds[Cb_MarkGroupSelect.SelectedIndex] = global.rightParameter.dt.Copy();
                            ResetDataTable(2);
                        }
                        if (!CompareObj(lrParamOrg, global.rightParameter) || orgExposureTime !=global.cameraOne.ExposureTime || orgSaturation !=global.cameraOne.Saturation || orgGamma !=global.cameraOne.Gamma)
                        {
                            if (MessageBox.Show(Lang.T("是否保存程序"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
                            {
                                try
                                {
                                   global.cameraOne.UserSetSave();
                                }
                                catch { }
                                if (!Directory.Exists(global.systemParameter.RightProjPath + global.systemParameter.RightProjName))
                                {
                                    Directory.CreateDirectory(global.systemParameter.RightProjPath + global.systemParameter.RightProjName);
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
                    catch (Exception ex)
                    { }
                }
                MainWindow.mainWindow.RefreshDataGridFun();
                this.Close();
                //MainWindow.simulatedWindow = null;
            }
            //else
            //{
            //    STOP = true;
            //    pTRun = false;
            //    STEP = 200;
            //    sRun = false;
            //    if (global.motion.Handle != (IntPtr)0)
            //    {
            //        zmcaux.ZAux_Direct_Rapidstop(global.motion.Handle, 2);
            //    }
            //    this.Close();
            //}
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

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {

                CViewW.Width = new GridLength((this.Height - 2) * 1.25, GridUnitType.Pixel);
                EnabledUI(MainWindow.PlatformIndex, false);
                ////EnabledUI(MainWindow.PlatformIndex, true);
                if(MainWindow.PlatformIndex != 0)
                {
                    //PLSTEP = 2;
                    MSELECT = false;
                    //Thread platformRunTread = new Thread(PlatformRunTreadFun);
                    //platformRunTread.IsBackground = true;
                    //platformRunTread.Start();
                    PlatThreadParam platThreadParam = new PlatThreadParam();
                    platThreadParam.PLSTEP = 2;
                    platThreadParam.PlatformIndexT = MainWindow.PlatformIndex;
                    Thread platformRunTread = new Thread(new ParameterizedThreadStart(PlatformRunTreadFun));
                    platformRunTread.IsBackground = true;
                    platformRunTread.Start(platThreadParam);
                }
                //StreamResourceInfo sri = Application.GetResourceStream(new Uri("/Cur/MyCursor1.cur", UriKind.Relative));
                //canvas.Cursor = new Cursor(sri.Stream);
                canvas.Width = (this.Height - 2) * 1.25;
                canvas.Height = (this.Height - 2);
                canvasWidth = canvas.Width;
                canvasHeight = canvas.Height;
                //global.MouseWidth = global.systemParameter.CutterDiameter * canvas.Width / MainWindow.CameraView_ActualWidth;
                //global.MouseHeight = global.systemParameter.CutterDiameter * canvas.Height / MainWindow.CameraView_ActualHeight;
                global.MouseWidth = global.systemParameter.CutterDiameter * canvas.Width / (global.systemParameter.ResolutionX * global.CameraView_Width);
                global.MouseHeight = global.systemParameter.CutterDiameter * canvas.Height / (global.systemParameter.ResolutionY * global.CameraView_Height);
                Bitmap bitmap = new Bitmap((int)global.MouseWidth, (int)global.MouseHeight, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                SetCursor(bitmap);
                img.Width = canvas.Width;
                img.Height = canvas.Height;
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
                Canvas.SetZIndex(Bt_TopAdd, 7);
                Canvas.SetZIndex(Bt_TopReduce, 8);
                Canvas.SetZIndex(Bt_ButtonAdd, 9);
                Canvas.SetZIndex(Bt_ButtonReduce, 10);
                Canvas.SetZIndex(Bt_LeftAdd, 11);
                Canvas.SetZIndex(Bt_LeftReduce, 12);
                Canvas.SetZIndex(Bt_RightAdd, 13);
                Canvas.SetZIndex(Bt_RightReduce, 14);
                Canvas.SetZIndex(curRect, 15);

                rect2.Width = global.MouseWidth;
                rect2.Height = global.MouseHeight;
                ellipse.Width = global.MouseWidth;
                ellipse.Height = global.MouseHeight;
                Canvas.SetLeft(rect2, canvas.Width / 2 - rect2.Width / 2);
                Canvas.SetTop(rect2, canvas.Height / 2 - rect2.Height / 2);
                Canvas.SetLeft(ellipse, canvas.Width / 2 - ellipse.Width / 2);
                Canvas.SetTop(ellipse, canvas.Height / 2 - ellipse.Height / 2);

                canvas.Children.Add(lineV);
                canvas.Children.Add(lineH);
                canvas.Children.Add(lineD);
                canvas.Children.Add(lineV1);
                canvas.Children.Add(lineV2);
                canvas.Children.Add(lineH1);
                canvas.Children.Add(lineH2);
                lineD.Visibility = Visibility.Hidden;
                Slider_ExposureTime.Value =global.cameraOne.ExposureTime;
               global.cameraOne.SaturationEnable = true;
                Slider_Saturation.Value =global.cameraOne.Saturation;
                //global.cameraOne.ContrastRotioEnable = true;
                //Slider_ContrastRotio.Value =global.cameraOne.ContrastRotio;
               global.cameraOne.GammaEnable = true;
                Slider_ContrastRotio.Value =global.cameraOne.Gamma * 100.0f;
                orgExposureTime =global.cameraOne.ExposureTime;
                orgSaturation =global.cameraOne.Saturation;
                orgGamma =global.cameraOne.Gamma;
            }
            catch
            { }
        }

        public void SetCursor(Bitmap cursor)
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

        public void Camera1ThreadFun()
        {
            while (!STOP)
            {


                //Image Acquisition 01: Do something
                try
                {
                    if (Shot)
                        continue;
                    HObject ho_Image;
                    HOperatorSet.GenEmptyObj(out ho_Image);
                    Bitmap bitmap;
                    ////HOperatorSet.GrabImageAsync(out ho_Image, hv_AcqHandle1, -1);
                   global.cameraOne.GrabOneImage(out ho_Image, out bitmap);

                    //bitmap.Save("F:\\testm.bmp");
                    //HOperatorSet.WriteImage(ho_Image, "bmp", 0, "D:\\testmh.bmp");
   
                    if (ho_Image != null)
                        ho_Image.Dispose();

                    if (bitmap != null)
                    {
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            img.Source = ToBitmapSource(bitmap);

                        }));

                    }
                    //bitmap.Dispose();
                    Thread.Sleep(40);
                }
                catch (Exception ex) { }
            }

        }

        [System.Runtime.InteropServices.DllImport("gdi32.dll")]
        public static extern bool DeleteObject(IntPtr hObject);

        public BitmapSource ToBitmapSource(System.Drawing.Bitmap source)
        {
            BitmapSource bitSrc = null;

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

            return bitSrc;
        }

        System.Windows.Point targetPoint;
        System.Windows.Point startPoint;
        //选中控件
        UIElement targetElement;
        System.Windows.Shapes.Rectangle rectangle = null;
        int TEP = -1;
        int sdirX = 1;
        int sdirY = 1;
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

        private void UIElement_Click(object sender, MouseButtonEventArgs e)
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
                        LimitMouse((int)this.Left + (int)pointcanvas.X, (int)this.Top + (int)pointcanvas.Y, (int)this.Left + (int)pointcanvas.X + (int)canvas.Width, (int)this.Top + (int)pointcanvas.Y + (int)canvas.Height);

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
                                if (MainWindow.PlatformIndex == 1)
                                {
                                    MouseDownXY(global.systemParameter.iAxisY1, speedX, speedY);
                                }
                                else if (MainWindow.PlatformIndex == 2)
                                {
                                    MouseDownXY(global.systemParameter.iAxisY2, speedX, speedY);
                                }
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
                                if (MainWindow.PlatformIndex == 1)
                                {
                                    MouseDownXY(global.systemParameter.iAxisY1, speedX, speedY);
                                }
                                else if (MainWindow.PlatformIndex == 2)
                                {
                                    MouseDownXY(global.systemParameter.iAxisY2, speedX, speedY);
                                }
                            }
                        }
                    }
                }
                else
                {
                    System.Windows.Point pointcanvas = canvas.TranslatePoint(new System.Windows.Point(), this);
                    LimitMouse((int)this.Left + (int)pointcanvas.X, (int)this.Top + (int)pointcanvas.Y, (int)this.Left + (int)pointcanvas.X + (int)canvas.Width, (int)this.Top + (int)pointcanvas.Y + (int)canvas.Height);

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
                            if (MainWindow.PlatformIndex == 1)
                            {
                                MouseDownXY(global.systemParameter.iAxisY1, speedX, speedY);
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                MouseDownXY(global.systemParameter.iAxisY2, speedX, speedY);
                            }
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
                            if (MainWindow.PlatformIndex == 1)
                            {
                                MouseDownXY(global.systemParameter.iAxisY1, speedX, speedY);
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                MouseDownXY(global.systemParameter.iAxisY2, speedX, speedY);
                            }
                        }
                    }
                }
            }
        }

        private void UIElement_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            System.Windows.Point MousePos = e.GetPosition(canvas);
            PointF pointF = new PointF();
            pointF.X = ((float)MousePos.X * global.CameraView_Width) / (float)canvas.Width;
            pointF.Y = ((float)MousePos.Y * global.CameraView_Height) / (float)canvas.Height;
            float dstX = pointF.X - global.CameraView_Width / 2f;
            float dstY = pointF.Y - global.CameraView_Height / 2f;
            //float dstActX = dstX * MainWindow.CameraView_ActualWidth / (float)global.CameraView_Width;
            //float dstActY = dstY * MainWindow.CameraView_ActualHeight / (float)global.CameraView_Height;
            float dstActX = dstX * global.systemParameter.ResolutionX;
            float dstActY = dstY * global.systemParameter.ResolutionY;
            if (MainWindow.PlatformIndex == 1)
            {
                if (global.motion.Handle != (IntPtr)0)
                {
                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY1, 1);        //轴类型 脉冲轴
                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY1, global.systemParameter.Units_Y1);          //脉冲当量 一 脉冲为单位
                    int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY1 };
                    float[] poslist = { -dstActX, dstActY };
                    zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                    //插补运动使用的是主轴参数，及BASE的第一个轴
                    zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], 30);
                    zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], 500);
                    zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], 500);
                    zmcaux.ZAux_Direct_Move(global.motion.Handle, 2, axislist, poslist);
                }
                else
                {
                    MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                }
            }
            else if (MainWindow.PlatformIndex == 2)
            {
                if (global.motion.Handle != (IntPtr)0)
                {
                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY2, 1);        //轴类型 脉冲轴
                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY2, global.systemParameter.Units_Y2);          //脉冲当量 一 脉冲为单位
                    int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY2 };
                    float[] poslist = { -dstActX, dstActY };
                    zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                    //插补运动使用的是主轴参数，及BASE的第一个轴
                    zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], 30);
                    zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], 500);
                    zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], 500);
                    zmcaux.ZAux_Direct_Move(global.motion.Handle, 2, axislist, poslist);
                }
                else
                {
                    MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                }
            }
        }

        private void MouseDownXY(int nAxis, float speedX, float speedY)
        {
            try
            {
                if (global.motion.Handle != (IntPtr)0)
                {
                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y2);
                    zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y2);
                    zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, speedY);
                    zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y2);
                    zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y2);
                    zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y2);

                    zmcaux.ZAux_Direct_Single_Vmove(global.motion.Handle, nAxis, sdirY);
                    nAxis = global.systemParameter.iAxisX;
                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_X);
                    zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_X);
                    zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, speedX);
                    zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_X);
                    zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_X);
                    zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_X);

                    zmcaux.ZAux_Direct_Single_Vmove(global.motion.Handle, nAxis, sdirX);
                }
                else
                {
                    MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch
            {
                MessageBox.Show(Lang.T("X或Y轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void canvas_MouseMove(object sender, MouseEventArgs e)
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
                    //TEP = 5;
                    //var pCurCanvas = e.GetPosition(canvas);
                    //if (pCurCanvas.X < 30 || pCurCanvas.X > canvas.Width - 30 || pCurCanvas.Y < 30 || pCurCanvas.Y > canvas.Height - 30)
                    //{
                    //    canvas_MouseLeave(sender, e);
                    //    break;
                    //}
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
                                dirX = -1;
                            }
                            else
                            {
                                dirX = 1;
                            }
                            if (MainWindow.PlatformIndex == 1)
                            {
                                MouseMoveXY(global.systemParameter.iAxisY1, speedX, speedY, dirX, dirY);
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                MouseMoveXY(global.systemParameter.iAxisY2, speedX, speedY, dirX, dirY);
                            }
                        }
                        else if (sina > 0)
                        {
                            speedX = Math.Abs(30 * (float)cosa) * (float)dst / (float)dstMax;
                            speedY = Math.Abs(30 * (float)sina) * (float)dst / (float)dstMax;
                            dirY = 1;
                            if (cosa >= 0)
                            {
                                dirX = -1;
                            }
                            else
                            {
                                dirX = 1;
                            }
                            if (MainWindow.PlatformIndex == 1)
                            {
                                MouseMoveXY(global.systemParameter.iAxisY1, speedX, speedY, dirX, dirY);
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                MouseMoveXY(global.systemParameter.iAxisY2, speedX, speedY, dirX, dirY);
                            }
                        }
                    }
                    break;
            }
        }

        private void MouseMoveXY(int nAxis, float speedX, float speedY, int dirX, int dirY)
        {
            try
            {
                if (global.motion.Handle != (IntPtr)0)
                {
                    zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, speedY);
                    if (dirY != sdirY)
                    {
                        sdirY = dirY;
                        //zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);
                        zmcaux.ZAux_Direct_Single_Vmove(global.motion.Handle, nAxis, sdirY);
                    }
                    nAxis = global.systemParameter.iAxisX;
                    zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, speedX);
                    if (dirX != sdirX)
                    {
                        sdirX = dirX;
                        //zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);
                        zmcaux.ZAux_Direct_Single_Vmove(global.motion.Handle, nAxis, sdirX);
                    }
                }
                else
                {
                    MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch
            {
                MessageBox.Show(Lang.T("X或Y轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void canvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (TEP != -1)
            {
                TEP = -1;
                int nAxis = global.systemParameter.iAxisX;
                if (global.motion.Handle != (IntPtr)0)
                {
                    zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);

                    nAxis = global.systemParameter.iAxisY1;
                    zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);
                    nAxis = global.systemParameter.iAxisY2;
                    zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);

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

        private void canvas_MouseLeave(object sender, MouseEventArgs e)
        {
            if (TEP != -1)
            {
                TEP = -1;
                int nAxis = global.systemParameter.iAxisX;
                if (global.motion.Handle != (IntPtr)0)
                {
                    zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);

                    nAxis = global.systemParameter.iAxisY1;
                    zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);
                    nAxis = global.systemParameter.iAxisY2;
                    zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);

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
            Bt_Camera.Focusable = false;
            var solidColorBrush = Bt_Camera.Background as SolidColorBrush;
            if (CameraStatus == 1)
            {
                CameraStatus = 2;
                Bt_Camera.Style = FindResource("ButtonStyle42") as Style;
                MoveToCameraFocalDistance(true);
            }
            else
            {
                CameraStatus = 1;
                Bt_Camera.Style = FindResource("ButtonStyle40") as Style;
                MoveToCameraFocalDistance(false);
            }
        }

        private void Bt_XLeft_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Bt_XLeft.Focusable = false;
                int nAxis = global.systemParameter.iAxisX;
                int dir = 1;
                MoveToCameraFocalDistance(true);
                if (global.motion.Handle != (IntPtr)0)
                {
                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_X);
                    zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_X);
                    zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_X);
                    zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_X);
                    zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_X);
                    zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_X);
                    //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                    //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                    //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                    zmcaux.ZAux_Direct_Single_Move(global.motion.Handle, nAxis, dir * Convert.ToSingle(Cb_Step.Text));
                }
                else
                {
                    MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch
            {
                MessageBox.Show(Lang.T("X轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_XRight_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Bt_XRight.Focusable = false;
                int nAxis = global.systemParameter.iAxisX;
                int dir = -1;
                MoveToCameraFocalDistance(true);
                if (global.motion.Handle != (IntPtr)0)
                {
                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_X);
                    zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_X);
                    zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_X);
                    zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_X);
                    zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_X);
                    zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_X);
                    //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                    //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                    //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                    zmcaux.ZAux_Direct_Single_Move(global.motion.Handle, nAxis, dir * Convert.ToSingle(Cb_Step.Text));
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

        private void Bt_YTop_Click(object sender, RoutedEventArgs e)
        {
            Bt_YTop.Focusable = false;
            if (MainWindow.PlatformIndex == 1)
            {
                try
                {
                    int nAxis = global.systemParameter.iAxisY1;
                    int dir = 1;
                    MoveToCameraFocalDistance(true);
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                        zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y1);
                        zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y1);
                        zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Y1);
                        zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y1);
                        zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y1);
                        zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y1);
                        //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                        //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                        //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                        zmcaux.ZAux_Direct_Single_Move(global.motion.Handle, nAxis, dir * Convert.ToSingle(Cb_Step.Text));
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
            }
            else if (MainWindow.PlatformIndex == 2)
            {
                try
                {
                    int nAxis = global.systemParameter.iAxisY2;
                    int dir = 1;
                    MoveToCameraFocalDistance(true);
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                        zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y2);
                        zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y2);
                        zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Y2);
                        zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y2);
                        zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y2);
                        zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y2);
                        //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                        //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                        //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                        zmcaux.ZAux_Direct_Single_Move(global.motion.Handle, nAxis, dir * Convert.ToSingle(Cb_Step.Text));
                    }
                    else
                    {
                        MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch
                {
                    MessageBox.Show(Lang.T("Y2轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Bt_YButton_Click(object sender, RoutedEventArgs e)
        {
            Bt_YButton.Focusable = false;
            if (MainWindow.PlatformIndex == 1)
            {
                try
                {
                    int nAxis = global.systemParameter.iAxisY1;
                    int dir = -1;
                    MoveToCameraFocalDistance(true);
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                        zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y1);
                        zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y1);
                        zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Y1);
                        zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y1);
                        zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y1);
                        zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y1);
                        //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                        //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                        //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                        zmcaux.ZAux_Direct_Single_Move(global.motion.Handle, nAxis, dir * Convert.ToSingle(Cb_Step.Text));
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
            }
            else if (MainWindow.PlatformIndex == 2)
            {
                try
                {
                    int nAxis = global.systemParameter.iAxisY2;
                    int dir = -1;
                    MoveToCameraFocalDistance(true);
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                        zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y2);
                        zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y2);
                        zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Y2);
                        zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y2);
                        zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y2);
                        zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y2);
                        //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                        //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                        //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                        zmcaux.ZAux_Direct_Single_Move(global.motion.Handle, nAxis, dir * Convert.ToSingle(Cb_Step.Text));
                    }
                    else
                    {
                        MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch
                {
                    MessageBox.Show(Lang.T("Y2轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Bt_ZUp_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                Bt_ZUp.Focusable = false;
                int nAxis = global.systemParameter.iAxisZ;
                int dir = 1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Z);
                    zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Z);
                    zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, Convert.ToSingle(Cb_Step.Text));
                    zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Z);
                    zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Z);
                    zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Z);
                    //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                    //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                    //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                    zmcaux.ZAux_Direct_Single_Vmove(global.motion.Handle, nAxis, dir);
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

        private void Bt_ZUp_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            int nAxis = global.systemParameter.iAxisZ;
            if (global.motion.Handle != (IntPtr)0)
            {
                zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);
            }
        }

        private void Bt_ZDown_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                Bt_ZDown.Focusable = false;
                int nAxis = global.systemParameter.iAxisZ;
                int dir = -1;
                if (global.motion.Handle != (IntPtr)0)
                {
                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Z);
                    zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Z);
                    zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, Convert.ToSingle(Cb_Step.Text));
                    zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Z);
                    zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Z);
                    zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Z);
                    //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                    //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                    //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                    zmcaux.ZAux_Direct_Single_Vmove(global.motion.Handle, nAxis, dir);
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

        private void Bt_ZDown_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            int nAxis = global.systemParameter.iAxisZ;
            if (global.motion.Handle != (IntPtr)0)
            {
                zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);
            }
        }

        private void Slider_ExposureTime_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            Tb_ExposureTime.Text = Slider_ExposureTime.Value.ToString("f0");
        }

        private void Tb_ExposureTime_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
               global.cameraOne.ExposureTime = Convert.ToInt64(Tb_ExposureTime.Text);
            }
            catch
            { }
        }

        private void Slider_Saturation_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            try
            {
               global.cameraOne.Saturation = Convert.ToInt64(Slider_Saturation.Value.ToString("f0"));
                Tb_Saturation.Text = Slider_Saturation.Value.ToString("f0");
            }
            catch
            { }
        }

        private void Slider_ContrastRotio_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            try
            {
                //global.cameraOne.ContrastRotio = Convert.ToInt64(Slider_ContrastRotio.Value.ToString("f0"));
               global.cameraOne.Gamma = Convert.ToSingle(Slider_ContrastRotio.Value.ToString("f0")) / 100.0f;
                Tb_ContrastRotio.Text = Slider_ContrastRotio.Value.ToString("f0");
            }
            catch
            { }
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

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyStates == Keyboard.GetKeyStates(Key.Space))
            {
                if (MainWindow.PlatformIndex == 1)
                {
                    global.leftParameter.KeySt = 1;
                }
                else if (MainWindow.PlatformIndex == 2)
                {
                    global.rightParameter.KeySt = 1;
                }
            }
        }

        private void Btn_CameraFocalDistance_Click(object sender, RoutedEventArgs e)
        {
            Btn_CameraFocalDistance.Focusable = false;
            if (MessageWindow.Show(this.Left + canvas.Width, this.Top + CameraPopupGrid.Height * 2 / 3, "", "请确认是否修改相机焦距") == true)
            {
                float curpos = 0;
                int nAxis = global.systemParameter.iAxisZ;
                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                if (MainWindow.PlatformIndex == 1)
                    global.leftParameter.CameraFocalDistance = curpos;
                else if (MainWindow.PlatformIndex == 2)
                {
                    if (global.RCut != null)
                    {
                        global.rightParameter.CameraFocalDistance = curpos;//相机焦点位置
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
            }
        }

        private void MoveToCameraFocalDistance(bool status)
        {
            try
            {
                int nAxis = global.systemParameter.iAxisZ;
                //int dir = -1;
                float dst = 0;
                if (status)
                {
                    if (MainWindow.PlatformIndex == 1)
                        dst = global.leftParameter.CameraFocalDistance;
                    else if (MainWindow.PlatformIndex == 2)
                        dst = global.rightParameter.CameraFocalDistance;
                }
                if (global.motion.Handle != (IntPtr)0)
                {
                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Z);
                    zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Z);
                    zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Z);
                    zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Z);
                    zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Z);
                    zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Z);
                    //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                    //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                    //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                    zmcaux.ZAux_Direct_Single_MoveAbs(global.motion.Handle, nAxis, dst);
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

        private void MoveToCameraFocalDistance1(bool status,int PlatformIndex)
        {
            try
            {
                int nAxis = global.systemParameter.iAxisZ;
                //int dir = -1;
                float dst = 0;
                if (status)
                {
                    if (PlatformIndex == 1)
                        dst = global.leftParameter.CameraFocalDistance;
                    else if (PlatformIndex == 2)
                        dst = global.rightParameter.CameraFocalDistance;
                }
                if (global.motion.Handle != (IntPtr)0)
                {
                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Z);
                    zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Z);
                    zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Z);
                    zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Z);
                    zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Z);
                    zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Z);
                    //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                    //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                    //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                    zmcaux.ZAux_Direct_Single_MoveAbs(global.motion.Handle, nAxis, dst);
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

        [DllImport("kernel32.dll")]
        private static extern bool SetProcessWorkingSetSize(IntPtr process, int minSize, int maxSize);
        private void Window_Closed(object sender, EventArgs e)
        {
            FlushMemory();
        }
        private static void FlushMemory()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                SetProcessWorkingSetSize(Process.GetCurrentProcess().Handle, -1, -1);
            }
        }

        int status1 = 1;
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
                Btn_Start.Style = FindResource("ButtonStyle15") as Style;
                Thread simulatedThread = new Thread(SimulatedThreadFun);
                simulatedThread.IsBackground = true;
                simulatedThread.Start();
                status3 = 2;
                Btn_Stop_Click(null, null);
            }
            else
            {
                status1 = 1;
                STEP = 200;
                sRun = false;
                Btn_BackPoint.IsEnabled = true;
                Btn_NextPoint.IsEnabled = true;
                Btn_CutDown.IsEnabled = true;
                Btn_Program5.IsEnabled = true;
                Btn_Program6.IsEnabled = true;
                Btn_Program7.IsEnabled = true;
                if (global.motion.Handle != (IntPtr)0)
                {
                    zmcaux.ZAux_Direct_Rapidstop(global.motion.Handle, 2);
                }
                Btn_Start.Style = FindResource("ButtonStyle14") as Style;
            }
        }

        int STEPT = 0;
        int status2 = 1;
        private void Btn_Pause_Click(object sender, RoutedEventArgs e)
        {
            Btn_Pause.Focusable = false;
            if (status2 == 1)
            {
                status2 = 2;
                Btn_Pause.Style = FindResource("ButtonStyle17") as Style;
                zmcaux.ZAux_Direct_MovePause(global.motion.Handle,0,0);
                zmcaux.ZAux_Direct_MovePause(global.motion.Handle, 1, 0);
                zmcaux.ZAux_Direct_MovePause(global.motion.Handle, 2, 0);
                zmcaux.ZAux_Direct_MovePause(global.motion.Handle, 3, 0);
            }
            else
            {
                status2 = 1;
                Btn_Pause.Style = FindResource("ButtonStyle16") as Style;
    
                zmcaux.ZAux_Direct_MoveResume(global.motion.Handle, 0);
                zmcaux.ZAux_Direct_MoveResume(global.motion.Handle, 1);
                zmcaux.ZAux_Direct_MoveResume(global.motion.Handle, 2);
                zmcaux.ZAux_Direct_MoveResume(global.motion.Handle, 3);
            }
        }

        int status3 = 1;
        private void Btn_Stop_Click(object sender, RoutedEventArgs e)
        {
            Btn_Stop.Focusable = false;
            if (status3 == 1)
            {
                status3 = 2;
                Btn_Stop.Style = FindResource("ButtonStyle19") as Style;
                STEP = 200;
                sRun = false;
                Btn_BackPoint.IsEnabled = true;
                Btn_NextPoint.IsEnabled = true;
                Btn_CutDown.IsEnabled = true;
                Btn_Program5.IsEnabled = true;
                Btn_Program6.IsEnabled = true;
                Btn_Program7.IsEnabled = true;
                if (global.motion.Handle != (IntPtr)0)
                {
                    zmcaux.ZAux_Direct_Rapidstop(global.motion.Handle, 2);
                }
                status1 = 2;
                Btn_Start_Click(null, null);
                status2 = 2;
                Btn_Pause_Click(null, null);
            }
            else
            {
                status3 = 1;
                Btn_Stop.Style = FindResource("ButtonStyle18") as Style;
            }
        }

        private void Tb_StopTime_PreviewTextInput(object sender, TextCompositionEventArgs e)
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
            //Regex numbeRegex = new Regex("^[0-9]*$");
            Regex numbeRegex = new Regex("^[.][0-9]+$|^[0-9]*[.]{0,1}[0-9]*$");
            e.Handled =
                    !numbeRegex.IsMatch(
                        textBox.Text.Insert(
                            textBox.SelectionStart, e.Text));
            textBox.Text = textBox.Text.Trim();
        }

        private void SimulatedThreadFun()
        {
            int nAxis = global.systemParameter.iAxisX;
            int runstate = 0;
            float curpos = 0;
            string msg = "";
            //PathIndex = 0;
            PointF curPointF0 = new PointF();
            PointF curPointF1 = new PointF();
            PointF curPointF = new PointF();

            sRun = true;
            STEP = 0;
            int MI = 0;
            while (sRun)
            {
                if (status2 == 2)
                {
                    Thread.Sleep(30);
                    continue;
                }
                switch(STEP)
                {
                    case 0:
                        MoveToCameraFocalDistance(true);
                        STEP = 1;
                        break;
                    case 1:
                        nAxis = global.systemParameter.iAxisZ;
                        runstate = 0;
                        curpos = 0;
                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, nAxis, ref runstate);
                        zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                        //zmcaux.ZAux_Direct_GetVpSpeed(global.motion.Handle, nAxis, ref curspeed);
                        if (runstate != 0)
                        {
                            float dst = 0;
                            if (MainWindow.PlatformIndex == 1)
                                dst = global.leftParameter.CameraFocalDistance;
                            else if (MainWindow.PlatformIndex == 2)
                                dst = global.rightParameter.CameraFocalDistance;
                            if (curpos > dst - 0.1 && curpos < dst + 0.1)
                            {
                                STEP = 8;
                                if(MainWindow.PlatformIndex == 1)
                                {
                                    PathIndex = global.leftParameter.CutAmountStart - 1;
                                    if(global.leftParameter.Workpiece > 1)
                                    {
                                        //int id = 0;
                                        //int sum = 0;
                                        //for(int i = 0; i < ds.Count; i++)
                                        //{
                                        //    sum += Convert.ToInt32(ds[i].Rows[ds[i].Rows.Count - 1][0]);
                                        //    sum -= 1;
                                        //    if(PathIndex < sum)
                                        //    {
                                        //        id = i;
                                        //        break;
                                        //    }
                                        //}
                                        //if(id > 0)
                                        //{
                                        //    PathIndex = global.leftParameter.CutAmountStart - 1 - sum + Convert.ToInt32(ds[id].Rows[ds[id].Rows.Count - 1][0]);
                                        //}
                                        PathIndex = 0;
                                    }
                                }
                                else if(MainWindow.PlatformIndex == 2)
                                {
                                    PathIndex = global.rightParameter.CutAmountStart - 1;
                                    if (global.rightParameter.Workpiece > 1)
                                    {
                                        //int id = 0;
                                        //int sum = 0;
                                        //for (int i = 0; i < ds.Count; i++)
                                        //{
                                        //    sum += Convert.ToInt32(ds[i].Rows[ds[i].Rows.Count - 1][0]);
                                        //    sum -= 1;
                                        //    if (PathIndex < sum)
                                        //    {
                                        //        id = i;
                                        //        break;
                                        //    }
                                        //}
                                        //if (id > 0)
                                        //{
                                        //    PathIndex = global.rightParameter.CutAmountStart - 1 - sum + Convert.ToInt32(ds[id].Rows[ds[id].Rows.Count - 1][0]);
                                        //}
                                        PathIndex = 0;
                                    }
                                }
                            }
                            else
                            {
                                msg = "Z轴没有移动到焦点位置！";
                                STEP = 100;
                            }
                        }
                        break;
                    case 2:
                        if (MainWindow.PlatformIndex == 1)
                        {
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY1, 1);        //轴类型 脉冲轴
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY1, global.systemParameter.Units_Y1);          //脉冲当量 一 脉冲为单位
                                //for (int i = PathIndex; i >= 0; i--)
                                //{
                                //    if (Convert.ToInt32(global.leftParameter.dt.Rows[i][11]) == 7)
                                //    {
                                //        MI = Convert.ToInt32(global.leftParameter.dt.Rows[i][2]) - 1;
                                //        break;
                                //    }
                                //}
                                int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY1 };
                                float[] poslist = { global.leftParameter.BaseMarkPoint1[MSINDEX].X, global.leftParameter.BaseMarkPoint1[MSINDEX].Y };
                                zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                //插补运动使用的是主轴参数，及BASE的第一个轴
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                            }
                            else
                            {
                                //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                msg = "控制器链接失败，请检测IP地址!";
                                STEP = 100;
                                break;
                            }
                        }
                        else if (MainWindow.PlatformIndex == 2)
                        {
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY2, 1);        //轴类型 脉冲轴
                                //zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, 3, global.systemParameter.Units_Y2);          //脉冲当量 一 脉冲为单位
                                //for (int i = PathIndex; i >= 0; i--)
                                //{
                                //    if (Convert.ToInt32(global.rightParameter.dt.Rows[i][11]) == 7)
                                //    {
                                //        MI = Convert.ToInt32(global.rightParameter.dt.Rows[i][2]) - 1;
                                //        break;
                                //    }
                                //}
                                int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY2 };
                                float[] poslist = { global.rightParameter.BaseMarkPoint1[MSINDEX].X, global.rightParameter.BaseMarkPoint1[MSINDEX].Y };
                                zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                //插补运动使用的是主轴参数，及BASE的第一个轴
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                            }
                            else
                            {
                                //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                msg = "控制器链接失败，请检测IP地址!";
                                STEP = 100;
                                break;
                            }
                        }
                        STEP = 3;
                        break;
                    case 3:
                        runstate = 0;

                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, global.systemParameter.iAxisX, ref runstate);
                        if (runstate != 0)
                        {
                            float[] curpos1 = new float[2];
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisX, ref curpos1[0]);
                            if (MainWindow.PlatformIndex == 1)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY1, ref curpos1[1]);
                                if (curpos1[0] > global.leftParameter.BaseMarkPoint1[MI].X - 0.1 &&
                                    curpos1[0] < global.leftParameter.BaseMarkPoint1[MI].X + 0.1 &&
                                    curpos1[1] > global.leftParameter.BaseMarkPoint1[MI].Y - 0.1 &&
                                    curpos1[1] < global.leftParameter.BaseMarkPoint1[MI].Y + 0.1)
                                {
                                    //Dispatcher.Invoke(new Action(() =>
                                    //{
                                    //    MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 3);
                                    //}));
                                    Thread.Sleep(30);
                                    STEP = 4;
                                }
                                else
                                {
                                    //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                    msg = "MARK1没有到位XY1!";
                                    STEP = 100;
                                    break;
                                }
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY2, ref curpos1[1]);
                                if (curpos1[0] > global.rightParameter.BaseMarkPoint1[MI].X - 0.1 && 
                                    curpos1[0] < global.rightParameter.BaseMarkPoint1[MI].X + 0.1 && 
                                    curpos1[1] > global.rightParameter.BaseMarkPoint1[MI].Y - 0.1 && 
                                    curpos1[1] < global.rightParameter.BaseMarkPoint1[MI].Y + 0.1)
                                {
                                    //Dispatcher.Invoke(new Action(() =>
                                    //{
                                    //    MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 3);
                                    //}));
                                    Thread.Sleep(30);
                                    STEP = 4;
                                }
                                else
                                {
                                    //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                    msg = "MARK1没有到位XY2!";
                                    STEP = 100;
                                    break;
                                }
                            }
                        }
                        break;
                    case 4:
                        try
                        {
                            Shot = true;
                            Thread.Sleep(40);
                            HObject ho_Image;
                            HOperatorSet.GenEmptyObj(out ho_Image);
                            Bitmap bitmap;
                            //HOperatorSet.GrabImageAsync(out ho_Image, hv_AcqHandle1, -1);
                           global.cameraOne.GrabOneImage(out ho_Image, out bitmap);
                            if (ho_Image == null)
                            {
                                msg = "相机获取图像失败";
                                STEP = 100;
                                break;
                            }
                            ThreadParam threadParam = new ThreadParam();
                            threadParam.ho_Image = ho_Image.Clone();
                            if (ho_Image != null)
                                ho_Image.Dispose();
                            if (bitmap != null)
                            {
                                bitmap.Dispose();
                            }
                            Shot = false;
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                threadParam.rectangleView.X = 0;
                                threadParam.rectangleView.Y = 0;
                                threadParam.rectangleView.Width = (float)canvas.Width;
                                threadParam.rectangleView.Height = (float)canvas.Height;
                                //threadParam.rectangle = global.rightParameter.BaseMarkRect2[0];
                                threadParam.ViewWidth = (float)canvas.Width;
                                threadParam.ViewHeight = (float)canvas.Height;
                                threadParam.CurMarkIndex = 1;
                            }));
                            //Thread.Sleep(150);
                            if (FindMark(threadParam))
                            {
                                STEP = 5;
                            }
                            else
                            {
                                msg = "Mark点寻找失败！";
                                STEP = 100;
                            }
                            
                        }
                        catch { }
                        break;
                    case 5:
                        if (MainWindow.PlatformIndex == 1)
                        {
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY1, 1);        //轴类型 脉冲轴
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY1, global.systemParameter.Units_Y1);          //脉冲当量 一 脉冲为单位
                                int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY1 };
                                float[] poslist = { global.leftParameter.BaseMarkPoint2[MSINDEX].X, global.leftParameter.BaseMarkPoint2[MSINDEX].Y };
                                zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                //插补运动使用的是主轴参数，及BASE的第一个轴
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                            }
                            else
                            {
                                //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                msg = "控制器链接失败，请检测IP地址!";
                                STEP = 100;
                                break;
                            }
                        }
                        else if (MainWindow.PlatformIndex == 2)
                        {
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY2, 1);        //轴类型 脉冲轴
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY2, global.systemParameter.Units_Y2);          //脉冲当量 一 脉冲为单位
                                int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY2 };
                                float[] poslist = { global.rightParameter.BaseMarkPoint2[MSINDEX].X, global.rightParameter.BaseMarkPoint2[MSINDEX].Y };
                                zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                //插补运动使用的是主轴参数，及BASE的第一个轴
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                            }
                            else
                            {
                                //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                msg = "控制器链接失败，请检测IP地址!";
                                STEP = 100;
                                break;
                            }
                        }
                        STEP = 6;
                        break;
                    case 6:
                        runstate = 0;

                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, global.systemParameter.iAxisX, ref runstate);
                        if (runstate != 0)
                        {
                            float[] curpos1 = new float[2];
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisX, ref curpos1[0]);
                            if (MainWindow.PlatformIndex == 1)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY1, ref curpos1[1]);
                                if (curpos1[0] > global.leftParameter.BaseMarkPoint2[MI].X - 0.1 &&
                                    curpos1[0] < global.leftParameter.BaseMarkPoint2[MI].X + 0.1 &&
                                    curpos1[1] > global.leftParameter.BaseMarkPoint2[MI].Y - 0.1 &&
                                    curpos1[1] < global.leftParameter.BaseMarkPoint2[MI].Y + 0.1)
                                {
                                    //Dispatcher.Invoke(new Action(() =>
                                    //{
                                    //    MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 7);
                                    //}));
                                    Thread.Sleep(30);
                                    STEP = 7;
                                }
                                else
                                {
                                    //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                    msg = "MARK2没有到位XY1!";
                                    STEP = 100;
                                    break;
                                }
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY2, ref curpos1[1]);
                                if (curpos1[0] > global.rightParameter.BaseMarkPoint2[MI].X - 0.1 &&
                                    curpos1[0] < global.rightParameter.BaseMarkPoint2[MI].X + 0.1 &&
                                    curpos1[1] > global.rightParameter.BaseMarkPoint2[MI].Y - 0.1 &&
                                    curpos1[1] < global.rightParameter.BaseMarkPoint2[MI].Y + 0.1)
                                {
                                    //Dispatcher.Invoke(new Action(() =>
                                    //{
                                    //    MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 7);
                                    //}));
                                    Thread.Sleep(30);
                                    STEP = 7;
                                }
                                else
                                {
                                    //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                    msg = "MARK2没有到位XY2!";
                                    STEP = 100;
                                    break;
                                }
                            }
                        }
                        break;
                    case 7:
                        try
                        {
                            Shot = true;
                            Thread.Sleep(40);
                            HObject ho_Image;
                            HOperatorSet.GenEmptyObj(out ho_Image);
                            Bitmap bitmap;
                            //HOperatorSet.GrabImageAsync(out ho_Image, hv_AcqHandle1, -1);
                           global.cameraOne.GrabOneImage(out ho_Image, out bitmap);
                            if (ho_Image == null)
                            {
                                msg = "相机获取图像失败";
                                STEP = 100;
                                break;
                            }
                            ThreadParam threadParam = new ThreadParam();
                            threadParam.ho_Image = ho_Image.Clone();
                            if (ho_Image != null)
                                ho_Image.Dispose();
                            if (bitmap != null)
                            {
                                bitmap.Dispose();
                            }
                            Shot = false;
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                threadParam.rectangleView.X = 0;
                                threadParam.rectangleView.Y = 0;
                                threadParam.rectangleView.Width = (float)canvas.Width;
                                threadParam.rectangleView.Height = (float)canvas.Height;
                                //threadParam.rectangle = global.rightParameter.BaseMarkRect2[0];
                                threadParam.ViewWidth = (float)canvas.Width;
                                threadParam.ViewHeight = (float)canvas.Height;
                                threadParam.CurMarkIndex = 2;
                            }));
                            //Thread.Sleep(150);
                            if (FindMark(threadParam))
                            {
                                STEP = 8;
                                //if(MainWindow.PlatformIndex == 1)
                                //{
                                //    if (global.leftParameter.Workpiece > 1)
                                //        PathIndex++;
                                //}
                                //else if(MainWindow.PlatformIndex == 2)
                                //{
                                //    if (global.rightParameter.Workpiece > 1)
                                //        PathIndex++;
                                //}
                            }
                            else
                            {
                                msg = "Mark点寻找失败！";
                                STEP = 100;
                            }

                        }
                        catch { }
                        break;
                    case 8:
                        try
                        {
                            if (MainWindow.PlatformIndex == 1)
                            {
                                if (global.leftParameter.Workpiece <= 1)
                                {
                                    if (PathIndex >= global.leftParameter.dt.Rows.Count || PathIndex >= global.leftParameter.CutAmountEnd)
                                    {
                                        STEP = 200;
                                        sRun = false;
                                        this.Dispatcher.BeginInvoke(new Action(() =>
                                        {
                                            Btn_Start_Click(null, null);
                                        }));
                                        break;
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
                                        STEP = 200;
                                        sRun = false;
                                        this.Dispatcher.BeginInvoke(new Action(() =>
                                        {
                                            Btn_Start_Click(null, null);
                                        }));
                                        break;
                                    }
                                }
                                //if (Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][11]) == 7)
                                //{
                                //    STEP = 2;
                                //    break;
                                //}
                                if (global.motion.Handle != (IntPtr)0)
                                {
                                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY1, 1);        //轴类型 脉冲轴
                                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY1, global.systemParameter.Units_Y1);          //脉冲当量 一 脉冲为单位
                                    int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY1 };
                                    PointF pointF = new PointF();
                                    pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][3].ToString());
                                    pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][4].ToString());
                                    curPointF = CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2); 
                                    float[] poslist = { curPointF.X, curPointF.Y };
                                    zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                    //插补运动使用的是主轴参数，及BASE的第一个轴
                                    zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                    zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                    zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                    zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                                }
                                else
                                {
                                    //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                    msg = "控制器链接失败，请检测IP地址!";
                                    STEP = 100;
                                    break;
                                }
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                if (global.rightParameter.Workpiece <= 1)
                                {
                                    if (PathIndex >= global.rightParameter.dt.Rows.Count || PathIndex >= global.rightParameter.CutAmountEnd)
                                    {
                                        STEP = 200;
                                        sRun = false;
                                        this.Dispatcher.BeginInvoke(new Action(() =>
                                        {
                                            Btn_Start_Click(null, null);
                                        }));
                                        break;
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
                                        STEP = 200;
                                        sRun = false;
                                        this.Dispatcher.BeginInvoke(new Action(() =>
                                        {
                                            Btn_Start_Click(null, null);
                                        }));
                                        break;
                                    }
                                }
                                //if (Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][11]) == 7)
                                //{
                                //    STEP = 2;
                                //    break;
                                //}
                                if (global.motion.Handle != (IntPtr)0)
                                {
                                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY2, 1);        //轴类型 脉冲轴
                                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY2, global.systemParameter.Units_Y2);          //脉冲当量 一 脉冲为单位
                                    int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY2 };
                                    PointF pointF = new PointF();
                                    pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][3].ToString());
                                    pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][4].ToString());
                                    curPointF = CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2); ;
                                    float[] poslist = { curPointF.X, curPointF.Y };
                                    zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                    //插补运动使用的是主轴参数，及BASE的第一个轴
                                    zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                    zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                    zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                    zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                                }
                                else
                                {
                                    //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                    msg = "控制器链接失败，请检测IP地址!";
                                    STEP = 100;
                                    break;
                                }
                            }
                        }
                        catch { }
                        
                        STEP = 9;
                        break;
                    case 9:
     
                        runstate = 0;
                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, global.systemParameter.iAxisX, ref runstate);
                        if (runstate != 0)
                        {
                            float[] curpos1 = new float[2];
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisX, ref curpos1[0]);
                            if (MainWindow.PlatformIndex == 1)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY1, ref curpos1[1]);
                                if (curpos1[0] > curPointF.X - 0.1 &&
                                    curpos1[0] < curPointF.X + 0.1 &&
                                    curpos1[1] > curPointF.Y - 0.1 &&
                                    curpos1[1] < curPointF.Y + 0.1)
                                {
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 3);
                                    }));
                                    Thread.Sleep((int)(global.leftParameter.SimulatedStopTime * 1000));
                                    STEP = 10;
                                    //sRun = false;
                                }
                                else
                                {
                                    msg = "XY1轴移动不到位";
                                    STEP = 100;
                                }
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY2, ref curpos1[1]);
                                if (curpos1[0] > curPointF.X - 0.1 &&
                                    curpos1[0] < curPointF.X + 0.1 &&
                                    curpos1[1] > curPointF.Y - 0.1 &&
                                    curpos1[1] < curPointF.Y + 0.1)
                                {
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 3);
                                    }));
                                    Thread.Sleep((int)(global.rightParameter.SimulatedStopTime * 1000));
                                    STEP = 10;
                                    //sRun = false;
                                }
                                else
                                {
                                    msg = "XY2轴移动不到位";
                                    STEP = 100;
                                }
                            }
                        }
                        break;
                    case 10:
                        try
                        {
                            if (MainWindow.PlatformIndex == 1)
                            {
                                switch (Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][11].ToString()))
                                {
                                    case 1:
                                    case 31:
                                    case 32:
                                    case 61:
                                    case 62:
                                    case 63:
                                        if (global.motion.Handle != (IntPtr)0)
                                        {
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY1, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY1, global.systemParameter.Units_Y1);          //脉冲当量 一 脉冲为单位
                                            int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY1 };
                                            PointF pointF = new PointF();
                                            pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][7].ToString());
                                            pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][8].ToString());
                                            curPointF = CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2); ;
                                            float[] poslist = { curPointF.X, curPointF.Y };
                                            zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                            //插补运动使用的是主轴参数，及BASE的第一个轴
                                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.leftParameter.SimulatedSpeed);
                                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                            zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                                        }
                                        else
                                        {
                                            //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                            msg = "控制器链接失败，请检测IP地址!";
                                            STEP = 100;
                                            break;
                                        }
                                        STEP = 11;
                                        break;
                                    case 2:
                                        PathIndex++;
                                        Thread.Sleep((int)(global.leftParameter.SimulatedStopTime * 1000));
                                        STEP = 8;
                                        break;
                                    case 4:
                                        if (global.motion.Handle != (IntPtr)0)
                                        {
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY1, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY1, global.systemParameter.Units_Y1);          //脉冲当量 一 脉冲为单位
                                            int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY1 };
                                            PointF pointF0 = new PointF();
                                            pointF0.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][5].ToString());
                                            pointF0.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][6].ToString());
                                            curPointF0 = CalibratedCoordinate(pointF0, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                            PointF pointF = new PointF();
                                            pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][7].ToString());
                                            pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][8].ToString());
                                            curPointF = CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                            float[] poslist = { curPointF.X, curPointF.Y };
                                            float[] midlist = { curPointF0.X, curPointF0.Y };
                                            zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                            //插补运动使用的是主轴参数，及BASE的第一个轴
                                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.leftParameter.SimulatedSpeed);
                                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                            zmcaux.ZAux_Direct_MoveCirc2Abs(global.motion.Handle, 2, axislist, midlist[0], midlist[1], poslist[0], poslist[1]);
                                        }
                                        else
                                        {
                                            //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                            msg = "控制器链接失败，请检测IP地址!";
                                            STEP = 100;
                                            break;
                                        }
                                        STEP = 11;
                                        break;
                                    case 5:
                                        //switch (STEPC)
                                        //{
                                        //    case 1:
                                        //        if (global.motion.Handle != (IntPtr)0)
                                        //        {
                                        //            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, 0, 1);        //轴类型 脉冲轴
                                        //            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, 0, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                        //            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, 3, 1);        //轴类型 脉冲轴
                                        //            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, 3, global.systemParameter.Units_Y2);          //脉冲当量 一 脉冲为单位
                                        //            int[] axislist = { 0, 3 };
                                        //            PointF pointF0 = new PointF();
                                        //            pointF0.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][5].ToString());
                                        //            pointF0.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][6].ToString());
                                        //            curPointF0 = CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[0], global.rightParameter.BaseMarkPoint2[0], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                        //            PointF pointF = new PointF();
                                        //            pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][7].ToString());
                                        //            pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][8].ToString());
                                        //            curPointF = CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[0], global.rightParameter.BaseMarkPoint2[0], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                        //            float[] poslist = { curPointF.X, curPointF.Y };
                                        //            float[] midlist = { curPointF0.X, curPointF0.Y };
                                        //            zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                        //            //插补运动使用的是主轴参数，及BASE的第一个轴
                                        //            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.rightParameter.SimulatedSpeed);
                                        //            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                        //            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                        //            zmcaux.ZAux_Direct_MoveCirc2Abs(global.motion.Handle, 2, axislist, midlist[0], midlist[1], poslist[0], poslist[1]);
                                        //        }
                                        //        else
                                        //        {
                                        //            MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                        //        }
                                        //        STEP = 12;
                                        //        break;
                                        //    case 2:
                                        //        if (global.motion.Handle != (IntPtr)0)
                                        //        {
                                        //            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, 0, 1);        //轴类型 脉冲轴
                                        //            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, 0, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                        //            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, 3, 1);        //轴类型 脉冲轴
                                        //            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, 3, global.systemParameter.Units_Y2);          //脉冲当量 一 脉冲为单位
                                        //            int[] axislist = { 0, 3 };
                                        //            float X, Y, R;
                                        //            PointF pointF0 = new PointF();
                                        //            pointF0.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][5].ToString());
                                        //            pointF0.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][6].ToString());
                                        //            PointF pointF1 = new PointF();
                                        //            pointF1.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][7].ToString());
                                        //            pointF1.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][8].ToString());
                                        //            //curPointF0 = CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[0], global.rightParameter.BaseMarkPoint2[0], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                        //            PointF pointF = new PointF();
                                        //            pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][3].ToString());
                                        //            pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][4].ToString());
                                        //            CalculateCicular(pointF, pointF0, pointF1, out X, out Y, out R);
                                        //            PointF pointF2 = CalculateCirclePointF(pointF, pointF1, X, Y, R);
                                        //            curPointF0 = CalibratedCoordinate(pointF2, global.rightParameter.BaseMarkPoint1[0], global.rightParameter.BaseMarkPoint2[0], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                        //            curPointF = CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[0], global.rightParameter.BaseMarkPoint2[0], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                        //            float[] poslist = { curPointF.X, curPointF.Y };
                                        //            float[] midlist = { curPointF0.X, curPointF0.Y };
                                        //            zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                        //            //插补运动使用的是主轴参数，及BASE的第一个轴
                                        //            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.rightParameter.SimulatedSpeed);
                                        //            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                        //            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                        //            zmcaux.ZAux_Direct_MoveCirc2Abs(global.motion.Handle, 2, axislist, midlist[0], midlist[1], poslist[0], poslist[1]);
                                        //        }
                                        //        else
                                        //        {
                                        //            MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                        //        }
                                        //        STEP = 11;
                                        //        break;
                                        //}
                                        if (global.motion.Handle != (IntPtr)0)
                                        {
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY1, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY1, global.systemParameter.Units_Y1);          //脉冲当量 一 脉冲为单位
                                            int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY1 };
                                            float X, Y, R;
                                            PointF pointF0 = new PointF();
                                            pointF0.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][5].ToString());
                                            pointF0.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][6].ToString());
                                            PointF pointF1 = new PointF();
                                            pointF1.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][7].ToString());
                                            pointF1.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][8].ToString());
                                            //curPointF0 = CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[0], global.rightParameter.BaseMarkPoint2[0], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                            PointF pointF = new PointF();
                                            pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][3].ToString());
                                            pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][4].ToString());
                                            CalculateCicular(pointF, pointF0, pointF1, out X, out Y, out R);
                                            pointF0.X = X;
                                            pointF0.Y = Y;
                                            //PointF pointF2 = CalculateCirclePointF(pointF, pointF1, X, Y, R);
                                            curPointF0 = CalibratedCoordinate(pointF0, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                            curPointF1 = CalibratedCoordinate(pointF1, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                            curPointF = CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                            float[] poslist = { curPointF.X, curPointF.Y };
                                            float[] midlist = { curPointF0.X, curPointF0.Y };
                                            pointF0.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][5].ToString());
                                            pointF0.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][6].ToString());
                                            int dir = DirectionCircle(pointF, pointF0, pointF1);
                                            zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                            //插补运动使用的是主轴参数，及BASE的第一个轴
                                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.leftParameter.SimulatedSpeed);
                                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                            zmcaux.ZAux_Direct_MEclipseAbs(global.motion.Handle, 2, axislist, poslist[0], poslist[1], midlist[0], midlist[1], dir, R, R);
                                        }
                                        else
                                        {
                                            //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                            msg = "控制器链接失败，请检测IP地址!";
                                            STEP = 100;
                                            break;
                                        }
                                        STEP = 11;
                                        break;
                                }
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                switch (Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][11].ToString()))
                                {
                                    case 1:
                                    case 31:
                                    case 32:
                                    case 61:
                                    case 62:
                                    case 63:
                                        if (global.motion.Handle != (IntPtr)0)
                                        {
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY2, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY2, global.systemParameter.Units_Y2);          //脉冲当量 一 脉冲为单位
                                            int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY2 };
                                            PointF pointF = new PointF();
                                            pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][7].ToString());
                                            pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][8].ToString());
                                            curPointF = CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2); ;
                                            float[] poslist = { curPointF.X, curPointF.Y };
                                            zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                            //插补运动使用的是主轴参数，及BASE的第一个轴
                                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.rightParameter.SimulatedSpeed);
                                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                            zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                                        }
                                        else
                                        {
                                            //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                            msg = "控制器链接失败，请检测IP地址!";
                                            STEP = 100;
                                            break;
                                        }
                                        STEP = 11;
                                        break;
                                    case 2:
                                        PathIndex++;
                                        Thread.Sleep((int)(global.rightParameter.SimulatedStopTime * 1000));
                                        STEP = 8;
                                        break;
                                    case 4:
                                        if (global.motion.Handle != (IntPtr)0)
                                        {
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY2, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY2, global.systemParameter.Units_Y2);          //脉冲当量 一 脉冲为单位
                                            int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY2 };
                                            PointF pointF0 = new PointF();
                                            pointF0.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][5].ToString());
                                            pointF0.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][6].ToString());
                                            curPointF0 = CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                            PointF pointF = new PointF();
                                            pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][7].ToString());
                                            pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][8].ToString());
                                            curPointF = CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                            float[] poslist = { curPointF.X, curPointF.Y };
                                            float[] midlist = { curPointF0.X, curPointF0.Y };
                                            zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                            //插补运动使用的是主轴参数，及BASE的第一个轴
                                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.rightParameter.SimulatedSpeed);
                                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                            zmcaux.ZAux_Direct_MoveCirc2Abs(global.motion.Handle, 2, axislist, midlist[0], midlist[1], poslist[0], poslist[1]);
                                        }
                                        else
                                        {
                                            //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                            msg = "控制器链接失败，请检测IP地址!";
                                            STEP = 100;
                                            break;
                                        }
                                        STEP = 11;
                                        break;
                                    case 5:
                                        //switch (STEPC)
                                        //{
                                        //    case 1:
                                        //        if (global.motion.Handle != (IntPtr)0)
                                        //        {
                                        //            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, 0, 1);        //轴类型 脉冲轴
                                        //            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, 0, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                        //            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, 3, 1);        //轴类型 脉冲轴
                                        //            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, 3, global.systemParameter.Units_Y2);          //脉冲当量 一 脉冲为单位
                                        //            int[] axislist = { 0, 3 };
                                        //            PointF pointF0 = new PointF();
                                        //            pointF0.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][5].ToString());
                                        //            pointF0.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][6].ToString());
                                        //            curPointF0 = CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[0], global.rightParameter.BaseMarkPoint2[0], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                        //            PointF pointF = new PointF();
                                        //            pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][7].ToString());
                                        //            pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][8].ToString());
                                        //            curPointF = CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[0], global.rightParameter.BaseMarkPoint2[0], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                        //            float[] poslist = { curPointF.X, curPointF.Y };
                                        //            float[] midlist = { curPointF0.X, curPointF0.Y };
                                        //            zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                        //            //插补运动使用的是主轴参数，及BASE的第一个轴
                                        //            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.rightParameter.SimulatedSpeed);
                                        //            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                        //            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                        //            zmcaux.ZAux_Direct_MoveCirc2Abs(global.motion.Handle, 2, axislist, midlist[0], midlist[1], poslist[0], poslist[1]);
                                        //        }
                                        //        else
                                        //        {
                                        //            MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                        //        }
                                        //        STEP = 12;
                                        //        break;
                                        //    case 2:
                                        //        if (global.motion.Handle != (IntPtr)0)
                                        //        {
                                        //            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, 0, 1);        //轴类型 脉冲轴
                                        //            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, 0, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                        //            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, 3, 1);        //轴类型 脉冲轴
                                        //            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, 3, global.systemParameter.Units_Y2);          //脉冲当量 一 脉冲为单位
                                        //            int[] axislist = { 0, 3 };
                                        //            float X, Y, R;
                                        //            PointF pointF0 = new PointF();
                                        //            pointF0.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][5].ToString());
                                        //            pointF0.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][6].ToString());
                                        //            PointF pointF1 = new PointF();
                                        //            pointF1.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][7].ToString());
                                        //            pointF1.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][8].ToString());
                                        //            //curPointF0 = CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[0], global.rightParameter.BaseMarkPoint2[0], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                        //            PointF pointF = new PointF();
                                        //            pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][3].ToString());
                                        //            pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][4].ToString());
                                        //            CalculateCicular(pointF, pointF0, pointF1, out X, out Y, out R);
                                        //            PointF pointF2 = CalculateCirclePointF(pointF, pointF1, X, Y, R);
                                        //            curPointF0 = CalibratedCoordinate(pointF2, global.rightParameter.BaseMarkPoint1[0], global.rightParameter.BaseMarkPoint2[0], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                        //            curPointF = CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[0], global.rightParameter.BaseMarkPoint2[0], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                        //            float[] poslist = { curPointF.X, curPointF.Y };
                                        //            float[] midlist = { curPointF0.X, curPointF0.Y };
                                        //            zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                        //            //插补运动使用的是主轴参数，及BASE的第一个轴
                                        //            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.rightParameter.SimulatedSpeed);
                                        //            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                        //            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                        //            zmcaux.ZAux_Direct_MoveCirc2Abs(global.motion.Handle, 2, axislist, midlist[0], midlist[1], poslist[0], poslist[1]);
                                        //        }
                                        //        else
                                        //        {
                                        //            MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                        //        }
                                        //        STEP = 11;
                                        //        break;
                                        //}
                                        if (global.motion.Handle != (IntPtr)0)
                                        {
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY2, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY2, global.systemParameter.Units_Y2);          //脉冲当量 一 脉冲为单位
                                            int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY2 };
                                            float X, Y, R;
                                            PointF pointF0 = new PointF();
                                            pointF0.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][5].ToString());
                                            pointF0.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][6].ToString());
                                            PointF pointF1 = new PointF();
                                            pointF1.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][7].ToString());
                                            pointF1.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][8].ToString());
                                            //curPointF0 = CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[0], global.rightParameter.BaseMarkPoint2[0], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                            PointF pointF = new PointF();
                                            pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][3].ToString());
                                            pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][4].ToString());
                                            CalculateCicular(pointF, pointF0, pointF1, out X, out Y, out R);
                                            pointF0.X = X;
                                            pointF0.Y = Y;
                                            //PointF pointF2 = CalculateCirclePointF(pointF, pointF1, X, Y, R);
                                            curPointF0 = CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                            curPointF1 = CalibratedCoordinate(pointF1, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                            curPointF = CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                            float[] poslist = { curPointF.X, curPointF.Y };
                                            float[] midlist = { curPointF0.X, curPointF0.Y };
                                            pointF0.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][5].ToString());
                                            pointF0.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][6].ToString());
                                            int dir = DirectionCircle(pointF, pointF0, pointF1);
                                            zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                            //插补运动使用的是主轴参数，及BASE的第一个轴
                                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.rightParameter.SimulatedSpeed);
                                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                            zmcaux.ZAux_Direct_MEclipseAbs(global.motion.Handle, 2, axislist, poslist[0], poslist[1], midlist[0], midlist[1],dir,R,R);
                                        }
                                        else
                                        {
                                            //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                            msg = "控制器链接失败，请检测IP地址!";
                                            STEP = 100;
                                            break;
                                        }
                                        STEP = 11;
                                        break;
                                }
                            }
                        }
                        catch { }
                        
                        break;
                    case 11:
                        runstate = 0;
                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, global.systemParameter.iAxisX, ref runstate);
                        if (runstate != 0)
                        {
                            float[] curpos1 = new float[2];
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisX, ref curpos1[0]);
                            if (MainWindow.PlatformIndex == 1)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY1, ref curpos1[1]);
                                if (curpos1[0] > curPointF.X - 0.1 &&
                                    curpos1[0] < curPointF.X + 0.1 &&
                                    curpos1[1] > curPointF.Y - 0.1 &&
                                    curpos1[1] < curPointF.Y + 0.1)
                                {
                                    PathIndex++;
                                    Thread.Sleep((int)(global.leftParameter.SimulatedStopTime * 1000));
                                    STEP = 8;
                                    //sRun = false;
                                }
                                else
                                {
                                    msg = "轴移动不到位";
                                    STEP = 100;
                                }
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY2, ref curpos1[1]);
                                if (curpos1[0] > curPointF.X - 0.1 &&
                                    curpos1[0] < curPointF.X + 0.1 &&
                                    curpos1[1] > curPointF.Y - 0.1 &&
                                    curpos1[1] < curPointF.Y + 0.1)
                                {
                                    PathIndex++;
                                    Thread.Sleep((int)(global.rightParameter.SimulatedStopTime * 1000));
                                    STEP = 8;
                                    //sRun = false;
                                }
                                else
                                {
                                    //msg = "轴移动不到位";
                                    STEP = 10;
                                }
                            }
                        }
                        break;
                    case 12:
                        runstate = 0;
                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, global.systemParameter.iAxisX, ref runstate);
                        if (runstate != 0)
                        {
                            float[] curpos1 = new float[2];
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisX, ref curpos1[0]);
                            if (MainWindow.PlatformIndex == 1)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY1, ref curpos1[1]);
                                if (curpos1[0] > curPointF.X - 0.1 &&
                                    curpos1[0] < curPointF.X + 0.1 &&
                                    curpos1[1] > curPointF.Y - 0.1 &&
                                    curpos1[1] < curPointF.Y + 0.1)
                                {
                                    //PathIndex++;
                                    //Thread.Sleep((int)(global.leftParameter.SimulatedStopTime * 1000));
                                    //STEPC = 2;
                                    STEP = 10;
                                    //sRun = false;
                                }
                                else
                                {
                                    msg = "轴移动不到位";
                                    STEP = 100;
                                }
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY2, ref curpos1[1]);
                                if (curpos1[0] > curPointF.X - 0.1 &&
                                    curpos1[0] < curPointF.X + 0.1 &&
                                    curpos1[1] > curPointF.Y - 0.1 &&
                                    curpos1[1] < curPointF.Y + 0.1)
                                {
                                    //PathIndex++;
                                    //Thread.Sleep((int)(global.rightParameter.SimulatedStopTime * 1000));
                                    //STEPC = 2;
                                    STEP = 10;
                                    //sRun = false;
                                }
                                else
                                {
                                    msg = "轴移动不到位";
                                    STEP = 100;
                                }
                            }
                        }
                        break;
                    case 100:
                        STEP = 200;
                        sRun = false;
                        MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly); 
                       
                        break;
                }
                Thread.Sleep(30);
            }
        }

        private bool FindMark(object ob)
        {
            PointF MarkPoint;
            double Score;
            HObject ho_ImageMark = null;
            float curpos = 0;
            int nAxis = global.systemParameter.iAxisX;
            ThreadParam threadParam = ob as ThreadParam;
            
            double minScore = 30;
            if (MainWindow.PlatformIndex == 1)
            {
                minScore = global.leftParameter.MinScore;
                switch (threadParam.CurMarkIndex)
                {
                    case 1:
                        ho_ImageMark = global.leftParameter.ho_ImageMark1[MSINDEX].Clone();
                        break;
                    case 2:
                        ho_ImageMark = global.leftParameter.ho_ImageMark2[MSINDEX].Clone();
                        break;
                }
            }
            else if (MainWindow.PlatformIndex == 2)
            {
                minScore = global.rightParameter.MinScore;
                switch (threadParam.CurMarkIndex)
                {
                    case 1:
                        ho_ImageMark = global.rightParameter.ho_ImageMark1[MSINDEX].Clone();
                        break;
                    case 2:
                        ho_ImageMark = global.rightParameter.ho_ImageMark2[MSINDEX].Clone();
                        break;
                }
            }
            HDevelopExport.FindShape(global.CameraView_Width, global.CameraView_Height, threadParam.ho_Image, (float)threadParam.ViewWidth, (float)threadParam.ViewHeight, threadParam.rectangleView, out MarkPoint, out Score, ho_ImageMark);
            MainWindow.mainWindow.MainScore(Score);
            if (Score * 100 > minScore)
            {
                if (MainWindow.PlatformIndex == 1)
                {
                    switch (threadParam.CurMarkIndex)
                    {
                        case 1:
                            nAxis = global.systemParameter.iAxisX;
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                            global.leftParameter.CurMarkPoint1.X = curpos + (MarkPoint.X - global.CameraView_Width / 2) * global.systemParameter.ResolutionX;
                            nAxis = global.systemParameter.iAxisY1;                           
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                            global.leftParameter.CurMarkPoint1.Y = curpos + (MarkPoint.Y - global.CameraView_Height / 2) * global.systemParameter.ResolutionY;
                            CurPoint1 = global.leftParameter.CurMarkPoint1;
                            this.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                HTuple width = null;
                                HTuple heigth = null;
                                HOperatorSet.GetImageSize(ho_ImageMark, out width, out heigth);
                                rect.Width = width * (float)canvas.Width / (float)global.CameraView_Width;
                                rect.Height = heigth * (float)canvas.Height / (float)global.CameraView_Height;
                                rect.Visibility = Visibility.Visible;
                                
                                PointF pointF = new PointF();
                                pointF.X = MarkPoint.X * (float)canvas.Width / (float)global.CameraView_Width;
                                pointF.Y = MarkPoint.Y * (float)canvas.Height / (float)global.CameraView_Height;
                                Canvas.SetLeft(rect, pointF.X - rect.Width / 2);
                                Canvas.SetTop(rect, pointF.Y - rect.Height / 2);

                            }));
                            Thread.Sleep(1000);
                            this.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                rect.Visibility = Visibility.Hidden;
                            }));
                            break;
                        case 2:
                            nAxis = global.systemParameter.iAxisX;
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                            global.leftParameter.CurMarkPoint2.X = curpos + (MarkPoint.X - global.CameraView_Width / 2) * global.systemParameter.ResolutionX;
                            nAxis = global.systemParameter.iAxisY1;
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                            global.leftParameter.CurMarkPoint2.Y = curpos + (MarkPoint.Y - global.CameraView_Height / 2) * global.systemParameter.ResolutionY;
                            CurPoint2 = global.leftParameter.CurMarkPoint2;
                            this.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                HTuple width = null;
                                HTuple heigth = null;
                                HOperatorSet.GetImageSize(ho_ImageMark, out width, out heigth);
                                rect.Width = width * (float)canvas.Width / (float)global.CameraView_Width;
                                rect.Height = heigth * (float)canvas.Height / (float)global.CameraView_Height;
                                rect.Visibility = Visibility.Visible;
                                PointF pointF = new PointF();
                                pointF.X = MarkPoint.X * (float)canvas.Width / (float)global.CameraView_Width;
                                pointF.Y = MarkPoint.Y * (float)canvas.Height / (float)global.CameraView_Height;
                                Canvas.SetLeft(rect, pointF.X - rect.Width / 2);
                                Canvas.SetTop(rect, pointF.Y - rect.Height / 2);
                            }));
                            Thread.Sleep(1000);
                            this.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                rect.Visibility = Visibility.Hidden;
                            }));
                            break;
                    }
                }
                else if (MainWindow.PlatformIndex == 2)
                {
                    float simResX = global.systemParameter.DoubleSpindle ? global.systemParameter.ResolutionX2 : global.systemParameter.ResolutionX;
                    float simResY = global.systemParameter.DoubleSpindle ? global.systemParameter.ResolutionY2 : global.systemParameter.ResolutionY;
                    switch (threadParam.CurMarkIndex)
                    {
                        case 1:
                            nAxis = global.systemParameter.DoubleSpindle ? global.systemParameter.iAxisX2 : global.systemParameter.iAxisX;
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                            if (global.systemParameter.DoubleSpindle)
                            {
                                global.rightParameter.CurMarkPoint1.X = curpos - (MarkPoint.X - global.CameraView_Width / 2) * simResX;
                            }
                            else
                            {
                                global.rightParameter.CurMarkPoint1.X = curpos + (MarkPoint.X - global.CameraView_Width / 2) * simResX;
                            }
                            nAxis = global.systemParameter.iAxisY2;
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                            global.rightParameter.CurMarkPoint1.Y = curpos + (MarkPoint.Y - global.CameraView_Height / 2) * simResY;
                            CurPoint1 = global.rightParameter.CurMarkPoint1;
                            this.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                HTuple width = null;
                                HTuple heigth = null;
                                HOperatorSet.GetImageSize(ho_ImageMark, out width, out heigth);
                                rect.Width = width * (float)canvas.Width / (float)global.CameraView_Width;
                                rect.Height = heigth * (float)canvas.Height / (float)global.CameraView_Height;
                                rect.Visibility = Visibility.Visible;
                                PointF pointF = new PointF();
                                pointF.X = MarkPoint.X * (float)canvas.Width / (float)global.CameraView_Width;
                                pointF.Y = MarkPoint.Y * (float)canvas.Height / (float)global.CameraView_Height;
                                Canvas.SetLeft(rect, pointF.X - rect.Width / 2);
                                Canvas.SetTop(rect, pointF.Y - rect.Height / 2);
                            }));
                            Thread.Sleep(1000);
                            this.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                rect.Visibility = Visibility.Hidden;
                            }));
                            break;
                        case 2:
                            nAxis = global.systemParameter.DoubleSpindle ? global.systemParameter.iAxisX2 : global.systemParameter.iAxisX;
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                            if (global.systemParameter.DoubleSpindle)
                            {
                                global.rightParameter.CurMarkPoint2.X = curpos - (MarkPoint.X - global.CameraView_Width / 2) * simResX;
                            }
                            else
                            {
                                global.rightParameter.CurMarkPoint2.X = curpos + (MarkPoint.X - global.CameraView_Width / 2) * simResX;
                            }
                            nAxis = global.systemParameter.iAxisY2;
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                            global.rightParameter.CurMarkPoint2.Y = curpos + (MarkPoint.Y - global.CameraView_Height / 2) * simResY;
                            CurPoint2 = global.rightParameter.CurMarkPoint2;
                            this.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                HTuple width = null;
                                HTuple heigth = null;
                                HOperatorSet.GetImageSize(ho_ImageMark, out width, out heigth);
                                rect.Width = width * (float)canvas.Width / (float)global.CameraView_Width;
                                rect.Height = heigth * (float)canvas.Height / (float)global.CameraView_Height;
                                rect.Visibility = Visibility.Visible;
                                PointF pointF = new PointF();
                                pointF.X = MarkPoint.X * (float)canvas.Width / (float)global.CameraView_Width;
                                pointF.Y = MarkPoint.Y * (float)canvas.Height / (float)global.CameraView_Height;
                                Canvas.SetLeft(rect, pointF.X - rect.Width / 2);
                                Canvas.SetTop(rect, pointF.Y - rect.Height / 2);
                            }));
                            Thread.Sleep(1000);
                            this.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                rect.Visibility = Visibility.Hidden;
                            }));
                            break;
                    }
                }
                return true;
            }
            return false;
        }

        private PointF CalibratedCoordinate(PointF pointF, PointF baseMarkPointF1, PointF baseMarkPointF2, PointF curMarkPointF1, PointF curMarkPointF2)
        {
            return Seprays.Model.CutTool.CalibratedCoordinate(pointF, baseMarkPointF1, baseMarkPointF2, curMarkPointF1, curMarkPointF2);
        }

        /// <summary>
        /// 三点法计算圆心坐标和圆半径
        /// </summary>
        /// <param name="px1">第一个点</param>
        /// <param name="px2">第二个点</param>
        /// <param name="px3">第三个点</param>
        /// <param name="X">圆心x坐标</param>
        /// <param name="Y">圆心y坐标</param>
        /// <param name="R">圆半径</param>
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

        public PointF CalculateCirclePointF(PointF px1, PointF px3,float X,float Y,float R)
        {
            PointF newPointF = new PointF();
            PointF orgPointF = new PointF();
            PointF pointF1 = new PointF();
            PointF pointF2 = new PointF();
            try
            {
                orgPointF.X = X;
                orgPointF.Y = Y;
                pointF1 = px1;
                pointF2 = px3;
                float s = (pointF1.X - orgPointF.X) * (pointF2.Y - orgPointF.Y) - (pointF2.X - orgPointF.X) * (pointF1.Y - orgPointF.Y);
                float x1 = (pointF1.X - orgPointF.X);
                float y1 = (pointF1.Y - orgPointF.Y);
                float x2 = (pointF2.X - orgPointF.X);
                float y2 = (pointF2.Y - orgPointF.Y);
                float mo = (float)(Math.Sqrt(x1 * x1 + y1 * y1) * Math.Sqrt(x2 * x2 + y2 * y2));
                float ji = Math.Abs(x1 * x2 + y1 * y2);
                float ath = 1;
                if (ji / mo > 1)
                    ath = 1;
                else if (ji / mo < -1)
                    ath = -1;
                else
                    ath = ji / mo;
                float th = (float)(Math.Acos(ath)) * s / Math.Abs(s);
                float th1 = 0;
       
                orgPointF.X = X;
                orgPointF.Y = Y;
                pointF2 = px1;
                pointF1.X = X + R;
                pointF1.Y = Y + 0;
                s = (pointF1.X - orgPointF.X) * (pointF2.Y - orgPointF.Y) - (pointF2.X - orgPointF.X) * (pointF1.Y - orgPointF.Y);
                x1 = (pointF1.X - orgPointF.X);
                y1 = (pointF1.Y - orgPointF.Y);
                x2 = (pointF2.X - orgPointF.X);
                y2 = (pointF2.Y - orgPointF.Y);
                mo = (float)(Math.Sqrt(x1 * x1 + y1 * y1) * Math.Sqrt(x2 * x2 + y2 * y2));
                ji = Math.Abs(x1 * x2 + y1 * y2);
                //float ath = 1;
                if (ji / mo > 1)
                    ath = 1;
                else if (ji / mo < -1)
                    ath = -1;
                else
                    ath = ji / mo;
                float th0 = (float)(Math.Acos(ath)) * s / Math.Abs(s);
                if (s >= 0)
                {
                    if(th0 >= 0)
                    th1 = (float)(th0 + th + ((Math.PI * 2 - th - th0) / 2));
                    else
                        th1 = (float)(th0 + th + (Math.PI * 2 - th + th0) / 2);
                }
                else
                {
                    if(th0 >= 0)
                    th1 = (float)(th0 + th - (Math.PI * 2 + th - th0) / 2);
                    else
                        th1 = (float)(th0+th - (Math.PI * 2 + th + th0) / 2);

                }
                newPointF.X = (float)(X + R * Math.Cos(th1));
                newPointF.Y = (float)(Y + R * Math.Sin(th1));
            }
            catch { }
            return newPointF;
        }

        public int DirectionCircle(PointF px1, PointF px2, PointF px3)
        {           
            PointF pointF1 = new PointF();
            PointF pointF2 = new PointF();
            PointF pointF3 = new PointF();
            try
            {
                //判断三点是顺时针还是逆时针方向
                //设 p1 = (x1, y1)， p2 = (x2, y2)， p3 = (x3, y3)
                //求向量
                //p12 = (x2 - x1, y2 - y1)
                //p23 = (x3 - x2, y3 - y2)
                //则当 p12 与 p23 的叉乘（向量积）
                //p12 x p23 = (x2 - x1) * (y3 - y1) - (y2 - y1) * (x3 - x1)
                //为正时，p1 - p2 - p3 路径的走向为逆时针，
                //为负时，p1 - p2 - p3 走向为顺时针，
                //为零时，p1 - p2 - p3 所走的方向不变，亦即三点在一直线上。
                pointF1 = px1;
                pointF2 = px2;
                pointF3 = px3;
                float s = ((pointF2.X - pointF1.X) * (pointF3.Y - pointF1.Y)) - ((pointF3.X - pointF1.X) * (pointF2.Y - pointF1.Y));
                if (s >= 0)
                {
                    return 0;
                }
                else
                {
                    return 1;
                }
            }
            catch { }
            return 0;
        }

        private void Rb_Speed1_Checked(object sender, RoutedEventArgs e)
        {
            if (MainWindow.PlatformIndex == 1)
            {
                global.leftParameter.SimulatedSpeed = 2;
            }
            else if (MainWindow.PlatformIndex == 2)
            {
                global.rightParameter.SimulatedSpeed = 2;
            }
        }

        private void Rb_Speed2_Checked(object sender, RoutedEventArgs e)
        {
            if (MainWindow.PlatformIndex == 1)
            {
                global.leftParameter.SimulatedSpeed = 8;
            }
            else if (MainWindow.PlatformIndex == 2)
            {
                global.rightParameter.SimulatedSpeed = 8;
            }
        }

        private void Rb_Speed3_Checked(object sender, RoutedEventArgs e)
        {
            if (MainWindow.PlatformIndex == 1)
            {
                global.leftParameter.SimulatedSpeed = 16;
            }
            else if (MainWindow.PlatformIndex == 2)
            {
                global.rightParameter.SimulatedSpeed = 16;
            }
        }

        private void Tb_StopTime_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (MainWindow.PlatformIndex == 1)
                {
                    global.leftParameter.SimulatedStopTime = Convert.ToSingle(Tb_StopTime.Text);
                }
                else if (MainWindow.PlatformIndex == 2)
                {
                    global.rightParameter.SimulatedStopTime = Convert.ToSingle(Tb_StopTime.Text);
                }
            }
            catch { }
        }

        int status5 = 1;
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
                if (status6 == 2)
                    Btn_Program6_Click(sender, e);
                if (status7 == 2)
                    Btn_Program7_Click(sender, e);
                img.Visibility = Visibility.Hidden;
                rect2.Visibility = Visibility.Hidden;
                ellipse.Visibility = Visibility.Hidden;
                lineV.Visibility = Visibility.Hidden;
                lineH.Visibility = Visibility.Hidden;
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
                img.Visibility = Visibility.Visible;
                rect2.Visibility = Visibility.Visible;
                ellipse.Visibility = Visibility.Visible;
                lineV.Visibility = Visibility.Visible;
                lineH.Visibility = Visibility.Visible;
                DeletePath();
            }
        }

        private void PathViewThreadFun()
        {
            DrawPath();
        }

        private void DrawPath()
        {
            if (MainWindow.PlatformIndex == 1)
            {
                try
                {
                    double minX, minY, maxX, maxY;
                    MinAndMaxXY(global.leftParameter.dt, global.leftParameter.BaseMarkPoint1[MSINDEX], out minX, out minY, out maxX, out maxY);

                    if (-global.leftParameter.BaseMarkPoint1[MSINDEX].X < minX)
                        minX = -global.leftParameter.BaseMarkPoint1[MSINDEX].X;
                    if (-global.leftParameter.BaseMarkPoint1[MSINDEX].X > maxX)
                        maxX = -global.leftParameter.BaseMarkPoint1[MSINDEX].X;

                    if (-global.leftParameter.BaseMarkPoint2[MSINDEX].X < minX)
                        minX = -global.leftParameter.BaseMarkPoint2[MSINDEX].X;
                    if (-global.leftParameter.BaseMarkPoint2[MSINDEX].X > maxX)
                        maxX = -global.leftParameter.BaseMarkPoint2[MSINDEX].X;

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
                    double odX = 0;
                    double odY = 0;
                    double od = 0;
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
                        DrawMark(15 + orgX - (global.leftParameter.BaseMarkPoint1[MSINDEX].X + minX) / m, 15 + orgY + (global.leftParameter.BaseMarkPoint1[MSINDEX].Y - minY) / m);

                        DrawMark(15 + orgX - (global.leftParameter.BaseMarkPoint2[MSINDEX].X + minX) / m, 15 + orgY + (global.leftParameter.BaseMarkPoint2[MSINDEX].Y - minY) / m);
                    }));
                    orgX1 = 15 + orgX - (global.leftParameter.BaseMarkPoint1[MSINDEX].X + minX) / m;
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
                { }
            }
            else if (MainWindow.PlatformIndex == 2)
            {
                try
                {
                    double minX, minY, maxX, maxY;
                    MinAndMaxXY(global.rightParameter.dt, global.rightParameter.BaseMarkPoint1[MSINDEX], out minX, out minY, out maxX, out maxY);

                    if (-global.rightParameter.BaseMarkPoint1[MSINDEX].X < minX)
                        minX = -global.rightParameter.BaseMarkPoint1[MSINDEX].X;
                    if (-global.rightParameter.BaseMarkPoint1[MSINDEX].X > maxX)
                        maxX = -global.rightParameter.BaseMarkPoint1[MSINDEX].X;

                    if (-global.rightParameter.BaseMarkPoint2[MSINDEX].X < minX)
                        minX = -global.rightParameter.BaseMarkPoint2[MSINDEX].X;
                    if (-global.rightParameter.BaseMarkPoint2[MSINDEX].X > maxX)
                        maxX = -global.rightParameter.BaseMarkPoint2[MSINDEX].X;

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
                    double odX = 0;
                    double odY = 0;
                    double od = 0;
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
                        DrawMark(15 + orgX - (global.rightParameter.BaseMarkPoint1[MSINDEX].X + minX) / m, 15 + orgY + (global.rightParameter.BaseMarkPoint1[MSINDEX].Y - minY) / m);

                        DrawMark(15 + orgX - (global.rightParameter.BaseMarkPoint2[MSINDEX].X + minX) / m, 15 + orgY + (global.rightParameter.BaseMarkPoint2[MSINDEX].Y - minY) / m);
                    }));
                    orgX1 = 15 + orgX - (global.rightParameter.BaseMarkPoint1[MSINDEX].X + minX) / m;
                    orgY1 = 15 + orgY + (global.rightParameter.BaseMarkPoint1[MSINDEX].Y - minY) / m;
                    for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                    {
                        switch (Convert.ToInt32(global.rightParameter.dt.Rows[i][11]))
                        {
                            case 1:
                                //
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawDottedLine(global.rightParameter.dt, i, m, orgX1, orgY1);
                                    DrawLine(global.rightParameter.dt, i, m, orgX1, orgY1);
                                }));
                                break;
                            case 2:
                                //
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawDottedLine(global.rightParameter.dt, i, m, orgX1, orgY1);
                                    DrawPoint(global.rightParameter.dt, i, m, orgX1, orgY1);
                                }));
                                break;
                            case 31:
                                //
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawDottedLine(global.rightParameter.dt, i, m, orgX1, orgY1);
                                    DrawLine(global.rightParameter.dt, i, m, orgX1, orgY1);
                                }));
                                break;
                            case 32:
                                //
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawDottedLine36(global.rightParameter.dt, i, m, orgX1, orgY1);
                                    DrawLine(global.rightParameter.dt, i, m, orgX1, orgY1);
                                }));
                                break;
                            case 61:
                                //
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawDottedLine(global.rightParameter.dt, i, m, orgX1, orgY1);
                                    DrawLine(global.rightParameter.dt, i, m, orgX1, orgY1);
                                }));
                                break;
                            case 62:
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawLine(global.rightParameter.dt, i, m, orgX1, orgY1);
                                }));
                                break;
                            case 63:
                                //
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawDottedLine36(global.rightParameter.dt, i, m, orgX1, orgY1);
                                    DrawLine(global.rightParameter.dt, i, m, orgX1, orgY1);
                                }));
                                break;
                            case 5:
                                //
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawDottedLine(global.rightParameter.dt, i, m, orgX1, orgY1);
                                    DrawCircel(global.rightParameter.dt, i, m, orgX1, orgY1);
                                }));
                                break;
                            case 4:
                                //
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    DrawDottedLine(global.rightParameter.dt, i, m, orgX1, orgY1);
                                    DrawArc(global.rightParameter.dt, i, m, orgX1, orgY1);
                                }));
                                break;
                        }
                    }
                }
                catch
                { }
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
                    minX = -markPoint1.X - Convert.ToDouble(dt.Rows[0][3]);
                    maxX = -markPoint1.X - Convert.ToDouble(dt.Rows[0][3]);
                    minY = markPoint1.Y + Convert.ToDouble(dt.Rows[0][4]);
                    maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[0][4]);
                }
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    switch (dt.Rows[i][11])
                    {
                        case 1:
                            if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][3]) < minX)
                            {
                                minX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][3]);
                            }
                            else if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][3]) > maxX)
                            {
                                maxX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][3]);
                            }

                            if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]) < minY)
                            {
                                minY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]);
                            }
                            else if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]) > maxY)
                            {
                                maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]);
                            }

                            if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][7]) < minX)
                            {
                                minX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][7]);
                            }
                            else if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][7]) > maxX)
                            {
                                maxX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][7]);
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
                            if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][3]) < minX)
                            {
                                minX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][3]);
                            }
                            else if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][3]) > maxX)
                            {
                                maxX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][3]);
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
                            if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][3]) < minX)
                            {
                                minX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][3]);
                            }
                            else if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][3]) > maxX)
                            {
                                maxX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][3]);
                            }

                            if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]) < minY)
                            {
                                minY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]);
                            }
                            else if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]) > maxY)
                            {
                                maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]);
                            }

                            if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][7]) < minX)
                            {
                                minX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][7]);
                            }
                            else if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][7]) > maxX)
                            {
                                maxX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][7]);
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
                            if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][7]) < minX)
                            {
                                minX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][7]);
                            }
                            else if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][7]) > maxX)
                            {
                                maxX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][7]);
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
                            if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][3]) < minX)
                            {
                                minX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][3]);
                            }
                            else if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][3]) > maxX)
                            {
                                maxX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][3]);
                            }

                            if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]) < minY)
                            {
                                minY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]);
                            }
                            else if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]) > maxY)
                            {
                                maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]);
                            }

                            if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][7]) < minX)
                            {
                                minX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][7]);
                            }
                            else if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][7]) > maxX)
                            {
                                maxX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][7]);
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
                            if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][7]) < minX)
                            {
                                minX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][7]);
                            }
                            else if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][7]) > maxX)
                            {
                                maxX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][7]);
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
                            if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][7]) < minX)
                            {
                                minX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][7]);
                            }
                            else if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][7]) > maxX)
                            {
                                maxX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][7]);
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
                            if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][3]) < minX)
                            {
                                minX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][3]);
                            }
                            else if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][3]) > maxX)
                            {
                                maxX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][3]);
                            }

                            if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]) < minY)
                            {
                                minY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]);
                            }
                            else if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]) > maxY)
                            {
                                maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]);
                            }

                            if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][5]) < minX)
                            {
                                minX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][5]);
                            }
                            else if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][5]) > maxX)
                            {
                                maxX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][5]);
                            }

                            if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][6]) < minY)
                            {
                                minY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][6]);
                            }
                            else if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][6]) > maxY)
                            {
                                maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][6]);
                            }

                            if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][7]) < minX)
                            {
                                minX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][7]);
                            }
                            else if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][7]) > maxX)
                            {
                                maxX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][7]);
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
                            if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][3]) < minX)
                            {
                                minX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][3]);
                            }
                            else if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][3]) > maxX)
                            {
                                maxX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][3]);
                            }

                            if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]) < minY)
                            {
                                minY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]);
                            }
                            else if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]) > maxY)
                            {
                                maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][4]);
                            }

                            if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][5]) < minX)
                            {
                                minX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][5]);
                            }
                            else if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][5]) > maxX)
                            {
                                maxX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][5]);
                            }

                            if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][6]) < minY)
                            {
                                minY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][6]);
                            }
                            else if (markPoint1.Y + Convert.ToDouble(dt.Rows[i][6]) > maxY)
                            {
                                maxY = markPoint1.Y + Convert.ToDouble(dt.Rows[i][6]);
                            }

                            if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][7]) < minX)
                            {
                                minX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][7]);
                            }
                            else if (-markPoint1.X - Convert.ToDouble(dt.Rows[i][7]) > maxX)
                            {
                                maxX = -markPoint1.X - Convert.ToDouble(dt.Rows[i][7]);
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

        //private void DrawPath()
        //{
        //    if(MainWindow.PlatformIndex == 1)
        //    {
        //        try
        //        {
        //            double minX, minY, maxX, maxY;
        //            MinAndMaxXY(global.leftParameter.dt, out minX, out minY, out maxX, out maxY);
        //            //double viewX = maxX - minX;
        //            //double viewY = maxY - minY;
        //            float dstY = global.leftParameter.BaseMarkPoint2[0].Y - global.leftParameter.BaseMarkPoint1[0].Y;
        //            float dstX = -(global.leftParameter.BaseMarkPoint2[0].X - global.leftParameter.BaseMarkPoint1[0].X);
        //            double YPix = 0;
        //            double XPix = 0;
        //            double odX = 0;
        //            double odY = 0;
        //            double od = 0;
        //            float m = 1;

        //            if ((Math.Abs(dstX / dstY)) > 1.25)
        //            {
        //                XPix = (canvas.Width - 40) * dstX / Math.Abs(dstX);
        //                m = Math.Abs(dstX) / (float)(canvas.Width - 40);
        //                YPix = dstY / m;
        //            }
        //            else
        //            {
        //                YPix = (canvas.Height - 40) * dstY / Math.Abs(dstY);
        //                m = Math.Abs(dstY) / (float)(canvas.Height - 40);
        //                XPix = dstX / m;
        //            }
        //            double orgX = 20;
        //            double orgY = 20;
        //            if (global.leftParameter.BaseMarkPoint2[0].Y >= global.leftParameter.BaseMarkPoint1[0].Y &&
        //                -global.leftParameter.BaseMarkPoint2[0].X >= -global.leftParameter.BaseMarkPoint1[0].X)
        //            {
        //                double dminX = 0;
        //                double dmaxX = 0;
        //                minX = minX / m;
        //                if (minX < 0)
        //                    dminX = -minX;
        //                maxX = maxX / m;
        //                if (maxX > (canvas.Width - 40))
        //                    dmaxX = maxX - (canvas.Width - 40);
        //                odX = Math.Max(dminX, dmaxX);

        //                double dminY = 0;
        //                double dmaxY = 0;
        //                minY = minY / m;
        //                if (minY < 0)
        //                    dminY = -minY;
        //                maxY = maxY / m;
        //                if (maxY > (canvas.Height - 40))
        //                    dmaxY = maxY - (canvas.Height - 40);
        //                odY = Math.Max(dminY, dmaxY);

        //                od = Math.Max(odX, odY);
        //                orgX = 20 + od;
        //                orgY = 20 + od;
        //            }
        //            else if (global.leftParameter.BaseMarkPoint2[0].Y < global.leftParameter.BaseMarkPoint1[0].Y &&
        //               -global.leftParameter.BaseMarkPoint2[0].X >= -global.leftParameter.BaseMarkPoint1[0].X)
        //            {
        //                double dminX = 0;
        //                double dmaxX = 0;
        //                minX = minX / m;
        //                if (minX < 0)
        //                    dminX = -minX;
        //                maxX = maxX / m;
        //                if (maxX > (canvas.Width - 40))
        //                    dmaxX = maxX - (canvas.Width - 40);
        //                odX = Math.Max(dminX, dmaxX);

        //                double dminY = 0;
        //                double dmaxY = 0;
        //                minY = minY / m;
        //                if (minY < -(canvas.Height - 40))
        //                    dminY = -(canvas.Height - 40) - minY;
        //                maxY = maxY / m;
        //                if (maxY > 0)
        //                    dmaxY = maxY;
        //                odY = Math.Max(dminY, dmaxY);

        //                od = Math.Max(odX, odY);

        //                orgX = 20 + od;
        //                orgY = canvas.Height - 20 - od;
        //            }
        //            else if (global.leftParameter.BaseMarkPoint2[0].Y < global.leftParameter.BaseMarkPoint1[0].Y &&
        //                -global.leftParameter.BaseMarkPoint2[0].X < -global.leftParameter.BaseMarkPoint1[0].X)
        //            {
        //                double dminX = 0;
        //                double dmaxX = 0;
        //                minX = minX / m;
        //                if (minX < -(canvas.Width - 40))
        //                    dminX = -(canvas.Width - 40) - minX;
        //                maxX = maxX / m;
        //                if (maxX > 0)
        //                    dmaxX = maxX;
        //                odX = Math.Max(dminX, dmaxX);

        //                double dminY = 0;
        //                double dmaxY = 0;
        //                minY = minY / m;
        //                if (minY < -(canvas.Height - 40))
        //                    dminY = -(canvas.Height - 40) - minY;
        //                maxY = maxY / m;
        //                if (maxY > 0)
        //                    dmaxY = maxY;
        //                odY = Math.Max(dminY, dmaxY);

        //                od = Math.Max(odX, odY);
        //                orgX = canvas.Width - 20 - od;
        //                orgY = canvas.Height - 20 - od;
        //            }
        //            else if (global.leftParameter.BaseMarkPoint2[0].Y >= global.leftParameter.BaseMarkPoint1[0].Y &&
        //                -global.leftParameter.BaseMarkPoint2[0].X < -global.leftParameter.BaseMarkPoint1[0].X)
        //            {
        //                double dminX = 0;
        //                double dmaxX = 0;
        //                minX = minX / m;
        //                if (minX < -(canvas.Width - 40))
        //                    dminX = -(canvas.Width - 40) - minX;
        //                maxX = maxX / m;
        //                if (maxX > 0)
        //                    dmaxX = maxX;
        //                odX = Math.Max(dminX, dmaxX);

        //                double dminY = 0;
        //                double dmaxY = 0;
        //                minY = minY / m;
        //                if (minY < 0)
        //                    dminY = -minY;
        //                maxY = maxY / m;
        //                if (maxY > (canvas.Height - 40))
        //                    dmaxY = maxY - (canvas.Height - 40);
        //                odY = Math.Max(dminY, dmaxY);

        //                od = Math.Max(odX, odY);

        //                orgX = canvas.Width - 20 - od;
        //                orgY = 20 + od;
        //            }

        //            if ((Math.Abs(dstX / dstY)) > 1.25)
        //            {
        //                XPix = (canvas.Width - ((20 + od) * 2)) * dstX / Math.Abs(dstX);
        //                m = Math.Abs(dstX) / (float)(canvas.Width - ((20 + od) * 2));
        //                YPix = dstY / m;
        //            }
        //            else
        //            {
        //                YPix = (canvas.Height - ((20 + od) * 2)) * dstY / Math.Abs(dstY);
        //                m = Math.Abs(dstY) / (float)(canvas.Height - ((20 + od) * 2));
        //                XPix = dstX / m;
        //            }

        //            DrawMark(orgX, orgY);

        //            DrawMark(XPix + orgX, YPix + orgY);
        //            for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
        //            {
        //                switch (Convert.ToInt32(global.leftParameter.dt.Rows[i][11]))
        //                {
        //                    case 1:
        //                        DrawDottedLine(global.leftParameter.dt, i, m, orgX, orgY);
        //                        DrawLine(global.leftParameter.dt, i, m, orgX, orgY);
        //                        break;
        //                    case 2:
        //                        DrawDottedLine(global.leftParameter.dt, i, m, orgX, orgY);
        //                        DrawPoint(global.leftParameter.dt, i, m, orgX, orgY);
        //                        break;
        //                    case 31:
        //                        DrawDottedLine(global.leftParameter.dt, i, m, orgX, orgY);
        //                        DrawLine(global.leftParameter.dt, i, m, orgX, orgY);
        //                        break;
        //                    case 32:
        //                        DrawDottedLine36(global.leftParameter.dt, i, m, orgX, orgY);
        //                        DrawLine(global.leftParameter.dt, i, m, orgX, orgY);
        //                        break;
        //                    case 61:
        //                        DrawDottedLine(global.leftParameter.dt, i, m, orgX, orgY);
        //                        DrawLine(global.leftParameter.dt, i, m, orgX, orgY);
        //                        break;
        //                    case 62:
        //                        DrawLine(global.leftParameter.dt, i, m, orgX, orgY);
        //                        break;
        //                    case 63:
        //                        DrawDottedLine36(global.leftParameter.dt, i, m, orgX, orgY);
        //                        DrawLine(global.leftParameter.dt, i, m, orgX, orgY);
        //                        break;
        //                    case 5:
        //                        DrawDottedLine(global.leftParameter.dt, i, m, orgX, orgY);
        //                        DrawCircel(global.leftParameter.dt, i, m, orgX, orgY);
        //                        break;
        //                    case 4:
        //                        DrawDottedLine(global.leftParameter.dt, i, m, orgX, orgY);
        //                        DrawArc(global.leftParameter.dt, i, m, orgX, orgY);
        //                        break;
        //                }
        //            }
        //        }
        //        catch
        //        { }
        //    }
        //    else if (MainWindow.PlatformIndex == 2)
        //    {
        //        try
        //        {
        //            double minX, minY, maxX, maxY;
        //            MinAndMaxXY(global.rightParameter.dt, out minX, out minY, out maxX, out maxY);
        //            //double viewX = maxX - minX;
        //            //double viewY = maxY - minY;
        //            float dstY = global.rightParameter.BaseMarkPoint2[0].Y - global.rightParameter.BaseMarkPoint1[0].Y;
        //            float dstX = -(global.rightParameter.BaseMarkPoint2[0].X - global.rightParameter.BaseMarkPoint1[0].X);
        //            double YPix = 0;
        //            double XPix = 0;
        //            double odX = 0;
        //            double odY = 0;
        //            double od = 0;
        //            float m = 1;

        //            if ((Math.Abs(dstX / dstY)) > 1.25)
        //            {
        //                XPix = (canvas.Width - 40) * dstX / Math.Abs(dstX);
        //                m = Math.Abs(dstX) / (float)(canvas.Width - 40);
        //                YPix = dstY / m;
        //            }
        //            else
        //            {
        //                YPix = (canvas.Height - 40) * dstY / Math.Abs(dstY);
        //                m = Math.Abs(dstY) / (float)(canvas.Height - 40);
        //                XPix = dstX / m;
        //            }
        //            double orgX = 20;
        //            double orgY = 20;
        //            if (global.rightParameter.BaseMarkPoint2[0].Y >= global.rightParameter.BaseMarkPoint1[0].Y &&
        //                -global.rightParameter.BaseMarkPoint2[0].X >= -global.rightParameter.BaseMarkPoint1[0].X)
        //            {
        //                double dminX = 0;
        //                double dmaxX = 0;
        //                minX = minX / m;
        //                if (minX < 0)
        //                    dminX = -minX;
        //                maxX = maxX / m;
        //                if (maxX > (canvas.Width - 40))
        //                    dmaxX = maxX - (canvas.Width - 40);
        //                odX = Math.Max(dminX, dmaxX);

        //                double dminY = 0;
        //                double dmaxY = 0;
        //                minY = minY / m;
        //                if (minY < 0)
        //                    dminY = -minY;
        //                maxY = maxY / m;
        //                if (maxY > (canvas.Height - 40))
        //                    dmaxY = maxY - (canvas.Height - 40);
        //                odY = Math.Max(dminY, dmaxY);

        //                od = Math.Max(odX, odY);
        //                orgX = 20 + od;
        //                orgY = 20 + od;
        //            }
        //            else if (global.rightParameter.BaseMarkPoint2[0].Y < global.rightParameter.BaseMarkPoint1[0].Y &&
        //               -global.rightParameter.BaseMarkPoint2[0].X >= -global.rightParameter.BaseMarkPoint1[0].X)
        //            {
        //                double dminX = 0;
        //                double dmaxX = 0;
        //                minX = minX / m;
        //                if (minX < 0)
        //                    dminX = -minX;
        //                maxX = maxX / m;
        //                if (maxX > (canvas.Width - 40))
        //                    dmaxX = maxX - (canvas.Width - 40);
        //                odX = Math.Max(dminX, dmaxX);

        //                double dminY = 0;
        //                double dmaxY = 0;
        //                minY = minY / m;
        //                if (minY < -(canvas.Height - 40))
        //                    dminY = -(canvas.Height - 40) - minY;
        //                maxY = maxY / m;
        //                if (maxY > 0)
        //                    dmaxY = maxY;
        //                odY = Math.Max(dminY, dmaxY);

        //                od = Math.Max(odX, odY);

        //                orgX = 20 + od;
        //                orgY = canvas.Height - 20 - od;
        //            }
        //            else if (global.rightParameter.BaseMarkPoint2[0].Y < global.rightParameter.BaseMarkPoint1[0].Y &&
        //                -global.rightParameter.BaseMarkPoint2[0].X < -global.rightParameter.BaseMarkPoint1[0].X)
        //            {
        //                double dminX = 0;
        //                double dmaxX = 0;
        //                minX = minX / m;
        //                if (minX < -(canvas.Width - 40))
        //                    dminX = -(canvas.Width - 40) - minX;
        //                maxX = maxX / m;
        //                if (maxX > 0)
        //                    dmaxX = maxX;
        //                odX = Math.Max(dminX, dmaxX);

        //                double dminY = 0;
        //                double dmaxY = 0;
        //                minY = minY / m;
        //                if (minY < -(canvas.Height - 40))
        //                    dminY = -(canvas.Height - 40) - minY;
        //                maxY = maxY / m;
        //                if (maxY > 0)
        //                    dmaxY = maxY;
        //                odY = Math.Max(dminY, dmaxY);

        //                od = Math.Max(odX, odY);
        //                orgX = canvas.Width - 20 - od;
        //                orgY = canvas.Height - 20 - od;
        //            }
        //            else if (global.rightParameter.BaseMarkPoint2[0].Y >= global.rightParameter.BaseMarkPoint1[0].Y &&
        //                -global.rightParameter.BaseMarkPoint2[0].X < -global.rightParameter.BaseMarkPoint1[0].X)
        //            {
        //                double dminX = 0;
        //                double dmaxX = 0;
        //                minX = minX / m;
        //                if (minX < -(canvas.Width - 40))
        //                    dminX = -(canvas.Width - 40) - minX;
        //                maxX = maxX / m;
        //                if (maxX > 0)
        //                    dmaxX = maxX;
        //                odX = Math.Max(dminX, dmaxX);

        //                double dminY = 0;
        //                double dmaxY = 0;
        //                minY = minY / m;
        //                if (minY < 0)
        //                    dminY = -minY;
        //                maxY = maxY / m;
        //                if (maxY > (canvas.Height - 40))
        //                    dmaxY = maxY - (canvas.Height - 40);
        //                odY = Math.Max(dminY, dmaxY);

        //                od = Math.Max(odX, odY);

        //                orgX = canvas.Width - 20 - od;
        //                orgY = 20 + od;
        //            }

        //            if ((Math.Abs(dstX / dstY)) > 1.25)
        //            {
        //                XPix = (canvas.Width - ((20 + od)*2)) * dstX / Math.Abs(dstX);
        //                m = Math.Abs(dstX) / (float)(canvas.Width - ((20 + od) * 2));
        //                YPix = dstY / m;
        //            }
        //            else
        //            {
        //                YPix = (canvas.Height - ((20 + od) * 2)) * dstY / Math.Abs(dstY);
        //                m = Math.Abs(dstY) / (float)(canvas.Height - ((20 + od) * 2));
        //                XPix = dstX / m;
        //            }

        //            DrawMark(orgX, orgY);

        //            DrawMark(XPix + orgX, YPix + orgY);
        //            for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
        //            {
        //                switch(Convert.ToInt32(global.rightParameter.dt.Rows[i][11]))
        //                {
        //                    case 1:
        //                        DrawDottedLine(global.rightParameter.dt, i, m,orgX,orgY);
        //                        DrawLine(global.rightParameter.dt, i, m, orgX, orgY);
        //                        break;
        //                    case 2:
        //                        DrawDottedLine(global.rightParameter.dt, i, m, orgX, orgY);
        //                        DrawPoint(global.rightParameter.dt, i, m, orgX, orgY);
        //                        break;
        //                    case 31:
        //                        DrawDottedLine(global.rightParameter.dt, i, m, orgX, orgY);
        //                        DrawLine(global.rightParameter.dt, i, m, orgX, orgY);
        //                        break;
        //                    case 32:
        //                        DrawDottedLine36(global.rightParameter.dt, i, m, orgX, orgY);
        //                        DrawLine(global.rightParameter.dt, i, m, orgX, orgY);
        //                        break;
        //                    case 61:
        //                        DrawDottedLine(global.rightParameter.dt, i, m, orgX, orgY);
        //                        DrawLine(global.rightParameter.dt, i, m, orgX, orgY);
        //                        break;
        //                    case 62:
        //                        DrawLine(global.rightParameter.dt, i, m, orgX, orgY);
        //                        break;
        //                    case 63:
        //                        DrawDottedLine36(global.rightParameter.dt, i, m, orgX, orgY);
        //                        DrawLine(global.rightParameter.dt, i, m, orgX, orgY);
        //                        break;
        //                    case 5:
        //                        DrawDottedLine(global.rightParameter.dt, i, m, orgX, orgY);
        //                        DrawCircel(global.rightParameter.dt, i, m, orgX, orgY);
        //                        break;
        //                    case 4:
        //                        DrawDottedLine(global.rightParameter.dt, i, m, orgX, orgY);
        //                        DrawArc(global.rightParameter.dt, i, m, orgX, orgY);
        //                        break;
        //                }
        //            }
        //        }
        //        catch
        //        { }
        //    }
        //}

        //public void MinAndMaxXY(DataTable dt,out double minX, out double minY, out double maxX, out double maxY)
        //{
        //    minX = 0;
        //    maxX = 0;
        //    minY = 0;
        //    maxY = 0;
        //    try
        //    {
        //        if(dt.Rows.Count > 0)
        //        {
        //            minX = -Convert.ToDouble(dt.Rows[0][3]);
        //            maxX = -Convert.ToDouble(dt.Rows[0][3]);
        //            minY = Convert.ToDouble(dt.Rows[0][4]);
        //            maxY = Convert.ToDouble(dt.Rows[0][4]);
        //        }
        //        for (int i = 0; i < dt.Rows.Count; i++)
        //        {
        //            switch (dt.Rows[i][11])
        //            {
        //                case 1:
        //                    if(-Convert.ToDouble(dt.Rows[i][3]) < minX)
        //                    {
        //                        minX = -Convert.ToDouble(dt.Rows[i][3]);
        //                    }
        //                    else if(-Convert.ToDouble(dt.Rows[i][3]) > maxX)
        //                    {
        //                        maxX = -Convert.ToDouble(dt.Rows[i][3]);
        //                    }

        //                    if (Convert.ToDouble(dt.Rows[i][4]) < minY)
        //                    {
        //                        minY = Convert.ToDouble(dt.Rows[i][4]);
        //                    }
        //                    else if (Convert.ToDouble(dt.Rows[i][4]) > maxY)
        //                    {
        //                        maxY = Convert.ToDouble(dt.Rows[i][4]);
        //                    }

        //                    if (-Convert.ToDouble(dt.Rows[i][7]) < minX)
        //                    {
        //                        minX = -Convert.ToDouble(dt.Rows[i][7]);
        //                    }
        //                    else if (-Convert.ToDouble(dt.Rows[i][7]) > maxX)
        //                    {
        //                        maxX = -Convert.ToDouble(dt.Rows[i][7]);
        //                    }

        //                    if (Convert.ToDouble(dt.Rows[i][8]) < minY)
        //                    {
        //                        minY = Convert.ToDouble(dt.Rows[i][8]);
        //                    }
        //                    else if (Convert.ToDouble(dt.Rows[i][8]) > maxY)
        //                    {
        //                        maxY = Convert.ToDouble(dt.Rows[i][8]);
        //                    }
        //                    break;
        //                case 2:
        //                    if (-Convert.ToDouble(dt.Rows[i][3]) < minX)
        //                    {
        //                        minX = -Convert.ToDouble(dt.Rows[i][3]);
        //                    }
        //                    else if (-Convert.ToDouble(dt.Rows[i][3]) > maxX)
        //                    {
        //                        maxX = -Convert.ToDouble(dt.Rows[i][3]);
        //                    }

        //                    if (Convert.ToDouble(dt.Rows[i][4]) < minY)
        //                    {
        //                        minY = Convert.ToDouble(dt.Rows[i][4]);
        //                    }
        //                    else if (Convert.ToDouble(dt.Rows[i][4]) > maxY)
        //                    {
        //                        maxY = Convert.ToDouble(dt.Rows[i][4]);
        //                    }
        //                    break;
        //                case 31:
        //                    if (-Convert.ToDouble(dt.Rows[i][3]) < minX)
        //                    {
        //                        minX = -Convert.ToDouble(dt.Rows[i][3]);
        //                    }
        //                    else if (-Convert.ToDouble(dt.Rows[i][3]) > maxX)
        //                    {
        //                        maxX = -Convert.ToDouble(dt.Rows[i][3]);
        //                    }

        //                    if (Convert.ToDouble(dt.Rows[i][4]) < minY)
        //                    {
        //                        minY = Convert.ToDouble(dt.Rows[i][4]);
        //                    }
        //                    else if (Convert.ToDouble(dt.Rows[i][4]) > maxY)
        //                    {
        //                        maxY = Convert.ToDouble(dt.Rows[i][4]);
        //                    }

        //                    if (-Convert.ToDouble(dt.Rows[i][7]) < minX)
        //                    {
        //                        minX = -Convert.ToDouble(dt.Rows[i][7]);
        //                    }
        //                    else if (-Convert.ToDouble(dt.Rows[i][7]) > maxX)
        //                    {
        //                        maxX = -Convert.ToDouble(dt.Rows[i][7]);
        //                    }

        //                    if (Convert.ToDouble(dt.Rows[i][8]) < minY)
        //                    {
        //                        minY = Convert.ToDouble(dt.Rows[i][8]);
        //                    }
        //                    else if (Convert.ToDouble(dt.Rows[i][8]) > maxY)
        //                    {
        //                        maxY = Convert.ToDouble(dt.Rows[i][8]);
        //                    }
        //                    break;
        //                case 32:
        //                    if (-Convert.ToDouble(dt.Rows[i][7]) < minX)
        //                    {
        //                        minX = -Convert.ToDouble(dt.Rows[i][7]);
        //                    }
        //                    else if (-Convert.ToDouble(dt.Rows[i][7]) > maxX)
        //                    {
        //                        maxX = -Convert.ToDouble(dt.Rows[i][7]);
        //                    }

        //                    if (Convert.ToDouble(dt.Rows[i][8]) < minY)
        //                    {
        //                        minY = Convert.ToDouble(dt.Rows[i][8]);
        //                    }
        //                    else if (Convert.ToDouble(dt.Rows[i][8]) > maxY)
        //                    {
        //                        maxY = Convert.ToDouble(dt.Rows[i][8]);
        //                    }
        //                    break;
        //                case 61:
        //                    if (-Convert.ToDouble(dt.Rows[i][3]) < minX)
        //                    {
        //                        minX = -Convert.ToDouble(dt.Rows[i][3]);
        //                    }
        //                    else if (-Convert.ToDouble(dt.Rows[i][3]) > maxX)
        //                    {
        //                        maxX = -Convert.ToDouble(dt.Rows[i][3]);
        //                    }

        //                    if (Convert.ToDouble(dt.Rows[i][4]) < minY)
        //                    {
        //                        minY = Convert.ToDouble(dt.Rows[i][4]);
        //                    }
        //                    else if (Convert.ToDouble(dt.Rows[i][4]) > maxY)
        //                    {
        //                        maxY = Convert.ToDouble(dt.Rows[i][4]);
        //                    }

        //                    if (-Convert.ToDouble(dt.Rows[i][7]) < minX)
        //                    {
        //                        minX = -Convert.ToDouble(dt.Rows[i][7]);
        //                    }
        //                    else if (-Convert.ToDouble(dt.Rows[i][7]) > maxX)
        //                    {
        //                        maxX =- Convert.ToDouble(dt.Rows[i][7]);
        //                    }

        //                    if (Convert.ToDouble(dt.Rows[i][8]) < minY)
        //                    {
        //                        minY = Convert.ToDouble(dt.Rows[i][8]);
        //                    }
        //                    else if (Convert.ToDouble(dt.Rows[i][8]) > maxY)
        //                    {
        //                        maxY = Convert.ToDouble(dt.Rows[i][8]);
        //                    }
        //                    break;
        //                case 62:
        //                    if (-Convert.ToDouble(dt.Rows[i][7]) < minX)
        //                    {
        //                        minX = -Convert.ToDouble(dt.Rows[i][7]);
        //                    }
        //                    else if (-Convert.ToDouble(dt.Rows[i][7]) > maxX)
        //                    {
        //                        maxX = -Convert.ToDouble(dt.Rows[i][7]);
        //                    }

        //                    if (Convert.ToDouble(dt.Rows[i][8]) < minY)
        //                    {
        //                        minY = Convert.ToDouble(dt.Rows[i][8]);
        //                    }
        //                    else if (Convert.ToDouble(dt.Rows[i][8]) > maxY)
        //                    {
        //                        maxY = Convert.ToDouble(dt.Rows[i][8]);
        //                    }
        //                    break;
        //                case 63:
        //                    if (-Convert.ToDouble(dt.Rows[i][7]) < minX)
        //                    {
        //                        minX = -Convert.ToDouble(dt.Rows[i][7]);
        //                    }
        //                    else if (-Convert.ToDouble(dt.Rows[i][7]) > maxX)
        //                    {
        //                        maxX = -Convert.ToDouble(dt.Rows[i][7]);
        //                    }

        //                    if (Convert.ToDouble(dt.Rows[i][8]) < minY)
        //                    {
        //                        minY = Convert.ToDouble(dt.Rows[i][8]);
        //                    }
        //                    else if (Convert.ToDouble(dt.Rows[i][8]) > maxY)
        //                    {
        //                        maxY = Convert.ToDouble(dt.Rows[i][8]);
        //                    }
        //                    break;
        //                case 5:
        //                    if (-Convert.ToDouble(dt.Rows[i][3]) < minX)
        //                    {
        //                        minX = -Convert.ToDouble(dt.Rows[i][3]);
        //                    }
        //                    else if (-Convert.ToDouble(dt.Rows[i][3]) > maxX)
        //                    {
        //                        maxX = -Convert.ToDouble(dt.Rows[i][3]);
        //                    }

        //                    if (Convert.ToDouble(dt.Rows[i][4]) < minY)
        //                    {
        //                        minY = Convert.ToDouble(dt.Rows[i][4]);
        //                    }
        //                    else if (Convert.ToDouble(dt.Rows[i][4]) > maxY)
        //                    {
        //                        maxY = Convert.ToDouble(dt.Rows[i][4]);
        //                    }

        //                    if (-Convert.ToDouble(dt.Rows[i][5]) < minX)
        //                    {
        //                        minX = -Convert.ToDouble(dt.Rows[i][5]);
        //                    }
        //                    else if (-Convert.ToDouble(dt.Rows[i][5]) > maxX)
        //                    {
        //                        maxX = -Convert.ToDouble(dt.Rows[i][5]);
        //                    }

        //                    if (Convert.ToDouble(dt.Rows[i][6]) < minY)
        //                    {
        //                        minY = Convert.ToDouble(dt.Rows[i][6]);
        //                    }
        //                    else if (Convert.ToDouble(dt.Rows[i][6]) > maxY)
        //                    {
        //                        maxY = Convert.ToDouble(dt.Rows[i][6]);
        //                    }

        //                    if (-Convert.ToDouble(dt.Rows[i][7]) < minX)
        //                    {
        //                        minX = -Convert.ToDouble(dt.Rows[i][7]);
        //                    }
        //                    else if (-Convert.ToDouble(dt.Rows[i][7]) > maxX)
        //                    {
        //                        maxX = -Convert.ToDouble(dt.Rows[i][7]);
        //                    }

        //                    if (Convert.ToDouble(dt.Rows[i][8]) < minY)
        //                    {
        //                        minY = Convert.ToDouble(dt.Rows[i][8]);
        //                    }
        //                    else if (Convert.ToDouble(dt.Rows[i][8]) > maxY)
        //                    {
        //                        maxY = Convert.ToDouble(dt.Rows[i][8]);
        //                    }
        //                    break;
        //                case 4:
        //                    if (-Convert.ToDouble(dt.Rows[i][3]) < minX)
        //                    {
        //                        minX = -Convert.ToDouble(dt.Rows[i][3]);
        //                    }
        //                    else if (-Convert.ToDouble(dt.Rows[i][3]) > maxX)
        //                    {
        //                        maxX = -Convert.ToDouble(dt.Rows[i][3]);
        //                    }

        //                    if (Convert.ToDouble(dt.Rows[i][4]) < minY)
        //                    {
        //                        minY = Convert.ToDouble(dt.Rows[i][4]);
        //                    }
        //                    else if (Convert.ToDouble(dt.Rows[i][4]) > maxY)
        //                    {
        //                        maxY = Convert.ToDouble(dt.Rows[i][4]);
        //                    }

        //                    if (-Convert.ToDouble(dt.Rows[i][5]) < minX)
        //                    {
        //                        minX = -Convert.ToDouble(dt.Rows[i][5]);
        //                    }
        //                    else if (-Convert.ToDouble(dt.Rows[i][5]) > maxX)
        //                    {
        //                        maxX = -Convert.ToDouble(dt.Rows[i][5]);
        //                    }

        //                    if (Convert.ToDouble(dt.Rows[i][6]) < minY)
        //                    {
        //                        minY = Convert.ToDouble(dt.Rows[i][6]);
        //                    }
        //                    else if (Convert.ToDouble(dt.Rows[i][6]) > maxY)
        //                    {
        //                        maxY = Convert.ToDouble(dt.Rows[i][6]);
        //                    }

        //                    if (-Convert.ToDouble(dt.Rows[i][7]) < minX)
        //                    {
        //                        minX = -Convert.ToDouble(dt.Rows[i][7]);
        //                    }
        //                    else if (-Convert.ToDouble(dt.Rows[i][7]) > maxX)
        //                    {
        //                        maxX = -Convert.ToDouble(dt.Rows[i][7]);
        //                    }

        //                    if (Convert.ToDouble(dt.Rows[i][8]) < minY)
        //                    {
        //                        minY = Convert.ToDouble(dt.Rows[i][8]);
        //                    }
        //                    else if (Convert.ToDouble(dt.Rows[i][8]) > maxY)
        //                    {
        //                        maxY = Convert.ToDouble(dt.Rows[i][8]);
        //                    }
        //                    break;
        //            }
        //        }
        //    }
        //    catch
        //    { }
        //}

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
                line1.X1 = orgX - Convert.ToDouble(dt.Rows[i][3]) / m;
                line1.X2 = orgX - Convert.ToDouble(dt.Rows[i][7]) / m;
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
                pt1.X = (float)(orgX - Convert.ToDouble(dt.Rows[i][3]) / m);
                pt1.Y = (float)(orgY + Convert.ToDouble(dt.Rows[i][4]) / m);
                pt2.X = (float)(orgX - Convert.ToDouble(dt.Rows[i][5]) / m);
                pt2.Y = (float)(orgY + Convert.ToDouble(dt.Rows[i][6]) / m);
                pt3.X = (float)(orgX - Convert.ToDouble(dt.Rows[i][7]) / m);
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
                //椭圆对象相对于父容器对象Canvas的位置，左边距、上边距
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
                pt51.X = (float)(orgX - Convert.ToDouble(dt.Rows[i][3]) / m);
                pt51.Y = (float)(orgY + Convert.ToDouble(dt.Rows[i][4]) / m);
                pt52.X = (float)(orgX - Convert.ToDouble(dt.Rows[i][5]) / m);
                pt52.Y = (float)(orgY + Convert.ToDouble(dt.Rows[i][6]) / m);
                pt53.X = (float)(orgX - Convert.ToDouble(dt.Rows[i][7]) / m);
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
                //椭圆对象相对于父容器对象Canvas的位置，左边距、上边距
                Canvas.SetLeft(ellipse, orgX - Convert.ToDouble(dt.Rows[i][3]) / m - 2);
                Canvas.SetTop(ellipse, orgY + Convert.ToDouble(dt.Rows[i][4]) / m - 2);
                ellipse.Name = "ellipse2";
                canvas.Children.Add(ellipse);
                TextBlock textBlock = new TextBlock();
                textBlock.Name = "textBlock1";
                textBlock.Foreground = System.Windows.Media.Brushes.Blue;
                textBlock.Text = (i + 1).ToString();
                Canvas.SetLeft(textBlock, orgX - Convert.ToDouble(dt.Rows[i][3]) / m - 2);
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
                    line0.X1 = orgX - Convert.ToDouble(dt.Rows[i][3]) / m;

                    line0.Y1 = orgY + Convert.ToDouble(dt.Rows[i][4]) / m;

                    if (Convert.ToInt32(dt.Rows[i - 1][11]) == 2)
                    {
                        line0.X2 = orgX - Convert.ToDouble(dt.Rows[i - 1][3]) / m;
                        line0.Y2 = orgY + Convert.ToDouble(dt.Rows[i - 1][4]) / m;
                    }
                    else
                    {
                        line0.X2 = orgX - Convert.ToDouble(dt.Rows[i - 1][7]) / m;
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
                    line0.X1 = orgX - Convert.ToDouble(dt.Rows[i][3]) / m;

                    line0.Y1 = orgY + Convert.ToDouble(dt.Rows[i][4]) / m;

                    if (Convert.ToInt32(dt.Rows[i - 1][11]) == 2)
                    {
                        line0.X2 = orgX - Convert.ToDouble(dt.Rows[i - 1][3]) / m;
                        line0.Y2 = orgY + Convert.ToDouble(dt.Rows[i - 1][4]) / m;
                    }
                    else
                    {
                        line0.X2 = orgX - Convert.ToDouble(dt.Rows[i - 1][7]) / m;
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
                        line01.X1 = orgX - Convert.ToDouble(dt.Rows[i][3]) / m;
                        line01.Y1 = orgY + Convert.ToDouble(dt.Rows[i][4]) / m;
                    }
                    else
                    {
                        line01.X1 = orgX - Convert.ToDouble(dt.Rows[i][7]) / m;
                        line01.Y1 = orgY + Convert.ToDouble(dt.Rows[i][8]) / m;
                    }

                    line01.X2 = orgX - Convert.ToDouble(dt.Rows[0][3]) / m;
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

        //public void CalculateCicular(PointF px1, PointF px2, PointF px3, out float X, out float Y, out float R)
        //{
        //    float x1, y1, x2, y2, x3, y3;
        //    float a, b, c, g, e, f;
        //    x1 = px1.X;
        //    y1 = px1.Y;
        //    x2 = px2.X;
        //    y2 = px2.Y;
        //    x3 = px3.X;
        //    y3 = px3.Y;
        //    e = 2 * (x2 - x1);
        //    f = 2 * (y2 - y1);
        //    g = x2 * x2 - x1 * x1 + y2 * y2 - y1 * y1;
        //    a = 2 * (x3 - x2);
        //    b = 2 * (y3 - y2);
        //    c = x3 * x3 - x2 * x2 + y3 * y3 - y2 * y2;
        //    X = (g * b - c * f) / (e * b - a * f);
        //    Y = (a * g - c * e) / (a * f - b * e);
        //    R = (float)Math.Sqrt((X - x1) * (X - x1) + (Y - y1) * (Y - y1));
        //}

        private void DeletePath()
        {
            if (MainWindow.PlatformIndex == 1 || MainWindow.PlatformIndex == 2)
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
                    }
                }
                catch
                { }
            }
        }

        int status6 = 1;
        private void Btn_Program6_Click(object sender, RoutedEventArgs e)
        {
            Btn_Program6.Focusable = false;
            if (status6 == 1)
            {
                status6 = 2;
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
                USTEP = 200;
                uRun = false;
            }
        }

        private void UpdatePathThreadFun()
        {
            int nAxis = global.systemParameter.iAxisX;
            int runstate = 0;
            float curpos = 0;
            float curpos1 = 0;
            string msg = "";
            PathIndex = 0;
            PointF curPointF0 = new PointF();
            PointF curPointF1 = new PointF();
            PointF curPointF = new PointF();
            uRun = true;
            USTEP = 0;
            while (uRun)
            {
                switch (USTEP)
                {
                    case 0:
                        MoveToCameraFocalDistance(true);
                        USTEP = 1;
                        break;
                    case 1:
                        nAxis = global.systemParameter.iAxisZ;
                        runstate = 0;
                        curpos = 0;
                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, nAxis, ref runstate);
                        zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                        //zmcaux.ZAux_Direct_GetVpSpeed(global.motion.Handle, nAxis, ref curspeed);
                        if (runstate != 0)
                        {
                            float dst = 0;
                            if (MainWindow.PlatformIndex == 1)
                                dst = global.leftParameter.CameraFocalDistance;
                            else if (MainWindow.PlatformIndex == 2)
                                dst = global.rightParameter.CameraFocalDistance;
                            if (curpos > dst - 0.1 && curpos < dst + 0.1)
                            {
                                USTEP = 2;
                            }
                            else
                            {
                                msg = "Z轴没有移动到焦点位置！";
                                USTEP = 100;
                            }
                        }
                        break;
                    case 2:
                        try
                        {
                            if (MainWindow.PlatformIndex == 1)
                            {
                                if (PathIndex >= global.leftParameter.dt.Rows.Count)
                                {
                                    PathIndex = 0;
                                }
                                if (global.motion.Handle != (IntPtr)0)
                                {
                                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY1, 1);        //轴类型 脉冲轴
                                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY1, global.systemParameter.Units_Y1);          //脉冲当量 一 脉冲为单位
                                    int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY1 };
                                    PointF pointF = new PointF();
                                    pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][3].ToString());
                                    pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][4].ToString());
                                    curPointF.X = global.leftParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                    curPointF.Y = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                    float[] poslist = { curPointF.X, curPointF.Y };
                                    zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                    //插补运动使用的是主轴参数，及BASE的第一个轴
                                    zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                    zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                    zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                    zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                                }
                                else
                                {
                                    //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                    msg = "控制器链接失败，请检测IP地址!";
                                    USTEP = 100;
                                    break;
                                }
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                if (PathIndex >= global.rightParameter.dt.Rows.Count)
                                {
                                    PathIndex = 0;
                                }
                                if (global.motion.Handle != (IntPtr)0)
                                {
                                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY2, 1);        //轴类型 脉冲轴
                                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY2, global.systemParameter.Units_Y2);          //脉冲当量 一 脉冲为单位
                                    int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY2 };
                                    PointF pointF = new PointF();
                                    pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][3].ToString());
                                    pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][4].ToString());
                                    curPointF.X = global.rightParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                    curPointF.Y = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                    float[] poslist = { curPointF.X, curPointF.Y };
                                    zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                    //插补运动使用的是主轴参数，及BASE的第一个轴
                                    zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                    zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                    zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                    zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                                }
                                else
                                {
                                    //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                    msg = "控制器链接失败，请检测IP地址!";
                                    USTEP = 100;
                                    break;
                                }
                            }
                        }
                        catch { }

                        USTEP = 3;
                        break;
                    case 3:

                        runstate = 0;
                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, global.systemParameter.iAxisX, ref runstate);
                        if (runstate != 0)
                        {
                            float[] curpos2 = new float[2];
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisX, ref curpos2[0]);
                            if (MainWindow.PlatformIndex == 1)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY1, ref curpos2[1]);
                                if (curpos2[0] > curPointF.X - 0.1 &&
                                    curpos2[0] < curPointF.X + 0.1 &&
                                    curpos2[1] > curPointF.Y - 0.1 &&
                                    curpos2[1] < curPointF.Y + 0.1)
                                {
                                    //Thread.Sleep((int)(global.leftParameter.SimulatedStopTime * 1000));
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        //object item = this.RightDataGrid.Items[PathIndex];
                                        //this.RightDataGrid.SelectedItem = item;
                                        //this.RightDataGrid.ScrollIntoView(item);
                                        MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 3);
                                    }));
                                    USTEP = 4;
                                    //sRun = false;
                                }
                                else
                                {
                                    msg = "XY1轴移动不到位";
                                    USTEP = 100;
                                }
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY2, ref curpos2[1]);
                                if (curpos2[0] > curPointF.X - 0.1 &&
                                    curpos2[0] < curPointF.X + 0.1 &&
                                    curpos2[1] > curPointF.Y - 0.1 &&
                                    curpos2[1] < curPointF.Y + 0.1)
                                {
                                    //Thread.Sleep((int)(global.rightParameter.SimulatedStopTime * 1000));
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        //object item = this.RightDataGrid.Items[PathIndex];
                                        //this.RightDataGrid.SelectedItem = item;
                                        //this.RightDataGrid.ScrollIntoView(item);
                                        MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 3);
                                    }));
                                    USTEP = 4;
                                    //sRun = false;
                                }
                                else
                                {
                                    msg = "XY2轴移动不到位";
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
                            nAxis = global.systemParameter.iAxisX;
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos0);
                            global.leftParameter.dt.Rows[PathIndex][3] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                            nAxis = global.systemParameter.iAxisY1;
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos0);
                            global.leftParameter.dt.Rows[PathIndex][4] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                            Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.mainWindow.RefreshDataGridFun();
                            }));
                            USTEP = 5;
                        }
                        else if (global.rightParameter.KeySt == 1)
                        {
                            global.rightParameter.KeySt = -1;
                            nAxis = global.systemParameter.iAxisX;
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos0);
                            global.rightParameter.dt.Rows[PathIndex][3] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                            nAxis = global.systemParameter.iAxisY2;
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos0);
                            global.rightParameter.dt.Rows[PathIndex][4] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                            Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.mainWindow.RefreshDataGridFun();
                            }));
                            USTEP = 5;
                        }
                        break;
                    case 5:
                        try
                        {
                            if (MainWindow.PlatformIndex == 1)
                            {
                                switch (Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][11].ToString()))
                                {
                                    case 1:
                                    case 31:
                                    case 61:
                                        if (global.motion.Handle != (IntPtr)0)
                                        {
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY1, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY1, global.systemParameter.Units_Y1);          //脉冲当量 一 脉冲为单位
                                            int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY1 };
                                            PointF pointF = new PointF();
                                            pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][7].ToString());
                                            pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][8].ToString());
                                            curPointF.X = global.leftParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                            curPointF.Y = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                            float[] poslist = { curPointF.X, curPointF.Y };
                                            zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                            //插补运动使用的是主轴参数，及BASE的第一个轴
                                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                            zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                                        }
                                        else
                                        {
                                            //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                            msg = "控制器链接失败，请检测IP地址!";
                                            USTEP = 100;
                                            break;
                                        }
                                        USTEP = 6;
                                        break;
                                    case 2:
                                        PathIndex++;
                                        //Thread.Sleep((int)(global.leftParameter.SimulatedStopTime * 1000));
                                        USTEP = 2;
                                        break;
                                    case 4:
                                    case 5:
                                        if (global.motion.Handle != (IntPtr)0)
                                        {
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY1, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY1, global.systemParameter.Units_Y1);          //脉冲当量 一 脉冲为单位
                                            int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY1 };
                                            PointF pointF = new PointF();
                                            pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][5].ToString());
                                            pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][6].ToString());
                                            curPointF.X = global.leftParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                            curPointF.Y = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                            float[] poslist = { curPointF.X, curPointF.Y };

                                            zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                            //插补运动使用的是主轴参数，及BASE的第一个轴
                                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                            zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                                        }
                                        else
                                        {
                                            //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                            msg = "控制器链接失败，请检测IP地址!";
                                            USTEP = 100;
                                            break;
                                        }
                                        USTEP = 6;
                                        break;
                                }
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                switch (Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][11].ToString()))
                                {
                                    case 1:
                                    case 31:
                                    case 61:
                                        if (global.motion.Handle != (IntPtr)0)
                                        {
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY2, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY2, global.systemParameter.Units_Y2);          //脉冲当量 一 脉冲为单位
                                            int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY2 };
                                            PointF pointF = new PointF();
                                            pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][7].ToString());
                                            pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][8].ToString());
                                            curPointF.X = global.rightParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                            curPointF.Y = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                            float[] poslist = { curPointF.X, curPointF.Y };
                                            zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                            //插补运动使用的是主轴参数，及BASE的第一个轴
                                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                            zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                                        }
                                        else
                                        {
                                            //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                            msg = "控制器链接失败，请检测IP地址!";
                                            USTEP = 100;
                                            break;
                                        }
                                        //PathIndex++;
                                        USTEP = 6;
                                        break;
                                    case 2:
                                        PathIndex++;
                                        //Thread.Sleep((int)(global.leftParameter.SimulatedStopTime * 1000));
                                        USTEP = 2;
                                        break;
                                    case 4:
                                    case 5:
                                        if (global.motion.Handle != (IntPtr)0)
                                        {
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY2, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY2, global.systemParameter.Units_Y2);          //脉冲当量 一 脉冲为单位
                                            int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY2 };
                                            PointF pointF = new PointF();
                                            pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][5].ToString());
                                            pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][6].ToString());
                                            curPointF.X = global.rightParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                            curPointF.Y = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                            float[] poslist = { curPointF.X, curPointF.Y };

                                            zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                            //插补运动使用的是主轴参数，及BASE的第一个轴
                                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                            zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                                        }
                                        else
                                        {
                                            //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                            msg = "控制器链接失败，请检测IP地址!";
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
                        runstate = 0;
                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, global.systemParameter.iAxisX, ref runstate);
                        if (runstate != 0)
                        {
                            float[] curpos2 = new float[2];
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisX, ref curpos2[0]);
                            if (MainWindow.PlatformIndex == 1)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY1, ref curpos2[1]);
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
                                            Dispatcher.Invoke(new Action(() =>
                                            {
                                                MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 7);
                                            }));
                                            USTEP = 7;
                                            break;
                                        case 4:
                                        case 5:
                                            Dispatcher.Invoke(new Action(() =>
                                            {
                                                MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 5);
                                            }));
                                            USTEP = 7;
                                            break;
                                    }
                                    //PathIndex++;
                                    //Dispatcher.Invoke(new Action(() =>
                                    //{
                                    //    MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 7);
                                    //}));
                                    //Thread.Sleep((int)(global.leftParameter.SimulatedStopTime * 1000));
                                    //USTEP = 7;
                                    //sRun = false;
                                }
                                else
                                {
                                    msg = "轴移动不到位";
                                    USTEP = 100;
                                }
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY2, ref curpos2[1]);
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
                                            Dispatcher.Invoke(new Action(() =>
                                            {
                                                MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 7);
                                            }));
                                            USTEP = 7;
                                            break;
                                        case 4:
                                        case 5:
                                            Dispatcher.Invoke(new Action(() =>
                                            {
                                                MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 5);
                                            }));
                                            USTEP = 7;
                                            break;
                                    }
                                    //Dispatcher.Invoke(new Action(() =>
                                    //{
                                    //    MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 7);
                                    //}));
                                    //PathIndex++;
                                    //Thread.Sleep((int)(global.rightParameter.SimulatedStopTime * 1000));
                                    //USTEP = 7;
                                    //sRun = false;
                                }
                                else
                                {
                                    msg = "轴移动不到位";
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
                                    nAxis = global.systemParameter.iAxisX;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos0);
                                    global.leftParameter.dt.Rows[PathIndex][7] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    nAxis = global.systemParameter.iAxisY1;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos1);
                                    global.leftParameter.dt.Rows[PathIndex][8] = (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        MainWindow.mainWindow.RefreshDataGridFun();
                                    }));
                                    PathIndex++;
                                    USTEP = 2;
                                    break;
                                case 31:
                                case 61:
                                    nAxis = global.systemParameter.iAxisX;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos0);
                                    global.leftParameter.dt.Rows[PathIndex][7] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    nAxis = global.systemParameter.iAxisY1;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos1);
                                    global.leftParameter.dt.Rows[PathIndex][8] = (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");

                                    PathIndex++;
                                    global.leftParameter.dt.Rows[PathIndex][3] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    global.leftParameter.dt.Rows[PathIndex][4] = (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        MainWindow.mainWindow.RefreshDataGridFun();
                                    }));
                                    USTEP = 8;
                                    break;
                                case 4:
                                case 5:
                                    nAxis = global.systemParameter.iAxisX;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos0);
                                    global.leftParameter.dt.Rows[PathIndex][5] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    nAxis = global.systemParameter.iAxisY1;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos1);
                                    global.leftParameter.dt.Rows[PathIndex][6] = (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        MainWindow.mainWindow.RefreshDataGridFun();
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
                                    nAxis = global.systemParameter.iAxisX;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos0);
                                    global.rightParameter.dt.Rows[PathIndex][7] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    nAxis = global.systemParameter.iAxisY2;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos1);
                                    global.rightParameter.dt.Rows[PathIndex][8] = (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        MainWindow.mainWindow.RefreshDataGridFun();
                                    }));
                                    PathIndex++;
                                    USTEP = 2;
                                    break;
                                case 31:
                                case 61:
                                    nAxis = global.systemParameter.iAxisX;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos0);
                                    global.rightParameter.dt.Rows[PathIndex][7] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    nAxis = global.systemParameter.iAxisY2;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos1);
                                    global.rightParameter.dt.Rows[PathIndex][8] = (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");

                                    PathIndex++;
                                    global.rightParameter.dt.Rows[PathIndex][3] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    global.rightParameter.dt.Rows[PathIndex][4] = (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        MainWindow.mainWindow.RefreshDataGridFun();
                                    }));
                                    USTEP = 8;
                                    break;
                                case 4:
                                case 5:
                                    nAxis = global.systemParameter.iAxisX;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos0);
                                    global.rightParameter.dt.Rows[PathIndex][5] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    nAxis = global.systemParameter.iAxisY2;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos1);
                                    global.rightParameter.dt.Rows[PathIndex][6] = (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        MainWindow.mainWindow.RefreshDataGridFun();
                                    }));
                                    USTEP = 8;
                                    break;
                            }
                        }
                        break;
                    case 8:
                        try
                        {
                            if (MainWindow.PlatformIndex == 1)
                            {
                                switch (Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][11].ToString()))
                                {
                                    case 32:
                                    case 62:
                                    case 4:
                                    case 5:
                                        if (global.motion.Handle != (IntPtr)0)
                                        {
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY1, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY1, global.systemParameter.Units_Y1);          //脉冲当量 一 脉冲为单位
                                            int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY1 };
                                            PointF pointF = new PointF();
                                            pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][7].ToString());
                                            pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][8].ToString());
                                            curPointF.X = global.leftParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                            curPointF.Y = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                            float[] poslist = { curPointF.X, curPointF.Y };

                                            zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                            //插补运动使用的是主轴参数，及BASE的第一个轴
                                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                            zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                                        }
                                        else
                                        {
                                            //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                            msg = "控制器链接失败，请检测IP地址!";
                                            USTEP = 100;
                                            break;
                                        }
                                        USTEP = 9;
                                        break;
                                }
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                switch (Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][11].ToString()))
                                {
                                    case 32:
                                    case 62:
                                    case 4:
                                    case 5:
                                        if (global.motion.Handle != (IntPtr)0)
                                        {
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY2, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY2, global.systemParameter.Units_Y2);          //脉冲当量 一 脉冲为单位
                                            int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY2 };
                                            PointF pointF = new PointF();
                                            pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][7].ToString());
                                            pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][8].ToString());
                                            curPointF.X = global.rightParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                            curPointF.Y = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                            float[] poslist = { curPointF.X, curPointF.Y };

                                            zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                            //插补运动使用的是主轴参数，及BASE的第一个轴
                                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                            zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                                        }
                                        else
                                        {
                                            //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                            msg = "控制器链接失败，请检测IP地址!";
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
                        runstate = 0;
                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, global.systemParameter.iAxisX, ref runstate);
                        if (runstate != 0)
                        {
                            float[] curpos2 = new float[2];
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisX, ref curpos2[0]);
                            if (MainWindow.PlatformIndex == 1)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY1, ref curpos2[1]);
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
                                            Dispatcher.Invoke(new Action(() =>
                                            {
                                                MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 7);
                                            }));
                                            USTEP = 10;
                                            break;
                                    }
                                    //PathIndex++;
                                    //Dispatcher.Invoke(new Action(() =>
                                    //{
                                    //    MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 7);
                                    //}));
                                    //Thread.Sleep((int)(global.leftParameter.SimulatedStopTime * 1000));
                                    //USTEP = 10;
                                    //sRun = false;
                                }
                                else
                                {
                                    msg = "轴移动不到位";
                                    USTEP = 100;
                                }
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY2, ref curpos2[1]);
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
                                            Dispatcher.Invoke(new Action(() =>
                                            {
                                                MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 7);
                                            }));
                                            USTEP = 10;
                                            break;
                                    }
                                    //Dispatcher.Invoke(new Action(() =>
                                    //{
                                    //    MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 7);
                                    //}));
                                    //PathIndex++;
                                    //Thread.Sleep((int)(global.rightParameter.SimulatedStopTime * 1000));
                                    //USTEP = 7;
                                    //sRun = false;
                                }
                                else
                                {
                                    msg = "轴移动不到位";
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
                                    nAxis = global.systemParameter.iAxisX;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos0);
                                    global.leftParameter.dt.Rows[PathIndex][7] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    nAxis = global.systemParameter.iAxisY1;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos0);
                                    global.leftParameter.dt.Rows[PathIndex][8] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        MainWindow.mainWindow.RefreshDataGridFun();
                                    }));
                                    PathIndex++;
                                    USTEP = 2;
                                    break;
                                case 62:
                                    nAxis = global.systemParameter.iAxisX;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos0);
                                    global.leftParameter.dt.Rows[PathIndex][7] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    nAxis = global.systemParameter.iAxisY1;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos1);
                                    global.leftParameter.dt.Rows[PathIndex][8] = (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");

                                    PathIndex++;
                                    global.leftParameter.dt.Rows[PathIndex][3] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    global.leftParameter.dt.Rows[PathIndex][4] = (curpos1 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        MainWindow.mainWindow.RefreshDataGridFun();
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
                                    nAxis = global.systemParameter.iAxisX;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos0);
                                    global.rightParameter.dt.Rows[PathIndex][7] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    nAxis = global.systemParameter.iAxisY2;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos0);
                                    global.rightParameter.dt.Rows[PathIndex][8] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        MainWindow.mainWindow.RefreshDataGridFun();
                                    }));
                                    PathIndex++;
                                    USTEP = 2;
                                    break;
                                case 62:
                                    nAxis = global.systemParameter.iAxisX;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos0);
                                    global.rightParameter.dt.Rows[PathIndex][7] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    nAxis = global.systemParameter.iAxisY2;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos1);
                                    global.rightParameter.dt.Rows[PathIndex][8] = (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");

                                    PathIndex++;
                                    global.rightParameter.dt.Rows[PathIndex][3] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    global.rightParameter.dt.Rows[PathIndex][4] = (curpos1 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        MainWindow.mainWindow.RefreshDataGridFun();
                                    }));
                                    USTEP = 11;
                                    break;
                            }
                        }
                        break;
                    case 11:
                        try
                        {
                            if (MainWindow.PlatformIndex == 1)
                            {
                                switch (Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][11].ToString()))
                                {
                                    case 63:
                                        if (global.motion.Handle != (IntPtr)0)
                                        {
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY1, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY1, global.systemParameter.Units_Y1);          //脉冲当量 一 脉冲为单位
                                            int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY1 };
                                            PointF pointF = new PointF();
                                            pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][7].ToString());
                                            pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[PathIndex][8].ToString());
                                            curPointF.X = global.leftParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                            curPointF.Y = global.leftParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                            float[] poslist = { curPointF.X, curPointF.Y };

                                            zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                            //插补运动使用的是主轴参数，及BASE的第一个轴
                                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                            zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                                        }
                                        else
                                        {
                                            //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                            msg = "控制器链接失败，请检测IP地址!";
                                            USTEP = 100;
                                            break;
                                        }
                                        USTEP = 12;
                                        break;
                                }
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                switch (Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][11].ToString()))
                                {
                                    case 63:
                                        if (global.motion.Handle != (IntPtr)0)
                                        {
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY2, 1);        //轴类型 脉冲轴
                                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY2, global.systemParameter.Units_Y2);          //脉冲当量 一 脉冲为单位
                                            int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY2 };
                                            PointF pointF = new PointF();
                                            pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][7].ToString());
                                            pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[PathIndex][8].ToString());
                                            curPointF.X = global.rightParameter.BaseMarkPoint1[MSINDEX].X + pointF.X;
                                            curPointF.Y = global.rightParameter.BaseMarkPoint1[MSINDEX].Y + pointF.Y;
                                            float[] poslist = { curPointF.X, curPointF.Y };

                                            zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                            //插补运动使用的是主轴参数，及BASE的第一个轴
                                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                            zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                                        }
                                        else
                                        {
                                            //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                            msg = "控制器链接失败，请检测IP地址!";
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
                        runstate = 0;
                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, global.systemParameter.iAxisX, ref runstate);
                        if (runstate != 0)
                        {
                            float[] curpos2 = new float[2];
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisX, ref curpos2[0]);
                            if (MainWindow.PlatformIndex == 1)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY1, ref curpos2[1]);
                                if (curpos2[0] > curPointF.X - 0.1 &&
                                    curpos2[0] < curPointF.X + 0.1 &&
                                    curpos2[1] > curPointF.Y - 0.1 &&
                                    curpos2[1] < curPointF.Y + 0.1)
                                {
                                    switch (Convert.ToInt32(global.leftParameter.dt.Rows[PathIndex][11].ToString()))
                                    {
                                        case 63:
                                            Dispatcher.Invoke(new Action(() =>
                                            {
                                                MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 7);
                                            }));
                                            USTEP = 13;
                                            break;
                                    }
                                    //PathIndex++;
                                    //Dispatcher.Invoke(new Action(() =>
                                    //{
                                    //    MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 7);
                                    //}));
                                    //Thread.Sleep((int)(global.leftParameter.SimulatedStopTime * 1000));
                                    //USTEP = 10;
                                    //sRun = false;
                                }
                                else
                                {
                                    msg = "轴移动不到位";
                                    USTEP = 100;
                                }
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY2, ref curpos2[1]);
                                if (curpos2[0] > curPointF.X - 0.1 &&
                                    curpos2[0] < curPointF.X + 0.1 &&
                                    curpos2[1] > curPointF.Y - 0.1 &&
                                    curpos2[1] < curPointF.Y + 0.1)
                                {
                                    switch (Convert.ToInt32(global.rightParameter.dt.Rows[PathIndex][11].ToString()))
                                    {
                                        case 63:
                                            Dispatcher.Invoke(new Action(() =>
                                            {
                                                MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 7);
                                            }));
                                            USTEP = 13;
                                            break;
                                    }
                                    //Dispatcher.Invoke(new Action(() =>
                                    //{
                                    //    MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex, PathIndex, 7);
                                    //}));
                                    //PathIndex++;
                                    //Thread.Sleep((int)(global.rightParameter.SimulatedStopTime * 1000));
                                    //USTEP = 7;
                                    //sRun = false;
                                }
                                else
                                {
                                    msg = "轴移动不到位";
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
                                    nAxis = global.systemParameter.iAxisX;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos0);
                                    global.leftParameter.dt.Rows[PathIndex][7] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    nAxis = global.systemParameter.iAxisY1;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos0);
                                    global.leftParameter.dt.Rows[PathIndex][8] = (curpos0 - global.leftParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        MainWindow.mainWindow.RefreshDataGridFun();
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
                                    nAxis = global.systemParameter.iAxisX;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos0);
                                    global.rightParameter.dt.Rows[PathIndex][7] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].X).ToString("f3");
                                    nAxis = global.systemParameter.iAxisY2;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos0);
                                    global.rightParameter.dt.Rows[PathIndex][8] = (curpos0 - global.rightParameter.BaseMarkPoint1[MSINDEX].Y).ToString("f3");
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        MainWindow.mainWindow.RefreshDataGridFun();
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
                        MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);

                        break;
                }
                Thread.Sleep(30);
            }
        }

        int status7 = 1;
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
                if (status5 == 2)
                    Btn_Program5_Click(sender, e);
                if (status6 == 2)
                    Btn_Program6_Click(sender, e);
                if (MainWindow.PlatformIndex == 1)
                {
                    Cb_ShiftingAll.IsChecked = global.leftParameter.ShiftingAll;
                    Tb_ShiftingStart.Text = global.leftParameter.ShiftingStart.ToString();
                    Tb_ShiftingEnd.Text = global.leftParameter.ShiftingEnd.ToString();
                    ShiftingAppointStatus = global.leftParameter.ShiftingAppoint;
                    Cb_ShiftingAppoint.IsChecked = global.leftParameter.ShiftingAppoint;
                }
                else if (MainWindow.PlatformIndex == 2)
                {
                    Cb_ShiftingAll.IsChecked = global.rightParameter.ShiftingAll;
                    Tb_ShiftingStart.Text = global.rightParameter.ShiftingStart.ToString();
                    Tb_ShiftingEnd.Text = global.rightParameter.ShiftingEnd.ToString();
                    ShiftingAppointStatus = global.rightParameter.ShiftingAppoint;
                    Cb_ShiftingAppoint.IsChecked = global.rightParameter.ShiftingAppoint;
                }
                ShiftingPopup.VerticalOffset = - ShiftingPopupGrid.Height;
                ShiftingPopup.HorizontalOffset = (this.Width - canvas.Width + ShiftingPopupGrid.Width) / 2;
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
            }
        }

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
            if (MainWindow.PlatformIndex == 1)
            {
                try
                {
                    //global.systemParameter.LeftProjPath = "D:\\ProjFile\\";
                    //global.systemParameter.LeftProjName = "TestLeft";
                    //global.leftParameter.PlungeCutCheck = (bool)Cb_PlungeCutCheck.IsChecked;
                    //global.leftParameter.BackCutCheck = (bool)Cb_BackCutCheck.IsChecked;
                    if (!Directory.Exists(global.systemParameter.LeftProjPath + global.systemParameter.LeftProjName))
                    {
                        Directory.CreateDirectory(global.systemParameter.LeftProjPath + global.systemParameter.LeftProjName);
                    }
                    Common.Common.SaveProductData(true);
                    global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;
                    lrParamOrg = BinaryFormatterClass.Deserialize() as LRParam;
                    MessageBox.Show(Lang.T("保存成功"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(Lang.T("保存失败"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                }
            }
            else if (MainWindow.PlatformIndex == 2)
            {
                try
                {
                    //global.systemParameter.RightProjPath = "D:\\ProjFile\\";
                    //global.systemParameter.RightProjName = "TestRight";
                    //global.rightParameter.PlungeCutCheck = (bool)Cb_PlungeCutCheck.IsChecked;
                    //global.rightParameter.BackCutCheck = (bool)Cb_BackCutCheck.IsChecked;
                    if (!Directory.Exists(global.systemParameter.RightProjPath + global.systemParameter.RightProjName))
                    {
                        Directory.CreateDirectory(global.systemParameter.RightProjPath + global.systemParameter.RightProjName);
                    }
                    Common.Common.SaveProductData(false);
                    global.rightParameter = BinaryFormatterClass.Deserialize() as LRParam;
                    lrParamOrg = BinaryFormatterClass.Deserialize() as LRParam;
                    MessageBox.Show(Lang.T("保存成功"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(Lang.T("保存失败"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                }
            }
        }

        private void Btn_BackPoint_Click(object sender, RoutedEventArgs e)
        {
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
            Thread simulateBackThread = new Thread(SimulatedBackThreadFun);
            simulateBackThread.IsBackground = true;
            simulateBackThread.Start();
        }

        private void Btn_NextPoint_Click(object sender, RoutedEventArgs e)
        {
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
            Thread simulatedNextThread = new Thread(SimulatedNextThreadFun);
            simulatedNextThread.IsBackground = true;
            simulatedNextThread.Start();
        }

        private void SimulatedNextThreadFun()
        {
            Thread.Sleep(200);
            int nAxis = global.systemParameter.iAxisX;
            int runstate = 0;
            float curpos = 0;
            string msg = "";
            //PathIndex = 0;
            PointF curPointF0 = new PointF();
            PointF curPointF1 = new PointF();
            PointF curPointF = new PointF();
            sRun = true;
            STEP = 0;
            int STEPC = 1;
            int MI = 0;
            while (sRun)
            {
                switch (STEP)
                {
                    case 0:
                        MoveToCameraFocalDistance(true);
                        STEP = 1;
                        break;
                    case 1:
                        nAxis = global.systemParameter.iAxisZ;
                        runstate = 0;
                        curpos = 0;
                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, nAxis, ref runstate);
                        zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                        //zmcaux.ZAux_Direct_GetVpSpeed(global.motion.Handle, nAxis, ref curspeed);
                        if (runstate != 0)
                        {
                            float dst = 0;
                            if (MainWindow.PlatformIndex == 1)
                                dst = global.leftParameter.CameraFocalDistance;
                            else if (MainWindow.PlatformIndex == 2)
                                dst = global.rightParameter.CameraFocalDistance;
                            if (curpos > dst - 0.1 && curpos < dst + 0.1)
                            {
                                STEP = 2;
                                try
                                {
                                    if (MainWindow.PlatformIndex == 1)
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
                                    else if (MainWindow.PlatformIndex == 2)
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
                                    msg = "计算位置异常！";
                                    STEP = 100;
                                }
                            }
                            else
                            {
                                msg = "Z轴没有移动到焦点位置！";
                                STEP = 100;
                            }
                        }
                        break;
                    case 2:
                        try
                        {
                            if (MainWindow.PlatformIndex == 1)
                            {
                                if (global.motion.Handle != (IntPtr)0)
                                {
                                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY1, 1);        //轴类型 脉冲轴
                                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY1, global.systemParameter.Units_Y1);          //脉冲当量 一 脉冲为单位
                                    int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY1 };
                                    PointF pointF = new PointF();
                                    pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[global.LPINDEX][global.LPCINDEX].ToString());
                                    pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[global.LPINDEX][global.LPCINDEX+1].ToString());
                                    curPointF = CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                    float[] poslist = { curPointF.X, curPointF.Y };
                                    zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                    //插补运动使用的是主轴参数，及BASE的第一个轴
                                    zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                    zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                    zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                    zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                                }
                                else
                                {
                                    //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                    msg = "控制器链接失败，请检测IP地址!";
                                    STEP = 100;
                                    break;
                                }
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                if (global.motion.Handle != (IntPtr)0)
                                {
                                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY2, 1);        //轴类型 脉冲轴
                                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY2, global.systemParameter.Units_Y2);          //脉冲当量 一 脉冲为单位
                                    int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY2 };
                                    PointF pointF = new PointF();
                                    pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[global.RPINDEX][global.RPCINDEX].ToString());
                                    pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[global.RPINDEX][global.RPCINDEX + 1].ToString());
                                    curPointF = CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2); ;
                                    float[] poslist = { curPointF.X, curPointF.Y };
                                    zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                    //插补运动使用的是主轴参数，及BASE的第一个轴
                                    zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                    zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                    zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                    zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                                }
                                else
                                {
                                    //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                    msg = "控制器链接失败，请检测IP地址!";
                                    STEP = 100;
                                    break;
                                }
                            }
                        }
                        catch { }

                        STEP = 3;
                        break;
                    case 3:

                        runstate = 0;
                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, global.systemParameter.iAxisX, ref runstate);
                        if (runstate != 0)
                        {
                            float[] curpos1 = new float[2];
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisX, ref curpos1[0]);
                            if (MainWindow.PlatformIndex == 1)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY1, ref curpos1[1]);
                                if (curpos1[0] > curPointF.X - 0.1 &&
                                    curpos1[0] < curPointF.X + 0.1 &&
                                    curpos1[1] > curPointF.Y - 0.1 &&
                                    curpos1[1] < curPointF.Y + 0.1)
                                {
                                    //Thread.Sleep(500);
                                    Thread.Sleep((int)(global.leftParameter.SimulatedStopTime * 1000));
                                    STEP = 200;
                                    sRun = false;
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex,global.LPINDEX, global.LPCINDEX);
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
                                    }));

                                }
                                else
                                {
                                    msg = "XY1轴移动不到位";
                                    STEP = 100;
                                }
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY2, ref curpos1[1]);
                                if (curpos1[0] > curPointF.X - 0.1 &&
                                    curpos1[0] < curPointF.X + 0.1 &&
                                    curpos1[1] > curPointF.Y - 0.1 &&
                                    curpos1[1] < curPointF.Y + 0.1)
                                {
                                    //Thread.Sleep(500);
                                    Thread.Sleep((int)(global.rightParameter.SimulatedStopTime * 1000));
                                    STEP = 200;
                                    sRun = false;
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex,global.RPINDEX, global.RPCINDEX);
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
                                    }));

                                }
                                else
                                {
                                    msg = "XY2轴移动不到位";
                                    STEP = 100;
                                }
                            }
                        }
                        break;
                    case 100:
                        STEP = 200;
                        sRun = false;
                        MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);

                        break;
                }
                Thread.Sleep(30);
            }
        }

        private void SimulatedBackThreadFun()
        {
            Thread.Sleep(200);
            int nAxis = global.systemParameter.iAxisX;
            int runstate = 0;
            float curpos = 0;
            string msg = "";
            //PathIndex = 0;
            PointF curPointF0 = new PointF();
            PointF curPointF1 = new PointF();
            PointF curPointF = new PointF();
            sRun = true;
            STEP = 0;
            int STEPC = 1;
            while (sRun)
            {
                switch (STEP)
                {
                    case 0:
                        MoveToCameraFocalDistance(true);
                        STEP = 1;
                        break;
                    case 1:
                        nAxis = global.systemParameter.iAxisZ;
                        runstate = 0;
                        curpos = 0;
                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, nAxis, ref runstate);
                        zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                        //zmcaux.ZAux_Direct_GetVpSpeed(global.motion.Handle, nAxis, ref curspeed);
                        if (runstate != 0)
                        {
                            float dst = 0;
                            if (MainWindow.PlatformIndex == 1)
                                dst = global.leftParameter.CameraFocalDistance;
                            else if (MainWindow.PlatformIndex == 2)
                                dst = global.rightParameter.CameraFocalDistance;
                            if (curpos > dst - 0.1 && curpos < dst + 0.1)
                            {
                                STEP = 2;
                                try
                                {
                                    if (MainWindow.PlatformIndex == 1)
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
                                                        if (global.LPINDEX < 0 )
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
                                    else if (MainWindow.PlatformIndex == 2)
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
                                    msg = "计算位置异常！";
                                    STEP = 100;
                                }
                            }
                            else
                            {
                                msg = "Z轴没有移动到焦点位置！";
                                STEP = 100;
                            }
                        }
                        break;
                    case 2:
                        try
                        {
                            if (MainWindow.PlatformIndex == 1)
                            {
                                if (global.motion.Handle != (IntPtr)0)
                                {
                                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY1, 1);        //轴类型 脉冲轴
                                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY1, global.systemParameter.Units_Y1);          //脉冲当量 一 脉冲为单位
                                    int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY1 };
                                    PointF pointF = new PointF();
                                    pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[global.LPINDEX][global.LPCINDEX].ToString());
                                    pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[global.LPINDEX][global.LPCINDEX + 1].ToString());
                                    curPointF = CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                    float[] poslist = { curPointF.X, curPointF.Y };
                                    zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                    //插补运动使用的是主轴参数，及BASE的第一个轴
                                    zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                    zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                    zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                    zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                                }
                                else
                                {
                                    //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                    msg = "控制器链接失败，请检测IP地址!";
                                    STEP = 100;
                                    break;
                                }
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                if (global.motion.Handle != (IntPtr)0)
                                {
                                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY2, 1);        //轴类型 脉冲轴
                                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY2, global.systemParameter.Units_Y2);          //脉冲当量 一 脉冲为单位
                                    int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY2 };
                                    PointF pointF = new PointF();
                                    pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[global.RPINDEX][global.RPCINDEX].ToString());
                                    pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[global.RPINDEX][global.RPCINDEX + 1].ToString());
                                    curPointF = CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2); ;
                                    float[] poslist = { curPointF.X, curPointF.Y };
                                    zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                    //插补运动使用的是主轴参数，及BASE的第一个轴
                                    zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                    zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                    zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                    zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                                }
                                else
                                {
                                    //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                    msg = "控制器链接失败，请检测IP地址!";
                                    STEP = 100;
                                    break;
                                }
                            }
                        }
                        catch { }

                        STEP = 3;
                        break;
                    case 3:

                        runstate = 0;
                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, global.systemParameter.iAxisX, ref runstate);
                        if (runstate != 0)
                        {
                            float[] curpos1 = new float[2];
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisX, ref curpos1[0]);
                            if (MainWindow.PlatformIndex == 1)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY1, ref curpos1[1]);
                                if (curpos1[0] > curPointF.X - 0.1 &&
                                    curpos1[0] < curPointF.X + 0.1 &&
                                    curpos1[1] > curPointF.Y - 0.1 &&
                                    curpos1[1] < curPointF.Y + 0.1)
                                {
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex,global.LPINDEX, global.LPCINDEX);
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
                                    }));
                                    Thread.Sleep((int)(global.leftParameter.SimulatedStopTime * 1000));
                                    STEP = 200;
                                    sRun = false;
                                }
                                else
                                {
                                    msg = "XY1轴移动不到位";
                                    STEP = 100;
                                }
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY2, ref curpos1[1]);
                                if (curpos1[0] > curPointF.X - 0.1 &&
                                    curpos1[0] < curPointF.X + 0.1 &&
                                    curpos1[1] > curPointF.Y - 0.1 &&
                                    curpos1[1] < curPointF.Y + 0.1)
                                {
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        MainWindow.mainWindow.RefreshDataGridPos(MainWindow.PlatformIndex,global.RPINDEX, global.RPCINDEX);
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
                                    }));
                                    Thread.Sleep((int)(global.rightParameter.SimulatedStopTime * 1000));
                                    STEP = 200;
                                    sRun = false;
                                }
                                else
                                {
                                    msg = "XY2轴移动不到位";
                                    STEP = 100;
                                }
                            }
                        }
                        break;
                    case 100:
                        STEP = 200;
                        sRun = false;
                        MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);

                        break;
                }
                Thread.Sleep(30);
            }
        }

        private void Btn_CutDown_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (MainWindow.PlatformIndex == 1)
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
                else if (MainWindow.PlatformIndex == 2)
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

        private void Btn_CutDown_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            cutDownBtnUp = true;
        }

        private void CutDownThreadFun()
        {
            sRun = true;
            STEP = 0;
            cutDownBtnUp = false;
            int nAxis = global.systemParameter.iAxisX;
            int runstate = 0;
            float curpos = 0;
            string msg = "";
            while (sRun)
            {
                switch (STEP)
                {
                    case 0:
                        if (global.motion.Handle != (IntPtr)0)
                        {
                            zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[6], 1);
                            zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[7], 1);
                        }
                        Thread.Sleep(1000);
                        MoveToCameraFocalDistance(true);
                        STEP = 1;
                        break;
                    case 1:
                        if (cutDownBtnUp)
                        {
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_Rapidstop(global.motion.Handle, 2);
                            }
                            Thread.Sleep(100);
                            STEP = 6;
                            break;
                        }
                        nAxis = global.systemParameter.iAxisZ;
                        runstate = 0;
                        curpos = 0;
                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, nAxis, ref runstate);
                        zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                        //zmcaux.ZAux_Direct_GetVpSpeed(global.motion.Handle, nAxis, ref curspeed);
                        if (runstate != 0)
                        {
                            float dst = 0;
                            if (MainWindow.PlatformIndex == 1)
                                dst = global.leftParameter.CameraFocalDistance;
                            else if (MainWindow.PlatformIndex == 2)
                                dst = global.rightParameter.CameraFocalDistance;
                            if (curpos == dst)
                            {
                                STEP = 2;
                            }
                            else
                            {
                                //STEP = 100;
                                msg = "Z轴移动不到位";
                                STEP = 100;
                            }
                        }
                        break;
                    case 2:
                        MoveToCutterHeadPos();
                        STEP = 3;
                        break;
                    case 3:
                        if (cutDownBtnUp)
                        {
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_Rapidstop(global.motion.Handle, 2);
                            }
                            Thread.Sleep(100);
                            STEP = 6;
                            break;
                        }
                        runstate = 0;
                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, global.systemParameter.iAxisX, ref runstate);
                        if (runstate != 0)
                        {
                            float[] curpos1 = new float[2];
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisX, ref curpos1[0]);
                            if (MainWindow.PlatformIndex == 1)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY1, ref curpos1[1]);
                                if (curpos1[0] > orgPointF.X + global.systemParameter.deviationXY.X - 0.1 &&
                                    curpos1[0] < orgPointF.X + global.systemParameter.deviationXY.X + 0.1 &&
                                    curpos1[1] > orgPointF.Y + global.systemParameter.deviationXY.Y - 0.1 &&
                                    curpos1[1] < orgPointF.Y + global.systemParameter.deviationXY.Y + 0.1)
                                {
                                    Thread.Sleep(5000);
                                    if (global.leftParameter.PlungeCutCheck)
                                    {
                                        STEP = 41;
                                    }
                                    else
                                    {
                                        STEP = 4;
                                    }
                                }
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY2, ref curpos1[1]);
                                if (curpos1[0] > orgPointF.X + global.systemParameter.deviationXY.X - 0.1 &&
                                    curpos1[0] < orgPointF.X + global.systemParameter.deviationXY.X + 0.1 &&
                                    curpos1[1] > orgPointF.Y + global.systemParameter.deviationXY.Y - 0.1 &&
                                    curpos1[1] < orgPointF.Y + global.systemParameter.deviationXY.Y + 0.1)
                                {
                                    Thread.Sleep(5000);
                                    if (global.rightParameter.PlungeCutCheck)
                                    {
                                        STEP = 41;
                                    }
                                    else
                                    {
                                        STEP = 4;
                                    }                                   
                                }
                            }
                        }
                        break;
                    case 4:
                        try
                        {
                            nAxis = global.systemParameter.iAxisZ;
                            //int dir = -1;
                            float dst = 0;

                            if (MainWindow.PlatformIndex == 1)
                                dst = global.leftParameter.WorkingHeight - global.systemParameter.DeepenDistance - global.leftParameter.PcbThickness;
                            else if (MainWindow.PlatformIndex == 2)
                                dst = global.rightParameter.WorkingHeight - global.systemParameter.DeepenDistance - global.rightParameter.PcbThickness;

                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Z);
                                zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Z);
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Z);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Z);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Z);
                                zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Z);
                                //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                zmcaux.ZAux_Direct_Single_MoveAbs(global.motion.Handle, nAxis, dst);
                            }
                            else
                            {
                                //MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                                msg = "未连接控制器！\r\n请重新连接。";
                                STEP = 100;
                            }
                        }
                        catch
                        {
                            //MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                            msg = "Z轴异常！\r\n请检查参数。";
                            STEP = 100;
                        }
                        STEP = 5;
                        break;
                    case 41:
                        try
                        {
                            nAxis = global.systemParameter.iAxisZ;
                            //int dir = -1;
                            float dst = 0;

                            if (MainWindow.PlatformIndex == 1)
                                dst = global.leftParameter.WorkingHeight;
                            else if (MainWindow.PlatformIndex == 2)
                                dst = global.rightParameter.WorkingHeight;

                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Z);
                                zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Z);
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Z);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Z);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Z);
                                zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Z);
                                //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                zmcaux.ZAux_Direct_Single_MoveAbs(global.motion.Handle, nAxis, dst);
                            }
                            else
                            {
                                //MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                                msg = "未连接控制器！\r\n请重新连接。";
                                STEP = 100;
                            }
                        }
                        catch
                        {
                            //MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                            msg = "Z轴异常！\r\n请检查参数。";
                            STEP = 100;
                        }
                        STEP = 42;
                        break;
                    case 42:
                        if (cutDownBtnUp)
                        {
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_Rapidstop(global.motion.Handle, 2);
                            }
                            Thread.Sleep(100);
                            STEP = 6;
                            break;
                        }
                        nAxis = global.systemParameter.iAxisZ;
                        runstate = 0;
                        curpos = 0;
                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, nAxis, ref runstate);
                        zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                        //zmcaux.ZAux_Direct_GetVpSpeed(global.motion.Handle, nAxis, ref curspeed);
                        if (runstate != 0)
                        {
                            float dst = 0;
                            if (MainWindow.PlatformIndex == 1)
                                dst = global.leftParameter.WorkingHeight;
                            else if (MainWindow.PlatformIndex == 2)
                                dst = global.rightParameter.WorkingHeight;
                            if (curpos > dst - 0.1 && curpos < dst + 0.1)
                            {
                                nAxis = 0;
                                curpos = 0;
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                                //drillHolePointF.X = curpos;

                                curpos = 0;
                                if (MainWindow.PlatformIndex == 1)
                                {
                                    nAxis = global.systemParameter.iAxisY1;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                                }
                                else if (MainWindow.PlatformIndex == 2)
                                {
                                    nAxis = global.systemParameter.iAxisY2;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                                }
                                //drillHolePointF.Y = curpos;
                                Thread.Sleep(100);
                                STEP = 43;
                            }
                            else
                            {
                                msg = "Z轴移动不到位";
                                STEP = 100;
                            }

                        }
                        break;
                    case 43:
                        try
                        {
                            nAxis = global.systemParameter.iAxisZ;
                            //int dir = -1;
                            float dst = 0;
                            float sp = 0;
                            if (MainWindow.PlatformIndex == 1)
                            {
                                dst = global.leftParameter.WorkingHeight - global.systemParameter.DeepenDistance - global.leftParameter.PcbThickness;
                                sp = global.systemParameter.LeftPlungeCutSpeed;
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                dst = global.rightParameter.WorkingHeight - global.systemParameter.DeepenDistance - global.rightParameter.PcbThickness;
                                sp = global.systemParameter.RightPlungeCutSpeed;
                            }

                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Z);
                                zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Z);
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, sp);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Z);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Z);
                                zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Z);
                                //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                zmcaux.ZAux_Direct_Single_MoveAbs(global.motion.Handle, nAxis, dst);
                            }
                            else
                            {
                                //MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                                msg = "未连接控制器！\r\n请重新连接。";
                                STEP = 100;
                            }
                        }
                        catch
                        {
                            //MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                            msg = "Z轴异常！\r\n请检查参数。";
                            STEP = 100;
                        }
                        STEP = 5;
                        break;
                    case 5:
                        if (cutDownBtnUp)
                        {
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_Rapidstop(global.motion.Handle, 2);
                            }
                            Thread.Sleep(100);
                            //STEP = 6;
                            if (!global.rightParameter.BackCutCheck)
                            {
                                STEP = 6;
                            }
                            else
                            {
                                STEP = 61;
                            }
                            break;
                        }
                        nAxis = global.systemParameter.iAxisZ;
                        runstate = 0;
                        curpos = 0;
                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, nAxis, ref runstate);
                        zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                        //zmcaux.ZAux_Direct_GetVpSpeed(global.motion.Handle, nAxis, ref curspeed);
                        if (runstate != 0)
                        {
                            float dst = 0;
                            if (MainWindow.PlatformIndex == 1)
                                dst = global.leftParameter.WorkingHeight - global.systemParameter.DeepenDistance - global.leftParameter.PcbThickness;
                            else if (MainWindow.PlatformIndex == 2)
                                dst = global.rightParameter.WorkingHeight - global.systemParameter.DeepenDistance - global.rightParameter.PcbThickness;
                            if (curpos > dst - 0.1 && curpos < dst + 0.1)
                            {
                                nAxis = 0;
                                curpos = 0;
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                                //drillHolePointF.X = curpos;

                                curpos = 0;
                                if (MainWindow.PlatformIndex == 1)
                                {
                                    nAxis = global.systemParameter.iAxisY1;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                                    if (!global.leftParameter.BackCutCheck)
                                    {
                                        STEP = 6;
                                    }
                                    else
                                    {
                                        STEP = 61;
                                    }
                                }
                                else if (MainWindow.PlatformIndex == 2)
                                {
                                    nAxis = global.systemParameter.iAxisY2;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                                    if (!global.rightParameter.BackCutCheck)
                                    {
                                        STEP = 6;
                                    }
                                    else
                                    {
                                        STEP = 61;
                                    }
                                }
                                //drillHolePointF.Y = curpos;
                                Thread.Sleep(100);
        
                            }
                            else
                            {
                                msg = "Z轴移动不到位";
                                STEP = 100;
                            }

                        }
                        break;
                    case 6:
                        MoveToCameraFocalDistance(true);
                        STEP = 7;
                        break;
                    case 61:
                        try
                        {
                            nAxis = global.systemParameter.iAxisZ;
                            //int dir = -1;
                            float dst = 0;
                            float sp = 0;
                            if (MainWindow.PlatformIndex == 1)
                            {
                                dst = global.leftParameter.WorkingHeight;
                                sp = global.systemParameter.LeftBackCutSpeed;
                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                dst = global.rightParameter.WorkingHeight;
                                sp = global.systemParameter.RightBackCutSpeed;
                            }

                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Z);
                                zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Z);
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, sp);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Z);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Z);
                                zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Z);
                                //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                zmcaux.ZAux_Direct_Single_MoveAbs(global.motion.Handle, nAxis, dst);
                            }
                            else
                            {
                                //MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                                msg = "未连接控制器！\r\n请重新连接。";
                                STEP = 100;
                            }
                        }
                        catch
                        {
                            //MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                            msg = "Z轴异常！\r\n请检查参数。";
                            STEP = 100;
                        }
                        STEP = 62;
                        break;
                    case 62:
                        nAxis = global.systemParameter.iAxisZ;
                        runstate = 0;
                        curpos = 0;
                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, nAxis, ref runstate);
                        zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                        //zmcaux.ZAux_Direct_GetVpSpeed(global.motion.Handle, nAxis, ref curspeed);
                        if (runstate != 0)
                        {
                            float dst = 0;
                            if (MainWindow.PlatformIndex == 1)
                                dst = global.leftParameter.WorkingHeight;
                            else if (MainWindow.PlatformIndex == 2)
                                dst = global.rightParameter.WorkingHeight;
                            if (curpos > dst - 0.1 && curpos < dst + 0.1)
                            {
                                nAxis = global.systemParameter.iAxisX;
                                curpos = 0;
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                                //drillHolePointF.X = curpos;

                                curpos = 0;
                                if (MainWindow.PlatformIndex == 1)
                                {
                                    nAxis = global.systemParameter.iAxisY1;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
               
                                }
                                else if (MainWindow.PlatformIndex == 2)
                                {
                                    nAxis = global.systemParameter.iAxisY2;
                                    zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                
                                }
                                STEP = 6;
                                //drillHolePointF.Y = curpos;
                                Thread.Sleep(100);

                            }
                            else
                            {
                                msg = "Z轴移动不到位";
                                STEP = 100;
                            }

                        }
                        break;
                    case 7:
                        nAxis = global.systemParameter.iAxisZ;
                        runstate = 0;
                        curpos = 0;
                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, nAxis, ref runstate);
                        zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, nAxis, ref curpos);
                        //zmcaux.ZAux_Direct_GetVpSpeed(global.motion.Handle, nAxis, ref curspeed);
                        if (runstate != 0)
                        {
                            float dst = 0;
                            if (MainWindow.PlatformIndex == 1)
                                dst = global.leftParameter.CameraFocalDistance;
                            else if (MainWindow.PlatformIndex == 2)
                                dst = global.rightParameter.CameraFocalDistance;
                            if (curpos > dst - 0.1 && curpos < dst + 0.1)
                            {
                                STEP = 8;
                            }
                            else
                            {
                                STEP = 100;
                            }
                        }
                        break;
                    case 8:
                        if (MainWindow.PlatformIndex == 1)
                        {
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY1, 1);        //轴类型 脉冲轴
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY1, global.systemParameter.Units_Y1);          //脉冲当量 一 脉冲为单位
                                int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY1 };
                                float[] poslist = { orgPointF.X, orgPointF.Y };
                                zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                //插补运动使用的是主轴参数，及BASE的第一个轴
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                            }
                            else
                            {
                                ///MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                msg = "控制器链接失败，请检测IP地址!";
                                STEP = 100;
                            }
                        }
                        else if (MainWindow.PlatformIndex == 2)
                        {
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY2, 1);        //轴类型 脉冲轴
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY2, global.systemParameter.Units_Y2);          //脉冲当量 一 脉冲为单位
                                int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY2 };
                                float[] poslist = { orgPointF.X, orgPointF.Y };
                                zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                                //插补运动使用的是主轴参数，及BASE的第一个轴
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                                zmcaux.ZAux_Direct_MoveAbs(global.motion.Handle, 2, axislist, poslist);
                            }
                            else
                            {
                                //MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                                msg = "控制器链接失败，请检测IP地址!";
                                STEP = 100;
                            }
                        }
                        STEP = 9;
                        break;
                    case 9:
                        runstate = 0;

                        zmcaux.ZAux_Direct_GetIfIdle(global.motion.Handle, global.systemParameter.iAxisX, ref runstate);
                        if (runstate != 0)
                        {
                            float[] curpos1 = new float[2];
                            zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisX, ref curpos1[0]);
                            if (MainWindow.PlatformIndex == 1)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY1, ref curpos1[1]);
                                if (curpos1[0] > orgPointF.X - 0.1 &&
                                    curpos1[0] < orgPointF.X + 0.1 &&
                                    curpos1[1] > orgPointF.Y - 0.1 &&
                                    curpos1[1] < orgPointF.Y + 0.1)
                                {
                                    STEP = 200;
                                }
                                else
                                {
                                    STEP = 200;
                                }
                                if (global.motion.Handle != (IntPtr)0)
                                {
                                    zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[6], 0);
                                    zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[7], 0);
                                }
                                sRun = false;

                            }
                            else if (MainWindow.PlatformIndex == 2)
                            {
                                zmcaux.ZAux_Direct_GetDpos(global.motion.Handle, global.systemParameter.iAxisY2, ref curpos1[1]);
                                if (curpos1[0] > orgPointF.X - 0.1 &&
                                    curpos1[0] < orgPointF.X + 0.1 &&
                                    curpos1[1] > orgPointF.Y - 0.1 &&
                                    curpos1[1] < orgPointF.Y + 0.1)
                                {
                                    STEP = 200;
                                }
                                else
                                {
                                    STEP = 200;
                                }
                                if (global.motion.Handle != (IntPtr)0)
                                {
                                    zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[6], 0);
                                    zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[7], 0);
                                }
                                sRun = false;
                            }
                        }
                        break;
                    case 100:
                        STEP = 200;
                        if (global.motion.Handle != (IntPtr)0)
                        {
                            zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[6], 0);
                            zmcaux.ZAux_Direct_SetOp(global.motion.Handle, global.systemParameter.OutNums[7], 0);
                        }
                        MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                        sRun = false;
                        break;
                }
                Thread.Sleep(100);
            }
        }

        public void MoveToCutterHeadPos()
        {
            if (MainWindow.PlatformIndex == 1)
            {
                if (global.motion.Handle != (IntPtr)0)
                {
                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY1, 1);        //轴类型 脉冲轴
                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY1, global.systemParameter.Units_Y1);          //脉冲当量 一 脉冲为单位
                    int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY1 };
                    float[] poslist = { global.systemParameter.deviationXY.X, global.systemParameter.deviationXY.Y };
                    zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                    //插补运动使用的是主轴参数，及BASE的第一个轴
                    zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                    zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                    zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                    zmcaux.ZAux_Direct_Move(global.motion.Handle, 2, axislist, poslist);
                }
                else
                {
                    MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                }
            }
            else if (MainWindow.PlatformIndex == 2)
            {
                if (global.motion.Handle != (IntPtr)0)
                {
                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisX, 1);        //轴类型 脉冲轴
                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisX, global.systemParameter.Units_X);          //脉冲当量 一 脉冲为单位
                    zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, global.systemParameter.iAxisY2, 1);        //轴类型 脉冲轴
                    zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, global.systemParameter.iAxisY2, global.systemParameter.Units_Y2);          //脉冲当量 一 脉冲为单位
                    int[] axislist = { global.systemParameter.iAxisX, global.systemParameter.iAxisY2 };
                    float[] poslist = { global.systemParameter.deviationXY.X, global.systemParameter.deviationXY.Y };
                    zmcaux.ZAux_Direct_Base(global.motion.Handle, 2, axislist); //选择运动轴列表

                    //插补运动使用的是主轴参数，及BASE的第一个轴
                    zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, axislist[0], global.systemParameter.Speed_X);
                    zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, axislist[0], global.systemParameter.Accel_X);
                    zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, axislist[0], global.systemParameter.Decel_X);
                    zmcaux.ZAux_Direct_Move(global.motion.Handle, 2, axislist, poslist);
                }
                else
                {
                    MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                }
            }
        }

        private void Btn_ShiftingOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_ShiftingStart.Text) > Convert.ToInt32(Tb_ShiftingEnd.Text))
                {
                    Tb_CopyInfo.Text = "切割编号与切割区块无法对应，请确认！";
                    CopyInfoPopup.VerticalOffset = canvas.Height * 1 / 2;
                    CopyInfoPopup.HorizontalOffset = canvas.Width * 1.3 / 3;
                    CopyInfoPopup.IsOpen = true;
                    var timer1 = new System.Timers.Timer(2000);
                    timer1.AutoReset = false;
                    timer1.Elapsed += OnTimedEvent1;
                    timer1.Start();
                    return;
                }
                if (MainWindow.PlatformIndex == 1)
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
                                        global.leftParameter.dt.Rows[i][3] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][3]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.leftParameter.dt.Rows[i][4] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][4]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        global.leftParameter.dt.Rows[i][7] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][7]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.leftParameter.dt.Rows[i][8] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][8]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        break;
                                    case 2:
                                        global.leftParameter.dt.Rows[i][3] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][3]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.leftParameter.dt.Rows[i][4] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][4]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        break;
                                    case 4:
                                    case 5:
                                        global.leftParameter.dt.Rows[i][3] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][3]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.leftParameter.dt.Rows[i][4] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][4]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        global.leftParameter.dt.Rows[i][5] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][5]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.leftParameter.dt.Rows[i][6] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][6]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        global.leftParameter.dt.Rows[i][7] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][7]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.leftParameter.dt.Rows[i][8] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][8]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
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
                                    global.leftParameter.dt.Rows[i][3] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][3]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.leftParameter.dt.Rows[i][4] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][4]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    global.leftParameter.dt.Rows[i][7] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][7]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.leftParameter.dt.Rows[i][8] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][8]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    break;
                                case 32:
                                case 62:
                                case 63:
                                    global.leftParameter.dt.Rows[i][3] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][3]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.leftParameter.dt.Rows[i][4] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][4]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    global.leftParameter.dt.Rows[i][7] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][7]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.leftParameter.dt.Rows[i][8] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][8]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    break;
                                case 2:
                                    global.leftParameter.dt.Rows[i][3] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][3]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.leftParameter.dt.Rows[i][4] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][4]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    break;
                                case 4:
                                case 5:
                                    global.leftParameter.dt.Rows[i][3] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][3]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.leftParameter.dt.Rows[i][4] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][4]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    global.leftParameter.dt.Rows[i][5] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][5]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.leftParameter.dt.Rows[i][6] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][6]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    global.leftParameter.dt.Rows[i][7] = (Convert.ToSingle(global.leftParameter.dt.Rows[i][7]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.leftParameter.dt.Rows[i][8] = Convert.ToSingle(global.leftParameter.dt.Rows[i][8]) + Convert.ToSingle(Tb_ShiftingY.Text);
                                    break;
                            }
                        }
                    }
                }
                else if (MainWindow.PlatformIndex == 2)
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
                                        global.rightParameter.dt.Rows[i][3] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][3]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.rightParameter.dt.Rows[i][4] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][4]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        global.rightParameter.dt.Rows[i][7] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][7]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.rightParameter.dt.Rows[i][8] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][8]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        break;
                                    case 32:
                                    case 62:
                                    case 63:
                                        global.rightParameter.dt.Rows[i][3] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][3]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.rightParameter.dt.Rows[i][4] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][4]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        global.rightParameter.dt.Rows[i][7] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][7]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.rightParameter.dt.Rows[i][8] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][8]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        break;
                                    case 2:
                                        global.rightParameter.dt.Rows[i][3] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][3]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.rightParameter.dt.Rows[i][4] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][4]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        break;
                                    case 4:
                                    case 5:
                                        global.rightParameter.dt.Rows[i][3] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][3]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.rightParameter.dt.Rows[i][4] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][4]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        global.rightParameter.dt.Rows[i][5] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][5]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.rightParameter.dt.Rows[i][6] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][6]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                        global.rightParameter.dt.Rows[i][7] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][7]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                        global.rightParameter.dt.Rows[i][8] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][8]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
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
                                    global.rightParameter.dt.Rows[i][3] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][3]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.rightParameter.dt.Rows[i][4] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][4]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    global.rightParameter.dt.Rows[i][7] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][7]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.rightParameter.dt.Rows[i][8] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][8]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    break;
                                case 32:
                                case 62:
                                case 63:
                                    global.rightParameter.dt.Rows[i][3] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][3]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.rightParameter.dt.Rows[i][4] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][4]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    global.rightParameter.dt.Rows[i][7] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][7]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.rightParameter.dt.Rows[i][8] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][8]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    break;
                                case 2:
                                    global.rightParameter.dt.Rows[i][3] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][3]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.rightParameter.dt.Rows[i][4] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][4]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    break;
                                case 4:
                                case 5:
                                    global.rightParameter.dt.Rows[i][3] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][3]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.rightParameter.dt.Rows[i][4] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][4]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    global.rightParameter.dt.Rows[i][5] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][5]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.rightParameter.dt.Rows[i][6] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][6]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    global.rightParameter.dt.Rows[i][7] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][7]) - Convert.ToSingle(Tb_ShiftingX.Text)).ToString("f3");
                                    global.rightParameter.dt.Rows[i][8] = (Convert.ToSingle(global.rightParameter.dt.Rows[i][8]) + Convert.ToSingle(Tb_ShiftingY.Text)).ToString("f3");
                                    break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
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

        private void Cb_ShiftingAll_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_ShiftingStart.Text = "1";
                Tb_ShiftingStart.IsEnabled = false;
                if (MainWindow.PlatformIndex == 1)
                {
                    Tb_ShiftingEnd.Text = global.leftParameter.dt.Rows.Count.ToString();
                    Tb_ShiftingEnd.IsEnabled = false;
                }
                if (MainWindow.PlatformIndex == 2)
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
                if (MainWindow.PlatformIndex == 1)
                {
                    Tb_ShiftingEnd.Text = global.leftParameter.dt.Rows.Count.ToString();
                    Tb_ShiftingEnd.IsEnabled = true;
                }
                if (MainWindow.PlatformIndex == 2)
                {
                    Tb_ShiftingEnd.Text = global.rightParameter.dt.Rows.Count.ToString();
                    Tb_ShiftingEnd.IsEnabled = true;
                }
            }
            catch
            { }
        }

        private void Tb_ShiftingStart_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (MainWindow.PlatformIndex == 1)
                {
                    if (Convert.ToInt32(Tb_ShiftingStart.Text) < 1 || Convert.ToInt32(Tb_ShiftingStart.Text) > global.leftParameter.dt.Rows.Count)
                    {
                        Tb_ShiftingStart.Text = "1";
                    }
                }
                else if (MainWindow.PlatformIndex == 2)
                {
                    if (Convert.ToInt32(Tb_ShiftingStart.Text) < 1 || Convert.ToInt32(Tb_ShiftingStart.Text) > global.rightParameter.dt.Rows.Count)
                    {
                        Tb_ShiftingStart.Text = "1";
                    }
                }
            }
            catch { }
        }

        private void Tb_ShiftingEnd_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (MainWindow.PlatformIndex == 1)
                {
                    if (Convert.ToInt32(Tb_ShiftingEnd.Text) < 1 || Convert.ToInt32(Tb_ShiftingEnd.Text) > global.leftParameter.dt.Rows.Count)
                    {
                        Tb_ShiftingEnd.Text = global.leftParameter.dt.Rows.Count.ToString();
                    }
                }
                else if (MainWindow.PlatformIndex == 2)
                {
                    if (Convert.ToInt32(Tb_ShiftingEnd.Text) < 1 || Convert.ToInt32(Tb_ShiftingEnd.Text) > global.rightParameter.dt.Rows.Count)
                    {
                        Tb_ShiftingEnd.Text = global.rightParameter.dt.Rows.Count.ToString();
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

        private void OnTimedEvent1(Object source, System.Timers.ElapsedEventArgs e)
        {
            Dispatcher.Invoke(new Action(() =>
            {
                CopyInfoPopup.IsOpen = false;
            }));
        }

        private bool[] KEYPRESS = new bool[8] { true, true, true, true, true, true, true, true };
        private bool[] CTIME = new bool[8] { true, true, true, true, true, true, true, true };
        DateTime dt1 = DateTime.Now;
        public void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = true;
            if (e.Key == Key.Space)
            {
                //MainWindow.PlatformIndex = 2;
                if (MainWindow.PlatformIndex == 1)
                {
                    //global.leftParameter.KeySt = 1;
                    float curpos = 0;
                    int nAxis = 0;
                    PointF pointF = new PointF();
                    int PathType = 0;
                    switch (global.leftParameter.BtSt)
                    {
                        case 6:
                            global.leftParameter.KeySt = 1;
                            break;
                    }
                }
                else if (MainWindow.PlatformIndex == 2)
                {
                    //global.rightParameter.KeySt = 1;
                    float curpos = 0;
                    int nAxis = 0;
                    PointF pointF = new PointF();
                    int PathType = 0;
                    switch (global.leftParameter.BtSt)
                    {
                        case 6:
                            global.rightParameter.KeySt = 1;
                            break;
                    }
                }
            }
            else if (e.Key == Key.Left && Keyboard.Modifiers == ModifierKeys.Shift)
            {
                if (CTIME[0])
                {
                    dt1 = DateTime.Now;
                    CTIME[0] = false;
                }
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2.Subtract(dt1);
                if (ts.TotalMilliseconds > 800)
                {
                    KEYPRESS[0] = false;

                    if (MainWindow.PlatformIndex == 1 || MainWindow.PlatformIndex == 2)
                    {
                        try
                        {
                            int nAxis = global.systemParameter.iAxisX;
                            int dir = 1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_X);
                                zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_X);
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, 2f);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_X);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_X);
                                zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_X);
                                //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);

                                zmcaux.ZAux_Direct_Single_Vmove(global.motion.Handle, nAxis, dir);

                                //TrimSpeed += 0.01f;
                                //if (TrimSpeed > 0.5)
                                //    TrimSpeed = 0.5f;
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
            else if (e.Key == Key.Right && Keyboard.Modifiers == ModifierKeys.Shift)
            {
                if (CTIME[1])
                {
                    dt1 = DateTime.Now;
                    CTIME[1] = false;
                }
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2.Subtract(dt1);
                if (ts.TotalMilliseconds > 800)
                {
                    KEYPRESS[1] = false;

                    if (MainWindow.PlatformIndex == 1 || MainWindow.PlatformIndex == 2)
                    {
                        try
                        {
                            int nAxis = global.systemParameter.iAxisX;
                            int dir = -1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_X);
                                zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_X);
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, 2f);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_X);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_X);
                                zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_X);
                                //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                zmcaux.ZAux_Direct_Single_Vmove(global.motion.Handle, nAxis, dir);
                                //TrimSpeed += 0.01f;
                                //if (TrimSpeed > 0.5)
                                //    TrimSpeed = 0.5f;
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
            else if (e.Key == Key.Up && Keyboard.Modifiers == ModifierKeys.Shift)
            {
                if (CTIME[2])
                {
                    dt1 = DateTime.Now;
                    CTIME[2] = false;
                }
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2.Subtract(dt1);
                if (ts.TotalMilliseconds > 800)
                {
                    KEYPRESS[2] = false;

                    if (MainWindow.PlatformIndex == 1)
                    {
                        try
                        {
                            int nAxis = global.systemParameter.iAxisY1;
                            int dir = -1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y1);
                                zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y1);
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, 2f);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y1);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y1);
                                zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y1);
                                //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                zmcaux.ZAux_Direct_Single_Vmove(global.motion.Handle, nAxis, dir);
                                //TrimSpeed += 0.01f;
                                //if (TrimSpeed > 0.5)
                                //    TrimSpeed = 0.5f;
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
                    else if (MainWindow.PlatformIndex == 2)
                    {
                        try
                        {
                            int nAxis = global.systemParameter.iAxisY2;
                            int dir = -1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y2);
                                zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y2);
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, 2f);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y2);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y2);
                                zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y2);
                                //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                zmcaux.ZAux_Direct_Single_Vmove(global.motion.Handle, nAxis, dir);
                                //TrimSpeed += 0.01f;
                                //if (TrimSpeed > 0.5)
                                //    TrimSpeed = 0.5f;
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
                if (CTIME[3])
                {
                    dt1 = DateTime.Now;
                    CTIME[3] = false;
                }
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2.Subtract(dt1);
                if (ts.TotalMilliseconds > 800)
                {
                    KEYPRESS[3] = false;

                    if (MainWindow.PlatformIndex == 1)
                    {
                        try
                        {
                            int nAxis = global.systemParameter.iAxisY1;
                            int dir = 1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y1);
                                zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y1);
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, 2f);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y1);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y1);
                                zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y1);
                                //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                zmcaux.ZAux_Direct_Single_Vmove(global.motion.Handle, nAxis, dir);
                                //TrimSpeed += 0.01f;
                                //if (TrimSpeed > 0.5)
                                //    TrimSpeed = 0.5f;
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
                    else if (MainWindow.PlatformIndex == 2)
                    {
                        try
                        {
                            int nAxis = global.systemParameter.iAxisY2;
                            int dir = 1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y2);
                                zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y2);
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, 2f);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y2);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y2);
                                zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y2);
                                //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                zmcaux.ZAux_Direct_Single_Vmove(global.motion.Handle, nAxis, dir);
                                //TrimSpeed += 0.01f;
                                //if (TrimSpeed > 0.5)
                                //    TrimSpeed = 0.5f;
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
                if (CTIME[4])
                {
                    dt1 = DateTime.Now;
                    CTIME[4] = false;
                }
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2.Subtract(dt1);
                if (ts.TotalMilliseconds > 800)
                {
                    KEYPRESS[4] = false;

                    if (MainWindow.PlatformIndex == 1 || MainWindow.PlatformIndex == 2)
                    {
                        try
                        {
                            int nAxis = global.systemParameter.iAxisX;
                            int dir = 1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_X);
                                zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_X);
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, 0.5f);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_X);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_X);
                                zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_X);
                                //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                zmcaux.ZAux_Direct_Single_Vmove(global.motion.Handle, nAxis, dir);
                                //TrimSpeed += 0.01f;
                                //if (TrimSpeed > 0.5)
                                //    TrimSpeed = 0.5f;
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
                if (CTIME[5])
                {
                    dt1 = DateTime.Now;
                    CTIME[5] = false;
                }
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2.Subtract(dt1);
                if (ts.TotalMilliseconds > 800)
                {
                    KEYPRESS[5] = false;

                    if (MainWindow.PlatformIndex == 1 || MainWindow.PlatformIndex == 2)
                    {
                        try
                        {
                            int nAxis = global.systemParameter.iAxisX;
                            int dir = -1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_X);
                                zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_X);
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, 0.5f);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_X);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_X);
                                zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_X);
                                //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                zmcaux.ZAux_Direct_Single_Vmove(global.motion.Handle, nAxis, dir);
                                //TrimSpeed += 0.01f;
                                //if (TrimSpeed > 0.5)
                                //    TrimSpeed = 0.5f;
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
                if (CTIME[6])
                {
                    dt1 = DateTime.Now;
                    CTIME[6] = false;
                }
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2.Subtract(dt1);
                if (ts.TotalMilliseconds > 800)
                {
                    KEYPRESS[6] = false;

                    if (MainWindow.PlatformIndex == 1)
                    {
                        try
                        {
                            int nAxis = global.systemParameter.iAxisY1;
                            int dir = -1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y1);
                                zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y1);
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, 0.5f);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y1);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y1);
                                zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y1);
                                //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                zmcaux.ZAux_Direct_Single_Vmove(global.motion.Handle, nAxis, dir);
                                //TrimSpeed += 0.01f;
                                //if (TrimSpeed > 0.5)
                                //    TrimSpeed = 0.5f;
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
                    else if (MainWindow.PlatformIndex == 2)
                    {
                        try
                        {
                            int nAxis = global.systemParameter.iAxisY2;
                            int dir = -1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y2);
                                zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y2);
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, 0.5f);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y2);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y2);
                                zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y2);
                                //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                zmcaux.ZAux_Direct_Single_Vmove(global.motion.Handle, nAxis, dir);
                                //TrimSpeed += 0.01f;
                                //if (TrimSpeed > 0.5)
                                //    TrimSpeed = 0.5f;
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
                if (CTIME[7])
                {
                    dt1 = DateTime.Now;
                    CTIME[7] = false;
                }
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2.Subtract(dt1);
                if (ts.TotalMilliseconds > 800)
                {
                    KEYPRESS[7] = false;

                    if (MainWindow.PlatformIndex == 1)
                    {
                        try
                        {
                            int nAxis = global.systemParameter.iAxisY1;
                            int dir = 1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y1);
                                zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y1);
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, 0.5f);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y1);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y1);
                                zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y1);
                                //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                zmcaux.ZAux_Direct_Single_Vmove(global.motion.Handle, nAxis, dir);
                                //TrimSpeed += 0.01f;
                                //if (TrimSpeed > 0.5)
                                //    TrimSpeed = 0.5f;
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
                    else if (MainWindow.PlatformIndex == 2)
                    {
                        try
                        {
                            int nAxis = global.systemParameter.iAxisY2;
                            int dir = 1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                                zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y2);
                                zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y2);
                                zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, 0.5f);
                                zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y2);
                                zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y2);
                                zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y2);
                                //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                                //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                                //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                                zmcaux.ZAux_Direct_Single_Vmove(global.motion.Handle, nAxis, dir);
                                //TrimSpeed += 0.01f;
                                //if (TrimSpeed > 0.5)
                                //    TrimSpeed = 0.5f;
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
            else if (e.Key == Key.A && Keyboard.Modifiers == ModifierKeys.Control)
            {
                if (Btn_Start.IsEnabled)
                    Btn_Start_Click(sender, e);
            }
            else if (e.Key == Key.B && Keyboard.Modifiers == ModifierKeys.Control)
            {
                if (Btn_Pause.IsEnabled)
                    Btn_Pause_Click(sender, e);
            }
            else if (e.Key == Key.C && Keyboard.Modifiers == ModifierKeys.Control)
            {
                if (Btn_Stop.IsEnabled)
                    Btn_Stop_Click(sender, e);
            }
            else if (e.Key == Key.E && Keyboard.Modifiers == ModifierKeys.Control)
            {
                if (Btn_Program5.IsEnabled)
                    Btn_Program5_Click(sender, e);
            }
            else if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control)
            {
                if (Btn_Program6.IsEnabled)
                    Btn_Program6_Click(sender, e);
            }
            else if (e.Key == Key.G && Keyboard.Modifiers == ModifierKeys.Control)
            {
                if (Btn_Program7.IsEnabled)
                    Btn_Program7_Click(sender, e);
            }
        }

        public void Window_PreviewKeyUp(object sender, KeyEventArgs e)
        {
            e.Handled = true;
            if (e.Key == Key.Left && Keyboard.Modifiers == ModifierKeys.Shift && KEYPRESS[0])
            {
                //KEYPRESS = false;
                if (MainWindow.PlatformIndex == 1 || MainWindow.PlatformIndex == 2)
                {
                    try
                    {
                        int nAxis = global.systemParameter.iAxisX;
                        int dir = 1;
                        if (global.motion.Handle != (IntPtr)0)
                        {
                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_X);
                            zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_X);
                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_X);
                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_X);
                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_X);
                            zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_X);
                            //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                            //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                            //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);

                            zmcaux.ZAux_Direct_Single_Move(global.motion.Handle, nAxis, dir * 0.5f);

                            //TrimSpeed += 0.01f;
                            //if (TrimSpeed > 0.5)
                            //    TrimSpeed = 0.5f;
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
            else if (e.Key == Key.Right && Keyboard.Modifiers == ModifierKeys.Shift && KEYPRESS[1])
            {
                //KEYPRESS = false;
                if (MainWindow.PlatformIndex == 1 || MainWindow.PlatformIndex == 2)
                {
                    try
                    {
                        int nAxis = global.systemParameter.iAxisX;
                        int dir = -1;
                        if (global.motion.Handle != (IntPtr)0)
                        {
                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_X);
                            zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_X);
                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_X);
                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_X);
                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_X);
                            zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_X);
                            //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                            //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                            //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                            zmcaux.ZAux_Direct_Single_Move(global.motion.Handle, nAxis, dir * 0.5f);
                            //TrimSpeed += 0.01f;
                            //if (TrimSpeed > 0.5)
                            //    TrimSpeed = 0.5f;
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
            else if (e.Key == Key.Up && Keyboard.Modifiers == ModifierKeys.Shift && KEYPRESS[2])
            {
                //KEYPRESS = false;
                if (MainWindow.PlatformIndex == 1)
                {
                    try
                    {
                        int nAxis = global.systemParameter.iAxisY1;
                        int dir = -1;
                        if (global.motion.Handle != (IntPtr)0)
                        {
                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y1);
                            zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y1);
                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Y1);
                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y1);
                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y1);
                            zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y1);
                            //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                            //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                            //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                            zmcaux.ZAux_Direct_Single_Move(global.motion.Handle, nAxis, dir * 0.5f);
                            //TrimSpeed += 0.01f;
                            //if (TrimSpeed > 0.5)
                            //    TrimSpeed = 0.5f;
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
                else if (MainWindow.PlatformIndex == 2)
                {
                    try
                    {
                        int nAxis = global.systemParameter.iAxisY2;
                        int dir = -1;
                        if (global.motion.Handle != (IntPtr)0)
                        {
                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y2);
                            zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y2);
                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Y2);
                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y2);
                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y2);
                            zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y2);
                            //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                            //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                            //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                            zmcaux.ZAux_Direct_Single_Move(global.motion.Handle, nAxis, dir * 0.5f);
                            //TrimSpeed += 0.01f;
                            //if (TrimSpeed > 0.5)
                            //    TrimSpeed = 0.5f;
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
            else if (e.Key == Key.Down && Keyboard.Modifiers == ModifierKeys.Shift && KEYPRESS[3])
            {
                //KEYPRESS = true;
                if (MainWindow.PlatformIndex == 1)
                {
                    try
                    {
                        int nAxis = global.systemParameter.iAxisY1;
                        int dir = 1;
                        if (global.motion.Handle != (IntPtr)0)
                        {
                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y1);
                            zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y1);
                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Y1);
                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y1);
                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y1);
                            zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y1);
                            //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                            //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                            //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                            zmcaux.ZAux_Direct_Single_Move(global.motion.Handle, nAxis, dir * 0.5f);
                            //TrimSpeed += 0.01f;
                            //if (TrimSpeed > 0.5)
                            //    TrimSpeed = 0.5f;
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
                else if (MainWindow.PlatformIndex == 2)
                {
                    try
                    {
                        int nAxis = global.systemParameter.iAxisY2;
                        int dir = 1;
                        if (global.motion.Handle != (IntPtr)0)
                        {
                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y2);
                            zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y2);
                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Y2);
                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y2);
                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y2);
                            zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y2);
                            //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                            //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                            //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                            zmcaux.ZAux_Direct_Single_Move(global.motion.Handle, nAxis, dir * 0.5f);
                            //TrimSpeed += 0.01f;
                            //if (TrimSpeed > 0.5)
                            //    TrimSpeed = 0.5f;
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
            else if (e.Key == Key.Left && KEYPRESS[4])
            {
                //KEYPRESS = true;
                if (MainWindow.PlatformIndex == 1 || MainWindow.PlatformIndex == 2)
                {
                    try
                    {
                        int nAxis = global.systemParameter.iAxisX;
                        int dir = 1;
                        if (global.motion.Handle != (IntPtr)0)
                        {
                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_X);
                            zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_X);
                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_X);
                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_X);
                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_X);
                            zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_X);
                            //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                            //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                            //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                            zmcaux.ZAux_Direct_Single_Move(global.motion.Handle, nAxis, dir * TrimSpeed);
                            //TrimSpeed += 0.01f;
                            //if (TrimSpeed > 0.5)
                            //    TrimSpeed = 0.5f;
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
            else if (e.Key == Key.Right && KEYPRESS[5])
            {
                //KEYPRESS = true;
                if (MainWindow.PlatformIndex == 1 || MainWindow.PlatformIndex == 2)
                {
                    try
                    {
                        int nAxis = global.systemParameter.iAxisX;
                        int dir = -1;
                        if (global.motion.Handle != (IntPtr)0)
                        {
                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_X);
                            zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_X);
                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_X);
                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_X);
                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_X);
                            zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_X);
                            //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                            //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                            //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                            zmcaux.ZAux_Direct_Single_Move(global.motion.Handle, nAxis, dir * TrimSpeed);
                            //TrimSpeed += 0.01f;
                            //if (TrimSpeed > 0.5)
                            //    TrimSpeed = 0.5f;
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
            else if (e.Key == Key.Up && KEYPRESS[6])
            {
                //KEYPRESS = true;
                if (MainWindow.PlatformIndex == 1)
                {
                    try
                    {
                        int nAxis = global.systemParameter.iAxisY1;
                        int dir = -1;
                        if (global.motion.Handle != (IntPtr)0)
                        {
                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y1);
                            zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y1);
                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Y1);
                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y1);
                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y1);
                            zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y1);
                            //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                            //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                            //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                            zmcaux.ZAux_Direct_Single_Move(global.motion.Handle, nAxis, dir * TrimSpeed);
                            //TrimSpeed += 0.01f;
                            //if (TrimSpeed > 0.5)
                            //    TrimSpeed = 0.5f;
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
                else if (MainWindow.PlatformIndex == 2)
                {
                    try
                    {
                        int nAxis = global.systemParameter.iAxisY2;
                        int dir = -1;
                        if (global.motion.Handle != (IntPtr)0)
                        {
                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y2);
                            zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y2);
                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Y2);
                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y2);
                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y2);
                            zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y2);
                            //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                            //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                            //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                            zmcaux.ZAux_Direct_Single_Move(global.motion.Handle, nAxis, dir * TrimSpeed);
                            //TrimSpeed += 0.01f;
                            //if (TrimSpeed > 0.5)
                            //    TrimSpeed = 0.5f;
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
            else if (e.Key == Key.Down && KEYPRESS[7])
            {
                //KEYPRESS = true;
                if (MainWindow.PlatformIndex == 1)
                {
                    try
                    {
                        int nAxis = global.systemParameter.iAxisY1;
                        int dir = 1;
                        if (global.motion.Handle != (IntPtr)0)
                        {
                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y1);
                            zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y1);
                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Y1);
                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y1);
                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y1);
                            zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y1);
                            //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                            //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                            //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                            zmcaux.ZAux_Direct_Single_Move(global.motion.Handle, nAxis, dir * TrimSpeed);
                            //TrimSpeed += 0.01f;
                            //if (TrimSpeed > 0.5)
                            //    TrimSpeed = 0.5f;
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
                else if (MainWindow.PlatformIndex == 2)
                {
                    try
                    {
                        int nAxis = global.systemParameter.iAxisY2;
                        int dir = 1;
                        if (global.motion.Handle != (IntPtr)0)
                        {
                            zmcaux.ZAux_Direct_SetAtype(global.motion.Handle, nAxis, 1);
                            zmcaux.ZAux_Direct_SetUnits(global.motion.Handle, nAxis, global.systemParameter.Units_Y2);
                            zmcaux.ZAux_Direct_SetLspeed(global.motion.Handle, nAxis, global.systemParameter.Lspeed_Y2);
                            zmcaux.ZAux_Direct_SetSpeed(global.motion.Handle, nAxis, global.systemParameter.Speed_Y2);
                            zmcaux.ZAux_Direct_SetAccel(global.motion.Handle, nAxis, global.systemParameter.Accel_Y2);
                            zmcaux.ZAux_Direct_SetDecel(global.motion.Handle, nAxis, global.systemParameter.Decel_Y2);
                            zmcaux.ZAux_Direct_SetSramp(global.motion.Handle, nAxis, global.systemParameter.Sramp_Y2);
                            //zmcaux.ZAux_Direct_SetDatumIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text)); //配置原点信号。ZMC系列默认OFF时信号有效，常开传感器需要反转输入口为ON
                            //zmcaux.ZAux_Direct_SetFwdIn(global.motion.Handle, nAxis, Convert.ToInt32(Tbx_Homeio_Z.Text));
                            //zmcaux.ZAux_Direct_SetRevIn(global.motion.Handle, nAxis, -1);
                            zmcaux.ZAux_Direct_Single_Move(global.motion.Handle, nAxis, dir * TrimSpeed);
                            //TrimSpeed += 0.01f;
                            //if (TrimSpeed > 0.5)
                            //    TrimSpeed = 0.5f;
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

            if (e.Key == Key.Left && Keyboard.Modifiers == ModifierKeys.Shift && !KEYPRESS[0])
            {
                //TrimSpeed = 0.01f;
                KEYPRESS[0] = true;
                CTIME[0] = true;
                if (MainWindow.PlatformIndex == 1 || MainWindow.PlatformIndex == 2)
                {
                    int nAxis = global.systemParameter.iAxisX;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);
                    }
                }
            }
            else if (e.Key == Key.Right && Keyboard.Modifiers == ModifierKeys.Shift && !KEYPRESS[1])
            {
                //TrimSpeed = 0.01f;
                KEYPRESS[1] = true;
                CTIME[1] = true;
                if (MainWindow.PlatformIndex == 1 || MainWindow.PlatformIndex == 2)
                {
                    int nAxis = global.systemParameter.iAxisX;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);
                    }
                }
            }
            else if (e.Key == Key.Up && Keyboard.Modifiers == ModifierKeys.Shift && !KEYPRESS[2])
            {
                //TrimSpeed = 0.01f;
                KEYPRESS[2] = true;
                CTIME[2] = true;
                if (MainWindow.PlatformIndex == 1)
                {
                    int nAxis = global.systemParameter.iAxisY1;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);
                    }
                }
                else if (MainWindow.PlatformIndex == 2)
                {
                    int nAxis = global.systemParameter.iAxisY2;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);
                    }
                }
            }
            else if (e.Key == Key.Down && Keyboard.Modifiers == ModifierKeys.Shift && !KEYPRESS[3])
            {
                //TrimSpeed = 0.01f;
                KEYPRESS[3] = true;
                CTIME[3] = true;
                if (MainWindow.PlatformIndex == 1)
                {
                    int nAxis = global.systemParameter.iAxisY1;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);
                    }
                }
                else if (MainWindow.PlatformIndex == 2)
                {
                    int nAxis = global.systemParameter.iAxisY2;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);
                    }
                }
            }
            else if (e.Key == Key.Left && !KEYPRESS[4])
            {
                //TrimSpeed = 0.01f;
                KEYPRESS[4] = true;
                CTIME[4] = true;
                if (MainWindow.PlatformIndex == 1 || MainWindow.PlatformIndex == 2)
                {
                    int nAxis = global.systemParameter.iAxisX;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);
                    }
                }
            }
            else if (e.Key == Key.Right && !KEYPRESS[5])
            {
                //TrimSpeed = 0.01f;
                KEYPRESS[5] = true;
                CTIME[5] = true;
                if (MainWindow.PlatformIndex == 1 || MainWindow.PlatformIndex == 2)
                {
                    int nAxis = global.systemParameter.iAxisX;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);
                    }
                }
            }
            else if (e.Key == Key.Up && !KEYPRESS[6])
            {
                //TrimSpeed = 0.01f;
                KEYPRESS[6] = true;
                CTIME[6] = true;
                if (MainWindow.PlatformIndex == 1)
                {
                    int nAxis = global.systemParameter.iAxisY1;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);
                    }
                }
                else if (MainWindow.PlatformIndex == 2)
                {
                    int nAxis = global.systemParameter.iAxisY2;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);
                    }
                }
            }
            else if (e.Key == Key.Down && !KEYPRESS[7])
            {
                //TrimSpeed = 0.01f;
                KEYPRESS[7] = true;
                CTIME[7] = true;
                if (MainWindow.PlatformIndex == 1)
                {
                    int nAxis = global.systemParameter.iAxisY1;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);
                    }
                }
                else if (MainWindow.PlatformIndex == 2)
                {
                    int nAxis = global.systemParameter.iAxisY2;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);
                    }
                }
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

        private void Cb_MarkGroupSelect_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (Cb_MarkGroupSelect.SelectedIndex == -1 || string.IsNullOrEmpty(Cb_MarkGroupSelect.Text))
                    return;
                MSINDEX = Cb_MarkGroupSelect.SelectedIndex;
                MSELECT = true;
                EnabledUI(MainWindow.PlatformIndex, false);
                if (MainWindow.PlatformIndex == 1)
                {
                    ds[Convert.ToInt32(Cb_MarkGroupSelect.Text) - 1] = global.leftParameter.dt.Copy();
                    global.leftParameter.dt = ds[Cb_MarkGroupSelect.SelectedIndex].Copy();
                    for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                        global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                    RefreshDataGridFun();
                }
                else if (MainWindow.PlatformIndex == 2)
                {
                    ds[Convert.ToInt32(Cb_MarkGroupSelect.Text) - 1] = global.rightParameter.dt.Copy();
                    global.rightParameter.dt = ds[Cb_MarkGroupSelect.SelectedIndex].Copy();
                    for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                        global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                    RefreshDataGridFun();
                }
                //PLSTEP = 2;
                //Thread platformRunTread = new Thread(PlatformRunTreadFun);
                //platformRunTread.IsBackground = true;
                //platformRunTread.Start();
                PlatThreadParam platThreadParam = new PlatThreadParam();
                platThreadParam.PLSTEP = 2;
                platThreadParam.PlatformIndexT = MainWindow.PlatformIndex;
                Thread platformRunTread = new Thread(new ParameterizedThreadStart(PlatformRunTreadFun));
                platformRunTread.IsBackground = true;
                platformRunTread.Start(platThreadParam);
            }
            catch { }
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

        private void Cb_ShiftingAppoint_Checked(object sender, RoutedEventArgs e)
        {
            try
            {

                Tb_ShiftingStart.IsEnabled = false;
                Tb_ShiftingEnd.IsEnabled = false;
                Cb_ShiftingAll.IsEnabled = false;
                if (MainWindow.PlatformIndex == 1)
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
                else if (MainWindow.PlatformIndex == 2)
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

        public bool ShiftingAppointStatus;
        private void Cb_ShiftingAppoint_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                ShiftingAppointStatus = false;
                Tb_ShiftingStart.IsEnabled = true;
                Tb_ShiftingEnd.IsEnabled = true;
                Cb_ShiftingAll.IsEnabled = true;
                if (MainWindow.PlatformIndex == 1)
                {
                    global.leftParameter.sappointDt.Rows.Clear();
                    ShiftingAppointDataGrid.ItemsSource = global.leftParameter.sappointDt.DefaultView;
                    ShiftingAppointDataGrid.UpdateLayout();
                }
                else if (MainWindow.PlatformIndex == 2)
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
            if (MainWindow.PlatformIndex == 1)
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
            else if (MainWindow.PlatformIndex == 2)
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
    }
}
