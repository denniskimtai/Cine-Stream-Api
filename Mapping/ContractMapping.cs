using Movies.Application.Models;
using Movies.Contracts.Requests;
using Movies.Contracts.Response;

namespace Movies.API.Mapping
{
    public static class ContractMapping
    {
        //Use extension methods for the mapping
        public static Movie MapToMovie(this CreateMovieRequest createMovieRequest)
        {
            return new Movie
            {
                Id = Guid.NewGuid(),
                Title = createMovieRequest.Title,
                YearOfRelease = createMovieRequest.YearOfRelease,
                Genres = createMovieRequest.Genres.ToList()
            };
        }

        public static Movie MapToMovie(this UpdateMovieRequest updateMovieRequest, Guid id)
        {
            return new Movie
            {
                Id = id,
                Title = updateMovieRequest.Title,
                YearOfRelease = updateMovieRequest.YearOfRelease,
                Genres = updateMovieRequest.Genres.ToList()
            };
        }

        public static MovieResponse MapToMovieResponse(this Movie movie)
        {
            return new MovieResponse
            {
                Id = movie.Id,
                Title = movie.Title,
                YearOfRelease = movie.YearOfRelease,
                Genres = movie.Genres.ToList()
            };
        }

        public static MoviesResponse MapToResponse(this IEnumerable<Movie> movies)
        {
            return new MoviesResponse
            {
                movies = movies.Select(MapToMovieResponse)
            };
        }
    }
}
