using Movies_Application.DTOs.AuthDTOs;
using Movies_Application.DTOs.User;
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
    public class AuthService(IUserRepository _userRepository,IAuthRepository _authRepository) : IAuthService
    {

        #region Register
        /// <summary>
        /// Méthode d'inscription d'un utilisateur. Vérifie si l'email existe déjà, puis crée un nouvel utilisateur avec un mot de passe hashé et génère un token d'authentification.
        /// </summary>
        /// <param name="request"></param>
        /// <returns> User & token </returns>
        /// <exception cref="Exception"></exception>
        public async Task<AuthResponse> RegisterAsync(RegisterForm request)
        {
            //Vérifier si l'email existe déjà
            var existing = await _userRepository.GetByEmailAsync(request.Email);
            if (existing != null)
            {
                throw new Exception("Cet email est déjà utilisé");
            }

            var user = new User
            {

                Username = request.Username,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };

            var created = await _userRepository.CreateAsync(user);

            return new AuthResponse
            {
                Token = _authRepository.GenerateToken(created),
                User = new UserDto
                {
                    Id = created.Id,
                    Username = created.Username,
                    Email = created.Email,
                    Role = created.Role,
                    CreatedAt = created.CreatedAt
                }
            };
        }
        #endregion
        public async Task<AuthResponse> LoginAsync(LoginForm request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                throw new Exception("Email ou mot de passe incorrect");
            }

            return new AuthResponse
            {
                Token = _authRepository.GenerateToken(user),
                User = new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    Role = user.Role,
                    CreatedAt = user.CreatedAt
                }
            };
        }
    }
}
