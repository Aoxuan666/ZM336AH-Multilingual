using Seprays.Model.Localization;
using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Timers;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using ZMSYSTEM.Font;
using libzkfpcsharp;
using System.Diagnostics;
using ZMSYSTEM.Services;
using Seprays.Motion;
using Seprays.Platform;
using Seprays.Camera;
using Seprays.Core;
using ZMSYSTEM.Common;
using ZMSYSTEM.UI.Pages;
using SoftwareActivation;
using System.Net;
using System.Reflection.Emit;
using Seprays.Core.Control;
using Seprays.Core.ThreadManage;
using System.Security.AccessControl;
using System.Security.Principal;
using Seprays.Core.Tools;
using Seprays.Model;
using ZMSYSTEM.MES;
using Seprays.SoftCore;
using Seprays.Core.Log;
using Seprays.Model.Project;
using Seprays.Palletize;
using Seprays.Cutting.Interface;
using Seprays.MES.Tools;
using Seprays.MES.Model;
using Seprays.MES;
using System.Linq;
using System.Windows.Data;
using System.Globalization;

namespace ZMSYSTEM.UI
{
   

    public class StatusToTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return string.Empty;
            return ZMSYSTEM.Localization.TrBindHelper.TranslateCutType(value.ToString());
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    /// 
    public partial class MainWindow : Window
    {
        private static string thisFile = "MainWindow";
        private int MoErr;
        public static IPageBase Infopage = null;
        public static IntPtr mDevHandle = IntPtr.Zero;
        public static IntPtr mDBHandle = IntPtr.Zero;
        public ProgramPage Prog = null;
        public DispatcherTimer dpTimer; //在UI线程中，当UI线程暂停时，dpTimer也会中断。 
        public System.Timers.Timer MonitorExt;
        private int _monitorExtRunning = 0;
        public Thread safetyDoorStatusThread = null;
        public Thread runActionThread = null;
        public Thread ramStatusThread = null;
        private bool HomeRun = false;
        private bool StopRun = true;
        public static double CameraUIView_Width;
        public static double CameraUIView_Height;
        public static int PlatformIndex = 0;

        public static int LeftPlatformIndex = 0;
        public static int RightPlatformIndex = 0;
        public static int PlatformIndexM = 0;
        public static PathViewWindow pathViewWindow = null;
        public static LoginWindow loginWindow = null;
        public static CameraPage cameraPage = null;

        private ActivationDetails act = null;
        private TaskServiceManager homeServer = new TaskServiceManager();

        //private ThreadManageService homeServer = new ThreadManageService();
        public static bool Run = false;
        public static bool SDSRun = true;
        public static int PathIndex = 0;
        public static bool Shot = false;
        public static MainWindow mainWindow;
        public static ScanWindow scanWindow = null;
        public static bool RESET = false;
        public static bool LOGIN = false;
        public static int LeftPlatformPrepared = 0;
        public static int RightPlatformPrepared = 0;
        public static UserAccount curUserAccount;
        public static bool LeftAxisMove = false;
        public static bool RightAxisMove = false;
        public static bool LeftPlatMove = false;
        public static bool RightPlatMove = false;
        public static bool pLRun = false;
        public int ESC = 0;
        public double Score;
        public PointF BaseMarkPoint;
        public int rowIndexM = 0;
        public int columnIndexM = 0;
        public bool LEFTPRESSRUN = true;
        public bool RIGHTPRESSRUN = true;
        public static TimeSpan startTime = new TimeSpan(DateTime.Now.Ticks);
        public static long StartWorkHours;
        public static long LeftProductNum;
        public static long RightProductNum;


        public bool ZAux_Connection = true;
        public int LeftCuttingStatus = 0;
        public int RightCuttingStatus = 0;
        public int LeftPlatOutStatus = 0;
        public int RightPlatOutStatus = 0;
        public bool bIsTimeToDie = true;

        public static byte[] FPBuffer;
        byte[] CapTmp = new byte[2048];
        private int mfpWidth = 0;
        private int mfpHeight = 0;
        public Seprays.Core.Control.MessageWindow SafeWindow = null;
        public Seprays.Core.Control.MessageWindow SafeGratingWindow = null;

        private MobileCarrierWindow mobileCarrierWindow;
        private ParameterWindow parameterWindow;
        public static bool[] g_moduleErr = new bool[10] { false, false, false, false, false, false, false, false, false, false };

        public static DateTime SoftDate = DateTime.Now.Date;

        public static int SoftType = 11;
        private bool _SoftInit = false;
        public MainWindow()
        {
            int err = 0;
            InitializeComponent();
            mainWindow = this;
            LoadWindow loadWindow = new LoadWindow();
            loadWindow.ShowDialog();
            InitFontSize();
            if (global.systemParameter.ShutdownNormal)
            {

                Common.Common.LightingControlAndBuzzer(false, false, true, 1, ref err);
                string msg = Lang.T("检测到系统不正常关机，系统参数异常，自动取回上一次系统参数，请重新检查各项参数并确认切割档案及分板效果。");
                MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
            }
            global.systemParameter.ShutdownNormal = true;
            InitMainUI();
            InspectionAuthorization();
            Lang.LanguageChanged += OnGlobalLanguageChanged;

            //if(global.systemParameter.bUseWind )
            //{
            //    if (!global.UpWindTest.IsOpen) global.UpWindTest.Open(global.systemParameter.WindCom, ref err);
            //    if (!global.UpWindTest.IsStart) global.UpWindTest.StartRead();

            //}
            //if (global.systemParameter.bUseWind2)
            //{
            //    if (!global.DnWindTest.IsOpen) global.UpWindTest.Open(global.systemParameter.WindCom, ref err);
            //    if (!global.DnWindTest.IsStart) global.DnWindTest.StartRead();

            //}
            //if (global.systemParameter.bUseChiefTest)
            //{
            //    if (!global.SpindleMonitor.IsOpen)
            //    {
            //        global.SpindleMonitor.InitParameter(global.systemParameter.ChiefTestCom);
            //        global.SpindleMonitor.Open(null);
            //    }


            //}
            //if (global.systemParameter.bUseChiefTest2)
            //{
            //    if (!global.SpindleMonitor2.IsOpen)
            //    {
            //        global.SpindleMonitor2.InitParameter(global.systemParameter.ChiefTestCom2);
            //        global.SpindleMonitor.Open(null);
            //    }


            //}



        }
        private void OnGlobalLanguageChanged(LanguageMeta meta)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    if (global.Machine != null)
                    {
                        Label_Status.Content = global.Machine.GetMaChineStateDescription((int)global.Machine.currMachineState);
                    }
                    RefreshOfflineModeLabel();
                    if (!global.systemParameter.InitialWindown || string.IsNullOrWhiteSpace(global.systemParameter.CompanyName))
                    {
                        Label_Title.Content = Lang.T("东莞市智茂自动化设备有限公司");
                    }
                    (this.Label_Status.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
                    (this.Label_OffLine.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
                }
                catch { }
            }));
        }

        private void RefreshOfflineModeLabel()
        {
            if (global.systemParameter == null) return;
            if (global.systemParameter.PassMode)
            {
                Label_OffLine.Content = Lang.T("过板模式");
            }
            else if (global.systemParameter.ManualMode && global.systemParameter.TestMode)
            {
                Label_OffLine.Content = Lang.T("离线-测试模式");
            }
            else if (!global.systemParameter.ManualMode && global.systemParameter.TestMode)
            {
                Label_OffLine.Content = Lang.T("在线-测试模式");
            }
            else if (global.systemParameter.ManualMode)
            {
                Label_OffLine.Content = Lang.T("离线");
            }
            else
            {
                Label_OffLine.Content = Lang.T("在线");
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            Lang.LanguageChanged -= OnGlobalLanguageChanged;
            base.OnClosed(e);
        }

        private static bool TryParseAuthDate(string rawDate, out DateTime parsedDate, out string formattedDate)
        {
           parsedDate = DateTime.MinValue;
           formattedDate = string.Empty;
           if (string.IsNullOrWhiteSpace(rawDate)) return false;

            string clean = rawDate.Trim();
            string[] formats = { "yyyyMMdd", "yyyy-MM-dd", "yyyy/MM/dd", "yyyy-MM-dd HH:mm", "yyyy/MM/dd HH:mm" };
            if (DateTime.TryParseExact(clean, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
            {
                parsedDate = parsedDate.Date;
               formattedDate = parsedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + " 10:00";
               return true;
           }
            return false;
        }
public void InspectionAuthorization()
        {
            global.systemParameter.MachineCode = Core.GenerateMachineCode();
            string msg = string.Empty;
            //int type = 11;
            string dateTime = string.Empty;
            if (Core.IsValid(out msg))//检测是否存在授权
            {
                if (Core.ValidateRegistration(out SoftType, out dateTime, out msg))
                {
                    global.Type = SoftType;
                    //dateTime = dateTime.Substring(0, 4) + "-" + dateTime.Substring(4, 2) + "-" + dateTime.Substring(6, 2) + " 10:00";
                    //global.Date = dateTime;
                    //SoftDate = Convert.ToDateTime(dateTime).Date;
                    DateTime parsedAuthDate;
                    string formattedAuthDate;
                    if (TryParseAuthDate(dateTime, out parsedAuthDate, out formattedAuthDate))
                       {
                        dateTime = formattedAuthDate;
                        global.Date = dateTime;
                        SoftDate = parsedAuthDate;
                       }

                    if (SoftType == 33)
                    {
                        _SoftInit = true;
                        return;
                    }
                    else if (SoftType == 22)
                    {
                        //检查电脑时间是否被修改
                        if (Core.HasUserUpdateTime())
                        {
                            //
                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("您修改了电脑时间需要重新激活软件"));
                            ActivationDetails act = new ActivationDetails();
                            bool? result = act.ShowDialog();
                            if (result != true)
                            {
                                Environment.Exit(0);
                            }
                        }
                        else
                        {
                            int days = (SoftDate - DateTime.Now.Date).Days;
                            //int days = Convert.ToInt32(SoftDate.ToString("yyyyMMdd")) - Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd"));
                            if (days <= global.systemParameter.DueDate)
                            {
                                Activation activation = new Activation(SoftType, dateTime);
                                bool? result = activation.ShowDialog();
                                if (result != true && SoftDate < DateTime.Now.Date)
                                {
                                    Environment.Exit(0);
                                }
                            }
                        }
                    }
                    else
                    {

                    }
                }
                else
                {
                    //授权异常 请重新联系授权
                    ActivationDetails act = new ActivationDetails();
                    bool? result = act.ShowDialog();
                    if (result != true)
                    {
                        Environment.Exit(0);
                    }
                }
            }
            else
            {
                ActivationDetails act = new ActivationDetails();
                bool? result = act.ShowDialog();
                if (result != true)
                {
                    Environment.Exit(0);
                }
            }

            _SoftInit = true;
        }
        private void InitFontSize()
        {
            this.Btn_Exit.DataContext = new MainWindowViewModel(this.Btn_Exit, this.Btn_Exit.FontFamily, this.Btn_Exit.FontStyle, this.Btn_Exit.FontWeight, this.Btn_Exit.FontStretch, this.Btn_Exit.Content.ToString(), 1.0, 0.3);
            this.Label_Title.DataContext = new MainWindowViewModel(this.Label_Title, this.Label_Title.FontFamily, this.Label_Title.FontStyle, this.Label_Title.FontWeight, this.Label_Title.FontStretch, this.Label_Title.Content.ToString(), 1.0, 0.55);
            this.Label_ModelType.DataContext = new MainWindowViewModel(this.Label_ModelType, this.Label_ModelType.FontFamily, this.Label_ModelType.FontStyle, this.Label_ModelType.FontWeight, this.Label_ModelType.FontStretch, this.Label_ModelType.Content.ToString(), 1.2, 0.6);
            this.Label_DateTime.DataContext = new MainWindowViewModel(this.Label_DateTime, this.Label_DateTime.FontFamily, this.Label_DateTime.FontStyle, this.Label_DateTime.FontWeight, this.Label_DateTime.FontStretch, this.Label_DateTime.Content.ToString(), 1.2, 0.6);
            this.Label_Ram.DataContext = new MainWindowViewModel(this.Label_Ram, this.Label_Ram.FontFamily, this.Label_Ram.FontStyle, this.Label_Ram.FontWeight, this.Label_Ram.FontStretch, this.Label_Ram.Content.ToString(), 1.0, 0.5);
            this.Label_Title2.DataContext = new MainWindowViewModel(this.Label_Title2, this.Label_Title2.FontFamily, this.Label_Title2.FontStyle, this.Label_Title2.FontWeight, this.Label_Title2.FontStretch, this.Label_Title2.Content.ToString(), 1.1, 0.53);
            this.Label_Statistics41.DataContext = new MainWindowViewModel(this.Label_Statistics41, this.Label_Statistics41.FontFamily, this.Label_Statistics41.FontStyle, this.Label_Statistics41.FontWeight, this.Label_Statistics41.FontStretch, this.Label_Statistics41.Content.ToString(), 1.0, 0.45);
            this.Label_Statistics42.DataContext = new MainWindowViewModel(this.Label_Statistics42, this.Label_Statistics42.FontFamily, this.Label_Statistics42.FontStyle, this.Label_Statistics42.FontWeight, this.Label_Statistics42.FontStretch, this.Label_Statistics42.Content.ToString(), 1.0, 0.45);

            this.Label_Statistics61.DataContext = new MainWindowViewModel(this.Label_Statistics61, this.Label_Statistics61.FontFamily, this.Label_Statistics61.FontStyle, this.Label_Statistics61.FontWeight, this.Label_Statistics61.FontStretch, this.Label_Statistics61.Content.ToString(), 1.0, 0.45);
            this.Label_Statistics62.DataContext = new MainWindowViewModel(this.Label_Statistics62, this.Label_Statistics62.FontFamily, this.Label_Statistics62.FontStyle, this.Label_Statistics62.FontWeight, this.Label_Statistics62.FontStretch, this.Label_Statistics62.Content.ToString(), 1.0, 0.45);
            this.Label_Statistics71.DataContext = new MainWindowViewModel(this.Label_Statistics71, this.Label_Statistics71.FontFamily, this.Label_Statistics71.FontStyle, this.Label_Statistics71.FontWeight, this.Label_Statistics71.FontStretch, this.Label_Statistics71.Content.ToString(), 1.0, 0.45);
            this.Label_Statistics72.DataContext = new MainWindowViewModel(this.Label_Statistics72, this.Label_Statistics72.FontFamily, this.Label_Statistics72.FontStyle, this.Label_Statistics72.FontWeight, this.Label_Statistics72.FontStretch, this.Label_Statistics72.Content.ToString(), 1.0, 0.45);
            this.Label_Statistics81.DataContext = new MainWindowViewModel(this.Label_Statistics81, this.Label_Statistics81.FontFamily, this.Label_Statistics81.FontStyle, this.Label_Statistics81.FontWeight, this.Label_Statistics81.FontStretch, this.Label_Statistics81.Content.ToString(), 1.0, 0.4);
            this.Lb_MW_LeftProductName.DataContext = new MainWindowViewModel(this.Lb_MW_LeftProductName, this.Lb_MW_LeftProductName.FontFamily, this.Lb_MW_LeftProductName.FontStyle, this.Lb_MW_LeftProductName.FontWeight, this.Lb_MW_LeftProductName.FontStretch, this.Lb_MW_LeftProductName.Content.ToString(), 1.0, 0.4);
            this.Label_Statistics91.DataContext = new MainWindowViewModel(this.Label_Statistics91, this.Label_Statistics91.FontFamily, this.Label_Statistics91.FontStyle, this.Label_Statistics91.FontWeight, this.Label_Statistics91.FontStretch, this.Label_Statistics91.Content.ToString(), 1.0, 0.4);
            this.Lb_MW_LeftCumulativeProduction.DataContext = new MainWindowViewModel(this.Lb_MW_LeftCumulativeProduction, this.Lb_MW_LeftCumulativeProduction.FontFamily, this.Lb_MW_LeftCumulativeProduction.FontStyle, this.Lb_MW_LeftCumulativeProduction.FontWeight, this.Lb_MW_LeftCumulativeProduction.FontStretch, this.Lb_MW_LeftCumulativeProduction.Content.ToString(), 1.0, 0.4);
            this.Label_Statistics93.DataContext = new MainWindowViewModel(this.Label_Statistics93, this.Label_Statistics93.FontFamily, this.Label_Statistics93.FontStyle, this.Label_Statistics93.FontWeight, this.Label_Statistics93.FontStretch, this.Label_Statistics93.Content.ToString(), 1.0, 0.4);
            this.Label_Statistics101.DataContext = new MainWindowViewModel(this.Label_Statistics101, this.Label_Statistics101.FontFamily, this.Label_Statistics101.FontStyle, this.Label_Statistics101.FontWeight, this.Label_Statistics101.FontStretch, this.Label_Statistics101.Content.ToString(), 1.0, 0.4);
            this.Lb_MW_LeftBatchYield.DataContext = new MainWindowViewModel(this.Lb_MW_LeftBatchYield, this.Lb_MW_LeftBatchYield.FontFamily, this.Lb_MW_LeftBatchYield.FontStyle, this.Lb_MW_LeftBatchYield.FontWeight, this.Lb_MW_LeftBatchYield.FontStretch, this.Lb_MW_LeftBatchYield.Content.ToString(), 1.0, 0.4);
            this.Label_Statistics103.DataContext = new MainWindowViewModel(this.Label_Statistics103, this.Label_Statistics103.FontFamily, this.Label_Statistics103.FontStyle, this.Label_Statistics103.FontWeight, this.Label_Statistics103.FontStretch, this.Label_Statistics103.Content.ToString(), 1.0, 0.4);
            this.Label_Statistics111.DataContext = new MainWindowViewModel(this.Label_Statistics111, this.Label_Statistics111.FontFamily, this.Label_Statistics111.FontStyle, this.Label_Statistics111.FontWeight, this.Label_Statistics111.FontStretch, this.Label_Statistics111.Content.ToString(), 1.0, 0.4);
            this.Lb_MW_LeftAverageWorkHours.DataContext = new MainWindowViewModel(this.Lb_MW_LeftAverageWorkHours, this.Lb_MW_LeftAverageWorkHours.FontFamily, this.Lb_MW_LeftAverageWorkHours.FontStyle, this.Lb_MW_LeftAverageWorkHours.FontWeight, this.Lb_MW_LeftAverageWorkHours.FontStretch, this.Lb_MW_LeftAverageWorkHours.Content.ToString(), 1.0, 0.4);
            this.Label_Statistics113.DataContext = new MainWindowViewModel(this.Label_Statistics113, this.Label_Statistics113.FontFamily, this.Label_Statistics113.FontStyle, this.Label_Statistics113.FontWeight, this.Label_Statistics113.FontStretch, this.Label_Statistics113.Content.ToString(), 1.0, 0.4);
            this.Label_Statistics121.DataContext = new MainWindowViewModel(this.Label_Statistics121, this.Label_Statistics121.FontFamily, this.Label_Statistics121.FontStyle, this.Label_Statistics121.FontWeight, this.Label_Statistics121.FontStretch, this.Label_Statistics121.Content.ToString(), 1.0, 0.4);
            this.Lb_MW_LeftPieceTime.DataContext = new MainWindowViewModel(this.Lb_MW_LeftPieceTime, this.Lb_MW_LeftPieceTime.FontFamily, this.Lb_MW_LeftPieceTime.FontStyle, this.Lb_MW_LeftPieceTime.FontWeight, this.Lb_MW_LeftPieceTime.FontStretch, this.Lb_MW_LeftPieceTime.Content.ToString(), 1.0, 0.4);
            this.Label_Statistics123.DataContext = new MainWindowViewModel(this.Label_Statistics123, this.Label_Statistics123.FontFamily, this.Label_Statistics123.FontStyle, this.Label_Statistics123.FontWeight, this.Label_Statistics123.FontStretch, this.Label_Statistics123.Content.ToString(), 1.0, 0.4);
            this.Label_Statistics73.DataContext = new MainWindowViewModel(this.Label_Statistics73, this.Label_Statistics73.FontFamily, this.Label_Statistics73.FontStyle, this.Label_Statistics73.FontWeight, this.Label_Statistics73.FontStretch, this.Label_Statistics73.Content.ToString(), 1.0, 0.45);
            this.Label_Statistics74.DataContext = new MainWindowViewModel(this.Label_Statistics74, this.Label_Statistics74.FontFamily, this.Label_Statistics74.FontStyle, this.Label_Statistics74.FontWeight, this.Label_Statistics74.FontStretch, this.Label_Statistics74.Content.ToString(), 1.0, 0.45);
            this.Label_Statistics83.DataContext = new MainWindowViewModel(this.Label_Statistics83, this.Label_Statistics83.FontFamily, this.Label_Statistics83.FontStyle, this.Label_Statistics83.FontWeight, this.Label_Statistics83.FontStretch, this.Label_Statistics83.Content.ToString(), 1.0, 0.4);
            this.Lb_MW_RightProductName.DataContext = new MainWindowViewModel(this.Lb_MW_RightProductName, this.Lb_MW_RightProductName.FontFamily, this.Lb_MW_RightProductName.FontStyle, this.Lb_MW_RightProductName.FontWeight, this.Lb_MW_RightProductName.FontStretch, this.Lb_MW_RightProductName.Content.ToString(), 1.0, 0.4);
            this.Label_Statistics94.DataContext = new MainWindowViewModel(this.Label_Statistics94, this.Label_Statistics94.FontFamily, this.Label_Statistics94.FontStyle, this.Label_Statistics94.FontWeight, this.Label_Statistics94.FontStretch, this.Label_Statistics94.Content.ToString(), 1.0, 0.4);
            this.Lb_MW_RightCumulativeProduction.DataContext = new MainWindowViewModel(this.Lb_MW_RightCumulativeProduction, this.Lb_MW_RightCumulativeProduction.FontFamily, this.Lb_MW_RightCumulativeProduction.FontStyle, this.Lb_MW_RightCumulativeProduction.FontWeight, this.Lb_MW_RightCumulativeProduction.FontStretch, this.Lb_MW_RightCumulativeProduction.Content.ToString(), 1.0, 0.4);
            this.Label_Statistics96.DataContext = new MainWindowViewModel(this.Label_Statistics96, this.Label_Statistics96.FontFamily, this.Label_Statistics96.FontStyle, this.Label_Statistics96.FontWeight, this.Label_Statistics96.FontStretch, this.Label_Statistics96.Content.ToString(), 1.0, 0.4);
            this.Label_Statistics104.DataContext = new MainWindowViewModel(this.Label_Statistics104, this.Label_Statistics104.FontFamily, this.Label_Statistics104.FontStyle, this.Label_Statistics104.FontWeight, this.Label_Statistics104.FontStretch, this.Label_Statistics104.Content.ToString(), 1.0, 0.4);
            this.Lb_MW_RightBatchYield.DataContext = new MainWindowViewModel(this.Lb_MW_RightBatchYield, this.Lb_MW_RightBatchYield.FontFamily, this.Lb_MW_RightBatchYield.FontStyle, this.Lb_MW_RightBatchYield.FontWeight, this.Lb_MW_RightBatchYield.FontStretch, this.Lb_MW_RightBatchYield.Content.ToString(), 1.0, 0.4);
            this.Label_Statistics106.DataContext = new MainWindowViewModel(this.Label_Statistics106, this.Label_Statistics106.FontFamily, this.Label_Statistics106.FontStyle, this.Label_Statistics106.FontWeight, this.Label_Statistics106.FontStretch, this.Label_Statistics106.Content.ToString(), 1.0, 0.4);
            this.Label_Statistics114.DataContext = new MainWindowViewModel(this.Label_Statistics114, this.Label_Statistics114.FontFamily, this.Label_Statistics114.FontStyle, this.Label_Statistics114.FontWeight, this.Label_Statistics114.FontStretch, this.Label_Statistics114.Content.ToString(), 1.0, 0.4);
            this.Lb_MW_RightAverageWorkHours.DataContext = new MainWindowViewModel(this.Lb_MW_RightAverageWorkHours, this.Lb_MW_RightAverageWorkHours.FontFamily, this.Lb_MW_RightAverageWorkHours.FontStyle, this.Lb_MW_RightAverageWorkHours.FontWeight, this.Lb_MW_RightAverageWorkHours.FontStretch, this.Lb_MW_RightAverageWorkHours.Content.ToString(), 1.0, 0.4);
            this.Label_Statistics116.DataContext = new MainWindowViewModel(this.Label_Statistics116, this.Label_Statistics116.FontFamily, this.Label_Statistics116.FontStyle, this.Label_Statistics116.FontWeight, this.Label_Statistics116.FontStretch, this.Label_Statistics116.Content.ToString(), 1.0, 0.4);
            this.Label_Statistics124.DataContext = new MainWindowViewModel(this.Label_Statistics124, this.Label_Statistics124.FontFamily, this.Label_Statistics124.FontStyle, this.Label_Statistics124.FontWeight, this.Label_Statistics124.FontStretch, this.Label_Statistics124.Content.ToString(), 1.0, 0.4);
            this.Lb_MW_RightPieceTime.DataContext = new MainWindowViewModel(this.Lb_MW_RightPieceTime, this.Lb_MW_RightPieceTime.FontFamily, this.Lb_MW_RightPieceTime.FontStyle, this.Lb_MW_RightPieceTime.FontWeight, this.Lb_MW_RightPieceTime.FontStretch, this.Lb_MW_RightPieceTime.Content.ToString(), 1.0, 0.4);
            this.Label_Statistics126.DataContext = new MainWindowViewModel(this.Label_Statistics126, this.Label_Statistics126.FontFamily, this.Label_Statistics126.FontStyle, this.Label_Statistics126.FontWeight, this.Label_Statistics126.FontStretch, this.Label_Statistics126.Content.ToString(), 1.0, 0.4);
            this.Label_Status.DataContext = new MainWindowViewModel(this.Label_Status, this.Label_Status.FontFamily, this.Label_Status.FontStyle, this.Label_Status.FontWeight, this.Label_Status.FontStretch, this.Label_Status.Content.ToString(), 1.0, 0.65);
            this.Label_OffLine.DataContext = new MainWindowViewModel(this.Label_OffLine, this.Label_OffLine.FontFamily, this.Label_OffLine.FontStyle, this.Label_OffLine.FontWeight, this.Label_OffLine.FontStretch, this.Label_Status.Content.ToString(), 1.0, 0.65);

            this.Label_Softenttity.DataContext = new MainWindowViewModel(this.Label_Softenttity, this.Label_Softenttity.FontFamily, this.Label_Softenttity.FontStyle, this.Label_Softenttity.FontWeight, this.Label_Softenttity.FontStretch, this.Label_Softenttity.Content.ToString(), 1.0, 0.65);
            this.Label_Title_X.DataContext = new MainWindowViewModel(this.Label_Title_X, this.Label_Title_X.FontFamily, this.Label_Title_X.FontStyle, this.Label_Title_X.FontWeight, this.Label_Title_X.FontStretch, this.Label_Title_X.Content.ToString(), 1.0, 0.45);
            this.Label_Value_X.DataContext = new MainWindowViewModel(this.Label_Value_X, this.Label_Value_X.FontFamily, this.Label_Value_X.FontStyle, this.Label_Value_X.FontWeight, this.Label_Value_X.FontStretch, this.Label_Value_X.Content.ToString(), 1.0, 0.45);
            this.Label_Title_Y1.DataContext = new MainWindowViewModel(this.Label_Title_Y1, this.Label_Title_Y1.FontFamily, this.Label_Title_Y1.FontStyle, this.Label_Title_Y1.FontWeight, this.Label_Title_Y1.FontStretch, this.Label_Title_Y1.Content.ToString(), 1.0, 0.45);
            this.Label_Value_Y1.DataContext = new MainWindowViewModel(this.Label_Value_Y1, this.Label_Value_Y1.FontFamily, this.Label_Value_Y1.FontStyle, this.Label_Value_Y1.FontWeight, this.Label_Value_Y1.FontStretch, this.Label_Value_Y1.Content.ToString(), 1.0, 0.45);
            this.Label_Title_Y2.DataContext = new MainWindowViewModel(this.Label_Title_Y2, this.Label_Title_Y2.FontFamily, this.Label_Title_Y2.FontStyle, this.Label_Title_Y2.FontWeight, this.Label_Title_Y2.FontStretch, this.Label_Title_Y2.Content.ToString(), 1.0, 0.45);
            this.Label_Value_Y2.DataContext = new MainWindowViewModel(this.Label_Value_Y2, this.Label_Value_Y2.FontFamily, this.Label_Value_Y2.FontStyle, this.Label_Value_Y2.FontWeight, this.Label_Value_Y2.FontStretch, this.Label_Value_Y2.Content.ToString(), 1.0, 0.45);
            this.Label_Title_Z.DataContext = new MainWindowViewModel(this.Label_Title_Z, this.Label_Title_Z.FontFamily, this.Label_Title_Z.FontStyle, this.Label_Title_Z.FontWeight, this.Label_Title_Z.FontStretch, this.Label_Title_Z.Content.ToString(), 1.0, 0.45);
            this.Label_Value_Z.DataContext = new MainWindowViewModel(this.Label_Value_Z, this.Label_Value_Z.FontFamily, this.Label_Value_Z.FontStyle, this.Label_Value_Z.FontWeight, this.Label_Value_Z.FontStretch, this.Label_Value_Z.Content.ToString(), 1.0, 0.45);
            this.Btn_Function1.DataContext = new MainWindowViewModel(this.Btn_Function1, this.Btn_Function1.FontFamily, this.Btn_Function1.FontStyle, this.Btn_Function1.FontWeight, this.Btn_Function1.FontStretch, this.Btn_Function1.Content.ToString(), 1.0, 0.2);
            this.Btn_Function2.DataContext = new MainWindowViewModel(this.Btn_Function2, this.Btn_Function2.FontFamily, this.Btn_Function2.FontStyle, this.Btn_Function2.FontWeight, this.Btn_Function2.FontStretch, this.Btn_Function2.Content.ToString(), 1.0, 0.2);
            this.Btn_Function3.DataContext = new MainWindowViewModel(this.Btn_Function3, this.Btn_Function3.FontFamily, this.Btn_Function3.FontStyle, this.Btn_Function3.FontWeight, this.Btn_Function3.FontStretch, this.Btn_Function3.Content.ToString(), 1.0, 0.2);
            this.Btn_Function4.DataContext = new MainWindowViewModel(this.Btn_Function4, this.Btn_Function4.FontFamily, this.Btn_Function4.FontStyle, this.Btn_Function4.FontWeight, this.Btn_Function4.FontStretch, this.Btn_Function4.Content.ToString(), 1.0, 0.2);
            this.Btn_Function5.DataContext = new MainWindowViewModel(this.Btn_Function5, this.Btn_Function5.FontFamily, this.Btn_Function5.FontStyle, this.Btn_Function5.FontWeight, this.Btn_Function5.FontStretch, this.Btn_Function5.Content.ToString(), 1.0, 0.2);
            this.Btn_Function6.DataContext = new MainWindowViewModel(this.Btn_Function6, this.Btn_Function6.FontFamily, this.Btn_Function6.FontStyle, this.Btn_Function6.FontWeight, this.Btn_Function6.FontStretch, this.Btn_Function6.Content.ToString(), 1.0, 0.2);
            this.Btn_Function7.DataContext = new MainWindowViewModel(this.Btn_Function7, this.Btn_Function7.FontFamily, this.Btn_Function7.FontStyle, this.Btn_Function7.FontWeight, this.Btn_Function7.FontStretch, this.Btn_Function7.Content.ToString(), 1.0, 0.2);
            this.Btn_Function8.DataContext = new MainWindowViewModel(this.Btn_Function8, this.Btn_Function8.FontFamily, this.Btn_Function8.FontStyle, this.Btn_Function8.FontWeight, this.Btn_Function8.FontStretch, this.Btn_Function8.Content.ToString(), 1.0, 0.2);
            this.Btn_Function9.DataContext = new MainWindowViewModel(this.Btn_Function9, this.Btn_Function9.FontFamily, this.Btn_Function9.FontStyle, this.Btn_Function9.FontWeight, this.Btn_Function9.FontStretch, this.Btn_Function9.Content.ToString(), 1.0, 0.2);
            this.Btn_Function10.DataContext = new MainWindowViewModel(this.Btn_Function10, this.Btn_Function10.FontFamily, this.Btn_Function10.FontStyle, this.Btn_Function10.FontWeight, this.Btn_Function10.FontStretch, this.Btn_Function10.Content.ToString(), 1.0, 0.42);
            this.Label_Message.DataContext = new MainWindowViewModel(this.Label_Message, this.Label_Message.FontFamily, this.Label_Message.FontStyle, this.Label_Message.FontWeight, this.Label_Message.FontStretch, this.Label_Message.Content.ToString(), 1.0, 0.45);
            this.Btn_Start.DataContext = new MainWindowViewModel(this.Btn_Start, this.Btn_Start.FontFamily, this.Btn_Start.FontStyle, this.Btn_Start.FontWeight, this.Btn_Start.FontStretch, this.Btn_Start.Content.ToString(), 1.0, 0.45);
            this.Btn_Stop.DataContext = new MainWindowViewModel(this.Btn_Stop, this.Btn_Stop.FontFamily, this.Btn_Stop.FontStyle, this.Btn_Stop.FontWeight, this.Btn_Stop.FontStretch, this.Btn_Stop.Content.ToString(), 1.0, 0.45);
            this.Btn_Pause.DataContext = new MainWindowViewModel(this.Btn_Pause, this.Btn_Pause.FontFamily, this.Btn_Pause.FontStyle, this.Btn_Pause.FontWeight, this.Btn_Pause.FontStretch, this.Btn_Pause.Content.ToString(), 1.0, 0.45);
            this.Btn_Property1.DataContext = new MainWindowViewModel(this.Btn_Property1, this.Btn_Property1.FontFamily, this.Btn_Property1.FontStyle, this.Btn_Property1.FontWeight, this.Btn_Property1.FontStretch, this.Btn_Property1.Content.ToString(), 1.0, 0.23);
            this.Btn_Property2.DataContext = new MainWindowViewModel(this.Btn_Property2, this.Btn_Property2.FontFamily, this.Btn_Property2.FontStyle, this.Btn_Property2.FontWeight, this.Btn_Property2.FontStretch, this.Btn_Property2.Content.ToString(), 1.0, 0.23);
            this.Btn_Property3.DataContext = new MainWindowViewModel(this.Btn_Property3, this.Btn_Property3.FontFamily, this.Btn_Property3.FontStyle, this.Btn_Property3.FontWeight, this.Btn_Property3.FontStretch, this.Btn_Property3.Content.ToString(), 1.0, 0.4);
            this.Btn_Property4.DataContext = new MainWindowViewModel(this.Btn_Property4, this.Btn_Property4.FontFamily, this.Btn_Property4.FontStyle, this.Btn_Property4.FontWeight, this.Btn_Property4.FontStretch, this.Btn_Property4.Content.ToString(), 1.0, 0.4);
            this.Tb_Property1.DataContext = new MainWindowViewModel(this.Tb_Property1, this.Tb_Property1.FontFamily, this.Tb_Property1.FontStyle, this.Tb_Property1.FontWeight, this.Tb_Property1.FontStretch, this.Tb_Property1.Text, 1.0, 0.8);
            this.Tb_Property2.DataContext = new MainWindowViewModel(this.Tb_Property2, this.Tb_Property2.FontFamily, this.Tb_Property2.FontStyle, this.Tb_Property2.FontWeight, this.Tb_Property2.FontStretch, this.Tb_Property2.Text, 1.0, 0.8);
            this.Tb_Property3.DataContext = new MainWindowViewModel(this.LeftPropertyGrid, this.Tb_Property3.FontFamily, this.Tb_Property3.FontStyle, this.Tb_Property3.FontWeight, this.Tb_Property3.FontStretch, this.Tb_Property3.Text, 0.26, 0.36);
            this.Tb_Property4.DataContext = new MainWindowViewModel(this.LeftPropertyGrid, this.Tb_Property4.FontFamily, this.Tb_Property4.FontStyle, this.Tb_Property4.FontWeight, this.Tb_Property4.FontStretch, this.Tb_Property4.Text, 0.34, 0.36);
            this.Btn_Property5.DataContext = new MainWindowViewModel(this.Btn_Property5, this.Btn_Property5.FontFamily, this.Btn_Property5.FontStyle, this.Btn_Property5.FontWeight, this.Btn_Property5.FontStretch, this.Btn_Property5.Content.ToString(), 1.0, 0.23);
            this.Btn_Property6.DataContext = new MainWindowViewModel(this.Btn_Property6, this.Btn_Property6.FontFamily, this.Btn_Property6.FontStyle, this.Btn_Property6.FontWeight, this.Btn_Property6.FontStretch, this.Btn_Property6.Content.ToString(), 1.0, 0.23);
            this.Btn_Property7.DataContext = new MainWindowViewModel(this.Btn_Property7, this.Btn_Property7.FontFamily, this.Btn_Property7.FontStyle, this.Btn_Property7.FontWeight, this.Btn_Property7.FontStretch, this.Btn_Property7.Content.ToString(), 1.0, 0.4);
            this.Btn_Property8.DataContext = new MainWindowViewModel(this.Btn_Property8, this.Btn_Property8.FontFamily, this.Btn_Property8.FontStyle, this.Btn_Property8.FontWeight, this.Btn_Property8.FontStretch, this.Btn_Property8.Content.ToString(), 1.0, 0.4);
            this.Tb_Property5.DataContext = new MainWindowViewModel(this.Tb_Property5, this.Tb_Property5.FontFamily, this.Tb_Property5.FontStyle, this.Tb_Property5.FontWeight, this.Tb_Property5.FontStretch, this.Tb_Property5.Text, 1.0, 0.8);
            this.Tb_Property6.DataContext = new MainWindowViewModel(this.Tb_Property6, this.Tb_Property6.FontFamily, this.Tb_Property6.FontStyle, this.Tb_Property6.FontWeight, this.Tb_Property6.FontStretch, this.Tb_Property6.Text, 1.0, 0.8);
            this.Tb_Property7.DataContext = new MainWindowViewModel(this.RightProperty, this.Tb_Property7.FontFamily, this.Tb_Property7.FontStyle, this.Tb_Property7.FontWeight, this.Tb_Property7.FontStretch, this.Tb_Property7.Text, 0.26, 0.36);
            this.Tb_Property8.DataContext = new MainWindowViewModel(this.RightProperty, this.Tb_Property8.FontFamily, this.Tb_Property8.FontStyle, this.Tb_Property8.FontWeight, this.Tb_Property8.FontStretch, this.Tb_Property8.Text, 0.34, 0.36);
            this.ListBox_Message.DataContext = new MainWindowViewModel(this.ListBox_Message, this.ListBox_Message.FontFamily, this.ListBox_Message.FontStyle, this.ListBox_Message.FontWeight, this.ListBox_Message.FontStretch, "2023/04/17 18:45:54-->Program Open", 1.0, 0.06);
            this.LeftDataGrid.DataContext = new MainWindowViewModel(this.LeftDataGrid, this.LeftDataGrid.FontFamily, this.LeftDataGrid.FontStyle, this.LeftDataGrid.FontWeight, this.LeftDataGrid.FontStretch, Lang.T("表格模"), 1.0, 0.07);
            this.RightDataGrid.DataContext = new MainWindowViewModel(this.RightDataGrid, this.RightDataGrid.FontFamily, this.RightDataGrid.FontStyle, this.RightDataGrid.FontWeight, this.RightDataGrid.FontStretch, Lang.T("表格模"), 1.0, 0.07);
            if (global.systemParameter.spindlesType == SpindlesType.Saw)
            {
                Label_SawCutDistance.Visibility = Visibility.Visible;
                Lb_MW_SawCutDistance.Visibility = Visibility.Visible;
                Label_SawUnit.Visibility = Visibility.Visible;

                LeftDataGrid.Columns[11].Visibility = Visibility.Visible;
                RightDataGrid.Columns[11].Visibility = Visibility.Visible;
                Label_Statistics31.Visibility = Visibility.Hidden;
                Lb_MW_CutterDiameter.Visibility = Visibility.Hidden;
                Label_Statistics310.Visibility = Visibility.Hidden;
                Label_Statistics31.Visibility = Visibility.Hidden;
                Lb_MW_CutterDiameter.Visibility = Visibility.Hidden;
                Label_Statistics310.Visibility = Visibility.Hidden;
                Label_Statistics44.Visibility = Visibility.Hidden;
                Lb_MW_SegmentNuber.Visibility = Visibility.Hidden;
                Label_Statistics440.Visibility = Visibility.Hidden;
                Label_Statistics51.Visibility = Visibility.Hidden;
                Lb_MW_CutDistance.Visibility = Visibility.Hidden;
                Label_Statistics510.Visibility = Visibility.Hidden;
                axisGrid2.Visibility = Visibility.Visible;

                Label_Statistics31.Visibility = Visibility.Hidden;
                Lb_MW_CutterDiameter.Visibility = Visibility.Hidden;
                Label_Statistics310.Visibility = Visibility.Hidden;
                Label_Statistics32.Visibility = Visibility.Hidden;
                Lb_MW_CutterDiameterR.Visibility = Visibility.Hidden;
                Label_Statistics311.Visibility = Visibility.Hidden;
                Label_Statistics33.Visibility = Visibility.Hidden;
                Lb_MW_CutterDiameterRun.Visibility = Visibility.Hidden;
                Label_Statistics312.Visibility = Visibility.Hidden;

            }
            else if (global.systemParameter.spindlesType == SpindlesType.Cutter || global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {
                Label_SawCutDistance.Visibility = Visibility.Hidden;
                Lb_MW_SawCutDistance.Visibility = Visibility.Hidden;
                Label_SawUnit.Visibility = Visibility.Hidden;
                if (global.systemParameter.spindlesType == SpindlesType.Cutter)
                {
                    axisGrid2.Visibility = Visibility.Visible;
                }
            }
            else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                Label_SawCutDistance.Visibility = Visibility.Visible;
                Lb_MW_SawCutDistance.Visibility = Visibility.Visible;
                Label_SawUnit.Visibility = Visibility.Visible;

                LeftDataGrid.Columns[11].Visibility = Visibility.Visible;
                RightDataGrid.Columns[11].Visibility = Visibility.Visible;
                LeftDataGrid.Columns[12].Visibility = Visibility.Visible;
                RightDataGrid.Columns[12].Visibility = Visibility.Visible;
            }
            if (global.systemParameter.FoolProof)
            {
                Cb_LeftFoolProofParaPosition.Visibility = Visibility.Visible;
                if (global.IsDoublePlat)
                {
                    Cb_RightFoolProofParaPosition.Visibility = Visibility.Visible;
                }
                TX_FoolProof.Visibility = Visibility.Visible;
            }
            else
            {
                Cb_LeftFoolProofParaPosition.Visibility = Visibility.Hidden;
                Cb_RightFoolProofParaPosition.Visibility = Visibility.Hidden;
                TX_FoolProof.Visibility = Visibility.Hidden;
            }
            if (global.systemParameter.EnableIonWind)
            {
                Cb_IonWind1.Visibility = Visibility.Visible;
                Cb_IonWind2.Visibility = Visibility.Visible;
                lb_IonWind.Visibility = Visibility.Visible;
            }
            else
            {
                Cb_IonWind1.Visibility = Visibility.Hidden;
                Cb_IonWind2.Visibility = Visibility.Hidden;
                lb_IonWind.Visibility = Visibility.Hidden;
            }
            Cb_LeftFoolProofParaPosition.IsChecked = global.leftParameter.FoolProofParaPosition;
            Cb_RightFoolProofParaPosition.IsChecked = global.rightParameter.FoolProofParaPosition;
            if (!global.IsDoubleSpindles)
            {
                Label_Statistics51_Copy.Visibility = Visibility.Hidden;
                Lb_MW_CutDistance2.Visibility = Visibility.Hidden;
                Label_Statistics510_Copy.Visibility = Visibility.Hidden;
                Label_Statistics44_Copy.Visibility = Visibility.Hidden;
                Lb_MW_SegmentNuber2.Visibility = Visibility.Hidden;
                Label_Statistics440_Copy.Visibility = Visibility.Hidden;
            }
            if (!global.IsDoublePlat)
            {
                Btn_LeftCopyToRight.Visibility = Visibility.Hidden;
                Btn_RightCopyToLeft.Visibility = Visibility.Hidden;
                Cb_RightVisionParaPosition.Visibility = Visibility.Hidden;
            }
            if (global.systemParameter.LRConsistency && global.IsDoublePlat)
            {
                Btn_Property6.Visibility = Visibility.Collapsed;
                RightProperty.ColumnDefinitions[1].Width = GridLength.Auto;
            }
            if (!global.systemParameter.ScanOpenFile)
            {
                Btn_LeftOpenFile.Visibility = Visibility.Hidden;
                Btn_RightOpenFile.Visibility = Visibility.Hidden;
            }
            else
            {
                Btn_LeftOpenFile.Visibility = Visibility.Visible;
                Btn_RightOpenFile.Visibility = Visibility.Visible;
            }
            if (!global.IsDoubleSpindles)
            {
                Rb_Camera1.Visibility = Visibility.Hidden;
                Rb_Camera2.Visibility = Visibility.Hidden;
            }
            if (global.systemIO.Output.SafetyDoorLocked1.enable)
            {
                Btn_Lock.Visibility = Visibility.Visible;
            }
            else
            {
                Btn_Lock.Visibility = Visibility.Collapsed;
                gridLock1.Width = new System.Windows.GridLength(5);
                gridLock2.Width = new System.Windows.GridLength(5);
            }
            InitAxisVisibility();

        }

        public void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            (this.Btn_Exit.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Title.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_ModelType.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_DateTime.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Ram.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Title2.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics11.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics110.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Lb_MW_CumulativeProduction.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            //(this.Label_Statistics13.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics21.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics210.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Lb_MW_WorkHours.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            //(this.Label_Statistics23.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics31.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics310.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Lb_MW_CutterDiameter.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            //(this.Label_Statistics33.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics41.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics42.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            //(this.Label_Statistics43.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics44.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics440.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Lb_MW_SegmentNuber.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics51.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics510.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Lb_MW_CutDistance.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            //(this.Label_Statistics53.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics61.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics62.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics71.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics72.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics81.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Lb_MW_LeftProductName.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics91.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Lb_MW_LeftCumulativeProduction.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics93.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics101.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Lb_MW_LeftBatchYield.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics103.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics111.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Lb_MW_LeftAverageWorkHours.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics113.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics121.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Lb_MW_LeftPieceTime.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics123.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics73.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics74.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics83.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Lb_MW_RightProductName.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics94.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Lb_MW_RightCumulativeProduction.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics96.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics104.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Lb_MW_RightBatchYield.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics106.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics114.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Lb_MW_RightAverageWorkHours.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics116.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics124.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Lb_MW_RightPieceTime.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Statistics126.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Status.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_OffLine.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Softenttity.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Title_X.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Value_X.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Title_Y1.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Value_Y1.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Title_Y2.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Value_Y2.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Title_Z.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Value_Z.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Btn_Function1.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Btn_Function2.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Btn_Function3.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Btn_Function4.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Btn_Function5.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Btn_Function6.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Btn_Function7.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Btn_Function8.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Btn_Function9.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Btn_Function10.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Label_Message.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Btn_Start.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Btn_Stop.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Btn_Pause.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Btn_Property1.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Btn_Property2.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Btn_Property3.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Btn_Property4.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Tb_Property1.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Tb_Property2.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Tb_Property3.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Tb_Property4.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Btn_Property5.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Btn_Property6.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Btn_Property7.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Btn_Property8.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Tb_Property5.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Tb_Property6.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Tb_Property7.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.Tb_Property8.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.ListBox_Message.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.LeftDataGrid.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
            (this.RightDataGrid.DataContext as MainWindowViewModel)?.RaiseSizeChanged();
        }

        private void InitAxisVisibility()
        {
            Visibility state = Visibility.Visible;
            state = global.systemParameter.iAxisY2 != -1 ? Visibility.Visible : Visibility.Hidden;
            Label_Title_Y2.Visibility = state;
            Label_Value_Y2.Visibility = state;

            state = global.systemParameter.iAxisX2 != -1 ? Visibility.Visible : Visibility.Hidden;
            Label_Title_X2.Visibility = state;
            Label_Value_X2.Visibility = state;

            state = global.systemParameter.iAxisZ2 != -1 ? Visibility.Visible : Visibility.Hidden;
            Label_Title_Z2.Visibility = state;
            Label_Value_Z2.Visibility = state;

            state = global.systemParameter.iAxisMX != -1 ? Visibility.Visible : Visibility.Hidden;
            Label_Title_MX.Visibility = state;
            Label_Value_MX.Visibility = state;

            state = global.systemParameter.iAxisMY != -1 ? Visibility.Visible : Visibility.Hidden;
            Label_Title_MY.Visibility = state;
            Label_Value_MY.Visibility = state;

            state = global.systemParameter.iAxisMZ != -1 ? Visibility.Visible : Visibility.Hidden;
            Label_Title_MZ.Visibility = state;
            Label_Value_MZ.Visibility = state;

            state = global.systemParameter.iAxisMX2 != -1 ? Visibility.Visible : Visibility.Hidden;
            Label_Title_MX2.Visibility = state;
            Label_Value_MX2.Visibility = state;

            state = global.systemParameter.iAxisMZ2 != -1 ? Visibility.Visible : Visibility.Hidden;
            Label_Title_MZ2.Visibility = state;
            Label_Value_MZ2.Visibility = state;

            state = global.systemParameter.iAxisR != -1 ? Visibility.Visible : Visibility.Hidden;
            Label_Title_R.Visibility = state;
            Label_Value_R.Visibility = state;

            state = global.systemParameter.iAxisMR != -1 ? Visibility.Visible : Visibility.Hidden;
            Label_Title_MR.Visibility = state;
            Label_Value_MR.Visibility = state;
        }
        private void Btn_Exit_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;

            if (global.Machine.currMachineState == MachineState.RUN || global.Machine.currMachineState == MachineState.OPERATE)
            {
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("运行中或操作中不允许关闭软件"), Lang.T("警告"), MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("是否关闭程序"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
            {
                try
                {
               
                    if (mobileCarrierWindow != null)
                    {
                        mobileCarrierWindow.Close();
                    }
                    if (parameterWindow != null)
                    {
                        parameterWindow.Close();
                    }

                    global.systemParameter.ShutdownNormal = false;
                    //如果是急停或者暂停状态

                    Common.Common.DustCollector(true, false, false);
                    if (global.IsDoubleSpindles)
                    {
                        Common.Common.DustCollector(false, false, false);
                    }

                    if (global.LCut != null)
                    {
                        //global.LCut.SetChiefAxisCooling(false,ref err);
                        global.LCut.ChiefAxisStop(ref err);

                        if (!global.IsEmerg && !global.IsPause && RESET)
                            global.LCut.MoveToCameraFocalDistance(false, false, ref MoErr);
                        //global.LCutter.MoveXToSafeby(ref MoErr);
                    }
                    if (global.RCut != null)
                    {
                        global.RCut.ChiefAxisStop(ref err);

                        if (!global.IsEmerg && !global.IsPause && RESET)
                            global.RCut.MoveToCameraFocalDistance(false, false, ref MoErr);
                        //global.RCutter.MoveXToSafeby(ref MoErr);
                    }

                    if (loginWindow != null)
                        loginWindow.Close();
                    if (pathViewWindow != null)
                        pathViewWindow.Close();
                    global.systemParameter.DisplayScanImg = (bool)DisplayScanImg.IsChecked;
                    global.systemParameter.LeftVisionParaPosition = (bool)Cb_LeftVisionParaPosition.IsChecked;
                    global.systemParameter.RightVisionParaPosition = (bool)Cb_RightVisionParaPosition.IsChecked;
                    Common.Common.SaveSystemData();

                    // 错误码待定
                    Common.Common.WriteMessage(true, thisFile, "Btn_Exit_Click", (int)SystemErr.Err_None, "-->" + Lang.T("退出系统"));

                    //global.logger.Info(System.Windows.Application.Current.Resources["LOGOUT"] as string);

                    bIsTimeToDie = true;
                    if (global.Management.Fingerprint)
                    {
                        if (IntPtr.Zero != mDevHandle)
                        {
                            zkfp2.CloseDevice(mDevHandle);
                            mDevHandle = IntPtr.Zero;
                        }
                    }

                    if (global.mes != null)
                    {
                        global.mes.RemoteUIMessageReceived -= OnRemoteMessage;
                        global.mes.OnCommandReceived = null;   // 清除委托引用
                        global.mes = null;
                    }

                    // 停止数据上传
                    global.StopMesUpload();
                }
                catch { }
                global.motion.SetOutput(global.systemIO.Output.Buzzer.index, 0, ref err);//蜂鸣器
                Run = false;
                SDSRun = false;
                StopRun = false;
                global.Machine.ExitService();
                CameraPage.Close();
                dpTimer.Stop();
                MonitorExt.Stop();
                MonitorExt.Dispose();
                this.Close();

            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

            // 启动机器状态上传
            global.StartMesUpload();

            String strBuilding = System.IO.File.GetLastWriteTime(this.GetType().Assembly.Location).ToString("yyyyMMddHH");
            Label_Title2.Content = $"V{AssemblyBuilder.GetExecutingAssembly().GetName().Version.ToString()}" + "-Building:" + strBuilding;
            Label_Title2.MouseDoubleClick += Version_MouseDoubleClick;
            MainControlEnable();
            ListBox_Message.FontSize = 14f;
            Common.Common.WriteMessage(true, thisFile, "Window_Loaded", (int)SystemErr.Err_None, Lang.T("-->系统:-->系统启动"));

            if (global.systemParameter.spindlesType == SpindlesType.Saw)
            {
                global.MouseWidth = 300;
                global.MouseHeight = global.systemParameter.SawThickness * MainWindow.mainWindow.CameraBorder.Height / (global.systemParameter.ResolutionY * global.CameraView_Height);
            }
            else
            {
                global.MouseWidth = global.systemParameter.CutterDiameter * CameraBorder.Width / (global.systemParameter.ResolutionX * global.CameraView_Width);
                global.MouseHeight = global.systemParameter.CutterDiameter * CameraBorder.Height / (global.systemParameter.ResolutionY * global.CameraView_Height);
            }
            global.leftParameter.BatchYield = 0;
            if (global.RPlat != null)
            {
                global.rightParameter.BatchYield = 0;
            }

            dpTimer = new DispatcherTimer();
            dpTimer.Interval = TimeSpan.FromMilliseconds(500);
            dpTimer.Tick += Dptimer_Tick;
            dpTimer.Start();


            MonitorExt = new System.Timers.Timer();
            MonitorExt.Elapsed += new ElapsedEventHandler(MonitorExt_Tick);
            MonitorExt.AutoReset = true;
            MonitorExt.Interval = 1000;
            MonitorExt.Start();

            if (g_moduleErr[0] == false)
                Common.Common.WriteMessage(false, thisFile, "Window_Loaded", (int)SystemErr.Err_SYSTEM_MOTION_FAIL, Lang.T("系统:") + Lang.T("控制器链接失败，请检测IP地址!"));
            if (g_moduleErr[1] == false)
                Common.Common.WriteMessage(false, thisFile, "Window_Loaded", (int)SystemErr.Err_SYSTEM_IOLOAD_FAIL, Lang.T("系统:") + Lang.T("系统参数加载失败"));
            if (g_moduleErr[2] == false)
                Common.Common.WriteMessage(false, thisFile, "Window_Loaded", (int)SystemErr.Err_SYSTEM_PLC_FAIL, Lang.T("系统:") + Lang.T("轴参数设置失败"));
            if (g_moduleErr[3] == false)
                Common.Common.WriteMessage(false, thisFile, "Window_Loaded", (int)SystemErr.Err_SYSTEM_LRDATA_FAIL, Lang.T("系统:") + Lang.T("界面数据加载失败"));
            if (g_moduleErr[4] == false)
                Common.Common.WriteMessage(false, thisFile, "Window_Loaded", (int)SystemErr.Err_SYSTEM_CAMERA_FAIL, Lang.T("系统:") + Lang.T("相机加载失败"));
            if (global.Management.Fingerprint)
            {
                if (g_moduleErr[5] == false)
                    Common.Common.WriteMessage(false, thisFile, "Window_Loaded", (int)SystemErr.Err_SYSTEM_FINGER_INIT_FAIL, Lang.T("系统:") + Lang.T("-->指纹初始化失败"));
                if (g_moduleErr[6] == false)
                    Common.Common.WriteMessage(false, thisFile, "Window_Loaded", (int)SystemErr.Err_SYSTEM_NOT_FIND_FINGER, Lang.T("系统:") + Lang.T("没有指纹仪可链接"));
                if (g_moduleErr[7] == false)
                    Common.Common.WriteMessage(false, thisFile, "Window_Loaded", (int)SystemErr.Err_SYSTEM_INIT_DB_FAIL, Lang.T("-->系统:-->初始化指纹仪DB失败"));
            }
            if (g_moduleErr[8] == false)
            {
                Common.Common.WriteMessage(false, thisFile, "Window_Loaded", (int)SystemErr.Err_airPressure_Abnormal, Lang.T("-->系统:-->主气压不足"));
            }
            if (g_moduleErr[9] == false)
                Common.Common.WriteMessage(false, thisFile, "Window_Loaded", (int)SystemErr.Err_SYSTEM_INIT_PALLETIZE_FAIL, Lang.T("-->系统:-->移载模块初始化失败"));
            CameraUIView_Width = CameraBorder.ActualHeight * 1.25;
            CameraUIView_Height = CameraBorder.ActualHeight;
            //global.CutterTotalNum = 12;

            MainWindow.mainWindow.CameraContainer.Source = new Uri("pages/CameraPage.xaml", UriKind.RelativeOrAbsolute);

            global.Machine.SetMachineState(MachineState.IDEL);

            global.Machine.RecvEvent += Machine_RecvEvent;
            global.Machine.StartService();
            //Common.PublicModelMethod.SetMaChineState((int)MachineState.IDEL);
            if (global.systemParameter.PassMode)
            {
                Label_OffLine.Content = Lang.T("过板模式");

            }
            else if (global.systemParameter.ManualMode && global.systemParameter.TestMode)
            {
                Label_OffLine.Content = Lang.T("离线-测试模式");
            }
            else if (!global.systemParameter.ManualMode && global.systemParameter.TestMode)
            {
                Label_OffLine.Content = Lang.T("在线-测试模式");
            }
            else if (global.systemParameter.ManualMode)
            {
                Label_OffLine.Content = Lang.T("离线");
            }
            else if (!global.systemParameter.ManualMode)
            {
                Label_OffLine.Content = Lang.T("在线");
            }

            if (SoftType != 33)
            {
             //  SoftDate = Convert.ToDateTime("2026-10-09").Date;
                int days = (SoftDate.Date - DateTime.Now.Date).Days;
                //int days = Convert.ToInt32(SoftDate.ToString("yyyyMMdd")) - Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd"));
                if (days <= global.systemParameter.DueDate)
                {
                    if (days > 0)
                    {
                        Label_Softenttity.Content = Lang.T("您的试用期还有") + days.ToString() + Lang.T("天");
                    }
                    else
                    {
                        Label_Softenttity.Content = Lang.T("您的试用期已经过期:") + Math.Abs(days).ToString() + Lang.T("天"); ;
                    }
                }
                else
                {
                    Label_Softenttity.Visibility = Visibility.Hidden;
                }
            }
            else
            {
                Label_Softenttity.Visibility = Visibility.Hidden;
            }




            MesHelper.LoadProdect();

            if (global.mes == null)
            {
                MesProjectType mes = (MesProjectType)((int)global.Management.mesType);
                global.mes = MesFactory.CreateInstance(mes);
            }

            // 注册同步委托（如果子类支持，则会被调用；若不支持，基类属性为 null 不报错）
            global.mes.OnCommandReceived = HandleMesCommand;

            // 订阅远程消息事件（基类事件，所有子类均可触发）
            global.mes.RemoteUIMessageReceived += OnRemoteMessage;

            // 启动监听（基类为空实现，子类可重写）
            global.mes.StartListening();


        }

        public void CheckSoftwareActivation()
        {
            if (_SoftInit)
            {
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    if (SoftType != 33)
                    {
                        int days = (SoftDate.Date - DateTime.Now.Date).Days;
                        //int days = Convert.ToInt32(SoftDate.ToString("yyyyMMdd")) - Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd"));
                      
                        if (days <= global.systemParameter.DueDate)
                        {
                            if (days > 0)
                            {
                                Label_Softenttity.Content = Lang.T("您的试用期还有") + days.ToString() + Lang.T("天");
                            }
                            else
                            {
                                if (act != null) return;
                               if (SoftDate .Date< DateTime.Now.Date)
                                {
                                    Label_Softenttity.Content = Lang.T("您的试用期已经过期:") + Math.Abs(days).ToString() + Lang.T("天");
                                    act = new ActivationDetails();
                                    bool? result = act.ShowDialog();
                                    if (result != true)
                                    {
                                        Environment.Exit(0);
                                    }
                                    else
                                    {
                                        string dateTime = string.Empty;
                                        string msg = string.Empty;
                                        if (Core.ValidateRegistration(out SoftType, out dateTime, out msg))
                                        {
                                            dateTime = dateTime + " 00:00";
                                            SoftDate = Convert.ToDateTime(dateTime).Date;
                                            DateTime parsedAuthDate;
                                            string formattedAuthDate;
                                         if (TryParseAuthDate(dateTime, out parsedAuthDate, out formattedAuthDate))
                                              {
                                                    //global.Date = formattedAuthDate;
                                                    SoftDate = parsedAuthDate;
                                              }


                                        }
                                        act = null;
                                    }
                                }
                                else
                                {
                                    Label_Softenttity.Content = Lang.T("您的试用期天数：") + SoftDate.ToString() + Lang.T("天");
                                }


                            }
                        }
                        else
                        {
                            Label_Softenttity.Visibility = Visibility.Hidden;
                        }
                    }
                }));
            }
        }

        /// <summary>
        /// 安全信号处理机制
        /// </summary>
        /// <param name="mType"></param>
        /// <param name="sType"></param>
        /// <param name="msg"></param>
        private void Machine_RecvEvent(Machine.MachineSigType mType, int sType, string msg)
        {
            try
            {
                Common.Common.ClipCursor(IntPtr.Zero);
                int err = 0;
                switch (mType)
                {
                    case Machine.MachineSigType.START:
                        if (global.Machine.currMachineState == MachineState.STANDBY || global.Machine.currMachineState == MachineState.PAUSE)
                        {
                            if (!global.IsBtnStart)
                            {
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    Btn_Start_Click(null, null);
                                }));
                            }
                        }
                        break;
                    case Machine.MachineSigType.STOP:
                        if (global.IsStart)
                        {
                            Common.Common.WriteMessage(true, thisFile, "收到MachineSigType.STOP停止消息", (int)SystemErr.Err_None, Lang.T("-->操作:-->停止运行"));
                            this.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                Btn_Stop_Click(null, null);
                            }));
                        }
                        break;
                    case Machine.MachineSigType.EMERG:
                        //处理界面按钮状态
                        if (global.IsHome)
                        {
                            StopWork();
                        }

                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            scanWindow?.Close();
                            parameterWindow?.Close();
                            mobileCarrierWindow?.Close();
                            MainWindow.mainWindow.ShowMainMenu();
                            MainControlEnable();
                        EMERG:
                        //打开蜂鸣器 常鸣
                        Common.Common.LightingControlAndBuzzer(false, false, true, 2, ref err);
                        //弹窗提示
                        MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
                        if (r.Type == ResultType.Yes)
                        {
                            Common.Common.LightingControlAndBuzzer(false, false, true, 0, ref err);
                            bool value = false;
                            global.Machine.GetDeviceEmerg(ref value, ref sType, ref err);
                            if (value)
                            {
                                msg = global.Machine.GetErrDescription(sType);
                                goto EMERG;
                            }
                        }
                        }));
                        break;
                    case Machine.MachineSigType.PAUSE:
                        Common.Common.LightingControlAndBuzzer(true, false, false, 1, ref err);
                        break;
                    case Machine.MachineSigType.RESUME: //当前信号取消
                        Common.Common.LightingControlAndBuzzer(false, true, false, 1, ref err);
                        break;
                    case Machine.MachineSigType.GRATING_LEFT_OPEN:
                    case Machine.MachineSigType.GRATING_RIGHT_OPEN:
                        if (mType == Machine.MachineSigType.GRATING_LEFT_OPEN)
                        {
                            Common.Common.WriteMessage(true, thisFile, "Machine_RecvEvent", 0, Lang.T("-->左安全光栅被触发"));
                        }
                        else if (mType == Machine.MachineSigType.GRATING_RIGHT_OPEN)
                        {
                            Common.Common.WriteMessage(true, thisFile, "Machine_RecvEvent", 0, Lang.T("-->右安全光栅被触发"));
                        }
                        Common.Common.LightingControlAndBuzzer(false, false, true, 2, ref err);
                        if (global.IsHome)
                        {
                            StopWork();
                        }
                        bool value1 = false, value2 = false;
                        int sigType = 0;
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                        GRATING:
                        MessageResult SafeGrating = Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Warn);
                        if (SafeGrating.Type == ResultType.Yes)
                        {
                            global.Machine.GetSafeGratingState(ref value1, ref value2, ref sigType, ref err);
                            if (value1 || value2)
                            {
                                goto GRATING;
                            }
                            if (global.Machine.currMachineState == MachineState.RUN)
                            {
                                Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                            }
                            else
                            {
                                Common.Common.LightingControlAndBuzzer(true, false, false, 0, ref err);
                            }

                            global.Machine.MachineResume(ref err);
                        }

                        }));
                        if (global.StopHome)
                        {
                            global.Machine.SetMachineState(MachineState.HOMEFAIL);
                        }
                        global.CameraCanvasClick = false;
                        break;

                    case Machine.MachineSigType.GRATING_OnLine_OPEN:
                        Common.Common.WriteMessage(true, thisFile, "Machine_RecvEvent", 0, Lang.T("-->在线安全光栅被触发"));
                        Common.Common.LightingControlAndBuzzer(false, false, true, 2, ref err);
                        if (global.IsHome)
                        {
                            StopWork();
                        }
                        bool OnlineValue1 = false, OnlineValue2 = false;
                        int oType = 0;
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                        GRATING:
                            MessageResult SafeGrating = Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Warn);
                            if (SafeGrating.Type == ResultType.Yes)
                            {
                                global.Machine.GetOnLineSafeGratingState(ref OnlineValue1, ref OnlineValue2, ref oType, ref err);
                                if (OnlineValue1)
                                {
                                    goto GRATING;
                                }
                                if (global.Machine.currMachineState == MachineState.RUN)
                                {
                                    Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                                }
                                else
                                {
                                    Common.Common.LightingControlAndBuzzer(true, false, false, 0, ref err);
                                }

                                global.Machine.MachineResume(ref err);
                            }

                        }));
                        if (global.StopHome)
                        {
                            global.Machine.SetMachineState(MachineState.HOMEFAIL);
                        }
                        global.CameraCanvasClick = false;
                        break;
                    case Machine.MachineSigType.SAFEDOOR_OPEN:
                        global.SafeDoorOpend = true;
                        Common.Common.WriteMessage(false, thisFile, "Machine_RecvEvent", sType, msg);
                        Common.Common.LightingControlAndBuzzer(false, false, true, 2, ref err);
                        if (global.IsHome)
                        {
                            StopWork();
                        }
                        bool open = false;
                        sigType = 0;
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                    SAFEDOOR:
                        MessageResult SafeDoor = Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Warn);
                        if (SafeDoor.Type == ResultType.Yes)
                        {
                            global.Machine.GetSafeDoorState(ref open, ref sigType, ref err);
                            if (open)
                            {
                                goto SAFEDOOR;
                            }
                            if (global.Machine.currMachineState == MachineState.RUN)
                            {
                                Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                            }
                            else
                            {
                                Common.Common.LightingControlAndBuzzer(true, false, false, 0, ref err);
                            }

                            global.Machine.MachineResume(ref err);
                        }

                        }));
                        if (global.StopHome)
                        {
                            global.Machine.SetMachineState(MachineState.HOMEFAIL);
                        }
                        global.CameraCanvasClick = false;
                        break;
                    case Machine.MachineSigType.GRATING_LEFT_CLOSE:
                    case Machine.MachineSigType.GRATING_RIGHT_CLOSE:
                    case Machine.MachineSigType.SAFEDOOR_CLOSE:
                        if (global.IsStart)
                        {
                            Common.Common.LightingControlAndBuzzer(true, false, false, 0, ref err);
                        }
                        else
                        {

                            if (global.Machine.currMachineState == MachineState.RUN)
                            {
                                Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                            }
                            else
                            {
                                Common.Common.LightingControlAndBuzzer(true, false, false, 0, ref err);
                            }
                        }
                        global.CameraCanvasClick = false;
                        Common.Common.WriteMessage(true, thisFile, "Machine_RecvEvent", sType, msg);
                        break;
                    case Machine.MachineSigType.PLC_PAUSE:
                        Common.Common.LightingControlAndBuzzer(false, false, true, 2, ref err);
                    PAUSE:
                        MessageResult re = Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.YesNo, MessageLevel.Warn);
                        if (re.Type == ResultType.Yes)
                        {
                            Common.Common.LightingControlAndBuzzer(false, false, true, 0, ref err);
                            bool value = false;
                            global.palletize.ClearAlarm(ref err);
                            global.Machine.GetPLCAxisAlarm(ref value, ref sType, ref err);
                            if (value)
                            {
                                msg = global.Machine.GetErrDescription(sType);
                                goto PAUSE;
                            }
                        }
                        else
                        {
                            //强制停止逻辑 
                            if (global.IsStart)
                            {
                                global.SysArmStop = true;
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    MainWindow.mainWindow.Btn_Stop_Click(null, null);
                                }));
                            }

                        }
                        break;
                    case Machine.MachineSigType.SPINDLE:
                        Common.Common.WriteMessage(false, thisFile, "Machine_RecvEvent", (int)SystemErr.Err_Spindle_Alarm, Lang.T("-->系统:-->主轴报警"));
                        Common.Common.LightingControlAndBuzzer(false, false, true, 2, ref err);
                        if (global.IsHome)
                        {
                            StopWork();
                        }
                        string title = Lang.T("主轴报警，点击Yes尝试复位主轴");
                        if (sType == (int)SystemErr.Err_Saw_Alarm)
                            title = Lang.T("主轴报警，点击Yes尝试复位主轴");
                        MessageResult s = Seprays.Core.Control.MessageWindow.ShowDialog(title, MessageButton.YesNo, MessageLevel.Warn);
                        if (s.Type == ResultType.Yes)
                        {
                            //暂停蜂鸣
                            Common.Common.LightingControlAndBuzzer(false, false, true, 0, ref err);
                            if (sType == (int)SystemErr.Err_Spindle_Alarm)
                            {
                                //这里待完善
                                global.LeftSpindle.CloseSpindle(ref err);
                                global.LeftSpindle.ResetSpindle(ref err);
                            }
                            else if (sType == (int)SystemErr.Err_Spindle_Alarm2)
                            {
                                global.RightSpindle.CloseSpindle(ref err);
                                global.RightSpindle.ResetSpindle(ref err);
                            }
                            else if (sType == (int)SystemErr.Err_Saw_Alarm)
                            {
                                global.LeftSawSpindle.CloseSpindle(ref err);
                                global.LeftSawSpindle.ResetSpindle(ref err);
                            }


                            bool value = false;
                            global.Machine.GetChiefAxisAlarm(ref value, ref sType, ref err);
                            if (value)
                            {
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("复位失败，请关闭设备断电重启"), MessageButton.Yes, MessageLevel.Warn);
                            }
                            else
                            {
                                global.motion.SetOutput(global.systemIO.Output.SpindleStart.index, 1, ref err);
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("主轴复位成功，请点击启动按钮继续运行"), MessageButton.Yes, MessageLevel.Warn);
                            }

                        }
                        else
                        {
                           


                            ////强制停止逻辑 
                            //if (global.IsStart)
                            //{
                            //    this.Dispatcher.BeginInvoke(new Action(() =>
                            //    {
                            //        MainWindow.mainWindow.Btn_Stop_Click(null, null);
                            //    }));
                            //}
                        }
                        if (global.IsStart)
                        {
                            global.SysArmStop = true;
                            Common.Common.WriteMessage(true, thisFile, "主轴异常触发停止", (int)SystemErr.Err_None, Lang.T("-->操作:-->停止运行"));
                            this.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                MainWindow.mainWindow.Btn_Stop_Click(null, null);
                            }));
                        }

                        break;
                    default:
                        break;

                }
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
            }
        }

        /// <summary>
        /// 加载左右切割模形
        /// </summary>
        public void LoadParamData()
        {
            try
            {
                if (String.IsNullOrEmpty(global.Management.LeftProjPath))
                {
                    global.Management.LeftProjPath = @"D:\ProjFile-L\";
                }
                if (String.IsNullOrEmpty(global.Management.RightProjPath))
                {
                    global.Management.RightProjPath = @"D:\ProjFile-R\";
                }
                if (string.IsNullOrEmpty(global.systemParameter.LeftProjName))
                {
                    global.systemParameter.LeftProjPath = global.Management.LeftProjPath;
                    global.systemParameter.LeftProjName = "Test" + "-L.pro";
                    if (!Directory.Exists(global.systemParameter.LeftProjPath))
                    {
                        Directory.CreateDirectory(global.systemParameter.LeftProjPath);
                        File.Create(System.IO.Path.Combine(global.systemParameter.LeftProjPath, global.systemParameter.LeftProjName)).Close(); 
                    }
                }
                else
                {
                    if (!Directory.Exists(global.systemParameter.LeftProjPath))  // + global.systemParameter.LeftProjName))
                    {

                        global.systemParameter.LeftProjPath = global.Management.LeftProjPath;
                        global.systemParameter.LeftProjName = "Test" + "-L.pro";
                        Directory.CreateDirectory(global.systemParameter.LeftProjPath);
                        File.Create(System.IO.Path.Combine(global.systemParameter.LeftProjPath, global.systemParameter.LeftProjName)).Close(); 
                    }
                    else if (!File.Exists(System.IO.Path.Combine(global.systemParameter.LeftProjPath, global.systemParameter.LeftProjName)))
                    {

                        global.systemParameter.LeftProjPath = global.Management.LeftProjPath;
                        global.systemParameter.LeftProjName = "Test" + "-L.pro";
                        File.Create(System.IO.Path.Combine(global.systemParameter.LeftProjPath, global.systemParameter.LeftProjName)).Close();
                        
                    }

                    {
                        if (!global.systemParameter.LeftProjName.Contains("-L.pro"))
                        {
                            global.systemParameter.LeftProjName = global.systemParameter.LeftProjName.Replace(".pro", "") + "-L.pro";
                        }
                        BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.LeftProjPath, global.systemParameter.LeftProjName);
                        global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;
                        if (global.leftParameter == null || global.leftParameter.dt.Rows.Count==0)
                        {
                      
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("左档案为空,请重新配置/检查所有参数"), MessageButton.Yes, MessageLevel.Error);

                            Common.Common.WriteMessage(false, thisFile, "LoadParamData", 0, Lang.T("左档案为空"));
                            global.leftParameter = new LRParam();
                            //为空时新建个空档案，使用默认值，防止操作异常
                            Dispatcher.Invoke(new Action(() =>
                            {
                              
                                global.leftParameter.WorkingHeight = 25;
                                global.leftParameter.WorkingHeight2 = 25;
                                global.leftParameter.markType = MarkSearchType.Template_Circle;
                                global.leftParameter.RestrictedArea = 200;
                                global.leftParameter.MatchedFilter = 0;
                                global.leftParameter.TemplateFiltering = 0;
                                global.leftParameter.AutomaticThreshold = true;
                                global.leftParameter.Number = 1;
                                   //  global.leftParameter.FoolProofImageMark = new Bitmap(70, 70);
                                   //global.leftParameter.Ho_FoolProofImageMark = new HObject();

                                   //  global.leftParameter = new LRParam();



                                   // ============

                                   Tb_Property4.Text = global.systemParameter.LeftProjName;
                                Lb_MW_LeftProductName.Content = global.systemParameter.LeftProjName;


                                global.leftParameter.CumulativeProduction = 0;
                                Lb_MW_LeftCumulativeProduction.Content = global.leftParameter.CumulativeProduction.ToString();
                                global.leftParameter.BatchYield = 0;
                                Lb_MW_LeftBatchYield.Content = global.leftParameter.BatchYield.ToString();
                                global.leftParameter.AverageWorkHours = 0;
                                Lb_MW_LeftAverageWorkHours.Content = global.leftParameter.AverageWorkHours.ToString();
                                global.leftParameter.PieceTime = 0;
                                Lb_MW_LeftPieceTime.Content = global.leftParameter.PieceTime.ToString();
                                global.leftParameter.CutAmountAll = true;
                                Cb_LeftAll.IsChecked = true;
                                global.leftParameter.CameraFocalDistance = global.systemParameter.DefaultFocusPosition;
                                Cb_LeftFoolProofParaPosition.IsChecked = global.leftParameter.FoolProofParaPosition;
                                global.leftParameter.CutterDiameter = (float)1;
                                SetLeftCutAmount();
                                SetLeftCutAmountUI();
                                InitPalletizeLRParam();
                                global.leftParameter.WorkingHeight = 25;
                                global.leftParameter.WorkingHeight2 = 25;
                                global.leftParameter.markType = MarkSearchType.Template_Circle;
                                global.leftParameter.RestrictedArea = 200;
                                global.leftParameter.MatchedFilter = 0;
                                global.leftParameter.TemplateFiltering = 0;
                                global.leftParameter.AutomaticThreshold = true;
                                global.leftParameter.Number = 1;
                                this.LeftDataGrid.ItemsSource = global.leftParameter.dt.DefaultView;
                                this.LeftDataGrid.UpdateLayout();
                                   //   Common.Common.WriteMessage(true, thisFile, "Btn_LeftArchiveNew_Click", (int)SystemErr.Err_None, Lang.T("开新档案") + global.systemParameter.LeftProjName);
                                   Common.Common.SaveProductData(true);
                            }));
                        }
                        if (global.leftParameter.CutterDiameter == 0)
                        {
                            global.leftParameter.CutterDiameter = 1;
                        }

                        AdaptDt(global.leftParameter.dt);
                        //if (global.leftParameter.dt.Columns.Count<=17)
                        //{
                        //    DataColumn column = new DataColumn("EdgeOffset", typeof(bool));
                        //    column.DefaultValue = false;
                        //    global.leftParameter.dt.Columns.Add(column);


                        //}


                        Dispatcher.BeginInvoke(new Action(() =>
                        {
                            this.LeftDataGrid.ItemsSource = global.leftParameter.dt.DefaultView;
                            this.LeftDataGrid.UpdateLayout();
                        }));
                    }
                }

                if (string.IsNullOrEmpty(global.systemParameter.RightProjName))
                {
                    global.systemParameter.RightProjPath = global.Management.RightProjPath;
                    global.systemParameter.RightProjName = "Test" + "-R.pro";
                    if (!Directory.Exists(global.systemParameter.RightProjPath))
                    {
                        Directory.CreateDirectory(global.systemParameter.RightProjPath);
                        File.Create(System.IO.Path.Combine(global.systemParameter.RightProjPath, global.systemParameter.RightProjName)).Close(); 
                    }
                }
                else
                {
                    if (!Directory.Exists(global.systemParameter.RightProjPath)) // + global.systemParameter.RightProjName))
                    {
                        global.systemParameter.RightProjPath = global.Management.RightProjPath;
                        global.systemParameter.RightProjName = "Test" + "-R.pro";
                        Directory.CreateDirectory(global.systemParameter.RightProjPath);
                        File.Create(System.IO.Path.Combine(global.systemParameter.RightProjPath, global.systemParameter.RightProjName));
                    }
                    else if (!File.Exists(System.IO.Path.Combine(global.systemParameter.RightProjPath, global.systemParameter.RightProjName)))
                    {
                        global.systemParameter.RightProjPath = global.Management.RightProjPath;
                        global.systemParameter.RightProjName = "Test" + "-R.pro";
                        File.Create(System.IO.Path.Combine(global.systemParameter.RightProjPath, global.systemParameter.RightProjName)).Close(); 
                    }
                    //else
                    {
                        if (!global.systemParameter.RightProjName.Contains("-R.pro"))
                        {
                            global.systemParameter.RightProjName = global.systemParameter.RightProjName.Replace(".pro", "") + "-R.pro";
                        }
                        BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.RightProjPath, global.systemParameter.RightProjName);
                        global.rightParameter = BinaryFormatterClass.Deserialize() as LRParam;
                        //为空时新建个空档案，使用默认值，防止操作异常
                        if (global.rightParameter == null || global.rightParameter.dt.Rows.Count == 0)
                        {
                          //  Common.Common.ShowMessageBox(System.Windows.Application.Current.Resources["RIGHT_FILE_EMPT"] as string);
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("右档案为空,请重新配置/检查所有参数"), MessageButton.Yes, MessageLevel.Error);

                            Common.Common.WriteMessage(false, thisFile, "LoadParamData", 0, Lang.T("右档案为空"));
                            global.rightParameter = new LRParam();
                            Dispatcher.Invoke(new Action(() =>
                            {
                              

                                this.RightDataGrid.ItemsSource = global.rightParameter.dt.DefaultView;
                                //this.RightDataGrid.UpdateLayout();

                                
                                Tb_Property8.Text = global.systemParameter.RightProjName;
                                Lb_MW_RightProductName.Content = global.systemParameter.RightProjName;

                                global.rightParameter.CumulativeProduction = 0;
                                Lb_MW_RightCumulativeProduction.Content = global.rightParameter.CumulativeProduction.ToString();
                                global.rightParameter.BatchYield = 0;
                                Lb_MW_RightBatchYield.Content = global.rightParameter.BatchYield.ToString();
                                global.rightParameter.AverageWorkHours = 0;
                                Lb_MW_RightAverageWorkHours.Content = global.rightParameter.AverageWorkHours.ToString();
                                global.rightParameter.PieceTime = 0;
                                Lb_MW_RightPieceTime.Content = global.rightParameter.PieceTime.ToString();
                                global.rightParameter.CutAmountAll = true;
                                Cb_RightAll.IsChecked = true;
                                global.rightParameter.CameraFocalDistance = global.systemParameter.RightDefaultFocusPosition;
                                Cb_RightFoolProofParaPosition.IsChecked = global.rightParameter.FoolProofParaPosition;
                                global.rightParameter.CutterDiameter =(float)1;
                                SetRightCutAmount();
                                SetRightCutAmountUI();
                                global.rightParameter.WorkingHeight = 25;
                                global.rightParameter.WorkingHeight2 = 25;
                                global.rightParameter.markType = MarkSearchType.Template_Circle;
                                global.rightParameter.RestrictedArea = 200;
                                global.rightParameter.MatchedFilter = 0;
                                global.rightParameter.TemplateFiltering = 0;
                                global.rightParameter.AutomaticThreshold = true;
                                global.rightParameter.Number = 1;
                                Common.Common.SaveProductData(false);
                            }));
                         
                         
                        }

                        if (global.rightParameter.CutterDiameter == 0)
                        {
                            global.rightParameter.CutterDiameter = 1;
                        }
                        AdaptDt(global.rightParameter.dt);
                        //if (global.rightParameter.dt.Columns.Count <= 17)
                        //{
                        //    DataColumn column = new DataColumn("EdgeOffset", typeof(bool));
                        //    column.DefaultValue = false;
                        //    global.rightParameter.dt.Columns.Add(column);


                        //}
                        Dispatcher.BeginInvoke(new Action(() =>
                        {
                            this.RightDataGrid.ItemsSource = global.rightParameter.dt.DefaultView;
                            //this.RightDataGrid.UpdateLayout();
                        }));
                    }
                }
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    if (global.systemParameter.InitialWindownSet && !string.IsNullOrWhiteSpace(global.systemParameter.ModelName))
                    {
                        Label_ModelType.Content = global.systemParameter.ModelName;
                    }
                    else
                    {
                        Label_ModelType.Content = global.Management.deviceType.ToString();
                    }
                    //Label_ModelType.Content = global.Management.deviceType.ToString();
                    Tb_Property4.Text = global.systemParameter.LeftProjName;
                    Tb_Property8.Text = global.systemParameter.RightProjName;

                    DisplayScanImg.IsChecked = global.systemParameter.DisplayScanImg;
                    Cb_LeftVisionParaPosition.IsChecked = global.systemParameter.LeftVisionParaPosition;
                    Cb_RightVisionParaPosition.IsChecked = global.systemParameter.RightVisionParaPosition;

                    Cb_AutoPrecipitron.IsChecked = global.systemParameter.AutoPrecipitron;
                    Cb_ForcePrecipitron.IsChecked = global.systemParameter.ForcePrecipitron;
                    if (global.systemParameter.AutoPrecipitron)
                    {
                        global.systemParameter.ForcePrecipitron = false;
                        Cb_ForcePrecipitron.IsChecked = false;
                        Cb_ForcePrecipitron.IsEnabled = false;
                        Common.Common.DustCollector(true, false, false);
                    }
                    if (global.systemParameter.ForcePrecipitron)
                    {
                        global.systemParameter.AutoPrecipitron = false;
                        Cb_AutoPrecipitron.IsChecked = false;
                        Cb_AutoPrecipitron.IsEnabled = false;
                        if (global.IsDoubleSpindles)
                        {
                            Common.Common.DustCollector(false, true, false);
                        }
                        
                    }

                    ShowTestModeInfo(global.systemParameter.TestMode);

                    SetLeftInfoUI();
                    SetRightInfoUI();
                    if (global.systemParameter.SinglePlatMode)
                    {
                        RightProperty.Visibility = Visibility.Hidden;
                        RightPathDataGrid.Visibility = Visibility.Hidden;
                    }
                    else
                    {
                        switch (global.Management.deviceType.ToString())
                        {
                            case "ZM360AT":
                                RightProperty.Visibility = Visibility.Hidden;
                                RightPathDataGrid.Visibility = Visibility.Hidden;
                                break;
                            default:
                                RightProperty.Visibility = Visibility.Visible;
                                RightPathDataGrid.Visibility = Visibility.Visible;
                                break;
                        }
                    }
                }));
               

                InitPalletizeLRParam();

            }
            catch { }

            ramStatusThread = new Thread(Common.PublicModelMethod.RamStatusThreadFun);
            ramStatusThread.IsBackground = true;
            ramStatusThread.Start();
            
        }

        /// <summary>
        /// 初始化指纹识别线程
        /// </summary>
        public void InitFingerprint()
        {
            if (global.Management.Fingerprint)
            {
                byte[] paramValue = new byte[4];
                int size = 4;
                zkfp2.GetParameters(mDevHandle, 1, paramValue, ref size);
                zkfp2.ByteArray2Int(paramValue, ref mfpWidth);

                size = 4;
                zkfp2.GetParameters(mDevHandle, 2, paramValue, ref size);
                zkfp2.ByteArray2Int(paramValue, ref mfpHeight);

                FPBuffer = new byte[mfpWidth * mfpHeight];
                Thread captureThread = new Thread(new ThreadStart(PublicModelMethod.DoCapture));
                captureThread.IsBackground = true;
                captureThread.Start();
                bIsTimeToDie = false;
            }
        }


        private void Btn_Function8_Click(object sender, RoutedEventArgs e)
        {
            Common.Common.CloseAllPopups();
            Common.Common.WriteMessage(true, thisFile, "Btn_Function8_Click", (int)SystemErr.Err_None, Lang.T("-->操作:-->参数设置"));
            MainWindow.mainWindow.sidePanel.Visibility = Visibility.Hidden;
            parameterWindow = new ParameterWindow();
            parameterWindow.Owner = this;
            parameterWindow.ShowDialog();

            MainWindow.cameraPage.ResolutionX = global.systemParameter.ResolutionX;
            MainWindow.cameraPage.ResolutionY = global.systemParameter.ResolutionY;
            if (global.systemParameter.FoolProof)
            {
                Cb_LeftFoolProofParaPosition.Visibility = Visibility.Visible;
                Cb_RightFoolProofParaPosition.Visibility = Visibility.Visible;
                TX_FoolProof.Visibility = Visibility.Visible;
            }
            else
            {
                Cb_LeftFoolProofParaPosition.Visibility = Visibility.Hidden;
                Cb_RightFoolProofParaPosition.Visibility = Visibility.Hidden;
                TX_FoolProof.Visibility = Visibility.Hidden;
            }
            if (global.systemParameter.EnableIonWind)
            {
                Cb_IonWind1.Visibility = Visibility.Visible;
                Cb_IonWind2.Visibility = Visibility.Visible;
                lb_IonWind.Visibility = Visibility.Visible;
            }
            else
            {
                Cb_IonWind1.Visibility = Visibility.Hidden;
                Cb_IonWind2.Visibility = Visibility.Hidden;
                lb_IonWind.Visibility = Visibility.Hidden;
            }
            if (global.systemParameter.LRConsistency && global.IsDoublePlat)
            {
                Btn_Property6.Visibility = Visibility.Collapsed;
                RightProperty.ColumnDefinitions[1].Width = GridLength.Auto;
            }
            else
            {
                Btn_Property6.Visibility = Visibility.Visible;
                Btn_Property6.Style = FindResource("ButtonStyle12") as Style;
                this.Btn_Property6.DataContext = new MainWindowViewModel(this.Btn_Property6, this.Btn_Property6.FontFamily, this.Btn_Property6.FontStyle, this.Btn_Property6.FontWeight, this.Btn_Property6.FontStretch, this.Btn_Property6.Content.ToString(), 1.0, 0.23);
                this.Btn_Property6.FontSize = this.Btn_Property2.FontSize;
                RightProperty.ColumnDefinitions[1].Width = new GridLength(2, GridUnitType.Star);
            }
            DebugLog.DebugModel = global.systemParameter.DebugLog;
            dpTimer.Start();
            Common.Common.CloseAllPopups();
            if (global.systemParameter.PassMode)
            {
                Label_OffLine.Content = Lang.T("过板模式");

            }
            else if (global.systemParameter.ManualMode && global.systemParameter.TestMode)
            {
                Label_OffLine.Content = Lang.T("离线-测试模式");
            }
            else if (!global.systemParameter.ManualMode && global.systemParameter.TestMode)
            {
                Label_OffLine.Content = Lang.T("在线-测试模式");
            }
            else if (global.systemParameter.ManualMode)
            {
                Label_OffLine.Content = Lang.T("离线");
            }
            else if (!global.systemParameter.ManualMode)
            {
                Label_OffLine.Content = Lang.T("在线");
            }

        }

        /// <summary>
        /// 通知圆钮变色
        /// </summary>
        /// <param name="contentControl"></param>
        /// <param name="address"></param>
        /// <param name="Out"></param>
        public void ContentControlDisplay(ContentControl contentControl, int index, bool input)
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                int err = 0; UInt32 ioValue = 0;

                if (input)
                {
                    if (index != -1)
                    {
                        global.motion.GetInput(index, ref ioValue, ref err);
                    }
                }
                else
                {
                    if (index != -1)
                    {
                        global.motion.GetOutput(index, ref ioValue, ref err);
                    }
                }

                if (ioValue == 0)
                {
                    contentControl.Background = new SolidColorBrush(Colors.Gray);
                }
                else if (ioValue == 1)
                {
                    contentControl.Background = new SolidColorBrush(Colors.Green);
                }
                else
                {
                    contentControl.Background = new SolidColorBrush(Colors.White);
                }
            }));
        }

        public string dispText(int Outvalue)
        {
            switch (Outvalue)
            {
                case 0:
                    return Lang.T("0：无状态");
                case 1:
                    return Lang.T("1：初始化中");
                case 2:
                    return Lang.T("2：初始化完成");
                case 3:
                    return Lang.T("3：自动运行中");
                case 4:
                    return Lang.T("4：停止中");
                case 5:
                    return Lang.T("5：报警中");
                case 6:
                    return Lang.T("6：清料中");
                case 7:
                    return Lang.T("7：待机状态");
                default:
                    return Lang.T("未知");
            }
        }

        private void Dptimer_Tick(object sender, EventArgs e)
        {
            int err = 0;
            try
            {
                MoErr = 0;
                int nAxis = global.systemParameter.iAxisZ;
                float pos = 0;
                global.motion.GetPosition(nAxis, ref pos, ref err);
                Label_Value_Z.Content = pos.ToString();
                nAxis = global.systemParameter.iAxisX;
                global.motion.GetPosition(nAxis, ref pos, ref err);
                Label_Value_X.Content = pos.ToString();
                nAxis = global.systemParameter.iAxisY1;
                global.motion.GetPosition(nAxis, ref pos, ref err);
                Label_Value_Y1.Content = pos.ToString();
                if (global.systemParameter.EnableFixUpDnCylinder)
                {
                    if (global.LPlat.IsUp() && pos > global.systemParameter.LeftCoverSafePos)
                    {
                        string tmp = $"{Lang.T("轴触发安全位置停止")}[{Lang.T("平台Y1轴")}]";
                        Common.Common.WriteMessage(false, thisFile, "Dptimer_Tick", 0, tmp);
                        global.motion.Stop(nAxis, ref MoErr, 2);
                    }
                }
                else if (global.systemParameter.CoverPlate)
                {
                    if (global.LPlat.IsOpen() && pos > global.systemParameter.LeftCoverSafePos)
                    {
                        string tmp = $"{Lang.T("轴触发安全位置停止")}[{Lang.T("平台Y1轴")}]";
                        Common.Common.WriteMessage(false, thisFile, "Dptimer_Tick", 0, tmp);
                        global.motion.Stop(nAxis, ref MoErr, 2);
                    }
                }
                nAxis = global.systemParameter.iAxisY2;
                if (nAxis != -1)
                {
                    global.motion.GetPosition(nAxis, ref pos, ref err);
                    Label_Value_Y2.Content = pos.ToString();
                    if (global.systemParameter.EnableFixUpDnCylinder)
                    {
                        if (global.RPlat.IsUp() && pos > global.systemParameter.RightCoverSafePos)
                        {
                            global.motion.Stop(nAxis, ref MoErr, 2);
                            string tmp = $"{Lang.T("轴触发安全位置停止")}[{Lang.T("平台Y2轴")}]";
                            Common.Common.WriteMessage(false, thisFile, "Dptimer_Tick", 0, tmp);
                        }
                    }
                    else if (global.systemParameter.CoverPlate)
                    {
                        if (global.RPlat.IsOpen() && pos > global.systemParameter.RightCoverSafePos)
                        {
                            global.motion.Stop(nAxis, ref MoErr, 2);
                            string tmp = $"{Lang.T("轴触发安全位置停止")}[{Lang.T("平台Y2轴")}]";
                            Common.Common.WriteMessage(false, thisFile, "Dptimer_Tick", 0, tmp);
                        }
                    }
                }

                nAxis = global.systemParameter.iAxisR;
                if (nAxis != -1)
                {
                    global.motion.GetPosition(nAxis, ref pos, ref err);
                    Label_Value_R.Content = pos.ToString();
                }
                nAxis = global.systemParameter.iAxisMR;
                if (nAxis != -1)
                {
                    global.motion.GetPosition(nAxis, ref pos, ref err);
                    Label_Value_MR.Content = pos.ToString();
                }
                nAxis = global.systemParameter.iAxisX2;
                if (nAxis != -1)
                {
                    global.motion.GetPosition(nAxis, ref pos, ref err);
                    Label_Value_X2.Content = pos.ToString();
                }
                nAxis = global.systemParameter.iAxisZ2;
                if (nAxis != -1)
                {
                    global.motion.GetPosition(nAxis, ref pos, ref err);
                    Label_Value_Z2.Content = pos.ToString();
                }
                nAxis = global.systemParameter.iAxisMX;
                if (nAxis != -1)
                {
                    global.motion.GetPosition(nAxis, ref pos, ref err);
                    Label_Value_MX.Content = pos.ToString();
                }
                nAxis = global.systemParameter.iAxisMY;
                if (nAxis != -1)
                {
                    global.motion.GetPosition(nAxis, ref pos, ref err);
                    Label_Value_MY.Content = pos.ToString();
                }
                nAxis = global.systemParameter.iAxisMX2;
                if (nAxis != -1)
                {
                    global.motion.GetPosition(nAxis, ref pos, ref err);
                    Label_Value_MX2.Content = pos.ToString();
                }
                nAxis = global.systemParameter.iAxisMZ;
                if (nAxis != -1)
                {
                    global.motion.GetPosition(nAxis, ref pos, ref err);
                    Label_Value_MZ.Content = pos.ToString();
                }
                nAxis = global.systemParameter.iAxisMZ2;
                if (nAxis != -1)
                {
                    global.motion.GetPosition(nAxis, ref pos, ref err);
                    Label_Value_MZ2.Content = pos.ToString();
                }

                nAxis = global.systemParameter.iAxisIY;
                if (nAxis != -1)
                {
                    global.motion.GetPosition(nAxis, ref pos, ref err);
                    Label_Value_IY.Content = (pos + global.systemParameter.HomeOffset_IY).ToString();
                }
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    if (global.IsStart)
                    {
                        //if (global.LCut.AvoidanceWait && global.RCut.AvoidanceWait ) //右边处于避让位
                        //{
                        //    global.LCut.AvoidanceWait = false;
                        //}
                        //else
                        //{
                        //    global.LCut.AvoidanceWait = false;
                        //}

                        //if (global.LCut.AvoidanceNotice && !global.RCut.AvoidanceNotice) //左边处于避让位
                        //{
                        //    global.RCut.AvoidanceWait = true;
                        //}
                        //else
                        //{
                        //    global.RCut.AvoidanceWait = false;
                        //}
                    }
                }

                //3.监控进出料信号

                if (global.Machine.currMachineState != MachineState.OPERATE)
                {
                    if (global.IsOnLine)
                    {
                        //入料通知  -- 上游要料信号
                        ContentControlDisplay(cc_UpstreamRequestSignal, global.systemIO.Output.FeedAllowance.index, false);
                        //入料通知  -- 下游要料信号
                        ContentControlDisplay(cc_DownstreamRequestSignal, global.systemIO.Output.RefluxAllowance.index, false);
                        //移载推入通知1
                        ContentControlDisplay(cc_DownstreamPushNotification1Display, global.systemIO.Output.PushIn1.index, false);
                        //移载推入通知2
                        ContentControlDisplay(cc_DownstreamPushNotification2Display, global.systemIO.Output.PushIn2.index, false);
                        //移载出料通知1
                        ContentControlDisplay(cc_DownstreamOutNotification1Display, global.systemIO.Output.PushOut1.index, false);
                        ContentControlDisplay(cc_DownstreamOutNotification2Display, global.systemIO.Output.PushOut2.index, false);
                        //出料允许
                        ContentControlDisplay(cc_AllowOutDownstream1, global.systemIO.Input.PushAllow.index, true);
                        ContentControlDisplay(cc_AllowOutDownstream2, global.systemIO.Input.RefluxPushAllow.index, true);
                    }
                    if (global.IsOnLine)
                    {
                        try
                        {
                            //入料轨道状态
                            Enum ee = EnumTool.GetEnumByValue(typeof(FeedState), ((int)global.palletize.FeedTrackState).ToString());
                            FeedStatus.Content = EnumTool.GetEnumDescription(ee);
                            //出料轨道状态
                            ee = EnumTool.GetEnumByValue(typeof(DischargeState), ((int)global.palletize.DischargeTrackState).ToString());
                            OutputStatus.Content = EnumTool.GetEnumDescription(ee);
                            //回流轨道状态
                            ee = EnumTool.GetEnumByValue(typeof(RefluxState), ((int)global.palletize.RefluxTrackState).ToString());
                            RefluxState.Content = EnumTool.GetEnumDescription(ee);
                            //移栽状态
                            Enum ee1 = EnumTool.GetEnumByValue(typeof(PalletizeFeedState), ((int)global.palletize.FeedTaskState).ToString());
                            Enum ee2 = EnumTool.GetEnumByValue(typeof(PalletizeDischargeState), ((int)global.palletize.DischargeTaskState).ToString());
                            Enum ee3 = EnumTool.GetEnumByValue(typeof(Seprays.Palletize.PlatState), ((int)global.palletize.PlatformOne).ToString());
                            Enum ee4 = EnumTool.GetEnumByValue(typeof(Seprays.Palletize.PlatState), ((int)global.palletize.PlatformTwo).ToString());

                            PalletizeInputStatus.Content = EnumTool.GetEnumDescription(ee1);
                            PalletizeOutputStatus.Content = EnumTool.GetEnumDescription(ee2);
                            PalletizePlatformOneStatus.Content = EnumTool.GetEnumDescription(ee3);
                            PalletizePlatformTwoStatus.Content = EnumTool.GetEnumDescription(ee4);

                            //左平台切割状态
                            ee = EnumTool.GetEnumByValue(typeof(CutTaskState), ((int)global.LCut.CutState).ToString());
                            LPlatCutStatus.Content = EnumTool.GetEnumDescription(ee);
                            if (global.RCut != null)
                            {
                                //右平台切割状态
                                ee = EnumTool.GetEnumByValue(typeof(CutTaskState), ((int)global.RCut.CutState).ToString());
                                RPlatCutStatus.Content = EnumTool.GetEnumDescription(ee);
                            }
                        }
                        catch (Exception ex)
                        {
                            MyLog.ErrLog(" ERR:" + ex);
                        }
                    }
                }

                //固定时间上传机器状态
                if (global.uploadMachineStatusInterval > 0)
                {
                    if ((DateTime.Now - global.lastUploadMachineStatusTime).TotalSeconds > global.uploadMachineStatusInterval)
                    {
                        MesHelper.UploadEquipmentState();
                        global.lastUploadMachineStatusTime = DateTime.Now;
                    }
                }
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
            }
        }
        private void MonitorExt_Tick(object sender, ElapsedEventArgs e)
        {
            // 防重入：上次查询/UI 更新未完成则直接跳过本次 Tick
            if (Interlocked.CompareExchange(ref _monitorExtRunning, 1, 0) != 0)
           return;
            try
            {
                ////添加风速监控上吸尘
                if (global.systemParameter.bUseWind)
                {
                    //string val = "0";
                    //if (!global.UpWindTest.IsStart) val = global.UpWindTest.GetResult();

                    //Dispatcher.Invoke(() => {
                    //    Lb_UpValue.Content = global.UpWindTest.GetResult();
                    //});
                    // 小于设定规格处理，报警停机？
                    string val = global.UpWindTest.GetResult() ?? "0";
                   Dispatcher.BeginInvoke(new Action(() =>
                   {
                        Lb_UpValue.Content = val;
                        }));



                if (float.Parse(val) < global.systemParameter.WindSpecDn)
                    {
                        //need to do
                    }
                }
                ////添加风速监控下吸尘
                if (global.systemParameter.bUseWind2)
                {
                    //string val = "0";
                    //if (!global.DnWindTest.IsStart) val=global.DnWindTest.GetResult();
                    //Dispatcher.Invoke(() => {
                    //    Lb_DnValue.Content = global.DnWindTest.GetResult();
                    //});
                    string val = global.DnWindTest.GetResult() ?? "0";
                    Dispatcher.BeginInvoke(new Action(() =>
                   {
                        Lb_DnValue.Content = val;
                      }));


                // 小于设定规格处理，报警停机？
                if (float.Parse(val) < global.systemParameter.WindSpecDn2)
                    {
                        //need to do
                    }

                }

                // 监控主轴
                if (global.systemParameter.bUseChiefTest)
                    {
                        int valS = -1; int valT = -1; int valW = -1; float valI = -1; float valV = -1;
                        if (global.SpindleMonitor.IsOpen)
                        {
                            global.SpindleMonitor.QuerySpeed(ref valS);
                           
                            global.SpindleMonitor.QueryCurrentT(ref valT);
                            //
                            global.SpindleMonitor.QueryCurrentW(ref valW);
                            //Lb_MoMainAxis_PowerVa.Content = val.ToString();
                            global.SpindleMonitor.QueryCurrentI(ref valI);
                            //Lb_MoMainAxis_CurrVa.Content = val2.ToString();
                            global.SpindleMonitor.QueryCurrentV(ref valV);
                        //Lb_MoMainAxis_ValtVa.Content = val2.ToString();
                        Dispatcher.BeginInvoke(new Action(() =>
                        { 
                              Lb_MoMainAxis_CurrVa.Content = valI.ToString();
                                Lb_MoMainAxis_ValtVa.Content = valV.ToString();
                                Lb_MoMainAxis_SpeedVa.Content = valS.ToString();
                                Lb_MoMainAxis_TempVa.Content = valT.ToString();
                                Lb_MoMainAxis_PowerVa.Content = valW.ToString();

                            }));
                        }
                    }

                // 监控主轴2
                if (global.systemParameter.bUseChiefTest2)
                {
                    int valS = -1; int valT = -1; int valW = -1; float valI = -1; float valV = -1;
                    if (global.SpindleMonitor2.IsOpen)
                    {
                        global.SpindleMonitor2.QuerySpeed(ref valS);

                        global.SpindleMonitor2.QueryCurrentT(ref valT);
                        //
                        global.SpindleMonitor2.QueryCurrentW(ref valW);
                        //Lb_MoMainAxis_PowerVa.Content = val.ToString();
                        global.SpindleMonitor2.QueryCurrentI(ref valI);
                        //Lb_MoMainAxis_CurrVa.Content = val2.ToString();
                        global.SpindleMonitor2.QueryCurrentV(ref valV);
                        //Lb_MoMainAxis_ValtVa.Content = val2.ToString();
                        Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Lb_MoMainAxis_CurrVa2.Content = valI.ToString();
                            Lb_MoMainAxis_ValtVa2.Content = valV.ToString();
                            Lb_MoMainAxis_SpeedVa2.Content = valS.ToString();
                            Lb_MoMainAxis_TempVa2.Content = valT.ToString();
                            Lb_MoMainAxis_PowerVa2.Content = valW.ToString();
                        }));
                    }
                    }
                }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
            }
        }

        private void Btn_Function9_Click(object sender, RoutedEventArgs e)
        {
            Common.Common.CloseAllPopups();
            int err = 0;
            Common.Common.LightingControlAndBuzzer(true, false, false, 1, ref err);
            MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("设备即将复归，请确认是否已清料。"), MessageButton.YesNo, MessageLevel.Warn);
            if (r.Type == ResultType.No) return;
            global.StopHome = false;
            //检查安全门及急停按钮信号
            bool open = false;
            int sigType = 0;
            //安全门
            global.Machine.GetSafeDoorState(ref open, ref sigType, ref err);
            if (open && !global.systemParameter.DoorTestCloseSystem && !global.systemParameter.DoorTestClose)
            {
                Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref MoErr);
                MessageResult SafeDoor = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("安全门被打开，请先关闭安全门再进行复位操作。"), MessageButton.Yes, MessageLevel.Warn);
                Common.Common.LightingControlAndBuzzer(true, false, false, 0, ref MoErr);
                return;
            }
            //急停按钮
            global.Machine.GetDeviceEmerg(ref open, ref sigType, ref err);
            if (open)
            {
                Common.Common.LightingControlAndBuzzer(false, false, true, 2, ref MoErr);
                MessageResult SafeDoor = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("急停按钮被按下，请先解除急停！"), MessageButton.Yes, MessageLevel.Warn);
                Common.Common.LightingControlAndBuzzer(true, false, false, 0, ref MoErr);
                return;
            }

            bool value1 = false, value2 = false;
            //安全光栅
            global.Machine.GetSafeGratingState(ref value1, ref value2, ref sigType, ref err);
            if ((value1 || value2) && !global.systemParameter.LightTestCloseSystem && !global.systemParameter.LightTestClose)
            {
                Common.Common.LightingControlAndBuzzer(false, false, true, 2, ref MoErr);
                MessageResult SafeDoor = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("安全光栅被触发，请先解除安全光栅！"), MessageButton.Yes, MessageLevel.Warn);
                Common.Common.LightingControlAndBuzzer(true, false, false, 0, ref MoErr);
                return;
            }
            HomeRun = true;
            Btn_Function9.Focusable = false;
            PlatformIndex = 0;
            LeftPlatformIndex = 0;
            RightPlatformIndex = 0;
            //关闭光源
            Common.Common.CloseAllLed();
            Common.Common.EnvironmentLights(Common.Common.CARR_NAME, false);
            Common.Common.WriteMessage(true, thisFile, "Btn_Function9_Click", (int)SystemErr.Err_None, Lang.T("-->系统:-->程序复归"));

            homeServer.CreateTask(Lang.T("系统回零"), NewHomeThreadFun);
            homeServer.StartTask();
            //homeServer.CreateAndRunThread(System.Windows.Application.Current.Resources["SYSTEM_HOMING"] as string,new ParameterizedThreadStart(NewHomeThreadFun));


        }
        /// <summary>
        /// 终止复位动作
        /// </summary>
        public void StopWork()
        {
            //_cts.Cancel();
            homeServer.StopTask();
            global.IsHome = false;
            global.StopHome = true;
            global.motion.ForceStop = true;
            int err = 0;
            if (global.palletize != null)
            {
                global.palletize.SwitchEmergency(true, ref err);
            }
            global.Machine.SetMachineState(MachineState.HOMEFAIL);
        }
        private void NewHomeThreadFun()
        {
            int err = 0;
            string msg = "";
            global.IsHome = true;
            global.IsStart = false;
            global.IsPause = false;
            global.IsEmerg = false;
            RESET = false;
            bool ret = true;
            global.Machine.SetMachineState(MachineState.HOME);
            this.Dispatcher.Invoke(new Action(() =>
            {
                WaitingBox.Show(this, () =>
                {
                    try
                    {
                        homeServer.TokenSource.Token.Register(Thread.CurrentThread.Interrupt);
                        global.motion.ForceStop = false;
                        //关闭蜂鸣器报警
                        Common.Common.LightingControlAndBuzzer(true, false, false, 0, ref err);
                        Common.Common.DustCollector(true, false, false);
                        if (global.IsDoubleSpindles)
                        {
                            Common.Common.DustCollector(false, false, false);
                        }
                        //取消强制集尘
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Cb_ForcePrecipitron.IsChecked = false;
                        }));
                        global.systemParameter.ForcePrecipitron= false;


                        //复位机械手信号
                        Common.Common.ExtramanMaterial(1, false, ref err);
                        Common.Common.ExtramanMaterial(2, false, ref err);
                        Common.Common.SwitchExtramanAlarm(false, ref err);

                        global.LCut.SetChiefAxisclamp(false, ref err);
                        if (global.RCut != null && global.IsDoubleSpindles)
                        {
                            global.RCut.SetChiefAxisclamp(false, ref err);
                        }
                        #region 解除各模块报警状态

                        if (global.IsOnLine)
                        {
                            ret = global.palletize.SwitchEmergency(false, ref err);
                            if (!ret)
                            {
                                msg = Lang.T("通知PLC解除急停异常，异常信息:");
                                goto ERR;
                            }

                        }
                        global.LPlat.SwitchEmergency(false, ref err);
                        if (global.RPlat != null)
                        {
                            global.RPlat.SwitchEmergency(false, ref err);
                        }
                        if (global.LCut != null)
                        {
                            global.LCut.SwitchEmergency(false, ref err);
                        }
                        if (global.RCut != null)
                        {
                            global.RCut.SwitchEmergency(false, ref err);
                        }

                        if (global.IsOnLine)
                        {
                            ret = global.palletize.SwitchPause(false, ref err);
                            if (!ret)
                            {
                                msg = Lang.T("通知PLC解除暂停异常，异常信息:");
                                goto ERR;
                            }

                            ret = global.palletize.ClearAlarm(ref err);
                            if (!ret)
                            {
                                msg = Lang.T("通知PLC清除报警异常，异常信息:");
                                goto ERR;
                            }

                        }
                        global.LPlat.SwitchPause(false, ref err);
                        if (global.RPlat != null)
                        {
                            global.RPlat.SwitchPause(false, ref err);
                        }
                        if (global.LCut != null)
                        {
                            global.LCut.SwitchPause(false, ref err);
                        }
                        if (global.RCut != null)
                        {
                            global.RCut.SwitchPause(false, ref err);
                        }
                        Thread.Sleep(100);
                        global.motion.StopAll(ref err, 2);
                        global.motion.MoveResumeAll(ref err);

                        #endregion
                        #region 主轴管理
                        if (global.LeftSpindle != null)
                        {
                            global.LeftSpindle.ResetSpindle(ref err);
                        }
                        if (global.RightSpindle != null && global.IsDoubleSpindles)
                        {
                            global.RightSpindle.ResetSpindle(ref err);
                        }
                        if (global.LeftSawSpindle != null)
                        {
                            global.LeftSawSpindle.ResetSpindle(ref err);
                        }
                        if (global.RightSawSpindle != null && global.IsDoubleSpindles)
                        {
                            global.RightSawSpindle.ResetSpindle(ref err);
                        }

                        if (global.LeftSpindle != null)
                        {
                            global.LeftSpindle.CloseSpindle(ref err);
                        }
                        if (global.RightSpindle != null && global.IsDoubleSpindles)
                        {
                            global.RightSpindle.CloseSpindle(ref err);
                        }
                        if (global.LeftSawSpindle != null)
                        {
                            global.LeftSawSpindle.CloseSpindle(ref err);
                        }
                        if (global.RightSawSpindle != null && global.IsDoubleSpindles)
                        {
                            global.RightSawSpindle.CloseSpindle(ref err);
                        }
                        #endregion
                        #region 回零前检查,回零操作
                        ret = global.LCut.HomeCheck(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (global.IsDoubleSpindles)
                        {
                            ret = global.RCut.HomeCheck(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        if (global.IsOnLine)
                        {
                            ret = global.palletize.HomeCheck(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        ret = global.LCut.HomeCheckWait(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (global.IsDoubleSpindles)
                        {
                            ret = global.RCut.HomeCheckWait(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        if (global.IsOnLine)
                        {
                            ret = global.palletize.HomeCheckWait(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }

                        ret = global.LPlat.HomeCheck(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (global.RPlat != null && !global.systemParameter.SinglePlatMode)
                        {
                            ret = global.RPlat.HomeCheck(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        ret = global.LPlat.HomeCheckWait(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (global.RPlat != null && !global.systemParameter.SinglePlatMode)
                        {
                            ret = global.RPlat.HomeCheckWait(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }


                        ret = global.LCut.ModuleHome(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (global.IsDoubleSpindles)
                        {
                            ret = global.RCut.ModuleHome(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        if (global.IsOnLine)
                        {
                            ret = global.palletize.ModuleHome(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        ret = global.LPlat.ModuleHome(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (global.RPlat != null && !global.systemParameter.SinglePlatMode)
                        {
                            ret = global.RPlat.ModuleHome(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }


                        ret = global.LCut.ModuleHomeWait(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (global.IsDoubleSpindles)
                        {
                            ret = global.RCut.ModuleHomeWait(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        if (global.IsOnLine)
                        {
                            ret = global.palletize.ModuleHomeWait(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }

                        ret = global.LPlat.ModuleHomeWait(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (global.RPlat != null && !global.systemParameter.SinglePlatMode)
                        {
                            ret = global.RPlat.ModuleHomeWait(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }

                        #endregion


                        #region 待机位操作

                        ret = global.LCut.ModuleSafe(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (global.IsDoubleSpindles)
                        {
                            ret = global.RCut.ModuleSafe(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        if (global.IsOnLine)
                        {
                            ret = global.palletize.ModuleSafe(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }

                        ret = global.LPlat.ModuleSafe(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (global.RPlat != null && !global.systemParameter.SinglePlatMode)
                        {
                            ret = global.RPlat.ModuleSafe(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }

                        ret = global.LCut.ModuleSafeWait(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (global.IsDoubleSpindles)
                        {
                            ret = global.RCut.ModuleSafeWait(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        if (global.IsOnLine)
                        {
                            ret = global.palletize.ModuleSafeWait(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }


                        ret = global.LPlat.ModuleSafeWait(ref err);
                        if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (global.RPlat != null && !global.systemParameter.SinglePlatMode)
                        {
                            ret = global.RPlat.ModuleSafeWait(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        #endregion

                        //解除急停状态
                        global.IsEmerg = false;
                        RESET = true;
                        global.IsHome = false;
                        global.SysArmStop = false;
                        return;
                    ERR:

                        RESET = false;
                        global.IsHome = false;
                        msg += Common.Common.GetErrDescription(err) + "\r\n" + Lang.T("请重新复位");
                        Common.Common.LightingControlAndBuzzer(false, true, false, 1, ref err);
                        global.Machine.SetMachineState(MachineState.HOMEFAIL);
                    }
                    catch (ThreadInterruptedException ex)
                    {
                        MyLog.ErrLog(" ERR:" + ex);
                        global.motion.StopAll(ref err, 2);
                        RESET = false;
                        global.StopHome = true;
                        global.IsHome = false;
                        global.Machine.SetMachineState(MachineState.HOMEFAIL);
                    }

                }, Lang.T("设备复归中，等待..."));
            }));
            if (RESET)
            {
                global.Machine.SetMachineState(MachineState.STANDBY);
                global.IsBtnStart = false;
            }
            else
            {
                if (!string.IsNullOrEmpty(msg) && !global.StopHome && !global.IsEmerg)
                {
                    Common.Common.WriteMessage(false, thisFile, "Btn_Function9_Click", (int)SystemErr.Err_System_Home_FAIL, msg);
                    Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Warn);
                }
                global.Machine.SetMachineState(MachineState.HOMEFAIL);
            }
            global.IsHome = false;
            global.SysArmStop = false;
            Common.Common.CloseAllPopups();
            //关闭安全门锁
            Common.Common.SwitchSafeDoorLock(false, ref err);
            //只有带铣刀的才有主轴维护功能
            if (global.systemParameter.spindlesType == SpindlesType.Cutter || global.systemParameter.spindlesType == SpindlesType.DoubleCutter || global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                int maintLevel = ChkChielfMainten();
                try
                {
                    if (maintLevel > 0)
                    {
                        if (Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("是否进行自动主轴维护?"), MessageButton.YesNo, MessageLevel.Warn).Type == ResultType.Yes)
                        {
                            this.Dispatcher.Invoke(() =>
                              {

                                  MainAxis mainAxis = new MainAxis();
                                  mainAxis.Owner = this;
                                  mainAxis.style = (maintLevel == 1) ? 0 : 1;
                                  mainAxis.ShowDialog();
                              });
                            StepItem.WriteRunDate();
                        }

                    }
                    else
                    {
                        StepItem.WriteRunDate();

                    }
                }
                catch (Exception ex)
                {
                    MyLog.ErrLog(" [ChkChielfMainten] 检查主轴停机保养日期异常：" + ex.ToString());
                }
            }

            }
        //返回0：正常 1：21天 2：90天
        public  int ChkChielfMainten()
        {

            DateTime dt = StepItem.GetRunDate();
            //int days = (dt.Date - DateTime.Now.Date).Days;
            //if (days >= 21) return 1;
            //else if (days >= 90) return 2;
            //else return 0;
            int days = (DateTime.Now.Date - dt.Date).Days;
             if (days >= 90) return 2;
             else if (days >= 21) return 1;
            else return 0;


        }

        private void Btn_Function3_Click(object sender, RoutedEventArgs e)
        {
            Common.Common.CloseAllPopups();
            ShowCarmer();

            InfoTable.Visibility = Visibility.Hidden;
            InfopageContainer.Visibility = Visibility.Visible;

            ParaPositionPage ppp = new ParaPositionPage();
            InfopageContainer.Content = ppp;
            ppp.RefreshDataGridFun += RefreshDataGridFun;
            Common.Common.CloseAllPopups();
        }



        private void Btn_Function4_Click(object sender, RoutedEventArgs e)
        {
            Common.Common.CloseAllPopups();
            ListBoxItem listBoxItem = new ListBoxItem();
            listBoxItem.FontSize = this.ListBox_Message.FontSize;
            listBoxItem.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(65, 140, 240));
            listBoxItem.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("-->程序编辑");
            ListBox_Message.Items.Add(listBoxItem);
            ListBox_Message.ScrollIntoView(ListBox_Message.Items[ListBox_Message.Items.Count - 1]);

            ShowCarmer();

            InfoTable.Visibility = Visibility.Hidden;
            InfopageContainer.Visibility = Visibility.Visible;

            Prog = new ProgramPage();
            InfopageContainer.Content = Prog;
            Prog.AddPathDataFun += new ProgramPage.AddPathDataHandler(AddPathDataFun);
            Prog.RefreshDataGridFun += new ProgramPage.RefreshDataGridHandler(RefreshDataGridFun);
            Common.Common.CloseAllPopups();
        }

        public void ShowProgramWindow()
        {
            Btn_Function4_Click(null, null);
        }

        private void Btn_Function6_Click(object sender, RoutedEventArgs e)
        {
            Common.Common.CloseAllPopups();
            ShowCarmer();

            InfoTable.Visibility = Visibility.Hidden;
            InfopageContainer.Visibility = Visibility.Visible;
            InfopageContainer.Source = new Uri("pages/WorkingHeightPage.xaml", UriKind.RelativeOrAbsolute);
            Common.Common.CloseAllPopups();
        }

        public void AddPathDataFun(PointF pointF, int PathType, int PathTypeStep, string pattern, int angle, int cutter)
        {

            if (global.CurrPlat.PlatName == 1)
            {
                switch (PathType)
                {
                    case 1:
                        if (PathTypeStep == 1)
                        {

                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("线"), pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), PathType, angle, cutter, "", false, false);

                        }
                        else
                        {
                            global.leftParameter.dt.Rows[global.leftParameter.dt.Rows.Count - 1][7] = pointF.X.ToString("f3");
                            global.leftParameter.dt.Rows[global.leftParameter.dt.Rows.Count - 1][8] = pointF.Y.ToString("f3");
                        }
                        break;
                    case 100:
                        if (PathTypeStep == 1)
                        {
                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("检测"), pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", "", "", PathType, "0", "100", Guid.NewGuid().ToString(), false, false);

                        }
                        break;
                    case 2:
                        if (PathTypeStep == 1)
                        {

                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("点"), pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), PathType, angle, cutter, "", false, false);

                        }
                        break;
                    case 3:
                        if (PathTypeStep == 1)
                        {
                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型1"), pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), 31, angle, cutter, "", false, false);
                        }
                        else if (PathTypeStep == 2)
                        {
                            global.leftParameter.dt.Rows[global.leftParameter.dt.Rows.Count - 1][7] = pointF.X.ToString("f3");
                            global.leftParameter.dt.Rows[global.leftParameter.dt.Rows.Count - 1][8] = pointF.Y.ToString("f3");
                        }
                        else if (PathTypeStep == 3)
                        {
                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型2"), pattern, global.leftParameter.dt.Rows[global.leftParameter.dt.Rows.Count - 1][7], global.leftParameter.dt.Rows[global.leftParameter.dt.Rows.Count - 1][8], "", "", pointF.X.ToString("f3"), pointF.Y.ToString("f3"), global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), 32, angle, cutter, "", false, false);
                        }
                        break;
                    case 4:
                        if (PathTypeStep == 1)
                        {
                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("弧"), pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), PathType, angle, cutter);
                        }
                        else if (PathTypeStep == 2)
                        {
                            global.leftParameter.dt.Rows[global.leftParameter.dt.Rows.Count - 1][5] = pointF.X.ToString("f3");
                            global.leftParameter.dt.Rows[global.leftParameter.dt.Rows.Count - 1][6] = pointF.Y.ToString("f3");
                        }
                        else if (PathTypeStep == 3)
                        {
                            global.leftParameter.dt.Rows[global.leftParameter.dt.Rows.Count - 1][7] = pointF.X.ToString("f3");
                            global.leftParameter.dt.Rows[global.leftParameter.dt.Rows.Count - 1][8] = pointF.Y.ToString("f3");
                        }
                        break;
                    case 5:
                        if (PathTypeStep == 1)
                        {
                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("圆"), pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), PathType, angle, cutter, "", false, false);
                        }
                        else if (PathTypeStep == 2)
                        {
                            global.leftParameter.dt.Rows[global.leftParameter.dt.Rows.Count - 1][5] = pointF.X.ToString("f3");
                            global.leftParameter.dt.Rows[global.leftParameter.dt.Rows.Count - 1][6] = pointF.Y.ToString("f3");
                        }
                        else if (PathTypeStep == 3)
                        {
                            global.leftParameter.dt.Rows[global.leftParameter.dt.Rows.Count - 1][7] = pointF.X.ToString("f3");
                            global.leftParameter.dt.Rows[global.leftParameter.dt.Rows.Count - 1][8] = pointF.Y.ToString("f3");
                        }
                        break;
                    case 6:
                        if (PathTypeStep == 1)
                        {
                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型1"), pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), 61, angle, cutter, "", false, false);
                        }
                        else if (PathTypeStep == 2)
                        {
                            global.leftParameter.dt.Rows[global.leftParameter.dt.Rows.Count - 1][7] = pointF.X.ToString("f3");
                            global.leftParameter.dt.Rows[global.leftParameter.dt.Rows.Count - 1][8] = pointF.Y.ToString("f3");
                        }
                        else if (PathTypeStep == 3)
                        {
                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型2"), pattern, global.leftParameter.dt.Rows[global.leftParameter.dt.Rows.Count - 1][7], global.leftParameter.dt.Rows[global.leftParameter.dt.Rows.Count - 1][8], "", "", pointF.X.ToString("f3"), pointF.Y.ToString("f3"), global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), 62, angle, cutter, "", false, false);
                        }
                        else if (PathTypeStep == 4)
                        {
                            global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型3"), pattern, global.leftParameter.dt.Rows[global.leftParameter.dt.Rows.Count - 1][7], global.leftParameter.dt.Rows[global.leftParameter.dt.Rows.Count - 1][8], "", "", pointF.X.ToString("f3"), pointF.Y.ToString("f3"), global.systemParameter.LeftCutSpeed.ToString(), global.systemParameter.LeftUpCutter.ToString(), 63, angle, cutter, "", false, false);
                        }
                        break;
                }
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    this.LeftDataGrid.ItemsSource = global.leftParameter.dt.DefaultView;
                    this.LeftDataGrid.UpdateLayout();
                    this.LeftDataGrid.ScrollIntoView(this.LeftDataGrid.Items[global.leftParameter.dt.Rows.Count - 1]);
                  
                }));
                RefreshDataGridPos(global.CurrPlat.PlatName, global.leftParameter.dt.Rows.Count - 1, 1);
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                switch (PathType)
                {
                    case 1:
                        if (PathTypeStep == 1)
                        {
                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("线"), pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", global.systemParameter.RightCutSpeed.ToString(), global.systemParameter.RightUpCutter.ToString(), PathType, angle, cutter, "", false, false);

                        }
                        else
                        {
                            global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][7] = pointF.X.ToString("f3");
                            global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][8] = pointF.Y.ToString("f3");
                        }
                        break;
                    case 100:
                        if (PathTypeStep == 1)
                        {

                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("检测"), pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", "", "", PathType, "0", "100", Guid.NewGuid().ToString(), false, false);
                        }
                        break;
                    case 2:
                        if (PathTypeStep == 1)
                        {
                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("点"), pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", global.systemParameter.RightCutSpeed.ToString(), global.systemParameter.RightUpCutter.ToString(), PathType, angle, cutter, "", false, false);

                        }
                        break;
                    case 3:
                        if (PathTypeStep == 1)
                        {
                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型1"), pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", global.systemParameter.RightCutSpeed.ToString(), global.systemParameter.RightUpCutter.ToString(), 31, angle, cutter, "", false, false);
                        }
                        else if (PathTypeStep == 2)
                        {
                            global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][7] = pointF.X.ToString("f3");
                            global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][8] = pointF.Y.ToString("f3");
                        }
                        else if (PathTypeStep == 3)
                        {
                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("L型2"), pattern, global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][7], global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][8], "", "", pointF.X.ToString("f3"), pointF.Y.ToString("f3"), global.systemParameter.RightCutSpeed.ToString(), global.systemParameter.RightUpCutter.ToString(), 32, angle, cutter, "", false, false);
                        }
                        break;
                    case 4:
                        if (PathTypeStep == 1)
                        {
                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("弧"), pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", global.systemParameter.RightCutSpeed.ToString(), global.systemParameter.RightUpCutter.ToString(), PathType, angle, cutter, "", false, false);
                        }
                        else if (PathTypeStep == 2)
                        {
                            global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][5] = pointF.X.ToString("f3");
                            global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][6] = pointF.Y.ToString("f3");
                        }
                        else if (PathTypeStep == 3)
                        {
                            global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][7] = pointF.X.ToString("f3");
                            global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][8] = pointF.Y.ToString("f3");
                        }
                        break;
                    case 5:
                        if (PathTypeStep == 1)
                        {
                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("圆"), pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", global.systemParameter.RightCutSpeed.ToString(), global.systemParameter.RightUpCutter.ToString(), PathType, angle, cutter, "", false, false);
                        }
                        else if (PathTypeStep == 2)
                        {
                            global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][5] = pointF.X.ToString("f3");
                            global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][6] = pointF.Y.ToString("f3");
                        }
                        else if (PathTypeStep == 3)
                        {
                            global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][7] = pointF.X.ToString("f3");
                            global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][8] = pointF.Y.ToString("f3");
                        }
                        break;
                    case 6:
                        if (PathTypeStep == 1)
                        {
                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型1"), pattern, pointF.X.ToString("f3"), pointF.Y.ToString("f3"), "", "", "", "", global.systemParameter.RightCutSpeed.ToString(), global.systemParameter.RightUpCutter.ToString(), 61, angle, cutter, "", false, false);
                        }
                        else if (PathTypeStep == 2)
                        {
                            global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][7] = pointF.X.ToString("f3");
                            global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][8] = pointF.Y.ToString("f3");
                        }
                        else if (PathTypeStep == 3)
                        {
                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型2"), pattern, global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][7], global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][8], "", "", pointF.X.ToString("f3"), pointF.Y.ToString("f3"), global.systemParameter.RightCutSpeed.ToString(), global.systemParameter.RightUpCutter.ToString(), 62, angle, cutter, "", false, false);
                        }
                        else if (PathTypeStep == 4)
                        {
                            global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), Lang.T("⨆型3"), pattern, global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][7], global.rightParameter.dt.Rows[global.rightParameter.dt.Rows.Count - 1][8], "", "", pointF.X.ToString("f3"), pointF.Y.ToString("f3"), global.systemParameter.RightCutSpeed.ToString(), global.systemParameter.RightUpCutter.ToString(), 63, angle, cutter, "", false, false);
                        }
                        break;
                }
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    this.RightDataGrid.ItemsSource = global.rightParameter.dt.DefaultView;
                    this.RightDataGrid.UpdateLayout();
                    this.RightDataGrid.ScrollIntoView(this.RightDataGrid.Items[global.rightParameter.dt.Rows.Count - 1]);
                   
                }));
                RefreshDataGridPos(global.CurrPlat.PlatName, global.rightParameter.dt.Rows.Count - 1, 1);
            }

        }

        public void RefreshDataGridFun() //liyl
        {
            try
            {
                //if (global.CurrPlat.PlatName == 1)
                //{
                    this.Dispatcher.Invoke(new Action(() =>
                {
                    LeftDataGrid.CancelEdit();
                    LeftDataGrid.ItemsSource = global.leftParameter.dt.DefaultView;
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
                        RightDataGrid.CancelEdit();
                        RightDataGrid.ItemsSource = global.rightParameter.dt.DefaultView;
                        //RightDataGrid.UpdateLayout();
                        //RightDataGrid.Items.Refresh();
                    }));
                }
                //}
            }
            catch { }
        }
        private void RefreshDataGridFun1() //liyl
        {
            //if (PlatformIndex == 1)
            {
                this.LeftDataGrid.ItemsSource = global.leftParameter.dt.DefaultView;
                this.LeftDataGrid.UpdateLayout();
            }
            //else if (PlatformIndex == 2)
            {
                this.RightDataGrid.ItemsSource = global.rightParameter.dt.DefaultView;
                this.RightDataGrid.UpdateLayout();
            }
        }

        private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
           

            }

        private void Window_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            //if (programWindow != null)
            //{
            //    LeftDataGrid.Focusable = false;
            //    RightDataGrid.Focusable = false;
            //}
        }

        private async void RightDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)//liyl
        {
            try
            {
                //if (global.isKeyPressing)
                //{
                //    return;
                //}
                cameraPage.ShowEdgeLine(new PointF(0, 0), new PointF(0, 0), false);
                cameraPage.ShowMarkDoubleLine(null, null, false);

                PointF curPointF = new PointF();
                PointF pointF = new PointF();
                if (!ProgramPage.INITCOMPLETE && !SimulatedPage.INITCOMPLETE) return;
                int err = 0;
                bool ret = true;
                System.Windows.Point aP = e.GetPosition(this.RightDataGrid);
                IInputElement obj = this.RightDataGrid.InputHitTest(aP);
                DependencyObject target = obj as DependencyObject;
                if (target != null && (target is TextBlock || target is Border) && aP.Y > this.RightDataGrid.ColumnHeaderHeight)
                {
                    System.Windows.Controls.DataGrid dg = sender as System.Windows.Controls.DataGrid;
                    var cell = dg.CurrentCell;//CurrentCell;
                    if (cell.Item != null && cell.Column != null)
                    {
                        int rowIndex = dg.Items.IndexOf(cell.Item);
                        int columnIndex = cell.Column.DisplayIndex;
                        if (global.currentPage == CurrentPage.ProgramPage)
                        {
                            ProgramPage.PathIndex = rowIndex;

                        }
                        if (!string.IsNullOrEmpty(global.rightParameter.dt.Rows[rowIndex][13].ToString()))
                        {
                            CutterType cutterModel = (CutterType)Convert.ToInt32(global.rightParameter.dt.Rows[rowIndex][13].ToString());
                            if (cutterModel == CutterType.Saw)
                            {
                                int angle = Convert.ToInt32(global.rightParameter.dt.Rows[rowIndex][12].ToString());
                                if (angle == 0)
                                {
                                    MainWindow.cameraPage.SetCursor(true, false);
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
                                            if (global.currentPage == CurrentPage.ProgramPage)
                                            {
                                                Prog.Cb_AngleSelect.SelectedIndex = 0;
                                            }
                                        }));
                                    }
                                }
                                else
                                {
                                    MainWindow.cameraPage.SetCursor(true, true);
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
                                            if (global.currentPage == CurrentPage.ProgramPage)
                                            {
                                                Prog.Cb_AngleSelect.SelectedIndex = 1;
                                            }
                                        }));
                                    }

                                }
                            }
                            else
                            {
                                MainWindow.cameraPage.SetCursor(false, false);
                            }
                        }
                        if (RESET)
                        {
                            int MI = 0;
                            for (int i = rowIndex; i >= 0; i--)
                            {
                                if (Convert.ToInt32(global.rightParameter.dt.Rows[i][11]) == 7)
                                {
                                    MI = Convert.ToInt32(global.rightParameter.dt.Rows[i][2]) - 1;
                                    break;
                                }
                            }
                            if (ProgramPage.INITCOMPLETE)
                            {
                                MI = ProgramPage.MSINDEX;
                            }
                            if (SimulatedPage.INITCOMPLETE)
                            {
                                MI = SimulatedPage.MSINDEX;
                            }
                            if (SimulatedPage.Update)
                            {
                                switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndex][11]))
                                {
                                    case 1:
                                    case 31:
                                    case 61:
                                        if (columnIndex == 3 || columnIndex == 4)
                                        {
                                            SimulatedPage.PathIndex = rowIndex;
                                            SimulatedPage.USTEP = 2;
                                        }
                                        else if (columnIndex == 7 || columnIndex == 8)
                                        {
                                            SimulatedPage.PathIndex = rowIndex;
                                            SimulatedPage.USTEP = 5;
                                        }
                                        break;
                                    case 32:
                                    case 62:
                                        if (columnIndex == 3 || columnIndex == 4)
                                        {
                                            SimulatedPage.PathIndex = rowIndex - 1;
                                            SimulatedPage.USTEP = 5;
                                        }
                                        else if (columnIndex == 7 || columnIndex == 8)
                                        {
                                            SimulatedPage.PathIndex = rowIndex;
                                            SimulatedPage.USTEP = 8;
                                        }
                                        break;
                                    case 63:
                                        if (columnIndex == 3 || columnIndex == 4)
                                        {
                                            SimulatedPage.PathIndex = rowIndex - 1;
                                            SimulatedPage.USTEP = 8;
                                        }
                                        else if (columnIndex == 7 || columnIndex == 8)
                                        {
                                            SimulatedPage.PathIndex = rowIndex;
                                            SimulatedPage.USTEP = 11;
                                        }
                                        break;
                                    case 2:
                                        if (columnIndex == 3 || columnIndex == 4)
                                        {
                                            SimulatedPage.PathIndex = rowIndex;
                                            SimulatedPage.USTEP = 2;
                                        }
                                        break;
                                    case 4:
                                    case 5:
                                        if (columnIndex == 3 || columnIndex == 4)
                                        {
                                            SimulatedPage.PathIndex = rowIndex;
                                            SimulatedPage.USTEP = 2;
                                        }
                                        else if (columnIndex == 5 || columnIndex == 6)
                                        {
                                            SimulatedPage.PathIndex = rowIndex;
                                            SimulatedPage.USTEP = 5;
                                        }
                                        else if (columnIndex == 7 || columnIndex == 8)
                                        {
                                            SimulatedPage.PathIndex = rowIndex;
                                            SimulatedPage.USTEP = 8;
                                        }
                                        break;
                                }
                            }
                            if (ProgramPage.Update)
                            {
                                switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndex][11]))
                                {
                                    case 1:
                                    case 31:
                                    case 61:
                                        if (columnIndex == 3 || columnIndex == 4)
                                        {
                                            ProgramPage.PathIndex = rowIndex;
                                            ProgramPage.USTEP = 2;
                                        }
                                        else if (columnIndex == 7 || columnIndex == 8)
                                        {
                                            ProgramPage.PathIndex = rowIndex;
                                            ProgramPage.USTEP = 5;
                                        }
                                        break;
                                    case 32:
                                    case 62:
                                        if (columnIndex == 3 || columnIndex == 4)
                                        {
                                            ProgramPage.PathIndex = rowIndex - 1;
                                            ProgramPage.USTEP = 5;
                                        }
                                        else if (columnIndex == 7 || columnIndex == 8)
                                        {
                                            ProgramPage.PathIndex = rowIndex;
                                            ProgramPage.USTEP = 8;
                                        }
                                        break;
                                    case 63:
                                        if (columnIndex == 3 || columnIndex == 4)
                                        {
                                            ProgramPage.PathIndex = rowIndex - 1;
                                            ProgramPage.USTEP = 8;
                                        }
                                        else if (columnIndex == 7 || columnIndex == 8)
                                        {
                                            ProgramPage.PathIndex = rowIndex;
                                            ProgramPage.USTEP = 11;
                                        }
                                        break;
                                    case 2:
                                        if (columnIndex == 3 || columnIndex == 4)
                                        {
                                            ProgramPage.PathIndex = rowIndex;
                                            ProgramPage.USTEP = 2;
                                        }
                                        break;
                                    case 4:
                                    case 5:
                                        if (columnIndex == 3 || columnIndex == 4)
                                        {
                                            ProgramPage.PathIndex = rowIndex;
                                            ProgramPage.USTEP = 2;
                                        }
                                        else if (columnIndex == 5 || columnIndex == 6)
                                        {
                                            ProgramPage.PathIndex = rowIndex;
                                            ProgramPage.USTEP = 5;
                                        }
                                        else if (columnIndex == 7 || columnIndex == 8)
                                        {
                                            ProgramPage.PathIndex = rowIndex;
                                            ProgramPage.USTEP = 8;
                                        }
                                        break;
                                }

                                //ProgramPage.USTEP = 4;
                            }

                            switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndex][11]))
                            {
                                case 1:
                                case 31:
                                case 32:
                                case 61:
                                case 62:
                                case 63:
                                    if (columnIndex == 3 || columnIndex == 4)
                                    {
                                        if (SimulatedPage.INITCOMPLETE)
                                        {
                                            global.LPINDEX = rowIndex;
                                            global.LPCINDEX = 3;
                                        }
                                        RefreshDataGridPos(global.CurrPlat.PlatName, rowIndex, 3);

                                        pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[rowIndex][3].ToString());
                                        pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[rowIndex][4].ToString());
                                        curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MI], 
                                            global.rightParameter.BaseMarkPoint2[MI], global.rightParameter.CurMarkPoint1, 
                                            global.rightParameter.CurMarkPoint2);

                                        await MoveToPointAbs(curPointF, global.CurrPlat.DevParameter.AxisIndex);
                                    }
                                    else if (columnIndex == 7 || columnIndex == 8)
                                    {
                                        if (SimulatedPage.INITCOMPLETE)
                                        {
                                            global.LPINDEX = rowIndex;
                                            global.LPCINDEX = 7;
                                        }
                                        RefreshDataGridPos(global.CurrPlat.PlatName, rowIndex, 7);


                                        pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[rowIndex][7].ToString());
                                        pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[rowIndex][8].ToString());
                                        curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MI],
                                            global.rightParameter.BaseMarkPoint2[MI], global.rightParameter.CurMarkPoint1, 
                                            global.rightParameter.CurMarkPoint2);

                                        await MoveToPointAbs(curPointF, global.CurrPlat.DevParameter.AxisIndex);
                                    }
                                    break;

                                case 2:
                                    if (columnIndex == 3 || columnIndex == 4)
                                    {
                                        if (SimulatedPage.INITCOMPLETE)
                                        {
                                            global.LPINDEX = rowIndex;
                                            global.LPCINDEX = 3;
                                        }
                                        RefreshDataGridPos(global.CurrPlat.PlatName, rowIndex, 3);
                                        pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[rowIndex][3].ToString());
                                        pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[rowIndex][4].ToString());
                                        curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MI], 
                                            global.rightParameter.BaseMarkPoint2[MI], global.rightParameter.CurMarkPoint1, 
                                            global.rightParameter.CurMarkPoint2);
                                        await MoveToPointAbs(curPointF, global.CurrPlat.DevParameter.AxisIndex);
                                    }
                                    break;
                                case 100:
                                    if (columnIndex == 3 || columnIndex == 4)
                                    {
                                        if (SimulatedPage.INITCOMPLETE)
                                        {
                                            global.LPINDEX = rowIndex;
                                            global.LPCINDEX = 3;
                                        }
                                        RefreshDataGridPos(global.CurrPlat.PlatName, rowIndex, 3);
    
                                        pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[rowIndex][3].ToString());
                                        pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[rowIndex][4].ToString());
                                        curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MI], 
                                            global.rightParameter.BaseMarkPoint2[MI], global.rightParameter.CurMarkPoint1, 
                                            global.rightParameter.CurMarkPoint2);
                                        await MoveToPointAbs(curPointF, global.CurrPlat.DevParameter.AxisIndex);
                                    }
                                    break;
                                case 4:
                                case 5:
                                    if (columnIndex == 3 || columnIndex == 4)
                                    {
                                        if (SimulatedPage.INITCOMPLETE)
                                        {
                                            global.LPINDEX = rowIndex;
                                            global.LPCINDEX = 3;
                                        }
                                        RefreshDataGridPos(global.CurrPlat.PlatName, rowIndex, 3);

                                        pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[rowIndex][3].ToString());
                                        pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[rowIndex][4].ToString());
                                        curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MI],
                                            global.rightParameter.BaseMarkPoint2[MI], global.rightParameter.CurMarkPoint1, 
                                            global.rightParameter.CurMarkPoint2);
                                        await MoveToPointAbs(curPointF, global.CurrPlat.DevParameter.AxisIndex);
                                    }
                                    else if (columnIndex == 5 || columnIndex == 6)
                                    {
                                        if (SimulatedPage.INITCOMPLETE)
                                        {
                                            global.LPINDEX = rowIndex;
                                            global.LPCINDEX = 5;
                                        }
                                        RefreshDataGridPos(global.CurrPlat.PlatName, rowIndex, 5);

                                        pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[rowIndex][5].ToString());
                                        pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[rowIndex][6].ToString());
                                        curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MI], 
                                            global.rightParameter.BaseMarkPoint2[MI], global.rightParameter.CurMarkPoint1, 
                                            global.rightParameter.CurMarkPoint2);
                                        await MoveToPointAbs(curPointF, global.CurrPlat.DevParameter.AxisIndex);
                                    }
                                    else if (columnIndex == 7 || columnIndex == 8)
                                    {
                                        if (SimulatedPage.INITCOMPLETE)
                                        {
                                            global.LPINDEX = rowIndex;
                                            global.LPCINDEX = 7;
                                        }
                                        RefreshDataGridPos(global.CurrPlat.PlatName, rowIndex, 7);

                                        pointF.X = Convert.ToSingle(global.rightParameter.dt.Rows[rowIndex][7].ToString());
                                        pointF.Y = Convert.ToSingle(global.rightParameter.dt.Rows[rowIndex][8].ToString());
                                        curPointF = CutTool.CalibratedCoordinate(pointF, global.rightParameter.BaseMarkPoint1[MI],
                                            global.rightParameter.BaseMarkPoint2[MI], global.rightParameter.CurMarkPoint1, 
                                            global.rightParameter.CurMarkPoint2);
                                        await MoveToPointAbs(curPointF, global.CurrPlat.DevParameter.AxisIndex);
                                    }
                                    break;
                                //多添加跟右档案双击一样的case 7
                                case 7:
                                    if (columnIndex == 3 || columnIndex == 4)
                                    {
                                        if (SimulatedPage.INITCOMPLETE)
                                        {
                                            global.RPINDEX = rowIndex;
                                            global.RPCINDEX = 3;
                                        }
                                        RefreshDataGridPos(global.CurrPlat.PlatName, rowIndex, 3);

                                        pointF.X = global.rightParameter.CurMarkPoint1.X;
                                        pointF.Y = global.rightParameter.CurMarkPoint1.Y;
                                        await MoveToPointAbs(curPointF, global.CurrPlat.DevParameter.AxisIndex);
                                    }
                                    else if (columnIndex == 7 || columnIndex == 8)
                                    {
                                        if (SimulatedPage.INITCOMPLETE)
                                        {
                                            global.RPINDEX = rowIndex;
                                            global.RPCINDEX = 7;
                                        }
                                        RefreshDataGridPos(global.CurrPlat.PlatName, rowIndex, 7);

                                        pointF.X = global.rightParameter.CurMarkPoint2.X;
                                        pointF.Y = global.rightParameter.CurMarkPoint2.Y;
                                        await MoveToPointAbs(pointF, global.CurrPlat.DevParameter.AxisIndex);
                                    }
                                    break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //     Common.Common.WriteMessage(true, thisFile, "Btn_Function9_Click", (int)SystemErr.Err_None, System.Windows.Application.Current.Resources["SYSTEM_HOME"] as string);
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("右档案双击移动异常，异常详细信息：") + ex.Message, MessageButton.Yes, MessageLevel.Warn);
                return;
            }
        }

        private async Task MoveToPointAbs(PointF pointF, int nAxis)//liy.
        {
            await Task.Run(() =>
            {
                if (global.motion.Handle != (IntPtr)0)
                {
                    if (SimulatedPage.INITCOMPLETE && SimulatedPage.run)
                    {
                        return;
                    }
                    if (!ProgramPage.INITCOMPLETE && global.currentPage == CurrentPage.ProgramPage)
                    {
                        return;
                    }

                    int err = 0;
                    int[] axislist = new int[2];
                    axislist[0] = global.systemParameter.iAxisX;
                    if (nAxis == global.systemParameter.iAxisY1)
                    {
                        axislist[1] = nAxis;
                    }
                    else if (nAxis == global.systemParameter.iAxisY2)
                    {
                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                        {
                            axislist[0] = global.systemParameter.iAxisX2;
                        }
                        axislist[1] = nAxis;
                    }


                    float[] poslist = { pointF.X, pointF.Y };
                    bool ret = global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
                    if (!ret)
                    {
                        ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("移动到目标位置失败!"), Lang.T("警告"));
                        return;
                    }
                    ret = global.motion.WaitAxis(axislist, poslist, 0.1f, ref err);
                    if (!ret)
                    {
                        ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("移动到目标位置失败!"), Lang.T("警告"));
                        return;
                    }
                    if (!global.CurrCut.MoveToCameraFocalDistance(true, false, ref err))
                    {
                        ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("移动到焦点位置失败!"), Lang.T("警告"));
                        return;
                    }

                }
                else
                {
                    ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                }
            });
        }

        private async void LeftDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)//liyl
        {
            try
            {
                //if (global.isKeyPressing)
                //{
                //    return;
                //}
                cameraPage.ShowEdgeLine(new PointF(0, 0), new PointF(0, 0), false);
                cameraPage.ShowMarkDoubleLine(null, null, false);

                PointF curPointF = new PointF();
                PointF pointF = new PointF();
                if (!ProgramPage.INITCOMPLETE && !SimulatedPage.INITCOMPLETE) return;
                bool ret = true;
                int err = 0;
                System.Windows.Point aP = e.GetPosition(this.LeftDataGrid);
                IInputElement obj = this.LeftDataGrid.InputHitTest(aP);
                DependencyObject target = obj as DependencyObject;
                if (target != null && (target is TextBlock || target is Border) && aP.Y > this.LeftDataGrid.ColumnHeaderHeight)
                {
                    System.Windows.Controls.DataGrid dg = sender as System.Windows.Controls.DataGrid;
                    var cell = dg.CurrentCell;//CurrentCell;
                    if (cell.Item != null && cell.Column != null)
                    {
                        int rowIndex = dg.Items.IndexOf(cell.Item);
                        int columnIndex = cell.Column.DisplayIndex;
                        if (global.currentPage == CurrentPage.ProgramPage)
                        {
                            ProgramPage.PathIndex = rowIndex;
                        }
                        if (!string.IsNullOrEmpty(global.leftParameter.dt.Rows[rowIndex][13].ToString()))
                        {
                            CutterType cutterModel = (CutterType)Convert.ToInt32(global.leftParameter.dt.Rows[rowIndex][13].ToString());
                            if (cutterModel == CutterType.Saw)
                            {
                                int angle = Convert.ToInt32(global.leftParameter.dt.Rows[rowIndex][12].ToString());
                                if (angle == 0)
                                {
                                    MainWindow.cameraPage.SetCursor(true, false);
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
                                            if (global.currentPage == CurrentPage.ProgramPage)
                                            {
                                                Prog.Cb_AngleSelect.SelectedIndex = 0;
                                            }
                                        }));
                                    }
                                }
                                else
                                {
                                    MainWindow.cameraPage.SetCursor(true, true);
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
                                            if (global.currentPage == CurrentPage.ProgramPage)
                                            {
                                                Prog.Cb_AngleSelect.SelectedIndex = 1;
                                            }
                                        }));
                                    }

                                }
                            }
                            else
                            {
                                MainWindow.cameraPage.SetCursor(false, false);
                            }
                        }

                        if (RESET)
                        {
                            int MI = 0;
                            for (int i = rowIndex; i >= 0; i--)
                            {
                                if (Convert.ToInt32(global.leftParameter.dt.Rows[i][11]) == 7)
                                {
                                    MI = Convert.ToInt32(global.leftParameter.dt.Rows[i][2]) - 1;
                                    break;
                                }
                            }
                            if (ProgramPage.INITCOMPLETE)
                            {
                                MI = ProgramPage.MSINDEX;
                            }
                            if (SimulatedPage.INITCOMPLETE)
                            {
                                MI = SimulatedPage.MSINDEX;
                            }
                            if (SimulatedPage.Update)
                            {
                                switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndex][11]))
                                {
                                    case 1:
                                    case 31:
                                    case 61:
                                        if (columnIndex == 3 || columnIndex == 4)
                                        {
                                            SimulatedPage.PathIndex = rowIndex;
                                            SimulatedPage.USTEP = 2;
                                        }
                                        else if (columnIndex == 7 || columnIndex == 8)
                                        {
                                            SimulatedPage.PathIndex = rowIndex;
                                            SimulatedPage.USTEP = 5;
                                        }
                                        break;
                                    case 32:
                                    case 62:
                                        if (columnIndex == 3 || columnIndex == 4)
                                        {
                                            SimulatedPage.PathIndex = rowIndex - 1;
                                            SimulatedPage.USTEP = 5;
                                        }
                                        else if (columnIndex == 7 || columnIndex == 8)
                                        {
                                            SimulatedPage.PathIndex = rowIndex;
                                            SimulatedPage.USTEP = 8;
                                        }
                                        break;
                                    case 63:
                                        if (columnIndex == 3 || columnIndex == 4)
                                        {
                                            SimulatedPage.PathIndex = rowIndex - 1;
                                            SimulatedPage.USTEP = 8;
                                        }
                                        else if (columnIndex == 7 || columnIndex == 8)
                                        {
                                            SimulatedPage.PathIndex = rowIndex;
                                            SimulatedPage.USTEP = 11;
                                        }
                                        break;
                                    case 2:
                                        if (columnIndex == 3 || columnIndex == 4)
                                        {
                                            SimulatedPage.PathIndex = rowIndex;
                                            SimulatedPage.USTEP = 2;
                                        }
                                        break;
                                    case 4:
                                    case 5:
                                        if (columnIndex == 3 || columnIndex == 4)
                                        {
                                            SimulatedPage.PathIndex = rowIndex;
                                            SimulatedPage.USTEP = 2;
                                        }
                                        else if (columnIndex == 5 || columnIndex == 6)
                                        {
                                            SimulatedPage.PathIndex = rowIndex;
                                            SimulatedPage.USTEP = 5;
                                        }
                                        else if (columnIndex == 7 || columnIndex == 8)
                                        {
                                            SimulatedPage.PathIndex = rowIndex;
                                            SimulatedPage.USTEP = 8;
                                        }
                                        break;
                                }
                                //SimulatedPage.PathIndex = rowIndex;
                            }
                            if (ProgramPage.Update)
                            {
                                switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndex][11]))
                                {
                                    case 1:
                                    case 31:
                                    case 61:
                                        if (columnIndex == 3 || columnIndex == 4)
                                        {
                                            ProgramPage.PathIndex = rowIndex;
                                            ProgramPage.USTEP = 2;
                                        }
                                        else if (columnIndex == 7 || columnIndex == 8)
                                        {
                                            ProgramPage.PathIndex = rowIndex;
                                            ProgramPage.USTEP = 5;
                                        }
                                        break;
                                    case 32:
                                    case 62:
                                        if (columnIndex == 3 || columnIndex == 4)
                                        {
                                            ProgramPage.PathIndex = rowIndex - 1;
                                            ProgramPage.USTEP = 5;
                                        }
                                        else if (columnIndex == 7 || columnIndex == 8)
                                        {
                                            ProgramPage.PathIndex = rowIndex;
                                            ProgramPage.USTEP = 8;
                                        }
                                        break;
                                    case 63:
                                        if (columnIndex == 3 || columnIndex == 4)
                                        {
                                            ProgramPage.PathIndex = rowIndex - 1;
                                            ProgramPage.USTEP = 8;
                                        }
                                        else if (columnIndex == 7 || columnIndex == 8)
                                        {
                                            ProgramPage.PathIndex = rowIndex;
                                            ProgramPage.USTEP = 11;
                                        }
                                        break;
                                    case 2:
                                        if (columnIndex == 3 || columnIndex == 4)
                                        {
                                            ProgramPage.PathIndex = rowIndex;
                                            ProgramPage.USTEP = 2;
                                        }
                                        break;
                                    case 4:
                                    case 5:
                                        if (columnIndex == 3 || columnIndex == 4)
                                        {
                                            ProgramPage.PathIndex = rowIndex;
                                            ProgramPage.USTEP = 2;
                                        }
                                        else if (columnIndex == 5 || columnIndex == 6)
                                        {
                                            ProgramPage.PathIndex = rowIndex;
                                            ProgramPage.USTEP = 5;
                                        }
                                        else if (columnIndex == 7 || columnIndex == 8)
                                        {
                                            ProgramPage.PathIndex = rowIndex;
                                            ProgramPage.USTEP = 8;
                                        }
                                        break;
                                }

                                //ProgramPage.USTEP = 4;
                            }
                            switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndex][11]))
                            {
                                case 1:
                                case 31:
                                case 32:
                                case 61:
                                case 62:
                                case 63:
                                    if (columnIndex == 3 || columnIndex == 4)
                                    {
                                        if (SimulatedPage.INITCOMPLETE)
                                        {
                                            global.LPINDEX = rowIndex;
                                            global.LPCINDEX = 3;
                                        }
                                        RefreshDataGridPos(global.CurrPlat.PlatName, rowIndex, 3);

                                        pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[rowIndex][3].ToString());
                                        pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[rowIndex][4].ToString());
                                        curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MI], global.leftParameter.BaseMarkPoint2[MI], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);

                                        await MoveToPointAbs(curPointF, global.CurrPlat.DevParameter.AxisIndex);
                                    }
                                    else if (columnIndex == 7 || columnIndex == 8)
                                    {
                                        if (SimulatedPage.INITCOMPLETE)
                                        {
                                            global.LPINDEX = rowIndex;
                                            global.LPCINDEX = 7;
                                        }
                                        RefreshDataGridPos(global.CurrPlat.PlatName, rowIndex, 7);


                                        pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[rowIndex][7].ToString());
                                        pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[rowIndex][8].ToString());
                                        curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MI], global.leftParameter.BaseMarkPoint2[MI], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);

                                        await MoveToPointAbs(curPointF, global.CurrPlat.DevParameter.AxisIndex);
                                    }
                                    break;

                                case 2:
                                    if (columnIndex == 3 || columnIndex == 4)
                                    {
                                        if (SimulatedPage.INITCOMPLETE)
                                        {
                                            global.LPINDEX = rowIndex;
                                            global.LPCINDEX = 3;
                                        }
                                        RefreshDataGridPos(global.CurrPlat.PlatName, rowIndex, 3);
                                        //PointF pointF = new PointF();
                                        //pointF.X = global.leftParameter.BaseMarkPoint1[MI].X + Convert.ToSingle(global.leftParameter.dt.Rows[rowIndex][3]);
                                        //pointF.Y = global.leftParameter.BaseMarkPoint1[MI].Y + Convert.ToSingle(global.leftParameter.dt.Rows[rowIndex][4]);


                                        pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[rowIndex][3].ToString());
                                        pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[rowIndex][4].ToString());
                                        curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MI], global.leftParameter.BaseMarkPoint2[MI], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                        await MoveToPointAbs(curPointF, global.CurrPlat.DevParameter.AxisIndex);
                                    }
                                    break;
                                case 100:
                                    if (columnIndex == 3 || columnIndex == 4)
                                    {
                                        if (SimulatedPage.INITCOMPLETE)
                                        {
                                            global.LPINDEX = rowIndex;
                                            global.LPCINDEX = 3;
                                        }
                                        RefreshDataGridPos(global.CurrPlat.PlatName, rowIndex, 3);
                                        //PointF pointF = new PointF();
                                        //pointF.X = global.leftParameter.BaseMarkPoint1[MI].X + Convert.ToSingle(global.leftParameter.dt.Rows[rowIndex][3]);
                                        //pointF.Y = global.leftParameter.BaseMarkPoint1[MI].Y + Convert.ToSingle(global.leftParameter.dt.Rows[rowIndex][4]);


                                        pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[rowIndex][3].ToString());
                                        pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[rowIndex][4].ToString());
                                        curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MI], global.leftParameter.BaseMarkPoint2[MI], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                        await MoveToPointAbs(curPointF, global.CurrPlat.DevParameter.AxisIndex);
                                    }
                                    break;
                                case 4:
                                case 5:
                                    if (columnIndex == 3 || columnIndex == 4)
                                    {
                                        if (SimulatedPage.INITCOMPLETE)
                                        {
                                            global.LPINDEX = rowIndex;
                                            global.LPCINDEX = 3;
                                        }
                                        RefreshDataGridPos(global.CurrPlat.PlatName, rowIndex, 3);
                                        //PointF pointF = new PointF();
                                        //pointF.X = global.leftParameter.BaseMarkPoint1[MI].X + Convert.ToSingle(global.leftParameter.dt.Rows[rowIndex][3]);
                                        //pointF.Y = global.leftParameter.BaseMarkPoint1[MI].Y + Convert.ToSingle(global.leftParameter.dt.Rows[rowIndex][4]);


                                        pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[rowIndex][3].ToString());
                                        pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[rowIndex][4].ToString());
                                        curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MI], global.leftParameter.BaseMarkPoint2[MI], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                        await MoveToPointAbs(curPointF, global.CurrPlat.DevParameter.AxisIndex);
                                    }
                                    else if (columnIndex == 5 || columnIndex == 6)
                                    {
                                        if (SimulatedPage.INITCOMPLETE)
                                        {
                                            global.LPINDEX = rowIndex;
                                            global.LPCINDEX = 5;
                                        }
                                        RefreshDataGridPos(global.CurrPlat.PlatName, rowIndex, 5);
                                        //PointF pointF = new PointF();
                                        //pointF.X = global.leftParameter.BaseMarkPoint1[MI].X + Convert.ToSingle(global.leftParameter.dt.Rows[rowIndex][5]);
                                        //pointF.Y = global.leftParameter.BaseMarkPoint1[MI].Y + Convert.ToSingle(global.leftParameter.dt.Rows[rowIndex][6]);


                                        pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[rowIndex][5].ToString());
                                        pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[rowIndex][6].ToString());
                                        curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MI], global.leftParameter.BaseMarkPoint2[MI], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                        await MoveToPointAbs(curPointF, global.CurrPlat.DevParameter.AxisIndex);
                                    }
                                    else if (columnIndex == 7 || columnIndex == 8)
                                    {
                                        if (SimulatedPage.INITCOMPLETE)
                                        {
                                            global.LPINDEX = rowIndex;
                                            global.LPCINDEX = 7;
                                        }
                                        RefreshDataGridPos(global.CurrPlat.PlatName, rowIndex, 7);
                                        //PointF pointF = new PointF();
                                        //pointF.X = global.leftParameter.BaseMarkPoint1[MI].X + Convert.ToSingle(global.leftParameter.dt.Rows[rowIndex][7]);
                                        //pointF.Y = global.leftParameter.BaseMarkPoint1[MI].Y + Convert.ToSingle(global.leftParameter.dt.Rows[rowIndex][8]);


                                        pointF.X = Convert.ToSingle(global.leftParameter.dt.Rows[rowIndex][7].ToString());
                                        pointF.Y = Convert.ToSingle(global.leftParameter.dt.Rows[rowIndex][8].ToString());
                                        curPointF = CutTool.CalibratedCoordinate(pointF, global.leftParameter.BaseMarkPoint1[MI], global.leftParameter.BaseMarkPoint2[MI], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                        await MoveToPointAbs(curPointF, global.CurrPlat.DevParameter.AxisIndex);
                                    }
                                    break;
                                //多添加跟右档案双击一样的case 7
                                case 7:
                                    if (columnIndex == 3 || columnIndex == 4)
                                    {
                                        if (SimulatedPage.INITCOMPLETE)
                                        {
                                            global.RPINDEX = rowIndex;
                                            global.RPCINDEX = 3;
                                        }
                                        RefreshDataGridPos(global.CurrPlat.PlatName, rowIndex, 3);

                                        pointF.X = global.leftParameter.CurMarkPoint1.X;
                                        pointF.Y = global.leftParameter.CurMarkPoint1.Y;
                                        await MoveToPointAbs(curPointF, global.CurrPlat.DevParameter.AxisIndex);
                                    }
                                    else if (columnIndex == 7 || columnIndex == 8)
                                    {
                                        if (SimulatedPage.INITCOMPLETE)
                                        {
                                            global.RPINDEX = rowIndex;
                                            global.RPCINDEX = 7;
                                        }
                                        RefreshDataGridPos(global.CurrPlat.PlatName, rowIndex, 7);

                                        pointF.X = global.leftParameter.CurMarkPoint2.X;
                                        pointF.Y = global.leftParameter.CurMarkPoint2.Y;
                                        await MoveToPointAbs(pointF, global.CurrPlat.DevParameter.AxisIndex);
                                    }
                                    break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("左档案双击移动异常，异常详细信息：") + ex.Message, MessageButton.Yes, MessageLevel.Warn);
                return;
            }
        }

        private void Btn_Function7_Click(object sender, RoutedEventArgs e)
        {
            Common.Common.CloseAllPopups();
            ShowCarmer();

            InfoTable.Visibility = Visibility.Hidden;
            InfopageContainer.Visibility = Visibility.Visible;
            InfopageContainer.Source = new Uri("pages/CenterCorrectionPage.xaml", UriKind.RelativeOrAbsolute);
            Common.Common.CloseAllPopups();
        }

        int Property2Status = 1;
        private void Btn_Property2_Click(object sender, RoutedEventArgs e)
        {
            if (Property2Status == 1)
            {
                Property2Status = 2;
                Btn_Property2.Style = FindResource("ButtonStyle39") as Style;
                LeftArchivePopup.VerticalOffset = -LeftArchivePopupGrid.Height / 2;
                LeftArchivePopup.HorizontalOffset = (CViewW.Width.Value - 20) * 4 / 8.3;
                LeftArchivePopup.IsOpen = true;
            }
            else
            {
                Property2Status = 1;
                Btn_Property2.Style = FindResource("ButtonStyle8") as Style;
                LeftArchivePopup.IsOpen = false;
                InitMainUI();
                //global.systemParameter.CutterDiameter = global.leftParameter.CutterDiameter;
            }
            if (!global.systemParameter.ScanOpenFile)
            {
                Btn_LeftOpenFile.Visibility = Visibility.Hidden;
                Btn_RightOpenFile.Visibility = Visibility.Hidden;
            }
            else
            {
                Btn_LeftOpenFile.Visibility = Visibility.Visible;
                Btn_RightOpenFile.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// 左新建档案（旧版无改动）
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /*        private void Btn_LeftArchiveNew_Click(object sender, RoutedEventArgs e)
                {
                    CustormFileDialog saveFileDialog = new CustormFileDialog(FileDlgType.SaveFileDlg);
                    saveFileDialog.Filter = "Program Files (*.pro)|*.pro";
                    saveFileDialog.InitialDirectory = global.Management.LeftProjPath;
                    saveFileDialog.RestoreDirectory = true;
                    if (global.curUserAccount.Rights == 1)
                    {
                        saveFileDialog.DisableDelete = true;
                    }
                    else
                    {
                        saveFileDialog.DisableDelete = false;
                    }
                    if (saveFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        try
                        {
                            string localFilePath = saveFileDialog.FileName.ToString();
                            //获取文件名，不带路径
                            string fileNameWithSuffix = localFilePath.Substring(localFilePath.LastIndexOf("\\") + 1);
                            //去除文件后缀名
                            string fileNameWithoutSuffix = fileNameWithSuffix.Substring(0, fileNameWithSuffix.LastIndexOf("."));
                            //获取文件路径，不带文件名
                            string FilePath = localFilePath.Substring(0, localFilePath.LastIndexOf("\\"));
                            global.systemParameter.LeftProjPath = FilePath + "\\";
                            global.systemParameter.LeftProjName = fileNameWithoutSuffix + "-L.pro";
                            if (!Directory.Exists(global.systemParameter.LeftProjPath))
                            {
                                Directory.CreateDirectory(global.systemParameter.LeftProjPath);
                            }
                            global.leftParameter = new LRParam();

                            this.LeftDataGrid.ItemsSource = global.leftParameter.dt.DefaultView;
                            this.LeftDataGrid.UpdateLayout();
                            Tb_Property4.Text = global.systemParameter.LeftProjName;
                            Lb_MW_LeftProductName.Content = global.systemParameter.LeftProjName;
                            global.leftParameter.CumulativeProduction = 0;
                            Lb_MW_LeftCumulativeProduction.Content = global.leftParameter.CumulativeProduction.ToString();
                            global.leftParameter.BatchYield = 0;
                            Lb_MW_LeftBatchYield.Content = global.leftParameter.BatchYield.ToString();
                            global.leftParameter.AverageWorkHours = 0;
                            Lb_MW_LeftAverageWorkHours.Content = global.leftParameter.AverageWorkHours.ToString();
                            global.leftParameter.PieceTime = 0;
                            Lb_MW_LeftPieceTime.Content = global.leftParameter.PieceTime.ToString();
                            global.leftParameter.CutAmountAll = true;
                            Cb_LeftAll.IsChecked = true;
                            global.leftParameter.CameraFocalDistance = global.systemParameter.DefaultFocusPosition;
                            Cb_LeftFoolProofParaPosition.IsChecked = global.leftParameter.FoolProofParaPosition;
                            SetLeftCutAmount();
                            SetLeftCutAmountUI();
                            //初始化移载档案
                            InitPalletizeLRParam();
                            global.leftParameter.WorkingHeight = 1;
                            global.leftParameter.WorkingHeight2 = 1;
                            Common.Common.SaveProductData(true);
                            int err = 0;
                            global.palletize.Init(global.leftParameter, global.systemParameter, global.systemIO, global.motion,
                                                   global.plc, global.LPlat, global.RPlat, ref err);
                            LeftArchivePopup.IsOpen = false;

                            if (global.systemParameter.LRConsistency && global.IsDoublePlat)
                            {
                                global.systemParameter.RightProjPath = FilePath + "-R\\";
                                global.systemParameter.RightProjName = fileNameWithoutSuffix + "-R.pro";
                                if (!Directory.Exists(global.systemParameter.RightProjPath))
                                {
                                    Directory.CreateDirectory(global.systemParameter.RightProjPath);
                                }
                                global.rightParameter = new LRParam();

                                this.RightDataGrid.ItemsSource = global.rightParameter.dt.DefaultView;
                                this.RightDataGrid.UpdateLayout();
                                Tb_Property8.Text = global.systemParameter.RightProjName;
                                Lb_MW_RightProductName.Content = global.systemParameter.RightProjName;
                                global.rightParameter.CumulativeProduction = 0;
                                Lb_MW_RightCumulativeProduction.Content = global.rightParameter.CumulativeProduction.ToString();
                                global.rightParameter.BatchYield = 0;
                                Lb_MW_RightBatchYield.Content = global.rightParameter.BatchYield.ToString();
                                global.rightParameter.AverageWorkHours = 0;
                                Lb_MW_RightAverageWorkHours.Content = global.rightParameter.AverageWorkHours.ToString();
                                global.rightParameter.PieceTime = 0;
                                Lb_MW_RightPieceTime.Content = global.rightParameter.PieceTime.ToString();
                                global.rightParameter.CutAmountAll = true;
                                Cb_RightAll.IsChecked = true;
                                global.rightParameter.CameraFocalDistance = global.systemParameter.DefaultFocusPosition;
                                Cb_RightFoolProofParaPosition.IsChecked = global.rightParameter.FoolProofParaPosition;
                                SetRightCutAmount();
                                SetRightCutAmountUI();
                                global.rightParameter.WorkingHeight = 1;
                                global.rightParameter.WorkingHeight2 = 1;
                                Common.Common.SaveProductData(false);
                            }
                            Btn_Property2_Click(null, null);
                            Common.Common.SaveSystemData();
                            MesHelper.LoadProdect();
                        }
                        catch { }
                    }
                    else
                    { }
                }*/
        private void Btn_LeftArchiveNew_Click(object sender, RoutedEventArgs e)
        {
            bool flag = global.systemParameter.ScanOpenFile;
            string oldLFileName = string.Empty;
            string oldRFileName = string.Empty;
            CustormFileDialog saveFileDialog = new CustormFileDialog(FileDlgType.SaveFileDlg);
            saveFileDialog.Filter = "Program Files (*.pro)|*.pro";
            saveFileDialog.InitialDirectory = global.systemParameter.LeftProjPath;
            saveFileDialog.RestoreDirectory = true;
            if (global.curUserAccount.Rights == 1)
            {
                saveFileDialog.DisableDelete = true;
            }
            else
            {
                saveFileDialog.DisableDelete = false;
            }
            if (saveFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                try
                {
                    //旧档备份
                    LRParam lParamCopy = new LRParam();
                    lParamCopy = global.leftParameter;
                    string localFilePath = saveFileDialog.FileName.ToString();
                    string fileNameWithSuffix = localFilePath.Substring(localFilePath.LastIndexOf("\\") + 1);
                    string fileNameWithoutSuffix = fileNameWithSuffix.Substring(0, fileNameWithSuffix.LastIndexOf("."));
                    string FilePath = localFilePath.Substring(0, localFilePath.LastIndexOf("\\"));
                    global.systemParameter.LeftProjPath = FilePath + "\\";
                    global.systemParameter.LeftProjName = fileNameWithoutSuffix + "-L.pro";
                    if (!Directory.Exists(global.systemParameter.LeftProjPath))
                    {
                        Directory.CreateDirectory(global.systemParameter.LeftProjPath);
                    }
                    global.leftParameter = new LRParam();

                    this.LeftDataGrid.ItemsSource = global.leftParameter.dt.DefaultView;
                    this.LeftDataGrid.UpdateLayout();

                    // ============
                    if (flag)
                    {
                        oldLFileName = global.systemParameter.LeftProjName;
                        Tb_Property4.Text = oldLFileName;
                        Lb_MW_LeftProductName.Content = oldLFileName;
                    }
                    else
                    {
                        Tb_Property4.Text = global.systemParameter.LeftProjName;
                        Lb_MW_LeftProductName.Content = global.systemParameter.LeftProjName;
                    }

                    global.leftParameter.CumulativeProduction = 0;
                    Lb_MW_LeftCumulativeProduction.Content = global.leftParameter.CumulativeProduction.ToString();
                    global.leftParameter.BatchYield = 0;
                    Lb_MW_LeftBatchYield.Content = global.leftParameter.BatchYield.ToString();
                    global.leftParameter.AverageWorkHours = 0;
                    Lb_MW_LeftAverageWorkHours.Content = global.leftParameter.AverageWorkHours.ToString();
                    global.leftParameter.PieceTime = 0;
                    Lb_MW_LeftPieceTime.Content = global.leftParameter.PieceTime.ToString();
                    global.leftParameter.CutAmountAll = true;
                    Cb_LeftAll.IsChecked = true;
                    global.leftParameter.CameraFocalDistance = global.systemParameter.DefaultFocusPosition;
                    Cb_LeftFoolProofParaPosition.IsChecked = global.leftParameter.FoolProofParaPosition;
                    global.leftParameter.CutterDiameter = 1;
                    SetLeftCutAmount();
                    SetLeftCutAmountUI();
                    InitPalletizeLRParam();
                    global.leftParameter.WorkingHeight = 25;
                    global.leftParameter.WorkingHeight2 = 25;
                    global.leftParameter.markType = MarkSearchType.Template_Circle;
                    global.leftParameter.RestrictedArea = 200;
                    global.leftParameter.MatchedFilter = 0;
                    global.leftParameter.TemplateFiltering = 0;
                    global.leftParameter.AutomaticThreshold = true;
                    global.leftParameter.Number = 1;

                    Common.Common.WriteMessage(true, thisFile, "Btn_LeftArchiveNew_Click", (int)SystemErr.Err_None, Lang.T("开新档案") + global.systemParameter.LeftProjName);
                    Common.Common.SaveProductData(true);
                    int err = 0;
                    global.palletize.Init(global.leftParameter, global.systemParameter, global.systemIO, global.motion, global.plc, global.LPlat, global.RPlat, global.PType, ref err);
                    LeftArchivePopup.IsOpen = false;

                    // ============
                    ScanCodeBind scanCodeWindow = null;
                    if (flag)
                    {
                        string leftFullPath = System.IO.Path.Combine(global.systemParameter.LeftProjPath, global.systemParameter.LeftProjName);
                        scanCodeWindow = new ScanCodeBind(false, leftFullPath);
                        scanCodeWindow.ShowDialog();

                        if (!string.IsNullOrEmpty(scanCodeWindow.NewFileName))
                        {
                            global.systemParameter.LeftProjName = scanCodeWindow.NewFileName;
                            Common.Common.SaveProductData(true);
                        }
                    }

                    if (global.systemParameter.LRConsistency && global.IsDoublePlat)
                    {
                        global.systemParameter.RightProjPath = FilePath + "-R\\";

                        // ============
                        string rightProjName;
                        if (flag)
                        {
                            rightProjName = fileNameWithoutSuffix + "-R.pro";
                            if (!string.IsNullOrEmpty(scanCodeWindow?.NewFileName))
                            {
                                string leftNewNameNoSuffix = System.IO.Path.GetFileNameWithoutExtension(scanCodeWindow.NewFileName);
                                rightProjName = $"{leftNewNameNoSuffix.Replace("-L", "-R")}.pro";
                            }
                        }
                        else
                        {
                            rightProjName = fileNameWithoutSuffix + "-R.pro";
                        }
                        global.systemParameter.RightProjName = rightProjName;

                        if (!Directory.Exists(global.systemParameter.RightProjPath))
                        {
                            Directory.CreateDirectory(global.systemParameter.RightProjPath);
                        }
                        float camerfocus = global.rightParameter.CameraFocalDistance;
                        global.rightParameter = new LRParam();

                        this.RightDataGrid.ItemsSource = global.rightParameter.dt.DefaultView;
                        this.RightDataGrid.UpdateLayout();

                        // ============
                        if (flag)
                        {
                            int dotIndex = oldLFileName.LastIndexOf('.');
                            if (dotIndex > 0)
                            {
                                oldRFileName = oldLFileName.Substring(0, dotIndex - 1) + "R" + oldLFileName.Substring(dotIndex);
                            }
                            Tb_Property8.Text = oldRFileName;
                            Lb_MW_RightProductName.Content = oldRFileName;
                        }
                        else
                        {
                            Tb_Property8.Text = global.systemParameter.RightProjName;
                            Lb_MW_RightProductName.Content = global.systemParameter.RightProjName;
                        }

                        global.rightParameter.CumulativeProduction = 0;
                        Lb_MW_RightCumulativeProduction.Content = global.rightParameter.CumulativeProduction.ToString();
                        global.rightParameter.BatchYield = 0;
                        Lb_MW_RightBatchYield.Content = global.rightParameter.BatchYield.ToString();
                        global.rightParameter.AverageWorkHours = 0;
                        Lb_MW_RightAverageWorkHours.Content = global.rightParameter.AverageWorkHours.ToString();
                        global.rightParameter.PieceTime = 0;
                        Lb_MW_RightPieceTime.Content = global.rightParameter.PieceTime.ToString();
                        global.rightParameter.CutAmountAll = true;
                        Cb_RightAll.IsChecked = true;
                        global.rightParameter.CameraFocalDistance = global.systemParameter.RightDefaultFocusPosition;
                        Cb_RightFoolProofParaPosition.IsChecked = global.rightParameter.FoolProofParaPosition;
                        global.rightParameter.CutterDiameter = 1;
                        SetRightCutAmount();
                        SetRightCutAmountUI();
                        global.rightParameter.WorkingHeight = 25;
                        global.rightParameter.WorkingHeight2 = 25;
                        global.rightParameter.markType = MarkSearchType.Template_Circle;
                        global.rightParameter.RestrictedArea = 200;
                        global.rightParameter.MatchedFilter = 0;
                        global.rightParameter.TemplateFiltering = 0;
                        global.rightParameter.AutomaticThreshold = true;
                        global.rightParameter.Number = 1;
                        Common.Common.WriteMessage(true, thisFile, "Btn_LeftArchiveNew_Click", (int)SystemErr.Err_None, Lang.T("开新档案") + global.systemParameter.RightProjName);
                        Common.Common.SaveProductData(false);
                    }
                    Btn_Property2_Click(null, null);
                    Common.Common.SaveSystemData();
                    MesHelper.LoadProdect();
                }
                catch { }
            }
            else
            { }
        }
        /// <summary>
        /// 反序列适配
        /// </summary>
        /// <param name="DbTable"></param>

        private void AdaptDt(DataTable DbTable)
        {
            int col = DbTable.Columns.Count;
            DataColumn column;
            switch (col)
            {
                case 11:
                    ;
                    break;
                case 12:
                    ;
                    break;
                case 13:
                    ;
                    break;
                case 14:
                    ;
                    break;
                case 15:
                    ;
                    break;
                case 16:

                    column = new DataColumn("VisionTurn", typeof(bool));
                    column.DefaultValue = false;
                    DbTable.Columns.Add(column);

                    column = new DataColumn("EdgeOffset", typeof(bool));
                    column.DefaultValue = false;
                    DbTable.Columns.Add(column);


                    break;
                case 17:
                    column = new DataColumn("EdgeOffset", typeof(bool));
                    column.DefaultValue = false;
                    DbTable.Columns.Add(column);
                    break;
                case 18://后续添加的放这里
                    ;
                    break;



            }

        }
        /// <summary>
        /// 打开旧档
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_LeftArchiveOpen_Click(object sender, RoutedEventArgs e)
        {
            CustormFileDialog openFileDialog = new CustormFileDialog(FileDlgType.OpenFileDlg);
            openFileDialog.Filter = "Program Files (*.pro)|*.pro";
            openFileDialog.InitialDirectory = global.systemParameter.LeftProjPath;
            openFileDialog.RestoreDirectory = true;
            if (global.curUserAccount.Rights == 1)
            {
                openFileDialog.DisableDelete = true;
            }
            else
            {
                openFileDialog.DisableDelete = false;
            }
            if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                try
                {

                    LRParam lParamCopy = new LRParam();
                    lParamCopy = global.leftParameter;
                    //LRParam rParamCopy = new LRParam();
                    //rParamCopy = global.rightParameter;
                    string projPath = global.systemParameter.LeftProjPath;
                    string projName = global.systemParameter.LeftProjName;
                    string localFilePath = openFileDialog.FileName.ToString();
                    //获取文件名，不带路径
                    string fileNameWithSuffix = localFilePath.Substring(localFilePath.LastIndexOf("\\") + 1);
                    //去除文件后缀名
                    string fileNameWithoutSuffix = fileNameWithSuffix.Substring(0, fileNameWithSuffix.LastIndexOf("."));
                    //获取文件路径，不带文件名
                    string FilePath = localFilePath.Substring(0, localFilePath.LastIndexOf("\\"));
                    global.systemParameter.LeftProjPath = FilePath + "\\";
                    global.systemParameter.LeftProjName = fileNameWithoutSuffix + ".pro";
                    if (!Common.Common.CheckProductName(true))
                    {
                        global.systemParameter.LeftProjPath = projPath;
                        global.systemParameter.LeftProjName = projName;
                        Common.Common.WriteMessage(false, thisFile, "Btn_LeftArchiveOpen_Click", (int)SystemErr.Err_System_LoadProject_Failed, DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("档案加载有误,请确认档案名称和文件是否存在！"));
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案加载有误,请确认档案名称和文件是否存在！"), MessageButton.YesNo, MessageLevel.Warn);
                        return;
                    }
                    BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.LeftProjPath, global.systemParameter.LeftProjName);
                    global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;

                    if (global.leftParameter == null)
                        global.leftParameter = new LRParam();

                    if (global.leftParameter.CutterDiameter == 0 && global.systemParameter.spindlesType != SpindlesType.Saw 
                        && global.systemParameter.spindlesType != SpindlesType.DoubleSaw)
                    {
                        var dlg = new MillDiameterDialog2(global.leftParameter.CutterDiameter);
                        dlg.Owner = this;
                        var ret = dlg.ShowDialog();

                        if (ret == true && dlg.IsConfirmed)
                        {
                            global.leftParameter.CutterDiameter = (float)dlg.ResultDiameter.Value;
                        }
                        else
                        {
                            global.leftParameter = lParamCopy;
                            string msg = Lang.T("已取消操作，铣刀直径未同步修改");
                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(msg);
                            global.systemParameter.LeftProjPath = projPath;
                            global.systemParameter.LeftProjName = projName;
                            return;
                        }
                    }

                    AdaptDt(global.leftParameter.dt);

                    this.LeftDataGrid.ItemsSource = global.leftParameter.dt.DefaultView;
                    this.LeftDataGrid.UpdateLayout();
                    Tb_Property4.Text = global.systemParameter.LeftProjName;
                    Lb_MW_LeftProductName.Content = global.systemParameter.LeftProjName;
                    Cb_LeftFoolProofParaPosition.IsChecked = global.leftParameter.FoolProofParaPosition;
                    global.leftParameter.BatchYield = 0;
                    SetLeftCutAmount();
                    SetLeftCutAmountUI();
                    SetLeftInfoUI();
                    Common.Common.WriteMessage(true, thisFile, "Btn_LeftArchiveOpen_Click", (int)SystemErr.Err_None, Lang.T("加载历史档案") + global.systemParameter.LeftProjName);
                    Common.Common.SaveProductData(true);
                    LeftArchivePopup.IsOpen = false;
                    if (global.systemParameter.LRConsistency && global.IsDoublePlat)
                    {
                        string path = FilePath + "-R\\";
                        string name = fileNameWithoutSuffix.Substring(fileNameWithoutSuffix.Length - 2);
                        if (name == "-L")
                        {
                            name = fileNameWithoutSuffix.Substring(0, fileNameWithoutSuffix.Length - 1) + "R" + ".pro";
                        }
                        else
                        {
                            name = fileNameWithoutSuffix + "-R" + ".pro";
                        }

                        if (File.Exists(System.IO.Path.Combine(path, name)))
                        {
                            global.systemParameter.RightProjPath = path;
                            global.systemParameter.RightProjName = name;

                            BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.RightProjPath, global.systemParameter.RightProjName);
                            global.rightParameter = BinaryFormatterClass.Deserialize() as LRParam;
                            if (global.rightParameter == null)
                                global.rightParameter = new LRParam();

                            AdaptDt(global.rightParameter.dt);

                            this.RightDataGrid.ItemsSource = global.rightParameter.dt.DefaultView;
                            this.RightDataGrid.UpdateLayout();
                            Tb_Property8.Text = global.systemParameter.RightProjName;
                            Lb_MW_RightProductName.Content = global.systemParameter.RightProjName;
                            Cb_RightFoolProofParaPosition.IsChecked = global.rightParameter.FoolProofParaPosition;
                            global.rightParameter.BatchYield = 0;

                            SetRightCutAmount();
                            SetRightCutAmountUI();
                            SetRightInfoUI();
                            //这里待完善
                            Common.Common.WriteMessage(true, thisFile, "Btn_LeftArchiveOpen_Click", (int)SystemErr.Err_None, Lang.T("加载历史档案") + global.systemParameter.RightProjName);
                            Common.Common.SaveProductData(false);
                        }
                        else
                        {
                            if (MessageBoxResult.OK == ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("未查找到标准规则命名的右档案，将新建右档案请确认！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.None, MessageBoxResult.Yes, System.Windows.MessageBoxOptions.DefaultDesktopOnly))
                            {
                                global.systemParameter.RightProjPath = path;
                                global.systemParameter.RightProjName = name;
                                if (!Directory.Exists(global.systemParameter.RightProjPath))
                                {
                                    Directory.CreateDirectory(global.systemParameter.RightProjPath);
                                }
                                global.rightParameter = new LRParam();

                                this.RightDataGrid.ItemsSource = global.rightParameter.dt.DefaultView;
                                this.RightDataGrid.UpdateLayout();
                                Tb_Property8.Text = global.systemParameter.RightProjName;
                                Lb_MW_RightProductName.Content = global.systemParameter.RightProjName;
                                global.rightParameter.CumulativeProduction = 0;
                                Lb_MW_RightCumulativeProduction.Content = global.rightParameter.CumulativeProduction.ToString();
                                global.rightParameter.BatchYield = 0;
                                Lb_MW_RightBatchYield.Content = global.rightParameter.BatchYield.ToString();
                                global.rightParameter.AverageWorkHours = 0;
                                Lb_MW_RightAverageWorkHours.Content = global.rightParameter.AverageWorkHours.ToString();
                                global.rightParameter.PieceTime = 0;
                                Lb_MW_RightPieceTime.Content = global.rightParameter.PieceTime.ToString();
                                global.rightParameter.CutAmountAll = true;
                                Cb_RightAll.IsChecked = true;
                                global.rightParameter.CameraFocalDistance = global.systemParameter.DefaultFocusPosition;
                                Cb_RightFoolProofParaPosition.IsChecked = global.rightParameter.FoolProofParaPosition;
                                global.rightParameter.WorkingHeight = 25;
                                global.rightParameter.WorkingHeight2 = 25;
                                global.rightParameter.markType = MarkSearchType.Template_Circle;
                                global.rightParameter.RestrictedArea = 200;
                                global.rightParameter.MatchedFilter = 0;
                                global.rightParameter.TemplateFiltering = 0;
                                global.rightParameter.AutomaticThreshold = true;
                                global.rightParameter.Number = 1;
                                SetRightCutAmount();
                                SetRightCutAmountUI();
                                Common.Common.WriteMessage(true, thisFile, "Btn_LeftArchiveOpen_Click", (int)SystemErr.Err_None, Lang.T("加载历史档案") + global.systemParameter.RightProjName);
                                Common.Common.SaveProductData(false);
                            }
                        }

                    }

                    Btn_Property2_Click(null, null);
                    if (global.IsOnLine)
                    {
                        //如果是在线机 需要提醒将要变更入料轨道宽度
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请注意即将变更入料轨道宽度，请确认是否已清料!"), MessageButton.Yes, MessageLevel.None);
                        int err = 0;
                        CheckInTrack(ref err);
                        global.palletize.FeedLeanAgainst(false, ref err);
                    }

                    Common.Common.SaveSystemData();
                    MesHelper.LoadProdect();

                }
                catch { }
            }
            else
            { }
        }

        /// <summary>
        /// 检查入料轨道信号
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        private bool CheckInTrack(ref int err)
        {
            bool ret = true;
        START:
            uint io = 0;
            if (global.systemIO.Input.FeedingTrackInIo.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.FeedingTrackInIo.index, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (io == 1)
                {
                    err = (int)SystemErr.Err_Palletize_InTrack_Failed;// 出料取板真空吸附有料，请先手动取板。

                    MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("进料轨道检测有料"), MessageButton.YesNo);
                    Common.Common.WriteMessage(false, thisFile, "CheckInTrack", err, Lang.T("进料轨道检测有料"));
                    goto START;
                }
            }
            if (global.systemIO.Input.FeedingTrackInIo2.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.FeedingTrackInIo2.index, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (io == 1)
                {
                    err = (int)SystemErr.Err_Palletize_InTrack_Failed;// 出料取板真空吸附有料，请先手动取板。
                    MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("进料轨道检测有料"), MessageButton.YesNo);
                    Common.Common.WriteMessage(false, thisFile, "CheckInTrack", err, Lang.T("进料轨道检测有料"));
                    goto START;
                }
            }
            if (global.systemIO.Input.FeedingTrackOutIo.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.FeedingTrackOutIo.index, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (io == 1)
                {
                    err = (int)SystemErr.Err_Palletize_InTrack_Failed;// 出料取板真空吸附有料，请先手动取板。
                    MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("进料轨道检测有料"), MessageButton.YesNo);
                    Common.Common.WriteMessage(false, thisFile, "CheckInTrack", err, Lang.T("进料轨道检测有料"));
                    goto START;
                }
            }
            if (global.systemIO.Input.FeedingTrackOutIo2.enable)
            {
                ret = global.motion.GetInput(global.systemIO.Input.FeedingTrackOutIo2.index, ref io, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                if (io == 1)
                {
                    err = (int)SystemErr.Err_Palletize_InTrack_Failed;// 出料取板真空吸附有料，请先手动取板。
                    MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("进料轨道检测有料"), MessageButton.YesNo);
                    Common.Common.WriteMessage(false, thisFile, "CheckInTrack", err, Lang.T("进料轨道检测有料"));
                    goto START;
                }
            }
            return ret;
        }

        /// <summary>
        /// 另存新档
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_LeftArchiveSaveAs_Click(object sender, RoutedEventArgs e)
        {
            CustormFileDialog saveFileDialog = new CustormFileDialog(FileDlgType.SaveFileDlg);
            saveFileDialog.Filter = "Program Files (*.pro)|*.pro";
            saveFileDialog.InitialDirectory = global.Management.LeftProjPath;
            saveFileDialog.RestoreDirectory = true;
            if (global.curUserAccount.Rights == 1)
            {
                saveFileDialog.DisableDelete = true;
            }
            else
            {
                saveFileDialog.DisableDelete = false;
            }

            if (saveFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                try
                {
                    string localFilePath = saveFileDialog.FileName.ToString();
                    //获取文件名，不带路径
                    string fileNameWithSuffix = localFilePath.Substring(localFilePath.LastIndexOf("\\") + 1);
                    //去除文件后缀名
                    string fileNameWithoutSuffix = fileNameWithSuffix.Substring(0, fileNameWithSuffix.LastIndexOf("."));
                    //获取文件路径，不带文件名
                    string FilePath = localFilePath.Substring(0, localFilePath.LastIndexOf("\\"));
                    global.systemParameter.LeftProjPath = FilePath + "\\";
                    global.systemParameter.LeftProjName = fileNameWithoutSuffix + "-L.pro";
                    if (!Directory.Exists(global.systemParameter.LeftProjPath))
                    {
                        Directory.CreateDirectory(global.systemParameter.LeftProjPath);
                    }
                    Common.Common.SaveProductData(true);
                    this.LeftDataGrid.ItemsSource = global.leftParameter.dt.DefaultView;
                    this.LeftDataGrid.UpdateLayout();
                    Tb_Property4.Text = global.systemParameter.LeftProjName;
                    Lb_MW_LeftProductName.Content = global.systemParameter.LeftProjName;

                    if (global.systemParameter.LRConsistency && global.IsDoublePlat)
                    {
                        global.systemParameter.RightProjPath = FilePath + "-R\\";
                        global.systemParameter.RightProjName = fileNameWithoutSuffix + "-R.pro";
                        if (!Directory.Exists(global.systemParameter.RightProjPath))
                        {
                            Directory.CreateDirectory(global.systemParameter.RightProjPath);
                        }
                        Common.Common.SaveProductData(false);
                        this.RightDataGrid.ItemsSource = global.rightParameter.dt.DefaultView;
                        this.RightDataGrid.UpdateLayout();
                        Tb_Property8.Text = global.systemParameter.RightProjName;
                        Lb_MW_RightProductName.Content = global.systemParameter.RightProjName;
                    }


                    LeftArchivePopup.IsOpen = false;
                    Btn_Property2_Click(null, null);
                    Common.Common.WriteMessage(true, thisFile, "Btn_LeftArchiveSaveAs_Click", (int)SystemErr.Err_None, Lang.T("另存新档完成"));
                    Common.Common.SaveSystemData();
                    MesHelper.LoadProdect();
                }
                catch { }
            }
            else
            { }
        }
        /// <summary>
        /// 存档
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_LeftArchiveSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!Directory.Exists(global.systemParameter.LeftProjPath))
                {
                    Directory.CreateDirectory(global.systemParameter.LeftProjPath);
                }
                Common.Common.SaveProductData(true);
                this.LeftDataGrid.ItemsSource = global.leftParameter.dt.DefaultView;
                this.LeftDataGrid.UpdateLayout();
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("保存成功！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information);
                LeftArchivePopup.IsOpen = false;
                Common.Common.SaveSystemData();
                Btn_Property2_Click(null, null);
                Common.Common.WriteMessage(true, thisFile, "Btn_LeftArchiveSave_Click", (int)SystemErr.Err_None, Lang.T("存档完成"));
            }
            catch
            {
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("保存失败！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



        /// <summary>
        /// 右平台新建档案
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_RightArchiveNew_Click(object sender, RoutedEventArgs e)
        {
            bool flag = global.systemParameter.ScanOpenFile; ;
            string oldRFileName = string.Empty;
            CustormFileDialog saveFileDialog = new CustormFileDialog(FileDlgType.SaveFileDlg);
            saveFileDialog.Filter = "Program Files (*.pro)|*.pro";
            saveFileDialog.InitialDirectory = global.systemParameter.RightProjPath;
            saveFileDialog.RestoreDirectory = true;
            if (global.curUserAccount.Rights == 1)
            {
                saveFileDialog.DisableDelete = true;
            }
            else
            {
                saveFileDialog.DisableDelete = false;
            }
            if (saveFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                try
                {
                    //旧档备份
                    LRParam rParamCopy = new LRParam();
                    rParamCopy = global.rightParameter;
                    string localFilePath = saveFileDialog.FileName.ToString();
                    string fileNameWithSuffix = localFilePath.Substring(localFilePath.LastIndexOf("\\") + 1);
                    string fileNameWithoutSuffix = fileNameWithSuffix.Substring(0, fileNameWithSuffix.LastIndexOf("."));
                    string FilePath = localFilePath.Substring(0, localFilePath.LastIndexOf("\\"));
                    global.systemParameter.RightProjPath = FilePath + "\\";
                    global.systemParameter.RightProjName = fileNameWithoutSuffix + "-R.pro";
                    if (!Directory.Exists(global.systemParameter.RightProjPath))
                    {
                        Directory.CreateDirectory(global.systemParameter.RightProjPath);
                    }
                    global.rightParameter = new LRParam();

                    this.RightDataGrid.ItemsSource = global.rightParameter.dt.DefaultView;
                    this.RightDataGrid.UpdateLayout();

                    string oldfile = global.systemParameter.RightProjName;
                    if (flag)
                    {
                        oldRFileName = global.systemParameter.RightProjName;
                    }
                    Tb_Property8.Text = global.systemParameter.RightProjName;
                    Lb_MW_RightProductName.Content = global.systemParameter.RightProjName;

                    global.rightParameter.CumulativeProduction = 0;
                    Lb_MW_RightCumulativeProduction.Content = global.rightParameter.CumulativeProduction.ToString();
                    global.rightParameter.BatchYield = 0;
                    Lb_MW_RightBatchYield.Content = global.rightParameter.BatchYield.ToString();
                    global.rightParameter.AverageWorkHours = 0;
                    Lb_MW_RightAverageWorkHours.Content = global.rightParameter.AverageWorkHours.ToString();
                    global.rightParameter.PieceTime = 0;
                    Lb_MW_RightPieceTime.Content = global.rightParameter.PieceTime.ToString();
                    global.rightParameter.CutAmountAll = true;
                    Cb_RightAll.IsChecked = true;
                    global.rightParameter.CameraFocalDistance = global.systemParameter.RightDefaultFocusPosition;
                    Cb_RightFoolProofParaPosition.IsChecked = global.rightParameter.FoolProofParaPosition;
                    global.rightParameter.CutterDiameter = 1;
                    SetRightCutAmount();
                    SetRightCutAmountUI();
                    global.rightParameter.WorkingHeight = 25;
                    global.rightParameter.WorkingHeight2 = 25;
                    global.rightParameter.markType = MarkSearchType.Template_Circle;
                    global.rightParameter.RestrictedArea = 200;
                    global.rightParameter.MatchedFilter = 0;
                    global.rightParameter.TemplateFiltering = 0;
                    global.rightParameter.AutomaticThreshold = true;
                    global.rightParameter.Number = 1;
                    Common.Common.SaveProductData(false);
                    RightArchivePopup.IsOpen = false;

                    // ============
                    if (flag)
                    {
                        string rightFullPath = System.IO.Path.Combine(global.systemParameter.RightProjPath, global.systemParameter.RightProjName);
                        var scanCodeWindow = new ScanCodeBind(false, rightFullPath);
                        scanCodeWindow.ShowDialog();
                        if (!string.IsNullOrEmpty(scanCodeWindow.NewFileName))
                        {
                            global.systemParameter.RightProjName = scanCodeWindow.NewFileName;
                            Lb_MW_RightProductName.Content = global.systemParameter.RightProjName;
                            Common.Common.SaveProductData(false);
                        }
                    }
                    Common.Common.SaveSystemData();
                    Btn_Property6_Click(null, null);
                    MesHelper.LoadProdect();
                    Common.Common.WriteMessage(true, thisFile, "Btn_RightArchiveNew_Click", (int)SystemErr.Err_None, Lang.T("开新档案") + global.systemParameter.RightProjName);
                }
                catch { }
            }
            else
            { }
        }

        /// <summary>
        ///右平台开旧档
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_RightArchiveOpen_Click(object sender, RoutedEventArgs e)
        {
            CustormFileDialog openFileDialog = new CustormFileDialog(FileDlgType.OpenFileDlg);
            openFileDialog.Filter = "Program Files (*.pro)|*.pro";
            openFileDialog.InitialDirectory = global.systemParameter.RightProjPath;
            openFileDialog.RestoreDirectory = true;
            if (global.curUserAccount.Rights == 1)
            {
                openFileDialog.DisableDelete = true;
            }
            else
            {
                openFileDialog.DisableDelete = false;
            }
            if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                try
                {
                    //LRParam lParamCopy = new LRParam();
                    //lParamCopy = global.leftParameter;
                    LRParam rParamCopy = new LRParam();
                    rParamCopy = global.rightParameter;
                    string projPath = global.systemParameter.RightProjPath;
                    string projName = global.systemParameter.RightProjName;
                    string localFilePath = openFileDialog.FileName.ToString();
                    //获取文件名，不带路径
                    string fileNameWithSuffix = localFilePath.Substring(localFilePath.LastIndexOf("\\") + 1);
                    //去除文件后缀名
                    string fileNameWithoutSuffix = fileNameWithSuffix.Substring(0, fileNameWithSuffix.LastIndexOf("."));
                    //获取文件路径，不带文件名
                    string FilePath = localFilePath.Substring(0, localFilePath.LastIndexOf("\\"));
                    global.systemParameter.RightProjPath = FilePath + "\\";
                    global.systemParameter.RightProjName = fileNameWithoutSuffix + ".pro";
                    if (!Common.Common.CheckProductName(false))
                    {
                        global.systemParameter.RightProjPath = projPath;
                        global.systemParameter.RightProjName = projName;
                        Common.Common.WriteMessage(false, thisFile, "Btn_RightArchiveOpen_Click", (int)SystemErr.Err_System_LoadProject_Failed, DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("档案加载有误,请确认档案名称和文件是否存在！"));
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案加载有误,请确认档案名称和文件是否存在！"), MessageButton.YesNo, MessageLevel.Warn);
                        return;
                    }
                    BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.RightProjPath, global.systemParameter.RightProjName);
                    global.rightParameter = BinaryFormatterClass.Deserialize() as LRParam;
                    if (global.rightParameter == null)
                        global.rightParameter = new LRParam();

                    if (global.rightParameter.CutterDiameter==0 && global.systemParameter.spindlesType != SpindlesType.Saw
                        && global.systemParameter.spindlesType != SpindlesType.DoubleSaw)
                    {
                        var dlg = new MillDiameterDialog2(global.rightParameter.CutterDiameter);
                        dlg.Owner = this;
                        var ret = dlg.ShowDialog();

                        if (ret == true && dlg.IsConfirmed)
                        {
                            global.rightParameter.CutterDiameter = (float)dlg.ResultDiameter.Value;
                            
                        }
                        else
                        {
                            global.rightParameter = rParamCopy;
                            string msg = Lang.T("已取消操作，铣刀直径未同步修改");
                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(msg);
                            global.systemParameter.RightProjPath = projPath;
                            global.systemParameter.RightProjName = projName;
                            return;
                        }
                    }

                    AdaptDt(global.rightParameter.dt);
                    //if (global.rightParameter.dt.Columns.Count <= 17)
                    //{
                    //    DataColumn column = new DataColumn("EdgeOffset", typeof(bool));
                    //    column.DefaultValue = false;
                    //    global.rightParameter.dt.Columns.Add(column);


                    //}
                    this.RightDataGrid.ItemsSource = global.rightParameter.dt.DefaultView;
                    this.RightDataGrid.UpdateLayout();
                    Tb_Property8.Text = global.systemParameter.RightProjName;
                    Lb_MW_RightProductName.Content = global.systemParameter.RightProjName;
                    Cb_RightFoolProofParaPosition.IsChecked = global.rightParameter.FoolProofParaPosition;
                    SetRightCutAmount();
                    SetRightCutAmountUI();
                    SetRightInfoUI();
                    RightArchivePopup.IsOpen = false;

                    Btn_Property6_Click(null, null);
                    Common.Common.WriteMessage(true, thisFile, "Btn_RightArchiveOpen_Click", (int)SystemErr.Err_None, Lang.T("加载历史档案") + global.systemParameter.RightProjName);
                    //这里待完善
                    Common.Common.SaveProductData(false);
                    Common.Common.SaveSystemData();
                    if (global.IsOnLine)
                    {
                        //如果是在线机 需要提醒将要变更入料轨道宽度
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请注意即将变更入料轨道宽度，请确认是否已清料!"), MessageButton.Yes, MessageLevel.None);
                        int err = 0;
                        CheckInTrack(ref err);
                        global.palletize.FeedLeanAgainst(false, ref err);
                    }
                    MesHelper.LoadProdect();
                }
                catch { }
            }
            else
            { }
        }
        /// <summary>
        /// 另存新档
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_RightArchiveSaveAs_Click(object sender, RoutedEventArgs e)
        {
            CustormFileDialog saveFileDialog = new CustormFileDialog(FileDlgType.SaveFileDlg);
            saveFileDialog.Filter = "Program Files (*.pro)|*.pro";
            saveFileDialog.InitialDirectory = global.Management.RightProjPath;
            saveFileDialog.RestoreDirectory = true;
            if (global.curUserAccount.Rights == 1)
            {
                saveFileDialog.DisableDelete = true;
            }
            else
            {
                saveFileDialog.DisableDelete = false;
            }
            if (saveFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                try
                {
                    string localFilePath = saveFileDialog.FileName.ToString();
                    //获取文件名，不带路径
                    string fileNameWithSuffix = localFilePath.Substring(localFilePath.LastIndexOf("\\") + 1);
                    //去除文件后缀名
                    string fileNameWithoutSuffix = fileNameWithSuffix.Substring(0, fileNameWithSuffix.LastIndexOf("."));
                    //获取文件路径，不带文件名
                    string FilePath = localFilePath.Substring(0, localFilePath.LastIndexOf("\\"));
                    global.systemParameter.RightProjPath = FilePath;
                    global.systemParameter.RightProjName = fileNameWithoutSuffix + "-R.pro";
                    if (!Directory.Exists(global.systemParameter.RightProjPath))
                    {
                        Directory.CreateDirectory(global.systemParameter.RightProjPath);
                    }
                    Common.Common.SaveProductData(false);
                    this.RightDataGrid.ItemsSource = global.rightParameter.dt.DefaultView;
                    this.RightDataGrid.UpdateLayout();
                    Tb_Property8.Text = global.systemParameter.RightProjName;
                    Lb_MW_RightProductName.Content = global.systemParameter.RightProjName;
                    RightArchivePopup.IsOpen = false;
                    Btn_Property6_Click(null, null);
                    Common.Common.WriteMessage(true, thisFile, "Btn_RightArchiveSaveAs_Click", (int)SystemErr.Err_None, Lang.T("另存新档") + global.systemParameter.RightProjName);
                    Common.Common.SaveSystemData();
                    MesHelper.LoadProdect();
                }
                catch { }
            }
            else
            { }
        }

        /// <summary>
        /// 存档
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_RightArchiveSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!Directory.Exists(global.systemParameter.RightProjPath + global.systemParameter.RightProjName))
                {
                    Directory.CreateDirectory(global.systemParameter.RightProjPath);
                }
                Common.Common.SaveProductData(false);
                this.RightDataGrid.ItemsSource = global.rightParameter.dt.DefaultView;
                this.RightDataGrid.UpdateLayout();
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("保存成功！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information);
                RightArchivePopup.IsOpen = false;
                Common.Common.SaveSystemData();
                Btn_Property6_Click(null, null);
                Common.Common.WriteMessage(true, thisFile, "Btn_RightArchiveSave_Click", (int)SystemErr.Err_None, Lang.T("存档完成"));
            }
            catch
            {
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("保存失败！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SetLeftInfoUI()
        {
            Lb_MW_LeftCumulativeProduction.Content = global.leftParameter.CumulativeProduction.ToString();
            Lb_MW_LeftBatchYield.Content = global.leftParameter.BatchYield.ToString();
            Lb_MW_LeftAverageWorkHours.Content = global.leftParameter.AverageWorkHours.ToString();
            Lb_MW_LeftPieceTime.Content = global.leftParameter.PieceTime.ToString();
        }

        private void SetRightInfoUI()
        {
            Lb_MW_RightCumulativeProduction.Content = global.rightParameter.CumulativeProduction.ToString();
            Lb_MW_RightBatchYield.Content = global.rightParameter.BatchYield.ToString();
            Lb_MW_RightAverageWorkHours.Content = global.rightParameter.AverageWorkHours.ToString();
            Lb_MW_RightPieceTime.Content = global.rightParameter.PieceTime.ToString();
        }

        int Property6Status = 1;
        private void Btn_Property6_Click(object sender, RoutedEventArgs e)
        {
            Btn_Property6.Focusable = false;
            if (Property6Status == 1)
            {
                Property6Status = 2;
                Btn_Property6.Style = FindResource("ButtonStyle43") as Style;
                RightArchivePopup.VerticalOffset = -RightArchivePopupGrid.Height / 2;
                RightArchivePopup.HorizontalOffset = (this.Width - CViewW.Width.Value - 20) * 4 / 11;
                RightArchivePopup.IsOpen = true;
            }
            else
            {
                Property6Status = 1;
                Btn_Property6.Style = FindResource("ButtonStyle12") as Style;
                RightArchivePopup.IsOpen = false;
                InitMainUI();
            }
            if (!global.systemParameter.ScanOpenFile)
            {
                Btn_LeftOpenFile.Visibility = Visibility.Hidden;
                Btn_RightOpenFile.Visibility = Visibility.Hidden;
            }
        }

        //public static int Function2Status = 1;
        private void Btn_Function2_Click(object sender, RoutedEventArgs e)
        {
            Common.Common.CloseAllPopups();
            ShowCarmer();

            CutterFixturePage cfp = new CutterFixturePage();
            cfp.RefreshDataGridFun += new CutterFixturePage.RefreshDataGridHandler(RefreshDataGridFun1);
            InfoTable.Visibility = Visibility.Hidden;
            InfopageContainer.Visibility = Visibility.Visible;
            //cfp.Margin = new Thickness(50, 50, 0, 0);
            InfopageContainer.Content = cfp;
            Common.Common.CloseAllPopups();
        }

        public void SetFunction2Style(string style)
        {
            Btn_Function2.Style = FindResource(style) as Style;
        }

        private void Btn_Function5_Click(object sender, RoutedEventArgs e)
        {
            Common.Common.CloseAllPopups();
            Common.Common.WriteMessage(true, thisFile, "Btn_Function5_Click", (int)SystemErr.Err_None, DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("模拟"));
            ShowCarmer();

            InfoTable.Visibility = Visibility.Hidden;
            InfopageContainer.Visibility = Visibility.Visible;

            SimulatedPage SpPage = new SimulatedPage();
            InfopageContainer.Content = SpPage;
            SpPage.RefreshDataGridFun += new SimulatedPage.RefreshDataGridHandler(RefreshDataGridFun);
            Common.Common.CloseAllPopups();
        }

        public int RunStatus = 1;
        public void Btn_Start_Click(object sender, RoutedEventArgs e)
        {
            global.IsBtnStart = true;
            MoErr = 0;
            global.IsNotResetChief = false;
            if (global.Machine.WindowAlive()) return;
            if (global.systemParameter.ScanCodeType == Seprays.Apparatus.ScannerType.USB && (global.leftParameter.EnableScan || global.rightParameter.EnableScan))
            {
                Tb_MesScanCode.Visibility = Visibility.Visible;
                Tb_MesScanCode.Clear();
                Tb_MesScanCode.Focus();
            }
            else
            {
                Tb_MesScanCode.Visibility = Visibility.Hidden;
            }
            Common.Common.SwitchExtramanAlarm(false, ref MoErr);
            //安全门上锁
            Common.Common.SwitchSafeDoorLock(true, ref MoErr);
            if (global.IsPause)
            {
                MoErr = 0;


                global.Machine.MachineResume(ref MoErr);
                if (global.FeedAllow)
                {
                    global.FeedAllow = false;
                    global.palletize.FeedAllowance(true, ref MoErr);
                }
                Common.Common.LightingControlAndBuzzer(false, true, false, 1, ref MoErr);
                global.Exception = false;
                global.IsStarted = false;
                global.IsBtnStart = false;
            }
            else
            {
                if (global.Machine.currMachineState == MachineState.STANDBY)
                {
                    try
                    {
                        global.Exception = false;
                        string sPrecipitron = (bool)Cb_AutoPrecipitron.IsChecked || (bool)Cb_ForcePrecipitron.IsChecked ? "" : Lang.T("集尘机未勾选");
                        string sLeftVisionParaPosition = (bool)Cb_LeftVisionParaPosition.IsChecked ? "" : Lang.T("左对位未勾选");
                        string sRightVisionParaPosition = (bool)Cb_RightVisionParaPosition.IsChecked ? "" : Lang.T("右对位未勾选");
                        string sDoorTestClose = global.systemParameter.DoorTestClose ? Lang.T("安全门检知关闭已勾选") : "";
                        string sLightTestClose = global.systemParameter.LightTestClose ? Lang.T("安全光栅检知关闭已勾选") : "";
                        Common.Common.LightingControlAndBuzzer(false, true, false, 1, ref MoErr);
                        MessageResult result = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("设备即将启动，以下参数请确认") + "\r\n" +
                         sPrecipitron + "\r\n" +
                         sLeftVisionParaPosition + "\r\n" +
                         sRightVisionParaPosition + "\r\n" +
                         sDoorTestClose + "\r\n" +
                         sLightTestClose, MessageButton.YesNo, MessageLevel.None);
                        Common.Common.WriteMessage(true, thisFile, "Btn_Start_Click", (int)SystemErr.Err_None, Lang.T("设备即将启动，以下参数请确认") + "\r\n" +
                            sPrecipitron + "\r\n" +
                            sLeftVisionParaPosition + "\r\n" +
                            sRightVisionParaPosition + "\r\n" +
                            sDoorTestClose + "\r\n" +
                            sLightTestClose + "\r\n");

                        if (result.Type == ResultType.No)
                        {
                            global.IsBtnStart = false;
                            //安全门开锁
                            Common.Common.SwitchSafeDoorLock(false, ref MoErr);
                            Common.Common.LightingControlAndBuzzer(true, false, false, 1, ref MoErr);
                            return;
                        }

                        string tip = Lang.T("同时请检查设备内部是否已清料!");

                        if (global.systemParameter.spindlesType != SpindlesType.Saw && global.systemParameter.spindlesType != SpindlesType.DoubleSaw)
                        {
                            tip = Lang.T("以下铣刀直径参数请确认:") + "\r\n" +
                                Lang.T("左档案铣刀直径(mm):") + global.leftParameter.CutterDiameter.ToString("f2") + "\r\n" +
                            Lang.T("右档案铣刀直径(mm):") + global.rightParameter.CutterDiameter.ToString("f2") + "\r\n" +
                            Lang.T("当前运行铣刀直径(mm):") + global.systemParameter.CutterDiameter.ToString("f2") + "\r\n" +
                            Lang.T("同时请检查设备内部是否已清料!");
                        }

                        result = Seprays.Core.Control.MessageWindow.ShowDialog(tip, MessageButton.YesNo, MessageLevel.None);
                        Common.Common.WriteMessage(true, thisFile, "Btn_Start_Click", (int)SystemErr.Err_None, tip + result.Type.ToString());
                        if (result.Type == ResultType.No)
                        {
                            global.IsBtnStart = false;
                            //安全门开锁
                            Common.Common.SwitchSafeDoorLock(false, ref MoErr);
                            return;
                        }
                        cameraPage.canvas.IsEnabled = false;
                        global.IsHome = false;
                        global.ForcedStop = false;
                        global.SysArmStop = false;
                        if (Seprays.MES.Tools.Utils.getIniFile("BaseSetting_AllMes", "IsOpen") == "1")
                        {
                            //string tempPath = Seprays.MES.Tools.Utils.getIniFile("MesSetting_DaShi", "FolderPath_UpstreamMachine");
                            //Seprays.MES.Tools.MesLogger.Info($"获取到的路径为{tempPath}");
                            //Seprays.MES.DASHICHUANGXIN_ShenZhen.MesFunc.ClearFilesByExtension(tempPath);
                            MesHelper.UploadEquipmentState(0);
                            MesHelper.UploadEquipmentState(1);
                        }
                        if (global.motion.Handle == (IntPtr)0)
                        {
                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("运动控制器通讯失败"));
                            global.IsBtnStart = false;
                            return;
                        }
                        //退出权限登录
                        if (global.systemParameter.EnablePermission && LOGIN)
                        {
                            //退出权限登录
                            LOGIN = false;
                            string dateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            string info = global.curUserAccount.UserName + Lang.T("登出：") + global.curUserAccount.Grade;
                            if (global.IndexLanguage == 1)
                                info = global.curUserAccount.UserName + Lang.T("登出：") + SetLoginWindow.ChangeGrade2English(global.curUserAccount.Grade);
                            else
                                info = global.curUserAccount.UserName + Lang.T("登出：") + global.curUserAccount.Grade;

                            bool ret = global.store.LoginRecord(dateTime, info);
                        }

                        if (!global.systemParameter.ManualMode && global.systemParameter.spindlesType != SpindlesType.Saw && global.systemParameter.spindlesType != SpindlesType.DoubleSaw)
                        {
                            if (Math.Abs(global.leftParameter.CutterDiameter - global.rightParameter.CutterDiameter) > 1e-5 ||
                                Math.Abs(global.systemParameter.CutterDiameter - global.leftParameter.CutterDiameter) > 1e-5||
                                Math.Abs(global.systemParameter.CutterDiameter - global.rightParameter.CutterDiameter) > 1e-5)
                            {
                                MessageResult result2 = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("警告：左右档案及运行时铣刀直径不匹配，无法启动设备，请确认"), MessageButton.Yes, MessageLevel.None);
                                Common.Common.WriteMessage(false, thisFile, "Btn_Start_Click", (int)SystemErr.Err_None, Lang.T("警告：左右档案及运行时铣刀直径不匹配，无法启动设备，请确认"));
                                global.IsBtnStart = false;
                                //安全门开锁
                                Common.Common.SwitchSafeDoorLock(false, ref MoErr);
                                return;
                            }
                        }

                        global.Machine.SetMachineState(MachineState.STARTING);
                        global.IsStarted = false;
                        cameraPage.SetrectVisiblity(false);
                        cameraPage.Setrect1Visiblity(false);
                        ShowCarmer();
                        Common.Common.WriteMessage(true, thisFile, "Btn_Start_Click", (int)SystemErr.Err_None, Lang.T("-->操作:-->正在运行"));

                        Thread thread = new Thread(() =>
                        {
                            int err = 0;
                            if (!global.Machine.Start(ref err))
                            {
                                System.Windows.Application.Current.Dispatcher.InvokeAsync(new Action(() =>
                                {
                                    MainWindow.mainWindow.ShowMainMenu();
                                    if (!global.IsEmerg)
                                    {
                                        global.Machine.SetMachineState(MachineState.STANDBY);
                                        Common.Common.WriteMessage(true, thisFile, "Btn_Start_Click", (int)SystemErr.Err_START_STATE, Common.Common.GetErrDescription(err));

                                    }
                                    global.IsStart = false;
                                }));
                                //安全门开锁
                                Common.Common.SwitchSafeDoorLock(false, ref MoErr);
                            }
                            //MainControlEnable();
                        });
                        thread.IsBackground = true;
                        thread.Start();

                    }
                    catch (Exception ex)
                    {
                        //安全门开锁
                        Common.Common.SwitchSafeDoorLock(false, ref MoErr);
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("开始切割异常，异常原因：") + ex.Message, MessageButton.YesNo, MessageLevel.Warn);
                    }
                }
            }

        }

        public void Btn_Stop_Click(object sender, RoutedEventArgs e)
        {
            //this.Dispatcher.BeginInvoke(new Action(() =>
            //读取安全门状态
            int err = 0;
            int sigType = 0;
            bool open = true;
            //安全门
            global.Machine.GetSafeDoorState(ref open, ref sigType, ref err);
            if (open)
            {
                MessageResult SafeDoor = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("安全门处于打开状态，请确认是否继续停止!"), MessageButton.YesNo, MessageLevel.Warn);
                if(SafeDoor.Type == ResultType.No)
                {
                    return;
                }
            }

            // {
            if (global.Machine.WindowAlive()) return;
            if (global.RCut == null)
            {
                if (global.LCut.CutState == Seprays.Cutting.Interface.CutTaskState.CHANGING ||
                    global.LCut.CutState == Seprays.Cutting.Interface.CutTaskState.CHANGSTART)
                {
                    return;
                }
            }
            else
            {
                if (global.LCut.CutState == Seprays.Cutting.Interface.CutTaskState.CHANGING ||
                    global.LCut.CutState == Seprays.Cutting.Interface.CutTaskState.CHANGSTART ||
                    global.RCut.CutState == Seprays.Cutting.Interface.CutTaskState.CHANGING ||
                    global.RCut.CutState == Seprays.Cutting.Interface.CutTaskState.CHANGSTART)
                {
                    return;
                }
            }

            if (global.isStoping)
            {
                if (global.IsPause)
                {
                    global.motion.StopAll(ref err, 2);
                    global.ForcedStop = true;
                    //global.Machine.MachineResume(ref MoErr);
                    //Common.Common.LightingControlAndBuzzer(false, true, false, 1, ref MoErr);
                    ////global.Machine.Stop(ref MoErr);
                    return;
                }
            }
            else
            {
                if (global.SysArmStop)
                {
                    global.ForcedStop = true;
                }
                else
                {
                    global.ForcedStop = false;
                }

            }
  
            global.Machine.Stop(ref err);
            global.IsBtnStart = false;
            Common.Common.LightingControlAndBuzzer(true, false, false, 1, ref MoErr);
            Common.Common.WriteMessage(true, thisFile, "Btn_Stop_Click", (int)SystemErr.Err_None, Lang.T("-->操作:-->停止运行"));
            //}));
        }

        public void Btn_Pause_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            Btn_Pause.Focusable = false;
            if (global.Machine.WindowAlive()) return;
            if (global.RCut == null)
            {
                if (global.LCut.CutState == Seprays.Cutting.Interface.CutTaskState.CHANGING ||
                    global.LCut.CutState == Seprays.Cutting.Interface.CutTaskState.CHANGSTART)
                {
                    return;
                }
            }
            else
            {
                if (global.LCut.CutState == Seprays.Cutting.Interface.CutTaskState.CHANGING ||
                    global.LCut.CutState == Seprays.Cutting.Interface.CutTaskState.CHANGSTART ||
                    global.RCut.CutState == Seprays.Cutting.Interface.CutTaskState.CHANGING ||
                    global.RCut.CutState == Seprays.Cutting.Interface.CutTaskState.CHANGSTART)
                {
                    return;
                }
            }


            //if (global.motion.IsPause)
            //{
            //    global.Machine.MachineResume(ref err);
            //    Common.Common.WriteMessage(true, thisFile, "Btn_Pause_Click", (int)SystemErr.Err_None, System.Windows.Application.Current.Resources["CANCEL_PAUSE"] as string);
            //}
            //else
            //{

            global.Machine.MachinePause(Machine.MachineSigType.PAUSE, (int)SystemErr.Err_Pause, ref err);
            Common.Common.WriteMessage(true, thisFile, "Btn_Pause_Click", (int)SystemErr.Err_None, Lang.T("-->操作:-->暂停运行"));
            global.IsBtnStart = false;
            //}
            //MainControlEnable();
            //if (global.isStoping)
            //{
            //    Btn_Stop.IsEnabled = true;
            //}
        }

        public void RefreshDataGridPos(int PlatIndex, int PathIndex, int ColIndex)
        {
            if(PathIndex <0)
            {
                PathIndex = 0;
            }
            try
            {
                if (PlatIndex == 1)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        LeftDataGrid.SelectedCells.Clear();
                        if (LeftDataGrid.Items.Count == 0 || LeftDataGrid.Items.Count - 1 < PathIndex) return;
                        LeftDataGrid.CurrentCell = new DataGridCellInfo(LeftDataGrid.Items[PathIndex], LeftDataGrid.Columns[ColIndex]);
                        DataGridCellInfo CurrentCell1 = new DataGridCellInfo(LeftDataGrid.Items[PathIndex], LeftDataGrid.Columns[ColIndex + 1]);
                        LeftDataGrid.SelectedCells.Add(LeftDataGrid.CurrentCell);
                        LeftDataGrid.SelectedCells.Add(CurrentCell1);
                        for (int i = 0; i < LeftDataGrid.Items.Count; i++)
                        {
                            if (i == PathIndex)
                            {
                                var row = LeftDataGrid.ItemContainerGenerator.ContainerFromItem(LeftDataGrid.Items[PathIndex]) as DataGridRow;
                                if (row != null)
                                    row.Background = new SolidColorBrush(Colors.Yellow);
                            }
                            else
                            {
                                var row = LeftDataGrid.ItemContainerGenerator.ContainerFromItem(LeftDataGrid.Items[i]) as DataGridRow;
                                if (row != null)
                                    row.Background = new SolidColorBrush(Colors.White);
                            }
                        }
                        this.LeftDataGrid.ScrollIntoView(LeftDataGrid.Items[PathIndex]);
                    }));
                }
                else if (PlatIndex == 2)
                {
                    this.Dispatcher.BeginInvoke (new Action(() =>
                    {
                        RightDataGrid.SelectedCells.Clear();
                        if (RightDataGrid.Items.Count == 0 || RightDataGrid.Items.Count - 1 < PathIndex) return;
                        RightDataGrid.CurrentCell = new DataGridCellInfo(RightDataGrid.Items[PathIndex], RightDataGrid.Columns[ColIndex]);
                        DataGridCellInfo CurrentCell1 = new DataGridCellInfo(RightDataGrid.Items[PathIndex], RightDataGrid.Columns[ColIndex + 1]);
                        RightDataGrid.SelectedCells.Add(RightDataGrid.CurrentCell);
                        RightDataGrid.SelectedCells.Add(CurrentCell1);
                        for (int i = 0; i < RightDataGrid.Items.Count; i++)
                        {
                            if (i == PathIndex)
                            {
                                var row = RightDataGrid.ItemContainerGenerator.ContainerFromItem(RightDataGrid.Items[PathIndex]) as DataGridRow;
                                if (row != null)
                                    row.Background = new SolidColorBrush(Colors.Yellow);
                            }
                            else
                            {
                                var row = RightDataGrid.ItemContainerGenerator.ContainerFromItem(RightDataGrid.Items[i]) as DataGridRow;
                                if (row != null)
                                    row.Background = new SolidColorBrush(Colors.White);
                            }
                        }
                        this.RightDataGrid.ScrollIntoView(RightDataGrid.Items[PathIndex]);
                    }));
                }
            }
            catch { }
        }

        public void MainControlEnable()
        {
            bool reset = true;
            bool start = false;
            bool stop = false;
            bool pause = false;
            bool norm = false;
            bool param = false;
            //根据设备状态变更界面

            //登录状态 
            //20260409
            bool[] Enable = new bool[20] { true, false, false, false, false, false, false, param, reset, start, stop, pause, norm, false, false, false, false, false, false, false };
            //  bool[] Enable = new bool[15] { true, true, true, true, true, true, true, param, reset, start, stop, pause, norm, true, true };

            //待命中 未复归 运行中 暂停 急停 
            if (global.Machine.currMachineState == MachineState.IDEL || global.Machine.currMachineState == MachineState.EMERG)
            {
                reset = true; start = false; stop = false; pause = false; norm = false; param = false;
                Enable = new bool[20] { true, false, false, false, false, false, false, param, reset, start, stop, pause, norm, false, false, false, false, false, false, false };
            }
            else if (global.Machine.currMachineState == MachineState.STANDBY)
            {
                reset = true; start = true; stop = false; pause = false; norm = true; param = false;
                Enable = new bool[20] { true, false, false, false, false, false, false, param, reset, start, stop, pause, norm, false, false, false, false, false, false, false };

            }
            else if (global.Machine.currMachineState == MachineState.STARTING)
            {
                reset = true; start = false; stop = false; pause = false; norm = true; param = true;
                Enable = new bool[20] { true, false, false, false, false, false, false, param, reset, start, stop, pause, norm, false, false, false, false, false, false, false };

            }
            else if (global.Machine.currMachineState == MachineState.RUN)
            {
                reset = true; start = false; stop = true; pause = true; norm = true; param = true;
                Enable = new bool[20] { true, false, false, false, false, false, false, param, reset, start, stop, pause, norm, false, false, false, false, false, false, false };

            }
            else if (global.Machine.currMachineState == MachineState.STOPPING)
            {
                reset = true; start = false; stop = false; pause = true; norm = true; param = true;
                Enable = new bool[20] { true, false, false, false, false, false, false, param, reset, start, stop, pause, norm, false, false, false, false, false, false, false };

            }
            else if (global.Machine.currMachineState == MachineState.PAUSE)
            {
                //暂停状态需要多判断
                reset = true; start = true; stop = false; pause = false; norm = true; param = false;
                if (global.IsStart)
                {
                    stop = true;
                }
                Enable = new bool[20] { true, false, false, false, false, false, false, param, reset, start, stop, pause, norm, false, false, false, false, false, false, false };
            }
            else if (global.Machine.currMachineState == MachineState.EMERG)
            {
                //暂停状态需要多判断
                reset = true; start = false; stop = false; pause = false; norm = true; param = true;
                Enable = new bool[20] { true, false, false, false, false, false, false, param, reset, start, stop, pause, norm, false, false, false, false, false, false, false };
            }

            if (LOGIN && global.Machine.currMachineState != MachineState.EMERG)
            {
                bool Property = global.curUserAccount.Right10;
                bool Property1 = global.curUserAccount.Right11;

                bool Precipitron = global.curUserAccount.Right21;
                bool IonWind = global.curUserAccount.Right22;
                bool ElectrostaticEliminator = global.curUserAccount.Right23;
                bool VisionParaPosition = global.curUserAccount.Right24;
                bool FoolProofParaPosition = global.curUserAccount.Right25;
                if (RESET)
                {
                    if (global.Machine.currMachineState != MachineState.STANDBY)
                    {
                        Property = false;
                        Property1 = false;

                        Precipitron = false;
                        IonWind = false;
                        ElectrostaticEliminator = false;
                        VisionParaPosition = false;
                        FoolProofParaPosition = false;
                    }
                    if (global.Machine.currMachineState == MachineState.OPERATE)
                    {
                        start = false;
                        stop = false;
                        pause = false;
                    }
                    norm = true;
                    Enable = new bool[20] { true, global.curUserAccount.Right1, global.curUserAccount.Right2, global.curUserAccount.Right3, global.curUserAccount.Right4, global.curUserAccount.Right5, global.curUserAccount.Right6,global.curUserAccount.Right7,
                    reset,start, stop, pause, global.curUserAccount.Right8, Property, Property1,Precipitron, IonWind,ElectrostaticEliminator,VisionParaPosition,FoolProofParaPosition};
                }
                else
                {
                    Enable = new bool[20] { true, false, false, false, false, false, false, global.curUserAccount.Right7, reset, start, stop, pause, norm, false, false, false, false, false, false, false };
                    // 20260409 //  Enable = new bool[15] { true, true, true, true, true, true, true, global.curUserAccount.Right7, reset, start, stop, pause, norm, true, true };
                }
            }

            Dispatcher.BeginInvoke(new Action(() =>
            {
                //权限
                Btn_Function1.IsEnabled = Enable[0];
                //刀具
                Btn_Function2.IsEnabled = Enable[1];
                //对位
                Btn_Function3.IsEnabled = Enable[2];
                //程式
                Btn_Function4.IsEnabled = Enable[3];
                //模拟
                Btn_Function5.IsEnabled = Enable[4];
                //作业高度
                Btn_Function6.IsEnabled = Enable[5];
                //中心校正
                Btn_Function7.IsEnabled = Enable[6];
                //参数
                Btn_Function8.IsEnabled = Enable[7];
                //复位
                Btn_Function9.IsEnabled = Enable[8];
                //移载

                Btn_Function10.IsEnabled = Enable[6];
                //启动
                Btn_Start.IsEnabled = Enable[9];
                //停止
                Btn_Stop.IsEnabled = Enable[10];
                //暂停
                Btn_Pause.IsEnabled = Enable[11];
                //安全门解锁：仅非运行/非启动中/非停止中状态允许解锁
                Btn_Lock.IsEnabled = global.Machine.currMachineState != MachineState.RUN
                    && global.Machine.currMachineState != MachineState.STARTING
                    && global.Machine.currMachineState != MachineState.STOPPING;
                //检视显示整板扫描图
                DisplayScanImg.IsEnabled = Enable[12];
                //双程式双台板
                Rb_DoubleProgramDoublePlatform.IsEnabled = Enable[12];
                //单程式双台板
                Rb_SingleProgramDoublePlatform.IsEnabled = Enable[12];
                //左档案
                Btn_Property2.IsEnabled = Enable[13];
                //右档案
                Btn_Property6.IsEnabled = Enable[13];
                //切割笔数
                Btn_Property1.IsEnabled = Enable[14];
                //切割笔数
                Btn_Property5.IsEnabled = Enable[14];


                //自动集尘
                Cb_AutoPrecipitron.IsEnabled = Enable[15];
                //强制集尘机
                Cb_ForcePrecipitron.IsEnabled = Enable[15];
                //左离子风
                Cb_IonWind1.IsEnabled = Enable[16];
                //右离子风
                Cb_IonWind2.IsEnabled = Enable[16];
                //静电消除器
                Cb_ElectrostaticEliminator.IsEnabled = Enable[17];
                //左视觉对位
                Cb_LeftVisionParaPosition.IsEnabled = Enable[18];
                //右视觉对位
                Cb_RightVisionParaPosition.IsEnabled = Enable[18];
                //左防呆对位
                Cb_LeftFoolProofParaPosition.IsEnabled = Enable[19];
                //右防呆对位
                Cb_RightFoolProofParaPosition.IsEnabled = Enable[19];
            }));
        }

        public void MainControlEnable37(bool Enable)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                Btn_Property3.IsEnabled = Enable;
                Btn_Property7.IsEnabled = Enable;
            }));
        }

        public void MainScore(double scoreValue)
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                Tb_Score.Text = Lang.T("靶标相似度：") + (scoreValue * 100.0).ToString("f1") + " %";
            }));
        }

        public static int Function1Status = 1;
        private void Btn_Function1_Click(object sender, RoutedEventArgs e)
        {
            Common.Common.CloseAllPopups();
            Btn_Function1.Focusable = false;
            if (Function1Status == 1)
            {
                if (global.Machine.currMachineState == MachineState.IDEL || global.Machine.currMachineState == MachineState.STANDBY)  //只有这2种状态才能切换，其他状态需要不能切换
                    global.Machine.SetMachineState(MachineState.OPERATE);
                Btn_Function1.Style = FindResource("ButtonStyle35") as Style;
                if (!LOGIN)
                {
                    Function1Status = 2;
                    loginWindow = new LoginWindow();
                    System.Windows.Point temPoint = Btn_Function1.PointToScreen(new System.Windows.Point(0, 0));
                    loginWindow.Left = temPoint.X + 40;
                    //loginWindow.Top = 40 + (this.ActualHeight - 40) * 7 * 2 / (11 * 15) + ((this.ActualHeight - 40) * 7 * 12 / (11 * 15) - 20) * 4 / 5 / 3.5 + 10;
                    loginWindow.Top = temPoint.Y + 40;
                    loginWindow.Height = ((this.ActualHeight - 40) * 7 * 12 / (11 * 15) - 30) * 4 * 2 / (5 * 3.5);
                    loginWindow.Width = loginWindow.Height * 316 / 168;
                    loginWindow.Show();
                }
                else
                {
                    MainWindow.Function1Status = 2;
                    //bool[] Enable = new bool[15] { true, false, false, false, false, false, false, false, false, false, false, false, false, false, false };
                    //MainControlEnable(Enable);
                    if (loginWindow == null)
                    {
                        loginWindow = new LoginWindow();
                        //loginWindow.RefreshDataGridFun += new CutterFixtureWindow.RefreshDataGridHandler(RefreshDataGridFun1);
                        loginWindow.Left = CViewW.Width.Value + 20;
                        loginWindow.Top = 40 + (this.ActualHeight - 40) * 7 * 2 / (11 * 15) + ((this.ActualHeight - 40) * 7 * 12 / (11 * 15) - 20) * 4 / 5 / 3.5 + 10;
                        loginWindow.Height = ((this.ActualHeight - 40) * 7 * 12 / (11 * 15) - 30) * 4 * 2 / (5 * 3.5);
                        loginWindow.Width = loginWindow.Height * 316 / 168;
                        //loginWindow.Show();
                    }
                    loginWindow.Show();
                }
            }
            else
            {
                Function1Status = 1;
                Btn_Function1.Style = FindResource("ButtonStyle2") as Style;
                //bool[] Enable = new bool[12] { true, true, true, true, true, true, true, true, true, true, true, true };
                //MainWindow.mainWindow.MainControlEnable(Enable);
                if (!LOGIN)
                {
                    loginWindow.Close();
                    //bool[] Enable = new bool[15] { true, false, false, false, false, false, false, false, true, false, false, false, false, false, false };
                    //MainWindow.mainWindow.MainControlEnable(Enable);
                }
                else
                {
                    loginWindow.Hide();
                }
                if(global.Machine.currMachineState != MachineState.EMERG && global.Machine.currMachineState != MachineState.PAUSE
                    && global.Machine.currMachineState != MachineState.IDEL && global.Machine.currMachineState != MachineState.STANDBY)
                     global.Machine.SetMachineState(global.Machine.preMachineState);
            }
            Common.Common.CloseAllPopups();
        }

        public void SetFunction1Style(string style)
        {
            Btn_Function1.Style = FindResource(style) as Style;
        }

        private void Cb_LeftVisionParaPosition_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                if (global.systemParameter != null)
                {
                    global.systemParameter.LeftVisionParaPosition = Common.Common.GetAndWriteParamChangeLog(Cb_LeftVisionParaPosition, Lang.T("视觉对位左"), global.systemParameter.LeftVisionParaPosition);
                    Common.Common.SaveSystemData();
                }
            }
            catch
            {

            }
        }

        private void Cb_LeftVisionParaPosition_Unchecked(object sender, RoutedEventArgs e)
        {
            global.systemParameter.LeftVisionParaPosition = Common.Common.GetAndWriteParamChangeLog(Cb_LeftVisionParaPosition, Lang.T("视觉对位左"), global.systemParameter.LeftVisionParaPosition);
            Common.Common.SaveSystemData();
        }

        private void Cb_RightVisionParaPosition_Checked(object sender, RoutedEventArgs e)
        {
            global.systemParameter.RightVisionParaPosition = Common.Common.GetAndWriteParamChangeLog(Cb_RightVisionParaPosition, Lang.T("视觉对位右"), global.systemParameter.RightVisionParaPosition);
            Common.Common.SaveSystemData();
        }

        private void Cb_RightVisionParaPosition_Unchecked(object sender, RoutedEventArgs e)
        {
            global.systemParameter.RightVisionParaPosition = Common.Common.GetAndWriteParamChangeLog(Cb_RightVisionParaPosition, Lang.T("视觉对位右"), global.systemParameter.RightVisionParaPosition);
            Common.Common.SaveSystemData();
        }

        private void Btn_Property8_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Bitmap bitmap1 = (Bitmap)global.rightParameter.ImageMark1[0].Clone();
                if (bitmap1 != null)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        RightMarkImage1.Source = Common.Common.ToBitmapSource(bitmap1);

                    }));
                }
                Bitmap bitmap2 = (Bitmap)global.rightParameter.ImageMark2[0].Clone();
                if (bitmap2 != null)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        RightMarkImage2.Source = Common.Common.ToBitmapSource(bitmap2);

                    }));
                }
                if (global.rightParameter.Workpiece > 1)
                {
                    Tb_RightMarkGroupSelect.Visibility = Visibility.Visible;
                    Cb_RightMarkGroupSelect.Visibility = Visibility.Visible;
                    Cb_RightMarkGroupSelect.Items.Clear();
                    for (int i = 0; i < global.rightParameter.Workpiece; i++)
                        Cb_RightMarkGroupSelect.Items.Add((i + 1).ToString());
                    Cb_RightMarkGroupSelect.SelectedIndex = 0;
                }
                else
                {
                    Tb_RightMarkGroupSelect.Visibility = Visibility.Hidden;
                    Cb_RightMarkGroupSelect.Visibility = Visibility.Hidden;
                }
            }
            catch
            {
                Tb_RightMarkGroupSelect.Visibility = Visibility.Hidden;
                Cb_RightMarkGroupSelect.Visibility = Visibility.Hidden;
            }
            RightMarkPopup.VerticalOffset = -RightMarkPopupGrid.Height / 2;
            RightMarkPopup.HorizontalOffset = -RightMarkPopupGrid.Width / 2;
            RightMarkPopup.IsOpen = true;
            var source = (HwndSource)PresentationSource.FromVisual(RightMarkPopup.Child);
            SetFocus(source.Handle);
        }

        public Bitmap Hobject2Bitmap24(HObject hObject)
        {
            //获取图像尺寸
            HTuple width0 = new HTuple();
            HTuple height0 = new HTuple();
            HTuple Pointer = new HTuple();
            HTuple type = new HTuple();
            HTuple width = new HTuple();
            HTuple height = new HTuple();
            HObject InterImage = new HObject();
            HOperatorSet.GetImageSize(hObject, out width0, out height0);
            HOperatorSet.GetImageSize(hObject, out width0, out height0);
            //创建交错格式图像
            HOperatorSet.InterleaveChannels(hObject, out InterImage, "rgb", 4 * width0, 0);
            //获取交错格式图像指针
            HOperatorSet.GetImagePointer1(InterImage, out Pointer, out type, out width, out height);
            IntPtr ptr = Pointer;
            //构建新Bitmap图像
            Bitmap bitmap = new Bitmap(width / 4, height, width, System.Drawing.Imaging.PixelFormat.Format24bppRgb, ptr);
            hObject.Dispose();
            return bitmap;
        }

        private void Btn_RightMarkClose_Click(object sender, RoutedEventArgs e)
        {
            RightMarkPopup.IsOpen = false;
        }

        private void Btn_Property4_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Bitmap bitmap1 = (Bitmap)global.leftParameter.ImageMark1[0]?.Clone();
                if (bitmap1 != null)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        LeftMarkImage1.Source = Common.Common.ToBitmapSource(bitmap1);

                    }));
                }
                Bitmap bitmap2 = (Bitmap)global.leftParameter.ImageMark2[0]?.Clone();
                if (bitmap2 != null)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        LeftMarkImage2.Source = Common.Common.ToBitmapSource(bitmap2);

                    }));
                }
                if (global.leftParameter.Workpiece > 1)
                {
                    Tb_LeftMarkGroupSelect.Visibility = Visibility.Visible;
                    Cb_LeftMarkGroupSelect.Visibility = Visibility.Visible;
                    Cb_LeftMarkGroupSelect.Items.Clear();
                    for (int i = 0; i < global.leftParameter.Workpiece; i++)
                        Cb_LeftMarkGroupSelect.Items.Add((i + 1).ToString());
                    Cb_LeftMarkGroupSelect.SelectedIndex = 0;
                }
                else
                {
                    Tb_LeftMarkGroupSelect.Visibility = Visibility.Hidden;
                    Cb_LeftMarkGroupSelect.Visibility = Visibility.Hidden;
                }
            }
            catch
            {
                Tb_LeftMarkGroupSelect.Visibility = Visibility.Hidden;
                Cb_LeftMarkGroupSelect.Visibility = Visibility.Hidden;
            }

            LeftMarkPopup.VerticalOffset = -LeftMarkPopupGrid.Height / 2;
            LeftMarkPopup.HorizontalOffset = CViewW.Width.Value - LeftMarkPopupGrid.Width / 2;
            LeftMarkPopup.IsOpen = true;
            var source = (HwndSource)PresentationSource.FromVisual(LeftMarkPopup.Child);
            SetFocus(source.Handle);
        }

        [DllImport("user32")]
        public static extern IntPtr SetFocus(IntPtr hWnd);

        private void Btn_LeftMarkClose_Click(object sender, RoutedEventArgs e)
        {
            LeftMarkPopup.Focusable = false;
            LeftMarkPopup.IsOpen = false;
        }

        public static int Property7Status = 1;
        private void Btn_Property7_Click(object sender, RoutedEventArgs e)
        {
            if (Property7Status == 1)
            {
                Property7Status = 2;
                Btn_Property7.Style = FindResource("ButtonStyle44") as Style;
                if (pathViewWindow != null)
                {
                    pathViewWindow.Close();
                    pathViewWindow = null;
                    Btn_Property3_Click(null, null);
                }
                global.PlatformIndexP = 2;
                pathViewWindow = new PathViewWindow();
                //pathViewWindow.Left = 0;
                //pathViewWindow.Top = 40;
                pathViewWindow.Left = InfoBorder.TransformToAncestor(this).Transform(new System.Windows.Point(0, 0)).X;
                pathViewWindow.Top = InfoBorder.TransformToAncestor(this).Transform(new System.Windows.Point(0, 0)).Y;
                pathViewWindow.Width = MainWindow.CameraUIView_Width;
                pathViewWindow.Height = MainWindow.CameraUIView_Height;
                pathViewWindow.Show();
            }
            else
            {
                Property7Status = 1;
                Btn_Property7.Style = FindResource("ButtonStyle13") as Style;
                global.PlatformIndexP = 0;
                if (pathViewWindow != null)
                    pathViewWindow.Close();
                pathViewWindow = null;
            }
        }

        public static int Property3Status = 1;
        private void Btn_Property3_Click(object sender, RoutedEventArgs e)
        {
            if (Property3Status == 1)
            {
                Property3Status = 2;
                Btn_Property3.Style = FindResource("ButtonStyle40") as Style;
                if (pathViewWindow != null)
                {
                    pathViewWindow.Close();
                    pathViewWindow = null;
                    Btn_Property7_Click(null, null);
                }
                global.PlatformIndexP = 1;
                pathViewWindow = new PathViewWindow();
                pathViewWindow.Left = InfoBorder.TransformToAncestor(this).Transform(new System.Windows.Point(0, 0)).X;
                pathViewWindow.Top = InfoBorder.TransformToAncestor(this).Transform(new System.Windows.Point(0, 0)).Y + 40;
                pathViewWindow.Width = MainWindow.CameraUIView_Width;
                pathViewWindow.Height = MainWindow.CameraUIView_Height;
                pathViewWindow.Show();
                pathViewWindow.Owner = this;
            }
            else
            {
                Property3Status = 1;
                Btn_Property3.Style = FindResource("ButtonStyle9") as Style;
                global.PlatformIndexP = 0;
                if (pathViewWindow != null)
                    pathViewWindow.Close();
                pathViewWindow = null;
            }
        }

        private void Tb_Start_PreviewTextInput(object sender, TextCompositionEventArgs e)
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

        private void Cb_LeftAll_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Cb_LeftAll.Focusable)
                {
                    Cb_LeftAppoint.IsChecked = false;
                    Tb_LeftStart.Text = "1";
                    Tb_LeftStart.IsEnabled = false;
                    Tb_LeftEnd.Text = global.leftParameter.dt.Rows.Count.ToString();
                    Tb_LeftEnd.IsEnabled = false;
                }

            }
            catch
            { }
        }

        private void Cb_LeftAll_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Cb_LeftAll.Focusable)
                {
                    Cb_LeftAppoint.IsChecked = true;
                    Tb_LeftStart.Text = "1";
                    Tb_LeftStart.IsEnabled = true;
                    Tb_LeftEnd.Text = global.leftParameter.dt.Rows.Count.ToString();
                    Tb_LeftEnd.IsEnabled = true;
                }

            }
            catch
            { }
        }

        private void Btn_LeftCutAmountOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if ((bool)Cb_LeftAll.IsChecked)
                {
                    Cb_LeftAppoint.IsChecked = false;
                    Tb_LeftStart.Text = "1";
                    Tb_LeftStart.IsEnabled = false;
                    Tb_LeftEnd.Text = global.leftParameter.dt.Rows.Count.ToString();
                    Tb_LeftEnd.IsEnabled = false;
                }
                if (Convert.ToInt32(Tb_LeftStart.Text) > Convert.ToInt32(Tb_LeftEnd.Text))
                {
                    Tb_CutAmountInfo.Text = Lang.T("切割编号与切割区块无法对应，请确认！");
                    CutAmountInfoPopup.VerticalOffset = InfoBorder.ActualHeight * 7 / 8;
                    CutAmountInfoPopup.HorizontalOffset = InfoBorder.ActualWidth * 1.3 / 3;
                    CutAmountInfoPopup.IsOpen = true;

                    return;
                }
                //判断起始笔画设置是否合理

                if (Convert.ToInt32(Tb_LeftStart.Text) < 1 || Convert.ToInt32(Tb_LeftStart.Text) > global.leftParameter.dt.Rows.Count)
                {
                    Tb_LeftStart.Text = "1";
                }
                else
                {
                    switch (global.leftParameter.dt.Rows[Convert.ToInt32(Tb_LeftStart.Text) - 1][11])
                    {
                        case 32:
                            Tb_LeftStart.Text = (Convert.ToInt32(Tb_LeftStart.Text) - 1).ToString();
                            break;
                        case 62:
                            Tb_LeftStart.Text = (Convert.ToInt32(Tb_LeftStart.Text) - 1).ToString();
                            break;
                        case 63:
                            Tb_LeftStart.Text = (Convert.ToInt32(Tb_LeftStart.Text) - 2).ToString();
                            break;
                    }
                }
                //判断终止笔画是否合理

                if (Convert.ToInt32(Tb_LeftEnd.Text) < 1 || Convert.ToInt32(Tb_LeftEnd.Text) > global.leftParameter.dt.Rows.Count)
                {
                    if (global.leftParameter.dt.Rows.Count > 0)
                        Tb_LeftEnd.Text = global.leftParameter.dt.Rows.Count.ToString();
                    else
                        Tb_LeftEnd.Text = "1";
                }
                else
                {
                    switch (global.leftParameter.dt.Rows[Convert.ToInt32(Tb_LeftEnd.Text) - 1][11])
                    {
                        case 31:
                            Tb_LeftEnd.Text = (Convert.ToInt32(Tb_LeftEnd.Text) + 1).ToString();
                            break;
                        case 61:
                            Tb_LeftEnd.Text = (Convert.ToInt32(Tb_LeftEnd.Text) + 2).ToString();
                            break;
                        case 62:
                            Tb_LeftEnd.Text = (Convert.ToInt32(Tb_LeftEnd.Text) + 1).ToString();
                            break;
                    }
                }


                global.leftParameter.CutAmountStart = Convert.ToInt32(Tb_LeftStart.Text);
                global.leftParameter.CutAmountEnd = Convert.ToInt32(Tb_LeftEnd.Text);
                global.leftParameter.CutAmountAll = (bool)Cb_LeftAll.IsChecked;
                global.leftParameter.CutAmountAppoint = (bool)Cb_LeftAppoint.IsChecked;
                if (global.leftParameter.CutAmountAppoint)
                {
                    global.leftParameter.appointDt.Rows.Clear();

                    for (int i = Convert.ToInt32(global.leftParameter.CutAmountStart) - 1; i < Convert.ToInt32(global.leftParameter.CutAmountEnd); i++)
                    {
                        global.leftParameter.appointDt.Rows.Add(global.leftParameter.dt.Rows[i][0].ToString(), global.leftParameter.dt.Rows[i][1].ToString(), true, Convert.ToInt32(global.leftParameter.dt.Rows[i][11].ToString()));
                    }
                }
                Common.Common.SaveProductData(true);
                Thread.Sleep(500);
                Common.Common.SaveProductData(true);
                Thread.Sleep(500);
                LeftCutAmountPopup.IsOpen = false;
                Btn_Property1_Click(null, null);
            }
            catch
            {
                Tb_CutAmountInfo.Text = Lang.T("切割编号与切割区块无法对应，请确认！");
                CutAmountInfoPopup.VerticalOffset = InfoBorder.ActualHeight * 7 / 8;
                CutAmountInfoPopup.HorizontalOffset = InfoBorder.ActualWidth * 1.3 / 3;
                CutAmountInfoPopup.IsOpen = true;

            }
        }

        private void Btn_LeftCutAmountCancel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                BinaryFormatterClass.filename = global.systemParameter.LeftProjPath + "\\" + global.systemParameter.LeftProjName;
                global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;
                LeftCutAmountPopup.IsOpen = false;
                Btn_Property1_Click(null, null);
            }
            catch { }
        }

        public static int Property1Status = 1;
        private void Btn_Property1_Click(object sender, RoutedEventArgs e)
        {
            if (Property1Status == 1)
            {
                Property1Status = 2;
                Cb_LeftAll.IsChecked = global.leftParameter.CutAmountAll;
                if (global.leftParameter.CutAmountAll)
                {
                    global.leftParameter.CutAmountStart = 1;
                    global.leftParameter.CutAmountEnd = global.leftParameter.dt.DefaultView.Count;
                }
                Tb_LeftStart.Text = global.leftParameter.CutAmountStart.ToString();
                Tb_LeftEnd.Text = global.leftParameter.CutAmountEnd.ToString();
                LeftAppointStatus = global.leftParameter.CutAmountAppoint;
                Cb_LeftAppoint.IsChecked = global.leftParameter.CutAmountAppoint;

                LeftAppointRow.Height = new GridLength(0, GridUnitType.Star);
                LeftAppointPathStatus = 1;
                Btn_Property1.Style = FindResource("ButtonStyle38") as Style;
                Btn_LeftAppointPath.Style = FindResource("ButtonStyle33") as Style;
                //LeftAppointRow.Height = new GridLength(0, GridUnitType.Star);

                InitCutAmount(true);

                LeftCutAmountPopupGrid.Height = 210 * 2.1 / 5.1;
                LeftCutAmountPopup.VerticalOffset = -Btn_Property1.ActualHeight / 2;
                LeftCutAmountPopup.HorizontalOffset = Btn_Property1.ActualWidth / 2;
                LeftCutAmountPopup.IsOpen = true;
                var source = (HwndSource)PresentationSource.FromVisual(LeftCutAmountPopup.Child);
                SetFocus(source.Handle);
            }
            else
            {
                Property1Status = 1;
                Btn_Property1.Style = FindResource("ButtonStyle7") as Style;
                LeftCutAmountPopup.IsOpen = false;
            }
        }

        private void Tb_LeftStart_TextChanged(object sender, TextChangedEventArgs e)
        {
            //try
            //{
            //    if (Convert.ToInt32(Tb_LeftStart.Text) < 1 || Convert.ToInt32(Tb_LeftStart.Text) > global.leftParameter.dt.Rows.Count)
            //    {
            //        Tb_LeftStart.Text = "1";
            //    }
            //    else
            //    {
            //        switch (global.leftParameter.dt.Rows[Convert.ToInt32(Tb_LeftStart.Text) - 1][11])
            //        {
            //            case 32:
            //                Tb_LeftStart.Text = (Convert.ToInt32(Tb_LeftStart.Text) - 1).ToString();
            //                break;
            //            case 62:
            //                Tb_LeftStart.Text = (Convert.ToInt32(Tb_LeftStart.Text) - 1).ToString();
            //                break;
            //            case 63:
            //                Tb_LeftStart.Text = (Convert.ToInt32(Tb_LeftStart.Text) - 2).ToString();
            //                break;
            //        }
            //    }
            //}
            //catch { }
        }

        private void Tb_LeftEnd_TextChanged(object sender, TextChangedEventArgs e)
        {
            //try
            //{
            //    if (Convert.ToInt32(Tb_LeftEnd.Text) < 1 || Convert.ToInt32(Tb_LeftEnd.Text) > global.leftParameter.dt.Rows.Count)
            //    {
            //        if (global.leftParameter.dt.Rows.Count > 0)
            //            Tb_LeftEnd.Text = global.leftParameter.dt.Rows.Count.ToString();
            //        else
            //            Tb_LeftEnd.Text = "1";
            //    }
            //    else
            //    {
            //        switch (global.leftParameter.dt.Rows[Convert.ToInt32(Tb_LeftEnd.Text) - 1][11])
            //        {
            //            case 31:
            //                Tb_LeftEnd.Text = (Convert.ToInt32(Tb_LeftEnd.Text) + 1).ToString();
            //                break;
            //            case 61:
            //                Tb_LeftEnd.Text = (Convert.ToInt32(Tb_LeftEnd.Text) + 2).ToString();
            //                break;
            //            case 62:
            //                Tb_LeftEnd.Text = (Convert.ToInt32(Tb_LeftEnd.Text) + 1).ToString();
            //                break;
            //        }
            //    }
            //}
            //catch { }
        }

        private void Btn_CutAmountInfoOK_Click(object sender, RoutedEventArgs e)
        {
            CutAmountInfoPopup.IsOpen = false;
        }

        private void Btn_RightCutAmountOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if ((bool)Cb_RightAll.IsChecked)
                {
                    Cb_RightAppoint.IsChecked = false;
                    Tb_RightStart.Text = "1";
                    Tb_RightStart.IsEnabled = false;
                    Tb_RightEnd.Text = global.rightParameter.dt.Rows.Count.ToString();
                    Tb_RightEnd.IsEnabled = false;
                }

                if (Convert.ToInt32(Tb_RightStart.Text) > Convert.ToInt32(Tb_RightEnd.Text))
                {
                    Tb_CutAmountInfo.Text = Lang.T("切割编号与切割区块无法对应，请确认！");
                    CutAmountInfoPopup.VerticalOffset = InfoBorder.ActualHeight * 7 / 8;
                    CutAmountInfoPopup.HorizontalOffset = InfoBorder.ActualWidth * 1.3 / 3;
                    CutAmountInfoPopup.IsOpen = true;

                    return;
                }


                if (Convert.ToInt32(Tb_RightStart.Text) < 1 || Convert.ToInt32(Tb_RightStart.Text) > global.rightParameter.dt.Rows.Count)
                {
                    Tb_RightStart.Text = "1";
                }
                else
                {
                    switch (global.rightParameter.dt.Rows[Convert.ToInt32(Tb_RightStart.Text) - 1][11])
                    {
                        case 32:
                            Tb_RightStart.Text = (Convert.ToInt32(Tb_RightStart.Text) - 1).ToString();
                            break;
                        case 62:
                            Tb_RightStart.Text = (Convert.ToInt32(Tb_RightStart.Text) - 1).ToString();
                            break;
                        case 63:
                            Tb_RightStart.Text = (Convert.ToInt32(Tb_RightStart.Text) - 2).ToString();
                            break;
                    }
                }

                if (Convert.ToInt32(Tb_RightEnd.Text) < 1 || Convert.ToInt32(Tb_RightEnd.Text) > global.rightParameter.dt.Rows.Count)
                {
                    if (global.rightParameter.dt.Rows.Count > 0)
                        Tb_RightEnd.Text = global.rightParameter.dt.Rows.Count.ToString();
                    else
                        Tb_RightEnd.Text = "1";
                }
                else
                {
                    switch (global.rightParameter.dt.Rows[Convert.ToInt32(Tb_RightEnd.Text) - 1][11])
                    {
                        case 31:
                            Tb_RightEnd.Text = (Convert.ToInt32(Tb_RightEnd.Text) + 1).ToString();
                            break;
                        case 61:
                            Tb_RightEnd.Text = (Convert.ToInt32(Tb_RightEnd.Text) + 2).ToString();
                            break;
                        case 62:
                            Tb_RightEnd.Text = (Convert.ToInt32(Tb_RightEnd.Text) + 1).ToString();
                            break;
                    }
                }


                global.rightParameter.CutAmountStart = Convert.ToInt32(Tb_RightStart.Text);
                global.rightParameter.CutAmountEnd = Convert.ToInt32(Tb_RightEnd.Text);
                global.rightParameter.CutAmountAll = (bool)Cb_RightAll.IsChecked;
                global.rightParameter.CutAmountAppoint = (bool)Cb_RightAppoint.IsChecked;
                if (global.rightParameter.CutAmountAppoint)
                {
                    global.rightParameter.appointDt.Rows.Clear();
                    for (int i = Convert.ToInt32(global.rightParameter.CutAmountStart) - 1; i < Convert.ToInt32(global.rightParameter.CutAmountEnd); i++)
                    {
                        global.rightParameter.appointDt.Rows.Add(global.rightParameter.dt.Rows[i][0].ToString(), global.rightParameter.dt.Rows[i][1].ToString(), true, Convert.ToInt32(global.rightParameter.dt.Rows[i][11].ToString()));
                    }
                }

                Common.Common.SaveProductData(false);
                Thread.Sleep(500);
                Common.Common.SaveProductData(false);
                Thread.Sleep(500);
                RightCutAmountPopup.IsOpen = false;
                Btn_Property5_Click(null, null);
            }
            catch
            {
                Tb_CutAmountInfo.Text = Lang.T("切割编号与切割区块无法对应，请确认！");
                CutAmountInfoPopup.VerticalOffset = InfoBorder.ActualHeight * 7 / 8;
                CutAmountInfoPopup.HorizontalOffset = InfoBorder.ActualWidth * 1.3 / 3;
                CutAmountInfoPopup.IsOpen = true;

            }
        }

        private void Btn_RightCutAmountCancel_Click(object sender, RoutedEventArgs e)
        {
            BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.RightProjPath, global.systemParameter.RightProjName);
            global.rightParameter = BinaryFormatterClass.Deserialize() as LRParam;

            RightCutAmountPopup.IsOpen = false;
            Btn_Property5_Click(null, null);
        }

        private void Tb_RightStart_TextChanged(object sender, TextChangedEventArgs e)
        {
            //try
            //{
            //    if (Convert.ToInt32(Tb_RightStart.Text) < 1 || Convert.ToInt32(Tb_RightStart.Text) > global.rightParameter.dt.Rows.Count)
            //    {
            //        Tb_RightStart.Text = "1";
            //    }
            //    else
            //    {
            //        switch (global.rightParameter.dt.Rows[Convert.ToInt32(Tb_RightStart.Text) - 1][11])
            //        {
            //            case 32:
            //                Tb_RightStart.Text = (Convert.ToInt32(Tb_RightStart.Text) - 1).ToString();
            //                break;
            //            case 62:
            //                Tb_RightStart.Text = (Convert.ToInt32(Tb_RightStart.Text) - 1).ToString();
            //                break;
            //            case 63:
            //                Tb_RightStart.Text = (Convert.ToInt32(Tb_RightStart.Text) - 2).ToString();
            //                break;
            //        }
            //    }
            //}
            //catch { }
        }

        private void Tb_RightEnd_TextChanged(object sender, TextChangedEventArgs e)
        {
            //try
            //{
            //    if (Convert.ToInt32(Tb_RightEnd.Text) < 1 || Convert.ToInt32(Tb_RightEnd.Text) > global.rightParameter.dt.Rows.Count)
            //    {
            //        if (global.rightParameter.dt.Rows.Count > 0)
            //            Tb_RightEnd.Text = global.rightParameter.dt.Rows.Count.ToString();
            //        else
            //            Tb_RightEnd.Text = "1";
            //    }
            //    else
            //    {
            //        switch (global.rightParameter.dt.Rows[Convert.ToInt32(Tb_RightEnd.Text) - 1][11])
            //        {
            //            case 31:
            //                Tb_RightEnd.Text = (Convert.ToInt32(Tb_RightEnd.Text) + 1).ToString();
            //                break;
            //            case 61:
            //                Tb_RightEnd.Text = (Convert.ToInt32(Tb_RightEnd.Text) + 2).ToString();
            //                break;
            //            case 62:
            //                Tb_RightEnd.Text = (Convert.ToInt32(Tb_RightEnd.Text) + 1).ToString();
            //                break;
            //        }
            //    }
            //}
            //catch { }
        }

        private void Cb_RightAll_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Cb_RightAll.Focusable)
                {
                    Cb_RightAppoint.IsChecked = false;
                    Tb_RightStart.Text = "1";
                    Tb_RightStart.IsEnabled = false;
                    Tb_RightEnd.Text = global.rightParameter.dt.Rows.Count.ToString();
                    Tb_RightEnd.IsEnabled = false;
                }

            }
            catch
            { }
        }

        private void Cb_RightAll_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Cb_RightAll.Focusable)
                {
                    Cb_RightAppoint.IsChecked = true;
                    Tb_RightStart.Text = "1";
                    Tb_RightStart.IsEnabled = true;
                    Tb_RightEnd.Text = global.rightParameter.dt.Rows.Count.ToString();
                    Tb_RightEnd.IsEnabled = true;
                }

            }
            catch
            { }
        }

        public static int Property5Status = 1;
        private void Btn_Property5_Click(object sender, RoutedEventArgs e)
        {
            if (Property5Status == 1)
            {
                Property5Status = 2;
                Cb_RightAll.IsChecked = global.rightParameter.CutAmountAll;
                if (global.rightParameter.CutAmountAll)
                {
                    global.rightParameter.CutAmountStart = 1;
                    global.rightParameter.CutAmountEnd = global.rightParameter.dt.DefaultView.Count;
                }
                Tb_RightStart.Text = global.rightParameter.CutAmountStart.ToString();
                Tb_RightEnd.Text = global.rightParameter.CutAmountEnd.ToString();
                RightAppointStatus = global.rightParameter.CutAmountAppoint;
                Cb_RightAppoint.IsChecked = global.rightParameter.CutAmountAppoint;

                RightAppointRow.Height = new GridLength(0, GridUnitType.Star);
                RightAppointPathStatus = 1;
                Btn_Property5.Style = FindResource("ButtonStyle42") as Style;
                Btn_RightAppointPath.Style = FindResource("ButtonStyle33") as Style;
                //RightAppointRow.Height = new GridLength(0, GridUnitType.Star);

                RightCutAmountPopupGrid.Height = 210 * 2.1 / 5.1;

                InitCutAmount(false);
                RightCutAmountPopup.VerticalOffset = -Btn_Property5.ActualHeight / 2;
                RightCutAmountPopup.HorizontalOffset = Btn_Property5.ActualWidth / 2;
                RightCutAmountPopup.IsOpen = true;
                var source = (HwndSource)PresentationSource.FromVisual(RightCutAmountPopup.Child);
                SetFocus(source.Handle);
            }
            else
            {
                Property5Status = 1;
                Btn_Property5.Style = FindResource("ButtonStyle11") as Style;
                RightCutAmountPopup.IsOpen = false;
            }
        }

        public void Window_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {

            if (Keyboard.Modifiers == ModifierKeys.Alt)
            {
                e.Handled = true; // 阻止继续路由
                return;
            }
            if (Keyboard.Modifiers == ModifierKeys.Alt && e.SystemKey == Key.Space)
            {
                e.Handled = true; // 标记为已处理，阻止系统菜单弹出
                return;

            }
            //    base.OnKeyDown(e);

            try
            {
                if (Infopage != null && InfopageContainer.Visibility == Visibility.Visible)
                {
                    Infopage.PageKeyDown(sender, e);
                }
                else
                {

                    if (e.Key == Key.Space)
                    {
                        e.Handled = true; // 阻止继续路由
                        return;
                    }
                }

            }
            catch
            { }















            //try
            //{
            //    if (Infopage != null && InfopageContainer.Visibility == Visibility.Visible)
            //    {
            //        Infopage.PageKeyDown(sender, e);
            //    }
            //}
            //catch
            //{ }
            //if (programWindow != null)
            //{
            //    programWindow.Window_PreviewKeyDown(sender, e);
            //}
            //if (simulatedWindow != null)
            //{
            //    simulatedWindow.Window_PreviewKeyDown(sender, e);
            //}
            //if (paraPositionWindow != null)
            //{
            //    paraPositionWindow.Window_PreviewKeyDown(sender, e);
            //}
            //if (centerCorrectionWindow != null)
            //{
            //    centerCorrectionWindow.Window_PreviewKeyDown(sender, e);
            //}
            //if (e.KeyStates == Keyboard.GetKeyStates(Key.F1))
            //{
            //    if (Btn_Function1.IsEnabled)
            //        Btn_Function1_Click(sender, e);
            //}
            //else if (e.KeyStates == Keyboard.GetKeyStates(Key.F2))
            //{
            //    if (Btn_Function2.IsEnabled)
            //        Btn_Function2_Click(sender, e);
            //}
            //else if (e.KeyStates == Keyboard.GetKeyStates(Key.F3))
            //{
            //    if (Btn_Function3.IsEnabled)
            //        Btn_Function3_Click(sender, e);
            //}
            //else if (e.KeyStates == Keyboard.GetKeyStates(Key.F4))
            //{
            //    if (Btn_Function4.IsEnabled)
            //        Btn_Function4_Click(sender, e);
            //}
            //else if (e.KeyStates == Keyboard.GetKeyStates(Key.F5))
            //{
            //    if (Btn_Function5.IsEnabled)
            //        Btn_Function5_Click(sender, e);
            //}
            //else if (e.KeyStates == Keyboard.GetKeyStates(Key.F6))
            //{
            //    if (Btn_Function6.IsEnabled)
            //        Btn_Function6_Click(sender, e);
            //}
            //else if (e.KeyStates == Keyboard.GetKeyStates(Key.F7))
            //{
            //    if (Btn_Function7.IsEnabled)
            //        Btn_Function7_Click(sender, e);
            //}
            //else if (e.KeyStates == Keyboard.GetKeyStates(Key.F8))
            //{
            //    if (Btn_Function8.IsEnabled)
            //        Btn_Function8_Click(sender, e);
            //}
            //else if (e.KeyStates == Keyboard.GetKeyStates(Key.F9))
            //{
            //    if (Btn_Function9.IsEnabled)
            //        Btn_Function9_Click(sender, e);
            //}
            //else if (e.KeyStates == Keyboard.GetKeyStates(Key.D1) && Keyboard.Modifiers == ModifierKeys.Control)
            //{
            //    if (Btn_Property1.IsEnabled)
            //        Btn_Property1_Click(sender, e);
            //}
            //else if (e.KeyStates == Keyboard.GetKeyStates(Key.D2) && Keyboard.Modifiers == ModifierKeys.Control)
            //{
            //    if (Btn_Property2.IsEnabled)
            //        Btn_Property2_Click(sender, e);
            //}
            //else if (e.KeyStates == Keyboard.GetKeyStates(Key.A) && Keyboard.Modifiers == ModifierKeys.Control)
            //{
            //    if (LeftArchivePopup.IsOpen && Btn_LeftArchiveNew.IsEnabled)
            //        Btn_LeftArchiveNew_Click(sender, e);
            //    if (RightArchivePopup.IsOpen && Btn_RightArchiveNew.IsEnabled)
            //        Btn_RightArchiveNew_Click(sender, e);
            //}
            //else if (e.KeyStates == Keyboard.GetKeyStates(Key.B) && Keyboard.Modifiers == ModifierKeys.Control)
            //{
            //    if (LeftArchivePopup.IsOpen && Btn_LeftArchiveOpen.IsEnabled)
            //        Btn_LeftArchiveOpen_Click(sender, e);
            //    if (RightArchivePopup.IsOpen && Btn_RightArchiveOpen.IsEnabled)
            //        Btn_RightArchiveOpen_Click(sender, e);
            //}
            //else if (e.KeyStates == Keyboard.GetKeyStates(Key.C) && Keyboard.Modifiers == ModifierKeys.Control)
            //{
            //    if (LeftArchivePopup.IsOpen && Btn_LeftArchiveSaveAs.IsEnabled)
            //        Btn_LeftArchiveSaveAs_Click(sender, e);
            //    if (RightArchivePopup.IsOpen && Btn_RightArchiveSaveAs.IsEnabled)
            //        Btn_RightArchiveSaveAs_Click(sender, e);
            //}
            //else if (e.KeyStates == Keyboard.GetKeyStates(Key.D) && Keyboard.Modifiers == ModifierKeys.Control)
            //{
            //    if (LeftArchivePopup.IsOpen && Btn_LeftArchiveSave.IsEnabled)
            //        Btn_LeftArchiveSave_Click(sender, e);
            //    if (RightArchivePopup.IsOpen && Btn_RightArchiveSave.IsEnabled)
            //        Btn_RightArchiveSave_Click(sender, e);
            //}
            //else if (e.KeyStates == Keyboard.GetKeyStates(Key.D3) && Keyboard.Modifiers == ModifierKeys.Control)
            //{
            //    if (Btn_Property3.IsEnabled)
            //        Btn_Property3_Click(sender, e);
            //}
            //else if (e.KeyStates == Keyboard.GetKeyStates(Key.D4) && Keyboard.Modifiers == ModifierKeys.Control)
            //{
            //    if (Btn_Property4.IsEnabled)
            //        Btn_Property4_Click(sender, e);
            //}
            //else if (e.KeyStates == Keyboard.GetKeyStates(Key.D5) && Keyboard.Modifiers == ModifierKeys.Control)
            //{
            //    if (Btn_Property5.IsEnabled)
            //        Btn_Property5_Click(sender, e);
            //}
            //else if (e.KeyStates == Keyboard.GetKeyStates(Key.D6) && Keyboard.Modifiers == ModifierKeys.Control)
            //{
            //    if (Btn_Property6.IsEnabled)
            //        Btn_Property6_Click(sender, e);
            //}
            //else if (e.KeyStates == Keyboard.GetKeyStates(Key.D7) && Keyboard.Modifiers == ModifierKeys.Control)
            //{
            //    if (Btn_Property7.IsEnabled)
            //        Btn_Property7_Click(sender, e);
            //}
            //else if (e.KeyStates == Keyboard.GetKeyStates(Key.D8) && Keyboard.Modifiers == ModifierKeys.Control)
            //{
            //    if (Btn_Property8.IsEnabled)
            //        Btn_Property8_Click(sender, e);
            //}
        }

        private void Window_PreviewKeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Tab)
            {
                Btn_Function1.Focusable = true;
                Btn_Function1.Focus();
                return;
            }
            //if (programWindow != null)
            //{
            //    programWindow.Window_PreviewKeyUp(sender, e);
            //}
            try
            {
                if (Infopage != null && InfopageContainer.Visibility == Visibility.Visible)
                {
                    Infopage.PageKeyUp(sender, e);
                }
            }
            catch
            { }

            //if (simulatedWindow != null)
            //{
            //    simulatedWindow.Window_PreviewKeyUp(sender, e);
            //}
            //if (centerCorrectionWindow != null)
            //{
            //    centerCorrectionWindow.Window_PreviewKeyUp(sender, e);
            //}
        }

        public static int LeftAppointPathStatus = 1;
        private void Btn_LeftAppointPath_Click(object sender, RoutedEventArgs e)
        {
            if (LeftAppointPathStatus == 1)
            {
                LeftAppointPathStatus = 2;
                Btn_LeftAppointPath.Style = FindResource("ButtonStyle34") as Style;
                LeftAppointRow.Height = new GridLength(3, GridUnitType.Star);
                LeftCutAmountPopupGrid.Height = LeftCutAmountPopupGrid.Height * 5.1 / 2.1;
                //    LeftAppointDataGrid.ItemsSource = global.leftParameter.appointDt.DefaultView;
            }
            else
            {
                LeftAppointPathStatus = 1;
                Btn_LeftAppointPath.Style = FindResource("ButtonStyle33") as Style;
                LeftAppointRow.Height = new GridLength(0, GridUnitType.Star);
                LeftCutAmountPopupGrid.Height = LeftCutAmountPopupGrid.Height * 2.1 / 5.1;
            }
        }

        private void Cb_LeftAppoint_Checked(object sender, RoutedEventArgs e)
        {
            try
            {

                Tb_LeftStart.IsEnabled = false;
                Tb_LeftEnd.IsEnabled = false;
                //Cb_LeftAll.IsEnabled = false;
                Cb_LeftAll.IsChecked = false;
                //if (Convert.ToInt32(Tb_LeftStart.Text) != global.leftParameter.CutAmountStart || Convert.ToInt32(Tb_LeftEnd.Text) != global.leftParameter.CutAmountEnd || Cb_LeftAppoint.IsChecked != LeftAppointStatus)
                //{
                //global.leftParameter.appointDt.Rows.Clear();
                //for (int i = Convert.ToInt32(Tb_LeftStart.Text) - 1; i < Convert.ToInt32(Tb_LeftEnd.Text); i++)
                //{
                //    global.leftParameter.appointDt.Rows.Add(global.leftParameter.dt.Rows[i][0].ToString(), global.leftParameter.dt.Rows[i][1].ToString(), true, Convert.ToInt32(global.leftParameter.dt.Rows[i][11].ToString()));
                //}
                //}
                // LeftAppointDataGrid.ItemsSource = global.leftParameter.appointDt.DefaultView;
                LeftAppointDataGrid.UpdateLayout();
                LeftAppointStatus = true;
            }
            catch
            {
                ;
            }
        }

        public bool LeftAppointStatus;
        private void Cb_LeftAppoint_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                LeftAppointStatus = false;
                Tb_LeftStart.IsEnabled = true;
                Tb_LeftEnd.IsEnabled = true;
                Cb_LeftAll.IsEnabled = true;
                Cb_LeftAll.IsChecked = true;
                global.leftParameter.appointDt.Rows.Clear();
                LeftAppointDataGrid.ItemsSource = global.leftParameter.appointDt.DefaultView;
                LeftAppointDataGrid.UpdateLayout();
            }
            catch { }
        }

        private void LeftDgAppoint_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                System.Windows.Controls.CheckBox cb = sender as System.Windows.Controls.CheckBox;

                var cell = LeftAppointDataGrid.CurrentCell;//CurrentCell;
                if (cell.Item != null && cell.Column != null)
                {
                    int rowIndex = LeftAppointDataGrid.Items.IndexOf(cell.Item);
                    int columnIndex = cell.Column.DisplayIndex;
                    switch (Convert.ToInt32(global.leftParameter.appointDt.Rows[rowIndex][3]))
                    {
                        case 31:
                            global.leftParameter.appointDt.Rows[rowIndex + 1][2] = cb.IsChecked;
                            break;
                        case 32:
                            global.leftParameter.appointDt.Rows[rowIndex - 1][2] = cb.IsChecked;
                            break;
                        case 61:
                            global.leftParameter.appointDt.Rows[rowIndex + 1][2] = cb.IsChecked;
                            global.leftParameter.appointDt.Rows[rowIndex + 2][2] = cb.IsChecked;
                            break;
                        case 62:
                            global.leftParameter.appointDt.Rows[rowIndex + 1][2] = cb.IsChecked;
                            global.leftParameter.appointDt.Rows[rowIndex - 1][2] = cb.IsChecked;
                            break;
                        case 63:
                            global.leftParameter.appointDt.Rows[rowIndex - 2][2] = cb.IsChecked;
                            global.leftParameter.appointDt.Rows[rowIndex - 1][2] = cb.IsChecked;
                            break;
                    }
                    LeftAppointDataGrid.ItemsSource = global.leftParameter.appointDt.DefaultView;
                    LeftAppointDataGrid.UpdateLayout();
                }
            }
            catch { }
        }

        private void Cb_RightAppoint_Checked(object sender, RoutedEventArgs e)
        {
            try
            {

                Tb_RightStart.IsEnabled = false;
                Tb_RightEnd.IsEnabled = false;
                Cb_RightAll.IsChecked = false;
                //if (Convert.ToInt32(Tb_RightStart.Text) != global.rightParameter.CutAmountStart || Convert.ToInt32(Tb_RightEnd.Text) != global.rightParameter.CutAmountEnd || Cb_RightAppoint.IsChecked != RightAppointStatus)
                //{
                //    global.rightParameter.appointDt.Rows.Clear();
                //    for (int i = Convert.ToInt32(Tb_RightStart.Text) - 1; i < Convert.ToInt32(Tb_RightEnd.Text); i++)
                //    {
                //        global.rightParameter.appointDt.Rows.Add(global.rightParameter.dt.Rows[i][0].ToString(), global.rightParameter.dt.Rows[i][1].ToString(), true, Convert.ToInt32(global.rightParameter.dt.Rows[i][11].ToString()));
                //    }
                //}
                //RightAppointDataGrid.ItemsSource = global.rightParameter.appointDt.DefaultView;
                RightAppointDataGrid.UpdateLayout();
                RightAppointStatus = true;
            }
            catch { }
        }

        public bool RightAppointStatus;
        private void Cb_RightAppoint_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                RightAppointStatus = false;
                Tb_RightStart.IsEnabled = true;
                Tb_RightEnd.IsEnabled = true;
                Cb_RightAll.IsEnabled = true;
                Cb_RightAll.IsChecked = true;
                global.rightParameter.appointDt.Rows.Clear();
                RightAppointDataGrid.ItemsSource = global.rightParameter.appointDt.DefaultView;
                RightAppointDataGrid.UpdateLayout();
            }
            catch { }
        }

        public static int RightAppointPathStatus = 1;
        private void Btn_RightAppointPath_Click(object sender, RoutedEventArgs e)
        {
            if (RightAppointPathStatus == 1)
            {
                RightAppointPathStatus = 2;
                Btn_RightAppointPath.Style = FindResource("ButtonStyle34") as Style;
                RightAppointRow.Height = new GridLength(3, GridUnitType.Star);
                RightCutAmountPopupGrid.Height = RightCutAmountPopupGrid.Height * 5.1 / 2.1;
            }
            else
            {
                RightAppointPathStatus = 1;
                Btn_RightAppointPath.Style = FindResource("ButtonStyle33") as Style;
                RightAppointRow.Height = new GridLength(0, GridUnitType.Star);
                RightCutAmountPopupGrid.Height = RightCutAmountPopupGrid.Height * 2.1 / 5.1;
            }
        }

        private void InitCutAmount(bool isLeft)
        {
            var dataGrid = isLeft ? LeftAppointDataGrid : RightAppointDataGrid;
            var dataTable = isLeft ? global.leftParameter.dt : global.rightParameter.dt;

            int start = isLeft ? global.leftParameter.CutAmountStart : global.rightParameter.CutAmountStart;
            int end = isLeft ? global.leftParameter.CutAmountEnd : global.rightParameter.CutAmountEnd;
            start -= 1;
            end -= 1;

            (isLeft ? global.leftParameter.appointDt.Rows : global.rightParameter.appointDt.Rows).Clear();

            for (int i = 0; i < dataTable.Rows.Count; i++)
            {
                bool isSelect = i >= start && i <= end;
                if (isLeft)
                {
                    global.leftParameter.appointDt.Rows.Add(dataTable.Rows[i][0].ToString(),
                        dataTable.Rows[i][1].ToString(), isSelect,
                        Convert.ToInt32(dataTable.Rows[i][11].ToString()));
                }
                else
                {
                    global.rightParameter.appointDt.Rows.Add(dataTable.Rows[i][0].ToString(),
                        dataTable.Rows[i][1].ToString(), isSelect,
                        Convert.ToInt32(dataTable.Rows[i][11].ToString()));
                }
            }
            dataGrid.ItemsSource = (isLeft ? global.leftParameter.appointDt : global.rightParameter.appointDt).DefaultView;
        }

        private void RightDgAppoint_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                System.Windows.Controls.CheckBox cb = sender as System.Windows.Controls.CheckBox;

                var cell = RightAppointDataGrid.CurrentCell;//CurrentCell;
                if (cell.Item != null && cell.Column != null)
                {
                    int rowIndex = RightAppointDataGrid.Items.IndexOf(cell.Item);
                    int columnIndex = cell.Column.DisplayIndex;
                    switch (Convert.ToInt32(global.rightParameter.appointDt.Rows[rowIndex][3]))
                    {
                        case 31:
                            global.rightParameter.appointDt.Rows[rowIndex + 1][2] = cb.IsChecked;
                            break;
                        case 32:
                            global.rightParameter.appointDt.Rows[rowIndex - 1][2] = cb.IsChecked;
                            break;
                        case 61:
                            global.rightParameter.appointDt.Rows[rowIndex + 1][2] = cb.IsChecked;
                            global.rightParameter.appointDt.Rows[rowIndex + 2][2] = cb.IsChecked;
                            break;
                        case 62:
                            global.rightParameter.appointDt.Rows[rowIndex + 1][2] = cb.IsChecked;
                            global.rightParameter.appointDt.Rows[rowIndex - 1][2] = cb.IsChecked;
                            break;
                        case 63:
                            global.rightParameter.appointDt.Rows[rowIndex - 2][2] = cb.IsChecked;
                            global.rightParameter.appointDt.Rows[rowIndex - 1][2] = cb.IsChecked;
                            break;
                    }
                    RightAppointDataGrid.ItemsSource = global.rightParameter.appointDt.DefaultView;
                    RightAppointDataGrid.UpdateLayout();
                }
            }
            catch { }
        }

        private void Cb_RightMarkGroupSelect_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (Cb_RightMarkGroupSelect.SelectedIndex < 0)
                    return;
                Bitmap bitmap1 = (Bitmap)global.rightParameter.ImageMark1[Cb_RightMarkGroupSelect.SelectedIndex].Clone();
                if (bitmap1 != null)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        RightMarkImage1.Source = Common.Common.ToBitmapSource(bitmap1);

                    }));
                }
                Bitmap bitmap2 = (Bitmap)global.rightParameter.ImageMark2[Cb_RightMarkGroupSelect.SelectedIndex].Clone();
                if (bitmap2 != null)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        RightMarkImage2.Source = Common.Common.ToBitmapSource(bitmap2);

                    }));
                }
            }
            catch { }
        }

        private void Cb_LeftMarkGroupSelect_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (Cb_LeftMarkGroupSelect.SelectedIndex < 0)
                    return;
                Bitmap bitmap1 = (Bitmap)global.leftParameter.ImageMark1[Cb_LeftMarkGroupSelect.SelectedIndex].Clone();
                if (bitmap1 != null)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        LeftMarkImage1.Source = Common.Common.ToBitmapSource(bitmap1);

                    }));
                }
                Bitmap bitmap2 = (Bitmap)global.leftParameter.ImageMark2[Cb_LeftMarkGroupSelect.SelectedIndex].Clone();
                if (bitmap2 != null)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        LeftMarkImage2.Source = Common.Common.ToBitmapSource(bitmap2);

                    }));
                }
            }
            catch { }
        }

        private void RightDataGrid_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (!ProgramPage.INITCOMPLETE)
                    return;
                var hit = VisualTreeHelper.HitTest((Visual)sender, e.GetPosition((IInputElement)sender));
                DependencyObject dcell = VisualTreeHelper.GetParent(hit.VisualHit);
                while (dcell != null && !(dcell is System.Windows.Controls.DataGridCell)) dcell = VisualTreeHelper.GetParent(dcell);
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
                            Btn_RightGoTo.IsEnabled = false;
                            Btn_RightUpdate.IsEnabled = false;
                            Btn_RightDir.IsEnabled = false;
                            if (rowIndexM == 0)
                                Btn_RightUp.IsEnabled = false;
                            else
                                Btn_RightUp.IsEnabled = true;
                            if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                                Btn_RightDown.IsEnabled = false;
                            else
                                Btn_RightDown.IsEnabled = true;
                            if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                                Btn_RightDel.IsEnabled = false;
                            else
                                Btn_RightDel.IsEnabled = true;
                            RightDataGridMenuPopup.VerticalOffset = RightDataGridMenuPopupGrid.Height + 25;
                            RightDataGridMenuPopup.HorizontalOffset = targetCell.ActualWidth * (columnIndexM + 1);
                            RightDataGridMenuPopup.IsOpen = true;
                            RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                            break;
                        case 2:
                            Btn_RightGoTo.IsEnabled = false;
                            Btn_RightUpdate.IsEnabled = true;
                            Btn_RightDir.IsEnabled = false;
                            if (rowIndexM == 0)
                                Btn_RightUp.IsEnabled = false;
                            else
                                Btn_RightUp.IsEnabled = true;
                            if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                                Btn_RightDown.IsEnabled = false;
                            else
                                Btn_RightDown.IsEnabled = true;
                            if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                                Btn_RightDel.IsEnabled = false;
                            else
                                Btn_RightDel.IsEnabled = true;
                            RightDataGridMenuPopup.VerticalOffset = RightDataGridMenuPopupGrid.Height + 25;
                            RightDataGridMenuPopup.HorizontalOffset = targetCell.ActualWidth * (columnIndexM + 1);
                            RightDataGridMenuPopup.IsOpen = true;
                            RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                            break;
                        case 3:
                        case 4:
                            Btn_RightGoTo.IsEnabled = true;
                            Btn_RightUpdate.IsEnabled = true;
                            switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]))
                            {
                                case 1:
                                case 4:
                                case 5:
                                    Btn_RightDir.IsEnabled = true;
                                    break;
                                default:
                                    Btn_RightDir.IsEnabled = false;
                                    break;
                            }

                            if (rowIndexM == 0)
                                Btn_RightUp.IsEnabled = false;
                            else
                                Btn_RightUp.IsEnabled = true;
                            if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                                Btn_RightDown.IsEnabled = false;
                            else
                                Btn_RightDown.IsEnabled = true;
                            if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                                Btn_RightDel.IsEnabled = false;
                            else
                                Btn_RightDel.IsEnabled = true;
                            RightDataGridMenuPopup.VerticalOffset = RightDataGridMenuPopupGrid.Height + 25;
                            RightDataGridMenuPopup.HorizontalOffset = targetCell.ActualWidth * (columnIndexM + 1);
                            RightDataGridMenuPopup.IsOpen = true;
                            RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                            break;
                        case 5:
                        case 6:

                            switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]))
                            {
                                case 1:
                                case 2:
                                case 31:
                                case 32:
                                case 61:
                                case 62:
                                case 63:
                                    Btn_RightGoTo.IsEnabled = false;
                                    Btn_RightUpdate.IsEnabled = false;
                                    break;
                                case 4:
                                case 5:
                                    Btn_RightGoTo.IsEnabled = true;
                                    Btn_RightUpdate.IsEnabled = true;
                                    break;
                            }
                            switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]))
                            {
                                case 1:
                                case 4:
                                case 5:
                                    Btn_RightDir.IsEnabled = true;
                                    break;
                                default:
                                    Btn_RightDir.IsEnabled = false;
                                    break;
                            }

                            if (rowIndexM == 0)
                                Btn_RightUp.IsEnabled = false;
                            else
                                Btn_RightUp.IsEnabled = true;
                            if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                                Btn_RightDown.IsEnabled = false;
                            else
                                Btn_RightDown.IsEnabled = true;
                            if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                                Btn_RightDel.IsEnabled = false;
                            else
                                Btn_RightDel.IsEnabled = true;
                            RightDataGridMenuPopup.VerticalOffset = RightDataGridMenuPopupGrid.Height + 25;
                            RightDataGridMenuPopup.HorizontalOffset = targetCell.ActualWidth * (columnIndexM + 1);
                            RightDataGridMenuPopup.IsOpen = true;
                            RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                            break;
                        case 7:
                        case 8:
                            switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]))
                            {
                                case 1:
                                case 31:
                                case 32:
                                case 61:
                                case 62:
                                case 63:
                                case 4:
                                case 5:
                                    Btn_RightGoTo.IsEnabled = true;
                                    Btn_RightUpdate.IsEnabled = true;
                                    break;
                                case 2:
                                    Btn_RightGoTo.IsEnabled = false;
                                    Btn_RightUpdate.IsEnabled = false;
                                    break;
                            }
                            switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]))
                            {
                                case 1:
                                case 4:
                                case 5:
                                    Btn_RightDir.IsEnabled = true;
                                    break;
                                default:
                                    Btn_RightDir.IsEnabled = false;
                                    break;
                            }
                            if (rowIndexM == 0)
                                Btn_RightUp.IsEnabled = false;
                            else
                                Btn_RightUp.IsEnabled = true;
                            if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                                Btn_RightDown.IsEnabled = false;
                            else
                                Btn_RightDown.IsEnabled = true;
                            if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                                Btn_RightDel.IsEnabled = false;
                            else
                                Btn_RightDel.IsEnabled = true;
                            RightDataGridMenuPopup.VerticalOffset = RightDataGridMenuPopupGrid.Height + 25;
                            RightDataGridMenuPopup.HorizontalOffset = targetCell.ActualWidth * (columnIndexM + 1);
                            RightDataGridMenuPopup.IsOpen = true;
                            RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                            break;
                        case 9:
                            Btn_RightGoTo.IsEnabled = false;
                            Btn_RightUpdate.IsEnabled = true;
                            Btn_RightDir.IsEnabled = false;
                            if (rowIndexM == 0)
                                Btn_RightUp.IsEnabled = false;
                            else
                                Btn_RightUp.IsEnabled = true;
                            if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                                Btn_RightDown.IsEnabled = false;
                            else
                                Btn_RightDown.IsEnabled = true;
                            if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                                Btn_RightDel.IsEnabled = false;
                            else
                                Btn_RightDel.IsEnabled = true;
                            RightDataGridMenuPopup.VerticalOffset = RightDataGridMenuPopupGrid.Height + 25;
                            RightDataGridMenuPopup.HorizontalOffset = RightDataGrid.ActualWidth - RightDataGridMenuPopupGrid.Width;
                            RightDataGridMenuPopup.IsOpen = true;
                            RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                            break;
                        case 10:
                            Btn_RightGoTo.IsEnabled = false;
                            Btn_RightUpdate.IsEnabled = true;
                            Btn_RightDir.IsEnabled = false;
                            if (rowIndexM == 0)
                                Btn_RightUp.IsEnabled = false;
                            else
                                Btn_RightUp.IsEnabled = true;
                            if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                                Btn_RightDown.IsEnabled = false;
                            else
                                Btn_RightDown.IsEnabled = true;
                            if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                                Btn_RightDel.IsEnabled = false;
                            else
                                Btn_RightDel.IsEnabled = true;
                            RightDataGridMenuPopup.VerticalOffset = RightDataGridMenuPopupGrid.Height + 25;
                            RightDataGridMenuPopup.HorizontalOffset = RightDataGrid.ActualWidth - RightDataGridMenuPopupGrid.Width;
                            RightDataGridMenuPopup.IsOpen = true;
                            RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                            break;
                    }
                }
            }
            catch (Exception ex) 
            {
                MyLog.ErrLog(" ERR:" + ex);
            }
        }

        private void Btn_RightX_Click(object sender, RoutedEventArgs e)
        {
            RightDataGridMenuPopup.IsOpen = false;
        }

        public void RefreshDataGridMenuPos(int PlatIndex, int PathIndex, int ColIndex)
        {
            try
            {
                if (PlatIndex == 1)
                {
                    LeftDataGrid.SelectedCells.Clear();
                    LeftDataGrid.CurrentCell = new DataGridCellInfo(LeftDataGrid.Items[PathIndex], LeftDataGrid.Columns[ColIndex]);
                    LeftDataGrid.SelectedCells.Add(LeftDataGrid.CurrentCell);
                    for (int i = 0; i < LeftDataGrid.Items.Count; i++)
                    {
                        if (i == PathIndex)
                        {
                            var row = LeftDataGrid.ItemContainerGenerator.ContainerFromItem(LeftDataGrid.Items[PathIndex]) as DataGridRow;
                            if (row != null)
                                row.Background = new SolidColorBrush(Colors.Yellow);
                        }
                        else
                        {
                            var row = LeftDataGrid.ItemContainerGenerator.ContainerFromItem(LeftDataGrid.Items[i]) as DataGridRow;
                            if (row != null)
                                row.Background = new SolidColorBrush(Colors.White);
                        }
                    }
                    this.LeftDataGrid.ScrollIntoView(LeftDataGrid.Items[PathIndex]);
                }
                else if (PlatIndex == 2)
                {
                    RightDataGrid.SelectedCells.Clear();
                    RightDataGrid.CurrentCell = new DataGridCellInfo(RightDataGrid.Items[PathIndex], RightDataGrid.Columns[ColIndex]);
                    RightDataGrid.SelectedCells.Add(RightDataGrid.CurrentCell);
                    for (int i = 0; i < RightDataGrid.Items.Count; i++)
                    {
                        if (i == PathIndex)
                        {
                            var row = RightDataGrid.ItemContainerGenerator.ContainerFromItem(RightDataGrid.Items[PathIndex]) as DataGridRow;
                            if (row != null)
                                row.Background = new SolidColorBrush(Colors.Yellow);
                        }
                        else
                        {
                            var row = RightDataGrid.ItemContainerGenerator.ContainerFromItem(RightDataGrid.Items[i]) as DataGridRow;
                            if (row != null)
                                row.Background = new SolidColorBrush(Colors.White);
                        }
                    }
                    this.RightDataGrid.ScrollIntoView(RightDataGrid.Items[PathIndex]);
                }
            }
            catch { }
        }

        private void Btn_RightUp_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                rowIndexM--;
                switch (columnIndexM)
                {
                    case 0:
                    case 1:
                        Btn_RightGoTo.IsEnabled = false;
                        Btn_RightUpdate.IsEnabled = false;
                        Btn_RightDir.IsEnabled = false;
                        if (rowIndexM == 0)
                            Btn_RightUp.IsEnabled = false;
                        else
                            Btn_RightUp.IsEnabled = true;
                        if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                            Btn_RightDown.IsEnabled = false;
                        else
                            Btn_RightDown.IsEnabled = true;
                        if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_RightDel.IsEnabled = false;
                        else
                            Btn_RightDel.IsEnabled = true;
                        RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                        break;
                    case 2:
                        Btn_RightGoTo.IsEnabled = false;
                        Btn_RightUpdate.IsEnabled = true;
                        Btn_RightDir.IsEnabled = false;
                        if (rowIndexM == 0)
                            Btn_RightUp.IsEnabled = false;
                        else
                            Btn_RightUp.IsEnabled = true;
                        if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                            Btn_RightDown.IsEnabled = false;
                        else
                            Btn_RightDown.IsEnabled = true;
                        if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_RightDel.IsEnabled = false;
                        else
                            Btn_RightDel.IsEnabled = true;
                        RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                        break;
                    case 3:
                    case 4:
                        Btn_RightGoTo.IsEnabled = true;
                        Btn_RightUpdate.IsEnabled = true;
                        switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 4:
                            case 5:
                                Btn_RightDir.IsEnabled = true;
                                break;
                            default:
                                Btn_RightDir.IsEnabled = false;
                                break;
                        }
                        if (rowIndexM == 0)
                            Btn_RightUp.IsEnabled = false;
                        else
                            Btn_RightUp.IsEnabled = true;
                        if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                            Btn_RightDown.IsEnabled = false;
                        else
                            Btn_RightDown.IsEnabled = true;
                        if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_RightDel.IsEnabled = false;
                        else
                            Btn_RightDel.IsEnabled = true;
                        RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                        break;
                    case 5:
                    case 6:
                        switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 2:
                            case 31:
                            case 32:
                            case 61:
                            case 62:
                            case 63:
                                Btn_RightGoTo.IsEnabled = false;
                                Btn_RightUpdate.IsEnabled = false;
                                break;
                            case 4:
                            case 5:
                                Btn_RightGoTo.IsEnabled = true;
                                Btn_RightUpdate.IsEnabled = true;
                                break;
                        }
                        switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 4:
                            case 5:
                                Btn_RightDir.IsEnabled = true;
                                break;
                            default:
                                Btn_RightDir.IsEnabled = false;
                                break;
                        }
                        if (rowIndexM == 0)
                            Btn_RightUp.IsEnabled = false;
                        else
                            Btn_RightUp.IsEnabled = true;
                        if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                            Btn_RightDown.IsEnabled = false;
                        else
                            Btn_RightDown.IsEnabled = true;
                        if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_RightDel.IsEnabled = false;
                        else
                            Btn_RightDel.IsEnabled = true;
                        RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                        break;
                    case 7:
                    case 8:
                        switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 31:
                            case 32:
                            case 61:
                            case 62:
                            case 63:
                            case 4:
                            case 5:
                                Btn_RightGoTo.IsEnabled = true;
                                Btn_RightUpdate.IsEnabled = true;
                                break;
                            case 2:
                                Btn_RightGoTo.IsEnabled = false;
                                Btn_RightUpdate.IsEnabled = false;
                                break;
                        }
                        switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 4:
                            case 5:
                                Btn_RightDir.IsEnabled = true;
                                break;
                            default:
                                Btn_RightDir.IsEnabled = false;
                                break;
                        }
                        if (rowIndexM == 0)
                            Btn_RightUp.IsEnabled = false;
                        else
                            Btn_RightUp.IsEnabled = true;
                        if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                            Btn_RightDown.IsEnabled = false;
                        else
                            Btn_RightDown.IsEnabled = true;
                        if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_RightDel.IsEnabled = false;
                        else
                            Btn_RightDel.IsEnabled = true;
                        RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                        break;
                    case 9:
                        Btn_RightGoTo.IsEnabled = false;
                        Btn_RightUpdate.IsEnabled = true;
                        Btn_RightDir.IsEnabled = false;
                        if (rowIndexM == 0)
                            Btn_RightUp.IsEnabled = false;
                        else
                            Btn_RightUp.IsEnabled = true;
                        if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                            Btn_RightDown.IsEnabled = false;
                        else
                            Btn_RightDown.IsEnabled = true;
                        if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_RightDel.IsEnabled = false;
                        else
                            Btn_RightDel.IsEnabled = true;
                        RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                        break;
                    case 10:
                        Btn_RightGoTo.IsEnabled = false;
                        Btn_RightUpdate.IsEnabled = true;
                        Btn_RightDir.IsEnabled = false;
                        if (rowIndexM == 0)
                            Btn_RightUp.IsEnabled = false;
                        else
                            Btn_RightUp.IsEnabled = true;
                        if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                            Btn_RightDown.IsEnabled = false;
                        else
                            Btn_RightDown.IsEnabled = true;
                        if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_RightDel.IsEnabled = false;
                        else
                            Btn_RightDel.IsEnabled = true;
                        RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                        break;
                }

                //获取当前行数据类型
                //获取上一行数据类型
                int startIndex = rowIndexM + 1;
                int endIndex = rowIndexM + 1;
                int insertIndex = rowIndexM;
                int currType = Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM + 1][11]);
                int prType = Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]);
                //计算当前起始、终止索引
                Common.Common.GetStartAndEndIndex(currType, rowIndexM, ref startIndex, ref endIndex);
                //获取插入索引
                insertIndex = Common.Common.GetInsertIndex(global.rightParameter.dt, rowIndexM, prType, 1);
                Common.Common.DataTableMoveUp(global.rightParameter.dt, startIndex, endIndex, insertIndex);
                Common.Common.SaveProductData(false);
                RightDataGridMenuPopup.IsOpen = false;
            }
            catch { }
        }

        private void Btn_RightDown_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                rowIndexM++;
                switch (columnIndexM)
                {
                    case 0:
                    case 1:
                        Btn_RightGoTo.IsEnabled = false;
                        Btn_RightUpdate.IsEnabled = false;
                        Btn_RightDir.IsEnabled = false;
                        if (rowIndexM == 0)
                            Btn_RightUp.IsEnabled = false;
                        else
                            Btn_RightUp.IsEnabled = true;
                        if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                            Btn_RightDown.IsEnabled = false;
                        else
                            Btn_RightDown.IsEnabled = true;
                        if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_RightDel.IsEnabled = false;
                        else
                            Btn_RightDel.IsEnabled = true;
                        RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                        break;
                    case 2:
                        Btn_RightGoTo.IsEnabled = false;
                        Btn_RightUpdate.IsEnabled = true;
                        Btn_RightDir.IsEnabled = false;
                        if (rowIndexM == 0)
                            Btn_RightUp.IsEnabled = false;
                        else
                            Btn_RightUp.IsEnabled = true;
                        if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                            Btn_RightDown.IsEnabled = false;
                        else
                            Btn_RightDown.IsEnabled = true;
                        if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_RightDel.IsEnabled = false;
                        else
                            Btn_RightDel.IsEnabled = true;
                        RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                        break;
                    case 3:
                    case 4:
                        Btn_RightGoTo.IsEnabled = true;
                        Btn_RightUpdate.IsEnabled = true;
                        switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 4:
                            case 5:
                                Btn_RightDir.IsEnabled = true;
                                break;
                            default:
                                Btn_RightDir.IsEnabled = false;
                                break;
                        }
                        if (rowIndexM == 0)
                            Btn_RightUp.IsEnabled = false;
                        else
                            Btn_RightUp.IsEnabled = true;
                        if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                            Btn_RightDown.IsEnabled = false;
                        else
                            Btn_RightDown.IsEnabled = true;
                        if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_RightDel.IsEnabled = false;
                        else
                            Btn_RightDel.IsEnabled = true;
                        RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                        break;
                    case 5:
                    case 6:
                        switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 2:
                            case 31:
                            case 32:
                            case 61:
                            case 62:
                            case 63:
                                Btn_RightGoTo.IsEnabled = false;
                                Btn_RightUpdate.IsEnabled = false;
                                break;
                            case 4:
                            case 5:
                                Btn_RightGoTo.IsEnabled = true;
                                Btn_RightUpdate.IsEnabled = true;
                                break;
                        }
                        switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 4:
                            case 5:
                                Btn_RightDir.IsEnabled = true;
                                break;
                            default:
                                Btn_RightDir.IsEnabled = false;
                                break;
                        }
                        if (rowIndexM == 0)
                            Btn_RightUp.IsEnabled = false;
                        else
                            Btn_RightUp.IsEnabled = true;
                        if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                            Btn_RightDown.IsEnabled = false;
                        else
                            Btn_RightDown.IsEnabled = true;
                        if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_RightDel.IsEnabled = false;
                        else
                            Btn_RightDel.IsEnabled = true;
                        RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                        break;
                    case 7:
                    case 8:
                        switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 31:
                            case 32:
                            case 61:
                            case 62:
                            case 63:
                            case 4:
                            case 5:
                                Btn_RightGoTo.IsEnabled = true;
                                Btn_RightUpdate.IsEnabled = true;
                                break;
                            case 2:
                                Btn_RightGoTo.IsEnabled = false;
                                Btn_RightUpdate.IsEnabled = false;
                                break;
                        }
                        switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 4:
                            case 5:
                                Btn_RightDir.IsEnabled = true;
                                break;
                            default:
                                Btn_RightDir.IsEnabled = false;
                                break;
                        }
                        if (rowIndexM == 0)
                            Btn_RightUp.IsEnabled = false;
                        else
                            Btn_RightUp.IsEnabled = true;
                        if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                            Btn_RightDown.IsEnabled = false;
                        else
                            Btn_RightDown.IsEnabled = true;
                        if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_RightDel.IsEnabled = false;
                        else
                            Btn_RightDel.IsEnabled = true;
                        RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                        break;
                    case 9:
                        Btn_RightGoTo.IsEnabled = false;
                        Btn_RightUpdate.IsEnabled = true;
                        Btn_RightDir.IsEnabled = false;
                        if (rowIndexM == 0)
                            Btn_RightUp.IsEnabled = false;
                        else
                            Btn_RightUp.IsEnabled = true;
                        if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                            Btn_RightDown.IsEnabled = false;
                        else
                            Btn_RightDown.IsEnabled = true;
                        if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_RightDel.IsEnabled = false;
                        else
                            Btn_RightDel.IsEnabled = true;
                        RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                        break;
                    case 10:
                        Btn_RightGoTo.IsEnabled = false;
                        Btn_RightUpdate.IsEnabled = true;
                        Btn_RightDir.IsEnabled = false;
                        if (rowIndexM == 0)
                            Btn_RightUp.IsEnabled = false;
                        else
                            Btn_RightUp.IsEnabled = true;
                        if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                            Btn_RightDown.IsEnabled = false;
                        else
                            Btn_RightDown.IsEnabled = true;
                        if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_RightDel.IsEnabled = false;
                        else
                            Btn_RightDel.IsEnabled = true;
                        RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                        break;
                }
                //获取当前行数据类型
                //获取上一行数据类型
                int startIndex = rowIndexM - 1;
                int endIndex = rowIndexM - 1;
                int insertIndex = rowIndexM;
                int currType = Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM - 1][11]);
                int nextType = Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]);
                //计算当前起始、终止索引
                Common.Common.GetStartAndEndIndex(currType, rowIndexM - 2, ref startIndex, ref endIndex);
                //获取插入索引
                insertIndex = Common.Common.GetInsertIndex(global.rightParameter.dt, rowIndexM, nextType, 2);
                Common.Common.DataTableMoveDown(global.rightParameter.dt, startIndex, endIndex, insertIndex);
                Common.Common.SaveProductData(false);
                RightDataGridMenuPopup.IsOpen = false;
            }
            catch
            {
            }
        }

        private void Btn_RightDel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]))
                {
                    case 1:
                    case 2:
                    case 4:
                    case 5:
                    case 100:
                        if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][2]) == 100)
                        {
                            //删除切割检测数据
                            global.rightParameter.NewVisionCut.Remove(global.rightParameter.dt.Rows[rowIndexM][14].ToString());
                        }
                        global.rightParameter.dt.Rows.RemoveAt(rowIndexM);
                        for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                            global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                        if (rowIndexM > 0)
                            rowIndexM--;
                        break;
                    case 31:
                        global.rightParameter.dt.Rows.RemoveAt(rowIndexM + 1);
                        global.rightParameter.dt.Rows.RemoveAt(rowIndexM);
                        for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                            global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                        if (rowIndexM > 0)
                            rowIndexM--;
                        break;
                    case 32:
                        global.rightParameter.dt.Rows.RemoveAt(rowIndexM);
                        global.rightParameter.dt.Rows.RemoveAt(rowIndexM - 1);
                        for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                            global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                        if (rowIndexM - 1 > 0)
                            rowIndexM -= 2;
                        break;
                    case 61:
                        global.rightParameter.dt.Rows.RemoveAt(rowIndexM + 2);
                        global.rightParameter.dt.Rows.RemoveAt(rowIndexM + 1);
                        global.rightParameter.dt.Rows.RemoveAt(rowIndexM);
                        for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                            global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                        if (rowIndexM > 0)
                            rowIndexM--;
                        break;
                    case 62:
                        global.rightParameter.dt.Rows.RemoveAt(rowIndexM + 1);
                        global.rightParameter.dt.Rows.RemoveAt(rowIndexM);
                        global.rightParameter.dt.Rows.RemoveAt(rowIndexM - 1);
                        for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                            global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                        if (rowIndexM - 1 > 0)
                            rowIndexM -= 2;

                        break;
                    case 63:
                        global.rightParameter.dt.Rows.RemoveAt(rowIndexM);
                        global.rightParameter.dt.Rows.RemoveAt(rowIndexM - 1);
                        global.rightParameter.dt.Rows.RemoveAt(rowIndexM - 2);
                        for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                            global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                        if (rowIndexM - 2 > 0)
                            rowIndexM -= 3;
                        break;
                }
                switch (columnIndexM)
                {
                    case 0:
                    case 1:
                        Btn_RightGoTo.IsEnabled = false;
                        Btn_RightUpdate.IsEnabled = false;
                        Btn_RightDir.IsEnabled = false;
                        if (rowIndexM == 0)
                            Btn_RightUp.IsEnabled = false;
                        else
                            Btn_RightUp.IsEnabled = true;
                        if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                            Btn_RightDown.IsEnabled = false;
                        else
                            Btn_RightDown.IsEnabled = true;
                        if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_RightDel.IsEnabled = false;
                        else
                            Btn_RightDel.IsEnabled = true;
                        RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                        break;
                    case 2:
                        Btn_RightGoTo.IsEnabled = false;
                        Btn_RightUpdate.IsEnabled = true;
                        Btn_RightDir.IsEnabled = false;
                        if (rowIndexM == 0)
                            Btn_RightUp.IsEnabled = false;
                        else
                            Btn_RightUp.IsEnabled = true;
                        if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                            Btn_RightDown.IsEnabled = false;
                        else
                            Btn_RightDown.IsEnabled = true;
                        if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_RightDel.IsEnabled = false;
                        else
                            Btn_RightDel.IsEnabled = true;
                        RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                        break;
                    case 3:
                    case 4:
                        Btn_RightGoTo.IsEnabled = true;
                        Btn_RightUpdate.IsEnabled = true;
                        switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 4:
                            case 5:
                                Btn_RightDir.IsEnabled = true;
                                break;
                            default:
                                Btn_RightDir.IsEnabled = false;
                                break;
                        }
                        if (rowIndexM == 0)
                            Btn_RightUp.IsEnabled = false;
                        else
                            Btn_RightUp.IsEnabled = true;
                        if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                            Btn_RightDown.IsEnabled = false;
                        else
                            Btn_RightDown.IsEnabled = true;
                        if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_RightDel.IsEnabled = false;
                        else
                            Btn_RightDel.IsEnabled = true;
                        RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                        break;
                    case 5:
                    case 6:
                        switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 2:
                            case 31:
                            case 32:
                            case 61:
                            case 62:
                            case 63:
                                Btn_RightGoTo.IsEnabled = false;
                                Btn_RightUpdate.IsEnabled = false;
                                break;
                            case 4:
                            case 5:
                                Btn_RightGoTo.IsEnabled = true;
                                Btn_RightUpdate.IsEnabled = true;
                                break;
                        }
                        switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 4:
                            case 5:
                                Btn_RightDir.IsEnabled = true;
                                break;
                            default:
                                Btn_RightDir.IsEnabled = false;
                                break;
                        }
                        if (rowIndexM == 0)
                            Btn_RightUp.IsEnabled = false;
                        else
                            Btn_RightUp.IsEnabled = true;
                        if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                            Btn_RightDown.IsEnabled = false;
                        else
                            Btn_RightDown.IsEnabled = true;
                        if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_RightDel.IsEnabled = false;
                        else
                            Btn_RightDel.IsEnabled = true;
                        RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                        break;
                    case 7:
                    case 8:
                        switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 31:
                            case 32:
                            case 61:
                            case 62:
                            case 63:
                            case 4:
                            case 5:
                                Btn_RightGoTo.IsEnabled = true;
                                Btn_RightUpdate.IsEnabled = true;
                                break;
                            case 2:
                                Btn_RightGoTo.IsEnabled = false;
                                Btn_RightUpdate.IsEnabled = false;
                                break;
                        }
                        switch (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]))
                        {
                            case 1:
                            case 4:
                            case 5:
                                Btn_RightDir.IsEnabled = true;
                                break;
                            default:
                                Btn_RightDir.IsEnabled = false;
                                break;
                        }
                        if (rowIndexM == 0)
                            Btn_RightUp.IsEnabled = false;
                        else
                            Btn_RightUp.IsEnabled = true;
                        if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                            Btn_RightDown.IsEnabled = false;
                        else
                            Btn_RightDown.IsEnabled = true;
                        if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_RightDel.IsEnabled = false;
                        else
                            Btn_RightDel.IsEnabled = true;
                        RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                        break;
                    case 9:
                        Btn_RightGoTo.IsEnabled = false;
                        Btn_RightUpdate.IsEnabled = true;
                        Btn_RightDir.IsEnabled = false;
                        if (rowIndexM == 0)
                            Btn_RightUp.IsEnabled = false;
                        else
                            Btn_RightUp.IsEnabled = true;
                        if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                            Btn_RightDown.IsEnabled = false;
                        else
                            Btn_RightDown.IsEnabled = true;
                        if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_RightDel.IsEnabled = false;
                        else
                            Btn_RightDel.IsEnabled = true;
                        RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                        break;
                    case 10:
                        Btn_RightGoTo.IsEnabled = false;
                        Btn_RightUpdate.IsEnabled = true;
                        Btn_RightDir.IsEnabled = false;
                        if (rowIndexM == 0)
                            Btn_RightUp.IsEnabled = false;
                        else
                            Btn_RightUp.IsEnabled = true;
                        if (rowIndexM == global.rightParameter.dt.Rows.Count - 1)
                            Btn_RightDown.IsEnabled = false;
                        else
                            Btn_RightDown.IsEnabled = true;
                        if (Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_RightDel.IsEnabled = false;
                        else
                            Btn_RightDel.IsEnabled = true;
                        RefreshDataGridMenuPos(2, rowIndexM, columnIndexM);
                        break;
                }
                RefreshDataGridFun();
                RightDataGridMenuPopup.IsOpen = false;
            }
            catch { }
        }

        private void Btn_RightUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                switch (columnIndexM)
                {
                    case 2:
                        //获取当前档案刀具类型
                        CutterType cutterModel = (CutterType)Convert.ToInt32(global.rightParameter.dt.Rows[rowIndexM][13].ToString());
                        if (cutterModel == CutterType.Saw)
                        {
                            Cb_Return2.Visibility = Visibility.Collapsed;
                            Cb_Again2.Visibility = Visibility.Collapsed;
                        }
                        else
                        {
                            Cb_Return2.Visibility = Visibility.Visible;
                            Cb_Again2.Visibility = Visibility.Visible;
                        }
                        RightDataGridMenuPopup.IsOpen = false;
                        RightDataGridModePopup.VerticalOffset = RightDataGridModePopupGrid.Height / 2;
                        RightDataGridModePopup.HorizontalOffset = Mouse.GetPosition(RightDataGrid).X;
                        RightDataGridModePopup.IsOpen = true;
                        Tb_RightStart1.Text = (rowIndexM + 1).ToString();
                        Tb_RightEnd1.Text = (rowIndexM + 1).ToString();

                        //获取当前行模式 
                        int model = Convert.ToInt32((global.rightParameter.dt.Rows[rowIndexM][2]).ToString(), 16);
                        bool plunge = false, back = false, return1 = false, again = false;
                        Common.Common.GetPatternTypeCheck((PatiernType)model, ref plunge, ref back, ref return1, ref again);
                        Cb_PlungeCutCheck2.IsChecked = plunge;
                        Cb_BackCutCheck2.IsChecked = back;
                        Cb_Return2.IsChecked = return1;
                        Cb_Again2.IsChecked = again;

                        if (Convert.ToInt32(Tb_RightStart1.Text) == Convert.ToInt32(Tb_RightEnd1.Text))
                        {
                            Tb_UpdateCount.Text = Lang.T("目前正在修改第") + Tb_RightStart1.Text + Lang.T("笔");
                        }
                        else
                        {
                            Tb_UpdateCount.Text = Lang.T("目前正在修改第") + Tb_RightStart1.Text + Lang.T("笔到第") + Tb_RightEnd1.Text + Lang.T("笔");
                        }
                        break;
                    case 3:
                    case 4:
                        RightDataGridMenuPopup.IsOpen = false;
                        RightDataGridPosPopup.VerticalOffset = RightDataGridPosPopupGrid.Height / 2;
                        RightDataGridPosPopup.HorizontalOffset = Mouse.GetPosition(RightDataGrid).X;
                        RightDataGridPosPopup.IsOpen = true;
                        Tb_UpdatePos.Text = Lang.T("目前正在修改第") + (rowIndexM + 1).ToString() + Lang.T("笔");
                        break;
                    case 5:
                    case 6:
                        RightDataGridMenuPopup.IsOpen = false;
                        RightDataGridPosPopup.VerticalOffset = RightDataGridPosPopupGrid.Height / 2;
                        RightDataGridPosPopup.HorizontalOffset = Mouse.GetPosition(RightDataGrid).X;
                        RightDataGridPosPopup.IsOpen = true;
                        Tb_UpdatePos.Text = Lang.T("目前正在修改第") + (rowIndexM + 1).ToString() + Lang.T("笔");
                        break;
                    case 7:
                    case 8:
                        RightDataGridMenuPopup.IsOpen = false;
                        RightDataGridPosPopup.VerticalOffset = RightDataGridPosPopupGrid.Height / 2;
                        RightDataGridPosPopup.HorizontalOffset = Mouse.GetPosition(RightDataGrid).X;
                        RightDataGridPosPopup.IsOpen = true;
                        Tb_UpdatePos.Text = Lang.T("目前正在修改第") + (rowIndexM + 1).ToString() + Lang.T("笔");
                        break;
                    case 9:
                        RightDataGridMenuPopup.IsOpen = false;
                        RightDataGridSpeedPopup.VerticalOffset = RightDataGridSpeedPopupGrid.Height / 2;
                        RightDataGridSpeedPopup.HorizontalOffset = Mouse.GetPosition(RightDataGrid).X;
                        RightDataGridSpeedPopup.IsOpen = true;
                        Tb_RightStart2.Text = (rowIndexM + 1).ToString();
                        Tb_RightEnd2.Text = (rowIndexM + 1).ToString();
                        Tb_RightSpeed.Text = global.rightParameter.dt.Rows[rowIndexM][9].ToString();
                        break;
                    case 10:
                        RightDataGridMenuPopup.IsOpen = false;
                        RightDataGridGriffePopup.VerticalOffset = RightDataGridGriffePopupGrid.Height / 2;
                        RightDataGridGriffePopup.HorizontalOffset = Mouse.GetPosition(RightDataGrid).X;
                        RightDataGridGriffePopup.IsOpen = true;
                        Tb_RightStart3.Text = (rowIndexM + 1).ToString();
                        Tb_RightEnd3.Text = (rowIndexM + 1).ToString();
                        Tb_RightGriffe.Text = global.rightParameter.dt.Rows[rowIndexM][10].ToString();
                        break;
                }
                RightDataGridMenuPopup.IsOpen = false;
            }
            catch { }
        }

        private void Tb_RightStart1_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_RightStart1.Text) < 1 || Convert.ToInt32(Tb_RightStart1.Text) > global.rightParameter.dt.Rows.Count)
                {
                    Tb_RightStart1.Text = "1";
                }

            }
            catch { }
        }

        private void Tb_RightEnd1_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_RightEnd1.Text) < 1 || Convert.ToInt32(Tb_RightEnd1.Text) > global.rightParameter.dt.Rows.Count)
                {
                    if (global.rightParameter.dt.Rows.Count > 0)
                        Tb_RightEnd1.Text = global.rightParameter.dt.Rows.Count.ToString();
                }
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

        private void Cb_RightAll1_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_RightStart1.Text = "1";
                Tb_RightStart1.IsEnabled = false;
                Tb_RightEnd1.Text = global.rightParameter.dt.Rows.Count.ToString();
                Tb_RightEnd1.IsEnabled = false;
            }
            catch
            { }
        }

        private void Cb_RightAll1_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_RightStart1.Text = "1";
                Tb_RightStart1.IsEnabled = true;
                Tb_RightEnd1.Text = global.rightParameter.dt.Rows.Count.ToString();
                Tb_RightEnd1.IsEnabled = true;
            }
            catch
            { }
        }

        private void Btn_RightModeOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_RightStart1.Text) > Convert.ToInt32(Tb_RightEnd1.Text))
                {
                    ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("起始编号不能大于结束编号"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                    return;
                }
                for (int i = Convert.ToInt32(Tb_RightStart1.Text) - 1; i < Convert.ToInt32(Tb_RightEnd1.Text); i++)
                {
                    switch (Convert.ToInt32(global.rightParameter.dt.Rows[i][11]))
                    {
                        case 1:
                        case 2:
                        case 4:
                        case 5:
                            global.rightParameter.dt.Rows[i][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck2.IsChecked, (bool)Cb_BackCutCheck2.IsChecked,
                               (bool)Cb_Return2.IsChecked, (bool)Cb_Again2.IsChecked, false);
                            break;
                        case 31:
                            global.rightParameter.dt.Rows[i][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck2.IsChecked, (bool)Cb_BackCutCheck2.IsChecked,
                               (bool)Cb_Return2.IsChecked, (bool)Cb_Again2.IsChecked, false);
                            global.rightParameter.dt.Rows[i + 1][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck2.IsChecked, (bool)Cb_BackCutCheck2.IsChecked,
                             (bool)Cb_Return2.IsChecked, (bool)Cb_Again2.IsChecked, false);
                            break;
                        case 32:
                            global.rightParameter.dt.Rows[i][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck2.IsChecked, (bool)Cb_BackCutCheck2.IsChecked,
                           (bool)Cb_Return2.IsChecked, (bool)Cb_Again2.IsChecked, false);
                            global.rightParameter.dt.Rows[i - 1][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck2.IsChecked, (bool)Cb_BackCutCheck2.IsChecked,
                             (bool)Cb_Return2.IsChecked, (bool)Cb_Again2.IsChecked, false);
                            break;
                        case 61:
                            global.rightParameter.dt.Rows[i][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck2.IsChecked, (bool)Cb_BackCutCheck2.IsChecked,
                            (bool)Cb_Return2.IsChecked, (bool)Cb_Again2.IsChecked, false);
                            global.rightParameter.dt.Rows[i + 1][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck2.IsChecked, (bool)Cb_BackCutCheck2.IsChecked,
                             (bool)Cb_Return2.IsChecked, (bool)Cb_Again2.IsChecked, false);
                            global.rightParameter.dt.Rows[i + 2][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck2.IsChecked, (bool)Cb_BackCutCheck2.IsChecked,
                            (bool)Cb_Return2.IsChecked, (bool)Cb_Again2.IsChecked, false);
                            break;
                        case 62:
                            global.rightParameter.dt.Rows[i][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck2.IsChecked, (bool)Cb_BackCutCheck2.IsChecked,
                                     (bool)Cb_Return2.IsChecked, (bool)Cb_Again2.IsChecked, false);
                            global.rightParameter.dt.Rows[i + 1][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck2.IsChecked, (bool)Cb_BackCutCheck2.IsChecked,
                             (bool)Cb_Return2.IsChecked, (bool)Cb_Again2.IsChecked, false);
                            global.rightParameter.dt.Rows[i - 1][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck2.IsChecked, (bool)Cb_BackCutCheck2.IsChecked,
                            (bool)Cb_Return2.IsChecked, (bool)Cb_Again2.IsChecked, false);
                            break;
                        case 63:
                            global.rightParameter.dt.Rows[i][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck2.IsChecked, (bool)Cb_BackCutCheck2.IsChecked,
                            (bool)Cb_Return2.IsChecked, (bool)Cb_Again2.IsChecked, false);
                            global.rightParameter.dt.Rows[i - 1][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck2.IsChecked, (bool)Cb_BackCutCheck2.IsChecked,
                             (bool)Cb_Return2.IsChecked, (bool)Cb_Again2.IsChecked, false);
                            global.rightParameter.dt.Rows[i - 2][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck2.IsChecked, (bool)Cb_BackCutCheck2.IsChecked,
                            (bool)Cb_Return2.IsChecked, (bool)Cb_Again2.IsChecked, false);
                            break;
                    }
                }
                RightDataGridModePopup.IsOpen = false;
                RefreshDataGridFun();
                Cb_PlungeCutCheck2.IsChecked = false;
                Cb_BackCutCheck2.IsChecked = false;
                Cb_Return2.IsChecked = false;
                Cb_Again2.IsChecked = false;
            }
            catch { }
        }

        private void Btn_RightModeCancel_Click(object sender, RoutedEventArgs e)
        {
            RightDataGridModePopup.IsOpen = false;
        }

        private async void Btn_RightGoTo_Click(object sender, RoutedEventArgs e)//有修改待核对
        {
            try
            {
                PointF pointF;
                switch (columnIndexM)
                {
                    case 3:
                    case 4:
                        pointF = new PointF();
                        pointF.X = global.rightParameter.BaseMarkPoint1[ProgramPage.MSINDEX].X + Convert.ToSingle(global.rightParameter.dt.Rows[rowIndexM][3]);
                        pointF.Y = global.rightParameter.BaseMarkPoint1[ProgramPage.MSINDEX].Y + Convert.ToSingle(global.rightParameter.dt.Rows[rowIndexM][4]);
                        await MoveToPointAbs(pointF, 3);
                        break;
                    case 5:
                    case 6:
                        pointF = new PointF();
                        pointF.X = global.rightParameter.BaseMarkPoint1[ProgramPage.MSINDEX].X + Convert.ToSingle(global.rightParameter.dt.Rows[rowIndexM][5]);
                        pointF.Y = global.rightParameter.BaseMarkPoint1[ProgramPage.MSINDEX].Y + Convert.ToSingle(global.rightParameter.dt.Rows[rowIndexM][6]);
                        await MoveToPointAbs(pointF, 3);
                        break;
                    case 7:
                    case 8:
                        pointF = new PointF();
                        pointF.X = global.rightParameter.BaseMarkPoint1[ProgramPage.MSINDEX].X + Convert.ToSingle(global.rightParameter.dt.Rows[rowIndexM][7]);
                        pointF.Y = global.rightParameter.BaseMarkPoint1[ProgramPage.MSINDEX].Y + Convert.ToSingle(global.rightParameter.dt.Rows[rowIndexM][8]);
                        await MoveToPointAbs(pointF, 3);
                        break;
                }
                RightDataGridMenuPopup.IsOpen = false;
            }
            catch { }
        }

        private void Btn_RightDir_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("路径是否反向？"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information, MessageBoxResult.Yes, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.Yes)
                {
                    float tempX = Convert.ToSingle(global.rightParameter.dt.Rows[rowIndexM][3]);
                    float tempY = Convert.ToSingle(global.rightParameter.dt.Rows[rowIndexM][4]);
                    global.rightParameter.dt.Rows[rowIndexM][3] = global.rightParameter.dt.Rows[rowIndexM][7];
                    global.rightParameter.dt.Rows[rowIndexM][4] = global.rightParameter.dt.Rows[rowIndexM][8];
                    global.rightParameter.dt.Rows[rowIndexM][7] = tempX.ToString("f3");
                    global.rightParameter.dt.Rows[rowIndexM][8] = tempY.ToString("f3");
                }
                RightDataGridMenuPopup.IsOpen = false;
            }
            catch
            { }
        }

        private void Btn_RightPosOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int err = 0;
                float curpos = 0;
                int nAxis = global.systemParameter.iAxisX;
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    nAxis = global.systemParameter.iAxisX2;
                }
                PointF pointF;
                switch (columnIndexM)
                {
                    case 3:
                    case 4:
                        curpos = 0;
                        nAxis = global.systemParameter.iAxisX;
                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                        {
                            nAxis = global.systemParameter.iAxisX2;
                        }
                        pointF = new PointF();
                        global.motion.GetPosition(nAxis, ref curpos, ref err);

                        pointF.X = curpos - global.rightParameter.BaseMarkPoint1[ProgramPage.MSINDEX].X;
                        nAxis = global.systemParameter.iAxisY2;
                        global.motion.GetPosition(nAxis, ref curpos, ref err);
                        pointF.Y = curpos - global.rightParameter.BaseMarkPoint1[ProgramPage.MSINDEX].Y;
                        global.rightParameter.dt.Rows[rowIndexM][3] = pointF.X.ToString("f3");
                        global.rightParameter.dt.Rows[rowIndexM][4] = pointF.Y.ToString("f3");
                        break;
                    case 5:
                    case 6:
                        curpos = 0;
                        nAxis = global.systemParameter.iAxisX;
                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                        {
                            nAxis = global.systemParameter.iAxisX2;
                        }
                        pointF = new PointF();
                        global.motion.GetPosition(nAxis, ref curpos, ref err);
                        pointF.X = curpos - global.rightParameter.BaseMarkPoint1[ProgramPage.MSINDEX].X;
                        nAxis = global.systemParameter.iAxisY2;
                        global.motion.GetPosition(nAxis, ref curpos, ref err);
                        pointF.Y = curpos - global.rightParameter.BaseMarkPoint1[ProgramPage.MSINDEX].Y;
                        global.rightParameter.dt.Rows[rowIndexM][5] = pointF.X.ToString("f3");
                        global.rightParameter.dt.Rows[rowIndexM][6] = pointF.Y.ToString("f3");
                        break;
                    case 7:
                    case 8:
                        curpos = 0;
                        nAxis = global.systemParameter.iAxisX;
                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                        {
                            nAxis = global.systemParameter.iAxisX2;
                        }
                        pointF = new PointF();
                        global.motion.GetPosition(nAxis, ref curpos, ref err);
                        pointF.X = curpos - global.rightParameter.BaseMarkPoint1[ProgramPage.MSINDEX].X;
                        nAxis = global.systemParameter.iAxisY2;
                        global.motion.GetPosition(nAxis, ref curpos, ref err);
                        pointF.Y = curpos - global.rightParameter.BaseMarkPoint1[ProgramPage.MSINDEX].Y;
                        global.rightParameter.dt.Rows[rowIndexM][7] = pointF.X.ToString("f3");
                        global.rightParameter.dt.Rows[rowIndexM][8] = pointF.Y.ToString("f3");
                        break;
                }
                RightDataGridPosPopup.IsOpen = false;
            }
            catch { }
        }

        private void Btn_RightPosCancel_Click(object sender, RoutedEventArgs e)
        {
            RightDataGridPosPopup.IsOpen = false;
        }

        private void Cb_RightPresets_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_RightSpeed.IsEnabled = false;
                Tb_RightSpeed.Text = "20";
            }
            catch { }
        }

        private void Cb_RightPresets_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_RightSpeed.IsEnabled = true;
            }
            catch { }
        }

        private void Tb_RightStart2_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_RightStart2.Text) < 1 || Convert.ToInt32(Tb_RightStart2.Text) > global.rightParameter.dt.Rows.Count)
                {
                    Tb_RightStart2.Text = "1";
                }

            }
            catch { }
        }

        private void Tb_RightEnd2_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_RightEnd2.Text) < 1 || Convert.ToInt32(Tb_RightEnd2.Text) > global.rightParameter.dt.Rows.Count)
                {
                    if (global.rightParameter.dt.Rows.Count > 0)
                        Tb_RightEnd2.Text = global.rightParameter.dt.Rows.Count.ToString();
                }
            }
            catch { }
        }

        private void Cb_RightAll2_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_RightStart2.Text = "1";
                Tb_RightStart2.IsEnabled = false;
                Tb_RightEnd2.Text = global.rightParameter.dt.Rows.Count.ToString();
                Tb_RightEnd2.IsEnabled = false;
            }
            catch
            { }
        }

        private void Cb_RightAll2_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_RightStart2.Text = "1";
                Tb_RightStart2.IsEnabled = true;
                Tb_RightEnd2.Text = global.rightParameter.dt.Rows.Count.ToString();
                Tb_RightEnd2.IsEnabled = true;
            }
            catch
            { }
        }

        private void Btn_RightSpeedOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_RightStart2.Text) > Convert.ToInt32(Tb_RightEnd2.Text))
                {
                    ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("起始编号不能大于结束编号"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                    return;
                }
                for (int i = Convert.ToInt32(Tb_RightStart2.Text) - 1; i < Convert.ToInt32(Tb_RightEnd2.Text); i++)
                {
                    global.rightParameter.dt.Rows[i][9] = Tb_RightSpeed.Text;
                }
                RightDataGridSpeedPopup.IsOpen = false;
                RefreshDataGridFun();
            }
            catch { }
        }

        private void Btn_RightSpeedCancel_Click(object sender, RoutedEventArgs e)
        {
            RightDataGridSpeedPopup.IsOpen = false;
        }

        private void Tb_RightStart3_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_RightStart3.Text) < 1 || Convert.ToInt32(Tb_RightStart3.Text) > global.rightParameter.dt.Rows.Count)
                {
                    Tb_RightStart3.Text = "1";
                }

            }
            catch { }
        }

        private void Tb_RightEnd3_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_RightEnd3.Text) < 1 || Convert.ToInt32(Tb_RightEnd3.Text) > global.rightParameter.dt.Rows.Count)
                {
                    if (global.rightParameter.dt.Rows.Count > 0)
                        Tb_RightEnd3.Text = global.rightParameter.dt.Rows.Count.ToString();
                }
            }
            catch { }
        }

        private void Cb_RightAll3_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_RightStart3.Text = "1";
                Tb_RightStart3.IsEnabled = false;
                Tb_RightEnd3.Text = global.rightParameter.dt.Rows.Count.ToString();
                Tb_RightEnd3.IsEnabled = false;
            }
            catch
            { }
        }

        private void Cb_RightAll3_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_RightStart3.Text = "1";
                Tb_RightStart3.IsEnabled = true;
                Tb_RightEnd3.Text = global.rightParameter.dt.Rows.Count.ToString();
                Tb_RightEnd3.IsEnabled = true;
            }
            catch
            { }
        }

        private void Cb_RightGriffe_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_RightGriffe.IsEnabled = true;
            }
            catch { }
        }

        private void Cb_RightGriffe_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_RightGriffe.IsEnabled = false;
                Tb_RightGriffe.Text = "20";
            }
            catch { }
        }

        private void Btn_RightGriffeOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_RightStart3.Text) > Convert.ToInt32(Tb_RightEnd3.Text))
                {
                    ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("起始编号不能大于结束编号"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                    return;
                }
                for (int i = Convert.ToInt32(Tb_RightStart3.Text) - 1; i < Convert.ToInt32(Tb_RightEnd3.Text); i++)
                {
                    global.rightParameter.dt.Rows[i][10] = Tb_RightGriffe.Text;
                }
                RightDataGridGriffePopup.IsOpen = false;
                RefreshDataGridFun();
            }
            catch { }
        }

        private void Btn_RightGriffeCancel_Click(object sender, RoutedEventArgs e)
        {
            RightDataGridGriffePopup.IsOpen = false;
        }

        private void LeftDataGrid_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (!ProgramPage.INITCOMPLETE)
                    return;
                var hit = VisualTreeHelper.HitTest((Visual)sender, e.GetPosition((IInputElement)sender));
                DependencyObject dcell = VisualTreeHelper.GetParent(hit.VisualHit);
                while (dcell != null && !(dcell is System.Windows.Controls.DataGridCell)) dcell = VisualTreeHelper.GetParent(dcell);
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
                            if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                                Btn_LeftDown.IsEnabled = false;
                            else
                                Btn_LeftDown.IsEnabled = true;
                            if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
                                Btn_LeftDel.IsEnabled = false;
                            else
                                Btn_LeftDel.IsEnabled = true;
                            LeftDataGridMenuPopup.VerticalOffset = LeftDataGridMenuPopupGrid.Height + 25;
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
                            if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                                Btn_LeftDown.IsEnabled = false;
                            else
                                Btn_LeftDown.IsEnabled = true;
                            if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
                                Btn_LeftDel.IsEnabled = false;
                            else
                                Btn_LeftDel.IsEnabled = true;
                            LeftDataGridMenuPopup.VerticalOffset = LeftDataGridMenuPopupGrid.Height + 25;
                            LeftDataGridMenuPopup.HorizontalOffset = targetCell.ActualWidth * (columnIndexM + 1);
                            LeftDataGridMenuPopup.IsOpen = true;
                            RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                            break;
                        case 3:
                        case 4:
                            Btn_LeftGoTo.IsEnabled = true;
                            Btn_LeftUpdate.IsEnabled = true;
                            switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]))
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
                            if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                                Btn_LeftDown.IsEnabled = false;
                            else
                                Btn_LeftDown.IsEnabled = true;
                            if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
                                Btn_LeftDel.IsEnabled = false;
                            else
                                Btn_LeftDel.IsEnabled = true;
                            LeftDataGridMenuPopup.VerticalOffset = LeftDataGridMenuPopupGrid.Height + 25;
                            LeftDataGridMenuPopup.HorizontalOffset = targetCell.ActualWidth * (columnIndexM + 1);
                            LeftDataGridMenuPopup.IsOpen = true;
                            RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                            break;
                        case 5:
                        case 6:

                            switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]))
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
                            switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]))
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
                            if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                                Btn_LeftDown.IsEnabled = false;
                            else
                                Btn_LeftDown.IsEnabled = true;
                            if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
                                Btn_LeftDel.IsEnabled = false;
                            else
                                Btn_LeftDel.IsEnabled = true;
                            LeftDataGridMenuPopup.VerticalOffset = LeftDataGridMenuPopupGrid.Height + 25;
                            LeftDataGridMenuPopup.HorizontalOffset = targetCell.ActualWidth * (columnIndexM + 1);
                            LeftDataGridMenuPopup.IsOpen = true;
                            RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                            break;
                        case 7:
                        case 8:
                            switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]))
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
                            switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]))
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
                            if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                                Btn_LeftDown.IsEnabled = false;
                            else
                                Btn_LeftDown.IsEnabled = true;
                            if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
                                Btn_LeftDel.IsEnabled = false;
                            else
                                Btn_LeftDel.IsEnabled = true;
                            LeftDataGridMenuPopup.VerticalOffset = LeftDataGridMenuPopupGrid.Height + 25;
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
                            if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                                Btn_LeftDown.IsEnabled = false;
                            else
                                Btn_LeftDown.IsEnabled = true;
                            if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
                                Btn_LeftDel.IsEnabled = false;
                            else
                                Btn_LeftDel.IsEnabled = true;
                            LeftDataGridMenuPopup.VerticalOffset = LeftDataGridMenuPopupGrid.Height + 25;
                            LeftDataGridMenuPopup.HorizontalOffset = LeftDataGrid.ActualWidth - RightDataGridMenuPopupGrid.Width;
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
                            if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                                Btn_LeftDown.IsEnabled = false;
                            else
                                Btn_LeftDown.IsEnabled = true;
                            if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
                                Btn_LeftDel.IsEnabled = false;
                            else
                                Btn_LeftDel.IsEnabled = true;
                            LeftDataGridMenuPopup.VerticalOffset = LeftDataGridMenuPopupGrid.Height + 25;
                            LeftDataGridMenuPopup.HorizontalOffset = LeftDataGrid.ActualWidth - RightDataGridMenuPopupGrid.Width;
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
                        pointF.X = global.leftParameter.BaseMarkPoint1[ProgramPage.MSINDEX].X + Convert.ToSingle(global.leftParameter.dt.Rows[rowIndexM][3]);
                        pointF.Y = global.leftParameter.BaseMarkPoint1[ProgramPage.MSINDEX].Y + Convert.ToSingle(global.leftParameter.dt.Rows[rowIndexM][4]);
                        await MoveToPointAbs(pointF, 1);
                        break;
                    case 5:
                    case 6:
                        pointF = new PointF();
                        pointF.X = global.leftParameter.BaseMarkPoint1[ProgramPage.MSINDEX].X + Convert.ToSingle(global.leftParameter.dt.Rows[rowIndexM][5]);
                        pointF.Y = global.leftParameter.BaseMarkPoint1[ProgramPage.MSINDEX].Y + Convert.ToSingle(global.leftParameter.dt.Rows[rowIndexM][6]);
                        await MoveToPointAbs(pointF, 1);
                        break;
                    case 7:
                    case 8:
                        pointF = new PointF();
                        pointF.X = global.leftParameter.BaseMarkPoint1[ProgramPage.MSINDEX].X + Convert.ToSingle(global.leftParameter.dt.Rows[rowIndexM][7]);
                        pointF.Y = global.leftParameter.BaseMarkPoint1[ProgramPage.MSINDEX].Y + Convert.ToSingle(global.leftParameter.dt.Rows[rowIndexM][8]);
                        await MoveToPointAbs(pointF, 1);
                        break;
                }

                LeftDataGridMenuPopup.IsOpen = false;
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
                        //获取当前档案刀具类型
                        CutterType cutterModel = (CutterType)Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][13].ToString());
                        if (cutterModel == CutterType.Saw)
                        {
                            Cb_Return1.Visibility = Visibility.Collapsed;
                            Cb_Again1.Visibility = Visibility.Collapsed;
                        }
                        else
                        {
                            Cb_Return1.Visibility = Visibility.Visible;
                            Cb_Again1.Visibility = Visibility.Visible;
                        }

                        LeftDataGridMenuPopup.IsOpen = false;
                        LeftDataGridModePopup.VerticalOffset = LeftDataGridModePopupGrid.Height / 2;
                        LeftDataGridModePopup.HorizontalOffset = Mouse.GetPosition(LeftDataGrid).X;
                        LeftDataGridModePopup.IsOpen = true;
                        Tb_LeftStart1.Text = (rowIndexM + 1).ToString();
                        Tb_LeftEnd1.Text = (rowIndexM + 1).ToString();

                        //获取当前行模式 
                        int model = Convert.ToInt32((global.leftParameter.dt.Rows[rowIndexM][2]).ToString(), 16);
                        bool plunge = false, back = false, return1 = false, again = false;
                        Common.Common.GetPatternTypeCheck((PatiernType)model, ref plunge, ref back, ref return1, ref again);
                        Cb_PlungeCutCheck1.IsChecked = plunge;
                        Cb_BackCutCheck1.IsChecked = back;
                        Cb_Return1.IsChecked = return1;
                        Cb_Again1.IsChecked = again;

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
                        LeftDataGridPosPopup.VerticalOffset = LeftDataGridPosPopupGrid.Height / 2;
                        LeftDataGridPosPopup.HorizontalOffset = Mouse.GetPosition(LeftDataGrid).X;
                        LeftDataGridPosPopup.IsOpen = true;
                        Tb_UpdatePos1.Text = Lang.T("目前正在修改第") + (rowIndexM + 1).ToString() + Lang.T("笔");
                        break;
                    case 5:
                    case 6:
                        LeftDataGridMenuPopup.IsOpen = false;
                        LeftDataGridPosPopup.VerticalOffset = LeftDataGridPosPopupGrid.Height / 2;
                        LeftDataGridPosPopup.HorizontalOffset = Mouse.GetPosition(LeftDataGrid).X;
                        LeftDataGridPosPopup.IsOpen = true;
                        Tb_UpdatePos1.Text = Lang.T("目前正在修改第") + (rowIndexM + 1).ToString() + Lang.T("笔");
                        break;
                    case 7:
                    case 8:
                        LeftDataGridMenuPopup.IsOpen = false;
                        LeftDataGridPosPopup.VerticalOffset = LeftDataGridPosPopupGrid.Height / 2;
                        LeftDataGridPosPopup.HorizontalOffset = Mouse.GetPosition(LeftDataGrid).X;
                        LeftDataGridPosPopup.IsOpen = true;
                        Tb_UpdatePos1.Text = Lang.T("目前正在修改第") + (rowIndexM + 1).ToString() + Lang.T("笔");
                        break;
                    case 9:
                        LeftDataGridMenuPopup.IsOpen = false;
                        LeftDataGridSpeedPopup.VerticalOffset = LeftDataGridSpeedPopupGrid.Height / 2;
                        LeftDataGridSpeedPopup.HorizontalOffset = Mouse.GetPosition(LeftDataGrid).X;
                        LeftDataGridSpeedPopup.IsOpen = true;
                        Tb_LeftStart2.Text = (rowIndexM + 1).ToString();
                        Tb_LeftEnd2.Text = (rowIndexM + 1).ToString();
                        Tb_LeftSpeed.Text = global.leftParameter.dt.Rows[rowIndexM][9].ToString();
                        break;
                    case 10:
                        LeftDataGridMenuPopup.IsOpen = false;
                        LeftDataGridGriffePopup.VerticalOffset = LeftDataGridGriffePopupGrid.Height / 2;
                        LeftDataGridGriffePopup.HorizontalOffset = Mouse.GetPosition(LeftDataGrid).X;
                        LeftDataGridGriffePopup.IsOpen = true;
                        Tb_LeftStart3.Text = (rowIndexM + 1).ToString();
                        Tb_LeftEnd3.Text = (rowIndexM + 1).ToString();
                        Tb_LeftGriffe.Text = global.leftParameter.dt.Rows[rowIndexM][10].ToString();
                        break;
                }
                LeftDataGridMenuPopup.IsOpen = false;
            }
            catch { }
        }

        private void Btn_LeftDir_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("路径是否反向？"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information, MessageBoxResult.Yes, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.Yes)
                {
                    float tempX = Convert.ToSingle(global.leftParameter.dt.Rows[rowIndexM][3]);
                    float tempY = Convert.ToSingle(global.leftParameter.dt.Rows[rowIndexM][4]);
                    global.leftParameter.dt.Rows[rowIndexM][3] = global.leftParameter.dt.Rows[rowIndexM][7];
                    global.leftParameter.dt.Rows[rowIndexM][4] = global.leftParameter.dt.Rows[rowIndexM][8];
                    global.leftParameter.dt.Rows[rowIndexM][7] = tempX.ToString("f3");
                    global.leftParameter.dt.Rows[rowIndexM][8] = tempY.ToString("f3");
                }
                LeftDataGridMenuPopup.IsOpen = false;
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
                        if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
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
                        if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 3:
                    case 4:
                        Btn_LeftGoTo.IsEnabled = true;
                        Btn_LeftUpdate.IsEnabled = true;
                        switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]))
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
                        if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 5:
                    case 6:
                        switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]))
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
                        switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]))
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
                        if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 7:
                    case 8:
                        switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]))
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
                        switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]))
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
                        if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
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
                        if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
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
                        if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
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
                int currType = Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM + 1][11]);
                int prType = Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]);
                //计算当前起始、终止索引
                Common.Common.GetStartAndEndIndex(currType, rowIndexM, ref startIndex, ref endIndex);
                //获取插入索引
                insertIndex = Common.Common.GetInsertIndex(global.leftParameter.dt, rowIndexM, prType, 1);
                Common.Common.DataTableMoveUp(global.leftParameter.dt, startIndex, endIndex, insertIndex);
                Common.Common.SaveProductData(true);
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
                        if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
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
                        if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 3:
                    case 4:
                        Btn_LeftGoTo.IsEnabled = true;
                        Btn_LeftUpdate.IsEnabled = true;
                        switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]))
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
                        if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 5:
                    case 6:
                        switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]))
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
                        switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]))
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
                        if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 7:
                    case 8:
                        switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]))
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
                        switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]))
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
                        if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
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
                        if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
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
                        if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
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
                int currType = Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM - 1][11]);
                int nextType = Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]);
                //计算当前起始、终止索引
                Common.Common.GetStartAndEndIndex(currType, rowIndexM - 2, ref startIndex, ref endIndex);
                //获取插入索引
                insertIndex = Common.Common.GetInsertIndex(global.leftParameter.dt, rowIndexM, nextType, 2);
                Common.Common.DataTableMoveDown(global.leftParameter.dt, startIndex, endIndex, insertIndex);
                Common.Common.SaveProductData(true);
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
                if (global.leftParameter.CutAmountAppoint)
                {
                    if (rowIndexM >= global.leftParameter.CutAmountStart - 1 && rowIndexM <= global.leftParameter.CutAmountEnd - 1)
                    {
                        global.leftParameter.CutAmountAppoint = false;
                        global.leftParameter.appointDt.Clear();
                    }
                }
                switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]))
                {
                    case 1:
                    case 2:
                    case 4:
                    case 5:
                    case 100:
                        if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][2]) == 100)
                        {
                            //删除切割检测数据
                            global.leftParameter.NewVisionCut.Remove(global.leftParameter.dt.Rows[rowIndexM][14].ToString());
                        }
                        global.leftParameter.dt.Rows.RemoveAt(rowIndexM);
                        for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                            global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                        if (rowIndexM > 0)
                            rowIndexM--;
                        break;
                    case 31:
                        global.leftParameter.dt.Rows.RemoveAt(rowIndexM + 1);
                        global.leftParameter.dt.Rows.RemoveAt(rowIndexM);
                        for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                            global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                        if (rowIndexM > 0)
                            rowIndexM--;
                        break;
                    case 32:
                        global.leftParameter.dt.Rows.RemoveAt(rowIndexM);
                        global.leftParameter.dt.Rows.RemoveAt(rowIndexM - 1);
                        for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                            global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                        if (rowIndexM - 1 > 0)
                            rowIndexM -= 2;
                        break;
                    case 61:
                        global.leftParameter.dt.Rows.RemoveAt(rowIndexM + 2);
                        global.leftParameter.dt.Rows.RemoveAt(rowIndexM + 1);
                        global.leftParameter.dt.Rows.RemoveAt(rowIndexM);
                        for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                            global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                        if (rowIndexM > 0)
                            rowIndexM--;
                        break;
                    case 62:
                        global.leftParameter.dt.Rows.RemoveAt(rowIndexM + 1);
                        global.leftParameter.dt.Rows.RemoveAt(rowIndexM);
                        global.leftParameter.dt.Rows.RemoveAt(rowIndexM - 1);
                        for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                            global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                        if (rowIndexM - 1 > 0)
                            rowIndexM -= 2;

                        break;
                    case 63:
                        global.leftParameter.dt.Rows.RemoveAt(rowIndexM);
                        global.leftParameter.dt.Rows.RemoveAt(rowIndexM - 1);
                        global.leftParameter.dt.Rows.RemoveAt(rowIndexM - 2);
                        for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                            global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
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
                        if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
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
                        if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 3:
                    case 4:
                        Btn_LeftGoTo.IsEnabled = true;
                        Btn_LeftUpdate.IsEnabled = true;
                        switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]))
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
                        if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 5:
                    case 6:
                        switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]))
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
                        switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]))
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
                        if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                    case 7:
                    case 8:
                        switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]))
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
                        switch (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]))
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
                        if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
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
                        if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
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
                        if (rowIndexM == global.leftParameter.dt.Rows.Count - 1)
                            Btn_LeftDown.IsEnabled = false;
                        else
                            Btn_LeftDown.IsEnabled = true;
                        if (Convert.ToInt32(global.leftParameter.dt.Rows[rowIndexM][11]) == 7)
                            Btn_LeftDel.IsEnabled = false;
                        else
                            Btn_LeftDel.IsEnabled = true;
                        RefreshDataGridMenuPos(1, rowIndexM, columnIndexM);
                        break;
                }
                RefreshDataGridFun();
                LeftDataGridMenuPopup.IsOpen = false;
            }
            catch { }
        }

        private void Tb_LeftStart1_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Tb_LeftStart1.Text) < 1 || Convert.ToInt32(Tb_LeftStart1.Text) > global.leftParameter.dt.Rows.Count)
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
                if (Convert.ToInt32(Tb_LeftEnd1.Text) < 1 || Convert.ToInt32(Tb_LeftEnd1.Text) > global.leftParameter.dt.Rows.Count)
                {
                    if (global.leftParameter.dt.Rows.Count > 0)
                        Tb_LeftEnd1.Text = global.leftParameter.dt.Rows.Count.ToString();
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
                Tb_LeftEnd1.Text = global.leftParameter.dt.Rows.Count.ToString();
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
                Tb_LeftEnd1.Text = global.leftParameter.dt.Rows.Count.ToString();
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
                    ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("起始编号不能大于结束编号"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                    return;
                }
                for (int i = Convert.ToInt32(Tb_LeftStart1.Text) - 1; i < Convert.ToInt32(Tb_LeftEnd1.Text); i++)
                {
                    switch (Convert.ToInt32(global.leftParameter.dt.Rows[i][11]))
                    {
                        case 1:
                        case 2:
                        case 4:
                        case 5:
                            global.leftParameter.dt.Rows[i][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                               (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, false);
                            break;
                        case 31:
                            global.leftParameter.dt.Rows[i][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                           (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, false);
                            global.leftParameter.dt.Rows[i + 1][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                           (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, false);
                            break;
                        case 32:
                            global.leftParameter.dt.Rows[i][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                           (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, false);
                            global.leftParameter.dt.Rows[i - 1][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                           (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, false);
                            break;
                        case 61:
                            global.leftParameter.dt.Rows[i][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                           (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, false);
                            global.leftParameter.dt.Rows[i + 1][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                           (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, false);
                            global.leftParameter.dt.Rows[i + 2][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                           (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, false);
                            break;
                        case 62:
                            global.leftParameter.dt.Rows[i][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                            (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, false);
                            global.leftParameter.dt.Rows[i + 1][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                           (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, false);
                            global.leftParameter.dt.Rows[i - 1][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                           (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, false);
                            break;
                        case 63:
                            global.leftParameter.dt.Rows[i][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                                       (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, false);
                            global.leftParameter.dt.Rows[i - 1][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                           (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, false);
                            global.leftParameter.dt.Rows[i - 2][2] = Common.Common.GetPatternType((bool)Cb_PlungeCutCheck1.IsChecked, (bool)Cb_BackCutCheck1.IsChecked,
                           (bool)Cb_Return1.IsChecked, (bool)Cb_Again1.IsChecked, false);
                            break;
                    }
                }
                LeftDataGridModePopup.IsOpen = false;
                RefreshDataGridFun();
                Cb_PlungeCutCheck1.IsChecked = false;
                Cb_BackCutCheck1.IsChecked = false;
                Cb_Return1.IsChecked = false;
                Cb_Again1.IsChecked = false;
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
                        nAxis = global.systemParameter.iAxisX;
                        pointF = new PointF();
                        global.motion.GetPosition(nAxis, ref curpos, ref err);
                        pointF.X = curpos - global.leftParameter.BaseMarkPoint1[ProgramPage.MSINDEX].X;
                        nAxis = global.systemParameter.iAxisY1;
                        global.motion.GetPosition(nAxis, ref curpos, ref err);
                        pointF.Y = curpos - global.leftParameter.BaseMarkPoint1[ProgramPage.MSINDEX].Y;
                        global.leftParameter.dt.Rows[rowIndexM][3] = pointF.X.ToString("f3");
                        global.leftParameter.dt.Rows[rowIndexM][4] = pointF.Y.ToString("f3");
                        break;
                    case 5:
                    case 6:
                        curpos = 0;
                        nAxis = global.systemParameter.iAxisX;
                        pointF = new PointF();
                        global.motion.GetPosition(nAxis, ref curpos, ref err);
                        pointF.X = curpos - global.leftParameter.BaseMarkPoint1[ProgramPage.MSINDEX].X;
                        nAxis = global.systemParameter.iAxisY1;
                        global.motion.GetPosition(nAxis, ref curpos, ref err);
                        pointF.Y = curpos - global.leftParameter.BaseMarkPoint1[ProgramPage.MSINDEX].Y;
                        global.leftParameter.dt.Rows[rowIndexM][5] = pointF.X.ToString("f3");
                        global.leftParameter.dt.Rows[rowIndexM][6] = pointF.Y.ToString("f3");
                        break;
                    case 7:
                    case 8:
                        curpos = 0;
                        nAxis = global.systemParameter.iAxisX;
                        pointF = new PointF();
                        global.motion.GetPosition(nAxis, ref curpos, ref err);
                        pointF.X = curpos - global.leftParameter.BaseMarkPoint1[ProgramPage.MSINDEX].X;
                        nAxis = global.systemParameter.iAxisY1;
                        global.motion.GetPosition(nAxis, ref curpos, ref err);
                        pointF.Y = curpos - global.leftParameter.BaseMarkPoint1[ProgramPage.MSINDEX].Y;
                        global.leftParameter.dt.Rows[rowIndexM][7] = pointF.X.ToString("f3");
                        global.leftParameter.dt.Rows[rowIndexM][8] = pointF.Y.ToString("f3");
                        break;
                }
                LeftDataGridPosPopup.IsOpen = false;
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
                if (Convert.ToInt32(Tb_LeftStart2.Text) < 1 || Convert.ToInt32(Tb_LeftStart2.Text) > global.leftParameter.dt.Rows.Count)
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
                if (Convert.ToInt32(Tb_LeftEnd2.Text) < 1 || Convert.ToInt32(Tb_LeftEnd2.Text) > global.leftParameter.dt.Rows.Count)
                {
                    if (global.leftParameter.dt.Rows.Count > 0)
                        Tb_LeftEnd2.Text = global.leftParameter.dt.Rows.Count.ToString();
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
                Tb_LeftEnd2.Text = global.leftParameter.dt.Rows.Count.ToString();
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
                Tb_LeftEnd2.Text = global.leftParameter.dt.Rows.Count.ToString();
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
                    ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("起始编号不能大于结束编号"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                    return;
                }
                for (int i = Convert.ToInt32(Tb_LeftStart2.Text) - 1; i < Convert.ToInt32(Tb_LeftEnd2.Text); i++)
                {
                    global.leftParameter.dt.Rows[i][9] = Tb_LeftSpeed.Text;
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
                if (Convert.ToInt32(Tb_LeftStart3.Text) < 1 || Convert.ToInt32(Tb_LeftStart3.Text) > global.leftParameter.dt.Rows.Count)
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
                if (Convert.ToInt32(Tb_LeftEnd3.Text) < 1 || Convert.ToInt32(Tb_LeftEnd3.Text) > global.leftParameter.dt.Rows.Count)
                {
                    if (global.leftParameter.dt.Rows.Count > 0)
                        Tb_LeftEnd3.Text = global.leftParameter.dt.Rows.Count.ToString();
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
                Tb_LeftEnd3.Text = global.leftParameter.dt.Rows.Count.ToString();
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
                Tb_LeftEnd3.Text = global.leftParameter.dt.Rows.Count.ToString();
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
                    ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("起始编号不能大于结束编号"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                    return;
                }
                for (int i = Convert.ToInt32(Tb_LeftStart3.Text) - 1; i < Convert.ToInt32(Tb_LeftEnd3.Text); i++)
                {
                    global.leftParameter.dt.Rows[i][10] = Tb_LeftGriffe.Text;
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

        public void InitMainUI()
        {
            if (global.systemParameter.InitialWindown && !string.IsNullOrWhiteSpace(global.systemParameter.CompanyName))
            {
                Label_Title.Content = global.systemParameter.CompanyName;
            }
            else
            {
                Label_Title.Content = Lang.T("东莞市智茂自动化设备有限公司");
            }
            if (global.systemParameter.InitialWindownSet && !string.IsNullOrWhiteSpace(global.systemParameter.ModelName))
            {
                Label_ModelType.Content = global.systemParameter.ModelName;
            }
            else
            {
                Label_ModelType.Content = global.Management.deviceType.ToString();
            }

            Tb_Property4.Text = global.systemParameter.LeftProjName;
            Tb_Property8.Text = global.systemParameter.RightProjName;
            Lb_MW_LeftProductName.Content = global.systemParameter.LeftProjName;
            Lb_MW_RightProductName.Content = global.systemParameter.RightProjName;
            Lb_MW_CutterDiameterRun.Content = global.systemParameter.CutterDiameter.ToString("f2");
            Lb_MW_CutterDiameter.Content = global.leftParameter.CutterDiameter.ToString("f2");
            Lb_MW_CutterDiameterR.Content = global.rightParameter.CutterDiameter.ToString("f2");
            Lb_MW_LeftPieceTime.Content = global.leftParameter.PieceTime.ToString();
            Lb_MW_RightPieceTime.Content = global.rightParameter.PieceTime.ToString();
            Lb_MW_LeftCumulativeProduction.Content = global.leftParameter.CumulativeProduction.ToString();
            Lb_MW_RightCumulativeProduction.Content = global.rightParameter.CumulativeProduction.ToString();
            Lb_MW_CumulativeProduction.Content = global.systemParameter.CumulativeProduction.ToString();
            TimeSpan spWorkMin = TimeSpan.FromMinutes(global.systemParameter.WorkHours);
            Lb_MW_WorkHours.Content = spWorkMin.TotalHours.ToString("f0") + ":" + spWorkMin.Minutes.ToString("f0");
            Lb_MW_LeftAverageWorkHours.Content = global.leftParameter.AverageWorkHours.ToString();
            Lb_MW_RightAverageWorkHours.Content = global.rightParameter.AverageWorkHours.ToString();
            Lb_MW_LeftBatchYield.Content = global.leftParameter.BatchYield.ToString();
            Lb_MW_RightBatchYield.Content = global.rightParameter.BatchYield.ToString();
            if (global.systemParameter.CutterLifeNumber)
            {
                Label_SawCutDistance.Text = Lang.T("锯片累计切割数量");
                Label_SawUnit.Content = "pcs";
                Label_Statistics51.Text = Lang.T("铣刀1累计切割数量");
                Label_Statistics510.Content = "pcs";
                Label_Statistics51_Copy.Text = Lang.T("铣刀2累计切割数量");
                Label_Statistics510_Copy.Content = "pcs";
            }
            else if (global.systemParameter.CutterLifeDst)
            {
                Label_SawCutDistance.Text = Lang.T("锯片累计切割距离");
                Label_SawUnit.Content = "m";
                Label_Statistics51.Text = Lang.T("铣刀1累计切割距离");
                Label_Statistics510.Content = "m";
                Label_Statistics51_Copy.Text = Lang.T("铣刀2累计切割距离");
                Label_Statistics510_Copy.Content = "m";
            }
            UpdateProductionData();
            //

            Common.Common.SaveSystemData();
        }

        public void SetMainWindowCutterDiameter(float cd,float cd2, float cd3)
        {
            Lb_MW_CutterDiameter.Content = cd.ToString("f2");
            Lb_MW_CutterDiameterR.Content = cd2.ToString("f2");
            Lb_MW_CutterDiameterRun.Content = cd3.ToString("f2");
        }

        /// <summary>
        /// 更新生产数据
        /// </summary>
        /// <param name="platName"></param>
        public void UpdateProductionData()
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                Lb_MW_CumulativeProduction.Content = global.systemParameter.CumulativeProduction.ToString();
                TimeSpan spWorkMin = TimeSpan.FromMinutes(global.systemParameter.WorkHours);
                Lb_MW_WorkHours.Content = spWorkMin.TotalHours.ToString("f0") + ":" + spWorkMin.Minutes.ToString("f0");

                Lb_MW_SegmentNuber.Content = global.systemParameter.CurSegmentNuber.ToString() + "/" + global.systemParameter.SegmentNuber.ToString();
                Lb_MW_SegmentNuber2.Content = global.systemParameter.CurSegmentNuber2.ToString() + "/" + global.systemParameter.SegmentNuber2.ToString();
                if (global.systemParameter.CutterLifeDst)
                {
                    //切割距离要改 
                    Lb_MW_CutDistance.Content = ((global.systemParameter.CutterLength / 1000).ToString("f3") + "/" + global.systemParameter.Lifetime.ToString("f3"));
                    Lb_MW_CutDistance2.Content = ((global.systemParameter.CutterLength2 / 1000).ToString("f3") + "/" + global.systemParameter.Lifetime2.ToString("f3"));
                    Lb_MW_SawCutDistance.Content = (global.systemParameter.SawLength / 1000).ToString("f3") + "/" + (global.systemParameter.SawLifetime).ToString("f3");
                }
                else if (global.systemParameter.CutterLifeNumber)
                {
                    Lb_MW_CutDistance.Content = global.systemParameter.CurrCutterNumber.ToString() + "/" + global.systemParameter.LifetimeNumber.ToString();
                    Lb_MW_CutDistance2.Content = global.systemParameter.CurrCutterNumber2.ToString() + "/" + global.systemParameter.LifetimeNumber2.ToString();
                    Lb_MW_SawCutDistance.Content = global.systemParameter.SawCutNumber.ToString() + "/" + global.systemParameter.SawLifetimeNumber.ToString();
                }
                //Common.Common.SaveSystemData();
            }));
        }

        private void Lb_MW_CumulativeProduction_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (global.RunFlag) return;
            if (e.ChangedButton == MouseButton.Left)
            {
                if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("是否重置总生产量"), Lang.T("提示"), MessageBoxButton.OKCancel, MessageBoxImage.Information, MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.OK)
                {
                    global.systemParameter.CumulativeProduction = 0;
                    Lb_MW_CumulativeProduction.Content = global.systemParameter.CumulativeProduction.ToString();
                    Common.Common.SaveSystemData();
                }
            }
        }

        private void Lb_MW_WorkHours_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (global.RunFlag) return;
            if (e.ChangedButton == MouseButton.Left)
            {
                if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("是否重置累计工时"), Lang.T("提示"), MessageBoxButton.OKCancel, MessageBoxImage.Information, MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.OK)
                {
                    global.systemParameter.WorkHours = 0;
                    TimeSpan spWorkMin = TimeSpan.FromMinutes(global.systemParameter.WorkHours);
                    Lb_MW_WorkHours.Content = spWorkMin.TotalHours.ToString("f0") + ":" + spWorkMin.Minutes.ToString("f0");
                    Common.Common.SaveSystemData();
                }
            }
        }

        private void Lb_MW_LeftCumulativeProduction_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (global.RunFlag) return;
            if (e.ChangedButton == MouseButton.Left)
            {
                if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("是否重置左平台累计产量"), Lang.T("提示"), MessageBoxButton.OKCancel, MessageBoxImage.Information, MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.OK)
                {
                    global.leftParameter.CumulativeProduction = 0;
                    Lb_MW_LeftCumulativeProduction.Content = global.leftParameter.CumulativeProduction.ToString();
                    Common.Common.SaveSystemData();
                }
            }
        }

        private void Lb_MW_RightCumulativeProduction_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (global.RunFlag) return;
            if (e.ChangedButton == MouseButton.Left)
            {
                if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("是否重置右平台累计产量"), Lang.T("提示"), MessageBoxButton.OKCancel, MessageBoxImage.Information, MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.OK)
                {
                    global.rightParameter.CumulativeProduction = 0;
                    Lb_MW_RightCumulativeProduction.Content = global.rightParameter.CumulativeProduction.ToString();
                    Common.Common.SaveSystemData();
                }
            }
        }

        private void Lb_MW_LeftBatchYield_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (global.RunFlag) return;
            if (e.ChangedButton == MouseButton.Left)
            {
                if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("是否重置左平台批次产量"), Lang.T("提示"), MessageBoxButton.OKCancel, MessageBoxImage.Information, MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.OK)
                {
                    global.leftParameter.BatchYield = 0;
                    Lb_MW_LeftBatchYield.Content = global.leftParameter.BatchYield.ToString();
                    Common.Common.SaveProductData(true);
                }
            }
        }

        private void Lb_MW_RightBatchYield_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (global.RunFlag) return;
            if (e.ChangedButton == MouseButton.Left)
            {
                if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("是否重置左平台批次产量"), Lang.T("提示"), MessageBoxButton.OKCancel, MessageBoxImage.Information, MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.OK)
                {
                    global.rightParameter.BatchYield = 0;
                    Lb_MW_RightBatchYield.Content = global.rightParameter.BatchYield.ToString();
                    Common.Common.SaveProductData(false);
                }
            }
        }

        private void Lb_MW_LeftAverageWorkHours_MouseDoubleClick(object sender, MouseButtonEventArgs e)

        {
            if (global.RunFlag) return;
            if (e.ChangedButton == MouseButton.Left)
            {
                if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("是否重置左平台平均工时"), Lang.T("提示"), MessageBoxButton.OKCancel, MessageBoxImage.Information, MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.OK)
                {
                    global.leftParameter.AverageWorkHours = 0;
                    Lb_MW_LeftAverageWorkHours.Content = global.leftParameter.AverageWorkHours.ToString();
                    Common.Common.SaveSystemData();
                }
            }
        }

        private void Lb_MW_RightAverageWorkHours_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (global.RunFlag) return;
            if (e.ChangedButton == MouseButton.Left)
            {
                if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("是否重置左平台平均工时"), Lang.T("提示"), MessageBoxButton.OKCancel, MessageBoxImage.Information, MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.OK)
                {
                    global.rightParameter.AverageWorkHours = 0;
                    Lb_MW_RightAverageWorkHours.Content = global.rightParameter.AverageWorkHours.ToString();
                    Common.Common.SaveSystemData();
                }
            }
        }

        private void Lb_MW_LeftPieceTime_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (global.RunFlag) return;
            if (e.ChangedButton == MouseButton.Left)
            {
                if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("是否重置左平台单片工时"), Lang.T("提示"), MessageBoxButton.OKCancel, MessageBoxImage.Information, MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.OK)
                {
                    global.leftParameter.PieceTime = 0;
                    Lb_MW_LeftPieceTime.Content = global.leftParameter.PieceTime.ToString();
                    Common.Common.SaveSystemData();
                }
            }
        }

        private void Lb_MW_RightPieceTime_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (global.RunFlag) return;
            if (e.ChangedButton == MouseButton.Left)
            {
                if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("是否重置右平台单片工时"), Lang.T("提示"), MessageBoxButton.OKCancel, MessageBoxImage.Information, MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.OK)
                {
                    global.rightParameter.PieceTime = 0;
                    Lb_MW_RightPieceTime.Content = global.rightParameter.PieceTime.ToString();
                    Common.Common.SaveSystemData();
                }
            }
        }

        public void SetLeftCutAmount()
        {
            try
            {
                if (global.leftParameter.CutAmountEnd > global.leftParameter.dt.Rows.Count || global.leftParameter.CutAmountEnd == 0)
                {
                    global.leftParameter.CutAmountStart = 1;
                    if (global.leftParameter.dt.Rows.Count > 0)
                        global.leftParameter.CutAmountEnd = global.leftParameter.dt.Rows.Count;
                    else
                        global.leftParameter.CutAmountEnd = 1;
                    if (global.leftParameter.CutAmountAppoint)
                    {
                        global.leftParameter.appointDt.Rows.Clear();
                        for (int i = global.leftParameter.CutAmountStart - 1; i < global.leftParameter.CutAmountEnd; i++)
                        {
                            global.leftParameter.appointDt.Rows.Add(global.leftParameter.dt.Rows[i][0].ToString(), global.leftParameter.dt.Rows[i][1].ToString(), true, Convert.ToInt32(global.leftParameter.dt.Rows[i][11].ToString()));
                        }
                    }
                }
                else
                {
                    if (!global.leftParameter.CutAmountAll)
                    {
                        switch (global.leftParameter.dt.Rows[global.leftParameter.CutAmountStart - 1][11])
                        {
                            case 32:
                                global.leftParameter.CutAmountStart = global.leftParameter.CutAmountStart - 1;
                                break;
                            case 62:
                                global.leftParameter.CutAmountStart = global.leftParameter.CutAmountStart - 1;
                                break;
                            case 63:
                                global.leftParameter.CutAmountStart = global.leftParameter.CutAmountStart - 2;
                                break;
                        }
                        switch (global.leftParameter.dt.Rows[global.leftParameter.CutAmountEnd - 1][11])
                        {
                            case 31:
                                global.leftParameter.CutAmountEnd = global.leftParameter.CutAmountEnd + 1;
                                break;
                            case 61:
                                global.leftParameter.CutAmountEnd = global.leftParameter.CutAmountEnd + 2;
                                break;
                            case 62:
                                global.leftParameter.CutAmountEnd = global.leftParameter.CutAmountEnd + 1;
                                break;
                        }
                    }
                    else
                    {
                        global.leftParameter.CutAmountStart = 1;
                        if (global.leftParameter.dt.Rows.Count > 0)
                            global.leftParameter.CutAmountEnd = global.leftParameter.dt.Rows.Count;
                        else
                            global.leftParameter.CutAmountEnd = 1;
                    }
                }
            }
            catch
            {
                ;
            }
        }

        public void SetLeftCutAmountUI()
        {
            try
            {
                //if (LeftCutAmountPopup.IsOpen)
                {
                    Tb_LeftStart.Text = global.leftParameter.CutAmountStart.ToString();
                    Tb_LeftEnd.Text = global.leftParameter.CutAmountEnd.ToString();
                    if (global.leftParameter.CutAmountAppoint)
                    {
                        Cb_LeftAppoint.IsChecked = true;
                        LeftAppointDataGrid.ItemsSource = global.leftParameter.appointDt.DefaultView;
                        LeftAppointDataGrid.UpdateLayout();
                        LeftAppointStatus = true;
                    }
                }
            }
            catch { }
        }

        public void SetRightCutAmount()
        {
            try
            {
                if (global.rightParameter.CutAmountEnd > global.rightParameter.dt.Rows.Count || global.rightParameter.CutAmountEnd == 0)
                {
                    global.rightParameter.CutAmountStart = 1;
                    if (global.rightParameter.dt.Rows.Count > 0)
                        global.rightParameter.CutAmountEnd = global.rightParameter.dt.Rows.Count;
                    else
                        global.rightParameter.CutAmountEnd = 1;
                    if (global.rightParameter.CutAmountAppoint)
                    {
                        global.rightParameter.appointDt.Rows.Clear();
                        for (int i = global.rightParameter.CutAmountStart - 1; i < global.rightParameter.CutAmountEnd; i++)
                        {
                            global.rightParameter.appointDt.Rows.Add(global.rightParameter.dt.Rows[i][0].ToString(), global.rightParameter.dt.Rows[i][1].ToString(), true, Convert.ToInt32(global.rightParameter.dt.Rows[i][11].ToString()));
                        }
                    }
                }
                else
                {
                    if (!global.rightParameter.CutAmountAll)
                    {
                        switch (global.rightParameter.dt.Rows[global.rightParameter.CutAmountStart - 1][11])
                        {
                            case 32:
                                global.rightParameter.CutAmountStart = global.rightParameter.CutAmountStart - 1;
                                break;
                            case 62:
                                global.rightParameter.CutAmountStart = global.rightParameter.CutAmountStart - 1;
                                break;
                            case 63:
                                global.rightParameter.CutAmountStart = global.rightParameter.CutAmountStart - 2;
                                break;
                        }
                        switch (global.rightParameter.dt.Rows[global.rightParameter.CutAmountEnd - 1][11])
                        {
                            case 31:
                                global.rightParameter.CutAmountEnd = global.rightParameter.CutAmountEnd + 1;
                                break;
                            case 61:
                                global.rightParameter.CutAmountEnd = global.rightParameter.CutAmountEnd + 2;
                                break;
                            case 62:
                                global.rightParameter.CutAmountEnd = global.rightParameter.CutAmountEnd + 1;
                                break;
                        }
                    }
                    else
                    {
                        global.rightParameter.CutAmountStart = 1;
                        if (global.rightParameter.dt.Rows.Count > 0)
                            global.rightParameter.CutAmountEnd = global.rightParameter.dt.Rows.Count;
                        else
                            global.rightParameter.CutAmountEnd = 1;
                    }
                }
            }
            catch { }
        }

        public void SetRightCutAmountUI()
        {
            try
            {
                //if (RightCutAmountPopup.IsOpen)
                {
                    Tb_RightStart.Text = global.rightParameter.CutAmountStart.ToString();
                    Tb_RightEnd.Text = global.rightParameter.CutAmountEnd.ToString();
                    if (global.rightParameter.CutAmountAppoint)
                    {
                        //Cb_RightAppoint.IsChecked = false;
                        Cb_RightAppoint.IsChecked = true;
                        RightAppointDataGrid.ItemsSource = global.rightParameter.appointDt.DefaultView;
                        RightAppointDataGrid.UpdateLayout();
                        RightAppointStatus = true;
                    }
                }
            }
            catch { }
        }

        private void Cb_AutoPrecipitron_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                //global.systemParameter.AutoPrecipitron = true;
                //global.systemParameter.ForcePrecipitron = false;
                Cb_ForcePrecipitron.IsChecked = false;
                Cb_ForcePrecipitron.IsEnabled = false;

                global.systemParameter.AutoPrecipitron = Common.Common.GetAndWriteParamChangeLog(Cb_AutoPrecipitron, Lang.T("自动集尘机"), global.systemParameter.AutoPrecipitron);
                global.systemParameter.ForcePrecipitron = Common.Common.GetAndWriteParamChangeLog(Cb_ForcePrecipitron, Lang.T("强制集尘机"), global.systemParameter.ForcePrecipitron);

                Common.Common.SaveSystemData();
            }
            catch { }
        }

        private void Cb_AutoPrecipitron_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                //global.systemParameter.AutoPrecipitron = false;
                global.systemParameter.AutoPrecipitron = Common.Common.GetAndWriteParamChangeLog(Cb_AutoPrecipitron, Lang.T("自动集尘机"), global.systemParameter.AutoPrecipitron);
                Cb_ForcePrecipitron.IsEnabled = true;
                Common.Common.SaveSystemData();
            }
            catch { }
        }

        private void Cb_ForcePrecipitron_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                //global.systemParameter.ForcePrecipitron = true;
                //global.systemParameter.AutoPrecipitron = false;
                Cb_AutoPrecipitron.IsChecked = false;
                Cb_AutoPrecipitron.IsEnabled = false;
                global.systemParameter.AutoPrecipitron = Common.Common.GetAndWriteParamChangeLog(Cb_AutoPrecipitron, Lang.T("自动集尘机"), global.systemParameter.AutoPrecipitron);
                global.systemParameter.ForcePrecipitron = Common.Common.GetAndWriteParamChangeLog(Cb_ForcePrecipitron, Lang.T("强制集尘机"), global.systemParameter.ForcePrecipitron);

                Common.Common.DustCollector(true, true, false);
                if (global.IsDoubleSpindles || (global.systemIO.Output.DustControl2.enable && global.systemParameter.DustModel == DustType.UP_DOWN))
                {
                    Common.Common.DustCollector(false, true, false);
                }
                Common.Common.SaveSystemData();
            }
            catch { }
        }

        private void Cb_ForcePrecipitron_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                //global.systemParameter.ForcePrecipitron = false;
                Cb_AutoPrecipitron.IsEnabled = true;

                global.systemParameter.ForcePrecipitron = Common.Common.GetAndWriteParamChangeLog(Cb_ForcePrecipitron, Lang.T("强制集尘机"), global.systemParameter.ForcePrecipitron);

                Common.Common.DustCollector(true, false, false);
                if (global.IsDoubleSpindles || global.systemIO.Output.DustControl2.enable)
                {
                    Common.Common.DustCollector(false, false, false);
                }
                Common.Common.SaveSystemData();
            }
            catch { }
        }

        public void ShowTestModeInfo(bool status)
        {
            if (status)
            {
                TestModeInfoPopup.VerticalOffset = 100;
                TestModeInfoPopup.HorizontalOffset = (this.Width - TestModeInfoPopupGrid.Width) / 2;
                TestModeInfoPopup.IsOpen = true;
            }
            else
            {
                TestModeInfoPopup.IsOpen = false;
            }
        }

        private void Btn_Minimized_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        public void SetRightPropertyVisable(bool Visable)//设置右侧切割路径文档及按钮是否可见
        {
            if (Visable)
            {
                RightProperty.Visibility = Visibility.Visible;
                RightPathDataGrid.Visibility = Visibility.Visible;
            }
            else
            {
                RightProperty.Visibility = Visibility.Hidden;
                RightPathDataGrid.Visibility = Visibility.Hidden;
            }
        }

        private void Btn_Function10_Click(object sender, RoutedEventArgs e)
        {
            Common.Common.CloseAllPopups();
            if (global.Machine.currMachineState != MachineState.EMERG)
            {
                mobileCarrierWindow = new MobileCarrierWindow();
                mobileCarrierWindow.Width = System.Windows.SystemParameters.PrimaryScreenHeight * 1300 / 768;
                mobileCarrierWindow.Height = System.Windows.SystemParameters.PrimaryScreenHeight;
                mobileCarrierWindow.Owner = this;
                mobileCarrierWindow.Show();
                //this.Activate();
                //this.Topmost = true;
                this.Activate();
            }
            else
            {
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("当前处于急停模式，请先复位"));
            }
            Common.Common.CloseAllPopups();
        }


        public void ShowMainMenu()
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                MainMenu.Visibility = Visibility.Visible;
                CameraBorder.Visibility = Visibility.Hidden;
                cameraPage.CameraSwitch(false);
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    //cameraPage.Rb_CameraOne.Visibility = Visibility.Hidden;
                    //cameraPage.Rb_CameraTwo.Visibility = Visibility.Hidden;
                }
                cameraPage.CameraPopup.IsOpen = false;
                MainWindow.cameraPage.canvas.IsEnabled = true;
                InfoTable.Visibility = Visibility.Visible;
                InfopageContainer.Visibility = Visibility.Hidden;
                CameraContainer.Visibility = Visibility.Hidden;
                InfopageContainer.Source = new Uri("pages/HomePage.xaml", UriKind.RelativeOrAbsolute);
            }));
        }

        /// <summary>
        /// 打开相机画面
        /// </summary>
        public void ShowCarmer()
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                MainMenu.Visibility = Visibility.Hidden;
                CameraBorder.Visibility = Visibility.Visible;
                CameraContainer.Visibility = Visibility.Visible;
                cameraPage.CameraSwitch(true);
            }));
            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {
                Common.Common.EnvironmentLightsByDouble();
            }
            else
            {
                Common.Common.EnvironmentLights(global.LPlat.PlatName, true);
            }


        }

        private void CameraContainer_LoadCompleted(object sender, NavigationEventArgs e)
        {
            var content = CameraContainer.Content as FrameworkElement;
            cameraPage = (CameraPage)content;
        }


        private void InfopageContainer_LoadCompleted(object sender, NavigationEventArgs e)
        {
            var content = InfopageContainer.Content as FrameworkElement;
            Infopage = content as IPageBase;
            Infopage = content as IPageBase;
            // 清除 Frame 后退栈，否则每次切换 Page 都会把所有历史页面和关联的 ParameterWindow 永久钉在内存中
            if (InfopageContainer.NavigationService != null)
            {
                while (InfopageContainer.NavigationService.RemoveBackEntry() != null) { }
            }

        }

        /// <summary>
        /// ???第一次创建应该会下放才对,需确认
        /// </summary>
        private void InitPalletizeLRParam()
        {
            //第一次创建档案情况下
            if (!global.leftParameter.haveSaved)
            {
                CoordSystem coord = new CoordSystem();
                AxisPos axis = new AxisPos();
                axis.num = global.systemParameter.iAxisMX;
                axis.pos = global.systemParameter.PcbInPos_MX;
                axis.enable = global.systemParameter.iAxisMX == -1 ? false : true; ;
                coord.MX = axis;

                axis.num = global.systemParameter.iAxisMY;
                axis.pos = global.systemParameter.PcbInPos_MY;
                axis.enable = global.systemParameter.iAxisMY == -1 ? false : true;
                coord.MY = axis;

                axis.num = global.systemParameter.iAxisMZ;
                axis.pos = global.systemParameter.PcbInPos_MZ;
                axis.enable = global.systemParameter.iAxisMZ == -1 ? false : true;
                coord.MZ = axis;

                axis.num = global.systemParameter.iAxisMR;
                axis.pos = global.systemParameter.PcbInPos_MR;
                axis.enable = global.systemParameter.iAxisMR == -1 ? false : true;
                coord.MR = axis;

                //入料
                global.leftParameter.PosIn = coord;

                //中转台位置
                axis.num = global.systemParameter.iAxisMX;
                axis.pos = global.systemParameter.TransportPos_MX;
                axis.enable = global.systemParameter.iAxisMX == -1 ? false : true; ;
                coord.MX = axis;

                axis.num = global.systemParameter.iAxisMY;
                axis.pos = global.systemParameter.TransportPos_MY;
                axis.enable = global.systemParameter.iAxisMY == -1 ? false : true;
                coord.MY = axis;

                axis.num = global.systemParameter.iAxisMZ;
                axis.pos = global.systemParameter.TransportPos_MZ;
                axis.enable = global.systemParameter.iAxisMZ == -1 ? false : true;
                coord.MZ = axis;

                axis.num = global.systemParameter.iAxisMR;
                axis.pos = global.systemParameter.TransportPos_MR;
                axis.enable = global.systemParameter.iAxisMR == -1 ? false : true;
                coord.MR = axis;

                global.leftParameter.TransportPos = coord;
                //真空组数
                global.leftParameter.InVacuumNum = global.systemParameter.InVacuumNum;
                global.leftParameter.WasteNum = global.systemParameter.WasteNum;
                global.leftParameter.OutVacuumNum = global.systemParameter.OutVacuumNum;

                // 左平台置料
                coord.MX.pos = global.systemParameter.PcbPutPos_MX;
                coord.MY.pos = global.systemParameter.PcbPutPos_MY;
                coord.MZ.pos = global.systemParameter.PcbPutPos_MZ;
                coord.MR.pos = global.systemParameter.PcbPutPos_MR;

                coord.Y.num = global.systemParameter.iAxisY1;
                coord.Y.pos = global.systemParameter.MaterialPlacePosY1;// 平台
                coord.Y.enable = true;
                global.leftParameter.LeftPlaInPos = new List<CoordSystem>();
                global.leftParameter.LeftPlaInPos.Add(coord);

                // 左平台取料
                coord.MX.pos = global.systemParameter.PcbTakePos_MX;
                coord.MY.pos = global.systemParameter.PcbTakePos_MY;
                coord.MZ.pos = global.systemParameter.PcbTakePos_MZ;
                coord.MR.pos = global.systemParameter.PcbTakePos_MR;
                coord.Y.num = global.systemParameter.iAxisY1;
                coord.Y.pos = global.systemParameter.PickUpPosY1;
                coord.Y.enable = true;
                global.leftParameter.LeftPlaOutPos = new List<CoordSystem>();
                global.leftParameter.LeftPlaOutPos.Add(coord);


                // 右平台置料  这中也存在风险 
                coord.MX.pos = global.systemParameter.PcbPutPos2_MX;
                coord.MY.pos = global.systemParameter.PcbPutPos2_MY;
                coord.MZ.pos = global.systemParameter.PcbPutPos_MZ;
                coord.MR.pos = global.systemParameter.PcbPutPos2_MR;
                coord.Y.num = global.systemParameter.iAxisY2;
                coord.Y.pos = global.systemParameter.MaterialPlacePosY2;
                coord.Y.enable = true;
                global.leftParameter.RightPlaInPos = new List<CoordSystem>();
                global.leftParameter.RightPlaInPos.Add(coord);

                // 右平台取料  这中也存在风险
                coord.MX.pos = global.systemParameter.PcbTakePos2_MX;
                coord.MY.pos = global.systemParameter.PcbTakePos2_MY;
                coord.MZ.pos = global.systemParameter.PcbTakePos_MZ;
                coord.MR.pos = global.systemParameter.PcbTakePos2_MR;
                coord.Y.num = global.systemParameter.iAxisY2;
                coord.Y.pos = global.systemParameter.PickUpPosY2;
                coord.Y.enable = true;
                global.leftParameter.RightPlaOutPos = new List<CoordSystem>();
                global.leftParameter.RightPlaOutPos.Add(coord);

                //第一出料位
                coord.MX.pos = global.systemParameter.PcbOutPos_MX;
                coord.MY.pos = global.systemParameter.PcbOutPos_MY;
                coord.MZ.pos = global.systemParameter.PcbOutPos_MZ;
                coord.MR.pos = global.systemParameter.PcbOutPos_MR;

                if (global.systemParameter.OutVacuumNum > 0)
                {
                    coord.vacuumNum = string.Join(",",Enumerable.Range(1, global.systemParameter.OutVacuumNum));
                }

                coord.Y.num = 0;
                coord.Y.pos = 0;
                coord.Y.enable = false;
                global.leftParameter.LeftOutPos = new List<CoordSystem>();
                global.leftParameter.LeftOutPos.Add(coord);

                //第二出料位
                coord.MX.pos = global.systemParameter.PcbOutPos_MX + global.systemParameter.PcbOutCompensate_MX;
                coord.MY.pos = global.systemParameter.PcbOutPos_MY + global.systemParameter.PcbOutCompensate_MY;
                coord.MZ.pos = global.systemParameter.PcbOutPos_MZ;
                coord.MR.pos = global.systemParameter.PcbOutPos_MR;

                if (global.systemParameter.OutVacuumNum > 0)
                {
                    coord.vacuumNum = string.Join(",", Enumerable.Range(1, global.systemParameter.OutVacuumNum));
                }
                coord.Y.num = 0;
                coord.Y.pos = 0;
                coord.Y.enable = false;
                global.leftParameter.RightOutPos = new List<CoordSystem>();
                global.leftParameter.RightOutPos.Add(coord);

                //NG料位-暂时没有开发当前功能
                global.leftParameter.NGPos = new List<CoordSystem>();
                global.leftParameter.NGPos.Add(coord);


                //左废板边   废板边这里对应不同设备可能存在数据安全隐患 需要上层处理
                coord.MX.pos = global.systemParameter.WastePos_MX;
                coord.MY.pos = global.systemParameter.WastePos_MY;
                coord.MZ.pos = 0;
                coord.MR.pos = global.systemParameter.WastePos_MR;

                axis.num = global.systemParameter.iAxisY1;
                axis.pos = global.systemParameter.LeftCuttingPosition;
                axis.enable = global.systemParameter.iAxisY1 == -1 ? false : true;
                coord.Y = axis;

                axis.num = global.systemParameter.iAxisY2;
                axis.pos = global.systemParameter.RightCuttingPosition;
                axis.enable = global.systemParameter.iAxisY2 == -1 ? false : true;
                coord.Y2 = axis;


                global.leftParameter.LeftDropPos = coord;


                //右废板边   废板边这里对应不同设备可能存在数据安全隐患
                coord.MX.pos = global.systemParameter.WastePos_MX;
                coord.MY.pos = global.systemParameter.WastePos_MY;
                coord.MZ.pos = 0;
                coord.MR.pos = global.systemParameter.WastePos_MR;

                axis.num = global.systemParameter.iAxisY1;
                axis.pos = global.systemParameter.LeftCuttingPosition;
                axis.enable = global.systemParameter.iAxisY1 == -1 ? false : true;
                coord.Y = axis;

                axis.num = global.systemParameter.iAxisY2;
                axis.pos = global.systemParameter.RightCuttingPosition;
                axis.enable = global.systemParameter.iAxisY2 == -1 ? false : true;
                coord.Y2 = axis;

                global.leftParameter.RightDropPos = coord;


                global.leftParameter.PcbSpeed = global.systemParameter.PcbSpeed;
                global.leftParameter.SlowSpeed = global.systemParameter.SlowSpeed;
                global.leftParameter.DecTime = global.systemParameter.DecTime;
                global.leftParameter.SlowTime = global.systemParameter.SlowTime;
                global.leftParameter.PCBWidth = global.systemParameter.PCBWidth;
                global.leftParameter.LeanAgainstDst = global.systemParameter.LeanAgainstDst;
                global.leftParameter.OutPCBWidth = global.systemParameter.OutPCBWidth;
                global.leftParameter.clampPosTranCJ = global.systemParameter.clampPosTranCJ;
                global.leftParameter.loosenPosTranCJ = global.systemParameter.loosenPosTranCJ;

            }


        }

        private void DisplayScanImg_Checked(object sender, RoutedEventArgs e)
        {

            try
            {
                if (global.systemParameter != null)
                {
                    global.systemParameter.DisplayScanImg = Common.Common.GetAndWriteParamChangeLog(DisplayScanImg, Lang.T("检视显示整板扫描图"), global.systemParameter.DisplayScanImg);

                    Common.Common.SaveSystemData();
                }
            }
            catch
            {

            }
        }

        private void DisplayScanImg_Unchecked(object sender, RoutedEventArgs e)
        {

            try
            {
                if (global.systemParameter != null)
                {
                    //global.systemParameter.DisplayScanImg = (bool)DisplayScanImg.IsChecked;
                    global.systemParameter.DisplayScanImg = Common.Common.GetAndWriteParamChangeLog(DisplayScanImg, Lang.T("检视显示整板扫描图"), global.systemParameter.DisplayScanImg);

                    Common.Common.SaveSystemData();
                }
            }
            catch
            {

            }
        }

        private void Tb_LeftSpeed_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToSingle(Tb_LeftSpeed.Text) < 1)
                {
                    Tb_LeftSpeed.Text = "1";
                }
                else if (Convert.ToSingle(Tb_LeftSpeed.Text) > 160)
                {
                    Tb_LeftSpeed.Text = "160";
                }
            }
            catch { }
        }

        private void Tb_RightSpeed_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToSingle(Tb_RightSpeed.Text) < 1)
                {
                    Tb_RightSpeed.Text = "1";
                }
                else if (Convert.ToSingle(Tb_RightSpeed.Text) > 160)
                {
                    Tb_RightSpeed.Text = "160";
                }
            }
            catch { }
        }

        /// <summary>
        /// 左防呆mark点选中
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Cb_LeftFoolProofParaPosition_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                if (global.leftParameter != null)
                {
                    global.leftParameter.FoolProofParaPosition = Common.Common.GetAndWriteParamChangeLog(Cb_LeftFoolProofParaPosition, Lang.T("防呆对位左"), global.leftParameter.FoolProofParaPosition);

                    Common.Common.SaveProductData(true);
                }
            }
            catch
            {

            }
        }

        /// <summary>
        /// 左防呆mark点取消选中
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Cb_LeftFoolProofParaPosition_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                if (global.leftParameter != null)
                {
                    //global.leftParameter.FoolProofParaPosition = (bool)Cb_LeftFoolProofParaPosition.IsChecked;
                    global.leftParameter.FoolProofParaPosition = Common.Common.GetAndWriteParamChangeLog(Cb_LeftFoolProofParaPosition, Lang.T("防呆对位左"), global.leftParameter.FoolProofParaPosition);

                    Common.Common.SaveProductData(true);
                }
            }
            catch
            {

            }
        }

        /// <summary>
        /// 右防呆mark点选中
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Cb_RightFoolProofParaPosition_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                if (global.rightParameter != null)
                {
                    global.rightParameter.FoolProofParaPosition = Common.Common.GetAndWriteParamChangeLog(Cb_RightFoolProofParaPosition, Lang.T("防呆对位右"), global.rightParameter.FoolProofParaPosition);

                    Common.Common.SaveProductData(false);
                }
            }
            catch
            {

            }
        }

        /// <summary>
        /// 右防呆mark点取消选中
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Cb_RightFoolProofParaPosition_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                if (global.rightParameter != null)
                {
                    global.rightParameter.FoolProofParaPosition = Common.Common.GetAndWriteParamChangeLog(Cb_RightFoolProofParaPosition, Lang.T("防呆对位右"), global.rightParameter.FoolProofParaPosition);

                    Common.Common.SaveProductData(false);
                }
            }
            catch
            {

            }
        }

        /// <summary>
        /// 左档案复制到右档案
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_LeftCopyToRight_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (global.rightParameter != null)
                {
                    LRParam lr = global.rightParameter;
                    lr.Workpiece = global.leftParameter.Workpiece;
                    lr.MuchMark = global.leftParameter.MuchMark;
                    lr.CutterDiameter = global.leftParameter.CutterDiameter;
                    global.rightParameter.dt = global.leftParameter.dt.Copy();
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        //补偿台板差异  当前复制逻辑异常待修改
                        for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                        {
                            if (Convert.ToInt32(global.rightParameter.dt.Rows[i][11]) == 7)
                            {
                                global.rightParameter.dt.Rows[i][3] = Convert.ToSingle(global.rightParameter.dt.Rows[i][7]);
                                global.rightParameter.dt.Rows[i][4] = Convert.ToSingle(global.rightParameter.dt.Rows[i][4]);
                                global.rightParameter.dt.Rows[i][7] = Convert.ToSingle(global.rightParameter.dt.Rows[i][3]);
                                global.rightParameter.dt.Rows[i][8] = Convert.ToSingle(global.rightParameter.dt.Rows[i][8]);
                            }
                            else
                            {
                                global.rightParameter.dt.Rows[i][3] = Convert.ToSingle(global.leftParameter.dt.Rows[i][3]) * -1;

                                if (!string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][5].ToString()))
                                {
                                    global.rightParameter.dt.Rows[i][5] = Convert.ToSingle(global.leftParameter.dt.Rows[i][5]) * -1;
                                }
                                if (!string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][7].ToString()))
                                {
                                    global.rightParameter.dt.Rows[i][7] = Convert.ToSingle(global.leftParameter.dt.Rows[i][7]) * -1;
                                }
                            }
                        }
                        for (int i = 0; i < global.leftParameter.BaseMarkPoint1.Length; i++)
                        {
                            global.rightParameter.BaseMarkPoint1[i].X = global.leftParameter.BaseMarkPoint2[i].X;
                            global.rightParameter.BaseMarkPoint1[i].Y = global.leftParameter.BaseMarkPoint1[i].Y;
                            global.rightParameter.BaseMarkPoint2[i].X = global.leftParameter.BaseMarkPoint1[i].X;
                            global.rightParameter.BaseMarkPoint2[i].Y = global.leftParameter.BaseMarkPoint2[i].Y;
                            global.rightParameter.ImageMark1[i] = ((Bitmap)global.leftParameter.ImageMark1[i]?.Clone()) ?? null;
                            global.rightParameter.ImageMark2[i] = ((Bitmap)global.leftParameter.ImageMark2[i]?.Clone()) ?? null;

                        }
                    }
                    else
                    {
                        //补偿台板差异
                        for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                        {
                            if (Convert.ToInt32(global.rightParameter.dt.Rows[i][11]) == 7)
                            {
                                global.rightParameter.dt.Rows[i][3] = Convert.ToSingle(global.leftParameter.dt.Rows[i][3]) + global.systemParameter.PlatOffsetX;
                                global.rightParameter.dt.Rows[i][4] = Convert.ToSingle(global.leftParameter.dt.Rows[i][4]) + global.systemParameter.PlatOffsetY;
                                global.rightParameter.dt.Rows[i][7] = Convert.ToSingle(global.leftParameter.dt.Rows[i][7]) + global.systemParameter.PlatOffsetX;
                                global.rightParameter.dt.Rows[i][8] = Convert.ToSingle(global.leftParameter.dt.Rows[i][8]) + global.systemParameter.PlatOffsetY;
                            }
                        }

                        for (int i = 0; i < global.leftParameter.BaseMarkPoint1.Length; i++)
                        {
                            global.rightParameter.BaseMarkPoint1[i].X = global.leftParameter.BaseMarkPoint1[i].X + global.systemParameter.PlatOffsetX;
                            global.rightParameter.BaseMarkPoint1[i].Y = global.leftParameter.BaseMarkPoint1[i].Y + global.systemParameter.PlatOffsetY;
                            global.rightParameter.BaseMarkPoint2[i].X = global.leftParameter.BaseMarkPoint2[i].X + global.systemParameter.PlatOffsetX;
                            global.rightParameter.BaseMarkPoint2[i].Y = global.leftParameter.BaseMarkPoint2[i].Y + global.systemParameter.PlatOffsetY;
                            global.rightParameter.ImageMark1[i] = ((Bitmap)global.leftParameter.ImageMark1[i]?.Clone()) ?? null;
                            global.rightParameter.ImageMark2[i] = ((Bitmap)global.leftParameter.ImageMark2[i]?.Clone()) ?? null;

                        }
                    }
                    global.rightParameter.SearchRectangle1 = global.leftParameter.SearchRectangle1;
                    global.rightParameter.SearchRectangle2 = global.leftParameter.SearchRectangle2;
                    global.rightParameter.CircleRadius1 = global.leftParameter.CircleRadius1;
                    global.rightParameter.CircleRadius2 = global.leftParameter.CircleRadius2;



                    //}
                    if (MessageBoxResult.Yes == ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("档案复制完成，是否保存?"), "Save", MessageBoxButton.YesNo, MessageBoxImage.None, MessageBoxResult.Yes, System.Windows.MessageBoxOptions.DefaultDesktopOnly))
                    {
                        Common.Common.SaveProductData(false);
                        RefreshDataGridFun();
                        SetRightCutAmount();
                        SetRightCutAmountUI();
                        Btn_RightCutAmountOk_Click(null, null);
                        RightCutAmountPopup.IsOpen = false;

                        Common.Common.WriteMessage(true, thisFile, "Btn_LeftCopyToRight_Click", (int)SystemErr.Err_None, Lang.T("左档案复制到右档案操作完成"));
                    }
                    else
                    {
                        global.rightParameter = lr;
                    }
                }
            }
            catch
            {

            }
        }

        /// <summary>
        /// 右档案复制到左档案
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_RightCopyToLeft_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (global.rightParameter != null)
                {
                    LRParam lr = global.leftParameter;
                    lr.Workpiece = global.rightParameter.Workpiece;
                    lr.MuchMark = global.rightParameter.MuchMark;
                    lr.CutterDiameter = global.rightParameter.CutterDiameter;
                    global.leftParameter.dt = global.rightParameter.dt.Copy();
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        //补偿台板差异
                        for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                        {
                            if (Convert.ToInt32(global.rightParameter.dt.Rows[i][11]) == 7)
                            {
                                global.leftParameter.dt.Rows[i][3] = Convert.ToSingle(global.rightParameter.dt.Rows[i][7]);
                                global.leftParameter.dt.Rows[i][4] = Convert.ToSingle(global.rightParameter.dt.Rows[i][4]);
                                global.leftParameter.dt.Rows[i][7] = Convert.ToSingle(global.rightParameter.dt.Rows[i][3]);
                                global.leftParameter.dt.Rows[i][8] = Convert.ToSingle(global.rightParameter.dt.Rows[i][8]);
                            }
                            else
                            {
                                global.leftParameter.dt.Rows[i][3] = Convert.ToSingle(global.leftParameter.dt.Rows[i][3]) * -1;

                                if (!string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][5].ToString()))
                                {
                                    global.leftParameter.dt.Rows[i][5] = Convert.ToSingle(global.leftParameter.dt.Rows[i][5]) * -1;
                                }
                                if (!string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][7].ToString()))
                                {
                                    global.leftParameter.dt.Rows[i][7] = Convert.ToSingle(global.leftParameter.dt.Rows[i][7]) * -1;
                                }
                            }
                        }
                        for (int i = 0; i < global.leftParameter.BaseMarkPoint1.Length; i++)
                        {
                            global.leftParameter.BaseMarkPoint1[i].X = global.rightParameter.BaseMarkPoint2[i].X;
                            global.leftParameter.BaseMarkPoint1[i].Y = global.rightParameter.BaseMarkPoint1[i].Y;
                            global.leftParameter.BaseMarkPoint2[i].X = global.rightParameter.BaseMarkPoint1[i].X;
                            global.leftParameter.BaseMarkPoint2[i].Y = global.rightParameter.BaseMarkPoint2[i].Y;
                            global.leftParameter.ImageMark1[i] = ((Bitmap)global.rightParameter.ImageMark1[i]?.Clone()) ?? null;
                            global.leftParameter.ImageMark2[i] = ((Bitmap)global.rightParameter.ImageMark2[i]?.Clone()) ?? null;

                        }
                    }
                    else
                    {
                        //补偿台板差异
                        for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                        {
                            if (Convert.ToInt32(global.leftParameter.dt.Rows[i][11]) == 7)
                            {
                                global.leftParameter.dt.Rows[i][3] = Convert.ToSingle(global.rightParameter.dt.Rows[i][3]) - global.systemParameter.PlatOffsetX;
                                global.leftParameter.dt.Rows[i][4] = Convert.ToSingle(global.rightParameter.dt.Rows[i][4]) - global.systemParameter.PlatOffsetY;
                                global.leftParameter.dt.Rows[i][7] = Convert.ToSingle(global.rightParameter.dt.Rows[i][7]) - global.systemParameter.PlatOffsetX;
                                global.leftParameter.dt.Rows[i][8] = Convert.ToSingle(global.rightParameter.dt.Rows[i][8]) - global.systemParameter.PlatOffsetY;
                            }
                        }
                        //if (global.leftParameter.BaseMarkPoint1[0] == null || global.leftParameter.BaseMarkPoint1[0].X == 0)
                        //{
                        global.leftParameter.BaseMarkPoint1[0].X = global.rightParameter.BaseMarkPoint1[0].X - global.systemParameter.PlatOffsetX;
                        global.leftParameter.BaseMarkPoint1[0].Y = global.rightParameter.BaseMarkPoint1[0].Y - global.systemParameter.PlatOffsetY;
                        global.leftParameter.BaseMarkPoint2[0].X = global.rightParameter.BaseMarkPoint2[0].X - global.systemParameter.PlatOffsetX;
                        global.leftParameter.BaseMarkPoint2[0].Y = global.rightParameter.BaseMarkPoint2[0].Y - global.systemParameter.PlatOffsetY;

                        for (int i = 0; i < global.leftParameter.BaseMarkPoint1.Length; i++)
                        {
                            global.leftParameter.BaseMarkPoint1[i].X = global.rightParameter.BaseMarkPoint1[i].X - global.systemParameter.PlatOffsetX;
                            global.leftParameter.BaseMarkPoint1[i].Y = global.rightParameter.BaseMarkPoint1[i].Y - global.systemParameter.PlatOffsetY;
                            global.leftParameter.BaseMarkPoint2[i].X = global.rightParameter.BaseMarkPoint2[i].X - global.systemParameter.PlatOffsetX;
                            global.leftParameter.BaseMarkPoint2[i].Y = global.rightParameter.BaseMarkPoint2[i].Y - global.systemParameter.PlatOffsetY;
                            global.leftParameter.ImageMark1[i] = (Bitmap)global.rightParameter.ImageMark1[i]?.Clone();
                            global.leftParameter.ImageMark2[i] = (Bitmap)global.rightParameter.ImageMark2[i]?.Clone();
                        }
                    }

                    global.leftParameter.SearchRectangle1 = global.rightParameter.SearchRectangle1;
                    global.leftParameter.SearchRectangle2 = global.rightParameter.SearchRectangle2;
                    global.leftParameter.CircleRadius1 = global.rightParameter.CircleRadius1;
                    global.leftParameter.CircleRadius2 = global.rightParameter.CircleRadius2;
                    if (MessageBoxResult.Yes == ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("档案复制完成，是否保存?"), "Save", MessageBoxButton.YesNo, MessageBoxImage.None, MessageBoxResult.Yes, System.Windows.MessageBoxOptions.DefaultDesktopOnly))
                    {
                        Common.Common.SaveProductData(true);
                        RefreshDataGridFun();
                        SetLeftCutAmount();
                        SetLeftCutAmountUI();
                        Btn_LeftCutAmountOk_Click(null, null);
                        LeftCutAmountPopup.IsOpen = false;
                        Common.Common.WriteMessage(true, thisFile, "Btn_RightCopyToLeft_Click", (int)SystemErr.Err_None, Lang.T("右档案复制到左档案操作完成"));
                    }
                    else
                    {
                        global.leftParameter = lr;
                    }
                }
            }
            catch
            {

            }
        }

        private void Btn_ManualCalMarkOK_Click(object sender, RoutedEventArgs e)
        {
            global.ManualOK = true;
            ManualCalMarkPopup.IsOpen = false;
            global.ManualCalMarkEvent.Set();
        }

        private void Btn_ManualCalMarkCanel_Click(object sender, RoutedEventArgs e)
        {
            global.ManualOK = false;
            ManualCalMarkPopup.IsOpen = false;
            global.ManualCalMarkEvent.Set();
            Common.Common.WriteMessage(false, "ProgramPage", "PlatformRunTreadFun", (int)SystemErr.Err_CutTask_FIND_MARK_FAIL, Lang.T("-->运行:-->MARK点查找失败"));
            //System.Windows.MessageBox.Show("请重新确认产品MARK点,退出操作面板，再重新进入程序设置界面设置");
            return;
        }

        /// <summary>
        /// 离子风开
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Cb_IonWind1_Checked(object sender, RoutedEventArgs e)
        {
            if (global.systemIO.Output.IonWind1.enable)
            {
                //IonWind
                int err = 0;
                Common.Common.WriteMessage(true, thisFile, "Cb_IonWind1_Checked", (int)SystemErr.Err_None, "-->" + Lang.T("左离子风打开"));

                global.motion.SetOutput(global.systemIO.Output.IonWind1.index, 1, ref err);
            }
        }

        /// <summary>
        /// 离子风关
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Cb_IonWind1_Unchecked(object sender, RoutedEventArgs e)
        {
            if (global.systemIO.Output.IonWind1.enable)
            {
                int err = 0;
                Common.Common.WriteMessage(true, thisFile, "Cb_IonWind1_Unchecked", (int)SystemErr.Err_None, "-->" + Lang.T("左离子风关闭"));

                global.motion.SetOutput(global.systemIO.Output.IonWind1.index, 0, ref err);
            }
        }

        private void Cb_IonWind2_Checked(object sender, RoutedEventArgs e)
        {
            if (global.systemIO.Output.IonWind2.enable)
            {
                int err = 0;
                Common.Common.WriteMessage(true, thisFile, "Cb_IonWind2_Checked", (int)SystemErr.Err_None, "-->" + Lang.T("右离子风打开"));

                global.motion.SetOutput(global.systemIO.Output.IonWind2.index, 1, ref err);
            }
        }

        private void Cb_IonWind2_Unchecked(object sender, RoutedEventArgs e)
        {
            if (global.systemIO.Output.IonWind2.enable)
            {
                int err = 0;
                Common.Common.WriteMessage(true, thisFile, "Cb_IonWind2_Unchecked", (int)SystemErr.Err_None, "-->" + Lang.T("右离子风关闭"));

                global.motion.SetOutput(global.systemIO.Output.IonWind2.index, 0, ref err);
            }
        }

        /// <summary>
        /// 静电消除器
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Cb_ElectrostaticEliminator_Checked(object sender, RoutedEventArgs e)
        {
            //STATIC_ELIMINATOR
        }

        private void Cb_ElectrostaticEliminator_Unchecked(object sender, RoutedEventArgs e)
        {

        }

        public string ScanCode = string.Empty;
        private void Tb_MesScanCode_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                try
                {
                    ScanCode = Tb_MesScanCode.Text;
                    ScanCode = ScanCode.Replace("|", "");
                    if (!string.IsNullOrEmpty(ScanCode))
                    {
                        Common.Common.WriteMessage(true, "MainWindow", "Tb_MesScanCode_KeyDown", (int)SystemErr.Err_None, "Barcode:" + ScanCode);

                    }
                    else
                    {
                        Common.Common.WriteMessage(false, "MainWindow", "Tb_MesScanCode_KeyDown", (int)SystemErr.Err_MES_SCAN_Failed, Lang.T("-->扫描条码为空请重新扫码"));
                    }
                }
                catch (Exception ex)
                {
                    MyLog.ErrLog(" ERR:" + ex);
                    Common.Common.WriteMessage(false, "MainWindow", "Tb_MesScanCode_KeyDown", (int)SystemErr.Err_MES_SCAN_Failed, Lang.T("-->扫描条码异常"));
                }
                //Tb_MesScanCode.Clear();
                Tb_MesScanCode.Focus();
            }
        }

        /// <summary>
        /// 左边扫码打开文档按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_LeftOpenFile_Click(object sender, RoutedEventArgs e)
        {
            string projPath = global.systemParameter.LeftProjPath;
            var scanCodeWindow = new ScanCodeBind(true, projPath);
            scanCodeWindow.ShowDialog();
        }

        /// <summary>
        /// 扫码打开文档
        /// </summary>
        /// <param name="localFilePath"></param>
        public void OpenFileFromScanCode(string localFilePath)
        {
            string openLFileName = string.Empty;
            string openRFileName = string.Empty;
            try
            {
                string projPath = global.systemParameter.LeftProjPath;
                string projName = global.systemParameter.LeftProjName;
                string fileNameWithSuffix = localFilePath.Substring(localFilePath.LastIndexOf("\\") + 1);
                string fileNameWithoutSuffix = fileNameWithSuffix.Substring(0, fileNameWithSuffix.LastIndexOf("."));
                string FilePath = localFilePath.Substring(0, localFilePath.LastIndexOf("\\"));
                global.systemParameter.LeftProjPath = FilePath + "\\";
                global.systemParameter.LeftProjName = fileNameWithoutSuffix + ".pro";

                if (!Common.Common.CheckProductName(true))
                {
                    global.systemParameter.LeftProjPath = projPath;
                    global.systemParameter.LeftProjName = projName;
                    Common.Common.WriteMessage(false, thisFile, "OpenFileFromScanCode", (int)SystemErr.Err_System_LoadProject_Failed, DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("档案加载有误,请确认档案名称和文件是否存在！"));
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案加载有误,请确认档案名称和文件是否存在！"), MessageButton.YesNo, MessageLevel.Warn);
                    return;
                }

                BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.LeftProjPath, global.systemParameter.LeftProjName);
                global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;

                if (global.leftParameter == null)
                    global.leftParameter = new LRParam();

                this.LeftDataGrid.ItemsSource = global.leftParameter.dt.DefaultView;
                this.LeftDataGrid.UpdateLayout();
                int firstHyphenIndex = projName.IndexOf('-');
                if (firstHyphenIndex != -1)
                {
                    openLFileName = projName.Substring(firstHyphenIndex + 1);
                }
                //Tb_Property4.Text = global.systemParameter.LeftProjName;
                //Lb_MW_LeftProductName.Content = global.systemParameter.LeftProjName;
                Tb_Property4.Text = openLFileName;
                Lb_MW_LeftProductName.Content = openLFileName;
                Cb_LeftFoolProofParaPosition.IsChecked = global.leftParameter.FoolProofParaPosition;
                SetLeftCutAmount();
                SetLeftCutAmountUI();
                SetLeftInfoUI();
                Common.Common.SaveProductData(true);
                LeftArchivePopup.IsOpen = false;

                if (global.systemParameter.LRConsistency && global.IsDoublePlat)
                {
                    string path = FilePath + "-R\\";
                    string name = fileNameWithoutSuffix.Substring(fileNameWithoutSuffix.Length - 2);
                    if (name == "-L")
                    {
                        name = fileNameWithoutSuffix.Substring(0, fileNameWithoutSuffix.Length - 1) + "R" + ".pro";
                    }
                    else
                    {
                        name = fileNameWithoutSuffix + "-R" + ".pro";
                    }

                    if (File.Exists(System.IO.Path.Combine(path, name)))
                    {
                        global.systemParameter.RightProjPath = path;
                        global.systemParameter.RightProjName = name;

                        BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.RightProjPath, global.systemParameter.RightProjName);
                        global.rightParameter = BinaryFormatterClass.Deserialize() as LRParam;
                        if (global.rightParameter == null)
                            global.rightParameter = new LRParam();

                        this.RightDataGrid.ItemsSource = global.rightParameter.dt.DefaultView;
                        this.RightDataGrid.UpdateLayout();
                        int dotIndex = openLFileName.LastIndexOf('.');
                        if (dotIndex > 0)
                        {
                            openRFileName = openLFileName.Substring(0, dotIndex - 1) + "R" + openLFileName.Substring(dotIndex);
                        }
                        Tb_Property8.Text = openRFileName;
                        //Tb_Property8.Text = global.systemParameter.RightProjName;
                        Lb_MW_RightProductName.Content = global.systemParameter.RightProjName;
                        Cb_RightFoolProofParaPosition.IsChecked = global.rightParameter.FoolProofParaPosition;
                        SetRightCutAmount();
                        SetRightCutAmountUI();
                        SetRightInfoUI();
                        Common.Common.SaveProductData(false);
                    }
                    else
                    {
                        if (MessageBoxResult.OK == ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("未查找到标准规则命名的右档案，将新建右档案请确认！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.None, MessageBoxResult.Yes, System.Windows.MessageBoxOptions.DefaultDesktopOnly))
                        {
                            global.systemParameter.RightProjPath = path;
                            global.systemParameter.RightProjName = name;
                            if (!Directory.Exists(global.systemParameter.RightProjPath))
                            {
                                Directory.CreateDirectory(global.systemParameter.RightProjPath);
                            }
                            global.rightParameter = new LRParam();

                            this.RightDataGrid.ItemsSource = global.rightParameter.dt.DefaultView;
                            this.RightDataGrid.UpdateLayout();
                            Tb_Property8.Text = global.systemParameter.RightProjName;
                            Lb_MW_RightProductName.Content = global.systemParameter.RightProjName;
                            global.rightParameter.CumulativeProduction = 0;
                            Lb_MW_RightCumulativeProduction.Content = global.rightParameter.CumulativeProduction.ToString();
                            global.rightParameter.BatchYield = 0;
                            Lb_MW_RightBatchYield.Content = global.rightParameter.BatchYield.ToString();
                            global.rightParameter.AverageWorkHours = 0;
                            Lb_MW_RightAverageWorkHours.Content = global.rightParameter.AverageWorkHours.ToString();
                            global.rightParameter.PieceTime = 0;
                            Lb_MW_RightPieceTime.Content = global.rightParameter.PieceTime.ToString();
                            global.rightParameter.CutAmountAll = true;
                            Cb_RightAll.IsChecked = true;
                            global.rightParameter.CameraFocalDistance = global.systemParameter.DefaultFocusPosition;
                            Cb_RightFoolProofParaPosition.IsChecked = global.rightParameter.FoolProofParaPosition;
                            global.rightParameter.WorkingHeight = 25;
                            global.rightParameter.WorkingHeight2 = 25;
                            global.rightParameter.markType = MarkSearchType.Template_Circle;
                            global.rightParameter.RestrictedArea = 200;
                            global.rightParameter.MatchedFilter = 0;
                            global.rightParameter.TemplateFiltering = 0;
                            global.rightParameter.AutomaticThreshold = true;
                            global.rightParameter.Number = 1;
                            SetRightCutAmount();
                            SetRightCutAmountUI();
                            Common.Common.SaveProductData(false);
                        }
                    }
                }

                Btn_Property2_Click(null, null);
                Common.Common.SaveSystemData();
                MesHelper.LoadProdect();

            }
            catch { }
        }

        /// <summary>
        /// 右边扫码开档
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_RightOpenFile_Click(object sender, RoutedEventArgs e)
        {
            //string projPath = global.systemParameter.LeftProjPath;
            string projPath = global.systemParameter.RightProjPath;
            var scanCodeWindow = new ScanCodeBind(true, projPath);
            scanCodeWindow.ShowDialog();
        }
        public void OpenRightFileFromScanCode(string localFilePath)
        {
            string openRFileName = string.Empty;
            try
            {
                string projPath = global.systemParameter.RightProjPath;
                string projName = global.systemParameter.RightProjName;
                string fileNameWithSuffix = localFilePath.Substring(localFilePath.LastIndexOf("\\") + 1);
                string fileNameWithoutSuffix = fileNameWithSuffix.Substring(0, fileNameWithSuffix.LastIndexOf("."));
                string FilePath = localFilePath.Substring(0, localFilePath.LastIndexOf("\\"));
                global.systemParameter.RightProjPath = FilePath + "\\";
                global.systemParameter.RightProjName = fileNameWithoutSuffix + ".pro";

                if (!Common.Common.CheckProductName(false))
                {
                    global.systemParameter.RightProjPath = projPath;
                    global.systemParameter.RightProjName = projName;
                    Common.Common.WriteMessage(false, thisFile, "OpenRightFileFromScanCode", (int)SystemErr.Err_System_LoadProject_Failed, DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + Lang.T("档案加载有误,请确认档案名称和文件是否存在！"));
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案加载有误,请确认档案名称和文件是否存在！"), MessageButton.YesNo, MessageLevel.Warn);
                    return;
                }

                BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.RightProjPath, global.systemParameter.RightProjName);
                global.rightParameter = BinaryFormatterClass.Deserialize() as LRParam;
                if (global.rightParameter == null)
                    global.rightParameter = new LRParam();

                this.RightDataGrid.ItemsSource = global.rightParameter.dt.DefaultView;
                this.RightDataGrid.UpdateLayout();
                int firstHyphenIndex = projName.IndexOf('-');
                if (firstHyphenIndex != -1)
                {
                    openRFileName = projName.Substring(firstHyphenIndex + 1);
                }
                //Tb_Property8.Text = global.systemParameter.RightProjName;
                //Lb_MW_RightProductName.Content = global.systemParameter.RightProjName;
                Tb_Property8.Text = openRFileName;
                Lb_MW_RightProductName.Content = openRFileName;
                Cb_RightFoolProofParaPosition.IsChecked = global.rightParameter.FoolProofParaPosition;
                SetRightCutAmount();
                SetRightCutAmountUI();
                SetRightInfoUI();
                RightArchivePopup.IsOpen = false;

                Btn_Property6_Click(null, null);

                Common.Common.SaveProductData(false);
                MesHelper.LoadProdect();
            }
            catch { }
        }

        /// <summary>
        /// 导入离线编程档案
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_LoadGerBer_Click(object sender, RoutedEventArgs e)
        {
            CustormFileDialog openFileDialog = new CustormFileDialog(FileDlgType.OpenFileDlg);
            openFileDialog.Filter = "Program Files (*.Xml)|*.Xml|All File (*.*)|*.*";
            openFileDialog.InitialDirectory = global.systemParameter.LeftProjPath;
            openFileDialog.RestoreDirectory = true;
            openFileDialog.DisableDelete = true;
            GerberPath gerberPath = new GerberPath();
            if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                gerberPath = XmlGerberPath.DeserializeFromXml(openFileDialog.FileName);
                if (gerberPath.LocusBases != null)
                {
                    //检查当前档案是否存在数据
                    //检查当前档案是否已制作mark点
                    if (global.leftParameter.ImageMark1[0] == null)
                    {
                        //提示 请先制作mark点
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先制作mark点！"), MessageButton.Yes, MessageLevel.Error);
                        return;
                    }
                    else if (global.leftParameter.Workpiece > 1 && global.leftParameter.ImageMark1[1] == null)
                    {
                        //提示 请先制作mark点
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先制作mark点！"), MessageButton.Yes, MessageLevel.Error);
                        return;
                    }

                    if (global.leftParameter.Workpiece == 1 && global.leftParameter.dt.Rows.Count > 0)
                    {
                        MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案已存在切割笔画，请确认是否需要覆盖合并！"), MessageButton.YesNo, MessageLevel.Error);
                        if (r.Type == ResultType.No) return;
                    }
                    //这里的逻辑存在安全隐患
                    if (global.leftParameter.Workpiece > 1 && global.leftParameter.dt.Rows.Count > global.leftParameter.Workpiece)
                    {
                        MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案已存在切割笔画，请确认是否需要覆盖合并！"), MessageButton.YesNo, MessageLevel.Error);
                        if (r.Type == ResultType.No) return;
                    }
                    //排序数据
                    datetableCopy(1, gerberPath);
                }
                else
                {
                    //加载文档失败请确认文档是否正确
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案加载失败，请确认档案格式是否正确！"), MessageButton.Yes, MessageLevel.Error);
                    return;
                }

                Common.Common.WriteMessage(true, thisFile, "Btn_LoadGerBer_Click", (int)SystemErr.Err_None, Lang.T("导入离线编程档案完成"));
            }
        }

        /// <summary>
        /// 汇入离线编程
        /// </summary>
        /// <param name="index">1-左 2-右</param>
        /// <param name="gerberPath">离线文档路径数据</param>
        private void datetableCopy(int index, GerberPath gerberPath)
        {
            List<LocusBase> locusBases = (List<LocusBase>)gerberPath.GetOrderedLocusBases();
            DataTable dt = new DataTable();
            int workPice = 0;
            int count = 0;
            if (index == 1)
            {
                dt = global.leftParameter.dt.Copy();
                workPice = global.leftParameter.Workpiece;
                count = global.leftParameter.dt.Rows.Count;
            }
            else
            {
                dt = global.rightParameter.dt.Copy();
                workPice = global.rightParameter.Workpiece;
                count = global.rightParameter.dt.Rows.Count;
            }
            List<DataTable> ds = new List<DataTable>();
            DataTable dataTable = new DataTable();
            dataTable = dt;
            for (int i = 0; i < workPice; i++)
            {
                dataTable = new DataTable();
                dataTable = dt;
                ds.Add(dataTable);
            }
            dataTable = new DataTable();
            dataTable = dt.Clone();
            int MI = 1;
            for (int i = 0; i < count; i++)
            {
                switch (Convert.ToInt32(dt.Rows[i][11].ToString()))
                {
                    case 7:
                        if (Convert.ToInt32(dt.Rows[i][2].ToString()) > 1)
                        {
                            ds[Convert.ToInt32(dt.Rows[i][2].ToString()) - 2] = dataTable.Copy();

                            MI++;
                        }

                        dataTable = new DataTable();
                        dataTable = dt.Clone();
                        break;
                    default:
                        //dataTable.ImportRow(global.leftParameter.dt.Rows[i]);
                        break;
                }
            }
            ds[MI - 1] = dataTable.Copy();
            int angle = 0;
            int cutter = 0;
            //当前没添加锯片模式
            for (int i = 0; i < locusBases.Count; i++)
            {
                int id = Convert.ToInt32(locusBases[i].GroupID.ToString());
                if (id <= ds.Count)
                {
                    switch (locusBases[i].LocuseType)
                    {
                        case LType.线:

                            ds[id - 1].Rows.Add((ds[id - 1].Rows.Count + 1).ToString(), Lang.T("线"), ((int)(locusBases[i].PatiernType)).ToString("X2"),
                             locusBases[i].StartPoint.X.ToString("f3"), locusBases[i].StartPoint.Y.ToString("f3"), "", "", locusBases[i].EndPoint.X.ToString("f3"), locusBases[i].EndPoint.Y.ToString("f3"),
                             locusBases[i].Speed.ToString(), locusBases[i].Raised.ToString(), 1, angle, cutter);
                            break;
                        case LType.点:

                            ds[id - 1].Rows.Add((ds[id - 1].Rows.Count + 1).ToString(), Lang.T("点"), ((int)(locusBases[i].PatiernType)).ToString("X2"),
                            locusBases[i].StartPoint.X.ToString("f3"), locusBases[i].StartPoint.Y.ToString("f3"), "", "", "", "",
                            locusBases[i].Speed.ToString(), locusBases[i].Raised.ToString(), 2, angle, cutter);
                            break;
                        case LType.L线:
                            ds[id - 1].Rows.Add((ds[id - 1].Rows.Count + 1).ToString(), Lang.T("L型1"), ((int)(locusBases[i].PatiernType)).ToString("X2"),
                                                locusBases[i].StartPoint.X.ToString("f3"), locusBases[i].StartPoint.Y.ToString("f3"), "", "", locusBases[i].Midpoint1.X.ToString("f3"), locusBases[i].Midpoint1.Y.ToString("f3"),
                                                locusBases[i].Speed.ToString(), locusBases[i].Raised.ToString(), 31, angle, cutter);
                            ds[id - 1].Rows.Add((ds[id - 1].Rows.Count + 1).ToString(), Lang.T("L型2"), ((int)(locusBases[i].PatiernType)).ToString("X2"),
                                                locusBases[i].Midpoint1.X.ToString("f3"), locusBases[i].Midpoint1.Y.ToString("f3"), "", "", locusBases[i].EndPoint.X.ToString("f3"), locusBases[i].EndPoint.Y.ToString("f3"),
                                                locusBases[i].Speed.ToString(), locusBases[i].Raised.ToString(), 32, angle, cutter);
                            break;

                        case LType.圆弧:
                            ds[id - 1].Rows.Add((ds[id - 1].Rows.Count + 1).ToString(), Lang.T("弧"), ((int)(locusBases[i].PatiernType)).ToString("X2"),
                                                locusBases[i].StartPoint.X.ToString("f3"), locusBases[i].StartPoint.Y.ToString("f3"),
                                                locusBases[i].Midpoint1.X.ToString("f3"), locusBases[i].Midpoint1.Y.ToString("f3"),
                                                locusBases[i].EndPoint.X.ToString("f3"), locusBases[i].EndPoint.Y.ToString("f3"),
                                                locusBases[i].Speed.ToString(), locusBases[i].Raised.ToString(), 4, angle, cutter);
                            break;
                        case LType.圆:
                            ds[id - 1].Rows.Add((ds[id - 1].Rows.Count + 1).ToString(), Lang.T("圆"), ((int)(locusBases[i].PatiernType)).ToString("X2"),
                                                locusBases[i].StartPoint.X.ToString("f3"), locusBases[i].StartPoint.Y.ToString("f3"),
                                                locusBases[i].Midpoint1.X.ToString("f3"), locusBases[i].Midpoint1.Y.ToString("f3"),
                                                locusBases[i].EndPoint.X.ToString("f3"), locusBases[i].EndPoint.Y.ToString("f3"),
                                                locusBases[i].Speed.ToString(), locusBases[i].Raised.ToString(), 5, angle, cutter);
                            break;
                        //U_TYPE_1
                        case LType.U1:
                            ds[id - 1].Rows.Add((ds[id - 1].Rows.Count + 1).ToString(), Lang.T("⨆型1"), ((int)(locusBases[i].PatiernType)).ToString("X2"),
                                                locusBases[i].StartPoint.X.ToString("f3"), locusBases[i].StartPoint.Y.ToString("f3"),
                                                    "", "",
                                                locusBases[i].EndPoint.X.ToString("f3"), locusBases[i].EndPoint.Y.ToString("f3"),
                                                locusBases[i].Speed.ToString(), locusBases[i].Raised.ToString(), 61, angle, cutter);
                            break;
                        case LType.U2:
                            ds[id - 1].Rows.Add((ds[id - 1].Rows.Count + 1).ToString(), Lang.T("⨆型2"), ((int)(locusBases[i].PatiernType)).ToString("X2"),
                                                locusBases[i].StartPoint.X.ToString("f3"), locusBases[i].StartPoint.Y.ToString("f3"),
                                                "", "",
                                                locusBases[i].EndPoint.X.ToString("f3"), locusBases[i].EndPoint.Y.ToString("f3"),
                                                locusBases[i].Speed.ToString(), locusBases[i].Raised.ToString(), 62, angle, cutter);
                            break;
                        case LType.U3:
                            ds[id - 1].Rows.Add((ds[id - 1].Rows.Count + 1).ToString(), Lang.T("⨆型3"), ((int)(locusBases[i].PatiernType)).ToString("X2"),
                                                locusBases[i].StartPoint.X.ToString("f3"), locusBases[i].StartPoint.Y.ToString("f3"),
                                                "", "",
                                                locusBases[i].EndPoint.X.ToString("f3"), locusBases[i].EndPoint.Y.ToString("f3"),
                                                locusBases[i].Speed.ToString(), locusBases[i].Raised.ToString(), 63, angle, cutter);
                            break;
                        default:
                            break;
                    }
                }
            }
            ResetDataTable(index, ds);
            if (index == 1)
            {
                Common.Common.SaveProductData(true);
            }
            else
            {
                Common.Common.SaveProductData(false);
            }
        }
        public void ResetDataTable(int index, List<DataTable> ds)
        {

            if (index == 1)
            {
                if (global.leftParameter.Workpiece > 1)
                {
                    if (ds.Count > 0)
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
                }
                else
                {
                    global.leftParameter.dt.Rows.Clear();
                    global.leftParameter.dt = ds[0].Copy();
                }
                //Btn_LeftCutAmountOk_Click(null,null);
            }
            else if (index == 2)
            {
                if (global.rightParameter.Workpiece > 1)
                {
                    if (ds.Count > 0)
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
                else
                {
                    global.rightParameter.dt.Rows.Clear();
                    global.rightParameter.dt = ds[0].Copy();
                }
                //Btn_RightCutAmountOk_Click(null, null);
            }

            RefreshDataGridFun();
        }

        private void Btn_RightLoadGerBer_Click(object sender, RoutedEventArgs e)
        {
            CustormFileDialog openFileDialog = new CustormFileDialog(FileDlgType.OpenFileDlg);
            openFileDialog.Filter = "Program Files (*.Xml)|*.Xml|ALL FILE (*.*)|*.*";
            openFileDialog.InitialDirectory = global.systemParameter.RightProjPath;
            openFileDialog.RestoreDirectory = true;
            openFileDialog.DisableDelete = true;
            GerberPath gerberPath = new GerberPath();
            if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                gerberPath = XmlGerberPath.DeserializeFromXml(openFileDialog.FileName);
                if (gerberPath.LocusBases != null)
                {
                    //检查当前档案是否存在数据
                    //检查当前档案是否已制作mark点
                    if (global.rightParameter.ImageMark1[0] == null)
                    {
                        //提示 请先制作mark点
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先制作mark点！"), MessageButton.Yes, MessageLevel.Error);
                        return;
                    }
                    else if (global.rightParameter.Workpiece > 1 && global.rightParameter.ImageMark1[1] == null)
                    {
                        //提示 请先制作mark点
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先制作mark点！"), MessageButton.Yes, MessageLevel.Error);
                        return;
                    }

                    if (global.rightParameter.Workpiece == 1 && global.rightParameter.dt.Rows.Count > 0)
                    {
                        MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案已存在切割笔画，请确认是否需要覆盖合并！"), MessageButton.YesNo, MessageLevel.Error);
                        if (r.Type == ResultType.No) return;
                    }
                    //这里的逻辑存在安全隐患
                    if (global.rightParameter.Workpiece > 1 && global.rightParameter.dt.Rows.Count > global.rightParameter.Workpiece)
                    {
                        MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案已存在切割笔画，请确认是否需要覆盖合并！"), MessageButton.YesNo, MessageLevel.Error);
                        if (r.Type == ResultType.No) return;
                    }
                    //排序数据
                    datetableCopy(2, gerberPath);
                }
                else
                {
                    //加载文档失败请确认文档是否正确
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案加载失败，请确认档案格式是否正确！"), MessageButton.Yes, MessageLevel.Error);
                    return;
                }
            }
        }

        private void Btn_Exit_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            Btn_Exit.Focusable = false;
            LeftDataGrid.Focusable = true;
        }

        private void Btn_Minimized_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            Btn_Minimized.Focusable = false;
            LeftDataGrid.Focusable = true;
        }

        private void Btn_TestTest_Click(object sender, RoutedEventArgs e)
        {
            //  Font.CalculateControlSize.PrintControlTextInfo(this.TX_VisonAlignment);
        }

        private void Version_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            VersionLog frmLog = new VersionLog(global.IndexLanguage);

            frmLog.Show();
        }

        private void Rb_Camera1_Checked(object sender, RoutedEventArgs e)
        {
            if (Rb_Camera1.Focusable && global.IsStart)
            {
                global.Shot = true;
                cameraPage.CameraChange(1);
                global.Shot = false;
            }
        }

        private void Rb_Camera2_Checked(object sender, RoutedEventArgs e)
        {
            if (Rb_Camera2.Focusable && global.IsStart)
            {
                global.Shot = true;
                cameraPage.CameraChange(2);
                global.Shot = false;
            }
        }

        /// <summary>
        /// 安全门锁
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Lock_Click(object sender, RoutedEventArgs e)
        {
            if (global.Machine.currMachineState == MachineState.RUN
                || global.Machine.currMachineState == MachineState.STARTING
                || global.Machine.currMachineState == MachineState.STOPPING)
            {
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("设备运行中禁止解锁正面安全门！"), MessageButton.Yes, MessageLevel.Warn);
                return;
            }
            int err = 0;
            if (Common.Common.SwitchSafeDoorLock(false, ref err))
            {
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("正面安全门解锁成功。"), MessageButton.Yes, MessageLevel.None);
            }
        }


        #region 监控外部MES对分板机发送的控制指令

        #region MES请求处理器

        //同步处理 MES 指令（在后台线程执行）
        private string HandleMesCommand(GeneralRemoteServerControlModel model)
        {
            //可通过 Dispatcher 更新 UI（如需实时显示）
            Dispatcher.Invoke(() =>
            {
                MesLogger.Info($"收到MES服务器指令: {model.MesServerControlMachineCommand}\n");
            });

            try
            {
                // 获取当前应用的 Dispatcher
                var dispatcher = System.Windows.Application.Current?.Dispatcher;
                if (dispatcher == null)
                {
                    MesLogger.Error("无法获取 Dispatcher，当前无 UI 线程上下文");
                    return "";
                }

                switch (model.MesServerControlMachineCommand)
                {
                    case AllEnum.MesServerControlMachineCommandEnum.MACHINE_SWITCH_PROGRAM_NAME:
                        MesLogger.Info("收到MES请求切换程序/配方");
                        Common.Common.WriteMessage(true, thisFile, "HandleMesCommand", (int)SystemErr.Err_None,
                            "收到MES请求切换程序/配方");

                        if (!global.isStoping)
                        {
                            MesLogger.Info("机台不处于停止状态，禁止切换！");
                            Common.Common.WriteMessage(true, thisFile, "HandleMesCommand", (int)SystemErr.Err_None,
                                "机台不处于停止状态，禁止切换！");
                            break;
                        }

                        dispatcher.BeginInvoke(new Action(() =>
                        {
                            try
                            {
                                if (model == null || model.RemoteProgramSwitchModel == null)
                                {
                                    MesLogger.Error("切换档案失败：RemoteProgramSwitchModel 为空");
                                    return;
                                }
                                string programName = model.RemoteProgramSwitchModel.ProgramName;
                                if (string.IsNullOrWhiteSpace(programName))
                                {
                                    MesLogger.Error("切换档案失败：ProgramName 为空");
                                    return;
                                }

                                var platformsType = model.RemoteProgramSwitchModel.platformsType;
                                bool isLeft;
                                if (platformsType == AllEnum.PlatformsTypeEnum.LEFT_FIXTURE_SEPARATOR)
                                    isLeft = true;
                                else if (platformsType == AllEnum.PlatformsTypeEnum.RIGHT_FIXTURE_SEPARATOR)
                                    isLeft = false;
                                else
                                {
                                    MesLogger.Error($"下发的切换档案类型错误（{platformsType}），禁止切换！");
                                    Common.Common.WriteMessage(false, thisFile, "HandleMesCommand", (int)SystemErr.Err_None,
                                        $"下发的切换档案类型错误（{platformsType}），禁止切换！");
                                    return;
                                }

                                // 单平台机不接受右平台请求
                                if (!global.IsDoublePlat && !isLeft)
                                {
                                    MesLogger.Error("单平台机台不接受右平台切换请求，已忽略");
                                    return;
                                }

                                string finalPath = ResolveRecipeFilePath(programName, isLeft);
                                if (finalPath == null)
                                {
                                    string msg = $"切换档案失败：未找到文件（programName={programName}, 平台={(isLeft ? "左" : "右")}）";
                                    MesLogger.Error(msg);
                                    Common.Common.WriteMessage(false, thisFile, "HandleMesCommand", (int)SystemErr.Err_None, msg);
                                    Seprays.Core.Control.MessageWindow.ShowDialog(
                                        $"MES 请求切换档案失败，未找到【{programName}】",
                                        MessageButton.Yes, MessageLevel.Warn);
                                    return;
                                }

                                bool ok = SwitchRecipe(finalPath);
                                string sideText = isLeft ? "左" : "右";
                                string fileName = System.IO.Path.GetFileName(finalPath);

                                if (ok)
                                {
                                    MesLogger.Info($"{sideText}平台档案已被远程切换为 {fileName}！");
                                    Common.Common.WriteMessage(true, thisFile, "HandleMesCommand", (int)SystemErr.Err_None,
                                        $"{sideText}平台档案已被远程切换为 {fileName}！");
                                    MesHelper.LoadProdect();
                                }
                                else
                                {
                                    MesLogger.Error($"{sideText}平台档案切换失败（详情见 MesLogger）");
                                    Common.Common.WriteMessage(false, thisFile, "HandleMesCommand", (int)SystemErr.Err_None,
                                        $"{sideText}平台档案切换失败");
                                }
                            }
                            catch (Exception ex)
                            {
                                MesLogger.Error("HandleMesCommand MACHINE_SWITCH_PROGRAM_NAME 异常: " + ex.Message);
                                Common.Common.WriteMessage(false, thisFile, "HandleMesCommand", (int)SystemErr.Err_None,
                                    "远程切换档案异常：" + ex.Message);
                            }
                        }));
                        break;
                    case AllEnum.MesServerControlMachineCommandEnum.MACHINE_UPDATE_PROGRAM_DATA:
                        MesLogger.Error("收到MES请求机台修改档案具体数据");
                        break;
                    case AllEnum.MesServerControlMachineCommandEnum.MACHINE_STOP:
                        MesLogger.Info(Lang.T("收到MES请求停止机台"));
                        // 异步执行：停止机器 + 禁用按钮 + 弹窗（无需等待）
                        dispatcher.BeginInvoke(new Action(() =>
                        {
                            if (global.isStoping)
                            {
                                global.ForcedStop = true;
                                if (global.IsPause)
                                {
                                    MoErr = 0;
                                    global.Machine.MachineResume(ref MoErr);
                                    Common.Common.LightingControlAndBuzzer(false, true, false, 1, ref MoErr);
                                }
                            }
                            else
                            {
                                global.ForcedStop = false;
                            }
                            global.isStoping = true;
                            int err = 0;
                            global.Machine.Stop(ref err);
                            Common.Common.LightingControlAndBuzzer(true, false, false, 1, ref MoErr);
                            Common.Common.WriteMessage(true, thisFile, "Btn_Stop_Click", (int)SystemErr.Err_None, Lang.T("-->操作:-->停止运行"));

                            Btn_Start.IsEnabled = false;

                            Seprays.Core.Control.MessageWindow.ShowDialog(
                                Lang.T("收到MES请求停止机台"),
                                MessageButton.Yes, MessageLevel.Warn);
                            Common.Common.WriteMessage(true, thisFile, "HandleMesCommand", (int)SystemErr.Err_None, Lang.T("收到MES请求停止机台"));
                        }));
                        break;
                    default:
                        break;
                }

                return "";
            }
            catch (Exception ex)
            {
                MesLogger.Info($"处理MES远程请求异常: {ex.Message}");
                return $"处理MES远程请求异常: {ex.Message}";
            }
        }

        //事件处理（UI 日志更新）
        private void OnRemoteMessage(object sender, GeneralRemoteServerControlModel e)
        {
            //Dispatcher.Invoke(() =>
            //{
            //    MesLogger.Info($"[{e.Command}] {e.InputRequest}\n");
            //});
        }

        /// <summary>
        /// 从文件加载 LRParam 数据。若传入的是纯文件名，会根据文件名中的 "-L" 或 "-R" 自动定位到对应的左/右项目目录。
        /// </summary>
        /// <param name="filePathOrName">文件完整路径或文件名（如 "Product-L.pro"、"Product-R.pro"）。</param>
        /// <returns>反序列化得到的 LRParam 实例；若路径无效、文件不存在或反序列化失败，返回 null。</returns>
        public static LRParam LoadLRParamFromFile(string filePathOrName)
        {
            if (string.IsNullOrWhiteSpace(filePathOrName))
            {
                MesLogger.Info("[LoadLRParamFromFile] 传入的文件名为空，直接返回 null。");
                return null;
            }

            string fullPath = filePathOrName;

            MesLogger.Info($"[LoadLRParamFromFile] 开始加载档案，原始参数: [{filePathOrName}]");

            // 如果不是绝对路径，则根据文件名特征拼上默认目录
            if (!System.IO.Path.IsPathRooted(filePathOrName))
            {
                string baseDirectory = null;
                string fileNameWithoutExt = System.IO.Path.GetFileNameWithoutExtension(filePathOrName);

                // 检查文件名后缀（忽略大小写）
                if (fileNameWithoutExt.EndsWith("-L", StringComparison.OrdinalIgnoreCase))
                {
                    baseDirectory = global.systemParameter.LeftProjPath;
                    MesLogger.Info($"[LoadLRParamFromFile] 识别为左平台档案，基础目录: {baseDirectory}");
                }
                else if (fileNameWithoutExt.EndsWith("-R", StringComparison.OrdinalIgnoreCase))
                {
                    baseDirectory = global.systemParameter.RightProjPath;
                    MesLogger.Info($"[LoadLRParamFromFile] 识别为右平台档案，基础目录: {baseDirectory}");
                }
                else
                {
                    MesLogger.Info("[LoadLRParamFromFile] 文件名不包含 -L/-R 标识，无法确定目录，返回 null");
                    return null;
                }

                fullPath = System.IO.Path.Combine(baseDirectory, filePathOrName);
            }

            MesLogger.Info($"[LoadLRParamFromFile] 最终文件路径: {fullPath}");

            if (!File.Exists(fullPath))
            {
                MesLogger.Info($"[LoadLRParamFromFile] 文件不存在: {fullPath}，返回 null");
                return null;
            }

            try
            {
                BinaryFormatterClass.filename = fullPath;
                LRParam result = BinaryFormatterClass.Deserialize() as LRParam;
                if (result != null)
                {
                    MesLogger.Info($"[LoadLRParamFromFile] 反序列化成功，返回 LRParam 实例");
                }
                else
                {
                    MesLogger.Info("[LoadLRParamFromFile] 反序列化结果为空或类型不匹配，返回 null");
                }
                return result;
            }
            catch (Exception e)
            {
                MesLogger.Error($"[LoadLRParamFromFile] 反序列化异常: {e.Message}");
                return null;
            }
        }

        /// <summary>
        /// 将 DataTable 转换为指定格式，同时提取第一行的刀具模式、提刀、速度
        /// </summary>
        /// <param name="dt">源数据表</param>
        /// <param name="fieldLabels">列名到中文标签的映射（为 null 时使用默认映射）</param>
        /// <returns>
        /// Item1: 刀具模式（格式如“0(铣刀)”，无数据返回“NULL”）
        /// Item2: 提刀值（无数据返回“NULL”）
        /// Item3: 速度值（无数据返回“NULL”）
        /// Item4: 所有行的详细格式字符串（无数据返回空字符串）
        /// </returns>
        public static (string CutterMode, string Griffe, string Speed, string DetailedData)
            DataTableToDetailedWithFirstRow(DataTable dt, Dictionary<string, string> fieldLabels = null)
        {
            // 处理空表或无数据情况
            if (dt == null || dt.Rows.Count == 0)
            {
                MesLogger.Info($"[DataTableToDetailedWithFirstRow] DataTable 为 null 或无数据行 (RowCount={dt?.Rows.Count ?? 0})，返回全 NULL/空");
                return ("NULL", "NULL", "NULL", string.Empty);
            }

            MesLogger.Info($"[DataTableToDetailedWithFirstRow] 开始处理 DataTable，共 {dt.Rows.Count} 行，{dt.Columns.Count} 列。");

            DataRow firstRow = dt.Rows[0];

            // ---- 刀具模式（CUTTER列，int类型） ----
            string cutterMode = "NULL";
            if (dt.Columns.Contains("CUTTER"))
            {
                object cutterObj = firstRow["CUTTER"];
                if (cutterObj != DBNull.Value && cutterObj != null)
                {
                    try
                    {
                        int cutterValue = Convert.ToInt32(cutterObj);
                        cutterMode = cutterValue == 0 ? "0(铣刀)" :
                                     cutterValue == 1 ? "1(锯片)" :
                                     $"{cutterValue}(未知)";
                        MesLogger.Info($"[DataTableToDetailedWithFirstRow] 刀具模式原始值: {cutterValue}，转换后: {cutterMode}");
                    }
                    catch (Exception ex)
                    {
                        MesLogger.Error($"[DataTableToDetailedWithFirstRow] 刀具模式转换失败，值: {cutterObj}，异常: {ex.Message}");
                        cutterMode = "NULL";
                    }
                }
                else
                {
                    MesLogger.Info("[DataTableToDetailedWithFirstRow] 刀具模式值为 DBNull 或 null");
                }
            }
            else
            {
                MesLogger.Info("[DataTableToDetailedWithFirstRow] DataTable 中不存在 CUTTER 列");
            }

            // ---- 提刀（GRIFFE列，string类型） ----
            string griffe = "NULL";
            if (dt.Columns.Contains("GRIFFE"))
            {
                object griffeObj = firstRow["GRIFFE"];
                if (griffeObj != DBNull.Value && griffeObj != null)
                {
                    griffe = griffeObj.ToString();
                    MesLogger.Info($"[DataTableToDetailedWithFirstRow] 提刀值: {griffe}");
                }
                else
                {
                    MesLogger.Info("[DataTableToDetailedWithFirstRow] 提刀值为 DBNull 或 null");
                }
            }
            else
            {
                MesLogger.Info("[DataTableToDetailedWithFirstRow] DataTable 中不存在 GRIFFE 列");
            }

            // ---- 速度（SPEED列，string类型） ----
            string speed = "NULL";
            if (dt.Columns.Contains("SPEED"))
            {
                object speedObj = firstRow["SPEED"];
                if (speedObj != DBNull.Value && speedObj != null)
                {
                    speed = speedObj.ToString();
                    MesLogger.Info($"[DataTableToDetailedWithFirstRow] 速度值: {speed}");
                }
                else
                {
                    MesLogger.Info("[DataTableToDetailedWithFirstRow] 速度值为 DBNull 或 null");
                }
            }
            else
            {
                MesLogger.Info("[DataTableToDetailedWithFirstRow] DataTable 中不存在 SPEED 列");
            }

            // ---- 详细格式字符串 ----
            string detailed = DataTableToDetailedString(dt, fieldLabels ?? DefaultCutFieldLabels);
            MesLogger.Info($"[DataTableToDetailedWithFirstRow] 详细字符串生成完成，长度: {detailed.Length} 字符");

            return (cutterMode, griffe, speed, detailed);
        }

        /// <summary>
        /// 将 DataTable 转换为自定义详细格式的字符串
        /// </summary>
        /// <param name="dt">源数据表</param>
        /// <param name="fieldLabels">列名到中文标签的映射，为 null 则直接使用列名</param>
        /// <param name="fieldDelimiter">字段分隔符（默认 ", "）</param>
        /// <param name="rowDelimiter">行分隔符（默认换行）</param>
        /// <returns>格式化后的完整字符串</returns>
        public static string DataTableToDetailedString(DataTable dt,
            Dictionary<string, string> fieldLabels = null,
            string fieldDelimiter = ", ",
            string rowDelimiter = "\r\n")
        {
            if (dt == null)
            {
                MesLogger.Info("[DataTableToDetailedString] DataTable 为 null，返回空字符串");
                return string.Empty;
            }

            MesLogger.Info($"[DataTableToDetailedString] 开始转换 DataTable，共 {dt.Rows.Count} 行，{dt.Columns.Count} 列");

            // 没有提供映射时，列名即标签
            if (fieldLabels == null)
            {
                fieldLabels = dt.Columns.Cast<DataColumn>().ToDictionary(c => c.ColumnName, c => c.ColumnName);
                MesLogger.Info("[DataTableToDetailedString] 未提供字段标签映射，将直接使用列名");
            }

            StringBuilder sb = new StringBuilder();

            foreach (DataRow row in dt.Rows)
            {
                var parts = new List<string>();
                foreach (DataColumn col in dt.Columns)
                {
                    string label = fieldLabels.ContainsKey(col.ColumnName) ? fieldLabels[col.ColumnName] : col.ColumnName;
                    string value = row[col]?.ToString() ?? "null";
                    parts.Add($"{label}[{value}]");
                }
                sb.Append(string.Join(fieldDelimiter, parts));
                sb.Append(rowDelimiter);
            }

            string result = sb.ToString().TrimEnd(rowDelimiter.ToCharArray());
            MesLogger.Info($"[DataTableToDetailedString] 转换完成，共生成 {dt.Rows.Count} 行记录");
            return result;
        }

        // 中文标签映射（对应 DataTable 的列名）
        public static readonly Dictionary<string, string> DefaultCutFieldLabels = new Dictionary<string, string>
        {
            {"ID",         "刀路编号"},
            {"GATEGORY",   "刀路类别"},
            {"PATTERN",    "模式"},
            {"STARTX",     "起始点X"},
            {"STARTY",     "起始点Y"},
            {"SECONDX",    "第二点X"},
            {"SECONDY",    "第二点Y"},
            {"ENDX",       "终止点X"},
            {"ENDY",       "终止点Y"},
            {"SPEED",      "切割速度"},
            {"GRIFFE",     "提刀高度"},
            {"TYPE",       "切割笔画类型"},
            {"ANGLE",      "切割角度"},
            {"CUTTER",     "刀具类型"},
            {"VisionID",   "检测ID"},
            {"CutTurn",    "是否跳过切割"},
            {"VisionTurn", "是否跳过检测"}
        };



        /// <summary>
        /// 扫描指定目录中的 .pro 文件，根据文件名是否包含 _L 或 _R 后缀筛选，返回特定板面的 recipe 数组
        /// </summary>
        /// <param name="dirPath">目录路径</param>
        /// <param name="expectedSuffix">期望后缀 "_L" 或 "_R"</param>
        /// <returns>JArray，每个元素为 recipe 信息对象</returns>
        private string ScanRecipesFromDirectory(string dirPath, string expectedSuffix, string boardLabel = "TOP")
        {
            MesLogger.Info($"正准备从[{dirPath}]获取[{expectedSuffix}][{boardLabel}]档案列表");

            if (string.IsNullOrEmpty(dirPath) || !Directory.Exists(dirPath))
            {
                MesLogger.Info($"未检测到文件，档案列表获取失败!");
                return "";
            }

            try
            {
                string[] proFiles = Directory.GetFiles(dirPath, "*.pro", SearchOption.AllDirectories);
                MesLogger.Info($"[全部档案文件]");
                foreach (string proFile in proFiles)
                {
                    MesLogger.Info(proFile);
                }

                foreach (string filePath in proFiles)
                {
                    string fileName = System.IO.Path.GetFileName(filePath);

                    //// 使用 expectedSuffix 比较
                    //if (!fileName.ToUpper().EndsWith(expectedSuffix.ToUpper()))
                    //    continue;
                    // 使用 expectedSuffix 比较
                    if (!System.IO.Path.GetFileNameWithoutExtension(fileName).ToUpper().EndsWith(expectedSuffix.ToUpper()))
                        continue;

                    string recipeName = fileName;
                    // 去除后缀：fileName.Substring(0, fileName.Length - expectedSuffix.Length)

                    FileInfo fi = new FileInfo(filePath);


                    MesLogger.Info($"将档案名[{recipeName}], 路径[{filePath}]的文件添加到获取列表");

                    //recipes.Add(recipeObj);
                }
            }
            catch (Exception ex)
            {
                MesLogger.Error($"扫描目录 {dirPath} 失败: {ex.Message}");
            }
            return "";
        }

        /// <summary>
        /// 根据 MES 下发的 programName 与平台，定位 .pro 完整路径
        /// 完整路径：D:\xxx\PG-001-L.pro（要求后缀与平台一致）
        /// 带后缀文件名：PG-001-L / PG-001-L.pro（要求后缀与平台一致，自动拼对应平台目录）
        /// 纯文件名：PG-001（自动补 -L/-R 后缀，拼对应平台目录）
        /// </summary>
        /// <param name="programName">MES 下发的程序名/配方名</param>
        /// <param name="isLeft">true=左平台，false=右平台</param>
        /// <returns>找到的文件完整路径；找不到或后缀与平台不符时返回 null</returns>
        private string ResolveRecipeFilePath(string programName, bool isLeft)
        {
            if (string.IsNullOrWhiteSpace(programName)) return null;

            string side = isLeft ? "L" : "R";
            string projPath = isLeft ? global.systemParameter.LeftProjPath
                                     : global.systemParameter.RightProjPath;

            // 文件名为完整路径：必须存在且后缀匹配
            if (System.IO.Path.IsPathRooted(programName))
            {
                if (!File.Exists(programName)) return null;
                string name = System.IO.Path.GetFileNameWithoutExtension(programName);
                if (name.EndsWith("-" + side, StringComparison.OrdinalIgnoreCase))
                    return programName;
                return null;   // 后缀与平台不符
            }

            // 只有文件名：去掉 .pro 后缀
            string baseName = programName.EndsWith(".pro", StringComparison.OrdinalIgnoreCase)
                ? programName.Substring(0, programName.Length - 4)
                : programName;

            // 校验并补全 -L/-R 后缀
            bool hasSuffix = baseName.EndsWith("-L", StringComparison.OrdinalIgnoreCase)
                          || baseName.EndsWith("-R", StringComparison.OrdinalIgnoreCase);

            if (hasSuffix)
            {
                string suffix = baseName.Substring(baseName.Length - 1);
                if (!string.Equals(suffix, side, StringComparison.OrdinalIgnoreCase))
                    return null;   // 后缀与平台不符
            }
            else
            {
                baseName += "-" + side;   // 自动补后缀
            }

            // 拼接路径并检查
            if (string.IsNullOrWhiteSpace(projPath)) return null;
            string candidate = System.IO.Path.Combine(projPath, baseName + ".pro");
            return File.Exists(candidate) ? candidate : null;
        }

        /// <summary>
        /// 根据指定的 .pro 文件全路径切换 Recipe（支持左/右平台自动识别）
        /// </summary>
        /// <param name="filePath">.pro 文件的全路径</param>
        /// <returns>切换是否成功</returns>
        private bool SwitchRecipe(string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                Common.Common.WriteMessage(false, thisFile, "SwitchRecipe", (int)SystemErr.Err_System_LoadProject_Failed, DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + " " + Lang.T("文件不存在"));
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案文件不存在！"), MessageButton.Yes, MessageLevel.Error);
                return false;
            }

            try
            {
                // 解析路径和文件名
                string directory = System.IO.Path.GetDirectoryName(filePath) + "\\";
                string fileNameWithExt = System.IO.Path.GetFileName(filePath);
                string fileNameWithoutExt = System.IO.Path.GetFileNameWithoutExtension(filePath);

                // 根据文件名后缀判断左右平台（-L 或 -R）
                bool isLeft;
                if (fileNameWithoutExt.EndsWith("-L", StringComparison.OrdinalIgnoreCase))
                    isLeft = true;
                else if (fileNameWithoutExt.EndsWith("-R", StringComparison.OrdinalIgnoreCase))
                    isLeft = false;
                else
                {
                    // 没有明确后缀时，默认按当前激活平台或左侧处理（可根据需要调整）
                    Common.Common.WriteMessage(false, thisFile, "SwitchRecipe", (int)SystemErr.Err_System_LoadProject_Failed, Lang.T("文件名需包含 -L 或 -R 后缀"));
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Recipe 文件名必须包含 -L 或 -R 后缀！"), MessageButton.Yes, MessageLevel.Warn);
                    return false;
                }

                // 更新全局路径和名称
                string projPath = directory;
                string projName = fileNameWithExt;

                if (isLeft)
                {
                    // 备份旧值（用于回滚）
                    string oldLeftPath = global.systemParameter.LeftProjPath;
                    string oldLeftName = global.systemParameter.LeftProjName;
                    LRParam oldLeftParam = global.leftParameter;

                    global.systemParameter.LeftProjPath = projPath;
                    global.systemParameter.LeftProjName = projName;

                    // 反序列化文件
                    BinaryFormatterClass.filename = filePath;
                    global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;

                    if (global.leftParameter == null)
                    {
                        // 回滚并报错
                        global.systemParameter.LeftProjPath = oldLeftPath;
                        global.systemParameter.LeftProjName = oldLeftName;
                        global.leftParameter = oldLeftParam;
                        Common.Common.WriteMessage(false, thisFile, "SwitchRecipe", (int)SystemErr.Err_System_LoadProject_Failed, Lang.T("反序列化失败"));
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案文件加载失败！"), MessageButton.Yes, MessageLevel.Error);
                        return false;
                    }

                    // UI 更新
                    Dispatcher.Invoke(() =>
                    {
                        this.LeftDataGrid.ItemsSource = global.leftParameter.dt.DefaultView;
                        this.LeftDataGrid.UpdateLayout();
                        Tb_Property4.Text = projName;
                        Lb_MW_LeftProductName.Content = projName;
                        Cb_LeftFoolProofParaPosition.IsChecked = global.leftParameter.FoolProofParaPosition;
                        SetLeftCutAmount();
                        SetLeftCutAmountUI();
                        SetLeftInfoUI();

                        // 如果需要重置刀数等（可选）
                        // global.leftParameter.CumulativeProduction = 0;
                        // Lb_MW_LeftCumulativeProduction.Content = "0";
                    });
                }
                else // 右侧平台
                {
                    string oldRightPath = global.systemParameter.RightProjPath;
                    string oldRightName = global.systemParameter.RightProjName;
                    LRParam oldRightParam = global.rightParameter;

                    global.systemParameter.RightProjPath = projPath;
                    global.systemParameter.RightProjName = projName;

                    BinaryFormatterClass.filename = filePath;
                    global.rightParameter = BinaryFormatterClass.Deserialize() as LRParam;

                    if (global.rightParameter == null)
                    {
                        global.systemParameter.RightProjPath = oldRightPath;
                        global.systemParameter.RightProjName = oldRightName;
                        global.rightParameter = oldRightParam;
                        Common.Common.WriteMessage(false, thisFile, "SwitchRecipe", (int)SystemErr.Err_System_LoadProject_Failed, Lang.T("反序列化失败"));
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("档案文件加载失败！"), MessageButton.Yes, MessageLevel.Error);
                        return false;
                    }

                    Dispatcher.Invoke(() =>
                    {
                        this.RightDataGrid.ItemsSource = global.rightParameter.dt.DefaultView;
                        this.RightDataGrid.UpdateLayout();
                        Tb_Property8.Text = projName;
                        Lb_MW_RightProductName.Content = projName;
                        Cb_RightFoolProofParaPosition.IsChecked = global.rightParameter.FoolProofParaPosition;
                        SetRightCutAmount();
                        SetRightCutAmountUI();
                        SetRightInfoUI();
                    });
                }

                // 保存系统数据
                Common.Common.SaveProductData(isLeft);
                Common.Common.SaveSystemData();

                // 触发 MES 相关通知或更新工单显示
                // MesHelper.LoadProdect();

                Common.Common.WriteMessage(true, thisFile, "SwitchRecipe", 0, Lang.F("Recipe 切换成功：{0}", projName));
                return true;
            }
            catch (Exception ex)
            {
                Common.Common.WriteMessage(false, thisFile, "SwitchRecipe", (int)SystemErr.Err_System_LoadProject_Failed, ex.Message);
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.F("Recipe 切换异常：{0}", ex.Message), MessageButton.Yes, MessageLevel.Error);
                return false;
            }
        }


        /// <summary>
        /// 异步读取请求体
        /// </summary>
        private async Task<string> GetRequestBodyAsyncOld(HttpListenerRequest request)
        {
            if (!request.HasEntityBody)
                return string.Empty;

            var encoding = request.ContentEncoding ?? Encoding.UTF8;
            long contentLength = request.ContentLength64;
            if (contentLength <= 0)
                return string.Empty;

            byte[] buffer = new byte[contentLength];
            int totalRead = 0;
            while (totalRead < contentLength)
            {
                // 使用 ReadAsync 异步读取，但内部会立即返回可用数据
                int read = await request.InputStream.ReadAsync(buffer, totalRead, (int)(contentLength - totalRead)).ConfigureAwait(false);
                if (read == 0) break;
                totalRead += read;
            }
            return encoding.GetString(buffer, 0, totalRead);
        }

        private async Task<string> GetRequestBodyAsync(HttpListenerRequest request)
        {
            if (!request.HasEntityBody)
                return string.Empty;

            try
            {
                using (var ms = new MemoryStream())
                {
                    var buffer = new byte[4096];
                    int bytesRead;
                    var cts = new CancellationTokenSource();
                    cts.CancelAfter(5000); // 5秒超时

                    while (true)
                    {
                        // 异步读取 + 超时保护
                        var readTask = request.InputStream.ReadAsync(buffer, 0, buffer.Length, cts.Token);
                        if (await Task.WhenAny(readTask, Task.Delay(3000)) != readTask)
                        {
                            MesLogger.Error("读取请求体超时（5秒）");
                            return string.Empty;
                        }

                        bytesRead = readTask.Result;
                        if (bytesRead == 0) break;

                        ms.Write(buffer, 0, bytesRead);
                    }

                    byte[] data = ms.ToArray();
                    string body = Encoding.UTF8.GetString(data).Trim();
                    MesLogger.Info($"【完整请求体】: {body}");
                    return body;
                }
            }
            catch (Exception ex)
            {
                MesLogger.Error($"读取请求体异常: {ex.Message}");
                return string.Empty;
            }
        }

        #endregion


        #endregion
    }
}



