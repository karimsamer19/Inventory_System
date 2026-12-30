using System;
using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.LocationTypeDTOs.Responses;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Queries.GetLocationTypeById;

public record GetLocationTypeByIdQuery(Guid Id) : IRequest<Result<LocationTypeDetailsResponse>>;
