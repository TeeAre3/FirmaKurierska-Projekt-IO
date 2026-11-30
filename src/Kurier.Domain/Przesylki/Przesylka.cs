namespace Kurier.Domain.Przesylki;

public sealed class Przesylka
{
    public const int MaksymalnaLiczbaProb = 2;

    private readonly List<ZmianaStatusu> _historia = new();
    private StanPrzesylki _stan = new OczekujeNaPlatnosc();

    public Przesylka(string idZlecenia)
    {
        if (string.IsNullOrWhiteSpace(idZlecenia))
            throw new ArgumentException("Identyfikator zlecenia jest wymagany.", nameof(idZlecenia));

        IdZlecenia = idZlecenia;
    }

    public string IdZlecenia { get; }

    public string? NumerPrzesylki { get; private set; }

    public string? KurierOdbioru { get; private set; }

    public int LiczbaNieudanychProb { get; private set; }

    public string Status => _stan.Nazwa;

    public bool CzyZakonczona => _stan.CzyKoncowy;

    public IReadOnlyList<ZmianaStatusu> Historia => _historia;


    public void PotwierdzPlatnosc(string numerPrzesylki) => _stan.PotwierdzPlatnosc(this, numerPrzesylki);

    public void OdrzucPlatnosc() => _stan.OdrzucPlatnosc(this);

    public void Anuluj() => _stan.Anuluj(this);

    public void PrzydzielKurieraDoOdbioru(string kurier) => _stan.PrzydzielKurieraDoOdbioru(this, kurier);

    public void RejestrujOdbiorOdNadawcy() => _stan.RejestrujOdbiorOdNadawcy(this);

    public void PrzyjmijWMagazynie() => _stan.PrzyjmijWMagazynie(this);

    public void PrzypiszDoTrasy() => _stan.PrzypiszDoTrasy(this);

    public void PotwierdzDoreczenie() => _stan.PotwierdzDoreczenie(this);

    public void RejestrujNieudanaProbe() => _stan.RejestrujNieudanaProbe(this);

    public void ZlecZwrot() => _stan.ZlecZwrot(this);

    public void PrzyjmijZwrot() => _stan.PrzyjmijZwrot(this);


    internal void UstawStan(StanPrzesylki nowyStan, string operacja)
    {
        _historia.Add(new ZmianaStatusu(_stan.Nazwa, nowyStan.Nazwa, operacja));
        _stan = nowyStan;
    }

    internal void NadajNumer(string numerPrzesylki) => NumerPrzesylki = numerPrzesylki;

    internal void PrzydzielKuriera(string kurier) => KurierOdbioru = kurier;

    internal void ZwiekszLicznikProb() => LiczbaNieudanychProb++;
}
