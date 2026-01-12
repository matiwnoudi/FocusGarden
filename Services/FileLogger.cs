using System.Diagnostics;
using System.Text;

namespace FocusGarden.Services;

public static class FileLogger
{
    private static readonly string LogFilePath = Path.Combine(FileSystem.AppDataDirectory, "app_debug.log");
    private static readonly object _lock = new object();

    public static void Log(string message, string level = "INFO")
    {
        var logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [{level}] {message}";
        
        // Write to Debug (VS Code Debug Console)
        Debug.WriteLine(logEntry);
        
        // Write to Console (Terminal)
        Console.WriteLine(logEntry);
        
        // Write to file
        try
        {
            lock (_lock)
            {
                File.AppendAllText(LogFilePath, logEntry + Environment.NewLine, Encoding.UTF8);
            }
        }
        catch (Exception ex)
        {
            // If file write fails, at least show in console
            Console.WriteLine($"⚠️ Failed to write to log file: {ex.Message}");
        }
    }

    public static void LogError(string message, Exception? ex = null)
    {
        var errorMessage = message;
        if (ex != null)
        {
            errorMessage += $"\n  Exception: {ex.GetType().Name}\n  Message: {ex.Message}\n  StackTrace: {ex.StackTrace}";
            if (ex.InnerException != null)
            {
                errorMessage += $"\n  Inner Exception: {ex.InnerException.Message}";
            }
        }
        Log(errorMessage, "ERROR");
    }

    public static void LogWarning(string message)
    {
        Log(message, "WARN");
    }

    public static void LogInfo(string message)
    {
        Log(message, "INFO");
    }

    public static string GetLogFilePath()
    {
        return LogFilePath;
    }

    public static void ClearLog()
    {
        try
        {
            if (File.Exists(LogFilePath))
            {
                File.Delete(LogFilePath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to clear log: {ex.Message}");
        }
    }
}
