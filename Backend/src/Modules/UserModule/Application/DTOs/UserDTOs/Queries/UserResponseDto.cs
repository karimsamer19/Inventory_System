namespace UserModule.Application.DTOs.UserDTOs.Queries;

public record UserResponseDto(
    string Id,
    string UserName,
    string Email,
    string FirstName,
    string LastName,
    string PhoneNumber,
    string Status
);