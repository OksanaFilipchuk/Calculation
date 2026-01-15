using System.Text.Json.Serialization;

namespace Setting

{
    public class CommonSetting : BaseSetting<CommonSetting>
    {
        protected override string FileName => "commonSetting.json";
        IFileSystem _fileSystem { get; }


        public CommonSetting(string windowTitle = "Calculator", bool cursorVisible = true, bool automaticalyRunNextCalculation = false, string backgroundColor = "#000000", string primaryColor = "#89CFF0", string textColor = "#ffffff") : base(new FileSystem())
        {
            WindowTitle = windowTitle;
            CursorVisible = cursorVisible;
            AutomaticalyRunNextCalculation = automaticalyRunNextCalculation;
            BackgroundColor = backgroundColor;
            PrimaryColor = primaryColor;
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
        public string BackgroundColor { get; set; } = "#000000";
        public string PrimaryColor { get; set; } = "#89CFF0";
        public string TextColor { get; set; } = "#ffffff";



    }
}
