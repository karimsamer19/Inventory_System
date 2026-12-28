using System.ComponentModel.DataAnnotations;
using UserModule.Domain.Enums;
using UserModule.Domain.Errors;
using UserModule.Domain.Validations;

namespace UserModule.Domain.Entities;

public class Role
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
    public List<string> Permissions { get; private set; } = new();

    public RoleStatus Status { get; private set; }
    public bool IsDefault { get; private set; }

    private Role() { }

    public Role(string title, string description, bool isDefault = false)
    {
        Id = Guid.NewGuid();

        UpdateDescription(description);
        UpdateTitle(title);

        Status = RoleStatus.InActive;
        IsDefault = isDefault;
    }
    public void Activate() => Status = RoleStatus.Active;
    public void Deactivate() => Status = RoleStatus.InActive;

    public void UpdateTitle(string title) =>
        Title = CommonValidations.ValidateTitle(title, TitleMinLength, TitleMaxLength
    );

    public void UpdateDescription(string description) =>
        Description = CommonValidations.ValidateDescription(
            description, DescriptionMinLength, DescriptionMaxLength);

    public bool IsActive => Status == RoleStatus.Active;
    public string StatusString()
    {
        switch (Status)
        {
            case RoleStatus.Active:
                return "Active";
            case RoleStatus.InActive:
                return "Inactive";
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
    public void AddPermission(string permission)
    {
        if (string.IsNullOrWhiteSpace(permission))
            throw new ArgumentException("Permission name cannot be empty.", nameof(permission));

        if (Permissions.Contains(permission, StringComparer.Ordinal))
            throw PermissionErrors.PermissionAlreadyAssigned();

        Permissions.Add(permission);
    }

    public void RemovePermission(string permission)
    {
        if (string.IsNullOrWhiteSpace(permission))
            throw new ArgumentException("Permission name cannot be empty.", nameof(permission));

        if (!Permissions.Remove(permission))
            throw PermissionErrors.PermissionNotAssigned();
    }
}
