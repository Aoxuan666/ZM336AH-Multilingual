using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Seprays.I18nTool.Services;

namespace Seprays.I18nTool
{
    public partial class MainWindow : Window
    {
        private readonly ToolSettings _settings;
        private readonly TranslationEngine _engine = new TranslationEngine();
        private readonly ObservableCollection<LanguagePackInfo> _packs = new ObservableCollection<LanguagePackInfo>();
        private readonly ObservableCollection<TranslationRowItem> _visibleRows = new ObservableCollection<TranslationRowItem>();
        private readonly Dictionary<string, List<TranslationRowItem>> _packRows = new Dictionary<string, List<TranslationRowItem>>(StringComparer.OrdinalIgnoreCase);

        private CancellationTokenSource _cts;
        private bool _isRunning = false;
        private bool _isInitializing = true;

        public MainWindow()
        {
            InitializeComponent();
            _settings = ToolSettings.Load();
            Dg_Packs.ItemsSource = _packs;
            Dg_Items.ItemsSource = _visibleRows;

            string root = !string.IsNullOrWhiteSpace(_settings.LastProjectRoot) &&
                          Directory.Exists(Path.Combine(_settings.LastProjectRoot, "ZMSYSTEM", "Languages"))
                ? _settings.LastProjectRoot
                : SourceKeyExtractor.DetectSolutionRoot(AppDomain.CurrentDomain.BaseDirectory);

            Tb_ProjectRoot.Text = root;
            Cb_AutoOnStartup.IsChecked = _settings.AutoRunOnStartup;
            Cb_SyncBin.IsChecked = _settings.SyncToBinOutput;
            Cb_Engine.SelectedIndex = _settings.EngineMode == TranslateEngineMode.OpenAiCompatible ? 1 : 0;
            Tb_AiBaseUrl.Text = _settings.AiBaseUrl;
            Pb_AiApiKey.Password = _settings.AiApiKey;
            Tb_AiModel.Text = _settings.AiModel;
            _isInitializing = false;
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (Cb_AutoOnStartup.IsChecked == true && !string.IsNullOrWhiteSpace(Tb_ProjectRoot.Text))
            {
                await RunWorkflowAsync(autoTranslate: true);
            }
            else if (!string.IsNullOrWhiteSpace(Tb_ProjectRoot.Text))
            {
                await RunWorkflowAsync(autoTranslate: false);
            }
        }

