using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Seprays.Model.Localization;

namespace ZMSYSTEM.Localization
{
    /// <summary>
    /// 多语言文本溢出提示管理器（不改变布局、不缩小字号）：
    /// 1. 非中文语言下，检测 TextBlock / 按钮 / 标签 / 复选框 / 下拉框 等文本是否显示不全；
    /// 2. 显示不全时：保持原字号与原布局，仅在末尾显示省略号“…”，并挂载完整文本 ToolTip；
    /// 3. 鼠标移入控件时实时重新检测（覆盖运行期代码动态修改的文本），悬停即可查看全文；
    /// 4. 切回简体中文时完整还原原始状态。
    /// </summary>
    public static class AdaptiveUiManager
    {
        private static bool _initialized;
        private static readonly object LockObj = new object();
        private static readonly List<WeakReference<Window>> TrackedWindows = new List<WeakReference<Window>>();

        private static readonly DependencyProperty HasBaselineProperty =
            DependencyProperty.RegisterAttached("HasBaseline", typeof(bool), typeof(AdaptiveUiManager), new PropertyMetadata(false));
        private static readonly DependencyProperty OrigTrimmingProperty =
            DependencyProperty.RegisterAttached("OrigTrimming", typeof(TextTrimming), typeof(AdaptiveUiManager), new PropertyMetadata(TextTrimming.None));
        private static readonly DependencyProperty OrigTrimmingIsLocalProperty =
            DependencyProperty.RegisterAttached("OrigTrimmingIsLocal", typeof(bool), typeof(AdaptiveUiManager), new PropertyMetadata(false));
        private static readonly DependencyProperty OrigMaxWidthProperty =
            DependencyProperty.RegisterAttached("OrigMaxWidth", typeof(double), typeof(AdaptiveUiManager), new PropertyMetadata(double.PositiveInfinity));
        private static readonly DependencyProperty OrigMaxWidthIsLocalProperty =
            DependencyProperty.RegisterAttached("OrigMaxWidthIsLocal", typeof(bool), typeof(AdaptiveUiManager), new PropertyMetadata(false));
        private static readonly DependencyProperty TrimAppliedProperty =
            DependencyProperty.RegisterAttached("TrimApplied", typeof(bool), typeof(AdaptiveUiManager), new PropertyMetadata(false));
        private static readonly DependencyProperty AppliedTextProperty =
            DependencyProperty.RegisterAttached("AppliedText", typeof(string), typeof(AdaptiveUiManager), new PropertyMetadata(null));
        private static readonly DependencyProperty AutoToolTipAppliedProperty =
            DependencyProperty.RegisterAttached("AutoToolTipApplied", typeof(bool), typeof(AdaptiveUiManager), new PropertyMetadata(false));

        /// <summary>个别控件可显式禁用：lang:AdaptiveUiManager.DisableAutoFit="True"</summary>
        public static readonly DependencyProperty DisableAutoFitProperty =
            DependencyProperty.RegisterAttached("DisableAutoFit", typeof(bool), typeof(AdaptiveUiManager), new PropertyMetadata(false));

        public static void SetDisableAutoFit(DependencyObject obj, bool value) => obj.SetValue(DisableAutoFitProperty, value);
        public static bool GetDisableAutoFit(DependencyObject obj) => (bool)obj.GetValue(DisableAutoFitProperty);

        public static void Initialize()
        {
            lock (LockObj)
            {
                if (_initialized) return;
                _initialized = true;
            }

            EventManager.RegisterClassHandler(typeof(Window), FrameworkElement.LoadedEvent, new RoutedEventHandler(OnWindowLoaded));
            EventManager.RegisterClassHandler(typeof(Page), FrameworkElement.LoadedEvent, new RoutedEventHandler(OnRootLoaded));
            EventManager.RegisterClassHandler(typeof(TabControl), Selector.SelectionChangedEvent, new SelectionChangedEventHandler(OnTabSelectionChanged));

            // 鼠标移入时实时检测（运行期动态文本也能正确提示全文）
            EventManager.RegisterClassHandler(typeof(TextBlock), UIElement.MouseEnterEvent, new MouseEventHandler(OnMouseEnterElement));
            EventManager.RegisterClassHandler(typeof(System.Windows.Controls.Control), UIElement.MouseEnterEvent, new MouseEventHandler(OnMouseEnterElement));

            Lang.LanguageChanged += OnLanguageChanged;
        }

        #region 事件入口

        private static void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            if (!(sender is Window win)) return;
            lock (LockObj)
            {
                TrackedWindows.RemoveAll(wr => !wr.TryGetTarget(out _));
                if (!TrackedWindows.Exists(wr => wr.TryGetTarget(out Window w) && ReferenceEquals(w, win)))
                    TrackedWindows.Add(new WeakReference<Window>(win));
            }
            ScheduleFit(win, DispatcherPriority.Loaded);
        }

