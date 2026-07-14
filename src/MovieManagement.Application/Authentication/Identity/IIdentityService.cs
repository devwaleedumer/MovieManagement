using MovieManagement.Application.Authentication.Token;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace MovieManagement.Application.Authentication.Identity;

public interface IIdentityService
{
    Task<(string subject, IEnumerable<Claim>)> ValidateCredentialAsync(string email, string password, CancellationToken ct = default);
    Task<TokenResponse> RefreshAsync(
    RefreshRequest request,
    string ipAddress,
    string deviceName,
    CancellationToken ct = default);

    Task StoreRefreshTokenAsync(string userId, string refreshToken, DateTime refreshTokenExpiry, string ipAddress, string deviceName, CancellationToken ct = default);

}
