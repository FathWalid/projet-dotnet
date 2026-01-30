using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Periode
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public long IdChercheur { get; set; }

        [Required]
        public long IdEquipe { get; set; }

        [Required]
        public DateTime DateDebut { get; set; }

        public DateTime? DateFin { get; set; }

        [StringLength(100)]
        public string? Role { get; set; }

        // Relations
        [ForeignKey("IdChercheur")]
        public virtual Chercheur? Chercheur { get; set; }

        [ForeignKey("IdEquipe")]
        public virtual Equipe? Equipe { get; set; }
    }
}
