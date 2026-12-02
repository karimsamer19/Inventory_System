using System;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.Features.Common.Mapping;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Permissions.Commands.CreatePermission;


public class CreatePermissionHandler(IPermissionCommandRepository Repository)
{
    public async Task<OpreationResult> Handle(CreatePermissionCommand Command, CancellationToken cancellationToken)
    {
        Permission permission = PermissionMapper.ToPermission(Command.dto);
        return await Repository.CreateAsync(permission, cancellationToken);
    }
}
