# Laboratoriya işi № 11 — Qısa hesabat

**Mövzu:** İstisnaların idarə edilməsi, Logging və Debugging
**Layihə:** Universitet tədbirlərinin idarə edilməsi (C# konsol proqramı)

## 1. Hansı xətalar aşkar edildi?

| № | Xəta halı | Exception |
|---|-----------|-----------|
| 1 | Tədbirin adı boşdur | `InvalidEventException` |
| 2 | Maksimum iştirakçı sayı 0 və ya mənfidir (və ya rəqəm deyil) | `InvalidEventException` |
| 3 | Tədbirin tarixi keçmişdir (və ya formatı yanlışdır) | `InvalidEventException` |
| 4 | Mövcud olmayan ID | `EventNotFoundException` |
| 5 | ID rəqəm deyil (məs. `abc`) | `FormatException` |
| 6 | Gözlənilməz xəta | `Exception` |

## 2. Xətalar necə idarə olundu?

- **Service səviyyəsində:** `EventService`-in hər metodunda `try-catch-finally`. `catch` xətanı `events-log.txt`-ə yazır və `throw;` ilə yuxarı ötürür; `finally` blokunda əməliyyatın bitdiyi qeyd olunur.
- **Custom exception:** `InvalidEventException` — ad, iştirakçı sayı və tarix səhv olduqda atılır.
- **Proqram səviyyəsində:** `Program.cs`-də menyu dövrü `try-catch-finally` içindədir. Tutulan xəta `HandleError()` metoduna verilir, o isə exception növünə görə istifadəçiyə anlaşılan mesaj göstərir. Proqram dayanmır, stack trace göstərilmir.
- **Logging:** hər əməliyyat `events-log.txt` faylına `tarix | əməliyyat | nəticə` formatında yazılır (uğur və ya `Error: ...`).

## 3. Debugging zamanı hansı alətlərdən istifadə edildi?

*(Visual Studio-da `DEBUGGING_QAYDASI.md` üzrə yerinə yetirdikdən sonra doldurun və screenshot-ları əlavə edin.)*

- Breakpoint
- Step Over (F10)
- Step Into (F11)
- Watch
- Locals
- Call Stack

Qəsdən yaradılmış xəta: `FindById`-də `_events[id]` (indeks ilə axtarış). Səbəb: Watch-da `_events.Count` və `id` dəyərləri müqayisə edilərək, Call Stack ilə xətanın `FindById`-də başladığı müəyyən edildi. Həll: `FirstOrDefault(e => e.Id == id)`.

## 4. Test nəticələri

Faktiki nəticələr `netice.txt` faylındadır (menyudan **4** seçməklə alınır).

| № | Test | Gözlənilən nəticə |
|---|------|-------------------|
| 1 | Düzgün tədbir əlavə etmək | Tədbir əlavə olunur |
| 2 | Boş tədbir adı daxil etmək | Xəta mesajı göstərilir |
| 3 | İştirakçı sayını -5 daxil etmək | Xəta idarə olunur |
| 4 | Mövcud olmayan ID axtarmaq | Tədbir tapılmadı mesajı |
| 5 | ID yerinə hərf daxil etmək | Proqram dayanmadan xətanı idarə edir |

Əlavə test: keçmiş tarix daxil etmək (xəta mesajı göstərilir).
