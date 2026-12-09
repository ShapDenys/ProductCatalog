using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProductCatalog;

namespace ProductCatalogTests;

[TestClass]
public sealed class ProductValidatorTests
{
    [TestMethod]
    public void Validate_ValidData_ReturnsNull()
    {
        // Arrange
        const string name = "Mouse";
        string price = ValidPrice;
        const string quantity = "2";
        const string category = "A";

        // Act
        string? error = ProductValidator.Validate(name, price, quantity, category);

        // Assert
        Assert.IsNull(error);
    }

    [TestMethod]
    public void Validate_EmptyName_ReturnsError()
    {
        // Arrange
        const string name = "";

        // Act
        string? error = ProductValidator.Validate(name, ValidPrice, "2", "A");

        // Assert
        Assert.AreEqual("Product name is required.", error);
    }

    [TestMethod]
    public void Validate_InvalidPrice_ReturnsError()
    {
        // Arrange
        const string price = "abc";

        // Act
        string? error = ProductValidator.Validate("Mouse", price, "2", "A");

        // Assert
        Assert.AreEqual("Price must be a positive number.", error);
    }

    [TestMethod]
    public void Validate_NegativeQuantity_ReturnsError()
    {
        // Arrange
        const string quantity = "-1";

        // Act
        string? error = ProductValidator.Validate("Mouse", ValidPrice, quantity, "A");

        // Assert
        Assert.AreEqual("Quantity must be a non-negative integer.", error);
    }

    private static string ValidPrice => 39.99.ToString(System.Globalization.CultureInfo.CurrentCulture);
}
