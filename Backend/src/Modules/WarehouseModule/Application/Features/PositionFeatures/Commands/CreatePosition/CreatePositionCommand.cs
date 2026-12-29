using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.PositionDTOs.Requests;
using WarehouseModule.Application.DTOs.PositionDTOs.Responses;

namespace WarehouseModule.Application.Features.PositionFeatures.Commands.Create;

public record CreatePositionCommand(string CreatedById, CreatePositionRequest DTO) : 
    IRequest<Result<PositionResponse>>;