using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public interface IPublicationService
    {
        Task<IEnumerable<PublicationDto>> GetByChercheurIdAsync(long chercheurId);
        Task<IEnumerable<PublicationDto>> GetAllPublicationsAsync();
    }
}
