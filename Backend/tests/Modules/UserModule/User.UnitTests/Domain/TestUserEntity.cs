
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UserModule.Domain.Entities;
using UserModule.Domain.Enums;
using UserModule.Domain.Errors;
using AddressValueObject = UserModule.Domain.Entities.Address;
using UserEntity = UserModule.Domain.Entities.User;

namespace Inventory.Tests.Modules.UserModule.Domain.Entities;

[TestClass]
public class TestUserEntity
{
    private static readonly Guid ValidRoleId =
        Guid.NewGuid();

    private static readonly DateOnly ValidBirthday =
        DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-25);

    private const string ValidCountry = "Egypt";
    private const string ValidCity = "Cairo";
    private const string ValidStreet = "Nasr City";
    private const string ValidBuildingNumber = "12";

    private static AddressValueObject CreateAddress()
    {
        return new AddressValueObject(
            ValidCountry,
            ValidCity,
            ValidStreet,
            ValidBuildingNumber,
            "5",
            "12345"
        );
    }

    private static Role CreateRole()
    {
        return new Role(
            "Admin",
            "Administrator role"
        );
    }

    // -----------------------------------------
    // Constructor Tests
    // -----------------------------------------

    [TestMethod]
    public void Constructor_ShouldCreateUser_WhenParametersAreValid()
    {
        // Arrange
        var address = CreateAddress();

        // Act
        var user = new UserEntity(
            ValidRoleId,
            ValidBirthday,
            address
        );

        // Assert
        Assert.IsFalse(string.IsNullOrWhiteSpace(user.Id));
        Assert.AreEqual(ValidRoleId, user.RoleId);
        Assert.AreEqual(ValidBirthday, user.Date_Of_Birth);
        Assert.AreSame(address, user.Address);
        Assert.AreEqual(UserStatus.Suspended, user.status);
        Assert.IsTrue(user.Created_At != default);
    }

    [TestMethod]
    public void Constructor_ShouldSetCreatedAtInUtc()
    {
        // Arrange
        DateTime beforeCreation = DateTime.UtcNow;

        // Act
        var user = new UserEntity(
            ValidRoleId,
            ValidBirthday,
            null
        );

        DateTime afterCreation = DateTime.UtcNow;

        // Assert
        Assert.IsTrue(user.Created_At >= beforeCreation);
        Assert.IsTrue(user.Created_At <= afterCreation);
        Assert.AreEqual(DateTimeKind.Utc, user.Created_At.Kind);
    }

    [TestMethod]
    public void Constructor_ShouldSetInitialStatusToSuspended()
    {
        // Arrange & Act
        var user = new UserEntity(
            ValidRoleId,
            null,
            null
        );

        // Assert
        Assert.AreEqual(UserStatus.Suspended, user.status);
    }

    [TestMethod]
    public void Constructor_ShouldAcceptNullBirthday()
    {
        // Arrange & Act
        var user = new UserEntity(
            ValidRoleId,
            null,
            null
        );

        // Assert
        Assert.IsNull(user.Date_Of_Birth);
    }

    [TestMethod]
    public void Constructor_ShouldAcceptNullAddress()
    {
        // Arrange & Act
        var user = new UserEntity(
            ValidRoleId,
            ValidBirthday,
            null
        );

        // Assert
        Assert.IsNull(user.Address);
    }

    [TestMethod]
    public void Constructor_ShouldAcceptBirthdayAtMinimumAge()
    {
        var exactlyEighteen = DateOnly
       .FromDateTime(DateTime.UtcNow)
       .AddYears(-18);

        var user = new UserEntity(
            ValidRoleId,
            exactlyEighteen,
            null
        );

        Assert.AreEqual(exactlyEighteen, user.Date_Of_Birth);
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenBirthdayIsInvalid()
    {
        // Arrange
        DateOnly underEighteen =
            DateOnly.FromDateTime(DateTime.UtcNow)
                .AddYears(-18)
                .AddDays(1);

        // Act & Assert
        Assert.Throws<DomainException>(() =>
            new UserEntity(ValidRoleId, underEighteen, null)
        );
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenRoleIdIsEmpty()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => new UserEntity(
                Guid.Empty,
                null,
                null
            )
        );
    }

    // -----------------------------------------
    // Birthday Tests
    // -----------------------------------------

    [TestMethod]
    public void UpdateBirthday_ShouldUpdateBirthday_WhenDateIsValid()
    {
        // Arrange
        var user = new UserEntity(
            ValidRoleId,
            null,
            null
        );

        DateOnly newBirthday =
            DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-30);

        // Act
        user.UpdateBrithday(newBirthday);

        // Assert
        Assert.AreEqual(newBirthday, user.Date_Of_Birth);
    }

    [TestMethod]
    public void UpdateBirthday_ShouldAcceptBirthdayAtMinimumAge()
    {
        // Arrange
        var user = new UserEntity(
            ValidRoleId,
            null,
            null
        );

        DateOnly exactlyEighteenYearsOld =
            DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-18);

        // Act
        user.UpdateBrithday(exactlyEighteenYearsOld);

        // Assert
        Assert.AreEqual(
            exactlyEighteenYearsOld,
            user.Date_Of_Birth
        );
    }

    [TestMethod]
    public void UpdateBirthday_ShouldThrow_WhenUserIsUnderEighteen()
    {
        // Arrange
        var user = new UserEntity(
            ValidRoleId,
            null,
            null
        );

        DateOnly underEighteen =
            DateOnly.FromDateTime(DateTime.UtcNow)
                .AddYears(-18)
                .AddDays(1);

        // Act & Assert
        Assert.Throws<DomainException>(() =>
            user.UpdateBrithday(underEighteen)
        );

    }

    [TestMethod]
    public void UpdateBirthday_ShouldPreserveOldBirthday_WhenNewBirthdayIsInvalid()
    {
        // Arrange
        var user = new UserEntity(
            ValidRoleId,
            ValidBirthday,
            null
        );

        DateOnly oldBirthday = user.Date_Of_Birth!.Value;

        DateOnly invalidBirthday =
            DateOnly.FromDateTime(DateTime.UtcNow)
                .AddYears(-18)
                .AddDays(1);

        // Act
        Assert.Throws<DomainException>(() =>
            user.UpdateBrithday(invalidBirthday)
        );

        // Assert
        Assert.AreEqual(oldBirthday, user.Date_Of_Birth);
    }

    // -----------------------------------------
    // Address Tests
    // -----------------------------------------

    [TestMethod]
    public void Constructor_ShouldAssignAddress_WhenAddressIsProvided()
    {
        // Arrange
        var address = CreateAddress();

        // Act
        var user = new UserEntity(
            ValidRoleId,
            null,
            address
        );

        // Assert
        Assert.AreSame(address, user.Address);
    }

    [TestMethod]
    public void UpdateAddress_ShouldUpdateAddress()
    {
        // Arrange
        var user = new UserEntity(
            ValidRoleId,
            null,
            null
        );

        var newAddress = new AddressValueObject(
            "Egypt",
            "Alexandria",
            "Stanley",
            "25"
        );

        // Act
        user.UpdateAddress(newAddress);

        // Assert
        Assert.AreSame(newAddress, user.Address);
    }

    [TestMethod]
    public void UpdateAddress_ShouldReplaceOldAddress()
    {
        // Arrange
        var oldAddress = CreateAddress();

        var user = new UserEntity(
            ValidRoleId,
            null,
            oldAddress
        );

        var newAddress = new AddressValueObject(
            "Egypt",
            "Alexandria",
            "Stanley",
            "25"
        );

        // Act
        user.UpdateAddress(newAddress);

        // Assert
        Assert.AreSame(newAddress, user.Address);
        Assert.AreNotSame(oldAddress, user.Address);
    }

    // -----------------------------------------
    // Role Tests
    // -----------------------------------------



    [TestMethod]
    public void UpdateRole_ShouldUpdateRoleId_WhenRoleIdIsValid()
    {
        // Arrange
        var birthday = DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-25);
        var user = new UserEntity(ValidRoleId, birthday, null);
        var newRoleId = Guid.NewGuid();

        // Act
        user.UpdateRole(newRoleId);

        // Assert
        Assert.AreEqual(newRoleId, user.RoleId);
    }

    [TestMethod]
    public void UpdateRoleId_ShouldUpdateRoleId_WhenIdIsValid()
    {
        // Arrange
        var user = new UserEntity(
            ValidRoleId,
            null,
            null
        );

        Guid newRoleId = Guid.NewGuid();

        // Act
        user.UpdateRoleId(newRoleId);

        // Assert
        Assert.AreEqual(newRoleId, user.RoleId);
    }

    [TestMethod]
    public void UpdateRoleId_ShouldThrow_WhenIdIsEmpty()
    {
        // Arrange
        var user = new UserEntity(
            ValidRoleId,
            null,
            null
        );

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => user.UpdateRoleId(Guid.Empty)
        );
    }

    [TestMethod]
    public void UpdateRoleId_ShouldPreserveOldRoleId_WhenNewIdIsInvalid()
    {
        // Arrange
        var user = new UserEntity(
            ValidRoleId,
            null,
            null
        );

        // Act
        Assert.Throws<ArgumentException>(
            () => user.UpdateRoleId(Guid.Empty)
        );

        // Assert
        Assert.AreEqual(ValidRoleId, user.RoleId);
    }

    // -----------------------------------------
    // Status Tests
    // -----------------------------------------

    [TestMethod]
    public void Active_ShouldSetStatusToActive()
    {
        // Arrange
        var user = new UserEntity(
            ValidRoleId,
            null,
            null
        );

        // Act
        user.Active();

        // Assert
        Assert.AreEqual(UserStatus.Active, user.status);
    }

    [TestMethod]
    public void Deactivate_ShouldSetStatusToInactive()
    {
        // Arrange
        var user = new UserEntity(
            ValidRoleId,
            null,
            null
        );

        // Act
        user.Deactivate();

        // Assert
        Assert.AreEqual(UserStatus.InActive, user.status);
    }

    [TestMethod]
    public void Suspend_ShouldSetStatusToSuspended()
    {
        // Arrange
        var user = new UserEntity(
            ValidRoleId,
            null,
            null
        );

        // Act
        user.Active();

        // Act
        user.Suspend();

        // Assert
        Assert.AreEqual(UserStatus.Suspended, user.status);
    }

    [TestMethod]
    public void Active_ShouldReactivateInactiveUser()
    {
        // Arrange
        var user = new UserEntity(
            ValidRoleId,
            null,
            null
        );

        user.Deactivate();

        // Act
        user.Active();

        // Assert
        Assert.AreEqual(UserStatus.Active, user.status);
    }

    [TestMethod]
    public void Deactivate_ShouldChangeSuspendedUserToInactive()
    {
        // Arrange
        var user = new UserEntity(
            ValidRoleId,
            null,
            null
        );

        // Act
        user.Deactivate();

        // Assert
        Assert.AreEqual(UserStatus.InActive, user.status);
    }
}
