using Ardalis.Result;
using Mediator;
using ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Responses;

namespace ProductModule.Application.Features.UnitOfMeasurementFeatures.Queries.GetUnitById;

public sealed record GetUnitByIdQuery(Guid Id) :
    IRequest<Result<UnitOfMeasurementDetailsResponseDTO>>;
