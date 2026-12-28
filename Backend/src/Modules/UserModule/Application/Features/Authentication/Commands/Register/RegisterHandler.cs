using Ardalis.Result;
using FluentValidation;
using Mediator;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Mapping;
using UserModule.Application.Interfaces.Identity;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Authentication.Commands.Register;

public class RegisterHandler(
    IIdentityService identityService,
    IRoleRepository roleRepository,
    IValidator<RegisterCommand> validator) : IRequestHandler<RegisterCommand, Result>
{
    public async ValueTask<Result> Handle(
        RegisterCommand command,
        CancellationToken cancellationToken)
    {
        var dto = command.Dto;

        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            return Result.Invalid(
                validationResult.Errors.Select(e => new ValidationError(e.PropertyName, e.ErrorMessage)).ToList());

        Role? defaultRole = await roleRepository.FindDefaultRole(cancellationToken);

        if (defaultRole == null)
            return Result.NotFound("Default Role Not Found");

        User user = UserMapper.ToUserEntity(dto, defaultRole.Id);

        var opResult = await identityService.CreateAsync(user, dto.Password, cancellationToken);
        return opResult.Status == EnOpreationResults.Success
            ? Result.Success()
            : Result.Error(new ErrorList(opResult.Errors));
    }
}
