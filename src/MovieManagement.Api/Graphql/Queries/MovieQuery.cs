using HotChocolate.Authorization;
using MovieManagement.Application.Movies;

namespace MovieManagement.Api.Graphql.Queries;

public class MovieQuery
{
    public async Task<MovieResponse?> GetMovieAsync(Guid id, [Service] IMovieService movieService, CancellationToken cancellationToken)
    {
        return await movieService.GetByIdAsync(id, cancellationToken);
    }
    //[UseSorting]
    //[UsePaging]
    [Authorize]
    public async Task<IReadOnlyList<MovieResponse>> GetMoviesAsync([Service] IMovieService movieService, CancellationToken cancellationToken)
    {
        return await movieService.GetAllAsync(cancellationToken);
    }
}
