using Logging.Enums;

namespace Logging;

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

    public static void Info(string message) { 
        LogToFile(message, LogLevels.Info);
    }
    public static void Error(string message)
    {
        LogToFile(message, LogLevels.Error);
    }
    public static void Warning(string message)
    {
        LogToFile(message, LogLevels.Warning);
    }

    //public static void ConfigSerilog()
    //{
    //    if (!Directory.Exists(logDirectoryName))
    //        Directory.CreateDirectory("logs");

    //    var infoPath = Path.Combine(logDirectoryName, "info-log.txt");
    //    var errorPath = Path.Combine(logDirectoryName, "error-log.txt");

    //    Log.Logger = new LoggerConfiguration()
    //        .WriteTo.File(infoPath, restrictedToMinimumLevel: LogEventLevel.Information)
    //        .WriteTo.File(errorPath, restrictedToMinimumLevel: LogEventLevel.Error)
    //        .CreateLogger();
    //}
}
