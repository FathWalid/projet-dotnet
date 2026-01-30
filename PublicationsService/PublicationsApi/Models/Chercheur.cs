using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class Chercheur
    {
        public long Id { get; set; }

        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        [StringLength(100)]
        public string Prenom { get; set; } = string.Empty;

        [EmailAddress]
        [StringLength(200)]
        public string Email { get; set; } = string.Empty;

        // Optionnel : si tu veux vraiment cette relation côté client, mais attention ça peut complexifier
        public List<Publication> Publications { get; set; } = new List<Publication>();
    }
}
