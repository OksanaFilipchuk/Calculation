using Calculator.Logic.Enums;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("ConsoleCalc.Test")]
[assembly: InternalsVisibleTo("ConsoleCalc")]

namespace Calculator.Logic;

public class StringPart
{
    public StringPartType CharType { get; set; }
    public string Value { get; set; }
    public MathOperations MathOperation { get; set; }
    public double? NumberValue { get; set; }

    public StringPart(StringPartType itemType, string value, MathOperations mathOperation = MathOperations.Undefined)
    {
        CharType = itemType;
        Value = value;
        MathOperation = mathOperation;
    }
}
