using ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Requests;
using ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Responses;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Common.Mappings;

public static class UnitOfMeasurementMapper
{
    public static UnitOfMeasurement ToUnitOfMeasurement(Guid CreatedById, CreateUnitOfMeasurementRequestDTO dto)
    {
        return new(dto.Name, dto.Symbol, dto.Description, CreatedById);
    }
    public static UnitOfMeasurementResponseDTO ToUnitOfMeasurmentResponseDTOs(UnitOfMeasurement unitOfMeasurement)
    {
        return new(
            unitOfMeasurement.Id,
            unitOfMeasurement.Name,
            unitOfMeasurement.Symbol,
            unitOfMeasurement.Description,
            unitOfMeasurement.ToStatusString());
    }
    public static UnitOfMeasurementDetailsResponseDTO ToUnitOfMeasurmentDetailsResponseDTOs(UnitOfMeasurement unitOfMeasurement)
    {
        return new(
            unitOfMeasurement.Id,
            unitOfMeasurement.Name,
            unitOfMeasurement.Symbol,
            unitOfMeasurement.Description,
            unitOfMeasurement.ToStatusString(),
            unitOfMeasurement.Products,
            unitOfMeasurement.CreatedAt,
            unitOfMeasurement.CreatedById,
            unitOfMeasurement.UpdatedAt,
            unitOfMeasurement.UpdatedById
            );
    }
    public static IReadOnlyCollection<UnitOfMeasurementResponseDTO> ToUnitOfMeasurmentResponseDTOs(
        ICollection<UnitOfMeasurement> unitsOfMeasurement)
    {
        ICollection<UnitOfMeasurementResponseDTO> result = [];
        foreach (UnitOfMeasurement unitOfMeasurement in unitsOfMeasurement)
        {
            UnitOfMeasurementResponseDTO dto = ToUnitOfMeasurmentResponseDTOs(unitOfMeasurement);
            result.Add(dto);
        }

        return result.ToList();
    }
}
