namespace UserModule.Application.DTOs.UserDTOs.Commands;

using UserModule.Domain.Entities;

public record UpdateUserDto(
    string? FirstName,
    string? LastName,
    DateOnly? DateOfBirth,
    Address? Address
);