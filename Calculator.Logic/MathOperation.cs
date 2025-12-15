using Calculator.Logic.Enums;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("ConsoleCalc.Test")]

namespace Calculator.Logic;

public record MathOperation(string Symbol, int Priority, Func<double, double, double> Perform);

public class Operation
{
    public static readonly MathOperation Add = new(getSymbol(MathOperations.Add), 3, (x, y) => x + y);
    public static readonly MathOperation Subtract = new(getSymbol(MathOperations.Substract), 4, (x, y) => x - y);
    public static readonly MathOperation Multiply = new(getSymbol(MathOperations.Multiple), 1, (x, y) => x * y);
    public static readonly MathOperation Divide = new(getSymbol(MathOperations.Divide), 2, (x, y) =>
            {
                if (y == 0)
                    throw new DivideByZeroException("Cannot divide by zero.");
                return x / y;
            });

    public static readonly List<MathOperation> ByPriority =
        new[] { Add, Subtract, Multiply, Divide }
        .OrderBy(op => op.Priority)
        .ToList();

    private static string getSymbol(MathOperations mathOperation)
    {
        return ((char)mathOperation).ToString();
    }
}

