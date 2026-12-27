using Ardalis.Result;
using Mediator;
using ProductModule.Application.Common.Mappings;
using ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Responses;
using ProductModule.Application.Interfaces.Persistence.Repositories.UnitOfMeasurementRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.CreateUnit;

public class CreateUnitOfMeasurementHandler(
    IUnitOfMeasurementCommandRepository unitOfMeasurementCommandRepository, IUnitOfMeasurementRepository unitOfMeasurementRepository,
    ICommitChanges commitChanges) :
    IRequestHandler<CreateUnitOfMeasurementCommand, Result<UnitOfMeasurementResponse>>
{
    public async ValueTask<Result<UnitOfMeasurementResponse>> Handle(
        CreateUnitOfMeasurementCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        // Check Data
        bool existUnitByName = await unitOfMeasurementRepository.ExistsByNameAsync(dto.Name, cancellationToken);
        if (existUnitByName) return Result.Conflict("Unit Name is already exist");

        bool existUnitBySymbol = await unitOfMeasurementRepository.ExistsBySymbolAsync(dto.Symbol, cancellationToken);
        if (existUnitBySymbol) return Result.Conflict("Unit Symbol is already exist");

        //  Create Unit Of Measurement
        UnitOfMeasurement unit = UnitOfMeasurementMapper.ToUnitOfMeasurement(request.CreatedById, dto);
        await unitOfMeasurementCommandRepository.AddAsync(unit, cancellationToken);

        // Save Changes & Return Changes
        await commitChanges.SaveChangesAsync(cancellationToken);
        var responseDto = UnitOfMeasurementMapper.ToUnitOfMeasurmentResponse(unit);
        return Result.Created(responseDto);
    }
}
