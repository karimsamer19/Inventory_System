namespace UserModule.Application.DTOs.UserDTOs.Requests;

public record CreateUserDto(
    string UserName,
    string Email,
    string Password,
    string FirstName,
    string LastName
);