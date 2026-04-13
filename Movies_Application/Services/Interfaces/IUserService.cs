using Movies_Application.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies_Application.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserDto?> GetByIdAsync(int id);

        Task<bool> UpdateAsync(UpdateUserForm request,int id);

        Task<bool> DeleteAsync(int id);
    }
}
