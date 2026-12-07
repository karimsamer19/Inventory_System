using FluentValidation;
using UserModule.Application.Common.Errors;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.DTOs.Authentication.Commands.Register;
using UserModule.Application.Features.Common.Mapping;
using UserModule.Application.Interfaces.Identity;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Authentication.Commands.Register;

public class RegisterHandler(IIdentityService identityService, IRoleRepository roleRepository, IValidator<RegisterCommand> validator)
{
    public async Task<OpreationResult> Handle(RegisterCommand command, CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;

        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        // Validate Command
        if (!validationResult.IsValid)
            return ShowErrors.Show(validationResult);

        // Find Role
        Role? defaultRole = await roleRepository.FindDefaultRole(cancellationToken);

        if (defaultRole == null)
            return OpreationResult.Failure(EnOpreationResults.NotFound, ["Default Role Not Found"]);

        // Dto to User
        User user = UserMapper.ToUserEntity(dto, defaultRole.Id);

        // Create User & Return Result
        return await identityService.CreateAsync(user, dto.Password, cancellationToken);
    }
}
