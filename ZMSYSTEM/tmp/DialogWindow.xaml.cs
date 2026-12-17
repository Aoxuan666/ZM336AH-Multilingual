using System.Windows;

namespace ZMSYSTEM.UI
{
    /// <summary>
    /// 模态提示对话框：ShowDialog 打开时会禁用所属窗口，未关闭前无法点击主界面
    /// </summary>
    public partial class DialogWindow : Window
    {
        public DialogWindow(string title, string message)
        {
            InitializeComponent();
            TitleText.Text = title;
            MessageText.Text = message;
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
