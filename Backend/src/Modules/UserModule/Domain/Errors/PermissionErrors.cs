using System;
using System.Data.Common;

namespace UserModule.Domain.Errors;

public class PermissionErrors
{
    public static DomainException InvalidId(Guid id) =>
            new($"Role ID cannot be empty. {id}");

    public static DomainException PermissionNotAssigned() => new(
        "This permission is not assigned to the role.");
    public static DomainException PermissionAlreadyAssigned() => new(
       "This permission is already assigned to the role.");
}
