using Mediator;
using ProductModule.Application.Common.Mappings;
using ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Responses;
using ProductModule.Application.Interfaces.Persistence.Repositories.UnitOfMeasurementRepositories;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.UnitOfMeasurementFeatures.Queries.GetAllUnits;

public sealed class GetAllUnitsHandler(IUnitOfMeasurementRepository unitOfMeasurementRepository) :
    IRequestHandler<GetAllUnitsQuery, IReadOnlyCollection<UnitOfMeasurementResponseDTO>>
{
    public async ValueTask<IReadOnlyCollection<UnitOfMeasurementResponseDTO>> Handle
        (GetAllUnitsQuery request, CancellationToken cancellationToken = default)
    {
        ICollection<UnitOfMeasurement> units = await unitOfMeasurementRepository.UnitsOfMeasurement(cancellationToken);
        return UnitOfMeasurementMapper.ToUnitOfMeasurmentResponseDTOs(units);
    }
}
