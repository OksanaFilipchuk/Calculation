namespace WebApplication.Models;

public class NewCalculationDTO
{
    public string? SessionId { get; set; }

    public string? SessionName { get; set; }
    public string Expression { get; set; }

    public int? Position { get; set; }
}

