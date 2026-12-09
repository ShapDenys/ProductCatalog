namespace ProductCatalog;

public static class ProductValidator
{
    public static string? Validate(string name, string priceText, string quantityText, string? category)
    {
        if (string.IsNullOrWhiteSpace(name)) return "Product name is required.";
        if (!double.TryParse(priceText, out double price) || price <= 0) return "Price must be a positive number.";
        if (!int.TryParse(quantityText, out int quantity) || quantity < 0) return "Quantity must be a non-negative integer.";
        if (string.IsNullOrEmpty(category)) return "Please select a category.";
        return null;
    }
}
