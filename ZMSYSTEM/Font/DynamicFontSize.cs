using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Documents;
using System.Windows.Threading;

namespace ZMSYSTEM.Font
{
    /// <summary>
    /// 动态字体大小附加属性
    /// </summary>
    public static class DynamicFontSize
    {
        #region 附加属性定义
        public static readonly DependencyProperty EnableDynamicFontProperty =
            DependencyProperty.RegisterAttached(
                "EnableDynamicFont",
                typeof(bool),
                typeof(DynamicFontSize),
                new PropertyMetadata(false, OnEnableDynamicFontChanged));

        // 控件扣除的额外内边距
        public static readonly DependencyProperty PaddingXProperty =
            DependencyProperty.RegisterAttached(
                "PaddingX",
                typeof(double),
                typeof(DynamicFontSize),
                new PropertyMetadata(1.5, OnPropertyChanged));

        // 控件扣除的额外内边距
        public static readonly DependencyProperty PaddingYProperty =
            DependencyProperty.RegisterAttached(
                "PaddingY",
                typeof(double),
                typeof(DynamicFontSize),
                new PropertyMetadata(0.5, OnPropertyChanged));

        public static readonly DependencyProperty MinFontSizeProperty =
            DependencyProperty.RegisterAttached(
                "MinFontSize",
                typeof(int),
                typeof(DynamicFontSize),
                new PropertyMetadata(8, OnPropertyChanged));

        public static readonly DependencyProperty MaxFontSizeProperty =
            DependencyProperty.RegisterAttached(
                "MaxFontSize",
                typeof(int),
                typeof(DynamicFontSize),
                new PropertyMetadata(22, OnPropertyChanged));

        public static readonly DependencyProperty CheckBoxWidthProperty =
            DependencyProperty.RegisterAttached(
                "CheckBoxWidth",
                typeof(double),
                typeof(DynamicFontSize),
                new PropertyMetadata(16.0, OnPropertyChanged));

        #endregion

        #region 换行配置附加属性
        public static readonly DependencyProperty EnableTextWrappingProperty =
            DependencyProperty.RegisterAttached(
                "EnableTextWrapping",
                typeof(bool),
                typeof(DynamicFontSize),
                new PropertyMetadata(true, OnPropertyChanged));

        public static void SetEnableTextWrapping(DependencyObject obj, bool value)
        {
            obj.SetValue(EnableTextWrappingProperty, value);
        }

        public static bool GetEnableTextWrapping(DependencyObject obj)
        {
            return (bool)obj.GetValue(EnableTextWrappingProperty);
        }
        #endregion

        #region 优先换行配置附加属性
        public static readonly DependencyProperty PreferWrapOverShrinkProperty =
            DependencyProperty.RegisterAttached(
                "PreferWrapOverShrink",
                typeof(bool),
                typeof(DynamicFontSize),
                new PropertyMetadata(true, OnPropertyChanged));

        public static void SetPreferWrapOverShrink(DependencyObject obj, bool value)
        {
            obj.SetValue(PreferWrapOverShrinkProperty, value);
        }

        public static bool GetPreferWrapOverShrink(DependencyObject obj)
        {
            return (bool)obj.GetValue(PreferWrapOverShrinkProperty);
        }
        #endregion

        #region 附加属性Get/Set方法
        public static void SetEnableDynamicFont(DependencyObject obj, bool value)
        {
            obj.SetValue(EnableDynamicFontProperty, value);
        }

        public static bool GetEnableDynamicFont(DependencyObject obj)
        {
            return (bool)obj.GetValue(EnableDynamicFontProperty);
        }

        public static void SetPaddingX(DependencyObject obj, double value)
        {
            obj.SetValue(PaddingXProperty, value);
        }

        public static double GetPaddingX(DependencyObject obj)
        {
            return (double)obj.GetValue(PaddingXProperty);
        }

        public static void SetPaddingY(DependencyObject obj, double value)
        {
            obj.SetValue(PaddingYProperty, value);
        }

