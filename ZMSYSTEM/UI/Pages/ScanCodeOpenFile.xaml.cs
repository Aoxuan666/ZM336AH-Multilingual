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

namespace ZMSYSTEM.UI.Pages
{
    /// <summary>
    /// ScanCodeOpenFile.xaml 的交互逻辑
    /// </summary>
    public partial class ScanCodeOpenFile : Window
    {
        /// <summary>
        /// 修改的文件名称
        /// </summary>
        public string fileName = string.Empty;

        public ScanCodeOpenFile(string name)
        {
            InitializeComponent();
            fileName = name; 
        }

        private void Btn_Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFixtureCode.Text))
            {
                MessageBox.Show(Lang.T("请输入治具条码"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 拼接新文件名
            string fixtureCode = txtFixtureCode.Text.Trim()
                .Replace("\\", "").Replace("/", "").Replace(":", "").Replace("*", "")
                .Replace("?", "").Replace("\"", "").Replace("<", "").Replace(">","").Replace("|", "");
            fileName = fixtureCode + fileName; 

            MessageBox.Show(Lang.T("治具条码绑定档案成功"));
            this.DialogResult = true; 
            this.Close();
        }


        private void Btn_Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
