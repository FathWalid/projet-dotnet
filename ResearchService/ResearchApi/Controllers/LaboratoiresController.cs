using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LaboratoiresController : ControllerBase
    {
        private readonly ILaboratoireService _service;
        private readonly ILogger<LaboratoiresController> _logger;

        public LaboratoiresController(ILaboratoireService service, ILogger<LaboratoiresController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Get all laboratoires
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Laboratoire>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Laboratoire>>> GetAll()
        {
            try
            {
                var laboratoires = await _service.GetAllAsync();
                return Ok(laboratoires);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving laboratoires");
                return StatusCode(500, "An error occurred while retrieving laboratoires");
            }
        }

        /// <summary>
        /// Get laboratoire by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Laboratoire), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Laboratoire>> GetById(long id)
        {
            try
            {
                var laboratoire = await _service.GetByIdAsync(id);
                if (laboratoire == null)
                {
                    return NotFound($"Laboratoire with ID {id} not found");
                }
                return Ok(laboratoire);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving laboratoire with ID {LaboratoireId}", id);
                return StatusCode(500, "An error occurred while retrieving the laboratoire");
            }
        }

        /// <summary>
        /// Create a new laboratoire
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(Laboratoire), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Laboratoire>> Create([FromBody] Laboratoire laboratoire)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var created = await _service.CreateAsync(laboratoire);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating laboratoire");
                return StatusCode(500, "An error occurred while creating the laboratoire");
            }
        }

        /// <summary>
        /// Update an existing laboratoire
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(Laboratoire), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Laboratoire>> Update(long id, [FromBody] Laboratoire laboratoire)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var updated = await _service.UpdateAsync(id, laboratoire);
                if (updated == null)
                {
                    return NotFound($"Laboratoire with ID {id} not found");
                }
                return Ok(updated);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating laboratoire with ID {LaboratoireId}", id);
                return StatusCode(500, "An error occurred while updating the laboratoire");
            }
        }

        /// <summary>
        /// Delete a laboratoire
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
                    return NotFound($"Laboratoire with ID {id} not found");
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting laboratoire with ID {LaboratoireId}", id);
                return StatusCode(500, "An error occurred while deleting the laboratoire");
            }
        }
    }
}
