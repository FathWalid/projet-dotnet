using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EquipesController : ControllerBase
    {
        private readonly IEquipeService _service;
        private readonly ILogger<EquipesController> _logger;

        public EquipesController(IEquipeService service, ILogger<EquipesController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Get all equipes
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Equipe>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Equipe>>> GetAll()
        {
            try
            {
                var equipes = await _service.GetAllAsync();
                return Ok(equipes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving equipes");
                return StatusCode(500, "An error occurred while retrieving equipes");
            }
        }

        /// <summary>
        /// Get equipe by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Equipe), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Equipe>> GetById(long id)
        {
            try
            {
                var equipe = await _service.GetByIdAsync(id);
                if (equipe == null)
                {
                    return NotFound($"Equipe with ID {id} not found");
                }
                return Ok(equipe);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving equipe with ID {EquipeId}", id);
                return StatusCode(500, "An error occurred while retrieving the equipe");
            }
        }

        /// <summary>
        /// Create a new equipe
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(Equipe), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Equipe>> Create([FromBody] Equipe equipe)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var created = await _service.CreateAsync(equipe);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating equipe");
                return StatusCode(500, "An error occurred while creating the equipe");
            }
        }

        /// <summary>
        /// Update an existing equipe
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(Equipe), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Equipe>> Update(long id, [FromBody] Equipe equipe)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var updated = await _service.UpdateAsync(id, equipe);
                if (updated == null)
                {
                    return NotFound($"Equipe with ID {id} not found");
                }
                return Ok(updated);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating equipe with ID {EquipeId}", id);
                return StatusCode(500, "An error occurred while updating the equipe");
            }
        }

        /// <summary>
        /// Delete an equipe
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
                    return NotFound($"Equipe with ID {id} not found");
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting equipe with ID {EquipeId}", id);
                return StatusCode(500, "An error occurred while deleting the equipe");
            }
        }
    }
}
