using ConsoleCalc.Enums;
using Serilog;

namespace ConsoleCalc
{
    internal class Counter
    {
        public static string count(List<StringPart> list)
        {
            Log.Information("The count method started");
            Program.LogToFile($"The count method started", LogLevels.Info);
            var listToCount = new List<StringPart>(list);

            foreach (var operation in Operation.ByPriority)
            {
                var i = listToCount.FindIndex(item => item.Value == operation.Symbol);
                while (i > -1)
                {
                    double argument1;
                    double argument2;
                    bool argument1Succes = double.TryParse(listToCount[i - 1].Value, out argument1);
                    bool argument2Succes = double.TryParse(listToCount[i + 1].Value, out argument2);
                    if (argument1Succes && argument2Succes)
                    {
                        double result = operation.Perform(argument1, argument2);

                        listToCount.RemoveRange(i - 1, 3);
                        listToCount.Insert(i - 1, new StringPart(StringPartType.Number, result.ToString()));
                        i = listToCount.FindIndex(item => item.Value == operation.Symbol);
                    }
                    else
                    {
                        throw new FormatException(
                            $"Invalid number: '{(argument1Succes ? listToCount[i + 1].Value : listToCount[i - 1].Value)}'"
);
                    }

                }
            }
            if (listToCount.Count > 0)
            {
                double result;
                if (double.TryParse(listToCount[0].Value, out result))
                {
                    return result.ToString();
                }
                throw new FormatException($"Invalid final result: '{listToCount[0].Value}'");
            }
            throw new InvalidOperationException("No result produced by the calculation.");

        }

        public static void DisplayResult(string result)
        {
            Console.WriteLine(new string('-', 40));
            Console.Write("Result: ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(result);
            Console.ResetColor();

        }
    }
}
