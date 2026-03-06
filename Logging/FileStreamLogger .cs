using Logging.Enums;
using System.Text;

namespace Logging;

public class FileStreamLogger : IDisposable
{
    string dirName = "logs";
    string fileName = "stream-log.txt";
    private FileStream _fileStream;
    private StreamWriter _writer;
    private bool _disposed = false;

    public FileStreamLogger()
    {
        if (!Directory.Exists(dirName))
        {
            Directory.CreateDirectory(dirName);
        }
        string path = Path.Combine(dirName, fileName);
        _fileStream = new FileStream(path, FileMode.Append, FileAccess.Write);
        _writer = new StreamWriter(_fileStream, Encoding.UTF8);
    }
    public void Log(string message, LogLevels level)
    {
        string entry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {message}";
        _writer.WriteLine(entry);
    }

    public void Info(string message) => Log(message, LogLevels.Info);
    public void Warning(string message) => Log(message, LogLevels.Warning);
    public void Error(string message) => Log(message, LogLevels.Error);

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                _writer?.Dispose();
                _fileStream?.Dispose();
            }

            Console.WriteLine("Dispose executed");
            _disposed = true;
        }
    }

    ~FileStreamLogger()
    {
        Console.WriteLine("Finalizer executed");
        Dispose(false);
    }
}
