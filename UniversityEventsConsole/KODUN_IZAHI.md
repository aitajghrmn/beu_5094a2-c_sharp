# Kodun izahı (müdafiə üçün qısa şparqalka)

## Proqram necə işləyir

```
Program.cs (menyu) → EventService (yoxlama + əməliyyat) → FileLogger (events-log.txt)
        ▲                          │
        └──── exception atılır ────┘  → HandleError() ekrana anlaşılan mesaj yazır
```

1. `Program.cs` menyunu göstərir və istifadəçinin seçimini oxuyur.
2. Seçimə görə `EventService`-in metodu çağırılır (əlavə et, siyahı, ID ilə tap).
3. Service məlumatı yoxlayır, əməliyyatı edir və nəticəni `FileLogger` vasitəsilə `events-log.txt`-ə yazır.
4. Xəta olarsa service onu loglayır və `throw;` ilə yuxarı ötürür.
5. `Program.cs`-də `try-catch-finally` xətanı tutur, `HandleError()` exception növünə görə mesaj göstərir. Proqram dayanmır, stack trace göstərilmir.

## Fayl-fayl izah

| Fayl | Nə edir |
|------|---------|
| `Models/Event.cs` | Tədbir modeli: Id, Name, EventDate, MaxParticipants |
| `Exceptions/InvalidEventException.cs` | Custom exception: ad boş, iştirakçı sayı səhv, tarix etibarsız |
| `Exceptions/EventNotFoundException.cs` | ID tapılmadıqda |
| `Services/EventService.cs` | AddEvent, GetAllEvents, FindById, ValidateEvent. Hər metodda try-catch-finally |
| `Services/FileLogger.cs` | Log faylına `tarix \| əməliyyat \| nəticə` formatında yazır |
| `Program.cs` | Menyu dövrü, `try-catch-finally`, `HandleError()` |
| `SelfTests.cs` | Testləri işlədib `netice.txt` yaradır |

## try-catch-finally harada və niyə?

`EventService` metodlarında:
- **try** — yoxlama və əsl əməliyyat.
- **catch** — xətanı `events-log.txt`-ə `Error: ...` kimi yazır, sonra `throw;` ilə yuxarı ötürür (`throw ex;` yox, çünki `throw;` stack trace-i saxlayır).
- **finally** — nəticədən asılı olmayaraq işləyir (Visual Studio Output pəncərəsinə mesaj yazır).

`Program.cs`-də menyu dövrünün içindəki `try-catch-finally` isə bütün proqram üçün ümumi "təhlükəsizlik toru"dur: hansı xəta atılsa da proqram dayanmır. `finally`-də hər əməliyyatdan sonra ayırıcı xətt çıxarılır.

## Xəta növləri

| Exception | Mesaj növü | Hal |
|-----------|------------|-----|
| `InvalidEventException` | [Yoxlama xətası] | Boş ad, iştirakçı ≤ 0, rəqəm olmayan say, yanlış tarix formatı, keçmiş tarix |
| `EventNotFoundException` | [Tapılmadı] | Belə ID yoxdur |
| `FormatException` | [Format xətası] | ID rəqəm deyil (`abc`) |
| Digər | [Xəta] ümumi mesaj | Gözlənilməz xəta, detal yalnız loga |

## Ehtimal olunan suallar

**Niyə ID-ni `int` yox, `string` kimi oxuyuruq?**
`Console.ReadLine()` zatən mətn qaytarır. `int.Parse` istifadə etsək "abc" daxil edildikdə proqram xəta ilə dayanar. `int.TryParse` ilə yoxlayıb özümüz `FormatException` atırıq və loglayırıq.

**Niyə `AddEvent` mətn qəbul edir, hazır `int` və `DateTime` yox?**
Çevirmə səhvləri (rəqəm olmayan say, yanlış tarix) də eyni `try` blokunda tutulsun və `events-log.txt`-ə düşsün deyə.

**`throw;` ilə `throw ex;` fərqi nədir?**
`throw;` orijinal stack trace-i saxlayır, `throw ex;` isə onu sıfırlayır.

**`finally` nə üçündür?**
Xəta olsun-olmasın həmişə işləyir. Adətən resursları bağlamaq və ya "əməliyyat bitdi" kimi iz buraxmaq üçün istifadə olunur.

**Stack trace niyə göstərilmir?**
Daxili quruluşu açır və istifadəçi üçün anlaşılmazdır. İstifadəçiyə yalnız aydın mesaj göstərilir.

**Log faylı harada yaranır?**
Proqramın işlədiyi qovluqda (`Directory.GetCurrentDirectory()`). Yol proqram açılanda ekranda yazılır.
