using Ardalis.Result;
using Mediator;
using ProductModule.Application.Common.Mappings;
using ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Responses;
using ProductModule.Application.Interfaces.Persistence.Repositories.UnitOfMeasurementRepositories;
using ProductModule.Application.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.UpdateUnitInfo;

public class UpdateUnitOfMeasurementHandler(
    IUnitOfMeasurementRepository unitOfMeasurementRepository,
    ICommitChanges commitChanges) :
    IRequestHandler<UpdateUnitOfMeasurementCommand, Result<UnitOfMeasurementResponseDTO>>
{
    public async ValueTask<Result<UnitOfMeasurementResponseDTO>> Handle(UpdateUnitOfMeasurementCommand request, CancellationToken cancellationToken = default)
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

        UnitOfMeasurementResponseDTO responseDto = UnitOfMeasurementMapper.ToUnitOfMeasurmentResponseDTOs(unit);
        return Result.Success(responseDto);
    }
}
