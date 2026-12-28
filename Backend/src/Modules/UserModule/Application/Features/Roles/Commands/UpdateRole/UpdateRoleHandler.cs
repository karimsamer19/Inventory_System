using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.RoleDTOs.Commands;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Roles.Commands.UpdateRole;

public class UpdateRoleHandler(
    IRoleRepository roleRepository,
    ICommitChanges commitChanges) : IRequestHandler<UpdateRoleCommand, Result>
{
    public async ValueTask<Result> Handle(UpdateRoleCommand command, CancellationToken cancellationToken)
    {
        UpdateRoleDto dto = command.dto;
        Role? role = await roleRepository.GetAsync(command.RoleId, cancellationToken);

        if (role == null)
            return Result.NotFound("Role is Not Found");

        role.UpdateTitle(dto.Title);
        role.UpdateDescription(dto.Description);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
