using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.LocationDTOs.Requests;
using WarehouseModule.Application.DTOs.LocationDTOs.Responses;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.UpdateLocation;

public record UpdateLocationCommand(Guid Id, UpdateLocationRequest DTO, string UpdatedBy) : IRequest<Result<LocationResponse>>;
