using System.ComponentModel.DataAnnotations;

namespace DTOs.DTO;

public class SessionDTO
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public List<ComputationDTO> Computations { get; set; } = new List<ComputationDTO>();
    public string Name { get; set; }
}
