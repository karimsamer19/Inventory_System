using System.ComponentModel.DataAnnotations;
using ProductModule.Domain.Enums;
using ProductModule.Domain.Errors;
using ProductModule.Domain.Validations;

namespace ProductModule.Domain.Entities;

public class UnitOfMeasurement
{
    [Key]
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Symbol { get; private set; } = null!;
    public string? Description { get; private set; }

    // Navigation Property
    public ICollection<Product> Products { get; private set; } = [];
    // Status
    public UnitOfMeasurementStatus Status { get; private set; }

    // Audit Properties
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public Guid CreatedById { get; private set; }
    public Guid? UpdatedById { get; private set; }

    protected UnitOfMeasurement() { }

    public UnitOfMeasurement(string name, string symbol, string? description, Guid createdById)
    {
        if (string.IsNullOrWhiteSpace(name) || !UnitOfMeasurementValidator.IsNameValid(name))
            throw UnitOfMeasurementErrors.InvalidName();

        if (string.IsNullOrWhiteSpace(name) || !UnitOfMeasurementValidator.IsSymbolValid(symbol))
            throw UnitOfMeasurementErrors.InvalidSymbol();

        if (!string.IsNullOrEmpty(description) && !UnitOfMeasurementValidator.IsDescriptionValid(description))
            throw UnitOfMeasurementErrors.InvalidDescription();

        if (!UnitOfMeasurementValidator.IsCreatedByValid(createdById))
            throw UnitOfMeasurementErrors.InvalidCreatedBy();

        Id = Guid.NewGuid();

        Name = name.Trim();
        Symbol = symbol.Trim();
        Description = description?.Trim();

        CreatedById = createdById;
        CreatedAt = DateTime.UtcNow;

        Status = UnitOfMeasurementStatus.Inactive;
    }
    public void UpdateDetails(string? name, string? symbol, string? description, Guid updatedById)
    {
        EnsureValidUpdater(updatedById);
        if (
            string.IsNullOrWhiteSpace(name) &&
            string.IsNullOrWhiteSpace(symbol) &&
            string.IsNullOrWhiteSpace(description))
        {
            return;
        }

        if (!string.IsNullOrWhiteSpace(name))
        {
            if (!UnitOfMeasurementValidator.IsNameValid(name))
                throw UnitOfMeasurementErrors.InvalidName();
            Name = name.Trim();
        }

        if (!string.IsNullOrWhiteSpace(symbol))
        {
            if (!UnitOfMeasurementValidator.IsSymbolValid(symbol))
                throw UnitOfMeasurementErrors.InvalidSymbol();
            Symbol = symbol.Trim();
        }
        if (!string.IsNullOrWhiteSpace(description))
        {
            if (!UnitOfMeasurementValidator.IsDescriptionValid(description))
                throw UnitOfMeasurementErrors.InvalidDescription();
            Description = description.Trim();
        }
        Touch(updatedById);
    }

    public void Activate(Guid updatedById)
    {
        EnsureValidUpdater(updatedById);
        if (Status == UnitOfMeasurementStatus.Active)
            throw UnitOfMeasurementErrors.InvalidStatusTransition();

        Status = UnitOfMeasurementStatus.Active;
        Touch(updatedById);
    }

    public void Deactivate(Guid updatedById)
    {
        EnsureValidUpdater(updatedById);
        if (Status == UnitOfMeasurementStatus.Inactive)
            throw UnitOfMeasurementErrors.InvalidStatusTransition();

        Status = UnitOfMeasurementStatus.Inactive;
        Touch(updatedById);
    }
    public string ToStatusString()
    {
        return Status switch
        {
            UnitOfMeasurementStatus.Active => "Active",
            UnitOfMeasurementStatus.Inactive => "Inactive",

            _ => throw UnitOfMeasurementErrors.InvalidStatusNotFound(),
        };
    }

    private static void EnsureValidUpdater(Guid updatedById)
    {
        if (updatedById == Guid.Empty) throw UnitOfMeasurementErrors.InvalidUpdatedBy();
    }

    private void Touch(Guid updatedById)
    {
        UpdatedById = updatedById;
        UpdatedAt = DateTime.UtcNow;
    }
}