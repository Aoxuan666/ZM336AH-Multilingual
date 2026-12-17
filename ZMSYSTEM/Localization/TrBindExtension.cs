using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using Newtonsoft.Json.Linq;
using Seprays.Model.Localization;

namespace ZMSYSTEM.Localization
{
    public enum TrBindKind
    {
        /// <summary>常规动态文本（如 IO 名称、配置名称）</summary>
        Text = 0,
        /// <summary>切割档案刀路类别（兼容旧档案多语种/符号写法，统一归一化后再翻译）</summary>
        CutType = 1
    }

    /// <summary>
    /// 支持运行期语言热切换的数据绑定多语言标记扩展：
    ///   Content="{lang:TrBind name}"
    ///   Content="{lang:TrBind GATEGORY, Kind=CutType}"
    /// 内部构建 MultiBinding(源属性 + LocProxy.Instance.Revision)，
    /// 不修改底层 DataTable / IOConfig 原始值，切换语言时实时刷新界面显示。
    /// </summary>
    [MarkupExtensionReturnType(typeof(object))]
    public class TrBindExtension : MarkupExtension
    {
        [ConstructorArgument("path")]
        public string Path { get; set; }

        public TrBindKind Kind { get; set; } = TrBindKind.Text;

        public TrBindExtension() { }

        public TrBindExtension(string path)
        {
            Path = path;
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            var pvt = serviceProvider?.GetService(typeof(IProvideValueTarget)) as IProvideValueTarget;
            if (pvt?.TargetObject is DependencyObject depObj && DesignerProperties.GetIsInDesignMode(depObj))
            {
                return Path ?? string.Empty;
            }

            var mb = new MultiBinding
            {
                Mode = BindingMode.OneWay,
                Converter = TrBindMultiConverter.Instance,
                ConverterParameter = Kind
            };
            mb.Bindings.Add(new Binding(Path ?? string.Empty) { Mode = BindingMode.OneWay });
            mb.Bindings.Add(new Binding(nameof(LocProxy.Revision))
            {
                Source = LocProxy.Instance,
                Mode = BindingMode.OneWay
            });

            if (pvt?.TargetObject is Setter)
            {
                return mb;
            }

            return mb.ProvideValue(serviceProvider);
        }
    }

    public sealed class TrBindMultiConverter : IMultiValueConverter
    {
        public static readonly TrBindMultiConverter Instance = new TrBindMultiConverter();

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values == null || values.Length == 0 || values[0] == null || values[0] == DependencyProperty.UnsetValue)
            {
                return string.Empty;
            }

