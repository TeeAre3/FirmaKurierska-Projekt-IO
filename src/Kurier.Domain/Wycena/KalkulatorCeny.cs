namespace Kurier.Domain.Wycena;

public class KalkulatorCeny
{
    public decimal ObliczCene(decimal wagaKg, decimal dlugoscCm, decimal szerokoscCm, decimal wysokoscCm)
    {
        if (wagaKg <= 0m) throw new ArgumentOutOfRangeException(nameof(wagaKg));
        if (dlugoscCm <= 0m) throw new ArgumentOutOfRangeException(nameof(dlugoscCm));
        if (szerokoscCm <= 0m) throw new ArgumentOutOfRangeException(nameof(szerokoscCm));
        if (wysokoscCm <= 0m) throw new ArgumentOutOfRangeException(nameof(wysokoscCm));

        decimal najdluzszyBokCm = WyznaczNajdluzszyBok(dlugoscCm, szerokoscCm, wysokoscCm);
        if (wagaKg > 30m) throw new PaczkaPozaLimitemException(wagaKg, najdluzszyBokCm, "Przekroczona waga.");
        if (najdluzszyBokCm > 120m) throw new PaczkaPozaLimitemException(wagaKg, najdluzszyBokCm, "Przekroczony bok.");

        decimal cenaBazowa = WyznaczCeneBazowa(wagaKg);
        decimal doplata = najdluzszyBokCm > 60m ? 15.00m : 0m;
        return cenaBazowa + doplata;
    }

    private static decimal WyznaczNajdluzszyBok(decimal dlugoscCm, decimal szerokoscCm, decimal wysokoscCm)
        => Math.Max(dlugoscCm, Math.Max(szerokoscCm, wysokoscCm));

    private static decimal WyznaczCeneBazowa(decimal wagaKg) => wagaKg switch
    {
        <= 1m => 12.00m,
        <= 5m => 18.00m,
        <= 10m => 25.00m,
        <= 20m => 35.00m,
        _ => 50.00m
    };
}