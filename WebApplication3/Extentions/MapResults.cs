using WebApplication.Models;
using Calculator.Logic.Models;

namespace WebApplication.Extentions;


public static class MapResults
{
    public static ComputationModel ToComputationModel(this CalculationResult result, Guid sessionId)
    {
        return new ComputationModel
        {
            Expression = result.Expression,
            Value = result.Value,
            IsSuccess = result.IsSuccess,
            Issues = result.Issues,
            SessionId = sessionId,
            CreatedAt = DateTime.Now,
            EditedAt = DateTime.Now,
            Position = 0
        };
    }
}
