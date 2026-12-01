using UserModule.Domain.Enums;
using UserModule.Domain.Errors;

using AddressValueObject = UserModule.Domain.Entities.Address;
using UserEntity = UserModule.Domain.Entities.User;

namespace Inventory.Tests.Modules.UserModule.Domain.Entities;

[TestClass]
public class TestUserEntity
{
    private static readonly Guid ValidRoleId = Guid.NewGuid();

    private static readonly DateOnly ValidBirthday =
        DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-25);

    private const string ValidFirstName = "Karim";
    private const string ValidLastName = "Samer";
    private const string ValidEmail = "karim@test.com";
    private const string ValidUserName = "karim_samer";

    private const string ValidCountry = "Egypt";
    private const string ValidCity = "Cairo";
    private const string ValidStreet = "Nasr City";
    private const string ValidBuildingNumber = "12";

    private static UserEntity CreateValidUser(
        DateOnly? birthday = null,
        AddressValueObject? address = null)
    {
        return new UserEntity(
            ValidRoleId,
            ValidFirstName,
            ValidLastName,
            ValidEmail,
            ValidUserName,
            birthday,
            address);
    }

    private static AddressValueObject CreateAddress()
    {
        return new AddressValueObject(
            ValidCountry,
            ValidCity,
            ValidStreet,
            ValidBuildingNumber,
            "5",
            "12345");
    }

    // -----------------------------------------
    // Constructor Tests
    // -----------------------------------------

    [TestMethod]
    public void Constructor_ShouldCreateUser_WhenParametersAreValid()
    {
        var address = CreateAddress();

        var user = CreateValidUser(ValidBirthday, address);

        Assert.IsFalse(string.IsNullOrWhiteSpace(user.Id));
        Assert.AreEqual(ValidRoleId, user.RoleId);
        Assert.AreEqual(ValidFirstName, user.FirstName);
        Assert.AreEqual(ValidLastName, user.LastName);
        Assert.AreEqual(ValidEmail, user.Email);
        Assert.AreEqual(ValidUserName, user.UserName);
        Assert.AreEqual(ValidBirthday, user.DateOfBirth);
        Assert.AreSame(address, user.Address);
        Assert.AreEqual(UserStatus.Suspended, user.Status);
        Assert.IsTrue(user.CreatedAt != default);
    }

    [TestMethod]
    public void Constructor_ShouldSetCreatedAtInUtc()
    {
        DateTime beforeCreation = DateTime.UtcNow;

        var user = CreateValidUser();

        DateTime afterCreation = DateTime.UtcNow;

        Assert.IsTrue(user.CreatedAt >= beforeCreation);
        Assert.IsTrue(user.CreatedAt <= afterCreation);
        Assert.AreEqual(DateTimeKind.Utc, user.CreatedAt.Kind);
    }

    [TestMethod]
    public void Constructor_ShouldSetInitialStatusToSuspended()
    {
        var user = CreateValidUser();

        Assert.AreEqual(UserStatus.Suspended, user.Status);
    }

    [TestMethod]
    public void Constructor_ShouldAcceptNullBirthday()
    {
        var user = CreateValidUser();

        Assert.IsNull(user.DateOfBirth);
    }

    [TestMethod]
    public void Constructor_ShouldAcceptNullAddress()
    {
        var user = CreateValidUser(ValidBirthday);

        Assert.IsNull(user.Address);
    }

    [TestMethod]
    public void Constructor_ShouldAcceptBirthdayAtMinimumAge()
    {
        var exactlyEighteen =
            DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-18);

        var user = CreateValidUser(exactlyEighteen);

        Assert.AreEqual(exactlyEighteen, user.DateOfBirth);
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenBirthdayIsInvalid()
    {
        DateOnly underEighteen =
            DateOnly.FromDateTime(DateTime.UtcNow)
                .AddYears(-18)
                .AddDays(1);

        Assert.Throws<DomainException>(() =>
            CreateValidUser(underEighteen));
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenRoleIdIsEmpty()
    {
        Assert.Throws<ArgumentException>(() =>
            new UserEntity(
                Guid.Empty,
                ValidFirstName,
                ValidLastName,
                ValidEmail,
                ValidUserName,
                null,
                null));
    }

    // -----------------------------------------
    // FirstName Tests
    // -----------------------------------------

    [TestMethod]
    public void Constructor_ShouldSetFirstName_WhenValueIsValid()
    {
        var user = CreateValidUser();

        Assert.AreEqual(ValidFirstName, user.FirstName);
    }

    [TestMethod]
    public void Constructor_ShouldTrimFirstName_WhenValueContainsWhitespace()
    {
        var user = new UserEntity(
            ValidRoleId,
            "  Karim  ",
            ValidLastName,
            ValidEmail,
            ValidUserName,
            null,
            null);

        Assert.AreEqual(ValidFirstName, user.FirstName);
    }

    [TestMethod]
    public void Constructor_ShouldThrowDomainException_WhenFirstNameIsInvalid()
    {
        Assert.Throws<DomainException>(() =>
            new UserEntity(
                ValidRoleId,
                "K",
                ValidLastName,
                ValidEmail,
                ValidUserName,
                null,
                null));
    }

    [TestMethod]
    public void UpdateFirstName_ShouldUpdateName_WhenValueIsValid()
    {
        var user = CreateValidUser();

        user.UpdateFirstName("Ahmed");

        Assert.AreEqual("Ahmed", user.FirstName);
    }

    [TestMethod]
    public void UpdateFirstName_ShouldTrimName_WhenValueContainsWhitespace()
    {
        var user = CreateValidUser();

        user.UpdateFirstName("  Ahmed  ");

        Assert.AreEqual("Ahmed", user.FirstName);
    }

    [TestMethod]
    public void UpdateFirstName_ShouldThrowDomainException_WhenValueIsInvalid()
    {
        var user = CreateValidUser();

        Assert.Throws<DomainException>(() =>
            user.UpdateFirstName("A"));
    }

    [TestMethod]
    public void UpdateFirstName_ShouldPreserveOldValue_WhenNewValueIsInvalid()
    {
        var user = CreateValidUser();

        string oldFirstName = user.FirstName;

        Assert.Throws<DomainException>(() =>
            user.UpdateFirstName("A"));

        Assert.AreEqual(oldFirstName, user.FirstName);
    }

    // -----------------------------------------
    // LastName Tests
    // -----------------------------------------

    [TestMethod]
    public void Constructor_ShouldSetLastName_WhenValueIsValid()
    {
        var user = CreateValidUser();

        Assert.AreEqual(ValidLastName, user.LastName);
    }

    [TestMethod]
    public void Constructor_ShouldTrimLastName_WhenValueContainsWhitespace()
    {
        var user = new UserEntity(
            ValidRoleId,
            ValidFirstName,
            "  Samer  ",
            ValidEmail,
            ValidUserName,
            null,
            null);

        Assert.AreEqual(ValidLastName, user.LastName);
    }

    [TestMethod]
    public void Constructor_ShouldThrowDomainException_WhenLastNameIsInvalid()
    {
        Assert.Throws<DomainException>(() =>
            new UserEntity(
                ValidRoleId,
                ValidFirstName,
                "S",
                ValidEmail,
                ValidUserName,
                null,
                null));
    }

    [TestMethod]
    public void UpdateLastName_ShouldUpdateName_WhenValueIsValid()
    {
        var user = CreateValidUser();

        user.UpdateLastName("Mohamed");

        Assert.AreEqual("Mohamed", user.LastName);
    }

    [TestMethod]
    public void UpdateLastName_ShouldTrimName_WhenValueContainsWhitespace()
    {
        var user = CreateValidUser();

        user.UpdateLastName("  Mohamed  ");

        Assert.AreEqual("Mohamed", user.LastName);
    }

    [TestMethod]
    public void UpdateLastName_ShouldThrowDomainException_WhenValueIsInvalid()
    {
        var user = CreateValidUser();

        Assert.Throws<DomainException>(() =>
            user.UpdateLastName("S"));
    }

    [TestMethod]
    public void UpdateLastName_ShouldPreserveOldValue_WhenNewValueIsInvalid()
    {
        var user = CreateValidUser();

        string oldLastName = user.LastName;

        Assert.Throws<DomainException>(() =>
            user.UpdateLastName("S"));

        Assert.AreEqual(oldLastName, user.LastName);
    }

    // -----------------------------------------
    // UserName Tests
    // -----------------------------------------

    [TestMethod]
    public void Constructor_ShouldSetUserName_WhenValueIsValid()
    {
        var user = CreateValidUser();

        Assert.AreEqual(ValidUserName, user.UserName);
    }

    [TestMethod]
    public void Constructor_ShouldTrimUserName_WhenValueContainsWhitespace()
    {
        var user = new UserEntity(
            ValidRoleId,
            ValidFirstName,
            ValidLastName,
            ValidEmail,
            "  karim_samer  ",
            null,
            null);

        Assert.AreEqual(ValidUserName, user.UserName);
    }

    [TestMethod]
    public void Constructor_ShouldThrowDomainException_WhenUserNameIsInvalid()
    {
        Assert.Throws<DomainException>(() =>
            new UserEntity(
                ValidRoleId,
                ValidFirstName,
                ValidLastName,
                ValidEmail,
                "ab",
                null,
                null));
    }

    [TestMethod]
    public void UpdateUserName_ShouldUpdateUserName_WhenValueIsValid()
    {
        var user = CreateValidUser();

        user.UpdateUserName("new_user");

        Assert.AreEqual("new_user", user.UserName);
    }

    [TestMethod]
    public void UpdateUserName_ShouldThrowDomainException_WhenValueIsInvalid()
    {
        var user = CreateValidUser();

        Assert.Throws<DomainException>(() =>
            user.UpdateUserName("a b"));
    }

    [TestMethod]
    public void UpdateUserName_ShouldPreserveOldValue_WhenNewValueIsInvalid()
    {
        var user = CreateValidUser();

        Assert.Throws<DomainException>(() =>
            user.UpdateUserName("ab"));

        Assert.AreEqual(ValidUserName, user.UserName);
    }

    // -----------------------------------------
    // Email Tests
    // -----------------------------------------

    [TestMethod]
    public void Constructor_ShouldSetEmail_WhenValueIsValid()
    {
        var user = CreateValidUser();

        Assert.AreEqual(ValidEmail, user.Email);
    }

    [TestMethod]
    public void Constructor_ShouldTrimEmail_WhenValueContainsWhitespace()
    {
        var user = new UserEntity(
            ValidRoleId,
            ValidFirstName,
            ValidLastName,
            "  karim@test.com  ",
            ValidUserName,
            null,
            null);

        Assert.AreEqual(ValidEmail, user.Email);
    }

    [TestMethod]
    public void Constructor_ShouldThrowDomainException_WhenEmailIsInvalid()
    {
        Assert.Throws<DomainException>(() =>
            new UserEntity(
                ValidRoleId,
                ValidFirstName,
                ValidLastName,
                "not-an-email",
                ValidUserName,
                null,
                null));
    }

    [TestMethod]
    public void UpdateEmail_ShouldUpdateEmail_WhenValueIsValid()
    {
        var user = CreateValidUser();

        user.UpdateEmail("new@test.com");

        Assert.AreEqual("new@test.com", user.Email);
    }

    [TestMethod]
    public void UpdateEmail_ShouldTrimEmail_WhenValueContainsWhitespace()
    {
        var user = CreateValidUser();

        user.UpdateEmail("  new@test.com  ");

        Assert.AreEqual("new@test.com", user.Email);
    }

    [TestMethod]
    public void UpdateEmail_ShouldNotChangeUserName()
    {
        var user = CreateValidUser();

        user.UpdateEmail("new@test.com");

        Assert.AreEqual(ValidUserName, user.UserName);
    }

    [TestMethod]
    public void UpdateEmail_ShouldThrowDomainException_WhenValueIsInvalid()
    {
        var user = CreateValidUser();

        Assert.Throws<DomainException>(() =>
            user.UpdateEmail("not-an-email"));
    }

    [TestMethod]
    public void UpdateEmail_ShouldPreserveOldValue_WhenNewValueIsInvalid()
    {
        var user = CreateValidUser();

        Assert.Throws<DomainException>(() =>
            user.UpdateEmail("not-an-email"));

        Assert.AreEqual(ValidEmail, user.Email);
    }

    // -----------------------------------------
    // Birthday Tests
    // -----------------------------------------

    [TestMethod]
    public void UpdateBirthday_ShouldUpdateBirthday_WhenDateIsValid()
    {
        var user = CreateValidUser();

        DateOnly newBirthday =
            DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-30);

        user.UpdateBirthday(newBirthday);

        Assert.AreEqual(newBirthday, user.DateOfBirth);
    }

    [TestMethod]
    public void UpdateBirthday_ShouldAcceptBirthdayAtMinimumAge()
    {
        var user = CreateValidUser();

        DateOnly exactlyEighteen =
            DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-18);

        user.UpdateBirthday(exactlyEighteen);

        Assert.AreEqual(exactlyEighteen, user.DateOfBirth);
    }

    [TestMethod]
    public void UpdateBirthday_ShouldThrow_WhenUserIsUnderEighteen()
    {
        var user = CreateValidUser();

        DateOnly underEighteen =
            DateOnly.FromDateTime(DateTime.UtcNow)
                .AddYears(-18)
                .AddDays(1);

        Assert.Throws<DomainException>(() =>
            user.UpdateBirthday(underEighteen));
    }

    [TestMethod]
    public void UpdateBirthday_ShouldPreserveOldBirthday_WhenNewBirthdayIsInvalid()
    {
        var user = CreateValidUser(ValidBirthday);

        DateOnly invalidBirthday =
            DateOnly.FromDateTime(DateTime.UtcNow)
                .AddYears(-18)
                .AddDays(1);

        Assert.Throws<DomainException>(() =>
            user.UpdateBirthday(invalidBirthday));

        Assert.AreEqual(ValidBirthday, user.DateOfBirth);
    }

    // -----------------------------------------
    // Address Tests
    // -----------------------------------------

    [TestMethod]
    public void Constructor_ShouldAssignAddress_WhenAddressIsProvided()
    {
        var address = CreateAddress();

        var user = CreateValidUser(address: address);

        Assert.AreSame(address, user.Address);
    }

    [TestMethod]
    public void UpdateAddress_ShouldUpdateAddress()
    {
        var user = CreateValidUser();

        var newAddress = new AddressValueObject(
            "Egypt",
            "Alexandria",
            "Stanley",
            "25");

        user.UpdateAddress(newAddress);

        Assert.AreSame(newAddress, user.Address);
    }

    [TestMethod]
    public void UpdateAddress_ShouldReplaceOldAddress()
    {
        var oldAddress = CreateAddress();
        var user = CreateValidUser(address: oldAddress);

        var newAddress = new AddressValueObject(
            "Egypt",
            "Alexandria",
            "Stanley",
            "25");

        user.UpdateAddress(newAddress);

        Assert.AreSame(newAddress, user.Address);
        Assert.AreNotSame(oldAddress, user.Address);
    }

    // -----------------------------------------
    // Role Tests
    // -----------------------------------------

    [TestMethod]
    public void UpdateRole_ShouldUpdateRoleId_WhenRoleIdIsValid()
    {
        var user = CreateValidUser();

        Guid newRoleId = Guid.NewGuid();

        user.UpdateRole(newRoleId);

        Assert.AreEqual(newRoleId, user.RoleId);
    }

    [TestMethod]
    public void UpdateRole_ShouldThrow_WhenRoleIdIsEmpty()
    {
        var user = CreateValidUser();

        Assert.Throws<ArgumentException>(() =>
            user.UpdateRole(Guid.Empty));
    }

    [TestMethod]
    public void UpdateRole_ShouldPreserveOldRoleId_WhenNewIdIsInvalid()
    {
        var user = CreateValidUser();

        Assert.Throws<ArgumentException>(() =>
            user.UpdateRole(Guid.Empty));

        Assert.AreEqual(ValidRoleId, user.RoleId);
    }

    // -----------------------------------------
    // Status Tests
    // -----------------------------------------

    [TestMethod]
    public void Active_ShouldSetStatusToActive()
    {
        var user = CreateValidUser();

        user.Activate();

        Assert.AreEqual(UserStatus.Active, user.Status);
    }

    [TestMethod]
    public void Deactivate_ShouldSetStatusToInactive()
    {
        var user = CreateValidUser();

        user.Deactivate();

        Assert.AreEqual(UserStatus.InActive, user.Status);
    }

    [TestMethod]
    public void Suspend_ShouldSetStatusToSuspended()
    {
        var user = CreateValidUser();

        user.Activate();
        user.Suspend();

        Assert.AreEqual(UserStatus.Suspended, user.Status);
    }

    [TestMethod]
    public void Active_ShouldReactivateInactiveUser()
    {
        var user = CreateValidUser();

        user.Deactivate();
        user.Activate();

        Assert.AreEqual(UserStatus.Active, user.Status);
    }

    [TestMethod]
    public void Deactivate_ShouldChangeSuspendedUserToInactive()
    {
        var user = CreateValidUser();

        user.Deactivate();

        Assert.AreEqual(UserStatus.InActive, user.Status);
    }
}