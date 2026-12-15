namespace Kurier.Domain.Wycena;

/// <summary>
/// Kalkulator wyliczający cenę przesyłki kurierskiej na podstawie jej wagi oraz wymiarów.
/// </summary>
public class KalkulatorCeny
{
    /// <summary>
    /// Maksymalna dopuszczalna waga przesyłki w kilogramach.
    /// </summary>
    public const decimal MaksymalnaWagaKg = 30m;

    /// <summary>
    /// Próg długości najdłuższego boku w centymetrach, powyżej którego naliczana jest dopłata gabarytowa.
    /// </summary>
    public const decimal ProgGabarytowyCm = 60m;

    /// <summary>
    /// Maksymalna dopuszczalna długość najdłuższego boku przesyłki w centymetrach.
    /// </summary>
    public const decimal MaksymalnyBokCm = 120m;

    /// <summary>
    /// Kwota dopłaty gabarytowej doliczana, gdy najdłuższy bok przekracza <see cref="ProgGabarytowyCm"/>.
    /// </summary>
    public const decimal DoplataGabarytowa = 15.00m;

    /// <summary>
    /// Oblicza całkowitą cenę przesyłki w złotych na podstawie wagi oraz trzech wymiarów paczki.
    /// </summary>
    /// <param name="wagaKg">Waga paczki w kilogramach (musi być większa od 0 i nie większa niż 30 kg).</param>
    /// <param name="dlugoscCm">Długość paczki w centymetrach (musi być większa od 0).</param>
    /// <param name="szerokoscCm">Szerokość paczki w centymetrach (musi być większa od 0).</param>
    /// <param name="wysokoscCm">Wysokość paczki w centymetrach (musi być większa od 0).</param>
    /// <returns>Całkowita cena przesyłki w złotych.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Zgłaszany, gdy <paramref name="wagaKg"/> lub którykolwiek z wymiarów jest mniejszy bądź równy zero.
    /// </exception>
    /// <exception cref="PaczkaPozaLimitemException">
    /// Zgłaszany, gdy <paramref name="wagaKg"/> przekracza 30 kg lub najdłuższy bok przekracza 120 cm.
    /// </exception>
    public decimal ObliczCene(decimal wagaKg, decimal dlugoscCm, decimal szerokoscCm, decimal wysokoscCm)
    {
        WalidujParametryWejsciowe(wagaKg, dlugoscCm, szerokoscCm, wysokoscCm);

        decimal najdluzszyBokCm = WyznaczNajdluzszyBok(dlugoscCm, szerokoscCm, wysokoscCm);
        SprawdzLimityPrzesylki(wagaKg, najdluzszyBokCm);

        decimal cenaBazowa = WyznaczCeneBazowa(wagaKg);
        decimal doplata = najdluzszyBokCm > ProgGabarytowyCm ? DoplataGabarytowa : 0m;

        return cenaBazowa + doplata;
    }

    private static void WalidujParametryWejsciowe(
        decimal wagaKg,
        decimal dlugoscCm,
        decimal szerokoscCm,
        decimal wysokoscCm)
    {
        if (wagaKg <= 0m)
            throw new ArgumentOutOfRangeException(nameof(wagaKg), wagaKg, "Waga paczki musi być większa od zera.");

        if (dlugoscCm <= 0m)
            throw new ArgumentOutOfRangeException(nameof(dlugoscCm), dlugoscCm, "Długość paczki musi być większa od zera.");

        if (szerokoscCm <= 0m)
            throw new ArgumentOutOfRangeException(nameof(szerokoscCm), szerokoscCm, "Szerokość paczki musi być większa od zera.");

        if (wysokoscCm <= 0m)
            throw new ArgumentOutOfRangeException(nameof(wysokoscCm), wysokoscCm, "Wysokość paczki musi być większa od zera.");
    }

    private static decimal WyznaczNajdluzszyBok(decimal dlugoscCm, decimal szerokoscCm, decimal wysokoscCm)
    {
        return Math.Max(dlugoscCm, Math.Max(szerokoscCm, wysokoscCm));
    }

    private static void SprawdzLimityPrzesylki(decimal wagaKg, decimal najdluzszyBokCm)
    {
        if (wagaKg > MaksymalnaWagaKg)
        {
            throw new PaczkaPozaLimitemException(
                wagaKg,
                najdluzszyBokCm,
                $"Waga paczki ({wagaKg} kg) przekracza maksymalny limit {MaksymalnaWagaKg} kg.");
        }

        if (najdluzszyBokCm > MaksymalnyBokCm)
        {
            throw new PaczkaPozaLimitemException(
                wagaKg,
                najdluzszyBokCm,
                $"Najdłuższy bok paczki ({najdluzszyBokCm} cm) przekracza maksymalny limit {MaksymalnyBokCm} cm.");
        }
    }

    private static decimal WyznaczCeneBazowa(decimal wagaKg)
    {
        return wagaKg switch
        {
            <= 1m => 12.00m,
            <= 5m => 18.00m,
            <= 10m => 25.00m,
            <= 20m => 35.00m,
            _ => 50.00m
        };
    }
}