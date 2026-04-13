using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies_Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "User"; // "User" ou "Admin"
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public List<Review> Reviews { get; set; } = new();
    }
}
