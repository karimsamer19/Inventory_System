using Ardalis.Result;
using Mediator;
using ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Requests;
using ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Responses;

namespace ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.UpdateUnitInfo;

public record UpdateUnitOfMeasurementCommand(string UpdatedById, Guid UnitId, UpdateUnitOfMeasurementRequest DTO) :
    IRequest<Result<UnitOfMeasurementResponse>>;
