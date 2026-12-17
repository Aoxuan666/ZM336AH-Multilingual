using System;

namespace Seprays.EdgeFound
{
    /// <summary>
    /// Seprays.EdgeFound 独立多语言桥接层（依赖倒置）。
    /// 使 Seprays.EdgeFound 保持底层视觉库定位，不反向依赖 Seprays.Model，彻底消除循环引用；
    /// 上层（Seprays.Model.Localization.Lang）在初始化时自动注入翻译委托并转发语言切换事件。
    /// 独立运行且未注入委托时，自动回退返回中文原文。
    /// </summary>
    public static class EdgeFoundLang
    {
        private static volatile Func<string, string> _translator;

        /// <summary>全局语言切换时由上层触发，供 WinForms 窗口实时刷新文本</summary>
        public static event Action LanguageChanged;

        /// <summary>注入上层翻译函数（由 Seprays.Model.Localization.Lang 自动调用）</summary>
        public static void Configure(Func<string, string> translator)
        {
            _translator = translator;
        }

        /// <summary>广播语言切换通知（由 Seprays.Model.Localization.Lang 自动调用）</summary>
        public static void NotifyLanguageChanged()
        {
            LanguageChanged?.Invoke();
        }

        /// <summary>翻译单条中文原文；未注入翻译器时返回原文</summary>
        public static string T(string zhText)
        {
            if (string.IsNullOrEmpty(zhText)) return zhText;
            var fn = _translator;
            return fn != null ? fn(zhText) : zhText;
        }

        /// <summary>翻译带占位符的中文模板并格式化</summary>
        public static string F(string zhFormat, params object[] args)
        {
            string fmt = T(zhFormat);
            if (args == null || args.Length == 0) return fmt;
            try { return string.Format(fmt, args); }
            catch { return fmt; }
        }
    }
}
