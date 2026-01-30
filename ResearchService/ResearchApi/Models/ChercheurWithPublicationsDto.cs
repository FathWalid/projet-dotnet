using System.Collections.Generic;

namespace WebApplication1.Models
{
    public class ChercheurWithPublicationsDto
    {
        public long Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime DateN { get; set; }
        public DateTime DateEmbauche { get; set; }
        public string Grade { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        
        // Informations de l'équipe
        public long? IdEquipe { get; set; }
        public string? EquipeNom { get; set; }
        public string? EquipeDescription { get; set; }
        
        // Informations du laboratoire
        public long? IdLaboratoire { get; set; }
        public string? LaboratoireNom { get; set; }
        public string? LaboratoireAdresse { get; set; }
        
        // Publications depuis WebApplication2
        public List<PublicationDto> Publications { get; set; } = new List<PublicationDto>();
        
        // Périodes
        public List<PeriodeDto> Periodes { get; set; } = new List<PeriodeDto>();
    }

    public class PeriodeDto
    {
        public long Id { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime? DateFin { get; set; }
        public string? Role { get; set; }
        public long IdEquipe { get; set; }
        public string? EquipeNom { get; set; }
    }
}
