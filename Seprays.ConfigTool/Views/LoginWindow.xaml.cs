using Seprays.Model.Localization;
using BlankApp1.Views;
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

namespace Seprays.ConfigTool.Views
{
    /// <summary>
    /// LoginWindow.xaml 的交互逻辑
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            string strMsg = "";
         
            if (UserTextBox.Text == "admin")
            {
                if (PwdTextBox.Text == "Genitec1993")
                {

                    MainWindow main = new MainWindow();
                    main.Show();
                    this.Close();
                }
                else
                {
                    PwdTextBox.Text = "";
                    strMsg=Lang.T("密码不正确，请重新输入");
                    MessageBox.Show(strMsg);
                }
            }
            else
            {
                UserTextBox.Text = "";
                strMsg = Lang.T("账户不正确，请重新输入");
                MessageBox.Show(strMsg);
              
            }
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Login_Click(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                // 触发按钮的点击事件
                LoginBtn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                // 如果不想让回车在输入框内产生换行（多行模式下），可以加上：
                e.Handled = true;
            }
        }
    }
}
