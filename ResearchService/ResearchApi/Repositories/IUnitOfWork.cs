using System;
using System.Threading.Tasks;
using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IBaseRepository<Laboratoire> Laboratoires { get; }
        IBaseRepository<Equipe> Equipes { get; }
        IBaseRepository<Chercheur> Chercheurs { get; }
        IBaseRepository<Periode> Periodes { get; }

        Task<int> CompleteAsync();
    }
}
