using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Seprays.I18nTool.Services
{
    public class LanguagePackInfo : INotifyPropertyChanged
    {
        public string FilePath { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string NativeName { get; set; }
        public JObject MetaObject { get; set; }
        public Dictionary<string, string> Translations { get; set; } = new Dictionary<string, string>(StringComparer.Ordinal);
        public HashSet<string> NewlyAddedKeys { get; } = new HashSet<string>(StringComparer.Ordinal);

        private int _totalCount;
        public int TotalCount
        {
            get => _totalCount;
            set { _totalCount = value; OnPropertyChanged(nameof(TotalCount)); }
        }

        private int _newKeyCount;
        public int NewKeyCount
        {
            get => _newKeyCount;
            set { _newKeyCount = value; OnPropertyChanged(nameof(NewKeyCount)); }
        }

        private int _untranslatedCount;
        public int UntranslatedCount
        {
            get => _untranslatedCount;
            set { _untranslatedCount = value; OnPropertyChanged(nameof(UntranslatedCount)); }
        }

        private int _translatedThisRun;
        public int TranslatedThisRun
        {
            get => _translatedThisRun;
            set { _translatedThisRun = value; OnPropertyChanged(nameof(TranslatedThisRun)); }
        }

        private string _status = "就绪";
        public string Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(nameof(Status)); }
        }

        public bool IsDirty { get; set; }

        public void RecalculateCounts()
        {
            TotalCount = Translations.Count;
            UntranslatedCount = Translations.Values.Count(v => string.IsNullOrWhiteSpace(v));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string prop) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }

    public class TranslationRowItem : INotifyPropertyChanged
    {
        public string LangCode { get; set; }
        public string Key { get; set; }
        public bool IsNew { get; set; }

        private string _value;
        public string Value
        {
            get => _value;
            set
            {
                if (!string.Equals(_value, value, StringComparison.Ordinal))
                {
                    _value = value;
                    OnPropertyChanged(nameof(Value));
                    ValueEdited?.Invoke(this);
                }
            }
        }

        private string _status;
        public string Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(nameof(Status)); }
        }

        public event Action<TranslationRowItem> ValueEdited;
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string prop) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }

    /// <summary>
    /// 读写 ZMSYSTEM\Languages\*.json 语言包并同步至运行目录
    /// </summary>
    public static class LanguagePackManager
    {
        private static readonly UTF8Encoding Utf8Bom = new UTF8Encoding(true);

        public static List<LanguagePackInfo> LoadAllPacks(string solutionRoot)
        {
            string langDir = Path.Combine(solutionRoot, "ZMSYSTEM", "Languages");
            if (!Directory.Exists(langDir))
            {
                throw new DirectoryNotFoundException("未找到语言包目录：" + langDir);
            }

            var list = new List<LanguagePackInfo>();
            foreach (string file in Directory.GetFiles(langDir, "*.json").OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
            {
                string raw = File.ReadAllText(file, Encoding.UTF8);
                JObject root = JObject.Parse(raw);
                JObject meta = root["meta"] as JObject ?? new JObject();
                JObject trans = root["translations"] as JObject ?? new JObject();

                var info = new LanguagePackInfo
                {
                    FilePath = file,
                    Code = meta["code"]?.ToString() ?? Path.GetFileNameWithoutExtension(file),
                    Name = meta["name"]?.ToString() ?? Path.GetFileNameWithoutExtension(file),
                    NativeName = meta["nativeName"]?.ToString() ?? string.Empty,
                    MetaObject = meta
                };

                foreach (JProperty prop in trans.Properties())
                {
                    info.Translations[prop.Name] = prop.Value?.ToString() ?? string.Empty;
                }

                info.RecalculateCounts();
                list.Add(info);
            }
            return list;
        }

        /// <summary>
        /// 将提取出的源码词条合并到语言包中（绝不覆盖已有译文，严格保留大小写不敏感查重）
        /// </summary>
        public static int MergeExtractedKeys(LanguagePackInfo pack, HashSet<string> extractedKeys)
        {
            var existingCI = new HashSet<string>(pack.Translations.Keys, StringComparer.OrdinalIgnoreCase);
            int added = 0;
            foreach (string key in extractedKeys)
            {
                if (!existingCI.Contains(key))
                {
                    pack.Translations[key] = string.Empty;
                    pack.NewlyAddedKeys.Add(key);
                    existingCI.Add(key);
                    added++;
                }
            }
            pack.NewKeyCount = added;
            if (added > 0) pack.IsDirty = true;
            pack.RecalculateCounts();
            return added;
        }

        /// <summary>
        /// 以与 I18nSyncTool.ps1 完全一致的 UTF-8 BOM + 按键排序 JSON 格式原子写入
        /// </summary>
        public static void SavePack(LanguagePackInfo pack)
        {
            var sortedTranslations = new JObject();
            foreach (string key in pack.Translations.Keys.OrderBy(k => k, StringComparer.Ordinal))
            {
                sortedTranslations[key] = pack.Translations[key] ?? string.Empty;
            }

            var root = new JObject
            {
                ["meta"] = pack.MetaObject,
                ["translations"] = sortedTranslations
            };

            string json = root.ToString(Formatting.Indented) + Environment.NewLine;
            string tmpPath = pack.FilePath + ".tmp";
            File.WriteAllText(tmpPath, json, Utf8Bom);
            File.Copy(tmpPath, pack.FilePath, true);
            try { File.Delete(tmpPath); } catch { }

            pack.IsDirty = false;
            pack.RecalculateCounts();
        }

        /// <summary>
        /// 将最新语言包同步到 ZMSYSTEM\bin\Debug\Languages 与 bin\Release\Languages（若目录存在）
        /// </summary>
        public static int SyncToOutputDirectories(string solutionRoot, IEnumerable<LanguagePackInfo> packs)
        {
            string[] targetDirs =
            {
                Path.Combine(solutionRoot, "ZMSYSTEM", "bin", "Debug", "Languages"),
                Path.Combine(solutionRoot, "ZMSYSTEM", "bin", "Release", "Languages")
            };

            int syncedCount = 0;
            foreach (string dir in targetDirs)
            {
                if (!Directory.Exists(dir)) continue;
                foreach (var pack in packs)
                {
                    if (!File.Exists(pack.FilePath)) continue;
                    string dst = Path.Combine(dir, Path.GetFileName(pack.FilePath));
                    File.Copy(pack.FilePath, dst, true);
                    syncedCount++;
                }
            }
            return syncedCount;
        }
    }
}
