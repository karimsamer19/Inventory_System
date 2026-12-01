using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Users.Commands.DeleteUser;

public record class DeleteUserCommand(string userId);
