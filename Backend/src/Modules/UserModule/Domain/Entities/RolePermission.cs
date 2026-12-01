using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UserModule.Domain.Enums;

namespace UserModule.Domain.Entities;

public class RolePermission
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public Guid Id { get; private set; }

    public Guid PermissionId { get; private set; }
    [ForeignKey(nameof(PermissionId))]
    public Permission Permission { get; private set; }

    public Guid RoleId { get; private set; }
    [ForeignKey(nameof(RoleId))]
    public Role Role { get; private set; }
    public PermissionStatus Status { get; private set; }
    private RolePermission() { }

    public RolePermission(Guid roleId, Guid permissionId)
    {
        if (roleId == Guid.Empty)
        {
            throw new ArgumentException("RoleId cannot be empty.", nameof(roleId));
        }
        if (permissionId == Guid.Empty)
        {
            throw new ArgumentException("PermissionId cannot be empty.", nameof(permissionId));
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
