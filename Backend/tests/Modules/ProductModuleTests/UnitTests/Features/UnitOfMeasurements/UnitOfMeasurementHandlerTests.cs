using System.Reflection;
using Ardalis.Result;
using Moq;
using ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Requests;
using ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.Activate;
using ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.AddProductToUnit;
using ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.CreateUnit;
using ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.Deactivate;
using ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.RemoveProductToUnit;
using ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.RemoveUnit;
using ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.UpdateUnitInfo;
using ProductModule.Application.Features.UnitOfMeasurementFeatures.Queries.GetAllUnits;
using ProductModule.Application.Features.UnitOfMeasurementFeatures.Queries.GetUnitById;
using ProductModule.Application.Features.UnitOfMeasurementFeatures.Queries.GetUnitByName;
using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Application.Interfaces.Persistence.Repositories.UnitOfMeasurementRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;
using ProductModule.Domain.Enums;
using ProductModuleTests.Data;

namespace ProductModuleTests.UnitTests.Features.UnitOfMeasurements;

[TestClass]
public class UnitOfMeasurementHandlerTests
{
    private Mock<IUnitOfMeasurementRepository> _unitRepo = null!;
    private Mock<IUnitOfMeasurementCommandRepository> _unitCmdRepo = null!;
    private Mock<IProductRepository> _productRepo = null!;
    private Mock<ICommitChanges> _commitChanges = null!;

    [TestInitialize]
    public void Setup()
    {
        _unitRepo = new Mock<IUnitOfMeasurementRepository>();
        _unitCmdRepo = new Mock<IUnitOfMeasurementCommandRepository>();
        _productRepo = new Mock<IProductRepository>();
        _commitChanges = new Mock<ICommitChanges>();
    }

