using Calculator.Logic.Models;
using Logging;
using Serilog;

namespace Calculator.Logic;

public class InputProcessor
{
    public static CalculationResult Process(string input)
    {
        List<StringPart> parsed = [];
        try
        {
            parsed = Parser.Parse(input);
        }
        catch (Exception e)
        {
            //Log.Error(e.Message);
            Logger.Error(e.Message);
        }
        string parsedString = Parser.FromListToString(parsed);

        List<ValidationError> issues = Validator.Validate(parsed);
        if (issues.Count > 0)
        {
            //Log.Warning("Validation issues found");
            Logger.Warning("Validation issues found");
        }
        else
        {
            //Log.Information("No validation issues found");
            Logger.Info("No validation issues found");
        }

        double result = 0;
        try
        {
            result = Counter.Count(parsed);
        }
        catch (DivideByZeroException e) 
        { 
            Log.Error("Can't  divide by zero: {message}", e.Message);
            issues.Add(new ValidationError(Enums.ValidationErrorType.InvalidOperation));
        }
        catch (Exception e)
        {
            //Log.Error(e.Message);
            Logger.Error(e.Message);
        }

        return new CalculationResult
        {
            Value = issues.Count == 0 ? result : null,
            Expression = parsedString,
            Issues = issues,
            IsSuccess = issues.Count == 0
        };
    }
}
