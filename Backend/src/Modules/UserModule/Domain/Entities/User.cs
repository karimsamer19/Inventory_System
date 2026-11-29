
using Microsoft.AspNetCore.Identity;
using UserModule.Domain.Enums;
using UserModule.Domain.Errors;
using UserModule.Domain.Validations;

namespace UserModule.Domain.Entities;

public class User : IdentityUser
{
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;

    public DateOnly? DateOfBirth { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public Guid RoleId { get; private set; }

    public Role Role { get; private set; } = null!;

    public Address? Address { get; private set; }

    public UserStatus Status { get; private set; }

    protected User() { }

    public User(
        Guid roleId,
        string firstName,
        string lastName,
        DateOnly? birthday,
        Address? address)
    {
        if (roleId == Guid.Empty)
            throw new ArgumentException("Invalid Role ID", nameof(roleId));

        UpdateFirstName(firstName);
        UpdateLastName(lastName);

        if (birthday.HasValue)
            UpdateBirthday(birthday.Value);

        if (address is not null)
            UpdateAddress(address);

        RoleId = roleId;
        CreatedAt = DateTime.UtcNow;
        Status = UserStatus.Suspended;
    }

    // -----------------------------------------
    // Name Methods
    // -----------------------------------------

    public void UpdateFirstName(string firstName)
    {
        if (!UserValidations.IsFirstNameValid(firstName))
            throw UserErrors.InvalidFirstName(
                UserValidations.FirstNameMinLength,
                UserValidations.FirstNameMaxLength);

        FirstName = firstName.Trim();
    }

    public void UpdateLastName(string lastName)
    {
        if (!UserValidations.IsLastNameValid(lastName))
            throw UserErrors.InvalidLastName(
                UserValidations.LastNameMinLength,
                UserValidations.LastNameMaxLength);

        LastName = lastName.Trim();
    }

    // -----------------------------------------
    // Birthday Methods
    // -----------------------------------------

    public void UpdateBirthday(DateOnly birthday)
    {
        if (!UserValidations.IsBirthdayValid(birthday))
            throw UserErrors.InvalidBirthday();

        DateOfBirth = birthday;
    }

    // -----------------------------------------
    // Address Methods
    // -----------------------------------------

    public void UpdateAddress(Address newAddress)
    {
        ArgumentNullException.ThrowIfNull(newAddress);

        Address = newAddress;
    }

    // -----------------------------------------
    // Role Methods
    // -----------------------------------------

    public void UpdateRole(Guid roleId)
    {
        if (roleId == Guid.Empty)
            throw new ArgumentException("Invalid Role ID", nameof(roleId));

        RoleId = roleId;
    }

    // -----------------------------------------
    // Status Methods
    // -----------------------------------------

    public void Activate() => Status = UserStatus.Active;

    public void Deactivate() => Status = UserStatus.InActive;

    public void Suspend() => Status = UserStatus.Suspended;
}
