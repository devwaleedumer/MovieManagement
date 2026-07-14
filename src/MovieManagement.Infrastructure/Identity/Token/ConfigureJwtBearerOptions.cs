using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MovieManagement.Application.Authentication.Token;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace MovieManagement.Ifrastrstructure.Identity.Token;

public class ConfigureJwtBearerOptions : IConfigureNamedOptions<JwtBearerOptions>
{
    private readonly JwtSettings _options;

    public ConfigureJwtBearerOptions(IOptions<JwtSettings> options)
    {
        _options = options.Value;
    }
    public void Configure(string? name, JwtBearerOptions options)
    {
        if (name != JwtBearerDefaults.AuthenticationScheme)
        {
            return;
        }

        var key = Encoding.UTF8.GetBytes(_options.Key);

       

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidIssuer = _options.Issuer,
            ValidateIssuer = true,
            ValidateLifetime = true,
            ValidAudience = _options.Audience,
            ValidateAudience = true,
            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.NameIdentifier,
            ClockSkew = TimeSpan.FromMinutes(_options.AccessTokenExpiryInMinutes)
        };
    }

    public void Configure(JwtBearerOptions options) => Configure(string.Empty, options);

}
