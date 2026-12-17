using Seprays.Model.Localization;
using System;
using System.Windows;
using System.Windows.Input;

namespace ZMSYSTEM.UI.Pages
{
    public partial class MillDiameterDialog : Window
    {
        public double? ResultLeftDiameter { get; private set; }
        public double? ResultRightDiameter { get; private set; }
        public bool IsConfirmed { get; private set; }

        public MillDiameterDialog(double leftDia, double rightDia)
        {
            InitializeComponent();
            // 初始化显示最多一位小数
            txtLeftDia.Text = leftDia.ToString("0.00");
            txtRightDia.Text = rightDia.ToString("0.00");
        }

        /// <summary>键盘输入过滤：只允许数字和小数点</summary>
        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !char.IsDigit(e.Text[0]) && e.Text[0] != '.';
        }

        /// <summary>校验：最多2位小数</summary>
        private bool CheckMaxOneDecimal(double val)
        {
            // 乘以100取整，和原值*100对比
            double temp = val * 100;
            return Math.Abs(temp - Math.Round(temp, 0)) < 1e-6;
        }

        private void BtnConfirm_Click(object sender, RoutedEventArgs e)
        {
            txtTip.Visibility = Visibility.Collapsed;

            if (!double.TryParse(txtLeftDia.Text.Trim(), out double leftVal) || leftVal <= 0)
            {
                txtTip.Text = Lang.T("左档案铣刀直径输入无效，请输入大于0、最多1位小数数字");
                txtTip.Visibility = Visibility.Visible;
                txtLeftDia.Focus();
                return;
            }
            if (!CheckMaxOneDecimal(leftVal))
            {
                txtTip.Text = Lang.T("左档案铣刀直径输入无效，请输入大于0、最多1位小数数字");
                txtTip.Visibility = Visibility.Visible;
                txtLeftDia.Focus();
                return;
            }

            if (!double.TryParse(txtRightDia.Text.Trim(), out double rightVal) || rightVal <= 0)
            {
                txtTip.Text = Lang.T("右档案铣刀直径输入无效，请输入大于0、最多1位小数数字");
                txtTip.Visibility = Visibility.Visible;
                txtRightDia.Focus();
                return;
            }
            if (!CheckMaxOneDecimal(rightVal))
            {
                txtTip.Text = Lang.T("右档案铣刀直径输入无效，请输入大于0、最多1位小数数字");
                txtTip.Visibility = Visibility.Visible;
                txtRightDia.Focus();
                return;
            }

            // 判断左右铣刀直径是否相等
            if (Math.Abs(leftVal - rightVal) > 1e-6)
            {
                txtTip.Text = Lang.F("修改后依然不匹配！左={0:F1}mm，右={1:F1}mm，请继续修改或点取消", leftVal, rightVal);
                txtTip.Visibility = Visibility.Visible;
                return;
            }

            ResultLeftDiameter = leftVal;
            ResultRightDiameter = rightVal;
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