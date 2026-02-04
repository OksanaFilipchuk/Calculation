using System.ComponentModel.DataAnnotations;

namespace WebApplication.DTO;

public class NewSessionDTO
{

    private string _name;
    [Required]
    public string Name { get; set; }
}
