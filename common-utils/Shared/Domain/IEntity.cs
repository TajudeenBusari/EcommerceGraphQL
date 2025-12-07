// <copyright file="IEntity.cs"
//Author="tjtechy">
//EcommerceMicroservicesDotNet
//Copyright (C) TJTECHY
//</copyright>

namespace Common_Utils.Shared.Domain;

public interface IEntity
{
    Guid Id { get; set; }
}