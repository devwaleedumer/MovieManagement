using MovieManagement.Api.Infrastructure;
using MovieManagement.Application.Movies;

namespace MovieManagement.Api.Endpoints;

public static class MovieEndpoints
{
    public static IEndpointRouteBuilder MapMovieEndpoints(this IEndpointRouteBuilder app)
    {
        // Grouping endpoints under /api/movies with the "Movies" tag for better organization in API documentation
        var group = app.MapGroup("/api/movies").WithTags("Movies");

        group.MapPost("/", async (CreateMovieRequest request, IMovieService movieService, CancellationToken cancellationToken) =>
        {
            var response = await movieService.CreateAsync(request, cancellationToken);
            return Results.Created($"/api/movies/{response.Id}", response);
        }).AddEndpointFilter<ValidationFilter<CreateMovieRequest>>();

        group.MapGet("/", async (IMovieService movieService, CancellationToken cancellationToken) =>
        {
            var movies = await movieService.GetAllAsync(cancellationToken);
            return Results.Ok(movies);
        });

        group.MapGet("/{id:guid}", async (Guid id, IMovieService movieService, CancellationToken cancellationToken) =>
        {
            var movie = await movieService.GetByIdAsync(id, cancellationToken);
            return movie is not null ? Results.Ok(movie) : Results.NotFound();
        });

        group.MapPut("/{id:guid}", async (Guid id, UpdateMovieRequest request, IMovieService movieService, CancellationToken cancellationToken) =>
        {
            var success = await movieService.UpdateAsync(id, request, cancellationToken);
            return success ? Results.NoContent() : Results.NotFound();
        }).AddEndpointFilter<ValidationFilter<UpdateMovieRequest>>(); ;

        group.MapPost("/{id:guid}/ratings", async (Guid id, AddRatingRequest request, IMovieService service, CancellationToken cancellationToken) =>
        {
            var rated = await service.AddRatingAsync(id, request, cancellationToken);
            return rated ? Results.NoContent() : Results.NotFound();
        }).AddEndpointFilter<ValidationFilter<AddRatingRequest>>();

        group.MapDelete("/{id:guid}", async (Guid id, IMovieService service, CancellationToken cancellationToken) =>
        {
            var deleted = await service.DeleteAsync(id, cancellationToken);
            return deleted ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}
