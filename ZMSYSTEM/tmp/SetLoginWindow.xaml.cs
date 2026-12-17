using Seprays.Core;
using Seprays.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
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
//using ZMSYSTEM.Data;



namespace ZMSYSTEM.UI
{
    /// <summary>
    /// SetLoginWindow.xaml 的交互逻辑
    /// </summary>
    public partial class SetLoginWindow : Window
    {
        public DataTable userDatas = new DataTable();
        public static List<UserAccount> userAccountsList = new List<UserAccount>();
        public static UserAccount curSelectUserAccount;
        public int PageIndex = 0;
        public static SetLoginWindow setLoginWindow;
        public static int rowIndex = -1;
        public SetLoginWindow()
        {
            InitializeComponent();
            setLoginWindow = this;
            if (global.systemParameter.StartUsingFingerMode && global.Management.Fingerprint)
            {
                Btn_FingerForm.Visibility = Visibility.Visible;
            }
            else
            {
                Btn_FingerForm.Visibility = Visibility.Hidden;
            }
            userDatas.Columns.Add("Index", typeof(string));
            userDatas.Columns.Add("UserName", typeof(string));
            userDatas.Columns.Add("RightName", typeof(string));
            if (global.curUserAccount.Rights >= 4)
                Btn_RightForm.Visibility = Visibility.Visible;
            else
                Btn_RightForm.Visibility = Visibility.Hidden;
            InitSetLoginWindow();
            curSelectUserAccount = global.curUserAccount;
        }
        public static string  ChangeGrade2English(string str)
        {

            string result = "";
            switch(str)
            {
                case "最高权限":
                    result= "Highest Privilege";
                    break;
                case "管理者":
                    result = "Admin";
                    break;
                case "工程人员":
                    result = "Engineer";
                    break;
                case "操作人员":
                    result = "Operator";
                    break;
                case "开发人员":
                    result = "Developer";
                    break;



            }
            return result;
        }


