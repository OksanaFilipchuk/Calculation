using System.ComponentModel.DataAnnotations;

namespace DTOs.DTO;

public class NewCalculationDTO
{
    public string? SessionId { get; set; }

    public string? SessionName { get; set; }

    [Required]
    public string Expression { get; set; }

    public int? Position { get; set; }
}

