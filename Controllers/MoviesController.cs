using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Movies.API.Mapping;
using Movies.Application.Models;
using Movies.Application.Repositories;
using Movies.Contracts.Requests;
using Movies.Contracts.Response;
using static Movies.API.ApiEndpoints;

namespace Movies.API.Controllers
{
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieRepository _movieRepository;

        public MoviesController(IMovieRepository movieRepository)
        {
            _movieRepository = movieRepository;
        }

        [HttpPost(ApiEndpoints.Movies.Create)]
        public async Task<IActionResult> create([FromBody] CreateMovieRequest request)
        {
            var movie = request.MapToMovie();

            await _movieRepository.CreateAsync(movie);

            var response = new MovieResponse
            {
                Id = movie.Id,
                Title = request.Title,
                YearOfRelease = request.YearOfRelease,
                Genres = request.Genres.ToList()
            };

            return CreatedAtAction(nameof(get), new { id = movie.Id }, response);
        }

        [HttpGet(ApiEndpoints.Movies.GetAll)]
        public async Task<IActionResult> getAll()
        {
            var movies = await _movieRepository.GetAllAsync();

            if (movies is null) return NotFound();

            return Ok(movies);
        }

        [HttpGet(ApiEndpoints.Movies.Get)]
        public async Task<IActionResult> get([FromRoute] Guid id)
        {
            var movie = await _movieRepository.GetByIdAsync(id);

            if (movie is null) return NotFound();

            //Map to response contract
            var response = movie.MapToMovieResponse();

            return Ok(response);
        }

        [HttpPut(ApiEndpoints.Movies.Update)]
        public async Task<IActionResult> update([FromRoute] Guid id, [FromBody] UpdateMovieRequest request)
        {
            var movie = request.MapToMovie(id);

            var updatedMovie = await _movieRepository.UpdateAsync(movie);
            if (!updatedMovie) return NotFound();

            var response = movie.MapToMovieResponse();
            return Ok(response);
        }

        [HttpDelete(ApiEndpoints.Movies.Delete)]
        public async Task<IActionResult> delete([FromRoute] Guid id)
        {
            var isDeleted = await _movieRepository.DeleteByIdAsync(id);
            if(!isDeleted) return NotFound();
            return Ok();
        }
    }
}
