using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

namespace Seprays.I18nTool.Services
{
    public class ExtractionResult
    {
        public HashSet<string> Keys { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public int CsFilesScanned { get; set; }
        public int XamlFilesScanned { get; set; }
        public int IoXmlFilesScanned { get; set; }
        public int IoKeysFound { get; set; }
    }

    /// <summary>
    /// 扫描 ZM336AH 解决方案源码 (.cs / .xaml / SystemIo.xml) 提取全部多语言中文词条
    /// </summary>
    public static class SourceKeyExtractor
    {
        private static readonly Regex ExcludedCsDirRegex = new Regex(
            @"\\(bin|obj|packages|\.svn|\.git|Localization|Tools)\\",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex ExcludedXamlDirRegex = new Regex(
            @"\\(bin|obj|packages|\.svn|\.git|Config|Tools)\\",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        // 匹配 Lang.T("..."), Lang.F("..."), EdgeFoundLang.T("..."), Localization.Lang.T("...")
        private static readonly Regex CsLangRegex = new Regex(
            @"(?:Lang|EdgeFoundLang)\.[TF]\(\s*""((?:[^""\\]|\\.)*)""",
            RegexOptions.Compiled);

        private static readonly Regex EnumDescRegex = new Regex(
            @"\[Description\(""([^""]+)""\)\]",
            RegexOptions.Compiled);

        private static readonly Regex XamlTrRegex = new Regex(
            @"\{lang:Tr\s+(?:'((?:[^'\\]|\\.)*)'|([^\s,\}]+))",
            RegexOptions.Compiled);

        private static readonly Regex XamlHeaderRegex = new Regex(
            @"lang:Loc\.Header=""([^""]+)""",
            RegexOptions.Compiled);

        private static readonly Regex HasChineseRegex = new Regex(
            @"[\u4e00-\u9fff]",
            RegexOptions.Compiled);

        /// <summary>
        /// 自动向上查找包含 ZMSYSTEM\Languages 的解决方案根目录
        /// </summary>
        public static string DetectSolutionRoot(string startDir)
        {
            if (!string.IsNullOrWhiteSpace(startDir) && Directory.Exists(startDir))
            {
                DirectoryInfo dir = new DirectoryInfo(startDir);
                for (int i = 0; i < 8 && dir != null; i++)
                {
                    if (Directory.Exists(Path.Combine(dir.FullName, "ZMSYSTEM", "Languages")))
                    {
                        return dir.FullName;
                    }
                    dir = dir.Parent;
                }
            }

            string defaultRoot = @"d:\余亚超\ZM336AH";
            if (Directory.Exists(Path.Combine(defaultRoot, "ZMSYSTEM", "Languages")))
            {
                return defaultRoot;
            }
            return string.Empty;
        }

        public static ExtractionResult ExtractAll(string solutionRoot, Action<string> log = null)
        {
            var result = new ExtractionResult();
            if (string.IsNullOrWhiteSpace(solutionRoot) || !Directory.Exists(solutionRoot))
            {
                throw new DirectoryNotFoundException("未找到有效的项目根目录：" + solutionRoot);
            }

            // 1. 扫描 .cs
            foreach (string file in SafeEnumerateFiles(solutionRoot, "*.cs"))
            {
                if (ExcludedCsDirRegex.IsMatch(file)) continue;
                result.CsFilesScanned++;
                try
                {
                    string text = File.ReadAllText(file, Encoding.UTF8);
                    foreach (Match m in CsLangRegex.Matches(text))
                    {
                        string val = UnescapeCSharpString(m.Groups[1].Value);
                        if (!string.IsNullOrEmpty(val))
                            result.Keys.Add(val);
                    }

                    string fileName = Path.GetFileName(file);
                    if (string.Equals(fileName, "SystemErr.cs", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(fileName, "MachineState.cs", StringComparison.OrdinalIgnoreCase))
                    {
                        foreach (Match m in EnumDescRegex.Matches(text))
                        {
                            string val = m.Groups[1].Value;
                            if (!string.IsNullOrEmpty(val))
                                result.Keys.Add(val);
                        }
                    }
                }
                catch (Exception ex)
                {
                    log?.Invoke($"[跳过读取失败] {file}: {ex.Message}");
                }
            }

            // 2. 扫描 .xaml
            foreach (string file in SafeEnumerateFiles(solutionRoot, "*.xaml"))
            {
                if (ExcludedXamlDirRegex.IsMatch(file)) continue;
                result.XamlFilesScanned++;
                try
                {
                    string text = File.ReadAllText(file, Encoding.UTF8);
                    foreach (Match m in XamlTrRegex.Matches(text))
                    {
                        string raw = m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value;
                        raw = Regex.Replace(raw, @"\\([\\'\{\}])", "$1");
                        raw = WebUtility.HtmlDecode(raw);
                        if (!string.IsNullOrEmpty(raw))
                            result.Keys.Add(raw);
                    }

                    foreach (Match m in XamlHeaderRegex.Matches(text))
                    {
                        string raw = WebUtility.HtmlDecode(m.Groups[1].Value);
                        if (!string.IsNullOrEmpty(raw))
                            result.Keys.Add(raw);
                    }
                }
                catch (Exception ex)
                {
                    log?.Invoke($"[跳过读取失败] {file}: {ex.Message}");
                }
            }

            // 3. 扫描 SystemIo.xml 中的中文 IO 名称
            string[] ioXmlPaths =
            {
                Path.Combine(solutionRoot, "lib", "SystemIo.xml"),
                Path.Combine(solutionRoot, "Seprays.ConfigTool", "bin", "Debug", "SystemIo.xml"),
                Path.Combine(solutionRoot, "ZMSYSTEM", "bin", "Debug", "SystemIo.xml")
            };

            var ioSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string ioXml in ioXmlPaths)
            {
                if (!File.Exists(ioXml)) continue;
                result.IoXmlFilesScanned++;
                try
                {
                    var doc = new XmlDocument();
                    doc.Load(ioXml);
                    XmlNodeList nodes = doc.SelectNodes("//name");
                    if (nodes != null)
                    {
                        foreach (XmlNode node in nodes)
                        {
                            string ioName = (node.InnerText ?? string.Empty).Trim();
                            if (!string.IsNullOrEmpty(ioName) && HasChineseRegex.IsMatch(ioName))
                            {
                                ioSet.Add(ioName);
                                result.Keys.Add(ioName);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    log?.Invoke($"[跳过读取失败] {ioXml}: {ex.Message}");
                }
            }
            result.IoKeysFound = ioSet.Count;

            return result;
        }

        private static string UnescapeCSharpString(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return string.Empty;
            try
            {
                return Regex.Unescape(raw);
            }
            catch
            {
                return raw.Replace("\\r", "\r").Replace("\\n", "\n").Replace("\\t", "\t").Replace("\\\"", "\"").Replace("\\\\", "\\");
            }
        }

        private static IEnumerable<string> SafeEnumerateFiles(string root, string pattern)
        {
            var stack = new Stack<string>();
            stack.Push(root);
            while (stack.Count > 0)
            {
                string current = stack.Pop();
                string[] files = null;
                try { files = Directory.GetFiles(current, pattern); }
                catch { continue; }

                foreach (string f in files)
                    yield return f;

                string[] subDirs = null;
                try { subDirs = Directory.GetDirectories(current); }
                catch { continue; }

                foreach (string d in subDirs)
                {
                    string name = Path.GetFileName(d);
                    if (string.Equals(name, ".git", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(name, ".svn", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(name, "packages", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(name, "obj", StringComparison.OrdinalIgnoreCase))
                        continue;
                    stack.Push(d);
                }
            }
        }
    }
}
