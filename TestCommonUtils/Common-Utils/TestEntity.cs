// <copyright file="TestEntity"
//Author="tjtechy">
//EcommerceMicroservicesDotNet
//Copyright (C) TJTECHY
//</copyright>


using common_utils.Shared.Domain;

namespace TestCommonUtils.Common_Utils;

public class TestEntity: IEntity
{
    public Guid Id { get; set; }
}