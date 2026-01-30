using System.ComponentModel.DataAnnotations;

namespace WebApplication.Models
{
    public class CommonSettingModel
    {
        [Key]
        public int Id { get; set; } = 1;
        public string WindowTitle { get; set; } = "Web Calculator";
        public bool CursorVisible { get; set; } = true;
        public bool AutomaticalyRunNextCalculation { get; set; } = true;
        public string BackgroundColor { get; set; } = "#000000";
        public string PrimaryColor { get; set; } = "#89CFF0";
        public string TextColor { get; set; } = "#ffffff";

    }
}
