using Seprays.Model.Localization;
using libzkfpcsharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ZMSYSTEM.Services;
using ZMSYSTEM.Common;
using Newtonsoft.Json.Linq;
using Seprays.Motion;
using Seprays.Platform;
using Seprays.Core;
using Seprays.Palletize;
using System.Reflection;
using Seprays.Cutting;
using Seprays.Model;
using Seprays.Cutting.Spindle;
using Seprays.Model.IOManage;
using Seprays.MES;
using Seprays.MES.Model;
using Seprays.Core.Log;
using Seprays.Apparatus;
using ZMSYSTEM.Altimetry;
using Seprays.Motion.GsMotion;
using Seprays.Model.Language;
using System.ComponentModel;
using System.Xml;
using System.Xml.Serialization;
using Seprays.Core.Control;
using Seprays.Model.Enum;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;

namespace ZMSYSTEM.UI
{
    /// <summary>
    /// LoadWindow.xaml 的交互逻辑
    /// </summary>
    public partial class LoadWindow : Window
    {
        private const string ThisFile = "LoadWindow";
       public System.Threading.Timer stTimer;
       public System.Threading.Timer stTimer1;
        private int STEP = 0;
        private int VALUE_MAX = 0;
        private int VALUE = 0;
        private int err = 0;
        //private MyConfigService configService;
        private  List<(string, string)> dl = new List<(string, string)>();

        public LoadWindow()
        {
            InitializeComponent();

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            //configService = MyConfigService.GetInstance();
            //if (configService.StartService() != 0)
            //{
            //    MessageBox.Show(LanguageHelper.LocalStr("ConfigModelFail"));
            //    System.Environment.Exit(1);
            //    return;
            //}
            //string sbuf = @"Config\DevDef.json";
            //if (configService.LoadConfig(CroppingConstant.CF_DEVDEF, sbuf) != 0)
            //{
            //    MessageBox.Show(LanguageHelper.LocalStr("ReadConfigFail") + sbuf);
            //}
            // JObject jUserDef = configService.GetTheConfigObj(CroppingConstant.CF_DEVDEF);
            global.Management = DeviceManagement.LoadFile();
            Thread.Sleep(100);
            ConfigSetting();
            Thread.Sleep(100);
            stTimer1 = new System.Threading.Timer(new TimerCallback(timer_OnTime1), null, 0, 50);
            stTimer = new System.Threading.Timer(new TimerCallback(timer_OnTime), null, 0, 60);
        }

        private void timer_OnTime(object state)   //System.Threading.Timer
        {
/*            var dl = new List<(string, string)>
            {
                ("LoadWindow","timer_OnTime"),
                ("VALUE",VALUE.ToString()),
            };
            DebugLog.AddLogger(dl, Level.Info);*/

            //dl.Clear();
            //dl.Add(("LoadWindow timer_OnTime VALUE", VALUE.ToString()));
            //DebugLog.AddLogger(dl, Level.Info);

            if (VALUE < VALUE_MAX)
                VALUE++;
            Dispatcher.Invoke(new Action(() => {
                Tb_Text.Text = VALUE.ToString() + "%";
                Pb_Text.Value = VALUE;
            }));
            if (VALUE == 100)
            {
                stTimer.Dispose();
                Dispatcher.Invoke(new Action(() => {
                    this.Close();
                }));
            }
        }

