using System.ComponentModel.DataAnnotations;
using UserModule.Domain.Validations;

namespace UserModule.Domain.Entities;

public class Permission
{
    private const int TitleMinLength = 3;
    private const int TitleMaxLength = 50;
    private const int DescriptionMinLength = 3;
    private const int DescriptionMaxLength = 200;
    [Key]
    public Guid Id { get; private set; }
    [Required]
    [MinLength(TitleMinLength), MaxLength(TitleMaxLength)]
    public string Title { get; private set; } = null!;
    [MinLength(DescriptionMinLength), MaxLength(DescriptionMaxLength)]
    public string Description { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public ICollection<RolePermission> RolesPermission { get; private set; }
        = new List<RolePermission>();
    // Module property is commented out, but can be used in the future if needed
    // [Required]
    // [MaxLength(100), MinLength(3)]
    // public string Module { get; private set; }

    private Permission() { }

    public Permission(string title, string description)
    {
        Id = Guid.NewGuid();

        UpdateDescription(description);
        UpdateTitle(title);
    }

    public void UpdateTitle(string title) =>
        Title = CommonValidations.ValidateTitle(title, TitleMinLength, TitleMaxLength);
    public void UpdateDescription(string description) =>
        Description = CommonValidations.ValidateDescription(description, DescriptionMinLength, DescriptionMaxLength);
    // Business Queries
    public bool IsAssigned() => RolesPermission.Any();

    // public string StatusString()
    // {
    //     return Status switch
    //     {
    //         true => "Active",
    //         false => "Inactive",
    //     };
    // }
}
