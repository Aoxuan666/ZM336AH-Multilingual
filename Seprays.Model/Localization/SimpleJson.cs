using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Seprays.Model.Localization
{
    /// <summary>
    /// 零外部依赖的轻量 JSON 解析与序列化器（专门服务于外部语言包读写，避免 Newtonsoft.Json 版本冲突）
    /// </summary>
    internal static class SimpleJson
    {
        public static LanguagePack ParseLanguagePack(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return null;
            var parser = new Parser(json);
            var root = parser.ParseValue() as Dictionary<string, object>;
            if (root == null) return null;

            var pack = new LanguagePack();
            object metaObj;
            if (root.TryGetValue("meta", out metaObj) && metaObj is Dictionary<string, object> metaDict)
            {
                pack.Meta = new LanguageMeta
                {
                    Code = GetString(metaDict, "code", string.Empty),
                    Name = GetString(metaDict, "name", string.Empty),
                    NativeName = GetString(metaDict, "nativeName", string.Empty),
                    Version = GetString(metaDict, "version", "1.0.0"),
                    FontFamily = GetString(metaDict, "fontFamily", string.Empty),
                    FontScale = GetDouble(metaDict, "fontScale", 1.0),
                    Aliases = GetStringList(metaDict, "aliases")
                };
            }

            object transObj;
            if (root.TryGetValue("translations", out transObj) && transObj is Dictionary<string, object> transDict)
            {
                var map = new Dictionary<string, string>(transDict.Count, StringComparer.Ordinal);
                foreach (var kv in transDict)
                {
                    if (kv.Key != null && kv.Value != null)
                        map[kv.Key] = Convert.ToString(kv.Value, CultureInfo.InvariantCulture);
                }
                pack.Translations = map;
            }
            return pack;
        }

        public static string SerializeStringDictionary(IDictionary<string, string> dict)
        {
            var sb = new StringBuilder();
            sb.AppendLine("{");
            int i = 0;
            int total = dict.Count;
            foreach (var kv in dict)
            {
                i++;
                sb.Append("  ");
                AppendEscapedString(sb, kv.Key ?? string.Empty);
                sb.Append(": ");
                AppendEscapedString(sb, kv.Value ?? string.Empty);
                if (i < total) sb.Append(',');
                sb.AppendLine();
            }
            sb.Append("}");
            return sb.ToString();
        }

        public static string SerializeLanguagePack(LanguagePack pack)
        {
            var sb = new StringBuilder();
            var m = pack.Meta ?? new LanguageMeta();
            sb.AppendLine("{");
            sb.AppendLine("  \"meta\": {");
            sb.Append("    \"code\": "); AppendEscapedString(sb, m.Code ?? ""); sb.AppendLine(",");
            sb.Append("    \"name\": "); AppendEscapedString(sb, m.Name ?? ""); sb.AppendLine(",");
            sb.Append("    \"nativeName\": "); AppendEscapedString(sb, m.NativeName ?? ""); sb.AppendLine(",");
            sb.Append("    \"version\": "); AppendEscapedString(sb, m.Version ?? "1.0.0"); sb.AppendLine(",");
            sb.Append("    \"fontFamily\": "); AppendEscapedString(sb, m.FontFamily ?? ""); sb.AppendLine(",");
            sb.Append("    \"fontScale\": "); sb.Append(m.FontScale.ToString("0.##", CultureInfo.InvariantCulture)); sb.AppendLine(",");
            sb.Append("    \"aliases\": [");
            if (m.Aliases != null)
            {
                for (int i = 0; i < m.Aliases.Count; i++)
                {
                    if (i > 0) sb.Append(", ");
                    AppendEscapedString(sb, m.Aliases[i] ?? "");
                }
            }
            sb.AppendLine("]");
            sb.AppendLine("  },");
            sb.AppendLine("  \"translations\": {");
            var trans = pack.Translations ?? new Dictionary<string, string>();
            int idx = 0;
            int count = trans.Count;
            foreach (var kv in trans)
            {
                idx++;
                sb.Append("    ");
                AppendEscapedString(sb, kv.Key ?? "");
                sb.Append(": ");
                AppendEscapedString(sb, kv.Value ?? "");
                if (idx < count) sb.Append(',');
                sb.AppendLine();
            }
            sb.AppendLine("  }");
            sb.Append("}");
            return sb.ToString();
        }

        private static void AppendEscapedString(StringBuilder sb, string s)
        {
            sb.Append('"');
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\b': sb.Append("\\b"); break;
                    case '\f': sb.Append("\\f"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 0x20)
                            sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                        else
                            sb.Append(c);
                        break;
                }
            }
            sb.Append('"');
        }

        private static string GetString(Dictionary<string, object> dict, string key, string fallback)
        {
            object val;
            if (dict.TryGetValue(key, out val) && val != null)
                return Convert.ToString(val, CultureInfo.InvariantCulture);
            return fallback;
        }

        private static double GetDouble(Dictionary<string, object> dict, string key, double fallback)
        {
            object val;
            if (dict.TryGetValue(key, out val) && val != null)
            {
                double d;
                if (double.TryParse(Convert.ToString(val, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out d))
                    return d;
            }
            return fallback;
        }

        private static List<string> GetStringList(Dictionary<string, object> dict, string key)
        {
            var result = new List<string>();
            object val;
            if (dict.TryGetValue(key, out val) && val is List<object> list)
            {
                foreach (var item in list)
                {
                    if (item != null)
                        result.Add(Convert.ToString(item, CultureInfo.InvariantCulture));
                }
            }
            return result;
        }

        private sealed class Parser
        {
            private readonly string _s;
            private int _pos;

            public Parser(string s)
            {
                _s = s ?? string.Empty;
                _pos = 0;
                if (_s.Length > 0 && _s[0] == '\uFEFF') _pos = 1;
            }

            public object ParseValue()
            {
                SkipWs();
                if (_pos >= _s.Length) return null;
                char c = _s[_pos];
                if (c == '{') return ParseObject();
                if (c == '[') return ParseArray();
                if (c == '"') return ParseString();
                if (c == 't' && MatchLiteral("true")) return true;
                if (c == 'f' && MatchLiteral("false")) return false;
                if (c == 'n' && MatchLiteral("null")) return null;
                return ParseNumber();
            }

            private Dictionary<string, object> ParseObject()
            {
                var dict = new Dictionary<string, object>(StringComparer.Ordinal);
                _pos++; // '{'
                SkipWs();
                if (_pos < _s.Length && _s[_pos] == '}') { _pos++; return dict; }
                while (_pos < _s.Length)
                {
                    SkipWs();
                    if (_pos >= _s.Length || _s[_pos] != '"') break;
                    string key = ParseString();
                    SkipWs();
                    if (_pos < _s.Length && _s[_pos] == ':') _pos++;
                    object val = ParseValue();
                    dict[key] = val;
                    SkipWs();
                    if (_pos < _s.Length && _s[_pos] == ',') { _pos++; continue; }
                    if (_pos < _s.Length && _s[_pos] == '}') { _pos++; break; }
                    break;
                }
                return dict;
            }

            private List<object> ParseArray()
            {
                var list = new List<object>();
                _pos++; // '['
                SkipWs();
                if (_pos < _s.Length && _s[_pos] == ']') { _pos++; return list; }
                while (_pos < _s.Length)
                {
                    list.Add(ParseValue());
                    SkipWs();
                    if (_pos < _s.Length && _s[_pos] == ',') { _pos++; continue; }
                    if (_pos < _s.Length && _s[_pos] == ']') { _pos++; break; }
                    break;
                }
                return list;
            }

            private string ParseString()
            {
                _pos++; // opening '"'
                var sb = new StringBuilder();
                while (_pos < _s.Length)
                {
                    char c = _s[_pos++];
                    if (c == '"') break;
                    if (c == '\\' && _pos < _s.Length)
                    {
                        char esc = _s[_pos++];
                        switch (esc)
                        {
                            case '"': sb.Append('"'); break;
                            case '\\': sb.Append('\\'); break;
                            case '/': sb.Append('/'); break;
                            case 'b': sb.Append('\b'); break;
                            case 'f': sb.Append('\f'); break;
                            case 'n': sb.Append('\n'); break;
                            case 'r': sb.Append('\r'); break;
                            case 't': sb.Append('\t'); break;
                            case 'u':
                                if (_pos + 4 <= _s.Length)
                                {
                                    int code;
                                    if (int.TryParse(_s.Substring(_pos, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out code))
                                        sb.Append((char)code);
                                    _pos += 4;
                                }
                                break;
                            default:
                                sb.Append(esc);
                                break;
                        }
                    }
                    else
                    {
                        sb.Append(c);
                    }
                }
                return sb.ToString();
            }

            private object ParseNumber()
            {
                int start = _pos;
                while (_pos < _s.Length && "0123456789+-.eE".IndexOf(_s[_pos]) >= 0) _pos++;
                string token = _s.Substring(start, _pos - start);
                double d;
                if (double.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out d))
                    return d;
                return 0.0;
            }

            private bool MatchLiteral(string lit)
            {
                if (_pos + lit.Length <= _s.Length && string.Compare(_s, _pos, lit, 0, lit.Length, StringComparison.Ordinal) == 0)
                {
                    _pos += lit.Length;
                    return true;
                }
                return false;
            }

            private void SkipWs()
            {
                while (_pos < _s.Length && char.IsWhiteSpace(_s[_pos])) _pos++;
            }
        }
    }
}
