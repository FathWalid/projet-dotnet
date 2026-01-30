using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public interface IChercheurService
    {
        Task<IEnumerable<Chercheur>> GetAllAsync();
        Task<Chercheur?> GetByIdAsync(long id);
        Task<Chercheur> CreateAsync(Chercheur chercheur);
        Task<Chercheur?> UpdateAsync(long id, Chercheur chercheur);
        Task<bool> DeleteAsync(long id);
    }
}
