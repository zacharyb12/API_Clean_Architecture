using Movies_Application.DTOs.AuthDTOs;
using Movies_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies_Application.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterForm request);
        Task<AuthResponse> LoginAsync(LoginForm request);
    }
}
