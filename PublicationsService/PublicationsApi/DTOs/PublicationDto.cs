using System.ComponentModel.DataAnnotations;

namespace WebApplication2.DTOs
{
    public class PublicationDto
    {
        public long Id { get; set; }
        
        [Required]
        public long IdChercheur { get; set; }
        
        [Required]
        public DateTime PublishedAt { get; set; }
        
        [Required]
        [StringLength(500)]
        public string Title { get; set; } = string.Empty;
    }

    public class CreatePublicationDto
    {
        [Required]
        public long IdChercheur { get; set; }
        
        [Required]
        public DateTime PublishedAt { get; set; }
        
        [Required]
        [StringLength(500)]
        public string Title { get; set; } = string.Empty;
    }

    public class UpdatePublicationDto
    {
        [Required]
        public long IdChercheur { get; set; }
        
        [Required]
        public DateTime PublishedAt { get; set; }
        
        [Required]
        [StringLength(500)]
        public string Title { get; set; } = string.Empty;
    }
}

