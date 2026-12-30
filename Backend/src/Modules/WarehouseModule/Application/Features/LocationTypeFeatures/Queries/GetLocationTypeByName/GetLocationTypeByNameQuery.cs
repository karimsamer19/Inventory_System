using System;
using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.LocationTypeDTOs.Responses;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Queries.GetLocationTypeByName;

public record GetLocationTypeByNameQuery(string Name) : IRequest<Result<LocationTypeDetailsResponse>>;