using System;
using System.Threading.Tasks;
using WebApplication2.Models;

namespace WebApplication2.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IBaseRepository<Publication> Publications { get; }
        IBaseRepository<Article> Articles { get; }
        IBaseRepository<Chapitre> Chapitres { get; }
        IBaseRepository<Communication> Communications { get; }
        // Pas de Chercheurs ici car externe

        Task<int> CompleteAsync();
    }
}
