using System.Text;
using UniversityEventsConsole.Exceptions;
using UniversityEventsConsole.Services;

namespace UniversityEventsConsole;

/// <summary>
/// Tapşırıqdakı 5 testi avtomatik işlədir, ekrana çıxarır və netice.txt faylına yazır.
/// </summary>
public static class SelfTests
{
    public static void Run(FileLogger logger)
    {
        var service = new EventService(logger);
        var lines = new List<string>();
        var total = 0;
        var passed = 0;

        void Report(string text)
        {
            Console.WriteLine(text);
            lines.Add(text);
        }

        // action: yoxlanan əməliyyat; expectedException: null isə xəta ATILMAMALIDIR
        void Test(string title, string expected, Action action, Type? expectedException)
        {
            total++;
            string actual;
            bool ok;

            try
            {
                action();
                actual = "Xəta atılmadı, əməliyyat uğurla bitdi";
                ok = expectedException is null;
            }
            catch (Exception ex)
            {
                // Proqram dayanmır — xətanı tutub nəticəni müqayisə edirik.
                actual = $"{ex.GetType().Name}: {ex.Message}";
                ok = expectedException is not null && ex.GetType() == expectedException;
            }

            if (ok)
            {
                passed++;
            }

            Report($"Test {total}: {title}");
            Report($"  Gözlənilən : {expected}");
            Report($"  Nəticə     : {actual}");
            Report($"  Status     : {(ok ? "PASS" : "FAIL")}");
            Report(string.Empty);
        }

        var futureDate = DateTime.Today.AddDays(30).ToString("dd.MM.yyyy");

        Report("=== Laboratoriya işi № 11 — Test nəticələri ===");
        Report($"Tarix: {DateTime.Now:yyyy-MM-dd HH:mm}");
        Report(string.Empty);

        Test("Düzgün tədbir əlavə etmək",
            "Tədbir əlavə olunur",
            () => service.AddEvent("Texnologiya Konfransı", futureDate, "100"),
            null);

        Test("Boş tədbir adı daxil etmək",
            "Xəta mesajı göstərilir (InvalidEventException)",
            () => service.AddEvent("", futureDate, "100"),
            typeof(InvalidEventException));

        Test("İştirakçı sayını -5 daxil etmək",
            "Xəta idarə olunur (InvalidEventException)",
            () => service.AddEvent("Karyera Günü", futureDate, "-5"),
            typeof(InvalidEventException));

        Test("Mövcud olmayan ID axtarmaq",
            "Tədbir tapılmadı mesajı (EventNotFoundException)",
            () => service.FindById("999"),
            typeof(EventNotFoundException));

        Test("ID yerinə hərf daxil etmək",
            "Proqram dayanmadan xətanı idarə edir (FormatException)",
            () => service.FindById("abc"),
            typeof(FormatException));

        Test("Əlavə: keçmiş tarix daxil etmək",
            "Xəta mesajı göstərilir (InvalidEventException)",
            () => service.AddEvent("Köhnə tədbir", "01.01.2020", "50"),
            typeof(InvalidEventException));

        Report($"Yekun: {passed}/{total} test uğurlu keçdi.");

        var resultPath = Path.Combine(Directory.GetCurrentDirectory(), "netice.txt");
        File.WriteAllLines(resultPath, lines, Encoding.UTF8);
        Console.WriteLine($"Nəticə faylı: {resultPath}");
        Console.WriteLine($"Log faylı   : {logger.FilePath}");
    }
}
