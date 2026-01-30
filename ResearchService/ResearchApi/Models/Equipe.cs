using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Equipe
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Nom { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        public long IdLaboratoire { get; set; }

        // Relations
        [ForeignKey("IdLaboratoire")]
        public virtual Laboratoire? Laboratoire { get; set; }

        public virtual ICollection<Chercheur> Chercheurs { get; set; } = new List<Chercheur>();
    }
}
