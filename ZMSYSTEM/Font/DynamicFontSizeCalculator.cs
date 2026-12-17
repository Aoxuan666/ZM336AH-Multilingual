using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Threading;

namespace ZMSYSTEM.Font
{
    /// <summary>
    /// 动态字体大小计算工具类
    /// </summary>
    public static class DynamicFontSizeCalculator
    {
        private const int DefaultMinFontSize = 6;
        private const int DefaultMaxFontSize = 22;

        // 缓存MeasureText结果（键：文本+字体参数+字体大小+最大宽度）
        private static readonly Dictionary<string, Size> _textMeasureCache = new Dictionary<string, Size>();
        // 缓存CalculateMaxFontSize结果
        private static readonly Dictionary<string, double> _fontSizeCache = new Dictionary<string, double>();

        /// <summary>
        /// 测量文本渲染尺寸
        /// </summary>
        public static Size MeasureText(string text, FontFamily fontFamily, FontStyle fontStyle,
            FontWeight fontWeight, FontStretch fontStretch, double fontSize, double maxWidth = double.PositiveInfinity)
        {
            Console.WriteLine($"正在计算当前文本[{text}]大小, 传入的数据为" +
                $"fontFamily[{fontFamily}], fontStyle[{fontStyle}], fontWeight[{fontWeight}], " +
                $"fontStretch[{fontStretch}], fontSize[{fontSize}], maxWidth[{maxWidth}], ");

            text = text.Replace(" ", "\u00A0"); // 将普通空格替换为不换行空格，防止自动换行
            if (string.IsNullOrWhiteSpace(text) || fontFamily == null)
                return new Size(0, 0);

            // 生成缓存键
            string cacheKey = $"{text}_{fontFamily.Source}_{fontStyle}_{fontWeight}_{fontStretch}_{fontSize}_{maxWidth}";
            if (_textMeasureCache.TryGetValue(cacheKey, out var cachedSize))
            {
                return cachedSize;
            }

            try
            {
                // 构造函数初始化FormattedText
                FormattedText formattedText = new FormattedText(
                    text,
                    CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight,
                    new Typeface(fontFamily, fontStyle, fontWeight, fontStretch),
                    fontSize,
                    Brushes.Black);

                // 设置最大宽度，模拟TextBlock换行后的文本尺寸
                formattedText.MaxTextWidth = maxWidth;
                Size textSize = new Size(formattedText.Width, formattedText.Height);

                Console.WriteLine($"【当前文本[{text}], 字体尺寸为[{fontSize}], 测量宽为[{textSize.Width}], 测量高为[{textSize.Height}]】");
                // 缓存结果
                _textMeasureCache[cacheKey] = textSize;
                return textSize;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"【文本测量异常】：{ex.Message}");
                return new Size(0, 0);
            }
        }

        /// <summary>
        /// 计算适配的最大字体大小
        /// </summary>
        public static double CalculateMaxFontSize(string text, FontFamily fontFamily,
            FontStyle fontStyle, FontWeight fontWeight, FontStretch fontStretch,
            double availableWidth, double availableHeight,
            int minFontSize = DefaultMinFontSize, int maxFontSize = DefaultMaxFontSize,
            bool preferWrapOverShrink = true, double widthRatioThreshold = 0.3)
        {
            if (string.IsNullOrWhiteSpace(text) || fontFamily == null || availableWidth <= 0 || availableHeight <= 0)
                return minFontSize;

            // 生成缓存键
            string cacheKey = $"{text}_{fontFamily.Source}_{fontStyle}_{fontWeight}_{fontStretch}_{availableWidth}_{availableHeight}_{minFontSize}_{maxFontSize}_{preferWrapOverShrink}_{widthRatioThreshold}";
            if (_fontSizeCache.TryGetValue(cacheKey, out var cachedFontSize))
            {
                return cachedFontSize;
            }

            double bestFitSize = minFontSize;

            if (preferWrapOverShrink)
            {
                // 二分查找
                int left = minFontSize;
                int right = maxFontSize;
                while (left <= right)
                {
                    int mid = (left + right) / 2;
                    Size textSize = MeasureText(text, fontFamily, fontStyle, fontWeight, fontStretch, mid, availableWidth);

                    bool heightFit = textSize.Height <= availableHeight;
                    bool widthRatioFit = textSize.Width / availableWidth >= widthRatioThreshold || textSize.Width >= availableWidth;
                    //bool widthRatioFit = textSize.Width <= availableWidth;


                    if (heightFit && widthRatioFit)
                    {
                        bestFitSize = mid;
                        left = mid + 1; // 尝试更大的字体
                    }
                    else
                    {
                        right = mid - 1; // 缩小字体
                    }
                }
            }
            else
            {
                // 二分查找逻辑
                int left = minFontSize;
                int right = maxFontSize;
                while (left <= right)
                {
                    int mid = (left + right) / 2;
                    Size textSize = MeasureText(text, fontFamily, fontStyle, fontWeight, fontStretch, mid, availableWidth);

                    bool heightFit = textSize.Height <= availableHeight;
                    bool widthFit = textSize.Width <= availableWidth;
                    bool widthRatioFit = textSize.Width / availableWidth >= widthRatioThreshold || textSize.Width >= availableWidth;

                    if (widthFit && heightFit && widthRatioFit)
                    {
                        bestFitSize = mid;
                        left = mid + 1;
                    }
                    else
                    {
                        right = mid - 1;
                    }
                }
            }

            // 缓存结果
            _fontSizeCache[cacheKey] = bestFitSize;
            // 限制缓存大小，避免内存泄漏
            if (_fontSizeCache.Count > 1000)
            {
                _fontSizeCache.Clear();
                _textMeasureCache.Clear();
            }

            return bestFitSize;
        }

