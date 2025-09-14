using System;
using System.Collections.Generic;

namespace CineMas.Models
{
    public class Movie
    {
        public int Id { get; set; }

        public string Title { get; set; }   // título siempre requerido en la vista

        public string Synopsis { get; set; }

        public string Director { get; set; }

        public string Genre { get; set; }

        public string? PosterPath { get; set; }   // ✅ opcional, no rompe al editar

        public int? ReleaseYear { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<Rating>? Ratings { get; set; }   // ✅ opcional
    }
}
