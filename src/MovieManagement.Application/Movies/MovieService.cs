using Microsoft.EntityFrameworkCore;
using MovieManagement.Application.Common;
using MovieManagement.Domain.Movies;

namespace MovieManagement.Application.Movies;

public sealed class MovieService(IApplicationDbContext context) : IMovieService
{
    public async Task<MovieResponse> CreateAsync(CreateMovieRequest request, CancellationToken cancellationToken)
    {
        var movie = Movie.Create(request.Title, request.Director, request.ReleaseDate, request.Genre, request.Synopsis);
        context.Movies.Add(movie);
        await context.SaveChangesAsync(cancellationToken);
        return movie.ToResponse();
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateMovieRequest request, CancellationToken cancellationToken)
    {
        var movie = await context.Movies.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
        if (movie == null)
        {
            return false;
        }

        movie.UpdateDetails(request.Title, request.Director, request.ReleaseDate, request.Genre, request.Synopsis);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AddRatingAsync(Guid id, AddRatingRequest request, CancellationToken cancellationToken)
    {
        var movie = await context.Movies.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
        if (movie == null)
        {
            return false;
        }
        movie.AddRating(request.Score);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<MovieResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var movie = await context.Movies
                                 .AsNoTracking()
                                 .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

        return movie?.ToResponse();
    }

    public async Task<IReadOnlyList<MovieResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var movies = await context.Movies
                                  .AsNoTracking()
                                  .ToListAsync(cancellationToken);

        return movies.Select(m => m.ToResponse()).ToList();
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var movie = await context.Movies.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
        if (movie == null)
        {
            return false;
        }
        context.Movies.Remove(movie);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
