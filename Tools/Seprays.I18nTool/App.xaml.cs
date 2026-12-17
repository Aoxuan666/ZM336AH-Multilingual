using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Seprays.I18nTool.Services;

namespace Seprays.I18nTool
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // 支持命令行无头自动模式：Seprays.I18nTool.exe --auto [projectRoot] / --scan-only [projectRoot]
            if (e.Args != null && e.Args.Length > 0 &&
                (string.Equals(e.Args[0], "--auto", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(e.Args[0], "--scan-only", StringComparison.OrdinalIgnoreCase)))
            {
                bool scanOnly = string.Equals(e.Args[0], "--scan-only", StringComparison.OrdinalIgnoreCase);
                string root = e.Args.Length > 1 ? e.Args[1] : SourceKeyExtractor.DetectSolutionRoot(AppDomain.CurrentDomain.BaseDirectory);
                int exitCode = Task.Run(() => RunCliAsync(root, scanOnly)).GetAwaiter().GetResult();
                Shutdown(exitCode);
                return;
            }

            var mainWindow = new MainWindow();
            MainWindow = mainWindow;
            mainWindow.Show();
        }

        private static async Task<int> RunCliAsync(string root, bool scanOnly)
        {
            try
            {
                var settings = ToolSettings.Load();
                var extracted = SourceKeyExtractor.ExtractAll(root, msg => Console.WriteLine(msg));
                Console.WriteLine($"[Extract] CS={extracted.CsFilesScanned}, XAML={extracted.XamlFilesScanned}, IOXml={extracted.IoXmlFilesScanned} (IOKeys={extracted.IoKeysFound}), TotalUniqueKeys={extracted.Keys.Count}");

                var packs = LanguagePackManager.LoadAllPacks(root);
                var engine = new TranslationEngine();

                foreach (var pack in packs)
                {
                    int added = LanguagePackManager.MergeExtractedKeys(pack, extracted.Keys);
                    var pending = pack.Translations.Where(kv => string.IsNullOrWhiteSpace(kv.Value)).Select(kv => kv.Key).ToList();
                    if (!scanOnly && pending.Count > 0)
                    {
                        var map = await engine.TranslateBatchAsync(pending, pack.Code, pack.Name, settings, CancellationToken.None);
                        foreach (var kv in map)
                        {
                            pack.Translations[kv.Key] = kv.Value;
                            pack.IsDirty = true;
                        }
                    }

                    if (pack.IsDirty)
                    {
                        LanguagePackManager.SavePack(pack);
                    }
                    Console.WriteLine($"[Pack] {pack.Code}: +{added} new | Total={pack.TotalCount} | Untranslated={pack.UntranslatedCount}");
                }

                if (!scanOnly)
                {
                    int synced = LanguagePackManager.SyncToOutputDirectories(root, packs);
                    Console.WriteLine($"[Sync] Copied {synced} pack file(s) to output Languages directories.");
                }
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("[ERROR] " + ex);
                return 1;
            }
        }
    }
}
