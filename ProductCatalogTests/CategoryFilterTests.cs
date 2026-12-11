using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProductCatalog;

namespace ProductCatalogTests;

[TestClass]
public sealed class CategoryFilterTests
{
    [TestMethod]
    public void ByCategory_EmptyCategory_ReturnsAllProducts()
    {
        List<Product> products =
        [
            new Product { Name = "Motherboard", Price = 100, Category = 'P', Quantity = 10 },
            new Product { Name = "Mouse", Price = 25, Category = 'A', Quantity = 20 }
        ];

        List<Product> result = CategoryFilter.ByCategory(products, string.Empty);

        Assert.HasCount(2, result);
    }

    [TestMethod]
    public void ByCategory_IsCaseInsensitive()
    {
        List<Product> products =
        [
            new Product { Name = "Mouse", Price = 25, Category = 'A', Quantity = 20 },
            new Product { Name = "Motherboard", Price = 100, Category = 'P', Quantity = 10 }
        ];

        List<Product> result = CategoryFilter.ByCategory(products, "p");

        Assert.HasCount(1, result);
        Assert.AreEqual("Motherboard", result[0].Name);
    }
}
