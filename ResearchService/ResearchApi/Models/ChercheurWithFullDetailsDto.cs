using System.Collections.Generic;
using System.Linq;

namespace WebApplication1.Models
{
    /// <summary>
    /// DTO pour un chercheur avec toutes ses relations complètes
    /// </summary>
    public class ChercheurWithFullDetailsDto
    {
        public long Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime DateN { get; set; }
        public DateTime DateEmbauche { get; set; }
        public string Grade { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        
        // Équipe actuelle avec laboratoire
        public EquipeFullDetailsDto? Equipe { get; set; }
        
        // Périodes avec équipe et laboratoire
        public List<PeriodeFullDetailsDto> Periodes { get; set; } = new List<PeriodeFullDetailsDto>();
        
        // Publications depuis WebApplication2
        public List<PublicationDto> Publications { get; set; } = new List<PublicationDto>();
    }

    public class EquipeFullDetailsDto
    {
        public long Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public LaboratoireDetailsDto? Laboratoire { get; set; }
    }

    public class PeriodeFullDetailsDto
    {
        public long Id { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime? DateFin { get; set; }
        public string? Role { get; set; }
        public EquipeFullDetailsDto? Equipe { get; set; }
    }

    public class LaboratoireDetailsDto
    {
        public long Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Adresse { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Directeur { get; set; }
    }
}
