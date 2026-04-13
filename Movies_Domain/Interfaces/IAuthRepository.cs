using Movies_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies_Domain.Interfaces
{
    public interface IAuthRepository
    {
        string GenerateToken(User user);
        int GetUserIdFromToken(string token);
    }
}
