using Calculator.Logic.Models;
using WebApplication.Models;

namespace WebApplication.Mappers;

public class ResultMapper
{
    public static ResultEntity ToEntity(Result result)
    {
        return new ResultEntity
        {
            Expression = result.Expression,
            Value = result.Value,
            IsSuccess = result.IsSuccess,
            IssuesJson = System.Text.Json.JsonSerializer.Serialize(result.Issues)
        };
    }
}
