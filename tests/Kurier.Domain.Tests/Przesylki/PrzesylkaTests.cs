using Kurier.Domain.Przesylki;
using Xunit;

namespace Kurier.Domain.Tests;

public class PrzesylkaTests
{
    private const string IdZlecenia = "ZL-001";

    private static readonly string[] WszystkieOperacje =
    {
        "PotwierdzPlatnosc", "OdrzucPlatnosc", "Anuluj", "PrzydzielKurieraDoOdbioru",
        "RejestrujOdbiorOdNadawcy", "PrzyjmijWMagazynie", "PrzypiszDoTrasy",
        "PotwierdzDoreczenie", "RejestrujNieudanaProbe", "ZlecZwrot", "PrzyjmijZwrot"
    };

    // ---------- Metody pomocnicze (przygotowanie przesyłki w zadanym statusie) ----------

    private static Przesylka PrzesylkaOplacona()
    {
        var przesylka = new Przesylka(IdZlecenia);
        przesylka.PotwierdzPlatnosc("PL0001");
        return przesylka;
    }

    private static Przesylka PrzesylkaWDoreczeniu()
    {
        var przesylka = PrzesylkaOplacona();
        przesylka.PrzydzielKurieraDoOdbioru("Jan Kowalski");
        przesylka.RejestrujOdbiorOdNadawcy();
        przesylka.PrzyjmijWMagazynie();
        przesylka.PrzypiszDoTrasy();
        return przesylka;
    }

    /// <summary>Przesyłka po zadanej liczbie nieudanych prób (z ponownym przydziałem między próbami).</summary>
    private static Przesylka PrzesylkaPoNieudanejProbie(int liczbaProb)
    {
        var przesylka = PrzesylkaWDoreczeniu();
        przesylka.RejestrujNieudanaProbe();
        for (var i = 1; i < liczbaProb; i++)
        {
            przesylka.PrzypiszDoTrasy();
            przesylka.RejestrujNieudanaProbe();
        }
        return przesylka;
    }

    /// <summary>Przesyłka w statusie poprzedzającym odbiór paczki: krok 0, 1 lub 2.</summary>
    private static Przesylka PrzesylkaPrzedOdbiorem(int krok)
    {
        var przesylka = new Przesylka(IdZlecenia);
        if (krok >= 1) przesylka.PotwierdzPlatnosc("PL0001");
        if (krok >= 2) przesylka.PrzydzielKurieraDoOdbioru("Jan Kowalski");
        return przesylka;
    }

    private static Przesylka PrzesylkaWStanieKoncowym(string stan)
    {
        Przesylka przesylka;
        switch (stan)
        {
            case "Doreczona":
                przesylka = PrzesylkaWDoreczeniu();
                przesylka.PotwierdzDoreczenie();
                return przesylka;
            case "ZwroconaDoNadawcy":
                przesylka = PrzesylkaPoNieudanejProbie(2);
                przesylka.ZlecZwrot();
                przesylka.PrzyjmijZwrot();
                return przesylka;
            case "Anulowana":
                przesylka = new Przesylka(IdZlecenia);
                przesylka.OdrzucPlatnosc();
                return przesylka;
            default:
                throw new ArgumentException($"Nieznany stan końcowy: {stan}", nameof(stan));
        }
    }

    private static void Wykonaj(Przesylka przesylka, string operacja)
    {
        switch (operacja)
        {
            case "PotwierdzPlatnosc": przesylka.PotwierdzPlatnosc("PL9999"); break;
            case "OdrzucPlatnosc": przesylka.OdrzucPlatnosc(); break;
            case "Anuluj": przesylka.Anuluj(); break;
            case "PrzydzielKurieraDoOdbioru": przesylka.PrzydzielKurieraDoOdbioru("Anna Nowak"); break;
            case "RejestrujOdbiorOdNadawcy": przesylka.RejestrujOdbiorOdNadawcy(); break;
            case "PrzyjmijWMagazynie": przesylka.PrzyjmijWMagazynie(); break;
            case "PrzypiszDoTrasy": przesylka.PrzypiszDoTrasy(); break;
            case "PotwierdzDoreczenie": przesylka.PotwierdzDoreczenie(); break;
            case "RejestrujNieudanaProbe": przesylka.RejestrujNieudanaProbe(); break;
            case "ZlecZwrot": przesylka.ZlecZwrot(); break;
            case "PrzyjmijZwrot": przesylka.PrzyjmijZwrot(); break;
            default: throw new ArgumentException($"Nieznana operacja: {operacja}", nameof(operacja));
        }
    }

    public static IEnumerable<object[]> OperacjeNaStanachKoncowych()
    {
        string[] stany = { "Doreczona", "ZwroconaDoNadawcy", "Anulowana" };
        foreach (var stan in stany)
            foreach (var operacja in WszystkieOperacje)
                yield return new object[] { stan, operacja };
    }

    // ---------- Ścieżka pozytywna ----------

