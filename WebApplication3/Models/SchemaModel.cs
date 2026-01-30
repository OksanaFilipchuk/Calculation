using System.ComponentModel.DataAnnotations;

namespace WebApplication.Models
{
    public class SchemaModel
    {
        [Key]
        public Guid Id { get; set; }
        public CommonSettingModel CommonSetting { get; set; }
        public string Name { get; set; }
        public bool isActive { get; set; }
    }
}
