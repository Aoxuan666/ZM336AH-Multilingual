using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Markup;

namespace ZMSYSTEM.Language
{
    public class LanguageManagerExtension : MarkupExtension
    {
        public string Key { get; set; }

        public LanguageManagerExtension(string key)
        {
            Key = key;
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return new Binding($"[{Key}]")
            {
                Source = LanguageManager.Instance,
                Mode = BindingMode.OneWay
            }.ProvideValue(serviceProvider);

            //var binding = new Binding($"[{Key}]")
            //{
            //    Source = LanguageManager.Instance,
            //    Mode = BindingMode.OneWay,
            //    UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            //};
            //return binding.ProvideValue(serviceProvider);
        }
    }

}
