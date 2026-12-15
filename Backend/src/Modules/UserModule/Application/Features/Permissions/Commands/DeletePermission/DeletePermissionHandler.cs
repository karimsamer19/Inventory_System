using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Permissions.Commands.DeletePermission;

public class DeletePermissionHandler(
    IPermissionRepository repository, IPermissionCommandRepository commandRepository, ICommitChanges commitChanges)
{
    public async Task<OpreationResult> Handle(DeletePermissionCommand command, CancellationToken cancellationToken)
    {
        Permission? permission = await repository.GetAsync(command.id);

        if (permission == null)
            return OpreationResult.Failure(EnOpreationResults.NotFound, ["Permission Not Found"]);

        commandRepository.Remove(permission);

        var result = await commitChanges.SaveChangesAsync(cancellationToken);

        return OpreationResult.ReturnResult(result);
    }
}