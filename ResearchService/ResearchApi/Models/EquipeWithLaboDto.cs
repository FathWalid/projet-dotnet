namespace WebApplication1.Models
{
    /// <summary>
    /// DTO pour une équipe avec son laboratoire
    /// </summary>
    public class EquipeWithLaboDto
    {
        public long Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public long IdLaboratoire { get; set; }
        
        // Laboratoire
        public LaboratoireDto? Laboratoire { get; set; }
    }

    /// <summary>
    /// DTO pour un laboratoire
    /// </summary>
    public class LaboratoireDto
    {
        public long Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Adresse { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Directeur { get; set; }
    }
}
