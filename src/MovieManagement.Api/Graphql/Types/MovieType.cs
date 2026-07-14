using MovieManagement.Application.Movies;

namespace MovieManagement.Api.Graphql.Types;

public class MovieType : ObjectType<MovieResponse>
{
    protected override void Configure(IObjectTypeDescriptor<MovieResponse> descriptor)
    {
        descriptor.Field(m => m.Id);
        descriptor.Field(x => x.Synopsis)
               .Ignore(); // Hide from GraphQL

        descriptor.Field(x => x.AverageRating)
                  .Name("rating");
    }
}
