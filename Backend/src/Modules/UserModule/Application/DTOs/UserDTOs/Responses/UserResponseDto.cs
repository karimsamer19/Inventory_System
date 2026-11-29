namespace UserModule.Application.DTOs.UserDTOs.Responses;
public record UserResponseDto(
    Guid Id,
    string UserName,
    string Email,
    string FirstName,
    string LastName,
    string PhoneNumber,
    bool IsActive
);