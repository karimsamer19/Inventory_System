using System;

namespace UserModule.Domain.Errors;

public static class RefreshTokenErrors
{
    public static DomainException AlreadyRevoked() =>
     new("Refresh token is already revoked.");

    public static DomainException InactiveToken() =>
        new("Cannot replace an inactive refresh token.");

    public static DomainException CannotReplaceItself() =>
        new("A refresh token cannot replace itself.");

    public static DomainException InactiveReplacement() =>
        new("Replacement token must be active.");

    public static DomainException DifferentUser() =>
        new("Replacement token must belong to the same user.");


    public static DomainException InvalidTokenHash() =>
        new("Refresh token hash cannot be empty.");

    public static DomainException InvalidUserId() =>
        new("Refresh token must be associated with a valid user.");

    public static DomainException InvalidExpirationDate() =>
        new("Refresh token expiration date must be in the future.");
}
