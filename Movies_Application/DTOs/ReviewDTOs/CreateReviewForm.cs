using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies_Application.DTOs.ReviewDTOs
{
    public class CreateReviewForm
    {
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public int MovieId { get; set; }
        public int UserId { get; set; }
    }
}
