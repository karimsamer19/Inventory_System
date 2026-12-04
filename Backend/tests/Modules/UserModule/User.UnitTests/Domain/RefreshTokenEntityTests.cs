using UserModule.Domain.Entities;
using UserModule.Domain.Errors;

namespace Tests.Modules.UserModule.UnitTests.Domain.Entities;

[TestClass]
public class RefreshTokenTests
{
    private const string UserId = "user-1";

    // ---------- Constructor ----------

    [TestMethod]
    public void Constructor_ValidData_SetsProperties()
    {
        var expiresAt = DateTime.UtcNow.AddDays(7);
        var before = DateTime.UtcNow;

        var token = new RefreshToken("hash", UserId, expiresAt);

        var after = DateTime.UtcNow;

        Assert.AreNotEqual(Guid.Empty, token.Id);
        Assert.AreEqual("hash", token.TokenHash);
        Assert.AreEqual(UserId, token.UserId);
        Assert.AreEqual(expiresAt, token.ExpiresAt);
        Assert.IsTrue(token.CreatedAt >= before && token.CreatedAt <= after);
        Assert.IsNull(token.RevokedAt);
        Assert.IsNull(token.ReplacedByTokenId);
        Assert.IsNull(token.ReplacedByToken);
        Assert.IsFalse(token.IsRevoked);
        Assert.IsFalse(token.IsExpired);
        Assert.IsTrue(token.IsActive);
    }

