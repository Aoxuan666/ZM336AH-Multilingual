using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;


namespace ZMSYSTEM.UI
{
    /// <summary>
    /// DeleteWindow.xaml 的交互逻辑
    /// </summary>
    public partial class DeleteWindow : Window
    {
        public delegate void RefreshDeleteHandler();
        public event RefreshDeleteHandler RefreshDeleteFun;

        public DeleteWindow()
        {
            InitializeComponent();
        }

        private void Btn_Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Btn_Ok_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    if (!(bool)Cb_All.IsChecked)
                    {
                        for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                        {
                            if (Convert.ToInt32(global.leftParameter.dt.Rows[i][0]) >= Convert.ToInt32(Tb_Start.Text) &&
                                Convert.ToInt32(global.leftParameter.dt.Rows[i][0]) <= Convert.ToInt32(Tb_End.Text))
                            {
                                global.leftParameter.dt.Rows.RemoveAt(i);
                            }
                        }
                        for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                        {
                            global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                        }
                    }
                    else
                    {
                        for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                        {
                            global.leftParameter.dt.Rows.RemoveAt(i);
                        }
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    if (!(bool)Cb_All.IsChecked)
                    {
                        for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                        {
                            if (Convert.ToInt32(global.rightParameter.dt.Rows[i][0]) >= Convert.ToInt32(Tb_Start.Text) &&
                                Convert.ToInt32(global.rightParameter.dt.Rows[i][0]) <= Convert.ToInt32(Tb_End.Text))
                            {
                                global.rightParameter.dt.Rows.RemoveAt(i);
                                i--;
                            }
                        }
                        for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                        {
                            global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                        }
                    }
                    else
                    {
                        for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                        {
                            global.rightParameter.dt.Rows.RemoveAt(i);
                            i--;
                        }
                    }
                }
            }
            catch
            { }
            RefreshDeleteFun();
            this.Close();
        }

        [DllImport("kernel32.dll")]
        private static extern bool SetProcessWorkingSetSize(IntPtr process, int minSize, int maxSize);
        private void Window_Closed(object sender, EventArgs e)
        {
            FlushMemory();
        }
        private static void FlushMemory()
        {
           GC.Collect();
            GC.WaitForPendingFinalizers();
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                SetProcessWorkingSetSize(Process.GetCurrentProcess().Handle, -1, -1);
            }
        }

        private void Cb_All_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_Start.Text = "1";
                if (global.CurrPlat.PlatName == 1)
                    Tb_End.Text = global.leftParameter.dt.Rows.Count.ToString();
                if (global.CurrPlat.PlatName == 2)
                    Tb_End.Text = global.rightParameter.dt.Rows.Count.ToString();
            }
            catch
            { }
        }

        private void Tb_Start_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var textBox = sender as TextBox;
            //这是对中文值的判断
            if (textBox == null) return;
            //if (Regex.IsMatch(textBox.Text, @"[\u4e00-\u9fbb]+$"))
            //{
            //textBox.Text = "";
            //   e.Handled = true;
            //  return;
            //}
            //匹配只能输入一个小数点的浮点数
            Regex numbeRegex = new Regex("^[0-9]*$");
            //Regex numbeRegex = new Regex("^[.][0-9]+$|^[0-9]*[.]{0,1}[0-9]*$");
            e.Handled =
                    !numbeRegex.IsMatch(
                        textBox.Text.Insert(
                            textBox.SelectionStart, e.Text));
            textBox.Text = textBox.Text.Trim();
        }

        private void Tb_End_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var textBox = sender as TextBox;
            //这是对中文值的判断
            if (textBox == null) return;
            //if (Regex.IsMatch(textBox.Text, @"[\u4e00-\u9fbb]+$"))
            //{
            //textBox.Text = "";
            //   e.Handled = true;
            //  return;
            //}
            //匹配只能输入一个小数点的浮点数
            Regex numbeRegex = new Regex("^[0-9]*$");
            //Regex numbeRegex = new Regex("^[.][0-9]+$|^[0-9]*[.]{0,1}[0-9]*$");
            e.Handled =
                    !numbeRegex.IsMatch(
                        textBox.Text.Insert(
                            textBox.SelectionStart, e.Text));
            textBox.Text = textBox.Text.Trim();
        }
    }
}
