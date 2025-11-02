
using ConsoleCalc;
using Serilog;
using Serilog.Events;
internal class Program
{
    private static void Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
        .WriteTo.File("info-log.txt", restrictedToMinimumLevel: LogEventLevel.Information)
        .WriteTo.File("error-log.txt", restrictedToMinimumLevel: LogEventLevel.Error)
        .CreateLogger();

        Boolean isRunning = true;
        Log.Information("The app started");
        Console.WriteLine("========Calculator=======");
        while (isRunning)
        {
            Console.WriteLine("What would like to count? Provide expression. Press Enter to see result");
            string inputString = Console.ReadLine();
            Log.Information($"Received input {inputString}");

            List<StringPart> parsed = null;
            try
            {
                parsed = Parser.Parse(inputString);
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
            }
            Console.WriteLine("Your expression:");
            string parsedString = Parser.FromParsedToString(parsed);
            Console.WriteLine(parsedString);
            Log.Information($"Parsed string:  {parsedString}");

            List<ValidationError> issues = Validator.Validate(parsed);
            if (issues.Count > 0)
            {
                Log.Warning("Validation issues found");
                Validator.DisplayIssues(issues);
                Log.Information("The issues have been displayed");
            }
            else
            {
                Log.Information("No validation issues found");
                try
                {
                    string result = Counter.count(parsed);
                    Counter.DisplayResult(result);
                }
                catch (Exception e)
                {
                    Log.Error(e.Message);
                }

            }

            Console.WriteLine("Press 'y' to continue. Press any another key to exit");
            string runNext = Console.ReadLine().ToLower();

            isRunning = runNext == "y";
            if (isRunning)
            {
                Log.Information("The new calculation selected");
            }
            else
            {
                Log.Information("The app is closing");

            }

        }
    }
}