using System.ComponentModel.DataAnnotations;
using ProductModule.Domain.Enums;
using ProductModule.Domain.Errors;
using ProductModule.Domain.Validations;

namespace ProductModule.Domain.Entities;

public class Category
{
    [Key]
    public int Id { get; private set; }

    [MinLength(CategoryValidator.TitleMinLength)]
    [MaxLength(CategoryValidator.TitleMaxLength)]
    public string Title { get; private set; } = null!;

    [MaxLength(CategoryValidator.DescriptionMaxLength)]
    public string? Description { get; private set; }

    public ICollection<Product> Products { get; private set; } = [];

    public CategoryStatus Status { get; private set; }

    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public Guid CreatedById { get; private set; }
    public Guid? UpdatedById { get; private set; }

    protected Category() { }

    public Category(string title, string? description, Guid createdById)
    {
        if (!CategoryValidator.IsTitleValid(title))
            throw CategoryErrors.InvalidTitle();

        if (!CategoryValidator.IsDescriptionValid(description))
            throw CategoryErrors.InvalidDescription();

        if (!CategoryValidator.IsCreatedByValid(createdById))
            throw CategoryErrors.InvalidCreatedBy();

        Title = title.Trim();
        Description = description?.Trim();

        CreatedById = createdById;
        CreatedAt = DateTime.UtcNow;

        Status = CategoryStatus.Inactive;
    }
    public void UpdateDetails(string title, string? description, Guid updatedById)
    {
        EnsureValidUpdater(updatedById);

        if (!CategoryValidator.IsTitleValid(title)) throw CategoryErrors.InvalidTitle();
        if (!CategoryValidator.IsDescriptionValid(description)) throw CategoryErrors.InvalidDescription();

        Title = title.Trim();
        Description = description?.Trim();
        Touch(updatedById);
    }

    public void Activate(Guid updatedById)
    {
        EnsureValidUpdater(updatedById);
        if (Status == CategoryStatus.Active) throw CategoryErrors.InvalidStatusTransition();

        Status = CategoryStatus.Active;
        Touch(updatedById);
    }

    public void Deactivate(Guid updatedById)
    {
        EnsureValidUpdater(updatedById);
        if (Status == CategoryStatus.Inactive) throw CategoryErrors.InvalidStatusTransition();

        Status = CategoryStatus.Inactive;
        Touch(updatedById);
    }

    private static void EnsureValidUpdater(Guid updatedById)
    {
        if (updatedById == Guid.Empty) throw CategoryErrors.InvalidUpdatedBy();
    }

    private void Touch(Guid updatedById)
    {
        UpdatedById = updatedById;
        UpdatedAt = DateTime.UtcNow;
    }
}