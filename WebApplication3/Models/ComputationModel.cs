using Calculator.Logic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication.Models;

public class ComputationModel
{
    [Key]
    public int Id { get; set; }
    public Guid SessionId { get; set; }

    public bool IsSuccess { get; set; }
    public double? Value { get; set; }
    public string Expression { get; set; }

    [NotMapped]
    public List<ValidationError> Issues { get; set; }
    public DateTime CreatedAt { get; set; }

    public DateTime EditedAt { get; set; }
    public int Position { get; set; }
}
