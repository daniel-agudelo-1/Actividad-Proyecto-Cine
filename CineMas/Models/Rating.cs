using System;
using System.ComponentModel.DataAnnotations;

namespace CineMas.Models
{
    public class Rating
    {
        public int Id { get; set; }

        [Required]
        public int MovieId { get; set; }
        public Movie? Movie { get; set; }

        [Range(1, 5)]
        public int Value { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Nullable porque puede votar un anónimo
        public string? UserId { get; set; }
    }
}
