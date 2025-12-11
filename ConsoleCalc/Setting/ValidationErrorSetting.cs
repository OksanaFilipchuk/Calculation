using System.Text.Json.Serialization;

namespace ConsoleCalc.Setting
{
    public class ValidationErrorSetting : BaseSetting<ValidationErrorSetting>

    {
        protected override string FileName => "ValidationErrorsSetting.json";
        //public ValidationErrorSetting(ConsoleColor messageColor = ConsoleColor.White, ConsoleColor stringBeforeColor = ConsoleColor.Green, ConsoleColor targetCharColor = ConsoleColor.Red) : base(new FileSystem())
        //{
        //    MessageColor = messageColor;
        //    StringBeforeColor = stringBeforeColor;
        //    TargetCharColor = TargetCharColor;
        //}

        [JsonConstructor]
        public ValidationErrorSetting() : base(new FileSystem())
        { }

        public ValidationErrorSetting(IFileSystem fileSystem)
            : base(fileSystem)
        { }

        public ConsoleColor MessageColor { get; set; } = ConsoleColor.White;
        public ConsoleColor StringBeforeColor { get; set; } = ConsoleColor.Green;
        public ConsoleColor TargetCharColor { get; set; } = ConsoleColor.Red;


    }
}
