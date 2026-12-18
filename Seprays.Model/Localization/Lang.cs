using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Seprays.Model.Localization
{
    /// <summary>
    /// 全局统一多语言静态门面
    /// 核心原则：
    ///   1. 源码中只写中文原文（Lang.T("左平台移动到安全位")）；
    ///   2. 简体中文为内置基准语言，零查表开销；
    ///   3. 其他语言通过运行目录 Languages\*.json 外部语言包热加载动态切换；
    ///   4. 切换语言绝不修改线程 CultureInfo.CurrentCulture，杜绝跨区域日期/数字解析异常。
    /// </summary>
    public static class Lang
    {
        public const string DefaultLanguageCode = "zh-CN";

        private static readonly object SyncRoot = new object();
        private static readonly LanguageMeta BuiltInChineseMeta = new LanguageMeta
        {
            Code = DefaultLanguageCode,
            Name = "简体中文",
            NativeName = "简体中文",
            Version = "builtin",
            Aliases = new List<string> { "zh", "zh-Hans", "cn", "0" }
        };

        // 不可变词典快照：多线程高并发读完全无锁（忽略英文大小写，兼容 MARK/Mark/mark）
        private static volatile Dictionary<string, string> _translations = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private static volatile LanguageMeta _currentMeta = BuiltInChineseMeta;
        private static volatile bool _isDefaultChinese = true;
        private static string _languagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Languages");

        private static List<LanguageMeta> _availableLanguages = new List<LanguageMeta> { BuiltInChineseMeta };
        private static readonly Dictionary<string, string> _codeToFilePath = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, LanguagePack> _embeddedPacks = new Dictionary<string, LanguagePack>(StringComparer.OrdinalIgnoreCase);
        private static Assembly _embeddedPackAssembly;
        private static readonly ConcurrentDictionary<System.Enum, string> EnumDescCache = new ConcurrentDictionary<System.Enum, string>();
        private static readonly ConcurrentDictionary<string, byte> MissingKeys = new ConcurrentDictionary<string, byte>(StringComparer.Ordinal);

        /// <summary>是否采集运行期间未命中翻译的中文词条（开发/联调时可打开，退出时调用 FlushMissingKeys 导出）</summary>
        public static bool RecordMissingKeys { get; set; } = false;

        /// <summary>当前生效语言代码（如 "zh-CN"、"en-US"、"vi-VN"）</summary>
        public static string CurrentCode => _currentMeta.Code;

        /// <summary>当前语言元数据</summary>
        public static LanguageMeta CurrentMeta => _currentMeta;

        /// <summary>当前是否为内置简体中文</summary>
        public static bool IsDefaultChinese => _isDefaultChinese;

        /// <summary>所有可用语言（内置简体中文 + Languages 目录下全部有效 JSON 语言包）</summary>
        public static IReadOnlyList<LanguageMeta> AvailableLanguages
        {
            get
            {
                lock (SyncRoot)
                {
                    return _availableLanguages.ToList().AsReadOnly();
                }
            }
        }

        /// <summary>语言切换完成后广播事件（供 WPF / WinForms 适配层订阅实时热刷新）</summary>
        public static event Action<LanguageMeta> LanguageChanged;

        static Lang()
        {
            try
            {
                AttachEdgeFoundBridge();
            }
            catch
            {
                // 独立宿主未部署 Seprays.EdgeFound.dll 时忽略桥接，不影响主程序多语言运行
            }
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        private static void AttachEdgeFoundBridge()
        {
            Seprays.EdgeFound.EdgeFoundLang.Configure(s => T(s));
            LanguageChanged += _ => Seprays.EdgeFound.EdgeFoundLang.NotifyLanguageChanged();
        }

        /// <summary>
        /// 应用启动时调用：扫描内置回退语言包与外部 Languages 目录并加载持久化语言（兼容旧 "en" / "0" / "1"）
        /// </summary>
        public static void Initialize(string languagesDirectory, string initialLanguageCode)
        {
            Initialize(languagesDirectory, initialLanguageCode, null);
        }

        /// <summary>
        /// 应用启动时调用：支持注册内嵌语言包程序集作为防过期/防缺失兜底，
        /// 若磁盘旧版语言包缺失词条或版本号低于内嵌语言包，自动以内嵌新版兜底修复，同时保留新版外部自定义词条。
        /// </summary>
        public static void Initialize(string languagesDirectory, string initialLanguageCode, Assembly embeddedPackAssembly)
        {
            lock (SyncRoot)
            {
                if (!string.IsNullOrWhiteSpace(languagesDirectory))
                    _languagesDir = languagesDirectory;

                if (embeddedPackAssembly != null)
                {
                    _embeddedPackAssembly = embeddedPackAssembly;
                    LoadEmbeddedPacksLocked(embeddedPackAssembly);
                }

                ScanLanguagePacksLocked();
            }

            Switch(string.IsNullOrWhiteSpace(initialLanguageCode) ? DefaultLanguageCode : initialLanguageCode);
        }

        /// <summary>重新扫描 Languages 目录（支持运行期热投放新语言包）</summary>
        public static void RefreshLanguagePacks()
        {
            lock (SyncRoot)
            {
                ScanLanguagePacksLocked();
            }
        }

        /// <summary>
        /// 切换当前语言（线程安全；不修改 CultureInfo.CurrentCulture）
        /// </summary>
        public static bool Switch(string languageCodeOrAlias)
        {
            LanguageMeta targetMeta;
            Dictionary<string, string> targetDict;
            bool isZh;

            lock (SyncRoot)
            {
                string req = (languageCodeOrAlias ?? string.Empty).Trim();
                if (string.IsNullOrEmpty(req) || IsMatchMeta(BuiltInChineseMeta, req))
                {
                    targetMeta = BuiltInChineseMeta;
                    targetDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    isZh = true;
                }
                else
                {
                    // 兼容旧配置中的数字索引 "1" -> 首个非中文语言包(通常为 en-US)
                    LanguageMeta matched = _availableLanguages.FirstOrDefault(m => IsMatchMeta(m, req));
                    if (matched == null && req == "1")
                    {
                        matched = _availableLanguages.FirstOrDefault(m => !string.Equals(m.Code, DefaultLanguageCode, StringComparison.OrdinalIgnoreCase));
                    }

                    string filePath = null;
                    bool hasDisk = matched != null && _codeToFilePath.TryGetValue(matched.Code, out filePath) && File.Exists(filePath);
                    LanguagePack embeddedPack = null;
                    bool hasEmbedded = matched != null && _embeddedPacks.TryGetValue(matched.Code, out embeddedPack) && embeddedPack != null;

                    if (matched == null || (!hasDisk && !hasEmbedded))
                    {
                        targetMeta = BuiltInChineseMeta;
                        targetDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        isZh = true;
                    }
                    else
                    {
                        LanguagePack diskPack = hasDisk ? LoadPackFile(filePath) : null;
                        if (diskPack == null && embeddedPack == null)
                            return false;

                        targetDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        if (diskPack != null && embeddedPack != null)
                        {
                            // 若磁盘语言包版本 >= 内嵌版本：内嵌垫底补齐缺词，磁盘覆盖保留现场自定义翻译；
                            // 若磁盘语言包版本更旧（例如旧构建目录残留的 en-US.json）：磁盘垫底，内嵌新版覆盖修复过期/错误词条！
                            int cmp = CompareVersion(diskPack.Meta?.Version, embeddedPack.Meta?.Version);
                            if (cmp >= 0)
                            {
                                MergeInto(targetDict, embeddedPack.Translations);
                                MergeInto(targetDict, diskPack.Translations);
                                targetMeta = diskPack.Meta ?? embeddedPack.Meta ?? matched;
                            }
                            else
                            {
                                MergeInto(targetDict, diskPack.Translations);
                                MergeInto(targetDict, embeddedPack.Translations);
                                targetMeta = embeddedPack.Meta ?? diskPack.Meta ?? matched;
                            }
                        }
                        else if (diskPack != null)
                        {
                            MergeInto(targetDict, diskPack.Translations);
                            targetMeta = diskPack.Meta ?? matched;
                        }
                        else
                        {
                            MergeInto(targetDict, embeddedPack.Translations);
                            targetMeta = embeddedPack.Meta ?? matched;
                        }
                        isZh = false;
                    }
                }

                _translations = targetDict;
                _currentMeta = targetMeta;
                _isDefaultChinese = isZh;
                MissingKeys.Clear();
            }

            var handler = LanguageChanged;
            if (handler != null)
            {
                foreach (Action<LanguageMeta> sub in handler.GetInvocationList())
                {
                    try { sub(targetMeta); } catch { }
                }
            }
            return true;
        }

        /// <summary>
        /// 翻译单条中文原文（高频无锁 O(1)）
        /// </summary>
        public static string T(string zhText, string ctx = null)
        {
            if (string.IsNullOrEmpty(zhText) || _isDefaultChinese)
                return zhText ?? string.Empty;

            var dict = _translations;
            string translated;

            if (!string.IsNullOrEmpty(ctx))
            {
                string ctxKey = ctx + "|" + zhText;
                if (dict.TryGetValue(ctxKey, out translated) && !string.IsNullOrEmpty(translated))
                    return translated;
            }

            if (dict.TryGetValue(zhText, out translated) && !string.IsNullOrEmpty(translated))
                return translated;

            // 兼容尾随空格/换行差异的宽松回退，避免多一个空格就漏翻
            string trimmed = zhText.Trim();
            if (trimmed.Length != zhText.Length && trimmed.Length > 0)
            {
                if (!string.IsNullOrEmpty(ctx) && dict.TryGetValue(ctx + "|" + trimmed, out translated) && !string.IsNullOrEmpty(translated))
                    return PreserveOuterWhitespace(zhText, translated);
                if (dict.TryGetValue(trimmed, out translated) && !string.IsNullOrEmpty(translated))
                    return PreserveOuterWhitespace(zhText, translated);
            }

            if (RecordMissingKeys)
            {
                string missKey = string.IsNullOrEmpty(ctx) ? zhText : (ctx + "|" + zhText);
                MissingKeys.TryAdd(missKey, 0);
            }
            return zhText;
        }

        /// <summary>
        /// 带占位符格式化翻译（如 Lang.F("左平台换刀失败，错误原因：{0}", msg)）
        /// 内置 FormatException 保护：防止外部翻译写错占位符导致程序崩溃。
        /// </summary>
        public static string F(string zhFormat, params object[] args)
        {
            return FWithContext(null, zhFormat, args);
        }

        public static string FWithContext(string ctx, string zhFormat, params object[] args)
        {
            if (string.IsNullOrEmpty(zhFormat))
                return string.Empty;

            string template = T(zhFormat, ctx);
            if (args == null || args.Length == 0)
                return template;

            try
            {
                return string.Format(CultureInfo.InvariantCulture, template, args);
            }
            catch (FormatException)
            {
                try { return string.Format(CultureInfo.InvariantCulture, zhFormat, args); }
                catch { return zhFormat; }
            }
        }

        /// <summary>
        /// 统一枚举本地化（基于 [Description("中文")] 自动查外部语言包）
        /// </summary>
        public static string Enum(System.Enum enumValue)
        {
            if (enumValue == null) return string.Empty;
            string zhDesc = EnumDescCache.GetOrAdd(enumValue, GetRawChineseDescription);
            return T(zhDesc);
        }

        /// <summary>
        /// 按 SystemErr 整数错误码获取本地化描述
        /// </summary>
        public static string Error(int errCode)
        {
            if (System.Enum.IsDefined(typeof(SystemErr), errCode))
            {
                return Enum((SystemErr)errCode);
            }
            return F("未知错误码：{0}", errCode);
        }

        /// <summary>
        /// 导出运行期间收集到的未翻译中文词条到 Languages\_missing_{code}.json
        /// </summary>
        public static void FlushMissingKeys()
        {
            if (_isDefaultChinese || MissingKeys.IsEmpty) return;
            try
            {
                if (!Directory.Exists(_languagesDir)) Directory.CreateDirectory(_languagesDir);
                string path = Path.Combine(_languagesDir, "_missing_" + _currentMeta.Code + ".json");
                var dict = new SortedDictionary<string, string>(StringComparer.Ordinal);
                foreach (string k in MissingKeys.Keys) dict[k] = string.Empty;
                File.WriteAllText(path, SimpleJson.SerializeStringDictionary(dict), new UTF8Encoding(true));
            }
            catch { }
        }

        private static string PreserveOuterWhitespace(string original, string translated)
        {
            int start = 0;
            while (start < original.Length && char.IsWhiteSpace(original[start])) start++;
            int end = original.Length - 1;
            while (end >= start && char.IsWhiteSpace(original[end])) end--;
            string prefix = start > 0 ? original.Substring(0, start) : string.Empty;
            string suffix = end < original.Length - 1 ? original.Substring(end + 1) : string.Empty;
            return prefix + translated + suffix;
        }

        private static string GetRawChineseDescription(System.Enum value)
        {
            FieldInfo fi = value.GetType().GetField(value.ToString());
            if (fi != null)
            {
                var attr = fi.GetCustomAttribute<DescriptionAttribute>();
                if (attr != null && !string.IsNullOrEmpty(attr.Description))
                    return attr.Description;
            }
            return value.ToString();
        }

        private static void LoadEmbeddedPacksLocked(Assembly assembly)
        {
            _embeddedPacks.Clear();
            if (assembly == null) return;
            try
            {
                foreach (string resName in assembly.GetManifestResourceNames().OrderBy(n => n, StringComparer.OrdinalIgnoreCase))
                {
                    if (!resName.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
                        continue;
                    if (resName.IndexOf(".Languages.", StringComparison.OrdinalIgnoreCase) < 0)
                        continue;

                    using (Stream stream = assembly.GetManifestResourceStream(resName))
                    {
                        if (stream == null) continue;
                        using (var reader = new StreamReader(stream, Encoding.UTF8, true))
                        {
                            var pack = SimpleJson.ParseLanguagePack(reader.ReadToEnd());
                            if (pack?.Meta == null || string.IsNullOrWhiteSpace(pack.Meta.Code))
                                continue;
                            if (string.Equals(pack.Meta.Code, DefaultLanguageCode, StringComparison.OrdinalIgnoreCase))
                                continue;
                            _embeddedPacks[pack.Meta.Code] = pack;
                        }
                    }
                }
            }
            catch
            {
            }
        }

        private static void MergeInto(Dictionary<string, string> dest, Dictionary<string, string> src)
        {
            if (src == null) return;
            foreach (var kv in src)
            {
                if (!string.IsNullOrEmpty(kv.Value))
                    dest[kv.Key] = kv.Value;
            }
        }

        private static int CompareVersion(string v1, string v2)
        {
            Version p1 = ParsePackVersion(v1);
            Version p2 = ParsePackVersion(v2);
            if (p1 != null && p2 != null) return p1.CompareTo(p2);
            if (p1 != null) return 1;
            if (p2 != null) return -1;
            return string.Compare(v1 ?? string.Empty, v2 ?? string.Empty, StringComparison.OrdinalIgnoreCase);
        }

        private static Version ParsePackVersion(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;
            string s = raw.Trim();
            if (s.StartsWith("v", StringComparison.OrdinalIgnoreCase)) s = s.Substring(1);
            int dash = s.IndexOf('-');
            if (dash > 0) s = s.Substring(0, dash);
            Version parsed;
            return Version.TryParse(s, out parsed) ? parsed : null;
        }

        private static void ScanLanguagePacksLocked()
        {
            _availableLanguages = new List<LanguageMeta> { BuiltInChineseMeta };
            _codeToFilePath.Clear();
            var seenCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { DefaultLanguageCode };

            if (Directory.Exists(_languagesDir))
            {
                foreach (string file in Directory.GetFiles(_languagesDir, "*.json", SearchOption.TopDirectoryOnly).OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
                {
                    string fileName = Path.GetFileName(file);
                    if (fileName.StartsWith("_", StringComparison.Ordinal))
                        continue;

                    var pack = LoadPackFile(file);
                    if (pack == null || pack.Meta == null || string.IsNullOrWhiteSpace(pack.Meta.Code))
                        continue;

                    if (seenCodes.Contains(pack.Meta.Code))
                        continue;

                    _codeToFilePath[pack.Meta.Code] = file;
                    seenCodes.Add(pack.Meta.Code);
                    _availableLanguages.Add(pack.Meta);
                }
            }

            foreach (var kv in _embeddedPacks.OrderBy(p => p.Key, StringComparer.OrdinalIgnoreCase))
            {
                if (seenCodes.Contains(kv.Key)) continue;
                seenCodes.Add(kv.Key);
                _availableLanguages.Add(kv.Value.Meta);
            }
        }

        private static LanguagePack LoadPackFile(string filePath)
        {
            try
            {
                string json = File.ReadAllText(filePath, Encoding.UTF8);
                return SimpleJson.ParseLanguagePack(json);
            }
            catch
            {
                return null;
            }
        }

        private static bool IsMatchMeta(LanguageMeta meta, string codeOrAlias)
        {
            if (string.Equals(meta.Code, codeOrAlias, StringComparison.OrdinalIgnoreCase))
                return true;
            if (meta.Aliases != null && meta.Aliases.Any(a => string.Equals(a, codeOrAlias, StringComparison.OrdinalIgnoreCase)))
                return true;
            return false;
        }
    }
}