        private void AppendLog(string msg)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                Lb_Log.Items.Add($"[{DateTime.Now:HH:mm:ss}] {msg}");
                if (Lb_Log.Items.Count > 500) Lb_Log.Items.RemoveAt(0);
                if (Lb_Log.Items.Count > 0)
                    Lb_Log.ScrollIntoView(Lb_Log.Items[Lb_Log.Items.Count - 1]);
            }));
        }

        private void SetStatus(string text, double? progress = null)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                Tb_Status.Text = text;
                if (progress.HasValue) Pb_Progress.Value = Math.Max(0, Math.Min(100, progress.Value));
            }));
        }

        private void SetRunningState(bool running)
        {
            _isRunning = running;
            Dispatcher.BeginInvoke(new Action(() =>
            {
                Btn_AutoRun.IsEnabled = !running;
                Btn_ScanOnly.IsEnabled = !running;
                Btn_SaveAndSync.IsEnabled = !running;
                Btn_Browse.IsEnabled = !running;
                Cb_Engine.IsEnabled = !running;
                Btn_Stop.IsEnabled = running;
            }));
        }

        private async void Btn_AutoRun_Click(object sender, RoutedEventArgs e)
        {
            await RunWorkflowAsync(autoTranslate: true);
        }

        private async void Btn_ScanOnly_Click(object sender, RoutedEventArgs e)
        {
            await RunWorkflowAsync(autoTranslate: false);
        }

        private void Btn_Stop_Click(object sender, RoutedEventArgs e)
        {
            _cts?.Cancel();
            AppendLog("已请求停止当前任务...");
        }

        private async Task RunWorkflowAsync(bool autoTranslate)
        {
            if (_isRunning) return;
            string root = (Tb_ProjectRoot.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(root) || !Directory.Exists(Path.Combine(root, "ZMSYSTEM", "Languages")))
            {
                MessageBox.Show("请选择正确的 ZM336AH 项目根目录（需包含 ZMSYSTEM\\Languages 目录）。", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _settings.LastProjectRoot = root;
            _settings.Save();

            _cts = new CancellationTokenSource();
            var ct = _cts.Token;
            SetRunningState(true);
            SetStatus("正在扫描源码与 SystemIo.xml 提取词条...", 5);
            AppendLog($"开始扫描项目：{root}");

            try
            {
                // 1. 提取源码词条
                ExtractionResult extracted = await Task.Run(() => SourceKeyExtractor.ExtractAll(root, AppendLog), ct);
                AppendLog($"扫描完成：.cs={extracted.CsFilesScanned}，.xaml={extracted.XamlFilesScanned}，SystemIo.xml={extracted.IoXmlFilesScanned}（IO词条={extracted.IoKeysFound}），共提取唯一词条 {extracted.Keys.Count} 条。");

                // 2. 加载全部语言包并合并新增词条
                SetStatus("正在加载语言包并对比新增词条...", 15);
                List<LanguagePackInfo> loadedPacks = await Task.Run(() => LanguagePackManager.LoadAllPacks(root), ct);

                int totalNewKeysAcrossPacks = 0;
                int totalPendingAcrossPacks = 0;

                _packs.Clear();
                _packRows.Clear();
                foreach (var pack in loadedPacks)
                {
                    int added = LanguagePackManager.MergeExtractedKeys(pack, extracted.Keys);
                    totalNewKeysAcrossPacks += added;
                    totalPendingAcrossPacks += pack.UntranslatedCount;
                    pack.Status = pack.UntranslatedCount == 0 ? "已完整" : $"待译 {pack.UntranslatedCount} 条";
                    _packs.Add(pack);
                    BuildRowsForPack(pack);
                }

                Tb_PackSummary.Text = $"语言包总览（共 {_packs.Count} 种语言，待翻译合计 {totalPendingAcrossPacks} 条）";
                if (_packs.Count > 0)
                {
                    Dg_Packs.SelectedIndex = 0;
                    RefreshRightGrid();
                }

                AppendLog($"语言包对比完成：共加载 {_packs.Count} 份语言包，新增词条合计 {totalNewKeysAcrossPacks} 条，待翻译合计 {totalPendingAcrossPacks} 条。");

                if (totalPendingAcrossPacks == 0)
                {
                    // 仍保存新发现变更（如有）并同步
                    if (Cb_SyncBin.IsChecked == true)
                    {
                        int synced = LanguagePackManager.SyncToOutputDirectories(root, _packs);
                        if (synced > 0) AppendLog($"已同步 {synced} 份语言包至运行输出目录。");
                    }
                    SetStatus("所有语言包均已完整，无新增未译词条！", 100);
                    AppendLog("全部语言包校验完成：Untranslated = 0。");
                    return;
                }

                if (!autoTranslate)
                {
                    foreach (var p in _packs.Where(x => x.IsDirty))
                    {
                        LanguagePackManager.SavePack(p);
                    }
                    SetStatus($"检索完成：发现 {totalPendingAcrossPacks} 条待翻译词条（可点击“一键检索并自动翻译”）。", 100);
                    return;
                }

                // 3. 自动翻译所有语言包的待译词条
                if (_settings.EngineMode == TranslateEngineMode.OpenAiCompatible && string.IsNullOrWhiteSpace(_settings.AiApiKey))
                {
                    AppendLog("未配置 AI API Key，自动回退使用免费在线翻译引擎 (Google / MyMemory)。");
                }

                int completedGlobal = 0;
                int failedGlobal = 0;
                foreach (var pack in _packs)
                {
                    ct.ThrowIfCancellationRequested();
                    var pendingKeys = pack.Translations
                        .Where(kv => string.IsNullOrWhiteSpace(kv.Value))
                        .Select(kv => kv.Key)
                        .ToList();

                    if (pendingKeys.Count == 0)
                    {
                        pack.Status = "已完整";
                        continue;
                    }

                    pack.Status = $"翻译中 (0/{pendingKeys.Count})";
                    AppendLog($"[{pack.Code}] 开始翻译 {pendingKeys.Count} 条词条...");

                    var translatedMap = await _engine.TranslateBatchAsync(
                        pendingKeys,
                        pack.Code,
                        pack.Name,
                        _settings,
                        ct,
                        (done, total, key, val) =>
                        {
                            completedGlobal++;
                            double pct = 15.0 + (80.0 * completedGlobal / Math.Max(1, totalPendingAcrossPacks));
                            Dispatcher.BeginInvoke(new Action(() =>
                            {
                                pack.Status = $"翻译中 ({done}/{total})";
                                Tb_Status.Text = $"正在翻译 [{pack.Code}] ({done}/{total})：{key}";
                                Pb_Progress.Value = Math.Min(95, pct);
                            }));
                        });

                    int okCount = 0;
                    foreach (string key in pendingKeys)
                    {
                        string val;
                        if (translatedMap.TryGetValue(key, out val) && !string.IsNullOrWhiteSpace(val))
                        {
                            pack.Translations[key] = val;
                            pack.IsDirty = true;
                            okCount++;
                        }
                        else
                        {
                            failedGlobal++;
                        }
                    }

                    pack.TranslatedThisRun += okCount;
                    pack.RecalculateCounts();

                    if (pack.IsDirty)
                    {
                        LanguagePackManager.SavePack(pack);
                    }

                    pack.Status = pack.UntranslatedCount == 0 ? "已完成" : $"剩余 {pack.UntranslatedCount} 条失败";
                    BuildRowsForPack(pack);
                    AppendLog($"[{pack.Code}] 翻译保存完成：成功 {okCount}/{pendingKeys.Count}，剩余未译 {pack.UntranslatedCount}。");

                    if (Dg_Packs.SelectedItem == pack)
                    {
                        RefreshRightGrid();
                    }
                }

                // 4. 同步到输出目录
                if (Cb_SyncBin.IsChecked == true)
                {
                    int synced = LanguagePackManager.SyncToOutputDirectories(root, _packs);
                    AppendLog($"已自动同步 {synced} 份语言包文件到运行输出目录 (bin\\Debug\\Languages)。");
                }

                int remain = _packs.Sum(p => p.UntranslatedCount);
                Tb_PackSummary.Text = $"语言包总览（共 {_packs.Count} 种语言，剩余待译 {remain} 条）";
                RefreshRightGrid();

                string summary = remain == 0
                    ? $"全部 {_packs.Count} 份语言包已自动翻译并保存完善！"
                    : $"翻译完成，尚有 {remain} 条未成功（可重新点击翻译或双击手动填写）。";
                SetStatus(summary, 100);
                AppendLog(summary);
            }
            catch (OperationCanceledException)
            {
                AppendLog("任务已由用户手动停止（已完成的语言包均已保存）。");
                SetStatus("已停止", 0);
            }
            catch (Exception ex)
            {
                AppendLog("执行失败：" + ex.Message);
                SetStatus("发生错误：" + ex.Message);
                MessageBox.Show("执行异常：\r\n" + ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                SetRunningState(false);
                _cts?.Dispose();
                _cts = null;
            }
        }

        private void BuildRowsForPack(LanguagePackInfo pack)
        {
            var rows = new List<TranslationRowItem>(pack.Translations.Count);
            foreach (var kv in pack.Translations.OrderByDescending(x => pack.NewlyAddedKeys.Contains(x.Key))
                                                .ThenByDescending(x => string.IsNullOrWhiteSpace(x.Value))
                                                .ThenBy(x => x.Key, StringComparer.Ordinal))
            {
                bool isNew = pack.NewlyAddedKeys.Contains(kv.Key);
                var row = new TranslationRowItem
                {
                    LangCode = pack.Code,
                    Key = kv.Key,
                    Value = kv.Value,
                    IsNew = isNew,
                    Status = string.IsNullOrWhiteSpace(kv.Value)
                        ? "未翻译"
                        : (isNew ? "新增已译" : "已翻译")
                };
                row.ValueEdited += item =>
                {
                    pack.Translations[item.Key] = item.Value ?? string.Empty;
                    pack.IsDirty = true;
                    pack.RecalculateCounts();
                    item.Status = string.IsNullOrWhiteSpace(item.Value) ? "未翻译" : "已手动修改";
                    pack.Status = "有未保存修改";
                };
                rows.Add(row);
            }
            _packRows[pack.Code] = rows;
        }

        private void RefreshRightGrid()
        {
            _visibleRows.Clear();
            var selectedPack = Dg_Packs.SelectedItem as LanguagePackInfo;
            if (selectedPack == null) return;

            List<TranslationRowItem> allRows;
            if (!_packRows.TryGetValue(selectedPack.Code, out allRows)) return;

            bool onlyNewOrEmpty = Cb_FilterNewOrEmpty.IsChecked == true;
            string keyword = (Tb_Search.Text ?? string.Empty).Trim();

            int shown = 0;
            foreach (var r in allRows)
            {
                if (onlyNewOrEmpty && !r.IsNew && !string.IsNullOrWhiteSpace(r.Value))
                    continue;
                if (!string.IsNullOrEmpty(keyword) &&
                    r.Key.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) < 0 &&
                    (r.Value ?? string.Empty).IndexOf(keyword, StringComparison.OrdinalIgnoreCase) < 0)
                    continue;
                _visibleRows.Add(r);
                shown++;
            }

            Tb_DetailTitle.Text = $"[{selectedPack.Code} - {selectedPack.Name}] 词条明细（显示 {shown}/{allRows.Count} 条，双击译文可修改）";
        }

        private void Btn_SaveAndSync_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string root = (Tb_ProjectRoot.Text ?? string.Empty).Trim();
                int saved = 0;
                foreach (var pack in _packs)
                {
                    if (pack.IsDirty)
                    {
                        LanguagePackManager.SavePack(pack);
                        pack.Status = pack.UntranslatedCount == 0 ? "已保存" : $"待译 {pack.UntranslatedCount} 条";
                        saved++;
                    }
                }

                int synced = 0;
                if (Cb_SyncBin.IsChecked == true && !string.IsNullOrEmpty(root))
                {
                    synced = LanguagePackManager.SyncToOutputDirectories(root, _packs);
                }

                string msg = $"已保存 {saved} 份有修改的语言包，同步 {synced} 份文件至运行输出目录。";
                AppendLog(msg);
                SetStatus(msg);
                MessageBox.Show(msg, "保存成功", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("保存失败：" + ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Btn_Browse_Click(object sender, RoutedEventArgs e)
        {
            using (var dlg = new System.Windows.Forms.FolderBrowserDialog())
            {
                dlg.Description = "选择 ZM336AH 项目根目录";
                if (Directory.Exists(Tb_ProjectRoot.Text))
                    dlg.SelectedPath = Tb_ProjectRoot.Text;
                if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    Tb_ProjectRoot.Text = dlg.SelectedPath;
                    _settings.LastProjectRoot = dlg.SelectedPath;
                    _settings.Save();
                }
            }
        }

        private void Btn_EngineConfig_Click(object sender, RoutedEventArgs e)
        {
            Panel_AiConfig.Visibility = Panel_AiConfig.Visibility == Visibility.Visible
                ? Visibility.Collapsed
                : Visibility.Visible;
        }

        private void Btn_SaveAiConfig_Click(object sender, RoutedEventArgs e)
        {
            _settings.AiBaseUrl = (Tb_AiBaseUrl.Text ?? string.Empty).Trim();
            _settings.AiApiKey = Pb_AiApiKey.Password ?? string.Empty;
            _settings.AiModel = (Tb_AiModel.Text ?? string.Empty).Trim();
            _settings.Save();
            Panel_AiConfig.Visibility = Visibility.Collapsed;
            AppendLog("已保存 AI 翻译引擎设置（仅保存在本机用户目录，不提交代码库）。");
        }

        private void Cb_Engine_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isInitializing) return;
            _settings.EngineMode = Cb_Engine.SelectedIndex == 1
                ? TranslateEngineMode.OpenAiCompatible
                : TranslateEngineMode.FreeOnline;
            _settings.Save();
            if (_settings.EngineMode == TranslateEngineMode.OpenAiCompatible && string.IsNullOrWhiteSpace(_settings.AiApiKey))
            {
                Panel_AiConfig.Visibility = Visibility.Visible;
            }
        }

        private void SettingsCheck_Changed(object sender, RoutedEventArgs e)
        {
            if (_isInitializing) return;
            _settings.AutoRunOnStartup = Cb_AutoOnStartup.IsChecked == true;
            _settings.SyncToBinOutput = Cb_SyncBin.IsChecked == true;
            _settings.Save();
        }

        private void Dg_Packs_SelectionChanged(object sender, SelectionChangedEventArgs e) => RefreshRightGrid();
        private void Filter_Changed(object sender, RoutedEventArgs e) => RefreshRightGrid();
        private void Tb_Search_TextChanged(object sender, TextChangedEventArgs e) => RefreshRightGrid();
    }
}
