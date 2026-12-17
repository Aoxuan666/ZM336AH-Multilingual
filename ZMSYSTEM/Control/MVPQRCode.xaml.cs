using Seprays.Apparatus.Enum;
using Seprays.Apparatus.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ZMSYSTEM.Control
{
    /// <summary>
    /// MVPQRCode.xaml 的交互逻辑
    /// </summary>
    public partial class MVPQRCode : UserControl
    {
        private QRModel _model = new QRModel();

        public MVPQRCode( )
        {
            InitializeComponent();
        }
        public void Init (QRModel model )
        {
            _model = model;
            Tb_CodeMaxWidth.Text = model.CodeMaxWidth.ToString();
            Tb_DecodeNum.Text = model.DecodeNum.ToString();
            Cb_Polarity.SelectedIndex = (int)model.SignPolarity;
        }

        private void Cb_Polarity_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if(Cb_Polarity.Focusable )
            {
                _model.SignPolarity = (PolarityType)Cb_Polarity.SelectedIndex;
            }
        }

        private void Tb_DecodeNum_TextChanged(object sender, TextChangedEventArgs e)
        {
            if(Tb_DecodeNum.Focusable)
            {
                try
                {
                    _model.DecodeNum = Convert.ToInt32(Tb_DecodeNum.Text);
                }
                catch
                {

                }
            }
        }

        private void Tb_CodeMaxWidth_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (Tb_CodeMaxWidth.Focusable)
            {
                try
                {
                    _model.CodeMaxWidth = Convert.ToInt32(Tb_CodeMaxWidth.Text);
                }
                catch
                {

                }
            }
        }
    }
}
