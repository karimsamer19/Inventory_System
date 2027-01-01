using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.WarehouseDTOs.Responses;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Queries.GetWarehouseById;

public record GetWarehouseByIdQuery(Guid Id) : IRequest<Result<WarehouseDetailsResponse>>;
