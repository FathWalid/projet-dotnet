namespace WebApplication1.Models
{
    public class PublicationDto
    {
        public long Id { get; set; }
        public long IdChercheur { get; set; }
        public DateTime PublishedAt { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // "Article", "Chapitre", "Communication"
        
        // Propriétés spécifiques selon le type
        public string? Journal { get; set; } // Pour Article
        public string? BookTitle { get; set; } // Pour Chapitre
        public string? Conference { get; set; } // Pour Communication
    }
}
