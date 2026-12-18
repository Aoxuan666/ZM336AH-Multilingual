using Seprays.Model.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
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
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;


namespace ZMSYSTEM.UI
{
    /// <summary>
    /// RightPage.xaml 的交互逻辑
    /// </summary>
    public partial class RightPage : Page
    {
        public List<RightData> userDatas = new List<RightData>();
        public bool[] CheckArrOrg = new bool[26];
        public int st = 0;
        public RightPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            bool[] CheckArr = new bool[26]
                {
                    SetLoginWindow.curSelectUserAccount.Right0,
                    SetLoginWindow.curSelectUserAccount.Right1,
                    SetLoginWindow.curSelectUserAccount.Right2,
                    SetLoginWindow.curSelectUserAccount.Right3,
                    SetLoginWindow.curSelectUserAccount.Right4,
                    SetLoginWindow.curSelectUserAccount.Right5,
                    SetLoginWindow.curSelectUserAccount.Right6,
                    SetLoginWindow.curSelectUserAccount.Right7,
                    SetLoginWindow.curSelectUserAccount.Right8,
                    SetLoginWindow.curSelectUserAccount.Right9,
                    SetLoginWindow.curSelectUserAccount.Right10,
                    SetLoginWindow.curSelectUserAccount.Right11,
                    SetLoginWindow.curSelectUserAccount.Right12,
                    SetLoginWindow.curSelectUserAccount.Right13,
                    SetLoginWindow.curSelectUserAccount.Right14,
                    SetLoginWindow.curSelectUserAccount.Right15,
                    SetLoginWindow.curSelectUserAccount.Right16,
                    SetLoginWindow.curSelectUserAccount.Right17,
                    SetLoginWindow.curSelectUserAccount.Right18,
                    SetLoginWindow.curSelectUserAccount.Right19,
                    SetLoginWindow.curSelectUserAccount.Right20,
                    SetLoginWindow.curSelectUserAccount.Right21,
                    SetLoginWindow.curSelectUserAccount.Right22,
                    SetLoginWindow.curSelectUserAccount.Right23,
                    SetLoginWindow.curSelectUserAccount.Right24,
                    SetLoginWindow.curSelectUserAccount.Right25
                };
            if (SetLoginWindow.curSelectUserAccount.UserName == global.curUserAccount.UserName)
                InitRightPage(CheckArr, false);
            else
                InitRightPage(CheckArr, true);
            CheckArrOrg = (bool[])CheckArr.Clone();
            st = 1;
        }

