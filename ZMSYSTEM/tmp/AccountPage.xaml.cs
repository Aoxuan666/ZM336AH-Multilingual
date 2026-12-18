using Seprays.Model.Localization;
using Seprays.Model;
using System;
using System.Collections.Generic;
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
    /// AccountPage.xaml 的交互逻辑
    /// </summary>
    public partial class AccountPage : Page
    {
        private const string ThisFile = "CutterSetWindow";
        public AccountPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (SetLoginWindow.curSelectUserAccount.UserName == "ZM" ||
                SetLoginWindow.curSelectUserAccount.UserName == "Root" ||
                SetLoginWindow.curSelectUserAccount.UserName == "Def_Superintendent" ||
                SetLoginWindow.curSelectUserAccount.UserName == "Def_Engineer" ||
                SetLoginWindow.curSelectUserAccount.UserName == "Def_Operator")
            {
                Btn_Delete.IsEnabled = false;
            }

            switch (global.curUserAccount.Rights)
            {
                case 1:
                    Cb_Grade.Items.Add(Lang.T("操作人员"));
                    Cb_EditGrade.Items.Add(Lang.T("操作人员"));
                    break;
                case 2:
                    Cb_Grade.Items.Add(Lang.T("操作人员"));
                    Cb_Grade.Items.Add(Lang.T("工程人员"));
                    Cb_EditGrade.Items.Add(Lang.T("操作人员"));
                    Cb_EditGrade.Items.Add(Lang.T("工程人员"));
                    break;
                case 3:
                    Cb_Grade.Items.Add(Lang.T("操作人员"));
                    Cb_Grade.Items.Add(Lang.T("工程人员"));
                    Cb_Grade.Items.Add(Lang.T("管理者"));
                    Cb_EditGrade.Items.Add(Lang.T("操作人员"));
                    Cb_EditGrade.Items.Add(Lang.T("工程人员"));
                    Cb_EditGrade.Items.Add(Lang.T("管理者"));
                    break;
                case 4:
                case 5:
                    Cb_Grade.Items.Add(Lang.T("操作人员"));
                    Cb_Grade.Items.Add(Lang.T("工程人员"));
                    Cb_Grade.Items.Add(Lang.T("管理者"));
                    Cb_Grade.Items.Add(Lang.T("最高权限"));
                    Cb_EditGrade.Items.Add(Lang.T("操作人员"));
                    Cb_EditGrade.Items.Add(Lang.T("工程人员"));
                    Cb_EditGrade.Items.Add(Lang.T("管理者"));
                    Cb_EditGrade.Items.Add(Lang.T("最高权限"));
                    break;
            }

            Tb_EditAccount.Text = SetLoginWindow.curSelectUserAccount.UserName;
            Pb_EditPassword1.Password = SetLoginWindow.curSelectUserAccount.PassWord;
            Pb_EditPassword2.Password = SetLoginWindow.curSelectUserAccount.PassWord;
            Tb_EditByname.Text = SetLoginWindow.curSelectUserAccount.Byname;
            if (SetLoginWindow.rowIndex == -1)
                Cb_EditGrade.SelectedIndex = global.curUserAccount.Rights - 1;
            else
                Cb_EditGrade.SelectedIndex = SetLoginWindow.curSelectUserAccount.Rights - 1;
            if (SetLoginWindow.curSelectUserAccount.UserName == global.curUserAccount.UserName)
            {
                Tb_EditAccount.IsEnabled = false;
                Pb_EditPassword1.IsEnabled = true;
                Pb_EditPassword2.IsEnabled = true;
                Tb_EditByname.IsEnabled = true;
                Cb_EditGrade.IsEnabled = false;
            }
            else
            {
                Tb_EditAccount.IsEnabled = false;
                Pb_EditPassword1.IsEnabled = true;
                Pb_EditPassword2.IsEnabled = true;
                Tb_EditByname.IsEnabled = true;
                Cb_EditGrade.IsEnabled = true;
            }
        }

        private void Btn_Add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(Tb_Account.Text))
            {
                MessageBox.Show(Lang.T("账号不能为空！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                return;
            }
            if (string.IsNullOrEmpty(Pb_Password1.Password))
            {
                MessageBox.Show(Lang.T("密码不能为空！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                return;
            }
            if (Pb_Password1.Password != Pb_Password2.Password)
            {
                MessageBox.Show(Lang.T("两次输入的密码不相等！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                return;
            }

            //检查账户是否存在
            bool ret = global.store.CheckUser(Tb_Account.Text);
            if (ret)
            {
                MessageBox.Show(Lang.T("该账号已存在，请重新输入！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                return;
            }

            //添加账户

            ret = global.store.AddUser(Tb_Account.Text, Pb_Password1.Password, Tb_Byname.Text, Cb_Grade.Text, Cb_Grade.SelectedIndex + 1);

            if (ret)
            {
                SetLoginWindow.setLoginWindow.InitSetLoginWindow();
                if (SetLoginWindow.rowIndex != -1)
                    SetLoginWindow.curSelectUserAccount = SetLoginWindow.userAccountsList[SetLoginWindow.rowIndex];
                MessageBox.Show(Lang.T("添加成功！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
            }
            else
            {
                MessageBox.Show(Lang.T("添加失败！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
            }
            
            Common.Common.WriteMessage(true, ThisFile, "Btn_Add_Click", (int)SystemErr.Err_None, Lang.T("账号新增") +"："+ Tb_Account.Text);

        }

        private void Btn_Edit_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(Pb_EditPassword1.Password))
            {
                MessageBox.Show(Lang.T("密码不能为空！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                return;
            }
            if (Pb_EditPassword1.Password != Pb_EditPassword2.Password)
            {
                MessageBox.Show(Lang.T("两次输入的密码不相等！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                return;
            }

            //修改账户
            bool ret = global.store.UpdateUser(Tb_EditAccount.Text, Pb_EditPassword1.Password, Tb_EditByname.Text,
              Cb_EditGrade.Text, Cb_EditGrade.SelectedIndex + 1);

            if (ret)
            {
                SetLoginWindow.setLoginWindow.InitSetLoginWindow();
                if (SetLoginWindow.rowIndex != -1)
                    SetLoginWindow.curSelectUserAccount = SetLoginWindow.userAccountsList[SetLoginWindow.rowIndex];
                MessageBox.Show(Lang.T("修改成功！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
            }
            else
            {
                MessageBox.Show(Lang.T("修改失败！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
            }

            Common.Common.WriteMessage(true, ThisFile, "Btn_Edit_Click", (int)SystemErr.Err_None, Lang.T("账号修改") + "：" + Tb_EditAccount.Text);

        }

        //删除账户
        private void Btn_Delete_Click(object sender, RoutedEventArgs e)
        {
            bool ret = global.store.DeleteUser(SetLoginWindow.curSelectUserAccount.UserName);
            if (ret)
            {
                SetLoginWindow.setLoginWindow.InitSetLoginWindow();
                SetLoginWindow.curSelectUserAccount = global.curUserAccount;
                MessageBox.Show(Lang.T("删除成功！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
            }
            else
            {
                MessageBox.Show(Lang.T("删除失败！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
            }
            Common.Common.WriteMessage(true, ThisFile, "Btn_Delete_Click", (int)SystemErr.Err_None, Lang.T("账号删除") + "：" + SetLoginWindow.curSelectUserAccount.UserName);
        }
    }
}
