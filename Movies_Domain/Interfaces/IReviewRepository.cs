using Movies_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies_Domain.Interfaces
{
    public interface IReviewRepository
    {
        Task<List<Review>> GetByMovieIdAsync(int movieId);
        Task<Review> CreateAsync(Review review);
        Task<bool> DeleteAsync(int id);
    }
}