        public static double GetPaddingY(DependencyObject obj)
        {
            return (double)obj.GetValue(PaddingYProperty);
        }

        public static void SetMinFontSize(DependencyObject obj, int value)
        {
            obj.SetValue(MinFontSizeProperty, value);
        }

        public static int GetMinFontSize(DependencyObject obj)
        {
            return (int)obj.GetValue(MinFontSizeProperty);
        }

        public static void SetMaxFontSize(DependencyObject obj, int value)
        {
            obj.SetValue(MaxFontSizeProperty, value);
        }

        public static int GetMaxFontSize(DependencyObject obj)
        {
            return (int)obj.GetValue(MaxFontSizeProperty);
        }

        public static void SetCheckBoxWidth(DependencyObject obj, double value)
        {
            obj.SetValue(CheckBoxWidthProperty, value);
        }

        public static double GetCheckBoxWidth(DependencyObject obj)
        {
            return (double)obj.GetValue(CheckBoxWidthProperty);
        }
        #endregion

        #region 属性变更回调
        private static void OnEnableDynamicFontChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            FrameworkElement element = d as FrameworkElement;
            if (element == null)
                return;

            bool isEnabled = (bool)e.NewValue;

            if (element is TextBlock)
            {
                HandleTextBlock((TextBlock)element, isEnabled);
            }
            else if (element is Label)
            {
                HandleLabel((Label)element, isEnabled);
            }
            else if (element is CheckBox)
            {
                HandleCheckBox((CheckBox)element, isEnabled);
            }
            else if (element is Button)
            {
                HandleButton((Button)element, isEnabled);
            }
        }

        private static void OnPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            FrameworkElement element = d as FrameworkElement;
            if (element == null || !GetEnableDynamicFont(element))
                return;

