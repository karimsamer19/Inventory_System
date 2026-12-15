using FluentValidation;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.DTOs.PermissionDTOs.Commands;
using UserModule.Application.Features.Common.Mapping;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

namespace UserModule.Application.Features.Permissions.Commands.CreatePermissions;

public class CreatePermissionsHandler(
    IPermissionCommandRepository repository, ICommitChanges commitChanges, IValidator<CreatePermissionDto> validator)
{
    public async Task<OpreationResult> Handle(CreatePermissionsCommand command, CancellationToken cancellationToken)
    {
        var dtos = command.Dtos;
        var errors = new List<string>();

        foreach (var dto in command.Dtos)
        {
            var validationResult = await validator.ValidateAsync(dto, cancellationToken);

            if (!validationResult.IsValid)
            {
                errors.AddRange(validationResult.Errors.Select(e => $"{dto.Title}: {e.ErrorMessage}"));
            }
        }

        if (errors.Count > 0)
            return OpreationResult.Failure(EnOpreationResults.Failed, errors);

        foreach (var dto in command.Dtos)
        {
            var permission = PermissionMapper.ToPermission(dto);
            repository.Add(permission);
        }
        var result = await commitChanges.SaveChangesAsync(cancellationToken);
        return OpreationResult.ReturnResult(result);
    }
}