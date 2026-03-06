using Logging.Enums;

namespace Logging;

public class Logger
{
    private static string logDirectoryName = "logs";
    private static string logFileName = "log.txt";
    public static void LogToFile(string message, LogLevels level)
    {
        if (!Directory.Exists(logDirectoryName))
            Directory.CreateDirectory(logDirectoryName);

        string logFilePath = Path.Combine(logDirectoryName, logFileName);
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

}
