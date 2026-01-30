using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.Models
{
    public class Publication
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public long IdChercheur { get; set; }

        [Required]
        public DateTime PublishedAt { get; set; }

        [Required]
        [StringLength(500)]
        public string Title { get; set; } = string.Empty;

        // Comme Chercheur n'est pas une entité EF, on ne veut pas que cette propriété soit mappée à la base
        [NotMapped]
        public List<Chercheur> Chercheurs { get; set; } = new List<Chercheur>();
    }
}
