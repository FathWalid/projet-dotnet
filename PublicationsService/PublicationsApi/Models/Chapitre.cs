using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class Chapitre : Publication
    {
        [StringLength(300)]
        public string? BookTitle { get; set; }

        [StringLength(200)]
        public string? Editor { get; set; }

        [StringLength(50)]
        public string? Isbn { get; set; }
    }
}
