namespace Kurier.Domain.Przesylki;

public sealed class NiedozwolonaOperacjaException : InvalidOperationException
{
    public NiedozwolonaOperacjaException(string operacja, string status, string? powod = null)
        : base($"Operacja '{operacja}' jest niedozwolona w statusie '{status}'." +
               (powod is null ? string.Empty : $" {powod}"))
    {
        Operacja = operacja;
        Status = status;
    }

    public string Operacja { get; }

    public string Status { get; }
}
