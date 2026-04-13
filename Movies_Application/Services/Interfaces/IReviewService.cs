using Movies_Application.DTOs.ReviewDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies_Application.Services.Interfaces
{
    public interface IReviewService
    {
        Task<List<ReviewDto>> GetByMovieIdAsync(int movieId);
        Task<ReviewDto> CreateAsync(CreateReviewForm request);
        Task<bool> DeleteAsync(int id);
    }
}
