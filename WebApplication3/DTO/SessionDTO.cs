using System.ComponentModel.DataAnnotations;
using WebApplication.Models;

namespace WebApplication.DTO;

public class SessionDTO
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public List<ComputationModel> Computations { get; set; } = new List<ComputationModel>();
    public string Name { get; set; }
}
