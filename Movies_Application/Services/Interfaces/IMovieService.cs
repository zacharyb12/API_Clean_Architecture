using Movies_Application.DTOs.MovieDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies_Application.Services.Interfaces
{
    public interface IMovieService
    {
        Task<List<MovieDto>> GetAllAsync();
        Task<MovieDto?> GetByIdAsync(int id);
        Task<MovieDto> CreateAsync(CreateMovieForm request);
        Task<MovieDto?> UpdateAsync(int id, UpdateMovieForm request);
        Task<bool> DeleteAsync(int id);
    }
}
