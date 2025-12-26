// <copyright file = "TestEntity.cs" company = "TJTECHY">
//     Copyright (c) TJTECHY.All rights reserved.
// EcommerceMicroservicesDotNet
// </copyright>

using common_utils.Shared.Domain;

namespace TestCommonUtils.Common_Utils;

public class TestEntity : IEntity
{
    public Guid Id { get; set; }
}