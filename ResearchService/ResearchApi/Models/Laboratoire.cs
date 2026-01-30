using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Laboratoire
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Nom { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(200)]
        public string? Adresse { get; set; }

        [StringLength(100)]
        public string? Directeur { get; set; }

        // Relations
        public virtual ICollection<Equipe> Equipes { get; set; } = new List<Equipe>();
    }
}
