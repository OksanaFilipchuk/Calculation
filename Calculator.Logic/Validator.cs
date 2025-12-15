
using Calculator.Logic.Enums;
using System.Globalization;

namespace Calculator.Logic;
public class Validator
{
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
}
