using System.ComponentModel.DataAnnotations.Schema;
using UserModule.Domain.Errors;

namespace UserModule.Domain.Entities;

public class RefreshToken
{
    public Guid Id { get; private set; }
    public string TokenHash { get; private set; } = null!;
    public string UserId { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    public Guid? ReplacedByTokenId { get; private set; }
    public RefreshToken? ReplacedByToken { get; private set; }
    protected RefreshToken() { }

    public RefreshToken(string tokenHash, string userId, DateTime expiresAt)
    {
        if (string.IsNullOrWhiteSpace(tokenHash))
            throw RefreshTokenErrors.InvalidTokenHash();

        if (string.IsNullOrWhiteSpace(userId))
            throw RefreshTokenErrors.InvalidUserId();

        if (expiresAt <= DateTime.UtcNow)
            throw RefreshTokenErrors.InvalidExpirationDate();

        Id = Guid.NewGuid();
        TokenHash = tokenHash;
        UserId = userId;
        CreatedAt = DateTime.UtcNow;
        ExpiresAt = expiresAt;
    }

    public bool IsRevoked => RevokedAt.HasValue;
    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
    public bool IsActive => !IsRevoked && !IsExpired;

    public void Revoke()
    {
        if (IsRevoked)
            throw RefreshTokenErrors.AlreadyRevoked();

        RevokedAt = DateTime.UtcNow;
    }
    public void ReplaceWith(RefreshToken replacement)
    {
        ArgumentNullException.ThrowIfNull(replacement);

        if (!IsActive)
            throw RefreshTokenErrors.InactiveToken();
        if (replacement.Id == Id)
            throw RefreshTokenErrors.CannotReplaceItself();
        if (!replacement.IsActive)
            throw RefreshTokenErrors.InactiveReplacement();
        if (replacement.UserId != UserId)
            throw RefreshTokenErrors.DifferentUser();

        Revoke();

        ReplacedByTokenId = replacement.Id;
        ReplacedByToken = replacement;
    }
}
