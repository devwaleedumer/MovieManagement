using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.JsonWebTokens;
using MovieManagement.Application.Authentication.Identity;
using MovieManagement.Application.Authentication.Token;
using MovieManagement.Application.Common;
using MovieManagement.Application.Exceptions;
using MovieManagement.Domain.Token;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace MovieManagement.Ifrastrstructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ITokenService _tokenService;
    private readonly ILogger<IdentityService> _logger;
    private readonly IApplicationDbContext _db;
    public IdentityService(UserManager<IdentityUser> userManager, ILogger<IdentityService> logger, IApplicationDbContext db, ITokenService tokenService)
    {
        _userManager = userManager;
        _logger = logger;
        _db = db;
        _tokenService = tokenService;
    }

    public async Task<(string subject, IEnumerable<Claim>)> ValidateCredentialAsync(string email, string password, CancellationToken ct = default)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            throw new UnauthorizedException("User not found.");
        }

        if (await _userManager.IsLockedOutAsync(user))
        {
            _logger.LogWarning($"Login in attempt for locked account {user.Id}");
            throw new CustomException("Account is temporarily locked due to too many failed login attempts. Try again later.",
                                        errors: null, 
                                        statusCode: System.Net.HttpStatusCode.Locked);
        }
        var isPasswordValid = await _userManager.CheckPasswordAsync(user, password);

        if (!isPasswordValid)
        {
            await _userManager.AccessFailedAsync(user);
            if (await _userManager.IsLockedOutAsync(user))
            {
                _logger.LogWarning($"User account {user.Id} is locked out due to too many failed login attempts.");
                throw new CustomException("Account is temporarily locked due to too many failed login attempts. Try again later.",
                                        errors: null,
                                        statusCode: System.Net.HttpStatusCode.Locked);
            }
            throw new UnauthorizedException();
        }

        if ((await _userManager.GetAccessFailedCountAsync(user)) > 0)
        {
            await _userManager.ResetAccessFailedCountAsync(user);
        }
        var claims = await BuildUserClaimsAsync(user, ct);
        
        _logger.LogInformation($"User {user.Id} successfully authenticated.");
        return (user.Id.ToString(), claims);
    }

    public async Task<TokenResponse> RefreshAsync(
        RefreshRequest request,
        string ipAddress,
        string deviceName,
        CancellationToken ct = default)
    {
        // Hash incoming refresh token
        var tokenHash = HashToken(request.RefreshToken);

        var allTokens = await _db.RefreshTokens.ToListAsync(ct);

        var existingToken = await _db.RefreshTokens
            .FirstOrDefaultAsync(x => x.TokenHash == tokenHash, ct);

        if (existingToken is null)
        {
            throw new UnauthorizedException("Invalid refresh token.");
        }

        // Detect refresh token reuse
        if (existingToken.RevokedAtUtc is not null)
        {
            // Optional:
            // await RevokeAllUserRefreshTokensAsync(existingToken.UserId, ct);

            throw new UnauthorizedException("Refresh token has already been revoked.");
        }

        // Expired?
        if (!existingToken.IsActive)
        {
            throw new UnauthorizedException("Refresh token has expired.");
        }

        // Load user
        var user = await _userManager.FindByIdAsync(existingToken.UserId.ToString());

        if (user is null)
        {
            throw new NotFoundException("User not found.");
        }

        // Build claims
        var claims = await BuildUserClaimsAsync(user, ct);

        // Generate new access + refresh token
        var token = await _tokenService.IssueAsync(
            user.Id.ToString(),
            claims,
            ct);


        // Rotate refresh token
        existingToken.Revoke();
        existingToken.ReplacedByToken = HashToken(token.RefreshToken);

        // Store new refresh token
        await StoreRefreshTokenAsync(
            user.Id.ToString(),
            token.RefreshToken,
            token.RefreshTokenExpiresAt,
            ipAddress,
            deviceName,
            ct);

        await _db.SaveChangesAsync(ct);

        return token;
    }

    public async Task StoreRefreshTokenAsync(string userId, string refreshToken, DateTime refreshTokenExpiry, string ipAddress, string deviceName, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            throw new UnauthorizedException("User not found.");
        }
        var hashedToken = HashToken(refreshToken);
        var token = RefreshToken.Create(hashedToken, refreshTokenExpiry,  userId, ipAddress, deviceName);
        await _db.RefreshTokens.AddAsync(token);

        await _db.SaveChangesAsync(ct);
    }

    private async Task<List<Claim>> BuildUserClaimsAsync(IdentityUser user,CancellationToken ct = default)
    {
         var claims = await CreateBasicClaimAsync(user);
         await AddRoleClaimsAsync(claims, user, ct);
         return claims;
    }

    private async Task<List<Claim>> CreateBasicClaimAsync(IdentityUser user)
    {
        return [
                  new (JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                  new (JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                  new (JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                  new (JwtRegisteredClaimNames.Name, user.UserName ?? string.Empty),
                  new (ClaimTypes.NameIdentifier, user.Id.ToString()),
                  new (ClaimTypes.Email, user.Email ?? string.Empty),
                  new (ClaimTypes.Name, user.UserName ?? string.Empty),
            ];
    }


    private async Task AddRoleClaimsAsync(List<Claim> claims,IdentityUser user, CancellationToken ct = default)
    {
        var roles = await _userManager.GetRolesAsync(user);
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
    }

    private string HashToken(string token)
    {
       var bytes = Encoding.UTF8.GetBytes(token);
       var hash = SHA256.HashData(bytes);
       return Convert.ToBase64String(hash);
    }
}