    private static Product CreatePersistedProduct(int id = 1)
    {
        var product = ProductTestData.CreateProduct();
        typeof(Product).GetProperty(nameof(Product.Id), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
            .SetValue(product, id);
        return product;
    }

    [TestMethod]
    public async Task CreateUnitOfMeasurementHandler_ValidAndDuplicateCases_ShouldBehaveCorrectly()
    {
        var handler = new CreateUnitOfMeasurementHandler(_unitCmdRepo.Object, _unitRepo.Object, _commitChanges.Object);

        // Duplicate name
        _unitRepo.Setup(r => r.ExistsByNameAsync("Kilogram", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var dupName = await handler.Handle(new CreateUnitOfMeasurementCommand("u1", new CreateUnitOfMeasurementRequest("Kilogram", "kg", null)), CancellationToken.None);
        Assert.AreEqual(ResultStatus.Conflict, dupName.Status);

        // Duplicate symbol
        _unitRepo.Setup(r => r.ExistsByNameAsync("Kilogram", It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _unitRepo.Setup(r => r.ExistsBySymbolAsync("kg", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var dupSymbol = await handler.Handle(new CreateUnitOfMeasurementCommand("u1", new CreateUnitOfMeasurementRequest("Kilogram", "kg", null)), CancellationToken.None);
        Assert.AreEqual(ResultStatus.Conflict, dupSymbol.Status);

        // Valid
        _unitRepo.Setup(r => r.ExistsBySymbolAsync("kg", It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var created = await handler.Handle(new CreateUnitOfMeasurementCommand("u1", new CreateUnitOfMeasurementRequest("Kilogram", "kg", "Weight")), CancellationToken.None);
        Assert.AreEqual(ResultStatus.Created, created.Status);
        Assert.AreEqual("Kilogram", created.Value.Name);
        _unitCmdRepo.Verify(r => r.AddAsync(It.Is<UnitOfMeasurement>(u => u.Symbol == "kg"), It.IsAny<CancellationToken>()), Times.Once);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestMethod]
    public async Task UpdateUnitOfMeasurementHandler_FoundAndNotFound_ShouldBehaveCorrectly()
    {
        var unit = UnitOfMeasurementTestData.CreateUnit();
        _unitRepo.Setup(r => r.FindByIdAsync(unit.Id, It.IsAny<CancellationToken>())).ReturnsAsync(unit);
        var handler = new UpdateUnitOfMeasurementHandler(_unitRepo.Object, _commitChanges.Object);

        var ok = await handler.Handle(
            new UpdateUnitOfMeasurementCommand("u2", unit.Id, new UpdateUnitOfMeasurementRequest("Gram", "g", "Small weight")),
            CancellationToken.None);
        Assert.IsTrue(ok.IsSuccess);
        Assert.AreEqual("Gram", unit.Name);
        Assert.AreEqual("g", unit.Symbol);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        var missing = await handler.Handle(
            new UpdateUnitOfMeasurementCommand("u2", Guid.NewGuid(), new UpdateUnitOfMeasurementRequest("Gram", "g", null)),
            CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, missing.Status);
    }

    [TestMethod]
    public async Task ActivateAndDeactivateUnitHandlers_ShouldHandleTransitionsAndIdempotency()
    {
        var unit = UnitOfMeasurementTestData.CreateUnit();
        _unitRepo.Setup(r => r.FindByIdAsync(unit.Id, It.IsAny<CancellationToken>())).ReturnsAsync(unit);

        var activate = new ActivateUnitOfMeasurmentHandler(_unitRepo.Object, _commitChanges.Object);
        var deactivate = new DeactivateUnitOfMeasurementHandler(_commitChanges.Object, _unitRepo.Object);

        Assert.IsTrue((await activate.Handle(new ActivateUnitOfMeasurmentCommand(unit.Id, "u2"), CancellationToken.None)).IsSuccess);
        Assert.AreEqual(UnitOfMeasurementStatus.Active, unit.Status);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        // Idempotent activate
        Assert.IsTrue((await activate.Handle(new ActivateUnitOfMeasurmentCommand(unit.Id, "u2"), CancellationToken.None)).IsSuccess);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        // Deactivate
        Assert.IsTrue((await deactivate.Handle(new DeactivateUnitOfMeasurementCommand(unit.Id, "u2"), CancellationToken.None)).IsSuccess);
        Assert.AreEqual(UnitOfMeasurementStatus.Inactive, unit.Status);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));

        // Idempotent deactivate
        Assert.IsTrue((await deactivate.Handle(new DeactivateUnitOfMeasurementCommand(unit.Id, "u2"), CancellationToken.None)).IsSuccess);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));

        // NotFound
        Assert.AreEqual(ResultStatus.NotFound, (await activate.Handle(new ActivateUnitOfMeasurmentCommand(Guid.NewGuid(), "u2"), CancellationToken.None)).Status);
        Assert.AreEqual(ResultStatus.NotFound, (await deactivate.Handle(new DeactivateUnitOfMeasurementCommand(Guid.NewGuid(), "u2"), CancellationToken.None)).Status);
    }

    [TestMethod]
    public async Task RemoveUnitOfMeasurementHandler_InactiveActiveAndNotFound_ShouldEnforceRules()
    {
        var handler = new RemoveUnitOfMeasurementHandler(_commitChanges.Object, _unitCmdRepo.Object, _unitRepo.Object);

        var active = UnitOfMeasurementTestData.CreateActiveUnit();
        _unitRepo.Setup(r => r.FindByIdAsync(active.Id, It.IsAny<CancellationToken>())).ReturnsAsync(active);
        Assert.AreEqual(ResultStatus.Conflict, (await handler.Handle(new RemoveUnitOfMeasurementCommand(active.Id, "u2"), CancellationToken.None)).Status);

        var inactive = UnitOfMeasurementTestData.CreateUnit();
        _unitRepo.Setup(r => r.FindByIdAsync(inactive.Id, It.IsAny<CancellationToken>())).ReturnsAsync(inactive);
        Assert.IsTrue((await handler.Handle(new RemoveUnitOfMeasurementCommand(inactive.Id, "u2"), CancellationToken.None)).IsSuccess);
        _unitCmdRepo.Verify(r => r.Remove(inactive), Times.Once);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        Assert.AreEqual(ResultStatus.NotFound, (await handler.Handle(new RemoveUnitOfMeasurementCommand(Guid.NewGuid(), "u2"), CancellationToken.None)).Status);
    }

    [TestMethod]
    public async Task AddAndRemoveProductToUnitHandlers_ShouldValidateExistenceAndCommit()
    {
        var unit = UnitOfMeasurementTestData.CreateUnit();
        var product = CreatePersistedProduct(3);
        _productRepo.Setup(r => r.FindProductByIdAsync(3, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        _unitRepo.Setup(r => r.FindByIdAsync(unit.Id, It.IsAny<CancellationToken>())).ReturnsAsync(unit);

        var addHandler = new AddProductToUnitHandler(_unitRepo.Object, _productRepo.Object, _commitChanges.Object);
        Assert.IsTrue((await addHandler.Handle(new AddProductToCommand(3, unit.Id, "u2"), CancellationToken.None)).IsSuccess);
        Assert.HasCount(1, unit.Products);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        Assert.AreEqual(ResultStatus.NotFound, (await addHandler.Handle(new AddProductToCommand(99, unit.Id, "u2"), CancellationToken.None)).Status);
        Assert.AreEqual(ResultStatus.NotFound, (await addHandler.Handle(new AddProductToCommand(3, Guid.NewGuid(), "u2"), CancellationToken.None)).Status);

        var removeHandler = new RemoveProductToUnitHandler(_unitRepo.Object, _productRepo.Object, _commitChanges.Object);
        Assert.AreEqual(ResultStatus.NotFound, (await removeHandler.Handle(new RemoveProductToUnitCommand(99, unit.Id, "u2"), CancellationToken.None)).Status);
        Assert.AreEqual(ResultStatus.NotFound, (await removeHandler.Handle(new RemoveProductToUnitCommand(3, Guid.NewGuid(), "u2"), CancellationToken.None)).Status);
    }

    [TestMethod]
    public async Task UnitOfMeasurementQueryHandlers_ShouldReturnExpectedResults()
    {
        var unit = UnitOfMeasurementTestData.CreateUnit("Liter", "L");
        _unitRepo.Setup(r => r.UnitsOfMeasurement(It.IsAny<CancellationToken>())).ReturnsAsync([unit]);
        _unitRepo.Setup(r => r.FindByIdAsync(unit.Id, It.IsAny<CancellationToken>())).ReturnsAsync(unit);
        _unitRepo.Setup(r => r.FindByNameAsync("Liter", It.IsAny<CancellationToken>())).ReturnsAsync(unit);

        var all = await new GetAllUnitsHandler(_unitRepo.Object).Handle(new GetAllUnitsQuery(), CancellationToken.None);
        Assert.HasCount(1, all);

        var byId = await new GetUnitByIdHandler(_unitRepo.Object).Handle(new GetUnitByIdQuery(unit.Id), CancellationToken.None);
        Assert.IsTrue(byId.IsSuccess);
        Assert.AreEqual("Liter", byId.Value.Name);
        Assert.AreEqual(ResultStatus.NotFound, (await new GetUnitByIdHandler(_unitRepo.Object).Handle(new GetUnitByIdQuery(Guid.NewGuid()), CancellationToken.None)).Status);

        var byName = await new GetUnitByTitlehandler(_unitRepo.Object).Handle(new GetUnitByTitleQuery("Liter"), CancellationToken.None);
        Assert.IsTrue(byName.IsSuccess);
        Assert.AreEqual("L", byName.Value.Symbol);
        Assert.AreEqual(ResultStatus.NotFound, (await new GetUnitByTitlehandler(_unitRepo.Object).Handle(new GetUnitByTitleQuery("Missing"), CancellationToken.None)).Status);
    }
}
