using Seprays.Model.Localization;
using Seprays.Core;
using Seprays.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;



namespace ZMSYSTEM.UI
{
    /// <summary>
    /// LoginWindow.xaml 的交互逻辑
    /// </summary>
    public partial class LoginWindow : Window
    {
        public bool IsClosed = true;
        private const string ThisFile = "LoginWindow";

        public LoginWindow()
        {
            InitializeComponent();
            Btn_LoginOut.IsEnabled = false;
            Btn_UpdatePassWord.IsEnabled = false;
            Btn_SetLogin.IsEnabled = false;
            if (MainWindow.LOGIN)
            {
                Btn_LoginIn.IsEnabled = false;
                Btn_LoginOut.IsEnabled = true;
                Btn_UpdatePassWord.IsEnabled = true;
                Btn_SetLogin.IsEnabled = true;
                Tb_UserName.IsEnabled = false;
                Pb_PassWord.IsEnabled = false;
                Tb_UserName.Text = global.curUserAccount.UserName;
                Pb_PassWord.Password = global.curUserAccount.PassWord;
            }
        }

        private void Btn_LoginIn_Click(object sender, RoutedEventArgs e)
        {
            string userName = Tb_UserName.Text;
            string password = Pb_PassWord.Password;
            string userAuthority = "";
            bool ret = true;
            //global.curUserAccount = new UserAccount();
            //global.curUserAccount.Rights = 20;
            //global.curUserAccount.Right0 = true;
            //global.curUserAccount.Right1 = true;
            //global.curUserAccount.Right2 = true;
            //global.curUserAccount.Right3 = true;
            //global.curUserAccount.Right4 = true;
            //global.curUserAccount.Right5 = true;
            //global.curUserAccount.Right6 = true;
            //global.curUserAccount.Right7 = true;
            //global.curUserAccount.Right8 = true;
            //global.curUserAccount.Right9 = true;
            //global.curUserAccount.Right10 = true;
            //global.curUserAccount.Right11 = true;
            //global.curUserAccount.Right12 = true;
            //global.curUserAccount.Right13 = true;
            //global.curUserAccount.Right14 = true;
            //global.curUserAccount.Right15 = true;
            //global.curUserAccount.Right16 = true;
            //global.curUserAccount.Right17 = true;
            //global.curUserAccount.Right18 = true;
            //global.curUserAccount.Right19 = true;
            //global.curUserAccount.Right20 = true;
            //MainWindow.LOGIN = true;
            //this.Hide();
            //return;

            if (string.IsNullOrEmpty(userName))
            {
                ret = global.store.LoginOnlyPassword(password, ref userName);
                Tb_UserName.Text = userName;
            }

            if (ret) ret = global.store.Login(userName, password, ref userAuthority);
            if (global.IndexLanguage == 1) userAuthority = SetLoginWindow.ChangeGrade2English(userAuthority);

            if (ret)
            {
                DataTable dt = global.store.SelectUser(userName);
                if (dt.Rows.Count == 1)
                {
                    bool exist = ColumnExists(dt, "Right21");
                    if (!exist)
                    {
                        AddBoolColumnsToRights();
                    }

                    dt = global.store.SelectUser(userName);
                    global.curUserAccount = new UserAccount();

                    global.curUserAccount.UserName = dt.Rows[0]["UserName"].ToString();
                    global.curUserAccount.PassWord = dt.Rows[0]["Password"].ToString();
                    global.curUserAccount.Byname = dt.Rows[0]["Byname"].ToString();
                    global.curUserAccount.Grade = dt.Rows[0]["Grade"].ToString();
                    global.curUserAccount.Rights = Convert.ToInt32(dt.Rows[0]["Rights"].ToString());
                    global.curUserAccount.Right0 = Convert.ToBoolean(dt.Rows[0]["Right0"].ToString());
                    global.curUserAccount.Right1 = Convert.ToBoolean(dt.Rows[0]["Right1"].ToString());
                    global.curUserAccount.Right2 = Convert.ToBoolean(dt.Rows[0]["Right2"].ToString());
                    global.curUserAccount.Right3 = Convert.ToBoolean(dt.Rows[0]["Right3"].ToString());
                    global.curUserAccount.Right4 = Convert.ToBoolean(dt.Rows[0]["Right4"].ToString());
                    global.curUserAccount.Right5 = Convert.ToBoolean(dt.Rows[0]["Right5"].ToString());
                    global.curUserAccount.Right6 = Convert.ToBoolean(dt.Rows[0]["Right6"].ToString());
                    global.curUserAccount.Right7 = Convert.ToBoolean(dt.Rows[0]["Right7"].ToString());
                    global.curUserAccount.Right8 = Convert.ToBoolean(dt.Rows[0]["Right8"].ToString());
                    global.curUserAccount.Right9 = Convert.ToBoolean(dt.Rows[0]["Right9"].ToString());
                    global.curUserAccount.Right10 = Convert.ToBoolean(dt.Rows[0]["Right10"].ToString());
                    global.curUserAccount.Right11 = Convert.ToBoolean(dt.Rows[0]["Right11"].ToString());
                    global.curUserAccount.Right12 = Convert.ToBoolean(dt.Rows[0]["Right12"].ToString());
                    global.curUserAccount.Right13 = Convert.ToBoolean(dt.Rows[0]["Right13"].ToString());
                    global.curUserAccount.Right14 = Convert.ToBoolean(dt.Rows[0]["Right14"].ToString());
                    global.curUserAccount.Right15 = Convert.ToBoolean(dt.Rows[0]["Right15"].ToString());
                    global.curUserAccount.Right16 = Convert.ToBoolean(dt.Rows[0]["Right16"].ToString());
                    global.curUserAccount.Right17 = Convert.ToBoolean(dt.Rows[0]["Right17"].ToString());
                    global.curUserAccount.Right18 = Convert.ToBoolean(dt.Rows[0]["Right18"].ToString());
                    global.curUserAccount.Right19 = Convert.ToBoolean(dt.Rows[0]["Right19"].ToString());
                    global.curUserAccount.Right20 = Convert.ToBoolean(dt.Rows[0]["Right20"].ToString());
                    global.curUserAccount.Right21 = Convert.ToBoolean(dt.Rows[0]["Right21"].ToString());
                    global.curUserAccount.Right22 = Convert.ToBoolean(dt.Rows[0]["Right22"].ToString());
                    global.curUserAccount.Right23 = Convert.ToBoolean(dt.Rows[0]["Right23"].ToString());
                    global.curUserAccount.Right24 = Convert.ToBoolean(dt.Rows[0]["Right24"].ToString());
                    global.curUserAccount.Right25 = Convert.ToBoolean(dt.Rows[0]["Right25"].ToString());
                    try
                    {
                        global.curUserAccount.FPBuffer1 = dt.Rows[0]["FPBuffer1"].ToString();
                        global.curUserAccount.FPBuffer2 = dt.Rows[0]["FPBuffer2"].ToString();
                        global.curUserAccount.FPBuffer3 = dt.Rows[0]["FPBuffer3"].ToString();
                        global.curUserAccount.FPWidth = Convert.ToInt32(dt.Rows[0]["FPWidth"].ToString());
                        global.curUserAccount.FPHeight = Convert.ToInt32(dt.Rows[0]["FPHeight"].ToString());
                        global.curUserAccount.RegTmp = dt.Rows[0]["RegTmp"].ToString();
                    }
                    catch
                    { }
                    Btn_LoginIn.IsEnabled = false;
                    Btn_LoginOut.IsEnabled = true;
                    Btn_UpdatePassWord.IsEnabled = true;
                    Btn_SetLogin.IsEnabled = true;
                    Tb_UserName.IsEnabled = false;
                    Pb_PassWord.IsEnabled = false;
                    MainWindow.LOGIN = true;
                    MainWindow.Function1Status = 1;
                    MainWindow.mainWindow.SetFunction1Style("ButtonStyle2");
                    //if (MainWindow.RESET)
                    //{
                    //    bool[] Enable = new bool[15] { true, global.curUserAccount.Right1, global.curUserAccount.Right2, global.curUserAccount.Right3, global.curUserAccount.Right4, global.curUserAccount.Right5, global.curUserAccount.Right6, global.curUserAccount.Right7, true, true, false, false, global.curUserAccount.Right8, global.curUserAccount.Right10, global.curUserAccount.Right11 };
                    //    MainWindow.mainWindow.MainControlEnable(Enable);
                    //}
                    //else
                    //{
                    //    bool[] Enable = new bool[15] { true, false, false, false, false, false, false, true, true, false, false, false, false, false, false };
                    //    MainWindow.mainWindow.MainControlEnable(Enable);
                    //}
                    ///
                    //string dateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    //string info = global.curUserAccount.UserName + System.Windows.Application.Current.Resources["LOGIN_COLON"] as string + global.curUserAccount.Grade;

                    //ret = global.store.LoginRecord(dateTime, info);
                    ///
                  //  global.Machine.SetMachineState(global.Machine.preMachineState);
                    MainWindow.mainWindow.MainControlEnable();
                    this.Hide();
                    if (global.Machine.currMachineState == MachineState.OPERATE)
                    {
                        if (MainWindow.RESET)
                        {
                            global.Machine.SetMachineState(MachineState.STANDBY);
                        }
                        else
                        {
                            global.Machine.SetMachineState(MachineState.IDEL);
                        }
                    }
                    // 错误码待定
                    Common.Common.WriteMessage(true, ThisFile, "Btn_LoginIn_Click", (int)SystemErr.Err_None, Lang.T("用户") + userName + Lang.T("登入,权限为:") + userAuthority);

                }
                else
                {
                    MessageBox.Show(Lang.T("用户名或密码错误！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);

                    this.Dispatcher.BeginInvoke(DispatcherPriority.Background,
                    (Action)(() => { Keyboard.Focus(Pb_PassWord); }));
                }
            }
            else
            {
                MessageBox.Show(Lang.T("用户名或密码错误！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);

                this.Dispatcher.BeginInvoke(DispatcherPriority.Background,
                    (Action)(() => { Keyboard.Focus(Pb_PassWord); }));
            }
        }

        public static bool AddBoolColumnsToRights()
        {
            string dbPath =System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ZMDatabase.db");
            string connStr = "Data Source=" + dbPath + ";Password=__LOCAL_PASSWORD__;";

            string[] sqls =
            {
        "ALTER TABLE Rights ADD COLUMN Right21 BOOLEAN NOT NULL DEFAULT 1;",
        "ALTER TABLE Rights ADD COLUMN Right22 BOOLEAN NOT NULL DEFAULT 1;",
        "ALTER TABLE Rights ADD COLUMN Right23 BOOLEAN NOT NULL DEFAULT 1;",
        "ALTER TABLE Rights ADD COLUMN Right24 BOOLEAN NOT NULL DEFAULT 1;",
        "ALTER TABLE Rights ADD COLUMN Right25 BOOLEAN NOT NULL DEFAULT 1;"
    };

            using (var conn = new SQLiteConnection(connStr))
            {
                conn.SetPassword("y04101yhyf");
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (var sql in sqls)
                            using (var cmd = new SQLiteCommand(sql, conn, tx))
                                cmd.ExecuteNonQuery();
                        tx.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        System.Diagnostics.Debug.WriteLine("[ALTER ERROR] " + ex.Message);
                        throw;
                    }
                }
            }
        }

        private static bool ColumnExists(DataTable dt, string columnName)
        {
            return dt != null && dt.Columns.Contains(columnName);
        }


        private void Btn_LoginOut_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.LOGIN = false;
            MainWindow.Function1Status = 1;
            MainWindow.mainWindow.SetFunction1Style("ButtonStyle2");
            //if (MainWindow.RESET)
            //{
            //    bool[] Enable = new bool[15] { true, false, false, false, false, false, false, false, true, true, false, false, false, false, false };
            //    MainWindow.mainWindow.MainControlEnable(Enable);
            //}
            //else
            //{
            //    bool[] Enable = new bool[15] { true, false, false, false, false, false, false, false, true, false, false, false, false, false, false };
            //    MainWindow.mainWindow.MainControlEnable(Enable);
            //}
            string dateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string info = "";
            if (global.IndexLanguage == 1)
                info = global.curUserAccount.UserName + Lang.T("登出：") + SetLoginWindow.ChangeGrade2English(global.curUserAccount.Grade);
            else
                info = global.curUserAccount.UserName + Lang.T("登出：") + global.curUserAccount.Grade;


            bool ret = global.store.LoginRecord(dateTime, info);
            //  global.Machine.SetMachineState(global.Machine.preMachineState);
            MainWindow.mainWindow.MainControlEnable();
            this.Close();

            // 错误码待定
            Common.Common.WriteMessage(true, ThisFile, "Btn_LoginOut_Click", (int)SystemErr.Err_None, Lang.T("-->用户登出！"));

        }

        private void Btn_SetLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SetLoginWindow setLoginWindow = new SetLoginWindow();
                setLoginWindow.ShowDialog();
            }
            catch (Exception ex) { }
        }

