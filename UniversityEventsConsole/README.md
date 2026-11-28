# Universitet Tədbirləri — C# Konsol Proqramı (Laboratoriya işi № 11)

İstisnaların idarə edilməsi, Logging və Debugging.

## Quraşdırma

1. .NET SDK lazımdır (`dotnet --version` ilə yoxlayın).
   Layihə `net8.0` üçün yazılıb. Kompüterinizdə .NET 9 və ya 10 varsa, `UniversityEventsConsole.csproj` faylında `<TargetFramework>` dəyərini (məs. `net10.0`) dəyişin.
2. `UniversityEventsConsole.sln` faylını Visual Studio-da açın və **F5** basın.

Heç bir əlavə paket (NuGet) lazım deyil.

## İstifadə

Proqram menyu ilə işləyir:

```
1. Yeni tədbir əlavə et
2. Bütün tədbirləri göstər
3. ID-yə görə tədbir tap
4. Testləri işlət (netice.txt yaranır)
0. Çıxış
```

Tarix formatı: `20.12.2026` (həmçinin `2026-12-20` qəbul olunur).

## Test nəticəsi və log faylı

- Menyudan **4** seçin və ya terminalda: `dotnet run --project UniversityEventsConsole -- --test`
- Testlər ekrana çıxır və `netice.txt` faylına yazılır.
- Bütün əməliyyatlar `events-log.txt` faylına yazılır.
- Hər iki fayl proqramın işlədiyi qovluqda yaranır. Visual Studio-da bu adətən
  `UniversityEventsConsole\bin\Debug\net8.0\` qovluğudur. Dəqiq yol proqram açılanda ekranda yazılır.

## Qovluq quruluşu

```
UniversityEventsConsole/
  Models/        Event
  Exceptions/    InvalidEventException, EventNotFoundException
  Services/      EventService, FileLogger
  Program.cs     Menyu və mərkəzləşdirilmiş xəta idarəetməsi (HandleError)
  SelfTests.cs   5 əsas test + 1 əlavə test
```
