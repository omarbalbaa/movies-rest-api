using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Movies.Api.Sdk;
using Movies.Api.Sdk.Consumer;
using Movies.Contracts.Requests;
using Refit;

// var moviesApi = RestService.For<IMoviesApi>("http://localhost:5251");

var services = new ServiceCollection();

services
.AddHttpClient()
.AddSingleton<AuthTokenProvider>()
.AddRefitClient<IMoviesApi>(s => new RefitSettings
{
    AuthorizationHeaderValueGetter = async (request, cancellationToken) => await s.GetRequiredService<AuthTokenProvider>().GetTokenAsync()
})
.ConfigureHttpClient(x =>
x.BaseAddress = new Uri("http://localhost:5251"));

var provider = services.BuildServiceProvider();

var moviesApi = provider.GetRequiredService<IMoviesApi>();

// var movie = await moviesApi.GetMovieAsync("nick-the-greek-2022")

var newMovie = await moviesApi.CreateMovieAsync(new CreateMovieRequest
{
    Title = "Spiderman 1",
    YearOfRelease = 1998,
    Genres = new []{"Action"}
});

await moviesApi.UpdateMovieAsync(newMovie.Id, new UpdateMovieRequest
{
    Title = "Spiderman 1",
    YearOfRelease = 2002,
    Genres = new []{"Action", "Superhero"}
});

await moviesApi.DeleteMovieAsync(newMovie.Id);


var request = new GetAllMoviesRequest
{
    Title = null,
    Year = null,
    SortBy = null,
    Page = 1,
    PageSize = 3
};
var movies = await moviesApi.GetMoviesAsync(request);

foreach (var movieResponse in movies.items)
{
    Console.WriteLine(JsonSerializer.Serialize(movieResponse));
}
