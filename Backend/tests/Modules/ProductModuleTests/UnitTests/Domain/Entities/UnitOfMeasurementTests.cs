using ProductModule.Domain.Enums;
using ProductModule.Domain.Errors;

using static ProductModuleTests.Data.UnitOfMeasurementTestData;

namespace ProductModuleTests.UnitTests.Domain.Entities;

[TestClass]
public class UnitOfMeasurementEntityTests
{
    // -----------------------------------------
    // Constructor Tests
    // -----------------------------------------

    [TestMethod]
    public void Constructor_ShouldCreateUnit_WhenParametersAreValid()
    {
        var unit = CreateUnit();

        Assert.AreNotEqual(Guid.Empty, unit.Id);
        Assert.AreEqual(ValidName, unit.Name);
        Assert.AreEqual(ValidSymbol, unit.Symbol);
        Assert.AreEqual(ValidDescription, unit.Description);
        Assert.AreEqual(ValidCreatorId, unit.CreatedById);
        Assert.AreEqual(UnitOfMeasurementStatus.Inactive, unit.Status);
        Assert.IsNull(unit.UpdatedAt);
        Assert.IsNull(unit.UpdatedById);
    }

    [TestMethod]
    public void Constructor_ShouldSetCreatedAtInUtc()
    {
        DateTime before = DateTime.UtcNow;

        var unit = CreateUnit();

        DateTime after = DateTime.UtcNow;

        Assert.IsTrue(unit.CreatedAt >= before && unit.CreatedAt <= after);
        Assert.AreEqual(DateTimeKind.Utc, unit.CreatedAt.Kind);
    }

    [TestMethod]
    public void Constructor_ShouldTrimValues()
    {
        var unit = CreateUnit("  Kilogram  ", "  kg  ", "  Unit of weight  ");

        Assert.AreEqual(ValidName, unit.Name);
        Assert.AreEqual(ValidSymbol, unit.Symbol);
        Assert.AreEqual(ValidDescription, unit.Description);
    }

    [TestMethod]
    public void Constructor_ShouldAcceptNullDescription()
    {
        var unit = CreateUnit(description: null);

        Assert.IsNull(unit.Description);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow("a")]
    public void Constructor_ShouldThrow_WhenNameIsInvalid(string name)
    {
        Assert.Throws<DomainException>(() => CreateUnit(name: name));
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenNameIsTooLong()
    {
        var name = new string('a', 101);

        Assert.Throws<DomainException>(() => CreateUnit(name: name));
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow("abcdefghijk")]
    public void Constructor_ShouldThrow_WhenSymbolIsInvalid(string symbol)
    {
        Assert.Throws<DomainException>(() => CreateUnit(symbol: symbol));
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenDescriptionIsTooLong()
    {
        var description = new string('a', 501);

        Assert.Throws<DomainException>(() => CreateUnit(description: description));
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenCreatorIdIsEmpty()
    {
        Assert.Throws<DomainException>(() => CreateUnit(createdById: string.Empty));
    }

    // -----------------------------------------
    // Update Tests
    // -----------------------------------------

    [TestMethod]
    public void UpdateDetails_ShouldUpdateAndTrimValues()
    {
        var unit = CreateUnit();

        unit.UpdateDetails("  Gram  ", "  g  ", null, ValidUpdaterId);

        Assert.AreEqual("Gram", unit.Name);
        Assert.AreEqual("g", unit.Symbol);
        Assert.IsNull(unit.Description);
        Assert.AreEqual(ValidUpdaterId, unit.UpdatedById);
        Assert.IsNotNull(unit.UpdatedAt);
    }

    [TestMethod]
    public void UpdateDetails_ShouldPreserveOldValues_WhenSymbolIsInvalid()
    {
        var unit = CreateUnit();

        Assert.Throws<DomainException>(() =>
            unit.UpdateDetails("Gram", "", null, ValidUpdaterId));

        Assert.AreEqual(ValidName, unit.Name);
        Assert.AreEqual(ValidSymbol, unit.Symbol);
        Assert.AreEqual(ValidDescription, unit.Description);
        Assert.IsNull(unit.UpdatedAt);
    }

    [TestMethod]
    public void UpdateDetails_ShouldThrow_WhenUpdaterIdIsEmpty()
    {
        var unit = CreateUnit();

        Assert.Throws<DomainException>(() =>
            unit.UpdateDetails("Gram", "g", null, string.Empty));
    }

    // -----------------------------------------
    // Status Tests
    // -----------------------------------------

    [TestMethod]
    public void Activate_ShouldActivateInactiveUnit()
    {
        var unit = CreateActiveUnit();

        Assert.AreEqual(UnitOfMeasurementStatus.Active, unit.Status);
        Assert.AreEqual(ValidUpdaterId, unit.UpdatedById);
    }

    [TestMethod]
    public void Activate_ShouldThrow_WhenAlreadyActive()
    {
        var unit = CreateActiveUnit();

        Assert.Throws<DomainException>(() => unit.Activate(ValidUpdaterId));
    }

    [TestMethod]
    public void Deactivate_ShouldDeactivateActiveUnit()
    {
        var unit = CreateActiveUnit();

        unit.Deactivate(ValidUpdaterId);

        Assert.AreEqual(UnitOfMeasurementStatus.Inactive, unit.Status);
    }

    [TestMethod]
    public void Deactivate_ShouldThrow_WhenAlreadyInactive()
    {
        var unit = CreateUnit();

        Assert.Throws<DomainException>(() => unit.Deactivate(ValidUpdaterId));
    }
}