using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public interface IEquipeService
    {
        Task<IEnumerable<Equipe>> GetAllAsync();
        Task<Equipe?> GetByIdAsync(long id);
        Task<Equipe> CreateAsync(Equipe equipe);
        Task<Equipe?> UpdateAsync(long id, Equipe equipe);
        Task<bool> DeleteAsync(long id);
    }
}
