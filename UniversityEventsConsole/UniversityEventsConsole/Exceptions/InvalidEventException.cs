namespace UniversityEventsConsole.Exceptions;

/// <summary>
/// Tədbir məlumatları düzgün olmadıqda atılan xüsusi exception:
/// ad boşdur, iştirakçı sayı səhvdir və ya tarix etibarsızdır.
/// </summary>
public class InvalidEventException : Exception
{
    public InvalidEventException(string message) : base(message)
    {
    }
}
