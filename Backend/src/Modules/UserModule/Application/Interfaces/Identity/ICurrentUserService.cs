using System;

namespace UserModule.Application.Interfaces.Identity;

public interface ICurrentUserService
{
    string? UserId { get; }
    bool IsAuthenticated { get; }
}