        private void timer_OnTime1(object state)   //System.Threading.Timer
        {
/*            var dl = new List<(string, string)>
            {
                ("LoadWindow","timer_OnTime1"),
                ("STEP",STEP.ToString()),
            };
            DebugLog.AddLogger(dl, Level.Info);*/

            //dl.Clear();
            //dl.Add(("LoadWindow timer_OnTime1 STEP", STEP.ToString()));
            //DebugLog.AddLogger(dl, Level.Info);

            switch (STEP)
            {
                case 0:
                    {
                       
                          STEP = 100;
                        Thread.Sleep(200);
                        //加载系统配置文件
                       // global.Management = DeviceManagement.LoadFile();
                        //if (!SystemCofigXml.LoadFile())
                        //{
                        //    Dispatcher.Invoke(new Action(() =>
                        //    {
                        //        ListBoxItem lbi = new ListBoxItem();
                        //        lbi.FontSize = 12;
                        //        lbi.Foreground = new SolidColorBrush(Color.FromRgb(65, 140, 240));
                        //        lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + System.Windows.Application.Current.Resources["CONFIG_READ_FAILED"] as string;
                        //        Lb_Text.Items.Add(lbi);
                        //    }));

                        //} 
                        MesProjectType mes = (MesProjectType)((int)global.Management.mesType);
                        global.mes = MesFactory.CreateInstance(mes);
                        //加载IO 配置文件 加载系统参数
                        SystemIO.Language = global.IndexLanguage;
                        global.systemIO = SystemIO.LoadFile(global.Management.deviceType.ToString());
                        CHangeLanguageTitle(global.IndexLanguage);
                        if (global.systemIO == null)
                        {
                            Dispatcher.Invoke(new Action(() =>
                            {
                                ListBoxItem lbi = new ListBoxItem();
                                lbi.FontSize = 12;
                                lbi.Foreground = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                                lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("系统IO配置表加载失败。");
                                Lb_Text.Items.Add(lbi);
                            }));
                            MainWindow.g_moduleErr[1] = false;
                        }

                        VALUE_MAX = 10;
                        STEP = 1;
                    }
                    break;
                case 1:
                    {
                        //初始化运动控制卡
                        STEP = 100;
                        Thread.Sleep(500);
                        Seprays.Motion.Interface.MotionType motionType = (Seprays.Motion.Interface.MotionType)((int)global.Management.motionType);
                        if (motionType == Seprays.Motion.Interface.MotionType.ZM)
                        {
                            global.motion = Seprays.Motion.AxisToolFactory.CreateInstance(motionType) as ZMMontion;
                            if (global.Management.ConType == Seprays.Model.Enum.MotionConType.PCI)
                            {
                                global.motion.ConnectDevices(4, "0", 20000, ref err);
                            }
                            else
                            {
                                global.motion.ConnectDevices(2, "192.168.0.11", 20000, ref err);
                            }
                        }
                        else if (motionType == Seprays.Motion.Interface.MotionType.GG)
                        {
                            global.motion = Seprays.Motion.AxisToolFactory.CreateInstance(motionType) as GTSMotion;
                            if (global.Management.ConType == Seprays.Model.Enum.MotionConType.PCI)
                            {
                                global.motion.ConnectDevices(4, "0", 20000, ref err);
                            }
                            var iOHelper = new SystemIOHelper();
                            iOHelper.BuildMapping(global.systemIO);
                            Dictionary<int, string> inputMap = iOHelper.GetInputMapping();
                            Dictionary<int, string> outputMap = iOHelper.GetOutputMapping();

                            ((GTSMotion) global.motion).SetIOMapping(inputMap, outputMap);
                            //global.motion.Debug = true;
                        }
            
                        VALUE_MAX = 20;

                        if (global.motion.Handle != (IntPtr)0)
                        {
                            Dispatcher.Invoke(new Action(() =>
                            {
                                ListBoxItem lbi = new ListBoxItem();
                                lbi.FontSize = 12;
                                lbi.Foreground = new SolidColorBrush(Color.FromRgb(65, 140, 240));
                                //  lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Common.Common.LocalStr("mes1");
                                lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("控制器链接成功");

                                Lb_Text.Items.Add(lbi);
                            }));
                            MainWindow.g_moduleErr[0] = true;
                        }
                        else
                        {
                            Dispatcher.Invoke(new Action(() =>
                            {
                                ListBoxItem lbi = new ListBoxItem();
                                lbi.FontSize = 12;
                                lbi.Foreground = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                                // lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Common.Common.LocalStr("mes2");
                                lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("控制器链接失败，请检测IP地址!");
                                Lb_Text.Items.Add(lbi);
                            }));
                            MainWindow.g_moduleErr[0] = false;
                        }
                        MainWindow.g_moduleErr[2] = true;

                        VALUE_MAX = 30;
                        STEP = 2;
                    }
                    break;
                case 2:
                    {
                        STEP = 100;
                     
                        Thread.Sleep(500);
                        //初始化相机
                        try
                        {
                            Seprays.Camera.CamreaType camreaType = (Seprays.Camera.CamreaType)((int)global.Management.camreaType);
                            global.cameraOne = Seprays.Camera.CamreaFactory.CreateCamrea(camreaType);
                            List<String> cameraList = global.cameraOne.EnumCamrea(ref err);

                            global.Camera_Ret = global.cameraOne.OpenCamrea(global.systemIO.Device.CameraOne.Address, "");
                            if (global.Camera_Ret)
                            {
                                global.cameraOne.UserSet("UserSetSelector", ref err);
                                global.cameraOne.UserSet("UserSetDefault", ref err);
                                global.cameraOne.SetTriggerMode(Seprays.Camera.TriggerMode.Off, ref err);

                                Dispatcher.Invoke(new Action(() =>
                                {
                                    ListBoxItem lbi = new ListBoxItem();
                                    lbi.FontSize = 12;
                                    lbi.Foreground = new SolidColorBrush(Color.FromRgb(65, 140, 240));
                                  //  lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Common.Common.LocalStr("mes10");
                                    lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("相机加载成功");
                                    Lb_Text.Items.Add(lbi);
                                }));
                                MainWindow.g_moduleErr[4] = true;
                            }
                            else
                            {
                                Dispatcher.Invoke(new Action(() =>
                                {
                                    ListBoxItem lbi = new ListBoxItem();
                                    lbi.FontSize = 12;
                                    lbi.Foreground = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                                    //     lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Common.Common.LocalStr("mes11");
                                    lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("相机加载失败");
                                    Lb_Text.Items.Add(lbi);
                                }));
                                MainWindow.g_moduleErr[4] = false;
                            }

                            if (global.systemIO.Device.CameraTwo.Enable)
                            {
                                global.cameraTwo = Seprays.Camera.CamreaFactory.CreateCamrea(camreaType);
                                global.Camera_Ret = global.cameraTwo.OpenCamrea(global.systemIO.Device.CameraTwo.Address, "");
                                if (global.Camera_Ret)
                                {
                                    global.cameraTwo.UserSet("UserSetSelector", ref err);
                                    global.cameraTwo.UserSet("UserSetDefault", ref err);
                                    global.cameraTwo.SetTriggerMode(Seprays.Camera.TriggerMode.Off, ref err);

                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        ListBoxItem lbi = new ListBoxItem();
                                        lbi.FontSize = 12;
                                        lbi.Foreground = new SolidColorBrush(Color.FromRgb(65, 140, 240));
                                        //     lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Common.Common.LocalStr("mes10");
                                        lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("相机加载成功");
                                        Lb_Text.Items.Add(lbi);
                                    }));
                                    MainWindow.g_moduleErr[4] = true;
                                }
                                else
                                {
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        ListBoxItem lbi = new ListBoxItem();
                                        lbi.FontSize = 12;
                                        lbi.Foreground = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                                        //   lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Common.Common.LocalStr("mes11");
                                        lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("相机加载失败");
                                        Lb_Text.Items.Add(lbi);
                                    }));
                                    MainWindow.g_moduleErr[4] = false;
                                }
                            }


                            if (global.systemIO.Device.CameraThree.Enable)
                            {
                                global.cameraThree = Seprays.Camera.CamreaFactory.CreateCamrea(camreaType);
                                global.Camera_Ret = global.cameraThree.OpenCamrea(global.systemIO.Device.CameraThree.Address, "");
                                if (global.Camera_Ret)
                                {
                                    global.cameraThree.UserSet("UserSetSelector", ref err);
                                    global.cameraThree.UserSet("UserSetDefault", ref err);
                                    global.cameraThree.SetTriggerMode(Seprays.Camera.TriggerMode.Off, ref err);

                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        ListBoxItem lbi = new ListBoxItem();
                                        lbi.FontSize = 12;
                                        lbi.Foreground = new SolidColorBrush(Color.FromRgb(65, 140, 240));
                                        //     lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Common.Common.LocalStr("mes10");
                                        lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("相机加载成功");
                                        Lb_Text.Items.Add(lbi);
                                    }));
                                    MainWindow.g_moduleErr[4] = true;
                                }
                                else
                                {
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        ListBoxItem lbi = new ListBoxItem();
                                        lbi.FontSize = 12;
                                        lbi.Foreground = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                                        //   lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Common.Common.LocalStr("mes11");
                                        lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("相机加载失败");
                                        Lb_Text.Items.Add(lbi);
                                    }));
                                    MainWindow.g_moduleErr[4] = false;
                                }
                            }
                        }
                        catch(Exception ex)
                        {
                            MyLog.ErrLog(" ERR:" + ex);
                            Dispatcher.Invoke(new Action(() =>
                            {
                                ListBoxItem lbi = new ListBoxItem();
                                lbi.FontSize = 12;
                                lbi.Foreground = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                                // lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Common.Common.LocalStr("mes11");
                                lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("相机加载失败");
                                Lb_Text.Items.Add(lbi);
                            }));
                            MainWindow.g_moduleErr[4] = false;
                        }
                        STEP = 3;
                        VALUE_MAX = 50;
                    }
                    break;
                case 3:
                    {
                        STEP = 100;
                        Thread.Sleep(500);
                        try
                        {
                            //初始化系统档案
                            BinaryFormatterClass.filename = System.Windows.Forms.Application.StartupPath + "\\SysParam.dat";
                            if (!File.Exists(BinaryFormatterClass.filename))//如果系统参数文件不存在
                            {
                                InitSysParam();
                            }
                            else
                            {
                                global.systemParameter = BinaryFormatterClass.Deserialize() as SystemParam;

                                if (global.systemParameter.Loss == null)
                                {
                                    global.systemParameter.Loss = new Seprays.Model.Project.SpindleLoss();
                                    global.systemParameter.Loss.StartSpeed = 800;
                                    global.systemParameter.Loss.RunSpeed = 800;
                                    global.systemParameter.Loss.Acc = 80;
                                    global.systemParameter.Loss.Dec = 40;
                                    global.systemParameter.Loss.StartPos = 2;
                                    global.systemParameter.Loss.EndPos = 22;
                                    global.systemParameter.Loss.Trips = 5;

                                }
                                if (global.systemParameter.deviationXY.X == 0 && global.systemParameter.deviationXY.Y == 0)
                                {
                                    global.systemParameter.deviationXY.X = 72.512f;
                                    global.systemParameter.deviationXY.Y = -1.281f;
                                }
                                if (global.systemParameter.deviationXY2.X == 0 && global.systemParameter.deviationXY2.Y == 0)
                                {
                                    global.systemParameter.deviationXY2.X = 72.512f;
                                    global.systemParameter.deviationXY2.Y = -1.281f;
                                }
                                if (global.systemParameter.ResolutionX == 0)
                                {
                                    global.systemParameter.ResolutionX = 0.00905f;
                                }
                                if (global.systemParameter.ResolutionY == 0)
                                {
                                    global.systemParameter.ResolutionY = 0.00905f;
                                }
                                if (global.systemParameter.ResolutionX2 == 0)
                                {
                                    global.systemParameter.ResolutionX2 = 0.00905f;
                                }
                                if (global.systemParameter.ResolutionY2 == 0)
                                {
                                    global.systemParameter.ResolutionY2 = 0.00905f;
                                }
                                if (global.systemParameter.CurSegmentNuber == 0)
                                {
                                    global.systemParameter.CurSegmentNuber = 1;
                                }
                                if (global.systemParameter.CurSegmentNuber2 == 0)
                                {
                                    global.systemParameter.CurSegmentNuber2 = 1;
                                }
                                if (global.systemParameter.CameraViewWidth == 0)
                                {
                                    global.systemParameter.CameraViewWidth = 1280;
                                }
                                if (global.systemParameter.CameraViewHeight == 0)
                                {
                                    global.systemParameter.CameraViewHeight = 1024;
                                }
                                if (global.systemParameter.CutterTotalNum == 0)
                                {
                                    global.systemParameter.CutterTotalNum = 12;
                                }
                                if (global.systemParameter.VacuumGroupQty < 1) 
                                {
                                    global.systemParameter.VacuumGroupQty = 4;
                                }
                                if (global.systemParameter.CutterDiameter ==0)
                                {
                                    global.systemParameter.CutterDiameter = 1f;
                                }

                                if (global.systemParameter.TransportLength_IX == 0)
                                {
                                    global.systemParameter.TransportLength_IX = 300;
                                }
                                if (global.systemParameter.TransportInterval_IX == 0)
                                {
                                    global.systemParameter.TransportInterval_IX = 300;
                                }

                                if (global.systemParameter.TransportLength_OX == 0)
                                {
                                    global.systemParameter.TransportLength_OX = 300;
                                }
                                if (global.systemParameter.TransportInterval_OX == 0)
                                {
                                    global.systemParameter.TransportInterval_OX = 300;
                                }

                                if (global.systemParameter.WXTransportLengt == 0)
                                {
                                    global.systemParameter.WXTransportLengt = 300;
                                }
                                if (global.systemParameter.WXTransportInterval == 0)
                                {
                                    global.systemParameter.WXTransportInterval = 300;
                                }

                                //反转输入IO是否需要反转
                                if (global.systemIO != null)
                                {
                                    int err = 0;

                                    Type t = global.systemIO.Input.GetType();
                                    FieldInfo[] PropertyList = t.GetFields();
                                    foreach (FieldInfo item in PropertyList)
                                    {
                                        IOConfig value = (IOConfig)item.GetValue(global.systemIO.Input);
                                        if (value != null && value.enable)
                                        {
                                            if (value.reverse)
                                                global.motion.SetInvertInput(value.index, 1, ref err);
                                            else
                                                global.motion.SetInvertInput(value.index, 0, ref err);
                                        }
                                    }
                                }

                            }
                            //初始化轴号
                            if (!Common.Common.InitSystemAxisNo())
                            {
                                Dispatcher.Invoke(new Action(() =>
                                {
                                    ListBoxItem lbi = new ListBoxItem();
                                    lbi.FontSize = 12;
                                    lbi.Foreground = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                                    lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("系统IO配置表加载失败。");
                                    Lb_Text.Items.Add(lbi);
                                }));
                                MainWindow.g_moduleErr[1] = false;
                            }


                            Dispatcher.Invoke(new Action(() =>
                            {
                                ListBoxItem lbi = new ListBoxItem();
                                lbi.FontSize = 12;
                                lbi.Foreground = new SolidColorBrush(Color.FromRgb(65, 140, 240));
                               // lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Common.Common.LocalStr("mes3");
                              lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("系统参数加载成功");

                                Lb_Text.Items.Add(lbi);
                            }));
                            MainWindow.g_moduleErr[1] = true;
                        }
                        catch (Exception ex)
                        {
                            MyLog.ErrLog(" ERR:" + ex);
                            InitSysParam();
                            Dispatcher.Invoke(new Action(() =>
                            {
                                ListBoxItem lbi = new ListBoxItem();
                                lbi.FontSize = 12;
                                lbi.Foreground = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                              //  lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Common.Common.LocalStr("mes4");
                                lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("系统参数加载失败");
                                Lb_Text.Items.Add(lbi);
                            }));
                            MainWindow.g_moduleErr[1] = false;
                        }
                        //加载左右切割档案
                        try
                        {
                            MainWindow.mainWindow.LoadParamData();//加载左右切割模形
                            Dispatcher.Invoke(new Action(() =>
                            {
                                ListBoxItem lbi = new ListBoxItem();
                                lbi.FontSize = 12;
                                lbi.Foreground = new SolidColorBrush(Color.FromRgb(65, 140, 240));
                               // lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Common.Common.LocalStr("mes8");
                                lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("界面数据加载成功");
                                Lb_Text.Items.Add(lbi);
                            }));
                            MainWindow.g_moduleErr[3] = true;
                        }
                        catch
                        {
                            Dispatcher.Invoke(new Action(() =>
                            {
                                ListBoxItem lbi = new ListBoxItem();
                                lbi.FontSize = 12;
                                lbi.Foreground = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                                // lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Common.Common.LocalStr("mes9");
                                lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("界面数据加载失败");
                                Lb_Text.Items.Add(lbi);
                            }));
                            MainWindow.g_moduleErr[3] = false;
                        }

                        VALUE_MAX = 70;
                        Dispatcher.Invoke(new Action(() =>
                        {
                            ListBoxItem lbi = new ListBoxItem();
                            lbi.FontSize = 12;
                            lbi.Foreground = new SolidColorBrush(Color.FromRgb(65, 140, 240));
                            // lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Common.Common.LocalStr("mes7");
                            lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("系统状态加载成功");
                            Lb_Text.Items.Add(lbi);
                        }));
                        VALUE_MAX = 60;
                        STEP = 4;
                    }
                    break;

                case 4:
                    {
                        STEP = 100;
                        //根据设备类型初始化参数
                        Common.Common.InitDevicesParam();
                        MainWindow.g_moduleErr[2] = true;
                        global.systemParameter.bSaveOrgData = false;  //初始时不保存切割数据数据
                        //初始化主轴 
                        if (!Common.Common.InitSpindle())
                        {
                            Dispatcher.Invoke(new Action(() =>
                            {
                                ListBoxItem lbi = new ListBoxItem();
                                lbi.FontSize = 12;
                                lbi.Foreground = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                                lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("主轴控制器加载失败:");
                                Lb_Text.Items.Add(lbi);
                            }));
                            MainWindow.g_moduleErr[2] = false;
                        }
                        STEP = 5;
                    }
                    break;
                case 5:
                    {
                        STEP = 100;
                        Thread.Sleep(500);
                        try
                        {
                            try
                            {
                                // 待完成---平台控制类需要重写 
                                //左平台初始化
                                {
                                    global.SystemAxisParamList = new Dictionary<int, AxisParameter>();
                                    //初始化平台
                                    global.LPlat = PlatformFactory.CreateInstance(global.Devices);
                                    global.LPlat.PlatName = 1;
                                   //global.LPlat.bDustCollValyClose = true;
                                    Platform pf = new Platform();
                                    pf.AxisIndex = global.systemParameter.iAxisY1;

                                    pf.Cover = global.systemParameter.CoverPlate;
                                    pf.StarIO = global.systemIO.Input.LeftPlatBtn.index;
                                    pf.DiameterIO = global.systemIO.Input.LeftCutterCheck.index;
                                    PlateIo pio = new PlateIo();
                                    pio.up = global.systemIO.Output.CoverUp.index;
                                    pio.down = global.systemIO.Output.CoverDown.index;
                                    pio.open = global.systemIO.Output.CoverOpen.index;
                                    pio.close = global.systemIO.Output.CoverClose.index;
                                    pio.DustCollectBogie = global.systemIO.Output.DustClosed.index;
                                    if (global.systemIO.Output.FixCylDnPos1 != null)
                                    {
                                        pio.fixUp = global.systemIO.Output.FixCylDnPos1.index;
                                        pio.fixDown = global.systemIO.Output.FixCylDnPos1.index;
                                    }
                                    pf.ioSet = pio;

                                    AxisParameter ap = Common.Common.InitializationController(pf.AxisIndex);
                                    ap.Enable = global.systemIO.Output.EnableY1.index;
                                    pf.Axispara = ap;
                                    global.LPlat.Init(pf, global.systemParameter, global.systemIO, global.motion);
                                }
                                //右平台初始化
                                if (global.IsDoublePlat)
                                {
                                    global.RPlat = PlatformFactory.CreateInstance(global.Devices);
                                    global.RPlat.PlatName = 2;
                                     //global.RPlat.bDustCollValyClose = true;
                                    Platform pf = new Platform();
                                    pf.AxisIndex = global.systemParameter.iAxisY2;
                                    pf.Cover = global.systemParameter.CoverPlate;
                                    pf.StarIO = global.systemIO.Input.RightPlatBtn.index;
                                    pf.DiameterIO = global.systemIO.Input.RightCutterCheck.index;
                                    PlateIo pio = new PlateIo();
                                    pio.up = global.systemIO.Output.CoverUp2.index;
                                    pio.down = global.systemIO.Output.CoverDown2.index;
                                    pio.open = global.systemIO.Output.CoverOpen2.index;
                                    pio.close = global.systemIO.Output.CoverClose2.index;
                                    pio.DustCollectBogie = global.systemIO.Output.DustClosed.index;
                                    if (global.systemIO.Output.FixCylDnPos2 != null)
                                    {
                                        pio.fixUp = global.systemIO.Output.FixCylDnPos2.index;
                                        pio.fixDown = global.systemIO.Output.FixCylDnPos2.index;
                                    }
                                    pf.ioSet = pio;

                                    AxisParameter ap = Common.Common.InitializationController(pf.AxisIndex);
                                    ap.Enable = global.systemIO.Output.EnableY2.index;
                                    pf.Axispara = ap;
                                    global.RPlat.Init(pf, global.systemParameter, global.systemIO, global.motion);

                                }
                                else if (!global.IsDoublePlat && global.systemParameter.iAxisY2 != -1)
                                {
                                    Common.Common.InitializationController(global.systemParameter.iAxisY2);
                                    global.motion.SetOutput(global.systemIO.Output.EnableY2.index, 1, ref err);
                                }

                                //左切割模块初始化
                                if (global.systemParameter.iAxisX != -1)
                                {
                                    Common.Common.InitializationController(global.systemParameter.iAxisX);
                                }
                                if (global.systemParameter.iAxisZ != -1)
                                {
                                    Common.Common.InitializationController(global.systemParameter.iAxisZ);
                                }
                                if (global.systemParameter.spindlesType == SpindlesType.Saw)
                                {
                                    if (global.systemParameter.iAxisR != -1)
                                    {
                                        Common.Common.InitializationController(global.systemParameter.iAxisR);
                                    }
                                }
                                else if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    if (global.systemParameter.iAxisX2 != -1)
                                    {
                                        Common.Common.InitializationController(global.systemParameter.iAxisX2);
                                    }
                                    if (global.systemParameter.iAxisZ2 != -1)
                                    {
                                        Common.Common.InitializationController(global.systemParameter.iAxisZ2);
                                    }
                                }
                                else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                                {
                                    if (global.systemParameter.iAxisZ2 != -1)
                                    {
                                        Common.Common.InitializationController(global.systemParameter.iAxisZ2);
                                    }
                                    if (global.systemParameter.iAxisR != -1)
                                    {
                                        Common.Common.InitializationController(global.systemParameter.iAxisR);
                                    }
                                    //Common.Common.InitializationController(global.systemParameter.iAxisS);
                                }
                                global.LCut = CutTaskFactory.CreateInstance(global.Devices);
                                global.LCut.InitCutTask(global.leftParameter, global.systemParameter, global.systemIO,
                                    global.motion, global.LPlat, global.LeftSpindle,global.LeftSawSpindle, global.IsOnLine, ref err);
                                global.LCut.CutIndex = 1;
                                //右切割模块初始化
                                if (global.IsDoublePlat)
                                {
                                    global.RCut = CutTaskFactory.CreateInstance(global.Devices);
                                    global.RCut.InitCutTask(global.rightParameter, global.systemParameter, global.systemIO,
                                        global.motion, global.RPlat, global.RightSpindle, global.RightSawSpindle, global.IsOnLine, ref err);
                                    global.RCut.CutIndex = 2;
                                }

                                bool ret = true;
                                //移载模块初始化
                                if (global.IsOnLine)
                                {
                                    //加载移栽
                                    global.palletize = PalletizeFactory.CreateInstance(global.Devices);
                                   
                                    {
                                        //初始化移栽轴下放到运动控制
                                        if (global.systemParameter.iAxisMX != -1)
                                        {
                                            Common.Common.InitializationController(global.systemParameter.iAxisMX);
                                        }
                                        if (global.systemParameter.iAxisMX2 != -1)
                                        {
                                            Common.Common.InitializationController(global.systemParameter.iAxisMX2);
                                        }
                                        if (global.systemParameter.iAxisMY != -1)
                                        {
                                            Common.Common.InitializationController(global.systemParameter.iAxisMY);
                                        }
                                        if (global.systemParameter.iAxisMZ != -1)
                                        {
                                            Common.Common.InitializationController(global.systemParameter.iAxisMZ);
                                        }
                                        if (global.systemParameter.iAxisMZ2 != -1)
                                        {
                                            Common.Common.InitializationController(global.systemParameter.iAxisMZ2);
                                        }
                                        if (global.systemParameter.iAxisMR != -1)
                                        {
                                            Common.Common.InitializationController(global.systemParameter.iAxisMR);
                                        }
                                        if (global.systemParameter.iAxisCJ != -1)
                                        {
                                            Common.Common.InitializationController(global.systemParameter.iAxisCJ);
                                        }
                                        if (global.systemParameter.iAxisRF != -1)
                                        {
                                            Common.Common.InitializationController(global.systemParameter.iAxisRF);
                                        }
                                        if (global.systemParameter.iAxisOP != -1)
                                        {
                                            Common.Common.InitializationController(global.systemParameter.iAxisOP);
                                        }
                                        if (!global.Management.EnablePLC)
                                        {
                                            if (global.systemParameter.iAxisIX != -1)
                                            {
                                                Common.Common.InitializationController(global.systemParameter.iAxisIX);
                                            }
                                            if (global.systemParameter.iAxisIX2 != -1)
                                            {
                                                Common.Common.InitializationController(global.systemParameter.iAxisIX2);
                                            }
                                            if (global.systemParameter.iAxisIY != -1)
                                            {
                                                Common.Common.InitializationController(global.systemParameter.iAxisIY);
                                            }
                                            if (global.systemParameter.iAxisOX != -1)
                                            {
                                                Common.Common.InitializationController(global.systemParameter.iAxisOX);
                                            }
                                            if (global.systemParameter.iAxisOY != -1)
                                            {
                                                Common.Common.InitializationController(global.systemParameter.iAxisOY);
                                            }
                                            if (global.systemParameter.iAxisWX != -1)
                                            {
                                                Common.Common.InitializationController(global.systemParameter.iAxisWX);
                                            }
                                        }

                                        global.motion.InitAxis(new List<AxisParameter>(global.SystemAxisParamList.Values), ref err);

                                        if (global.Management.EnablePLC)
                                        {
                                            //初始化PLC 轴
                                            if (global.systemParameter.iAxisIX != -1)
                                            {
                                                Common.Common.InitPLCAxis(global.systemParameter.iAxisIX);
                                            }
                                            if (global.systemParameter.iAxisIY != -1)
                                            {
                                                Common.Common.InitPLCAxis(global.systemParameter.iAxisIY);
                                            }
                                            if (global.systemParameter.iAxisOX != -1)
                                            {
                                                Common.Common.InitPLCAxis(global.systemParameter.iAxisOX);
                                            }
                                            if (global.systemParameter.iAxisOY != -1)
                                            {
                                                Common.Common.InitPLCAxis(global.systemParameter.iAxisOY);
                                            }
                                            if (global.systemParameter.iAxisWX != -1)
                                            {
                                                Common.Common.InitPLCAxis(global.systemParameter.iAxisWX);
                                            }
                                            global.plc.InitAxis(new List<AxisParameter>(global.PLCAxisParamList.Values), ref err);
                                        }
                                        //初始化移载配置
                                        err = 0;
                                        ret = global.palletize.Init(global.leftParameter, global.systemParameter, global.systemIO, global.motion,
                                              global.plc, global.LPlat, global.RPlat,global.PType, ref err);

                                    }
                                    if (ret)
                                    {
                                        Dispatcher.Invoke(new Action(() =>
                                        {
                                            ListBoxItem lbi = new ListBoxItem();
                                            lbi.FontSize = 12;
                                            lbi.Foreground = new SolidColorBrush(Color.FromRgb(65, 140, 240));
                                            // lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Common.Common.LocalStr("mes5");
                                            lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("轴参数设置成功");
                                            Lb_Text.Items.Add(lbi);
                                        }));
                                        MainWindow.g_moduleErr[9] = true;
                                    }
                                    else
                                    {
                                        Dispatcher.Invoke(new Action(() =>
                                        {
                                            ListBoxItem lbi = new ListBoxItem();
                                            lbi.FontSize = 12;
                                            lbi.Foreground = new SolidColorBrush(Color.FromRgb(65, 140, 240));
                                            lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("轴参数初始化失败"); // Common.Common.LocalStr("mes5");
                                        Lb_Text.Items.Add(lbi);
                                        }));
                                        MainWindow.g_moduleErr[9] = false;
                                    }
                                }
                                else
                                {
                                    MainWindow.g_moduleErr[9] = true;
                                    global.motion.InitAxis(new List<AxisParameter>(global.SystemAxisParamList.Values), ref err);
                                    global.palletize = PalletizeFactory.CreateInstance(global.Devices);
                                    ret = global.palletize.Init(global.leftParameter, global.systemParameter, global.systemIO, global.motion,
                                             global.plc, global.LPlat, global.RPlat, global.PType, ref err);
                                }

                            }
                            catch
                            {
                                Dispatcher.Invoke(new Action(() =>
                                {
                                    ListBoxItem lbi = new ListBoxItem();
                                    lbi.FontSize = 12;
                                    lbi.Foreground = new SolidColorBrush(Color.FromRgb(65, 140, 240));
                                    lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("轴参数初始化失败"); // Common.Common.LocalStr("mes5");
                                Lb_Text.Items.Add(lbi);
                                }));
                                MainWindow.g_moduleErr[9] = false;
                            }

                        }
                        catch
                        {
                            Dispatcher.Invoke(new Action(() =>
                            {
                                ListBoxItem lbi = new ListBoxItem();
                                lbi.FontSize = 12;
                                lbi.Foreground = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                                //lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Common.Common.LocalStr("mes6");
                                lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("轴参数设置失败");
                                Lb_Text.Items.Add(lbi);
                            }));
                            MainWindow.g_moduleErr[2] = false;
                        }
                        if (global.systemParameter.SinglePlatMode)
                        {
                            if ((Seprays.Motion.Interface.MotionType)((int)global.Management.motionType) == Seprays.Motion.Interface.MotionType.ZM)
                            {
                                if (global.RPlat != null)
                                {
                                    global.motion.AddAxis(global.RPlat.DevParameter.AxisIndex, global.LPlat.DevParameter.AxisIndex, ref err);

                                }
                                else if (!global.IsDoublePlat)
                                {
                                    global.motion.AddAxis(global.systemParameter.iAxisY2, global.systemParameter.iAxisY1, ref err);
                                }
                            }
                            //轴叠加运动，1轴 运动叠加到 3轴,ADDAX 指令叠加的是脉冲个数
                            //转换关系：叠加轴运动距离* 叠加轴 UNITS / 被叠加轴 UNITS = 被叠加轴运动距离。
                            //假设轴 A 的 UNITS 是 100，轴 B 的 UNITS 是 50，叠加轴运动 100,把轴 A 的运动叠加到轴 B，此时轴 A 显示运动了 100，轴 B 运动了100 * 100 / 50 = 200。
                            //把轴 B 的运动叠加到轴 A，此时轴 B 显示运动了 100，轴 A 运动了100 * 50 / 100 = 50。轴之间不能相互同时叠加，A 叠加到 B 后，B 不能再叠加到 A。
                            //支持串联叠加，A 运动叠加到 B，B 在叠加到 C。支持并联叠加，A 运动同时叠加到 B、C。叠加时速度从被叠加轴开始变化，加减速按照叠加轴加减速及两轴 units比例确定。
                            //ADDAX 在轴 MTYPE 为 FRAME 或 REFRAME 的时候不起作用。
                        }
                        else
                        {
                            if (global.RPlat != null)
                            {
                                if ((Seprays.Motion.Interface.MotionType)((int)global.Management.motionType) == Seprays.Motion.Interface.MotionType.ZM)
                                {
                                    global.motion.AddAxis(global.RPlat.DevParameter.AxisIndex, -1, ref err);
                                }
                            }

                        }
                        VALUE_MAX = 85;
                        STEP = 6;
                    }
                    break;
                case 6:
                    {
                        STEP = 100;
                   
                        //Thread.Sleep(500);
                        //global.SsMg = SystemStatusManager.GetInstance();
                        //global.SsMg.StartService();
                        //Thread.Sleep(500);
                        //MainWindow.Zmtdm = ZMTaskDispatchManager.GetInstance();
                        //MainWindow.Zmtdm.StartService();

                        if (global.Management.Fingerprint)
                        {
                            VALUE_MAX = 90;
                            STEP = 7;
                        }
                        else
                        {
                            VALUE_MAX = 95;
                            STEP = 8;
                            //  stTimer1.Dispose();
                        }
                    }
                    break;
                case 7:
                    {
                        if (global.Management.Fingerprint)
                        {
                            try
                            {
                                STEP = 100;
                                Thread.Sleep(500);
                                int ret = zkfperrdef.ZKFP_ERR_OK;
                                if ((ret = zkfp2.Init()) == zkfperrdef.ZKFP_ERR_OK)
                                {
                                    int nCount = zkfp2.GetDeviceCount();
                                    if (nCount > 0)
                                    {
                                        if (IntPtr.Zero == (MainWindow.mDevHandle = zkfp2.OpenDevice(0)))
                                        {
                                            //MessageBox.Show("OpenDevice fail");
                                            Dispatcher.Invoke(new Action(() =>
                                            {
                                                ListBoxItem lbi = new ListBoxItem();
                                                lbi.FontSize = 12;
                                                lbi.Foreground = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                                                lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("-->打开指纹仪失败");
                                                Lb_Text.Items.Add(lbi);
                                            }));
                                            MainWindow.g_moduleErr[6] = false;
                                            VALUE_MAX = 95;
                                            STEP = 7;
                                            stTimer1.Dispose();
                                            break;
                                        }
                                        else
                                        {
                                            MainWindow.g_moduleErr[6] = true;
                                        }
                                        if (IntPtr.Zero == (MainWindow.mDBHandle = zkfp2.DBInit()))
                                        {
                                            //MessageBox.Show("Init DB fail");
                                            zkfp2.CloseDevice(MainWindow.mDevHandle);
                                            MainWindow.mDevHandle = IntPtr.Zero;
                                            Dispatcher.Invoke(new Action(() =>
                                            {
                                                ListBoxItem lbi = new ListBoxItem();
                                                lbi.FontSize = 12;
                                                lbi.Foreground = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                                                lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("初始化指纹仪DB失败");
                                                Lb_Text.Items.Add(lbi);
                                            }));
                                            MainWindow.g_moduleErr[7] = false;
                                            VALUE_MAX = 95;
                                            STEP = 7;
                                            //stTimer1.Dispose();
                                            break;
                                        }
                                        else
                                        {
                                            MainWindow.g_moduleErr[7] = true;
                                        }
                                        MainWindow.mainWindow.InitFingerprint();//初始化指纹识别线程
                                        Dispatcher.Invoke(new Action(() =>
                                        {
                                            ListBoxItem lbi = new ListBoxItem();
                                            lbi.FontSize = 12;
                                            lbi.Foreground = new SolidColorBrush(Color.FromRgb(65, 140, 240));
                                            lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("-->指纹仪加载成功");
                                            Lb_Text.Items.Add(lbi);
                                        }));
                                        MainWindow.g_moduleErr[5] = true;
                                    }
                                    else
                                    {
                                        zkfp2.Terminate();
                                        //MessageBox.Show("No device connected!");
                                        Dispatcher.Invoke(new Action(() =>
                                        {
                                            ListBoxItem lbi = new ListBoxItem();
                                            lbi.FontSize = 12;
                                            lbi.Foreground = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                                            lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("没有指纹仪可链接");
                                            Lb_Text.Items.Add(lbi);
                                        }));
                                        MainWindow.g_moduleErr[6] = false;
                                    }
                                }
                                else
                                {
                                    //MessageBox.Show("Initialize fail, ret=" + ret + " !");
                                    Dispatcher.Invoke(new Action(() =>
                                    {
                                        ListBoxItem lbi = new ListBoxItem();
                                        lbi.FontSize = 12;
                                        lbi.Foreground = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                                        lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("-->指纹仪初始化失败");
                                        Lb_Text.Items.Add(lbi);
                                    }));
                                    MainWindow.g_moduleErr[5] = false;
                                }
                            }
                            catch { }
                            VALUE_MAX = 95;
                            STEP = 8;
                        }
                        //stTimer1.Dispose();
                    }  break;
                case 8:
                    {
                        STEP = 100;
                        Thread.Sleep(200);
                        if (global.Management.ConType == Seprays.Model.Enum.MotionConType.PCI)
                        {
                            if (!Common.Common.CheckAxisEnable(ref err))
                            {
                                Common.Common.WriteMessage(true, ThisFile, "Load", (int)SystemErr.Err_None, Lang.T("控制卡上电初始化超时"));
                                MainWindow.g_moduleErr[0] = false;
                            }
                        }
                        //初始化系统相关固定参数
                        DebugLog.DebugModel = global.systemParameter.DebugLog;
                        global.CutterTotalNum = global.systemParameter.CutterTotalNum;
                        global. CameraView_Width = global.systemParameter.CameraViewWidth;
                        global. CameraView_Height = global.systemParameter.CameraViewHeight;
                        global.systemParameter.motionType = global.Management.motionType;
                        uint m_uret = 0;
                        //初始化系统相关IO状态设置
                        if (global.motion.Handle != (IntPtr)0)
                        {
                            Common.Common.LightingControlAndBuzzer(true, false, false, 0, ref err);//开黄灯，停蜂鸣器
                            //global.motion.SetOutput(global.systemIO.Output.SpindleHome.index, 1, ref err);
                        }
                        if (global.systemIO.Input.AirPressure.enable)
                        {
                            global.motion.GetInput(global.systemIO.Input.AirPressure.index, ref m_uret, ref err);//主气压检测信号
                            if (m_uret == 1)
                            {
                                Common.Common.WriteMessage(true, ThisFile, "Load", (int)SystemErr.Err_None, Lang.T("系统:  主气压达标"));
                                MainWindow.g_moduleErr[8] = true;
                            }
                            else
                            {
                                Common.Common.WriteMessage(false, ThisFile, "Load", (int)SystemErr.Err_AirPressure_Alarm, Lang.T("系统:  主气压未达标"));
                                MainWindow.g_moduleErr[8] = false;
                            }
                        }
                        else
                        {
                            MainWindow.g_moduleErr[8] = true;
                        }
                        global.Init();

                        //关闭安全门锁
                       Common.Common. SwitchSafeDoorLock(false, ref err);

                        VALUE_MAX = 99;
                        STEP = 9;
                       // stTimer1.Dispose();
                    }
                    break;
                case 9: // 扫码枪 风速测试
                    {
                      
                        STEP = 100;
                        if (global.systemParameter.ScanCodeType == ScannerType.OPT_IDB1)
                        {
                            if (global.scanner2.Enable)
                            {
                                if (string.IsNullOrWhiteSpace(global.systemParameter.ScanIP2)) global.systemParameter.ScanIP2 = "192.169.10.11";
                                global.scanner2.UpdateParameter(global.systemParameter.ScanIP2);
                                if (!global.scanner2.Open(null, ref err)) 
                                    Common.Common.WriteMessage(false, ThisFile, "Load", (int)SystemErr.Err_Scanner2_Init_Error, Lang.T("扫码枪2初始化失败"));
                            }
                            if (global.scanner.Enable)
                            {
                                if (string.IsNullOrWhiteSpace(global.systemParameter.ScanIP)) global.systemParameter.ScanIP = "192.169.10.21";
                                global.scanner.UpdateParameter(global.systemParameter.ScanIP);
                                if (!global.scanner.Open(null, ref err)) Common.Common.WriteMessage(false, ThisFile, "Load", (int)SystemErr.Err_Scanner_Init_Error, Lang.T("扫码枪初始化失败"));
                            }
                        }
                       
                        if(global.systemParameter.AltimetryCheck)
                        {
                           if(! LaserAltimetry.InitLaser())
                                Common.Common.WriteMessage(false, ThisFile, "Load", (int)SystemErr.Err_Scanner_Init_Error, Lang.T("激光传感器初始化失败"));
                        }

                        if(global.systemParameter.bUseWind)
                        {
                            if (string.IsNullOrWhiteSpace(global.systemParameter.WindCom)) global.systemParameter.WindCom = "COM1";
                            if(!global.UpWindTest.SetPortPar(global.systemParameter.WindCom)) 
                            Common.Common.WriteMessage(false, ThisFile, "Load", (int)SystemErr.Err_UpWindTest_Init_Error, Lang.T("上集尘风速测试仪初始化失败"));
                            else
                             if (!global.UpWindTest.IsStart) global.UpWindTest.StartRead();

                        }
                        if (global.systemParameter.bUseWind2)
                        {
                            if (string.IsNullOrWhiteSpace(global.systemParameter.WindCom2)) global.systemParameter.WindCom2 = "COM1";
                            if (!global.DnWindTest.SetPortPar(global.systemParameter.WindCom2))
                                Common.Common.WriteMessage(false, ThisFile, "Load", (int)SystemErr.Err_DnWindTest_Init_Error, Lang.T("下集尘风速测试仪初始化失败"));
                            else
                               if (!global.DnWindTest.IsStart) global.DnWindTest.StartRead();

                        }


                        if (global.systemParameter.bUseChiefTest)
                        {
                            if (string.IsNullOrWhiteSpace(global.systemParameter.ChiefTestCom)) global.systemParameter.ChiefTestCom = "COM1";
                            if (!global.SpindleMonitor.InitParameter(global.systemParameter.ChiefTestCom)) 
                                Common.Common.WriteMessage(false, ThisFile, "Load", (int)SystemErr.Err_SpindleMonitor_Init_Error, Lang.T("主轴监控初始化失败"));
                            else
                                global.SpindleMonitor.Open(null);

                        }

                        if (global.systemParameter.bUseChiefTest2)
                        {
                            if (string.IsNullOrWhiteSpace(global.systemParameter.ChiefTestCom2)) global.systemParameter.ChiefTestCom2 = "COM1";
                            if (!global.SpindleMonitor2.InitParameter(global.systemParameter.ChiefTestCom2))
                                Common.Common.WriteMessage(false, ThisFile, "Load", (int)SystemErr.Err_Spindle2Monitor_Init_Error, Lang.T("主轴2监控初始化失败"));
                            else
                                global.SpindleMonitor.Open(null);

                        }
                        //这段是测试扫码的
                        //string str = "";
                        //global.scanner.StartScanner(ref str, ref err);
                        //Common.Common.WriteMessage(false, ThisFile, "Load", (int)SystemErr.Err_None, " Barcde1:  " + str);
                        //global.scanner2.StartScanner(ref str, ref err);
                        //Common.Common.WriteMessage(false, ThisFile, "Load", (int)SystemErr.Err_None, " Barcde2:  " + str);
                        VALUE_MAX = 100;
                        STEP = 100;
                        stTimer1.Dispose();
                    }
                    break;
            }

        }

        private void InitSysParam()//空参数文档初始化
        {

            //加载PLC轴配置参数

            global.systemParameter = new SystemParam();
            //初始化轴号
            if (!Common.Common.InitSystemAxisNo())
            {
                Dispatcher.Invoke(new Action(() =>
                {
                    ListBoxItem lbi = new ListBoxItem();
                    lbi.FontSize = 12;
                    lbi.Foreground = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                    lbi.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("系统IO配置表加载失败。");
                    Lb_Text.Items.Add(lbi);
                }));
                MainWindow.g_moduleErr[1] = false;
            }


            global.systemParameter.Units_Z = (float)125;
            global.systemParameter.Lspeed_Z = (float)0;
            global.systemParameter.Speed_Z = (float)20;
            global.systemParameter.Accel_Z = (float)100;
            global.systemParameter.Decel_Z = (float)100;
            global.systemParameter.Sramp_Z = (float)0;
            global.systemParameter.Step_Z = (float)1;
            global.systemParameter.UnitsH_Z = (float)125;
            global.systemParameter.LspeedH_Z = (float)0;
            global.systemParameter.SpeedH_Z = (float)20;
            global.systemParameter.AccelH_Z = (float)100;
            global.systemParameter.DecelH_Z = (float)100;
            global.systemParameter.CreepH_Z = (float)10;
            global.systemParameter.Homeio_Z = 90;

            global.systemParameter.Units_X = (float)125;
            global.systemParameter.Lspeed_X = (float)0;
            global.systemParameter.Speed_X = (float)20;
            global.systemParameter.Accel_X = (float)100;
            global.systemParameter.Decel_X = (float)100;
            global.systemParameter.Sramp_X = (float)0;
            global.systemParameter.Step_X = (float)1;
            global.systemParameter.UnitsH_X = (float)125;
            global.systemParameter.LspeedH_X = (float)0;
            global.systemParameter.SpeedH_X = (float)20;
            global.systemParameter.AccelH_X = (float)100;
            global.systemParameter.DecelH_X = (float)100;
            global.systemParameter.CreepH_X = (float)10;
            global.systemParameter.Homeio_X = 85;

            global.systemParameter.Units_Y1 = (float)125;
            global.systemParameter.Lspeed_Y1 = (float)0;
            global.systemParameter.Speed_Y1 = (float)20;
            global.systemParameter.Accel_Y1 = (float)100;
            global.systemParameter.Decel_Y1 = (float)100;
            global.systemParameter.Sramp_Y1 = (float)0;
            global.systemParameter.Step_Y1 = (float)1;
            global.systemParameter.UnitsH_Y1 = (float)125;
            global.systemParameter.LspeedH_Y1 = (float)0;
            global.systemParameter.SpeedH_Y1 = (float)20;
            global.systemParameter.AccelH_Y1 = (float)100;
            global.systemParameter.DecelH_Y1 = (float)100;
            global.systemParameter.CreepH_Y1 = (float)10;
            global.systemParameter.Homeio_Y1 = 80;

            global.systemParameter.Units_Y2 = (float)125;
            global.systemParameter.Lspeed_Y2 = (float)0;
            global.systemParameter.Speed_Y2 = (float)20;
            global.systemParameter.Accel_Y2 = (float)100;
            global.systemParameter.Decel_Y2 = (float)100;
            global.systemParameter.Sramp_Y2 = (float)0;
            global.systemParameter.Step_Y2 = (float)1;
            global.systemParameter.UnitsH_Y2 = (float)125;
            global.systemParameter.LspeedH_Y2 = (float)0;
            global.systemParameter.SpeedH_Y2 = (float)20;
            global.systemParameter.AccelH_Y2 = (float)100;
            global.systemParameter.DecelH_Y2 = (float)100;
            global.systemParameter.CreepH_Y2 = (float)10;
            global.systemParameter.Homeio_Y2 = 25;

            global.systemParameter.Units_R = (float)125;
            global.systemParameter.Lspeed_R = (float)0;
            global.systemParameter.Speed_R = (float)20;
            global.systemParameter.Accel_R = (float)100;
            global.systemParameter.Decel_R = (float)100;
            global.systemParameter.Sramp_R = (float)0;
            global.systemParameter.Step_R = (float)1;
            global.systemParameter.UnitsH_R = (float)125;
            global.systemParameter.LspeedH_R = (float)0;
            global.systemParameter.SpeedH_R = (float)20;
            global.systemParameter.AccelH_R = (float)100;
            global.systemParameter.DecelH_R = (float)100;
            global.systemParameter.CreepH_R = (float)10;
            global.systemParameter.Homeio_R = 25;

            global.systemParameter.Units_MX = (float)125;
            global.systemParameter.LspeedH_MX = (float)0;
            global.systemParameter.Speed_MX = (float)20;
            global.systemParameter.Accel_MX = (float)100;
            global.systemParameter.Decel_MX = (float)100;
            global.systemParameter.Sramp_MX = (float)0;
            global.systemParameter.Step_MX = (float)1;
            global.systemParameter.UnitsH_MX = (float)125;
            global.systemParameter.LspeedH_MX = (float)0;
            global.systemParameter.SpeedH_MX = (float)20;
            global.systemParameter.AccelH_MX = (float)100;
            global.systemParameter.DecelH_MX = (float)100;
            global.systemParameter.CreepH_MX = (float)10;
            global.systemParameter.Homeio_MX = 70;

            global.systemParameter.Units_MZ = (float)125;
            global.systemParameter.LspeedH_MZ = (float)0;
            global.systemParameter.Speed_MZ = (float)20;
            global.systemParameter.Accel_MZ = (float)100;
            global.systemParameter.Decel_MZ = (float)100;
            global.systemParameter.Sramp_MZ = (float)0;
            global.systemParameter.Step_MZ = (float)1;
            global.systemParameter.UnitsH_MZ = (float)125;
            global.systemParameter.LspeedH_MZ = (float)0;
            global.systemParameter.SpeedH_MZ = (float)20;
            global.systemParameter.AccelH_MZ = (float)100;
            global.systemParameter.DecelH_MZ = (float)100;
            global.systemParameter.CreepH_MZ = (float)10;
            global.systemParameter.Homeio_MZ = 75;

            global.systemParameter.Units_MY = (float)125;
            global.systemParameter.LspeedH_MY = (float)0;
            global.systemParameter.Speed_MY = (float)20;
            global.systemParameter.Accel_MY = (float)100;
            global.systemParameter.Decel_MY = (float)100;
            global.systemParameter.Sramp_MY = (float)0;
            global.systemParameter.Step_MY = (float)1;
            global.systemParameter.UnitsH_MY = (float)125;
            global.systemParameter.LspeedH_MY = (float)0;
            global.systemParameter.SpeedH_MY = (float)20;
            global.systemParameter.AccelH_MY = (float)100;
            global.systemParameter.DecelH_MY = (float)100;
            global.systemParameter.CreepH_MY = (float)10;
            global.systemParameter.Homeio_MY = 70;

            global.systemParameter.Units_MR = (float)125;
            global.systemParameter.LspeedH_MR = (float)0;
            global.systemParameter.Speed_MR = (float)20;
            global.systemParameter.Accel_MR = (float)100;
            global.systemParameter.Decel_MR = (float)100;
            global.systemParameter.Sramp_MR = (float)0;
            global.systemParameter.Step_MR = (float)1;
            global.systemParameter.UnitsH_MR = (float)125;
            global.systemParameter.LspeedH_MR = (float)0;
            global.systemParameter.SpeedH_MR = (float)20;
            global.systemParameter.AccelH_MR = (float)100;
            global.systemParameter.DecelH_MR = (float)100;
            global.systemParameter.CreepH_MR = (float)10;
            global.systemParameter.Homeio_MR = 70;

            global.systemParameter.Units_IX = (float)1000;
            global.systemParameter.LspeedH_IX = (float)0;
            global.systemParameter.Speed_IX = (float)50;
            global.systemParameter.Accel_IX = (float)100;
            global.systemParameter.Decel_IX = (float)100;
            global.systemParameter.Sramp_IX = (float)0;
            global.systemParameter.Step_IX = (float)1;
            global.systemParameter.UnitsH_IX = (float)1000;
            global.systemParameter.LspeedH_IX = (float)0;
            global.systemParameter.SpeedH_IX = (float)20;
            global.systemParameter.AccelH_IX = (float)100;
            global.systemParameter.DecelH_IX = (float)100;
            global.systemParameter.CreepH_IX = (float)10;


            global.systemParameter.Units_OX = (float)1000;
            global.systemParameter.LspeedH_OX = (float)0;
            global.systemParameter.Speed_OX = (float)50;
            global.systemParameter.Accel_OX = (float)100;
            global.systemParameter.Decel_OX = (float)100;
            global.systemParameter.Sramp_OX = (float)0;
            global.systemParameter.Step_OX = (float)1;
            global.systemParameter.UnitsH_OX = (float)1000;
            global.systemParameter.LspeedH_OX = (float)0;
            global.systemParameter.SpeedH_OX = (float)20;
            global.systemParameter.AccelH_OX = (float)100;
            global.systemParameter.DecelH_OX = (float)100;
            global.systemParameter.CreepH_OX = (float)10;


            global.systemParameter.Units_IY = (float)1000;
            global.systemParameter.LspeedH_IY = (float)0;
            global.systemParameter.Speed_IY = (float)50;
            global.systemParameter.Accel_IY = (float)100;
            global.systemParameter.Decel_IY = (float)100;
            global.systemParameter.Sramp_IY = (float)0;
            global.systemParameter.Step_IY = (float)1;
            global.systemParameter.UnitsH_IY = (float)1000;
            global.systemParameter.LspeedH_IY = (float)0;
            global.systemParameter.SpeedH_IY = (float)20;
            global.systemParameter.AccelH_IY = (float)100;
            global.systemParameter.DecelH_IY = (float)100;
            global.systemParameter.CreepH_IY = (float)10;
            global.systemParameter.Homeio_IY = 64;


            global.systemParameter.Units_OY = (float)1000;
            global.systemParameter.LspeedH_OY = (float)0;
            global.systemParameter.Speed_OY = (float)50;
            global.systemParameter.Accel_OY = (float)100;
            global.systemParameter.Decel_OY = (float)100;
            global.systemParameter.Sramp_OY = (float)0;
            global.systemParameter.Step_OY = (float)1;
            global.systemParameter.UnitsH_OY = (float)1000;
            global.systemParameter.LspeedH_OY = (float)0;
            global.systemParameter.SpeedH_OY = (float)20;
            global.systemParameter.AccelH_OY = (float)100;
            global.systemParameter.DecelH_OY = (float)100;
            global.systemParameter.CreepH_OY = (float)10;
            global.systemParameter.Homeio_OY = 67;



            global.systemParameter.CurSegmentNuber = 1;
            //for (int i = 0; i < 100; i++)
            //    global.systemParameter.InNums[i] = i;
            //for (int i = 0; i < 12; i++)
            //    global.systemParameter.OutNums[i] = i;
            //for (int i = 48; i < 64; i++)
            //    global.systemParameter.OutNums[i - 36] = i;

            //for (int i = 0; i < 100; i++)
            //    global.systemParameter.InvertInNums[i] = false;
            //if (global.systemParameter.InNums == null)
            //{
            //global.systemParameter.InNums = new int[100];
            //for (int i = 0; i < 24; i++)
            //    global.systemParameter.InNums[i] = i;
            //for (int i = 32; i < 96; i++)
            //    global.systemParameter.InNums[i] = i;
            ////}
            ////if (global.systemParameter.OutNums == null)
            ////{
            //global.systemParameter.OutNums = new int[100];
            //for (int i = 0; i < 8; i++)
            //    global.systemParameter.OutNums[i] = i;
            //for (int i = 32; i < 96; i++)
            //    global.systemParameter.OutNums[i] = i;

            //global.systemParameter.InvertInNums = new bool[100];
            //for (int i = 0; i < 100; i++)
            //    global.systemParameter.InvertInNums[i] = false;

            //反转输入IO是否需要反转
            if (global.systemIO != null)
            {
                int err = 0;

                Type t = global.systemIO.Input.GetType();
                FieldInfo[] PropertyList = t.GetFields();
                foreach (FieldInfo item in PropertyList)
                {
                    IOConfig value = (IOConfig)item.GetValue(global.systemIO.Input);
                    if (value!=null && value.enable)
                    {
                        if (value.reverse)
                            global.motion.SetInvertInput(value.index, 1, ref err);
                        else
                            global.motion.SetInvertInput(value.index, 0, ref err);
                    }
                }
            }
            if ((Seprays.Motion.Interface.MotionType)((int)global.Management.motionType) == Seprays.Motion.Interface.MotionType.ZM)
            {
                if (global.systemParameter.SinglePlatMode)
                {
                    global.motion.AddAxis(3, 1, ref err);
                }
                else
                {
                    global.motion.AddAxis(3, -1, ref err);
                }
            }

        }



        private void Window_Closed(object sender, EventArgs e)
        {
            stTimer.Dispose();
            stTimer1.Dispose();
            Common.PublicModelMethod.FlushMemory();
        }
        private void ConfigSetting()
        {
            string xmlFilePath = System.AppDomain.CurrentDomain.BaseDirectory+"SystemIo.xml"; // XML文件路径
            XmlDocument xmlDoc = new XmlDocument();
        
            xmlDoc.Load(xmlFilePath);
            List<SystemIO> listStu = Seprays.Model.IOManage.DeviceManagement.DESerializer<List<SystemIO>>(xmlDoc.InnerXml);
            SystemIO system=new SystemIO();
            bool bDiff = false;
            for (int i = 0; i < listStu.Count; i++)
            {
                if (listStu[i].DeviceType == global.Management.deviceType.ToString())
                {
                 
                    system = listStu[i];
                }
            }
            //读取INPUT口
            Type INPUT = system.Input.GetType();
            FieldInfo[] PropertyListIN = INPUT.GetFields();
            foreach (FieldInfo item in PropertyListIN)
            {

                IOConfig value = (IOConfig)item.GetValue(system.Input);
                if (value == null)
                {
                    bDiff = true;
                    item.SetValue(system.Input, new IOConfig());
                }
            }

            //读取OUTPUT口
            Type OUTPUT = system.Output.GetType();
            FieldInfo[] PropertyListOUT = OUTPUT.GetFields();
            foreach (FieldInfo item in PropertyListOUT)
            {

                IOConfig value = (IOConfig)item.GetValue(system.Output);
                if (value == null)
                {
                    bDiff = true;
                    item.SetValue(system.Output, new IOConfig());
                }
            }

            //读取AXIS口
            Type AXIS = system.Axis.GetType();
            FieldInfo[] PropertyListAXIS = AXIS.GetFields();
            foreach (FieldInfo item in PropertyListAXIS)
            {

                AxisConfig value = (AxisConfig)item.GetValue(system.Axis);
                if (value == null)
                {
                    bDiff = true;
                    item.SetValue(system.Axis, new AxisConfig());
                }
            }

            //读取DEVICE
            Type DEVICE = system.Device.GetType();
            FieldInfo[] PropertyListDEVICE = DEVICE.GetFields();
            foreach (FieldInfo item in PropertyListDEVICE)
            {

                DeviceConfig value = (DeviceConfig)item.GetValue(system.Device);
                if (value == null)
                {
                    bDiff = true;
                    item.SetValue(system.Device, new DeviceConfig());
                }
            }





            //重新写入
            if (bDiff)
            {
                xmlDoc.RemoveAll();
                xmlDoc = null;
                string strxml = Seprays.Model.IOManage.DeviceManagement.XmlSerialize<List<SystemIO>>(listStu, xmlFilePath);

               
            }


            ////SystemIO currIO = new SystemIO();
            //string description = null;
            //bool bHave = false;
            ////这是模组里面的
            //var fieldsInput = typeof(Seprays.Model.InputIO).GetFields();
            //var fieldsOutput = typeof(Seprays.Model.OutputIO).GetFields();
            //var fieldsAxis = typeof(Seprays.Model.AxisParm).GetFields();
            //var fieldsDevices= typeof(Seprays.Model.DeviceConfig).GetFields();
            ////这个是XML里面的
            //Type IOIN = global.systemIO.Input.GetType();
            //FieldInfo[] PropertyIOIN = IOIN.GetFields();
         


            ////这个是XML里面的
            //Type IOOUT = global.systemIO.Output.GetType();
            //FieldInfo[] PropertyIOOUT = IOOUT.GetFields();
            //PropertyIOOUT = fieldsInput;




            //foreach (var field in fieldsInput)
            //{
            //    if (global.IndexLanguage == 1)
            //        description = field.GetCustomAttribute<DescriptionEn>()?.Description;
            //    else
            //        description = field.GetCustomAttribute<DescriptionAttribute>()?.Description;

            //    bHave = false;
            //    foreach (FieldInfo item in PropertyIOIN)
            //        {
            //            IOConfig value = (IOConfig)item.GetValue(global.systemIO.Input);
            //           if(value.name== description)
            //                {
            //                    bHave = true;
            //                    continue;
            //                }


            //         }
            //    if(bHave==false)
            //    {
            //        PropertyIOIN.
            //        IOConfig NewIO = new IOConfig();
            //        NewIO.name = description; NewIO.index = -1; NewIO.enable = false;


            //    }


            //}

        }
        private static string ResolveIoDescription(FieldInfo item)
        {
            string zh = item.GetCustomAttribute<DescriptionAttribute>()?.Description;
            if (string.IsNullOrEmpty(zh)) return null;
            if (Lang.IsDefaultChinese) return zh;

            string translated = Lang.T(zh);
            if (!string.Equals(translated, zh, StringComparison.Ordinal)) return translated;

            // 若当前语言包未收录该 IO 描述，优先回退到 [DescriptionEn]
            string en = item.GetCustomAttribute<DescriptionEn>()?.Description;
            return !string.IsNullOrEmpty(en) ? en : zh;
        }

        private void CHangeLanguageTitle(int languageIndex)
        {
            string msg = "";
            if (global.systemIO != null)
            {
                //读取in口 
                Type IOIN = global.systemIO.Input.GetType();
                FieldInfo[] PropertyList = IOIN.GetFields();
                foreach (FieldInfo item in PropertyList)
                {
                    IOConfig value = (IOConfig)item.GetValue(global.systemIO.Input);
                    string description = ResolveIoDescription(item);

                    if (description == null)
                    {
                        msg = Lang.T("模块版本不正确") + ":" + "Seprays.Model.dll";
                        Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
                    }

                    value.name = description;
                    if (value.enable == true && value.index == -1)
                    {
                        msg = Lang.T("输入配置错误") + ":" + description;
                        Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
                    }
                }
                //读取out口
                Type INOUT = global.systemIO.Output.GetType();
                PropertyList = INOUT.GetFields();
                foreach (FieldInfo item in PropertyList)
                {
                    IOConfig value = (IOConfig)item.GetValue(global.systemIO.Output);
                    string description = ResolveIoDescription(item);

                    if (description == null)
                    {
                        msg = Lang.T("模块版本不正确") + ":" + "Seprays.Model.dll";
                        Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
                    }
                    value.name = description;
                    if (value.enable == true && value.index == -1)
                    {
                        msg = Lang.T("输出配置错误") + ":" + description;
                        Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
                    }
                }
                //读取Axis
                Type axis = global.systemIO.Axis.GetType();
                PropertyList = axis.GetFields();
                foreach (FieldInfo item in PropertyList)
                {
                    Seprays.Model.AxisConfig value = (Seprays.Model.AxisConfig)item.GetValue(global.systemIO.Axis);
                    string description = ResolveIoDescription(item);
                    if (description == null)
                    {
                        msg = Lang.T("模块版本不正确") + ":" + "Seprays.Model.dll";
                        Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
                    }

                    value.Name = description;
                    if (value.Enable == true && value.Index == -1)
                    {
                        msg = Lang.T("轴配置错误") + ":" + description;
                        Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
                    }
                }

                //读取硬件配置
                Type device = global.systemIO.Device.GetType();
                PropertyList = device.GetFields();
                foreach (FieldInfo item in PropertyList)
                {
                    Seprays.Model.DeviceConfig value = (Seprays.Model.DeviceConfig)item.GetValue(global.systemIO.Device);
                    string description = ResolveIoDescription(item);

                    if (description == null)
                    {
                        msg = Lang.T("模块版本不正确") + ":" + "Seprays.Model.dll";
                        Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
                    }

                    value.Name = description;
                    if (value.Enable == true && value.Address == "-1")
                    {
                        msg = Lang.T("硬件配置错误") + ":" + description;
                        Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
                    }
                }
            }
        }



    }
}
