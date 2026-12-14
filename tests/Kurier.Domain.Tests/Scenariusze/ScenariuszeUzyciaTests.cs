using Kurier.Domain.Przesylki;
using Xunit;

namespace Kurier.Domain.Tests;

/// <summary>
/// Testy funkcjonalne scenariuszy przypadków użycia opisanych w docs/przypadki_uzycia.md.
/// Scenariusze działają na poziomie domeny (bez API i interfejsu), od płatności do stanu końcowego.
/// </summary>
public class ScenariuszeUzyciaTests
{
    [Fact]
    public void UC12_ScenariuszGlowny_PrzesylkaOdPlatnosciDoDoreczenia()
    {
        // Arrange
        var przesylka = new Przesylka("ZL-100");

        // Act
        przesylka.PotwierdzPlatnosc("PL0100");           // UC-04: płatność udana
        przesylka.PrzydzielKurieraDoOdbioru("Jan Kowalski");
        przesylka.RejestrujOdbiorOdNadawcy();
        przesylka.PrzyjmijWMagazynie();
        przesylka.PrzypiszDoTrasy();                     // UC-12, krok 1: kurier jedzie do odbiorcy
        przesylka.PotwierdzDoreczenie();                 // UC-12, kroki 3-4: odbiorca potwierdza odbiór

        // Assert
        Assert.Equal("Doręczona", przesylka.Status);
        Assert.True(przesylka.CzyZakonczona);
        Assert.Equal(0, przesylka.LiczbaNieudanychProb);
        Assert.Equal("PL0100", przesylka.NumerPrzesylki);
        Assert.Equal("Jan Kowalski", przesylka.KurierOdbioru);
        Assert.Equal(
            new[]
            {
                "Opłacona", "Przydzielona do odbioru", "Odebrana od nadawcy",
                "W magazynie", "W doręczeniu", "Doręczona"
            },
            przesylka.Historia.Select(z => z.NaStatus));
    }

    [Fact]
    public void UC12_ScenariuszAlternatywny_DwieNieudanePróbyIZwrotDoNadawcy()
    {
        // Arrange
        var przesylka = new Przesylka("ZL-101");
        przesylka.PotwierdzPlatnosc("PL0101");
        przesylka.PrzydzielKurieraDoOdbioru("Anna Nowak");
        przesylka.RejestrujOdbiorOdNadawcy();
        przesylka.PrzyjmijWMagazynie();
        przesylka.PrzypiszDoTrasy();

        // Act
        przesylka.RejestrujNieudanaProbe();              // 1. próba: odbiorca nieobecny
        var statusPo1Probie = przesylka.Status;
        przesylka.PrzypiszDoTrasy();                     // 1. próba: ponowny przydział
        przesylka.RejestrujNieudanaProbe();              // 2. próba: odbiorca nieobecny
        var ponownyPrzydzial = Record.Exception(() => przesylka.PrzypiszDoTrasy());
        przesylka.ZlecZwrot();                           // Dyspozytor zleca zwrot
        przesylka.PrzyjmijZwrot();                       // Magazynier przyjmuje zwrot

        // Assert
        Assert.Equal("Po nieudanej próbie doręczenia", statusPo1Probie);
        Assert.IsType<NiedozwolonaOperacjaException>(ponownyPrzydzial);
        Assert.Equal("Zwrócona do nadawcy", przesylka.Status);
        Assert.True(przesylka.CzyZakonczona);
        Assert.Equal(2, przesylka.LiczbaNieudanychProb);
        Assert.Equal(
            new[]
            {
                "Opłacona", "Przydzielona do odbioru", "Odebrana od nadawcy", "W magazynie",
                "W doręczeniu", "Po nieudanej próbie doręczenia", "W doręczeniu",
                "Po nieudanej próbie doręczenia", "Zwrot zlecony", "Zwrócona do nadawcy"
            },
            przesylka.Historia.Select(z => z.NaStatus));
    }

    [Fact]
    public void UC12_ScenariuszAlternatywny_PierwszaNieudanaProbaPotemDoreczenie()
    {
        // Arrange
        var przesylka = new Przesylka("ZL-102");
        przesylka.PotwierdzPlatnosc("PL0102");
        przesylka.PrzydzielKurieraDoOdbioru("Piotr Wiśniewski");
        przesylka.RejestrujOdbiorOdNadawcy();
        przesylka.PrzyjmijWMagazynie();
        przesylka.PrzypiszDoTrasy();

        // Act
        przesylka.RejestrujNieudanaProbe();
        przesylka.PrzypiszDoTrasy();
        przesylka.PotwierdzDoreczenie();

        // Assert
        Assert.Equal("Doręczona", przesylka.Status);
        Assert.Equal(1, przesylka.LiczbaNieudanychProb);
        Assert.True(przesylka.CzyZakonczona);
    }

    [Fact]
    public void UC04_PlatnoscNieudana_ZlecenieAnulowaneIDalszaRealizacjaZablokowana()
    {
        // Arrange
        var przesylka = new Przesylka("ZL-103");

        // Act
        przesylka.OdrzucPlatnosc(); // bramka płatności zwraca wynik: nieudana
        var probaWznowienia = Record.Exception(() => przesylka.PotwierdzPlatnosc("PL0103"));

        // Assert
        Assert.Equal("Anulowana", przesylka.Status);
        Assert.True(przesylka.CzyZakonczona);
        Assert.IsType<NiedozwolonaOperacjaException>(probaWznowienia);
        Assert.Null(przesylka.NumerPrzesylki);
        Assert.Single(przesylka.Historia);
    }

    [Fact]
    public void UC04_PlatnoscUdana_PrzesylkaMaNumerIOczekujeNaPrzydzialKuriera()
    {
        // Arrange
        var przesylka = new Przesylka("ZL-104");

        // Act
        przesylka.PotwierdzPlatnosc("PL0104");

        // Assert
        Assert.Equal("Opłacona", przesylka.Status);
        Assert.Equal("PL0104", przesylka.NumerPrzesylki);
        Assert.False(przesylka.CzyZakonczona);
    }
}