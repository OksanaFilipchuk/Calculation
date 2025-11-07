
using ConsoleCalc;
using ConsoleCalc.Enums;
using Serilog;
using Serilog.Events;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("ConsoleCalc.Test")]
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
        LogToFile("The app started", LogLevels.Info);
        Console.WriteLine("========Calculator=======");
        while (isRunning)
        {
            Console.WriteLine("What would like to count? Provide expression. Press Enter to see result");
            string inputString = Console.ReadLine();
            Log.Information($"Received input {inputString}");
            LogToFile($"Received input {inputString}", LogLevels.Info);

            List<StringPart> parsed = null;
            try
            {
                parsed = Parser.Parse(inputString);
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                LogToFile(e.Message, LogLevels.Error);
            }
            Console.WriteLine("Your expression:");
            string parsedString = Parser.FromParsedToString(parsed);
            Console.WriteLine(parsedString);
            Log.Information($"Parsed string:  {parsedString}");
            LogToFile($"Parsed string:  {parsedString}", LogLevels.Info);

            List<ValidationError> issues = Validator.Validate(parsed);
            if (issues.Count > 0)
            {
                Log.Warning("Validation issues found");
                LogToFile("No validation issues found", LogLevels.Warning);
                Validator.DisplayIssues(issues);
                Log.Information("The issues have been displayed");
                LogToFile("The issues have been displayed", LogLevels.Info);
            }
            else
            {
                Log.Information("No validation issues found");
                LogToFile("No validation issues found", LogLevels.Info);

                try
                {
                    string result = Counter.count(parsed);
                    Counter.DisplayResult(result);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Log.Error(e.Message);
                    LogToFile(e.Message, LogLevels.Error);
                }

            }

            Console.WriteLine("Press 'y' to continue. Press any another key to exit");
            string runNext = Console.ReadLine().ToLower();

            isRunning = runNext == "y";
            if (isRunning)
            {
                Log.Information("The new calculation selected");
                LogToFile("The new calculation selected", LogLevels.Info);
            }
            else
            {
                Log.Information("The app is closing");
                LogToFile("The app is closing", LogLevels.Info);

            }

        }
    }

    public static void LogToFile(string message, LogLevels level)
    {
        string logFilePath = "log.txt";
        string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - [{level.ToString().ToUpper()}] {message}";
        File.AppendAllText(logFilePath, logEntry + Environment.NewLine);
    }
}