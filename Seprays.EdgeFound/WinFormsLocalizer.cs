using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Seprays.EdgeFound
{
    /// <summary>
    /// WinForms 统一多语言适配器：缓存设计器原始中文 Text，自动响应外部 JSON 语言包热切换。
    /// </summary>
    public static class WinFormsLocalizer
    {
        private static readonly ConditionalWeakTable<object, string> OriginalTextMap = new ConditionalWeakTable<object, string>();

        public static void Attach(Form form)
        {
            if (form == null) return;

            ApplyTree(form);

            Action handler = () =>
            {
                if (form.IsDisposed) return;
                if (form.InvokeRequired) form.BeginInvoke(new Action(() => ApplyTree(form)));
                else ApplyTree(form);
            };

            EdgeFoundLang.LanguageChanged += handler;
            form.FormClosed += (s, e) => EdgeFoundLang.LanguageChanged -= handler;
        }

        public static void ApplyTree(Control root)
        {
            if (root == null || root.IsDisposed) return;

            TranslateObjectText(root, () => root.Text, t => root.Text = t);

            if (root is DataGridView dgv)
            {
                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    TranslateObjectText(col, () => col.HeaderText, t => col.HeaderText = t);
                }
            }
            else if (root is ToolStrip ts)
            {
                foreach (ToolStripItem item in ts.Items)
                {
                    TranslateToolStripItem(item);
                }
            }

            foreach (Control child in root.Controls)
            {
                ApplyTree(child);
            }
        }

        private static void TranslateToolStripItem(ToolStripItem item)
        {
            TranslateObjectText(item, () => item.Text, t => item.Text = t);
            if (item is ToolStripDropDownItem dd)
            {
                foreach (ToolStripItem sub in dd.DropDownItems)
                    TranslateToolStripItem(sub);
            }
        }

        private static void TranslateObjectText(object target, Func<string> getter, Action<string> setter)
        {
            string original;
            if (!OriginalTextMap.TryGetValue(target, out original))
            {
                original = getter();
                if (string.IsNullOrWhiteSpace(original)) return;
                OriginalTextMap.Add(target, original);
            }

            string translated = EdgeFoundLang.T(original);
            if (!string.Equals(getter(), translated, StringComparison.Ordinal))
            {
                setter(translated);
            }
        }
    }
}
