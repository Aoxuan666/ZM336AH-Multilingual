using BlankApp1.ViewModels;
using Prism.Regions;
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

namespace BlankApp1.Views
{
    /// <summary>
    /// frmEditAxis.xaml 的交互逻辑
    /// </summary>
    public partial class frmEditAxis : HandyControl.Controls.Window
    {
        public frmEditAxis(Seprays.Model.AxisConfig axisConfig)
        {
            InitializeComponent();
            // 手动设置 DataContext
            this.DataContext = new frmEditAxisViewModel(axisConfig);
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {

            this.DialogResult = true;
        }
    }
}
