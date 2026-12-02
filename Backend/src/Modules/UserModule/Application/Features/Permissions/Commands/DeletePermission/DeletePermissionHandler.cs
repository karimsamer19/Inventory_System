using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Permissions.Commands.DeletePermission;

public class DeletePermissionHandler(IPermissionRepository repository,IPermissionCommandRepository commandRepository)
{
    public async Task<OpreationResult> Handle(DeletePermissionCommand command, CancellationToken cancellationToken)
    {
        Permission? permission = await repository.GetAsync(command.id);
        if (permission == null)
            return OpreationResult.Failure(EnOpreationResults.Failed, ["Permission Not Found"]);

        return await commandRepository.DeleteAsync(permission, cancellationToken);
    }
}
