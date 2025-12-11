using System.Text.Json.Serialization;

namespace ConsoleCalc.Setting
{
    public class SeparatorSettings : BaseSetting<SeparatorSettings>
    {
        protected override string FileName => "SeparatorSettings.json";

        public SeparatorSettings(string newCountSeparator = "=", int newCountIndent = 40) : base(new FileSystem())
        {
            NewCountSeparator = newCountSeparator;
            NewCountIndent = newCountIndent;
        }

        [JsonConstructor]
        public SeparatorSettings() : base(new FileSystem())
        { }
        public SeparatorSettings(IFileSystem fileSystem) : base(fileSystem)
        {
        }

        public string NewCountSeparator { get; set; } = "=";

        public int NewCountIndent { get; set; } = 40;


    }
}
