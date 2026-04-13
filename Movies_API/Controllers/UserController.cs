using Microsoft.AspNetCore.Mvc;
using Movies_Application.DTOs.User;
using Movies_Application.Services.Interfaces;
using Movies_Domain.Entities;

namespace Movies_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IUserService _repository) : ControllerBase
    {

        #region GetById
        /// <summary>
        /// Get a user by its id
        /// </summary>
        /// <param name="id">The ID of the user</param>
        /// <returns>The user with the specified ID</returns>
        [HttpGet("{id}")]
         public async Task<IActionResult> GetById(int id)
         {
            try
            {
                var user = await _repository.GetByIdAsync(id);
                if (user == null)
                {
                    return NotFound($"Aucun utilisateur trouvé à l'index {id}");
                }
                return Ok(user);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion


        #region Delete
        /// <summary>
        /// Delete a user by its ID.
        /// </summary>
        /// <param name="id">The ID of the user to delete</param>
        /// <returns>No content if the deletion is successful, NotFound if the user does not exist</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await _repository.DeleteAsync(id);
                if (!success)
                {
                    return NotFound($"Aucun utilisateur trouvé à l'index {id}");
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion


        #region Update
        /// <summary>
        /// Update a user by its ID.
        /// </summary>
        /// <param name="id">The ID of the user to update</param>
        /// <param name="request">The updated user details</param>
        /// <returns>The updated user</returns>
        [HttpPut]
        public async Task<IActionResult> Update(int id, UpdateUserForm request)
        {
            try
            {
                var updated = await _repository.UpdateAsync(request, id);

                if (updated == null)
                {
                    return NotFound($"Aucun utilisateur trouvé à l'index {id}");
                }

                return Ok(updated);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion
    }
}
