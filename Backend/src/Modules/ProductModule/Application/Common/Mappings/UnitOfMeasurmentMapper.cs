using ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Requests;
using ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Responses;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Common.Mappings;

public static class UnitOfMeasurementMapper
{
    public static UnitOfMeasurement ToUnitOfMeasurement(string CreatedById, CreateUnitOfMeasurementRequest dto)
    {
        return new(dto.Name, dto.Symbol, dto.Description, CreatedById);
    }
    public static UnitOfMeasurementResponse ToUnitOfMeasurmentResponse(UnitOfMeasurement unitOfMeasurement)
    {
        return new(
            unitOfMeasurement.Id,
            unitOfMeasurement.Name,
            unitOfMeasurement.Symbol,
            unitOfMeasurement.Description,
            unitOfMeasurement.Status.ToString());
    }
    public static UnitOfMeasurementDetailsResponse ToUnitOfMeasurmentDetailsResponse(UnitOfMeasurement unitOfMeasurement)
    {
        return new(
            unitOfMeasurement.Id,
            unitOfMeasurement.Name,
            unitOfMeasurement.Symbol,
            unitOfMeasurement.Description,
            unitOfMeasurement.Status.ToString(),
            ProductMapper.ToProductsSummaryResponse(unitOfMeasurement.Products),
            unitOfMeasurement.CreatedAt,
            unitOfMeasurement.CreatedById,
            unitOfMeasurement.UpdatedAt,
            unitOfMeasurement.UpdatedById
            );
    }
    public static IReadOnlyCollection<UnitOfMeasurementResponse> ToUnitOfMeasurmentResponseDTOs(
        ICollection<UnitOfMeasurement> unitsOfMeasurement)
    {
        ICollection<UnitOfMeasurementResponse> result = [];
        foreach (UnitOfMeasurement unitOfMeasurement in unitsOfMeasurement)
        {
            UnitOfMeasurementResponse dto = ToUnitOfMeasurmentResponse(unitOfMeasurement);
            result.Add(dto);
        }

        return [.. result];
    }
}
