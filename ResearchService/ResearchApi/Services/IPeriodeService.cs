using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public interface IPeriodeService
    {
        Task<IEnumerable<Periode>> GetAllAsync();
        Task<Periode?> GetByIdAsync(long id);
        Task<Periode> CreateAsync(Periode periode);
        Task<Periode?> UpdateAsync(long id, Periode periode);
        Task<bool> DeleteAsync(long id);
    }
}
