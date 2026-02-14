using System.ComponentModel.DataAnnotations;

namespace Mission06_Smith_Ethan.Models
{
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }

        [Required]
        public string Title { get; set; }

        public string Category { get; set; }

        public int? Year { get; set; }

        public string Director { get; set; }

        // Expanded rating support (MPAA + TV + NR/UR)
        public string Rating { get; set; }

        public bool Edited { get; set; }

        public bool Lent { get; set; }

        public string Notes { get; set; }
    }
}
