using System.Collections.Generic;

namespace Seprays.Model.Localization
{
    /// <summary>
    /// 外部语言包元数据（对应 Languages\*.json 中的 meta 节点）
    /// </summary>
    public sealed class LanguageMeta
    {
        public string Code { get; set; } = "zh-CN";
        public string Name { get; set; } = "简体中文";
        public string NativeName { get; set; } = "简体中文";
        public string Version { get; set; } = "1.0.0";
        public string FontFamily { get; set; } = string.Empty;
        public double FontScale { get; set; } = 1.0;
        public List<string> Aliases { get; set; } = new List<string>();

        public override string ToString()
        {
            return string.IsNullOrEmpty(NativeName) ? Name : NativeName;
        }
    }

    /// <summary>
    /// 外部 JSON 语言包对象模型
    /// </summary>
    public sealed class LanguagePack
    {
        public LanguageMeta Meta { get; set; } = new LanguageMeta();
        public Dictionary<string, string> Translations { get; set; } = new Dictionary<string, string>();
    }
}
