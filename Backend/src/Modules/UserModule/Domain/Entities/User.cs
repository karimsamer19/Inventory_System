using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using UserModule.Domain.Enums;
using UserModule.Domain.Errors;
using UserModule.Domain.Validations;
namespace UserModule.Domain.Entities;

public class User : IdentityUser
{
    public DateOnly? Date_Of_Birth { get; private set; }
    public DateTime Created_At { get; private set; }
    // Role
    public Guid RoleId { get; private set; }
    [ForeignKey(nameof(RoleId))]
    public Role Role { get; private set; }
    public Address? Address { get; private set; }
    public UserStatus status { get; private set; }


    protected User() { }

    public User(Guid roleId, DateOnly? birthday, Address? address)
    {
        if (birthday is DateOnly date)
            UpdateBrithday(date);

        if (address != null)
            Address = address;

        if (roleId == Guid.Empty)
            throw new ArgumentException("Invalid Role ID", nameof(roleId));

        RoleId = roleId;
        Created_At = DateTime.UtcNow;
        Date_Of_Birth = birthday;
        status = UserStatus.Suspended;
    }

    public void Active() => status = UserStatus.Active;
    public void Deactivate() => status = UserStatus.InActive;
    public void Suspend() => status = UserStatus.Suspended;

    public void UpdateRole(Guid roleId)
    {
        if (roleId == Guid.Empty)
            throw new ArgumentException("Invalid Id");
        RoleId = roleId;
    }
    public void UpdateBrithday(DateOnly birthday)
    {
        if (!UserValidations.IsBirthdayValid(birthday))
            throw UserErrors.InvalidBirthday();

        Date_Of_Birth = birthday;
    }
    public void UpdateAddress(Address NewAddress) => Address = NewAddress;
    public void UpdateRoleId(Guid roleId)
    {
        if (roleId == Guid.Empty)
            throw new ArgumentException("Invalid Role ID");

        RoleId = roleId;
    }

}
