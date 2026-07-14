using System.Security.Claims;
namespace MovieManagement.Application.Authentication.Token;

public interface ITokenService
{
    Task<TokenResponse> IssueAsync(string subject, IEnumerable<Claim> claims, CancellationToken cancellationToken = default);

}
