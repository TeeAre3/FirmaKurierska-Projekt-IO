namespace Kurier.Domain.Wycena;

public class KalkulatorCeny
{
    public decimal ObliczCene(decimal wagaKg, decimal dlugoscCm, decimal szerokoscCm, decimal wysokoscCm)
    {
        decimal cenaBazowa = WyznaczCeneBazowa(wagaKg);
        decimal maxBok = Math.Max(dlugoscCm, Math.Max(szerokoscCm, wysokoscCm));
        return maxBok > 60m ? cenaBazowa + 15.00m : cenaBazowa;
    }

    private static decimal WyznaczCeneBazowa(decimal wagaKg) => wagaKg switch
    {
        <= 1m => 12.00m,
        <= 5m => 18.00m,
        <= 10m => 25.00m,
        <= 20m => 35.00m,
        _ => 50.00m
    };
}