using System.Text.Json.Serialization;

namespace ConsoleCalc.Setting

{
    public class CommonSetting : BaseSetting<CommonSetting>
    {
        protected override string FileName => "commonSetting.json";
        IFileSystem _fileSystem { get; }


        public CommonSetting(string windowTitle = "Calculator", bool cursorVisible = true, bool automaticalyRunNextCalculation = false, ConsoleColor backgroundColor = ConsoleColor.Black) : base(new FileSystem())
        {
            WindowTitle = windowTitle;
            CursorVisible = cursorVisible;
            AutomaticalyRunNextCalculation = automaticalyRunNextCalculation;
            BackgroundColor = backgroundColor;
        }

        [JsonConstructor]
        public CommonSetting() : base(new FileSystem())
        { }

        public CommonSetting(IFileSystem fileSystem)
            : base(fileSystem)
        { }

        public string WindowTitle { get; set; } = "Calculator";
        public bool CursorVisible { get; set; } = true;
        public bool AutomaticalyRunNextCalculation { get; set; } = false;
        public ConsoleColor BackgroundColor { get; set; } = ConsoleColor.Black;

        public override void Apply()
        {
            Console.Title = WindowTitle;
            Console.BackgroundColor = BackgroundColor;
            Console.CursorVisible = CursorVisible;
            Console.Clear();
        }

    }
}
