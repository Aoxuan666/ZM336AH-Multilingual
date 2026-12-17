using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Seprays.I18nTool.Services
{
    /// <summary>
    /// 多引擎自动翻译器：
    /// 1. 免费在线多线路：Google Translate (主) + MyMemory (备)
    /// 2. AI 大模型：任意 OpenAI 兼容接口 (DeepSeek / 通义千问 / OpenAI 等)
    /// 内置工业占位符保护 ({0}、\r\n、ErrID:-xxx、--> 等)，避免破坏代码格式串。
    /// </summary>
    public sealed class TranslationEngine
    {
        private static readonly HttpClient Http = CreateHttpClient();

        private static readonly Regex PlaceholderRegex = new Regex(
            @"(\{\d+(?::[^}]+)?\}|\\r\\n|\\n|\r\n|\n|ErrID:-?\d+\s*)",
            RegexOptions.Compiled);

        private static HttpClient CreateHttpClient()
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            var client = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(25)
            };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
            return client;
        }

        public static string MapToGoogleLangCode(string packCode)
        {
            if (string.IsNullOrWhiteSpace(packCode)) return "en";
            string c = packCode.Trim().ToLowerInvariant();
            if (c.StartsWith("zh-tw") || c.StartsWith("zh-hk") || c.StartsWith("zh-hant")) return "zh-TW";
            if (c.StartsWith("zh")) return "zh-CN";
            if (c.StartsWith("pt")) return "pt";
            int dash = c.IndexOf('-');
            return dash > 0 ? c.Substring(0, dash) : c;
        }

        public async Task<Dictionary<string, string>> TranslateBatchAsync(
            IList<string> keys,
            string targetPackCode,
            string targetLangName,
            ToolSettings settings,
            CancellationToken ct,
            Action<int, int, string, string> onItemDone = null)
        {
            var results = new Dictionary<string, string>(StringComparer.Ordinal);
            if (keys == null || keys.Count == 0) return results;

            if (settings.EngineMode == TranslateEngineMode.OpenAiCompatible &&
                !string.IsNullOrWhiteSpace(settings.AiApiKey) &&
                !string.IsNullOrWhiteSpace(settings.AiBaseUrl))
            {
                int batchSize = Math.Max(5, Math.Min(40, settings.BatchSize));
                int done = 0;
                for (int offset = 0; offset < keys.Count; offset += batchSize)
                {
                    ct.ThrowIfCancellationRequested();
                    int count = Math.Min(batchSize, keys.Count - offset);
                    var chunk = new List<string>(count);
                    for (int i = 0; i < count; i++) chunk.Add(keys[offset + i]);

                    var batchMap = await TranslateChunkWithOpenAiAsync(chunk, targetPackCode, targetLangName, settings, ct).ConfigureAwait(false);
                    foreach (string k in chunk)
                    {
                        done++;
                        string val;
                        if (batchMap.TryGetValue(k, out val) && !string.IsNullOrWhiteSpace(val))
                        {
                            results[k] = val;
                        }
                        else
                        {
                            // 单条降级免费在线翻译兜底
                            string fallback = await TranslateSingleFreeAsync(k, targetPackCode, ct).ConfigureAwait(false);
                            if (!string.IsNullOrWhiteSpace(fallback))
                                results[k] = fallback;
                        }
                        onItemDone?.Invoke(done, keys.Count, k, results.ContainsKey(k) ? results[k] : string.Empty);
                    }
                }
                return results;
            }
            else
            {
                int done = 0;
                foreach (string k in keys)
                {
                    ct.ThrowIfCancellationRequested();
                    string translated = await TranslateSingleFreeAsync(k, targetPackCode, ct).ConfigureAwait(false);
                    done++;
                    if (!string.IsNullOrWhiteSpace(translated))
                    {
                        results[k] = translated;
                    }
                    onItemDone?.Invoke(done, keys.Count, k, translated ?? string.Empty);
                    // 适度限速，避免公共免费接口触发频控
                    if (done < keys.Count)
                    {
                        await Task.Delay(80, ct).ConfigureAwait(false);
                    }
                }
                return results;
            }
        }

        public async Task<string> TranslateSingleFreeAsync(string zhText, string targetPackCode, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(zhText)) return string.Empty;

            // 多行文本按换行符分段翻译，严格保留原始 \r\n 或 \n 换行结构
            if (zhText.Contains("\r\n"))
            {
                string[] parts = zhText.Split(new[] { "\r\n" }, StringSplitOptions.None);
                for (int i = 0; i < parts.Length; i++)
                {
                    if (!string.IsNullOrWhiteSpace(parts[i]))
                        parts[i] = await TranslateSingleLineFreeAsync(parts[i], targetPackCode, ct).ConfigureAwait(false);
                }
                return string.Join("\r\n", parts);
            }
            if (zhText.Contains("\n"))
            {
                string[] parts = zhText.Split('\n');
                for (int i = 0; i < parts.Length; i++)
                {
                    if (!string.IsNullOrWhiteSpace(parts[i]))
                        parts[i] = await TranslateSingleLineFreeAsync(parts[i], targetPackCode, ct).ConfigureAwait(false);
                }
                return string.Join("\n", parts);
            }

            return await TranslateSingleLineFreeAsync(zhText, targetPackCode, ct).ConfigureAwait(false);
        }

        private async Task<string> TranslateSingleLineFreeAsync(string zhText, string targetPackCode, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(zhText)) return string.Empty;

            // 分离前后缀空白、冒号与占位符
            string leadingSpace = "";
            string trailingSpace = "";
            int start = 0;
            while (start < zhText.Length && char.IsWhiteSpace(zhText[start])) start++;
            int end = zhText.Length;
            while (end > start && char.IsWhiteSpace(zhText[end - 1])) end--;
            leadingSpace = zhText.Substring(0, start);
            trailingSpace = zhText.Substring(end);
            string core = zhText.Substring(start, end - start);

            string leadingArrows = "";
            if (core.StartsWith("-->", StringComparison.Ordinal))
            {
                leadingArrows = "-->";
                core = core.Substring(3);
            }

            bool hasTrailingZhColon = core.EndsWith("：", StringComparison.Ordinal);
            bool hasTrailingEnColon = !hasTrailingZhColon && core.EndsWith(":", StringComparison.Ordinal);
            if (hasTrailingZhColon || hasTrailingEnColon)
            {
                core = core.Substring(0, core.Length - 1);
            }

            if (string.IsNullOrWhiteSpace(core))
                return zhText;

            var tokens = new List<string>();
            string protectedText = PlaceholderRegex.Replace(core, m =>
            {
                int idx = tokens.Count;
                tokens.Add(m.Value);
                return $" __PH{idx}__ ";
            });

            string targetCode = MapToGoogleLangCode(targetPackCode);
            string translated = await TryGoogleTranslateAsync(protectedText, targetCode, ct).ConfigureAwait(false);
            if (string.IsNullOrWhiteSpace(translated))
            {
                translated = await TryMyMemoryTranslateAsync(protectedText, targetCode, ct).ConfigureAwait(false);
            }

            if (string.IsNullOrWhiteSpace(translated))
                return string.Empty;

            // 还原占位符
            string restored = translated.Trim();
            for (int i = 0; i < tokens.Count; i++)
            {
                string ph = tokens[i];
                restored = Regex.Replace(restored, $@"\s*__\s*PH\s*{i}\s*__\s*", m =>
                {
                    if (ph.StartsWith("ErrID:", StringComparison.OrdinalIgnoreCase))
                        return ph;
                    return ph;
                }, RegexOptions.IgnoreCase);
            }

            if (hasTrailingZhColon || hasTrailingEnColon)
            {
                restored = restored.TrimEnd(':', '：') + (targetCode == "ja" ? "：" : ":");
            }

            return leadingSpace + leadingArrows + restored + trailingSpace;
        }

        private static async Task<string> TryGoogleTranslateAsync(string text, string targetCode, CancellationToken ct)
        {
            for (int attempt = 0; attempt < 2; attempt++)
            {
                try
                {
                    string url = $"https://translate.googleapis.com/translate_a/single?client=gtx&sl=zh-CN&tl={Uri.EscapeDataString(targetCode)}&dt=t&q={Uri.EscapeDataString(text)}";
                    using (var resp = await Http.GetAsync(url, ct).ConfigureAwait(false))
                    {
                        if (!resp.IsSuccessStatusCode)
                        {
                            await Task.Delay(300, ct).ConfigureAwait(false);
                            continue;
                        }
                        string body = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
                        JArray root = JArray.Parse(body);
                        JArray segments = root[0] as JArray;
                        if (segments == null) return string.Empty;
                        var sb = new StringBuilder();
                        foreach (JToken seg in segments)
                        {
                            string part = seg[0]?.ToString();
                            if (!string.IsNullOrEmpty(part)) sb.Append(part);
                        }
                        return sb.ToString();
                    }
                }
                catch (OperationCanceledException) { throw; }
                catch
                {
                    if (attempt == 0) await Task.Delay(300, ct).ConfigureAwait(false);
                }
            }
            return string.Empty;
        }

        private static async Task<string> TryMyMemoryTranslateAsync(string text, string targetCode, CancellationToken ct)
        {
            try
            {
                string url = $"https://api.mymemory.translated.net/get?q={Uri.EscapeDataString(text)}&langpair=zh-CN|{Uri.EscapeDataString(targetCode)}";
                using (var resp = await Http.GetAsync(url, ct).ConfigureAwait(false))
                {
                    if (!resp.IsSuccessStatusCode) return string.Empty;
                    string body = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
                    JObject root = JObject.Parse(body);
                    string translated = root["responseData"]?["translatedText"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(translated) &&
                        !translated.StartsWith("MYMEMORY WARNING", StringComparison.OrdinalIgnoreCase))
                    {
                        return WebUtility.HtmlDecode(translated);
                    }
                }
            }
            catch (OperationCanceledException) { throw; }
            catch { }
            return string.Empty;
        }

        private static async Task<Dictionary<string, string>> TranslateChunkWithOpenAiAsync(
            IList<string> chunk,
            string targetPackCode,
            string targetLangName,
            ToolSettings settings,
            CancellationToken ct)
        {
            var result = new Dictionary<string, string>(StringComparer.Ordinal);
            try
            {
                var inputObj = new JObject();
                foreach (string k in chunk) inputObj[k] = k;

                string systemPrompt =
                    "You are a professional industrial automation & CNC PCB router software localizer. " +
                    $"Translate all values in the input JSON from Simplified Chinese into {targetLangName} ({targetPackCode}). " +
                    "Rules: 1) Keep JSON keys EXACTLY unchanged. 2) Keep technical terms concise for industrial HMI buttons/labels. " +
                    "3) Preserve all placeholders ({0}, {1}, \\r\\n, \\n), axis names (X/Y/Z/MX/MY/MZ/IX/OX/RF/WX), ErrID:-xxx, units (mm, ms, mm/s, mm/AD), and acronyms (PLC, CCD, PCB, IO, ALM, NG, MES, MARK). " +
                    "4) Return ONLY a valid JSON object without markdown fences.";

                var payload = new JObject
                {
                    ["model"] = settings.AiModel,
                    ["temperature"] = 0.1,
                    ["messages"] = new JArray
                    {
                        new JObject { ["role"] = "system", ["content"] = systemPrompt },
                        new JObject { ["role"] = "user", ["content"] = inputObj.ToString(Formatting.None) }
                    }
                };

                string endpoint = settings.AiBaseUrl.TrimEnd('/') + "/chat/completions";
                using (var req = new HttpRequestMessage(HttpMethod.Post, endpoint))
                {
                    req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", settings.AiApiKey.Trim());
                    req.Content = new StringContent(payload.ToString(Formatting.None), Encoding.UTF8, "application/json");
                    using (var resp = await Http.SendAsync(req, ct).ConfigureAwait(false))
                    {
                        if (!resp.IsSuccessStatusCode) return result;
                        string body = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
                        JObject root = JObject.Parse(body);
                        string content = root["choices"]?[0]?["message"]?["content"]?.ToString() ?? string.Empty;
                        content = StripMarkdownCodeFence(content);
                        JObject translatedObj = JObject.Parse(content);
                        foreach (string k in chunk)
                        {
                            string v = translatedObj[k]?.ToString();
                            if (!string.IsNullOrWhiteSpace(v))
                            {
                                result[k] = v;
                            }
                        }
                    }
                }
            }
            catch (OperationCanceledException) { throw; }
            catch { }
            return result;
        }

        private static string StripMarkdownCodeFence(string text)
        {
            string s = (text ?? string.Empty).Trim();
            if (s.StartsWith("```"))
            {
                int firstNl = s.IndexOf('\n');
                if (firstNl >= 0) s = s.Substring(firstNl + 1);
                if (s.EndsWith("```")) s = s.Substring(0, s.Length - 3);
            }
            return s.Trim();
        }
    }
}
