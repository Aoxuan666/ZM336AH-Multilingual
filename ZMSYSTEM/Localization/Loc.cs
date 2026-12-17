using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Seprays.Model.Localization;

namespace ZMSYSTEM.Localization
{
    /// <summary>
    /// 附加属性：专门解决 DataGridColumn.Header / GridViewColumn.Header 等脱离视觉树控件的热切换问题。
    /// XAML 用法：&lt;DataGridTextColumn lang:Loc.Header="切割速度" Binding="{Binding Speed}" /&gt;
    /// </summary>
    public static class Loc
    {
        private static readonly List<WeakReference<DependencyObject>> TrackedTargets = new List<WeakReference<DependencyObject>>();
        private static readonly object LockObj = new object();

        static Loc()
        {
            Lang.LanguageChanged += _ => RefreshAll();
        }

        public static readonly DependencyProperty HeaderProperty =
            DependencyProperty.RegisterAttached(
                "Header",
                typeof(string),
                typeof(Loc),
                new PropertyMetadata(null, OnHeaderChanged));

        public static readonly DependencyProperty HeaderCtxProperty =
            DependencyProperty.RegisterAttached(
                "HeaderCtx",
                typeof(string),
                typeof(Loc),
                new PropertyMetadata(null, OnHeaderChanged));

        public static void SetHeader(DependencyObject element, string value) => element.SetValue(HeaderProperty, value);
        public static string GetHeader(DependencyObject element) => (string)element.GetValue(HeaderProperty);
        public static void SetHeaderCtx(DependencyObject element, string value) => element.SetValue(HeaderCtxProperty, value);
        public static string GetHeaderCtx(DependencyObject element) => (string)element.GetValue(HeaderCtxProperty);

        private static void OnHeaderChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d == null) return;
            ApplyHeader(d);

            lock (LockObj)
            {
                TrackedTargets.RemoveAll(wr => !wr.TryGetTarget(out _));
                if (!TrackedTargets.Exists(wr => wr.TryGetTarget(out var target) && ReferenceEquals(target, d)))
                {
                    TrackedTargets.Add(new WeakReference<DependencyObject>(d));
                }
            }
        }

        private static void ApplyHeader(DependencyObject target)
        {
            string zh = GetHeader(target);
            if (zh == null) return;
            string translated = Lang.T(zh, GetHeaderCtx(target));

            if (target is DataGridColumn dgCol)
                dgCol.Header = translated;
            else if (target is GridViewColumn gvCol)
                gvCol.Header = translated;
            else if (target is HeaderedContentControl hc)
                hc.Header = translated;
            else if (target is HeaderedItemsControl hi)
                hi.Header = translated;
        }

        private static void RefreshAll()
        {
            var dispatcher = Application.Current?.Dispatcher;
            Action refresh = () =>
            {
                lock (LockObj)
                {
                    for (int i = TrackedTargets.Count - 1; i >= 0; i--)
                    {
                        if (TrackedTargets[i].TryGetTarget(out var target))
                        {
                            ApplyHeader(target);
                        }
                        else
                        {
                            TrackedTargets.RemoveAt(i);
                        }
                    }
                }
            };

            if (dispatcher == null || dispatcher.CheckAccess()) refresh();
            else dispatcher.BeginInvoke(refresh);
        }
    }
}
