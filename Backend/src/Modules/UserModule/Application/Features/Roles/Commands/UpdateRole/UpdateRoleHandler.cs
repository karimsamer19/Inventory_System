using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.DTOs.RoleDTOs.Commands;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Domain.Entities;
namespace UserModule.Application.Features.Roles.Commands.UpdateRole;

public class UpdateRoleHandler(IRoleRepository RoleRepository, IRoleCommandRepository roleCommandRepository)
{
    public async Task<OpreationResult> Handle(UpdateRoleCommand command, CancellationToken cancellationToken)
    {
        UpdateRoleDto dto = command.dto;
        Role? role = await RoleRepository.GetAsync(dto.Id);

        if (role == null)
            return OpreationResult.Failure(EnOpreationResults.NotFound, ["Role is Not Found"]);

        role.UpdateTitle(dto.Title);
        role.UpdateDescription(dto.Description);

        return await roleCommandRepository.UpdateAsync(role, cancellationToken);
    }

}
