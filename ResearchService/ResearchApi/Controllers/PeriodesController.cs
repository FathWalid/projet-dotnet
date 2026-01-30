using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PeriodesController : ControllerBase
    {
        private readonly IPeriodeService _service;
        private readonly ILogger<PeriodesController> _logger;

        public PeriodesController(IPeriodeService service, ILogger<PeriodesController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Get all periodes
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Periode>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Periode>>> GetAll()
        {
            try
            {
                var periodes = await _service.GetAllAsync();
                return Ok(periodes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving periodes");
                return StatusCode(500, "An error occurred while retrieving periodes");
            }
        }

        /// <summary>
        /// Get periode by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Periode), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Periode>> GetById(long id)
        {
            try
            {
                var periode = await _service.GetByIdAsync(id);
                if (periode == null)
                {
                    return NotFound($"Periode with ID {id} not found");
                }
                return Ok(periode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving periode with ID {PeriodeId}", id);
                return StatusCode(500, "An error occurred while retrieving the periode");
            }
        }

        /// <summary>
        /// Create a new periode
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(Periode), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Periode>> Create([FromBody] Periode periode)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var created = await _service.CreateAsync(periode);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating periode");
                return StatusCode(500, "An error occurred while creating the periode");
            }
        }

        /// <summary>
        /// Update an existing periode
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(Periode), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Periode>> Update(long id, [FromBody] Periode periode)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var updated = await _service.UpdateAsync(id, periode);
                if (updated == null)
                {
                    return NotFound($"Periode with ID {id} not found");
                }
                return Ok(updated);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating periode with ID {PeriodeId}", id);
                return StatusCode(500, "An error occurred while updating the periode");
            }
        }

        /// <summary>
        /// Delete a periode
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
                    return NotFound($"Periode with ID {id} not found");
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting periode with ID {PeriodeId}", id);
                return StatusCode(500, "An error occurred while deleting the periode");
            }
        }
    }
}
