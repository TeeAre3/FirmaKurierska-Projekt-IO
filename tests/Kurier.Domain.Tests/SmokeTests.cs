using Kurier.Domain.Przesylki;
using Xunit;

namespace Kurier.Domain.Tests;

/// <summary>
/// Test startowy potwierdzający, że projekt testowy widzi bibliotekę domenową
/// i że polecenie <c>dotnet test</c> działa.
/// </summary>
public class SmokeTests
{
    [Fact]
    public void NowaPrzesylka_PoUtworzeniu_MaStatusOczekujeNaPlatnosc()
    {
        //Arrange
        var przesylka = new Przesylka("ZL-001");

        //Act
        var status = przesylka.Status;
        
        //Assert
        Assert.Equal("Oczekuje na płatność", status);
    }
}
