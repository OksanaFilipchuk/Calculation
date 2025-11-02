namespace ConsoleCalc;
using ConsoleCalc.Enums;

public record MathOperation(string Symbol, int Priority, Func<double, double, double> Perform);

internal class Operation
{
    public static readonly MathOperation Add = new(MathOperations.Add.ToString(), 3, (x, y) => x + y);
    public static readonly MathOperation Subtract = new(MathOperations.Substract.ToString(), 4, (x, y) => x - y);
    public static readonly MathOperation Multiply = new(MathOperations.Multiple.ToString(), 1, (x, y) => x * y);
    public static readonly MathOperation Divide = new(MathOperations.Divide.ToString(), 2, (x, y) => x / y);

    public static readonly List<MathOperation> ByPriority =
        new[] { Add, Subtract, Multiply, Divide }
        .OrderBy(op => op.Priority)
        .ToList();
}

