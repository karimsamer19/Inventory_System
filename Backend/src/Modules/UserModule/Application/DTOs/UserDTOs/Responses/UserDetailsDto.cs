namespace UserModule.Application.DTOs.UserDTOs.Responses;

public record UserDetailsDto(
    Guid Id,
    string UserName,
    string Email,
    string FirstName,
    string LastName,
    string PhoneNumber,
    bool IsActive,
    IReadOnlyList<string> Roles
);