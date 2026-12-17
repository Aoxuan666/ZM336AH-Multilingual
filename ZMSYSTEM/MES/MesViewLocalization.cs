using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Navigation;
using ZMSYSTEM.Localization;

namespace ZMSYSTEM.MES
{
    /// <summary>
    /// 运行期 MES 插件界面多语言适配器：
    /// 针对外部已编译的 Seprays.MES.*.dll 插件界面（WPF Page / UserControl）及本地 MES 视图，
    /// 递归遍历逻辑树与视觉树，将静态英文/中文标签、按钮、分组框与表格列头绑定至 LocProxy.Instance，
    /// 支持运行期无缝热切换全部 14 种语言，无需修改外部插件二进制。
    /// </summary>
    public static class MesViewLocalization
    {
        private static readonly DependencyProperty IsLocalizedProperty = DependencyProperty.RegisterAttached(
            "IsLocalized",
            typeof(bool),
            typeof(MesViewLocalization),
            new PropertyMetadata(false));

        private static readonly DependencyProperty FrameAttachedProperty = DependencyProperty.RegisterAttached(
            "FrameAttached",
            typeof(bool),
            typeof(MesViewLocalization),
            new PropertyMetadata(false));

        /// <summary>
        /// 外部 MES 插件中常见的静态英文/拼写变体到中文基准键的映射（忽略大小写与首尾空白）
        /// </summary>
        private static readonly Dictionary<string, string> StaticCaptionMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["IP Adress"] = "IP地址",
            ["IP Address"] = "IP地址",
            ["Port"] = "端口",
            ["Max Retries"] = "重试次数",
            ["Timeout"] = "超时时间",
            ["Timeout(ms)"] = "超时时间(毫秒)",
            ["StationName"] = "站位名称",
            ["Station Name"] = "站位名称",
            ["SAVE"] = "保存",
            ["Save"] = "保存",
            ["Function One"] = "功能一",
            ["Function Two"] = "功能二",
            ["Function Three"] = "功能三",
            ["Function Four"] = "功能四",
            ["Line ID"] = "线体编号",
            ["Machine ID"] = "设备编号",
            ["EventId"] = "事件编号",
            ["Event ID"] = "事件编号",
            ["ChangeState"] = "切换状态",
            ["Change State"] = "切换状态",
            ["EquipmentPosition"] = "设备位置",
            ["Equipment Position"] = "设备位置",
            ["EquipmentNumber"] = "设备数量",
            ["Equipment Number"] = "设备数量",
            ["ConditionCode"] = "状态代码",
            ["Condition Code"] = "状态代码",
            ["ConditionName"] = "状态名称",
            ["Condition Name"] = "状态名称",
            ["Online Mode"] = "在线模式",
            ["Enable MES"] = "启用MES",
            ["Upload Barcode"] = "上传条码",
            ["Get Barcode Status"] = "获取条码状态",
            ["Upload Data"] = "上传数据",
            ["Start Heartbeat"] = "开启心跳",
            ["Stop Heartbeat"] = "关闭心跳",
            ["Base URL"] = "基础URL",
            ["Barcode"] = "条码",
            ["Barcode Upload Path"] = "条码上传路径",
            ["Get Barcode Path"] = "获取条码路径",
            ["Local MES Data"] = "本地MES数据",
            ["Export CSV"] = "导出CSV",
            ["Refresh"] = "刷新"
        };

        /// <summary>
        /// 监听承载 MES 插件的 Frame 导航完成事件，每次导航后自动执行本地化绑定
        /// </summary>
        public static void AttachFrame(Frame frame)
        {
            if (frame == null) return;
            if ((bool)frame.GetValue(FrameAttachedProperty))
            {
                Apply(frame.Content);
                return;
            }

            frame.SetValue(FrameAttachedProperty, true);
            frame.LoadCompleted += OnFrameLoadCompleted;
            Apply(frame.Content);
        }

        private static void OnFrameLoadCompleted(object sender, NavigationEventArgs e)
        {
            if (e != null && e.Content != null)
            {
                Apply(e.Content);
            }
        }

        /// <summary>
        /// 对 MES 插件视图（Page / UserControl / 任意 DependencyObject）应用运行期热切换多语言绑定
        /// </summary>
        public static void Apply(object mesView)
        {
            DependencyObject root = mesView as DependencyObject;
            if (root == null) return;

            FrameworkElement fe = root as FrameworkElement;
            if (fe != null && !fe.IsLoaded)
            {
                RoutedEventHandler onLoaded = null;
                onLoaded = (s, e) =>
                {
                    fe.Loaded -= onLoaded;
                    TraverseAndBind(fe, new HashSet<DependencyObject>());
                };
                fe.Loaded += onLoaded;
            }

            TraverseAndBind(root, new HashSet<DependencyObject>());
        }

