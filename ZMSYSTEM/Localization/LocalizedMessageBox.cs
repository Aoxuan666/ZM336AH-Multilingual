using System.Windows;
using Seprays.Model.Localization;

namespace ZMSYSTEM.Localization
{
    /// <summary>
    /// 与 System.Windows.MessageBox 完全签名兼容的本地化包装器：
    /// 在调用系统 MessageBox.Show 前自动挂接线程局部 WH_CBT 钩子，确保无论主线程还是后台线程，
    /// 弹窗按钮（OK/Cancel/Yes/No/Retry/Abort/Ignore）均跟随当前语言实时显示。
    /// </summary>
    public static class LocalizedMessageBox
    {
        public static MessageBoxResult Show(string messageBoxText)
        {
            using (NativeDialogLocalizer.EnterScope())
                return System.Windows.MessageBox.Show(messageBoxText);
        }

        public static MessageBoxResult Show(string messageBoxText, string caption)
        {
            using (NativeDialogLocalizer.EnterScope())
                return System.Windows.MessageBox.Show(messageBoxText, caption);
        }

        public static MessageBoxResult Show(string messageBoxText, string caption, MessageBoxButton button)
        {
            using (NativeDialogLocalizer.EnterScope())
                return System.Windows.MessageBox.Show(messageBoxText, caption, button);
        }

        public static MessageBoxResult Show(string messageBoxText, string caption, MessageBoxButton button, MessageBoxImage icon)
        {
            using (NativeDialogLocalizer.EnterScope())
                return System.Windows.MessageBox.Show(messageBoxText, caption, button, icon);
        }

        public static MessageBoxResult Show(string messageBoxText, string caption, MessageBoxButton button, MessageBoxImage icon, MessageBoxResult defaultResult)
        {
            using (NativeDialogLocalizer.EnterScope())
                return System.Windows.MessageBox.Show(messageBoxText, caption, button, icon, defaultResult);
        }

        public static MessageBoxResult Show(string messageBoxText, string caption, MessageBoxButton button, MessageBoxImage icon, MessageBoxResult defaultResult, MessageBoxOptions options)
        {
            using (NativeDialogLocalizer.EnterScope())
                return System.Windows.MessageBox.Show(messageBoxText, caption, button, icon, defaultResult, options);
        }

        public static MessageBoxResult Show(Window owner, string messageBoxText)
        {
            using (NativeDialogLocalizer.EnterScope())
                return System.Windows.MessageBox.Show(owner, messageBoxText);
        }

        public static MessageBoxResult Show(Window owner, string messageBoxText, string caption)
        {
            using (NativeDialogLocalizer.EnterScope())
                return System.Windows.MessageBox.Show(owner, messageBoxText, caption);
        }

        public static MessageBoxResult Show(Window owner, string messageBoxText, string caption, MessageBoxButton button)
        {
            using (NativeDialogLocalizer.EnterScope())
                return System.Windows.MessageBox.Show(owner, messageBoxText, caption, button);
        }

        public static MessageBoxResult Show(Window owner, string messageBoxText, string caption, MessageBoxButton button, MessageBoxImage icon)
        {
            using (NativeDialogLocalizer.EnterScope())
                return System.Windows.MessageBox.Show(owner, messageBoxText, caption, button, icon);
        }

        public static MessageBoxResult Show(Window owner, string messageBoxText, string caption, MessageBoxButton button, MessageBoxImage icon, MessageBoxResult defaultResult)
        {
            using (NativeDialogLocalizer.EnterScope())
                return System.Windows.MessageBox.Show(owner, messageBoxText, caption, button, icon, defaultResult);
        }

        public static MessageBoxResult Show(Window owner, string messageBoxText, string caption, MessageBoxButton button, MessageBoxImage icon, MessageBoxResult defaultResult, MessageBoxOptions options)
        {
            using (NativeDialogLocalizer.EnterScope())
                return System.Windows.MessageBox.Show(owner, messageBoxText, caption, button, icon, defaultResult, options);
        }
    }
}
