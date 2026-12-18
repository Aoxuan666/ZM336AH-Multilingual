using Seprays.Model.Localization;
using Seprays.Core.Control;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Markup;
using ZMSYSTEM.Language;
using ZMSYSTEM.UI;
//using Seprays.Store;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;

namespace ZMSYSTEM
{
    /// <summary>
    /// App.xaml 的交互逻辑
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// 设置程序单例运行
        /// </summary>
        private static Mutex mutex;
        /// <summary>
        /// 新的语言修改事件
        /// </summary>
        public static event EventHandler LanguageChanged;       
        public App()
        {
            this.Startup += new StartupEventHandler(App_Startup);
            RegisterEvents();
        }

        void App_Startup(object sender, StartupEventArgs e)
        {

            //获取欲启动进程名
            string strProcessName = System.Diagnostics.Process.GetCurrentProcess().ProcessName;
            //检查进程是否已经启动，已经启动则显示报错信息退出程序。
            if (System.Diagnostics.Process.GetProcessesByName(strProcessName).Length > 1)
            {
                Process[] myProcess;
                myProcess = Process.GetProcesses();
                foreach(Process p in myProcess)
                {
                    if(p.ProcessName == strProcessName)
                    {
                      
                        MessageResult r = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("检测到后台软件已在运行，请确认是否继续打开软件，点击 YES 将重新打开软件 点击 NO 退出当前操作"), MessageButton.YesNo, MessageLevel.Warn);
                   
                        if (r.Type == ResultType.Yes)
                        {
                            p.Kill();
                        }
                        else if (r.Type == ResultType.No)
                        {
                            return;
                        }
                    }
                }
            }

            bool ret;
            mutex = new Mutex(true, "LYMesSystem", out ret);
            if (!ret)
            {
                MessageBox.Show(Lang.T("程序已经打开"));
                Environment.Exit(0);
            }
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            // 还原原版 WPF 默认字体回退语言（不修改线程 CultureInfo.CurrentCulture，保证数字/日期解析一致）
            FrameworkElement.LanguageProperty.OverrideMetadata(
                typeof(FrameworkElement),
                new FrameworkPropertyMetadata(
                    XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag)));

            // 多语言引擎初始化：从外部 Languages\*.json 加载语言包，绝不修改系统 CultureInfo.CurrentCulture
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string filePath = Path.Combine(baseDir, "Config", "language.ini");
            if (!File.Exists(filePath))
            {
                filePath = Path.Combine(Environment.CurrentDirectory, "Config", "language.ini");
            }
            string currentLanguage = OperateIniFile.Read("LANGUAGE", "CurrentLanguage", filePath);
            if (string.IsNullOrWhiteSpace(currentLanguage))
            {
                currentLanguage = Lang.DefaultLanguageCode;
            }

            string languagesDir = Path.Combine(baseDir, "Languages");
            Lang.Initialize(languagesDir, currentLanguage, typeof(App).Assembly);
            NativeDialogLocalizer.InstallOnCurrentThread();
            ZMSYSTEM.Localization.AdaptiveUiManager.Initialize();
            global.IndexLanguage = Lang.IsDefaultChinese ? 0 : 1;
            Lang.LanguageChanged += _ =>
            {
                global.IndexLanguage = Lang.IsDefaultChinese ? 0 : 1;
                LanguageChanged?.Invoke(null, EventArgs.Empty);
            };

            base.OnStartup(e);
        }

        private void RegisterEvents()
        {
            //UI线程未捕获异常处理事件（UI主线程）
            DispatcherUnhandledException += App_DispatcherUnhandledException;

            //非UI线程未捕获异常处理事件(例如自己创建的一个子线程)
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            //Task线程内未捕获异常处理事件
            TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
        }

        //Task线程内未捕获异常处理事件
        private static void TaskScheduler_UnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
        {
            e.SetObserved();
            if (e.Exception is Exception exception)
            {
                HandleException(exception);
            }
        }

        //非UI线程未捕获异常处理事件
        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception exception)
            {
                HandleException(exception);
            }
        }

        //UI线程未捕获异常处理事件（UI主线程）
        private static void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            HandleException(e.Exception);
            e.Handled = true;
        }
        //日志记录
        private static void HandleException(Exception ex)
        {
            //记录日志
            Common.Common.WriteMessage(false, "App", "SystemErr", -2, ex.ToString());
            MessageResult r =  Seprays.Core.Control.MessageWindow.ShowDialog( "System Err：" + ex.ToString() +"\r\n" + Lang.T("请联系管理员确认"), MessageButton.Yes, MessageLevel.Warn);
            //if (r.Type == ResultType.Yes)
            //{
            //    Current.Dispatcher.Invoke(
            //    () =>
            //    {
            //        Current.Shutdown();
            //    }
            //);
            //}
        }
    }
}
     