        private static void TraverseAndBind(DependencyObject node, HashSet<DependencyObject> visited)
        {
            if (node == null || !visited.Add(node))
                return;

            LocalizeElement(node);

            DataGrid dg = node as DataGrid;
            if (dg != null)
            {
                foreach (DataGridColumn col in dg.Columns)
                {
                    string header = col.Header as string;
                    if (!string.IsNullOrWhiteSpace(header) &&
                        BindingOperations.GetBindingExpressionBase(col, DataGridColumn.HeaderProperty) == null)
                    {
                        string key, suffix;
                        if (TryResolveCaption(header, out key, out suffix))
                        {
                            BindingOperations.SetBinding(col, DataGridColumn.HeaderProperty, CreateBinding(key, suffix));
                        }
                    }
                }
            }

            // 先遍历逻辑树（覆盖未展开的 TabItem / GroupBox / Expander 内容）
            foreach (object child in LogicalTreeHelper.GetChildren(node))
            {
                DependencyObject dep = child as DependencyObject;
                if (dep != null)
                {
                    TraverseAndBind(dep, visited);
                }
            }

            // 再遍历视觉树（覆盖控件模板内部元素）
            if (node is Visual || node is System.Windows.Media.Media3D.Visual3D)
            {
                int count = VisualTreeHelper.GetChildrenCount(node);
                for (int i = 0; i < count; i++)
                {
                    TraverseAndBind(VisualTreeHelper.GetChild(node, i), visited);
                }
            }
        }

        private static void LocalizeElement(DependencyObject node)
        {
            if ((bool)node.GetValue(IsLocalizedProperty))
                return;

            bool boundAny = false;

            TextBlock tb = node as TextBlock;
            if (tb != null && BindingOperations.GetBindingExpressionBase(tb, TextBlock.TextProperty) == null)
            {
                string key, suffix;
                if (TryResolveCaption(tb.Text, out key, out suffix))
                {
                    BindingOperations.SetBinding(tb, TextBlock.TextProperty, CreateBinding(key, suffix));
                    boundAny = true;
                }
            }

            HeaderedContentControl hcc = node as HeaderedContentControl;
            if (hcc != null && BindingOperations.GetBindingExpressionBase(hcc, HeaderedContentControl.HeaderProperty) == null)
            {
                string rawHeader = hcc.Header as string;
                string key, suffix;
                if (!string.IsNullOrEmpty(rawHeader) && TryResolveCaption(rawHeader, out key, out suffix))
                {
                    BindingOperations.SetBinding(hcc, HeaderedContentControl.HeaderProperty, CreateBinding(key, suffix));
                    boundAny = true;
                }
            }

            ContentControl cc = node as ContentControl;
            if (cc != null && BindingOperations.GetBindingExpressionBase(cc, ContentControl.ContentProperty) == null)
            {
                string rawContent = cc.Content as string;
                string key, suffix;
                if (!string.IsNullOrEmpty(rawContent) && TryResolveCaption(rawContent, out key, out suffix))
                {
                    BindingOperations.SetBinding(cc, ContentControl.ContentProperty, CreateBinding(key, suffix));
                    boundAny = true;
                }
            }

            FrameworkElement fe = node as FrameworkElement;
            if (fe != null && BindingOperations.GetBindingExpressionBase(fe, FrameworkElement.ToolTipProperty) == null)
            {
                string rawTip = fe.ToolTip as string;
                string key, suffix;
                if (!string.IsNullOrEmpty(rawTip) && TryResolveCaption(rawTip, out key, out suffix))
                {
                    BindingOperations.SetBinding(fe, FrameworkElement.ToolTipProperty, CreateBinding(key, suffix));
                    boundAny = true;
                }
            }

            if (boundAny)
            {
                node.SetValue(IsLocalizedProperty, true);
            }
        }

        private static bool TryResolveCaption(string raw, out string key, out string suffix)
        {
            key = null;
            suffix = string.Empty;
            if (string.IsNullOrWhiteSpace(raw))
                return false;

            string trimmed = raw.Trim();
            string core = trimmed;
            if (core.EndsWith(":", StringComparison.Ordinal) || core.EndsWith("：", StringComparison.Ordinal))
            {
                suffix = core[core.Length - 1].ToString();
                core = core.Substring(0, core.Length - 1).TrimEnd();
            }

            string mapped;
            if (StaticCaptionMap.TryGetValue(trimmed, out mapped))
            {
                key = mapped;
                suffix = string.Empty;
                return true;
            }
            if (StaticCaptionMap.TryGetValue(core, out mapped))
            {
                key = mapped;
                return true;
            }

            if (ContainsCjk(trimmed))
            {
                key = trimmed;
                suffix = string.Empty;
                return true;
            }

            return false;
        }

        private static bool ContainsCjk(string s)
        {
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c >= '\u4e00' && c <= '\u9fff')
                    return true;
            }
            return false;
        }

        private static Binding CreateBinding(string key, string suffix)
        {
            return new Binding(nameof(LocProxy.Revision))
            {
                Source = LocProxy.Instance,
                Mode = BindingMode.OneWay,
                Converter = TrValueConverter.Instance,
                ConverterParameter = new TrSpec(key, null, suffix)
            };
        }
    }
}
