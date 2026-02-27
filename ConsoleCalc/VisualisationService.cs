using Calculator.Logic;
using Calculator.Logic.Enums;
using Setting;
using Logging;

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
