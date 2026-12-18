using Seprays.Model.Localization;
using Seprays.Store;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;


namespace ZMSYSTEM.UI
{
    /// <summary>
    /// RightFormPage.xaml 的交互逻辑
    /// </summary>
    public partial class RightFormPage : Page
    {
        public List<RightFormData> userDatas = new List<RightFormData>();
        public bool[] CheckArrOrg = new bool[21];
        public bool[] CheckArrOrg1 = new bool[21];
        public RightFormPage()
        {
            InitializeComponent();
        }

        public void InitRightFormPage(bool[] CheckArr, bool[] CheckArr1)
        {
            RightFormData userData = new RightFormData()
            {

                Index = "No.",
                Info = "",
                GCCheck = CheckArr[0],
                CZCheck = CheckArr1[0],
                CheckBackground = new SolidColorBrush(Color.FromRgb(0, 129, 129)),
                CbVisibility = Visibility.Hidden,
                LbVisibility = Visibility.Visible,
                CbVisibility0 = Visibility.Hidden,
                LbVisibility0 = Visibility.Visible,
            };

            RightFormData userData1 = new RightFormData()
            {

                Index = "1",
                Info = Lang.T("刀具"),
                GCCheck = CheckArr[1],
                CZCheck = CheckArr1[1],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                CbVisibility = Visibility.Visible,
                LbVisibility = Visibility.Hidden,
                CbVisibility0 = Visibility.Visible,
                LbVisibility0 = Visibility.Hidden,
            };

            RightFormData userData2 = new RightFormData()
            {

                Index = "2",
                Info = Lang.T("对位"),
                GCCheck = CheckArr[2],
                CZCheck = CheckArr1[2],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                CbVisibility = Visibility.Visible,
                LbVisibility = Visibility.Hidden,
                CbVisibility0 = Visibility.Visible,
                LbVisibility0 = Visibility.Hidden,
            };

            RightFormData userData3 = new RightFormData()
            {

                Index = "3",
                Info = Lang.T("程式"),
                GCCheck = CheckArr[3],
                CZCheck = CheckArr1[3],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                CbVisibility = Visibility.Visible,
                LbVisibility = Visibility.Hidden,
                CbVisibility0 = Visibility.Visible,
                LbVisibility0 = Visibility.Hidden,
            };

            RightFormData userData4 = new RightFormData()
            {

                Index = "4",
                Info = Lang.T("模拟"),
                GCCheck = CheckArr[4],
                CZCheck = CheckArr1[4],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                CbVisibility = Visibility.Visible,
                LbVisibility = Visibility.Hidden,
                CbVisibility0 = Visibility.Visible,
                LbVisibility0 = Visibility.Hidden,
            };

            RightFormData userData5 = new RightFormData()
            {

                Index = "5",
                Info = Lang.T("作业高度"),
                GCCheck = CheckArr[5],
                CZCheck = CheckArr1[5],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                CbVisibility = Visibility.Visible,
                LbVisibility = Visibility.Hidden,
                CbVisibility0 = Visibility.Visible,
                LbVisibility0 = Visibility.Hidden,
            };

            RightFormData userData6 = new RightFormData()
            {

                Index = "6",
                Info = Lang.T("中心校正"),
                GCCheck = CheckArr[6],
                CZCheck = CheckArr1[6],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                CbVisibility = Visibility.Visible,
                LbVisibility = Visibility.Hidden,
                CbVisibility0 = Visibility.Visible,
                LbVisibility0 = Visibility.Hidden,
            };

            RightFormData userData7 = new RightFormData()
            {

                Index = "7",
                Info = Lang.T("参数"),
                GCCheck = CheckArr[7],
                CZCheck = CheckArr1[7],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                CbVisibility = Visibility.Visible,
                LbVisibility = Visibility.Hidden,
                CbVisibility0 = Visibility.Visible,
                LbVisibility0 = Visibility.Hidden,
            };

            RightFormData userData8 = new RightFormData()
            {

                Index = "8",
                Info = Lang.T("工作选项"),
                GCCheck = CheckArr[8],
                CZCheck = CheckArr1[8],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                CbVisibility = Visibility.Visible,
                LbVisibility = Visibility.Hidden,
                CbVisibility0 = Visibility.Visible,
                LbVisibility0 = Visibility.Hidden,
            };

            RightFormData userData9 = new RightFormData()
            {

                Index = "9",
                Info = Lang.T("移载控制"),
                GCCheck = CheckArr[9],
                CZCheck = CheckArr1[9],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                CbVisibility = Visibility.Visible,
                LbVisibility = Visibility.Hidden,
                CbVisibility0 = Visibility.Visible,
                LbVisibility0 = Visibility.Hidden,
            };

            RightFormData userData10 = new RightFormData()
            {

                Index = "10",
                Info = Lang.T("档案"),
                GCCheck = CheckArr[10],
                CZCheck = CheckArr1[10],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                CbVisibility = Visibility.Visible,
                LbVisibility = Visibility.Hidden,
                CbVisibility0 = Visibility.Visible,
                LbVisibility0 = Visibility.Hidden,
            };

            RightFormData userData11 = new RightFormData()
            {

                Index = "11",
                Info = Lang.T("切割笔数"),
                GCCheck = CheckArr[11],
                CZCheck = CheckArr1[11],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                CbVisibility = Visibility.Visible,
                LbVisibility = Visibility.Hidden,
                CbVisibility0 = Visibility.Visible,
                LbVisibility0 = Visibility.Hidden,
            };

            RightFormData userData12 = new RightFormData()
            {

                Index = "12",
                Info = Lang.T("清除累计记录"),
                GCCheck = CheckArr[12],
                CZCheck = CheckArr1[12],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                CbVisibility = Visibility.Visible,
                LbVisibility = Visibility.Hidden,
                CbVisibility0 = Visibility.Visible,
                LbVisibility0 = Visibility.Hidden,
            };

            RightFormData userData13 = new RightFormData()
            {

                Index = "13",
                Info = Lang.T("Mark NG 不报警"),
                GCCheck = CheckArr[13],
                CZCheck = CheckArr1[13],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                CbVisibility = Visibility.Visible,
                LbVisibility = Visibility.Hidden,
                CbVisibility0 = Visibility.Visible,
                LbVisibility0 = Visibility.Hidden,
            };

            RightFormData userData14 = new RightFormData()
            {

                Index = "14",
                Info = Lang.T("模拟中编辑"),
                GCCheck = CheckArr[14],
                CZCheck = CheckArr1[14],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                CbVisibility = Visibility.Visible,
                LbVisibility = Visibility.Hidden,
                CbVisibility0 = Visibility.Visible,
                LbVisibility0 = Visibility.Hidden,
            };

            //RightData userData1 = new RightData()
            //{

            //    Index = "",
            //    Info = "",
            //    Check = CheckArr[1],
            //    CheckBackground = new SolidColorBrush(Colors.Transparent),
            //    Enabled = EnabledAll
            //};

            RightFormData userData16 = new RightFormData()
            {

                Index = "16",
                Info = Lang.T("保养提醒设置修改"),
                GCCheck = CheckArr[16],
                CZCheck = CheckArr1[16],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                CbVisibility = Visibility.Visible,
                LbVisibility = Visibility.Hidden,
                CbVisibility0 = Visibility.Visible,
                LbVisibility0 = Visibility.Hidden,
            };

            RightFormData userData17 = new RightFormData()
            {

                Index = "17",
                Info = Lang.T("保养提醒事件确认"),
                GCCheck = CheckArr[17],
                CZCheck = CheckArr1[17],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                CbVisibility = Visibility.Visible,
                LbVisibility = Visibility.Hidden,
                CbVisibility0 = Visibility.Visible,
                LbVisibility0 = Visibility.Hidden,
            };

            RightFormData userData19 = new RightFormData()
            {

                Index = "19",
                Info = Lang.T("功能提醒修改"),
                GCCheck = CheckArr[19],
                CZCheck = CheckArr1[19],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                CbVisibility = Visibility.Visible,
                LbVisibility = Visibility.Hidden,
                CbVisibility0 = Visibility.Visible,
                LbVisibility0 = Visibility.Hidden,
            };

            RightFormData userData20 = new RightFormData()
            {

                Index = "20",
                Info = Lang.T("功能状态确认"),
                GCCheck = CheckArr[20],
                CZCheck = CheckArr1[20],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                CbVisibility = Visibility.Visible,
                LbVisibility = Visibility.Hidden,
                CbVisibility0 = Visibility.Visible,
                LbVisibility0 = Visibility.Hidden,
            };
            RightFormData userData21 = new RightFormData()
            {
                Index = "21",
                Info = Lang.T("集尘机选项"),
                GCCheck = CheckArr[21],
                CZCheck = CheckArr1[21],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                CbVisibility = Visibility.Visible,
                LbVisibility = Visibility.Hidden,
                CbVisibility0 = Visibility.Visible,
                LbVisibility0 = Visibility.Hidden,
            };

            RightFormData userData22 = new RightFormData()
            {
                Index = "22",
                Info = Lang.T("离子风选项"),
                GCCheck = CheckArr[22],
                CZCheck = CheckArr1[22],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                CbVisibility = Visibility.Visible,
                LbVisibility = Visibility.Hidden,
                CbVisibility0 = Visibility.Visible,
                LbVisibility0 = Visibility.Hidden,
            };

            RightFormData userData23 = new RightFormData()
            {
                Index = "23",
                Info = Lang.T("静电消除器选项"),
                GCCheck = CheckArr[23],
                CZCheck = CheckArr1[23],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                CbVisibility = Visibility.Visible,
                LbVisibility = Visibility.Hidden,
                CbVisibility0 = Visibility.Visible,
                LbVisibility0 = Visibility.Hidden,
            };

            RightFormData userData24 = new RightFormData()
            {
                Index = "24",
                Info = Lang.T("视觉对位选项"),
                GCCheck = CheckArr[24],
                CZCheck = CheckArr1[24],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                CbVisibility = Visibility.Visible,
                LbVisibility = Visibility.Hidden,
                CbVisibility0 = Visibility.Visible,
                LbVisibility0 = Visibility.Hidden,
            };

            RightFormData userData25 = new RightFormData()
            {
                Index = "25",
                Info = Lang.T("防呆对位选项"),
                GCCheck = CheckArr[25],
                CZCheck = CheckArr1[25],
                CheckBackground = new SolidColorBrush(Colors.Transparent),
                CbVisibility = Visibility.Visible,
                LbVisibility = Visibility.Hidden,
                CbVisibility0 = Visibility.Visible,
                LbVisibility0 = Visibility.Hidden,
            };
            userDatas.Clear();
            userDatas.Add(userData);
            userDatas.Add(userData1);
            userDatas.Add(userData2);
            userDatas.Add(userData3);
            userDatas.Add(userData4);
            userDatas.Add(userData5);
            userDatas.Add(userData6);
            userDatas.Add(userData7);
            userDatas.Add(userData8);
            userDatas.Add(userData9);
            userDatas.Add(userData10);
            userDatas.Add(userData11);
            userDatas.Add(userData12);
            userDatas.Add(userData13);
            userDatas.Add(userData14);
            userDatas.Add(userData16);
            userDatas.Add(userData17);
            userDatas.Add(userData19);
            userDatas.Add(userData20);
            userDatas.Add(userData21);
            userDatas.Add(userData22);
            userDatas.Add(userData23);
            userDatas.Add(userData24);
            userDatas.Add(userData25);

            RightDataGrid.ItemsSource = userDatas;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {

            DataTable dt = global.store.SelectUser();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    bool[] CheckArr = new bool[26]
                        {Convert.ToBoolean(dt.Rows[0]["Right0"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right1"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right2"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right3"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right4"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right5"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right6"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right7"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right8"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right9"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right10"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right11"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right12"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right13"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right14"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right15"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right16"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right17"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right18"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right19"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right20"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right21"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right22"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right23"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right24"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right25"].ToString())};
                    bool[] CheckArr1 = new bool[26]
                   {
                        Convert.ToBoolean(dt.Rows[1]["Right0"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right1"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right2"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right3"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right4"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right5"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right6"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right7"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right8"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right9"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right10"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right11"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right12"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right13"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right14"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right15"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right16"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right17"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right18"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right19"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right20"].ToString()),
                         Convert.ToBoolean(dt.Rows[1]["Right21"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right22"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right23"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right24"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right25"].ToString())
                };
                    InitRightFormPage(CheckArr, CheckArr1);
                    CheckArrOrg = (bool[])CheckArr.Clone();
                    CheckArrOrg1 = (bool[])CheckArr1.Clone();
                }
            }
        }

        private void Btn_SaveRightForm_Click(object sender, RoutedEventArgs e)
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
                        value.Add(userDatas[i].GCCheck ? 1 : 0);
                    }
                    else
                    {
                        col.Add("Right" + userDatas[i].Index);
                        value.Add(userDatas[i].GCCheck ? 1 : 0);
                    }

                }

