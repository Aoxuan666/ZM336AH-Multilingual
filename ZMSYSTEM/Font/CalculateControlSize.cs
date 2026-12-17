using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace ZMSYSTEM.Font
{
    public static class CalculateControlSize
    {

        /// 输出控件的实际大小、文本大小和字体信息
        /// </summary>
        /// <param name="control">目标控件</param>
        /// <param name="outputToConsole">是否输出到控制台</param>
        /// <returns>信息字符串</returns>
        public static string PrintControlTextInfo(UIElement control, bool outputToConsole = true)
        {
            if (control == null)
            {
                var nullMsg = "目标控件为null，无法获取信息";
                if (outputToConsole) Console.WriteLine(nullMsg);
                return nullMsg;
            }

            // 获取控件实际渲染大小（必须在控件Loaded后调用）
            double controlActualWidth = control.RenderSize.Width;
            double controlActualHeight = control.RenderSize.Height;

            // 提取控件的文本内容
            string textContent = GetControlText(control);

            // 提取控件的字体属性
            (FontFamily fontFamily, double fontSize, FontWeight fontWeight, FontStyle fontStyle) = GetControlFontInfo(control);

            // 计算文本的实际渲染大小
            (double textWidth, double textHeight) = MeasureTextSize(textContent, fontFamily, fontSize, fontWeight, fontStyle);


            var infoBuilder = new System.Text.StringBuilder();
            infoBuilder.AppendLine($"===== 控件信息 [{control.GetType().Name}] =====");
            infoBuilder.AppendLine($"控件实际大小：宽 {controlActualWidth:F2}px，高 {controlActualHeight:F2}px");
            infoBuilder.AppendLine($"文本内容：{textContent ?? "无文本"}");
            infoBuilder.AppendLine($"字体信息：{fontFamily.Source} | 字号 {fontSize:F1}px | 字重 {fontWeight} | 样式 {fontStyle}");
            infoBuilder.AppendLine($"文本实际大小：宽 {textWidth:F2}px，高 {textHeight:F2}px");
            infoBuilder.AppendLine("======================================");

            string result = infoBuilder.ToString();


            if (outputToConsole)
            {
                Console.WriteLine(result);
            }

            return result;
        }
        #region 私有辅助方法
        /// <summary>
        /// 提取控件的文本内容
        /// </summary>
        private static string GetControlText(UIElement control)
        {
            if (control is TextBlock tb)
            {
                return tb.Text;
            }
            else if (control is Label lb)
            {
                return lb.Content?.ToString();
            }
            else if (control is Button btn)
            {
                return btn.Content?.ToString();
            }
            else if (control is TextBox textBox)
            {
                return textBox.Text;
            }
            else if (control is PasswordBox pb)
            {
                return new string('*', pb.Password.Length);
            }
            else
            {
                return control.ToString();
            }
        }

        /// <summary>
        /// 提取不同控件类型的字体属性
        /// </summary>
        private static (FontFamily, double, FontWeight, FontStyle) GetControlFontInfo(UIElement control)
        {
            // 初始化默认字体
            FontFamily fontFamily = SystemFonts.MessageFontFamily;
            double fontSize = SystemFonts.MessageFontSize;
            FontWeight fontWeight = SystemFonts.MessageFontWeight;
            FontStyle fontStyle = SystemFonts.MessageFontStyle;

            // 控件是Control类型（Button、TextBox、Label、ComboBox等）
            if (control is UserControl ctrl)
            {
                fontFamily = ctrl.FontFamily ?? fontFamily;
                fontSize = ctrl.FontSize > 0 ? ctrl.FontSize : fontSize;
                fontWeight = ctrl.FontWeight != FontWeights.Normal ? ctrl.FontWeight : fontWeight;
                fontStyle = ctrl.FontStyle != FontStyles.Normal ? ctrl.FontStyle : fontStyle;
            }
            // 控件是TextElement类型（TextBlock、Run等文本元素）
            else if (control is TextBlock textEle)
            {
                fontFamily = textEle.FontFamily ?? fontFamily;
                fontSize = textEle.FontSize > 0 ? textEle.FontSize : fontSize;
                fontWeight = textEle.FontWeight != FontWeights.Normal ? textEle.FontWeight : fontWeight;
                fontStyle = textEle.FontStyle != FontStyles.Normal ? textEle.FontStyle : fontStyle;
            }

            return (fontFamily, fontSize, fontWeight, fontStyle);
        }

        /// <summary>
        /// 测量文本的实际渲染大小
        /// </summary>
        private static (double width, double height) MeasureTextSize(string text, FontFamily fontFamily, double fontSize, FontWeight fontWeight, FontStyle fontStyle)
        {
            // 空文本返回0
            if (string.IsNullOrEmpty(text))
            {
                return (0, 0);
            }


            var formattedText = new FormattedText(
                text,
                System.Globalization.CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface(fontFamily, fontStyle, fontWeight, FontStretches.Normal),
                fontSize,
                Brushes.Black);

            return (formattedText.Width, formattedText.Height);
        }
        #endregion
    }
}
