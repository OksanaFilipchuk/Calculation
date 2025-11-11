
using ConsoleCalc.Enums;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("ConsoleCalc.Test")]

namespace ConsoleCalc
{
    internal class Validator
    {
        private static readonly Dictionary<ValidationErrorType, string> Messages =
            new Dictionary<ValidationErrorType, string>
            {
                [ValidationErrorType.InvalidOrder] = "Invalid order of symbols: ",
                [ValidationErrorType.InvalidNumber] = "Invalid number: ",
                [ValidationErrorType.InvalidOperation] = "Invalid operation: ",
            };
        public static List<ValidationError> Validate(List<StringPart> stringPartsList)
        {
            List<ValidationError> issues = new List<ValidationError>();

            for (int i = 0; i < stringPartsList.Count; i++)
            {
                StringPart currentItem = stringPartsList[i];

                if (i == 0 && currentItem.CharType == StringPartType.MathOperation)
                {
                    bool isSymbolValid = currentItem.MathOperation != MathOperations.Divide
                        && currentItem.MathOperation != MathOperations.Multiple
                        && currentItem.MathOperation != MathOperations.Equal;
                    if (!isSymbolValid)
                    {
                        ValidationError error = new ValidationError(ValidationErrorType.InvalidOrder, currentItem.Value);
                        issues.Add(error);
                        continue;
                    }
                }

                if (i == stringPartsList.Count - 1)
                {
                    bool isLastSymbolValid = currentItem.CharType == StringPartType.PossibleNumber || currentItem.MathOperation == MathOperations.Equal;
                    if (!isLastSymbolValid)
                    {
                        ValidationError error = new ValidationError(ValidationErrorType.InvalidOrder, currentItem.Value, Parser.FromListToString(stringPartsList, i));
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
                    if (double.TryParse(currentItem.Value, out var parsedNumber))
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

        public static void DisplayIssues(List<ValidationError> issues)
        {
            if (issues.Count != 0)
            {
                Console.WriteLine(new string('-', 40));
                Console.ForegroundColor = ConsoleColor.Yellow;

                Console.WriteLine(" It looks like the input you provided isn't valid. Please double-check the format and try again.");
                Console.ResetColor();
                foreach (var issue in issues)
                {
                    displayMessage(issue);
                }
                Console.ResetColor();
                Console.WriteLine(new string('-', 40));
            }
        }

        public static void displayMessage(ValidationError issue)
        {
            Console.Write("\t - " + Messages[issue.ValidationErrorType]);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(issue.StringBefore);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(issue.TargetValue);
            Console.ResetColor();
        }
    }
}
