using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.LocationDTOs.Responses;

namespace WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationByCode;

public record GetLocationByCodeQuery(string Code) : IRequest<Result<LocationDetailsResponse>>;