        public void InitSetLoginWindow()
        {
            userAccountsList.Clear();

            DataTable dt = global.store.SelectAuthority(global.curUserAccount.Rights);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    UserAccount userAccount = new UserAccount();
                    userAccount.UserName = dt.Rows[i]["UserName"].ToString();
                    userAccount.PassWord = dt.Rows[i]["Password"].ToString();
                    userAccount.Byname = dt.Rows[i]["Byname"].ToString();
                    if(global.IndexLanguage==1)
                        userAccount.Grade = ChangeGrade2English(dt.Rows[i]["Grade"].ToString());
                    else
                    userAccount.Grade = dt.Rows[i]["Grade"].ToString();
                    userAccount.Rights = Convert.ToInt32(dt.Rows[i]["Rights"].ToString());
                    userAccount.Right0 = Convert.ToBoolean(dt.Rows[i]["Right0"].ToString());
                    userAccount.Right1 = Convert.ToBoolean(dt.Rows[i]["Right1"].ToString());
                    userAccount.Right2 = Convert.ToBoolean(dt.Rows[i]["Right2"].ToString());
                    userAccount.Right3 = Convert.ToBoolean(dt.Rows[i]["Right3"].ToString());
                    userAccount.Right4 = Convert.ToBoolean(dt.Rows[i]["Right4"].ToString());
                    userAccount.Right5 = Convert.ToBoolean(dt.Rows[i]["Right5"].ToString());
                    userAccount.Right6 = Convert.ToBoolean(dt.Rows[i]["Right6"].ToString());
                    userAccount.Right7 = Convert.ToBoolean(dt.Rows[i]["Right7"].ToString());
                    userAccount.Right8 = Convert.ToBoolean(dt.Rows[i]["Right8"].ToString());
                    userAccount.Right9 = Convert.ToBoolean(dt.Rows[i]["Right9"].ToString());
                    userAccount.Right10 = Convert.ToBoolean(dt.Rows[i]["Right10"].ToString());
                    userAccount.Right11 = Convert.ToBoolean(dt.Rows[i]["Right11"].ToString());
                    userAccount.Right12 = Convert.ToBoolean(dt.Rows[i]["Right12"].ToString());
                    userAccount.Right13 = Convert.ToBoolean(dt.Rows[i]["Right13"].ToString());
                    userAccount.Right14 = Convert.ToBoolean(dt.Rows[i]["Right14"].ToString());
                    userAccount.Right15 = Convert.ToBoolean(dt.Rows[i]["Right15"].ToString());
                    userAccount.Right16 = Convert.ToBoolean(dt.Rows[i]["Right16"].ToString());
                    userAccount.Right17 = Convert.ToBoolean(dt.Rows[i]["Right17"].ToString());
                    userAccount.Right18 = Convert.ToBoolean(dt.Rows[i]["Right18"].ToString());
                    userAccount.Right19 = Convert.ToBoolean(dt.Rows[i]["Right19"].ToString());
                    userAccount.Right20 = Convert.ToBoolean(dt.Rows[i]["Right20"].ToString());
                    userAccount.Right21 = Convert.ToBoolean(dt.Rows[i]["Right21"].ToString());
                    userAccount.Right22 = Convert.ToBoolean(dt.Rows[i]["Right22"].ToString());
                    userAccount.Right23 = Convert.ToBoolean(dt.Rows[i]["Right23"].ToString());
                    userAccount.Right24 = Convert.ToBoolean(dt.Rows[i]["Right24"].ToString());
                    userAccount.Right25 = Convert.ToBoolean(dt.Rows[i]["Right25"].ToString());
                    try
                    {
                        userAccount.FPBuffer1 = dt.Rows[i]["FPBuffer1"].ToString();
                        userAccount.FPBuffer2 = dt.Rows[i]["FPBuffer2"].ToString();
                        userAccount.FPBuffer3 = dt.Rows[i]["FPBuffer3"].ToString();
                        userAccount.FPWidth = Convert.ToInt32(dt.Rows[i]["FPWidth"].ToString());
                        userAccount.FPHeight = Convert.ToInt32(dt.Rows[i]["FPHeight"].ToString());
                        userAccount.RegTmp = dt.Rows[i]["RegTmp"].ToString();
                    }
                    catch { }
                    userAccountsList.Add(userAccount);
                }
            }
            userDatas.Clear();
            for (int i = 0; i < userAccountsList.Count; i++)
            {
                //UserData userData = new UserData()
                //{

                //Index = i + 1,
                //UserName = userAccountsList[i].UserName,
                //RightName = userAccountsList[i].Grade
                //};
                //userDatas.Add(userData);
                userDatas.Rows.Add(i + 1, userAccountsList[i].UserName, userAccountsList[i].Grade);
            }
            UserDataGrid.ItemsSource = userDatas.DefaultView;
            UserDataGrid.UpdateLayout();
            Tb_CurUserName.Text = global.curUserAccount.UserName;
            //if(global.IndexLanguage==1)
            //    Tb_CurGrade.Text = ChangeGrade2English(global.curUserAccount.Grade);
            //Tb_CurGrade.Text =  global.curUserAccount.Grade;

        }

        private void Btn_Account_Click(object sender, RoutedEventArgs e)
        {
            PageIndex = 1;
            //this.FramePage.Navigate(new Uri("/ZMQ;component/UI/AccountPage.xaml", UriKind.Relative));
            AccountPage accountPage = new AccountPage();
            this.FramePage.Navigate(accountPage);
        }

        private void Btn_Right_Click(object sender, RoutedEventArgs e)
        {
            PageIndex = 2;
            //this.FramePage.Navigate(new Uri("/ZMQ;component/UI/RightPage.xaml", UriKind.Relative));
            RightPage rightPage = new RightPage();
            this.FramePage.Navigate(rightPage);
        }

        private void Btn_RightForm_Click(object sender, RoutedEventArgs e)
        {
            PageIndex = 3;
            //this.FramePage.Navigate(new Uri("/ZMQ;component/UI/RightFormPage.xaml", UriKind.Relative));
            RightFormPage rightFormPage = new RightFormPage();
            this.FramePage.Navigate(rightFormPage);
        }

        private void Btn_FingerForm_Click(object sender, RoutedEventArgs e)
        {
            PageIndex = 4;
            //this.FramePage.Navigate(new Uri("/ZMQ;component/UI/RightFormPage.xaml", UriKind.Relative));
            FingerPage fingerFormPage = new FingerPage();
            this.FramePage.Navigate(fingerFormPage);
        }

        private void UserDataGrid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                System.Windows.Point aP = e.GetPosition(this.UserDataGrid);
                IInputElement obj = this.UserDataGrid.InputHitTest(aP);
                DependencyObject target = obj as DependencyObject;
                if (target != null && (target is TextBlock || target is Border))
                {
                    System.Windows.Controls.DataGrid dg = sender as System.Windows.Controls.DataGrid;
                    var cell = dg.CurrentCell;//CurrentCell;
                    if (cell.Item != null)
                    {
                        int rowIndex = dg.Items.IndexOf(cell.Item);
                        int columnIndex = cell.Column.DisplayIndex;
                        curSelectUserAccount = userAccountsList[rowIndex];
                        switch (PageIndex)
                        {
                            case 0:
                            case 2:
                                //this.FramePage.Source = null;
                                //this.FramePage.Navigate(new Uri("/ZMQ;component/UI/RightPage.xaml", UriKind.Relative));
                                RightPage rightPage = new RightPage();
                                this.FramePage.Navigate(rightPage);
                                break;
                            case 1:
                                //this.FramePage.Source = null;
                                //this.FramePage.Navigate(new Uri("/ZMQ;component/UI/AccountPage.xaml", UriKind.Relative));
                                AccountPage accountPage = new AccountPage();
                                this.FramePage.Navigate(accountPage);
                                break;
                            case 3:
                                //this.FramePage.Source = null;
                                //this.FramePage.Navigate(new Uri("/ZMQ;component/UI/RightFormPage.xaml", UriKind.Relative));
                                RightFormPage rightFormPage = new RightFormPage();
                                this.FramePage.Navigate(rightFormPage);
                                break;
                        }
                    }
                }
            }
            catch { }
        }

        private void Item_GotFocus(object sender, RoutedEventArgs e)
        {
            try
            {
                var item = (DataGridRow)sender;
                rowIndex = item.GetIndex();
                curSelectUserAccount = userAccountsList[rowIndex];
                switch (PageIndex)
                {
                    case 0:
                    case 2:
                        //this.FramePage.Source = null;
                        //this.FramePage.Navigate(new Uri("/ZMQ;component/UI/RightPage.xaml", UriKind.Relative));
                        RightPage rightPage = new RightPage();
                        this.FramePage.Navigate(rightPage);
                        break;
                    case 1:
                        //this.FramePage.Source = null;
                        //this.FramePage.Navigate(new Uri("/ZMQ;component/UI/AccountPage.xaml", UriKind.Relative));
                        AccountPage accountPage = new AccountPage();
                        this.FramePage.Navigate(accountPage);
                        break;
                    case 3:
                        //this.FramePage.Source = null;
                        //this.FramePage.Navigate(new Uri("/ZMQ;component/UI/RightFormPage.xaml", UriKind.Relative));
                        RightFormPage rightFormPage = new RightFormPage();
                        this.FramePage.Navigate(rightFormPage);
                        break;
                    case 4:
                        //this.FramePage.Source = null;
                        //this.FramePage.Navigate(new Uri("/ZMQ;component/UI/RightFormPage.xaml", UriKind.Relative));
                        FingerPage fingerFormPage = new FingerPage();
                        this.FramePage.Navigate(fingerFormPage);
                        break;
                }
            }
            catch { }
        }

    }

    public class UserData
    {
        public int Index { get; set; }
        public string UserName { get; set; }
        public string RightName { get; set; }
    }
}
