using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;
using WebApplication2.EF;
namespace WebApplication2.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        private IBaseRepository<Publication>? _publications;
        private IBaseRepository<Article>? _articles;
        private IBaseRepository<Chapitre>? _chapitres;
        private IBaseRepository<Communication>? _communications;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public IBaseRepository<Publication> Publications
            => _publications ??= new BaseRepository<Publication>(_context);

        public IBaseRepository<Article> Articles
            => _articles ??= new BaseRepository<Article>(_context);

        public IBaseRepository<Chapitre> Chapitres
            => _chapitres ??= new BaseRepository<Chapitre>(_context);

        public IBaseRepository<Communication> Communications
            => _communications ??= new BaseRepository<Communication>(_context);

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
