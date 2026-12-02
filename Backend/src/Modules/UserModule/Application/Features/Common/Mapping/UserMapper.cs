
using UserModule.Application.DTOs.UserDTOs.Queries;
using UserModule.Application.DTOs.UserDTOs.Requests;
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
            user.Role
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
}
