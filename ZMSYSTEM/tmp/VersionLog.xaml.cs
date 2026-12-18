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
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;

 
namespace ZMSYSTEM.UI
{
    /// <summary>
    /// Window1.xaml 的交互逻辑
    /// </summary>
    public partial class VersionLog : Window
    {
      private int LangIndex=0;
        public VersionLog(int langindex)
        {
            InitializeComponent();
            LangIndex = langindex;
            LoadChangeLog(LangIndex);
        }
        private void LoadChangeLog(int langIndex)
        {
            string filePath = ""; // 
            if (langIndex < 0)
            {
                LogInfo.Text = Lang.T("没有版本日志");
                return;
            }
            if (langIndex==0)
             filePath = Path.Combine(Environment.CurrentDirectory, "Config", "Version_Log(zh-CN).txt");
            else
                filePath = Path.Combine(Environment.CurrentDirectory, "Config", "Version_Log(en).txt");
            if (!File.Exists(filePath))
            {
                LogInfo.Text = Lang.T("没有版本日志");
                return;
            }

            try
            {
                string content = File.ReadAllText(filePath);
                LogInfo.Text= content;  
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Version Log File Fail：" + ex.Message);
            }
        }
    }
}
