using DTOs.DTO;
using WebApplication.Models;

namespace WebApplication.Extentions;

public static class SessionModelExtensions
{
    extension(SessionModel sessionModel)
    {
        public SessionDTO ToSessionDTO()
        {
            return new SessionDTO
            {
                Id = sessionModel.Id,
                Computations = sessionModel.Computations.Select(c => c.ToComputationDTO()).ToList(),
                Name = sessionModel.Name
            };

        }
    }
}