        private void Pb_PassWord_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                Btn_LoginIn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); ;

            }
        }

        private void Btn_UpdatePassWord_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UpdatePasswordWindow updatePasswordWindow = new UpdatePasswordWindow();
                updatePasswordWindow.Left = this.Left;
                updatePasswordWindow.Top = this.Top;
                updatePasswordWindow.Height = this.Height;
                updatePasswordWindow.Width = this.Width;
                updatePasswordWindow.ShowDialog();
            }
            catch { }
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            MainWindow.mainWindow.Window_PreviewKeyDown(sender, e);
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            IsClosed = false;


        }

        private void Window_Closed(object sender, EventArgs e)
        {
            IsClosed = true;
            Common.PublicModelMethod.FlushMemory();
            if (global.Machine.currMachineState == MachineState.OPERATE)
            {
                if (MainWindow.RESET)
                {
                    global.Machine.SetMachineState(MachineState.STANDBY);
                }
                else
                {
                    global.Machine.SetMachineState(MachineState.IDEL);
                }
            }


        }

        public void LoginUIStatus()
        {
            Btn_LoginIn.IsEnabled = false;
            Btn_LoginOut.IsEnabled = true;
            Btn_UpdatePassWord.IsEnabled = true;
            Btn_SetLogin.IsEnabled = true;
            Tb_UserName.IsEnabled = false;
            Pb_PassWord.IsEnabled = false;
        }
    }
}
