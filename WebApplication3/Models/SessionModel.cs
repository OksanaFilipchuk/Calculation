using System.ComponentModel.DataAnnotations;

namespace WebApplication.Models
{
    public class SessionModel
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public List<ComputationModel> Computations { get; set; } = new List<ComputationModel>();
        [Required]
        public string Name { get; set; }
        public int NextPosition { get; set; } = 0;
    }
}