        /// <summary>
        /// 计算带内边距的可用尺寸
        /// </summary>
        public static AvailableSize GetAvailableSize(double actualWidth, double actualHeight,
            double paddingX = 20, double paddingY = 2, double scaleW = 1, double scaleH = 1)
        {
            double availableWidth = (actualWidth - paddingX) * scaleW;
            double availableHeight = (actualHeight - paddingY) * scaleH;
            return new AvailableSize(availableWidth, availableHeight);
        }

        /// <summary>
        /// 扣除控件的Padding和BorderThickness后的实际可用尺寸
        /// </summary>
        public static AvailableSize GetControlAvailableSize(FrameworkElement element, double extraPaddingX = 0, double extraPaddingY = 0)
        {
            string controlName = element?.Name ?? $"[{element?.GetType().Name ?? "未知控件"}]_{element?.GetHashCode() ?? 0}";

            if (element == null)
            {
                Console.WriteLine($"【控件尺寸计算】控件[{controlName}] - 控件为空，返回尺寸(0,0)");
                return new AvailableSize(0, 0);
            }

            // 强制触发控件的Measure/Arrange，确保布局完成
            ForceElementLayout(element);

            // 重新读取尺寸
            double actualWidth = element.ActualWidth;
            double actualHeight = element.ActualHeight;
            double desiredWidth = element.DesiredSize.Width;
            double desiredHeight = element.DesiredSize.Height;

            // 判断布局是否完成，未完成则延迟重试
            bool isLayoutCompleted = (actualWidth > 0 && actualHeight > 0) || (desiredWidth > 0 && desiredHeight > 0);
            if (!isLayoutCompleted)
            {
                Console.WriteLine($"【控件尺寸计算】控件[{controlName}] - 布局未完成 | ActualSize：({actualWidth:F2}, {actualHeight:F2}) | DesiredSize：({desiredWidth:F2}, {desiredHeight:F2}) | 等待布局稳定后重试");
                // 延迟50ms后再次尝试
                element.Dispatcher.Invoke(() =>
                {
                    ForceElementLayout(element);
                }, DispatcherPriority.Render);
                // 重新读取布局后的尺寸
                actualWidth = element.ActualWidth;
                actualHeight = element.ActualHeight;
                desiredWidth = element.DesiredSize.Width;
                desiredHeight = element.DesiredSize.Height;
            }

            // 优先使用布局完成后尺寸
            //double width = actualWidth > 0 ? actualWidth : (desiredWidth > 0 ? desiredWidth : 0);
            //double height = actualHeight > 0 ? actualHeight : (desiredHeight > 0 ? desiredHeight : 0);
            // 优先使用控件的显式宽度/高度
            double width = element.Width > 0 ? element.Width : (actualWidth > 0 ? actualWidth : desiredWidth);
            double height = element.Height > 0 ? element.Height : (actualHeight > 0 ? actualHeight : desiredHeight);

            // Console.WriteLine($"【控件原始尺寸】控件[{controlName}] | 控件自身实际使用尺寸：({width:F2}, {height:F2}) - ActualSize：({actualWidth:F2}, {actualHeight:F2}) | DesiredSize：({desiredWidth:F2}, {desiredHeight:F2})");

            // 尺寸仍为0时，使用最小值
            double minWidth = 20; // 控件最小宽度
            double minHeight = 20; // 控件最小高度
            width = width > 0 ? Math.Max(width, minWidth) : minWidth;
            height = height > 0 ? Math.Max(height, minHeight) : minHeight;

            // 扣除Padding/Border
            double paddingLeft = 0, paddingRight = 0, paddingTop = 0, paddingBottom = 0;
            double borderLeft = 0, borderRight = 0, borderTop = 0, borderBottom = 0;

            if (element is System.Windows.Controls.Control control)
            {
                paddingLeft = control.Padding.Left;
                paddingRight = control.Padding.Right;
                paddingTop = control.Padding.Top;
                paddingBottom = control.Padding.Bottom;

                borderLeft = control.BorderThickness.Left;
                borderRight = control.BorderThickness.Right;
                borderTop = control.BorderThickness.Top;
                borderBottom = control.BorderThickness.Bottom;

                width -= paddingLeft + paddingRight + borderLeft + borderRight;
                height -= paddingTop + paddingBottom + borderTop + borderBottom;
            }
            else if (element is TextBlock textBlock)
            {
                paddingLeft = textBlock.Padding.Left;
                paddingRight = textBlock.Padding.Right;
                paddingTop = textBlock.Padding.Top;
                paddingBottom = textBlock.Padding.Bottom;

                width -= paddingLeft + paddingRight;
                height -= paddingTop + paddingBottom;
                Console.WriteLine($"【当前TEXBLOCK控件文本】[{textBlock.Text}] - 控件自身实际使用尺寸：({width:F2}, {height:F2}) 【控件名】[{controlName}] |  - ActualSize：({actualWidth:F2}, {actualHeight:F2}) | DesiredSize：({desiredWidth:F2}, {desiredHeight:F2})");

            }
            else if (element is Button button)
            {
                if (button.Padding == default)
                {
                    width -= 8;
                    height -= 4;
                }
                else
                {
                    paddingLeft = button.Padding.Left;
                    paddingRight = button.Padding.Right;
                    paddingTop = button.Padding.Top;
                    paddingBottom = button.Padding.Bottom;

                    borderLeft = button.BorderThickness.Left;
                    borderRight = button.BorderThickness.Right;
                    borderTop = button.BorderThickness.Top;
                    borderBottom = button.BorderThickness.Bottom;

                    width -= paddingLeft + paddingRight + borderLeft + borderRight;
                    height -= paddingTop + paddingBottom + borderTop + borderBottom;
                }
            }
            else if (element is CheckBox)
            {
                minHeight = 20;
                height = Math.Max(height, minHeight);
            }

            // 扣除额外内边距
            width -= extraPaddingX;
            height -= extraPaddingY;

            // 扣除后尺寸为负后的最小值
            width = Math.Max(width, 20);
            height = Math.Max(height, 15);

            Console.WriteLine($"【控件可用尺寸】控件[{controlName}] | 最终可用尺寸：({width:F2}, {height:F2}) - 扣除Padding/Border（Border：{borderLeft + borderRight:F2}/{borderTop + borderBottom:F2} | Padding：{paddingLeft + paddingRight:F2}/{paddingTop + paddingBottom:F2}） | 额外内边距：({extraPaddingX:F2}, {extraPaddingY:F2})");

            return new AvailableSize(width, height);
        }

        // 强制触发控件的Measure/Arrange
        private static void ForceElementLayout(FrameworkElement element)
        {
            if (element == null || element.IsMeasureValid && element.IsArrangeValid)
                return;

            string controlName = element.Name ?? $"[{element.GetType().Name}]_{element.GetHashCode()}";
            Console.WriteLine($"【强制触发布局】控件[{controlName}] - 触发Measure/Arrange");

            // 触发Measure（测量控件所需尺寸）
            element.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            // 触发Arrange（排列控件到实际尺寸）
            element.Arrange(new Rect(0, 0, element.DesiredSize.Width, element.DesiredSize.Height));
            // 强制更新布局
            element.UpdateLayout();
        }

        /// <summary>
        /// 清空缓存
        /// </summary>
        public static void ClearCache()
        {
            lock (_textMeasureCache)
            {
                _textMeasureCache.Clear();
                _fontSizeCache.Clear();
            }
        }
    }
}