using System.Diagnostics;
using System.Globalization;
using UniversityEventsConsole.Exceptions;
using UniversityEventsConsole.Models;

namespace UniversityEventsConsole.Services;

/// <summary>
/// Tədbirlərin yaddaşda saxlanması və idarə olunması.
/// Hər əməliyyat try-catch-finally ilə qorunur və log faylına yazılır.
/// </summary>
public class EventService
{
    // İstifadəçi tarixi bu formatlardan biri ilə yaza bilər.
    private static readonly string[] DateFormats = { "dd.MM.yyyy", "yyyy-MM-dd", "dd/MM/yyyy" };

    private readonly List<Event> _events = new();
    private readonly FileLogger _logger;
    private int _nextId = 1;

    public EventService(FileLogger logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Yeni tədbir əlavə edir. Məlumatlar istifadəçidən mətn kimi gəlir,
    /// çevirmə və yoxlama burada edilir ki, bütün xətalar loglansın.
    /// </summary>
    public Event AddEvent(string? name, string? dateText, string? maxParticipantsText)
    {
        const string operation = "Add Event";

        try
        {
            // Əvvəl adı yoxlayırıq ki, boş ad olduqda həmin xəta göstərilsin.
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidEventException("Tədbirin adı boş ola bilməz.");
            }

            if (!int.TryParse(maxParticipantsText, out var maxParticipants))
            {
                throw new InvalidEventException("Maksimum iştirakçı sayı rəqəm olmalıdır.");
            }

            if (!DateTime.TryParseExact(dateText, DateFormats, CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var eventDate))
            {
                throw new InvalidEventException("Tarix formatı yanlışdır. Nümunə: 20.12.2026");
            }

            ValidateEvent(name, eventDate, maxParticipants);

            var newEvent = new Event
            {
                Id = _nextId++,
                Name = name.Trim(),
                EventDate = eventDate,
                MaxParticipants = maxParticipants
            };
            _events.Add(newEvent);

            _logger.Log(operation, "Success");
            return newEvent;
        }
        catch (Exception ex)
        {
            // Xətanı loglayırıq və yuxarı ötürürük — ekranda göstərməyi Program.cs edir.
            _logger.LogError(operation, ex.Message);
            throw;
        }
        finally
        {
            // Nəticə nə olursa olsun işləyir (Visual Studio Output pəncərəsində görünür).
            Debug.WriteLine($"[{operation}] əməliyyatı başa çatdı.");
        }
    }

    /// <summary>Bütün tədbirləri qaytarır.</summary>
    public IReadOnlyList<Event> GetAllEvents()
    {
        const string operation = "List Events";

        try
        {
            var snapshot = _events.ToList();
            _logger.Log(operation, "Success");
            return snapshot;
        }
        catch (Exception ex)
        {
            _logger.LogError(operation, ex.Message);
            throw;
        }
        finally
        {
            Debug.WriteLine($"[{operation}] əməliyyatı başa çatdı.");
        }
    }

    /// <summary>
    /// ID-yə görə tədbiri tapır. ID mətn kimi gəlir ki, rəqəm olmayan hal yoxlanıla bilsin.
    /// </summary>
    public Event FindById(string? rawId)
    {
        const string operation = "Find Event";

        try
        {
            // ID rəqəm deyilsə FormatException atılır.
            if (!int.TryParse(rawId, out var id))
            {
                throw new FormatException("ID yalnız rəqəmlərdən ibarət olmalıdır.");
            }

            var found = _events.FirstOrDefault(e => e.Id == id);

            if (found is null)
            {
                throw new EventNotFoundException(id);
            }

            _logger.Log(operation, "Success");
            return found;
        }
        catch (Exception ex)
        {
            _logger.LogError(operation, ex.Message);
            throw;
        }
        finally
        {
            Debug.WriteLine($"[{operation}] əməliyyatı başa çatdı.");
        }
    }

    /// <summary>Tədbir məlumatlarını yoxlayır, səhv varsa InvalidEventException atır.</summary>
    public void ValidateEvent(string? name, DateTime eventDate, int maxParticipants)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidEventException("Tədbirin adı boş ola bilməz.");
        }

        if (maxParticipants <= 0)
        {
            throw new InvalidEventException("Maksimum iştirakçı sayı 0-dan böyük olmalıdır.");
        }

        if (eventDate.Date < DateTime.Today)
        {
            throw new InvalidEventException("Tədbirin tarixi keçmiş tarix ola bilməz.");
        }
    }
}
