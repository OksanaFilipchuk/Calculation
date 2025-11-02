using ConsoleCalc.Enums;

namespace ConsoleCalc
{
    internal class StringPart
    {
        public StringPartType CharType { get; set; }
        public string Value { get; set; }
        public MathOperations MathOperation { get; set; } = MathOperations.Undefined;
        public double? NumberValue { get; set; }

        public StringPart(StringPartType itemType, string value, MathOperations mathOperation = MathOperations.Undefined)
        {
            CharType = itemType;
            Value = value;
            MathOperation = mathOperation;
        }
    }
}
