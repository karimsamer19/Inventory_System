using UserModule.Application.DTOs.UserDTOs.Requests;

namespace UserModule.Application.Features.Users.Commands.UpdateUser;

public record UpdateUserCommand(string UserId, UpdateUserDto UpdateUserDto);