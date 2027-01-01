using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.LocationDTOs.Requests;
using WarehouseModule.Application.DTOs.LocationDTOs.Responses;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.CreateLocation;

public record CreateLocationCommand(string CreatedBy, CreateLocationRequest DTO) : IRequest<Result<LocationResponse>>;
