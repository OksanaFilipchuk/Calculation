using Calculator.Logic;
using Calculator.Logic.Enums;
using Calculator.Logic.Models;
using Logging;
using Setting;

namespace ConsoleCalc;

public record ColoredIssues(List<ValidationError> issues, ValidationErrorSetting validationErrorSetting);

public class VisualisationService
{
    private static readonly Dictionary<ValidationErrorType, string> Messages =
    new Dictionary<ValidationErrorType, string>
    {
        [ValidationErrorType.InvalidOrder] = "Invalid order of symbols: ",
        [ValidationErrorType.InvalidNumber] = "Invalid number: ",
        [ValidationErrorType.InvalidCharacter] = "Invalid character: ",
        [ValidationErrorType.InvalidOperation] = "Invalid operation: dividing by zero",
    };
    public static void DisplayResult(double result)
    {
        Console.WriteLine(new string('-', 40));
        Console.Write("Result: ");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(result);
        Console.ResetColor();
    }

    public static void DisplayIssues(ColoredIssues coloredIssues)
    {
        if (coloredIssues != null && coloredIssues.issues.Count != 0)
        {
            Console.WriteLine(new string('-', 40));
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(" It looks like the input you provided isn't valid. Please double-check the format and try again.");
            foreach (var issue in coloredIssues.issues)
            {
                DisplayMessage(issue, coloredIssues.validationErrorSetting);
            }
            Console.WriteLine(new string('-', 40));
            //Log.Information("The issues have been displayed");
            Logger.Info("The issues have been displayed");
        }
    }
    public static void DisplayCalculationHistory(List<CalculationResult> CalculationHistory)
    {
        foreach (var item in CalculationHistory)
        {
            Console.Write($" - Expression: {item.Expression} ");
            if (item.IsSuccess)
            {
                Console.WriteLine($"Result: {item.Value} ");
            }
            else
            {
                Console.WriteLine($"Found: {item.Issues.Count} issue (issues)");
            }
        }
    }

    private static void DisplayMessage(ValidationError issue, ValidationErrorSetting validationErrorSetting)
    {
        Console.ForegroundColor = validationErrorSetting.MessageColor;
        Console.Write("\t - " + Messages[issue.ValidationErrorType]);
        Console.ForegroundColor = validationErrorSetting.StringBeforeColor;
        Console.Write(issue.StringBefore);
        Console.ForegroundColor = validationErrorSetting.TargetCharColor;
        Console.WriteLine(issue.TargetValue);
        Console.ResetColor();
    }
}
