namespace Kurier.Domain.Przesylki;

/// <summary>
/// Wyjątek zgłaszany, gdy operacja na przesyłce nie jest dozwolona w jej aktualnym statusie
/// (np. anulowanie zlecenia po odbiorze paczki od nadawcy).
/// </summary>
public sealed class NiedozwolonaOperacjaException : InvalidOperationException
{
    /// <summary>Tworzy wyjątek opisujący niedozwoloną operację.</summary>
    /// <param name="operacja">Nazwa operacji, której nie wolno wykonać.</param>
    /// <param name="status">Nazwa statusu, w którym operacja została wywołana.</param>
    /// <param name="powod">Opcjonalne dodatkowe wyjaśnienie, dlaczego operacja jest niedozwolona.</param>
    public NiedozwolonaOperacjaException(string operacja, string status, string? powod = null)
        : base($"Operacja '{operacja}' jest niedozwolona w statusie '{status}'." +
               (powod is null ? string.Empty : $" {powod}"))
    {
        Operacja = operacja;
        Status = status;
    }

    /// <summary>Nazwa operacji, której nie wolno wykonać.</summary>
    public string Operacja { get; }

    /// <summary>Nazwa statusu, w którym operacja została wywołana.</summary>
    public string Status { get; }
}
