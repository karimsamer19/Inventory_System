using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UserModule.Domain.Enums;
using UserModule.Domain.Errors;

namespace UserModule.Domain.Entities;

public class RolePermission
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public Guid Id { get; private set; }

    public Guid PermissionId { get; private set; }
    [ForeignKey(nameof(PermissionId))]
    public Permission Permission { get; private set; } = null!;

    public Guid RoleId { get; private set; }
    [ForeignKey(nameof(RoleId))]
    public Role Role { get; private set; } = null!;
    public PermissionStatus Status { get; private set; }
    private RolePermission() { }

    public RolePermission(Guid roleId, Guid permissionId)
    {
        if (roleId == Guid.Empty)
        {
            throw RoleErrors.InvalidId(roleId);
        }
        if (permissionId == Guid.Empty)
        {
            throw PermissionErrors.InvalidId(permissionId);
        }

        Id = Guid.NewGuid();

        RoleId = roleId;
        PermissionId = permissionId;
        Status = PermissionStatus.InActive;

    }

    // Business Behaviors
    public void Activate() => Status = PermissionStatus.Active;
    public void Deactivate() => Status = PermissionStatus.InActive;
    // Business Queries
    public bool IsActive => Status == PermissionStatus.Active;
}
