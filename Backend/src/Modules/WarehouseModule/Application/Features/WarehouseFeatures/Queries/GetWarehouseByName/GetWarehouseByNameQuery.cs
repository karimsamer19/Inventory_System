using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.WarehouseDTOs.Responses;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Queries.GetWarehouseByName;

public record GetWarehouseByNameQuery(string Name) : IRequest<Result<WarehouseDetailsResponse>>;
