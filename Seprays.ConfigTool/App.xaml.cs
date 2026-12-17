using BlankApp1.Views;
using Prism.Ioc;
using Prism.Modularity;
using Seprays.ConfigTool.Views;
using Seprays.Model.Localization;
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;

namespace BlankApp1
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App
    {
        //0:中文，1：英文
        public static int languageIndex = 0;
        protected override Window CreateShell()
        {
            return Container.Resolve<LoginWindow>();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {

        }
        protected override void OnStartup(StartupEventArgs e)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string filePath = Path.Combine(baseDir, "Config", "language.ini");
            if (!File.Exists(filePath))
            {
                filePath = Path.Combine(Environment.CurrentDirectory, "Config", "language.ini");
            }
            string currentLanguage = OperateIniFile.Read("LANGUAGE", "CurrentLanguage", filePath);
            if (string.IsNullOrWhiteSpace(currentLanguage))
            {
                currentLanguage = Lang.DefaultLanguageCode;
            }

            string languagesDir = Path.Combine(baseDir, "Languages");
            Lang.Initialize(languagesDir, currentLanguage);
            Seprays.ConfigTool.Localization.AdaptiveUiManager.Initialize();
            languageIndex = Lang.IsDefaultChinese ? 0 : 1;
            Lang.LanguageChanged += _ =>
            {
                languageIndex = Lang.IsDefaultChinese ? 0 : 1;
            };

            base.OnStartup(e);
        }
    }
    public class OperateIniFile
    {


        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

        public static string Read(string section, string key, string filePath)
        {
            StringBuilder temp = new StringBuilder(255);
            GetPrivateProfileString(section, key, "", temp, 255, filePath);
            return temp.ToString();
        }

        public static void Write(string section, string key, string value, string filePath)
        {
            WritePrivateProfileString(section, key, value, filePath);
        }
    }
}
