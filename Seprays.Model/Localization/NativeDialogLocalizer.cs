using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Seprays.Model.Localization
{
    /// <summary>
    /// Win32 原生 MessageBox 按钮多语言本地化器（基于线程局部 WH_CBT 钩子）：
    /// 解决中文 Windows 下 System.Windows.MessageBox / System.Windows.Forms.MessageBox
    /// 始终显示中文“是(Y)/否(N)/确定/取消”的问题，零侵入、线程安全、支持 x86/x64。
    /// </summary>
    public static class NativeDialogLocalizer
    {
        private const int WH_CBT = 5;
        private const int HCBT_ACTIVATE = 5;

        private const int IDOK = 1;
        private const int IDCANCEL = 2;
        private const int IDABORT = 3;
        private const int IDRETRY = 4;
        private const int IDIGNORE = 5;
        private const int IDYES = 6;
        private const int IDNO = 7;

        private delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);
        private delegate bool EnumChildProc(IntPtr hwnd, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll")]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll")]
        private static extern uint GetCurrentThreadId();

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll")]
        private static extern IntPtr GetDlgItem(IntPtr hDlg, int nIDDlgItem);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetWindowText(IntPtr hWnd, string lpString);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool EnumChildWindows(IntPtr hWndParent, EnumChildProc lpEnumFunc, IntPtr lParam);

        [ThreadStatic]
        private static IntPtr _hookHandle;
        [ThreadStatic]
        private static HookProc _hookDelegate;
        [ThreadStatic]
        private static bool _persistentInstalled;
        [ThreadStatic]
        private static int _scopeDepth;

        private sealed class NoOpDisposable : IDisposable
        {
            public static readonly NoOpDisposable Instance = new NoOpDisposable();
            public void Dispose() { }
        }

        private sealed class HookScope : IDisposable
        {
            private bool _disposed;
            public void Dispose()
            {
                if (_disposed) return;
                _disposed = true;
                ExitScope();
            }
        }

        /// <summary>
        /// 在当前线程（通常为 WPF 主 UI 线程）安装持久钩子，自动本地化该线程上所有原生 MessageBox 按钮。
        /// </summary>
        public static void InstallOnCurrentThread()
        {
            try
            {
                if (_persistentInstalled) return;
                if (_hookHandle == IntPtr.Zero)
                {
                    _hookDelegate = CbtHookCallback;
                    _hookHandle = SetWindowsHookEx(WH_CBT, _hookDelegate, IntPtr.Zero, GetCurrentThreadId());
                }
                if (_hookHandle != IntPtr.Zero)
                {
                    _persistentInstalled = true;
                }
            }
            catch
            {
                // 本地化钩子绝不影响正常弹窗流程
            }
        }

        /// <summary>
        /// 为当前线程的本次 MessageBox 调用安装临时钩子（支持后台线程与嵌套重入）。
        /// </summary>
        public static IDisposable EnterScope()
        {
            if (_persistentInstalled || Lang.IsDefaultChinese)
                return NoOpDisposable.Instance;

            try
            {
                _scopeDepth++;
                if (_hookHandle == IntPtr.Zero)
                {
                    _hookDelegate = CbtHookCallback;
                    _hookHandle = SetWindowsHookEx(WH_CBT, _hookDelegate, IntPtr.Zero, GetCurrentThreadId());
                }
                return new HookScope();
            }
            catch
            {
                if (_scopeDepth > 0) _scopeDepth--;
                return NoOpDisposable.Instance;
            }
        }

        private static void ExitScope()
        {
            try
            {
                if (_scopeDepth > 0) _scopeDepth--;
                if (!_persistentInstalled && _scopeDepth == 0 && _hookHandle != IntPtr.Zero)
                {
                    UnhookWindowsHookEx(_hookHandle);
                    _hookHandle = IntPtr.Zero;
                    _hookDelegate = null;
                }
            }
            catch
            {
            }
        }

        private static IntPtr CbtHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            try
            {
                if (nCode == HCBT_ACTIVATE && wParam != IntPtr.Zero && !Lang.IsDefaultChinese)
                {
                    if (IsStandardMessageBox(wParam))
                    {
                        LocalizeMessageBoxButtons(wParam);
                    }
                }
            }
            catch
            {
                // 回调内严禁向 Win32 抛出托管异常
            }
            return CallNextHookEx(_hookHandle, nCode, wParam, lParam);
        }

        private static bool IsStandardMessageBox(IntPtr hwnd)
        {
            string cls = GetWindowClassName(hwnd);
            if (!string.Equals(cls, "#32770", StringComparison.Ordinal))
                return false;

            bool hasButton = false;
            bool onlyMsgBoxChildren = true;

            EnumChildWindows(hwnd, (child, _) =>
            {
                string childCls = GetWindowClassName(child);
                if (string.Equals(childCls, "Button", StringComparison.OrdinalIgnoreCase))
                {
                    hasButton = true;
                    return true;
                }
                if (string.Equals(childCls, "Static", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
                onlyMsgBoxChildren = false;
                return false;
            }, IntPtr.Zero);

            return hasButton && onlyMsgBoxChildren;
        }

        private static void LocalizeMessageBoxButtons(IntPtr dlgHwnd)
        {
            TryRenameButton(dlgHwnd, IDOK, "确定");
            TryRenameButton(dlgHwnd, IDCANCEL, "取消");
            TryRenameButton(dlgHwnd, IDABORT, "中止");
            TryRenameButton(dlgHwnd, IDRETRY, "重试");
            TryRenameButton(dlgHwnd, IDIGNORE, "忽略");
            TryRenameButton(dlgHwnd, IDYES, "是");
            TryRenameButton(dlgHwnd, IDNO, "否");
        }

        private static void TryRenameButton(IntPtr dlgHwnd, int controlId, string zhKey)
        {
            IntPtr hBtn = GetDlgItem(dlgHwnd, controlId);
            if (hBtn == IntPtr.Zero) return;
            if (!string.Equals(GetWindowClassName(hBtn), "Button", StringComparison.OrdinalIgnoreCase)) return;

            string translated = Lang.T(zhKey, "MessageBox");
            if (!string.IsNullOrWhiteSpace(translated))
            {
                SetWindowText(hBtn, translated);
            }
        }

        private static string GetWindowClassName(IntPtr hwnd)
        {
            var sb = new StringBuilder(64);
            int len = GetClassName(hwnd, sb, sb.Capacity);
            return len > 0 ? sb.ToString(0, len) : string.Empty;
        }
    }
}
