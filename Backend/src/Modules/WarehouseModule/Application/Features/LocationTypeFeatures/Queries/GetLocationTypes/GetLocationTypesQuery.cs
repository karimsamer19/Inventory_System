using System;
using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.LocationTypeDTOs.Responses;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Queries.GetLocationTypes;

public class GetLocationTypesQuery : IRequest<Result<ICollection<LocationTypeResponse>>>;
