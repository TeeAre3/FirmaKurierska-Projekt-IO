namespace Kurier.Domain.Wycena;

public class KalkulatorCeny
{
    public decimal ObliczCene(decimal wagaKg, decimal dlugoscCm, decimal szerokoscCm, decimal wysokoscCm)
    {
        return WyznaczCeneBazowa(wagaKg);
    }

    private static decimal WyznaczCeneBazowa(decimal wagaKg)
    {
        if (wagaKg <= 1m) return 12.00m;
        if (wagaKg <= 5m) return 18.00m;
        if (wagaKg <= 10m) return 25.00m;
        if (wagaKg <= 20m) return 35.00m;
        return 50.00m;
    }
}