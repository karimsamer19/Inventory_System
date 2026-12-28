using Ardalis.Result;
using Mediator;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Roles.Commands.DeleteRole;

public class DeleteRoleHandler(
    IRoleRepository repository,
    IRoleCommandRepository commandRepository,
    ICommitChanges commitChanges) : IRequestHandler<DeleteRoleCommand, Result>
{
    public async ValueTask<Result> Handle(DeleteRoleCommand command, CancellationToken cancellationToken)
    {
        Role? role = await repository.GetAsync(command.roleId, cancellationToken);
        if (role == null)
            return Result.NotFound("Role Not Found");

        commandRepository.Remove(role);
        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