            string raw = values[0].ToString();
            TrBindKind kind = parameter is TrBindKind ? (TrBindKind)parameter : TrBindKind.Text;
            return kind == TrBindKind.CutType
                ? TrBindHelper.TranslateCutType(raw)
                : TrBindHelper.TranslateText(raw);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    public static class TrBindHelper
    {
        private static readonly string[] CanonicalCutTypeKeys =
        {
            "线", "点", "弧", "圆", "L型1", "L型2", "U型1", "U型2", "U型3", "检测"
        };

        private static readonly object CutTypeMapLock = new object();
        private static volatile Dictionary<string, string> _cutTypeReverseMap;

        /// <summary>
        /// 翻译动态文本（如 SystemIo.xml 中的 IO 名称）
        /// </summary>
        public static string TranslateText(string raw)
        {
            if (string.IsNullOrEmpty(raw))
                return string.Empty;

            if (Lang.IsDefaultChinese)
                return raw;

            string translated = Lang.T(raw);
            if (!string.Equals(translated, raw, StringComparison.Ordinal))
                return translated;

            string trimmed = raw.Trim();
            if (!string.Equals(trimmed, raw, StringComparison.Ordinal))
            {
                string trimmedTranslated = Lang.T(trimmed);
                if (!string.Equals(trimmedTranslated, trimmed, StringComparison.Ordinal))
                    return trimmedTranslated;
            }

            return raw;
        }

        /// <summary>
        /// 翻译切割档案的刀路类别：
        /// 兼容任意语种下保存的历史切割档案（中/英/越/俄/日/韩/德/法/西/葡/波/泰/印/阿及符号写法），
        /// 先归一化为基准中文键，再通过 Lang.T 输出当前语言文本。
        /// </summary>
        public static string TranslateCutType(string raw)
        {
            if (string.IsNullOrEmpty(raw))
                return string.Empty;

            string trimmed = raw.Trim();
            if (string.IsNullOrEmpty(trimmed))
                return string.Empty;

            if (string.Equals(trimmed, "M", StringComparison.Ordinal))
                return "M";

            string baseKey = NormalizeCutTypeBaseKey(trimmed);
            return Lang.T(baseKey);
        }

        public static string NormalizeCutTypeBaseKey(string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            var map = GetCutTypeReverseMap();
            string canonical;
            if (map.TryGetValue(text, out canonical))
            {
                return canonical;
            }
            return text;
        }

        private static Dictionary<string, string> GetCutTypeReverseMap()
        {
            var map = _cutTypeReverseMap;
            if (map != null) return map;

            lock (CutTypeMapLock)
            {
                if (_cutTypeReverseMap != null)
                    return _cutTypeReverseMap;

                var built = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    // 中文与符号别名
                    ["线"] = "线",
                    ["直线"] = "线",
                    ["点"] = "点",
                    ["弧"] = "弧",
                    ["圆弧"] = "弧",
                    ["圆"] = "圆",
                    ["L型1"] = "L型1",
                    ["L型2"] = "L型2",
                    ["U型1"] = "U型1",
                    ["U型2"] = "U型2",
                    ["U型3"] = "U型3",
                    ["⨆型1"] = "U型1",
                    ["⨆型2"] = "U型2",
                    ["⨆型3"] = "U型3",
                    ["检测"] = "检测",

                    // 历史英文写法别名
                    ["Line"] = "线",
                    ["Point"] = "点",
                    ["Arc"] = "弧",
                    ["Circle"] = "圆",
                    ["L-Type 1"] = "L型1",
                    ["L Type1"] = "L型1",
                    ["L-Shape 1"] = "L型1",
                    ["L-Type 2"] = "L型2",
                    ["L Type2"] = "L型2",
                    ["L-Shape 2"] = "L型2",
                    ["U-Type 1"] = "U型1",
                    ["U Type1"] = "U型1",
                    ["U-Shape 1"] = "U型1",
                    ["U-Type 2"] = "U型2",
                    ["U Type2"] = "U型2",
                    ["U-Shape 2"] = "U型2",
                    ["U-Type 3"] = "U型3",
                    ["U Type3"] = "U型3",
                    ["U-Shape 3"] = "U型3",
                    ["Inspect"] = "检测",
                    ["Inspection"] = "检测",
                    ["Detect"] = "检测"
                };

                // 扫描运行目录 Languages\*.json 中全部语种对 10 个基准刀路类型的译文，支持跨任意语言反向归一化
                try
                {
                    string langDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Languages");
                    if (Directory.Exists(langDir))
                    {
                        foreach (string file in Directory.GetFiles(langDir, "*.json"))
                        {
                            try
                            {
                                string jsonText = File.ReadAllText(file);
                                JObject root = JObject.Parse(jsonText);
                                JObject translations = root["translations"] as JObject;
                                if (translations == null) continue;

                                foreach (string baseKey in CanonicalCutTypeKeys)
                                {
                                    JToken tok = translations[baseKey];
                                    if (tok != null)
                                    {
                                        string val = tok.ToString().Trim();
                                        if (!string.IsNullOrEmpty(val) && !built.ContainsKey(val))
                                        {
                                            built[val] = baseKey;
                                        }
                                    }
                                }

                                // 同步处理 ⨆型1/2/3 对应的历史译文
                                string[] uSymbolKeys = { "⨆型1", "⨆型2", "⨆型3" };
                                string[] uTargetKeys = { "U型1", "U型2", "U型3" };
                                for (int i = 0; i < uSymbolKeys.Length; i++)
                                {
                                    JToken tok = translations[uSymbolKeys[i]];
                                    if (tok != null)
                                    {
                                        string val = tok.ToString().Trim();
                                        if (!string.IsNullOrEmpty(val) && !built.ContainsKey(val))
                                        {
                                            built[val] = uTargetKeys[i];
                                        }
                                    }
                                }
                            }
                            catch { }
                        }
                    }
                }
                catch { }

                _cutTypeReverseMap = built;
                return built;
            }
        }
    }
}
