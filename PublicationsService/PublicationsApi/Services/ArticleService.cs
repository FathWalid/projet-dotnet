using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Models;
using WebApplication2.Repositories;
using WebApplication2.Services;

namespace WebApplication2.Services
{
    public class ArticleService : IArticleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ArticleService> _logger;

        public ArticleService(
            IUnitOfWork unitOfWork,
            ILogger<ArticleService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IEnumerable<Article>> GetAllAsync()
        {
            return await _unitOfWork.Articles.GetAllAsync();
        }

        public async Task<Article?> GetByIdAsync(long id)
        {
            return await _unitOfWork.Articles.GetByIdAsync(id);
        }

        public async Task<Article> CreateAsync(Article article)
        {
            await _unitOfWork.Articles.AddAsync(article);
            await _unitOfWork.CompleteAsync();
            return article;
        }

        public async Task<Article?> UpdateAsync(long id, Article article)
        {
            var existing = await _unitOfWork.Articles.GetByIdAsync(id);
            if (existing == null)
                return null;

            existing.Title = article.Title;
            existing.PublishedAt = article.PublishedAt;
            existing.IdChercheur = article.IdChercheur;
            existing.Journal = article.Journal;
            existing.Doi = article.Doi;
            existing.Volume = article.Volume;

            _unitOfWork.Articles.Update(existing);
            await _unitOfWork.CompleteAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var article = await _unitOfWork.Articles.GetByIdAsync(id);
            if (article == null)
                return false;

            _unitOfWork.Articles.Remove(article);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
