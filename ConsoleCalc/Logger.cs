using ConsoleCalc.Enums;
using Serilog;
using Serilog.Events;
using System.Globalization;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Calculator.Logic")]


namespace ConsoleCalc;

public class Logger
{
    private static string logDirectoryName = "logs";
    public static void LogToFile(string message, LogLevels level)
    {
        if (!Directory.Exists(logDirectoryName))
            Directory.CreateDirectory("logs");

        string logFilePath = "log.txt";
        string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - [{level.ToString().ToUpper()}] {message}";
        File.AppendAllText(logFilePath, logEntry + Environment.NewLine);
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

        var time = DateTime.Parse();
    }
}