        public void InitRightPage(bool[] CheckArr, bool EnabledAll)
        {
            RightData userData = new RightData()
            {

                Index = "No.",
                Info = "",
                Check = CheckArr[0],
                CheckBackground = new SolidColorBrush(Color.FromRgb(0, 129, 129)),
                Enabled = EnabledAll
            };

            RightData userData1 = new RightData()
            {

                Index = "1",
                Info = Lang.T("刀具"),
                Check = CheckArr[1],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                Enabled = EnabledAll
            };

            RightData userData2 = new RightData()
            {

                Index = "2",
                Info = Lang.T("对位"),
                Check = CheckArr[2],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                Enabled = EnabledAll
            };

            RightData userData3 = new RightData()
            {

                Index = "3",
                Info = Lang.T("程式"),
                Check = CheckArr[3],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                Enabled = EnabledAll
            };

            RightData userData4 = new RightData()
            {

                Index = "4",
                Info = Lang.T("模拟"),
                Check = CheckArr[4],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                Enabled = EnabledAll
            };

            RightData userData5 = new RightData()
            {

                Index = "5",
                Info = Lang.T("作业高度"),
                Check = CheckArr[5],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                Enabled = EnabledAll
            };

            RightData userData6 = new RightData()
            {

                Index = "6",
                Info = Lang.T("中心校正"),
                Check = CheckArr[6],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                Enabled = EnabledAll
            };

            RightData userData7 = new RightData()
            {

                Index = "7",
                Info = Lang.T("参数"),
                Check = CheckArr[7],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                Enabled = EnabledAll
            };

            RightData userData8 = new RightData()
            {

                Index = "8",
                Info = Lang.T("工作选项"),
                Check = CheckArr[8],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                Enabled = EnabledAll
            };

            RightData userData9 = new RightData()
            {

                Index = "9",
                Info = Lang.T("移载控制"),
                Check = CheckArr[9],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                Enabled = EnabledAll
            };

            RightData userData10 = new RightData()
            {

                Index = "10",
                Info = Lang.T("档案"),
                Check = CheckArr[10],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                Enabled = EnabledAll
            };

            RightData userData11 = new RightData()
            {

                Index = "11",
                Info = Lang.T("切割笔数"),
                Check = CheckArr[11],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                Enabled = EnabledAll
            };

            RightData userData12 = new RightData()
            {

                Index = "12",
                Info = Lang.T("清除累计记录"),
                Check = CheckArr[12],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                Enabled = EnabledAll
            };

            RightData userData13 = new RightData()
            {

                Index = "13",
                Info = Lang.T("Mark NG 不报警"),
                Check = CheckArr[13],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                Enabled = EnabledAll
            };

            RightData userData14 = new RightData()
            {

                Index = "14",
                Info = Lang.T("模拟中编辑"),
                Check = CheckArr[14],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                Enabled = EnabledAll
            };

            //RightData userData1 = new RightData()
            //{

            //    Index = "",
            //    Info = "",
            //    Check = CheckArr[1],
            //    CheckBackground = new SolidColorBrush(Colors.Transparent),
            //    Enabled = EnabledAll
            //};

            RightData userData16 = new RightData()
            {

                Index = "16",
                Info = Lang.T("保养提醒设置修改"),
                Check = CheckArr[16],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                Enabled = EnabledAll
            };

            RightData userData17 = new RightData()
            {

                Index = "17",
                Info = Lang.T("保养提醒事件确认"),
                Check = CheckArr[17],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                Enabled = EnabledAll
            };

            RightData userData19 = new RightData()
            {

                Index = "19",
                Info = Lang.T("功能提醒修改"),
                Check = CheckArr[19],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                Enabled = EnabledAll
            };

            RightData userData20 = new RightData()
            {

                Index = "20",
                Info = Lang.T("功能状态确认"),
                Check = CheckArr[20],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                Enabled = EnabledAll
            };

            RightData userData21 = new RightData()
            {

                Index = "21",
                Info = Lang.T("集尘机选项"),
                Check = CheckArr[21],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                Enabled = EnabledAll
            };

            RightData userData22 = new RightData()
            {

                Index = "22",
                Info = Lang.T("离子风选项"),
                Check = CheckArr[22],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                Enabled = EnabledAll
            };

            RightData userData23 = new RightData()
            {

                Index = "23",
                Info = Lang.T("静电消除器选项"),
                Check = CheckArr[23],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                Enabled = EnabledAll
            };

            RightData userData24 = new RightData()
            {

                Index = "24",
                Info = Lang.T("视觉对位选项"),
                Check = CheckArr[24],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                Enabled = EnabledAll
            };

            RightData userData25 = new RightData()
            {

                Index = "25",
                Info = Lang.T("防呆对位选项"),
                Check = CheckArr[25],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                Enabled = EnabledAll
            };

            userDatas.Add(userData);
            if (global.curUserAccount.Right1)
                userDatas.Add(userData1);
            if (global.curUserAccount.Right2)
                userDatas.Add(userData2);
            if (global.curUserAccount.Right3)
                userDatas.Add(userData3);
            if (global.curUserAccount.Right4)
                userDatas.Add(userData4);
            if (global.curUserAccount.Right5)
                userDatas.Add(userData5);
            if (global.curUserAccount.Right6)
                userDatas.Add(userData6);
            if (global.curUserAccount.Right7)
                userDatas.Add(userData7);
            if (global.curUserAccount.Right8)
                userDatas.Add(userData8);
            if (global.curUserAccount.Right9)
                userDatas.Add(userData9);
            if (global.curUserAccount.Right10)
                userDatas.Add(userData10);
            if (global.curUserAccount.Right11)
                userDatas.Add(userData11);
            if (global.curUserAccount.Right12)
                userDatas.Add(userData12);
            if (global.curUserAccount.Right13)
                userDatas.Add(userData13);
            if (global.curUserAccount.Right14)
                userDatas.Add(userData14);
            if (global.curUserAccount.Right16)
                userDatas.Add(userData16);
            if (global.curUserAccount.Right17)
                userDatas.Add(userData17);
            if (global.curUserAccount.Right19)
                userDatas.Add(userData19);
            if (global.curUserAccount.Right20)
                userDatas.Add(userData20);
            if (global.curUserAccount.Right21)
                userDatas.Add(userData21);
            if (global.curUserAccount.Right22)
                userDatas.Add(userData22);
            if (global.curUserAccount.Right23)
                userDatas.Add(userData23);
            if (global.curUserAccount.Right24)
                userDatas.Add(userData24);
            if (global.curUserAccount.Right25)
                userDatas.Add(userData25);

            RightDataGrid.ItemsSource = userDatas;
        }

