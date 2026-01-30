using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class ChercheurService : IChercheurService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ChercheurService> _logger;

        public ChercheurService(
            IUnitOfWork unitOfWork,
            ILogger<ChercheurService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IEnumerable<Chercheur>> GetAllAsync()
        {
            return await _unitOfWork.Chercheurs.GetAllAsync();
        }

        public async Task<Chercheur?> GetByIdAsync(long id)
        {
            return await _unitOfWork.Chercheurs.GetByIdAsync(id);
        }

        public async Task<Chercheur> CreateAsync(Chercheur chercheur)
        {
            await _unitOfWork.Chercheurs.AddAsync(chercheur);
            await _unitOfWork.CompleteAsync();
            return chercheur;
        }

        public async Task<Chercheur?> UpdateAsync(long id, Chercheur chercheur)
        {
            var existing = await _unitOfWork.Chercheurs.GetByIdAsync(id);
            if (existing == null)
                return null;

            existing.Nom = chercheur.Nom;
            existing.Prenom = chercheur.Prenom;
            existing.Email = chercheur.Email;
            existing.DateN = chercheur.DateN;
            existing.DateEmbauche = chercheur.DateEmbauche;
            existing.Grade = chercheur.Grade;
            existing.Gender = chercheur.Gender;
            existing.IdEquipe = chercheur.IdEquipe;

            _unitOfWork.Chercheurs.Update(existing);
            await _unitOfWork.CompleteAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var chercheur = await _unitOfWork.Chercheurs.GetByIdAsync(id);
            if (chercheur == null)
                return false;

            _unitOfWork.Chercheurs.Remove(chercheur);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
