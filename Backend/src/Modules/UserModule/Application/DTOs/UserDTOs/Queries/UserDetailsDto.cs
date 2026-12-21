using UserModule.Application.DTOs.RoleDTOs.Queries;
using UserModule.Domain.Entities;

namespace UserModule.Application.DTOs.UserDTOs.Queries;

public record UserDetailsDto(
    string Id,
    string UserName,
    string Email,
    string FirstName,
    string LastName,
    string PhoneNumber,
    string Status,
    GetRoleDto Roles
) : UserResponseDto(
    Id,
    UserName,
    Email,
    FirstName,
    LastName,
    PhoneNumber,
    Status
);