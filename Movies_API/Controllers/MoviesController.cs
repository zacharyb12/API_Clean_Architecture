using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Movies_Application.DTOs.MovieDTOs;
using Movies_Application.Services.Interfaces;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Movies_API.Controllers
{

    [Route("api/[controller]")]// Route de base
    [ApiController] // Active la validation auto du ModelState + binding auto
    [Produces("application/json")] // Format de réponse par défaut
    [Tags("Movies")]             // Groupement dans Swagger
    public class MoviesController(IMovieService _service) : ControllerBase
    {
       

        #region Get All
        /// <summary>
        /// Récuperation d'une collection de string
        /// </summary>
        /// <returns>List -> string </returns>
        // GET: api/<MoviesController>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                // données 
                IEnumerable<MovieDto> list = await _service.GetAllAsync();

                if (list.Count() < 1)
                {
                    return NoContent();
                }
                // reponse
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion


        #region GetById
        /// <summary>
        /// Récuperation D'un élément unique : string
        /// </summary>
        /// <param name="id" type="int">Id : int</param>
        /// <returns>string</returns>
        // GET api/<MoviesController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                // Vérif métier : l'index existe-t-il ?
                if (id < 0)
                {
                    return NotFound($"Aucun élément trouvé à l'index {id}");
                }

                MovieDto movie = await _service.GetByIdAsync(id);

                if (movie == null)
                {
                    return NotFound();
                }

                return Ok(movie);
            }
            catch (Exception ex) 
            {
                return BadRequest(ex.Message);
            }
        
        }
        #endregion


        #region Post
        /// <summary>
        /// Envoie d'information d'un type définis : string 
        /// </summary>
        /// <param name="value">Contenu à récupérer de type string</param>
        /// <returns>string</returns>
        // POST api/<MoviesController>
        // verbe utilisé
        [HttpPost]

        // Configuration de l'autorisation
        [Authorize]                  // Faut être connecté
        //[Authorize(Roles = "Admin")] // Faut être admin

        // Code status Reponse 
        [ProducesResponseType<string>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        // Methode qui renvoie un IActionResult :
        //  IActionResult est une interface qui représente le résultat d'une action dans un contrôleur ASP.NET Core.
        //  Elle permet de retourner différents types de réponses HTTP :
        //  telles que des données, des redirections, des erreurs, etc.
        public async  Task<IActionResult> Post([FromBody] CreateMovieForm newMovie)
        // public IActionResult Get([FromQuery] string? search)     // ?search=batman
        // public IActionResult Get([FromRoute] int id)              // /api/movies/5
        // public IActionResult Post([FromBody] CreateMovieRequest request) // corps JSON
        // public IActionResult Get([FromHeader] string authorization)      // header HTTP
        {
            try
            {
                // Vérif métier : pas de valeur vide
                if (newMovie == null || string.IsNullOrWhiteSpace(newMovie.Title))
                {
                    return BadRequest("Les informations ne peuvent pas être vides");
                }

                MovieDto value = await _service.CreateAsync(newMovie);

                return CreatedAtAction(nameof(GetById), new { id = value.Id }, value);
            }
            catch(Exception ex) {
                return BadRequest(ex.Message);
            }

        }
        #endregion


        #region Put
        /// <summary>
        /// Mise à jour d'une valeur 
        /// </summary>
        /// <param name="id">Identifiant de l'objet à modifié </param>
        /// <param name="value">Nouvelle valeur pour la modification</param>
        /// <returns> string</returns>
        // PUT api/<MoviesController>/5
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Put(int id, [FromBody] UpdateMovieForm updatedMovie)
        {
            try
            {
                if (id < 0)
                {
                    return NotFound($"Aucun élément trouvé à l'index {id}");
                }

                if (updatedMovie == null || string.IsNullOrWhiteSpace(updatedMovie.Title))
                {
                    return BadRequest("La valeur ne peut pas être vide");
                }

                MovieDto updateResult = await _service.UpdateAsync(id, updatedMovie);

                if (updateResult == null)
                {
                    return NotFound($"Aucun élément trouvé à l'index {id}");
                }

                return Ok(updateResult);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion


        #region Delete
        /// <summary>
        /// Suppression d'un élément par son id
        /// </summary>
        /// <param name="id">Id de l'élément à supprimer</param>
        /// <returns>string</returns>
        // DELETE api/<MoviesController>/5
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (id < 0)
                {
                    return NotFound($"Aucun élément trouvé à l'index {id}");
                }

                bool result = await _service.DeleteAsync(id);

                if (!result)
                {
                    return NotFound($"Aucun élément trouvé à l'index {id}");
                }

                return Ok();
            }catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion


    }
}
