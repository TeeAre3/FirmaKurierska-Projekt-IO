namespace Kurier.Domain.Wycena;

/// <summary>
/// Wyjątek zgłaszany, gdy paczka przekracza dopuszczalną wagę lub maksymalny wymiar przesyłki.
/// </summary>
public class PaczkaPozaLimitemException : Exception
{
    /// <summary>
    /// Waga przesyłki w kilogramach, dla której zgłoszono przekroczenie limitu.
    /// </summary>
    public decimal WagaKg { get; }

    /// <summary>
    /// Najdłuższy bok przesyłki w centymetrach, dla którego zgłoszono przekroczenie limitu.
    /// </summary>
    public decimal NajdluzszyBokCm { get; }

    /// <summary>
    /// Inicjalizuje nową instancję wyjątku <see cref="PaczkaPozaLimitemException"/>.
    /// </summary>
    /// <param name="wagaKg">Waga przesyłki w kilogramach.</param>
    /// <param name="najdluzszyBokCm">Najdłuższy bok przesyłki w centymetrach.</param>
    /// <param name="komunikat">Opis przyczyny odrzucenia przesyłki.</param>
    public PaczkaPozaLimitemException(decimal wagaKg, decimal najdluzszyBokCm, string komunikat)
        : base(komunikat)
    {
        WagaKg = wagaKg;
        NajdluzszyBokCm = najdluzszyBokCm;
    }
}