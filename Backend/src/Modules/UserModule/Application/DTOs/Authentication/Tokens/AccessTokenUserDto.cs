namespace UserModule.Application.DTOs.Authentication.Tokens;

public sealed record AccessTokenUserDto(
    string UserId,
    string Email,
    string FirstName,
    string LastName,
    string Role,
    IReadOnlyCollection<string> Permissions
);