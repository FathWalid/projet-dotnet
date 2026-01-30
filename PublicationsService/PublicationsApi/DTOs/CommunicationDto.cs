using System.ComponentModel.DataAnnotations;

namespace WebApplication2.DTOs
{
    public class CommunicationDto : PublicationDto
    {
        [StringLength(200)]
        public string? Conference { get; set; }

        [StringLength(200)]
        public string? Location { get; set; }
    }

    public class CreateCommunicationDto : CreatePublicationDto
    {
        [StringLength(200)]
        public string? Conference { get; set; }

        [StringLength(200)]
        public string? Location { get; set; }
    }

    public class UpdateCommunicationDto : UpdatePublicationDto
    {
        [StringLength(200)]
        public string? Conference { get; set; }

        [StringLength(200)]
        public string? Location { get; set; }
    }
}

