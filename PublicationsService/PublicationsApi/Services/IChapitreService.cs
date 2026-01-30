using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Models;

namespace WebApplication2.Services
{
    public interface IChapitreService
    {
        Task<IEnumerable<Chapitre>> GetAllAsync();
        Task<Chapitre?> GetByIdAsync(long id);
        Task<Chapitre> CreateAsync(Chapitre chapitre);
        Task<Chapitre?> UpdateAsync(long id, Chapitre chapitre);
        Task<bool> DeleteAsync(long id);
    }
}
