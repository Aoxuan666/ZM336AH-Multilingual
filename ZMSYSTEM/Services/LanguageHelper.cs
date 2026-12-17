using System.IO;
using Seprays.Model.Localization;

namespace ZMSYSTEM.Services
{
    /// <summary>
    /// 兼容层：已全面迁移至 Seprays.Model.Localization.Lang（外部 JSON 语言包架构）。
    /// </summary>
    class LanguageHelper
    {
        public static void LoadLanguageFile(string languagefileName)
        {
            if (string.IsNullOrWhiteSpace(languagefileName)) return;
            Lang.Switch(Path.GetFileNameWithoutExtension(languagefileName));
        }

        public static string LocalStr(string sKey)
        {
            return Lang.T(sKey);
        }

        public static void ChangeLanguage(string languageCode)
        {
            Lang.Switch(languageCode);
        }
    }
}
