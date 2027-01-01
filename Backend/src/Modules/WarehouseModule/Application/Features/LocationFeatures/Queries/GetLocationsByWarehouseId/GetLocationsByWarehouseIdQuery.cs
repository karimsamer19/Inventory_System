using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.LocationDTOs.Responses;

namespace WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationsByWarehouseId;

public record GetLocationsByWarehouseIdQuery(Guid WarehouseId) : IRequest<Result<ICollection<LocationResponse>>>;