                bool ret = global.store.UpdateAuthority(Lang.T("工程人员"), 2, col.ToArray(), value.ToArray());
                if (!ret)
                {
                    MessageBox.Show(Lang.T("保存失败！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                    return;
                }

                col.Clear();
                value.Clear();



                for (int i = 0; i < userDatas.Count; i++)
                {
                    if (userDatas[i].Index == "No.")
                    {
                        col.Add("Right0");
                        value.Add(userDatas[i].CZCheck ? 1 : 0);
                    }
                    else
                    {
                        col.Add("Right" + userDatas[i].Index);
                        value.Add(userDatas[i].CZCheck ? 1 : 0);
                    }

                }
                ret = global.store.UpdateAuthority(Lang.T("操作人员"), 1, col.ToArray(), value.ToArray());
                if (ret)
                {
                    SetLoginWindow.setLoginWindow.InitSetLoginWindow();
                    if (SetLoginWindow.rowIndex != -1)
                        SetLoginWindow.curSelectUserAccount = SetLoginWindow.userAccountsList[SetLoginWindow.rowIndex];
                    string sqlstr = "SELECT * FROM Rights WHERE UserName = '工程人员' OR UserName = '操作人员'";
                    DataSet ds = DBManageHelper.SelectLogin(sqlstr);
                    if (ds.Tables.Count > 0)
                    {
                        DataTable dt = ds.Tables[0];
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            bool[] CheckArr = new bool[26]
                                {
                        Convert.ToBoolean(dt.Rows[0]["Right0"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right1"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right2"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right3"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right4"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right5"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right6"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right7"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right8"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right9"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right10"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right11"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right12"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right13"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right14"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right15"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right16"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right17"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right18"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right19"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right20"].ToString()),
                         Convert.ToBoolean(dt.Rows[0]["Right21"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right22"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right23"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right24"].ToString()),
                        Convert.ToBoolean(dt.Rows[0]["Right25"].ToString())};
                 
                            bool[] CheckArr1 = new bool[26]
                            {
                        Convert.ToBoolean(dt.Rows[1]["Right0"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right1"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right2"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right3"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right4"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right5"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right6"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right7"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right8"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right9"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right10"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right11"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right12"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right13"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right14"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right15"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right16"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right17"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right18"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right19"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right20"].ToString()),
                         Convert.ToBoolean(dt.Rows[1]["Right21"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right22"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right23"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right24"].ToString()),
                        Convert.ToBoolean(dt.Rows[1]["Right25"].ToString())
                    };
                        CheckArrOrg = (bool[])CheckArr.Clone();
                            CheckArrOrg1 = (bool[])CheckArr1.Clone();
                        }
                    }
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

        public bool CompareObj(bool[] obj1, List<RightFormData> obj2, int index)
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
                    bool Check = false;
                    if (index == 1)
                        Check = obj2[i].GCCheck;
                    else if (index == 2)
                        Check = obj2[i].CZCheck;
                    if (obj1[0] != Check)
                        return false;
                }
                else
                {
                    bool Check = false;
                    if (index == 1)
                        Check = obj2[i].GCCheck;
                    else if (index == 2)
                        Check = obj2[i].CZCheck;
                    if (obj1[Convert.ToInt32(obj2[i].Index)] != Check)
                        return false;
                }
            }

            return true;
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            if (!CompareObj(CheckArrOrg, userDatas, 1) || !CompareObj(CheckArrOrg1, userDatas, 2))
            {
                if (MessageBox.Show(Lang.T("是否保存修改！"), Lang.T("提示"), MessageBoxButton.OKCancel, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.OK)
                {
                    Btn_SaveRightForm_Click(sender, e);
                }
            }
        }
    }

    public class RightFormData : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        public string Index { get; set; }
        public string Info { get; set; }
        public bool gccheck;
        public bool czcheck;
        public Brush CheckBackground { get; set; }
        public Visibility cbvisibility0;
        public Visibility lbvisibility0;
        public Visibility cbvisibility;
        public Visibility lbvisibility;

        public bool GCCheck
        {
            get { return gccheck; }
            set
            {
                gccheck = value;
                if (PropertyChanged != null) PropertyChanged(this, new PropertyChangedEventArgs("GCCheck"));
            }
        }

        public bool CZCheck
        {
            get { return czcheck; }
            set
            {
                czcheck = value;
                if (PropertyChanged != null) PropertyChanged(this, new PropertyChangedEventArgs("CZCheck"));
            }
        }

        public Visibility CbVisibility
        {
            get { return cbvisibility; }
            set
            {
                cbvisibility = value;
                if (PropertyChanged != null) PropertyChanged(this, new PropertyChangedEventArgs("CbVisibility"));
            }
        }

        public Visibility LbVisibility
        {
            get { return lbvisibility; }
            set
            {
                lbvisibility = value;
                if (PropertyChanged != null) PropertyChanged(this, new PropertyChangedEventArgs("LbVisibility"));
            }
        }

        public Visibility CbVisibility0
        {
            get { return cbvisibility0; }
            set
            {
                cbvisibility0 = value;
                if (PropertyChanged != null) PropertyChanged(this, new PropertyChangedEventArgs("CbVisibility0"));
            }
        }

        public Visibility LbVisibility0
        {
            get { return lbvisibility0; }
            set
            {
                lbvisibility0 = value;
                if (PropertyChanged != null) PropertyChanged(this, new PropertyChangedEventArgs("LbVisibility0"));
            }
        }
    }
}