        private static void OnRootLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is DependencyObject d) ScheduleFit(d, DispatcherPriority.Loaded);
        }

        private static void OnTabSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is TabControl tc && ReferenceEquals(e.OriginalSource, tc))
                ScheduleFit(tc, DispatcherPriority.Loaded);
        }

        private static void OnMouseEnterElement(object sender, MouseEventArgs e)
        {
            try
            {
                if (sender is TextBlock tb)
                {
                    FitTextBlock(tb);
                    return;
                }
                if (sender is ComboBox cb)
                {
                    UpdateComboBoxToolTip(cb);
                    return;
                }
                // 仅处理承载文本的轻量控件，避免对大容器反复遍历
                if (sender is ButtonBase || sender is Label || sender is TabItem)
                {
                    FitSubtree((DependencyObject)sender, 0, 8);
                }
            }
            catch
            {
                // 提示功能不允许影响正常操作
            }
        }

        private static void OnLanguageChanged(LanguageMeta meta)
        {
            var dispatcher = Application.Current?.Dispatcher;
            if (dispatcher == null) return;
            dispatcher.BeginInvoke(new Action(() =>
            {
                var alive = new List<Window>();
                lock (LockObj)
                {
                    for (int i = TrackedWindows.Count - 1; i >= 0; i--)
                    {
                        if (TrackedWindows[i].TryGetTarget(out Window w)) { if (w.IsLoaded) alive.Add(w); }
                        else TrackedWindows.RemoveAt(i);
                    }
                }
                if (Application.Current != null)
                {
                    foreach (Window w in Application.Current.Windows)
                        if (w != null && w.IsLoaded && !alive.Contains(w)) alive.Add(w);
                }
                foreach (Window w in alive) ScheduleFit(w, DispatcherPriority.ContextIdle);
            }), DispatcherPriority.ContextIdle);
        }

        public static void ScheduleFit(DependencyObject root, DispatcherPriority priority = DispatcherPriority.Loaded)
        {
            root?.Dispatcher?.BeginInvoke(new Action(() =>
            {
                try { FitSubtree(root, 0, int.MaxValue); } catch { }
            }), priority);
        }

        #endregion

        #region 遍历与检测

        private static void FitSubtree(DependencyObject root, int depth, int maxDepth)
        {
            if (root == null || depth > maxDepth) return;
            if (GetDisableAutoFit(root)) return;
            if (string.Equals(root.GetType().Name, "WindowsFormsHost", StringComparison.Ordinal)) return;

            if (root is TextBlock tb)
            {
                FitTextBlock(tb);
                return;
            }
            if (root is ComboBox cb)
            {
                UpdateComboBoxToolTip(cb);
            }

            int count = VisualTreeHelper.GetChildrenCount(root);
            for (int i = 0; i < count; i++)
                FitSubtree(VisualTreeHelper.GetChild(root, i), depth + 1, maxDepth);
        }

        private static void FitTextBlock(TextBlock tb)
        {
            if (tb == null || GetDisableAutoFit(tb)) return;
            if (FindAncestor<DataGridCell>(tb) != null) return;
            if (FindAncestor<TextBoxBase>(tb) != null) return;
            if (FindAncestor<ComboBoxItem>(tb) != null) return;
            if (FindAncestor<Viewbox>(tb) != null) return;

            FrameworkElement host = FindHostControl(tb);
            FrameworkElement owner = host ?? tb;
            string text = tb.Text;

            // 简体中文或空文本：完整还原
            if (Lang.IsDefaultChinese || string.IsNullOrWhiteSpace(text))
            {
                Restore(tb, owner);
                return;
            }
            if (!tb.IsVisible || tb.ActualWidth <= 1) return;

            CaptureBaseline(tb);

            // 若文本内容已变更（例如切换语言），先还原旧的 MaxWidth/Trimming，等待新布局后再评估，避免残留旧 MaxWidth 造成误截断
            string prevText = tb.GetValue(AppliedTextProperty) as string;
            if ((bool)tb.GetValue(TrimAppliedProperty) && !string.Equals(prevText, text, StringComparison.Ordinal))
            {
                RestoreTrimming(tb);
                ClearAutoToolTip(owner);
                ScheduleFit(owner, DispatcherPriority.ContextIdle);
                return;
            }

            if (IsOverflowing(tb, host, text, out double availW, out bool widthOverflow, out bool needsMaxWidthCap))
            {
                // 仅当控件存在明确裁剪边界/固定宽度且需要截断时，才设置 MaxWidth，绝不对 Auto 宽度控件循环扣减
                if (tb.TextWrapping == TextWrapping.NoWrap && widthOverflow && needsMaxWidthCap && availW > 8 && double.IsNaN(tb.Width))
                {
                    tb.MaxWidth = availW;
                }
                tb.TextTrimming = TextTrimming.CharacterEllipsis;
                tb.SetValue(TrimAppliedProperty, true);
                tb.SetValue(AppliedTextProperty, text);
                SetAutoToolTip(owner, text);
            }
            else
            {
                RestoreTrimming(tb);
                ClearAutoToolTip(owner);
            }
        }

        private static bool IsOverflowing(TextBlock tb, FrameworkElement host, string text, out double availW, out bool widthOverflow, out bool needsMaxWidthCap)
        {
            widthOverflow = false;
            needsMaxWidthCap = false;
            availW = tb.ActualWidth;
            double availH = tb.ActualHeight;

            // 父容器分配的布局槽小于控件期望尺寸时，WPF 会对控件进行布局裁剪
            Geometry clip = LayoutInformation.GetLayoutClip(tb);
            bool tbClipped = clip != null && !clip.Bounds.IsEmpty && clip.Bounds.Width < tb.ActualWidth - 0.5;
            if (clip != null && !clip.Bounds.IsEmpty)
            {
                availW = Math.Min(availW, clip.Bounds.Width);
                availH = Math.Min(availH, clip.Bounds.Height);
                if (tbClipped) needsMaxWidthCap = true;
            }
            if (!double.IsNaN(tb.Width) && tb.Width > 0) availW = Math.Min(availW, tb.Width);
            if (!double.IsNaN(tb.Height) && tb.Height > 0) availH = Math.Min(availH, tb.Height);

            if (host is System.Windows.Controls.Control ctl && !(host is TabItem))
            {
                Geometry hostClip = LayoutInformation.GetLayoutClip(ctl);
                bool hostHasClip = hostClip != null && !hostClip.Bounds.IsEmpty && hostClip.Bounds.Width < ctl.ActualWidth - 0.5;
                bool hostExplicitWidth = !double.IsNaN(ctl.Width) && ctl.Width > 0;
                bool hostExplicitMaxWidth = !double.IsInfinity(ctl.MaxWidth) && ctl.MaxWidth > 0;

                // 仅当宿主有显式宽度/最大宽度或真实发生布局裁剪时，按实际坐标偏移计算可用宽度；
                // 对 Width=Auto 且未裁剪的 RadioButton/CheckBox/Button/Label 绝不扣减固定 chrome，彻底杜绝 "Slow -> Sl..." 级联缩窄
                if (hostHasClip || hostExplicitWidth || hostExplicitMaxWidth)
                {
                    double hostVisibleW = ctl.ActualWidth;
                    if (hostClip != null && !hostClip.Bounds.IsEmpty)
                        hostVisibleW = Math.Min(hostVisibleW, hostClip.Bounds.Width);
                    if (hostExplicitWidth)
                        hostVisibleW = Math.Min(hostVisibleW, ctl.Width);
                    if (hostExplicitMaxWidth)
                        hostVisibleW = Math.Min(hostVisibleW, ctl.MaxWidth);

                    double offsetX = 0;
                    try
                    {
                        if (ctl.IsAncestorOf(tb))
                        {
                            Point origin = tb.TransformToAncestor(ctl).Transform(new Point(0, 0));
                            if (origin.X > 0) offsetX = origin.X;
                        }
                    }
                    catch { }

                    double inner = hostVisibleW - offsetX - ctl.BorderThickness.Right - ctl.Padding.Right;
                    if (inner > 4 && inner < availW - 0.5)
                    {
                        availW = inner;
                        needsMaxWidthCap = true;
                    }
                }
            }

            availW -= tb.Padding.Left + tb.Padding.Right;
            if (availW <= 4) return false;

            double dpi = 1.0;
            try { dpi = VisualTreeHelper.GetDpi(tb).PixelsPerDip; } catch { }
            var typeface = new Typeface(tb.FontFamily, tb.FontStyle, tb.FontWeight, tb.FontStretch);

            if (tb.TextWrapping == TextWrapping.NoWrap)
            {
                var ft = new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, tb.FontSize, Brushes.Black, dpi)
                {
                    Trimming = TextTrimming.None
                };
                widthOverflow = ft.WidthIncludingTrailingWhitespace > availW + 1.5;
                return widthOverflow;
            }
            else
            {
                var ft = new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, tb.FontSize, Brushes.Black, dpi)
                {
                    MaxTextWidth = availW,
                    Trimming = TextTrimming.None
                };
                if (!double.IsNaN(tb.LineHeight) && tb.LineHeight > 0) ft.LineHeight = tb.LineHeight;
                widthOverflow = ft.WidthIncludingTrailingWhitespace > availW + 1.5;
                bool heightOverflow = availH > 4 && ft.Height > availH + 1.5;
                return widthOverflow || heightOverflow;
            }
        }

        private static void UpdateComboBoxToolTip(ComboBox cb)
        {
            if (cb == null || !cb.IsLoaded) return;
            if (Lang.IsDefaultChinese)
            {
                ClearAutoToolTip(cb);
                return;
            }

            string text = cb.Text;
            if (string.IsNullOrWhiteSpace(text) && cb.SelectedItem != null)
            {
                if (cb.SelectedItem is ComboBoxItem cbi && cbi.Content != null) text = cbi.Content.ToString();
                else if (cb.SelectedItem is LanguageMeta lm) text = lm.NativeName;
                else text = cb.SelectedItem.ToString();
            }
            if (string.IsNullOrWhiteSpace(text) || cb.ActualWidth <= 10)
            {
                ClearAutoToolTip(cb);
                return;
            }

            double dpi = 1.0;
            try { dpi = VisualTreeHelper.GetDpi(cb).PixelsPerDip; } catch { }
            var ft = new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                new Typeface(cb.FontFamily, cb.FontStyle, cb.FontWeight, cb.FontStretch), cb.FontSize, Brushes.Black, dpi)
            {
                Trimming = TextTrimming.None
            };
            double availW = Math.Max(10, cb.ActualWidth - 26);
            if (ft.WidthIncludingTrailingWhitespace > availW) SetAutoToolTip(cb, text);
            else ClearAutoToolTip(cb);
        }

        #endregion

        #region 基线保存与还原

        private static void CaptureBaseline(TextBlock tb)
        {
            if ((bool)tb.GetValue(HasBaselineProperty)) return;
            tb.SetValue(HasBaselineProperty, true);

            bool trimLocal = tb.ReadLocalValue(TextBlock.TextTrimmingProperty) != DependencyProperty.UnsetValue;
            tb.SetValue(OrigTrimmingIsLocalProperty, trimLocal);
            tb.SetValue(OrigTrimmingProperty, tb.TextTrimming);

            bool maxWLocal = tb.ReadLocalValue(FrameworkElement.MaxWidthProperty) != DependencyProperty.UnsetValue;
            tb.SetValue(OrigMaxWidthIsLocalProperty, maxWLocal);
            tb.SetValue(OrigMaxWidthProperty, tb.MaxWidth);
        }

        private static void RestoreTrimming(TextBlock tb)
        {
            if (!(bool)tb.GetValue(TrimAppliedProperty)) return;
            tb.SetValue(TrimAppliedProperty, false);
            tb.ClearValue(AppliedTextProperty);

            if ((bool)tb.GetValue(OrigTrimmingIsLocalProperty)) tb.TextTrimming = (TextTrimming)tb.GetValue(OrigTrimmingProperty);
            else tb.ClearValue(TextBlock.TextTrimmingProperty);

            if ((bool)tb.GetValue(OrigMaxWidthIsLocalProperty)) tb.MaxWidth = (double)tb.GetValue(OrigMaxWidthProperty);
            else tb.ClearValue(FrameworkElement.MaxWidthProperty);
        }

        private static void Restore(TextBlock tb, FrameworkElement owner)
        {
            RestoreTrimming(tb);
            ClearAutoToolTip(owner);
        }

        #endregion

        #region 工具方法

        private static FrameworkElement FindHostControl(TextBlock tb)
        {
            DependencyObject cur = VisualTreeHelper.GetParent(tb);
            for (int depth = 0; cur != null && depth < 6; depth++)
            {
                if (cur is ButtonBase || cur is TabItem || cur is Label)
                    return (FrameworkElement)cur;
                cur = VisualTreeHelper.GetParent(cur);
            }
            return null;
        }

        private static void SetAutoToolTip(FrameworkElement fe, string text)
        {
            if (fe == null) return;
            bool isAuto = (bool)fe.GetValue(AutoToolTipAppliedProperty);
            if (fe.ToolTip != null && !isAuto) return; // 保留开发者显式设置的 ToolTip
            fe.ToolTip = text;
            fe.SetValue(AutoToolTipAppliedProperty, true);
        }

        private static void ClearAutoToolTip(FrameworkElement fe)
        {
            if (fe == null) return;
            if ((bool)fe.GetValue(AutoToolTipAppliedProperty))
            {
                fe.ClearValue(FrameworkElement.ToolTipProperty);
                fe.SetValue(AutoToolTipAppliedProperty, false);
            }
        }

        private static T FindAncestor<T>(DependencyObject d) where T : DependencyObject
        {
            DependencyObject cur = VisualTreeHelper.GetParent(d);
            while (cur != null)
            {
                if (cur is T match) return match;
                cur = VisualTreeHelper.GetParent(cur);
            }
            return null;
        }

        #endregion
    }
}
