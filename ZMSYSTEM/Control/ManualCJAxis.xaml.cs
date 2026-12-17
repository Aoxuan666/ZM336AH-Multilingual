using Seprays.Core;
using Seprays.Cutting;
using Seprays.Model;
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

namespace ZMSYSTEM.Control
{
    /// <summary>
    /// ManualCJAxis.xaml 的交互逻辑
    /// </summary>
    public partial class ManualCJAxis : Window
    {
       
        public ManualCJAxis()
        {

            InitializeComponent();
        }
        private void Btn_GoClampPos_Click(object sender, RoutedEventArgs e)  
        {
            int err = 0;

            Btn_GoClampPos.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            Btn_GoLoosenPos.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Task task = new Task(() =>
            {

                bool ret = global.palletize.CJClampPos(global.leftParameter.clampPosTranCJ, ref err);
                if (!ret)
                {
                    string msg = Lang.T("夹爪轴异常！\r\n异常信息:") + Common.Common.GetErrDescription(err);
                    Common.Common.ShowMessageBox(msg);
                }


            });
            task.Start();
        }

        private void Btn_GoLoosenPos_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;

            Btn_GoLoosenPos.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));

            Btn_GoClampPos.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Task task = new Task(() =>
            {

                bool ret = global.palletize.CJClampPos(global.leftParameter.loosenPosTranCJ, ref err);
                if (!ret)
                {
                    string msg = Lang.T("夹爪轴异常！\r\n异常信息:") + Common.Common.GetErrDescription(err);
                    Common.Common.ShowMessageBox(msg);
                }

            });
            task.Start();
        }

        private void Btn_ManualCJAxisOK_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }
    }
}