    [TestMethod]
    public void Constructor_CalledTwice_GeneratesDifferentIds()
    {
        Assert.AreNotEqual(CreateToken().Id, CreateToken().Id);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public void Constructor_InvalidTokenHash_Throws(string? tokenHash)
    {
        AssertDomainError(
            RefreshTokenErrors.InvalidTokenHash(),
            () => _ = new RefreshToken(tokenHash!, UserId, DateTime.UtcNow.AddDays(1)));
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public void Constructor_InvalidUserId_Throws(string? userId)
    {
        AssertDomainError(
            RefreshTokenErrors.InvalidUserId(),
            () => _ = new RefreshToken("hash", userId!, DateTime.UtcNow.AddDays(1)));
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    [DataRow(-3600)]
    public void Constructor_ExpirationNotInFuture_Throws(int secondsFromNow)
    {
        AssertDomainError(
            RefreshTokenErrors.InvalidExpirationDate(),
            () => _ = new RefreshToken("hash", UserId, DateTime.UtcNow.AddSeconds(secondsFromNow)));
    }

    // ---------- State ----------

    [TestMethod]
    public void ExpiredToken_IsExpiredAndNotActive()
    {
        var token = CreateExpiredToken();

        Assert.IsTrue(token.IsExpired);
        Assert.IsFalse(token.IsRevoked);
        Assert.IsFalse(token.IsActive);
    }

    // ---------- Revoke ----------

    [TestMethod]
    public void Revoke_ActiveToken_RevokesIt()
    {
        var token = CreateToken();
        var before = DateTime.UtcNow;

        token.Revoke();

        var after = DateTime.UtcNow;

        Assert.IsNotNull(token.RevokedAt);
        Assert.IsTrue(token.RevokedAt >= before && token.RevokedAt <= after);
        Assert.IsTrue(token.IsRevoked);
        Assert.IsFalse(token.IsActive);
    }

    [TestMethod]
    public void Revoke_AlreadyRevoked_ThrowsAndKeepsOriginalDate()
    {
        var token = CreateToken();
        token.Revoke();
        var revokedAt = token.RevokedAt;

        AssertDomainError(RefreshTokenErrors.AlreadyRevoked(), token.Revoke);
        Assert.AreEqual(revokedAt, token.RevokedAt);
    }

    [TestMethod]
    public void Revoke_ExpiredToken_RevokesIt()
    {
        var token = CreateExpiredToken();

        token.Revoke();

        Assert.IsTrue(token.IsRevoked);
    }

    // ---------- ReplaceWith ----------

    [TestMethod]
    public void ReplaceWith_ValidReplacement_RevokesAndLinks()
    {
        var token = CreateToken();
        var replacement = CreateToken();

        token.ReplaceWith(replacement);

        Assert.IsTrue(token.IsRevoked);
        Assert.IsFalse(token.IsActive);
        Assert.AreEqual(replacement.Id, token.ReplacedByTokenId);
        Assert.AreSame(replacement, token.ReplacedByToken);
        Assert.IsTrue(replacement.IsActive);
    }

    [TestMethod]
    public void ReplaceWith_Null_ThrowsArgumentNullException()
    {
        var token = CreateToken();

        Assert.ThrowsExactly<ArgumentNullException>(() => token.ReplaceWith(null!));
        AssertNotReplaced(token);
        Assert.IsTrue(token.IsActive);
    }

    [TestMethod]
    public void ReplaceWith_RevokedToken_ThrowsInactiveToken()
    {
        var token = CreateToken();
        token.Revoke();
        var revokedAt = token.RevokedAt;

        AssertDomainError(
            RefreshTokenErrors.InactiveToken(),
            () => token.ReplaceWith(CreateToken()));
        AssertNotReplaced(token);
        Assert.AreEqual(revokedAt, token.RevokedAt);
    }

    [TestMethod]
    public void ReplaceWith_ExpiredToken_ThrowsInactiveToken()
    {
        var token = CreateExpiredToken();

        AssertDomainError(
            RefreshTokenErrors.InactiveToken(),
            () => token.ReplaceWith(CreateToken()));
        AssertNotReplaced(token);
        Assert.IsFalse(token.IsRevoked);
    }

    [TestMethod]
    public void ReplaceWith_Itself_ThrowsCannotReplaceItself()
    {
        var token = CreateToken();

        AssertDomainError(
            RefreshTokenErrors.CannotReplaceItself(),
            () => token.ReplaceWith(token));
        AssertNotReplaced(token);
        Assert.IsTrue(token.IsActive);
    }

    [TestMethod]
    public void ReplaceWith_RevokedReplacement_Throws()
    {
        var token = CreateToken();
        var replacement = CreateToken();
        replacement.Revoke();

        AssertDomainError(
            RefreshTokenErrors.InactiveReplacement(),
            () => token.ReplaceWith(replacement));
        AssertNotReplaced(token);
        Assert.IsTrue(token.IsActive);
    }

    [TestMethod]
    public void ReplaceWith_ExpiredReplacement_Throws()
    {
        var token = CreateToken();
        var replacement = CreateExpiredToken();

        AssertDomainError(
            RefreshTokenErrors.InactiveReplacement(),
            () => token.ReplaceWith(replacement));
        AssertNotReplaced(token);
        Assert.IsTrue(token.IsActive);
    }

    [TestMethod]
    public void ReplaceWith_DifferentUser_Throws()
    {
        var token = CreateToken();
        var replacement = CreateToken("user-2");

        AssertDomainError(
            RefreshTokenErrors.DifferentUser(),
            () => token.ReplaceWith(replacement));
        AssertNotReplaced(token);
        Assert.IsTrue(token.IsActive);
    }

    // ---------- Helpers ----------

    private static RefreshToken CreateToken(string userId = UserId) =>
        new("hash", userId, DateTime.UtcNow.AddDays(7));

    // The constructor rejects past dates, so set ExpiresAt through reflection
    // instead of making the test sleep.
    private static RefreshToken CreateExpiredToken()
    {
        var token = CreateToken();

        typeof(RefreshToken)
            .GetProperty(nameof(RefreshToken.ExpiresAt))!
            .SetValue(token, DateTime.UtcNow.AddMinutes(-1));

        return token;
    }

    private static void AssertDomainError(DomainException expected, Action action)
    {
        var actual = Assert.ThrowsExactly<DomainException>(action);

        Assert.AreEqual(expected.Message, actual.Message);
    }

    private static void AssertNotReplaced(RefreshToken token)
    {
        Assert.IsNull(token.ReplacedByTokenId);
        Assert.IsNull(token.ReplacedByToken);
    }
}