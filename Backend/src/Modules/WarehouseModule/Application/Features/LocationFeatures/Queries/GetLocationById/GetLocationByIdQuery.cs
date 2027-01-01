using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.LocationDTOs.Responses;

namespace WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationById;

public record GetLocationByIdQuery(Guid Id) : IRequest<Result<LocationDetailsResponse>>;