            // 防抖执行，避免高频触发
            VisualTreeHelperEx.Debounce(element, () =>
            {
                if (element is TextBlock)
                {
                    UpdateFontSize((TextBlock)element);
                }
                else if (element is Label)
                {
                    UpdateFontSize((Label)element);
                }
                else if (element is CheckBox)
                {
                    UpdateCheckBoxFontSize((CheckBox)element);
                }
                else if (element is Button)
                {
                    UpdateButtonFontSize((Button)element);
                }
            }, 50);
        }
        #endregion

        #region 控件专属处理
        private static void HandleTextBlock(TextBlock textBlock, bool isEnabled)
        {
            if (isEnabled)
            {
                textBlock.SizeChanged += TextBlock_SizeChanged;
                RegisterDependencyPropertyChange(textBlock, TextBlock.TextProperty, TextBlock_TextChanged);
                RegisterFontPropertyChanges(textBlock);
                // 布局更新后再计算
                textBlock.LayoutUpdated += TextBlock_LayoutUpdated;
                // 延迟执行首次计算
                VisualTreeHelperEx.ExecuteWhenLoaded(textBlock, () =>
                {
                    VisualTreeHelperEx.Debounce(textBlock, () => UpdateFontSize(textBlock), 100);
                });
            }
            else
            {
                textBlock.SizeChanged -= TextBlock_SizeChanged;
                textBlock.LayoutUpdated -= TextBlock_LayoutUpdated;
                UnregisterDependencyPropertyChange(textBlock, TextBlock.TextProperty, TextBlock_TextChanged);
                UnregisterFontPropertyChanges(textBlock);
            }
        }

        private static void HandleLabel(Label label, bool isEnabled)
        {
            if (isEnabled)
            {
                label.SizeChanged += Label_SizeChanged;
                RegisterDependencyPropertyChange(label, Label.ContentProperty, Label_ContentChanged);
                RegisterFontPropertyChanges(label);
                label.LayoutUpdated += Label_LayoutUpdated;
                VisualTreeHelperEx.ExecuteWhenLoaded(label, () =>
                {
                    VisualTreeHelperEx.Debounce(label, () => UpdateFontSize(label), 100);
                });
            }
            else
            {
                label.SizeChanged -= Label_SizeChanged;
                label.LayoutUpdated -= Label_LayoutUpdated;
                UnregisterDependencyPropertyChange(label, Label.ContentProperty, Label_ContentChanged);
                UnregisterFontPropertyChanges(label);
            }
        }

        private static void HandleCheckBox(CheckBox checkBox, bool isEnabled)
        {
            if (isEnabled)
            {
                checkBox.SizeChanged += CheckBox_SizeChanged;
                RegisterDependencyPropertyChange(checkBox, CheckBox.ContentProperty, CheckBox_ContentChanged);
                checkBox.LayoutUpdated += CheckBox_LayoutUpdated;
                VisualTreeHelperEx.ExecuteWhenLoaded(checkBox, delegate ()
                {
                    InitCheckBoxTextBlock(checkBox);
                });
            }
            else
            {
                checkBox.SizeChanged -= CheckBox_SizeChanged;
                checkBox.LayoutUpdated -= CheckBox_LayoutUpdated;
                UnregisterDependencyPropertyChange(checkBox, CheckBox.ContentProperty, CheckBox_ContentChanged);
                TextBlock textBlock = VisualTreeHelperEx.FindChild<TextBlock>(checkBox);
                if (textBlock != null)
                {
                    SetEnableDynamicFont(textBlock, false);
                }
            }
        }

        private static void HandleButton(Button button, bool isEnabled)
        {
            if (isEnabled)
            {
                button.SizeChanged += Button_SizeChanged;
                RegisterDependencyPropertyChange(button, Button.ContentProperty, Button_ContentChanged);
                button.LayoutUpdated += Button_LayoutUpdated;
                VisualTreeHelperEx.ExecuteWhenLoaded(button, delegate ()
                {
                    InitButtonTextBlock(button);
                });
            }
            else
            {
                button.SizeChanged -= Button_SizeChanged;
                button.LayoutUpdated -= Button_LayoutUpdated;
                UnregisterDependencyPropertyChange(button, Button.ContentProperty, Button_ContentChanged);
                TextBlock textBlock = VisualTreeHelperEx.FindChild<TextBlock>(button);
                if (textBlock != null)
                {
                    SetEnableDynamicFont(textBlock, false);
                }
            }
        }
        #endregion

        #region 事件处理
        private static void TextBlock_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            TextBlock textBlock = sender as TextBlock;
            if (textBlock != null)
            {
                // 防抖执行
                VisualTreeHelperEx.Debounce(textBlock, () => UpdateFontSize(textBlock));
            }
        }

        private static void TextBlock_TextChanged(object sender, EventArgs e)
        {
            TextBlock textBlock = sender as TextBlock;
            if (textBlock != null)
            {
                VisualTreeHelperEx.Debounce(textBlock, () => UpdateFontSize(textBlock));
            }
        }

        private static void TextBlock_LayoutUpdated(object sender, EventArgs e)
        {
            TextBlock textBlock = sender as TextBlock;
            if (textBlock != null && textBlock.IsLoaded)
            {
                string controlName = textBlock.Name ?? $"[TextBlock]_{textBlock.GetHashCode()}";
                Console.WriteLine($"【LayoutUpdated】控件[{controlName}] - 布局更新，等待Render优先级后计算字体");

                // 确保布局完成
                textBlock.Dispatcher.Invoke(() =>
                {
                    VisualTreeHelperEx.Debounce(textBlock, () => UpdateFontSize(textBlock), 200); // 延迟200ms，等待布局完成
                }, DispatcherPriority.Render);
            }
        }

        private static void Label_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            Label label = sender as Label;
            if (label != null)
            {
                VisualTreeHelperEx.Debounce(label, () => UpdateFontSize(label));
            }
        }

        private static void Label_ContentChanged(object sender, EventArgs e)
        {
            Label label = sender as Label;
            if (label != null)
            {
                VisualTreeHelperEx.Debounce(label, () => UpdateFontSize(label));
            }
        }

        private static void Label_LayoutUpdated(object sender, EventArgs e)
        {
            Label label = sender as Label;
            if (label != null && label.IsLoaded)
            {
                string controlName = label.Name ?? $"[Label]_{label.GetHashCode()}";
                Console.WriteLine($"【LayoutUpdated】控件[{controlName}] - 布局更新，等待Render优先级后计算字体");

                label.Dispatcher.Invoke(() =>
                {
                    VisualTreeHelperEx.Debounce(label, () => UpdateFontSize(label), 200);
                }, DispatcherPriority.Render);
            }
        }

        private static void CheckBox_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;
            if (checkBox != null)
            {
                VisualTreeHelperEx.Debounce(checkBox, () => UpdateCheckBoxFontSize(checkBox));
            }
        }

        private static void CheckBox_ContentChanged(object sender, EventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;
            if (checkBox != null)
            {
                VisualTreeHelperEx.Debounce(checkBox, () => UpdateCheckBoxFontSize(checkBox));
            }
        }

        private static void CheckBox_LayoutUpdated(object sender, EventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;
            if (checkBox != null && checkBox.IsLoaded)
            {
                string controlName = checkBox.Name ?? $"[CheckBox]_{checkBox.GetHashCode()}";
                Console.WriteLine($"【LayoutUpdated】控件[{controlName}] - 布局更新，等待Render优先级后计算字体");

                checkBox.Dispatcher.Invoke(() =>
                {
                    VisualTreeHelperEx.Debounce(checkBox, () => UpdateCheckBoxFontSize(checkBox), 200);
                }, DispatcherPriority.Render);
            }
        }

        private static void InitCheckBoxTextBlock(CheckBox checkBox)
        {
            TextBlock textBlock = VisualTreeHelperEx.FindChild<TextBlock>(checkBox);
            if (textBlock == null)
                return;

            SetEnableDynamicFont(textBlock, true);
            SetPaddingX(textBlock, 0);
            SetPaddingY(textBlock, 0);
            SetMinFontSize(textBlock, GetMinFontSize(checkBox));
            SetMaxFontSize(textBlock, GetMaxFontSize(checkBox));
            if (GetPreferWrapOverShrink(checkBox))
            {
                SetPreferWrapOverShrink(textBlock, true);
            }

            VisualTreeHelperEx.Debounce(checkBox, () => UpdateCheckBoxTextBlockSize(checkBox, textBlock), 200);
        }

        private static void UpdateCheckBoxTextBlockSize(CheckBox checkBox, TextBlock textBlock)
        {
            if (checkBox == null || textBlock == null)
                return;

            AvailableSize controlSize = DynamicFontSizeCalculator.GetControlAvailableSize(checkBox);
            double checkBoxWidth = GetCheckBoxWidth(checkBox);
            double textAvailableWidth = Math.Max(0, controlSize.Width - checkBoxWidth);
            double textAvailableHeight = Math.Max(0, controlSize.Height);

            textBlock.MaxWidth = textAvailableWidth;
            textBlock.MaxHeight = textAvailableHeight;
            textBlock.Width = Double.NaN;
            textBlock.Height = Double.NaN;
            textBlock.HorizontalAlignment = HorizontalAlignment.Stretch;
            textBlock.VerticalAlignment = VerticalAlignment.Stretch;
            textBlock.TextWrapping = TextWrapping.Wrap;
            textBlock.TextTrimming = TextTrimming.CharacterEllipsis;

            textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            textBlock.Arrange(new Rect(textBlock.DesiredSize));
            textBlock.UpdateLayout();

            UpdateCheckBoxTextBlockFontSize(textBlock, textAvailableWidth, textAvailableHeight);
        }

        private static void UpdateCheckBoxTextBlockFontSize(TextBlock textBlock, double availableWidth, double availableHeight)
        {
            if (textBlock == null || !GetEnableDynamicFont(textBlock))
                return;

            try
            {
                // UI线程提取参数
                string text = textBlock.Text;
                int minFont = GetMinFontSize(textBlock);
                int maxFont = GetMaxFontSize(textBlock);
                bool preferWrap = GetPreferWrapOverShrink(textBlock);

                FontFamily fontFamily = textBlock.FontFamily;
                FontStyle fontStyle = textBlock.FontStyle;
                FontWeight fontWeight = textBlock.FontWeight;
                FontStretch fontStretch = textBlock.FontStretch;

                if (string.IsNullOrWhiteSpace(text) || fontFamily == null)
                    return;

                Task.Run(() =>
                {
                    double fontSize = DynamicFontSizeCalculator.CalculateMaxFontSize(
                        text,
                        fontFamily,
                        fontStyle,
                        fontWeight,
                        fontStretch,
                        availableWidth,
                        availableHeight,
                        minFont,
                        maxFont,
                        preferWrap);

                    // 回到UI线程更新
                    textBlock.Dispatcher.Invoke(() =>
                    {
                        textBlock.FontSize = fontSize;
                    });
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"更新CheckBox TextBlock字体失败：{ex.Message}");
            }
        }

        private static void UpdateCheckBoxFontSize(CheckBox checkBox)
        {
            TextBlock textBlock = VisualTreeHelperEx.FindChild<TextBlock>(checkBox);
            if (textBlock != null)
            {
                VisualTreeHelperEx.Debounce(checkBox, () => UpdateCheckBoxTextBlockSize(checkBox, textBlock));
            }
        }

        private static void Button_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
            {
                VisualTreeHelperEx.Debounce(button, () => UpdateButtonFontSize(button));
            }
        }

        private static void Button_ContentChanged(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
            {
                VisualTreeHelperEx.Debounce(button, () => UpdateButtonFontSize(button));
            }
        }

        private static void Button_LayoutUpdated(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button != null && button.IsLoaded)
            {
                string controlName = button.Name ?? $"[Button]_{button.GetHashCode()}";
                Console.WriteLine($"【LayoutUpdated】控件[{controlName}] - 布局更新，等待Render优先级后计算字体");

                button.Dispatcher.Invoke(() =>
                {
                    VisualTreeHelperEx.Debounce(button, () => UpdateButtonFontSize(button), 200);
                }, DispatcherPriority.Render);
            }
        }

        private static void InitButtonTextBlock(Button button)
        {
            TextBlock textBlock = VisualTreeHelperEx.FindChild<TextBlock>(button);
            if (textBlock == null)
                return;

            SetEnableDynamicFont(textBlock, true);
            SetPaddingX(textBlock, 0);
            SetPaddingY(textBlock, 0);
            SetMinFontSize(textBlock, GetMinFontSize(button));
            SetMaxFontSize(textBlock, GetMaxFontSize(button));

            textBlock.HorizontalAlignment = HorizontalAlignment.Center;
            textBlock.VerticalAlignment = VerticalAlignment.Center;
            textBlock.TextWrapping = GetEnableTextWrapping(button) ? TextWrapping.Wrap : TextWrapping.NoWrap;
            textBlock.TextTrimming = TextTrimming.CharacterEllipsis;
            SetPreferWrapOverShrink(textBlock, GetPreferWrapOverShrink(button));

            VisualTreeHelperEx.Debounce(button, () => UpdateButtonTextBlockSize(button, textBlock), 100);
        }

        private static void UpdateButtonTextBlockSize(Button button, TextBlock textBlock)
        {
            if (button == null || textBlock == null)
                return;

            AvailableSize controlSize = DynamicFontSizeCalculator.GetControlAvailableSize(button);
            double availableWidth = Math.Max(0, controlSize.Width);
            double availableHeight = Math.Max(0, controlSize.Height);

            textBlock.MaxWidth = availableWidth;
            textBlock.MaxHeight = availableHeight;
            textBlock.Height = Double.NaN;
            textBlock.VerticalAlignment = VerticalAlignment.Stretch;
            textBlock.HorizontalAlignment = HorizontalAlignment.Stretch;

            AvailableSize textBlockSize = DynamicFontSizeCalculator.GetControlAvailableSize(
                textBlock, GetPaddingX(button), GetPaddingY(button));

            VisualTreeHelperEx.Debounce(button, () => UpdateFontSize(textBlock));
        }

        private static void UpdateButtonFontSize(Button button)
        {
            TextBlock textBlock = VisualTreeHelperEx.FindChild<TextBlock>(button);
            if (textBlock != null)
            {
                VisualTreeHelperEx.Debounce(button, () => UpdateButtonTextBlockSize(button, textBlock));
            }
        }
        #endregion

        #region 字体更新方法
        /// <summary>
        /// 更新TextBlock的字体大小
        /// </summary>
        private static void UpdateFontSize(TextBlock textBlock)
        {
            if (textBlock == null || !GetEnableDynamicFont(textBlock))
                return;

            try
            {
                // UI线程提取参数
                string text = textBlock.Text;
                int minFont = GetMinFontSize(textBlock);
                int maxFont = GetMaxFontSize(textBlock);
                bool preferWrap = GetPreferWrapOverShrink(textBlock);

                FontFamily fontFamily = textBlock.FontFamily;
                FontStyle fontStyle = textBlock.FontStyle;
                FontWeight fontWeight = textBlock.FontWeight;
                FontStretch fontStretch = textBlock.FontStretch;

                AvailableSize availableSize = DynamicFontSizeCalculator.GetControlAvailableSize(textBlock, GetPaddingX(textBlock), GetPaddingY(textBlock));
                double availableWidth = availableSize.Width;
                double availableHeight = availableSize.Height;

                // 空值校验
                if (string.IsNullOrWhiteSpace(text) || fontFamily == null || availableWidth <= 0 || availableHeight <= 0)
                    return;

                // 异步计算
                Task.Run(() =>
                {
                    double fontSize = DynamicFontSizeCalculator.CalculateMaxFontSize(
                        text,
                        fontFamily,
                        fontStyle,
                        fontWeight,
                        fontStretch,
                        availableWidth,
                        availableHeight,
                        minFont,
                        maxFont,
                        preferWrap);

                    // UI线程更新
                    textBlock.Dispatcher.Invoke(() =>
                    {
                        textBlock.FontSize = fontSize;
                    });

                    Console.WriteLine($"【TextBlock】控件更新，文本[{text}]，fontSize[{ fontSize}]" +
                        $"，availableWidth[{availableWidth}], availableHeight[{availableHeight}], " +
                        $"fontFamily[{fontFamily}]，fontStyle[{fontStyle}]，fontWeight[{fontWeight}]，" +
                        $"fontStretch[{fontStretch}], minFont[{minFont}]，maxFont[{maxFont}]");
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"更新TextBlock字体失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 更新Label的字体大小
        /// </summary>
        private static void UpdateFontSize(Label label)
        {
            if (label == null || !GetEnableDynamicFont(label))
                return;

            try
            {
                // UI线程提取参数
                string text = label.Content?.ToString() ?? string.Empty;
                int minFont = GetMinFontSize(label);
                int maxFont = GetMaxFontSize(label);
                bool preferWrap = GetPreferWrapOverShrink(label);

                FontFamily fontFamily = label.FontFamily;
                FontStyle fontStyle = label.FontStyle;
                FontWeight fontWeight = label.FontWeight;
                FontStretch fontStretch = label.FontStretch;

                AvailableSize availableSize = DynamicFontSizeCalculator.GetControlAvailableSize(label, GetPaddingX(label), GetPaddingY(label));
                double availableWidth = availableSize.Width;
                double availableHeight = availableSize.Height;

                // 空值校验
                if (string.IsNullOrWhiteSpace(text) || fontFamily == null || availableWidth <= 0 || availableHeight <= 0)
                    return;

                // 异步计算
                Task.Run(() =>
                {
                    double fontSize = DynamicFontSizeCalculator.CalculateMaxFontSize(
                        text,
                        fontFamily,
                        fontStyle,
                        fontWeight,
                        fontStretch,
                        availableWidth,
                        availableHeight,
                        minFont,
                        maxFont,
                        preferWrap);

                    // UI线程更新
                    label.Dispatcher.Invoke(() =>
                    {
                        label.FontSize = fontSize;
                    });
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"更新Label字体失败：{ex.Message}");
            }
        }
        #endregion

        #region 依赖属性注册/注销
        private static void RegisterDependencyPropertyChange(DependencyObject obj, DependencyProperty dp, EventHandler handler)
        {
            DependencyPropertyDescriptor descriptor = DependencyPropertyDescriptor.FromProperty(dp, obj.GetType());
            if (descriptor != null)
            {
                descriptor.AddValueChanged(obj, handler);
            }
        }

        private static void UnregisterDependencyPropertyChange(DependencyObject obj, DependencyProperty dp, EventHandler handler)
        {
            DependencyPropertyDescriptor descriptor = DependencyPropertyDescriptor.FromProperty(dp, obj.GetType());
            if (descriptor != null)
            {
                descriptor.RemoveValueChanged(obj, handler);
            }
        }

        private static void RegisterFontPropertyChanges(TextBlock textBlock)
        {
            RegisterDependencyPropertyChange(textBlock, TextBlock.FontFamilyProperty, FontProperty_Changed);
            RegisterDependencyPropertyChange(textBlock, TextBlock.FontStyleProperty, FontProperty_Changed);
            RegisterDependencyPropertyChange(textBlock, TextBlock.FontWeightProperty, FontProperty_Changed);
            RegisterDependencyPropertyChange(textBlock, TextBlock.FontStretchProperty, FontProperty_Changed);
        }

        private static void UnregisterFontPropertyChanges(TextBlock textBlock)
        {
            UnregisterDependencyPropertyChange(textBlock, TextBlock.FontFamilyProperty, FontProperty_Changed);
            UnregisterDependencyPropertyChange(textBlock, TextBlock.FontStyleProperty, FontProperty_Changed);
            UnregisterDependencyPropertyChange(textBlock, TextBlock.FontWeightProperty, FontProperty_Changed);
            UnregisterDependencyPropertyChange(textBlock, TextBlock.FontStretchProperty, FontProperty_Changed);
        }

        private static void RegisterFontPropertyChanges(Label label)
        {
            RegisterDependencyPropertyChange(label, TextBlock.FontFamilyProperty, FontProperty_Changed);
            RegisterDependencyPropertyChange(label, TextBlock.FontStyleProperty, FontProperty_Changed);
            RegisterDependencyPropertyChange(label, TextBlock.FontWeightProperty, FontProperty_Changed);
            RegisterDependencyPropertyChange(label, TextBlock.FontStretchProperty, FontProperty_Changed);
        }

        private static void UnregisterFontPropertyChanges(Label label)
        {
            UnregisterDependencyPropertyChange(label, TextBlock.FontFamilyProperty, FontProperty_Changed);
            UnregisterDependencyPropertyChange(label, TextBlock.FontStyleProperty, FontProperty_Changed);
            UnregisterDependencyPropertyChange(label, TextBlock.FontWeightProperty, FontProperty_Changed);
            UnregisterDependencyPropertyChange(label, TextBlock.FontStretchProperty, FontProperty_Changed);
        }

        private static void FontProperty_Changed(object sender, EventArgs e)
        {
            if (sender is TextBlock textBlock)
            {
                VisualTreeHelperEx.Debounce(textBlock, () => UpdateFontSize(textBlock));
            }
            else if (sender is Label label)
            {
                VisualTreeHelperEx.Debounce(label, () => UpdateFontSize(label));
            }
        }
        #endregion
    }
}