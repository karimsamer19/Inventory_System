using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Roles.Commands.DeleteRole;

public class DeleteRoleHandler(IRoleRepository repository, IRoleCommandRepository commandRepository, ICommitChanges commitChanges)
{
    public async Task<OpreationResult> Handle(DeleteRoleCommand command, CancellationToken cancellationToken)
    {
        Role? role = await repository.GetAsync(command.roleId);
        if (role == null)
            return OpreationResult.Failure(EnOpreationResults.NotFound, ["Role Not Found"]);

        commandRepository.Remove(role);

        var result = await commitChanges.SaveChangesAsync(cancellationToken);

        return OpreationResult.ReturnResult(result);
    }
}