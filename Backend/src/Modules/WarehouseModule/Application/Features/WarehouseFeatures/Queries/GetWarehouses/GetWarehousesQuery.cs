using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.WarehouseDTOs.Responses;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Queries.GetWarehouses;

public record GetWarehousesQuery() : IRequest<Result<ICollection<WarehouseResponse>>>;