    [Fact]
    public void PotwierdzPlatnosc_PoprawnyNumer_NadajeNumerIUstawiaStatusOplacona()
    {
        // Arrange
        var przesylka = new Przesylka(IdZlecenia);

        // Act
        przesylka.PotwierdzPlatnosc("PL0001");

        // Assert
        Assert.Equal("Opłacona", przesylka.Status);
        Assert.Equal("PL0001", przesylka.NumerPrzesylki);
    }

    [Fact]
    public void PotwierdzDoreczenie_PelnaSciezkaBezProblemow_KonczyStatusemDoreczona()
    {
        // Arrange
        var przesylka = new Przesylka(IdZlecenia);

        // Act
        przesylka.PotwierdzPlatnosc("PL0001");
        przesylka.PrzydzielKurieraDoOdbioru("Jan Kowalski");
        przesylka.RejestrujOdbiorOdNadawcy();
        przesylka.PrzyjmijWMagazynie();
        przesylka.PrzypiszDoTrasy();
        przesylka.PotwierdzDoreczenie();

        // Assert
        Assert.Equal("Doręczona", przesylka.Status);
        Assert.True(przesylka.CzyZakonczona);
    }

    [Fact]
    public void PrzydzielKurieraDoOdbioru_PoprawnyKurier_ZapisujeKuriera()
    {
        // Arrange
        var przesylka = PrzesylkaOplacona();

        // Act
        przesylka.PrzydzielKurieraDoOdbioru("Anna Nowak");

        // Assert
        Assert.Equal("Anna Nowak", przesylka.KurierOdbioru);
        Assert.Equal("Przydzielona do odbioru", przesylka.Status);
    }

    [Fact]
    public void RejestrujNieudanaProbe_PrzesylkaWDoreczeniu_ZwiekszaLicznikProb()
    {
        // Arrange
        var przesylka = PrzesylkaWDoreczeniu();

        // Act
        przesylka.RejestrujNieudanaProbe();

        // Assert
        Assert.Equal(1, przesylka.LiczbaNieudanychProb);
        Assert.Equal("Po nieudanej próbie doręczenia", przesylka.Status);
    }

    [Fact]
    public void Historia_KilkaOperacji_ZawieraWpisyWPoprawnejKolejnosci()
    {
        // Arrange
        var przesylka = new Przesylka(IdZlecenia);

        // Act
        przesylka.PotwierdzPlatnosc("PL0001");
        przesylka.PrzydzielKurieraDoOdbioru("Jan Kowalski");
        przesylka.RejestrujOdbiorOdNadawcy();

        // Assert
        Assert.Collection(przesylka.Historia,
            z => Assert.Equal(new ZmianaStatusu("Oczekuje na płatność", "Opłacona", "PotwierdzPlatnosc"), z),
            z => Assert.Equal(new ZmianaStatusu("Opłacona", "Przydzielona do odbioru", "PrzydzielKurieraDoOdbioru"), z),
            z => Assert.Equal(new ZmianaStatusu("Przydzielona do odbioru", "Odebrana od nadawcy", "RejestrujOdbiorOdNadawcy"), z));
    }

    // ---------- Przypadki brzegowe ----------

    [Fact]
    public void PrzypiszDoTrasy_PoPierwszejNieudanejProbie_PrzenosiDoDoreczenia()
    {
        // Arrange
        var przesylka = PrzesylkaPoNieudanejProbie(1);

        // Act
        przesylka.PrzypiszDoTrasy();

        // Assert
        Assert.Equal("W doręczeniu", przesylka.Status);
        Assert.Equal(1, przesylka.LiczbaNieudanychProb);
    }

    [Fact]
    public void ZlecZwrot_PoPierwszejNieudanejProbie_RzucaNiedozwolonaOperacja()
    {
        // Arrange
        var przesylka = PrzesylkaPoNieudanejProbie(1);

        // Act
        var wyjatek = Assert.Throws<NiedozwolonaOperacjaException>(() => przesylka.ZlecZwrot());

        // Assert
        Assert.Equal("ZlecZwrot", wyjatek.Operacja);
        Assert.Equal("Po nieudanej próbie doręczenia", przesylka.Status);
    }

    [Fact]
    public void PrzypiszDoTrasy_PoDrugiejNieudanejProbie_RzucaNiedozwolonaOperacja()
    {
        // Arrange
        var przesylka = PrzesylkaPoNieudanejProbie(2);

        // Act
        var wyjatek = Assert.Throws<NiedozwolonaOperacjaException>(() => przesylka.PrzypiszDoTrasy());

        // Assert
        Assert.Equal("PrzypiszDoTrasy", wyjatek.Operacja);
        Assert.Equal("Po nieudanej próbie doręczenia", przesylka.Status);
        Assert.Equal(Przesylka.MaksymalnaLiczbaProb, przesylka.LiczbaNieudanychProb);
    }

    [Fact]
    public void ZlecZwrot_PoDrugiejNieudanejProbie_UstawiaStatusZwrotZlecony()
    {
        // Arrange
        var przesylka = PrzesylkaPoNieudanejProbie(2);

        // Act
        przesylka.ZlecZwrot();

        // Assert
        Assert.Equal("Zwrot zlecony", przesylka.Status);
    }

