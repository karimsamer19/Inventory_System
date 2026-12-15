using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.Features.Common.Mapping;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Roles.Commands.CreateRole;

public class CreateRoleHandler(IRoleCommandRepository repository, ICommitChanges commitChanges)
{
    public async Task<OpreationResult> Handle(CreateRoleCommand command, CancellationToken cancellationToken)
    {
        Role role = RoleMapper.ToRole(command.Dto);

        repository.Add(role);

        var result = await commitChanges.SaveChangesAsync(cancellationToken);

        return OpreationResult.ReturnResult(result);
    }
}