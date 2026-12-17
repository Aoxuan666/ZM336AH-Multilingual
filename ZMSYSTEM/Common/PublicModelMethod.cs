using Seprays.Model.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;
using System.Diagnostics;
using System.Threading;
using System.Data;
using ZMSYSTEM.UI;
using libzkfpcsharp;
using System.Net.NetworkInformation;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows;
using Seprays.Core;
using System.Runtime.InteropServices;
using Seprays.Store;
using Seprays.Core.Tools;
using Seprays.Model;

namespace ZMSYSTEM.Common
{
    class PublicModelMethod
    {
        private static string ThisFile = "PublicModelMethod";
        //private static PerformanceCounter committedMemoryCounter;
        private static int cbCapTmp = 2048;
        static byte[] CapTmp = new byte[2048];
        public static bool[] LightStatus = new bool[13] { false, false, false, false, false, false, false, false, false, false, false, false, false };
        public static int err = 0;
        public static float CumulativeProductionLast = 0;
        private static int cnt = 0;
        private static Ping p1 = new Ping();
        private static PingReply reply = null;
        private static string dateTime = null;
        private static string info = null;
        private static TimeSpan spWorkMin = new TimeSpan();
        //private static MachineState _Macstate;

        public static void RamStatusThreadFun()//系统资源监测
        {

            CumulativeProductionLast = global.systemParameter.CumulativeProduction;
            MainWindow.SDSRun = true;
            while (MainWindow.SDSRun)
            {
                cnt++;
                App.Current?.Dispatcher?.Invoke((Action)delegate ()
                {
                    MainWindow.mainWindow.Label_DateTime.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

                });

                try
                {
                    if (global.Management.ConType != Seprays.Model.Enum.MotionConType.PCI)
                    {
                        //监控控制卡连接情况
                        reply = p1.Send("192.168.0.11", 2000); //发送主机名或Ip地址
                        if (reply.Status != IPStatus.Success || global.motion.Handle == (IntPtr)0)
                        {
                            MainWindow.mainWindow.ZAux_Connection = false;

                            Common.WriteMessage(false, ThisFile, "SafetyDoorStatusThreadFun", (int)SystemErr.Err_SYSTEM_MOTION_FAIL, Lang.T("系统:") + Lang.T("运动控制器通讯失败"));
                        }
                        reply = null;
                        //p1.Dispose();
                    }
                }
                catch { }
                //添加权限管控逻辑
                if(global.systemParameter.EnablePermission && global.Machine.currMachineState == MachineState.STANDBY && MainWindow.LOGIN)
                {
                    double time = (DateTime.Now - global.Machine.m_sTime).TotalMinutes;
                    if (global.systemParameter.PermissionTimeOut == 0)
                    {
                        global.systemParameter.PermissionTimeOut = 1;
                    }
                    if (time > global.systemParameter.PermissionTimeOut)
                    {
                        //退出权限登录
                        MainWindow.LOGIN = false;
                        dateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                        info = global.curUserAccount.UserName + Lang.T("登出：") + global.curUserAccount.Grade;
                        if (global.IndexLanguage == 1)
                            info = global.curUserAccount.UserName + Lang.T("登出：") + SetLoginWindow.ChangeGrade2English(global.curUserAccount.Grade);
                        else
                            info = global.curUserAccount.UserName + Lang.T("登出：") + global.curUserAccount.Grade;

                        global.store.LoginRecord(dateTime, info);
                        MainWindow.mainWindow.MainControlEnable();
                    }
                }

                //这里待完善
                if (global.systemParameter.CumulativeProduction > CumulativeProductionLast)
                {
                    Application.Current.Dispatcher.Invoke(new Action(() =>
                    {
                        spWorkMin = TimeSpan.FromMinutes(global.systemParameter.WorkHours);
                        MainWindow.mainWindow.Lb_MW_LeftPieceTime.Content = global.leftParameter.PieceTime.ToString();
                        MainWindow.mainWindow.Lb_MW_LeftCumulativeProduction.Content = global.leftParameter.CumulativeProduction.ToString();
                        MainWindow.mainWindow.Lb_MW_CumulativeProduction.Content = global.systemParameter.CumulativeProduction.ToString();
                        MainWindow.mainWindow.Lb_MW_LeftAverageWorkHours.Content = global.leftParameter.AverageWorkHours.ToString();
                        MainWindow.mainWindow.Lb_MW_WorkHours.Content = spWorkMin.TotalHours.ToString("f0") + ":" + spWorkMin.Minutes.ToString("f0");
                        MainWindow.mainWindow.Lb_MW_LeftBatchYield.Content = global.leftParameter.BatchYield.ToString();

                        MainWindow.mainWindow.Lb_MW_RightPieceTime.Content = global.rightParameter.PieceTime.ToString();
                        MainWindow.mainWindow.Lb_MW_RightCumulativeProduction.Content = global.rightParameter.CumulativeProduction.ToString();
                        MainWindow.mainWindow.Lb_MW_CumulativeProduction.Content = global.systemParameter.CumulativeProduction.ToString();
                        MainWindow.mainWindow.Lb_MW_RightAverageWorkHours.Content = global.rightParameter.AverageWorkHours.ToString();
                        MainWindow.mainWindow.Lb_MW_WorkHours.Content = spWorkMin.TotalHours.ToString("f0") + ":" + spWorkMin.Minutes.ToString("f0");
                        MainWindow.mainWindow.Lb_MW_RightBatchYield.Content = global.rightParameter.BatchYield.ToString();
                        //Common.SaveSystemData();
                    }));
                   // 磁盘序列化放在当前后台线程执行，切勿阻塞 WPF UI 线程
                  Common.SaveSystemData();
                }
                CumulativeProductionLast = global.systemParameter.CumulativeProduction;
                //if (cnt > 10 && global.IsStart)
                //{
                //    FlushMemory();
                //    cnt = 0;
                //}
                MainWindow.mainWindow.CheckSoftwareActivation();
                Thread.Sleep(500);
            }
        }


