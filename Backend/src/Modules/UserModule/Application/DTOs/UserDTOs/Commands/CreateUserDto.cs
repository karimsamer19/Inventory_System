using UserModule.Domain.Entities;

namespace UserModule.Application.DTOs.UserDTOs.Requests;

public record CreateUserDto(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string UserName,
    Guid RoleId,
    DateOnly? Birthday,
    Address? Address
);