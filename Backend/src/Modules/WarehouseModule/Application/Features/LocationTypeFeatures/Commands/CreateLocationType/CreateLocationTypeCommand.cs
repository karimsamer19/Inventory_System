using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.LocationTypeDTOs.Requests;
using WarehouseModule.Application.DTOs.LocationTypeDTOs.Responses;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.CreateLocationType;

public record CreateLocationTypeCommand(string CreatedBy, CreateLocationTypeRequest DTO) : IRequest<Result<LocationTypeResponse>>;