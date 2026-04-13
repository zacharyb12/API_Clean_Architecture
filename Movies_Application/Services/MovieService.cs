using Movies_Application.DTOs.MovieDTOs;
using Movies_Application.Services.Interfaces;
using Movies_Domain.Entities;
using Movies_Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies_Application.Services
{
    public class MovieService(IMovieRepository _movieRepository) : IMovieService
    {

        public async Task<List<MovieDto>> GetAllAsync()
        {
            var movies = await _movieRepository.GetAllAsync();
            return movies.Select(m => new MovieDto
            {
                Id = m.Id,
                Title = m.Title,
                Synopsis = m.Synopsis,
                Genre = m.Genre,
                ImageUrl = m.ImageUrl,
                ReleaseYear = m.ReleaseYear,
                Director = m.Director,
                AverageRating = m.AverageRating
            }).ToList();
        }

        public async Task<MovieDto?> GetByIdAsync(int id)
        {
            var movie = await _movieRepository.GetByIdAsync(id);
            if (movie == null) return null;

            return new MovieDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Synopsis = movie.Synopsis,
                ImageUrl = movie.ImageUrl,
                Genre = movie.Genre,
                ReleaseYear = movie.ReleaseYear,
                Director = movie.Director,
                AverageRating = movie.AverageRating
            };
        }

        public async Task<MovieDto> CreateAsync(CreateMovieForm request)
        {
            var movie = new Movie
            {
                Title = request.Title,
                Synopsis = request.Synopsis,
                ImageUrl = request.ImageUrl,
                Genre = request.Genre,
                ReleaseYear = request.ReleaseYear,
                Director = request.Director
            };

            var created = await _movieRepository.CreateAsync(movie);

            return new MovieDto
            {
                Id = created.Id,
                Title = created.Title,
                Synopsis = created.Synopsis,
                ImageUrl = created.ImageUrl,
                Genre = created.Genre,
                ReleaseYear = created.ReleaseYear,
                Director = created.Director,
                AverageRating = created.AverageRating
            };
        }

        public async Task<MovieDto?> UpdateAsync(int id, UpdateMovieForm request)
        {
            var movie = new Movie
            {
                Title = request.Title,
                Synopsis = request.Synopsis,
                ImageUrl = request.ImageUrl,
                Genre = request.Genre,
                ReleaseYear = request.ReleaseYear,
                Director = request.Director
            };

            var updated = await _movieRepository.UpdateAsync(id, movie);
            if (updated == null) return null;

            return new MovieDto
            {
                Id = updated.Id,
                Title = updated.Title,
                Synopsis = updated.Synopsis,
                ImageUrl = updated.ImageUrl,
                Genre = updated.Genre,
                ReleaseYear = updated.ReleaseYear,
                Director = updated.Director,
                AverageRating = updated.AverageRating
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _movieRepository.DeleteAsync(id);
        }
    }
}
