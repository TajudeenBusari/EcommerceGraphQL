// <copyright file="Helper.cs" company="TJTECHY">
// Copyright (c) TJTECHY. All rights reserved.
//EcommerceMicroservicesDotNet
// </copyright>


using product_service.Models.dto;

namespace TestProductService.Product_Service.IntegrationTests;

public static class Helper
{
    
    public static ProductCreateDto GetSampleProductCreateDto()
    {
        //dynamically create product name
        var randomSuffix = Guid.NewGuid().ToString().Substring(0, 8);
        
        return new ProductCreateDto(
            $"Sample Product {randomSuffix}",
            "This is a sample product for testing.",
            19.99m,//price
            100, //initial stock
            101, //quantity
            "others", //category can also be Electronics, Toys, Clothing etc
            DateTime.UtcNow.AddMonths(-1),
             DateTime.UtcNow.AddMonths(11)
            )
        {
        };
    }
    
    
    
}