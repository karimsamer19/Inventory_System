using WarehouseModule.Domain.Errors;
using WarehouseModule.Domain.ValueObjects;

namespace WarehouseModuleTests.UnitTests.Domain.ValueObjects;

[TestClass]
public class AddressTests
{
    [TestMethod]
    public void Constructor_ShouldCreateAddress_AndTrimValues()
    {
        var address = new Address("  123 Main St  ", "  Cairo  ", "  Cairo  ", "  Egypt  ", "  11511  ");

        Assert.AreEqual("123 Main St", address.Street);
        Assert.AreEqual("Cairo", address.City);
        Assert.AreEqual("Cairo", address.State);
        Assert.AreEqual("Egypt", address.Country);
        Assert.AreEqual("11511", address.PostalCode);
        Assert.AreEqual("123 Main St, Cairo, Cairo, Egypt 11511", address.ToString());
    }

    [TestMethod]
    [DataRow("", "Cairo", "Cairo", "Egypt", "11511")]
    [DataRow("123 Main St", "", "Cairo", "Egypt", "11511")]
    [DataRow("123 Main St", "Cairo", "", "Egypt", "11511")]
    [DataRow("123 Main St", "Cairo", "Cairo", "", "11511")]
    [DataRow("123 Main St", "Cairo", "Cairo", "Egypt", "")]
    public void Constructor_ShouldThrow_WhenAnyFieldIsInvalid(
        string street, string city, string state, string country, string postalCode)
    {
        Assert.Throws<DomainException>(() => new Address(street, city, state, country, postalCode));
    }
}
