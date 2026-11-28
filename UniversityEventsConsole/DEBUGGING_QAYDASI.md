# Debugging tapşırığı: addım-addım (screenshot üçün)

Bu hissəni Visual Studio-da özünüz yerinə yetirib ən azı 3 screenshot çəkməlisiniz.

## 1. Qəsdən xəta yaradın

`Services/EventService.cs` faylında `FindById` metodunda bu sətri

```csharp
var found = _events.FirstOrDefault(e => e.Id == id);
```

belə dəyişin (səhv: ID əvəzinə siyahı indeksi istifadə olunur):

```csharp
var found = _events[id];
```

Nəticə: bir tədbir əlavə edib ID kimi `1` axtaranda `ArgumentOutOfRangeException` atılır (indeks 0-dan başlayır, siyahıda yalnız 1 element var). Bu gözlənilməz xətadır, `HandleError` onu tutur və ekranda ümumi mesaj çıxır. Səbəbi debugging ilə tapacaqsınız.

## 2. Debugging alətləri

1. **Breakpoint** — `var found = _events[id];` sətrinin solundakı boz zolağa klikləyin (qırmızı nöqtə). **F5** ilə işə salın, menyudan `1` seçib bir tədbir əlavə edin (məs. ad: Test, tarix: 20.12.2026, say: 100), sonra `3` seçib ID kimi `1` yazın. Proqram breakpoint-də dayanacaq. 📸 **Screenshot 1**
2. **Locals** (Debug → Windows → Locals) — `id`, `rawId` dəyərlərinə baxın.
3. **Watch** (Debug → Windows → Watch 1) — `_events.Count` və `id` ifadələrini əlavə edin. `id = 1`, `_events.Count = 1` olduğunu görəcəksiniz: indeks 1 mövcud deyil (yalnız 0 var). 📸 **Screenshot 2** (Locals + Watch)
4. **Step Over (F10)** — sətri icra edin və xətanın atıldığını görün.
5. **Step Into (F11)** — məsələn `Program.cs`-də `service.FindById(rawId)` sətrində F11 ilə service-in içinə daxil olun.
6. **Call Stack** (Debug → Windows → Call Stack) — xəta anında çağırış zəncirini görün: `EventService.FindById` ← `FindEvent` ← `Main`. 📸 **Screenshot 3**

## 3. Xətanı düzəldin

Sətri əvvəlki halına qaytarın:

```csharp
var found = _events.FirstOrDefault(e => e.Id == id);
```

## 4. Hesabata yazın

- Xəta: `ArgumentOutOfRangeException` — `_events[id]` səhv indeksləmə.
- Səbəb necə tapıldı: Watch-da `_events.Count` ilə `id` müqayisə edildi, Call Stack xətanın `FindById`-də başladığını göstərdi.
- Həll: ID ilə axtarışı `FirstOrDefault(e => e.Id == id)` ilə əvəz etmək.
