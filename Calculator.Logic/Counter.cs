using Calculator.Logic.Enums;
using Serilog;

namespace Calculator.Logic;

internal class Counter
{
    internal static double Count(List<StringPart> list)
    {
        Log.Information("The count method started");
        //Logger.LogToFile($"The count method started", LogLevels.Info);
        var listToCount = new List<StringPart>(list);
        if (list[list.Count - 1].MathOperation == MathOperations.Equal)
        {
            listToCount.RemoveAt(list.Count - 1);
        }

        foreach (var operation in Operation.ByPriority)
        {
            var i = listToCount.FindIndex(item => item.Value == operation.Symbol);
            while (i > 0)
            {
                double argument1 = (double)listToCount[i - 1].NumberValue;
                double argument2 = (double)listToCount[i + 1].NumberValue;
                double result;
                try
                {
                    result = operation.Perform(argument1, argument2);
                    listToCount.RemoveRange(i - 1, 3);
                    StringPart newValue = new StringPart(StringPartType.Number, result.ToString());
                    newValue.NumberValue = result;
                    listToCount.Insert(i - 1, newValue);

                    i = listToCount.FindIndex(item => item.Value == operation.Symbol);
                }
                catch (DivideByZeroException ex)
                {
                    //Log.Error($"Count method: {ex.Message}");
                    //LogToFile($"Count method: {ex.Message}", LogLevels.Error);
                    break;
                    throw;
                }
                catch (Exception ex)
                {
                    //Log.Error($"Count method: {ex.Message}");
                    //LogToFile($"Count method: {ex.Message}", LogLevels.Error);
                    throw;
                }
            }
        }
        if (listToCount.Count == 1)
        {
            return (double)listToCount[0].NumberValue;
        }
        throw new InvalidOperationException("No result produced by the calculation.");

    }
}