        public static void DoCapture()//指纹锁加载，初始化
        {
            while (!MainWindow.mainWindow.bIsTimeToDie)
            {
                try
                {
                    if (global.systemParameter.StartUsingFingerMode && !MainWindow.LOGIN)
                    {
                        cbCapTmp = 2048;
                        int ret = zkfp2.AcquireFingerprint(MainWindow.mDevHandle, MainWindow.FPBuffer, CapTmp, ref cbCapTmp);
                        if (ret == zkfp.ZKFP_ERR_OK)
                        {
                            string sqlstr = "SELECT * FROM Login, Rights WHERE  Login.UserName = Rights.UserName";
                            //DataSet ds = await DataFactory.Database().GetDataSetBySqlAsync(sqlstr);
                            DataSet ds = DBManageHelper.SelectLogin(sqlstr);
                            if (ds.Tables.Count > 0)
                            {
                                DataTable dt = ds.Tables[0];
                                for (int i = 0; i < dt.Rows.Count; i++)
                                {
                                    string strRegTmp = dt.Rows[i]["RegTmp"].ToString();
                                    if (string.IsNullOrEmpty(strRegTmp))
                                        continue;
                                    byte[] RegTmp = Convert.FromBase64String(strRegTmp);
                                    ret = zkfp2.DBMatch(MainWindow.mDBHandle, CapTmp, RegTmp);
                                    if (ret > 0)
                                    {
                                        global.curUserAccount = new UserAccount();
                                        global.curUserAccount.UserName = dt.Rows[i]["UserName"].ToString();
                                        global.curUserAccount.PassWord = dt.Rows[i]["Password"].ToString();
                                        global.curUserAccount.Byname = dt.Rows[i]["Byname"].ToString();
                                        global.curUserAccount.Grade = dt.Rows[i]["Grade"].ToString();
                                        global.curUserAccount.Rights = Convert.ToInt32(dt.Rows[i]["Rights"].ToString());
                                        global.curUserAccount.Right0 = Convert.ToBoolean(dt.Rows[i]["Right0"].ToString());
                                        global.curUserAccount.Right1 = Convert.ToBoolean(dt.Rows[i]["Right1"].ToString());
                                        global.curUserAccount.Right2 = Convert.ToBoolean(dt.Rows[i]["Right2"].ToString());
                                        global.curUserAccount.Right3 = Convert.ToBoolean(dt.Rows[i]["Right3"].ToString());
                                        global.curUserAccount.Right4 = Convert.ToBoolean(dt.Rows[i]["Right4"].ToString());
                                        global.curUserAccount.Right5 = Convert.ToBoolean(dt.Rows[i]["Right5"].ToString());
                                        global.curUserAccount.Right6 = Convert.ToBoolean(dt.Rows[i]["Right6"].ToString());
                                        global.curUserAccount.Right7 = Convert.ToBoolean(dt.Rows[i]["Right7"].ToString());
                                        global.curUserAccount.Right8 = Convert.ToBoolean(dt.Rows[i]["Right8"].ToString());
                                        global.curUserAccount.Right9 = Convert.ToBoolean(dt.Rows[i]["Right9"].ToString());
                                        global.curUserAccount.Right10 = Convert.ToBoolean(dt.Rows[i]["Right10"].ToString());
                                        global.curUserAccount.Right11 = Convert.ToBoolean(dt.Rows[i]["Right11"].ToString());
                                        global.curUserAccount.Right12 = Convert.ToBoolean(dt.Rows[i]["Right12"].ToString());
                                        global.curUserAccount.Right13 = Convert.ToBoolean(dt.Rows[i]["Right13"].ToString());
                                        global.curUserAccount.Right14 = Convert.ToBoolean(dt.Rows[i]["Right14"].ToString());
                                        global.curUserAccount.Right15 = Convert.ToBoolean(dt.Rows[i]["Right15"].ToString());
                                        global.curUserAccount.Right16 = Convert.ToBoolean(dt.Rows[i]["Right16"].ToString());
                                        global.curUserAccount.Right17 = Convert.ToBoolean(dt.Rows[i]["Right17"].ToString());
                                        global.curUserAccount.Right18 = Convert.ToBoolean(dt.Rows[i]["Right18"].ToString());
                                        global.curUserAccount.Right19 = Convert.ToBoolean(dt.Rows[i]["Right19"].ToString());
                                        global.curUserAccount.Right20 = Convert.ToBoolean(dt.Rows[i]["Right20"].ToString());
                                        global.curUserAccount.Right21 = Convert.ToBoolean(dt.Rows[0]["Right21"].ToString());
                                        global.curUserAccount.Right22 = Convert.ToBoolean(dt.Rows[0]["Right22"].ToString());
                                        global.curUserAccount.Right23 = Convert.ToBoolean(dt.Rows[0]["Right23"].ToString());
                                        global.curUserAccount.Right24 = Convert.ToBoolean(dt.Rows[0]["Right24"].ToString());
                                        global.curUserAccount.Right25 = Convert.ToBoolean(dt.Rows[0]["Right25"].ToString());
                                        try
                                        {
                                            global.curUserAccount.FPBuffer1 = dt.Rows[i]["FPBuffer1"].ToString();
                                            global.curUserAccount.FPBuffer2 = dt.Rows[i]["FPBuffer2"].ToString();
                                            global.curUserAccount.FPBuffer3 = dt.Rows[i]["FPBuffer3"].ToString();
                                            global.curUserAccount.FPWidth = Convert.ToInt32(dt.Rows[i]["FPWidth"].ToString());
                                            global.curUserAccount.FPHeight = Convert.ToInt32(dt.Rows[i]["FPHeight"].ToString());
                                            global.curUserAccount.RegTmp = dt.Rows[i]["RegTmp"].ToString();
                                        }
                                        catch
                                        { }
                                        App.Current.Dispatcher.Invoke((Action)delegate ()
                                        {
                                            if (MainWindow.loginWindow != null && MainWindow.loginWindow.IsClosed)
                                            {
                                                MainWindow.loginWindow = null;
                                            }
                                            else if (MainWindow.loginWindow != null && !MainWindow.loginWindow.IsClosed)
                                            {
                                                MainWindow.loginWindow.LoginUIStatus();
                                                MainWindow.loginWindow.Hide();
                                            }
                                        });
                                        MainWindow.LOGIN = true;
                                        MainWindow.Function1Status = 1;
                                        App.Current.Dispatcher.Invoke((Action)delegate ()
                                        {
                                            MainWindow.mainWindow.SetFunction1Style("ButtonStyle2");
                                            MainWindow.mainWindow.MainControlEnable();
                                        });
                                        string dateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                        string info = "";
                                        if (global.IndexLanguage==1)
                                         info = global.curUserAccount.UserName + Lang.T("登入：") + SetLoginWindow.ChangeGrade2English (global.curUserAccount.Grade);
                                        else
                                            info = global.curUserAccount.UserName + Lang.T("登入：") + global.curUserAccount.Grade;
                                        sqlstr = "INSERT INTO LoginRecord (DateTime, Info)VALUES ('" + dateTime + "', '" + info + "')";
                                        int ret1 = DBManageHelper.DealLogin(sqlstr);
                                        //int ret1 = DataFactory.Database().ExecuteBySql(new StringBuilder(sqlstr));
                                        Common.WriteMessage(true, ThisFile, "DoCapture", 0, Lang.T("系统:") + Lang.T("-->指纹登录成功"));
                                        Common.WriteMessage(true, ThisFile, "DoCapture", (int)SystemErr.Err_None, Lang.T("用户") + global.curUserAccount.UserName + Lang.T("登入,权限为:") + global.curUserAccount.Grade);
                                        break;
                                    }
                                }
                                if (!MainWindow.LOGIN)
                                {
                                    Common.WriteMessage(false, ThisFile, "DoCapture", (int) SystemErr.Err_SYSTEM_FINGER_FAIL, Lang.T("系统:") + Lang.T("指纹登录失败"));
                                }
                            }
                            else
                            {

                            }
                        }
                    }
                }
                catch { }
                Thread.Sleep(200);
            }
        }

        [DllImport("kernel32.dll")]
        private static extern bool SetProcessWorkingSetSize(IntPtr process, int minSize, int maxSize);

        [DllImport("psapi.dll")]
        static extern int EmptyWorkingSet(IntPtr hwProc);
        private void Window_Closed(object sender, EventArgs e)
        {
            FlushMemory();
        }
        public static void FlushMemory()
        {
            //GC.Collect();
            //GC.WaitForPendingFinalizers();
            //try
            //{
            //    //EmptyWorkingSet(Process.GetCurrentProcess().Handle);
            //    if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            //    {
            //        SetProcessWorkingSetSize(Process.GetCurrentProcess().Handle, -1, -1);
            //    }
            //}
            //catch (Exception)
            //{
            //}
            //finally
            //{
            //    //Thread.Sleep(50);
            //}

            // 仅触发温和 GC，不再强行驱逐整个进程的工作集
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Optimized, false);
        }
    }
}
