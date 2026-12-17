using System;
using System.IO;
using Newtonsoft.Json;

namespace Seprays.I18nTool.Services
{
    public enum TranslateEngineMode
    {
        FreeOnline = 0,
        OpenAiCompatible = 1
    }

    public class ToolSettings
    {
        public string LastProjectRoot { get; set; } = string.Empty;
        public bool AutoRunOnStartup { get; set; } = true;
        public bool SyncToBinOutput { get; set; } = true;
        public TranslateEngineMode EngineMode { get; set; } = TranslateEngineMode.FreeOnline;
        public string AiBaseUrl { get; set; } = "https://api.deepseek.com/v1";
        public string AiApiKey { get; set; } = string.Empty;
        public string AiModel { get; set; } = "deepseek-chat";
        public int BatchSize { get; set; } = 20;

        private static string GetSettingsPath()
        {
            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "ZM336AH",
                "I18nTool");
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            return Path.Combine(dir, "settings.json");
        }

        public static ToolSettings Load()
        {
            try
            {
                string path = GetSettingsPath();
                if (File.Exists(path))
                {
                    var s = JsonConvert.DeserializeObject<ToolSettings>(File.ReadAllText(path));
                    if (s != null) return s;
                }
            }
            catch { }
            return new ToolSettings();
        }

        public void Save()
        {
            try
            {
                string path = GetSettingsPath();
                File.WriteAllText(path, JsonConvert.SerializeObject(this, Formatting.Indented));
            }
            catch { }
        }
    }
}
