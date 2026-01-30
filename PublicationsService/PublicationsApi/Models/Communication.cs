using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class Communication : Publication
    {
        [StringLength(200)]
        public string? Conference { get; set; }

        [StringLength(200)]
        public string? Location { get; set; }
    }
}
