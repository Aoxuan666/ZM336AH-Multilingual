using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace ZMSYSTEM.Font
{
    /// <summary>
    /// WPF视觉树查找工具
    /// </summary>
    public static class VisualTreeHelperEx
    {
        // 防抖定时器缓存
        private static readonly Dictionary<object, System.Windows.Threading.DispatcherTimer> _debounceTimers = new Dictionary<object, System.Windows.Threading.DispatcherTimer>();

        /// <summary>
        /// 广度优先查找视觉树中的指定类型子控件
        /// </summary>
        public static T FindChild<T>(DependencyObject parent, string childName = null) where T : DependencyObject
        {
            if (parent == null)
                return null;

            Queue<DependencyObject> queue = new Queue<DependencyObject>();
            queue.Enqueue(parent);

            while (queue.Count > 0)
            {
                DependencyObject current = queue.Dequeue();
                int childrenCount = VisualTreeHelper.GetChildrenCount(current);

                for (int i = 0; i < childrenCount; i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(current, i);
                    if (child is T target)
                    {
                        if (string.IsNullOrEmpty(childName) ||
                            (target as FrameworkElement)?.Name == childName)
                        {
                            return target;
                        }
                    }
                    queue.Enqueue(child);
                }
            }
            return null;
        }

        /// <summary>
        /// 控件加载完成后执行操作
        /// </summary>
        public static void ExecuteWhenLoaded(FrameworkElement element, Action action)
        {
            if (element == null || action == null)
                return;

            if (element.IsLoaded)
            {
                action.Invoke();
            }
            else
            {
                RoutedEventHandler loadedHandler = null;
                loadedHandler = new RoutedEventHandler((s, e) =>
                {
                    element.Loaded -= loadedHandler;
                    action.Invoke();
                });
                element.Loaded += loadedHandler;
            }
        }

        /// <summary>
        /// 防抖执行方法
        /// </summary>
        public static void Debounce(object key, Action action, int delayMs = 50)
        {
            lock (_debounceTimers)
            {
                // 取消旧定时器
                if (_debounceTimers.TryGetValue(key, out var timer))
                {
                    timer.Stop();
                    timer.Tick -= Timer_Tick;
                    _debounceTimers.Remove(key);
                }

                // 创建新定时器
                timer = new System.Windows.Threading.DispatcherTimer
                {
                    Interval = TimeSpan.FromMilliseconds(delayMs)
                };
                timer.Tick += (s, e) =>
                {
                    timer.Stop();
                    lock (_debounceTimers)
                    {
                        _debounceTimers.Remove(key);
                    }
                    action.Invoke();
                };
                _debounceTimers[key] = timer;
                timer.Start();
            }
        }

        private static void Timer_Tick(object sender, EventArgs e)
        {
            if (sender is System.Windows.Threading.DispatcherTimer timer)
            {
                timer.Stop();
            }
        }
    }
}