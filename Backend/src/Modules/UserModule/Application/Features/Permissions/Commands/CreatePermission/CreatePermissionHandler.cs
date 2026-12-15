using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.Features.Common.Mapping;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Permissions.Commands.CreatePermission;

public class CreatePermissionHandler(IPermissionCommandRepository repository, ICommitChanges commitChanges)
{
    public async Task<OpreationResult> Handle(CreatePermissionCommand command, CancellationToken cancellationToken)
    {
        Permission permission = PermissionMapper.ToPermission(command.dto);
        repository.Add(permission);

        var result = await commitChanges.SaveChangesAsync(cancellationToken);
        return OpreationResult.ReturnResult(result);
    }
}