
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("ConsoleCalc.Test")]
[assembly: InternalsVisibleTo("ConsoleCalc")]

namespace Calculator.Logic.Enums;
public enum ValidationErrorType
{
    InvalidNumber,
    InvalidOrder,
    InvalidCharacter,
    InvalidOperation
}
