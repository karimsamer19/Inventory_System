using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Roles.Commands.DeleteRole;

public class DeleteRoleHandler(IRoleRepository repository, IRoleCommandRepository commandRepository)
{
    public async Task<OpreationResult> Handle(DeleteRoleCommand command, CancellationToken cancellationToken)
    {
        Role? role = await repository.GetAsync(command.roleId);
        if (role == null)
            return OpreationResult.Failure(EnOpreationResults.Failed, ["Role Not Found"]);

        return await commandRepository.DeleteAsync(role, cancellationToken);
    }
}
