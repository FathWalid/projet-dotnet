using System.ComponentModel.DataAnnotations;

namespace WebApplication2.DTOs
{
    public class ChapitreDto : PublicationDto
    {
        [StringLength(300)]
        public string? BookTitle { get; set; }

        [StringLength(200)]
        public string? Editor { get; set; }

        [StringLength(50)]
        public string? Isbn { get; set; }
    }

    public class CreateChapitreDto : CreatePublicationDto
    {
        [StringLength(300)]
        public string? BookTitle { get; set; }

        [StringLength(200)]
        public string? Editor { get; set; }

        [StringLength(50)]
        public string? Isbn { get; set; }
    }

    public class UpdateChapitreDto : UpdatePublicationDto
    {
        [StringLength(300)]
        public string? BookTitle { get; set; }

        [StringLength(200)]
        public string? Editor { get; set; }

        [StringLength(50)]
        public string? Isbn { get; set; }
    }
}

