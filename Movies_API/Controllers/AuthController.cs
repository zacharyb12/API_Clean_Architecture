using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Movies_Application.DTOs.AuthDTOs;
using Movies_Application.Services.Interfaces;
using Movies_Domain.Interfaces;

namespace Movies_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService _service) : ControllerBase
    {
        #region Login
        /// <summary>
        /// Methode Login Prend un Login form en paramètre et renvoie un token et un user
        /// </summary>
        /// <param name="request">request : LoginForm contenant les informations de connexion de l'utilisateur</param>
        /// <returns>Un objet contenant le token et les informations de l'utilisateur</returns>
        [HttpPost]
        public async Task<IActionResult> Login(LoginForm request)
        {
            try
            {
                var response = await _service.LoginAsync(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region Register
        /// <summary>
        ///  Methode Register Prend un Register form en paramètre et renvoie un token et un user
        /// </summary>
        /// <param name="request">request : RegisterForm contenant les informations de l'utilisateur à enregistrer</param>
        /// <returns>Un objet contenant le token et les informations de l'utilisateur</returns>
        [HttpPost("register")]
         public async Task<IActionResult> Register(RegisterForm request)
         {
             try
             {
                 var response = await _service.RegisterAsync(request);
                 return Ok(response);
             }
             catch (Exception ex)
             {
                 return BadRequest(ex.Message);
             }
        }
        #endregion

    }
}
