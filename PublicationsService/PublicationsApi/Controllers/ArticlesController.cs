using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Models;
using WebApplication2.Services;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArticlesController : ControllerBase
    {
        private readonly IArticleService _service;
        private readonly ILogger<ArticlesController> _logger;

        public ArticlesController(IArticleService service, ILogger<ArticlesController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Get all articles
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Article>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Article>>> GetAll()
        {
            try
            {
                var articles = await _service.GetAllAsync();
                return Ok(articles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving articles");
                return StatusCode(500, "An error occurred while retrieving articles");
            }
        }

        /// <summary>
        /// Get article by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Article), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Article>> GetById(long id)
        {
            try
            {
                var article = await _service.GetByIdAsync(id);
                if (article == null)
                {
                    return NotFound($"Article with ID {id} not found");
                }
                return Ok(article);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving article with ID {ArticleId}", id);
                return StatusCode(500, "An error occurred while retrieving the article");
            }
        }

        /// <summary>
        /// Create a new article
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(Article), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Article>> Create([FromBody] Article article)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var created = await _service.CreateAsync(article);
                _logger.LogInformation("Article created with ID {ArticleId}", created.Id);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating article");
                return StatusCode(500, "An error occurred while creating the article");
            }
        }

        /// <summary>
        /// Update an existing article
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(long id, [FromBody] Article article)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != article.Id)
            {
                return BadRequest("ID mismatch");
            }

            try
            {
                var updated = await _service.UpdateAsync(id, article);
                if (updated == null)
                {
                    return NotFound($"Article with ID {id} not found");
                }
                _logger.LogInformation("Article with ID {ArticleId} updated", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating article with ID {ArticleId}", id);
                return StatusCode(500, "An error occurred while updating the article");
            }
        }

        /// <summary>
        /// Delete an article
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var deleted = await _service.DeleteAsync(id);
                if (!deleted)
                {
                    return NotFound($"Article with ID {id} not found");
                }
                _logger.LogInformation("Article with ID {ArticleId} deleted", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting article with ID {ArticleId}", id);
                return StatusCode(500, "An error occurred while deleting the article");
            }
        }
    }
}
