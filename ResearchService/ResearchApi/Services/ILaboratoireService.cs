using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public interface ILaboratoireService
    {
        Task<IEnumerable<Laboratoire>> GetAllAsync();
        Task<Laboratoire?> GetByIdAsync(long id);
        Task<Laboratoire> CreateAsync(Laboratoire laboratoire);
        Task<Laboratoire?> UpdateAsync(long id, Laboratoire laboratoire);
        Task<bool> DeleteAsync(long id);
    }
}
