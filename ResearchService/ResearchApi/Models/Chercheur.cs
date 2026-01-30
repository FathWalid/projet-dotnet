using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Chercheur
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Prenom { get; set; } = string.Empty;

        [EmailAddress]
        [StringLength(200)]
        public string? Email { get; set; }

        [Required]
        public DateTime DateN { get; set; }

        [Required]
        public DateTime DateEmbauche { get; set; }

        [StringLength(50)]
        public string? Grade { get; set; }

        [StringLength(20)]
        public string? Gender { get; set; }

        public long? IdEquipe { get; set; }

        // Relations
        [ForeignKey("IdEquipe")]
        public virtual Equipe? Equipe { get; set; }

        public virtual ICollection<Periode> Periodes { get; set; } = new List<Periode>();
    }
}
