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
        /// 应用启动时调用：扫描 Languages 目录并加载持久化语言（兼容旧 "en" / "0" / "1"）
        /// </summary>
        public static void Initialize(string languagesDirectory, string initialLanguageCode)
        {
            lock (SyncRoot)
            {
                if (!string.IsNullOrWhiteSpace(languagesDirectory))
                    _languagesDir = languagesDirectory;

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

                    string filePath;
                    if (matched == null || !_codeToFilePath.TryGetValue(matched.Code, out filePath) || !File.Exists(filePath))
                    {
                        targetMeta = BuiltInChineseMeta;
                        targetDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        isZh = true;
                    }
                    else
                    {
                        var pack = LoadPackFile(filePath);
                        if (pack == null)
                            return false;

                        targetMeta = pack.Meta ?? matched;
                        targetDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        if (pack.Translations != null)
                        {
                            foreach (var kv in pack.Translations)
                                targetDict[kv.Key] = kv.Value;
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

        private static void ScanLanguagePacksLocked()
        {
            _availableLanguages = new List<LanguageMeta> { BuiltInChineseMeta };
            _codeToFilePath.Clear();

            if (!Directory.Exists(_languagesDir))
                return;

            foreach (string file in Directory.GetFiles(_languagesDir, "*.json", SearchOption.TopDirectoryOnly).OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
            {
                string fileName = Path.GetFileName(file);
                if (fileName.StartsWith("_", StringComparison.Ordinal))
                    continue;

                var pack = LoadPackFile(file);
                if (pack == null || pack.Meta == null || string.IsNullOrWhiteSpace(pack.Meta.Code))
                    continue;

                if (string.Equals(pack.Meta.Code, DefaultLanguageCode, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (!_codeToFilePath.ContainsKey(pack.Meta.Code))
                {
                    _codeToFilePath[pack.Meta.Code] = file;
                    _availableLanguages.Add(pack.Meta);
                }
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
