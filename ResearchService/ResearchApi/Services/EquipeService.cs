using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class EquipeService : IEquipeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<EquipeService> _logger;

        public EquipeService(IUnitOfWork unitOfWork, ILogger<EquipeService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IEnumerable<Equipe>> GetAllAsync()
        {
            return await _unitOfWork.Equipes.GetAllAsync();
        }

        public async Task<Equipe?> GetByIdAsync(long id)
        {
            return await _unitOfWork.Equipes.GetByIdAsync(id);
        }

        public async Task<Equipe> CreateAsync(Equipe equipe)
        {
            await _unitOfWork.Equipes.AddAsync(equipe);
            await _unitOfWork.CompleteAsync();
            return equipe;
        }

        public async Task<Equipe?> UpdateAsync(long id, Equipe equipe)
        {
            var existing = await _unitOfWork.Equipes.GetByIdAsync(id);
            if (existing == null)
                return null;

            existing.Nom = equipe.Nom;
            existing.Description = equipe.Description;
            existing.IdLaboratoire = equipe.IdLaboratoire;

            _unitOfWork.Equipes.Update(existing);
            await _unitOfWork.CompleteAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var equipe = await _unitOfWork.Equipes.GetByIdAsync(id);
            if (equipe == null)
                return false;

            _unitOfWork.Equipes.Remove(equipe);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