        private void Btn_SaveRight_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                List<string> col = new List<string>();
                List<int> value = new List<int>();

                for (int i = 0; i < userDatas.Count; i++)
                {
                    if (userDatas[i].Index == "No.")
                    {
                        col.Add("Right0");
                        value.Add(userDatas[i].check ? 1 : 0);
                    }
                    else
                    {
                        col.Add("Right" + userDatas[i].Index);
                        value.Add(userDatas[i].check ? 1 : 0);
                    }

                }
                bool update = global.store.UpdateAuthority(SetLoginWindow.curSelectUserAccount.UserName, col.ToArray(), value.ToArray());

                //string sqlstr = "UPDATE Rights SET ";
                //for (int i = 0; i < userDatas.Count; i++)
                //{
                //    if (userDatas[i].Index == "No.")
                //    {
                //        sqlstr += "Right0 = " + (userDatas[i].check ? 1 : 0) + ",";
                //        col.Add("Right0");
                //        value.Add(userDatas[i].check ? 1 : 0);
                //    }

                //    else
                //    {
                //        sqlstr += "Right" + userDatas[i].Index + " = " + (userDatas[i].check ? 1 : 0) + ",";
                //        col.Add("Right" + userDatas[i].Index);
                //        value.Add(userDatas[i].check ? 1 : 0);
                //    }

                //}

                //sqlstr = sqlstr.Trim(',');
                //sqlstr += " WHERE UserName = '" + SetLoginWindow.curSelectUserAccount.UserName + "'";
                //int ret = DBManageHelper.DealLogin(sqlstr);


