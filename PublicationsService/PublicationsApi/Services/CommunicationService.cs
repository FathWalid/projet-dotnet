using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Models;
using WebApplication2.Repositories;
using WebApplication2.Services;

namespace WebApplication2.Services
{
    public class CommunicationService : ICommunicationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CommunicationService> _logger;

        public CommunicationService(
            IUnitOfWork unitOfWork,
            ILogger<CommunicationService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IEnumerable<Communication>> GetAllAsync()
        {
            return await _unitOfWork.Communications.GetAllAsync();
        }

        public async Task<Communication?> GetByIdAsync(long id)
        {
            return await _unitOfWork.Communications.GetByIdAsync(id);
        }

        public async Task<Communication> CreateAsync(Communication communication)
        {
            await _unitOfWork.Communications.AddAsync(communication);
            await _unitOfWork.CompleteAsync();
            return communication;
        }

        public async Task<Communication?> UpdateAsync(long id, Communication communication)
        {
            var existing = await _unitOfWork.Communications.GetByIdAsync(id);
            if (existing == null)
                return null;

            existing.Title = communication.Title;
            existing.PublishedAt = communication.PublishedAt;
            existing.IdChercheur = communication.IdChercheur;
            existing.Conference = communication.Conference;
            existing.Location = communication.Location;

            _unitOfWork.Communications.Update(existing);
            await _unitOfWork.CompleteAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var communication = await _unitOfWork.Communications.GetByIdAsync(id);
            if (communication == null)
                return false;

            _unitOfWork.Communications.Remove(communication);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
