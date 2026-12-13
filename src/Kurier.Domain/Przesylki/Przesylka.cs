namespace Kurier.Domain.Przesylki;

/// <summary>
/// Przesyłka kurierska i jej cykl życia, zrealizowany wzorcem Stan (rola: Kontekst).
/// Klasa przechowuje dane przesyłki oraz bieżący stan i deleguje do niego wszystkie operacje.
/// To stan decyduje, czy operacja jest dozwolona i jaki status następuje po niej.
/// </summary>
public sealed class Przesylka
{
    /// <summary>Liczba nieudanych prób doręczenia, po której paczka musi zostać zwrócona do nadawcy.</summary>
    public const int MaksymalnaLiczbaProb = 2;

    private readonly List<ZmianaStatusu> _historia = new();
    private StanPrzesylki _stan = new OczekujeNaPlatnosc();

    /// <summary>Tworzy nową przesyłkę w statusie "Oczekuje na płatność".</summary>
    /// <param name="idZlecenia">Identyfikator zlecenia, z którego powstała przesyłka.</param>
    /// <exception cref="ArgumentException">Identyfikator jest pusty lub składa się wyłącznie z białych znaków.</exception>
    public Przesylka(string idZlecenia)
    {
        if (string.IsNullOrWhiteSpace(idZlecenia))
            throw new ArgumentException("Identyfikator zlecenia jest wymagany.", nameof(idZlecenia));

        IdZlecenia = idZlecenia;
    }

    /// <summary>Identyfikator zlecenia, z którego powstała przesyłka.</summary>
    public string IdZlecenia { get; }

    /// <summary>Numer przesyłki nadany po potwierdzeniu płatności. Przed płatnością ma wartość null.</summary>
    public string? NumerPrzesylki { get; private set; }

    /// <summary>Kurier przydzielony do odbioru paczki od nadawcy. Przed przydziałem ma wartość null.</summary>
    public string? KurierOdbioru { get; private set; }

    /// <summary>Liczba dotychczas zarejestrowanych nieudanych prób doręczenia.</summary>
    public int LiczbaNieudanychProb { get; private set; }

    /// <summary>Czytelna nazwa aktualnego statusu przesyłki.</summary>
    public string Status => _stan.Nazwa;

    /// <summary>Informuje, czy przesyłka jest w stanie końcowym i nie dopuszcza już żadnej operacji.</summary>
    public bool CzyZakonczona => _stan.CzyKoncowy;

    /// <summary>Historia zmian statusu w kolejności ich wystąpienia.</summary>
    public IReadOnlyList<ZmianaStatusu> Historia => _historia;

    /// <summary>Potwierdza udaną płatność: nadaje numer przesyłki i przenosi ją do statusu "Opłacona".</summary>
    /// <param name="numerPrzesylki">Numer nadawany przesyłce (nie może być pusty).</param>
    /// <exception cref="ArgumentException">Numer przesyłki jest pusty.</exception>
    /// <exception cref="NiedozwolonaOperacjaException">Operacja jest niedozwolona w bieżącym statusie.</exception>
    public void PotwierdzPlatnosc(string numerPrzesylki) => _stan.PotwierdzPlatnosc(this, numerPrzesylki);

    /// <summary>Rejestruje nieudaną płatność: zlecenie zostaje anulowane.</summary>
    /// <exception cref="NiedozwolonaOperacjaException">Operacja jest niedozwolona w bieżącym statusie.</exception>
    public void OdrzucPlatnosc() => _stan.OdrzucPlatnosc(this);

    /// <summary>Anuluje zlecenie przed odbiorem paczki od nadawcy.</summary>
    /// <exception cref="NiedozwolonaOperacjaException">Paczka została już odebrana lub przesyłka jest w stanie końcowym.</exception>
    public void Anuluj() => _stan.Anuluj(this);

    /// <summary>Przydziela kuriera do odbioru paczki od nadawcy.</summary>
    /// <param name="kurier">Nazwa lub identyfikator kuriera (nie może być pusty).</param>
    /// <exception cref="ArgumentException">Kurier nie został podany.</exception>
    /// <exception cref="NiedozwolonaOperacjaException">Operacja jest niedozwolona w bieżącym statusie.</exception>
    public void PrzydzielKurieraDoOdbioru(string kurier) => _stan.PrzydzielKurieraDoOdbioru(this, kurier);

    /// <summary>Rejestruje odebranie paczki od nadawcy przez kuriera.</summary>
    /// <exception cref="NiedozwolonaOperacjaException">Operacja jest niedozwolona w bieżącym statusie.</exception>
    public void RejestrujOdbiorOdNadawcy() => _stan.RejestrujOdbiorOdNadawcy(this);

    /// <summary>Rejestruje przyjęcie i posortowanie paczki w magazynie.</summary>
    /// <exception cref="NiedozwolonaOperacjaException">Operacja jest niedozwolona w bieżącym statusie.</exception>
    public void PrzyjmijWMagazynie() => _stan.PrzyjmijWMagazynie(this);

    /// <summary>
    /// Przypisuje paczkę do trasy doręczenia. Po nieudanej próbie jest to ponowny przydział,
    /// dozwolony tylko wtedy, gdy nie wykorzystano jeszcze limitu prób
    /// (<see cref="MaksymalnaLiczbaProb"/>).
    /// </summary>
    /// <exception cref="NiedozwolonaOperacjaException">Operacja jest niedozwolona w bieżącym statusie lub wykorzystano limit prób.</exception>
    public void PrzypiszDoTrasy() => _stan.PrzypiszDoTrasy(this);

    /// <summary>Potwierdza doręczenie paczki odbiorcy. Przesyłka przechodzi do stanu końcowego "Doręczona".</summary>
    /// <exception cref="NiedozwolonaOperacjaException">Przesyłka nie jest w doręczeniu.</exception>
    public void PotwierdzDoreczenie() => _stan.PotwierdzDoreczenie(this);

    /// <summary>Rejestruje nieudaną próbę doręczenia (np. odbiorca nieobecny) i zwiększa licznik prób.</summary>
    /// <exception cref="NiedozwolonaOperacjaException">Przesyłka nie jest w doręczeniu.</exception>
    public void RejestrujNieudanaProbe() => _stan.RejestrujNieudanaProbe(this);

    /// <summary>Zleca zwrot paczki do nadawcy. Możliwy dopiero po wykorzystaniu limitu nieudanych prób.</summary>
    /// <exception cref="NiedozwolonaOperacjaException">Przesyłka nie jest po nieudanej próbie lub limit prób nie został wykorzystany.</exception>
    public void ZlecZwrot() => _stan.ZlecZwrot(this);

    /// <summary>Rejestruje przyjęcie zwrotu w magazynie i odesłanie paczki do nadawcy. Stan końcowy.</summary>
    /// <exception cref="NiedozwolonaOperacjaException">Zwrot nie został wcześniej zlecony.</exception>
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
