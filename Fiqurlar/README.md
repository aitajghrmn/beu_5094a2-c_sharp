# Fiqurlar (C# WinForms)

Paint-ə bənzər sadə fiqur redaktoru.

## Funksiyalar
- Fiqurlar: düzbucaq, ellips, üçbucaq, xətt
- **Seç** alətini seçib fiqura klik edin, sonra:
  - fiqurun içindən sürüşdürsəniz yeri dəyişir
  - künc/kənar kvadratlarından sürüşdürsəniz ölçüsü dəyişir (MouseMove ilə)
- Rəng seçimi: palitra (sol klik = kontur, sağ klik = doldurma), ya da "Kontur rəngi" / "Doldurma rəngi" düymələri (ColorDialog)
- Doldur seçimi və xətt qalınlığı
- Yadda saxla / Aç (`.fgr`, JSON formatında), PNG kimi saxla
- `Delete` düyməsi seçilmiş fiquru silir

## İşə salmaq
Visual Studio-da `Fiqurlar.csproj` faylını açın və F5 basın,
ya da terminalda:

    dotnet run

Tələb: .NET 8 SDK (Windows).

## Fayllar
- `ShapeItem.cs` – fiqur modeli (çəkmə, yoxlama, JSON)
- `CanvasPanel.cs` – mouse hadisələri (MouseDown / MouseMove / MouseUp)
- `MainForm.cs` – interfeys, rənglər, fayl əməliyyatları
