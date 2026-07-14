using MovieManagement.Domain.Common;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace MovieManagement.Domain.Token;

public sealed class RefreshToken : Entity
{

    private RefreshToken()
    {

    }
    private RefreshToken(string userId, DateTime expiresAtUtc, string tokenHash, string ipAddress, string deviceName)
    {
        TokenHash = tokenHash;
        UserId = userId;
        IpAddress = ipAddress;
        ExpiresAtUtc = expiresAtUtc;
        DeviceName = deviceName;
    }
    public string UserId { get; private set; } = default!;

    public string TokenHash { get; private set; } = default!;

    public string IpAddress { get; private set; } = default!;
    public string DeviceName { get; private set; } = default!;
    // When this token is rotated, we record the token that replaced it.
    public string? ReplacedByToken { get; set; }
    public DateTime ExpiresAtUtc { get; private set; }

    public DateTime? RevokedAtUtc { get; private set; }

    public bool IsActive => RevokedAtUtc is null && DateTime.UtcNow < ExpiresAtUtc;

    public void Revoke()
    {
        RevokedAtUtc = DateTime.UtcNow;
    }

    public static RefreshToken Create(string tokenHash, DateTime expiresAtUtc, string userId, string ipAddress, string deviceName)
    {
        if (string.IsNullOrEmpty(tokenHash))
        {
            throw new DomainException("Token hash cannot be null or empty.");
        }

        if (string.IsNullOrEmpty(userId))
        {
            throw new DomainException("UserId cannot be null or empty.");
        }


        return new RefreshToken(userId, expiresAtUtc, tokenHash, ipAddress,deviceName);
    }
}
