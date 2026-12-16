using Ardalis.Result;
using Mediator;
using ProductModule.Application.Common.Mappings;
using ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Responses;
using ProductModule.Application.Interfaces.Persistence.Repositories.UnitOfMeasurementRepositories;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.UnitOfMeasurementFeatures.Queries.GetUnitById;

public class GetUnitByIdHandler(IUnitOfMeasurementRepository unitOfMeasurementRepository) : IRequestHandler<
    GetUnitByIdQuery, Result<UnitOfMeasurementDetailsResponseDTO>>
{
    public async ValueTask<Result<UnitOfMeasurementDetailsResponseDTO>> Handle(
        GetUnitByIdQuery query, CancellationToken cancellationToken = default)
    {
        UnitOfMeasurement? unit = await unitOfMeasurementRepository.FindByIdAsync(query.Id, cancellationToken);

        if (unit == null) return Result.NotFound("Unit Not Found");

        UnitOfMeasurementDetailsResponseDTO dto = UnitOfMeasurementMapper.ToUnitOfMeasurmentDetailsResponseDTOs(unit);
        return Result.Success(dto);
    }
}
