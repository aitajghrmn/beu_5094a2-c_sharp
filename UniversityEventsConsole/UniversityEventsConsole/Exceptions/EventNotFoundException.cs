namespace UniversityEventsConsole.Exceptions;

/// <summary>
/// Verilən ID-yə uyğun tədbir tapılmadıqda atılır.
/// </summary>
public class EventNotFoundException : Exception
{
    public EventNotFoundException(int id)
        : base($"Tədbir tapılmadı (ID: {id}).")
    {
    }
}
