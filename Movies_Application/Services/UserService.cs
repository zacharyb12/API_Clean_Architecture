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
    public class UserService(IUserRepository _repository) : IUserService
    {

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            User user = await _repository.GetByIdAsync(id);

            if(user == null)
            {
                return null;
            }
                UserDto result = new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    Role = user.Role,
                    CreatedAt = user.CreatedAt
                };
                return result;
        }

        public async Task<bool> UpdateAsync(UpdateUserForm userDto, int id)
        {

            if (userDto == null)
            {
                return false;
            }

            User user = new User
            {
                Id = id,
                Username = userDto.Username,
                Email = userDto.Email
            };
            return await _repository.UpdateAsync(user, id);
        }


        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

    }
}
