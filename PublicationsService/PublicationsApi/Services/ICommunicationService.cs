using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Models;

namespace WebApplication2.Services
{
    public interface ICommunicationService
    {
        Task<IEnumerable<Communication>> GetAllAsync();
        Task<Communication?> GetByIdAsync(long id);
        Task<Communication> CreateAsync(Communication communication);
        Task<Communication?> UpdateAsync(long id, Communication communication);
        Task<bool> DeleteAsync(long id);
    }
}
