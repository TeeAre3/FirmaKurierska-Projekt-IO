namespace Kurier.Domain.Wycena;

public class KalkulatorCeny
{
    public decimal ObliczCene(decimal wagaKg, decimal dlugoscCm, decimal szerokoscCm, decimal wysokoscCm)
    {
        return WyznaczCeneBazowa(wagaKg);
    }

    private static decimal WyznaczCeneBazowa(decimal wagaKg) => 12.00m;
}