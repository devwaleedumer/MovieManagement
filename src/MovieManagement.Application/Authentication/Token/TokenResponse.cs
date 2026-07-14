using System;
using System.Collections.Generic;
using System.Text;

namespace MovieManagement.Application.Authentication.Token;

public sealed record TokenResponse(
    string AccessToken,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt,
    DateTime AccessTokenExpiresAt);
