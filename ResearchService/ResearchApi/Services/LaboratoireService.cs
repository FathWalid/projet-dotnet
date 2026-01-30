using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class LaboratoireService : ILaboratoireService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<LaboratoireService> _logger;

        public LaboratoireService(IUnitOfWork unitOfWork, ILogger<LaboratoireService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IEnumerable<Laboratoire>> GetAllAsync()
        {
            return await _unitOfWork.Laboratoires.GetAllAsync();
        }

        public async Task<Laboratoire?> GetByIdAsync(long id)
        {
            return await _unitOfWork.Laboratoires.GetByIdAsync(id);
        }

        public async Task<Laboratoire> CreateAsync(Laboratoire laboratoire)
        {
            await _unitOfWork.Laboratoires.AddAsync(laboratoire);
            await _unitOfWork.CompleteAsync();
            return laboratoire;
        }

        public async Task<Laboratoire?> UpdateAsync(long id, Laboratoire laboratoire)
        {
            var existing = await _unitOfWork.Laboratoires.GetByIdAsync(id);
            if (existing == null)
                return null;

            existing.Nom = laboratoire.Nom;
            existing.Description = laboratoire.Description;
            existing.Adresse = laboratoire.Adresse;
            existing.Directeur = laboratoire.Directeur;

            _unitOfWork.Laboratoires.Update(existing);
            await _unitOfWork.CompleteAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var laboratoire = await _unitOfWork.Laboratoires.GetByIdAsync(id);
            if (laboratoire == null)
                return false;

            _unitOfWork.Laboratoires.Remove(laboratoire);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
