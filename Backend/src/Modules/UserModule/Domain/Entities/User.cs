using Microsoft.AspNetCore.Identity;
namespace UserModule.Domain.Entities;

public class User : IdentityUser
{
    DateTime? Date_Of_Birth { get; set; }
}
