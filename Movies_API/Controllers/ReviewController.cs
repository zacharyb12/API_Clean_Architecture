using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Movies_Application.DTOs.ReviewDTOs;
using Movies_Domain.Entities;
using Movies_Domain.Interfaces;

namespace Movies_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController(IReviewRepository _repository) : ControllerBase
    {
        #region GetByMovieId
        /// <summary>
        /// Return all reviews for a specific movie by its ID.
        /// </summary>
        /// <param name="movieId">The ID of the movie</param>
        /// <returns>A list of reviews for the specified movie</returns>
        [HttpGet]
        public async Task<IActionResult> GetByMovieId(int movieId)
        {
            try
            {
                IEnumerable<Movie> reviews = (IEnumerable<Movie>)await _repository.GetByMovieIdAsync(movieId);

                if (reviews == null || !reviews.Any())
                {
                    return NoContent();
                }

                return Ok(reviews);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region Create
        /// <summary>
        /// Create a new review for a movie. The request body should contain the rating, comment, movie ID, and user ID.
        /// </summary>
        /// <param name="request">The review details</param>
        /// <returns>The created review</returns>
        [HttpPost]
         public async Task<IActionResult> Create(CreateReviewForm request)
         {
            try
            {
                var review = new Review
                {
                    Rating = request.Rating,
                    Comment = request.Comment,
                    MovieId = request.MovieId,
                    UserId = request.UserId
                };

                var created = await _repository.CreateAsync(review);

                return CreatedAtAction(nameof(GetByMovieId), new { movieId = created.MovieId }, created);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region Delete
        /// <summary>
        /// Delete a review by its ID.
        /// </summary>
        /// <param name="id">The ID of the review to delete</param>
        /// <returns>No content if the deletion is successful, NotFound if the review does not exist</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await _repository.DeleteAsync(id);
                if (!success)
                {
                    return NotFound($"Aucun review trouvé à l'index {id}");
                }
                return NoContent();
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

    }
}
