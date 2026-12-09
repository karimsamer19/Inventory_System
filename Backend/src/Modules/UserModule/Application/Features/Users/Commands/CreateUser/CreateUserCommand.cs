using UserModule.Application.DTOs.UserDTOs.Commands;

namespace UserModule.Application.Features.Users.Commands.CreateUser;

public record CreateUserCommand(CreateUserDto CreateUserRequestDto, string Password);