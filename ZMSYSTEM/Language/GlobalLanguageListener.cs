using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace ZMSYSTEM.Language
{
    public static class GlobalLanguageListener
    {
        static GlobalLanguageListener()
        {
            LanguageManager.Instance.LanguageChanged += () =>
            {
                WeakEventManager<Dispatcher, EventArgs>.AddHandler(
                    Dispatcher.CurrentDispatcher,
                    nameof(Dispatcher.ShutdownStarted),
                    OnWindowClosed);
            };
        }

        private static void OnWindowClosed(object sender, EventArgs e)
        {
            var window = sender as Window;
            if (window != null)
            {
                WeakEventManager<Window, EventArgs>.RemoveHandler(
                    window,
                    nameof(Window.Closed),
                    OnWindowClosed);
                UpdateBindings(window);
            }
        }

        public static void Attach(Window window)
        {
            WeakEventManager<Window, EventArgs>.AddHandler(
                window,
                nameof(Window.Loaded),
                (s, args) => UpdateBindings(s as Window));
        }

        private static void UpdateBindings(Window window)
        {
            if (window == null) return;

            // 强制刷新所有数据绑定
            foreach (var element in FindVisualChildren<FrameworkElement>(window))
            {
                element.GetBindingExpression(TextBlock.TextProperty)?.UpdateTarget();
                element.GetBindingExpression(ContentControl.ContentProperty)?.UpdateTarget();
            }
        }

        private static IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj == null) yield break;
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
            {
                var child = VisualTreeHelper.GetChild(depObj, i);
                if (child is T t) yield return t;
                foreach (var grandChild in FindVisualChildren<T>(child))
                    yield return grandChild;
            }
        }
    }
}
