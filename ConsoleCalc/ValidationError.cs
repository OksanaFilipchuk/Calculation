using ConsoleCalc.Enums;

namespace ConsoleCalc
{
    internal class ValidationError
    {
        public string TargetValue { get; set; }
        public string StringBefore { get; set; }
        public ValidationErrorType ValidationErrorType { get; set; }


        public ValidationError(ValidationErrorType validationErrorType, string targetValue, string stringBefore = "")
        {
            TargetValue = targetValue;
            StringBefore = stringBefore;
            ValidationErrorType = validationErrorType;
        }
    }
}
