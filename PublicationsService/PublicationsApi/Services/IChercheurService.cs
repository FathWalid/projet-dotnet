using System.Threading.Tasks;
using WebApplication2.Models;

namespace WebApplication2.Services
{
    public interface IChercheurService
    {
        Task<Chercheur?> GetByIdAsync(long id);
    }
}
