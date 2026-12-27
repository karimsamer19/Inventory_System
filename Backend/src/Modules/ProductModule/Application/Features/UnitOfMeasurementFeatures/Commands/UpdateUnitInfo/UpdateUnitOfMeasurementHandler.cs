using Ardalis.Result;
using Mediator;
using ProductModule.Application.Common.Mappings;
using ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Responses;
using ProductModule.Application.Interfaces.Persistence.Repositories.UnitOfMeasurementRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.UpdateUnitInfo;

public class UpdateUnitOfMeasurementHandler(
    IUnitOfMeasurementRepository unitOfMeasurementRepository,
    ICommitChanges commitChanges) :
    IRequestHandler<UpdateUnitOfMeasurementCommand, Result<UnitOfMeasurementResponse>>
{
    public async ValueTask<Result<UnitOfMeasurementResponse>> Handle(UpdateUnitOfMeasurementCommand request, CancellationToken cancellationToken = default)
    {
        // Find User
        UnitOfMeasurement? unit = await unitOfMeasurementRepository.FindByIdAsync(request.UnitId, cancellationToken);
        if (unit == null)
            return Result.NotFound("Unit of Measurement not found", "Please check The Id ");

        var dto = request.DTO;

        // Update Data Info
        unit.UpdateDetails(dto.Name, dto.Symbol, dto.Description, request.UpdatedById);

        // Save Changes 
        await commitChanges.SaveChangesAsync(cancellationToken);

        UnitOfMeasurementResponse responseDto = UnitOfMeasurementMapper.ToUnitOfMeasurmentResponse(unit);
        return Result.Success(responseDto);
    }
}
