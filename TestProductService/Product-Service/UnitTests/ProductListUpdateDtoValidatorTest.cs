// <copyright file="ProductListUpdateDtoValidatorTest"
//Author="tjtechy">
//EcommerceMicroservicesDotNet
//Copyright (C) TJTECHY
//</copyright>


using product_service.Models.dto;
using product_service.Service;

namespace TestProductService.Product_Service.UnitTests;

public class ProductListUpdateDtoValidatorTest
{
    private readonly ProductListUpdateDtoValidator _validator;

    public ProductListUpdateDtoValidatorTest()
    {
        var productUpdateValidator = new ProductUpdateValidator();
        _validator = new ProductListUpdateDtoValidator(productUpdateValidator);
    }

    /// <summary>
    /// Tests that a valid list of ProductUpdateDto objects passes validation without errors.
    /// </summary>
    [Fact]
    public void Validate_ValidList_ReturnsNoErrors()
    {
        // Arrange
        //valid list with two valid product updates
        var productUpdates = new List<ProductUpdateDto>
        {
            new ProductUpdateDto (
                "Updated Product",
                "This is an updated product description.",
                49.99m,
                150,
                50,
                "Electronics"
                ),
            new ProductUpdateDto ("Another Product", null, null, null, null, null)
        };

        // Act
        var result = _validator.Validate(productUpdates);

        // Assert
        Assert.True(result.IsValid);
    }

    /// <summary>
    /// Tests that an empty list of ProductUpdateDto objects fails validation with the appropriate error message.
    /// </summary>
    [Fact]
    public void Validate_EmptyList_ReturnsError()
    {
        // Arrange
        var productUpdates = new List<ProductUpdateDto>(); 
        // Act
        var result = _validator.Validate(productUpdates);
        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage == "At least one product update is required.");
    }

}