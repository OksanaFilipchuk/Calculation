using System.ComponentModel.DataAnnotations;

namespace DTOs.DTO;

public class NewPositionDTO
{
    [Required]
    public int Position { get; set; }
}
