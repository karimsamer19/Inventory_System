using System;
using FluentValidation;
using UserModule.Application.DTOs.PermissionDTOs.Commands;

namespace UserModule.Application.Features.Permissions.Commands.CreatePermission;

public class CreatePermissionsValidator : AbstractValidator<CreatePermissionDto>
{
    public CreatePermissionsValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(250);
    }
}