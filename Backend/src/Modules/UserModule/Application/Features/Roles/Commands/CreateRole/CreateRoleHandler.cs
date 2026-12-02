using System;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.Features.Common.Mapping;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Roles.Commands.CreateRole;

public class CreateRoleHandler(IRoleCommandRepository Repository)
{
    public async Task<OpreationResult> Handle(CreateRoleCommand Command, CancellationToken cancellationToken)
    {
        Role role = RoleMapper.ToRole(Command.dto);
        return await Repository.CreateAsync(role, cancellationToken);
    }
}
