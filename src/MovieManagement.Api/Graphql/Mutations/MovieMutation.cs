using MovieManagement.Application.Movies;

namespace MovieManagement.Api.Graphql.Mutations;

public class MovieMutation
{
    public async Task<MovieResponse> CreateMovieAsync(CreateMovieRequest request, [Service] IMovieService movieService, CancellationToken cancellationToken)
    {
        return await movieService.CreateAsync(request, cancellationToken);
    }

    public async Task<bool> UpdateMovie(
    Guid id,
    UpdateMovieRequest input,
    [Service] IMovieService movieService,
    CancellationToken cancellationToken)
    {
        return await movieService.UpdateAsync(id, input, cancellationToken);
    }

    public async Task<bool> DeleteMovie(
      Guid id,
      [Service] IMovieService movieService,
      CancellationToken cancellationToken)
    {
        return await movieService.DeleteAsync(id, cancellationToken);
    }

    public async Task<bool> AddMovieRating(
        Guid id,
        AddRatingRequest input,
        [Service] IMovieService movieService,
        CancellationToken cancellationToken)
    {
        return await movieService.AddRatingAsync(id, input, cancellationToken);
    }
}
