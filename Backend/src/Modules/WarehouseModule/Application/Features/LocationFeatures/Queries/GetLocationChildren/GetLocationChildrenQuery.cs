using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.LocationDTOs.Responses;

namespace WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationChildren;

public record GetLocationChildrenQuery(Guid ParentLocationId) : IRequest<Result<ICollection<LocationResponse>>>;
