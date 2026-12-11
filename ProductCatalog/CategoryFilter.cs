namespace ProductCatalog;

public static class CategoryFilter
{
    /// <summary>
    /// Filters products by category.
    /// </summary>
    /// <remarks>Category matching is case-insensitive.</remarks>
    /// <param name="products">The products to filter.</param>
    /// <param name="category">The category name to match, or null, empty, whitespace, or "All" to include all products.</param>
    /// <returns>A list containing the matching products.</returns>
    public static List<Product> ByCategory(IEnumerable<Product> products, string? category)
    {
        if (string.IsNullOrWhiteSpace(category) || category == "All")
            return products.ToList();

        return products
            .Where(product => string.Equals(product.Category.ToString(), category, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
