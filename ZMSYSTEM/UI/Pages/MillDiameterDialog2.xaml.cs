using Seprays.Model.Localization;
using System;
using System.Windows;
using System.Windows.Input;

namespace ZMSYSTEM.UI.Pages
{
    public partial class MillDiameterDialog2 : Window
    {
        public double? ResultDiameter { get; private set; }
        public bool IsConfirmed { get; private set; }

        public MillDiameterDialog2(double Dia)
        {
            InitializeComponent();
            // 初始化显示最多一位小数
            txtDia.Text = Dia.ToString("0.0");
        }

        /// <summary>键盘输入过滤：只允许数字和小数点</summary>
        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !char.IsDigit(e.Text[0]) && e.Text[0] != '.';
        }

        /// <summary>校验：最多1位小数</summary>
        private bool CheckMaxOneDecimal(double val)
        {
            // 乘以100取整，和原值*100对比
            double temp = val * 10;
            return Math.Abs(temp - Math.Round(temp, 0)) < 1e-6;
        }

        private void BtnConfirm_Click(object sender, RoutedEventArgs e)
        {
            txtTip.Visibility = Visibility.Collapsed;

            if (!double.TryParse(txtDia.Text.Trim(), out double Val) || Val < 0.8|| Val > 3.0)
            {
                txtTip.Text = Lang.T("档案铣刀直径输入无效，请输入大于0.3并且小于3.0、最多1位小数的数字");
                txtTip.Visibility = Visibility.Visible;
                txtDia.Focus();
                return;
            }
            if (!CheckMaxOneDecimal(Val))
            {
                txtTip.Text = Lang.T("档案铣刀直径输入无效，请输入大于0.3并且小于3.0、最多1位小数的数字");
                txtTip.Visibility = Visibility.Visible;
                txtDia.Focus();
                return;
            }

            ResultDiameter = Val;
            IsConfirmed = true;
            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            IsConfirmed = false;
            DialogResult = false;
            Close();
        }
    }
}