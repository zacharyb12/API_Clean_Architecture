using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies_Domain.Entities
{
    public class Review
    {
        public int Id { get; set; }
        public int Rating { get; set; } // 1 à 5
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Clés étrangères
        public int UserId { get; set; }
        public int MovieId { get; set; }

        // Navigation
        public User User { get; set; } = null!;
        public Movie Movie { get; set; } = null!;
    }
}
