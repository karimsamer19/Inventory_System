using UserModule.Domain.Entities;

namespace UserModule.Application.DTOs.Authentication.Commands.Register;

public record RegisterUserDto(
    string FirstName,
    string LastName,
    string Email,
    string UserName,
    string Password,
    string ConfirmPassword,
    DateOnly? Birthday,
    Address? Address
);
