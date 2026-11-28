namespace UniversityEventsConsole.Models;

/// <summary>
/// Universitet tədbirini təmsil edən model.
/// </summary>
public class Event
{
    /// <summary>Tədbirin identifikasiya nömrəsi.</summary>
    public int Id { get; set; }

    /// <summary>Tədbirin adı.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Tədbirin keçiriləcəyi tarix.</summary>
    public DateTime EventDate { get; set; }

    /// <summary>Maksimum iştirakçı sayı.</summary>
    public int MaxParticipants { get; set; }
}
