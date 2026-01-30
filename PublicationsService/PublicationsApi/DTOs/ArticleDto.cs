using System.ComponentModel.DataAnnotations;

namespace WebApplication2.DTOs
{
    public class ArticleDto : PublicationDto
    {
        [StringLength(200)]
        public string? Journal { get; set; }

        [StringLength(100)]
        public string? Doi { get; set; }

        [StringLength(50)]
        public string? Volume { get; set; }
    }

    public class CreateArticleDto : CreatePublicationDto
    {
        [StringLength(200)]
        public string? Journal { get; set; }

        [StringLength(100)]
        public string? Doi { get; set; }

        [StringLength(50)]
        public string? Volume { get; set; }
    }

    public class UpdateArticleDto : UpdatePublicationDto
    {
        [StringLength(200)]
        public string? Journal { get; set; }

        [StringLength(100)]
        public string? Doi { get; set; }

        [StringLength(50)]
        public string? Volume { get; set; }
    }
}

