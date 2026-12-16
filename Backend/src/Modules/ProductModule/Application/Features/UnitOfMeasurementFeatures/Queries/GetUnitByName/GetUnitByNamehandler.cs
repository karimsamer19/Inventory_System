using Ardalis.Result;
using Mediator;
using ProductModule.Application.Common.Mappings;
using ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Responses;
using ProductModule.Application.Interfaces.Persistence.Repositories.UnitOfMeasurementRepositories;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.UnitOfMeasurementFeatures.Queries.GetUnitByName;

public class GetUnitByTitlehandler(IUnitOfMeasurementRepository unitOfMeasurementRepository) :
    IRequestHandler<GetUnitByTitleQuery, Result<UnitOfMeasurementDetailsResponseDTO>>
{
    public async ValueTask<Result<UnitOfMeasurementDetailsResponseDTO>> Handle(
        GetUnitByTitleQuery request, CancellationToken cancellationToken)
    {
        UnitOfMeasurement? unit = await unitOfMeasurementRepository.FindByNameAsync(request.Name, cancellationToken);

        if (unit == null) return Result.NotFound("Unit Not Found");

        UnitOfMeasurementDetailsResponseDTO dto = UnitOfMeasurementMapper.ToUnitOfMeasurmentDetailsResponseDTOs(unit);
        return Result.Success(dto);
    }
}
