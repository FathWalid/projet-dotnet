using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class Article : Publication
    {
        [StringLength(200)]
        public string? Journal { get; set; }

        [StringLength(100)]
        public string? Doi { get; set; }

        [StringLength(50)]
        public string? Volume { get; set; }
    }
}
