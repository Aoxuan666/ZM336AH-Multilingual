using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace ZMSYSTEM.UI
{
    /// <summary>
    /// MarkStatusWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MarkStatusWindow : Window
    {
        private DispatcherTimer dpTimer; //在UI线程中，当UI线程暂停时，dpTimer也会中断。
        int CT = 0;
        public MarkStatusWindow()
        {
            InitializeComponent();
            dpTimer = new DispatcherTimer();
            dpTimer.Interval = TimeSpan.FromMilliseconds(1);
            dpTimer.Tick += Dptimer_Tick;
            dpTimer.Start();
        }

        private void Dptimer_Tick(object sender, EventArgs e)
        {
            CT += 1;
            progressBar.Value = CT;
            if (CT >= 10)
            {
                dpTimer.Stop();
                this.Close();
            }
        }
    }
}
