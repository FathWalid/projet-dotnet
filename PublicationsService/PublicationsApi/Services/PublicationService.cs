using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebApplication2.Models;
using WebApplication2.Repositories;
using WebApplication2.Services;

namespace WebApplication2.Services
{
    public class PublicationService : IPublicationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IChercheurService _chercheurService;
        private readonly ILogger<PublicationService> _logger;

        public PublicationService(
            IUnitOfWork unitOfWork, 
            IChercheurService chercheurService,
            ILogger<PublicationService> logger)
        {
            _unitOfWork = unitOfWork;
            _chercheurService = chercheurService;
            _logger = logger;
        }

        public async Task<IEnumerable<Publication>> GetAllAsync()
        {
            return await _unitOfWork.Publications.GetAllAsync();
        }

        public async Task<Publication?> GetByIdAsync(long id)
        {
            return await _unitOfWork.Publications.GetByIdAsync(id);
        }

        public async Task<Publication?> GetWithChercheurAsync(long id)
        {
            var publication = await _unitOfWork.Publications.GetByIdAsync(id);
            if (publication != null && publication.IdChercheur > 0)
            {
                var chercheur = await _chercheurService.GetByIdAsync(publication.IdChercheur);
                if (chercheur != null)
                {
                    publication.Chercheurs = new List<Chercheur> { chercheur };
                }
            }
            return publication;
        }

        public async Task<IEnumerable<Publication>> GetByChercheurIdAsync(long chercheurId)
        {
            return await _unitOfWork.Publications.FindAsync(p => p.IdChercheur == chercheurId);
        }

        public async Task<Publication> CreateAsync(Publication publication)
        {
            await _unitOfWork.Publications.AddAsync(publication);
            await _unitOfWork.CompleteAsync();
            return publication;
        }

        public async Task<Publication?> UpdateAsync(long id, Publication publication)
        {
            var existing = await _unitOfWork.Publications.GetByIdAsync(id);
            if (existing == null)
                return null;

            existing.Title = publication.Title;
            existing.PublishedAt = publication.PublishedAt;
            existing.IdChercheur = publication.IdChercheur;

            _unitOfWork.Publications.Update(existing);
            await _unitOfWork.CompleteAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var publication = await _unitOfWork.Publications.GetByIdAsync(id);
            if (publication == null)
                return false;

            _unitOfWork.Publications.Remove(publication);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
