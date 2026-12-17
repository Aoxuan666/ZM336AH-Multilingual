using Seprays.Model.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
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
    /// InfoWindow.xaml 的交互逻辑
    /// </summary>
    public partial class InfoWindow : Window
    {
        public InfoWindow(bool Result)
        {
            InitializeComponent();
            if(!Result)
            {
                this.Background = new SolidColorBrush(Colors.Red);
                Tb_Info.Text = Lang.T("Mark点设定失败！");
            }
            var timer = new System.Timers.Timer(500);
            timer.AutoReset = false;
            timer.Elapsed += OnTimedEvent;
            timer.Start();
        }
        public InfoWindow(string Result, Color colors)
        {
            InitializeComponent();

            this.Background = new SolidColorBrush(colors);
            Tb_Info.Text = Result;
            var timer = new System.Timers.Timer(500);
            timer.AutoReset = false;
            timer.Elapsed += OnTimedEvent;
            timer.Start();
        }
        private void OnTimedEvent(Object source, System.Timers.ElapsedEventArgs e)
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                this.Close();
            }));
        }
    }
}
