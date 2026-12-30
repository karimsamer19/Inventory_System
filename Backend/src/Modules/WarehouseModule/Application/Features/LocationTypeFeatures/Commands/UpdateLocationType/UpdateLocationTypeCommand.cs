using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.LocationTypeDTOs.Requests;
using WarehouseModule.Application.DTOs.LocationTypeDTOs.Responses;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.UpdateLocationType;

public record UpdateLocationTypeCommand(Guid Id, UpdateLocationTypeRequest DTO, string UpdateBy) : IRequest<Result<LocationTypeResponse>>;