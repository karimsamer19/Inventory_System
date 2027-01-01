using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.LocationDTOs.Responses;

namespace WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocations;

public record GetLocationsQuery() : IRequest<Result<ICollection<LocationResponse>>>;
