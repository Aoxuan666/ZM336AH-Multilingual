using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Threading;
using Seprays.Model.Localization;

namespace ZMSYSTEM.Localization
{
    /// <summary>
    /// WPF 热刷新代理单例：通过递增 Revision 触发所有 {lang:Tr ...} 绑定实时刷新，
    /// 彻底规避 WPF PropertyPath 索引器对特殊字符（[ ] ( ) / , : 换行）的语法限制。
    /// </summary>
    public sealed class LocProxy : INotifyPropertyChanged
    {
        public static LocProxy Instance { get; } = new LocProxy();

        private int _revision;
        public int Revision
        {
            get { return _revision; }
            private set
            {
                _revision = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Revision)));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private LocProxy()
        {
            Lang.LanguageChanged += OnLanguageChanged;
        }

        private void OnLanguageChanged(LanguageMeta meta)
        {
            Dispatcher dispatcher = Application.Current != null ? Application.Current.Dispatcher : null;
            if (dispatcher == null || dispatcher.CheckAccess())
            {
                Revision++;
            }
            else
            {
                dispatcher.BeginInvoke(new Action(() => Revision++));
            }
        }
    }

    internal sealed class TrSpec
    {
        public string Text { get; }
        public string Ctx { get; }
        public string Suffix { get; }

        public TrSpec(string text, string ctx, string suffix)
        {
            Text = text ?? string.Empty;
            Ctx = ctx;
            Suffix = suffix ?? string.Empty;
        }
    }

    internal sealed class TrValueConverter : IValueConverter
    {
        public static readonly TrValueConverter Instance = new TrValueConverter();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var spec = parameter as TrSpec;
            if (spec == null) return string.Empty;
            string translated = Lang.T(spec.Text, spec.Ctx);
            return string.IsNullOrEmpty(spec.Suffix) ? translated : (translated + spec.Suffix);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}