                if (update)
                {
                    SetLoginWindow.setLoginWindow.InitSetLoginWindow();
                    if (SetLoginWindow.rowIndex != -1)
                        SetLoginWindow.curSelectUserAccount = SetLoginWindow.userAccountsList[SetLoginWindow.rowIndex];
                    bool[] CheckArr = new bool[26]
                    {
                    SetLoginWindow.curSelectUserAccount.Right0,
                    SetLoginWindow.curSelectUserAccount.Right1,
                    SetLoginWindow.curSelectUserAccount.Right2,
                    SetLoginWindow.curSelectUserAccount.Right3,
                    SetLoginWindow.curSelectUserAccount.Right4,
                    SetLoginWindow.curSelectUserAccount.Right5,
                    SetLoginWindow.curSelectUserAccount.Right6,
                    SetLoginWindow.curSelectUserAccount.Right7,
                    SetLoginWindow.curSelectUserAccount.Right8,
                    SetLoginWindow.curSelectUserAccount.Right9,
                    SetLoginWindow.curSelectUserAccount.Right10,
                    SetLoginWindow.curSelectUserAccount.Right11,
                    SetLoginWindow.curSelectUserAccount.Right12,
                    SetLoginWindow.curSelectUserAccount.Right13,
                    SetLoginWindow.curSelectUserAccount.Right14,
                    SetLoginWindow.curSelectUserAccount.Right15,
                    SetLoginWindow.curSelectUserAccount.Right16,
                    SetLoginWindow.curSelectUserAccount.Right17,
                    SetLoginWindow.curSelectUserAccount.Right18,
                    SetLoginWindow.curSelectUserAccount.Right19,
                    SetLoginWindow.curSelectUserAccount.Right20,
                    SetLoginWindow.curSelectUserAccount.Right21,
                    SetLoginWindow.curSelectUserAccount.Right22,
                    SetLoginWindow.curSelectUserAccount.Right23,
                    SetLoginWindow.curSelectUserAccount.Right24,
                    SetLoginWindow.curSelectUserAccount.Right25
                    };
                    CheckArrOrg = (bool[])CheckArr.Clone();
                    MessageBox.Show(Lang.T("保存成功！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                }
                else
                {
                    MessageBox.Show(Lang.T("保存失败！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                }
            }
            catch
            {
                MessageBox.Show(Lang.T("保存失败！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
            }
        }

        private void Cb_RightCheck_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                int rowIndex = this.RightDataGrid.SelectedIndex;
                int colIndex = -1;
                if (rowIndex > -1)
                    colIndex = this.RightDataGrid.CurrentColumn.DisplayIndex;
                if (rowIndex == 0 && colIndex == 2)
                {
                    if (userDatas[0].Check)
                    {
                        for (int i = 1; i < userDatas.Count; i++)
                        {
                            userDatas[i].Check = true;
                        }
                    }
                }
            }
            catch { }
        }

        private void Cb_RightCheck_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                int rowIndex = this.RightDataGrid.SelectedIndex;
                int colIndex = -1;
                if (rowIndex > -1)
                    colIndex = this.RightDataGrid.CurrentColumn.DisplayIndex;
                if (rowIndex == 0 && colIndex == 2)
                {
                    if (!userDatas[0].Check)
                    {
                        for (int i = 1; i < userDatas.Count; i++)
                        {
                            userDatas[i].Check = false;
                        }
                    }
                }
            }
            catch { }
        }

        private void Item_GotFocus(object sender, RoutedEventArgs e)
        {
            //try
            //{
            //    var item = (DataGridRow)sender;
            //    int rowIndex = item.GetIndex();
            //    int colIndex = this.RightDataGrid.CurrentColumn.DisplayIndex;
            //    if (rowIndex == 0 && colIndex == 2)
            //    {
            //        if (userDatas[0].Check)
            //        {
            //            for (int i = 1; i < userDatas.Count; i++)
            //            {
            //                userDatas[i].Check = true;
            //            }
            //        }
            //        else
            //        {
            //            for (int i = 1; i < userDatas.Count; i++)
            //            {
            //                userDatas[i].Check = false;
            //            }
            //        }
            //    }
            //}
            //catch { }
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            if (!CompareObj(CheckArrOrg, userDatas))
            {
                if (MessageBox.Show(Lang.T("是否保存修改！"), Lang.T("提示"), MessageBoxButton.OKCancel, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.OK)
                {
                    Btn_SaveRight_Click(sender, e);
                }
            }
            Common.PublicModelMethod.FlushMemory();
        }

        public bool CompareObj(bool[] obj1, List<RightData> obj2)
        {
            // If comparison object is null or is a different type, no further comparisons are necessary...
            if (obj1 == null || obj2 == null)
            {
                return false;
            }
            for (int i = 0; i < obj2.Count; i++)
            {
                if (obj2[i].Index == "No.")
                {
                    if (obj1[0] != obj2[i].Check)
                        return false;
                }
                else
                {
                    if (obj1[Convert.ToInt32(obj2[i].Index)] != obj2[i].Check)
                        return false;
                }
            }

            return true;
        }
    }

    public class RightData : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        public string Index { get; set; }
        public string Info { get; set; }
        public bool check;
        public Brush CheckBackground { get; set; }
        public bool enabled;

        public bool Check
        {
            get { return check; }
            set
            {
                check = value;
                if (PropertyChanged != null) PropertyChanged(this, new PropertyChangedEventArgs("Check"));
            }
        }

        public bool Enabled
        {
            get { return enabled; }
            set
            {
                enabled = value;
                if (PropertyChanged != null) PropertyChanged(this, new PropertyChangedEventArgs("Enabled"));
            }
        }
    }
}
