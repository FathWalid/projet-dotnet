using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class PeriodeService : IPeriodeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PeriodeService> _logger;

        public PeriodeService(IUnitOfWork unitOfWork, ILogger<PeriodeService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IEnumerable<Periode>> GetAllAsync()
        {
            return await _unitOfWork.Periodes.GetAllAsync();
        }

        public async Task<Periode?> GetByIdAsync(long id)
        {
            return await _unitOfWork.Periodes.GetByIdAsync(id);
        }

        public async Task<Periode> CreateAsync(Periode periode)
        {
            await _unitOfWork.Periodes.AddAsync(periode);
            await _unitOfWork.CompleteAsync();
            return periode;
        }

        public async Task<Periode?> UpdateAsync(long id, Periode periode)
        {
            var existing = await _unitOfWork.Periodes.GetByIdAsync(id);
            if (existing == null)
                return null;

            existing.IdChercheur = periode.IdChercheur;
            existing.IdEquipe = periode.IdEquipe;
            existing.DateDebut = periode.DateDebut;
            existing.DateFin = periode.DateFin;
            existing.Role = periode.Role;

            _unitOfWork.Periodes.Update(existing);
            await _unitOfWork.CompleteAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var periode = await _unitOfWork.Periodes.GetByIdAsync(id);
            if (periode == null)
                return false;

            _unitOfWork.Periodes.Remove(periode);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
