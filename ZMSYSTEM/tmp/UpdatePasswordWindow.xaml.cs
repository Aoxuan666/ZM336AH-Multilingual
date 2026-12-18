using Seprays.Model.Localization;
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
using System.Windows.Shapes;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;

 

namespace ZMSYSTEM.UI
{
    /// <summary>
    /// UpdatePasswordWindow.xaml 的交互逻辑
    /// </summary>
    public partial class UpdatePasswordWindow : Window
    {
        public UpdatePasswordWindow()
        {
            InitializeComponent();
        }

        private void Btn_OK_Click(object sender, RoutedEventArgs e)
        {

            bool ret = global.store.Login(global.curUserAccount.UserName, Pb_PassWord.Password);

            if (!ret)
            {
                MessageBox.Show(Lang.T("旧密码错误，请重新输入！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                return;
            }
            if (string.IsNullOrEmpty(Pb_PassWord1.Password))
            {
                MessageBox.Show(Lang.T("新密码不能为空！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                return;
            }
            if (Pb_PassWord1.Password != Pb_PassWord2.Password)
            {
                MessageBox.Show(Lang.T("两次输入的密码不相等！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                return;
            }

            ret = global.store.UpdateUser(global.curUserAccount.UserName, Pb_PassWord1.Password);
            if (ret)
            {
                MessageBox.Show(Lang.T("修改成功！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
            }
            else
            {
                MessageBox.Show(Lang.T("修改失败！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
            }
            this.Close();
        }

        private void Btn_Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Pb_PassWord_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                Btn_OK.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

            }
        }
    }
}
