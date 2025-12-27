using Calculator.Logic.Models;
using Serilog;

namespace Calculator.Logic;

public class InputProcessor
{
    public static Result Process(string input)
    {
        List<StringPart> parsed = [];
        try
        {
            parsed = Parser.Parse(input);
        }
        catch (Exception e)
        {
            //Log.Error(e.Message);
            //Logger.LogToFile(e.Message, LogLevels.Error);
        }
        string parsedString = Parser.FromListToString(parsed);

        List<ValidationError> issues = Validator.Validate(parsed);
        if (issues.Count > 0)
        {
            Log.Warning("Validation issues found");
            //Logger.LogToFile("Validation issues found", LogLevels.Warning);
        }
        else
        {
            Log.Information("No validation issues found");
            //Logger.LogToFile("No validation issues found", LogLevels.Info);
        }

        double result = 0;
        try
        {
            result = Counter.Count(parsed);
        }
        catch (Exception e)
        {
            //Log.Error(e.Message);
            //Logger.LogToFile(e.Message, LogLevels.Error);
        }

        return new Result
        {
            Value = result,
            Expression = parsedString,
            Issues = issues,
            IsSuccess = issues.Count == 0
        };
    }
}
