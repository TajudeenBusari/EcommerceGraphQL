// <copyright file="TestEntity"
//Author="tjtechy">
//EcommerceMicroservicesDotNet
//Copyright (C) TJTECHY
//</copyright>


using Common_Utils.Shared.Domain;

namespace Test.Common_Utils;

public class TestEntity: IEntity
{
    public Guid Id { get; set; }
}