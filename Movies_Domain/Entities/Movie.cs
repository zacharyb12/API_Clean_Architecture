using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies_Domain.Entities
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Synopsis { get; set; } = string.Empty;
        public string Genre { get; set; }
        public int ReleaseYear { get; set; }
        public string Director { get; set; } = string.Empty;
        public double AverageRating { get; set; }

        public string ImageUrl { get; set; }

        // Navigation
        public List<Review> Reviews { get; set; } = new();
    }
}
