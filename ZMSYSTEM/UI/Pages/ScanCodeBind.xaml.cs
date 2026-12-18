using Seprays.Model.Localization;
using System;
using System.Collections.Generic;
using System.IO;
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
    /// ScanCodeBind.xaml 的交互逻辑
    /// </summary>
    public partial class ScanCodeBind : Window
    {
        private bool flag=false;
        private string _originalFilePath; // 原文件完整路径
        private string _originalFileName; // 原文件名
        public string NewFileName { get; private set; } // 重命名后的新文件名
        public ScanCodeBind(bool check,string originalFilePath)
        {
            InitializeComponent();
            _originalFilePath = originalFilePath;
            _originalFileName = System.IO.Path.GetFileName(originalFilePath);
            flag = check;
        }


        private void Btn_CommitCode_Click(object sender, RoutedEventArgs e)
        {
            string barcode = txtBarcode.Text.Trim();
            if (string.IsNullOrEmpty(barcode))
            {
                MessageBox.Show(Lang.T("条码不能为空"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 条码 + 原文件名
            string newFileName = $"{barcode}-{_originalFileName}";
            // 构造新文件完整路径
            string newFilePath = System.IO.Path.Combine(
                System.IO.Path.GetDirectoryName(_originalFilePath),
                newFileName );

            try
            {
                // 执行重命名
                System.IO.File.Move(_originalFilePath, newFilePath);
                NewFileName = newFileName; 
                MessageBox.Show(Lang.T("文件重命名成功"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Lang.T("文件重命名失败")+ex.ToString(), Lang.T("错误"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Btn_OpenFile_Click(object sender, RoutedEventArgs e)
        {
            string barcode = txtBarcode.Text.Trim();
            if (string.IsNullOrEmpty(barcode))
            {
                MessageBox.Show(Lang.T("条码不能为空"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            int len = barcode.Length;
            string directory = System.IO.Path.GetDirectoryName(_originalFilePath); // 获取目标目录

            // 遍历目录下所有.pro文件，匹配前缀
            string targetFile = null;
            foreach (string file in Directory.GetFiles(directory, "*.pro"))
            {
                string fileName = System.IO.Path.GetFileName(file);
                string name = fileName.Substring(0, len);
                if (fileName.Length >= len && fileName.Substring(0, len) == barcode)
                {
                    targetFile = file;
                    break;
                }
            }

            if (targetFile == null)
            {
                MessageBox.Show(Lang.T("未找到匹配文件"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information);

                return;
            }

            // 关闭当前窗口，根据路径调用主窗口对应的方法（左侧/右侧）
            this.Close();
            MainWindow mainWindow = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();
            if (mainWindow != null)
            {
                if (_originalFilePath.StartsWith(global.systemParameter.LeftProjPath))
                {
                    mainWindow.OpenFileFromScanCode(targetFile);
                }
                else if (_originalFilePath.StartsWith(global.systemParameter.RightProjPath))
                {
                    mainWindow.OpenRightFileFromScanCode(targetFile);
                }
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (flag == false)
            {
                Btn_OpenFile.IsEnabled = false;
                Btn_CommitCode.IsEnabled = true;
            }
            else
            {
                Btn_OpenFile.IsEnabled = true;
                Btn_CommitCode.IsEnabled = false;
            }
        }
    }
}
