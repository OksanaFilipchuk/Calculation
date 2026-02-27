using Calculator.Logic.Enums;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("ConsoleCalc.Test")]
[assembly: InternalsVisibleTo("ConsoleCalc")]

namespace Calculator.Logic;


public class ValidationError
{
    public string TargetValue { get; set; }
    public string StringBefore { get; set; }
    public ValidationErrorType ValidationErrorType { get; set; }


    public ValidationError(ValidationErrorType validationErrorType, string targetValue = "", string stringBefore = "")
    {
        TargetValue = targetValue;
        StringBefore = stringBefore;
        ValidationErrorType = validationErrorType;
    }
}
