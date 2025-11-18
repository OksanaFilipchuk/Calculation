
using ConsoleCalc.Enums;
using System.Globalization;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("ConsoleCalc.Test")]

namespace ConsoleCalc;

public record ColorSchema(ConsoleColor messageColor = ConsoleColor.White, ConsoleColor stringBeforeColor = ConsoleColor.Green, ConsoleColor targetCharColor = ConsoleColor.Red);
public record ColoredIssues(List<ValidationError> issues, ColorSchema schema);
internal class Validator
{
    private static readonly Dictionary<ValidationErrorType, string> Messages =
        new Dictionary<ValidationErrorType, string>
        {
            [ValidationErrorType.InvalidOrder] = "Invalid order of symbols: ",
            [ValidationErrorType.InvalidNumber] = "Invalid number: ",
            [ValidationErrorType.InvalidCharacter] = "Invalid character: ",
        };
    public static List<ValidationError> Validate(List<StringPart> stringPartsList)
    {
        List<ValidationError> issues = new List<ValidationError>();

        for (int i = 0; i < stringPartsList.Count; i++)
        {
            StringPart currentItem = stringPartsList[i];

            if (i == 0 && currentItem.CharType == StringPartType.MathOperation)
            {
                bool isSymbolValid = currentItem.MathOperation is MathOperations.Add or MathOperations.Substract;
                if (!isSymbolValid)
                {
                    ValidationError error = new ValidationError(ValidationErrorType.InvalidOrder, currentItem.Value);
                    issues.Add(error);
                }
                continue;
            }

            if (i == stringPartsList.Count - 1)
            {
                bool isLastSymbolValid = currentItem.CharType == StringPartType.PossibleNumber || currentItem.MathOperation == MathOperations.Equal;
                if (!isLastSymbolValid)
                {
                    ValidationErrorType errorType = currentItem.CharType == StringPartType.MathOperation
                        ? ValidationErrorType.InvalidOrder
                        : ValidationErrorType.InvalidCharacter;
                    ValidationError error = new ValidationError(errorType, currentItem.Value, Parser.FromListToString(stringPartsList, i));
                    issues.Add(error);
                    continue;

                }
            }

            if (i != 0 && currentItem.CharType == StringPartType.MathOperation && stringPartsList[i - 1].CharType == StringPartType.MathOperation)
            {
                ValidationError error = new ValidationError(ValidationErrorType.InvalidOrder, currentItem.Value, Parser.FromListToString(stringPartsList, i));
                issues.Add(error);
            }

            if (currentItem.CharType == StringPartType.PossibleNumber)

            {
                int separatorNumber = currentItem.Value.Split(',', '.').Length;
                if (separatorNumber <= 1 && double.TryParse(currentItem.Value, CultureInfo.InvariantCulture, out var parsedNumber))
                {
                    currentItem.NumberValue = parsedNumber;
                    currentItem.CharType = StringPartType.Number;
                }
                else
                {
                    ValidationError error = new ValidationError(ValidationErrorType.InvalidNumber, currentItem.Value, Parser.FromListToString(stringPartsList, i));
                    issues.Add(error);
                }
            }
            if (currentItem.CharType == StringPartType.Token)
            {
                ValidationError error = new ValidationError(ValidationErrorType.InvalidCharacter, currentItem.Value, Parser.FromListToString(stringPartsList, i));
                issues.Add(error);
            }

        }
        return issues;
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
                displayMessage(issue, coloredIssues.schema);
            }
            Console.WriteLine(new string('-', 40));
        }
    }

    public static void displayMessage(ValidationError issue, ColorSchema schema)
    {
        Console.ForegroundColor = schema.messageColor;
        Console.Write("\t - " + Messages[issue.ValidationErrorType]);
        Console.ForegroundColor = schema.stringBeforeColor;
        Console.Write(issue.StringBefore);
        Console.ForegroundColor = schema.targetCharColor;
        Console.WriteLine(issue.TargetValue);
        Console.ResetColor();
    }
}
