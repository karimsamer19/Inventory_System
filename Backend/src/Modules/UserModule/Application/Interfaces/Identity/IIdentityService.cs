using System;
using Microsoft.AspNetCore.Identity;
using UserModule.Application.Common.Results;
using UserModule.Domain.Entities;

namespace UserModule.Application.Interfaces.Identity;

public interface IIdentityService
{
    Task<IdentityOperationResult> CreateAsync(User user, string password);
    Task<IdentityOperationResult> UpdateAsync(User user);
    Task<IdentityOperationResult> DeleteAsync(User user);
}
