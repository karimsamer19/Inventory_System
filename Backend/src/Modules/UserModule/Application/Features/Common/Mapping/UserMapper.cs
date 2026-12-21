
using UserModule.Application.DTOs.Authentication.Commands.Register;
using UserModule.Application.DTOs.Authentication.Tokens;
using UserModule.Application.DTOs.UserDTOs.Queries;
using UserModule.Application.DTOs.UserDTOs.Commands;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Common.Mapping;

public static class UserMapper
{
    public static UserDetailsDto ToDetailsDto(User user)
    {
        return new UserDetailsDto(
            user.Id,
            user.UserName!,
            user.Email!,
            user.FirstName,
            user.LastName,
            user.PhoneNumber!,
            user.StatusString(),
            RoleMapper.ToRoleDto(user.Role)
        );
    }

    public static IReadOnlyList<UserDetailsDto> ToDetailsDtoList(
        IEnumerable<User> users)
    {
        return users.Select(ToDetailsDto).ToList();
    }

    public static UserResponseDto ToResponseDto(User user)
    {
        return new UserResponseDto(
            user.Id,
            user.UserName!,
            user.Email!,
            user.FirstName,
            user.LastName,
            user.PhoneNumber!,
            user.StatusString()
        );
    }

    public static IReadOnlyList<UserResponseDto> ToResponseDtoList(
        IEnumerable<User> users)
    {
        return users.Select(ToResponseDto).ToList();
    }
    public static User ToUserEntity(CreateUserDto createUserDto)
    {
        return new User(
            createUserDto.RoleId, createUserDto.FirstName,
            createUserDto.LastName, createUserDto.Email, createUserDto.UserName, createUserDto.Birthday, createUserDto.Address);
    }
    public static User ToUserEntity(RegisterUserDto registerUserDto, Guid DefaultRoleId)
    {
        return new User(
            DefaultRoleId, registerUserDto.FirstName,
            registerUserDto.LastName, registerUserDto.Email, registerUserDto.UserName, registerUserDto.Birthday, registerUserDto.Address);
    }
    public static AccessTokenUserDto ToAccessTokenUserDto(User user)
    {
        var permissions = user.Role.IsActive
            ? user.Role.RolePermissions
                .Select(rp => rp.Permission.Title)
                .ToList()
            : [];

        return new AccessTokenUserDto(user.Id, user.Email, user.FirstName, user.LastName, user.Role.Title, permissions);
    }
}
