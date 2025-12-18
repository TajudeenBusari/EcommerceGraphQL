// <copyright file="ProductCreateValidatorTest"
//Author="tjtechy">
//EcommerceMicroservicesDotNet
//Copyright (C) TJTECHY
//</copyright>


using product_service.Models.dto;
using product_service.Service;

namespace TestProductService.Product_Service.UnitTests;
/// <summary>
/// This test class already covers the ProductUpdateValidator as well.
/// </summary>
public class ProductCreateValidatorTest
{
    private readonly ProductCreateValidator _validator;
    public ProductCreateValidatorTest()
    {
        _validator = new ProductCreateValidator();
    }
    
    // Helper method to create valid command
    private ProductCreateDto CreateValidProduct()
    {
        return new ProductCreateDto(
            "Sample Product",
            "This is a sample product description.",
            99.99m,
            100,
            50,
            "Electronics",
            DateTime.UtcNow.AddMonths(-1),
            DateTime.UtcNow.AddYears(1)
            );
    }

    /// <summary>
    /// Tests that a valid product passes validation without errors.
    /// </summary>
    [Fact]
    public void Validate_ValidProduct_ReturnsNoErrors()
    {
        // Arrange
        var product = CreateValidProduct();
        // Act
        var result = _validator.Validate(product);
        // Assert
        Assert.True(result.IsValid);
    }

    /// <summary>
    /// Tests that an invalid product name returns a validation error.
    /// </summary>
    [Fact]
    public void Validate_InvalidProductName_ReturnsError()
    {
        var product = CreateValidProduct();
        product = product with { ProductName = "" };
        var result = _validator.Validate(product);
        Assert.False(result.IsValid);
       
        Assert.Contains(result.Errors, 
            e => e.PropertyName == "ProductName" 
                                            && e.ErrorMessage.Contains("Product name is required."));
    }
    
    /// <summary>
    /// Tests that a too short product name returns a validation error.
    /// </summary>
    [Fact]
    public void Validate_ProductNameTooShort_ReturnsError()
    {
        var product = CreateValidProduct();
        product = product with { ProductName = "AB" };
        var result = _validator.Validate(product);
        Assert.False(result.IsValid);
       
        Assert.Contains(result.Errors, 
            e => e.PropertyName == "ProductName" 
                                            && e.ErrorMessage.Contains("at least 3 characters long."));
    }
    
    /// <summary>
    /// Tests that a too long product name returns a validation error.
    /// </summary>
    [Fact]
    public void Validate_ProductNameTooLong_ReturnsError()
    {
        var product = CreateValidProduct();
        product = product with { ProductName = new string('A', 51) };
        var result = _validator.Validate(product);
        Assert.False(result.IsValid);
       
        Assert.Contains(result.Errors, 
            e => e.PropertyName == "ProductName" 
                                            && e.ErrorMessage.Contains("no more than 50 characters long."));
    }
    
    /// <summary>
    /// Tests that an invalid product description returns a validation error.
    /// </summary>
    [Fact]
    public void Validate_InvalidProductDescription_ReturnsError()
    {
        var product = CreateValidProduct();
        product = product with { ProductDescription = "" };
        var result = _validator.Validate(product);
        Assert.False(result.IsValid);
       
        Assert.Contains(result.Errors, 
            e => e.PropertyName == "ProductDescription" 
                                            && e.ErrorMessage.Contains("Product description is required."));
    }
    
    /// <summary>
    /// Tests that a too long product description returns a validation error.
    /// </summary>
    [Fact]
    public void Validate_ProductDescriptionTooLong_ReturnsError()
    {
        var product = CreateValidProduct();
        product = product with { ProductDescription = new string('A', 501) };
        var result = _validator.Validate(product);
        Assert.False(result.IsValid);
       
        Assert.Contains(result.Errors, 
            e => e.PropertyName == "ProductDescription" 
                                            && e.ErrorMessage.Contains("no more than 500 characters long."));
    }

