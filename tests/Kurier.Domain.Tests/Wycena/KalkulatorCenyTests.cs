using Kurier.Domain.Wycena;
using Xunit;

namespace Kurier.Domain.Tests;

public class KalkulatorCenyTests
{
    private readonly KalkulatorCeny _kalkulator = new();

    [Fact]
    public void ObliczCene_WagaPolKilogramaBezGabarytu_Zwraca12Zl()
    {
        // Arrange
        decimal waga = 0.5m;

        // Act
        decimal cena = _kalkulator.ObliczCene(waga, 20, 20, 20);

        // Assert
        Assert.Equal(12.00m, cena);
    }

    [Fact]
    public void ObliczCene_WagaRowno1KgBezGabarytu_Zwraca12Zl()
    {
        // Arrange
        decimal waga = 1.00m;

        // Act
        decimal cena = _kalkulator.ObliczCene(waga, 20, 20, 20);

        // Assert
        Assert.Equal(12.00m, cena);
    }

    [Theory]
    [InlineData(1.01, 18.00)]
    [InlineData(5.00, 18.00)]
    [InlineData(5.01, 25.00)]
    [InlineData(10.00, 25.00)]
    [InlineData(10.01, 35.00)]
    [InlineData(20.00, 35.00)]
    [InlineData(20.01, 50.00)]
    [InlineData(30.00, 50.00)]
    public void ObliczCene_ProgiWagoweBezGabarytu_ZwracaPoprawnaCeneBazowa(decimal waga, decimal oczekiwanaCena)
    {
        // Arrange
        decimal bok = 20m;

        // Act
        decimal cena = _kalkulator.ObliczCene(waga, bok, bok, bok);

        // Assert
        Assert.Equal(oczekiwanaCena, cena);
    }

    [Fact]
    public void ObliczCene_NajdluzszyBokRowny60Cm_NieDoliczaDoplatyGabarytowej()
    {
        // Arrange
        decimal waga = 2m;

        // Act
        decimal cena = _kalkulator.ObliczCene(waga, 60, 20, 20);

        // Assert
        Assert.Equal(18.00m, cena);
    }

    [Theory]
    [InlineData(2, 61, 20, 20, 33.00)]
    [InlineData(2, 20, 120, 20, 33.00)]
    [InlineData(10, 20, 20, 80, 40.00)]
    public void ObliczCene_NajdluzszyBokPowyzej60CmDo120Cm_Dolicza15ZlDoplaty(
        decimal waga, decimal dlugosc, decimal szerokosc, decimal wysokosc, decimal oczekiwanaCena)
    {
        // Arrange
        // (parametry z InlineData)

        // Act
        decimal cena = _kalkulator.ObliczCene(waga, dlugosc, szerokosc, wysokosc);

        // Assert
        Assert.Equal(oczekiwanaCena, cena);
    }
}