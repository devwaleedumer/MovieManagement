using MovieManagement.Api.Infrastructure;
using MovieManagement.Application.Authentication.Identity;
using MovieManagement.Application.Authentication.Token;
using MovieManagement.Application.Movies;
using MovieManagement.Ifrastrstructure.Identity;

namespace MovieManagement.Api.Endpoints;

public static class IdentityEndpoints
{
    public static IEndpointRouteBuilder MapIdentityEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/identity").WithTags("Identity");

        group.MapPost("/login", async (TokenRequest request, IIdentityService movieService, ITokenService tokenService, HttpContext context, CancellationToken cancellationToken) =>
        {

            var (subject, claims) = await movieService.ValidateCredentialAsync(request.Email, request.Password, cancellationToken);
            var response = await tokenService.IssueAsync(subject, claims, cancellationToken);
            var client = UAParser.Parser.GetDefault().Parse(context.Request.Headers.UserAgent.ToString());
            var deviceName = $"{client.UA.Family} on {client.OS.Family}";
            var ipaddress = context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

            await movieService.StoreRefreshTokenAsync(subject, response.RefreshToken, response.RefreshTokenExpiresAt,ipaddress, deviceName , cancellationToken);

            return Results.Ok(response);
        }).AddEndpointFilter<ValidationFilter<TokenRequest>>();
       
        group.MapPost("/refresh", async (RefreshRequest request, HttpContext context, IIdentityService movieService, CancellationToken cancellationToken) =>
        {
            var client = UAParser.Parser.GetDefault().Parse(context.Request.Headers.UserAgent.ToString());
            var deviceName =  $"{client.UA.Family} on {client.OS.Family}";
            var ipaddress = context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            var response = await movieService.RefreshAsync(request, ipaddress, deviceName, cancellationToken);
            return Results.Ok(response);
        }).AddEndpointFilter<ValidationFilter<RefreshRequest>>();

        return app;
    }
  
}