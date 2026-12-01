using UserModule.Application.DTOs.UserDTOs.Requests;

namespace UserModule.Application.Features.Users.Commands.CreateUser;

public record CreateUserCommand(CreateUserDto CreateUserRequestDto, string Password);