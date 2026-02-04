using Calculator.Logic;

namespace WebApplication.DTO;

public class ComputationDTO
{
    public int Id { get; set; }
    public Guid SessionId { get; set; }

    public bool IsSuccess { get; set; }
    public double Value { get; set; }
    public string Expression { get; set; }

    public List<ValidationError> Issues { get; set; }
    public int Position { get; set; }
}
