using System.ComponentModel.DataAnnotations;

namespace UserModule.Domain.Entities;

public class Permission
{
    [Key]
    public Guid Id { get; private set; }
    [Required]
    [MaxLength(50), MinLength(3)]
    public string Title { get; private set; }
    [MaxLength(200), MinLength(3)]
    public string Description { get; private set; }

    public ICollection<RolePermission> PermissionsRoles { get; private set; }
        = new List<RolePermission>();

    // Module property is commented out, but can be used in the future if needed
    // [Required]
    // [MaxLength(100), MinLength(3)]
    // public string Module { get; private set; }

    private Permission() { }

    public Permission(string title, string description)
    {
        Id = Guid.NewGuid();
        if (string.IsNullOrWhiteSpace(title) || title.Length < 3 || title.Length > 50)
        {
            throw new ArgumentException("Title must be between 3 and 50 characters.", nameof(title));
        }
        if (string.IsNullOrWhiteSpace(description) || description.Length < 3 || description.Length > 200)
        {
            throw new ArgumentException("Description must be between 3 and 200 characters.", nameof(description));
        }
        Title = title;
        Description = description;
    }
}
