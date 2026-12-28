using Ardalis.Result;
using Mediator;
using UserModule.Application.Common.Mapping;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Roles.Commands.CreateRole;

public class CreateRoleHandler(
    IRoleCommandRepository repository,
    ICommitChanges commitChanges) : IRequestHandler<CreateRoleCommand, Result>
{
    public async ValueTask<Result> Handle(CreateRoleCommand command, CancellationToken cancellationToken)
    {
        Role role = RoleMapper.ToRole(command.Dto);
        repository.Add(role);
        var saved = await commitChanges.SaveChangesAsync(cancellationToken);

        return saved > 0
            ? Result.Success()
            : Result.Error("Failed to create role.");
    }
}
