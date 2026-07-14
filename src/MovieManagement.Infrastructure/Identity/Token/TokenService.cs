using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MovieManagement.Application.Authentication.Token;
using MovieManagement.Application.Common;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace MovieManagement.Ifrastrstructure.Identity.Token;

/// <summary>
/// Only responsible for issuing JWT and Refresh Tokens.
/// </summary>
public class TokenService : ITokenService
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ILogger<TokenService> _logger;
    private readonly JwtSettings _jwtSettings;
    public TokenService(UserManager<IdentityUser> userManager, ILogger<TokenService> logger, IOptions<JwtSettings> settingOptions)
    {   
        _userManager = userManager;
        _logger = logger;
        _jwtSettings = settingOptions.Value;
    }

    public  Task<TokenResponse> IssueAsync(string subject, IEnumerable<Claim> claims, CancellationToken cancellationToken = default)
    {
        var (accessToken, accessTokenExpiry) = BuildAccessToken(subject, claims);
        var (refreshToken, refreshTokenExpiry) = BuildRefreshToken(subject);
        return Task.FromResult(new TokenResponse
        (
             accessToken,
              refreshToken,
             accessTokenExpiry,
              refreshTokenExpiry
        ));
    }

    private  (string refreshToken, DateTime refreshTokenExpiry) BuildRefreshToken(string subject)
    {
        // A refresh token is just a large cryptographically-random value.
        var refreshTokenExpiry = DateTime.UtcNow.Add(TimeSpan.FromDays(_jwtSettings.RefreshTokenExpiryInDays));
        var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        _logger.LogInformation("Issued Refresh Token for subject {Subject}", subject);
        return (refreshToken, refreshTokenExpiry);
    }

    private (string accessToken, DateTime accessTokenExpiry) BuildAccessToken(
        string  subject,
        IEnumerable<Claim> claims,
        TimeSpan? lifetime = null
        )
    {
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
        var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var accessTokenExpiry = DateTime.UtcNow.Add(lifetime ?? TimeSpan.FromMinutes(_jwtSettings.AccessTokenExpiryInMinutes));

        var jwtToken = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: accessTokenExpiry,
            signingCredentials: creds
        );

        var accessToken = new JwtSecurityTokenHandler().WriteToken(jwtToken);
        _logger.LogInformation("Issued JWT for subject {Subject}", subject);
        return (accessToken, accessTokenExpiry);

    }
}
