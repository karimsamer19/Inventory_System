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
    public string CreatedById { get; private set; } = null!;
    public string? UpdatedById { get; private set; }

    protected UnitOfMeasurement() { }

    public UnitOfMeasurement(string name, string symbol, string? description, string createdById)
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

    // Info Methods
    public void UpdateDetails(string? name, string? symbol, string? description, string updatedById)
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
    
    // Status Methods
    public void Activate(string updatedById)
    {
        EnsureValidUpdater(updatedById);
        if (Status == UnitOfMeasurementStatus.Active)
            throw UnitOfMeasurementErrors.InvalidStatusTransition();

        Status = UnitOfMeasurementStatus.Active;
        Touch(updatedById);
    }
    public void Deactivate(string updatedById)
    {
        EnsureValidUpdater(updatedById);
        if (Status == UnitOfMeasurementStatus.Inactive)
            throw UnitOfMeasurementErrors.InvalidStatusTransition();

        Status = UnitOfMeasurementStatus.Inactive;
        Touch(updatedById);
    }

    // Product Methods
    public void AddProduct(Product product, string updateBy)
    {
        EnsureValidUpdater(updateBy);

        if (!CategoryValidator.IsProductValid(product))
            throw CategoryErrors.InvalidProduct();

        if (CategoryValidator.IsProductExists(Products, product.Id))
            throw CategoryErrors.ProductAlreadyExists();

        Products.Add(product);
        Touch(updateBy);
    }
    public void RemoveProduct(Product product, string updateBy)
    {
        EnsureValidUpdater(updateBy);
        if (!CategoryValidator.IsProductValid(product))
            throw CategoryErrors.InvalidProduct();

        if (!CategoryValidator.IsProductExists(Products, product.Id))
            throw CategoryErrors.ProductNotFound();

        Products.Add(product);
        Touch(updateBy);
    }

    // Private Methods
    private static void EnsureValidUpdater(string updatedById)
    {
        if (string.IsNullOrWhiteSpace(updatedById)) throw UnitOfMeasurementErrors.InvalidUpdatedBy();
    }
    private void Touch(string updatedById)
    {
        UpdatedById = updatedById;
        UpdatedAt = DateTime.UtcNow;
    }
}