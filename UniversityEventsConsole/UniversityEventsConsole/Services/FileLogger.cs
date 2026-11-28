using System.Diagnostics;
using System.Text;

namespace UniversityEventsConsole.Services;

/// <summary>
/// Əməliyyatları events-log.txt faylına yazır.
/// Format:  2026-11-28 10:30 | Add Event | Success
///          2026-11-28 10:35 | Find Event | Error: Tədbir tapılmadı (ID: 99).
/// </summary>
public class FileLogger
{
    private readonly string _filePath;

    public FileLogger(string? filePath = null)
    {
        // Standart: proqramın işlədiyi qovluqda events-log.txt
        _filePath = filePath ?? Path.Combine(Directory.GetCurrentDirectory(), "events-log.txt");
    }

    public string FilePath => _filePath;

    /// <summary>Əməliyyatı və nəticəsini log faylına yazır.</summary>
    public void Log(string operation, string result)
    {
        var line = $"{DateTime.Now:yyyy-MM-dd HH:mm} | {operation} | {result}";

        try
        {
            File.AppendAllText(_filePath, line + Environment.NewLine, Encoding.UTF8);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Log yazıla bilmirsə proqram dayanmamalıdır.
            Debug.WriteLine($"Log faylına yazmaq mümkün olmadı: {ex.Message}");
        }
    }

    /// <summary>Əməliyyatın xəta ilə bitdiyini log faylına yazır.</summary>
    public void LogError(string operation, string errorMessage)
    {
        Log(operation, $"Error: {errorMessage}");
    }
}
