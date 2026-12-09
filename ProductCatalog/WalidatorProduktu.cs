namespace ProductCatalog;

public static class WalidatorProduktu
{
    public static string? Sprawdz(string nazwa, string cenaTekst, string iloscTekst, string? kategoria)
    {
        if (string.IsNullOrWhiteSpace(nazwa)) return "Podaj nazwę produktu.";
        if (!double.TryParse(cenaTekst, out double cena) || cena <= 0) return "Cena musi być liczbą dodatnią.";
        if (!int.TryParse(iloscTekst, out int ilosc) || ilosc < 0) return "Ilość musi być liczbą nieujemną.";
        if (string.IsNullOrEmpty(kategoria)) return "Proszę wybrać kategorię.";
        return null;
    }
}
