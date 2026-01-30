using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Models;

namespace WebApplication2.Services
{
    public interface IArticleService
    {
        Task<IEnumerable<Article>> GetAllAsync();
        Task<Article?> GetByIdAsync(long id);
        Task<Article> CreateAsync(Article article);
        Task<Article?> UpdateAsync(long id, Article article);
        Task<bool> DeleteAsync(long id);
    }
}
