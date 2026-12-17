using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;

namespace ZMSYSTEM.Localization
{
    /// <summary>
    /// WPF XAML 中文直写多语言标记扩展：
    ///   Content="{lang:Tr 自动换刀}"
    ///   Content="{lang:Tr 打开, Ctx=盖板}"
    ///   Content="{lang:Tr '第一刀槽X位置[Left]'}"
    /// 支持任意特殊字符（括号、方括号、斜杠、冒号、换行），VS 设计器直显中文，运行期零重启热切换。
    /// </summary>
    [MarkupExtensionReturnType(typeof(object))]
    public class TrExtension : MarkupExtension
    {
        [ConstructorArgument("text")]
        public string Text { get; set; }

        /// <summary>可选上下文消歧标签（同中文多译场景）</summary>
        public string Ctx { get; set; }

        /// <summary>可选不参与翻译的固定后缀（如 ":"）</summary>
        public string Suffix { get; set; }

        public TrExtension() { }

        public TrExtension(string text)
        {
            Text = text;
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            string raw = Text ?? string.Empty;
            string suffix = Suffix ?? string.Empty;

            var pvt = serviceProvider?.GetService(typeof(IProvideValueTarget)) as IProvideValueTarget;
            if (pvt?.TargetObject is DependencyObject depObj && DesignerProperties.GetIsInDesignMode(depObj))
            {
                return raw + suffix;
            }

            if (pvt?.TargetProperty is System.Reflection.PropertyInfo pi && pi.PropertyType == typeof(string))
            {
                string translated = Seprays.Model.Localization.Lang.T(raw, Ctx);
                return string.IsNullOrEmpty(suffix) ? translated : (translated + suffix);
            }

            // 如果目标属性不是 DependencyProperty（例如 Setter.Value 延迟求值），返回 Binding 对象本身
            var binding = new Binding(nameof(LocProxy.Revision))
            {
                Source = LocProxy.Instance,
                Mode = BindingMode.OneWay,
                Converter = TrValueConverter.Instance,
                ConverterParameter = new TrSpec(raw, Ctx, suffix)
            };

            if (pvt?.TargetObject is Setter)
            {
                return binding;
            }

            return binding.ProvideValue(serviceProvider);
        }
    }
}
