using System.ComponentModel.DataAnnotations;

namespace WebApplication.DTO;

public class NewPositionDTO
{
    [Required]
    public int Position { get; set; }
}
