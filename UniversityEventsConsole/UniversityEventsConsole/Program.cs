using System.Text;
using UniversityEventsConsole;
using UniversityEventsConsole.Exceptions;
using UniversityEventsConsole.Services;

// Azərbaycan hərflərinin (ə, ı, ş, ç...) konsolda düzgün görünməsi üçün.
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var logger = new FileLogger();
var service = new EventService(logger);

// "dotnet run -- --test" ilə birbaşa testləri işlətmək olar.
if (args.Contains("--test"))
{
    SelfTests.Run(logger);
    return;
}

Console.WriteLine("=== Universitet Tədbirlərinin İdarə Edilməsi ===");
Console.WriteLine($"Log faylı: {logger.FilePath}");

var running = true;

while (running)
{
    Console.WriteLine();
    Console.WriteLine("1. Yeni tədbir əlavə et");
    Console.WriteLine("2. Bütün tədbirləri göstər");
    Console.WriteLine("3. ID-yə görə tədbir tap");
    Console.WriteLine("4. Testləri işlət (netice.txt yaranır)");
    Console.WriteLine("0. Çıxış");
    Console.Write("Seçiminiz: ");

    var choice = Console.ReadLine();

    // Bütün xətalar bu bloklarda MƏRKƏZLƏŞDİRİLMİŞ şəkildə tutulur,
    // proqram heç vaxt xəta ilə dayanmır və stack trace göstərilmir.
    try
    {
        switch (choice)
        {
            case "1":
                AddEvent();
                break;
            case "2":
                ListEvents();
                break;
            case "3":
                FindEvent();
                break;
            case "4":
                SelfTests.Run(logger);
                break;
            case "0":
            case null: // Ctrl+Z / giriş axını bitdi
                running = false;
                break;
            default:
                Console.WriteLine("Yanlış seçim. Zəhmət olmasa 0-4 arası daxil edin.");
                break;
        }
    }
    catch (Exception ex)
    {
        HandleError(ex);
    }
    finally
    {
        // Hər əməliyyatdan sonra (uğurlu və ya xətalı) işləyir.
        Console.WriteLine("----------------------------------------");
    }
}

Console.WriteLine("Proqram bağlandı.");

void AddEvent()
{
    Console.Write("Tədbirin adı: ");
    var name = Console.ReadLine();

    Console.Write("Tarix (məs. 20.12.2026): ");
    var date = Console.ReadLine();

    Console.Write("Maksimum iştirakçı sayı: ");
    var max = Console.ReadLine();

    var created = service.AddEvent(name, date, max);
    Console.WriteLine($"Tədbir əlavə olundu. ID: {created.Id}");
}

void ListEvents()
{
    var events = service.GetAllEvents();

    if (events.Count == 0)
    {
        Console.WriteLine("Hələ heç bir tədbir əlavə edilməyib.");
        return;
    }

    Console.WriteLine($"{"ID",-4} {"Ad",-30} {"Tarix",-12} {"İştirakçı",-10}");
    foreach (var e in events)
    {
        Console.WriteLine($"{e.Id,-4} {e.Name,-30} {e.EventDate.ToString("dd.MM.yyyy"),-12} {e.MaxParticipants,-10}");
    }
}

void FindEvent()
{
    Console.Write("Tədbirin ID-si: ");
    var rawId = Console.ReadLine();

    var found = service.FindById(rawId);
    Console.WriteLine($"ID: {found.Id}");
    Console.WriteLine($"Ad: {found.Name}");
    Console.WriteLine($"Tarix: {found.EventDate:dd.MM.yyyy}");
    Console.WriteLine($"Maksimum iştirakçı: {found.MaxParticipants}");
}

// Mərkəzləşdirilmiş xəta idarəetməsi: exception növünə görə istifadəçiyə anlaşılan mesaj.
void HandleError(Exception ex)
{
    switch (ex)
    {
        case InvalidEventException:
            Console.WriteLine($"[Yoxlama xətası] {ex.Message}");
            break;
        case EventNotFoundException:
            Console.WriteLine($"[Tapılmadı] {ex.Message}");
            break;
        case FormatException:
            Console.WriteLine($"[Format xətası] {ex.Message}");
            break;
        default:
            // Gözlənilməz xəta: ekranda yalnız ümumi mesaj, stack trace YOXDUR.
            Console.WriteLine("[Xəta] Gözlənilməz xəta baş verdi. Ətraflı məlumat log faylındadır.");
            logger.LogError("Unhandled", $"{ex.GetType().Name}: {ex.Message}");
            break;
    }
}
