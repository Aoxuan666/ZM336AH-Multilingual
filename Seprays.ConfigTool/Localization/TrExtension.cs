using System;
using System.ComponentModel;
using System.Reflection;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using Seprays.Model.Localization;

namespace Seprays.ConfigTool.Localization
{
    [MarkupExtensionReturnType(typeof(object))]
    public class TrExtension : MarkupExtension
    {
        [ConstructorArgument("text")]
        public string Text { get; set; }

        public string Ctx { get; set; }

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

            if (pvt?.TargetProperty is PropertyInfo pi && pi.PropertyType == typeof(string))
            {
                string translated = Lang.T(raw, Ctx);
                return string.IsNullOrEmpty(suffix) ? translated : (translated + suffix);
            }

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
