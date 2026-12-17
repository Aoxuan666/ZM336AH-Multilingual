using Seprays.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;

namespace ZMSYSTEM.Language
{
    public class LanguageManager : INotifyPropertyChanged
    {
        private const string ResourceBaseName = "ZMSYSTEM.Language.LanguageResource";

        private ResourceManager _resourceManager;

        public event Action LanguageChanged;


        /// <summary>
        /// 懒加载
        /// </summary>
        private static readonly Lazy<LanguageManager> _lazy = new Lazy<LanguageManager>(() => new LanguageManager());
        public static LanguageManager Instance => _lazy.Value;
        public event PropertyChangedEventHandler PropertyChanged;

        public LanguageManager()
        {
            // 确保基础初始化
            _resourceManager = new ResourceManager(ResourceBaseName, typeof(LanguageManager).Assembly);

            string currentLanguage = GetCurrentLanguage();

            if (!string.IsNullOrEmpty(currentLanguage))
            {
                try
                {
                    var culture = new CultureInfo(currentLanguage);
                    ApplyCulture(culture);
                }
                catch (CultureNotFoundException)
                {
                    ApplyFallbackCulture();
                }
            }
            else
            {
                ApplyFallbackCulture();
            }
        }


        private void ApplyCulture(CultureInfo culture)
        {
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;

            // 确保资源管理器重新加载
            _resourceManager = new ResourceManager(ResourceBaseName, typeof(LanguageManager).Assembly);
        }


        private void RaiseLanguageChanged()
        {
            LanguageChanged?.Invoke();
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
        }

        // 回退文化设置
        private void ApplyFallbackCulture()
        {
            var fallbackCulture = new CultureInfo("zh-CN");
            CultureInfo.CurrentCulture = fallbackCulture;
            CultureInfo.CurrentUICulture = fallbackCulture;
        }

        public static string GetCurrentLanguage()
        {
            string filePath = Path.Combine(Environment.CurrentDirectory, "Config", "language.ini");
            string currentLanguage = OperateIniFile.Read("LANGUAGE", "CurrentLanguage", filePath);
            return currentLanguage;
        }

        public void ChangeLanguage(CultureInfo cultureInfo)
        {
            try
            {
                ApplyCulture(cultureInfo);

                string filePath = Path.Combine(Environment.CurrentDirectory, "Config", "language.ini");
                OperateIniFile.Write("LANGUAGE", "CurrentLanguage", cultureInfo.Name, filePath);

                //PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("item[]"));
                RaiseLanguageChanged();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Language change failed: {ex.Message}");
                ApplyFallbackCulture();
            }
        }


        // 添加空值保护
        public string this[string name]
        {
            get
            {
                if (_resourceManager == null)
                {
                    _resourceManager = new ResourceManager("ZMSYSTEM.Language.LanguageResource",
                        typeof(LanguageManager).Assembly);
                }

                if (name == null) throw new ArgumentNullException(nameof(name));

                try
                {
                    return _resourceManager?.GetString(name, CultureInfo.CurrentUICulture)
                        ?? $"MISSING:{name}";
                }
                catch (MissingManifestResourceException)
                {
                    return $"RESOURCE_ERROR:{name}";
                }
            }
        }
    }
}
