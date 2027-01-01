using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.LocationDTOs.Responses;

namespace WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationsByTypeId;

public record GetLocationsByTypeIdQuery(Guid LocationTypeId) : IRequest<Result<ICollection<LocationResponse>>>;
