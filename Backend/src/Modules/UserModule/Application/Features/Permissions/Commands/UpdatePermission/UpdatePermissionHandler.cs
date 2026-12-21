using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.DTOs.PermissionDTOs.Commands;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Permissions.Commands.UpdatePermission;

public class UpdatePermissionHandler(IPermissionRepository repository, ICommitChanges commitChanges)
{
    public async Task<OpreationResult> Handle(Guid roleId, UpdatePermissionCommand command, CancellationToken cancellationToken)
    {
        Permission? permission = await repository.GetAsync(roleId, cancellationToken);

        if (permission == null)
            return OpreationResult.Failure(EnOpreationResults.NotFound, ["Permission Not Found"]);

        UpdatePermissionDto dto = command.dto;

        permission.UpdateDescription(dto.Description);
        permission.UpdateTitle(dto.Title);

        var result = await commitChanges.SaveChangesAsync(cancellationToken);

        return OpreationResult.ReturnResult(result);
    }
}