using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
namespace UserModule.Domain.Entities;

public class User : IdentityUser
{
    public DateOnly? Date_Of_Birth { get; private set; }
    public DateTime Created_At { get; private set; }
    // Category
    public Guid CategoryId { get; private set; }
    [ForeignKey(nameof(CategoryId))]
    // Role
    public Guid RoleId { get; private set; }
    [ForeignKey(nameof(RoleId))]
    public Role Role { get; private set; }
    public Address? Address { get; private set; }


    protected User(){}


    public User(Guid categoryId, Guid roleId, DateOnly? birthday, Address? address)
    {
        if (birthday != null)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            if (birthday > today.AddYears(-18))
                throw new ArgumentException("Invalid Date");
        }

        if (address != null)
            Address = address;

        if (roleId != Guid.Empty)
            RoleId = roleId;

        if (categoryId == Guid.Empty)
            throw new ArgumentException("Invalid Category ID.");


        Created_At = DateTime.UtcNow;
        Date_Of_Birth = birthday;
        CategoryId = categoryId;
    }
}
