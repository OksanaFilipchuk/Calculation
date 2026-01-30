using System.ComponentModel.DataAnnotations;

namespace WebApplication.Models
{
    public class ValidationErrorSettingEntity
    {
        [Key]
        public int Id { get; set; }
        public string MessageColor { get; set; }
        public string StringBeforeColor { get; set; }
        public string TargetCharColor { get; set; }
    }
}
