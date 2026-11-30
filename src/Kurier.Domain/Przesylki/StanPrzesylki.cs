namespace Kurier.Domain.Przesylki;

internal abstract class StanPrzesylki
{
    public abstract string Nazwa { get; }

    public virtual bool CzyKoncowy => false;

    public virtual void PotwierdzPlatnosc(Przesylka przesylka, string numerPrzesylki)
        => throw Niedozwolona(nameof(PotwierdzPlatnosc));

    public virtual void OdrzucPlatnosc(Przesylka przesylka)
        => throw Niedozwolona(nameof(OdrzucPlatnosc));

    public virtual void Anuluj(Przesylka przesylka)
        => throw Niedozwolona(nameof(Anuluj));

    public virtual void PrzydzielKurieraDoOdbioru(Przesylka przesylka, string kurier)
        => throw Niedozwolona(nameof(PrzydzielKurieraDoOdbioru));

    public virtual void RejestrujOdbiorOdNadawcy(Przesylka przesylka)
        => throw Niedozwolona(nameof(RejestrujOdbiorOdNadawcy));

    public virtual void PrzyjmijWMagazynie(Przesylka przesylka)
        => throw Niedozwolona(nameof(PrzyjmijWMagazynie));

    public virtual void PrzypiszDoTrasy(Przesylka przesylka)
        => throw Niedozwolona(nameof(PrzypiszDoTrasy));

    public virtual void PotwierdzDoreczenie(Przesylka przesylka)
        => throw Niedozwolona(nameof(PotwierdzDoreczenie));

    public virtual void RejestrujNieudanaProbe(Przesylka przesylka)
        => throw Niedozwolona(nameof(RejestrujNieudanaProbe));

    public virtual void ZlecZwrot(Przesylka przesylka)
        => throw Niedozwolona(nameof(ZlecZwrot));

    public virtual void PrzyjmijZwrot(Przesylka przesylka)
        => throw Niedozwolona(nameof(PrzyjmijZwrot));

    protected NiedozwolonaOperacjaException Niedozwolona(string operacja, string? powod = null)
        => new(operacja, Nazwa, powod);

    protected static void WymagajTekstu(string? wartosc, string nazwaParametru)
    {
        if (string.IsNullOrWhiteSpace(wartosc))
            throw new ArgumentException("Wartość jest wymagana.", nazwaParametru);
    }
}
