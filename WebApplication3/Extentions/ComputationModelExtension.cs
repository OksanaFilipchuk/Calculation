using WebApplication.Models;
using DTOs.DTO;


namespace WebApplication.Extentions;

public static class ComputationModelExtension
{
    extension(ComputationModel computationModel) { 
        public ComputationDTO ToComputationDTO()
        {
            return new ComputationDTO
            {
                Id = computationModel.Id,
                SessionId = computationModel.SessionId,
                IsSuccess = computationModel.IsSuccess,
                Value = computationModel.Value,
                Expression = computationModel.Expression,
                Position = computationModel.Position
            };
        }

    }
}
