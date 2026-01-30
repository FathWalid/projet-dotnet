using System.Threading.Tasks;
using WebApplication1.EF;
using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationContext _context;

        private IBaseRepository<Laboratoire>? _laboratoires;
        private IBaseRepository<Equipe>? _equipes;
        private IBaseRepository<Chercheur>? _chercheurs;
        private IBaseRepository<Periode>? _periodes;

        public UnitOfWork(ApplicationContext context)
        {
            _context = context;
        }

        public IBaseRepository<Laboratoire> Laboratoires
            => _laboratoires ??= new BaseRepository<Laboratoire>(_context);

        public IBaseRepository<Equipe> Equipes
            => _equipes ??= new BaseRepository<Equipe>(_context);

        public IBaseRepository<Chercheur> Chercheurs
            => _chercheurs ??= new BaseRepository<Chercheur>(_context);

        public IBaseRepository<Periode> Periodes
            => _periodes ??= new BaseRepository<Periode>(_context);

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
