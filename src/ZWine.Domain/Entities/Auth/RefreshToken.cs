
using ZWine.Domain.Common.Entities;
using ZWine.Domain.Common.Results;
using ZWine.Domain.Entities.Users;

namespace ZWine.Domain.Entities.Auth;
public class RefreshToken : Entity<int>
{
    public string Token { get; private set; } = string.Empty;
    public DateTime Expires { get; private set; }
    public DateTime Created { get; private set; } = DateTime.UtcNow;
    public DateTime? Revoked { get; private set; } = null; // If null, it's active
    
    // Relationship with user (many to one)
    public int UserId { get; private set; }
    public User User { get; private set; } = null!;

    public RefreshToken() { }
    private RefreshToken(string token,
        DateTime expires,
        int userId
    )
    {
        Token = token;    
        Expires = expires;    
        UserId = userId;    
    }

    public static Result<RefreshToken> Create(string token,
        DateTime expires,
        int userId
    )
    {
        if(expires <= DateTime.UtcNow) 
            return Result<RefreshToken>.Failure(Errors.Invalid("Can't create an expired refresh token"));

        return Result<RefreshToken>.Success(new RefreshToken(
            token, expires, userId
        ));
    }

    public void Revoke() => Revoked = DateTime.UtcNow;

    // Helper properties
    public bool IsExpired => DateTime.UtcNow >= Expires;
    public bool IsRevoked => Revoked != null;
    public bool IsActive => !IsRevoked && !IsExpired;
}