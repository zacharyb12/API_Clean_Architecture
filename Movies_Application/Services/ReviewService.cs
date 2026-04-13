using Movies_Application.DTOs.ReviewDTOs;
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
    public class ReviewService (IReviewRepository _reviewRepository , IMovieRepository _movieRepository , IUserRepository _userRepository) : IReviewService
    {
        public async Task<List<ReviewDto>> GetByMovieIdAsync(int movieId)
        {
            var reviews = await _reviewRepository.GetByMovieIdAsync(movieId);
            return reviews.Select(r => new ReviewDto
            {
                Id = r.Id,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt,
                Username = r.User.Username,
                MovieTitle = r.Movie.Title
            }).ToList();
        }

        public async Task<ReviewDto> CreateAsync(CreateReviewForm request)
        {
            var movie = await _movieRepository.GetByIdAsync(request.MovieId);
            var user = await _userRepository.GetByIdAsync(request.UserId);

            if (movie == null || user == null)
            {
                throw new Exception("Movie ou User introuvable");
            }

            var review = new Review
            {
                Rating = request.Rating,
                Comment = request.Comment,
                MovieId = request.MovieId,
                UserId = request.UserId
            };

            var created = await _reviewRepository.CreateAsync(review);

            return new ReviewDto
            {
                Id = created.Id,
                Rating = created.Rating,
                Comment = created.Comment,
                CreatedAt = created.CreatedAt,
                Username = user.Username,
                MovieTitle = movie.Title
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _reviewRepository.DeleteAsync(id);
        }
    }
}
