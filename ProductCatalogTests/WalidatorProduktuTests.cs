using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProductCatalog;

namespace ProductCatalogTests;

[TestClass]
public sealed class WalidatorProduktuTests
{
    [TestMethod]
    public void Sprawdz_PoprawneDane_ZwracaNull()
    {
        // Arrange
        const string nazwa = "Mysz";
        string cena = PoprawnaCena;
        const string ilosc = "2";
        const string kategoria = "A";

        // Act
        string? blad = WalidatorProduktu.Sprawdz(nazwa, cena, ilosc, kategoria);

        // Assert
        Assert.IsNull(blad);
    }

    [TestMethod]
    public void Sprawdz_PustaNazwa_ZwracaBlad()
    {
        // Arrange
        const string nazwa = "";

        // Act
        string? blad = WalidatorProduktu.Sprawdz(nazwa, PoprawnaCena, "2", "A");

        // Assert
        Assert.AreEqual("Podaj nazwę produktu.", blad);
    }

    [TestMethod]
    public void Sprawdz_NiepoprawnaCena_ZwracaBlad()
    {
        // Arrange
        const string cena = "abc";

        // Act
        string? blad = WalidatorProduktu.Sprawdz("Mysz", cena, "2", "A");

        // Assert
        Assert.AreEqual("Cena musi być liczbą dodatnią.", blad);
    }

    [TestMethod]
    public void Sprawdz_UjemnaIlosc_ZwracaBlad()
    {
        // Arrange
        const string ilosc = "-1";

        // Act
        string? blad = WalidatorProduktu.Sprawdz("Mysz", PoprawnaCena, ilosc, "A");

        // Assert
        Assert.AreEqual("Ilość musi być liczbą nieujemną.", blad);
    }

    private static string PoprawnaCena => 39.99.ToString(System.Globalization.CultureInfo.CurrentCulture);
}
