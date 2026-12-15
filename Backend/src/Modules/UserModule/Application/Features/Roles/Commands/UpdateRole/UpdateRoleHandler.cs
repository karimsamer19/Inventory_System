using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.DTOs.RoleDTOs.Commands;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Roles.Commands.UpdateRole;

public class UpdateRoleHandler(IRoleRepository roleRepository, ICommitChanges commitChanges)
{
    public async Task<OpreationResult> Handle(Guid roleId, UpdateRoleCommand command, CancellationToken cancellationToken)
    {
        UpdateRoleDto dto = command.dto;
        Role? role = await roleRepository.GetAsync(roleId);

        if (role == null)
            return OpreationResult.Failure(EnOpreationResults.NotFound, ["Role is Not Found"]);

        role.UpdateTitle(dto.Title);
        role.UpdateDescription(dto.Description);

        var result = await commitChanges.SaveChangesAsync(cancellationToken);

        return OpreationResult.ReturnResult(result);
    }
}