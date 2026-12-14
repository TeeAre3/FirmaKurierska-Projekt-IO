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
}