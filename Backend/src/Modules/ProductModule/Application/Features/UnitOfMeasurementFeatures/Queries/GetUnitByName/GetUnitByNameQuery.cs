using Ardalis.Result;
using Mediator;
using ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Responses;

namespace ProductModule.Application.Features.UnitOfMeasurementFeatures.Queries.GetUnitByName;

public record GetUnitByTitleQuery(string Name) : IRequest<Result<UnitOfMeasurementDetailsResponseDTO>>;