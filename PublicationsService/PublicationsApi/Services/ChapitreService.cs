using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Models;
using WebApplication2.Repositories;
using WebApplication2.Services;

namespace WebApplication2.Services
{
    public class ChapitreService : IChapitreService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ChapitreService> _logger;

        public ChapitreService(
            IUnitOfWork unitOfWork,
            ILogger<ChapitreService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IEnumerable<Chapitre>> GetAllAsync()
        {
            return await _unitOfWork.Chapitres.GetAllAsync();
        }

        public async Task<Chapitre?> GetByIdAsync(long id)
        {
            return await _unitOfWork.Chapitres.GetByIdAsync(id);
        }

        public async Task<Chapitre> CreateAsync(Chapitre chapitre)
        {
            await _unitOfWork.Chapitres.AddAsync(chapitre);
            await _unitOfWork.CompleteAsync();
            return chapitre;
        }

        public async Task<Chapitre?> UpdateAsync(long id, Chapitre chapitre)
        {
            var existing = await _unitOfWork.Chapitres.GetByIdAsync(id);
            if (existing == null)
                return null;

            existing.Title = chapitre.Title;
            existing.PublishedAt = chapitre.PublishedAt;
            existing.IdChercheur = chapitre.IdChercheur;
            existing.BookTitle = chapitre.BookTitle;
            existing.Editor = chapitre.Editor;
            existing.Isbn = chapitre.Isbn;

            _unitOfWork.Chapitres.Update(existing);
            await _unitOfWork.CompleteAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var chapitre = await _unitOfWork.Chapitres.GetByIdAsync(id);
            if (chapitre == null)
                return false;

            _unitOfWork.Chapitres.Remove(chapitre);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
