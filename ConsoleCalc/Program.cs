
using ConsoleCalc;
using ConsoleCalc.Enums;
using ConsoleCalc.Setting;
using Serilog;
using Serilog.Events;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("ConsoleCalc.Test")]
internal class Program
{
    private static string logDirectoryName = "logs";

    private static void Main(string[] args)
    {

        var commonSetting = (CommonSetting)new CommonSetting().Load();
        commonSetting.Save();
        commonSetting.Apply();

        var separatorSettings = (SeparatorSettings)new SeparatorSettings().Load();
        separatorSettings.Save();

        var validationErrorSetting = (ValidationErrorSetting)new ValidationErrorSetting().Load();
        validationErrorSetting.Save();

        ConfigSerilog();
        bool isRunning = true;
        Log.Information("The app started");
        LogToFile("The app started", LogLevels.Info);
        Console.WriteLine("========Calculator=======");

        while (isRunning)
        {
            Console.WriteLine("What would like to count? Provide expression. Press Enter to see result");
            string inputString = Console.ReadLine();
            Log.Information($"Received input {inputString}");
            LogToFile($"Received input {inputString}", LogLevels.Info);

            List<StringPart> parsed = [];
            try
            {
                parsed = Parser.Parse(inputString);
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                LogToFile(e.Message, LogLevels.Error);
            }

            string parsedString = Parser.FromListToString(parsed);
            if (parsedString.Length > 0)
            {
                Console.WriteLine("Your expression:");
                Console.WriteLine(parsedString);
            }
            else
            {
                Log.Information($"Parsed string:  {parsedString}");
                LogToFile($"Parsed string:  {parsedString}", LogLevels.Info);
                Console.WriteLine("Your expression is empty");
            }


            Log.Information($"Parsed string:  {parsedString}");
            LogToFile($"Parsed string:  {parsedString}", LogLevels.Info);

            List<ValidationError> issues = Validator.Validate(parsed);
            if (issues.Count > 0)
            {
                Log.Warning("Validation issues found");
                LogToFile("Validation issues found", LogLevels.Warning);

                //Validator.DisplayIssues(new ColoredIssues(issues, validationErrorSetting as ValidationErrorSetting));
                Log.Information("The issues have been displayed");
                LogToFile("The issues have been displayed", LogLevels.Info);
            }
            else
            {
                Log.Information("No validation issues found");
                LogToFile("No validation issues found", LogLevels.Info);

                try
                {
                    double result = Counter.Count(parsed);
                    Counter.DisplayResult(result);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Log.Error(e.Message);
                    LogToFile(e.Message, LogLevels.Error);
                }

            }
            if (commonSetting.AutomaticalyRunNextCalculation)
            {
                isRunning = true;
            }
            else
            {
                Console.WriteLine("Press 'y' to continue. Press any another key to exit");
                string runNext = Console.ReadLine().ToLower();
                isRunning = runNext == "y";
            }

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

    public static void ConfigSerilog()
    {
        if (!Directory.Exists(logDirectoryName))
            Directory.CreateDirectory("logs");

        var infoPath = Path.Combine(logDirectoryName, "info-log.txt");
        var errorPath = Path.Combine(logDirectoryName, "error-log.txt");

        Log.Logger = new LoggerConfiguration()
            .WriteTo.File(infoPath, restrictedToMinimumLevel: LogEventLevel.Information)
            .WriteTo.File(errorPath, restrictedToMinimumLevel: LogEventLevel.Error)
            .CreateLogger();
    }

    public static void LogToFile(string message, LogLevels level)
    {
        if (!Directory.Exists(logDirectoryName))
            Directory.CreateDirectory("logs");

        string logFilePath = "log.txt";
        string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - [{level.ToString().ToUpper()}] {message}";
        File.AppendAllText(logFilePath, logEntry + Environment.NewLine);
    }
}