using Mediator;
using ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Responses;

namespace ProductModule.Application.Features.UnitOfMeasurementFeatures.Queries.GetAllUnits;

public sealed record GetAllUnitsQuery
    : IRequest<IReadOnlyCollection<UnitOfMeasurementResponseDTO>>;