    [Fact]
    public void Validate_InvalidProductPrice_ReturnsError()
    {
        var product = CreateValidProduct();
        product = product with { ProductPrice = -10m };
        var result = _validator.Validate(product);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            e => e.PropertyName == "ProductPrice"
                 && e.ErrorMessage.Contains("Product price must be greater than zero."));
    }

    /// <summary>
    /// Tests that a too high product price returns a validation error.
    /// </summary>
    [Fact]
    public void Validate_ProductPriceTooHigh_ReturnsError()
    {
        var product = CreateValidProduct();
        product = product with { ProductPrice = 2000000m };
        var result = _validator.Validate(product);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            e => e.PropertyName == "ProductPrice"
                 && e.ErrorMessage.Contains("less than or equal to 1,000,000."));
    }
    
    /// <summary>
    /// Tests that a product price with too many decimal places returns a validation error.
    /// </summary>
    [Fact]
    public void Validate_ProductPriceTooManyDecimals_ReturnsError()
    {
        var product = CreateValidProduct();
        product = product with { ProductPrice = 99.999m };
        var result = _validator.Validate(product);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            e => e.PropertyName == "ProductPrice"
                 && e.ErrorMessage.Contains("up to 2 decimal places."));
    }

    /// <summary>
    /// Tests that an invalid product initial stock returns a validation error.
    /// </summary>
    [Fact]
    public void Validate_InvalidProductInitialStock_ReturnsError()
    {
        var product = CreateValidProduct();
        product = product with { ProductInitialStock = -5 };
        var result = _validator.Validate(product);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            e => e.PropertyName == "ProductInitialStock"
                 && e.ErrorMessage.Contains("cannot be negative."));
    }

    /// <summary>
    /// Tests that a too high product initial stock returns a validation error.
    /// </summary>
    [Fact]
    public void Validate_ProductInitialStockTooHigh_ReturnsError()
    {
        var product = CreateValidProduct();
        product = product with { ProductInitialStock = 200000 };
        var result = _validator.Validate(product);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            e => e.PropertyName == "ProductInitialStock"
                 && e.ErrorMessage.Contains("less than or equal to 100,000."));
    }

    /// <summary>
    /// Tests that an invalid product category returns a validation error.
    /// </summary>
    [Fact]
    public void Validate_InvalidProductCategory_ReturnsError()
    {
        var product = CreateValidProduct();
        product = product with { ProductCategory = "InvalidCategory" };
        var result = _validator.Validate(product);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            e => e.PropertyName == "ProductCategory"
                 && e.ErrorMessage.Contains("is not valid."));
    }
    
    /// <summary>
    /// Tests that an empty product category returns a validation error.
    /// </summary>
    [Fact]
    public void Validate_ProductCategoryEmpty_ReturnsError()
    {
        var product = CreateValidProduct();
        product = product with { ProductCategory = "" };
        var result = _validator.Validate(product);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            e => e.PropertyName == "ProductCategory"
                 && e.ErrorMessage.Contains("Product category is required."));
    }

    /// <summary>
    /// Tests that a manufactured date in the future returns a validation error.
    /// </summary>
    [Fact]
    public void Validate_ManufacturedDateInFuture_ReturnsError()
    {
        var product = CreateValidProduct();
        product = product with { ManufacturedDate = DateTime.UtcNow.AddDays(1) };
        var result = _validator.Validate(product);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            e => e.PropertyName == "ManufacturedDate"
                 && e.ErrorMessage.Contains("cannot be in the future."));
    }
    
    /// <summary>
    /// Tests that a manufactured date before 2010 returns a validation error.
    /// </summary>
    [Fact]
    public void Validate_ManufacturedDateLessThan2010_ReturnsError()
    {
        var product = CreateValidProduct();
        product = product with { ManufacturedDate = new DateTime(2009, 12, 31) };
        var result = _validator.Validate(product);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            e => e.PropertyName == "ManufacturedDate"
                 && e.ErrorMessage.Contains("cannot be older than 2010."));
    }
    
    /// <summary>
    /// Tests that an expiry date in the past returns a validation error.
    /// </summary>
    [Fact]
    public void Validate_ExpiryDateInThePast_ReturnsError()
    {
        var product = CreateValidProduct();
        product = product with { ExpiryDate = DateTime.UtcNow.AddDays(-1) };
        var result = _validator.Validate(product);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            e => e.PropertyName == "ExpiryDate"
                 && e.ErrorMessage.Contains("cannot be in the past."));
    }
    
    /// <summary>
    /// Tests that an expiry date earlier than the manufactured date returns a validation error.
    /// </summary>
    [Fact]
    public void Validate_ExpiryDateLessThanManufacturedDate_ReturnsError()
    {
        var product = CreateValidProduct();
        product = product with 
        { 
            ManufacturedDate = DateTime.UtcNow.AddMonths(-1),
            ExpiryDate = DateTime.UtcNow.AddMonths(-2)
        };
        var result = _validator.Validate(product);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            e => e.PropertyName == "ExpiryDate"
                 && e.ErrorMessage.Contains("must be after the manufactured date."));
    }
    
    /// <summary>
    /// Tests that an expiry date more than 5 years from the present returns a validation error.
    /// </summary>
    [Fact]
    public void Validate_ExpiryDateMoreThan5YearsFromPresent_ReturnsError()
    {
        var product = CreateValidProduct();
        product = product with { ExpiryDate = DateTime.UtcNow.AddYears(6) };
        var result = _validator.Validate(product);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            e => e.PropertyName == "ExpiryDate"
                 && e.ErrorMessage.Contains("must be within 5 years from today."));
    }
}