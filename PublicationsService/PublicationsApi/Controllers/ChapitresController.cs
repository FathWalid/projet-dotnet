using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Models;
using WebApplication2.Services;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChapitresController : ControllerBase
    {
        private readonly IChapitreService _service;
        private readonly ILogger<ChapitresController> _logger;

        public ChapitresController(IChapitreService service, ILogger<ChapitresController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Get all chapters
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Chapitre>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Chapitre>>> GetAll()
        {
            try
            {
                var chapitres = await _service.GetAllAsync();
                return Ok(chapitres);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving chapters");
                return StatusCode(500, "An error occurred while retrieving chapters");
            }
        }

        /// <summary>
        /// Get chapter by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Chapitre), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Chapitre>> GetById(long id)
        {
            try
            {
                var chapitre = await _service.GetByIdAsync(id);
                if (chapitre == null)
                {
                    return NotFound($"Chapter with ID {id} not found");
                }
                return Ok(chapitre);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving chapter with ID {ChapterId}", id);
                return StatusCode(500, "An error occurred while retrieving the chapter");
            }
        }

        /// <summary>
        /// Create a new chapter
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(Chapitre), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Chapitre>> Create([FromBody] Chapitre chapitre)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var created = await _service.CreateAsync(chapitre);
                _logger.LogInformation("Chapter created with ID {ChapterId}", created.Id);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating chapter");
                return StatusCode(500, "An error occurred while creating the chapter");
            }
        }

        /// <summary>
        /// Update an existing chapter
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(long id, [FromBody] Chapitre chapitre)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != chapitre.Id)
            {
                return BadRequest("ID mismatch");
            }

            try
            {
                var updated = await _service.UpdateAsync(id, chapitre);
                if (updated == null)
                {
                    return NotFound($"Chapter with ID {id} not found");
                }
                _logger.LogInformation("Chapter with ID {ChapterId} updated", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating chapter with ID {ChapterId}", id);
                return StatusCode(500, "An error occurred while updating the chapter");
            }
        }

        /// <summary>
        /// Delete a chapter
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
                    return NotFound($"Chapter with ID {id} not found");
                }
                _logger.LogInformation("Chapter with ID {ChapterId} deleted", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting chapter with ID {ChapterId}", id);
                return StatusCode(500, "An error occurred while deleting the chapter");
            }
        }
    }
}
