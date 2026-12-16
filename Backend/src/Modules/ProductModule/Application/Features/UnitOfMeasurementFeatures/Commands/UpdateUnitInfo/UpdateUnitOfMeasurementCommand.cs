using Ardalis.Result;
using Mediator;
using ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Requests;
using ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Responses;

namespace ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.UpdateUnitInfo;

public record UpdateUnitOfMeasurementCommand(Guid UpdatedById, Guid UnitId, UpdateUnitOfMeasurementRequestDTO DTO) :
    IRequest<Result<UnitOfMeasurementResponseDTO>>;
