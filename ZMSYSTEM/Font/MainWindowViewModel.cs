using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace ZMSYSTEM.Font
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private FrameworkElement _view;
        private FontFamily fontFamily;
        private FontStyle fontStyle;
        private FontWeight fontWeight;
        private FontStretch fontStretch;
        private double Rate_W;
        private double Rate_H;
        public MainWindowViewModel(FrameworkElement view, FontFamily fontFamily, FontStyle fontStyle, FontWeight fontWeight, FontStretch fontStretch, string Content, double Rate_W, double Rate_H)
        {
            this._view = view;
            this.Rate_W = Rate_W;
            this.Rate_H = Rate_H;
            this.fontFamily = fontFamily;
            this.fontStyle = fontStyle;
            this.fontWeight = fontWeight;
            this.fontStretch = fontStretch;
            text1 = Content;

        }
        /// <summary>
        /// Measures the size of the text.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="fontFamily">The font family.</param>
        /// <param name="fontStyle">The font style.</param>
        /// <param name="fontWeight">The font weight.</param>
        /// <param name="fontStretch">The font stretch.</param>
        /// <param name="fontSize">Size of the font.</param>
        /// <returns></returns>
        private static Size MeasureTextSize(
            string text, FontFamily fontFamily,
            FontStyle fontStyle,
            FontWeight fontWeight,
            FontStretch fontStretch,
            double fontSize)
        {
            FormattedText ft = new FormattedText(text,
                                                 CultureInfo.CurrentCulture,
                                                 System.Windows.FlowDirection.LeftToRight,
                                                 new Typeface(fontFamily, fontStyle, fontWeight, fontStretch),
                                                 fontSize,
                                                 Brushes.Black, 1.0);
            return new Size(ft.Width, ft.Height);
        }


        /// <summary>
        /// Get the required height and width of the specified text. Uses Glyph's
        /// </summary>
        private static Size MeasureText(string text, FontFamily fontFamily,
            FontStyle fontStyle, FontWeight fontWeight,
            FontStretch fontStretch, double fontSize)
        {
            if (string.IsNullOrEmpty(text))
            {
                return new Size(0, fontSize);
            }
            Typeface typeface = new Typeface(fontFamily, fontStyle, fontWeight, fontStretch);
            GlyphTypeface glyphTypeface;


            if (!typeface.TryGetGlyphTypeface(out glyphTypeface))
            {
                return MeasureTextSize(text, fontFamily, fontStyle, fontWeight, fontStretch, fontSize);
            }


            double totalWidth = 0;
            double height = 0;


            for (int n = 0; n < text.Length; n++)
            {
                if (text[n] == '\n')
                    break;
                ushort glyphIndex;
                if (!glyphTypeface.CharacterToGlyphMap.TryGetValue(text[n], out glyphIndex))
                {
                    return MeasureTextSize(text, fontFamily, fontStyle, fontWeight, fontStretch, fontSize);
                }


                double width = glyphTypeface.AdvanceWidths[glyphIndex] * fontSize;


                double glyphHeight = glyphTypeface.AdvanceHeights[glyphIndex] * fontSize;


                if (glyphHeight > height)
                {
                    height = glyphHeight;
                }


                totalWidth += width;
            }


            return new Size(totalWidth, height);
        }

        private static int minFontSize = 8;
        private static int maxFontSize = 500;
        /// <summary>
        /// Limits the size of the control font.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="fontFamily">The font family.</param>
        /// <param name="fontStyle">The font style.</param>
        /// <param name="fontWeight">The font weight.</param>
        /// <param name="fontStretch">The font stretch.</param>
        private double GetFontSize(
            string text,
            FontFamily fontFamily,
            FontStyle fontStyle,
            FontWeight fontWeight,
            FontStretch fontStretch,
            double width, double height)
        {
            if (width <= 1 || height <= 1)
            {
                return 12;
            }
            for (int i = minFontSize; i <= maxFontSize; i++)
            {
                Size size = MeasureText(text, fontFamily, fontStyle,
                   fontWeight, fontStretch, i);
                if (width - 20 <= size.Width ||
                    height - 2 <= size.Height)
                {
                    return i;
                }
            }
            return maxFontSize;
        }
        private string text1 = "Hello World";
        public string Text1
        {
            get { return text1; }
            set { text1 = value; this.RaisePropertyChanged(nameof(Text1)); }
        }
        //private string text2 = "WPF";
        //public string Text2
        //{
        //    get { return text2; }
        //    set { text2 = value; this.RaisePropertyChanged(nameof(Text2)); }
        //}
        public double Text1FontSize
        {
            get
            {
                //名称 系列  样式 粗细 拉伸  实际宽度 比率  实际高度  比率
                return GetFontSize(this.Text1, fontFamily, fontStyle, fontWeight, fontStretch, this._view.ActualWidth * Rate_W, this._view.ActualHeight * Rate_H); ;
            }
        }
        //public double Text2FontSize
        //{
        //    get { return GetFontSize(this.Text2, this._view.FontFamily, this._view.FontStyle, this._view.FontWeight, this._view.FontStretch, this._view.ActualWidth, this._view.ActualHeight); }
        //}
        public event PropertyChangedEventHandler PropertyChanged;
        private void RaisePropertyChanged(string name)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
        internal void RaiseSizeChanged()
        {
            this.RaisePropertyChanged(nameof(Text1FontSize));
            //this.RaisePropertyChanged(nameof(Text2FontSize));
        }
    }
}
