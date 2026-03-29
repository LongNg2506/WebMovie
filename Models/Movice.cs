using System.ComponentModel.DataAnnotations;

namespace WebMovie.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [StringLength(500)]
        public string? ThumbnailUrl { get; set; }

        [StringLength(500)]
        public string? TrailerUrl { get; set; }

        [StringLength(500)]
        public string? VideoUrl { get; set; }

        public int ReleaseYear { get; set; }

        public int DurationMinutes { get; set; }

        [StringLength(100)]
        public string? Country { get; set; }

        public bool IsFeatured { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<MovieGenre> MovieGenres { get; set; } = new List<MovieGenre>();
    }
}