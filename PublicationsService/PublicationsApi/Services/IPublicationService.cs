using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Models;

namespace WebApplication2.Services
{
    public interface IPublicationService
    {
        Task<IEnumerable<Publication>> GetAllAsync();
        Task<Publication?> GetByIdAsync(long id);
        Task<Publication?> GetWithChercheurAsync(long id);
        Task<IEnumerable<Publication>> GetByChercheurIdAsync(long chercheurId);
        Task<Publication> CreateAsync(Publication publication);
        Task<Publication?> UpdateAsync(long id, Publication publication);
        Task<bool> DeleteAsync(long id);
    }
}