    [Theory]
    [InlineData(0, "Oczekuje na płatność")]
    [InlineData(1, "Opłacona")]
    [InlineData(2, "Przydzielona do odbioru")]
    public void Anuluj_StatusPrzedOdbiorem_PrzechodziDoAnulowana(int krok, string statusPrzed)
    {
        // Arrange
        var przesylka = PrzesylkaPrzedOdbiorem(krok);
        Assert.Equal(statusPrzed, przesylka.Status);

        // Act
        przesylka.Anuluj();

        // Assert
        Assert.Equal("Anulowana", przesylka.Status);
        Assert.True(przesylka.CzyZakonczona);
    }

    [Theory]
    [InlineData("Doreczona", true)]
    [InlineData("ZwroconaDoNadawcy", true)]
    [InlineData("Anulowana", true)]
    public void CzyZakonczona_StanKoncowy_ZwracaTrue(string stan, bool oczekiwane)
    {
        // Arrange
        var przesylka = PrzesylkaWStanieKoncowym(stan);

        // Act
        var wynik = przesylka.CzyZakonczona;

        // Assert
        Assert.Equal(oczekiwane, wynik);
    }

    [Fact]
    public void CzyZakonczona_StanNiekoncowy_ZwracaFalse()
    {
        // Arrange
        var przesylka = PrzesylkaWDoreczeniu();

        // Act
        var wynik = przesylka.CzyZakonczona;

        // Assert
        Assert.False(wynik);
    }

    // ---------- Sytuacje błędne ----------

    [Fact]
    public void Anuluj_PoOdbiorzeOdNadawcy_RzucaNiedozwolonaOperacja()
    {
        // Arrange
        var przesylka = PrzesylkaPrzedOdbiorem(2);
        przesylka.RejestrujOdbiorOdNadawcy();

        // Act
        var wyjatek = Assert.Throws<NiedozwolonaOperacjaException>(() => przesylka.Anuluj());

        // Assert
        Assert.Equal("Anuluj", wyjatek.Operacja);
        Assert.Equal("Odebrana od nadawcy", przesylka.Status);
        Assert.False(przesylka.CzyZakonczona);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Konstruktor_PustyIdentyfikatorZlecenia_RzucaArgumentException(string id)
    {
        // Arrange
        // (brak przygotowania: błąd dotyczy samego tworzenia obiektu)

        // Act
        var wyjatek = Record.Exception(() => new Przesylka(id));

        // Assert
        Assert.IsType<ArgumentException>(wyjatek);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void PotwierdzPlatnosc_PustyNumerPrzesylki_RzucaArgumentExceptionIZostawiaStatus(string numer)
    {
        // Arrange
        var przesylka = new Przesylka(IdZlecenia);

        // Act
        var wyjatek = Record.Exception(() => przesylka.PotwierdzPlatnosc(numer));

        // Assert
        Assert.IsType<ArgumentException>(wyjatek);
        Assert.Equal("Oczekuje na płatność", przesylka.Status);
        Assert.Null(przesylka.NumerPrzesylki);
        Assert.Empty(przesylka.Historia);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void PrzydzielKurieraDoOdbioru_PustyKurier_RzucaArgumentExceptionIZostawiaStatus(string kurier)
    {
        // Arrange
        var przesylka = PrzesylkaOplacona();

        // Act
        var wyjatek = Record.Exception(() => przesylka.PrzydzielKurieraDoOdbioru(kurier));

        // Assert
        Assert.IsType<ArgumentException>(wyjatek);
        Assert.Equal("Opłacona", przesylka.Status);
        Assert.Null(przesylka.KurierOdbioru);
    }

    [Theory]
    [MemberData(nameof(OperacjeNaStanachKoncowych))]
    public void Operacja_PrzesylkaWStanieKoncowym_RzucaNiedozwolonaOperacjaIZostawiaHistorie(string stan, string operacja)
    {
        // Arrange
        var przesylka = PrzesylkaWStanieKoncowym(stan);
        var statusPrzed = przesylka.Status;
        var liczbaWpisowPrzed = przesylka.Historia.Count;

        // Act
        var wyjatek = Assert.Throws<NiedozwolonaOperacjaException>(() => Wykonaj(przesylka, operacja));

        // Assert
        Assert.Equal(operacja, wyjatek.Operacja);
        Assert.Equal(statusPrzed, przesylka.Status);
        Assert.Equal(liczbaWpisowPrzed, przesylka.Historia.Count);
    }

    [Fact]
    public void PotwierdzDoreczenie_PrzesylkaOplacona_WyjatekZawieraNazweOperacjiIStatusu()
    {
        // Arrange
        var przesylka = PrzesylkaOplacona();

        // Act
        var wyjatek = Assert.Throws<NiedozwolonaOperacjaException>(() => przesylka.PotwierdzDoreczenie());

        // Assert
        Assert.Equal("PotwierdzDoreczenie", wyjatek.Operacja);
        Assert.Equal("Opłacona", wyjatek.Status);
        Assert.Contains("PotwierdzDoreczenie", wyjatek.Message);
        Assert.Contains("Opłacona", wyjatek.Message);
    }
}